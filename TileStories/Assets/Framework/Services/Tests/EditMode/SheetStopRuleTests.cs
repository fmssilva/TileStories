using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The App tab's sheet stops (SheetStopRule, shared by the card and the dock): where the three stops stand, where a released drag goes
    // on the stops (Snap) and on the dock's free height (SnapFree, MD-191, MD-400)
    [Category("Services")]
    public class SheetStopRuleTests
    {
        [Test]
        public void Stops_HalfIsTheRatioOfTheAvailableHeight_AndOrdered()
        {
            var s = SheetStopRule.Compute(availableHeight: 800f, peekHeight: 120f, halfRatio: 0.40f, fullTopGap: 48f);
            Assert.AreEqual(120f, s.Peek);
            Assert.AreEqual(320f, s.Half, 1e-3, "40% of 800");
            Assert.AreEqual(752f, s.Full);
            Assert.AreEqual(400f, SheetStopRule.Compute(800f, 400f, 0.25f, 48f).Half, "half never under a tall peek");
            var tiny = SheetStopRule.Compute(100f, 300f, 0.40f, 48f);
            Assert.IsTrue(tiny.Peek <= tiny.Half && tiny.Half <= tiny.Full && tiny.Full <= 100f, "a short screen keeps peek <= half <= full <= available");
            Assert.AreEqual(800f, SheetStopRule.Compute(800f, 120f, 7f, 0f).Half, "the rule itself only keeps the ratio within 0..1: the caller clamps its own range");
        }

        [Test]
        public void RevealsBlocks_OnlyHalfAndFull_NotPeekOrDismissed()
        {
            Assert.IsTrue(SheetStopRule.RevealsBlocks(SheetStopRule.Stop.Half));
            Assert.IsTrue(SheetStopRule.RevealsBlocks(SheetStopRule.Stop.Full));
            Assert.IsFalse(SheetStopRule.RevealsBlocks(SheetStopRule.Stop.Peek));
            Assert.IsFalse(SheetStopRule.RevealsBlocks(SheetStopRule.Stop.Dismissed));
            Assert.IsTrue(SheetStopRule.CoversScreenTop(SheetStopRule.Stop.Full));
            Assert.IsFalse(SheetStopRule.CoversScreenTop(SheetStopRule.Stop.Half));
        }

        [Test]
        public void ASlowRelease_SnapsToTheNearestStop_OrClosesWellBelowPeek()
        {
            var s = SheetStopRule.Compute(800f, 120f, 0.40f, 48f);   // 120 / 320 / 752
            Assert.AreEqual(SheetStopRule.Stop.Peek, SheetStopRule.Snap(s, 200f, 0f, 800f));
            Assert.AreEqual(SheetStopRule.Stop.Half, SheetStopRule.Snap(s, 240f, 0f, 800f));
            Assert.AreEqual(SheetStopRule.Stop.Full, SheetStopRule.Snap(s, 600f, 0f, 800f));
            Assert.AreEqual(SheetStopRule.Stop.Peek, SheetStopRule.Snap(s, 80f, 0f, 800f), "a little below peek springs back");
            Assert.AreEqual(SheetStopRule.Stop.Dismissed, SheetStopRule.Snap(s, 60f, 0f, 800f), "pulled well below peek: closed");
        }

        [Test]
        public void AFlick_GoesOneStopFurtherInItsDirection()
        {
            var s = SheetStopRule.Compute(800f, 120f, 0.40f, 48f);
            float flick = SheetStopRule.FlickHeightsPerSecond * 800f + 1f;
            Assert.AreEqual(SheetStopRule.Stop.Half, SheetStopRule.Snap(s, 140f, flick, 800f), "a quick swipe up from peek -> half, though nearer peek");
            Assert.AreEqual(SheetStopRule.Stop.Full, SheetStopRule.Snap(s, 340f, flick, 800f));
            Assert.AreEqual(SheetStopRule.Stop.Half, SheetStopRule.Snap(s, 700f, -flick, 800f));
            Assert.AreEqual(SheetStopRule.Stop.Dismissed, SheetStopRule.Snap(s, 110f, -flick, 800f), "a quick swipe down from peek closes");
            Assert.AreEqual(SheetStopRule.Stop.Peek, SheetStopRule.Snap(s, 140f, flick * 0.5f, 800f), "under the flick speed it is a normal release");
        }

        // The brief's numbers: available 800, the dock's floor 3 cm = 189 pt, Half 400, Full 760
        private static readonly SheetStopRule.Stops Dock = new SheetStopRule.Stops(189f, 400f, 760f);

        [Test]
        public void SnapFree_ASlowRelease_StaysWhereItIsBetweenTheFloorAndHalf()
        {
            Assert.AreEqual((SheetStopRule.Stop.Peek, 300f), SheetStopRule.SnapFree(Dock, 300f, 0f, 800f, 189f));
            Assert.AreEqual((SheetStopRule.Stop.Peek, 189f), SheetStopRule.SnapFree(Dock, 189f, 0f, 800f, 189f), "at the floor");
            Assert.AreEqual((SheetStopRule.Stop.Half, 400f), SheetStopRule.SnapFree(Dock, 400f, 0f, 800f, 189f), "exactly Half is Half");
        }

        [Test]
        public void SnapFree_BelowTheFloor_SpringsBackToIt_AndWellBelowCloses()
        {
            Assert.AreEqual((SheetStopRule.Stop.Peek, 189f), SheetStopRule.SnapFree(Dock, 150f, 0f, 800f, 189f));
            Assert.AreEqual((SheetStopRule.Stop.Dismissed, 0f), SheetStopRule.SnapFree(Dock, 100f, 0f, 800f, 189f), "under 0.6 of the floor (113): closed");
            Assert.AreEqual((SheetStopRule.Stop.Peek, 189f), SheetStopRule.SnapFree(Dock, 114f, 0f, 800f, 189f), "just over 0.6 of the floor: back to it");
        }

        [Test]
        public void SnapFree_AboveHalf_GoesToTheNearerOfHalfAndFull()
        {
            Assert.AreEqual((SheetStopRule.Stop.Half, 400f), SheetStopRule.SnapFree(Dock, 500f, 0f, 800f, 189f));
            Assert.AreEqual((SheetStopRule.Stop.Full, 760f), SheetStopRule.SnapFree(Dock, 650f, 0f, 800f, 189f));
        }

        [Test]
        public void SnapFree_AFlick_IsTheSnapOfToday_AsItsStopsHeight()
        {
            float flick = SheetStopRule.FlickHeightsPerSecond * 800f + 1f;
            Assert.AreEqual((SheetStopRule.Stop.Half, 400f), SheetStopRule.SnapFree(Dock, 300f, flick, 800f, 189f), "a flick up from 300");
            Assert.AreEqual((SheetStopRule.Stop.Dismissed, 0f), SheetStopRule.SnapFree(Dock, 150f, -flick, 800f, 189f), "a flick down below the floor closes");
        }

        [Test]
        public void SnapFree_AFloorAboveHalf_OnAShortScreen_IsHalf()
        {
            var short_ = new SheetStopRule.Stops(100f, 150f, 300f);
            Assert.AreEqual((SheetStopRule.Stop.Half, 150f), SheetStopRule.SnapFree(short_, 150f, 0f, 400f, 189f), "the floor never passes Half");
            Assert.AreEqual((SheetStopRule.Stop.Peek, 150f), SheetStopRule.SnapFree(short_, 140f, 0f, 400f, 189f));
        }
    }
}
