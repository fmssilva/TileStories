// The POI Detail Card's Phase A harness: one gallery entry at once.
// Assets/Dev/CardGallery (not in Build Settings): one CardGalleryDefinitions entry on the real PoiCardSheetView in a phone-width frame; Left / Right step the entries in Play Mode, X or a drag below peek closes, Space reopens; CardGalleryTests drive Show(index). PlaceMedia: the media set ShowPoi gives (a tile's tap lands in OpenedMedia: no Media service here).
// Pictures, words and the card's memory are made in memory (no wall folder); the AR placement has no world container here, so it places nothing (U-MD-3D-WORLD).
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class CardGalleryHarness : MonoBehaviour
    {
        [SerializeField] private StyleSheet tokens;
        [SerializeField] private StyleSheet cardStyle;
        [SerializeField] private StyleSheet[] blockStyles;
        [SerializeField] private bool stepsBlockEntries = true;

        public WordTable Words => AppWords.Table;

        public System.Collections.Generic.IReadOnlyList<StyleSheet> BlockStyles => blockStyles ?? System.Array.Empty<StyleSheet>();

        public PoiCardSheetView Sheet { get; private set; }
        public CardGalleryMedia Media { get; } = new();
        public TileStories.Media.MediaSet PlaceMedia { get; set; }
        public string OpenedMedia { get; private set; } = "";
        public VisualElement Frame { get; private set; }
        public int Index { get; private set; }
        public MemoryCardStateStore StateStore { get; } = new();
        public CardLocalState State { get; }
        public ICardEvents Events { get; set; } = new LogCardEvents();
        public CardServices Services { get; set; } = CardServices.Shared;
        public string Language { get; set; } = "en";
        public string Audience { get; set; } = "expert";
        public System.Collections.Generic.IReadOnlyList<string> Languages { get; set; }

        public ManualAudioOutput AudioOutput { get; } = new();
        public CardAudioService AudioService { get; private set; }
        public CardAudioCoordinator AudioCoordinator { get; private set; }
        public MiniDriver Mini { get; private set; }
        public string AudioMode { get; set; } = CardOptions.AudioSwitch;
        public bool AutoAdvanceAudio { get; set; } = true;
        private float _audioClock;
        private CardSettings _shownSettings = new();

        public ManualVideoOutput VideoOutput { get; } = new();
        public CardVideoService VideoService { get; private set; }
        public bool AutoAdvanceVideo { get; set; } = true;
        private readonly MediaPlayback _playback = new MediaPlayback();

        public CardPreviewStage PreviewStage { get; private set; }
        public CardPreviewService PreviewService { get; private set; }

        public ManualArWall ArWall { get; } = new();
        public ArPlacementService ArPlacementService { get; private set; }

        public void AdvanceAudio(float seconds)
        {
            _audioClock += seconds;
            AudioOutput.Advance(seconds);
            AudioService.Tick();
        }

        public void AdvanceVideo(float seconds)
        {
            VideoOutput.Advance(seconds);
            VideoService.Tick();
        }

        public CardGalleryHarness() => State = new CardLocalState(StateStore, "gallery");

        private void Start() => EnsureBuilt();

        public void EnsureBuilt()
        {
            if (Sheet != null) return;
            var document = GetComponent<UIDocument>();
            var root = document.rootVisualElement;
            ThemeController.Apply(root);
            Frame = new VisualElement { name = "card-gallery-frame", pickingMode = PickingMode.Ignore };
            Frame.style.position = Position.Absolute;
            Frame.style.top = 0;
            Frame.style.bottom = 0;
            Frame.style.width = document.panelSettings.referenceResolution.x;
            Frame.style.left = new Length(50, LengthUnit.Percent);
            Frame.style.translate = new Translate(new Length(-50, LengthUnit.Percent), 0);
            root.Add(Frame);
            Sheet = new PoiCardSheetView(Frame, BlockRegistry.Shared, CardStyleSheets.InOrder(tokens, cardStyle, blockStyles));
            Sheet.Root.style.transitionDuration = new StyleList<TimeValue>(new System.Collections.Generic.List<TimeValue> { new TimeValue(0f) });
            AudioService = new CardAudioService(AudioOutput, () => Media, () => _audioClock, () => CardOptions.QueuesAudio(AudioMode));
            var miniShell = new TsMini { name = "poi-card-mini" };
            miniShell.AddToClassList("ts-card");
            miniShell.AddToClassList("ts-theme-default");
            miniShell.AddToClassList("poi-card-mini");
            miniShell.style.display = UnityEngine.UIElements.DisplayStyle.None;
            Sheet.Layer.Add(miniShell);
            Mini = new MiniDriver(miniShell);
            var miniFace = new CardMiniFace(AudioService);
            Mini.Add(miniFace);
            miniFace.Changed += Mini.Tick;
            AudioCoordinator = new CardAudioCoordinator(AudioService, miniFace, () => _shownSettings, () => Sheet.IsOpen);
            AudioCoordinator.Mini.OpenRequested += _ => Show(Index);
            VideoService = new CardVideoService(VideoOutput, () => Media);
            _playback.Play(AudioService);
            _playback.Play(VideoService);
            PreviewStage = GetComponent<CardPreviewStage>() != null ? GetComponent<CardPreviewStage>() : gameObject.AddComponent<CardPreviewStage>();
            PreviewService = new CardPreviewService(PreviewStage, () => Media);
            ArPlacementService = new ArPlacementService(ArWall, () => Media, null);
            Sheet.CloseRequested += () =>
            {
                Sheet.Hide();
                AudioCoordinator.CardClosed();
                VideoService.CardClosed();
                PreviewService.ReleaseAll();
                ArPlacementService.Remove();
            };
            if (stepsBlockEntries) Show(0);
        }

        private void OnDestroy()
        {
            Sheet?.Hide();
            _playback.Dispose();
            VideoService?.CardClosed();
            VideoOutput.Release();
            PreviewService?.ReleaseAll();
            ArPlacementService?.Dispose();
            ArWall.Dispose();
        }

        public void Show(int index)
        {
            EnsureBuilt();
            var entries = CardGalleryDefinitions.All;
            Index = (index % entries.Count + entries.Count) % entries.Count;
            var entry = entries[Index];
            var wall = CardGalleryDefinitions.Taxonomy();
            entry.WallSetup?.Invoke(wall);
            if (Languages != null) wall.langs = WallLanguageRule.Of(Languages);
            ShowPoi(CardGalleryDefinitions.Poi(entry), wall, entry.Viewer, entry.Stop);
        }

        public void ShowPoi(POIData poi, WallConfigData wall, Vector3? viewer, SheetStopRule.Stop stop)
        {
            EnsureBuilt();
            var settings = wall.card_settings;
            _shownSettings = settings;
            wall.pois.Add(poi);
            Sheet.Viewer = () => viewer;
            ArPlacementService.Remove();
            var stack = BlockStackBuilder.AddMedia(BlockStackBuilder.Build(poi, settings, BlockRegistry.Shared, wall.pois, null, wall.langs), poi,
                PlaceMedia, settings, BlockRegistry.Shared);
            OpenedMedia = "";
            var hostParts = new BlockBindContext
            {
                MarkerLook = MarkerVisualSettings.Resolve(wall, null), Media = Media, State = State, Events = Events, Services = Services,
                Audio = AudioService, Video = VideoService, Preview = PreviewService, ArPlacement = ArPlacementService,
                PlaceMedia = PlaceMedia, OpenMedia = (record, tile) => OpenedMedia = record,
            };
            var context = CardContextBuilder.Build(hostParts, poi, wall, settings, Language, Words, Audience);
            Sheet.Hide();
            Sheet.Show(stack.Entries, context, SheetStopRule.Stop.Peek, settings.container.half_max_ratio);
            Sheet.SetStop(stop);
            AudioCoordinator.CardShown(poi.id, context.Strings);
            VideoService.CardShown(poi.id);
        }

        private void Update()
        {
            Mini?.Tick();
            if (AutoAdvanceAudio && AudioService != null) AdvanceAudio(Time.unscaledDeltaTime);
            if (AutoAdvanceVideo && VideoService != null) AdvanceVideo(Time.unscaledDeltaTime);
            var keyboard = Keyboard.current;
            if (keyboard == null || Sheet == null || !stepsBlockEntries) return;
            if (keyboard.rightArrowKey.wasPressedThisFrame) Show(Index + 1);
            if (keyboard.leftArrowKey.wasPressedThisFrame) Show(Index - 1);
            if (keyboard.spaceKey.wasPressedThisFrame) Show(Index);
        }
    }
}
