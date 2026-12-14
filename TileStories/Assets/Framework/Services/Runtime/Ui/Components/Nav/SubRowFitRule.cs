using System.Collections.Generic;

namespace TileStories.Services
{
    // How many items of a Sub-row fit its width (MD-322), pure: the items that fit whole, then the next one half under the right fade
    // (it says the row scrolls). Widths are each item's own, in pt, gap between them; never a fixed count. A row whose items all fit
    // has no half (tablet: all).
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
    }
}
