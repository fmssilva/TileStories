using TileStories.Card;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // Every feature's form without a network, composed from every domain's registrations (as AppMetricEvents.Build).
    // AppShell is the composition root: a domain whose feature needs the network registers its OfflineForm and adds its line here
    // (CompositionRootGuardTests fails on a form nobody composes). OfflineRule.Form reads the composed registry (Current); App > 1.5 >
    // Without a network lists it.
    public static class AppOfflineForms
    {
        // The registry the boot composed (null before)
        public static OfflineFormRegistry Current;

        // Every domain's forms, the wall's first
        public static OfflineFormRegistry Build()
        {
            var forms = new OfflineFormRegistry();
            WallRegistrations.Register(forms);
            CardRegistrations.Register(forms);
            GuideRegistrations.Register(forms);
            ServicesRegistrations.Register(forms);
            AppShellRegistrations.Register(forms);
            return forms;
        }

        // Compose the app's registry (the boot)
        public static void Compose() => Current = Build();

        // A feature's form on the network now ("" = it works as usual)
        public static string Form(string id) => OfflineRule.Form(Current, id, AppNetwork.Service != null ? AppNetwork.Service.State : NetState.Wifi);

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => Current = null;
    }
}
