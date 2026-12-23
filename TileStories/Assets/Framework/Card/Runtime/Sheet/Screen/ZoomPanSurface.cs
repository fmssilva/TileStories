// A picture in a frame the visitor can look into
// The zoom_image block's frame and the lightbox's page: two fingers pinch it (1x..4x about the fingers), Ctrl + wheel does the same,
// one finger moves an enlarged picture; PinchRule turns the spread into a scale, ZoomPanRule keeps it inside the frame.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class ZoomPanSurface
    {
        public VisualElement Frame { get; }
        public CardImage Image { get; }
        public ZoomPan State { get; private set; } = new(1f, Vector2.zero);
        public float Scale => State.Scale;

        public bool Swipes { get; set; }

        public event System.Action<int> Swiped;

        private const float WheelNotchesPerDoubling = 12f;

        private readonly Dictionary<int, Vector2> _pointers = new();
        private float _lastPinchDistance;
        private Vector2 _lastPanPoint;
        private int _swipePointer = -1;
        private Vector2 _swipeStart;

        public ZoomPanSurface(string frameClass, string imageClass)
        {
            Frame = new VisualElement();
            Frame.AddToClassList("card-zoompan");
            Frame.AddToClassList(frameClass);
            Image = new CardImage(imageClass);
            Image.Root.AddToClassList("card-zoompan__image");
            Image.Root.pickingMode = PickingMode.Ignore;
            Frame.Add(Image.Root);

            Frame.RegisterCallback<PointerDownEvent>(OnPointerDown);
            Frame.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            Frame.RegisterCallback<PointerUpEvent>(OnPointerUp);
            Frame.RegisterCallback<PointerCancelEvent>(evt => Lift(evt.pointerId));
            Frame.RegisterCallback<WheelEvent>(OnWheel);
            Frame.RegisterCallback<GeometryChangedEvent>(_ => Place(ZoomPanRule.Clamp(State, FrameSize, Image.Aspect)));
        }

        public void Show(IMediaSource media, string path, CardStrings strings)
        {
            Image.Show(media, path, strings);
            Place(ZoomPanRule.Whole(FrameSize, Image.Aspect));
        }

        public void Clear()
        {
            foreach (int id in new List<int>(_pointers.Keys)) Lift(id);
            Image.Clear(null);
            State = new ZoomPan(1f, Vector2.zero);
        }

        private Vector2 FrameSize => new(Frame.layout.width, Frame.layout.height);

        public void ZoomAbout(float factor, Vector2 point) => Place(ZoomPanRule.ZoomAbout(State, factor, point, FrameSize, Image.Aspect));

        private void Place(ZoomPan state)
        {
            State = state;
            var size = ZoomPanRule.SizeOf(state, FrameSize, Image.Aspect);
            if (float.IsNaN(size.x) || size.x <= 0f) return;
            Image.Root.style.width = size.x;
            Image.Root.style.height = size.y;
            Image.Root.style.left = state.Offset.x;
            Image.Root.style.top = state.Offset.y;
        }

        private bool Enlarged => State.Scale > 1.001f;

        private void OnPointerDown(PointerDownEvent evt)
        {
            _pointers[evt.pointerId] = evt.localPosition;
            if (_pointers.Count == 2)
            {
                _swipePointer = -1;
                _lastPinchDistance = PinchDistance();
                foreach (int id in _pointers.Keys) if (!Frame.HasPointerCapture(id)) Frame.CapturePointer(id);
                evt.StopPropagation();
            }
            else if (_pointers.Count == 1 && Enlarged)
            {
                _lastPanPoint = evt.localPosition;
                Frame.CapturePointer(evt.pointerId);
                evt.StopPropagation();
            }
            else if (_pointers.Count == 1 && Swipes)
            {
                _swipePointer = evt.pointerId;
                _swipeStart = evt.localPosition;
                Frame.CapturePointer(evt.pointerId);
                evt.StopPropagation();
            }
        }

        private void OnPointerMove(PointerMoveEvent evt)
        {
            if (!_pointers.ContainsKey(evt.pointerId)) return;
            _pointers[evt.pointerId] = evt.localPosition;
            if (_pointers.Count >= 2)
            {
                float distance = PinchDistance();
                if (_lastPinchDistance > 0f && distance > 0f) ZoomAbout(PinchFactor(distance), PinchMidpoint());
                _lastPinchDistance = distance;
                evt.StopPropagation();
            }
            else if (Frame.HasPointerCapture(evt.pointerId) && evt.pointerId != _swipePointer)
            {
                Vector2 point = evt.localPosition;
                Place(ZoomPanRule.Pan(State, point - _lastPanPoint, FrameSize, Image.Aspect));
                _lastPanPoint = point;
                evt.StopPropagation();
            }
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            bool mine = Frame.HasPointerCapture(evt.pointerId);
            int turn = evt.pointerId == _swipePointer && !Enlarged
                ? SwipePageRule.Direction((Vector2)evt.localPosition - _swipeStart, Frame.layout.width) : 0;
            Lift(evt.pointerId);
            if (mine) evt.StopPropagation();
            if (turn != 0) Swiped?.Invoke(turn);
        }

        private void Lift(int pointerId)
        {
            _pointers.Remove(pointerId);
            if (pointerId == _swipePointer) _swipePointer = -1;
            if (Frame.HasPointerCapture(pointerId)) Frame.ReleasePointer(pointerId);
            _lastPinchDistance = _pointers.Count >= 2 ? PinchDistance() : 0f;
            foreach (var p in _pointers.Values) _lastPanPoint = p;
        }

        private void OnWheel(WheelEvent evt)
        {
            if (!evt.ctrlKey && !evt.commandKey) return;
            ZoomAbout(Mathf.Pow(2f, -evt.delta.y / WheelNotchesPerDoubling), evt.localMousePosition);
            evt.StopPropagation();
        }

        private float PinchFactor(float distance) =>
            (float)PinchRule.Zoom(State.Scale, _lastPinchDistance, distance, 1f, ZoomPanRule.MaxScale) / Mathf.Max(State.Scale, 1e-4f);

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

        private Vector2 PinchMidpoint()
        {
            Vector2 sum = Vector2.zero;
            int n = 0;
            foreach (var p in _pointers.Values)
            {
                if (n == 2) break;
                sum += p;
                n++;
            }
            return n > 0 ? sum / n : Vector2.zero;
        }
    }
}
