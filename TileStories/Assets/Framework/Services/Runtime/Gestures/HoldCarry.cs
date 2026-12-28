// Hold a thing to lift and carry it; dragging first scrolls.
// The gesture part's hold-carry form (U-KIT-GESTURE): capture at down; past Slop before Hold the finger is handed to the scroll (Scrolled, dy per move);
// held Hold seconds it lifts on a later frame (LongPress.DueOnLaterFrame) unless CanCarry says no; Tick(frame) is the client's frame tick. First client: Azu on the card.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class HoldCarry
    {
        public VisualElement Area { get; }
        public float Hold { get; }
        public float Slop { get; }
        public Func<bool> Takes { get; set; } = () => true;
        public Func<bool> CanCarry { get; set; } = () => true;
        public Func<float> Clock { get; set; } = () => Time.realtimeSinceStartup;

        public bool IsDown => _pointer >= 0;
        public bool IsCarrying { get; private set; }
        public bool HandedOff { get; private set; }
        public Vector2 Last { get; private set; }

        public event Action Pressed;
        public event Action<float> Scrolled;
        public event Action<Vector2> Lifted;
        public event Action<Vector2> Carried;
        public event Action<Vector2> Dropped;
        public event Action Tapped;

        private int _pointer = -1, _dueFrame = -1;
        private float _downAt;
        private Vector2 _down;

        public HoldCarry(VisualElement area, float hold = GestureRule.CarryHold, float slop = GestureRule.CarrySlop)
        {
            Area = area ?? throw new ArgumentNullException(nameof(area));
            Hold = hold;
            Slop = slop;
            area.RegisterCallback<PointerDownEvent>(OnDown);
            area.RegisterCallback<PointerMoveEvent>(OnMove);
            area.RegisterCallback<PointerUpEvent>(OnUp);
            area.RegisterCallback<PointerCancelEvent>(e => { if (e.pointerId == _pointer) End(Last, false); });
            area.RegisterCallback<PointerCaptureOutEvent>(e => { if (e.pointerId == _pointer) End(Last, false); });
            area.RegisterCallback<DetachFromPanelEvent>(_ => End(Last, false));
        }

        public bool Down(int pointer, Vector2 at)
        {
            if (_pointer >= 0 || !Takes()) return false;
            _pointer = pointer;
            _downAt = Clock();
            _dueFrame = -1;
            _down = Last = at;
            HandedOff = false;
            IsCarrying = false;
            Pressed?.Invoke();
            return true;
        }

        public bool Move(int pointer, Vector2 at)
        {
            if (pointer != _pointer) return false;
            if (IsCarrying) Carried?.Invoke(at);
            else
            {
                if (!HandedOff && GestureRule.PastSlop(_down, at, Slop)) HandedOff = true;
                if (HandedOff) Scrolled?.Invoke(at.y - Last.y);
            }
            Last = at;
            return true;
        }

        public void Tick(int frame)
        {
            bool due = _pointer >= 0 && !IsCarrying && GestureRule.Hold(HandedOff, Clock() - _downAt, Hold) == GestureRule.HoldStep.Due;
            if (!LongPress.DueOnLaterFrame(due, ref _dueFrame, frame)) return;
            if (!CanCarry())
            {
                HandedOff = true;
                return;
            }
            IsCarrying = true;
            Lifted?.Invoke(Last);
        }

        public void End(Vector2 at) => End(at, true);

        private void End(Vector2 at, bool lifted)
        {
            if (_pointer < 0) return;
            int pointer = _pointer;
            _pointer = -1;
            if (Area.HasPointerCapture(pointer)) Area.ReleasePointer(pointer);
            bool carried = IsCarrying, handedOff = HandedOff;
            IsCarrying = false;
            HandedOff = false;
            if (carried) Dropped?.Invoke(at);
            else if (!handedOff && lifted) Tapped?.Invoke();
        }

        public void Let()
        {
            int pointer = _pointer;
            _pointer = -1;
            IsCarrying = false;
            HandedOff = false;
            if (pointer >= 0 && Area.HasPointerCapture(pointer)) Area.ReleasePointer(pointer);
        }

        private void OnDown(PointerDownEvent evt)
        {
            if (!Down(evt.pointerId, evt.position)) return;
            Area.CapturePointer(evt.pointerId);
            evt.StopPropagation();
        }

        private void OnMove(PointerMoveEvent evt)
        {
            if (Move(evt.pointerId, evt.position)) evt.StopPropagation();
        }

        private void OnUp(PointerUpEvent evt)
        {
            if (evt.pointerId != _pointer) return;
            End(evt.position);
            evt.StopPropagation();
        }
    }
}
