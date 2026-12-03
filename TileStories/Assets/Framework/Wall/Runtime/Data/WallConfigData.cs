// The wall's config root: every record of the wall assembled in one object
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Data
{
    [Serializable]
    public class WallConfigData
    {
        public string wall_id;
        public string wall_name;
        public int immersal_map_id;
        // The wall's languages (8.1 Languages): every text is authored in them; the first is the fallback
        public WallLanguages langs = new();

        // "circle" / "rounded_square" / "hexagon" / "diamond" / "star" / "none". A file without it loads the
        // framework default (MarkerVisualsParser.DefaultShape), the same in the Editor and at runtime.
        public string marker_shape = "circle";

        // "circle" / "rounded_square" / "hexagon" / "diamond" / "star" / "none".
        // Independent of marker_shape -- a wall can have a hexagon symbol with a
        // circle badge, or a badge with no background shape at all. Missing/absent
        // falls back to "circle", same as marker_shape's own default.
        public string badge_shape;

        // Outline (status ring) mode: "uniform" (one shared, developer-adjustable colour, see
        // outline_uniform_color_hex) / "same_hue" (category hue drained toward black) / "per_type"
        // (each outline level below carries its own colour) / "none". A file without it loads "none" (no
        // outline), so the Editor shows exactly what runs; an unrecognised value is also no outline.
        public string marker_outline_mode = "none";

        // The single ring colour used when marker_outline_mode is "uniform". Defaults to the
        // framework's original gold. Ignored in every other mode (same_hue derives its colour from
        // the category, per_type from each outline level's own color_hex).
        public string outline_uniform_color_hex = "#E3BD72";

        // Show the badge (second meaning axis) on markers that name a badge_category.
        public bool marker_use_badge;

        // Badge placement and size on the symbol (_2.2.2). Corner: "top_right" / "top_left" /
        // "bottom_right" / "bottom_left". Size is a fraction of the symbol diameter.
        public string badge_corner = "top_right";
        public float badge_size_ratio = 0.36f;

        // Outline ring size as a multiple of the symbol diameter (_2.2.3): larger = more gap.
        public float ring_size_ratio = 1.18f;

        // The icon drawn on the symbol and on the badge (_2.2.1): its colour (every marker) and the
        // symbol icon's diameter as a fraction of the symbol. Defaults = the framework's original look.
        public string icon_color_hex = "#F2ECD3";
        public float icon_size_ratio = 0.56f;

        // Text label gap and font size, both as a multiple of the symbol diameter (_2.2.1), same
        // proportional-sizing convention as ring_size_ratio/badge_size_ratio above: a ratio (not an
        // absolute distance/point size) means every hierarchy level's label sits and reads correctly
        // relative to THAT level's own marker size automatically, with no per-level override needed.
        public float label_gap_ratio = 0.075f;
        public float label_font_size_ratio = 0.25f;

        // Wall-default label font, a key into FontKeyLibrary (_2.0_Labels_And_Fonts_Design.md).
        // "liberation_sans" ships in the framework default library and always resolves.
        public string label_font_key = "liberation_sans";

        // Optional wall-local font library load path (Resources-relative, without extension),
        // same recipe as marker_icon_library_resources_path: when set, WallSession loads this
        // FontKeyLibrary and label_font_key (and any per-level override) is looked up there
        // instead of the framework default library.
        public string label_font_library_resources_path;

        // Dev-only "Add outline demo grid" (see OutlinePreviewSpawner): off by default, only honoured
        // in the Editor and development builds, same rule as effect_defaults.preview.
        public OutlinePreviewSettings outline_preview = new();
        // Dev-only "Add LOD demo field" (Editor Play Mode and development builds only): extra, generated
        // markers in front of the camera so every LOD / crowding / cluster / displacement setting can be
        // seen working. See DemoFieldSpawner. Never saved into pois, never searchable.
        public DemoFieldSettings demo_field = new();
        // Dev-only "Add displacement demo" (Editor Play Mode and development builds only): crowded groups of
        // generated markers on an empty stage, each beside a faded copy at its true place, so every
        // Displacement setting can be seen working. See DisplacementDemoSpawner. Never saved into pois.
        public DisplacementDemoSettings displacement_demo = new();

        // Ring spin speed in degrees per second for hierarchy levels with rotate_contour on.
        public float contour_spin_deg_per_s = 60f;

        // Optional wall-local icon library load path (Resources-relative, without
        // extension), e.g. "MarkerSymbols/LivingRoom_IconLibrary".
        // When set, WallSession loads this library at runtime and MarkerView uses
        // it for category/badge icon resolution instead of the prefab default.
        public string marker_icon_library_resources_path;

        // Optional, additive per-category colour/icon overrides. Any category not
        // listed here still falls through to CategoryPalette's deterministic hash
        // colour and KnownIcons lookup (section 7 Step 3) -- this list is a hand-picked
        // exception list, not a replacement taxonomy.
        public List<CategoryStyleEntry> category_styles = new();

        // Optional, additive badge taxonomy for a second semantic axis.
        // Each entry defines one selectable badge type (name/icon/color).
        public List<BadgeCategoryEntry> badge_categories = new();

        // Optional status-outline levels editable per wall.
        // Empty/missing -> runtime falls back to StatusRamp.Levels defaults.
        public List<OutlineLevelEntry> outline_levels = new();

        // Optional hierarchy levels editable per wall.
        // Empty/missing -> runtime falls back to MarkerHierarchyResolver.Fallback.
        public List<HierarchyLevelEntry> hierarchy_levels = new();

        public List<POIData> pois = new();

        // Optional wall-level effect parameter defaults. When present, these values
        // are passed to each marker's effect components at spawn time, overriding
        // the components' compiled-in [SerializeField] defaults. When absent/null,
        // effects fall back to their compiled-in defaults -- fully backward compatible
        // with configs authored before this field existed.
        public EffectDefaults effect_defaults;

        // Optional LOD settings. When absent, LODController uses defaults:
        // 3-tier bands (2m/7m/9999m, counts -1/15/5), hybrid density, frustum cull on.
                public LodSettings lod_settings = new();
        public ZoomSettings zoom_settings = new();

        // Optional marker/label displacement settings (spec _2.5 section 10). When
        // absent, MarkerOverlapResolver.ApplyDisplacement uses these compiled-in
        // defaults (label_only + fixed_axis, mirrors LodSettings' own default idiom).
        public DisplacementSettings displacement_settings = new();

        // Optional marker/label/badge/cluster orientation settings (spec _2.1 section 7).
        // Absent -> OrientationSettings' own field defaults: world_up vertical alignment,
        // always_facing_camera facing, every_frame updates.
        public OrientationSettings orientation_settings = new();

        // The Select, Filter & Search domain (_2.6): selection, search, filter, results, minimap
        // and voice settings, one sub-block each (SelectFilterSearchSettings.cs).
        public SelectFilterSearchSettings select_filter_search = new();

        // Keyword vocabulary of the search domain, next to the taxonomy tables whose rows carry
        // their own search_keywords:
        // - search_fields: developer-defined search axes ("architect", "period"); every POI gets
        //   one keyword list per axis (POIData.search_keyword_fields).
        // - synonym_groups: words that mean the same thing; a POI matching one member of a group
        //   also matches every other member (POISearchIndex.Build).
        public List<SearchFieldDefinition> search_fields = new();
        public List<SynonymGroup> synonym_groups = new();

        // The POI Detail Card domain (_3.1): the card container and the Block Library (CardConfigData.cs).
        // Each POI's own blocks live on POIData.card.
        public CardSettings card_settings = new();

        // The guide's own settings (guide.json, Editor tab 7): its voice set, the tour's defaults, the offers, Ask (GuideDocument.cs).
        // A place's own tour is POIData.tour.
        public GuideDocument guide = new();

        // The App tab's design picks (app/design.json, Editor 1.2): the start style, the knobs' cells, bright light, Reduce Motion's
        // transition, the UI cues (AppDesignSettings.cs, Services/Runtime/Data)
        public AppDesignSettings app_design = new();

        // Dev-only "Add search & filter demo" (Editor Play Mode and development builds only):
        // generated POIs on their own stage built to exercise every search / filter / selection
        // setting. See SearchDemoSpawner. Never saved into pois.
        public SearchDemoSettings search_demo = new();
    }
}
