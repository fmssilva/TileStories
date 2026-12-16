namespace TileStories.Services
{
    // The router port's holder: the app's one IScreenRouter, set by AppShell at boot.
    // A lower domain goes to a screen, an overlay or a sheet stop through ScreenRouter.Current and never names AppShell (_6.0 S2).
    // Null before the boot and in a scene-less test: a caller that may run then checks it.
    public static class ScreenRouter
    {
        public static IScreenRouter Current { get; private set; }

        // The app's router (AppScreens.Boot)
        public static void Use(IScreenRouter router) => Current = router;

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => Current = null;
    }
}
