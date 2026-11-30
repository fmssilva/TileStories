# The Unity test plan: efficient tiers, one owner per check (2026-11-30)

Read only: `.clinerules/40-testing.md`, `_Test_Suite_1.md`, `_Test_Suite_2.md`, `TileStories/TestEvidence/Harness/*.csv`, the Unity tests
under `Assets/Framework/Tests` and `Assets/Apps/LivingRoom/Tests`, and from the Lab: `lab_src/README.md` "Levels", `tests/README.md`, `run_tests.js`,
`tests_baseline.json`, `PROTOTYPE_STRUCTURE.md`'s test column, a sample of `tests/test*.js`, `src/*/*-scenes.js`, and the P10.13 full
tier report (`scratchpad/p1013/full/`). Every number below comes from those files. Anything I derived rather than read is marked (inferred).

**In short**
- The Lab's 7.5 h full tier spent most of its time waiting, and very little of it checking. 149 browser files hold 87 % of the checks and
  all of the time: **5.6 s per check**. The 39 Node files hold 623 checks in about 0 s. Tours, offers and scenes also run on the real clock.
- Most of the repetition comes from files written **per round instead of per behaviour**. Each round re-checked the shared surfaces
  (the ✦ menu, contrast, light / dark, the Editor rows, NO DEMO), so one change to a shared thing turned many files red.
  Of the 75 red files, **8 were real bugs, and all 8 sat at a seam between two domains**. The other 67 were stale expectations.
- Unity already has the right skeleton: the BLOCK / CORE / FULL tiers, CardSmoke, `ReferenceCard`, `group_names`, and the scope rule.
  Its main cost is the **wall scene loaded once per test** (2.6-4.5 s × ~700 tests, up to ~25 min of the 76-82 min FULL). That fix (F9) was
  never done.
- The plan has seven layers, and each kind of check has exactly one owner:
  - L0: contracts;
  - L1: pure Rules (EditMode, from the Lab's Node tests);
  - L2: seams (EditMode, no scene);
  - L3: Phase A galleries (looks);
  - L4: scene flows (from the Lab's console scenes);
  - L5: the Editor walk;
  - L6 / L7: visual evidence and devices. These are kept out of the timed tiers.
- The tiers:
  - **feature**: at most 10 min;
  - **core**: at most 15 min (full EditMode plus about 25 PlayMode tests: 11 domain smokes and 10 seams);
  - **full**: at most 60 min of PlayMode as the target (90 min hard cap, as today).
  
  Mutations move out of the timed runs: each new test is shown red once when it is written, and Stryker.NET runs on the Rules outside Unity (needs a spike).

---

## 1 · Diagnosis: where the time and the repetition come from

### 1.1 The Lab's last full tier (P10.13, 2026-11-29, `p1013/full/progress.log`)

| Phase | Time | What |
|---|---|---|
| build | 1 min | `python build.py` |
| self-test (`runtest8.ps1`, four walks) | **19 min** | ok=4612, behaviour=5156, bad=1076 (all NO EFFECT). The Words tab alone took 7.6 min and 1.3 GB |
| `run_tests.js` (184 files then; 188 in the baseline) | **294 min** | 3,455 checks passing, 202 failing in 75 files, 6 crashed |
| mutations (`MUTATE=1`, the 104 changed files) | **136 min** | each mutation re-runs its whole file. Stopped by `STOP_MUTATIONS` after 104 files |
| **total** | **7.5 h** | 11:20-18:50 |

### 1.2 Where the time goes (`tests_baseline.json`, 188 files)
- **Browser against Node.** There are 149 browser files with 3,165 checks taking 17,664 s, which is **5.6 s per check**. There are 39 Node files with 623 checks taking about 0 s.
  - The time is the browser, the page and the clock, not the asserts.
  - Nine browser files embed pure-rule sections that already run "on a fake clock" (`test9e`, `9f`, `9g`, `9h`, `9i`, `9ja`, `9l`, `12q`, `15f`).
    These could be Node, and in Unity they become EditMode.
- **It is concentrated.**
  - The top 20 files take 98 min (33 %), and the top 40 take 159 min (54 %).
  - **Series 9 (the guide and the guidance) alone is 39 files, 119 min (40 %), 1,260 checks.**
  - `test11t` takes 474 s, `test12j` 400 s, `test11b` 362 s and `test12q` 343 s.
- **The real clock.**
  - The tests contain 348 literal `waitForTimeout` calls, about 255 s of fixed sleeps in 154 files.
  - The console scenes contain 289 `twUntil` waits with caps that add up to 52 min.
  - Checks such as "no offer after 16 s on the palace", "the ambient offer after about 6 s", "the palace held 12 s offers S1" and "4 min later S2" wait for real.
  - Tours play at the voice's speed.
- **A fixed cost per file.**
  - Every browser file launches Edge with SwiftShader and loads the page: the `LAB` global, then an 800 ms settle, then the Editor redraw.
    That is about 8-10 s × 149 files ≈ 20-25 min per full run (inferred from `pw.js` and the file heads).
  - `test9s` launches Edge 7 times.
- **Files split to stay under 300 s** (each split repeats the launch and the set-up; the total does not shrink):
  - `9s` / `9sc` / `9sd`
  - `9sf` / `9sg`
  - `9da` / `9dd`
  - `9db` / `9dc`
  - `9ja` / `9jb`
  - `9u` / `9ub`
  - `12j` / `12jb`
  - `12q` / `12r`
  - The extreme case: `9sf` + `9sg` spend **524 s on 4 checks** ("Azu 0 px over the words", six repeats split three and three).

### 1.3 Where the repetition comes from
- **Files are named by round, not by behaviour.** `test9f` is "guidance round 2" and `test11t` is "merge round P3.5b7". Each round's file re-asserts the
  whole surface its feature touched. The fan-out of modules to test files (`PROTOTYPE_STRUCTURE.md`) shows it:

| Module | Test files that check it |
|---|---|
| `guidance/catalog` | 18 |
| `guidance/editor` | 17 |
| `guidance/present` | 16 |
| `world/guide-button` (the ✦) | 15 |
| `guidance/scenes` | 15 |
| `guidance/scheduler` | 14 |
| `guide/tour` | 11 |
| `phone/settings` | 10 |

  The 6 guidance modules are tested by 22 files, while 31 modules have no file at all.
- **The same cross-cutting checks are made in many files** (files that match a pattern, via grep):

| Check | Files |
|---|---|
| contrast (`4.5:1` / `7:1`) | 32 |
| light and dark | 70 |
| 44 px hit areas | 29 |
| Undo | 56 |
| a row's demo | 74 |

  - The bubble's look ("2 lines, 7:1, 0 px over words, light, dark and Portuguese") is measured in `9e`, `9f`, `9h` and the `9s` family.
- **The Editor walk is made twice.**
  - The self-test presses every row (19 min).
  - `9db`, `9dc`, `9jb` and `9n` press the rows again by real clicks: **753 s for 50 checks**.
  - NO DEMO alone has four owners: the self-test, `9n`, `9db` and `9ea`.
- **Option matrices run in several places:**
  - `11l`: 48 combinations, signed as the base;
  - `11s` / `11t`: 6 combinations "as at HEAD";
  - `14v-y`: the 16 × 14 matrix, which includes the four looks that the theme files `10h` / `10u` / `11c` / `12j` already own.

### 1.4 Why the reds cost so much (`_4.11` §8.12)
75 red files were sorted by hand. Only **8 were real bugs (bin a), and every one was a cross-domain seam**:

| Seam | Lab test | Red file(s) |
|---|---|---|
| the ✦ menu × the wall's moments | `9da` / `9h` / `9m` / `9dd` / `9s` | the menu files |
| My list's order × the finale's spot | `fs_ask`, `fs_go` | `13v` / `13t` |
| the time sweep × the map's offer at Today | `geo_time` | `14i` |
| a story route × the second phone | the matrix pass | — |

The other 67 were bin c (my reading of the table, inferred):

| Cause | Files | Examples |
|---|---|---|
| **The content changed** (counts, words, minutes, voice coverage) | ~20 | `10f` "26 files", `9ea` "132 before, 134 now", `13x` "eleven medals", `13o` / `13p` minutes, `9q` "said 2 times", `9t` / `9u` minutes, `10m` / `10n` / `10p` coverage |
| **"Same as HEAD" snapshots** that outlived their migration | 5 (31 failing checks) | `11l`, `11p`, `11r`, `11s`, `11t` |
| **Behaviour changed by a later round; the old round's file still asserts the old way** | ~20 | `12v`, `12x`, `12z`, `13b`, `13d`, `13y`, `11x`, `9da`'s wall menu |
| **Crashes from a click outside the viewport** | 4 | `8s`, `9ja`, `11q`, `12x` |

**The baseline itself is red.** It has 62 red files and 176 failing checks, and `run_tests.js` does not diff against it, so a new red can hide among the old ones.

### 1.5 Unity today
- **The counts.** There are 339 test `.cs` files:
  - **EditMode:** `Framework/Tests/Editor` holds 222 files and about 1,824 test methods plus 99 `TestCase` rows. That gives **2,218 tests in 4.4 min**
    (216 fixtures, `fixture_times.csv`). The half without the Live assembly takes about 2.0-3.0 min.
  - **PlayMode:** `Framework/Tests/Runtime` holds 113 files and 648 methods. That gives **1,339 tests in 82.1 min** (`pm_after.csv`).
    The latest FULL per `40-testing.md` is 1,155 tests in 76 min.
  - **LivingRoom:** 4 files, 33 methods.
- **CORE is 12.2 min**: 175 PlayMode tests in 12.0 min plus 120 EditMode tests in 14 s. All of it is card, marker and search: the domains that exist.
- **The slow parts:**
  - **The scene is loaded per test.** `SearchSceneFixture.SetUp` loads `LivingRoomScene` (26 POIs) in `[UnitySetUp]` and settles for 0.8 s.
    That costs at least 2.6-4.5 s per test × about 700 wall-scene tests. It is up to about 25 min of FULL (`_Test_Suite_2` §3.5).
    F9, "the wall scene once per fixture", was never built.
  - **The galleries.** `CardGalleryTests` takes 573 s and `CardNavGalleryTests` 404 s: 16 min, 20 % of FULL. A case's cost is mostly the load and the render,
    so cutting cases saved only 2.4 min (`_Test_Suite_1` §5).
  - **Rendered option matrices and real-drag walks:**
    - Hero `EveryWordOfTheHero`: 32 × 4.6 s;
    - NavBar `RealDragsToEachGroupInTurn`: 224 s;
    - Locate `EveryStyleAndColour`: 128 s;
    - BrightPage's ground: 86 s.
- **What is already good:**
  - The fixed waits are few: 52 of them, about 40 s in total. Tests wait on conditions (`UntilStill`).
  - The scope rule ("another component's matrix lives only in its fixture") removed real duplicates in F6: the sticky matrix ×4, the footer ×3, `under_title` ×3.
  - `ReferenceCard` ended hard-coded block keys.
  - CardSmoke is a 1.4 min tripwire.
  - The Live assembly takes the Play Mode-entering fixtures out of every block.
- **The risk is a 1:1 port.** At the Unity floor of 2.6-4.5 s per scene test, porting the Lab's 3,165 browser checks as roughly 1,600 scene tests would add about
  70-120 min to FULL (inferred). FULL would pass 3 h, the same mistake the Lab made.

---

## 2 · The Unity test architecture

### 2.1 The layers

| Layer | Where | What it owns | Cost | Source in the Lab |
|---|---|---|---|---|
| **L0 Contracts** | EditMode, `Tests/Editor/Contracts/` | Static truths over code and data. Every token resolves; no literal colour; contrast of every token pair (pure WCAG arithmetic); target sizes from the tokens; every registered kind has its view, its Editor rows and its demo; the architecture (nothing below reads above; only `MotionService` decides "reduced"); config round-trip (exists); visitor-state isolation (exists); content validators (rights, budgets, records) | ms | `10g`, `10t`, `10r`'s greps, `11v` effects check, `12b` / `12s` records, `10x` parity, the reach tables |
| **L1 Rules** | EditMode, `Tests/Editor/<Domain>/Rules/`, one fixture per Rule class | Every decision and number: order, pacing, scheduling, timing, migrations (frozen old-config fixtures), word choice by key | ms | the 39 Node files + the pure sections of `9e` / `9f` / `9g` / `9i` / `9l` / `12q` / `15f` |
| **L2 Seams** | EditMode, `Tests/Editor/Seams/`, no scene | Two or more real runners or services wired as `WallSession` wires them, with a `ManualClock` and fake audio. Owns "A's output is consumed by B" (`40-testing` 4.2.1) | 10-200 ms | `9c` voice order, `9da` pause / stop / continue, `9w` ask during a game, the 8 bin-a seams |
| **L3 Phase A galleries** | PlayMode, `Assets/Dev/<Domain>Gallery/`, **scene loaded once per fixture** | Every look × content × mode × text size of a view, and the measured-as-seen UI rules (contrast over pictures, 44 px, inside the safe area, no overlap, no clipping, 0 px over the told words), each once per entry | ~1 s / case | `9s` / `9sb-sd` / `9v` (guide surfaces), `8h`, `11b-d`, `12j` matrix, `10v` / `10w` components |
| **L4 Scene flows** | PlayMode, `Tests/Runtime/<Domain>/`, LivingRoom **loaded once per fixture**, reset between tests, `ManualClock` | One test per Lab console scene: real input from the visitor's own control, start → runs → ends with nothing left behind, at the **shipped default**. Plus each domain's smoke | 1-4 s / test (inferred) | the ~140 scenes of the 18 `*-scenes.js` files, `14v-y` (matrix) |
| **L5 Editor** | EditMode, `Tests/Editor/POIEditor/` (+ `Live/`) | The tree's parity with `EDITOR_INDEX.md`; **one reflection walk over every row** (writes its path, one Undo step, has a demo or a behaviour declaration, survives save and load: the self-test's job); one real-click test per **row kind** (kit widget), never per row; the live push (the Live assembly) | the walk ~10-30 s; Live ~2 min | the self-test, `9n`, `9r`, `9y`, `10x`, `10y`, `11m` / `11n` / `11q` / `11u`, every round file's `[editor]` section |
| **L6 Visual evidence** | Editor tool → `TestEvidence/<Domain>/sheets/` | Capture sheets (a gallery's grid; the Game view at 390 × 844, light and dark) and the Tier 1 numbered checklist. **Not a test and not in a tier**: it is taken at the look step and at domain close-out | — | `tools/review/state_shots.py`, `section_shots.py` |
| **L7 Devices** | build + human (`40-testing` 4.1 Tier B-D, 4.6) | XR Simulation (session lifecycle, ~3 tests, FULL only); device smoke (Tier C: the dev scenario panel's smoke list on the phone, the perf budget); field (Tier D, the museum) | minutes-hours | `_4.11` §10 spikes 1-4 |

**One list drives two uses (40-testing 4.4, extended to flows).**
- Each L4 flow is a `DevScenario` (data plus C# steps) in `Assets/Dev/Scenarios/<Domain>/`.
- A dev panel in Play Mode runs it by hand. This is the Lab's "Ask Azu console": the developer presses it.
- `ScenarioTests` runs the same list through `TestCaseSource`.
- The two can never drift apart.

### 2.2 One owner per check: the rule table

| Kind of check | Its one owner | Never also in |
|---|---|---|
| A number, order, pick or timing (pace, notches, route order, the wake's 1.2 s, minutes) | L1 | L3 / L4: they read the Rule's result and assert only that it reached the screen |
| A config migration | L1, frozen old JSON → frozen expected | never "same as HEAD" |
| Contrast of two theme colours | L0 (pairs) | L3 measures only **as seen over pictures and glass**, once per gallery entry |
| A size, padding, corner or font in a token | L0 | no PlayMode re-measure of a token |
| 44 px, inside the phone, overlap, clipping | L3 (per look, per text size) | L4 flows never re-measure them |
| Light / dark, Premium / Playful, text M / L, EN / PT | L3 (the look axes) | L4 runs the shipped default only. The matrix keeps only the axes that change **code paths** (§3.3) |
| A row's path, Undo, demo, save / load | L5 walk | never in a domain's flow test |
| "X starts from its control, runs, ends clean" | L4 (one scenario) | — |
| A's output consumed by B | L2 if no real input is needed; otherwise one L4 seam scenario | — |
| A content count, minute or coverage % | **no test**: the Editor's readiness report (⚠ and a count) | — |
| "Does it look right" | L6 checklist | — |

- **A test asserts only its own layer's thing.** A flow test that needs a number asks the Rule for it (`RoutePlanner.Order(...)`) and compares the screen with it. It never re-types the number.
- **The helpers are shared, never copied:**
  - the UI rules as one static class used by L3 (`UiChecks.InsidePhone / HitArea / ContrastAsSeen / NothingOverlaps / NoClip`, inferred names);
  - the input as `CardTestInput` (exists);
  - the clock as `ManualClock`.

### 2.3 The shared ground to build first (one block, before any domain port)
1. **`IVisitClock` / `ManualClock`.** Every runner (guide, scheduler, routes, offers, stories, games) reads time through one clock service.
   Tests advance it. A "16 s hold" then takes 0 s of real time.
   - This follows `40-testing` 4.2.4b point 5, "time is the test's".
   - It is the Lab's biggest cost, fixed at the root.
2. **The scene once per fixture (F9).**
   - `SearchSceneFixture` loads `LivingRoomScene` in a guarded `[UnitySetUp]`. It resets these between tests:
     - `SelectionEventBus`;
     - the card;
     - the visitor state (`IsolatedVisitorState`);
     - the clock;
     - the zoom;
     - each new domain's runner state, through one `ISessionReset` every runner implements (inferred design).
   - The galleries do the same.
   - Measure one fixture before and after (`TestRunRecorder`). The expected saving is up to ~25 min of FULL plus 5-8 min of galleries.
3. **`ReferenceWall`**: `ReferenceCard` widened to the new domains' fixtures by role (§4).
4. **`DevScenario` plus `ScenarioTests`**: the one list behind both the dev panel and the tests (§2.1).
5. **`DomainSmoke`**: the CardSmoke category generalised. There is one cheapest test per domain and per card component.

### 2.4 The tree (Option A structure, `_4.11` §6)
```
Assets/Framework/Tests/
  Editor/                          TileStories.Editor.Tests (EditMode half)
    Contracts/                     L0 (+ the existing ThemePipeline, UssVariableChain, ConfigRoundTrip, VisitorStateIsolation)
    Seams/                         L2
    POIEditor/                     L5 (EditorIndexParityTests, RowContractWalkTests, one *KindTests per kit widget)
    <Domain>/Rules/                L1, one fixture per Rule: Time/, Geo/, Guide/, Routes/, Find/, Suggest/, Stories/, Games/, Album/, Feedback/, Session/
    Live/                          TileStories.Editor.Tests.Live (exists: enters Play Mode)
  Runtime/                         TileStories.Tests (PlayMode)
    Harness/                       SearchSceneFixture (scene once), CardTestInput, UiChecks, ManualClock, ReferenceCard, ReferenceWall
    <Domain>/                      L4 ScenarioTests by domain + L3 *GalleryTests
Assets/Dev/<Domain>Gallery/        L3 scenes + definitions (exists for card, markers, clusters, orientation)
Assets/Dev/Scenarios/<Domain>/     DevScenario lists (L4 + the dev panel)
Assets/Apps/LivingRoom/Tests/      the dev wall's own app tests (exists)
Assets/Apps/Panorama/Tests/        the museum wall's content validator + smoke (later, §4)
```
- **The naming rule.** A file is named by its component or flow (`RoutePlannerTests`, `GuideSurfaceGalleryTests`, `RouteScenarioTests`), never by
  round or call.
- **The split rule.** A file is split by behaviour, never by time.

---

## 3 · The tiers

### 3.1 The feature tier (the BLOCK tier): every block, **at most 10 min**

| Step | What | Budget |
|---|---|---|
| 1 | compile clean (`refresh_unity`, zero `error CS`) | ~1 min |
| 2 | the EditMode half (`assembly_names` without Live). It holds every L0 / L1 / L2 / L5-walk test of every domain. About 1,000 new Rules tests at ms each add less than 30 s (inferred) | ≤ 3.5 min |
| 3 | the block's own PlayMode selection: its domain's L4 scenario fixture and L3 gallery cases, in one `test_names` / `group_names` run (`_Test_Suite_2` §3.2 pattern, a row per component, kept current) | ≤ 4 min |
| 4 | `category_names: ["DomainSmoke"]` in a run of its own: one cheapest test per domain and card component (today's CardSmoke, 22 tests, 1.4 min, plus ~11) | ≤ 2 min |

- **A block whose files are on SHARED GROUND** (`40-testing` 4.2's list, plus `IVisitClock`, `ISessionReset`, `ReferenceWall`, `DevScenario`, the offer
  arbiter, `ScopeRule`) closes on its feature tier, and the core run is pulled forward. This is the Lab's rule, already the Unity one.
- **A block touching an Editor row's live push** runs the full EditMode suite (as today).
- **The look comes first** (40-testing 4.5): capture → fix → only then write the L3 cases. L6 is outside the budget.

### 3.2 The core tier: every 4-5 blocks and at the end of a shared-ground block, **at most 15 min**, in the background
**Core = the full EditMode suite (≤ 5 min, Live included) plus `category_names: ["Core"]` in PlayMode (≤ 10 min).**
- The full EditMode suite replaces today's EditMode Core category: it is cheaper to run all of it than to curate it, and it is where all the L0 / L1 / L2 / L5 tests live.
- **The PlayMode Core holds only seams and smoke, at the shipped default.**

**A. The domain smokes** (one each, the cheapest test of the critical path, ~5-15 s each after F9):

| # | Domain | The test (a `DevScenario` unless it exists) |
|---|---|---|
| 1 | Wall | a real marker tap opens the card for that POI (exists: `PoiCardSceneTests.ARealMarkerTap_OpensTheCard_ForThatPoi`) |
| 2 | Card | **trim today's ~20 Core card tests to 4**: open / close (X); drag up to Half then Full; the block page's Back; the Navigation Bar's real tap jump. The rest go to the card components' feature tier (the card is mature) |
| 3 | Search | a typed query plus a marker tap (exists: `SearchSceneTests`) |
| 4 | Time | a real drag on the time control: `TimeState` moves and the wall's look follows |
| 5 | Map | Today → the map layer drawn at the georeferenced spot |
| 6 | Guide | the tour from the card's ✦: the first step speaks (fake audio), its words light, the scroll lands; Stop → the one "Continue the tour" offer |
| 7 | Routes | the wall tour from Explore › Tours: a stop, its card and back, the link, the end with nothing left |
| 8 | Stories | a story from the shelf: its first beat plays and it ends clean |
| 9 | Play | the hunt: a find, then the medal in the album |
| 10 | Album / end | What next? after a tour's end: the keepsakes, the postcard opens |
| 11 | Feedback | consent Yes → an event with its fields; No → none |

**B. The seams.** Each is one test, an L2 where possible. Each comes from a real Lab red or a domain arrow of `_4.11` §1.

| # | Seam | Layer | Why it is here |
|---|---|---|---|
| S1 | Language: one switch to PT reaches the card's words, the guide's line, a route stop's name and the voice source | L2 + 1 word read on L4 #6 | services × every domain |
| S2 | Motion: Calm / Reduce Motion reaches Wall Life, the guide's walk, the time glide and the story acts (every registered mover asks `MotionService`) | L2 (registry walk) | `10r`'s red: modules deciding "reduced" alone |
| S3 | Scope: one cell (audience × visit length) changes the card's shown blocks, the guide's pace and the route's length | L2 | the scope merge (`11k` / `11l`) |
| S4 | Time × map × card: the years moved → the card's time chip and the map's offer at Today | L2 | **bin a: `geo_time`** |
| S5 | The ✦ menu is composed from its providers (guide, moments, routes, Ask) on the card and on the wall | L4 (real taps) | **bin a: `9da` / `9h` / `9m` / `9dd` / `9s`** |
| S6 | My list's shown order = Go's walked order | L2 (`RoutePlanner` × `VisitorRoute` × `RouteRunner`) | **bin a: `fs_ask`, `fs_go`** |
| S7 | A story route plays as a route (the beats at its stops, its state published for a second phone) | L2 | **bin a: the matrix's S5** |
| S8 | One offer at a time: the story offer, the ambient offer and a suggestion through one arbiter | L1 rule + L2 | its priority changed three times (`13b` / `13d` / `13y` stale reds) |
| S9 | Resume: a stopped tour or route continues at its step after a restart (saved place × `RouteResume` × `DeviceStateStore`) | L2 | `9u` / `9ub` |
| S10 | Ask during a game pauses its clock and Back resumes it | L2 | `9w` |
| S11 | Several phones: the time and the route state to a second session (later, with the networking block) | L2 (loopback, inferred) | the matrix's two-phone column |

- **The budget:**
  - 11 smokes × ~10 s ≈ 2 min;
  - card 4 + S5 ≈ 1 min;
  - the existing marker / LOD / orientation Core classes ≈ 3-4 min after F9 (inferred).
  
  **The PlayMode Core stays at or under 10 min while the domains grow from 4 to 13.**
- **The rule.** A test enters Core only as a domain smoke or a seam. Everything else is its domain's feature tier.

### 3.3 The full tier: every 12-15 blocks, before a domain close-out, a device session or a build. **At most 60 min of PlayMode** (target; 90 min cap)
- **The contents:**
  - full EditMode;
  - full PlayMode: every L3 and L4 fixture, the XR Simulation trio;
  - **the matrix** (the Lab's §7) as one parameterised `MatrixScenarioTests`.
- **The matrix** runs on the 16 rows × only the axes that change code paths:
  - Fun;
  - Quick;
  - Calm;
  - Reduce Motion;
  - Text L;
  - a detour and back;
  - time moved;
  - two phones (later).
  
  The four looks are dropped: the galleries own them. That is 8 columns instead of 14, and each cell asserts only "started, ran, ended clean, no error".
- **The arithmetic (inferred):**

| Step | Minutes |
|---|---|
| today | 76-82 |
| − F9 scene once | ~25 |
| − galleries once per fixture | 5-8 |
| − F5's slow proofs | ~7 |
| + ~140 new scenarios at ~2 s | ~5 |
| + ~15 new galleries | 10-15 |
| + the matrix (~120 cells × ~3 s) | ~6 |
| **result** | **≈ 60-70** |

  If it is over 60, the next cut is the oldest rendered option matrices (`_Test_Suite_2` §3.5).
- **Where it runs.** It runs on a `git worktree` copy while the next block does its Unity-free parts. **Never at the same time as a Lab heavy run**: the PC froze twice.
- **A wider tier confirms, never discovers.** A red found in full is fixed in the block then running. It is never added to a red baseline.

### 3.4 Mutations without blowing up the time
The Lab spent 136 min re-running 104 whole files. In Unity, mutations move out of the timed tiers:
1. **Red first, once, at authoring.** A new test is run against a planted break before the fix, or with the fix reverted. Its red line goes into the block's
   evidence, and it is never run again as a mutation. This proves that the test can fail, which is the real purpose of a mutation.
2. **Stryker.NET on the Rules, outside Unity (needs a spike).**
   - If each domain's `Rules/` is an asmdef with `noEngineReferences: true`, its tests also build with `dotnet test`, and Stryker.NET runs on them with
     `--since:<last full commit>`.
   - It runs in the background, with no Editor, so it never competes for the one Unity job.
   - Budget ≤ 30 min, in the full tier only. It reports surviving mutants as a list, not as reds.
   - (Inferred feasibility: the Rules must avoid `UnityEngine` types; `Mathf` / `Vector2` become `System.Math` / `System.Numerics` or own small structs.)
3. **The scene and gallery tests are never mutated in a tier.** Their logic's owner is L1. At domain close-out, 3-5 hand mutants of the domain's runner
   are run against its feature tier: a sampled audit that catches tests which prove nothing.

### 3.5 Keeping each file short
- **One fixture is one component or one flow.** The budgets are ≤ 25 tests and ≤ 60 s in PlayMode, ≤ 5 s in EditMode.
- **`TestRunRecorder`'s `fixture_times.csv` flags a fixture over its budget** in the full report. It is then split by behaviour or its slow proof is replaced
  (`_Test_Suite_2` §3.5 pattern), never split by repeats.
- **A fixture is never split to stay under a time cap.** If a file needs splitting for time, it is testing at the wrong layer.
- **Sizes are bounded by layer:**
  - one `[TestCaseSource]` over a definitions list replaces N copied tests;
  - no file both renders a look matrix and walks a flow;
  - no `[editor]` section inside a flow test.
- **No real-time waits.** Use `ManualClock`, `UntilStill` and frame counts. The 52 existing fixed waits are retired as their fixtures are touched.

---

## 4 · Fixtures: tests that do not break when content changes

- **The LivingRoom is the dev fixture wall.**
  - Keep it small and real (26 POIs; the golden card `painting` with every kind once).
  - Give it the **minimum content each new domain needs**:
    - one tour;
    - one story with beats (one of each beat kind);
    - one wall tour route and one topic route;
    - one game per kind;
    - the time axes (the years and the day);
    - a georeference stub;
    - the album's medals;
    - one feedback experiment.
- **`ReferenceWall`** (a widened `ReferenceCard`) returns each item **by role**, read from the shipped config:
  - `ReferenceWall.Tour`;
  - `.StoryWithBeats`;
  - `.TopicRoute`;
  - `.Game(kind)`;
  - `.TimeAxis(years|day)`;
  - `.FinalePlace`;
  - `.EmptyPoint`.
  
  Its own EditMode test asserts that every role resolves and that every registered kind (beat, game, effect, block) appears exactly once. A new kind is then
  caught the day it is registered.
- **Rules tests own synthetic fixtures** written in the test, such as the Lab's `test13a` "worked example B" (8 stops on a 22.5 m wall). They never read the shipped wall.
  A change of content cannot turn them red.
- **Galleries use definitions lists** (short, long, partial, missing) and never wall content. This is already the rule.
- **The expected values come from their source:**
  - a minute from `VisitTimeRule` over the fixture;
  - a word from the words table by key;
  - a count from the registry or the config;
  - a clip's length from the clip asset.
  
  Never typed (`40-testing` 4.2.4b point 2, extended to the new domains).
- **Banned in tests:**
  - "same as HEAD" snapshots. They are allowed only inside one refactor block, carrying the number of the block that deletes them;
  - content counts ("eleven medals", "26 files", "132 rows");
  - minutes or coverage computed from the real wall's content;
  - a wall-choice `Assume` (`_Test_Suite_1` §4: it hides a test).
- **The content's own numbers are the Editor's readiness report, not tests:**
  - voice coverage ("Sonia · Raquel 1,504 of 2,732 lines");
  - the visit's minutes;
  - empty scope cells;
  - NO EFFECT rows.
  
  This is the `_4.12` Editor sheet's "Ready for visitors" idea. A content validator (L0) checks only **rules** (every record has rights and a credit; a
  prototype-only record is refused in a build; a wall stays within its effects budget). It runs on each wall's config.
- **The Panorama later:**
  - Its own `Apps/Panorama/Tests/` assemblies hold its content validator (EditMode, the same L0 validators on its config) and one Panorama smoke
    (PlayMode: its scene loads, and the 11 domain smokes run by `ReferenceWall`-style roles over its config). These run in its feature and full tiers only.
  - **Framework tests never load the Panorama.** Content that changes weekly never reddens the framework.
- **The voice and the media.**
  - Tests use `ManualAudio` / `ManualVideoOutput` (they exist) and fake clips with fixed lengths.
  - The real clips appear in one test each (`PoiCardRealAudioTests`, `PoiCardRealVideoTests`), as today.

---

## 5 · Which Lab tests to port, drop or merge (by domain, family level)

The Lab's numbers are its files and seconds in `tests_baseline.json`. "Port L1" means the checks become EditMode Rules tests. "L4" means one
`DevScenario` per console scene.

| Domain | Lab families (files, ~time) | Port | Merge | Drop |
|---|---|---|---|---|
| **Services**: voice, language, motion, profile and scope, theme, components | Node `10g`, `10i`, `10l`, `10o`, `10r`, `10t`, `11k`; browser `8r`, `9a`, `9c`, `10h`, `10j`, `10k`, `10m`, `10n`, `10p`, `10q`, `10s`, `10u`, `10v`, `10w`, `11a`, `11b`, `11c`, `11d`, `11e`, `12i`, `12j`, `12jb` (~52 min) | L1: the voice source order, `LanguageRule`, `MotionRule`, `ScopeRule` (exact cell, fill, clear), `ProfileRule`. L0: the token reach (every value a resolved token, no literal) and token-pair contrast. L2: `VoiceService` (recorded → live → device; pause / seek keep the source; S1, S2, S3). L3: one gallery per component (looks × modes × text size) | the reach files `10u` / `10v` / `11c` / `12j` into ONE L0 `ThemeReachTests` (extends `ThemePipelineTests` / `UssVariableChain`); `11b` / `11c` / `11d` into the component galleries | `11l`, `11p`, `11r`, `11s`, `11t` (HEAD snapshots, ~13 min, 31 reds); the coverage checks of `10m` / `10n` / `10p` (→ the readiness report); `10b` / `10c` (the Lab's state roots and local server) |
| **The wall**: markers, Wall Life, labels, welcome | `8v`, `8s`, `11w`, `11v`, `11x`, `11y`, `13c` (Node), `13d`, `13q` (Node), `13r` (~13 min) | L1: the welcome rules (`13c`); the label placement. L0: the effects check (every look declares Calm / Reduced / a still / a cost; the wall within budget). L3: a Wall Life gallery. L4: `wt_welcome`, the label scenes | the marker checks into the existing marker / LOD / displacement suites | `13q` / `13r` (the long wall and the Lab column are Lab only); `11v`'s "18 kinds" count |
| **Time** | Node `14b`, `14f`, `14h`; browser `14g`, `14o`, `15a`-`15g` (time parts) (~10 min) | L1: `TimeRule`, `TimePlayRule`, the glide, the day's looks. L3: the time control gallery (eras at text M / L). L4: the `time-scenes` and `time-day-scenes` scenarios. Seam S4 | `14o`'s day looks into one gallery | the `[editor]` foldout checks (→ the L5 walk) |
| **The map** | Node `14h`, `14r`; browser `14i`, `14s` (~4 min) | L1: `GeoRule` (the piecewise scale within 2 %, the section blending), `GeoWayRule`. L3: a map layers gallery. L4: `geo_spots`, `geo_shore`, `geo_time`, `geo_way` | — | contrast on the real tiles → spike 4 (L7 Tier D), not a test |
| **The card** | `8f`, `8g`, `8h`, `9n` (card half), `10a`, `10z`, `11z`, `12a`, `12b`, `12c`, `12d`, `12e`, `12h` (~25 min) | Only what Unity lacks: the decided new blocks (the time chip, the Today Map, Learn more, the term popup) as gallery cases plus golden-card Phase B tests | the rest into the existing card suite (it is the Unity base; the Lab's card files re-checked the Lab's copy of it) | the Lab's sheet / grabber mechanics (`8f` → the existing `PoiCardSheetDragSceneTests`) |
| **The guide**: tour, dock, guidance, mascot, Ask Azu | `8i`, `8j`, `8k`, `8n`, `8o`, `8q`, `8t`, `8u`, `8w`, `8x`, `8z`, `9a`-`9z` (45 files), `12k`-`12n` (**~150 min**, half the Lab) | L1: the scheduler on a fake clock (`9e` / `9f` / `9g` parts 1-2, `9i` pace and ratio, `9l`); the tour text (`9t` minutes, intro lines, one fact; `9u` deep parts); the slips matcher (`9q`); the read-along timing (`8i`); the mouth curves (`9b`); attention and idle (`12n`). L2: `GuideRunner` × `VoiceService` × tour scroll (pause, seek ±10 s, Stop → Continue: `9da`, `9z`; S9, S10); the agent with a fake model (`8t`). L3: ONE `GuideSurfaceGallery` (the dock's heights × the panel's looks × modes × the ✦ menu on the card and the wall, the bubbles, What next?) with the `g15lib` rules once per entry. L0: the mascot asset contract (clips, morphs, front arm present). L4: the `guide-scenes` and `tour-scenes` scenarios | `9s` + `9sb` + `9sc` + `9sd` + `9v` + `9dd` (contrast) + the bubble-look parts of `9e` / `9f` / `9h` / `8o` into the gallery; `9sf` + `9sg` into one check (three steps, one repeat: geometry does not change with the mode) | `9db`, `9dc`, `9jb`, `9ea`'s NO DEMO and the row presses (→ L5); `8t_live` / `8u_live` (manual only); `9x`'s coverage (→ readiness) |
| **Routes, search, suggestions** | Node `12u`, `12w`, `12y`, `13a`, `13k`, `13m`, `13o`, `13u`, `13w`; browser `8p`, `12v`, `12x`, `12z`, `13l`, `13n`, `13p`, `13t`, `13v`, `13x`, `13y` (~19 min) | L1: `RoutePlanner` (nearest, wake, story order, kept start), crowd, find, loupe, ask, suggest, and `VisitTimeRule` on the study's **synthetic** wall. L2: S6, S8. L4: `wt_route`, `wt_flex`, `wt_lead`, `wt_rally`, `fs_go`, `fs_ask`, `fs_explore`, `vt_left`, `vt_rank`, `sg_*`, the strip | the search checks into the existing `SearchSceneTests` / `SearchSettingsFieldTests` | `13o` / `13p`'s "on the Lab's data / the real wall" numbers (content: → readiness); `13r` / `13v` (Lab keyboard, Lab mic) |
| **Stories and moments** | Node `13z`, `14j`, `14l`, `14p`; browser `12p`, `12q`, `12r`, `14a`, `14c`, `14k`, `14m`, `14q` (~28 min) | L1: `StoryPlan`, `StoryShelfPlan`, `MomentPlan`, the route stack and themes, the step's world use (`12q [rules]`). L2: S7. L4: `st_shelf`, `st_weave`, `st_offer`, `st_myth`, `st_comic`, `st_card`, the moment scenes; the Timeline acts with a manually stepped `PlayableDirector` | `12q` / `12r` into the stories' scenarios | — |
| **Play** | Node `13e`, `13g`, `13i`, `14t` (part); browser `11h`, `13f`, `13h`, `13j`, `14u` (~9 min) | L1: `GamePlan`, `ZonePlan`, `TimePlayPlan`. L3: the games' surfaces. L4: the `play-scenes` scenarios. Smoke #9 | — | `11h`'s palette-region check (Lab code layout); `13h`'s "the three games first" count |
| **The album and the end** | Node `14d`; browser `14e`, `9v` (part), `9w` (part) (~6 min) | L1: `CapturePlan`. L3: the visit card and postcard gallery. L4: `capture-scenes`. Smoke #10 | `9v`'s panel limits into the guide gallery | — |
| **Several phones** | Node `14t`; the matrix's "two phones" column | L1: `SessionPlan`. L2: S11 (later, with Netcode) | — | the Lab's frames (`phone/shared-play`, the preview bar) |
| **Feedback** | the `feedback-scenes` scenes, `15*` feedback parts | L1: `FeedbackPlan` (consent gates events, the variant stable per visit, SUS and UEQ-S scoring). L4: the feedback scenes. Smoke #11 | — | — |
| **The Editor** | `9n`, `9r`, `9y`, `10x`, `10y`, `11m`, `11n`, `11q`, `11u`, `12f`, `12g` + the `[editor]` section of ~40 round files + the self-test (19 min) | L5: `EditorIndexParityTests` (`10x`); `RowContractWalkTests` (path, one Undo, demo or behaviour, save / load: the self-test and NO DEMO); one real-click test per kit widget kind (`10k`, `11q`); the scope bar's "varies" marks (L1, `11u`); the draw cost as a `MEASURING`-gated measurement | every round file's `[editor]` "holds its rows in order" into the parity test | the per-row real-click presses (`9db`, `9dc`, `9jb`); the counts of rows ("132 before, 134 now") |
| **The Lab only** | `10d`, `10e`, `10f`, `12s` / `12t` (make tool), `13q`, `13r`, `13v`, `14v-y` as written, `selftest_walk.js` | `12b` / `12s`'s rule ("a prototype-only record is refused in a build"; "every record has rights and a credit") → L0 validator + an `IPreprocessBuildWithReport` guard | `14v-y` → `MatrixScenarioTests` (full only, 8 axes) | the router, devices, publish layout, keys, the Lab column, the Lab keyboard / mic |

**The expected volume (inferred):**

| Layer | Lab source | Unity tests | Time |
|---|---|---|---|
| L1 | 623 Node checks + ~400 pure checks in browser files | ~1,000 cases | < 30 s |
| L4 | the ~140 console scenes (117 `AGSCENES` in `src/`) | ~130 scenario tests | ~5 min with scene once and `ManualClock` |
| L3 | the look checks | ~15 new galleries | 10-15 min |
| dropped | — | about 1,000 of the Lab's ~3,650 checks: snapshots, counts, the Lab's own infrastructure, repeated look and Editor checks | — |

---

## 6 · Quick wins for the Lab's remaining work
The Lab is "decided", so only cheap, subtractive changes are worth making. No new Lab infrastructure.
1. **Make the runner diff against the baseline.**
   - Add `run_tests.js --diff`: print only the failing checks not already in `tests_baseline.json` (by file and check name).
   - It is about 20 lines.
   - With 62 known-red files, this is the only way a new red can be seen.
2. **Retire the HEAD snapshots.**
   - `11l`, `11p`, `11r`, `11s`, `11t` (~13 min, 31 failing checks): the scope merge they guarded is done.
   - Keep `11k` (Node) and the migration checks only.
3. **One owner for the Editor walk.**
   - The self-test owns NO DEMO and the row presses.
   - Delete `9db` / `9dc` (390 s) and `9jb` (270 s), and the NO DEMO checks in `9n` / `9ea`. Keep one mutation proving that the walk catches a missing demo.
   - Saves about 11 min per full run.
4. **Delete content counts instead of updating them.** When one turns red, delete the check or derive it from data:
   - `10f` "26 files";
   - `9ea` row counts;
   - `13x` "eleven";
   - `11v` "18 kinds";
   - `12m` "six hooks";
   - `13o` / `13p` real-wall minutes;
   - `9q` "2 times".
   
   This removes about a third of today's bin c.
5. **Stale bin-c reds: delete the old round's assertion instead of rewriting it**, where a newer file owns the behaviour:
   - the wall menu lists in `9h` / `9m` (owned by `9da`);
   - the offers in `13b` / `13d` / `13y` (owned by the stories' `14q`).
6. **Merge `9sf` + `9sg` into one file with one repeat** (524 s → ~90 s, inferred). The check is the same at every repeat.
7. **Trim the core set** (~35 min today).
   - The guide files in it take about 23 min of the core:
     - `8i`, `8n`, `8o`, `9da`, `9dd`;
     - `9r`, `9se`, `9t`, `9u`, `9ub`.
   - Keep the shared modules' files:
     - theme, profile, scope;
     - state, router, tree, kit;
     - voice, language, motion;
     - components.
   - Keep one guide smoke (`9da`). The rest go to the guide's feature tests.
   - The target is ~15 min.
8. **Mutations in the full tier.**
   - Run Node files' mutations always (seconds).
   - Run the browser files' mutations only for files changed since the last full, with a 60-min cap (`STOP_MUTATIONS` already exists).
   - Untouched files stay proven.
9. **No new Lab test files.** New checks are written straight as the Unity port's L1 / L4 specs (the Lab's scenes are the spec).

---

## 7 · Decisions only the developer can take

1. **Where the pure Rules live, so they can be tested and mutated outside Unity.**
   - The pure Rules are the Lab's `*-plan.js` files ported to C#.
   - **The options:**
     - **A.** Each domain's `Rules/` in its own asmdef with `noEngineReferences: true`. The Rules then build and test with `dotnet test`, and
       Stryker.NET can run on them in the background without the Editor. This means one small extra asmdef per domain under structure Option A.
     - **B.** The Rules inside the single Runtime assembly. They are tested only in Unity, and mutations stay hand-made.
   - **Recommended: A, after a one-block spike** (one domain, e.g. Time: build, `dotnet test`, one Stryker run).
2. **The first Unity test block: the shared ground before any domain port.**
   - The shared ground is: `IVisitClock` / `ManualClock`, the scene once per fixture (F9), `ReferenceWall`, `DevScenario` plus the dev panel, and `DomainSmoke`.
   - **The options:**
     - **A.** Build it first, as block 0.
     - **B.** Build it inside the Services block.
     - **C.** Later, when FULL gets slow.
   - **Recommended: A.** Every ported test depends on it, and F9 alone recovers up to ~25 min of today's FULL.
3. **One clock for the visit, as a fixed rule.**
   - **The options:**
     - **A.** Every runner (guide, scheduler, routes, offers, stories, games, Wall Life) reads time only through `IVisitClock`, enforced by an L0
       architecture test.
     - **B.** Each runner takes `Time` as today, and tests wait.
   - **Recommended: A.** It is what made the Lab's tests take hours.
4. **What the core tier holds.**
   - **The options:**
     - **A.** Full EditMode plus the PlayMode Core of 11 domain smokes and the ~10 seams of §3.2. Today's ~20 card Core tests are trimmed to 4.
     - **B.** Keep today's card Core whole and add the smokes and seams.
   - **Recommended: A.** It stays at or under 15 min with 13 domains. B grows past 20 min (inferred).
5. **The matrix in Unity.**
   - The matrix is the 16 flows × the options grid of `_4.11` §7.
   - **The options:**
     - **A.** Full tier only, on the 8 axes that change code paths (Fun, Quick, Calm, Reduce Motion, Text L, a detour, time moved, two phones). The four looks are left to the galleries.
     - **B.** All 14 columns.
     - **C.** No matrix; the scenarios only.
   - **Recommended: A.**
6. **The content's numbers as reports, not tests.**
   - These are voice coverage, the visit's minutes, empty cells and NO EFFECT rows.
   - **The options:**
     - **A.** The Editor's readiness report (⚠ and a count), with only the rules as L0 validators.
     - **B.** Keep them as tests that turn red when content changes.
   - **Recommended: A.** In the Lab they made about 20 of the 67 stale red files.
7. **The Lab's remaining test debt.**
   - **The options:**
     - **A.** Apply §6's subtractive quick wins: delete the snapshots, the counts and the duplicate Editor walks, and add the `--diff` runner.
     - **B.** Leave the 62 red files as they are; the Lab is done.
     - **C.** Fix every bin-c red.
   - **Recommended: A.** It is about an hour of work, takes about 25-30 min off each full run, and makes a new red visible while the Lab is still the spec.
8. **When the full tier runs on this one machine.**
   - **The options:**
     - **A.** Unattended (night or away), on a worktree copy, never at the same time as a Lab heavy run or a second Unity Editor.
     - **B.** A second Unity project copy beside the working one, during the day.
   - **Recommended: A.** The PC froze twice under two heavy runs, and a 60-min PlayMode run plus a working Editor is the same risk.
9. **The Panorama's tests.**
   - **The options:**
     - **A.** Its own `Apps/Panorama/Tests/` assemblies: a content validator plus one smoke by roles, which framework tests never load.
     - **B.** Framework fixtures run on the Panorama too.
   - **Recommended: A.** The museum's content will change weekly, and it must never redden the framework.

---

## Appendix A · Sources for the numbers
- **The Lab:**
  - `lab_src/tests_baseline.json` (188 files: pass, fail and seconds per file; `_meta` round P10.13);
  - `scratchpad/p1013/full/progress.log`, `full.txt`, `mutations.txt`, `selftest.txt`;
  - `_4.11_Unity_Plan_Input.md` §8.12 (the bins);
  - `PROTOTYPE_STRUCTURE.md` (the module → test files column, 274 modules);
  - `grep` over `tests/test*.js` (the pattern counts in §1.3) and `src/*/*-scenes.js` (117 `AGSCENES.push`, 289 `twUntil`).
- **Unity:**
  - `TestEvidence/Harness/fixture_times.csv` (EditMode: 216 fixtures, 2,218 tests, 4.4 min);
  - `pm_before.csv` / `pm_after.csv` (PlayMode: 89.0 → 82.1 min);
  - `core_first.csv` / `core_after_m2.csv` (CORE: 17.0 → 12.0 min);
  - `_Test_Suite_1.md`, `_Test_Suite_2.md`;
  - `Tests/Runtime/SearchSceneFixture.cs` (the scene loaded in `[UnitySetUp]` per test, plus `Wait(0.8f)`);
  - `Tests/Runtime/ReferenceCard.cs`;
  - attribute counts by `grep` (`[Test]` / `[UnityTest]`: 1,824 EditMode, 648 PlayMode, 33 LivingRoom).

## Appendix B · The heaviest Lab families and their Unity owner (where the 98 min of the top 20 go)

| Lab file (s, checks) | What makes it slow | Unity owner |
|---|---|---|
| `11t` (474, 35) | 6 combinations "as at HEAD", simulated visits | dropped (snapshot); the pace and ratio → L1 |
| `12j` (400, 8) | the whole demo card × 4 looks × M / L × EN / PT, re-themed | L0 reach + the existing `CardGalleryTests` |
| `11b` (362, 11) | every state, cue and panel × looks × modes | L3 component galleries |
| `12q` (343, 26) | the wall acts in real time | L1 `[rules]` + L4 with `ManualClock` / a stepped `PlayableDirector` |
| `9s` (314, 56), `9sb` (289, 37), `9sc` (293, 110), `9sd` (141, 38) | every guide surface × looks × heights × modes, 7 launches | ONE `GuideSurfaceGallery` (L3) |
| `9f` (301, 60) | the scheduler on a fake clock **inside** a browser + a 15-min script | L1 `GuidanceScheduler` + 1 L2 |
| `9db` (292, 8), `9dc` (98, 2), `9jb` (270, 3) | presses every Editor row by real clicks | L5 walk (reflection) |
| `9sf` (272, 2), `9sg` (252, 2) | Azu 0 px over the words, 6 repeats | one L3 check after a step jump |
| `9p` (287, 61), `9k` (227, 51), `9i` (236, 33), `9qs` (251, 15) | guidance items on the page in real time | L1 + `guide-scenes` scenarios |
| `9v` (270, 29), `9t` (264, 51), `9u` (218, 19), `9ub` (205, 5) | tours played at the voice's speed | L1 tour text and minutes + L2 `GuideRunner` with `ManualClock` |
| `14q` (251, 8) | the story scenes with 12 s holds and "4 min later" | L4 `st_*` scenarios with `ManualClock` |
| `11d` (230, 5), `11c` (202, 6) | the reach test over the card | L0 `ThemeReachTests` |
| `9w` (230, 32) | Ask during a game in real time | L2 seam S10 |
| `9da` (219, 57) | the guide's controls by real taps | L2 (pause, Stop, Continue) + Core smoke #6 + seam S5 |
