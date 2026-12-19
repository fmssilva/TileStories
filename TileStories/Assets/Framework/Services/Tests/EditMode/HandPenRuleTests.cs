// U-CL KIT-U2 (AT-262/275): Playful's level-2 brush -- its width stays between the taper's floor and the two width waves' top, both
// ends taper to the floor over the taper steps, the stroke runs past its start by the overshoot, and one seed draws one line.
using System;
using NUnit.Framework;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class HandPenRuleTests
    {
        private static HandPen Brush => new()
        {
            Brush = true, Wobble = 1.1, WidthSlow = 0.35, WidthFast = 0.22, Taper = 9, TaperFloor = 0.12, Step = 2, Overshoot = 10, Drift = 2.4, Soft = 0.25,
        };

        private static HandSpec Spec(int seed, double w = 240, double h = 120, double r = 22) =>
            new() { Shape = HandShapeKind.Box, W = w, H = h, R = r, Lw = 1.6, Seed = seed, Ink = Color.black, Pen = Brush };

        private static double[] Widths(HandSpec s)
        {
            var (left, right) = HandPenRule.BrushSides(s, HandShapeRule.Rnd(s.Seed));
            var w = new double[left.Count];
            for (int i = 0; i < w.Length; i++) w[i] = Vector2.Distance(left[i], right[i]);
            return w;
        }

        [Test]
        public void TheWidth_StaysBetween_0_05_And_1_57_TimesTheBase()
        {
            for (int seed = 0; seed < 20; seed++)
            {
                var s = Spec(seed);
                foreach (double w in Widths(s))
                {
                    Assert.GreaterOrEqual(w, s.Lw * 0.05 - 1e-4, "seed " + seed + ": never thinner than the taper floor x the waves' low");
                    Assert.LessOrEqual(w, s.Lw * 1.57 + 1e-4, "seed " + seed + ": never wider than 1 + 0.35 + 0.22 of the base");
                }
            }
        }

        [Test]
        public void TheWidth_Varies_SlowAndFast()
        {
            var w = Widths(Spec(3));
            double lo = double.MaxValue, hi = 0;
            for (int i = 10; i < w.Length - 10; i++) { lo = Math.Min(lo, w[i]); hi = Math.Max(hi, w[i]); }
            Assert.Greater(hi / lo, 1.6, "a natural brush: the body's width changes a lot along the line, not a uniform stroke");
        }

        [Test]
        public void BothEnds_TaperToTheFloor_OverTheTaperSteps()
        {
            var pen = Brush;
            int last = 200;
            Assert.AreEqual(pen.TaperFloor, HandPenRule.Taper(pen, 0, last, pen.Taper), 1e-9, "the first point is the floor");
            Assert.AreEqual(pen.TaperFloor, HandPenRule.Taper(pen, last, last, pen.Taper), 1e-9, "the last point is the floor");
            Assert.AreEqual(1.0, HandPenRule.Taper(pen, 9, last, pen.Taper), 1e-9, "full width after 9 steps");
            Assert.Less(HandPenRule.Taper(pen, 4, last, pen.Taper), 0.6, "still thin half-way into the taper");
            var w = Widths(Spec(5));
            Assert.Less(w[0], w[20] * 0.5, "the start is visibly thinner than the body");
            Assert.Less(w[w.Length - 1], w[w.Length - 21] * 0.5, "and so is the end");
        }

        [Test]
        public void TheStroke_OvershootsItsStart_ByTheOvershoot()
        {
            var s = Spec(7);
            var (left, _) = HandPenRule.BrushSides(s, HandShapeRule.Rnd(s.Seed));
            int steps = (int)Math.Round(s.Pen.Overshoot / s.Pen.Step);
            double perimeter = 2 * (s.W + s.H) - 8 * s.R + 2 * Math.PI * s.R;
            int loop = left.Count - 1 - steps;
            Assert.AreEqual(perimeter / s.Pen.Step, loop, perimeter / s.Pen.Step * 0.03, "one loop of 2 px steps");
            Assert.AreEqual(5, steps, "10 px past the start in 2 px steps");
            Assert.Greater(Vector2.Distance(left[0], left[left.Count - 1]), 4f, "the end runs on past the start, it does not close on it");
        }

        [Test]
        public void OneSeed_DrawsOneLine_AnotherSeedAnother()
        {
            var a = HandShapeRule.Build(Spec(11));
            var b = HandShapeRule.Build(Spec(11));
            var c = HandShapeRule.Build(Spec(12));
            Assert.AreEqual(a.Polys.Count, b.Polys.Count);
            for (int p = 0; p < a.Polys.Count; p++) CollectionAssert.AreEqual(a.Polys[p].Points, b.Polys[p].Points, "the same seed, the same polygon");
            CollectionAssert.AreNotEqual(a.Polys[a.Polys.Count - 1].Points, c.Polys[c.Polys.Count - 1].Points, "a new seed, a new line");
            Assert.AreEqual(2, a.Polys.Count, "one line: its soft edge under one ink, no lip, no second stroke");
        }
    }
}
