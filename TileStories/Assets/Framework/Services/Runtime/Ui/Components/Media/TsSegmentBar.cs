using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The time bar of a video, audio or animation: segments, their names, a touch band.
    // The time bar (App > 1.2.4 Segment bar; MD-343, 477, 561): one segment per span the caller lays out (x and width in points, the
    // current one taller, each filled as far as it played), the numbered names under them while they fit (else only the marks), the
    // touched segment's name for a moment. A 32 pt touch band round the line (--ts-scrub-band) and >= 12 pt clear under it
    // (--ts-scrub-clear). It knows no chapters or clock: the caller maps its rule to spans and a touch's x to a time.
    [UxmlElement]
    public partial class TsSegmentBar : VisualElement
    {
        public const string Block = "ts-segbar";

        // One segment as drawn: its place on the bar in points, current, how far it played (0..1), its caption ("" none)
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

        private readonly VisualElement _band = new() { name = "band" };
        private readonly VisualElement _track = new() { name = "track", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _names = new() { name = "names", pickingMode = PickingMode.Ignore };
        private readonly TsText _touched = new("", "small") { UnityBox = true, name = "touched", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private readonly VisualElement _knob = new() { name = "knob", pickingMode = PickingMode.Ignore };
        private readonly List<VisualElement> _segments = new();
        private readonly List<Label> _captions = new();
        private bool _dragging;

        public TsSegmentBar()
        {
            AddToClassList(Block);
            _band.AddToClassList(Block + "__band");
            _track.AddToClassList(Block + "__track");
            _band.Add(_track);
            Add(_band);
            _names.AddToClassList(Block + "__names");
            Add(_names);
            _knob.AddToClassList(Block + "__knob");
            _band.Add(_knob);
            ShowKnob(-1f);
            _touched.AddToClassList(Block + "__touched");
            _band.Add(_touched);
            ShowTouched("", 0f);
            _band.RegisterCallback<PointerDownEvent>(Down);
            _band.RegisterCallback<PointerMoveEvent>(Move);
            _band.RegisterCallback<PointerUpEvent>(Up);
            _band.RegisterCallback<PointerCaptureOutEvent>(_ => _dragging = false);
            _band.RegisterCallback<GeometryChangedEvent>(_ => Resized?.Invoke(Width));
        }

        // A touch or a drag at x points along the bar (the caller seeks there)
        public event Action<float> Touched;
        // The bar's width changed: the caller lays its spans out again
        public event Action<float> Resized;

        public VisualElement Band => _band;
        public IReadOnlyList<VisualElement> Segments => _segments;
        public IReadOnlyList<Label> Captions => _captions;
        public Label TouchedName => _touched;
        public VisualElement Knob => _knob;
        public float Width => float.IsNaN(_band.contentRect.width) ? 0f : _band.contentRect.width;
        public bool NamesShown => _names.style.display != DisplayStyle.None && _captions.Count > 0;

        // Marks only (the Mini's foot): no names row and a thinner band
        [UxmlAttribute] public bool Marks { get => ClassListContains(Block + "--marks"); set => EnableInClassList(Block + "--marks", value); }

        // Draw `spans`; `names`: their captions show under them (the caller asked SegmentBarRule.NamesFit)
        public void Show(IReadOnlyList<Span> spans, bool names)
        {
            spans ??= Array.Empty<Span>();
            while (_segments.Count < spans.Count) AddSegment();
            while (_segments.Count > spans.Count)
            {
                int last = _segments.Count - 1;
                _segments[last].RemoveFromHierarchy();
                _segments.RemoveAt(last);
                _captions[last].RemoveFromHierarchy();
                _captions.RemoveAt(last);
            }
            for (int i = 0; i < spans.Count; i++)
            {
                var s = spans[i];
                var seg = _segments[i];
                seg.style.left = s.X;
                seg.style.width = Mathf.Max(0f, s.Width);
                seg.EnableInClassList(Block + "__seg--current", s.Current);
                seg[0].style.width = Length.Percent(Mathf.Clamp01(s.Fill) * 100f);
                var caption = _captions[i];
                caption.text = s.Caption;
                caption.style.left = s.X;
                caption.style.width = Mathf.Max(0f, s.Width);
                caption.EnableInClassList(Block + "__name--current", s.Current);
                ((TsText)caption).Weight = s.Current ? "bold" : "role";
            }
            _names.style.display = names && !Marks ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // The touched segment's name over the bar at x ("" hides it): the names that do not fit show one at a time (MD-343)
        public void ShowTouched(string name, float x)
        {
            _touched.text = name ?? "";
            _touched.style.left = x;
            _touched.style.display = string.IsNullOrEmpty(name) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        // The knob at x points (the time now); below 0 hides it
        public void ShowKnob(float x)
        {
            _knob.style.display = x < 0f || Marks ? DisplayStyle.None : DisplayStyle.Flex;
            _knob.style.left = Mathf.Max(0f, x);
        }

        // The width of `caption` in points as the names row draws it (for SegmentBarRule.NamesFit)
        public float Measure(string caption)
        {
            var probe = _captions.Count > 0 ? _captions[0] : _touched;
            return probe.MeasureTextSize(caption ?? "", 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x;
        }

        private void AddSegment()
        {
            var seg = new VisualElement { pickingMode = PickingMode.Ignore };
            seg.AddToClassList(Block + "__seg");
            var fill = new VisualElement { pickingMode = PickingMode.Ignore };
            fill.AddToClassList(Block + "__fill");
            seg.Add(fill);
            _track.Add(seg);
            _segments.Add(seg);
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
    }
}
