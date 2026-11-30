# Red team: the Unity implementation plan, the tests, the Editor and the migration (2026-11-30)

Read only. Inputs: `plan.md`, `tests.md`, `editor.md`, `data.md`, `structure_A.md`, `structure_B.md`, checked against `.clinerules/`,
`_4.11`, `_4.12`, `_0_work_plan.md`, the Lab and the Unity project on disk. "(verified)" = checked on disk for this report;
"(inferred)" = judgement.

## 0 · The verdict in ten lines

1. **The six reports are strong on the inside of the code and weak on everything around it.** None of them covers the release
   (signing, bundle id, iOS on a Windows PC), privacy and ethics, crash reporting, the AR session lifecycle, performance gates,
   OS text size and screen readers, or content round-trips with the historian.
2. **Two facts on disk change the plan.** First, the LFS rules are **inert**: `TileStories/.gitattributes` defines `[attr]` macros
   outside the repo root, and git refuses them. 85 media files are plain blobs (verified). Second, the project still carries the AR
   template's identity: `com.unity.template.ar_mobile`, no keystore, no Apple team, an empty microphone text, crash reports off,
   and `SampleScene` first in the build list (verified).
3. **PanoramaSlice is a print of a stand-in.** `lisbon_1755.jpg` is 1280 × 883 px, and its media record says "A stand-in: never
   shipped" (verified). At true scale (168 × 116 cm) that is about 19 dpi. It works for testing flows, but it tells you nothing about
   tracking, and the content placed on it never transfers to the real panel.
4. **The analysts contradict each other on at least ten points**, and the rulebook itself contradicts itself on worktrees (§2).
   The plan cannot start until these are settled.
5. **Three reports carry a stale model of the scope.** `plan.md` M1b, `structure_A` §3 and `structure_B` §1.2 build
   `Profiled<T>{all, own}` + `ProfileResolver`. That is the v2.2 model that `core/scope.js` replaced with `ProfileValues` cell tables
   (verified; `editor.md` D1 was right).
6. **Structure A's namespaces would break the build.** A namespace `TileStories.Time` hides `UnityEngine.Time` in every
   `TileStories.*` file. 38 Framework files use `Time.deltaTime` and similar (verified). B saw this; A did not.
7. **Moving the tests to "scene once per fixture" is not free.** The project disables domain reload (`m_EnterPlayModeOptions: 1`),
   and the runtime has 22 mutable statics plus 4 static events (verified). Without a reset of each, state leaks between tests.
8. **Order.** M1 (the Editor on eight tabs plus the scope bar, size L) puts a large shell ahead of any proven runtime shape. Put a
   thin walking skeleton on the device before it, not after M5 (about 60-80 blocks in, inferred).
9. **Scale and calendar.** The plan is about 105-180 Worker blocks (from plan.md's sizes). The Unity lane did about 66
   Framework commits in its busiest month (Oct 2026, verified), which puts the plan at many months (inferred). No report gives a
   date or an MVP cut. The thesis window and the ethics approval (`_0_work_plan.md:2464`) are not in the plan.
10. **The restructure of about 874 C# files (verified) can be made safe**, but only as "moves only, then gates". It must not also
    change namespaces, assemblies, data files and the Editor at once, which A and B bundle together (§4).

---

## 1 · Challenges, with evidence and severity

Severity: **C** critical (blocks or silently corrupts), **H** high (large rework or a wrong decision), **M** medium, **L** low.

### 1.1 Dev walls and fixtures

| # | Challenge | Evidence | Sev |
|---|---|---|---|
| D1 | **PanoramaSlice is a print of a stand-in, at about 19 dpi.**<br>- Its content is pixel-bound to a fake picture: `D.wall.plane={w:640,h:441.5,pxcm:3.8}`, and media `fits.box` are in its pixels.<br>- A matte low-res print has none of the panel's glaze, reflections or repeating blue-white pattern. It cannot inform tracking (Immersal maps 3D features).<br>- The 168 cm print holds one or two sections, so it does not exercise sections either. | `lab_src/assets/wall/lisbon_1755.jpg` (1280 × 883), `src/core/media.js:77-78` "A stand-in: never shipped", `src/world/places.js:6` | H |
| D2 | **plan.md and tests.md disagree on which wall the tests run on.**<br>- plan.md: LivingRoom unchanged; PanoramaSlice holds Phase B and the matrix rows.<br>- tests.md: LivingRoom gets "the minimum content each new domain needs", and the L4 flows load the LivingRoom. | plan.md §2.2, §5.1 step 5; tests.md §2.1 L4, §4 | H |
| D3 | **The synthetic 22 m fixture has the right idea but a guessed geometry.**<br>- Appendix B assumes "~2 m tall"; the real Grande Panorama is about 1.1 m tall (inferred, general knowledge).<br>- The U-shape itself is unverified.<br>- A generator built on wrong numbers tests the wrong traps: crowding per metre and the strip camera. | plan.md App. B | M |
| D4 | **A fixture is not a measurement.**<br>- The 22 m fixture cannot answer tracking, label legibility on glaze, or performance with real media.<br>- plan.md sends these to spikes, which is right. But spike 1 needs museum access and scanning permission. No report treats that as an M0 dependency, and `wall.json` even has a `rights.scanning_permission` field. | data.md §5 wall.json; `_4.12:100, 247` | H |

### 1.2 Lanes and the one PC

| # | Challenge | Evidence | Sev |
|---|---|---|---|
| L1 | **The rulebook contradicts itself, so the plans diverge.**<br>- 00-process says "No worktrees for Unity work".<br>- 40-testing says long runs start "on a separate copy (a `git worktree` of `master`)", or "a second project copy… when the machine can carry both".<br>- plan.md picks overnight on the main project; tests.md picks a worktree. | `00-process.md:35`, `40-testing.md:120-126` | H |
| L2 | **The rules lane needs a toolchain that does not exist.**<br>- `dotnet` is not installed (verified).<br>- `noEngineReferences` forbids `Vector2`, `Mathf`, `Color` and `Debug` in every rule. Existing rules (overlap, palettes) use them, so only new rules qualify (inferred).<br>- A separate `.csproj` must glob the Rules folders and pin NUnit, because Unity's generated projects do not run under `dotnet test` (inferred).<br>- **The payoff is small.** EditMode rule tests already cost milliseconds, and the real cost is the 1-3 min Unity compile, which the lane cannot skip at merge. | `which dotnet` fails; tests.md §3.4 | M |
| L3 | **Stryker.NET is a project of its own for little gain.**<br>- It needs the lane above plus a spike.<br>- tests.md's own "red first, once, at authoring" rule already gives the proof a mutation run gives. | tests.md §3.4 | L (cost), drop for now |
| L4 | **A throwaway Unity project for each spike is not "tiny".**<br>- Each needs AR Foundation, Immersal, URP and Addressables imported (tens of minutes each, inferred).<br>- It is a second Editor on 16 GB, next to the Lab's heavy runs (memory: the PC froze twice).<br>- Spike 1 (tracking) needs no new project at all: an Immersal mapping run plus the existing build at the museum. | plan.md §4 lane S | M |
| L5 | **The hotspot list misses the guides.**<br>- Every lane writes `10-structure.md` (182 KB), the domain guides and `_Test_Suite_*.md`.<br>- Port maps written by lane K before block 0 point at paths that block 0 then moves. | plan.md §4; B §8.1 r11 | M |

### 1.3 Order and critical path

| # | Challenge | Evidence | Sev |
|---|---|---|---|
| O1 | **The Editor shell comes before any runtime proof.**<br>- M1 (L: 9-15 blocks) builds 8 tabs, the outline, the registry, the 5.8 moves and the scope bar before one new data shape has met Unity.<br>- The scope bar it would build (`Profiled<T>`) is the stale model (O2).<br>- The first device evidence for new work comes only at the end of M5. | plan.md §3.1, §7 | H |
| O2 | **The stale scope model sits in three reports.**<br>- `EDITOR_INDEX.md:2250` (§5.8) still describes `Profiled<T>{all, own}`, `OwnValue`, the toast, Use for all and `Undo.RecordObject`.<br>- The current model is `scope.js:1-15`: one `ProfileValues` service with a cell table per declared field, no base and no ↺.<br>- plan.md M1b, A §3 and B §1.2 / §3.2 copied the old one.<br>- Also, a cell table keyed `"style:premium\|mode:light"` is a dictionary, and `JsonUtility` cannot hold one. It needs a list of key/value cells (inferred). | verified | C |
| O3 | **"Content is the real critical path" is right, but it starts with external gates that nobody scheduled.**<br>- the museum's agreement and scanning permission;<br>- the real panel's photo, orthomosaic and measurements;<br>- the historian's availability;<br>- the university ethics approval for study sessions (`_0_work_plan.md:2464`, :3229: "submit by Stage 3"). | as cited | H |
| O4 | **There is no MVP cut and no calendar.**<br>- 14 milestones, 10 of them size L.<br>- Several phones (M13) and 11 game kinds (M10) sit on the critical path, though `_4.11` §6 put networking last and the thesis needs a pilot, not every feature. | plan.md §7 | H |

### 1.4 Tests

| # | Challenge | Evidence | Sev |
|---|---|---|---|
| T1 | **Scene-once can leak state between tests.**<br>- Domain reload is off: `EditorSettings.asset` `m_EnterPlayModeOptionsEnabled: 1`, `m_EnterPlayModeOptions: 1`.<br>- 22 mutable statics: `CategoryPalette` ×3, `MarkerHierarchyResolver` ×4, `StatusRamp` ×2, `ARZoomState.ZoomFactor`, `ThemeController.Mode`, `SelectionEventBus.CurrentPoiId`, the registries' `_shared`, `DeviceStateStore._current`, ...<br>- 4 static events (`SelectionEventBus` ×3, `ThemeController.ModeChanged`).<br>- Today a scene reload re-applies the config each test. Once the scene loads once, a test that changes a palette leaks it into the next, which makes order-dependent reds.<br>- tests.md's `ISessionReset` covers "each new domain's runner state" only. | grep over `Runtime/` (verified); `SearchSceneFixture.cs:54-101` loads per test (44 fixtures use it) | H |
| T2 | **`ManualClock` is a refactor of existing code, not only new code.**<br>- 38 Framework files read `Time.*` directly.<br>- USS transitions, `PlayableDirector`, `VideoPlayer` and `AudioSource` run on their own clocks, so a "16 s hold in 0 s" holds only for logic timers.<br>- The looks still need frame waits or `Time.timeScale`. | grep (verified) | M |
| T3 | **The FULL ≤ 60 min target rests on best cases.**<br>- −25 min is F9's upper bound.<br>- The galleries' cost is the render more than the load (`_Test_Suite_1` §5: cutting cases saved 2.4 min).<br>- "+15 galleries 10-15 min" and "~120 matrix cells × 3 s" are guesses.<br>- A realistic range is 70-90 min (inferred). Keep 90 as the hard cap and treat 60 as a goal after measuring F9 on one fixture. | tests.md §3.3 | M |
| T4 | **"One owner per check" has gaps: nobody owns these.**<br>- device performance (L7 is "not a tier");<br>- the screen reader;<br>- the bake: data.md's `Assemble(Split(c)) == c` and the baked = authoring test are in no layer;<br>- the migration fixtures across the two reports (data.md `Tests/Editor/Data/Migrations`, tests.md L1);<br>- the AR session lifecycle (one "XR Simulation trio" in FULL only). | tests.md §2.2 | M |
| T5 | **The test namespaces and `test_names` lists break under B.**<br>- B renames every test assembly and namespace (`TileStories.<D>.Tests`).<br>- `_Test_Suite_*.md` lists, `LivingRoomBlocksTests.cs:116` (assembly names as strings) and the `InternalsVisibleTo` strings all assume today's names.<br>- A keeps them. | verified | M |

### 1.5 The Editor

| # | Challenge | Evidence | Sev |
|---|---|---|---|
| E1 | **"A tree file shared with the Lab" creates a third source while the Lab is frozen.**<br>- The sources would be `EDITOR_INDEX.md`, `tree.js` and a JSON.<br>- Once Unity moves on, the Lab's `tree.js` goes stale.<br>- One owner must take over at the freeze. | editor.md §5.4, §8 #8 | M |
| E2 | **IMGUI at Panorama scale is unmeasured.**<br>- The Lab's Places tab has 2733 controls.<br>- IMGUI lays out and repaints every visible control per event, and has no virtualised list for 150-300 places.<br>- "Lazy foldouts" helps; nobody measured it.<br>- On the other side, a UI Toolkit rewrite throws away 107 files, about 16k lines, and their tests.<br>- Missing middle: a UI Toolkit shell (tabs, outline, a virtualised place list, the scope bar) that hosts the existing IMGUI parts in `IMGUIContainer`, so nothing is rewritten. | editor.md §5.1; B §1.1 | M |
| E3 | **The per-gesture Undo already does not scale.**<br>- The undo is two whole-config `ToJson` per mutation scope per IMGUI event (`ConfigHistory.cs:18,20`, 14 call sites) with no cap.<br>- This is LivingRoom-scale today (884 KB).<br>- An Editor-first M1 would add five tabs on top of it before the storage question is settled. | data.md §1, B §1.1 | H |
| E4 | **The hand rewrite of EDITOR_INDEX as "version 0" is large.**<br>- 2795 lines; folding 900 lines of notes by hand is error-prone.<br>- `tree.js` already places all 70 parts (editor.md §2 B).<br>- Generating §4 from `tree.js` + `ED_PLAN`, then hand-writing only §1.4 and §5.8, is cheaper and checkable. | editor.md P1-P3 | M |

### 1.6 Structure, data, migration

| # | Challenge | Evidence | Sev |
|---|---|---|---|
| S1 | **A's `TileStories.Time` namespace breaks `Time.deltaTime`.**<br>- C# looks a simple name up in the enclosing namespaces before the file's `using UnityEngine`.<br>- So every file in `TileStories.*` that references the assembly fails (CS0234). | A §7; B §7.1 noticed; 38 files (verified) | C |
| S2 | **Block 0 bundles four kinds of change.**<br>- A: moves + splits + renames + namespaces.<br>- B: moves + 55 asmdefs + the `WallSession` split + the Editor converted to parts + data documents + test assemblies.<br>- A red after that cannot be attributed to one change. | A §5, B §5, §8.1 | H |
| S3 | **Hard-coded paths: more than B counted.**<br>- 211 `"Assets/{Framework,Dev,Apps}/…"` strings in 121 .cs files (verified; B said 165 in ~60).<br>- 18 files call `Resources.Load`.<br>- Source-scanning guards on a moved path pass vacuously. | grep (verified) | H |
| S4 | **The three data proposals disagree.**<br>- A: one `config.json` + `app.json`.<br>- B: about 20 documents + three files per place (place, card, tour), loaded through Addressables.<br>- data.md: per domain + one file per [I] item, with the place keeping its card and tour; a baked StreamingAssets copy.<br>- plan.md: measure first.<br>- Newtonsoft: data.md "explicit Editor dependency", B "do not add". | as cited | H |
| S5 | **Addressables for documents (B) makes every EditMode test async-aware**, and makes load order a runtime failure mode. data.md's "baked data in the install, Addressables for bytes" is simpler. | B §8.1 r7 | M |
| S6 | **LFS: both reports are wrong.**<br>- plan.md: "no LFS".<br>- data.md: "media go to LFS".<br>- Truth: the rules exist but are inert (`[attr]… not allowed: TileStories/.gitattributes:10`). The `unity-yaml` merge and `eol=lf` rules are also inert.<br>- The repo is pushed to GitHub (`origin`).<br>- Voice packs (about 95-250 MB per set) would land as plain blobs. | `git check-attr` (verified) | C |
| S7 | **`Assets/Dev/` is used by tests.md and retired by B.**<br>- tests.md places galleries and `Scenarios/` in `Assets/Dev/`.<br>- B moves galleries into each domain's `Runtime/Dev`. | tests.md §2.4, B §5.4 | L |
| S8 | **Analytics provider drift.**<br>- The work plan says Firebase (the privacy policy text names it, `_0_work_plan.md:2065`).<br>- The sheets say Unity Analytics (`_4.12:948-968`). | verified | L |

---

## 2 · The contradictions to settle before M0 (deduplicated)

| Topic | Positions | Settle as (recommendation) |
|---|---|---|
| Long runs | plan: overnight on main · tests: worktree · rulebook: both | Overnight or "away" FULL on the main project through MCP. Rewrite `40-testing.md:120-126` to match. A warm second clone in batchmode only after measuring RAM (§3 P4) |
| The test wall | plan: PanoramaSlice · tests: LivingRoom + minimal content | Framework L4 flows on the LivingRoom (small and stable). Phase B and hand tests on the section wall (§3 P1). Never the Panorama in framework tests |
| Data storage | A one file · B 20 docs + 3/place + Addressables · data.md per domain + per item + bake | data.md's split, done **once for the LivingRoom in the skeleton milestone**, not per domain later. Baked in the install. Addressables for bytes only |
| Scope model | plan / A / B `Profiled<T>{all,own}` · editor + scope.js cells | `ProfileValues` cells, serialized as a list of `{key, value}` |
| Namespaces | A per domain (Time trap) · B per domain + `TimeAxes` | Keep `TileStories` in block 0; per-domain namespaces only with assemblies, later (§3 P3) |
| Assemblies | A+ · B now (55) · plan + tests: Rules asmdefs | A+ (Services, DevTools) in block 0. B when A's triggers fire |
| Editor drawing | editor: IMGUI tree-driven · A: drawer classes · B: parts per assembly | One registry of parts (all three agree). IMGUI parts; the shell form after a measurement (§3 P5) |
| Newtonsoft | data: Editor-only writer · B: never | Editor-only (canonical writer, migrations). The runtime stays on `JsonUtility` |
| `Assets/Dev` | tests: keep · B: retire | Keep in block 0 (moves only); revisit with B |
| Analytics | Firebase · UGS | One provider, named in the privacy text |

---

## 3 · Counter-proposals

**P1 · Replace PanoramaSlice by a real-section print, with a stand-in only for the interim.**
- Get the museum's photo or orthomosaic of the real panel first; it is on the content path anyway.
- Print one or two real sections at 1:1 (about 3 m × 1.1 m, at ≥ 100 dpi).
- Content placed on that section is real: it moves into the Panorama by copy, not by re-authoring.
- Until then, the stand-in print is a flow wall only, its content marked throwaway.
- Keep the LivingRoom as the framework fixture.
- Generate the 22 m fixture only after the real measurements exist (one afternoon with a tape and the photo).

**P2 · A walking skeleton before the big Editor block (a new M1).** One thin path, end to end, on an Android device:
- the data documents v1 (the LivingRoom split once);
- `TimeState` and the time control;
- the card's time chip;
- one tour step speaking one line from an Addressables voice pack;
- the Editor's new shell with the part registry, the existing sections moved as they are, and one new node (3.1.4 The wall's time);
- a signed dev build with crash reporting and an on-screen frame-time read-out.

This de-risks at once the data split, Addressables, the Editor registry, the device pipeline and the voice. The scope bar waits for
M2, where profiles are built, and uses the right model (O2).

**P3 · Block 0 as "moves only".**
- Folders move; GUIDs are kept; namespaces and test assemblies stay the same.
- Only two new asmdefs: `Services` and `DevTools`.
- No type renames except the zero-risk ones.
- The path table (`FrameworkPaths`) lands in a block *before* the moves.
- Namespaces, the B split, `WallSession`'s split and the Editor parts follow as separate, small blocks.
- The order test of A scans by folder (a type→folder map from declarations) until namespaces exist. Safe sequence: §4.

**P4 · Parallel work that fits one 16 GB PC.**
- Lane R without `dotnet`: agents write the rules and their EditMode tests in the main tree under a `Rules/` folder (text only), and the Unity lane compiles them with the block. Drop Stryker; keep "red first, once".
- Spike 3 (Addressables) runs in the main project behind a dev build profile, not in a new project. Spike 1 needs only the museum and the Immersal mapper.
- If daytime FULL runs are wanted, use one persistent warm clone (`C:/wt/ts-full`, short path) driven by `Unity.exe -batchmode -runTests` (no MCP, no GUI focus). Do it only after one measured run with both Editors open shows enough free RAM. Otherwise run at night.

**P5 · The Editor: one registry, measured form.**
- Export `tree.js` + `ED_PLAN` once into `Editor/POIEditor/EditorIndex.json`, owned by Unity from then on.
- Generate `EDITOR_INDEX.md` §4 from it with a small tool. Hand-write only §1.4 (the cell model) and §5.8. Archive the notes.
- In the skeleton milestone, measure the IMGUI outline with 300 synthetic places (ms per repaint).
- If it exceeds a budget (e.g. 16 ms, inferred), build the shell in UI Toolkit hosting the IMGUI parts in `IMGUIContainer`. That merges both options; nothing is rewritten.

**P6 · Fix the scene-once preconditions first.**
- Add one `StaticState.ResetAll()` for the 22 statics and 4 events.
- Add an EditMode guard that fails on a new mutable static without a reset entry (a source scan like `UiRenderTargetGuardTests`).
- Measure F9 on one fixture; only then roll it out.
- For legacy timing, accept `Time.timeScale` in tests. Keep `IVisitClock` for new runners only.

**P7 · A release and compliance track (R) beside the code, started now.** Its items are in §5. Nothing in it needs Unity.

---

## 4 · The migration: making block 0 safe (about 874 C# files)

**Preconditions:**
1. A **green FULL on master**, recorded per assembly as counts and the full test-name list. This is the before picture.
2. Repo hygiene first:
   - move `.gitattributes` to the repo root, so the macros work;
   - decide LFS for new binaries (decision 8);
   - stop other `src` work in `TileStories/` during the block (the Lab lane may continue: it is another folder).
3. The **path table block** (separate, before the moves):
   - the 211 path strings in 121 files go through `FrameworkPaths` (+ the Editor's table);
   - every source-scanning guard asserts it scanned more than 0 files;
   - green BLOCK + CORE.

**The block itself, in commits each compiling clean:**
1. **Folder moves with their `.meta`, Unity closed** (`git mv` each file and its `.meta`). Then open Unity, reimport, compile.
   - Check: 0 `error CS`, 0 missing-script warnings in the scenes and prefabs (load each scene once through MCP), and `Resources.Load` paths unchanged (each Resources folder keeps its inner path).
2. **Two asmdefs** (Services, DevTools with `UNITY_EDITOR || DEVELOPMENT_BUILD`). Compile. Any upward reference found goes into an allow-list, not into a fix in this block.
3. **Rewrite `10-structure.md` in place, and the `_Test_Suite_*` paths.**
4. **Gates:**
   - EditMode full: same count and names as the baseline;
   - CORE green;
   - FULL green with **identical test names** (namespaces unchanged makes this a diff of two lists);
   - one Android dev build launched on the phone.

**Then, as separate small blocks:** namespaces per domain (if chosen, with `TimeAxes`), the `WallSession` split, the Editor part
registry, the data split. Each block keeps the same gates, scaled to its tier.

**Rollback:** the block is one branch. Merge only at the FULL gate. A red that cannot be attributed reverts the last commit, not the
block.

---

## 5 · What nobody covered: a checklist with a home for each

| ☐ | Item | Belongs in |
|---|---|---|
| ☐ | **Repo:**<br>- root `.gitattributes` (LFS, `unityyamlmerge`, `eol`);<br>- LFS for new media, with a decision on the 85 existing blobs;<br>- the GitHub size limits | M0 hygiene; `10-structure.md` §4 standing facts |
| ☐ | **App identity:**<br>- the real bundle id (replacing `com.unity.template.*`);<br>- version and build numbers;<br>- the build list (`SampleScene` out);<br>- Unity 6 Build Profiles: Dev (DevTools), Release, Kiosk | M0; R track |
| ☐ | **Signing:**<br>- an Android upload keystore, backed up off-machine;<br>- Play App Signing;<br>- iOS needs a Mac or a cloud build (the PC is Windows; no team id) | R track; decision 3 |
| ☐ | **Device matrix:**<br>- one reference mid-range Android (the only pipeline that exists: ADB, `_2.6.2_Human_Tests.md`);<br>- the ARCore-supported list;<br>- min SDK 30 (verified);<br>- iOS 15 if iOS is kept;<br>- museum loaner devices? | decision 3; `40-testing` Tier C |
| ☐ | **AR session lifecycle as a state machine:**<br>- localising → tracking → limited → lost → relocalising, plus background, resume, a call, camera denied;<br>- what each runner does (tour, story, audio, time);<br>- Immersal relocalisation after a pause;<br>- the multi-map handover (spike 1) | M3 The wall; Tier B tests (more than the "trio") |
| ☐ | **Permissions and texts:**<br>- camera (exists);<br>- **microphone is empty**, yet search voice and Ask use it (verified);<br>- location if You are here uses GPS;<br>- photos, for the postcard save | M2 shell; R track |
| ☐ | **Offline-first:**<br>- what works with no network: data in the install, cached packs, the Ask fallback to offline intents, the feedback outbox queue, baked map layers;<br>- the first-download UX on museum Wi-Fi (300-600 MB inferred) | M2 services; spike 3; decision 3 (loaners remove it) |
| ☐ | **App size:**<br>- the Play 150 MB base limit;<br>- texture compression targeting;<br>- voice per language (`_0_work_plan.md:2066-2073`) | spike 3; R track |
| ☐ | **Privacy and GDPR:**<br>- the consent text;<br>- a privacy policy naming the real provider;<br>- the retention of the study data;<br>- bystanders in camera frames sent to Ask (`_0_work_plan.md:2260`);<br>- children (the Fun audience) and the age rating | R track; M12 Feedback |
| ☐ | **University ethics approval** for study sessions. It gates real-visitor testing; submit early (`_0_work_plan.md:2464, 3229`) | now (developer) |
| ☐ | **The Ask proxy:** the model key never ships (A §8.1 r7), so a small server is needed, with its hosting, cost and rate limit | M5 Guide; R track |
| ☐ | **Crash reporting:**<br>- `enableCrashReportAPI: 0` and no `cloudProjectId` today (verified);<br>- pick Unity Cloud Diagnostics or Crashlytics, after consent | M2 services (in the skeleton build) |
| ☐ | **Performance budgets as gates:**<br>- frame time (e.g. ≤ 33 ms p95 on the reference phone, inferred);<br>- memory ceiling;<br>- 20-min thermal run;<br>- start → first marker;<br>- `com.unity.test-framework.performance` on device per milestone | spike 2 sets the numbers; each milestone's device gate |
| ☐ | **Accessibility:**<br>- the screen reader needs Unity's `AccessibilityHierarchy` built by hand for UI Toolkit (inferred: not automatic);<br>- the OS text size needs a native read (font scale), like reduce motion and locale;<br>- Explore (no camera) is the accessible path | M2 shell; `30-ui-content.md:29-32`; an L3/L7 owner |
| ☐ | **Content round-trip with the historian and translators:**<br>- inline content words (cards, stories, tours: most of the text) need an export/import by path, with conflict checks;<br>- Localization's CSV/XLIFF covers interface words only | M2 tools; plan decision 11 |
| ☐ | **Content freeze before voice:**<br>- a per-place "words frozen" state;<br>- the hash keys orphan a clip on any edit;<br>- render only frozen places, plus a re-render budget and a list of orphaned clips | P track; Editor readiness report |
| ☐ | **Content backups and versions:**<br>- the content lives in git (JSON) plus LFS;<br>- the Immersal maps (cloud account) exported as `.bytes` into the repo;<br>- the historian's sheet snapshots;<br>- the voice render manifests;<br>- the Lab artifact | M0; P track |
| ☐ | **CI-less build script:**<br>- a batchmode build per profile, writing a build log and the size report;<br>- run before each device session | M1 skeleton |
| ☐ | **Museum dependencies:**<br>- the agreement;<br>- the scanning and photo permission;<br>- access slots for Tier D;<br>- the kiosk screen for M13 | now (developer) |

---

## 6 · Revised milestones (short)

```
R   Release & compliance track (no Unity; starts now): ethics, museum, privacy, identity, signing, store
P   Content track (starts now): museum photo + measures → real-section print → historian sheet → frozen words → voices
M0  Ground: repo hygiene (root .gitattributes, LFS) · green FULL baseline · FrameworkPaths · statics reset + F9 measured
    · spike 1 at the museum (Immersal mapper) · spike 3 inside the main project
M0b Block 0, moves only (§4) · gates: same tests, FULL green, a device launch
M1  Walking skeleton (P2): data documents v1 · TimeState + control + chip · one voiced tour step from a pack · Editor shell
    + registry + one node · signed dev build + crash reports + frame time · IMGUI 300-place measure → shell decision
M2  Services + shell: ProfileValues cells + scope bar · media records · effects · words (+ Localization) · consent/metrics
    · Start/Onboarding/Explore/Settings · offline rules · the a11y bridge (text size, reduce motion, locale)
M3  The wall: faces/U, sections, tiled copy, the AR lifecycle states, On tap, Wall Life · the 22 m fixture (real numbers)
M4  Time (complete)   M5  The guide (+ the Ask proxy)   M6  Stories & moments   M7  Routes + search
    Fillers while gates wait: the map, the card's today, Feedback
M8  MVP pilot gate: section wall + museum Tier D, study mode under ethics approval   ← the thesis evaluation point
M9+ Play (the kinds the pilot needs first), the album and the end, several phones (last or after the pilot)
```

---

## 7 · Decisions only the developer can take (deduplicated, 8)

1. **The scope and the calendar: what the museum pilot / thesis needs.** Options:
   - (a) every decided domain before the pilot;
   - (b) an MVP: wall, time, guide, card, stories, routes + search, Feedback / study, and a few games;
   - (c) a still smaller demo.

   **Recommended: (b).** Several phones and most game kinds come after the pilot, with a target date set against the thesis window.
2. **The dev wall and the test wall.** Options:
   - (a) the PanoramaSlice print of the Lab's stand-in (plan.md);
   - (b) a 1:1 print of one or two **real** sections from the museum's photo, the stand-in print only until it arrives;
   - (c) LivingRoom only.

   In every option, the framework flows test on the LivingRoom. **Recommended: (b).**
3. **The devices.** Options:
   - (a) Android first (the only working pipeline; the PC is Windows), iOS later via a Mac or a cloud build;
   - (b) both from the start;
   - (c) museum loaner phones as the main path. That fixes the matrix, the download and the privacy, but needs the museum's agreement.

   **Recommended: (a)**, and ask the museum about (c).
4. **The code structure and the restructure.** Options:
   - (a) block 0 as moves only, with A+ (Services, DevTools asmdefs), namespaces unchanged, B later on its triggers;
   - (b) A in full, with per-domain namespaces now (needs `TimeAxes`);
   - (c) B now: 55 asmdefs, the Editor converted to parts, test assemblies renamed.

   **Recommended: (a).** It is the only option with an attributable red and identical test names.
5. **The wall's data files and delivery.** Options:
   - (a) one `config.json`;
   - (b) data.md's split (per domain + one file per [I] item; the place keeps its card and tour), baked into the install, Addressables for media and voice only;
   - (c) B's documents through Addressables.

   **Recommended: (b), done once in M1.** The undo already serializes the whole wall twice per scope. Newtonsoft is Editor-only.
6. **The Editor after the Lab freeze.** First, who owns the tree:
   - (a) a Unity-owned `EditorIndex.json` exported once from `tree.js`, with `EDITOR_INDEX.md` §4 generated from it;
   - (b) the hand rewrite of the index as version 0, the Lab staying the source.

   Then, the shell's form: IMGUI or a UI Toolkit shell hosting the IMGUI parts. **Recommended: (a)**, and the shell's form decided by the 300-place measurement in M1.
7. **Where long test runs go.** The rulebook contradicts itself today. Options:
   - (a) FULL overnight or "away" on the main project through MCP;
   - (b) a warm second clone in batchmode CLI during the day;
   - (c) a worktree per run.

   **Recommended: (a)**, with (b) only after one measured RAM run. Rewrite `40-testing.md:120-126`. Also drop the `dotnet` / Stryker lane for now.
8. **Large files in git.** LFS is configured but inert, and the repo is on GitHub. Options:
   - (a) move `.gitattributes` to the root, LFS for new binaries, keep the history as is;
   - (b) also migrate the 85 existing blobs, which rewrites the pushed history;
   - (c) keep the voice packs and heavy media outside git, as a regenerable content folder.

   **Recommended: (a) now, plus (c) for voice renders** (they are regenerable from the words). Do it before the first pack lands.

Already settled by the rules or the sheets, so not asked here: the U-shape modelled as one developed `x` with faces (plan.md's d2
holds); JSON as the source of truth; Unity Localization for interface words (rule 20); Pass the phone before networking.
