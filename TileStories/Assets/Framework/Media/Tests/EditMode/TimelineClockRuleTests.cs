using NUnit.Framework;
using TileStories.Media;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // TimelineClockRule: scroll writes the clock, a clock move scrolls the view.
    // TimelineClockRule (MD-07, MD-600): scroll writes the wall's clock only when the lane changed; a move by anyone else scrolls the Timeline to its lane; the view's own write is never echoed back.
    // Lab wall's Years stops by index: 0 y1147 · 1 y1500 · 2 y1580 · 3 c1700 · 4 quake (1755) · 5 rebuild (1758) · 6 today
    [Category("Media")]
    public class TimelineClockRuleTests
    {
        private static readonly int[] Lanes = { 1, 2, 3, 4, 5, 6 };
        private const string Years = "years";

        private static TimeMoved Move(string axis, double v, TimeMover by) => new TimeMoved(axis, v, null, by, null, null);

        [Test]
        public void OnScroll_WritesOnceWhenTheLaneChanged_ThenNotWhileItStays()
        {
            double wall = 3;
            Assert.IsFalse(TimelineClockRule.OnScroll(3, wall, false), "the lane under the line is the wall's: no write");
            Assert.IsTrue(TimelineClockRule.OnScroll(4, wall, false), "scrolled to 1755: write");
            wall = 4;
            Assert.IsFalse(TimelineClockRule.OnScroll(4, wall, false), "still there: no second write");
        }

        [Test]
        public void OnScroll_NeverWritesWhileASweepRuns_OrWithNoLane()
        {
            Assert.IsFalse(TimelineClockRule.OnScroll(4, 3, true), "a sweep in progress: the view only follows");
            Assert.IsFalse(TimelineClockRule.OnScroll(-1, 3, false), "no now lane");
        }

        [Test]
        public void TheUndatedLane_IsNeverTheWalls_AndNeverWritesTheClock()
        {
            int[] withUndated = { 1, 2, 3, 4, 5, 6, -1 };
            Assert.AreEqual(5, TimelineClockRule.LaneAt(6, withUndated), "Today stays the wall's lane, not the undated one after it");
            Assert.AreEqual(0, TimelineClockRule.LaneAt(0, withUndated), "before the first lane = the first");
            Assert.IsFalse(TimelineClockRule.OnScroll(withUndated[6], 3, false), "scrolled to Undated: no write");
        }

        [Test]
        public void OnClock_AMoveByTheTimeControlOrAnyoneElse_GivesTheLane()
        {
            Assert.AreEqual(4, TimelineClockRule.OnClock(Move(Years, 5, TimeMover.Visitor), Lanes, false, Years), "time control to 1758: lane index 4 (stop 5)");
            foreach (var by in new[] { TimeMover.Home, TimeMover.Journey, TimeMover.Step, TimeMover.Card, TimeMover.Ask, TimeMover.Moment, TimeMover.Story })
                Assert.AreEqual(3, TimelineClockRule.OnClock(Move(Years, 4, by), Lanes, false, Years), by + " moves the lane to 1755");
        }

        [Test]
        public void OnClock_TheViewsOwnWrite_IsNeverEchoedBack()
        {
            Assert.AreEqual(-1, TimelineClockRule.OnClock(Move(Years, 4, TimeMover.Visitor), Lanes, true, Years));
        }

        [Test]
        public void OnClock_AnotherAxisOrTheZoom_IsNotTheTimelines()
        {
            Assert.AreEqual(-1, TimelineClockRule.OnClock(Move("day", 2, TimeMover.Visitor), Lanes, false, Years));
            Assert.AreEqual(-1, TimelineClockRule.OnClock(Move(TimeState.ZoomAxis, 1, TimeMover.Visitor), Lanes, false, Years));
        }

        [Test]
        public void OnClock_NoLanes_IsMinusOne()
        {
            Assert.AreEqual(-1, TimelineClockRule.OnClock(Move(Years, 4, TimeMover.Home), new int[0], false, Years));
            Assert.AreEqual(-1, TimelineClockRule.OnClock(Move(Years, 4, TimeMover.Home), null, false, Years));
        }

        [Test]
        public void LaneAt_IsTheLastLaneAtOrBeforeTheWallsStop_ElseTheFirst()
        {
            Assert.AreEqual(3, TimelineClockRule.LaneAt(4, Lanes), "stop 4 has lane 3");
            Assert.AreEqual(3, TimelineClockRule.LaneAt(4.6, Lanes), "mid-sweep: the stop is the floor");
            Assert.AreEqual(0, TimelineClockRule.LaneAt(0, Lanes), "before the first lane: the first");
            Assert.AreEqual(2, TimelineClockRule.LaneAt(3, new[] { 1, 2, 3, 5 }), "exact");
            Assert.AreEqual(2, TimelineClockRule.LaneAt(4, new[] { 1, 2, 3, 5 }), "stop 4 has no lane: the lane above (stop 3)");
            Assert.AreEqual(-1, TimelineClockRule.LaneAt(4, null));
            Assert.AreEqual(4, TimelineClockRule.LaneStopAt(4, Lanes));
            Assert.AreEqual(3, TimelineClockRule.LaneStopAt(4, new[] { 1, 2, 3, 5 }));
            Assert.AreEqual(-1, TimelineClockRule.LaneStopAt(4, new int[0]));
        }

        [Test]
        public void AWallOnAStopWithNoLane_NeverMakesTheViewWriteTheClockBack()
        {
            var lanes = new[] { 1, 2, 3, 5 };
            var wall = 4.0;
            int toLane = TimelineClockRule.OnClock(Move(Years, wall, TimeMover.Ask), lanes, false, Years);
            Assert.AreEqual(2, toLane);
            Assert.IsFalse(TimelineClockRule.OnScroll(lanes[toLane], TimelineClockRule.LaneStopAt(wall, lanes), false));
        }
    }
}
