using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The effects' curves: easings, cubic-beziers, springs, keyframes and the carousel turn.
    // Every easing starts at 0 and ends at 1 in every spelling; out-back and the bounce leave and return; a CSS cubic-bezier matches the browser's; Material 3's pair; the spring (no overshoot at bounce 0, a gentle one at
    // 0.35, settled by its end); a preset's keyframes on one eased progress, mirrored for odd items, in element units; the carousel's
    // turn.
    [Category("Services")]
    public class EffectCurveRuleTests
    {
        private static readonly string[] Names =
        {
            "linear", "ease-out-cubic", "EaseOutCubic", "out-cubic", "out", "inout", "in", "ease-in-out-cubic", "ease-out-circ", "ease-in-cubic",
            "ease-out-back", "ease-out-bounce", "EaseInOutBack", "ease-out-elastic", "ease-in-out-sine", "standard", "emphasized-decelerate",
            "emphasized-accelerate", "cubic-bezier(0.25, 0.1, 0.25, 1)", "spring(0)", "spring(0.35)", "nonsense",
        };

        [Test]
        public void EveryEasing_From0To1()
        {
            foreach (string n in Names)
            {
                Assert.AreEqual(0, EffectCurveRule.Ease(n, 0), 1e-9, n + " at 0");
                Assert.AreEqual(1, EffectCurveRule.Ease(n, 1), 1e-9, n + " at 1");
            }
        }

        [Test]
        public void Spellings_AreOneCurve_AnUnknownNameIsOutCubic()
        {
            foreach (double t in new[] { 0.1, 0.37, 0.8 })
            {
                double cubic = 1 - System.Math.Pow(1 - t, 3);
                foreach (string n in new[] { "ease-out-cubic", "EaseOutCubic", "out-cubic", "out", "nonsense" })
                    Assert.AreEqual(cubic, EffectCurveRule.Ease(n, t), 1e-9, n + " at " + t);
            }
        }

        [Test]
        public void OutBack_Overshoots_Bounce_Lands_CircNever()
        {
            Assert.Greater(Enumerable.Range(1, 99).Max(i => EffectCurveRule.Ease("ease-out-back", i / 100.0)), 1.05, "out-back passes 1 (about 10 %)");
            Assert.LessOrEqual(Enumerable.Range(1, 99).Max(i => EffectCurveRule.Ease("ease-out-bounce", i / 100.0)), 1 + 1e-9, "the bounce lands on 1, never past");
            Assert.LessOrEqual(Enumerable.Range(1, 99).Max(i => EffectCurveRule.Ease("ease-out-circ", i / 100.0)), 1 + 1e-9, "circ never passes 1");
            Assert.AreEqual(0.7656, EffectCurveRule.Ease("ease-out-bounce", 0.5), 1e-3, "the bounce at half time: its second hop (Penner's)");
        }

        // CSS ease = cubic-bezier(.25, .1, .25, 1): 0.8024 at 50 % (the browser's value); a straight bezier is linear
        [Test]
        public void CubicBezier_MatchesTheBrowsers()
        {
            Assert.AreEqual(0.8024, EffectCurveRule.Ease("cubic-bezier(0.25, 0.1, 0.25, 1)", 0.5), 1e-3);
            Assert.AreEqual(0.3, EffectCurveRule.CubicBezier(0, 0, 1, 1, 0.3), 1e-6);
            Assert.Greater(EffectCurveRule.Ease("cubic-bezier(0.68, -0.6, 0.32, 1.6)", 0.85), 1, "a negative and a past-1 handle read as written");
        }

        // Material 3: emphasized decelerate arrives fast and lands softly (most of the way by 30 %); accelerate leaves slowly
        [Test]
        public void Material3_EmphasizedPair()
        {
            Assert.Greater(EffectCurveRule.Ease("emphasized-decelerate", 0.3), 0.8, "entering: most of the way by 30 %");
            Assert.Less(EffectCurveRule.Ease("emphasized-accelerate", 0.5), 0.25, "leaving: under a quarter by half time");
            Assert.AreEqual(EffectCurveRule.CubicBezier(0.05, 0.7, 0.1, 1, 0.42), EffectCurveRule.Ease("emphasized-decelerate", 0.42), 1e-12);
        }

        [Test]
        public void Spring_NoBounceNeverOvershoots_AGentleOneSwellsAbout7Percent_BothSettle()
        {
            var calm = Enumerable.Range(1, 999).Select(i => EffectCurveRule.Spring(0, i / 1000.0)).ToList();
            Assert.LessOrEqual(calm.Max(), 1 + 1e-9, "bounce 0: critically damped");
            for (int i = 1; i < calm.Count; i++) Assert.GreaterOrEqual(calm[i], calm[i - 1] - 1e-12, "...and never turns back");
            double peak = Enumerable.Range(1, 999).Max(i => EffectCurveRule.Spring(0.35, i / 1000.0));
            Assert.AreEqual(1.068, peak, 0.005, "bounce 0.35: damping ratio 0.65, about 7 % past");
            foreach (double b in new[] { 0, 0.35 })
                Assert.AreEqual(1, EffectCurveRule.Spring(b, 0.995), 0.003, "bounce " + b + ": settled before the end (the end snaps the rest)");
        }

        [Test]
        public void Sample_KeyframesOnOneEasedProgress()
        {
            var bounce = EffectLibraryDefaults.Shared.FindMotion("bounce_in");
            var start = EffectCurveRule.Sample(bounce, MotionForm.Play, 0, bounce.EaseToken);
            Assert.AreEqual((0d, 0.6), (start.Opacity, start.ScaleX), "starts transparent at 0.6");
            var end = EffectCurveRule.Sample(bounce, MotionForm.Play, 1, bounce.EaseToken);
            Assert.IsTrue(end.AtRest(), "ends at rest");
            // - linear progress: halfway between the 0.25 and the 1 keyframes
            var lin = EffectCurveRule.Sample(bounce, MotionForm.Play, 0.625, "linear");
            Assert.AreEqual(1, lin.Opacity, 1e-9, "linear 0.625: opacity whole");
            Assert.AreEqual(0.85, lin.ScaleX, 1e-9, "...scale halfway 0.7 -> 1");
        }

        [Test]
        public void Sample_DistanceAndElementUnits_TiltToken_OddItemsMirrored()
        {
            var rise = EffectLibraryDefaults.Shared.FindMotion("rise");
            Assert.AreEqual(12, EffectCurveRule.Sample(rise, MotionForm.Play, 0, "linear", distancePx: 12).Y, 1e-9, "rise: its distance token's px below");
            var reveal = EffectLibraryDefaults.Shared.FindMotion("reveal");
            Assert.AreEqual(80, EffectCurveRule.Sample(reveal, MotionForm.Play, 0, "linear", 24, 120, 80).Y, 1e-9, "reveal: its own height below");
            var side = EffectLibraryDefaults.Shared.FindMotion("side");
            var even = EffectCurveRule.Sample(side, MotionForm.Play, 0, "linear", 24, tiltDeg: 0.8, index: 0);
            var odd = EffectCurveRule.Sample(side, MotionForm.Play, 0, "linear", 24, tiltDeg: 0.8, index: 1);
            Assert.AreEqual((-24d, -0.8), (even.X, even.RotateDeg), "the first from the left, tilted by --ts-tilt");
            Assert.AreEqual((24d, 0.8), (odd.X, odd.RotateDeg), "the second from the right, mirrored");
        }

        [Test]
        public void CarouselTurn_SwipeDeckCrossFade()
        {
            var (l0, c0) = CarouselTurnRule.At("swipe", MotionForm.Play, 0, "linear", 300);
            var (l1, c1) = CarouselTurnRule.At("swipe", MotionForm.Play, 1, "linear", 300);
            Assert.AreEqual((0d, 300d, -300d, 0d), (l0.X, c0.X, l1.X, c1.X), "swipe: the next slides in a width as the current slides out");
            var (lb, _) = CarouselTurnRule.At("swipe", MotionForm.Play, 1, "linear", 300, -1);
            Assert.AreEqual(300, lb.X, 1e-9, "back: the other way");
            var (dl, dc) = CarouselTurnRule.At("card_deck", MotionForm.Play, 0.5, "linear", 300);
            Assert.Less(dl.X, 0, "deck: the top card flies off");
            Assert.Less(dl.RotateDeg, 0, "...tilting");
            Assert.Less(dc.ScaleX, 1, "...the next rising from under it");
            Assert.IsTrue(CarouselTurnRule.At("card_deck", MotionForm.Play, 1, "linear", 300).coming.AtRest(), "...and at rest at the end");
            var (fl, fc) = CarouselTurnRule.At("cross_fade", MotionForm.Play, 0.5, "linear", 300);
            Assert.AreEqual((0.5, 0.5, 0d), (fl.Opacity, fc.Opacity, fc.X), "cross-fade: opacity only");
            Assert.Throws<System.ArgumentException>(() => CarouselTurnRule.At("cube", MotionForm.Play, 0.5, "linear", 300));
        }
    }
}
