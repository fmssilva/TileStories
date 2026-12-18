// Then and now's one slider (MD-110, 581; TsCompare, AT-171), pure: the handle's place and what the Fade shows.
using UnityEngine;

namespace TileStories.Services
{
    public static class ThenNowRule
    {
        public const string Slide = "slide", Fade = "fade";
        public const float Start = 0.5f;

        public static float Clamp(float position) => Mathf.Clamp01(position);

        public static float At(float x, float width, float current) => width > 0f ? Clamp(x / width) : current;

        public static float Cut(string mode, float position) => mode == Fade ? 1f : Clamp(position);
        public static float ThenOpacity(string mode, float position) => mode == Fade ? Clamp(position) : 1f;
    }
}
