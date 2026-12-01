using Lofelt.NiceVibrations;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The device's haptics through Nice Vibrations, behind the IHaptics port.
    // The device's haptics through Nice Vibrations (MIT, Assets/Plugins/NiceVibrations): the IHaptics port the device build plugs in.
    // Each kind is one of the plugin's presets (Reward is Success, the Lab's success twice in one; Double is the rigid impact, Rumble a
    // short constant); the author's strength is the plugin's output level. Its licence is a warning until publishing (30 S2).
    public sealed class NiceVibrationsHaptics : IHaptics
    {
        // Rumble: a short low constant (amplitude, frequency 0..1, seconds)
        private const float RumbleAmplitude = 0.8f;
        private const float RumbleFrequency = 0.2f;
        private const float RumbleSeconds = 0.3f;

        public bool Supported => DeviceCapabilities.isVersionSupported;

        // Play one pattern now at a strength (the plugin clamps its output level)
        public void Play(HapticKind kind, float level)
        {
            if (kind == HapticKind.None) return;
            HapticController.outputLevel = level;
            if (kind == HapticKind.Rumble)
            {
                HapticPatterns.PlayConstant(RumbleAmplitude, RumbleFrequency, RumbleSeconds);
                return;
            }
            HapticPatterns.PlayPreset(PresetOf(kind));
        }

        // A kind as the plugin's preset
        public static HapticPatterns.PresetType PresetOf(HapticKind kind)
        {
            switch (kind)
            {
                case HapticKind.Selection: return HapticPatterns.PresetType.Selection;
                case HapticKind.Light: return HapticPatterns.PresetType.LightImpact;
                case HapticKind.Medium: return HapticPatterns.PresetType.MediumImpact;
                case HapticKind.Heavy: return HapticPatterns.PresetType.HeavyImpact;
                case HapticKind.Success:
                case HapticKind.Reward: return HapticPatterns.PresetType.Success;
                case HapticKind.Warning: return HapticPatterns.PresetType.Warning;
                case HapticKind.Double: return HapticPatterns.PresetType.RigidImpact;
                default: return HapticPatterns.PresetType.None;
            }
        }
    }
}
