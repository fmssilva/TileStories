using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Wall
{
    // The wall's languages (8.1, WallConfigData.langs, a WallLanguages record) as their readers ask them. Pure: the record is an
    // argument; Services' rules take the plain values this gives (LanguageRule.Resolve takes Options, the fallback, OpensIn, Near).
    public static class WallLanguageRule
    {
        // The codes, in the wall's order, blanks and repeats dropped (none when there is no record)
        public static List<string> Codes(WallLanguages langs)
        {
            var codes = new List<string>();
            if (langs?.list == null) return codes;
            foreach (var language in langs.list)
            {
                string code = language?.code?.Trim();
                if (!string.IsNullOrEmpty(code) && !codes.Contains(code)) codes.Add(code);
            }
            return codes;
        }

        // The languages as LanguageRule reads them: each code with its locale ("" = its code's default)
        public static List<LanguageOption> Options(WallLanguages langs) =>
            Codes(langs).Select(code => new LanguageOption(code, Find(langs, code)?.locale ?? "")).ToList();

        // A record of these codes, in order; a code the framework's record holds keeps its name there ("en" English), any other has
        // none yet (the Editor names it: LanguageNames)
        public static WallLanguages Of(params string[] codes) => Of((IEnumerable<string>)codes);

        public static WallLanguages Of(IEnumerable<string> codes)
        {
            var framework = new WallLanguages();
            var langs = new WallLanguages { list = new List<WallLanguage>() };
            foreach (string code in codes ?? Enumerable.Empty<string>())
            {
                string c = code?.Trim();
                if (string.IsNullOrEmpty(c) || langs.list.Any(l => l.code == c)) continue;
                langs.list.Add(new WallLanguage { code = c, name = Find(framework, c)?.name ?? "" });
            }
            return langs;
        }

        // A language's own name ("Português (Portugal)"), else its code in capitals ("ES")
        public static string NameOf(WallLanguages langs, string code)
        {
            string name = Find(langs, code)?.name;
            return string.IsNullOrWhiteSpace(name) ? (code ?? "").ToUpperInvariant() : name;
        }

        // The wall's fallback code: its own when it names one of the wall's languages, else the first ("" when there is none)
        public static string Fallback(WallLanguages langs)
        {
            var codes = Codes(langs);
            string own = langs?.fallback ?? "";
            return codes.Contains(own) ? own : codes.Count > 0 ? codes[0] : "";
        }

        // Opens in: the phone's language when the wall has it (the default), or the fallback
        public static Services.OpensIn OpensIn(WallLanguages langs) =>
            string.Equals(langs?.opens_in, "fallback", StringComparison.Ordinal) ? Services.OpensIn.Fallback : Services.OpensIn.Phone;

        // Another region: use the same language of another region (the default), or the fallback
        public static NearRegion Near(WallLanguages langs) =>
            string.Equals(langs?.near, "fallback", StringComparison.Ordinal) ? NearRegion.Fallback : NearRegion.Use;

        private static WallLanguage Find(WallLanguages langs, string code) =>
            langs?.list?.FirstOrDefault(l => l != null && l.code == code);
    }
}
