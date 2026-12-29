// The card's chapters, pure: runs of one family, each one glass sheet.
// A run shows while a block of it shows; its opener unless bare, continuing its family, or holding none of its own blocks.
// A shown run lies over the one before unless either is bare or it continues it; the opener's meta: blocks and minutes.
using System.Collections.Generic;
using System.Globalization;
using TileStories.Services;

namespace TileStories.Card
{
    public static class SectionSheetRule
    {
        public readonly struct Run
        {
            public readonly string Family;
            public readonly int Start;
            public readonly int Count;
            public readonly bool Bare;

            public Run(string family, int start, int count, bool bare)
            {
                Family = family;
                Start = start;
                Count = count;
                Bare = bare;
            }
        }

        public readonly struct Look
        {
            public readonly bool Shown;
            public readonly bool Opener;
            public readonly bool Overlaps;
            public readonly bool Continues;

            public Look(bool shown, bool opener, bool overlaps, bool continues)
            {
                Shown = shown;
                Opener = opener;
                Overlaps = overlaps;
                Continues = continues;
            }
        }

        public static List<Run> Runs(IReadOnlyList<string> families, System.Func<string, bool> opensSection)
        {
            var runs = new List<Run>();
            int start = 0;
            for (int i = 1; i <= families.Count; i++)
            {
                if (i < families.Count && families[i] == families[start]) continue;
                string family = families[start];
                runs.Add(new Run(family, start, i - start, !(opensSection?.Invoke(family) ?? true)));
                start = i;
            }
            return runs;
        }

        public static Look[] Looks(IReadOnlyList<Run> runs, IReadOnlyList<bool> shown, IReadOnlyList<bool> owned = null)
        {
            var looks = new Look[runs.Count];
            int previous = -1;
            for (int i = 0; i < runs.Count; i++)
            {
                if (!shown[i])
                {
                    looks[i] = new Look(false, false, false, false);
                    continue;
                }
                bool continues = previous >= 0 && runs[previous].Family == runs[i].Family;
                bool overlaps = previous >= 0 && !continues && !runs[i].Bare && !runs[previous].Bare;
                looks[i] = new Look(true, !runs[i].Bare && !continues && (owned == null || owned[i]), overlaps, continues);
                previous = i;
            }
            return looks;
        }

        public static string Meta(int blocks, int minutes, System.Func<string, string> words)
        {
            string count = string.Format(CultureInfo.InvariantCulture,
                Words(words, blocks == 1 ? CardStrings.Keys.SectionOpenerBlock : CardStrings.Keys.SectionOpenerBlocks), blocks);
            if (minutes <= 0) return count;
            string time = string.Format(CultureInfo.InvariantCulture, Words(words, CardStrings.Keys.NavContentsMinutes), minutes);
            return string.Format(CultureInfo.InvariantCulture, Words(words, CardStrings.Keys.CompactMeta), count, time);
        }

        public static string InkOf(string colorToken) => colorToken + "-ink";
        public static string GlassOf(string colorToken) => colorToken + "-glass";
        public static string LightOf(string colorToken) => colorToken + "-light";
        public static string Light2Of(string colorToken) => colorToken + "-light-2";
        public static string SweepOf(string colorToken) => colorToken + "-sweep";

        private static string Words(System.Func<string, string> words, string key) => words?.Invoke(key) ?? "";
    }
}
