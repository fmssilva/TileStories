// The Text field's lines, pure: one to three lines, the short placeholder, mic or send.
namespace TileStories.Services
{
    // The App tab's Text field and search box (1.2.4 > Lines; DC-81, DC-90, DC-104): a field of up to three lines grows with its words
    // and scrolls inside past the third; Enter is a new line and only the send disc sends (Ctrl or Cmd + Enter on a physical keyboard);
    // its placeholder falls to the short words when the long ones do not fit, never cut; its tool is the mic while empty, Send once
    // there are words.
    public static class FieldLinesRule
    {
        public const int One = 1, UpTo = 3;
        // A share of a line the measured words may run over before they count as a line more (the text's own leading)
        private const float LineSlack = 0.25f;

        // The lines shown for words `contentPx` tall at `linePx` a line, at most `max`
        public static int Lines(float contentPx, float linePx, int max = UpTo)
        {
            if (linePx <= 0f || max <= 1) return One;
            int lines = UnityEngine.Mathf.CeilToInt(contentPx / linePx - LineSlack);
            return UnityEngine.Mathf.Clamp(lines, One, max);
        }

        // The words' box height for `lines`, never under the touch target
        public static float Height(int lines, float linePx, float targetPx, float padPx) =>
            UnityEngine.Mathf.Max(targetPx, lines * linePx + 2f * padPx);

        // The short placeholder when the long one is wider than the room it has (and there is a short one)
        public static bool UseShort(float fullPx, float roomPx, bool hasShort) => hasShort && roomPx > 0f && fullPx > roomPx;

        // The tool shows Send once the field holds words (spaces alone are none)
        public static bool SendShown(string text) => !string.IsNullOrWhiteSpace(text);

        // A Return sends only with Ctrl or Cmd held and words to send; alone it is a new line
        public static bool ReturnSends(bool ctrl, bool command, string text) => (ctrl || command) && SendShown(text);
    }
}
