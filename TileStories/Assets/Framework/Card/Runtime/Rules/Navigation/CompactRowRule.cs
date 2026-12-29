using System.Globalization;
using TileStories.Services;

namespace TileStories.Card
{
    // What the compact row says about a block, pure.
    // from the stack entry. Words: heading, else first words, else the kind's; the family icon and colour; meta: format and Reading Time.
    public static class CompactRowRule
    {
        public readonly struct Row
        {
            public readonly string Words;
            public readonly bool FromFirstWords;
            public readonly string IconKey;
            public readonly string ColorToken;
            public readonly string FormatWords;
            public readonly int Minutes;
            public readonly string Meta;

            public Row(string words, bool fromFirstWords, string iconKey, string colorToken, string formatWords, int minutes, string meta)
            {
                Words = words;
                FromFirstWords = fromFirstWords;
                IconKey = iconKey;
                ColorToken = colorToken;
                FormatWords = formatWords;
                Minutes = minutes;
                Meta = meta;
            }
        }

        public static Row Of(BlockStackBuilder.Entry entry, BlockRegistry registry, WordAt at, System.Func<string, string> words)
        {
            var kind = entry.Definition;
            if (kind == null) return new Row("", false, null, null, "", 0, "");
            string text = new BlockFieldReader(entry.Instance, at).Text(BlockKindDefinition.HeadingField);
            if (text.Length == 0 && kind.DefaultHeadingKey != null) text = Words(words, kind.DefaultHeadingKey);
            bool firstWords = false;
            if (text.Length == 0)
            {
                text = BlockSummaryRule.FirstWords(entry.Instance, kind, at);
                firstWords = text.Length > 0;
            }
            if (text.Length == 0) text = Words(words, kind.LabelKey);

            FamilyDefinition family = null;
            registry?.TryGetFamily(kind.Family, out family);
            string format = Words(words, CardNavModel.FormatLabelKey(kind.Format));
            int minutes = ReadingTimeRule.Minutes(kind, entry.Instance, at);
            string meta = format;
            if (minutes > 0)
            {
                string time = string.Format(CultureInfo.InvariantCulture, Words(words, CardStrings.Keys.NavContentsMinutes), minutes);
                meta = format.Length > 0 ? string.Format(CultureInfo.InvariantCulture, Words(words, CardStrings.Keys.CompactMeta), format, time) : time;
            }
            return new Row(text, firstWords, family?.IconKey, family?.ColorToken, format, minutes, meta);
        }

        private static string Words(System.Func<string, string> words, string key) =>
            key != null && words != null ? words(key) ?? "" : "";
    }
}
