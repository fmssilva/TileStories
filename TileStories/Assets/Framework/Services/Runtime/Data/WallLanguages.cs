using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // Languages & Terms > 8.1 Languages (the Lab's D.wall.langs): the wall's languages for every text, their locales, the fallback,
    // Opens in and Another region. Held at WallConfigData.langs, wall.json's `langs` (version 2; it moves with WallConfigData's
    // split, M3). Read through WallLanguageRule (Wall); the profile service hands LanguageRule.Resolve its plain values.
    [Serializable]
    public class WallLanguages
    {
        // Each language, in the wall's order (its first is the fallback when the fallback names none of them). A fresh record holds
        // the framework's two (a wall's file that holds the key replaces the whole list; a list equal to this one is not written)
        public List<WallLanguage> list = new List<WallLanguage>
        {
            new WallLanguage { code = "en", name = "English" },
            new WallLanguage { code = "pt", name = "Português (Portugal)" },
        };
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
        // Its own name, as the visitor reads it in the language list ("Português (Portugal)")
        public string name = "";
        // The BCP-47 tag the voices, speech recognition, the AI and the numbers use; "" = its code's default
        public string locale = "";
    }
}
