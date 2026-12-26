// The POI Detail Card in a wall scene: its one MonoBehaviour
// On the scene object PoiCard with its own UIDocument; listens to the selection bus, asks the wall for the POI and settings,
// builds the blocks and context, and closes on a tap on empty camera space (CardTapOutside).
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
    [RequireComponent(typeof(UIDocument))]
    public sealed class PoiCardHost : MonoBehaviour
    {
        [Tooltip("The wall whose POIs this card shows")]
        [SerializeField] private WallSession wallSession;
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
        public ResourcesMediaSource Media { get; private set; }

        public ResourcesMediaSource Files => wallSession != null ? MediaOf(CardHost.Of(wallSession).CardSettings ?? new CardSettings()) : Media;

        private ResourcesMediaSource MediaOf(CardSettings settings)
        {
            if (CardContextBuilder.NeedsMediaSource(Media?.Root, settings)) Media = new ResourcesMediaSource(settings.media_resources_path);
            Media.FrameworkDefaults = CardMediaLibraryLookup.Framework;
            Media.WallDefaults = CardMediaLibraryLookup.WallFrom(settings.default_media_library_resources_path);
            return Media;
        }
        public string ShownPoiId { get; private set; }

        private CardOwners _owners;
        public CardAudioCoordinator AudioCoordinator => _owners?.AudioCoordinator;
        public ICardAudio Audio => _owners?.Audio;
        public CardVideoService VideoService => _owners?.Video;
        public ICardVideo Video => VideoService;
        public CardPreviewService PreviewService => _owners?.Preview;
        public ICardPreview Preview => PreviewService;
        public ArPlacementService ArPlacementService => _owners?.ArPlacement;
        public ICardArPlacement ArPlacement => ArPlacementService;

        private CardTapOutside _tapOutside;

        public static System.Func<ICardDemo> DemoFactory { get; set; }
        public static System.Func<ActionRegistry> Actions { get; set; }
        public static System.Action<VisualElement> DressGuideFace { get; set; }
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

        public static bool RunAction(string key, string place, string from) =>
            Actions?.Invoke()?.Run(key, new ActionContext { Place = place ?? "", Host = "card", From = from ?? "" }) ?? false;

        private ICardDemo _demo;
        private ICardDemo Demo => _demo ??= DemoFactory?.Invoke();

        internal CardLocalState State { get; set; }

        internal ICardEvents Events { get; set; } = new LogCardEvents();

        internal CardServices Services { get; set; } = CardServices.Shared;

        internal System.Func<float> Clock { get; set; } = () => Time.unscaledTime;
        private bool _subscribed;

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
            var layer = WorldLayer.Of(wallSession);
            var sheet = layer.Add(WorldRow.Control, () => Sheet != null && Sheet.IsOpen ? ScreenFrame.RectOf(Sheet.Root) : null);
            var mini = layer.Add(WorldRow.Control, () => Mini != null && Mini.Shown ? ScreenFrame.RectOf(Mini.Mini) : null);
            var cover = layer.Add(WorldRow.Control, Cover);
            _unrows = () => { sheet(); mini(); cover(); };
        }

        private System.Action _unrows;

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
            ThemeController.Apply(root);
            Sheet = new PoiCardSheetView(root, BlockRegistry.Shared, CardStyleSheets.InOrder(tokens, cardStyle, blockStyles));
            Sheet.CloseRequested += SelectionEventBus.Clear;
            Sheet.GroupTapped = OpenGalleryFromBar;
            Sheet.Nav.TargetViewed += block => _blocksSeen.Add(block);
            Sheet.Viewer = ViewerOnTheWall;
            Sheet.GuideButtonOn = () => (wallSession?.Config?.guide?.ask?.half_button ?? AskOptions.Floating) != AskOptions.Hidden;
            Sheet.StopChanged += stop => { if (searchUI != null) searchUI.SetTopCoveredByCard(SheetStopRule.CoversScreenTop(stop)); };
            Sheet.Layer.RegisterCallback<GeometryChangedEvent>(_ => Sheet.PlaceBox());
            _tapOutside = new CardTapOutside(() => Clock(), () => wallSession != null ? CardHost.Of(wallSession).CardSettings : null,
                () => (Sheet != null && Sheet.IsOpen) || OnTapHost.Current != null, CloseTheOpenLook);
            _owners = CardOwners.ForWall(gameObject, wallSession, Sheet.Layer, () => Files, () => Clock(), () => Sheet != null && Sheet.IsOpen, OpenAudiosCard);
            _owners.CloseRequested += SelectionEventBus.Clear;
            WireMiniFace();
            OnWall = new CardOnWallView(Sheet);
            Sheet.Flow.Moved += Go;
            Sheet.StopChanged += _ => FlowChanged();
        }

        public CardOnWallView OnWall { get; private set; }

        public bool FlowOn => PeekIsTheMini;

        public CardFlowRule.Place FlowPlace => Sheet == null || !Sheet.IsOpen ? CardFlowRule.Place.Closed : CardFlowRule.Of(Sheet.Stop, OnWall?.Shown == true);

        public void Go(CardFlowRule.Move move) => GoTo(CardFlowRule.Next(FlowPlace, move, Sheet != null && Sheet.Box.OneStop));

        public void GoTo(CardFlowRule.Place place)
        {
            if (Sheet == null || ShownPoiId == null) return;
            if (place == CardFlowRule.Place.Closed) { SelectionEventBus.Clear(); return; }
            bool wall = CardFlowRule.OnWall(place) && (OnWall.Shown || OnWall.Open(wallSession, ShownPoiId, _shownEntries, _shownContext, _shownSettings));
            if (!wall) OnWall.Close();
            Sheet.SetStop(CardFlowRule.StopOf(wall || place != CardFlowRule.Place.Tablet ? place : CardFlowRule.Place.Mini));
            FlowChanged();
        }

        public void ShowAtHalf(string poiId)
        {
            if (SelectionEventBus.CurrentPoiId != poiId) SelectionEventBus.Select(poiId);
            if (Sheet != null && Sheet.IsOpen && ShownPoiId == poiId) GoTo(CardFlowRule.Place.Half);
        }

        public void ShowOnTheWall(string poiId)
        {
            if (SelectionEventBus.CurrentPoiId != poiId) SelectionEventBus.Select(poiId);
            if (Sheet != null && Sheet.IsOpen && ShownPoiId == poiId) GoTo(CardFlowRule.Place.Tablet);
        }

        private void FlowChanged()
        {
            if (Sheet == null) return;
            if (OnWall != null && OnWall.Shown && (!Sheet.IsOpen || Sheet.Stop != SheetStopRule.Stop.Peek)) OnWall.Close();
            Sheet.Flow.Show(FlowOn, FlowPlace);
            Sheet.Slots.Bar.Root.style.display = FlowOn && !CardFlowRule.SectionBarShown(FlowPlace) ? DisplayStyle.None : StyleKeyword.Null;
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
        public bool ReduceMotionShown => _shownContext?.ReduceMotion ?? ProfileReduce;
        private BlockBindContext _shownContext;
        private CardSettings _shownSettings;

        private void CloseTheOpenLook()
        {
            if (Sheet != null && Sheet.IsOpen) Sheet.TapOutside();
            else OnTapHost.Current?.Close();
        }

        public MiniDriver Mini => _owners?.MiniDriver;

        public bool PeekIsTheMini { get; set; }

        private bool MiniHoldsPeek => PeekIsTheMini && Sheet != null && Sheet.Stop == SheetStopRule.Stop.Peek;

        private void WireMiniFace()
        {
            var face = _owners.MiniFace;
            if (face == null) return;
            face.Minimised = () => MiniHoldsPeek;
            face.GuideButtonOn = () => wallSession?.Config?.guide?.ask?.mini_cta ?? true;
        }

        internal void UseAudioService(CardAudioService service)
        {
            _owners.UseAudio(service);
            WireMiniFace();
        }
        internal void UseVideoService(CardVideoService service) => _owners.UseVideo(service);
        internal void UsePreviewService(CardPreviewService service) => _owners.UsePreview(service);
        internal void UseArPlacementService(ArPlacementService service) => _owners.UseArPlacement(service);

        private void OnDestroy() => _owners?.Dispose();

        private void OpenAudiosCard(string poiId)
        {
            if (SelectionEventBus.CurrentPoiId != poiId) SelectionEventBus.Select(poiId);
            else if (Sheet != null && Sheet.Stop == SheetStopRule.Stop.Peek) Sheet.SetStop(SheetStopRule.Stop.Half);
        }

        private Vector3? ViewerOnTheWall()
        {
            var cam = Camera.main;
            if (cam == null || wallSession == null) return null;
            return wallSession.MarkerSpawnRoot.InverseTransformPoint(cam.transform.position);
        }

        public IReadOnlyList<StyleSheet> BlockStyles => blockStyles ?? System.Array.Empty<StyleSheet>();

        private TimeState WallTimeOf()
        {
            var time = WallTimeHost.Of(wallSession);
            return time != null && time.IsReady ? time.State : null;
        }

        private void Show(string poiId)
        {
            var settings = CardHost.Of(wallSession).CardSettings ?? new CardSettings();
            var poi = FindPoi(poiId);
            if (!settings.enabled || poi == null)
            {
                Close();
                return;
            }

            if (Sheet == null || !Sheet.IsOpen || ShownPoiId != poiId) CardPath.Opened(poiId);
            _owners.PointChosen(poiId);
            var service = AppProfile.Service;
            string language = service != null ? service.Language.Lang : "";
            if (language == "") language = WallLanguageRule.Fallback(CardHost.Of(wallSession).Languages);
            _shownLanguage = language;
            var visitor = service?.Resolved.Options.ToScope(language);
            _shownAudience = visitor?.Audience ?? "";
            _shownLength = visitor?.Length ?? "";
            var placeMedia = MediaSetOf(MediaSet.PlacePrefix + poiId);
            var stack = BlockStackBuilder.AddMedia(BlockStackBuilder.Build(poi, settings, BlockRegistry.Shared, FindHost.Of(wallSession).SearchPois, visitor,
                CardHost.Of(wallSession).Languages), poi, placeMedia, settings, BlockRegistry.Shared);
            if (Application.isEditor || Debug.isDebugBuild)
                foreach (var skipped in stack.Skipped) Debug.LogWarning(CardContextBuilder.SkipWarning(poiId, skipped));

            MediaOf(settings);
            var hostParts = new BlockBindContext
            {
                Media = Media, MediaRecords = CardHost.Of(wallSession).MediaRecords, MarkerLook = wallSession.MarkerLook, State = StateOfThisWall(), Events = Events, Services = Services,
                Audio = Audio, Video = Video, Preview = Preview, ArPlacement = ArPlacement, Languages = CardHost.Of(wallSession).Languages, Time = WallTimeOf(),
                PlaceMedia = placeMedia, MediaKit = MediaService.Of(wallSession).Settings, OpenMedia = (record, tile) => OpenMedia(placeMedia, record, tile,
                    string.IsNullOrEmpty(record) ? MediaOrigin.Kind.SeeAll : MediaOrigin.Kind.CardBlock),
            };
            var context = CardContextBuilder.Build(hostParts, poi, FindHost.Of(wallSession).SearchConfig, settings, language,
                AppWords.Table, _shownAudience);
            _shownReduce = ProfileReduce;
            context.ReduceMotion |= _shownReduce;
            (_shownEntries, _shownContext, _shownSettings) = (stack.Entries, context, settings);
            Sheet.Show(stack.Entries, context, CardSheetOptions.OpenStop(settings.container.open_stop), settings.container.half_max_ratio);
            Sheet.Flow.Words(context.Strings?.Get(CardStrings.Keys.WhereWall) ?? "", context.Strings?.Get(CardStrings.Keys.FlowDown) ?? "");
            Sheet.Flow.SetTitle(Sheet.Stack.HeaderView?.TitleText ?? "");
            if (OnWall != null && OnWall.Shown && OnWall.PoiId == poiId) OnWall.Open(wallSession, poiId, stack.Entries, context, settings);
            FlowChanged();
            if (context.Time != null) (_timeChip ??= new CardTimeChip()).Bind(Sheet.Stack, context.Time, context.Strings);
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

        private string _shownLanguage = "", _shownAudience = "", _shownLength = "";
        private bool _shownReduce;
        private ProfileService _profile;

        private static bool ProfileReduce => AppProfile.Service?.Resolved.Motion.Reduce ?? false;

        private void OnProfileChanged()
        {
            var options = AppProfile.Service?.Resolved.Options;
            if ((AppProfile.Service?.Language.Lang ?? _shownLanguage) != _shownLanguage || ProfileReduce != _shownReduce
                || (options?.Audience ?? "") != _shownAudience || (options?.Length ?? "") != _shownLength) Rebind();
        }

        private CardLocalState StateOfThisWall()
        {
            string wallId = FindHost.Of(wallSession).SearchConfig?.wall_id ?? "";
            if (State == null || State.WallId != wallId) State = new CardLocalState(DeviceStateStore.Current, wallId);
            return State;
        }

        private void Close()
        {
            Sheet?.Hide();
            OnWall?.Close();
            LogClose();
            ShownPoiId = null;
            ShowMark.Clear();
            _owners?.MiniFace?.Place("", "", "", "", null);
            _owners?.CardClosed();
        }

        private void LogClose()
        {
            if (ShownPoiId == null) return;
            AppMetrics.Log("card", "close", ShownPoiId, (Clock() - _openedAt) * 1000.0, _blocksSeen.Count);
        }
        private float _openedAt;
        private readonly HashSet<string> _blocksSeen = new HashSet<string>();

        private void OnNewVisitor()
        {
            SelectionEventBus.Clear();
            State = null;
        }

        private void OnWallDataChanged()
        {
            Rebind();
            ApplyDemo();
        }

        public void Rebind()
        {
            if (ShownPoiId == null || Sheet == null) return;
            var scroll = Sheet.Stack.Scroll;
            var offset = scroll.scrollOffset;
            Show(ShownPoiId);
            scroll.scrollOffset = offset;
            int ticks = 0;
            scroll.schedule.Execute(() => scroll.scrollOffset = offset).Every(0).Until(() => ticks++ >= 2);
        }

        private void ApplyDemo() => Demo?.Apply(CardHost.Of(wallSession).CardSettings, FindHost.Of(wallSession).SearchPois,
            CardDemoRule.IsAllowed(Application.isEditor, Debug.isDebugBuild), ShownPoiId, Show, Sheet);

        private void Update()
        {
            if (Sheet == null) return;
            Sheet.Root.style.display = MiniHoldsPeek && _owners?.MiniDriver?.Shown == true ? DisplayStyle.None : DisplayStyle.Flex;
            _tapOutside.Poll(Pointer.current);
            if (ScreenRouter.Current?.OwnsBackKey != true && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Sheet.Back();
            _owners?.MiniDriver?.Tick();
            OnWall?.KeepOnTop();
        }

        public bool HandleScreenTap(Vector2 down, Vector2 up, float downTime, float upTime) => _tapOutside.HandleScreenTap(down, up, downTime, upTime);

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

        public POIData Place(string id) => FindPoi(id);

        public IReadOnlyList<POIData> Places => wallSession != null ? (IReadOnlyList<POIData>)FindHost.Of(wallSession).SearchPois : System.Array.Empty<POIData>();
        public CardSettings Settings => wallSession != null ? CardHost.Of(wallSession).CardSettings : null;
        public IReadOnlyList<MediaRecord> MediaRecords => wallSession != null ? CardHost.Of(wallSession).MediaRecords : System.Array.Empty<MediaRecord>();
        public MediaSet MediaSetOf(string subject) =>
            wallSession != null ? MediaService.Of(wallSession).SetOf(subject) : MediaSet.Empty;

        public bool OpenMedia(MediaSet set, string record, VisualElement tile, MediaOrigin.Kind way = MediaOrigin.Kind.CardBlock) =>
            wallSession != null && MediaService.Of(wallSession).Open(set, record, new MediaOrigin(CardShowTargets.Here(this), tile, "", way));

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

        public void ShowAt(string poiId, string blockKey)
        {
            if (SelectionEventBus.CurrentPoiId != poiId) SelectionEventBus.Select(poiId);
            if (Sheet == null || !Sheet.IsOpen || string.IsNullOrEmpty(blockKey)) return;
            Sheet.Root.schedule.Execute(() => Sheet.ScrollToBlock(blockKey, "")).ExecuteLater(120);
        }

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

        public event System.Action<ShowFact> Showed;
        public CardShowMark ShowMark { get; } = new CardShowMark();
        private Coroutine _showing;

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
