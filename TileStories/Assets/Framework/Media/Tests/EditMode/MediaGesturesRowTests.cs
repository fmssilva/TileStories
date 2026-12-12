using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Media;
using TileStories.Services;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // 1.2.12 > Gestures (U-MD2a): the table is drawn from the GestureMap, never typed again; one foldout per surface, names not keys;
    // read only, so drawing it writes nothing; 1.2.11 links to it
    [Category("Media")]
    public class MediaGesturesRowTests
    {
        private const string AppNode = "app.design-system.media-kit", GesturesRow = MediaKitRows.AppPrefix + "gestures";
        private PoiEditorWindowHost _window;

        [TearDown]
        public void TearDown()
        {
            EditorPartContext.Forget("ap:media");
            OutlineFolds.ForgetNode(AppNode);
            _window?.Close();
            _window = null;
        }

        [Test]
        public void EverySurfaceHasItsLines_TheMapsNonEmptyCells_ByName()
        {
            Assert.AreEqual(10, GestureMap.Surfaces.Count);
            foreach (string surface in GestureMap.Surfaces)
            {
                var lines = MediaKitRows.GestureLines(surface);
                var cells = GestureMap.Rows().Where(r => r.Surface == surface && r.Action != GestureMap.None).ToList();
                Assert.AreEqual(cells.Count, lines.Count, surface);
                for (int i = 0; i < lines.Count; i++)
                {
                    Assert.AreEqual(GestureMap.Name(cells[i].Gesture), lines[i].Gesture, surface);
                    Assert.AreEqual(GestureMap.Name(cells[i].Action), lines[i].Action, surface);
                }
                Assert.IsTrue(lines.All(l => !l.Gesture.Contains("_") && !l.Action.Contains("_")), surface + ": names, never keys");
            }
            CollectionAssert.DoesNotContain(MediaKitRows.GestureLines("model").Select(l => l.Gesture), GestureMap.Name("swipe_up"), "3D: the panel opens by its handle");
        }

        [UnityTest]
        public IEnumerator TheTable_DrawsOpenWithoutWriting()
        {
            EditorPartContext.SetOpen("ap:media", null, true);
            EditorPartContext.SetOpen("ap:media", GesturesRow, true);
            foreach (string surface in GestureMap.Surfaces) EditorPartContext.SetOpen("ap:media", GesturesRow + "." + surface, true);
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showPoiCardContent");
            OutlineFolds.SetNodeOpen(AppNode, true);
            _window.SetWindowField("_selectedTab", "app");
            yield return _window.WaitForRepaint();
            _window.PaintNow();
            _window.PaintNow();
            Assert.IsFalse(_window.Unsaved, "drawing the table writes nothing");
            Assert.AreEqual(0, _window.UndoStepsLeft);
        }

        [Test]
        public void TheIndex_HoldsTheTableOn1_2_12_AndTheLinkOn1_2_11()
        {
            string dir = Path.GetDirectoryName(Application.dataPath);
            string json = File.ReadAllText(Path.Combine(dir, "Assets/Framework/PoiEditor/EditorIndex.json"));
            StringAssert.Contains("\"" + GesturesRow + "\"", json);
            StringAssert.Contains("\"app.design-system.in-the-world.gestures\"", json);
        }
    }
}
