// Fingers on a frame: drag or pan, pinch, taps, Ctrl + wheel.
// The gesture part's pinch-pan form (U-KIT-GESTURE; was Media's PreviewSurface): Takes gates a press, TakesOneFinger a lone finger (else it stays the page's).
// A finger another element captured (the page's scroll) leaves it at the next touch-down. Clients: the 3D / 360 stages and the card's zoom picture.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class PinchPan
    {
        public VisualElement Frame { get; }
        public Func<bool> Takes = () => true;
        public Func<bool> TakesOneFinger = () => true;
        public Func<bool> Ready = () => true;
        public event Action<Vector2> Dragged;
        public event Action<float, Vector2> Pinched;
        public event Action<Vector2> Released;
        public event Action<Vector2> Tapped;
        public event Action DoubleTapped;
        public event Action<float, float> Resized;
        public bool IsTouched => _fingers.Count > 0;

        private readonly Fingers _fingers = new();
        private float _lastSpan, _downAt = -1f, _moved;
        private Vector2 _last, _down;
        private double _lastTapAt = -1;
        private bool _many;

        public PinchPan(VisualElement frame)
        {
            Frame = frame ?? throw new ArgumentNullException(nameof(frame));
            frame.RegisterCallback<PointerDownEvent>(OnDown);
            frame.RegisterCallback<PointerMoveEvent>(OnMove);
            frame.RegisterCallback<PointerUpEvent>(OnUp);
            frame.RegisterCallback<PointerCancelEvent>(evt => Lift(evt.pointerId));
            frame.RegisterCallback<PointerCaptureOutEvent>(evt => { if (_fingers.Has(evt.pointerId)) Lift(evt.pointerId); });
            frame.RegisterCallback<DetachFromPanelEvent>(_ => Clear());
            frame.RegisterCallback<WheelEvent>(OnWheel);
            frame.RegisterCallback<GeometryChangedEvent>(evt => Resized?.Invoke(evt.newRect.width, evt.newRect.height));
        }

        public void Clear()
        {
            foreach (int id in new System.Collections.Generic.List<int>(_fingers.Ids)) Lift(id);
            _lastSpan = 0f;
            _downAt = -1f;
        }

        private void OnDown(PointerDownEvent evt)
        {
            if (!Takes()) return;
            DropTakenElsewhere();
            _fingers.Set(evt.pointerId, evt.localPosition);
            if (_fingers.Count == 1)
            {
                _last = _down = evt.localPosition;
                _downAt = Time.realtimeSinceStartup;
                _moved = 0f;
                _many = false;
                if (!TakesOneFinger()) return;
                Frame.CapturePointer(evt.pointerId);
            }
            else
            {
                foreach (int id in _fingers.Ids) if (!Frame.HasPointerCapture(id)) Frame.CapturePointer(id);
                if (_fingers.Count == 2) _lastSpan = _fingers.Span();
                _many = true;
            }
            evt.StopPropagation();
        }

        private void OnMove(PointerMoveEvent evt)
        {
            if (!_fingers.Has(evt.pointerId) || !Ready()) return;
            _fingers.Set(evt.pointerId, evt.localPosition);
            if (_fingers.Count >= 2)
            {
                float span = _fingers.Span();
                if (_lastSpan > 0f && span > 0f) Pinched?.Invoke(GestureRule.PinchFactor(_lastSpan, span), _fingers.Mid());
                _lastSpan = span;
            }
            else
            {
                if (!Frame.HasPointerCapture(evt.pointerId)) return;
                Vector2 point = evt.localPosition;
                _moved = Mathf.Max(_moved, Vector2.Distance(point, _down));
                Dragged?.Invoke(point - _last);
                _last = point;
            }
            evt.StopPropagation();
        }

        private void OnWheel(WheelEvent evt)
        {
            if (!Takes() || (!evt.ctrlKey && !evt.commandKey)) return;
            Pinched?.Invoke(GestureRule.WheelFactor(evt.delta.y), evt.localMousePosition);
            evt.StopPropagation();
        }

        private void OnUp(PointerUpEvent evt)
        {
            bool mine = Frame.HasPointerCapture(evt.pointerId);
            bool single = mine && _fingers.Count == 1 && _fingers.Has(evt.pointerId) && !_many;
            float height = Frame.panel?.visualTree.layout.height ?? 0f;
            bool tap = single && _downAt >= 0f && TapRule.IsTap(_moved, Time.realtimeSinceStartup - _downAt, float.IsNaN(height) ? 0f : height);
            Vector2 at = evt.localPosition;
            Lift(evt.pointerId);
            if (mine) evt.StopPropagation();
            if (single) Released?.Invoke(at - _down);
            if (!tap) return;
            double now = Time.realtimeSinceStartupAsDouble;
            if (PinchRule.DoubleTap(_lastTapAt, now)) { _lastTapAt = -1; DoubleTapped?.Invoke(); return; }
            _lastTapAt = now;
            Tapped?.Invoke(at);
        }

        private void DropTakenElsewhere()
        {
            var panel = Frame.panel;
            if (panel == null) return;
            foreach (int id in new System.Collections.Generic.List<int>(_fingers.Ids))
            {
                var holder = panel.GetCapturingElement(id);
                if (holder != null && holder != Frame) Lift(id);
            }
        }

        private void Lift(int pointerId)
        {
            _fingers.Remove(pointerId);
            if (Frame.HasPointerCapture(pointerId)) Frame.ReleasePointer(pointerId);
            _lastSpan = _fingers.Count >= 2 ? _fingers.Span() : 0f;
            foreach (var p in _fingers.Points) _last = p;
            if (_fingers.Count == 0) _downAt = -1f;
        }
    }
}
