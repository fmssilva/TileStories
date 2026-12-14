using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Media
{
    // The item page's then and now (md-07; MD-110, 581): the now picture fills the frame, the then picture lies over it -- Slide: cut at
    // the handle (then left of it, now right), the handle's glass disc in the middle of its line; Fade: whole, its opacity the position.
    // A press anywhere moves the handle there and a drag follows the finger. Each picture's year tag at its top corner (the Badge's tag,
    // glass). ThenNowRule decides every number (the card's before_after block reads the same rule). Plain C#: the page adds Root.
    public sealed class ThenNowPiece
    {
        public const string Block = "md-thennow";

        public VisualElement Root { get; }
        public VisualElement Now { get; }
        public VisualElement ThenClip { get; }
        public VisualElement Then { get; }
        public VisualElement Handle { get; }
        public TsIconButton Knob { get; }
        public TsBadge ThenTag { get; }
        public TsBadge NowTag { get; }
        public float Position { get; private set; } = ThenNowRule.Start;
        public string Mode { get; private set; } = ThenNowRule.Slide;
        public Texture2D ThenPicture { get; }

        public event Action<float> Moved;

        private bool _dragging;

        public ThenNowPiece(Texture2D then, Texture2D now, string thenYear, string nowYear)
        {
            ThenPicture = then;
            Root = new VisualElement { name = "md-thennow" };
            Root.AddToClassList(Block);
            Now = Picture("now", now);
            Root.Add(Now);
            ThenClip = new VisualElement { name = "then-clip", pickingMode = PickingMode.Ignore };
            ThenClip.AddToClassList(Block + "__clip");
            Then = Picture("then", then);
            ThenClip.Add(Then);
            Root.Add(ThenClip);
            Handle = new VisualElement { name = "handle", pickingMode = PickingMode.Ignore };
            Handle.AddToClassList(Block + "__handle");
            Knob = new TsIconButton("compare", "glass", "m") { name = "knob", pickingMode = PickingMode.Ignore };
            Knob.AddToClassList(Block + "__knob");
            Handle.Add(Knob);
            Root.Add(Handle);
            ThenTag = Tag("then-tag", thenYear, Block + "__tag--then");
            NowTag = Tag("now-tag", nowYear, Block + "__tag--now");
            Root.RegisterCallback<PointerDownEvent>(OnDown);
            Root.RegisterCallback<PointerMoveEvent>(OnMove);
            Root.RegisterCallback<PointerUpEvent>(OnUp);
            Root.RegisterCallback<GeometryChangedEvent>(_ => Then.style.width = Root.contentRect.width);
            Show();
        }

        // Size the piece: the stage's width, the then picture's proportion (ItemFrameRule)
        public void Fit(float width, float tallest)
        {
            float aspect = ThenPicture != null && ThenPicture.height > 0 ? (float)ThenPicture.width / ThenPicture.height : 0f;
            var shape = ItemFrameRule.Of(aspect, width, tallest);
            Root.style.width = shape.Size.x;
            Root.style.height = shape.Size.y;
        }

        public void Use(string mode, float position)
        {
            Mode = mode == ThenNowRule.Fade ? ThenNowRule.Fade : ThenNowRule.Slide;
            Position = ThenNowRule.Clamp(position);
            Show();
        }

        private void Show()
        {
            float cut = ThenNowRule.Cut(Mode, Position);
            ThenClip.style.width = Length.Percent(cut * 100f);
            Then.style.opacity = ThenNowRule.ThenOpacity(Mode, Position);
            Handle.style.left = Length.Percent(Position * 100f);
            Handle.style.display = Mode == ThenNowRule.Slide ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private VisualElement Picture(string name, Texture2D texture)
        {
            var e = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            e.AddToClassList(Block + "__picture");
            if (texture != null) e.style.backgroundImage = texture;
            return e;
        }

        private TsBadge Tag(string name, string words, string side)
        {
            var tag = new TsBadge(words, "tag") { name = name, Glass = true, pickingMode = PickingMode.Ignore };
            tag.AddToClassList(Block + "__tag");
            tag.AddToClassList(side);
            tag.style.display = string.IsNullOrEmpty(words) ? DisplayStyle.None : DisplayStyle.Flex;
            Root.Add(tag);
            return tag;
        }

        private void OnDown(PointerDownEvent evt)
        {
            if (evt.button != 0 && evt.pointerType == UnityEngine.UIElements.PointerType.mouse) return;
            Root.CapturePointer(evt.pointerId);
            _dragging = true;
            Follow(evt.localPosition.x);
            evt.StopPropagation();
        }

        private void OnMove(PointerMoveEvent evt)
        {
            if (!_dragging || !Root.HasPointerCapture(evt.pointerId)) return;
            Follow(evt.localPosition.x);
            evt.StopPropagation();
        }

        private void OnUp(PointerUpEvent evt)
        {
            if (!Root.HasPointerCapture(evt.pointerId)) return;
            Root.ReleasePointer(evt.pointerId);
            _dragging = false;
            evt.StopPropagation();
        }

        private void Follow(float x)
        {
            Position = ThenNowRule.At(x, Root.layout.width, Position);
            Show();
            Moved?.Invoke(Position);
        }
    }
}
