using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // Every gesture on every media surface and what it does: one table for the app (MD-60, 100, 307, 383).
    // surface + gesture -> action; what is not in the table is `none`. The App tab's Media kit > Gestures lists it read only, generated from
    // Rows(). One `tap_point` row per surface that has points (picture, then and now, 3D, 360), so the links study can add rows and
    // never rename these. Video and animation points are a moment, not a place: no row yet. Pure.
    public static class GestureMap
    {
        public const string None = "none";

        public static readonly IReadOnlyList<string> Surfaces = new[]
        {
            "picture", "then_now", "video", "audio", "animation", "model", "panorama", "grid", "item_bar", "world_piece",
        };

        public static readonly IReadOnlyList<string> Gestures = new[]
        {
            "swipe", "drag", "drag_zoomed", "pinch", "double_tap", "swipe_up", "tap", "tap_point", "back",
        };

        // One row per surface, its action per gesture in Gestures' order ("-" = none)
        private static readonly string[][] Table =
        {
            new[] { "next_item", "-", "move_then_next", "zoom", "zoom_toggle", "open_panel", "-", "open_point", "back_one_level" },
            new[] { "-", "slide_handle", "move", "zoom", "zoom_toggle", "open_panel", "-", "open_point", "back_one_level" },
            new[] { "next_item", "-", "-", "zoom", "-", "open_panel", "-", "-", "back_one_level" },
            new[] { "next_item", "-", "-", "-", "-", "open_panel", "-", "-", "back_one_level" },
            new[] { "next_item", "-", "-", "zoom", "-", "open_panel", "-", "-", "back_one_level" },
            new[] { "-", "turn", "-", "zoom", "entry_view", "-", "-", "open_point", "back_one_level" },
            new[] { "-", "look", "-", "zoom", "entry_view", "-", "-", "open_point", "back_one_level" },
            new[] { "-", "-", "-", "columns", "-", "-", "open_item", "-", "back_one_level" },
            new[] { "next_item", "-", "-", "-", "-", "-", "open_item", "-", "back_one_level" },
            new[] { "-", "move", "-", "size", "-", "-", "-", "-", "back_one_level" },
        };

        private static readonly IReadOnlyDictionary<string, string> Names = new Dictionary<string, string>
        {
            ["picture"] = "Photo", ["then_now"] = "Then and now", ["video"] = "Video", ["audio"] = "Audio", ["animation"] = "Animation",
            ["model"] = "3D model", ["panorama"] = "360", ["grid"] = "Grid", ["item_bar"] = "Item bar", ["world_piece"] = "Piece in the world",
            ["swipe"] = "Swipe", ["drag"] = "Drag", ["drag_zoomed"] = "Drag when zoomed", ["pinch"] = "Pinch", ["double_tap"] = "Double tap",
            ["swipe_up"] = "Swipe up", ["tap"] = "Tap", ["tap_point"] = "Tap a point", ["back"] = "System back",
            ["next_item"] = "Next item", ["zoom"] = "Zoom", ["zoom_toggle"] = "Zoom 1x / 2x", ["move"] = "Move",
            ["move_then_next"] = "Move, at the edge go on to the next", ["open_panel"] = "Open the panel", ["slide_handle"] = "Slide the handle",
            ["turn"] = "Turn the model", ["look"] = "Look around", ["entry_view"] = "Back to the entry view", ["columns"] = "Change the columns",
            ["open_item"] = "Open the item", ["size"] = "Change the size", ["open_point"] = "Open the point", ["back_one_level"] = "Back one level",
            [None] = "Nothing",
        };

        // The action of a gesture on a surface; `none` when the table has none
        public static string Action(string surface, string gesture)
        {
            int s = Surfaces.ToList().IndexOf(surface ?? ""), g = Gestures.ToList().IndexOf(gesture ?? "");
            if (s < 0 || g < 0) return None;
            string a = Table[s][g];
            return a == "-" ? None : a;
        }

        // Every cell in table order: surface, gesture, action
        public static IReadOnlyList<(string Surface, string Gesture, string Action)> Rows() =>
            Surfaces.SelectMany(s => Gestures.Select(g => (s, g, Action(s, g)))).ToList();

        // The Editor's name of a surface, gesture or action key; an unknown key is returned as it is
        public static string Name(string key) => key != null && Names.TryGetValue(key, out var n) ? n : key ?? "";
    }
}
