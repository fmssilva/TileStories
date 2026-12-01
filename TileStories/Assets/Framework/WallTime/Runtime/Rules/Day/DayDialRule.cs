using System;
using TileStories.Data;

namespace TileStories.WallTime
{
    // The day's dial (A3, Brehmer's radial; the view is Unity's TimeDayDial): the Day axis's position as the knob's angle and back.
    // dawn 270 degrees (left), morning 0 (top, home), dusk 90 (right), night 180 (below). Lab origin: src/world/time-day.js
    // tdAngle and the pure part of tdVOfPoint (the point's angle; the DOM measuring stays in the view).
    public static class DayDialRule
    {
        // A position of the Day axis as the dial's angle, degrees clockwise from the top (Lab tdAngle)
        public static double AngleOf(double v) => 270 + 90 * v;

        // A point's angle around the dial's middle, degrees clockwise from the top: dx right, dy down (screen axes)
        // (Lab tdVOfPoint's deg)
        public static double AngleOfPoint(double dx, double dy) => (Math.Atan2(dx, -dy) * 180 / Math.PI + 360) % 360;

        // An angle as the axis's position: a cyclic day keeps the night-to-dawn quarter (a drag past night carries on to dawn); a
        // non-cyclic one sends that quarter to the nearer end (Lab tdVOfPoint's return)
        public static double PositionOfAngle(double degrees, TimeAxisDefinition dayAxis)
        {
            double v = ((degrees - 270 + 360) % 360) / 90;
            int n = TimeRule.StopsOf(dayAxis).Count - 1;
            if (dayAxis.cyclic) return v;
            return v > n ? (v > (n + 4) / 2.0 ? 0 : n) : v;
        }
    }
}
