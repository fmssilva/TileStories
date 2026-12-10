// Picking Azu up and sending him home (DC-193): the long press that lifts him, the 2 cm zone round his button that takes him back in.
using UnityEngine;

namespace TileStories.Guide
{
    // DC-193, DC-219 (pure). Only a long press (0.35 s) picks Azu up; a drag without it scrolls, as always. Dropped within 2 cm of his
    // button's centre (0.79 in × the screen's dpi; ~125 pt on a phone), he jumps back in; elsewhere he stays until the place ends.
    // Premium never drags him on the card (he stays in his button there). The two gestures are named here until the App tab's «Gestures»
    // list exists (MD-100 GestureMap), which then lists them read-only.
    public static class DropHomeRule
    {
        public const float LongPressS = 0.35f;
        public const float HomeZoneIn = 0.79f;
        // A screen that reports no dpi (Screen.dpi 0) counts as Android's baseline
        public const float FallbackDpi = 160f;

        public static float Dpi(float screenDpi) => screenDpi > 0f ? screenDpi : FallbackDpi;

        // The drop zone's radius in pixels
        public static float ZoneRadius(float screenDpi) => HomeZoneIn * Dpi(screenDpi);

        // A drop at `drop` sends him home when within the zone round his button's centre
        public static bool Home(Vector2 drop, Vector2 buttonCentre, float screenDpi) => Vector2.Distance(drop, buttonCentre) <= ZoneRadius(screenDpi);

        public static bool LongPress(float heldS) => heldS >= LongPressS;

        // Whether the style lets the visitor drag him on the card
        public static bool Drags(bool playful) => playful;
    }
}
