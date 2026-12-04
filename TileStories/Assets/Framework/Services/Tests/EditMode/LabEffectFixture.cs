// The Lab's own looks and uses, as the effect tests read them
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Lab's own looks and the wall's uses the tests read (core/state.js D.blocks.motions / effects, core/effects.js D.effects.looks
    // and D.wall.onWall; test11v, test13z): a look of most kinds, with its knobs, forms, still, cost and cue as the Lab holds them.
    // Test data only: never a wall's.
    internal static class LabEffectFixture
    {
        public static readonly MotionResolved Follow = new MotionResolved(false, false, MotionReason.None);
        public static readonly MotionResolved Calm = new MotionResolved(false, true, MotionReason.Wall);
        public static readonly MotionResolved Reduced = new MotionResolved(true, false, MotionReason.Wall);

        public static EffectLookFacts Look(string id, string name, string kind, string cost, string cue, EffectFormDecl calm, EffectFormDecl reduced,
            string still, params (string, string)[] knobs)
        {
            var l = new EffectLookFacts { Id = id, Name = name, Kind = kind, Cost = cost, Cue = cue, Calm = calm, Reduced = reduced, Still = still };
            foreach (var k in knobs) l.Knobs[k.Item1] = k.Item2;
            return l;
        }

        private static readonly EffectFormDecl Same = EffectFormDecl.Same, Still = EffectFormDecl.Still;

        public static List<EffectLookFacts> Looks()
        {
            var mkFound = Look("mk_found", "Found ring", "marker effect", "light", "button", Same,
                EffectFormDecl.Change(("style", "blink"), ("count", "1"), ("dur", "fade")), "the pin, unchanged",
                ("style", "ring"), ("count", "2"), ("spread", "space-6"), ("dur", "long"));
            mkFound.Motion = "feedback";
            var night = Look("wl_night", "Night repaint", "wall life", "heavy", "view", Same, EffectFormDecl.Change(("wipe_s", "0")),
                "the repainted panel, shown at once", ("part", "repaint"), ("look", "night"), ("reveal", "brush"), ("wipe_s", "2.4"), ("strength", "0.9"));
            night.Motion = "transition";
            return new List<EffectLookFacts>
            {
                Look("rise", "Rise", "entrance", "light", "view", Same,
                    EffectFormDecl.Change(("from", "none"), ("dist", "0"), ("rot", "0"), ("stagger", "0"), ("pieces", "whole"), ("dur", "fade")),
                    "the part in its place", ("from", "below"), ("dist", "18"), ("dur", "420"), ("ease", "out"), ("stagger", "70"), ("pieces", "whole"), ("rot", "0")),
                Look("self_zoom", "Slow Zoom", "self", "light", "view", Still, Still, "the picture at rest", ("style", "zoom"), ("dur", "28000")),
                Look("e_wave", "Wave", "edge", "none", "card", Same, Same, "the strip itself (it never moves)", ("h", "30"), ("colour", "family")),
                Look("pt_glass", "Glass chip", "point", "none", "view", Same, EffectFormDecl.Change(("intro", "fade"), ("effect", "none")), "the marker at rest",
                    ("shape", "disc"), ("effect", "none"), ("effect_strength", "0.6"), ("intro", "pop")),
                Look("pt_medallion", "Medallion", "point", "light", "view", EffectFormDecl.Change(("effect", "none")),
                    EffectFormDecl.Change(("intro", "fade"), ("effect", "none")), "the marker at rest",
                    ("shape", "disc"), ("size_pt", "44"), ("effect", "halo"), ("effect_strength", "0.8"), ("intro", "pop")),
                Look("rg_soft", "Soft glow", "region", "light", "view", EffectFormDecl.Change(("motion.idle.preset", "none")),
                    EffectFormDecl.Change(("motion.intro.preset", "fade"), ("motion.intro.duration_s", "0.3"), ("motion.idle.preset", "none"), ("motion.focus.duration_s", "0")),
                    "the region drawn at rest, its intro done", ("motion.intro.preset", "draw_on"), ("motion.intro.duration_s", "0.9"), ("motion.idle.preset", "breathe")),
                Look("mk_pin", "Pin ring", "marker effect", "light", "view", Still, Still, "the pin at rest", ("period", "pulse"), ("strength", "1")),
                mkFound,
                Look("tap_floating", "Floating panels", "on tap", "light", "tap", EffectFormDecl.Change(("focus", "ring")), EffectFormDecl.Change(("focus", "ring")),
                    "the layout shown at once", ("focus", "pulse"), ("depth_cm", "10")),
                Look("wl_birds", "Birds over the roofs", "wall life", "medium", "view", Still, Still, "hidden (a repeating row always hides)",
                    ("part", "particles"), ("sprite", "birds"), ("count", "7")),
                Look("wl_guest", "Mascot peek", "wall life", "light", "view", Still, Still, "hidden (a screen guest always hides)", ("part", "guest")),
                Look("wl_flow_sky", "The sky breathes", "wall life", "medium", "view", EffectFormDecl.Change(("flow_cm", "0.4")), Still, "the sky as it is",
                    ("part", "flow"), ("field", "clouds"), ("flow_cm", "0.8")),
                Look("wl_flow_river", "The river flows", "wall life", "medium", "view", EffectFormDecl.Change(("flow_cm", "0.18")), Still, "the river as it is",
                    ("part", "flow"), ("field", "water"), ("flow_cm", "0.35")),
                Look("wl_carriage", "A carriage crosses", "wall life", "medium", "view", EffectFormDecl.Change(("speed_cm_s", "1.5")), Still,
                    "hidden (a repeating row always hides)", ("part", "agent"), ("sprite", "carriage"), ("speed_cm_s", "2")),
                Look("wl_living", "Living panel", "wall life", "heavy", "view", Same, Still, "the panel as it is (frame 0 is the wall)", ("part", "video")),
                Look("wl_layers", "Depth layers", "wall life", "medium", "view", Same, Same, "the layers flat on the wall", ("part", "layers")),
                Look("wl_lanterns", "Lanterns", "wall life", "light", "time", EffectFormDecl.Change(("flicker", "0")), EffectFormDecl.Change(("flicker", "0")),
                    "the lanterns lit, steady", ("part", "glow"), ("flicker", "0.18")),
                Look("wl_walkers", "People walking", "wall life", "medium", "moment", EffectFormDecl.Change(("speed_cm_s", "1.8")), Still,
                    "the walkers standing on the square", ("part", "agent"), ("speed_cm_s", "2.5")),
                night,
                Look("m3_rise", "The lost building rises", "model on wall", "light", "view", EffectFormDecl.Change(("rise", "fade")), Still,
                    "the model standing at its place, risen", ("rotate", "true"), ("rise", "rise"), ("rise_s", "1.6")),
                Look("ml_streets", "Today's streets", "map layer", "light", "button", EffectFormDecl.Change(("glow_pt", "0"), ("dim", "0.15"), ("reveal", "fade")),
                    EffectFormDecl.Change(("reveal", "fade"), ("reveal_s", "fade")), "the streets standing, no reveal",
                    ("layer", "streets"), ("glow_pt", "12"), ("dim", "0.3"), ("reveal", "river"), ("reveal_s", "2.4")),
                Look("tod_night", "Night", "time of day", "light", "time", Same, Same, "the painted night", ("grade.blend", "multiply"), ("grade.k", "0.82")),
            };
        }

        public static EffectUseFacts Use(string id, string look, string cue, string intensity = "normal", bool whenFitsHome = true) =>
            new EffectUseFacts { Id = id, Look = look, Cue = cue, Intensity = intensity, WhenFitsHome = whenFitsHome };

        // The wall's own uses (D.wall.onWall): the birds, the guest, the sky, the carriage; the lanterns cued Time and date (dusk and
        // night: not the wall at home); today's streets cued Button
        public static List<EffectUseFacts> WallUses() => new List<EffectUseFacts>
        {
            Use("ow1", "wl_birds", "view"), Use("ow2", "wl_guest", "view"), Use("ow3", "wl_flow_sky", "view"), Use("ow4", "wl_carriage", "view"),
            Use("ow_lanterns", "wl_lanterns", "time", whenFitsHome: false), Use("ow_streets", "ml_streets", "button"),
        };
    }
}
