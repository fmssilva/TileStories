using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;

namespace TileStories.Services
{
    // The Sub-row: the second row a client's open button shows (OT-44/49), its kinds (AddKind) at the compact size (OT-57/64).
    // The App tab's Sub-row (1.2.4; DC-82/94, OT-71/77, AT-219/225): the raised row on its top line that runs round the corners and fades
    // (SubRowArc), lifted by its relief (--ts-subrow-volume/-drop) over the sunk well of its sub-sub-row; the light ⌄ on the line closes it.
    [UxmlElement]
    public partial class SubRowView : VisualElement
    {
        public const string Block = "ts-subrow";
        public const string LayoutOption = "layout";
        public static readonly string[] LayoutValues = { "row", "scroll" };

        public const string WellOption = "well";
        public static readonly string[] WellLooks = { "raised", "sunk", "glow" };
        public const string PeriodOption = "period";
        public static readonly string[] PeriodLooks = { "raised", "glow_underline", "outline" };

        private string _wellLook = "", _periodLook = "";
        private readonly VisualElement _periods = Part("periods");
        private readonly VisualElement _keys = Part("keys");
        private readonly VisualElement _dots = Part("dots");
        private readonly List<Button> _periodKeys = new();
        private readonly List<Button> _periodDots = new();
        private int _chosenKey = -1, _chosenDot = -1, _momentDot = -1, _chosenKind = -1;

        private readonly VisualElement _row = Part("row");
        private readonly VisualElement _subs = Part("subs");
        private readonly List<TsIconButton> _kinds = new();
        private string _layout = "row";
        private bool _shown;
        private readonly FadePainter _mistFade = new(new FadeOptions(new List<FadeStop>(), true));
        public static float MistW => KitTheme.Number("--ts-subrow-mist");
        public static float MistPeak => KitTheme.Number("--ts-subrow-mist-peak");
        public static float CutFloor => KitTheme.Number("--ts-subrow-cut-floor");

        public VisualElement Mist { get; }
        public bool Over => ClassListContains(Block + "--over");
        public bool AtEnd => ClassListContains(Block + "--end");

        public event Action Closed;

        public SubRowView()
        {
            AddToClassList(Block);
            AddToClassList(Block + "--panel");
            Tab = Part("tab");
            Tab.Add(TsParts.Frame());
            Paper = new ScrollPaper();
            _row.Add(Paper);
            Arc = new SubRowArc();
            _row.Add(Arc);
            TsParts.Volume(_row);
            // - V12d (AT-251, AT-257; G-A D5): Playful draws the panel and its When well in its hand line (Nav.uss)
            _row.Insert(0, TsParts.Frame());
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
            RegisterCallback<AttachToPanelEvent>(_ => ShowLooks());
            ShowLooks();
            Layout = "row";
            Show();
        }

        // the short line a client puts under its open button (On tap's Media, OT-45/127), the long line's ink and width
        public VisualElement Tab { get; }
        public SubRowArc Arc { get; }
        public VisualElement SecondRow => _row;
        public ScrollPaper Paper { get; }
        public ScrollView Slide { get; }
        public TsChevron Chevron { get; }
        public IReadOnlyList<TsIconButton> Kinds => _kinds;

        [UxmlAttribute] public string Layout { get => _layout; set { _layout = Array.IndexOf(LayoutValues, value) >= 0 ? value : "row"; TsParts.Option(this, Block, LayoutOption, LayoutValues, _layout); ShowFaces(); } }

        // - V12d (AT-255): the sub-row on its own (not a panel's head) wears --panel, the mock's raised panel metrics (Nav.uss)
        [UxmlAttribute] public bool Head { get => ClassListContains(Block + "--head"); set { EnableInClassList(Block + "--head", value); EnableInClassList(Block + "--panel", !value); ShowKinds(); } }

        public bool Shown { get => _shown; set { _shown = value; Show(); } }

        [UxmlAttribute] public string WellLook { get => _wellLook; set { _wellLook = Array.IndexOf(WellLooks, value) >= 0 ? value : ""; ShowLooks(); } }
        [UxmlAttribute] public string PeriodLook { get => _periodLook; set { _periodLook = Array.IndexOf(PeriodLooks, value) >= 0 ? value : ""; ShowLooks(); } }
        public string ShownWellLook => _wellLook != "" ? _wellLook : KitOptions.SubRowWell.Of(this);
        public string ShownPeriodLook => _periodLook != "" ? _periodLook : KitOptions.SubRowPeriod.Of(this);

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
            // - V12d (AT-252(2), G-A D15): the era key a solid raised key in the well, its relief a TsVolume (Nav.uss)
            TsParts.Volume(key);
            // - V12d (AT-252(2), G-A D15): the era key's words the key role, the mock's small capitals
            var label = new TsText(words, "key") { UnityBox = true, pickingMode = PickingMode.Ignore, Weight = "bold" };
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
            // - V12d (G-A D17): the inner line's title the key role, clear of the chevron under the moment
            var head = new TsText(title, "key") { name = "inner-title", pickingMode = PickingMode.Ignore, Caps = true, Weight = "bold" };
            head.AddToClassList(Block + "__inner-title");
            inner.Add(head);
            var body = Part("inner-body");
            inner.Add(body);
            var up = new TsChevron(TsChevron.Up, TsChevron.Secondary, () => { inner.style.display = DisplayStyle.None; EnableInClassList(Block + "--inner", false); closed?.Invoke(); }) { name = "inner-close" };
            up.AddToClassList(Block + "__inner-close");
            up.Wear(TsChevron.OnTab, true);
            inner.Add(up);
            // - AT-251 (G-A D17): the up chevron sits exactly under the chosen moment's dot, centred on the inner line's top edge
            inner.RegisterCallback<GeometryChangedEvent>(_ => PlaceUp(inner, up));
            _periods.Add(inner);
            EnableInClassList(Block + "--periods", true);
            EnableInClassList(Block + "--inner", true);
            return body;
        }

        private void PlaceUp(VisualElement inner, VisualElement up)
        {
            int at = _momentDot >= 0 ? _momentDot : _chosenDot;
            if (at < 0 || at >= _periodDots.Count || up.layout.width <= 0f) return;
            var dot = _periodDots[at].Q(className: Block + "__dot-cell");
            if (dot == null || dot.worldBound.width <= 0f) return;
            float x = inner.WorldToLocal(dot.worldBound.center).x - up.layout.width * 0.5f;
            if (Mathf.Abs(up.resolvedStyle.left - x) < 0.5f) return;
            up.style.left = x;
            up.style.right = StyleKeyword.Auto;
        }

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

        public static readonly string[] KeyLayouts = { "header", "tabs" };

        public void UseKeyLayout(string layout)
        {
            foreach (string l in KeyLayouts) EnableInClassList(Block + "--keys-" + l, l == layout);
        }

        public void SpanKey(int index, int points)
        {
            if (index >= 0 && index < _periodKeys.Count) _periodKeys[index].style.flexGrow = points < 1 ? 1 : points;
        }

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
            Shown = false;
            Closed?.Invoke();
        }

        private void Measure()
        {
            float view = Slide.contentViewport.layout.width, all = _subs.layout.width;
            if (float.IsNaN(view) || float.IsNaN(all)) return;
            bool over = _layout == "row" && all > view + 0.5f;
            bool end = over && Slide.scrollOffset.x + view >= all - 1f;
            EnableInClassList(Block + "--over", over);
            EnableInClassList(Block + "--end", end);
            float edge = Slide.scrollOffset.x + view;
            foreach (var k in _kinds)
            {
                var r = k.layout;
                float seen = over && !end && r.width > 0 ? Mathf.Clamp01((edge - r.x) / r.width) : 1f;
                k.style.opacity = seen >= 1f ? 1f : Mathf.Lerp(CutFloor, 1f, seen * seen);
            }
            if (!over) return;
            Color ground = default;
            for (var e = (VisualElement)_row; e != null && ground.a < 0.5f; e = e.parent) ground = e.resolvedStyle.backgroundColor;
            if (ground.a < 0.5f && ThemeController.TryResolverFor(this, out var theme)) theme.TryColour("--ts-surface", out ground);
            var clear = ground;
            clear.a = 0f;
            var soft = ground;
            soft.a = Mathf.Min(ground.a, MistPeak);
            _mistFade.Options = new FadeOptions(new List<FadeStop> { new(0f, clear), new(MistW, soft) }, true);
        }

        private void ShowLooks()
        {
            TsParts.Option(this, Block, WellOption, WellLooks, ShownWellLook);
            TsParts.Option(this, Block, PeriodOption, PeriodLooks, ShownPeriodLook);
            ShowFaces();
        }

        private void ShowFaces()
        {
            if (Chevron == null) return;
            bool scroll = _layout == "scroll";
            string face = scroll ? "seal" : "round";
            foreach (var kind in _kinds) kind.Face = face;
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

        private static void On(VisualElement stop, bool on)
        {
            stop.EnableInClassList(Block + "__stop--on", on);
            var dot = stop.Q<TsStatusDot>();
            if (dot != null) dot.On = on;
            var words = stop.Q<TsText>(className: Block + "__stop-words");
            if (words != null) words.Weight = on ? "bold" : "role";
        }

        private void ShowKinds()
        {
            ShowFaces();
            for (int i = 0; i < _kinds.Count; i++)
            {
                _kinds[i].Strong = i == _chosenKind;
                // - V12d (AT-255, G-A D14): every sub-row's kind words the bars' kind size (tab), the mock's 12 pt
                _kinds[i].LabelRole = "tab";
                _kinds[i].LabelWeight = Head ? "regular" : "bold";
            }
        }

        private void Show()
        {
            ShowFaces();
            EnableInClassList(Block + "--open", _shown);
        }

        private static VisualElement Part(string name)
        {
            var part = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            part.AddToClassList(Block + "__" + name);
            return part;
        }
    }
}
