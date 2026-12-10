using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // A tour step's cues (DC-182, DC-212; the Lab's guide/focus.js cueWord, cueIndex): which word of the line fires each cue.
    //   - A cue's word is read at the visitor's language and audience (its own cell per language: EN and PT name their own word).
    //   - It fires at the line's FIRST word that starts with it, case and the punctuation around a word ignored ("Tower," "towers"
    //     match "tower"); a cue whose word is not in the line (or empty) never fires.
    //   - Cues fire in the order their words come, each once.
    //   - A cue whose target is gone shows nothing; the warning names it by its word, "tower (missing)", never by an id alone.
    // Pure.
    public static class CueRule
    {
        public const string MissingSuffix = " (missing)";

        // One cue placed on the line: the word index that fires it (-1: never), and the cue
        public readonly struct Placed
        {
            public readonly int Word;
            public readonly GuideCue Cue;
            public Placed(int word, GuideCue cue) { Word = word; Cue = cue; }
        }

        // A word as cues compare it: lower case, without the punctuation around it
        public static string Bare(string word)
        {
            string w = (word ?? "").Trim().ToLowerInvariant();
            int a = 0, b = w.Length;
            while (a < b && !char.IsLetterOrDigit(w[a])) a++;
            while (b > a && !char.IsLetterOrDigit(w[b - 1])) b--;
            return w.Substring(a, b - a);
        }

        // A cue's word at a language and audience ("" for none)
        public static string WordOf(GuideCue cue, WordAt at) => cue == null ? "" : at.Of(cue.at).Trim();

        // The index of the first of `words` that starts with the cue's word (-1: none)
        public static int IndexOf(GuideCue cue, IReadOnlyList<string> words, WordAt at)
        {
            string w = Bare(WordOf(cue, at));
            if (w.Length == 0 || words == null) return -1;
            for (int i = 0; i < words.Count; i++)
                if (Bare(words[i]).StartsWith(w, System.StringComparison.Ordinal)) return i;
            return -1;
        }

        // Every cue with a target, placed on the line's words, in the order they fire (those that never fire last, in their order)
        public static List<Placed> Place(IReadOnlyList<GuideCue> cues, IReadOnlyList<string> words, WordAt at) =>
            (cues ?? new List<GuideCue>()).Where(c => c != null && !string.IsNullOrWhiteSpace(c.target))
                .Select((c, i) => (Placed: new Placed(IndexOf(c, words, at), c), Order: i))
                .OrderBy(p => p.Placed.Word < 0 ? int.MaxValue : p.Placed.Word).ThenBy(p => p.Order)
                .Select(p => p.Placed).ToList();

        // The words of a line, as the voice player splits them (white space)
        public static string[] Words(string line) => (line ?? "").Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries);

        // A cue's name in a message: its word ("tower"), else its target
        public static string NameOf(GuideCue cue, WordAt at)
        {
            string w = WordOf(cue, at);
            return w.Length > 0 ? w : cue?.target ?? "";
        }

        // The warning for a cue whose target does not resolve: "... tower (missing): <why>"
        public static string MissingWarning(GuideCue cue, WordAt at, string why) =>
            "the tour's cue shows nothing: " + NameOf(cue, at) + MissingSuffix + (string.IsNullOrEmpty(why) ? "" : " - " + why)
            + " (" + (cue?.target ?? "") + ")";
    }
}
