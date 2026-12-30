// The kit sheet: a dock form and a Peek/Half/Full stops form.
// Stops form Back: the client's inner things first, then a stop down, then close on the path's first page.
// Its paper parts wear the one glass through a volume (VolumeRule.Seen, seen at its token), never a USS background (U-KIT-ONE-LOOK).
using System;
using System.Collections.Generic;
using System.Linq;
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
        public const string StopsClass = Block + "--stops", PaperClass = Block + "__paper", ClearClass = Block + "--clear", PaperOnClass = Block + "--paper";
        public const string PaperWornClass = PaperClass + "--worn", PaperVolume = "paper-glass";
        public const string EdgeClass = Block + "__edge", NoRowClass = Block + "--no-row", GapClass = Block + "__gap", OverBarClass = Block + "--over-bar";

        private static readonly CustomStyleProperty<float> TopGapProperty = new("--ts-touch-target");

        private readonly TsVeil _dim = new("scrim") { name = "dim" };
        private readonly VisualElement _surface = new() { name = "surface" };
        private readonly TsGrabber _grab;
        private readonly TsTopBar _top;
        private readonly VisualElement _body;
        private readonly Form _form;
        private string _stop = "half";

        private readonly VisualElement _edge, _gap;
        private readonly Dictionary<string, float> _cmByBlock = new();
        private readonly Dictionary<DockHead, VisualElement> _lines = new();
        private DockHead _head = DockHead.None;
        private float _beforePanel = float.NaN;
        private Func<float> _room;
        private bool _draggedSince, _rise;
        private float _topGap;
        private string _block = "";
        private bool _opening;
        private float _inset;
        private TsNavBar _bar;
        private readonly HashSet<TsNavBar> _watched = new();

        public event Action<string> StopChanged;
        public event Action<float> HeightChanged;
        public event Action CloseRequested;

        public enum Form { Fixed, Dock, Stops }

        public TsSheet() : this("", "") { }

        public TsSheet(string title, string line, string stop = "half")
        {
            Build(out _grab, out _top, out _body);
            Title = title;
            Line = line;
            SetStop(stop);
        }

        public TsSheet(bool dock) : this(dock ? Form.Dock : Form.Fixed) { }

        public TsSheet(Form form)
        {
            _form = form;
            if (form == Form.Stops)
            {
                BuildStops();
                return;
            }
            Build(out _grab, out _top, out _body);
            if (form == Form.Fixed) { SetStop("half"); return; }
            _surface.AddToClassList(DockClass);
            _grab.Tap = null;
            _top.SetClose(null);
            _gap = new VisualElement { name = "gap" };
            _gap.AddToClassList(GapClass);
            _surface.Insert(_surface.IndexOf(_top) + 1, _gap);
            _edge = new VisualElement { name = "edge", pickingMode = PickingMode.Ignore };
            _edge.AddToClassList(EdgeClass);
            _surface.Add(_edge);
            Progress = -1f;
            Motion = new SheetMotion(_surface, DraggingClass) { FreeHeight = true, Floor = DockHeightRule.ToPt(DockHeightRule.FloorCm), Available = () => Room };
            Motion.Drag.TakeFrom(_grab);
            Motion.Drag.TakeFrom(_gap);
            Motion.Drag.TakeFrom(_top, true);
            _top.RegisterCallback<GeometryChangedEvent>(_ => Rise());
            Motion.Released += Rest;
            Motion.Released += (_, _) => _draggedSince = true;
            Motion.Tapped += ToggleHeight;
            Motion.HeightChanged += h => HeightChanged?.Invoke(h);
            RegisterCallback<GeometryChangedEvent>(_ => Measure());
            RegisterCallback<DetachFromPanelEvent>(_ => Unwatch());
            _surface.RegisterCallback<CustomStyleResolvedEvent>(e => { if (e.customStyle.TryGetValue(TopGapProperty, out float gap)) { _topGap = gap; Measure(); } });
            ShowHead();
        }

        private void BuildStops()
        {
            AddToClassList(Block + "__layer");
            AddToClassList(TsSurface.ChromeClass); // the sheet is a panel over the content (chrome role c, U-KIT-LAYERS-2)
            pickingMode = PickingMode.Ignore;
            _surface.AddToClassList(Block);
            _surface.AddToClassList(StopsClass);
            Paper = true;
            hierarchy.Add(_surface);
            RegisterCallback<AttachToPanelEvent>(_ => WearPapers());
            _surface.RegisterCallback<GeometryChangedEvent>(_ => WearPapers());
            Motion = new SheetMotion(_surface, DraggingClass) { Available = () => layout.height };
            Motion.Released += (stop, _) =>
            {
                if (stop == SheetStopRule.Stop.Dismissed) CloseRequested?.Invoke();
                else Rest(stop);
            };
            RegisterCallback<GeometryChangedEvent>(_ => Restop());
        }

        private void Build(out TsGrabber grab, out TsTopBar top, out VisualElement body)
        {
            AddToClassList(Block + "__layer");
            AddToClassList(TsSurface.ChromeClass); // the sheet is a panel over the content (chrome role c, U-KIT-LAYERS-2)
            pickingMode = PickingMode.Ignore;
            _dim.AddToClassList(Block + "__dim");
            hierarchy.Add(_dim);
            _surface.AddToClassList(Block);
            TsParts.AddFrameAndRing(_surface);
            TsParts.Volume(_surface).Surface = SurfaceRule.OneGlass;
            grab = new TsGrabber(Next);
            grab.AddToClassList(Block + "__grab");
            _surface.Add(grab);
            top = new TsTopBar(() => SetStop("peek"), null, null) { name = "head", Form = TsTopBar.InPanel };
            top.AddToClassList(Block + "__head");
            _surface.Add(top);
            body = new VisualElement { name = "body" };
            body.AddToClassList(Block + "__body");
            _surface.Add(body);
            hierarchy.Add(_surface);
        }

        public override VisualElement contentContainer => _body ?? this;
        public VisualElement Surface => _surface;
        public string Stop => _stop;
        public bool IsDock => _form == Form.Dock;
        public bool IsStops => _form == Form.Stops;
        public SheetMotion Motion { get; private set; }
        public VisualElement HeadLine => _top?.Held;
        public VisualElement OpenPanel => _top != null && _top.FiltersShown ? _top.FiltersRow : null;

        public TsTopBar Top => _top;
        public float Room => Mathf.Max(0f, layout.height - _inset);
        public float Inset => _inset;
        [UxmlAttribute] public string Title { get => _top?.TitleText ?? ""; set => _top?.SetTitle(value); }
        [UxmlAttribute] public string Line { get => _top?.Subtitle ?? ""; set { if (_top != null) _top.Subtitle = value; } }

        [UxmlAttribute] public bool Stacked { get => _surface.ClassListContains(Block + "--stacked"); set => _surface.EnableInClassList(Block + "--stacked", value); }
        [UxmlAttribute] public bool GrabberOff { get => _surface.ClassListContains(Block + "--grabber-off"); set => _surface.EnableInClassList(Block + "--grabber-off", value); }
        [UxmlAttribute] public bool Fit { get => _surface.ClassListContains(Block + "--fit"); set => _surface.EnableInClassList(Block + "--fit", value); }
        [UxmlAttribute] public bool Side { get => _surface.ClassListContains(Block + "--side"); set => _surface.EnableInClassList(Block + "--side", value); }
        [UxmlAttribute] public bool HeadOff { get => _surface.ClassListContains(Block + "--head-off"); set => _surface.EnableInClassList(Block + "--head-off", value); }

        public Func<float> PeekFrom { get; set; }
        public Func<float> TopGap { get; set; }
        public float HalfRatio { get; set; } = 0.5f;
        public bool OneStop { get; set; }
        public bool Paper
        {
            get => _surface.ClassListContains(PaperOnClass);
            set
            {
                _surface.EnableInClassList(PaperOnClass, value);
                _surface.EnableInClassList(ClearClass, !value);
            }
        }
        // The door for a page part that lies on the sheet's paper (a page slot, the sheet's scroll): marked here, worn by WearPapers;
        // a page never adds the sheet's classes itself.
        public static void OnPaper(VisualElement part)
        {
            if (part == null) throw new ArgumentNullException(nameof(part));
            part.AddToClassList(PaperClass);
        }

        public void WearPapers() => _surface.Query(className: PaperClass).ForEach(WearPaper);

        public static void WearPaper(VisualElement part)
        {
            if (part == null) throw new ArgumentNullException(nameof(part));
            part.AddToClassList(PaperClass);
            part.AddToClassList(PaperWornClass);
            var volume = part.hierarchy.Children().OfType<TsVolume>().FirstOrDefault(v => v.name == PaperVolume);
            if (volume == null)
            {
                volume = new TsVolume { name = PaperVolume };
                volume.AddToClassList(TsRoughFrame.SeedSkip);
                part.hierarchy.Insert(0, volume);
            }
            if (!Equals(volume.Surface, SurfaceRule.OneGlass)) volume.Surface = SurfaceRule.OneGlass;
        }

        public SheetStopRule.Stop StopAt => Motion?.Stop ?? SheetStopRule.Stop.Dismissed;

        public Func<bool> InnerBack { get; set; }
        public bool BackSteps { get; set; } = true;

        public void AnswerBack(PathPage page, Func<bool> root, Func<bool> stops = null) =>
            page.BackLast = () => Back(root?.Invoke() ?? true, stops?.Invoke() ?? true);

        public bool Back(bool root, bool stops = true)
        {
            if (!IsStops || !BackSteps || StopAt == SheetStopRule.Stop.Dismissed) return false;
            if (InnerBack?.Invoke() == true) return true;
            if (!stops) return false;
            var next = SheetStopRule.BackFrom(StopAt, OneStop);
            if (next != SheetStopRule.Stop.Dismissed)
            {
                Rest(next);
                return true;
            }
            if (!root) return false;
            CloseRequested?.Invoke();
            return true;
        }

        public void GrabZone(VisualElement area, bool ownOnly = false, bool swipe = false)
        {
            if (Motion == null) return;
            if (!swipe)
            {
                Motion.Drag.TakeFrom(area, ownOnly);
                return;
            }
            var grab = new SwipeGrab(area, SwipeGrabRule.ClaimsVertical);
            float startY = 0f;
            grab.Claimed += start => { startY = start.y; Motion.Drag.Begin(start.y); };
            grab.Moved += travel => Motion.Drag.To(startY + travel.y);
            grab.Released += _ => Motion.Drag.End();
            grab.Cancelled += Motion.Drag.End;
        }

        public bool Restop()
        {
            if (!IsStops) return false;
            float available = Motion.Available();
            if (float.IsNaN(available) || available <= 0f) return false;
            float peek = PeekFrom?.Invoke() ?? 0f;
            float gap = OneStop ? 0f : TopGap?.Invoke() ?? 0f;
            var stops = SheetStopRule.Compute(available, float.IsNaN(peek) ? 0f : peek, HalfRatio, float.IsNaN(gap) ? 0f : gap);
            Motion.SetStops(OneStop ? new SheetStopRule.Stops(stops.Peek, stops.Full, stops.Full) : stops);
            if (Motion.Stop != SheetStopRule.Stop.Dismissed && !Motion.Drag.IsDragging) Motion.ApplyHeight(Motion.Stops.HeightOf(Motion.Stop));
            return true;
        }

        public void Rest(SheetStopRule.Stop stop)
        {
            if (!IsStops) return;
            if (OneStop && stop == SheetStopRule.Stop.Half) stop = SheetStopRule.Stop.Full;
            if (stop == SheetStopRule.Stop.Dismissed)
            {
                Motion.SetStop(stop);
                Motion.Drag.Forget();
                _surface.RemoveFromClassList(DraggingClass);
                Motion.ApplyHeight(0f);
                return;
            }
            Motion.SetStop(stop);
            if (!Motion.Drag.IsDragging) Motion.ApplyHeight(Motion.Stops.HeightOf(stop));
            string was = _stop;
            _stop = stop == SheetStopRule.Stop.Full ? "full" : stop == SheetStopRule.Stop.Half ? "half" : "peek";
            if (was != _stop) StopChanged?.Invoke(_stop);
        }

        public void SetStop(string stop)
        {
            string to = Array.IndexOf(Stops, stop) >= 0 ? stop : "half";
            if (IsStops)
            {
                Rest(ToStop(to));
                return;
            }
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

        public void Seat(VisualElement page, VisualElement line, DockHead head = DockHead.FilterRow)
        {
            if (page != null && page.parent != this) Add(page);
            SetLine(head, line);
            Head = head;
        }

        public void SetLine(DockHead kind, VisualElement row)
        {
            if (kind == DockHead.None) return;
            if (row == null) _lines.Remove(kind);
            else _lines[kind] = row;
            if (kind == _head) ShowHead();
        }

        public void Panel(VisualElement panel, Func<float> room = null)
        {
            if (!IsDock || OpenPanel == panel) return;
            _room = room;
            bool was = OpenPanel != null;
            _top.Filters(panel);
            ShowHead();
            if (panel != null && !was)
            {
                _draggedSince = false;
                _beforePanel = float.NaN;
                _rise = true;
                Rise();
                schedule.Execute(Rise).Every(TsTopBar.RecheckMs).Until(() => !_rise || _draggedSince);
            }
            else if (panel == null && was)
            {
                if (!float.IsNaN(_beforePanel) && !_draggedSince) Rest(Mathf.Abs(_beforePanel - Motion.Stops.Half) < 0.5f ? SheetStopRule.Stop.Half : SheetStopRule.Stop.Peek, _beforePanel);
                _beforePanel = float.NaN;
                _rise = false;
            }
        }

        public static float RiseTo(float now, float need, float full) => now >= need - 0.5f ? now : Mathf.Min(need, full);

        private void Rise()
        {
            if (!_rise || _draggedSince || _opening || OpenPanel == null || Motion.Stops.Full <= 0f || Motion.Drag.IsDragging) return;
            float need = Need();
            if (float.IsNaN(need)) return;
            float to = RiseTo(Motion.TargetHeight, need, Motion.Stops.Full);
            if (to <= Motion.TargetHeight + 0.5f) return;
            if (float.IsNaN(_beforePanel)) _beforePanel = Motion.TargetHeight;
            var stop = to >= Motion.Stops.Full - 0.5f ? SheetStopRule.Stop.Full : to >= Motion.Stops.Half - 0.5f ? SheetStopRule.Stop.Half : SheetStopRule.Stop.Peek;
            Rest(stop, to, false);
        }

        private float Need()
        {
            Rect surface = _surface.worldBound, body = _body.worldBound, panel = OpenPanel.worldBound;
            if (float.IsNaN(surface.yMin) || float.IsNaN(body.yMin) || float.IsNaN(panel.height) || panel.height <= 0f) return float.NaN;
            float room = _room?.Invoke() ?? 0f;
            return body.yMin - surface.yMin + (float.IsNaN(room) ? 0f : Mathf.Max(0f, room));
        }

        private void ShowHead()
        {
            if (!IsDock) return;
            var line = _head == DockHead.None ? null : _lines.TryGetValue(_head, out var row) ? row : null;
            bool shown = line != null || OpenPanel != null;
            _surface.EnableInClassList(NoRowClass, !shown);
            _top.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            foreach (var other in _lines.Values)
                if (other != line) other.RemoveFromHierarchy();
            var was = _top.Held;
            if (was == line) return;
            _top.Hold(line);
            if (line != null && was != null && line.panel != null) UiMotion.Enter(line, "fade");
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
            if (float.IsNaN(layout.height) || layout.height <= 0f) return;
            FindBar();
            _inset = _bar == null ? 0f : DockHeightRule.Inset(worldBound.yMin, worldBound.yMax, layout.height, BarTop(_bar));
            _surface.style.bottom = _inset;
            _surface.EnableInClassList(OverBarClass, _inset > 0f);
            float available = Room;
            if (available <= 0f) return;
            Motion.SetStops(SheetStopRule.Compute(available, Motion.Floor, 0.5f, _topGap));
            if (_opening) { _opening = false; RestAtCm(HeightCm(_block)); }
            else if (!Motion.Drag.IsDragging && (Motion.Stop == SheetStopRule.Stop.Half || Motion.Stop == SheetStopRule.Stop.Full)) Motion.ApplyHeight(Motion.Stops.HeightOf(Motion.Stop));
            else if (!Motion.Drag.IsDragging && Motion.Stop == SheetStopRule.Stop.Peek && Motion.TargetHeight > Motion.Stops.Half) Motion.ApplyHeight(Motion.Stops.Half);
            Rise();
        }

        private void FindBar()
        {
            TsNavBar found = null;
            Rect layer = worldBound;
            panel?.visualTree.Query<TsNavBar>().ForEach(bar =>
            {
                if (_watched.Add(bar))
                {
                    bar.RegisterCallback<GeometryChangedEvent>(BarMoved);
                    bar.Disc.RegisterCallback<GeometryChangedEvent>(BarMoved);
                }
                if (!bar.Shown.AtBottom || !Seen(bar)) return;
                Rect at = bar.worldBound;
                float top = BarTop(bar);
                if (at.xMax <= layer.xMin || at.xMin >= layer.xMax || top <= layer.yMin || top >= layer.yMax) return;
                if (found == null || top < BarTop(found)) found = bar;
            });
            _bar = found;
        }

        private void Unwatch()
        {
            foreach (var bar in _watched)
            {
                bar.UnregisterCallback<GeometryChangedEvent>(BarMoved);
                bar.Disc.UnregisterCallback<GeometryChangedEvent>(BarMoved);
            }
            _watched.Clear();
            _bar = null;
        }

        public static float BarTop(TsNavBar bar)
        {
            float top = bar.worldBound.yMax - bar.BarHeight;
            var disc = bar.Disc.worldBound;
            return bar.Disc.resolvedStyle.display == DisplayStyle.Flex && disc.height > 0f && !float.IsNaN(disc.yMin) ? Mathf.Min(top, disc.yMin) : top;
        }

        private void BarMoved(GeometryChangedEvent e) => Measure();

        private static bool Seen(VisualElement e)
        {
            if (e.layout.height <= 0f || float.IsNaN(e.layout.height)) return false;
            for (var at = e; at != null; at = at.hierarchy.parent)
                if (at.resolvedStyle.display == DisplayStyle.None || at.resolvedStyle.visibility == Visibility.Hidden) return false;
            return true;
        }

        private void Rest(SheetStopRule.Stop stop, float height) => Rest(stop, height, true);

        private void Rest(SheetStopRule.Stop stop, float height, bool keep)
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
            if (keep && stop != SheetStopRule.Stop.Full) _cmByBlock[_block] = height / DockHeightRule.PtPerCm;
            if (was != _stop) StopChanged?.Invoke(_stop);
        }

        private void ToggleHeight()
        {
            _draggedSince = true;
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
            if (IsDock || IsStops) return;
            SetStop(Stops[(Array.IndexOf(Stops, _stop) + 1) % Stops.Length]);
        }
    }
}
