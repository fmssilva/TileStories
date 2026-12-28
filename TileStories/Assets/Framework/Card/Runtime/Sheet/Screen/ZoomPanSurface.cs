// A picture in a frame the visitor can look into
// The zoom_image block's frame and the lightbox's page: two fingers pinch it (1x..4x about the fingers), Ctrl + wheel does the same,
// one finger moves an enlarged picture, or turns the page when Swipes; the fingers are the gesture part's pinch-pan, ZoomPanRule keeps it inside the frame.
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

        private readonly PinchPan _fingers;

        public ZoomPanSurface(string frameClass, string imageClass)
        {
            Frame = new VisualElement();
            Frame.AddToClassList("card-zoompan");
            Frame.AddToClassList(frameClass);
            Image = new CardImage(imageClass, "stretch");
            Image.Root.AddToClassList("card-zoompan__image");
            Image.Root.pickingMode = PickingMode.Ignore;
            Frame.Add(Image.Root);

            _fingers = Gesture.Pinch(Frame);
            _fingers.TakesOneFinger = () => Enlarged || Swipes;
            _fingers.Pinched += ZoomAbout;
            _fingers.Dragged += delta => { if (Enlarged) Place(ZoomPanRule.Pan(State, delta, FrameSize, Image.Aspect)); };
            _fingers.Released += Turn;
            Frame.RegisterCallback<GeometryChangedEvent>(_ => Place(ZoomPanRule.Clamp(State, FrameSize, Image.Aspect)));
        }

        public void Show(IMediaSource media, string path, CardStrings strings)
        {
            Image.Show(media, path, strings);
            Place(ZoomPanRule.Whole(FrameSize, Image.Aspect));
        }

        public void Clear()
        {
            _fingers.Clear();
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

        private void Turn(Vector2 travel)
        {
            int turn = Swipes && !Enlarged ? SwipePageRule.Direction(travel, Frame.layout.width) : 0;
            if (turn != 0) Swiped?.Invoke(turn);
        }
    }
}
