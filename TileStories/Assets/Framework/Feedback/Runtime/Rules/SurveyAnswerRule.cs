using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TileStories.Data;

namespace TileStories.Feedback
{
    // A survey answer: which values a question takes, and its line in the file.
    //   - A number 1..points (scale, pair, stars); an option's id (choice); "true" | "false" (truefalse); "unsure" where Not sure is
    //     offered; any words up to max_chars (text); "" only for an optional question left.
    //   - The line's what: "<run>.<item>=<value>" (MetricsEventRule.WhatMax, 40 characters); a typed answer writes "=text" and its
    //     words go to the line's local-only text field, never into what.
    //   - Problems: what makes a questionnaire unusable (ids too long or twice, too few options, a right answer no option has).
    // Pure: every input is an argument.
    public static class SurveyAnswerRule
    {
        public const string Unsure = "unsure";
        public const string TextMark = "text";
        public const int ItemIdMax = 8, RunIdMax = 12;

        // Does this question take this value?
        public static bool Valid(QuestionnaireItem item, string value)
        {
            if (item == null || value == null) return false;
            if (value == "") return !item.required;
            switch (item.type)
            {
                case QuestionnaireItemType.Scale:
                case QuestionnaireItemType.Pair:
                case QuestionnaireItemType.Stars:
                    return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int n) && n >= 1 && n <= item.points;
                case QuestionnaireItemType.Choice:
                    return (item.not_sure && value == Unsure) || item.options.Any(o => o.id == value);
                case QuestionnaireItemType.TrueFalse:
                    return value == "true" || value == "false" || (item.not_sure && value == Unsure);
                case QuestionnaireItemType.Text:
                    return value.Trim() != "" && value.Length <= item.max_chars;
                default:
                    return false;
            }
        }

        public static bool IsText(QuestionnaireItem item) => item?.type == QuestionnaireItemType.Text;

        // The line's what for this answer (a typed one: "=text", its words in the text field)
        public static string What(string run, QuestionnaireItem item, string value) =>
            run + "." + item.id + "=" + (IsText(item) && value != "" ? TextMark : value);

        // Read a what back: the run, the item and the value ("text" for a typed answer); false when it is not an answer's
        public static bool TryParse(string what, out string run, out string item, out string value)
        {
            run = item = value = "";
            if (string.IsNullOrEmpty(what)) return false;
            int eq = what.IndexOf('=');
            if (eq < 0) return false;
            string left = what.Substring(0, eq);
            int dot = left.LastIndexOf('.');
            if (dot <= 0 || dot == left.Length - 1) return false;
            run = left.Substring(0, dot);
            item = left.Substring(dot + 1);
            value = what.Substring(eq + 1);
            return true;
        }

        // What makes this questionnaire unusable (empty: none)
        public static List<string> Problems(Questionnaire q)
        {
            var r = new List<string>();
            if (q == null) { r.Add("no questionnaire"); return r; }
            if (string.IsNullOrEmpty(q.id) || q.id.Length > RunIdMax - ".post".Length) r.Add("its id is empty or longer than " + (RunIdMax - ".post".Length));
            var seen = new HashSet<string>();
            foreach (var item in q.items ?? new List<QuestionnaireItem>())
            {
                string at = "item '" + item.id + "': ";
                if (string.IsNullOrEmpty(item.id) || item.id.Length > ItemIdMax || item.id.Contains(".") || item.id.Contains("="))
                    r.Add(at + "an id of 1-" + ItemIdMax + " characters, no '.' nor '='");
                if (!seen.Add(item.id)) r.Add(at + "its id twice");
                bool points = item.type == QuestionnaireItemType.Scale || item.type == QuestionnaireItemType.Pair || item.type == QuestionnaireItemType.Stars;
                if (points && item.points < 2) r.Add(at + "fewer than 2 points");
                if (item.type == QuestionnaireItemType.Choice)
                {
                    if (item.options.Count < 2) r.Add(at + "fewer than 2 options");
                    if (item.options.Any(o => string.IsNullOrEmpty(o.id) || o.id.Length > ItemIdMax || o.id == Unsure)) r.Add(at + "an option id empty, too long or 'unsure'");
                    if (item.correct != "" && item.options.All(o => o.id != item.correct)) r.Add(at + "its right answer is no option");
                }
                if (item.type == QuestionnaireItemType.TrueFalse && item.correct != "" && item.correct != "true" && item.correct != "false")
                    r.Add(at + "its right answer is neither true nor false");
                if (!new[] { QuestionnaireItemType.Scale, QuestionnaireItemType.Pair, QuestionnaireItemType.Stars, QuestionnaireItemType.Choice,
                        QuestionnaireItemType.TrueFalse, QuestionnaireItemType.Text }.Contains(item.type))
                    r.Add(at + "an unknown type '" + item.type + "'");
            }
            return r;
        }
    }
}
