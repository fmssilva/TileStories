// The Lab's wall as a test fixture: looks, uses and places
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The Lab's own wall, as its Node tests read it (test13e reads src/world/places.js and src/world/zones.js; test11w, test12q and
    // M2's test11v read src/core/effects.js): its plane, its seven places, its ten find zones, its Wall Life looks with their knobs and
    // forms as the Lab holds them, the wall's own uses and the palace's. Test data only: never a wall's.
    internal static class LabWallFixture
    {
        // D.wall.plane {w: 640, h: 441.5, pxcm: 3.8}: the photo's half-px, 3.8 a cm (1.68 m)
        public static WallPlaneData Plane() => WallUnits.FromLab(640, 441.5, 3.8);
        public static WallUnits Units() => new WallUnits(Plane());

        // The places (id, x, y, card, soon), read from world/places.js as test13e reads them
        public static List<WallPlaceFacts> Places() => new List<WallPlaceFacts>
        {
            new WallPlaceFacts("twin_tower_church", 536, 300, card: true, name: "The Twin-tower church"),
            new WallPlaceFacts("domed_church", 579, 124, card: true, name: "The Domed church"),
            new WallPlaceFacts("arched_gate", 267, 356, card: true, name: "The Arched gate"),
            new WallPlaceFacts("castle_hill", 252, 178, card: true, name: "Castle Hill"),
            new WallPlaceFacts("hilltop_convent", 149, 139, soon: true, name: "The Hilltop convent"),
            new WallPlaceFacts("arcaded_house", 160, 361, soon: true, name: "The Arcaded house"),
            new WallPlaceFacts("ribeira_palace", 395, 357, card: true, name: "The Ribeira Palace"),
        };

        // The finds (id, tag, box), read from world/zones.js as test13e reads them: eight finds on ten zones
        public static List<ZoneData> Finds() => new List<ZoneData>
        {
            Find("zf_cross", "cross", 427, 345, 441, 368), Find("zf_boatman", "boatman", 608, 375, 634, 398),
            Find("zf_procession", "procession", 346, 334, 388, 350), Find("zf_dome", "dome", 483, 174, 499, 204),
            Find("zf_fence", "fence", 310, 397, 388, 420), Find("zf_walkers", "walkers", 412, 396, 440, 414),
            Find("zf_carriage", "carriage", 24, 333, 61, 349), Find("zf_belltower", "belltower", 144, 126, 157, 140),
            Find("zf_cross_2", "cross", 144, 222, 157, 237), Find("zf_walkers_2", "walkers", 132, 331, 154, 345),
        };

        public static ZoneData Find(string id, string tag, float x0, float y0, float x1, float y1) => new ZoneData
        {
            id = id, kind = ZoneKinds.Find, find = tag,
            shape = new WallShape { type = "rect", knots = new List<WallKnot> { new WallKnot(x0, y0), new WallKnot(x1, y1) } },
        };

        public static ZoneData Section(string id, string en, float x0, float x1, float h) => new ZoneData
        {
            id = id, kind = ZoneKinds.Section, name = new List<ScopeCell> { new ScopeCell("en", en) },
            shape = new WallShape { type = "rect", knots = new List<WallKnot> { new WallKnot(x0, 0), new WallKnot(x1, h) } },
        };

        public static List<ScopeCell> T(string en, string pt) => new List<ScopeCell> { new ScopeCell("en", en), new ScopeCell("pt", pt) };

        // A look record: a form is "same", "still", "" (missing) or "knob=value;knob=value" (its changes)
        public static EffectDefinition Look(string id, string name, string kind, string motion, string cost, string cue, string calm, string reduced,
            string still, params (string Key, object Value)[] knobs) => new EffectDefinition
        {
            id = id, name = name, kind = kind, motion = motion ?? "", cost = cost, cue = cue, still = still,
            calm = Form(calm), reduced = Form(reduced),
            knobs = knobs.Select(k => new ScopeCell(k.Key, Text(k.Value))).ToList(),
        };

        public static LookForm Form(string f)
        {
            if (f == null || f == "") return new LookForm();
            if (f == LookForms.Same || f == LookForms.Still) return new LookForm { kind = f };
            return new LookForm { kind = LookForms.Changes, changes = f.Split(';').Select(p => p.Split('=')).Select(p => new ScopeCell(p[0], p[1])).ToList() };
        }

        private static string Text(object v) => v is bool b ? (b ? "true" : "false") : v is double d ? d.ToString(CultureInfo.InvariantCulture) : v is int i ? i.ToString(CultureInfo.InvariantCulture) : v.ToString();

        private const string WL = "wall life";

        // D.effects.looks of kind "wall life" (src/core/effects.js), as the Lab holds them: six of them carry Calm values M2 decision 11
        // makes unreachable (the ships, the two flows, the lanterns, the carriage, the walkers); plus the palace's 3D and a map layer
        public static List<EffectDefinition> Looks() => new List<EffectDefinition>
        {
            Look("wl_birds", "Birds over the roofs", WL, "", "medium", "view", "still", "still", "hidden (a repeating row always hides)",
                ("part", "particles"), ("sprite", "birds"), ("count", 7), ("speed_cm_s", 30), ("every_min_s", 6), ("every_max_s", 11)),
            Look("wl_guest", "Mascot peek", WL, "", "light", "view", "still", "still", "hidden (a screen guest always hides)",
                ("part", "guest"), ("edge", "right"), ("stay_s", 2.5), ("hide_on_card", true), ("every_min_s", 14), ("every_max_s", 22)),
            Look("wl_tram", "Tram passes", WL, "", "medium", "view", "still", "still", "hidden (a repeating row always hides)",
                ("part", "agent"), ("sprite", "tram"), ("size_cm", 6), ("speed_cm_s", 22), ("every_min_s", 6), ("every_max_s", 12)),
            Look("wl_ships", "Ships at the quay", WL, "", "medium", "step", "speed_cm_s=0.6", "still", "the ship standing at the quay",
                ("part", "agent"), ("sprite", "ship"), ("size_cm", 6), ("speed_cm_s", 1), ("every_min_s", 8), ("every_max_s", 14)),
            Look("wl_curtain", "Curtain in the wind", WL, "", "light", "view", "still", "still", "a still frame",
                ("part", "flat"), ("subject", "curtain"), ("color", "243,230,200"), ("amp_cm", 1.2), ("speed", 1), ("cover", true)),
            Look("wl_night", "Night repaint", WL, "transition", "heavy", "view", "same", "wipe_s=0", "the repainted panel, shown at once",
                ("part", "repaint"), ("look", "night"), ("reveal", "brush"), ("wipe_s", 2.4), ("feather_cm", 2), ("strength", 0.9), ("delay_s", 0)),
            Look("wl_living", "Living panel", WL, "", "heavy", "view", "same", "still", "the panel as it is (frame 0 is the wall)",
                ("part", "video"), ("feather_cm", 2), ("grout", true), ("palette_lock", 0.6), ("cross_s", 0.6)),
            Look("wl_flow_sky", "The sky breathes", WL, "", "medium", "view", "flow_cm=0.4", "still", "the sky as it is",
                ("part", "flow"), ("field", "clouds"), ("period_s", 6), ("flow_cm", 0.8), ("feather_cm", 4), ("grout", true), ("palette_lock", 0.15)),
            Look("wl_flow_river", "The river flows", WL, "", "medium", "view", "flow_cm=0.18", "still", "the river as it is",
                ("part", "flow"), ("field", "water"), ("period_s", 4), ("flow_cm", 0.35), ("feather_cm", 3), ("grout", true), ("palette_lock", 0.15)),
            Look("wl_layers", "Depth layers", WL, "", "medium", "view", "same", "same", "the layers flat on the wall", ("part", "layers"), ("feather_cm", 1)),
            Look("wl_sound", "A sound on a region", WL, "", "light", "view", "same", "same", "the sound as it is (a sound is not motion)", ("part", "sound"), ("vol", 70)),
            Look("wl_lanterns", "Lanterns", WL, "", "light", "time", "flicker=0", "flicker=0", "the lanterns lit, steady",
                ("part", "glow"), ("size_cm", 1.6), ("flicker_hz", 0.4), ("flicker", 0.18)),
            Look("wl_carriage", "A carriage crosses", WL, "", "medium", "view", "speed_cm_s=1.5", "still", "hidden (a repeating row always hides)",
                ("part", "agent"), ("sprite", "carriage"), ("size_cm", 5), ("speed_cm_s", 2), ("every_min_s", 10), ("every_max_s", 18)),
            Look("wl_walkers", "People walking", WL, "", "medium", "moment", "speed_cm_s=1.8", "still", "the walkers standing on the square",
                ("part", "agent"), ("sprite", "walkers"), ("size_cm", 3.5), ("speed_cm_s", 2.5), ("every_min_s", 12), ("every_max_s", 20)),
            Look("wl_golden", "In golden light", WL, "transition", "heavy", "moment", "same", "wipe_s=0", "the region in its golden light, shown at once",
                ("part", "repaint"), ("look", "golden"), ("reveal", "sweep"), ("wipe_s", 3), ("feather_cm", 3), ("strength", 0.85), ("delay_s", 0)),
            Look("wl_colour", "In colour", WL, "transition", "heavy", "moment", "same", "wipe_s=0", "the region in colour, shown at once",
                ("part", "repaint"), ("look", "colour"), ("reveal", "grid"), ("wipe_s", 3.2), ("feather_cm", 2), ("strength", 1), ("delay_s", 0)),
            Look("wl_window", "Window opens", WL, "transition", "medium", "focus", "same", "dur_s=0", "the window shown open",
                ("part", "hinged"), ("angle_deg", 70), ("dur_s", 0.9), ("interior", true), ("close_on_unfocus", true)),
            Look("m3_rise", "The lost building rises", "model on wall", "", "light", "view", "rise=fade", "still", "the model standing at its place, risen",
                ("rotate", true), ("rise", "rise"), ("rise_s", 1.6)),
            Look("ml_streets", "Today's streets", "map layer", "", "light", "button", "glow_pt=0;dim=0.15;reveal=fade", "reveal=fade;reveal_s=fade",
                "the streets standing, no reveal", ("layer", "streets"), ("glow_pt", 12), ("dim", 0.3), ("reveal", "river"), ("reveal_s", 2.4)),
        };

        public static readonly string[] UnreachableCalm = { "wl_ships", "wl_flow_sky", "wl_flow_river", "wl_lanterns", "wl_carriage", "wl_walkers" };

        public static EffectUse Use(string id, string name, string look, string cue, string anchor = "", params TileStories.Data.TimeTag[] when) => new EffectUse
        {
            id = id, name = name, look = look, intensity = "normal", cue = cue, placement = new EffectPlacement { anchor = anchor }, when = when.ToList(),
        };

        // D.wall.onWall: the birds, the guest, the sky, the carriage until 1755, the lanterns at dusk and night until 1755, today's streets
        public static List<EffectUse> WallUses() => new List<EffectUse>
        {
            Use("ow1", "Birds over the roofs", "wl_birds", "view", "the roofs"),
            Use("ow2", "Mascot peek", "wl_guest", "view", "the screen's right edge"),
            Use("ow3", "The sky breathes", "wl_flow_sky", "view", "the sky row"),
            Use("ow4", "The carriage", "wl_carriage", "view", "the quay at the left", Years(to: "1755")),
            Use("ow_lanterns", "Lanterns on the ships", "wl_lanterns", "time", "the ships and the quay", Years(to: "1755"),
                new TileStories.Data.TimeTag { axis = "day", stops = new List<string> { "dusk", "night" } }),
            Use("ow_streets", "Today's streets", "ml_streets", "button", "the whole wall"),
        };

        // The palace's On the wall (world/places.js rp1-rp6; the Panorama kit's paco_da_ribeira.json on_wall, its cue "tour_step" read as
        // the Lab's "step" and its When "years:..1755" as a tag)
        public static List<EffectUse> PalaceUses() => new List<EffectUse>
        {
            Use("rp1", "The palace rises", "m3_rise", "view"),
            Use("rp2", "Ships at the quay", "wl_ships", "step", "river"),
            Use("rp3", "The river, living", "wl_living", "view", "river"),
            Use("rp4", "The palace in depth", "wl_layers", "time", "palace_front", Years(to: "1755")),
            Use("rp5", "The palace in light", "wl_golden", "moment", "palace_front"),
            Use("rp6", "The palace in colour", "wl_colour", "moment", "palace_front"),
        };

        public static TileStories.Data.TimeTag Years(string from = "", string to = "") => new TileStories.Data.TimeTag { axis = "years", from = from, to = to };
    }
}
