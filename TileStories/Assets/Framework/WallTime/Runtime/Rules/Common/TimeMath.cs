using System;
using System.Collections.Generic;
using System.Globalization;
using TileStories.Services;
using TileStories.Data;

namespace TileStories.WallTime
{
    // The Lab's number habits, kept exactly so every rule returns the Lab's numbers (src/world/time-plan.js and
    // time-play-plan.js round with Math.round(x * 1000) / 1000 and friends, and treat a missing number as 0).
    internal static class TimeMath
    {
        // Round as JavaScript's Math.round does: half toward +infinity (-2.5 -> -2). C#'s Math.Round rounds half to even, and
        // floor(x + 0.5) is wrong for 0.49999999999999994, so compare the fraction instead
        internal static double RoundHalfUp(double x)
        {
            if (double.IsNaN(x) || double.IsInfinity(x)) return x;
            double floor = Math.Floor(x);
            return x - floor >= 0.5 ? floor + 1 : floor;
        }

        // Round to one, two or three decimals the Lab's way (Math.round(x * 10) / 10, ...)
        internal static double Round1(double x) => RoundHalfUp(x * 10) / 10;
        internal static double Round2(double x) => RoundHalfUp(x * 100) / 100;
        internal static double Round3(double x) => RoundHalfUp(x * 1000) / 1000;

        // Hold x in [lo, hi] as Math.max(lo, Math.min(hi, x)) does (lo wins when hi < lo, as in the Lab)
        internal static double Clamp(double x, double lo, double hi) => Math.Max(lo, Math.Min(hi, x));

        // The Lab's "+v || 0": a missing number (NaN) reads as 0
        internal static double OrZero(double v) => double.IsNaN(v) ? 0 : v;

        // A year as the Lab writes it with String(n): "1637", "1727.5"
        internal static string NumberText(double x) => x.ToString("R", CultureInfo.InvariantCulture);

        // JavaScript's null in a comparison or a sum reads as 0 (timeVOf compares years that may be null)
        internal static double NullAsZero(double? x) => x ?? 0;
    }

    // Read the text of a list of language cells (common.schema.json T). ProfileValues (M2) is the Services reader of cells; until
    // it exists the time rules read a cell by its language here
    internal static class CellText
    {
        // The cell's value for one language, "" when it has none
        internal static string Get(List<ScopeCell> cells, string language)
        {
            if (cells == null) return "";
            foreach (var cell in cells)
                if (cell != null && cell.key == language) return cell.value ?? "";
            return "";
        }

        // Every language of the wall has a non-empty value (the Lab's name && name.en && name.pt)
        internal static bool HasEvery(List<ScopeCell> cells, IReadOnlyList<string> languages)
        {
            foreach (var language in languages)
                if (string.IsNullOrEmpty(Get(cells, language))) return false;
            return true;
        }

        // At least one cell (the Lab's truthy T object: !z.at reads "no object at all")
        internal static bool HasAny(List<ScopeCell> cells) => cells != null && cells.Count > 0;

        // A copy of the cells (the Lab's JSON.parse(JSON.stringify(name)) in timeAccept)
        internal static List<ScopeCell> Copy(List<ScopeCell> cells)
        {
            var copy = new List<ScopeCell>();
            if (cells == null) return copy;
            foreach (var cell in cells)
                if (cell != null) copy.Add(new ScopeCell { key = cell.key, value = cell.value });
            return copy;
        }
    }
}
