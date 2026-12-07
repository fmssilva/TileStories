// The world container's stored values: world.json's general rules and a client's cell
using System;

namespace TileStories.Data
{
    // A client's own values as a piece on the wall (the Lab's worldCell; Editor: its node's In the world part, e.g. 2.7 On tap, 4.9 the card on
    // the wall). Every field empty inherits: the client's cell > the wall's general rules (world.json) > the framework's class (WorldClasses).
    // JsonUtility stores no null: an empty number is Empty (-1; every real value is >= 0), an empty choice "".
    [Serializable]
    public class WorldCell
    {
        public const float Empty = -1f;

        // Turn: "" (inherits) · cap · face · up · plane
        public string turn_mode = "";
        public float turn_cap = Empty;
        // Size: cm on the real wall, at least and at most on the screen (in the class's own units: px or % of the width)
        public float size_cm = Empty;
        public float size_min = Empty;
        public float size_max = Empty;
        // Under an open control: "" (inherits) · hide · fade · stay
        public string hide = "";
        // A panel's line at most, cm on the real wall (panels only)
        public float line_cm = Empty;

        public static bool IsSet(float v) => v >= 0f;
        public static bool IsSet(string v) => !string.IsNullOrEmpty(v);
    }

    // The wall's world.json (family "world", version 1; Editor: Marker Config > 2.5 In the world > General rules): the container's rules this
    // wall changes. A missing file reads as these defaults: every rule empty = the framework's.
    [Serializable]
    public class WorldDocument
    {
        public string format = "world";
        public int version = 1;
        // The screen band's margin (pt); empty = the theme's space-4
        public float band_margin = WorldCell.Empty;
        // The turn cap every capped class takes unless its client sets one (deg); empty = 30 (WorldClasses)
        public float turn_cap = WorldCell.Empty;
        // What a piece does under an open control unless its client says: "" = each class's own
        public string hide = "";
    }
}
