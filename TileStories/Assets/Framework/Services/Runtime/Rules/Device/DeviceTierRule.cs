using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // Effects adapt to the phone at run time (the developer, 2026-12-01: never a per-device developer setting; App > 1.2.5 beside the
    // frame guard; numbers DeviceTierPolicy, defaults the device sessions tune). One scale in Services (_6.0 §2): media, packs and
    // Wall's effects read it. Moved from the M3 Wall kit on 2026-12-02 (no Lab source; _6.9 keeps a pointer).
    //   - Start: the hint's tier (RAM, GPU class) while the 3 s warm-up runs; then the warm-up's median frame time picks it (over 25 ms
    //     Low, under 12 ms High, else Mid). The measure wins over the hint; too few frames, the hint stays.
    //   - Per tier: the most loops in view (Low 1, Mid 3, High 5) over the policy's own loops, showcases (Low: shown still), the starting
    //     form every loop's floor starts from (Low Calm, Mid and High Full).
    //   - Live: on High with headroom (every frame under 20 ms for 30 s) the loops in view rise by 1, again each 30 s, up to the tier's;
    //     the frame guard stepping (Wall's EffectGuardRule, passed in) or a thermal warning drops the gain.
    //   - Thermal: while IThermalState warns (imminent or throttling), every loop drops one form more until it clears.
    // Pure: every input is an argument (the frame time is the frame's work, FrameTimingManager's, not the vsync interval). Services
    // never names Wall: the guard's steps and its floor come in as numbers.
    public static class DeviceTierRule
    {
        public static ThermalWarning Warning(IThermalState port) => port?.Warning ?? ThermalWarning.None;

        // The tier the phone's own facts suggest
        public static DeviceTier FromHint(DeviceHint hint, DeviceTierPolicy p)
        {
            p = p ?? new DeviceTierPolicy();
            if (hint.RamMb < p.hint_low_ram_mb || hint.GpuClass == "low") return DeviceTier.Low;
            if (hint.RamMb >= p.hint_high_ram_mb) return DeviceTier.High;
            return DeviceTier.Mid;
        }

        // The tier a warm-up's frame times measure (null: too few frames)
        public static DeviceTier? FromWarmup(IReadOnlyList<double> frameMs, DeviceTierPolicy p)
        {
            p = p ?? new DeviceTierPolicy();
            if (frameMs == null || frameMs.Count < Math.Max(1, p.min_samples)) return null;
            double m = Median(frameMs);
            return m > p.low_ms ? DeviceTier.Low : m < p.high_ms ? DeviceTier.High : DeviceTier.Mid;
        }

        // The state at launch (the hint's tier), and after the warm-up (the measure wins over the hint)
        public static DeviceTierState Start(DeviceHint hint, DeviceTierPolicy p) => new DeviceTierState(FromHint(hint, p), false);

        public static DeviceTierState AfterWarmup(DeviceHint hint, IReadOnlyList<double> frameMs, DeviceTierPolicy p)
        {
            var measured = FromWarmup(frameMs, p);
            return new DeviceTierState(measured ?? FromHint(hint, p), measured.HasValue);
        }

        // One frame: High's headroom and its loops. guardSteps: the frame guard's steps after this frame (Wall's EffectGuardRule.Step,
        // run by the director first); any step, like a thermal warning, drops the gain
        public static DeviceTierState Step(DeviceTierState st, double frameMs, double dt, ThermalWarning thermal, int guardSteps, DeviceTierPolicy p)
        {
            p = p ?? new DeviceTierPolicy();
            if (guardSteps > 0 || thermal != ThermalWarning.None) return new DeviceTierState(st.Tier, st.Measured, 0, 0);
            if (st.Tier != DeviceTier.High || frameMs >= p.headroom_ms) return new DeviceTierState(st.Tier, st.Measured, 0, st.LoopBonus);
            double h = st.HeadroomS + dt;
            int bonus = st.LoopBonus;
            if (h >= p.headroom_s)
            {
                bonus = Math.Min(bonus + 1, DefOf(st.Tier, p).loops);
                h = 0;
            }
            return new DeviceTierState(st.Tier, st.Measured, h, bonus);
        }

        // The loops in view now: the policy's own, at most the tier's, plus High's headroom gain up to the tier's (LifeContext.Loops)
        public static int LoopsCap(DeviceTierState st, int policyLoops, DeviceTierPolicy p)
        {
            int max = DefOf(st.Tier, p).loops;
            return Math.Min(max, Math.Min(policyLoops, max) + Math.Max(0, st.LoopBonus));
        }

        // A showcase use shows still on a tier that allows none (the host ORs it into LifeUse.Still)
        public static bool ShowcaseStill(bool showcase, DeviceTier tier, DeviceTierPolicy p) => showcase && !DefOf(tier, p).showcase;

        // The floor of a loop now (the gate's floor; null: none): the tier's starting form, the guard's floor for its kind (Wall's
        // EffectGuardRule.FormFor(kind, steps), passed in), one form more while the phone warns of heat
        public static EffectForm? Floor(DeviceTierState st, EffectForm? guardFloor, ThermalWarning thermal, DeviceTierPolicy p) =>
            Floor(FormOf(DefOf(st.Tier, p).form), guardFloor, thermal);

        // The floor from a given starting form (a kind whose own record budgets it per tier, as Wall Life's kinds, starts from Full)
        public static EffectForm? Floor(EffectForm start, EffectForm? guardFloor, ThermalWarning thermal)
        {
            var f = start;
            if (guardFloor.HasValue && guardFloor.Value > f) f = guardFloor.Value;
            if (thermal != ThermalWarning.None) f = f == EffectForm.Full ? EffectForm.Calm : EffectForm.Still;
            return f == EffectForm.Full ? (EffectForm?)null : f;
        }

        public static DeviceTierDef DefOf(DeviceTier tier, DeviceTierPolicy p)
        {
            string key = tier.ToString().ToLowerInvariant();
            return (p ?? new DeviceTierPolicy()).tiers?.FirstOrDefault(t => t != null && t.tier == key)
                ?? new DeviceTierPolicy().tiers.First(t => t.tier == key);
        }

        public static double Median(IReadOnlyList<double> v)
        {
            var s = v.OrderBy(x => x).ToList();
            int n = s.Count;
            return n == 0 ? 0 : n % 2 == 1 ? s[n / 2] : (s[n / 2 - 1] + s[n / 2]) / 2;
        }

        private static EffectForm FormOf(string form) =>
            form == "calm" ? EffectForm.Calm : form == "reduced" ? EffectForm.Reduced : form == "still" ? EffectForm.Still : EffectForm.Full;
    }
}
