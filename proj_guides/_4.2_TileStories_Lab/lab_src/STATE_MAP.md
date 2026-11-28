# The State Map: where the Lab's state lives

This is the code of this prototype, not the Unity project. The Lab's state lives in four roots, made by `src/core/state.js`:

- **`D`: what the author sets.** The Editor writes it, and every Editor change is one step of Undo / Redo (`src/core/undo.js`).
  Each part names its home in Unity, so the Lab's data has the shape of Unity's data:
  `D.guide` and `D.agent` (a new guide-config asset; its voice `D.guide.voice`, `GuideConfig.voice`), `D.tour` (the tour per marker), `D.guidance` (the guidance catalogue),
  `D.card` and `D.blocks` (the wall's `config.json`, `card_settings`), `D.poi` (the open point's `POIData` / `POICardData`),
  `D.wall` (`WallConfigData`), `D.words` (`CardStrings.asset`), `D.app` (the wall's `config.json` app settings: the audiences, the
  times, the onboarding, `core/profile.js`; what the visitor may change, `D.app.settings`).
- **`P`: the visitor's profile and choices.** `P.profile` is the one profile model (`core/profile.js`: who is visiting, the visit length
  (`length`), the style (`style`), the mode, the text size, motion: call 33's names; the ONE profile: the Editor's scope bar shows it and
  a pick in the phone's Settings moves it, merge P3.5b2a; a new visitor's is `profileDefaults()`, the visitor's defaults, App › 1.1). The
  five dimensions are independent (call 36 c): each resolves from the visitor's pick, else its own visitor default; an audience never sets
  the style nor the visit length, and nothing is locked. The scope bar, Settings and Who's exploring write its same fields (`setProfile`, one
  field each), and Forget clears it. The Editor edits on any option (no view only, call 36 d): every edit lands in the cell of the scope
  bar's options. Settings, the onboarding and the tour's own buttons write the rest. It never writes `D`. Where the visitor's choice and the author's default name the same thing, the visitor's
  sits in `P` over the author's in `D`, and only where the App's Settings offer it (`D.app.settings.guide`): `P.guide` over `D.guide`,
  read through `guideSetting(k)`, the voice and its speed through the voice service (`services/voice.js`'s `guideVoiceFor`).
- **`ui`: what is happening now.** The phone's view and stop, the dock's height, the Editor's tab, selection and foldouts, timers.
- **`LAB`: the Lab's own tools,** never ported (`PROTOTYPE_STRUCTURE.md`, "Lab-only"): Preview & Test, the preview bar, the
  self-test, the probe (`#probe`: `window.LAB` and its `run`), the voice test.

**Rules**
- New state goes in the root of its kind; a `D` part is the Unity asset or class that will hold it.
- A key that mixes kinds is split by field (the rows below with a field: `camCfg.wall`, `m.solemn`, the old `ui`'s fields, the
  guide's voice, speed and captions).
- Names follow Unity where `.clinerules/10-structure.md` names the field; otherwise the old names are kept.
- An Editor path names its root: `"@D.guide.voice"`, `rowDemos({"D.guide.voice": ...})`; `setPath` and `getPath` start at the
  root the path names.
- "(guess)" marks a home or a root that is a judgement; the open ones are listed at the end.
- `check_structure.js` counts the references to the old root (`S.`): 0 allowed. The visitor's language is `P.profile.lang`, read only
  through the language service (`langNow()`); the check counts `P.lang`: 0.
- **The router's state** (`ui.view`, `ui.stop`, `ui.history`, `ui.overlays`, `ui.device`) is written only in `src/screen/`: every
  change of what the phone shows goes through `screen/router.js` (`goScreen`, `sheetTo`, `setOverlay`, `back`) and emits `screenChanged`;
  `check_structure.js` counts a write anywhere else (0 allowed).

## The map

One row per key of the old root `S`, and a row for each field split off. Writers: the modules that set the key or a field of it.

| Old key | What it holds | New path | Unity home | Writers |
|---|---|---|---|---|
| `guideCfg` | the guide's settings: the mascot, its look and voice set, the tour's panel, words, music, games, the end, the saved place | `D.guide` | new: guide-config asset (GuideConfig) | agent/live-voice, audiences/audiences, guidance/scenes, guidance/service, guide/autotour, guide/controls, guide/demo-hand, guide/dock, guide/focus, guide/game-ask, guide/guide-scenes, guide/hero-start, guide/highlight, guide/mascot-profile, guide/panel-look, guide/person, guide/saved-place, guide/teleprompter, guide/tell-more, guide/tour, guide/tour-end, guide/tour-scroll, guide/voice, mascot/face, mascot/peek, mascot/play, mascot/walk, mascot/models, mascot/size, world/guide-button |
| `guideLadder` | the insistence ladder, one record per audience: `remind_s`, `closer_s`, `knock_s`, `show_s` (seconds with no touch) and `stop` (the last rung before I'll show you), each declared by Audience (Fun 8 / 15 / 25 / 35, knock; Expert 8 / 15 / 25 / 20, remind); the idle variety's switch `D.guide.idleOn` by Audience (Fun On) (P8.3) | `D.guide.ladder`, `D.guide.idleOn` | new: AzuLadder ScriptableObjects (one per audience), GuideConfig.idleVariety | mascot/attention, mascot/idle, editor/guide-ladder |
| `attentionRun` | a Request playing now (its step, the clock, the rungs played, the last touch, done by visitor / hand), the knock's ripples, the idle's clock (P8.3) | `G.req`, `G.knocks`, `IDLE` | runtime: RequestRunner, AzuIdle | mascot/attention, mascot/idle |
| `guideCfg.azuWait` (merge P3.4a2, call 27; the finish: B stands behind the ✦, its column over the ✦'s) | where the mascot waits while the words scroll: `"beside"` (A, the default: it holds while the tour scrolls, then stands level with the told line, beside it) or `"star"` (B: with no free room beside the told words, it parks by the ✦ in the foot band) | `D.guide.azuWait` | GuideConfig (`MascotService.PlaceBesideTold` on the scroll's end) | guide/dock.js, guide/tour.js |
| `guideCfg.voice`, `voiceSet`, `speed`, `noRec`, `voice_en` / `voice_pt`, `agentCfg.liveVoice`, `elevenModel`, `voiceOut` | the voice: the set (a VoiceSet id, or `"device"`: the phone's voice for every line and answer), the live voice (provider `set` / azure / eleven / device, its ids, the ElevenLabs model), the device voice per language, a line with no recording (`voice` / `silent`), the speed and its AudioSpeedRule preset (`speeds`: narration / wide / off), the answers spoken | `D.guide.voice` (`{set, live:{provider, ids, model}, device:{en, pt}, noRec, speed, speeds, answers:{spoken}}`) | guide-config asset: `GuideConfig.voice`, a `GuideVoiceSettings` (VOICE_MAP.md §2) | core/state (defaults), guide/voice-test (The voice), guide/tour (Speeds, Speed), guide/mascot-profile (A line with no recording), editor/guide-voice (Voice in this browser, Voice of the answers, its model), agent/agent (Spoken answer) |
| `guideCfg.musicVis` and (new) | what the visitor may change in Settings: the language, and the guide's voice, speed, captions, music, the mascot (each On / Off) | `D.app.settings` (`{guide:{voice, speed, captions, music, mascot}, language}`) | config.json app settings (W's `D.app.settings`; guess) | core/state (defaults), editor/app-tab (App › Settings) |
| `guideCfg.voice`, `speed`, `captions` (the visitor's), `vis.speed`, `vis.music`, `vis.musicVol`, `guideMute` | the visitor's guide: the voice (an offered set's id or `"device"`), the speed, the captions, the music (a track or off) and its volume, mute | `P.guide.{voice, speed, captions, music, musicVol, mute}` | -- (the visitor's profile on the phone: PlayerPrefs; guess) | world/guide-button (Settings › The guide), guide/controls (the speed chip), guide/tour (CC / Aa, mute), phone/settings (Forget clears them all) |
| `agentCfg` | Ask the mascot: the model, its limits, the tools (its voice is `D.guide.voice`) | `D.agent` | new: guide-config asset, its Ask part (guess) | agent/agent, agent/scenes |
| `guideSteps` | the open point's tour script (the Guide script edits it; a playing tour swaps in a filtered copy); each step's Gesture row `gesture` (a gesture's id, "" none) and `gestureAt` ("start" / "end" / "word") with `gestureWord`, its word per version of the line ({"en|expert": N}, call 113 b) and its line's kind `line` ("" / "secret", one a place) (P8.2); its Kind `kind` ("" Normal / "request" / "quiz": the one way a step asks the visitor, call 100 d), a Request's `request` {act: tap / drag / turn / swipe, on: block / flip / compare / model / pano / strip} and its rung lines `asks` {remind, closer, knock, show} (words: Language · Audience) (P8.3), a Request's or a Quiz's `after` (words); no `act` "try" and no `wait` | `D.tour.guideSteps` | new: the tour asset per marker (GuideTour: GuideStep.gesture as StepGesture {gestureId, at, wordIndex}, GuideStep.lineKind, GuideStep.kind (Normal / Request / Quiz) with a RequestAction and its rung lines; guess) | audiences/audiences, guidance/present, guide/autotour, guide/tour, mascot/expression |
| `tours` | each point's tour: written or from the card, the written one, made / dismissed | `D.tour.tours` | new: the tour asset per marker (GuideTour; guess) | guide/autotour |
| `tourQ` | the tour's quiz questions per step (words EN / PT, hints, reviewed) | `D.tour.tourQ` | new: the tour asset per marker (GuideTour; guess) | guidance/catalog, guidance/editor, guidance/scenes |
| `tourGuess` | Guess the year per step | `D.tour.tourGuess` | new: the tour asset per marker (GuideTour; guess) | guidance/catalog, guidance/editor, guidance/scenes |
| `tourWord` | Don't say it!: the word and its span per language | `D.tour.tourWord` | new: the tour asset per marker (GuideTour; guess) | guidance/catalog, guidance/editor, guidance/scenes |
| `tourFind` | Find it on the wall: the point, after which step, its name | `D.tour.tourFind` | new: the tour asset per marker (GuideTour; guess) | guidance/catalog, guidance/scenes |
| `ptJokes` | each point's jokes (string keys) | `D.tour.ptJokes` | new: the tour asset per marker (GuideTour; guess) | guidance/catalog, guidance/editor, guidance/scenes |
| `guideAsks` | Ask's suggested questions (the dock's chips) | `D.tour.guideAsks` | new: the tour asset per marker (GuideTour; guess) | guide/dock |
| `guidance` | the guidance catalogue: every tip, remark, walkthrough and page, its group, gaps and presets; a tip's gesture `items.<id>.azGesture` (P8.2) | `D.guidance` | new: GuidanceCatalog asset (guess) | guidance/catalog, guidance/editor, guidance/scenes, guidance/service |
| `cardCfg` | the card's container: on, the opening stop, heights, layout, the top band, audio rules | `D.card.cardCfg` | config.json card_settings (CardConfigData.CardSettings) | card/controls, card/sections |
| `secCfg` | the sections' look: open or cards, the start, dividers, colour, glass and rim | `D.card.secCfg` | config.json card_settings.sections (CardSectionSettings) | card/block-looks, card/blocks, card/sections |
| `sections` | the sections: name, icon, colour, its tags (who sees it), on the bar (`onBar`), start, their block kinds | `D.card.sections` | config.json card_settings.sections (CardSectionSettings) | card/sections, phone/settings |
| `ctl` | the card controls: the Navigation Bar, jump, Open Row, breadcrumb, Previous / Next, Locate, sticky action, contents, terms, viewer, player | `D.card.ctl` | config.json card_settings.components (CardComponentSettings) and .locate (CardLocateSettings) | card/controls, card/sections |
| `blockDefs` | each block kind's defaults (entrance, tap, open row, page, chrome, options) | `D.card.blockDefs` | config.json card_settings: the Block Library (guess) | card/blocks |
| (new, merge P3.2) | the UI components' options the author picks once for the app (a button's shape, the selected chip's style, the toasts' place...), each set by `componentDef` from its option's default | `D.app.components.<id>.<key>` | each component's options in Unity (`Runtime/UI/Components/<Name>View`; guess: one options asset, `config.json` app settings) | components/registry (the defaults), editor/app-tab (the rows) |
| (new, merge P3.3b1) | the Media frame's options (`D.app.components.media`: dim off / standard, shape rounded / arch, bleed off / on) and the Panel's Inside a card (`D.app.components.panel.inCard`: flat / raised), call 24 G1 and G10 | `D.app.components.media.*`, `D.app.components.panel.inCard` | the app's config (guess); `MediaFrame`, `PanelView` | components/media, components/surfaces (the defaults) |
| (new, merge P3.4a) | the page chips' Section dot (`D.card.ctl.pageChipDot`: hide / show, default hide, call 25 G13); the message's Cue surface (`D.app.components.message.cue`: ink / glass, G18) and the loader's Tiles (`D.app.components.states.tiles`: azulejo / plain, G20) | `D.card.ctl.pageChipDot`, `D.app.components.message.cue`, `D.app.components.states.tiles` | CardComponentSettings (the page chips' dot); each component's option in the app's config (guess) |
| (new, merge P3.2) | the kit page's runtime: a chip toggled, the speed chip's value, the segmented's pick, the switches, the slider, the sheet's stop, the dialog and the toast open, the quiz's pick and result, the countdown | `ui.kit` | LAB (the kit page is the Lab's design-system view) | components/* |
| `states` | Loading & states: the look of each state, the loader delay | `D.card.states` | config.json card_settings (CardConfigData.CardSettings) (guess) | card/states |
| `motionLevel` | the wall's motion level (follow / calm / reduced; Calm: no loop the visitor did not start, the transitions stay): the theme's motion knob (App › 1.2 › Depth and motion; a wall may override it, Places › 3.1 › Theme), resolved with the visitor's pick by the motion service | `D.app.theme.motion`, the wall's `D.wall.theme.motion` over it (`wallTheme()`) | ThemeAsset knob `motion` (proposed; Calm = `CardContainerSettings.reduce_motion` today) picked in the wall's config.json (guess) | editor/app-tab |
| (new) | what Reduce Motion does to a transition: `reduced` "fade" (a 0.2 s dissolve, the default) / "cut" (instant); the theme's duration tokens follow it | `D.app.motion` (`{reduced}`) | a field of the motion knob's option, or the ThemeAsset's (guess) | services/motion (defaults), editor/app-tab (App › Depth and motion › Under Reduce Motion) |
| `hints` | the card's cues group On (The card (cues)) | `D.card.hints` | config.json card_settings (CardConfigData.CardSettings) (guess) | card/hints |
| `fb` | haptics and sounds: on, strength, volume, per event | `D.card.fb` | config.json card_settings (CardConfigData.CardSettings) (guess) | phone/feedback (Settings' Feedback writes P.vis.feedback only) |
| `lensCfg` | the See it as chips: on, on the story page, shown from | `D.card.lensCfg` | config.json card_settings (CardConfigData.CardSettings) (guess) | audiences/lenses |
| `motions` | the motions: entrances, transitions, scroll, emphasis, imported | `D.blocks.motions` | config.json card_settings: the Block Library (guess) | core/state, editor/shell |
| `inter` | the interactions and their options | `D.blocks.inter` | config.json card_settings: the Block Library (guess) | core/state |
| `effects` | the effects: edges, lines, light, moving | `D.blocks.effects` | config.json card_settings: the Block Library (guess) | core/state |
| `styles` | the element styles per kind (the default starred) | `D.blocks.styles` | config.json card_settings: the Block Library (guess) | card/elements, core/state, editor/shell |
| `patterns` | the patterns (rows of element + style) | `D.blocks.patterns` | config.json card_settings: the Block Library (guess) | core/state, editor/shell |
| `family` | the motion family (the default entrance) | `D.blocks.family` | config.json card_settings: the Block Library (guess) | core/state, editor/shell |
| `replay` | entrances replay every pass or once | `D.blocks.replay` | config.json card_settings: the Block Library (guess) | core/state, editor/shell |
| `card` | the open point's card: its blocks in order with their preview settings | `D.poi.card` | config.json POIData / POICardData: the open point's | card/demo-card, core/content, editor/marker-tab |
| `hero` | the open point's hero: title, eyebrow, line, focus, pictures, crop | `D.poi.hero` | config.json POIData / POICardData: the open point's | card/hero, core/content |
| `story` | the open point's story page: rows, patterns, content | `D.poi.story` | config.json POIData / POICardData: the open point's | core/content |
| `poiSec` | sections hidden on this point | `D.poi.poiSec` | config.json POIData / POICardData: the open point's (guess) | card/sections |
| `previewRows` | the Specific Marker's preview rows (what the card shows) | `D.poi.previewRows` | config.json POIData / POICardData: the open point's (guess) | editor/marker-tab |
| `galleryImgs` | the gallery page's pictures | `D.poi.galleryImgs` | config.json POIData / POICardData: the open point's (guess) | card/gallery |
| `wallPois` | the wall's points: name, place on the wall, year, card, category; **their order is the POIs' order** (Places › POIs' Move earlier / Move later write it, `editor/marker-tab.js`'s `poiMove`, one Undo step; `core/content.js`'s `poiList()` reads it for Places' list and Explore's "N." numbering) | `D.wall.wallPois` | config.json WallConfigData (`pois[]`'s order; Unity's Specific Marker list ↑ ↓) | world/camera-ask, world/wall, core/content, editor/marker-tab, screen/explore |
| `camCfg` | Ask about the view: on, names on the points, suggestions, the button (its field wall is LAB.wall) | `D.wall.camCfg` | config.json WallConfigData (guess) | agent/scenes, guide/tour-end, world/camera-ask, world/markers, world/wall |
| `camCfg.wall` | the Lab's test wall standing in for the camera (Preview & Test) | `LAB.wall` | Lab-only | agent/scenes, guide/tour-end, world/markers, world/wall |
| `wall.pois` (merge P4.1) | the wall's places on its picture (W's panorama): position, category, its Also (`also`: up to two more category keys, round P10.7c, call 147 Q1: Places › 3.3.1), level, condition, keywords (`keywords`, EN / PT, round P10.7b: Places › 3.3.1), shapes, their look picks, their Media here on the wall (`world.onWall`), the card a Story opens | `D.wall.pois` | config.json WallConfigData.pois | world/places, world/world, world/wall-life, world/on-tap, editor/world-rows |
| `wall.levels`, `wall.cats`, `wall.outlineLevels`, `wall.plane` (merge P4.1) | the hierarchy levels (layers, look picks, reveal delay), the category table, the marker outline levels (drawn from the condition scale `CONDITION`, core/catalogues.js), the wall's units | `D.wall.*` | config.json hierarchy_levels, category_styles, outline_levels | world/places, world/world, editor/world-rows |
| `tap` (merge P4.1) | the place whose On tap is open | `ui.tap` | OnTapView's state (runtime) | world/on-tap, world/world |
| `model` (merge P5.1) | the 3D open full screen: its point, block key, where from, the place | `ui.model` | ModelTurntableBlockView's takeover (runtime) | media/model |
| `pano` (merge P5.1) | the 360 open full screen: its point, block key, where from, the place | `ui.pano` | PanoramaBlockView's takeover (runtime) | media/panorama |
| `WORLD` (merge P4.1) | the world layer's clock, focus and frame | `WORLD` (ui, runtime) | the wall's world-space root (runtime) | world/world, world/wall-life, world/on-tap |
| `langs` | the wall's languages (each with its locale), the fallback, the opening language (Opens in: the phone's or the fallback) and a phone in the same language but another region (Use it / The fallback) | `D.wall.langs` (`{list:[{code, name, locale}], fallback, opensIn, near}`) | config.json WallConfigData: `CardSettings.languages` + proposed `language_locales`, `opens_in`, `near_region` (guess) | services/language (defaults), editor/words-tab, editor/texts (+ Add, delete) |
| `terms` | the terms: glossary words and synonym groups (WallConfigData.synonym_groups) | `D.wall.terms` | config.json WallConfigData (guess) | card/terms, editor/texts, world/find (the search reads every row as a synonym group, round P10.7b) |
| `lenses` | the point's topics (lenses) | `D.wall.lenses` | config.json WallConfigData (guess) | audiences/lenses |
| `tags` | each block's, row's and step's topics | `D.wall.tags` | config.json WallConfigData (guess) | audiences/lenses |
| `aud` | the audiences: gone, split by kind (below) | -- | -- | -- |
| `aud.looks`, `aud.hide` | each audience's definition, content only (never a style nor a visit length, call 36 c; never a design value, call 37 a): the mascot's liveliness, its Guidance preset (what each audience is shown is the content's own tags, below); two audiences (call 38): Expert (the default: Explorer's values, the guide's liveliness, First visit) and Fun (Family's: Lively, the Family preset) | `D.app.audiences.<expert\|fun>` | config.json app settings: AudienceSettings (guess) | core/profile (defaults), editor/app-tab (App › Profiles › Audience), mascot/size (Character) |
| `aud.where` | where Who's exploring is asked: at the app's start, on the first card, never | `D.app.onboarding.askAudience` | `AudienceSettings.whereToAsk` (guess) | core/profile, audiences/audiences (App › Profiles › Who's exploring) |
| (new, P3.5b2a) | the visitor's defaults with no other home: the audience and the visit length a new visitor starts on (App › 1.1 › The visitor's defaults; the style and the mode are `D.app.theme.style` / `.mode`, the language `D.wall.langs.opensIn`; `profileDefaults()` reads all five) | `D.app.defaultAudience`, `D.app.defaultLength` | `AudienceSettings` / `TimeSettings` default (guess) | core/profile, editor/app-tab |
| `aud.seen` | the visitor answered Who's exploring (or skipped it) | `P.profile.asked` | -- (the visitor's profile on the phone: PlayerPrefs; guess) | audiences/audiences, guidance/service |
| (new) times | each visit length's definition, in order (the shortest first): about how long; what each shows is the content's tags (below), never a flag here | `D.app.times.<quick\|classic\|deep>` | config.json app settings: TimeSettings (guess) | core/profile (defaults), editor/app-tab (App › Profiles › Time) |
| `tx` | the texts: every interface word, its language cells (`{en, pt}`, the kind `ui`; the mascot's introduction and every word a guidance item owns content words: their four cells) | `D.words.tx` | CardStrings.asset (CardStringTable; and the app's and the wall's tables) | card/languages, core/words, guidance/editor, guide/autotour, guide/mascot-profile |
| `texts` | the Card Texts table (Shared Content) | `D.words.texts` | CardStrings.asset (CardStringTable; and the app's and the wall's tables) (guess) | card/sections |
| `glossary` | the Glossary table (Shared Content) | `D.words.glossary` | CardStrings.asset (CardStringTable; and the app's and the wall's tables) (guess) | card/sections |
| `vis` | the visitor's Settings: split. The profile's part is `P.profile` (below), the guide's `P.guide` (above); left: haptics and sounds (`feedback`) | `P.vis` | -- (the visitor's profile on the phone: PlayerPrefs; guess) | card/controls, phone/feedback, phone/settings |
| `storyRead` | how far the visitor read each point's story (0-1, by point): the story page's scroll as it is left; a story left half read shows Continue reading (merge P6.5) | `P.storyRead` | -- (the visitor's device state: DeviceStateStore; guess) | card/blocks |
| `vis.aud`, `vis.len`, `vis.mode`, `vis.text`, `vis.motion` | the visitor's profile: the audience, the visit length (`length`), the style (`style`), each on its own (call 36 c), the mode (phone: the phone's own), the text size (phone / S / M / L / XL), Reduce Motion (phone / reduced: the motion service resolves it with the wall's level); `asked` (Who's exploring answered) | `P.profile.{audience, length, style, mode, text, motion, asked}` | -- (the visitor's profile on the phone: PlayerPrefs; guess) | core/profile (setProfile, profileForget), editor/kit (the scope bar), phone/settings, audiences/audiences (Who's exploring), guidance/scenes (the scenes' own visitors) |
| `gdVisitor` | the guidance's memory of the visitor: this visit, every visit, what was used and seen, the prefs | `P.gdVisitor` | -- (the visitor's profile on the phone: PlayerPrefs; guess) | guidance/editor, guidance/scenes, guidance/service |
| `lang` | the visitor's language pick ("phone" = the phone's own, the default when Opens in is the phone's; "" = none: the wall's Opens in decides; services/language.js's `langNow()` resolves it, never stored) | `P.profile.lang` | -- (the visitor's profile on the phone, the app's, not per wall: PlayerPrefs through `DeviceStateStore.App`, a proposed change; guess) | core/profile (setProfile, profileForget), phone/settings (Settings › Language), editor/kit (the scope bar), guidance/present (Hello's chip), guidance/scenes, card/demo-card, editor/texts (a deleted language) |
| `reduce` | Reduce Motion, as resolved: gone, computed by the motion service (`services/motion.js`: `reduceMotionFor` in `profileResolve`, read by `motionNow()` / `motionOf(kind)`: the visitor's Reduced, the phone's setting, or the wall's motion level Reduced for everyone), never stored; the app roots carry `ts-motion-<follow\|calm\|reduced>` | -- | the visitor's profile + the OS setting (guess); `ReduceMotionRule`, `MotionService` | -- |
| `dark` | dark mode, as resolved: gone, computed by `themeMode()` (`profileResolve`: the visitor's `P.profile.mode` › the wall's Default Mode, `wallTheme().mode` › `D.theme.defaultMode`), never stored | -- | `ThemeModeRule.Shown` | -- |
| (new) `theme` | the theme: Unity's ThemeAsset as data (`key`, `defaultMode`, `shared`, `modes`, `knobs`, `type`; proposed tokens and options flagged `proposed: true`, `awaiting: true` until the developer approves; `card`: CardTokens.uss's card-level metrics the Lab reads) | `D.theme` | `Theme.default.asset` (`ThemeAsset`; the additions for the ThemeAsset: THEME_MAP.md §1.2, App › Design system) and `CardTokens.uss` (`card`) | core/theme (the Editor's free colours: editor/app-tab, developer-only) |
| (new, merge P3.5a) the app's theme picks | the app's default (EDITOR_INDEX D23, App › 1.2 Design system › Theme and mode, Depth and motion): its Default Mode (light / follow / dark) and its option of each knob (look, accent, roundness, density, glass, motion, and the Global Styles' three, merge P3.3b1 call 24: edges = Control edges, cards = Block cards, shadows = Shadows; P3.4b2: focus = Focus ring, accent / halo, the phone's keyboard and switch control ring), what every wall shows and a new wall starts with | `D.app.theme` | the app's config (guess) | core/theme (default), editor/app-tab |
| (new) the wall's theme picks | the wall's declared override of the app's picks (Places › 3.1 The wall › Theme), one slot at a time, `{}` until the wall sets one; every reader asks `wallTheme()` (`core/theme.js`: the app's default with the wall's over it) | `D.wall.theme` | config.json, the wall's theme picks (WallConfigData; guess) | core/theme (empty), editor/app-tab (`wallThemeRows`) |
| `guideCfg.pSkin` | the panels' look (Follows the theme / Light / Aurora / Dark): its light / dark choice gone, the mode decides | the panel component's `D.app.components.panel.light` (none / aurora, default aurora; call 28 G36: the guide's panels take it, every other panel None) | the app's config (the Panel's option) | components/surfaces, guide/panel-look |
| `introSeen` | the mascot's introduction was heard | `P.introSeen` | -- (the visitor's profile on the phone: PlayerPrefs; guess) | editor/demo, guidance/editor, guidance/present, guidance/scenes, guide/autotour, guide/guide-scenes, guide/person, guide/tell-more, guide/tour-end |
| `kqDone` | the knowledge checks answered (cleared by Forget) | `P.kqDone` | -- (the visitor's profile on the phone: PlayerPrefs; guess) | phone/settings |
| `lens` | the See it as chip chosen | `P.lens` | -- (the visitor's profile on the phone: PlayerPrefs; guess) | audiences/lenses |
| -- | My list (round P10.7b, call 141 a: today's Saved renamed, the key kept): the places the visitor keeps, in the order added (round P10.7d: shown in the route's order, `P.myRoute`); one writer, `favToggle` (every ♥: favHeart, On tap's Save); Forget clears it | `P.favourites` | VisitorList in the visitor's profile (PlayerPrefs; PROPOSED) | screen/you, world/find, world/on-tap, phone/settings |
| -- | Your own route (round P10.7d, call 141 a): the order of My list (`plan`: the planner's from where the visitor stands; `mine`: the visitor's, kept once they move a place), the visitor's order (`ids`), the roles Make it mine brought (`roles`, until a move) | `P.myRoute` | VisitorRoute in the visitor's profile (PlayerPrefs; PROPOSED) | world/route-mine, world/time-panel |
| -- | The visitor's time per route before a tour (round P10.7d, call 143 a, f, h): the time picked (`target`, s; none: the Depth level) and the places taken out with the place bar (`out`); read by the runner through `route.want` | `P.routeTime[id]` | RouteState's target and Out (PROPOSED) | world/time-panel, world/wall-route |
| -- | Recent searches (round P10.7b, S10): the last places picked (`{id}`) and questions asked (`{q}`), newest first, at most 6 kept, 3 shown; never for Fun; Forget clears it | `P.findRecent` | RecentSearches in the visitor's profile (PlayerPrefs; PROPOSED) | world/find, phone/settings |
| -- | The visit's memory (round P10.7g, `_4.7` §6.2): the visit's signals as weighted events (halved every 10 min), the places heard, dismissed (Not interested, Not this kind), Not now, offered, the pace's state, this visit's asks and the due ones, the photo's one offer (`capOffered`, round P10.10), the show's way to watch (`showWay`, round P10.9); **memory only** (never saved), a new one each visit (`G.svVisit`), Forget clears it; one writer, `world/suggest-moments.js` | `P.suggest` | SessionTasteProfile, in memory, owned by the visit's session (PROPOSED) |
| -- | The in-tour asks answered (round P10.7g, `_4.7` §6.7): never asked again; Settings › The guide's Show me tips and questions again and Forget clear it | `P.asksDone` | the visitor's profile (PlayerPrefs; PROPOSED) |
| -- | The visitor's Suggestions (From this visit · What I look at · Off) and Quiz along the tour ("" not chosen: Off; At stops; Off), round P10.7g | `P.prefs.suggest`, `P.prefs.rallyAlong` | VisitorProfile's preferences (PROPOSED) |
| -- | The author's Suggestions (On, Learn from this visit) and Azu's offers' How often (Experiences › 6.0), round P10.7g | `D.wall.suggest`, `D.wall.offers` | SuggestRules, OfferPace's settings in the wall's config (PROPOSED) |
| -- | The in-tour asks' author switches (round P10.7g): the rally's Ask in the tour, captions' Ask when the sound is off; Onboarding's Where to ask for How long, Interests, Exploring together (start · tour · never) | `D.wall.games[rally].askTour`, `D.guide.askCaptions`, `D.app.onboarding.askLength`, `.askInterests`, `.askTogether` | AskRule entries beside their settings (PROPOSED) |
| -- | Lab only: the phone's sound at 0 (the preview bar's Sound off: the captions ask's stand-in) | `LAB.soundOff` | -- (Unity reads the output volume) |
| `view` | the screen now (card: the wall with the card sheet over it, story, gallery, kpage, viewer, term, explore, demo, democard) | `ui.view` | -- (runtime: the UI Toolkit screen stack's top) | screen/router (go, back; every module asks it) |
| `stop` | the card sheet's stop now (closed, peek, half, full): the wall screen's base overlay | `ui.stop` | -- (runtime) | screen/router (go, sheetTo; every module asks it) |
| `dockH` | the Guide Dock's height now | `ui.dockH` | -- (runtime) | agent/scenes, editor/demo, guidance/present, guidance/scenes, guide/autotour, guide/controls, guide/dock, guide/game-ask, guide/guide-scenes, guide/teleprompter, guide/tell-more, guide/tour-end, world/guide-button |
| `tab` | the Editor's open tab: one of `ED_TABS`' ids (`editor/tree.js`): `app`, `global`, `places` (was `marker`), `card`, `library`, `exp`, `guide`, `words` | `ui.tab` | -- (runtime) | core/boot, core/state, editor/demo, editor/guide-tab, editor/selftest, editor/selftest-texts, editor/shell, editor/texts, editor/words-tab, guidance/editor |
| `step` | the page's flow step (1-5) | `ui.step` | -- (runtime) | core/state, editor/shell |
| `sel` | the Editor's selection (layer, kind, style, block, row, step, term...) | `ui.sel` | -- (runtime) | audiences/audiences, card/blocks, card/gallery, card/sections, card/terms, core/boot, core/content, core/state, editor/card-tab, editor/marker-tab, editor/selftest, editor/shell, editor/texts, editor/words-tab, guidance/editor, guide/autotour, guide/tour |
| `op` | the Editor's foldouts the developer opened or closed, by foldout id (so each tab keeps its own: the outline, `EDITOR_INDEX.md` §0.1, is what a tab shows where nothing is set); Collapse all and Open to level forget only the drawn tab's; never saved with the wall | `ui.op` | -- (runtime; Unity: a Foldout's value per id) | card/sections, core/boot, core/state, editor/accordion, editor/card-tab, editor/demo, editor/guide-tab, editor/marker-tab, editor/plan, editor/selftest, editor/selftest-texts, editor/shell, editor/texts, editor/words-tab, guidance/editor |
| `scopeSettings`, `scopeFill`, `wordOther`, `scopeHold`, `scopeEmptyOpen` | the scope bar's Editor preferences (0 › Editor tools: "A pick in the phone's Settings" Moves the bar / Only previews, "Filling an empty field" For everyone / Only this option, "The other language under a word" Shown / Hidden), the options it holds while the phone previews a Settings pick, its list of empty cells open | `ui.scopeSettings`, `ui.scopeFill`, `ui.wordOther`, `ui.scopeHold`, `ui.scopeEmptyOpen` | the POI Editor's EditorPrefs (the preferences); -- (the rest) | editor/kit (the bar), core/scope (scopeSet reads `scopeFill`) |
| `settingsOpen` | gone: the Settings panel is the overlay "settings" | `ui.overlays` | -- (runtime) | screen/router (setOverlay) |
| `contentsOpen` | gone: the Contents sheet is the overlay "contents" | `ui.overlays` | -- (runtime) | screen/router (setOverlay) |
| `activeSec` | the section in view | `ui.activeSec` | -- (runtime) | card/contents, card/controls, card/sections, phone/sheet |
| `openSecs` | the accordion sections open | `ui.openSecs` | -- (runtime) | card/contents, card/controls, card/sections, phone/sheet |
| `pageKind` | the kind of the page open | `ui.pageKind` | -- (runtime) | card/blocks, card/pages |
| `viewerAt` | the picture viewer's picture | `ui.viewerAt` | -- (runtime) | card/pages |
| `_pk` | the page kind the chrome draws for | `ui._pk` | -- (runtime) | card/chrome, card/pages |
| `heroH` | the hero's height, measured | `ui.heroH` | -- (runtime) | card/hero, phone/redraw |
| `lastStop` | the stop at the last draw | `ui.lastStop` | -- (runtime) | phone/redraw |
| `lastView` | the view at the last draw | `ui.lastView` | -- (runtime) | phone/redraw |
| `stopMoved` | the last draw moved the stop | `ui.stopMoved` | -- (runtime) | phone/redraw |
| `justOpened` | the last draw opened the card | `ui.justOpened` | -- (runtime) | phone/redraw |
| `movedAt` | when the stop last moved | `ui.movedAt` | -- (runtime) | guide/hero-start, phone/redraw |
| `locShown` | the Locate label's showings | `ui.locShown` | -- (runtime) | card/hints, card/locate |
| `locFolded` | the Locate label is folded | `ui.locFolded` | -- (runtime) | card/hints, card/locate |
| `fitT` | the Locate label's fit timer | `ui.fitT` | -- (runtime) | card/locate |
| `_gseen` | the terms underlined in this draw | `ui._gseen` | -- (runtime) | card/blocks, card/controls |
| `_lastY` | the sticky action's last scroll | `ui._lastY` | -- (runtime) | card/controls |
| `stSlow` | the loader's slow timer | `ui.stSlow` | -- (runtime) | card/states |
| `stTimer` | a state's timer | `ui.stTimer` | -- (runtime) | card/states |
| `_cb` | the block being drawn | `ui._cb` | -- (runtime) | card/block-looks |
| `beforeDemo` | the view before the demo card | `ui.beforeDemo` | -- (runtime) | phone/redraw |
| `termOpen` | the term whose page is open | `ui.termOpen` | -- (runtime) | card/terms, core/boot, editor/texts |
| `guideMuteOnce` | the voice muted for one retry | `ui.guideMuteOnce` | -- (runtime) | services/voice |
| `audGd` | the audience last announced (audience.set; the guidance logs it, its Talkativeness cells read with pv) | `ui.audGd` | -- (runtime) | audiences/audiences |
| `audCharApplied` | the audience's character last applied | `ui.audCharApplied` | -- (runtime) | mascot/size |
| `ovT` | the per-audience text redraw timer | `ui.ovT` | -- (runtime) | audiences/audiences |
| `lensT` | the lens name redraw timer | `ui.lensT` | -- (runtime) | audiences/lenses |
| `howSaved` | How does this work: the tour kept while its walk plays | `ui.howSaved` | -- (runtime) | guidance/present |
| `fullSteps` | the whole tour while a filtered one plays | `ui.fullSteps` | -- (runtime) | audiences/audiences |
| `camX` | the camera's pan now | `ui.camX` | -- (runtime) | agent/agent, agent/scenes, guidance/scenes, guide/tour-end, world/camera-ask, world/markers, world/wall |
| `camY` | the camera's tilt now | `ui.camY` | -- (runtime) | agent/agent, agent/scenes, guidance/scenes, guide/tour-end, world/markers, world/wall |
| `camZoom` | the camera's zoom now | `ui.camZoom` | -- (runtime) | agent/scenes, guidance/editor, guidance/scenes, guide/tour-end, world/markers, world/wall |
| -- | the camera's pose over the pan and zoom: yaw, pitch, roll in degrees (merge P4.2) | `ui.camYaw`, `ui.camPitch`, `ui.camRoll` | -- (runtime: the AR camera's pose) | world/camera, screen/main, world/pointing |
| -- | the search's filter (round P10.7c, study `_4.6` S4; Main AR and Explore; round P10.7e, `_4.7` §6.6: Explore's filter sheet): the chosen categories (a place's main one or an Also), interests, 1755 fates (any value within a facet, every facet chosen: `facetFilter`) and the chosen section; it lasts after the search closes (the pill) | `ui.findFilter` (`cats`, `ints`, `fates`, `sec`) | -- (runtime: FacetFilterRule's state) | world/find, world/world, world/pointing, world/wall-strip, world/wall-loupe |
| -- | the card's More about this place (call 153 d): per card, for this visit, the importance the card shows up to (each tap opens the next) | `ui.cardMore` ({poi: importance}) | -- (runtime: CardDepthState) | world/visit-time, audiences/audiences |
| -- | the Editor's open importance table (round P10.7t): one at a time | `ui.impOpen` ("<ref>|imp" or "<ref>|more") | -- (Editor only) | editor/kit, audiences/audiences |
| D | a block's, story row's or step's importance and its Tell me more's (round P10.7t, call 143 b; 1-10; Never stays `tags.len: "none"`) | `tags.imp`, `tags.more` on the item | ShownTags.Importance, MoreImportance (PROPOSED) | core/scope, editor/kit |
| D | each Depth level's places (the highest hierarchy rank; 0 every level) and what every level prepares beyond it (App › 1.1, call 147 a) | `D.app.times.<len>.places`, `D.app.depth` ({extraLevels, extraImp}) | DepthSettings (PROPOSED) | world/visit-time, editor/app-tab |
| D | a hierarchy level's Priority (Marker Config › 2.2; `_2.3`) | `D.wall.levels[i].priority` | HierarchyLevelEntry.priority | world/places |
| D | the wall's interests (Languages & Terms › 8.2, kind Interest) | `D.wall.terms` rows with `kind: "interest"` | TermEntry (kind Interest, PROPOSED) | card/terms, audiences/lenses |
| -- | the search field now (round P10.7b; Main AR's and Explore's, one at a time): its host, the words, open, the active row and cell, the rows' actions, the live region's words, the loupe (round P10.7c: its centre on the wall in metres and its scale; null closed); Azu's search lines said this visit; the live region's timer | `ui.find` (`loupe`), `ui.findSaid`, `ui.findLiveT` | -- (runtime: SearchFieldView's state) | world/find, screen/main, screen/explore, screen/you |
| -- | My list's sheet (round P10.7d): open over Main AR, who leads each visitor's route started (`who`), Take me there's place (`take`), a row being dragged (`drag`), Azu's last word in the sheet (`said`); the time panel's sheet open (its route) and Azu's last word, the notice's timer | `ui.mine`, `ui.vt` | -- (runtime) | world/route-mine, world/time-panel |
| -- | the place a Coming soon card stands for (merge P4.2) | `ui.soonPlace` | -- (runtime) | card/states |
| `atNote` | the Editor's note on a tour step | `ui.atNote` | -- (runtime) | guide/autotour |
| `atAINote` | the Editor's note on the AI tours | `ui.atAINote` | -- (runtime) | guide/autotour |
| `atDecide` | the point whose written tour waits for a decision | `ui.atDecide` | -- (runtime) | guide/autotour |
| `atAIBusy` | the AI tours are being drafted | `ui.atAIBusy` | -- (runtime) | guide/autotour |
| `mpNote` | the Editor's note on the mascot's intro | `ui.mpNote` | -- (runtime) | guide/mascot-profile |
| `mpBusy` | the mascot's intro being drafted | `ui.mpBusy` | -- (runtime) | guide/mascot-profile |
| `tqNote` | the Editor's note on the quiz | `ui.tqNote` | -- (runtime) | guidance/editor, guide/game-ask |
| `tqBusy` | a quiz line being drafted | `ui.tqBusy` | -- (runtime) | guidance/editor |
| `gaBusy` | a game hint being drafted | `ui.gaBusy` | -- (runtime) | guide/game-ask |
| `ovNote` | the Editor's note on the per-audience texts | `ui.ovNote` | -- (runtime) | audiences/audiences |
| `ovBusy` | a per-audience text being drafted | `ui.ovBusy` | -- (runtime) | audiences/audiences |
| `starter` | the Specific Marker's card starter chosen | `ui.starter` | -- (runtime) (guess) | editor/marker-tab |
| `pendingStarter` | a card starter waiting for its confirmation | `ui.pendingStarter` | -- (runtime) | editor/marker-tab |
| `m` | the open point (m.poi: the POI whose line is open in Places › POIs, or whose card the visitor opened); its field solemn is D.poi.solemn | `ui.m` | -- (runtime) | core/content, editor/marker-tab, guidance/scenes, mascot/face |
| `m.solemn` | Solemn point (Specific Marker) | `D.poi.solemn` | config.json POIData / POICardData: the open point's (guess) | guidance/scenes, mascot/face |
| `ui` | the Editor's own state, split by field: level, single, accOne, q, cat, txf, txq, gdAddIn, gdJkPoint go to ui; rowDemo, gdSR, gdToday, gdSim, gdSpeed, gdLaunch go to LAB | `ui` | -- (runtime) | card/terms, core/boot, core/state, editor/accordion, editor/demo, editor/selftest, editor/selftest-texts, editor/shell, editor/texts, guidance/editor, guidance/scenes |
| `ui.gdLaunch` | Preview & Test › Start the app | `LAB.gdLaunch` | Lab-only | guidance/editor |
| `ui.gdSR` | the screen reader stand-in | `LAB.gdSR` | Lab-only | guidance/editor, guidance/scenes |
| `ui.gdSim` | the simulator's scripted visitor | `LAB.gdSim` | Lab-only | guidance/editor, guidance/scenes |
| `ui.gdSpeed` | the simulator's speed | `LAB.gdSpeed` | Lab-only | guidance/editor |
| `ui.gdToday` | Preview & Test › Today is | `LAB.gdToday` | Lab-only | guidance/editor, guidance/scenes |
| `ui.rowDemo` | Show each row's demo | `LAB.rowDemo` | Lab-only | editor/demo |
| `hintDone` | gone since guidance round 3 (a test checks it stays unset) | `ui.hintDone` | -- (runtime) | -- |
| `hintCard` | gone (a test checks it stays unset) | `ui.hintCard` | -- (runtime) | -- |
| `hintBusy` | gone (a test checks it stays unset) | `ui.hintBusy` | -- (runtime) | -- |
| `locSeen` | gone (a test sets it) | `ui.locSeen` | -- (runtime) | -- |
| `nudged` | gone (a test sets it) | `ui.nudged` | -- (runtime) | -- |
| `wallTip` | gone (a test checks it stays unset) | `ui.wallTip` | -- (runtime) | -- |
| `lastMove` | gone (a test checks it stays unset) | `ui.lastMove` | -- (runtime) | -- |
| `openedAt` | gone (a test checks it stays unset) | `ui.openedAt` | -- (runtime) | -- |
| `test` | Preview & Test: the demo tile on or off (Off by default; shown only in the Editor's view, the Detail Card tab: `testTileShown`), its marker | `LAB.test` | Lab-only | card/demo-card, core/state, editor/shell |
| `previewBar` | the preview bar shown | `LAB.previewBar` | Lab-only | card/demo-card, phone/preview-bar |
| (new) `phone` | the preview bar's stand-ins for the phone's own settings (null: this computer's): its language, and its Reduce Motion (true / false) | `LAB.phone` (`{lang, reduce}`) | Lab-only (in the app: the phone's own language and its accessibility setting) | phone/preview-bar (defaults and the buttons) |
| -- | the screens to go back to (back(): the top overlay, the sheet, then the screen before) | `ui.history` | -- (runtime: the screen stack) | screen/router |
| -- | the overlays open, bottom first: settings, contents, menu (the guide's ✦ menu), ask (Ask about the view), try (Things to try) | `ui.overlays` | -- (runtime: the panels over the screen) | screen/router (setOverlay, closeOverlays, back) |
| -- | the preview bar's Camera / No camera: a phone without the camera (Explore is home) | `LAB.noCamera` | Lab-only (in the app: the AR session's availability and the camera permission, cameraOn()) | screen/explore |
| -- | Explore's filter sheet is open (round P10.7e) | `ui.findSheet` | -- (runtime: FilterSheetView's state) | world/find, screen/explore |
| -- | the microphone listening into a search field (its host) and its recogniser (round P10.7e, S9) | `ui.find.mic`, `ui.find.rec` | -- (runtime: SpeechInput's state) | world/find |
| -- | a detail's summary card (round P10.7e, S8): the detail (a find zone's id) and whether Show me was pressed | `ui.tapDet` (`id`, `shown`) | -- (runtime: OnTapView's detail form) | world/on-tap, world/find |
| -- | Ask's offer to fill My list (round P10.7e, S9): the places offered, the minutes asked, added yet | `G.cam.offer` (`ids`, `min`, `added`) | -- (runtime: the Ask panel's state) | world/camera-ask, agent/tools |
| -- | the microphone's stand-in forced (the scenes; Lab only, round P10.7e) | `LAB.noMic` | Lab-only (in the app: the platform's recogniser) | phone/lab-mic, world/find |
| -- | the tour on the wall (round P9.0, call 106): where the tour plays (wall / card) and the balloon's size per stage (the wall acts, the guide tells, the step asks) | `D.guide.tourWhere`, `D.guide.wtSize` | GuideConfig (PROPOSED: `tourStage`, `balloonSizes`) | world/world-tour |
| -- | each tag look's Playing state (the balloon's Caption with the place's picture or words only) | `D.app.tagPlaying` | the tag look family (PROPOSED: TagLook's `playing`) | world/world-tour |
| -- | App › 1.5 › Comfort: the dead zone, the grace before Away, the tilt for Lowered, the longest phone-up time, Lowering the phone (rest / pause) | `D.app.comfort` | AppPolicy (PROPOSED: ComfortPolicy) | world/world-tour |
| -- | the wall's standing spot distance (m) and the tour balloon's leash (m on the wall) | `D.wall.standM`, `D.wall.leashM` | WallConfigData (PROPOSED: `standDistanceM`, `leashM`) | world/places (defaults), world/world-tour (rows) |
| -- | the spot to watch the show from (call 177 c): along the wall (plane units) and how far back (m); the tour ends by it when the show follows, the good spot starts from it | `D.wall.showSpot` | WallConfigData (PROPOSED: `showSpot`) | world/places (default), world/world-tour (rows), world/show-watch, world/route-plan |
| -- | App › 1.3 › Capture and share: on, where it is offered, the postcard, the selfie, the frame (a design cell per style and mode), Fun's stickers, the visit card and its rows | `D.app.capture` | AppConfig (PROPOSED: CaptureShareSettings) | screen/capture |
| -- | the keepsakes now: the sheet open, the pictures made, the photo kept (the only thing kept), the offer shown, what Azu said, the last share | `ui.cap` | -- (runtime: CaptureSheetView, PROPOSED) | screen/capture |
| -- | the route just walked, for the visit card: its walked log, its time, its quiz | `ui.capVisit` | -- (runtime: RouteRunner's last RouteState) | screen/capture |
| -- | a block kind's world stage, the author's pick among the kind's declared stages; a step's own Where | `D.card.blockDefs.<kind>.stage`, `D.tour.guideSteps.<i>.where` | BlockKindDefinition's `stage` / the step's `where` (PROPOSED) | world/world-tour (rows) |
| -- | the tour on the wall now: its place, the balloon's size, the step's stage, the look-away state, the anchor's spring, the rest view; a route's link (`ui.wt.link`: the next place, its title) | `ui.wt` | -- (runtime: WorldTourController) | world/world-tour |
| -- | the wall's routes (round P10.0, call 118): one record each (id, from the places or its own stops, who leads, the visit lengths it plays at, its name; round P10.1: its Type, List or Story, and each stop's Role by its place, Opens, Finale, Opens and ends); the automatic "A tour of the wall" first, its stops made from the places | `D.wall.routes` | WallRoute assets in the wall's folder (PROPOSED) | world/wall-route |
| -- | the route playing now (round P10.7d: `want` what the visitor picked at its start, `left` the time left they set during it, `overTold` the places the notice was said at; its `state.out` the places out): its plan, stops, the stop it is at, its phase (stop, link, end), the stop's trim, entry and exit; round P10.1: `state`, the planner's RouteState (done, skipped, partial {step, k, t}, order, at, why, plans, held, paused); round P10.3: the phase `lead` (the visitor leads: no tour plays), `next`, `wakeW` (the place held in the middle and since when), `woke`, `picture` (a story started on the picture: where the visitor stood) | `ui.route` | -- (runtime: RouteRunner over a RouteState, PROPOSED) | world/wall-route |
| -- | a route held (round P10.1, call 121 b): a detour, Stop, a long pause or a walk-off; its state, the offer's time (the line and the pointer dimmed 2 min) | `ui.routeHeld` | -- (runtime: RouteResume, PROPOSED) | world/route-resume |
| -- | a route's place kept for the next visit (round P10.1): `tilestories.routePlace.<id>` = {v, id, ver, len, t, visit, state: {done, skipped, partial, order}} in the browser's storage (guide/saved-place.js's rules: Forget after, a changed route starts again, Settings' Forget) | the browser's storage (wrapped) | PlayerPrefs `RoutePlace.<routeId>` as JSON (PROPOSED) | world/route-resume |
| -- | the wall's scale verified (round P10.1, Places › 3.1 › The wall's scale): its metres are the routes' walks and the pointer's distance; not verified, no distance shown | `D.wall.scaleOk` | WallConfigData's metric scale (from the tracking map) | world/route-way |
| -- | the preview bar's Real length (round P10.1, developer-only; on the short wall only, call 153 c): the wall taken as the real 22.5 m, one section a frame | `LAB.realLength` | Lab-only (the real wall is 22.5 m) | world/route-way |
| -- | the Lab's wall length (call 153 c): the long wall (the default) or today's short one (`?wall=short`, the older tests' pin; the preview bar's Long wall) | `LAB.wallLen` ("long" \| "short") | Lab-only (the real wall is long already) | world/long-wall |
| -- | the route's clock (round P10.1, the preview bar's +2 min, developer-only): ms added to the phone's for the route's timeouts | `LAB.rtClock` | Lab-only | world/wall-route |
| -- | the routes' shared rules (round P10.2, Experiences › 6.0 › Routes): At each stop (by visit length: go, ask, choices) and When a stop is blocked (other, picture, wait); round P10.3: The line (foot, path, off) | `D.wall.routeRules.atStop`, `D.wall.routeRules.blocked`, `D.wall.routeRules.line` | RouteRules (PROPOSED) | world/route-choices, world/route-crowd, world/route-way |
| -- | the ambient offer (round P10.3): the place held in the middle and since when, the visit, the places offered this visit | `ui.amb` | -- (runtime: AmbientPivotRule, PROPOSED) | world/route-ambient |
| -- | the ambient offer's rule (round P10.4, call 129 a; Experiences › 6.0 › Routes): On / Off and Look for (s, 12 by default), outside Guidance's tip spacing | `D.wall.routeRules.ambient` {on, s} | RouteRules.ambient (PROPOSED) | world/route-ambient |
| -- | the wall's zones (round P10.5, call 118 e; Places › 3.1, 3.2): sections (name, right edge, standing spot, story, its sound: clip, volume, caption, job; round P10.8) and finds (name, find tag, box, riddle, found line, pattern, Reader line); how many sections the cut makes | `D.wall.zones[]`, `D.wall.sectionsN` | WallZone, WallSection (PROPOSED) | world/zones |
| -- | the wall's games (rounds P10.5-P10.7, G1, G4, G5, G6, G8; Experiences › 6.2): the automatic hunt (order, Quick's count, each find's form, Shown); Put the tiles back (its section, Shown); the quest "Azu's lost tiles" (its opening, its clues in order: each a find, its clue and its story; its ending; Shown); the quiz rally (its places, its counts per visit length, Along a route, Shown); the timeline sort (On a route, Shown) | `D.wall.games[]` | WallGame, WallHunt, WallPuzzle, WallQuest (PROPOSED) | world/wall-hunt, world/wall-puzzle, world/wall-quest |
| -- | the wall's question bank (round P10.7, D19; Places › 3.1 › Questions): questions about several places, each its words (Fun / Expert), its right answer (a place or a section), its choices, its explanation, Shown | `D.wall.questions` | GuideQuestion (PROPOSED) | world/wall-questions |
| -- | the wall's medals (round P10.7f, `_4.7` §6.8; Experiences › 6.2 › Medals): each its name, its icon, its rule (of places, finds or routes; a facet, a value, a count or All) and its locked hint | `D.wall.medals` | MedalEntry, MedalRule (PROPOSED) | screen/album |
| -- | a block's or story row's accepted facts (round P10.7f: the people and styles its words name, accepted in its Facts row) | `D.wall.facts[ref]` | ShownTags.Facts (PROPOSED) | world/suggest |
| -- | a place's facts and its links (round P10.7f, `_4.7` §4.3, §6.6; Places › 3.3.1): Today, Built, its facts (people with a role, styles, functions, motifs), its own interests, its Linked places' decisions (own with its why, confirmed, hidden, a hidden fact); a find's motif | `D.wall.pois[].today`, `.built`, `.facts`, `.ints`, `.links`; `D.wall.zones[].motif` | POIData.today, built_years, facets, own_interests, links (PlaceLink) (PROPOSED) | world/places, world/suggest |
| -- | the rally and the sort playing (round P10.7): the rally's questions, the one asked, its tries, the answers, the stars and score, the clock and rung, the host route; the sort's deck, the strip's order, the tries, the pick, the phase, the cards landed; the card a stop just gave | `ui.rally`, `ui.sort`, `ui.srtGot` | -- (runtime: QuizRally, TimelineSort, PROPOSED) | world/wall-rally, world/wall-sort |
| -- | the games' family rule (round P10.6, G9; Experiences › 6.0 › Games › With a family): Roles / Off; and onboarding's Ask Exploring together (App › 1.3) | `D.wall.gameRules.family`, `D.app.onboarding.askTogether` | FamilyMode (PROPOSED) | world/game-family |
| -- | the visitor's answer to Exploring together? (round P10.6): yes / no, unanswered until asked; Forget clears it with the profile | `P.profile.together` | FamilyMode in the visitor's profile (PROPOSED) | world/game-family |
| -- | the games playing (round P10.6): Put the tiles back (its pieces, the form, the host, the drag's glow, the clinks, a hint); the quest (its clue, its beat sneeze / find / put / story / show / end, the clues done, the finds); the roles (offered, taken, the pssts said, the passes, the team's stars); the open game in 6.2 | `ui.puzzle`, `ui.quest`, `ui.family`, `ui.game` | -- (runtime: WallPuzzle, WallQuest, FamilyMode, PROPOSED) | world/wall-puzzle, world/wall-quest, world/game-family, world/wall-hunt |
| -- | the hunt playing (round P10.5): its finds, the one shown, the found ones (find → zone), the clock, the rung, Azu shown it; the current zone in the Editor and the sections drawn on the wall; the set whose story was heard | `ui.hunt`, `ui.zone`, `ui.zonesOnWall`, `ui.alStory` | -- (runtime: WallHunt, PROPOSED) | world/wall-hunt, world/zones, screen/album |
| -- | the wall's welcome (round P10.4, _4.5 E1; App › 1.3 › Main AR screen › The wall's welcome): On, The wake (wake / none), the Play and Watch the wall doors | `D.app.welcome` {on, wake, play, watch} | the app's config, WallWelcome (PROPOSED) | world/wall-welcome |
| -- | the welcome now (round P10.4): due after the app's launch, its phase (wake, doors, watch), its start, the doors shown, Play's soon, the places the light has reached | `ui.wl` | -- (runtime: WallWelcome, PROPOSED) | world/wall-welcome |
| -- | each visit length's stops at most and a stop's telling at most (round P10.2, App › 1.1) | `D.app.times.<len>.stops`, `.stopS` | TimeSettings | core/profile |
| -- | the visit's clock for the time left (round P10.4: it starts at the wall's welcome, `visitClock`; a route starts it only when none has) and the visitor's measured walks between stops | `ui.rtVisitT0`, `ui.rtWalks` | -- (runtime: RouteRunner, VisitClock, PROPOSED) | world/wall-route, world/wall-welcome |
| -- | the wall strip open, and the bead the visitor picked on it (round P10.2) | `ui.wstOpen`, `ui.wstPick` | -- (runtime: WallStripView) | world/wall-strip |
| -- | the preview bar's Crowd in front (round P10.2, developer-only): the route's next stop blocked | `LAB.crowd` | Lab-only (in the app: CrowdRule's tracking timer) | world/route-crowd |
| -- | the Lab's phone column: its width and the preview bar folded (round P10.2, part 10; kept in the browser) | `LAB.colW`, `LAB.ptoolFolded` | Lab-only | phone/lab-column |
| -- | the preview bar's Lower the phone (the phone tilted down) | `LAB.lowered` | Lab-only (in the app: the GravitySensor's tilt) | world/world-tour |
| -- | App › 1.5 › What plays at once › During a tour: the rest of the wall Dimmed / As is (round P9.1, call 110 a) | `D.app.effectPolicy.tour` | AppPolicy (PROPOSED: EffectPolicy's `duringTour`) | core/effects (default), editor/world-rows (row) |
| -- | a step's On the wall row: the world use or scene it plays (`auto` from its block, `none`, an id) and when (`start`, `end`, `word`), the word per version of the line (`onWallWord`: {"<lang>|<audience>": N}, the line's own cell key; a version with none plays at the start; an older `word:N` migrates on load to Expert EN's, call 113 b) | `D.tour.guideSteps.<i>.onWall`, `.onWallAt`, `.onWallWord` | GuideStep's `worldUse` (PROPOSED: StepWorldUse {useId, StepMoment {at, words: version -> index}}) | guide/tour (the palace's picks), world/step-onwall (row) |
| -- | a world use's Points at the content (Expert sees only these at a step) and the block whose step plays it by default | `D.wall.pois.<i>.world.onWall.<j>.points`, `.placement.block` | EffectUse (PROPOSED: `pointsAtContent`, `placement.block`) | world/places, editor/world-rows (row) |
| -- | the wall's scenes (the earthquake of 1755: scope, lengths per visit, notice, minimum age, Solemn, its record, haptics under Reduce Motion, versions, stills, parts and forms) | `D.wall.scenes` | WallSceneDefinition (PROPOSED) in the wall's World Content | world/wall-moments (default), world/wall-scene (rows) |
| -- | the wall's moments (round P10.8, `_4.5` E2, E4 b; Experiences › 6.3): Automatic, The wall comes alive (its parts `{use, at_s}`, lengths per visit, four stills, words, finale, the visitor's start) and Dusk (automatic from the regions with the role Window or door: its step, ramp, grade) | `D.wall.moments` | WallMomentDefinition (PROPOSED) in the wall's World Content | world/moment-plan (default), world/wall-show (rows) |
| -- | the Media Library's records: one per file (kind picture, video, layers, sprite, model, panorama, voice, music, sound, text, stand, scene), its source, licence and credit, its evidence and How we know, its review and pack tier, its still; round P9.3's fields: role, files (per target; layers: each file at its cm with its box, the grout overlay), format, fits (the wall, the box in the wall's units, frame 0, feather, grout, palette, origin, cover), make (how: upload, generate, blender, code, capture, stock; the tool, model and version, inputs, prompt, takes, picked, cost, job, steps), inputRights (own, pd, open, prototype: an open licence for the prototype only, call 117 b; partner, unknown), fallback (the code twin: `look:<id>` or `scene:<id>.<part>`), qa (a take's auto-checks); its AI record derived from make (`mediaAi`, never stored) | `D.media` | MediaRecord entries in the wall's MediaLibrary (PROPOSED) | core/media (records, rules), media/make (a job's Draft takes), media/library (rows) |
| -- | Make media's account-wide settings (5.7 Authoring, E6): each paid provider's monthly cap ($; ElevenLabs credits), each kind's default generator, the style guide (negatives, motion rules; the palette computed from the wall's art), the prompt templates per kind, the generation jobs (their cards: kind, crop, input and rights, prompt, generator, quote, state) | `D.authoring` | the Authoring settings asset (PROPOSED, account-wide) + MediaJob files | media/make |
| -- | the wall's generation source (call 115 d: the Wikimedia high-resolution photo registered to the Lab's photo), a record | `D.wall.genSource` | WallConfigData's generation source (PROPOSED) | media/make |
| -- | Make media's open flow (where it was opened: the place, the use; the kind, region, source, generator, prompt, takes picked), the job card just written, the review on the wall (the use or the scene part, the take played or "" for the code twin, side by side) | `ui.mk`, `ui.mkJob`, `ui.mkReview` | MediaMakeWindow's state (Editor only) | media/make, media/make-scenes |
| -- | the panel's azulejo grid (a tile's cm, its first corner) | `D.wall.tiles` | WallConfigData (PROPOSED: `tileGrid`) | world/places |
| -- | a step's world use playing now, the last one played; a scene offered or playing (its plan, clock, parts seen, what each part reached, its sounds' log: played or silent and why, pulses, lines said; round P10.9: its act now and the acts seen, the slider's value, the show's way, shots, film path, the good spot's advice and the aim's seen and missed shots, `hold` while the good spot waits) and the last one (`.acts`, `.watch`) | `G.sow`, `G.sowLast`, `G.scene`, `G.sceneLast` | -- (runtime: StepWorldUse, WallSceneRunner) | world/step-onwall, world/wall-scene |
| -- | the wall's time (round B1, `_4.8` §5.1; Places › 3.1 The wall › Time): its axes (Years: the stops' dates, names, Fun's words, importance, the scene a stop calls; The day: dawn, morning, dusk, night), each axis's home, the proposals the author hid | `D.wall.time` | WallTimeDefinition, TimeAxisDefinition, TimeStop (PROPOSED) in the wall's World Content | world/time-plan (default), world/time-control (rows) |
| -- | the wall's one clock (round B1): a position per axis (a stop's index, fractional between two), the zoom (round B2: a highlight's zoom ruler open, its id and position, written only by `setZoom`), who moved it last (home, visitor, journey, step, card, ask, offer, moment, editor); written only by `setTime` | `G.time` | -- (runtime: TimeState) | world/time-plan |
| -- | the wall's georeference (round B2, `_4.10` §5.1; Places › 3.1 › Tracking › Georeference): the Immersal map's id and alignment, the site (spot, facing, verified), the river axis, the terrain (demo), the control points (wall and map marks, source, state, weight), the camera's sections, the warp, the fit (passive) | `D.wall.geo` | WallGeoreference (PROPOSED) | world/geo-plan, world/geo-wall |
| `poi.today` (a string) | a place's today (round B2, `_4.10` §5.3): {state, at {lat, lon}, from, wikidata, name, demo}, read by `placeToday` and `placeTodaySpot`; an older string migrates on load (`placeTodayMigrate`) | `D.wall.pois.<i>.today` | POIData.today, TodaySpot (PROPOSED) | world/places, world/geo-wall |
| -- | the sweep running (round B2): its plan, its target, who moves it | `G.timeGlide` | -- (runtime: TimeSweepRunner, PROPOSED) | world/time-control |
| -- | today's city (round B2): on, the three layers' switches, the reveal's start, the lines said, the offer made this control session, who opened it | `ui.city` | -- (runtime: MapLayerView's state) | world/map-layers |
| -- | the Editor's Pick on the wall (round B2): the place whose spot today the next tap on the wall sets; a point's ▶ flash | `ui.geoPick`, `ui.geoFlash` | -- (Lab: the Scene view's pick tool) | world/geo-wall |
| -- | the time control open now (its host: the ✦'s or a journey's; its ticks; its scene; the slid record; its lines said; its glide) | `ui.tc` | -- (runtime: TimeControlView's state) | world/time-control |
| -- | the markers through time (round B1; Marker Config › 2.4 › Through time): before a place was built (Hide, Ghost, Always shown) and once it is gone (Hollow, Faded): one mode for the wall | `D.wall.timeMarkers` | WallConfigData (PROPOSED: `markersThroughTime`) | world/time-wall |
| -- | a place's Lost year (round B1; 3.3.1, beside Built; empty: the scene's year for a place whose Today is Gone, proposed) | `D.wall.pois.<i>.lostIn` | POIData (PROPOSED: `lost_year`) | world/places, world/time-wall (row) |
| -- | When tags on content (round B1, TimeTag `{axis, from, to}` or `{axis, stops}`): a use's When (its cue Time and date), a block's and a story row's When (the data only; proposed from its words), a media record's Depicts (the year it shows; proposed from its caption, name or credit) | `…onWall.<j>.when`, `D.poi.card.<i>.when`, `D.poi.story.<i>.when`, `D.media.<i>.depicts` | EffectUse.when, BlockData.when, MediaRecord.depicts (PROPOSED) | world/time-wall (rows), core/media |
| -- | Wall Life's fired moments, the drawn boxes, the scene's suspension | `LIFE.fire`, `LIFE.drawn`, `LIFE.suspend` | -- (runtime: EffectDirector) | world/wall-life, world/wall-scene |
| -- | the phone's device tier (0-1 low: a scene on the place's region) | `LAB.deviceTier` | Lab-only (in the app: DeviceTier) | world/wall-scene, world/tour-scenes |
| -- | the preview bar's Phone · Scene switch (Scene: the wall without the app's chrome, every shape outlined) | `LAB.screen` | Lab-only (Unity's Scene view) | screen/main, world/world |
| `screen` | gone: the device (W's four) | `ui.device` | -- (runtime: Screen.width / height, Screen.orientation; the Device Simulator in the Editor) | screen/device |
| `focusOn` | Focus on what I edit | `LAB.focusOn` | Lab-only | core/state, editor/shell |
| `focusRef` | the part Focus rings | `LAB.focusRef` | Lab-only | core/state, editor/components, phone/shell |
| `vt` | the blind Voice test: its line, order, ratings | `LAB.vt` | Lab-only | guide/voice-test |
| `demoCard` | the demo card's blocks (Preview & Test) | `LAB.demoCard` | Lab-only | card/demo-card |
| `demoC` | each element's demo content (Blocks & Components) | `LAB.demoC` | Lab-only | editor/demo, editor/texts |
| `_stKey` | the option the self-test tries | `LAB._stKey` | Lab-only | editor/selftest |
| `ownAll` | the words' self-test: every text owned | `LAB.ownAll` | Lab-only | editor/selftest-texts |

## The cells (merge P3.5b1, call 33; `core/scope.js`)

A value that varies by the visitor's options is a **declared field**: its value in `D` is its **cell table**, one cell per
combination of the options of the dimensions it varies by, keyed in the fixed order style, mode, lang, audience, length
(`"style:premium|mode:light"`). Its **kind** says what it varies by and what an empty cell shows (call 37): **design** varies only
by Style · Mode, and its empty cell shows the style's own value (`scopeOwn`: the declaration's, e.g. a style option's `own` knob values
or a component option's `def` by style; else the field's shipped value); **words** (the content's words) vary by Language · Audience,
**ui** (the app's own words) by Language only, and an empty word or picture shows nothing. A word's cell key is its options alone
(`"en|fun"`; an interface word's `"en"`, so `{en, pt}` is already its two cells). The audience changes only content (the words, what shows, the mascot, the guidance), never a design value.
It is read with `pv(path)` (the phone's options, never another option's; an empty cell by its kind, decided there only; `scopeCell`
is the raw cell the Editor's controls and the ⚠ read) and
written with `scopeSet(path, v)`: the cell of the scope bar's options (`editor/kit.js` scopeBarAt, passed as `at`); with 0 › Editor tools ›
"Filling an empty field" on **For everyone** (the default, `ui.scopeFill`) the value also fills every EMPTY cell of the field, never one
that has a value; on **Only this option** it writes that cell alone. A clear (an empty value: Delete on the control, or its text emptied)
empties its own cell only and is never copied. The Editor marks an empty cell's row ⚠ (its tooltip by the kind: "Empty for Playful · Dark:
uses the Playful style's value.", or "the visitor sees nothing here") and the bar counts every empty cell (`scopeEmptyAll`: "⚠ n empty", a
list linking each to its row). The shipped defaults are expanded into their cells once every module has loaded (`scopeExpandAll`,
`core/boot.js`): every combination holds the value the phone showed for it, and a design field's shipped value is recorded as every
style's own (`SCOPE_SHIPPED`). **Migration** (`scopeRekey`, same pass): a table keyed by other dimensions than its declaration (an older
config: the card's named looks were Style · Audience), or by an option a dimension renamed (`SCOPE_RENAMED`, the one rule: the three
audiences became two, call 33 d: Explorer's cell is Expert's, Family's Fun's, the old Expert's is dropped), is re-keyed: each new cell takes
the old cell of the same options, the visitor's default option (Expert) standing for a dimension the field no longer has, so nothing
changes for the default visitor. **A word on load** (`scopeWordExpand`, same pass, merge P3.5b5): a content word written by language
(`{en, pt}`: the shipped `T()`, an older config, a word just added in the Editor: the pass also runs before each Editor draw and when a
point opens) becomes its Language · Audience cells, each audience's cell its language's text, so every audience reads what it read; a
word in its cells gets an empty cell for an option added since (a new language). Fun's own words are data (`core/words.js` `TAud`:
the story's r2 and r4, the tour's g0); the old store `D.words.ov` and its readers are gone, with no alias. A word is read by its object
through `scopeWordCell` (`services/language.js` wordFor, `card/blocks.js` wordIn, every `L`), exactly its cell, no key of the word
looked at but that one; written through `scopeWordSet` (the word box: `editor/kit.js` kWordSet, the cell of the bar's language and
audience; a word's language path through `scopeSet`), For everyone filling the other audiences' empty cells of the SAME language when
the edit ends. An AI draft of a cell is marked with the word, `w.ai = {"<cell key>": {flags}}`, until Still right. Undo names a step
that wrote a cell by the row, the value and the cell's options ("Undo: Accent → Garden (Premium · Dark)", `core/undo.js` steps `{d, label}`).
Unity: the ProfileValues service (a cell table per field) over the ScopeDimensions asset.

| Field | Varies by | Cells | What moved into the cells |
|---|---|---|---|
| `D.app.theme.{accent, roundness, density, glass, motion, edges, cards, shadows, focus}` | design: Style · Mode | 4 each (36) | each style's own option (`core/theme.js`: the style option's `own`; Playful's Cobalt, Round, Solid, call 33 h) in that style's cells; no style pick over a cell |
| `D.wall.theme.<same>` | design: Style · Mode | 4 each, when the wall sets it (absent = the app's, D23) | the wall's override, in every cell |
| `D.app.components.<id>.<key>`, the 5 options that vary (iconButton surface, chip / segmented / choice selected, type eyebrow) | design: Style · Mode (`varies: "design"`) | 4 each (20) | Playful's component picks (the theme's look option `components`, gone) into the Playful cells: the option's `def` is one value per style |
| `D.card.secCfg.{start, divSec, divider, motion}`, `D.card.sections.*.start`, `D.card.cardCfg.topBand` | design: Style · Mode (a named look; call 37 a moved it from Style · Audience) | 4 each | the shipped value in every cell; an older table keyed by the three audiences re-keyed to Explorer's of its style |
| `D.guide.azuModel` | the row's own: Audience (who the visitor meets, whatever the style) | 2 (4: Expert, Fun) | the guide's mascot in every cell; each audience's character (`D.app.audiences.<a>.character`, gone, all "Same as the guide") into its own cells |
| The content's words (merge P3.5b5): `D.poi.story.*.c.<f>` and `.slots.*.<f>`, `D.poi.card.*.c.<f>`, `D.wall.terms.*.page.*.c.<f>` (every word field of an element kind, `FIELDS` ltext / litems), `D.poi.card.*.orw`, `D.poi.hero.{title, eyebrow, line}`, `D.card.sections.*.name`, `D.tour.guideSteps.*.{text, more, after}` (and a written tour's, `D.tour.tours.*.written.*`), `D.tour.tourQ.*.{q, a.*, why, hint}`, `D.tour.tourGuess.*.q`, `D.tour.tourFind.thing`, `D.tour.guideAsks.*`, `D.guide.teQs.*.*`, `D.wall.terms.*.def`, `D.wall.lenses.*.name`, `D.words.tx.guide_intro` | words: Language · Audience | 4 each (en, pt × Expert, Fun) | today's text in every audience's cells; Fun's own words (`D.words.ov`, gone) in Fun's cells (r2, r4, g0; r9's unreviewed AI draft, never shown, did not carry) |
| `D.words.tx.<k>`, every word a guidance item owns (its Says and their variants, a returning visit's line, its chips, titles and Things to try rows; `TXOWN` "gd:i:<id>", declared one by one by `guidance/catalog.js`, a new item's words too) | words: Language · Audience (merge P3.5b7) | 4 each | each language's text in both audiences' cells; an item's line for one audience (`saysAud`, gone) into that audience's cells of each of its Says words, the variant's word gone (the quiz promise's Expert words, "Want three tough questions at the end?", are tour_promise's Expert cells) |
| `D.guidance.kinds.*.groups.*.perTour` (On the tour's At most a tour) | the row's own: Visit length | 3 (Quick 2, Classic 3, Deep 5) | `perTour` (Classic's), `perQuick` and `perDeep` (gone) into the cells of their visit length |
| `D.guidance.pace` (Talkativeness's pace: a tip at most every N s; merge P3.5b7c, call 45) | the row's own: Audience · Visit length | 6 (Expert 40 / 50 / 60, Fun 30 / 35 / 45 s) | each audience's set in force (its `guidancePreset`'s package, else Overall's own values, Talkativeness's factors applied): the tighter of the breathing room and 60 / At most a minute s, every visit length the same; `preset`, `talk`, `breathing`, `perMinute`, `perVisit`, `kinds.*.cap` / `gap` and the audiences' `guidancePreset` gone |
| `D.guidance.ratio.<app, content, fun>.<start, end>` (Talkativeness's ratio: each kind's weight at the start and at the end of the visit) | the row's own: Audience · Visit length | 6 each (36) | the same set's Mix on arrival (start) and at the end (end); the 3-point `mix` gone |
| `D.words.tx.*` (the rest) | ui: Language | 2 each | nothing moved: `{en, pt}` is its cells |

**What shows: the tags** (merge P3.5b6, call 34; `core/scope.js`). What shows is never a cell: the author writes the full version once
and restricts it. Each block (`D.poi.card[i].tags`), story row (`D.poi.story[i].tags`), guide step (`D.tour.guideSteps[i].tags`, a written
tour's `D.tour.tours.<poi>.written[i].tags`), place (`D.wall.wallPois[i].tags`), card section (`D.card.sections[i].tags`), guidance
item (`D.guidance.items.<id>.tags`) and guidance group (`D.guidance.kinds[k].groups[g].tags`) carries one tag set `{len, aud}`: `len`, the visit
length it is shown from (an option of `D.app.times` in their order: `"classic"` From Classic, the last option Deep only; From Quick is no
key), or `"none"` (Never: on no visit, a step's old Skip); `aud`, the audiences it is for (a list, never empty; all of them is no key). No
tags means every visit length and every audience, so a new item is for everyone. Topics join as `tags.topics` in P4 (today
`D.wall.tags[ref]`, the lenses). One reader, `scopeShown(item, ctx)` (`scopeTagsOff` gives the dimensions that leave it out, the Editor's
reason; `scopeShownSome` asks it over every option: a step at rest); one write, `scopeTagSet(item, dim, v)` (Editor › each item's Shown,
`editor/kit.js` kTags). Its readers: the tour's steps (`audiences/audiences.js` stepFits: the step's tags and the block or row it shows),
the card's blocks and the story's rows (the class `tagout`), Tell me more's tour lover (`guide/tell-more.js` tmLover: a Deep-only item
shown), the places (`world/camera-ask.js` camView, `guide/tour-end.js` teNear), the saved place's and the tour end's steps at rest, the
card's sections (`card/controls.js` shownOnCard / shownOnBar), the guidance's items and groups (`guidance/scheduler.js` gdCheck with the
visit's length and audience, gdPlanOn with the tour's; the treasure hunt is Fun only).
**The migration** (`scopeTagsMigrate`, run first by `scopeExpandAll`, no alias): `D.app.audiences.<a>.hidden[ref]` leaves that audience
out of the block's or row's `aud` (on every point that has it; hidden for both: Never); a step's `len` "notquick" becomes From Classic,
"deep" Deep only; a step's `skip` (Keep / Skip, call 21) becomes Never; `D.app.times.<k>.shortTour` / `deepDive` go (Quick shows the
items from Quick; Deep adds the Deep-only items and starts a tour lover's Tell me more deep); a guidance item's Only if audience (`aud`),
a beat's audiences (`auds`) and tour length (`tourLen`: Not on Quick its From Classic, Deep only its Deep only) and On the tour's
audiences (`auds`) become their tags; a section's `shown` its tags (Hidden: Never) and `onBar` (On the card only: Off); the
introduction's `D.guide.introRev` / `introOk` the word box's AI-draft mark. Unity: a ShownTags struct on
BlockInstanceData, StoryRow, GuideStep and the POI, read by one ShownRule.

**The stores that wait** (not declared yet; their readers keep them until their round):
- The audiences' content choice (`mascotLife`), keyed `expert` / `fun` (call 38), not a cell yet. How much the guide speaks is
  Talkativeness's cells above (call 45: no Guidance level, no audience's `guidancePreset`); Remember across visits (`D.guidance.remember`)
  stays one value (memory, not amount). An audience holds no design value (call 37 a: its roundness, density and ornaments are gone) nor a `style` or `length`
  (call 36 c: the dimensions are independent; each starts on its own visitor default, App › 1.1).
- Language only, as data keyed by language (not words): Don't say it!'s word and span (`D.tour.tourWord.<lang>`, picked from each
  language's told text), the wall's point names (identity fields), a step's cue labels (`cues.*.at`), the glossary table.
- A point's own hide of a section (`D.poi.poiSec`, Places › 3.3.7 › Sections on this card): the card's composition at that point, not
  who sees it, so not a tag.
- The theme's token sets per look and mode (Free colours, the display face per look): the ThemeAsset itself is keyed by style and mode.

## Editor homes that moved before their data (merge P3.5a, EDITOR_MIGRATION_MAP §6 Q7)

The Editor's tree (`editor/tree.js`) places these rows on their index node now; their data keeps its path until its domain's round moves it.

| Rows | Their node now | Data (unchanged) | Moves with |
|---|---|---|---|
| Feedback: haptics, strength, sounds, volume, the moments table (`s4h`) | App › 1.4 Sound and haptics | `D.card.fb` | P4 (the feedback events, `D.app.feedback`, guess) |
| Sound: when another sound starts, when earbuds disconnect, with the screen locked (`s1c`) | App › 1.5 Policy | `D.card.cardCfg.audioOverlap`, `.earbuds`, `.lockScreen` | P4 (`D.app.policy`, proposed) |
| Media: the media folder, the own stock media (`s1m`, read only) | Places › 3.1 The wall | (text) | P5.3 (the wall's Media) |
| The wall's topics (`s8topics`) | Detail Card › 4.7 See it as | `D.wall.lenses` | -- (the path is the index's) |
| Who's exploring (`s8onb`), Audience in Settings (`s8set`), the Settings panel's words (`s5settings`) | App › 1.3 Screens (Onboarding; Settings and You) | `D.app.onboarding`, `D.words.tx` | P4 (the App screens) |
| -- | Main AR's parts, Pointing and the Explore menu (App › Screens; merge P4.2); the Search box's switches (`D.app.main.search`: at, voice, filter, and round P10.7b's suggest, finds, recent, and round P10.7c's map (On / Off) and filters (both / cats / sections / off): Marker Config › 2.6; the old `D.app.main.lenses` gone) | `D.app.main`, `D.app.pointing`, `D.app.explore` | the Main and Explore screens' settings (UI/Screen/Main, new) | screen/main, world/pointing, screen/explore, editor/app-main |
| Solemn point | Places › 3.3.1 Identity | `D.poi.solemn` | -- |
| The block (the tour's end per place); its picks are the place's Linked places (round P10.7f) | Places › 3.3.8 Guide script; Places › 3.3.1 › Linked places | `D.guide.teBlock.<poi>`; `D.wall.pois[].links` | P4 (the place's records, guess) |
| Start the guide (its Shown), the Guide block | Detail Card › 4.3 Blocks › The guide on a card | `D.guide.heroButton`, `D.guide.block` | -- |
| Captions | Guide › 7.1 The mascot | `D.guide.captions` | -- |

## Open guesses
- **The guide's homes.** `D.guide` and `D.agent` (one new guide-config asset and its Ask part), `D.tour` (a tour asset per marker)
  and `D.guidance` (a GuidanceCatalog asset) are new Unity assets; their names are proposals for when the guide is carried into Unity.
- **The Block Library.** `D.blocks` (motions, interactions, effects, element styles, patterns) and `D.card.blockDefs`: the card
  settings' Block Library exists in Unity, but the motions and effects have no home there yet.
- **`D.card`'s smaller parts** (`states`, `motionLevel`, `hints`, `fb`, `lensCfg`) are taken as `card_settings` fields.
- **`D.wall`'s lenses, tags, camera settings and terms** are taken as `WallConfigData` fields. The audiences, the times and the
  onboarding are `D.app` (the wall's app settings: AudienceSettings, TimeSettings; names are proposals).
- **`D.tour.guideSteps`** is the open point's tour as the Guide script edits it; a playing tour swaps in a filtered copy (the
  audience, How does this work) and the saved place inserts its recap step into it. P2 separates the tour that plays (`ui`) from
  the script (`D`).
- **`D.app.theme` / `D.wall.theme`** (the app's default theme picks, and the wall's declared override of them) are taken as the app's config and a config.json field of the wall; the ThemeAsset keeps its own `defaultMode`
  (ThemeModeRule's third layer).
