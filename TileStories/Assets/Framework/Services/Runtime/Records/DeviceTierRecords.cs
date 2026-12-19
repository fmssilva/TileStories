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

    public enum ThermalWarning
    {
        None,
        Imminent,
        Throttling,
    }

    public interface IThermalState
    {
        ThermalWarning Warning { get; }
    }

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

    [Serializable]
    public class DeviceTierPolicy
    {
        public float warmup_s = 3;
        public int min_samples = 30;
        public float low_ms = 25;
        public float high_ms = 12;
        public int hint_low_ram_mb = 3072;
        public int hint_high_ram_mb = 6144;
        public float headroom_ms = 20;
        public float headroom_s = 30;
        public List<DeviceTierDef> tiers = new()
        {
            new DeviceTierDef("low", 1, false, "calm"), new DeviceTierDef("mid", 3, true, "full"), new DeviceTierDef("high", 5, true, "full"),
        };
    }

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
