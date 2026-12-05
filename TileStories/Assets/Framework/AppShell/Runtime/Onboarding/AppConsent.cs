using TileStories.Services;

namespace TileStories.AppShell
{
    // The consent's settings the app reads: the metrics on, study mode, the ages that may say yes alone, who assigns the adaptation.
    // The port the consent's page and the launch read (App > 1.7 Automatic metrics; the Lab's D.app.feedback metrics, study, ages).
    // Without the wall's record (M2a6 feeds it) the kit's defaults: the metrics On, study mode Off, the study's age 18, the metrics' 13.
    public static class AppConsent
    {
        public const int StudyAgeDefault = 18, MetricsAgeDefault = 13;

        public static bool MetricsOn { get; set; } = true;
        public static bool StudyOn { get; set; }
        public static int StudyAge { get; set; } = StudyAgeDefault;
        public static int MetricsAge { get; set; } = MetricsAgeDefault;

        // Study mode's adaptation switch: false = the researcher sets it (the default, balanced by hand); true = a study Yes picks it
        // from the anonymous id (ExperimentRule)
        public static bool AdaptationAuto { get; set; }

        // The age from which a visitor says yes alone (study mode: the study's)
        public static int AloneAge => ConsentFlowRule.AloneAge(StudyOn, StudyAge, MetricsAge);

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState()
        {
            MetricsOn = true;
            StudyOn = false;
            StudyAge = StudyAgeDefault;
            MetricsAge = MetricsAgeDefault;
            AdaptationAuto = false;
        }
    }
}
