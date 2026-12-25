// 1.2.8 › Off the wall and 2.5: one real pick per row.
// Fades after, Ask after, Found notice for (own value in s, one Undo step, Reset; the wall's wins), the ▶ (greyed until Play, then the next state: Start, Lost, Continued, Found), the words read only.
// Picks ride on the window's TestPick command (Inherit.PickForTest, EditorRowDrawers.PickForTest).
using System.Collections;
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
    public class OffWallEditorTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string AppNode = "app.design-system.in-the-world", AppPart = "ap:world", WallNode = "global.orientation-lod-zoom-displacement", WallPart = "g:world";
        private const string Label = "Ask after (s)";
        private readonly System.Collections.Generic.List<(string id, string family, string label, string help, string value)> _drawn = new();
        private PoiEditorWindowHost _window;
        private int _played;

        private IEditorPartHost Host => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);

        [SetUp]
        public void SetUp()
        {
            _drawn.Clear();
            _played = 0;
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            WorldRows.OffWallForTest = () => { _played++; return true; };
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            Inherit.PickForTest = null;
            WorldRows.PlayingForTest = null;
            WorldRows.OffWallForTest = null;
            foreach (var p in new[] { AppPart, WallPart }) EditorPartContext.SetOpen(p, null, false);
            foreach (var n in new[] { AppNode, WallNode }) OutlineFolds.ForgetNode(n);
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
            _window.PaintNow();
        }

        private void Type(string value, string label = Label)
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
        public IEnumerator AppTab_AskAfter_OwnInSeconds_OneUndo_Reset_ThePlayLosesTheWall_TheWordsShown()
        {
            yield return Open("app", AppNode, AppPart);
            var app = Host.Record(WallRegistrations.AppWorld);
            Assert.IsFalse(WorldCell.IsSet(app.off_wall?.ask_after_s ?? WorldCell.Empty), "precondition: the app ships none (the framework's 2 s)");
            Assert.AreEqual(WallViewRule.AskAfterS, WorldClassResolver.AskAfterOf(null, app), 1e-9);
            Assert.AreEqual(2.0, WallViewRule.AskAfterS, 1e-9, "the decided 2 s");

            int undo = _window.UndoStepsLeft;
            Type("4");
            Assert.AreEqual(4f, Host.Record(WallRegistrations.AppWorld).off_wall.ask_after_s, 1e-6, "its own value in s");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(4.0, WorldClassResolver.AskAfterOf(null, Host.Record(WallRegistrations.AppWorld)), 1e-6, "the rule reads it");
            Type("reset");
            Assert.IsFalse(WorldCell.IsSet(Host.Record(WallRegistrations.AppWorld).off_wall.ask_after_s), "Reset: the framework's again");

            yield return Repaint();
            var what = _drawn.FirstOrDefault(d => d.id == WorldRows.OffWallRow);
            Assert.AreEqual("press", what.family, "What happens draws with its ▶");
            Assert.AreEqual(WorldRows.PlayFirst, what.value, "out of Play: Press Play first");
            Press(WorldRows.OffWallRow);
            Assert.AreEqual(0, _played, "greyed: nothing out of Play");
            WorldRows.PlayingForTest = () => true;
            yield return Repaint();
            Assert.AreEqual(WorldRows.PlayOf(WorldStatesDemo.OffWallNext), _drawn.First(d => d.id == WorldRows.OffWallRow).value, "the ▶ names the state it plays next");
            Press(WorldRows.OffWallRow);
            Assert.AreEqual(1, _played, "in Play the ▶ plays the stage, once a press");

            var words = _drawn.FirstOrDefault(d => d.id == WorldRows.OffWallWordsRow);
            Assert.AreEqual("passive", words.family, "the words are read only");
            StringAssert.Contains("Wall lost", words.value);
            StringAssert.Contains("Point your phone at the wall to see everything again.", words.value);
            Assert.AreEqual("Continue on screen", AppWords.Get("off_wall_screen"));
            Assert.AreEqual("Continue as you are", AppWords.Get("off_wall_continue"));
            Assert.AreEqual("Point at the wall to see everything again", AppWords.Get("off_wall_point"));
            Assert.AreEqual("Wall found. AR is working again.", AppWords.Get("ar_found"));
            Assert.AreEqual("OK", AppWords.Get("ar_found_ok"));
        }

        [UnityTest]
        public IEnumerator AppTab_FadesAfter_And_FoundNoticeFor_OwnInSeconds_OneUndoEach_TheRulesReadThem()
        {
            yield return Open("app", AppNode, AppPart);
            var app = Host.Record(WallRegistrations.AppWorld);
            Assert.AreEqual(1.0, WorldClassResolver.FadeAfterOf(null, app), 1e-9, "the framework's 1 s");
            Assert.AreEqual(4.0, WorldClassResolver.FoundForOf(null, app), 1e-9, "the framework's 4 s");
            int undo = _window.UndoStepsLeft;
            Type("2", "Fades after (s)");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(2.0, WorldClassResolver.FadeAfterOf(null, Host.Record(WallRegistrations.AppWorld)), 1e-6);
            Type("6", "Found notice for (s)");
            Assert.AreEqual(undo + 2, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(6.0, WorldClassResolver.FoundForOf(null, Host.Record(WallRegistrations.AppWorld)), 1e-6);
            var json = JsonUtility.ToJson(Host.Record(WallRegistrations.AppWorld).off_wall);
            StringAssert.Contains("\"fade_after_s\":2", json);
            StringAssert.Contains("\"found_s\":6", json);
        }

        [UnityTest]
        public IEnumerator Wall_25_OverridesTheAppsAskAfter_SameShape_EmptyInheritsIt()
        {
            yield return Open("global", WallNode, WallPart);
            Host.Record(WallRegistrations.AppWorld).off_wall = new WorldOffWall { ask_after_s = 5f };
            yield return Repaint();
            Assert.AreEqual(5.0, WorldClassResolver.AskAfterOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), 1e-6, "empty: the App tab's");
            int undo = _window.UndoStepsLeft;
            Type("3");
            Assert.AreEqual(3f, Host.Record(WallRegistrations.World).off_wall.ask_after_s, 1e-6, "2.5: the wall's world.json, the same shape");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(3.0, WorldClassResolver.AskAfterOf(Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), 1e-6, "the wall wins");
            var json = JsonUtility.ToJson(Host.Record(WallRegistrations.World));
            StringAssert.Contains("\"ask_after_s\":3", json, "world.json › off_wall.ask_after_s");
            Assert.AreEqual(3f, JsonUtility.FromJson<WorldDocument>(json).off_wall.ask_after_s, 1e-6, "round trip");
        }
    }
}
