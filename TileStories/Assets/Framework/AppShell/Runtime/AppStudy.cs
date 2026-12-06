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
                Look = () => ThemeController.Theme + " · " + ThemeController.Mode,
                Profile = () => AppProfileHost.Service.Resolved.Options,
                Language = () => AppProfileHost.Service.Language.Lang,
                StudyMode = () => AppConsent.StudyOn,
                AutoAssign = () => AppConsent.AdaptationAuto,
            };
            // - the researcher's switch decides whose profile shows: resolve again when it moves
            AppMetrics.Session.AdaptationChanged += () => AppProfile.Service?.Refresh();
            ComposeSurveys();
        }

        // The surveys over the session: the framework's questionnaires (the opinion, SUS, UEQ-S) with the app's and the wall's feedback
        // records as AppFeedbackHost took them last (exit, context, the knowledge check, the plan), read at each call; each answer a
        // line of the session's file. A Yes in study mode makes the surveys before the visit pending (AppFeedbackHost.Answered).
        public static void ComposeSurveys()
        {
            var set = WordFileSet.Load();
            IReadOnlyList<Questionnaire> standard = StandardInstruments.Build(set != null ? set.Read() : null);
            AppFeedback.Surveys = new SurveyFlow(() => SurveySetRule.Of(standard, AppFeedbackHost.App, AppFeedbackHost.Wall),
                () => AppFeedbackHost.App.plan ?? new SurveyPlan(), () => AppConsent.StudyOn,
                () => AppMetrics.Session?.SessionFileText() ?? "",
                (feature, ev, what, text) => AppMetrics.Session?.Log(feature, ev, what, text: text) ?? false);
            if (AppMetrics.Session == null) return;
            AppMetrics.Session.Answered -= AppFeedbackHost.Answered;
            AppMetrics.Session.Answered += AppFeedbackHost.Answered;
        }

        // New visitor: the one act for the researcher's panel, the visitor's Settings and the Editor's Forget
        public static IReadOnlyList<string> NewVisitor() => VisitorReset.NewVisitor(AppSaveSlices.Build());
    }
}
