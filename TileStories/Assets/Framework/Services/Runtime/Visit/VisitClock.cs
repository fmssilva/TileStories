using System;

namespace TileStories.Services
{
    // The visit's clock over VisitClockRule (the Lab's world/route-plan.js visitClock): the wall's first showing starts it (the stand-in
    // for M2b's welcome), New visitor starts it again, and so does coming back after 30 minutes away (AwayEndsVisit). It only informs:
    // the unprompted manager's "first minutes" and Routes' over-time line read Elapsed. Times are milliseconds since the epoch, from
    // the clock handed in (the tests' fake). Plain C#; AppShell's AppVisitHost drives it.
    public sealed class VisitClock
    {
        private readonly Func<long> _now;

        public VisitClock(Func<long> now = null) => _now = now ?? (() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());

        // When the visit started (0: not started)
        public long T0 { get; private set; }

        // Seconds since the visit started (0 before it starts)
        public double ElapsedS => VisitClockRule.ElapsedS(T0, _now());

        // A new visit's welcome: the clock starts now
        public void Welcome() => T0 = VisitClockRule.Start(T0, VisitClockRule.Welcome, _now());

        // The wall shows (the launch handed over): the first showing starts the visit, a later one keeps it
        public void WallShown()
        {
            if (T0 == 0) Welcome();
        }

        // The app came back after awayMs in the background: 30 minutes or more ends the visit and starts the next; true when it did
        public bool Away(long awayMs)
        {
            if (T0 == 0 || !VisitClockRule.AwayEndsVisit(awayMs)) return false;
            Welcome();
            return true;
        }
    }

    // The app's visit clock, composed at boot (AppShell's AppVisitHost); read at each call
    public static class AppVisit
    {
        public static VisitClock Clock;

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => Clock = null;
    }
}
