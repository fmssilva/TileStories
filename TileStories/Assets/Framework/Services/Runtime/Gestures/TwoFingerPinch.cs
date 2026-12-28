// Two fingers on an element as one pinch: began, spread scale, ended.
// The gesture part's spread form (U-KIT-GESTURE): one finger is left alone (a scroll, a tap goes on); two are captured while they pinch.
// A Manipulator (element.AddManipulator); Begin / Spread / End are the same steps without fingers. Clients: Media's gallery, the Helpers' zoom.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TwoFingerPinch : Manipulator
    {
        public event Action Began;
        public event Action<float> Changed;
        public event Action<float> Ended;

        public bool Active { get; private set; }
        public float Scale { get; private set; } = 1f;
        public Vector2 Mid => _fingers.Count > 0 ? _fingers.Mid() : target?.worldBound.center ?? Vector2.zero;

        private readonly Fingers _fingers = new();
        private float _span0;

        public void Begin()
        {
            Active = true;
            Scale = 1f;
            Began?.Invoke();
        }

        public void Spread(float scale)
        {
            if (!Active) return;
            Scale = scale;
            Changed?.Invoke(scale);
        }

        public void End()
        {
            if (!Active) return;
            Active = false;
            Ended?.Invoke(Scale);
        }

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerDownEvent>(Down, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerMoveEvent>(Move, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerUpEvent>(Up, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerCancelEvent>(Cancel, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerCaptureOutEvent>(LostCapture);
            target.RegisterCallback<DetachFromPanelEvent>(Detached);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(Down, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerMoveEvent>(Move, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerUpEvent>(Up, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerCancelEvent>(Cancel, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerCaptureOutEvent>(LostCapture);
            target.UnregisterCallback<DetachFromPanelEvent>(Detached);
        }

        private void Down(PointerDownEvent evt)
        {
            _fingers.Set(evt.pointerId, evt.position);
            if (_fingers.Count != 2 || Active) return;
            _span0 = _fingers.Span();
            foreach (int id in _fingers.Ids) target.CapturePointer(id);
            Begin();
            evt.StopPropagation();
        }

        private void Move(PointerMoveEvent evt)
        {
            if (!_fingers.Has(evt.pointerId)) return;
            _fingers.Set(evt.pointerId, evt.position);
            if (!Active) return;
            Spread((float)PinchRule.Zoom(1.0, _span0, _fingers.Span(), 0.0, double.MaxValue));
            evt.StopPropagation();
        }

        private void Up(PointerUpEvent evt) => Lift(evt.pointerId);

        private void Cancel(PointerCancelEvent evt) => Lift(evt.pointerId);

        private void LostCapture(PointerCaptureOutEvent evt)
        {
            if (_fingers.Has(evt.pointerId)) Lift(evt.pointerId);
        }

        private void Detached(DetachFromPanelEvent evt)
        {
            foreach (int id in new System.Collections.Generic.List<int>(_fingers.Ids)) Lift(id);
        }

        private void Lift(int id)
        {
            _fingers.Remove(id);
            if (target.HasPointerCapture(id)) target.ReleasePointer(id);
            if (Active && _fingers.Count < 2) End();
        }
    }
}
