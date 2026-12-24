// The top bar's one gradient (his rule, 24 Dez).
// 90 % at the top to nothing at the foot, smooth and never rising, per curve; the picture switch.
using NUnit.Framework;
using TileStories.LookKit;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class TopBarRuleTests
    {
        [Test]
        public void EachCurve_RunsFromTheTop_ToNothing_NeverRising_NoFlatRun_NoJump([ValueSource(typeof(TopBarRule), nameof(TopBarRule.Curves))] string curve)
        {
            var ink = new Color(0.98f, 0.97f, 0.95f, 0.3f);
            var stops = TopBarRule.Bar(ink, 0.9f, 120f, curve);
            Assert.AreEqual(0.9f, FadeRule.ColourAt(stops, 0f).a, 1e-4f, "90 % at the top, whatever the ink's own alpha");
            Assert.AreEqual(0f, FadeRule.ColourAt(stops, 120f, below: false).a, 1e-4f, "nothing at the bar's foot");
            Assert.AreEqual(120f, stops[stops.Count - 1].Offset, 1e-4f, "over the whole height");
            Assert.AreEqual(ink.r, FadeRule.ColourAt(stops, 30f).r, 1e-4f, "the ink's own colour");
            float last = FadeRule.ColourAt(stops, 0f).a;
            for (float y = 0f; y <= 120f; y += 1f)
            {
                float a = FadeRule.ColourAt(stops, y, below: false).a;
                Assert.LessOrEqual(a, last + 1e-5f, curve + ": never rises at " + y);
                Assert.Less(last - a, 0.9f * 3f / 120f + 1e-3f, curve + ": no jump at " + y + " (at most 3x the straight line's step)");
                last = a;
            }
            for (int i = 1; i < stops.Count - 1; i++)
                Assert.Less(stops[i].Colour.a, stops[i - 1].Colour.a, curve + ": no flat run inside the bar (stop " + i + ")");
        }

        [Test]
        public void TheSmoothCurve_IsTheDefault_SoftAtBothEnds_HalfAtTheMiddle()
        {
            Assert.AreEqual(TopBarRule.Smooth, TopBarRule.Default);
            Assert.AreEqual(0.5f, TopBarRule.Share(0.5f, TopBarRule.Smooth), 1e-4f, "half way: half the fade");
            Assert.Less(TopBarRule.Share(0.1f, TopBarRule.Smooth), TopBarRule.Share(0.1f, TopBarRule.Linear), "softer than the line under the top");
            Assert.Greater(TopBarRule.Share(0.9f, TopBarRule.Smooth), TopBarRule.Share(0.9f, TopBarRule.Linear), "and softer at the foot: no edge where it ends");
            Assert.Less(TopBarRule.Share(0.5f, TopBarRule.Hold), TopBarRule.Share(0.5f, TopBarRule.Linear), "Hold keeps more ink near the top");
            Assert.AreEqual(TopBarRule.Share(0.4f, TopBarRule.Smooth), TopBarRule.Share(0.4f, "unknown"), 1e-6f, "an unknown curve is the default");
        }

        [TestCase(0f, 0.9f)]
        [TestCase(1f, 0f)]
        [TestCase(-1f, 0.9f)]
        [TestCase(2f, 0f)]
        public void TheAlpha_IsClampedToTheBar(float t, float alpha) =>
            Assert.AreEqual(alpha, TopBarRule.Alpha(0.9f, t, TopBarRule.Smooth), 1e-4f);

        [TestCase(300f, 60f, true)]
        [TestCase(50f, 60f, false)]
        [TestCase(float.NaN, 60f, false)]
        public void TheBar_IsOverThePicture_WhileThePictureReachesPastItsFoot(float pictureBottom, float barFoot, bool over) =>
            Assert.AreEqual(over, TopBarRule.OverPicture(pictureBottom, barFoot));
    }
}
