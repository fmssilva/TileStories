// A pure kit rule's theme read: sizes, alphas, shares and times.
// (U-CL K9b, KIT-17/18, C2-2) the kit's own values, the same in every look.
// HeroScrim: the theme's darkening under words on a picture (TonePainter's colour, U-CL-CARD-3 C28).
namespace TileStories.Services
{
    public static class KitTheme
    {
        public const string HeroScrim = "--ts-scrim-hero";

        private static ThemeResolver Shared => ThemeController.Load(ThemeController.DefaultThemeKey)?.SharedResolver;

        public static float Number(string token)
        {
            var theme = Shared;
            if (theme == null) return 0f;
            if (theme.TryNumber(token, out float v) || theme.TryPixels(token, out v)) return v;
            theme.Missing(token);
            return 0f;
        }

        public static double Double(string token) => (double)(decimal)Number(token);

        public static UnityEngine.Color Colour(string token)
        {
            var theme = Shared;
            if (theme == null) return default;
            if (theme.TryColour(token, out var c)) return c;
            theme.Missing(token);
            return default;
        }
    }
}
