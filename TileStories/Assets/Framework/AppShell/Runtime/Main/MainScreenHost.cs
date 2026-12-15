using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Find;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // The main AR screen's chrome: top buttons, action bar, the Mini's place, the guide's panel.
    // On the boot's app object (as AppNoticesHost). The bar, the foot slot and the panel stand on a chrome layer of the screens' document
    // (over the wall, under the screens); the top buttons go into the search's top row (SearchUIHost.TopTrailing). Each list is an item
    // list over the action registry; what shows is ActionBarRule's. While the guide speaks over the card at Half or Full, the guide's strip
    // stands at the card's foot (GuideCardStrip, WP-123) and its Up opens the guide's options over the card (GuideOptionsSheet, WP-125).
    // One Azu (DC-192): each frame the Avatar buttons of the card and the guide go into one AvatarSlots list, with the facts read here
    // (a panel open, the guide showing, the recorder); the Guide's MascotPresenceHost gives the face to one and the ✦ to the rest. The bar's
    // ✦ opens the guide's panel growing from itself, stays Selected while it is open, and closes it.
    public sealed class MainScreenHost : MonoBehaviour
    {
        public const string LayerClass = "main-chrome", BarClass = "main-chrome__bar", FootClass = "main-chrome__foot";
        public const string PanelClass = "main-chrome__panel", TopButtonClass = "main-chrome__top-button", StopClass = "main-chrome__stop";
        // LY-05: a phone held sideways with 1.3.4 › A phone held sideways = Rail: the bar a column at the right, the Mini at the foot's left
        public const string RailClass = "main-chrome--rail", LandBarFoot = "foot";
        public static readonly ItemListSpec BarSpec = new ItemListSpec("Action bar > Buttons", ActionScope.App, ActionBarRule.Max, "button");
        public static readonly ItemListSpec TopSpec = new ItemListSpec("Top buttons", ActionScope.App, 3, "button");
        private const int FindEvery = 15;
        private const string Accent = "--ts-accent";

        private VisualElement _layer, _foot, _trailing;
        private GuidePanelView _panel;
        private GuidePanelHost _guidePanels;
        private SearchUIHost _search;
        private List<ShownItem> _barItems = new List<ShownItem>();
        private string _drawn = "";
        private PoiCardHost _card;
        private GuideMiniFace _guideFace;
        private GuideCardStrip _strip;
        private GuideOptionsSheet _options;
        private MiniDriver _wiredDriver;
        private TsSheet _stopSheet;
        private WallSession _rowsWall;
        private System.Action _unrows;
        private readonly AvatarSlots _slots = new AvatarSlots();
        private MascotPresenceHost _presence;
        private AzuOnCardView _azu;
        private AzuWorldView _azuWall;
        private bool _panelWasShown;
        private Rect _panelRect;

        public TsNavBar Bar { get; private set; }
        private ArPopHost _arPop;
        public ArPopHost ArPop => _arPop ??= new ArPopHost();
        public VisualElement Layer => _layer;
        public VisualElement Foot => _foot;
        public GuidePanelView Panel => _panel;
        // The guide's panel in its three places: the card's, the floating one, this one over the Mini or the bar (U-DC8)
        public GuidePanelHost GuidePanels => _guidePanels;
        // Where the one Azu is (DC-192) and the Avatar buttons it chose among this frame
        public MascotPresenceHost Presence => _presence;
        // Azu out on the card (U-DC20): the figure, the drag home, the button's look
        public AzuOnCardView AzuOnCard => _azu;
        public AvatarSlots AvatarSlots => _slots;
        public IReadOnlyList<TsIconButton> TopButtons => _trailing != null ? _trailing.Query<TsIconButton>(className: TopButtonClass).ToList() : new List<TsIconButton>();
        public bool BarShown => _foot != null && Bar.parent != null && _layer.resolvedStyle.display == DisplayStyle.Flex && Bar.style.display == DisplayStyle.Flex;
        // The bar stands as a rail at the right (a phone held sideways, LY-05)
        public bool Rail { get; private set; }
        public bool PanelShown => _panel != null && _panel.style.display == DisplayStyle.Flex;

        public static MainScreenHost Current => FindFirstObjectByType<MainScreenHost>();

        // A domain's page covers the main screen (Media's item page, MD-583): the chrome and the top row give way to it
        public static System.Func<bool> PageOver { get; set; }

        public static void ResetStaticState() => PageOver = null;

        private void OnEnable() => AppWords.Changed += Redraw;
        private void OnDisable() => AppWords.Changed -= Redraw;

        public void Redraw() => _drawn = "";

        private void Update()
        {
            var screens = AppLaunchHost.Host;
            var router = AppScreens.Router;
            if (screens == null || screens.Root == null || router == null) return;
            if (_layer == null || _layer.panel == null) Build(screens);
            Register(AppLaunchHost.Wall);
            if ((_search == null || _search.TopTrailing == null) && Time.frameCount % FindEvery == 0) _search = FindFirstObjectByType<SearchUIHost>();

            var main = AppLaunchHost.Settings.main;
            var actions = AppActions.Current;
            var ctx = new ActionContext { Host = "main" };
            var format = ThemeController.Format?.Format;
            bool rail = format != null && format.land && !format.wide && main.landBar != LandBarFoot;
            if (rail != Rail)
            {
                Rail = rail;
                _layer.EnableInClassList(RailClass, rail);
                ShapeBar(rail);
            }
            string sig = Rail + "|" + string.Join(",", main.buttons.Select(b => b.action + b.on)) + "|" + string.Join(",", main.top.Select(b => b.action + b.on)) + "|" + main.guidePanel.h + "|" + _search?.TopTrailing?.GetHashCode() + "|" + Bar.Playful + TsNavBar.AppHighlight + TsNavBar.AppHiLook + TsNavBar.AppDepth + main.barLit;
            if (sig != _drawn)
            {
                _drawn = sig;
                DrawBar(ItemListRule.Resolve(main.buttons, actions, BarSpec, ctx).Shown);
                DrawTop(ItemListRule.Resolve(main.top, actions, TopSpec, ctx).Shown);
                DrawPanel();
            }

            var wall = AppLaunchHost.Wall;
            bool tourOn = wall != null && GuideTourHost.Of(wall).Runner?.Playing == true;
            var state = router.State;
            // - LY-19: a tablet held sideways keeps the bar beside the card's side sheet (the chrome's layer ends at the sheet)
            var sheet = _card?.Sheet;
            float side = sheet != null && sheet.IsOpen && sheet.Box.OneStop && sheet.Stop != SheetStopRule.Stop.Peek ? sheet.Box.Width : 0f;
            bool wide = format != null && format.wide;
            bool page = PageOver?.Invoke() == true;
            bool barShows = ActionBarRule.BarShows(state, AppLaunchHost.WallHome, tourOn, AppScreens.Current.Overlays, wide && side > 0f) && AppLaunchHost.Host.EntryPage == null;
            _layer.style.right = wide && side > 0f ? side : StyleKeyword.Null;
            SyncMini(main.miniPlayer);
            SyncGuideStrip(tourOn);
            bool mini = _card?.Mini?.Shown == true && ActionBarRule.MiniReplacesBar(state.Stop, false, main.miniPlayer);
            _layer.style.display = barShows && !page ? DisplayStyle.Flex : DisplayStyle.None;
            Bar.style.display = ActionBarRule.Shows(_barItems.Count) && !mini ? DisplayStyle.Flex : DisplayStyle.None;
            _panel.style.display = barShows && router.IsOpen(GuideActions.Panel) ? DisplayStyle.Flex : DisplayStyle.None;
            // - over the card at Half or Full the panel floats over the card (GuidePanelHost); the main one is the one off the card
            bool panelOpen = router.IsOpen(GuideActions.Panel);
            if (_guidePanels.CardUp) _panel.style.display = DisplayStyle.None;
            _guidePanels.Tick(panelOpen, PanelShown);
            GrowPanel();
            SyncPresence(panelOpen);
            int open = _barItems.FindIndex(it => it.Action == GuideActions.Panel && _panel.style.display == DisplayStyle.Flex);
            if (Bar.ChosenIndex != open) Bar.Choose(open);
            _search?.SetTopCoveredByCard(page || !ActionBarRule.TopShows(state, AppLaunchHost.WallHome, false, AppScreens.Current.Overlays, wide));
            // - the top row keeps clear of the rail and of a tablet's side card at the right (LY-05, LY-18), and a tablet's column card
            //   keeps it room above its Full stop (LY-18)
            float railRoom = PlaceRail();
            _search?.SetRightInset(Mathf.Max(railRoom, wide && side > 0f ? side + BarGap : 0f));
            if (sheet != null) sheet.TopReserve ??= TopRowFoot;
            ArPop.Sync(screens.Root, ActionBarRule.BarShows(state, true, tourOn, AppScreens.Current.Overlays) && AppLaunchHost.Host.EntryPage == null);
            UiEffects.Driver.Tick();
        }

        // DC-192: the main panel grows from the bar's ✦ (the style's panel-enter role from the ✦'s place on its foot; Reduce Motion a fade)
        private void GrowPanel()
        {
            bool shown = PanelShown;
            if (shown && !_panelWasShown)
            {
                float x = 0.5f;
                if (Bar.HighlightShown && _panelRect.width > 1f) x = Mathf.Clamp01((Bar.Hi.worldBound.center.x - _panelRect.xMin) / _panelRect.width);
                UiEffects.Enter(_panel, EffectRoles.EnterPanel, pivot: new Vector2(x, 1f));
            }
            if (shown && _panel.worldBound.width > 1f) _panelRect = _panel.worldBound;
            _panelWasShown = shown;
        }

        // DC-192, DC-199: the card's and the guide's Avatar buttons in one list (the open panel first, then the main one, then the card's
        // own), the facts only this root can read, then the Guide's presence decides
        private void SyncPresence(bool panelOpen)
        {
            _slots.Clear();
            var floating = _guidePanels.Floating;
            if (floating != null) _slots.Put(AvatarSlots.Panel, floating.Avatar);
            _slots.Put(AvatarSlots.Panel, _panel.Avatar);
            _slots.Put(AvatarSlots.Panel, _guidePanels.OnCard.Avatar);
            _card?.PutAvatars(_slots);
            _slots.Put(AvatarSlots.Mini, _guideFace?.Capsule);
            _slots.Put(AvatarSlots.Mini, _strip?.Capsule);
            bool cardHead = _guidePanels.CardUp && _card?.Sheet != null && _card.Sheet.HeroPiece == _guidePanels.OnCard && _card.Sheet.HeroPieceHeadInView;
            bool open = panelOpen && (PanelShown || (floating != null && !floating.Collapsed)) || cardHead;
            var facts = new PresenceInput
            {
                // - 7.1 The mascot has no switch in the data yet: always on
                MascotOn = true,
                RecorderOpen = Recording(_panel) || Recording(floating) || Recording(_guidePanels.OnCard),
                PanelOpen = open,
                Showing = _guidePanels.ShowsMini,
            };
            _card?.GuideTapDoes(facts.RecorderOpen ? AvatarState.Listen : AvatarState.Cta);
            _azu.Tick(CardScene(), _slots, facts);
            facts.OnCard = _azu.Out;
            facts.OnWall = _azuWall != null && _azuWall.Out;
            _presence.Tick(_slots, facts);
        }

        // U-DC20: what the card shows round Azu (the corners on a picture's part, the free band, the words in view, the card's top row and
        // foot as obstacles); no place when the card is not up
        private AzuCardScene CardScene()
        {
            var sheet = _card?.Sheet;
            if (sheet == null || !sheet.IsOpen || string.IsNullOrEmpty(_card.ShownPoiId)
                || _card.FlowOn && (_card.FlowPlace == CardFlowRule.Place.Mini || _card.FlowPlace == CardFlowRule.Place.Closed))
                return new AzuCardScene { Place = "" };
            var (scroller, band) = _card.ShowView();
            var scroll = sheet.Stack.Scroll;
            var view = scroll.contentViewport.worldBound;
            var root = _azu.panel?.visualTree?.worldBound ?? view;
            var obstacles = new List<Rect> { Rect.MinMaxRect(root.xMin, root.yMin, root.xMax, band) };
            float bottom = Mathf.Min(scroller.yMax, view.yMax);
            void Foot(VisualElement e)
            {
                if (!AvatarSlots.Seen(e)) return;
                var r = e.worldBound;
                obstacles.Add(r);
                if (r.yMin > view.center.y) bottom = Mathf.Min(bottom, r.yMin);
            }
            Foot(sheet.Slots.Bar?.Root);
            Foot(_card.Mini?.Shown == true ? _card.Mini.Mini : null);
            Foot(_guidePanels.Floating);
            Foot(_strip != null && _strip.parent != null ? _strip : null);
            Foot(sheet.Guide.IsShown ? sheet.Guide.Button : null);
            var frame = _card.ShowMark.Frame;
            if (frame != null && frame.CloseShown) obstacles.Add(frame.CloseButton.worldBound);
            return new AzuCardScene
            {
                Place = _card.ShownPoiId,
                Picture = frame?.parent,
                Corners = frame,
                Content = scroll.contentContainer,
                Top = band,
                Bottom = bottom,
                Words = () => TextBoxes.Seen(scroll.contentContainer, view),
                Obstacles = obstacles,
                Scroll = dy => scroll.scrollOffset = new Vector2(scroll.scrollOffset.x, scroll.scrollOffset.y - dy),
            };
        }

        // The bar's gap to the screen's edge (pt; the floating bar's own --ts-navbar-float-gap)
        private float BarGap => Mathf.Max(0f, Bar.FootClearance - Bar.BarHeight);

        // The top row's foot plus a gap (pt from the screen's top), the room a tablet's column card keeps above its Full stop; NaN unknown
        private float TopRowFoot()
        {
            var row = _search?.TopTrailing;
            if (row == null || row.panel == null || float.IsNaN(row.worldBound.yMax) || row.worldBound.height <= 0f) return float.NaN;
            return row.worldBound.yMax + BarGap;
        }

        // LY-05: the bar as a rail -- the one Navigation bar turned a quarter (its items turned back upright, their order reversed so the
        // first stands at the top), out of the foot so the foot holds the Mini at the left; back into the foot at the foot
        private void ShapeBar(bool rail)
        {
            if (rail) _layer.Add(Bar);
            else if (Bar.parent != _foot) _foot.Add(Bar);
            Bar.style.position = rail ? Position.Absolute : StyleKeyword.Null;
            Bar.style.rotate = rail ? new Rotate(-90f) : StyleKeyword.Null;
            Bar.Row.style.flexDirection = rail ? FlexDirection.RowReverse : StyleKeyword.Null;
            foreach (var e in new[] { Bar.DiscIcon, Bar.HiIcon }) e.style.rotate = rail ? new Rotate(90f) : StyleKeyword.Null;
            if (!rail)
            {
                Bar.style.left = Bar.style.top = Bar.style.width = StyleKeyword.Null;
                _panel.style.marginRight = StyleKeyword.Null;
            }
            // - the bar's own margins and items come back with its next draw
            _drawn = "";
        }

        // The rail's place each frame (its length is the screen's height less a gap at each end); the room it takes at the right (pt), 0 off
        private float PlaceRail()
        {
            if (!Rail) return 0f;
            float w = _layer.layout.width, h = _layer.layout.height, gap = BarGap, thick = Bar.layout.height;
            if (float.IsNaN(w) || float.IsNaN(h) || float.IsNaN(thick) || h <= 0f) return 0f;
            float length = h - 2f * gap;
            Bar.style.marginLeft = Bar.style.marginRight = Bar.style.marginBottom = 0f;
            Bar.style.width = length;
            Bar.style.left = w - gap - thick / 2f - length / 2f;
            Bar.style.top = h / 2f - thick / 2f;
            // - the guide's panel stands beside the rail (LY-06)
            float room = thick + 2f * gap;
            _panel.style.marginRight = room;
            return room;
        }

        private static bool Recording(GuidePanelView view) => view != null && view.Recorder.Mode != RecorderMode.Idle;

        // Home on the main screen: his corner on the wall (U-DC21) while he shows there; else the bar's ✦ (he comes out of it, goes back in)
        private Vector2? HomeSpot() => _azuWall?.HomeCentre ?? (BarShown && Bar.HighlightShown ? Bar.Hi.worldBound.center : (Vector2?)null);

        // Azu on the wall shows on the main AR screen (no card up, no entry page) while he is home or on the wall and not in the air
        private bool AzuOnWallShows()
        {
            var place = _presence?.Place;
            if (place != MascotPlace.Home && place != MascotPlace.Wall || _presence.Jump != null && _presence.Jump.Flying) return false;
            if (AppScreens.Router == null || AppScreens.Router.View != RouterRule.Main || AppLaunchHost.Host?.EntryPage != null) return false;
            var sheet = _card?.Sheet;
            return sheet == null || !sheet.IsOpen || sheet.Stop == SheetStopRule.Stop.Peek;
        }

        // The Mini (Card's shell and driver, built with the card): the guide's face joins it, and it stands in the foot where the bar was
        // (Replaces the bar: the bar hides while it shows) or above the bar
        private void SyncMini(string place)
        {
            if (_card == null && Time.frameCount % FindEvery == 0) _card = FindFirstObjectByType<PoiCardHost>();
            var driver = _card?.Mini;
            if (driver == null || _foot == null) return;
            if (_guideFace == null)
            {
                _guideFace = new GuideMiniFace(() => AppLaunchHost.Wall != null ? GuideTourHost.Of(AppLaunchHost.Wall) : null,
                    () => AppLaunchHost.Wall?.Config?.guide?.tour)
                {
                    LoadImage = path => _card.Media?.Load<Texture2D>(path),
                    ReleaseImage = path => _card.Media?.Release(path),
                };
                _guideFace.CloseTapped += OnMiniClose;
                _guideFace.OpenRequested += _ => OpenCard();
                _guideFace.PopRequested += (_, block) => { OpenCard(); _card.Sheet?.ScrollToBlock(block, null); };
            }
            // - a wall scene loaded again brings a new card and its own driver: the guide's face joins that one
            if (_wiredDriver != driver)
            {
                _wiredDriver = driver;
                _card.PeekIsTheMini = true;
                driver.Add(_guideFace);
            }
            var shell = driver.Mini;
            if (shell.parent != _foot) _foot.Insert(0, shell);
            shell.Up = !ActionBarRule.MiniReplacesBar(RouterRule.Peek, false, place);
            // - Mini only (WP-110): the guide's media as a small panel above the Mini at the right; with the tablet it stays the chip
            shell.PopAsMedia = _card.FlowPlace == CardFlowRule.Place.Mini;
            // - the card layer's own token classes would pin the Mini to the default look: the app's theme reaches it here
            shell.RemoveFromClassList("poi-card-mini");
            shell.RemoveFromClassList("ts-card");
            shell.RemoveFromClassList("ts-theme-default");
        }

        public GuideCardStrip GuideStrip => _strip;
        public GuideOptionsSheet GuideOptions => _options;

        // The guide's strip at the card's foot while the guide speaks and the card is at Half or Full (the flow's screen states); the
        // options over the card follow it out
        private void SyncGuideStrip(bool tourOn)
        {
            var sheet = _card?.Sheet;
            if (sheet == null) return;
            if (_strip == null)
            {
                _strip = new GuideCardStrip(TourHost, () => AppLaunchHost.Wall?.Config?.guide?.tour);
                _strip.UpTapped += OpenOptions;
                _strip.StopTapped += OnStripStop;
            }
            var place = _card.FlowPlace;
            bool shows = _card.FlowOn && GuideMiniRule.StripShows(tourOn, place == CardFlowRule.Place.Half || place == CardFlowRule.Place.Full);
            sheet.SetFootPiece(shows ? _strip : null);
            // - LY-28: the strip reads the guide; the card's own panel gives way while it shows
            sheet.HeroPieceAway = shows;
            // - the options and "Stop the visit?" are see-through glass (the App tab's sheet role): the strip steps out from under them,
            //   keeping its place at the foot (one guide control in view at a time)
            _strip.style.visibility = _options != null || _stopSheet != null ? Visibility.Hidden : Visibility.Visible;
            if (shows)
            {
                _strip.Tick();
                sheet.PlaceFootPiece();
            }
            if (_options == null) return;
            if (!shows) CloseOptions();
            else _options.Tick();
        }

        private static GuideTourHost TourHost() => AppLaunchHost.Wall != null ? GuideTourHost.Of(AppLaunchHost.Wall) : null;

        // The strip's Up: the guide's options over the card (one at a time)
        public void OpenOptions()
        {
            var layer = _card?.Sheet?.Layer;
            if (_options != null || layer == null) return;
            _options = new GuideOptionsSheet(TourHost, () => AppLaunchHost.Wall?.Config?.guide?.tour);
            _options.Minimised += CloseOptions;
            _options.StopTapped += OnStripStop;
            // - AR-12: until the guide's Ask lands, a question opens the guide's panel (the Lab's Ask until Ask lands)
            _options.Asked += _ => { CloseOptions(); Run(GuideActions.Panel, "the guide's options"); };
            layer.Add(_options);
            _options.Tick();
            // - E5: the options' sheet grows out of the strip at the screen's foot (the style's panel-enter role from its bottom edge:
            //   Glass grows, Balloons bounces; Reduce Motion: a fade or a cut). A sheet is moved in place, never re-parented (its
            //   buttons keep their taps)
            UiEffects.Enter(_options.Surface, EffectRoles.EnterPanel, pivot: FootPivot);
        }

        // The options shrink back into the strip at the foot, then leave
        private static readonly Vector2 FootPivot = new Vector2(0.5f, 1f);
        public void CloseOptions()
        {
            var options = _options;
            _options = null;
            if (options == null) return;
            // - a leaving sheet takes no more taps (the strip under it gets them)
            options.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
            if (options.panel == null) return;
            UiEffects.Leave(options.Surface, EffectRoles.EnterPanel, pivot: FootPivot, done: () =>
            {
                UiEffects.Driver.Forget(options.Surface);
                options.RemoveFromHierarchy();
            });
        }

        // Stop on the strip or in the options: "Stop the visit?" over the card (the chrome's layer is hidden while the card is up)
        private void OnStripStop(bool ask)
        {
            // - one sheet at a time: the options give way to the question (Continue goes back to the strip)
            CloseOptions();
            AskStop(ask, _card?.Sheet?.Layer, 0f);
        }

        private void OpenCard()
        {
            if (_card?.Sheet != null && _card.Sheet.Stop == SheetStopRule.Stop.Peek) _card.Sheet.SetStop(SheetStopRule.Stop.Half);
        }

        // X on the Mini while the guide speaks: ask "Stop the visit?" (the guide pauses, the Mini stays until answered) or stop at once
        private void OnMiniClose(bool ask) => AskStop(ask, _layer, _foot.resolvedStyle.height);

        private void AskStop(bool ask, VisualElement parent, float bottom)
        {
            if (!ask) { StopTheVisit(); return; }
            var runner = GuideTourHost.Of(AppLaunchHost.Wall)?.Runner;
            if (_stopSheet != null || runner == null || parent == null) return;
            runner.Pause();
            _stopSheet = new TsSheet(AppWords.Get("guide_stop_ask"), "", "half") { name = "main-stop-sheet", GrabberOff = true, Stacked = true };
            _stopSheet.AddToClassList(StopClass);
            _stopSheet.Surface.style.bottom = bottom;
            var keep = new TsButton(AppWords.Get("guide_stop_no"), "main", "m", () => EndAsk(false)) { name = "main-stop-continue", Full = true };
            var stop = new TsButton(AppWords.Get("guide_stop_yes"), "outline", "m", () => EndAsk(true)) { name = "main-stop-stop", Full = true };
            _stopSheet.Add(keep);
            _stopSheet.Add(stop);
            _stopSheet.StopChanged += s => { if (s == "peek") EndAsk(false); };
            parent.Add(_stopSheet);
        }

        public TsSheet StopSheet => _stopSheet;

        private void EndAsk(bool stop)
        {
            _stopSheet?.RemoveFromHierarchy();
            _stopSheet = null;
            if (stop) StopTheVisit();
            else GuideTourHost.Of(AppLaunchHost.Wall)?.Runner?.Resume();
        }

        private void StopTheVisit()
        {
            CloseOptions();
            GuideTourHost.Of(AppLaunchHost.Wall)?.Runner?.Stop();
            SelectionEventBus.Clear();
        }

        // The bar and the guide's panel bound the wall's world (WorldLayer: the wall panels and the names keep clear of them), once per wall
        private void Register(WallSession wall)
        {
            if (wall == _rowsWall) return;
            _unrows?.Invoke();
            _unrows = null;
            _rowsWall = wall;
            if (wall == null) return;
            var layer = WorldLayer.Of(wall);
            var bar = layer.Add(WorldRow.Bar, () => ScreenFrame.RectOf(Bar));
            var panel = layer.Add(WorldRow.Control, () => ScreenFrame.RectOf(_panel));
            // - DC-289: the chat floating over the card (and its folded Mini) covers the camera too: the band ends at its top, so no world
            //   frame or edge guide is drawn over it (the card's sheet and Mini register in PoiCardHost)
            var chat = layer.Add(WorldRow.Control, () => ScreenFrame.RectOf(_guidePanels?.Floating));
            // - the chosen place guided while the card is at Half (DC-80/87/88): the camera's area ends at the sheet's top
            layer.Chosen.HalfTop = CardHalfTop;
            // - Azu on the wall (U-DC21): the Wall's figure, dressed by the mascot's reader; his walk and cell from guide.json
            _azuWall = layer.Azu;
            _azuWall.Dress = (e, pose) => MascotProfile.Dress(e, pose, null, MascotProfile.Entry(AppLaunchHost.Wall?.Config?.guide?.mascot));
            _azuWall.Walks = () => AzuPlacement.OnWall(AppLaunchHost.Wall?.Config?.guide?.azu?.world?.walks, ThemeController.Theme);
            _azuWall.Cell = () => AppLaunchHost.Wall?.Config?.guide?.azu?.world;
            _azuWall.Shows = AzuOnWallShows;
            _unrows = () => { bar(); panel(); chat(); layer.Chosen.HalfTop = () => null; layer.Azu.Shows = () => false; _azuWall = null; };
        }

        // The card's sheet top (pt) while it stands at Half; null at Full, in the Mini, closed
        private double? CardHalfTop()
        {
            var sheet = _card?.Sheet;
            if (sheet == null || sheet.Stop != SheetStopRule.Stop.Half || _card.Mini?.Shown == true) return null;
            var r = ScreenFrame.RectOf(sheet.Root);
            return r?.T;
        }

        private void OnDestroy() => Register(null);

        private void Build(AppScreensHost screens)
        {
            _layer = new VisualElement { name = "main-chrome", pickingMode = PickingMode.Ignore };
            _layer.AddToClassList(LayerClass);
            screens.Root.Insert(Mathf.Min(1, screens.Root.childCount), _layer);
            // - the guide's panel off the card: over the Mini, or over the bar (DC-45); its rows were the Guide scope's actions, Start the
            //   tour the only one, now the panel's head (U-DC8)
            _panel = new GuidePanelView(GuidePanelPlace.Mini) { name = "main-guide-panel" };
            _panel.AddToClassList(PanelClass);
            _layer.Add(_panel);
            _guidePanels = new GuidePanelHost(_panel, () => _card, () => AppActions.Current)
            {
                // - DC-268: Azu looking at the thing gives the Live comet its side
                ShowSide = () => _azu?.LookShare,
                // - DC-199: the rims stand still while Azu flies
                AzuFlying = () => _presence?.Jump != null && _presence.Jump.Flying,
                // - the card's guide strip is a caption the read-along may light (its sentence, plain words)
                StripCaption = () => _strip != null && _strip.panel != null && _strip.Caption.resolvedStyle.display != DisplayStyle.None ? _strip.Caption : null,
            };
            // - the jump layer over every screen (the card's sheet shares this panel: one space for both ends)
            var jump = new MascotJumpView();
            screens.Root.Add(jump);
            _presence = new MascotPresenceHost(jump) { HomeAt = HomeSpot, WallAt = () => _azuWall?.At };
            // - Azu out on the card: one layer over the screens too, under the jump (he lands, then stands there)
            _azu = new AzuOnCardView(_presence) { Settings = () => AppLaunchHost.Wall?.Config?.guide?.mascot };
            screens.Root.Insert(screens.Root.IndexOf(jump), _azu);
            _foot = new VisualElement { name = "main-foot", pickingMode = PickingMode.Ignore };
            _foot.AddToClassList(FootClass);
            _layer.Add(_foot);
            Bar = new TsNavBar { name = "main-bar" };
            Bar.AddToClassList(BarClass);
            Bar.Tapped += i => { if (i >= 0 && i < _barItems.Count) Run(_barItems[i].Action, "the action bar"); };
            _foot.Add(Bar);
            _drawn = "";
        }

        private void DrawBar(List<ShownItem> items)
        {
            _barItems = items;
            var look = new TsNavBar.Look { Fill = Bar.Playful ? TsNavBar.FillSolid : TsNavBar.FillGlass, Indicator = TsNavBar.IndicatorRaised };
            Bar.Show(look, items.Select(it => new TsNavBar.ItemLook
            {
                Words = AppWords.Get(it.Word), Icon = it.Icon, SelectedIcon = it.Icon,
                IconToken = NavBarLookRule.IconToken(NavBarLookRule.IconNeutral, Accent), ChosenToken = NavBarLookRule.MainChosen,
                DiscInkToken = NavBarLookRule.InkOn(NavBarLookRule.MainChosen),
            }).ToList());
            for (int i = 0; i < items.Count; i++) Bar.Items[i].Button.tooltip = AppWords.Get(items[i].Word);
            // - a rail: each item's icon over its words, upright (the bar is turned a quarter; its column turned back)
            foreach (var item in Bar.Items)
            {
                item.Button.style.flexDirection = Rail ? FlexDirection.RowReverse : StyleKeyword.Null;
                item.Icon.style.rotate = item.Label.style.rotate = Rail ? new Rotate(90f) : StyleKeyword.Null;
            }
            string lit = AppLaunchHost.Settings.main.barLit;
            Bar.Highlight(TsNavBar.AppHighlight != TsNavBar.HighlightOne ? -1 : lit == "first" ? 0 : lit == "last" ? items.Count - 1 : items.FindIndex(it => it.Action == ActionBarRule.GuideKey));
        }

        private void DrawTop(List<ShownItem> items)
        {
            _trailing?.Clear();
            ArPop.Button = null;
            _trailing = _search != null ? _search.TopTrailing : null;
            if (_trailing == null) return;
            _trailing.Clear();
            foreach (var it in items)
            {
                string key = it.Action;
                var button = new TsIconButton(it.Icon, "glass", "m", () => Run(key, "the top buttons")) { name = "main-top-" + key, tooltip = AppWords.Get(it.Word) };
                button.AddToClassList(TopButtonClass);
                _trailing.Add(button);
                if (key == AppShellActions.ArStatus) ArPop.Button = button;
            }
        }

        // The main panel's height cap (App > 1.3.4 > the guide's panel: its share of the screen); it is as tall as its content under it
        // The app's guide panel height (a share of the screen) as its cap; on a low screen (phone landscape) the panel gives way by steps
        // inside it and under the top row (LY2-17: the ask bar never cut)
        private void DrawPanel()
        {
            _panel.style.maxHeight = Length.Percent(AppLaunchHost.Settings.main.guidePanel.h);
            _panel.RoomCap = () => _layer.layout.height * AppLaunchHost.Settings.main.guidePanel.h / 100f;
            _panel.TopLimit = () => _search?.TopTrailing != null && _search.TopTrailing.panel != null ? _search.TopTrailing.worldBound.yMax : float.NaN;
        }

        private static void Run(string key, string from) => AppActions.Current.Run(key, new ActionContext { Host = "main", From = from });
    }
}
