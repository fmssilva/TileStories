using System;
using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.WallTime
{
    // The clock crossed a stop (_6.0 section 2, a typed event upward: Guide's line, once): the axis, the stop reached, which way, who moved
    // the clock, and whether this is the first time this visit the clock reached that stop (the "once" a listener keeps)
    public readonly struct StopCrossing
    {
        public readonly string Axis;
        public readonly string Stop;

        // +1 forward (later on the axis, on round the day), -1 back
        public readonly int Direction;
        public readonly TimeMover By;
        public readonly bool First;

        public StopCrossing(string axis, string stop, int direction, TimeMover by, bool first)
        {
            Axis = axis;
            Stop = stop;
            Direction = direction;
            By = by;
            First = first;
        }
    }

    // Which stops a move of the clock reaches, in the order it meets them. A stop is crossed when the clock reaches or passes its own
    // position (its index): moving on from 2.3 to 4.1 crosses stops 3 and 4; back from 4.1 to 2.3 crosses 4 then 3; a move that starts
    // on a stop never crosses it again, so a hand resting at a stop's edge never repeats it. On a cyclic axis (the day) the clock takes the
    // shorter way round, half the circle or less forward. Pure.
    public static class StopCrossRule
    {
        // The JavaScript-style tolerance of a stored position (three decimals)
        private const double Eps = 0.0005;

        public static List<(int Index, int Direction)> Crossed(TimeAxisDefinition axis, double was, double now)
        {
            var output = new List<(int, int)>();
            int count = axis == null ? 0 : TimeRule.StopsOf(axis).Count;
            if (count < 2 || Math.Abs(now - was) < Eps) return output;
            if (!axis.cyclic)
            {
                if (now > was)
                    for (int i = (int)Math.Floor(was + Eps) + 1; i <= Math.Floor(now + Eps) && i < count; i++) output.Add((i, 1));
                else
                    for (int i = (int)Math.Ceiling(was - Eps) - 1; i >= Math.Ceiling(now - Eps) && i >= 0; i--) output.Add((i, -1));
                return output;
            }
            int m = count;
            double forward = ((now - was) % m + m) % m;
            if (forward < Eps || m - forward < Eps) return output;
            if (forward <= m / 2.0)
            {
                double end = was + forward;
                for (int i = (int)Math.Floor(was + Eps) + 1; i <= Math.Floor(end + Eps); i++) output.Add((((i % m) + m) % m, 1));
            }
            else
            {
                double end = was - (m - forward);
                for (int i = (int)Math.Ceiling(was - Eps) - 1; i >= Math.Ceiling(end - Eps); i--) output.Add((((i % m) + m) % m, -1));
            }
            return output;
        }
    }
}
