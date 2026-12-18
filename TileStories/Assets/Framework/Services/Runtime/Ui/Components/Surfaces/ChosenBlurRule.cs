// The chosen disc's soft blur (AT-62): its alpha, blur and drop, three typed theme tokens (U-CL K9b, C1-12; were one text token, // --ts-chosen-blur "0.45 3px 2px").
namespace TileStories.Services
{
    public static class ChosenBlurRule
    {
        public const string Alpha = "--ts-chosen-blur-alpha", Size = "--ts-chosen-blur-size", Down = "--ts-chosen-blur-down";

        public readonly struct Blur
        {
            public readonly float Alpha, Size, Down;
            public Blur(float alpha, float size, float down) { Alpha = alpha; Size = size; Down = down; }
            public bool Draws => Alpha > 0f && Size > 0f;
        }

        public static Blur Of(ThemeResolver theme)
        {
            if (theme == null || !theme.TryNumber(Alpha, out float a) || !theme.TryPixels(Size, out float s) || !theme.TryPixels(Down, out float d)) return default;
            if (a < 0f || s < 0f || d < 0f) return default;
            return new Blur(a > 1f ? 1f : a, s, d);
        }
    }
}
