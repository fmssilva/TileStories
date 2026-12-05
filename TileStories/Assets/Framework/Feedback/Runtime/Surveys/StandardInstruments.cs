using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Feedback
{
    // The framework's questionnaires (the opinion, SUS, UEQ-S), built from Feedback's words.
    //   - SUS (Brooke 1996): ten statements, 1-5, the even ones reversed; UEQ-S (Schrepp et al. 2017): eight pairs, 7 points, the first
    //     four pragmatic. Their structure is the standard's (never data an author edits); their words are fb_sus_<n>, fb_ueq_<n>_lo/hi.
    //   - The words are read from the framework's word files only, never through a wall's or an app's rewording: the standard's words
    //     are never edited. Portuguese is the Lab's draft until the validated versions are put in (draft_languages: a warning).
    // Plain C#: the word files are handed in (WordFileSet.Read at boot; a test's own).
    public static class StandardInstruments
    {
        public const string OpinionId = "opinion", SusId = "sus", UeqsId = "ueqs";
        public const string SusSource = "Brooke 1996 (SUS), \"app\" for \"system\"; PT: SUS-PT, Martins et al. 2015 (not yet put in)";
        public const string UeqsSource = "Schrepp, Hinderks and Thomaschewski 2017 (UEQ-S); PT: the UEQ's official Portuguese (not yet put in)";
        public static readonly IReadOnlyList<string> DraftLanguages = new[] { "pt" };

        // Every word key the three questionnaires read
        public static IEnumerable<string> WordKeys() =>
            new[] { "fb_op_q", "fb_op_comment", "fb_sus_lo", "fb_sus_hi" }
                .Concat(Enumerable.Range(1, 10).Select(SusKey))
                .Concat(Enumerable.Range(1, 8).SelectMany(i => new[] { UeqKey(i, true), UeqKey(i, false) }));

        public static string SusKey(int n) => "fb_sus_" + n;
        public static string UeqKey(int n, bool left) => "fb_ueq_" + n + (left ? "_lo" : "_hi");

        // The opinion, SUS and UEQ-S, their words from these word files
        public static List<Questionnaire> Build(IReadOnlyList<WordFile> files)
        {
            var words = new Dictionary<string, List<ScopeCell>>();
            foreach (var f in files ?? new List<WordFile>())
                foreach (var w in f?.words ?? new List<WordEntry>())
                    if (w != null && !words.ContainsKey(w.key)) words[w.key] = w.cells;
            List<ScopeCell> Cells(string key) =>
                words.TryGetValue(key, out var c) ? c.Select(x => new ScopeCell(x.key, x.value)).ToList() : new List<ScopeCell>();

            var opinion = new Questionnaire { id = OpinionId, scoring = QuestionnaireScoring.Stars, study_only = false };
            opinion.items.Add(new QuestionnaireItem { id = "stars", type = QuestionnaireItemType.Stars, points = 5, text = Cells("fb_op_q") });
            opinion.items.Add(new QuestionnaireItem { id = "comment", type = QuestionnaireItemType.Text, required = false, text = Cells("fb_op_comment") });

            var sus = new Questionnaire { id = SusId, scoring = QuestionnaireScoring.Sus, standard = true, source = SusSource, draft_languages = DraftLanguages.ToList() };
            for (int n = 1; n <= 10; n++)
                sus.items.Add(new QuestionnaireItem
                {
                    id = n.ToString(), type = QuestionnaireItemType.Scale, points = 5, reversed = n % 2 == 0,
                    text = Cells(SusKey(n)), lo = Cells("fb_sus_lo"), hi = Cells("fb_sus_hi"),
                });

            var ueqs = new Questionnaire { id = UeqsId, scoring = QuestionnaireScoring.Ueqs, standard = true, source = UeqsSource, draft_languages = DraftLanguages.ToList() };
            for (int n = 1; n <= 8; n++)
                ueqs.items.Add(new QuestionnaireItem
                {
                    id = n.ToString(), type = QuestionnaireItemType.Pair, points = 7,
                    group = n <= 4 ? QuestionnaireScoreRule.GroupPragmatic : QuestionnaireScoreRule.GroupHedonic,
                    lo = Cells(UeqKey(n, true)), hi = Cells(UeqKey(n, false)),
                });

            return new List<Questionnaire> { opinion, sus, ueqs };
        }
    }
}
