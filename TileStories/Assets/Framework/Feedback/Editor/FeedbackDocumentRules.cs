// Feedback's data checks: survey words and the knowledge check
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Feedback;

namespace TileStories.Editor
{
    // The app's feedback record for the wall data validator (app/feedback.json): an exit survey or context questions with a word missing
    // in a wall language are a draft there (a warning: the final wording is the study's; never invented). Warnings only.
    public sealed class AppFeedbackDocumentRules : IWallDocumentRules
    {
        public string Family => FeedbackRegistrations.App.Id;

        public void Validate(WallDocumentSet documents, ValidationMoment moment, List<WallDataFinding> findings)
        {
            var record = documents.Record(FeedbackRegistrations.App);
            foreach (var q in new[] { record.exit, record.context })
                foreach (string line in FeedbackDocumentLines.Drafts(q, documents.Languages))
                    findings.Add(new WallDataFinding(false, FeedbackRegistrations.App.Path, line));
        }
    }

    // The wall's feedback record (feedback.json): no knowledge items (the knowledge check is skipped before and after the visit), and a
    // word missing in a wall language. Warnings only.
    public sealed class WallFeedbackDocumentRules : IWallDocumentRules
    {
        public string Family => FeedbackRegistrations.Wall.Id;

        public void Validate(WallDocumentSet documents, ValidationMoment moment, List<WallDataFinding> findings)
        {
            var know = documents.Record(FeedbackRegistrations.Wall).know;
            string file = FeedbackRegistrations.Wall.Path;
            if ((know?.items?.Count ?? 0) == 0) findings.Add(new WallDataFinding(false, file, FeedbackDocumentLines.NoKnowledgeItems));
            foreach (string line in FeedbackDocumentLines.Drafts(know, documents.Languages))
                findings.Add(new WallDataFinding(false, file, line));
        }
    }

    // The warnings' words, shared by the validator and the Editor rows
    public static class FeedbackDocumentLines
    {
        public const string NoKnowledgeItems = "The knowledge check has no knowledge items: it is skipped before and after the visit";

        // "Exit survey: PT is a draft (2 of 4 questions without their words: 2, 4)": the questions by their number, never their ids
        public static IEnumerable<string> Drafts(Questionnaire q, IReadOnlyList<string> langs)
        {
            if (q == null || q.items == null || q.items.Count == 0) yield break;
            foreach (string lang in SurveyWordsRule.DraftIn(q, langs))
            {
                var missing = SurveyWordsRule.Missing(q, lang);
                yield return Name(q) + ": " + lang.ToUpperInvariant() + " is a draft (" + missing.Count + " of " + q.items.Count
                    + " questions without their words: " + string.Join(", ", missing.Select(id => q.items.FindIndex(i => i.id == id) + 1)) + ")";
            }
        }

        // A questionnaire as the Editor names it
        public static string Name(Questionnaire q) => q?.id switch
        {
            StandardInstruments.OpinionId => "The opinion",
            StandardInstruments.SusId => "SUS",
            StandardInstruments.UeqsId => "UEQ-S",
            FeedbackQuestionnaires.Exit => "Exit survey",
            FeedbackQuestionnaires.Context => "Context questions",
            FeedbackQuestionnaires.Know => "Knowledge check",
            _ => q?.id ?? "",
        };
    }
}
