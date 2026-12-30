// The gesture part's thresholds and steps, pure: one table.
// Swipe claims past SwipeGrabRule.Slop; a hold-carry hands off past CarrySlop before CarryHold; a ruler press follows past RulerSlop sideways; taps are TapRule's.
// Pinch: the spread's change since the last move, about the fingers' middle; Ctrl + wheel doubles every WheelNotchesPerDoubling notches.
using UnityEngine;

namespace TileStories.Services
{
    public static class GestureRule
    {
        public const float CarryHold = 0.35f;
        public const float CarrySlop = 8f;
        public const float RulerSlop = 6f;
        // the other gesture parts' thresholds, one table (LongPress, SwipeGrabRule, SwipePageRule keep their names pointing here)
        public const float LongPressSeconds = 0.5f, LongPressSlop = 12f, SwipeSlop = 10f;
        public const float PageMinTravelShare = 0.2f, PageMinSideways = 2f, PageEdgeResistance = 0.3f;
        public const float WheelNotchesPerDoubling = 12f;

        public enum HoldStep { Waiting, HandedOff, Due }

        public static float WheelFactor(float deltaY) => Mathf.Pow(2f, -deltaY / WheelNotchesPerDoubling);

        public static float PinchFactor(float lastSpan, float span) => lastSpan > 0f && span > 0f ? span / lastSpan : 1f;

        public static float Span(Vector2 a, Vector2 b) => Vector2.Distance(a, b);

        public static Vector2 Mid(Vector2 a, Vector2 b) => (a + b) * 0.5f;

        public static bool PastSlop(Vector2 from, Vector2 to, float slop) => Vector2.Distance(from, to) > slop;

        public static HoldStep Hold(bool handedOff, float heldSeconds, float holdSeconds) =>
            handedOff ? HoldStep.HandedOff : heldSeconds >= holdSeconds ? HoldStep.Due : HoldStep.Waiting;
    }
}
