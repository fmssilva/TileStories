using System.Collections.Generic;
using TileStories.Data;
using TileStories.Feedback;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The study's session composed for the app (with its surveys, AppFeedback), and New visitor over the app's composed slices.
    // The session reads the visitor's store and the device's folder as they are at each call, so a test run's own store and temp
    // folder are followed without composing again.
    public static class AppStudy
    {
        // Compose the app's session (the boot; the Editor at load): the composed event list, the version and build, the look
        public static void Compose()
        {
            AppMetrics.Session = new StudySession(() => DeviceStateStore.Current, () => DeviceStateStore.Root, AppMetricEvents.Build(),
                AppVersion.Version, AppVersion.Build())
            {
                Look = () => ThemeController.Style + " · " + ThemeController.Mode,
                Profile = () => AppProfileHost.Service.Resolved.Options,
                Language = () => AppProfileHost.Service.Language.Lang,
                StudyMode = () => AppConsent.StudyOn,
                AutoAssign = () => AppConsent.AdaptationAuto,
            };
            // - the researcher's switch decides whose profile shows: resolve again when it moves
            AppMetrics.Session.AdaptationChanged += () => AppProfile.Service?.Refresh();
            ComposeSurveys();
        }

        // The surveys over the session: the framework's questionnaires (the opinion, SUS, UEQ-S) and the default plan until the app's
        // feedback settings carry them (M13b); each answer a line of the session's file
        public static void ComposeSurveys()
        {
            var set = WordFileSet.Load();
            IReadOnlyList<Questionnaire> questionnaires = StandardInstruments.Build(set != null ? set.Read() : null);
            var plan = new SurveyPlan();
            AppFeedback.Surveys = new SurveyFlow(() => questionnaires, () => plan, () => AppConsent.StudyOn,
                () => AppMetrics.Session?.SessionFileText() ?? "",
                (feature, ev, what, text) => AppMetrics.Session?.Log(feature, ev, what, text: text) ?? false);
        }

        // New visitor: the one act for the researcher's panel, the visitor's Settings and the Editor's Forget
        public static IReadOnlyList<string> NewVisitor() => VisitorReset.NewVisitor(AppSaveSlices.Build());
    }
}
