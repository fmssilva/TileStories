# B · Lab gaps before Unity (audit 2026-12-01, read-only)

- Rule: decided = data ✓ + Editor rows ✓ + flow ✓ + look ✓ + Unity path ✓ (`_4.12` l.3).
- Marks: ✓ done · ~ partial · ✗ missing · n/a.
- Sources: `lab_src/`, `EditorIndex.json` (515 rows: 411 decided, 28 Unity-only, 76 later), `_4.12`, `DOMAINS.md`, M2 briefing, `M2_design_system.md` (DS), `__Architect_Todo.md`, `__curr_plan_tracker.md`.
- **Verdicts db not read:** artifact `BTStf9wCxVJF2Ln8XSXSjS` returns "no such artifact or no access" and is not in the account's list (16 artifacts). The M2 page `FSkrZmERaSSzvUBPEcYjE6` has no db. This audit uses `_4.12` instead.
- **`_4.12` is stale (11-30).** Built since, lacunas closed:
  - Services: the Classic/Normal words (`601bfe3`, correction A);
  - Wall: Safe standing spots (`world/standing-spots.js:1`);
  - Guide: the card's ✦ menu offers wall items on the wall only (`world/guide-button.js:75`);
  - Stories: add/move/remove a beat (`world/story-editor.js:84`) and a journey's stops (`world/time-journey.js:79`);
  - Map: pins on the condition scale (`acf12c2`);
  - Feedback: Learn more as a block (`acf12c2`).
  - Built, not yet approved.
- No kits yet: Stories, Routes/Find, Geo (`__Architect_Todo`). Tracking, device tier: Unity-only spikes. Error reports: see Services.
- In flight (another builder; `__curr_plan_tracker.md`, 0/5 ticked): system notices, at most 2 pointers, On tap ≤ 5 buttons placed in the world, test10x/10y reading EditorIndex.json.

## 1 · Per domain (Unity order)

### 1.1 Services and app shell (M2)
| Feature | Data | Ed | Flow | Look | Unity | Evidence | Missing |
|---|---|---|---|---|---|---|---|
| Profile and scope bar | ✓ | ✓ | ✓ | ✓ | ✓ | M2 §2.1; `_4.12:116-125` | ids still `classic` / `length` (`core/profile.js:26`, `feedback/feedback.js:26`) |
| Start, first pages, Settings, You; text size, Reduce Motion, Calm | ✓ | ✓ | ✓ | ✓ | ✓ | M2 §2.6-2.7, 2.10-2.11 | - |
| Words; media records, credits | ✓ | ✓ | ✓ | ✓ | ✓ | M2 §2.5, 2.12 | content: ⚠ 128 empty cells; bare credits warn only |
| Consent, metrics, error reports | ✓ | ✓ | ✓ | ✓ | ~ | M2 §2.8-2.9, Q1 | the error service (Sentry or Crashlytics) is still open |
| Offline and system notices | ✓ | ✓ | ✓ | ~ | ~ | `components/messages.js:30-45`; `core/theme.js:213-218` | round running; 6 `--ts-system-*` tokens awaiting approval; `SystemNoticeDock` is PROPOSED |
| No AR: the flat wall | ✓ | ✓ | ✓ | ✓ | ~ | M2 §2.14, Q5 | the developer's answer to Q5 |
| UI sounds, Cues, mix | ✓ | ✓ | ✓ | n/a | ✓ | `app.sound-and-haptics.*` | the index still says `later` (M2); flip to decided |
| Packs, Wi-Fi, Downloads | ✓ | ✓ | ✓ | ✓ | ✓ | `app.policy.the-pack-tier-budgets…`, `library.packs.what-is-offered…` | index flip |
| Alt text and captions | ✓ | ✓ | ✓ | ✓ | ✓ | `words.languages.ready-for-visitors…` | index flip; content: 20 alt texts and 3 captions |
| Action bar look; games before tours in Explore | ✓ | ✓ | ✓ | ✓ | ✓ | `app.design-system.the-action-bar-s-look`, `app.screens.explore-menu.games…` | index flip |
| Playful icons | ✗ | ✗ | n/a | ✗ | ✗ | `tree.js` 1.2 todo; M2 Q2 | not drawn; decide (a): one shared line set for the pilot |
| Mini player's place | ✗ | ✗ | ✗ | ✗ | ~ | `app.screens.main-ar-screen.the-mini-player-s-place`; Q3 | no design; recommendation (a): the guide Mini's slot |
| 5.2 Media looks (4 rows) | ✗ | ✗ | ✗ | ✗ | ✗ | `library.media-looks.*` (M2 later); Q4 | move them to the M3/M4 blocks in the index |

### 1.2 Wall (M3)
| Feature | Data | Ed | Flow | Look | Unity | Evidence | Missing |
|---|---|---|---|---|---|---|---|
| Places, markers, labels, LOD | ✓ | ~ | ✓ | ✓ | ✓ | 11 rows `later` (M3), listed below | visible: Label look, Tag looks, Readiness, region media fill; author-only: Name and config, Quieter overrides, Name and summary, Takes part, category keywords, default picks, Other shapes |
| Condition badge by default | ✓ | ✓ | ✓ | ~ | ✓ | `_4.12:231` Q1 | default in every look? (recommendation: A, yes) |
| Zones and sections | ✓ | ✓ | ✓ | ✓ | ✓ | node 3.2; M3 kit Q3 taken | - |
| On tap | ✓ | ~ | ~ | ~ | ~ | tracker §3-4 | round running: ≤ 5 buttons, the spot solver, Placement, Line at most |
| Pointers (at most 2) | ✓ | ✓ | ~ | ✓ | ✓ | tracker §2 | round running |
| Wall Life and effect uses | ✓ | ✓ | ✓ | ✓ | ✓ | `_4.12:197-221` | NO EFFECT rows (18 points, 12 section sounds): backlog |
| Safe standing spots | ✓ | ✓ | ✓ | ~ | ✓ | `world/standing-spots.js:1,90` | needs a print and the developer's OK; the sheet still calls it a lacuna |
| Numbers, topic rank, under the river, captions | ✓ | ✓ | ✓ | ✓ | ✓ | `_4.12:226` | real captions (2 stand-ins) |

### 1.3 Time
| Feature | Data | Ed | Flow | Look | Unity | Evidence | Missing |
|---|---|---|---|---|---|---|---|
| Years, day and day looks, loupe, time in the card | ✓ | ✓ | ✓ | ✓ | ✓ | `_4.12:253-296` | - |
| Names | ✓ | ✓ | ✓ | ✓ | ~ | `_4.12:307` Q | drop DayAxis; rename to TimeLoupeSettings |
| Later rows | ~ | ✗ | ~ | ✗ | ~ | `app.screens.capture-and-share.the-postmark`, `global.select-filter-search.era-filter`, `exp.moments.a-day-in-1700` | 3 rows not designed (M4-M7) |
| Quake scene test | ✓ | ✓ | ~ | ✓ | ✓ | M2 correction F | `tw_quake_calm` / test12q expect the old images (F is marked done: verify) |

### 1.4 Guide
| Feature | Data | Ed | Flow | Look | Unity | Evidence | Missing |
|---|---|---|---|---|---|---|---|
| Tour on the wall; gestures, ladder, requests; cameos | ✓ | ✓ | ✓ | ✓ | ✓ | `_4.12:502-519`; `_6.10` kit | - |
| Voice and captions | ✓ | ✓ | ✓ | ✓ | ✓ | node 7.1 | the Sonia · Raquel voices cover 1504 of 2732 lines (backlog) |
| Ask and tools | ✓ | ✓ | ✓ | ✓ | ✓ | node 7.5 | the proxy comes after the pilot |
| The card's ✦ offers only card items | ✓ | ✓ | ✓ | ✓ | ✓ | `world/guide-button.js:75` | developer OK (the sheet is stale) |
| ✦ menu arrangement | ✓ | ~ | ✗ | ✗ | ~ | `_4.12:526` Q | up to 21 rows in Fun; groups (B) not built |
| "Guide" label in dark mode | ✓ | ✓ | ✓ | ✗ | ✓ | `_4.12:539` | contrast 1.6-2.1:1 |
| Later rows | ✗ | ✗ | ✗ | ✗ | ~ | `guide.the-mascot.who-and-look.seasonal-looks`, `…its-portrait-in-the-action-bar…`, `guide.the-mascot-speaks-up.the-coach-mark`, `places.a-poi.guide-script.the-tour-s-end-s-own-questions` | 4 rows (M4-M7) not designed |

### 1.5 Stories
| Feature | Data | Ed | Flow | Look | Unity | Evidence | Missing |
|---|---|---|---|---|---|---|---|
| Story runner and beats | ✓ | ✓ | ✓ | ✓ | ✓ | `_4.12:635-664` | - |
| Shelf | ✓ | ✓ | ✓ | ✓ | ✓ | `world/story-shelf.js` | the Fun look of the shelf (backlog) |
| Reel | ✓ | ✓ | ✓ | ✓ | ~ | `_4.12:663` | the phone performance spike |
| Weave | ✓ | ✓ | ✓ | ✓ | ~ | `_4.12:674` Q | names: StoryWeaveRule |
| Moments: shows and journeys | ✓ | ✓ | ✓ | ✓ | ✓ | `world/time-journey.js:79` | developer OK on the journey's stop editing |
| 6.4 beat editing | ✓ | ✓ | ✓ | ~ | ✓ | `world/story-editor.js:84` | a print and the developer's OK |
| Later rows | ✗ | ✗ | ✗ | ✗ | ~ | `exp.moments.how-one-starts-a-date`, `exp.stories.a-panel-s-caption`, `app.together.a-moment-shared…` | 3 rows (M4-M7) |

### 1.6 Routes and Find
| Feature | Data | Ed | Flow | Look | Unity | Evidence | Missing |
|---|---|---|---|---|---|---|---|
| Tour, topic and story routes; planner | ✓ | ✓ | ✓ | ✓ | ~ | `_4.12:598` Q1 | names: drop VisitPlanner, WallLoupe, LoupePlan |
| My list; Butterfly and stack | ✓ | ✓ | ✓ | ✓ | ✓ | `world/route-mine.js`; `_4.12:591` | - |
| Search, filters, the loupe map | ✓ | ~ | ✓ | ✓ | ✓ | `global.select-filter-search.minimap-…`, `…voice-indicator`, `…era-filter` | 3 rows (M4-M7) |
| Suggestions | ✓ | ✓ | ✓ | ✓ | ✓ | node 6.0 | - |
| Written routes from scratch | ~ | ✗ | ~ | ✗ | ~ | `exp.routes.written-routes-from-scratch`; `_4.12:602` Q2 | recommendation (A): the backlog; mark the row so |
| A stop's own lines and page | ✗ | ✗ | ✗ | ✗ | ✗ | `exp.routes.its-stops-own-lines…` (M4-M7) | not designed |

### 1.7 Games (Play)
| Feature | Data | Ed | Flow | Look | Unity | Evidence | Missing |
|---|---|---|---|---|---|---|---|
| Hunt, puzzle, quest, rally, sort | ✓ | ✓ | ✓ | ✓ | ✓ | node 6.2 | - |
| Question bank | ~ | ✓ | ✓ | ✓ | ~ | `_4.12:745` Q1 | one WallQuestion with a Kind? |
| Guess the year and Which came first? in Explore | ✓ | ✓ | ~ | ✓ | ✓ | `_4.12:749` Q2 | listing them in Explore › Games |
| Games along a route | ✓ | ~ | ✓ | ✓ | ✓ | `_4.12:753` Q3 | where the rule lives: 6.2 or 7.3 |
| Medals, month's challenge, family roles | ✓ | ✓ | ✓ | ✓ | ✓ | `_4.12:729`; node 6.0 | - |
| Expert quest, written hunts, a game's page | ✗ | ✗ | ✗ | ✗ | ✗ | `exp.games.*` (M9+); `world/wall-quest.js:13` | after the pilot; confirm it is out of scope |

### 1.8 Album and the end
| Feature | Data | Ed | Flow | Look | Unity | Evidence | Missing |
|---|---|---|---|---|---|---|---|
| What next?, postcard, selfie, visit card | ✓ | ✓ | ✓ | ✓ | ✓ | `_4.12:804` | - |
| Postcard as a story; clip | ✓ | ✓ | ✓ | ✓ | ✓ | `screen/postcard-story.js`, `clip.js` | - |
| Medals and stamps | ✓ | ✓ | ✓ | ✓ | ~ | `_4.12:820` Q | names (drop BadgeRule and BadgeView); stamp names for screen readers |
| The postmark | ~ | ✗ | ✓ | ✓ | ~ | `app.screens.capture-and-share.the-postmark` | row (M4-M7) |

### 1.9 Feedback
| Feature | Data | Ed | Flow | Look | Unity | Evidence | Missing |
|---|---|---|---|---|---|---|---|
| Learn more block | ✓ | ✓ | ✓ | ✓ | ✓ | `acf12c2` | developer OK (the sheet is stale) |
| Card foot corrections; opinion, SUS, UEQ-S; consent, metrics, A/B | ✓ | ✓ | ✓ | ✓ | ✓ | node 1.7; M2 §2.8 | - |

### 1.10 Map (Geo)
| Feature | Data | Ed | Flow | Look | Unity | Evidence | Missing |
|---|---|---|---|---|---|---|---|
| Today's city, pins on the condition scale | ✓ | ✓ | ✓ | ✓ | ✓ | `_4.12:362,375` | - |
| Georeference; You are here, distance, Go see it | ✓ | ✓ | ✓ | ✓ | ✓ | node 3.1; `_4.12:369-370` | - |
| Where today? | ✓ | ✓ | ✓ | ✓ | ✓ | node 3.1 › Questions | the real spots (demo until Unity) |
| 3D city | ✓ | ✓ | ✓ | ✓ | ~ | `_4.12:384` Q1 | which engine: own LiDAR mesh or Google |
| Map component | ✗ | ✗ | ~ | ✗ | ✗ | `app.design-system.components-map` (later); Q2 | no map engine chosen; no component look |

### 1.11 Shared play
| Feature | Data | Ed | Flow | Look | Unity | Evidence | Missing |
|---|---|---|---|---|---|---|---|
| Roles: guide, follow, explore | ✓ | ✓ | ✓ | ✓ | ~ | `phone/shared-play.js` | transport |
| Big screen | ✓ | ✓ | ✓ | ~ | ~ | `_4.12:42` (228); `phones_4.jpg` step 0 | the weak picture; only step 0 is redone |
| Network | n/a | n/a | n/a | n/a | ✗ | `_4.12:888` Q1 | Nearby or NGO + Relay |
| Shared hunt finds | ~ | ✓ | ✗ | n/a | ~ | `_4.12:892` Q2 | finds are not in the messages |
| A moment shared | ✗ | ✗ | ✗ | ✗ | ✗ | `app.together.a-moment-shared…` | row (M4-M7) |

### 1.12 Editor
| Feature | Data | Ed | Flow | Look | Unity | Evidence | Missing |
|---|---|---|---|---|---|---|---|
| Tree, 8 tabs, outline | ✓ | ✓ | ✓ | ✓ | ✓ | `editor/tree.js` | - |
| Scope bar, ⚠ empty | ✓ | ✓ | ✓ | ✓ | ✓ | M2 corrections G, E | E (preview bar over the phone's foot): to confirm |
| NO EFFECT rows (997) | ✓ | ✓ | ✗ | n/a | ~ | `_4.12:1020` Q | demo or behaviour declaration |
| The Lab's TODO lines vs the index | ~ | ~ | n/a | n/a | n/a | `tree.js:44-137` (rounds P4/P5/P6 long past); index `labTodos` 100 | `tree.js` still lists TODOs the index retired or marked decided (e.g. 1.4 UI sounds) |
| The index's statuses | ~ | ~ | | | | `__Architect_Todo` "mark EditorIndex rows decided" | about 14 M2 rows still `later` |
| Later editor rows | ✗ | ✗ | | | | `0.1 The wall picker` (M1), `0.3 Differences by option`, `0.8 The assistant's panel` | wall picker block M1 but `later` |

### 1.13 Design system (M2 step 0)
| Feature | Data | Ed | Flow | Look | Unity | Evidence | Missing |
|---|---|---|---|---|---|---|---|
| Tokens, 4 cells | ✓ | ✓ | n/a | ~ | ~ | `core/theme.js` (34 `awaiting:true`); DS §1 | 20 tokens awaiting approval; Unity has no Playful cell, 0 knobs generated, and 4 old Premium-dark values |
| Knobs (10 knobs, 26 options) and text steps | ✓ | ✓ | ✓ | ✓ | ~ | DS §1 | the generator (DS §5 step 2) |
| Playful shape (34 frames) | ✓ | ✓ | n/a | ✓ | ~ | `components/frames.css`; DS Q2 | port them as 9-slice? |
| Components (30 in the registry) | ✓ | ✓ | ✓ | ✓ | ~ | `components/registry.js`; DS §3 | 0 of 23 exist in Unity; the path is proposed, not approved |
| Enter and exit presets | ✗ | ✗ | ✗ | ✗ | ~ | DS §4 "Gaps" | no shared app preset; only exit is `ts-fade-out` |
| Glass blur | ✓ | ✓ | n/a | ✓ | ~ | DS Q3 | the tint for now; a blur spike |

## 2 · Cross-cutting gaps

**Tokens and components (Premium/Playful × light/dark)**
- The system notice tokens are in all 4 cells (`theme.js:213-218, 299, 365, 372`) ✓.
- The map tokens are the same in both modes, by design ✓.
- Awaiting approval: system ×6, map ×6, time ×2, balloon ×4, spring, system-edge. One approval gate is needed (DS Q5).
- Playful's "doodle" icons are not drawn (Q2), so Playful reuses Premium's line icons.
- The 5 style variants (icon button, chip, segmented, choice, eyebrow) exist in the Lab. In Unity, only the card parts exist.
- No print set of every component × 4 looks × states (the parity target).

**Motion and entrance presets**
- 122 `@keyframes` in 30 files. About 31 are local enters and exits, all one of 3 recipes (rise, pop, fade).
- Families with no entrance or exit: toast, banner, system notice, dialog, panel, bubble, badge, tile, row, stamp, top bar, chip row (DS §4).
- The card's 8 entrances are card-only.
- Need: the `components/` presets Rise · Pop · Fade + exit Fade on the tokens. Each family names its preset. The card's values are reused (DS Q4).

**System notices vs content**
- The look is in the Lab (`message` form `system`, a solid ground, a tinted edge, docks via `sysNotice`). Its tracker items are unticked.
- Not yet classified as system or content:
  - the camera permission (`guidance/present.js:422`, the OS's own);
  - "Getting the wall ready" (kit);
  - the route's over-time notice (`route-plan.js:78`);
  - "Tour paused" (a banner);
  - the pack offer (on the dock).
- Need: one inventory table (surface → system / content / OS) before M2 step 7.

**Accessibility**
- `:focus-visible` appears in 11 of 115 CSS files, so there is no focus ring token or component.
- The dark "Guide" label is 1.6-2.1:1 (`_4.12:539`).
- Alt text covers 5 of 25 images; 3 captions are missing (content).
- Stamps have no names for screen readers (`_4.12:831`).
- No screen-reader pass; only a guidance stand-in (`guidance/editor.js:281`).
- Touch-target and size tokens are awaiting approval (DS §1 "Sizes").
- Text XL, Reduce Motion, Calm ✓.

**Words in one language**
- UI words: 1605 rows, 0 with an empty PT; 2 have PT = EN by design (`ag_note_offline`, `cap_credit`).
- Content cells: "⚠ 128 empty" (M2 §2.1), mostly PT and audience cells.
- Voices: Ryan · Duarte are full; Sonia · Raquel cover 1504 of 2732 lines.
- Internal ids are still `classic` / `length` (they leak into Unity names if ported as is).

**Stand-ins still in place**
- Content, to replace: the palace's arch model (`core/media.js:65-73`); the long wall of copies (`world/long-wall.js`); 2 caption anchors (`world/caption-anchors.js`); the Wikidata demo spots; draft media (66 in `core/media.js`); the Lab's wall photos (`core/media.js:77-80`).
- Lab only, Unity part named: front camera (`screen/capture.js:140`), share sheet, clip preview (`screen/clip.js:19`), keyboard and mic (`phone/lab-keyboard.js`, `lab-mic.js`), outbox as network (`feedback/feedback.js:35`), camera request (`guidance/present.js:422-434`), preview-bar language, motion, network, No AR (`phone/preview-bar.js:7-28`).

## 3 · Finish list before each Unity block (Lab rounds of 2-4 h)

**Before M2 (Services, app shell, design system step 0)**
- Round A (about 3 h):
  1. Close the running round: notices, pointers, On tap, test10x/10y (M, in flight).
  2. Mini player's place: a print, rows in 1.3 (S).
  3. System vs content: one table; every app-state surface on the dock (M).
  4. Flip about 14 M2 index rows to decided; 5.2 rows to M3/M4; Device tier Unity-only (S, architect).
- Round B (about 4 h):
  5. Shared enter/exit presets in `components/`; replace about 31 local keyframes; a kit page per family (L).
  6. A focus-ring token and component; the Guide label contrast (S).
  7. Approval sheet: 20 awaiting tokens, Fredoka, the icon set (S).
  8. Prints: every component × 4 looks × states, the parity target (M).
- Round C (about 2 h):
  9. Ids `classic` → `normal`, `length` → `depth`, or the mapping in the PORT_MAP (S).
  10. Refresh `_4.12`: the closed lacunas, with prints (S).

**Before M3 (Wall)**
- Round D (about 3-4 h):
  11. Design the 4 visible `later` rows: Label look, Tag looks, Readiness, a region's media fill (M).
  12. The 7 author-only rows: Unity-only, or one row each (S).
  13. Condition badge default in every look (S).
  14. Prints of standing spots and On tap for the OK (S).

**Before Time**
- Round E (about 2 h):
  15. Names: DayAxis, TimeLoupeSettings (S).
  16. The quake scene vs today's images (S).
  17. Postmark, Era filter, A day in 1700: design or defer (M).

**Before Guide**
- Round F (about 3-4 h):
  18. ✦ menu groups: Play ›, Through time ›, Watch › (M).
  19. Coach mark, portrait and Mascot peek, seasonal looks, the tour end's questions: design or defer (M).

**Before Stories**
- Round G (about 3 h):
  20. Prints of beat and journey-stop editing (S).
  21. Names (S).
  22. A moment that starts on a date; a panel's caption (M).
  23. Stories kit (M, architect, in parallel).

**Before Routes and Find**
- Round H (about 3 h):
  24. Names (S).
  25. "Written routes" marked backlog (S).
  26. Minimap size and voice indicator rows (M).
  27. Routes/Find kit (M, in parallel).

**Before Games**
- Round I (about 2 h):
  28. One WallQuestion (S).
  29. Guess the year and Which came first? in Explore › Games (S).
  30. The games-along-a-route home (S).
  31. M9+ rows marked after the pilot (S).

**Before Album and Feedback**
- Round J (about 2 h):
  32. Names: MedalRule, StampRule (S).
  33. Stamp names for screen readers (S).
  34. The error service decision recorded (S).

**Before Map**
- Round K (about 3 h):
  35. Map component: static textures, pins drawn by code, a print in 4 looks (M).
  36. The 3D-city decision recorded (S).
  37. Geo kit (M).

**Before Shared play**
- Round L (about 3 h):
  38. The big screen look, redone (M).
  39. Hunt finds in the session messages (M).
  40. The moment-shared row (S).

**Editor (any time, before M3)**
- Round M (about 2 h):
  41. Sync `tree.js` TODO lines with the index's `labTodos` (M).
  42. The NO EFFECT decision recorded (S).
  43. The wall picker row (S).

## 4 · Decisions for the developer 

1. **Bulk OK of the work built after the sheet** (standing spots, beat and journey editing, card ✦, Learn more, condition pins)? **Rec:** one print page; refresh `_4.12`.
2. **The ✦ menu, up to 21 rows in Fun:** (A) one list; (B) groups; (C) the top N. **Rec:** B.
3. **Shared enter/exit presets** (Rise · Pop · Fade + exit Fade) replacing about 31 local keyframes? **Rec:** yes, the card's values.
4. **System vs content:** every app-state surface on the system dock, the OS's own dialogs kept native? **Rec:** yes; one inventory table.
5. **The 11 M3 wall rows not designed:** a Lab round for all, or only for the visible ones? **Rec:** design the 4 visible ones in the Lab; mark the 7 author-only ones "build as written" in Unity.
6. **Mini player's place:** **Rec:** (a) the guide Mini's slot over the action bar.
7. **Playful icons for the pilot:** **Rec:** (a) the shared line set; Playful's "Icon set" design cell comes later.
8. **NO EFFECT rows (997):** **Rec:** A, the Unity backlog. Each block declares its own rows' behaviour.
9. **The error service:** **Rec:** Sentry with EU data, behind the metrics consent.
10. **The map engine and the 3D city:** **Rec:** static textures for the map (A) and our own LiDAR mesh for the 3D city (A). Write the Geo kit after.
