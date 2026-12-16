using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Progress as a bar, segments or a ring, with its count in words or its two clocks.
    // Progress (the Lab's components/messages.js "progress"): a bar (a share), segments (n of m: read, the current one, the rest), or a
    // ring (F23, progress only: a track and an arc round an icon). The count in words ("2 of 4", F28) beside segments and the ring
    // (The count in words: On); Clocks: the time gone and the length either side of the bar (a guide's tour, GUIDE-10). One height per
    // shape (U-CL D-22): the bar --ts-progress-height, thin, segments and the ring's line --ts-segment-height; one track colour,
    // --ts-progress-track. Listening: the thin line lit whole while the app listens (FIND-8). The ring's track is its own round border;
    // its arc is drawn by StrokeArc (the kit's one arc painter: the avatar's ring draws with it too) in its text colour (the accent) at
    // the border's width, from the top, clockwise. TsDots draws the dots form.
    [UxmlElement]
    public partial class TsProgress : VisualElement
    {
        public const string Block = "ts-progress";
        public static readonly string[] Shapes = { "bar", "segments", "ring" };

        private readonly TsText _count = new("", "caption") { UnityBox = true, name = "count", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private VisualElement _track, _fill, _segs, _ring;
        private TsText _start, _end;
        private string _shape = "bar";
        private float _value;
        private int _n, _m;

        public TsProgress() : this("bar", 0.5f) { }

        // A bar or a ring at `value` (0-1)
        public TsProgress(string shape, float value, string icon = "spark")
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            _shape = Array.IndexOf(Shapes, shape) >= 0 ? shape : "bar";
            TsParts.Modifier(this, Block, Shapes, _shape);
            if (_shape == "ring") BuildRing(icon); else BuildBar();
            _count.AddToClassList(Block + "__count");
            Add(_count);
            Value = value;
        }

        // Segments: `n` of `m` (the n-th the current one)
        public TsProgress(int n, int m, string countWords = null)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            _shape = "segments";
            TsParts.Modifier(this, Block, Shapes, _shape);
            _segs = new VisualElement { name = "segments", pickingMode = PickingMode.Ignore };
            _segs.AddToClassList(Block + "__segs");
            Add(_segs);
            _count.AddToClassList(Block + "__count");
            Add(_count);
            Steps(n, m, countWords);
        }

        public string Shape => _shape;

        [UxmlAttribute]
        public bool Thin { get => ClassListContains(Block + "--thin"); set => EnableInClassList(Block + "--thin", value); }
        public float Value { get => _value; set { _value = Mathf.Clamp01(value); Show(); } }

        // The app listens (a voice search): the thin line lit whole, no share (FIND-8)
        [UxmlAttribute]
        public bool Listening
        {
            get => ClassListContains(Block + "--listening");
            set { EnableInClassList(Block + "--listening", value); if (value) { Thin = true; Value = 1f; } }
        }
        public int Current => _n;
        public int Total => _m;

        // The count in words beside it ("2 of 4"); empty hides it
        public string CountWords { get => _count.text; set { _count.text = value ?? ""; _count.EnableInClassList(Block + "__count--none", string.IsNullOrEmpty(value)); } }

        // The two clocks either side of the bar (the time gone, the length); both null hides them
        public void Clocks(string start, string end)
        {
            if (_track == null) return;
            if (_start == null)
            {
                _start = new TsText("", "caption") { UnityBox = true, name = "start", pickingMode = PickingMode.Ignore };
                _start.AddToClassList(Block + "__clock");
                _start.AddToClassList(Block + "__clock--start");
                _end = new TsText("", "caption") { UnityBox = true, name = "end", pickingMode = PickingMode.Ignore };
                _end.AddToClassList(Block + "__clock");
                _end.AddToClassList(Block + "__clock--end");
                Insert(IndexOf(_track), _start);
                Insert(IndexOf(_track) + 1, _end);
            }
            bool shown = start != null || end != null;
            _start.text = start ?? "";
            _end.text = end ?? "";
            _start.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            _end.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public TsText StartClock => _start;
        public TsText EndClock => _end;

        // Set the segments to `n` of `m`
        public void Steps(int n, int m, string countWords = null)
        {
            _m = Math.Max(1, m);
            _n = Math.Max(0, Math.Min(_m, n));
            _segs.Clear();
            for (int i = 0; i < _m; i++)
            {
                var seg = new VisualElement { pickingMode = PickingMode.Ignore };
                seg.AddToClassList(Block + "__seg");
                seg.EnableInClassList(Block + "__seg--read", i < _n - 1);
                seg.EnableInClassList(Block + "__seg--on", i == _n - 1);
                _segs.Add(seg);
            }
            CountWords = countWords;
        }

        private void BuildBar()
        {
            _track = new VisualElement { name = "track", pickingMode = PickingMode.Ignore };
            _track.AddToClassList(Block + "__track");
            _fill = new VisualElement { name = "fill", pickingMode = PickingMode.Ignore };
            _fill.AddToClassList(Block + "__fill");
            _track.Add(_fill);
            Add(_track);
        }

        private void BuildRing(string icon)
        {
            _ring = new VisualElement { name = "ring", pickingMode = PickingMode.Ignore };
            _ring.AddToClassList(Block + "__ring");
            _ring.generateVisualContent += DrawArc;
            _ring.Add(new TsIcon(icon));
            Add(_ring);
        }

        private void Show()
        {
            if (_fill != null) _fill.style.width = Length.Percent(_value * 100f);
            _ring?.MarkDirtyRepaint();
        }

        // The arc on the track's midline: from the top, clockwise, the share done, round caps
        private void DrawArc(MeshGenerationContext mgc)
        {
            var r = _ring.contentRect;
            float line = _ring.resolvedStyle.borderTopWidth;
            if (_value <= 0f || line <= 0f || r.width <= 0f) return;
            // - the content box sits inside the border: the midline is half a border out from it
            float radius = Mathf.Min(r.width, r.height) * 0.5f + line * 0.5f;
            StrokeArc(mgc.painter2D, r.center, radius, line, _ring.resolvedStyle.color, -90f, -90f + 360f * _value);
        }

        // The kit's one arc painter: a round-capped arc of `width` in `colour` on the circle (`centre`, `radius`), from `from` to `to`
        // degrees (0 = right, clockwise)
        public static void StrokeArc(Painter2D p, Vector2 centre, float radius, float width, Color colour, float from, float to)
        {
            p.lineCap = LineCap.Round;
            p.lineWidth = width;
            p.strokeColor = colour;
            p.BeginPath();
            p.Arc(centre, radius, Angle.Degrees(from), Angle.Degrees(to));
            p.Stroke();
        }
    }
}
