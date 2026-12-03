using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // AppShell's registrations: its app documents, its screens and its overlay.
    // AppShell's registrations: the app documents Services owns (Services sits under Wall and cannot name a family).
    // AppDocumentFamilies.Build calls Register; a host reads its record through WallSession.Documents.
    public static class AppShellRegistrations
    {
        // App > 1.1 Profiles: Apps/<Wall>/Data/app/profiles.json (the audiences, the depths, the visitor's defaults)
        public static readonly WallDocumentFamily<ProfilesDefinition> Profiles =
            new WallDocumentFamily<ProfilesDefinition>("app.profiles", "app/profiles.json", 1, "Services", WallDocumentScope.App);

        // App > 1.3 Screens: Apps/<Wall>/Data/app/screens.json (Start, the onboarding, Settings, Explore, the main screen)
        public static readonly WallDocumentFamily<AppScreensSettings> Screens =
            new WallDocumentFamily<AppScreensSettings>("app.screens", "app/screens.json", 1, Owner, WallDocumentScope.App);

        private const string Owner = "AppShell";

        // Register the app's families
        public static void Register(WallDocumentFamilyRegistry families)
        {
            families.Add(Profiles);
            families.Add(Screens);
        }

        // AppShell's own screens: Start, the wall's screen, Explore, You (the other screens join with their owners' blocks)
        public static void Register(ScreenRegistry screens)
        {
            screens.Register(new ScreenDef(RouterRule.Start, "Start", "", Owner));
            screens.Register(new ScreenDef(RouterRule.Main, "The wall", "", Owner));
            screens.Register(new ScreenDef(RouterRule.Explore, "Explore", "", Owner));
            screens.Register(new ScreenDef(RouterRule.You, "You", "", Owner));
        }

        // AppShell's own overlay: Settings (it covers the main screen's chrome)
        public static void Register(OverlayRegistry overlays) => overlays.Register(new OverlayDef("settings", "Settings", true, Owner));
    }
}
