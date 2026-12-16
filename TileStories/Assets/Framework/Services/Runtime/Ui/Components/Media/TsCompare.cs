// The compare frame: then over now, cut at a handle or faded.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The compare frame (md-07; MD-110, 581; AT-171): the now picture fills the frame, the then picture lies over it -- Slide: cut at the
    // handle (then left of it, now right), the handle's white line and its glass compare disc in the middle; Fade: whole, its opacity the
    // position. A press anywhere moves the handle there and a drag follows the finger (pointer capture: the page does not scroll). Each
    // picture's tag at its top corner (the Badge's tag, glass). ThenNowRule decides every number. Now and Then are holders: a texture
    // (SetPictures) or the client's own picture part inside them; the then picture keeps the frame's width, cut, never squeezed.
    [UxmlElement]
    public partial class TsCompare : VisualElement
    {
        public const string Block = "ts-compare";

        public VisualElement Now { get; }
        public VisualElement ThenClip { get; }
        public VisualElement Then { get; }
        public VisualElement Handle { get; }
        public TsIconButton Knob { get; }
        public TsBadge ThenTag { get; }
        public TsBadge NowTag { get; }
        public float Position { get; private set; } = ThenNowRule.Start;
        public string Mode { get; private set; } = ThenNowRule.Slide;
        public bool Dragging { get; private set; }

        public event Action<float> Moved;

        // Framed: the media height on the medium radius over the picture ground (a block's frame); else its client sizes it, square-cornered
        [UxmlAttribute] public bool Framed { get => ClassListContains(Block + "--framed"); set => EnableInClassList(Block + "--framed", value); }

        public TsCompare()
        {
            name = Block;
            AddToClassList(Block);
            Now = Holder("now");
            Add(Now);
            ThenClip = new VisualElement { name = "then-clip", pickingMode = PickingMode.Ignore };
            ThenClip.AddToClassList(Block + "__clip");
            Then = Holder("then");
            ThenClip.Add(Then);
            Add(ThenClip);
            Handle = new VisualElement { name = "handle", pickingMode = PickingMode.Ignore };
            Handle.AddToClassList(Block + "__handle");
            Knob = new TsIconButton("compare", "glass", "m") { name = "knob", pickingMode = PickingMode.Ignore, focusable = false };
            Knob.AddToClassList(Block + "__knob");
            Knob.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
            Handle.Add(Knob);
            Add(Handle);
            ThenTag = Tag("then-tag", Block + "__tag--then");
            NowTag = Tag("now-tag", Block + "__tag--now");
            RegisterCallback<PointerDownEvent>(OnDown);
            RegisterCallback<PointerMoveEvent>(OnMove);
            RegisterCallback<PointerUpEvent>(OnUp);
            RegisterCallback<GeometryChangedEvent>(_ => Then.style.width = contentRect.width);
            Show();
        }

        // Each holder's picture (null: the holder's own content, or the ground)
        public void SetPictures(Texture2D then, Texture2D now)
        {
            Then.style.backgroundImage = then != null ? new StyleBackground(then) : new StyleBackground(StyleKeyword.None);
            Now.style.backgroundImage = now != null ? new StyleBackground(now) : new StyleBackground(StyleKeyword.None);
        }

        // The tags' words (empty: none)
        public void SetTags(string then, string now)
        {
            Words(ThenTag, then);
            Words(NowTag, now);
        }

        public void Use(string mode, float position)
        {
            Mode = mode == ThenNowRule.Fade ? ThenNowRule.Fade : ThenNowRule.Slide;
            Position = ThenNowRule.Clamp(position);
            Show();
        }

        private void Show()
        {
            ThenClip.style.width = Length.Percent(ThenNowRule.Cut(Mode, Position) * 100f);
            Then.style.opacity = ThenNowRule.ThenOpacity(Mode, Position);
            Handle.style.left = Length.Percent(Position * 100f);
            Handle.style.display = Mode == ThenNowRule.Slide ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private VisualElement Holder(string part)
        {
            var e = new VisualElement { name = part, pickingMode = PickingMode.Ignore };
            e.AddToClassList(Block + "__picture");
            e.AddToClassList(Block + "__picture--" + part);
            return e;
        }

        private TsBadge Tag(string part, string side)
        {
            var tag = new TsBadge("", "tag") { name = part, Glass = true, pickingMode = PickingMode.Ignore };
            tag.AddToClassList(Block + "__tag");
            tag.AddToClassList(side);
            Words(tag, "");
            Add(tag);
            return tag;
        }

        private static void Words(TsBadge tag, string words)
        {
            tag.Words = words ?? "";
            tag.style.display = string.IsNullOrEmpty(words) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private void OnDown(PointerDownEvent evt)
        {
            if (evt.button != 0 && evt.pointerType == UnityEngine.UIElements.PointerType.mouse) return;
            this.CapturePointer(evt.pointerId);
            Dragging = true;
            Follow(evt.localPosition.x);
            evt.StopPropagation();
        }

        private void OnMove(PointerMoveEvent evt)
        {
            if (!Dragging || !this.HasPointerCapture(evt.pointerId)) return;
            Follow(evt.localPosition.x);
            evt.StopPropagation();
        }

        private void OnUp(PointerUpEvent evt)
        {
            if (!this.HasPointerCapture(evt.pointerId)) return;
            this.ReleasePointer(evt.pointerId);
            Dragging = false;
            evt.StopPropagation();
        }

        private void Follow(float x)
        {
            Position = ThenNowRule.At(x, layout.width, Position);
            Show();
            Moved?.Invoke(Position);
        }
    }
}
