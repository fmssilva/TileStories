// The wall's config root: every wall record assembled in one object
// Split into node files by WallDataFileMap (wall.json: identity, languages, plane, standing; markers.json; card.json; guide.json ...).
// Each field's Editor row and meaning: EditorIndex.json (data column) and the field's record class; Lab origins in _6.3_M1_Data_Kit/files.md.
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
        public WallLanguages langs = new();
        public WallPlaneData plane = new();
        public WallStanding standing = new();

        public string marker_shape = "circle";

        public string badge_shape;

        public string marker_outline_mode = "none";

        public string outline_uniform_color_hex = "#E3BD72";

        public bool marker_use_badge;

        public string badge_corner = "top_right";
        public float badge_size_ratio = 0.36f;

        public float ring_size_ratio = 1.18f;

        public string icon_color_hex = "#F2ECD3";
        public float icon_size_ratio = 0.56f;

        public float label_gap_ratio = 0.075f;
        public float label_font_size_ratio = 0.25f;

        public string label_font_key = "liberation_sans";

        public OutlinePreviewSettings outline_preview = new();
        public DemoFieldSettings demo_field = new();
        public DisplacementDemoSettings displacement_demo = new();
        public bool dev_places_enabled = false;

        public float contour_spin_deg_per_s = 60f;

        public List<CategoryStyleEntry> category_styles = new();

        public List<BadgeCategoryEntry> badge_categories = new();

        public List<OutlineLevelEntry> outline_levels = new();

        public List<HierarchyLevelEntry> hierarchy_levels = new();

        public TimeMarkersSettings time_markers = new();

        public List<POIData> pois = new();

        public EffectDefaults effect_defaults;

                public LodSettings lod_settings = new();
        public ZoomSettings zoom_settings = new();

        public DisplacementSettings displacement_settings = new();

        public OrientationSettings orientation_settings = new();

        public SelectFilterSearchSettings select_filter_search = new();

        public List<SearchFieldDefinition> search_fields = new();
        public List<SynonymGroup> synonym_groups = new();

        public CardSettings card_settings = new();

        public GuideDocument guide = new();

        public SearchDemoSettings search_demo = new();
    }
}
