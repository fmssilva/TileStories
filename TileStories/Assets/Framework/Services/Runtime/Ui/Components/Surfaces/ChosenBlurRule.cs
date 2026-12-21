// The chosen disc's soft blur (AT-62): alpha, blur and drop tokens.
// Three typed tokens of one family (U-CL K9b, C1-12); the chosen point's own family: --ts-surf-category-glow (U-MD-B1-FIX).
namespace TileStories.Services
{
    public static class ChosenBlurRule
    {
        public const string Family = "--ts-chosen-blur", Alpha = Family + "-alpha", Size = Family + "-size", Down = Family + "-down";

        public readonly struct Blur
        {
            public readonly float Alpha, Size, Down;
            public Blur(float alpha, float size, float down) { Alpha = alpha; Size = size; Down = down; }
            public bool Draws => Alpha > 0f && Size > 0f;
        }

        public static Blur Of(ThemeResolver theme, string family = Family)
        {
            if (theme == null || !theme.TryNumber(family + "-alpha", out float a) || !theme.TryPixels(family + "-size", out float s) || !theme.TryPixels(family + "-down", out float d)) return default;
            if (a < 0f || s < 0f || d < 0f) return default;
            return new Blur(a > 1f ? 1f : a, s, d);
        }
    }
}
