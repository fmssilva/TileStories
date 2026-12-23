// The wall's runtime settings: effect defaults, LOD, displacement, orientation
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Data
{
    [Serializable]
    public class EffectDefaults
    {
        public bool effects_enabled = true;

        public PulseDefaults pulse = new();
        public RippleDefaults ripple_rings = new();
        public RippleDefaults ripple_discs = new();
        public HaloRingDefaults halo_ring = new();
        public HaloDiscDefaults halo_disc = new();
        public BeaconDefaults beacon = new();
        public EffectPreviewSettings preview = new();

        public static readonly MarkerEffectFlags[] SelectableEffects =
        {
            MarkerEffectFlags.Pulse, MarkerEffectFlags.RippleRings, MarkerEffectFlags.RippleDiscs,
            MarkerEffectFlags.HaloRing, MarkerEffectFlags.HaloDisc, MarkerEffectFlags.Beacon,
        };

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

    [Serializable]
        public class PulseDefaults
        {
            public bool enabled = true;
            public float amplitude = 0.18f;
            public float period = 1.6f;
        }

    [Serializable]
        public class RippleDefaults
        {
            public bool enabled = true;
            public float period = 1.8f;
            public float stagger = 0.12f;
            public float inner_alpha = 0.55f;
            public float middle_alpha = 0.36f;
            public float outer_alpha = 0.2f;
            public string tint_color_hex = "#F2CA71";
        }

    [Serializable]
        public class HaloRingDefaults
        {
            public bool enabled = true;
            public float size = 1.2f;
            public float base_alpha = 0.28f;
            public string tint_color_hex = "#F2CA71";
            public float period = 2.0f;
            public float breathe_amplitude = 0.15f;
            public float outer_scale = 0.90f;
            public float inner_scale = 0.80f;
        }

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

    [Serializable]
        public class EffectPreviewSettings
        {
            public bool enabled = false;
            public string base_poi_id = "";
        }
    }

    [Serializable]
    public class LodSettings
    {
        public bool enabled = true;
        public List<LodBandEntry> bands = DefaultBands();

        public static List<LodBandEntry> DefaultBands() => new()
        {
            new LodBandEntry { max_distance_m = 2f, max_visible_count = -1 },
            new LodBandEntry { max_distance_m = 7f, max_visible_count = 15 },
            new LodBandEntry { max_distance_m = 9999f, max_visible_count = 5 },
        };
        public float hysteresis_margin_m = 0.5f;
        public float transition_fade_duration_s = 0.3f;
        public float evaluation_interval_s = 0.2f;

        public string density_response_mode = "hybrid";
        public float density_radius_px = 40f;
        public int shrink_start_neighbor_count = 2;
        public int cluster_min_count = 5;
        public float shrink_min_factor = 0.4f;
        public float cluster_size_ratio = 1.2f;
        public bool density_safety_escalation_enabled = true;
        public float density_safety_escalation_multiplier = 2f;
        public string cluster_icon_mode = "pie_and_count";
        public string cluster_band_source = "centroid";
        public bool cluster_band_hysteresis_enabled = true;
        public int cluster_dissolve_grace_cycles = 3;

        public bool frustum_culling_enabled = true;
        public float fov_culling_margin_deg = 10f;
    }

    [Serializable]
    public class LodBandEntry
    {
        public float max_distance_m;

        public int max_visible_count;

        [AuthorOnly("a row note for the author (the Details popup); no runtime code reads it")]
        public string details = string.Empty;
    }

    [Serializable]
    public class DisplacementSettings
    {
        public bool enabled = true;
        public float overlap_threshold_px = 40f;
        public string displace_target = "label_only";
        public string displacement_algorithm = "force_directed";
        public float max_displacement_px = 120f;
        public bool leader_lines_enabled = true;
        public string leader_line_style = "straight";
        public float leader_line_min_distance_px = 15f;
        public float leader_line_width = 0.01f;
        public float leader_line_opacity = 1.0f;
        public string displacement_tiebreak = "symmetric";

        public const float MinOverlapPx = 5f;
        public const float MaxOverlapPx = 200f;
        public const float MaxMovePxLimit = 400f;
        public const float MaxLeaderMinLengthPx = 200f;
        public const float MinLeaderWidthM = 0.001f;
        public const float MaxLeaderWidthM = 0.05f;

        public DisplacementSettings() { }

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

    [Serializable]
    public class OrientationSettings
    {
        public string vertical_alignment_mode = "world_up";
        public string label_vertical_alignment_mode = "inherit";
        public string badge_vertical_alignment_mode = "inherit";
        public string cluster_vertical_alignment_mode = "inherit";
        public string up_reference = "world_gravity";
        public float custom_up_x = 0f, custom_up_y = 1f, custom_up_z = 0f;

        public string facing_mode = "always_facing_camera";
        public string facing_basis = "view_plane";

        public string update_mode = "every_frame";
        public float update_interval_s = 0.05f;
        public float camera_delta_deg  = 0.5f;

        public bool edit_mode_preview_enabled = true;

        public OrientationSettings() { }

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
