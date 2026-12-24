// The one overlap snap rule, the aids mask, the steps.
// §20: one value, the piece's overlap with its spot: 10 % snaps, 9 % not; games raise it and switch the outline and arrow off; the visitor's Hints and Pointers hide aids; no spot = Float.
// Pure, on the wall plane (metres). U-WC2-8c: Hold (Follow, Stay), the 50/60 Keep with its 0.3 s (lowered: lets go, never back), the spot's share of the free area, who follows, the data.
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

        private static ScreenPoint[] Quad(double x, double y, double w, double h, bool behind = false) =>
            new[] { new ScreenPoint(x, y, behind), new ScreenPoint(x + w, y), new ScreenPoint(x + w, y + h), new ScreenPoint(x, y + h) };

        [Test]
        public void TheShare_IsTheQuadsAreaInsideTheFreeArea_ZeroBehindTheCamera()
        {
            var area = new ScreenRect(0, 100, 390, 600);
            Assert.AreEqual(1, SnapAidRule.Share(Quad(50, 200, 100, 100), area), 1e-9, "inside");
            Assert.AreEqual(0.5, SnapAidRule.Share(Quad(-50, 200, 100, 100), area), 1e-9, "half off the left");
            Assert.AreEqual(0.25, SnapAidRule.Share(Quad(-50, 50, 100, 100), area), 1e-9, "a corner: a quarter");
            Assert.AreEqual(0, SnapAidRule.Share(Quad(400, 200, 100, 100), area), 1e-9, "off");
            Assert.AreEqual(0, SnapAidRule.Share(Quad(50, 200, 100, 100, behind: true), area), 1e-9, "a corner behind the camera: nothing seen");
            Assert.AreEqual(0, SnapAidRule.Share(null, area));
        }

        [Test]
        public void TheKeep_HysteresisOnBothSidesOfEachThreshold()
        {
            var s = KeepShares.Default;
            Assert.AreEqual((0.5, 0.6), (s.Keep, s.Back), "the framework's pair");
            Assert.IsTrue(SnapAidRule.Keep(0.50, true, 0, 1, s).Held, "held at 50 %");
            Assert.IsTrue(SnapAidRule.Keep(0.49, true, 0, 0.1, s).Held, "under 50 %: still held before the let-go time");
            Assert.IsFalse(SnapAidRule.Keep(0.49, true, 0, 0.3, s).Held, "under 50 % for 0.3 s: lets go");
            Assert.IsFalse(SnapAidRule.Keep(0.59, false, 0, 1, s).Held, "let go: 59 % does not bring it back");
            Assert.IsTrue(SnapAidRule.Keep(0.60, false, 0, 0, s).Held, "let go: 60 % brings it back");
            Assert.IsTrue(SnapAidRule.Keep(0.55, true, 0, 5, s).Held, "between the two, held stays held");
            Assert.IsFalse(SnapAidRule.Keep(0.55, false, 0, 5, s).Held, "between the two, let go stays let go");
        }

        [Test]
        public void TheKeep_LetsGoAfter03s_AReturnAboveResetsTheTimer()
        {
            var s = KeepShares.Default;
            var k = SnapAidRule.Keep(0.3, true, 0, 0.29, s);
            Assert.IsTrue(k.Held, "0.29 s under");
            Assert.AreEqual(0.29, k.UnderS, 1e-9);
            var back = SnapAidRule.Keep(0.8, true, k.UnderS, 0.1, s);
            Assert.AreEqual((true, 0.0), back, "back above keep: the timer starts again");
            Assert.IsTrue(SnapAidRule.Keep(0.3, true, back.UnderS, 0.29, s).Held, "so another 0.29 s does not let go");
            Assert.IsFalse(SnapAidRule.Keep(0.3, true, 0.29, SnapAidRule.LetGoS - 0.29, s).Held, "0.3 s in a row lets go");
        }

        [Test]
        public void WhoFollows_OnlyTheActiveUntouchedPieceInFollow()
        {
            Assert.IsTrue(SnapAidRule.Follows(PlacingHold.Follow, false, true));
            Assert.IsFalse(SnapAidRule.Follows(PlacingHold.Stay, false, true), "Stay never follows");
            Assert.IsFalse(SnapAidRule.Follows(PlacingHold.Follow, true, true), "a piece the visitor moved stays where he put it");
            Assert.IsFalse(SnapAidRule.Follows(PlacingHold.Follow, false, false), "only the active piece follows");
        }

        [Test]
        public void TheKeep_Lowered_StillLetsGo_NeverBringsItBack()
        {
            var s = KeepShares.Default;
            Assert.IsTrue(SnapAidRule.Keep(0.9, true, 0, 1, s, lowered: true).Held, "lowered, its place in view: held");
            Assert.IsTrue(SnapAidRule.Keep(0.2, true, 0, 0.1, s, lowered: true).Held, "lowered, under 50 %: the same 0.3 s");
            Assert.IsFalse(SnapAidRule.Keep(0.2, true, 0, 0.3, s, lowered: true).Held, "lowered with the piece on the wall: it still lets go, never frozen on the wall");
            Assert.IsFalse(SnapAidRule.Keep(1.0, false, 0, 1, s, lowered: true).Held, "lowered: never back, even with its place in view");
            Assert.IsTrue(SnapAidRule.Keep(1.0, false, 0, 1, s, lowered: false).Held, "level again: back");
        }

        [Test]
        public void TheHold_GamesAndComposeStay_AVisitTakesTheData()
        {
            Assert.AreEqual(PlacingHold.Follow, PlacingAids.Visit().Hold, "a visit follows by default");
            Assert.AreEqual(PlacingHold.Stay, PlacingAids.Game(0.5).Hold);
            Assert.AreEqual(PlacingHold.Stay, PlacingAids.Compose().Hold);
            Assert.IsTrue(PlacingAids.Compose().Can(PieceHandle.All), "Compose handles everything");
            Assert.AreEqual(PlacingHold.Stay, PlacingAids.Compose().Carried().Seen(false, false).Flat().Hold, "the masks keep the hold");
            Assert.AreEqual(PlacingHold.Stay, SnapAidRule.HoldOf(PlacingAids.Visit(), PlacingHold.Stay), "the developer's Stay turns a visit to Stay");
            Assert.AreEqual(PlacingHold.Follow, SnapAidRule.HoldOf(PlacingAids.Visit(), PlacingHold.Follow));
            Assert.AreEqual(PlacingHold.Stay, SnapAidRule.HoldOf(PlacingAids.Game(0.5), PlacingHold.Follow), "a game's Stay always wins");
            Assert.AreEqual(SnapParty.Soft, SnapAidRule.Party(0, SnapCause.Back), "a return is soft");
            Assert.AreEqual(SnapParty.Soft, SnapAidRule.Party(4, SnapCause.Back));
        }

        [Test]
        public void TheHoldData_DefaultsAppThenWall_ABadPairFallsBack_OldFilesLoad()
        {
            Assert.AreEqual(PlacingHold.Follow, WorldClassResolver.HoldOf(null, null));
            var k = WorldClassResolver.KeepOf(null, null);
            Assert.AreEqual((0.5, 0.6), (k.Keep, k.Back));
            var app = new AppWorldDocument { placing = new WorldPlacing { hold = "stay", keep_share = 0.4f, back_share = 0.7f } };
            var wall = new WorldDocument();
            Assert.AreEqual(PlacingHold.Stay, WorldClassResolver.HoldOf(wall, app), "the App tab's");
            k = WorldClassResolver.KeepOf(wall, app);
            Assert.AreEqual(0.4, k.Keep, 1e-6);
            Assert.AreEqual(0.7, k.Back, 1e-6);
            wall.placing.hold = "follow";
            wall.placing.back_share = 0.3f;
            Assert.AreEqual(PlacingHold.Follow, WorldClassResolver.HoldOf(wall, app), "the wall's over the App tab's");
            k = WorldClassResolver.KeepOf(wall, app);
            Assert.AreEqual((0.5, 0.6), (k.Keep, k.Back), "back under keep: the framework's pair");
            wall.placing.hold = " Stay ";
            Assert.AreEqual(PlacingHold.Stay, WorldClassResolver.HoldOf(wall, null), "the key read case-insensitive, trimmed");
            wall.placing.hold = "upside-down";
            Assert.AreEqual(PlacingHold.Follow, WorldClassResolver.HoldOf(wall, null), "an unknown key: Follow");
            var old = UnityEngine.JsonUtility.FromJson<AppWorldDocument>("{\"format\":\"app.world\",\"version\":1,\"placing\":{\"snap_overlap\":0.2}}");
            Assert.AreEqual("", old.placing.hold, "an old file loads without the new keys");
            Assert.IsFalse(WorldCell.IsSet(old.placing.keep_share));
            Assert.AreEqual(PlacingHold.Follow, WorldClassResolver.HoldOf(null, old));
            Assert.IsTrue(new WorldPlacing().IsEmpty);
            Assert.IsFalse(new WorldPlacing { hold = "stay" }.IsEmpty);
            Assert.IsFalse(new WorldPlacing { keep_share = 0.5f }.IsEmpty);
        }

        private static bool PointIn(WallPoint p, List<WallPoint> box) => p.X > box[0].X && p.X < box[1].X && p.Y > box[2].Y && p.Y < box[0].Y;
    }
}
