using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The POI Editor's undo per document (`_6.3_M1_Data_Kit/undo_and_io.md` section 2), on the real LivingRoom: an edit on one place is
    // one place entry (a small fraction of the wall), an inserted place undoes in one step with place_order and its file, a gesture is
    // one step, the cap drops the oldest steps, and the window's scope never compares on Layout or Repaint.
    [Category("PoiEditor")]
    public class DocumentHistoryTests
    {
        private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        private static IReadOnlyDictionary<string, string> Docs(WallConfigData config) => WallDataFiles.DocumentTexts(JsonUtility.ToJson(config));

        [Test]
        public void AnEditOnOnePlace_RecordsOnlyThatPlace_UnderATenthOfTheWall()
        {
            var config = TestWall.Load();
            var before = Docs(config);
            // - an ordinary place (a category neighbour): the two showcase cards hold most of the wall's bytes (`_6.3` SIZES)
            config.pois.Single(p => p.id == "camera_military").name = PlaceText.Words("The barracks, renamed");
            var history = new DocumentHistory();

            var step = history.Record(before, Docs(config), gesture: null);

            CollectionAssert.AreEqual(new[] { "places/camera_military.json" }, step.Keys.ToList(), "only the place's document");
            long wall = JsonUtility.ToJson(config).Length * 2L * 2L;   // a whole-wall step held before and after, in UTF-16
            Assert.Less(step.Bytes, wall / 10, "the step is under a tenth of what a whole-wall step held");
        }

        [Test]
        public void InsertingAPlace_UndoesInOneStep_ThePlaceOrderAndTheFile()
        {
            var config = TestWall.Load();
            var before = Docs(config);
            config.pois.Add(new POIData { id = "new_place", name = PlaceText.Words("A new place") });
            var history = new DocumentHistory();
            var step = history.Record(before, Docs(config), null);

            CollectionAssert.AreEquivalent(new[] { "places/new_place.json", WallDataFileMap.WallFile }, step.Keys.ToList(),
                "one compound step: the new file and place_order");
            Assert.IsNull(step.Entries.Single(e => e.Key == "places/new_place.json").Before, "the file did not exist before");

            var undone = WallDataFiles.AssembleTexts(DocumentHistory.Applied(Docs(config), history.Undo(), undo: true));
            Assert.IsFalse(undone.pois.Any(p => p.id == "new_place"), "undo removes the place");
            Assert.AreEqual(JsonUtility.ToJson(TestWall.Load()), JsonUtility.ToJson(undone), "and gives back the wall exactly");
            var redone = WallDataFiles.AssembleTexts(DocumentHistory.Applied(Docs(undone), history.Redo(), undo: false));
            Assert.AreEqual("new_place", redone.pois.Last().id, "redo puts it back at the end of the order");
        }

        [Test]
        public void OneGesture_IsOneStep_AndAGestureBackToWhereItStarted_LeavesNothing()
        {
            var history = new DocumentHistory();
            var a = new Dictionary<string, string> { ["markers.json"] = "{\"v\":1}" };
            var b = new Dictionary<string, string> { ["markers.json"] = "{\"v\":2}" };
            var c = new Dictionary<string, string> { ["markers.json"] = "{\"v\":3}" };

            history.Record(a, b, "text:7");
            history.Record(b, c, "text:7");
            Assert.AreEqual(1, history.Count, "typing in one field widens one step");
            Assert.AreEqual("{\"v\":3}", history.Undo().Entries[0].After, "the step ends where the typing ended");
            history.Redo();

            history.Record(c, a, "drag:9");
            history.Record(a, c, "drag:9");
            Assert.AreEqual(1, history.Count, "a drag that came back to where it started removes its step");
            history.Record(c, b, null);
            history.Record(b, c, null);
            Assert.AreEqual(3, history.Count, "one-shot edits are a step each");
        }

        [Test]
        public void TheCap_DropsTheOldestSteps()
        {
            var history = new DocumentHistory { CapBytes = 1000 };
            string Text(int n) => new string('x', 100) + n;
            for (int i = 0; i < 10; i++)
                history.Record(new Dictionary<string, string> { ["terms.json"] = Text(i) }, new Dictionary<string, string> { ["terms.json"] = Text(i + 1) }, null);
            Assert.LessOrEqual(history.Bytes, 1000, "the history stays under its cap");
            Assert.Less(history.Count, 10, "the oldest steps went");
            Assert.AreEqual(history.Count, history.UndoStepsLeft);
            Assert.AreEqual(Text(10), history.Undo().Entries[0].After, "the newest step is kept");
        }

        [Test]
        public void TheWindowsScope_NeverComparesOnLayoutOrRepaint_ButRecordsAClick()
        {
            var window = ScriptableObject.CreateInstance<POIEditorToolWindow>();
            var previous = Event.current;
            try
            {
                var t = typeof(POIEditorToolWindow);
                t.GetField("_config", Instance).SetValue(window, TestWall.Load());
                t.GetMethod("InitializeConfigHistory", Instance).Invoke(window, null);
                var scope = t.GetMethod("DrawConfigMutationScope", Instance);
                WallConfigData Config() => (WallConfigData)t.GetField("_config", Instance).GetValue(window);

                foreach (var type in new[] { EventType.Layout, EventType.Repaint })
                {
                    Event.current = new Event { type = type };
                    scope.Invoke(window, new object[] { (Action)(() => { }), false });
                    Assert.AreEqual(0, window.UndoStepsLeft, type + ": nothing compared, nothing recorded");
                }
                Event.current = new Event { type = EventType.MouseUp };
                scope.Invoke(window, new object[] { (Action)(() => Config().pois[0].summary = PlaceText.Words("clicked")), false });
                Assert.AreEqual(1, window.UndoStepsLeft, "a click's edit is one step");
                t.GetMethod("UndoConfigChange", Instance).Invoke(window, null);
                Assert.AreEqual(PlaceText.Editor(TestWall.Load().pois[0].summary), PlaceText.Editor(Config().pois[0].summary), "undo restores the place");
            }
            finally
            {
                Event.current = previous;
                UnityEngine.Object.DestroyImmediate(window);
            }
        }

        [Test]
        public void AWallThatCannotSplit_IsRecordedWhole_AndStillUndoes()
        {
            // - a test's hand-made wall: ids that are not file names (two places share one)
            var config = new WallConfigData { pois = new List<POIData> { new POIData { id = "Same Id" }, new POIData { id = "Same Id" } } };
            Assert.IsNull(WallDataFiles.DocumentTexts(JsonUtility.ToJson(config)), "precondition: it cannot split");
            var window = ScriptableObject.CreateInstance<POIEditorToolWindow>();
            try
            {
                var t = typeof(POIEditorToolWindow);
                t.GetField("_config", Instance).SetValue(window, config);
                t.GetMethod("InitializeConfigHistory", Instance).Invoke(window, null);
                t.GetMethod("DrawConfigMutationScope", Instance).Invoke(window, new object[] { (Action)(() => config.pois[1].name = PlaceText.Words("edited")), false });
                Assert.AreEqual(1, window.UndoStepsLeft);
                t.GetMethod("UndoConfigChange", Instance).Invoke(window, null);
                Assert.IsTrue(string.IsNullOrEmpty(PlaceText.Editor(((WallConfigData)t.GetField("_config", Instance).GetValue(window)).pois[1].name)), "undone");
            }
            finally { UnityEngine.Object.DestroyImmediate(window); }
        }
    }
}
