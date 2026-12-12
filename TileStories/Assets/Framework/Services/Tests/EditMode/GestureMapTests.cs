using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The one gesture table (U-MD2a, MD-383): every cell, the rules that hold across it, and the names.
    [Category("Services")]
    public class GestureMapTests
    {
        // surface: swipe drag drag_zoomed pinch double_tap swipe_up tap tap_point back  ("-" = none)
        private static readonly (string Surface, string Row)[] Expected =
        {
            ("picture", "next_item - move_then_next zoom zoom_toggle open_panel - open_point back_one_level"),
            ("then_now", "- slide_handle move zoom zoom_toggle open_panel - open_point back_one_level"),
            ("video", "next_item - - zoom - open_panel - - back_one_level"),
            ("audio", "next_item - - - - open_panel - - back_one_level"),
            ("animation", "next_item - - zoom - open_panel - - back_one_level"),
            ("model", "- turn - zoom entry_view - - open_point back_one_level"),
            ("panorama", "- look - zoom entry_view - - open_point back_one_level"),
            ("grid", "- - - columns - - open_item - back_one_level"),
            ("item_bar", "next_item - - - - - open_item - back_one_level"),
            ("world_piece", "- move - size - - - - back_one_level"),
        };

        [Test]
        public void EveryCell_IsTheDecidedOne()
        {
            Assert.AreEqual(10, GestureMap.Surfaces.Count);
            Assert.AreEqual(9, GestureMap.Gestures.Count);
            foreach (var (surface, row) in Expected)
            {
                var cells = row.Split(' ');
                for (int g = 0; g < cells.Length; g++)
                    Assert.AreEqual(cells[g] == "-" ? GestureMap.None : cells[g], GestureMap.Action(surface, GestureMap.Gestures[g]), surface + " / " + GestureMap.Gestures[g]);
            }
            Assert.AreEqual(90, GestureMap.Rows().Count, "10 surfaces x 9 gestures, in table order");
            Assert.AreEqual(("picture", "swipe", "next_item"), GestureMap.Rows()[0]);
        }

        [Test]
        public void TheDataExamples_Hold()
        {
            Assert.AreEqual("none", GestureMap.Action("model", "swipe_up"), "3D: the vertical drag tilts, the panel opens by its handle");
            Assert.AreEqual("columns", GestureMap.Action("grid", "pinch"));
            Assert.AreEqual("none", GestureMap.Action("then_now", "swipe"));
            Assert.AreEqual("size", GestureMap.Action("world_piece", "pinch"));
            Assert.AreEqual("none", GestureMap.Action("nowhere", "pinch"), "an unknown surface");
            Assert.AreEqual("none", GestureMap.Action("picture", "shake"), "an unknown gesture");
            Assert.AreEqual("none", GestureMap.Action(null, null));
        }

        [Test]
        public void EverySurface_GoesBack_AndOnlyFourOpenPoints()
        {
            foreach (var s in GestureMap.Surfaces) Assert.AreEqual("back_one_level", GestureMap.Action(s, "back"), s);
            CollectionAssert.AreEquivalent(new[] { "picture", "then_now", "model", "panorama" },
                GestureMap.Surfaces.Where(s => GestureMap.Action(s, "tap_point") != GestureMap.None), "one tap-a-point row each, ready for the links study");
            foreach (var s in new[] { "picture", "then_now", "model", "panorama" }) Assert.AreEqual("open_point", GestureMap.Action(s, "tap_point"));
        }

        [Test]
        public void EveryKey_HasAName_NeverTheKey()
        {
            var keys = GestureMap.Surfaces.Concat(GestureMap.Gestures).Concat(GestureMap.Rows().Select(r => r.Action)).Distinct().ToList();
            foreach (var k in keys)
            {
                string name = GestureMap.Name(k);
                Assert.IsNotEmpty(name, k);
                Assert.AreNotEqual(k, name, k + ": a name, never the key");
                Assert.IsFalse(name.Contains("_"), k + ": " + name);
            }
            Assert.AreEqual("Photo", GestureMap.Name("picture"));
            Assert.AreEqual("Zoom 1x / 2x", GestureMap.Name("zoom_toggle"));
            Assert.AreEqual("Back one level", GestureMap.Name("back_one_level"));
        }
    }
}
