using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The typing harness survives a focus loss made on purpose on a known editor tick.
    // Also the real window's outline on the LivingRoom: the POIs node's count line.
    [Category("TestKit")]
    public class PoiEditorWindowHostTests
    {
        private PoiEditorWindowHost _window;
        private FocusThief _thief;

        private sealed class FocusThief : EditorWindow
        {
            private static readonly MethodInfo EndEditing = typeof(EditorGUI).GetMethod("EndEditingActiveTextField", BindingFlags.NonPublic | BindingFlags.Static);
            public Func<bool> StealWhen;
            public int Stolen;

            public void OnTick()
            {
                if (StealWhen == null || !StealWhen()) return;
                StealWhen = null;
                Stolen++;
                UnityBehind.Focus(this);
                EndEditing.Invoke(null, null);
            }
        }

        private static WallConfigData BadgeConfig() => new WallConfigData
        {
            pois = new List<POIData>(),
            marker_shape = "circle",
            marker_use_badge = true,
            badge_size_ratio = 0.36f,
            marker_outline_mode = "uniform",
            effect_defaults = new EffectDefaults(),
            hierarchy_levels = new List<HierarchyLevelEntry>(),
            category_styles = new List<CategoryStyleEntry>(),
            outline_levels = new List<OutlineLevelEntry>(),
            badge_categories = new List<BadgeCategoryEntry>
            {
                new BadgeCategoryEntry { key = "badge_1", label = PlaceText.Words("Old"), icon_key = "unknown", search_keywords = new List<string>() },
            },
        };

        private string Label => PlaceText.Editor(_window.Config.badge_categories[0].label);

        [SetUp]
        public void SetUp()
        {
            _thief = ScriptableObject.CreateInstance<FocusThief>();
            UnityBehind.ShowUtility(_thief);
            _thief.position = new Rect(40f, 40f, 160f, 80f);
            EditorApplication.update += _thief.OnTick;
        }

        [TearDown]
        public void TearDown()
        {
            EditorApplication.update -= _thief.OnTick;
            _window?.Close();
            _thief.Close();
            Assert.IsEmpty(Resources.FindObjectsOfTypeAll<FocusThief>(), "the test leaves no window behind (40-testing 4.2.3)");
        }

        private IEnumerator OpenAndProveATheftEndsEditing()
        {
            _window = new PoiEditorWindowHost(BadgeConfig(), "_showGlobalBadge");
            yield return _window.WaitForRepaint();
            _window.Click("Badge label#0", leftEdge: true);
            yield return _window.WaitForRepaint();
            Assert.IsTrue(EditorGUIUtility.editingTextField, "precondition: a click starts editing the cell");
            _thief.StealWhen = () => true;
            yield return _window.WaitForRepaint();
            Assert.AreEqual(1, _thief.Stolen, "precondition: the thief took focus");
            Assert.IsFalse(EditorGUIUtility.editingTextField, "precondition: another window taking focus ends the cell's editing session");
            _thief.Stolen = 0;
            yield return _window.ClickAway();
        }

        [UnityTest]
        public IEnumerator AFocusLossRightAfterTheClick_TheHarnessEntersTheCellAgain_AndTheWordIsOneUndoStep()
        {
            yield return OpenAndProveATheftEndsEditing();
            int stepsBefore = _window.UndoStepsLeft;

            _thief.StealWhen = () => EditorGUIUtility.editingTextField && Label == "Old";
            yield return _window.ReplaceText("Badge label#0", "Cracked");
            Assert.AreEqual(1, _thief.Stolen, "precondition: focus was really taken between the click and the typing");
            yield return _window.ClickAway();

            Assert.AreEqual("Cracked", Label, "every key of the word arrived");
            Assert.AreEqual(stepsBefore + 1, _window.UndoStepsLeft, "entering the cell a second time made no extra history step");
            yield return _window.PressUndo();
            Assert.AreEqual("Old", Label, "ONE Ctrl+Z takes the whole word back, as for a person typing it");
        }

        [UnityTest]
        public IEnumerator AFocusLossAsSoonAsTypingLanded_CommitsTheWholeWord()
        {
            yield return OpenAndProveATheftEndsEditing();
            int stepsBefore = _window.UndoStepsLeft;

            _thief.StealWhen = () => Label != "Old";
            yield return _window.ReplaceText("Badge label#0", "Cracked");
            Assert.AreEqual(1, _thief.Stolen, "precondition: focus was really taken as soon as typing landed");
            yield return _window.ClickAway();

            Assert.AreEqual("Cracked", Label, "the focus loss committed the WHOLE word, never a part of it");
            Assert.AreEqual(stepsBefore + 1, _window.UndoStepsLeft, "one word = one history step");
        }

        [UnityTest]
        public IEnumerator ThePlacesTab_ShowsTheWallsPoiCount_FromTheListsDrawer()
        {
            var titles = new List<string>();
            POIEditorToolWindow.OutlineTitleProbe = (title, chip) => titles.Add(title);
            try
            {
                var wall = TestWall.Load();
                Assert.AreEqual(26, wall.pois.Count, "precondition: the LivingRoom holds 26 POIs");
                _window = new PoiEditorWindowHost(wall, "_showGlobalMarker");
                _window.SetWindowField("_selectedTab", "places");
                yield return _window.WaitForRepaint();
            }
            finally
            {
                POIEditorToolWindow.OutlineTitleProbe = null;
            }
            Assert.IsTrue(titles.Any(t => t.StartsWith("3.3 ") && t.EndsWith("(26 POIs)")),
                "the POIs node reads \"(26 POIs)\": " + string.Join(" / ", titles.Distinct()));
        }
    }
}
