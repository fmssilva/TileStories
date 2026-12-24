// HelperLookRule: the light run, Calm, Reduced, the run length and edge light.
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class HelperLookRuleTests
    {
        private static readonly HelperTiming K = new(1.8, 0.18, 0.14, 0.42, 0.5, 0.18);

        [Test]
        public void TheRunLength_ClampsOneToFive_ZeroIsTheDefaultTwo_TheEdgeLightIsEllipseUnlessRim()
        {
            Assert.AreEqual((2, 1, 3, 5, 2), (HelperLookRule.Run(0), HelperLookRule.Run(1), HelperLookRule.Run(3), HelperLookRule.Run(9), HelperLookRule.Run(-4)));
            Assert.AreEqual(("ellipse", "rim", "ellipse", "ellipse"),
                (HelperLookRule.EdgeLight(null), HelperLookRule.EdgeLight("rim"), HelperLookRule.EdgeLight("ellipse"), HelperLookRule.EdgeLight("glow")));
        }

        [Test]
        public void ThePace_FullRuns_CalmRunsOnce_ReducedHoldsStill()
        {
            Assert.AreEqual(HelperPace.Run, HelperLookRule.PaceOf(MotionForm.Play, false));
            Assert.AreEqual(HelperPace.Once, HelperLookRule.PaceOf(MotionForm.Play, true));
            Assert.AreEqual(HelperPace.Still, HelperLookRule.PaceOf(MotionForm.Hold, false));
            Assert.AreEqual(HelperPace.Still, HelperLookRule.PaceOf(MotionForm.Off, true));
        }

        [Test]
        public void TheRun_EachChevronLightsOneStepAfterTheLast_FadesToRest_AndRepeatsEachPulse()
        {
            const int n = 3;
            Assert.Greater(HelperLookRule.Chevron(0, n, 0.09, HelperPace.Run, K), K.Rest, "t .09: the first is rising");
            Assert.AreEqual(K.Rest, HelperLookRule.Chevron(1, n, 0.09, HelperPace.Run, K), 1e-9, "the second still at rest");
            for (int i = 0; i < n; i++)
                Assert.AreEqual(1, HelperLookRule.Chevron(i, n, (i + 1) * K.Step, HelperPace.Run, K), 1e-9, i + ": full one step after it starts");
            Assert.Greater(HelperLookRule.Chevron(1, n, 0.27, HelperPace.Run, K), HelperLookRule.Chevron(2, n, 0.27, HelperPace.Run, K), "t .27: the light runs toward the tip");
            Assert.AreEqual(K.Rest, HelperLookRule.Chevron(0, n, 1.2, HelperPace.Run, K), 1e-9, "faded back to rest before the next pulse");
            for (double t = 0; t < K.Pulse; t += 0.05)
                Assert.AreEqual(HelperLookRule.Chevron(1, n, t, HelperPace.Run, K), HelperLookRule.Chevron(1, n, t + K.Pulse, HelperPace.Run, K), 1e-9, "repeats at " + t);
        }

        [Test]
        public void TheStillForm_RestTowardTheTip_TheTipLit_CalmIsTheSameAfterOnePulse()
        {
            Assert.AreEqual((0.42, 1.0), (HelperLookRule.Chevron(0, 2, 0.5, HelperPace.Still, K), HelperLookRule.Chevron(1, 2, 0.5, HelperPace.Still, K)), "two: 42/100 (the mockup's Reduced)");
            Assert.AreEqual(0.71, HelperLookRule.StillAlpha(1, 3, K), 1e-9, "three: the middle halfway");
            Assert.AreEqual(1, HelperLookRule.StillAlpha(0, 1, K), "one chevron: lit");
            Assert.IsTrue(HelperLookRule.Moving(HelperPace.Once, 1.0, K), "Calm runs during the first pulse");
            for (int i = 0; i < 2; i++)
                Assert.AreEqual(HelperLookRule.StillAlpha(i, 2, K), HelperLookRule.Chevron(i, 2, 2.0, HelperPace.Once, K), 1e-9, i + ": Calm after one pulse = the still form");
            Assert.AreEqual(1, HelperLookRule.Glow(2, 2.0, HelperPace.Once, K), "the light holds still");
        }

        [Test]
        public void TheGlow_BreathesWithTheRun_FromGlowLow_PlayfulPopsPremiumNever()
        {
            for (double t = 0; t < K.Pulse; t += 0.03)
            {
                double g = HelperLookRule.Glow(2, t, HelperPace.Run, K);
                Assert.That(g, Is.InRange(K.GlowLow - 1e-9, 1 + 1e-9), "glow at " + t);
                Assert.AreEqual(1, HelperLookRule.Scale(0, 2, t, HelperPace.Run, K, false), "Premium never scales at " + t);
            }
            Assert.AreEqual(K.GlowLow, HelperLookRule.Glow(2, 1.5, HelperPace.Run, K), 1e-9, "the run rested: the glow at its low");
            Assert.AreEqual(1, HelperLookRule.Glow(2, 2 * K.Step, HelperPace.Run, K), 1e-9, "the tip at its peak: the glow full");
            Assert.AreEqual(1 + K.Pop, HelperLookRule.Scale(0, 2, K.Step, HelperPace.Run, K, true), 1e-9, "Playful pops at the peak");
            Assert.AreEqual(1, HelperLookRule.Scale(0, 2, K.Step, HelperPace.Still, K, true), "still: no pop");
        }
    }
}
