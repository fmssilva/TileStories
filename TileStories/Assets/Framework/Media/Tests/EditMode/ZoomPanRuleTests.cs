using NUnit.Framework;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // ZoomPanRule (MD-530: moved from Card to Media, its cases unchanged): contain at 1, zoom about the point, scale and pan clamped.
    [Category("Media")]
    public class ZoomPanRuleTests
    {
        [Test]
        public void ZoomPanRule_FitsWholeAtOne_ZoomsAboutThePoint_ClampsScaleAndPan()
        {
            var frame = new UnityEngine.Vector2(358f, 220f);
            Assert.AreEqual(new UnityEngine.Vector2(220f, 220f), ZoomPanRule.FitSize(frame, 1f), "a square fits the frame's height");
            Assert.AreEqual(new UnityEngine.Vector2(358f, 358f / 2f), ZoomPanRule.FitSize(frame, 2f), "a wide one fits its width");
            var whole = ZoomPanRule.Whole(frame, 1f);
            Assert.AreEqual(1f, whole.Scale);
            Assert.AreEqual((358f - 220f) / 2f, whole.Offset.x, 1e-3f, "centred across");
            Assert.AreEqual(0f, whole.Offset.y, 1e-3f);

            var point = new UnityEngine.Vector2(200f, 120f);
            var zoomed = ZoomPanRule.ZoomAbout(whole, 2f, point, frame, 1f);
            Assert.AreEqual(2f, zoomed.Scale);
            float u0 = (point.x - whole.Offset.x) / (220f * whole.Scale), u1 = (point.x - zoomed.Offset.x) / (220f * zoomed.Scale);
            Assert.AreEqual(u0, u1, 1e-3f, "the picture point under the fingers stays under them");
            Assert.AreEqual(ZoomPanRule.MaxScale, ZoomPanRule.ZoomAbout(zoomed, 100f, point, frame, 1f).Scale, "never past MaxScale");
            Assert.AreEqual(1f, ZoomPanRule.ZoomAbout(zoomed, 0.01f, point, frame, 1f).Scale, "never under 1");

            var panned = ZoomPanRule.Pan(zoomed, new UnityEngine.Vector2(10000f, -10000f), frame, 1f);
            Assert.AreEqual(0f, panned.Offset.x, 1e-3f, "no empty space on the left");
            Assert.AreEqual(220f - 440f, panned.Offset.y, 1e-3f, "...nor under the picture");
        }
    }
}
