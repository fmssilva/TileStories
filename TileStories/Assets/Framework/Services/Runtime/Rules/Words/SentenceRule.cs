using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TileStories.Services
{
    // A text's sentences and a word's sentence (the Lab's src/guide/autotour.js atSentences, src/services/voice.js sentenceStart).
    // The live voice asks for a line sentence by sentence; the tour's caps, Previous and Resume read the same split (Guide kit
    // TourIntroRule.Sentences and TourPlanRule.SentenceStart, kept here at their lowest owner). A full stop after a short title or
    // "c." (circa) ends no sentence. Pure.
    public static class SentenceRule
    {
        // A sentence ends at . ! ? or an ellipsis, then white space; never after D. Dr. St. Sta. Sto. Mr. Mrs. c.
        private static readonly Regex Split = new Regex(@"(?<=[.!?\u2026])(?<!\b(?:D|Dr|St|Sta|Sto|Mr|Mrs|c)\.)\s+(?=\S)");

        // A word that closes its sentence (its mark may sit before a closing quote or bracket)
        private static readonly Regex Closes = new Regex("[.!?\u2026][\"\u201d\u00bb)]*$");

        // The text's sentences, trimmed, in order (none for an empty text)
        public static List<string> Sentences(string text)
        {
            var s = (text ?? "").Trim();
            if (s == "") return new List<string>();
            return Split.Split(s).Where(x => x != "").ToList();
        }

        // The first word of the sentence word k belongs to (words = the line split by white space)
        public static int SentenceStart(IReadOnlyList<string> words, int k)
        {
            int n = words?.Count ?? 0, s = 0;
            for (int j = 0; j < Math.Min(k, n); j++)
                if (Closes.IsMatch(words[j])) s = j + 1;
            return Math.Max(0, Math.Min(s, n - 1));
        }
    }
}
