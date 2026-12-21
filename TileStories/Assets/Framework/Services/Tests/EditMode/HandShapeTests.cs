// U-CL KIT-FIX (19 Dec, AT-275): Playful's hand-drawn shape. The ink and the face follow one bent outline. The outline bends by
// slow waves, never by jags, and a pen with no shape wobble keeps the plain rounded box.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class HandShapeTests
    {
        private static HandPen Pen(double shape) => new()
        {
            Brush = true, Wobble = 0, WidthSlow = 0.42, WidthFast = 0.22, Taper = 9, TaperFloor = 0.12, Step = 2, Overshoot = 10, Drift = 0, Soft = 0.25,
            ShapeWobble = shape, ShapeWaves = 2, CornerJitter = 0.25,
        };

        private static HandSpec Spec(int seed, double shape = 2.5, double w = 240, double h = 120, double r = 22) =>
            new() { Shape = HandShapeKind.Box, W = w, H = h, R = r, Lw = 1.6, Seed = seed, Ink = Color.black, Pen = Pen(shape) };

        [Test]
        public void TheInk_RunsOnTheBentOutline_TheFaceMovesTo()
        {
            for (int seed = 0; seed < 8; seed++)
            {
                var s = Spec(seed);
                var shape = HandShape.Of(s);
                var (left, right) = HandPenRule.BrushSides(s, HandShapeRule.Rnd(s.Seed));
                int loop = left.Count - 1 - (int)Math.Round(s.Pen.Overshoot / s.Pen.Step);
                for (int i = 0; i < loop; i++)
                {
                    var c = (left[i] + right[i]) / 2f;
                    var (u, _, _, depth) = shape.Nearest(c.x, c.y);
                    Assert.AreEqual(shape.Offset(u), -depth, 0.3, "seed " + seed + ", point " + i + ": the ink sits where the face's edge moves");
                }
            }
        }

        [Test]
        public void TheOutline_Bends_SlowlyAndNeverJags()
        {
            var shape = HandShape.Of(Spec(4));
            double lo = double.MaxValue, hi = double.MinValue, steepest = 0, last = shape.Offset(0);
            int n = (int)Math.Ceiling(shape.Perimeter);
            for (int i = 1; i <= n; i++)
            {
                double o = shape.Offset((double)i / n);
                lo = Math.Min(lo, o); hi = Math.Max(hi, o);
                steepest = Math.Max(steepest, Math.Abs(o - last) / (shape.Perimeter / n));
                last = o;
            }
            Assert.Greater(hi - lo, 2.5, "the shape itself bends: its edge moves in and out by px, not only the line's width");
            Assert.Less(steepest, 0.35, "slow, smooth waves: never a jag (at most 0.35 px out per px along)");
        }

        [Test]
        public void TheFace_EdgeMoves_TheMiddleStays()
        {
            var shape = HandShape.Of(Spec(2));
            var (u, nx, ny, _) = shape.Nearest(120, 0);
            var edge = shape.Shift(120, 0);
            Assert.AreEqual(shape.Offset(u) * ny, edge.y, 1e-4, "on the edge the face moves by the outline's offset, along its normal");
            Assert.AreEqual(0f, nx, 1e-6f);
            Assert.AreEqual(Vector2.zero, shape.Shift(120, 60), "the middle of the face stays: the text and the parts inside never move");
        }

        [Test]
        public void TheWarp_PutsTheFaceTopOnTheOutline()
        {
            var s = Spec(6);
            var shape = HandShape.Of(s);
            var face = new RRect(0, 0, (float)s.W, (float)s.H, 22, 22, 22, 22);
            var quads = VolumeRule.Warp(VolumeRule.Fill(face, _ => Color.white), face, (x, y) => shape.Shift(x, y), (float)shape.Depth, (float)shape.Inside + VolumeRule.WarpPiece);
            int checkedTop = 0;
            foreach (var q in quads)
            {
                if (q.Y0 > 0.01f || q.X0 < 30 || q.X1 > 210) continue;
                var (u, _, _, _) = shape.Nearest(q.X0 - shape.Shift(q.X0, 0).x, 0);
                Assert.AreEqual(-shape.Offset(u), q.D0, 0.05, "the face's top edge moves with the outline at x " + q.X0);
                checkedTop++;
            }
            Assert.Greater(checkedTop, 30, "precondition: the top row is cut into pieces along its length");
        }

        [Test]
        public void NoShapeWobble_KeepsThePlainBox()
        {
            Assert.IsNull(HandShape.Of(Spec(1, shape: 0)), "Playful with no shape wobble: the plain box");
            var plain = Spec(1, shape: 0);
            plain.Pen.Brush = false;
            Assert.IsNull(HandShape.Of(plain), "Premium (no brush) never bends");
        }
    }
}
