// Guiding to the place: stages, edges, squeeze, lights and the true angle.
// EdgeGuideRule on a 390 x 844 pt phone, 1 pt per cm unless said: distance off the screen, the stage between the levels' pair, the look rule,
// the first crossing on four edges, the squeeze and the blink; U-WC2-8b: one bearing per octant and behind, the corner zone, from the free area's centre; U-WC2-8c: Nearest.
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WallEdgeGuideRuleTests
    {
        private const double W = 390, H = 844;
        private static readonly ScreenPoint Middle = new(W / 2, H / 2);

        [Test]
        public void HowFarOff_ThePlacesDistanceFromTheScreenOnTheWall()
        {
            Assert.AreEqual(0, EdgeGuideRule.OffPt(new ScreenPoint(10, 10), W, H), "on the screen: 0");
            Assert.AreEqual(100, EdgeGuideRule.OffPt(new ScreenPoint(-100, 400), W, H), 1e-9, "left of it");
            Assert.AreEqual(50, EdgeGuideRule.OffPt(new ScreenPoint(W + 30, H + 40), W, H), 1e-9, "off a corner: the diagonal");
            Assert.AreEqual(1, EdgeGuideRule.OffM(new ScreenPoint(-100, 400), W, H, 1), 1e-9, "100 pt at 1 pt per cm: 1 m");
            Assert.AreEqual(0.25, EdgeGuideRule.OffM(new ScreenPoint(-100, 400), W, H, 4), 1e-9, "nearer the wall, more pt per cm: less wall");
        }

        [Test]
        public void TheStages_InViewEdgeSqueezeBurst_ByTheDistance_BetweenTheLevelsPair()
        {
            Assert.AreEqual((EdgeStage.InView, 0.0), EdgeGuideRule.StageOf(0, 2, 4));
            Assert.AreEqual((EdgeStage.Edge, 0.5), EdgeGuideRule.StageOf(1, 2, 4), "under 2 m: sliding to the edge");
            Assert.AreEqual((EdgeStage.Squeeze, 0.0), EdgeGuideRule.StageOf(2, 2, 4), "from 2 m: squeezed");
            Assert.AreEqual((EdgeStage.Squeeze, 0.5), EdgeGuideRule.StageOf(3, 2, 4), "halfway");
            Assert.AreEqual((EdgeStage.Burst, 1.0), EdgeGuideRule.StageOf(4, 2, 4), "at 4 m: the burst");
            Assert.AreEqual((EdgeStage.Burst, 1.0), EdgeGuideRule.StageOf(10, 2, 4));
            Assert.AreEqual(EdgeStage.Edge, EdgeGuideRule.StageOf(2.5, 3, 6).Stage, "the levels' own pair (1.2.11 / 2.5)");
        }

        [Test]
        public void TheLookRule_AwayOrLostBursts_LoweredRests_OnTheScreenStaysInView()
        {
            Assert.AreEqual(EdgeStage.Burst, EdgeGuideRule.StageOf(0.5, 2, 4, LookState.Away).Stage, "the string let go: the small panel");
            Assert.AreEqual(EdgeStage.Burst, EdgeGuideRule.StageOf(0.5, 2, 4, LookState.Lost).Stage);
            Assert.AreEqual(EdgeStage.Rest, EdgeGuideRule.StageOf(3, 2, 4, LookState.Lowered).Stage, "the phone lowered: nothing guides");
            Assert.AreEqual(EdgeStage.InView, EdgeGuideRule.StageOf(0, 2, 4, LookState.Away).Stage, "the place on the screen is in view");
            Assert.AreEqual(EdgeStage.Squeeze, EdgeGuideRule.StageOf(3, 2, 4, LookState.Edging).Stage, "Edging: by the distance");
        }

        [Test]
        public void TheEdge_TheLinesFirstCrossingWithTheScreen_OnFourEdges()
        {
            Assert.AreEqual((EdgeSide.Left, 0.0, 422.0), EdgeGuideRule.Exit(Middle, new ScreenPoint(-100, 422), W, H));
            Assert.AreEqual((EdgeSide.Right, W, 422.0), EdgeGuideRule.Exit(Middle, new ScreenPoint(600, 422), W, H));
            Assert.AreEqual((EdgeSide.Top, 195.0, 0.0), EdgeGuideRule.Exit(Middle, new ScreenPoint(195, -300), W, H), "the phone down: the top edge");
            Assert.AreEqual((EdgeSide.Bottom, 195.0, H), EdgeGuideRule.Exit(Middle, new ScreenPoint(195, 1200), W, H));
            var (side, x, y) = EdgeGuideRule.Exit(Middle, new ScreenPoint(-100, -100), W, H);
            Assert.AreEqual(EdgeSide.Left, side);
            Assert.AreEqual(0, x, 1e-9);
            Assert.AreEqual(422 - 522 * 195.0 / 295.0, y, 1e-9, "where the line leaves, never the panel's middle (AT-42)");
            Assert.AreEqual(EdgeSide.None, EdgeGuideRule.Exit(Middle, new ScreenPoint(100, 100), W, H).Side, "on the screen: no edge");
        }

        [Test]
        public void OneFrame_TheStageAndItsEdge_FromThePlaceSeen()
        {
            var g = EdgeGuideRule.Of(new ScreenPoint(-300, 422), W, H, 1, (2, 4));
            Assert.AreEqual(EdgeStage.Squeeze, g.Stage);
            Assert.AreEqual(3, g.OffM, 1e-9);
            Assert.AreEqual(EdgeSide.Left, g.Side);
            Assert.AreEqual((0.0, 422.0), (g.X, g.Y));
            var seen = EdgeGuideRule.Of(new ScreenPoint(100, 300), W, H, 1, (2, 4));
            Assert.AreEqual((EdgeStage.InView, EdgeSide.None), (seen.Stage, seen.Side), "in view: no edge");
            var app = new AppWorldDocument { guide_squeeze_m = 3, guide_burst_m = 6 };
            Assert.AreEqual(EdgeStage.Edge, EdgeGuideRule.Of(new ScreenPoint(-250, 422), W, H, 1, WorldClassResolver.GuideOf(new WorldDocument(), app)).Stage,
                "2.5 m under the App tab's 3 m / 6 m: still sliding");
        }

        [Test]
        public void TheSqueeze_AcrossTheEdge_FromWholeToSeventyPercent()
        {
            Assert.AreEqual(1, EdgeGuideRule.Squash(new EdgeGuide { Stage = EdgeStage.Edge, T = 0.9 }), "sliding: whole");
            Assert.AreEqual(1, EdgeGuideRule.Squash(new EdgeGuide { Stage = EdgeStage.Squeeze, T = 0 }), 1e-9);
            Assert.AreEqual(0.85, EdgeGuideRule.Squash(new EdgeGuide { Stage = EdgeStage.Squeeze, T = 0.5 }), 1e-9, "interpolated with the distance (AT-34)");
            Assert.AreEqual(EdgeGuideRule.SqueezeMin, EdgeGuideRule.Squash(new EdgeGuide { Stage = EdgeStage.Squeeze, T = 1 }), 1e-9);
            Assert.AreEqual(1, EdgeGuideRule.Squash(new EdgeGuide { Stage = EdgeStage.Burst, T = 1 }), "burst: the small panel instead");
        }

        [Test]
        public void TheLights_TheChevronBlinks_TheGlowFixedOnGlass_BlinkingWithout_FixedAtTheBurst()
        {
            Assert.AreEqual(1, EdgeGuideRule.Blink(0), 1e-9, "lit at 0");
            Assert.AreEqual(EdgeGuideRule.BlinkLow, EdgeGuideRule.Blink(0.6), 1e-9, "its low halfway through the 1.2 s period (a soft fade, never off)");
            Assert.AreEqual(1, EdgeGuideRule.Blink(1.2), 1e-9);
            Assert.AreEqual(0, EdgeGuideRule.ChevronAlpha(EdgeStage.InView, 0));
            Assert.AreEqual(0, EdgeGuideRule.ChevronAlpha(EdgeStage.Rest, 0));
            Assert.AreEqual(0.5, EdgeGuideRule.ChevronAlpha(EdgeStage.Edge, 0), 1e-9, "at the edge already a soft chevron (AT-27)");
            Assert.AreEqual(EdgeGuideRule.BlinkLow, EdgeGuideRule.ChevronAlpha(EdgeStage.Squeeze, 0.6), 1e-9, "blinking from 2 m");
            Assert.AreEqual(EdgeGuideRule.BlinkLow, EdgeGuideRule.ChevronAlpha(EdgeStage.Burst, 0.6), 1e-9, "and at the burst, both looks (AT-41)");
            Assert.AreEqual(0, EdgeGuideRule.GlowAlpha(EdgeStage.Edge, true, 0), "no glow before 2 m");
            Assert.AreEqual(1, EdgeGuideRule.GlowAlpha(EdgeStage.Squeeze, true, 0.6), "Premium: fixed (AT-39)");
            Assert.AreEqual(EdgeGuideRule.BlinkLow, EdgeGuideRule.GlowAlpha(EdgeStage.Squeeze, false, 0.6), 1e-9, "Playful: with the chevron");
            Assert.AreEqual(1, EdgeGuideRule.GlowAlpha(EdgeStage.Burst, false, 0.6), "at the burst lit and fixed in both (AT-41)");
            Assert.AreEqual((180.0, 0.0, 270.0, 90.0), (EdgeGuideRule.ChevronDeg(EdgeSide.Left), EdgeGuideRule.ChevronDeg(EdgeSide.Right),
                EdgeGuideRule.ChevronDeg(EdgeSide.Top), EdgeGuideRule.ChevronDeg(EdgeSide.Bottom)), "pointing out of its edge");
        }

        [Test]
        public void ThePlate_StaysSteadyAtTheBlinksTop_OnlyTheGoldBlinks()
        {
            Assert.AreEqual(0, EdgeGuideRule.PlateAlpha(EdgeStage.InView));
            Assert.AreEqual(0, EdgeGuideRule.PlateAlpha(EdgeStage.Rest));
            Assert.AreEqual(EdgeGuideRule.EdgeChevron, EdgeGuideRule.PlateAlpha(EdgeStage.Edge), 1e-9, "the soft chevron's plate at the edge");
            Assert.AreEqual(1, EdgeGuideRule.PlateAlpha(EdgeStage.Squeeze), "never a faded grey disc while the gold blinks low");
            Assert.AreEqual(1, EdgeGuideRule.PlateAlpha(EdgeStage.Burst));
            Assert.Greater(EdgeGuideRule.PlateAlpha(EdgeStage.Burst), EdgeGuideRule.ChevronAlpha(EdgeStage.Burst, 0.6), "at the blink's low the plate stays");
        }


        [Test]
        public void TheScreenAboveTheCard_IsTheCamerasAreaAboveAHalfCard()
        {
            Assert.AreEqual(506, EdgeGuideRule.ScreenAboveCard(H, 506), "the sheet's top");
            Assert.AreEqual(H, EdgeGuideRule.ScreenAboveCard(H, double.NaN), "no card: the whole screen");
            Assert.AreEqual(H, EdgeGuideRule.ScreenAboveCard(H, 0), "a card at the top (Full): the whole screen, never 0");
            Assert.AreEqual(H, EdgeGuideRule.ScreenAboveCard(H, 2000), "never past the screen");
        }

        [Test]
        public void TheChosenPlace_AlwaysGuided_InViewOrTheSqueezesLightsAtOnce()
        {
            const double Above = 506;
            var seen = EdgeGuideRule.Always(new ScreenPoint(200, 300), W, Above);
            Assert.AreEqual(EdgeStage.InView, seen.Stage);
            Assert.AreEqual(EdgeSide.None, seen.Side);
            var right = EdgeGuideRule.Always(new ScreenPoint(W + 5, 250), W, Above);
            Assert.AreEqual((EdgeStage.Squeeze, EdgeSide.Right), (right.Stage, right.Side), "always the glow and the blinking chevron");
            Assert.AreEqual(1, EdgeGuideRule.PlateAlpha(right.Stage));
            Assert.AreEqual(1, EdgeGuideRule.GlowAlpha(right.Stage, true, 0.6), "glass: the glow fixed");
            Assert.AreEqual(1, EdgeGuideRule.Squash(right), "no panel pressed: no squash");
            Assert.AreEqual(W, right.X, 1e-9);
            var under = EdgeGuideRule.Always(new ScreenPoint(195, 700), W, Above);
            Assert.AreEqual((EdgeStage.Squeeze, EdgeSide.Bottom), (under.Stage, under.Side));
            Assert.AreEqual(Above, under.Y, 1e-9, "the chevron at the card's top edge");
            Assert.AreEqual(90, EdgeGuideRule.ChevronDeg(under.Side), "pointing down");
            var behind = EdgeGuideRule.Always(new ScreenPoint(300, 250, behind: true), W, Above);
            Assert.AreEqual(EdgeSide.Left, behind.Side, "seen on the right while behind: the place is to the left");
            Assert.AreEqual(EdgeSide.Bottom, EdgeGuideRule.Always(new ScreenPoint(W / 2, Above / 2, behind: true), W, Above).Side, "right behind: turn round");
        }
        private static readonly ScreenRect Free = new(0, 120, 390, 560);

        [Test]
        public void OneBearingPerOctant_TheTrueAngle_FromTheFreeAreasCentre()
        {
            double cx = Free.L + Free.W / 2, cy = Free.T + Free.H / 2;
            var seen = new System.Collections.Generic.HashSet<(EdgeSide, EdgeSide)>();
            for (int k = 0; k < 8; k++)
            {
                double deg = 45 * k + 10;
                var p = new ScreenPoint(cx + 2000 * System.Math.Cos(deg * System.Math.PI / 180), cy + 2000 * System.Math.Sin(deg * System.Math.PI / 180));
                var b = EdgeGuideRule.Bearing(p, Free);
                Assert.AreEqual(deg, b.Deg, 1e-6, "octant " + k + ": the true angle, never a side's");
                Assert.IsTrue(b.Off, "off the area");
                Assert.IsTrue(b.X >= Free.L - 1e-6 && b.X <= Free.Right + 1e-6 && b.Y >= Free.T - 1e-6 && b.Y <= Free.Bottom + 1e-6, "the exit on the free area's edge");
                Assert.AreEqual(System.Math.Atan2(b.Y - cy, b.X - cx) * 180 / System.Math.PI, deg > 180 ? deg - 360 : deg, 1e-6, "the exit on the line from the free area's centre");
                seen.Add((b.Side, b.Corner));
            }
            Assert.GreaterOrEqual(seen.Count, 6, "the octants land on different sides and corners");
            var up = EdgeGuideRule.Bearing(new ScreenPoint(cx, -500), Free);
            Assert.AreEqual((270.0, EdgeSide.Top, EdgeSide.None), (up.Deg, up.Side, up.Corner), "straight up: the top's middle");
            Assert.AreEqual(Free.T, up.Y, 1e-9, "the free area's top, not the screen's");
            var down = EdgeGuideRule.Bearing(new ScreenPoint(cx, 2000), Free);
            Assert.AreEqual((90.0, EdgeSide.Bottom), (down.Deg, down.Side));
            Assert.AreEqual(Free.Bottom, down.Y, 1e-9, "above the nav bar / dock");
            Assert.IsFalse(EdgeGuideRule.Bearing(new ScreenPoint(cx + 10, cy), Free).Off, "in the free area: no edge");
            Assert.IsTrue(EdgeGuideRule.Bearing(new ScreenPoint(cx, 60), Free).Off, "under the search (above the free area's top): off, on the screen or not");
        }

        [Test]
        public void Behind_OneRule_TheMirrorThroughTheCentre_PushedOff()
        {
            double cx = Free.L + Free.W / 2, cy = Free.T + Free.H / 2;
            var behindRight = EdgeGuideRule.Bearing(new ScreenPoint(cx + 100, cy, behind: true), Free);
            Assert.AreEqual(EdgeSide.Left, behindRight.Side, "seen on the right while behind: turn left");
            Assert.AreEqual(180, behindRight.Deg, 1e-6);
            var behindIn = EdgeGuideRule.Bearing(new ScreenPoint(cx + 20, cy + 10, behind: true), Free);
            Assert.IsTrue(behindIn.Off, "behind is never in view, even mirrored into the middle");
            var dead = EdgeGuideRule.Bearing(new ScreenPoint(cx, cy, behind: true), Free);
            Assert.AreEqual((EdgeSide.Bottom, 90.0), (dead.Side, dead.Deg), "right behind: turn round, the bottom");
            var t = EdgeGuideRule.Toward(new ScreenPoint(cx + 100, cy, behind: true), Free);
            Assert.IsFalse(t.Behind);
            Assert.Less(t.X, Free.L, "pushed off the area");
            Assert.AreEqual(EdgeGuideRule.Always(new ScreenPoint(300, 250, behind: true), W, 506).Side, EdgeSide.Left, "Always reads the same rule");
        }

        [Test]
        public void TheCornerZone_FifteenPercentOfASidesEnd_RestsThePieceInTheCorner()
        {
            double share = EdgeGuideRule.CornerShare;
            Assert.AreEqual(0.15, share, 1e-9);
            Assert.AreEqual(EdgeSide.Right, EdgeGuideRule.CornerOf(EdgeSide.Top, Free.Right - 0.14 * Free.W, Free.T, Free), "14 % from the end: the corner");
            Assert.AreEqual(EdgeSide.None, EdgeGuideRule.CornerOf(EdgeSide.Top, Free.Right - 0.16 * Free.W, Free.T, Free), "16 %: the side");
            Assert.AreEqual(EdgeSide.Top, EdgeGuideRule.CornerOf(EdgeSide.Left, Free.L, Free.T + 0.10 * Free.H, Free));
            Assert.AreEqual(EdgeSide.Bottom, EdgeGuideRule.CornerOf(EdgeSide.Right, Free.Right, Free.Bottom - 0.05 * Free.H, Free));
            double cx = Free.L + Free.W / 2, cy = Free.T + Free.H / 2;
            var diag = EdgeGuideRule.Bearing(new ScreenPoint(cx + 3000, cy - 3000 * Free.H / Free.W), Free);
            Assert.AreNotEqual(EdgeSide.None, diag.Corner, "the diagonal: a corner");
            var rest = SnapAidRule.Rest(diag.Side, EdgeGuideRule.Along(diag, Free), 120, 80, Free);
            Assert.AreEqual(Free.Right, rest.Right, 1e-6, "in the corner: at the right");
            Assert.AreEqual(Free.T, rest.T, 1e-6, "and at the top");
            var mid = EdgeGuideRule.Bearing(new ScreenPoint(cx, -500), Free);
            var midRest = SnapAidRule.Rest(mid.Side, EdgeGuideRule.Along(mid, Free), 120, 80, Free);
            Assert.AreEqual(cx, midRest.L + midRest.W / 2, 1e-6, "outside the zone: centred on the exit");
        }

        [Test]
        public void TheExit_OnAFreeArea_NotTheScreen()
        {
            var (side, x, y) = EdgeGuideRule.Exit(new ScreenPoint(195, 400), new ScreenPoint(195, 2000), Free);
            Assert.AreEqual((EdgeSide.Bottom, 195.0, Free.Bottom), (side, x, y));
            Assert.AreEqual(EdgeSide.Left, EdgeGuideRule.Exit(new ScreenPoint(195, 400), new ScreenPoint(-50, 400), new ScreenRect(40, 120, 300, 560)).Side);
            Assert.AreEqual(40, EdgeGuideRule.Exit(new ScreenPoint(195, 400), new ScreenPoint(-50, 400), new ScreenRect(40, 120, 300, 560)).X, 1e-9, "the area's left, not the screen's 0");
        }

        [Test]
        public void NotFinite_BehindStraightDown_AndNoAreaNoBearing()
        {
            foreach (var bad in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
            {
                var b = EdgeGuideRule.Bearing(new ScreenPoint(bad, 300), Free);
                Assert.AreEqual((EdgeSide.Bottom, 90.0), (b.Side, b.Deg), "a place with no screen point: behind, straight down");
                Assert.IsTrue(double.IsFinite(b.X) && double.IsFinite(b.Y), "the exit is a real point");
                var c = EdgeGuideRule.Bearing(new ScreenPoint(100, bad, behind: true), Free);
                Assert.AreEqual((EdgeSide.Bottom, 90.0), (c.Side, c.Deg));
            }
            Assert.IsFalse(EdgeGuideRule.Bearing(new ScreenPoint(5000, 300), new ScreenRect(0, 0, 0, 500)).Off, "no width: no bearing");
            Assert.IsFalse(EdgeGuideRule.Bearing(new ScreenPoint(5000, 300), new ScreenRect(0, 0, 390, 0)).Off, "no height: no bearing");
            Assert.IsFalse(EdgeGuideRule.Bearing(new ScreenPoint(5000, 300), new ScreenRect(double.NaN, 0, 390, 500)).Off, "a broken area: no bearing");
        }

        [Test]
        public void TheOctantBoundaries_ExactDegrees_TheSideTheRayMeetsFirst()
        {
            double cx = Free.L + Free.W / 2, cy = Free.T + Free.H / 2, hw = Free.W / 2, hh = Free.H / 2;
            var axis = new[] { (0, EdgeSide.Right), (90, EdgeSide.Bottom), (180, EdgeSide.Left), (270, EdgeSide.Top) };
            foreach (var (deg, side) in axis)
            {
                double r = deg * System.Math.PI / 180;
                var b = EdgeGuideRule.Bearing(new ScreenPoint(cx + 3000 * System.Math.Cos(r), cy + 3000 * System.Math.Sin(r)), Free);
                Assert.AreEqual(deg, b.Deg, 1e-9, $"{deg}");
                Assert.AreEqual((side, EdgeSide.None), (b.Side, b.Corner), $"{deg}: the middle of the side");
            }
            foreach (var deg in new[] { 45, 135, 225, 315 })
            {
                double r = deg * System.Math.PI / 180, dx = System.Math.Cos(r), dy = System.Math.Sin(r);
                var b = EdgeGuideRule.Bearing(new ScreenPoint(cx + 3000 * dx, cy + 3000 * dy), Free);
                Assert.AreEqual(deg, b.Deg, 1e-9, $"{deg}");
                var side = System.Math.Abs(dx) * hh >= System.Math.Abs(dy) * hw ? (dx > 0 ? EdgeSide.Right : EdgeSide.Left) : (dy > 0 ? EdgeSide.Bottom : EdgeSide.Top);
                Assert.AreEqual(side, b.Side, $"{deg}: the side the ray meets first");
                Assert.AreEqual(System.Math.Atan2(b.Y - cy, b.X - cx) * 180 / System.Math.PI, deg > 180 ? deg - 360 : deg, 1e-6, $"{deg}: the exit on the ray");
            }
        }

        [Test]
        public void Nearest_APlaceStillInside_LeavesByItsNearestSide_OutsideItIsTheBearing()
        {
            var tl = EdgeGuideRule.Nearest(new ScreenPoint(30, 140), Free);
            Assert.AreEqual(EdgeSide.Top, tl.Side, "20 pt from the top, 30 from the left: the top");
            Assert.AreEqual(EdgeSide.Left, tl.Corner, "in the top-left corner zone");
            Assert.AreEqual((30.0, 120.0), (tl.X, tl.Y), "on the area's edge");
            Assert.IsTrue(tl.Off, "a side to rest by");
            var right = EdgeGuideRule.Nearest(new ScreenPoint(380, 400), Free);
            Assert.AreEqual((EdgeSide.Right, EdgeSide.None), (right.Side, right.Corner));
            Assert.AreEqual(System.Math.Atan2(400 - (Free.T + Free.H / 2), 390 - Free.W / 2) * 180 / System.Math.PI, right.Deg, 1e-6, "the angle from the centre to that edge point");
            var bottom = EdgeGuideRule.Nearest(new ScreenPoint(200, 670), Free);
            Assert.AreEqual(EdgeSide.Bottom, bottom.Side);
            var out1 = new ScreenPoint(-200, 300);
            var b = EdgeGuideRule.Bearing(out1, Free);
            var n = EdgeGuideRule.Nearest(out1, Free);
            Assert.AreEqual((b.Deg, b.Side, b.X, b.Y), (n.Deg, n.Side, n.X, n.Y), "off the area: the true bearing");
            Assert.IsFalse(EdgeGuideRule.Nearest(new ScreenPoint(10, 10), new ScreenRect(0, 0, 0, 0)).Off, "no area: nowhere");
        }
    }
}
