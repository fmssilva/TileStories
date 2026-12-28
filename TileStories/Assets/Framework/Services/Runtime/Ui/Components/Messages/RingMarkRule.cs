// The ring mark's arcs, pure: solid, dashed or dotted.
// The five lines are the wall markers' ring lines (10, 15 and 22 dashes, 37 dots a turn), starting at the top, clockwise.
using System.Collections.Generic;

namespace TileStories.Services
{
    public static class RingMarkRule
    {
        public const string StrokeToken = "--ts-el-ring-mark-stroke", ReachToken = "--ts-el-ring-mark-reach";
        public const string Solid = "solid", DashLong = "dash_long", DashMedium = "dash_medium", DashShort = "dash_short", Dotted = "dotted";
        public static readonly string[] Lines = { Solid, DashLong, DashMedium, DashShort, Dotted };

        public static string Known(string line) => System.Array.IndexOf(Lines, line) >= 0 ? line : Solid;

        public static (int marks, float drawn) Pattern(string line) => Known(line) switch
        {
            DashLong => (10, 0.7f),
            DashMedium => (15, 0.6f),
            DashShort => (22, 0.5f),
            Dotted => (37, 0f),
            _ => (1, 1f),
        };

        public static bool Dots(string line) => Known(line) == Dotted;

        public static float Radius(float side, float stroke, float reach) => System.Math.Max(0f, side * reach / 2f - stroke / 2f);

        public static IEnumerable<(float from, float to)> Arcs(string line)
        {
            var (marks, drawn) = Pattern(line);
            float step = 360f / marks;
            for (int i = 0; i < marks; i++)
            {
                float from = -90f + i * step;
                yield return (from, from + step * drawn);
            }
        }
    }
}
