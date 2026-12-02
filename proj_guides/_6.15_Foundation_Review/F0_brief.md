# F0 · Fundações: the round briefs

- Source: `B_structure.md` (S1-S5, G1-G9, §6), `C_editor.md` (M1, M2, M7, §7), `G_editor_hierarchy.md` Part 2 (the alert panels, one policy for automation). Plan row: `_6.0` §4.2 F0.
- **Four rounds: F0a, F0a2, F0a3, F0b** (F0b = F0b1 + F0b2 since 2026-12-02: its section). Why:
  - two owners (the wall's data path + the Editor shell's parts; the index's rows + generic drawers): `__AI_Architect.md` §5 "two owners = two rounds";
  - F0b writes `EditorIndex.json`, which Lab L2c, then L2d, write first: one writer at a time. F0a, F0a2 and F0a3 never touch the index;
  - F0a = the two new patterns (document family, static drawers) + their guards G2, G5, G9; F0a2 = the central lists, G1, G3, G4, G6-G8 and `DOMAIN_TEMPLATE.md` (a known guard form applied to listed places). One round would pass the worker's ~500 k token budget;
  - **F0a3 = the dialogs policy, split from F0a2** (the developer placed it in F0a2; it does not fit there): F0a2 already carries a budget stop order (8 sub-steps near the ~500 k limit); another owner (the Editor's popups, the build and Play gates, every test assembly) than F0a2's lists and guards; F0a2's goal is "no Editor change", this round changes what the Editor does under automation; it touches every test asmdef (shared ground: its own CORE, its own brief critic); it can go to a fresh worker with no F0a2 context;
  - T1b (test fixtures) fits before F0b, so the Unity lane never waits for the Lab; F0a3 runs before T1b, so T1b's many runs already start through `Preflight()`.
- Lane order: T1's night FULL → **F0a** → **F0a2** → **F0a3** → T1b → **F0b** (after L2c and L2d are committed) → M2a. Lab L2d runs before F0b: it writes the node `scope`, the row families and M2's row fields; F0b reads them.
- Paths below are relative to `TileStories/Assets/Framework/` unless they start with `proj_guides/` or `Apps/`.

## Architect, before launch
1. `.clinerules/10-structure.md` §1.4, add these lines (the worker follows them, never edits the rule; the last one after F0a2 writes the file):
   ```markdown
   - **Registries, one idiom.** Runtime: an instance, composed by a pure function in AppShell (called by boot, the Editor, the bake and tests) from each domain's `<Domain>Registrations.Register(...)` (document families and new registries; actions keep `<Domain>Actions.Register(ActionRegistry)`), reset by `StaticState`. Editor discovery: an attribute + `TypeCache`, the `TileStories.Editor` assembly only. `.Shared` only where a wall app already extends it (`BlockRegistry`, `ElementRegistry`, `NavElementRegistry`, `CardServices`, `CardStringSources`); never a new one. Never an unguarded hand list another domain must remember.
   - **Levels guard assemblies, not data:** any domain reads any record through `TileStories.Data`.
   - **Editor drawers:** static `Draw(EditorPartContext)` + `[EditorPart(id)]` in `<Domain>/Editor/`; no new `partial class POIEditorToolWindow`.
   - **A wall document:** one `WallDocumentFamily`; never a new root field on `WallConfigData`, never an own loader.
   - **New domain:** `proj_guides/DOMAIN_TEMPLATE.md`.
   ```
2. Brief critic on each round (new patterns + shared ground): `__AI_Architect.md` §6.
3. F0b only: L2c and L2d committed (`ROUND_L2d.md`: the moves, node `scope`, the row schema); nobody else writes `EditorIndex.json`; node 1.3.2's four parts without a drawer (`ap:start`, `ap:onb`, `s8onb`, `gd:g:pages`; block M2.0) settled first: a drawer, or the node retagged M2. Until then `M2.0` cannot join `builtBlocks`.
4. After F0a's gate: the drawer and document lines checked against what was built; after F0a2's: the registry line + `DOMAIN_TEMPLATE.md`; after F0a3's: skills `unity-test-run` §1 and `device-session` call `EditorAutomation.Preflight()` and `Begin("mcp")` (the reflection step on `ShowPopups` leaves them), `_5.1` "Popups" names the switch, the memory notes on the dialog freeze are retired; after F0b's: `_5.1` + skill `editor-rows` name the generic families.

---

## `And now: Unity block F0a -- Wall data path + Editor shell · one document pattern, static drawers on a context`
**Architect decisions (2026-12-02, they win over the text below):**
- `TimeValidator` on the real LivingRoom `time.json`: list its findings in the plan gate. Zero findings → wire it now. Any finding → the wiring waits for M4; the seam is built and tested on a test wall only.
- Packed folder-family bake: decide the shape in the Options table and write it in the report; build it in M3 with its first real family. No code without a user.
- Line numbers below predate the T1 merge (d273c58): find by name.
- Do not save anything under `Assets/` before the Architect's go on your plan gate: the night FULL runs first.
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Lab rounds run beside you on Lab paths. Heavy lock `%TEMP%/ts_heavy.lock` for every run; a run needs ≥ 1.5 GB available. Commit nothing. Plan gate: `__AI_worker.md` §3.5.
Goal: a new domain adds a wall document and an Editor drawer **without an unguarded central list**, and a guard fails when it forgets. No visitor-facing change, no data change.
Replaces (every old path; none survives beside the new one):
- `WallTimeHost.Load` (`WallTime/Runtime/State/WallTimeHost.cs:54-71`, own `File` / `LoadText`): **migrated** to the session's documents;
- `WallTimeBakeStep` + menu `TileStories/Data/Bake wall time`: **deleted**, the shared bake writes the same file;
- the three name skips (`WallDataSource.cs:59`, `WallDataStore.cs:55`, `WallDataValidator.OtherOwnersFiles` `:42,58`): **deleted**;
- `WallDataFileMap.CurrentVersion` (`:39`), `FamilyOf` (`:83-91`), `LivePlayModeConfigDispatcher.FamiliesOf` (`:57-68`): **migrated**, they read the registry (the map's table itself untouched);
- validator V5 (`WallDataValidator.cs:60-63`): **merged**, the one "no family" check (G5 calls it; no second scan);
- `CanonicalJsonWriter.RecordText` (`:75`, no caller today, stamps the global version): **migrated** (the family path's writer, the family's version) or **deleted**;
- the window's config-only edit path (`ConfigHistory.cs:14-45` mutation scope, `:223-241` `ApplyHistoryStep`; `ConfigFileIO.cs:36,62-70` Save / Load; `_savedTexts`): **merged** into one document set;
- "a drawer is an instance method of `POIEditorToolWindow`" (`EditorPartRegistry.cs:40`): **merged** (both forms accepted; legacy partials stay, the list only shrinks);
- `WallTime/Editor/POIEditorToolWindow.WallTime.cs` (its 5 window fields `:18-22`, its own file read `:55-68`): **migrated** to a static drawer reading the family's record; the partial **deleted**;
- `BuiltNowBlock = "M1"` (`EditorPartRegistry.cs:17,62`): **deleted**, `BuiltBlocks` set.
- Stay outside the registry, as today: the `dev` pseudo-family (developer switches) and the `#whole-wall` history key.
First open: nothing new. The POI Editor and LivingRoom in Play look and behave as before: same outline, same 3.1.4 Time rows (read-only), same "(26 POIs)" line, foldouts keep their state across a compile, LivingRoom shows no new error or warning at load, Save or bake, `Data/` unchanged on disk.
Read: `ctx.py PoiEditor`, `ctx.py Wall --focus Runtime/WallData`, `ctx.py WallTime`; `B_structure.md` (all); `_6.0` §1-§3; `_6.3_M1_Data_Kit` README + `undo_and_io.md` + `runtime_bake.md`; skill `editor-rows` (drawer rules only).
Editor nodes: none (no row added, moved or renamed; `EditorIndex.json` untouched).
Guards, every one in this round:
- a pure function over a given list + one call on the real tree; a planted case is handed to the function, never left as a type or method in a scanned assembly;
- Editor discovery reads only the `TileStories.Editor` assembly;
- real-file precondition (> 0 scanned), shrink-only allow-list with a reason per line.
Build (in order):
1. **`BuiltBlocks` as a set (G2).** `EditorPartRegistry.BuiltBlocks = { "M1" }`; `Required` reads it. A node is required when its `block` equals a built block exactly; compound blocks (`M1 · M12`) are not required, as today. F0b adds `M2.0`.
   - Acceptance (`EditorPartRegistryTests`): `MissingDrawers(real index)` is empty; with a set of two blocks handed in, a planted part of the second block without a drawer is reported.
2. **`WallDocumentFamily`, `time.json` first (G5).**
   - Runtime descriptor in `Wall/Runtime/WallData/`: family id (= the file's `format`; `time.json` → `time`), file or item-folder pattern, record type, current version, owner.
   - Composition: a pure function in AppShell (as `AppActions.Build()`), from each domain's `<Domain>Registrations.Register(...)`; called by boot, the Editor, the bake and tests. No lazy self-filled static. A holder in Wall is reset by `StaticState` or allow-listed with its reason. `AuthoringWallDataSource.LoadFolder` (callers: `WallDataBaker.cs:42`, `ShippedTextCharacters.cs:49`, `TestKit/PlayMode/TestWall.cs:18`) works with no boot.
   - Legacy families: today's `NodeFiles` + `places/` through an adapter over `WallDataFileMap` (`WallConfigData` gains nothing).
   - Editor-side per family (validator rules, migrations), in the owner's `Editor/` or its `Runtime/Rules`, found by family id. A family's validator receives the whole document set; its findings join `WallDataValidator.Run` as `WallDataFinding`; warnings stay warnings. `TimeValidator` findings on the real LivingRoom file: listed in the report before they are wired.
   - Runtime read: a host reads its record through one call on the session's documents (named in the report). `WallTimeHost` keeps no `File` / `LoadText`; `IsReady` / `Ready` timing and `Use()` for tests unchanged.
   - Device layout unchanged: `index.json` + `index.header.json` as today, one compact file per record family at `StreamingAssets/<Wall>/<file>`. Which walls bake: the config's filter (`WallDataBakeStep.cs:20-24`).
   - Folder families (M3's zones, stories): baked to one packed file per folder (Android cannot list StreamingAssets). Shape decided and unit-tested on a test family; no real one.
   - The window: one document set (the config + one record per record family). Dirty check, `Record`, Undo / Redo, Save and the push read the set; no second history, no second Save. Save and `WriteFolder` never delete a family's file they did not write (today's delete loops: `WallDataStore.cs:115-122`, `:135`).
   - Live push: `ILivePlayModeApplier` unchanged; time has no applier (M4); only `FamiliesOf` resolves through the registry. The interface for record families: decided in the Options table, built in M4.
   - `time.json`'s rows stay read-only (editing = M4).
   - Canonical text of a record ≠ the wall's `time.json`: **stop**, the diff in the report as a question; never rewrite the wall's file in this round.
   - HOW still open (descriptor shape, the session's documents call, the holder): skill `domain-planning` "Options", recommendation taken, tables in the report.
   - Acceptance:
     - the string `time.json` appears in code only in WallTime's family registration (comments and help text excepted); `OtherOwnersFiles`, both skips and `WallTimeBakeStep` gone (grep in the report);
     - a LivingRoom copy: open + Save and `WriteFolder` leave every file present and byte-identical, `time.json` included (`WallDataStoreTests`; its `:44` assertion rewritten);
     - bake to a temp folder before and after (`WallDataBaker.Bake(data, wall, tmp)` + the time bake): SHA-256 of `index.json`, `index.header.json`, `time.json` equal (in the report);
     - a store edit of a `time.json` field: one Undo restores the file's text, Redo the edit, Save writes only `time.json` (EditMode, real `WallDataStore` + `DocumentHistory`);
     - `WallDocumentFamilyTests`: a planted file under `Data/` with no family fails, two families claiming one file fail, every real file of `Apps/*/Data/` has exactly one family (> 0 files read);
     - LivingRoom: findings at load, Save and build moment = the list before the round.
3. **Static drawers on an `EditorPartContext` (G9).**
   - `EditorPartRegistry` also accepts `static void Draw(EditorPartContext ctx)` on a class of the `TileStories.Editor` assembly. `Drawers` holds both forms; the outline builds an `Action` (instance) or `Action<EditorPartContext>` (static), never `MethodInfo.Invoke` (`Outline.cs:46-49`).
   - Context, the minimum: the record by family + read access to the config (the wall's languages), the wall's data folder, the undo + live-push scope, the kit rows and the framed foldout (delegating to the window's `FieldRows` / `RowLayout` / `DrawFramedFoldout`; no kit rewrite), repaint, the current scope cell (the start look until M2's scope bar; settable by tests).
   - Foldout state: by part id, in `SessionState` (survives a compile, as `[SerializeField]` does today); default collapsed; no field on the window.
   - Proof: WallTime's part → a static drawer class in `WallTime/Editor/`.
   - Ratchet: the files declaring `partial class POIEditorToolWindow`; the test takes the list (today's count in the report, one less after the proof); a new one fails; the list only shrinks.
   - Acceptance: on the real window (`PoiEditorWindowHost`) 3.1.4 draws the same axis titles and stop lines as before (test) + capture before / after, dark skin; `Problems` empty on the tree; handed to the function: a static drawer with a wrong signature is reported, a new partial file is reported; a foldout opened, then a fresh context: still open.
TEST PLAN:
- Baseline: none (last green = `d273c58`). Tree moved since → EditMode `TestKit` guards only.
- Feature, per step (EditMode unless said):
  - 1: `EditorPartRegistryTests`;
  - 2: `WallDataFilesTests`, `WallDataStoreTests`, `WallDataValidatorTests`, `WallDataBakeTests`, `WallDataMigratorTests`, `DrawingNeverWritesTests`, `LivePushFamiliesTests`, WallTime's EditMode fixtures, `WallDocumentFamilyTests`; PlayMode: `TimeControlSceneTests` + WallTime's other fixtures + `CardSmoke`;
  - 3: `EditorPartRegistryTests`, `PoiEditorWindowHostTests`, `DesignSystemEditorTabTests`.
- End: **one CORE** (`Core` PlayMode + full EditMode, ~9 min; shared ground: `WallDataSource`, the session's documents, the Editor registry). FULL = the Architect's night run after the merge.
- Gates: zero failures; new tests present by name; times per run.
Stop when: 1-3 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 3; past ~500 k tokens hand off 3. Never a half-moved `time.json`: step 2 finished or reverted.
Docs: file headers; `tools/structure/notes.tsv` for new folders; `ctx.py --check`; the WallTime guide's data section (its file now a family); `_6.3_M1_Data_Kit` `runtime_bake.md` (the packed folder file).
Out: steps of F0a2 (central lists, G3 / G4 / G6, `DOMAIN_TEMPLATE.md`); any row, tab or index change; moving Wall / Card / Find drawers out of `PoiEditor/`; splitting `WallConfigData` or `SpecificMarker` (M3's first step); a live-push applier for time; renaming card-named ports in Services; hosts' attach order; `.clinerules/`. Paid calls: none. Git: none.
WORKER MODEL: Fable + high, because these are the patterns 14 domains copy (data shape, composition, the shared Editor seam). SUBAGENTS: Unity single owner; at most one read-only (the partial-file list, the window's `_config` edit paths), ceiling Opus + medium.
Report extras: the Options tables of step 2; hashes before / after (Data, bake); each guard's planted case; the ratchet count; `TimeValidator`'s findings on the real file; the context's members. System notes: no.

---

## `And now: Unity block F0a2 -- No unguarded central list · computed roots, discovered appliers, the missing guards, the domain template`
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Starts after F0a is merged. Lab rounds run beside you on Lab paths. Heavy lock `%TEMP%/ts_heavy.lock` for every run; a run needs ≥ 1.5 GB available. Commit nothing. Plan gate: `__AI_worker.md` §3.5.
Goal: every list a new domain must remember is computed, discovered or guarded, and one page says how a domain is added; a family knows its scope and the bake is one step. No visitor-facing change, no data change, no Editor change.
Replaces:
- `FrameworkPaths.RuntimeRoots` (`Services/Runtime/Paths/FrameworkPaths.cs:28-32`, hand list): **deleted**, computed in TestKit; its three readers **migrated** (`StaticStateGuardTests.cs:63`, `VisitorStateIsolationTests.cs:70`, `Services/Tests/EditMode/CardStringsTests.cs:154`);
- the 13 `new` appliers in `LivePlayModeConfigPush.cs:15-30`: **deleted**, discovered;
- `ItemCountOf` switch (`PoiEditor/Editor/Shell/POIEditorToolWindow.Outline.cs:35-39`): **deleted**, a count provider beside the drawer;
- `RulePurityTests`' file-suffix scan (`:26`): **merged** into a folder scan;
- stay as hand lines, now guarded: `AppActions.Build` (`AppShell/Runtime/AppActions.cs:20-25`), `StaticState.Entries`, F0a's family composition.
First open: nothing new: the POI Editor (same outline, same "(26 POIs)" line), LivingRoom in Play and the live push behave as before. New on disk: guards and `proj_guides/DOMAIN_TEMPLATE.md`.
Read: `ctx.py PoiEditor`, `ctx.py AppShell`, `ctx.py Services --focus Runtime/Paths`; `B_structure.md` §3 S4, §5, §6; F0a's report (the context, the family composition); `TestKit/EditMode/StaticStateGuardTests.cs`, `RulePurityTests.cs` (the guard form).
Editor nodes: none (`EditorIndex.json` untouched).
Guards, every one in this round: as F0a (pure function + one real-tree call; planted cases handed in, never left in a scanned assembly; Editor discovery reads only the `TileStories.Editor` assembly, runtime scans only runtime assemblies; precondition > 0; shrink-only allow-lists with reasons).
Build (in order):
1. **No unguarded central list.**
   - a. (G1) Static-state roots computed in TestKit: every `Framework/<Domain>/{Runtime,Dev}` + `Services/LookKit` + `DevTools` (the whole folder). Precondition: ≥ 12 roots, today's 12 among them. `RuntimeRoots` deleted from `FrameworkPaths` (readers are tests only: grep first). New statics the wider scan finds: a reset entry in `StaticState`, or an allow-list line with its reason. `CardStringsTests`' scan widens: expected.
   - b. (G7) Live-push appliers discovered: concrete, non-nested types of the `TileStories.Editor` assembly with a parameterless constructor (as `Card/Tests/Live/LivePlayModeCardTests.cs:127`; the tests' nested `CountingApplier`s never join). Order: `int Order` on `ILivePlayModeApplier`, today's 13 at 10..130. Acceptance: the dispatcher's sequence = today's 13, same order (pinned in the test before the change); handed to the function: two appliers with one order value fail.
   - c. (G8) Actions: `CardActions` keeps its name; the guard matches `*Actions.Register(ActionRegistry)` in runtime assemblies. Acceptance (reflection, EditMode): each action such a `Register` adds to an empty registry is in `AppActions.Build()`; a domain with no `*Actions` class passes; handed to the function: an unregistered `Register` fails.
   - d. A list node's item count comes from its part: a count provider beside the drawer, legacy instance form included (`places:pois` is one), through F0a's context for static drawers. Acceptance: `ItemCountOf` deleted; `PoiEditor/Editor/Shell/` holds no part id outside an `[EditorPart(...)]` attribute (test); "(26 POIs)" asserted in `PoiEditorWindowHostTests`.
2. **The missing guards.**
   - G3 `RulePurityTests`: every file under `Runtime/Rules/` (not by suffix) + no mutable static (`StaticStateGuardTests`' detector reused, no second regex); allow-list B W1's five (all in `Wall/Runtime/Rules/`).
   - G4 `NoProfileLiteralsTests`: no quoted literal equal to a declared style, audience or depth option name in `Runtime/` outside `Data/`. Names read from the declared data, never typed in the test: styles today; audience and depth join when M2 declares them. Precondition ≥ 2 names read. Today's hits = a ratchet list, counted in the report.
   - G6 `DomainShapeTests`: every `Framework/<Domain>` with a runtime asmdef has `Tests/EditMode`, the `.asmref` of each folder it holds (`Runtime/Data`, `Editor`, `Tests/EditMode`, `Tests/PlayMode`, `Dev`; only folders that exist), and is referenced by `AppShell` (AppShell itself exempt), `Editor`, `Editor.Tests`, `Tests.Runtime`, `DevTools`. `Editor.Tests.Live` and the LivingRoom test asmdefs lacking WallTime + Guide: add, or a declared exception with its reason.
   - G10 `NoNewResourcesFolderTests`: no `Resources` folder under `Apps/**` beyond today's (LivingRoom's two, listed with "leaves at M2a / M3"), none new under `Framework/**` (ratchet of today's: Services, Card).
   - G11 `WordCellsGuardTests`: every `string` or list field of `TileStories.Data` marked or named as visitor text is word cells (`[{key, value}]`); today's other shapes (plain string, `{lang, value}`) = a shrink-only list, each line with the block that migrates it (`I_data_and_assets.md` §3's table). How a field is known to be visitor text (an attribute, a name rule): decided in the plan gate, the cheapest that needs no data change.
   - Acceptance: each guard red once on its handed-in case (named in the report), green on the tree.
3. **`proj_guides/DOMAIN_TEMPLATE.md`**: B §6's 25 steps, true after this round (steps 7, 10, 20, 21 in their new form), terse bullets, one example file to copy per step; the hand edits left, each with its guard. Proposed `10` §1.4 wording differences → the report (the Architect edits rules).
4. **Family `Scope` + the one bake step** (`I_data_and_assets.md` §2, §4; F0a's ground, its two follow-ups; no data change, no file moved).
   - `WallDocumentFamily` gains `Scope` (`App` · `Wall`); the store resolves a family's folder through one function per scope (`Data/app/`, `Data/` today). The legacy `app/design.json` family = App. No new field on `WallConfigData`.
   - The bake = one build step: it follows the build's wall filter for **every** family (time included), and first deletes every `StreamingAssets/<folder>` that is not a wall of this build nor Addressables' own. The menu `TileStories/Data/Bake wall data` → a developer tool "Bake to a temp folder and open it" (never writes under `Assets/`).
   - `DOMAIN_TEMPLATE.md` carries `_6.0` §3's tree and its six-line rule (`places/` everywhere, never `pois/`).
   - Acceptance: every family has a scope (test; `app/design.json` = App, the rest Wall); F0a's SHA test of LivingRoom's three baked files still equal; a planted stale folder `StreamingAssets/Old/` is gone after the step and `aa/` is kept (the step's planning as a pure function over a folder list); a wall not in the build is not baked, `time.json` included.
   - Not here (the Architect, git only, row AC of `_6.0`): `.gitignore` for the whole `StreamingAssets/*/`, the zero-reference deletions.
TEST PLAN:
- Baseline: none (F0a's CORE green).
- Feature, per step (EditMode; **full EditMode** for 1b: the round touches an Editor live push):
  - 1a: `StaticStateGuardTests`, `StaticStateResetTests`, `VisitorStateIsolationTests`, `CardStringsTests`;
  - 1b: `LivePlayModeConfigTests`, `LivePushFamiliesTests`, the Live push fixtures (`Card/Tests/Live`);
  - 1c: `ActionRegistryTests` + the new guard;
  - 1d: `EditorPartRegistryTests`, `PoiEditorWindowHostTests`;
  - 2: `RulePurityTests`, `NoProfileLiteralsTests`, `DomainShapeTests`.
  - 4: `WallDocumentFamilyTests`, `WallDataBakeTests`, `WallDataStoreTests`.
- End: **one CORE** (`Core` PlayMode + full EditMode, ~9 min; shared ground: `StaticState`, path tables, the live-push list). FULL = the Architect's night run after the merge.
- Gates: zero failures; new tests present by name; times per run.
Stop when: 1-4 built, every acceptance shown, CORE green. **Budget stop order:** 1a → 1b → 1c → 1d → 2 (G6, G3, G4, G10, G11) → 3 → 4; past ~500 k tokens hand off the rest in that order (step 4 then becomes M2a's first step: M2a's app files need `Scope`).
Docs: `DOMAIN_TEMPLATE.md`; file headers; `ctx.py --check`.
Out: the wall data path and the context's shape (F0a's, read only, but for step 4's two follow-ups); any row, tab or index change; moving legacy drawers or any asset; the dialogs policy, `EditorAutomation`, the scan in `EditorDecisionTests` (F0a3); test fixtures' speed (T1b); `.clinerules/`, `.gitignore`. Paid calls: none. Git: none.
WORKER MODEL: Opus + high, because the patterns are F0a's; this round applies a known guard form (`StaticStateGuardTests`, `RulePurityTests`) to listed places. SUBAGENTS: Unity single owner; at most one read-only (the statics scan), ceiling Opus + medium.
Report extras: each guard's planted case; statics found by the wider scan; the ratchet counts (profile literals); what a new domain now edits by hand (expected: `AssemblyLevelTests.Levels`, asmdef references, one guarded line each in `AppActions.Build`, `StaticState.Entries`, the family composition). System notes: no.

---

## `And now: Unity block F0a3 -- Editor dialogs · one switch for unattended runs, Preflight, the guards`
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Starts after F0a2 is merged. Lab rounds run beside you on Lab paths. Heavy lock `%TEMP%/ts_heavy.lock` for every run; a run needs ≥ 1.5 GB available. Commit nothing. Plan gate: `__AI_worker.md` §3.5.
Goal: no test, MCP call or batch build can stop on a modal, and none can save, clear, delete or reload by answering one. One public switch, one pre-run check, guards that keep it true. No visitor-facing change, no data change, no index change.
Replaces (every old path; none survives beside the new one):
- `EditorNotice.ShowPopups` as an internal static set by reflection from MCP scripts (`Popups/EditorNotice.cs:31`, `:109`): **migrated** (public; a test's override of the default), the reflection step no longer needed;
- `TestDialogGuard` (`TestKit/EditMode/TestDialogGuard.cs:25-32`, one assembly): **merged** into the shared guard compiled into every test assembly;
- the source scan in `PoiEditor/Tests/EditMode/EditorDecisionTests.cs:111-129` and its hand list of roots (`PoiEditor/Editor/EditorPaths.cs:12-16`, for this scan only): **deleted**, `NoRawModalTests` scans the folders;
- `DevFeatureBuildCheck`'s own `Application.isBatchMode` branches (`AppShell/Editor/Build/DevFeatureBuildCheck.cs:27`, `:34`, `:44-48`): **deleted**, the one policy + the `-allowDevSwitches` argument;
- the raw `OpenFilePanel` / `OpenFolderPanel` calls (`PoiEditor/Editor/AssetPaths/POIEditorToolWindow.AssetPaths.cs:38-39`): **migrated** to `EditorFilePicker`.
- Stay as they are: the ten questions' texts and buttons (D1-D10 of `G_editor_hierarchy.md` Part 2 §1), `EditorDecision.Responder`, Cancel as the Esc slot, no opt-out on the rig gate, the notice on load (N4: it becomes tab 9.6's rows in M2c).
First open: the Editor looks and asks as before. New: menu `TileStories/Automation/Unattended`; while it is on, the POI Editor's toolbar shows a chip "Unattended: questions answer Cancel" with an End button, a click on Delete POI deletes nothing and writes one line `[EditorDecision] unattended: "<title>" -> Cancel` to the console, no notice opens; End brings the dialogs back.
Read: `ctx.py PoiEditor --focus Editor/Popups`, `ctx.py AppShell --focus Editor/Build`, `ctx.py TestKit`; `G_editor_hierarchy.md` Part 2 (all: inventory, holes, policy, blockers); `_5.1` "Popups: the two kinds and when to use which" + "Dialog results, handlers, events and menu items"; skill `editor-rows` §5 (one real test per button); skill `unity-test-run` §1.
Editor nodes: none (`EditorIndex.json` untouched).
Guards, every one in this round: as F0a (a pure function over a given list + one call on the real tree; a planted case handed to the function or written to a temp folder, never left in a scanned folder; precondition > 0 scanned).
Build (in order):
1. **`EditorAutomation` (public, `PoiEditor/Editor/Popups/`).** `Unattended` is true when any of: `Application.isBatchMode` · a test guard armed it · `Begin("mcp")` was called (kept in `SessionState`: survives a domain reload, ends with the Editor) · the environment variable `TILESTORIES_UNATTENDED=1`. `End()`; the menu item; the toolbar chip with its End button.
   - Acceptance (EditMode): each of the four sources alone turns it on; `End()` turns the MCP source off; the chip is drawn only while it is on (real window, `PoiEditorWindowHost`). Live assembly: `Unattended_SurvivesADomainReload` (enter and leave Play Mode, the flag is still on).
2. **`EditorDecision.Ask` under Unattended.** Each request declares its `SafeDefault` (Cancel unless stated); the ten questions registered by id. Order: `Responder` → Unattended → the real dialog. Under Unattended: no dialog, the safe default returned, one log line.
   - Acceptance: `Unattended_EveryDecisionReturnsItsSafeDefault`: for each of D1-D10, Unattended on, no Responder → the safe default, nothing changed on disk or in the scene, exactly one log line; with a Responder set, the Responder still wins (the existing per-button tests green, unchanged).
   - Small, same files: D7's button reads "Unlock"; D6 and D7 name the place through `EditorNames.Poi`.
3. **Notices, popups, file picks.** Under Unattended `EditorNotice` opens no popup and logs `[EditorNotice] <title>: <message>` (the queue stays readable); `EditorPopup.Show` opens nothing unless a test asks; `EditorFilePicker` = the only caller of the OS file and folder panels, returns "nothing picked" and logs.
   - Acceptance: one test each (a queued notice is logged and readable, no window opened; a popup request opens no window; a pick returns empty and the caller leaves the field unchanged).
4. **Build and Play gates, one policy.** Under Unattended, Cancel at the build gates = `BuildFailedException` naming the reason (stand-in markers in the scene: D2; a developer-only switch ON: D3); a build never clears the rig and never ships editor content by itself; `-allowDevSwitches` on the command line keeps today's warn-and-build (the device build script passes it or not: say which in the report). Play gate (D1): Cancel = Play Mode not entered + one error line.
   - Before changing D2: record what a batch build answers today (which button Unity picks) in the report.
   - Acceptance (EditMode, the gates' verdict as a pure function of rig state, switches, Unattended, the argument): stand-ins + Unattended → fail with the count; a switch ON + Unattended → fail naming it; with the argument → warn and pass; attended → the question, as today.
5. **`EditorAutomation.Preflight()`** (one call before any test run, Play or build; returns one text line): the active scene is Untitled → opens the wall's saved scene (the wall picker's wall; LivingRoom's scene today); a saved scene with unsaved changes → refuses, names it (never saves it); the rig holds markers → refuses, says how many (never clears); deletes leftover `Assets/InitTestScene*.unity`; closes every `EditorPopup`; a test job running or a compile → refuses. Plus one `[InitializeOnLoad]` warning when the Editor starts on an Untitled scene.
   - Acceptance: the verdict as a pure function, one test per branch; one real call on the open Editor returns "ready" or the refusal that is true (line in the report).
6. **The shared test guard.** One source file compiled into every test assembly (EditMode, Live, LivingRoom's, both PlayMode): arms Unattended for the run, re-armed after a domain reload (`[InitializeOnLoad]` reading the `SessionState` flag), disarmed at the run's end.
   - Acceptance: `EveryTestAssembly_HasTheAutomationGuard` (every `*.asmdef` with a test reference contains it; handed to the function: an asmdef without it fails).
7. **Guard tests** (`TestKit/EditMode/Guards/`):
   - `NoRawModalTests`: every `.cs` under `Assets/Framework` and `Assets/Apps` (the folders; `/Tests/` and `Plugins` out) for `DisplayDialog(Complex)?`, `DisplayCancelableProgressBar`, `Open(File|Folder)Panel`, `Save(File|Folder)Panel`, `SaveCurrentModifiedScenesIfUserWantsTo`, `SaveModifiedSceneIfUserWantsTo`, `ShowModal`, `PopupWindow.Show`, `: PopupWindowContent`; allowed in exactly two files (`Popups/EditorDecision.cs`, `Popups/EditorFilePicker.cs`); asserts those two do contain the calls and that a planted file in a temp folder is reported;
   - `NoChainedTestRunsTests`: `TestRunnerApi` + `.Execute(` nowhere under `Assets/` (`TestRunRecorderHooks.cs` only registers callbacks).
   - Acceptance: each red once on its planted case (named in the report), green on the tree.
TEST PLAN:
- Baseline: none (F0a2's CORE green).
- Feature, per step (EditMode unless said): 1-3 `EditorDecisionTests`, the notice and popup fixtures, the new `EditorAutomation` fixture, `PoiEditorWindowHostTests` · 4 the build-check fixtures (`AppShell/Tests`), the rig safety fixtures · 5 the Preflight fixture · 6-7 `TestKit` guards; Live: `Unattended_SurvivesADomainReload` alone.
- End: **one CORE** (`Core` PlayMode + full EditMode, ~9 min; shared ground: every test assembly's guard, the build gates), started through `Preflight()`.
- Gates: zero failures; new tests present by name; times per run; the run met no dialog (the console's `[EditorDecision]` lines listed).
Stop when: 1-7 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 6 → 5 → 7 → 3 → 4; past ~400 k tokens hand off the rest in that order (1, 2, 6 alone already end the stalls).
Docs: file headers; `_5.1` "Popups" (the switch, `EditorFilePicker`, the order Responder → Unattended → dialog): proposed text in the report, the Architect applies it and the skills; `ctx.py --check`; `DOMAIN_TEMPLATE.md` (a new test assembly carries the guard).
Out: tab 9 and the `check` rows, N4 → 9.6, the 9.7 lines, `ReadinessCheck` (M2c); any row or index change; the questions' wording beyond the two small fixes; skills and `.clinerules/` (the Architect's). Paid calls: none. Git: none.
WORKER MODEL: Opus + high, because the wrapper and its seam exist and the policy is written (`G_editor_hierarchy.md` Part 2 §4); the risk is shared ground (every test assembly, the build gates), not a new pattern. SUBAGENTS: Unity single owner; at most one read-only (the call sites of D1-D10 and of the file panels), ceiling Opus + medium.
Report extras: the ten questions with their safe defaults; what a batch build answered before; each guard's planted case; `Preflight()`'s line on the real Editor; the proposed `_5.1` and skill lines. System notes: no.

---

## `And now: Unity block F0b1 -- Editor rows from the index · a row is data, one binding rule, four generic drawers, proven on 1.2.1 · 1.2.5 · 1.5`
**Architect decisions (2026-12-02, they win over the text below):**
- The "before launch" index edits are YOUR step 0 (rows only, under the heavy lock, `render_index.py --check` at 0 before releasing it; no node, tab or part moved): the two 1.2.4 rows and node 1.3.2's four parts retagged to M2a; the four 1.2.3 rows retyped `passive`.
- Binding rule accepted: `field` in the index, or one discovered `[EditorRow("<row id>")]` drawer; exactly one per row.
- `source` accepted as the alternative to `options` for lists owned by code.
- Words rows: M2a builds `WordsRow` on the word files' family (words per domain, each label on its element); not in F0b.
- "(style's own)": today's mark stays; clearing a cell and Varies come with M2a's scope bar.
- 1.5 showing one live row (Bright light from) before its block: accepted.
**Split (2026-12-02): F0b = F0b1 + F0b2.** Two owners: F0b1 = the row model every domain copies (binding, dispatch, the drawers; Fable); F0b2 = the rest of 1.2 on it + the index's generated facts (`scope` chip, `shown`; pattern-following + script). One round would pass ~500 k.
**Architect, before launch (index edits, then `render_index.py --check` at 0; the worker edits none of these):**
- M2.0 rows with no Unity storage today get the block of the round that builds them: 1.2.4 `app.design-system.components.app-state-notices`, `…ui-components.components-card`; node 1.3.2 (its four parts `ap:start`, `ap:onb`, `s8onb`, `gd:g:pages` have no drawer) → M2a. Until then `M2.0` cannot be a built block.
- 1.2.3's read-only lines typed `kind: row` + `data: D.theme` (`app.design-system.fonts`, `…primitives.type-roles`, `…ui-icons`, `…primitives.surfaces`) → `passive` (they store nothing: `DesignSystem.cs:185-225`).
- Words rows: M2 holds 6 (`kind: words`, `cell: language`); `_5.2` §5 says `WordsRow` = M3. Decide: M2a builds it (with the word files' family) or the 6 move to M3.
- "(style's own)": today a mark on the style's own option (`DesignSystem.cs:108`), no way back to an empty cell. `_5.2` §5 says "first". This round keeps today's; the empty-cell choice + Varies mark = M2a with the scope bar. Say if otherwise.
**Facts the old text missed (they win over older lines):**
- The index holds `kind`, `scope`, `check`, `until`, `when`, `effect`, and `data` / `options` / `range` / `cell` / `default` on **M2's** rows only (`render_index.py:59` `FIELD_BLOCKS = {"M2"}`). 1.2's rows (block M2.0) carry none: step 1 fills them.
- `data` is a Lab path (`D.app.theme.accent`); Unity stores a knob in `theme.knobs[knob].cells` (`AppDesignSettings.cs:25-38`), Mode in `card_settings.default_mode` (`DesignSystem.cs:70,84-86`). No reflection path fits a knob: step 3's `[EditorRow]`.
- `app.design` is a config-node family (`WallRegistrations.cs:16-18`, the record = `WallConfigData.app_design`); `ctx.Record<T>` takes only a typed record family (`EditorPartContext.cs:51`): a static drawer cannot reach it today. Step 2.
- `ctx.Scope` is per part and holds only a language (`EditorPartContext.cs:37,58-61`): no Style · Mode, and M2's bar would set one context per part. Step 2.
- "Bright light from" left 1.2.1 (index `moved`, L2d): its row is 1.5 `app.policy.performance.bright-light-from` (block M2, `range`, part `pol:perf`). The slider at `DesignSystem.cs:90-92` moves there, generic (the real `range` proof).
- Edits made while a part draws are already one undo step + unsaved mark + live push (the window compares the documents around every part: `Outline.cs:146`, `EditorPartContext.cs:27-29`); `ctx.Edit` is for popups only. Generic rows add no second path.
- Step 0, before step 1: `EditorPartRegistryTests` + `PoiEditorWindowHostTests` on the tree as it is; a red is fixed first, listed.
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Starts after F0a + F0a2 + F0a3 + T1b are merged and the index edits above are committed; you are the only writer of `EditorIndex.json`. Heavy lock `%TEMP%/ts_heavy.lock` for every run; a run needs ≥ 1.5 GB available; every run starts through `EditorAutomation.Preflight()`. Commit nothing. Plan gate: `__AI_worker.md` §3.5.
Goal: a decided row is drawn from its index entry (name, help, kind, options or range, cell, default) + **one** binding to its C# storage, so a plain M2 row costs one index line and no drawer code. Proof on real rows; no visitor-facing change; `app/design.json` byte-identical after open + Save.
Replaces (none survives beside the new one):
- `KnobNames` (`Services/Editor/Design/POIEditorToolWindow.DesignSystem.cs:31-37`), every typed row name and help string of `ap:look` and `ap:motion` (`:79-92`, `:108-109`, `:263-264`): **deleted**, read from the index;
- `DrawLooksPart` / `DrawLooksSection` (`:56-120`), `DrawMotionPart` / `DrawMotionSection` (`:248-265`), `_showLooks`, `_showMotion`: **migrated** to generic parts (no `[EditorPart]`); their two views (Styles `:72-76`, presets `:254-260`) → `[EditorRow]` row drawers in `Services/Editor/Design/`;
- the slider `:90-92`: **migrated** to 1.5's row; the ad-hoc `ScopeDimensions` + start look (`:69-70`, `:97-98`): **merged** into the host's scope;
- hand-typed planned lines of later rows (`:119`; `:208`, `:241-243` go in F0b2): **deleted**, the dispatch prints them from the row's status + block;
- `EditorPartContext._scope` (per part): **migrated** to the host;
- `EditorPartRegistry.BuiltBlocks` literal (`EditorPartRegistry.cs:22`): **migrated** to the index's `builtBlocks`.
- Stay hand parts this round: `ap:tok`, `ap:fonts`, `ap:type`*, `ap:icons`, `ap:frames`*, `ap:surf`, `ap:comp` (F0b2; * = step 5 here), `ap:uicues`, `ap:acts`, every other legacy partial.
First open: Editor › 1 App › 1.2.1 Looks, fresh window: a foldout "Looks" with the index's rows in the index's order (Styles, Style, Mode, Bright light, the 14 knobs, the dimmed Formats line), names and (i) = the index's; the knobs edit the start look's cell as today. 1.2.5 the same. New: 1.5 shows one live row, "Bright light from", its other rows dimmed with their block. Nothing else moves.
Read: `ctx.py PoiEditor`, `ctx.py Services --focus Editor`; `proj_guides/_6.1_Editor_Index/README.md` (shape, schema); `_5.2_Editor_Hierarchy.md` §5; skill `editor-rows`; `_5.1` "HOW TO USE"; `C_editor.md` §1 M1, M2, M7, §7; `PoiEditor/Editor/Shell/*`, `Kit/POIEditorToolWindow.FieldRows.cs`; `Services/Runtime/Rules/Scope/*`, `ThemeCellRule.cs`; `WallTime/Editor/WallTimeEditorPart.cs` (the static form).
Editor nodes: 1.2.1, 1.2.5, 1.2.3 (`ap:type`, `ap:frames`), 1.5 (one row): row fields added. No row added, renamed, moved or re-scoped.
Build (in order):
1. **The row's fields in the index + `builtBlocks`.**
   - `field` = `<family id>:<the file's key path>` (`app.design:motion_reduced`, `app.design:bright_light.mode`, `card:default_mode`), only on rows whose `data` root is `D.*` and whose storage is one plain field or one `List<ScopeCell>`. `data` stays the Lab's.
   - `options` [{key, name}] typed in the index, **or** `source` naming the C# owner of a list that is never copied (the theme's styles, modes, a knob's options); never both. `range`, `cell`, `default` as M2's rows.
   - Filled for the decided, editable, non-LAB value rows of 1.2.1 and 1.2.5 (knobs: `cell: style-mode`, `source`, no `field`); 1.5's row gains `field` only.
   - Top level `builtBlocks: ["M1", "M2.0"]`; `render_index.py` reads it: a decided, editable, unflagged value row with a `D.*` root, of a built block (the row's own `block` wins over its node's), needs `cell` + (`options` | `range` | `source`); else a named error. `ROW_FIELDS` gains `field`.
   - Acceptance: `render_index.py --check` 0 errors; one field removed from a 1.2.1 row → the named error (shown once); the Lab's `python build.py` still 0.
2. **Unity reads them; the context gains what a generic row needs.**
   - `EditorIndex.Row` gains only what this round's drawers and tests use: `Help`, `Kind`, `Block`, `Data`, `Field`, `Options`, `Range`, `Cell`, `Default`, `Source`, `Shows`; `EditorIndex.BuiltBlocks`; `EditorPartRegistry.BuiltBlocks` reads it. (`check`, `until`, `when`, `effect`, `defaultBy`, `perItem`, `keys`: read by the block that uses them.)
   - **One scope per window, on the host:** `IEditorPartHost.Scope` (get / set) + `Dimensions`; default = the start look (the style and mode of `DesignSystem.cs:69-70`, one function) + the wall's first language. `ctx.Scope` forwards. M2's bar will write this one value.
   - **Any family's document from the context,** config-node families included (`app.design`, `card`): through `WallDataFileMap`'s key → config path, never a new field on `WallConfigData`. Shape = Options table in the plan gate.
   - Acceptance (`EditorPartRegistryTests` + a context fixture): the real index parses with `Options` / `Range` of 1.5's row equal to the JSON; `BuiltBlocks` = the index's; scope set on the host is what two different parts' contexts read; the context returns the live `app_design` object for `app.design` (same reference as the window's config).
3. **The binding rule + its guard** (shell; names no part or row id: `TheShell_HoldsNoPartIdOutsideAnEditorPartAttribute` stays green).
   - A row is bound by exactly one of: (a) `field`, resolved by reflection on the family's document: `string` / `bool` / `int` / `float` = a scalar, `List<ScopeCell>` = cells; (b) `[EditorRow("<row id>")] static void Draw(EditorPartContext ctx, EditorIndex.Row row)` in `<Domain>/Editor/` (found by `TypeCache`, the `TileStories.Editor` assembly only), for storage that is no plain field (the knobs' keyed cells), a view, or an Editor-state row (`ui`, `P`, `LAB` roots). It draws with the kit's family drawers, handing its own get / set / options.
   - A row drawer takes a **target** (the document, or the item a list hands in) so a nested or per-item row resolves against its item; no list drawer here.
   - Guard (`EditorRowBindingTests`, a pure function over a given index + types, one call on the real tree): every decided, editable, unflagged value row of a built block has (a) or (b), never both; every `field` resolves and its type fits `kind` + `cell` (`cell` ≠ `none` ⇔ `List<ScopeCell>`); every `[EditorRow]` id is a row of the index; a typed `default` is one of the `options` and equals the value of a fresh record at `field`; no `help` of a bound row names the Lab. Handed in, each red once: a wrong path, a `cell` on a scalar, both bindings, an unknown id, an unknown option, a default ≠ the record's.
4. **Four family drawers + the dispatch, proven on 1.2.1 and 1.5.**
   - Static, in `PoiEditor/Editor/Kit/` (a class, not a window partial), drawing through the existing `Draw*Field` rows (`FieldRows.cs:29-147`): **Choice · switch · number** (control from the field's type + `options` | `range`), **Cell** (reads and writes the host's scope cell through `ProfileValues` / `ThemeCellRule`; the style's own option marked as today; its `Problems` as warnings), **Reference** (`shows` value + "Edit in <node name> ›", selects the node's tab), **Passive** (name + (i); a value only from an `[EditorRow]`).
   - Dispatch: a part with an `[EditorPart]` drawer → it, whole, as today. A part without one → a framed foldout (the part's name, state by part id) with its rows in the index's order: LAB skipped; `[EditorRow]` → it; a bound value row, `ref`, `passive` → its family drawer; anything else (status `later`, an unbound row, a family not built) → one dimmed line "name -- planned, block". A `group` = a plain foldout over its nested rows, same dispatch. A node is built when a part has a drawer or ≥ 1 drawn row (`Outline.cs:193-201`).
   - Not built now (no real row; first user named): a greyed option with its reason → M2a's first dependent row; the bool control and nested groups are proven on a planted index + test host only (first real: M2a).
   - Acceptance, real window (`PoiEditorWindowHost`):
     - 1.2.1: each of the 14 knob rows, in each of the 4 Style × Mode cells (scope set on the host), shows that cell's resolved value and a pick changes only that cell of `app/design.json` (the other 3 + every other knob's text equal);
     - Style, Mode, Bright light written through the choice drawer to `theme.style`, `card_settings.default_mode`, `bright_light.mode`; "Bright light from" at 1.5 writes `bright_light.threshold` within the index's `range`; 1.2.1 draws no slider;
     - one Undo after each edit restores the file's text; the unsaved mark is set; `LivePlayModeDesignApplier`'s fingerprint changes;
     - every row label and (i) drawn in 1.2.1 = the index's `name` / `help` (asserted per row, in index order); the Formats line comes from its row;
     - a fresh LivingRoom: open + Save leaves `app/design.json` and `card.json` byte-identical;
     - a planted index (3 rows: bool, nested group, unbound) draws a toggle, a foldout with its row, a dimmed line;
     - `DesignSystemEditorTabTests`, `AppDesignHostTests` green, tightened or unchanged, never loosened.
   - LOOK: captures of 1.2.1 and 1.5 before / after, dark skin, default width + 620 pt, compared row by row (order, control, (i) column, widths).
5. **1.2.5 Motion and 1.2.3's passives.** `ap:motion`: presets view = an `[EditorRow]`; Under Reduce Motion = `field`; "Sound and haptics" = the reference drawer (its `to` resolves, the jump selects tab 1 at 1.4). `ap:type`, `ap:frames`: Text steps, Shapes, Playful frames = passive rows with their value from `[EditorRow]`s; their hand parts deleted.
   - Acceptance: Under Reduce Motion writes `motion_reduced`, Undo restores; the reference row's click selects 1.4's tab; the three passive rows show today's values (asserted against `TextStepRule`, the motif options, the frames folder); `DesignSystem.cs` holds no name or help literal of a migrated row (grep in the report) and no `KnobNames`.
TEST PLAN:
- Baseline: step 0's two fixtures (the index moved since the last CORE: 7e70069).
- Feature, per step (EditMode): 1 `render_index.py --check`, Lab `python build.py` · 2 `EditorPartRegistryTests`, the context fixture · 3 `EditorRowBindingTests` · 4 the family-drawer fixture, `DesignSystemEditorTabTests`, `AppDesignHostTests`, `PoiEditorWindowHostTests`, `WallDataStoreTests`, the Live push fixtures (`Card/Tests/Live`) · 5 the same drawer fixture + `EditorPartRegistryTests`.
- End: **one CORE** (`Core` PlayMode + full EditMode, ~9 min; shared ground: the Editor shell and registry, the host's scope, `app/design.json`'s write path).
- Gates: zero failures; new tests by name; captures opened and judged; times per run.
Stop when: 0-5 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 3 → 4 → 5; past ~450 k tokens hand off 5 to F0b2. Never a half-moved part: `ap:look` wholly generic or wholly as before.
Docs: `_6.1_Editor_Index/README.md` (`field`, `source`, `builtBlocks`, how Unity reads a row); `DOMAIN_TEMPLATE.md` steps 20 + 24 (a plain row = an index line; `[EditorRow]`; `builtBlocks` in the index); proposed lines for `_5.1`, skill `editor-rows` and `10` §1.4 → the report (the Architect applies); file headers; `ctx.py --check`.
Out (waits, with its owner):
- **F0b2:** 1.2.2-1.2.4's remaining parts, the scope chip, generated `shown`.
- **M2a:** the scope bar's UI (0.2), the empty-cell choice + Varies, greyed options with their reason, `PickRow`, `MediaRow`, `ItemListField`'s first callers + per-item rows, the list accordion's first use, Mode's own row in `app/design.json`, the `effect` rows' behaviour, Words (if decided above). **M2b:** `CueRow`. **M2c:** `ElementFoldout`'s one ▶ (`show`), `ActionRow`, tab 9 from `check`, `until` marks.
- **M3:** `ListAccordion` in full, `PresetCompose`, `SpecificMarker` on per-part drawers.
- Never Unity's: rows flagged LAB (skipped by the dispatch).
- Making `app.design` a typed record family, any data file's shape, `.clinerules/`, skills. Paid calls: none. Git: none.
WORKER MODEL: Fable + high, because every later Editor row copies this binding, dispatch and the drawers; the acceptance is testable but the shape is new. SUBAGENTS: Unity single owner; one read-only for the 1.2.1 / 1.2.5 rows' `options` / `default` from the theme data and the record's initializers (Sonnet + medium), checked by `render_index.py` + step 3's guard.
Report extras: the Options tables (document access, `[EditorRow]` form for the 14 knobs); rows per family drawn now; of all decided rows by `kind` + `cell`, how many the dispatch covers with (a) alone; lines removed from `DesignSystem.cs`; each guard's planted case; helps that named the Lab. System notes: yes (the 4th-5th round since the last).

---

## `And now: Unity block F0b2 -- The rest of 1.2 on rows · scope chip · generated shown`
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Starts after F0b1 is merged. Only writer of `EditorIndex.json`. Heavy lock `%TEMP%/ts_heavy.lock` for every run; a run needs ≥ 1.5 GB available; every run through `EditorAutomation.Preflight()`. Commit nothing. Plan gate: `__AI_worker.md` §3.5.
Goal: 1.2 is wholly drawn from rows (only true views stay hand-written), every node shows its scope, and `shown` is generated, never typed. No new pattern: F0b1's binding and drawers, copied.
Replaces:
- `ap:fonts`, `ap:icons`, `ap:surf`, `ap:comp` hand parts and their `_show*` fields (`DesignSystem.cs:184-244`): **migrated** to generic parts (passive rows + `[EditorRow]` values; the component lines = the `components` list row's `[EditorRow]`; the three refs generic); the planned literals `:208`, `:241-243`: **deleted**;
- the typed `shown` values in the index: **deleted as typed**, generated;
- stay hand parts: `ap:tok` (a DEV view), `ap:uicues` (1.4, M2b), `ap:acts` (a view).
First open: 1.2.3 and 1.2.4 list the index's rows in order (same values as today; 1.2.4's planned rows dimmed with their block); every node title carries an **App**, **Wall** or **Editor** chip.
Read: F0b1's report + its fixtures; `_6.1_Editor_Index/README.md`; `render_index.py`; `PoiEditor/Editor/Shell/POIEditorToolWindow.Outline.cs`.
Editor nodes: 1.2.3, 1.2.4 (rows on drawers); every node (`scope`, read).
Build (in order):
1. **1.2.3 + 1.2.4 on rows.** Acceptance (real window): every row of both nodes drawn in index order with the index's name and (i); each passive value = today's (asserted against its owner: `ThemeTable.Type`, `UiIcons.All.Count`, `TsPanel.Kinds`, `TsButton.Kinds`…); the three refs jump; `EditorRowBindingTests` green; no name or help literal of these rows left in `DesignSystem.cs` (grep). LOOK: captures before / after, dark skin, both widths.
2. **Node `scope`.** `EditorIndex.Node.Scope` (the node's, never an item list's `scope`); the outline draws the chip after the title.
   - Acceptance: every node has a scope of `app` · `wall` · `editor` (test, the count in the report); `OutlineTitleProbe` reports the chip for one node of each; captures of the three.
3. **`shown` generated.** `render_index.py` derives it from the sources (`[EditorPart("…")]` ids + `Covers`, `[EditorRow("…")]` ids, rows with `field`): `built` = every non-LAB part has a drawer or a drawn row; `built (part)` n of m; `planned`; `later`; LAB unchanged. `--check` fails on a stale value.
   - Acceptance: 1.2.1-1.2.5 read `built`; 1.5 `built (part)`; tab 9's nodes `planned`; an EditMode test computes the same values from the live registry and compares every node (same answer from both sides); a hand-edited `shown` makes `--check` fail (shown once); `EDITOR_INDEX.md` §4 regenerated; `counts.shown` updated.
TEST PLAN:
- Baseline: none (F0b1's CORE green).
- Feature, per step (EditMode): 1 F0b1's drawer fixture, `EditorRowBindingTests`, `DesignSystemEditorTabTests` · 2 `EditorPartRegistryTests`, `PoiEditorWindowHostTests` · 3 `render_index.py --check`, the parity test, Lab `python build.py`.
- End: **one CORE** (`Core` PlayMode + full EditMode, ~9 min; shared ground: the outline every tab draws through).
- Gates: zero failures; new tests by name; captures opened and judged; times per run.
Stop when: 1-3 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 3; past ~350 k tokens hand off 3 (script + one test).
Docs: `_6.1_Editor_Index/README.md` (generated `shown`, the chip); `EDITOR_INDEX.md` regenerated; file headers; `ctx.py --check`.
Out: any new drawer family or binding form (F0b1's, read only; a gap → a question in the report); the scope **bar** (M2a); the scope mismatch list beyond what `render_index.py` already prints; moving `ap:tok` / `ap:uicues` / `ap:acts` off the window partial (their blocks); `.clinerules/`, skills. Paid calls: none. Git: none.
WORKER MODEL: Sonnet + high, because it follows F0b1's pattern on listed rows and extends one script; fully testable. One rung up (Opus + medium) if F0b1 needed a fix pass. SUBAGENTS: Unity single owner; none.
Report extras: rows per family in 1.2 after the round; the `shown` values that changed; the scope count per kind; lines left in `DesignSystem.cs`. System notes: no.
