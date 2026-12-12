using TileStories.Data;

namespace TileStories.Media
{
    // How many columns the Media grid has and whether it is a grid at all (MD-248, 268, 280, 338, 451), pure.
    //   - On the screen: a Grid; the visitor's pinched columns, else the kit's.
    //   - In the dock: landscape, or a height under the second break = the Strip (a row that scrolls sideways, columns 0); else the
    //     pinched columns if the visitor pinched (the height no longer decides); else 3 from the first break up, 4 below it.
    //   - Breaks = {first, second} in pt. A pair that is not two values with first > second reads as the framework's (400, 280).
    public enum GridLayout { Grid, Strip }

    public static class GridScaleRule
    {
        public const int DockTall = 3, DockLow = 4;

        public static (GridLayout Layout, int Columns) Of(bool inDock, float dockPt, bool landscape, int kitColumns, int pinned, float[] breaks)
        {
            if (!inDock) return (GridLayout.Grid, pinned > 0 ? pinned : kitColumns);
            var b = Breaks(breaks);
            if (landscape || dockPt < b[1]) return (GridLayout.Strip, 0);
            return (GridLayout.Grid, pinned > 0 ? pinned : dockPt >= b[0] ? DockTall : DockLow);
        }

        // The pair as it is read: the framework's when not two values with first > second
        public static float[] Breaks(float[] breaks) =>
            breaks != null && breaks.Length == 2 && breaks[0] > breaks[1] ? new[] { breaks[0], breaks[1] } : MediaKitDefaults.WorldBreaks;
    }
}
