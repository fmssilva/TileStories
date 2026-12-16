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
    // asks the same. The sheet's HEIGHT is its state (the ScrollView's viewport is exactly what is visible), held by the App tab's
    // sheet engine (SheetMotion, one sheet) on the card's own surface, animated by a USS transition. Plain C#: built into the parent
    // it is handed; PoiCard.uss styles it.
    public sealed class PoiCardSheetView : IBlockHost
    {
        // Full-area layer the sheet sits at the bottom of (its height is what the stops divide)
        public VisualElement Layer { get; }
        public VisualElement Root { get; }
        public VisualElement Handle { get; }
        // The top bar's solid reach (AT-65, TopBarRule.SolidTo): the buttons' foot + --ts-topbar-under; no paint (over the picture no band)
        public VisualElement TopShade { get; }
        // The band behind the chrome row once the hero is read, as the card's Top Band says (v6: Fade -- the sheet's colour fading out, no
        // edge -- or Glass -- a dense band with a hairline at its foot); gone over the hero's picture
        public VisualElement ChromeBand { get; }
        public const string ChromeBandGlassClass = "poi-card__chrome-band--glass";
        // Top Band Fade past the hero = the top bar's Page surface (AT-65, TopBarRule.Page): the card's colour at --ts-topbar-alpha to the
        // solid reach, then --ts-topbar-fade to nothing; no stops under Glass (the band is the glass)
        public FadePainter TopFade { get; } = new(new FadeOptions(null));
        public const string TopBandGlassClass = "poi-card--band-glass";
        // The card's own colour (the sheet's glass) the strip and the cut paint
        public const string CardColourToken = "--ts-glass-sheet";
        private bool _topBandGlass;
        public Button CloseButton { get; }
        // The X: the top bar's left slot, the App tab's Icon button (AT-65); its icon
        public VisualElement CloseGlyph => CloseButton.Q(className: "ts-icon");
        // The card's flow controls in the header (WP-110): the Screen | Wall toggle and the chevron Down (the host shows them)
        public CardFlowHeader Flow { get; }
        public BlockStackView Stack { get; }
        // Moving inside the card (_3.2 step 3): jumps and the scroll-spy over the card's navigation model, rebuilt on every Show and reveal
        public NavController Nav { get; }
        // The bottom area (_3.2 step 7a): the sticky CTA footer and, under it, the bottom navigation slot -- one part of the chrome, shown,
        // slid away and given way TOGETHER (CardChromeRule), so it is one element the chrome hides
        public VisualElement BottomArea { get; }
        // The navigation slots (_3.2 steps 5a, 7a, 10): the top strip between the header and the stack, the bottom slot under the footer, the
        // edge host over the stack viewport's right edge, and the element each one shows
        public NavSlots Slots { get; }
        // What of the chrome -- the top strip, the bottom area -- shows now (_3.2 step 5b, CardChromeRule)
        public CardChromeView Chrome { get; }
        // How the card arranges its blocks (_3.2 step 13, CardLayoutRule): the accordion's one-at-a-time rows, the tabs' shown section; the
        // controller asks it before every jump
        public CardLayoutView Layout { get; }
        // The pages layout's sideways turn (_3.2 step 14): the next page's peek, the slide with the finger, the turn
        public CardPagerView Pager { get; }
        // The full-screen view over the card (a gallery's lightbox), above the sheet in the same layer
        public TakeoverView Takeover { get; }
        // Any block of the card in that full view (_3.2 step 12): a second view of its kind, while the card's own stays bound
        public BlockFullView FullView { get; }
        // What is open over the card -- the wall's Menu on a scrim, a bar's More or kinds list -- and when it closes (_3.2 step 8): a layer
        // between the sheet and the full view
        public CardMenuOverlay Overlay { get; }
        // The header's menu button (_3.2 step 8): beside the language chip, drawn only while the card has a Menu element; opens it
        public Button MenuButton { get; }
        // The row just above the sheet's top-right edge at every stop (_3.2 step 9): the placed-model chip and the Floating Button element;
        // a layer between the sheet and the menu layer
        public FloatingSlot Floating { get; }
        // The sheet's height, stops and drag: the App tab's sheet engine (one sheet, MD-311) on this card's own surface; its stops stay the
        // card's (free height off): the grab strip, the header and the top strip drag it, the release snaps or closes
        public SheetMotion Motion { get; }
        public SheetDrag Drag => Motion.Drag;
        public const string DraggingClass = "poi-card--dragging";
        // A vertical drag on the top navigation strip moves the sheet like one on the header (its sideways drags are the strip's own)
        private readonly SwipeGrab _stripDrag;
        private float _stripDragStartY;
        // The floating Guide button at the sheet's bottom left where the card shows no bar (DC-44, CardFlowRule.GuideFloats)
        public CardGuideButton Guide { get; }
        // The host's say whether the floating Guide may show at all (4.6 > The Guide button on a Half card: Floating | Hidden; DC-50)
        public Func<bool> GuideButtonOn { get; set; }
        // The guide's own control stands at the card's foot (the guide's Mini while it shows, DC-85): the floating Guide steps aside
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
        // What opens in the full view (a block among its siblings, a lightbox) and what reopens over a same-point rebind
        public CardFullViewOpener FullViewOpener { get; }
        // The card's pages on the app's path (its line, the full view's lines, what returns)
        public CardPath Path { get; }

        // A page over the blocks (U-MD4b: Media's gallery, mounted by AppShell; the card never builds it, MD-571): under the floating
        // chrome, the stack out of sight while it shows (ShowPage)
        public VisualElement PageSlot { get; }
        public const string PageSlotClass = "poi-card__page-slot";
        public bool PageShown => PageSlot.style.display != DisplayStyle.None;
        // A tap on a bar group: true = a page took it (Media's gallery for the Media family), the jump skipped
        public Func<NavBarRule.Entry, bool> GroupTapped { get; set; }

        // The card's compact strip over a page (MD-677, md-01): the page's family's section Start tile row -- the same painter, its
        // colours, whole (not its Reveal) -- first in the slot, flush under the buttons (the solid reach less --ts-topbar-under; the band's
        // cut, made for blocks entering under it, steps aside: md-01, the strip is the head's edge); none when that section starts with
        // no tile row
        public VisualElement PageStrip { get; }
        private readonly TileRowPainter _pageStrip = new(new TileRowOptions());

        // A page over the wall (MD-226; the App tab's page form, any page's): the card's head on top and its bar at the foot stay, the
        // ground between them clear (the wall seen), the slot standing between them for the page's dock (no paper, no compact strip:
        // MD-677 is the screen's); the head's disc shows the screen's glyph (MD-278). Its disc's tap: Flow.WhereIntercept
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

        // The slot's room: over the blocks from the card's top (content under the head); over the wall from the head's foot to the bar's top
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

        // The foot piece (WP-123): one element a client lays over the card's foot -- the guide's strip while the guide speaks -- above the
        // section bar while it shows; the stack scrolls under it and keeps room to reach its end
        public VisualElement FootPiece { get; private set; }
        public const string FootPieceClass = "poi-card__foot-piece";
        // LY-28: with a piece after the hero (the guide's panel) the foot piece stands in its place -- in the stack right under the hero,
        // the panel gone for as long -- and the page goes on under it; with none it lies over the foot
        public bool FootPieceInSlot => FootPiece != null && FootPiece.parent == Stack.Scroll.contentContainer;
        public bool FootPieceShown => FootPiece != null && (FootPiece.parent == Root || FootPieceInSlot) && FootPiece.resolvedStyle.display != DisplayStyle.None && IsOpen;
        private float FootPieceRoom => FootPieceShown && !FootPieceInSlot && !float.IsNaN(FootPiece.layout.height) ? FootPiece.layout.height + FootPiece.resolvedStyle.marginBottom : 0f;
        // The piece standing right after the hero now
        private VisualElement SlotPiece => FootPieceInSlot ? FootPiece : HeroPiece;

        // Raised when the visitor closes the card (the X, or a drag / swipe below peek)
        public event Action CloseRequested;

        // Raised when the sheet comes to rest at another stop (Dismissed when it closes)
        public event Action<SheetStopRule.Stop> StopChanged;

        public SheetStopRule.Stop Stop => Motion.Stop;
        // The card's box in the screen's format (LY-08..12, CardBoxRule): the layer is that box, so the sheet, the guide's strip and options
        // and the menus all stay inside it
        public CardBoxRule.Box Box { get; private set; } = CardBoxRule.Of(null, 0f, 0f);
        public const string SideClass = "poi-card--side", ColumnClass = "poi-card--column", CompactClass = "poi-card--compact";
        // The room a tablet held up keeps above the card's Full stop for the top row (LY-18; the main screen hands it in, pt from the top)
        public Func<float> TopReserve { get; set; }
        public SheetStopRule.Stops Stops => Motion.Stops;
        // IBlockHost: the full stop's height (what a preview's cap is a share of)
        public float FullHeight => Stops.Full;
        public bool IsOpen => Stop != SheetStopRule.Stop.Dismissed;

        // The dock's read of a block of the shown card (MD-191, 194, 399): its height in cm and whether it may go on the wall, by CardDockRule
        // over the card's running data (a live 4.3 or 3.3.6 edit rebinds the card and is read at once). The card on the screen keeps its own
        // stops; the Sheet page's disc and the world's dock read these. -1 / false for a block the card does not show
        public float DockCmOf(string blockKey) => EntryOf(blockKey) is { } e ? CardDockRule.CmOf(_context?.Settings, e.Instance, e.Definition?.Family) : -1f;
        public bool MayGoOnWall(string blockKey) => EntryOf(blockKey) is { } e && CardDockRule.OnWall(e.Instance, e.Definition?.Family);
        // The same for a family's page (a page over the wall): its first block's, else the family's
        public float DockCmOfFamily(string family) => FirstBlockOf(family) is { Length: > 0 } key ? DockCmOf(key) : CardDockRule.CmOf(_context?.Settings, null, family);
        public bool MayGoOnWallFamily(string family) => FirstBlockOf(family) is { Length: > 0 } key ? MayGoOnWall(key) : CardDockRule.OnWall(null, family);

        private string FirstBlockOf(string family)
        {
            if (_entries != null)
                foreach (var e in _entries) if (e.Definition?.Family == family) return e.Instance?.key ?? "";
            return "";
        }
        // The height the sheet is set to (it animates there); a drag writes it directly
        public float TargetHeight => Motion.TargetHeight;

        private static readonly CustomStyleProperty<float> TopGapProperty = new("--ts-sheet-top-gap");
        private static readonly CustomStyleProperty<float> HeroMinProperty = new("--ts-hero-min-height");
        private static readonly CustomStyleProperty<float> HeroPieceFullProperty = new("--ts-hero-piece-full");
        private static readonly CustomStyleProperty<float> BarClearProperty = new("--ts-navbar-clear");
        private static readonly CustomStyleProperty<float> BarHeroMarginProperty = new("--ts-navbar-hero-margin");
        private readonly BlockRegistry _registry;
        // The shown card's stack entries: what its navigation model is rebuilt from when a waiting block is revealed
        private IReadOnlyList<BlockStackBuilder.Entry> _entries;
        private float _topGap;
        // --ts-hero-min-height: the hero is never shorter than this, whatever the stops (HeroRule.Height)
        private float _heroMin;
        // --ts-hero-piece-full: at Full, the hero with a piece after it is this share of the Full sheet (HeroRule.Height, DC-324)
        private float _heroPieceFull = float.NaN;
        // The stop the hero's height was last laid out for: a change of stop eases it (at the top) or keeps the scroll (scrolled)
        private SheetStopRule.Stop _heroStop = SheetStopRule.Stop.Dismissed;
        // --ts-navbar-clear: what a Navigation Bar floating at the bottom from the start takes off the hero's foot (its words rise above it);
        // --ts-navbar-hero-margin: how far the hero must reach past the bar for the bar to lie on the picture (NavBarRule.OverHero)
        private float _barClear;
        private float _barHeroMargin;
        private float _halfMaxRatio = CardContainerSettings.HalfMaxRatioMax;
        // The shown card's Full Height (CardOptions.FullHeights): whether the Full stop leaves the camera strip (_topGap) above it
        private string _fullHeight = CardOptions.FullHeightTop;

        // The shown card's media source and texts: what the full-screen view loads through and words its way back with
        private BlockBindContext _context;
        internal BlockBindContext Context => _context;

        // The card answers Back (its wall's Back Button is not None): the app's router asks before walking the card's lines
        public bool BackStepsDown => NavBackRule.StepsDown(_context?.Settings?.navigation);

        // `navElements`: the navigation elements the slots can show (null = NavElementRegistry.Shared, the app's)
        public PoiCardSheetView(VisualElement parent, BlockRegistry registry, IEnumerable<StyleSheet> styleSheets, NavElementRegistry navElements = null)
        {
            Layer = new VisualElement { name = "poi-card-layer", pickingMode = PickingMode.Ignore };
            Layer.AddToClassList("poi-card-layer");
            foreach (var sheet in styleSheets)
                if (sheet != null) Layer.styleSheets.Add(sheet);

            // - the token classes sit on the sheet itself, so its own custom style carries the card's own --ts-* tokens (CardTokens.uss: the
            //   numbers C# reads here); the theme's colours and scales are inherited from the app root (ThemeController)
            Root = new VisualElement { name = "poi-card" };
            Root.AddToClassList("ts-card");
            Root.AddToClassList("ts-theme-default");
            Root.AddToClassList("poi-card");
            Motion = new SheetMotion(Root, DraggingClass) { Available = () => Layer.layout.height };

            // - WP-112: no grabber bar; the strip stays a clear finger-sized drag target at the top
            Handle = new VisualElement { name = "poi-card-handle" };
            Handle.AddToClassList("poi-card__handle");
            Root.Add(Handle);
            TopShade = new VisualElement { name = "poi-card-top-shade", pickingMode = PickingMode.Ignore };
            TopShade.AddToClassList("poi-card__top-shade");
            TopShade.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= PlaceTopStrip; ThemeController.ModeChanged += PlaceTopStrip; });
            TopShade.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= PlaceTopStrip);
            TopShade.RegisterCallback<CustomStyleResolvedEvent>(_ => PlaceTopStrip());
            Root.Add(TopShade);
            // - after the hero the chrome row sits on ONE dense glass band (no block text through it); over the picture it is clear
            ChromeBand = new VisualElement { name = "poi-card-chrome-band", pickingMode = PickingMode.Ignore };
            ChromeBand.AddToClassList("poi-card__chrome-band");
            ChromeBand.AddManipulator(TopFade);
            // - the band's height is where a jump lands (RecomputeStops): a band laid out or resized moves the landing with it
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
            // - the card is read once the shown part is at its end AND every section the layout set aside was read to its end before
            Stack.Reading = () => Layout.Reading(Nav.HasViewed);
            Stack.Revealed += BindNav;
            // - the footer moves into the bottom area, which takes its place under the stack: the footer first (the CTA nearest the
            //   content), the bottom slot after it (NavSlots)
            BottomArea = new VisualElement { name = "poi-card-bottom" };
            BottomArea.AddToClassList("poi-card__bottom");
            Root.Insert(Root.IndexOf(Stack.Footer), BottomArea);
            BottomArea.Add(Stack.Footer);
            // - the floating slot is a layer of its own (the sheet clips what it holds)
            Floating = new FloatingSlot(this);
            Slots = new NavSlots(Root, Stack.Scroll, BottomArea, navElements ?? NavElementRegistry.Shared);
            // - an open section's Start begins its Reveal once it clears a Navigation Bar floating at the stack's foot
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

            // - the premium target's chrome (_3.3 S4 third round, v5): the X at the left, a small glass DISC with a thin mark inside a whole
            //   touch target (the button); no words: the name (tooltip) comes from CardStrings. No settings here (WP-113: the gear by the search)
            CloseButton = new TsIconButton("close", "glass", "s", RequestClose) { name = "poi-card-close" };
            CloseButton.AddToClassList("poi-card__close");
            CloseButton.AddToClassList(TsPanelBar.SlotClass);
            CloseButton.RegisterCallback<GeometryChangedEvent>(_ => PlaceTopStrip());
            Root.RegisterCallback<GeometryChangedEvent>(_ => PlaceTopStrip());
            Root.Add(CloseButton);

            // - the card's flow controls on the X's row (WP-110, WP-112): shown only while the host runs the flow
            Flow = new CardFlowHeader(Root, CloseButton);

            // - no glyph text: three bars drawn by the icon set; its name (tooltip) comes from CardStrings
            MenuButton = new Button(() => Overlay.OpenMenu()) { name = "poi-card-menu-button" };
            MenuButton.AddToClassList("poi-card__menu-button");
            var menuIcon = CardIcons.Create();
            CardIcons.SetKey(menuIcon, CardIcons.Menu);
            MenuButton.Add(menuIcon);
            Root.Add(MenuButton);
            // - the chrome FLOATS over the stack (_3.3 S4a review): the shade, the grab row, the bar and the top strip are out of the flow
            //   (PoiCard.uss) and drawn over the scroll, the round buttons over them -- so the stack starts at the sheet's top, the hero's
            //   picture runs up behind the bars and nothing jumps when the strip comes
            foreach (var floating in new[] { TopShade, ChromeBand, Handle, Stack.HeaderSlot, Slots.Top, CloseButton, MenuButton, Flow.Root })
                floating.BringToFront();

            Layer.Add(Root);
            // - the floating Guide's own layer right after the sheet: drawn over all of it, never clipped by it, taking none of its room;
            //   under the floating slot, an open menu and the full view (added after it)
            Guide = new CardGuideButton();
            Layer.Add(Guide.Layer);
            Takeover = new TakeoverView(Layer);
            FullView = new BlockFullView(Takeover, Stack.Views);
            FullViewOpener = new CardFullViewOpener(this, registry);
            Path = new CardPath(this);
            Takeover.PathRouter = () => Path.Router;
            Takeover.CloseAllRequested += RequestClose;
            // - the head's path row and its ‹ read this card's router (none off the path: no line, Down stays)
            Flow.Path.Use(() => Path.Router);
            Flow.BackPressed += BackOnePage;
            Flow.ListAsked += OpenPathList;
            Flow.Path.Drawn += () => NameClose(Context?.Strings);
            Overlay = new CardMenuOverlay(this);
            // - over the sheet, under the menu layer (an open drawer covers it) and the full view
            Floating.InsertUnder(Overlay);
            parent.Add(Layer);

            // - the grabber and the header take the finger at touch-down; the top strip only once a move is clearly vertical (a tap still
            //   reaches a tab, a sideways drag the strip)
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
            // - the box follows the screen's format and size (a turn of the phone moves it)
            parent.RegisterCallback<GeometryChangedEvent>(_ => PlaceBox());
            Layer.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.FormatChanged -= PlaceBox; ThemeController.FormatChanged += PlaceBox; PlaceBox(); });
            Layer.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.FormatChanged -= PlaceBox);
            Root.RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyle);
            Layer.RegisterCallback<GeometryChangedEvent>(_ => RecomputeStops());
            Stack.HeaderSlot.RegisterCallback<GeometryChangedEvent>(_ => RecomputeStops());
            Slots.Top.RegisterCallback<GeometryChangedEvent>(_ => RecomputeStops());
            // - the Navigation Bar turns white on dark glass while it lies on the hero's picture: asked again on every scroll
            Stack.Scroll.verticalScroller.valueChanged += _ => UpdateBarOverHero();
            Root.RegisterCallback<GeometryChangedEvent>(_ => UpdateBarOverHero());
            Stack.Scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(_ => UpdateBarOverHero());
            // - the floating Guide comes when the head of the card's guide panel leaves the view (DC-44): asked again on every scroll
            Stack.Scroll.verticalScroller.valueChanged += _ => PlaceGuide();
            Stack.BarTitleChanged += () => Flow.TitleIn(Stack.BarShowsTitle);
            Slots.Bar.Intercept = key => key == CardNavBarSettings.GuideAction && FocusHeroPiece();
            Slots.Bar.GroupIntercept = entry => GroupTapped?.Invoke(entry) == true;
            Hide();
        }

        // Show these blocks. A closed sheet opens at `openStop`; an open one keeps its stop (a new selection
        // while the card is open rebinds in place).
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
            // - before the old card's full view closes: what of it stays over a rebind of the same point
            FullViewOpener.KeepAcrossRebind(context);
            // - and whatever was open over the old card closes
            Takeover.Close();
            Overlay.Close();
            context.Overlay = Overlay;
            // - a nav block in the stack (the icon grid) draws from the controller once BindNav below has given it this card's model
            context.Nav = Nav;
            _context = context;
            _entries = entries;
            // - before the stack binds: a block that offers a jump reads where the card can scroll (a block waiting for Show After Reading
            //   is not there yet -- the same remembered reveal the stack hides it on)
            var state = context.State;
            string poiId = context.Poi?.id;
            context.JumpTargets = BlockRefRule.JumpTargets(entries, key => state?.Seen(poiId, key) ?? false);
            // - until BindNav below, the controller's model is the replaced card's: a nav block bound now waits for it
            Nav.Rebinding();
            // - tabs and pages bind only the section they show: the card's map, built from these entries with the reveal the stack starts
            //   from (the device's remembered one), says which blocks start set aside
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

        // Build the shown card's navigation model -- with the stack's own reveal predicate, so a block the stack hides is never a target --
        // and hand it to the controller (on Show: a POI switch, a live edit, a language switch; and on a reveal)
        private void BindNav()
        {
            if (_context == null || _entries == null) return;
            // - a reveal rebinds every element: a menu or list open over the old ones closes with them
            Overlay.Close();
            var model = CardNavModel.Build(_entries, _registry, _context.Settings, Stack.IsRevealed, PoiCardHost.Actions?.Invoke(),
                new ActionContext { Place = _context.Poi?.id ?? "", Host = "card" });
            // - the layout first: the controller's spy reads the section tabs shows
            Layout.Bind(model, _context);
            Pager.Bind(model, _context);
            Nav.Bind(model, _context);
            Slots.Bind(Nav.Model, Nav, _context);
            Floating.Refresh();
            ShowMenuButton();
            Chrome.Bind(_context.Settings?.navigation, _context.ReduceMotion);
            UpdateBarOverHero();
        }

        // Tell the Navigation Bar whether it lies on the hero's picture now (NavBarRule.OverHero, both in the panel's frame)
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

        // The piece right after the hero (the guide's panel on the card, DC-19, DC-40): given by the client (the app's main screen), so the
        // card never names the guide. `head` is the part whose being in view keeps the floating Guide away (DC-44); `focus` is what the
        // bar's Guide item does while the head is in view (DC-43); over the hero's foot, the piece rises over the picture's foot and the
        // hero's words make that room (PoiCard.uss .poi-card--piece-over-hero)
        public VisualElement HeroPiece { get; private set; }
        public const string HeroPieceClass = "poi-card__hero-piece", PieceOverHeroClass = "poi-card--piece-over-hero";
        // LY-28: the piece gives its place to the guide's strip while it shows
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
                // - a piece after the hero makes the hero what Half shows (HeroRule.Height), none gives it Full back
                if (had != (piece != null)) RecomputeStops();
            }
            PlaceHeroPiece();
            PlaceGuide();
        }

        // Keep the piece right after the hero (a time chip or a rebind inserts in front of it); the client calls it each frame it shows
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
            // - a phone held sideways: the hero follows the piece laid out (it gave way, or came back)
            if (Box.Compact && header != null && Mathf.Abs(HeroWithPiece(HeroMost) - header.HeroHeight) > 0.5f) RecomputeStops();
        }

        // A phone held sideways (the compact side sheet, LY-10): the most height the piece after the hero may take at rest, the hero at its
        // floor and the section bar in view (CardBoxRule.PieceRoom; NaN elsewhere: the piece is whole). The client fits its piece to it
        public float HeroPieceRoom => PieceBeside(out var at) ? CardBoxRule.PieceRoom(at.Foot, at.HeroTop, at.Least, at.PieceTop) : float.NaN;

        // The hero's most at these stops in this box, and with the piece after it on the compact side sheet (CardBoxRule.HeroBeside)
        private float HeroMost => CardBoxRule.Hero(Box, HeroRule.Height(Stops, _heroMin, HeroPiece != null, Stop, _heroPieceFull));

        private float HeroWithPiece(float most) =>
            PieceBeside(out var at) ? CardBoxRule.HeroBeside(most, at.HeroTop, at.PieceTop + SlotPiece.layout.height, at.Foot, at.Least) : most;

        // The gap kept above the section bar's raised discs (the App tab's space-2)
        public const float PieceBarGap = 8f;
        private float _barTopAtRest = float.NaN;

        // The compact side sheet's measures for its piece at rest (CardBoxRule.HeroBeside): the hero's top and where the piece must end
        // (PieceBarGap above the bar and its raised discs; the sheet's foot with no bar), from the sheet's top; the piece's top and the
        // least hero (its title right under the top row's buttons), from the hero's foot. All in one layout, so a hero set and not laid
        // out yet never counts twice. False when not that case or not laid out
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

        // The section bar's top at the sheet's foot with its raised discs (measured while it shows: the scroll hides it at times), else the
        // sheet's foot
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

        // Whether the piece's head is in the stack's view now (wholly hidden behind the top bars or below the sheet's foot, or a page over
        // the blocks, = out: the one Azu then stays on the bar's Guide, DC-192)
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

        // DC-43: the bar's Guide item with the piece's head in view focuses it (false: the item runs its action)
        public bool FocusHeroPiece() => HeroPieceHeadInView && _heroPieceFocus != null && _heroPieceFocus();

        // Lay `piece` over the card's foot (null takes it away)
        public void SetFootPiece(VisualElement piece)
        {
            if (FootPiece == piece) return;
            FootPiece?.RemoveFromClassList(FootPieceClass);
            FootPiece?.RemoveFromClassList(HeroPieceClass);
            FootPiece?.RemoveFromHierarchy();
            FootPiece = piece;
            PlaceFootPiece();
        }

        // The stop's room under the hero cannot hold the strip (a tablet or phone held up at Half): it keeps the foot, whole, until the stop changes
        private bool _slotNoFit;
        private SheetStopRule.Stop _slotStop;

        // The foot piece in the panel's place while there is a panel, over the foot otherwise (the panel may come after the piece)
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

        // The foot piece above the section bar while the bar is on the screen (at the sheet's foot otherwise), and the stack's room under
        // its last block; called by the client each frame it shows (the bar comes and goes with the scroll at Full, WP-132)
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
                // - the bar's raised discs count as its top (LY-28: the strip keeps its gap above them)
                float y = bar.Drawing.Row.worldBound.yMin + Mathf.Min(0f, bar.Drawing.BumpHeight) - Root.worldBound.yMin;
                if (!float.IsNaN(y) && y > 0f && y < height) barTop = y;
            }
            FootPiece.style.bottom = height - barTop;
            room.style.paddingBottom = FootPieceRoom + (height - barTop);
            PlaceGuide();
        }

        // Place the floating Guide button where no bar stands (Half; Full on a card with no bar), over the bottom area. CardChromeView
        // calls it with every decision of the chrome (a stop, a scroll, a part resized)
        internal void PlaceGuide()
        {
            float area = !BottomArea.ClassListContains(CardChromeView.BottomHiddenClass) && !float.IsNaN(BottomArea.layout.height) ? BottomArea.layout.height : 0f;
            bool barShown = Slots.BottomKey == NavBarView.ElementKey || Slots.TopKey == NavBarView.ElementKey;
            Guide.Apply(!FootPieceShown && !_guideHeld && Flow.Shown && (GuideButtonOn?.Invoke() ?? true) && CardFlowRule.GuideFloats(Stop, barShown, HeroPieceHeadInView), area);
        }

        // The header's menu button exists only while the card has a Menu element; its name is the menu's (CardStrings)
        private void ShowMenuButton()
        {
            bool shown = Slots.MenuView != null;
            MenuButton.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            MenuButton.tooltip = _context?.Strings?.Get(CardStrings.Keys.NavMenu) ?? "";
            Root.EnableInClassList("poi-card--has-menu", shown);
        }

        // Close: unbind every block (views go back to their pool) and collapse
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

        // A block asked to see the POI on the wall: lower the card to peek (the selection and its marker stay)
        public void ShowOnWall()
        {
            if (!IsOpen) return;
            // - the wall is what the visitor asked to see: a full view over the card would hide it (a block asking from the full view)
            Takeover.Close();
            SetStop(SheetStopRule.Stop.Peek);
        }

        // A block asked for the header at the peek: scroll to the top first (a peek over a scrolled stack shows a half-cut line of whatever
        // block was in view), then lower the card
        public void ShowHeaderAtPeek()
        {
            if (!IsOpen) return;
            // - a model placed from the full view stands in the room: the full view goes, or it would cover what was just placed
            Takeover.Close();
            Stack.Scroll.scrollOffset = Vector2.zero;
            SetStop(SheetStopRule.Stop.Peek);
        }

        // Where the visitor stands in the wall's frame, handed over by the card's owner (the scene's camera through the wall;
        // a gallery's fabricated place); null = none known
        public System.Func<Vector3?> Viewer { get; set; }

        // Hands a block's web link to the device (Application.OpenURL in the app; a test sets its own to see the call)
        public IUrlOpener UrlOpener { get; set; } = new ApplicationUrlOpener();

        // A block asked to open a web link: only an open card, only a link the rule accepts
        public void OpenUrl(string url)
        {
            if (IsOpen && WebLinkRule.IsOpenable(url)) UrlOpener?.Open(url.Trim());
        }

        // A block asked to open another POI of the wall: a page reached from this one on the app's path (NB-61), then through the one
        // selection bus, like a marker tap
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

        // A block asked to move the card to another of its blocks: the same jump every navigation element makes
        public void ScrollToBlock(string blockKey, string elementKey)
        {
            if (IsOpen) Nav.JumpToBlock(blockKey, elementKey);
        }

        // A system Back press (_3.2 section 4.5): undo the innermost thing NavBackRule names -- close the full view, close what is open over
        // the card, lower the sheet one stop, or close the card through CloseRequested, exactly as its X does. False when Back is left to
        // the app (Back Button = none, or no card open)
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

        // The card's own steps when the app's router walks Back (MD-548 with Q1): what NavBackRule names -- the full view (off the path
        // only), what is open over the card, an open row, Full → Half → Peek -- then the ROOT card closes as its X does (with its question
        // while the guide talks); a card further up the path leaves its close to the router (one line back). Back Button = none keeps the
        // key on the root card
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

        // A tap on empty camera space (CardTapOutside): what is open over the card closes first -- the dial's list, the radial's arc, a bar's
        // list, a menu -- the way a tap outside closes a popover and the order Back keeps; with nothing open the card closes, as its X does
        public void TapOutside()
        {
            if (Overlay.IsOpen) Overlay.Close();
            else RequestClose();
        }

        // Ask the card's owner to close it (the X, Back at peek, a tap outside, a drag pulled away): it decides, then calls Hide
        internal void RequestClose() => CloseRequested?.Invoke();

        // On the path ✕ is named for the base it returns to (NB-71: «Back to Home»); off it, the card's Close
        private void NameClose(CardStrings strings)
        {
            var crumb = Path.Router?.Crumb();
            CloseButton.tooltip = crumb != null && crumb.BaseKey != "" ? AppWords.Get("path_close_" + crumb.BaseKey) : strings?.Get(CardStrings.Keys.Close) ?? "";
        }

        // ‹ on the card (NB-69): one page back -- the page before on the path, never the card's own stop (Back's first steps, NB-85)
        private void BackOnePage()
        {
            var router = Path.Router;
            var rows = router?.List();
            if (rows != null && rows.Count >= 2) router.ReturnTo(rows[1].Address);
        }

        // «Your path history» under the card's head (its path row tapped, ‹ held): the strip turns Opaque with the panel
        public PathListView PathList { get; private set; }

        public void OpenPathList()
        {
            var router = Path.Router;
            if (router == null || !IsOpen) return;
            // - the list grows down from the head: the card rises to Full first, so its rows have the screen (the panel follows the head up)
            if (Stop == SheetStopRule.Stop.Half) SetStop(SheetStopRule.Stop.Full);
            PathList = PathListView.Open(Flow.Root, TopShade, router, Context?.Media) ?? PathList;
        }

        // A block asked for the full-screen view: its pages are named `name`
        public void OpenTakeover(string name, int pageCount, int startPage, TakeoverPageDrawer drawPage) =>
            FullViewOpener.OpenTakeover(name, pageCount, startPage, drawPage);

        // A block asked for its full view (an open compact row's button): it opens among its siblings (CardFullViewOpener)
        public void OpenFullView(string blockKey) => FullViewOpener.OpenFullView(blockKey);

        // Rest at `stop` (Dismissed hides)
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
            // - the bar carries the title at Peek, the hero at the top of Half and Full
            Stack.UpdateBarTitle();
            Chrome?.Apply();
            Floating?.Refresh();
            UpdateBarOverHero();
            StopChanged?.Invoke(stop);
        }

        // The stops for the layer's current height and the header's current size; re-applies the rest height
        public void RecomputeStops()
        {
            float available = Layer.layout.height;
            if (float.IsNaN(available) || available <= 0f) return;
            // - the peek stop is the bar: the header slot's own row, which never changes size, so nothing the card scrolls or shows can move
            //   it. Measured on the SLOT's layout in the sheet's frame -- the slot is never re-parented, while the bound header view is
            //   re-attached by every rebind and reads a stale world rect until the next layout pass (Show measures right after the bind)
            var slot = Stack.HeaderSlot;
            float peek = float.IsNaN(slot.layout.yMax) ? 0f : slot.layout.yMax + slot.resolvedStyle.marginBottom;
            float topGap = CardSheetOptions.FullTopGap(_fullHeight, _topGap);
            if (Box.Kind == CardBoxRule.Kind.Column && TopReserve != null)
            {
                float reserve = TopReserve();
                if (!float.IsNaN(reserve)) topGap = Mathf.Max(topGap, reserve);
            }
            // - held sideways: the side sheet at full height, one stop (Half is Full)
            if (Box.OneStop) topGap = 0f;
            var stops = SheetStopRule.Compute(available, peek, _halfMaxRatio, topGap);
            Motion.SetStops(Box.OneStop ? new SheetStopRule.Stops(stops.Peek, stops.Full, stops.Full) : stops);
            // - the hero fills Full's view under the bar, its words at its foot: it follows the stops, never feeds them
            // - the content starts under the floating bars; a jump lands a block under the bars, the strip AND the Top Band's whole fade (_3.3
            //   P3a review e: a section's Start lands whole, never dissolved in the band) -- each foot measured from the stack's own top (the
            //   landing is an offset in the stack's view, and the stack does not start at the sheet's y 0)
            float stackTop = float.IsNaN(Stack.Scroll.layout.yMin) ? 0f : Stack.Scroll.layout.yMin;
            float landing = Slots.TopView != null && !float.IsNaN(Slots.Top.layout.yMax) ? Slots.Top.layout.yMax - stackTop : peek;
            if (!float.IsNaN(ChromeBand.layout.yMax)) landing = Mathf.Max(landing, ChromeBand.layout.yMax - stackTop);
            Stack.SetInsets(peek, landing);
            // - a phone held sideways with a piece after the hero: the hero gives way to it, so hero, piece and section bar fit at rest
            float hero = HeroWithPiece(HeroMost);
            // - the words at the foot of what the visitor SEES at this stop (v6), above a Navigation Bar floating at the bottom from the start
            //   (a piece after the hero stands at its foot instead: it clears nothing more, its own room is --ts-hero-piece-room)
            float barClear = HeroPiece == null && NavBarRule.ClearsHeroFoot(_context?.Settings?.navigation) ? _barClear : 0f;
            KeepReadingPlace(hero);
            Stack.HeaderView?.SetHeroLayout(hero, HeroRule.WordsBottom(hero, HeroRule.VisibleAt(Stops, Stop), barClear), Stack.TopInset);
            if (IsOpen && !Drag.IsDragging) Motion.ApplyHeight(Stops.HeightOf(Stop));
            // - the chrome's room is the stop's height: new stops can give it room, or take it
            Chrome?.Apply();
            UpdateBarOverHero();
        }

        // A new stop changes the hero's height (HeroRule.Height, DC-325): at the top of the card it eases with the sheet (--ts-duration);
        // scrolled, it changes at once and the scroll moves with it, so what the visitor reads stays where it was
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

        // The layer as the card's box in the screen's format (CardBoxRule): across, a centred column or a side sheet; its classes on the sheet
        // (its offsets keep the device's safe area too: the side sheet's right and the column's own left come on top of the insets)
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
            // - a turn to one stop: Half becomes Full
            if (IsOpen && CardBoxRule.StopFor(box, Stop) != Stop) SetStop(Stop);
            RecomputeStops();
        }

        // A style length written only when it changes (a write inside GeometryChanged would loop)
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
            // - the card's tokens are declared on this root (.ts-card): the hero's minimum height is read here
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
            // - a jump glides as long as the sheet takes to rise: both are --ts-duration (never read mid-drag, where the drag class zeroes it)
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

        // The sheet's height transition (PoiCard.uss: transition-duration var(--ts-duration)), in seconds. Read from the resolved style:
        // Unity has no time-typed custom style property, so --ts-duration itself cannot be read as a number
        private float HeightTransitionSeconds()
        {
            foreach (var duration in Root.resolvedStyle.transitionDuration)
                return duration.unit == TimeUnit.Millisecond ? duration.value / 1000f : duration.value;
            return 0f;
        }
    
        // The Top Band's fade in the theme's colour for the mode shown, its solid line and its foot (none under Glass: the band is the glass)
        // The lowest point of the top row (the X and the head beside it: its disc, ⌄/‹, the path's capsule), in the sheet's space; NaN before
        // the row is laid out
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

        // The strip and the cut (LY2-38, LY2-32): sized from the buttons' foot, painted in the card's colour for the mode shown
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
