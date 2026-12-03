using System.Collections.Generic;

namespace TileStories.Editor
{
    // Each language an author may add, by its own name (the Lab's services/language.js LANGPICK names; its codes and locales are
    // LanguageRule.Catalog). Editor only: the migration of a wall's codes (wall 1 -> 2) and 8.1's Add name a new language with it;
    // a running app reads the name the wall's record holds.
    public static class LanguageNames
    {
        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            ["en"] = "English", ["pt"] = "Português (Portugal)", ["fr"] = "Français", ["es"] = "Español", ["de"] = "Deutsch",
            ["it"] = "Italiano", ["pt-BR"] = "Português (Brasil)", ["nl"] = "Nederlands", ["sv"] = "Svenska", ["da"] = "Dansk",
            ["nb"] = "Norsk bokmål", ["fi"] = "Suomi", ["pl"] = "Polski", ["cs"] = "Čeština", ["hu"] = "Magyar", ["ro"] = "Română",
            ["el"] = "Ελληνικά", ["tr"] = "Türkçe", ["ru"] = "Русский", ["uk"] = "Українська", ["hi"] = "हिन्दी",
            ["zh-Hans"] = "中文（简体）", ["zh-Hant"] = "中文（繁體）", ["ja"] = "日本語", ["ko"] = "한국어", ["ca"] = "Català",
            ["gl"] = "Galego", ["eu"] = "Euskara",
        };

        // How many the list holds (the Lab's 28)
        public static int Count => Names.Count;

        // A code's own name; "" for a code the list lacks (the visitor then reads the code in capitals: WallLanguageRule.NameOf)
        public static string Of(string code) => code != null && Names.TryGetValue(code, out var name) ? name : "";
    }
}
