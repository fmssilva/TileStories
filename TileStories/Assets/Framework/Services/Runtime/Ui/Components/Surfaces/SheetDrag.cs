// A sheet's vertical drag: the height follows the finger; SheetMotion rests it.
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
            area.RegisterCallback<PointerDownEvent>(e => { if (!ownOnly || e.target == e.currentTarget) OnDown(e); },
                beforeItsButton ? TrickleDown.TrickleDown : TrickleDown.NoTrickleDown);
            area.RegisterCallback<PointerMoveEvent>(OnMove);
            area.RegisterCallback<PointerUpEvent>(OnUp);
        }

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
