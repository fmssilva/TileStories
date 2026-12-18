// The Text field's lines, pure: one to three lines, the short placeholder, mic or send.
namespace TileStories.Services
{
    public static class FieldLinesRule
    {
        public const int One = 1, UpTo = 3;
        private const float LineSlack = 0.25f;

        public static int Lines(float contentPx, float linePx, int max = UpTo)
        {
            if (linePx <= 0f || max <= 1) return One;
            int lines = UnityEngine.Mathf.CeilToInt(contentPx / linePx - LineSlack);
            return UnityEngine.Mathf.Clamp(lines, One, max);
        }

        public static float Height(int lines, float linePx, float targetPx, float padPx) =>
            UnityEngine.Mathf.Max(targetPx, lines * linePx + 2f * padPx);

        public static bool UseShort(float fullPx, float roomPx, bool hasShort) => hasShort && roomPx > 0f && fullPx > roomPx;

        public static bool SendShown(string text) => !string.IsNullOrWhiteSpace(text);

        public static bool ReturnSends(bool ctrl, bool command, string text) => (ctrl || command) && SendShown(text);
    }
}
