using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;

namespace TileStories.Services
{
    // The Sub-row: a row of buttons whose open one shows its second row under it.
    // The App tab's Sub-row (1.2.4; OT-44..51, OT-57, OT-64, OT-66, OT-71, OT-76, OT-77): its own row of pills, or Alone (OT-49): only the
    // second row, for a client that draws its own buttons (On tap) and puts Tab under its open one. Kinds (AddKind) are the compact size:
    // icon over word, one line (OT-57/64). Layout: Row (the raised glass level, rounded corners, its long line on top; OT-71/77) or
    // Scroll (OT-76: a vertical parchment roll between two wooden rollers, the kinds down it). A soft chevron closes it on the Sub-row's own line (OT-104:
    // Row: the end of its long line, which stops short of it; Scroll: the top roller's right end). A row too long for its line slides; a mist at its far edge says more kinds wait
    // there (OT-47, OT-105: kinds left-aligned at the normal gap, a soft mist; --over, gone at the end: --end; the Lab's nav.js), only at the
    // container's edge when there is no room (OT-117), the kind it cuts fading itself (OT-113); the kinds close together (OT-117).
    // U-MD2b (MD-148, 166, 167, 185, 336, 392, 483): the well's look (raised, sunk, glow) and the period keys' look (raised,
    // glow_underline, outline: 2 pt gaps, 22 pt dots, the chosen in accent and ~30 pt (MD-680), the moment in CTA gold), app picks or per
    // row; every dot sits in a cell the chosen's size, so the dates keep one line and the track runs through the dots' centres; the inner
    // line (four round corners, its up a Secondary TsChevron on the tab glass, centred on its accent top line; its stops = AddInnerDot, on
    // their own track; while it shows, the chosen moment's date wears a small up mark, md-22). The well is the When block
    // (keys, dots, inner line; MD-148/166); the inner title in caps (md-22). Head (md-22, MD-481): the open filters' panel head, no long line nor chevron, its kinds round
    // discs over their words, the chosen ringed in accent with its check (ChosenKind), a CTA kind lit gold.
    [UxmlElement]
    public partial class SubRowView : VisualElement
    {
        public const string Block = "ts-subrow";
        public const string LinesOption = "lines";
        public static readonly string[] LinesValues = { "both", "long" };

        public const string LayoutOption = "layout";
        public static readonly string[] LayoutValues = { "row", "scroll" };

        public static string AppLines { get; private set; } = "both";

        public const string WellOption = "well";
        public static readonly string[] WellLooks = { "raised", "sunk", "glow" };
        public const string PeriodOption = "period";
        public static readonly string[] PeriodLooks = { "raised", "glow_underline", "outline" };
        public static string AppWellLook { get; private set; } = "raised";
        public static string AppPeriodLook { get; private set; } = "raised";
        public const string EdgeOption = "edge";
        public static readonly string[] EdgeLooks = { "rule", "arc", "arc-relief" };
        public static string AppEdgeLook { get; private set; } = "rule";
        private string _edgeLook = "";

        private string _wellLook = "", _periodLook = "";
        private readonly VisualElement _periods = Part("periods");
        private readonly VisualElement _keys = Part("keys");
        private readonly VisualElement _dots = Part("dots");
        private readonly List<Button> _periodKeys = new();
        private readonly List<Button> _periodDots = new();
        private int _chosenKey = -1, _chosenDot = -1, _momentDot = -1, _chosenKind = -1;

        private readonly VisualElement _main = Part("main");
        private readonly VisualElement _row = Part("row");
        private readonly VisualElement _subs = Part("subs");
        private readonly List<VisualElement> _cells = new();
        private readonly List<TsButton> _buttons = new();
        private readonly List<TsIconButton> _kinds = new();
        private int _open = -1;
        private string _lines = "", _layout = "row";
        private bool _alone, _shown;
        private readonly FadePainter _mistFade = new(new FadeOptions(new List<FadeStop>(), true));
        // The mist's width (pt: --ts-space-6, the Lab's)
        public static float MistW => KitTheme.Number("--ts-subrow-mist");
        // The mist's most opaque, at the row's very edge (OT-105: soft, never a solid band)
        public static float MistPeak => KitTheme.Number("--ts-subrow-mist-peak");
        // A cut kind's opacity as its last sliver leaves (OT-113)
        public static float CutFloor => KitTheme.Number("--ts-subrow-cut-floor");

        // The mist at the row's far edge while kinds wait past it (OT-47)
        public VisualElement Mist { get; }
        public bool Over => ClassListContains(Block + "--over");
        public bool AtEnd => ClassListContains(Block + "--end");

        public event Action<int> OpenChanged;
        // The chevron pressed (Alone: the client closes its open button)
        public event Action Closed;

        public SubRowView()
        {
            AddToClassList(Block);
            Tab = Part("tab");
            Tab.Add(TsParts.Frame());
            Rule = Part("rule");
            Rule.Add(TsParts.Frame());
            Add(_main);
            Paper = new ScrollPaper();
            _row.Add(Paper);
            _row.Add(Rule);
            Arc = new SubRowArc();
            _row.Add(Arc);
            TsParts.Volume(_row);
            // - one line that never wraps: past the row's width it slides (OT-47)
            Slide = new ScrollView(ScrollViewMode.Horizontal) { name = "subrow-slide" };
            Slide.AddToClassList(Block + "__slide");
            Slide.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            Slide.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            Slide.Add(_subs);
            _row.Add(Slide);
            Mist = Part("mist");
            Mist.AddManipulator(_mistFade);
            _row.Add(Mist);
            Slide.RegisterCallback<GeometryChangedEvent>(_ => Measure());
            _subs.RegisterCallback<GeometryChangedEvent>(_ => Measure());
            Slide.horizontalScroller.valueChanged += _ => Measure();
            TsParts.Volume(_periods);
            _periods.Add(_keys);
            _dots.Add(Track());
            _periods.Add(_dots);
            _row.Add(_periods);
            Chevron = new TsChevron(TsChevron.Down, TsChevron.Secondary, Close) { name = "subrow-close" };
            Chevron.AddToClassList(Block + "__close");
            Chevron.Wear(TsChevron.RowClose, true);
            _row.Add(Chevron);
            Add(_row);
            RegisterCallback<AttachToPanelEvent>(_ => ShowLines());
            ShowLines();
            Layout = "row";
            Show();
        }

        public VisualElement Tab { get; }
        public VisualElement Rule { get; }
        public SubRowArc Arc { get; }
        public VisualElement SecondRow => _row;
        public ScrollPaper Paper { get; }
        public ScrollView Slide { get; }
        public TsChevron Chevron { get; }
        public IReadOnlyList<TsIconButton> Kinds => _kinds;
        public IReadOnlyList<TsButton> Buttons => _buttons;
        public IReadOnlyList<VisualElement> Cells => _cells;

        public int Open
        {
            get => _open;
            set { _open = value >= 0 && value < _buttons.Count ? value : -1; Show(); }
        }

        [UxmlAttribute] public string Layout { get => _layout; set { _layout = Array.IndexOf(LayoutValues, value) >= 0 ? value : "row"; TsParts.Option(this, Block, LayoutOption, LayoutValues, _layout); ShowFaces(); } }

        [UxmlAttribute] public bool Head { get => ClassListContains(Block + "--head"); set { EnableInClassList(Block + "--head", value); ShowKinds(); } }

        // Only the second row: the client's own buttons open it (Shown)
        [UxmlAttribute] public bool Alone { get => _alone; set { _alone = value; Show(); } }
        public bool Shown { get => _alone ? _shown : _open >= 0; set { _shown = value; Show(); } }

        [UxmlAttribute] public string Lines { get => _lines; set { _lines = Array.IndexOf(LinesValues, value) >= 0 ? value : ""; ShowLines(); } }

        public string ShownLines => _lines != "" ? _lines : AppLines;

        [UxmlAttribute] public string WellLook { get => _wellLook; set { _wellLook = Array.IndexOf(WellLooks, value) >= 0 ? value : ""; ShowLooks(); } }
        [UxmlAttribute] public string PeriodLook { get => _periodLook; set { _periodLook = Array.IndexOf(PeriodLooks, value) >= 0 ? value : ""; ShowLooks(); } }
        public string ShownWellLook => _wellLook != "" ? _wellLook : AppWellLook;
        public string ShownPeriodLook => _periodLook != "" ? _periodLook : AppPeriodLook;
        [UxmlAttribute] public string EdgeLook { get => _edgeLook; set { _edgeLook = Array.IndexOf(EdgeLooks, value) >= 0 ? value : ""; ShowLooks(); } }
        public string ShownEdgeLook => _edgeLook != "" ? _edgeLook : AppEdgeLook;

        public VisualElement Periods => _periods;
        public IReadOnlyList<Button> PeriodKeys => _periodKeys;
        public IReadOnlyList<Button> PeriodDots => _periodDots;
        public int ChosenKey { get => _chosenKey; set { _chosenKey = value; ShowPeriods(); } }
        public int ChosenDot { get => _chosenDot; set { _chosenDot = value; ShowPeriods(); } }
        public int MomentDot { get => _momentDot; set { _momentDot = value; ShowPeriods(); } }
        public int ChosenKind { get => _chosenKind; set { _chosenKind = value; ShowKinds(); } }

        public Button AddPeriodKey(string words, Action clicked = null)
        {
            var key = new TsPressable(Block + "__key", clicked) { name = "period-key-" + _periodKeys.Count };
            key.Add(TsParts.Frame());
            var label = new TsText(words, "small") { UnityBox = true, pickingMode = PickingMode.Ignore, Weight = "bold" };
            label.AddToClassList(Block + "__key-words");
            key.Add(label);
            _periodKeys.Add(key);
            _keys.Add(key);
            ShowPeriods();
            return key;
        }

        public Button AddPeriodDot(string words, Action clicked = null)
        {
            var stop = new TsPressable(Block + "__stop", clicked) { name = "period-dot-" + _periodDots.Count };
            Dot(stop, words);
            _periodDots.Add(stop);
            _dots.Add(stop);
            ShowPeriods();
            return stop;
        }

        public VisualElement AddInner(string title, Action closed = null)
        {
            var inner = Part("inner");
            TsParts.Volume(inner);
            inner.Add(Part("inner-rule"));
            var head = new TsText(title, "eyebrow") { name = "inner-title", pickingMode = PickingMode.Ignore, Caps = true };
            head.AddToClassList(Block + "__inner-title");
            inner.Add(head);
            var body = Part("inner-body");
            inner.Add(body);
            var up = new TsChevron(TsChevron.Up, TsChevron.Secondary, () => { inner.style.display = DisplayStyle.None; EnableInClassList(Block + "--inner", false); closed?.Invoke(); }) { name = "inner-close" };
            up.AddToClassList(Block + "__inner-close");
            up.Wear(TsChevron.OnTab, true);
            inner.Add(up);
            _periods.Add(inner);
            EnableInClassList(Block + "--periods", true);
            EnableInClassList(Block + "--inner", true);
            return body;
        }

        // A stop on an inner line's body (the moment's zoom stops): the period dots' look, on the body's own track (added with the first)
        public Button AddInnerDot(VisualElement body, string words, bool on, Action clicked = null)
        {
            if (body.childCount == 0) body.Add(Track());
            var stop = new TsPressable(Block + "__stop", clicked);
            Dot(stop, words);
            On(stop, on);
            body.Add(stop);
            return stop;
        }

        private static void Dot(VisualElement stop, string words)
        {
            var cell = Part("dot-cell");
            var dot = new TsStatusDot("stop") { name = "dot" };
            dot.AddToClassList(Block + "__dot");
            cell.Add(dot);
            stop.Add(cell);
            var label = new TsText(words, "caption") { UnityBox = true, pickingMode = PickingMode.Ignore };
            label.AddToClassList(Block + "__stop-words");
            var line = Part("stop-line");
            line.Add(label);
            var mark = TsChevron.Glyph(TsChevron.Up);
            mark.pickingMode = PickingMode.Ignore;
            mark.AddToClassList(Block + "__stop-mark");
            line.Add(mark);
            stop.Add(line);
        }

        private static VisualElement Track()
        {
            var track = Part("track");
            var line = new TsDivider(TsDivider.Track) { name = "track-line" };
            line.AddToClassList(Block + "__track-line");
            track.Add(line);
            return track;
        }

        // The era keys' layout (MD-120/134, 1.2.12 Periods look): Header = each key over its own points, its share of the row (SpanKey;
        // md-22), Tabs = the eras as plain tabs with a line between them; KeyLayout "" = the keys centred (the App tab's Sub-row)
        public static readonly string[] KeyLayouts = { "header", "tabs" };

        public void UseKeyLayout(string layout)
        {
            foreach (string l in KeyLayouts) EnableInClassList(Block + "--keys-" + l, l == layout);
        }

        public void SpanKey(int index, int points)
        {
            if (index >= 0 && index < _periodKeys.Count) _periodKeys[index].style.flexGrow = points < 1 ? 1 : points;
        }

        public static void UseWellLook(string look) => AppWellLook = Array.IndexOf(WellLooks, look) >= 0 ? look : WellLooks[0];
        public static void UsePeriodLook(string look) => AppPeriodLook = Array.IndexOf(PeriodLooks, look) >= 0 ? look : PeriodLooks[0];
        public static void UseEdgeLook(string look) => AppEdgeLook = Array.IndexOf(EdgeLooks, look) >= 0 ? look : EdgeLooks[0];

        public TsButton AddButton(string words, string icon = "", string role = "")
        {
            int index = _buttons.Count;
            var button = new TsButton(words, "tonal", "s", () => Toggle(index)) { Icon = icon };
            if (role != "") button.Role = role;
            var cell = Part("cell");
            cell.Add(button);
            _cells.Add(cell);
            _buttons.Add(button);
            _main.Add(cell);
            Show();
            return button;
        }

        public TsButton AddSub(string words, Action clicked = null)
        {
            var button = new TsButton(words, "tonal", "s", clicked);
            _subs.Add(button);
            return button;
        }

        // A kind in the second row, the compact size: its icon over its word (one line; 32 pt seen, 44 pt to the touch)
        public TsIconButton AddKind(string words, string icon, Action clicked = null)
        {
            var kind = new TsIconButton(icon, "glass", "s", clicked) { Label = words, Form = ButtonStateRule.FormChecked };
            kind.AddToClassList(Block + "__kind");
            _subs.Add(kind);
            _kinds.Add(kind);
            ShowKinds();
            return kind;
        }

        private void Close()
        {
            if (_alone) { Shown = false; Closed?.Invoke(); return; }
            Open = -1;
            OpenChanged?.Invoke(_open);
            Closed?.Invoke();
        }

        public static void UseLines(string lines) => AppLines = Array.IndexOf(LinesValues, lines) >= 0 ? lines : LinesValues[0];

        public static void ResetStaticState()
        {
            AppLines = LinesValues[0];
            AppWellLook = WellLooks[0];
            AppPeriodLook = PeriodLooks[0];
            AppEdgeLook = EdgeLooks[0];
        }

        private void Toggle(int index)
        {
            Open = _open == index ? -1 : index;
            OpenChanged?.Invoke(_open);
        }

        // Over: the kinds pass the slide's width (the mist shows, the row keeps room past the last); End: scrolled to the last (it goes)
        private void Measure()
        {
            float view = Slide.contentViewport.layout.width, all = _subs.layout.width;
            if (float.IsNaN(view) || float.IsNaN(all)) return;
            bool over = _layout == "row" && all > view + 0.5f;
            bool end = over && Slide.scrollOffset.x + view >= all - 1f;
            EnableInClassList(Block + "--over", over);
            EnableInClassList(Block + "--end", end);
            // - OT-113: the kind the container's edge cuts fades by how much of it is cut (the fade on the button itself); the rest whole
            float edge = Slide.scrollOffset.x + view;
            foreach (var k in _kinds)
            {
                var r = k.layout;
                float seen = over && !end && r.width > 0 ? Mathf.Clamp01((edge - r.x) / r.width) : 1f;
                k.style.opacity = seen >= 1f ? 1f : Mathf.Lerp(CutFloor, 1f, seen * seen);
            }
            if (!over) return;
            // - its colour the ground it stands on (the first opaque background up from the row)
            Color ground = default;
            for (var e = (VisualElement)_row; e != null && ground.a < 0.5f; e = e.parent) ground = e.resolvedStyle.backgroundColor;
            // - none found: the look's surface
            if (ground.a < 0.5f && ThemeController.TryResolverFor(this, out var theme)) theme.TryColour("--ts-surface", out ground);
            var clear = ground;
            clear.a = 0f;
            // - a soft mist (OT-105): it never turns solid, so the kind leaving under it still shows, in the dark too
            var soft = ground;
            soft.a = Mathf.Min(ground.a, MistPeak);
            _mistFade.Options = new FadeOptions(new List<FadeStop> { new(0f, clear), new(MistW, soft) }, true);
        }

        private void ShowLines()
        {
            TsParts.Option(this, Block, LinesOption, LinesValues, ShownLines);
            ShowLooks();
        }

        private void ShowLooks()
        {
            TsParts.Option(this, Block, WellOption, WellLooks, ShownWellLook);
            TsParts.Option(this, Block, PeriodOption, PeriodLooks, ShownPeriodLook);
            TsParts.Option(this, Block, EdgeOption, EdgeLooks, ShownEdgeLook);
            ShowFaces();
        }

        // The kit faces its buttons wear for the layout, the head and the edge (U-CL K6: Buttons.uss paints them, never this sheet):
        // the kinds a tab, a seal on the scroll, a round disc in the head; the ⌄ soft, inked and edged on an arc, cream on the roller
        private void ShowFaces()
        {
            if (Chevron == null) return;
            bool scroll = _layout == "scroll", arc = ShownEdgeLook != EdgeLooks[0];
            string face = Head ? "round" : scroll ? "seal" : "tab";
            foreach (var kind in _kinds) kind.Face = face;
            Chevron.Wear(TsChevron.Inked, arc);
            Chevron.Wear(TsChevron.Edged, arc && _alone && !scroll);
            Chevron.Wear(TsChevron.OnPaper, scroll);
        }

        private void ShowPeriods()
        {
            EnableInClassList(Block + "--periods", _periodKeys.Count > 0 || _periodDots.Count > 0 || _periods.Q(className: Block + "__inner") != null);
            for (int i = 0; i < _periodKeys.Count; i++) _periodKeys[i].EnableInClassList(Block + "__key--on", i == _chosenKey);
            for (int i = 0; i < _periodDots.Count; i++)
            {
                On(_periodDots[i], i == _chosenDot);
                _periodDots[i].EnableInClassList(Block + "__stop--moment", i == _momentDot);
                var dot = _periodDots[i].Q<TsStatusDot>();
                if (dot != null) dot.Moment = i == _momentDot;
            }
        }

        // A stop on (chosen): its words bold in the accent
        private static void On(VisualElement stop, bool on)
        {
            stop.EnableInClassList(Block + "__stop--on", on);
            var dot = stop.Q<TsStatusDot>();
            if (dot != null) dot.On = on;
            var words = stop.Q<TsText>(className: Block + "__stop-words");
            if (words != null) words.Weight = on ? "bold" : "role";
        }

        // The kinds: the chosen one strong; in the Head, their words a caption, bold only when checked
        private void ShowKinds()
        {
            ShowFaces();
            for (int i = 0; i < _kinds.Count; i++)
            {
                _kinds[i].Strong = i == _chosenKind;
                _kinds[i].LabelRole = Head ? "caption" : "tab";
                _kinds[i].LabelWeight = Head ? "regular" : "bold";
            }
        }

        private void Show()
        {
            for (int i = 0; i < _cells.Count; i++)
            {
                _cells[i].EnableInClassList(Block + "__cell--open", i == _open);
                _buttons[i].Selected = i == _open;
            }
            if (!_alone)
            {
                Tab.RemoveFromHierarchy();
                if (_open >= 0) _cells[_open].Add(Tab);
            }
            EnableInClassList(Block + "--alone", _alone);
            ShowFaces();
            EnableInClassList(Block + "--open", _alone ? _shown : _open >= 0);
        }

        private static VisualElement Part(string name)
        {
            var part = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            part.AddToClassList(Block + "__" + name);
            return part;
        }
    }
}
