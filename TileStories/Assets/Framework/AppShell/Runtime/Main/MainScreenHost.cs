// The main AR screen's chrome: top buttons, action bar, Mini, guide panel.
// The main AR screen's chrome on the boot's app object: top buttons (in the search's top row), the action bar, the Mini's place and the guide's panel, on a chrome layer over the wall; what shows is ActionBarRule's; the guide's strip and options over the card;
// one Azu (DC-192): the Avatar buttons share AvatarSlots, MascotPresenceHost gives the face to one; the bar's lit Guide opens the guide's panel and
// shows his face only when he is nowhere on screen, else the ✦ (GuideButtonRule). The bar is the kit's, with no look arguments.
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
    public sealed class MainScreenHost : MonoBehaviour
    {
        public const string LayerClass = "main-chrome", BarClass = "main-chrome__bar", FootClass = "main-chrome__foot";
        public const string PanelClass = "main-chrome__panel", TopButtonClass = "main-chrome__top-button", StopClass = "main-chrome__stop";
        public const string RailClass = "main-chrome--rail", LandBarFoot = "foot";
        public static readonly ItemListSpec BarSpec = new ItemListSpec("Action bar > Buttons", ActionScope.App, ActionBarRule.Max, "button");
        public static readonly ItemListSpec TopSpec = new ItemListSpec("Top buttons", ActionScope.App, 3, "button");
        private const int FindEvery = 15;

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
        private TsAvatarButton _barGuide;
        private bool _panelWasShown;
        private Rect _panelRect;

        public TsNavBar Bar { get; private set; }
        public const string BarGuideName = "main-bar-guide";
        public bool BarGuideFace { get; private set; }
        public TsAvatarButton BarGuide => _barGuide;
        private ArPopHost _arPop;
        public ArPopHost ArPop => _arPop ??= new ArPopHost();
        public VisualElement Layer => _layer;
        public VisualElement Foot => _foot;
        public GuidePanelView Panel => _panel;
        public GuidePanelHost GuidePanels => _guidePanels;
        public MascotPresenceHost Presence => _presence;
        public AzuOnCardView AzuOnCard => _azu;
        public AvatarSlots AvatarSlots => _slots;
        public IReadOnlyList<TsIconButton> TopButtons => _trailing != null ? _trailing.Query<TsIconButton>(className: TopButtonClass).ToList() : new List<TsIconButton>();
        public bool BarShown => _foot != null && Bar.parent != null && _layer.resolvedStyle.display == DisplayStyle.Flex && Bar.style.display == DisplayStyle.Flex;
        public bool Rail { get; private set; }
        public bool PanelShown => _panel != null && _panel.style.display == DisplayStyle.Flex;

        public static MainScreenHost Current => FindFirstObjectByType<MainScreenHost>();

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
            bool panelOpen = router.IsOpen(GuideActions.Panel);
            if (_guidePanels.CardUp) _panel.style.display = DisplayStyle.None;
            _guidePanels.Tick(panelOpen, PanelShown);
            GrowPanel();
            SyncPresence(panelOpen);
            ShowBarGuide();
            int open = _barItems.FindIndex(it => it.Action == GuideActions.Panel && _panel.style.display == DisplayStyle.Flex);
            if (Bar.ChosenIndex != open) Bar.Choose(open);
            _search?.SetTopCoveredByCard(page || !ActionBarRule.TopShows(state, AppLaunchHost.WallHome, false, AppScreens.Current.Overlays, wide));
            float railRoom = PlaceRail();
            _search?.SetRightInset(Mathf.Max(railRoom, wide && side > 0f ? side + BarGap : 0f));
            if (sheet != null) sheet.TopReserve ??= TopRowFoot;
            ArPop.HeadFoot ??= PageHeadFoot;
            ArPop.Sync(screens.Root, ActionBarRule.BarShows(state, true, tourOn, AppScreens.Current.Overlays) && AppLaunchHost.Host.EntryPage == null);
            UiEffects.Driver.Tick();
        }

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
                Scroll = dy => TsScroll.Drag(scroll, dy),
            };
        }

        private float BarGap => Mathf.Max(0f, Bar.FootClearance - Bar.BarHeight);

        private float PageHeadFoot()
        {
            var flow = _card?.Sheet?.Flow;
            var head = flow != null && flow.Shown && _card.Sheet.IsOpen ? flow.Root : null;
            return head != null && head.panel != null && head.worldBound.height > 0f ? head.worldBound.yMax : TopRowFoot();
        }

        private float TopRowFoot()
        {
            var row = _search?.TopTrailing;
            if (row == null || row.panel == null || float.IsNaN(row.worldBound.yMax) || row.worldBound.height <= 0f) return float.NaN;
            return row.worldBound.yMax + BarGap;
        }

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
            _drawn = "";
        }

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
            float room = thick + 2f * gap;
            _panel.style.marginRight = room;
            return room;
        }

        private static bool Recording(GuidePanelView view) => view != null && view.Recorder.Mode != RecorderMode.Idle;

        private Vector2? HomeSpot() => _azuWall?.HomeCentre ?? (BarShown && Bar.HighlightShown ? Bar.Hi.worldBound.center : (Vector2?)null);

        private bool AzuOnWallShows()
        {
            var place = _presence?.Place;
            if (place != MascotPlace.Home && place != MascotPlace.Wall || _presence.Jump != null && _presence.Jump.Flying) return false;
            if (AppScreens.Router == null || AppScreens.Router.View != RouterRule.Main || AppLaunchHost.Host?.EntryPage != null) return false;
            var sheet = _card?.Sheet;
            return sheet == null || !sheet.IsOpen || sheet.Stop == SheetStopRule.Stop.Peek;
        }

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
            if (_wiredDriver != driver)
            {
                _wiredDriver = driver;
                _card.PeekIsTheMini = true;
                driver.Add(_guideFace);
            }
            var shell = driver.Mini;
            if (shell.parent != _foot) _foot.Insert(0, shell);
            shell.Up = !ActionBarRule.MiniReplacesBar(RouterRule.Peek, false, place);
            shell.PopAsMedia = _card.FlowPlace == CardFlowRule.Place.Mini;
            shell.RemoveFromClassList("poi-card-mini");
            shell.RemoveFromClassList("ts-card");
            shell.RemoveFromClassList("ts-theme-default");
        }

        public GuideCardStrip GuideStrip => _strip;
        public GuideOptionsSheet GuideOptions => _options;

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
            sheet.HeroPieceAway = shows;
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

        public void OpenOptions()
        {
            var layer = _card?.Sheet?.Layer;
            if (_options != null || layer == null) return;
            _options = new GuideOptionsSheet(TourHost, () => AppLaunchHost.Wall?.Config?.guide?.tour);
            _options.Minimised += CloseOptions;
            _options.StopTapped += OnStripStop;
            _options.Asked += _ => { CloseOptions(); Run(GuideActions.Panel, "the guide's options"); };
            layer.Add(_options);
            _options.Tick();
            UiEffects.Enter(_options.Surface, EffectRoles.EnterPanel, pivot: FootPivot);
        }

        private static readonly Vector2 FootPivot = new Vector2(0.5f, 1f);
        public void CloseOptions()
        {
            var options = _options;
            _options = null;
            if (options == null) return;
            options.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
            if (options.panel == null) return;
            UiEffects.Leave(options.Surface, EffectRoles.EnterPanel, pivot: FootPivot, done: () =>
            {
                UiEffects.Driver.Forget(options.Surface);
                options.RemoveFromHierarchy();
            });
        }

        private void OnStripStop(bool ask)
        {
            CloseOptions();
            AskStop(ask, _card?.Sheet?.Layer, 0f);
        }

        private void OpenCard()
        {
            if (_card?.Sheet != null && _card.Sheet.Stop == SheetStopRule.Stop.Peek) _card.Sheet.SetStop(SheetStopRule.Stop.Half);
        }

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
            var pair = new TsButtonStack { name = "main-stop-pair" };
            pair.Add(new TsButton(AppWords.Get("guide_stop_no"), clicked: () => EndAsk(false)) { name = "main-stop-continue" });
            pair.Add(new TsButton(AppWords.Get("guide_stop_yes"), clicked: () => EndAsk(true)) { name = "main-stop-stop", Act = TsButton.SecondaryAct });
            _stopSheet.Add(pair);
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

        private void Register(WallSession wall)
        {
            if (wall == _rowsWall) return;
            _unrows?.Invoke();
            _unrows = null;
            _rowsWall = wall;
            if (wall == null) return;
            var layer = WorldLayer.Of(wall);
            WorldStage.Use(layer);
            var bar = layer.Add(WorldRow.Bar, () => ScreenFrame.RectOf(Bar));
            var panel = layer.Add(WorldRow.Control, () => ScreenFrame.RectOf(_panel));
            var chat = layer.Add(WorldRow.Control, () => ScreenFrame.RectOf(_guidePanels?.Floating));
            layer.Chosen.HalfTop = CardHalfTop;
            _azuWall = layer.Azu;
            _azuWall.Dress = (e, pose) => MascotProfile.Dress(e, pose, null, MascotProfile.Entry(AppLaunchHost.Wall?.Config?.guide?.mascot));
            _azuWall.Walks = () => AzuPlacement.OnWall(AppLaunchHost.Wall?.Config?.guide?.azu?.world?.walks, ThemeController.Theme);
            _azuWall.Cell = () => AppLaunchHost.Wall?.Config?.guide?.azu?.world;
            _azuWall.Shows = AzuOnWallShows;
            _unrows = () => { bar(); panel(); chat(); WorldStage.Use(null); layer.Chosen.HalfTop = () => null; layer.Azu.Shows = () => false; _azuWall = null; };
        }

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
            _panel = new GuidePanelView(GuidePanelPlace.Mini) { name = "main-guide-panel" };
            _panel.AddToClassList(PanelClass);
            _layer.Add(_panel);
            _guidePanels = new GuidePanelHost(_panel, () => _card, () => AppActions.Current)
            {
                ShowSide = () => _azu?.LookShare,
                AzuFlying = () => _presence?.Jump != null && _presence.Jump.Flying,
                StripCaption = () => _strip != null && _strip.panel != null && _strip.Caption.resolvedStyle.display != DisplayStyle.None ? _strip.Caption : null,
            };
            var jump = new MascotJumpView();
            screens.Root.Add(jump.Host);
            _presence = new MascotPresenceHost(jump) { HomeAt = HomeSpot, WallAt = () => _azuWall?.At };
            _azu = new AzuOnCardView(_presence) { Settings = () => AppLaunchHost.Wall?.Config?.guide?.mascot };
            screens.Root.Insert(screens.Root.IndexOf(jump.Host), _azu);
            _foot = new VisualElement { name = "main-foot", pickingMode = PickingMode.Ignore };
            _foot.AddToClassList(FootClass);
            _foot.AddToClassList(TsSurface.OverWorldClass);
            _layer.Add(_foot);
            Bar = new TsNavBar { name = "main-bar" };
            _barGuide = new TsAvatarButton() { Minor = true, name = BarGuideName, pickingMode = PickingMode.Ignore };
            Bar.AddToClassList(BarClass);
            Bar.Tapped += i => { if (i >= 0 && i < _barItems.Count) Run(_barItems[i].Action, "the action bar"); };
            _foot.Add(Bar);
            _drawn = "";
        }

        private void DrawBar(List<ShownItem> items)
        {
            _barItems = items;
            Bar.Show(items.Select(it => new TsNavBar.ItemLook { Words = AppWords.Get(it.Word), Icon = it.Icon, SelectedIcon = it.Icon }).ToList());
            for (int i = 0; i < items.Count; i++) Bar.Items[i].Button.tooltip = AppWords.Get(items[i].Word);
            foreach (var item in Bar.Items)
            {
                item.Button.style.flexDirection = Rail ? FlexDirection.RowReverse : StyleKeyword.Null;
                item.Icon.style.rotate = item.Label.style.rotate = Rail ? new Rotate(90f) : StyleKeyword.Null;
            }
            string lit = AppLaunchHost.Settings.main.barLit;
            Bar.Highlight(TsNavBar.AppHighlight != TsNavBar.HighlightOne ? -1 : lit == "first" ? 0 : lit == "last" ? items.Count - 1 : items.FindIndex(it => it.Action == ActionBarRule.GuideKey));
            _barGuide.RemoveFromHierarchy();
            Bar.HiFace.style.display = StyleKeyword.Null;
            BarGuideFace = false;
        }

        // The bar's lit Guide: the mascot's face when he is nowhere on screen, else the ✦ (GuideButtonRule; the card bar's through AvatarSlots)
        private void ShowBarGuide()
        {
            int i = Bar.HighlightIndex;
            bool guide = i >= 0 && i < _barItems.Count && _barItems[i].Action == ActionBarRule.GuideKey;
            bool walker = _azu.Out || _azuWall != null && _azuWall.Seen;
            bool face = guide && GuideButtonRule.ShowsFace(_presence.Place, walker, false);
            if (face == BarGuideFace) return;
            BarGuideFace = face;
            if (face)
            {
                PoiCardHost.DressGuideFace?.Invoke(_barGuide.Face);
                Bar.Hi.Add(_barGuide);
            }
            else _barGuide.RemoveFromHierarchy();
            Bar.HiFace.style.display = face ? DisplayStyle.None : StyleKeyword.Null;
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
                var button = new TsIconButton(it.Icon, clicked: () => Run(key, "the top buttons")) { name = "main-top-" + key, tooltip = AppWords.Get(it.Word) };
                button.AddToClassList(TopButtonClass);
                _trailing.Add(button);
                if (key == AppShellActions.ArStatus) ArPop.Button = button;
            }
        }

        private void DrawPanel()
        {
            _panel.style.maxHeight = Length.Percent(AppLaunchHost.Settings.main.guidePanel.h);
            _panel.RoomCap = () => _layer.layout.height * AppLaunchHost.Settings.main.guidePanel.h / 100f;
            _panel.TopLimit = () => _search?.TopTrailing != null && _search.TopTrailing.panel != null ? _search.TopTrailing.worldBound.yMax : float.NaN;
        }

        private static void Run(string key, string from) => AppActions.Current.Run(key, new ActionContext { Host = "main", From = from });
    }
}
