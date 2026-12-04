// When and how long a Wall Life use plays
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Wall
{
    // When and how long a Wall Life use plays (the Lab's src/world/wall-life.js lifeTrigger, lifeShowcase, lifeRunLen; Editor nodes
    // 5.2 library.media-looks.looks-by-kind and 3.1.5 places.the-wall.on-the-wall.its-media-here).
    public static class WallLifeTriggerRule
    {
        // A particles run crosses its span plus this margin (the Lab's 60 units of its 3.8-a-cm wall)
        public const double ParticlesMarginCm = 60 / 3.8;

        // The template's way to play: a cue's moment, on focus, once at the reveal, a loop, a standing use, or every N-M s (Lab
        // lifeTrigger)
        public static LifeTrigger Trigger(string part, string cue)
        {
            if (cue == "step" || cue == "line" || cue == EffectKinds.CueMoment) return LifeTrigger.Cue;
            if (part == "hinged" || cue == "focus") return LifeTrigger.Focus;
            if (part == "repaint") return LifeTrigger.Reveal;
            if (part == "flat" || part == "video" || part == "flow") return LifeTrigger.Loop;
            if (part == "layers" || part == "sound" || part == "glow") return LifeTrigger.Stand;
            return LifeTrigger.Every;
        }

        // A showcase is a moment that transforms the wall (its look a transition: a repaint, a piece that opens); every other use is
        // a loop (Lab lifeShowcase)
        public static bool Showcase(EffectLookFacts look)
        {
            string motion = !string.IsNullOrEmpty(look?.Motion) ? look.Motion : EffectKinds.Find(look?.Kind)?.Motion;
            return motion == "transition";
        }

        // One run's length in seconds (Lab lifeRunLen), knobs in cm and seconds:
        //   an agent: its path's length at its speed, plus 0.6 s (4 s without a path); particles: their span at their speed;
        //   a guest: in 0.7 s, stays, out 0.7 s; a flat animation 4 s; a hinged piece opens and closes, plus 2 s; a repaint its wipe
        //   plus 4 s; anything else 2 s.
        // spanCm is what particles cross: the use's box, else its section (the Lab crossed its whole 1.7 m wall; a 23.9 m wall at
        // 30 cm/s would take 80 s: README decision 5)
        public static double RunS(string part, IReadOnlyDictionary<string, string> knobs, double pathCm, double spanCm)
        {
            double K(string k) => knobs != null && knobs.TryGetValue(k, out var v) && double.TryParse(v, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : 0;
            switch (part)
            {
                case "agent":
                    return pathCm > 0 && K("speed_cm_s") > 0 ? pathCm / K("speed_cm_s") + 0.6 : 4;
                case "particles":
                    return K("speed_cm_s") > 0 ? (spanCm + ParticlesMarginCm) / K("speed_cm_s") : 2;
                case "guest":
                    return 0.7 + K("stay_s") + 0.7;
                case "flat":
                    return 4;
                case "hinged":
                    return K("dur_s") * 2 + 2;
                case "repaint":
                    return K("wipe_s") + 4;
                default:
                    return 2;
            }
        }
    }
}
