// The prefs v2 migration: old cue switches read once, renamed, removed.
// Each case writes its own slice files under a temp folder; nothing reads the device's files.
using System;
using System.IO;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class SettingsMigrationTests
    {
        private string _root;
        private SaveSliceRegistry _slices;
        private SettingsRegistry _keys;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "ts_prefs_" + Guid.NewGuid().ToString("N"));
            _slices = new SaveSliceRegistry();
            ServicesRegistrations.Register(_slices);
            _keys = new SettingsRegistry();
            ServicesRegistrations.Register(_keys);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        private string PrefsFile => Path.Combine(_root, SliceFileStore.FolderName, SaveFileRule.FileName(SaveSlices.Prefs));

        private void WriteV1Prefs(params (string Key, string Value)[] entries)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(PrefsFile));
            string body = "";
            foreach (var (k, v) in entries) body += (body == "" ? "" : ",") + "{\"key\":\"" + k + "\",\"value\":\"" + v + "\"}";
            File.WriteAllText(PrefsFile, "{\"format\":\"slice\",\"version\":1,\"slice\":\"prefs\",\"entries\":[" + body + "]}");
        }

        [Test]
        public void AV1PrefsFile_IsMigrated_TheOldSwitchesRenamed_AndRemoved_TheFileWrittenAsV2()
        {
            WriteV1Prefs(("visitor.sounds", "off"), ("visitor.vibration", "on"));
            var store = new SliceFileStore(_root, _slices, SettingsMigration.Steps(_keys));
            Assert.AreEqual(SaveFileAction.Migrate, store.Loaded[SaveSlices.Prefs], "a v1 prefs file has its step to v2");
            var s = new SettingsService(_keys, () => store);
            Assert.AreEqual((false, true), (s.Bool(ServicesSettings.SoundCues), s.Bool(ServicesSettings.SoundVibration)), "the old picks, under their keys");
            Assert.IsFalse(store.TryGet("visitor.sounds", out _) || store.TryGet("visitor.vibration", out _), "the old keys are gone");
            s.Set(ServicesSettings.EffectsVolume, 0.5f);
            StringAssert.Contains("\"version\": 2", File.ReadAllText(PrefsFile), "the next save writes version 2");
            StringAssert.DoesNotContain("visitor.", File.ReadAllText(PrefsFile));

            var relaunched = new SliceFileStore(_root, _slices, SettingsMigration.Steps(_keys));
            Assert.AreEqual(SaveFileAction.Current, relaunched.Loaded[SaveSlices.Prefs], "read once: the next launch finds version 2");
            Assert.IsFalse(new SettingsService(_keys, () => relaunched).Bool(ServicesSettings.SoundCues), "and the pick survives");
        }

        [Test]
        public void TheStep_IsBuiltFromTheOldKeys_AndNeverOverwritesANewPick()
        {
            var values = new System.Collections.Generic.Dictionary<string, string>
            {
                ["visitor.sounds"] = "off", ["visitor.vibration"] = "off", ["ts.prefs.sound.vibration"] = "on", ["ts.prefs.visit.maps"] = "apple",
            };
            var next = SettingsMigration.PrefsV2(_keys, values);
            Assert.AreEqual("off", next["ts.prefs.sound.cues"]);
            Assert.AreEqual("on", next["ts.prefs.sound.vibration"], "a key already under its new name wins");
            Assert.AreEqual("apple", next["ts.prefs.visit.maps"], "other keys pass through");
            Assert.IsFalse(next.ContainsKey("visitor.sounds") || next.ContainsKey("visitor.vibration"));
        }

        [Test]
        public void AnOldKeyInAStoreWithNoFileStep_IsReadOnce_ByTheService()
        {
            var store = new MemoryCardStateStore();
            store.Set("visitor.sounds", "off");
            store.Set("ts.profile.style", "playful");
            var s = new SettingsService(_keys, () => store);
            Assert.IsFalse(s.Bool(ServicesSettings.SoundCues), "the old pick reads");
            Assert.AreEqual("playful", s.Choice(ServicesSettings.LookTheme), "the Theme's old name reads too");
            Assert.IsFalse(store.TryGet("visitor.sounds", out _) || store.TryGet("ts.profile.style", out _), "each old key is removed");
            Assert.IsTrue(store.TryGet("ts.prefs.sound.cues", out string v) && v == "off", "written once under its key");
            Assert.IsTrue(store.TryGet("ts.profile.theme", out string t) && t == "playful");
        }
    }
}
