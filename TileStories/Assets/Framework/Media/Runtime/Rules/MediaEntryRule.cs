namespace TileStories.Media
{
    // Where each way into Media lands and with which list (MD-326 as MD-601 reads it), pure.
    // The back and close columns of MD-326 are the app path's (RouterRule.Back, ClosePath): this rule names no back or close target.
    //   card bar, See all, On tap Media -> the gallery, All
    //   a Best of or wow tile (card block), the guide's show, a link -> the item, All (a filtered gallery shows All first)
    //   a wall pin or gold dot -> the item, the media of that spot
    //   a tour stop -> the tab of the place the visit is at
    //   a gallery tile -> the item, the gallery's filtered list
    //   none (an open that names no way) -> the item when one is named, else the gallery; All
    public static class MediaEntryRule
    {
        public enum Lands { Gallery, Item, Tab }

        public enum List { All, Filtered, Spot }

        public readonly struct Entry
        {
            public readonly Lands Lands;
            public readonly List List;

            public Entry(Lands lands, List list)
            {
                Lands = lands;
                List = list;
            }
        }

        public static Entry Of(MediaOrigin.Kind way, string item)
        {
            switch (way)
            {
                case MediaOrigin.Kind.CardBar:
                case MediaOrigin.Kind.SeeAll:
                case MediaOrigin.Kind.OnTap:
                    return new Entry(Lands.Gallery, List.All);
                case MediaOrigin.Kind.CardBlock:
                case MediaOrigin.Kind.GuideShow:
                case MediaOrigin.Kind.Link:
                    return new Entry(Lands.Item, List.All);
                case MediaOrigin.Kind.WallPin:
                    return new Entry(Lands.Item, List.Spot);
                case MediaOrigin.Kind.TourStop:
                    return new Entry(Lands.Tab, List.All);
                case MediaOrigin.Kind.GalleryTile:
                    return new Entry(Lands.Item, List.Filtered);
                default:
                    return new Entry(string.IsNullOrEmpty(item) ? Lands.Gallery : Lands.Item, List.All);
            }
        }
    }
}
