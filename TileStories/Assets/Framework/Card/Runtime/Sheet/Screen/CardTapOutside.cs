// A tap on empty camera space closes the card or On tap
// The press is judged where it lands (a button can hide what it sits on by the release); the release by CardTapRule.
// Plain C#: the host feeds it the pointer every frame; a test calls HandleScreenTap with real positions and times.
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CardTapOutside
    {
        private readonly Func<float> _clock;
        private readonly Func<CardSettings> _settings;
        private readonly Func<bool> _cardOpen;
        private readonly Action _close;
        private Vector2 _pressPosition;
        private float _pressTime;
        private bool _pressed;
        private bool _pressedOnSomething;

        public CardTapOutside(Func<float> clock, Func<CardSettings> settings, Func<bool> cardOpen, Action close)
        {
            _clock = clock;
            _settings = settings;
            _cardOpen = cardOpen;
            _close = close;
        }

        public void Poll(Pointer pointer)
        {
            if (pointer == null) return;
            if (pointer.press.wasPressedThisFrame)
            {
                _pressed = true;
                _pressPosition = pointer.position.ReadValue();
                _pressTime = _clock();
                _pressedOnSomething = ScreenUIHit.IsOverAnything(_pressPosition);
            }
            else if (_pressed && pointer.press.wasReleasedThisFrame)
            {
                _pressed = false;
                HandleScreenTap(_pressPosition, pointer.position.ReadValue(), _pressTime, _clock(), _pressedOnSomething);
            }
        }

        public bool HandleScreenTap(Vector2 down, Vector2 up, float downTime, float upTime) =>
            HandleScreenTap(down, up, downTime, upTime, ScreenUIHit.IsOverAnything(down));

        public bool HandleScreenTap(Vector2 down, Vector2 up, float downTime, float upTime, bool pressedOnSomething)
        {
            bool isTap = CardTapRule.IsTap(down, up, downTime, upTime, Screen.height);
            bool closes = CardTapRule.ShouldDismiss(_cardOpen(), _settings()?.container.dismiss_on_tap_outside ?? true,
                isTap, isTap && (pressedOnSomething || ScreenUIHit.IsOverAnything(up)));
            if (!closes) return false;
            _close();
            return true;
        }
    }
}
