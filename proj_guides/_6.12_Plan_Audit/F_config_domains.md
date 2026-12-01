# F · Config by domain: data, rows, registries (audit 2026-12-01, read-only)

Scope: the domains (design system: sister audit). Not repeated from A/B/C: owner fixes, the 1.3 split (1.9), drawers in `PoiEditor/`, `BuiltBlocks`, M4-M7 split.
Legend: **Data** ✓ record + key · ~ partly · ✗ code. **Row** = node (L list, P passive) · ✗ none. **HC** = hard-coded, an author would change it. Lab paths under `lab_src/src/`.
Read mid-round: On tap just became item lists (uncommitted).

## 0 · Verdict
- **Rows: good.** 365 of 515 index rows carry a data key; defaults live in the owning Lab module.
- **Lists: the gap.** One action registry (`actionDef`, 12) but **7 button/entry hosts**; only On tap uses it. The rest keep their own catalogue or splice by neighbour key.
- **Literals: the gap.**
  - 96 `=== "fun"/"expert"` branches and 18 depth branches in 40 files. The audiences in 1.1 are an item list, so a third audience needs code today.
  - 5 wall facts sit in code.
  - 19 rule tables have no row, not even a passive one.
- **Unity: registries are closed.** The kits port tables as `static readonly` arrays or enums:
  - `OnTapRule`, `EffectKinds`, `AskToolRule.All`, `OfferKind`;
  - plan §2 names 6 registries, and the router's actions are not one of them;
  - kits exist for 4 of 11 domains.
- **Index keys: 6 wrong** (`D.app.tap`, `D.wall.mediaHere`, `D.wall.markerTime`, `P.myList`, `P.maps`, `D.app.cues`). Nothing checks a key against the code.

## 1 · Per domain

### 1.1 Services + app shell (M2) · index rows: services 74, screens 42
| Thing | Data | Row | Flag |
|---|---|---|---|
| Audiences, depths | ✓ `D.app.audiences`, `.depth` | 1.1 L | **HC** 96 audience and 18 depth branches (`time-control.js` ×7, `wall-rally.js:196`…); `DEPTH_LEVELS` `core/scope.js:124` |
| Effect kinds, cues | ~ looks ✓, kinds code | 5.2 L | **HC** closed `EFFECT_KINDS` `core/effects.js:37` (16 kinds from 5 domains), `EFFECT_CUES` :19 |
| Offline forms | ✗ | ✗ | **HC** `NET_FEATURES` `services/network.js:31` names Ask, tour, links; English in code |
| Packs, Wi-Fi rule | ✓ `D.app.packs` | 1.5 / 5.5 | — |
| Haptics, UI sound | ~ `D.card.fb.*` | 1.4 | **HC** `HAPMS` `phone/feedback.js:41`; `CUE_PLAYED` :29 typed by hand; app data inside Card's record |
| Router actions | ✓ `actionDef` ×12 | n/a | Unity: none |
| Screens, overlays | ✓ `screenDef` ×17, `overlayDef` ×7 | n/a | Unity: none |
| Action bar | ✓ `D.app.main.buttons.items` | 1.3 | **HC** its own catalogue `MAIN_BAR` `screen/main.js:24` (7 buttons, own `go`); `slice(0,5)` |
| Settings panel | ✓ `D.app.settings`; slots | 1.3 | slot order in code (`settingsSlot.*`) |
| Explore | ✓ `D.app.explore` | 1.3 | **HC** `gamesFirst:"fun"` `screen/explore.js:15`; section order by joiners |
| Start, first pages | ✓ `D.app.start`, `.onboarding` | 1.3 | page kinds closed `GD_PAGE_KINDS` `guidance/catalog.js:483` |
| Grammar packs | ✓ `lang.packs` (14 tables) | 8.1 P | 9 tables outside it (Guide) |

### 1.2 Wall: markers, regions, On tap, Wall Life (M3) · wall 66
| Thing | Data | Row | Flag |
|---|---|---|---|
| Categories | ✓ `D.wall.cats` | 2.1 L | `CAT_ALSO_MAX=2` `world/places.js:30` no row |
| Levels, condition scale | ✓ | 2.2 L, 2.4 L | — |
| Marker looks, picks | ✓ `D.effects.looks/picks` | 2.4 L | — |
| Place vocabularies | code | ✗ | `PLACE_TODAY`, `PLACE_ROLES`, `REGION_ROLES` `places.js:70-80`: no passive row |
| Standing | ✓ `D.wall.spots…leashM` | 3.1.3 | `SS_RULES` passive ✓ |
| **On tap buttons** | ✓ (in flight) `D.app.onTap.buttons/media/found` over `ACTION` `world/on-tap.js:39-46` | 1.3 | **HC** rows still the old shape `editor/world-rows.js:241-252` (4 per-medium switches + `order`); `TAP_ROW_MAX=5` :37 no row; index key `D.app.tap` |
| On-tap looks | ✓ kind "on tap" | 1.3 L | `TAP_TAGS`/`TAP_ACTS` :33-36 (sister audit) |
| Wall Life looks | ✓ kind "wall life" | 5.2 L | **HC** `LIFE_LOOKS` `world/wall-life.js:125` (5 grades as CSS strings) |
| Wall Life uses | ✓ `D.wall.onWall` | 3.1.5 / 3.3.5 L | index key `D.wall.mediaHere` |
| Wall Life parts (11) | ✗ | — | **HC** dispatch in 3 if-chains `wall-life.js:31, 35-36, 122-123` |
| Budget, policy | ✓ | 3.1.5, 1.5 | — |

**On tap, the developer's example:**
- **Lab (in flight): right.** Each button is `{action, icon, word}` over `ACTION`: a new button is a list entry.
- **To do:** one item-list row (pick an action, ↑↓, +/−, ⚠ unknown), the same widget for `media` and `found`.
- **Kit `_6.9` is stale:**
  - `OnTapRule.cs:23-46` hard-codes Story/Tour/Ask/Save and `RowMax 8`;
  - `OnTapSettings` has one field per medium (`WallLifeDocument.cs:120-127`);
  - `SwitchOf`/`Has` are if-chains (:143-146).

### 1.3 Time (M1 chip; M4) · time 28
| Thing | Data | Row | Flag |
|---|---|---|---|
| Axes, stops, highlights, day | ✓ `D.wall.time.axes` | 3.1.4 | — |
| Loupe, time rules | ✓ `.loupe`, `.rules` | 3.1.4 | `TIME_RULES.imp_max {fun,quick}` `world/time-plan.js:43` |
| Day looks, sounds | ✓ | 5.2, 3.1.4 | — |
| Marker time | ✓ `D.wall.timeMarkers` | 2.4 | index key `D.wall.markerTime` |
| Date offers (1 Nov) | ✗ (kit: `date_offers`) | ✗ (kit: 3.1.4 › The day) | **HC** `TIME_OFFERS` `time-plan.js:390` |
| Sun position | ✗ | ✗ | **HC** `SUN_RULES {lisbon:[38.7,-9.1]}` :372: the wall's coordinates (→ `D.wall.geo.site`) |
| Quick acts | ✗ | ✗ | **HC** `ACT_RULES.quick_acts ["c1700","quake","rebuild"]` :262: the wall's act ids |
| Control and day timers | ✗ | ✗ | `TC_RULES.idle_s` `time-control.js:22`, `TD_RULES` `time-day.js:24`, `TD_CLOCK` :109 |

### 1.4 Guide: mascot, tours, Ask (M5) · guide 81
| Thing | Data | Row | Flag |
|---|---|---|---|
| Mascot, voice, captions, manner | ✓ `D.guide.*` | 7.1.1-7.1.4 | `ATTN_EXPERT` `mascot/attention.js:37`; `LINE_WPM` `services/voice.js:124` |
| Gestures, ladder | ✓ | 7.1.5 L, 7.1.6 L | — |
| Tour steps | ✓ `D.tour.guideSteps` | 3.3.7 L | **HC** step acts closed `GSTEP_ACTS` `guide/tour.js:232` |
| Tour beats (games on the tour) | ✓ items | 7.3 | **HC** kinds closed `GD_BEAT_KIND` `guidance/catalog.js:572` (incl. Games' `find`, `word`) |
| Tour from the card | ~ `AT_RULES` P | 7.2 | **HC** block kinds named in `guide/autotour.js:91-349`; `TE_SHOW` `guide/tour-end.js:30` |
| Guidance items | ✓ `D.guidance.items` | 7.4 L | **HC** `GD_BUTTONS` `catalog.js:379` (a second action list); `GD_PROP_DATES` :576 (seasons) |
| ✦ menu | ✗ | ✗ | **HC** base keys `world/guide-button.js:62-77`; 9 joiners splice by neighbour (`time-control.js:236`, `map-layers.js:58`…) |
| What next? | ~ `D.guide.teSec` + `teOrder` | 1.3 | **HC** 5 fixed sections `TE_SECS` `tour-end.js:32` |
| Ask | ✓ `D.agent` | 7.5 | **HC** `AGTOOLS` `agent/tools.js:8` (Routes' `list_add`); kit `AskToolRule.All` :20-32 |
| Offers, pace | ✓ `D.wall.offers`, `D.guidance.pace` | 7.4 | kit `OfferKind` enum `OfferPaceRecords.cs:5` (Stories, Routes, Time offers) |
| Language tables | ✗ | ✗ | **HC** 9 not in `lang.packs`: `GA_*` `guide/game-ask.js:64-289`, `ASK_NUMS` `world/ask-plan.js:13`, `ASK_TIME_WORDS` `world/time-play-plan.js:91`, `GD_TRY_KEYS`/`GD_HOW_STOP` `catalog.js:522-526`, `AT_TITLES` `autotour.js:134`, `GD_MONTHS` `catalog.js:229` (EN only) |

### 1.5 Stories (M6) · stories 23
| Thing | Data | Row | Flag |
|---|---|---|---|
| Stories, beats | ✓ `D.wall.stories` | 6.4 L | kinds twice: `STORY_RULES` `world/story-plan.js:23` = `STE_KINDS` `story-editor.js:14` |
| Moments | ✓ `D.wall.moments` | 6.3 | **HC** `versions {expert,fun}` `wall-moments.js:44`; depth lists twice (`moment-plan.js:40`, `wall-moments.js:76`) |
| Story rules | ✓ `D.wall.storyRules` | 6.0 | — |
| Shelf | ✗ | ✗ | **HC** `SHELF_RULES.teasers {fun:1,expert:2,quick:0}` `story-shelf-plan.js:17` |
| Show, watch | ~ `ST_RULES` | P | — |
| Sound walk | ~ | 3.2 P | `SW_JOBS` prompts `sound-walk.js:16`; `SW_DAY` keyed by day-stop names :23 |
| Depth names | ✗ | — | **HC** `WM_LEN_NAMES` `wall-show.js:116`, `WA_LEN` `wall-acts.js:90` (words outside the table) |

### 1.6 Routes and Find (M7) · routes 25
| Thing | Data | Row | Flag |
|---|---|---|---|
| Routes | ✓ `D.wall.routes` | 6.1 | `ROUTE_WHO` `route-plan.js:13` closed |
| Route rules | ✓ `D.wall.routeRules` | 6.0 | **HC** `ROUTE_FLEX` :92 (pace, offer 8 s, kept 120 s) no row |
| Stops by depth | ✗ | ✗ | **HC** `ROUTE_LEVELS` :27 = `DEPTH_LEVELS` (a copy) |
| Suggestions | ✓ `D.wall.suggest` | 6.0 | **HC** `SUGGEST_RANK.offer {expert,fun}` `suggest-plan.js:11` |
| Search, filters | ✓ `D.app.main.search` | 2.6 | `FACETS` `find-plan.js:97` closed |
| Interest routes | ✗ key (C) | 6.1 | — |
| My list | ✓ `P.favourites` | 6.1 V | index key `P.myList` |
| ✦ / Explore entries | ✗ | ✗ | **HC** `route-resume.js:90`, `route-stack.js:40`, `wall-route.js:305` |

### 1.7 Games (pilot kinds M7; rest M9) · play 15
| Thing | Data | Row | Flag |
|---|---|---|---|
| Games | ✓ `D.wall.games` | 6.2: 7 fixed rows, no list | **HC** a new game = code + a row |
| Per-kind rules | ✗ | 6.0 P (part) | **HC** `PUZZLE_FORMS` `game-plan.js:17`, `RALLY_RULES` :57, `SORT_RULES` :84 (`must` 1755: wall years), `HUNT_RULES` `wall-hunt.js:25`, `YEAR_RULES`; no row: `PAIR_RULES`, `WQ_RULES` |
| Questions | ✓ `D.wall.questions` | 3.1.6 L | — |
| Medals, challenge | ✓ | 6.2 | facets closed `MEDAL_FACETS` `screen/album.js:141` |
| Explore order | ✗ | ✗ | **HC** 4 joiners; rally reorders by audience `wall-rally.js:196` |
| On the tour | ✓ (Guide items) | 7.3 | kinds in Guide |

### 1.8 Album and the end (pilot postcard M7; rest M9) · album 24
| Thing | Data | Row | Flag |
|---|---|---|---|
| Capture, postcard, selfie, visit card | ✓ `D.app.capture` | 1.3 | **HC** `rows`: 8 fixed switches `screen/capture.js:21`; `CAPTURE_RULES` `capture-plan.js:15` no row |
| Postcard story | ✗ (sheet §10 says data) | ✗ | **HC** `PS_STICKERS/BRUSHES/COLOURS` `postcard-story.js:12-19` |
| Clip | ✓ `.capture.clip` | 1.3 | `CLIP_RULES.seconds` `clip.js:10` no row |
| Album | ✓ `D.app.album` | 1.3 | **HC** shown by Style: `on:"playful"` `album.js:25,48` (Style is design) |
| Stamps, sets | passive | 1.3 P | — |

### 1.9 Feedback (consent, metrics M2; the rest M8) · feedback 11
| Thing | Data | Row | Flag |
|---|---|---|---|
| Endpoint, content, ask, study, metrics | ✓ `D.app.feedback.*` | 1.7 | — |
| Experiments | ~ | 1.7 | **HC** `FB_EXP_KINDS` `feedback/feedback.js:25` (3 kinds; copies the Style and Depth options) |
| SUS, UEQ-S | ✗ | ✗ | fixed instruments (ok); words inline `T()` `feedback-plan.js:19-28` |
| Metric events | ✗ | 1.7 P DEV | **HC** `FB_EVENT_KINDS` :16; `feature` is a free string |
| Consent words, Learn more | ✓ | 1.7 W; 3.3.6 | — |

### 1.10 Map (Geo; filler) · map 23
| Thing | Data | Row | Flag |
|---|---|---|---|
| Georeference | ✓ `D.wall.geo` | 3.1.2 (with tracking) | **HC** `GEO_RULES.tile_cm 14.1` `geo-plan.js:43`: a wall fact |
| Layer looks, chalk | ✓ | 5.2 | — |
| Today's city | ✓ `.minimap.city` | 1.3 | `CS_RULES.names 8/names_fun 3` `city-screen.js:24` no row |
| Go see it, the way | ✓ | 1.3 | **HC** `GEO_WAY_RULES.apps` closed, `tram_min` `geo-way-plan.js:21` |
| Maps app | ✓ `P.prefs.maps` | 1.3 | index key `P.maps` |
| Layer rules | ✗ | ✗ | `ML_RULES` `map-layers.js:22` |

### 1.11 Shared play (M9) · phones 4
| Thing | Data | Row | Flag |
|---|---|---|---|
| On, roles | ✓ `D.app.shared` | 1.8 | — |
| Session rules | ✗ | ✗ | `SESSION_RULES.phones_max 4` `phone/session-plan.js:10` |
| Shared events | ✗ | — | **HC** closed in `sessionApplies`; no registry |

## 2 · Extension points (hosts)

| Host | Lab | Data list | Unity registry | Fix |
|---|---|---|---|---|
| Card blocks | `blocks/registry.js`, `blockMediaDef` | ✓ | `BlockRegistry` ✓ | Stories registers its block (C) |
| **Router actions** | `actionDef` `screen/router.js:54` | — | **MISSING** (§2, kit) | `ActionRegistry`, Services.Ui, M2 |
| On tap | `onTap.buttons/media/found` → `ACTION` | ✓ | `OnTapRule` static | re-port onto `ActionRegistry` |
| Action bar | `MAIN_BAR` | ✓ keys | — | keys = actions |
| ✦ menu | `gb.items/item/go` pipes | ✗ | **MISSING** | `GuideMenuRegistry` + an order list (7.2) |
| Explore | `explore.secs/games/tourRows` | ~ | **MISSING** | section providers + an order list |
| What next? | `teSec`/`teOrder`, `te.*` pipes | ~ | **MISSING** (A) | section providers |
| Settings | `settingsSlot.*` pipes | ✗ | **MISSING** | a slot registry |
| Guidance buttons | `GD_BUTTONS` | ✗ | — | pick from `ActionRegistry` |
| Tour step/beat kinds | `GSTEP_ACTS`, `GD_BEAT_KIND`; `next.answer` | ✓ steps | **MISSING** | `TourBeatRegistry` (Guide) ← Games, Card |
| Games | one module per kind | ✓ | **MISSING** | `GameKindRegistry` (Games) |
| Effects, Wall Life | `EFFECT_KINDS`; part if-chains | ✓ looks | `EffectKinds` static; templates unnamed | `EffectKindRegistry` (Services) + `LifeTemplateRegistry` (Wall) |
| Cues | `EFFECT_CUES`, `CUE_PLAYED` | — | static | `CueRegistry` (Services) |
| Ask tools | `AGTOOLS` | policies ✓ | `AskToolRule.All` | `AskToolRegistry` ← Time, Geo, Routes |
| Offers | pace kinds | ✓ | `OfferKind` enum | string kinds, registered |
| Offline forms | `NET_FEATURES` | ✗ | **MISSING** | `OfflineFormRegistry` (Services) |
| Notifications | `sysNotice(owner…)` `messages.js:42` | — | — | API ok; inventory (B) |
| Metric features | free strings | — | — | declared feature list |
| Grammar, scope, parts | `lang.packs`, `scopeDeclare` | ✓ | ✓ | — |

**The pattern:** an ordered data list `[{key, on, icon?, word?}]` on the host's node, over the lower owner's registry. A provider calls `Register(key, {offers, item, run})` at boot; the host never names a key; its row is one item list (pick, ↑↓, +/−, ⚠ unknown).

## 3 · Editor organisation

| Domain | Today | Proposed |
|---|---|---|
| Services / shell | 1.3 has 78 rows; app haptics on `D.card.fb` | 1.9 (C). 1.4 data → `D.app.haptics`. 1.5 + "Without a network" (offline forms list). Each host list sits on its element's node. |
| Wall | On tap group on 1.3 (owner screens) | **2.7 On tap** (owner wall): the buttons, media and found lists, placement, line, layouts. 1.3 keeps a ref row. Wall Life parts: a passive row on 5.2. |
| Time | When rows on 14 nodes (in place, right) | 3.1.4 + "The day › Date offers" (kit Q3), "Sun" (ref → 3.1.7), "Quick acts" item list. |
| Guide | ✦ menu nowhere; 7.3 mixes Games' rules | 7.2 + "The ✦ menu" (item list). 7.3 game rows → owner play. 3.3.7 step acts from the registry. |
| Stories | 6.3, 6.4, 6.0 | 6.0 Stories + Shelf row (teasers per Audience × Depth cells). |
| Routes / Find | 2.6 owner routes | (C) 2.6 → find. 6.0 Routes + "Flexibility" (`ROUTE_FLEX`) P/editable. |
| Games | 6.2 has 7 fixed rows | **6.2 = one item list of games** (`exp:games`): kind from `GameKindRegistry`, its rules inside the item. 6.0 Games = per-kind defaults (cells). |
| Album | 1.3 (22 rows) | 1.9 (C): capture rows = item list; postcard story lists; clip seconds. |
| Feedback | 1.7 | experiments pick any declared scope field. |
| Map | in 3.1.2 with tracking | **3.1.7 Georeference** (owner map; the `site` that Sun reads). |
| Shared play | 1.8 | + session rules (P). |

## 4 · Unity path

| Domain | Records | Registries | Drawer folder | Kit | Block |
|---|---|---|---|---|---|
| Services | `ScopeCell`, `MediaRecord`, `FeedbackSettings` ✓ | `ScopeDeclarations` ✓, `LanguagePacks` ✓; Effect kinds/cues **static**; Action, Offline, Cue **MISSING** | `Services/Editor/` not named | `_6.8` ✓ | M2 |
| AppShell | screens' settings | screens, overlays, host lists **MISSING** | — | **MISSING** | M2 |
| Wall | `WallLifeDocument`, `OnTapSettings` ✓ (stale) | `LifeTemplateRegistry` **MISSING**; `OnTapRule` static | `Wall/Editor/` (C: move) | `_6.9` ✓ | M3 |
| WallTime | `WallTimeDefinition`, `date_offers` ✓ | menu provider | `WallTime/Editor/` ✓ (the only one) | `_6.6` ✓ | M1 / M4 |
| Guide | `GuideDocument`, `TourRecords` ✓ | Ask tools, offers, menu, tour beats: **static or MISSING** | not named | `_6.10` ✓ | M5 |
| Stories, Routes+Find, Games, Album, Map, SharedPlay | sheets §7-11 (old folder names: `Runtime/Circuits`, `Runtime/POI`) | **MISSING** | — | **MISSING** | M6-M9 |
| Feedback | `FeedbackSettings` (in `_6.8`) | metric features **MISSING** | — | part | M2 / M8 |

- Sheet §13 says `Editor/POIEditor/<Tab>/`, `10-structure` §1.4 the domain's `Editor/`: **the plan must pick the domain's** (the `[EditorPart]` TypeCache shell allows it).

## 5 · Ranked gaps

| # | Gap | Size | Lands | Evidence |
|---|---|---|---|---|
| 1 | One `ActionRegistry`; every button host an action list (action bar, ✦, guidance buttons, What next?, Explore, capture rows) | L | Lab round before M2; Unity M2 (Services.Ui) | `router.js:54`, `main.js:24`, `guide-button.js:62-77`, `catalog.js:379`, `tour-end.js:22-32` |
| 2 | On tap finished: item-list rows, index key, kit re-port | M | the running Lab round; kit fix before M3 | `world-rows.js:241-252`; `OnTapRule.cs:23-46,143-146` |
| 3 | No audience or depth literal in code: per-field Audience × Depth cells, or declared audience traits | L | decide before M2 (`ProfileValues`); port per block | 96 + 18 branches; `game-plan.js:17-84`; `story-shelf-plan.js:17` |
| 4 | Effect kinds and cues registered by their domain | M | M2 | `effects.js:19,37`; `EffectKinds.cs` |
| 5 | Wall Life template registry | M | M3 | `wall-life.js:31,35,122` |
| 6 | Wall facts out of code: Sun, quick acts, date offers, sort years, tile size | S | Lab round before M4 | `time-plan.js:262,372,390`; `game-plan.js:84`; `geo-plan.js:43` |
| 7 | Index data keys checked against the records (6 wrong) | S | before M2 (`render_index.py` check) | §0 |
| 8 | 19 rule tables get a row (passive or editable) | M | Lab round per domain before its block | `ROUTE_FLEX`, `SHELF_RULES`, `CAPTURE_RULES`, `CLIP_RULES`, `TC_RULES`, `TD_RULES`, `CS_RULES`, `ML_RULES`, `PAIR_RULES`, `WQ_RULES`, `ASK_RULES`, `SESSION_RULES`, `NET_FEATURES`… |
| 9 | Ask tools, offers, tour beats, ✦ menu as registries | M | Guide block M5 (kit `_6.10` amend) | `tools.js:8`; `AskToolRule.cs:20`; `OfferPaceRecords.cs:5`; `catalog.js:572` |
| 10 | Games as an item list over `GameKindRegistry` | M | before M7 (pilot games) | 6.2; `game-plan.js` |
| 11 | Kits for AppShell, Stories, Routes+Find, Games, Album, Map, SharedPlay; each with §Registries + §Drawers | L | before each block | §4 |
| 12 | 9 language tables into `lang.packs` | S | before M5 | §1.4 |
| 13 | Album shown by Audience, not Style | S | before the Album block | `album.js:48` |
| 14 | Copies removed: `ROUTE_LEVELS`, story kinds, depth names, `TAP_MEDIA` (done) | S | Lab round | §1.5-1.6 |
| 15 | App haptics and sound out of `D.card` | S | M2 | 1.4, 1.5 |
| 16 | Offline forms registry + its row | S | M2 | `network.js:31` |
| 17 | Experiments pick declared fields | S | before M8 | `feedback.js:25` |

## 6 · Plan checks: text to add to `_6.0`

**§4 "One recipe per feature": replace step 4 with:**
> 4. **Its Editor rows on their node:** every configurable thing of the feature is one row on its lowest-owner node (EditorIndex `owner`). The row's `data` key is the record's real path, and its default is declared once in the record. Its cells are declared by kind (design = Style · Mode; words = Language · Audience; ui = Language). A behaviour that differs by Audience or Depth reads a cell or a declared trait, never the option's name.
> 4b. **Item lists over a registry:** anything an author may add to or reorder (buttons, menu entries, sections, steps, beats, kinds, tools, cues, effects, offers) is an ordered data list of keys over a registry the lowest owner holds (`<Host>Registry.Register(key, spec)`). A higher domain registers at boot, and the host never names a key. The row is one item list: pick from the registry, ↑↓, +/−, an unknown key ⚠ named.
> 4c. **No literals:** Framework code names no audience, depth, style, wall, place, act, date or coordinate. A value an author could change is a record field with a row; a fixed rule is a passive declaration row on its node. Guards: `LivingRoomBlocksTests` + a new `NoProfileLiteralsTests`.
> 4d. **The drawer registered:** one `[EditorPart(id)]` per part, in `<Domain>/Editor/`. The block joins `BuiltBlocks`, and `EditorPartRegistry` fails a part with no drawer and a `data` key the records lack.

**§2, after "registry owned by the lower domain", add:**
> The registries: Services.Ui `ActionRegistry`, `ScreenRegistry`, `OverlayRegistry`, host lists (action bar, Explore, What next?, Settings slots); Services `EffectKindRegistry`, `CueRegistry`, `OfflineFormRegistry`, `ScopeDeclarations`, `LanguagePacks`; Wall `LifeTemplateRegistry`; Card `BlockRegistry`; Guide `AskToolRegistry`, `GuideMenuRegistry`, `TourBeatRegistry`, offer kinds; Games `GameKindRegistry`; Album medal facets; Feedback metric features; SharedPlay shared events. Each kit README lists the registries its domain owns and joins.

**§5, the kits line, append:** `each kit has §Registries (owned / joined) and §Drawers (part id → <Domain>/Editor/ file); no static list of another domain's keys`.

**§7, append:** `A row's data key is checked against the records at load (render_index.py and EditorPartRegistry). Drawers live in their domain's Editor/ folder; PoiEditor holds only the shell.`

## 7 · Questions

1. **One action registry for every button host?** **Rec:** yes, `ActionRegistry` in Services.Ui at M2 (the Lab's `actionDef`).
2. **A third audience without code?** **Rec:** values → Audience × Depth cells (tries, counts, teasers); behaviour switches → declared traits on the audience in 1.1 (`playful`, `optIn`).
3. **✦ menu order: data or code?** **Rec:** data, an item list on 7.2, today's order the default; providers keep `offers()`.
4. **Which of the 19 rule tables become editable?** **Rec:** all get a passive row now; editable only those the briefing names (clip seconds, capture caps, route offer/kept, time idle, city names).
5. **Album shown by Style (Playful)?** **Rec:** by Audience (Fun), own switch; Style is design only.
6. **Fix kit `_6.9` On tap now or at M3?** **Rec:** now (S), once the running Lab round lands.
