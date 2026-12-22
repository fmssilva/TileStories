// How a Sub-row's items fit its width, pure (MD-322, 128).
// The whole ones, then the next one half under the right fade. Gap spaces the whole ones so the next shows half; Spread moves a dots row's labels apart, each nearest its dot, a gap between.
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    public static class SubRowFitRule
    {
        public static (int Whole, bool Half) Fits(IReadOnlyList<float> widths, float width, float gap)
        {
            int count = widths?.Count ?? 0;
            float right = 0f;
            int whole = 0;
            for (int i = 0; i < count; i++)
            {
                float end = right + (i > 0 ? gap : 0f) + widths[i];
                if (end > width + 0.5f) break;
                right = end;
                whole++;
            }
            return (whole, whole < count);
        }

        public static float Gap(IReadOnlyList<float> widths, float width, float gap, float least)
        {
            var (whole, half) = Fits(widths, width, gap);
            if (!half) return gap;
            for (int k = whole; k > 0; k--)
            {
                float taken = 0f;
                for (int i = 0; i < k; i++) taken += widths[i];
                float spaced = (width - widths[k] / 2f - taken) / k;
                if (spaced >= least) return spaced;
            }
            return gap;
        }

        public static float[] Spread(IReadOnlyList<float> centres, IReadOnlyList<float> widths, float gap, float left, float right)
        {
            int n = centres?.Count ?? 0;
            var start = new float[n];
            for (int i = 0; i < n; i++) start[i] = centres[i] - widths[i] / 2f;
            for (int pass = 0; pass < 64; pass++)
            {
                bool moved = false;
                for (int i = 0; i + 1 < n; i++)
                {
                    float over = start[i] + widths[i] + gap - start[i + 1];
                    if (over <= 0.01f) continue;
                    start[i] -= over / 2f;
                    start[i + 1] += over / 2f;
                    moved = true;
                }
                for (int i = 0; i < n; i++) start[i] = Mathf.Clamp(start[i], left, Mathf.Max(left, right - widths[i]));
                if (!moved) break;
            }
            for (int i = 1; i < n; i++) start[i] = Mathf.Max(start[i], start[i - 1] + widths[i - 1] + gap);
            if (n > 0) start[n - 1] = Mathf.Min(start[n - 1], right - widths[n - 1]);
            for (int i = n - 2; i >= 0; i--) start[i] = Mathf.Max(left, Mathf.Min(start[i], start[i + 1] - gap - widths[i]));
            var shift = new float[n];
            for (int i = 0; i < n; i++) shift[i] = start[i] + widths[i] / 2f - centres[i];
            return shift;
        }
    }
}
