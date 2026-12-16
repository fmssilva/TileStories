using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Sheet: Peek, Half or Full with its grabber; the dock: free height, thin head.
    // The Sheet and grabber (the Lab's components/surfaces.js "sheet"): the card's ground with the top corners, docked at its host's
    // foot, sized by its stop -- Peek (its title row), Half, Full (a touch target short of the top, the scrim behind it) -- the grabber
    // (TsGrabber, 36 x 5 pt in its target: a tap moves it one stop; Grabber On / Off; Fit: its content's height; Side: a side sheet), its head (the Top bar in a panel, TsTopBar.InPanel: the
    // heading, its line and ✕ to Peek; HeadOff leaves it out) and its body.
    // The dock (MD-164, 191, 264, 266, 267, 309): the same ground on the App tab's sheet engine (SheetMotion): free in height between its
    // floor (Peek 3 cm) and Half, a flick snaps, a client's magnet draws a low rest to its fitting height (SheetMotion.Magnet); a thin
    // head = a 12 pt grab zone (the handle 36 x 4 pt, 4 pt from the top), 6 pt more for
    // the drag (MD-650: one token, --ts-dock-head-gap, every tab; a layer over the row's top margin, after the row, so no button's
    // touch target reaches into it) and ONE 40 pt row
    // (the page's filters or its controls, a cross-fade between them; none = the content 16 pt from the top), no plate; the 3 pt progress
    // edge on its top edge while the page plays; a tap on the handle toggles the block's height and half the screen; each block's height
    // is remembered for the visit. Playful: the sheet's frame line (sheet per mode).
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

        // The dock's parts (null on the classic sheet)
        private readonly VisualElement _row, _gap, _filters, _controls, _edge;
        private readonly Dictionary<string, float> _cmByBlock = new();
        private DockHead _head = DockHead.None;
        private float _topGap;
        private string _block = "";
        private bool _opening;

        // Raised when the stop changes (the grabber's tap, the close; the dock: where a release rests)
        public event Action<string> StopChanged;
        // The dock's height changed (pt; a rest or a drag step): what the dock's content fits to (the grid, U-MD4b)
        public event Action<float> HeightChanged;
        // The dock was pulled away (a slow release under 0.6 x its floor, or a flick down from it); no listener = it springs back
        public event Action CloseRequested;

        public TsSheet() : this("", "") { }

        public TsSheet(string title, string line, string stop = "half")
        {
            Build(out _grab, out _top);
            Title = title;
            Line = line;
            SetStop(stop);
        }

        // The dock: free height, thin head, no title
        public TsSheet(bool dock)
        {
            Build(out _grab, out _top);
            if (!dock) { SetStop("half"); return; }
            _surface.AddToClassList(DockClass);
            // - the handle is the drag's: a tap on it toggles the height (SheetMotion.Tapped), never the classic one-stop-on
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
        // The dock's engine (null on the classic sheet): its height, stops and drag
        public SheetMotion Motion { get; }
        // The dock's head row and its two layers: the client's filters (FilterRow) and the page's controls (PageControls)
        public VisualElement HeadRow => _row;
        public VisualElement FilterRow => _filters;
        public VisualElement ControlRow => _controls;

        // The head: the Top bar in a panel (its heading, line and ✕)
        public TsTopBar Top => _top;
        [UxmlAttribute] public string Title { get => _top.TitleText; set => _top.SetTitle(value); }
        [UxmlAttribute] public string Line { get => _top.Subtitle; set => _top.Subtitle = value; }

        // ST-88: opens over another sheet or the card: the App tab's stacked glass (--ts-glass-stack), near solid
        [UxmlAttribute] public bool Stacked { get => _surface.ClassListContains(Block + "--stacked"); set => _surface.EnableInClassList(Block + "--stacked", value); }
        // The grabber on its top (Grabber: On) or none (the sheet moves by its own controls)
        [UxmlAttribute] public bool GrabberOff { get => _surface.ClassListContains(Block + "--grabber-off"); set => _surface.EnableInClassList(Block + "--grabber-off", value); }
        // Fit: as tall as its content (a short menu, a few rows) at any stop, never a stop's height
        [UxmlAttribute] public bool Fit { get => _surface.ClassListContains(Block + "--fit"); set => _surface.EnableInClassList(Block + "--fit", value); }
        // Side: the whole height of its layer, hung from the top at the layer's right (a landscape tablet's side sheet: its client sizes
        // the layer, ScreenFormatRule.SideSheet)
        [UxmlAttribute] public bool Side { get => _surface.ClassListContains(Block + "--side"); set => _surface.EnableInClassList(Block + "--side", value); }
        // No head (the client's own words and ⌄ in its place)
        [UxmlAttribute] public bool HeadOff { get => _surface.ClassListContains(Block + "--head-off"); set => _surface.EnableInClassList(Block + "--head-off", value); }

        // Move to `stop` (peek, half, full); the dock rests at that stop's height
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

        // ----- the dock -----

        // What the head row shows (DockHeadRule.Of): the filters, the page's controls, or nothing (the content 16 pt from the top). The two
        // rows cross-fade (MD-309: --ts-duration; Reduce Motion = a cut, the motion-reduced root zeroes it)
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

        // How far the page has played, 0..1: the 3 pt accent edge along the top edge (MD-266, 267); below 0 hides it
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

        // The block the dock holds now: it opens at that block's remembered height, else the block's own (BlockCm)
        public string BlockKey
        {
            get => _block;
            set
            {
                _block = value ?? "";
                if (IsDock && Motion.Stop != SheetStopRule.Stop.Dismissed) RestAtCm(HeightCm(_block));
            }
        }

        // A block's own height in cm (the card's data through CardDockRule); none = the floor
        public Func<string, float> BlockCm { get; set; }

        // The block's height for this visit: the one the visitor left it at, else its own
        public float HeightCm(string block) =>
            _cmByBlock.TryGetValue(block ?? "", out float cm) ? cm : BlockCm?.Invoke(block ?? "") ?? DockHeightRule.FloorCm;

        // Open (or rest) at the block's height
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
            // - opened before its first layout: it rests once it is measured; at Half or Full it follows the new stops
            if (_opening) { _opening = false; RestAtCm(HeightCm(_block)); }
            else if (!Motion.Drag.IsDragging && (Motion.Stop == SheetStopRule.Stop.Half || Motion.Stop == SheetStopRule.Stop.Full)) Motion.ApplyHeight(Motion.Stops.HeightOf(Motion.Stop));
        }

        // A release found its rest (SheetStopRule.SnapFree): the height is kept for the block; pulled away = closed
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

        // A tap on the handle (MD-191): the block's height <-> half the screen
        private void ToggleHeight()
        {
            float half = Motion.Stops.Half / DockHeightRule.PtPerCm;
            float own = DockHeightRule.Clamp(BlockCm?.Invoke(_block) ?? DockHeightRule.FloorCm, Motion.Available());
            float to = DockHeightRule.Toggle(Motion.TargetHeight / DockHeightRule.PtPerCm, own, half);
            Rest(Mathf.Approximately(to, half) ? SheetStopRule.Stop.Half : SheetStopRule.Stop.Peek, Magnetised(DockHeightRule.ToPt(to)));
        }

        // A low rest drawn to the client's magnet (SheetMotion.Magnet), if it set one
        private float Magnetised(float pt)
        {
            var magnet = Motion.Magnet?.Invoke() ?? (0f, 0f);
            return SheetStopRule.Magnetise(pt, magnet.Height, magnet.Below);
        }

        private static SheetStopRule.Stop ToStop(string stop) => stop == "full" ? SheetStopRule.Stop.Full : stop == "peek" ? SheetStopRule.Stop.Peek : SheetStopRule.Stop.Half;

        // The grabber's tap: one stop on, Full back to Peek (the classic sheet; the dock's handle toggles, ToggleHeight)
        private void Next()
        {
            if (IsDock) return;
            SetStop(Stops[(Array.IndexOf(Stops, _stop) + 1) % Stops.Length]);
        }
    }
}
