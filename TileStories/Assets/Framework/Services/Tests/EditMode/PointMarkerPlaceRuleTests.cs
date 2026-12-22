using NUnit.Framework;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // PointMarkerPlaceRule (U-MD-B1-FIX): where a point's number stands.
    // Not chosen at its box's middle; the chosen one beside its gold frame (right, else left, else above, else below), never over the framed part, always inside the picture.
    [Category("Services")]
    public class PointMarkerPlaceRuleTests
    {
        private static readonly Vector2 Picture = new(360f, 240f);
        private const float Half = 16f, Gap = 2f;

        [Test]
        public void NotChosen_TheMiddle_KeptInside()
        {
            Assert.AreEqual(new Vector2(150f, 100f), PointMarkerPlaceRule.Middle(new Rect(100f, 50f, 100f, 100f), Picture, Half));
            Assert.AreEqual(new Vector2(Half, Half), PointMarkerPlaceRule.Middle(new Rect(0f, 0f, 4f, 4f), Picture, Half), "a box in the corner: the number stays whole on the picture");
        }

        [Test]
        public void Chosen_BesideTheFrame_RightFirst_ThenLeft_ThenAbove_ThenBelow()
        {
            var right = PointMarkerPlaceRule.Beside(new Rect(100f, 50f, 100f, 100f), Picture, Half, Gap);
            Assert.AreEqual(new Vector2(200f + Half + Gap, 50f + Half), right, "right of the frame, at its top corner");
            var left = PointMarkerPlaceRule.Beside(new Rect(250f, 50f, 105f, 100f), Picture, Half, Gap);
            Assert.AreEqual(new Vector2(250f - Half - Gap, 50f + Half), left, "no room on the right: the left");
            var above = PointMarkerPlaceRule.Beside(new Rect(10f, 100f, 340f, 100f), Picture, Half, Gap);
            Assert.AreEqual(new Vector2(350f - Half, 100f - Half - Gap), above, "as wide as the picture: above");
            var below = PointMarkerPlaceRule.Beside(new Rect(10f, 5f, 340f, 150f), Picture, Half, Gap);
            Assert.AreEqual(new Vector2(350f - Half, 155f + Half + Gap), below, "no room above: below");
        }

        [Test]
        public void Chosen_NeverOverTheFrame_AndAlwaysInside()
        {
            foreach (var box in new[] { new Rect(0f, 0f, 60f, 60f), new Rect(300f, 200f, 60f, 40f), new Rect(150f, 0f, 40f, 240f), new Rect(40f, 100f, 80f, 30f) })
            {
                var at = PointMarkerPlaceRule.Beside(box, Picture, Half, Gap);
                var drawn = new Rect(at.x - Half, at.y - Half, 2f * Half, 2f * Half);
                Assert.IsFalse(drawn.Overlaps(box), box + ": the number is beside the frame, not on it (" + at + ")");
                Assert.IsTrue(drawn.xMin >= 0f && drawn.yMin >= 0f && drawn.xMax <= Picture.x && drawn.yMax <= Picture.y, box + ": inside the picture (" + at + ")");
            }
        }

        [Test]
        public void InView_ANumberBeyondTheShownPart_WaitsAtItsEdge()
        {
            var view = new Rect(480f, 0f, 390f, 844f);
            Assert.AreEqual(new Vector2(480f + Half, 300f), PointMarkerPlaceRule.InView(new Vector2(200f, 300f), view, Half), "left of the view: at its left edge");
            Assert.AreEqual(new Vector2(870f - Half, 300f), PointMarkerPlaceRule.InView(new Vector2(1150f, 300f), view, Half), "right of it: at its right edge");
            Assert.AreEqual(new Vector2(600f, 300f), PointMarkerPlaceRule.InView(new Vector2(600f, 300f), view, Half), "inside: where it was");
            Assert.AreEqual(new Vector2(5f, 5f), PointMarkerPlaceRule.InView(new Vector2(5f, 5f), new Rect(0f, 0f, float.NaN, 0f), Half), "no view yet: unchanged");
        }

        [Test]
        public void TheWholePicture_NoRoomOutside_TheMiddle()
        {
            var all = new Rect(0f, 0f, Picture.x, Picture.y);
            Assert.AreEqual(all.center, PointMarkerPlaceRule.Beside(all, Picture, Half, Gap));
        }
    }
}
