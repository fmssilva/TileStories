// AppShell's registrations: the app documents, screens, overlay, unprompted record, welcome lines.
// App documents Services owns are named here (Services sits under Wall and cannot name a family): app/profiles, design, icons, helpers, screens, policy.
// AppDocumentFamilies.Build calls Register; a host reads its record through WallSession.Documents.
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    public static class AppShellRegistrations
    {
        public static readonly WallDocumentFamily<ProfilesDefinition> Profiles =
            new WallDocumentFamily<ProfilesDefinition>("app.profiles", "app/profiles.json", 1, "Services", WallDocumentScope.App);

        public static readonly WallDocumentFamily<AppDesignSettings> Design =
            new WallDocumentFamily<AppDesignSettings>("app.design", "app/design.json", 2, "Services", WallDocumentScope.App);

        public static readonly WallDocumentFamily<AppIconsSettings> Icons =
            new WallDocumentFamily<AppIconsSettings>("app.icons", "app/icons.json", 1, "Services", WallDocumentScope.App);

        public static readonly WallDocumentFamily<AppHelpersSettings> Helpers =
            new WallDocumentFamily<AppHelpersSettings>("app.helpers", "app/helpers.json", 1, "Services", WallDocumentScope.App);

        public static readonly WallDocumentFamily<AppScreensSettings> Screens =
            new WallDocumentFamily<AppScreensSettings>("app.screens", "app/screens.json", 1, Owner, WallDocumentScope.App);

        public static readonly WallDocumentFamily<PolicySettings> Policy =
            new WallDocumentFamily<PolicySettings>("app.policy", "app/policy.json", 1, "Services", WallDocumentScope.App);

        private const string Owner = "AppShell";

        public static void Register(SpokenLineRegistry lines) =>
            lines.Register("appshell.hello", c => c.Langs.SelectMany(lang => HelloVoice.Keys.Select(k => new SpokenLine("appshell.hello", "Azu's welcome (" + k + ")", lang, c.Say(k, lang)))));

        public static void Register(WallDocumentFamilyRegistry families)
        {
            families.Add(Profiles);
            families.Add(Design);
            families.Add(Icons);
            families.Add(Helpers);
            families.Add(Screens);
            families.Add(Policy);
        }

        public static void Register(SaveSliceRegistry slices) =>
            slices.Register(SaveSlices.V1.First(s => s.Id == "routes"));

        public static void Register(OfflineFormRegistry forms) =>
            forms.Define(new OfflineForm("you", "My list, the album, Settings", Owner, new[] { "you", "album", "settings" }));

        public static void Register(ScreenRegistry screens)
        {
            screens.Register(new ScreenDef(RouterRule.Start, "Start", "", Owner));
            screens.Register(new ScreenDef(RouterRule.Main, "The wall", "", Owner));
            screens.Register(new ScreenDef(RouterRule.Explore, "Explore", "", Owner));
            screens.Register(new ScreenDef(RouterRule.You, "You", "", Owner));
        }

        public static void Register(OverlayRegistry overlays)
        {
            overlays.Register(new OverlayDef("settings", "Settings", true, Owner, OverlayPresentation.Page));
            overlays.Register(new OverlayDef(PathList.Overlay, "Your path history", false, Owner, OverlayPresentation.Floating));
        }

        public static void Register(UnpromptedRegistry things) =>
            things.Register(new UnpromptedDecl("consent", UnpromptedClass.Ask, UnpromptedPace.Once, 90, "The consent (once, after Start)", "app.feedback",
                "ConsentView", once: true, holdsWhileDrawn: true));
    }
}
