using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // The visitor's place in the Media pages (layer V, the session; never saved, MD-111): the open list (record keys, CarouselRule.KeyOf),
    // the item shown, the gallery's columns (0 = the kit's; ColumnsPinned once the visitor pinched: the grid then stops following the
    // dock's height, MD-280), the gallery's filter, the open page's own state (Page, MD-528; null: nothing open) and «not there yet»
    // (Missing, MD-523; null: none).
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

    // An item page's own state, per level of the stack (MD-528; session only): the selected point (d:<id> · p:<id>, "" none), the
    // panel's stop (null: the page's own start) and the stop before the first point tap (PointTapRule), See through, when Full last
    // showed its commands (-1: not in Full; FullViewRule), the panel's scroll and the media's time in seconds (U-MD6a-Q3). Back
    // brings the level below back as it was (MD-516; the app-wide path history keeps its own, AppShell).
    public sealed class MediaItemState
    {
        public string Point = "";
        public SheetStopRule.Stop? PanelStop;
        public SheetStopRule.Stop? StopBeforePoint;
        public SeeThroughRule.State SeeThrough = new SeeThroughRule.State(SeeThroughRule.Mode.Button, 0f, false);
        public float FullShownAt = -1f;
        public float PanelScroll;
        public float At;

        // A copy kept on the app's path (the line's state, MD-550): the page comes back as it was, never sharing the live one
        public MediaItemState Copy() => (MediaItemState)MemberwiseClone();
    }

    // A Media page's line on the app's path (MD-550, NB-63; memory only): its address (MediaAddressRule), its level's kind, subject and item,
    // where the stack opened from, the page's own state (a copy) and the gallery's filter. MediaService.Return shows that page again
    public sealed class MediaLineState
    {
        public string Address = "", Kind = "", Subject = "", Item = "", Origin = "";
        public MediaItemState Page;
        public GalleryFilter Filter;
    }

    // A link whose target is not there yet (MD-488, 523): the item level opens in this state. Target = the link's path; Nearest = what
    // exists of it (ShowTargetRegistry.Nearest: Deepest = the nearest parent, the «See the palace's 11» CTA); From = where the link
    // came from («The link came from …»)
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

    // The gallery's filter (MD-447, session only, never saved): the kind ("" = All), the period (a TimeTag: a stop {axis, stops:[id]} or
    // a moment {zoom, stops:[id]}; null = all time; eras come with the Time/Words port, MD-349) and the order (GalleryFilterRule.Story ·
    // Oldest · Newest)
    public sealed class GalleryFilter
    {
        public string Kind = "";
        public TimeTag Period;
        public string Order = GalleryFilterRule.Story;
    }
}
