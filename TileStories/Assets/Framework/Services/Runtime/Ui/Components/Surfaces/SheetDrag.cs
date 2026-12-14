using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A sheet's vertical drag: the height follows the finger, then SheetMotion rests it.
    // The areas the host gives (the grab zone, a header) take the finger at touch-down; a host part that claims a drag only once it is
    // clearly vertical (the card's top strip) calls Begin / To / End itself. Velocity is sampled on Clock (Time.unscaledTime in the app; a
    // test sets its own, so no real frame rate decides whether a release reads as a flick).
    public sealed class SheetDrag
    {
        public bool IsDragging { get; private set; }
        public Func<float> Clock { get; set; } = () => Time.unscaledTime;

        private readonly SheetMotion _motion;
        private readonly string _draggingClass;
        private float _startPointerY, _startHeight, _lastHeight, _lastTime, _velocity, _startTime, _travel;

        // Whether a touch-down may start a drag now (the card: only while open)
        public Func<bool> Enabled { get; set; } = () => true;

        internal SheetDrag(SheetMotion motion, string draggingClass)
        {
            _motion = motion;
            _draggingClass = draggingClass;
        }

        // `area` takes the finger at touch-down: a drag there can only move the sheet. `ownOnly`: only a press on the area itself, never on
        // a control in it (the dock's head row: its gaps drag, its buttons stay buttons)
        public void TakeFrom(VisualElement area, bool ownOnly = false)
        {
            area.RegisterCallback<PointerDownEvent>(e => { if (!ownOnly || e.target == e.currentTarget) OnDown(e); });
            area.RegisterCallback<PointerMoveEvent>(OnMove);
            area.RegisterCallback<PointerUpEvent>(OnUp);
        }

        // The sheet closed under the finger: the drag is over, with no release
        public void Forget() => IsDragging = false;

        private void OnDown(PointerDownEvent evt)
        {
            if (!Enabled() || evt.button != 0) return;
            ((VisualElement)evt.currentTarget).CapturePointer(evt.pointerId);
            Begin(evt.position.y);
            evt.StopPropagation();
        }

        private void OnMove(PointerMoveEvent evt)
        {
            if (!IsDragging || !((VisualElement)evt.currentTarget).HasPointerCapture(evt.pointerId)) return;
            To(evt.position.y);
            evt.StopPropagation();
        }

        private void OnUp(PointerUpEvent evt)
        {
            var area = (VisualElement)evt.currentTarget;
            if (!IsDragging || !area.HasPointerCapture(evt.pointerId)) return;
            area.ReleasePointer(evt.pointerId);
            End();
            evt.StopPropagation();
        }

        // A drag starts with the finger at this panel y
        public void Begin(float pointerY)
        {
            if (!Enabled()) return;
            IsDragging = true;
            _motion.Surface.AddToClassList(_draggingClass);
            _startPointerY = pointerY;
            _startHeight = _motion.TargetHeight;
            _lastHeight = _motion.TargetHeight;
            _lastTime = Clock();
            _startTime = _lastTime;
            _velocity = 0f;
            _travel = 0f;
        }

        // Hold the sheet at the finger's height (panel y grows downward: up makes it taller) and measure its speed
        public void To(float pointerY)
        {
            if (!IsDragging) return;
            float height = Mathf.Clamp(_startHeight + (_startPointerY - pointerY), 0f, _motion.Stops.Full);
            _travel = Mathf.Max(_travel, Mathf.Abs(_startPointerY - pointerY));
            float now = Clock();
            // - several events in one frame have no time between them: keep the last measured speed
            if (now > _lastTime)
            {
                _velocity = (height - _lastHeight) / (now - _lastTime);
                _lastTime = now;
                _lastHeight = height;
            }
            _motion.ApplyHeight(height);
        }

        // The finger let go: the motion finds the rest
        public void End()
        {
            if (!IsDragging) return;
            IsDragging = false;
            _motion.Surface.RemoveFromClassList(_draggingClass);
            _motion.Release(_velocity, TapRule.IsTap(_travel, Clock() - _startTime, _motion.Available()));
        }
    }
}
