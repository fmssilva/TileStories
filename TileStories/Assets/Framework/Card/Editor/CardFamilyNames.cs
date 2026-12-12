using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // A card family's name as the Editor says it: its visitor label in the wall's first language. One reader for the navigation tables and
    // the dock heights (4.3); a family with no words is named by its key
    public static class CardFamilyNames
    {
        // The family's visitor label in the wall's first language (the wall's own wording first), "" when no table names it -- what a
        // message names a family by
        public static string Words(WallConfigData config, FamilyDefinition family)
        {
            if (string.IsNullOrEmpty(family.LabelKey)) return "";
            var languages = WallLanguageRule.Codes(config.langs);
            string language = languages != null && languages.Count > 0 ? languages[0] : "en";
            // - the wall's own wording of the label wins, exactly as the card shows it; a family with no words in the wall's first
            //   language is named in English (an Editor message, never a visitor's text)
            var words = TileStories.AppShell.AppWordsHost.Framework.WithWall(config.card_settings?.strings);
            if (!words.Has(family.LabelKey)) return "";
            string label = words.Get(family.LabelKey, language, "");
            return label != "" ? label : words.Get(family.LabelKey, "en", "");
        }

        // The words, or the key when there are none
        public static string Name(WallConfigData config, FamilyDefinition family)
        {
            string words = Words(config, family);
            return words != "" ? words : family.Key;
        }
    }
}
