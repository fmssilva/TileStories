using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // The wall's eras (eras.json terms[]): the era a year falls in, the eras over a set of years, an era's span and
    // names, their problems. Lab origin: src/card/terms.js termEraOf (from inclusive, to exclusive, an open end has no bound).
    // Pure: the eras come in as data (TimeRule.Eras), dates are read by ParseDate (a year, "c. 1500", "today"; "" = open).
    public static class EraRule
    {
        // An era's span in years: From inclusive, To exclusive; null = open
        public readonly struct Span
        {
            public readonly double? From;
            public readonly double? To;

            public Span(double? from, double? to)
            {
                From = from;
                To = to;
            }

            public bool Holds(double year) => (From == null || year >= From.Value) && (To == null || year < To.Value);
        }

        // The eras among the wall's terms, in their order
        public static IReadOnlyList<TermEntry> Eras(IReadOnlyList<TermEntry> terms) =>
            (terms ?? new List<TermEntry>()).Where(t => t != null && t.kind == TermKinds.Era && !string.IsNullOrEmpty(t.key)).ToList();

        // The era with this key, null when none
        public static TermEntry Find(IReadOnlyList<TermEntry> eras, string key) =>
            string.IsNullOrEmpty(key) ? null : Eras(eras).FirstOrDefault(e => e.key == key);

        // The era's span; an end that does not read counts as open
        public static Span SpanOf(TermEntry era, int nowYear) => new Span(Bound(era?.from, nowYear), Bound(era?.to, nowYear));

        // The era a year falls in, null when none (Lab termEraOf)
        public static TermEntry Of(IReadOnlyList<TermEntry> eras, double year, int nowYear) =>
            double.IsNaN(year) || double.IsInfinity(year) ? null : Eras(eras).FirstOrDefault(e => SpanOf(e, nowYear).Holds(year));

        // The distinct eras over these years, in the eras' order
        public static List<TermEntry> OfYears(IReadOnlyList<TermEntry> eras, IEnumerable<double> years, int nowYear)
        {
            var hit = new HashSet<string>((years ?? new List<double>()).Select(y => Of(eras, y, nowYear)?.key).Where(k => k != null));
            return Eras(eras).Where(e => hit.Contains(e.key)).ToList();
        }

        // The era's name in a language
        public static string Name(TermEntry era, string language) => TimeWords.Ui(era?.name, language);

        // Its short form; the name when it has none
        public static string ShortName(TermEntry era, string language)
        {
            string s = TimeWords.Ui(era?.@short, language);
            return s != "" ? s : Name(era, language);
        }

        // The problems of the wall's eras, one line each (Editor text, ASCII): a key twice, a bound that does not read, an end not after
        // its start, a language without a name, two eras that share a year
        public static List<string> Problems(IReadOnlyList<TermEntry> terms, IReadOnlyList<string> languages, int nowYear)
        {
            var output = new List<string>();
            var eras = Eras(terms);
            var seen = new HashSet<string>();
            foreach (var e in eras)
            {
                string n = "Eras > " + Called(e, languages);
                if (!seen.Add(e.key)) output.Add(n + ": the key " + e.key + " is used twice");
                foreach (string l in languages ?? new List<string>())
                    if (TimeWords.Ui(e.name, l) == "") output.Add(n + ": no name in " + l);
                if (BadBound(e.from, nowYear)) output.Add(n + ": From does not read as a date (" + e.from + ")");
                if (BadBound(e.to, nowYear)) output.Add(n + ": To does not read as a date (" + e.to + ")");
                var span = SpanOf(e, nowYear);
                if (span.From != null && span.To != null && span.To.Value <= span.From.Value) output.Add(n + ": To is not after From");
            }
            for (int i = 0; i < eras.Count; i++)
                for (int j = i + 1; j < eras.Count; j++)
                    if (Overlap(SpanOf(eras[i], nowYear), SpanOf(eras[j], nowYear)))
                        output.Add("Eras > " + Called(eras[i], languages) + " and " + Called(eras[j], languages) + ": the two share years");
            return output;
        }

        // How a problem names an era: by its name in the first language (the key only while it has none)
        private static string Called(TermEntry e, IReadOnlyList<string> languages)
        {
            string called = Name(e, languages != null && languages.Count > 0 ? languages[0] : "en");
            return called != "" ? called : e.key;
        }

        private static double? Bound(string text, int nowYear) =>
            string.IsNullOrWhiteSpace(text) ? (double?)null : ParseDate.Read(text, nowYear)?.Lo;

        private static bool BadBound(string text, int nowYear) => !string.IsNullOrWhiteSpace(text) && ParseDate.Read(text, nowYear) == null;

        private static bool Overlap(Span a, Span b) =>
            (a.To == null || b.From == null || b.From.Value < a.To.Value) && (b.To == null || a.From == null || a.From.Value < b.To.Value);
    }
}
