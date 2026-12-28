// The card's one mark for what the guide shows, asked of Helpers.
// Helpers.Show Highlight (C13, U-CL-CARD-WORLD). A block: the bar (Form bar) or the ring (7.2 Focus > On a block); a picture's part: the corners, a small part zoomed by ShowFrameRule.Factor (ZoomPanRule, MD-530) through the helper's glide, ✕ or the end of
// the guide's words (held >= HoldS) take it back, a visitor's pinch carries on from it (DC-199); a picture whole: its strip glides to it and the ring stands round it. One mark at a time; Clear takes it.
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CardShowMark
    {
        public const string BarName = "card-show-bar", HaloName = "card-show-halo", FrameName = "card-show-frame";
        public const long HoldTickMs = 100;

        public enum Kind { Block, Picture, Area, Detail, Point }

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

        public Func<FocusSettings> Focus { get; set; } = () => null;
        public Func<bool> Speaking { get; set; } = () => false;
        public Func<float> Clock { get; set; } = () => Time.unscaledTime;

        public VisualElement Bar => _handle?.View as HelperBar;
        public TsShowFrame Frame => _handle?.View as TsShowFrame;
        public TsHalo Halo => _handle?.View as TsHalo;
        public VisualElement On { get; private set; }
        public ZoomPan ZoomState { get; private set; } = new(1f, Vector2.zero);
        public float ZoomTarget { get; private set; } = 1f;
        public bool Zoomed => ZoomState.Scale > 1.001f;
        public bool HandedOver { get; private set; }

        private HelperHandle _handle;
        private VisualElement _picture;
        private Rect _area;
        private Kind _kind;
        private Texture _texture;
        private float _shownAt;
        private bool _back;
        private IVisualElementScheduledItem _hold;

        public void Show(VisualElement slot, Mark mark, Func<(Rect scroller, float bandBottom)> view = null)
        {
            Clear();
            if (slot == null) return;
            _shownAt = Clock();
            var focus = Focus() ?? new FocusSettings();
            if (mark.Kind == Kind.Block)
            {
                if (focus.on_block == FocusOptions.None) return;
                if (focus.on_block == FocusOptions.Ring) { Ask(Helpers.Ring, slot.parent ?? slot, slot, HaloName); return; }
                ShowBar(slot, view);
                return;
            }
            var frames = CardImage.FramesIn(slot);
            if (frames.Count == 0) { ShowBar(slot, view); return; }
            var frame = frames[Mathf.Clamp(mark.Item, 0, frames.Count - 1)];
            if (mark.Kind == Kind.Picture) { ShowPicture(frame); return; }
            if (focus.into_pictures == FocusOptions.Ring) { Ask(Helpers.Ring, frame.parent, frame, HaloName, PartRect(frame, mark)); return; }
            ShowCorners(frame, mark, focus.into_pictures != FocusOptions.Corners);
        }

        public void Clear()
        {
            _hold?.Pause();
            _hold = null;
            if (_handle?.Zoom != null) _handle.Zoom.Pinched -= Pinch;
            if (Frame != null)
            {
                Frame.Closed -= Back;
                Frame.parent?.UnregisterCallback<GeometryChangedEvent>(OnFrameMoved);
            }
            _handle?.Dispose();
            _handle = null;
            if (_picture != null)
            {
                _picture.style.scale = StyleKeyword.Null;
                _picture.style.translate = StyleKeyword.Null;
                _picture.style.transformOrigin = StyleKeyword.Null;
                _picture.style.opacity = StyleKeyword.Null;
            }
            _picture = null;
            ZoomState = new ZoomPan(1f, Vector2.zero);
            ZoomTarget = 1f;
            HandedOver = false;
            _back = false;
            On = null;
        }

        public void Back()
        {
            if (Frame == null) return;
            Frame.ShowClose(false);
            _back = true;
            if (Zoomed) Move(ZoomState, new ZoomPan(1f, Vector2.zero), ShowFrameRule.BackS);
        }

        public void Pinch(float factor, Vector2 at)
        {
            if (Frame?.parent == null) return;
            HandedOver = true;
            _handle.Zoom?.Stop();
            Frame.ShowClose(Zoomed || factor > 1f);
            Place(ZoomPanRule.ZoomAbout(ZoomState, factor, at, Size(Frame.parent), Aspect(Frame.parent)));
        }

        private void Ask(string form, VisualElement host, VisualElement on, string name, Rect? part = null, Func<(float, float, float)> clip = null, VisualElement zoom = null)
        {
            if (host == null) return;
            var target = HelperTarget.On(host, name);
            (target.Form, target.Follow, target.Area, target.Clip, target.Zoom) = (form, on, part, clip, zoom);
            _handle = Helpers.Show(HelperKind.Highlight, target, this);
            On = on;
        }

        private void ShowBar(VisualElement slot, Func<(Rect scroller, float bandBottom)> view)
        {
            Func<(float, float, float)> clip = view == null ? null : () => { var v = view(); return (v.scroller.yMin, v.scroller.yMax, v.bandBottom); };
            Ask(Helpers.Bar, slot.parent ?? slot, slot, BarName, clip: clip);
        }

        private void ShowPicture(VisualElement frame)
        {
            var track = frame.GetFirstAncestorOfType<ScrollView>();
            if (track != null && track.mode == ScrollViewMode.Horizontal)
                TsScroll.RevealAcross(track, frame.parent != null && frame.parent != track.contentContainer ? frame.parent : frame);
            Ask(Helpers.Ring, frame.parent, frame, HaloName);
        }

        private void ShowCorners(VisualElement frame, Mark mark, bool zooms)
        {
            _kind = mark.Kind;
            _area = mark.Area;
            _picture = frame.Q(className: "card-image__picture");
            _texture = _picture?.resolvedStyle.backgroundImage.texture;
            Ask(Helpers.Corners, frame, frame, FrameName, zoom: _picture ?? frame);
            Frame.Closed += Back;
            if (_handle.Zoom != null) _handle.Zoom.Pinched += Pinch;
            frame.RegisterCallback<GeometryChangedEvent>(OnFrameMoved);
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
            _hold = Frame.schedule.Execute(Hold).Every(HoldTickMs);
        }

        private void Hold()
        {
            if (Frame?.parent == null || HandedOver || _back || ZoomTarget <= 1.001f) return;
            float shown = Clock() - _shownAt;
            if (shown >= ShowFrameRule.CloseAfterS && !Frame.CloseShown) Frame.ShowClose(true);
            if (shown >= ShowFrameRule.HoldS && !Speaking()) Back();
        }

        private void Move(ZoomPan from, ZoomPan to, float seconds) =>
            _handle?.Zoom?.Glide(seconds, u => Place(new ZoomPan(Mathf.Lerp(from.Scale, to.Scale, u), Vector2.Lerp(from.Offset, to.Offset, u))));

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
            if (Zoomed && e.oldRect.width > 0f && Mathf.Abs(e.newRect.width - e.oldRect.width) > 0.01f)
            {
                HandedOver = true;
                _handle?.Zoom?.Stop();
                Place(new ZoomPan(ZoomState.Scale, ZoomState.Offset * (e.newRect.width / e.oldRect.width)));
                return;
            }
            Draw();
        }

        private static Vector2 Size(VisualElement frame) => new(frame.layout.width, frame.layout.height);

        private static float Aspect(VisualElement frame) => frame.layout.height > 0f ? frame.layout.width / frame.layout.height : 1f;
    }
}
