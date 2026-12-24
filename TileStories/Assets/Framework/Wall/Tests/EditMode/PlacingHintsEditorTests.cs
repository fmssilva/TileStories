// Placing hints, its wall override and «Its place on the wall».
// One real pick per row kind: the overlap (own value in %, one Undo step, Reset), the sequence's ▶ (greyed until Play, then lays a piece), the w: picker (a place by name, written as w:<id>); U-WC2-8c: After it snaps (Stay, its ▶ lay › away › back), the two shares with the bad-pair warning, 2.5's own.
// Picks ride on the window's TestPick command (Inherit.PickForTest, EditorRowDrawers.PickForTest, POIEditorToolWindow.PopupPickForTest).
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Media;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class PlacingHintsEditorTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string AppNode = "app.design-system.in-the-world", AppPart = "ap:world", WallNode = "global.orientation-lod-zoom-displacement", WallPart = "g:world";
        private const string Label = "Snap from (overlap, %)";
        private readonly System.Collections.Generic.List<(string id, string family, string label, string help, string value)> _drawn = new();
        private readonly System.Collections.Generic.List<string> _helps = new();
        private PoiEditorWindowHost _window;
        private int _laid;

        private IEditorPartHost Host => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);

        [SetUp]
        public void SetUp()
        {
            _drawn.Clear();
            _laid = 0;
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            WorldRows.LayForTest = () => { _laid++; return null; };
            HelpInfoButton.DrawnProbe = (title, _) => _helps.Add(title);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            HelpInfoButton.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            Inherit.PickForTest = null;
            POIEditorToolWindow.PopupPickForTest = null;
            WorldRows.PlayingForTest = null;
            WorldRows.LayForTest = null;
            WorldRows.HoldForTest = null;
            foreach (var p in new[] { AppPart, WallPart }) EditorPartContext.SetOpen(p, null, false);
            EditorPartContext.Forget(MediaRecordRows.RecordsPart);
            foreach (var n in new[] { AppNode, WallNode, "library.all-media" }) OutlineFolds.ForgetNode(n);
            _window?.Close();
            _window = null;
        }

        private IEnumerator Open(string tab, string node, string part)
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            EditorPartContext.SetOpen(part, null, true);
            OutlineFolds.SetNodeOpen(node, true);
            _window.SetWindowField("_selectedTab", tab);
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _drawn.Clear();
            _helps.Clear();
            _window.PaintNow();
        }

        private void Type(string value) => Pick(Label, value);

        private void Pick(string label, string value)
        {
            Inherit.PickForTest = l => l == label ? value : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            Inherit.PickForTest = null;
        }

        private void Press(string rowId)
        {
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? shown : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            EditorRowDrawers.PickForTest = null;
        }

        [UnityTest]
        public IEnumerator AppTab_TheOverlap_IsItsOwnInPercent_OneUndo_Reset_AndTheSequencePlayLaysAPiece()
        {
            yield return Open("app", AppNode, AppPart);
            var app = Host.Record(WallRegistrations.AppWorld);
            Assert.IsFalse(WorldCell.IsSet(app.placing?.snap_overlap ?? WorldCell.Empty), "precondition: the app ships no overlap (the framework's 10 %)");
            Assert.AreEqual(PlacingAids.VisitOverlap, WorldClassResolver.SnapOverlapOf(null, app), 1e-9);

            int undo = _window.UndoStepsLeft;
            Type("50");
            Assert.AreEqual(0.5f, Host.Record(WallRegistrations.AppWorld).placing.snap_overlap, 1e-6, "typed in %, kept as a share");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(0.5, WorldClassResolver.SnapOverlapOf(null, Host.Record(WallRegistrations.AppWorld)), 1e-6, "the rule reads it");
            Type("52");
            Assert.AreEqual(0.5f, Host.Record(WallRegistrations.AppWorld).placing.snap_overlap, 1e-6, "the row's 5 % step");
            Type("reset");
            Assert.IsFalse(WorldCell.IsSet(Host.Record(WallRegistrations.AppWorld).placing.snap_overlap), "Reset: the framework's again");

            yield return Repaint();
            var seq = _drawn.FirstOrDefault(d => d.id == WorldRows.SequenceRow);
            Assert.AreEqual("press", seq.family, "the sequence draws with its ▶");
            Assert.AreEqual(WorldRows.PlayFirst, seq.value, "out of Play: Press Play first");
            Press(WorldRows.SequenceRow);
            Assert.AreEqual(0, _laid, "greyed: nothing out of Play");
            WorldRows.PlayingForTest = () => true;
            yield return Repaint();
            Assert.AreEqual(WorldRows.LayWords, _drawn.First(d => d.id == WorldRows.SequenceRow).value);
            Press(WorldRows.SequenceRow);
            Assert.AreEqual(1, _laid, "in Play the ▶ lays a piece, once a press");
        }

        [UnityTest]
        public IEnumerator Wall_25_OverridesTheAppsOverlap_SameShape_EmptyInheritsIt()
        {
            yield return Open("global", WallNode, WallPart);
            Host.Record(WallRegistrations.AppWorld).placing = new WorldPlacing { snap_overlap = 0.5f };
            yield return Repaint();
            Assert.AreEqual(0.5, WorldClassResolver.SnapOverlapOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), 1e-6, "empty: the App tab's");
            int undo = _window.UndoStepsLeft;
            Type("30");
            Assert.AreEqual(0.3f, Host.Record(WallRegistrations.World).placing.snap_overlap, 1e-6, "2.5: the wall's world.json, the same shape");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(0.3, WorldClassResolver.SnapOverlapOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), 1e-6, "the wall wins");
            var json = JsonUtility.ToJson(Host.Record(WallRegistrations.World));
            StringAssert.Contains("\"placing\":{\"snap_overlap\":0.3", json, "world.json › placing.snap_overlap");
            var back = JsonUtility.FromJson<WorldDocument>(json);
            Assert.AreEqual(0.3f, back.placing.snap_overlap, 1e-6, "round trip");
        }

        [UnityTest]
        public IEnumerator AppTab_AfterItSnaps_StayIsItsOwn_OneUndo_ThePlayLaysTurnsAwayAndBack()
        {
            yield return Open("app", AppNode, AppPart);
            var steps = new System.Collections.Generic.List<int>();
            WorldRows.HoldForTest = steps.Add;
            Assert.AreEqual(PlacingHold.Follow, WorldClassResolver.HoldOf(null, Host.Record(WallRegistrations.AppWorld)), "precondition: the framework's Follow");
            int undo = _window.UndoStepsLeft;
            Pick(WorldRows.HoldLabel, WorldClassResolver.Stay);
            Assert.AreEqual("stay", Host.Record(WallRegistrations.AppWorld).placing.hold, "app/world.json › placing.hold");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(PlacingHold.Stay, WorldClassResolver.HoldOf(null, Host.Record(WallRegistrations.AppWorld)), "the rule reads it");
            Pick(WorldRows.HoldLabel, "reset");
            Assert.AreEqual("", Host.Record(WallRegistrations.AppWorld).placing.hold, "Reset: the framework's again");

            yield return Repaint();
            var row = _drawn.FirstOrDefault(d => d.id == WorldRows.AppHoldRow);
            Assert.AreEqual("press", row.family, "After it snaps draws its ▶");
            Assert.AreEqual(WorldRows.PlayFirst, row.value, "out of Play: Press Play first");
            Press(WorldRows.AppHoldRow);
            Assert.AreEqual(0, steps.Count, "greyed: nothing out of Play");
            WorldRows.PlayingForTest = () => true;
            foreach (int want in new[] { 0, 1, 2, 1 })
            {
                yield return Repaint();
                Assert.AreEqual(WorldRows.HoldWords[want], _drawn.First(d => d.id == WorldRows.AppHoldRow).value);
                Press(WorldRows.AppHoldRow);
                Assert.AreEqual(want, steps[steps.Count - 1], "the press does what its words say");
            }
            Assert.AreEqual(4, steps.Count, "once a press: lay, away, back, away");
        }

        [UnityTest]
        public IEnumerator AppTab_TheShares_InPercent_ABadPairWarns()
        {
            yield return Open("app", AppNode, AppPart);
            int undo = _window.UndoStepsLeft;
            Pick(WorldRows.KeepLabel, "40");
            Assert.AreEqual(0.4f, Host.Record(WallRegistrations.AppWorld).placing.keep_share, 1e-6, "typed in %, kept as a share");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Pick(WorldRows.BackLabel, "70");
            var k = WorldClassResolver.KeepOf(null, Host.Record(WallRegistrations.AppWorld));
            Assert.AreEqual(0.4, k.Keep, 1e-6);
            Assert.AreEqual(0.7, k.Back, 1e-6, "the rule reads both");
            Assert.IsFalse(WorldRows.WarnsPair(null, Host.Record(WallRegistrations.AppWorld)));
            Pick(WorldRows.BackLabel, "30");
            Assert.IsTrue(WorldRows.WarnsPair(null, Host.Record(WallRegistrations.AppWorld)), "back under keep: the warning");
            k = WorldClassResolver.KeepOf(null, Host.Record(WallRegistrations.AppWorld));
            Assert.AreEqual((0.5, 0.6), (k.Keep, k.Back), "and the framework's pair applies");
            var json = JsonUtility.ToJson(Host.Record(WallRegistrations.AppWorld));
            StringAssert.Contains("\"keep_share\":0.4", json);
        }

        [UnityTest]
        public IEnumerator Wall_25_AfterItSnaps_InheritsTheApps_ItsOwnWins_NoPlay()
        {
            yield return Open("global", WallNode, WallPart);
            Host.Record(WallRegistrations.AppWorld).placing = new WorldPlacing { hold = "stay" };
            yield return Repaint();
            Assert.AreEqual(PlacingHold.Stay, WorldClassResolver.HoldOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), "empty: the App tab's");
            Assert.IsFalse(_drawn.Any(d => d.id == WorldRows.WallHoldRow && d.family == "press"), "the ▶ lives on the App tab's row only");
            Pick(WorldRows.HoldLabel, WorldClassResolver.Follow);
            Assert.AreEqual("follow", Host.Record(WallRegistrations.World).placing.hold, "world.json › placing.hold");
            Assert.AreEqual(PlacingHold.Follow, WorldClassResolver.HoldOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), "the wall wins");
        }

        [UnityTest]
        public IEnumerator Library_51_ItsPlaceOnTheWall_PicksAPlaceByName_WritesItsSpotAddress()
        {
            var config = TestWall.Load();
            var records = WallDataStore.LoadAuthoring(TestPaths.WallData, null).Documents.Items(WallRegistrations.Media);
            string file = MediaRecordRows.Listed(config, records).Select(x => x.Record).FirstOrDefault(r => r.id == "" && r.kind == MediaRecordKinds.Picture)?.file;
            Assert.IsNotNull(file, "precondition: a card picture with no record yet");
            _window = new PoiEditorWindowHost(config, "_showPoiCardContent");
            OutlineFolds.SetNodeOpen("library.all-media", true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, null, true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, "file:" + file, true);
            _window.SetWindowField("_selectedTab", "library");
            yield return Repaint();
            Assert.Contains("Its place on the wall", _helps, "5.1 draws «Its place on the wall» under In the world (verb automatic)");

            int undo = _window.UndoStepsLeft;
            string spot = WorldMediaRule.Address("painting");
            POIEditorToolWindow.PopupPickForTest = label => label == "Its place on the wall" ? spot : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            POIEditorToolWindow.PopupPickForTest = null;
            var made = Host.Documents.Items(WallRegistrations.Media).Single(r => r.file == file);
            Assert.AreEqual(spot, made.world.w, "w:<place id>");
            Assert.AreEqual("painting", WorldMediaRule.Spot(made.world));
            Assert.AreEqual(WorldVerb.Snap, WorldMediaRule.Verb(made.world), "a spot and no verb: it fits (Snap)");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");

            POIEditorToolWindow.PopupPickForTest = label => label == "In the world" ? MediaWorldVerbs.Float : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            POIEditorToolWindow.PopupPickForTest = null;
            yield return Repaint();
            Assert.IsFalse(_helps.Contains("Its place on the wall"), "Floats: no place to pick");
            Assert.Contains("In the world", _helps, "the record is still drawn open");
        }
    }
}
