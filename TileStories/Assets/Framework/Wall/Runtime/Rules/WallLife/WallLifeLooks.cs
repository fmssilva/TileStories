// The app library's Wall Life looks: the Lab's wl_* looks as the framework's seed
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // The Wall Life looks every wall starts from (the Lab's D.effects.looks of kind "wall life", src/core/effects.js; Editor 5.2
    // library.media-looks.looks-by-kind). A wall's own wall-life.json looks win by id (Library: the seed, then the wall's). M2 decision 11
    // is applied: the six loops whose Calm values never play (the ships, the two flows, the lanterns, the carriage, the walkers) carry
    // Calm "still" (WallLifeLookRule.DropUnreachableCalm). Read only: a writer copies a look before changing it.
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
                ("part", "flat"), ("subject", "curtain"), ("color", "243,230,200"), ("amp_cm", 1.2), ("speed", 1), ("cover", true)),
            Look("wl_night", "Night repaint", "transition", "heavy", "view", "same", "wipe_s=0", "the repainted panel, shown at once",
                ("part", "repaint"), ("look", "night"), ("reveal", "brush"), ("wipe_s", 2.4), ("feather_cm", 2), ("strength", 0.9), ("delay_s", 0)),
            Look("wl_living", "Living panel", "", "heavy", "view", "same", "still", "the panel as it is (frame 0 is the wall)",
                ("part", "video"), ("feather_cm", 2), ("grout", true), ("palette_lock", 0.6), ("cross_s", 0.6)),
            Look("wl_flow_sky", "The sky breathes", "", "medium", "view", "still", "still", "the sky as it is",
                ("part", "flow"), ("field", "clouds"), ("period_s", 6), ("flow_cm", 0.8), ("feather_cm", 4), ("grout", true), ("palette_lock", 0.15)),
            Look("wl_flow_river", "The river flows", "", "medium", "view", "still", "still", "the river as it is",
                ("part", "flow"), ("field", "water"), ("period_s", 4), ("flow_cm", 0.35), ("feather_cm", 3), ("grout", true), ("palette_lock", 0.15)),
            Look("wl_layers", "Depth layers", "", "medium", "view", "same", "same", "the layers flat on the wall", ("part", "layers"), ("feather_cm", 1)),
            Look("wl_sound", "A sound on a region", "", "light", "view", "same", "same", "the sound as it is (a sound is not motion)", ("part", "sound"), ("vol", 70)),
            Look("wl_lanterns", "Lanterns", "", "light", "time", "still", "flicker=0", "the lanterns lit, steady",
                ("part", "glow"), ("size_cm", 1.6), ("flicker_hz", 0.4), ("flicker", 0.18)),
            Look("wl_carriage", "A carriage crosses", "", "medium", "view", "still", "still", "hidden (a repeating row always hides)",
                ("part", "agent"), ("sprite", "carriage"), ("size_cm", 5), ("speed_cm_s", 2), ("every_min_s", 10), ("every_max_s", 18)),
            Look("wl_walkers", "People walking", "", "medium", "moment", "still", "still", "the walkers standing on the square",
                ("part", "agent"), ("sprite", "walkers"), ("size_cm", 3.5), ("speed_cm_s", 2.5), ("every_min_s", 12), ("every_max_s", 20)),
            Look("wl_golden", "In golden light", "transition", "heavy", "moment", "same", "wipe_s=0", "the region in its golden light, shown at once",
                ("part", "repaint"), ("look", "golden"), ("reveal", "sweep"), ("wipe_s", 3), ("feather_cm", 3), ("strength", 0.85), ("delay_s", 0)),
            Look("wl_colour", "In colour", "transition", "heavy", "moment", "same", "wipe_s=0", "the region in colour, shown at once",
                ("part", "repaint"), ("look", "colour"), ("reveal", "grid"), ("wipe_s", 3.2), ("feather_cm", 2), ("strength", 1), ("delay_s", 0)),
            Look("wl_window", "Window opens", "transition", "medium", "focus", "same", "dur_s=0", "the window shown open",
                ("part", "hinged"), ("angle_deg", 70), ("dur_s", 0.9), ("interior", true), ("close_on_unfocus", true)),
        };

        // The wall's library: the seed, each look the wall's own document holds replacing the seed's of the same id, then the wall's new ones
        public static List<EffectDefinition> Library(IReadOnlyList<EffectDefinition> wallLooks)
        {
            var own = (wallLooks ?? new EffectDefinition[0]).Where(l => l != null && !string.IsNullOrEmpty(l.id)).ToList();
            var result = Seed.Select(s => own.FirstOrDefault(o => o.id == s.id) ?? s).ToList();
            result.AddRange(own.Where(o => Seed.All(s => s.id != o.id)));
            return result;
        }

        private static EffectDefinition Look(string id, string name, string motion, string cost, string cue, string calm, string reduced, string still,
            params (string Key, object Value)[] knobs) => new EffectDefinition
        {
            id = id, name = name, kind = WL, motion = motion, cost = cost, cue = cue, still = still, calm = Form(calm), reduced = Form(reduced),
            knobs = knobs.Select(k => new ScopeCell(k.Key, Text(k.Value))).ToList(),
        };

        // "same" | "still" | "knob=value;knob=value" (the changes)
        private static LookForm Form(string f)
        {
            if (f == LookForms.Same || f == LookForms.Still) return new LookForm { kind = f };
            return new LookForm { kind = LookForms.Changes, changes = f.Split(';').Select(p => p.Split('=')).Select(p => new ScopeCell(p[0], p[1])).ToList() };
        }

        private static string Text(object v) => v is bool b ? (b ? "true" : "false") : v is double d ? d.ToString(CultureInfo.InvariantCulture)
            : v is int i ? i.ToString(CultureInfo.InvariantCulture) : v.ToString();
    }
}
