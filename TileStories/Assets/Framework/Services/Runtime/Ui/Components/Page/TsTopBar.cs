// The Top bar (AT-65/136/204/214): every page head's one skeleton, one surface.
// The one glass as a band host-wide from its top to the foot + tail, flat to the lowest element's middle (TOPBAR-D); buttons, path and filters sit on it
// with no face of their own, over a picture alike; a title that drops whole parts, 3 trails, a search row, Filters; In panel (the dock's head): no band.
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
        private readonly VisualElement _top = new() { name = "ts-topbar-top", pickingMode = PickingMode.Ignore };
        public const string FadeTail = "--ts-topbar-fade-tail", HostClass = "ts-topbar-host";
        public const string FiltersClass = RootClass + "__filters", FiltersLineClass = FiltersClass + "-line", FiltersRowClass = FiltersClass + "-row";
        private float _tail;
        private VisualElement _filtersBox, _host, _watched;
        private bool _themeMedium;
        private string _form = Row;
        private Action _onClose;
        private VisualElement _held;
        private string _titleWords = "";

        public string TitleText => _form == InPanel ? _heading.Words : Title.resolvedStyle.display == DisplayStyle.None ? "" : _titleWords;
        public string PathText => Path.Text;

        public TsTopBar(Action onClose, Action onBack, Action onList, Action onWhere = null, Action onDown = null)
        {
            name = "ts-topbar";
            AddToClassList(RootClass);
            AddToClassList(TsSurface.ChromeClass);
            AddToClassList(TsIconButton.NoIconLabelsClass);
            _top.AddToClassList(TopBandClass);
            TsSurface.Top(_top);
            Add(_top);
            Bar = new VisualElement { name = "ts-topbar-row" };
            Bar.AddToClassList(RootClass + "__row");
            Add(Bar);
            _onClose = onClose;
            Close = Slot(TsIcons.Close, clicked: () => _onClose?.Invoke());
            Close.name = "ts-topbar-close";
            Func<bool> wasHeld = () => false;
            BackChevron = Chevron("ts-topbar-back", TsChevron.Left, () => { if (!wasHeld()) onBack?.Invoke(); });
            Back = BackChevron.Button;
            wasHeld = LongPress.On(Back, () => onList?.Invoke());
            OnWhere = onWhere;
            Where = new TsIconButton(TsIcons.Map, clicked: () => OnWhere?.Invoke()) { Minor = true, name = "ts-topbar-where" };
            Where.AddToClassList(RootClass + "__where");
            Where.Context = TsIconButton.InHead;
            Where.HeadPick = ButtonStateRule.NoFace;
            DownChevron = Chevron("ts-topbar-down", TsChevron.Down, onDown);
            Down = DownChevron.Button;

            Head = new VisualElement { name = "ts-topbar-head" };
            Head.AddToClassList(RootClass + "__head");
            Title = new TsText("", "heading") { UnityBox = true, Ellipsis = true, name = "ts-topbar-title", pickingMode = PickingMode.Ignore }; // one line, cut with an ellipsis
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
            Head.RegisterCallback<GeometryChangedEvent>(e =>
            {
                if (Math.Abs(e.oldRect.width - e.newRect.width) > 0.5f) { Path.Refresh(); FitTitle(); }
                FitBand();
            });
            Path.RegisterCallback<GeometryChangedEvent>(_ => FitBand());
            Title.RegisterCallback<GeometryChangedEvent>(_ => FitBand());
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
            RegisterCallback<GeometryChangedEvent>(_ => FitBand());
            RegisterCallback<AttachToPanelEvent>(_ => Watch(Host));
            RegisterCallback<DetachFromPanelEvent>(_ => { Watch(null); Recheck(false); });
            _hasClose = onClose != null;
            Close.style.display = _hasClose ? DisplayStyle.Flex : DisplayStyle.None;
            Where.style.display = onWhere == null ? DisplayStyle.None : DisplayStyle.Flex;
            Down.style.display = DownChevron.style.display = DisplayStyle.None;
            ShowForm();
        }

        public Action OnWhere
        {
            get => _onWhere;
            set
            {
                _onWhere = value;
                if (Where != null) Where.style.display = value == null ? DisplayStyle.None : DisplayStyle.Flex;
            }
        }

        private Action _onWhere;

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
                    Watch(Host);
                }
                else Band.Surface = value;
            }
        }

        // the bar's own band in the kit default (the one gradient surface), for a host that carries it apart (a sheet page's head)
        public TsPanelBar Banded()
        {
            if (Band == null) Surface = TsPanelBar.Gradient;
            return Band;
        }

        public TsPanelBar BandIn(VisualElement host, string surface)
        {
            Band = new TsPanelBar(null, surface, TsPanelBar.Top) { name = name + "-band", pickingMode = PickingMode.Ignore };
            Band.AddToClassList(BandInClass);
            host.Insert(0, Band);
            Band.Carries = true;
            _head = Band;
            Band.Add(_top);
            Band.ShownChanged += TopInk;
            Host = Band;
            TopInk();
            return Band;
        }

        private TsPanelBar _head;

        private void TopInk()
        {
            if (TopVolume is { } v) v.TopGlass = _head != null && _head.Shown == TsPanelBar.Glass;
        }

        public bool OverContent { get => ClassListContains(TsSurface.OverContentClass); set => EnableInClassList(TsSurface.OverContentClass, value); }

        public VisualElement TopBand => _top;

        public VisualElement Host
        {
            get => _host ?? FindHost();
            set { _host = value; Watch(Host); FitBand(); }
        }

        public const string FadeAuto = "auto", FadeOn = "on", FadeOff = "off", PathOnBandClass = RootClass + "__path--on-band";
        public const long RecheckMs = 250;
        public static readonly string[] Fades = { FadeAuto, FadeOn, FadeOff };
        private string _fade = FadeAuto;
        private bool _fadeShown = true;

        public string Fade
        {
            get => _fade;
            set { _fade = Array.IndexOf(Fades, value) >= 0 ? value : FadeAuto; FitBand(); }
        }

        public bool FadeShown => _fadeShown;

        public static bool FadeWanted(string fade, VisualElement host) =>
            fade == FadeOn || (fade != FadeOff && !(host is TsScreen { Opaque: true } && !Scrolls(host)));

        public static bool Scrolls(VisualElement host) =>
            host.Query<ScrollView>().ToList().Any(s => s.contentContainer.layout.height > s.contentViewport.layout.height + 0.5f);

        public float MaxOpacity
        {
            get => TopVolume?.TopMaxOwn ?? float.NaN;
            set { if (TopVolume is { } v) v.TopMax = value; }
        }

        public float HoldPoint
        {
            get => _holdPoint;
            set { _holdPoint = value; FitBand(); }
        }

        public float HoldAt { get; private set; } = float.NaN;
        public VisualElement HoldElement { get; private set; }
        private float _holdPoint = float.NaN, _themeHold, _lineGap;

        private TsVolume TopVolume => _top.hierarchy.Children().OfType<TsVolume>().FirstOrDefault();

        private VisualElement FindHost()
        {
            for (var e = parent; e != null; e = e.parent)
                if (e is TsScreen || e.ClassListContains(HostClass) || e.ClassListContains(TsSheet.Block)) return e;
            return parent is TsPanelBar { Carries: true } band && band.parent != null ? band.parent : parent;
        }

        private readonly List<VisualElement> _contents = new();

        private void Watch(VisualElement host)
        {
            if (_watched != host)
            {
                _watched?.UnregisterCallback<GeometryChangedEvent>(OnHostMoved);
                foreach (var c in _contents) c.UnregisterCallback<GeometryChangedEvent>(OnHostMoved);
                _contents.Clear();
                _watched = host;
                _watched?.RegisterCallback<GeometryChangedEvent>(OnHostMoved);
            }
            Rehook();
            FitBand();
        }

        private void Rehook()
        {
            if (_watched == null) return;
            foreach (var scroll in _watched.Query<ScrollView>().ToList())
                if (!_contents.Contains(scroll.contentContainer))
                {
                    _contents.Add(scroll.contentContainer);
                    scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(OnHostMoved);
                }
        }

        private IVisualElementScheduledItem _recheck;

        private void Recheck(bool on)
        {
            if (!on) { _recheck?.Pause(); return; }
            _recheck ??= schedule.Execute(() => { Rehook(); FitBand(); }).Every(RecheckMs);
            _recheck.Resume();
        }

        private void OnHostMoved(GeometryChangedEvent _) => FitBand();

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
            _themeHold = themed && theme.TryNumber(SurfaceRule.TopHold, out float hold) ? hold : 0f;
            _lineGap = themed && theme.TryPixels(SurfaceRule.TopLineGap, out float gap) ? gap : 0f;
            FitBand();
        }

        private void FitBand()
        {
            float foot = Bar.layout.yMax;
            if (float.IsNaN(foot) || foot <= 0f) return;
            foreach (var part in new[] { _large, SearchRow })
                if (part != null && part.parent == this && part.resolvedStyle.display != DisplayStyle.None && !float.IsNaN(part.layout.yMax)) foot = Mathf.Max(foot, part.layout.yMax);
            var host = Host;
            bool fade = host == null || FadeWanted(_fade, host);
            Recheck(!fade && _fade == FadeAuto && panel != null);
            if (fade != _fadeShown)
            {
                _fadeShown = fade;
                ShowCapsule();
            }
            // the host's place in the band's own space (ChangeCoordinatesTo, not worldBound): a page still scaling or sliding in
            // (its entrance motion) must not leave the band narrower or lower than the bar's whole width (U-KIT-ONE-LOOK)
            bool laid = host != null && host.panel != null && !float.IsNaN(host.layout.width) && host.layout.width > 0f;
            var bandSpace = _top.parent ?? this;
            Vector2 toMe = laid ? host.ChangeCoordinatesTo(this, Vector2.zero) : Vector2.zero, toBand = laid ? host.ChangeCoordinatesTo(bandSpace, Vector2.zero) : Vector2.zero;
            Rect me = worldBound, at = laid ? new Rect(me.x + toMe.x, me.y + toMe.y, host.layout.width, host.layout.height) : new Rect(0f, 0f, layout.width, 0f);
            var origin = bandSpace.worldBound;
            float dx = float.IsNaN(toMe.x) ? 0f : toMe.x, dy = float.IsNaN(toMe.y) ? 0f : toMe.y;
            float width = laid ? host.layout.width : layout.width;
            var lowest = Lowest();
            if (FiltersShown)
            {
                float text = lowest == null || float.IsNaN(me.y) ? Bar.layout.yMax : lowest.worldBound.yMax - me.y;
                var face = FiltersFace;
                float inner = face == FiltersRow ? 0f : face.worldBound.yMin - FiltersRow.worldBound.yMin, top = text + _lineGap;
                float pad = Mathf.Max(0f, _lineGap - (float.IsNaN(inner) ? 0f : inner));
                if (_form != InPanel)
                {
                    if (Mathf.Abs(_filtersBox.resolvedStyle.paddingTop - pad) > 0.5f) _filtersBox.style.paddingTop = pad;
                    Near(_filtersBox, top, dx, width);
                    float rows = _filtersBox.layout.height;
                    if (!float.IsNaN(rows) && rows > 0f) foot = Mathf.Max(foot, top + rows);
                }
            }
            float oy = laid && !float.IsNaN(toBand.y) ? toBand.y : dy, ox = laid && !float.IsNaN(toBand.x) ? toBand.x : dx;
            Near(_top, oy, ox, width);
            float h = foot - dy + _tail;
            if (_head != null && host == _head && !float.IsNaN(at.height) && at.height > 0f) h = FiltersShown ? Mathf.Max(at.height, h) : at.height;
            if (Mathf.Abs(_top.resolvedStyle.height - h) > 0.5f) _top.style.height = h;
            HoldElement = FiltersShown ? FiltersFace : lowest ?? (Bar.resolvedStyle.display == DisplayStyle.None ? null : Bar);
            float bandTop = float.IsNaN(origin.y) ? me.y + dy : origin.y + oy;
            float auto = HoldElement == null || float.IsNaN(bandTop) ? 0f : HoldElement.worldBound.center.y - bandTop;
            if (host != null && host != _head && !float.IsNaN(at.height) && at.height > 0f && at.height < foot - dy + _tail) auto = Mathf.Max(auto, at.height);
            HoldAt = TopBarRule.HoldOf(TopBarRule.HoldPx(float.IsNaN(_holdPoint) ? _themeHold : _holdPoint, float.IsNaN(auto) ? 0f : auto, h), h);
            if (TopVolume is { } v) v.TopHold = HoldAt;
        }

        private VisualElement Lowest()
        {
            VisualElement low = null;
            foreach (var e in new VisualElement[] { Title, Path, _subtitle, _spare, _heading, _large, SearchRow, _held })
            {
                if (e == null || e.panel == null || (e == Path && !Path.Shown) || !Showing(e)) continue;
                var b = e.worldBound;
                if (float.IsNaN(b.yMax) || b.height <= 0f) continue;
                if (low == null || b.yMax > low.worldBound.yMax + 0.01f) low = e;
            }
            return low;
        }

        private bool Showing(VisualElement e)
        {
            for (var x = e; x != null && x != this; x = x.parent)
                if (x.resolvedStyle.display == DisplayStyle.None) return false;
            return true;
        }

        private static void Near(VisualElement e, float top, float left, float width)
        {
            if (Mathf.Abs(e.style.top.value.value - top) > 0.5f || e.style.top.keyword != StyleKeyword.Undefined) e.style.top = top;
            if (Mathf.Abs(e.style.left.value.value - left) > 0.5f || e.style.left.keyword != StyleKeyword.Undefined) e.style.left = left;
            if (Mathf.Abs(e.style.width.value.value - width) > 0.5f || e.style.width.keyword != StyleKeyword.Undefined) e.style.width = width;
        }

        public VisualElement FiltersRow { get; private set; }
        public VisualElement FiltersBox => _filtersBox;
        public TsDivider FiltersLine { get; private set; }
        public bool FiltersShown => FiltersRow != null && _filtersBox != null && !_filtersHidden;
        private bool _filtersHidden;

        public bool FiltersHidden
        {
            get => _filtersHidden;
            set
            {
                if (_filtersHidden == value) return;
                _filtersHidden = value;
                if (_filtersBox != null) _filtersBox.style.visibility = value ? Visibility.Hidden : StyleKeyword.Null;
                FitBand();
            }
        }

        public float FiltersFoot => FiltersShown ? _filtersBox.worldBound.yMax : float.NaN;

        public VisualElement FiltersFace => FiltersRow?.Q(className: TsChip.Block) ?? FiltersRow;

        public void Filters(VisualElement row)
        {
            if (FiltersRow == row) return;
            if (FiltersRow != null)
            {
                FiltersRow.RemoveFromClassList(FiltersRowClass);
                if (FiltersRow is TsFilterPanel was) was.Flat = false;
                if (FiltersRow.parent == _filtersBox) FiltersRow.RemoveFromHierarchy();
            }
            FiltersRow = row;
            _filtersHidden = false;
            if (row == null)
            {
                if (_filtersBox != null) _filtersBox.style.display = DisplayStyle.None;
                FitBand();
                FiltersChanged?.Invoke();
                return;
            }
            if (_filtersBox == null)
            {
                _filtersBox = new VisualElement { name = "ts-topbar-filters" };
                _filtersBox.AddToClassList(FiltersClass);
                FiltersLine = new TsDivider { name = "ts-topbar-filters-line" };
                FiltersLine.AddToClassList(FiltersLineClass);
                _filtersBox.Add(FiltersLine);
                Add(_filtersBox);
                _filtersBox.RegisterCallback<GeometryChangedEvent>(_ => FitBand());
            }
            row.AddToClassList(FiltersRowClass);
            _filtersBox.style.visibility = _filtersHidden ? Visibility.Hidden : StyleKeyword.Null;
            if (row is TsFilterPanel flat) flat.Flat = _form == InPanel;
            _filtersBox.Add(row);
            _filtersBox.style.display = DisplayStyle.Flex;
            FitBand();
            FiltersChanged?.Invoke();
        }

        public event Action FiltersChanged;

        public const string InsetClass = RootClass + "--inset";

        public bool Inset { get => ClassListContains(InsetClass); set => EnableInClassList(InsetClass, value); }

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
            _titleWords = words ?? "";
            _large.Words = _heading.Words = _titleWords;
            FitTitle();
        }

        private void FitTitle()
        {
            float room = Head.contentRect.width;
            Title.text = Title.panel == null ? _titleWords
                : TopBarRule.TitleFit(_titleWords, w => Title.MeasureTextSize(w, 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x, room);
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

        public VisualElement Held => _held;

        public VisualElement SearchRow { get; private set; }
        public TsField SearchField { get; private set; }
        public TsIconButton FilterTool { get; private set; }

        public VisualElement Search(TsField field, Action filter, string filterName = "", IReadOnlyList<VisualElement> discs = null)
        {
            SearchRow?.RemoveFromHierarchy();
            SearchField = field;
            SearchRow = new VisualElement { name = "ts-topbar-search" };
            WearSearch(SearchRow, field);
            SearchRow.Add(field);
            FilterTool = filter != null ? field.AddTool(TsIcons.Filter, filterName, filter, bare: true) : null;
            int shown = 0;
            foreach (var disc in discs ?? Array.Empty<VisualElement>())
            {
                if (disc == null || shown++ >= 2) continue;
                WearSearch(null, null, disc);
                if (disc is TsIconButton b) { b.Context = TsIconButton.InHead; b.HeadPick = ComponentPicks.SearchDisc; }
                SearchRow.Add(disc);
            }
            Insert(IndexOf(Bar) + 1, SearchRow);
            return SearchRow;
        }

        // The same search row with no bar over it (the home over the wall): the field takes the room left, each trailing part stays whole
        // (never pushed off the screen's edge); World adds the screen-edge inset the bottom bar keeps.
        public static void WearSearch(VisualElement row, TsField field, params VisualElement[] trailing)
        {
            row?.AddToClassList(SearchClass);
            field?.AddToClassList(SearchClass + "-field");
            if (field != null) field.Context = "chrome"; // the search row is chrome: its field wears the chrome face (the kit's, never the caller's)
            foreach (var part in trailing) part?.AddToClassList(SearchClass + "-disc");
        }

        public const string SearchWorldClass = SearchClass + "--world";

        // A part that hosts a top bar and is not a TsScreen or a sheet (the card's flow sheet): the bar reads its host's top there.
        public static T HostOn<T>(T host) where T : VisualElement
        {
            host.AddToClassList(HostClass);
            return host;
        }

        // The search row with no bar over it, over the wall or the camera (the home): the kit marks it over the world (no chrome step).
        public static void WearSearchOverWorld(VisualElement row)
        {
            row.AddToClassList(SearchWorldClass);
            row.AddToClassList(TsSurface.OverWorldClass);
        }

        public bool TitleIn { get => !Title.ClassListContains(TitleOutClass); set { Title.EnableInClassList(TitleOutClass, !value); ShowCapsule(); } }

        public void Lead(VisualElement part)
        {
            LeadPart?.RemoveFromHierarchy();
            LeadPart = part;
            Close.style.display = _hasClose && (part == null || _form == InPanel) ? DisplayStyle.Flex : DisplayStyle.None;
            if (part == null) return;
            part.AddToClassList(RootClass + "__lead");
            if (part is TsIconButton b) b.HeadPick ??= ButtonStateRule.NoFace;
            Bar.Insert(Bar.IndexOf(Head), part);
            ShowForm();
        }

        public bool AddTrail(VisualElement part)
        {
            if (part == null || _trail.Count >= 3) return false;
            part.AddToClassList(RootClass + "__trail");
            if (part is TsIconButton b) b.HeadPick ??= ButtonStateRule.NoFace;
            Bar.Insert(Bar.IndexOf(Where), part);
            _trail.Add(part);
            ShowForm();
            return true;
        }

        public static TsIconButton Slot(string icon, Action clicked = null)
        {
            var button = new TsIconButton(icon, clicked: () => clicked?.Invoke()) { Minor = true };
            button.AddToClassList(RootClass + "__button");
            button.Context = TsIconButton.InHead;
            button.HeadPick = ButtonStateRule.NoFace;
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
            bool pinned = _form == Pinned;
            _top.style.display = (_form == Row || _form == Large) && _fadeShown ? DisplayStyle.Flex : DisplayStyle.None;
            if (pinned) TsSurface.Wear(this);
            TsSurface.Off(this, !pinned);
            Title.Role = "heading";
            Title.Align = "";
            Title.Weight = _themeMedium ? "regular" : "role";
            Title.style.display = _titleShown && form ? DisplayStyle.Flex : DisplayStyle.None;
            _large.style.display = _form == Large ? DisplayStyle.Flex : DisplayStyle.None;
            bool capsule = _pathCapsule;
            Path.EnableInClassList(PathOnBandClass, !capsule && _fadeShown);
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

        // Whether the page shows its title in the bar (content: a card at Half shows none, its hero names it).
        public void ShowTitle(bool shown)
        {
            _titleShown = shown;
            ShowCapsule();
        }

        // The bar's place: its path lies over a picture (a card at Half over its hero), so the path rides as the capsule there.
        public bool PathOnPicture
        {
            get => _pathCapsule;
            set { _pathCapsule = value; ShowCapsule(); }
        }

        public void SetEnd(bool back, bool down)
        {
            Back.style.display = BackChevron.style.display = back ? DisplayStyle.Flex : DisplayStyle.None;
            Down.style.display = DownChevron.style.display = down && !back ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void SetNames(string close, string back)
        {
            Close.tooltip = close ?? "";
            Back.tooltip = back ?? "";
        }

        private static TsChevron Chevron(string id, string direction, Action clicked)
        {
            var chevron = new TsChevron(direction, clicked: () => clicked?.Invoke()) { name = id + "-chevron" };
            chevron.AddToClassList(RootClass + "__button");
            chevron.Button.name = id;
            chevron.Button.Context = TsIconButton.InHead;
            chevron.Button.HeadPick = ButtonStateRule.NoFace;
            return chevron;
        }
    }
}
