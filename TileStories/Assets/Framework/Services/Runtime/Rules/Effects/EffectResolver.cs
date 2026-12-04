// The resolver: the one place a played effect's values come from
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TileStories.Services
{
    // A played effect (the Lab's resolved look with its fx {form, how, cue, intensity, placement}): its form, its knobs as they play,
    // and its timing and easing names
    public sealed class ResolvedEffect
    {
        public string Look = "";
        public EffectForm Form;
        public MotionForm How;
        public string Cue = "";
        public string Intensity = "normal";
        public string Placement = "";
        public Dictionary<string, string> Knobs = new Dictionary<string, string>();

        // The look's "ease" knob as Unity's EasingMode name (MotionRule.EaseName); "" when the look has none
        public string Ease => Knobs.TryGetValue("ease", out var e) ? MotionRule.EaseName(e) : "";

        // A knob as a number (invariant), or the fallback
        public double Number(string knob, double fallback = 0) =>
            Knobs.TryGetValue(knob, out var v) && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : fallback;
    }

    // The resolver (the Lab's core/effects.js effectResolve; Unity's EffectResolver): the one place a played effect's values come from.
    // The look's knobs, with its quieter form's changes when the gate picks Calm or Reduced; a wall use's intensity on its strength knobs
    // (a card use takes none); the duration knob's "fade" becomes Under Reduce Motion's fade in ms (0 under Cuts). Pure: the library,
    // the use, the resolved motion, Under Reduce Motion and its fade (the theme's token) are arguments. A use whose look the library
    // lacks resolves to null.
    public static class EffectResolver
    {
        public const string Fade = "fade";

        public static ResolvedEffect Resolve(IEnumerable<EffectLookFacts> library, EffectUseFacts use, MotionResolved motion,
            ReducedTransition reduced, double fadeMs, EffectForm? floor = null)
        {
            var look = Find(library, use?.Look);
            if (look == null) return null;
            var kind = EffectKinds.Find(look.Kind);
            var gate = EffectGateRule.Gate(look, motion, reduced, floor);
            var knobs = new Dictionary<string, string>(look.Knobs ?? new Dictionary<string, string>());
            if (gate.Form == EffectForm.Calm || gate.Form == EffectForm.Reduced)
            {
                var decl = EffectGateRule.DeclOf(look, gate.Form);
                if (decl.Kind == EffectFormKind.Changes)
                    foreach (var c in decl.Changes) knobs[c.Key] = c.Value;
            }
            string intensity = kind.Surface == EffectSurface.Wall && !string.IsNullOrEmpty(use.Intensity) && EffectKinds.Intensity.ContainsKey(use.Intensity)
                ? use.Intensity : "normal";
            double factor = EffectKinds.Intensity[intensity];
            foreach (var n in kind.StrengthKnobs)
                if (knobs.TryGetValue(n, out var v) && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var d))
                    knobs[n] = (Math.Floor(d * factor * 100 + 0.5) / 100).ToString(CultureInfo.InvariantCulture);
            if (kind.DurKnob != null && knobs.TryGetValue(kind.DurKnob, out var dur) && dur == Fade)
                knobs[kind.DurKnob] = (gate.How == MotionForm.Cut ? 0 : fadeMs).ToString(CultureInfo.InvariantCulture);
            return new ResolvedEffect
            {
                Look = look.Id,
                Form = gate.Form,
                How = gate.How,
                Cue = !string.IsNullOrEmpty(use.Cue) ? use.Cue : look.Cue ?? "",
                Intensity = intensity,
                Placement = use.Placement ?? "",
                Knobs = knobs,
            };
        }

        public static EffectLookFacts Find(IEnumerable<EffectLookFacts> library, string id)
        {
            if (library == null || string.IsNullOrEmpty(id)) return null;
            foreach (var l in library)
                if (l != null && l.Id == id) return l;
            return null;
        }
    }
}
