// The flash cap: no Wall Life look flashes more than 3 times a second
using System.Collections.Generic;
using System.Globalization;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // The flash cap (WCAG 2.3.1 "three flashes or below"; _4.3, _4.5: the build refuses a look over it). A flash is a pair of opposing
    // luminance changes of at least 10 % (WCAG's general flash threshold): a knob pair that flickers (its depth 0..1 and its rate in Hz:
    // the glow's flicker and flicker_hz, a sine, so one flash per cycle) flashes rate times a second while its depth is 10 % or more.
    // Each form a look can play in is checked (Full, then Calm and Reduced with their changes; the still form does not move). Pure.
    public static class WallLifeFlashRule
    {
        public const double MaxPerSecond = 3;

        // WCAG's general flash threshold: a change of 10 % of the luminance or more
        public const double MinDepth = 0.1;

        // The knob pairs that flicker: (depth, rate in Hz)
        public static readonly IReadOnlyList<(string Depth, string Hz)> Flickers = new[] { ("flicker", "flicker_hz") };

        // The flashes a second of a look's knobs as they play
        public static double PerSecond(IReadOnlyDictionary<string, string> knobs)
        {
            double most = 0;
            foreach (var (depth, hz) in Flickers)
            {
                double d = Num(knobs, depth), f = Num(knobs, hz);
                if (d >= MinDepth && f > most) most = f;
            }
            return most;
        }

        // The flashes a second of a look in one form (Still: none)
        public static double PerSecond(EffectLookFacts look, EffectForm form)
        {
            if (look == null || form == EffectForm.Still) return 0;
            var knobs = new Dictionary<string, string>(look.Knobs ?? new Dictionary<string, string>());
            if (form != EffectForm.Full)
            {
                var decl = EffectGateRule.DeclOf(look, form);
                if (decl.Kind == EffectFormKind.Still) return 0;
                if (decl.Kind == EffectFormKind.Changes)
                    foreach (var c in decl.Changes) knobs[c.Key] = c.Value;
            }
            return PerSecond(knobs);
        }

        // The looks over the cap, one English line each naming the look and its form ([] = none)
        public static List<string> Problems(IReadOnlyList<EffectDefinition> looks)
        {
            var result = new List<string>();
            foreach (var l in looks ?? new EffectDefinition[0])
            {
                if (l == null) continue;
                var facts = WallLifeLookRule.Facts(l);
                foreach (var form in new[] { EffectForm.Full, EffectForm.Calm, EffectForm.Reduced })
                {
                    double n = PerSecond(facts, form);
                    if (n > MaxPerSecond)
                    {
                        result.Add((string.IsNullOrEmpty(l.name) ? l.id : l.name) + ": flashes " + n.ToString("0.##", CultureInfo.InvariantCulture)
                            + " times a second at " + form + " (at most " + MaxPerSecond + ": faster flashing can trigger seizures)");
                        break;
                    }
                }
            }
            return result;
        }

        private static double Num(IReadOnlyDictionary<string, string> knobs, string key) =>
            knobs != null && knobs.TryGetValue(key, out var s) && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : 0;
    }
}
