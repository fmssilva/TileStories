namespace TileStories.Services
{
    // What the dock's head row holds (MD-257, 264, 266, 267, 401): the page's own commands while the page plays, else the filter row when
    // there is something to filter, else nothing (only the handle, the content starts at 16 pt). A state only: the skin draws each state
    // (its heights, its words, the 200 ms cross-fade) and never assumes a commands row under the piece (MD-406).
    public enum DockHead { None, FilterRow, PageControls }

    public static class DockHeadRule
    {
        // The filter row shows with at least this many kinds, or more items than ItemsOver
        public const int KindsFrom = 2;
        public const int ItemsOver = 6;

        // kinds: the kinds present on the page; items: its items; pageControlsPlaying: a page command is running (a wall animation, a reading, a story, a game)
        public static DockHead Of(int kinds, int items, bool pageControlsPlaying)
        {
            if (pageControlsPlaying) return DockHead.PageControls;
            return kinds >= KindsFrom || items > ItemsOver ? DockHead.FilterRow : DockHead.None;
        }
    }
}
