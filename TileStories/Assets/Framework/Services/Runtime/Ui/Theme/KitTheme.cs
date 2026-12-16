namespace TileStories.Services
{
    // A pure kit rule's theme read (U-CL K9b, KIT-17/18, C2-2): the kit's own sizes, alphas, shares and times that are the same in every
    // look live in the theme's shared set (Unity-ahead: ThemeTableImport.K9bTokens); a rule with no element reads them here, from the
    // framework theme's shared set. No fallback of its own (C2-3): a theme without the token gives 0 and logs it once
    // (ThemeReadTests holds every K9b token in every look). A value that differs per style or mode is read on the element instead
    // (ThemeController.TryResolverFor).
    public static class KitTheme
    {
        private static ThemeResolver Shared => ThemeController.Load(ThemeController.DefaultThemeKey)?.SharedResolver;

        // A number, a length in px or a duration in seconds
        public static float Number(string token)
        {
            var theme = Shared;
            if (theme == null) return 0f;
            if (theme.TryNumber(token, out float v) || theme.TryPixels(token, out v)) return v;
            theme.Missing(token);
            return 0f;
        }

        // A number for a double reader: the theme's float as the decimal it was written as (0.55 stays 0.55, not 0.550000011920929)
        public static double Double(string token) => (double)(decimal)Number(token);

        // A colour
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
