// Tests for WallShapeRule: outline, length, slice and box
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // src/world/geometry.js (test11w [regress]: corner smoothing rounds an outline; the World Lab's regress checks), and the kernels the
    // tap, the stage and the regions read
    [Category("Wall")]
    public class WallShapeRuleTests
    {
        private static WallShape Square(string corner = "sharp", float radius = 0, string type = "polygon") => new WallShape
        {
            type = type, default_corner = corner,
            knots = new List<WallKnot> { K(0, 0, radius), K(100, 0, radius), K(100, 100, radius), K(0, 100, radius) },
        };

        private static WallKnot K(float x, float y, float r = 0) => new WallKnot(x, y) { radius = r };

        [Test]
        public void Outline_ASharpPolygon_IsItsEdgesSampled_Closed_WithItsHandles()
        {
            var o = WallShapeRule.Outline(Square(), 1);
            Assert.IsTrue(o.Closed);
            Assert.AreEqual(1 + 4 * WallShapeRule.CubicSamples, o.Points.Count, "the first knot, then 16 samples a segment");
            CollectionAssert.AreEqual(new[] { 0, 16, 32, 48, 64 }, o.Seg, "each knot's index into the points");
            Assert.AreEqual(4, o.Mids.Count, "one + handle a segment");
            Assert.AreEqual(new WallPoint(50, 0), o.Mids[0].At, "a sharp edge's middle is the straight edge's");
            var b = WallShapeRule.Box(o.Points);
            Assert.AreEqual((0.0, 0.0, 100.0, 100.0), (b.X0, b.Y0, b.X1, b.Y1));
            Assert.AreEqual(10000, Math.Abs(WallShapeRule.Area(o.Points.Take(o.Points.Count - 1).ToList())), 1e-6);
        }

        [Test]
        public void Corner_APathsEndsAreSharp_AKnotsOwnCornerOverTheDefault()
        {
            var path = new WallShape { type = "path", default_corner = "smooth", knots = new List<WallKnot> { K(0, 0), K(50, 50), K(100, 0) } };
            Assert.AreEqual("sharp", WallShapeRule.Corner(path, 0));
            Assert.AreEqual("smooth", WallShapeRule.Corner(path, 1));
            Assert.AreEqual("sharp", WallShapeRule.Corner(path, 2));
            path.knots[1].corner = "rounded";
            Assert.AreEqual("rounded", WallShapeRule.Corner(path, 1));
            var o = WallShapeRule.Outline(new WallShape { type = "path", default_corner = "smooth", knots = new List<WallKnot> { K(0, 0), K(50, 50), K(100, 0) } }, 1);
            Assert.IsFalse(o.Closed);
            Assert.AreEqual(new WallPoint(100, 0), o.Points.Last(), "a path ends at its last knot");
            Assert.AreEqual(18.75, o.Mids[0].At.X, 1e-9, "a smooth knot's tangent is a sixth of its neighbours' span");
            Assert.AreEqual(25, o.Mids[0].At.Y, 1e-9);
        }

        [Test]
        public void Outline_ARoundedCorner_CutsItsRadiusInCm_NeverMoreThanHalfAnEdge()
        {
            var o = WallShapeRule.Outline(Square("rounded", 10), 1);
            double nearest = o.Points.Min(p => Math.Sqrt(p.X * p.X + p.Y * p.Y));
            Assert.Greater(nearest, 2.5, "the corner (0, 0) itself is cut");
            Assert.That(o.Points, Has.Some.Matches<WallPoint>(p => Math.Abs(p.X - 10) < 1e-9 && Math.Abs(p.Y) < 1e-9), "the arc starts 10 cm along the edge at 1 unit a cm");
            var o2 = WallShapeRule.Outline(Square("rounded", 10), 3.8);
            Assert.That(o2.Points, Has.Some.Matches<WallPoint>(p => Math.Abs(p.X - 38) < 1e-9 && Math.Abs(p.Y) < 1e-9), "10 cm is 38 units on the Lab's wall");
            var o3 = WallShapeRule.Outline(Square("rounded", 500), 1);
            Assert.That(o3.Points, Has.Some.Matches<WallPoint>(p => Math.Abs(p.X - 50) < 1e-9 && Math.Abs(p.Y) < 1e-9), "never more than half the edge");
            Assert.IsTrue(o3.Points.All(p => p.X >= -1e-9 && p.X <= 100 + 1e-9 && p.Y >= -1e-9 && p.Y <= 100 + 1e-9), "every arc stays inside its corners");
        }

        [Test]
        public void Outline_ARectIsItsFourCorners_APointItsSpot()
        {
            var rect = new WallShape { type = "rect", knots = new List<WallKnot> { K(1003, 114), K(1323, 0) } };
            CollectionAssert.AreEqual(new[] { new WallPoint(1003, 0), new WallPoint(1323, 0), new WallPoint(1323, 114), new WallPoint(1003, 114) }, WallShapeRule.KnotPoints(rect));
            var o = WallShapeRule.Outline(rect, 1);
            Assert.IsTrue(o.Closed);
            Assert.IsTrue(WallShapeRule.Inside(o.Points, 1100, 50));
            var point = new WallShape { type = "point", at = K(1802.7f, 58) };
            Assert.AreEqual(new WallPoint(1802.7f, 58), WallShapeRule.Outline(point, 1).Points.Single());
        }

        [Test]
        public void LengthPointAtSliceWindow_AlongAPolyline()
        {
            var p = new List<WallPoint> { new WallPoint(0, 0), new WallPoint(30, 0), new WallPoint(30, 40) };
            Assert.AreEqual(70, WallShapeRule.Length(p), 1e-9);
            var at = WallShapeRule.PointAt(p, 50);
            Assert.AreEqual((30.0, 20.0, 0.0, 1.0), (at.X, at.Y, at.Tx, at.Ty));
            var end = WallShapeRule.PointAt(p, 999);
            Assert.AreEqual((30.0, 40.0, 0.0, 1.0), (end.X, end.Y, end.Tx, end.Ty), "past its end: its last point and direction");
            var half = WallShapeRule.Slice(p, 0, 2, 0.5);
            Assert.AreEqual(new WallPoint(30, 5), half.Last(), "half of 70 is 35: 5 up the second edge");
            Assert.AreEqual(3, WallShapeRule.Slice(p, 0, 2, 1).Count);
            Assert.IsEmpty(WallShapeRule.Slice(p, 0, 2, 0));
            var tail = WallShapeRule.Window(p, 20, 40);
            CollectionAssert.AreEqual(new[] { new WallPoint(20, 0), new WallPoint(30, 0), new WallPoint(30, 10) }, tail, "a comet's tail from 20 to 40");
        }

        [Test]
        public void Offset_AClosedShapeGrowsOutwards_WhateverItsWinding_APathToItsLeft()
        {
            var sq = WallShapeRule.KnotPoints(Square());
            var grown = WallShapeRule.Box(WallShapeRule.Offset(sq, 3, true));
            Assert.AreEqual((-3.0, -3.0, 103.0, 103.0), (Math.Round(grown.X0, 6), Math.Round(grown.Y0, 6), Math.Round(grown.X1, 6), Math.Round(grown.Y1, 6)));
            var reversed = sq.AsEnumerable().Reverse().ToList();
            var grown2 = WallShapeRule.Box(WallShapeRule.Offset(reversed, 3, true));
            Assert.AreEqual(-3.0, Math.Round(grown2.X0, 6), "the other winding grows outwards too");
            var path = new List<WallPoint> { new WallPoint(0, 0), new WallPoint(100, 0) };
            Assert.AreEqual(3, WallShapeRule.Offset(path, 3, false)[0].Y, 1e-9, "a path moves to its left (y down: +y)");
            CollectionAssert.AreEqual(sq, WallShapeRule.Offset(sq, 0, true), "no distance, no change");
        }

        [Test]
        public void Round_CornerSmoothingRoundsAnOutline_MoreThanItsFourCorners_TheCollinearDropped()
        {
            var sq = WallShapeRule.KnotPoints(Square());
            var withMid = new List<WallPoint> { sq[0], new WallPoint(50, 0), sq[1], sq[2], sq[3] };
            Assert.AreEqual(4, WallShapeRule.Simplify(withMid, true).Count, "the collinear sample dropped");
            var r = WallShapeRule.Round(withMid, true, 1, 3.8);
            Assert.Greater(r.Count, 4, "test11w [regress]: corner smoothing rounds an outline");
            Assert.AreEqual(4 * 9, r.Count, "nine arc points a corner");
            double rmax = 6 * 3.8;
            Assert.That(r, Has.Some.Matches<WallPoint>(p => Math.Abs(p.X - rmax) < 1e-9 && Math.Abs(p.Y) < 1e-9), "an arc of s x 6 cm");
            CollectionAssert.AreEqual(withMid, WallShapeRule.Round(withMid, true, 0, 3.8), "s 0: unchanged");
        }

        [Test]
        public void Inside_ATapOnTheRegion_EvenOdd()
        {
            var o = WallShapeRule.Outline(PanoramaFixture.PacoOutline(), 1);
            Assert.IsTrue(WallShapeRule.Inside(o.Points, 1806.0, 51.6), "the Paco's position lies in its outline");
            Assert.IsFalse(WallShapeRule.Inside(o.Points, 1700, 51.6));
            Assert.IsFalse(WallShapeRule.Inside(o.Points, 1806, 100));
        }
    }
}
