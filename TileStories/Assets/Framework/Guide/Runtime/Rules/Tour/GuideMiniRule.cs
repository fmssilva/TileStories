using System.Collections.Generic;

namespace TileStories.Guide
{
    // What the Mini shows of the guide (the Lab's mini-player.js miniCap, gcap progress). Pure.
    // The caption row is the sentence being said: from the sentence's first word to the word that ends it; the capsule's ring is the tour's
    // progress (steps reached over steps); the card's guide strip marks the word being said in it.
    public static class GuideMiniRule
    {
        public static string Sentence(IReadOnlyList<string> words, int head)
        {
            if (words == null || words.Count == 0) return "";
            int k = head < 0 ? 0 : head >= words.Count ? words.Count - 1 : head;
            int a = k;
            while (a > 0 && !Ends(words[a - 1])) a--;
            int e = k;
            while (e < words.Count - 1 && !Ends(words[e])) e++;
            var sentence = new List<string>();
            for (int i = a; i <= e; i++) sentence.Add(words[i]);
            return string.Join(" ", sentence);
        }

        // The card's guide strip (WP-123): the same sentence on one line, the word being said underlined (rich text; a word's own '<' is
        // escaped so it never opens a tag); no words: ""
        public static string Marked(IReadOnlyList<string> words, int head)
        {
            if (words == null || words.Count == 0) return "";
            int k = head < 0 ? 0 : head >= words.Count ? words.Count - 1 : head;
            int a = k;
            while (a > 0 && !Ends(words[a - 1])) a--;
            int e = k;
            while (e < words.Count - 1 && !Ends(words[e])) e++;
            var sentence = new List<string>();
            for (int i = a; i <= e; i++)
            {
                string w = (words[i] ?? "").Replace("<", "<noparse><</noparse>");
                sentence.Add(i == k && head >= 0 ? "<u>" + w + "</u>" : w);
            }
            return string.Join(" ", sentence);
        }

        // The card's guide strip shows while the guide speaks and the card stands at Half or Full on the screen (WP-123)
        public static bool StripShows(bool guideSpeaks, bool cardOnScreen) => guideSpeaks && cardOnScreen;

        // A word ends a sentence at . ! ? or an ellipsis, closing quotes and brackets allowed after
        public static bool Ends(string word)
        {
            if (string.IsNullOrEmpty(word)) return false;
            int i = word.Length - 1;
            while (i >= 0 && "\"”»)".IndexOf(word[i]) >= 0) i--;
            return i >= 0 && ".!?…".IndexOf(word[i]) >= 0;
        }

        public static float Progress(int stepIndex, int stepCount) =>
            stepCount <= 0 ? 0f : UnityEngine.Mathf.Clamp01((stepIndex + 1f) / stepCount);
    }
}
