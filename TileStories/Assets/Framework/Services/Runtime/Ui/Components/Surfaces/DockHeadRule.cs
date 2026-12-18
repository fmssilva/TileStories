// What the dock's head row holds (MD-257, 264, 266, 267, 401): the page's own commands while the page plays, else the filter row when
namespace TileStories.Services
{
    public enum DockHead { None, FilterRow, PageControls }

    public static class DockHeadRule
    {
        public const int KindsFrom = 2;
        public const int ItemsOver = 6;

        public static DockHead Of(int kinds, int items, bool pageControlsPlaying)
        {
            if (pageControlsPlaying) return DockHead.PageControls;
            return kinds >= KindsFrom || items > ItemsOver ? DockHead.FilterRow : DockHead.None;
        }
    }
}
