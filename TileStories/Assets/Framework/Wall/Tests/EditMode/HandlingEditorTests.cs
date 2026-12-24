// 1.2.8 › Handling: each row writes app/world.json › handling; ▶ shows it.
// One real pick per row (its own value, one Undo step, Reset to the framework's; U-WC2-8h: Depth range, Move arrows hide after), the View and Depth popups and the ▶ (greyed until Play, then the Handling demo in the view and depth picked).
// Picks ride on the window's TestPick command (Inherit.PickForTest, EditorRowDrawers.PickForTest, POIEditorToolWindow.PopupPickForTest).
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class HandlingEditorTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string AppNode = "app.design-system.in-the-world", AppPart = "ap:world";
        private readonly System.Collections.Generic.List<(string id, string family, string label, string help, string value)> _drawn = new();
        private PoiEditorWindowHost _window;
        private DemoView? _shown;
        private DemoDepth? _deep;

        private IEditorPartHost Host => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);

        [SetUp]
        public void SetUp()
        {
            _drawn.Clear();
            _shown = null;
            _deep = null;
            EditorRowDrawers.DrawnProbe = (id, family, label, help, value) => _drawn.Add((id, family, label, help, value));
            WorldRows.HandleForTest = (v, d) => (_shown, _deep) = (v, d);
        }

        [TearDown]
        public void TearDown()
        {
            EditorRowDrawers.DrawnProbe = null;
            EditorRowDrawers.PickForTest = null;
            Inherit.PickForTest = null;
            POIEditorToolWindow.PopupPickForTest = null;
            WorldRows.PlayingForTest = null;
            WorldRows.HandleForTest = null;
            EditorPartContext.SetOpen(AppPart, null, false);
            OutlineFolds.ForgetNode(AppNode);
            _window?.Close();
            _window = null;
        }

        private IEnumerator Open()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            EditorPartContext.SetOpen(AppPart, null, true);
            OutlineFolds.SetNodeOpen(AppNode, true);
            _window.SetWindowField("_selectedTab", "app");
            yield return Repaint();
        }

        private IEnumerator Repaint()
        {
            yield return _window.WaitForRepaint();
            _drawn.Clear();
            _window.PaintNow();
        }

        private void Type(string label, string value)
        {
            Inherit.PickForTest = l => l == label ? value : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            Inherit.PickForTest = null;
        }

        private WorldHandling Stored => Host.Record(WallRegistrations.AppWorld).handling;

        private HandlingLimits Read => WorldClassResolver.HandlingOf(null, Host.Record(WallRegistrations.AppWorld));

        [UnityTest]
        public IEnumerator EachRow_WritesAppWorldJson_OneUndo_Reset()
        {
            yield return Open();
            Assert.IsTrue(Host.Record(WallRegistrations.AppWorld).handling?.IsEmpty ?? true, "precondition: the app ships no handling values");
            var cases = new (string label, string typed, System.Func<HandlingLimits, double> read, double want)[]
            {
                ("Smallest (x)", "0.5", l => l.SizeMin, 0.5),
                ("Largest (x)", "3", l => l.SizeMax, 3),
                ("Turn speed (deg per finger cm)", "20", l => l.DegPerCm, 20),
                ("Keeps turning for (s)", "0.5", l => l.InertiaS, 0.5),
                ("Tilt at most (deg)", "60", l => l.TiltMax, 60),
                ("Magnet: position (cm)", "5", l => l.MagnetCm, 5),
                ("Magnet: turn (deg)", "8", l => l.MagnetTwist, 8),
                ("Magnet: tilt (deg)", "2", l => l.MagnetTilt, 2),
                ("Magnet: size (%)", "20", l => l.MagnetScale, 0.2),
                ("Controls hide after (s)", "3", l => l.HideS, 3),
                ("Behind the wall at most (m)", "0.3", l => l.DepthMin, -0.3),
                ("In front at most (m)", "1.5", l => l.DepthMax, 1.5),
                ("Never nearer the camera (m)", "0.4", l => l.NearM, 0.4),
                ("Move arrows hide after (s)", "8", l => l.GizmoHideS, 8),
            };
            foreach (var (label, typed, read, want) in cases)
            {
                int undo = _window.UndoStepsLeft;
                Type(label, typed);
                Assert.AreEqual(want, read(Read), 1e-5, label + ": written and read by the rule");
                Assert.AreEqual(undo + 1, _window.UndoStepsLeft, label + ": one Undo step");
            }
            StringAssert.Contains("\"handling\":{\"size_min\":0.5", JsonUtility.ToJson(Host.Record(WallRegistrations.AppWorld)), "app/world.json › handling");
            Type("Largest (x)", "reset");
            Assert.AreEqual(HandlingLimits.SizeMaxDefault, Read.SizeMax, 1e-9, "Reset: the framework's again");
            Assert.IsFalse(WorldCell.IsSet(Stored.size_max));
            StringAssert.Contains("\"depth_behind_m\":0.3", JsonUtility.ToJson(Host.Record(WallRegistrations.AppWorld)), "app/world.json › handling › depth_behind_m");
            Type("In front at most (m)", "reset");
            Assert.AreEqual(HandlingLimits.DepthMaxDefault, Read.DepthMax, 1e-9, "Reset: the framework's 2 m again");
        }

        [UnityTest]
        public IEnumerator ThePlay_IsGreyedOutOfPlay_ThenShowsTheHandlingDemo_InTheViewAndDepthPicked()
        {
            yield return Open();
            var play = _drawn.FirstOrDefault(d => d.id == WorldRows.HandlingPlayRow);
            Assert.AreEqual("press", play.family, "the row draws with its ▶");
            Assert.AreEqual(WorldRows.PlayFirst, play.value);
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == WorldRows.HandlingPlayRow ? shown : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            Assert.IsNull(_shown, "greyed: nothing out of Play");
            EditorRowDrawers.PickForTest = null;
            WorldRows.PlayingForTest = () => true;
            yield return Repaint();
            POIEditorToolWindow.PopupPickForTest = label => label == "View" ? DemoView.Between.ToString() : label == "Depth" ? DemoDepth.Front.ToString() : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            POIEditorToolWindow.PopupPickForTest = null;
            yield return Repaint();
            Assert.AreEqual(WorldRows.HandleWords, _drawn.First(d => d.id == WorldRows.HandlingPlayRow).value);
            Assert.IsNull(_shown, "picking the view shows nothing yet");
            EditorRowDrawers.PickForTest = (row, shown) => row.Id == WorldRows.HandlingPlayRow ? shown : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            EditorRowDrawers.PickForTest = null;
            Assert.AreEqual(DemoView.Between, _shown, "in Play the ▶ shows the Handling demo from the view picked");
            Assert.AreEqual(DemoDepth.Front, _deep, "at the depth picked");
        }
    }
}
