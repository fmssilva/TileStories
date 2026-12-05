using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TileStories.Data;

namespace TileStories.Feedback
{
    // A finished questionnaire's scores: SUS, UEQ-S, the stars, the knowledge check.
    //   - SUS (Brooke 1996): ten answers 1-5; an item worded for the product scores answer - 1, a reversed one 5 - answer; the sum x 2.5
    //     (0-100). Feature `sus`.
    //   - UEQ-S (Schrepp et al. 2017): eight answers 1-7 (the left word 1) -> answer - 4; the mean of the pragmatic and of the hedonic
    //     items, two decimals rounded as the Lab rounds (half up). Features `ueq_p`, `ueq_h`.
    //   - The stars: the stars item's answer. Feature `stars`.
    //   - The knowledge check: right answers over the items that have one ("unsure" and a wrong option are not right); what "3/5".
    //     Feature `know_pre` (the run before the visit) or `know_post`.
    //   - A missing or invalid answer: no score (SUS and UEQ-S need every item, as the standard's scoring does).
    // Pure: the questionnaire and its answers (item id -> value) are arguments.
    public static class QuestionnaireScoreRule
    {
        public const string Sus = "sus", UeqPragmatic = "ueq_p", UeqHedonic = "ueq_h", Stars = "stars", KnowBefore = "know_pre", KnowAfter = "know_post";
        public const string GroupPragmatic = "p", GroupHedonic = "h";

        // The score events of a finished run: (feature, what), in order; empty when it does not score or an answer is missing
        public static List<(string Feature, string What)> Scores(Questionnaire q, IReadOnlyDictionary<string, string> answers, bool afterTheVisit)
        {
            var r = new List<(string, string)>();
            if (q == null) return r;
            answers = answers ?? new Dictionary<string, string>();
            switch (q.scoring)
            {
                case QuestionnaireScoring.Sus:
                    double? sus = SusScore(q.items.Select(i => (Number(answers, i, 5), i.reversed)).ToList());
                    if (sus.HasValue) r.Add((Sus, Format(sus.Value)));
                    break;
                case QuestionnaireScoring.Ueqs:
                    var ueq = UeqsScore(q.items.Select(i => (Number(answers, i, 7), i.group)).ToList());
                    if (ueq.HasValue)
                    {
                        r.Add((UeqPragmatic, Format(ueq.Value.Pragmatic)));
                        r.Add((UeqHedonic, Format(ueq.Value.Hedonic)));
                    }
                    break;
                case QuestionnaireScoring.Stars:
                    var star = q.items.FirstOrDefault(i => i.type == QuestionnaireItemType.Stars);
                    int? n = star != null ? Number(answers, star, star.points) : null;
                    if (n.HasValue) r.Add((Stars, n.Value.ToString(CultureInfo.InvariantCulture)));
                    break;
                case QuestionnaireScoring.Knowledge:
                    var (right, scored) = Knowledge(q, answers);
                    if (scored > 0) r.Add((afterTheVisit ? KnowAfter : KnowBefore, right + "/" + scored));
                    break;
            }
            return r;
        }

        // SUS on 0-100 from (answer 1-5, reversed) per item; null unless ten valid answers
        public static double? SusScore(IReadOnlyList<(int? Answer, bool Reversed)> items)
        {
            if (items == null || items.Count != 10 || items.Any(x => !x.Answer.HasValue || x.Answer < 1 || x.Answer > 5)) return null;
            return items.Sum(x => x.Reversed ? 5 - x.Answer.Value : x.Answer.Value - 1) * 2.5;
        }

        // UEQ-S on -3..3 from (answer 1-7, group p | h) per item; null unless eight valid answers in both groups
        public static (double Pragmatic, double Hedonic, double Overall)? UeqsScore(IReadOnlyList<(int? Answer, string Group)> items)
        {
            if (items == null || items.Count != 8 || items.Any(x => !x.Answer.HasValue || x.Answer < 1 || x.Answer > 7)) return null;
            var p = items.Where(x => x.Group == GroupPragmatic).Select(x => x.Answer.Value - 4.0).ToList();
            var h = items.Where(x => x.Group == GroupHedonic).Select(x => x.Answer.Value - 4.0).ToList();
            if (p.Count == 0 || h.Count == 0) return null;
            return (Mean(p), Mean(h), Mean(p.Concat(h).ToList()));
        }

        // The knowledge check: (right, scored)
        public static (int Right, int Scored) Knowledge(Questionnaire q, IReadOnlyDictionary<string, string> answers)
        {
            int right = 0, scored = 0;
            foreach (var item in q?.items ?? new List<QuestionnaireItem>())
            {
                if (item.correct == "" || (item.type != QuestionnaireItemType.Choice && item.type != QuestionnaireItemType.TrueFalse)) continue;
                scored++;
                if (answers != null && answers.TryGetValue(item.id, out string v) && v == item.correct) right++;
            }
            return (right, scored);
        }

        // A score as the Lab's String(x) writes it: 72.5, 70, -0.5, 1.25
        public static string Format(double x) => x.ToString("0.##", CultureInfo.InvariantCulture);

        // The Lab's Math.round(mean * 100) / 100 (half up, also below zero)
        private static double Mean(List<double> l) => Math.Floor(l.Sum() / l.Count * 100 + 0.5) / 100;

        private static int? Number(IReadOnlyDictionary<string, string> answers, QuestionnaireItem item, int max) =>
            answers.TryGetValue(item.id, out string v) && int.TryParse(v, NumberStyles.None, CultureInfo.InvariantCulture, out int n) && n >= 1 && n <= max
                ? n : (int?)null;
    }
}
