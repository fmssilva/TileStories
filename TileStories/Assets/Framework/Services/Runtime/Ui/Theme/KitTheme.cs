// A pure kit rule's theme read (U-CL K9b, KIT-17/18, C2-2): the kit's own sizes, alphas, shares and times that are the same in every
namespace TileStories.Services
{
    public static class KitTheme
    {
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
