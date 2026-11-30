using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // One line of the credits page: a credit the visitor can meet, once, with the records it credits (the Lab's mediaCredits
    // {credit, names, ids})
    public sealed class MediaCreditLine
    {
        public readonly List<ScopeCell> Credit;
        public readonly List<string> Names = new List<string>();
        public readonly List<string> Ids = new List<string>();

        public MediaCreditLine(List<ScopeCell> credit)
        {
            Credit = credit;
        }
    }

    // The credit rules (the Lab's core/media.js mediaCredit, mediaWordBlank, mediaCredits; EditorIndex
    // library.labels-credits-and-partners.the-credits-page-s-contents, Settings > Help and about > About): every reader on the phone
    // (the Media frame, the gallery, the viewer, How we know) takes a record's credit here, never a block of its own. Pure.
    public static class MediaCreditRule
    {
        // A record's credit in the visitor's language; "" for none or a blank one. No other language stands in (call 37 b, as every word)
        public static string Credit(MediaRecord r, string lang) => r?.credit == null ? "" : WordCellRule.For(r.credit, lang, "", "");

        // A word with no text in any language (a completeness check over every cell: never a reader)
        public static bool Blank(IReadOnlyList<ScopeCell> word) => word == null || word.All(c => c == null || string.IsNullOrWhiteSpace(c.value));

        // The credits page: each credit once, in the records' order, for every approved record in a pack with a credit (a Draft plays for
        // no visitor; a stand-in is in no pack). Two credits are one when every language reads the same (the cells' order aside)
        public static List<MediaCreditLine> Credits(IEnumerable<MediaRecord> records)
        {
            var lines = new List<MediaCreditLine>();
            var byWords = new Dictionary<string, MediaCreditLine>();
            foreach (var r in records ?? new MediaRecord[0])
            {
                if (r == null || r.tier == MediaVocabulary.TierNone || r.review != MediaVocabulary.Approved || Blank(r.credit)) continue;
                string k = Signature(r.credit);
                if (!byWords.TryGetValue(k, out var line))
                {
                    line = new MediaCreditLine(r.credit);
                    byWords[k] = line;
                    lines.Add(line);
                }
                line.Names.Add(r.name);
                line.Ids.Add(r.id);
            }
            return lines;
        }

        private static string Signature(IReadOnlyList<ScopeCell> word) => string.Join("\n", word
            .Where(c => c != null && !string.IsNullOrEmpty(c.value)).Select(c => c.key + "\t" + c.value).OrderBy(s => s, System.StringComparer.Ordinal));
    }
}
