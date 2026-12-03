// On tap's idle motion: the float's gentle loop, gated like every loop
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // The open float's idle loop (the Lab's src/world/on-tap-compose.js tcpIdle, tcpHeld, and core/effects.js's kind "idle", round L2b;
    // Editor 1.3.5 Compose › Idle motion, its passive rows: the idle's caps). Never a loop of its own: Bob and Sway are effect looks of kind
    // "idle" (motion kind "idle": play, play, still), gated like every loop (M2's EffectGateRule, with the frame guard's floor:
    // EffectGuardRule.FormFor("idle", steps)), and one of the policy's loops in view while it plays (LifeContext.LoopsTaken).
    //   - Full: the look's values; Calm: its Calm values (half); Reduced and Still: still (its Reduced form is "still").
    //   - Every point moves at most 4 pt and 3 degrees: Bob's travel is capped at 4 pt; Sway's turn at 3 degrees and at the angle that
    //     moves the float's corner (half its diagonal from the centre) 4 pt.
    //   - The hit area stays at rest, grown by MaxMovePt, so a tap at a button's rest centre lands on it at every phase.
    //   - It pauses while a finger is down and 1 s after (Held).
    public static class OnTapIdleRule
    {
        // The two looks' defaults (the Lab's idle_bob, idle_sway): the seed of the app's look library (Idle motions, 1.3); the library's
        // copy is the one played
        public static readonly IReadOnlyList<EffectDefinition> Looks = new[]
        {
            Look("idle_bob", "Bob", "bob", "4", "0", "2.4", "amp_pt", "2"),
            Look("idle_sway", "Sway", "sway", "0", "3", "3.2", "tilt_deg", "1.5"),
        };

        private static EffectDefinition Look(string id, string name, string style, string amp, string tilt, string period, string calmKnob, string calmValue) =>
            new EffectDefinition
            {
                id = id, name = name, kind = "idle", cost = "light", cue = "view", still = "the panel at rest",
                knobs = { new ScopeCell("style", style), new ScopeCell("amp_pt", amp), new ScopeCell("tilt_deg", tilt), new ScopeCell("period_s", period) },
                calm = new LookForm { kind = LookForms.Changes, changes = { new ScopeCell(calmKnob, calmValue) } },
                reduced = new LookForm { kind = LookForms.Still },
            };

        // The look for the plan's Idle part ("bob" -> idle_bob); null for None
        public static EffectDefinition LookOf(string idle, IReadOnlyList<EffectDefinition> library = null) =>
            (library ?? Looks).FirstOrDefault(l => l.id == "idle_" + idle);

        // The loop for the look and its gated form; halfDiagonalPt is half the float's diagonal (its corners' distance from its centre)
        public static TapIdle Of(EffectDefinition look, EffectForm form, double halfDiagonalPt)
        {
            if (look == null) return new TapIdle("none", EffectForm.Still, 0, 0, 0, 0);
            string key = Knob(look, "style", EffectForm.Full);
            if (form == EffectForm.Reduced || form == EffectForm.Still) return new TapIdle(key, form, 0, 0, 0, 0);
            double half = halfDiagonalPt > 0 ? halfDiagonalPt : 1;
            double amp = Math.Min(OnTapDecl.IdleMaxPt, Num(look, "amp_pt", form));
            double turnCap = 2 * Math.Asin(Math.Min(1, OnTapDecl.IdleMaxPt / (2 * half))) * 180 / Math.PI;
            double tilt = Math.Min(Math.Min(OnTapDecl.IdleMaxDeg, Num(look, "tilt_deg", form)), turnCap);
            double period = Num(look, "period_s", form);
            if (key == "sway")
                return new TapIdle(key, form, 0, tilt, period, 2 * half * Math.Sin(tilt * Math.PI / 360));
            return new TapIdle(key, form, amp, 0, period, amp);
        }

        // Paused while a finger is down on the float and IdleHoldS after it lifts
        public static bool Held(bool fingerDown, double secondsSinceUp) => fingerDown || secondsSinceUp < OnTapDecl.IdleHoldS;

        // A knob's value in a form: the Calm form's change, else the look's own
        private static string Knob(EffectDefinition look, string key, EffectForm form)
        {
            if (form == EffectForm.Calm && look.calm?.kind == LookForms.Changes)
            {
                var c = look.calm.changes?.FirstOrDefault(x => x.key == key);
                if (c != null) return c.value;
            }
            return look.knobs?.FirstOrDefault(x => x.key == key)?.value ?? "";
        }

        private static double Num(EffectDefinition look, string key, EffectForm form) =>
            double.TryParse(Knob(look, key, form), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 0;
    }
}
