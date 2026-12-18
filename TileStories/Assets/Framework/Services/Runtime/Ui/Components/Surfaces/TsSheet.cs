// The Sheet: Peek, Half or Full with its grabber; the dock: free height, thin head.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsSheet : VisualElement
    {
        public const string Block = "ts-sheet";
        public static readonly string[] Stops = { "peek", "half", "full" };
        public const string DockClass = Block + "--dock", DraggingClass = Block + "--dragging";
        public const string RowClass = Block + "__row", RowOnClass = Block + "__row-layer--on", EdgeClass = Block + "__edge";
        public const string NoRowClass = Block + "--no-row", GapClass = Block + "__gap";

        private static readonly CustomStyleProperty<float> TopGapProperty = new("--ts-touch-target");

        private readonly TsVeil _dim = new("scrim") { name = "dim" };
        private readonly VisualElement _surface = new() { name = "surface" };
        private readonly TsGrabber _grab;
        private readonly TsTopBar _top;
        private readonly VisualElement _body = new() { name = "body" };
        private string _stop = "half";

        private readonly VisualElement _row, _gap, _filters, _controls, _edge;
        private readonly Dictionary<string, float> _cmByBlock = new();
        private DockHead _head = DockHead.None;
        private float _topGap;
        private string _block = "";
        private bool _opening;

        public event Action<string> StopChanged;
        public event Action<float> HeightChanged;
        public event Action CloseRequested;

        public TsSheet() : this("", "") { }

        public TsSheet(string title, string line, string stop = "half")
        {
            Build(out _grab, out _top);
            Title = title;
            Line = line;
            SetStop(stop);
        }

        public TsSheet(bool dock)
        {
            Build(out _grab, out _top);
            if (!dock) { SetStop("half"); return; }
            _surface.AddToClassList(DockClass);
            _grab.Tap = null;
            _row = new VisualElement { name = "row" };
            _row.AddToClassList(RowClass);
            _gap = new VisualElement { name = "gap" };
            _gap.AddToClassList(GapClass);
            _filters = RowLayer("filters");
            _controls = RowLayer("controls");
            _edge = new VisualElement { name = "edge", pickingMode = PickingMode.Ignore };
            _edge.AddToClassList(EdgeClass);
            _surface.Insert(_surface.IndexOf(_body), _row);
            _surface.Insert(_surface.IndexOf(_body), _gap);
            _surface.Add(_edge);
            Progress = -1f;
            Motion = new SheetMotion(_surface, DraggingClass) { FreeHeight = true, Floor = DockHeightRule.ToPt(DockHeightRule.FloorCm), Available = () => layout.height };
            Motion.Drag.TakeFrom(_grab);
            Motion.Drag.TakeFrom(_gap);
            Motion.Drag.TakeFrom(_row, true);
            Motion.Released += Rest;
            Motion.Tapped += ToggleHeight;
            Motion.HeightChanged += h => HeightChanged?.Invoke(h);
            RegisterCallback<GeometryChangedEvent>(_ => Measure());
            _surface.RegisterCallback<CustomStyleResolvedEvent>(e => { if (e.customStyle.TryGetValue(TopGapProperty, out float gap)) { _topGap = gap; Measure(); } });
            ShowHead();
        }

        private void Build(out TsGrabber grab, out TsTopBar top)
        {
            AddToClassList(Block + "__layer");
            pickingMode = PickingMode.Ignore;
            _dim.AddToClassList(Block + "__dim");
            hierarchy.Add(_dim);
            _surface.AddToClassList(Block);
            TsParts.AddFrameAndRing(_surface);
            TsParts.Volume(_surface);
            grab = new TsGrabber(Next);
            grab.AddToClassList(Block + "__grab");
            _surface.Add(grab);
            top = new TsTopBar(() => SetStop("peek"), null, null) { name = "head", Form = TsTopBar.InPanel };
            top.AddToClassList(Block + "__head");
            _surface.Add(top);
            _body.AddToClassList(Block + "__body");
            _surface.Add(_body);
            hierarchy.Add(_surface);
        }

        private VisualElement RowLayer(string id)
        {
            var layer = new VisualElement { name = id };
            layer.AddToClassList(Block + "__row-layer");
            _row.Add(layer);
            return layer;
        }

        public override VisualElement contentContainer => _body ?? this;
        public VisualElement Surface => _surface;
        public string Stop => _stop;
        public bool IsDock => Motion != null;
        public SheetMotion Motion { get; }
        public VisualElement HeadRow => _row;
        public VisualElement FilterRow => _filters;
        public VisualElement ControlRow => _controls;

        public TsTopBar Top => _top;
        [UxmlAttribute] public string Title { get => _top.TitleText; set => _top.SetTitle(value); }
        [UxmlAttribute] public string Line { get => _top.Subtitle; set => _top.Subtitle = value; }

        [UxmlAttribute] public bool Stacked { get => _surface.ClassListContains(Block + "--stacked"); set => _surface.EnableInClassList(Block + "--stacked", value); }
        [UxmlAttribute] public bool GrabberOff { get => _surface.ClassListContains(Block + "--grabber-off"); set => _surface.EnableInClassList(Block + "--grabber-off", value); }
        [UxmlAttribute] public bool Fit { get => _surface.ClassListContains(Block + "--fit"); set => _surface.EnableInClassList(Block + "--fit", value); }
        [UxmlAttribute] public bool Side { get => _surface.ClassListContains(Block + "--side"); set => _surface.EnableInClassList(Block + "--side", value); }
        [UxmlAttribute] public bool HeadOff { get => _surface.ClassListContains(Block + "--head-off"); set => _surface.EnableInClassList(Block + "--head-off", value); }

        public void SetStop(string stop)
        {
            string to = Array.IndexOf(Stops, stop) >= 0 ? stop : "half";
            bool changed = to != _stop;
            _stop = to;
            _dim.EnableInClassList(Block + "__dim--on", _stop == "full");
            if (IsDock)
            {
                var s = ToStop(_stop);
                Motion.SetStop(s);
                if (!Motion.Drag.IsDragging) Motion.ApplyHeight(Motion.Stops.HeightOf(s));
            }
            else TsParts.Modifier(_surface, Block, Stops, _stop);
            if (changed) StopChanged?.Invoke(_stop);
        }

        public DockHead Head
        {
            get => _head;
            set
            {
                _head = value;
                ShowHead();
            }
        }

        private void ShowHead()
        {
            if (_row == null) return;
            _surface.EnableInClassList(NoRowClass, _head == DockHead.None);
            _filters.EnableInClassList(RowOnClass, _head == DockHead.FilterRow);
            _controls.EnableInClassList(RowOnClass, _head == DockHead.PageControls);
            _filters.pickingMode = _head == DockHead.FilterRow ? PickingMode.Position : PickingMode.Ignore;
            _controls.pickingMode = _head == DockHead.PageControls ? PickingMode.Position : PickingMode.Ignore;
        }

        public float Progress
        {
            get => _edge == null || _edge.style.display == DisplayStyle.None ? -1f : _edge.style.width.value.value / 100f;
            set
            {
                if (_edge == null) return;
                _edge.style.display = value < 0f ? DisplayStyle.None : DisplayStyle.Flex;
                _edge.style.width = Length.Percent(Mathf.Clamp01(value) * 100f);
            }
        }

        public string BlockKey
        {
            get => _block;
            set
            {
                _block = value ?? "";
                if (IsDock && Motion.Stop != SheetStopRule.Stop.Dismissed) RestAtCm(HeightCm(_block));
            }
        }

        public Func<string, float> BlockCm { get; set; }

        public float HeightCm(string block) =>
            _cmByBlock.TryGetValue(block ?? "", out float cm) ? cm : BlockCm?.Invoke(block ?? "") ?? DockHeightRule.FloorCm;

        public void Open(string block)
        {
            _block = block ?? "";
            _opening = true;
            Measure();
        }

        private void RestAtCm(float cm)
        {
            float pt = Magnetised(DockHeightRule.ToPt(DockHeightRule.Clamp(cm, Motion.Available())));
            Motion.SetStop(SheetStopRule.Stop.Peek);
            _stop = "peek";
            Motion.ApplyHeight(Mathf.Min(pt, Motion.Stops.Half));
        }

        private void Measure()
        {
            if (!IsDock) return;
            float available = layout.height;
            if (float.IsNaN(available) || available <= 0f) return;
            Motion.SetStops(SheetStopRule.Compute(available, Motion.Floor, 0.5f, _topGap));
            if (_opening) { _opening = false; RestAtCm(HeightCm(_block)); }
            else if (!Motion.Drag.IsDragging && (Motion.Stop == SheetStopRule.Stop.Half || Motion.Stop == SheetStopRule.Stop.Full)) Motion.ApplyHeight(Motion.Stops.HeightOf(Motion.Stop));
        }

        private void Rest(SheetStopRule.Stop stop, float height)
        {
            if (stop == SheetStopRule.Stop.Dismissed)
            {
                if (CloseRequested != null) { CloseRequested(); return; }
                stop = SheetStopRule.Stop.Peek;
                height = Motion.Floor;
            }
            string was = _stop;
            _stop = stop == SheetStopRule.Stop.Full ? "full" : stop == SheetStopRule.Stop.Half ? "half" : "peek";
            _dim.EnableInClassList(Block + "__dim--on", _stop == "full");
            Motion.SetStop(stop);
            Motion.ApplyHeight(height);
            if (stop != SheetStopRule.Stop.Full) _cmByBlock[_block] = height / DockHeightRule.PtPerCm;
            if (was != _stop) StopChanged?.Invoke(_stop);
        }

        private void ToggleHeight()
        {
            float half = Motion.Stops.Half / DockHeightRule.PtPerCm;
            float own = DockHeightRule.Clamp(BlockCm?.Invoke(_block) ?? DockHeightRule.FloorCm, Motion.Available());
            float to = DockHeightRule.Toggle(Motion.TargetHeight / DockHeightRule.PtPerCm, own, half);
            Rest(Mathf.Approximately(to, half) ? SheetStopRule.Stop.Half : SheetStopRule.Stop.Peek, Magnetised(DockHeightRule.ToPt(to)));
        }

        private float Magnetised(float pt)
        {
            var magnet = Motion.Magnet?.Invoke() ?? (0f, 0f);
            return SheetStopRule.Magnetise(pt, magnet.Height, magnet.Below);
        }

        private static SheetStopRule.Stop ToStop(string stop) => stop == "full" ? SheetStopRule.Stop.Full : stop == "peek" ? SheetStopRule.Stop.Peek : SheetStopRule.Stop.Half;

        private void Next()
        {
            if (IsDock) return;
            SetStop(Stops[(Array.IndexOf(Stops, _stop) + 1) % Stops.Length]);
        }
    }
}
