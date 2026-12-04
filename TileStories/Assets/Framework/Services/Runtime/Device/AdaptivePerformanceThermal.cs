// The thermal port over Unity's Adaptive Performance: the phone's heat warning
using UnityEngine.AdaptivePerformance;

namespace TileStories.Services
{
    // IThermalState over Unity's built-in Adaptive Performance module (com.unity.modules.adaptiveperformance): its thermal metrics'
    // warning level (NoWarning, ThrottlingImminent, Throttling) read each time it is asked. Without an active provider (the Editor, a
    // phone with none, no provider package installed) Holder.Instance is null or inactive and the warning is None, as with no port.
    // AppShell's AppDeviceHost sets it as AppDevice.Thermal at start.
    public sealed class AdaptivePerformanceThermal : IThermalState
    {
        public ThermalWarning Warning
        {
            get
            {
                var ap = Holder.Instance;
                if (ap == null || !ap.Active || ap.ThermalStatus == null) return ThermalWarning.None;
                return Of(ap.ThermalStatus.ThermalMetrics.WarningLevel);
            }
        }

        // Adaptive Performance's level as the tier rule's warning
        public static ThermalWarning Of(WarningLevel level) =>
            level == WarningLevel.Throttling ? ThermalWarning.Throttling : level == WarningLevel.ThrottlingImminent ? ThermalWarning.Imminent : ThermalWarning.None;
    }
}
