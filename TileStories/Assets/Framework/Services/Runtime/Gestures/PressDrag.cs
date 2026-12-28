// A drag that starts at touch-down: the finger is the part's.
// The gesture part's press form (U-KIT-GESTURE): capture at down, follow, end on lift; a cancel or a lost capture also ends it.
// Down / Move / Up / Cancel are the same steps without a panel (tests). Clients: SheetDrag, the piece's size key.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class PressDrag
    {
        public VisualElement Area { get; }
        public bool IsDragging => _pointer >= 0;
        public Vector2 Start { get; private set; }
        public Func<bool> Takes { get; set; } = () => true;
        public bool Swallows { get; set; } = true;

        public event Action<Vector2> Started;
        public event Action<Vector2, Vector2> Moved;
        public event Action<Vector2> Ended;
        public event Action Cancelled;

        private readonly bool _ownOnly, _leftOnly;
        private int _pointer = -1;

        public PressDrag(VisualElement area, bool trickle = false, bool ownOnly = false, bool leftOnly = true)
        {
            Area = area ?? throw new ArgumentNullException(nameof(area));
            _ownOnly = ownOnly;
            _leftOnly = leftOnly;
            var phase = trickle ? TrickleDown.TrickleDown : TrickleDown.NoTrickleDown;
            area.RegisterCallback<PointerDownEvent>(OnDown, phase);
            area.RegisterCallback<PointerMoveEvent>(OnMove, phase);
            area.RegisterCallback<PointerUpEvent>(OnUp, phase);
            area.RegisterCallback<PointerCancelEvent>(e => { if (e.pointerId == _pointer) Cancel(); });
            area.RegisterCallback<PointerCaptureOutEvent>(e => { if (e.pointerId == _pointer) Cancel(); });
            area.RegisterCallback<DetachFromPanelEvent>(_ => Cancel());
        }

        public bool Down(int pointer, Vector2 at)
        {
            if (_pointer >= 0 || !Takes()) return false;
            _pointer = pointer;
            Start = at;
            Started?.Invoke(at);
            return true;
        }

        public bool Move(int pointer, Vector2 at)
        {
            if (pointer != _pointer) return false;
            Moved?.Invoke(Start, at);
            return true;
        }

        public bool Up(int pointer, Vector2 at)
        {
            if (pointer != _pointer) return false;
            _pointer = -1;
            Ended?.Invoke(at);
            return true;
        }

        public void Cancel()
        {
            if (_pointer < 0) return;
            _pointer = -1;
            Cancelled?.Invoke();
        }

        private void OnDown(PointerDownEvent evt)
        {
            if (_ownOnly && evt.target != evt.currentTarget) return;
            if (_leftOnly && evt.button != 0) return;
            if (!Down(evt.pointerId, evt.position)) return;
            Area.CapturePointer(evt.pointerId);
            if (Swallows) evt.StopPropagation();
        }

        private void OnMove(PointerMoveEvent evt)
        {
            if (evt.pointerId != _pointer || !Area.HasPointerCapture(evt.pointerId)) return;
            Move(evt.pointerId, evt.position);
            if (Swallows) evt.StopPropagation();
        }

        private void OnUp(PointerUpEvent evt)
        {
            if (evt.pointerId != _pointer) return;
            int pointer = _pointer;
            Up(pointer, evt.position);
            if (Area.HasPointerCapture(pointer)) Area.ReleasePointer(pointer);
            if (Swallows) evt.StopPropagation();
        }
    }
}
