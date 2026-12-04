using System.Collections.Generic;

namespace TileStories.Services
{
    // A word read and written by its cells (the Lab's scopeWordCell, scopeWordIsCells, scopeWordSet, scopeWordFill and
    // services/language.js wordFor). One cell, exactly:
    //   - a content word's Language x Audience cell, key "en|fun";
    //   - an interface word's language cell, key "en" (a word not yet in its audience cells reads its language too).
    // No other language or audience stands in for it (call 37 b): an empty word shows the visitor nothing, and the Editor's word box
    // marks it so the author confirms it.
    public static class WordCellRule
    {
        // The cell of one word for a language and an audience: its value, or null when the word has none
        public static string Cell(IReadOnlyList<ScopeCell> word, string lang, string audience)
        {
            if (word == null) return null;
            var own = Find(word, lang + "|" + audience);
            if (own != null) return own.value;
            return Find(word, lang)?.value;
        }

        // The word is a content word in its cells: it holds the cell of this language and audience
        public static bool IsCells(IReadOnlyList<ScopeCell> word, string lang, string audience)
        {
            return word != null && Find(word, lang + "|" + audience) != null;
        }

        // What the visitor sees: the cell's text, "" when it is empty or blank (only spaces); no entry at all (a word the code names
        // that the table lacks): the key, so the gap shows
        public static string For(IReadOnlyList<ScopeCell> word, string lang, string audience, string key = "")
        {
            if (word == null) return key ?? "";
            string v = Cell(word, lang, audience);
            return v != null && v.Trim() != "" ? v : "";
        }

        // Write one word's cell; fill (For everyone): the same text also into the other audiences' EMPTY cells of the same language
        // (a word is never copied into another language); a clear empties its own cell only
        public static void Set(List<ScopeCell> word, string lang, string audience, string text, bool fill, IEnumerable<string> audiences)
        {
            if (!IsCells(word, lang, audience))
            {
                Write(word, lang, text);
                return;
            }
            Write(word, lang + "|" + audience, text);
            if (fill) Fill(word, lang, audience, audiences);
        }

        // For everyone on a word: its cell for this language and audience copied into every other audience's empty cell of the
        // same language
        public static void Fill(List<ScopeCell> word, string lang, string audience, IEnumerable<string> audiences)
        {
            if (!IsCells(word, lang, audience)) return;
            string v = Find(word, lang + "|" + audience).value;
            if (string.IsNullOrEmpty(v)) return;
            foreach (var a in audiences)
            {
                var cell = Find(word, lang + "|" + a);
                if (cell != null && string.IsNullOrEmpty(cell.value)) cell.value = v;
            }
        }

        // One text in every language's cell ("<lang>"), in the languages' order; a blank text is no cell (a fresh word writes nothing)
        public static List<ScopeCell> InEvery(IEnumerable<string> languages, string text)
        {
            var word = new List<ScopeCell>();
            if (string.IsNullOrWhiteSpace(text) || languages == null) return word;
            foreach (string lang in languages)
                if (!string.IsNullOrEmpty(lang) && Find(word, lang) == null) word.Add(new ScopeCell(lang, text));
            return word;
        }

        // Every distinct text a word holds, in its cells' order (what the search indexes: a visitor finds a place in any language)
        public static List<string> Texts(IReadOnlyList<ScopeCell> word)
        {
            var texts = new List<string>();
            if (word == null) return texts;
            for (int i = 0; i < word.Count; i++)
                if (word[i] != null && !string.IsNullOrWhiteSpace(word[i].value) && !texts.Contains(word[i].value)) texts.Add(word[i].value);
            return texts;
        }

        // A copy of a word's cells (a running copy never shares the author's list)
        public static List<ScopeCell> Copy(IReadOnlyList<ScopeCell> word)
        {
            var copy = new List<ScopeCell>();
            if (word == null) return copy;
            for (int i = 0; i < word.Count; i++)
                if (word[i] != null) copy.Add(new ScopeCell(word[i].key, word[i].value));
            return copy;
        }

        private static ScopeCell Find(IReadOnlyList<ScopeCell> word, string key)
        {
            for (int i = 0; i < word.Count; i++)
                if (word[i] != null && word[i].key == key) return word[i];
            return null;
        }

        private static void Write(List<ScopeCell> word, string key, string text)
        {
            var cell = Find(word, key);
            if (cell != null) cell.value = text ?? "";
            else word.Add(new ScopeCell(key, text));
        }
    }
}
