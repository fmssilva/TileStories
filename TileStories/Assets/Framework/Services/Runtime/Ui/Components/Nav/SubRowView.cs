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
    [UxmlElement]
    public partial class SubRowView : VisualElement
    {
        public const string Block = "ts-subrow";
        public const string LinesOption = "lines";
        public static readonly string[] LinesValues = { "both", "long" };

        public const string LayoutOption = "layout";
        public static readonly string[] LayoutValues = { "row", "scroll" };

        public static string AppLines { get; private set; } = "both";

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
        public const float MistW = 32f;
        // The mist's most opaque, at the row's very edge (OT-105: soft, never a solid band)
        public const float MistPeak = 0.5f;
        // A cut kind's opacity as its last sliver leaves (OT-113)
        public const float CutFloor = 0.15f;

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
            Chevron = new TsIconButton("up", "glass", "s", Close) { name = "subrow-close" };
            Chevron.AddToClassList(Block + "__close");
            _row.Add(Chevron);
            Add(_row);
            RegisterCallback<AttachToPanelEvent>(_ => ShowLines());
            ShowLines();
            Layout = "row";
            Show();
        }

        public VisualElement Tab { get; }
        public VisualElement Rule { get; }
        public VisualElement SecondRow => _row;
        public ScrollPaper Paper { get; }
        public ScrollView Slide { get; }
        public TsIconButton Chevron { get; }
        public IReadOnlyList<TsIconButton> Kinds => _kinds;
        public IReadOnlyList<TsButton> Buttons => _buttons;
        public IReadOnlyList<VisualElement> Cells => _cells;

        public int Open
        {
            get => _open;
            set { _open = value >= 0 && value < _buttons.Count ? value : -1; Show(); }
        }

        [UxmlAttribute] public string Layout { get => _layout; set { _layout = Array.IndexOf(LayoutValues, value) >= 0 ? value : "row"; TsParts.Option(this, Block, LayoutOption, LayoutValues, _layout); } }

        // Only the second row: the client's own buttons open it (Shown)
        [UxmlAttribute] public bool Alone { get => _alone; set { _alone = value; Show(); } }
        public bool Shown { get => _alone ? _shown : _open >= 0; set { _shown = value; Show(); } }

        [UxmlAttribute] public string Lines { get => _lines; set { _lines = Array.IndexOf(LinesValues, value) >= 0 ? value : ""; ShowLines(); } }

        public string ShownLines => _lines != "" ? _lines : AppLines;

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
            var kind = new TsIconButton(icon, "glass", "s", clicked) { Label = words };
            kind.AddToClassList(Block + "__kind");
            _subs.Add(kind);
            _kinds.Add(kind);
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

        public static void ResetStaticState() => AppLines = LinesValues[0];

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

        private void ShowLines() => TsParts.Option(this, Block, LinesOption, LinesValues, ShownLines);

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
