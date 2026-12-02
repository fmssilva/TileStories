namespace TileStories.Services
{
    // The visit's clock (the Lab's world/route-plan.js visitClock, round P10.4; call 143 h: it only informs, never cuts): the wall's
    // welcome starts it (a new visit's welcome starts it again); a route keeps the clock the welcome started, and starts it only when
    // nothing has (a page opened mid-visit). The unprompted manager's "the visit's first minutes" and Routes' over-time line read it.
    // Times are milliseconds since the epoch; 0 is "not started". Pure.
    public static class VisitClockRule
    {
        public const string Welcome = "welcome";
        public const string Route = "route";

        // The clock after an event (welcome | route) at now
        public static long Start(long t0, string ev, long now) => ev == Welcome ? now : t0 != 0 ? t0 : now;

        // Seconds since the visit started (0 before it starts)
        public static double ElapsedS(long t0, long now) => t0 == 0 ? 0 : (now - t0) / 1000.0;

        // A visit ends after 30 minutes away (the Lab's guidance/service.js GD_VISIT_GAP and gdLeave: coming back starts the next visit,
        // and its welcome starts the clock again)
        public const long GapMs = 30 * 60000;

        public static bool AwayEndsVisit(long awayMs) => awayMs >= GapMs;

        // Seconds past a plan of plannedS from the visit's start (negative: still within it). Routes' routeOverNotice says the minutes
        // once a place from 60 s past (Routes' rule, M10)
        public static double PastPlanS(long t0, double plannedS, long now) => ElapsedS(t0, now) - plannedS;
    }
}
