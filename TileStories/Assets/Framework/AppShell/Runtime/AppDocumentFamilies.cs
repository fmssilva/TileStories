using TileStories.Wall;
using TileStories.WallTime;
using TileStories.Geo;

namespace TileStories.AppShell
{
    // The wall's document families, composed from every domain's registrations (as AppActions.Build).
    // AppShell is the composition root: the one place that names each domain's Register. The POI Editor, the bake and the tests
    // call Build; a running wall needs no list (a host reads its own family through WallSession.Documents). A domain with a
    // document adds its line here; a file under Data/ with no family fails WallDocumentFamilyTests and the validator.
    public static class AppDocumentFamilies
    {
        // Every domain's families, Wall's config first
        public static WallDocumentFamilyRegistry Build()
        {
            var families = new WallDocumentFamilyRegistry();
            WallRegistrations.Register(families);
            WallTimeRegistrations.Register(families);
            GeoRegistrations.Register(families);
            AppShellRegistrations.Register(families);
            TileStories.Feedback.FeedbackRegistrations.Register(families);
            TileStories.Media.MediaRegistrations.Register(families);
            return families;
        }
    }
}
