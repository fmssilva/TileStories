using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The first open's language (Languages > 8.1 Opens in, a reference to App > 1.1 The visitor's defaults)
    public enum OpensIn
    {
        // The phone's language when the wall has it
        Phone,
        // The wall's fallback
        Fallback,
    }

    // A phone in the same language but another region (pt-BR on a pt-PT wall): Languages > 8.1 Another region
    public enum NearRegion
    {
        Use,
        Fallback,
    }

    // Why the phone shows the language it shows (the Lab's why: "picked", "phone", "phone, another region", "fallback", "no language")
    public enum LanguageWhy
    {
        Picked,
        Phone,
        PhoneOtherRegion,
        Fallback,
        NoLanguage,
    }

    // One of the wall's languages as the rule reads it: its code and its locale ("" = its code's default locale)
    public readonly struct LanguageOption
    {
        public readonly string Code;
        public readonly string Locale;

        public LanguageOption(string code, string locale = "")
        {
            Code = code ?? "";
            Locale = locale ?? "";
        }
    }

    // The resolved language: its code, its locale (the BCP-47 tag the voices, speech recognition, the AI and the numbers use), the
    // wall's fallback and why
    public readonly struct LanguagePick
    {
        public readonly string Lang;
        public readonly string Locale;
        public readonly string Fallback;
        public readonly LanguageWhy Why;

        public LanguagePick(string lang, string locale, string fallback, LanguageWhy why)
        {
            Lang = lang;
            Locale = locale;
            Fallback = fallback;
            Why = why;
        }
    }

    // Which language the phone shows (the Lab's services/language.js langResolve). Pure: every input is an argument.
    //   1. the visitor's pick, when the wall offers it;
    //   2. the phone's language (with Opens in = Phone, or when the visitor picked Phone): the wall's exact locale or code, then,
    //      with Another region = Use, the same language in another region;
    //   3. the wall's fallback, else its first language.
    // Replaces CardLanguageRule.Shown (PORT_MAP section 7). No module compares a language code to a literal: a word goes to the word
    // table, a locale comes from here, a grammar rule from a pack (LanguagePacks).
    public static class LanguageRule
    {
        // The visitor's follow pick: the phone's language, whatever Opens in says
        public const string FollowPhone = "phone";

        // The locales an author may add for each code, the first the default (the Lab's LANGPICK, codes and locales only; the names
        // are the Editor's Add list). Right-to-left languages stay out until the app supports right-to-left.
        public static readonly IReadOnlyList<KeyValuePair<string, string[]>> Catalog = new[]
        {
            Pair("en", "en-GB", "en-US", "en-IE", "en-AU"), Pair("pt", "pt-PT", "pt-BR"), Pair("fr", "fr-FR", "fr-BE", "fr-CA", "fr-CH"),
            Pair("es", "es-ES", "es-MX"), Pair("de", "de-DE", "de-AT", "de-CH"), Pair("it", "it-IT", "it-CH"), Pair("pt-BR", "pt-BR"),
            Pair("nl", "nl-NL", "nl-BE"), Pair("sv", "sv-SE"), Pair("da", "da-DK"), Pair("nb", "nb-NO"), Pair("fi", "fi-FI"),
            Pair("pl", "pl-PL"), Pair("cs", "cs-CZ"), Pair("hu", "hu-HU"), Pair("ro", "ro-RO"), Pair("el", "el-GR"), Pair("tr", "tr-TR"),
            Pair("ru", "ru-RU"), Pair("uk", "uk-UA"), Pair("hi", "hi-IN"), Pair("zh-Hans", "zh-CN", "zh-SG"),
            Pair("zh-Hant", "zh-TW", "zh-HK"), Pair("ja", "ja-JP"), Pair("ko", "ko-KR"), Pair("ca", "ca-ES"), Pair("gl", "gl-ES"),
            Pair("eu", "eu-ES"),
        };

        // A code's locales, its default first; a code the catalog lacks is its own locale
        public static IReadOnlyList<string> LocalesOf(string code)
        {
            foreach (var p in Catalog)
                if (p.Key == code) return p.Value.ToArray();
            return new[] { code ?? "" };
        }

        // A wall language's locale: its own, else its code's default
        public static string LocaleOf(LanguageOption language)
        {
            if (language.Code == "") return "";
            return language.Locale != "" ? language.Locale : LocalesOf(language.Code)[0];
        }

        // pick: the visitor's (a code, FollowPhone, or "" for no pick); phone: the phone's language as a BCP-47 tag ("pt-BR", "pt_PT")
        public static LanguagePick Resolve(string pick, IReadOnlyList<LanguageOption> languages, string fallback, OpensIn opensIn,
            NearRegion near, string phone)
        {
            var list = (languages ?? new LanguageOption[0]).Where(l => l.Code != "").ToList();
            LanguageOption? Find(string code) => list.Where(l => l.Code == code).Select(l => (LanguageOption?)l).FirstOrDefault();
            var fb = Find(fallback ?? "") ?? (list.Count > 0 ? list[0] : (LanguageOption?)null);
            LanguagePick Out(LanguageOption? l, LanguageWhy why) => new LanguagePick(
                l?.Code ?? "", l.HasValue ? LocaleOf(l.Value) : "", fb?.Code ?? "", l.HasValue ? why : LanguageWhy.NoLanguage);

            bool follow = pick == FollowPhone;
            if (!string.IsNullOrEmpty(pick) && !follow && Find(pick).HasValue) return Out(Find(pick), LanguageWhy.Picked);

            string ph = (phone ?? "").Replace('_', '-').ToLowerInvariant();
            if ((follow || opensIn != OpensIn.Fallback) && ph != "")
            {
                foreach (var l in list)
                    if (l.Code.ToLowerInvariant() == ph || LocaleOf(l).ToLowerInvariant() == ph) return Out(l, LanguageWhy.Phone);
                string bases = ph.Split('-')[0];
                if (near != NearRegion.Fallback)
                    foreach (var l in list)
                        if (l.Code.ToLowerInvariant().Split('-')[0] == bases || LocaleOf(l).ToLowerInvariant().Split('-')[0] == bases)
                            return Out(l, LanguageWhy.PhoneOtherRegion);
            }
            return Out(fb, LanguageWhy.Fallback);
        }

        private static KeyValuePair<string, string[]> Pair(string code, params string[] locales) =>
            new KeyValuePair<string, string[]>(code, locales);
    }
}
