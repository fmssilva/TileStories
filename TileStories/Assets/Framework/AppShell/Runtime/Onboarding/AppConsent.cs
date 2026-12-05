using TileStories.Data;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The consent's settings the app reads: the metrics on, study mode, the ages that may say yes alone, who assigns the adaptation.
    // The port the consent's page and the launch read, fed from the wall's app/feedback.json when the wall loads (AppFeedbackHost:
    // App > 1.7 Automatic metrics, Study mode, Who may say yes alone, Adaptation: who decides). Before a wall's record: the record's
    // own defaults (the metrics On, study mode Off, the study's age 18, the metrics' 13, the researcher assigns).
    public static class AppConsent
    {
        public static bool MetricsOn { get; set; } = true;
        public static bool StudyOn { get; set; }
        public static int StudyAge { get; set; } = new FeedbackAges().study;
        public static int MetricsAge { get; set; } = new FeedbackAges().metrics;

        // Study mode's adaptation switch: false = the researcher sets it (the default, balanced by hand); true = a study Yes picks it
        // from the anonymous id (ExperimentRule)
        public static bool AdaptationAuto { get; set; }

        // The age from which a visitor says yes alone (study mode: the study's)
        public static int AloneAge => ConsentFlowRule.AloneAge(StudyOn, StudyAge, MetricsAge);

        // Take the app's feedback record (a wall's load, a live push; null: the defaults)
        public static void Use(AppFeedbackSettings record)
        {
            record = record ?? new AppFeedbackSettings();
            var ages = record.ages ?? new FeedbackAges();
            MetricsOn = record.metrics;
            StudyOn = record.study;
            StudyAge = ages.study;
            MetricsAge = ages.metrics;
            AdaptationAuto = record.assign == AdaptationAssign.Auto;
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => Use(null);
    }
}
