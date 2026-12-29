// The card's one mark for what the guide shows, asked of Helpers.
// Helpers.Show Highlight (C13, U-CL-CARD-WORLD): a block, the bar (Form bar) or the ring (7.2 Focus > On a block); a picture or a part of it, the corners
// or the ring (Focus > Into pictures), a picture in a strip glided into view first. A detail (d:) shows on Media's item page instead (DC-245). One mark at a time.
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CardShowMark
    {
        public const string BarName = "card-show-bar", HaloName = "card-show-halo", FrameName = "card-show-frame";

        public enum Kind { Block, Area, Point }

        public readonly struct Mark
        {
            public readonly Kind Kind;
            public readonly int Item;
            public readonly Rect Area;

            private Mark(Kind kind, int item, Rect area) { Kind = kind; Item = item; Area = area; }

            public static Mark Block() => new(Kind.Block, 0, default);
            public static Mark Whole(int item) => new(Kind.Area, item, new Rect(0f, 0f, 1f, 1f));
            public static Mark AreaOf(int item, Rect area) => new(Kind.Area, item, area);
            public static Mark Point(int item, Vector2 p) => new(Kind.Point, item, new Rect(p, Vector2.zero));
        }

        public Func<FocusSettings> Focus { get; set; } = () => null;

        public VisualElement Bar => _handle?.View as HelperBar;
        public TsShowFrame Frame => _handle?.View as TsShowFrame;
        public TsHalo Halo => _handle?.View as TsHalo;
        public VisualElement On { get; private set; }

        private HelperHandle _handle;
        private Mark _mark;

        public void Show(VisualElement slot, Mark mark, Func<(Rect scroller, float bandBottom)> view = null)
        {
            Clear();
            if (slot == null) return;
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
            var track = frame.GetFirstAncestorOfType<ScrollView>();
            if (track != null && track.mode == ScrollViewMode.Horizontal)
                TsScroll.RevealAcross(track, frame.parent != null && frame.parent != track.contentContainer ? frame.parent : frame);
            if (focus.into_pictures == FocusOptions.Ring) { Ask(Helpers.Ring, frame.parent, frame, HaloName, PartRect(frame, mark)); return; }
            _mark = mark;
            Ask(Helpers.Corners, frame, frame, FrameName);
            frame.RegisterCallback<GeometryChangedEvent>(OnFrameMoved);
            Draw();
        }

        public void Clear()
        {
            Frame?.parent?.UnregisterCallback<GeometryChangedEvent>(OnFrameMoved);
            _handle?.Dispose();
            _handle = null;
            On = null;
        }

        private void Ask(string form, VisualElement host, VisualElement on, string name, Rect? part = null, Func<(float, float, float)> clip = null)
        {
            if (host == null) return;
            var target = HelperTarget.On(host, name);
            (target.Form, target.Follow, target.Area, target.Clip) = (form, on, part, clip);
            _handle = Helpers.Show(HelperKind.Highlight, target, this);
            On = on;
        }

        private void ShowBar(VisualElement slot, Func<(Rect scroller, float bandBottom)> view)
        {
            Func<(float, float, float)> clip = view == null ? null : () => { var v = view(); return (v.scroller.yMin, v.scroller.yMax, v.bandBottom); };
            Ask(Helpers.Bar, slot.parent ?? slot, slot, BarName, clip: clip);
        }

        private void Draw()
        {
            var frame = Frame?.parent;
            if (frame == null || !(frame.layout.width > 0f)) return;
            Frame.SetRect(ShowFrameRule.Fit(PartRect(frame, _mark), new Rect(Vector2.zero, frame.layout.size)));
        }

        private static Rect PartRect(VisualElement frame, Mark mark)
        {
            var size = frame.layout.size;
            if (mark.Kind == Kind.Point) return ShowFrameRule.AroundPoint(new Vector2(mark.Area.x * size.x, mark.Area.y * size.y));
            var r = mark.Area;
            return new Rect(r.x * size.x, r.y * size.y, r.width * size.x, r.height * size.y);
        }

        private void OnFrameMoved(GeometryChangedEvent e) => Draw();
    }
}
