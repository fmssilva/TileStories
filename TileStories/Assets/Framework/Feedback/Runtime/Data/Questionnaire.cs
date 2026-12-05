using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // A questionnaire's record: its items, options and scoring, and the survey plan.
    // One shape for the opinion, SUS, UEQ-S, the exit survey, the knowledge check and the context questions (M13), read by the one
    // questionnaire engine (TileStories.Feedback).
    //   - A standard instrument (SUS, UEQ-S) is built from Feedback's own words (StandardInstruments): its words the standard's, never
    //     edited nor reworded; `draft_languages` names a language whose words are not yet the validated version (a warning).
    //   - An authored one (exit, context, the wall's knowledge check) comes from the app's or the wall's data (app/feedback.json,
    //     feedback.json: FeedbackSettings).
    //   - Its words vary by language only: every visitor of a study is asked the same words.
    // Inert: the rules are SurveyAnswerRule, QuestionnaireScoreRule, SurveyPlanRule (TileStories.Feedback).
    [Serializable]
    public class Questionnaire
    {
        // "opinion", "sus", "ueqs", "exit", "context", "know" (the plan names it; its runs are named after it)
        public string id = "";

        // How it scores (QuestionnaireScoring): sus | ueqs | stars | knowledge | none
        public string scoring = QuestionnaireScoring.None;

        // A standard instrument: its words the standard's, never edited, never reworded by a wall or an app
        public bool standard;

        // Asked only in study mode (the opinion is the one asked outside it too)
        public bool study_only = true;

        // The standard's citation and the validated translations it should carry ("" for an authored one)
        public string source = "";

        // Languages whose words are a draft, not the validated version: a warning until the validated words are put in
        public List<string> draft_languages = new List<string>();

        // Off: kept in the plan, never asked (App > 1.7 > The surveys)
        public bool on = true;

        public List<QuestionnaireItem> items = new List<QuestionnaireItem>();
    }

    // One question. Its answer is a value (SurveyAnswerRule): a number 1..points (scale, pair, stars), an option's id (choice),
    // "true" | "false" (truefalse), "unsure" (a choice or a true/false that offers Not sure), the words (text), "" (an optional one left)
    [Serializable]
    public class QuestionnaireItem
    {
        // Short and stable (it names the answer in the file: "<run>.<item>=<value>", at most 40 characters): "1", "fav"
        public string id = "";

        // QuestionnaireItemType: scale | pair | stars | choice | truefalse | text
        public string type = QuestionnaireItemType.Scale;

        // The points of a scale (SUS 5), a pair (UEQ-S 7) or the stars (5)
        public int points;

        // UEQ-S: "p" pragmatic | "h" hedonic
        public string group = "";

        // SUS: an item worded against the product, scored points - answer (the even ones)
        public bool reversed;

        // An answer is needed before the next question; an optional one may be left ("")
        public bool required = true;

        // A text answer's longest form (characters)
        public int max_chars = 500;

        // A choice's options
        public List<ChoiceOption> options = new List<ChoiceOption>();

        // The knowledge check: the right option's id (choice) or "true" | "false" (truefalse); "" = not scored
        public string correct = "";

        // Offers Not sure (the knowledge check: a guess is noise)
        public bool not_sure;

        // The question; text_after: its rewording after the visit (the knowledge check; empty = the same words)
        [Scoped(ScopeKind.Ui)] public List<ScopeCell> text = new List<ScopeCell>();
        [Scoped(ScopeKind.Ui)] public List<ScopeCell> text_after = new List<ScopeCell>();

        // A scale's two ends; a pair's left and right words
        [Scoped(ScopeKind.Ui)] public List<ScopeCell> lo = new List<ScopeCell>();
        [Scoped(ScopeKind.Ui)] public List<ScopeCell> hi = new List<ScopeCell>();
    }

    // One option of a choice
    [Serializable]
    public class ChoiceOption
    {
        public string id = "";
        [Scoped(ScopeKind.Ui)] public List<ScopeCell> text = new List<ScopeCell>();
    }

    // Which questionnaires run, in order, before the visit (after the study's Yes) and after it (the researcher's End the visit,
    // later the visitor's Finish): App > 1.7 > The surveys. A questionnaire absent, empty or Off is skipped.
    [Serializable]
    public class SurveyPlan
    {
        public List<string> before = new List<string> { "context", "know" };
        public List<string> after = new List<string> { "know", "opinion", "sus", "ueqs", "exit" };
    }

    // The questionnaire's scorings
    public static class QuestionnaireScoring
    {
        public const string Sus = "sus", Ueqs = "ueqs", Stars = "stars", Knowledge = "knowledge", None = "none";
    }

    // The item types
    public static class QuestionnaireItemType
    {
        public const string Scale = "scale", Pair = "pair", Stars = "stars", Choice = "choice", TrueFalse = "truefalse", Text = "text";
    }
}
