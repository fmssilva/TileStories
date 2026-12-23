// The wall's data files: each WallConfigData path's one home.
// A node file's key (WallDataKey: file key <- model path), a place file, or the developer switches (Editor state, never wall data).
// Rows are Wall's document families (WallRegistrations); WallDataFileMapTests walks the model to prove every path has a home.
using System.Collections.Generic;

namespace TileStories.Wall
{
    public readonly struct WallDataKey
    {
        public readonly string FileKey;
        public readonly string ModelPath;

        public WallDataKey(string fileKey, string modelPath)
        {
            FileKey = fileKey;
            ModelPath = modelPath;
        }
    }

    public sealed class WallDataNodeFile
    {
        public readonly string Path;
        public readonly string Family;
        public readonly IReadOnlyList<WallDataKey> Keys;

        public WallDataNodeFile(string path, string family, params WallDataKey[] keys)
        {
            Path = path;
            Family = family;
            Keys = keys;
        }
    }

    public static class WallDataFileMap
    {
        public const string PlacesFolder = "places";
        public const string PlaceFamily = "place";
        public const string PlacesPath = "pois";
        public const string PlaceOrderKey = "place_order";
        public const string WallFile = "wall.json";

        public static readonly IReadOnlyList<WallDataNodeFile> NodeFiles = new[]
        {
            new WallDataNodeFile(WallFile, "wall",
                K("wall_id"), K("wall_name"), K("immersal_map_id"),
                K("langs"), K("plane"), K("standing"),
                new WallDataKey("media_resources_path", "card_settings.media_resources_path"),
                new WallDataKey("default_media_library_resources_path", "card_settings.default_media_library_resources_path")),
            new WallDataNodeFile("markers.json", "markers",
                K("marker_shape"), K("badge_shape"), K("marker_outline_mode"), K("outline_uniform_color_hex"), K("marker_use_badge"),
                K("badge_corner"), K("badge_size_ratio"), K("ring_size_ratio"), K("icon_color_hex"), K("icon_size_ratio"),
                K("label_gap_ratio"), K("label_font_size_ratio"), K("label_font_key"),
                K("contour_spin_deg_per_s"), K("category_styles"), K("badge_categories"),
                K("outline_levels"), K("hierarchy_levels"), K("effect_defaults"), K("lod_settings"), K("zoom_settings"),
                K("displacement_settings"), K("orientation_settings"), K("select_filter_search"), K("search_fields"), K("time_markers")),
            new WallDataNodeFile("card.json", "card",
                C("enabled"), C("container"), C("navigation"), C("components"), C("sections"), C("on_the_wall"), C("dock")),
            new WallDataNodeFile("card-library.json", "card-library", C("kinds"), C("block_templates")),
            new WallDataNodeFile("terms.json", "terms", C("glossary"), K("synonym_groups")),
            new WallDataNodeFile("words/card.json", "words", C("strings")),
            new WallDataNodeFile("guide.json", "guide", G("voice"), G("speech"), G("tour"), G("focus"), G("offers"), G("ask"), G("game_ask"), G("mascot"), G("azu"), G("intro_sets")),
        };

        public static readonly IReadOnlyList<string> DeveloperSwitchPaths = new[]
        {
            "outline_preview", "dev_places_enabled", "demo_field", "displacement_demo", "search_demo", "effect_defaults.preview",
            "orientation_settings.edit_mode_preview_enabled", "card_settings.demo_card",
        };

        public const string DeveloperSwitchesFamily = "dev";

        public static string PlaceFile(string placeId) => PlacesFolder + "/" + placeId + ".json";

        private static WallDataKey K(string key) => new WallDataKey(key, key);

        private static WallDataKey C(string key) => new WallDataKey(key, "card_settings." + key);

        private static WallDataKey G(string key) => new WallDataKey(key, "guide." + key);
    }
}
