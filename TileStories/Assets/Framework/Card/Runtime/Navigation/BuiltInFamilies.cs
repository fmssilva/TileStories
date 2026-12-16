using TileStories.Services;

namespace TileStories.Card
{
    // The framework's own families (_3.2 section 2.2), registered once into a BlockRegistry BEFORE its kinds --
    // Register refuses a kind whose family is not registered yet. The constants are the ONE home for each name:
    // every BlockKindDefinition.Family and every rule that tests a family reads them, never a string literal.
    //
    // Order = the canvas order, in gaps of 10 so an app can slot its own family between two built-in ones.
    // The labels themselves are data, not code: LabelKey names a word of Card.words.json (en + pt),
    // so a visitor reads them in their language and a wall can reword them in its words file. IconKey names a CardIconKeys
    // drawing and ColorToken a theme colour (_3.2 step 6, _3.3 R12.1): the values stay in the theme asset.
    //
    // The `navigation` family (order 85, _3.2 step 11a) arrived with its first kind, nav_icon_grid: its blocks move the visitor inside
    // the card, so it is never a navigation target itself (In Nav off) -- no tab, bar or menu ever lists a nav block.
    public static class BuiltInFamilies
    {
        public const string About = "about";
        public const string Media = "media";
        public const string Animate = "animate";
        public const string Guides = "guides";
        public const string Stories = "stories";
        public const string Ar = "ar";
        public const string Play = "play";
        public const string Visit = "visit";
        public const string Community = "community";
        public const string Navigation = "navigation";
        public const string Meta = "meta";

        // Register every built-in family into `registry`, before its kinds
        public static void Register(BlockRegistry registry)
        {
            // - the order a card reads in and its Navigation Bar shows (DC-04, DC-16): About, Stories, Media, Games, Visit -- AR and the
            //   audio guide right after Media and Community right after Play, the families the bar's default groups take in
            //   (NavBarRule.DefaultJoins), so a group's blocks stay one run of the scroll, one section; Animate is no bar group until its
            //   page (MD-623, U-MD9b part 2)
            registry.RegisterFamily(Family(About, 10, CardStrings.Keys.FamilyAbout, CardIconKeys.Info));
            registry.RegisterFamily(Family(Stories, 20, CardStrings.Keys.FamilyStories, CardIconKeys.Book));
            registry.RegisterFamily(Family(Media, 30, CardStrings.Keys.FamilyMedia, CardIconKeys.Picture));
            var animate = Family(Animate, 32, CardStrings.Keys.FamilyAnimate, CardIconKeys.Animate);
            animate.InNav = false;
            registry.RegisterFamily(animate);
            // - the AR family's icon is the target the show-on-wall button already wears: "see it there"
            registry.RegisterFamily(Family(Ar, 35, CardStrings.Keys.FamilyAr, CardIconKeys.ShowOnWall));
            // - the audio guide's family: no section of its own (DC-15), it joins Media. The KEY stays `guides` (data identity).
            registry.RegisterFamily(Family(Guides, 40, CardStrings.Keys.FamilyGuides, CardIconKeys.Listen));
                        // - read "Games" (DC-16), the star the Lab's bar wears; the KEY stays `play`
            registry.RegisterFamily(Family(Play, 60, CardStrings.Keys.FamilyPlay, CardIconKeys.Star));
            registry.RegisterFamily(Family(Community, 65, CardStrings.Keys.FamilyCommunity, CardIconKeys.People));
            registry.RegisterFamily(Family(Visit, 70, CardStrings.Keys.FamilyVisit, CardIconKeys.Location));
            // - the nav blocks (an icon grid, a contents list): in the card's flow, never a target of its navigation
            var navigation = Family(Navigation, 85, CardStrings.Keys.FamilyNavigation, CardIconKeys.Grid);
            navigation.InNav = false;
            // - and no section of the card: an icon grid or the rails sit on the plain ground, not on a sheet of their own (R10.7)
            navigation.OpensSection = false;
            registry.RegisterFamily(navigation);
            // - the credits close the card and are no navigation target: the two flags that make Sources last
            var meta = Family(Meta, 90, CardStrings.Keys.FamilyMeta, CardIconKeys.Sources);
            meta.InNav = false;
            meta.AtEnd = true;
            registry.RegisterFamily(meta);
        }

        // A built-in family: its colour is always the card token named after its key
        private static FamilyDefinition Family(string key, int order, string labelKey, string iconKey) => new()
        {
            Key = key, Order = order, LabelKey = labelKey, IconKey = iconKey, ColorToken = "--ts-family-" + key,
        };
    }
}
