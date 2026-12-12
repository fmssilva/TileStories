using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    // The card's one mark for what the guide shows (DC-85, DC-156, DC-173, DC-174, DC-196, DC-210, DC-221; dc3 g4/g5/g6, LY2 screens 7-9):
    //   - a block: the gold bar at its left (4 pt, 10 pt from the block's box, LY2-21), clipped to the scroller and under the card's top
    //     band; it fades in and breathes 1 -> 0.78 -> 1 (none with Reduce Motion or Calm). 7.2 Focus > On a block: ring = the App tab's
    //     CTA light round the block (TsHalo Box), none = no mark.
    //   - a part of a picture (a named detail, an area, a point): the App tab's camera corners (TsShowFrame) on it, in the picture's frame;
    //     a small one (ShowFrameRule.Small) zooms the picture by one factor (min(0.8W/w, 0.8H/h, 4), never deforming; transform only, the
    //     frame clips) in 0.6 s, the corners following it; the soft ✕ after 1.2 s; ✕ or the end of the guide's words (held >= 3 s) take
    //     the zoom back in 0.4 s (the corners stay); Reduce Motion: a fade instead of the move. A visitor's pinch (two fingers, or Ctrl +
    //     wheel) ends the guide's zoom and carries on from it (ZoomPanRule, DC-199): the corners stay on what the visitor sees. A point =
    //     a 44 pt frame on it, no zoom. 7.2 Focus > Into pictures: corners (no zoom) or ring (the CTA light round the part).
    //   - a picture as a whole (a gallery's item): its strip scrolls to it and the CTA light (TsHalo Box) stands round it.
    // One mark at a time; Clear takes it. The hero's own spotlight_crop ring is the hero's look, not this (DC-229).
    public sealed class CardShowMark
    {
        public const string BarClass = "card-show__bar", BarName = "card-show-bar", HaloName = "card-show-halo", FrameName = "card-show-frame";

        public enum Kind { Block, Picture, Area, Detail, Point }

        // What to mark in a block: the block, its picture `Item` whole, an area of it (Area: 0-1 of the frame as shown), a named detail
        // (Area: 0-1 of the natural picture; the frame's crop applied), a point (Area's centre)
        public readonly struct Mark
        {
            public readonly Kind Kind;
            public readonly int Item;
            public readonly Rect Area;

            private Mark(Kind kind, int item, Rect area) { Kind = kind; Item = item; Area = area; }

            public static Mark Block() => new(Kind.Block, 0, default);
            public static Mark Picture(int item) => new(Kind.Picture, item, default);
            public static Mark AreaOf(int item, Rect area) => new(Kind.Area, item, area);
            public static Mark Detail(int item, Rect natural) => new(Kind.Detail, item, natural);
            public static Mark Point(int item, Vector2 p) => new(Kind.Point, item, new Rect(p, Vector2.zero));
        }

        // The look's picks (app/guide.json › focus; the host reads them per show) and the guide's voice (the root hands it: the card
        // never names the guide): the zoom goes back once the words end
        public Func<FocusSettings> Focus { get; set; } = () => null;
        public Func<bool> Speaking { get; set; } = () => false;
        public Func<float> Clock { get; set; } = () => Time.unscaledTime;
        // Reduce Motion or Calm: no breath, a fade for the zoom
        public bool Still { get; set; }

        // The block's bar, the corners, the CTA light (null: none); what the mark stands on (the slot, or the picture's frame)
        public VisualElement Bar { get; private set; }
        public TsShowFrame Frame { get; private set; }
        public TsHalo Halo { get; private set; }
        public VisualElement On { get; private set; }
        // The guide's zoom now: its state (1 = none), whether it is zooming or zoomed, whether the visitor took it over
        public ZoomPan ZoomState { get; private set; } = new(1f, Vector2.zero);
        public float ZoomTarget { get; private set; } = 1f;
        public bool Zoomed => ZoomState.Scale > 1.001f;
        public bool HandedOver { get; private set; }

        private Func<(Rect scroller, float bandBottom)> _view;
        private VisualElement _picture;
        private Rect _area;
        private Kind _kind;
        private Texture _texture;
        private ZoomPan _from, _to;
        private float _shownAt, _moveAt = -1f, _moveS;
        private bool _back;
        private IVisualElementScheduledItem _tick;
        private readonly System.Collections.Generic.Dictionary<int, Vector2> _pointers = new();
        private float _pinchDistance;
        private Action _undo;

        // Mark `mark` on `slot` (the block's slot; a page's root when a page shows the picture); `view`: the scroller's rect and the top
        // band's foot (panel space) the bar is clipped to
        public void Show(VisualElement slot, Mark mark, Func<(Rect scroller, float bandBottom)> view = null)
        {
            Clear();
            if (slot == null) return;
            _view = view;
            _shownAt = Clock();
            var focus = Focus() ?? new FocusSettings();
            if (mark.Kind == Kind.Block)
            {
                if (focus.on_block == FocusOptions.None) return;
                if (focus.on_block == FocusOptions.Ring) { LightRound(slot, slot); return; }
                ShowBar(slot);
                return;
            }
            var frames = slot.Query(className: "card-image").ToList();
            if (frames.Count == 0) { ShowBar(slot); return; }
            var frame = frames[Mathf.Clamp(mark.Item, 0, frames.Count - 1)];
            if (mark.Kind == Kind.Picture) { ShowPicture(frame); return; }
            if (focus.into_pictures == FocusOptions.Ring) { LightRound(frame.parent, frame, mark); return; }
            ShowCorners(frame, mark, focus.into_pictures != FocusOptions.Corners);
        }

        public void Clear()
        {
            _tick?.Pause();
            _tick = null;
            _undo?.Invoke();
            _undo = null;
            Bar?.RemoveFromHierarchy();
            Bar = null;
            Halo?.RemoveFromHierarchy();
            Halo = null;
            if (Frame != null)
            {
                var frame = Frame.parent;
                Frame.RemoveFromHierarchy();
                if (frame != null)
                {
                    frame.UnregisterCallback<GeometryChangedEvent>(OnFrameMoved);
                    frame.UnregisterCallback<PointerDownEvent>(OnDown, TrickleDown.TrickleDown);
                    frame.UnregisterCallback<PointerMoveEvent>(OnMove, TrickleDown.TrickleDown);
                    frame.UnregisterCallback<PointerUpEvent>(OnUp, TrickleDown.TrickleDown);
                    frame.UnregisterCallback<WheelEvent>(OnWheel, TrickleDown.TrickleDown);
                }
            }
            Frame = null;
            if (_picture != null)
            {
                _picture.style.scale = StyleKeyword.Null;
                _picture.style.translate = StyleKeyword.Null;
                _picture.style.transformOrigin = StyleKeyword.Null;
                _picture.style.opacity = StyleKeyword.Null;
            }
            _picture = null;
            _pointers.Clear();
            ZoomState = new ZoomPan(1f, Vector2.zero);
            ZoomTarget = 1f;
            HandedOver = false;
            _moveAt = -1f;
            _back = false;
            On = null;
        }

        // The ✕ (or the end of the guide's words): the zoom goes back, the corners stay on the detail
        public void Back()
        {
            if (Frame == null) return;
            Frame.ShowClose(false);
            _back = true;
            if (!Zoomed) return;
            Move(ZoomState, new ZoomPan(1f, Vector2.zero), ShowFrameRule.BackS);
        }

        // A visitor's pinch on the shown picture: the guide's zoom ends here and the visitor's carries on from it (DC-199)
        public void Pinch(float factor, Vector2 at)
        {
            if (Frame?.parent == null) return;
            HandedOver = true;
            _moveAt = -1f;
            Frame.ShowClose(Zoomed || factor > 1f);
            Place(ZoomPanRule.ZoomAbout(ZoomState, factor, at, Size(Frame.parent), Aspect(Frame.parent)));
        }

        // ---- the block's bar ----

        private void ShowBar(VisualElement slot)
        {
            var host = slot.parent ?? slot;
            Bar = new VisualElement { name = BarName, pickingMode = PickingMode.Ignore };
            Bar.AddToClassList(BarClass);
            Bar.style.position = Position.Absolute;
            Bar.style.opacity = Still ? 1f : 0f;
            host.Add(Bar);
            On = slot;
            _tick = Bar.schedule.Execute(() => TickBar(slot)).Every(16);
            TickBar(slot);
        }

        private void TickBar(VisualElement slot)
        {
            if (Bar?.parent == null || slot.panel == null) return;
            var block = slot.worldBound;
            var view = _view?.Invoke() ?? (new Rect(0f, float.MinValue / 4f, 0f, float.MaxValue / 2f), float.MinValue / 4f);
            var bar = float.IsNaN(block.width) ? null : ShowFrameRule.Bar(block, view.scroller.yMin, view.scroller.yMax, view.bandBottom);
            Bar.style.display = bar.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
            if (!bar.HasValue) return;
            var at = Bar.parent.WorldToLocal(bar.Value.position);
            Bar.style.left = at.x;
            Bar.style.top = at.y;
            Bar.style.width = bar.Value.width;
            Bar.style.height = bar.Value.height;
            float t = Clock() - _shownAt;
            Bar.style.opacity = Still ? 1f : BarOpacity(t);
        }

        // Fades in, then breathes 1 -> 0.78 -> 1 (ShowFrameRule's bar timing)
        private static float BarOpacity(float t)
        {
            if (t < ShowFrameRule.BarFadeS) return Mathf.Clamp01(t / ShowFrameRule.BarFadeS);
            if (t < ShowFrameRule.BarBreathAfterS) return 1f;
            float u = (t - ShowFrameRule.BarBreathAfterS) / ShowFrameRule.BarBreathS;
            float wave = 0.5f - 0.5f * Mathf.Cos(u * 2f * Mathf.PI);
            return Mathf.Lerp(1f, ShowFrameRule.BarBreathLow, wave);
        }

        // ---- a picture as a whole: its strip scrolls to it, the CTA light round it ----

        private void ShowPicture(VisualElement frame)
        {
            var track = frame.GetFirstAncestorOfType<ScrollView>();
            if (track != null && track.mode == ScrollViewMode.Horizontal)
            {
                var tile = frame.parent != null && frame.parent != track.contentContainer ? frame.parent : frame;
                track.ScrollTo(tile);
            }
            LightRound(frame.parent, frame);
        }

        // The App tab's CTA light round `target` (or round a mark's part of it), standing in `host` over it
        private void LightRound(VisualElement host, VisualElement target, Mark? part = null)
        {
            if (host == null) return;
            Halo = new TsHalo { Shape = TsHalo.Box, name = HaloName, pickingMode = PickingMode.Ignore, Radius = Mathf.Max(target.resolvedStyle.borderTopLeftRadius, 0f) };
            Halo.style.position = Position.Absolute;
            host.Add(Halo);
            On = target;
            void Place(GeometryChangedEvent _ = null)
            {
                if (Halo?.parent == null) return;
                var r = target.worldBound;
                if (part.HasValue) r = InWorld(target, PartRect(target, part.Value));
                var at = host.WorldToLocal(r.position);
                Halo.style.left = at.x;
                Halo.style.top = at.y;
                Halo.style.width = r.width;
                Halo.style.height = r.height;
            }
            target.RegisterCallback<GeometryChangedEvent>(Place);
            _undo = () => target.UnregisterCallback<GeometryChangedEvent>(Place);
            _tick = Halo.schedule.Execute(() => Place()).Every(100);
            Place();
        }

        // ---- the corners and the zoom ----

        private void ShowCorners(VisualElement frame, Mark mark, bool zooms)
        {
            _kind = mark.Kind;
            _area = mark.Area;
            _picture = frame.Q(className: "card-image__picture");
            _texture = _picture?.resolvedStyle.backgroundImage.texture;
            Frame = new TsShowFrame { name = FrameName };
            Frame.Closed += Back;
            frame.Add(Frame);
            On = frame;
            frame.RegisterCallback<GeometryChangedEvent>(OnFrameMoved);
            frame.RegisterCallback<PointerDownEvent>(OnDown, TrickleDown.TrickleDown);
            frame.RegisterCallback<PointerMoveEvent>(OnMove, TrickleDown.TrickleDown);
            frame.RegisterCallback<PointerUpEvent>(OnUp, TrickleDown.TrickleDown);
            frame.RegisterCallback<WheelEvent>(OnWheel, TrickleDown.TrickleDown);
            var size = Size(frame);
            var detail = PartRect(frame, mark);
            if (zooms && mark.Kind != Kind.Point && size.x > 0f && ShowFrameRule.Small(detail.size, size))
            {
                float factor = ShowFrameRule.Factor(detail.size, size);
                var target = ZoomPanRule.Clamp(new ZoomPan(factor, size * 0.5f - detail.center * factor), size, Aspect(frame));
                ZoomTarget = target.Scale;
                Move(new ZoomPan(1f, Vector2.zero), target, ShowFrameRule.ZoomS);
            }
            Draw();
            _tick = Frame.schedule.Execute(TickZoom).Every(16);
        }

        private void TickZoom()
        {
            if (Frame?.parent == null) return;
            float now = Clock();
            if (_moveAt >= 0f)
            {
                float u = _moveS <= 0f ? 1f : Mathf.Clamp01((now - _moveAt) / _moveS);
                if (Still)
                {
                    // - Reduce Motion: fade the picture out, switch, fade it in (no move)
                    if (_picture != null) _picture.style.opacity = Mathf.Abs(1f - 2f * u);
                    if (u >= 0.5f) Place(_to);
                }
                else
                {
                    float e = 1f - Mathf.Pow(1f - u, 3f);
                    Place(new ZoomPan(Mathf.Lerp(_from.Scale, _to.Scale, e), Vector2.Lerp(_from.Offset, _to.Offset, e)));
                }
                if (u >= 1f) _moveAt = -1f;
            }
            if (HandedOver || _back) return;
            float shown = now - _shownAt;
            if (ZoomTarget > 1.001f && shown >= ShowFrameRule.CloseAfterS && !Frame.CloseShown) Frame.ShowClose(true);
            // - the guide's words ended and the detail was held long enough: the zoom goes back by itself
            if (ZoomTarget > 1.001f && shown >= ShowFrameRule.HoldS && !Speaking()) Back();
        }

        private void Move(ZoomPan from, ZoomPan to, float seconds)
        {
            _from = from;
            _to = to;
            _moveS = Still ? ShowFrameRule.ReducedFadeS : seconds;
            _moveAt = Clock();
        }

        // The picture at `state` (a transform: the frame clips; layout never moves) and the corners on the part where it shows now
        private void Place(ZoomPan state)
        {
            ZoomState = state;
            if (_picture != null)
            {
                _picture.style.transformOrigin = new TransformOrigin(0f, 0f);
                _picture.style.scale = new Scale(new Vector3(state.Scale, state.Scale, 1f));
                _picture.style.translate = new Translate(state.Offset.x, state.Offset.y);
            }
            Draw();
        }

        private void Draw()
        {
            var frame = Frame?.parent;
            if (frame == null) return;
            var size = Size(frame);
            if (size.x <= 0f) return;
            var part = PartRect(frame, _kind == Kind.Point ? Mark.Point(0, _area.position) : _kind == Kind.Detail ? Mark.Detail(0, _area) : Mark.AreaOf(0, _area));
            var shown = _kind == Kind.Point
                ? ShowFrameRule.AroundPoint(ZoomState.Offset + part.center * ZoomState.Scale)
                : new Rect(ZoomState.Offset + part.position * ZoomState.Scale, part.size * ZoomState.Scale);
            Frame.SetRect(ShowFrameRule.Fit(shown, new Rect(Vector2.zero, size)));
        }

        // The part a mark names in `frame`'s own space at 1x (a point: its 44 pt frame)
        private Rect PartRect(VisualElement frame, Mark mark)
        {
            var size = Size(frame);
            if (mark.Kind == Kind.Point) return ShowFrameRule.AroundPoint(new Vector2(mark.Area.x * size.x, mark.Area.y * size.y));
            var r = mark.Area;
            if (mark.Kind == Kind.Detail)
            {
                var texture = _texture ?? frame.Q(className: "card-image__picture")?.resolvedStyle.backgroundImage.texture;
                if (texture != null && texture.height > 0 && size.y > 0f) r = RegionRectRule.InFrame(r, (float)texture.width / texture.height, size.x / size.y);
            }
            return new Rect(r.x * size.x, r.y * size.y, r.width * size.x, r.height * size.y);
        }

        private void OnFrameMoved(GeometryChangedEvent e)
        {
            // - a page's own pinch (zoom_image, the lightbox) resized the picture under a guide's zoom: the visitor took it over; the guide's
            //   zoom inside it grows with it (its offset in the same ratio), so what the visitor sees stays put
            if (Zoomed && e.oldRect.width > 0f && Mathf.Abs(e.newRect.width - e.oldRect.width) > 0.01f)
            {
                HandedOver = true;
                _moveAt = -1f;
                Place(new ZoomPan(ZoomState.Scale, ZoomState.Offset * (e.newRect.width / e.oldRect.width)));
                return;
            }
            Draw();
        }

        // ---- the visitor's pinch (two fingers; Ctrl + wheel on a desktop) ----

        private void OnDown(PointerDownEvent e)
        {
            _pointers[e.pointerId] = e.position;
            if (_pointers.Count == 2) { _pinchDistance = Distance(); e.StopPropagation(); }
        }

        private void OnMove(PointerMoveEvent e)
        {
            if (!_pointers.ContainsKey(e.pointerId)) return;
            _pointers[e.pointerId] = e.position;
            if (_pointers.Count < 2) return;
            float d = Distance();
            if (_pinchDistance > 0f && d > 0f) Pinch(d / _pinchDistance, Frame.parent.WorldToLocal(Mid()));
            _pinchDistance = d;
            e.StopPropagation();
        }

        private void OnUp(PointerUpEvent e) => _pointers.Remove(e.pointerId);

        private void OnWheel(WheelEvent e)
        {
            if (!e.ctrlKey && !e.commandKey) return;
            Pinch(Mathf.Pow(2f, -e.delta.y / 12f), Frame.parent.WorldToLocal(e.mousePosition));
            e.StopPropagation();
        }

        private float Distance()
        {
            var p = _pointers.Values.Take(2).ToArray();
            return p.Length < 2 ? 0f : Vector2.Distance(p[0], p[1]);
        }

        private Vector2 Mid()
        {
            var p = _pointers.Values.Take(2).ToArray();
            return (p[0] + p[1]) * 0.5f;
        }

        // ---- space ----

        private static Vector2 Size(VisualElement frame) => new(frame.layout.width, frame.layout.height);

        // The picture element is the frame's size (scale-and-crop inside it): ZoomPanRule's "fit" is then the frame itself
        private static float Aspect(VisualElement frame) => frame.layout.height > 0f ? frame.layout.width / frame.layout.height : 1f;

        private static Rect InWorld(VisualElement frame, Rect local)
        {
            var a = frame.LocalToWorld(local.position);
            var b = frame.LocalToWorld(local.max);
            return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
        }
    }
}
