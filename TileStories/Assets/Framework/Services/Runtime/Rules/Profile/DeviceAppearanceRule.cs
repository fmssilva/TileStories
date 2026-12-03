using System;

namespace TileStories.Services
{
    // The device's raw appearance values as the profile's words: night mode, font scale, animator scale.
    // Pure: Android's numbers in, the theme's mode, the nearest text step and Reduce Motion out.
    public static class DeviceAppearanceRule
    {
        public const string Light = "light", Dark = "dark";
        // Configuration.UI_MODE_NIGHT_MASK and UI_MODE_NIGHT_YES
        private const int NightMask = 0x30, NightYes = 0x20;

        // Android's Configuration.uiMode as a mode
        public static string ModeOf(int uiMode) => (uiMode & NightMask) == NightYes ? Dark : Light;

        // The text step nearest to a font scale (1 = the system's default size); a tie takes the smaller step
        public static string TextStepOf(double fontScale)
        {
            string best = TextStepRule.Medium;
            double distance = double.MaxValue;
            foreach (var step in TextStepRule.Steps)
            {
                double d = Math.Abs(step.Value - fontScale);
                if (d < distance - 1e-9)
                {
                    best = step.Key;
                    distance = d;
                }
            }
            return best;
        }

        // Android's animator duration scale: 0 means the visitor removed animations
        public static bool ReducedAt(double animatorScale) => animatorScale <= 0;
    }
}
