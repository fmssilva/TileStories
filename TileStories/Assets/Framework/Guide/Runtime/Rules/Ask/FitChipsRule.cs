using System.Collections.Generic;

namespace TileStories.Guide
{
    // Which suggested questions stand on the panel's one line (LY2-36, DC-283): the first (the block in view) always, shortened with an
    // ellipsis when it alone is longer than the line; then, of the others, the shortest first that still fit WHOLE, up to `most`. A
    // question that does not fit is left out, never cut. Returns candidate indexes in the order shown. Pure.
    public static class FitChipsRule
    {
        // `widths`: each candidate's whole width; `gap`: the space after a chip
        public static List<int> Pick(IReadOnlyList<float> widths, float room, float gap, int most)
        {
            var shown = new List<int>();
            if (widths == null || widths.Count == 0 || most <= 0) return shown;
            shown.Add(0);
            float used = System.Math.Min(widths[0], room);
            var others = new List<int>();
            for (int i = 1; i < widths.Count; i++) others.Add(i);
            others.Sort((a, b) => widths[a] != widths[b] ? widths[a].CompareTo(widths[b]) : a.CompareTo(b));
            foreach (int i in others)
            {
                if (shown.Count >= most) break;
                if (used + gap + widths[i] <= room + 0.5f) { shown.Add(i); used += gap + widths[i]; }
            }
            return shown;
        }
    }
}
