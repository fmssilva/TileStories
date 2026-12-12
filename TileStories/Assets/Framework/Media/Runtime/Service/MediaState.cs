using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Media
{
    // The visitor's place in the Media pages (layer V, the session; never saved, MD-111): the open list (record keys, CarouselRule.KeyOf),
    // the item shown, the gallery's columns (0 = the kit's; ColumnsPinned once the visitor pinched: the grid then stops following the
    // dock's height, MD-280) and the gallery's filter.
    public sealed class MediaState
    {
        public IReadOnlyList<string> List = new List<string>();
        public string Item = "";
        public int Columns;
        public bool ColumnsPinned;
        public GalleryFilter Filter = new GalleryFilter();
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
