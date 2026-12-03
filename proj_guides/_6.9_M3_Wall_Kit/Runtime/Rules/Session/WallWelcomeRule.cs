namespace TileStories.Wall
{
    // The wall's welcome waits for the wall (the Lab's wlReady and wlWakeS, src/world/wall-welcome.js; round L3g: the AR session's start
    // plays first, Finding the wall and then Wall found). The welcome is due after the app's launch and begins the first time the wall is
    // framed: the main screen, the camera on the wall and the wall in view, nothing open, nothing playing, and the session's start over.
    // Owned here: the wait and the wake's length. Not owned here: the doors' order (Routes: welcomeDoors) and the door the visitor's
    // Entry opens (the Services kit: AppFlowRule.TakeEntry, then AppFlowRule.WelcomeDoor(entry, hasRoute): guided with a route is the
    // tour door, own is the look-around door, else the usual doors). The host reads the entry once, when the doors would show.
    public static class WallWelcomeRule
    {
        // the wake's seconds, the sweep's share of it, Reduce Motion's fade (the Lab's WL_WAKE)
        public const double WakeS = 4;
        public const double WakeSweep = 0.6;
        public const double WakeReducedS = 1.6;

        // The wake's length: Reduce Motion plays the short fade (motion "transition" not "play")
        public static double Wake(bool motionPlays) => motionPlays ? WakeS : WakeReducedS;

        // What still holds the welcome back (the first, in the Lab's order), or null when the wall is framed. Finding, Found and
        // Finding it again keep it waiting: the session's start plays first. A flat wall (no camera yet, no AR, the camera off) does not:
        // the wall's photo is the wall the visitor looks at
        public static string Waiting(WelcomeFacts f)
        {
            if (!f.WelcomeWall) return "not the wall with a welcome";
            if (!f.MainScreen) return "not the main screen";
            if (!f.StopClosed) return "a stop is open";
            if (f.FirstPagesOpen) return "the first pages are open";
            if (!f.CameraScreen) return "the camera is not on this screen";
            if (f.WallAway) return "the wall is out of view";
            if (f.TourPlaying) return "a tour plays";
            if (f.RouteRunning) return "a route runs";
            if (!f.RouteFree) return "a route is held";
            if (f.OfferShown) return "a route's offer shows";
            if (f.Notice == ArNotice.Finding || f.Notice == ArNotice.Found || f.Notice == ArNotice.Reloc) return "the AR session is finding the wall (" + ArStateRule.Def(f.Notice).Name + ")";
            return null;
        }

        public static bool Ready(WelcomeFacts f) => Waiting(f) == null;
    }
}
