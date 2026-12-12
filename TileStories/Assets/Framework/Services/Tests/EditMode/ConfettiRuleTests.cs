using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The celebration's maths (U-MD2a, MD-144/305/386): 34 confetti with gravity and spin, 10 slow sparks that float, the seal's stroke, a fixed seed.
    [Category("Services")]
    public class ConfettiRuleTests
    {
        [Test]
        public void Playful_IsThirtyFourConfetti_LivingAtMostOnePointTwoSeconds()
        {
            var burst = ConfettiRule.Burst(ConfettiRule.ConfettiPop, 7);
            Assert.AreEqual(34, burst.Count);
            Assert.AreEqual(34, ConfettiRule.Pieces(ConfettiRule.ConfettiPop, false));
            Assert.LessOrEqual(burst.Max(p => p.Life), 1.2f + 1e-5f);
            Assert.Greater(burst.Min(p => p.Life), 0f);
            Assert.AreEqual(1.2f, ConfettiRule.Duration(ConfettiRule.ConfettiPop));
            Assert.IsTrue(burst.All(p => p.ColourIndex >= 0 && p.ColourIndex < ConfettiRule.RoleColours), "over the role colours");
            Assert.Greater(burst.Select(p => p.ColourIndex).Distinct().Count(), 1, "more than one colour");
            Assert.IsTrue(burst.Any(p => p.Spin != 0f), "they turn");
        }

        [Test]
        public void Premium_IsTenSlowSparks_LivingAtMostASecond_AQuarterTheSpeed()
        {
            var sparks = ConfettiRule.Burst(ConfettiRule.GoldSeal, 7);
            var confetti = ConfettiRule.Burst(ConfettiRule.ConfettiPop, 7);
            Assert.AreEqual(10, sparks.Count);
            Assert.LessOrEqual(sparks.Max(p => p.Life), 1.0f + 1e-5f);
            Assert.AreEqual(1.0f, ConfettiRule.Duration(ConfettiRule.GoldSeal));
            float Speed(ConfettiRule.Piece p) => (float)System.Math.Sqrt(p.Vx * p.Vx + p.Vy * p.Vy);
            Assert.LessOrEqual(sparks.Max(Speed), confetti.Max(Speed) / 4f + 1e-3f, "slow: at most a quarter of the confetti's top speed");
        }

        [Test]
        public void TheSameSeed_IsTheSameBurst_AnotherSeedIsNot()
        {
            var a = ConfettiRule.Burst(ConfettiRule.ConfettiPop, 3);
            var b = ConfettiRule.Burst(ConfettiRule.ConfettiPop, 3);
            var c = ConfettiRule.Burst(ConfettiRule.ConfettiPop, 4);
            for (int i = 0; i < a.Count; i++) Assert.AreEqual((a[i].Vx, a[i].Vy, a[i].Life, a[i].Spin), (b[i].Vx, b[i].Vy, b[i].Life, b[i].Spin));
            Assert.IsTrue(a.Zip(c, (x, y) => x.Vx != y.Vx).Any(d => d), "a different seed throws differently");
        }

        [Test]
        public void ConfettiFeelGravity_SparksFloat_AndAPieceIsGonePastItsLife()
        {
            var pop = ConfettiRule.Burst(ConfettiRule.ConfettiPop, 1)[0];
            var spark = ConfettiRule.Burst(ConfettiRule.GoldSeal, 1)[0];
            float t = pop.Life * 0.5f;
            float flat = pop.Y0 + pop.Vy * t;
            Assert.Greater(ConfettiRule.At(pop, t, 900f).Y, flat, "gravity pulls a confetto down (y grows down)");
            float sparkT = spark.Life * 0.5f, sparkFlat = spark.Y0 + spark.Vy * sparkT;
            Assert.AreEqual(0.1f * 0.5f * 900f * sparkT * sparkT, ConfettiRule.At(spark, sparkT, 900f).Y - sparkFlat, 1e-3f, "a spark takes a tenth of it");
            Assert.AreEqual(1f, ConfettiRule.At(pop, 0f, 900f).Alpha);
            Assert.AreEqual(0f, ConfettiRule.At(pop, pop.Life, 900f).Alpha, "gone at the end of its life");
            Assert.AreEqual(0f, ConfettiRule.At(pop, pop.Life + 1f, 900f).Alpha);
            Assert.AreEqual(pop.Spin * t, ConfettiRule.At(pop, t, 900f).Angle, 1e-3f);
        }

        [Test]
        public void ReduceMotion_PlaysNoPieces_AndAnUnknownLookNone()
        {
            Assert.AreEqual(0, ConfettiRule.Pieces(ConfettiRule.ConfettiPop, true));
            Assert.AreEqual(0, ConfettiRule.Pieces(ConfettiRule.GoldSeal, true));
            Assert.AreEqual(0, ConfettiRule.Burst("nothing", 1).Count);
            Assert.AreEqual(0, ConfettiRule.Pieces("nothing", false));
        }

        [Test]
        public void TheSealStroke_DrawsZeroToOneOverASecond_EasingOut()
        {
            Assert.AreEqual(0f, ConfettiRule.SealStroke(0f));
            Assert.AreEqual(1f, ConfettiRule.SealStroke(1f));
            Assert.AreEqual(1f, ConfettiRule.SealStroke(5f));
            Assert.Greater(ConfettiRule.SealStroke(0.5f), 0.5f, "easing out: more than half drawn at half time");
            float last = 0f;
            for (float t = 0f; t <= 1f; t += 0.05f)
            {
                Assert.GreaterOrEqual(ConfettiRule.SealStroke(t), last - 1e-6f, "never going back");
                last = ConfettiRule.SealStroke(t);
            }
        }
    }
}
