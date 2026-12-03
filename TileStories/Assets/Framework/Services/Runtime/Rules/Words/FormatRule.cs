using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TileStories.Services
{
    // Numbers and lists in the language's own form (the Lab's fmtNum and fmtList; merge plan call 13: always, no Editor row)
    public static class FormatRule
    {
        // A number in a locale's form, at most `decimals` decimals ("1,5" in pt-PT, "1.5" in en-GB); a locale .NET does not know
        // gives the invariant form
        public static string Number(double n, string locale, int decimals = 2)
        {
            string format = "#,##0" + (decimals > 0 ? "." + new string('#', decimals) : "");
            try
            {
                return n.ToString(format, CultureInfo.GetCultureInfo(locale ?? ""));
            }
            catch (CultureNotFoundException)
            {
                return n.ToString(format, CultureInfo.InvariantCulture);
            }
        }

        // A list "A, B and C": `and` is the language's own word (the tour's authored word where it has the language, else the word
        // table's); serial: the comma before the last item (LanguagePacks list.serial). With no "and" word the items are joined by
        // commas (the Lab's path where Intl.ListFormat is missing; Unity has no Intl, so the caller passes the word table's word)
        public static string List(IEnumerable<string> items, string and, bool serial)
        {
            var list = (items ?? new string[0]).Select(i => i ?? "").ToList();
            if (list.Count < 2) return string.Concat(list);
            string word = (and ?? "").Trim();
            if (word == "") return string.Join(", ", list);
            return string.Join(", ", list.Take(list.Count - 1)) + (list.Count > 2 && serial ? ", " : " ") + word + " " + list[list.Count - 1];
        }
    }
}
