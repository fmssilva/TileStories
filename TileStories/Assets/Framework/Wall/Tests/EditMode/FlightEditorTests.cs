// 1.2.8 › Flight and 2.5: one real pick per row type.
// A time (own value in ms, one Undo step, Reset; the wall's wins; FlyOf reads app/world.json › fly), the ▶ (greyed until Play, then prints), What happens read only.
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
    public class FlightEditorTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string AppNode = "app.design-system.in-the-world", AppPart = "ap:world", WallNode = "global.orientation-lod-zoom-displacement", WallPart = "g:world";
        private string _label = "Printer (ms)";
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
            WorldRows.PrintForTest = () => { _played++; return true; };
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            Inherit.PickForTest = null;
            WorldRows.PlayingForTest = null;
            WorldRows.PrintForTest = null;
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

        private void Type(string value)
        {
            Inherit.PickForTest = l => l == _label ? value : null;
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
        public IEnumerator AppTab_EachTime_OwnInMs_OneUndo_Reset_TheThemesWhenEmpty_ThePlayPrints()
        {
            yield return Open("app", AppNode, AppPart);
            var app = Host.Record(WallRegistrations.AppWorld);
            Assert.IsTrue(app.fly == null || app.fly.IsEmpty, "precondition: the app ships none (the theme's 300/400/450)");
            foreach (var k in WorldFlyRule.Kinds)
            {
                _label = WorldRows.FlyNames[(int)k];
                int undo = _window.UndoStepsLeft;
                Type("550");
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step: " + _label);
                Assert.AreEqual(0.55, WorldClassResolver.FlyOf(k, null, Host.Record(WallRegistrations.AppWorld)), 1e-6, "FlyOf reads app/world.json › fly: " + _label);
                Type("reset");
                Assert.AreEqual(WorldFlyRule.Seconds(k), WorldClassResolver.FlyOf(k, null, Host.Record(WallRegistrations.AppWorld)), 1e-6, "Reset: the theme's again");
                yield return Repaint();
            }

            var what = _drawn.FirstOrDefault(d => d.id == WorldRows.FlightRow);
            Assert.AreEqual("press", what.family, "What happens draws with its ▶");
            Assert.AreEqual(WorldRows.PlayFirst, what.value, "out of Play: Press Play first");
            Press(WorldRows.FlightRow);
            Assert.AreEqual(0, _played, "greyed: nothing out of Play");
            WorldRows.PlayingForTest = () => true;
            yield return Repaint();
            Assert.AreEqual(WorldRows.PrintWords, _drawn.First(d => d.id == WorldRows.FlightRow).value);
            Press(WorldRows.FlightRow);
            Assert.AreEqual(1, _played, "in Play the ▶ opens the printer, once a press");
        }

        [UnityTest]
        public IEnumerator Wall_25_OverridesTheAppsTime_SameShape_EmptyInheritsIt()
        {
            yield return Open("global", WallNode, WallPart);
            Host.Record(WallRegistrations.AppWorld).fly = new WorldFly { print_ms = 700f };
            yield return Repaint();
            Assert.AreEqual(0.7, WorldClassResolver.FlyOf(FlyKind.Print, Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), 1e-6, "empty: the App tab's");
            _label = WorldRows.FlyNames[(int)FlyKind.Print];
            int undo = _window.UndoStepsLeft;
            Type("350");
            Assert.AreEqual(350f, Host.Record(WallRegistrations.World).fly.print_ms, 1e-6, "2.5: the wall's world.json, the same shape");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.AreEqual(0.35, WorldClassResolver.FlyOf(FlyKind.Print, Host.Record(WallRegistrations.World), Host.Record(WallRegistrations.AppWorld)), 1e-6, "the wall wins");
            var json = JsonUtility.ToJson(Host.Record(WallRegistrations.World));
            StringAssert.Contains("\"print_ms\":350", json, "world.json › fly.print_ms");
            Assert.AreEqual(350f, JsonUtility.FromJson<WorldDocument>(json).fly.print_ms, 1e-6, "round trip");
        }
    }
}
