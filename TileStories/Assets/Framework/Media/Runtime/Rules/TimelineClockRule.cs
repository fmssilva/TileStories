using System;
using System.Collections.Generic;
using TileStories.WallTime;

namespace TileStories.Media
{
    // The Timeline and the wall's clock, both ways, with no loop.
    // Timeline <-> wall clock, no loop (MD-07, 600), pure; lanes = Years stop indexes, -1 = Undated (never the wall's, never writes). LaneAt: the last lane at or before the wall's stop (before the first = the first), so a wall on a stop with no lane is never written back. OnScroll: write SetTime(years, index, Visitor) only when the now lane's stop is not the wall's and no sweep runs (a drag stops the sweep first, as TimeControlView does).
    // OnClock: the lane to scroll to, -1 = none; the view's own write (wroteIt: `By` is Visitor for the time control too) and other axes are never echoed.
    public static class TimelineClockRule
    {
        public static int LaneAt(double wallV, IReadOnlyList<int> laneStopIndexes)
        {
            if (laneStopIndexes == null || laneStopIndexes.Count == 0) return -1;
            int at = (int)Math.Floor(wallV + 1e-6);
            int lane = 0;
            for (int i = 0; i < laneStopIndexes.Count; i++)
                if (laneStopIndexes[i] >= 0 && laneStopIndexes[i] <= at) lane = i;
            return lane;
        }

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
