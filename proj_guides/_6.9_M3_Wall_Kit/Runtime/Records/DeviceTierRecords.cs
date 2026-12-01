namespace TileStories.Wall
{
    // The phone's tier for the effects (DeviceTierRule): picked at run time, never set per device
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

    // The live state: the tier, whether the warm-up measured it, High's headroom seconds and the loops it earned, the frame guard's state
    public readonly struct DeviceTierState
    {
        public readonly DeviceTier Tier;
        public readonly bool Measured;
        public readonly double HeadroomS;
        public readonly int LoopBonus;
        public readonly EffectGuardState Guard;

        public DeviceTierState(DeviceTier tier, bool measured, double headroomS = 0, int loopBonus = 0, EffectGuardState guard = default)
        {
            Tier = tier;
            Measured = measured;
            HeadroomS = headroomS;
            LoopBonus = loopBonus;
            Guard = guard;
        }
    }
}
