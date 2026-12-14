using System;
using System.Collections.Generic;
using TileStories.WallTime;

namespace TileStories.Media
{
    // The two directions between the Timeline and the wall's clock, with no loop (MD-07, 600), pure. Lanes are named by their Years stop
    // index, in the axis's order.
    //   - LaneAt / LaneStopAt: the lane the wall's time belongs to: the last lane whose stop is at or before the wall's stop (floor of its
    //     value, as TimeRule.StopAt); before the first lane = the first. The view reads the wall through this, so a wall that rests on a
    //     stop with no lane never makes the view write the clock back.
    //   - OnScroll: true = write TimeState.SetTime(years, index, TimeMover.Visitor). Only when the now lane's stop is not the wall's
    //     lane stop, and never while a sweep runs. A visitor drag stops the sweep first (TimeSweepRunner.Stop, as TimeControlView.SetShare
    //     does through StopGlide), then asks with sweeping = false.
    //   - OnClock: the lane to scroll to, -1 = none. A move the view wrote itself (wroteIt; `By` cannot say it: the time control is a
    //     Visitor too) is never echoed; a move on another axis (the Day axis, the zoom) is not the Timeline's.
    public static class TimelineClockRule
    {
        public static int LaneAt(double wallV, IReadOnlyList<int> laneStopIndexes)
        {
            if (laneStopIndexes == null || laneStopIndexes.Count == 0) return -1;
            int at = (int)Math.Floor(wallV + 1e-6);
            int lane = 0;
            for (int i = 0; i < laneStopIndexes.Count; i++)
                if (laneStopIndexes[i] <= at) lane = i;
            return lane;
        }

        // The stop index of the wall's lane, -1 with no lanes
        public static int LaneStopAt(double wallV, IReadOnlyList<int> laneStopIndexes)
        {
            int lane = LaneAt(wallV, laneStopIndexes);
            return lane < 0 ? -1 : laneStopIndexes[lane];
        }

        public static bool OnScroll(int nowLaneStopIndex, double wallIndex, bool sweeping) =>
            !sweeping && nowLaneStopIndex >= 0 && nowLaneStopIndex != (int)Math.Round(wallIndex);

        public static int OnClock(TimeMoved moved, IReadOnlyList<int> laneStopIndexes, bool wroteIt, string yearsId)
        {
            if (wroteIt || moved.Axis != yearsId) return -1;
            return LaneAt(moved.V, laneStopIndexes);
        }
    }
}
