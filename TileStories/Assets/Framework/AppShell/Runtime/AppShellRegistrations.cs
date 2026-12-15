using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // AppShell's registrations: its app documents, its screens, its overlay, the consent's unprompted record, Azu's welcome's lines.
    // AppShell's registrations: the app documents Services owns (Services sits under Wall and cannot name a family).
    // AppDocumentFamilies.Build calls Register; a host reads its record through WallSession.Documents.
    public static class AppShellRegistrations
    {
        // App > 1.1 Profiles: Apps/<Wall>/Data/app/profiles.json (the audiences, the depths, the visitor's defaults)
        public static readonly WallDocumentFamily<ProfilesDefinition> Profiles =
            new WallDocumentFamily<ProfilesDefinition>("app.profiles", "app/profiles.json", 1, "Services", WallDocumentScope.App);

        // App > 1.2 Design system: Apps/<Wall>/Data/app/design.json (the start Theme, the knobs' cells, bright light, Reduce Motion, the cues)
        public static readonly WallDocumentFamily<AppDesignSettings> Design =
            new WallDocumentFamily<AppDesignSettings>("app.design", "app/design.json", 2, "Services", WallDocumentScope.App);

        // App > 1.3 Screens: Apps/<Wall>/Data/app/screens.json (Start, the onboarding, Settings, Explore, the main screen)
        public static readonly WallDocumentFamily<AppScreensSettings> Screens =
            new WallDocumentFamily<AppScreensSettings>("app.screens", "app/screens.json", 1, Owner, WallDocumentScope.App);

        // App > 1.5 Policy: Apps/<Wall>/Data/app/policy.json (without a network; the packs and the Wi-Fi rule)
        public static readonly WallDocumentFamily<PolicySettings> Policy =
            new WallDocumentFamily<PolicySettings>("app.policy", "app/policy.json", 1, "Services", WallDocumentScope.App);

        private const string Owner = "AppShell";

        // The lines Azu says on his welcome (HelloVoice.Keys), in every wall language, his name filled
        public static void Register(SpokenLineRegistry lines) =>
            lines.Register("appshell.hello", c => c.Langs.SelectMany(lang => HelloVoice.Keys.Select(k => new SpokenLine("appshell.hello", "Azu's welcome (" + k + ")", lang, c.Say(k, lang)))));

        // Register the app's families
        public static void Register(WallDocumentFamilyRegistry families)
        {
            families.Add(Profiles);
            families.Add(Design);
            families.Add(Screens);
            families.Add(Policy);
        }

        // My list's slice (On tap's Save, AppShellActions.Save): v1's "routes" slice exactly as the frozen table names it (owner Routes,
        // M10), declared here until Routes' runtime lands and registers it itself
        public static void Register(SaveSliceRegistry slices) =>
            slices.Register(SaveSlices.V1.First(s => s.Id == "routes"));

        // You without a network: My list, the album, Settings work the same (App > 1.5 > Without a network)
        public static void Register(OfflineFormRegistry forms) =>
            forms.Define(new OfflineForm("you", "My list, the album, Settings", Owner, new[] { "you", "album", "settings" }));

        // AppShell's own screens: Start, the wall's screen, Explore, You (the other screens join with their owners' blocks)
        public static void Register(ScreenRegistry screens)
        {
            screens.Register(new ScreenDef(RouterRule.Start, "Start", "", Owner));
            screens.Register(new ScreenDef(RouterRule.Main, "The wall", "", Owner));
            screens.Register(new ScreenDef(RouterRule.Explore, "Explore", "", Owner));
            screens.Register(new ScreenDef(RouterRule.You, "You", "", Owner));
        }

        // AppShell's own overlays: Settings (a page that covers the main screen's chrome) and the path's list «Your path history» (NB-62:
        // an overlay, never a line; it grows down from the page's head that opened it, PathListView); the guide's panel is the Guide's
        public static void Register(OverlayRegistry overlays)
        {
            overlays.Register(new OverlayDef("settings", "Settings", true, Owner, OverlayPresentation.Page));
            overlays.Register(new OverlayDef(PathList.Overlay, "Your path history", false, Owner, OverlayPresentation.Floating));
        }

        // The consent, told as an ask (for Feedback, which has no runtime assembly): once, after Start; it holds the slot while its page
        // is drawn, so the pack's offer waits for it
        public static void Register(UnpromptedRegistry things) =>
            things.Register(new UnpromptedDecl("consent", UnpromptedClass.Ask, UnpromptedPace.Once, 90, "The consent (once, after Start)", "app.feedback",
                "ConsentView", once: true, holdsWhileDrawn: true));
    }
}
