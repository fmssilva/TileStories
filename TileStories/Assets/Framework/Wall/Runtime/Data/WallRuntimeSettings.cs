// The wall's runtime settings: effect defaults, LOD, zoom, displacement, orientation
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Data
{
    // Wall-level effect settings (_2.2.4): a master switch, one parameter block per
    // effect (each with its own "enabled" checkbox) and the dev-only preview grid settings.
    // Which effect a marker runs is chosen per hierarchy level (ripple_effect / halo_effect /
    // pulse columns), not here: this class only defines how each effect looks.
    [Serializable]
    public class EffectDefaults
    {
        // Wall-wide master switch: false silences every marker effect whatever the hierarchy
        // levels say. Useful for weak devices and as a "reduce motion" accessibility option.
        // Reveal timing is a separate per-level setting.
        public bool effects_enabled = true;

        public PulseDefaults pulse = new();
        public RippleDefaults ripple_rings = new();
        public RippleDefaults ripple_discs = new();
        public HaloRingDefaults halo_ring = new();
        public HaloDiscDefaults halo_disc = new();
        public BeaconDefaults beacon = new();
        public EffectPreviewSettings preview = new();

        // Every selectable effect, in display order (editor foldouts, usage lines, tests).
        public static readonly MarkerEffectFlags[] SelectableEffects =
        {
            MarkerEffectFlags.Pulse, MarkerEffectFlags.RippleRings, MarkerEffectFlags.RippleDiscs,
            MarkerEffectFlags.HaloRing, MarkerEffectFlags.HaloDisc, MarkerEffectFlags.Beacon,
        };

        // This one effect's own "enabled" checkbox (ignores the master switch).
        public bool IsEffectEnabled(MarkerEffectFlags effect)
        {
            switch (effect)
            {
                case MarkerEffectFlags.Pulse: return pulse.enabled;
                case MarkerEffectFlags.RippleRings: return ripple_rings.enabled;
                case MarkerEffectFlags.RippleDiscs: return ripple_discs.enabled;
                case MarkerEffectFlags.HaloRing: return halo_ring.enabled;
                case MarkerEffectFlags.HaloDisc: return halo_disc.enabled;
                case MarkerEffectFlags.Beacon: return beacon.enabled;
                default: return true;
            }
        }

        // Keep only the requested effects that are switched on: the master switch first,
        // then each effect's own "enabled" checkbox. The one place both rules live, so the
        // rendering path and the displacement radius can never disagree.
        public MarkerEffectFlags FilterEnabled(MarkerEffectFlags requested)
        {
            if (!effects_enabled)
                return MarkerEffectFlags.None;

            var allowed = MarkerEffectFlags.None;
            foreach (var effect in SelectableEffects)
                if ((requested & effect) != 0 && IsEffectEnabled(effect))
                    allowed |= effect;
            return allowed;
        }

        // Whole-symbol scale breathing.
    [Serializable]
        public class PulseDefaults
        {
            public bool enabled = true;
            // How much the symbol grows per cycle (0 = none, 0.45 = 45% swing).
            public float amplitude = 0.18f;
            // Seconds per full cycle.
            public float period = 1.6f;
        }

        // Three staggered waves flowing outward; used twice (rings and discs), so a wall can
        // give the filled discs lower alphas than the thin rings.
    [Serializable]
        public class RippleDefaults
        {
            public bool enabled = true;
            public float period = 1.8f;
            // Delay (in cycle units) between the inner, middle and outer wave.
            public float stagger = 0.12f;
            public float inner_alpha = 0.55f;
            public float middle_alpha = 0.36f;
            public float outer_alpha = 0.2f;
            public string tint_color_hex = "#F2CA71";
        }

        // One breathing ring behind the symbol.
    [Serializable]
        public class HaloRingDefaults
        {
            public bool enabled = true;
            // Diameter as a MULTIPLE of the symbol diameter (1 = same size, 1.2 = 20 percent bigger).
            public float size = 1.2f;
            public float base_alpha = 0.28f;
            public string tint_color_hex = "#F2CA71";
            public float period = 2.0f;
            public float breathe_amplitude = 0.15f;
            public float outer_scale = 0.90f;
            public float inner_scale = 0.80f;
        }

        // One breathing filled disc behind the symbol.
    [Serializable]
        public class HaloDiscDefaults
        {
            public bool enabled = true;
            public float size = 1.2f;
            public float base_alpha = 0.28f;
            public string tint_color_hex = "#F2CA71";
            public float period = 2.0f;
            public float breathe_amplitude = 0.15f;
            public float radius_scale = 0.85f;
        }

        // One ring that grows and fades, then restarts (a single outward wave).
    [Serializable]
        public class BeaconDefaults
        {
            public bool enabled = true;
            public float size = 1.2f;
            public float base_alpha = 0.28f;
            public string tint_color_hex = "#F2CA71";
            public float period = 2.0f;
            public float start_scale = 1.0f;
            public float end_scale = 1.8f;
            public float outer_scale = 0.90f;
            public float inner_scale = 0.80f;
        }

        // Dev-only "Add effects demo grid" (Editor Play Mode and development builds; release
        // builds ignore it). See EffectsPreviewSpawner.
    [Serializable]
        public class EffectPreviewSettings
        {
            public bool enabled = false;
            // POI id whose category / status / badge the preview cells copy. Empty = plain grey circle.
            public string base_poi_id = "";
        }
    }

    [Serializable]
    public class LodSettings
    {
        public bool enabled = true;
        // Distance tiers, sorted ascending by max_distance_m; the last row's large value is a real
        // catch-all. A new wall starts with the framework's three explicit tiers (DefaultBands).
        public List<LodBandEntry> bands = DefaultBands();

        // The framework default tiers (spec 3): under 2 m all markers, under 7 m 15, beyond that 5.
        public static List<LodBandEntry> DefaultBands() => new()
        {
            new LodBandEntry { max_distance_m = 2f, max_visible_count = -1 },
            new LodBandEntry { max_distance_m = 7f, max_visible_count = 15 },
            new LodBandEntry { max_distance_m = 9999f, max_visible_count = 5 },
        };
        public float hysteresis_margin_m = 0.5f;
        public float transition_fade_duration_s = 0.3f;
        public float evaluation_interval_s = 0.2f;

        public string density_response_mode = "hybrid"; // none|select_hide|cluster|shrink_and_fade|hybrid
        public float density_radius_px = 40f;            // matches MarkerOverlapResolver's threshold
        public int shrink_start_neighbor_count = 2;       // hybrid/shrink_and_fade: density response begins here
        public int cluster_min_count = 5;                 // select_hide/cluster/hybrid: escalate to hide-or-cluster here
        public float shrink_min_factor = 0.4f;            // size AND opacity of a marker at the end of the shrink ramp (never vanishes)
        public float cluster_size_ratio = 1.2f;           // cluster diameter as a multiple of its largest member's symbol
        public bool density_safety_escalation_enabled = true; // see §6.2
        public float density_safety_escalation_multiplier = 2f; // see §6.2
        public string cluster_icon_mode = "pie_and_count"; // pie_and_count|dominant_category|count_only
        public string cluster_band_source = "centroid";            // centroid|nearest_member|farthest_member (cluster centroid band)
        public bool cluster_band_hysteresis_enabled = true;        // reuse hysteresis_margin_m for cluster band index stability
        public int cluster_dissolve_grace_cycles = 3;              // pooled cluster view survival cycles before fading out (0 = immediate)
        // displacement_tiebreak removed — moved to DisplacementSettings in _2.5_Displacement.md (§11 of _2.4_Marker_LOD.md).

        public bool frustum_culling_enabled = true;
        public float fov_culling_margin_deg = 10f;
    }

    // The wall's on-screen zoom controls (WP-101): the three choices, their Editor words, and which piece shows when (pure)
    public static class ZoomControls
    {
        public const string None = "none";
        public const string Corner = "corner";
        public const string Column = "column";
        public static readonly string[] Options = { None, Corner, Column };
        public static readonly string[] Labels = { "None + pill", "One corner button", "Column" };

        // The choice, an unknown or empty value read as the default
        public static string Of(ZoomSettings s) => s != null && Array.IndexOf(Options, s.controls) >= 0 ? s.controls : None;

        // Zoomed past its resting 1x (the pill's cue and the corner button's tap)
        public static bool IsZoomed(ZoomSettings s, float zoom) => s != null && zoom > s.min_factor + 0.01f;

        public static bool ShowsColumn(ZoomSettings s) => s != null && s.enabled && Of(s) == Column;
        public static bool ShowsCorner(ZoomSettings s) => s != null && s.enabled && Of(s) == Corner;
        // - the pill only while zoomed: at 1x the screen holds only the wall and its pieces
        public static bool ShowsPill(ZoomSettings s, float zoom) => s != null && s.enabled && Of(s) == None && IsZoomed(s, zoom);

        // The pill's words: the zoom to one decimal, no trailing ".0" ("2x", "1.5x"; the times sign)
        public static string PillWords(float zoom)
        {
            float r = Mathf.Round(zoom * 10f) / 10f;
            return (Mathf.Approximately(r, Mathf.Round(r)) ? Mathf.Round(r).ToString("0", System.Globalization.CultureInfo.InvariantCulture)
                : r.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)) + "×";
        }
    }

    // AR camera zoom (spec _2.4 section 3.9): its own block, separate from LOD. LOD only READS the
    // resulting zoom factor (effective distance = real distance / zoom).
    [Serializable]
    public class ZoomSettings
    {
        public bool enabled = true;
        public float min_factor = 1f;            // 1 = native camera field of view
        public float max_factor = 4f;            // hard clamp (ARZoomState.SetZoom)
        public float tap_step = 1.5f;            // zoom multiplier per double-tap step
        public int tap_levels = 2;               // steps before the next double-tap returns to 1x
        public float transition_duration_s = 0.25f; // animation length of double-tap and button zoom changes
        // the on-screen zoom controls (WP-101, ZoomControls): "none" = gestures only + a small "2x" pill while zoomed (tap = 1x);
        // "corner" = one small expand button in the corner; "column" = the + / fit / - column (an obstacle for the wall panels, WP-64)
        public string controls = ZoomControls.None;

        // Double-tap gesture tunables (read by ARZoomGestureInput): seconds between the two taps, and
        // how far the second tap may land from the first and still count as a double-tap.
        public float double_tap_window_s = 0.3f;
        public float double_tap_move_tolerance_px = 50f;
    }

    [Serializable]
    public class LodBandEntry
    {
        // band applies up to this distance (meters)
        public float max_distance_m;

        // -1 = unlimited ("show all" band)
        public int max_visible_count;

        // Authoring-only per-band note surfaced by the authoring tool's
        // "Details" popup (EntryDetailsPopup) -- same idiom as the
        // CategoryStyleEntry / OutlineLevelEntry / BadgeCategoryEntry detail
        // fields. The runtime LODController reads only max_distance_m and
        // max_visible_count, so adding this introduces no runtime behavior.
        [AuthorOnly("a row note for the author (the Details popup); no runtime code reads it")]
        public string details = string.Empty;
    }

    // Marker/label overlap-displacement settings (spec _2.5 section 10). Continuous,
    // re-evaluated every LODController cycle (step 8) -- not a one-shot spawn-time fix.
    [Serializable]
    public class DisplacementSettings
    {
        public bool enabled = true;
        public float overlap_threshold_px = 40f;                  // was a hardcoded const in MarkerOverlapResolver; now configurable
        public string displace_target = "label_only";             // "label_only" | "marker" | "both"
        public string displacement_algorithm = "force_directed";  // "fixed_axis" | "candidate_position" | "force_directed"
        public float max_displacement_px = 120f;                  // cap; beyond it, hide the label
        public bool leader_lines_enabled = true;
        public string leader_line_style = "straight";             // "straight" | "dashed" | "elbow"
        public float leader_line_min_distance_px = 15f;
        public float leader_line_width = 0.01f;                // world-space width of the line (spec Section 6)
        public float leader_line_opacity = 1.0f;               // 0-1 alpha multiplier on the category color
        public string displacement_tiebreak = "symmetric";        // "symmetric" | "lower_priority_only"

        // Slider ranges of the POI Editor's Displacement rows (the one place they are defined)
        public const float MinOverlapPx = 5f;
        public const float MaxOverlapPx = 200f;
        public const float MaxMovePxLimit = 400f;
        public const float MaxLeaderMinLengthPx = 200f;
        public const float MinLeaderWidthM = 0.001f;
        public const float MaxLeaderWidthM = 0.05f;

        // Parameterless constructor (required because the copy constructor below
        // would otherwise suppress the compiler-generated default).
        public DisplacementSettings() { }

        // Copy constructor for test scenarios that need a baseline then override a few fields.
        public DisplacementSettings(DisplacementSettings other)
        {
            if (other == null) return;
            enabled = other.enabled;
            overlap_threshold_px = other.overlap_threshold_px;
            displace_target = other.displace_target;
            displacement_algorithm = other.displacement_algorithm;
            max_displacement_px = other.max_displacement_px;
            leader_lines_enabled = other.leader_lines_enabled;
            leader_line_style = other.leader_line_style;
            leader_line_min_distance_px = other.leader_line_min_distance_px;
            leader_line_width = other.leader_line_width;
            leader_line_opacity = other.leader_line_opacity;
            displacement_tiebreak = other.displacement_tiebreak;
        }
    }

    // Marker / label / badge / cluster orientation settings (_2.1_Marker_Orientation.md
    // v4). Two orthogonal domains: Vertical Alignment (which way "up" is) and Facing
    // Options (what the marker points at), plus Update Cost. Every field is
    // developer-selectable in the POI Editor's Global Scene > Orientation section --
    // nothing here is a hardcoded framework choice, except the small always-on rotation
    // smoothing and always_facing_camera's degenerate-angle pitch guard, which are
    // implementation details, not developer decisions (v3 exposed both as fields and
    // that turned out to be unnecessary complexity for a first version).
    [Serializable]
    public class OrientationSettings
    {
        // --- Vertical Alignment ---
        public string vertical_alignment_mode = "world_up";        // world_up | screen_up (marker root)
        public string label_vertical_alignment_mode = "inherit";   // inherit | world_up | screen_up
        public string badge_vertical_alignment_mode = "inherit";   // inherit | world_up | screen_up
        public string cluster_vertical_alignment_mode = "inherit"; // inherit | world_up | screen_up
        public string up_reference = "world_gravity";              // world_gravity | spawn_root | custom
        public float custom_up_x = 0f, custom_up_y = 1f, custom_up_z = 0f;

        // --- Facing Options ---
        public string facing_mode = "always_facing_camera";
            // wall_fixed | yaw_only | always_facing_camera
        public string facing_basis = "view_plane";                 // view_plane | camera_position (always_facing_camera only)

        // --- Update Cost ---
        public string update_mode = "every_frame";        // every_frame | interval | on_camera_delta
        public float update_interval_s = 0.05f;
        public float camera_delta_deg  = 0.5f;

        // --- Test ---
        public bool edit_mode_preview_enabled = true;

        // Parameterless constructor (required because the copy constructor below
        // would otherwise suppress the compiler-generated default).
        public OrientationSettings() { }

        // Copy constructor, mirrors DisplacementSettings' own pattern -- used by
        // LODController to build an effective per-cluster settings copy without
        // mutating the wall's shared instance.
        public OrientationSettings(OrientationSettings other)
        {
            if (other == null) return;
            vertical_alignment_mode = other.vertical_alignment_mode;
            label_vertical_alignment_mode = other.label_vertical_alignment_mode;
            badge_vertical_alignment_mode = other.badge_vertical_alignment_mode;
            cluster_vertical_alignment_mode = other.cluster_vertical_alignment_mode;
            up_reference = other.up_reference;
            custom_up_x = other.custom_up_x;
            custom_up_y = other.custom_up_y;
            custom_up_z = other.custom_up_z;
            facing_mode = other.facing_mode;
            facing_basis = other.facing_basis;
            update_mode = other.update_mode;
            update_interval_s = other.update_interval_s;
            camera_delta_deg = other.camera_delta_deg;
            edit_mode_preview_enabled = other.edit_mode_preview_enabled;
        }
    }
}
