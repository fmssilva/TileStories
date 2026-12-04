// Wall Life's looks as data: facts, knobs, checks, a use for the director
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // Wall Life's looks as data (wall-life.json; Editor nodes 5.2 library.media-looks.looks-by-kind, 3.1.5 and 3.3.5): the records read
    // into M2's effect rules, the knobs the "wall life" kind declares once, and the checks the build runs beside M2's EffectBudgetRule.
    //   - Facts / UseFacts: an EffectDefinition and an EffectUse as M2's EffectLookFacts and EffectUseFacts (M2's gate, resolver and
    //     budget read nothing else);
    //   - Knobs: the kind's knobs (key, word, type, range, the templates that read them): one generic Editor row serves every look;
    //   - Problems: a knob the kind does not declare, a number out of its range, no template, and a Calm form that never plays (M2
    //     decision 11: Calm stills every Wall Life loop, so a loop's Calm values are unreachable: its Calm form is "still");
    //   - LifeUseOf: what the director reads of one use, from the use, its look and M2's gate.
    // Lab origin: D.effects.looks and EFFECT_KINDS["wall life"].knobs (src/core/effects.js), EFFECT_LABELS, LOOKS_RANGE
    // (src/editor/looks.js), lifeUses and the reads inside lifeStates (src/world/wall-life.js).
    public static class WallLifeLookRule
    {
        public const string Kind = "wall life";

        public static readonly IReadOnlyList<string> Parts = new[] { "repaint", "flat", "hinged", "agent", "particles", "guest", "video", "flow", "layers", "sound", "glow" };

        // The "wall life" kind's knobs, declared once (the Lab's knob list, words and ranges). Kit changes, named in PORT_MAP section 9:
        // speed_cm_s from 0.5 (the Lab's range starts at 5, under its own ships, carriage and walkers); flicker and flicker_hz added (the
        // lanterns use them, the Lab's list lacks them); words for the knobs the Lab left unlabelled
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
        };

        public static LookKnob KnobOf(string key) => Knobs.FirstOrDefault(k => k.Key == key);

        // A kind's form on a phone's tier (Lab L3f lifeTierForm; EffectPolicy.life_kinds): Full plays it, Still its still form, Off
        // leaves it out. A part that is no kind (a file-played one: video, flow, layers, sound): Full
        public const string TierFull = "full", TierStill = "still", TierOff = "off";

        public static string TierForm(IReadOnlyList<WallLifeKindRecord> kinds, string part, DeviceTier tier)
        {
            var k = kinds?.FirstOrDefault(x => x != null && x.part == part);
            if (k == null || k.tiers == null) return TierFull;
            string f = tier == DeviceTier.Low ? k.tiers.low : tier == DeviceTier.Mid ? k.tiers.mid : k.tiers.high;
            return f == TierStill || f == TierOff ? f : TierFull;
        }

        // A look record as M2's EffectLookFacts (knobs as a flat map; each form's declaration)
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

        // A form record as M2's declaration ("" = missing; "changes" with no change reads as the knobs as they are)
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

        // A use record as M2's EffectUseFacts; whenFitsHome from WallTime's TimeTagRule.FitsHome(time, use.when) (the host's)
        public static EffectUseFacts UseFacts(EffectUse use, bool whenFitsHome) => new EffectUseFacts
        {
            Id = use.id ?? "", Look = use.look ?? "", Intensity = use.intensity ?? "", Cue = use.cue ?? "",
            Placement = use.placement?.anchor ?? "", WhenFitsHome = whenFitsHome,
        };

        // Does a look's declared Calm ever play: at Calm the gate gives the look's Calm form only when its motion kind keeps playing.
        // A loop's motion kind ("ambient loop") is off at Calm, so the gate stills it whatever its Calm form says
        public static bool CalmReachable(EffectLookFacts look) =>
            EffectGateRule.Gate(look, new MotionResolved(false, true, MotionReason.Wall), ReducedTransition.Fade).Form == EffectForm.Calm;

        // The checks of the wall's looks of kind "wall life" (English, naming the look; empty = none)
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

        // The Editor's migration for decision 11: a look whose Calm values never play gets Calm "still". True when it changed
        public static bool DropUnreachableCalm(EffectDefinition look)
        {
            if (look == null || look.calm == null || look.calm.kind != LookForms.Changes || CalmReachable(Facts(look))) return false;
            look.calm = new LookForm { kind = LookForms.Still };
            return true;
        }

        // What the director reads of one use: its trigger and run from its look's template and cue, the gate's still, its knobs.
        // pathCm: an agent's path length; spanCm: what particles cross (the use's box, else its section)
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
