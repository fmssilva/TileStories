// The world container's stored values, app to wall to cell.
// The App tab's app/world.json, a wall's world.json (its override, same shape: classes, placing, off_wall, fly, standing, handling, arrange) and a client's cell.
using System;

namespace TileStories.Data
{
    [Serializable]
    public class WorldCell
    {
        public const float Empty = -1f;

        public string turn_mode = "";
        public float turn_cap = Empty;
        public float size_cm = Empty;
        public float size_min = Empty;
        public float size_max = Empty;
        public float size_open_cm = Empty;
        public float follow = Empty;
        public float pinch_max = Empty;
        public string hide = "";
        public float line_cm = Empty;
        public float lift_cm = Empty;
        public float guide_squeeze_m = Empty;
        public float guide_burst_m = Empty;

        public static bool IsSet(float v) => v >= 0f;
        public static bool IsSet(string v) => !string.IsNullOrEmpty(v);

        public bool IsEmpty => !IsSet(turn_mode) && !IsSet(turn_cap) && !IsSet(size_cm) && !IsSet(size_min) && !IsSet(size_max) && !IsSet(size_open_cm) && !IsSet(follow) && !IsSet(pinch_max) && !IsSet(hide) && !IsSet(line_cm) && !IsSet(lift_cm)
            && !IsSet(guide_squeeze_m) && !IsSet(guide_burst_m);
    }

    [Serializable]
    public class WorldClassCells
    {
        public WorldCell panel = new WorldCell();
        public WorldCell azu = new WorldCell();
        public WorldCell marker = new WorldCell();
        public WorldCell label = new WorldCell();
        public WorldCell line = new WorldCell();
        public WorldCell patch = new WorldCell();
        public WorldCell object3d = new WorldCell();

        public WorldCell Of(string cls)
        {
            switch (cls)
            {
                case "panel": return panel ??= new WorldCell();
                case "azu": return azu ??= new WorldCell();
                case "marker": return marker ??= new WorldCell();
                case "label": return label ??= new WorldCell();
                case "line": return line ??= new WorldCell();
                case "patch": return patch ??= new WorldCell();
                case "object3d": return object3d ??= new WorldCell();
                default: return null;
            }
        }

        public bool IsEmpty => (panel?.IsEmpty ?? true) && (azu?.IsEmpty ?? true) && (marker?.IsEmpty ?? true) && (label?.IsEmpty ?? true)
            && (line?.IsEmpty ?? true) && (patch?.IsEmpty ?? true) && (object3d?.IsEmpty ?? true);
    }

    [Serializable]
    public class WorldPlacing
    {
        public float snap_overlap = WorldCell.Empty;
        public string hold = "";
        public float keep_share = WorldCell.Empty;
        public float back_share = WorldCell.Empty;

        public bool IsEmpty => !WorldCell.IsSet(snap_overlap) && !WorldCell.IsSet(hold) && !WorldCell.IsSet(keep_share) && !WorldCell.IsSet(back_share);
    }

    [Serializable]
    public class WorldOffWall
    {
        public float fade_after_s = WorldCell.Empty;
        public float ask_after_s = WorldCell.Empty;
        public float found_s = WorldCell.Empty;
        public float plan_after_s = WorldCell.Empty;

        public bool IsEmpty => !WorldCell.IsSet(fade_after_s) && !WorldCell.IsSet(ask_after_s) && !WorldCell.IsSet(found_s) && !WorldCell.IsSet(plan_after_s);
    }

    [Serializable]
    public class WorldFly
    {
        public float switch_ms = WorldCell.Empty;
        public float item_ms = WorldCell.Empty;
        public float print_ms = WorldCell.Empty;

        public bool IsEmpty => !WorldCell.IsSet(switch_ms) && !WorldCell.IsSet(item_ms) && !WorldCell.IsSet(print_ms);
    }

    [Serializable]
    public class WorldStanding
    {
        public float fill = WorldCell.Empty;

        public bool IsEmpty => !WorldCell.IsSet(fill);
    }

    [Serializable]
    public class WorldMagnet
    {
        public float pos_cm = WorldCell.Empty;
        public float rot_deg = WorldCell.Empty;
        public float tilt_deg = WorldCell.Empty;
        public float scale = WorldCell.Empty;

        public bool IsEmpty => !WorldCell.IsSet(pos_cm) && !WorldCell.IsSet(rot_deg) && !WorldCell.IsSet(tilt_deg) && !WorldCell.IsSet(scale);
    }

    [Serializable]
    public class WorldHandling
    {
        public float size_min = WorldCell.Empty;
        public float size_max = WorldCell.Empty;
        public float turn_deg_cm = WorldCell.Empty;
        public float inertia_s = WorldCell.Empty;
        public float tilt_max = WorldCell.Empty;
        public WorldMagnet magnet = new WorldMagnet();
        public float controls_hide_s = WorldCell.Empty;
        public float depth_behind_m = WorldCell.Empty;
        public float depth_max_m = WorldCell.Empty;
        public float near_m = WorldCell.Empty;
        public float gizmo_hide_s = WorldCell.Empty;

        public bool IsEmpty => !WorldCell.IsSet(size_min) && !WorldCell.IsSet(size_max) && !WorldCell.IsSet(turn_deg_cm) && !WorldCell.IsSet(inertia_s)
            && !WorldCell.IsSet(tilt_max) && (magnet?.IsEmpty ?? true) && !WorldCell.IsSet(controls_hide_s)
            && !WorldCell.IsSet(depth_behind_m) && !WorldCell.IsSet(depth_max_m) && !WorldCell.IsSet(near_m) && !WorldCell.IsSet(gizmo_hide_s);
    }

    [Serializable]
    public class WorldArrange
    {
        public float overlap = WorldCell.Empty;
        public float overlap_max = WorldCell.Empty;
        public float step_cm = WorldCell.Empty;
        public float min_cm = WorldCell.Empty;
        public float at_most = WorldCell.Empty;

        public bool IsEmpty => !WorldCell.IsSet(overlap) && !WorldCell.IsSet(overlap_max) && !WorldCell.IsSet(step_cm) && !WorldCell.IsSet(min_cm) && !WorldCell.IsSet(at_most);
    }

    [Serializable]
    public class WorldDocument
    {
        public string format = "world";
        public int version = 1;
        public float band_margin = WorldCell.Empty;
        public float turn_cap = WorldCell.Empty;
        public string hide = "";
        public float guide_squeeze_m = WorldCell.Empty;
        public float guide_burst_m = WorldCell.Empty;
        public WorldClassCells classes = new WorldClassCells();
        public WorldPlacing placing = new WorldPlacing();
        public WorldOffWall off_wall = new WorldOffWall();
        public WorldFly fly = new WorldFly();
        public WorldStanding standing = new WorldStanding();
        public WorldHandling handling = new WorldHandling();
        public WorldArrange arrange = new WorldArrange();

        public bool IsEmpty => !WorldCell.IsSet(band_margin) && !WorldCell.IsSet(turn_cap) && !WorldCell.IsSet(hide) && !WorldCell.IsSet(guide_squeeze_m)
            && !WorldCell.IsSet(guide_burst_m) && (classes?.IsEmpty ?? true) && (placing?.IsEmpty ?? true) && (off_wall?.IsEmpty ?? true) && (fly?.IsEmpty ?? true) && (standing?.IsEmpty ?? true)
            && (handling?.IsEmpty ?? true) && (arrange?.IsEmpty ?? true);
    }

    [Serializable]
    public class AppWorldDocument : WorldDocument
    {
        public AppWorldDocument() => format = "app.world";

        public static AppWorldDocument From(WorldDocument wall)
        {
            var app = new AppWorldDocument();
            if (wall == null) return app;
            UnityEngine.JsonUtility.FromJsonOverwrite(UnityEngine.JsonUtility.ToJson(wall), app);
            app.format = "app.world";
            app.version = 1;
            return app;
        }
    }
}
