using System;
using System.Collections.Generic;

namespace TileStories.DevTools
{
    // The dev panel's spike statistics: percentiles and maxima of sampled values, pure.
    // Shared by the frame-time run (p50 / p95 / max), the contrast capture (the 5th percentile of the pixels behind a label) and the
    // tracking spike's jitter. Nearest-rank percentiles: a value that was really measured, never an interpolation.
    public static class SpikeStatsRule
    {
        // The p-th percentile (0-100, nearest rank) of values; NaN when there are none
        public static double Percentile(IReadOnlyList<double> values, double p)
        {
            if (values == null || values.Count == 0) return double.NaN;
            var sorted = new List<double>(values);
            sorted.Sort();
            int rank = (int)Math.Ceiling(Math.Max(0.0, Math.Min(100.0, p)) / 100.0 * sorted.Count);
            return sorted[Math.Max(0, rank - 1)];
        }

        // The largest value; NaN when there are none
        public static double Max(IReadOnlyList<double> values)
        {
            if (values == null || values.Count == 0) return double.NaN;
            double max = double.MinValue;
            for (int i = 0; i < values.Count; i++) max = Math.Max(max, values[i]);
            return max;
        }

        // A number for a log line: one decimal, "na" when it was not measured (NaN)
        public static string Num(double v, string format = "0.0") =>
            double.IsNaN(v) ? "na" : v.ToString(format, System.Globalization.CultureInfo.InvariantCulture);
    }
}
