# Structure B: the Unity folders, code and assemblies for everything the Lab decided

Written by an independent planning agent, 2026-11-30. Read only: `.clinerules/` (all), `_4.11` (§1-§6, §9, §10), `_4.12` (overview +
every domain's Unity path), `EDITOR_INDEX.md` (§0, §1.4, §5.8, E6), `_5.1_Editor_Tab.md` (§1-§3), `PROTOTYPE_STRUCTURE.md` (rules,
Lab-only), `STATE_MAP.md` (preamble), the Lab's `src/` listing, and the Unity project on disk (`Assets/`, every `.asmdef`,
`Packages/manifest.json`, `WallSession.cs`, `WallConfigLoader.cs`, `ConfigHistory.cs`, `UiRenderTargetGuardTests.cs`,
`LivingRoomBlocks.cs`, `Apps/LivingRoom/config.json`). Anything I infer is marked **(inferred)**.

## 0 · The answer in ten lines

1. **Flip the nesting: domain first, then Runtime / Editor / Tests.** `Assets/Framework/<Domain>/{Runtime,Editor,Tests}`, the
   layout of every Unity package. One folder holds everything about one domain (its data, rules, live code, views, Editor rows,
   tests), which is the Lab's "one home per feature" and §1.4 of `10-structure.md` taken to its end.
2. **One assembly per domain now, not "B later".** About 15 runtime assemblies in a strict level order (the arrows of `_4.11` §1).
   The compiler then enforces "nothing below reads above", for every agent, in every block. A guard test holds the order itself.
3. **The POI Editor stops being one partial class.** A partial class cannot cross assemblies. The window becomes a shell (the tree,
   the kit, documents, undo, the scope bar, live sync) plus **Editor parts** that each domain's Editor assembly places on an index
   node, as the Lab's `tree.js` / `ED_PLAN` already do.
4. **`WallSession` splits.** It keeps loading, tracking and markers; search goes to Find, card settings to Card, demos to `Dev/`. A
   thin `AppBoot` calls one `Host` per domain in level order and decides nothing.
5. **The render-target rule stays, but its folder moves inside each feature.** `World/` (anchored to the wall) and `Screen/` (UI
   Toolkit on the screen panel), with one guard test that scans every domain.
6. **The wall's data splits into one document per lowest owner**, with one file per place for the three heavy per-place records
   (the place, its card, its tour). This reverses E6. Two reasons: per-domain assemblies cannot share one `WallConfigData`, and
   the undo snapshot (two full `JsonUtility.ToJson` per mutation scope per IMGUI event) does not survive hundreds of places.
7. **Wall content goes through Addressables** (documents, media per home, voice packs), with Resources kept only for the
   framework's own defaults. Spike 3 measures it.
8. **Cross-domain plumbing has five mechanisms and no string event bus:** downward calls, typed events on the owner, plug-in
   registries owned low (blocks, screens, offers, Ask tools, marker layers, voice lines), ports in Services (metrics, saves, router,
   URLs, voice, speech) and hosts wired by serialized references.
9. **The restructure is one block (P0a moves + assemblies, P0b Editor parts) before `_4.11` §6's nine feature blocks.** The moves
   are mechanical and keep GUIDs; the test suite must stay green across the move.
10. **Developer decisions** (§8): the layout, assemblies now, the restructure timing, the document split (E6), JSON or
    ScriptableObjects, Addressables, the Localization package, app vs wall, and four names.

---

## 1 · The big picture

### 1.1 Why the current shape does not scale (critique)

- **The UI root is a type bucket.** `Runtime/UI/{Screen,World,Blocks,Components,Theme,Shared}` splits every domain in two: Search
  today is `POI/POISearchIndex.cs` + `UI/Screen/{Search,Filter,Results,Minimap}`, and the card is `Blocks/` + `UI/Blocks/` +
  `UI/Screen/Cards/`. With 13 domains, Time alone would be split across `Runtime/Time`, `UI/Screen/Time` and `UI/World/Time`. The
  spatial rule is real, but it is a property of a view, not the root of the tree.
- **One runtime assembly** (`TileStories`, about 400 runtime files) recompiles in full on every edit. The arrows of `_4.11` §1 are
  only a convention, and in an AI-agent workflow a convention is crossed silently. Everything sits in one flat namespace
  `TileStories` (about 400 files): with 13 domains, names will collide.
- **Tests are flat.** `Tests/Editor` has 120 files at its root and `Tests/Runtime` has 113. FULL PlayMode is about 76 min, and
  the BLOCK tier selects fixtures by grep. Per-domain test assemblies make the selection mechanical: the changed domain plus every
  domain above it.
- **`WallSession` is the hub `20-code-quality.md` warns about.** It is 763 lines: it owns the search index, the card settings and
  their events, three demo spawners, LOD and markers.
- **`POIEditorToolWindow` is one partial class** over 16k lines and about 100 files sharing private fields. At eight tabs it would
  be the "one class owns everything" anti-pattern, and it cannot be split across domain assemblies.
- **One `config.json` per wall** (E6): LivingRoom's 26 POIs are 215 KB compact / 884 KB pretty, about 8 KB compact per POI. Panorama
  (hundreds of places, plus beats, tours, audience x language cells) lands in the megabytes (inferred). Today every mutation scope
  does `JsonUtility.ToJson(_config)` twice per IMGUI event (`ConfigHistory.cs:18,20`; 14 call sites).

### 1.2 The tree (target)

Plain `-` bullets, as in `10-structure.md`. Each domain has the **standard shape** of 1.3. Example key files are named; new ones
carry the `_4.11` §2 PROPOSED names.

- Assets/
  - Framework/  -- code that behaves the same for every wall; one folder per domain, each a would-be package (Runtime / Editor / Tests)
    - Services/  -- domain 1: the shared ground every domain reads; nothing in it names a domain above
      - Runtime/  -- asmdef TileStories.Services (non-visual)
        - Core/  -- DevLog, LogDomain, Ids; the small shared value types
        - Documents/  -- WallDocuments (Load<T>(key) through an IDocumentSource), DocumentKey, AddressablesDocumentSource, MemoryDocumentSource (tests)
        - Profile/  -- VisitorProfile (P.profile), ProfileValues (the Lab's pv), Profiled<T> + OwnValue<T> (EDITOR_INDEX 5.8), ScopeDimensions, ScopeShownRule (item tags), AudienceDefinition, VisitLengthDefinition
        - Words/  -- Words (ex CardStrings), WordTable (ex CardStringTable), WordSources, LanguageService, LanguageRule (ex CardLanguageRule), Glossary, GlossaryMarkup, Term (+ synonyms)
        - Motion/  -- MotionService, ReduceMotionRule, MotionKind
        - Media/  -- MediaRecord, MediaRef, MediaLibrary, MediaReadyRule, MediaLadderRule, IMediaSource, AddressablesMediaSource, ScopedMediaSource
        - Effects/  -- EffectDefinition, EffectLibrary, EffectUse (+ When), EffectResolveRule, EffectGateRule (the looks; playing them is the wall's)
        - Voice/  -- GuideVoiceService, VoiceSet, VoiceLineRegistry (each domain registers its lines), NarrationClock
        - Speech/  -- ITranscriber, SpeechInput, VoiceStateMachine (moved out of Search: Ask uses it too)
        - Saves/  -- ISaveStore, DeviceStateStore, PlayerPrefsSaveStore, MemorySaveStore
        - Visit/  -- VisitSession (visit id, start), VisitClock (the visit's elapsed time, read by guidance and routes)
        - Metrics/  -- MetricsEvent (the one event schema), Metrics (the port every domain logs to), IMetricsSink
        - Sound/  -- UiSoundService, HapticsService (App 1.4)
        - Resources/TileStories/  -- framework default media stock (CardMediaLibrary, CC0 files); Resources.Load paths unchanged
        - Ui/  -- asmdef TileStories.Services.Ui: UI Toolkit shared by every screen
          - Theme/  -- ThemeAsset, ThemeController, ThemeModeRule, ThemeResolver, TileStoriesTheme.tss, Generated/, Fonts/
          - Components/  -- [any panel] the shared components (MediaFrame, CarouselElement, OpenRowView, ...); never name a host
          - Icons/  -- UiIcons (the Lab's UI_ICONS)
          - Router/  -- ScreenRouter (IScreenRouter), ScreenRegistry, OverlayRegistry, ActionRegistry (the Lab's screenDef / overlayDef / actionDef)
          - Offers/  -- OfferRegistry: the rows the guide's star menu and Explore list; each domain adds its own, with its group (§9 q11)
          - Shared/  -- SafeAreaHelper, ScreenUIHit, UrlOpener, UIAccessibility, PanelSettings.asset
      - LookKit/  -- asmdef TileStories.LookKit, unchanged: reusable effects, references nothing of the project
      - Editor/  -- asmdef TileStories.Services.Editor
        - Parts/  -- App 1.1 Profiles, 1.2 Design system, 1.4 Sound and haptics, 1.5 Policy, 1.6 On every wall; Library 5.1-5.7; Languages & Terms 8.1-8.3
        - Theme/  -- ThemeUssGenerator, ThemeAssetEditor, HeroTitleMeasure
        - Fonts/  -- FontAtlasBuilder, ShippedTextCharacters
        - Media/  -- VttTextImporter, MediaMakeWindow + MediaJob (Make media), CardMediaLibraryGenerator
        - Voice/  -- VoiceCoverageCheck (the Lab's voice-coverage)
        - DevLogMenu.cs
      - Tests/  -- EditMode/ (TileStories.Services.Tests.EditMode), PlayMode/ (TileStories.Services.Tests.PlayMode)
    - Wall/  -- domain 2: the picture, tracking, places, zones, markers, labels, On tap, Wall Life's uses played
      - Runtime/  -- asmdef TileStories.Wall
        - Data/  -- WallConfigData (identity, plane, marker system), POIData (+ today, built_years, lost_year, facts, links), PositionData, WallZone, WallSection, RegionShape, StandingSpot, CaptionAnchor, taxonomy entries, TaxonomyNames
        - Places/  -- POIPositionResolver, PoiSubtitle, WallAxisRule, ConditionScale, FacetRules, PlaceNumberRule, TopicRankRule
        - Zones/  -- WallSectionCutter, ZonePlanRule
        - Geometry/  -- WallGeometry (shapes, offsets, slices: the Lab's geometry.js)
        - Session/  -- WallSession (load, wait for tracking, spawn markers, Ready), IWallHost
        - Tracking/  -- asmdef TileStories.Wall.Tracking: IWallTracker, ImmersalWallTracker, WallArSurface, Screen/ScanningView ("looking for the wall")
        - Zoom/  -- ARZoomState, ARZoomMath, ARZoomGestureInput, ARZoomController, Screen/ZoomControlView (.uxml/.uss)
        - Markers/  -- palettes, MarkerVisualResolver, MarkerHierarchyResolver, MarkerOverlapResolver, ClusterGrouping, LODController, IMarkerLayer (time and topic layers plug in), World/ (MarkerView, MarkerClusterView, effects, POI_Marker.prefab, Fonts/, Icons/, Rings/, Shapes/)
        - Selection/  -- SelectionEventBus, SelectionHighlightController, ZoomOnSelectController
        - OnTap/  -- OnTapLayout, TapSlopRule, Screen/OnTapView
        - WallLife/  -- EffectDirector (plays EffectUses), WallHostRule (the file / code twin / still ladder), World/ (the hosts: living panel, video quad, sprite, model)
        - Strip/  -- WallStripView (ex MinimapView, inferred), StripScrubManipulator: the wall overview that search and routes draw on
        - Captions/  -- World/CaptionAnchorView, World/UnderRiverLayer
        - Standing/  -- StandingSpotRule, Screen/StandHereHint, Screen/StepBackHint
        - Dev/  -- Phase A harnesses, data lists and their gallery scenes (markers, clusters, displacement, orientation, effects, outline, demo field), MockLocalizationProvider, DevCameraInput
      - Editor/  -- asmdef TileStories.Wall.Editor
        - Parts/MarkerConfig/  -- 2.1 Categories, 2.2 Hierarchy Levels, 2.3 Labels and tags, 2.4 Markers, 2.5 Orientation, LOD, Zoom, Displacement, 2.7 Test
        - Parts/Places/  -- 3.1 The wall (identity, Tracking, standing spots, On the wall, captions), 3.2 Zones, 3.3 a POI (1 identity, 2 position and shape, 3 marker look, 5 On the wall, 6 Buttons on tap)
        - Rig/  -- RigLifecycle, MarkerEditDetector, FacingEditAdvice, PoiFocusResolver, PoiRotationResolver, RigSafetyCheck, RigBuildCheck
        - Defaults/  -- DefaultCategoryStyles, DefaultBadgeCategories, DefaultOutlineLevels, LodAutoSuggest, LodEditorRules
        - LiveSync/  -- the marker, effects, orientation, level, LOD, zoom, displacement and demo appliers
      - Tests/  -- EditMode/, PlayMode/ (the LivingRoom POI sets: the Lamp, the Painting, the Camera)
    - Time/  -- domain 3 (namespace TileStories.TimeAxes, see 7.1): the wall's axes, the one TimeState, the control, the day, the loupe
      - Runtime/  -- asmdef TileStories.Time
        - Data/  -- WallTimeDefinition, TimeAxisDefinition (kind Years | Day), TimeStop, TimeHighlight, TimeLoupeSettings, TimeTag
        - Axes/  -- TimeRule (+ ZoomHour), ParseDate, TimeValidator, PlaceTimeRule, LifeLine, TimeState (+ Glide), TimeHost
        - Control/  -- TimeOfferRule, Screen/TimeControlView (Slider), Screen/TimeDayDial (RadialSlider)
        - Day/  -- SolarRule, DuskRule, DayLookRule, World/DayLookVolume (URP Volume), World/NightFloor shader
        - Loupe/  -- TimeLoupeRule, WhatChangedRule, Screen/TimeLoupeView, World/TimePatchView (stencil)
        - Markers/  -- TimeMarkerLayer (an IMarkerLayer: the sweep's pops)
      - Editor/  -- Parts/WallTimePart (3.1 The wall > Time), LiveSync/TimeApplier
      - Tests/  -- EditMode/ (the Lab's time-plan Node tests ported), PlayMode/ (the time scenes)
    - Geo/  -- domain 4 "the map": the wall in the world, today's spots, map layers, the way, Today's city
      - Runtime/  -- asmdef TileStories.Geo
        - Data/  -- WallGeoreference, ControlPoint, MapLayerAsset
        - Fit/  -- GeoWarp, GeoToWall, WallToGeo, StripCameraProjection
        - Layers/  -- World/MapLayerView (drape, chalk)
        - Way/  -- YouAreHereRule, GeoDirectionRule, MapsHandoffRule, StaticMapProjection, Screen/ (YouAreHereView, DirectionBadgeView, MapsHandoffView)
        - City/  -- CityMapRule, PlaceFateRule (pins on the condition scale), Screen/CityMapView, World/CityMeshView (§9 q6 a)
      - Editor/  -- Parts/GeoreferencePart (3.1 > Tracking > Georeference), Pick/ (GeoMapPicker, GeoSnap, WikidataProposer, PointProposer), Bake/ (GeoBake -> MapLayerAsset, CityMeshBaker (inferred))
      - Tests/
    - Find/  -- domain 7, part 1: the one finder (below the guide, which asks it)
      - Runtime/  -- asmdef TileStories.Find
        - Data/  -- SelectFilterSearchSettings
        - Index/  -- SearchIndex (ex POISearchIndex), SearchTokenizer, SearchTextDistance, SearchKeywordSources, IFindSource, IFindHider
        - Query/  -- PlaceFinder, FindQuery, FindEntry, RecentSearches, FacetFilterRule, CategoryFilterRule, FindHost
        - Screen/  -- SearchFieldView, SuggestionListView, PlaceRowView, PlaceSummaryView, FilterSheetView, ChipRowView, ResultsListView, SearchUI.uss
        - Loupe/  -- WallLoupeRules, LoupePanManipulator, Screen/WallLoupeView
        - Dev/  -- SearchDemoLayout, SearchDemoSpawner, SearchDemoCheck
      - Editor/  -- Parts/SelectFilterSearch (2.6), KeywordListText, LiveSync/SearchApplier
      - Tests/
    - Card/  -- domain 5: the sheet, its stops, blocks, elements, navigation, audiences' lenses, media viewers
      - Runtime/  -- asmdef TileStories.Card
        - Data/  -- CardSettings, CardSectionSettings, CardComponentSettings, CardLocateSettings, POICardData (keyed by place id), BlockData, BlockTemplateData, LearnMoreLink
        - Blocks/  -- BlockRegistry, BlockKindDefinition, BlockFieldDefinition, BlockStackBuilder, CardServices, the block rules; one folder per family: About/, Stories/, Visit/, Media/, Play/, Community/, Ar/, Guides/, Meta/, Navigation/ (each BuiltInBlocks.<Family>.cs + its views + its .uss)
        - Elements/  -- ElementRegistry, element rules, ComposedBlockView
        - Sheet/  -- SheetStopRule, HeroRule, HeroMotionRule, Screen/ (PoiCardHost, PoiCardSheetView, BlockStackView, PoiCard.uss, CardTokens.uss)
        - Navigation/  -- CardNavModel, NavBarRule, NavController, Screen/ (NavBarView, NavSlots, CardChromeView, ...)
        - Light/  -- Screen/ CardLight + the two UI Shader Graphs
        - Audio/, Video/, Preview/, ArPlacement/  -- CardAudioService, card video, CardPreviewStage, ArPlacementService (moved whole)
        - Viewers/  -- PictureViewer, ZoomPanSurface, ModelFitRule, TurntableRule, PanoramaGyroRule
        - Lenses/  -- See it as: LensRule, Screen/LensChipsView
        - TimeChip/  -- CardTimeChip, SeeItOnWall (reads TimeState)
        - State/  -- CardLocalState, ICardEvents, poll and collect stores
        - Dev/  -- CardGalleryDefinitions.*, CardGalleryHarness, CardNavGallery*, Manual* outputs, GalleryVideo/, the gallery scenes
      - Editor/  -- Parts/DetailCard/ (4.0-4.7), Parts/PlaceCard/ (3.3 > 7 Card, 10 Lenses, Learn more), BlockFields/ (BlockFieldDrawer + .Values/.References/.Assets), Templates/, Starters/, LiveSync/CardApplier
      - Tests/  -- EditMode/, PlayMode/ (ReferenceCard's Ribeira Palace), Live/ (the Editor -> running card pushes)
    - Guide/  -- domain 6: the tour, the dock, the person, the mascot and its props, guidance's tips, Ask
      - Runtime/  -- asmdef TileStories.Guide
        - Data/  -- GuideConfig, GuideTour + TourStep (per place, keyed by place id), GuideQuestion, GuidanceCatalog, AgentSettings
        - Tour/  -- TourFromCardRule (the autotour), TourStageResolver, BalloonLeashRule, LookAwayRule, WorldTourController, Screen/TourBalloonView, World/StepOnWallView
        - Dock/  -- Screen/ (GuideDockView, ReadAlongView, TeleprompterView)
        - Mascot/  -- AzuDirector, GestureLibrary, AzuLadder, RequestRunner, AzuIdle, MascotProp, World/ (the mascot prefab, bone sockets)
        - Guidance/  -- GuidanceSchedulerRule (the Lab's gdPick), GuidanceService, Screen/TipView
        - Ask/  -- AskIntentRules, InTourAskRule, IAskTool + AskToolRegistry, GuideAgent (the model's client), Screen/AskView
        - StarMenu/  -- Screen/GuideButtonView: the star and its menu, drawn from the OfferRegistry
      - Editor/  -- Parts/Guide/ (7.0-7.6), Parts/PlaceTour (3.3 > 8 Guide script), Gestures/, Ladder/
      - Tests/
    - Stories/  -- domain 8: the beat, the shelf, the weave, endings, the reel; moments: acts, shows, journeys, the sound walk
      - Runtime/  -- asmdef TileStories.Stories (+ Unity.Timeline)
        - Data/  -- StoryDefinition, StoryBeat, StoryChoice, WallMomentDefinition, WallSceneDefinition
        - Story/  -- StoryRule, StoryRunner, WorldToScreenPoint, Screen/ (ReelView, RestView, HonestyLabelView, HowWeKnowSheet)
        - Shelf/  -- StoryShelfRule, StoryMemory, StoryOfferRule, StoryEndRule, Screen/StoryShelfView, StoryBlocks (registers "A story here" into the card)
        - Weave/  -- StoryWeaveRule (read by RouteRunner)
        - Moments/  -- WallMomentRule, ShowShotRule, GoodSpotRule, FilmPathRule, ShowWatchRunner, JourneyRule, DayShowRule, MomentFilmRunner, SoundWalkRule
        - Scenes/  -- ActsRule, CompareWipeRule, WallSceneActs (Timeline track types), World/ (act region quads, GridReveal shader, wipe mask)
      - Editor/  -- Parts/Stories (6.4), Parts/Moments (6.3), Parts/PlaceStory (3.3 > 7 the card's own story)
      - Tests/
    - Routes/  -- domain 7, part 2: the planner, state, runner, strip layer, welcome, My list, the time panel, suggestions
      - Runtime/  -- asmdef TileStories.Routes (+ Unity.Splines)
        - Data/  -- WallRoute, RouteStop, RouteRules, RouteTheme
        - Plan/  -- RoutePlanner, ImportanceRule, StopTrimRule, RouteTimeEstimator, VisitDepth
        - Run/  -- RouteState, RouteRunner, RouteStack, RoutePlace (save), RouteChoices, CrowdRule, RouteLeadRule, OpenCircuitRule, AmbientPivotRule
        - Mine/  -- VisitorList, VisitorRoute, WallRouteBuilder (CopyStops, FromPlaces), TopicRouteRule
        - Way/  -- WayTargetRule, World/RouteLineView
        - Welcome/  -- Screen/WallWelcomeView
        - Panel/  -- Screen/ (VisitDepthPanelView, RouteStopToggleBar, the route's strip layer)
        - Suggest/  -- SuggestGraph, SuggestRules, SuggestLines, SuggestionRanker, SuggestionMomentRule, SessionTasteProfile, OfferPace, Screen/ForYouView
      - Editor/  -- Parts/SharedRules (6.0), Parts/Routes (6.1)
      - Tests/
    - Games/  -- domain 9 "play": hunt, puzzle, quest, rally, sort, Guess the year, family roles, the question bank, the month's challenge
      - Runtime/  -- asmdef TileStories.Games
        - Data/  -- WallGame (one list, kind + kind fields), WallQuestion (+ Kind), MonthChallengeDefinition
        - Hunt/, Puzzle/, Quest/, Rally/, Sort/, Guess/  -- one folder per kind: its Plan / Rules, its runner, its Screen/ and World/ views (WallHunt + FindRule, WallPuzzle + SnapRule, WallQuest + QuestClue, QuizRally + NearMissRule, TimelineSort + SortPlan, YearScoreRule + GuessYearView)
        - Family/  -- FamilyMode, FamilyRoles (Pass the phone)
        - Challenge/  -- ChallengeProgressRule, ChallengeCodeRule, Screen/ChallengeDeskView
      - Editor/  -- Parts/Games (6.2), Parts/Questions (3.1 > Questions)
      - Tests/
    - Album/  -- domain 10: medals, stamps, the postcard and selfie, the visit card, share, What next?
      - Runtime/  -- asmdef TileStories.Album
        - Data/  -- MedalEntry, CaptureShareSettings
        - Medals/  -- MedalRule (+ Earned), StampRule
        - Capture/  -- CaptureFrameRule, CaptureOfferRule, PostcardComposer, PostcardStoryEditor, StickerSet, ClipRecorder, Plugins/ (iOS ReplayKit, Android MediaProjection)
        - VisitCard/  -- VisitCardModel, VisitPathRule, Screen/VisitCardView
        - End/  -- WhatNextRule, Screen/TourEndView, Screen/AlbumScreen
      - Editor/  -- Parts (1.3 > Capture and share, Album; 6.2 > Collections)
      - Tests/
    - Feedback/  -- domain 12: corrections, Learn more's sending, the opinion, study mode, consent, metrics, experiments
      - Runtime/  -- asmdef TileStories.Feedback
        - Data/  -- FeedbackSettings
        - Messages/  -- FeedbackMessageRule, Screen/ (ContentFeedbackForm, CardFeedbackFootView: placed in the card's foot slot)
        - Opinion/  -- OpinionAskRule, QuestionnaireScoreRule (SUS, UEQ-S), Screen/ (OpinionSheetView, QuestionnaireView)
        - Consent/  -- VisitorConsent, Screen/ConsentView
        - Metrics/  -- MetricsEventRule, MetricsLogger (the IMetricsSink), StudySheetRow
        - Experiments/  -- ExperimentRule (writes the visitor's variant into the profile)
        - Outbox/  -- FeedbackOutbox, its senders (Web3Forms, Unity Analytics, the study sheet), the offline queue
      - Editor/  -- Parts/Feedback (1.7)
      - Tests/
    - SharedPlay/  -- domain 11 "several phones": the clock and the events only
      - Runtime/  -- asmdef TileStories.SharedPlay (+ Netcode or Nearby, decided in its block)
        - Data/  -- SharedPlaySettings (roles off | guide)
        - Session/  -- SharedSessionRule (+ Applies), SessionRoster, SessionRole, SessionMode, SharedSession (the network)
        - BigScreen/  -- Screen/BigScreenView (a kiosk build joining as display)
      - Editor/  -- Parts (6.0 > Shared play, Roles)
      - Tests/
    - PoiEditor/  -- domain 13: the window's shell; the rows live with their domains
      - Editor/  -- asmdef TileStories.Editor (keeps today's name)
        - Window/  -- PoiEditorWindow, the tabs, the wall picker, Save, the top bar
        - Tree/  -- EditorIndex (the eight tabs and every node, as data: the Lab's ED_NODES), EditorPart (base), [EditorPart(node)], PartRegistry (TypeCache), "Not placed yet"
        - Kit/  -- FieldRows, RowLayout, IconButton, DeleteButton, SymbolTable, the word box, the tags widget, TaxonomyRowKeys, IdentityDeleteGuard, EditorNames, AssetPaths
        - Popups/  -- EditorPopup, EditorDecision, EditorNotice, HelpInfoPopup, EntryDetailsPopup, the pickers (moved whole)
        - Scope/  -- ScopeBar (the editing scope over the profile's dimensions)
        - Documents/  -- DocumentSet (the open wall's documents), DocumentHistory (undo per document, compound steps), DocumentIO
        - LiveSync/  -- ILiveApplier, LiveSyncDispatcher, LiveSyncPush
        - Checks/  -- EditorAlertItem, the runner of every domain's IEditorCheck (ex the empty Validation/)
        - DomainTest/  -- the Test sub-foldout every node ends with
        - Guards/  -- DevFeatureBuildGuard, DevFeatureBuildCheck
      - Tests/  -- EditMode/, Live/
    - AppShell/  -- not a domain: the composition root and the app's own screens (the Lab's "Screens and the phone")
      - Runtime/  -- asmdef TileStories.App
        - Boot/  -- AppBoot (loads the documents, then begins each IWallHost in level order; decides nothing)
        - Prefabs/  -- TileStoriesApp.prefab: one Host per domain, wired by serialized references
        - Screens/  -- Start/, Onboarding/, MainAr/, Explore/, Settings/, You/ (each its rule + Screen/ view)
      - Editor/  -- Parts/Screens (1.3 Start, Onboarding, Main AR, On tap, Explore, Settings and You), Wizard/ (later, Stage 5)
      - Tests/
    - TestKit/  -- asmdef TileStories.TestKit (test-only): TestEvidence, FixedFrameForTheRunBase, CardTestInput, BackgroundSafeInput, IsolatedVisitorState, ReferenceCard, LayoutStruggleGuard, FixtureTimes, TestRunRecorder, FrameworkPaths
      - Tests/  -- the architecture guards: RenderTargetGuardTests (every domain), AssemblyLevelTests (every asmdef against the level table), RulePurityTests, TestEvidenceRuleTests
  - Apps/  -- one self-contained folder per wall; no wall references another; Framework never references a wall (shape in 7.3)
    - LivingRoom/  -- the dev and test wall
    - Panorama/  -- the museum's 22 m wall
    - Chafariz/, Mural/, TestWall/  -- unchanged scaffolds
  - AddressableAssetsData/  -- Addressables settings and the groups (one set per wall: documents, media per pack tier, voice per language)
  - Plugins/, Settings/, XR/, TextMesh Pro/, UI Toolkit/  -- third-party and Unity-generated, unchanged
- (retired) Assets/Dev/, Assets/Resources/, Assets/StreamingAssets/<Wall>/  -- see §5

### 1.3 The standard shape of a domain (uniform for all 13)

- `<Domain>/Runtime/` -- the runtime assembly `TileStories.<Domain>`.
  - `Data/` -- the records of the domain's documents (the shapes of `_4.11` §3), `[Serializable]` and nothing else. It is the
    domain's contract with the Editor and with the domains above.
  - `<Feature>/` -- one folder per feature, named by the visitor's or the Index's word (Axes, Control, Day, Loupe...). Inside it:
    - **rules**: `...Rule` / `...Rules` / `...Plan`: pure C#, EditMode-tested; the Lab's `*-plan.js` port one to one, beside the
      code that uses them, as in the Lab, where `time-plan.js` sits beside `time-control.js`;
    - **live**: `...State`, `...Runner`, `...Controller`, `...Service` (plain C#) and one thin `...Host` MonoBehaviour per domain;
    - `Screen/`: UI Toolkit views on the screen panel;
    - `World/`: what is anchored to the wall (uGUI world-space canvases for text and markers; renderers, meshes, lines, shaders,
      Volumes for the rest).
    UI Toolkit views that draw on any panel (blocks, components) sit in the feature folder itself and never name a host.
  - `Dev/` -- Phase A harnesses, their data lists and their gallery scenes. They stay in the runtime assembly, as today's `DevTools`,
    and are gated by `DevFeatureBuildGuard`.
- `<Domain>/Editor/` -- `TileStories.<Domain>.Editor`: `Parts/` (one `EditorPart` per Index part it owns), `LiveSync/`, plus domain
  tools (Bake, Pick, Rig, Defaults).
- `<Domain>/Tests/` -- `EditMode/` (`TileStories.<Domain>.Tests.EditMode`), `PlayMode/` (`...Tests.PlayMode`), and `Live/` only where
  an Editor row pushes into Play Mode.

**Why feature folders and not `Data/ Rules/ Runtime/` folders (`_4.11` §6 A).** A domain-wide `Rules/` folder would hold about
100 files in the card. It would also split every feature three ways again, which is the split this proposal removes from `UI/`.
The pure / live / view line is kept by suffix, and a guard (`RulePurityTests`) fails any `...Rule` that derives MonoBehaviour,
touches `GameObject` / `Object.Find*`, or holds static mutable state. The render-target line is kept by folder (`Screen/`,
`World/`), and a guard enforces that too. Only `Data/` is a layer folder: a domain's documents are read and written as a whole.

### 1.4 Where each domain's pieces live

| # | Domain (folder) | Data (`Data/`) | Rules (pure, EditMode) | Live (state, runners, host) | Views (`Screen/` · `World/`) | Editor rows (node › part) |
|---|---|---|---|---|---|---|
| 1 | Services | AudienceDefinition, MediaRecord, EffectDefinition / EffectUse, WordTable, theme | ScopeShownRule, ReduceMotionRule, MediaReadyRule, EffectResolveRule, LanguageRule | VisitorProfile, ProfileValues, LanguageService, MotionService, GuideVoiceService, VisitClock | Ui/Components, Ui/Router, Ui/Theme | App 1.1, 1.2, 1.4-1.6 · Library 5.x · Languages & Terms 8.x |
| 2 | Wall | WallConfigData, POIData, WallZone, WallSection, StandingSpot | MarkerOverlapResolver, ClusterGrouping, WallSectionCutter, TapSlopRule, PlaceNumberRule | WallSession, LODController, EffectDirector | Screen: OnTapView, WallStripView, ZoomControlView · World: MarkerView, CaptionAnchorView, Wall Life hosts | Marker Config 2.1-2.5, 2.7 · Places 3.1, 3.2, 3.3 (1-6) |
| 3 | Time | WallTimeDefinition, TimeAxisDefinition, TimeStop, TimeLoupeSettings | TimeRule, PlaceTimeRule, TimeLoupeRule, SolarRule, DayLookRule, TimeOfferRule | TimeState, TimeHost | Screen: TimeControlView, TimeDayDial, TimeLoupeView · World: TimePatchView, DayLookVolume | Places 3.1 › Time |
| 4 | Geo | WallGeoreference, ControlPoint, MapLayerAsset | GeoWarp, YouAreHereRule, GeoDirectionRule, MapsHandoffRule, CityMapRule, PlaceFateRule | GeoHost | Screen: CityMapView, DirectionBadgeView · World: MapLayerView, CityMeshView | Places 3.1 › Tracking › Georeference; 3.3.1 Today (pick) |
| 7a | Find | SelectFilterSearchSettings | SearchTokenizer, SearchTextDistance, FacetFilterRule, WallLoupeRules | SearchIndex, PlaceFinder, FindHost | Screen: SearchFieldView, PlaceRowView, WallLoupeView | Marker Config 2.6 |
| 5 | Card | CardSettings, POICardData, BlockData, BlockTemplateData | SheetStopRule, HeroRule, NavBarRule, BlockStackBuilder, ModelFitRule | PoiCardHost, NavController, CardAudioService | Any panel: block views · Screen: PoiCardSheetView, NavBarView | Detail Card 4.x · Places 3.3 › 7 Card, 10 Lenses |
| 6 | Guide | GuideConfig, GuideTour, GuidanceCatalog, AgentSettings | TourStageResolver, BalloonLeashRule, LookAwayRule, GuidanceSchedulerRule, AskIntentRules | WorldTourController, AzuDirector, RequestRunner, GuidanceService, GuideAgent | Screen: GuideDockView, TourBalloonView, AskView, GuideButtonView · World: mascot, StepOnWallView | Guide 7.x · Places 3.3 › 8 Guide script |
| 8 | Stories | StoryDefinition, StoryBeat, WallMomentDefinition, WallSceneDefinition | StoryRule, StoryShelfRule, StoryWeaveRule, WallMomentRule, ActsRule, FilmPathRule | StoryRunner, ShowWatchRunner, StoryMemory | Screen: ReelView, StoryShelfView · World: act quads, wipe mask; Timeline | Experiences 6.3, 6.4 · Places 3.3 › 7 (story) |
| 7b | Routes (+ Suggest) | WallRoute, RouteStop, RouteRules, RouteTheme | RoutePlanner, ImportanceRule, StopTrimRule, CrowdRule, SuggestRules, SuggestionRanker | RouteState, RouteRunner, RouteStack, VisitorRoute | Screen: WallWelcomeView, VisitDepthPanelView, ForYouView · World: RouteLineView | Experiences 6.0, 6.1 |
| 9 | Games | WallGame, WallQuestion, MonthChallengeDefinition | HuntRules, SnapRule, NearMissRule, SortPlan, YearScoreRule, ChallengeCodeRule | WallHunt, WallPuzzle, WallQuest, QuizRally, TimelineSort, FamilyMode | Screen: GuessYearView, ChallengeDeskView · World: hunt and puzzle pieces | Experiences 6.2 · Places 3.1 › Questions |
| 10 | Album | MedalEntry, CaptureShareSettings | MedalRule, StampRule, CaptureFrameRule, CaptureOfferRule, VisitPathRule | PostcardComposer, ClipRecorder | Screen: VisitCardView, TourEndView, AlbumScreen | App 1.3 › Capture and share, Album · 6.2 › Collections |
| 12 | Feedback | FeedbackSettings | FeedbackMessageRule, OpinionAskRule, QuestionnaireScoreRule, MetricsEventRule, ExperimentRule | MetricsLogger, FeedbackOutbox | Screen: ConsentView, OpinionSheetView, CardFeedbackFootView | App 1.7 |
| 11 | SharedPlay | SharedPlaySettings | SharedSessionRule | SharedSession, SessionRoster | Screen: BigScreenView | Experiences 6.0 › Shared play |
| 13 | PoiEditor | (the documents of every domain, through DocumentSet) | ScopeBar rules, DocumentHistory | the window | (IMGUI) | the tree, the kit, the scope bar |

---

## 2 · Assemblies and their reference graph

### 2.1 Recommendation: option D, domain packages (B now, on the domain-first layout)

| Option | What it is | For | Against |
|---|---|---|---|
| A (`_4.11` recommended) | Domain folders inside `Framework/Runtime`, one runtime assembly | Least work, nothing moves | The arrows of `_4.11` §1 are a convention only; full recompiles; flat namespace; tests flat; the POI Editor stays one partial class |
| B (`_4.11`) | One asmdef per domain | The arrows become compile errors | `_4.11` defers it "until crossed"; with a monolith first, the later split costs more than doing it once now |
| C | By layer | -- | Rejected by §1.4, and rightly |
| **D (this proposal)** | **B, on folders `Framework/<Domain>/{Runtime,Editor,Tests}`** | Compile-time arrows; incremental compiles (a Games edit recompiles Games and the five assemblies above it, not 150k lines); per-domain `internal` = a real API surface; per-domain test selection; Stage 6 package extraction for free; an agent working on Time reads one folder | About 55 asmdefs; the POI Editor must become parts (P0b); `WallSession` must split; one `[SetUpFixture]` per PlayMode test assembly; `InternalsVisibleTo` per domain |

"B later, once A is stable" is the costliest path: every block written under A adds code that crosses the arrows the split must
later undo.

### 2.2 The levels (each assembly references only lower levels; asmdef references are explicit, not transitive)

```
L0  TileStories.LookKit                      (existing; references nothing)
L1  TileStories.Services                     (+ Unity.Addressables, Unity.Localization if chosen)
L1u TileStories.Services.Ui                  -> Services, LookKit
L2t TileStories.Wall.Tracking                -> Services            (+ Immersal.Core, Unity.XR.ARFoundation)
L2  TileStories.Wall                         -> Services, Services.Ui, Wall.Tracking (+ Unity.TextMeshPro, Unity.InputSystem)
L3  TileStories.Time                         -> Wall, Services(.Ui) (+ URP for the Volume)
L3  TileStories.Find                         -> Wall, Services(.Ui)
L4  TileStories.Geo                          -> Time, Wall, Services(.Ui)
L5  TileStories.Card                         -> Geo, Time, Wall, Services(.Ui), LookKit
L6  TileStories.Guide                        -> Card, Find, Time, Wall, Services(.Ui) (+ glTFast if the mascot loads GLB at runtime)
L7  TileStories.Stories                      -> Guide, Card, Geo, Time, Wall, Services(.Ui) (+ Unity.Timeline)
L8  TileStories.Routes                       -> Stories, Guide, Find, Time, Wall, Services(.Ui) (+ Unity.Splines)
L9  TileStories.Games                        -> Routes, Guide, Find, Time, Wall, Services(.Ui)
L10 TileStories.Album                        -> Games, Routes, Time, Services(.Ui)
L11 TileStories.Feedback                     -> Album, Card, Routes, Stories, Services(.Ui) (+ Unity Analytics)
L11 TileStories.SharedPlay                   -> Games, Routes, Stories, Find, Time, Services (+ the network package)
L12 TileStories.App                          -> every runtime assembly
Editor: TileStories.Editor (PoiEditor shell)  -> Services, Services.Ui
        TileStories.<D>.Editor               -> TileStories.Editor, TileStories.<D>, lower runtimes, lower <D>.Editor (e.g. Card.Editor -> Wall.Editor's PoiRef popup)
Tests:  TileStories.<D>.Tests.EditMode       -> <D>, <D>.Editor, TileStories.Editor, TestKit
        TileStories.<D>.Tests.PlayMode       -> <D>, TestKit
        TileStories.TestKit                  -> any runtime it needs (test-only: defineConstraints UNITY_INCLUDE_TESTS)
Apps:   TileStories.Apps.<Wall>              -> the domains it extends; referenced by nothing but its own tests
```

Checks against `_4.11` §1: every arrow there is a downward reference here; nothing points up. Three places differ from §1 and are
deliberate:
- **Find sits below the Guide**, because Ask asks it.
- **Suggest sits inside Routes**, below Routes' views, because it reads Stories.
- **Card -> Geo**, for the Today Map block (`_4.12` sheet 5 puts `TodayMapBlockView` in the card, and §6 orders the map before
  "the card's time and today").

**`AssemblyLevelTests`** (in TestKit) reads every `.asmdef` and fails on any reference to the same or a higher level. The compiler
only enforces what an asmdef declares, so this test is what stops someone from adding an upward reference to the asmdef itself.

---

## 3 · Cross-domain plumbing

### 3.1 Five mechanisms, chosen in this order

1. **Downward call.** A higher domain references a lower one and calls its public API. This is the default (Routes calls
   `PlaceFinder`; Games calls `RouteState`).
2. **Typed event on the owner.** A lower domain exposes C# events on the object that owns the change, and a higher one subscribes:
   `TimeState.Changed(TimeChange)`, `RouteState.StopDone`, `StoryRunner.BeatStarted`, `VisitorProfile.Changed`,
   `ScreenRouter.ScreenChanged`, `WallSession.Ready`. This replaces the Lab's `emit("configChanged" | "profileChanged" |
   "screenChanged")` one to one. There is **no global string-keyed bus**, because a typed event names its owner and the compiler
   checks it.
3. **Plug-in registry, owned low.** When a lower domain must show or run what higher domains (or a wall) contribute, it owns a
   registry and they register at start (the proven `LivingRoomBlocks` pattern: `[RuntimeInitializeOnLoadMethod]` plus
   `[InitializeOnLoadMethod]`, idempotent). The registries:
   - `BlockRegistry` / `CardServices` (Card): Stories adds "A story here", a wall adds its own kinds;
   - `ScreenRegistry`, `OverlayRegistry`, `ActionRegistry` (Services.Ui): every domain's screens; the action "card" opens a place's card from Geo's city list;
   - `OfferRegistry` (Services.Ui): the star menu's and Explore's rows, each with its group (§9 q11 b);
   - `AskToolRegistry` (Guide): Routes adds ListAdd;
   - `IMarkerLayer` (Wall): Time's sweep, Routes' topic rank;
   - `IFindSource` / `IFindHider` (Find): Games adds the hunt's details and hides answers while it plays;
   - `VoiceLineRegistry` (Services): every line a domain says, for the coverage check;
   - the card's foot slot (Card): Feedback's `CardFeedbackFootView`;
   - `EditorPart` (PoiEditor shell): every domain's rows.
4. **Port in Services, implemented above.** These are cross-cutting sinks every domain needs before their owner exists in the
   graph:
   - `Metrics` / `IMetricsSink`, filled by Feedback's `MetricsLogger` after consent. It is a no-op until then, so block 1 can
     measure from the first test (`_4.12` §0);
   - `ISaveStore` (PlayerPrefs or a file);
   - `IScreenRouter`;
   - `IUrlOpener`;
   - `IMediaSource`;
   - `ITranscriber` (speech).
5. **Hosts wired by serialized references.** Each domain has one thin `<Domain>Host` MonoBehaviour (`TimeHost`, `FindHost`,
   `PoiCardHost`, `GuideHost`, `StoriesHost`, `RoutesHost`, ...). Each host references the lower hosts it needs by `[SerializeField]`
   on `TileStoriesApp.prefab`, which is `20-code-quality.md`'s "serialized references or small C# events", Unity's normal way.
   `AppBoot` loads the documents and calls `IWallHost.Begin(documents)` on the prefab's ordered host list. It holds no `if`
   about *what*. Plain C# objects get their dependencies by constructor, and views by `Bind(...)` as `IBlockView` /
   `NavController` do today. Tests build any slice with fakes.

**What stays static `Shared`:** only definitions and registries, meaning app-lifetime data also needed in Edit Mode (block kinds,
screens, offers). **Visit state is never static.** `TimeState`, `RouteState` and `StoryRunner` are instances made per wall load
by their host.

### 3.2 The shared state and its one owner each

| State | Owner (assembly) | Written only by | Read by |
|---|---|---|---|
| The visitor's profile (audience, length, style, mode, text, motion, lang) | `VisitorProfile` (Services) | Settings, Onboarding, Who's exploring, Feedback's experiment variant | everyone, through `ProfileValues` / `ScopeShownRule` |
| A value that varies by profile (the Lab's scope cells) | `Profiled<T>` in each owner's Data; read by `ProfileValues.Of(...)` | the POI Editor at the scope bar's cell | the owner |
| The language | `LanguageService` (Services) | `VisitorProfile.Set(Lang)` | words, voice, speech |
| Reduce Motion / Calm | `MotionService` (Services) | the profile and the theme's motion knob | every animation (`MotionKind`) |
| The visit (id, start, elapsed) | `VisitSession`, `VisitClock` (Services) | AppBoot | guidance pace, routes' minutes, metrics |
| The wall's time | `TimeState` (Time), one per wall | `TimeState.Set(value, by)`: the control, the sweep, a story beat, Ask's SetTime, SharedPlay (`by = Remote`, never echoed) | card chip, markers' time layer, map, stories, games, album postmark |
| The route | `RouteState` (Routes) | `RouteRunner`, My list | games, album, suggest, guide (quiet while the visitor leads) |
| The screen | `ScreenRouter` (Services.Ui) | its `Go`, `SheetTo`, `SetOverlay`, `Back`, `DoAction` | everyone |
| Device saves | `ISaveStore` (Services); each domain owns its keys (`RoutePlace`, `StoryMemory`, the album, `CardLocalState`) | the owner | the owner |
| Consent and the anonymous id | `VisitorConsent` (Feedback) | `ConsentView` | `MetricsLogger` |

### 3.3 The wall's documents (how data crosses domains)

- Each domain loads **its own documents** through `WallDocuments.Load<T>(key)` (Services). It declares its keys in one static
  class (`TimeDocuments.Key = "time"`).
- Records reference each other **by id, never by containment across domains.** A place's card is `cards/<placeId>.json` (Card),
  its tour is `tours/<placeId>.json` (Guide), and the place itself is `places/<placeId>.json` (Wall). This is the lowest-owner
  rule applied to files. It is also forced by the assemblies: Wall's `POIData` cannot hold Card's `POICardData`, as it does today.
- **The Editor shell** holds the open wall's `DocumentSet`. An edit snapshots **only the document it touches** (`DocumentHistory`);
  a gesture over several documents is one compound step (deleting a place asks each domain's `IPlaceReferences` first, which
  generalizes `IdentityDeleteGuard`). Save writes the changed documents. Live sync pushes a changed document to its domain's
  `ILiveApplier`, which replaces today's per-domain fingerprints.

### 3.4 Three flows, end to end

- **The visitor drags the time control to 1755.** `TimeControlView` (Time/Screen) calls `TimeState.Set(1755, by: Visitor)`, then
  `Changed` fires once:
  - `TimeMarkerLayer` (Time, a Wall `IMarkerLayer`) re-ranks markers;
  - `TimePatchView` shows the patches;
  - `CardTimeChip` (Card, subscribed) updates;
  - `MapLayerView` (Geo) dims today's layers;
  - `SharedSession` (SharedPlay) relays `{clock, axis, value}`, and other phones `Set(..., by: Remote)`;
  - `Metrics.Log(time, ...)` (port) reaches `MetricsLogger` after consent.
- **A tour step on the wall.** `RouteRunner` (Routes) starts a stop and calls `WorldTourController.Play(tour)` (Guide).
  `TourStageResolver` picks the stage. The step's words come from the card's blocks (`TourFromCardRule` over `POICardData`), its
  voice from `GuideVoiceService`. The balloon (Screen) follows the mascot (World) by `WorldToScreenPoint`.
- **The hunt finds a place.** `WallHunt` (Games) asks `IFindHider` to hide its answers in Find. On a find:
  `HuntState.Found` fires; Album's `MedalRule` (subscribed, Album is above Games) stamps it; `SharedSession` ticks it once per
  phone (§9 q8).

---

## 4 · Lab module families to Unity folders

| Lab (`src/`) | Unity folder | Notes |
|---|---|---|
| `core/state`, `core/undo` | `PoiEditor/Editor/Documents` (D, Undo), `Services/Runtime/Profile` (P) | `ui` is each view's own state; `LAB` is not ported |
| `core/scope`, `core/profile`, `audiences/audiences` | `Services/Runtime/Profile` | scope cells become `Profiled<T>` (EDITOR_INDEX 5.8) |
| `core/words`, `services/language` | `Services/Runtime/Words` | the "ui" kind is perhaps the Localization package (§8 D7) |
| `services/motion` | `Services/Runtime/Motion` | |
| `core/effects`, `core/catalogues` | `Services/Runtime/Effects`; element kinds: `Card/Runtime/Elements` | |
| `core/media`, `core/assets`, `media/library` | `Services/Runtime/Media`; the label pass views: `Card/Runtime/Viewers` | |
| `media/make` | `Services/Editor/Media` | Editor only |
| `services/voice`, `voice-live` | `Services/Runtime/Voice` | |
| `services/voice-coverage` | `Services/Editor/Voice` | |
| `core/theme`, `components/*` | `Services/Runtime/Ui/Theme`, `Ui/Components` | |
| `screen/router` | `Services/Runtime/Ui/Router` | |
| `core/ext` | none: typed events and registries (§3.1) | |
| `core/boot`, `core/open` | `AppShell/Runtime/Boot` | |
| `phone/feedback` (haptics) | `Services/Runtime/Sound` | |
| `world/wall`, `world`, `camera`, `pointing` | `Wall/Runtime/Session`, `Tracking`, `Zoom` | the AR camera replaces the 2D frame |
| `world/geometry`, `places`, `zones`, `zone-plan` | `Wall/Runtime/Geometry`, `Places`, `Zones`, `Data` | |
| `world/markers`, `labels`, `place-numbers` | `Wall/Runtime/Markers` | |
| `world/on-tap` | `Wall/Runtime/OnTap` | |
| `world/wall-life`, `wall-hosts` | `Wall/Runtime/WallLife` | |
| `world/standing-spots`, `caption-anchors`, `under-river` | `Wall/Runtime/Standing`, `Captions` | |
| `world/guide-button` | `Guide/Runtime/StarMenu` | rows from `OfferRegistry` |
| `world/time-plan`, `time-wall` | `Time/Runtime/Axes`, `Markers` | |
| `world/time-control`, `time-day`, `time-loupe` | `Time/Runtime/Control`, `Day`, `Loupe` | |
| `world/time-card` | `Card/Runtime/TimeChip` | |
| `world/time-play-plan` | `Time/Runtime/Loupe` (WhatChanged); `Games/Runtime/Guess` (YearScore) | |
| `world/time-journey` | `Stories/Runtime/Moments` | |
| `world/time-games` | `Games/Runtime/Guess`, `Sort` | |
| `world/geo-plan`, `geo-wall`, `map-layers`, `geo-way-plan`, `geo-way`, `city-screen`, `geo-rise` | `Geo/Runtime/Fit`, `Layers`, `Way`, `City` | |
| `world/geo-pick`, `geo-osm-lab`, `geo-wikidata-lab`, `geo-corners-lab`, `geo-heights-lab`, `geo-oldmap` | `Geo/Editor/Pick`, `Bake` | the `-lab` ones are authoring aids: Editor tools or not ported (inferred) |
| `card/*`, `blocks/registry`, `phone/sheet`, `grabber` | `Card/Runtime/*` | |
| `audiences/lenses` | `Card/Runtime/Lenses` | |
| `media/gallery`, `compare`, `model`, `panorama`, `stage` | `Card/Runtime/Viewers`, `Preview`, `ArPlacement` | |
| `guide/*` (but `tour-end`, scenes) | `Guide/Runtime/Tour`, `Dock`, `Ask` | |
| `mascot/*` | `Guide/Runtime/Mascot` | a prefab with bone sockets |
| `guidance/*` (but scenes) | `Guide/Runtime/Guidance`; `guidance/editor`: `Guide/Editor/Parts` | |
| `agent/agent`, `agent/tools`, `world/tour-asks`, `camera-ask`, `ask-plan` | `Guide/Runtime/Ask` | |
| `world/world-tour`, `tour-stage`, `balloon-leash`, `look-away`, `world-stage`, `step-onwall` | `Guide/Runtime/Tour` | |
| `world/find-plan`, `find`, `wall-loupe`, `loupe-plan` | `Find/Runtime/Index`, `Query`, `Screen`, `Loupe` | |
| `world/wall-route`, `route-*`, `visit-time`, `time-panel` | `Routes/Runtime/Plan`, `Run`, `Mine`, `Way`, `Panel` | |
| `world/wall-strip` | `Wall/Runtime/Strip` + Routes' and Find's layers | |
| `world/wall-welcome` | `Routes/Runtime/Welcome` | |
| `world/suggest*` (but scenes) | `Routes/Runtime/Suggest` | |
| `world/story-plan`, `story-show`, `story-editor`, `story-route` | `Stories/Runtime/Story`; `story-editor`: `Stories/Editor` | |
| `world/story-shelf-plan`, `story-shelf`, `story-weave` | `Stories/Runtime/Shelf`, `Weave` | |
| `world/wall-moments`, `moment-plan`, `wall-show`, `show-watch`, `sound-walk` | `Stories/Runtime/Moments` | |
| `world/wall-scene`, `wall-acts` | `Stories/Runtime/Scenes` | Timeline |
| `world/wall-hunt`, `wall-puzzle`, `wall-quest`, `wall-rally`, `wall-sort`, `wall-questions`, `game-plan` | `Games/Runtime/<Kind>`, `Data` | |
| `world/game-family` | `Games/Runtime/Family` | |
| `screen/challenge` | `Games/Runtime/Challenge` | |
| `screen/album`, `capture`, `capture-plan`, `visit-card`, `postcard-story`, `clip`, `guide/tour-end` | `Album/Runtime/*` | |
| `feedback/*` (but scenes) | `Feedback/Runtime/*` | |
| `phone/session-plan` | `SharedPlay/Runtime/Session` | |
| `phone/shared-play` | Lab-only frame; `BigScreenView` | |
| `screen/start`, `choose`, `main`, `explore`, `you`, `phone/shell`, `phone/settings` | `AppShell/Runtime/Screens` | |
| `editor/tree`, `plan`, `shell`, `kit`, `accordion`, `json`, `focus`, `demo` | `PoiEditor/Editor/Tree`, `Kit`, `Window`, `Documents` | |
| `editor/marker-tab`, `global-tab`, `world-rows` | `Wall/Editor/Parts` (and each row's owner) | |
| `editor/card-tab` | `Card/Editor/Parts` | |
| `editor/guide-tab`, `guide-voice`, `guide-gestures`, `guide-ladder` | `Guide/Editor` | |
| `editor/words-tab`, `texts`, `components`, `looks` | `Services/Editor/Parts` | |
| `editor/app-tab`, `app-main`, `app-screens` | `AppShell/Editor/Parts` + `Services/Editor/Parts` (by node) | |
| `editor/geo-pick` | `Geo/Editor/Pick` | |
| `*-scenes.js`, `agent/console`, `agent/scenes` | each domain's `Tests/PlayMode` (one fixture per scene, through controls the developer can press) | |
| Node tests of `*-plan.js` | each domain's `Tests/EditMode` | |
| `editor/selftest*`, `phone/preview-*`, `lab-*`, `world/long-wall`, `editor/feedback-log`, keys | not ported (PROTOTYPE_STRUCTURE "Lab-only") | |

---

## 5 · The existing Unity code

GUIDs survive every move done in Unity (or with the `.meta` beside each file), so scenes, prefabs and assets keep their
references. Paths in code do not survive: 165 hard-coded `Assets/Framework/...` / `Assets/Dev/...` strings sit in about 60 files
(source-scanning guards, generators, `POIEditorToolWindow.Constants.cs`, harnesses, tests). They become one `FrameworkPaths` table
in TestKit, plus one table for the Editor.

### 5.1 Stays (whole, only moved)

| Today | Becomes |
|---|---|
| `Runtime/UI/LookKit/` | `Services/LookKit/` (same asmdef) |
| `Runtime/UI/Theme/`, `UI/Components/`, `UI/Shared/` | `Services/Runtime/Ui/Theme`, `Components`, `Shared` |
| `Runtime/Tracking/{IWallTracker, ImmersalWallTracker, WallArSurface}` | `Wall/Runtime/Tracking/` (asmdef `TileStories.Wall.Tracking`) |
| `Runtime/Tracking/ARZoom*` | `Wall/Runtime/Zoom/` |
| `Runtime/Tracking/{MockLocalizationProvider, EditorCameraLook}` | `Wall/Runtime/Dev/` |
| `Runtime/POI/` (palettes, resolvers, LOD, clusters, displacement, stats) | `Wall/Runtime/Markers/` |
| `Runtime/POI/{POIPositionResolver, WallAxisRule}` | `Wall/Runtime/Places/` |
| `Runtime/POI/{POISearchIndex, SearchKeywordSources, SearchTokenizer, SearchTextDistance}` | `Find/Runtime/Index/` |
| `Runtime/POI/SynonymGroup` | `Services/Runtime/Words/Term` (the index 5.8 merges synonyms into 8.2 Terms) |
| `Runtime/UI/World/Markers/` | `Wall/Runtime/Markers/World/` (prefabs, fonts, icons, rings, shapes); `Selection*`, `ZoomOnSelectController` to `Wall/Runtime/Selection/` |
| `Runtime/UI/Screen/Zoom/` | `Wall/Runtime/Zoom/Screen/` |
| `Runtime/UI/Screen/{Search, Filter, Results}` | `Find/Runtime/Screen/` |
| `Runtime/UI/Screen/Search/` voice files (`ITranscriber`, `TranscriberFactory`, `VoiceStateMachine`, `VoiceSearchController`, `DebugTranscriber`) | `Services/Runtime/Speech/` |
| `Runtime/UI/Screen/Cards/` | `Card/Runtime/Sheet/Screen/`; `Navigation/` to `Card/Runtime/Navigation/Screen/`; `Light/` to `Card/Runtime/Light/` |
| `Runtime/Blocks/` (registry, kinds, rules) | `Card/Runtime/Blocks/`; `Navigation/`, `Elements/`, `Audio/`, `Video/`, `Preview/`, `Ar/`, `State/` to their `Card/Runtime/<Feature>/` |
| `Runtime/UI/Blocks/<Family>/` | `Card/Runtime/Blocks/<Family>/`, beside `BuiltInBlocks.<Family>.cs` (a kind's definition, rules, view and stylesheet in one folder) |
| `Runtime/Blocks/Media/` (`IMediaSource`, `CardMediaLibrary*`, `ScopedMediaSource`) | `Services/Runtime/Media/` |
| `Runtime/Blocks/State/DeviceStateStore` | `Services/Runtime/Saves/` (device-wide: recent searches, the last view) |
| `Runtime/Core/DevLog` | `Services/Runtime/Core/` |
| `Runtime/Resources/TileStories/*` | under the owner's `Resources/TileStories/...`, with the same inner path, so every `Resources.Load` string is unchanged |
| `Runtime/DevTools/` | split by domain into `Wall/Runtime/Dev`, `Find/Runtime/Dev`, `Card/Runtime/Dev` |
| `Assets/Dev/<Gallery>/` scenes | beside their harness in each domain's `Runtime/Dev/` |
| `Editor/Theme/`, `Fonts/`, `Import/` | `Services/Editor/Theme`, `Fonts`, `Media` |
| `Editor/POIEditor/Shared/Popups/` | `PoiEditor/Editor/Popups/` |
| `Editor/POIEditor/Shared/*` (rows, buttons, table, names, keys, delete guard) | `PoiEditor/Editor/Kit/` |
| `Editor/POIEditor/Shared/Default*`, `LodAutoSuggest`, `GlobalScene/LodEditorRules` | `Wall/Editor/Defaults/` |
| `Editor/POIEditor/RigLifecycle/`, `SpecificMarker/{MarkerEditDetector, FacingEditAdvice, PoiFocusResolver, PoiRotationResolver}`, `POIEditorRig*Check` | `Wall/Editor/Rig/` |
| `Editor/DevFeatureBuild*` | `PoiEditor/Editor/Guards/` |
| `Editor/DevTools/*` | the owner's `Editor/` (`ClusterPrefabWiring` to Wall; `CardGalleryVideoGenerator` to Card; `CardMediaLibraryGenerator` to Services/Media; `DevLogMenu` to Services) |
| `Apps/LivingRoom/Scripts/`, `Tests/` | unchanged in place; the asmdef is renamed `TileStories.Apps.LivingRoom` and its references are updated to the domains it extends (Card, Services) |

### 5.2 Splits

- **`Runtime/Core/WallConfigData.cs`** (878 lines):
  - to `Wall/Runtime/Data/`: `WallConfigData` (identity, plane, the marker system), `POIData`, `PositionData`, the taxonomy
    entries, the LOD, zoom, displacement, orientation and effect settings;
  - the search fields to `Find/Runtime/Data`;
  - the developer switches (`demo_field`, `outline_preview`, `displacement_demo`, `search_demo`, `effect_defaults.preview`,
    `edit_mode_preview_enabled`) to Editor-only state, as EDITOR_INDEX §5.8 already decided.
- **`Runtime/Core/CardConfigData.cs`** (717 lines): to `Card/Runtime/Data/`, one record per file. `POIData.card` leaves the place
  and becomes `cards/<placeId>.json`, keyed by place id.
- **`Runtime/Core/{MarkerShape, MarkerOutlineMode, MarkerVisualsParser}`** go to `Wall/Runtime/Markers/`.
  **`TaxonomyNames`** goes to `Wall/Runtime/Data/`, **`PoiSubtitle`** to `Wall/Runtime/Places/`, and
  **`SelectFilterSearchSettings`** to `Find/Runtime/Data/`.
- **`Runtime/Core/WallConfigLoader.cs`** becomes `Services/Runtime/Documents/WallDocuments` + `IDocumentSource` (Addressables in
  builds, the AssetDatabase in the Editor, memory in tests).
- **`Runtime/Core/WallSession.cs`** (763 lines) splits three ways:
  - `Wall/Runtime/Session/WallSession` keeps load, tracking, spawning and the marker `Apply*` methods;
  - `SearchIndex`, `ApplySearchSettings`, `SearchDataChanged` and the search demo go to `Find/Runtime/Query/FindHost`;
  - `CardSettings`, `ApplyCardSettings` and `CardSettingsChanged` go to `Card`'s `PoiCardHost`.

  The three demo spawners now called from `WallSession` (`WallSession.cs:69-70, 269-271`) attach through an `IWallDevHook` that
  the Dev code registers. That way the Wall session names no demo.
- **`Editor/POIEditor/` partial class** (P0b): the shell files (`POIEditorToolWindow.cs`, `.Constants.cs`) become
  `PoiEditor/Editor/Window` + `Tree` + `Kit` constants. Each `POIEditorToolWindow.<Section>.cs` + its `...Help.cs` becomes one
  `EditorPart` class in its domain:
  - `GlobalScene/*` goes to `Wall/Editor/Parts/MarkerConfig`, except `SearchFilter*`, which goes to `Find/Editor/Parts`;
  - `SpecificMarker/{SpecificMarker, PositionTabs, MarkerSceneEdit}` goes to `Wall/Editor/Parts/Places`;
  - `SpecificMarker/{CardContent, ComposedBlock, ElementRowEditor, ElementPreview, CardStarter, CardStarters, ElementEdits}` goes
    to `Card/Editor/Parts/PlaceCard`;
  - `DetailCard/*` goes to `Card/Editor/Parts/DetailCard`, with `BlockFieldDrawer*` in `Card/Editor/BlockFields`;
  - `ConfigData/*` goes to `PoiEditor/Editor/Documents`, where the full-config snapshot becomes per-document;
  - `AssetPaths/` goes to `PoiEditor/Editor/Kit`;
  - `LivePlayModeConfig/`: the dispatcher and push go to `PoiEditor/Editor/LiveSync`, and each `LivePlayMode<X>Applier` goes to
    its domain's `Editor/LiveSync`.

  The Editor tests that drive the window through `PoiEditorWindowHost` re-target the part through the same host.
- **Tests:**
  - `Tests/Editor` (120 files + `Blocks/` + `UI/`) and `Tests/Runtime` (113) split into `<Domain>/Tests/EditMode` and
    `<Domain>/Tests/PlayMode` by the type they test;
  - `Tests/Editor/Live` goes to `Card/Tests/Live` (and to another domain's `Live/` where one appears);
  - the shared fixtures go to `TestKit/`: `ReferenceCard`, `TestEvidence`, `CardTestInput`, `FixedFrameForTheRun` as a base +
    one line per PlayMode assembly, `IsolatedVisitorState`, `BackgroundSafeInput`, `LayoutStruggleGuard`, `FixtureTimes`,
    `TestRunRecorder`;
  - `UiRenderTargetGuardTests` becomes `TestKit/Tests/RenderTargetGuardTests`, which scans `**/Screen/**`, `**/World/**` and the
    any-panel folders of every domain, with its allow-list kept.

### 5.3 Renamed (recommended in the same block, all mechanical)

- `Runtime/Circuits/` (empty) becomes `Routes/`. "Route" is the Lab's and the Index's word.
- `CardStrings`, `CardStringTable`, `CardStringSources`, `CardLanguageRule`, `CardGlossary` become `Words`, `WordTable`,
  `WordSources`, `LanguageRule`, `Glossary`. The word table serves all 13 domains, and a `Card` prefix would mislead. This
  includes `CardStrings.asset` (its GUID kept). If the developer prefers fewer moving parts, keep the names: the move is what
  matters.
- `POISearchIndex` becomes `SearchIndex` (`_4.11` §2.4).
- `MinimapView` / `MinimapLayout` become `WallStripView` / `WallStripLayout` **(inferred** that the Lab's strip is today's "wall
  overview map"; confirm when the strip is built).
- Assembly `TileStories` disappears into the domain assemblies. `TileStories.Tests.Runtime` and `TileStories.Editor.Tests(.Live)`
  become the per-domain test assemblies.

### 5.4 Retired (empty scaffolds or superseded)

| Retired | Replaced by |
|---|---|
| `Runtime/Telemetry/` | `Services/Runtime/Metrics` + `Feedback/` |
| `Runtime/AI/` | `Guide/Runtime/Ask` |
| `Runtime/UI/World/GuideCharacter/` | `Guide/Runtime/Mascot/World` |
| `Runtime/UI/Screen/Onboarding/` | `AppShell/Runtime/Screens/Onboarding` |
| `Runtime/UI/Screen/Scanning/` | `Wall/Runtime/Tracking/Screen` |
| `Runtime/UI/Screen/Sharing/` | `Album/Runtime/Capture` |
| `Runtime/UI/Screen/Gamification/` | `Album/Runtime/Medals` (the medals replaced the badges, `_4.11` §2.7) |
| `Runtime/UI/Screen/Circuits/` | `Routes/` |
| `Editor/Validation/` | per-domain `IEditorCheck` + `PoiEditor/Editor/Checks` |
| `Editor/Baker/` | needed only if D5 picks ScriptableObjects |
| `Editor/Dev/` | nothing |
| `Editor/Wizard/` | `AppShell/Editor/Wizard` when Stage 5 builds it |
| `Tests/EditMode/` (legacy) | nothing |
| `Tests/Editor/MarkerAssets/` | nothing |
| `Assets/Resources/`, `Assets/Dev/PoiEditorLayout/` | nothing (empty) |
| `Assets/StreamingAssets/<Wall>/config.json` + the "Copy to StreamingAssets" step | the documents load through Addressables (D6) |

---

## 6 · Packages and where they enter

| Package | State | Enters (assembly) | Block |
|---|---|---|---|
| Immersal SDK, AR Foundation 6.3.5, ARCore, ARKit, XR Management | installed | `Wall.Tracking` only (nothing else names the SDK) | spike 1 |
| URP 17.3 (+ Shader Graph) | installed | Time (DayLookVolume, NightFloor, TimePatch stencil), Stories (grid reveal, wipe), Card (Light) | 2, 5 |
| Input System 1.19, TextMeshPro, UI Toolkit, Test Framework 1.6, glTFast 6.19 | installed | Wall (TMP, input); Services.Ui; tests; glTFast in Card (model_3d) and Guide only if the mascot loads at runtime (inferred: import as a prefab instead) | -- |
| **Addressables** (`com.unity.addressables`) | **add** | Services only (`AddressablesDocumentSource`, `AddressablesMediaSource`, the voice packs). Domains see `IMediaSource` / `WallDocuments` | 1 (spike 3) |
| **Localization** (`com.unity.localization`) | add if D7 | Services/Words (the "ui" word kind, Smart Strings for the language packs' grammar, Asset Tables for voice clips per locale over Addressables) | 1 |
| **Timeline** (`com.unity.timeline`; only the Director module is installed now) | **add** | Stories (WallSceneActs, shows, the reel); Guide only if tours get Timeline staging | 5 |
| **Splines** (`com.unity.splines`) | **add** | Routes (RouteLineView), Stories (FilmPathRule), and is what wall authors draw with | 5-6 |
| Unity Analytics (`com.unity.services.analytics`) | add | Feedback (one sender of the outbox); UnityWebRequest for Web3Forms and the study sheet | 1 |
| Netcode for GameObjects + Transport + Relay, **or** a Nearby plugin | add last (§9 q7) | SharedPlay only | 9 |
| Cinemachine (`com.unity.cinemachine`) | candidate | Stories (the film's shots, ShowShotRule) if the reel needs camera moves | decide in 5 |
| PSD Importer (`com.unity.2d.psdimporter`), ProBuilder | candidates, authoring only | `Apps/<Wall>` content (painted night layers, time patches); no framework code | when a wall needs them |
| Platform speech, share sheet, ReplayKit / MediaProjection | native plugins | Services/Speech (`ITranscriber`), Album/Capture/Plugins | 6, 8 |
| Newtonsoft JSON | **do not add** | -- | -- |

On Newtonsoft: keep `JsonUtility`, which is fast and IL2CPP-safe. Records stay flat (`kind` + that kind's fields, as the Lab's
shapes already are), and `Profiled<T>` holds the cells without dictionaries. Add Newtonsoft only for a shape that `JsonUtility`
truly cannot hold.

---

## 7 · Conventions

### 7.1 Namespaces and assemblies

- **Namespaces:**
  - one per domain, `TileStories.<Domain>` (rootNamespace = assembly name);
  - Editor code `TileStories.<Domain>.Editor` (keep fully qualifying `UnityEditor.Editor`, as `ThemeAssetEditor` already does);
  - tests `TileStories.<Domain>.Tests`;
  - feature sub-folders add **no** namespace segment, so a domain is one namespace. The domain-wide flat `TileStories` goes.
- **The one exception: Time's namespace is `TileStories.TimeAxes`.** A namespace `TileStories.Time` would shadow
  `UnityEngine.Time` in every assembly that references it (`Time.deltaTime` becomes CS0234). The folder and assembly may keep
  "Time".
- **Assembly names:**
  - `TileStories.<Domain>`, `TileStories.<Domain>.Editor`;
  - `TileStories.<Domain>.Tests.EditMode`, `.Tests.PlayMode`, `.Tests.Live`;
  - `TileStories.Apps.<Wall>`;
  - each runtime assembly has one `AssemblyInfo.cs` granting `InternalsVisibleTo` to its Editor and test assemblies only.

### 7.2 Names (the `_4.11` §2 vocabulary, made a rule)

| Suffix | Is |
|---|---|
| `...Definition`, `...Settings`, `...Data` | a record of a document, in `Data/` |
| `...Rule`, `...Rules`, `...Plan` | pure, EditMode-tested |
| `...State` | the one runtime state, one writer |
| `...Runner` | plays over time |
| `...Controller` | applies to the scene |
| `...Service` | implements a port |
| `...Host` | the thin MonoBehaviour per domain |
| `...View` | draws: under `Screen/`, `World/`, or a feature folder for any panel |
| `...Part` | an Editor part |
| `...Applier` | live sync |
| `...Check` | an Editor validation |

`_4.11` §9 q5's duplicates are settled by this table: one Rule and one View per feature; `TimeLoupeSettings`, `StoryWeaveRule`;
no `VisitPlanner`, `WallLoupe`, `LoupePlan`, `BadgeRule`, `BadgeView`, `DayAxis`.

Folder names:
- domains: `Services`, `Wall`, `Time`, `Geo`, `Find`, `Card`, `Guide`, `Stories`, `Routes`, `Games`, `Album`, `Feedback`,
  `SharedPlay`, `PoiEditor`;
- composition and support: `AppShell`, `TestKit`;
- inside a domain: `Data`, `Dev`, `Screen`, `World`, `Parts`, `LiveSync`, and feature names in the visitor's or the Index's words.

### 7.3 How a wall adds its own content and code (`Apps/<Wall>/`)

- Apps/Panorama/
  - Scenes/Panorama.unity  -- TileStoriesApp.prefab + the wall rig: what is placed on the wall (patches, act region quads, splines, Timeline bindings): define, assign, place
  - Content/  -- the documents, JSON, one per lowest owner (Addressables, label "documents")
    - wall.json, marker-config.json, time.json, geo.json, card-design.json, media.json, effects.json, guide.json, guidance.json, stories.json, moments.json, routes.json, games.json, questions.json, medals.json, words.json, feedback.json, shared-play.json
    - app/  -- profiles.json, theme.json, components.json, screens.json, sound.json, policy.json (the Lab's D.app; see D8)
    - places/<placeId>.json, cards/<placeId>.json, tours/<placeId>.json  -- the three per-place records, one file each
  - Media/  -- imported media by home (EDITOR_INDEX D20): _wall/, zones/<zone>/, pois/<poi>/, routes/<route>/, games/<game>/, guide/; Addressables groups by pack tier (essential / full)
  - Voice/<lang>/<set>/  -- the voice packs (Addressables, remote, after install: spike 3)
  - Timelines/  -- the acts and shows (TimelineAsset), referenced by WallSceneDefinition's address
  - Geo/  -- baked MapLayerAssets, static maps, the city mesh
  - Tracking/  -- the Immersal map .bytes (the file prefix is the map id), the floor plan
  - MarkerAssets/  -- the wall's icon libraries (Marker Config 2.4 Symbols: a look's home, not media)
  - MediaAssets/  -- the developer's raw source media, triaged into Media/
  - Scripts/  -- asmdef TileStories.Apps.Panorama: the wall's own block kinds, services, words, effect kinds, registered through the public registries (the LivingRoomBlocks pattern)
  - Tests/  -- EditMode/, PlayMode/ (its own assemblies; a PlayMode one adds its one-line SetUpFixture)

Rules:
- a wall never needs code for content;
- its code only adds kinds through Framework registries;
- Framework never names a wall (`AssemblyLevelTests` checks that no Framework asmdef references `TileStories.Apps.*`);
- a wall reaches another wall only through the app level (cross-wall routes, `[V]`), never by reference.

### 7.4 Proposed rule edits (`.clinerules`, to rewrite in place if approved)

- `10-structure.md`:
  - **§1.2:** "Each domain folder has `Runtime/`, `Editor/`, `Tests/`; asmdefs enforce that runtime never references Editor."
  - **§1.4:** add "a domain is one folder with its runtime, Editor rows and tests; inside it, one folder per feature; pure rules by
    suffix beside their feature."
  - **§1.5:** "The spatial rule is held per feature: `World/` = anchored to the wall (uGUI world-space canvas for text and markers;
    renderers, meshes, lines, shaders, Volumes for the rest); `Screen/` = UI Toolkit on the screen panel; any-panel UI Toolkit (blocks,
    components) never names its host. One guard scans every domain." This also leaves room for Unity 6's world-space UI Toolkit
    panels (blocks on the wall later) without a new rule (inferred: not needed for v1).
  - **§4 Standing facts:** the assembly levels table (§2.2) replaces the five-assembly line.
- `20-code-quality.md`: add "Visit state is an instance made by its domain's Host; only definitions and registries are static
  `Shared`"; "cross-domain: downward call, owner's typed event, registry owned low, Services port, in that order."
- `40-testing.md` §4.2: the BLOCK tier's PlayMode half becomes "the changed domain's PlayMode assembly + every domain above it that
  references the changed type"; `assembly_names` lists per domain.
- `00-process.md`: no change.

---

## 8 · Risks, then the decisions only the developer can take

### 8.1 Risks

1. **The POI Editor refactor (P0b) is the largest job.** Sixteen thousand lines of partial-class code share private state
   (`_config`, `_configHistory`, foldouts), and Editor tests drive it through `PoiEditorWindowHost`. *Mitigation:* convert section
   by section, behaviour-identical, with the existing Editor tests green after each section. Give each part an `EditorPartContext`
   (documents, the mutation scope, selection, the scope bar, the kit). Nothing new is added in P0b.
2. **Cycles surfacing during the split.** `WallSession` names the search index, card settings and three demo spawners;
   `CardServices.Shared` is a locator the app plugs into; card files reach `WallSession`. *Mitigation:* the split order of §5.2,
   the `IWallDevHook`, and a compile after each domain is carved.
3. **Hard-coded paths:** 165 strings in about 60 files. Source-scanning guards that read an old path find nothing and pass
   **vacuously**. *Mitigation:* `FrameworkPaths`, and every guard asserts it scanned more than zero files.
4. **Test infrastructure.**
   - One `[SetUpFixture]` per PlayMode assembly (the frame pin and `DeviceStateStore`).
   - `assembly_names` in `40-testing.md` and `_Test_Suite_2.md` must be rewritten.
   - CORE (category) is unaffected.
   - A move block must show the same test totals before and after (the stale-build trap of `00-process.md`).
5. **Data scale.** Today: two full-config `ToJson` per mutation scope per IMGUI event, a wall file in the megabytes at Panorama,
   and IMGUI lists of hundreds of places. *Mitigation:* per-document undo (D4), the outline (collapsed level-2 lines), and an
   EditMode measurement with 300 synthetic places before Panorama content is entered.
6. **`JsonUtility` limits** (no dictionaries, no polymorphism). Keep records flat, `Profiled<T>` for cells, and ids for references;
   decide early, in block 1, because every document depends on it.
7. **Addressables in tests.** Async loads in EditMode need `MemoryDocumentSource` / `WaitForCompletion`, so every domain's tests
   load documents through the port, never from disk.
8. **Name collisions.** `Time` (solved by `TimeAxes`) and `Editor` (already lived with); a `Map` namespace would read as the
   Immersal map, which is why `Geo`.
9. **Marker and world-object count on a 22 m wall** (uGUI canvases, Wall Life hosts, video). That is spike 2's job; the structure
   allows pooling per feature but does not solve it.
10. **Secrets.** The feedback form key and the model's keys must never sit in `Content/` documents or Addressables. Keep them in
    build-time settings outside `Assets/` (inferred: a git-ignored settings asset read by a build step).
11. **The guide map.** `10-structure.md` (182 KB) must be rewritten in place in the same block as the move, or every later block
    plans on a false map.

### 8.2 Decisions only the developer can take

**D1 · The folder layout.** This decides where a domain's code, Editor rows and tests live.
- (a) Domain first: `Framework/<Domain>/{Runtime,Editor,Tests}` (this report).
- (b) `_4.11` A: `Framework/Runtime/<Domain>` + `Framework/Editor/<Tab>` + `Framework/Tests`.

**Recommend (a).** One home per domain, the Unity package layout, and Stage 6 package extraction for free.

**D2 · Assemblies.** This decides whether the arrows of `_4.11` §1 are compile errors.
- (a) One per domain now (§2.2, about 55 asmdefs with tests).
- (b) One runtime assembly as today, "B later".
- (c) New domains as new assemblies on top of today's monolith, which is split later.

**Recommend (a).** It is cheapest in the restructure block, before any new domain code exists. (c) is the fallback if the
restructure must be skipped.

**D3 · When to restructure.** This decides whether one layout or two coexist.
- (a) One block before the feature blocks: P0a moves, assemblies, `WallSession` split, tests green; P0b POI Editor parts.
- (b) Move each piece when a block touches it (EDITOR_INDEX 5.8's guess).

**Recommend (a).** Under (b), two layouts, two rulebooks and a hybrid `10-structure.md` live for months.

**D4 · How the wall's data is stored.** This reverses or keeps E6 ("one `config.json` per wall").
- (a) Keep one `config.json`. This forces one shared data assembly under every domain.
- (b) One document per lowest owner (about 20 files).
- (c) (b) + one file per place for the place, its card and its tour.

**Recommend (c).** Undo, Save and live sync become per document, and git diffs per place. E6's worry ("splitting per POI harms
saving, Undo and loading") is answered by per-document history and compound steps. Confirm with the 300-place measurement first.

**D5 · The format of authored definitions.** This decides how data is held.
- (a) JSON records in documents, with Unity assets referenced by Addressables address through `MediaRecord`.
- (b) ScriptableObject assets per record: Unity-native Undo and GUID references; the live-sync dispatcher becomes unnecessary; but
  everything existing is JSON-based, and the Lab's D could no longer be imported as data.

**Recommend (a):** continuity, Lab import, diffable, AI-editable. Use (b) only for Editor-baked artefacts (`MapLayerAsset`, the
city mesh, `TimelineAsset`).

**D6 · How content reaches the phone.** This decides content delivery.
- (a) Addressables for documents, media and voice packs; Resources only for framework defaults; StreamingAssets retired.
- (b) Keep StreamingAssets + Resources, and use Addressables for voice only.

**Recommend (a).** `20-code-quality.md` names Addressables. Remote fixes need no app update, and spike 3 measures exactly this.

**D7 · The Localization package.** This decides how visitor words are stored.
- (a) Unity Localization for the "ui" word kind (the app's own words, Language only) and for the voice clips per locale. Content
  words (Language · Audience) stay `Profiled<T>` in the documents.
- (b) Keep `CardStrings` / `WordTable` for everything.

**Recommend (a).** The rulebook names the package, it gives translators CSV / XLIFF, and the split matches the Lab's own word
kinds (ui vs words).

**D8 · App and wall.** This decides whether one app can hold several walls.
- (a) One app = one `Apps/<Wall>` folder, with the app's settings in `Content/app/`.
- (b) `Apps/<App>/Walls/<Wall>/` now. EDITOR_INDEX 1.6 already plans cross-wall routes and app media.

**Recommend (a) now.** The museum app is one wall; because the app documents are separate files, (b) later is a folder move, not
a data reshape.

**D9 · Four names.** Folder and namespace names.
- `Geo` (not "Map": the Immersal map and the minimap make "Map" ambiguous).
- `Games` (not "Play": it clashes with Play Mode and `Tests/PlayMode`).
- `Routes` (not the empty `Circuits`).
- Namespace `TileStories.TimeAxes` for the Time folder (the `UnityEngine.Time` clash).

**Recommend all four**, plus the `CardStrings -> Words` family rename (§5.3).
