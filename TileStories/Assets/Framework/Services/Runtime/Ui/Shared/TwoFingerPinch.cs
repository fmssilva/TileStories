using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Two fingers on an element as one pinch (beside PinchRule, which it reads): Began when the second finger lands, Changed with the
    // spread's scale from that moment (> 1 = apart), Ended with the last scale when a finger lifts. One finger is left alone (a scroll,
    // a tap goes on); two are captured while they pinch. A UITK Manipulator: element.AddManipulator(new TwoFingerPinch()). Begin / Spread
    // / End are the same steps without fingers (tests, the Editor's demo). First client: Media's gallery (MD-133/323, U-MD4b p1b).
    public sealed class TwoFingerPinch : Manipulator
    {
        public event Action Began;
        public event Action<float> Changed;
        public event Action<float> Ended;

        public bool Active { get; private set; }
        public float Scale { get; private set; } = 1f;

        private readonly Dictionary<int, Vector2> _fingers = new();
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
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(Down, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerMoveEvent>(Move, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerUpEvent>(Up, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerCancelEvent>(Cancel, TrickleDown.TrickleDown);
        }

        private void Down(PointerDownEvent evt)
        {
            _fingers[evt.pointerId] = evt.position;
            if (_fingers.Count != 2 || Active) return;
            _span0 = Span();
            foreach (int id in _fingers.Keys) target.CapturePointer(id);
            Begin();
            evt.StopPropagation();
        }

        private void Move(PointerMoveEvent evt)
        {
            if (!_fingers.ContainsKey(evt.pointerId)) return;
            _fingers[evt.pointerId] = evt.position;
            if (!Active) return;
            Spread((float)PinchRule.Zoom(1.0, _span0, Span(), 0.0, double.MaxValue));
            evt.StopPropagation();
        }

        private void Up(PointerUpEvent evt) => Lift(evt.pointerId);

        private void Cancel(PointerCancelEvent evt) => Lift(evt.pointerId);

        private void Lift(int id)
        {
            _fingers.Remove(id);
            if (target.HasPointerCapture(id)) target.ReleasePointer(id);
            if (Active && _fingers.Count < 2) End();
        }

        private float Span()
        {
            Vector2 a = default, b = default;
            int n = 0;
            foreach (var p in _fingers.Values)
            {
                if (n == 0) a = p; else b = p;
                if (++n == 2) break;
            }
            return n < 2 ? 0f : Vector2.Distance(a, b);
        }
    }
}
