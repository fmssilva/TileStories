using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;

namespace TileStories.Services
{
    // The Top bar (AT-65/136/204/214): one 48 pt row -- the lead (close or a client's part), the title over the path or a subtitle, up to 3 trail
    // parts, the other place's disc, back or down; forms Row, Compact, Large, In a panel, Pinned. It owns its surface (Surface: the Panel bar it
    // stands on, or BandIn behind a bar laid beside other parts), the foot line (look B), the discs' glow (look A) and the title's weight.
    public sealed class TsTopBar : VisualElement
    {
        public const string RootClass = "ts-topbar";
        private const string DisplayClass = "ts-el--display";
        public const string TitleOption = "title";
        public static readonly string[] TitleWeights = { "bold", "medium" };

        public const string Row = "row", Compact = "compact", Large = "large", InPanel = "in-panel", Pinned = "pinned";
        public static readonly string[] Forms = { Row, Compact, Large, InPanel, Pinned };
        public const string LowClass = RootClass + "--low", PinnedInClass = RootClass + "--pinned-in";
        public const string LineClass = RootClass + "__line", HandLineClass = RootClass + "__line-hand", GlowClass = RootClass + "__glow", BandInClass = RootClass + "__band-in";
        private static readonly CustomStyleProperty<Color> LineInk = new("--topbar-line");
        private static readonly CustomStyleProperty<float> TitleMedium = new("--topbar-title-medium");
        private static readonly string[] Lined = { TsPanelBar.Gradient, TsPanelBar.Page, TsPanelBar.Opaque };

        public TsIconButton Close { get; }
        public TsIconButton Where { get; }
        public TsIconButton Back { get; }
        public TsIconButton Down { get; }
        public TsIconButton Minimise { get; }
        public TsChevron BackChevron { get; }
        public TsChevron DownChevron { get; }
        public VisualElement Head { get; }
        public TsText Title { get; }
        public PathLineView Path { get; }
        public VisualElement Bar { get; }
        public VisualElement LeadPart { get; private set; }
        public IReadOnlyList<VisualElement> TrailParts => _trail;

        private readonly TsText _subtitle = new("", "caption") { name = "ts-topbar-subtitle", pickingMode = PickingMode.Ignore };
        private readonly TsText _large = new("", "display") { name = "ts-topbar-large", pickingMode = PickingMode.Ignore };
        private readonly TsText _heading = new("", "heading") { name = "ts-topbar-heading", pickingMode = PickingMode.Ignore };
        private readonly List<VisualElement> _trail = new();
        private readonly VisualElement _line = new() { name = "ts-topbar-line", pickingMode = PickingMode.Ignore };
        private readonly FadePainter _linePainter = new(new FadeOptions(null, true));
        private Color _lineInk;
        private bool _themeMedium;
        private readonly List<(VisualElement part, int at)> _lowered = new();
        private string _form = Row;
        private Action _onClose, _onMinimise;
        private VisualElement _held;

        public string TitleText => _form == InPanel ? _heading.Words : Title.resolvedStyle.display == DisplayStyle.None ? "" : Title.text;
        public string PathText => Path.Text;

        public TsTopBar(Action onClose, Action onBack, Action onList, Action onWhere = null, Action onDown = null)
        {
            name = "ts-topbar";
            AddToClassList(RootClass);
            ShowTitleWeight();
            RegisterCallback<AttachToPanelEvent>(_ => ShowTitleWeight());
            Add(TsParts.Frame());
            Bar = new VisualElement { name = "ts-topbar-row" };
            Bar.AddToClassList(RootClass + "__row");
            Add(Bar);
            _onClose = onClose;
            Close = Slot("close", "s", () => _onClose?.Invoke());
            Close.name = "ts-topbar-close";
            Func<bool> wasHeld = () => false;
            BackChevron = Chevron("ts-topbar-back", TsChevron.Left, () => { if (!wasHeld()) onBack?.Invoke(); });
            Back = BackChevron.Button;
            wasHeld = LongPress.On(Back, () => onList?.Invoke());
            Where = new TsIconButton("onWall", "glass", "s", () => onWhere?.Invoke()) { name = "ts-topbar-where" };
            Where.AddToClassList(RootClass + "__where");
            Where.Context = TsIconButton.InHead;
            DownChevron = Chevron("ts-topbar-down", TsChevron.Down, onDown);
            Down = DownChevron.Button;
            Minimise = Slot("down", "s", () => _onMinimise?.Invoke());
            Minimise.name = "ts-topbar-minimise";

            Head = new VisualElement { name = "ts-topbar-head" };
            Head.AddToClassList(RootClass + "__head");
            Title = new TsText("", "heading") { UnityBox = true, name = "ts-topbar-title", pickingMode = PickingMode.Ignore, Ellipsis = true };
            Title.AddToClassList(RootClass + "__title");
            Title.AddToClassList(DisplayClass);
            Path = new PathLineView();
            Path.AddToClassList(RootClass + "__path");
            Path.Tapped += () => onList?.Invoke();
            _subtitle.AddToClassList(RootClass + "__subtitle");
            Head.Add(Title);
            Head.Add(Path);
            Head.RegisterCallback<GeometryChangedEvent>(e => { if (Math.Abs(e.oldRect.width - e.newRect.width) > 0.5f) Path.Refresh(); });
            Bar.Add(Close);
            Bar.Add(Head);
            Bar.Add(Where);
            Bar.Add(BackChevron);
            Bar.Add(DownChevron);
            Bar.Add(Minimise);
            _heading.AddToClassList(RootClass + "__heading");
            _large.AddToClassList(RootClass + "__large");
            Add(_large);
            _line.AddToClassList(LineClass);
            _line.AddManipulator(_linePainter);
            var hand = new TsRoughFrame { name = "ts-topbar-line-hand" };
            hand.AddToClassList(HandLineClass);
            _line.Add(hand);
            _line.style.display = DisplayStyle.None;
            _line.RegisterCallback<GeometryChangedEvent>(_ => PaintLine());
            RegisterCallback<CustomStyleResolvedEvent>(e => ReadTheme(e.customStyle));
            RegisterCallback<GeometryChangedEvent>(_ => PlaceFootLine());
            _hasClose = onClose != null;
            Close.style.display = _hasClose ? DisplayStyle.Flex : DisplayStyle.None;
            Where.style.display = onWhere == null ? DisplayStyle.None : DisplayStyle.Flex;
            Down.style.display = DownChevron.style.display = Minimise.style.display = DisplayStyle.None;
            ShowForm();
        }

        public TsPanelBar Band { get; private set; }
        public TsText LargeTitle => _large;

        public string Surface
        {
            get => Band?.Surface ?? "";
            set
            {
                if (Band == null)
                {
                    var host = parent;
                    int at = host?.IndexOf(this) ?? -1;
                    Band = new TsPanelBar(this, value, TsPanelBar.Top) { name = name + "-band" };
                    if (host != null) host.Insert(at, Band);
                    WatchBand();
                }
                else Band.Surface = value;
                ShowLine();
            }
        }

        public TsPanelBar BandIn(VisualElement host, string surface)
        {
            Band = new TsPanelBar(null, surface, TsPanelBar.Top) { name = name + "-band", pickingMode = PickingMode.Ignore };
            Band.AddToClassList(BandInClass);
            host.Insert(0, Band);
            WatchBand();
            ShowLine();
            return Band;
        }

        public bool OverContent { get => ClassListContains(TsSurface.OverContentClass); set => EnableInClassList(TsSurface.OverContentClass, value); }

        public bool LineShown => _line.resolvedStyle.display == DisplayStyle.Flex;

        private void WatchBand()
        {
            Band.RegisterCallback<GeometryChangedEvent>(_ => ShowLine());
            Band.Add(_line);
        }

        private void ReadTheme(ICustomStyle style)
        {
            if (!style.TryGetValue(LineInk, out _lineInk)) _lineInk = default;
            bool medium = style.TryGetValue(TitleMedium, out float m) && m >= 0.5f;
            if (medium != _themeMedium)
            {
                _themeMedium = medium;
                ShowCapsule();
            }
            ShowLine();
        }

        private void ShowLine()
        {
            bool on = Band != null && Array.IndexOf(Lined, Band.Shown) >= 0 && _lineInk.a > 0.01f && _form != InPanel && _form != Pinned;
            var shown = on ? DisplayStyle.Flex : DisplayStyle.None;
            if (_line.style.display != shown) _line.style.display = shown;
            PlaceFootLine();
            PaintLine();
        }

        private void PlaceFootLine()
        {
            if (Band == null || _line.parent != Band) return;
            float foot = !float.IsNaN(Band.Foot) ? Band.Foot : layout.yMax;
            float h = _line.resolvedStyle.height;
            if (float.IsNaN(foot) || float.IsNaN(h)) return;
            float top = foot - h * 0.5f;
            if (Mathf.Abs(_line.resolvedStyle.top - top) > 0.01f) _line.style.top = top;
        }

        private void PaintLine()
        {
            float w = _line.layout.width;
            bool straight = LineShown && !ThemeController.IsPlayful(this) && !float.IsNaN(w) && w >= 1f;
            _linePainter.Options = new FadeOptions(straight ? TopBarRule.Line(_lineInk, w) : null, true);
        }

        private void Glow()
        {
            bool on = _form != InPanel;
            foreach (var b in Buttons())
            {
                var disc = b.Q(className: TsIconButton.Block + "__disc");
                if (disc == null) continue;
                var glow = disc.Q<TsVolume>(className: GlowClass);
                if (on && glow == null)
                {
                    glow = new TsVolume { name = "ts-topbar-glow" };
                    glow.RemoveFromClassList(TsVolume.Block);
                    glow.AddToClassList(GlowClass);
                    disc.Insert(0, glow);
                }
                else if (!on) glow?.RemoveFromHierarchy();
            }
        }

        public bool WhereLit { get => Where.Cta; set => Where.Cta = value; }

        public const string OverMediaClass = RootClass + "--over-media", CapsuleClass = RootClass + "--capsule", HeadPathOnlyClass = RootClass + "__head--path-only";
        public const string TitleOutClass = RootClass + "__title--out";
        private bool _overMedia, _titleShown = true, _pathCapsule, _hasClose;

        public bool OverMedia
        {
            get => _overMedia;
            set
            {
                _overMedia = value;
                EnableInClassList(OverMediaClass, value);
                ShowCapsule();
            }
        }

        public string Form
        {
            get => _form;
            set
            {
                _form = Array.IndexOf(Forms, value) >= 0 ? value : Row;
                ShowForm();
            }
        }

        public void SetTitle(string words)
        {
            Title.text = words ?? "";
            _large.Words = _heading.Words = Title.text;
        }

        public string Subtitle
        {
            get => _subtitle.Words;
            set
            {
                _subtitle.Words = value ?? "";
                PlaceLine();
            }
        }

        private void PlaceLine()
        {
            bool on = _subtitle.Words != "" || _form == InPanel, under = on && _form == Large;
            if (!on || under) { if (Path.parent != Head) Head.Add(Path); }
            else if (Path.parent == Head) Path.RemoveFromHierarchy();
            var home = under ? this : on ? Head : null;
            if (_subtitle.parent == home) return;
            _subtitle.RemoveFromHierarchy();
            if (home == Head) Head.Add(_subtitle);
            else if (home == this) Insert(IndexOf(_large) + 1, _subtitle);
        }

        public void SetClose(Action clicked)
        {
            _onClose = clicked;
            _hasClose = clicked != null;
            Close.style.display = _hasClose && (LeadPart == null || _form == InPanel) ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void SetMinimise(Action clicked)
        {
            _onMinimise = clicked;
            Minimise.style.display = clicked == null ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public VisualElement LowRow { get; private set; }

        public void Low(VisualElement row)
        {
            foreach (var (part, at) in _lowered) Bar.Insert(Math.Min(at, Bar.childCount), part);
            _lowered.Clear();
            LowRow = row;
            EnableInClassList(LowClass, row != null);
            if (row == null) return;
            int head = Bar.IndexOf(Head), lead = 0;
            var parts = new List<VisualElement>(Bar.Children());
            for (int i = 0; i < parts.Count; i++)
                if (i != head && !_trail.Contains(parts[i])) _lowered.Add((parts[i], i));
            foreach (var (part, at) in _lowered)
                if (at < head) row.Insert(lead++, part); else row.Add(part);
        }

        public bool PinnedIn { get => ClassListContains(PinnedInClass); set => EnableInClassList(PinnedInClass, value); }

        public void Hold(VisualElement row)
        {
            if (_held != null && _held != row)
            {
                _held.RemoveFromClassList(RootClass + "__held");
                if (_held.parent == this) _held.RemoveFromHierarchy();
            }
            _held = row;
            Bar.style.display = row == null ? DisplayStyle.Flex : DisplayStyle.None;
            if (row == null) return;
            row.AddToClassList(RootClass + "__held");
            Insert(IndexOf(Bar) + 1, row);
        }

        public bool TitleIn { get => !Title.ClassListContains(TitleOutClass); set { Title.EnableInClassList(TitleOutClass, !value); ShowCapsule(); } }

        public void Lead(VisualElement part)
        {
            LeadPart?.RemoveFromHierarchy();
            LeadPart = part;
            Close.style.display = _hasClose && (part == null || _form == InPanel) ? DisplayStyle.Flex : DisplayStyle.None;
            if (part == null) return;
            part.AddToClassList(RootClass + "__lead");
            Bar.Insert(Bar.IndexOf(Head), part);
            ShowForm();
        }

        public bool AddTrail(VisualElement part)
        {
            if (part == null || _trail.Count >= 3) return false;
            part.AddToClassList(RootClass + "__trail");
            Bar.Insert(Bar.IndexOf(Where), part);
            _trail.Add(part);
            ShowForm();
            return true;
        }

        public static TsIconButton Slot(string icon, string size = "s", Action clicked = null)
        {
            var button = new TsIconButton(icon, "glass", size, () => clicked?.Invoke());
            button.AddToClassList(RootClass + "__button");
            button.Context = TsIconButton.InHead;
            return button;
        }

        private void ShowForm()
        {
            TsParts.Modifier(this, RootClass, Forms, _form);
            Title.EnableInClassList(DisplayClass, _form != Compact);
            bool panel = _form == InPanel;
            if (panel && _heading.parent != Head) Head.Insert(0, _heading);
            if (!panel) _heading.RemoveFromHierarchy();
            PlaceLine();
            if (panel) { Bar.Add(Close); SetEnd(false, false); } else if (Bar.IndexOf(Close) != 0) Bar.Insert(0, Close);
            Close.style.display = _hasClose && (LeadPart == null || panel) ? DisplayStyle.Flex : DisplayStyle.None;
            foreach (var b in Buttons()) b.Context = panel ? "chrome" : TsIconButton.InHead;
            Glow();
            ShowCapsule();
            ShowLine();
        }

        private void ShowCapsule()
        {
            bool form = _form == Row || _form == Pinned;
            bool words = _titleShown && TitleIn && (form || !_overMedia), row = _overMedia && words && form;
            EnableInClassList(CapsuleClass, row);
            Title.Role = _form == Compact ? "label" : row ? "open" : "heading";
            Title.Align = _form == Compact ? "center" : "";
            Title.Weight = _form != Compact && (ClassListContains(RootClass + "--" + TitleOption + "-medium") || _themeMedium) ? "regular" : row ? "bold" : "role";
            Title.style.display = _titleShown && (form || (_form == Compact && !_overMedia)) ? DisplayStyle.Flex : DisplayStyle.None;
            _large.style.display = _form == Large && !_overMedia ? DisplayStyle.Flex : DisplayStyle.None;
            foreach (var b in Buttons()) b.OverMedia = _overMedia && !row;
            Head.EnableInClassList(HeadPathOnlyClass, _overMedia && !words && !_pathCapsule);
            bool capsule = _pathCapsule || (_overMedia && !words);
            if (Path.Capsule == capsule) return;
            Path.Capsule = capsule;
            Path.Refresh();
        }

        private IEnumerable<TsIconButton> Buttons()
        {
            yield return Close;
            yield return Back;
            yield return Down;
            yield return Where;
            yield return Minimise;
            if (LeadPart is TsIconButton lead) yield return lead;
            foreach (var t in _trail) if (t is TsIconButton b) yield return b;
        }

        public void SetLook(bool title, bool capsule)
        {
            _titleShown = title;
            _pathCapsule = capsule;
            ShowCapsule();
        }

        public void SetEnd(bool back, bool down)
        {
            Back.style.display = BackChevron.style.display = back ? DisplayStyle.Flex : DisplayStyle.None;
            Down.style.display = DownChevron.style.display = down && !back ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void SetDiscs(string size)
        {
            foreach (var b in Buttons()) b.Size = size;
        }

        public void SetNames(string close, string back)
        {
            Close.tooltip = close ?? "";
            Back.tooltip = back ?? "";
        }

        private static TsChevron Chevron(string id, string direction, Action clicked)
        {
            var chevron = new TsChevron(direction, TsChevron.Primary, () => clicked?.Invoke()) { name = id + "-chevron" };
            chevron.AddToClassList(RootClass + "__button");
            chevron.Button.name = id;
            chevron.Button.Context = TsIconButton.InHead;
            return chevron;
        }

        private void ShowTitleWeight() => TsParts.Option(this, RootClass, TitleOption, TitleWeights, KitOptions.TitleWeight.Of(this));
    }
}
