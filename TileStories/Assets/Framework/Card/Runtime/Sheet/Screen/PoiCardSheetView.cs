using System;
using System.Collections.Generic;
using TileStories.LookKit;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    // The card's bottom sheet (_3.1 section 4): a clear grab strip at its top (no grabber bar, WP-112), the close X, the pinned header and
    // the scrolling block stack. It rests at a stop (peek / half / full, SheetStopRule), follows a vertical drag on the
    // grab strip or the header, and on release snaps -- or asks to close (CloseRequested) when pulled away. The X
    public sealed class PoiCardSheetView : IBlockHost
    {
        public VisualElement Layer { get; }
        public VisualElement Root { get; }
        public VisualElement Handle { get; }
        public VisualElement TopShade { get; }
        public VisualElement ChromeBand { get; }
        public const string ChromeBandGlassClass = "poi-card__chrome-band--glass";
        public FadePainter TopFade { get; } = new(new FadeOptions(null));
        public const string TopBandGlassClass = "poi-card--band-glass";
        public const string CardColourToken = "--ts-glass-sheet";
        private bool _topBandGlass;
        public Button CloseButton { get; }
        public VisualElement CloseGlyph => CloseButton.Q(className: "ts-icon");
        public CardFlowHeader Flow { get; }
        public BlockStackView Stack { get; }
        public NavController Nav { get; }
        public VisualElement BottomArea { get; }
        public NavSlots Slots { get; }
        public CardChromeView Chrome { get; }
        public CardLayoutView Layout { get; }
        public CardPagerView Pager { get; }
        public TakeoverView Takeover { get; }
        public BlockFullView FullView { get; }
        public CardMenuOverlay Overlay { get; }
        public Button MenuButton { get; }
        public FloatingSlot Floating { get; }
        public SheetMotion Motion { get; }
        public SheetDrag Drag => Motion.Drag;
        public const string DraggingClass = "poi-card--dragging";
        private readonly SwipeGrab _stripDrag;
        private float _stripDragStartY;
        public CardGuideButton Guide { get; }
        public Func<bool> GuideButtonOn { get; set; }
        public bool GuideHeld
        {
            get => _guideHeld;
            set
            {
                if (_guideHeld == value) return;
                _guideHeld = value;
                PlaceGuide();
            }
        }
        private bool _guideHeld;
        public bool GuideOver
        {
            get => _guideOver;
            set
            {
                if (_guideOver == value) return;
                _guideOver = value;
                Chrome.Apply();
            }
        }
        private bool _guideOver;
        public CardFullViewOpener FullViewOpener { get; }
        public CardPath Path { get; }

        public VisualElement PageSlot { get; }
        public const string PageSlotClass = "poi-card__page-slot";
        public bool PageShown => PageSlot.style.display != DisplayStyle.None;
        public Func<NavBarRule.Entry, bool> GroupTapped { get; set; }

        public VisualElement PageStrip { get; }
        private readonly TileRowPainter _pageStrip = new(new TileRowOptions());

        public const string OverWallClass = "poi-card--over-wall";
        public bool PageOverWall => Root.ClassListContains(OverWallClass);

        public void ShowPage(bool on, string family = null, bool overWall = false)
        {
            bool wall = on && overWall;
            OpenSectionView start = null;
            if (on && family != null)
                foreach (var sheet in Stack.Sheets.All)
                    if (sheet.Family != null && sheet.Family.Key == family) { start = sheet.Open; break; }
            bool tiled = start != null && start.StartTiles.style.display == DisplayStyle.Flex && !wall;
            var tiles = start?.StartTileOptions;
            if (tiled) _pageStrip.Options = new TileRowOptions { Colour = tiles.Colour, Paper = tiles.Paper, Size = tiles.Size, Joint = tiles.Joint };
            PageStrip.style.display = tiled ? DisplayStyle.Flex : DisplayStyle.None;
            PageSlot.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            Root.EnableInClassList(OverWallClass, wall);
            Flow.Where.Icon = wall ? "toScreen" : "onWall";
            PlacePageRoom();
            ChromeBand.style.visibility = on && !wall ? Visibility.Hidden : StyleKeyword.Null;
            Stack.Scroll.style.visibility = on ? Visibility.Hidden : StyleKeyword.Null;
            Flow.TitleIn(on || Stack.BarShowsTitle);
            UpdateBarOverHero();
        }

        private void PlacePageRoom()
        {
            float strip = TopShade.layout.height;
            float head = float.IsNaN(strip) || strip <= 0f ? Stack.LandingInset : strip - _barUnder;
            bool wall = PageOverWall && PageShown;
            PageSlot.style.paddingTop = wall ? 0f : head;
            PageSlot.style.top = wall ? head : StyleKeyword.Null;
            PageSlot.style.bottom = wall ? Stack.FootInset?.Invoke() ?? 0f : StyleKeyword.Null;
            PageSlot.pickingMode = wall ? PickingMode.Ignore : PickingMode.Position;
        }

        public VisualElement FootPiece { get; private set; }
        public const string FootPieceClass = "poi-card__foot-piece";
        public bool FootPieceInSlot => FootPiece != null && FootPiece.parent == Stack.Scroll.contentContainer;
        public bool FootPieceShown => FootPiece != null && (FootPiece.parent == Root || FootPieceInSlot) && FootPiece.resolvedStyle.display != DisplayStyle.None && IsOpen;
        private float FootPieceRoom => FootPieceShown && !FootPieceInSlot && !float.IsNaN(FootPiece.layout.height) ? FootPiece.layout.height + FootPiece.resolvedStyle.marginBottom : 0f;
        private VisualElement SlotPiece => FootPieceInSlot ? FootPiece : HeroPiece;

        public event Action CloseRequested;

        public event Action<SheetStopRule.Stop> StopChanged;

        public SheetStopRule.Stop Stop => Motion.Stop;
        public CardBoxRule.Box Box { get; private set; } = CardBoxRule.Of(null, 0f, 0f);
        public const string SideClass = "poi-card--side", ColumnClass = "poi-card--column", CompactClass = "poi-card--compact";
        public Func<float> TopReserve { get; set; }
        public SheetStopRule.Stops Stops => Motion.Stops;
        public float FullHeight => Stops.Full;
        public bool IsOpen => Stop != SheetStopRule.Stop.Dismissed;

        public float DockCmOf(string blockKey) => EntryOf(blockKey) is { } e ? CardDockRule.CmOf(_context?.Settings, e.Instance, e.Definition?.Family) : -1f;
        public bool MayGoOnWall(string blockKey) => EntryOf(blockKey) is { } e && CardDockRule.OnWall(e.Instance, e.Definition?.Family);
        public float DockCmOfFamily(string family) => FirstBlockOf(family) is { Length: > 0 } key ? DockCmOf(key) : CardDockRule.CmOf(_context?.Settings, null, family);
        public bool MayGoOnWallFamily(string family) => FirstBlockOf(family) is { Length: > 0 } key ? MayGoOnWall(key) : CardDockRule.OnWall(null, family);

        private string FirstBlockOf(string family)
        {
            if (_entries != null)
                foreach (var e in _entries) if (e.Definition?.Family == family) return e.Instance?.key ?? "";
            return "";
        }
        public float TargetHeight => Motion.TargetHeight;

        private static readonly CustomStyleProperty<float> TopGapProperty = new("--ts-sheet-top-gap");
        private static readonly CustomStyleProperty<float> HeroMinProperty = new("--ts-hero-min-height");
        private static readonly CustomStyleProperty<float> HeroPieceFullProperty = new("--ts-hero-piece-full");
        private static readonly CustomStyleProperty<float> BarClearProperty = new("--ts-navbar-clear");
        private static readonly CustomStyleProperty<float> BarHeroMarginProperty = new("--ts-navbar-hero-margin");
        private readonly BlockRegistry _registry;
        private IReadOnlyList<BlockStackBuilder.Entry> _entries;
        private float _topGap;
        private float _heroMin;
        private float _heroPieceFull = float.NaN;
        private SheetStopRule.Stop _heroStop = SheetStopRule.Stop.Dismissed;
        private float _barClear;
        private float _barHeroMargin;
        private float _halfMaxRatio = CardContainerSettings.HalfMaxRatioMax;
        private string _fullHeight = CardOptions.FullHeightTop;

        private BlockBindContext _context;
        internal BlockBindContext Context => _context;

        public bool BackStepsDown => NavBackRule.StepsDown(_context?.Settings?.navigation);

        public PoiCardSheetView(VisualElement parent, BlockRegistry registry, IEnumerable<StyleSheet> styleSheets, NavElementRegistry navElements = null)
        {
            Layer = new VisualElement { name = "poi-card-layer", pickingMode = PickingMode.Ignore };
            Layer.AddToClassList("poi-card-layer");
            Layer.AddToClassList(TsSurface.OverContentClass);
            foreach (var sheet in styleSheets)
                if (sheet != null) Layer.styleSheets.Add(sheet);

            Root = new VisualElement { name = "poi-card" };
            Root.AddToClassList("ts-card");
            Root.AddToClassList("ts-theme-default");
            Root.AddToClassList("poi-card");
            Motion = new SheetMotion(Root, DraggingClass) { Available = () => Layer.layout.height };

            Handle = new VisualElement { name = "poi-card-handle" };
            Handle.AddToClassList("poi-card__handle");
            Root.Add(Handle);
            TopShade = new VisualElement { name = "poi-card-top-shade", pickingMode = PickingMode.Ignore };
            TopShade.AddToClassList("poi-card__top-shade");
            TopShade.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= PlaceTopStrip; ThemeController.ModeChanged += PlaceTopStrip; });
            TopShade.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= PlaceTopStrip);
            TopShade.RegisterCallback<CustomStyleResolvedEvent>(_ => PlaceTopStrip());
            Root.Add(TopShade);
            ChromeBand = new VisualElement { name = "poi-card-chrome-band", pickingMode = PickingMode.Ignore };
            ChromeBand.AddToClassList("poi-card__chrome-band");
            ChromeBand.AddManipulator(TopFade);
            ChromeBand.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                PlaceTopStrip();
                RecomputeStops();
            });
            Root.Add(ChromeBand);

            _registry = registry;
            Stack = new BlockStackView(Root, Root, registry);
            Nav = new NavController(Stack, () => { if (IsOpen && Stop != SheetStopRule.Stop.Full) SetStop(SheetStopRule.Stop.Full); });
            Layout = new CardLayoutView(Stack);
            Nav.Layout = Layout;
            Stack.Reading = () => Layout.Reading(Nav.HasViewed);
            Stack.Revealed += BindNav;
            BottomArea = new VisualElement { name = "poi-card-bottom" };
            BottomArea.AddToClassList("poi-card__bottom");
            Root.Insert(Root.IndexOf(Stack.Footer), BottomArea);
            BottomArea.Add(Stack.Footer);
            Floating = new FloatingSlot(this);
            Slots = new NavSlots(Root, Stack.Scroll, BottomArea, navElements ?? NavElementRegistry.Shared);
            Stack.FootInset = () => (Slots.BottomKey == NavBarView.ElementKey ? Slots.Bar.Drawing.FootClearance : 0f) + FootPieceRoom;
            Chrome = new CardChromeView(this);
            Pager = new CardPagerView(Root, Stack.Scroll, Layout, Nav);
            PageSlot = new VisualElement { name = "poi-card-page-slot" };
            PageSlot.AddToClassList(PageSlotClass);
            Stack.Scroll.parent.Insert(Stack.Scroll.parent.IndexOf(Stack.Scroll) + 1, PageSlot);
            PageSlot.style.display = DisplayStyle.None;
            Root.RegisterCallback<GeometryChangedEvent>(_ => { if (PageOverWall) PlacePageRoom(); });
            PageStrip = new VisualElement { name = "poi-card-page-strip", pickingMode = PickingMode.Ignore };
            PageStrip.AddToClassList(OpenSectionView.StartClass + "-tiles");
            var stripRow = new VisualElement { pickingMode = PickingMode.Ignore };
            stripRow.AddToClassList(OpenSectionView.StartClass + "-tiles-row");
            stripRow.AddManipulator(_pageStrip);
            PageStrip.Add(stripRow);
            PageSlot.Add(PageStrip);

            CloseButton = new TsIconButton("close", "glass", "s", RequestClose) { name = "poi-card-close", Context = TsIconButton.InHead };
            CloseButton.AddToClassList("poi-card__close");
            CloseButton.RegisterCallback<GeometryChangedEvent>(_ => PlaceTopStrip());
            Root.RegisterCallback<GeometryChangedEvent>(_ => PlaceTopStrip());
            Root.Add(CloseButton);

            Flow = new CardFlowHeader(Root, CloseButton);

            MenuButton = new Button(() => Overlay.OpenMenu()) { name = "poi-card-menu-button" };
            MenuButton.AddToClassList("poi-card__menu-button");
            var menuIcon = CardIconKeys.Slot();
            CardIconKeys.Set(menuIcon, CardIconKeys.Menu);
            MenuButton.Add(menuIcon);
            Root.Add(MenuButton);
            foreach (var floating in new[] { TopShade, ChromeBand, Handle, Stack.HeaderSlot, Slots.Top, CloseButton, MenuButton, Flow.Root })
                floating.BringToFront();

            Layer.Add(Root);
            Guide = new CardGuideButton();
            Layer.Add(Guide.Layer);
            Takeover = new TakeoverView(Layer);
            FullView = new BlockFullView(Takeover, Stack.Views);
            FullViewOpener = new CardFullViewOpener(this, registry);
            Path = new CardPath(this);
            Takeover.PathRouter = () => Path.Router;
            Takeover.CloseAllRequested += RequestClose;
            Flow.Path.Use(() => Path.Router);
            Flow.BackPressed += BackOnePage;
            Flow.ListAsked += OpenPathList;
            Flow.Path.Drawn += () => NameClose(Context?.Strings);
            Overlay = new CardMenuOverlay(this);
            Floating.InsertUnder(Overlay);
            parent.Add(Layer);

            Drag.Enabled = () => IsOpen;
            Drag.TakeFrom(Handle);
            Drag.TakeFrom(Stack.HeaderSlot);
            Motion.Released += (stop, _) =>
            {
                if (stop == SheetStopRule.Stop.Dismissed) RequestClose();
                else SetStop(stop);
            };
            _stripDrag = new SwipeGrab(Slots.Top, SwipeGrabRule.ClaimsVertical);
            _stripDrag.Claimed += start => { _stripDragStartY = start.y; Drag.Begin(start.y); };
            _stripDrag.Moved += travel => Drag.To(_stripDragStartY + travel.y);
            _stripDrag.Released += _ => Drag.End();
            _stripDrag.Cancelled += Drag.End;
            parent.RegisterCallback<GeometryChangedEvent>(_ => PlaceBox());
            Layer.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.FormatChanged -= PlaceBox; ThemeController.FormatChanged += PlaceBox; PlaceBox(); });
            Layer.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.FormatChanged -= PlaceBox);
            Root.RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyle);
            Layer.RegisterCallback<GeometryChangedEvent>(_ => RecomputeStops());
            Stack.HeaderSlot.RegisterCallback<GeometryChangedEvent>(_ => RecomputeStops());
            Slots.Top.RegisterCallback<GeometryChangedEvent>(_ => RecomputeStops());
            Stack.Scroll.verticalScroller.valueChanged += _ => UpdateBarOverHero();
            Root.RegisterCallback<GeometryChangedEvent>(_ => UpdateBarOverHero());
            Stack.Scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(_ => UpdateBarOverHero());
            Stack.Scroll.verticalScroller.valueChanged += _ => PlaceGuide();
            Stack.BarTitleChanged += () => Flow.TitleIn(Stack.BarShowsTitle);
            Slots.Bar.Intercept = key => key == CardNavBarSettings.GuideAction && FocusHeroPiece();
            Slots.Bar.GroupIntercept = entry => GroupTapped?.Invoke(entry) == true;
            Hide();
        }

        public void Show(IReadOnlyList<BlockStackBuilder.Entry> entries, BlockBindContext context, SheetStopRule.Stop openStop, float halfMaxRatio)
        {
            _halfMaxRatio = CardSheetOptions.HalfRatio(halfMaxRatio);
            _fullHeight = context.Settings?.container?.full_height ?? CardOptions.FullHeightTop;
            _topBandGlass = context.Settings?.container?.top_band == CardOptions.TopBandGlass;
            ChromeBand.EnableInClassList(ChromeBandGlassClass, _topBandGlass);
            Root.EnableInClassList(TopBandGlassClass, _topBandGlass);
            PlaceTopStrip();
            NameClose(context.Strings);
            context.Host ??= this;
            FullViewOpener.KeepAcrossRebind(context);
            Takeover.Close();
            Overlay.Close();
            context.Overlay = Overlay;
            context.Nav = Nav;
            _context = context;
            _entries = entries;
            var state = context.State;
            string poiId = context.Poi?.id;
            context.JumpTargets = BlockRefRule.JumpTargets(entries, key => state?.Seen(poiId, key) ?? false);
            Nav.Rebinding();
            var parked = CardLayoutRule.ParksSections(CardLayoutRule.Layout(context.Settings?.navigation))
                ? Layout.ParkedAtBind(CardNavModel.Build(entries, _registry, context.Settings, key => state?.Seen(poiId, key) ?? false), context)
                : null;
            Stack.Bind(entries, context, parked);
            Guide.Bind(context.Poi?.id, context.ReduceMotion);
            BindNav();
            Root.style.display = DisplayStyle.Flex;
            SetStop(IsOpen ? Stop : openStop);
            Floating.Bind(context);
            FullViewOpener.ReopenAfterRebind();
        }

        private void BindNav()
        {
            if (_context == null || _entries == null) return;
            Overlay.Close();
            var model = CardNavModel.Build(_entries, _registry, _context.Settings, Stack.IsRevealed, PoiCardHost.Actions?.Invoke(),
                new ActionContext { Place = _context.Poi?.id ?? "", Host = "card" });
            Layout.Bind(model, _context);
            Pager.Bind(model, _context);
            Nav.Bind(model, _context);
            Slots.Bind(Nav.Model, Nav, _context);
            Floating.Refresh();
            ShowMenuButton();
            Chrome.Bind(_context.Settings?.navigation, _context.ReduceMotion);
            UpdateBarOverHero();
        }

        public const string HeadOnPictureClass = "poi-card--head-on-picture";

        private void UpdateBarOverHero()
        {
            var header = Stack.HeaderView;
            float heroBottom = !PageShown && header != null && header.HasPicture && header.HeroPart.panel != null ? header.HeroPart.worldBound.yMax : float.NaN;
            bool onPicture = Flow != null && Flow.Shown && TopBarRule.OverPicture(heroBottom, Flow.Root.worldBound.yMax);
            Root.EnableInClassList(HeadOnPictureClass, onPicture);
            if (Flow != null) Flow.Bar.OverMedia = onPicture;
            ((TsIconButton)CloseButton).OverMedia = onPicture;
            var bar = Slots.Bar;
            if (Slots.TopKey != NavBarView.ElementKey && Slots.BottomKey != NavBarView.ElementKey) return;
            var band = bar.Drawing.Row.worldBound;
            bar.SetOverHero(!float.IsNaN(band.yMin) && NavBarRule.OverHero(NavBarRule.AtBottom(bar.Settings), band.yMin, band.yMax, heroBottom, _barHeroMargin));
        }

        public VisualElement HeroPiece { get; private set; }
        public const string HeroPieceClass = "poi-card__hero-piece", PieceOverHeroClass = "poi-card--piece-over-hero";
        public const string HeroPieceAwayClass = "poi-card__hero-piece--away";
        public bool HeroPieceAway { get; set; }
        private VisualElement _heroPieceHead;
        private Func<bool> _heroPieceFocus;

        public void SetHeroPiece(VisualElement piece, VisualElement head = null, Func<bool> focus = null, bool overHeroFoot = false)
        {
            _heroPieceHead = head ?? piece;
            _heroPieceFocus = focus;
            Root.EnableInClassList(PieceOverHeroClass, piece != null && overHeroFoot);
            if (HeroPiece != piece)
            {
                bool had = HeroPiece != null;
                HeroPiece?.RemoveFromClassList(HeroPieceClass);
                HeroPiece?.RemoveFromHierarchy();
                HeroPiece = piece;
                piece?.AddToClassList(HeroPieceClass);
                if (had != (piece != null)) RecomputeStops();
            }
            PlaceHeroPiece();
            PlaceGuide();
        }

        public void PlaceHeroPiece()
        {
            if (HeroPiece == null) return;
            HeroPiece.EnableInClassList(HeroPieceAwayClass, HeroPieceAway);
            var content = Stack.Scroll.contentContainer;
            var header = Stack.HeaderView;
            int at = header != null && header.HasHero && header.HeroPart.parent == content ? content.IndexOf(header.HeroPart) + 1 : 0;
            if (FootPieceInSlot)
            {
                if (content.IndexOf(FootPiece) != at) content.Insert(Mathf.Min(at, content.childCount - 1), FootPiece);
                at++;
            }
            if (HeroPiece.parent != content || content.IndexOf(HeroPiece) != at) content.Insert(Mathf.Min(at, content.childCount - (HeroPiece.parent == content ? 1 : 0)), HeroPiece);
            if (Box.Compact && header != null && Mathf.Abs(HeroWithPiece(HeroMost) - header.HeroHeight) > 0.5f) RecomputeStops();
        }

        public float HeroPieceRoom => PieceBeside(out var at) ? CardBoxRule.PieceRoom(at.Foot, at.HeroTop, at.Least, at.PieceTop) : float.NaN;

        private float HeroMost => CardBoxRule.Hero(Box, HeroRule.Height(Stops, _heroMin, HeroPiece != null, Stop, _heroPieceFull));

        private float HeroWithPiece(float most) =>
            PieceBeside(out var at) ? CardBoxRule.HeroBeside(most, at.HeroTop, at.PieceTop + SlotPiece.layout.height, at.Foot, at.Least) : most;

        public const float PieceBarGap = 8f;
        private float _barTopAtRest = float.NaN;

        private bool PieceBeside(out (float HeroTop, float Foot, float PieceTop, float Least) at)
        {
            at = (float.NaN, float.NaN, float.NaN, float.NaN);
            var header = Stack.HeaderView;
            if (!Box.Compact || HeroPiece == null || SlotPiece.panel == null || header == null || !header.HasHero || header.HeroPart.panel == null) return false;
            float rest = Stack.Scroll.scrollOffset.y - Root.worldBound.yMin;
            Rect hero = header.HeroPart.worldBound;
            float words = hero.yMax - header.HeroTitle.worldBound.yMin;
            float heroTop = hero.yMin + rest;
            at = (heroTop, BarTopAtRest() - PieceBarGap, SlotPiece.worldBound.yMin - hero.yMax, CardBoxRule.Least(ButtonsFoot(), heroTop, words));
            return !float.IsNaN(at.HeroTop) && !float.IsNaN(at.Foot) && !float.IsNaN(at.PieceTop) && !float.IsNaN(at.Least);
        }

        private float BarTopAtRest()
        {
            var bar = Slots.BottomKey == NavBarView.ElementKey ? Slots.Bar?.Drawing : null;
            if (bar == null) return Stops.Full;
            if (bar.panel != null && !BottomArea.ClassListContains(CardChromeView.BottomHiddenClass))
            {
                float y = bar.Row.worldBound.yMin - Root.worldBound.yMin + Mathf.Min(0f, bar.BumpHeight);
                if (!float.IsNaN(y) && y > 0f) _barTopAtRest = y;
            }
            return _barTopAtRest;
        }

        public bool HeroPieceHeadInView
        {
            get
            {
                if (HeroPiece == null || HeroPieceAway || PageShown || _heroPieceHead == null || !IsOpen || HeroPiece.panel == null || HeroPiece.resolvedStyle.display == DisplayStyle.None) return false;
                Rect head = _heroPieceHead.worldBound, view = Stack.Scroll.contentViewport.worldBound;
                if (float.IsNaN(head.height) || head.height <= 0f) return false;
                float top = Flow.Shown && !float.IsNaN(Flow.Root.worldBound.yMax) ? Mathf.Max(view.yMin, Flow.Root.worldBound.yMax) : view.yMin;
                return head.center.y > top && head.center.y < Mathf.Min(view.yMax, Root.worldBound.yMax);
            }
        }

        public bool FocusHeroPiece() => HeroPieceHeadInView && _heroPieceFocus != null && _heroPieceFocus();

        public void SetFootPiece(VisualElement piece)
        {
            if (FootPiece == piece) return;
            FootPiece?.RemoveFromClassList(FootPieceClass);
            FootPiece?.RemoveFromClassList(HeroPieceClass);
            FootPiece?.RemoveFromHierarchy();
            FootPiece = piece;
            PlaceFootPiece();
        }

        private bool _slotNoFit;
        private SheetStopRule.Stop _slotStop;

        private void MountFootPiece()
        {
            if (FootPiece == null) return;
            bool slot = HeroPiece != null && !_slotNoFit;
            if (slot == FootPieceInSlot && FootPiece.parent != null) return;
            FootPiece.RemoveFromHierarchy();
            FootPiece.EnableInClassList(FootPieceClass, !slot);
            FootPiece.EnableInClassList(HeroPieceClass, slot);
            if (slot)
            {
                FootPiece.style.bottom = StyleKeyword.Null;
                Stack.Scroll.contentContainer.Add(FootPiece);
            }
            else
            {
                Root.Add(FootPiece);
                FootPiece.BringToFront();
            }
        }

        public void PlaceFootPiece()
        {
            var room = Stack.Scroll.contentContainer;
            if (Stop != _slotStop || FootPiece == null)
            {
                _slotStop = Stop;
                _slotNoFit = false;
            }
            else if (FootPieceInSlot && Stack.Scroll.scrollOffset.y < 1f && !float.IsNaN(Root.worldBound.yMax) && FootPiece.worldBound.yMax > Root.worldBound.yMax + 0.5f)
                _slotNoFit = true;
            MountFootPiece();
            float height = Root.layout.height;
            if (FootPieceInSlot)
            {
                room.style.paddingBottom = StyleKeyword.Null;
                PlaceHeroPiece();
                PlaceGuide();
                return;
            }
            if (!FootPieceShown || float.IsNaN(height) || height <= 0f)
            {
                room.style.paddingBottom = StyleKeyword.Null;
                PlaceGuide();
                return;
            }
            float barTop = height;
            var bar = Slots.Bar;
            if (bar?.Drawing != null && bar.Root.panel != null && bar.Root.resolvedStyle.display != DisplayStyle.None && !BottomArea.ClassListContains(CardChromeView.BottomHiddenClass))
            {
                float y = bar.Drawing.Row.worldBound.yMin + Mathf.Min(0f, bar.Drawing.BumpHeight) - Root.worldBound.yMin;
                if (!float.IsNaN(y) && y > 0f && y < height) barTop = y;
            }
            FootPiece.style.bottom = height - barTop;
            room.style.paddingBottom = FootPieceRoom + (height - barTop);
            PlaceGuide();
        }

        internal void PlaceGuide()
        {
            float area = !BottomArea.ClassListContains(CardChromeView.BottomHiddenClass) && !float.IsNaN(BottomArea.layout.height) ? BottomArea.layout.height : 0f;
            bool barShown = Slots.BottomKey == NavBarView.ElementKey || Slots.TopKey == NavBarView.ElementKey;
            Guide.Apply(!FootPieceShown && !_guideHeld && Flow.Shown && (GuideButtonOn?.Invoke() ?? true) && CardFlowRule.GuideFloats(Stop, barShown, HeroPieceHeadInView), area);
        }

        private void ShowMenuButton()
        {
            bool shown = Slots.MenuView != null;
            MenuButton.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            MenuButton.tooltip = _context?.Strings?.Get(CardStrings.Keys.NavMenu) ?? "";
            Root.EnableInClassList("poi-card--has-menu", shown);
        }

        public void Hide()
        {
            Takeover?.Close();
            Overlay?.Close();
            _context = null;
            _entries = null;
            Nav?.Unbind();
            Layout?.Unbind();
            Pager?.Unbind();
            Slots?.Unbind();
            Floating?.Unbind();
            if (MenuButton != null) ShowMenuButton();
            Chrome?.Unbind();
            Stack.UnbindAll();
            SetStopState(SheetStopRule.Stop.Dismissed);
            Drag.Forget();
            Motion.ApplyHeight(0f);
            Root.style.display = DisplayStyle.None;
        }

        public void ShowOnWall()
        {
            if (!IsOpen) return;
            Takeover.Close();
            SetStop(SheetStopRule.Stop.Peek);
        }

        public void ShowHeaderAtPeek()
        {
            if (!IsOpen) return;
            Takeover.Close();
            Stack.Scroll.scrollOffset = Vector2.zero;
            SetStop(SheetStopRule.Stop.Peek);
        }

        public System.Func<Vector3?> Viewer { get; set; }

        public IUrlOpener UrlOpener { get; set; } = new ApplicationUrlOpener();

        public void OpenUrl(string url)
        {
            if (IsOpen && WebLinkRule.IsOpenable(url)) UrlOpener?.Open(url.Trim());
        }

        public void SelectPoi(string poiId)
        {
            if (!IsOpen || string.IsNullOrEmpty(poiId)) return;
            Path.OpenOther(poiId);
            SelectionEventBus.Select(poiId);
        }

        public bool TryGetViewer(out Vector3 wallPosition)
        {
            var viewer = Viewer?.Invoke();
            wallPosition = viewer ?? Vector3.zero;
            return viewer.HasValue;
        }

        public void ScrollToBlock(string blockKey, string elementKey)
        {
            if (IsOpen) Nav.JumpToBlock(blockKey, elementKey);
        }

        public bool Back()
        {
            switch (NavBackRule.Next(_context?.Settings?.navigation, Takeover.IsOpen, Overlay.IsOpen, Stack.OpenRows.Count > 0, Stop))
            {
                case NavBackRule.Step.CloseFullView: Takeover.GoBack(); return true;
                case NavBackRule.Step.CloseOverlay: Overlay.Close(); return true;
                case NavBackRule.Step.CollapseRow: Stack.Collapse(AccordionRule.ClosedByBack(Stack.OpenRows)); return true;
                case NavBackRule.Step.LowerToHalf: SetStop(SheetStopRule.Stop.Half); return true;
                case NavBackRule.Step.LowerToPeek: SetStop(SheetStopRule.Stop.Peek); return true;
                case NavBackRule.Step.CloseCard: RequestClose(); return true;
                default: return false;
            }
        }

        public bool InnerBack(bool root)
        {
            switch (NavBackRule.Next(_context?.Settings?.navigation, Takeover.IsOpen, Overlay.IsOpen, Stack.OpenRows.Count > 0, Stop))
            {
                case NavBackRule.Step.CloseFullView: Takeover.GoBack(); return true;
                case NavBackRule.Step.CloseOverlay: Overlay.Close(); return true;
                case NavBackRule.Step.CollapseRow: Stack.Collapse(AccordionRule.ClosedByBack(Stack.OpenRows)); return true;
                case NavBackRule.Step.LowerToHalf: SetStop(SheetStopRule.Stop.Half); return true;
                case NavBackRule.Step.LowerToPeek: SetStop(SheetStopRule.Stop.Peek); return true;
                case NavBackRule.Step.CloseCard:
                    if (!root) return false;
                    RequestClose();
                    return true;
                default: return root;
            }
        }

        public void TapOutside()
        {
            if (Overlay.IsOpen) Overlay.Close();
            else RequestClose();
        }

        internal void RequestClose() => CloseRequested?.Invoke();

        private void NameClose(CardStrings strings)
        {
            var crumb = Path.Router?.Crumb();
            CloseButton.tooltip = crumb != null && crumb.BaseKey != "" ? AppWords.Get("path_close_" + crumb.BaseKey) : strings?.Get(CardStrings.Keys.Close) ?? "";
        }

        private void BackOnePage()
        {
            var router = Path.Router;
            var rows = router?.List();
            if (rows != null && rows.Count >= 2) router.ReturnTo(rows[1].Address);
        }

        public PathListView PathList { get; private set; }

        public void OpenPathList()
        {
            var router = Path.Router;
            if (router == null || !IsOpen) return;
            if (Stop == SheetStopRule.Stop.Half) SetStop(SheetStopRule.Stop.Full);
            PathList = PathListView.Open(Flow.Root, TopShade, router, Context?.Media) ?? PathList;
        }

        public void OpenTakeover(string name, int pageCount, int startPage, TakeoverPageDrawer drawPage) =>
            FullViewOpener.OpenTakeover(name, pageCount, startPage, drawPage);

        public void OpenFullView(string blockKey) => FullViewOpener.OpenFullView(blockKey);

        public void SetStop(SheetStopRule.Stop stop)
        {
            if (stop == SheetStopRule.Stop.Dismissed) { Hide(); return; }
            SetStopState(stop);
            RecomputeStops();
        }

        private void SetStopState(SheetStopRule.Stop stop)
        {
            stop = CardBoxRule.StopFor(Box, stop);
            if (stop == Stop) return;
            Motion.SetStop(stop);
            Stack.UpdateBarTitle();
            Chrome?.Apply();
            Floating?.Refresh();
            UpdateBarOverHero();
            StopChanged?.Invoke(stop);
        }

        public void RecomputeStops()
        {
            float available = Layer.layout.height;
            if (float.IsNaN(available) || available <= 0f) return;
            var slot = Stack.HeaderSlot;
            float peek = float.IsNaN(slot.layout.yMax) ? 0f : slot.layout.yMax + slot.resolvedStyle.marginBottom;
            float topGap = CardSheetOptions.FullTopGap(_fullHeight, _topGap);
            if (Box.Kind == CardBoxRule.Kind.Column && TopReserve != null)
            {
                float reserve = TopReserve();
                if (!float.IsNaN(reserve)) topGap = Mathf.Max(topGap, reserve);
            }
            if (Box.OneStop) topGap = 0f;
            var stops = SheetStopRule.Compute(available, peek, _halfMaxRatio, topGap);
            Motion.SetStops(Box.OneStop ? new SheetStopRule.Stops(stops.Peek, stops.Full, stops.Full) : stops);
            float stackTop = float.IsNaN(Stack.Scroll.layout.yMin) ? 0f : Stack.Scroll.layout.yMin;
            float landing = Slots.TopView != null && !float.IsNaN(Slots.Top.layout.yMax) ? Slots.Top.layout.yMax - stackTop : peek;
            if (!float.IsNaN(ChromeBand.layout.yMax)) landing = Mathf.Max(landing, ChromeBand.layout.yMax - stackTop);
            Stack.SetInsets(peek, landing);
            float hero = HeroWithPiece(HeroMost);
            float barClear = HeroPiece == null && NavBarRule.ClearsHeroFoot(_context?.Settings?.navigation) ? _barClear : 0f;
            KeepReadingPlace(hero);
            Stack.HeaderView?.SetHeroLayout(hero, HeroRule.WordsBottom(hero, HeroRule.VisibleAt(Stops, Stop), barClear), Stack.TopInset);
            if (IsOpen && !Drag.IsDragging) Motion.ApplyHeight(Stops.HeightOf(Stop));
            Chrome?.Apply();
            UpdateBarOverHero();
        }

        private void KeepReadingPlace(float hero)
        {
            var header = Stack.HeaderView;
            bool stopChanged = _heroStop != Stop;
            _heroStop = Stop;
            if (header == null) return;
            float was = header.HeroHeight;
            bool change = stopChanged && !float.IsNaN(was) && !float.IsNaN(hero) && Mathf.Abs(hero - was) > HeroRule.Tolerance;
            float scrolled = Stack.Scroll.scrollOffset.y;
            bool atTop = float.IsNaN(scrolled) || scrolled <= HeroRule.Tolerance;
            header.HeroEases = change && atTop;
            if (change && !atTop) Stack.Scroll.scrollOffset = new Vector2(Stack.Scroll.scrollOffset.x, Mathf.Max(0f, scrolled + hero - was));
        }

        internal void PlaceBox()
        {
            var parent = Layer.parent;
            if (parent == null) return;
            float w = parent.layout.width, h = parent.layout.height;
            if (float.IsNaN(w) || w <= 0f) return;
            var insets = SafeAreaHelper.PanelInsets(Layer);
            var box = CardBoxRule.Of(ThemeController.Format?.Format, w - insets.Left - insets.Right, h);
            Offset(Layer.style.top, new StyleLength(insets.Top), v => Layer.style.top = v);
            Offset(Layer.style.bottom, new StyleLength(insets.Bottom), v => Layer.style.bottom = v);
            if (box.Kind == CardBoxRule.Kind.Bottom)
            {
                Offset(Layer.style.left, new StyleLength(insets.Left), v => Layer.style.left = v);
                Offset(Layer.style.right, new StyleLength(insets.Right), v => Layer.style.right = v);
                Offset(Layer.style.width, new StyleLength(StyleKeyword.Null), v => Layer.style.width = v);
            }
            else
            {
                Offset(Layer.style.left, new StyleLength(insets.Left + box.Left), v => Layer.style.left = v);
                Offset(Layer.style.right, new StyleLength(StyleKeyword.Auto), v => Layer.style.right = v);
                Offset(Layer.style.width, new StyleLength(box.Width), v => Layer.style.width = v);
            }
            Root.EnableInClassList(SideClass, box.Kind == CardBoxRule.Kind.Side);
            Root.EnableInClassList(ColumnClass, box.Kind == CardBoxRule.Kind.Column);
            Root.EnableInClassList(CompactClass, box.Compact);
            bool changed = box.Kind != Box.Kind || !Mathf.Approximately(box.Width, Box.Width) || !Mathf.Approximately(box.HeroMax, Box.HeroMax);
            Box = box;
            if (!changed) return;
            if (IsOpen && CardBoxRule.StopFor(box, Stop) != Stop) SetStop(Stop);
            RecomputeStops();
        }

        private BlockStackBuilder.Entry? EntryOf(string blockKey)
        {
            if (_entries == null || string.IsNullOrEmpty(blockKey)) return null;
            foreach (var e in _entries) if (e.Instance?.key == blockKey) return e;
            return null;
        }

        private static void Offset(StyleLength now, StyleLength value, Action<StyleLength> set)
        {
            if (now.keyword == value.keyword && (value.keyword != StyleKeyword.Undefined || Mathf.Approximately(now.value.value, value.value.value))) return;
            set(value);
        }

        private void OnCustomStyle(CustomStyleResolvedEvent evt)
        {
            if (evt.customStyle.TryGetValue(HeroMinProperty, out float heroMin) && !Mathf.Approximately(heroMin, _heroMin))
            {
                _heroMin = heroMin;
                RecomputeStops();
            }
            if (evt.customStyle.TryGetValue(HeroPieceFullProperty, out float pieceFull) && !Mathf.Approximately(pieceFull, _heroPieceFull))
            {
                _heroPieceFull = pieceFull;
                RecomputeStops();
            }
            if (!Drag.IsDragging) Nav.Duration = HeightTransitionSeconds();
            if (evt.customStyle.TryGetValue(BarHeroMarginProperty, out float margin)) _barHeroMargin = margin;
            if (evt.customStyle.TryGetValue(BarClearProperty, out float clear) && !Mathf.Approximately(clear, _barClear))
            {
                _barClear = clear;
                RecomputeStops();
            }
            if (evt.customStyle.TryGetValue(TopGapProperty, out float gap) && !Mathf.Approximately(gap, _topGap))
            {
                _topGap = gap;
                RecomputeStops();
            }
        }

        private float HeightTransitionSeconds()
        {
            foreach (var duration in Root.resolvedStyle.transitionDuration)
                return duration.unit == TimeUnit.Millisecond ? duration.value / 1000f : duration.value;
            return 0f;
        }
    
        public float ButtonsFoot()
        {
            float foot = CloseButton.layout.yMax;
            if (float.IsNaN(foot) || foot <= 0f) return float.NaN;
            if (Flow != null && Flow.Shown)
                foreach (var e in new VisualElement[] { Flow.Root, Flow.Where, Flow.Down, Flow.Back, Flow.Path })
                    if (e.resolvedStyle.display == DisplayStyle.Flex && e.panel != null && !float.IsNaN(e.worldBound.yMax))
                        foot = Mathf.Max(foot, Root.WorldToLocal(e.worldBound.max).y);
            return foot;
        }

        private float _barAlpha = 1f, _barUnder, _barRamp;

        private void PlaceTopStrip()
        {
            if (ThemeController.TryResolverFor(TopShade, out var theme))
            {
                if (!theme.TryNumber("--ts-topbar-alpha", out _barAlpha)) _barAlpha = 1f;
                if (!theme.TryPixels("--ts-topbar-under", out _barUnder)) _barUnder = 0f;
                if (!theme.TryPixels("--ts-topbar-fade", out _barRamp)) _barRamp = 0f;
            }
            float height = TopBarRule.SolidTo(ButtonsFoot(), _barUnder);
            if (height <= 0f) return;
            if (Mathf.Abs(TopShade.resolvedStyle.height - height) > 0.01f) TopShade.style.height = height;
            if (!CardTokenColours.TryResolve(TopShade, CardColourToken, out Color card))
            {
                TopFade.Options = new FadeOptions(null);
                return;
            }
            if (_topBandGlass)
            {
                ChromeBand.style.height = StyleKeyword.Null;
                TopFade.Options = new FadeOptions(null);
                return;
            }
            float band = height + _barRamp;
            if (Mathf.Abs(ChromeBand.resolvedStyle.height - band) > 0.01f) ChromeBand.style.height = band;
            TopFade.Options = new FadeOptions(TopBarRule.Page(card, _barAlpha, height, _barRamp));
        }
}
}
