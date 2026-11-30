# Unity structure for the decided Lab (proposal A, 2026-11-30)

Read-only proposal. Nothing in the Unity project or the guides was changed. "(inferred)" marks a judgement not read on disk.
"(verified)" marks a claim checked on disk for this report.

## 0. The proposal in twelve lines

1. Folders stay **by domain** (10-structure 1.4) inside the existing `Framework/Runtime`, with the **UI by render target** (1.5):
   a domain's code lives in `Runtime/<Domain>/`, its views in `Runtime/UI/Screen/<Domain>/`, `UI/World/...` or `UI/Blocks/...`.
2. Every domain folder has the same shape: `Data/` (records the POI Editor writes), `Rules/` (pure C#, the Lab's `*-plan.js`,
   EditMode-tested), the runtime pieces at the domain root (one state, runners, a thin `<Domain>Host`), and `World/` for what it
   places in the AR world that is not UI (meshes, LineRenderers, URP Volumes, Timeline bindings).
3. The 13 domains get a **fixed order** (rank 0 Services ... rank 13 App shell). A domain may read any domain below it, never above.
4. **Upward needs go through registries owned by the lower domain** (the `LivingRoomBlocks` pattern, generalised): the ✦ menu, Ask's
   tools, the card's block kinds, the welcome's doors, the suggestion offers, the markers' presence layers, the time control's offers.
5. **Assemblies: "A+"** (recommended): keep one domain assembly `TileStories`, and split out only the boundaries that are real today:
   `TileStories.Services` (rank 0, references nothing of the project), `TileStories.DevTools` (Editor + development builds only),
   `TileStories.Session.Netcode` (package isolation, block 9). The domain order inside `TileStories` is held by one source-scan test
   (`DomainOrderTests`, the `UiRenderTargetGuardTests` pattern with a shrinking allow-list). B (one asmdef per domain) stays a
   mechanical later step, with named triggers.
6. **Per-domain namespaces** (`TileStories.Time`, `TileStories.Time.Data`, ...) make the order scannable and B mechanical.
7. Services hold state roots, saves, profile and scope cells, motion, words and language, audio, voice, speech, media records, the
   one look system, the event schema and logging. The App shell (rank 13) holds the router, the screens and the composition rig.
8. Data: keep **one `config.json` per wall** (sections mirror the Lab's `D.wall.*`) plus an **`app.json`** for the App tab; Unity
   assets (Timeline, prefabs, VoiceSets, MapLayerAssets) are what Unity's own tools author, named from JSON by key.
9. Media and voice packs move from `Resources/` to **Addressables** (rule 20-code-quality); `Resources/` keeps only boot-time assets.
10. Existing code: one **restructure block 0** (moves, splits, renames, namespaces; no behaviour change; tests green) before block 1.
11. Packages to add: Addressables, Timeline, Splines, UGS Analytics (+ Core), Localization (decision), Netcode for GameObjects +
    Transport (+ Relay) at block 9, Cinemachine for the film form (inferred, block 5).
12. Nine decisions only the developer can take are at the end (section 8).

---

## 1. The big picture

### 1.1 The rules this structure keeps

- **Domain first, render target second.** `Runtime/<Domain>/` owns data, rules and runtime; views sit in the UI folder of their
  render target (10-structure 1.5) but carry their **domain's namespace**, so the order test sees them as part of their domain.
- **Lowest owner, one home.** A record has one `Data/` home; a rule sits in the lowest folder that owns it: a domain-wide rule in
  `<Domain>/Rules/`, a feature's rule beside its runtime in the feature sub-folder (as `Blocks/Audio/` does today).
- **The order (section 2.3)** is a total order of the §1 arrows of `_4.11`. Two arrows are added because the decided features need
  them: **Card -> Map** (the card's Today Map reads `place.today.at` through `StaticMapProjection`) and **Guide -> Time** (a tour
  step sets the years, 3.3.8's stop picker). Neither creates a cycle.
- **Data is inert and exempt.** Files under any `Data/` (namespace `TileStories.<Domain>.Data`) may reference any other `*.Data`
  namespace, because the wall's file root (`WallConfigData`) composes every domain's section. Rules, runtime and views follow the order.
- **Registries carry upward needs.** A lower domain owns `XRegistry.Shared`; a higher domain or an app registers into it at start
  (`[RuntimeInitializeOnLoadMethod]` + `[InitializeOnLoadMethod]`, idempotent), as `LivingRoomBlocks.Register` does today (verified).
- **One host per domain in the wall scene.** Each domain has one thin `<Domain>Host` MonoBehaviour; the framework ships one
  `TileStoriesRig.prefab` holding them all, so a wall scene is the rig + its tracker (Unity's normal way: components and serialized
  references, 20-code-quality "no single class owns everything"). `WallSession` raises lifecycle events (Loaded, Localised, Lost,
  Unloaded) and stops naming anything above the wall (today it names `PoiCardHost` and five DevTools spawners, verified by grep).
- **Lab-only stays out.** The console scenes, the self-test, the preview bar, the long wall, the keyboard and mic stand-ins and the
  phone frames have no Unity part (PROTOTYPE_STRUCTURE "Lab-only"); each console scene becomes a PlayMode test.

### 1.2 The tree (target, folder level, one line each)

- Assets/
  - Framework/  -- code and defaults that behave the same for every wall; never names an app (10-structure 1.1)
    - Runtime/  -- ships to the device
      - TileStories.asmdef  -- the domain assembly: ranks 1-13 and every view; refs TileStories.Services, LookKit, packages
      - AssemblyInfo.cs  -- InternalsVisibleTo for the test assemblies
      - Services/  -- rank 0, the shared ground every domain reads; reads nothing of the project
        - TileStories.Services.asmdef  -- refs Addressables (+ Localization if adopted); no project reference
        - Data/  -- shared record primitives: Profiled<T>, OwnValue<T>, ShownTags, MediaRef, TimeTag, LocalizedText (T, TAud)
        - Saves/  -- the device's visitor store: DeviceStateStore, IVisitorStore, PlayerPrefs / memory / file stores
        - Profile/  -- the visitor's profile (audience, depth, style, mode, language, text size, motion), ProfileValues (scope cells), ProfileResolver, ShownRule, VariesByAttribute
        - Motion/  -- ReduceMotionRule, MotionService, the motion kinds (play, fade, cut, still, off)
        - Words/  -- the app's words and the language: word tables, the source chain (wall -> app -> framework), LanguageService, LanguagePack, formatting, Terms
        - Audio/  -- the sound seams and policy: IAudioOutput, UnityAudioOutput, VttRule, AudioSpeedRule, AudioTimeRule, interruption, output route, SoundMixRule
        - Voice/  -- the recorded voice: VoiceSet asset, VoiceLineKey (FNV-1a of lang|text), GuideVoiceResolver, GuideVoiceService (guide and cameos)
        - Speech/  -- speech to text: ITranscriber, VoiceStateMachine, the platform transcribers
        - Media/  -- MediaRecord, MediaLibrary, MediaReadyRule, MediaLadderRule, IMediaSource + Addressables / Resources sources, ScopedMediaSource, StockMediaLibrary
        - Effects/  -- the one look system: EffectDefinition (looks by kind, time of day included), EffectUse, EffectLookRule (Calm / Reduced / still)
        - Haptics/  -- UI sounds and haptics per event (App 1.4)
        - Events/  -- the one event schema the study measures: AppEvent, IAppEvents (raise), LogAppEvents (the default sink)
        - Web/  -- IUrlOpener (maps, Street View, Learn more), the form post seam the outbox uses
        - Logging/  -- DevLog and LogDomain
      - Wall/  -- rank 2: the wall in AR: its file, places, zones, tracking, the markers' pipeline, selection, On tap, Wall Life
        - Data/  -- WallConfigData (the file root), POIData, ZoneData, the marker system's settings, CaptionAnchor, StandingSpot, ConditionScale
        - Rules/  -- pure: positions, palettes, hierarchy, visual resolver, overlap and displacement, clusters, stats, wall axis, sections, tap slop, place numbers
        - Tracking/  -- IWallTracker, ImmersalWallTracker, MockLocalizationProvider, WallArSurface, the AR zoom
        - Markers/  -- LODController, MarkerPresenter (one presence per marker; layers registered by Time, Search, Games)
        - World/  -- Wall Life: EffectDirector playing uses on the wall, the wall's file hosts, UnderRiverLayer
      - Time/  -- rank 3: the wall's axes, one TimeState a wall, the day's looks, the time glass
        - Data/  -- WallTimeDefinition, TimeAxisDefinition (kind Years or Day), TimeStop, TimeHighlight, TimeLoupeSettings
        - Rules/  -- TimeRule, PlaceTimeRule, LifeLine, ParseDate, TimeValidator, SolarRule, DuskRule, TimeLoupeRule, WhatChangedRule
        - World/  -- WallTimeLayer (time on the wall: markers' presence, uses with a When), DayLookVolume, TimePatch, the night floor
      - Geo/  -- rank 4, the map: the wall in the world, today's spots, map layers, the way
        - Data/  -- WallGeoreference, ControlPoint, MapLayerAsset (baked in the Editor)
        - Rules/  -- GeoWarp, GeoToWall, WallToGeo, StripCameraProjection, YouAreHereRule, GeoDirectionRule, MapsHandoffRule, StaticMapProjection, CityMapRule, PlaceFateRule
        - World/  -- MapLayerView (draped layers), CityMassingView (footprints with heights, a few cm proud of the wall)
      - Card/  -- rank 5 (today Runtime/Blocks/): the card's blocks, ontology, navigation, media players, lenses
        - Data/  -- CardSettings, POICardData, BlockInstanceData (today Core/CardConfigData.cs)
        - Rules/  -- the card-wide pure rules (sheet stops, hero, actions, related, reading time ...)
        - Navigation/, Elements/, Audio/, Video/, Preview/, Ar/, State/  -- the existing feature folders, each its rules + its owner
        - Lenses/  -- the audiences' lenses on a card (3.3.10)
      - Guide/  -- rank 6: the tour, the mascot, guidance, Ask, the ✦ menu
        - Data/  -- GuideConfig (D.guide, its voice settings), the tour per place, GuidanceCatalog, GuideQuestion, MascotProp
        - Rules/  -- TourStageResolver, the tour's composition rules, BalloonLeashRule, LookAwayRule, InTourAskRule, the guidance scheduler's rules
        - Tour/  -- GuideTour, WorldTourController (one stop's tour), the saved place
        - Mascot/  -- the 3D mascot: AzuDirector, GestureLibrary, expressions, prop sockets
        - Guidance/  -- GuidanceService, RequestRunner, AzuLadder
        - Ask/  -- the agent: IAgentClient, AgentSession, AgentToolRegistry, AskIntentRules, Ask about the view
        - Menu/  -- GuideMenu: the ✦ menu's registry; each domain registers its rows
        - World/  -- the mascot and its balloon placed on the wall
      - Stories/  -- rank 7: the beat, the shelf, the weave, moments (shows, journeys), scenes and acts, the reel, the sound walk
        - Data/  -- StoryDefinition, StoryBeat, StoryChoice, WallMomentDefinition, WallSceneDefinition (+ its Timeline asset by key)
        - Rules/  -- StoryRule, StoryShelfRule, StoryOfferRule, StoryEndRule, StoryWeaveRule, WallMomentRule, ShowShotRule, GoodSpotRule, FilmPathRule, ActsRule, JourneyRule, SoundWalkRule
        - World/  -- WallSceneActs (PlayableDirector), the grid reveal, the wipe mask
      - Routes/  -- rank 8 (today the empty Runtime/Circuits/): routes, My list, search, suggestions
        - Data/  -- WallRoute, RouteStop, RouteRules (6.0 shared rules), route topics
        - Rules/  -- RoutePlanner, ImportanceRule, StopTrimRule, RouteTimeEstimator, NarrationClock, CrowdRule, RouteLeadRule, OpenCircuitRule, AmbientPivotRule, TopicRouteRule, WayTargetRule
        - Search/  -- PlaceFinder, SearchIndex, tokenizer, typo distance, facets, recent searches (today POI/ and UI/Screen/Search/)
        - Suggest/  -- SuggestGraph, SuggestionRanker, SuggestionMomentRule, SessionTasteProfile, OfferPace, the offers' registry
        - World/  -- RouteLineView (Splines + LineRenderer)
      - Games/  -- rank 9, play: one list of games, the question bank, the month's challenge, family roles
        - Data/  -- WallGame (one list, kind sub-records), WallQuestion (with its Kind), MonthChallengeDefinition
        - Rules/  -- HuntRules, FindRule, PuzzlePlan, SnapRule, QuestPlan, RallyRules, NearMissRule, SortPlan, YearScoreRule, ChallengeProgressRule, ChallengeCodeRule, FamilyRoles
        - World/  -- the puzzle's tiles and the finds' marks on the wall
      - Album/  -- rank 10, the album and the end: medals, stamps, the visit card, the postcard, the clip, What next?
        - Data/  -- MedalEntry, CaptureShareSettings
        - Rules/  -- MedalRule, StampRule, CaptureFrameRule, CaptureOfferRule, VisitPathRule, VisitCardModel
        - Capture/  -- PostcardComposer, the front camera, ClipRecorder (native bridges in Plugins/)
      - Feedback/  -- rank 11: corrections, the opinion, study mode, consent, metrics, experiments
        - Data/  -- FeedbackSettings
        - Rules/  -- FeedbackMessageRule, OpinionAskRule, QuestionnaireScoreRule, ExperimentRule, MetricsEventRule, StudySheetRow
      - Session/  -- rank 12, several phones: roles, follow / explore, the big screen, Pass the phone
        - Rules/  -- SharedSessionRule, SessionRoster
        - Netcode/  -- TileStories.Session.Netcode.asmdef: the networked transport (block 9)
      - App/  -- rank 13, the shell: the router, the screens' flow, the composition rig
        - Data/  -- AppConfigData (app.json: profiles' definitions, screens, action bar, onboarding, policy, sound)
        - Rules/  -- ScreenRouterRule, OnboardingRule, DeviceTierRule
        - Prefabs/  -- TileStoriesRig.prefab: one host per domain, dropped into every wall scene
      - UI/  -- every view, by render target (10-structure 1.5); a view carries its domain's namespace
        - Screen/  [Screen-UITK]  -- the screen panel
          - App/  -- Start, Onboarding, Scanning, Main AR, Explore, Settings, You, the action bar (today Onboarding/ and Scanning/ scaffolds)
          - Cards/  -- the card's sheet, chrome, pages (exists)
          - Search/  -- the search field, suggestions, place rows, filters, results, the search map and its loupe (today Search/, Filter/, Results/, Minimap/)
          - Zoom/  -- the zoom buttons (exists)
          - Time/  -- TimeControlView, TimeDayDial, TimeLoupeView
          - Map/  -- CityMapView (Today's city), DirectionBadgeView, MapsHandoffView, YouAreHereView
          - Guide/  -- the guide panel, captions and read-along, tour controls, Ask's panel, guidance hints
          - Routes/  -- WallStripView, WallWelcome, My list, the time panel
          - Stories/  -- StoryShelfView, ReelView, RestView, HowWeKnowSheet
          - Games/  -- each game's HUD, GuessYearView, ChallengeDeskView
          - Album/  -- the album, VisitCardView, CaptureSheetView, PostcardStoryEditor, What next?
          - Feedback/  -- ConsentView, ContentFeedbackForm, OpinionSheetView, QuestionnaireView
          - Session/  -- the roster, Follow / Explore, Back to the guide, BigScreenView
        - World/  [World-UGUI]  -- uGUI + TMP on world-space canvases
          - Markers/  -- markers, labels, clusters, leader lines (exists)
          - Captions/  -- CaptionAnchorView (the tapped caption's lit place and line)
        - Blocks/  [Any-UITK]  -- one view per block kind, by family (exists); a kind owned by a higher domain is registered by it
        - Components/  [Any-UITK]  -- the shared UI components (exists)
        - LookKit/  [Any-UITK]  -- TileStories.LookKit.asmdef (exists)
        - Theme/  [Shared]  -- ThemeAsset, ThemeController, ThemeModeRule, fonts (exists)
        - Shared/  [Shared]  -- PanelSettings, safe area, screen hit, accessibility (exists)
      - Resources/  -- boot-time framework assets only: themes, word tables, icon libraries, base materials
    - DevTools/  -- TileStories.DevTools.asmdef: Phase A harnesses, demo spawners, test doubles; Editor and development builds only (today Runtime/DevTools/)
    - Editor/  -- never ships; TileStories.Editor.asmdef
      - POIEditor/  -- the POI Editor window: one folder per tab of EDITOR_INDEX, the shell and the kit
        - App/, MarkerConfig/, Places/, DetailCard/, Library/, Experiences/, Guide/, LanguagesAndTerms/  -- the eight tabs' nodes
        - Kit/  -- rows, tables, popups, the scope bar, ProfiledDrawer, the word box, the tags widget (today Shared/)
        - ConfigData/  -- load, save, copy to StreamingAssets, the JSON-snapshot Undo, validation
        - LivePlayModeConfig/  -- the dispatcher and the applier contract; each applier moves to its tab folder
        - RigLifecycle/, AssetPaths/  -- (exist)
      - Geo/  -- GeoBake (-> MapLayerAsset), the Wikidata and point proposers, the map picker, snapping
      - Media/  -- Make media, the VoiceSet importer from voicebench, the voice coverage report, the Addressables groups by pack tier
      - Build/  -- DevFeatureBuildGuard / Check, the rig checks, the published build's refusals (drafts never ship)
      - Theme/, Fonts/, Import/, DevTools/  -- (exist)
      - Validation/, Wizard/  -- (scaffolds, kept)
    - Tests/
      - Editor/  -- EditMode: per-domain folders (Time/, Geo/, Routes/ ...) holding the Lab's Node tests ported to the Rules; DomainOrderTests
      - Editor/Live/  -- the EditMode fixtures that enter Play Mode (exists)
      - Runtime/  -- PlayMode: per-domain folders holding the Lab's console scenes as tests, one per scene
  - Apps/  -- one folder per wall; no wall references another
    - LivingRoom/  -- the dev wall (exists)
    - Panorama/  -- the museum's 22 m wall (scaffold today)
    - Chafariz/, Mural/, TestWall/  -- scaffolds (kept)
  - Dev/  -- Phase A gallery scenes, one folder per domain gallery (exists; new: TimeGallery, MapGallery, GuideGallery, StoryGallery, GamesGallery ...)
  - StreamingAssets/<Wall>/  -- the runtime copies of config.json and app.json
  - AddressableAssetsData/  -- Addressables settings and groups (Unity-generated): per wall x pack tier, the voice packs
  - Plugins/  -- Android/ and iOS/ native bridges: the clip recorder, the phone's reduce-motion and locale reads, Nearby if chosen
  - Settings/, XR/, TextMesh Pro/, UI Toolkit/  -- Unity-generated (exist)

A wall's folder (target):
- Apps/<Wall>/
  - config.json, app.json  -- the wall's records and the App tab's (StreamingAssets holds the copies)
  - <Wall>Scene.unity  -- TileStoriesRig + the wall's tracker
  - Tracking/  -- the Immersal map(s); the standing spots' floor plan from the tracking spike
  - Media/  -- one folder per home (D20): _wall/, zones/<zone>/, pois/<poi>/, routes/<route>/, games/<game>/, guide/ ; Addressables groups by tier
  - Voice/  -- VoiceSet assets per set and language (remote Addressables groups)
  - Geo/  -- the baked MapLayerAssets, the footprints mesh, the static maps
  - Markers/  -- the wall's icon libraries (today MarkerAssets/Resources/MarkerSymbols)
  - Words/  -- the app's word table (today Resources/LivingRoom/LivingRoomCardStrings.asset)
  - Scripts/  -- TileStories.<Wall>.asmdef, <Wall>Plugin, its own kinds
  - Tests/  -- EditMode/ and PlayMode/ assemblies (exist for LivingRoom)

Timeline assets (acts, shows), prefabs (props, the gaiola), stands and scenes are media records of their kind (`scene`, `model`,
`stand`) and sit under `Media/<home>/` like every other file (MediaRecord's `home`, `_4.11` §3).

### 1.3 Where each domain's parts live

Views: S = `UI/Screen/<folder>`, W = `UI/World/<folder>`, B = `UI/Blocks/<family>`. Editor: the EDITOR_INDEX node, then the
POIEditor folder. Every rule file has its EditMode fixture in `Tests/Editor/<Domain>/`.

| # | Domain (rank) | Data (Editor writes) | Rules (pure; Lab `*-plan.js`) | Runtime (state, runners) | World content | Views | Editor rows |
|---|---|---|---|---|---|---|---|
| 1 | Services (0) | `Services/Data`: Profiled<T>, ShownTags, MediaRef, TimeTag; `Services/Media` MediaRecord; `Services/Effects` EffectDefinition, EffectUse; `Services/Voice` VoiceSet | ReduceMotionRule, ProfileResolver, ShownRule, LanguagePack, MediaReadyRule, MediaLadderRule, EffectLookRule, SoundMixRule, VttRule | DeviceStateStore, VisitorProfile, MotionService, LanguageService, GuideVoiceService, MediaLibrary, AppEvents | -- | `UI/Theme`, `UI/Components` (shared), `UI/Screen/App/Settings` | 0 scope bar; App 1.1, 1.2, 1.4, 1.5; Library 5.1, 5.2, 5.5-5.7; Guide 7.1 voice; L&T 8.1-8.3 -> `POIEditor/App`, `Library`, `LanguagesAndTerms`, `Kit` |
| 2 | The wall (2) | `Wall/Data`: WallConfigData, POIData (built, lost, today, facts, links), ZoneData, CaptionAnchor, StandingSpot, ConditionScale, marker system | `Wall/Rules`: the marker resolvers, MarkerOverlapResolver, ClusterGrouping, WallSectionCutter, OnTapLayout, TapSlopRule, PlaceNumberRule, TopicRankRule, StandingSpotRule | WallSession, LODController, MarkerPresenter, SelectionEventBus, the trackers | `Wall/World`: EffectDirector (Wall Life), hosts, UnderRiverLayer | W Markers, W Captions; S Zoom; On tap (decision 6) | Marker Config 2.1-2.7; Places 3.1 (identity, tracking, spots, captions, under river), 3.2, 3.3.1-3.3.6; App 1.3 On-tap looks -> `MarkerConfig/`, `Places/Wall`, `Places/Zones`, `Places/Poi` |
| 3 | Time (3) | `Time/Data`: WallTimeDefinition, TimeAxisDefinition, TimeStop, TimeLoupeSettings | TimeRule (+ ZoomHour), PlaceTimeRule, LifeLine, ParseDate, TimeValidator, SolarRule, DuskRule, TimeLoupeRule, WhatChangedRule, TimeOfferRule | TimeState (+ Glide), TimeHost | WallTimeLayer, DayLookVolume, TimePatch, night floor | S Time; the card's time chip registered into the card | Places 3.1 › Time; 3.3.1 Built / Lost; Library 5.2 time-of-day looks -> `Places/Wall/Time` |
| 4 | The map (4) | `Geo/Data`: WallGeoreference, ControlPoint, MapLayerAsset; `place.today` stays in POIData | GeoWarp, GeoToWall, WallToGeo, StripCameraProjection, YouAreHereRule, GeoDirectionRule, MapsHandoffRule, StaticMapProjection, CityMapRule, PlaceFateRule | GeoHost (the tracked yaw, the badge's focus) | MapLayerView, CityMassingView | S Map; B Visit `TodayMapBlockView` (exists) | Places 3.1 › Georeference; 3.3.1 › Today; Library 5.2 map layer looks -> `Places/Wall/Georeference` + `Editor/Geo` tools |
| 5 | The card (5) | `Card/Data`: CardSettings, POICardData, blocks (`when` a TimeTag, `tags` ShownTags) | the card's rules (today `Runtime/Blocks`), Navigation, Elements, Audio, Video, Preview, Ar; Lenses | CardAudioService, CardVideoService, CardPreviewService, ArPlacementService, CardLocalState | -- (AR placement is the card's, `Card/Ar`) | S Cards; B every family; Components | Detail Card 4.0-4.7; Places 3.3.7 Card, 3.3.10 Lenses -> `DetailCard/`, `Places/Poi/Card` |
| 6 | The guide (6) | `Guide/Data`: GuideConfig, the tour per place, GuidanceCatalog, GuideQuestion, MascotProp | TourStageResolver, BalloonLeashRule, LookAwayRule, InTourAskRule, AskIntentRules, the scheduler's rules | GuideTour, WorldTourController, AzuDirector, GuidanceService, RequestRunner, AgentSession, GuideMenu | the 3D mascot, props on bone sockets, the balloon | S Guide (W Guide if decision 6 says uGUI for the balloon) | Guide 7.0-7.6; Places 3.3.8 Guide script -> `Guide/`, `Places/Poi/GuideScript` |
| 7 | Routes, search, suggestions (8) | `Routes/Data`: WallRoute, RouteStop, RouteRules, topics; search settings (`Routes/Search/Data`) | RoutePlanner, ImportanceRule, StopTrimRule, RouteTimeEstimator, NarrationClock, CrowdRule, RouteLeadRule, OpenCircuitRule, AmbientPivotRule, TopicRouteRule; Search: PlaceFinder, SearchIndex, FacetFilterRule; Suggest: SuggestGraph, SuggestionRanker | RouteState, RouteRunner, RouteStack, RoutePlace (saves), VisitClock, VisitorList, VisitorRoute, WallRouteBuilder, RecentSearches | RouteLineView | S Routes, S Search | Experiences 6.0, 6.1; Marker Config 2.6; App 1.3 Main AR / Explore -> `Experiences/Routes`, `MarkerConfig/SelectFilterSearch` |
| 8 | Stories and moments (7) | `Stories/Data`: StoryDefinition, StoryBeat, StoryChoice, WallMomentDefinition, WallSceneDefinition | StoryRule, StoryShelfRule, StoryOfferRule, StoryEndRule, StoryWeaveRule, WallMomentRule, ShowShotRule, GoodSpotRule, FilmPathRule, ActsRule, JourneyRule, SoundWalkRule | StoryRunner, StoryMemory, ShowWatchRunner, MomentFilmRunner | WallSceneActs (Timeline), grid reveal, wipe mask | S Stories; the card's Story block registered by Stories | Experiences 6.3, 6.4; Places 3.3.7 a card's story -> `Experiences/Moments`, `Experiences/Stories` |
| 9 | Play (9) | `Games/Data`: WallGame, WallQuestion, MonthChallengeDefinition | HuntRules, FindRule, PuzzlePlan, SnapRule, QuestPlan, RallyRules, NearMissRule, SortPlan, YearScoreRule, AskTimeParse, ChallengeProgressRule, ChallengeCodeRule, FamilyRoles | WallHunt, WallPuzzle, WallQuest, QuizRally, TimelineSort, GuessYear, FamilyMode, the find hider | puzzle tiles, finds' marks | S Games | Experiences 6.2 (games, collections, the month's challenge); Places 3.1 › Questions -> `Experiences/Games`, `Places/Wall/Questions` |
| 10 | The album and the end (10) | `Album/Data`: MedalEntry, CaptureShareSettings | MedalRule, StampRule, CaptureFrameRule, CaptureOfferRule, VisitPathRule, VisitCardModel | AlbumMemory, PostcardComposer, ClipRecorder, the front camera | -- | S Album (What next? included) | App 1.3 Album, Capture and share; Experiences 6.2 › Medals -> `App/Screens`, `Experiences/Games` |
| 11 | Several phones (12) | `D.app.shared.roles` in AppConfigData | SharedSessionRule (only the clock and the events), SessionRoster | SharedSession over ISessionTransport, Pass the phone | -- | S Session; the big screen as a kiosk build profile | Experiences 6.0 › Shared play › Roles -> `Experiences/SharedRules` |
| 12 | Feedback (11) | `Feedback/Data`: FeedbackSettings; `place.learnMore` in POIData | FeedbackMessageRule, OpinionAskRule, QuestionnaireScoreRule, ExperimentRule, MetricsEventRule, StudySheetRow | FeedbackOutbox (offline queue: Web3Forms, Apps Script, UGS Analytics), MetricsLogger (the IAppEvents sink, after consent), ConsentState | -- | S Feedback; B LearnMore (registered by Feedback); the card's foot | App 1.7; Places 3.3.7 Learn more; Detail Card 4.3 Learn more block -> `App/Feedback` |
| 13 | The Editor | (writes every Data above) | Editor-only pure rules beside their node (NavigationWarningRule's pattern) | -- | -- | -- | `Framework/Editor/POIEditor/<Tab>/`, `Editor/Geo`, `Editor/Media`, `Editor/Build` |
| -- | App shell (13) | `App/Data`: AppConfigData (app.json) | ScreenRouterRule, OnboardingRule, DeviceTierRule | ScreenRouter, AppHost, TileStoriesRig.prefab | -- | S App | App 1.3 Screens, 1.6 On every wall -> `POIEditor/App` |

---

## 2. The assemblies

### 2.1 What exists (verified)
`TileStories` (runtime; refs Unity.InputSystem, Immersal.Core, Unity.TextMeshPro, TileStories.LookKit), `TileStories.LookKit` (no refs),
`TileStories.Editor` (Editor only), `TileStories.Tests.Runtime` (PlayMode), `TileStories.Editor.Tests` and `.Live` (EditMode),
`TileStories.LivingRoom` (+ its two test assemblies). 407 of the 416 runtime C# files declare `namespace TileStories` and 8 `TileStories.LookKit`: one namespace for every domain.
No `[SerializeReference]` anywhere, and JsonUtility stores no type names, so moving namespaces cannot break saved data; scenes and
prefabs bind scripts by GUID.

### 2.2 The options (_4.11 §6)

| | A: one assembly, domain folders | B: one asmdef per domain | C: by layer | A+ (recommended) |
|---|---|---|---|---|
| Arrows enforced | by review only | by the compiler | -- | the compiler for Services / Dev / Netcode; one source-scan test for the domain order |
| Cost now | none | high: the existing code crosses the arrows today (below) | rejected (10-structure 1.4) | low-medium: block 0 moves + namespaces + one test |
| Incremental compile | one big assembly | best | -- | as A, plus Services apart |
| Fits the POI Editor | yes | runtime yes; the Editor's one partial class must stay one assembly | -- | yes |
| Path to B | rewrite | -- | -- | mechanical: namespaces already match folders, the order test already green |

**Why not B now (verified on disk):** `Runtime/Blocks` has no `UnityEngine.UIElements` use, but `BlockRegistry.cs:15` stores
`Func<IBlockView>` and `BuiltInBlocks.cs` registers 34 views with `new ...BlockView()`; `WallSession` names `PoiCardHost`,
`LODController`, `MarkerView` and five DevTools spawners; `LODController` (POI) names `MarkerView`; `UI/Components` uses the card's
`CardIcons`, `CardTextView`, `NavStrip`. Per-domain asmdefs need all of these untangled first, plus an aggregate-root answer for the
one `config.json`. A+ untangles the same things **one allow-list line at a time** while features are built, instead of as a gate.

**Why not plain A:** the order is the reason the Lab was built bottom-up (`_4.11` §1); with one namespace nothing would catch a
wrong-way reference until it hurts.

### 2.3 The recommended assemblies (A+)

| Assembly | Folder | References | Platforms / defines | Holds |
|---|---|---|---|---|
| `TileStories.LookKit` | `Runtime/UI/LookKit` | none | all | the Look Kit (exists) |
| `TileStories.Services` (new) | `Runtime/Services` | Unity.Addressables, Unity.ResourceManager, (Unity.Localization) | all | rank 0 (section 3) |
| `TileStories` (exists) | `Runtime/` (the rest) | Services, LookKit, InputSystem, Immersal.Core, TextMeshPro, Unity.Timeline, Unity.Splines, URP runtime, glTFast, AR Foundation, Unity.Services.Analytics + Core | all | ranks 1-13 and every view |
| `TileStories.Session.Netcode` (block 9) | `Runtime/Session/Netcode` | TileStories, Services, Unity.Netcode.Runtime, Unity.Networking.Transport, (Relay) | all | the networked ISessionTransport |
| `TileStories.DevTools` (moved) | `Framework/DevTools` | TileStories, Services, LookKit, InputSystem | defineConstraints `UNITY_EDITOR \|\| DEVELOPMENT_BUILD` | harnesses, demo spawners, ManualAudioOutput and the other doubles, the demo card |
| `TileStories.Editor` | `Framework/Editor` | all runtime + DevTools + the packages' Editor assemblies | Editor | the POI Editor, GeoBake, Make media, build checks |
| `TileStories.Editor.Tests` (+ `.Live`) | `Framework/Tests/Editor` | as today + Services, DevTools | Editor | EditMode, DomainOrderTests |
| `TileStories.Tests.Runtime` | `Framework/Tests/Runtime` | as today + Services, DevTools | all (test) | PlayMode |
| `TileStories.<Wall>` | `Apps/<Wall>/Scripts` | TileStories, Services | all | the wall's plug-in |

How each boundary is kept:
- **Runtime never references Editor:** asmdef platforms (as today). Editor-only behaviour a runtime type needs goes into the Editor
  assembly (10-structure 1.2); `#if UNITY_EDITOR` only for the `[InitializeOnLoadMethod]` registration twin.
- **Framework never references an app:** asmdef direction + `LivingRoomBlocksTests` (it already checks compiled assemblies, asmdefs
  and source). Each new app gets the same test from a shared helper (inferred: lift its three checks into a public test utility).
- **Services never reads a domain:** the compiler (no reference to `TileStories`).
- **Dev code never reaches a release build:** the define constraint; `WallSession` stops naming the spawners, which register on its
  lifecycle events instead. `DevFeatureBuildGuard` stays the config-switch guard.
- **Domains never read upward:** `DomainOrderTests` (2.4).
- **Packages stay where used:** Netcode only in its assembly; UGS Analytics only reached through `Feedback` (an order-test rule can
  forbid `Unity.Services` namespaces outside `Feedback/`).

### 2.4 DomainOrderTests (one EditMode fixture)
- One table: namespace -> rank (`Services` 0, `UI` 1 for Theme / Components / Shared, `Wall` 2, `Time` 3, `Geo` 4, `Card` 5,
  `Guide` 6, `Stories` 7, `Routes` 8, `Games` 9, `Album` 10, `Feedback` 11, `Session` 12, `App` 13).
- One table: folder -> namespace (`Runtime/Time/**` and `UI/Screen/Time/**` -> `TileStories.Time`; `UI/Blocks/**` -> `TileStories.Card`
  unless the kind is registered by another domain; `*/Data/**` -> `TileStories.<Domain>.Data`). A file whose namespace does not match its
  folder fails.
- A file at rank r may not name a namespace of rank > r (a `using`, an alias, or a qualified `TileStories.X.` name; `global using` is
  forbidden). Sibling namespaces make this complete: a type of `TileStories.Stories` cannot be named from `TileStories.Time` without one
  of those forms.
- `*.Data` files may name any `*.Data` namespace and rank 0, nothing else (data stays inert).
- Comments and strings are blanked first and the allow-list can only shrink, exactly as `UiRenderTargetGuardTests` does (verified).

### 2.5 When to move to B (and how)
Triggers (any one): the allow-list stops shrinking for two blocks; the domain assembly's compile passes about 30 s on the dev machine
(to measure at block 5); package extraction (10-structure Stage 6). Steps: one asmdef per `Runtime/<Domain>/`; an `.asmref` in each
`UI/*/<Domain>/` pointing to its domain's assembly; one `TileStories.Data` assembly gathering every `*/Data/` folder through `.asmref`
(so the file root can still compose every section); the order table becomes the asmdef references.

---

## 3. Shared services

| Service | Home | What it is | Who writes | Who reads |
|---|---|---|---|---|
| **State roots** | D -> `*/Data` records loaded into `WallConfigData` + `AppConfigData`; P -> `Services/Profile` + `Services/Saves`; ui -> each domain's own runtime state (TimeState, RouteState, ScreenRouter ...); LAB -> `DevTools` / Editor | the Lab's four roots (STATE_MAP), one Unity home each | D: only the POI Editor (live push in Play Mode); P: Settings, onboarding, Forget; ui: its owner only | anyone at or above the owner's rank |
| **Events** | C# events on the owner (`VisitorProfile.Changed`, `ScreenRouter.Changed`, `TimeState.Changed`, `WallSession` lifecycle); `Services/Events` for the measured stream | no string-keyed bus (20-code-quality: small C# events). The Lab's `configChanged` is the Editor's live push; `profileChanged` and `screenChanged` are the two owners' events | the owner | listeners above it |
| **Metrics event schema** | `Services/Events`: `AppEvent` (the Lab's `Event`: v, id, session, t, ev, feature, what, ms, aud, look, len, lang, variant, study, app), `IAppEvents` | today's `ICardEvents` generalised: every domain raises, nobody knows the sink | every domain | `Feedback/MetricsLogger` (after consent) -> UGS Analytics + the study sheet; `LogAppEvents` in the Editor |
| **Words and language** | `Services/Words` | the app's words (today `CardStrings`, `CardStringTable`, `CardStringSources`), the chain wall -> app -> framework, `LanguageService` (the language now, over `CardLanguageRule.Shown`), `LanguagePack` (grammar), number / list formatting by locale, **Terms** (the glossary and the synonym groups merged, EDITOR_INDEX §5.8) | tables: the Editor; the language: Settings / onboarding | everyone; content words (T, TAud cells) are read through `ProfileValues` |
| **Theme tokens** | `UI/Theme` (exists) + `Editor/Theme` | one ThemeAsset, `--ts-*` USS generated, `ThemeResolver` for C#; the app default + the wall's override slot by slot (D23) | the Editor (App 1.2, Places 3.1 Theme) | every view; `ThemeModeRule` asks the profile for the mode |
| **Profile, scope cells, shown tags** | `Services/Profile` | `VisitorProfile` (five independent dimensions); `Profiled<T>` + `[VariesBy]` + `ProfileResolver` (one resolve per profile change, slot by slot framework -> app -> wall -> level -> POI, D-S3); `ShownTags {len, aud}` + `ShownRule` (the one reader of what shows) | the visitor (P); the Editor writes cells through the scope bar | everyone; the Editor's `ProfiledDrawer` |
| **Motion** | `Services/Motion` | `ReduceMotionRule.Reduced(visitor, level, phone)` + `MotionService` (resolved once, sets the root class); a part asks `motionOf(kind)`, never decides | the profile + the theme's motion knob | every view, the Look Kit, Wall Life, Timeline runners (a still for each) |
| **Voice and audio** | `Services/Audio`, `Services/Voice`, `Services/Speech` | the output seams and captions (today in `Blocks/Audio`), `SoundMixRule` (what plays at once, App 1.5), `GuideVoiceService` over `IAudioOutput` with VoiceSets as Addressables per language, the platform TTS for live lines; speech input for Search and Ask | -- | Card (its audio owner stays `Card/Audio/CardAudioService`), Guide, Stories (cameos, the sound walk), Time (the day's beds) |
| **Media records** | `Services/Media` | `MediaRecord` (one per file: kind, source, licence, credit, evidence, review, tier, fits, make, home), `MediaLibrary`, `MediaReadyRule` (drafts never reach visitors), `IMediaSource` with an Addressables source for walls and the framework stock; `ScopedMediaSource` per bound view (exists) | the Editor (Library 5.1) | every domain by `MediaRef` |
| **Time state** | `Time/TimeState` (rank 3, not a service) | one per wall: years, day, zoom, `by`, `at`; `Glide`; home after 30 min (TimeRule) | the time control, the sweep, a story beat, a tour step, Ask's `set_time` tool, a session follower: all through `TimeState.Set(by, ...)` | Geo, Card (chip, When-tagged blocks), Guide, Stories, Routes, Games, Album (postmark), Session; the wall through `WallTimeLayer` |
| **Save (visitor)** | `Services/Saves` | `DeviceStateStore.Current` (exists) over `IVisitorStore` (renamed `ICardStateStore`), PlayerPrefs for small keys, a file store under `persistentDataPath` for postcards and clips; each domain keeps its own typed memory over it (`CardLocalState`, `RoutePlace`, `StoryMemory`, `AlbumMemory`, `ConsentState`) | each domain's memory | its own domain; tests swap the store (`IsolatedVisitorState`) |
| **Save and Undo (author)** | `Editor/POIEditor/ConfigData` | the JSON-snapshot Undo per gesture (exists), the step named with its scope ("Card edge -> Doodle (Playful only)"), Save All + Copy to StreamingAssets; Unity assets authored with Unity tools (Timeline, prefabs) keep Unity's own Undo | the POI Editor | -- |

---

## 4. Lab -> Unity mapping (module families)

| Lab `src/` | Main modules | Unity |
|---|---|---|
| `core/` | state, undo, ext, boot, open, util, assets | D/P/ui roots (section 3); Undo -> `Editor/POIEditor/ConfigData`; `ext.js` joins -> the registries; boot -> `App/AppHost` + `TileStoriesRig.prefab`; open/util/assets: none |
| `core/` | words, realstrings.json | `Services/Words` + the framework word table asset |
| `core/` | profile, scope | `Services/Profile` (VisitorProfile, Profiled<T>, ProfileResolver, ShownRule) |
| `core/` | theme, fonts.css, base.css | `UI/Theme` + `Editor/Theme` (exists) |
| `core/` | effects, catalogues | `Services/Effects` (looks by kind); the card's motions stay `Card/Elements` + `UI/LookKit` |
| `core/` | media, content | `Services/Media` |
| `services/` | language, motion, voice, voice-live, voice-coverage | `Services/Words` (LanguageService), `Services/Motion`, `Services/Voice`; coverage -> `Editor/Media` |
| `components/` | buttons, chips, controls, lists, media, messages, surfaces, talk, type, card, registry | `UI/Components` (one view per component, `.uss` with tokens only) |
| `blocks/` | registry | `Card/BlockRegistry` (kinds) + `UI/Blocks/BlockViewRegistry` (views, split out) |
| `card/` | blocks, block-looks, elements, hero, chrome, chrome-pinned, contents, pages, page-open, sections, peek, locate, states, hints, controls, interactions, motion, effects, terms, story | `Card/*` rules + `UI/Screen/Cards` + `UI/Blocks` + `UI/Components`; terms -> `Services/Words` Terms; story -> `Card` composed block + Stories' beats registered into it |
| `card/` | demo-card | `DevTools` (with `CardDemoOpener`, `CardDemoRule`) |
| `audiences/` | audiences, lenses | audience definitions -> `Services/Profile` + `App/Data`; Who's exploring -> `UI/Screen/App/Onboarding`; lenses -> `Card/Lenses` |
| `media/` | stage, model, panorama, gallery, compare | `Card/Preview` (CardPreviewStage exists), `UI/Blocks/Media`, `UI/Components` |
| `media/` | library, make, make-scenes | `Services/Media` + `Editor/POIEditor/Library` (records, review queue); make -> `Editor/Media`; scenes: Lab only |
| `phone/` | sheet, grabber | `UI/Screen/Cards` (SheetDrag, PoiCardSheetView exist) |
| `phone/` | settings, shell, redraw | `UI/Screen/App/Settings`; the root classes -> `UI/Theme/ThemeController` |
| `phone/` | feedback (haptics, sounds) | `Services/Haptics` |
| `phone/` | session-plan, shared-play | `Session/Rules`, `Session` (+ Lab-only frames) |
| `phone/` | preview-bar, preview-tools, lab-column, lab-keyboard, lab-mic | Lab only |
| `screen/` | router, start, choose, explore, main, you, device | `App/ScreenRouter` + `UI/Screen/App/*`; device -> `App/Rules/DeviceTierRule` |
| `screen/` | album, visit-card, capture, capture-plan, postcard-story, clip | `Album` + `UI/Screen/Album` |
| `screen/` | challenge | `Games` (MonthChallenge) + `UI/Screen/Games/ChallengeDeskView` |
| `guide/` | tour, autotour, tell-more, saved-place, tour-scroll | `Guide/Tour` + `Guide/Rules` |
| `guide/` | dock, person, panel-look, teleprompter, readalong, controls, hero-start, highlight, focus, demo-hand | `UI/Screen/Guide` (+ `Guide/Guidance` for the hand and highlight) |
| `guide/` | ask, game-ask | `Guide/Ask` |
| `guide/` | tour-end | `Album` (What next?) + `UI/Screen/Album` |
| `guide/` | mascot-profile; voice-test | `Guide/Data/GuideConfig`; voice-test: Lab only |
| `mascot/` | azu3d, director, gestures, idle, expression, face, mouth, attention, reactions, props, placement, walk, size, peek, play, models | `Guide/Mascot` (a prefab with bone sockets, Animator, blend shapes) + `Guide/World` (placement, walk); model tools: Lab only |
| `guidance/` | catalog, scheduler, service, present, editor, scenes | `Guide/Data/GuidanceCatalog`, `Guide/Rules`, `Guide/Guidance`, `UI/Screen/Guide`, `Editor/POIEditor/Guide` (7.4); scenes: Lab only |
| `agent/` | agent, tools, console, scenes | `Guide/Ask` (AgentSession, AgentToolRegistry; each domain's tools in its own folder); console, scenes -> PlayMode tests |
| `feedback/` | feedback, feedback-plan, feedback-content, feedback-opinion, scenes | `Feedback` + `UI/Screen/Feedback`; scenes -> PlayMode tests |
| `editor/` | shell, tree, plan, kit, accordion, focus, looks, components, world-rows, json | `Editor/POIEditor` (tree + plan -> the window's tab and node structure; kit -> `Kit/`; json -> `ConfigData/`) |
| `editor/` | app-*, marker-tab, global-tab, card-tab, guide-tab, guide-gestures, guide-ladder, guide-voice, words-tab, texts | `Editor/POIEditor/<Tab>/` |
| `editor/` | geo-pick | `Editor/Geo` |
| `editor/` | selftest, selftest-texts, demo | Lab only (the demos become each row's Test guide and PlayMode tests) |
| `world/` | wall, camera, world, geometry, places, zones, zone-plan, markers, labels, pointing, place-numbers | `Wall/*` + `UI/World/Markers` |
| `world/` | on-tap, wall-life, wall-hosts, under-river, caption-anchors, standing-spots | `Wall/Rules` (OnTapLayout, TapSlopRule, StandingSpotRule), `Wall/World` (EffectDirector, hosts, UnderRiverLayer), `UI/World/Captions`; On tap's view: decision 6 |
| `world/` | time-plan, time-play-plan | `Time/Rules` |
| `world/` | time-control, time-day, time-loupe, time-wall, time-card | `UI/Screen/Time`, `Time/World`, the card's chip registered by Time |
| `world/` | time-journey | `Stories` (journeys are 6.3 moments) |
| `world/` | time-games | `Games` (Guess the year, Which came first?) |
| `world/` | geo-plan, geo-way-plan | `Geo/Rules` |
| `world/` | geo-wall, map-layers, geo-rise | `Geo/World` |
| `world/` | geo-way, city-screen | `UI/Screen/Map` |
| `world/` | geo-osm-lab, geo-wikidata-lab, geo-heights-lab, geo-corners-lab, geo-oldmap, geo-pick | `Editor/Geo` (the Editor asks live; the Lab's cached answers are not ported) |
| `world/` | route-plan, wall-route, route-resume, route-stack, route-choices, route-crowd, route-lead, route-ambient, route-mine, route-themes, visit-time | `Routes` (+ Rules) |
| `world/` | route-way | `Routes/World/RouteLineView` |
| `world/` | wall-strip, wall-welcome, time-panel | `UI/Screen/Routes` |
| `world/` | find-plan, find, wall-loupe, loupe-plan | `Routes/Search` + `UI/Screen/Search` |
| `world/` | ask-plan, camera-ask, tour-asks | `Guide/Ask` + `Guide/Rules` (InTourAskRule) |
| `world/` | suggest-graph, suggest-plan, suggest-moments, suggest | `Routes/Suggest` |
| `world/` | story-plan, story-shelf-plan, story-weave, moment-plan | `Stories/Rules` |
| `world/` | story-show, story-shelf, story-route, wall-moments, wall-scene, wall-acts, wall-show, show-watch, sound-walk | `Stories` + `Stories/World` + `UI/Screen/Stories`; a story route is played by `RouteRunner` with the beats per stop |
| `world/` | story-editor | `Editor/POIEditor/Experiences/Stories` (6.4) and `Places/Poi/Card` (3.3.7) |
| `world/` | wall-hunt, wall-puzzle, wall-quest, wall-rally, wall-sort, wall-questions, game-plan, game-family | `Games` (+ Rules, World) + `UI/Screen/Games` |
| `world/` | world-tour, tour-stage, world-stage, step-onwall, balloon-leash, look-away, guide-button | `Guide/Tour`, `Guide/World`, `Guide/Menu` (the ✦) |
| `world/` | long-wall; every `*-scenes.js`, matrix-scenes | Lab only; each scene -> one PlayMode test in `Tests/Runtime/<Domain>/` |
| `page/` | head, page | none |

---

## 5. The existing Unity code: stays, moves, splits, renames, retires

All in **block 0** (one restructure block before block 1: no behaviour change, BLOCK + CORE green, `10-structure.md` rewritten in
place, the old paths gone; no forwarding types). Moves keep the `.meta` GUIDs (move with the files), so scenes and prefabs keep
their references.

### 5.1 Runtime

| Today | Action | Target |
|---|---|---|
| `Runtime/TileStories.asmdef` | stays; references grow | as 2.3 |
| `Runtime/UI/LookKit/` | stays | -- |
| `Runtime/Core/WallConfigData.cs` (878 lines) | move + split by owner | `Wall/Data/WallConfigData.cs` (root + one field per domain section), `Wall/Data/POIData.cs`, `Wall/Data/MarkerSystemSettings.cs` (LOD, zoom, displacement, orientation, effect defaults) |
| its developer switches `outline_preview`, `demo_field`, `displacement_demo`, `search_demo`, `effect_defaults.preview` | retire from the config (EDITOR_INDEX §5.8: Editor-only state) | Editor `SessionState` / `EditorPrefs`, pushed to the DevTools spawners in Play Mode |
| `Runtime/Core/CardConfigData.cs` | move | `Card/Data/CardConfigData.cs` |
| `Runtime/Core/SelectFilterSearchSettings.cs` | move + split | selection -> `Wall/Data`; search, filters, results, minimap, voice -> `Routes/Search/Data` |
| `Runtime/Core/MarkerShape.cs`, `MarkerOutlineMode.cs` | move | `Wall/Data` |
| `Runtime/Core/MarkerVisualsParser.cs`, `PoiSubtitle.cs`, `TaxonomyNames.cs` | move | `Wall/Rules` |
| `Runtime/Core/WallConfigLoader.cs`, `WallSession.cs` | move; `WallSession` stops naming `PoiCardHost` and the spawners (lifecycle events) | `Wall/` |
| `Runtime/Core/DevLog.cs` | move | `Services/Logging` |
| `Runtime/POI/*` resolvers, palettes, displacement, clusters, stats, `WallAxisRule` | move | `Wall/Rules` |
| `Runtime/POI/LODController.cs` | move | `Wall/Markers` (beside the new MarkerPresenter) |
| `Runtime/POI/POISearchIndex.cs` | move + rename | `Routes/Search/SearchIndex.cs` |
| `Runtime/POI/SearchKeywordSources.cs`, `SearchTokenizer.cs`, `SearchTextDistance.cs` | move | `Routes/Search/Rules` |
| `Runtime/POI/SynonymGroup.cs` + `Runtime/Blocks/CardGlossary.cs`, `GlossaryMarkup.cs` | merge (EDITOR_INDEX §5.8: Glossary merged with synonym groups as Terms, 8.2) | `Services/Words/Data/Term.cs` + `Services/Words` (markup stays with the card's text view if card-only) |
| `Runtime/Tracking/*` | move | `Wall/Tracking` |
| `Runtime/Blocks/` | rename | `Card/` (its feature folders kept) |
| `Blocks/BlockRegistry.cs`, `BuiltInBlocks.cs` | split | kinds stay in `Card`; view factories -> `UI/Blocks/BlockViewRegistry.cs` + `BuiltInBlockViews.cs` |
| `Blocks/State/ICardStateStore.cs`, `MemoryCardStateStore.cs`, `PlayerPrefsCardStateStore.cs`, `DeviceStateStore.cs` | move + rename the three store types | `Services/Saves`: `IVisitorStore`, `MemoryVisitorStore`, `PlayerPrefsVisitorStore`, `DeviceStateStore` |
| `Blocks/State/CardLocalState.cs`, `IPollResults.cs` | stay | `Card/State` |
| `Blocks/State/ICardEvents.cs`, `LogCardEvents.cs` | move + rename + widen to the one schema | `Services/Events`: `IAppEvents`, `AppEvent`, `LogAppEvents` (15 files use ICardEvents, verified) |
| `Blocks/Media/*` | move; `CardMediaLibrary` -> `StockMediaLibrary` (Library 5.3), `CardMediaLibraryLookup` -> `StockMediaLookup`; add `AddressablesMediaSource` | `Services/Media` |
| `Blocks/Audio/IAudioOutput.cs`, `UnityAudioOutput.cs`, `VttRule.cs`, `AudioSpeedRule.cs`, `AudioTimeRule.cs`, `AudioInterruptionRule.cs`, `OutputRouteWatcher.cs` | move (none names a card type, verified) | `Services/Audio` |
| `Blocks/Audio/CardAudioService.cs`, `ICardAudio.cs`, `AudioSwitchRule.cs`, `MiniPlayerRule.cs` | stay | `Card/Audio` |
| `Blocks/CardStrings.cs`, `CardStringSources.cs`, `CardLanguageRule.cs` + `UI/Screen/Cards/CardStringTable.cs`, `CardStrings.asset` | move; split the card kinds' word keys out of `CardStrings` (it names `BlockKindDefinition`, `CardOptions`, verified) | `Services/Words` (+ the card's keys in `Card`); renames: section 7 |
| `Blocks/CardDemoRule.cs`, `UI/Screen/Cards/CardDemoOpener.cs` | move | `DevTools` |
| `Runtime/DevTools/` (42 files) | move + own asmdef | `Framework/DevTools/` |
| `Runtime/Circuits/`, `Telemetry/`, `AI/` (empty) | retire | `Routes/`, `Feedback/` + `Services/Events`, `Guide/Ask/` |
| `UI/World/Markers/SelectionEventBus.cs`, `SelectionHighlightController.cs`, `ZoomOnSelectController.cs`, `SelectionAlphaRule.cs` | move (selection is the wall's state, not a view) | `Wall/` (+ `Wall/Rules` for the rule) |
| `UI/World/GuideCharacter/` (empty) | retire | the 3D mascot: `Guide/Mascot`, `Guide/World` |
| `UI/Screen/Search/`, `Filter/`, `Results/`, `Minimap/` | merge views; move pure rules out | views -> `UI/Screen/Search/{Filter,Results,Minimap}`; `ResultSetCoordinator` (-> `PlaceFinder`), `FilterFacetEvaluator` (-> `FacetFilterRule`), `SearchPanelsRule`, `ViewModeParser`, `MinimapLayout` -> `Routes/Search/Rules`; `RecentSearchesManager`, `SuggestedSearchesManager`, `VoiceSearchController` -> `Routes/Search` |
| `UI/Screen/Search/ITranscriber.cs`, `TranscriberFactory.cs`, `VoiceStateMachine.cs` | move | `Services/Speech`; `DebugTranscriber` -> `DevTools` |
| `UI/Screen/Onboarding/`, `Scanning/` (empty) | move under App | `UI/Screen/App/Onboarding`, `UI/Screen/App/Scanning` |
| `UI/Screen/Sharing/`, `Gamification/`, `Circuits/` (empty) | retire | `UI/Screen/Album`, `UI/Screen/Games`, `UI/Screen/Routes` |
| `UI/Shared/UrlOpener.cs` | move | `Services/Web` |
| `UI/Screen/Cards`, `UI/Blocks`, `UI/Components`, `UI/Theme`, `UI/Shared`, `UI/World/Markers`, `UI/Screen/Zoom` | stay (namespaces change) | -- |
| `Runtime/Resources/TileStories/CardMedia/` (stock media) | move to an Addressables group | `Runtime/Services/Media/Stock/` (inferred path) |
| `Runtime/Resources/TileStories/Themes`, `Card/` materials | stay (boot-time) | -- |

### 5.2 Editor, tests, apps

| Today | Action | Target |
|---|---|---|
| `POIEditor/GlobalScene/` | rename (D7, call 23: the tab is Marker Config) | `POIEditor/MarkerConfig/` |
| `POIEditor/SpecificMarker/` | rename + split by list (the tab is Places: The wall, Zones, POIs) | `POIEditor/Places/{Wall,Zones,Poi}/` |
| `POIEditor/DetailCard/` | stays; Card Texts, Glossary and Default Media leave it (EDITOR_INDEX §5.8) | `LanguagesAndTerms/`, `Places/Wall`, `Library/` |
| `POIEditor/Shared/` | rename | `POIEditor/Kit/` |
| `POIEditor/LivePlayModeConfig/*Applier.cs` | move each applier to its tab (a ratchet in §5.8; done here at once) | `POIEditor/<Tab>/` |
| `POIEditor/ConfigData/`, `RigLifecycle/`, `AssetPaths/` | stay | -- |
| new tabs | add | `App/`, `Library/`, `Experiences/`, `Guide/`, `LanguagesAndTerms/` |
| `Editor/Baker/` (empty) | retire (JSON stays the source, decision 4) | -- |
| `Editor/Dev/` (empty) | retire (`Editor/DevTools/` exists) | -- |
| `Editor/DevFeatureBuild*.cs`, `POIEditorRig*Check.cs` | move | `Editor/Build/` |
| `Tests/EditMode/` (empty legacy) | retire | -- |
| `Tests/Editor/*`, `Tests/Runtime/*` | stay; new tests in per-domain folders; test namespaces unchanged (`TileStories.Tests`, `TileStories.Editor.Tests`) so every `test_names` list in `_Test_Suite_*.md` keeps working | -- |
| `Apps/LivingRoom/Resources/LivingRoom/CardMedia/` | move | `Apps/LivingRoom/Media/<home>/` (Addressables) |
| `Apps/LivingRoom/Resources/LivingRoom/LivingRoomCardStrings.asset` | move | `Apps/LivingRoom/Words/` (Resources while words stay boot-time) |
| `Apps/LivingRoom/MarkerAssets/Resources/MarkerSymbols/` | stays (boot-time icon libraries) | -- |
| `Apps/LivingRoom/Scripts/LivingRoomBlocks.cs` | stays (rename to `LivingRoomPlugin` when it registers into a non-card registry) | -- |

---

## 6. Packages

None of these is in `Packages/manifest.json` today (verified: the project has AR Foundation / ARCore / ARKit 6.3.5, Input System
1.19.0, URP 17.3.0, glTFast 6.19.0, Test Framework 1.6.0, Immersal, Unity MCP; Timeline is absent, only the Director module).
Versions to pick at install for Unity 6000.3 (inferred).

| Package | Why (decided feature) | Enters | Block |
|---|---|---|---|
| Addressables | media packs by tier, voice packs (about 130 MB) after install, the first open (spike 3); rule 20-code-quality | `Services/Media`, `Services/Voice`; groups in `AddressableAssetsData`; `Editor/Media` writes groups | 1 (spike 3 first) |
| Timeline | the acts, shows, the reel, A day in 1700 (WallSceneActs, PlayableDirector); 00-process names Timeline | `Stories/World`, `UI/Screen/Stories` (ReelView) | 5 |
| Splines | the route's line on the wall, the film path; 00-process names Splines | `Routes/World`, `Stories/Rules` (FilmPathRule reads a spline) | 5-6 |
| Cinemachine (inferred) | a show's film form (how to watch: film) over the wall's copy | `Stories/World` | 5 |
| UGS Core + Analytics | the decided metrics dashboards; consent maps to `StartDataCollection` | `Feedback` only | 1 |
| Localization (decision 5) | Locales, String Tables for the app's words, Smart Strings, Asset Tables | `Services/Words` | 1 |
| Netcode for GameObjects + Unity Transport (+ Relay / Lobby if chosen) | several phones (decision 7) | `TileStories.Session.Netcode` only | 9 |
| Input System, AR Foundation, Immersal, glTFast, URP + Shader Graph | exist: tracking, gestures, the card's models, Volumes (DayLookVolume), the night floor's `max()`, TimePatch's stencil, the grid reveal, the wipe | as today | -- |
| Native bridges (no package) | ReplayKit (Unity's `UnityEngine.Apple.ReplayKit`) and Android MediaProjection for the clip; the share sheet; the phone's reduce-motion flag and locale | `Plugins/Android`, `Plugins/iOS` + `Album/Capture`, `Services/Motion`, `Services/Words` | 8 |
| Map engine (decision 8) | Today's city: static textures + own footprint mesh, or Cesium for Unity | `Geo/World` | 3 |
| Immersal multi-map (inferred) | the 22 m U-shaped panel may need several maps (spike 1) | `Wall/Tracking` | 1 |

Web3Forms and Apps Script are plain `UnityWebRequest` posts (`Feedback/FeedbackOutbox`). The Ask agent's key must never ship in
the app: the client talks to a small proxy (risk 7).

---

## 7. Naming and namespaces; how a wall plugs in

- **Namespaces:** `TileStories.<Domain>` for a domain's rules, runtime and views (`Services`, `Wall`, `Time`, `Geo`, `Card`,
  `Guide`, `Stories`, `Routes`, `Games`, `Album`, `Feedback`, `Session`, `App`); `TileStories.<Domain>.Data` for its records;
  `TileStories.UI` for Theme, Components, Shared; `TileStories.LookKit`, `TileStories.DevTools`, `TileStories.Editor` (one, the
  partial window); tests keep `TileStories.Tests` / `TileStories.Editor.Tests`; an app `TileStories.<Wall>`. A sub-folder never adds a
  namespace level (feature folders are for reading, the namespace is the domain).
- **Folder names** are the domain's English word: `Card` (not Blocks), `Routes` (not Circuits: one word per concept, EDITOR_INDEX
  §2.3), `Games` (not Play: it collides with Play Mode and the card's Play family), `Geo` (the map; `Map` is kept for the screen folder
  the visitor knows as Today's city). Editor tab folders use the tab names (D7).
- **Type suffixes** (one job each, as `_4.11` §2): `*Definition` / `*Settings` / `*Data` = records; `*Rule` / `*Rules` / `*Planner` /
  `*Resolver` = pure; `*State` = one runtime state; `*Runner` / `*Controller` / `*Director` = plays over time; `*Service` = a plain C#
  owner behind an interface; `*Host` = the thin MonoBehaviour of a domain in the rig; `*View` = draws; `*Registry` = an extension point.
  The Lab's duplicate names resolve as `_4.11` §2 / §9 q5 propose (one Rule + one View per feature; drop VisitPlanner, WallLoupe,
  LoupePlan, BadgeRule, BadgeView, DayAxis; `TimeLoupeSettings`, `StoryWeaveRule`, `WallQuestion` with a Kind).
- **Renames of existing types** (block 0, mechanical): `ICardStateStore` -> `IVisitorStore` (and its two stores), `ICardEvents` ->
  `IAppEvents`, `CardMediaLibrary` -> `StockMediaLibrary`, `POISearchIndex` -> `SearchIndex`, `ResultSetCoordinator` -> `PlaceFinder`,
  `FilterFacetEvaluator` -> `FacetFilterRule`. `CardStrings` (124 files) / `CardStringTable` / `CardStringSources` now serve every
  screen: renaming them to `Words` / `WordTable` / `WordSources` is recommended but optional (it moves with decision 5).
- **How a wall plugs in its code** (the LivingRoom pattern, verified in `LivingRoomBlocks.cs`): `Apps/<Wall>/Scripts/` with
  `TileStories.<Wall>.asmdef` (refs `TileStories`, `TileStories.Services`; never the reverse); one `<Wall>Plugin` static class with
  `Register(...)` called from `[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]` and an `#if UNITY_EDITOR [InitializeOnLoadMethod]`
  twin, idempotent. It may register into any framework registry: block kinds and views (`BlockRegistry`, `BlockViewRegistry`), card
  services (`CardServices`), words (`WordSources`), game kinds (`GameKindRegistry`, inferred), look kinds (`EffectKinds`), Ask tools
  (`AgentToolRegistry`), ✦ menu rows (`GuideMenu`). Its own tests in `Apps/<Wall>/Tests/{EditMode,PlayMode}` with their own
  `FixedFrameForTheRun` (40-testing 4.2.3). Content stays data (config.json, app.json, Media/), so a wall with no new kind has no code.

---

## 8. Risks, and the decisions only the developer can take

### 8.1 Risks
1. **Block 0 is large** (moves across about 870 C# files counting Editor and tests; 178 files name `WallConfigData`, 75 name
   `SelectionEventBus`, verified). Mitigation: moves and namespaces only, one compile, BLOCK + CORE green, then FULL in the background;
   nothing else in the block.
2. **The allow-list may not shrink.** Untangling `BlockRegistry`, `WallSession` and `UI/Components` is real work; without it the
   order test only freezes the debt. Each feature block should remove the lines it touches.
3. **One `config.json` grows** (864 KB today for LivingRoom, verified) with stories, routes, questions, moments, media records and
   two languages x two audiences; the Editor's Undo keeps a full JSON snapshot per gesture. Measure the snapshot time and memory at
   block 5; split the file by section if it is too slow (decision 4).
4. **The POI Editor's one partial class** grows from three tabs to eight; the shared fields make it one class in practice
   (20-code-quality "no single class owns everything"). Decision 9.
5. **Two Undo systems** (the config's JSON snapshots and Unity's own for Timeline / prefabs) can confuse the author; the Test guides
   must say which applies.
6. **Spikes gate structure details:** tracking on the 22 m panel (one or several Immersal maps), phone performance (how many World
   layers at once, device tiers), asset delivery (Addressables groups), contrast on real tiles.
7. **Keys:** the Ask agent's and any live-voice key cannot be in the build; Web3Forms' access key is public by design. A small proxy
   is needed before Ask ships (inferred).
8. **UI Toolkit world-space panels** exist in Unity 6.2+ (general knowledge, to verify on 6000.3); using them breaks the current
   `UiRenderTargetGuardTests` rule "no UnityEngine.UIElements in World/" unless the rule is changed (decision 6).

### 8.2 Decisions only the developer can take

1. **The assemblies.** Options: A (one assembly, folders only); A+ (one domain assembly + Services, DevTools and Netcode apart +
   per-domain namespaces + DomainOrderTests); B (one asmdef per domain now). **Recommended: A+**, with B when a trigger of 2.5 fires.
2. **Per-domain namespaces.** Options: keep the one `TileStories` namespace (no churn, the order test cannot scan it); move every
   runtime file to `TileStories.<Domain>` (+ `.Data`) in block 0. **Recommended: move**, test namespaces unchanged.
3. **When the existing folders move.** Options: one restructure block 0 before block 1 (Core -> Wall, POI + Tracking -> Wall,
   Blocks -> Card, Circuits -> Routes, GlobalScene -> MarkerConfig, SpecificMarker -> Places, Services split out); or a ratchet (each
   file moves when a block touches it). **Recommended: block 0**: the structure map stays true, and a ratchet leaves two layouts side
   by side for months.
4. **Where the authored data lives.** Options: (a) one `config.json` per wall with one section per domain + an `app.json` for the
   App tab; (b) one JSON file per domain section, joined in memory; (c) ScriptableObjects baked from JSON (the `Baker` scaffold).
   Unity assets authored by Unity tools (Timeline, prefabs, VoiceSets, MapLayerAssets) are named by key in every option.
   **Recommended: (a)** now, (b) if risk 3 is measured; retire the Baker scaffold.
5. **The Localization package.** What it does: Unity's locales, string tables, plural / number formatting and per-locale assets.
   Options: adopt it for the app's words, keeping content words (by language and audience) in the wall's data; or keep the project's
   own `CardStringTable`. **Recommended: adopt it** (20-code-quality "use the Localization package when localization is
   implemented"; EDITOR_INDEX §5.8 already writes `LocalizedString`), with the rename of `CardStrings` in the same block.
6. **World-anchored UI beyond the markers** (the guide's balloon, On tap's panel, the loupe on the wall). Options: uGUI world
   canvases (10-structure 1.5 as it stands); UI Toolkit world-space panels for panels that reuse the screen's components and tokens
   (changes the rule and `UiRenderTargetGuardTests`). **Recommended:** uGUI for markers, labels and captions; a spike of one UITK
   world panel (the balloon) in block 1 before changing the rule.
7. **Several phones' transport.** Options: Netcode for GameObjects with Relay (phones anywhere, a Unity account, online); Netcode
   over a direct local connection on the museum's Wi-Fi (no account; client isolation on public Wi-Fi may block it); native Nearby
   (Android Nearby / Apple Multipeer, no Wi-Fi needed, two native plugins). **Recommended:** Pass the phone first, then Netcode with
   one `ISessionTransport` so Relay and a local link are both transports (`_4.11` §9 q7 recommends the local link first).
8. **Today's city in Unity** (`_4.11` §9 q6). Options: our mesh from the footprints with DGT LiDAR heights + static map textures
   (offline, free, the wall's palette); Cesium for Unity / Google's 3D city (live, paid per use, another look). **Recommended: the
   first**, with Google kept as the hand-off.
9. **The POI Editor's code shape for eight tabs.** Options: keep one partial `POIEditorToolWindow` and add files per node; or keep
   the window as the shell + the kit and make each EDITOR_INDEX node a small drawer class registered on the tree (the Lab's
   `editor/tree.js` + `plan.js`), with the shared fields passed in a context. **Recommended: node drawer classes for the five new tabs
   and for each existing tab as it is renamed in block 0**, so the window stays a shell.

---

## Appendix A. Registries that carry upward needs (the order's extension points)

| Registry (owner, rank) | Who registers | What |
|---|---|---|
| `BlockRegistry` + `BlockViewRegistry` (Card 5) | Time (the chip), Stories (the Story block's beats, A story here), Feedback (Learn more), apps | block kinds and their views |
| `CardServices` (Card 5) | apps, higher domains | services a block view asks for (exists) |
| `WordSources` (Services 0) | Card, every domain, apps | word tables (today `CardStringSources`) |
| `EffectKinds` (Services 0) | Time (time-of-day looks), Wall (Wall Life) | look kinds and their resolve forms |
| `MarkerPresenter` layers (Wall 2) | Time (lost and built), Routes/Search (filters, topic rank), Games (finds hidden while a game plays) | one presence per marker |
| `OnTapActions` (Wall 2) | Card ("card"), Guide ("tour", "ask") | On tap's actions by key |
| `TimeOffers` (Time 3) | Geo (Today's city), Stories (A day in 1700) | the time control's offers |
| `GuideMenu` (Guide 6) | Time, Geo, Stories, Routes, Games | the ✦ menu's rows (grouped, `_4.11` §9 q11) |
| `AgentToolRegistry` (Guide 6) | Time (`set_time`), Geo (`show_today`), Routes (`list_add`), Games | Ask's tools and their policy |
| `WelcomeDoors`, `SuggestOffers` (Routes 8) | Stories, Games | the welcome's doors, the suggestions' offerables |
| `WhatNextOffers` (Album 10) | Feedback (the stars), Geo (Go see it) | What next?'s rows |

## Appendix B. Checks run for this report
- asmdefs, packages and namespaces read on disk; `Runtime/` has 416 C# files (Blocks 147, UI 187, DevTools 42, POI 19, Core 11,
  Tracking 9; AI, Circuits, Telemetry 0).
- A type-name cross-reference scan between `Runtime/` folders (script in `...\scratchpad\uplan\A\deps.py`, heuristic: nested type
  names give some false positives) showed the edges quoted in 2.2; each quoted edge was confirmed by `grep`.
