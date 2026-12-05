namespace TileStories.Feedback
{
    // The app's surveys: the one SurveyFlow, composed at boot by AppShell.
    // Null until composed: a caller asks nothing. Its resume after a relaunch and its triggers (the study's Yes, End the visit) are
    // wired with the app's feedback settings (M13b).
    public static class AppFeedback
    {
        public static SurveyFlow Surveys { get; set; }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => Surveys = null;
    }
}
