namespace TileStories.Services
{
    // Where a page opens and what the Screen || Wall switch does (MD-226, 278, 284, 301, 402). The place the visitor last used is session
    // state the page holds (`place.last`, never saved); the rule only decides from it. A block that cannot go on the wall (On the wall off,
    // Visit always) or a wall with no world to stand in opens, and stays, on the screen.
    public static class PagePlaceRule
    {
        public const PagePlace Default = PagePlace.Screen;

        // The place a page opens in: the last one used when it can be reached, else the screen
        public static PagePlace Open(PagePlace last, bool mayGoOnWall, bool worldAvailable) =>
            last == PagePlace.World && mayGoOnWall && worldAvailable ? PagePlace.World : Default;

        // The other place, when it can be reached; else it stays
        public static PagePlace Toggle(PagePlace now, bool mayGoOnWall, bool worldAvailable) =>
            now == PagePlace.World ? PagePlace.Screen : mayGoOnWall && worldAvailable ? PagePlace.World : PagePlace.Screen;
    }
}
