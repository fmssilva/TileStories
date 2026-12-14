using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Media
{
    // A 3D or 360 stage's gestures on one element.
    // Drag, pinch, Ctrl + wheel, tap, double tap, size.
    public sealed class PreviewSurface
    {
        // Wheel notches (Ctrl held) per doubling of the zoom: a trackpad pinch arrives as exactly this
        public const float WheelNotchesPerDoubling = 12f;

        public VisualElement Frame { get; }
        // Whether a press starts a gesture (a card's teaser takes none) and whether a move may change the view (the subject is ready)
        public Func<bool> Takes = () => true;
        public Func<bool> Ready = () => true;
        public event Action<Vector2> Dragged;
        public event Action<float> Pinched;
        public event Action<Vector2> Tapped;
        public event Action DoubleTapped;
        public event Action<float, float> Resized;
        public bool IsTouched => _pointers.Count > 0;

        private readonly Dictionary<int, Vector2> _pointers = new();
        private float _lastPinchDistance;
        private Vector2 _lastDragPoint, _downPoint;
        private float _downAt = -1f, _moved;
        private double _lastTapAt = -1;
        private bool _many;

        public PreviewSurface(VisualElement frame)
        {
            Frame = frame;
            frame.RegisterCallback<PointerDownEvent>(OnPointerDown);
            frame.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            frame.RegisterCallback<PointerUpEvent>(OnPointerUp);
            frame.RegisterCallback<PointerCancelEvent>(evt => Lift(evt.pointerId));
            frame.RegisterCallback<WheelEvent>(OnWheel);
            frame.RegisterCallback<GeometryChangedEvent>(evt => Resized?.Invoke(evt.newRect.width, evt.newRect.height));
        }

        // Forget every finger (the view unbound)
        public void Clear()
        {
            _pointers.Clear();
            _lastPinchDistance = 0f;
            _downAt = -1f;
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (!Takes()) return;
            _pointers[evt.pointerId] = evt.localPosition;
            Frame.CapturePointer(evt.pointerId);
            if (_pointers.Count == 2) { _lastPinchDistance = PinchDistance(); _many = true; }
            else if (_pointers.Count == 1)
            {
                _lastDragPoint = _downPoint = evt.localPosition;
                _downAt = Time.realtimeSinceStartup;
                _moved = 0f;
                _many = false;
            }
            evt.StopPropagation();
        }

        private void OnPointerMove(PointerMoveEvent evt)
        {
            if (!_pointers.ContainsKey(evt.pointerId) || !Ready()) return;
            _pointers[evt.pointerId] = evt.localPosition;
            if (_pointers.Count >= 2)
            {
                float distance = PinchDistance();
                if (_lastPinchDistance > 0f && distance > 0f) Pinched?.Invoke(distance / _lastPinchDistance);
                _lastPinchDistance = distance;
            }
            else
            {
                Vector2 point = evt.localPosition;
                _moved = Mathf.Max(_moved, Vector2.Distance(point, _downPoint));
                Dragged?.Invoke(point - _lastDragPoint);
                _lastDragPoint = point;
            }
            evt.StopPropagation();
        }

        // Ctrl + wheel zooms (a trackpad's pinch, a desktop's only pinch); a plain wheel belongs to the page, which scrolls
        private void OnWheel(WheelEvent evt)
        {
            if (!Takes() || (!evt.ctrlKey && !evt.commandKey)) return;
            Pinched?.Invoke(Mathf.Pow(2f, -evt.delta.y / WheelNotchesPerDoubling));
            evt.StopPropagation();
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            bool mine = Frame.HasPointerCapture(evt.pointerId);
            bool single = _pointers.Count == 1 && _pointers.ContainsKey(evt.pointerId) && !_many;
            float height = Frame.panel?.visualTree.layout.height ?? 0f;
            bool tap = single && _downAt >= 0f && TapRule.IsTap(_moved, Time.realtimeSinceStartup - _downAt, float.IsNaN(height) ? 0f : height);
            Vector2 at = evt.localPosition;
            Lift(evt.pointerId);
            if (mine) evt.StopPropagation();
            if (!tap) return;
            double now = Time.realtimeSinceStartupAsDouble;
            if (PinchRule.DoubleTap(_lastTapAt, now)) { _lastTapAt = -1; DoubleTapped?.Invoke(); return; }
            _lastTapAt = now;
            Tapped?.Invoke(at);
        }

        private void Lift(int pointerId)
        {
            _pointers.Remove(pointerId);
            if (Frame.HasPointerCapture(pointerId)) Frame.ReleasePointer(pointerId);
            _lastPinchDistance = _pointers.Count >= 2 ? PinchDistance() : 0f;
            foreach (var p in _pointers.Values) _lastDragPoint = p;
            if (_pointers.Count == 0) _downAt = -1f;
        }

        private float PinchDistance()
        {
            Vector2? a = null;
            foreach (var p in _pointers.Values)
            {
                if (a == null) { a = p; continue; }
                return Vector2.Distance(a.Value, p);
            }
            return 0f;
        }
    }
}
