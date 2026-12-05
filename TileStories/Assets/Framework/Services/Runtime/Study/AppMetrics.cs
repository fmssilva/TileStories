namespace TileStories.Services
{
    // The metrics port: the one call every domain makes to record a declared event of the study.
    // AppMetrics.Log("card", "open", placeId). The pair must be in its owner's Register(MetricEventList); behind the consent's Yes
    // the event becomes one line of the session's file, else nothing is written. The session is composed at boot (AppShell).
    public static class AppMetrics
    {
        // The app's study session (null until the composition root composed it: nothing is logged)
        public static StudySession Session { get; set; }

        // Record one event: its feature and ev (declared by its owner), what (an id or a word, never a name nor typed words),
        // ms (a duration) and n (a count); text: only a survey answer the visitor typed (local only)
        public static void Log(string feature, string ev, string what = null, double? ms = null, int? n = null, string text = null) =>
            Session?.Log(feature, ev, what, ms, n, text);

        // Back to a fresh domain (StaticState.ResetAll): no session until the next composition
        public static void ResetStaticState() => Session = null;
    }
}
