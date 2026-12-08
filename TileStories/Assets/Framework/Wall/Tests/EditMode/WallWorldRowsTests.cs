// The world rows on the real window: own value, one Undo step, Reset
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The world container's rows on the real window (WorldRows, Inherit): a client's empty field inherits; a value typed becomes its own in
    // its record (On tap's app/on-tap.json from 2.7, the wall's world.json from 2.5), one Undo step; Reset empties it again
    [Category("Wall")]
    public class WallWorldRowsTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private static readonly string[] Parts = { "g:world", "wc:ontap" };
        private static readonly string[] Nodes = { "global.orientation-lod-zoom-displacement", "global.on-tap" };
        private PoiEditorWindowHost _window;

        private IEditorPartHost Host => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);

        [SetUp]
        public void SetUp()
        {
            foreach (var p in Parts) EditorPartContext.SetOpen(p, null, true);
        }

        [TearDown]
        public void TearDown()
        {
            Inherit.PickForTest = null;
            foreach (var p in Parts) EditorPartContext.SetOpen(p, null, false);
            foreach (var n in Nodes) OutlineFolds.ForgetNode(n);
            _window?.Close();
            _window = null;
        }

        // Only the node under test open: a label two nodes share (Size (cm) in 2.5's classes and in 2.7) is picked in one place
        private static void Show(string node)
        {
            foreach (var n in Nodes) OutlineFolds.SetNodeOpen(n, n == node);
        }

        private void Pick(string label, string value)
        {
            Inherit.PickForTest = l => l == label ? value : null;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            Inherit.PickForTest = null;
        }

        [UnityTest]
        public IEnumerator AFieldTyped_IsItsOwn_OneUndoStep_AndResetInheritsAgain()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showGlobalMarker");
            Show("global.on-tap");  // after the host: it opens on the level, the folds set here are this test's
            _window.SetWindowField("_selectedTab", "global");
            yield return _window.WaitForRepaint();
            var tap = Host.Record(WallRegistrations.OnTap).world;
            var world = Host.Record(WallRegistrations.World);
            Assert.IsFalse(WorldCell.IsSet(tap.size_cm) || WorldCell.IsSet(world.band_margin), "precondition: the shipped wall sets neither");

            int undo = _window.UndoStepsLeft;
            Pick("Size (cm)", "45");
            Assert.AreEqual(45f, Host.Record(WallRegistrations.OnTap).world.size_cm, "2.7: the typed size is On tap's own");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.IsTrue(_window.Unsaved);
            Pick("Size (cm)", "47");
            Assert.AreEqual(45f, Host.Record(WallRegistrations.OnTap).world.size_cm, "snapped to the row's 5 cm step");
            Pick("Size (cm)", "reset");
            Assert.IsFalse(WorldCell.IsSet(Host.Record(WallRegistrations.OnTap).world.size_cm), "Reset: empty, it inherits 60 again");

            Show("global.orientation-lod-zoom-displacement");
            yield return _window.WaitForRepaint();
            Pick("Screen band margin (px)", "24");
            Assert.AreEqual(24f, Host.Record(WallRegistrations.World).band_margin, "2.5: the wall's world.json rule");
            yield return _window.PressUndo();
            Assert.IsFalse(WorldCell.IsSet(Host.Record(WallRegistrations.World).band_margin), "Undo empties it again");
        }
    }
}
