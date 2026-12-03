using TileStories.Services;

namespace TileStories.AppShell
{
    // The visit's clock for the app (AppVisit.Clock): composed at boot; the launch's hand-over to the wall starts it (AppLaunchHost,
    // the stand-in for M2b's welcome), New visitor starts it again (VisitorReset.Done), and so does a return after 30 minutes away
    // (AppNetworkHost measures the pause).
    public static class AppVisitHost
    {
        // Compose the clock and listen to New visitor (AppBoot)
        public static void Compose()
        {
            AppVisit.Clock = new VisitClock();
            VisitorReset.Done -= OnNewVisitor;
            VisitorReset.Done += OnNewVisitor;
        }

        // The wall shows: its first showing starts the visit
        public static void WallShows() => AppVisit.Clock?.WallShown();

        // The app came back after awayMs in the background
        public static void Away(long awayMs) => AppVisit.Clock?.Away(awayMs);

        private static void OnNewVisitor() => AppVisit.Clock?.Welcome();
    }
}
