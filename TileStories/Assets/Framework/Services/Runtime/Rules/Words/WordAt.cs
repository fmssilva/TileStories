using System.Collections.Generic;

namespace TileStories.Services
{
    // Where a visitor's words are read: their language and their audience, one cell of a word (WordCellRule.For). No other language
    // and no other audience stands in: a word with no words in that cell shows nothing. Author (no language) is the author's view, never
    // a visitor's: a word reads its first cell with words (a check that a text was written at all; a reader of numbers, flags, choices).
    public readonly struct WordAt
    {
        public readonly string Lang;
        public readonly string Audience;

        public WordAt(string lang, string audience)
        {
            Lang = lang ?? "";
            Audience = audience ?? "";
        }

        public static readonly WordAt Author = default;

        // The author's view: no visitor language
        public bool IsAuthor => string.IsNullOrEmpty(Lang);

        // What the visitor sees of a word at this language and audience ("" when its cell is empty); the author's view: its first cell
        // with words
        public string Of(IReadOnlyList<ScopeCell> word) => IsAuthor ? FirstWords(word) : WordCellRule.For(word, Lang, Audience ?? "");

        // The word has words at this language and audience
        public bool Has(IReadOnlyList<ScopeCell> word) => Of(word).Length > 0;

        // Any cell of the word holds words (the author's view: written in some language, for some audience)
        public static bool Any(IReadOnlyList<ScopeCell> word) => FirstWords(word).Length > 0;

        private static string FirstWords(IReadOnlyList<ScopeCell> word)
        {
            if (word == null) return "";
            for (int i = 0; i < word.Count; i++)
                if (word[i] != null && !string.IsNullOrWhiteSpace(word[i].value)) return word[i].value;
            return "";
        }

        // A Language-only list's own cell (key "<lang>": a file or a name per language), null when it has none with words
        public static string OwnCell(IReadOnlyList<ScopeCell> byLanguage, string lang)
        {
            if (byLanguage == null || string.IsNullOrEmpty(lang)) return null;
            for (int i = 0; i < byLanguage.Count; i++)
                if (byLanguage[i] != null && byLanguage[i].key == lang && !string.IsNullOrWhiteSpace(byLanguage[i].value)) return byLanguage[i].value;
            return null;
        }

        public override string ToString() => Lang + "|" + Audience;
    }
}
