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
        private static readonly string[] Parts = { "ap:look", "ap:tok", "ap:fonts", "ap:type", "ap:icons", "ap:frames", "ap:surf", "ap:comp", "ap:motion", "ap:uicues", "ap:acts" };
        private static readonly string[] Shows =
            { "_showLooks", "_showTokens", "_showFonts", "_showTypeRoles", "_showUiIcons", "_showFrames", "_showSurfaces", "_showComponents", "_showMotion", "_showCues", "_showActions" };

        private PoiEditorWindowHost _window;
        // the config as loaded, before the first paint
        private string _jsonAtOpen;

        [TearDown]
        public void TearDown() => _window?.Close();

        private IEnumerator OpenAppTabAllOpen()
        {
            _window = new PoiEditorWindowHost(new WallConfigData { wall_id = "t" }, Shows[0]);
            _jsonAtOpen = JsonUtility.ToJson(_window.Config);
            _window.SetWindowField("_selectedTab", "app");
            foreach (string show in Shows) _window.SetWindowField(show, true);
            // - every inner foldout open too (styles, token families, presets, cues)
            var inner = (Dictionary<string, bool>)typeof(POIEditorToolWindow).GetField("_designFoldouts", Instance).GetValue(_window.Editor);
            foreach (string id in new[] { "look.styles", "motion.presets" }.Concat(UiCueRule.Ids.Select(i => "cue." + i))) inner[id] = true;
            yield return _window.WaitForRepaint();
            _window.PaintNow();
        }

        [Test]
        public void EveryDesignPart_HasItsDrawer()
        {
            foreach (string part in Parts)
                Assert.IsTrue(EditorPartRegistry.Drawers.ContainsKey(part), part + ": drawn by the Services drawer");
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

        [UnityTest]
        public IEnumerator AnEdit_IsOneUndoStep_InAppDesignJson_AndUndoTakesItBack()
        {
            yield return OpenAppTabAllOpen();
            var apply = typeof(POIEditorToolWindow).GetMethod("ApplyPopupEdit", Instance);
            Assert.IsNotNull(apply, "precondition: the window's popup edit scope");
            int before = _window.UndoStepsLeft;
            apply.Invoke(_window.Editor, new object[] { (Action)(() => _window.Config.app_design.motion_reduced = "cut") });
            Assert.AreEqual(before + 1, _window.UndoStepsLeft, "one Undo step");
            Assert.IsTrue(_window.Unsaved, "the wall is unsaved");
            var texts = WallDataFiles.DocumentTexts(JsonUtility.ToJson(_window.Config));
            StringAssert.Contains("\"motion_reduced\":\"cut\"", texts[WallDataFileMap.AppDesignFile], "it lands in app/design.json");
            yield return _window.PressUndo();
            Assert.AreEqual("fade", _window.Config.app_design.motion_reduced, "Undo takes it back");
        }
    }
}
