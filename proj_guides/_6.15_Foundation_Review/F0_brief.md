# F0 · Fundações: the round briefs

- Source: `B_structure.md` (S1-S5, G1-G9, §6) and `C_editor.md` (M1, M2, M7, §7). Plan row: `_6.0` §4.2 F0.
- **Two rounds, F0a then F0b.** Why:
  - two owners (the wall's data path + the Editor shell's parts; the index's rows + generic drawers): `__AI_Architect.md` §5 "two owners = two rounds";
  - F0b writes `EditorIndex.json`, which Lab L2c writes now: one writer at a time. F0a never touches the index;
  - T1b (test fixtures) fits between them, so the Unity lane never waits;
  - one round would pass the worker's ~500 k token budget (9 guards + 2 new patterns + 4 drawers).
- Lane order: T1's night FULL → **F0a** → T1b → **F0b** (after L2c is committed) → M2a. Lab L2d follows F0b (M2's rows get the same fields).
- Paths below are relative to `TileStories/Assets/Framework/` unless they start with `proj_guides/` or `Apps/`.

## Architect, before launch
1. `.clinerules/10-structure.md` §1.4, add these lines (the worker follows them, never edits the rule; the last one after F0a writes the file):
   ```markdown
   - **Registries, one idiom.** Runtime: an instance, built at boot by AppShell from each domain's `<Domain>Registrations.Register(...)`, reset by `StaticState`. Editor discovery: an attribute + `TypeCache`. `.Shared` only where a wall app already extends it (`BlockRegistry`, `ElementRegistry`, `NavElementRegistry`, `CardServices`, `CardStringSources`); never a new one. Never a hand list another domain must remember.
   - **Levels guard assemblies, not data:** any domain reads any record through `TileStories.Data`.
   - **Editor drawers:** static `Draw(EditorPartContext)` + `[EditorPart(id)]` in `<Domain>/Editor/`; no new `partial class POIEditorToolWindow`.
   - **A wall document:** one `WallDocumentFamily`; never a new root field on `WallConfigData`, never an own loader.
   - **New domain:** `proj_guides/DOMAIN_TEMPLATE.md`.
   ```
2. Brief critic on each round (new patterns + shared ground): `__AI_Architect.md` §6.
3. F0b only: L2c committed; nobody else writes `EditorIndex.json`.
4. After F0a's gate: the rule lines above checked against what was built; after F0b's: `_5.1` + skill `editor-rows` name the generic families.

---

## `And now: Unity block F0a -- Wall data path + Editor shell · one document pattern, static drawers, no hand lists`
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Lab rounds run beside you on Lab paths. Heavy lock `%TEMP%/ts_heavy.lock` for every run.
Goal: a new domain adds a document, a drawer, an applier, actions and statics **without editing a central list**, and a guard fails when it forgets. No visitor-facing change, no data change.
Replaces:
- `time.json`'s own path (`WallTimeHost.Load`, `WallTimeBakeStep`, the three name skips): **migrated** onto the family registry; the skips **deleted**;
- "a drawer is an instance method of `POIEditorToolWindow`" (`EditorPartRegistry.cs:40`): **merged** (both forms accepted; the 61 legacy partial files stay, the list only shrinks); WallTime's partial: **migrated** to the static form;
- `BuiltNowBlock = "M1"`: **deleted**, `BuiltBlocks` set;
- `FrameworkPaths.RuntimeRoots` hand list, the 13 `new` appliers in `LivePlayModeConfigPush.cs`, the `ItemCountOf` switch: **deleted**, computed or discovered.
First open: the POI Editor and LivingRoom in Play look and behave as before (same outline, same 3.1.4 Time rows, same "(26 POIs)" count line). The only new things: red guards on planted cases, and `DOMAIN_TEMPLATE.md`.
Read: `ctx.py PoiEditor`, `ctx.py Wall --focus Runtime/WallData`, `ctx.py WallTime`; `B_structure.md` (all); `_6.0` §1-§3; `_6.3_M1_Data_Kit` README; skill `editor-rows` (drawer rules only).
Editor nodes: none (no row added, moved or renamed; `EditorIndex.json` untouched).
Build (in order):
1. **`BuiltBlocks` as a set.** `EditorPartRegistry.BuiltBlocks = { "M1", "M2.0" }`; `Required` reads it.
   - Acceptance: `MissingDrawers` on the real index = 0, or each missing M2.0 part named in the report with its fix (a drawer now, or a row for F0b; never an allow-list). Test: a planted part of an M2.0 node without a drawer is reported.
2. **`WallDocumentFamily`, `time.json` first.**
   - Runtime descriptor in `Wall/Runtime/WallData/`: family id, file or item-folder pattern, record type, current version, owner. One registry (the idiom above); the composition is callable by the Editor and the bake without a running app.
   - Editor-side per family (validator rules, bake step, migrations, live-push family id): found by family id through `TypeCache`; kept in the owner's `Editor/`.
   - `WallDataSource`, `WallDataStore`, `WallDataValidator`, the bake, the migrator and the live-push dispatcher iterate the families. Today's `NodeFiles` + `places/` appear as legacy families through an adapter over `WallDataFileMap` (map untouched; `WallConfigData` gains nothing).
   - `time.json` → WallTime's family: loaded, validated, baked, saved and undone through the shared path. Its rows stay read-only (editing = M4).
   - HOW not decided here (descriptor shape, where composition lives): skill `domain-planning` "Options", recommendation taken, written in the report.
   - Acceptance: `"time.json"` appears in no `.cs` outside WallTime (grep = 0 in `Wall/`, `PoiEditor/`); `OtherOwnersFiles` gone; LivingRoom `Data/` byte-identical after open + Save; `StreamingAssets/LivingRoom/` bake byte-identical to the one before (hashes in the report); a store edit of a `time.json` field + Undo restores the file text (EditMode, real `WallDataStore`); a file under `Data/` with no family fails `WallDocumentFamilyTests` (planted), two families claiming one file fail it.
3. **Static drawers on an `EditorPartContext`.**
   - `EditorPartRegistry` also accepts `static void Draw(EditorPartContext ctx)` on any class of `TileStories.Editor`. Context = the documents (store by family), the undo + live-push scope, the kit rows (delegating to the window's `FieldRows` / `RowLayout`; no kit rewrite), foldout state by part id (held by the context, no serialized field on the window), the current scope cell (the start look until M2's scope bar; settable by tests).
   - Proof: `WallTime/Editor/POIEditorToolWindow.WallTime.cs` → a static drawer class in `WallTime/Editor/`, its foldout fields off the window.
   - Ratchet: the list of files declaring `partial class POIEditorToolWindow` (61 → 60) only shrinks; a new one fails.
   - Acceptance: 3.1.4 draws the same rows (capture before/after, dark skin, compared item by item); `Problems` empty; planted: a static drawer with a wrong signature is reported; the ratchet red on a planted partial.
4. **No central list to remember.**
   - a. Static-state roots computed: every `Framework/<Domain>/{Runtime,Dev}` + `Services/LookKit`, in TestKit (only tests read `RuntimeRoots`: check with grep, then delete it from `FrameworkPaths`). Precondition ≥ 12 roots and today's 12 among them. New statics the wider scan finds: a reset entry in `StaticState`, or an allow-list line with its reason.
   - b. Live-push appliers through `TypeCache.GetTypesDerivedFrom<ILivePlayModeApplier>()`, ordered by a declared order. Acceptance: the dispatcher's applier sequence = today's 13, same order (pinned in the test before the change); two appliers with one order value fail.
   - c. Actions: every `*Actions.Register(ActionRegistry)` of a runtime assembly is reached from `AppActions.Build`. Acceptance (reflection, EditMode): each action a domain's `Register` adds to an empty registry is in `AppActions.Build()`; a planted unregistered domain fails.
   - d. A list node's item count comes from its part (a count provider beside the drawer, through the context). Acceptance: no part id literal in `PoiEditor/Editor/Shell/` (grep); the Places count line unchanged in the capture.
5. **The missing guards** (form: real-file precondition, planted violation, shrink-only allow-list with a reason per line).
   - G3 `RulePurityTests`: every file under `Runtime/Rules/` (not by suffix) + no mutable static; allow-list the five of B W1.
   - G4 `NoProfileLiteralsTests`: no style, audience or depth option name in Framework runtime code; names read from the declared data (theme styles today), never typed in the test; today's hits = a ratchet list, counted in the report.
   - G6 `DomainShapeTests`: every `Framework/<Domain>` with a runtime asmdef has `Tests/EditMode`, the `.asmref` of each folder it holds (`Runtime/Data`, `Editor`, `Tests/EditMode`, `Tests/PlayMode`, `Dev`), and is referenced by `AppShell`, `Editor`, `Editor.Tests`, `Tests.Runtime`, `DevTools`; `Editor.Tests.Live` and the LivingRoom test asmdefs lacking WallTime + Guide: add, or a declared exception with its reason.
   - G1, G2, G5, G7, G8, G9 = steps 4a, 1, 2, 4b, 4c, 3.
   - Acceptance: each guard seen red once on its planted case (named in the report), green on the tree.
6. **`proj_guides/DOMAIN_TEMPLATE.md`**: B §6's 25 steps, true after this round (steps 7, 10, 20, 21 in their new form), terse bullets, one example file to copy per step. Proposed `10` §1.4 wording differences → the report (the Architect edits rules).
TEST PLAN:
- Baseline: none (last green = `d273c58`). Tree moved since → EditMode `TestKit` guards only.
- Feature, per step (EditMode unless said): 1 `EditorPartRegistryTests` · 2 `WallDataFilesTests`, `WallDataStoreTests`, `WallDataValidatorTests`, `WallDataBakeTests`, `WallDataMigratorTests`, WallTime's EditMode fixtures, the new family tests; PlayMode: WallTime's fixtures + `CardSmoke` (the wall boots through the changed source) · 3 `EditorPartRegistryTests`, `PoiEditorWindowHostTests`, `DesignSystemEditorTabTests` · 4 `StaticStateGuardTests`, `StaticStateResetTests`, `VisitorStateIsolationTests`, the Live push fixtures (`Card/Tests/Live`), `ActionRegistryTests` · 5 the new guards.
- End: **one CORE** (shared ground: `WallDataSource`, `StaticState`, the Editor registry, the live-push list). FULL = the Architect's night run after the merge.
- Gates: zero failures; new tests present by name; times per run.
Stop when: 1-6 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 3 are the round; past ~500 k tokens hand off 4 → 5 → 6 in that order (never a half-moved `time.json`: step 2 finished or reverted).
Docs: `DOMAIN_TEMPLATE.md`; file headers; `tools/structure/notes.tsv` for new folders; `ctx.py --check`; the WallTime guide's data section (its file now a family).
Out: any row, tab or index change; moving Wall / Card / Find drawers out of `PoiEditor/`; splitting `WallConfigData` or `SpecificMarker` (M3's first step); renaming card-named ports in Services; hosts' attach order; test fixtures' speed (T1b); `.clinerules/`. Paid calls: none. Git: none.
WORKER MODEL: Fable + high, because these are the patterns 14 domains copy (data shape, composition, shared Editor seam). SUBAGENTS: Unity single owner; at most one read-only (the 61-file partial list, the statics scan), ceiling Opus + medium.
Report extras: the Options tables of step 2; hashes before/after (Data, bake); each guard's planted case; statics found by the wider scan; the ratchet counts (partials, profile literals); what a new domain now edits by hand (the list, should be `AssemblyLevelTests.Levels` + asmdef references only). System notes: no.

---

## `And now: Unity block F0b -- Editor rows from the index · a row is data, four generic drawers, proven on 1.2`
GATE: Unity. Branch: `unity/m2-services`. Starts after F0a + T1b are merged and Lab L2c is committed (you are the only writer of `EditorIndex.json`). Heavy lock for every run.
Goal: a decided row is drawn from its index entry (name, help, data, options, cell, default), so M2's 84 rows and M3's 80 need no hand-written drawer for the common families. Proof = the design-system nodes 1.2.1-1.2.5.
Replaces:
- `KnobNames` and the retyped help strings in `Services/Editor/Design/POIEditorToolWindow.DesignSystem.cs`: **deleted** (the row's name and help are read);
- the knob loop and the hand-drawn choice, reference and passive lines of 1.2.1-1.2.5: **migrated** to the generic drawers (static, on F0a's context);
- the typed `shown` values in the index: **deleted as typed**, generated;
- F0a's C# `BuiltBlocks` literal: **migrated** to the index's `builtBlocks` (one home for Unity and `render_index.py`).
- Stay hand-written (views): the token tables of 1.2.2, the cue demo (`TryCue`), the component gallery lines.
First open: Editor › 1 App › 1.2 Design system at the default (fresh window, start look): the same rows in the same order as today, each with the index's name and (i) text; 1.2.1's knobs edit the start look's cell; every node title carries an **App** or **Wall** chip; nothing else in the Editor changes.
Read: `ctx.py PoiEditor`, `ctx.py Services --focus Editor`; `C_editor.md` §1 M1, M2, M7 and §7; skill `editor-rows` → `_5.1` "HOW TO USE"; `proj_guides/_6.1_Editor_Index/README.md`; `_6.13_Design_System_Kit` README (`ThemeCellRule`).
Editor nodes: 1.2.1 Looks, 1.2.2 Tokens, 1.2.3 Primitives, 1.2.4 Components, 1.2.5 Motion and cues (rows' fields); every node (`scope`). No row added, renamed or moved.
Build (in order):
1. **The row's fields in the index.**
   - Row: `field` = `<family id>:<path in the document>` (Unity's exact path; `data` stays the Lab's), `options` (the closed list: key + name), `cell` (`none`, `style-mode`, `audience`, `depth`, `audience-depth`, `language`), `default`. Check `field` does not clash with an existing key before naming it.
   - Filled for the decided, editable, non-LAB rows of 1.2.1-1.2.5 (kinds row, ref, passive; lists and views declare none).
   - Top level: `builtBlocks: ["M1", "M2.0"]`.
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
4. **Node `scope`.** Every node gets `scope` (`app` or `wall`), from its rows' key roots; the outline shows the chip.
   - `render_index.py`: a row whose `data` root disagrees with its node's `scope` = an error inside built blocks, a printed list elsewhere (C M7's known leaks go to that list for L2d; nothing is moved here).
   - Acceptance: 92 nodes with a scope; the mismatch list in the report; the chip on a capture of an app node and a wall node.
5. **`shown` made true.** Generated by `render_index.py` from the sources (`[EditorPart("...")]` ids + `Covers` + the rows the generic drawers cover): `built` = every required part drawn, `built (part)` n of m, `planned`; LAB unchanged. `--check` fails when the JSON's value is stale.
   - Acceptance: 1.2.1-1.2.5 read `built`; 4.3 and 4.5 no longer `built` unless a part is drawn under their ids; 2.6 `built (part)` 1 of 5; an EditMode test compares the generated values with the live registry (same answer from both sides); `EDITOR_INDEX.md` §4 regenerated.
TEST PLAN:
- Baseline: none (F0a's CORE green).
- Feature, per step: 1 `render_index.py --check`, Lab `python build.py` · 2 `EditorPartRegistryTests` · 3 `DesignSystemEditorTabTests`, `AppDesignHostTests`, `PoiEditorWindowHostTests`, the new family-drawer fixtures, the Live push fixtures (full EditMode: the round touches an Editor live push) · 4-5 `EditorPartRegistryTests`, `render_index.py --check`.
- End: **one CORE** (shared ground: the Editor shell and registry, `app/design.json`'s write path).
- Gates: zero failures; new tests by name; captures opened and judged.
Stop when: 1-5 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 3 are the round; hand off 4 then 5 (both are index + script work, safe for a Sonnet round).
Docs: `proj_guides/_6.1_Editor_Index/README.md` (the row's fields, `builtBlocks`, `scope`, generated `shown`); `EDITOR_INDEX.md` regenerated; `DOMAIN_TEMPLATE.md` step 20 (a generic row needs no drawer); file headers; `ctx.py --check`.
Out (waits, with its owner):
- **M2:** the scope bar's UI (0.2), `ItemListField`'s first callers, M2's rows on these drawers, `+ New wall`, one row for Mode a visitor starts on (4.1 a reference).
- **L2d (Lab):** the fields of M2's 84 rows, cues and sound under one owner (1.4), one block per row, nested item options, the NO EFFECT marks, wall-specific row names, the scope leaks.
- **M3:** the list-accordion family, Words (Aa) on its element, **Preset + Compose** (On tap first), a generic ▶ (`show: <state>`), `SpecificMarker` on per-part drawers; the On tap index clean-up comes from L3.
- **Each domain's block:** its legacy partials moved to its `Editor/` (pure moves).
- **The developer:** tab moves, a Publish tab, the recipes of C §6.
Paid calls: none. Git: none.
WORKER MODEL: Fable + high, because every later Editor row copies these four drawers and the row's data shape. SUBAGENTS: Unity single owner; one for filling the 1.2 rows' fields from the kit and the theme data (Sonnet + medium), checked by `render_index.py`.
Report extras: rows per family covered in 1.2 (and how many of all decided rows the four would cover, by the index's `kind` + `cell`); lines removed from `DesignSystem.cs`; the scope mismatch list; the `shown` values that changed; open points for L2d. System notes: yes (the 4th-5th round since the last).
