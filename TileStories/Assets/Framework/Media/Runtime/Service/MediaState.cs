// The Media pages' session state (never saved, MD-111): MediaState = list, item, gallery columns (pinned by a pinch, MD-280), filter, the open page, «not there yet»;
// MediaItemState = one item page per stack level (MD-528, 516): selected point (last tapped), open point rows, panel stop and the stop before a tap, See through, Full,
// scroll, time; MediaLineState = a page's line on the app path (MD-550, NB-63); MediaMissing = a link not there yet (MD-488, 523); GalleryFilter = kind, period, order (MD-447).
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
