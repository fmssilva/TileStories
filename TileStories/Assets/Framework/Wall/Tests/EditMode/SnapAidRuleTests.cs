// The one overlap snap rule, the aids mask, the steps.
// §20: one value, the piece's overlap with its spot: 10 % snaps, 9 % not; games raise it and switch the outline and arrow off; the visitor's Hints and Pointers hide aids; no spot = Float.
// Pure, on the wall plane (metres).
using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class SnapAidRuleTests
    {
        private static List<WallPoint> Box(double x, double y, double w, double h) =>
            new() { new WallPoint(x, y + h), new WallPoint(x + w, y + h), new WallPoint(x + w, y), new WallPoint(x, y) };

        private static readonly List<WallPoint> Spot = Box(0, 0, 1, 1);

        [Test]
        public void TheOverlap_IsTheSpotsShareThePieceCovers()
        {
            Assert.AreEqual(1, SnapAidRule.Overlap(Box(0, 0, 1, 1), Spot), 1e-9, "on its spot");
            Assert.AreEqual(0, SnapAidRule.Overlap(Box(2, 0, 1, 1), Spot), 1e-9, "away");
            Assert.AreEqual(0.5, SnapAidRule.Overlap(Box(0.5, 0, 1, 1), Spot), 1e-9, "half across");
            Assert.AreEqual(0.25, SnapAidRule.Overlap(Box(0.5, 0.5, 1, 1), Spot), 1e-9, "a corner over");
            Assert.AreEqual(0.25, SnapAidRule.Overlap(Box(0.25, 0.25, 0.5, 0.5), Spot), 1e-9, "a small piece inside: its own area's share of the spot");
            var turned = new List<WallPoint> { new(0.5, 1.2), new(1.2, 0.5), new(0.5, -0.2), new(-0.2, 0.5) };
            Assert.Greater(SnapAidRule.Overlap(turned, Spot), 0.8, "a turned (perspective) quad clips as a polygon");
            var reversed = new List<WallPoint>(Box(0.5, 0, 1, 1));
            reversed.Reverse();
            Assert.AreEqual(0.5, SnapAidRule.Overlap(reversed, Spot), 1e-9, "either winding");
        }

        [Test]
        public void TenPercentSnaps_NinePercentDoesNot_AndTheFirstCornerDecidesNothing()
        {
            var aids = PlacingAids.Visit();
            Assert.AreEqual(0.10, aids.SnapOverlap, 1e-12);
            double ten = SnapAidRule.Overlap(Box(0.9, 0, 1, 1), Spot), nine = SnapAidRule.Overlap(Box(0.91, 0, 1, 1), Spot);
            Assert.AreEqual(0.10, ten, 1e-9);
            Assert.AreEqual(0.09, nine, 1e-9);
            Assert.IsTrue(SnapAidRule.Snaps(ten, aids), "10 % snaps");
            Assert.IsFalse(SnapAidRule.Snaps(nine, aids), "9 % does not");
            var firstCornerOut = Box(-0.4, 0, 1, 1);
            Assert.IsFalse(PointIn(firstCornerOut[0], Spot), "precondition: the piece's first corner is outside its spot");
            Assert.IsTrue(SnapAidRule.Snaps(SnapAidRule.Overlap(firstCornerOut, Spot), aids), "60 % over snaps whatever corner is outside");
        }

        [Test]
        public void Games_RaiseTheValue_AndHideTheOutlineAndArrow()
        {
            var easy = PlacingAids.Game(PlacingAids.EasyOverlap);
            var hard = PlacingAids.Game(PlacingAids.HardOverlap);
            Assert.IsTrue(SnapAidRule.Snaps(0.50, easy));
            Assert.IsFalse(SnapAidRule.Snaps(0.49, easy));
            Assert.IsTrue(SnapAidRule.Snaps(0.90, hard));
            Assert.IsFalse(SnapAidRule.Snaps(0.89, hard));
            Assert.IsFalse(easy.Outline || easy.Arrow, "a game hides the outline and the arrow");
            Assert.IsFalse(easy.Fly, "a game never flies the piece: the visitor carries it");
            var target = SnapAidRule.Show(PlacingStep.Target, true, easy);
            Assert.IsFalse(target.Outline || target.Arrow, "carried in a game: no outline, no arrow");
            var visit = SnapAidRule.Show(PlacingStep.Target, true, PlacingAids.Visit());
            Assert.IsTrue(visit.Outline && visit.Arrow, "carried in the visit: outline and arrow");
            Assert.IsFalse(SnapAidRule.Show(PlacingStep.Target, false, PlacingAids.Visit()).Arrow, "the arrow only while the visitor carries it");
        }

        [Test]
        public void TheVisitorsSettings_HideTheirAids()
        {
            var aids = PlacingAids.Visit();
            var noHints = aids.Seen(false, true);
            Assert.IsFalse(noHints.Outline || noHints.Arrow, "wall.hints off: no outline, no arrow");
            Assert.IsTrue(noHints.Edge);
            Assert.IsFalse(aids.Seen(true, false).Edge, "wall.pointers off: no chevron");
            Assert.AreEqual(aids.SnapOverlap, noHints.SnapOverlap, "the snap stays");
        }

        [Test]
        public void TheSteps_OneSequence()
        {
            var aids = PlacingAids.Visit();
            Assert.AreEqual(PlacingStep.Float, SnapAidRule.Step(false, true, false, 0, aids), "no spot: it floats, no aids");
            Assert.AreEqual(PlacingStep.Fly, SnapAidRule.Step(true, true, false, 0, aids), "spot on screen: it flies there");
            Assert.AreEqual(PlacingStep.Guide, SnapAidRule.Step(true, false, false, 0, aids), "spot off screen: guided from the side");
            Assert.AreEqual(PlacingStep.Target, SnapAidRule.Step(true, true, true, 0.5, aids), "carried: never snaps under the finger");
            Assert.AreEqual(PlacingStep.Snapped, SnapAidRule.Step(true, true, false, 0.1, aids), "let go at 10 %: snapped");
            Assert.AreEqual(PlacingStep.Target, SnapAidRule.Step(true, true, false, 0, aids.Carried()), "no flight: it waits for the visitor");
            var guide = SnapAidRule.Show(PlacingStep.Guide, false, aids);
            Assert.IsTrue(guide.Edge && !guide.Outline, "off screen: the chevron only");
            Assert.IsTrue(SnapAidRule.Show(PlacingStep.Snapped, false, aids).Corners, "snapped: the corners");
        }

        [Test]
        public void TheRest_PressesThePieceToTheSideNearestItsSpot()
        {
            var band = new ScreenRect(16, 60, 358, 700);
            var right = SnapAidRule.Rest(EdgeSide.Right, 300, 120, 80, band);
            Assert.AreEqual(band.Right - 120, right.L, 1e-9);
            Assert.AreEqual(260, right.T, 1e-9);
            var left = SnapAidRule.Rest(EdgeSide.Left, 10, 120, 80, band);
            Assert.AreEqual(band.L, left.L, 1e-9);
            Assert.AreEqual(band.T, left.T, 1e-9, "kept in the band");
            var top = SnapAidRule.Rest(EdgeSide.Top, 200, 120, 80, band);
            Assert.AreEqual(band.T, top.T, 1e-9);
            var arrow = SnapAidRule.Arrow(new ScreenPoint(0, 0), new ScreenPoint(100, 0));
            Assert.AreEqual(0, arrow[0].X, 1e-9);
            Assert.AreEqual(100, arrow[arrow.Count - 1].X, 1e-9, "the ribbon ends on the spot");
            Assert.AreEqual(1, SnapAidRule.RestScale(120, 80, band), 1e-9, "a small piece rests at its size");
            Assert.AreEqual(SnapAidRule.RestShare * 358 / 340, SnapAidRule.RestScale(340, 200, band), 1e-9, "a piece wider than the share shrinks to it at the side");
            Assert.AreEqual(1, SnapAidRule.RestScale(340, 200, new ScreenRect(0, 400, 358, 0)), 1e-9, "a band with no room (a full card over it): no scale, never 0 or NaN");
        }

        [Test]
        public void TheMediaVerb_FitsWithASpot_FloatsWithout()
        {
            Assert.AreEqual(WorldVerb.Snap, WorldMediaRule.Verb(new MediaWorld { w = "w:painting" }));
            Assert.AreEqual(WorldVerb.Float, WorldMediaRule.Verb(new MediaWorld()));
            Assert.AreEqual(WorldVerb.Float, WorldMediaRule.Verb(new MediaWorld { verb = MediaWorldVerbs.Float, w = "w:painting" }));
            Assert.AreEqual(WorldVerb.Overlay, WorldMediaRule.Verb(new MediaWorld { verb = MediaWorldVerbs.Over }));
            Assert.AreEqual("painting", WorldMediaRule.Spot(new MediaWorld { w = "w:painting" }));
            Assert.IsNull(WorldMediaRule.Spot(new MediaWorld { w = "" }));
            Assert.IsTrue(WorldMediaRule.Aided(WorldVerb.Snap));
            Assert.IsFalse(WorldMediaRule.Aided(WorldVerb.Float));
        }

        [Test]
        public void TheValue_ReadsAppThenWall_SameShape()
        {
            var app = new AppWorldDocument { placing = new WorldPlacing { snap_overlap = 0.5f } };
            var wall = new WorldDocument();
            Assert.AreEqual(PlacingAids.VisitOverlap, WorldClassResolver.SnapOverlapOf(null, null), 1e-9, "nothing set: 10 %");
            Assert.AreEqual(0.5, WorldClassResolver.SnapOverlapOf(wall, app), 1e-6, "the App tab's");
            wall.placing.snap_overlap = 0.3f;
            Assert.AreEqual(0.3, WorldClassResolver.SnapOverlapOf(wall, app), 1e-6, "the wall's over the App tab's");
            Assert.IsTrue(new WorldDocument().IsEmpty, "an untouched document stays empty");
            Assert.IsFalse(wall.IsEmpty, "a set overlap is a value");
        }

        [Test]
        public void TheParty_FullTheFirstTime_SoftAfter_NoneWhenTheWallIsFoundAgain()
        {
            Assert.AreEqual(SnapParty.Full, SnapAidRule.Party(0, SnapCause.Placed), "the first snap: the full celebration");
            Assert.AreEqual(SnapParty.Soft, SnapAidRule.Party(1, SnapCause.Placed), "dragged out and snapped again: soft");
            Assert.AreEqual(SnapParty.Soft, SnapAidRule.Party(5, SnapCause.Placed), "every later snap: soft");
            Assert.AreEqual(SnapParty.None, SnapAidRule.Party(0, SnapCause.Found), "back after the wall is found again: none");
            Assert.AreEqual(SnapParty.None, SnapAidRule.Party(3, SnapCause.Found));
        }

        [Test]
        public void APressLifts_OnlyPastTheTouchSlop()
        {
            Assert.IsFalse(SnapAidRule.Lifts(0, 0), "a tap");
            Assert.IsFalse(SnapAidRule.Lifts(SnapAidRule.LiftSlop * 0.6, SnapAidRule.LiftSlop * 0.6), "a tap's wobble");
            Assert.IsTrue(SnapAidRule.Lifts(SnapAidRule.LiftSlop + 0.1, 0), "past the slop");
            Assert.IsTrue(SnapAidRule.Lifts(0, -SnapAidRule.LiftSlop - 0.1), "any direction");
        }

        [Test]
        public void TheBar_FoldsAtTheHold_NeverUnderAScreenReader()
        {
            Assert.IsFalse(SnapAidRule.BarFolds(3.9, 4, false), "before the hold: open");
            Assert.IsTrue(SnapAidRule.BarFolds(4, 4, false), "at the hold: folds");
            Assert.IsFalse(SnapAidRule.BarFolds(60, 4, true), "a screen reader on: stays open");
        }

        private static bool PointIn(WallPoint p, List<WallPoint> box) => p.X > box[0].X && p.X < box[1].X && p.Y > box[2].Y && p.Y < box[0].Y;
    }
}
