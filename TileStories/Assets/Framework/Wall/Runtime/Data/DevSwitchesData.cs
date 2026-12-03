// The developer switches' records: the outline preview and the dev demos
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Data
{
    // Dev-only "Add outline demo grid" (Editor Play Mode and development builds; release builds
    // ignore it, same rule as EffectPreviewSettings). See OutlinePreviewSpawner.
    [Serializable]
    public class OutlinePreviewSettings
    {
        public bool enabled = false;
        // POI id whose category the "Same hue" comparison cell borrows. Empty = plain grey circle.
        public string base_poi_id = "";
    }

    // Dev-only LOD demo field (spec _2.4 section 7.2): a box of generated markers on an empty stage (the
    // Editor moves the camera there; a device uses its start pose), with a chosen number of markers per
    // hierarchy level plus one dense clump, so distance bands, crowding, clusters and displacement are
    // all reachable in Play Mode. Placement is deterministic for a given seed (DemoFieldLayout). Off by
    // default; release builds ignore it.
    [Serializable]
    public class DemoFieldSettings
    {
        public bool enabled = false;                // on: only the demo markers run (the wall's own POIs are paused)
        public bool show_labels = true;             // off = no text labels on demo markers, whatever the level says
        public int seed = 1;                        // same seed = same placement; "Reshuffle" picks a new one
        public float distance_m = 1.5f;             // from the stage start (the camera) to the near face of the field
        public float width_m = 6f;                  // left-right spread
        public float height_m = 2.5f;               // up-down spread
        public float depth_m = 8f;                  // how far the field reaches away (spans several distance bands)
        public int dense_clump_count = 8;           // extra markers packed together (crowding / cluster test)
        public float dense_clump_radius_m = 0.08f;
        public List<DemoFieldLevelCount> level_counts = new(); // markers per hierarchy level (missing = 0)

        // Limits shared by the Editor sliders and the layout clamp
        public const int MaxCountPerLevel = 60;
        public const int MaxClumpCount = 30;
    }

    // Dev-only displacement demo (spec _2.5 section 12): four crowded scenarios on a flat demo wall facing
    // the camera -- same level, mixed levels, one big marker among small ones, a lone control marker --
    // each optionally beside a faded, never-displaced reference copy at the true positions. Placement is
    // pure (DisplacementDemoLayout). Off by default; release builds ignore it.
    [Serializable]
    public class DisplacementDemoSettings
    {
        public bool enabled = false;                          // on: only the demo markers run (the wall's own POIs are paused)
        public int markers_per_group = 4;                     // members of each crowded group
        public float spread_cm = 4f;                          // how far apart a group's true positions are (0 = stacked)
        public float distance_m = 3f;                         // camera to the demo wall (farther = smaller = more crowded)
        public bool show_labels = true;                       // every demo marker shows its text label (off: none do)
        public string reference_copies = "side_by_side";      // "side_by_side" | "overlay" | "off"
        public bool run_lod = false;                          // off: LOD leaves the demo alone so only displacement acts

        // Limits shared by the Editor sliders and the layout clamp
        public const int MinMarkersPerGroup = 2;
        public const int MaxMarkersPerGroup = 8;
        public const float MaxSpreadCm = 30f;
        public const float MinDistanceM = 0.3f;
        public const float MaxDistanceM = 6f;
    }

    // Dev-only search & filter demo (spec _2.6 section 17): a flat wall of generated POIs on its own stage
    // facing the camera, one column block per wall category, cycling through every hierarchy level, badge
    // and outline type so every facet has something to filter, plus named test cases (an accented name,
    // a typo twin, a synonym, a custom-field keyword, a dense clump). While it is on the wall searches,
    // filters and selects the demo's POIs instead of its own. Placement is pure (SearchDemoLayout). Off
    // by default; release builds ignore it.
    [Serializable]
    public class SearchDemoSettings
    {
        public bool enabled = false;          // on: only the demo POIs run (the wall's own are paused)
        public int markers_per_category = 3;  // generated POIs per wall category
        public bool test_cases = true;        // add the named test-case POIs and the demo synonym group
        public bool show_labels = true;       // every demo marker shows its text label (off: none do)
        public float distance_m = 3.5f;       // camera to the demo wall
        public float spacing_cm = 40f;        // between neighbouring markers (the clump ignores it)
        public bool run_lod = false;          // off: every demo marker stays visible; on: LOD / clusters act

        // Limits shared by the Editor sliders and the layout clamp
        public const int MaxMarkersPerCategory = 6;
        public const float MinDistanceM = 0.5f;
        public const float MaxDistanceM = 8f;
        public const float MinSpacingCm = 5f;
        public const float MaxSpacingCm = 80f;
    }

    [Serializable]
    public class DemoFieldLevelCount
    {
        public string level_key = "";
        public int count;
    }
}
