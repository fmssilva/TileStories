// Tests for the world's one line: its shape from the anchor's centre to the body's centre
using System;
using System.Linq;
using NUnit.Framework;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The line's points (WorldLineRule; the Lab's wall-panel.js tcpPath, tcpBez, tcpCoil; WP-59, OT-59): from the anchor's centre to the
    // body's centre, no ring; String and Pencil a soft S whose wave is OnTapDecl's (OT-115: 24 pt, at most 11 % of the length); the rest straight; a Spring coils
    [Category("Wall")]
    public class WallWorldLineRuleTests
    {
        private static double Across(SpotPoint a, SpotPoint e, SpotPoint q)
        {
            double dx = e.X - a.X, dy = e.Y - a.Y, l = Math.Sqrt(dx * dx + dy * dy);
            return ((q.X - a.X) * -dy + (q.Y - a.Y) * dx) / l;
        }

        // OT-39: the line drawn in from the marker shows the first share of its length, its last point cut on the way
        [Test]
        public void DrawnIn_TheFirstShareOfTheLength_FromTheAnchor_ItsLastPointCut()
        {
            var pts = new[] { new UnityEngine.Vector3(0, 0, 0), new UnityEngine.Vector3(1, 0, 0), new UnityEngine.Vector3(1, 3, 0) };
            var part = new System.Collections.Generic.List<UnityEngine.Vector3>();
            WorldLineView.Part(pts, 0f, part);
            Assert.AreEqual(2, part.Count, "nothing drawn: the anchor, twice");
            Assert.AreEqual(UnityEngine.Vector3.zero, part[1]);
            WorldLineView.Part(pts, 0.5f, part);
            Assert.AreEqual(3, part.Count, "half of 4: the first stretch and one of the second");
            Assert.AreEqual(1f, part[2].x, 1e-5);
            Assert.AreEqual(1f, part[2].y, 1e-5);
            WorldLineView.Part(pts, 1f, part);
            Assert.AreEqual(pts[2], part[part.Count - 1], "whole: it reaches the body");
        }

        [Test]
        public void CentreToCentre_StraightKinds_TwoPoints_NoRing()
        {
            var a = new SpotPoint(100, 300);
            var e = new SpotPoint(260, 180);
            foreach (var kind in new[] { "straight", "rod", "post", "anything" })
            {
                var pts = WorldLineRule.Points(a, e, kind, 1);
                Assert.AreEqual(2, pts.Count, kind);
                Assert.AreEqual((a.X, a.Y, e.X, e.Y), (pts[0].X, pts[0].Y, pts[1].X, pts[1].Y), kind + ": the anchor's centre to the body's, no ring");
            }
            Assert.IsEmpty(WorldLineRule.Points(a, e, "none", 1), "None: no line");
        }

        [Test]
        public void StringAndPencil_ASoftS_ItsWave36Pt_AtMost15PercentOfTheLength()
        {
            var a = new SpotPoint(0, 0);
            foreach (var (e, s, wave) in new[] { (new SpotPoint(400, 0), 1.0, 36.0), (new SpotPoint(100, 0), 1.0, 15.0), (new SpotPoint(0, 600), 2.0, 72.0), (new SpotPoint(400, 0), 0.35, 36.0) })
                foreach (var kind in new[] { "string", "pencil" })
                {
                    var pts = WorldLineRule.Points(a, e, kind, s);
                    string what = kind + " to " + e.X + "," + e.Y + " s" + s;
                    Assert.AreEqual(WorldLineRule.CurveSegments + 1, pts.Count, what);
                    Assert.AreEqual((a.X, a.Y), (pts[0].X, pts[0].Y), what + ": from the anchor's centre");
                    Assert.AreEqual((e.X, e.Y), (pts.Last().X, pts.Last().Y), what + ": to the body's centre");
                    // - the middle on the straight line (the S crosses it), a quarter along 0.28125 x the wave to one side, three quarters to the other
                    var mid = pts[WorldLineRule.CurveSegments / 2];
                    Assert.AreEqual(0, Across(a, e, mid), 1e-9, what + ": the S crosses the line at its middle");
                    Assert.AreEqual(0.28125 * wave, Across(a, e, pts[6]), 1e-9, what + ": a quarter along");
                    Assert.AreEqual(-0.28125 * wave, Across(a, e, pts[18]), 1e-9, what + ": three quarters along, the other way");
                }
        }

        [Test]
        public void ASpring_CoilsAlongIt_EndsAtTheBodysCentre_EasedAtBothEnds()
        {
            var a = new SpotPoint(0, 0);
            var e = new SpotPoint(200, 0);
            var pts = WorldLineRule.Points(a, e, "spring", 1);
            Assert.AreEqual(101, pts.Count, "a point every 2 pt, and the end");
            Assert.AreEqual((200.0, 0.0), (pts.Last().X, pts.Last().Y));
            Assert.AreEqual(0, pts[0].Y, 1e-9, "eased in: no swing at the anchor");
            Assert.LessOrEqual(pts.Max(q => Math.Abs(q.Y)), WorldLineRule.CoilAmpPt + 1e-9, "5 pt each way at most");
            Assert.Greater(pts.Max(q => Math.Abs(q.Y)), 4.5, "it does coil");
        }

        [Test]
        public void TheSeenPart_EndsWhereItGoesUnderTheBody_OnItsEdge()
        {
            var body = new SpotBox(200, 100, 100, 100);
            var straight = WorldLineRule.Seen(WorldLineRule.Points(new SpotPoint(0, 150), new SpotPoint(250, 150), "straight", 1), body);
            Assert.AreEqual(2, straight.Count);
            Assert.AreEqual((200.0, 150.0), (straight[1].X, straight[1].Y), "cut on the body's left edge");
            var s = WorldLineRule.Seen(WorldLineRule.Points(new SpotPoint(0, 150), new SpotPoint(250, 150), "string", 1), body);
            Assert.AreEqual(200, s.Last().X, 1e-9, "the S cut on the same edge");
            Assert.IsTrue(s.Take(s.Count - 1).All(q => q.X < 200), "nothing of it under the body");
            Assert.IsEmpty(WorldLineRule.Seen(WorldLineRule.Points(new SpotPoint(250, 150), new SpotPoint(260, 160), "straight", 1), body), "from inside: none");
            Assert.AreEqual(2, WorldLineRule.Seen(WorldLineRule.Points(new SpotPoint(0, 0), new SpotPoint(50, 0), "straight", 1), body).Count, "a body elsewhere: whole");
            // - from up and to the right (a place off the screen): it enters through the top edge, never stops on the top edge's line outside the box
            var diag = WorldLineRule.Seen(WorldLineRule.Points(new SpotPoint(400, -100), new SpotPoint(250, 150), "straight", 1), body);
            Assert.AreEqual((280.0, 100.0), (diag[1].X, diag[1].Y), "on the box's top edge, inside its width");
            var side = WorldLineRule.Seen(WorldLineRule.Points(new SpotPoint(500, 120), new SpotPoint(250, 150), "straight", 1), body);
            Assert.AreEqual(300, side[1].X, 1e-9, "on the right edge");
            Assert.AreEqual(144, side[1].Y, 1e-9);
        }

        [Test]
        public void OT120_TheWholeSoftS_OnTheSeenRun_BothWaysAcross_EndingOnTheBodysEdge()
        {
            var body = new SpotBox(200, 100, 100, 100);
            var pts = WorldLineRule.SeenPoints(new SpotPoint(0, 150), new SpotPoint(250, 150), "string", 1, body);
            Assert.AreEqual(WorldLineRule.CurveSegments + 1, pts.Count, "the whole curve, nothing cut");
            Assert.AreEqual((0.0, 150.0), (pts[0].X, pts[0].Y), "from the anchor");
            Assert.AreEqual((200.0, 150.0), (pts.Last().X, pts.Last().Y), "to the edge the straight run meets");
            double up = pts.Min(q => q.Y - 150), down = pts.Max(q => q.Y - 150);
            Assert.Less(up, -3, "one way across");
            Assert.Greater(down, 3, "and the other: an S, not an arc");
            Assert.AreEqual(2, WorldLineRule.SeenPoints(new SpotPoint(0, 150), new SpotPoint(250, 150), "straight", 1, body).Count, "Straight stays two points");
            Assert.IsEmpty(WorldLineRule.SeenPoints(new SpotPoint(250, 150), new SpotPoint(260, 160), "string", 1, body), "from inside: none");
        }

        [Test]
        public void TheWidths_TheCodeDeclarations()
        {
            Assert.AreEqual(3, WorldLineRule.WidthPt("straight", 1));
            Assert.AreEqual(11, WorldLineRule.WidthPt("post", 1));
            Assert.AreEqual(2.5 * 1.25, WorldLineRule.WidthPt("spring", 1.25), 1e-12);
            Assert.AreEqual(3, WorldLineRule.WidthPt("unknown", 1), "a line not declared: 3 pt");
            Assert.AreEqual(7, WorldLineRule.HaloWidthPt("straight", 1), "3 pt + a 2 pt halo each side");
        }

        // The Lab's tcpPath / tcpCoil on its line scenes (the exporter's 5c): every point
        [Test]
        public void EveryKind_TheLabsPoints()
        {
            Assert.GreaterOrEqual(LabWorldExpected.Lines().Count, 6);
            // - OT-115: String and Pencil wave more than the Lab's 18 pt / 8 % (OnTapDecl); their S is pinned by the test above
            foreach (var l in LabWorldExpected.Lines().Where(l => l.Kind != "string" && l.Kind != "pencil"))
            {
                var pts = WorldLineRule.Points(new SpotPoint(l.A[0], l.A[1]), new SpotPoint(l.E[0], l.E[1]), l.Kind, l.S);
                Assert.AreEqual(l.Pts.Length / 2, pts.Count, l.Kind + ": the points");
                for (int i = 0; i < pts.Count; i++)
                {
                    Assert.AreEqual(l.Pts[2 * i], pts[i].X, 1e-5, l.Kind + " x " + i);
                    Assert.AreEqual(l.Pts[2 * i + 1], pts[i].Y, 1e-5, l.Kind + " y " + i);
                }
            }
        }
    }
}
