// The Top bar (AT-65/136/204/214): one 48 pt row, level 1's top band.
// Lead, title over the path or a subtitle, up to 3 glass trail discs (AT-273), a band as tall as the row plus --ts-topbar-fade-tail (KIT-FIX), a search row;
// Filters(row): a row under the light line on one band, solid (--ts-surf-glass-solid's opacity) to its foot + --ts-topbar-under, then the filters tail, painted like the Band (U-KIT-TOPBAR).
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;

namespace TileStories.Services
{
    public sealed class TsTopBar : VisualElement
    {
        public const string RootClass = "ts-topbar";
        private const string DisplayClass = "ts-el--display";

        public const string Row = "row", Large = "large", InPanel = "in-panel", Pinned = "pinned";
        public static readonly string[] Forms = { Row, Large, InPanel, Pinned };
        public const string PinnedInClass = RootClass + "--pinned-in";
        public const string BandInClass = RootClass + "__band-in", TopBandClass = RootClass + "__top", SearchClass = RootClass + "__search";
        private static readonly CustomStyleProperty<float> TitleMedium = new("--topbar-title-medium");

        public TsIconButton Close { get; }
        public TsIconButton Where { get; }
        public TsIconButton Back { get; }
        public TsIconButton Down { get; }
        public TsChevron BackChevron { get; }
        public TsChevron DownChevron { get; }
        public VisualElement Head { get; }
        public TsText Title { get; }
        public PathLineView Path { get; }
        public VisualElement Bar { get; }
        public VisualElement LeadPart { get; private set; }
        public IReadOnlyList<VisualElement> TrailParts => _trail;

        private readonly TsText _subtitle = new("", "caption") { name = "ts-topbar-subtitle", pickingMode = PickingMode.Ignore };
        private readonly TsText _spare = new("", "caption") { name = "ts-topbar-spare", pickingMode = PickingMode.Ignore };
        private readonly TsText _large = new("", "display") { name = "ts-topbar-large", pickingMode = PickingMode.Ignore };
        private readonly TsText _heading = new("", "heading") { name = "ts-topbar-heading", pickingMode = PickingMode.Ignore };
        private readonly List<VisualElement> _trail = new();
        private readonly VisualElement _top = new() { name = "ts-topbar-top" };
        public const string FadeTail = "--ts-topbar-fade-tail", FiltersTail = "--ts-cmp-topbar-filters-tail", Under = "--ts-topbar-under";
        public const string FiltersClass = RootClass + "__filters", FiltersBandClass = FiltersClass + "-band", FiltersLineClass = FiltersClass + "-line",
            FiltersRowClass = FiltersClass + "-row";
        private float _tail, _filtersTail, _under;
        private VisualElement _filtersBox, _filtersBand;
        private FadePainter _filtersPaint;
        private bool _themeMedium;
        private string _form = Row;
        private Action _onClose;
        private VisualElement _held;

        public string TitleText => _form == InPanel ? _heading.Words : Title.resolvedStyle.display == DisplayStyle.None ? "" : Title.text;
        public string PathText => Path.Text;

        public TsTopBar(Action onClose, Action onBack, Action onList, Action onWhere = null, Action onDown = null)
        {
            name = "ts-topbar";
            AddToClassList(RootClass);
            AddToClassList(TsIconButton.NoIconLabelsClass);
            _top.AddToClassList(TopBandClass);
            TsSurface.Top(_top);
            Add(_top);
            Bar = new VisualElement { name = "ts-topbar-row" };
            Bar.AddToClassList(RootClass + "__row");
            Add(Bar);
            _onClose = onClose;
            Close = Slot(TsIcons.Close, "s", () => _onClose?.Invoke());
            Close.name = "ts-topbar-close";
            Func<bool> wasHeld = () => false;
            BackChevron = Chevron("ts-topbar-back", TsChevron.Left, () => { if (!wasHeld()) onBack?.Invoke(); });
            Back = BackChevron.Button;
            wasHeld = LongPress.On(Back, () => onList?.Invoke());
            Where = new TsIconButton(TsIcons.Map, "glass", "s", () => onWhere?.Invoke()) { name = "ts-topbar-where" };
            Where.AddToClassList(RootClass + "__where");
            Where.Context = TsIconButton.InHead;
            Where.HeadPick = ComponentPicks.TopBarDisc;
            DownChevron = Chevron("ts-topbar-down", TsChevron.Down, onDown);
            Down = DownChevron.Button;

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
            _spare.AddToClassList(RootClass + "__subtitle");
            Head.Add(_spare);
            Path.Drawn += ShowSpare;
            ShowSpare();
            Head.RegisterCallback<GeometryChangedEvent>(e => { if (Math.Abs(e.oldRect.width - e.newRect.width) > 0.5f) Path.Refresh(); });
            Bar.Add(Close);
            Bar.Add(Head);
            Bar.Add(Where);
            Bar.Add(BackChevron);
            Bar.Add(DownChevron);
            _heading.AddToClassList(RootClass + "__heading");
            _large.AddToClassList(RootClass + "__large");
            Add(_large);
            RegisterCallback<CustomStyleResolvedEvent>(e => ReadTheme(e.customStyle));
            Bar.RegisterCallback<GeometryChangedEvent>(_ => FitBand());
            _large.RegisterCallback<GeometryChangedEvent>(_ => FitBand());
            _hasClose = onClose != null;
            Close.style.display = _hasClose ? DisplayStyle.Flex : DisplayStyle.None;
            Where.style.display = onWhere == null ? DisplayStyle.None : DisplayStyle.Flex;
            Down.style.display = DownChevron.style.display = DisplayStyle.None;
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
                    Band.Carries = true;
                    WearFiltersBand();
                }
                else Band.Surface = value;
            }
        }

        public TsPanelBar BandIn(VisualElement host, string surface)
        {
            Band = new TsPanelBar(null, surface, TsPanelBar.Top) { name = name + "-band", pickingMode = PickingMode.Ignore };
            Band.AddToClassList(BandInClass);
            host.Insert(0, Band);
            Band.Carries = true;
            WearFiltersBand();
            return Band;
        }

        public bool OverContent { get => ClassListContains(TsSurface.OverContentClass); set => EnableInClassList(TsSurface.OverContentClass, value); }

        public VisualElement TopBand => _top;

        private void ReadTheme(ICustomStyle style)
        {
            bool medium = style.TryGetValue(TitleMedium, out float m) && m >= 0.5f;
            if (medium != _themeMedium)
            {
                _themeMedium = medium;
                ShowCapsule();
            }
            bool themed = ThemeController.TryResolverFor(this, out var theme);
            _tail = themed && theme.TryPixels(FadeTail, out float t) ? t : 0f;
            _filtersTail = themed && theme.TryPixels(FiltersTail, out float f) ? f : _tail;
            _under = themed && theme.TryPixels(Under, out float u) ? u : 0f;
            FitBand();
        }

        private void FitBand()
        {
            float foot = Bar.layout.yMax;
            if (_large.resolvedStyle.display != DisplayStyle.None && !float.IsNaN(_large.layout.yMax)) foot = Mathf.Max(foot, _large.layout.yMax);
            if (float.IsNaN(foot) || foot <= 0f) return;
            bool filters = FiltersShown;
            float h = foot + (filters ? 0f : _tail);
            if (Mathf.Abs(_top.resolvedStyle.height - h) > 0.5f) _top.style.height = h;
            foreach (var v in _top.hierarchy.Children().OfType<TsVolume>()) v.TopFoot = foot;
            if (!filters) return;
            if (Mathf.Abs(_filtersBox.style.top.value.value - foot) > 0.5f) _filtersBox.style.top = foot;
            float rows = _filtersBox.layout.height;
            if (float.IsNaN(rows) || rows <= 0f) return;
            float solid = TopBarRule.SolidTo(rows, _under), band = solid + _filtersTail;
            if (Mathf.Abs(_filtersBand.style.height.value.value - band) > 0.5f) _filtersBand.style.height = band;
            foreach (var v in _filtersBand.hierarchy.Children().OfType<TsVolume>()) v.TopFoot = solid;
            if (_filtersPaint == null || !ThemeController.TryResolverFor(this, out var theme)) return;
            if (!theme.TryColour("--ts-glass-sheet", out var sheet) || !theme.TryColour(SurfaceRule.GlassSolid, out var opaque)) return;
            _filtersPaint.Options = new FadeOptions(TopBarRule.Page(sheet, opaque.a, solid, _filtersTail));
        }

        public VisualElement FiltersRow { get; private set; }
        public VisualElement FiltersBox => _filtersBox;
        public VisualElement FiltersBand => _filtersBand;
        public TsDivider FiltersLine { get; private set; }
        public bool FiltersBandPainted => _filtersPaint != null;
        public IReadOnlyList<FadeStop> FiltersFade => _filtersPaint?.Options?.Stops;
        public bool FiltersShown => FiltersRow != null && _filtersBox != null;

        public float FiltersFoot => FiltersShown ? _filtersBox.worldBound.yMax : float.NaN;

        public void Filters(VisualElement row)
        {
            if (FiltersRow == row) return;
            if (FiltersRow != null)
            {
                FiltersRow.RemoveFromClassList(FiltersRowClass);
                if (FiltersRow.parent == _filtersBox) FiltersRow.RemoveFromHierarchy();
            }
            FiltersRow = row;
            if (row == null)
            {
                if (_filtersBox != null) _filtersBox.style.display = DisplayStyle.None;
                FitBand();
                return;
            }
            if (_filtersBox == null)
            {
                _filtersBox = new VisualElement { name = "ts-topbar-filters" };
                _filtersBox.AddToClassList(FiltersClass);
                _filtersBand = new VisualElement { name = "ts-topbar-filters-band" };
                _filtersBand.AddToClassList(FiltersBandClass);
                _filtersBox.Add(_filtersBand);
                FiltersLine = new TsDivider(TsDivider.Light) { name = "ts-topbar-filters-line", Fine = true };
                FiltersLine.AddToClassList(FiltersLineClass);
                _filtersBox.Add(FiltersLine);
                Add(_filtersBox);
                _filtersBox.RegisterCallback<GeometryChangedEvent>(_ => FitBand());
                RegisterCallback<GeometryChangedEvent>(_ => SpanFilters());
            }
            row.AddToClassList(FiltersRowClass);
            _filtersBox.Add(row);
            _filtersBox.style.display = DisplayStyle.Flex;
            SpanFilters();
            WearFiltersBand();
        }

        private void WearFiltersBand()
        {
            if (_filtersBand == null) return;
            bool painted = Band != null;
            if (painted && _filtersPaint == null) _filtersBand.AddManipulator(_filtersPaint = new FadePainter(new FadeOptions(null)));
            if (!painted && _filtersPaint != null)
            {
                _filtersBand.RemoveManipulator(_filtersPaint);
                _filtersPaint = null;
            }
            if (!painted) TsSurface.Top(_filtersBand);
            else _filtersBand.RemoveFromClassList(TsSurface.TopClass);
            foreach (var v in _filtersBand.hierarchy.Children().OfType<TsVolume>()) v.style.display = painted ? DisplayStyle.None : DisplayStyle.Flex;
            _filtersBand.MarkDirtyRepaint();
            FitBand();
        }

        private void SpanFilters()
        {
            if (!FiltersShown || parent == null) return;
            float x = layout.x, w = parent.layout.width;
            if (float.IsNaN(x) || float.IsNaN(w)) return;
            if (Mathf.Abs(_filtersBox.style.left.value.value + x) > 0.5f) _filtersBox.style.left = -x;
            if (Mathf.Abs(_filtersBox.style.width.value.value - w) > 0.5f) _filtersBox.style.width = w;
        }

        public bool WhereLit { get => Where.Cta; set => Where.Cta = value; }

        public const string OverMediaClass = RootClass + "--over-media", HeadPathOnlyClass = RootClass + "__head--path-only";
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
                ShowSpare();
            }
        }

        public string Spare
        {
            get => _spare.Words;
            set
            {
                _spare.Words = value ?? "";
                ShowSpare();
            }
        }

        private void ShowSpare() =>
            _spare.style.display = _spare.Words != "" && Path.parent == Head && !Path.Shown ? DisplayStyle.Flex : DisplayStyle.None;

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

        public event Action<bool> PinnedInChanged;

        public bool PinnedIn
        {
            get => ClassListContains(PinnedInClass);
            set
            {
                if (value == PinnedIn) return;
                EnableInClassList(PinnedInClass, value);
                PinnedInChanged?.Invoke(value);
            }
        }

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

        public VisualElement SearchRow { get; private set; }
        public TsField SearchField { get; private set; }
        public TsIconButton FilterTool { get; private set; }

        public VisualElement Search(TsField field, Action filter, string filterName = "", IReadOnlyList<VisualElement> discs = null)
        {
            SearchRow?.RemoveFromHierarchy();
            SearchField = field;
            SearchRow = new VisualElement { name = "ts-topbar-search" };
            SearchRow.AddToClassList(SearchClass);
            field.AddToClassList(SearchClass + "-field");
            SearchRow.Add(field);
            FilterTool = filter != null ? field.AddTool(TsIcons.Filter, filterName, filter, bare: true) : null;
            int shown = 0;
            foreach (var disc in discs ?? Array.Empty<VisualElement>())
            {
                if (disc == null || shown++ >= 2) continue;
                disc.AddToClassList(SearchClass + "-disc");
                if (disc is TsIconButton b) { b.Context = TsIconButton.InHead; b.HeadPick = ComponentPicks.SearchDisc; }
                SearchRow.Add(disc);
            }
            Insert(IndexOf(Bar) + 1, SearchRow);
            return SearchRow;
        }

        public bool TitleIn { get => !Title.ClassListContains(TitleOutClass); set { Title.EnableInClassList(TitleOutClass, !value); ShowCapsule(); } }

        public void Lead(VisualElement part)
        {
            LeadPart?.RemoveFromHierarchy();
            LeadPart = part;
            Close.style.display = _hasClose && (part == null || _form == InPanel) ? DisplayStyle.Flex : DisplayStyle.None;
            if (part == null) return;
            part.AddToClassList(RootClass + "__lead");
            if (part is TsIconButton b) b.HeadPick ??= ComponentPicks.TopBarDisc;
            Bar.Insert(Bar.IndexOf(Head), part);
            ShowForm();
        }

        public bool AddTrail(VisualElement part)
        {
            if (part == null || _trail.Count >= 3) return false;
            part.AddToClassList(RootClass + "__trail");
            if (part is TsIconButton b) b.HeadPick ??= ComponentPicks.TopBarDisc;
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
            button.HeadPick = ComponentPicks.TopBarDisc;
            return button;
        }

        private void ShowForm()
        {
            TsParts.Modifier(this, RootClass, Forms, _form);
            bool panel = _form == InPanel;
            if (panel && _heading.parent != Head) Head.Insert(0, _heading);
            if (!panel) _heading.RemoveFromHierarchy();
            PlaceLine();
            if (panel) { Bar.Add(Close); SetEnd(false, false); } else if (Bar.IndexOf(Close) != 0) Bar.Insert(0, Close);
            Close.style.display = _hasClose && (LeadPart == null || panel) ? DisplayStyle.Flex : DisplayStyle.None;
            foreach (var b in Buttons()) b.Context = panel ? "chrome" : TsIconButton.InHead;
            ShowCapsule();
        }

        private void ShowCapsule()
        {
            bool form = _form == Row || _form == Pinned;
            bool words = _titleShown && TitleIn && (form || !_overMedia);
            bool pinned = _form == Pinned;
            _top.style.display = _form == Row || _form == Large ? DisplayStyle.Flex : DisplayStyle.None;
            if (pinned) TsSurface.Wear(this, "sheet", "l", false);
            TsSurface.Off(this, !pinned);
            Title.Role = "heading";
            Title.Align = "";
            Title.Weight = _themeMedium ? "regular" : "role";
            Title.style.display = _titleShown && form ? DisplayStyle.Flex : DisplayStyle.None;
            _large.style.display = _form == Large && !_overMedia ? DisplayStyle.Flex : DisplayStyle.None;
            foreach (var b in Buttons()) b.OverMedia = false;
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
            chevron.Button.HeadPick = ComponentPicks.TopBarDisc;
            return chevron;
        }
    }
}
