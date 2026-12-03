using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // AppShell's registrations: the app documents Services owns (Services sits under Wall and cannot name a family).
    // AppDocumentFamilies.Build calls Register; a host reads its record through WallSession.Documents.
    public static class AppShellRegistrations
    {
        // App > 1.1 Profiles: Apps/<Wall>/Data/app/profiles.json (the audiences, the depths, the visitor's defaults)
        public static readonly WallDocumentFamily<ProfilesDefinition> Profiles =
            new WallDocumentFamily<ProfilesDefinition>("app.profiles", "app/profiles.json", 1, "Services", WallDocumentScope.App);

        // Register the app's families
        public static void Register(WallDocumentFamilyRegistry families) => families.Add(Profiles);
    }
}
