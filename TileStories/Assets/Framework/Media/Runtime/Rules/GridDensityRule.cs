using System;

namespace TileStories.Media
{
    // The gallery's pinch as columns (MD-133, 323, 338, 451), pure: the columns the grid had when the pinch began and the pinch's scale
    // (PinchRule's span ratio: a spread > 1) give the nearest whole number of columns, 1 to 6; a spread = fewer, larger tiles.
    // From MarkOnly columns up the small tiles keep only the kind's mark.
    public static class GridDensityRule
    {
        public const int Min = 1, Max = 6, MarkOnlyFrom = 4;

        public static int Columns(int startColumns, float scale)
        {
            if (scale <= 0f) return Clamp(startColumns);
            return Clamp((int)Math.Floor(Clamp(startColumns) / scale + 0.5));
        }

        public static bool MarkOnly(int columns) => columns >= MarkOnlyFrom;

        private static int Clamp(int c) => c < Min ? Min : c > Max ? Max : c;
    }
}
