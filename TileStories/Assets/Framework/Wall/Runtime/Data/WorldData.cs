// The world container's stored values: the App tab's app/world.json, a wall's world.json (its override) and a client's cell
using System;

namespace TileStories.Data
{
    // A client's own values as a piece on the wall (the Lab's worldCell; Editor: its node's In the world part, e.g. 2.7 On tap, 4.9 the card on
    // the wall), and a class's row on the App tab (1.2.11) or a wall (2.5). Every field empty inherits: the client's cell > the wall's
    // world.json > the App tab's app/world.json > the framework's class (WorldClasses). JsonUtility stores no null: an empty number is Empty
    // (-1; every real value is >= 0), an empty choice "".
    [Serializable]
    public class WorldCell
    {
        public const float Empty = -1f;

        // Turn: "" (inherits) · cap · face · up · plane
        public string turn_mode = "";
        public float turn_cap = Empty;
        // Size: cm on the real wall, at least and at most on the screen (in the class's own units: px or % of the screen's short side)
        public float size_cm = Empty;
        public float size_min = Empty;
        public float size_max = Empty;
        // A panel's size by the screen (WP-118..120): opens at (cm on the screen; 0 = keeps its cm on the wall), follows walking (0-1 of the
        // wall's change; 0 = fixed on the screen, 1 = a real object), the visitor's pinch at most (% of the short side)
        public float size_open_cm = Empty;
        public float follow = Empty;
        public float pinch_max = Empty;
        // Under an open control: "" (inherits) · hide · fade · stay
        public string hide = "";
        // A panel's line at most, cm on the real wall (panels and 3D objects only)
        public float line_cm = Empty;
        // Guiding to the place, this client's own (WP-105; panels that guide off the screen): squeezed from, bursts at (m)
        public float guide_squeeze_m = Empty;
        public float guide_burst_m = Empty;

        public static bool IsSet(float v) => v >= 0f;
        public static bool IsSet(string v) => !string.IsNullOrEmpty(v);

        public bool IsEmpty => !IsSet(turn_mode) && !IsSet(turn_cap) && !IsSet(size_cm) && !IsSet(size_min) && !IsSet(size_max) && !IsSet(size_open_cm) && !IsSet(follow) && !IsSet(pinch_max) && !IsSet(hide) && !IsSet(line_cm)
            && !IsSet(guide_squeeze_m) && !IsSet(guide_burst_m);
    }

    // A level's row per class (the Lab's layer.classes; the keys are WorldClasses')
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

        // The class's row (null: no such class)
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

    // One level of the world container (WP-67; the Lab's worldLayer): its general rules, Guiding to the place and a row per class. A wall's
    // world.json (family "world", Marker Config > 2.5) is the wall's override: only what differs from the App tab. A missing file reads as
    // these defaults: every field empty = the level below.
    [Serializable]
    public class WorldDocument
    {
        public string format = "world";
        public int version = 1;
        // The screen band's margin (pt); empty = the theme's space-4
        public float band_margin = WorldCell.Empty;
        // The turn cap every capped class takes unless a class row or its client sets one (deg); empty = 30 (WorldClasses)
        public float turn_cap = WorldCell.Empty;
        // What a piece does under an open control unless its class row or its client says: "" = each class's own
        public string hide = "";
        // Guiding to the place (AT-34..43): squeezed against the screen's edge from, bursts into the small panel at (m on the wall from the
        // anchor); empty = 2 and 4
        public float guide_squeeze_m = WorldCell.Empty;
        public float guide_burst_m = WorldCell.Empty;
        public WorldClassCells classes = new WorldClassCells();

        public bool IsEmpty => !WorldCell.IsSet(band_margin) && !WorldCell.IsSet(turn_cap) && !WorldCell.IsSet(hide) && !WorldCell.IsSet(guide_squeeze_m)
            && !WorldCell.IsSet(guide_burst_m) && (classes?.IsEmpty ?? true);
    }

    // The App tab's app/world.json (family "app.world", App scope; App > 1.2.11 In the world): where the container is defined for every wall
    // of the app (WP-67). The same fields as a wall's override.
    [Serializable]
    public class AppWorldDocument : WorldDocument
    {
        public AppWorldDocument() => format = "app.world";

        // The wall's world.json moved to the App tab (the one-time step for a wall from before WP-67, when world.json was the definition):
        // every value the wall set, as the app's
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
