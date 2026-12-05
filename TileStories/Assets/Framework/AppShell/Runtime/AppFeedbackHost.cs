using System.Collections;
using UnityEngine;
using TileStories.Data;
using TileStories.Feedback;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // The wall's feedback records in the running app, and the surveys' triggers.
    //   - Read(session): app/feedback.json and feedback.json, when a wall loads (the launch reads them before its consent page; a later
    //     scene's load reads them again). Use: AppConsent fed from the app's record, then AppFeedback.Surveys.Resume(): a survey cut
    //     short by an app kill reopens at its next question. A live push (LivePlayModeFeedbackApplier) takes the records without a resume.
    //   - Triggers: a Yes in study mode -> the surveys before the visit; the researcher's End the visit -> the surveys after it; a tour's
    //     real end (GuideTourHost.TourEnded) -> the opinion when OpinionAskRule says it is due (outside study mode only).
    // Thin: the rules decide (SurveyPlanRule, OpinionAskRule), SurveyFlow runs; this host reads and wires.
    public static class AppFeedbackHost
    {
        private static AppFeedbackSettings _app = new AppFeedbackSettings();
        private static WallFeedbackSettings _wall = new WallFeedbackSettings();
        private static GuideTourHost _tours;

        // The records taken last (before a wall's: the framework's defaults)
        public static AppFeedbackSettings App => _app;
        public static WallFeedbackSettings Wall => _wall;

        // Read the wall's two feedback records through its session, take them, and follow its tours' ends
        public static IEnumerator Read(WallSession session)
        {
            AppFeedbackSettings app = null;
            WallFeedbackSettings wall = null;
            var read = session.Documents.Read(FeedbackRegistrations.App, r => app = r);
            while (read.MoveNext()) yield return read.Current;
            read = session.Documents.Read(FeedbackRegistrations.Wall, r => wall = r);
            while (read.MoveNext()) yield return read.Current;
            FollowTours(GuideTourHost.Of(session));
            Use(app, wall, resume: true);
        }

        // Take the records (null: the defaults); resume: a wall's load, where a survey cut short goes on
        public static void Use(AppFeedbackSettings app, WallFeedbackSettings wall, bool resume)
        {
            _app = app ?? new AppFeedbackSettings();
            _wall = wall ?? new WallFeedbackSettings();
            AppConsent.Use(_app);
            if (resume) AppFeedback.Surveys?.Resume();
        }

        // The consent was answered: a Yes in study mode makes the surveys before the visit pending
        public static void Answered(ConsentAnswer answer)
        {
            if (answer == ConsentAnswer.Yes && AppConsent.StudyOn) AppFeedback.Surveys?.Start(SurveyPlanRule.Before);
        }

        // The researcher's End the visit: the surveys after the visit are pending (study mode: knowledge, opinion, SUS, UEQ-S, exit)
        public static QuestionnaireRun EndTheVisit() => AppFeedback.Surveys?.Start(SurveyPlanRule.After);

        // Follow one tour host's ends (a scene's load hands its own; the last one is let go)
        public static void FollowTours(GuideTourHost tours)
        {
            if (_tours != null) _tours.TourEnded -= OnTourEnded;
            _tours = tours;
            if (_tours != null) _tours.TourEnded += OnTourEnded;
        }

        // A tour's real end: the opinion, when it is due (once a visit, the author's moment, never in study mode)
        public static void OnTourEnded(POIData place)
        {
            bool asked = AppUnprompted.Host != null && AppUnprompted.Host.State.Done.Contains(FeedbackRegistrations.OpinionId);
            if (OpinionAskRule.Due(_app.ask, AppConsent.StudyOn, asked, tourEnd: true, routeEnd: false))
                AppFeedback.Surveys?.Start(SurveyPlanRule.After);
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState()
        {
            FollowTours(null);
            _app = new AppFeedbackSettings();
            _wall = new WallFeedbackSettings();
        }
    }
}
