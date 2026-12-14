using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The Timeline's now line (MD-21, MD-600), pure and generic: it knows lanes as boxes down a scroll, never the wall's time.
    //   - NowLane: the lane under the now line. The line sits at content y = scrollY + nowLineY; the lane is the last whose top is at or
    //     above it, so a gap belongs to the lane above. Above the first lane = 0; below the last = the last; no lanes = -1.
    //   - Collapsed: every lane but the now lane is one line (only the now lane opens its tiles).
    public static class TimelineNowRule
    {
        public static int NowLane(IReadOnlyList<float> tops, IReadOnlyList<float> heights, float scrollY, float nowLineY)
        {
            int n = Math.Min(tops?.Count ?? 0, heights?.Count ?? 0);
            if (n == 0) return -1;
            float y = scrollY + nowLineY;
            int lane = 0;
            for (int i = 0; i < n; i++)
                if (tops[i] <= y) lane = i;
            return lane;
        }

        public static bool Collapsed(int lane, int nowLane) => lane != nowLane;
    }
}
