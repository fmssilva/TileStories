// 1.2.8 Place states and At once on the real window.
// 1.2.8 › Place states and At once on the real window: read-only, from the rules; ▶ greyed until Play. In Play the ▶ shows the next state on the running wall (WorldStatesDemo; its print is WorldLayerHoldSceneTests'). U-WC2-8f: At once › Overlap · Overlap at most (%, a bad pair warns) · In front by (cm), one Undo step each, 2.5 inherits; the At once ▶ lays one case a press. U-WC2-SELECT-1: At once › Which stay (WorldKeepRule.Line) and its ▶ Who stays.
// A press is EditorRowDrawers.PickForTest and a typed value Inherit.PickForTest, as every row test; Play is WorldRows.PlayingForTest.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldContainerEditorTests
    {
        private const string Node = "app.design-system.in-the-world", Part = "ap:world", WallNode = "global.orientation-lod-zoom-displacement", WallPart = "g:world";
        private IEditorPartHost Host => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(_window.Editor);
        private readonly List<(string id, string family, string label, string help, string value)> _drawn = new();
        private PoiEditorWindowHost _window;
        private int _played;

        [SetUp]
        public void SetUp()
        {
            _drawn.Clear();
            _played = 0;
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            EditorPartContext.SetOpen(Part, null, true);
            WorldRows.PlayForTest = () => { _played++; return PlaceState.OnTap; };
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            WorldRows.PlayingForTest = null;
            WorldRows.PlayForTest = null;
            WorldRows.AtOnceForTest = null;
            WorldRows.WhoStaysForTest = null;
            Inherit.PickForTest = null;
            EditorPartContext.SetOpen(Part, null, false);
            EditorPartContext.SetOpen(WallPart, null, false);
            OutlineFolds.ForgetNode(Node);
            OutlineFolds.ForgetNode(WallNode);
            _window?.Close();
            _window = null;
        }

        private IEnumerator Open()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            OutlineFolds.SetNodeOpen(Node, true);
            _window.SetWindowField("_selectedTab", "app");
            yield return Repaint();
        }

        private void Pick(string label, string value)
        {
            Inherit.PickForTest = l => l == label ? value : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            Inherit.PickForTest = null;
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _drawn.Clear();
            _window.PaintNow();
        }

        private void Press(string rowId)
        {
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == rowId ? shown : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            EditorRowDrawers.PickForTest = null;
        }

        [UnityTest]
        public IEnumerator PlaceStatesAndAtOnce_ReadOnlyFromTheRules_ThePlayButtonGreyedUntilPlay()
        {
            yield return Open();
            var states = _drawn.FirstOrDefault(d => d.id == WorldRows.StatesRow);
            Assert.AreEqual("press", states.family, "1.2.8 › Place states draws with its ▶");
            Assert.AreEqual(WorldRows.PlayFirst, states.value, "out of Play: Press Play first");
            var atOnce = _drawn.FirstOrDefault(d => d.id == WorldRows.AtOnceRow);
            Assert.AreEqual("passive", atOnce.family, "At once is read only");
            StringAssert.Contains("Snap 1", atOnce.value);
            StringAssert.Contains("Float 10", atOnce.value);
            Assert.AreEqual(WorldRows.AtOnce(), atOnce.value, "the rule's caps");
            foreach (var s in PlaceGroupRule.States)
                StringAssert.Contains("Identity ", WorldRows.StateLine(s), "each state's line names its children");
            StringAssert.Contains("the wall inert", WorldRows.StateLine(PlaceState.Handling));

            Press(WorldRows.StatesRow);
            Assert.AreEqual(0, _played, "greyed: the press does nothing out of Play");

            WorldRows.PlayingForTest = () => true;
            yield return Repaint();
            Assert.AreEqual(WorldRows.PlayWords, _drawn.First(d => d.id == WorldRows.StatesRow).value, "in Play: the next state");
            Press(WorldRows.StatesRow);
            Assert.AreEqual(1, _played, "in Play the ▶ shows the next state, once a press");
        }

        [UnityTest]
        public IEnumerator PlacingHints_CelebrateAgain_ReadOnlySoft()
        {
            yield return Open();
            var again = _drawn.FirstOrDefault(d => d.id == WorldRows.AgainRow);
            Assert.AreEqual("passive", again.family, "1.2.8 › Placing hints › Celebrate again is read only");
            StringAssert.Contains("Celebrate again", again.label);
            Assert.AreEqual("Soft", again.value, "from the rule: a later snap's party");
            Assert.AreEqual(SnapParty.Soft.ToString(), WorldRows.Again());
        }

        [UnityTest]
        public IEnumerator AtOnce_OverlapAndInFrontBy_OwnValues_OneUndo_ABadPairWarns_ThePlayLaysOneCaseAPress()
        {
            yield return Open();
            var app = Host.Record(WallRegistrations.AppWorld);
            Assert.IsTrue(app.arrange == null || app.arrange.IsEmpty, "precondition: the app ships no arrange (the framework's)");
            int undo = _window.UndoStepsLeft;
            Pick(WorldRows.OverlapLabel, "20");
            Assert.AreEqual(0.2f, Host.Record(WallRegistrations.AppWorld).arrange.overlap, 1e-6, "typed in %, kept as a share");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Pick(WorldRows.OverlapMaxLabel, "60");
            Pick(WorldRows.StepLabel, "15");
            Pick(WorldRows.MinLabel, "4");
            Pick(WorldRows.AtMostLabel, "6");
            var a = WorldClassResolver.ArrangeOf(null, Host.Record(WallRegistrations.AppWorld));
            Assert.AreEqual((0.2, 0.6, 15.0, 4.0, 6), (System.Math.Round(a.Overlap, 4), System.Math.Round(a.Max, 4), System.Math.Round(a.LayerCm, 4), System.Math.Round(a.MinCm, 4), a.AtMost),
                "the rule reads all five");
            Assert.IsFalse(WorldRows.WarnsOverlap(null, Host.Record(WallRegistrations.AppWorld)));
            Pick(WorldRows.OverlapMaxLabel, "10");
            Assert.IsTrue(WorldRows.WarnsOverlap(null, Host.Record(WallRegistrations.AppWorld)), "at most under Overlap: the warning");
            Assert.AreEqual(ArrangeShares.Default.Max, WorldClassResolver.ArrangeOf(null, Host.Record(WallRegistrations.AppWorld)).Max, 1e-6, "and the framework's pair applies");
            StringAssert.Contains("\"arrange\":{\"overlap\":0.2", JsonUtility.ToJson(Host.Record(WallRegistrations.AppWorld)), "app/world.json › arrange");

            var cases = new List<int>();
            WorldRows.AtOnceForTest = i => { cases.Add(i); return true; };
            yield return Repaint();
            var row = _drawn.First(d => d.id == WorldRows.AtOnceRow && d.family == "press");
            Assert.AreEqual(WorldRows.PlayFirst, row.value, "out of Play: Press Play first");
            Press(WorldRows.AtOnceRow);
            Assert.AreEqual(0, cases.Count, "greyed: nothing out of Play");
            WorldRows.PlayingForTest = () => true;
            for (int i = 0; i < WorldStatesDemo.AtOnceCases.Length + 1; i++)
            {
                yield return Repaint();
                int want = i % WorldStatesDemo.AtOnceCases.Length;
                StringAssert.Contains(WorldStatesDemo.AtOnceCases[want].Name, _drawn.First(d => d.id == WorldRows.AtOnceRow && d.family == "press").value, "the ▶ names the case it lays");
                Press(WorldRows.AtOnceRow);
                Assert.AreEqual(want, cases[cases.Count - 1], "one case a press, in order, then round again");
            }
        }

        [UnityTest]
        public IEnumerator WhichStay_ReadOnlyFromTheKeepRule_ThePlayLaysOneFlowAPress_GreyedUntilPlay()
        {
            yield return Open();
            var which = _drawn.First(d => d.id == WorldRows.WhichStayRow && d.family == "passive");
            Assert.AreEqual(WorldKeepRule.Line, which.value, "the rule's ladder in one line");
            StringAssert.Contains("Which stay", which.label);
            var cases = new List<int>();
            WorldRows.WhoStaysForTest = i => { cases.Add(i); return true; };
            Assert.AreEqual(WorldRows.PlayFirst, _drawn.First(d => d.id == WorldRows.WhichStayRow && d.family == "press").value, "out of Play: Press Play first");
            Press(WorldRows.WhichStayRow);
            Assert.AreEqual(0, cases.Count, "greyed: nothing out of Play");
            WorldRows.PlayingForTest = () => true;
            yield return Repaint();
            int start = System.Array.FindIndex(WorldStatesDemo.KeepCases, c => _drawn.First(d => d.id == WorldRows.WhichStayRow && d.family == "press").value.Contains(c.Name));
            Assert.GreaterOrEqual(start, 0, "the ▶ names a Who stays case");
            for (int i = 0; i < WorldStatesDemo.KeepCases.Length + 1; i++)
            {
                yield return Repaint();
                int want = (start + i) % WorldStatesDemo.KeepCases.Length;
                StringAssert.Contains(WorldRows.WhoStaysWords + " (" + WorldStatesDemo.KeepCases[want].Name, _drawn.First(d => d.id == WorldRows.WhichStayRow && d.family == "press").value);
                Press(WorldRows.WhichStayRow);
                Assert.AreEqual(want, cases[cases.Count - 1], "one flow a press, in order, then round again");
            }
        }

        [UnityTest]
        public IEnumerator Wall_25_AtOnce_InheritsTheApps_ItsOwnWins_NoPlay()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            EditorPartContext.SetOpen(WallPart, null, true);
            OutlineFolds.SetNodeOpen(WallNode, true);
            _window.SetWindowField("_selectedTab", "global");
            yield return Repaint();
            Host.Record(WallRegistrations.AppWorld).arrange = new WorldArrange { step_cm = 20f };
            yield return Repaint();
            Assert.IsFalse(_drawn.Any(d => d.id == WorldRows.AtOnceRow), "the ▶ lives on the App tab only");
            Assert.AreEqual(20, WorldClassResolver.ArrangeOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)).LayerCm, 1e-6, "empty: the App tab's");
            Pick(WorldRows.StepLabel, "5");
            Assert.AreEqual(5f, Host.Record(WallRegistrations.World).arrange.step_cm, 1e-6, "world.json › arrange.step_cm");
            Assert.AreEqual(5, WorldClassResolver.ArrangeOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)).LayerCm, 1e-6, "the wall wins");
        }
    }
}
