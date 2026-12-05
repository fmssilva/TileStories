using TileStories.Services;

namespace TileStories.Feedback
{
    // Feedback's registrations: its metric events (the surveys, the scores).
    // The composition root calls each Register (AppMetricEvents.Build); CompositionRootGuardTests holds that.
    public static class FeedbackRegistrations
    {
        private const string Owner = "Feedback", Block = "M13";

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
