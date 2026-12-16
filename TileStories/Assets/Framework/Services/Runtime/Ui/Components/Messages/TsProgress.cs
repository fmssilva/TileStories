using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Progress as a bar, segments, a ring or a media time bar, with its count in words or its two clocks.
    // Progress (the Lab's components/messages.js "progress"): a bar (a share), segments (n of m: read, the current one, the rest), or a
    // ring (F23, progress only: a track and an arc round an icon). The count in words ("2 of 4", F28) beside segments and the ring
    // (The count in words: On); Clocks: the time gone and the length either side of the bar (a guide's tour, GUIDE-10). One height per
    // shape (U-CL D-22): the bar --ts-progress-height, thin, segments and the ring's line --ts-segment-height; one track colour,
    // --ts-progress-track. Listening: the thin line lit whole while the app listens (FIND-8). The ring's track is its own round border;
    // its arc is drawn by StrokeArc (the kit's one arc painter: the avatar's ring draws with it too) in its text colour (the accent) at
    // the border's width, from the top, clockwise. TsDots draws the dots form. Time (App > 1.2.4 Segment bar; MD-343, 477, 561; K8,
    // AT-183): a video's, audio's or animation's time bar -- one span per piece the caller lays out (x and width in points, each filled
    // as far as it played), the rest thin (--ts-segment-height) and the current span the bar's height (--ts-progress-height, D-22), the
    // numbered names under them while they fit (else only the marks), the touched span's name for a moment, a 32 pt touch band round the
    // line (--ts-scrub-band) and >= 12 pt clear under it (--ts-scrub-clear). It knows no chapters or clock: the caller maps its rule to
    // spans and a touch's x to a time.
    [UxmlElement]
    public partial class TsProgress : VisualElement
    {
        public const string Block = "ts-progress";
        public static readonly string[] Shapes = { "bar", "segments", "ring", "time" };

        // One time span as drawn: its place on the bar in points, current, how far it played (0..1), its caption ("" none)
        public readonly struct Span
        {
            public readonly float X;
            public readonly float Width;
            public readonly bool Current;
            public readonly float Fill;
            public readonly string Caption;

            public Span(float x, float width, bool current, float fill, string caption)
            {
                X = x;
                Width = width;
                Current = current;
                Fill = fill;
                Caption = caption ?? "";
            }
        }

        private readonly TsText _count = new("", "caption") { UnityBox = true, name = "count", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private VisualElement _track, _fill, _segs, _ring;
        private TsText _start, _end;
        private string _shape = "bar";
        private float _value;
        private int _n, _m;
        private VisualElement _band, _timeTrack, _names, _knob;
        private TsBadge _touched;
        private readonly List<VisualElement> _spans = new();
        private readonly List<Label> _captions = new();
        private bool _dragging;

        public TsProgress() : this("bar", 0.5f) { }

        // A bar or a ring at `value` (0-1)
        public TsProgress(string shape, float value, string icon = "sparkles")
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            _shape = Array.IndexOf(Shapes, shape) >= 0 ? shape : "bar";
            TsParts.Modifier(this, Block, Shapes, _shape);
            if (_shape == "time") { BuildTime(); return; }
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

        // Time: a touch or a drag at x points along the bar (the caller seeks there)
        public event Action<float> Touched;
        // Time: the bar's width changed (the caller lays its spans out again)
        public event Action<float> Resized;

        public VisualElement Band => _band;
        public IReadOnlyList<VisualElement> Segments => _spans;
        public IReadOnlyList<Label> Captions => _captions;
        public Label TouchedName => _touched?.Text;
        public VisualElement Knob => _knob;
        public float Width => _band == null || float.IsNaN(_band.contentRect.width) ? 0f : _band.contentRect.width;
        public bool NamesShown => _names != null && _names.style.display != DisplayStyle.None && _captions.Count > 0;

        // Time, marks only (the Mini's foot): no names row and a thinner band
        [UxmlAttribute] public bool Marks { get => ClassListContains(Block + "--marks"); set => EnableInClassList(Block + "--marks", value); }

        // Time: draw `spans`; `names`: their captions show under them (the caller asked SegmentBarRule.NamesFit)
        public void Show(IReadOnlyList<Span> spans, bool names)
        {
            if (_band == null) return;
            spans ??= Array.Empty<Span>();
            while (_spans.Count < spans.Count) AddSpan();
            while (_spans.Count > spans.Count)
            {
                int last = _spans.Count - 1;
                _spans[last].RemoveFromHierarchy();
                _spans.RemoveAt(last);
                _captions[last].RemoveFromHierarchy();
                _captions.RemoveAt(last);
            }
            for (int i = 0; i < spans.Count; i++)
            {
                var s = spans[i];
                var span = _spans[i];
                span.style.left = s.X;
                span.style.width = Mathf.Max(0f, s.Width);
                span.EnableInClassList(Block + "__span--current", s.Current);
                span[0].style.width = Length.Percent(Mathf.Clamp01(s.Fill) * 100f);
                var caption = _captions[i];
                caption.text = s.Caption;
                caption.style.left = s.X;
                caption.style.width = Mathf.Max(0f, s.Width);
                caption.EnableInClassList(Block + "__name--current", s.Current);
                ((TsText)caption).Weight = s.Current ? "bold" : "role";
            }
            _names.style.display = names && !Marks ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // Time: the touched span's name over the bar at x ("" hides it): the names that do not fit show one at a time (MD-343)
        public void ShowTouched(string name, float x)
        {
            if (_touched == null) return;
            _touched.Words = name ?? "";
            _touched.style.left = x;
            _touched.style.display = string.IsNullOrEmpty(name) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        // Time: the knob at x points (the time now); below 0 hides it
        public void ShowKnob(float x)
        {
            if (_knob == null) return;
            _knob.style.display = x < 0f || Marks ? DisplayStyle.None : DisplayStyle.Flex;
            _knob.style.left = Mathf.Max(0f, x);
        }

        // Time: the width of `caption` in points as the names row draws it (for SegmentBarRule.NamesFit)
        public float Measure(string caption)
        {
            var probe = _captions.Count > 0 ? _captions[0] : _touched.Text;
            return probe.MeasureTextSize(caption ?? "", 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x;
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

        private void BuildTime()
        {
            _band = new VisualElement { name = "band" };
            _band.AddToClassList(Block + "__band");
            _timeTrack = new VisualElement { name = "track", pickingMode = PickingMode.Ignore };
            _timeTrack.AddToClassList(Block + "__time-track");
            _band.Add(_timeTrack);
            Add(_band);
            _names = new VisualElement { name = "names", pickingMode = PickingMode.Ignore };
            _names.AddToClassList(Block + "__names");
            Add(_names);
            _knob = new VisualElement { name = "knob", pickingMode = PickingMode.Ignore };
            _knob.AddToClassList(Block + "__knob");
            _band.Add(_knob);
            ShowKnob(-1f);
            _touched = new TsBadge("", "tag") { name = "touched" };
            _touched.AddToClassList(Block + "__touched");
            _band.Add(_touched);
            ShowTouched("", 0f);
            pickingMode = PickingMode.Position;
            _band.RegisterCallback<PointerDownEvent>(Down);
            _band.RegisterCallback<PointerMoveEvent>(Move);
            _band.RegisterCallback<PointerUpEvent>(Up);
            _band.RegisterCallback<PointerCaptureOutEvent>(_ => _dragging = false);
            _band.RegisterCallback<GeometryChangedEvent>(_ => Resized?.Invoke(Width));
        }

        private void AddSpan()
        {
            var span = new VisualElement { pickingMode = PickingMode.Ignore };
            span.AddToClassList(Block + "__span");
            var fill = new VisualElement { pickingMode = PickingMode.Ignore };
            fill.AddToClassList(Block + "__span-fill");
            span.Add(fill);
            _timeTrack.Add(span);
            _spans.Add(span);
            var caption = new TsText("", "small") { UnityBox = true, pickingMode = PickingMode.Ignore, Ellipsis = true };
            caption.AddToClassList(Block + "__name");
            _names.Add(caption);
            _captions.Add(caption);
        }

        private void Down(PointerDownEvent e)
        {
            _dragging = true;
            _band.CapturePointer(e.pointerId);
            Touched?.Invoke(e.localPosition.x);
            e.StopPropagation();
        }

        private void Move(PointerMoveEvent e)
        {
            if (!_dragging || !_band.HasPointerCapture(e.pointerId)) return;
            Touched?.Invoke(e.localPosition.x);
        }

        private void Up(PointerUpEvent e)
        {
            _dragging = false;
            if (_band.HasPointerCapture(e.pointerId)) _band.ReleasePointer(e.pointerId);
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
