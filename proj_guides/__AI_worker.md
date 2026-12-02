# Worker packet
Worker only. You build one round, as the Architect's subagent. The developer never sees your chat. Standing part = above `## And now`; the Architect edits only the round section.

## 0. Start
1. **Read in full:** this packet; `.clinerules/00`-`60`; your must-reads (§1).
2. **Unity rounds:** run `python tools/ctx.py <Domain> [--focus <folder>]`; read all of it. **Lab rounds:** the Lab `README.md` + `PROTOTYPE_STRUCTURE.md` instead.
3. **Domain material:** its `DOMAINS.md` row (decision sheet `_4.12`, kit, guide) + what the round names.
4. **After a compaction:** re-read the round section + `__curr_plan_tracker.md`; rerun ctx.py.

## 1. Must-read per round kind (at STEP 1, in full)
| Round | Skills (`.claude/skills/<name>/SKILL.md`) |
|---|---|
| every round | `round-close` |
| Unity block | `unity-test-run`, `unity-playmode-fixture`, `visual-check` |
| any round touching Editor rows, tables, popups (Lab or POI Editor) | `editor-rows` → `_5.1` "HOW TO USE" + its subjects |
| … with a device build/session | `device-session` |
| Lab round | `lab-round` |
| review rounds | `domain-review` / `code-health-review` / `test-suite-review` |
- On trigger: `subagents`. Report the skills followed.

## 2. GATE (report each)
- (Unity) **MCP works:** the §6 instance (`telemetry_status` tells it apart). If not: don't assume missing tools; stop, report what to check (`/mcp`, reconnect).
- (Unity) **Tree compiles;** else stop, report.
- (Unity, visible work) **One Game-view + one POI Editor capture, opened.** Fails → pixel-free work first (`visual-check` §4).
- **ctx.py runs** (fallback `10` §0).
- (Lab) `python build.py`, checks at 0.
- **No opening test run** unless the TEST PLAN asks (last commit = green baseline).
- **Tests = exactly the TEST PLAN.** Never widen on your own: no CORE or FULL it does not name, no extra suites. A reason to widen → write it in the report (the Architect decides). Each run in the report: tier, what, time.

## 3. STEP 1 · Plan (concise; goes in the report)
1. **Audit disk** for every file touched; summaries are unverified.
2. **Search** (`--find`, 2 wordings + grep) per new type/file/mechanism; list queries.
3. **Per step:**
   - WHAT: behaviour + acceptance;
   - WHERE: folder (from ctx.py); Editor node per row; no fitting node → proposed index change, never invented;
   - HOW: the pattern followed. New owner/service/pattern not decided by brief or kit → skill `domain-planning` "Options";
   - LOOK: prints + what good means;
   - TESTS: the layers needed (`40` §2); real fixtures, real input.
4. **Decisions:** (a) taken (clear winner); (b) real trade-offs → take the recommendation, log the question (§5).
5. **Plan gate** (every round but fix rounds): hand the plan back and wait for the Architect's go. With it, five answers: what existing model/rows/code does this replace or sit beside, and what happens to each (migrated | merged | deleted); what in the brief is ambiguous; what the developer sees first at the default, fresh state; which acceptance is not testable; what is missing. On the go: ACT.

## 4. STEP 2 · Act
- **Tracker:** plan → `__curr_plan_tracker.md` (replace the last); tick as you go.
- **Scope lock** (`00` §3). Ideas outside it → `__mixed_TODOs.md`.
- **`___todo.md`** items the brief names: [DONE] only when built, seen, tested (keep CRLF).
- **Per step:** implement → compile → prints → tests (`40` §1) → learning note (§7).
- **Addendum mid-round** (SendMessage from the Architect): re-plan its part, keep going, list it in the report.
- **Keep going.** Stop only for: failed GATE, the round's stop condition, the budget. "Looks big" isn't a reason.
- **Text-only reply ends your run:** every message carries a tool call until the report.
- **Budget:** > ~500 k tokens or after a compaction → no new code-writing step. Closing work to ~700 k. Then hand off (done, not done, next step, tree state). Never leave the tree red.
- **Git:** none unless the round says. The Architect commits.
- (Unity) **End:** LivingRoom scene open, ready to play; no test scene.

## 5. Questions
- Never wait; never `AskUserQuestion`.
- Each: the feature in one plain sentence → the decision → options + consequences → your recommendation (taken).
- Destructive/irreversible act (`00` §3) → a question, not taken.
- Capture impossible / shows another app: delete it, finish the rest, record pending visual items, say so.

## 6. Unity standing rules
- Unity only via the MCP; one job (`40` §4, `unity-test-run`).
- Never `git checkout`/`switch` while Unity is open.
- One heavy run; FULL/build only with ≥ 1.5 GB available; never build during a test run.
- **Restart Unity:** File/Exit via `execute_menu_item` (`execute_code` blocks `Exit`) → relaunch detached (path below) → wait for `mcpforunity://editor/state`.
- **Machine facts:**
  - MCP instance `TileStories@d41388e4a2b2ebd4`;
  - `"C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -projectPath C:\Users\franc\Desktop\TileStories\TileStories`;
  - log `%LOCALAPPDATA%\Unity\Editor\Editor.log`; results `%USERPROFILE%\AppData\LocalLow\DefaultCompany\TileStories\TestResults.xml`;
  - `adb` `%LOCALAPPDATA%\Android\Sdk\platform-tools\adb`; builds → `TileStories/Builds/Android/` (git-ignored);
  - app "TileStories", bundle id `pt.tilestories.app`.

## 7. Teach
- The developer wants to build and test this without AI.
- After each feature, test, run or debug: a short learning note — what, how, where, why (C#/Unity mechanics, patterns, how tests run).
- Plain coder-to-coder notes, no formal tables.
- Collected in the report's "Learning summaries": his only view of them.

## 8. Rule map (one line per home)
- `CLAUDE.md`: routing + 10 never-lose lines [A edits].
- `00`: roles, principles, working rules, evidence, guides v1 (no history), concise everywhere.
- `10`: structure, ctx.py, levels.
- `20`: code shape, names, headers, logs.
- `30`: tokens, words, credits, design, accessibility.
- `40`: order, test layers, tiers + caps, running, visual evidence.
- `50`: safety checks, editing, scripts, terminal.
- `60`: done, guides, report.
- `__AI_Architect.md` [A]: review, commit, brief template, recurring.
- Skills (`.claude/skills/`):
  - worker: `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`, `device-session`, `lab-round`, `code-health-review`, `test-suite-review`, `domain-review` (A triggers);
  - [A]: `domain-planning` (+ "Options", also W), `kit-making`, `guidelines-review`, `lab-publish`;
  - both: `subagents`.
- Scripts: `tools/ctx.py` (map, `--find`, `--check`, `--tree`, `--budget`; spec `tools/ctx_spec.md`).
- Hooks: none.
- Data: `DOMAINS.md`, `EditorIndex.json` [A owns], `_4.12`, `_6.0`, kits `_6.x`, `_5.1` (on demand).
- Memory: Architect notes; worker lessons live in the rules above.

---

## `And now: Lab round L2c -- Services and the app shell · L2's hand-off (M2 ready)`
GATE: Lab. Branch: `unity/m2-services` (Lab paths + `EditorIndex.json`). Starts after L2b is committed (one builder in `src/`).
Goal: every M2 item decided in the Lab, so Unity M2 starts with nothing open (Lab ahead of Unity, `__AI_Architect.md` §5).
Read:
- `_6.0` §5 rows L2, L2c and §4 row M2;
- `proj_guides/_6.12_Plan_Audit/E_config_design_system.md` §3 (item lists), `F_config_domains.md` (M2 domains);
- `editor/kit.js` (`itemList`), `screen/router.js` (`actionDef`), `phone/feedback.js`;
- `proj_guides/_6.13_*_Kit/` PORT_MAP (the Unity names M2 will use);
- Lab `README.md`.
Already in Unity (M2.0b), so match it: `UiCueService` + `IHaptics`; `ItemListField` drawer (pick, move, remove, + Add, warnings, never locks); actions registry boot; `app/design.json` (theme, bright light, Reduce Motion, cues).
Build (in order; mark each item's Unity path):
1. **(i) Action bar** on `actionDef` + one item list (the kit's `itemList`); cap + warning, never a lock.
2. **(k) Onboarding, Settings, Explore lists** as item lists on the same kit (one pattern, three hosts).
3. **(j) Guidance buttons** picked from the action registry, not hard-coded.
4. **(a) Mini player** in the guide's Mini slot: one print per look (4) + its Editor row.
5. **(l) Offline forms registry** + the "Without a network" state: what each screen shows offline; one row per form.
6. **(m) Haptics and sound out of `D.card`** into the app's cue settings (the Unity `app_design.cues` shape); 1.4 Sound row refers to 1.2.5 cues. Settings › Sound and motion: Sounds (cues, scenes, place sound; never the guide or haptics) + Vibration (haptics) as decided.
7. **(n) Audience and depth traits** on 1.1 (Expert/Fun + Depth = content, never looks).
8. **(e) `_4.12` refresh** + one bulk OK page (a row per decided item, PT-PT, prints).
9. **(o) `render_index.py`** checks that every row's data key exists in `D` (a missing key = a named error).
10. **Playful weight check (from Unity M2.0c):** measure the Fredoka "l" stem in px on the `ds_approve` sheet at 28/56/112 px (ink across a row). Unity measures 4.17 / 8.27 / 16.55 px. Report both; > 5 % heavier in the Lab = gamma blending, say so.
11. **test13d (from L2b):** the wake works now; still red: a 5th door (`route:theme:architecture`) vs the test's 4, [continue], [ambient] (the offer never comes since L2), [marks] (needs ambient). Fix the cause or the stale expectation; say which.
Contrast: every look change passes test15k [contrast], sunlit wall included.
TEST PLAN:
- Baseline: none.
- Tier Feature: the test files of the items touched + test15k, test10x, test10y, test13d, `runtest8.ps1 -tabs app`; console scenes for each new flow.
- Heavy lock for every run. ≤ 20 min first runs (reruns of reds reported apart).
Stop when: 1-11 built, rows in the index, feature tests green. Budget stop: 1-5, hand off the rest.
Docs: `PROTOTYPE_STRUCTURE.md` rows, module headers (≤ 15-word line 1), `EditorIndex.json` rows (`render_index.py --check`).
Out: Unity; publishing; paid calls. Git: none.
WORKER MODEL: Opus + high. SUBAGENTS: at most one, for mechanical item-list migrations (Sonnet + medium).
Report extras: items done vs handed off; each item's Unity path; index changes; the M2 brief's open points (should be none).
System notes: no.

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
