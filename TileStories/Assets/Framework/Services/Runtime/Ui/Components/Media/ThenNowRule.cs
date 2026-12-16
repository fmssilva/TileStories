using UnityEngine;

namespace TileStories.Services
{
    // Then and now's one slider (MD-110, 581; TsCompare, AT-171), pure: the handle's place and what the Fade shows.
    // Position 0..1 = how much of "then" shows: Slide cuts the then picture at the handle (then on the left of it), Fade lays then over now
    // at that opacity. A press or a drag at x in a frame `width` wide puts the handle there; a frame with no width keeps it. The item page's
    // then and now and the card's before/after block both read it (one mechanism).
    public static class ThenNowRule
    {
        public const string Slide = "slide", Fade = "fade";
        // Where the handle starts on the item page: half and half
        public const float Start = 0.5f;

        public static float Clamp(float position) => Mathf.Clamp01(position);

        // The handle at a finger's x in a frame `width` wide; no width: where it was
        public static float At(float x, float width, float current) => width > 0f ? Clamp(x / width) : current;

        // The then picture's cut (its share of the frame's width) and its opacity, for `mode` at `position`
        public static float Cut(string mode, float position) => mode == Fade ? 1f : Clamp(position);
        public static float ThenOpacity(string mode, float position) => mode == Fade ? Clamp(position) : 1f;
    }
}
