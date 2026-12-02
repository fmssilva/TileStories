# F0 · Fundações: the round briefs

- Source: `B_structure.md` (S1-S5, G1-G9, §6), `C_editor.md` (M1, M2, M7, §7), `G_editor_hierarchy.md` Part 2 (the alert panels, one policy for automation). Plan row: `_6.0` §4.2 F0.
- **Four rounds: F0a, F0a2, F0a3, F0b.** Why:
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

## `And now: Unity block F0b -- Editor rows from the index · a row is data, four generic drawers, proven on 1.2`
**Architect decisions (2026-12-02, they win over the text below):**
- Lab L2d ran first: the index already holds the moves (On tap = 2.7, Find = 1.3.7, tab 9 Publish, 1.2.5 = Motion, cues in 1.4), node `scope` (`app` · `wall` · `editor`), the row families (`kind`), `check`, `until`, `when`, `effect`, and `data` / `options` / `cell` / `default` on M2's rows. You add `field` (Unity's path) and read the rest; you move, rename and re-scope nothing.
- Step 0, before step 1: run `EditorPartRegistryTests` + `PoiEditorWindowHostTests` on the index as L2d left it; an index fact a Unity test pins (a tab count, a node id, a number) is fixed here, listed in the report.
- A node's `scope` is not the item list's `scope` field (its host: `onboarding`, `settings`, `place`): two fields, two meanings; read the node's from the node.
- F0a3 is merged: start every run through `EditorAutomation.Preflight()`.
GATE: Unity. Branch: `unity/m2-services`. Starts after F0a + F0a2 + F0a3 + T1b are merged and Lab L2c + L2d are committed (you are the only writer of `EditorIndex.json`). Heavy lock `%TEMP%/ts_heavy.lock` for every run; a run needs ≥ 1.5 GB available. Commit nothing. Plan gate: `__AI_worker.md` §3.5.
Goal: a decided row is drawn from its index entry (name, help, data, options, cell, default), so M2's 84 rows and M3's 80 need no hand-written drawer for the common families. Proof = the design-system nodes 1.2.1-1.2.5.
Replaces:
- `KnobNames` and the retyped help strings in `Services/Editor/Design/POIEditorToolWindow.DesignSystem.cs`: **deleted** (the row's name and help are read);
- the knob loop and the hand-drawn choice, reference and passive lines of 1.2.1-1.2.5: **migrated** to the generic drawers (static, on F0a's context);
- the typed `shown` values in the index: **deleted as typed**, generated;
- F0a's C# `BuiltBlocks` literal (`{ "M1" }`): **migrated** to the index's `builtBlocks`, `M2.0` added (one home for Unity and `render_index.py`; exact match, compound blocks not required).
- Stay hand-written (views): the token tables of 1.2.2, the cue demo (`TryCue`), the component gallery lines.
First open: Editor › 1 App › 1.2 Design system at the default (fresh window, start look): the same rows in the same order as today, each with the index's name and (i) text; 1.2.1's knobs edit the start look's cell; every node title carries an **App** or **Wall** chip; nothing else in the Editor changes.
Read: `ctx.py PoiEditor`, `ctx.py Services --focus Editor`; `C_editor.md` §1 M1, M2, M7 and §7; skill `editor-rows` → `_5.1` "HOW TO USE"; `proj_guides/_6.1_Editor_Index/README.md`; `_6.13_Design_System_Kit` README (`ThemeCellRule`).
Editor nodes: 1.2.1 Looks, 1.2.2 Tokens, 1.2.3 Primitives, 1.2.4 Components, 1.2.5 Motion (rows' fields); every node (`scope`, read). No row added, renamed or moved.
Build (in order):
1. **The row's fields in the index.**
   - Row: `field` = `<family id>:<path in the document>` (Unity's exact path; `data` stays the Lab's), `options` (the closed list: key + name), `cell` (`none`, `style-mode`, `audience`, `depth`, `audience-depth`, `language`), `default`. Check `field` does not clash with an existing key before naming it.
   - Filled for the decided, editable, non-LAB rows of 1.2.1-1.2.5 (kinds row, ref, passive; lists and views declare none).
   - Top level: `builtBlocks: ["M1", "M2.0"]` (after 1.3.2's parts are settled: "Architect, before launch" 3).
   - `render_index.py`: a decided editable row of a built block without `field` + `default` (+ `options` when a closed choice, + `cell`) = a named error; other blocks = a count line.
   - Acceptance: `render_index.py --check` at 0 errors; removing one field of a 1.2 row makes it fail (shown once); the Lab's `python build.py` still at 0 (the fields are additive).
2. **Unity reads them.** `EditorIndex.Row` gains `Help`, `Kind`, `Data`, `Field`, `Options`, `Cell`, `Default`; `Node` gains `Scope`; `EditorPartRegistry.BuiltBlocks` reads the index.
   - Acceptance (`EditorPartRegistryTests`): every `field` of a built block resolves on its family's record type (reflection over F0a's registry); every `default` is one of its `options`; a planted wrong path and a planted unknown option fail.
3. **Four generic family drawers** (static, in the shell's kit, on the context; one file each):
   - **Choice / switch / number** (`cell: none`): one row, value at `field`, options and default from the row.
   - **Cell** (`style-mode` now; the other cells' code path the same): reads and writes the value of the context's current scope cell; "(style's own)" first, as today.
   - **Reference** (`kind: ref` + `to`): one line + jump to the node.
   - **Passive** (`kind: passive`): name + help, read-only.
   - Dispatch: a part with a hand drawer draws through it (it may call `ctx.Row(id)` for a generic row); a part without one draws its generic rows; otherwise the dimmed line, as today.
   - Every edit: one undo step, the family's live push, defaults dropped on save (existing rules).
   - Acceptance, on the real window (`PoiEditorWindowHost`): each of 1.2.1's knob rows in each of the 4 cells (scope set by the test) reads its cell and writes only that cell of `app/design.json`; start Style / Mode and Under Reduce Motion written through the choice drawer; one Undo restores the file text; a row's name and help in the window = the index's strings (asserted for every 1.2 row); `DesignSystem.cs` holds no row name or help literal (grep in the report); the theme live push still fires (existing `DesignSystemEditorTabTests`, `AppDesignHostTests` green, unchanged or tightened, never loosened).
   - LOOK: captures of 1.2.1-1.2.5 before and after, dark skin, compared row by row (same order, same controls; text = the index's).
4. **Node `scope`.** Every node carries `scope` (`app`, `wall` or `editor`) from L2d; Unity's `Node` reads it and the outline shows the chip.
   - `render_index.py`: a row whose `data` root disagrees with its node's `scope` (and is not a `ref`) = an error inside built blocks, a printed list elsewhere; nothing is moved here.
   - Acceptance: every node has a scope (the count in the report); the remaining mismatch list in the report; the chip on a capture of an app node, a wall node and an editor node.
5. **`shown` made true.** Generated by `render_index.py` from the sources (`[EditorPart("...")]` ids + `Covers` + the rows the generic drawers cover): `built` = every required part drawn, `built (part)` n of m, `planned`; LAB unchanged. `--check` fails when the JSON's value is stale.
   - Acceptance: 1.2.1-1.2.5 read `built`; 4.3 and 4.5 no longer `built` unless a part is drawn under their ids; 1.3.7 Find (the former 2.6) `built (part)` 1 of 5; tab 9's nodes `planned`; an EditMode test compares the generated values with the live registry (same answer from both sides); `EDITOR_INDEX.md` §4 regenerated.
TEST PLAN:
- Baseline: none (F0a2's CORE green).
- Feature, per step: 1 `render_index.py --check`, Lab `python build.py` · 2 `EditorPartRegistryTests` · 3 `DesignSystemEditorTabTests`, `AppDesignHostTests`, `PoiEditorWindowHostTests`, the new family-drawer fixtures, the Live push fixtures (full EditMode: the round touches an Editor live push) · 4-5 `EditorPartRegistryTests`, `render_index.py --check`.
- End: **one CORE** (`Core` PlayMode + full EditMode, ~9 min; shared ground: the Editor shell and registry, `app/design.json`'s write path).
- Gates: zero failures; new tests by name; captures opened and judged.
Stop when: 1-5 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 3 are the round; hand off 4 then 5 (both are index + script work, safe for a Sonnet round).
Docs: `proj_guides/_6.1_Editor_Index/README.md` (the row's fields, `builtBlocks`, `scope`, generated `shown`); `EDITOR_INDEX.md` regenerated; `DOMAIN_TEMPLATE.md` step 20 (a generic row needs no drawer); file headers; `ctx.py --check`.
Out (waits, with its owner):
- **M2:** the scope bar's UI (0.2), `ItemListField`'s first callers, M2's rows on these drawers, `+ New wall`, one row for Mode a visitor starts on (4.1 a reference).
- **Done before you, by L2d (Lab), read only:** the fields of M2's 84 rows, cues and sound under one owner (1.4), one block per row, nested item options, the NO EFFECT marks, wall-specific row names, the scope leaks, the moves.
- **M3:** the list-accordion family, Words (Aa) on its element, **Preset + Compose** (On tap first), a generic ▶ (`show: <state>`), `SpecificMarker` on per-part drawers; the On tap index clean-up comes from L3.
- **Each domain's block:** its legacy partials moved to its `Editor/` (pure moves).
- **M2c:** tab 9's generated view from the rows' `check`, `+ New wall`. **Each node's Lab round:** its recipe (`_5.2_Editor_Hierarchy.md` §4 #29).
Paid calls: none. Git: none.
WORKER MODEL: Fable + high, because every later Editor row copies these four drawers and the row's data shape. SUBAGENTS: Unity single owner; one for filling the 1.2 rows' fields from the kit and the theme data (Sonnet + medium), checked by `render_index.py`.
Report extras: rows per family covered in 1.2 (and how many of all decided rows the four would cover, by the index's `kind` + `cell`); lines removed from `DesignSystem.cs`; the scope mismatch list; the `shown` values that changed; open points for L2d. System notes: yes (the 4th-5th round since the last).
