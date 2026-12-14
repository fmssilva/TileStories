using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Find;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;
using System.Linq;

namespace TileStories.Card
{
    // The POI Detail Card in a wall scene (_3.1 section 3): the ONE MonoBehaviour of the card, on the scene object
    // "PoiCard" with its own UIDocument (sort order 2, above the search UI). It listens to the selection bus, asks
    // the wall for the selected POI and the card settings, has BlockStackBuilder decide the blocks and CardContextBuilder
    // what they are bound with, and hands both to the sheet. Closing always goes through the bus (SelectionEventBus.Clear),
    // so markers, list and minimap follow: the X, a drag below peek, or a tap on empty camera space (CardTapRule).
    // The audio / video / preview / AR owners live in CardOwners; this class only wires them.
    [RequireComponent(typeof(UIDocument))]
    public sealed class PoiCardHost : MonoBehaviour
    {
        [Tooltip("The wall whose POIs this card shows")]
        [SerializeField] private WallSession wallSession;
        // The card's time chip (made on the first card shown on a wall with a clock)
        private CardTimeChip _timeChip;

        [Tooltip("CardTokens.uss: the card's own --ts-* tokens (its sizes; the colours and scales are the app theme's)")]
        [SerializeField] private StyleSheet tokens;

        [Tooltip("PoiCard.uss: the card's container, written only with the tokens")]
        [SerializeField] private StyleSheet cardStyle;

        [Tooltip("The blocks' looks, added after the container: CardParts.uss, then one Blocks/<Family>/<Family>.uss per family")]
        [SerializeField] private StyleSheet[] blockStyles;

        [Tooltip("The search UI of this scene: its top (bar, filter tray, view switch) steps aside while the card is at full")]
        [SerializeField] private SearchUIHost searchUI;

        public PoiCardSheetView Sheet { get; private set; }
        // Where the card's blocks load media from (card_settings.media_resources_path), rebuilt when that changes
        public ResourcesMediaSource Media { get; private set; }
        // The POI the card shows (null while closed)
        public string ShownPoiId { get; private set; }

        // A tap on empty space waits out the zoom's double-tap window before it closes (TapOutsideDismissal)
        public bool ClosePending => _tapOutside?.IsPending ?? false;

        // The card's owners (_3.1 steps 9A, 9B, 10A, 10B): one each, built over this object's players / stage and this wall
        private CardOwners _owners;
        public CardAudioCoordinator AudioCoordinator => _owners?.AudioCoordinator;
        public ICardAudio Audio => _owners?.Audio;
        public CardVideoService VideoService => _owners?.Video;
        public ICardVideo Video => VideoService;
        public CardPreviewService PreviewService => _owners?.Preview;
        public ICardPreview Preview => PreviewService;
        public ArPlacementService ArPlacementService => _owners?.ArPlacement;
        public ICardArPlacement ArPlacement => ArPlacementService;

        // The "tap on empty camera space closes the card" path (CardTapOutside)
        private CardTapOutside _tapOutside;

        // The dev hook (ICardDemo): how a card host gets the developer-only demo card. TileStories.DevTools sets it at load (Editor and
        // development builds only); null in a release build, so no demo card ever opens there.
        public static System.Func<ICardDemo> DemoFactory { get; set; }
        // The app's action registry (AppActions.Boot sets it, as OnTapHost.Actions): what the card's Guide item and floating Guide button run
        public static System.Func<ActionRegistry> Actions { get; set; }
        // Dresses an Avatar button's face with the guide's mascot (AppActions.Boot: the Guide's MascotProfile.Dress); the card never names it
        public static System.Action<VisualElement> DressGuideFace { get; set; }
        // The card's Avatar buttons under their slots (DC-192: the Guide's MascotPresence says which wears Azu's face; the card never
        // decides it): the floating Guide, the bar's Guide item, the Mini's Guide
        public void PutAvatars(AvatarSlots slots)
        {
            if (Sheet != null)
            {
                slots.Put(AvatarSlots.Float, Sheet.Guide.Button);
                slots.Put(AvatarSlots.Bar, Sheet.Slots.Bar.Guide);
            }
            slots.Put(AvatarSlots.Mini, _owners?.MiniFace?.GuideButton);
        }

        public void GuideTapDoes(AvatarState state)
        {
            if (Sheet == null) return;
            foreach (var b in new[] { Sheet.Guide.Button, Sheet.Slots.Bar.Guide })
                if (b != null && b.State != state) b.State = state;
        }

        // Run one of the card's action items (the Guide) for `place`; false with no registry or when the action could not run
        public static bool RunAction(string key, string place, string from) =>
            Actions?.Invoke()?.Run(key, new ActionContext { Place = place ?? "", Host = "card", From = from ?? "" }) ?? false;

        // This host's demo card (null without the dev hook), made on first use
        private ICardDemo _demo;
        private ICardDemo Demo => _demo ??= DemoFactory?.Invoke();

        // What the visitor did on this wall's cards (answers, votes, revealed blocks): the device's store
        // (DeviceStateStore.Current: PlayerPrefs in the app, a test run's own store in a test), scoped by the wall's id. A test may hand its own
        internal CardLocalState State { get; set; }

        // Where the cards report what the visitor did (feedback): a log line until the telemetry work replaces it
        internal ICardEvents Events { get; set; } = new LogCardEvents();

        // The services every block on this card may ask for (BlockBindContext.Service<T>): the app's shared registry, which an app fills
        // at startup. No poll backend is registered today, so a poll shows no results (8B). A test hands its own registry
        internal CardServices Services { get; set; } = CardServices.Shared;

        // The tap path's clock (press and release times, a pending close falling due): Time.unscaledTime in the app. A test
        // sets its own, so its taps' times are what it says -- no slow frame can decide whether two taps fell in one window
        internal System.Func<float> Clock { get; set; } = () => Time.unscaledTime;
        private bool _subscribed;

        // Wire to a wall (scene setup, tests)
        public void Bind(WallSession session)
        {
            Unsubscribe();
            wallSession = session;
            if (isActiveAndEnabled) Subscribe();
        }

        private void OnEnable() => Subscribe();

        private void OnDisable() => Unsubscribe();

        private void Subscribe()
        {
            if (_subscribed || wallSession == null) return;
            _subscribed = true;
            BuildOnce();
            _profile = AppProfile.Service;
            if (_profile != null) _profile.Changed += OnProfileChanged;
            SelectionEventBus.OnMarkerSelected += Show;
            SelectionEventBus.OnSelectionCleared += Close;
            VisitorReset.Done += OnNewVisitor;
            FindHost.Of(wallSession).SearchDataChanged += OnWallDataChanged;
            CardHost.Of(wallSession).CardSettingsChanged += OnWallDataChanged;
            if (SelectionEventBus.CurrentPoiId != null) Show(SelectionEventBus.CurrentPoiId);
            ApplyDemo();
            // - the sheet and the Mini are open controls over the wall's world (WorldLayer: the wall panels keep above or hide under them)
            var layer = WorldLayer.Of(wallSession);
            var sheet = layer.Add(WorldRow.Control, () => Sheet != null && Sheet.IsOpen ? ScreenFrame.RectOf(Sheet.Root) : null);
            var mini = layer.Add(WorldRow.Control, () => Mini != null && Mini.Shown ? ScreenFrame.RectOf(Mini.Mini) : null);
            // - DC-289: the card's full-screen pieces cover the camera too (a block's page, «Your path history» with its veil): no world frame
            //   or edge guide is ever drawn over them, whatever is guided under them
            var cover = layer.Add(WorldRow.Control, Cover);
            _unrows = () => { sheet(); mini(); cover(); };
        }

        private System.Action _unrows;

        // The card's full-screen piece over the camera now (null: none): its page (the takeover), else the open path list
        private ScreenRect? Cover()
        {
            if (Sheet == null || !Sheet.IsOpen) return null;
            if (Sheet.Takeover.IsOpen) return ScreenFrame.RectOf(Sheet.Takeover.Root);
            var list = PathListView.OpenOn(Sheet.Root);
            return list != null ? ScreenFrame.RectOf(list) : null;
        }

        private void Unsubscribe()
        {
            if (!_subscribed) return;
            _subscribed = false;
            if (_profile != null) _profile.Changed -= OnProfileChanged;
            _profile = null;
            SelectionEventBus.OnMarkerSelected -= Show;
            SelectionEventBus.OnSelectionCleared -= Close;
            VisitorReset.Done -= OnNewVisitor;
            if (wallSession != null)
            {
                FindHost.Of(wallSession).SearchDataChanged -= OnWallDataChanged;
                CardHost.Of(wallSession).CardSettingsChanged -= OnWallDataChanged;
            }
            _unrows?.Invoke();
            _unrows = null;
            _demo?.Forget();
            Close();
            _owners?.SwitchedOff();
        }

        private void BuildOnce()
        {
            if (Sheet != null) return;
            var root = GetComponent<UIDocument>().rootVisualElement;
            // - the app theme's colours and scales arrive on this root (TileStoriesTheme.tss); the card's own tokens sit on its sheet
            ThemeController.Apply(root);
            Sheet = new PoiCardSheetView(root, BlockRegistry.Shared, CardStyleSheets.InOrder(tokens, cardStyle, blockStyles));
            Sheet.CloseRequested += SelectionEventBus.Clear;
            Sheet.GroupTapped = OpenGalleryFromBar;
            Sheet.Nav.TargetViewed += block => _blocksSeen.Add(block);
            Sheet.Viewer = ViewerOnTheWall;
            Sheet.GuideButtonOn = () => (wallSession?.Config?.guide?.ask?.half_button ?? AskOptions.Floating) != AskOptions.Hidden;
            // - the full card would cover the search bar half-way (neither readable nor tappable): the bar steps aside
            Sheet.StopChanged += stop => { if (searchUI != null) searchUI.SetTopCoveredByCard(SheetStopRule.CoversScreenTop(stop)); };
            Sheet.Layer.RegisterCallback<GeometryChangedEvent>(_ => Sheet.PlaceBox());
            // - one tap-outside path for the open look (one at a time): the card, else the place's On tap (OT-14: a tap on empty space closes it)
            _tapOutside = new CardTapOutside(() => Clock(), () => wallSession != null ? CardHost.Of(wallSession).CardSettings : null,
                () => wallSession != null ? wallSession.ZoomSettings : null, () => (Sheet != null && Sheet.IsOpen) || OnTapHost.Current != null, CloseTheOpenLook);
            _owners = CardOwners.ForWall(gameObject, wallSession, Sheet.Layer, () => Media, () => Clock(), () => Sheet != null && Sheet.IsOpen, OpenAudiosCard);
            _owners.CloseRequested += SelectionEventBus.Clear;
            WireMiniFace();
            // - the card's flow (WP-110): the header's toggle and Down move it; the wall's panel lives only while the Mini holds the Peek stop
            OnWall = new CardOnWallView(Sheet);
            Sheet.Flow.Moved += Go;
            Sheet.StopChanged += _ => FlowChanged();
        }

        // The card on the wall (WP-110 Tablet + Mini): the card's blocks in a wall panel beside its place
        public CardOnWallView OnWall { get; private set; }

        // The card's flow runs where the Mini holds the Peek stop (the app's main screen): the header's Screen | Wall and Down, the Mini's Up
        public bool FlowOn => PeekIsTheMini;

        // The card's state now (CardFlowRule): closed, Half, Full, Tablet + Mini or Mini only
        public CardFlowRule.Place FlowPlace => Sheet == null || !Sheet.IsOpen ? CardFlowRule.Place.Closed : CardFlowRule.Of(Sheet.Stop, OnWall?.Shown == true);

        // The visitor's move (the header's toggle and Down, the Mini's Up; X closes as before): CardFlowRule says where the card goes
        public void Go(CardFlowRule.Move move) => GoTo(CardFlowRule.Next(FlowPlace, move, Sheet != null && Sheet.Box.OneStop));

        // Put the open card in `place` (Closed closes it; Tablet puts it on the wall beside its place, the Mini at the foot)
        public void GoTo(CardFlowRule.Place place)
        {
            if (Sheet == null || ShownPoiId == null) return;
            if (place == CardFlowRule.Place.Closed) { SelectionEventBus.Clear(); return; }
            bool wall = CardFlowRule.OnWall(place) && (OnWall.Shown || OnWall.Open(wallSession, ShownPoiId, _shownEntries, _shownContext, _shownSettings));
            if (!wall) OnWall.Close();
            Sheet.SetStop(CardFlowRule.StopOf(wall || place != CardFlowRule.Place.Tablet ? place : CardFlowRule.Place.Mini));
            FlowChanged();
        }

        // Open `poiId`'s card at Half (On tap > About, WP-110: the common point), selected as a marker tap is
        public void ShowAtHalf(string poiId)
        {
            if (SelectionEventBus.CurrentPoiId != poiId) SelectionEventBus.Select(poiId);
            if (Sheet != null && Sheet.IsOpen && ShownPoiId == poiId) GoTo(CardFlowRule.Place.Half);
        }

        // Open `poiId`'s card on the wall (On tap > Guide, WP-110): selected as a marker tap is, then Tablet + Mini
        public void ShowOnTheWall(string poiId)
        {
            if (SelectionEventBus.CurrentPoiId != poiId) SelectionEventBus.Select(poiId);
            if (Sheet != null && Sheet.IsOpen && ShownPoiId == poiId) GoTo(CardFlowRule.Place.Tablet);
        }

        // The header and the wall follow the state: the panel only while the Mini holds the Peek stop; the toggle and Down at Half and Full
        private void FlowChanged()
        {
            if (Sheet == null) return;
            if (OnWall != null && OnWall.Shown && (!Sheet.IsOpen || Sheet.Stop != SheetStopRule.Stop.Peek)) OnWall.Close();
            Sheet.Flow.Show(FlowOn, FlowPlace);
            // - WP-114: the section bar only at Full while the flow runs
            Sheet.Slots.Bar.Root.style.display = FlowOn && !CardFlowRule.SectionBarShown(FlowPlace) ? DisplayStyle.None : StyleKeyword.Null;
            // - NB-02: at Half no section is chosen (the bar's first item is never a default pick); the visitor's tap or scroll chooses
            if (FlowOn && FlowPlace == CardFlowRule.Place.Half)
            {
                ChooseNoSection();
                Sheet.Root.schedule.Execute(ChooseNoSection).ExecuteLater(60);
            }
        }

        private void ChooseNoSection()
        {
            if (Sheet?.Slots?.Bar?.Drawing != null && FlowPlace == CardFlowRule.Place.Half) Sheet.Slots.Bar.Drawing.Choose(-1);
        }

        private System.Collections.Generic.IReadOnlyList<BlockStackBuilder.Entry> _shownEntries;
        // The card shown keeps still pictures (the wall's switch or the visitor's Reduce motion): a page over it (Media's gallery) follows
        public bool ReduceMotionShown => _shownContext?.ReduceMotion ?? ProfileReduce;
        private BlockBindContext _shownContext;
        private CardSettings _shownSettings;

        // A tap on empty space: the open card closes (its own close), else the open On tap
        private void CloseTheOpenLook()
        {
            if (Sheet != null && Sheet.IsOpen) Sheet.TapOutside();
            else OnTapHost.Current?.Close();
        }

        // The Mini's shell and driver (the app's main screen adds the guide's face and puts the shell in the action bar's place)
        public MiniDriver Mini => _owners?.MiniDriver;

        // The app's main screen sets it: the card's Peek stop is the Mini (the card's own peek strip is not drawn while the Mini shows it)
        public bool PeekIsTheMini { get; set; }

        private bool MiniHoldsPeek => PeekIsTheMini && Sheet != null && Sheet.Stop == SheetStopRule.Stop.Peek;

        private void WireMiniFace()
        {
            var face = _owners.MiniFace;
            if (face == null) return;
            face.Minimised = () => MiniHoldsPeek;
            face.GuideButtonOn = () => wallSession?.Config?.guide?.ask?.mini_cta ?? true;
        }

        // The owner swaps (the app's own are made in BuildOnce; a test hands one over a manual device: ManualAudioOutput,
        // ManualVideoOutput, ManualPreviewStage, ManualArWall): the old owner lets go first (CardOwners)
        internal void UseAudioService(CardAudioService service)
        {
            _owners.UseAudio(service);
            WireMiniFace();
        }
        internal void UseVideoService(CardVideoService service) => _owners.UseVideo(service);
        internal void UsePreviewService(CardPreviewService service) => _owners.UsePreview(service);
        internal void UseArPlacementService(ArPlacementService service) => _owners.UseArPlacement(service);

        // - the host going away: nothing it placed stays in the world, nothing listens to the tracker
        private void OnDestroy() => _owners?.Dispose();

        // The Mini's tap: show that point's card again through the bus, like a tap on its marker (never on the point already
        // selected: selecting it again would clear it)
        private void OpenAudiosCard(string poiId)
        {
            if (SelectionEventBus.CurrentPoiId != poiId) SelectionEventBus.Select(poiId);
            else if (Sheet != null && Sheet.Stop == SheetStopRule.Stop.Peek) Sheet.SetStop(SheetStopRule.Stop.Half);
        }

        // The camera's place in the wall's frame (where the POI positions live: the markers' spawn root), or null
        private Vector3? ViewerOnTheWall()
        {
            var cam = Camera.main;
            if (cam == null || wallSession == null) return null;
            return wallSession.MarkerSpawnRoot.InverseTransformPoint(cam.transform.position);
        }

        // The block stylesheets this host adds (LivingRoomSceneWiringTests checks the list is complete)
        public IReadOnlyList<StyleSheet> BlockStyles => blockStyles ?? System.Array.Empty<StyleSheet>();

        // The wall's clock when its time is ready, else null
        private TimeState WallTimeOf()
        {
            var time = WallTimeHost.Of(wallSession);
            return time != null && time.IsReady ? time.State : null;
        }

        // Open (or rebind) the card for this POI
        private void Show(string poiId)
        {
            var settings = CardHost.Of(wallSession).CardSettings ?? new CardSettings();
            var poi = FindPoi(poiId);
            if (!settings.enabled || poi == null)
            {
                Close();
                return;
            }

            _tapOutside?.Cancel();
            // - the card's line on the app's path (NB-65: a base's control starts a path; an opener inside a page visited it already); a
            //   rebind of the card shown (a live edit, a language switch) is no visit
            if (Sheet == null || !Sheet.IsOpen || ShownPoiId != poiId) CardPath.Opened(poiId);
            _owners.PointChosen(poiId);
            // - the visitor's language, resolved once for the app (no profile service: the wall's fallback)
            var service = AppProfile.Service;
            string language = service != null ? service.Language.Lang : "";
            if (language == "") language = WallLanguageRule.Fallback(CardHost.Of(wallSession).Languages);
            _shownLanguage = language;
            // - what the visitor is shown: their audience and Depth (no profile: every block)
            var visitor = service?.Resolved.Options.ToScope(language);
            _shownAudience = visitor?.Audience ?? "";
            _shownLength = visitor?.Length ?? "";
            var placeMedia = MediaSetOf(MediaSet.PlacePrefix + poiId);
            var stack = BlockStackBuilder.AddMedia(BlockStackBuilder.Build(poi, settings, BlockRegistry.Shared, FindHost.Of(wallSession).SearchPois, visitor,
                CardHost.Of(wallSession).Languages), poi, placeMedia, settings, BlockRegistry.Shared);
            if (Application.isEditor || Debug.isDebugBuild)
                foreach (var skipped in stack.Skipped) Debug.LogWarning(CardContextBuilder.SkipWarning(poiId, skipped));

            if (CardContextBuilder.NeedsMediaSource(Media?.Root, settings)) Media = new ResourcesMediaSource(settings.media_resources_path);
            // - re-resolved every Show so a live edit to the wall's own default library takes effect at once
            Media.FrameworkDefaults = CardMediaLibraryLookup.Framework;
            Media.WallDefaults = CardMediaLibraryLookup.WallFrom(settings.default_media_library_resources_path);
            var hostParts = new BlockBindContext
            {
                Media = Media, MediaRecords = CardHost.Of(wallSession).MediaRecords, MarkerLook = wallSession.MarkerLook, State = StateOfThisWall(), Events = Events, Services = Services,
                Audio = Audio, Video = Video, Preview = Preview, ArPlacement = ArPlacement, Languages = CardHost.Of(wallSession).Languages, Time = WallTimeOf(),
                PlaceMedia = placeMedia, MediaKit = MediaService.Of(wallSession).Settings, OpenMedia = (record, tile) => OpenMedia(placeMedia, record, tile,
                    string.IsNullOrEmpty(record) ? MediaOrigin.Kind.SeeAll : MediaOrigin.Kind.CardBlock),
            };
            var context = CardContextBuilder.Build(hostParts, poi, FindHost.Of(wallSession).SearchConfig, settings, language,
                AppWords.Table, _shownAudience);
            // - still pictures: the wall's switch, or the visitor's Reduce motion (their pick, else the phone's)
            _shownReduce = ProfileReduce;
            context.ReduceMotion |= _shownReduce;
            (_shownEntries, _shownContext, _shownSettings) = (stack.Entries, context, settings);
            Sheet.Show(stack.Entries, context, CardSheetOptions.OpenStop(settings.container.open_stop), settings.container.half_max_ratio);
            Sheet.Flow.Words(context.Strings?.Get(CardStrings.Keys.WhereWall) ?? "", context.Strings?.Get(CardStrings.Keys.FlowDown) ?? "");
            Sheet.Flow.SetTitle(Sheet.Stack.HeaderView?.TitleText ?? "");
            if (OnWall != null && OnWall.Shown && OnWall.PoiId == poiId) OnWall.Open(wallSession, poiId, stack.Entries, context, settings);
            FlowChanged();
            // - the wall's time under the hero: the chip shows while the wall is away from its home year
            if (context.Time != null) (_timeChip ??= new CardTimeChip()).Bind(Sheet.Stack, context.Time, context.Strings);
            // - a rebind of the open card is not an opening; another place closes the one shown first
            if (ShownPoiId != poiId)
            {
                LogClose();
                _openedAt = Clock();
                _blocksSeen.Clear();
                AppMetrics.Log("card", "open", poiId);
            }
            ShownPoiId = poiId;
            _owners.CardShown(poiId, context.Strings);
            _owners.MiniFace?.Place(poiId, PlaceText.Name(poi), Sheet.Stack.HeaderView?.Eyebrow.Words ?? "", BlockMediaRule.PlacePhoto(poi), Media);
        }

        // The language, the audience, the Depth and the Reduce motion the open card was bound with
        private string _shownLanguage = "", _shownAudience = "", _shownLength = "";
        private bool _shownReduce;
        // The profile service this host listens to (the app's one, as composed when the host subscribed)
        private ProfileService _profile;

        private static bool ProfileReduce => AppProfile.Service?.Resolved.Motion.Reduce ?? false;

        // The visitor's profile changed (an Aa pick, the Editor's scope bar, the researcher's switch): the open card shows again when its
        // language, its audience, its Depth or its Reduce motion moved (Rebind keeps the sheet's stop and the stack's scroll). The mode
        // is the theme's.
        private void OnProfileChanged()
        {
            var options = AppProfile.Service?.Resolved.Options;
            if ((AppProfile.Service?.Language.Lang ?? _shownLanguage) != _shownLanguage || ProfileReduce != _shownReduce
                || (options?.Audience ?? "") != _shownAudience || (options?.Length ?? "") != _shownLength) Rebind();
        }

        // The card state of the wall this host shows (rebuilt when the host is bound to a wall with another id)
        private CardLocalState StateOfThisWall()
        {
            string wallId = FindHost.Of(wallSession).SearchConfig?.wall_id ?? "";
            if (State == null || State.WallId != wallId) State = new CardLocalState(DeviceStateStore.Current, wallId);
            return State;
        }

        private void Close()
        {
            _tapOutside?.Cancel();
            Sheet?.Hide();
            OnWall?.Close();
            LogClose();
            ShownPoiId = null;
            ShowMark.Clear();
            _owners?.MiniFace?.Place("", "", "", "", null);
            _owners?.CardClosed();
        }

        // The study's `card close` of the card shown: how long it was open and how many of its blocks the visitor had in view
        private void LogClose()
        {
            if (ShownPoiId == null) return;
            AppMetrics.Log("card", "close", ShownPoiId, (Clock() - _openedAt) * 1000.0, _blocksSeen.Count);
        }
        private float _openedAt;
        private readonly HashSet<string> _blocksSeen = new HashSet<string>();

        // New visitor: the open card closes, and the state kept for the last visitor (answers, votes) is let go
        private void OnNewVisitor()
        {
            SelectionEventBus.Clear();
            State = null;
        }

        // The wall's POI set or the card's own settings changed (a live edit, a demo switched on): the open card shows the new data, and the
        // developer-only demo card gets its turn
        private void OnWallDataChanged()
        {
            Rebind();
            ApplyDemo();
        }

        // Show the open card's POI again with the data as it is now, keeping the sheet's stop and the stack's scroll (a live edit must not throw the
        // reader back to the top). Does nothing while the card is closed.
        public void Rebind()
        {
            if (ShownPoiId == null || Sheet == null) return;
            var scroll = Sheet.Stack.Scroll;
            var offset = scroll.scrollOffset;
            Show(ShownPoiId);
            // - a new stack starts at the top and has a new height: ask for the old offset now (clamped to what fits), and on the next two
            //   ticks, after the layout pass that measures the new content. Two, not one: a ScrollTo still in flight (Unity re-applies it
            //   every tick while anything on the panel animates, up to 60 ticks) aims at a pooled slot that may hold another block now; it
            //   moves the stack once, the next tick puts the place back, and Unity, seeing the offset changed under it, gives up
            scroll.scrollOffset = offset;
            int ticks = 0;
            scroll.schedule.Execute(() => scroll.scrollOffset = offset).Every(0).Until(() => ticks++ >= 2);
        }

        // The developer-only demo card gets its turn (the dev hook: off by default, never in a release build)
        private void ApplyDemo() => Demo?.Apply(CardHost.Of(wallSession).CardSettings, FindHost.Of(wallSession).SearchPois,
            CardDemoRule.IsAllowed(Application.isEditor, Debug.isDebugBuild), ShownPoiId, Show, Sheet);

        // - every frame the tap-outside path sees the pointer (a press, its release, a waiting close falling due), and system Back reaches
        //   the card when nobody else reads it: Escape is where Android's Back key arrives in a Unity player (the sheet and NavBackRule decide)
        private void Update()
        {
            if (Sheet == null) return;
            // - the Mini holds the Peek stop: the card's own strip stays out of sight until it rises (the sheet keeps its state)
            Sheet.Root.style.display = MiniHoldsPeek && _owners?.MiniDriver?.Shown == true ? DisplayStyle.None : DisplayStyle.Flex;
            _tapOutside.Poll(Pointer.current);
            // - one reader of the key (Q2): the app's screens host when there is one (its router walks Back through the card's own steps)
            if (ScreenRouter.Current?.OwnsBackKey != true && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Sheet.Back();
            _owners?.MiniDriver?.Tick();
            OnWall?.KeepOnTop();
        }

        // A press at `down` released at `up` (screen pixels, times on the Clock): true when a tap on empty camera space closed the card NOW
        // (CardTapOutside). The input poll calls it; so can a test, with real positions and times.
        public bool HandleScreenTap(Vector2 down, Vector2 up, float downTime, float upTime) => _tapOutside.HandleScreenTap(down, up, downTime, upTime);

        // What the visitor has in view on the open card (the guide's panel reads it, DC-21, DC-46): the section the bar marks, its blocks, the
        // block at the reading line with its kind and heading. Empty with the card closed or the hero alone in view
        public readonly struct InView
        {
            public readonly string Section, SectionName, Block, BlockKind, BlockTitle;
            public readonly IReadOnlyList<string> SectionBlocks;
            public InView(string section, string sectionName, IReadOnlyList<string> sectionBlocks, string block, string blockKind, string blockTitle)
            {
                Section = section ?? ""; SectionName = sectionName ?? ""; SectionBlocks = sectionBlocks ?? System.Array.Empty<string>();
                Block = block ?? ""; BlockKind = blockKind ?? ""; BlockTitle = blockTitle ?? "";
            }
        }

        public InView WhatIsInView()
        {
            if (Sheet == null || !Sheet.IsOpen || ShownPoiId == null) return new InView(null, null, null, null, null, null);
            var section = Sheet.Nav.CurrentSection;
            string block = Sheet.Nav.CurrentBlock ?? "";
            string kind = "";
            if (block != "" && _shownEntries != null)
                foreach (var e in _shownEntries)
                    if (e.Instance != null && e.Instance.key == block) { kind = e.Instance.kind ?? ""; break; }
            return new InView(section?.Key, section != null ? _shownContext?.Strings?.Get(section.LabelKey) : "", section?.Targets, block, kind,
                block != "" ? Sheet.Stack.HeadingOfBlock(block) : "");
        }

        // The body text of block `block` of the shown place `poi` while it is in view on the card (the text with the most words in the block's
        // slot), null when the card is closed, shows another place, or the block is out of view: where the guide's reading lights the block
        // (DC-199; the AppShell root attaches TsReadAlong to it, the card never names the guide)
        public TextElement ReadTextOf(string poi, string block)
        {
            if (Sheet == null || !Sheet.IsOpen || FlowPlace == CardFlowRule.Place.Mini || poi == null || poi != ShownPoiId || string.IsNullOrEmpty(block)) return null;
            var slot = Sheet.Stack.SlotOfBlock(block);
            if (slot?.panel == null || !slot.worldBound.Overlaps(Sheet.Stack.Scroll.worldBound)) return null;
            TextElement best = null;
            int most = 0;
            slot.Query<TextElement>().ForEach(t =>
            {
                if (t.resolvedStyle.display == DisplayStyle.None || !t.worldBound.Overlaps(Sheet.Stack.Scroll.worldBound)) return;
                int n = TsReadAlong.Plain(t).Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries).Length;
                if (n > most) { most = n; best = t; }
            });
            return best;
        }

        // The place `id` on this wall (null when unknown): the card's actions ask it what its card offers
        public POIData Place(string id) => FindPoi(id);

        // The wall's places and card settings this host shows (CardShowTargets reads the card's tree from them; empty before Bind)
        public IReadOnlyList<POIData> Places => wallSession != null ? (IReadOnlyList<POIData>)FindHost.Of(wallSession).SearchPois : System.Array.Empty<POIData>();
        public CardSettings Settings => wallSession != null ? CardHost.Of(wallSession).CardSettings : null;
        // The wall's media records (the pictures' named details: the card's show targets d:<id>)
        public IReadOnlyList<MediaRecord> MediaRecords => wallSession != null ? CardHost.Of(wallSession).MediaRecords : System.Array.Empty<MediaRecord>();
        // A subject's media set ("poi:<id>", "wall"), from the session's one Media service (Media's show targets read it, MD-425); OpenMedia
        // opens a record of a set from a card tile (the way in: CardBlock, or the guide's GuideShow; MediaEntryRule), back to the card's path
        // in view; FollowMedia moves the open item page to a path (a point of it: the guide's d:, MediaService.Follow)
        public MediaSet MediaSetOf(string subject) =>
            wallSession != null ? MediaService.Of(wallSession).SetOf(subject) : MediaSet.Empty;

        public bool OpenMedia(MediaSet set, string record, VisualElement tile, MediaOrigin.Kind way = MediaOrigin.Kind.CardBlock) =>
            wallSession != null && MediaService.Of(wallSession).Open(set, record, new MediaOrigin(CardShowTargets.Here(this), tile, "", way));

        // The card bar's group (MD-326, U-MD4b): the Media family opens the place's gallery over the blocks (All, the CardBar way; AppShell
        // mounts it); any other group closes an open gallery level and jumps as before
        private bool OpenGalleryFromBar(NavBarRule.Entry entry)
        {
            if (wallSession == null) return false;
            var media = MediaService.Of(wallSession);
            bool galleryOpen = media.IsOpen && media.Levels.LastOrDefault() == MediaDepthRule.Gallery;
            if (entry.Item.Families != null && entry.Item.Families.Count > 0 && entry.Item.Families[0] == BuiltInFamilies.Media)
                return galleryOpen || OpenMedia(MediaSetOf(MediaSet.PlacePrefix + ShownPoiId), "", null, MediaOrigin.Kind.CardBar);
            if (galleryOpen) media.Close();
            return false;
        }

        // The card's own block views for blocks shown elsewhere (an item panel's About, MD-579): each bound through the shown card's
        // context and a media scope of its own, in `into`; the disposer unbinds them and gives their media back. Null when no card has
        // shown or no block has a view
        public System.IDisposable DrawBlocks(IReadOnlyList<BlockInstanceData> blocks, VisualElement into)
        {
            if (_shownContext == null || blocks == null || into == null) return null;
            var bound = new List<(IBlockView View, ScopedMediaSource Media)>();
            foreach (var block in blocks)
            {
                if (block == null || !BlockRegistry.Shared.TryGet(block.kind, out var definition)) continue;
                var view = BlockRegistry.Shared.CreateView(block.kind);
                if (view == null) continue;
                var scope = new ScopedMediaSource(_shownContext.Media);
                string variant = definition.HasVariant(block.variant) ? block.variant : BlockLibraryRule.DefaultVariant(_shownSettings, definition);
                view.Bind(block, _shownContext.ForBlock(scope, variant));
                into.Add(view.Root);
                bound.Add((view, scope));
            }
            return bound.Count == 0 ? null : new BlockViews(bound);
        }

        private sealed class BlockViews : System.IDisposable
        {
            private readonly List<(IBlockView View, ScopedMediaSource Media)> _bound;

            public BlockViews(List<(IBlockView View, ScopedMediaSource Media)> bound) => _bound = bound;

            public void Dispose()
            {
                foreach (var (view, media) in _bound)
                {
                    view.Unbind();
                    media.ReleaseAll();
                    view.Root.RemoveFromHierarchy();
                }
                _bound.Clear();
            }
        }

        public bool FollowMedia(string path)
        {
            var media = wallSession != null ? MediaService.Of(wallSession) : null;
            if (media == null || !media.IsOpen) return false;
            media.Follow(path, media.Address);
            return true;
        }

        // Open the card of `poiId` at its block `blockKey` (On tap's media kinds, OT-17): selected through the bus as a marker tap is,
        // then the card's own jump to the block once the sheet has laid it out
        public void ShowAt(string poiId, string blockKey)
        {
            if (SelectionEventBus.CurrentPoiId != poiId) SelectionEventBus.Select(poiId);
            if (Sheet == null || !Sheet.IsOpen || string.IsNullOrEmpty(blockKey)) return;
            Sheet.Root.schedule.Execute(() => Sheet.ScrollToBlock(blockKey, "")).ExecuteLater(120);
        }

        // What the card showed for the guide (DC-85): the place, the block, its heading, the picture lit (null: none), the words the
        // show came with (the guide's, never read by the card)
        public readonly struct ShowFact
        {
            public readonly string Place, Block, Heading, Says;
            public readonly Texture2D Picture;
            public ShowFact(string place, string block, string heading, Texture2D picture, string says)
            {
                Place = place;
                Block = block;
                Heading = heading;
                Picture = picture;
                Says = says ?? "";
            }
        }

        // A block shown for the guide (CardShowActions): its root listens (the card never names the guide)
        public event System.Action<ShowFact> Showed;
        public CardShowMark ShowMark { get; } = new CardShowMark();
        private Coroutine _showing;

        // Show `blockKey` of `poiId` for the guide (CardShowActions, DC-85): the card at Half if it is not up (Full stays), scrolled to the
        // block as a reading jump (raised to Full when the nav raises), then marked (CardShowMark: the block's gold bar, the corners on a
        // part of its picture, the CTA light round a gallery's item); false when the place has no such block
        public bool ShowBlock(string poiId, string blockKey, CardShowMark.Mark mark, string says = "")
        {
            var poi = FindPoi(poiId);
            if (poi?.card?.blocks == null || poi.card.blocks.All(b => b == null || b.key != blockKey)) return false;
            bool up = Sheet != null && Sheet.IsOpen && ShownPoiId == poiId
                && (FlowPlace == CardFlowRule.Place.Half || FlowPlace == CardFlowRule.Place.Full || !FlowOn);
            if (!up)
            {
                if (FlowOn) ShowAtHalf(poiId);
                else if (SelectionEventBus.CurrentPoiId != poiId) SelectionEventBus.Select(poiId);
            }
            if (_showing != null) StopCoroutine(_showing);
            _showing = StartCoroutine(ShowWhenLaidOut(poiId, blockKey, mark, says));
            return true;
        }

        private System.Collections.IEnumerator ShowWhenLaidOut(string poiId, string blockKey, CardShowMark.Mark mark, string says)
        {
            ShowMark.Clear();
            for (int i = 0; i < 180; i++)
            {
                if (ShownPoiId != poiId) yield break;
                if (Sheet != null && Sheet.IsOpen && FlowPlace != CardFlowRule.Place.Mini && Sheet.Stack.LaidOut && Sheet.Stack.SlotOfBlock(blockKey) != null) break;
                if (i == 1 && FlowOn && Sheet != null && Sheet.IsOpen && ShownPoiId == poiId && FlowPlace == CardFlowRule.Place.Mini) GoTo(CardFlowRule.Place.Half);
                yield return null;
            }
            _showing = null;
            var slot = Sheet?.Stack.SlotOfBlock(blockKey);
            if (slot == null) yield break;
            ShowMark.Focus = () => wallSession?.Config?.guide?.focus;
            ShowMark.Still = _shownReduce || ThemeController.Motion != MotionLevel.Follow;
            // - a page the guide's hand opened from the block's preview (DC-179: a picture's page) is marked where it stands, the card
            //   under it left as it is; else the card scrolls to the block as a reading jump
            var page = Sheet.Takeover.IsOpen ? Sheet.Takeover.Page : null;
            if (page != null) ShowMark.Show(page, mark.Kind == CardShowMark.Kind.Block ? CardShowMark.Mark.Picture(0) : mark);
            else
            {
                Sheet.ScrollToBlock(blockKey, "");
                ShowMark.Show(slot, mark, ShowView);
            }
            var pictures = slot.Query(className: "card-image__picture").ToList();
            var picture = pictures.Count > 0 ? pictures[Mathf.Clamp(mark.Item, 0, pictures.Count - 1)].resolvedStyle.backgroundImage.texture : null;
            Showed?.Invoke(new ShowFact(poiId, blockKey, Sheet.Stack.HeadingOfBlock(blockKey), picture, says));
        }

        // The bar's clip (CardShowMark) and Azu's free band on the card (the app's root, DC-194): the stack's scroller and the foot of the
        // card's top row (the close and the flow controls)
        public (Rect scroller, float bandBottom) ShowView()
        {
            if (Sheet == null) return (Rect.zero, 0f);
            float band = Sheet.CloseButton.worldBound.yMax;
            if (Sheet.Flow.Root.resolvedStyle.display != DisplayStyle.None && !float.IsNaN(Sheet.Flow.Root.worldBound.yMax))
                band = Mathf.Max(band, Sheet.Flow.Root.worldBound.yMax);
            return (Sheet.Stack.Scroll.worldBound, float.IsNaN(band) ? 0f : band);
        }

        private POIData FindPoi(string id)
        {
            var pois = FindHost.Of(wallSession).SearchPois;
            for (int i = 0; i < pois.Count; i++)
                if (pois[i].id == id) return pois[i];
            return null;
        }
    }
}
