// Guiding to the place: the stages by distance, the edge the line leaves by, the squeeze and the lights
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // EdgeGuideRule (D3, AT-24/27/34..43; plan WC: WC-U2) on a phone's screen (390 x 844 pt), 1 pt per cm on the wall unless said: the
    // place's distance off the screen in metres, the stage between Squeezed from and Bursts at (the levels' pair), the look rule's
    // states over it, the first crossing with the screen's rectangle on the four edges, the squeeze and the blink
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
            // - off a corner: the edge the line crosses first (left at 0.661 of the way, before the top at 0.808), at the line's height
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

        // ---- the chosen place at Half (DC-80, DC-87, DC-88) ----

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
            // - just off the right edge (a few cm, where the panel's guide would still be soft): lit at once
            var right = EdgeGuideRule.Always(new ScreenPoint(W + 5, 250), W, Above);
            Assert.AreEqual((EdgeStage.Squeeze, EdgeSide.Right), (right.Stage, right.Side), "always the glow and the blinking chevron");
            Assert.AreEqual(1, EdgeGuideRule.PlateAlpha(right.Stage));
            Assert.AreEqual(1, EdgeGuideRule.GlowAlpha(right.Stage, true, 0.6), "glass: the glow fixed");
            Assert.AreEqual(1, EdgeGuideRule.Squash(right), "no panel pressed: no squash");
            Assert.AreEqual(W, right.X, 1e-9);
            // - under the Half card: on the screen, below the camera's area = off by the bottom edge, the chevron pointing down
            var under = EdgeGuideRule.Always(new ScreenPoint(195, 700), W, Above);
            Assert.AreEqual((EdgeStage.Squeeze, EdgeSide.Bottom), (under.Stage, under.Side));
            Assert.AreEqual(Above, under.Y, 1e-9, "the chevron at the card's top edge");
            Assert.AreEqual(90, EdgeGuideRule.ChevronDeg(under.Side), "pointing down");
            // - behind the camera (projected mirrored): turn the other way
            var behind = EdgeGuideRule.Always(new ScreenPoint(300, 250, behind: true), W, Above);
            Assert.AreEqual(EdgeSide.Left, behind.Side, "seen on the right while behind: the place is to the left");
            Assert.AreEqual(EdgeSide.Bottom, EdgeGuideRule.Always(new ScreenPoint(W / 2, Above / 2, behind: true), W, Above).Side, "right behind: turn round");
        }
    }
}
