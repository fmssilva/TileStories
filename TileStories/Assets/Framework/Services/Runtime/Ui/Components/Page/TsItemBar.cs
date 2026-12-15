using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Item bar: the Guide, the list's thumbs, the open one ringed, "n of N".
    // The App tab's Item bar (1.2.4, MD-247/272): on the Navigation bar's frame with no items (glass, as wide as its holder: md-09), in
    // the card bar's place and height; the
    // Guide's Avatar button first (slot "bar"), then the thumbs that fit, kept round the open item (ItemBarRule), then the count of the list
    // the page opened with (filtered: "2 of 5"). A thumb's kind mark is its words ("0:55", "3D") or an icon (then and now: compare). A
    // swipe steps to the next item, a thumb tap opens its item (GestureMap's item_bar row).
    [UxmlElement]
    public partial class TsItemBar : VisualElement
    {
        public const string Block = "ts-itembar";
        public const string Surface = "item_bar";
        private static readonly CustomStyleProperty<float> ThumbStepToken = new("--ts-itembar-thumb-step");
        private static readonly CustomStyleProperty<float> SwipeToken = new("--ts-itembar-swipe");

        public readonly struct Thumb
        {
            public readonly Texture2D Picture;
            public readonly string Mark;
            public readonly string Icon;

            public Thumb(Texture2D picture, string mark, string icon = "")
            {
                Picture = picture;
                Mark = mark ?? "";
                Icon = icon ?? "";
            }
        }

        private readonly List<Thumb> _thumbs = new();
        private int _current = -1;
        private float _thumbStep;
        private float _swipe;
        private float _downX;
        private bool _down;
        private bool _swiped;

        public TsItemBar()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Bar = new TsNavBar { name = "frame" };
            UseLook(new TsNavBar.Look { Fill = TsNavBar.FillGlass });
            Add(Bar);
            Content = new VisualElement { name = "content", pickingMode = PickingMode.Position };
            Content.AddToClassList(Block + "__content");
            Bar.Row.Add(Content);
            Guide = new TsAvatarButton(AvatarBadgeRule.S) { name = "guide", State = AvatarState.Cta };
            Guide.AddToClassList(Block + "__guide");
            Content.Add(Guide);
            Strip = new VisualElement { name = "thumbs", pickingMode = PickingMode.Ignore };
            Strip.AddToClassList(Block + "__thumbs");
            Content.Add(Strip);
            Count = new TsText("", "body") { UnityBox = true, name = "count", pickingMode = PickingMode.Ignore, enableRichText = true };
            Count.AddToClassList(Block + "__count");
            Content.Add(Count);
            Content.RegisterCallback<PointerDownEvent>(e => { _down = true; _swiped = false; _downX = e.position.x; }, TrickleDown.TrickleDown);
            Content.RegisterCallback<PointerUpEvent>(e => Release(e.position.x), TrickleDown.TrickleDown);
            Content.RegisterCallback<PointerLeaveEvent>(_ => _down = false);
            RegisterCallback<CustomStyleResolvedEvent>(e =>
            {
                _thumbStep = e.customStyle.TryGetValue(ThumbStepToken, out float s) ? s : 0f;
                _swipe = e.customStyle.TryGetValue(SwipeToken, out float w) ? w : 0f;
                Draw();
            });
            Strip.RegisterCallback<GeometryChangedEvent>(e => { if (!Mathf.Approximately(e.oldRect.width, e.newRect.width)) Draw(); });
        }

        public event Action<int> Stepped;
        public event Action<int> Chosen;

        public TsNavBar Bar { get; }
        public VisualElement Content { get; }
        public TsAvatarButton Guide { get; }
        public VisualElement Strip { get; }
        public TsText Count { get; }
        public int Current => _current;
        public int Total => _thumbs.Count;
        public ItemBarRule.Bar Shown { get; private set; }

        public void UseLook(TsNavBar.Look look)
        {
            var frame = look ?? new TsNavBar.Look();
            frame.Indicator = TsNavBar.IndicatorNone;
            Bar.Show(frame, null);
        }

        public void Show(IReadOnlyList<Thumb> thumbs, int current)
        {
            _thumbs.Clear();
            if (thumbs != null) _thumbs.AddRange(thumbs);
            _current = _thumbs.Count == 0 ? -1 : Mathf.Clamp(current, 0, _thumbs.Count - 1);
            Draw();
        }

        public int ThumbsThatFit => _thumbStep <= 0f || float.IsNaN(Strip.contentRect.width) ? 0 : Mathf.Max(0, Mathf.FloorToInt(Strip.contentRect.width / _thumbStep));

        public void Step(int step)
        {
            int to = ItemBarRule.Next(_current, _thumbs.Count, step);
            if (to < 0 || to == _current) return;
            _current = to;
            Draw();
            Stepped?.Invoke(to);
        }

        private void Release(float x)
        {
            if (!_down) return;
            _down = false;
            float dx = x - _downX;
            _swiped = _swipe > 0f && Mathf.Abs(dx) >= _swipe;
            if (_swiped && GestureMap.Action(Surface, "swipe") == "next_item") Step(dx < 0f ? 1 : -1);
        }

        private void Draw()
        {
            Shown = ItemBarRule.Of(_thumbs.Count, _current, ThumbsThatFit);
            Strip.Clear();
            for (int i = Shown.First; i < Shown.First + Shown.Count; i++) Strip.Add(MakeThumb(i));
            Count.text = Shown.Total > 0 ? string.Format(AppWords.Get("item_bar_count"), TsText.Strong(Shown.Position.ToString()), Shown.Total) : "";
        }

        private VisualElement MakeThumb(int index)
        {
            var thumb = new Button(() => { if (GestureMap.Action(Surface, "tap") == "open_item") Open(index); }) { name = "thumb-" + index, text = "" };
            thumb.AddToClassList(Block + "__thumb");
            // - the thumb's press holds the finger (its click), so a swipe that starts on it is followed here too
            thumb.RegisterCallback<PointerUpEvent>(e => Release(e.position.x));
            thumb.EnableInClassList(Block + "__thumb--current", index == _current);
            var pic = new VisualElement { name = "picture", pickingMode = PickingMode.Ignore };
            pic.AddToClassList(Block + "__picture");
            if (_thumbs[index].Picture != null) pic.style.backgroundImage = _thumbs[index].Picture;
            thumb.Add(pic);
            if (_thumbs[index].Icon != "")
            {
                var icon = new TsIcon(_thumbs[index].Icon) { name = "mark", pickingMode = PickingMode.Ignore };
                icon.AddToClassList(Block + "__mark");
                icon.AddToClassList(Block + "__mark--icon");
                thumb.Add(icon);
            }
            else if (_thumbs[index].Mark != "")
            {
                var mark = new TsText(_thumbs[index].Mark, "small") { UnityBox = true, name = "mark", pickingMode = PickingMode.Ignore, Weight = "bold" };
                mark.AddToClassList(Block + "__mark");
                thumb.Add(mark);
            }
            return thumb;
        }

        private void Open(int index)
        {
            bool swiped = _swiped;
            _swiped = false;
            if (swiped || index == _current) return;
            _current = index;
            Draw();
            Chosen?.Invoke(index);
        }
    }
}
