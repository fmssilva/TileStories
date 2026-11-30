# How to implement the Lab in Unity: order, streams, migration (plan, 2026-11-30)

Read-only planning report. Nothing was built, run or changed. "(inferred)" marks a claim not checked on disk.

---

## 0 · The answer in ten lines

1. **The bottleneck is the single Unity lane**, not the number of agents. One Unity Editor and one Unity job at a time (`40-testing.md` 4.2.5) means
   every hour of that lane must go to work that only Unity can do. Every other stream exists to **feed that lane a ready kit**:
   - the ported pure rules;
   - drafted help texts;
   - the fixtures;
   - the Lab's reference print.
2. **The developer's idea is right in spirit but wrong in its host.** "Features first on a dev wall, then the Panorama" is the right shape. But
   the LivingRoom is a 3D room (a lamp, a painting and a camera on different walls, POIs at depth). It is not a flat painted panel, and it has
   no years and no Lisbon geography. So most new features cannot be shown or tested there.
   - **Fix:** add a second dev wall, *PanoramaSlice*: the Lab's own Lisbon picture and its decided content, ported once and printed on a wall at
     home.
   - Start the Panorama's skeleton and content **early, in parallel**, never at the end.
3. **The 22 m traps must be met by M0, not discovered at M12.** They are the U-shape, the texture limits, label crowding, sections, the
   along-river fit, the size of the config and undo, Held-Karp size, tracking drift, and performance. A synthetic **22 m scale fixture**,
   generated in M0, makes each of them testable in Tier A from the first block.
4. **§6's nine blocks are the right direction (bottom-up) but miss four pieces:**
   - the **Editor on the eight-tab index** (with the scope bar);
   - **the wall's new model** (plane and faces, zones and sections, uses);
   - **the screens** (Start, Onboarding, Explore, Settings);
   - **the guide** (tour, mascot, voice), which stories and routes both read.
5. **Code critical path:** M0 Ground → M1 Editor on the index → M2 Services → M3 The wall → M4 Time → M5 The guide → M8 Stories → M9 Routes →
   M10 Play / M11 The end → M13 Several phones. The map, the card's today and Feedback sit off the path and fill review waits.
6. **The real overall critical path is content**: historian text → frozen words → voice packs in two languages → media and Blender → the
   Panorama's Phase B and device pass. It must start now.
7. **Parallel worktrees with Unity builders are not worth it** on this 16 GB laptop:
   - a second Library;
   - a full import per copy;
   - one MCP;
   - shared hotspot files.

   What is worth doing:
   - a **Unity-free rules lane** in a git worktree (pure C# in an assembly with `noEngineReferences`, compiled and tested by `dotnet`);
   - spikes in **tiny throwaway Unity projects**;
   - FULL runs **overnight** on the main project.
8. **Each feature follows one recipe:** data shape + pure rules (ported Node tests) → Phase A gallery → Editor rows on the feature's index node
   (live sync) → Phase B on PanoramaSlice → device. Map authoring, sections and story beats go Editor-first; everything else runtime-first.
9. **Ports nearly 1:1:**
   - 17 `*-plan.js` rule files (about 2.3 k lines in `world/` alone);
   - the §3 data shapes;
   - the words;
   - the voice packs;
   - the media records;
   - the theme tokens (already `--ts-*`).

   **Rewritten:**
   - canvas effects → URP shaders and Volumes;
   - DOM screens → UI Toolkit;
   - BroadcastChannel → Nearby / Netcode;
   - the H8 picture → a mesh from footprints and LiDAR;
   - the three.js mascot → a rigged prefab.
10. **Milestones carry four review gates each:** the look (side by side with the Lab's approved print), the Editor walk-through, the device
    check, and the matrix rows. Twelve decisions only the developer can take close the report.

---

## 1 · Ground truth checked on disk

| Fact | Evidence |
|---|---|
| **The Unity version and packages.** Unity 6000.3.19f1. Installed: URP 17.3, AR Foundation 6.3.5, Immersal, glTFast, Input System, Test Framework. **Not installed:** Timeline, Splines, Addressables, Localization, Netcode, Unity Analytics (Services), ProBuilder, VFX Graph | `TileStories/Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt` |
| **The POI Editor today:** IMGUI, 3 tabs (Global Scene, Specific Marker, Detail Card), one partial class across many files, JSON-snapshot undo per gesture, live push by per-domain appliers | `10-structure.md` lines 715-833; `_5.1_Editor_Tab.md` §1.1, §1.2 |
| **The target Editor:** 8 tabs, the outline, the scope bar with `Profiled<T>`, `[VariesBy]`, `ProfileResolver` and a toolbar. "Nothing is built now" | `EDITOR_INDEX.md` §0, §5.8 |
| **Empty scaffolds:** `Runtime/Circuits`, `Telemetry`, `AI`, `UI/World/GuideCharacter`, `UI/Screen/{Onboarding, Scanning, Sharing, Gamification, Circuits}`, `Editor/{Validation, Baker, Wizard}` | `10-structure.md` §5 |
| **Already built in Unity:** markers, LOD, displacement, clusters, zoom; search, filter, results, minimap (`POISearchIndex`, `SearchTokenizer`, synonyms); the card, with 35 block views (Today Map, Wall Locator, Timeline and Dialogue among them) | `Runtime/POI/*`, `Runtime/UI/Blocks/*/*BlockView.cs` (35 files) |
| **The LivingRoom wall:** 26 POIs on three objects in a room (Lamp at z about -4, Painting at x -2, Camera at z about +2.2, plus 8 dev POIs). A 3D room, not a panel. Config 884 KB | `Assets/Apps/LivingRoom/config.json` |
| **The Panorama wall:** `MediaAssets/{Audio, Images, Models3D, Videos}`, all empty | `Assets/Apps/Panorama/MediaAssets` |
| **The test suites:** EditMode 2218 tests in about 4.4 min; FULL PlayMode 1155 tests in about 76 min; CORE about 12 min | `40-testing.md` 4.2 RUN TIMES |
| **The Lab:** 17 `*-plan.js` pure rule files (`world/*-plan.js` = 2326 lines); 216 test files, 3455 checks | `lab_src/src`, `_4.11` §8.12 |
| **Git:** no LFS; one worktree besides master (`C:/Users/franc/wtpub`); `Library/` is git-ignored. `.NET SDK` not installed | `git lfs ls-files` = 0, `git worktree list`, `which dotnet` |
| **The Library folder:** its size was not measured (`du` ran past 2 min). Expect several GB (inferred) | -- |

---

## 2 · The developer's idea: "LivingRoom first, then the big Panorama"

### 2.1 Verdict
Right shape, wrong host, wrong timing for the Panorama.

- **The shape holds:** framework first on a dev wall, then the real wall. It matches:
  - Tier A first (`40-testing.md` 4.1);
  - Phase A then B (4.4);
  - "a system moves to Framework only when a second wall needs it" (`10-structure.md` 1.1).
- **The host fails:** the LivingRoom is a 3D room. Its "wall" is a lamp, a painting and a camera on three surfaces at different depths. The Lab's
  domains assume **one painted, flat, measured panel** (`Wall.plane {w, h, cm_per_unit}`, `picture`, wall-space `pos {x, y}`, regions, sections).
  On the LivingRoom there is nothing to draw any of these on:
  - time's ghosts and patches;
  - the night floor;
  - the loupe;
  - map layers draped on the tiles;
  - the strip camera;
  - sections and the shelf per section;
  - the hunt's finds in regions;
  - put the tiles back;
  - the acts' grid reveal;
  - under the river;
  - Today's city.

  Nor does it have years (`built` / `lostIn`), a georeference or a story worth telling.
- **The suite would churn:** the LivingRoom is the fixture of 1155 PlayMode tests (`00-process` "Real fixtures, one home": never change an
  existing POI's identity fields; `40-testing` 4.2.3: "a fixture measures the framework, not the demo wall's choices"). Loading it with every
  new domain's content would make every content edit a shared-ground change, and so a CORE or FULL run.
- **Leaving the Panorama for last** leaves the 22 m traps (§2.3) and the content lead time (§4, stream C) undiscovered until the end.

### 2.2 Recommended: three walls, each with one job

| Wall | Job | Content | When |
|---|---|---|---|
| **LivingRoom** (exists) | The regression wall of what exists: markers, LOD, displacement, card, search | Unchanged. New domains add nothing to it unless a framework case needs it | Always |
| **PanoramaSlice** (new dev wall, name proposed) | The dev wall of every new domain: Phase B, hand tests, matrix rows | The Lab's authored wall ported once by a converter: its picture (`lab_src/assets/wall/lisbon_1755.jpg`), places, regions, time axes, georeference, stories, routes, games, questions, moments, voice packs. The Lab's content is **decided** and already in the §3 shapes. Physically: a true-scale print on a living-room wall, with an Immersal map, gives Tier D at home | M0 |
| **Panorama** (scaffold) | The real 22 m wall: scale, tracking, final content | M0: the skeleton (full-panel photo or orthomosaic, the U geometry, sections, Immersal map). Then content grows by domain as each one's Editor rows land | M0 skeleton; content from M3 on, in parallel |

Also in M0, an **Editor-only synthetic scale fixture**: a generated 22 m U-shaped wall with about 120 places, ~10 sections, full cards in two
languages, stories and routes. It is used only by tests and Tier A captures. It answers the scale questions years before the real content
exists. It plays the role the Lab's `world/long-wall.js` (six copies, about 10.1 m) played.

### 2.3 Its traps: behaviour that only shows at 22 m, or with the real content

| Trap | Why it hides on a small wall | Caught where |
|---|---|---|
| **The U-shape** | `Wall.plane` is one flat plane. The panel is U-shaped, so wall-space `x` must be the *developed* (unrolled) length with a list of faces mapping `x` to 3D. Markers at a corner, a camera seeing two faces, and the strip camera per section all depend on it. Decide it in the M0 data model, never retrofit it | M0 data shape + scale fixture; spike 1 |
| **The texture limit** | The Lab draws one canvas. Unity textures cap at 16384 px (inferred). At readable density a 22 m panel is far wider, so the wall copy must be tiled per section. That tiling is used by the night floor `max()` shader, the TimePatch stencil, map drapes, the puzzle and the acts | M3 (the wall copy as tiles), measured on the scale fixture |
| **Label crowding and the LOD budget** | Budget 25 "approved for the demo wall" (sheet 2). Long "· until 1755" names meet more often at 22 m (`_4.11` §8.1) | M3 Phase B on the fixture; spike 4 |
| **Sections** | `zone-plan.js` cuts by `sectionsForLength(realM, sectionM)`; about 10 sections at 22 m against 1-2 on the slice. They drive the story shelf, album sets, sounds and night layers (about 10 × 2 takes) | M3, M8, M11 on the fixture |
| **The along-river fit** | A homography per section, the strip camera, blending at the joins. Checked in the Lab only on a synthetic ten-section panel and "the Lab section split in two" (`_4.11` §8.3) | M6: the fit's tests on the fixture, then on real control points |
| **Route planning** | `route-plan.js`: Held-Karp up to `ROUTE_FLEX.exact`, then sweep + 2-opt. "Nearer end first on a long wall". Walking cost and the minutes only become real at 22 m | M9, EditMode on the fixture (timing budget per plan) |
| **Config size and undo** | The LivingRoom JSON is already 884 KB. The Panorama has ~120 places × card × 2 languages × audience / Depth variants (`Profiled<T>`), plus stories and routes: several MB (inferred). The Editor undo snapshots the whole JSON per gesture (`ConfigHistory`). Load time on the phone uses `JsonUtility` (inferred) | M0: measure on the fixture (load, save, one undo) before choosing a split (decision 10) |
| **Tracking** | Drift over 22 m, relocalisation when walking along, the museum's light, maybe several Immersal maps | Spike 1, at M0 |
| **Performance** | Overlays + Wall Life + video + URP Volumes + ~120 markers | Spike 2: synthetic at M0 (stress scene), real at M8 |
| **Content-dependent features** | Today's city on 14 km of coast (the Lab's H8 covers the Baixa only), the 1756-58 plan ("waits for the 22 m panel's Baixa section"), real today spots (Wikidata, confirmed), caption anchors, the hunt's finds, question banks, eyewitness quotes, night painting per section, voices | Content stream (§4 C), each landing on the Panorama when its domain's rows exist |
| **Guide staging at distance** | The leash / stand metres and "safe standing spots" (still TODO, sheet 2). Off-screen targets at 22 m need the edge arrow. The balloon must stay readable at 3-6 m | M5 on the fixture; device on the Panorama |

---

## 3 · The order

### 3.1 The milestones bottom-up, with the four missing pieces added

The arrows of `_4.11` §1 hold: nothing reads above itself. Corrected list (M = a milestone; each is several Worker blocks of the Architect's
size, `__AI_Architect.md` §5):

```
M0  Ground                 packages, domain folders, data slots, Lab->Unity converter, PanoramaSlice, scale fixture, rules lane
M1  Editor on the index    8 tabs + outline + registry (5.8 moves); then Profiled<T> + scope bar          [missing from §6]
M2  Services + screens     MediaRecord/Library, EffectDefinition/Use(+When), profile + motionOf, voice service
                           + Addressables packs, Start/Onboarding/Explore/Settings shell, consent + metrics  [screens missing]
M3  The wall               plane + faces (U), wall copy tiles, zones/sections, regions, condition scale, On tap,
                           Wall Life uses, numbers, topic rank, caption anchors, under the river            [missing as a block]
M4  Time                   TimeState, axes, control, presence, day looks (URP Volume), night floor shader, loupe
M5  The guide              mascot prefab + props, WorldTourController, stage, balloon/panel, voice + subtitles,
                           ladder/requests, guidance, Ask (offline intents), the ✦ menu                     [missing from §6]
M6  The map                georeference + Editor picker, GeoWarp/strip camera, GeoBake -> MapLayerAsset, drape,
                           Today's city, You are here, direction, Go see it; then the H8 city mesh
M7  The card's time/today  chip, condition line, When-first order, Today Map from place.today, Learn more block
M8  Stories and moments    StoryDefinition/Beat, StoryRunner (wall + reel), shelf, weave rule, acts on Timeline,
                           shows, journeys, grid-reveal and wipe shaders
M9  Routes + search        planner, state, runner, stack (Butterfly), strip, line, welcome, My list,
                           PlaceFinder ON the existing POISearchIndex, suggestions
M10 Play                   WallGame list, hunt, puzzle, quest, rally, sort, guess the year, pairs, family, bank, challenge
M11 The album and the end  What next?, postcard + story editor, selfie, visit card, medals/stamps, clip, share
M12 Feedback (rest)        corrections, opinion, study mode (SUS, UEQ-S), experiments, outbox services
M13 Several phones         Pass the phone, then the local link / Netcode, roles, the big screen (kiosk)
P1-P4 Panorama track       skeleton (M0) -> content per domain -> scale/device passes -> final content + voices
```

### 3.2 The critical path

**Code:** M0 → M1 → M2 → M3 → M4 → M5 → M8 → M9 → (M10, M11) → M13.

- **Why the guide comes before stories and routes:**
  - a story's teller is the guide or a cameo, and its lines are the voice;
  - a route's every stop plays that stop's tour (WorldTourController);
  - building either without the guide means stubbing it and coming back.
- **Off the path, the lane's fillers** (taken whenever the path waits on a review gate, a spike or content):
  - M6 the map (reads the wall and time only; stories' beat `where` can take a today spot later);
  - M7 the card's today (a leaf);
  - M12 Feedback;
  - the H8 mesh.

**Overall (what decides when the Panorama is ready):** the content chain.
- historian text, then the words frozen per place (`T` in en and pt);
- voice renders (Ryan · Duarte; Sonia · Raquel covers 1504 of 2732 lines, test10m);
- media (night per section, Le Bas, models: the gaiola, the mascot's rig and gestures);
- the H8 mesh with DGT LiDAR heights;
- the Panorama's Phase B and Tier D.

This chain is longer than the code (inferred), which is why it starts at M0.

### 3.3 Alternatives weighed

| Order | For | Against | Verdict |
|---|---|---|---|
| **A · §6's nine, bottom-up** | The Lab's own arrows; no retrofits | Misses the Editor shell, the wall, the screens and the guide; nothing shows on a device until late | Keep its direction, add the four pieces (§3.1) |
| **B · Visitor-first** (wall, guide, routes; time and map later) | Something demo-able early | Time touches every surface (markers, card, stories, games: B1 was built first for that reason). Retrofitting `TimeState` and `When` into finished views is the rework the Lab avoided | Reject |
| **C · Vertical slice** (one story route end to end, thin, then widen) | Early device proof, thesis demo | Thin layers get rebuilt; shared ground churns | Take its benefit as a **gate**, not as the order: at the end of M5, a **walking-skeleton device check** on PanoramaSlice (tour of one place, time moved, voice, the card) |

---

## 4 · Streams: what truly runs in parallel

**The constraints that decide it:**
- **One Unity job at a time:** a compile under a running test destroys the run (4.2.5); Auto Refresh guards only PlayMode runs.
- **One Editor per project folder.**
- **One UnityMCP:** "Unity has one owner" (`00-process` §1).
- **No worktrees for Unity work** (`00-process` §1).
- **A 16 GB laptop:** two heavy runs froze it twice (memory "look-for-safe-parallel-work").
- **The Architect commits; the developer reviews.**

### The lanes

| Lane | Who | Truly parallel with the Unity lane? | Output that feeds Unity |
|---|---|---|---|
| **U · Unity lane** (the only one in `TileStories/`) | One Worker at a time, the Architect between them | -- | Compiled code, scenes, Editor rows, PlayMode tests, captures |
| **R · Rules lane** | Opus + medium subagents (`00-process`: "a pure rule and its EditMode tests") | **Yes**, in a git worktree of `master` with no Unity attached, if the Rules assembly has `noEngineReferences: true` and `dotnet` compiles and runs its NUnit tests (decision 7). Merged only while lane U sits between jobs, then one Unity compile and the EditMode half | `Runtime/<Domain>/Rules/*.cs` + `Tests/Editor/<Domain>/*Tests.cs`, from the 17 `*-plan.js` files and their Node tests, case for case |
| **K · Kit lane** (docs and specs) | Sonnet subagents; the Architect | **Yes** (text only) | Per domain: a **port map**, in the pattern of the Lab's THEME_MAP and VOICE_MAP (each Lab module → Unity file; each Node test → EditMode test; each console scene → PlayMode test; each Editor row → index node → IMGUI file). Plus the `*Help.cs` (i) texts and Test guides drafted (ASCII, app-agnostic), the domain guide "version 0" from its decision sheet, and the Lab print to match |
| **C · Content lane** | The developer, the historian, the Architect (voice renders), Blender | **Yes**, fully | Per place: words in `T` with sources and years; stories as beats; questions; today spots; media records; voice packs; the Panorama photo, orthomosaic and measurements; the mascot rig and gestures; the gaiola; LiDAR heights |
| **S · Spikes** | A Worker, in **tiny throwaway Unity projects** (a different folder, so a separate Editor is allowed) | **Partly:** only while lane U is not running tests (RAM). Tier D needs the developer in the museum | Go / no-go numbers: tracking (1), performance (2), asset delivery (3), contrast (4) |
| **T · Long runs** | The Architect | **No** beside a BLOCK run. CORE every 4-5 blocks; FULL overnight on the main project (night mode), or on a warm second copy only if RAM was measured (decision 8) | Green trees to commit |
| **L · The Lab** | -- | Frozen as the spec, kept runnable and published | The look and flow reference for every review |

### What does not run in parallel (and why)
- **Two Unity builders**, even in worktrees:
  - a second `Library` with a full import (several GB, and a first import of tens of minutes, inferred);
  - RAM;
  - one MCP;
  - hotspot files: `WallConfigData.cs`, `WallSession.cs`, `POIEditorToolWindow.cs` / `.Constants.cs`, `config.json`, the asmdefs.
- **Editor rows** as a separate stream: they are IMGUI code that needs compiles and captures, so they stay in lane U. Their *texts* and
  *placement* go to lane K.
- **PlayMode tests** as a separate stream: they need Unity. Their *specs* (from the Lab's console scenes and the matrix) go to lane K.

### Hotspot hygiene that makes the lanes safe
- **M0 pre-creates every new domain folder with its `.meta`.** Two lanes creating the same folder make two GUIDs.
- **M0 gives `WallConfigData` its per-domain slots once** (`time`, `geo`, `stories`, `routes`, `games`, `moments`, `questions`, `medals`,
  `media`, ...), so later blocks add fields only inside their own domain's data class.
- **M1 turns the Editor's tab dispatch into a registry,** as the Lab did with `ED_TABS` / `ED_NODES`, so a domain registers its node without
  touching the shell.
- **Stage by path, never `git add -A`,** while lanes run (memory "stage-only-the-rounds-paths"). `__AI_Architect.md` §4 still says
  `git add -A`: that line needs rewriting for the Unity era.
- **One lane writes a wall's `config.json` at a time.** The content import into the Panorama config goes through lane U.

### How the Lab's habits transfer
| Lab habit | In Unity |
|---|---|
| The brief in `__AI_worker.md` `## And now`; one builder per round; the Architect verifies on disk and commits | Unchanged. Every brief also lists its **kit**: rules already ported, port map, help texts, the Lab print, fixtures |
| "Parallel, read only" sections | Lanes R, K and S, briefed the same way |
| The print (a composed PNG of states) shown at review | `TestEvidence/<Domain>/print.png`: the Phase A gallery and Phase B captures in Premium / Playful × light / dark, Expert / Fun, Text L, put **beside the Lab's approved image** of the decision sheet |
| The console's scenes and the matrix (16 rows × 14 columns) | PlayMode fixtures, one per scene; the matrix rows as parameterised PlayMode tests on PanoramaSlice (columns as parameters where they change behaviour) |
| Node tests of `*-plan.js` | EditMode tests, case for case (parity is the done-check of lane R) |
| The feature tests every round, core every 4-5, full every 12-15 | BLOCK / CORE / FULL (`40-testing.md` 4.2), counted by blocks |
| The self-test's NO EFFECT check (bad=1076) | Later: an Editor test that each row changes the preview, or the row is declared behaviour. Not a gate for the port (sheet 13: backlog) |
| Voice renders by the Architect after each round | Only after a place's words are frozen ("Ready for visitors"). Packs grouped per language as Addressables |

---

## 5 · Per feature: the recipe and the definition of done

### 5.1 The recipe (one block or several, always in this order)
1. **Kit ready** (lanes R and K): the data shape in C#, the pure rules ported and green, the port map, the help texts, the print to match.
   Check that the harness can reach the state (`40-testing` 4.1: "can the harness reach this state?" comes first). For example: the mock camera
   must reach the U-shape corner and the far end of 22 m.
2. **Runtime Phase A** (`Assets/Dev/<Domain>Gallery/`, fabricated data, one entry list for the harness and the tests). UI Toolkit screens get
   the UI Builder pass first.
3. **Look**: captures, design fixes, then the developer's look gate if the brief names one. Tests come after the accepted look (`00-process`
   ACT 2.3).
4. **Editor rows** on the feature's index node: (i), default, undo / redo / save, live push (a `LivePlayMode*Applier`), and a Test guide.
5. **Phase B** on PanoramaSlice: the console scenes and matrix rows as PlayMode tests, plus the composition test of 4.2.1 (A's output used by
   B, reached from `WallSession`).
6. **Scale check** on the synthetic fixture, wherever §2.3 names the feature.
7. **Device** (Tier C), batched per milestone, for anything visual in AR.

### 5.2 Editor-first or runtime-first

| Editor-first (the runtime has nothing to show without authored data) | Runtime-first (fabricated data proves it, rows follow) |
|---|---|
| The georeference: points, Pick on the map, snapping, proposals (3.1). The wall's faces and sections (3.1, 3.2). Regions and shapes on a POI (3.3.2). Story beats (6.4: Add, Move, Remove, the place per beat). Caption anchors. Questions' spots (Where today) | Time (the control, TimeState, looks). The guide's tour and stage. Story and reel playback. The route planner, runner and strip. Games. The album and the end. Feedback views. Search. Several phones |
| The Editor tool comes first with an EditMode test on the data it writes, then the runtime reads it | Phase A gallery first, then rows with live push |

### 5.3 Definition of done for one feature in Unity
- [ ] **Data:** one home for every field (§3 of `_4.11`); `Profiled<T>` on the fields that vary by scope; no Lab-only fields.
- [ ] **Rules:** ported with every Node case as an EditMode case; green.
- [ ] **Phase A gallery** green (Tier 0 + 0.5: contrast, 44 px targets, truncation) and captured.
- [ ] **Editor rows** on the index node: (i), default, undo / redo / save, live sync, Test guide; captured.
- [ ] **Phase B on PanoramaSlice:**
  - its matrix row(s) and console scenes as PlayMode tests;
  - a composition test from `WallSession`;
  - Calm, Reduce Motion, Text L;
  - **without the camera** (`30-ui-content`: every core feature reachable through the non-AR fallback, Explore).
- [ ] **The look** matches the decision sheet's image, in both styles and both modes, judged item by item, with the developer's gate.
- [ ] **Scale**, if listed in §2.3: green on the 22 m fixture.
- [ ] **Docs:**
  - `10-structure.md` lines;
  - the domain guide's status;
  - the To-100 % items taken or moved to the backlog;
  - the BLOCK tier green (CORE / FULL on schedule).
- [ ] **Device** batch passed (at the milestone).

---

## 6 · The migration, item by item

### 6.1 What ports almost one to one
| Lab | Unity | How |
|---|---|---|
| 17 `*-plan.js` (time, geo, geo-way, zone, story, story-shelf, moment, route, find, loupe, suggest, game, time-play, ask, capture, feedback, session) | `Runtime/<Domain>/Rules/*.cs`, pure | Lane R, file by file, with its Node tests |
| §3 data shapes (`Wall`, `Place`, `Card`, `Story` / `Beat`, `Route`, `WallTime`, `Georeference`, `MediaRecord`, `Question`, `Game`, `Moment`, `EffectUse`, `FeedbackSettings`) | `[Serializable]` C# classes in `<Domain>/Data/` | Lane R drafts; M0 places the slots |
| Words: `T {en, pt}`, `TAud`, `core/words.js`, `realstrings.json` | Content words stay data in the wall's JSON. UI words go to `CardStrings` tables (E6, E4: "unchanged"; `30-ui-content`: strings tables) | Converter + a key → owner map (`EDITOR_INDEX` 5.8 "Card Texts") |
| The voice packs (Azure MP3, 18 × 7.3 MB, about 130 MB) and their `.vtt` | Addressables groups per language and voice set; `GuideVoiceService` | After spike 3 |
| Media records (`core/media`, `MEDIA_MAP.md`) | `MediaRecord` + one library file per wall (a guess in `EDITOR_INDEX` 5.8), sub-folders per home (D20) | Converter |
| Theme tokens (`--ts-*` per style × mode × knob) | `ThemeAsset` → generated USS (already the Unity names) | Check, then fill the playful knobs |
| The Lab's authored wall content | PanoramaSlice's config | One converter script (Python or Editor C#), run once, kept as a fixture builder |
| Effect looks by kind (with Calm, Reduced and still declared) | `EffectDefinition` kinds incl. Time of day; `EffectDirector` | Port the declarations as data |

### 6.2 What is rewritten
| Lab technique | Unity | Milestone |
|---|---|---|
| A canvas picture of the wall | The AR feed + a tiled wall copy per section (16k limit) | M3 |
| DOM markers and labels | uGUI world-space (exists): `MarkerOverlapResolver`, `PlaceNumberRule` prefix, `TopicRankRule` | M3 |
| The night floor's canvas `lighten` | A shader `max()` on the wall copy's material | M4 |
| The day's grades on the canvas | URP Volumes (`DayLookVolume`) + painted layers per section | M4 |
| The time glass drawn flat | A stencil-masked `TimePatch` under a screen circle | M4 |
| CSS / canvas grid reveal; act 4's wipe | A grid-reveal shader; a wipe mask the visitor drags; Timeline tracks (`WallSceneActs`) — **Timeline needs installing** | M8 |
| The DOM screens, sheets and reel | UI Toolkit (UXML / USS): `ReelView` + `PlayableDirector`, landscape letterbox | M2, M8, M11 |
| The DOM POI Editor | IMGUI POI Editor on 8 tabs (decision 4) | M1 |
| The three.js `.glb.js` mascot; props fit from the model's top | A prefab with Animator, bone sockets, one fit per model, headwear hidden under a prop | M5 (content: the rig) |
| The H8 pre-rendered Blender picture | A mesh from the 3366 footprints + DGT LiDAR, a few cm proud of the wall | M6 (late) |
| The map layers baked at load | `GeoBake` into `MapLayerAsset` files in the Editor | M6 |
| BroadcastChannel + iframe | Pass the phone; then Nearby or Netcode / Relay (decision already on sheet 11) | M13 |
| `localStorage` | A save file (`RoutePlace`, `StoryMemory`, album) via `DeviceStateStore` (exists for tests' isolation) | M9, M8, M11 |
| The Web Speech API | Platform speech (`SpeechInput`); the search's voice already exists in Unity | M9 |
| The stand-in front camera; canvas read-back | The real front camera; `ReadPixels`; the native clip recorder | M11 |
| The console scenes, self-test | PlayMode tests | every M |

### 6.3 What must be verified on device (Tier C / D)
1. **Tracking** on the real 22 m U: drift, relocalisation, corners, light (spike 1).
2. **Performance and heat** over a real session: overlays + Wall Life + video + Volumes + ~120 markers (spike 2).
3. **First open and download** of the packs: the Wi-Fi rule and the budgets (spike 3).
4. **Contrast** of Today's city, labels and badges on the real glaze (spike 4).
5. **Legibility** at viewing distance:
   - the balloon;
   - labels at 3-6 m;
   - Text L.
6. **Audio:**
   - Bluetooth latency against the subtitles;
   - the earbud check;
   - the audio mix.
7. **Native APIs:**
   - the front camera;
   - `ReadPixels`;
   - the clip recorder (ReplayKit, MediaProjection);
   - the share sheet;
   - `geo:` / Maps / Street View URLs.
8. **Accessibility:** a screen reader (stamps' names, `30-ui-content`), Reduce Motion from the OS (inferred), haptics.
9. **Networking:** Nearby between two real phones; the kiosk build as the big screen.
10. **Permissions:** camera, microphone, (location if used).

### 6.4 Risks, ranked

| # | Risk | Mitigation |
|---|---|---|
| 1 | **Tracking a 22 m U-shaped panel** fails or drifts. Everything AR depends on it | Spike 1 at M0. Plan B (several maps, or one per section) decided after it. Every feature also works without the camera |
| 2 | **Content lead time** (historian, voices, night per section, mascot rig, LiDAR) | Lane C starts at M0, with a per-domain content checklist; voice renders only after words freeze |
| 3 | **The Editor restructure** (M1) is shared ground across 155 items and their tests | Two blocks (tree and moves, then the scope bar), as the Lab split P3.5a/b; FULL after each |
| 4 | **Code reading a declared field directly** breaks once it is `Profiled<T>` (the Lab's P3.5b risk 1) | M1b before any new domain declares a varying field; a guard test (Lab's 4.3 "guard against direct readers") |
| 5 | **Duplicating what exists:** a new `Runtime/Find` beside `POISearchIndex`; new `Today Map` / `Timeline` views beside the existing block views; a `Runtime/Telemetry` scaffold beside `Runtime/Feedback` | The port map marks "extend, not new" (`20-code-quality`: "prove it isn't already built") |
| 6 | **The PlayMode suite outgrows FULL ≤ 90 min** (1155 tests today; the Lab adds 16 matrix rows × columns and ~200 scene files) | A test assembly per new domain (`_4.11` §6 A). Core-tagged critical paths only. `Test_Suite_Review` at each maintenance |
| 7 | **Config size and JSON-snapshot undo** at Panorama scale | M0 measurement on the fixture; decision 10 |
| 8 | **Missing packages** (Timeline, Splines, Addressables, Netcode, Analytics, Localization if chosen) arrive mid-milestone and recompile the world | Install them in M0; Netcode and Analytics at their milestone |
| 9 | **Repo bloat:** voice packs, video and models in git without LFS | Decision 6 before the first pack lands |
| 10 | **Shader / URP work** (night floor, stencil, grid reveal, drape) is new ground for the agents | Spike them in the tiny project during M3; Opus High for those blocks |
| 11 | **The 260-character path limit** (a worktree in the scratchpad broke a build) | Short worktree paths (`C:/Users/franc/wt*`) |

---

## 7 · Milestones, gates and size

Size = Worker blocks, each of the Architect's size (one owner or a few kinds, plus tests and docs): **S** 1-3 · **M** 4-8 · **L** 9-15
(inferred). No dates.

| M | Contents | Size | The developer's review gate (specific questions) |
|---|---|---|---|
| **M0 Ground** | Packages (Timeline, Splines, Addressables); domain folders and data slots; the Rules asmdef; Lab → Unity converter; PanoramaSlice in Tier A + its print and Immersal map; the 22 m scale fixture; config size measured; spikes 1 and 3 started; Panorama skeleton (photo, U faces, sections) | M | "Is PanoramaSlice your painting, at true scale, on the living-room wall?" · "Do the U faces and sections match the real panel?" · Spike 1 numbers: one map or several? |
| **M1 Editor on the index** | a: 8 tabs, outline, registry, the §5.8 moves, dev settings out of `config.json`. b: `Profiled<T>`, `[VariesBy]`, `ProfileResolver`, scope bar, toast, tint | L | "Each tab opens as the outline in 2 s?" · "The scope bar writes the right cell (Playful only) and Undo names it?" · FULL green |
| **M2 Services + screens** | `MediaRecord` / Library (5.1), effects with When, profile (audience, Depth, style, mode, text, motion), `motionOf`, voice service + packs (Addressables), Start / Onboarding / Explore / Settings shell, consent + metrics | L | "Onboarding asks who and how long, and Explore works without the camera?" · "A pack downloads after install within budget?" (spike 3) |
| **M3 The wall** | Plane and faces, tiled wall copy, zones and sections (cutter), regions, condition scale, On tap and its looks, Wall Life uses, numbers, topic rank, caption anchors, under the river | L | Captures at the slice and on the fixture: "Labels at 22 m readable? The budget right?" · Device: "On tap and uses on the printed slice" |
| **M4 Time** | `TimeState`, axes, control (slider, radial day), presence, day looks (Volumes), night floor shader, loupe (stencil), What changed | L | Side by side with `time_1/2.jpg`: "Night, dawn and dusk read on the phone?" · "The loupe's glass in perspective?" |
| **M5 The guide** | Mascot prefab and props, WorldTourController, stage, balloon and panel, voice + subtitles, ladder, requests, guidance, Ask (offline), the ✦ menu grouped | L | **Walking-skeleton device check** on the slice: a place's tour with time moved, voice, the card |
| **M6 The map** | Georeference Editor (picker, snap, proposals), GeoWarp / strip camera, GeoBake, drape and looks, Today's city, You are here, direction (tracked yaw), Go see it, Street View; then the H8 mesh | L | "The fit's error per section on the fixture?" · Spike 4: contrast on real tiles · "The city mesh rises like the Lab's H8?" |
| **M7 The card's time / today** | Chip, condition line, When-first, Today Map from `place.today`, Learn more block, gallery by date | S | `card_1/2.jpg` side by side |
| **M8 Stories and moments** | Story data and runner (wall + reel), shelf, weave rule, acts on Timeline, shows, journeys, grid-reveal and wipe shaders | L | "A reel and the acts on the slice, on device?" · Spike 2 (real): performance with acts + video + looks |
| **M9 Routes + search** | Planner, state, runner, stack, strip, line, welcome, My list, PlaceFinder on `POISearchIndex`, suggestions | L | Matrix rows "A tour", "A topic route", "S5", "Your own route" green · "The planner on the 22 m fixture: nearer end first?" |
| **M10 Play** | Game list, hunt, puzzle, quest, rally, sort, guess the year, pairs, family, bank, challenge | L | Matrix rows for the games · `play_1/2.jpg` |
| **M11 The end** | What next?, postcard + story editor, selfie, visit card, medals and stamps, clip, share | M | Device: front camera, `ReadPixels`, clip, share sheet |
| **M12 Feedback** | Corrections form, opinion, study mode, experiments, outbox (Web3Forms, Analytics, Apps Script, offline queue) | M | "A correction arrives as a readable email?" · "A study session gives one sheet row?" |
| **M13 Several phones** | Pass the phone; the local link / Netcode; roles; the big screen | L | Two real phones + the kiosk build |
| **P (Panorama track)** | P1 skeleton (M0); P2 content per domain as its rows land (from M3); P3 scale and Tier D passes (after M5, M8, M9); P4 final content, voices, the "Ready for visitors" gate | -- | Per pass: "Ready for visitors?" (8.1) per language |

**Maintenance:** every 12-15 blocks (`Test_Suite_Review`, `Code_Health_Review`, `Guidelines_Review`); a FULL before each milestone close and
each device session.

---

## 8 · One-page picture (for a diagram)

```
                       time ─────────────────────────────────────────────────────────────▶
DECISIONS  [D1-D12]──┐
                     ▼
U  Unity lane   M0 ─ M1a ─ M1b ─ M2 ─ M3 ─ M4 ─ M5 ─╳─ M8 ─ M9 ─ M10 ─ M11 ─ M13
   (one job)                       ▲  ▲    ▲    ▲  ▲  ▲ fillers while gates wait: M6, M7, M12, H8
                                   │  │    │    │  │  └─ walking-skeleton device gate (╳)
R  Rules lane   ═══ ports *-plan.js + Node tests → EditMode (worktree, dotnet) ═══════▶ merged between U jobs
K  Kit lane     ═══ port maps · help texts · test specs · domain guides v0 · Lab prints ═▶ one kit per U block
C  Content      ═══ historian → words frozen → voices (en, pt) → media / Blender / LiDAR ═▶ Panorama P2-P4
S  Spikes       [1 tracking][3 delivery]──[2 perf synthetic]──────[4 contrast]─[2 perf real]
T  Long runs        CORE every 4-5 U blocks · FULL overnight, before each milestone close / device session
P  Panorama     P1 skeleton ──── P2 content lands per domain ──── P3 scale + Tier D ──── P4 final + voices
L  Lab          frozen, published: the spec for every look gate
```

**The rule of the picture:** only lane U touches `TileStories/` with Unity open. R, K, C, S, T and P hand their outputs to U through the
Architect, between U's jobs.

---

## 9 · Decisions only the developer can take

1. **The dev walls.** The LivingRoom is a 3D room and cannot show the panel-based features. Options:
   - (a) LivingRoom only;
   - (b) LivingRoom for regression + a new PanoramaSlice dev wall (the Lab's picture and content, printed at true scale at home, with an
     Immersal map) + the Panorama skeleton from M0;
   - (c) straight to the Panorama.

   **Recommended: (b).**
2. **The U-shape in the data.** The panel is not one plane. Options:
   - (a) one wall with a developed length `x` and a list of faces (planes) in 3.1 Tracking;
   - (b) three walls (three configs);
   - (c) a curved surface model.

   **Recommended: (a)**: sections, routes and the strip camera are already 1D along `x`.
3. **The code structure** (sheet 0, q1). Options:
   - (a) A as proposed;
   - (b) A + one Rules assembly per domain or in total, with `noEngineReferences`, so rules compile outside Unity;
   - (c) B, one assembly per domain.

   **Recommended: (b)**: it enables the parallel rules lane and enforces "rules are pure".
4. **The POI Editor's form for the eight tabs.** Options:
   - (a) restructure the existing IMGUI window first (M1), then add every new row on its node;
   - (b) add new rows in the old 3 tabs now, restructure later;
   - (c) rewrite in UI Toolkit.

   **Recommended: (a)**: (b) builds every row twice; (c) throws away `_5.1` §0's hard-won rules and tests.
5. **The order** (sheet 0, q2). Options:
   - (a) §6's nine as written;
   - (b) §6 corrected (§3.1 here: the Editor shell, the wall, the screens and the guide added; the guide before stories and routes) with a
     walking-skeleton device gate after M5;
   - (c) a vertical slice first.

   **Recommended: (b).**
6. **Large media in git** (voice packs, about 130 MB; video; models; no LFS today). Options:
   - (a) Git LFS for `Assets/**/MediaAssets`, audio, video and models;
   - (b) keep heavy media outside git (a content folder, Addressables remote);
   - (c) as now.

   **Recommended: (a)** before the first pack lands.
7. **The tool for the rules lane.** Pure C# can be compiled and tested outside Unity only with the .NET SDK installed. Options:
   - (a) install it; lane R runs in parallel;
   - (b) no; rules are written in parallel but tested only in lane U.

   **Recommended: (a).**
8. **Where long runs go.** Options:
   - (a) FULL overnight on the main project;
   - (b) a second warm project copy for CORE and FULL beside the day's blocks (a second `Library`, RAM on 16 GB).

   **Recommended: (a)**; (b) only after measuring RAM with both Editors open.
9. **When final content starts.** Options:
   - (a) now, in parallel: the historian, the Panorama photo and orthomosaic, the Immersal mapping, the mascot rig, the LiDAR;
   - (b) after the features.

   **Recommended: (a)**: it is the longer chain.
10. **The config's size.** `config.json` is one file per wall (E6); at Panorama scale it may reach several MB with undo per JSON snapshot.
    Options:
    - (a) keep one file;
    - (b) split per domain (wall, places, stories, routes, media library), with undo per file.

    **Recommended:** measure in M0 on the 22 m fixture, then (b) only if load, save or undo exceed a budget you set (e.g. undo < 100 ms,
    inferred).
11. **The authoring home for the historian's content before the Unity rows exist.** Options:
    - (a) a shared sheet per §3 shape (places, stories, questions) with an importer;
    - (b) the Lab's Editor + the converter;
    - (c) wait for the rows.

    **Recommended: (a)**: positions and regions are placed later in the Unity Editor on the Panorama picture.
12. **Tracking plan B** (after spike 1): one Immersal map for the whole U, or one per face or section with handover. **Recommended:** decide
    on the spike's measured drift; no code depends on it before M3.

Already on the decision sheets and **not blocking the start**: Today's city in 3D (sheet 4, q1), the map engine (sheet 4, q2), the networking
(sheet 11, q1), the shared hunt, the ✦ menu's grouping (sheet 6), the name clean-ups (q4, q5). They gate only M5's menu, M6 and M13.

---

## Appendix A · Lab domain → Unity home → port or rewrite (summary)

| Domain | Lab `src/` | Unity home | Port | Rewrite | Extend existing |
|---|---|---|---|---|---|
| Services | `core/*`, `services/*`, `components/*` | `Runtime/Core`, `UI/Theme`, `UI/Components`, `AI/Voice`, `Core/Media` | words, tokens, effect looks, media records | voice playback (Addressables) | `ThemeAsset`, `CardStrings`, `DevLog` |
| The wall | `world/places`, `zones`, `zone-plan`, `labels`, `on-tap`, `wall-life` | `Runtime/POI`, `UI/World` | `zone-plan` | the wall copy, On tap view | markers, LOD, overlap |
| Time | `time-plan`, `time-*` | `Runtime/Time` (new) | `time-plan`, `time-play-plan` | control, looks, shaders | the card's Timeline block |
| The map | `geo-plan`, `geo-way-plan`, `map-layers`, `city-screen` | `Runtime/Geo` (new), Editor picker | `geo-plan`, `geo-way-plan` | drape, bake, H8 mesh | Today Map, Wall Locator blocks |
| The card | `card/*`, `blocks/*`, `media/*` | `Runtime/Blocks`, `UI/Blocks`, `UI/Screen/Cards` | -- | -- | 35 block views; the 28th kind `learn_more` |
| The guide | `guide/*`, `mascot/*`, `guidance/*`, `agent/*`, `world-tour` | `Runtime/Guide` + `AI` + `UI/World/GuideCharacter` | `ask-plan`, the guidance catalogue | mascot, stage, balloon | `AudioGuide` service, Dialogue block |
| Routes and search | `route-plan`, `find-plan`, `loupe-plan`, `suggest-plan`, `route-*` | `Runtime/Circuits`, `Suggest`; Find on `POI/POISearchIndex` | all four plans | strip, line, welcome | search, filter, results, minimap |
| Stories | `story-plan`, `story-shelf-plan`, `moment-plan` | `Runtime/Stories` (new) + Timeline | three plans | reel, acts, shaders | Story Chapters block |
| Play | `game-plan`, `wall-*` | `Runtime/Games` (new) | `game-plan` | the games' views | KnowledgeCheck, Collect blocks |
| The end | `screen/album`, `capture-plan`, `visit-card` | `Runtime/Album` (new) | `capture-plan` | capture, clip (native) | `UI/Screen/Sharing` scaffold |
| Feedback | `feedback/*` | `Runtime/Feedback` (new; replaces the empty `Telemetry` scaffold, inferred) | `feedback-plan` | outbox services | the Feedback block view |
| Several phones | `phone/session-plan`, `shared-play` | `SharedSession` | `session-plan` | networking | -- |
| The Editor | `editor/*` | `Editor/POIEditor/<Tab>/` | `tree.js` → registry; `scope.js` → `Profiled<T>` | 8-tab shell | 155 existing items moved per `EDITOR_INDEX` 5.8 |

## Appendix B · The 22 m scale fixture: what it must contain
- A U-shaped panel, about 22-23 m developed, three faces, ~2 m tall (inferred; real numbers in M0 from the photo and measurements).
- About 120 places with long and "· until 1755" names, categories, levels, regions; about 10 sections; finds per section.
- Cards with every kind, in two languages and audience / Depth variants (for config size and undo).
- A wall copy texture at the target density (to force the tiling).
- Stories with beats across sections; routes of 5, 15 and 40 stops (Held-Karp versus sweep); a georeference with control points per section.
- Used by EditMode (size, planner timing, fit error), by PlayMode at the 390 × 844 frame (crowding, edge arrows), and by a stress scene for
  spike 2.
