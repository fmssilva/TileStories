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
    // Phase A harness of the POI Detail Card (Assets/Dev/CardGallery, excluded from Build Settings): shows one
    // CardGalleryDefinitions entry at a time on the real PoiCardSheetView, inside a phone-width frame (the shared
    // PanelSettings' reference width). Left / Right arrows step through the entries in Play Mode; the X or a drag
    // below peek closes the card and Space reopens the entry. CardGalleryTests drive Show(index) directly.
    // PlaceMedia: the media set ShowPoi gives the shown place (its Best of; null = none, every entry); a media tile's tap lands in
    // OpenedMedia (no Media service in Phase A).
    [RequireComponent(typeof(UIDocument))]
    public sealed class CardGalleryHarness : MonoBehaviour
    {
        [SerializeField] private StyleSheet tokens;
        [SerializeField] private StyleSheet cardStyle;
        [SerializeField] private StyleSheet[] blockStyles;
        // Off in a scene where another harness steps its own list over this card (the navigation gallery): this one then shows nothing
        // by itself and leaves the arrow keys alone
        [SerializeField] private bool stepsBlockEntries = true;

        // The words the gallery card reads: the app's table (the framework's word files), under each fabricated wall's own wording
        public WordTable Words => AppWords.Table;

        // The block stylesheets this harness adds (the same list as the wall scene's PoiCardHost; a test checks both)
        public System.Collections.Generic.IReadOnlyList<StyleSheet> BlockStyles => blockStyles ?? System.Array.Empty<StyleSheet>();

        public PoiCardSheetView Sheet { get; private set; }
        // The gallery's pictures, made in memory (no wall folder in Phase A); counted, so tests see what a card holds
        public CardGalleryMedia Media { get; } = new();
        public TileStories.Media.MediaSet PlaceMedia { get; set; }
        public string OpenedMedia { get; private set; } = "";
        public VisualElement Frame { get; private set; }
        public int Index { get; private set; }
        // What the gallery card remembers (answers, votes, revealed blocks): in memory, so a run never touches the developer's
        // saved answers; every entry is its own POI, so no two entries share an answer
        public MemoryCardStateStore StateStore { get; } = new();
        public CardLocalState State { get; }
        // Where the gallery card reports what the visitor did (a test hands its own to see the events)
        public ICardEvents Events { get; set; } = new LogCardEvents();
        // The services the gallery card's blocks may ask for: the app's shared registry, like the wall's card (a test hands its own)
        public CardServices Services { get; set; } = CardServices.Shared;
        // The visitor's language for the next ShowPoi (Phase A shows one language at a time; English unless a test says otherwise)
        public string Language { get; set; } = "en";
        // The audience the gallery card's words are read for (the framework's first)
        public string Audience { get; set; } = "expert";
        // The languages the gallery wall offers (null = the gallery's own wall: English only, so no language chip). The chip's tests set two
        public System.Collections.Generic.IReadOnlyList<string> Languages { get; set; }

        // The gallery card's audio (_3.1 step 9A): the SAME service, coordinator and Mini as the wall's card, over a silent
        // ManualAudioOutput and a clock of its own. Audio time moves only through AdvanceAudio (a test) or, while AutoAdvanceAudio is on,
        // with real time (the developer looking at the gallery); every clip is a silent in-memory one (CardGalleryDefinitions.Clips)
        public ManualAudioOutput AudioOutput { get; } = new();
        public CardAudioService AudioService { get; private set; }
        public CardAudioCoordinator AudioCoordinator { get; private set; }
        public MiniDriver Mini { get; private set; }
        // What starting an audio does while another plays (the wall's audio_when_another_starts)
        public string AudioMode { get; set; } = CardOptions.AudioSwitch;
        public bool AutoAdvanceAudio { get; set; } = true;
        private float _audioClock;
        private CardSettings _shownSettings = new();

        // The gallery card's video (_3.1 step 9B): the SAME service as the wall's card, kept with the audio to the harness's own one playback
        // (MediaPlayback: no wall, so no MediaService), over a ManualVideoOutput that
        // decodes nothing. Video time moves only through AdvanceVideo (a test) or, while AutoAdvanceVideo is on, with real time; the clips are
        // the small generated files of CardGalleryDefinitions.Videos
        public ManualVideoOutput VideoOutput { get; } = new();
        public CardVideoService VideoService { get; private set; }
        public bool AutoAdvanceVideo { get; set; } = true;
        private readonly MediaPlayback _playback = new MediaPlayback();

        // The gallery card's 3D/360 previews (_3.1 step 10A.2b.2): the SAME CardPreviewStage/CardPreviewService as the wall's
        // card (a `default:` model resolves through the real Framework library regardless of media source, so the gallery
        // proves the same seam production uses -- no fake stage here, unlike Audio/Video's ManualOutput)
        public CardPreviewStage PreviewStage { get; private set; }
        public CardPreviewService PreviewService { get; private set; }

        // The gallery card's AR placement (_3.1 step 10B.1): the SAME ArPlacementService as the wall's card over a ManualArWall (localised
        // unless a test says otherwise, its frame at the world origin); every entry shown starts with nothing placed
        public ManualArWall ArWall { get; } = new();
        public ArPlacementService ArPlacementService { get; private set; }

        // `seconds` of audio time pass: the output's clip moves on, the fade's clock too, and the service takes its step
        public void AdvanceAudio(float seconds)
        {
            _audioClock += seconds;
            AudioOutput.Advance(seconds);
            AudioService.Tick();
        }

        // `seconds` of video time pass: the output's clip moves on (its first frame arrives) and the service takes its step
        public void AdvanceVideo(float seconds)
        {
            VideoOutput.Advance(seconds);
            VideoService.Tick();
        }

        public CardGalleryHarness() => State = new CardLocalState(StateStore, "gallery");

        private void Start() => EnsureBuilt();

        // Build the frame and the sheet once (tests may call it before Start)
        public void EnsureBuilt()
        {
            if (Sheet != null) return;
            var document = GetComponent<UIDocument>();
            var root = document.rootVisualElement;
            // - the app theme, exactly as on the wall's card (PoiCardHost)
            ThemeController.Apply(root);
            // - a phone-width column in the middle: the panel's own reference width, whatever the Game view's shape
            Frame = new VisualElement { name = "card-gallery-frame", pickingMode = PickingMode.Ignore };
            Frame.style.position = Position.Absolute;
            Frame.style.top = 0;
            Frame.style.bottom = 0;
            Frame.style.width = document.panelSettings.referenceResolution.x;
            Frame.style.left = new Length(50, LengthUnit.Percent);
            Frame.style.translate = new Translate(new Length(-50, LengthUnit.Percent), 0);
            root.Add(Frame);
            Sheet = new PoiCardSheetView(Frame, BlockRegistry.Shared, CardStyleSheets.InOrder(tokens, cardStyle, blockStyles));
            // - Phase A checks LAYOUT: the sheet jumps to its stop (no height animation for a measurement to race after a
            //   slow first frame); the motion itself is the real scene's to test (PoiCardSceneTests)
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
            // - the gallery has no wall to select a point on: the Mini's tap shows the current entry again
            AudioCoordinator.Mini.OpenRequested += _ => Show(Index);
            // - the language chip: the gallery card is shown again in the language it names
            VideoService = new CardVideoService(VideoOutput, () => Media);
            _playback.Play(AudioService);
            _playback.Play(VideoService);
            PreviewStage = GetComponent<CardPreviewStage>() != null ? GetComponent<CardPreviewStage>() : gameObject.AddComponent<CardPreviewStage>();
            PreviewService = new CardPreviewService(PreviewStage, () => Media);
            ArPlacementService = new ArPlacementService(ArWall, () => Media);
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
            // - the shown blocks unbind first (a gyro panorama gives the attitude sensor back), like PoiCardHost.Close on switch-off
            Sheet?.Hide();
            _playback.Dispose();
            VideoService?.CardClosed();
            VideoOutput.Release();
            PreviewService?.ReleaseAll();
            ArPlacementService?.Dispose();
            ArWall.Dispose();
        }

        // Show entry `index` at its own stop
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

        // Show any POI of a fabricated wall at `stop` (an entry's own, or one a test builds: the gated question's card)
        public void ShowPoi(POIData poi, WallConfigData wall, Vector3? viewer, SheetStopRule.Stop stop)
        {
            EnsureBuilt();
            var settings = wall.card_settings;
            _shownSettings = settings;
            // - as on a real wall, the shown POI is one of the wall's POIs (wall_locator lays it among them)
            wall.pois.Add(poi);
            Sheet.Viewer = () => viewer;
            ArPlacementService.Remove();
            var stack = BlockStackBuilder.AddMedia(BlockStackBuilder.Build(poi, settings, BlockRegistry.Shared, wall.pois, null, wall.langs), poi,
                PlaceMedia, settings, BlockRegistry.Shared);
            OpenedMedia = "";
            // - the shown language is the gallery's own (Language); the rest is decided as on the wall's card (CardContextBuilder)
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
