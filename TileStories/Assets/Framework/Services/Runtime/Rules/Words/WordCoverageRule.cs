using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // One required cell with no words: the word, the language, the audience ("" for an interface word, read by every audience)
    public readonly struct MissingWord
    {
        public readonly string Key, Lang, Audience;

        public MissingWord(string key, string lang, string audience)
        {
            Key = key ?? "";
            Lang = lang ?? "";
            Audience = audience ?? "";
        }
    }

    // What is missing from a list of words (the Texts check, 8.3; the Lab's locCells and locCellEmpty for a required word): an
    // interface word needs words in each language; a word in audience cells (a cell keyed "<lang>|<audience>") needs them in each
    // language for each audience. Blank counts as none; no other language or audience stands in (WordCellRule).
    public static class WordCoverageRule
    {
        public static bool InAudienceCells(WordEntry word)
        {
            if (word?.cells == null) return false;
            foreach (var cell in word.cells)
                if (cell != null && cell.key != null && cell.key.IndexOf('|') >= 0) return true;
            return false;
        }

        // Every required cell with no words, in the words' order, then the languages', then the audiences'
        public static List<MissingWord> Missing(IReadOnlyList<WordEntry> words, IReadOnlyList<string> languages, IReadOnlyList<string> audiences)
        {
            var missing = new List<MissingWord>();
            if (words == null || languages == null) return missing;
            audiences = audiences ?? Array.Empty<string>();
            foreach (var word in words)
            {
                if (word == null || string.IsNullOrEmpty(word.key)) continue;
                bool perAudience = InAudienceCells(word);
                foreach (string lang in languages)
                {
                    if (!perAudience)
                    {
                        if (WordCellRule.For(word.cells, lang, "") == "") missing.Add(new MissingWord(word.key, lang, ""));
                        continue;
                    }
                    foreach (string audience in audiences)
                        if (WordCellRule.For(word.cells, lang, audience) == "") missing.Add(new MissingWord(word.key, lang, audience));
                }
            }
            return missing;
        }

        // Per language: the words that have every required cell, and all the words
        public static Dictionary<string, (int Have, int All)> Counts(IReadOnlyList<WordEntry> words, IReadOnlyList<string> languages, IReadOnlyList<string> audiences)
        {
            var counts = new Dictionary<string, (int Have, int All)>();
            if (languages == null) return counts;
            var lacking = new Dictionary<string, HashSet<string>>();
            foreach (var m in Missing(words, languages, audiences))
            {
                if (!lacking.TryGetValue(m.Lang, out var keys)) lacking[m.Lang] = keys = new HashSet<string>();
                keys.Add(m.Key);
            }
            int all = 0;
            if (words != null)
                foreach (var word in words)
                    if (word != null && !string.IsNullOrEmpty(word.key)) all++;
            foreach (string lang in languages)
                counts[lang] = (all - (lacking.TryGetValue(lang, out var keys) ? keys.Count : 0), all);
            return counts;
        }
    }
}
