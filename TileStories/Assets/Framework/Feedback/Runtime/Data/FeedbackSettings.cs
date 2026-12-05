using System;

namespace TileStories.Data
{
    // The app's and the wall's feedback records: consent, study mode, surveys, their plan.
    // AppFeedbackSettings: Apps/<Wall>/Data/app/feedback.json (the family app.feedback, FeedbackRegistrations.App; App > 1.7).
    // WallFeedbackSettings: Apps/<Wall>/Data/feedback.json (the family feedback; Places > 3.1.6 > Knowledge check). Inert: the
    // defaults are the framework's (the metrics On, study mode Off, the study's age 18, the metrics' 13, the opinion at a tour's or a
    // route's end, the researcher assigns the adaptation); AppShell's AppFeedbackHost reads both when a wall loads.
    [Serializable]
    public class AppFeedbackSettings
    {
        // Automatic metrics: On after the visitor's Yes (the default) | Off (a wall with no analytics account)
        public bool metrics = true;

        // Study mode: the study's surveys before and after the visit, the condition on every event
        public bool study;

        // The age from which a visitor says yes alone (study mode: the study's; else the metrics')
        public FeedbackAges ages = new FeedbackAges();

        // Ask for an opinion (FeedbackAsk): at a tour's or a route's end | at a route's end only | never
        public string ask = FeedbackAsk.Any;

        // SUS and UEQ-S On (study mode, after the visit); their words are the standard's, never data
        public bool sus = true;
        public bool ueqs = true;

        // Who decides the adaptation (AdaptationAssign): the researcher (the default) | automatic (from the anonymous id at the Yes)
        public string assign = AdaptationAssign.Researcher;

        // Which questionnaires run before and after the visit, in order
        public SurveyPlan plan = new SurveyPlan();

        // The exit survey and the context questions: the app's own (their words authored)
        public Questionnaire exit = new Questionnaire { id = FeedbackQuestionnaires.Exit };
        public Questionnaire context = new Questionnaire { id = FeedbackQuestionnaires.Context };
    }

    // The ages that may say yes alone
    [Serializable]
    public class FeedbackAges
    {
        public int study = 18;
        public int metrics = 13;
    }

    // The wall's own feedback: its knowledge check, asked before and after the visit (the same items, reworded after)
    [Serializable]
    public class WallFeedbackSettings
    {
        public Questionnaire know = new Questionnaire { id = FeedbackQuestionnaires.Know, scoring = QuestionnaireScoring.Knowledge };
    }

    // Ask for an opinion's options
    public static class FeedbackAsk
    {
        public const string Any = "any", Route = "route", Never = "never";
    }

    // Who decides the adaptation
    public static class AdaptationAssign
    {
        public const string Researcher = "researcher", Auto = "auto";
    }

    // The authored questionnaires' ids (the standard ones': StandardInstruments)
    public static class FeedbackQuestionnaires
    {
        public const string Exit = "exit", Context = "context", Know = "know";
    }
}
