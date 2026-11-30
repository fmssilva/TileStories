using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // Languages & Terms > 8.1 Languages (the Lab's D.wall.langs; config.json's CardSettings.languages plus the proposed locales,
    // opens_in and near_region): the wall's languages for every text. Held by wall.json in place of today's languages: [code]
    // (README question 4). The host passes it to LanguageRule.Resolve; no rule reads this record.
    [Serializable]
    public class WallLanguages
    {
        // Each language, in the wall's order (its first is the fallback when the fallback names none of them)
        public List<WallLanguage> list = new List<WallLanguage>();
        // The language the phone opens in when the visitor's is not one of the wall's. Never a word's stand-in: an empty word shows
        // nothing (call 37 b)
        public string fallback = "";
        // The first open: "phone" (the phone's language when the wall has it) | "fallback" (App > 1.1 The visitor's defaults > Language)
        public string opens_in = "phone";
        // A phone in the same language but another region (pt-BR, the wall pt-PT): "use" | "fallback"
        public string near = "use";
    }

    [Serializable]
    public class WallLanguage
    {
        // A language code of LanguageRule.Catalog ("en", "pt", "pt-BR", "zh-Hans")
        public string code = "";
        // Its own name, as the visitor reads it in the language list ("Portugues (Portugal)")
        public string name = "";
        // The BCP-47 tag the voices, speech recognition, the AI and the numbers use; "" = its code's default
        public string locale = "";
    }
}
