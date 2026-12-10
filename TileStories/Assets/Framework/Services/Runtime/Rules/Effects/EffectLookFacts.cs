// What the effect rules read of a look and of a use
using System.Collections.Generic;

namespace TileStories.Services
{
    // How a look declares one of its quieter forms (the Lab's look.calm / look.reduced): missing (a problem), "same" (the knobs as they
    // are), "still" (it does not move: the still shows), or the knobs it changes ({dur: "fade"}: Under Reduce Motion's fade, 0 under Cuts)
    public enum EffectFormKind
    {
        Missing,
        Same,
        Still,
        Changes,
    }

    public sealed class EffectFormDecl
    {
        public static readonly EffectFormDecl Missing = new EffectFormDecl(EffectFormKind.Missing, null);
        public static readonly EffectFormDecl Same = new EffectFormDecl(EffectFormKind.Same, null);
        public static readonly EffectFormDecl Still = new EffectFormDecl(EffectFormKind.Still, null);

        public readonly EffectFormKind Kind;
        // The knobs it changes, by name (a nested knob by its dotted path, "motion.idle.preset"); empty unless Changes
        public readonly IReadOnlyDictionary<string, string> Changes;

        private EffectFormDecl(EffectFormKind kind, IReadOnlyDictionary<string, string> changes)
        {
            Kind = kind;
            Changes = changes ?? new Dictionary<string, string>();
        }

        public static EffectFormDecl Change(params (string Knob, string Value)[] changes)
        {
            var d = new Dictionary<string, string>();
            foreach (var c in changes) d[c.Knob] = c.Value;
            return new EffectFormDecl(EffectFormKind.Changes, d);
        }
    }

    // What the effect rules read of a look (the Lab's EffectDefinition: core/effects.js looks, the card's motions and effects, the
    // mascot's gestures). The host fills it from the look's own record (M3's wall-life.json, the card library), as the theme's cells
    // are read into the profile's plain inputs. Knob values are strings (numbers in the invariant form), keyed by name; a nested knob by
    // its dotted path ("line.width_cm").
    public sealed class EffectLookFacts
    {
        public string Id = "";
        public string Name = "";
        // Its kind (EffectKinds.All's name)
        public string Kind = "";
        // Its own motion kind, over its kind's ("feedback" for a marker's found ring); null or "" = its kind's
        public string Motion;
        public Dictionary<string, string> Knobs = new Dictionary<string, string>();
        public EffectFormDecl Calm = EffectFormDecl.Missing;
        public EffectFormDecl Reduced = EffectFormDecl.Missing;
        // What its still shows, in words ("the marker at rest"); "" = none (a problem)
        public string Still = "";
        // Its cost class (EffectKinds.CostPoints)
        public string Cost = "";
        // Its default cue (EffectKinds.Cues)
        public string Cue = "";
    }

    // What the effect rules read of a use (the Lab's EffectUse, "Media here": {look, intensity, placement, cue}; a card's pick is its
    // look alone). Another look is a new named look, never a value of the look overridden here
    public sealed class EffectUseFacts
    {
        public string Id = "";
        public string Look = "";
        // "soft" | "normal" | "strong" (the wall only); "" = Normal
        public string Intensity = "";
        // Its own cue; "" = its look's
        public string Cue = "";
        // Where it sits (the anchor's words), for the player
        public string Placement = "";
        // Its When fits the wall at home (WallTime's whenFitsHome); true for a use with no When. A use cued Time and date whose When
        // does not fit plays only once the visitor moves the wall's time: it counts alone
        public bool WhenFitsHome = true;
    }
}
