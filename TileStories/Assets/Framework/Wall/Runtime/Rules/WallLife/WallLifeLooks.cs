// The app library's Wall Life looks: the Lab's wl_* seed.
// A look the Wall life kit plays (a kit part) keeps its content and behaviour knobs and names its roles; its look is the kit's tokens (U-LIFE-KIT-1).
// Library: the seed, then the wall's own looks by id, never a look knob on a kit part (WallLifeLookRule.IsLook); M2 decision 11: the loops' Calm is still.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class WallLifeLooks
    {
        private const string WL = WallLifeLookRule.Kind;

        public static readonly IReadOnlyList<EffectDefinition> Seed = new[]
        {
            Look("wl_birds", "Birds over the roofs", "", "medium", "view", "still", "still", "hidden (a repeating row always hides)",
                ("part", "particles"), ("sprite", "birds"), ("count", 7), ("speed_cm_s", 30), ("every_min_s", 6), ("every_max_s", 11)),
            Look("wl_guest", "Mascot peek", "", "light", "view", "still", "still", "hidden (a screen guest always hides)",
                ("part", "guest"), ("edge", "right"), ("stay_s", 2.5), ("hide_on_card", true), ("every_min_s", 14), ("every_max_s", 22)),
            Look("wl_tram", "Tram passes", "", "medium", "view", "still", "still", "hidden (a repeating row always hides)",
                ("part", "agent"), ("sprite", "tram"), ("size_cm", 6), ("speed_cm_s", 22), ("every_min_s", 6), ("every_max_s", 12)),
            Look("wl_ships", "Ships at the quay", "", "medium", "step", "still", "still", "the ship standing at the quay",
                ("part", "agent"), ("sprite", "ship"), ("size_cm", 6), ("speed_cm_s", 1), ("every_min_s", 8), ("every_max_s", 14)),
            Look("wl_curtain", "Curtain in the wind", "", "light", "view", "still", "still", "a still frame",
                ("part", "flat"), ("subject", "curtain"), ("cover", true), ("roles", "tree,sail")),
            Look("wl_night", "Night repaint", "transition", "heavy", "view", "same", "still", "the repainted panel, shown at once",
                ("part", "repaint"), ("look", "night"), ("reveal", "brush"), ("delay_s", 0)),
            Look("wl_living", "Living panel", "", "heavy", "view", "same", "still", "the panel as it is (frame 0 is the wall)",
                ("part", "video"), ("feather_cm", 2), ("grout", true), ("palette_lock", 0.6), ("cross_s", 0.6)),
            Look("wl_flow_sky", "The sky breathes", "", "medium", "view", "still", "still", "the sky as it is",
                ("part", "flow"), ("field", "clouds"), ("grout", true), ("roles", "sky")),
            Look("wl_flow_river", "The river flows", "", "medium", "view", "still", "still", "the river as it is",
                ("part", "flow"), ("field", "water"), ("grout", true), ("roles", "river,sky")),
            Look("wl_layers", "Depth layers", "", "medium", "view", "same", "same", "the layers flat on the wall", ("part", "layers"), ("feather_cm", 1)),
            Look("wl_sound", "A sound on a region", "", "light", "view", "same", "same", "the sound as it is (a sound is not motion)", ("part", "sound"), ("vol", 70)),
            Look("wl_lanterns", "Lanterns", "", "light", "time", "still", "still", "the lanterns lit, steady",
                ("part", "glow"), ("roles", "window,lamp")),
            Look("wl_carriage", "A carriage crosses", "", "medium", "view", "still", "still", "hidden (a repeating row always hides)",
                ("part", "agent"), ("sprite", "carriage"), ("size_cm", 5), ("speed_cm_s", 2), ("every_min_s", 10), ("every_max_s", 18)),
            Look("wl_walkers", "People walking", "", "medium", "moment", "still", "still", "the walkers standing on the square",
                ("part", "agent"), ("sprite", "walkers"), ("size_cm", 3.5), ("speed_cm_s", 2.5), ("every_min_s", 12), ("every_max_s", 20)),
            Look("wl_golden", "In golden light", "transition", "heavy", "moment", "same", "still", "the region in its golden light, shown at once",
                ("part", "repaint"), ("look", "golden"), ("reveal", "sweep"), ("delay_s", 0)),
            Look("wl_colour", "In colour", "transition", "heavy", "moment", "same", "still", "the region in colour, shown at once",
                ("part", "repaint"), ("look", "colour"), ("reveal", "grid"), ("delay_s", 0), ("roles", "river,tree,sky")),
            Look("wl_window", "Window opens", "transition", "medium", "focus", "same", "still", "the window shown open",
                ("part", "hinged"), ("interior", true), ("close_on_unfocus", true), ("roles", "piece")),
        };

        public static List<EffectDefinition> Library(IReadOnlyList<EffectDefinition> wallLooks)
        {
            var own = (wallLooks ?? new EffectDefinition[0]).Where(l => l != null && !string.IsNullOrEmpty(l.id)).ToList();
            var result = Seed.Select(s => Merged(s, own.FirstOrDefault(o => o.id == s.id))).ToList();
            result.AddRange(own.Where(o => Seed.All(s => s.id != o.id)).Select(o => Merged(null, o)));
            return result;
        }

        private static EffectDefinition Merged(EffectDefinition seed, EffectDefinition own)
        {
            if (own == null) return seed;
            string part = (own.knobs ?? new List<ScopeCell>()).Concat(seed?.knobs ?? new List<ScopeCell>()).FirstOrDefault(k => k?.key == "part")?.value ?? "";
            if (!WallLifeLookRule.KitParts.Contains(part)) return own;
            var copy = Copy(own);
            copy.knobs = (own.knobs ?? new List<ScopeCell>()).Where(k => k != null && !WallLifeLookRule.IsLook(part, k.key)).ToList();
            return copy;
        }

        private static EffectDefinition Copy(EffectDefinition d) => UnityEngine.JsonUtility.FromJson<EffectDefinition>(UnityEngine.JsonUtility.ToJson(d));

        private static EffectDefinition Look(string id, string name, string motion, string cost, string cue, string calm, string reduced, string still,
            params (string Key, object Value)[] knobs) => new EffectDefinition
        {
            id = id, name = name, kind = WL, motion = motion, cost = cost, cue = cue, still = still, calm = Form(calm), reduced = Form(reduced),
            knobs = knobs.Select(k => new ScopeCell(k.Key, Text(k.Value))).ToList(),
        };

        private static LookForm Form(string f)
        {
            if (f == LookForms.Same || f == LookForms.Still) return new LookForm { kind = f };
            return new LookForm { kind = LookForms.Changes, changes = f.Split(';').Select(p => p.Split('=')).Select(p => new ScopeCell(p[0], p[1])).ToList() };
        }

        private static string Text(object v) => v is bool b ? (b ? "true" : "false") : v is double d ? d.ToString(CultureInfo.InvariantCulture)
            : v is int i ? i.ToString(CultureInfo.InvariantCulture) : v.ToString();
    }
}
