using System;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Open from its origin and close into it, against page-open.js's numbers.
    // The shown rectangle starts on the origin and ends on the screen; at a quarter and at half it is where the Lab's keyframes put it (computed here from page-open.js's own formulas: one
    // out-cubic progress p; translate and scale keyframed at 0, 0.25 (70 % of the way, opacity whole), 1; the clip inset linear in p);
    // the corners start at the origin's; a narrow origin opens by a fade; a target off the screen closes by a small shrink.
    [Category("Services")]
    public class OriginZoomRuleTests
    {
        private static readonly EffectRect Full = new EffectRect(0, 0, 390, 844);
        private static readonly EffectRect Preview = new EffectRect(24, 520, 171, 128);
        private const double Px = 1;

        private static double OutCubic(double t) => 1 - Math.Pow(1 - t, 3);

        // page-open.js's open at progress p: s = R.w / F.w; x, y, scale at 0 / 0.25 / 1; clip bottom F.h - R.h / s, linear to 0
        private static EffectRect LabOpenAt(double t)
        {
            double p = OutCubic(t), s = Preview.W / Full.W, x = Preview.L - Full.L, y = Preview.T - Full.T, clip0 = Full.H - Preview.H / s;
            double Seg(double a, double q, double b) => p <= 0.25 ? a + (q - a) * p / 0.25 : q + (b - q) * (p - 0.25) / 0.75;
            double tx = Seg(x, x * 0.7, 0), ty = Seg(y, y * 0.7, 0), sc = Seg(s, s + (1 - s) * 0.3, 1), clip = clip0 * (1 - p);
            return new EffectRect(Full.L + tx, Full.T + ty, sc * Full.W, sc * (Full.H - clip));
        }

        private static void Near(EffectRect want, EffectRect got, string what)
        {
            Assert.AreEqual(want.L, got.L, Px, what + ": left");
            Assert.AreEqual(want.T, got.T, Px, what + ": top");
            Assert.AreEqual(want.W, got.W, Px, what + ": width");
            Assert.AreEqual(want.H, got.H, Px, what + ": height");
        }

        [Test]
        public void Open_StartsOnTheOrigin_EndsOnTheScreen_TheLabsKeyframesBetween()
        {
            var plan = OriginZoomRule.Open(Preview, Full, 12, MotionForm.Play);
            Assert.AreEqual((OriginZoomKind.Zoom, OriginZoomRule.OpenDuration, "out-cubic"), (plan.Kind, plan.DurationToken, plan.Ease));
            Near(Preview, OriginZoomRule.Visible(plan, OriginZoomRule.At(plan, 0)), "t = 0: the origin");
            foreach (double t in new[] { 0.25, 0.5 })
                Near(LabOpenAt(t), OriginZoomRule.Visible(plan, OriginZoomRule.At(plan, t)), "t = " + t);
            Near(Full, OriginZoomRule.Visible(plan, OriginZoomRule.At(plan, 1)), "t = 1: the screen");
        }

        [Test]
        public void Open_FadesInOverItsFirstQuarter_CornersFromTheOrigins()
        {
            var plan = OriginZoomRule.Open(Preview, Full, 12, MotionForm.Play);
            var z0 = OriginZoomRule.At(plan, 0);
            Assert.AreEqual(0, z0.Opacity, 1e-9, "transparent at first");
            Assert.AreEqual(12, z0.Radius * z0.Scale, 1e-9, "its corners the origin's, as seen");
            double quarter = 1 - Math.Pow(0.75, 1.0 / 3); // the time whose out-cubic progress is 0.25
            Assert.AreEqual(1, OriginZoomRule.At(plan, quarter).Opacity, 1e-6, "whole once its progress is a quarter");
            Assert.AreEqual(0, OriginZoomRule.At(plan, 1).Radius, 1e-9, "square at the end");
            Assert.AreEqual(1, OriginZoomRule.At(plan, 1).Scale, 1e-9, "...and whole");
        }

        [Test]
        public void Close_EndsOnTheTarget_FadingOverItsLast40Percent()
        {
            var plan = OriginZoomRule.Close(Preview, true, Full, 12, MotionForm.Play);
            Assert.AreEqual((OriginZoomKind.Zoom, OriginZoomRule.CloseDuration, "in-out-cubic"), (plan.Kind, plan.DurationToken, plan.Ease));
            Near(Full, OriginZoomRule.Visible(plan, OriginZoomRule.At(plan, 0)), "t = 0: the screen");
            Near(Preview, OriginZoomRule.Visible(plan, OriginZoomRule.At(plan, 1)), "t = 1: the target");
            Assert.AreEqual(1, OriginZoomRule.At(plan, 0.5).Opacity, 1e-9, "still whole at half time (in-out progress 0.5 < 0.6)");
            Assert.AreEqual(0, OriginZoomRule.At(plan, 1).Opacity, 1e-9, "gone as it lands");
        }

        [Test]
        public void ANarrowOrigin_OpensByAFade_ATargetOffScreen_ClosesByAShrink()
        {
            var narrow = OriginZoomRule.Open(new EffectRect(10, 10, OriginZoomRule.MinOriginPx - 1, 30), Full, 4, MotionForm.Play);
            Assert.AreEqual(OriginZoomKind.Fade, narrow.Kind);
            Assert.AreEqual(0.5, OriginZoomRule.At(narrow, 1 - Math.Pow(0.5, 1.0 / 3)).Opacity, 1e-6, "a fade on out-cubic");
            var off = OriginZoomRule.Close(Preview, false, Full, 12, MotionForm.Play);
            Assert.AreEqual(OriginZoomKind.Shrink, off.Kind);
            var end = OriginZoomRule.At(off, 1);
            Assert.AreEqual(0.92, end.Scale, 1e-9, "shrinks to 0.92");
            Assert.AreEqual(0, end.Opacity, 1e-9, "...and fades");
            var shown = OriginZoomRule.Visible(off, end);
            Assert.AreEqual(Full.W / 2, shown.L + shown.W / 2, 1e-6, "about its centre across");
            Assert.AreEqual(Full.H * 0.4, shown.T + 0.4 * shown.H, 1e-6, "...and 40 % down");
        }

        [Test]
        public void PopPage_SwellsPastTheScreen_ThenSettles()
        {
            var plan = OriginZoomRule.Open(Preview, Full, 12, MotionForm.Play, 0.03);
            double peak = 0;
            for (int i = 0; i <= 200; i++) peak = Math.Max(peak, OriginZoomRule.At(plan, i / 200.0).Scale);
            Assert.AreEqual(1.03, peak, 0.002, "3 % past the screen");
            var z = OriginZoomRule.At(plan, 1);
            Assert.AreEqual(1, z.Scale, 1e-9, "settled on the screen");
            Assert.AreEqual(0, z.X, 1e-9);
            Assert.AreEqual(0, z.Y, 1e-9);
        }
    }
}
