// Wall Life's looks as data: facts, knobs, checks, the director's use.
// Knobs: the "wall life" kind's knobs once (one Editor row serves every look); LookKnobs: those that are a look, which the kit's tokens own on a kit part (KitParts), so a wall's look never sets one (Problems names it); roles: the shapes a look plays on.
// Facts/UseFacts feed M2's gate and budget; Problems: undeclared knobs, ranges, no template, an unreachable Calm (decision 11, DropUnreachableCalm); LifeUseOf: what the director reads.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class WallLifeLookRule
    {
        public const string Kind = "wall life";

        public static readonly IReadOnlyList<string> Parts = new[] { "repaint", "flat", "hinged", "agent", "particles", "guest", "video", "flow", "layers", "sound", "glow" };

        public static readonly IReadOnlyList<LookKnob> Knobs = new[]
        {
            new LookKnob("part", "Template", KnobType.Word),
            new LookKnob("sprite", "Sprite", KnobType.Word, parts: new[] { "agent", "particles" }),
            new LookKnob("count", "How many", KnobType.Number, 1, 20, 1, "particles"),
            new LookKnob("speed_cm_s", "Speed (cm/s)", KnobType.Number, 0.5, 60, 0.5, "agent", "particles"),
            new LookKnob("size_cm", "Size (cm)", KnobType.Number, 1, 20, 0.5, "agent", "particles", "glow"),
            new LookKnob("every_min_s", "Every, from (s)", KnobType.Number, 2, 60, 1, "agent", "particles", "guest"),
            new LookKnob("every_max_s", "Every, to (s)", KnobType.Number, 2, 90, 1, "agent", "particles", "guest"),
            new LookKnob("delay_s", "Delay (s)", KnobType.Number, 0, 5, 0.1),
            new LookKnob("edge", "Screen edge", KnobType.Word, parts: new[] { "guest" }),
            new LookKnob("stay_s", "Stays (s)", KnobType.Number, 0.5, 10, 0.5, "guest"),
            new LookKnob("hide_on_card", "Hides on a card", KnobType.Switch, parts: new[] { "guest" }),
            new LookKnob("look", "Look", KnobType.Word, parts: new[] { "repaint" }),
            new LookKnob("reveal", "Reveal", KnobType.Word, parts: new[] { "repaint" }),
            new LookKnob("wipe_s", "Wipe (s)", KnobType.Number, 0, 6, 0.1, "repaint"),
            new LookKnob("feather_cm", "Feather (cm)", KnobType.Number, 0, 10, 0.5, "repaint", "video", "flow", "layers"),
            new LookKnob("strength", "Strength", KnobType.Number, 0, 1, 0.05, "repaint"),
            new LookKnob("subject", "Subject", KnobType.Word, parts: new[] { "flat" }),
            new LookKnob("color", "Colour", KnobType.Colour, parts: new[] { "flat" }),
            new LookKnob("amp_cm", "Sway (cm)", KnobType.Number, 0, 5, 0.1, "flat"),
            new LookKnob("speed", "Speed", KnobType.Number, 0.2, 3, 0.1, "flat"),
            new LookKnob("cover", "Covers the panel", KnobType.Switch, parts: new[] { "flat" }),
            new LookKnob("angle_deg", "Angle (deg)", KnobType.Number, 0, 120, 5, "hinged"),
            new LookKnob("dur_s", "Duration (s)", KnobType.Number, 0, 3, 0.1, "hinged"),
            new LookKnob("interior", "Shows the inside", KnobType.Switch, parts: new[] { "hinged" }),
            new LookKnob("close_on_unfocus", "Closes with the card", KnobType.Switch, parts: new[] { "hinged" }),
            new LookKnob("grout", "Grout re-laid", KnobType.Switch, parts: new[] { "video", "flow" }),
            new LookKnob("palette_lock", "Palette lock", KnobType.Number, 0, 1, 0.05, "video", "flow"),
            new LookKnob("cross_s", "Grows from the wall (s)", KnobType.Number, 0, 3, 0.1, "video"),
            new LookKnob("field", "Flow", KnobType.Word, parts: new[] { "flow" }),
            new LookKnob("period_s", "Flow cycle (s)", KnobType.Number, 1, 20, 0.5, "flow"),
            new LookKnob("flow_cm", "Flow reach (cm)", KnobType.Number, 0, 2, 0.05, "flow"),
            new LookKnob("vol", "Volume (%)", KnobType.Number, 0, 100, 5, "sound"),
            new LookKnob("flicker", "Flicker", KnobType.Number, 0, 1, 0.02, "glow"),
            new LookKnob("flicker_hz", "Flicker rate (Hz)", KnobType.Number, 0, 3, 0.1, "glow"),
            new LookKnob("roles", "Plays on (roles)", KnobType.Word, parts: new[] { "repaint", "flat", "hinged", "flow", "glow" }),
        };

        public static readonly IReadOnlyList<string> LookKnobs = new[]
        {
            "color", "feather_cm", "strength", "wipe_s", "flicker", "flicker_hz", "size_cm", "speed_cm_s", "amp_cm", "speed", "period_s", "flow_cm",
            "palette_lock", "angle_deg", "dur_s", "cross_s",
        };

        public static readonly IReadOnlyList<string> KitParts = new[] { "repaint", "flat", "hinged", "flow", "glow" };

        public static bool IsLook(string part, string knob) => KitParts.Contains(part ?? "") && LookKnobs.Contains(knob ?? "");

        public static LookKnob KnobOf(string key) => Knobs.FirstOrDefault(k => k.Key == key);

        public const string TierFull = "full", TierStill = "still", TierOff = "off";

        public static string TierForm(IReadOnlyList<WallLifeKindRecord> kinds, string part, DeviceTier tier)
        {
            var k = kinds?.FirstOrDefault(x => x != null && x.part == part);
            if (k == null || k.tiers == null) return TierFull;
            string f = tier == DeviceTier.Low ? k.tiers.low : tier == DeviceTier.Mid ? k.tiers.mid : k.tiers.high;
            return f == TierStill || f == TierOff ? f : TierFull;
        }

        public static EffectLookFacts Facts(EffectDefinition look)
        {
            var f = new EffectLookFacts
            {
                Id = look.id ?? "", Name = look.name ?? "", Kind = look.kind ?? "", Motion = look.motion ?? "",
                Calm = FormOf(look.calm), Reduced = FormOf(look.reduced), Still = look.still ?? "", Cost = look.cost ?? "", Cue = look.cue ?? "",
            };
            foreach (var k in look.knobs ?? new List<ScopeCell>())
                if (k != null && !string.IsNullOrEmpty(k.key)) f.Knobs[k.key] = k.value ?? "";
            return f;
        }

        public static EffectFormDecl FormOf(LookForm form)
        {
            switch (form?.kind ?? "")
            {
                case LookForms.Same: return EffectFormDecl.Same;
                case LookForms.Still: return EffectFormDecl.Still;
                case LookForms.Changes:
                    var changes = (form.changes ?? new List<ScopeCell>()).Where(c => c != null && !string.IsNullOrEmpty(c.key)).Select(c => (c.key, c.value ?? "")).ToArray();
                    return changes.Length > 0 ? EffectFormDecl.Change(changes) : EffectFormDecl.Same;
                default: return EffectFormDecl.Missing;
            }
        }

        public static EffectUseFacts UseFacts(EffectUse use, bool whenFitsHome) => new EffectUseFacts
        {
            Id = use.id ?? "", Look = use.look ?? "", Intensity = use.intensity ?? "", Cue = use.cue ?? "",
            Placement = use.placement?.anchor ?? "", WhenFitsHome = whenFitsHome,
        };

        public static bool CalmReachable(EffectLookFacts look) =>
            EffectGateRule.Gate(look, new MotionResolved(false, true, MotionReason.Wall), ReducedTransition.Fade).Form == EffectForm.Calm;

        public static List<string> Problems(IReadOnlyList<EffectDefinition> looks)
        {
            var result = new List<string>();
            foreach (var l in looks ?? new List<EffectDefinition>())
            {
                if (l == null || l.kind != Kind) continue;
                string n = string.IsNullOrEmpty(l.name) ? l.id : l.name;
                var facts = Facts(l);
                facts.Knobs.TryGetValue("part", out var part);
                if (string.IsNullOrEmpty(part)) result.Add(n + ": no template");
                else if (!Parts.Contains(part)) result.Add(n + ": no such template \"" + part + "\"");
                foreach (var kv in facts.Knobs)
                {
                    var decl = KnobOf(kv.Key);
                    if (decl == null)
                    {
                        result.Add(n + ": the knob " + kv.Key + " is not a Wall Life knob");
                        continue;
                    }
                    if (IsLook(part, kv.Key))
                    {
                        result.Add(n + ": " + decl.Word + " is a look: the Wall life kit's tokens own it (App > 1.2.7 Wall life kit)");
                        continue;
                    }
                    if (decl.Type != KnobType.Number) continue;
                    if (!double.TryParse(kv.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) result.Add(n + ": " + decl.Word + " is not a number");
                    else if (v < decl.Min || v > decl.Max)
                        result.Add(n + ": " + decl.Word + " " + kv.Value + " is outside " + Num(decl.Min) + " to " + Num(decl.Max));
                }
                if (facts.Calm.Kind == EffectFormKind.Changes && !CalmReachable(facts))
                    result.Add(n + ": its Calm values never play (Calm stills every loop): its Calm form is still");
            }
            return result;
        }

        public static bool DropUnreachableCalm(EffectDefinition look)
        {
            if (look == null || look.calm == null || look.calm.kind != LookForms.Changes || CalmReachable(Facts(look))) return false;
            look.calm = new LookForm { kind = LookForms.Still };
            return true;
        }

        public static LifeUse LifeUseOf(EffectUse use, EffectLookFacts look, EffectGate gate, string place, double startS, double pathCm, double spanCm)
        {
            var k = look.Knobs ?? new Dictionary<string, string>();
            string part = k.TryGetValue("part", out var p) ? p : "";
            string cue = !string.IsNullOrEmpty(use.cue) ? use.cue : look.Cue ?? "";
            double N(string key) => k.TryGetValue(key, out var s) && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : 0;
            bool B(string key, bool fallback) => k.TryGetValue(key, out var s) ? s == "true" : fallback;
            return new LifeUse
            {
                Id = use.id ?? "",
                Place = place ?? "",
                Trigger = WallLifeTriggerRule.Trigger(part, cue),
                Showcase = WallLifeTriggerRule.Showcase(look),
                Still = gate.Form == EffectForm.Still,
                RunS = WallLifeTriggerRule.RunS(part, k, pathCm, spanCm),
                StartS = startS + N("delay_s"),
                EveryMinS = N("every_min_s"),
                EveryMaxS = N("every_max_s"),
                HideOnCard = B("hide_on_card", false),
                WipeS = part == "repaint" ? N("wipe_s") : 0,
                DurS = part == "hinged" ? N("dur_s") : 0,
                CloseOnUnfocus = B("close_on_unfocus", true),
            };
        }

        private static string Num(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
    }
}
