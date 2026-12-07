using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // The POI Editor's top (0.1, 0.2, 0.4, 0.7, 0.10), by real clicks.
    // What it pins:
    //   - the tools line: Undo, Redo, then Save All to JSON on one row; the rig only inside the DEV fold;
    //   - Edit as: open by default; folded, one line naming the picks and the empty count, inside 620 pt; remembered;
    //   - Editor preferences: the live ones as options (each click writes its own), the others planned lines;
    //   - Phone preview: The phone, Time (planned), Dev panel; a pick kept for the session; each pick's stand-in set by its apply.
    [Category("PoiEditor")]
    public class EditorTopTests
    {
        private PoiEditorWindowHost _window;
        private readonly Dictionary<string, (string Name, bool On)> _drawn = new Dictionary<string, (string, bool)>();
        private string _fill, _settings;
        private bool _oneOpen;

        private static string Key(string control) => control + "#0";
        private static string Bar(string control) => Key(ScopeBar.ProbePrefix + control);

        [SetUp]
        public void SetUp()
        {
            (_fill, _settings, _oneOpen) = (ScopeBarPrefs.Fill, ScopeBarPrefs.Settings, OutlineFolds.OneOpen);
            ScopeBar.DrawnProbe = (key, name, on, isDefault, tip) => _drawn[key] = (name, on);
        }

        [TearDown]
        public void TearDown()
        {
            ScopeBar.DrawnProbe = null;
            foreach (var pick in PhonePreview.Phone.Concat(PhonePreview.DevPanel)) SessionState.EraseString("TileStories.Preview." + pick.Key);
            _window?.Close();
            _window = null;
            (ScopeBarPrefs.Fill, ScopeBarPrefs.Settings, OutlineFolds.OneOpen) = (_fill, _settings, _oneOpen);
        }

        private IEnumerator Open()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            _window.SetWindowField("_selectedTab", "app");
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _drawn.Clear();
            _window.ScreenRects.Clear();
            _window.PaintNow();
        }

        private IEnumerator Click(string probeKey)
        {
            _window.Click(probeKey);
            yield return Repaint();
        }

        private static readonly string[] EditAsGroups = { "style", "mode", "language", "audience", "depth", "text", "motion" };

        private List<string> Groups() => _drawn.Keys.Where(k => k.Contains("|") && !k.StartsWith("label|") && !k.StartsWith("level|")).Select(k => k.Substring(0, k.IndexOf('|'))).Distinct().ToList();

        private List<string> GroupsBesideEditAs() => Groups().Except(EditAsGroups).ToList();

        [UnityTest]
        public IEnumerator TheToolsLine_UndoRedoThenSave_OnOneRow_AndTheRigOnlyInsideDev()
        {
            yield return Open();
            Rect undo = _window.RectOf(Key("tools:undo")), redo = _window.RectOf(Key("tools:redo")), save = _window.RectOf(Key("tools:save"));
            Assert.AreEqual(1, new[] { undo.y, redo.y, save.y }.Select(Mathf.Round).Distinct().Count(), "one row: " + undo + redo + save);
            Assert.Less(undo.xMax, redo.x, "Undo, then Redo");
            Assert.Less(redo.xMax, save.x, "then Save All to JSON");
            Assert.IsFalse(_window.ScreenRects.ContainsKey(Key("tools:load-rig")), "fresh: the rig is not on the top");
            Rect dev = _window.RectOf(Key(EditorTopLine.ProbePrefix + EditorTopLine.DevPart));
            Assert.Greater(dev.y, save.y, "the DEV fold sits on the line under Edit as");

            yield return Click(Key(EditorTopLine.ProbePrefix + EditorTopLine.DevPart));
            Assert.IsTrue(EditorTopLine.IsOpen(EditorTopLine.DevPart), "a click opens DEV");
            Assert.Greater(_window.RectOf(Key("tools:load-rig")).y, dev.y, "Load & Populate Rig inside it");

            yield return Click(Key(EditorTopLine.ProbePrefix + EditorTopLine.DevPart));
            Assert.IsFalse(EditorTopLine.IsOpen(EditorTopLine.DevPart));
            Assert.IsFalse(_window.ScreenRects.ContainsKey(Key("tools:load-rig")), "folded again");
        }

        [UnityTest]
        public IEnumerator EditAs_OpenByDefault_AClickFoldsItToOneLineOfThePicks_InsideTheWindowAt620_Remembered()
        {
            yield return Open();
            Assert.IsTrue(_drawn["edit-as"].On, "fresh: Edit as open");
            CollectionAssert.AreEqual(EditAsGroups, Groups(), "its seven groups");

            yield return _window.Resize(620f);
            yield return Click(Bar("edit-as"));
            Assert.IsFalse(ScopeBarPrefs.EditAsOpen, "the click folds it");
            Assert.IsFalse(EditorPrefs.GetBool("TileStories.ScopeBar.EditAs", true), "remembered on this computer");
            Assert.IsEmpty(Groups(), "folded: no group drawn");
            var host = (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(_window.Editor);
            int empties = ScopeBar.Empties(new EditorPartContext(ScopeBar.PartId, host)).Count;
            string line = _drawn["edit-as"].Name;
            Assert.AreEqual(ScopeBar.Summary(host.Scope, empties), line, "the head names the picks and the empty count");
            StringAssert.Contains(ScopeBar.OptionName(ScopeDimension.Theme, host.Scope.Get(ScopeDimension.Theme)), line);
            StringAssert.DoesNotContain("Text", line, "the phone's text size is the default: not said");
            Rect head = _window.RectOf(Bar("edit-as"));
            float end = _window.Local(new Vector2(head.xMax, 0f)).x + EditorStyles.miniLabel.CalcSize(new GUIContent("· " + line)).x;
            Assert.LessOrEqual(end, 620f, "the folded line fits 620 pt: never clipped");

            yield return Click(Bar("edit-as"));
            Assert.IsTrue(ScopeBarPrefs.EditAsOpen);
            Assert.AreEqual(7, Groups().Count, "open again");
        }

        [Test]
        public void TheFoldedLine_SaysTheEmptyCount_AndOnlyThePreviewPicksThatAreNotThePhones()
        {
            var at = new ScopeOptions("premium", "light", "en", "expert", "normal");
            StringAssert.EndsWith("(!) 3 empty", ScopeBar.Summary(at, 3));
            StringAssert.DoesNotContain("empty", ScopeBar.Summary(at, 0));
            string phone = ScopeBar.PreviewText;
            try
            {
                ScopeBar.PreviewText = "l";
                StringAssert.Contains("Text L", ScopeBar.Summary(at, 0));
            }
            finally { ScopeBar.PreviewText = phone; }
        }

        [UnityTest]
        public IEnumerator EditorPreferences_TheLiveOnesAsOptions_EachClickWritesOnlyItsOwn_TheOthersPlanned()
        {
            ScopeBarPrefs.Fill = ScopeBarPrefs.FillEveryone;
            ScopeBarPrefs.Settings = ScopeBarPrefs.SettingsMove;
            OutlineFolds.OneOpen = false;
            yield return Open();
            Assert.IsFalse(_drawn.ContainsKey("fill|everyone"), "fresh: the preferences folded");
            yield return Click(Key(EditorTopLine.ProbePrefix + EditorTopLine.PrefsPart));
            CollectionAssert.AreEqual(new[] { "fill", "settings", "one-open" }, GroupsBesideEditAs(), "the three live preferences, in the index's order");

            var rows = EditorIndex.Shared.Find(EditorPreferencesPart.NodeId).Node.RowsOf(EditorPreferencesPart.PartId).ToList();
            Assert.AreEqual(6, rows.Count, "0.10 holds six preferences");
            CollectionAssert.AreEquivalent(new[] { "The other language under a word", "Follow my edits", "Show each row's demo" },
                rows.Where(r => !EditorPreferencesPart.IsLive(r.Id)).Select(r => r.Name), "the three without a Unity behaviour are planned lines");

            System.Func<string> all = () => ScopeBarPrefs.Fill + "/" + ScopeBarPrefs.Settings + "/" + OutlineFolds.OneOpen;
            yield return Click(Bar("fill|" + ScopeBarPrefs.FillOne));
            Assert.AreEqual(ScopeBarPrefs.FillOne + "/move/False", all());
            yield return Click(Bar("settings|" + ScopeBarPrefs.SettingsPreview));
            Assert.AreEqual(ScopeBarPrefs.FillOne + "/preview/False", all());
            yield return Click(Bar("one-open|true"));
            Assert.AreEqual(ScopeBarPrefs.FillOne + "/preview/True", all());
            Assert.IsTrue(_drawn["one-open|true"].On, "the pick shows");
            yield return Click(Bar("fill|" + ScopeBarPrefs.FillEveryone));
            yield return Click(Bar("settings|" + ScopeBarPrefs.SettingsMove));
            yield return Click(Bar("one-open|false"));
            Assert.AreEqual("everyone/move/False", all(), "each back again");
        }

        [UnityTest]
        public IEnumerator PhonePreview_ThePhoneTimeDevPanel_APickKeptForTheSession_OnlyInItsFold()
        {
            yield return Open();
            Assert.IsFalse(_drawn.ContainsKey("net|phone"), "fresh: the preview folded");
            yield return Click(Key(EditorTopLine.ProbePrefix + EditorTopLine.PreviewPart));
            CollectionAssert.AreEqual(new[] { "reduce", "noar", "camera", "net" }, GroupsBesideEditAs(), "The phone's three, then the Dev panel's Network");
            Assert.IsTrue(_drawn["net|phone"].On && _drawn["camera|allowed"].On && _drawn["noar|off"].On && _drawn["reduce|off"].On, "each on its default");

            var net = PhonePreview.DevPanel.Single(p => p.Key == "net");
            yield return Click(Bar("net|offline"));
            Assert.AreEqual("offline", PhonePreview.Get(net), "kept for this Editor session");
            Assert.IsTrue(_drawn["net|offline"].On);
            yield return Click(Bar("net|phone"));
            Assert.AreEqual("phone", PhonePreview.Get(net));
        }

        [Test]
        public void EachPreviewPick_SetsItsStandIn()
        {
            var device = new StandInDeviceAppearance();
            PhonePreview.Phone.Single(p => p.Key == "reduce").Apply(device, "on");
            Assert.IsTrue(device.ReduceMotion, "Reduce Motion: the device stand-in");
            var camera = new StandInCameraPermission();
            PhonePreview.Phone.Single(p => p.Key == "camera").Apply(camera, "refused");
            Assert.AreEqual((CameraPermission.Denied, false), (camera.State, camera.Answer), "Camera refused: the permission stand-in, and its request answers no");
            var network = new NetworkService(() => 2);
            PhonePreview.DevPanel.Single(p => p.Key == "net").Apply(network, "offline");
            Assert.AreEqual(NetState.Offline, network.StandIn, "Network: the service's stand-in");
            PhonePreview.DevPanel.Single(p => p.Key == "net").Apply(network, "phone");
            Assert.IsNull(network.StandIn, "Phone's own: no stand-in");
        }
    }
}
