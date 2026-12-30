// The POI Detail Card's Phase A harness: one gallery entry at once.
// Assets/Dev/CardGallery (not in Build Settings): one CardGalleryDefinitions entry on the real PoiCardSheetView over the whole screen, as the app hosts it; Left / Right step the entries in Play Mode, X or a drag below peek closes, Space reopens; CardGalleryTests drive Show(index). PlaceMedia: the media set ShowPoi gives; a tile's or a story picture's tap lands in OpenedMedia (no Media service here).
// Pictures, words and the card's memory are made in memory (no wall folder); the AR placement has no world container here, so it places nothing (U-MD-3D-WORLD).
// AsTheApp: the app's own parts around the card (demo = app, U-KIT-LAYERS-2): the head's map and ⌄ at the card's place (CardFlowHeader, as
// PoiCardHost.FlowChanged shows it), the guide's panel over the hero at Half and Full (GuidePanelView, as GuidePanelHost puts it) holding Azu,
// so the bar's lit Guide is the ✦ (AvatarSlots, one Azu).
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
        // the wall under the card, as the glass source (U-KIT-LAYERS W4): the card's one glass sees a wall here as in the app
        public TsGlassSource Wall { get; private set; }
        public const string StockWall = "TileStories/CardMedia/pictures/azulejo_blue";
        public int Index { get; private set; }
        public MemoryCardStateStore StateStore { get; } = new();
        public CardLocalState State { get; }
        public ICardEvents Events { get; set; } = new LogCardEvents();
        public CardServices Services { get; set; } = CardServices.Shared;
        public string Language { get; set; } = "en";
        public string Audience { get; set; } = "expert";
        public System.Collections.Generic.IReadOnlyList<string> Languages { get; set; }


        public ManualVideoOutput VideoOutput { get; } = new();
        public MediaVideoService VideoService { get; private set; }
        public bool AutoAdvanceVideo { get; set; } = true;
        private readonly MediaPlayback _playback = new MediaPlayback();

        public MediaPreviewStage PreviewStage { get; private set; }
        public MediaPreviewService PreviewService { get; private set; }

        public ManualArWall ArWall { get; } = new();
        public ArPlacementService ArPlacementService { get; private set; }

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
            Wall = new TsGlassSource { name = "card-gallery-wall", Covers = true, pickingMode = PickingMode.Ignore };
            Wall.StretchToParentSize();
            root.Add(Wall);
            ShowWall(Resources.Load<Texture2D>(StockWall));
            Frame = new VisualElement { name = "card-gallery-frame", pickingMode = PickingMode.Ignore }; // the screen, as the app's card host
            Frame.StretchToParentSize();
            root.Add(Frame);
            Sheet = new PoiCardSheetView(Frame, BlockRegistry.Shared, CardStyleSheets.InOrder(cardStyle, blockStyles));
            Sheet.Root.style.transitionDuration = new StyleList<TimeValue>(new System.Collections.Generic.List<TimeValue> { new TimeValue(0f) });
            VideoService = new MediaVideoService(VideoOutput, () => Media);
            _playback.Play(VideoService);
            PreviewStage = GetComponent<MediaPreviewStage>() != null ? GetComponent<MediaPreviewStage>() : gameObject.AddComponent<MediaPreviewStage>();
            PreviewService = new MediaPreviewService(PreviewStage, () => Media);
            ArPlacementService = new ArPlacementService(ArWall, () => Media, null);
            Sheet.StopChanged += _ => ShowAsTheApp();
            Sheet.CloseRequested += () =>
            {
                Sheet.Hide();
                VideoService.CardClosed();
                PreviewService.ReleaseAll();
                ArPlacementService.Remove();
            };
            if (stepsBlockEntries) Show(0);
        }

        public void ShowWall(Texture picture)
        {
            if (picture != null) Wall.Show(picture, new Vector4(1f, 1f, 0f, 0f), new Vector4(1f, 1f, 1f, 0f));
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
            wall.pois.Add(poi);
            Sheet.Viewer = () => viewer;
            ArPlacementService.Remove();
            var stack = BlockStackBuilder.AddMedia(BlockStackBuilder.Build(poi, settings, BlockRegistry.Shared, wall.pois, null, wall.langs), poi,
                PlaceMedia, settings, BlockRegistry.Shared);
            OpenedMedia = "";
            var hostParts = new BlockBindContext
            {
                MarkerLook = MarkerVisualSettings.Resolve(wall, null), Media = Media, State = State, Events = Events, Services = Services,
                Video = VideoService, Preview = PreviewService, ArPlacement = ArPlacementService,
                PlaceMedia = PlaceMedia, MediaRecords = CardGalleryDefinitions.StoryRecords(), OpenMedia = (record, tile) => OpenedMedia = record,
            };
            var context = CardContextBuilder.Build(hostParts, poi, wall, settings, Language, Words, Audience);
            Sheet.Hide();
            Sheet.Show(stack.Entries, context, SheetStopRule.Stop.Peek, settings.container.half_max_ratio);
            Sheet.SetStop(stop);
            _placeName = PlaceText.Name(poi, context.At);
            ShowAsTheApp();
            VideoService.CardShown(poi.id);
        }

        public bool AsTheApp { get; set; }
        public TileStories.Guide.GuidePanelView Guide { get; private set; }

        private readonly AvatarSlots _slots = new();
        private string _placeName = "";

        private void ShowAsTheApp()
        {
            if (!AsTheApp || Sheet == null) return;
            var place = CardFlowRule.Of(Sheet.Stop, false);
            Sheet.Flow.Show(true, place);
            Sheet.Slots.Bar.Root.style.display = !CardFlowRule.SectionBarShown(place) ? DisplayStyle.None : StyleKeyword.Null;
            if (Guide == null)
            {
                Guide = new TileStories.Guide.GuidePanelView(TileStories.Guide.GuidePanelPlace.Card) { RoomCap = () => Sheet?.HeroPieceRoom ?? float.NaN };
                TileStories.Guide.MascotProfile.Dress(Guide.Avatar.Face);
            }
            bool up = place == CardFlowRule.Place.Half || place == CardFlowRule.Place.Full;
            Sheet.SetHeroPiece(up ? Guide : null, Guide.Head, Guide.FocusAsk, true);
            if (up)
            {
                Guide.Show(new TileStories.Guide.GuidePanelState
                {
                    PlaceName = _placeName, Minutes = 3,
                    Context = new TileStories.Guide.AskContext { Screen = TileStories.Guide.AskContextRule.ScreenCard },
                });
                Guide.FitCard();
            }
            _slots.Clear();
            _slots.Put(AvatarSlots.Panel, Guide.Avatar);
            _slots.Put(AvatarSlots.Bar, Sheet.Slots.Bar.Guide);
            _slots.Hold(up ? Guide.Avatar : Sheet.Slots.Bar.Guide);
        }

        private void Update()
        {
            if (AutoAdvanceVideo && VideoService != null) AdvanceVideo(Time.unscaledDeltaTime);
            var keyboard = Keyboard.current;
            if (keyboard == null || Sheet == null || !stepsBlockEntries) return;
            if (keyboard.rightArrowKey.wasPressedThisFrame) Show(Index + 1);
            if (keyboard.leftArrowKey.wasPressedThisFrame) Show(Index - 1);
            if (keyboard.spaceKey.wasPressedThisFrame) Show(Index);
        }
    }
}
