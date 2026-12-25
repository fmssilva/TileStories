// The top bar's one gradient (U-KIT-TOPBAR-D, 25 Dez).
// Flat at its max from the top down to the hold point, then smooth to nothing at the foot, never rising; a hold past the foot is
// clamped (planted); a fixed share overrides the measured point; the picture switch.
using NUnit.Framework;
using TileStories.LookKit;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class TopBarRuleTests
    {
        private static readonly Color Ink = new(0.98f, 0.97f, 0.95f, 0.3f);

        [TestCase(0.93f, 40f, 120f)]
        [TestCase(0.94f, 78f, 118f)]
        [TestCase(0.93f, 0f, 120f)]
        public void TheBar_IsFlatAtItsMax_ToTheHold_ThenFallsSmoothlyToNothing(float max, float hold, float h)
        {
            var stops = TopBarRule.Bar(Ink, max, hold, h);
            for (float y = 0f; y <= hold; y += 1f)
                Assert.AreEqual(max, FadeRule.ColourAt(stops, y).a, 1e-4f, "flat at the max at " + y + ", whatever the ink's own alpha");
            Assert.AreEqual(0f, FadeRule.ColourAt(stops, h, below: false).a, 1e-4f, "nothing at the bar's foot");
            Assert.AreEqual(h, stops[stops.Count - 1].Offset, 1e-4f, "over the whole height");
            Assert.AreEqual(Ink.r, FadeRule.ColourAt(stops, h / 2f).r, 1e-4f, "the ink's own colour");
            float last = max, step = max / Mathf.Max(1f, h - hold);
            for (float y = hold; y <= h; y += 1f)
            {
                float a = FadeRule.ColourAt(stops, y, below: false).a;
                Assert.LessOrEqual(a, last + 1e-5f, "never rises at " + y);
                Assert.Less(last - a, step * 3f + 1e-3f, "no jump at " + y + " (at most 3x the straight line's step under the hold)");
                last = a;
            }
            Assert.Less(TopBarRule.Fall(hold + (h - hold) * 0.1f, hold, h), 0.1f, "soft just under the hold: no edge where the flat ends");
            Assert.Greater(TopBarRule.Fall(hold + (h - hold) * 0.9f, hold, h), 0.9f, "and soft at the foot");
        }

        [Test]
        public void AHoldPastTheFoot_IsClampedToTheFoot()
        {
            var stops = TopBarRule.Bar(Ink, 0.93f, 200f, 120f);
            Assert.AreEqual(0f, FadeRule.ColourAt(stops, 120f, below: false).a, 1e-4f, "still nothing at the foot");
            Assert.LessOrEqual(stops[stops.Count - 1].Offset, 120f + 1e-4f, "no stop past the foot");
            Assert.AreEqual(120f, TopBarRule.HoldOf(200f, 120f), 1e-4f);
        }

        [TestCase(float.NaN)]
        [TestCase(-10f)]
        public void NoHold_IsAPureFall_FromTheTop(float hold)
        {
            Assert.AreEqual(0f, TopBarRule.HoldOf(hold, 120f));
            Assert.AreEqual(0.93f, TopBarRule.Alpha(0.93f, 0f, hold, 120f), 1e-4f, "the max at the very top");
            Assert.Less(TopBarRule.Alpha(0.93f, 10f, hold, 120f), 0.93f, "falling at once");
        }

        [TestCase(float.NaN, 37f, 37f)]
        [TestCase(0f, 37f, 37f)]
        [TestCase(0.6f, 37f, 72f)]
        [TestCase(1.5f, 37f, 120f)]
        public void AFixedShare_OverridesTheMeasuredPoint_ZeroOrNoneIsAuto(float share, float auto, float px) =>
            Assert.AreEqual(px, TopBarRule.HoldPx(share, auto, 120f), 1e-4f);

        [TestCase(300f, 60f, true)]
        [TestCase(50f, 60f, false)]
        [TestCase(float.NaN, 60f, false)]
        public void TheBar_IsOverThePicture_WhileThePictureReachesPastItsFoot(float pictureBottom, float barFoot, bool over) =>
            Assert.AreEqual(over, TopBarRule.OverPicture(pictureBottom, barFoot));
    }
}
