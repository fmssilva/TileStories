using System.Collections.Generic;

namespace TileStories.Wall
{
    // One key of a node file and the WallConfigData path it holds ("languages" <- "card_settings.languages")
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

    // A key an older wall holds in `File` whose value now lives at ModelPath, in another file
    public readonly struct WallDataMovedKey
    {
        public readonly string File;
        public readonly string FileKey;
        public readonly string ModelPath;

        public WallDataMovedKey(string file, string fileKey, string modelPath)
        {
            File = file;
            FileKey = fileKey;
            ModelPath = modelPath;
        }
    }

    // One node file of Apps/<Wall>/Data/: its path, its family and its keys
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

    // The ONE table of the wall's data files (`_6.3_M1_Data_Kit/files.md`, the C# twin of livingroom_split.py's NODE_FILES,
    // EDITOR_STATE and PLACE_ORDER_KEY): every WallConfigData path has exactly one home -- a node file's key, a place file, or the
    // developer switches, which are Editor state and never wall data. WallDataFileMapTests walks the model to prove it.
    // The table's rows are Wall's document families (WallRegistrations): their versions and "which family owns this file" live there.
    public static class WallDataFileMap
    {
        public const string PlacesFolder = "places";
        public const string PlaceFamily = "place";
        public const string PlacesPath = "pois";
        public const string PlaceOrderKey = "place_order";
        public const string WallFile = "wall.json";
        // The App tab's design picks (Editor 1.2), while one app is one wall (_6.0 S3 "app/")
        public const string AppDesignFile = "app/design.json";
        public const string AppDesignFamily = "app.design";

        public static readonly IReadOnlyList<WallDataNodeFile> NodeFiles = new[]
        {
            new WallDataNodeFile(WallFile, "wall",
                K("wall_id"), K("wall_name"), K("immersal_map_id"),
                new WallDataKey("languages", "card_settings.languages"),
                new WallDataKey("media_resources_path", "card_settings.media_resources_path"),
                new WallDataKey("default_media_library_resources_path", "card_settings.default_media_library_resources_path")),
            new WallDataNodeFile("markers.json", "markers",
                K("marker_shape"), K("badge_shape"), K("marker_outline_mode"), K("outline_uniform_color_hex"), K("marker_use_badge"),
                K("badge_corner"), K("badge_size_ratio"), K("ring_size_ratio"), K("icon_color_hex"), K("icon_size_ratio"),
                K("label_gap_ratio"), K("label_font_size_ratio"), K("label_font_key"), K("label_font_library_resources_path"),
                K("contour_spin_deg_per_s"), K("marker_icon_library_resources_path"), K("category_styles"), K("badge_categories"),
                K("outline_levels"), K("hierarchy_levels"), K("effect_defaults"), K("lod_settings"), K("zoom_settings"),
                K("displacement_settings"), K("orientation_settings"), K("select_filter_search"), K("search_fields")),
            new WallDataNodeFile("card.json", "card",
                C("enabled"), C("container"), C("navigation"), C("components"), C("sections"), C("locate")),
            new WallDataNodeFile("card-library.json", "card-library", C("kinds"), C("block_templates")),
            new WallDataNodeFile("terms.json", "terms", C("glossary"), K("synonym_groups")),
            new WallDataNodeFile("words/card.json", "words", C("strings")),
            new WallDataNodeFile("guide.json", "guide", G("voice"), G("tour"), G("offers"), G("ask"), G("game_ask"), G("intro_sets")),
            new WallDataNodeFile(AppDesignFile, AppDesignFamily, A("theme"), A("bright_light"), A("motion_reduced"), A("cues")),
        };

        // Keys that moved to another file: still read where an older wall holds them, written only at their new home (so the next
        // Save moves the value). The new home's own value wins when both are there.
        public static readonly IReadOnlyList<WallDataMovedKey> MovedKeys = new[]
        {
            // - the mode a visitor starts on: the card's Default Mode became the theme's start mode
            new WallDataMovedKey("card.json", "default_mode", "app_design.theme.mode"),
        };

        // The developer switches: Editor state (EDITOR_INDEX 5.8), never in a wall's data or a build
        public static readonly IReadOnlyList<string> DeveloperSwitchPaths = new[]
        {
            "outline_preview", "demo_field", "displacement_demo", "search_demo", "effect_defaults.preview",
            "orientation_settings.edit_mode_preview_enabled", "card_settings.demo_card", "card_settings.preview_language",
        };

        // The developer switches' family name (Editor state, never a file)
        public const string DeveloperSwitchesFamily = "dev";

        // A place's file path from the data folder
        public static string PlaceFile(string placeId) => PlacesFolder + "/" + placeId + ".json";

        // A key whose file key is its model path
        private static WallDataKey K(string key) => new WallDataKey(key, key);

        // A card_settings key under its own name
        private static WallDataKey C(string key) => new WallDataKey(key, "card_settings." + key);

        // A guide key under its own name
        private static WallDataKey G(string key) => new WallDataKey(key, "guide." + key);

        // An app design key under its own name
        private static WallDataKey A(string key) => new WallDataKey(key, "app_design." + key);
    }
}
