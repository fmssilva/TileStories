// Whether the screen shows its bright-light state (ts-sun-bright), pure.
namespace TileStories.Services
{
    public static class BrightLightRule
    {
        public const string Auto = "auto";
        public const string Off = "off";
        public const float DefaultThreshold = 0.8f;
        public const float NominalLumens = 1000f;

        public static float? Brightness(float? averageBrightness, float? averageIntensityInLumens)
        {
            if (averageBrightness.HasValue) return Clamp01(averageBrightness.Value);
            if (averageIntensityInLumens.HasValue) return Clamp01(averageIntensityInLumens.Value / NominalLumens);
            return null;
        }

        public static bool IsBright(string mode, float threshold, float? brightness) =>
            mode == Auto && brightness.HasValue && brightness.Value >= threshold;

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }
}
