// The settings registry and service, and the app's composed setting keys.
// Each case has its own registry and store; the composed registry is AppSettingsKeys.Build, never the device's files.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("AppShell")]
    public class SettingsRegistryTests
    {
        private MemoryCardStateStore _store;
        private bool _adaptive;

        [SetUp]
        public void SetUp()
        {
            _store = new MemoryCardStateStore();
            _adaptive = true;
        }

        private SettingsService Service(params SettingKey[] keys)
        {
            var registry = new SettingsRegistry();
            foreach (var k in keys) registry.Declare(k);
            return new SettingsService(registry, () => _store, () => _adaptive);
        }

        private static SettingKey Bool(string id, string def = "on", SettingScope scope = SettingScope.Visitor) =>
            new SettingKey(id, "Test", SettingArea.Sound, SettingKind.Bool, def, scope: scope);

        [Test]
        public void Declare_RefusesABadId_ATwin_AndADefaultItsKindRefuses()
        {
            var r = new SettingsRegistry();
            r.Declare(Bool("sound.cues"));
            Assert.Throws<ArgumentException>(() => r.Declare(Bool("sound.cues")), "an id twice");
            Assert.Throws<ArgumentException>(() => r.Declare(Bool("Sound Cues")), "an id is area.name");
            Assert.Throws<ArgumentException>(() => r.Declare(Bool("sound.loud", "maybe")), "a bool's default is on or off");
            Assert.Throws<ArgumentException>(() => r.Declare(new SettingKey("media.columns", "T", SettingArea.Media, SettingKind.Int, "9", range: "0..6")));
            Assert.Throws<ArgumentException>(() => r.Of("nobody.declared"), "an undeclared id is named");
        }

        [Test]
        public void ReadWrite_TheDefaultUntilAPick_TypedValues_EmptyForgets_ABadValueRefused()
        {
            var s = Service(Bool("sound.cues"),
                new SettingKey("media.columns", "T", SettingArea.Media, SettingKind.Int, "0", range: "0..6"),
                new SettingKey("media.speed", "T", SettingArea.Media, SettingKind.Float, "1", options: "0.5|1|2"),
                new SettingKey("media.compare", "T", SettingArea.Media, SettingKind.Choice, "slide", options: "slide|fade"),
                new SettingKey("guide.interests", "T", SettingArea.Guide, SettingKind.List, ""));
            Assert.IsTrue(s.Bool("sound.cues"), "the key's default");
            Assert.IsFalse(s.Picked("sound.cues", out _), "nothing stored for a new visitor");
            s.Set("sound.cues", false);
            Assert.IsFalse(s.Bool("sound.cues"));
            Assert.IsTrue(_store.TryGet("ts.prefs.sound.cues", out string raw) && raw == "off", "saved in the prefs slice under its id");
            s.Set("media.columns", 4);
            s.Set("media.speed", 2f);
            s.Set("media.compare", "fade");
            s.Set("guide.interests", "art, history");
            Assert.AreEqual((4, 2f, "fade"), (s.Int("media.columns"), s.Float("media.speed"), s.Choice("media.compare")));
            CollectionAssert.AreEqual(new[] { "art", "history" }, s.List("guide.interests"));
            Assert.Throws<ArgumentException>(() => s.Set("media.columns", 7), "out of its range");
            Assert.Throws<ArgumentException>(() => s.Set("media.speed", 0.8f), "not one of its options");
            Assert.Throws<ArgumentException>(() => s.Set("media.compare", "wipe"));
            s.Set("sound.cues", "");
            Assert.IsTrue(s.Bool("sound.cues"), "\"\" forgets: the default again");
            var changed = new List<string>();
            s.Changed += changed.Add;
            s.Set("media.compare", "slide");
            CollectionAssert.AreEqual(new[] { "media.compare" }, changed, "one Changed per write, with its id");
        }

        [Test]
        public void Scope_VisitorOverWallOverAppOverTheKeys_AnAuthorOnlyKeyIsNeverTheVisitors()
        {
            var s = Service(Bool("wall.labels", "on", SettingScope.Visitor | SettingScope.Wall), Bool("sound.cues"),
                new SettingKey("media.resume_ask", "T", SettingArea.Media, SettingKind.Choice, "ask", options: "ask|go_on", scope: SettingScope.Wall));
            var wall = new Dictionary<string, string> { ["wall.labels"] = "off", ["sound.cues"] = "off", ["media.resume_ask"] = "go_on" };
            var app = new Dictionary<string, string> { ["wall.labels"] = "on", ["sound.cues"] = "off" };
            s.WallDefault = id => wall.TryGetValue(id, out string v) ? v : "";
            s.AppDefault = id => app.TryGetValue(id, out string v) ? v : "";
            Assert.IsFalse(s.Bool("wall.labels"), "a wall-scoped key: the wall's default over the app's");
            Assert.IsFalse(s.Bool("sound.cues"), "an app-wide key: the wall's cell is not read, the app's default is");
            app.Remove("sound.cues");
            Assert.IsTrue(s.Bool("sound.cues"), "no app default: the key's own");
            s.Set("wall.labels", true);
            Assert.IsTrue(s.Bool("wall.labels"), "the visitor's pick over the wall's");
            Assert.AreEqual("go_on", s.Choice("media.resume_ask"), "the author's key: the wall's value");
            Assert.Throws<ArgumentException>(() => s.Set("media.resume_ask", "ask"), "a visitor never sets the author's key");
            Assert.AreEqual("", s.Key("media.resume_ask").StoreKey, "nothing stored for it");
        }

        [Test]
        public void AdaptiveOff_IgnoresTheProfileSlicesPicks_NotThePrefs()
        {
            var s = Service(new SettingKey("look.text", "T", SettingArea.Look, SettingKind.Choice, "phone", options: "phone|l", field: "text"), Bool("sound.cues"));
            s.Set("look.text", "l");
            s.Set("sound.cues", false);
            _adaptive = false;
            Assert.AreEqual(("phone", false), (s.Choice("look.text"), s.Bool("sound.cues")), "the profile's pick is ignored, the prefs' is not");
            Assert.IsTrue(s.Picked("look.text", out string kept) && kept == "l", "the pick is kept for when it is on again");
            Assert.AreEqual("ts.profile.text", s.Key("look.text").StoreKey, "a profile field keeps its store key");
        }

        [Test]
        public void NewVisitor_ClearsEveryVisitorKey_TheDefaultsShowAgain()
        {
            string root = Path.Combine(Path.GetTempPath(), "ts_settings_" + Guid.NewGuid().ToString("N"));
            try
            {
                var keys = AppSettingsKeys.Build();
                var slices = AppSaveSlices.Build();
                var store = new SliceFileStore(root, slices, SettingsMigration.Steps(keys));
                var s = new SettingsService(keys, () => store);
                s.Set(ServicesSettings.SoundCues, false);
                s.Set(ServicesSettings.MotionReduce, "reduced");
                s.Set(MediaSettings.Columns, 3);
                s.Set(ServicesSettings.MusicVolume, 0.2f);
                VisitorReset.NewVisitor(slices, store, null);
                Assert.IsTrue(s.Bool(ServicesSettings.SoundCues));
                Assert.AreEqual(("phone", 0, 0.8f), (s.Choice(ServicesSettings.MotionReduce), s.Int(MediaSettings.Columns), s.Float(ServicesSettings.MusicVolume)));
                Assert.IsFalse(keys.All.Any(k => k.Stored && store.TryGet(k.StoreKey, out _)), "no visitor key is left");
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }

        [Test]
        public void TheComposedKeys_EachInItsSlice_ClearedByNewVisitor_ValidDefaults_TheirEditorNodeExists()
        {
            var keys = AppSettingsKeys.Build();
            var slices = AppSaveSlices.Build();
            Assert.GreaterOrEqual(keys.All.Count, 40, "every domain's keys");
            var forget = slices.Forget().Clear;
            string index = File.ReadAllText(Path.Combine(FrameworkPaths.Framework, "PoiEditor", "EditorIndex.json"));
            var nodes = new HashSet<string>(Regex.Matches(index, "\"number\":\\s*\"([0-9.]+)\"").Cast<Match>().Select(m => m.Groups[1].Value));
            foreach (var k in keys.All)
            {
                if (k.Stored)
                {
                    Assert.AreEqual(k.Slice, slices.OwnerOf(k.StoreKey)?.Id, k.Id + ": its store key is its slice's");
                    CollectionAssert.Contains(forget, k.Slice, k.Id + ": New visitor clears it");
                }
                if (k.Default != "") Assert.IsTrue(k.Accepts(k.Default, out _), k.Id + ": its default");
                if (k.EditorRow != "") CollectionAssert.Contains(nodes, k.EditorRow, k.Id + ": its Editor node");
            }
            Assert.AreEqual(keys.All.Count(k => k.Stored), keys.All.Where(k => k.Stored).Select(k => k.StoreKey).Distinct().Count(), "no store key twice");
            Assert.AreEqual("0.8", keys.Of(ServicesSettings.MusicVolume).Default, "the music's volume starts at 0.8 (22 Dec)");
            Assert.IsTrue(keys.Has(TileStories.Wall.WallRegistrations.Hints), "the world container's hints key");
        }

        [Test]
        public void EveryDomainsKeys_AreInAppSettingsKeysBuild_AndTheAppsServiceIsTheComposedOne()
        {
            var composed = new HashSet<string>(AppSettingsKeys.Build().All.Select(k => k.Id));
            var missing = new List<string>();
            int found = 0;
            foreach (var type in SourceRoots.RuntimeAssemblies().SelectMany(a => a.GetTypes()))
            {
                var register = type.GetMethod("Register", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(SettingsRegistry) }, null);
                if (register == null) continue;
                found++;
                var own = new SettingsRegistry();
                register.Invoke(null, new object[] { own });
                missing.AddRange(own.All.Where(k => !composed.Contains(k.Id)).Select(k => type.Name + ": " + k.Id));
            }
            Assert.GreaterOrEqual(found, 5, "precondition: Services, Guide, Wall, Media and Find declare keys");
            CollectionAssert.IsEmpty(missing, "a domain declares keys AppSettingsKeys.Build never composes: add its line there");
            Assert.IsTrue(AppSettings.Service.Registry.Has(MediaSettings.Columns), "the Editor's load composed the app's service (AppSaveSlices.ComposeStore)");
        }
    }
}
