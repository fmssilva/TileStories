using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Feedback
{
    // What an authored questionnaire lacks: its items, and each item's words in a wall language.
    //   - No items: nothing to ask (the plan skips it).
    //   - A language with a missing word (the question, a scale's two ends, a choice's option): the questionnaire is a draft in it.
    // Pure: the validator's and the Editor's warnings (App > 1.7 > The surveys, 3.1.6 > Knowledge check); a warning, never a block.
    public static class SurveyWordsRule
    {
        // The items whose words are missing in a language, by id ("2", "fav")
        public static List<string> Missing(Questionnaire q, string lang)
        {
            var missing = new List<string>();
            foreach (var item in q?.items ?? new List<QuestionnaireItem>())
                if (item != null && !HasWords(item, lang)) missing.Add(item.id);
            return missing;
        }

        // The wall languages a questionnaire is a draft in (a word missing), in the wall's order
        public static List<string> DraftIn(Questionnaire q, IEnumerable<string> langs) =>
            (langs ?? Enumerable.Empty<string>()).Where(l => Missing(q, l).Count > 0).ToList();

        private static bool HasWords(QuestionnaireItem item, string lang)
        {
            bool Has(List<ScopeCell> cells) => (WordCellRule.Cell(cells, lang, "") ?? "").Trim() != "";
            if (!Has(item.text)) return false;
            if (item.type == QuestionnaireItemType.Scale || item.type == QuestionnaireItemType.Pair)
                if (!Has(item.lo) || !Has(item.hi)) return false;
            if (item.type == QuestionnaireItemType.Choice)
                if ((item.options ?? new List<ChoiceOption>()).Any(o => o == null || !Has(o.text))) return false;
            return true;
        }
    }
}
