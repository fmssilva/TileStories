using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The phone's tier (DeviceTierRule): picked at run time, never set per device. One scale for media, packs and effects (_6.0 §2).
    // Moved from the M3 Wall kit (_6.9) on 2026-12-02: Services owns it, Wall's effects read it.
    public enum DeviceTier
    {
        Low,
        Mid,
        High,
    }

    // The phone's thermal warning (Unity Adaptive Performance's WarningLevel: NoWarning, ThrottlingImminent, Throttling)
    public enum ThermalWarning
    {
        None,
        Imminent,
        Throttling,
    }

    // The thermal port: Adaptive Performance's provider where it runs (Samsung), null elsewhere (DeviceTierRule.Warning reads null as None)
    public interface IThermalState
    {
        ThermalWarning Warning { get; }
    }

    // What the phone says of itself (SystemInfo.systemMemorySize; the GPU's class "low" | "mid" | "high" | "" unknown, the host's lookup):
    // a hint until the warm-up measures it
    public readonly struct DeviceHint
    {
        public readonly int RamMb;
        public readonly string GpuClass;

        public DeviceHint(int ramMb, string gpuClass = "")
        {
            RamMb = ramMb;
            GpuClass = gpuClass ?? "";
        }
    }

    // The live state: the tier, whether the warm-up measured it, High's headroom seconds and the loops it earned. The frame guard's own
    // state stays Wall's (EffectGuardRule, M3): the director passes its step count in.
    public readonly struct DeviceTierState
    {
        public readonly DeviceTier Tier;
        public readonly bool Measured;
        public readonly double HeadroomS;
        public readonly int LoopBonus;

        public DeviceTierState(DeviceTier tier, bool measured, double headroomS = 0, int loopBonus = 0)
        {
            Tier = tier;
            Measured = measured;
            HeadroomS = headroomS;
            LoopBonus = loopBonus;
        }
    }

    // How the tier is picked and what each tier allows (App > 1.2.5 beside the frame guard; held by app/policy.json's effect policy as
    // EffectPolicy.tiers, M3). SERVICES-OWNED like ScopeCell: the rule reads it, the Data document holds it. Defaults: the Thursday
    // device sessions tune them.
    [Serializable]
    public class DeviceTierPolicy
    {
        public float warmup_s = 3;
        // fewer frames than this in the warm-up: the hint decides
        public int min_samples = 30;
        // the warm-up's median frame time (ms, the frame's work, not the vsync wait): over low_ms Low, under high_ms High, else Mid
        public float low_ms = 25;
        public float high_ms = 12;
        // the hint: under hint_low_ram_mb or a "low" GPU class Low; from hint_high_ram_mb with a GPU class not "low" High; else Mid
        public int hint_low_ram_mb = 3072;
        public int hint_high_ram_mb = 6144;
        // High only: frames under headroom_ms for headroom_s raise the loops in view by 1, up to the tier's loops
        public float headroom_ms = 20;
        public float headroom_s = 30;
        public List<DeviceTierDef> tiers = new()
        {
            new DeviceTierDef("low", 1, false, "calm"), new DeviceTierDef("mid", 3, true, "full"), new DeviceTierDef("high", 5, true, "full"),
        };
    }

    // One tier: its key ("low" | "mid" | "high"), its most loops in view, whether a showcase plays (else it shows still), its starting
    // form ("full" | "calm": the floor of every loop)
    [Serializable]
    public class DeviceTierDef
    {
        public string tier = "";
        public int loops = 3;
        public bool showcase = true;
        public string form = "full";

        public DeviceTierDef() { }

        public DeviceTierDef(string tier, int loops, bool showcase, string form)
        {
            this.tier = tier ?? "";
            this.loops = loops;
            this.showcase = showcase;
            this.form = form ?? "full";
        }
    }
}
