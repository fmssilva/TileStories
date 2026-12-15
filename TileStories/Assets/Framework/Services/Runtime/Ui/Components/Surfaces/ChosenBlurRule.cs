// The chosen disc's soft blur (AT-62): alpha, blur and drop read from --ts-chosen-blur.
using System.Globalization;

namespace TileStories.Services
{
    public static class ChosenBlurRule
    {
        public const string Token = "--ts-chosen-blur";

        public readonly struct Blur
        {
            public readonly float Alpha, Size, Down;
            public Blur(float alpha, float size, float down) { Alpha = alpha; Size = size; Down = down; }
            public bool Draws => Alpha > 0f && Size > 0f;
        }

        public static Blur Parse(string text)
        {
            var parts = (text ?? "").Trim().Trim('"').Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3) return default;
            var n = new float[3];
            for (int i = 0; i < 3; i++)
                if (!float.TryParse(parts[i].Replace("px", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out n[i]) || n[i] < 0f) return default;
            return new Blur(n[0] > 1f ? 1f : n[0], n[1], n[2]);
        }
    }
}
