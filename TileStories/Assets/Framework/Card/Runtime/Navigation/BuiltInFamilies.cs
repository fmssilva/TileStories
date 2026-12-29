using TileStories.Services;

namespace TileStories.Card
{
    // The framework's own families (_3.2 section 2.2), registered once into a BlockRegistry BEFORE its kinds --
    // Register refuses a kind whose family is not registered yet. The constants are the ONE home for each name:
    // every BlockKindDefinition.Family and every rule that tests a family reads them, never a string literal.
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

        public static void Register(BlockRegistry registry)
        {
            registry.RegisterFamily(Family(About, 10, CardStrings.Keys.FamilyAbout, CardIconKeys.Info));
            registry.RegisterFamily(Family(Stories, 20, CardStrings.Keys.FamilyStories, CardIconKeys.Book));
            registry.RegisterFamily(Family(Media, 30, CardStrings.Keys.FamilyMedia, CardIconKeys.Picture));
            var animate = Family(Animate, 32, CardStrings.Keys.FamilyAnimate, CardIconKeys.Animate);
            animate.InNav = false;
            registry.RegisterFamily(animate);
            registry.RegisterFamily(Family(Guides, 40, CardStrings.Keys.FamilyGuides, CardIconKeys.Listen));
            registry.RegisterFamily(Family(Play, 60, CardStrings.Keys.FamilyPlay, CardIconKeys.Star));
            registry.RegisterFamily(Family(Community, 65, CardStrings.Keys.FamilyCommunity, CardIconKeys.People));
            registry.RegisterFamily(Family(Ar, 68, CardStrings.Keys.FamilyAr, CardIconKeys.ShowOnWall));
            registry.RegisterFamily(Family(Visit, 70, CardStrings.Keys.FamilyVisit, CardIconKeys.Location));
            var navigation = Family(Navigation, 85, CardStrings.Keys.FamilyNavigation, CardIconKeys.Grid);
            navigation.InNav = false;
            navigation.OpensSection = false;
            registry.RegisterFamily(navigation);
            var meta = Family(Meta, 90, CardStrings.Keys.FamilyMeta, CardIconKeys.Sources);
            meta.InNav = false;
            meta.AtEnd = true;
            registry.RegisterFamily(meta);
        }

        private static FamilyDefinition Family(string key, int order, string labelKey, string iconKey) => new()
        {
            Key = key, Order = order, LabelKey = labelKey, IconKey = iconKey, ColorToken = "--ts-family-" + key,
        };
    }
}
