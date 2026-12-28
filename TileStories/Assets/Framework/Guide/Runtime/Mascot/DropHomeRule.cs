// Sending Azu home: a 2 cm zone round his button.
// DC-193, DC-219 (pure): dropped within 2 cm of his button's centre (0.79 in × the screen's dpi; no dpi = Android's 160) he jumps back in,
// elsewhere he stays until the place ends; only Playful drags him on the card. The hold that lifts him is the gesture part's (GestureRule.CarryHold).
using UnityEngine;

namespace TileStories.Guide
{
    public static class DropHomeRule
    {
        public const float HomeZoneIn = 0.79f;
        public const float FallbackDpi = 160f;

        public static float Dpi(float screenDpi) => screenDpi > 0f ? screenDpi : FallbackDpi;

        public static float ZoneRadius(float screenDpi) => HomeZoneIn * Dpi(screenDpi);

        public static bool Home(Vector2 drop, Vector2 buttonCentre, float screenDpi) => Vector2.Distance(drop, buttonCentre) <= ZoneRadius(screenDpi);

        public static bool Drags(bool playful) => playful;
    }
}
