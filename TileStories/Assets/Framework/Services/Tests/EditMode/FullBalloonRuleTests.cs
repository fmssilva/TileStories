using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    // The Full balloon's geometry (AT-23/26/33; FullBalloonRule, HandShapeRule's Balloon; the OT3 board's handOutline "balloon", O.turn,
    // O.knot, O.along, O.ribbon): the pear wider at the top with its knot at the bottom centre; the balloon turns its foot toward its
    // line, at most 45 deg; the knot half its height under its centre along the turn; the tape 16 px up the line from the knot, tilted
    // by 0.35 of the turn, its band the words + 14 and never under 34 wide.
    [Category("Services")]
    public class FullBalloonRuleTests
    {
        private static double[][] Outline(double w, double h)
        {
            var s = new HandSpec { Shape = HandShapeKind.Balloon, W = w, H = h, Amp = 0, Seed = 3 };
            return HandShapeRule.Centre(s).C;
        }

        [Test]
        public void TheBalloon_IsAPear_WiderAtTheTop_ItsKnotAtTheBottomCentre()
        {
            const double w = 46, h = 57;
            var c = Outline(w, h);
            double kn = HandShapeRule.BalloonKnotH(h), body = h - kn;
            double Width(double y0, double y1)
            {
                var xs = c.Where(p => p[1] >= y0 && p[1] <= y1).Select(p => p[0]).ToList();
                return xs.Count == 0 ? 0 : xs.Max() - xs.Min();
            }
            double upper = Width(body * 0.2, body * 0.35), lower = Width(body * 0.65, body * 0.8);
            Assert.Greater(upper, lower + 2, "wider at the top (the pear): " + upper + " vs " + lower);
            var low = c.OrderByDescending(p => p[1]).First();
            Assert.AreEqual(h, low[1], 1.0, "the knot reaches the box's bottom");
            Assert.AreEqual(w / 2, c.Where(p => p[1] > h - 1).Average(p => p[0]), 0.5, "the knot at the bottom centre");
            Assert.Less(Width(h - 1, h), w * 0.25, "the tie is small, not the body");
            var drawn = HandShapeRule.Build(new HandSpec { Shape = HandShapeKind.Balloon, W = w, H = h, Face = Color.white, Ink = Color.black, Shine = Color.white, Volume = true });
            Assert.Greater(drawn.Polys.Count, 2, "it draws: face, volume, line, shine");
        }

        [Test]
        public void TheTurn_BringsTheFootToTheLine_AtMost45Degrees()
        {
            var c = new Vector2(100, 100);
            Assert.AreEqual(0f, FullBalloonRule.Turn(c, new Vector2(100, 200)), 1e-4, "the line straight down: upright");
            Assert.AreEqual(45f, FullBalloonRule.Turn(c, new Vector2(0, 200)), 1e-3, "down-left: clockwise, the foot swings left");
            Assert.AreEqual(-45f, FullBalloonRule.Turn(c, new Vector2(200, 200)), 1e-3, "down-right: the other way");
            Assert.AreEqual(45f, FullBalloonRule.Turn(c, new Vector2(-300, 120)), 1e-3, "far left: held at the cap");
            Assert.AreEqual(20f, FullBalloonRule.Turn(c, new Vector2(-300, 120), 20f), 1e-3, "a client's cap");
        }

        [Test]
        public void TheKnot_IsHalfTheHeightUnderTheCentre_AlongTheTurn()
        {
            var c = new Vector2(50, 50);
            Assert.AreEqual(new Vector2(50, 78.5f), FullBalloonRule.Knot(c, 57, 0));
            var k = FullBalloonRule.Knot(c, 57, 45);
            Assert.Less(k.x, c.x, "turned clockwise: the foot to the left");
            Assert.AreEqual(28.5f, Vector2.Distance(k, c), 1e-3);
            // - turned toward its line, the knot lies on the way to the line's end
            var from = new Vector2(20, 120);
            var kk = FullBalloonRule.Knot(c, 57, FullBalloonRule.Turn(c, from));
            Assert.Less(Vector2.Angle(kk - c, from - c), 0.5f);
        }

        [Test]
        public void TheTape_Rides16pxUpTheLine_FromTheKnot_Tilted_AtLeast34Wide()
        {
            var pts = new List<Vector2> { new(0, 100), new(0, 60), new(0, 40) };
            Assert.AreEqual(new Vector2(0, 56), FullBalloonRule.Along(pts, FullBalloonRule.TapeAlong), "16 px back from the knot (the last point)");
            Assert.AreEqual(new Vector2(0, 100), FullBalloonRule.Along(pts, 500), "a short line: its tied end");
            Assert.AreEqual(14f, FullBalloonRule.TapeTilt(40f), 1e-4);
            Assert.AreEqual(34f, FullBalloonRule.TapeWidth(8f), "never under 34");
            Assert.AreEqual(54f, FullBalloonRule.TapeWidth(40f), "the words + 14");
            var band = FullBalloonRule.Band(54f);
            Assert.AreEqual(27f, band.Max(p => p.x), 1e-3);
            Assert.AreEqual(FullBalloonRule.TapeH / 2 + FullBalloonRule.TapeWave / 2, band.Max(p => p.y), 0.05, "a soft wave on its edge");
            var tail = FullBalloonRule.Tail(54f, 1);
            Assert.Greater(tail.Max(p => p.x), 27f, "the right tail past the band's end");
            Assert.Less(FullBalloonRule.Tail(54f, -1).Min(p => p.x), -27f, "the left one too");
        }
    }
}
