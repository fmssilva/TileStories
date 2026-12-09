using System;
using System.Collections.Generic;
using System.Linq;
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
    // asks the same. The sheet's HEIGHT is its state (the ScrollView's viewport is exactly what is visible),
    // animated by a USS transition. Plain C#: built into the parent it is handed; PoiCard.uss styles it.
    public sealed class PoiCardSheetView : IBlockHost
    {
        // Full-area layer the sheet sits at the bottom of (its height is what the stops divide)
        public VisualElement Layer { get; }
        public VisualElement Root { get; }
        public VisualElement Handle { get; }
        // The soft fade behind the bars while they float over the hero's picture
        public VisualElement TopShade { get; }
        // The band behind the chrome row once the hero is read, as the card's Top Band says (v6: Fade -- the sheet's colour fading out, no
        // edge -- or Glass -- a dense band with a hairline at its foot); gone over the hero's picture
        public VisualElement ChromeBand { get; }
        public const string ChromeBandGlassClass = "poi-card__chrome-band--glass";
        // Top Band Fade (_3.3 P2 review (b), the Look Kit's Fade): the sheet's own colour (--ts-top-fade), solid through the chrome row's foot
        // (--ts-top-fade-solid), then fading to nothing at the band's foot (--ts-top-fade-height); no stops under Glass
        public FadePainter TopFade { get; } = new(new FadeOptions(null));
        public const float TopFadeSolidAlpha = 0.99f;
        private static readonly CustomStyleProperty<float> TopFadeSolidToken = new("--ts-top-fade-solid");
        private bool _topBandGlass;
        public Button CloseButton { get; }
        // The X drawn on it (CardIcons.Shape.Close, in its glass disc, coloured by USS)
        public CardIcons.VectorGlyph CloseGlyph { get; }
        // The card's flow controls in the header (WP-110): the Screen | Wall toggle and the chevron Down (the host shows them)
        public CardFlowHeader Flow { get; }
        // The chrome marks' classes (PoiCard.uss): the 36 pt glass disc and the thin mark in it
        public const string MarkDiscClass = "poi-card__mark-disc";
        public const string MarkClass = "poi-card__mark";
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
        // The vertical drag on the grab strip, the header and the top strip: the height follows the finger, the release snaps or closes
        public SheetDrag Drag { get; }
        // The "Show me where it is" button at the sheet's bottom right (_3.3 P3d, LocateFabRule): placed with the chrome (PlaceLocate)
        public LocateFabView Locate { get; }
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
                // - the guide's Mini stands where the bar was: the bar goes with its raised, lit Guide item (it peeked above the Mini as an arc)
                if (Slots.Bar?.Root != null) Slots.Bar.Root.style.visibility = value ? Visibility.Hidden : StyleKeyword.Null;
                PlaceLocate();
            }
        }
        private bool _guideHeld;
        // What opens in the full view (a block among its siblings, a lightbox) and what reopens over a same-point rebind
        public CardFullViewOpener FullViewOpener { get; }

        // The foot piece (WP-123): one element a client lays over the card's foot -- the guide's strip while the guide speaks -- above the
        // section bar while it shows; the stack scrolls under it and keeps room to reach its end; the Locate Button gives it the foot
        public VisualElement FootPiece { get; private set; }
        public const string FootPieceClass = "poi-card__foot-piece";
        public bool FootPieceShown => FootPiece != null && FootPiece.parent == Root && FootPiece.resolvedStyle.display != DisplayStyle.None && IsOpen;
        private float FootPieceRoom => FootPieceShown && !float.IsNaN(FootPiece.layout.height) ? FootPiece.layout.height + FootPiece.resolvedStyle.marginBottom : 0f;

        // Raised when the visitor closes the card (the X, or a drag / swipe below peek)
        public event Action CloseRequested;

        // Raised when the sheet comes to rest at another stop (Dismissed when it closes)
        public event Action<SheetStopRule.Stop> StopChanged;

        public SheetStopRule.Stop Stop { get; private set; } = SheetStopRule.Stop.Dismissed;
        public SheetStopRule.Stops Stops { get; private set; }
        // IBlockHost: the full stop's height (what a preview's cap is a share of)
        public float FullHeight => Stops.Full;
        public bool IsOpen => Stop != SheetStopRule.Stop.Dismissed;
        // The height the sheet is set to (it animates there); a drag writes it directly
        public float TargetHeight { get; private set; }

        private static readonly CustomStyleProperty<float> TopGapProperty = new("--ts-sheet-top-gap");
        private static readonly CustomStyleProperty<float> HeroMinProperty = new("--ts-hero-min-height");
        private static readonly CustomStyleProperty<float> BarClearProperty = new("--ts-navbar-clear");
        private static readonly CustomStyleProperty<float> BarHeroMarginProperty = new("--ts-navbar-hero-margin");
        private readonly BlockRegistry _registry;
        // The shown card's stack entries: what its navigation model is rebuilt from when a waiting block is revealed
        private IReadOnlyList<BlockStackBuilder.Entry> _entries;
        private float _topGap;
        // --ts-hero-min-height: the hero is never shorter than this, whatever the stops (HeroRule.Height)
        private float _heroMin;
        // --ts-navbar-clear: what a Navigation Bar floating at the bottom from the start takes off the hero's foot (its words rise above it);
        // --ts-navbar-hero-margin: how far the hero must reach past the bar for the bar to lie on the picture (NavBarRule.OverHero)
        private float _barClear;
        private float _barHeroMargin;
        private float _halfMaxRatio = CardContainerSettings.HalfMaxRatioMax;
        // The point the Locate Button was last bound for (a new one shows its words again), and the hero words' ink its chip keeps clear of
        private string _locatePoiId;
        private readonly List<Ink> _heroInk = new();
        // The shown card's Full Height (CardOptions.FullHeights): whether the Full stop leaves the camera strip (_topGap) above it
        private string _fullHeight = CardOptions.FullHeightTop;

        // The shown card's media source and texts: what the full-screen view loads through and words its way back with
        private BlockBindContext _context;
        internal BlockBindContext Context => _context;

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

            // - WP-112: no grabber bar; the strip stays a clear finger-sized drag target at the top
            Handle = new VisualElement { name = "poi-card-handle" };
            Handle.AddToClassList("poi-card__handle");
            Root.Add(Handle);
            // - the top row's protection strip while it floats over the hero's picture (DC-96, TopStripRule): the sheet's paper at 36 % at
            //   the top fading to nothing at the buttons' foot (no finger: the stack under it still scrolls)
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
                PaintTopFade();
                RecomputeStops();
            });
            ChromeBand.RegisterCallback<AttachToPanelEvent>(_ => { ThemeController.ModeChanged -= PaintTopFade; ThemeController.ModeChanged += PaintTopFade; });
            ChromeBand.RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= PaintTopFade);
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

            // - the premium target's chrome (_3.3 S4 third round, v5): the X at the left, a small glass DISC with a thin mark inside a whole
            //   touch target (the button); no words: the name (tooltip) comes from CardStrings. No settings here (WP-113: the gear by the search)
            CloseButton = new Button(RequestClose) { name = "poi-card-close" };
            CloseButton.AddToClassList("poi-card__close");
            CloseGlyph = AddMark(CloseButton, CardIcons.Shape.Close);
            CloseButton.RegisterCallback<GeometryChangedEvent>(_ => PlaceTopStrip());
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
            Locate = new LocateFabView(ShowOnWall);
            // - the chip's room judged again once it is laid out (its words' width)
            Locate.Chip.RegisterCallback<GeometryChangedEvent>(_ => FitLocateLabel());
            // - the chrome FLOATS over the stack (_3.3 S4a review): the shade, the grab row, the bar and the top strip are out of the flow
            //   (PoiCard.uss) and drawn over the scroll, the round buttons over them -- so the stack starts at the sheet's top, the hero's
            //   picture runs up behind the bars and nothing jumps when the strip comes
            foreach (var floating in new[] { TopShade, ChromeBand, Handle, Stack.HeaderSlot, Slots.Top, CloseButton, MenuButton, Flow.Root })
                floating.BringToFront();

            Layer.Add(Root);
            // - the Locate Button's own layer right after the sheet: drawn over all of it, never clipped by it, taking none of its room;
            //   under the floating slot, an open menu and the full view (added after it)
            Layer.Add(Locate.Layer);
            Guide = new CardGuideButton();
            Layer.Add(Guide.Layer);
            Takeover = new TakeoverView(Layer);
            FullView = new BlockFullView(Takeover, Stack.Views);
            FullViewOpener = new CardFullViewOpener(this, registry);
            Overlay = new CardMenuOverlay(this);
            // - over the sheet, under the menu layer (an open drawer covers it) and the full view
            Floating.InsertUnder(Overlay);
            parent.Add(Layer);

            Drag = new SheetDrag(this);
            Root.RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyle);
            Layer.RegisterCallback<GeometryChangedEvent>(_ => RecomputeStops());
            Stack.HeaderSlot.RegisterCallback<GeometryChangedEvent>(_ => RecomputeStops());
            Slots.Top.RegisterCallback<GeometryChangedEvent>(_ => RecomputeStops());
            // - the Navigation Bar turns white on dark glass while it lies on the hero's picture: asked again on every scroll
            Stack.Scroll.verticalScroller.valueChanged += _ => UpdateBarOverHero();
            // - the visitor's first scroll of the card folds the Locate Button's words away (a scroll back to the top keeps them folded)
            Stack.Scroll.verticalScroller.valueChanged += offset => { if (offset > 1f) Locate.Scrolled(); };
            // - the pin's halo and its chip's room follow the hero under them: a scroll, the content, the sheet or the button laid out again
            //   (a hero still settling at the last chrome decision would leave either judged on where it was)
            Stack.Scroll.verticalScroller.valueChanged += _ => FollowTheHero();
            // - the floating Guide comes when the head of the card's guide panel leaves the view (DC-44): asked again on every scroll
            Stack.Scroll.verticalScroller.valueChanged += _ => PlaceLocate();
            Slots.Bar.Intercept = key => key == CardNavBarSettings.GuideAction && FocusHeroPiece();
            Stack.Scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(_ => FollowTheHero());
            Locate.Root.RegisterCallback<GeometryChangedEvent>(_ => FollowTheHero());
            Root.RegisterCallback<GeometryChangedEvent>(_ => FollowTheHero());
            Hide();
        }

        // Show these blocks. A closed sheet opens at `openStop`; an open one keeps its stop (a new selection
        // while the card is open rebinds in place).
        public void Show(IReadOnlyList<BlockStackBuilder.Entry> entries, BlockBindContext context, SheetStopRule.Stop openStop, float halfMaxRatio)
        {
            _halfMaxRatio = halfMaxRatio;
            _fullHeight = context.Settings?.container?.full_height ?? CardOptions.FullHeightTop;
            _topBandGlass = context.Settings?.container?.top_band == CardOptions.TopBandGlass;
            ChromeBand.EnableInClassList(ChromeBandGlassClass, _topBandGlass);
            PaintTopFade();
            CloseButton.tooltip = context.Strings?.Get(CardStrings.Keys.Close) ?? "";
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
            // - after the stack bound: its own scroll back to the top (a new card) is no scroll of the visitor's. A newly selected point shows
            //   the Locate Button's words again; a rebind of the same point (a live edit, a language) keeps them as the visitor left them
            Locate.Bind(context.Strings, context.Settings?.locate, context.ReduceMotion, context.Poi?.id != _locatePoiId);
            Guide.Bind(context.Poi?.id, context.ReduceMotion);
            _locatePoiId = context.Poi?.id;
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
        private void UpdateBarOverHero()
        {
            var bar = Slots.Bar;
            if (Slots.TopKey != NavBarView.ElementKey && Slots.BottomKey != NavBarView.ElementKey) return;
            var header = Stack.HeaderView;
            float heroBottom = header != null && header.HasPicture && header.HeroPart.panel != null ? header.HeroPart.worldBound.yMax : float.NaN;
            var band = bar.Drawing.Row.worldBound;
            bar.SetOverHero(!float.IsNaN(band.yMin) && NavBarRule.OverHero(NavBarRule.AtBottom(bar.Settings), band.yMin, band.yMax, heroBottom, _barHeroMargin));
        }

        // The piece right after the hero (the guide's panel on the card, DC-19, DC-40): given by the client (the app's main screen), so the
        // card never names the guide. `head` is the part whose being in view keeps the floating Guide away (DC-44); `focus` is what the
        // bar's Guide item does while the head is in view (DC-43); over the hero's foot, the piece rises over the picture's foot and the
        // hero's words make that room (PoiCard.uss .poi-card--piece-over-hero)
        public VisualElement HeroPiece { get; private set; }
        public const string HeroPieceClass = "poi-card__hero-piece", PieceOverHeroClass = "poi-card--piece-over-hero";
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
            PlaceLocate();
        }

        // Keep the piece right after the hero (a time chip or a rebind inserts in front of it); the client calls it each frame it shows
        public void PlaceHeroPiece()
        {
            if (HeroPiece == null) return;
            var content = Stack.Scroll.contentContainer;
            var header = Stack.HeaderView;
            int at = header != null && header.HasHero && header.HeroPart.parent == content ? content.IndexOf(header.HeroPart) + 1 : 0;
            if (HeroPiece.parent != content || content.IndexOf(HeroPiece) != at) content.Insert(Mathf.Min(at, content.childCount - (HeroPiece.parent == content ? 1 : 0)), HeroPiece);
        }

        // Whether the piece's head is in the stack's view now (wholly hidden behind the top bars or below the sheet's foot = out)
        public bool HeroPieceHeadInView
        {
            get
            {
                if (HeroPiece == null || _heroPieceHead == null || !IsOpen || HeroPiece.panel == null || HeroPiece.resolvedStyle.display == DisplayStyle.None) return false;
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
            FootPiece?.RemoveFromHierarchy();
            FootPiece = piece;
            if (piece != null)
            {
                piece.AddToClassList(FootPieceClass);
                Root.Add(piece);
                piece.BringToFront();
            }
            PlaceFootPiece();
        }

        // The foot piece above the section bar while the bar is on the screen (at the sheet's foot otherwise), and the stack's room under
        // its last block; called by the client each frame it shows (the bar comes and goes with the scroll at Full, WP-132)
        public void PlaceFootPiece()
        {
            var room = Stack.Scroll.contentContainer;
            float height = Root.layout.height;
            if (!FootPieceShown || float.IsNaN(height) || height <= 0f)
            {
                room.style.paddingBottom = StyleKeyword.Null;
                PlaceLocate();
                return;
            }
            float barTop = height;
            var bar = Slots.Bar;
            if (bar?.Drawing != null && bar.Root.panel != null && bar.Root.resolvedStyle.display != DisplayStyle.None && !BottomArea.ClassListContains(CardChromeView.BottomHiddenClass))
            {
                float y = bar.Drawing.Row.worldBound.yMin - Root.worldBound.yMin;
                if (!float.IsNaN(y) && y > 0f && y < height) barTop = y;
            }
            FootPiece.style.bottom = height - barTop;
            room.style.paddingBottom = FootPieceRoom + (height - barTop);
            PlaceLocate();
        }

        // Place the Locate Button as LocateFabRule says, over what lies under it now -- a bar floating at the bottom (over the bottom area: its
        // highest point, the raised disc's top), a sticky footer shown there. It floats in its own layer: the hero's words and the blocks
        // never move for it, only its chip gives way to the words (FitLocateLabel). CardChromeView calls it with every decision of the
        // chrome (a stop, a scroll, a part resized)
        internal void PlaceLocate()
        {
            var nav = _context?.Settings?.navigation;
            bool areaIn = !BottomArea.ClassListContains(CardChromeView.BottomHiddenClass);
            float area = areaIn && !float.IsNaN(BottomArea.layout.height) ? BottomArea.layout.height : 0f;
            bool barBottom = Slots.BottomKey == NavBarView.ElementKey;
            float bottom = LocateFabRule.Bottom(barBottom ? area + Slots.Bar.Drawing.HighestAboveFoot : float.NaN, area, Locate.Gap);
            bool foot = FootPieceShown;
            Locate.Apply(!foot && LocateFabRule.Shown(nav, Stop, false), !foot && LocateFabRule.Shown(nav, Stop, Chrome?.Scroll.BottomHidden ?? false), bottom);
            FollowTheHero();
            // - the floating Guide button: in the card's flow, where no bar stands (Half; Full on a card with no bar)
            bool barShown = Slots.BottomKey == NavBarView.ElementKey || Slots.TopKey == NavBarView.ElementKey;
            Guide.Apply(!foot && !_guideHeld && Flow.Shown && (GuideButtonOn?.Invoke() ?? true) && CardFlowRule.GuideFloats(Stop, barShown, HeroPieceHeadInView), area);
        }

        // The Locate Button over the hero as it stands now: its halo on the picture, its chip only clear of the words' ink
        private void FollowTheHero()
        {
            JudgeLocateOverPicture();
            FitLocateLabel();
        }

        // On the hero's picture as drawn now the pin wears its dark halo (LocateFabRule.OverPicture). Judged again whenever either moves: a
        // chrome decision, a scroll (the hero rises), the stack's content or the button laid out (a hero laid out after the last decision)
        private void JudgeLocateOverPicture()
        {
            var header = Stack.HeaderView;
            var picture = header != null && header.HasPicture && header.HeroPart.panel != null ? header.HeroPart.worldBound : Rect.zero;
            Locate.Pin.OverPicture = LocateFabRule.OverPicture(Locate.Pin.worldBound, picture);
        }

        // The Locate Button's chip shows only clear of the hero's words (their ink, in the sheet's space, where they stand now): where they
        // reach across it the card shows the pin alone -- the words keep the pin's room only, never the chip's
        private void FitLocateLabel()
        {
            var header = Stack.HeaderView;
            if (header == null || header.Foot.panel == null || float.IsNaN(Locate.Chip.layout.width))
            {
                Locate.SetLabelRoom(true);
                return;
            }
            _heroInk.Clear();
            InkRects.Collect(header.Foot, Root, _heroInk);
            var chip = Locate.Chip.worldBound;
            var inSheet = new Rect(chip.x - Root.worldBound.x, chip.y - Root.worldBound.y, chip.width, chip.height);
            Locate.SetLabelRoom(LocateFabRule.LabelFits(inSheet, _heroInk.Select(i => i.Rect), Locate.ChipGap));
        }

        // A chrome mark on `button`: the glass disc centred in the touch target, the vector mark centred in the disc (PoiCard.uss sizes
        // and colours both, over the hero and after it)
        private static CardIcons.VectorGlyph AddMark(Button button, CardIcons.Shape shape)
        {
            var disc = new VisualElement { name = button.name + "-disc", pickingMode = PickingMode.Ignore };
            disc.AddToClassList(MarkDiscClass);
            var glyph = CardIcons.CreateVector(shape);
            glyph.AddToClassList(MarkClass);
            disc.Add(glyph);
            button.Add(disc);
            return glyph;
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
            Drag?.Forget();
            ApplyHeight(0f);
            Root.style.display = DisplayStyle.None;
            // - the Locate Button floats in its own layer: the sheet's display does not hide it
            Locate?.Apply(false, false, 0f);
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

        // A block asked to open another POI of the wall: through the one selection bus, like a marker tap
        public void SelectPoi(string poiId)
        {
            if (IsOpen && !string.IsNullOrEmpty(poiId)) SelectionEventBus.Select(poiId);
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

        // A tap on empty camera space (CardTapOutside): what is open over the card closes first -- the dial's list, the radial's arc, a bar's
        // list, a menu -- the way a tap outside closes a popover and the order Back keeps; with nothing open the card closes, as its X does
        public void TapOutside()
        {
            if (Overlay.IsOpen) Overlay.Close();
            else RequestClose();
        }

        // Ask the card's owner to close it (the X, Back at peek, a tap outside, a drag pulled away): it decides, then calls Hide
        internal void RequestClose() => CloseRequested?.Invoke();

        // A block asked for the full-screen view: the breadcrumb starts with this card's title and ends with `name`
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
            if (stop == Stop) return;
            Stop = stop;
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
            Stops = SheetStopRule.Compute(available, peek, _halfMaxRatio, SheetStopRule.FullTopGap(_fullHeight, _topGap));
            // - the hero fills Full's view under the bar, its words at its foot: it follows the stops, never feeds them
            // - the content starts under the floating bars; a jump lands a block under the bars, the strip AND the Top Band's whole fade (_3.3
            //   P3a review e: a section's Start lands whole, never dissolved in the band) -- each foot measured from the stack's own top (the
            //   landing is an offset in the stack's view, and the stack does not start at the sheet's y 0)
            float stackTop = float.IsNaN(Stack.Scroll.layout.yMin) ? 0f : Stack.Scroll.layout.yMin;
            float landing = Slots.TopView != null && !float.IsNaN(Slots.Top.layout.yMax) ? Slots.Top.layout.yMax - stackTop : peek;
            if (!float.IsNaN(ChromeBand.layout.yMax)) landing = Mathf.Max(landing, ChromeBand.layout.yMax - stackTop);
            Stack.SetInsets(peek, landing);
            float hero = HeroRule.Height(Stops, _heroMin, HeroPiece != null);
            // - the words at the foot of what the visitor SEES at this stop (v6), above a Navigation Bar floating at the bottom from the start
            //   (a piece after the hero stands at its foot instead: it clears nothing more, its own room is --ts-hero-piece-room)
            float barClear = HeroPiece == null && NavBarRule.ClearsHeroFoot(_context?.Settings?.navigation) ? _barClear : 0f;
            Stack.HeaderView?.SetHeroLayout(hero, HeroRule.WordsBottom(hero, HeroRule.VisibleAt(Stops, Stop), barClear), Stack.TopInset);
            if (IsOpen && !Drag.IsDragging) ApplyHeight(Stops.HeightOf(Stop));
            // - the chrome's room is the stop's height: new stops can give it room, or take it
            Chrome?.Apply();
            UpdateBarOverHero();
        }

        // Set the sheet's height (a rest stop, or the finger's height during a drag -- SheetDrag)
        internal void ApplyHeight(float height)
        {
            TargetHeight = height;
            Root.style.height = height;
        }

        private void OnCustomStyle(CustomStyleResolvedEvent evt)
        {
            // - the card's tokens are declared on this root (.ts-card): the hero's minimum height is read here
            if (evt.customStyle.TryGetValue(HeroMinProperty, out float heroMin) && !Mathf.Approximately(heroMin, _heroMin))
            {
                _heroMin = heroMin;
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
        // The top strip (DC-96): down to the X row's foot, tinted with the sheet's paper at TopStripRule.TopAlpha
        private void PlaceTopStrip()
        {
            float foot = CloseButton.layout.yMax;
            if (!float.IsNaN(foot) && foot > 0f) TopShade.style.height = TopStripRule.Height(foot);
            if (CardTokenColours.TryResolve(TopShade, "--ts-glass-sheet", out Color paper))
                TopShade.style.unityBackgroundImageTintColor = TopStripRule.Tint(paper);
        }

        private void PaintTopFade()
        {
            float height = ChromeBand.layout.height;
            if (_topBandGlass || float.IsNaN(height) || !CardTokenColours.TryResolve(ChromeBand, "--ts-top-fade", out Color colour))
            {
                TopFade.Options = new FadeOptions(null);
                return;
            }
            float solid = 0f;
            for (var e = ChromeBand.parent; e != null; e = e.parent)
                if (e.ClassListContains("ts-card")) { e.customStyle.TryGetValue(TopFadeSolidToken, out solid); break; }
            colour.a = TopFadeSolidAlpha;
            var clear = colour;
            clear.a = 0f;
            TopFade.Options = new FadeOptions(new List<FadeStop> { new(0f, colour), new(Mathf.Min(solid, height), colour), new(height, clear) });
        }
}
}
