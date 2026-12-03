// Marker look records: category, badge, outline and hierarchy level entries
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Data
{
    [Serializable]
    public class CategoryStyleEntry
    {
        // Generated stable key (category_N, never shown), stored in POIData.category.
        public string key;

        // The category's name: typed in the editor's Category table, read by visitors (detail card, results,
        // filter chips, search, suggestions). Blank -> the key is shown.
        [VisitorText] public string label;

        // The category's name in another card language (Category Names Per Language, under the Category table): the card
        // reads the visitor's language here, else `label` (TaxonomyNames.Category with a language); one cell per language (key "<lang>")
        [Scoped(ScopeKind.Ui)]
        public List<ScopeCell> label_by_language = new();

        // "#RRGGBB". Empty/omitted -> this category keeps the hash-generated colour.
        public string color_hex;

        // Matches an entry key in IconLibrary.asset. Empty/omitted -> no icon
        // (colour-only circle), same as any other unlisted category.
        public string icon_key;

        // Free-text note shown in the authoring tool's details popup. Not read by
        // runtime -- purely authoring metadata for this wall's taxonomy.
        [AuthorOnly("a row note for the author (the Details popup); no runtime code reads it")]
        public string details;

        // Taxonomy-level search keywords: every POI with this category is
        // automatically indexed with these terms at build time, so the wall
        // author only enters them once per category instead of per-POI.
        public List<string> search_keywords = new();
    }

    [Serializable]
    public class BadgeCategoryEntry
    {
        // Stable key stored in POIData.badge_category.
        public string key;

        // The badge's name: the editor's dropdowns, and the visitor's filter chips and search (TaxonomyNames.Badge)
        [VisitorText] public string label;

        // Optional "#RRGGBB" tint for badge background.
        public string color_hex;

        // Icon key from IconLibrary.asset.
        public string icon_key;

        // Free-text note shown in the authoring tool's details popup. Not read by
        // runtime -- purely authoring metadata for this wall's taxonomy.
        [AuthorOnly("a row note for the author (the Details popup); no runtime code reads it")]
        public string details;

        // Taxonomy-level search keywords: every POI with this badge type is
        // automatically indexed with these terms at build time, so the wall
        // author only enters them once per badge instead of per-POI.
        public List<string> search_keywords = new();
    }

    [Serializable]
    public class OutlineLevelEntry
    {
        // Stable key for this level (e.g. "intact", "mid", "severe").
        public string key;

        // The level's name (e.g. "25%", "Damaged"): the editor's dropdown, and the visitor's filter chips, card status and search
        [VisitorText] public string label;

        // Numeric anchor used by runtime resolve logic.
        public float pct;

        // Ring line style key: solid/dash_long/dash_medium/dash_short/dotted, or
        // any custom key present in the wall's icon library (section 20.3).
        public string line_style;

        // Optional "#RRGGBB" tint override.
        public string color_hex;

        // Free-text note shown in the authoring tool's details popup. Not read by
        // runtime -- purely authoring metadata for this wall's taxonomy.
        [AuthorOnly("a row note for the author (the Details popup); no runtime code reads it")]
        public string details;

        // Taxonomy-level search keywords: every POI with this outline level is
        // automatically indexed with these terms at build time, so the wall
        // author only enters them once per level instead of per-POI.
        public List<string> search_keywords = new();
    }

    [Serializable]
    public class HierarchyLevelEntry
    {
        // Stable key, e.g. "level_1" -- written to POIData.hierarchy_level_key.
        public string key;

        // Developer-facing name for THIS LEVEL (e.g. "Hub", "Landmark") -- shown in the per-POI
        // "which hierarchy level" dropdown. Never a marker's on-wall text: under a marker (real or
        // demo grid) the label is always the POI's own name.
        public string level_name;

        // Authorable priority for this hierarchy level (lower = higher priority).
        // Convention: a value >= 1 is an explicit developer-assigned priority; a value
        // <= 0 (or the field absent on legacy configs) means "unset" and MarkerHierarchyResolver
        // falls back to the level's table position (1-based). This keeps old configs working
        // and lets a wall reorder priority without shuffling table rows. Consumed by LOD
        // count-cap truncation (lowest priority hidden first) and future displacement tiebreak.
        public int priority;

        // Free text, developer's own notes (shown in the authoring tool details popup).
        [AuthorOnly("a row note for the author (the Details popup); no runtime code reads it")]
        public string details;

        // Hierarchy-level search keywords: every POI at this level is
        // automatically indexed with these terms at build time.
        public List<string> search_keywords = new();

        // Symbol diameter, real-world centimetres. Converted to metres at the single
        // call site in MarkerView (/100). One conversion, not per-POI.
        public float size_cm;

        // Persistent label visible at this level? false = no label.
        public bool show_label;

        // Marker Label Style (the table's "Aa" window, _2.0_Labels_And_Fonts_Design.md section 4).
        // override_label_style = false: this level's label follows the wall default (Labels, Text &
        // Fonts) and the three values below are ignored. true: the level uses its own values. One
        // explicit switch instead of three "<= 0 means inherit" sentinels, so the UI is one checkbox
        // and the runtime rule is one if. Ticking it seeds the values from the current wall default.
        // Exists for cases the wall ratio can't cover -- e.g. keeping one level's text large for
        // accessibility even though its marker is small.
        public bool override_label_style;
        public float label_gap_ratio;
        public float label_font_size_ratio;
        public string label_font_key = "";

        // "none" | "ripple_rings" | "ripple_discs" -- parsed by MarkerHierarchyResolver. A level without it is "none".
        public string ripple_effect = "none";

        // "none" | "halo_ring" | "halo_disc" | "beacon" -- parsed by MarkerHierarchyResolver. A level without it is "none".
        public string halo_effect = "none";

        // Independent of both effect slots above -- standalone pulse component.
        public bool pulse;

        // Meaningful only when wall outline mode != none. Controls ring rotation.
        public bool rotate_contour;

        // Seconds after spawn before fade/scale-in begins.
        public float reveal_delay_s;

        // Seconds for the fade/scale-in animation itself. 0 = instant pop-in
        // (jarring -- use only as an explicit artistic choice). Default taper:
        // 0.5s at Level 1 down to 0.25s at Level 5.
        public float reveal_duration_s;

        // Empty string = inherit the wall's facing_mode. Lets hero levels stay
        // always_facing_camera for legibility while background levels sit flat on the
        // wall via wall_fixed (_2.1_Marker_Orientation.md section 4.3).
        public string facing_mode_override = "";
    }
}
