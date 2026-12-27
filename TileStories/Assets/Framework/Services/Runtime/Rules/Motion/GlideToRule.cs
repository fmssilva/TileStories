// When a held glide is over, pure.
// TsScroll.GlideTo's hold: at least `hold` from the start, then once the scroll rests on a still landing.
using UnityEngine;

namespace TileStories.Services
{
    public static class GlideToRule
    {
        public const float LandingTolerance = 1f;

        public static float Longest(float seconds, float hold) => Mathf.Max(seconds, hold) + Mathf.Max(0f, hold);

        public static bool Held(float elapsed, float seconds, float hold, bool landed)
        {
            float least = Mathf.Max(seconds, hold);
            return elapsed >= least && (landed || elapsed >= least + hold);
        }
    }
}
