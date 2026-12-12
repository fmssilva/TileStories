using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The App tab's design-system drawers in the real POI Editor window.
    // App > 1.2 Design system and 1.3.1 Actions in the real POI Editor window: every part drawn open on the App tab without writing,
    // and an edit made through the window's own mutation scope is one Undo step that marks the wall unsaved and lands in app/design.json.
    [Category("Services")]
    public class DesignSystemEditorTabTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private static readonly string[] Parts = { "ap:tok", "ap:uicues", "ap:acts" };
        // Drawn from their rows in the index (EditorRowDrawersTests owns their rows)
        private static readonly string[] IndexParts = { "ap:look", "ap:type", "ap:frames", "ap:motion", "ap:fonts", "ap:icons", "ap:comp", "ap:fxdef" };
        private static readonly string[] Shows = { "_showTokens", "_showCues", "_showActions" };

        private PoiEditorWindowHost _window;
        // the config as loaded, before the first paint
        private string _jsonAtOpen;

        [TearDown]
        public void TearDown()
        {
            foreach (string part in IndexParts) EditorPartContext.SetOpen(part, null, false);
            _window?.Close();
        }

        private IEnumerator OpenAppTabAllOpen()
        {
            _window = new PoiEditorWindowHost(new WallConfigData { wall_id = "t" }, Shows[0]);
            _jsonAtOpen = JsonUtility.ToJson(_window.Config);
            _window.SetWindowField("_selectedTab", "app");
            foreach (string show in Shows) _window.SetWindowField(show, true);
            foreach (string part in IndexParts) EditorPartContext.SetOpen(part, null, true);
            // - every cue's inner foldout open too
            var inner = (Dictionary<string, bool>)typeof(POIEditorToolWindow).GetField("_designFoldouts", Instance).GetValue(_window.Editor);
            foreach (string id in UiCueRule.Ids.Select(i => "cue." + i)) inner[id] = true;
            yield return _window.WaitForRepaint();
            _window.PaintNow();
        }

        [Test]
        public void EveryDesignPart_HasItsDrawer()
        {
            foreach (string part in Parts)
                Assert.IsTrue(EditorPartRegistry.Drawers.ContainsKey(part), part + ": drawn by the Services drawer");
            foreach (string part in IndexParts)
            {
                Assert.IsFalse(EditorPartRegistry.Drawers.ContainsKey(part), part + ": no hand drawer");
                CollectionAssert.Contains(EditorIndex.Shared.IndexParts, part, part + ": drawn from its rows in the index");
            }
        }

        [UnityTest]
        public IEnumerator TheAppTab_DrawsEveryPartOpen_WithoutWriting()
        {
            yield return OpenAppTabAllOpen();
            _window.PaintNow();
            Assert.AreEqual(_jsonAtOpen, JsonUtility.ToJson(_window.Config), "drawing never writes (an empty start style stays empty)");
            Assert.IsFalse(_window.Unsaved, "...nothing unsaved");
            Assert.AreEqual(0, _window.UndoStepsLeft, "...and leaves no Undo step");
        }

        // MD-384: a design.json saved before the snap cues has 6 entries; opening the Cues part reads the other two as defaults and writes nothing
        [UnityTest]
        public IEnumerator ADesignJsonSavedBefore_ShowsTheNewCuesAsDefaults_AndDrawingWritesNothing()
        {
            _window = new PoiEditorWindowHost(new WallConfigData { wall_id = "t" }, Shows[1]);
            var family = TileStories.AppShell.AppShellRegistrations.Design;
            var design = _window.Record(family);
            design.cues = new UiCueSettings { cues = UiCue.Defaults().Take(6).ToList() };
            string before = TileStories.Editor.CanonicalJsonWriter.RecordText(design, family);
            _window.SetWindowField("_selectedTab", "app");
            foreach (string show in Shows) _window.SetWindowField(show, true);
            var inner = (Dictionary<string, bool>)typeof(POIEditorToolWindow).GetField("_designFoldouts", Instance).GetValue(_window.Editor);
            foreach (string id in UiCueRule.Ids.Select(i => "cue." + i)) inner[id] = true;
            yield return _window.WaitForRepaint();
            _window.PaintNow();
            _window.PaintNow();
            Assert.AreEqual(6, _window.Record(family).cues.cues.Count, "the list stays as it was saved");
            Assert.AreEqual(before, TileStories.Editor.CanonicalJsonWriter.RecordText(_window.Record(family), family), "drawing wrote nothing");
            Assert.IsFalse(_window.Unsaved, "...nothing unsaved");
            Assert.AreEqual(0, _window.UndoStepsLeft, "...no Undo step");
            Assert.IsNotNull(UiCueRule.Find(_window.Record(family).cues, UiCueRule.Snapped), "yet the cue plays from its default");
            Assert.IsFalse(UiCueRule.IsOwn(_window.Record(family).cues, UiCueRule.Snapped));
        }

        [UnityTest]
        public IEnumerator AnEdit_IsOneUndoStep_InAppDesignJson_AndUndoTakesItBack()
        {
            yield return OpenAppTabAllOpen();
            var apply = typeof(POIEditorToolWindow).GetMethod("ApplyPopupEdit", Instance);
            Assert.IsNotNull(apply, "precondition: the window's popup edit scope");
            int before = _window.UndoStepsLeft;
            var family = TileStories.AppShell.AppShellRegistrations.Design;
            apply.Invoke(_window.Editor, new object[] { (Action)(() => _window.Record(family).motion_reduced = "cut") });
            Assert.AreEqual(before + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.IsTrue(_window.Unsaved, "the wall is unsaved");
            StringAssert.Contains("\"motion_reduced\": \"cut\"", TileStories.Editor.CanonicalJsonWriter.RecordText(_window.Record(family), family),
                "it lands in app/design.json");
            yield return _window.PressUndo();
            Assert.AreEqual("fade", _window.Record(family).motion_reduced, "Undo takes it back");
        }
    }
}
