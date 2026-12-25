// The flight, the printer, the pieces at once and the resting clear.
// 300/400/450 ms by kind (the theme's, app/world.json › fly overrides, the wall's wins); Reduce motion appears in place; a live target; the printer's out / still / back; ≤ 10 Float;
// a guided piece slides past the dock and the Guide (SnapAidRule.Rest); where a Float rests: WorldArrangeRuleTests. Pure.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldFlyRuleTests
    {
        [Test]
        public void TheTimes_300_400_450_FromTheTheme_DataOverrides_TheWallWins()
        {
            Assert.AreEqual(0.3, WorldClassResolver.FlyOf(FlyKind.Switch, null), 1e-4, "switch");
            Assert.AreEqual(0.4, WorldClassResolver.FlyOf(FlyKind.Item, null), 1e-4, "item to item");
            Assert.AreEqual(0.45, WorldClassResolver.FlyOf(FlyKind.Print, null), 1e-4, "printer");
            var app = new AppWorldDocument();
            app.fly.print_ms = 600;
            Assert.AreEqual(0.6, WorldClassResolver.FlyOf(FlyKind.Print, new WorldDocument(), app), 1e-6, "app/world.json › fly overrides the theme");
            var wall = new WorldDocument();
            wall.fly.print_ms = 500;
            Assert.AreEqual(0.5, WorldClassResolver.FlyOf(FlyKind.Print, wall, app), 1e-6, "the wall's world.json wins");
            Assert.AreEqual(0.4, WorldClassResolver.FlyOf(FlyKind.Item, wall, app), 1e-4, "an empty kind keeps the theme's");
            Assert.IsFalse(app.IsEmpty, "fly counts as stored");
        }

        [Test]
        public void AFrame_EasesOut_PrintTiltsBackStraight_DoneAtItsTime_ReduceMotionAppearsInPlace()
        {
            var start = WorldFlyRule.Frame(0, 0.45, false, FlyKind.Print);
            Assert.AreEqual(0, start.Ease, 1e-9);
            Assert.AreEqual(1, start.Tilt, 1e-9, "the printer leaves tilted");
            Assert.IsTrue(start.Trail && !start.Done, "a trail while flying");
            var half = WorldFlyRule.Frame(0.225, 0.45, false, FlyKind.Print);
            Assert.AreEqual(0.75, half.Ease, 1e-9, "ease out");
            Assert.AreEqual(0.25, half.Tilt, 1e-9, "straightens as it lands");
            Assert.AreEqual(0, WorldFlyRule.Frame(0.1, 0.3, false, FlyKind.Switch).Tilt, "only the printer tilts");
            Assert.IsTrue(WorldFlyRule.Frame(0.45, 0.45, false, FlyKind.Print).Done, "done at its time");
            var still = WorldFlyRule.Frame(0, 0.45, true, FlyKind.Print);
            Assert.IsTrue(still.Done && !still.Trail && still.Ease == 1 && still.Tilt == 0, "Reduce motion: in place at once, no trail");
        }

        [Test]
        public void ATrackingFixMidFlight_MovesTheTarget_NotTheClock()
        {
            var f = WorldFlyRule.Frame(0.2, 0.4, false, FlyKind.Item);
            double from = 0, target = 100, fixedTarget = 120;
            Assert.AreEqual(from + (target - from) * f.Ease + (fixedTarget - target) * f.Ease, from + (fixedTarget - from) * f.Ease, 1e-9);
            Assert.AreEqual(f.Ease, WorldFlyRule.Frame(0.2, 0.4, false, FlyKind.Item).Ease, "the frame depends on time alone: the piece lerps to the live target");
        }

        [Test]
        public void ThePrinter_OutAtTheEdge_StillNeverFlickers_BackReturns_ABudgetReturnIsNotReprinted()
        {
            const double dock = 500;
            Assert.AreEqual(PrintAct.Keep, WorldPrintRule.Act(520, 600, dock, false), "below the edge: in the text");
            Assert.AreEqual(PrintAct.Lay, WorldPrintRule.Act(440, 520, dock, false), "its middle above the edge: out");
            Assert.AreEqual(PrintAct.Keep, WorldPrintRule.Act(440, 520, dock, true), "printed, still: kept");
            Assert.AreEqual(PrintAct.Keep, WorldPrintRule.Act(465, 545, dock, true), "a little back: within the hysteresis");
            Assert.AreEqual(PrintAct.Return, WorldPrintRule.Act(490, 570, dock, true), "scrolled back: returns");
            Assert.AreEqual(PrintAct.Keep, WorldPrintRule.Act(300, 380, dock, true), "printed, the budget sent it back: never printed again while out");
            Assert.AreEqual(PrintAct.Keep, WorldPrintRule.Act(500, 500, dock, false), "a slot with no height");
        }

        [Test]
        public void AtMostTenFloat_TheEleventhSendsTheOldestBack_OneSnap()
        {
            var laid = new List<WorldVerb> { WorldVerb.Float, WorldVerb.Snap };
            laid.AddRange(Enumerable.Repeat(WorldVerb.Float, ArrangeShares.AtMostCap - 1));
            CollectionAssert.AreEqual(new[] { 0 }, WorldBudgetRule.Over(laid, WorldVerb.Float), "the oldest Float goes back");
            CollectionAssert.IsEmpty(WorldBudgetRule.Over(Enumerable.Repeat(WorldVerb.Float, ArrangeShares.AtMostCap - 1).ToList(), WorldVerb.Float), "a tenth fits");
            CollectionAssert.AreEqual(new[] { 1 }, WorldBudgetRule.Over(laid, WorldVerb.Snap), "one Snap");
        }

        [Test]
        public void APieceWithNoDockRect_ReturnsToTheDockRow_ElseToTheNearestEdge()
        {
            var piece = new ScreenRect(40, 500, 100, 80);
            var far = new ScreenRect(0, 10, 390, 60);
            var dock = new ScreenRect(10, 600, 370, 200);
            var to = WorldFlyRule.Away(piece, new List<ScreenRect> { far, dock }, 390, 844);
            Assert.AreEqual(dock.T, to.T, 1e-9, "the nearest dock row");
            Assert.AreEqual(dock.L + dock.W / 2, to.L + to.W / 2, 1e-9, "its middle");
            Assert.LessOrEqual(to.W, piece.W);
            var edge = WorldFlyRule.Away(piece, new List<ScreenRect>(), 390, 844);
            Assert.AreEqual(-piece.W, edge.L, 1e-9, "no dock: off the nearest edge (left)");
            Assert.AreEqual(piece.T, edge.T, 1e-9);
            var right = WorldFlyRule.Away(new ScreenRect(300, 400, 60, 60), null, 390, 844);
            Assert.AreEqual(390, right.L, 1e-9, "the right edge");
            var low = WorldFlyRule.Away(new ScreenRect(160, 800, 60, 30), null, 390, 844);
            Assert.AreEqual(844, low.T, 1e-9, "the bottom edge");
        }

        [Test]
        public void AGuidedPiece_SlidesAlongItsSide_PastTheGuide_ElseStays()
        {
            var band = new ScreenRect(16, 100, 358, 500);
            var guide = new ScreenRect(16, 300, 90, 90);
            var r = SnapAidRule.Rest(EdgeSide.Left, 340, 100, 80, band, new List<ScreenRect> { guide }, 8);
            Assert.IsFalse(WorldArrangeRule.Meets(r, new List<ScreenRect> { guide }, 8), "past the Guide");
            Assert.AreEqual(band.L, r.L, 1e-9, "on its side");
            var free = SnapAidRule.Rest(EdgeSide.Left, 200, 100, 80, band, new List<ScreenRect> { guide }, 8);
            Assert.AreEqual(160, free.T, 1e-9, "nothing in the way: where it was");
            var same = SnapAidRule.Rest(EdgeSide.Left, 340, 100, 80, band);
            Assert.AreEqual(300, same.T, 1e-9, "no clear list: as before");
        }
    }
}
