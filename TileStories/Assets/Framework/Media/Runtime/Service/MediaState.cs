using System.Collections.Generic;

namespace TileStories.Media
{
    // The visitor's place in the Media pages (layer V, the session; never saved, MD-111): the open list (record keys, CarouselRule.KeyOf),
    // the item shown, the gallery's columns (0 = the kit's). The gallery's filter joins it with the gallery (U-MD4).
    public sealed class MediaState
    {
        public IReadOnlyList<string> List = new List<string>();
        public string Item = "";
        public int Columns;
    }
}
