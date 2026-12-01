namespace TileStories.Services
{
    // Whether the screen shows its bright-light state (ts-sun-bright), pure.
    // App > 1.2.1 Bright light (Auto / Off) and Bright light from (0.8): under Auto, the camera's light estimate at or above the threshold
    // sets the sun state; Off never does. The estimate: AR Foundation's ARLightEstimationData.averageBrightness (0-1, a float? that is
    // null when the provider gives none: ARCore's Ambient Intensity mode gives it); the fallback is averageIntensityInLumens over
    // NominalLumens (ARKit gives lumens, not a brightness); with neither, the state stays normal. ThemeController.SetSun applies it.
    public static class BrightLightRule
    {
        public const string Auto = "auto";
        public const string Off = "off";
        public const float DefaultThreshold = 0.8f;
        // ARKit's ambient intensity for a well-lit indoor scene: lumens at which the estimate reads as brightness 1
        public const float NominalLumens = 1000f;

        // The brightness the estimate gives (0-1), or null when it gives none
        public static float? Brightness(float? averageBrightness, float? averageIntensityInLumens)
        {
            if (averageBrightness.HasValue) return Clamp01(averageBrightness.Value);
            if (averageIntensityInLumens.HasValue) return Clamp01(averageIntensityInLumens.Value / NominalLumens);
            return null;
        }

        // Whether the sun state is bright: Auto and a brightness at or above the threshold
        public static bool IsBright(string mode, float threshold, float? brightness) =>
            mode == Auto && brightness.HasValue && brightness.Value >= threshold;

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }
}
