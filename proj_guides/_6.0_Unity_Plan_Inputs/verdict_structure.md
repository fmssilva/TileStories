# Verdict on the Unity structure and the wall's data (adjudicator, 2026-11-30)

Read only. Sources: the six reports in `scratchpad\uplan\` (structure_A, structure_B, data, editor, plan, tests), `.clinerules\` (00, 10 §0-§4,
20, 40), `_4.11` §1, §6, §9, §10, `EDITOR_INDEX.md` E6 and §5.8, and the Unity project on disk. Every claim below was checked on disk unless
marked "(inferred)". My two scan scripts and their output are in `scratchpad\uplan\verdict\` (`upward.py`, `upward_out.txt`, `datadeps.py`).
They are heuristic: they read type names in code, with comments and strings blanked, and skip names defined in two places.

## 0. The verdict in twelve lines

1. **The views (point 2): B wins.** Each domain is one folder, `Framework/<Domain>/{Runtime,Editor,Tests,Dev}`, and its views sit inside it
   under `Screen/` and `World/`. The render-target rule stays, held per view by the guard. The Lab itself is built this way.
2. **The assemblies (point 1): neither A nor B as proposed.** The runtime gets one asmdef per domain **now**, which is B's direction. But
   block 0 only creates the domains that have code today; each new domain gets its asmdef when its first file is written.
3. **A `TileStories.Data` assembly** (every domain's `Runtime/Data/` folded in by `.asmref`) holds the records. The wall's root record can
   then hold a place's card and its tour without an upward reference.
4. **The POI Editor and the tests stay single assemblies** (today's names), fed from each domain's folder by `.asmref`. The 17,076-line
   partial class is carved into parts in M1, not in block 0, and every test name stays valid.
5. **A's case against B is weaker than it says.** Two of its blockers are comment-only, and the third exists only in A's own layout. The
   real upward code edges between today's domains are about 30 files, and almost all of them are moves.
6. **A's namespace `TileStories.Time` does not compile.** It shadows `UnityEngine.Time` in 38 files. The domain is named `WallTime`.
7. **The wall's data (point 3): split now, with data.md's granularity.** That means one file per domain section, one file per list item,
   and **a place is one file** holding its card and its guide script. The runtime copy is generated, and undo works per document.
8. **A's "measure first" loses** because the cost is structural: two whole-config serialisations per mutation scope per IMGUI event,
   plus an uncapped whole-wall history. **B's place, card and tour as three files loses** because that split is driven by its
   assemblies, not by the author.
9. **The data split is its own block, right after block 0,** and before any new domain adds its section.
10. **Consensus is accepted** (section 4). WallSession splits; there is one Host per domain; registries are owned low; typed events, no
    string bus; JSON authoring; Addressables for the heavy bytes; a parts-based POI Editor on IMGUI; per-document undo; the agreed names.
11. **Block 0 is seven steps:** moves, asmdefs, namespaces and guards, with no behaviour change (section 8).
12. **Eight decisions are the developer's** (section 9). The first approves this structure and its edits to `.clinerules`.

---

## 1. Facts checked on disk

| Claim | Made by | What the disk says | Bearing |
|---|---|---|---|
| View factories in `BlockRegistry` block a per-domain split | A | `BlockRegistry.cs:15` holds `Dictionary<string, Func<IBlockView>>` and `BuiltInBlocks.cs:22-58` registers 34 views with `new ...()`. `IBlockView` is in `UI/Screen/Cards/IBlockView.cs:157`. `Runtime/Blocks` has 0 `UnityEngine.UIElements` uses. | This blocks a split only where card **kinds** and card **views** go to different assemblies, which is A's render-target layout. When the views sit inside Card, kinds and views are one assembly, so nothing is blocked. |
| `WallSession` names `PoiCardHost` | A, B | **Comments only** (`WallSession.cs:92, 369`). In code it names `CardSettings` (data), `POISearchIndex` (`:105, :327`) and 9 DevTools types (`DemoFieldStage`, 5 spawners, 2 focus types, `SearchDemoLayout`). The file has 763 lines. | The real cuts are: the search index goes to Find's host, and the demos attach through a hook. `LODController` and `MarkerView` are the wall's own. |
| `CardStrings` names `BlockKindDefinition`, `CardOptions` | A | **Comments only** (`CardStrings.cs:34, 188, 197`). In code it names only `CardStringEntry`. | Words move to Services with no untangling. |
| `UI/Components` uses card types | A, B | True: **21 of 22 files** name `ElementRow`, `BuiltInElements`, `BlockBindContext`, `CardIcons`, `CardTextView`, `NavStrip` and similar. They are **the card's element views** (Callout, Carousel, Picture, Prose, PullQuote, Video, ...). | Placement solves it: they are Card's, not shared UI. |
| Undo snapshot cost | B, data | `ConfigHistory.cs:18` and `:20` each call `JsonUtility.ToJson(_config)`, so the whole config is serialised twice per `DrawConfigMutationScope`. That scope runs on every IMGUI event. Each step stores the whole wall as a string, with no cap (`:152-195`). There are 13 call sites. The live push deep-copies the whole config once per change (`LivePlayModeConfigDispatcher.cs:40`). | The cost is linear in the wall's size, and it is paid on every event. |
| `config.json` size | all | `Apps/LivingRoom/config.json` is **883,623 bytes** pretty and **205,871** compact, for 26 places. A byte-identical copy is committed in `StreamingAssets/LivingRoom/`. | The duplicate exists today. |
| Files in `Runtime` | A | 416 `.cs` files (plus 123 Editor, 335 Tests, 10 Apps). 407 declare `namespace TileStories`. There are 0 `[SerializeReference]` uses and no `Type.GetType` of our own types. | Namespace and assembly moves cannot break saved data. Scenes bind scripts by GUID. |
| `UiRenderTargetGuardTests` | A, B | It scans `Runtime/UI/{Blocks,Components,Screen,World}` by regex, with comments and strings blanked. Its allow-list has 1 line and can only shrink. It asserts that it read the real folders (`TheScan_ReadsTheRealFolders`). `UiRoot` is hard-coded. | The same regexes work on `**/Screen/**` and `**/World/**` in either layout. |
| 165 hard-coded paths in ~60 files | B | **149** quoted `"Assets/Framework|Dev/..."` strings in **90** files (159 mentions in 93 files if comments are counted). 97 of them point into `Runtime/UI` (48 at `UI/World/Markers`, 29 at `UI/Screen/Cards`). | B's count is about right and its file count is low. Under A about 100 of them survive; under B nearly all change. A `FrameworkPaths` table is needed either way. |
| `TileStories.Time` would shadow `UnityEngine.Time` | B | 26 runtime files and 12 Editor or test files call `Time.deltaTime`, `Time.time` and so on. C# looks up the enclosing namespace's members (the `TileStories.Time` namespace) before the file's `using UnityEngine;`, which gives CS0234 (C# lookup rules; not compiled). | A's namespace fails, so the domain is renamed. |
| The runtime's references into DevTools | A | Only `WallSession` (9 types) and `MockLocalizationProvider` (`DevCameraInput`); `TranscriberFactory` names `DebugTranscriber`. | A define-constrained DevTools assembly is cheap. |
| The data cluster is nearly closed | (mine) | `WallConfigData`, `CardConfigData` and `SelectFilterSearchSettings` name only 7 types outside themselves: `SynonymGroup`, `MarkerEffectFlags`, `ElementOptions`, `LocatePin`, `SearchMatchMode`, `SearchOptions`, `SearchPrefixScope`. All are enums or plain records. | A Data assembly is a move of a few files, not a refactor. |
| Rule purity | (mine) | 93 `*Rule`, `*Rules` and `*Resolver` files. 42 use `UnityEngine` (vectors, colours, maths). 3 touch `MonoBehaviour`, `GameObject` or `UIElements`. | Engine-free rules need their maths types ported (decision 3). |
| "Media go to LFS" | data | `.gitattributes` sits in `TileStories/`, not at the repo root, and its `[attr]lfs` macro "only works in top-level files". `git lfs ls-files` is empty, and 82 media files are tracked in plain git. | plan.md is right: LFS is not in effect (decision 5). |
| The Lab's own shape | (mine) | 32 of the 41 files that call `edPart(...)` live outside `src/editor/`, for example `world/time-control.js:251` `edPart("wall:time")` and `world/geo-wall.js:24`. `time-plan.js` sits beside `time-control.js`. | In the decided design, a domain's Editor part and its views live with the domain. |

---

## 2. The three contested points

### 2.1 Assemblies: one runtime asmdef per domain, created as each domain is; one Data assembly; Editor and tests unchanged for now

**What I decide.**
- Block 0 creates `TileStories.Services`, `TileStories.Services.Ui`, `TileStories.Data`, `TileStories.Wall`, `TileStories.Find`,
  `TileStories.Card` and `TileStories.DevTools`, beside the existing `TileStories.LookKit`.
- Each later domain (WallTime, Geo, Guide, Stories, Routes, Games, Album, Feedback, SharedPlay, AppShell) is **born** as its own asmdef.
- An `AssemblyLevelTests` fixture reads every `.asmdef` and fails on a reference to the same or a higher level, and on any Framework
  asmdef that names an app (B's guard).
- `TileStories.Editor`, `TileStories.Editor.Tests`, `.Tests.Live` and `TileStories.Tests` keep their names. Each domain's `Editor/` and
  `Tests/` folders feed them through `.asmref`.
- Every domain's `Dev/` folder feeds `TileStories.DevTools` through `.asmref` (A's define constraint: Editor and development builds only).

**Why A+ is wrong.**
- **Its evidence against B is weaker than stated.**
  - Two of its cited edges are comments (`PoiCardHost` in `WallSession`, `BlockKindDefinition` in `CardStrings`).
  - `BlockRegistry`'s `Func<IBlockView>` is a blocker only because A keeps the card's views in `UI/Blocks`, away from the card's kinds.
  - `LODController -> MarkerView` is inside one domain.
  - The real upward code edges among today's code are about 30 files. 21 are card element views misfiled under `UI/Components`, 7 are
    enums or records that belong with the data, and the rest are `IArWall`, `WallSession`'s index and demos, two dev doubles, and one
    font library (`upward_out.txt`).
- **`DomainOrderTests` would be a private copy of what Unity's asmdefs already do.** `00-process.md` says the framework "never builds a
  private copy of a Unity tool". A regex scan also misses references that never name the type (`var`, extension methods), and it needs a
  hand-kept folder-to-namespace table.
- **Its namespace scheme does not compile** (`TileStories.Time`, section 1).
- **"B later" keeps two systems alive**: the scan's allow-list now, then the same asmdef rewrite later.

**Why B's "about 55 asmdefs now" is premature.**
- **Per-domain Editor assemblies force `POIEditorToolWindow` apart in block 0.** It is one partial class of 107 files and 17,076 lines,
  and a partial class cannot span assemblies.
  - All four Editor views (A decision 9, B P0b, editor.md §5.4 B, plan.md decision 4) agree the window becomes a shell plus parts
    placed on the tree.
  - That is M1's work, with the tree file and its parity test. Doing it inside a pure restructure doubles the risk of both.
- **Per-domain test assemblies rename every test** (`TileStories.<D>.Tests`).
  - They break the `test_names` and `assembly_names` lists that `40-testing.md` 4.2 and `_Test_Suite_2` run the BLOCK tier on.
  - They need a `[SetUpFixture]` (the frame pin, the visitor-state isolation) in every PlayMode assembly.
  - All of this would land in the block that most needs a stable suite.
- **Asmdefs for 8 domains with no code yet are speculative** (`20-code-quality.md`, "No speculative code"). Each costs nothing when it is
  created on the domain's first file.
- **Its per-place three-file data split exists to satisfy the assemblies.** The Data assembly removes that reason (2.3).

**The practicalities weighed.**
- **Compile time (general Unity behaviour, not measured here).**
  - A change recompiles its assembly and every assembly that references it, then reloads the domain once. The reload costs the same
    however many assemblies there are.
  - Edits in upper domains (most feature blocks) compile less. Edits in Services, Data or Wall recompile nearly everything either way.
  - Net: neutral to mildly positive. It is not a reason for either side.
- **Agent workflow.** With one Unity job at a time nothing changes. A wrong-way reference becomes a compile error in any block, by any
  agent, which is the failure mode `_4.11` §9 q1 feared.
  - The stale-assembly trap gets one more place to hide: a failed assembly leaves its last good build loaded (`00-process.md` "Evidence
    Discipline").
  - Every block's close-out must therefore keep checking that the assemblies are fresh.
- **Refactor risk.** About 30 files change their code; the rest only move. GUIDs survive moves with their `.meta`, and the test totals
  must match before and after.

**The path to full B is mechanical.**
- After M1, each domain's `Editor/.asmref` becomes `TileStories.<D>.Editor` (referencing the shell) once its rows are parts.
- Test assemblies split per domain only if the test tiers want assembly-level selection (tests.md does not ask for it).

### 2.2 Views: inside their domain, by render target in `Screen/` and `World/`

**What I decide.**
- A domain has one folder, `Framework/<Domain>/{Runtime,Editor,Tests,Dev}`.
- Inside `Runtime/` there are two layer folders, `Data/` and `Rules/` (A's), plus one folder per feature. A feature folder holds the live
  code and the feature's `Screen/` (UI Toolkit on the screen panel) and `World/` (anchored to the wall: uGUI world canvases for text and
  markers; meshes, LineRenderers, shaders and Volumes for the rest).
- Any-panel UI Toolkit views (block views, card elements, shared components) sit in their feature folder and never name a host.
- `RenderTargetGuardTests` holds the rule with today's regexes, today's allow-list and today's not-vacuous check, scanning `**/Screen/**`,
  `**/World/**` and the any-panel folders of every domain.

**Why A is wrong here.**
- **A's ground is §1.5 of `10-structure.md`, a rule written for the current tree.** Its own text says `UI/World/` is "the markers and
  nothing else".
- **§1.4 of the same file, "Domain-centered folders, not type-centered folders", and the developer's lowest-owner rule both point the other
  way.**
  - Under A, one domain lives in up to eight places: `Runtime/<D>`, `UI/Screen/<D>`, `UI/World/<D>`, `UI/Blocks/<family>`,
    `Editor/POIEditor/<Tab>`, `Tests/Editor/<D>`, `Tests/Runtime/<D>` and `Dev/<D>Gallery`.
  - Search already lives in five today (`POI/`, `UI/Screen/{Search,Filter,Results,Minimap}`).
- **The decided design is built this way.** The Lab keeps views and Editor parts with their domain module (section 1, last row).
- **A's shared `UI/Components` is not shared.** 21 of its 22 files are the card's element views.

**What A gets right, kept.**
- **`Data/` and `Rules/` as folders.**
  - `Rules/` is where the Lab's `*-plan.js` land one to one, where purity can be enforced (and, under decision 3, compiled without
    `UnityEngine`), and what `Tests/EditMode` mirrors.
  - A large domain (the card) uses feature sub-folders inside `Rules/`. This answers B's "100 files in one Rules folder".
- **`World/` also covers non-UI world content.**

**The costs I accept.**
- About 100 more path strings change; one `FrameworkPaths` table replaces them all.
- `10-structure.md` §1.2, §1.4 (the "inside `Framework/Tests/`" line), §1.5 and §4 are rewritten in place. That edits the rulebook, so it
  waits on decision 1.

### 2.3 The wall's data: split now, as data.md proposes; one file per place; a generated runtime copy; per-document undo

**What I decide.**
- **The file layout** (section 7) is data.md's.
  - One canonical JSON file per Editor `[D]` node (wall, markers, time, geo, card, card-library, terms, questions, wall-life,
    experiences, guide, guidance).
  - One file per item of an `[I]` list: `places/`, `zones/`, `stories/`, `routes/`, `games/`, `moments/`.
  - Media records are one file per media home. App-level files sit apart from the wall's.
- **A place is one file** (3.3.1-3.3.10: identity, position, time and today, card, guide script).
- **The Editor keeps one in-memory model** (`WallConfigData`, assembled from the documents).
  - Each node declares the document it writes.
  - `DrawConfigMutationScope` snapshots that document only; an edit across several documents is one compound step.
  - The history gets a size cap.
- **Play Mode in the Editor reads the authoring files directly. Builds bake the runtime copy, which is git-ignored.**
- **This is its own block right after block 0.** It changes save, undo, live push and loading, so it is behaviour, not a move.

**Why A is wrong.** "One `config.json` plus `app.json`, split if undo is measured too slow" treats a structural cost as an open question.
- **Every cost grows with the wall's size.** Undo, the live push and Save are linear in it: two full serialisations per scope per IMGUI
  event, a whole-wall string per step with no cap, and a deep copy per live change.
  - LivingRoom is 206 KB compact for 26 places.
  - The Panorama has 150-300 places, cards in 2 languages x 2 audiences, stories, routes and media records: several MB compact, and
    about 20-25 MB in today's pretty format (data.md, inferred).
  - A measurement can set the threshold; it cannot change the direction.
- **"Measure at block 5" is the expensive order.** Time, the map, the card's today and stories would each first add their section to the
  single file, and then all of it would migrate.
- **One shared file is also the hotspot plan.md names.** A wall's `config.json` can be written by only one lane at a time, while per-place
  files conflict only on the same place.

**Why B's split is wrong.** Three files per place (`places/`, `cards/`, `tours/`) is forced by B's assemblies: Wall's `POIData` cannot
hold Card's and Guide's types.
- **The Data assembly removes that constraint.** It mirrors the Lab's one `D` root, with records still defined in their owner's folder.
- **The author's unit is the place.** EDITOR_INDEX puts the card (3.3.7) and the guide script (3.3.8) under Places, 3.3.
- **Three files triple the count** (450-900 for the Panorama, plus `.meta` files) and turn every ordinary place edit into a compound undo
  step.

**What A gets right, kept.**
- E6's first sentence: "the rule decides where you edit, not which file stores it".
- Assets authored with Unity's tools (Timeline, prefabs, `MapLayerAsset`, `ThemeAsset`, VoiceSets) are named from JSON by key or address.
- App data is separate from wall data.
- JSON stays the source of truth, not ScriptableObjects.

**Corrections to data.md.**
- **`dev.json` is dropped.** EDITOR_INDEX §5.8, A and B all make the developer switches Editor-only state (EditorPrefs and SessionState).
- **Its LFS claim is not in effect on disk** (section 1).
- **The runtime copy's section split** (`sections/<n>.json`) is the target. The first bake writes one compact `index.json` plus the
  experience files, and adds sections when spike 2 or the Panorama's start budget asks for them ("No speculative code").

---

## 3. The domain's shape (uniform for every domain)

- `Framework/<Domain>/`
  - `Runtime/`: the domain's runtime assembly `TileStories.<Domain>`.
    - `Data/`: `[Serializable]` records the POI Editor writes, compiled into `TileStories.Data`. They are inert: they name only other
      `Data/` types and Services.
    - `Rules/`: pure C# (`*Rule`, `*Rules`, `*Plan`, `*Resolver`), the Lab's `*-plan.js` ported case for case. It has feature sub-folders
      when large.
    - `<Feature>/`: the live code (`*State`, `*Runner`, `*Controller`, `*Service`, one thin `<Domain>Host` per domain), with its
      `Screen/` and `World/` views.
    - `Resources/TileStories/...`: boot-time defaults only, with the same inner paths, so no `Resources.Load` string changes.
  - `Editor/`: `Parts/` (one drawer per EDITOR_INDEX part, placed by the tree from M1), `LiveSync/` (its appliers) and the domain's tools.
    It is fed into `TileStories.Editor` by `.asmref`.
  - `Tests/`: `EditMode/` (Rules and seams), `PlayMode/` (scenarios and galleries), and `Live/` only where an Editor row pushes into
    Play Mode. It is fed into today's test assemblies by `.asmref`.
  - `Dev/`: Phase A galleries (scenes, harnesses, definition lists), the dev scenarios, and the demo spawners. It is fed into
    `TileStories.DevTools` by `.asmref`.
- **Names.**
  - Namespace `TileStories.<Domain>`, plus `TileStories.Data` for records. A sub-folder adds no namespace level.
  - Test namespaces stay `TileStories.Tests` and `TileStories.Editor.Tests`.
  - Suffixes as `_4.11` §2 (A §7 and B §7.2 agree).

---

## 4. Consensus accepted (both structure reports agree; the other reports do not contradict)

- **The domains and their order follow `_4.11` §1,** plus Card -> Geo (the Today Map block) and Guide -> WallTime (a tour step sets the
  years).
  - I also take B's Find below the Guide, because Ask asks the finder. My List and topic routes stay in Routes.
- **The restructure is one block 0 before any feature block.**
  - Moves keep their `.meta` (GUIDs), with no behaviour change and no forwarding types or shims.
  - `10-structure.md` is rewritten in place, and the old paths are gone. No ratchet.
- **`WallSession` keeps load, localise, spawn and the marker `Apply*` methods, and raises lifecycle events.**
  - Search moves to Find's host and card settings to the card's host.
  - The demo spawners register on a dev hook, so nothing in the runtime names a demo.
- **One thin Host per domain on one framework rig prefab; the wall scene is the rig plus its tracker.**
  - Lower domains own registries that higher domains and walls fill (the `LivingRoomBlocks` pattern, idempotent, Runtime plus Editor
    init).
  - Typed C# events live on the owner, with no string-keyed bus.
  - Visit state is an instance made by its Host. Only definitions and registries are static.
- **Services holds:**
  - the profile and scope cells (`ProfileValues`, `Profiled<T>`);
  - motion (one `ReduceMotionRule`);
  - words and language, audio seams, voice, speech, media records, effects (one look system), saves;
  - the metrics port (the one event schema; Feedback's logger fills it after consent), web, logging.
- **The renames:**
  - `Blocks` -> `Card`, `Circuits` -> `Routes`, the map domain `Geo`, play `Games`;
  - `POISearchIndex` -> `SearchIndex`;
  - the `ICardStateStore` family -> the visitor's save store, `ICardEvents` -> the metrics port;
  - `CardMediaLibrary` -> `StockMediaLibrary`;
  - `GlobalScene` -> `MarkerConfig`, `SpecificMarker` -> `Places`, `Shared` -> `Kit`.
  - The `CardStrings` -> `Words` family moves with decision 4.
- **The empty scaffolds are retired:** `Runtime/{Circuits,Telemetry,AI}`, `UI/World/GuideCharacter`,
  `UI/Screen/{Onboarding,Scanning,Sharing,Gamification,Circuits}`, `Editor/{Dev,Baker}`, the legacy `Tests/EditMode`, and the empty
  `Assets/Resources`.
- **Data.**
  - JSON is the authored source, read at runtime with `JsonUtility`. No runtime Newtonsoft.
  - Every file carries `format` and `version`. Migrations are Editor-only steps, deleted once no wall needs them. A validator runs on
    load, on save, and as a blocking check at build.
  - Media sit in per-home folders (D20). Voice is keyed by a hash of `lang|text`, widened to 64 bits.
- **The POI Editor stays IMGUI.** It becomes a shell, the kit, the scope bar and parts placed by a tree that shares the Lab's part ids. It
  keeps its own undo history per document, not `Undo.RecordObject`; `EDITOR_INDEX` §5.8 is corrected.
- **The packages:**
  - Addressables (after spike 3), Timeline, Splines, UGS Analytics (in Feedback only);
  - Netcode or Nearby at the several-phones block, in its own assembly;
  - Cinemachine as a candidate for the film form.
- **A wall plugs in the LivingRoom way:** `Apps/<Wall>/Scripts` with its own asmdef, registering into framework registries. The Framework
  never names a wall.
- **Lab-only parts are not ported.** Each console scene becomes a PlayMode test, and each Node test an EditMode test.
- **One `FrameworkPaths` table replaces the hard-coded paths,** and every source-scanning guard asserts it scanned more than zero files.

---

## 5. The merged tree of `Assets/`

- Assets/
  - Framework/  -- code and defaults that behave the same for every wall; one folder per domain; never names a wall
    - Services/  -- rank 0-1: the shared ground every domain reads; names no domain above it
      - LookKit/  -- TileStories.LookKit: reusable UI effects, references nothing of the project (moved whole)
      - Runtime/  -- TileStories.Services: non-visual services
        - Words/  -- the app's words, the wall -> app -> framework chain, LanguageService, Terms (glossary + synonyms merged)
        - Profile/  -- VisitorProfile, ProfileValues + Profiled<T> (scope cells), ScopeDimensions, ShownRule
        - Motion/  -- ReduceMotionRule, MotionService, MotionKind
        - Audio/, Voice/, Speech/  -- output seams and the mix; VoiceSet + GuideVoiceService + the line registry; ITranscriber
        - Media/, Effects/  -- MediaRecord, MediaLibrary, IMediaSource (Resources, Addressables); EffectDefinition, EffectUse (+ When)
        - Saves/, Visit/  -- the visitor's save store; VisitSession and IVisitClock (the one clock every runner reads)
        - Metrics/, Web/, Haptics/, Logging/  -- the one event schema and its port; IUrlOpener; UI sounds and haptics; DevLog
        - Ui/  -- TileStories.Services.Ui: Theme/ (ThemeAsset, generated USS, fonts), Components/ (shared), Router/ (screens, overlays, actions), Offers/, Shared/ (panel, safe area, key libraries)
        - Resources/TileStories/  -- framework boot-time defaults (themes, stock media until Addressables)
      - Editor/  -- App 1.1, 1.2, 1.4, 1.5; Library 5.x; Languages & Terms 8.x; theme, font and media tools; voice coverage
      - Tests/  -- EditMode/, PlayMode/
    - Wall/  -- rank 2: the painted wall in AR: identity, plane and faces, tracking, places, zones and sections, markers, selection, On tap, Wall Life
      - Runtime/  -- TileStories.Wall
        - Data/  -- TileStories.Data's home (its asmdef): WallConfigData (the root), PlaceData, ZoneData, StandingSpot, CaptionAnchor, the marker system's settings
        - Rules/  -- pure: positions, palettes, hierarchy, overlap and displacement, clusters, the section cutter, tap slop, place numbers
        - Session/, Tracking/  -- WallSession + WallHost; IWallTracker, ImmersalWallTracker, WallArSurface (+ IArWall), the AR zoom
        - Markers/, Selection/  -- LODController, MarkerPresenter + its layer registry, World/ (markers, labels, clusters, prefabs, fonts, icons); SelectionEventBus
        - OnTap/, WallLife/, Strip/, Zoom/  -- On tap + Screen/; EffectDirector + World/ hosts, captions, under the river; the wall strip; Screen/ zoom buttons
      - Editor/  -- Marker Config 2.1-2.5, 2.7; Places 3.1 (wall, tracking, standing, on the wall), 3.2, 3.3.1-3.3.6; the rig; defaults
      - Tests/, Dev/  -- the wall's tests; marker, cluster and orientation galleries, the demo field, MockLocalizationProvider
    - WallTime/  -- rank 3: the wall's time axes, one TimeState a wall, the control, the day, the time loupe (born in its block)
      - Runtime/  -- Data/, Rules/ (TimeRule, PlaceTimeRule, SolarRule, TimeLoupeRule ...), Axes/, Control/Screen, Day/World (Volumes, night floor), Loupe/{Screen,World}, Markers/ (the time layer)
      - Editor/, Tests/, Dev/  -- Places 3.1 > The wall's time; tests; the time gallery
    - Geo/  -- rank 4: the map: georeference, today's spots, map layers, the way, Today's city (born in its block)
      - Runtime/  -- Data/, Rules/ (GeoWarp, StaticMapProjection ...), Layers/World, Way/Screen, City/{Screen,World}
      - Editor/, Tests/, Dev/  -- georeference rows, Pick on the map, GeoBake -> MapLayerAsset; tests; the map gallery
    - Find/  -- rank 5: the one finder (ex POI search + UI/Screen/Search, Filter, Results)
      - Runtime/  -- Data/ (search settings), Rules/ (tokenizer, distance, facets), Index/, Query/ (PlaceFinder, FindHost), Screen/, Loupe/
      - Editor/, Tests/, Dev/  -- Marker Config 2.6; tests; the search demo
    - Card/  -- rank 6: the card: sheet, blocks, elements, navigation, media viewers, audio, video, preview, AR placement, lenses, time chip
      - Runtime/  -- Data/ (CardSettings, POICardData, blocks), Rules/<Feature>/, Blocks/<Family>/ (kinds + views + uss), Elements/ (ex UI/Components), Sheet/Screen, Navigation/, Audio/, Video/, Preview/, ArPlacement/, Lenses/, State/
      - Editor/, Tests/, Dev/  -- Detail Card 4.x, Places 3.3.7 and 3.3.10, block field drawers; tests (+ Live/); the card galleries
    - Guide/  -- rank 7: tour, dock, mascot and props, guidance, Ask, the guide menu (born in its block)
      - Runtime/  -- Data/ (GuideConfig, the tour per place, GuidanceCatalog), Rules/, Tour/, Dock/Screen, Mascot/World, Guidance/, Ask/, Menu/
      - Editor/, Tests/, Dev/  -- Guide 7.x, Places 3.3.8; tests; the guide gallery
    - Stories/  -- rank 8: the beat, the shelf, the weave, moments, acts on Timeline, the reel, the sound walk
    - Routes/  -- rank 9: planner, state, runner, My list, the welcome, the time panel, suggestions, the route line
    - Games/  -- rank 10: one game list, the question bank, family roles, the month's challenge
    - Album/  -- rank 11: medals, stamps, the visit card, the postcard and clip (native bridges in Plugins/), What next?
    - Feedback/  -- rank 12: corrections, Learn more's sending, the opinion, study mode, consent, the metrics logger, experiments, the outbox
    - SharedPlay/  -- rank 12: several phones: roles, follow / explore, the big screen; Netcode/ in its own assembly when chosen
    - AppShell/  -- rank 13: the composition root: AppBoot, TileStoriesRig.prefab (one Host per domain), the app's own screens; Editor/Build checks
    - PoiEditor/  -- the POI Editor's shell: window, tree (EDITOR_INDEX as data), Kit/, Popups/, scope bar, documents + per-document history, live-sync dispatcher, checks
    - DevTools/  -- TileStories.DevTools (Editor and development builds only): the dev panel, scenario runner, shared dev doubles; every Dev/ folds in
    - TestKit/  -- the test assemblies' homes: shared fixtures (TestEvidence, FixedFrameForTheRun, ReferenceCard, ManualClock, UiChecks) and the architecture guards
  - Apps/  -- one self-contained folder per wall; no wall references another (shape in section 7)
    - LivingRoom/  -- the regression wall of what exists
    - Panorama/  -- the museum's 22 m U-shaped wall (skeleton from the start, decision 6)
    - Chafariz/, Mural/, TestWall/  -- scaffolds, kept
  - StreamingAssets/<Wall>/  -- the GENERATED runtime copy of each wall's data (git-ignored)
  - AddressableAssetsData/  -- Addressables settings and groups: media by section x tier, voice by set x language
  - Plugins/  -- Android/ and iOS/ native bridges: clip recorder, share sheet, reduce-motion and locale reads
  - Settings/, XR/, TextMesh Pro/, UI Toolkit/  -- Unity-generated, unchanged
  - (retired) Dev/, Resources/  -- galleries moved into each domain's Dev/; Resources/ is empty today

---

## 6. The assembly graph

Each runtime assembly references only lines above it. An asmdef reference is a compile-time arrow, and `AssemblyLevelTests` checks the
table itself. The levels count assemblies (LookKit, Ui and Data have levels of their own), so they differ from the domain ranks in the tree
of section 5. The order is the same.

```
L0   TileStories.LookKit       Services/LookKit                    -> nothing                                   (exists)
L1   TileStories.Services      Services/Runtime                    -> (Addressables, Localization if decision 4) (block 0)
L2   TileStories.Services.Ui   Services/Runtime/Ui                 -> Services, LookKit                         (block 0)
L3   TileStories.Data          Wall/Runtime/Data  + .asmref from every <Domain>/Runtime/Data
                                                                   -> Services                                  (block 0)
L4   TileStories.Wall          Wall/Runtime                        -> Data, Services, Services.Ui
                                                                      + Immersal, AR Foundation, Input System, TMP (block 0)
L5   TileStories.WallTime      WallTime/Runtime                    -> Wall, Data, Services(.Ui) + URP          (its block)
L6   TileStories.Geo           Geo/Runtime                         -> WallTime, Wall, ...                       (its block)
L7   TileStories.Find          Find/Runtime                        -> Wall, Data, Services(.Ui) [+ WallTime for eras] (block 0)
L8   TileStories.Card          Card/Runtime                        -> Geo, WallTime, Wall, Data, Services(.Ui), LookKit
                                                                      + glTFast, URP                           (block 0; adds Geo/WallTime later)
L9   TileStories.Guide         -> Card, Find, WallTime, Wall, ...                                               (born)
L10  TileStories.Stories       -> Guide, Card, Geo, WallTime, ... + Timeline                                    (born)
L11  TileStories.Routes        -> Stories, Guide, Find, WallTime, ... + Splines                                 (born)
L12  TileStories.Games         -> Routes, Guide, Find, WallTime, ...                                            (born)
L13  TileStories.Album         -> Games, Routes, WallTime, ...                                                  (born)
L14  TileStories.Feedback      -> Album, Stories, Routes, Card, ... + UGS Analytics                             (born)
L14  TileStories.SharedPlay    -> Games, Routes, Stories, Find, WallTime, ...     (+ .Netcode assembly at its block)
L15  TileStories.AppShell      -> every runtime assembly                                                        (born)

DevTools  TileStories.DevTools     DevTools/ + .asmref from every <Domain>/Dev   -> any runtime    defineConstraints UNITY_EDITOR || DEVELOPMENT_BUILD
Editor    TileStories.Editor       PoiEditor/Editor + .asmref from every <Domain>/Editor -> every runtime, DevTools  (Editor only; one partial class until M1)
Tests     TileStories.Editor.Tests TestKit/EditMode + .asmref from <Domain>/Tests/EditMode  (names unchanged)
          TileStories.Editor.Tests.Live  TestKit/Live + .asmref from <Domain>/Tests/Live
          TileStories.Tests        TestKit/PlayMode + .asmref from <Domain>/Tests/PlayMode   (one SetUpFixture, as today)
Apps      TileStories.<Wall>       Apps/<Wall>/Scripts  -> the assemblies it extends (LivingRoom: Card, Services); referenced by nothing
Later     each <Domain>/Editor .asmref -> TileStories.<Domain>.Editor once its rows are parts (after M1)
          each <Domain>/Rules  -> TileStories.<Domain>.Rules (noEngineReferences) if decision 3 says so
```

**The rules the guards hold, beside the compiler.**
- `Data/` names only `Data/` and Services (`DataInertTests`).
- `*Rule` files touch no `MonoBehaviour`, `GameObject` or `UIElements` (`RulePurityTests`, with an allow-list of today's 3).
- The render-target rule (`RenderTargetGuardTests`).
- No Framework asmdef names `TileStories.<Wall>` (`AssemblyLevelTests`, plus the existing `LivingRoomBlocksTests`).

---

## 7. The wall's data and its runtime copy

- Apps/<Wall>/
  - <Wall>Scene.unity  -- TileStoriesRig + the wall's tracker + what is placed on the wall (patches, act quads, splines, Timeline bindings)
  - Data/  -- the AUTHORED source of truth: canonical JSON written only by the POI Editor (and import scripts); every file has format + version; an item's id is its file name
    - wall.json  -- 3.1: identity, plane and faces (the U, decision 6), languages + fallback, tracking ids, standing spots, rights, theme override, place_order, zone_order
    - markers.json  -- Marker Config 2.1-2.6: categories, levels, labels and tags, marker looks, condition scale, orientation, LOD, zoom, displacement, select-filter-search
    - time.json, geo.json, questions.json, wall-life.json  -- 3.1's time, georeference + map layer settings, the question bank, the wall's looks, uses and scenes
    - card.json, card-library.json, terms.json  -- Detail Card 4.1-4.2, 4.6-4.7; the block library and templates; Languages & Terms 8.2 (glossary + synonyms + facts)
    - experiences.json, guide.json, guidance.json  -- 6.0 shared rules, medals, challenge, list orders; Guide 7.1-7.5; the guidance catalogue
    - places/<id>.json  -- ONE place, 3.3.1-3.3.10: identity, position and regions, marker picks, time and today, facts, links, On the wall, its card, its guide script
    - zones/, stories/, routes/, games/, moments/  -- ONE file per item: <id>.json
    - media/<home>.json  -- the media records of one home (_wall, guide, pois/<id>, zones/<id>, routes/<id>, games/<id>)
    - words/<domain>.json  -- the wall's rewordings of interface words (a wall String Table instead if decision 4 adopts Localization)
    - app/  -- the App tab's files while one app is one wall (decision 2): profiles, screens, components, sound, policy, every-wall, feedback
  - Content/  -- Unity assets the data names by key or address, authored with Unity's own tools (LFS for binaries, decision 5)
    - Media/<home>/  -- media files by home, mirroring Data/media; Addressables groups by section x tier
    - Voice/<set>/<lang>/  -- rendered lines (<hash>.mp3), the manifest, timing and mouth sidecars; Addressables remote groups
    - Scenes/, MapLayers/, Tracking/  -- Timeline assets for acts and shows; GeoBake output and the city mesh; Immersal maps and reference photos
    - Markers/, Words/  -- the wall's icon libraries; the app's word table asset (until decision 4)
  - MediaAssets/  -- raw source media before triage into Content/Media (exists)
  - Scripts/  -- TileStories.<Wall>.asmdef + <Wall>Plugin: the wall's own kinds, registered into framework registries
  - Tests/  -- EditMode/ (the content validator), PlayMode/ (one smoke by roles); framework tests never load this wall
- StreamingAssets/<Wall>/  -- GENERATED by the bake at build, git-ignored; a local Addressables group once Addressables arrive
  - index.json  -- what the wall needs at start: wall, markers, card, time, geo, terms, experiences' rules, guide, guidance, every place's head, zones, the experiences' heads
  - sections/<n>.json  -- one section's cards, guide scripts and wall-life uses (added when the start budget asks; the first bake keeps them in index.json)
  - experiences/<kind>/<id>.json, questions.json, media.json  -- one story / route / game / moment; the bank; the baked media library (no author-only fields)
- Outside the wall's data
  - EditorPrefs / SessionState  -- the developer switches (demo field, previews, demo card) and the Editor's UI state (EDITOR_INDEX 5.8)
  - ProjectSettings/TileStoriesAuthoring.json  -- account-wide authoring settings (providers, caps; never keys)
  - the phone's save file  -- the visitor's profile and progress

**How the two sides meet.**
- In the Editor, a `WallDataSource` reads `Data/` directly (Authoring). On a device it reads the baked copy (Baked).
- `Assemble(Split(c)) == c` is the round-trip test.
- A bake test checks that the baked wall assembles to the same model as its authoring files.
- The committed `StreamingAssets` duplicate and the manual "Copy to StreamingAssets" step both go.

---

## 8. Block 0, the restructure (no behaviour change)

1. **Baseline and paths.**
   - Record the test totals and the fixture list.
   - Replace the 149 hard-coded path strings in 90 files with one `FrameworkPaths` table (one for tests, one for the Editor).
   - Every source-scanning guard asserts that it scanned more than zero files.
2. **Cut the real cross-owner code edges (about 30 files, `upward_out.txt`).**
   - The demo spawners attach through a dev hook on `WallSession`'s lifecycle events.
   - The search index goes to Find's host. `IArWall` goes to Wall.
   - `MockLocalizationProvider`, `DebugTranscriber` and the card demo go to Dev.
   - The 7 enums and records go with the data. The key libraries go to `Services/Ui/Shared`.
3. **Move into the section 5 tree,** with `.meta` files, by owner.
   - The code: Services (+ LookKit, Ui), Wall, Find, Card (the 21 element views from `UI/Components` into `Card/Runtime/Elements`), rules
     by suffix into `Rules/<Feature>/`.
   - The tools and tests: the POI Editor window whole into `PoiEditor/Editor` (tab folders renamed `MarkerConfig`, `Places`, `Kit`), the
     build checks into `AppShell/Editor`, the tests by the type they test, the galleries from `Assets/Dev` into each domain's `Dev/`.
   - Framework `Resources` keep their inner paths.
4. **Assemblies and namespaces.**
   - Create the asmdefs Services, Services.Ui, Data, Wall, Find, Card and DevTools (define-constrained).
   - Add `.asmref` files for every `Editor/`, `Tests/` and `Dev/` folder. Update the LivingRoom asmdef's references.
   - Set namespaces to `TileStories.<Domain>` and `TileStories.Data`. Test namespaces and assembly names stay unchanged.
5. **The agreed mechanical renames** (section 4, without the `Words` family), and retire the empty scaffolds.
6. **Guards.** Add `AssemblyLevelTests`, the generalised `RenderTargetGuardTests`, `RulePurityTests` and `DataInertTests`, each with a
   reasoned allow-list that can only shrink. Keep `LivingRoomBlocksTests`.
7. **Close.**
   - Compile clean, with the assemblies checked fresh.
   - EditMode and CORE green with the same totals as step 1, then FULL unattended.
   - `10-structure.md` rewritten in place with the approved rule edits, and the `40-testing.md` assembly line updated.
   - **Nothing else in this block.** These wait for later blocks: the data split, the developer switches leaving `config.json`, the
     Editor parts, and `Words`.

**After block 0, the next block is the wall's documents** (data.md §7 steps 1-5):
- the header;
- `Split` / `Assemble` with LivingRoom's tree written once;
- per-document undo, Save and live push;
- the developer switches out;
- the bake and `WallDataSource`;
- `WallDataValidator` in `Editor/Validation`'s place.

---

## 9. Decisions only the developer can take

1. **The code's structure** (where each domain's code, Editor rows and tests live, and whether the arrows between domains are compile
   errors).
   - Options:
     - (a) The merged plan: domain-first folders, a runtime asmdef per domain (now for the domains that exist, at birth for the rest), one
       Data assembly, the Editor and tests in today's assemblies via `.asmref` until M1. This includes the in-place edits of
       `10-structure.md` §1.2, §1.4, §1.5 and §4 and the assembly line of `40-testing.md`.
     - (b) A+: one domain assembly plus a namespace-scan order test.
     - (c) B in full: about 55 asmdefs and the POI Editor's parts in block 0.
   - **Recommended: (a).** It is the domain-centred shape the Lab already has, with compiler-held arrows from block 1, and without carving
     the 17k-line Editor or renaming every test inside a move block. The Time domain is named `WallTime`, because `TileStories.Time`
     breaks `Time.deltaTime` in 38 files.
2. **The wall's data files** (how the authored wall is stored, saved, undone and shipped; this amends E6 and keeps its first sentence).
   - Options:
     - (a) One `config.json` plus `app.json`.
     - (b) data.md's split: a file per domain node, a file per item, a place as one file, a generated runtime copy, per-document undo.
     - (c) (b) with place, card and tour as three files.
   - Sub-choice, the App tab's files: inside the wall's `Data/app/` while one app is one wall, or an `Apps/<App>/` folder shared by
     several walls now.
   - **Recommended: (b), as the block right after block 0. App files inside the wall until a second wall ships in the same app** (then a
     folder move; `10-structure.md` §1.1's "when a second wall needs it").
3. **Pure rules outside Unity** (whether each domain's `Rules/` compiles without `UnityEngine`, so an agent can build, test and mutate the
   rules with `dotnet` while the one Unity lane does other work).
   - It needs the .NET SDK installed. 42 of today's 93 rule files use Unity maths types.
   - Options:
     - (a) A spike on WallTime (build, `dotnet test`, one Stryker run), then an engine-free `Rules` assembly for every new domain.
     - (b) Rules stay in their domain assembly and are tested in Unity only.
   - **Recommended: (a).** Wall, Find and Card rules stay in their domain assembly: they already run in Unity, and porting their vectors
     is not worth a block.
4. **Interface words** (which system holds the app's and framework's ~2,000 interface word rows; content words stay inline with their
   owner either way).
   - Options:
     - (a) Unity's Localization package (String Tables, Smart Strings, translator round-trips; a wall table first in the chain), with the
       `CardStrings` -> `Words` rename.
     - (b) Extend today's `CardStringTable`.
   - **Recommended: (a), in the Services block.** `20-code-quality.md` names the package, and Addressables arrive anyway.
5. **Heavy bytes in git and to the phone** (voice is about 130 MB today and 150-250 MB per set at Panorama scale; media is 150-400 MB,
   inferred).
   - On disk, LFS is not in effect: the macro sits in a non-root `.gitattributes`, and 82 media files are in plain git.
   - Options:
     - (a) LFS from a root `.gitattributes`, plus Addressables remote groups on a host you choose (Unity CCD or a static host).
     - (b) Keep heavy media outside git.
     - (c) As now.
   - **Recommended: (a), before the first voice pack lands.** Spike 3 confirms the delivery. The host is your call (cost and account).
6. **The dev walls and the U-shaped panel** (which wall new domains are built and tested on, and how the 22 m U is written in
   `wall.json`).
   - plan.md and tests.md disagree: plan.md adds a new dev wall, while tests.md loads LivingRoom with each domain's minimum content.
   - Options:
     - (a) LivingRoom only.
     - (b) LivingRoom stays the regression wall. New domains go on a new **PanoramaSlice** (the Lab's Lisbon picture and decided
       content, printed at true scale at home, with an Immersal map), with tests.md's `ReferenceWall` roles on it. Add the Panorama
       skeleton and a synthetic 22 m fixture from M0.
     - (c) Straight to the Panorama.
     - For the U: one wall with a developed `x` and `faces[]`, or three walls.
   - **Recommended: (b), with one wall and `faces[]`.** LivingRoom is a 3D room with no plane, years or georeference, and it is the
     fixture of about 1,155 PlayMode tests.
7. **The order of the blocks after block 0.**
   - Options:
     - (a) `_4.11` §6's nine blocks.
     - (b) plan.md's corrected order: the data block, then the test ground (ManualClock, the scene once per fixture), then the Editor on
       the index, Services and screens, the wall, time, the guide (with a walking-skeleton device gate), stories, routes, play and the
       end, and several phones. The map, the card's today and feedback fill the review waits.
     - (c) A vertical slice first.
   - **Recommended: (b).** It adds the four missing pieces (the Editor shell, the wall, the screens, the guide) and puts the guide before
     stories and routes, which both read it.
8. **The other reports' choices, as one batch** (the Editor index clean-up of editor.md §8 and the test plan of tests.md §7).
   - editor.md: rewrite the index as version 0 before M1; "Depth: Quick · Normal · Deep"; split 3.1 and 7.1 into numbered sub-nodes; one
     Guess the year; What next? in 1.3; Azu's offers in 7.4; Together as 1.8; Chalk lines as a Style option; drop 3.3.6, Collections and
     2.7.
   - tests.md: one visit clock as a fixed rule; core = full EditMode plus 11 smokes and about 10 seams; the matrix on 8 axes in full
     only; content numbers as a readiness report, not tests; the Lab's subtractive quick wins; FULL unattended; the Panorama's tests
     apart.
   - Options: accept as recommended, or go item by item.
   - **Recommended: accept the batch.** None of these changes the structure or the data layout above. The index rewrite is M1's spec, so
     it comes first.

Already on the decision sheets and not needed before M5, M6 or M13: the several-phones transport, Today's city in Unity, and UI Toolkit
world-space panels for the balloon (a spike in the guide's block).
