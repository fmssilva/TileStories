// Progress as a bar, segments or a media time bar, with its two clocks.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsProgress : VisualElement
    {
        public const string Block = "ts-progress";
        public static readonly string[] Shapes = { "bar", "segments", "time" };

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

        private VisualElement _track, _fill, _segs;
        private TsText _start, _end;
        private string _shape = "bar";
        private float _value;
        private int _n, _m;
        public const string NamedClass = Block + "--named";
        private VisualElement _band, _timeTrack, _names, _knob;
        private TsBadge _touched;
        private readonly List<VisualElement> _spans = new();
        private readonly List<Label> _captions = new();
        private bool _dragging;

        public TsProgress() : this("bar", 0.5f) { }

        public TsProgress(string shape, float value)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            _shape = Array.IndexOf(Shapes, shape) >= 0 ? shape : "bar";
            TsParts.Modifier(this, Block, Shapes, _shape);
            if (_shape == "time") { BuildTime(); return; }
            BuildBar();
            Value = value;
        }

        public TsProgress(int n, int m)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            _shape = "segments";
            TsParts.Modifier(this, Block, Shapes, _shape);
            _segs = new VisualElement { name = "segments", pickingMode = PickingMode.Ignore };
            _segs.AddToClassList(Block + "__segs");
            Add(_segs);
            Steps(n, m);
        }

        public string Shape => _shape;

        [UxmlAttribute]
        public bool Thin { get => ClassListContains(Block + "--thin"); set => EnableInClassList(Block + "--thin", value); }
        public float Value { get => _value; set { _value = Mathf.Clamp01(value); Show(); } }

        [UxmlAttribute]
        public bool Listening
        {
            get => ClassListContains(Block + "--listening");
            set { EnableInClassList(Block + "--listening", value); if (value) { Thin = true; Value = 1f; } }
        }
        public int Current => _n;
        public int Total => _m;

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

        public event Action<float> Touched;
        public event Action<float> Resized;

        public VisualElement Band => _band;
        public IReadOnlyList<VisualElement> Segments => _spans;
        public IReadOnlyList<Label> Captions => _captions;
        public Label TouchedName => _touched?.Text;
        public VisualElement Knob => _knob;
        public float Width => _band == null || float.IsNaN(_band.contentRect.width) ? 0f : _band.contentRect.width;
        public bool NamesShown => _names != null && _names.style.display != DisplayStyle.None && _captions.Count > 0;

        [UxmlAttribute] public bool Marks { get => ClassListContains(Block + "--marks"); set => EnableInClassList(Block + "--marks", value); }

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
            EnableInClassList(NamedClass, names && !Marks);
        }

        public void ShowTouched(string name, float x)
        {
            if (_touched == null) return;
            _touched.Words = name ?? "";
            _touched.style.left = x;
            _touched.style.display = string.IsNullOrEmpty(name) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public void ShowKnob(float x)
        {
            if (_knob == null) return;
            _knob.style.display = x < 0f || Marks ? DisplayStyle.None : DisplayStyle.Flex;
            _knob.style.left = Mathf.Max(0f, x);
        }

        public float Measure(string caption)
        {
            var probe = _captions.Count > 0 ? _captions[0] : _touched.Text;
            return probe.MeasureTextSize(caption ?? "", 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x;
        }

        public TsText StartClock => _start;
        public TsText EndClock => _end;

        public void Steps(int n, int m)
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
        }

        private void BuildBar()
        {
            _track = new VisualElement { name = "track", pickingMode = PickingMode.Ignore };
            _track.AddToClassList(Block + "__track");
            _fill = new VisualElement { name = "fill", pickingMode = PickingMode.Ignore };
            _fill.AddToClassList(Block + "__fill");
            _track.Add(_fill);
            Add(_track);
            ButtonStates.Hook(this, WearBar);
        }

        public const string TrackPick = ButtonStateRule.PickPrefix + "progress-track", FillPick = ButtonStateRule.PickPrefix + "progress-fill";

        private void WearBar()
        {
            if (_track == null || !ButtonStates.Wear(_track, _track, TrackPick, null, null, LineMark.None, "s")) return;
            ButtonStates.Wear(_fill, _fill, FillPick, null, null, LineMark.None, "s");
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

        private void Show()
        {
            if (_fill != null) _fill.style.width = Length.Percent(_value * 100f);
            if (_track != null && !TsSurface.Worn(_track)) WearBar();
        }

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
