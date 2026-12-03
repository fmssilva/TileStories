namespace TileStories.Editor
{
    // Which Unity domain owns each Lab part id's words (the words importer's input; WordOwnerMap). Built on 2026-12-02 from the Lab's part
    // id families, EditorIndex.json's node owners where a part has one owner, and where each key is used in the Lab's src/ (the first
    // split's report lists what it gives). DECIDED WHILE PORTING (README part 3, question 13): the builder confirms or moves a line; a
    // new Lab part id with no line here is reported as unowned, never written.
    public static class WordOwners
    {
        public static TileStories.Services.WordOwnerMap Lab() => new TileStories.Services.WordOwnerMap()
            // the card: its blocks, elements, sheet, pages and players (Card, L8)
            .Prefix("bd:", "Card").Prefix("el:", "Card").Prefix("s1", "Card").Prefix("s2", "Card").Prefix("s3", "Card").Prefix("s5", "Card")
            // the media frames and the Reconstruction label: Services' media records and label rule
            .Exact("s5viewer", "Services").Exact("eg:Media", "Services").Exact("ap:c:recon", "Services")
            // the guide, the mascot, the tour, Ask and guidance (Guide, L9)
            .Prefix("s7", "Guide").Prefix("gd:", "Guide").Prefix("gt:", "Guide").Exact("m3", "Guide").Exact("exp:offers", "Guide")
            // the app's screens: Start, onboarding, the main screen, You, Settings, Explore (AppShell, L15)
            .Prefix("ap:", "AppShell").Prefix("s8", "AppShell").Prefix("s9", "AppShell")
            // Services' own policies: the network, the packs' offer
            .Prefix("pol:", "Services").Prefix("ml:", "Services")
            // the developer's Preview strip and the Lab's demo card: the dev panel (DevTools; never a visitor's word)
            .Prefix("s0", "DevTools")
            // the wall, On tap, its links and standing spots (Wall, L4); time (WallTime, L5); the city and its map layers (Geo, L6)
            .Prefix("wall:", "Wall").Prefix("tap:", "Wall").Exact("pl:links", "Wall")
            .Exact("wall:time", "WallTime").Exact("exp:time", "WallTime").Exact("mk:time", "WallTime")
            .Exact("wall:geo", "Geo")
            // the one finder (Find, L7)
            .Prefix("g:10", "Find")
            // stories, moments and the wall's scenes (Stories, L10)
            .Prefix("wsc:", "Stories").Exact("gt:stories", "Stories").Exact("exp:moments", "Stories").Exact("exp:moment", "Stories")
            // routes, My list, the welcome and the suggestions (Routes, L11)
            .Exact("exp:route", "Routes").Exact("exp:mine", "Routes").Exact("exp:suggest", "Routes").Exact("ap:welcome", "Routes")
            // the games, the family roles, the month's challenge, the map's questions (Games, L12)
            .Exact("exp:rally", "Games").Exact("exp:hunt", "Games").Exact("exp:sort", "Games").Exact("exp:puzzle", "Games")
            .Exact("exp:family", "Games").Exact("exp:quest", "Games").Exact("exp:challenge", "Games").Exact("pl:questions", "Games")
            // What next?, keepsakes, the album (Album, L13)
            .Exact("s7end", "Album").Exact("ap:capture", "Album").Exact("ap:album", "Album")
            // the consent, the opinion, corrections (Feedback, L14); several phones (SharedPlay, L14)
            .Exact("ap:feedback", "Feedback").Exact("exp:sharedplay", "SharedPlay");
    }
}
