// The Media pages' session state, never saved (MD-111).
// MediaState = list, item, columns, filter, the open page; MediaItemState = one item page per level (point, rows, panel stop, Full, scroll, time);
// MediaLineState = a page's line on the path: its level, its list, its way in and the line under it (MD-550); MediaMissing; GalleryFilter.
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    public sealed class MediaState
    {
        public IReadOnlyList<string> List = new List<string>();
        public string Item = "";
        public int Columns;
        public bool ColumnsPinned;
        public GalleryFilter Filter = new GalleryFilter();
        public MediaItemState Page;
        public MediaMissing Missing;
    }

    public sealed class MediaItemState
    {
        public string Point = "";
        public List<string> Open = new List<string>();
        public SheetStopRule.Stop? PanelStop;
        public SheetStopRule.Stop? StopBeforePoint;
        public SeeThroughRule.State SeeThrough = new SeeThroughRule.State(SeeThroughRule.Mode.Button, 0f, false);
        public float FullShownAt = -1f;
        public float PanelScroll;
        public float At;

        public MediaItemState Copy()
        {
            var copy = (MediaItemState)MemberwiseClone();
            copy.Open = new List<string>(Open);
            return copy;
        }
    }

    public sealed class MediaLineState
    {
        public string Address = "", Kind = "", Subject = "", Item = "", Origin = "";
        public MediaItemState Page;
        public GalleryFilter Filter;
        public IReadOnlyList<string> List;
        public MediaOrigin.Kind Way;
        public MediaLineState Under;
    }

    public sealed class MediaMissing
    {
        public readonly string Target;
        public readonly ShowNearest Nearest;
        public readonly string From;

        public MediaMissing(string target, ShowNearest nearest, string from)
        {
            Target = target ?? "";
            Nearest = nearest ?? new ShowNearest(null, target, "");
            From = from ?? "";
        }
    }

    public sealed class GalleryFilter
    {
        public string Kind = "";
        public TimeTag Period;
        public string Order = GalleryFilterRule.Story;
    }
}
