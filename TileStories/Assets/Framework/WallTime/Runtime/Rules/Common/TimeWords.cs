using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.WallTime
{
    // The time's words read from their cells, every read through ProfileValues (Services, the one reader of cells): a name is one word
    // with a cell per language and audience ("en|fun"; time.json v2), an axis's name and a zoom stop's clock and day are words by language
    // only ("en"). No fallback across languages (_6.0 section 3): an empty cell reads "" and the validator warns the author.
    public static class TimeWords
    {
        private static readonly ScopeField NameField = new ScopeField("time.name", ScopeKind.Words);
        private static readonly ScopeField UiField = new ScopeField("time.ui", ScopeKind.Ui);

        // A name for a language and audience; no audience (no profile yet) reads as Expert's
        public static string Name(IReadOnlyList<ScopeCell> cells, string language, string audience) =>
            ProfileValues.Get(cells, NameField, new ScopeOptions(lang: language ?? "",
                audience: string.IsNullOrEmpty(audience) ? TimeFixedRules.AudienceExpert : audience));

        // A word by language only (an axis's name, a zoom stop's clock and day)
        public static string Ui(IReadOnlyList<ScopeCell> cells, string language) =>
            ProfileValues.Get(cells, UiField, new ScopeOptions(lang: language ?? ""));

        // Every language of the wall has its word: language-only cells ("en"), or a name's cells, where a language counts when any of its
        // audiences' cells has words (the Lab's name && name.en && name.pt); each audience's empty cell is the missing-words list's (9.3)
        internal static bool HasEvery(List<ScopeCell> cells, IReadOnlyList<string> languages) =>
            (languages ?? new List<string>()).All(l => InLanguage(cells, l) != "");

        // The first words of a language in either shape ("en" or "en|<audience>"), "" when none: the validator's reading only
        internal static string InLanguage(List<ScopeCell> cells, string language)
        {
            if (cells == null) return "";
            foreach (var cell in cells)
                if (cell != null && !string.IsNullOrEmpty(cell.value) && (cell.key == language || (cell.key ?? "").StartsWith(language + "|")))
                    return cell.value;
            return "";
        }

        // At least one cell (the Lab's truthy T object: !z.at reads "no object at all")
        internal static bool HasAny(List<ScopeCell> cells) => cells != null && cells.Count > 0;

        // Language-only cells as a name's: each language's words in every audience's cell (an accepted proposal's name, taken from a
        // place's name, which is words by language)
        internal static List<ScopeCell> AsName(List<ScopeCell> languageCells, IReadOnlyList<string> audiences)
        {
            var output = new List<ScopeCell>();
            if (languageCells == null) return output;
            foreach (var cell in languageCells)
                if (cell != null && !string.IsNullOrEmpty(cell.value))
                    foreach (string audience in audiences) output.Add(new ScopeCell(cell.key + "|" + audience, cell.value));
            return output;
        }
    }
}
