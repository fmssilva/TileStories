using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Feedback
{
    // Feedback's registrations: its documents, metric events and the opinion's unprompted ask.
    // The composition root calls each Register (AppDocumentFamilies.Build, AppMetricEvents.Build, AppUnprompted.Build);
    // CompositionRootGuardTests holds that. AppShell's AppFeedbackHost reads both records when a wall loads.
    public static class FeedbackRegistrations
    {
        private const string Owner = "Feedback", Block = "M13";

        // App > 1.7 Feedback: Apps/<Wall>/Data/app/feedback.json (consent, study mode, the opinion, the surveys and their plan)
        public static readonly WallDocumentFamily<AppFeedbackSettings> App =
            new WallDocumentFamily<AppFeedbackSettings>("app.feedback", "app/feedback.json", 1, Owner, WallDocumentScope.App);

        // Places > 3.1.6 > Knowledge check: Apps/<Wall>/Data/feedback.json (the wall's knowledge set)
        public static readonly WallDocumentFamily<WallFeedbackSettings> Wall =
            new WallDocumentFamily<WallFeedbackSettings>("feedback", "feedback.json", 1, Owner, WallDocumentScope.Wall);

        // The opinion's unprompted record id
        public const string OpinionId = "opinion";

        // Register Feedback's families
        public static void Register(WallDocumentFamilyRegistry families)
        {
            families.Add(App);
            families.Add(Wall);
        }

        // How was your visit?: once a visit, a row in What next? (its view is skin, built later; OpinionAskRule says when it is due)
        public static void Register(UnpromptedRegistry things) =>
            things.Register(new UnpromptedDecl(OpinionId, UnpromptedClass.Ask, UnpromptedPace.Once, 10,
                "How was your visit? (once a visit, a row in What next?)", "app.feedback", "OpinionAskRule", once: true));

        // The surveys' lines (QuestionnaireRun, SurveyFlow) and the scores (QuestionnaireScoreRule)
        public static void Register(MetricEventList events)
        {
            Score(events, QuestionnaireScoreRule.Stars, "what: the visit's stars");
            Score(events, QuestionnaireScoreRule.Sus, "what: the SUS score");
            Score(events, QuestionnaireScoreRule.UeqPragmatic, "what: UEQ-S pragmatic");
            Score(events, QuestionnaireScoreRule.UeqHedonic, "what: UEQ-S hedonic");
            events.Register(new MetricEventDecl(SurveyResumeRule.Feature,
                new[] { SurveyResumeRule.EvStart, SurveyResumeRule.EvAnswer, SurveyResumeRule.EvResume, SurveyResumeRule.EvComplete }, Block,
                EventListV1.SurveyFields, Owner));
            Score(events, QuestionnaireScoreRule.KnowBefore, "what: the knowledge check's score before the visit (right/scored)");
            Score(events, QuestionnaireScoreRule.KnowAfter, "what: the knowledge check's score after the visit (right/scored)");
        }

        private static void Score(MetricEventList events, string feature, string fields) =>
            events.Register(new MetricEventDecl(feature, new[] { SurveyResumeRule.EvAnswer }, Block, fields, Owner));
    }
}
