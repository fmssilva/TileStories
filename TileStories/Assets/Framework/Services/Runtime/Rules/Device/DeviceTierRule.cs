using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // Effects adapt to the phone at run time (the developer, 2026-12-01: never a per-device developer setting; App > 1.5 beside the
    // frame guard; numbers DeviceTierPolicy, defaults the device sessions tune). One scale in Services (_6.0 §2): media, packs and
    // Wall's effects read it. Moved from the M3 Wall kit on 2026-12-02 (no Lab source; _6.9 keeps a pointer).
    public static class DeviceTierRule
    {
        public static ThermalWarning Warning(IThermalState port) => port?.Warning ?? ThermalWarning.None;

        public static DeviceTier FromHint(DeviceHint hint, DeviceTierPolicy p)
        {
            p = p ?? new DeviceTierPolicy();
            if (hint.RamMb < p.hint_low_ram_mb || hint.GpuClass == "low") return DeviceTier.Low;
            if (hint.RamMb >= p.hint_high_ram_mb) return DeviceTier.High;
            return DeviceTier.Mid;
        }

        public static DeviceTier? FromWarmup(IReadOnlyList<double> frameMs, DeviceTierPolicy p)
        {
            p = p ?? new DeviceTierPolicy();
            if (frameMs == null || frameMs.Count < Math.Max(1, p.min_samples)) return null;
            double m = Median(frameMs);
            return m > p.low_ms ? DeviceTier.Low : m < p.high_ms ? DeviceTier.High : DeviceTier.Mid;
        }

        public static DeviceTierState Start(DeviceHint hint, DeviceTierPolicy p) => new DeviceTierState(FromHint(hint, p), false);

        public static DeviceTierState AfterWarmup(DeviceHint hint, IReadOnlyList<double> frameMs, DeviceTierPolicy p)
        {
            var measured = FromWarmup(frameMs, p);
            return new DeviceTierState(measured ?? FromHint(hint, p), measured.HasValue);
        }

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

        public static int LoopsCap(DeviceTierState st, int policyLoops, DeviceTierPolicy p)
        {
            int max = DefOf(st.Tier, p).loops;
            return Math.Min(max, Math.Min(policyLoops, max) + Math.Max(0, st.LoopBonus));
        }

        public static bool ShowcaseStill(bool showcase, DeviceTier tier, DeviceTierPolicy p) => showcase && !DefOf(tier, p).showcase;

        public static EffectForm? Floor(DeviceTierState st, EffectForm? guardFloor, ThermalWarning thermal, DeviceTierPolicy p) =>
            Floor(FormOf(DefOf(st.Tier, p).form), guardFloor, thermal);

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
