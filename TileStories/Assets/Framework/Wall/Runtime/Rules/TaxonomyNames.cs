using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // What a visitor reads for a taxonomy key a POI stores: the row's name (category / badge / outline label, a
    // hierarchy level's name), or the key itself when the row has no name or no row matches. Every row keeps a
    // generated key apart from its name, so display text is ALWAYS looked up here, never read from the key. Pure.
    // A name in cells (category, badge, status) reads one language's cell: the visitor's (PlaceText.Visitor) or the one asked; the
    // author's view (no language) its first cell with words.
    public static class TaxonomyNames
    {
        // The category's name for the visitor, else the key
        public static string Category(WallConfigData config, string key) => Category(config, key, PlaceText.Visitor.Lang);

        // The category's name in `language`, else the key
        public static string Category(WallConfigData config, string key, string language) =>
            NameOr(config?.category_styles?.Find(e => e != null && e.key == key)?.label, key, language);

        // The badge's name for the visitor, else the key
        public static string Badge(WallConfigData config, string key) =>
            NameOr(config?.badge_categories?.Find(e => e != null && e.key == key)?.label, key, PlaceText.Visitor.Lang);

        // The status's name for the visitor, else the key
        public static string Status(WallConfigData config, string key) =>
            NameOr(config?.outline_levels?.Find(e => e != null && e.key == key)?.label, key, PlaceText.Visitor.Lang);

        // A row's name in cells at a language ("" = the author's view: the first with words), or its key when that cell is blank
        public static string NameOr(IReadOnlyList<ScopeCell> name, string key, string language) =>
            NameOr(string.IsNullOrEmpty(language) ? WordAt.Author.Of(name) : WordAt.OwnCell(name, language), key);

        // A row's name in cells as the Editor reads it ("en", else the first with words), or its key
        public static string EditorNameOr(IReadOnlyList<ScopeCell> name, string key) => NameOr(PlaceText.Editor(name), key);

        public static string Level(WallConfigData config, string key) =>
            NameOr(config?.hierarchy_levels?.Find(e => e != null && e.key == key)?.level_name, key);

        // A row's own name, or its key when the name is blank
        public static string NameOr(string name, string key) => string.IsNullOrWhiteSpace(name) ? key : name;
    }
}
