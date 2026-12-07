// Tests for On tap's geometry: arc, route and facing
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The composed float's geometry (src/world/on-tap-compose.js tcpRoute, tcpCoil, tcpArc; on-tap.js tapDepth; round L2b): the line's
    // points and the arc's discs as the Lab's own functions answer (LabComposeExpected, generated), the arc and the model kept clear by the
    // solver, test15n [turn]'s hinge, the line's widths and ring
    [Category("Wall")]
    public class WallOnTapGeometryTests
    {
        private static SpotPoint P(double[] a, int i = 0) => new SpotPoint(a[i], a[i + 1]);
        private static SpotBox? Box(double[] m) => m == null ? (SpotBox?)null : new SpotBox(m[0], m[1], m[2], m[3]);
        private static bool Inside(SpotPoint q, SpotBox m) => q.X > m.X && q.X < m.X + m.W && q.Y > m.Y && q.Y < m.Y + m.H;

        [Test]
        public void TheLinesPoints_AsTheLab_ElbowsSCurvesAndTheCoil()
        {
            foreach (var sc in LabComposeExpected.Routes())
            {
                var pts = OnTapRouteRule.Points(P(sc.A), P(sc.E), sc.Kind, sc.Route, Box(sc.Model), sc.S, sc.Ring);
                // the joint in the clearance column: the Lab's second elbow ends 16 pt past it; the kit runs straight to it (PORT_MAP §12)
                bool atColumn = sc.Name.EndsWith("_at_the_clearance");
                int same = atColumn ? sc.Pts.Length / 2 - 4 : sc.Pts.Length / 2;
                Assert.AreEqual(atColumn ? same + 1 : same, pts.Count, sc.Name);
                if (atColumn) Assert.AreEqual(sc.E[0] + OnTapDecl.ElbowPt, sc.Pts[sc.Pts.Length - 2], 1e-9, "the Lab's end, past the joint");
                for (int i = 0; i < same; i++)
                {
                    Assert.AreEqual(sc.Pts[2 * i], pts[i].X, 1e-5, sc.Name + " x" + i);
                    Assert.AreEqual(sc.Pts[2 * i + 1], pts[i].Y, 1e-5, sc.Name + " y" + i);
                }
                Assert.AreEqual((sc.E[0], sc.E[1]), (pts.Last().X, pts.Last().Y), sc.Name + ": it ends at the joint");
                if (sc.Route == "around" && sc.Model != null && sc.Kind == "straight")
                    Assert.IsFalse(pts.Any(q => Inside(q, Box(sc.Model).Value)), sc.Name + ": the elbows pass the model on the joint's side");
            }
            Assert.IsEmpty(OnTapRouteRule.Points(new SpotPoint(0, 0), new SpotPoint(10, 10), "none", "around", null, 1, 12), "Line None");
        }

        [Test]
        public void TheXray_TheDirectLinesRunsInsideTheModel()
        {
            var m = new SpotBox(150, 200, 60, 120);
            var a = new SpotPoint(100, 300);
            var e = new SpotPoint(260, 180);
            var pencil = OnTapRouteRule.Points(a, e, "pencil", "direct", m, 1, 12);
            var runs = OnTapRouteRule.Xray(pencil, "direct", m);
            Assert.AreEqual(1, runs.Count, "the S-curve passes behind the model once");
            Assert.IsTrue(runs[0].All(q => Inside(q, m)) && runs[0].Count >= 2);
            Assert.IsEmpty(OnTapRouteRule.Xray(pencil, "around", m), "around: no x-ray");
            Assert.IsEmpty(OnTapRouteRule.Xray(OnTapRouteRule.Points(a, e, "rod", "direct", m, 1, 12), "direct", m),
                "the Lab's x-ray reads the points: a straight rod has none inside (Unity's ZTest Greater pass draws it: PORT_MAP §12)");
            Assert.IsTrue(OnTapRouteRule.Crosses(a, e, m));
            Assert.IsFalse(OnTapRouteRule.Crosses(a, new SpotPoint(100, 100), m));
        }

        [Test]
        public void TheWidthsAndTheRing_TheCodeDeclarations()
        {
            Assert.AreEqual(3, OnTapRouteRule.WidthPt("straight", 1));
            Assert.AreEqual(11, OnTapRouteRule.WidthPt("post", 1));
            Assert.AreEqual(2.5 * 1.25, OnTapRouteRule.WidthPt("spring", 1.25), 1e-12);
            Assert.AreEqual(3, OnTapRouteRule.WidthPt("unknown", 1), "a line not declared: 3 pt");
            Assert.AreEqual(7, OnTapRouteRule.HaloWidthPt("straight", 1), "3 pt + a 2 pt halo each side");
            Assert.AreEqual(12, OnTapRouteRule.RingRadius("dot", 1), "the 24 pt ring");
            Assert.AreEqual(27, OnTapRouteRule.RingRadius("show", 1), "54 pt round a shown marker");
        }

        [Test]
        public void TheArc_AsTheLab_UnderOrOverTheMarker_ItsBox()
        {
            foreach (var sc in LabComposeExpected.Arcs())
            {
                var arc = OnTapArcRule.Layout(new SpotPoint(sc.X, sc.Y), sc.N, 764);
                Assert.AreEqual(sc.Down, arc.Down, sc.Name);
                Assert.AreEqual(sc.BoxX, arc.Box.X, 1e-5, sc.Name);
                Assert.AreEqual(sc.BoxY, arc.Box.Y, 1e-5, sc.Name);
                Assert.AreEqual(sc.BoxW, arc.Box.W, 1e-5, sc.Name);
                Assert.AreEqual(sc.BoxH, arc.Box.H, 1e-5, sc.Name);
                Assert.AreEqual(sc.N, arc.Centres.Count);
                for (int i = 0; i < sc.N; i++)
                {
                    Assert.AreEqual(sc.Centres[2 * i], arc.Centres[i].X, 0.051, sc.Name + " x" + i);
                    Assert.AreEqual(sc.Centres[2 * i + 1], arc.Centres[i].Y, 0.051, sc.Name + " y" + i);
                    Assert.AreEqual(OnTapArcRule.RadiusPt, Math.Sqrt(Math.Pow(arc.Centres[i].X - sc.X, 2) + Math.Pow(arc.Centres[i].Y - sc.Y, 2)), 1e-9);
                }
            }
            Assert.IsNull(OnTapArcRule.Layout(new SpotPoint(0, 0), 0, 764), "no buttons, no arc");
        }

        [Test]
        public void TheArcsItems_TheRowOrRingTurnsKinds_AndTheSolverKeepsClearOfTheArcAndTheModel()
        {
            var kinds = new[] { new TapButton("then_now", "compare", "tap_then_now"), new TapButton("gallery", "gallery", "tap_gallery") };
            var row = new[] { "card", "guide", "save", "a", "b", "c" }.Select(k => new TapButton(k, "", "")).ToList();
            row[2] = new TapButton("media", "image", "tap_media", true, true, kinds);
            Assert.AreEqual(5, OnTapArcRule.Items(row, false).Count, "the row's cap");
            CollectionAssert.AreEqual(new[] { "then_now", "gallery" }, OnTapArcRule.Items(row, true).Select(b => b.Action), "Ring turn: Media's kinds take the slots");

            var band = new TileStories.Services.ScreenBand(16, 112, 374, 764, 80, null);
            var anchor = new SpotPoint(195, 420);
            var arc = OnTapArcRule.Layout(anchor, 4, band.Y1);
            var model = new SpotBox(120, 300, 60, 100);
            var own = new SpotBox(175, 405, 40, 30);
            var obs = OnTapArcRule.Obstacles(new[] { own }, arc, model);
            Assert.AreEqual(3, obs.Count);
            var spot = WorldSpotRule.Solve(anchor, 160, 90, new WorldSpotLook(), 8, 200, obs, band);
            Assert.IsNotNull(spot);
            Assert.IsFalse(WorldSpotRule.Hit(spot.Box, arc.Box, 8), "clear of the arc's box");
            Assert.IsFalse(WorldSpotRule.Hit(spot.Box, model, 8), "clear of the model's box (decided)");
            Assert.AreEqual(1, OnTapArcRule.Obstacles(null, null, model).Count);
        }

        [Test]
        public void TheHinge_At45TheWallsFloatTurns15OnItsNearEdge_SeenAt30_NoneFacingThePhone()
        {
            var f = OnTapFacingRule.Of(45, "wall", "plaque");
            Assert.AreEqual((15.0, true, 30.0), (f.HingeDeg, f.PivotRight, f.SeenDeg), "test15n [turn]");
            var l = OnTapFacingRule.Of(-50, "wall", "plaque");
            Assert.AreEqual((-20.0, false, 30.0), (l.HingeDeg, l.PivotRight, l.SeenDeg), "turned the other way: the other edge");
            Assert.AreEqual(0, OnTapFacingRule.Of(30, "wall", "plaque").HingeDeg, "at 30: still flat");
            Assert.AreEqual(20, OnTapFacingRule.Of(20, "wall", "card").SeenDeg);
            Assert.AreEqual(0, OnTapFacingRule.Of(45, "phone", "plaque").HingeDeg, "facing the phone: no hinge");
            Assert.AreEqual(0, OnTapFacingRule.Of(45, "wall", "plaque", 90).HingeDeg, "test15n's control: a hinge at 90 never turns");
            Assert.AreEqual(9, OnTapFacingRule.Of(0, "wall", "lectern").TiltDeg, "a lectern leans 9 deg");
            Assert.AreEqual(0, OnTapFacingRule.Lean(12, f), "hinged: no lean");
            Assert.AreEqual(12, OnTapFacingRule.Lean(12, OnTapFacingRule.Of(10, "wall", "plaque")));
        }
    }
}
