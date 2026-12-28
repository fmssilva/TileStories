// The kit's one gesture door: swipe, press, pinch-pan, hold-carry.
// U-KIT-GESTURE: a client asks a form here and listens to its events; it never captures a pointer itself (kit_lint §25).
// Thresholds: GestureRule (+ SwipeGrabRule, PinchRule, TapRule, LongPress); a button's menu hold is LongPress.On, a gallery's spread TwoFingerPinch.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class Gesture
    {
        public static SwipeGrab Swipe(VisualElement area, Func<Vector2, bool> claims, bool leavesToParts = false) => new(area, claims, leavesToParts);

        public static PressDrag Press(VisualElement area, bool trickle = false, bool ownOnly = false, bool leftOnly = true) =>
            new(area, trickle, ownOnly, leftOnly);

        public static PressDrag Handed(VisualElement area) => new(area, handed: true);

        public static PinchPan Pinch(VisualElement frame) => new(frame);

        public static HoldCarry Carry(VisualElement area, float hold = GestureRule.CarryHold, float slop = GestureRule.CarrySlop) => new(area, hold, slop);
    }
}
