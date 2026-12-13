using TileStories.Card;
using TileStories.Find;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The app's one action registry, built at boot from every domain's registrations.
    // The app's ONE action registry, built at boot from every domain's registrations (_6.0 S2; the kit's ActionRegistry).
    // AppShell is the composition root: it is the one place that names each domain's registration, so a domain never names another.
    // Today the card's (Open the card); the guide's, the album's, the media's and the routes' join with their blocks. The POI Editor's
    // item lists pick from Build() (the same registrations, nothing run); a duplicate key stops the boot naming both actions.
    public static class AppActions
    {
        // The registry the running app reads (built at boot)
        public static ActionRegistry Current { get; private set; } = Build();

        // Build the registry afresh at boot
        public static void Boot()
        {
            Current = Build();
            // - On tap runs its buttons through this registry (a marker tap opens it from now on)
            TileStories.Wall.OnTapHost.Actions = () => Current;
            // - the card's Guide item and floating Guide button run through it too, their face the Guide's mascot (DC-43, DC-44)
            PoiCardHost.Actions = () => Current;
            PoiCardHost.DressGuideFace = face => MascotProfile.Dress(face);
            SearchUIHost.VoiceElsewhere = () => { if (AppScreens.Router?.IsOpen(GuideActions.Panel) != true) Current.Run(GuideActions.Panel, new ActionContext { Host = "main", From = "the search's mic" }); };
        }

        // Every domain's actions, in the registry's order (the Editor's dropdown)
        public static ActionRegistry Build()
        {
            var registry = new ActionRegistry();
            CardActions.Register(registry);
            CardShowActions.Register(registry);
            AppShellActions.Register(registry);
            FindActions.Register(registry);
            GuideActions.Register(registry);
            TileStories.Wall.OnTapHost.Register(registry);
            return registry;
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => Current = Build();
    }
}
