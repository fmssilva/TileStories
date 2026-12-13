using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // The context -> the guide panel's suggested questions (DC-46, DC-47, DC-49): at most `count` (0-3), each once, in the order the block
    // in view (its own "Questions about it") -> the section's other blocks -> the place (its guide script's) -> the generic ones (the app's
    // guide.json ask.generic_asks, else the framework's two words). A cell empty for the visitor's language and audience is skipped, so a
    // poor place (no questions of its own) still gets the two generic ones. A question the visitor already asked (`asked`, the chat's) is
    // never offered again: the chat's follow-ups are new ones (DC-41, LY2 s04). Pure.
    public static class SuggestedAsksRule
    {
        public const string GenericKey1 = "ask_generic_1", GenericKey2 = "ask_generic_2";

        // Where one question came from (the tests read it; the panel shows only the words)
        public enum From { Block, Section, Place, Generic }

        public readonly struct Ask
        {
            public readonly string Words;
            public readonly From Source;
            public Ask(string words, From source) { Words = words; Source = source; }
            public override string ToString() => Source + ": " + Words;
        }

        // `frameworkGeneric`: the framework's own generic questions in the visitor's language (the words GenericKey1, GenericKey2), used
        // when the app lists none of its own
        public static List<Ask> For(AskContext context, POIData place, IReadOnlyList<GuideAsk> appGeneric, IReadOnlyList<string> frameworkGeneric, int count,
            IEnumerable<string> asked = null)
        {
            var already = new HashSet<string>(asked ?? Enumerable.Empty<string>());
            var shown = new List<Ask>();
            int max = Math.Max(0, Math.Min(AskOptions.MostQuestions, count));
            if (max == 0) return shown;
            string lang = context?.Language ?? "", audience = context?.Audience ?? "";
            var blocks = place?.card?.blocks ?? new List<BlockInstanceData>();

            void Take(IEnumerable<GuideAsk> asks, From from)
            {
                foreach (var a in asks ?? Enumerable.Empty<GuideAsk>())
                {
                    if (shown.Count >= max) return;
                    string words = WordCellRule.For(a?.text, lang, audience);
                    if (words != "" && !already.Contains(words) && !shown.Any(s => s.Words == words)) shown.Add(new Ask(words, from));
                }
            }

            string block = context?.Block ?? "";
            if (block != "") Take(blocks.FirstOrDefault(b => b != null && b.key == block)?.asks, From.Block);
            foreach (string other in context?.SectionBlocks ?? new List<string>())
                if (other != block) Take(blocks.FirstOrDefault(b => b != null && b.key == other)?.asks, From.Section);
            Take(place?.tour?.asks, From.Place);
            if (appGeneric != null && appGeneric.Count > 0) Take(appGeneric, From.Generic);
            else
                foreach (string words in frameworkGeneric ?? Array.Empty<string>())
                    if (shown.Count < max && !string.IsNullOrWhiteSpace(words) && !already.Contains(words) && !shown.Any(s => s.Words == words))
                        shown.Add(new Ask(words, From.Generic));
            return shown;
        }
    }
}
