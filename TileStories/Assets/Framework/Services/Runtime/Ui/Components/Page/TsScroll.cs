// The page scroller: no bars; glides, pages, reveals, drags.
// A glide runs over --ts-duration-slow or the client's seconds; Place is the one instant offset.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsScroll : ScrollView
    {
        public const string Block = "ts-scroll";
        public const string CentreClass = Block + "--centre";
        public const string FadeStripToken = "--ts-fade-strip";
        public const string GlideToken = "--ts-duration-slow", PageToken = "--ts-duration";
        public const string GlideEase = "ease-out-cubic";
        public enum Mask { Off, Cut, Edges }

        private bool _fill;
        private Mask _mask;
        private VisualElement _items;
        private readonly HashSet<VisualElement> _faded = new();

        public TsScroll() : this(ScrollViewMode.Vertical) { }

        public TsScroll(ScrollViewMode mode) : base(mode)
        {
            AddToClassList(Block);
            verticalScrollerVisibility = ScrollerVisibility.Hidden;
            horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            contentViewport.RegisterCallback<GeometryChangedEvent>(e => { Floor(e.newRect.height); Fade(); });
            contentContainer.RegisterCallback<GeometryChangedEvent>(_ => Fade());
            verticalScroller.valueChanged += _ => Fade();
            horizontalScroller.valueChanged += _ => Fade();
        }

        [UxmlAttribute] public bool FillPage { get => _fill; set { _fill = value; Floor(contentViewport.layout.height); } }

        [UxmlAttribute] public bool Centre { get => ClassListContains(CentreClass); set => EnableInClassList(CentreClass, value); }

        public void MaskFade(VisualElement items, Mask mask)
        {
            if (_items != null && _items != items) _items.UnregisterCallback<GeometryChangedEvent>(Refade);
            _items = mask == Mask.Off ? null : items;
            _mask = mask;
            if (_items != null) _items.RegisterCallback<GeometryChangedEvent>(Refade);
            Fade();
        }

        public Mask MaskMode => _mask;

        public EffectHandle GlideTo(VisualElement target, Action done = null) =>
            GlideTo(this, () => target.worldBound.y - contentContainer.worldBound.y, done);

        public static EffectHandle GlideTo(ScrollView scroll, Func<float> targetY, Action done = null, Action<float> drive = null, Action finish = null,
            float seconds = float.NaN, float hold = 0f)
        {
            drive ??= y => Place(scroll, y);
            float Clamped() => Mathf.Clamp(targetY(), 0f, Mathf.Max(0f, scroll.verticalScroller.highValue));
            if (float.IsNaN(seconds)) seconds = (float)EnterExitPresetRule.Seconds(UiMotion.TokenReader(scroll)(GlideToken));
            return Glide(scroll, scroll, MotionRule.ScrollTo, seconds, scroll.scrollOffset.y, hold > 0f ? targetY : Clamped, drive, finish, done, hold);
        }

        public static EffectHandle GlidePage(ScrollView scroll, float from, float to, Action<float> drive, Action done = null)
        {
            float seconds = (float)EnterExitPresetRule.Seconds(UiMotion.TokenReader(scroll)(PageToken));
            return Glide(scroll, scroll.contentViewport, MotionRule.Transition, seconds, from, () => to, drive, null, done);
        }

        private static EffectHandle Glide(ScrollView scroll, VisualElement host, string kind, float seconds, float from, Func<float> to,
            Action<float> drive, Action finish, Action done, float hold = 0f)
        {
            if (!UiMotion.Plays(scroll, kind)) seconds = 0f;
            if (hold > 0f) return Held(scroll, host, Mathf.Max(0f, seconds), from, to, drive, finish, done, hold);
            if (seconds <= 0 || Mathf.Abs(to() - from) < 0.5f)
            {
                UiEffects.Driver.Cancel(host, EffectSlot.Motion);
                drive(to());
                finish?.Invoke();
                done?.Invoke();
                return null;
            }
            EventCallback<PointerDownEvent> grabbed = null;
            grabbed = _ => UiEffects.Driver.Cancel(host, EffectSlot.Motion);
            scroll.RegisterCallback(grabbed, TrickleDown.TrickleDown);
            return UiEffects.Driver.Play(host, EffectSlot.Motion, seconds, 0, _ => EffectPose.Rest,
                extra: t => drive(Mathf.Lerp(from, to(), (float)EffectCurveRule.Ease(GlideEase, t))),
                finish: () => { scroll.UnregisterCallback(grabbed, TrickleDown.TrickleDown); finish?.Invoke(); }, done: done);
        }

        private static EffectHandle Held(ScrollView scroll, VisualElement host, float seconds, float from, Func<float> to, Action<float> drive,
            Action finish, Action done, float hold)
        {
            float total = GlideToRule.Longest(seconds, hold), last = float.NaN;
            EventCallback<PointerDownEvent> grabbed = null;
            grabbed = _ => UiEffects.Driver.Cancel(host, EffectSlot.Motion);
            scroll.RegisterCallback(grabbed, TrickleDown.TrickleDown);
            return UiEffects.Driver.Play(host, EffectSlot.Motion, total, 0, _ => EffectPose.Rest,
                extra: t =>
                {
                    float elapsed = (float)t * total, landing = to();
                    float p = seconds > 0f ? Mathf.Clamp01(elapsed / seconds) : 1f;
                    drive(Mathf.Lerp(from, landing, (float)EffectCurveRule.Ease(GlideEase, p)));
                    bool landed = landing.Equals(last) && Mathf.Abs(scroll.scrollOffset.y - landing) <= GlideToRule.LandingTolerance;
                    last = landing;
                    if (t >= 1 || !GlideToRule.Held(elapsed, seconds, hold, landed)) return;
                    UiEffects.Driver.Cancel(host, EffectSlot.Motion);
                    done?.Invoke();
                },
                finish: () => { scroll.UnregisterCallback(grabbed, TrickleDown.TrickleDown); finish?.Invoke(); }, done: done);
        }

        public static EffectHandle Reveal(ScrollView scroll, VisualElement target, Action done = null)
        {
            Rect view = scroll.contentViewport.worldBound, at = target.worldBound;
            float now = scroll.scrollOffset.y;
            float to = at.yMax > view.yMax ? now + Mathf.Min(at.yMax - view.yMax, at.yMin - view.yMin) : at.yMin < view.yMin ? now - (view.yMin - at.yMin) : now;
            return float.IsNaN(to) ? null : GlideTo(scroll, () => to, done);
        }

        public static EffectHandle RevealAcross(ScrollView scroll, VisualElement target, Action done = null)
        {
            float now = scroll.scrollOffset.x, to = AcrossTo(scroll, target);
            if (float.IsNaN(to)) return null;
            float seconds = (float)EnterExitPresetRule.Seconds(UiMotion.TokenReader(scroll)(GlideToken));
            return Glide(scroll, scroll, MotionRule.ScrollTo, seconds, now, () => to,
                x => scroll.scrollOffset = new Vector2(x, scroll.scrollOffset.y), null, done);
        }

        public static void ShowAcross(ScrollView scroll, VisualElement target)
        {
            float to = AcrossTo(scroll, target);
            if (!float.IsNaN(to)) PlaceAcross(scroll, to);
        }

        private static float AcrossTo(ScrollView scroll, VisualElement target)
        {
            Rect view = scroll.contentViewport.worldBound, at = target.worldBound;
            float now = scroll.scrollOffset.x;
            float to = at.xMax > view.xMax ? now + Mathf.Min(at.xMax - view.xMax, at.xMin - view.xMin) : at.xMin < view.xMin ? now - (view.xMin - at.xMin) : now;
            return float.IsNaN(to) ? to : Mathf.Clamp(to, 0f, Mathf.Max(0f, scroll.horizontalScroller.highValue));
        }

        public static void Place(ScrollView scroll, float y) => scroll.scrollOffset = new Vector2(scroll.scrollOffset.x, y);

        public static void PlaceAcross(ScrollView scroll, float x) => scroll.scrollOffset = new Vector2(x, scroll.scrollOffset.y);

        public static void Drag(ScrollView scroll, float dy) => Place(scroll, scroll.scrollOffset.y - dy);

        private void Refade(GeometryChangedEvent e) => Fade();

        public void Fade()
        {
            var kids = new List<VisualElement>();
            if (_items != null) kids.AddRange(_items.Children());
            foreach (var gone in new List<VisualElement>(_faded))
                if (!kids.Contains(gone)) Clear(gone);
            if (_items == null || _mask == Mask.Off) return;
            bool across = mode == ScrollViewMode.Horizontal;
            var view = contentViewport.worldBound;
            float length = across ? view.width : view.height;
            if (float.IsNaN(length) || length <= 0f) return;
            var edges = FadeEdges.End;
            float strip = 0f;
            if (_mask == Mask.Edges)
            {
                float content = across ? contentContainer.layout.width : contentContainer.layout.height;
                edges = FadeEdgeRule.Edges(across ? scrollOffset.x : scrollOffset.y, length, content);
                strip = FadeEdgeRule.Width(0f, KitTheme.Number(FadeStripToken));
            }
            foreach (var kid in kids)
            {
                var at = kid.worldBound;
                float start = across ? at.xMin - view.xMin : at.yMin - view.yMin, own = across ? at.width : at.height;
                if (float.IsNaN(own) || own <= 0f) continue;
                float x = _mask == Mask.Cut ? start : Mathf.Clamp(length * 0.5f, start, start + own);
                kid.style.opacity = FadeEdgeRule.AlphaAt(x, length, edges, _mask == Mask.Cut ? own : strip);
                if (_faded.Add(kid)) kid.RegisterCallback<DetachFromPanelEvent>(Left);
            }
        }

        private void Left(DetachFromPanelEvent e)
        {
            if (e.target is VisualElement kid) Clear(kid);
        }

        private void Clear(VisualElement kid)
        {
            kid.style.opacity = StyleKeyword.Null;
            kid.UnregisterCallback<DetachFromPanelEvent>(Left);
            _faded.Remove(kid);
        }

        private void Floor(float height)
        {
            if (!_fill) contentContainer.style.minHeight = StyleKeyword.Null;
            else if (!float.IsNaN(height)) contentContainer.style.minHeight = height;
        }
    }
}
