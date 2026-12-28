// A swipeable part claims a finger once it moved, never at touch-down.
// A finger is remembered at touch-down (a tap still reaches the button under it); once it moved, `claims` judges its travel (SwipeGrabRule)
// and a claimed drag captures the pointer (Moved, Released, Cancelled). The gesture part's swipe form (Gesture.Swipe, U-KIT-GESTURE): the card's parts and TsSheet.GrabZone(swipe) use it.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class SwipeGrab
    {
        public VisualElement Area { get; }

        public bool IsClaimed { get; private set; }

        public event Action<Vector2> Claimed;
        public event Action<Vector2> Moved;
        public event Action<Vector2> Released;
        public event Action Cancelled;

        public const string AreaClass = "ts-swipe-area";

        private readonly Func<Vector2, bool> _claims;
        private readonly bool _leavesToParts;
        private int _pointer = -1;
        private Vector2 _start;
        private bool _movedSinceDown;

        public SwipeGrab(VisualElement area, Func<Vector2, bool> claims, bool leavesToParts = false)
        {
            Area = area ?? throw new ArgumentNullException(nameof(area));
            _claims = claims ?? throw new ArgumentNullException(nameof(claims));
            _leavesToParts = leavesToParts;
            area.AddToClassList(AreaClass);
            area.RegisterCallback<PointerDownEvent>(evt => { if (evt.target != Area) OnPointerDown(evt); }, TrickleDown.TrickleDown);
            area.RegisterCallback<PointerMoveEvent>(evt => { if (evt.target != Area && _capturedChild == null) OnPointerMove(evt); }, TrickleDown.TrickleDown);
            area.RegisterCallback<PointerUpEvent>(evt => { if (evt.target != Area && _capturedChild == null) OnPointerUp(evt); }, TrickleDown.TrickleDown);
            area.RegisterCallback<PointerCancelEvent>(evt => { if (evt.target != Area) OnPointerCancel(evt); }, TrickleDown.TrickleDown);
            area.RegisterCallback<PointerDownEvent>(evt => { if (evt.target == Area) OnPointerDown(evt); });
            area.RegisterCallback<PointerMoveEvent>(evt => { if (evt.target == Area) OnPointerMove(evt); });
            area.RegisterCallback<PointerUpEvent>(evt => { if (evt.target == Area) OnPointerUp(evt); });
            area.RegisterCallback<PointerCancelEvent>(evt => { if (evt.target == Area) OnPointerCancel(evt); });
            area.RegisterCallback<PointerCaptureEvent>(OnSomeoneCaptured);
            area.RegisterCallback<PointerCaptureOutEvent>(OnSomeoneLetGo);
            area.RegisterCallback<DetachFromPanelEvent>(_ => Cancel());
        }

        private VisualElement _capturedChild;

        private void OnSomeoneCaptured(PointerCaptureEvent evt)
        {
            if (evt.pointerId != _pointer || evt.target == Area || evt.target is not VisualElement child) return;
            if (_leavesToParts && !_movedSinceDown && SwipeGrabRule.LeavesToPart(false, false, child is not Button))
            {
                Forget();
                return;
            }
            StopFollowing();
            _capturedChild = child;
            child.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            child.RegisterCallback<PointerUpEvent>(OnPointerUp);
        }

        private void OnSomeoneLetGo(PointerCaptureOutEvent evt)
        {
            if (evt.target == _capturedChild) StopFollowing();
            else if (evt.target == Area) Cancel();
        }

        private void StopFollowing()
        {
            if (_capturedChild == null) return;
            _capturedChild.UnregisterCallback<PointerMoveEvent>(OnPointerMove);
            _capturedChild.UnregisterCallback<PointerUpEvent>(OnPointerUp);
            _capturedChild = null;
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (evt.pointerType == UnityEngine.UIElements.PointerType.mouse && evt.button != 0) return;
            if (_leavesToParts && StartsOnAPartThatDrags(evt.target as VisualElement)) return;
            _pointer = evt.pointerId;
            _start = evt.position;
            _movedSinceDown = false;
            IsClaimed = false;
        }

        private bool StartsOnAPartThatDrags(VisualElement target)
        {
            bool sidewaysScroll = false, otherArea = false;
            for (var e = target; e != null && e != Area; e = e.parent)
            {
                if (e is ScrollView scroll && scroll.mode != ScrollViewMode.Vertical) sidewaysScroll = true;
                if (e.ClassListContains(AreaClass)) otherArea = true;
            }
            return SwipeGrabRule.LeavesToPart(sidewaysScroll, otherArea, false);
        }

        private void OnPointerMove(PointerMoveEvent evt)
        {
            if (_pointer != evt.pointerId) return;
            _movedSinceDown = true;
            if (evt.pressedButtons == 0)
            {
                Forget();
                return;
            }
            Vector2 travel = (Vector2)evt.position - _start;
            if (!IsClaimed)
            {
                if (!_claims(travel))
                {
                    if (Mathf.Max(Mathf.Abs(travel.x), Mathf.Abs(travel.y)) > SwipeGrabRule.Slop) Forget();
                    return;
                }
                IsClaimed = true;
                Area.CapturePointer(evt.pointerId);
                Claimed?.Invoke(_start);
            }
            if (!Area.HasPointerCapture(evt.pointerId)) return;
            Moved?.Invoke(travel);
            evt.StopPropagation();
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            if (_pointer != evt.pointerId) return;
            if (!IsClaimed || !Area.HasPointerCapture(evt.pointerId))
            {
                Forget();
                return;
            }
            Vector2 travel = (Vector2)evt.position - _start;
            Forget();
            Area.ReleasePointer(evt.pointerId);
            Released?.Invoke(travel);
            evt.StopPropagation();
        }

        private void OnPointerCancel(PointerCancelEvent evt)
        {
            if (_pointer == evt.pointerId) Cancel();
        }

        private void Cancel()
        {
            bool wasClaimed = IsClaimed;
            Forget();
            if (wasClaimed) Cancelled?.Invoke();
        }

        private void Forget()
        {
            StopFollowing();
            IsClaimed = false;
            _pointer = -1;
        }
    }
}
