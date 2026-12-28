// A sheet's vertical drag: the height follows the finger; SheetMotion rests it.
// The finger is the gesture part's press form (Gesture.Press); this keeps the height, the travel and the release speed.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class SheetDrag
    {
        public bool IsDragging { get; private set; }
        public Func<float> Clock { get; set; } = () => Time.unscaledTime;

        private readonly SheetMotion _motion;
        private readonly string _draggingClass;
        private float _startPointerY, _startHeight, _lastHeight, _lastTime, _velocity, _startTime, _travel;

        public Func<bool> Enabled { get; set; } = () => true;

        internal SheetDrag(SheetMotion motion, string draggingClass)
        {
            _motion = motion;
            _draggingClass = draggingClass;
        }

        public void TakeFrom(VisualElement area, bool ownOnly = false, bool beforeItsButton = false)
        {
            var press = Gesture.Press(area, beforeItsButton, ownOnly);
            press.Takes = () => Enabled();
            press.Started += at => Begin(at.y);
            press.Moved += (_, at) => To(at.y);
            press.Ended += _ => End();
            press.Cancelled += End;
        }

        public void Forget() => IsDragging = false;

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

        public void To(float pointerY)
        {
            if (!IsDragging) return;
            float height = Mathf.Clamp(_startHeight + (_startPointerY - pointerY), 0f, _motion.Stops.Full);
            _travel = Mathf.Max(_travel, Mathf.Abs(_startPointerY - pointerY));
            float now = Clock();
            if (now > _lastTime)
            {
                _velocity = (height - _lastHeight) / (now - _lastTime);
                _lastTime = now;
                _lastHeight = height;
            }
            _motion.ApplyHeight(height);
        }

        public void End()
        {
            if (!IsDragging) return;
            IsDragging = false;
            _motion.Surface.RemoveFromClassList(_draggingClass);
            _motion.Release(_velocity, TapRule.IsTap(_travel, Clock() - _startTime, _motion.Available()));
        }
    }
}
