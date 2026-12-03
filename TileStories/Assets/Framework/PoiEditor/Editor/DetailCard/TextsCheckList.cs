using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Editor
{
    // What 8.3 Texts check lists (read-only): per language, how many of the interface's words have their text; then every word
    // with no text, named by where it lives, never by its key: "Card › Close button · PT" (the domain; the index part's name when
    // the word's owner is an index part, else where it shows, cut short; the language; the audience when the word has one per
    // audience). Words that share a line (the same element, language and audience) are one line with their count.
    // Built from the composed table (the wall's wording over the framework's word files) by WordCoverageRule.
    public sealed class TextsCheckList
    {
        public const int WhereMax = 56;
        public const string Sep = " › ", Dot = " · ", Cut = "...";
        // A wall's own word has no domain: it is the wall's
        public const string WallOwner = "This wall";

        // "EN · words 1820 of 1823"
        public readonly List<string> Counts = new List<string>();
        // One missing-word line in its parts: where it lives ("Card"), the element, and its end (" · PT", " · PT · Fun", with the
        // words' count when it stands for several): a narrow row cuts the element, never the end
        public readonly struct Line
        {
            public readonly string Place, Element, End;

            public Line(string place, string element, string end)
            {
                Place = place;
                Element = element;
                End = end;
            }

            public string Text => Place + Sep + Element + End;
        }

        // "Card › Close button · PT", in the domains' order, then the elements', then the languages'
        public readonly List<string> Missing = new List<string>();
        public readonly List<Line> Lines = new List<Line>();
        // How many word cells are missing in all (a line may stand for several)
        public int MissingCells;

        public static TextsCheckList Of(WordTable table, IReadOnlyList<string> languages, IReadOnlyList<string> audiences, Func<string, string> partName)
        {
            var list = new TextsCheckList();
            languages = languages ?? Array.Empty<string>();
            audiences = audiences ?? Array.Empty<string>();
            var words = table.Composed(languages, audiences);
            var counts = WordCoverageRule.Counts(words, languages, audiences);
            foreach (string lang in languages)
                list.Counts.Add(lang.ToUpperInvariant() + Dot + "words " + counts[lang].Have + " of " + counts[lang].All);

            var missing = WordCoverageRule.Missing(words, languages, audiences);
            list.MissingCells = missing.Count;
            var lines = new List<(string Domain, string Line, Line Parts)>();
            var seen = new Dictionary<string, int>();
            foreach (var m in missing)
            {
                var source = table.Entry(m.Key);
                string domain = source.Domain != "" ? source.Domain : WallOwner;
                string element = partName != null ? partName(source.Owner) : null;
                if (string.IsNullOrEmpty(element)) element = Short(source.Where);
                if (element == "") element = "a word with no note";
            string end = Dot + m.Lang.ToUpperInvariant() + (m.Audience != "" ? Dot + AudienceName(table, m.Audience) : "");
                string line = domain + Sep + element + end;
                if (seen.TryGetValue(line, out int n)) { seen[line] = n + 1; continue; }
                seen[line] = 1;
                lines.Add((domain, line, new Line(domain, element, end)));
            }
            foreach (var l in lines.OrderBy(l => l.Domain == WallOwner ? 0 : 1).ThenBy(l => l.Domain, StringComparer.Ordinal))
            {
                var parts = seen[l.Line] > 1 ? new Line(l.Parts.Place, l.Parts.Element, l.Parts.End + Dot + seen[l.Line] + " words") : l.Parts;
                list.Lines.Add(parts);
                list.Missing.Add(parts.Text);
            }
            return list;
        }

        // An audience's name: the framework's English word aud_<id> (the Editor's language), else its id with a capital
        public static string AudienceName(WordTable table, string audience)
        {
            string word = table.Has("aud_" + audience) ? table.Get("aud_" + audience, "en", audience) : "";
            return word != "" ? word : audience.Length > 0 ? char.ToUpperInvariant(audience[0]) + audience.Substring(1) : "";
        }

        // A where-note on one line, cut at a word's end with an ellipsis when it is long
        public static string Short(string where, int max = WhereMax)
        {
            string text = string.Join(" ", (where ?? "").Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
            if (text.EndsWith(Cut, StringComparison.Ordinal)) text = text.Substring(0, text.Length - Cut.Length);
            else if (text.Length <= max) return text.TrimEnd('.');
            if (text.Length <= max) return text + Cut;
            int cut = text.LastIndexOf(' ', max);
            return text.Substring(0, cut > max / 2 ? cut : max).TrimEnd(' ', ',', ';', ':', '.', '(') + Cut;
        }

        // The line as it fits a width: the element cut shorter, word by word, until `fits` says the whole line does (its end kept)
        public static string Fit(Line line, Func<string, bool> fits, int min = 12)
        {
            string text = line.Text;
            for (int max = line.Element.Length - 1; max >= min && !fits(text); max = Math.Min(max - 1, text.Length - line.Place.Length - Sep.Length - line.End.Length - Cut.Length - 1))
                text = line.Place + Sep + Short(line.Element, max) + line.End;
            return text;
        }
    }
}
