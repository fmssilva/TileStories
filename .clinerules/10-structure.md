# 10 · Structure
Shared. Where a new thing goes. What exists is never written here: `tools/ctx.py` generates it from disk (§0).

## 0. The map: `tools/ctx.py` (spec `tools/ctx_spec.md`)
- **Levels, the same in 5 dimensions** (code · Editor · design kit · data · settings), one line a node: `ctx.py --level L0` (the project) · `--level L1 <Domain>` · `--level L2 <id>` (`code:<folder|file>`, `ed:<number>`, `kit:<Part>`, `data:<family>`, `set:<key>`).
- **A round:** `TestEvidence/rounds/<id>/context.md` = L0 + L1 of its domain + an L2 card per owner its pack names (+ the kit card for visible work). The Architect writes it with `ctx.py --round <id>`; `round_check` is red when it is stale or names an owner that is not on disk.
- **Before creating:** `ctx.py --find "<words>"` in ≥ 2 wordings + grep; list the queries in the plan.
- **New file or folder = its line in the same change** (also when you move it, or change a file whose line is missing or too long). A code file (`.cs`, `.uss`, `.uxml`) → its header's line 1 (`20` §3). A folder → its row in `tools/notes/<Domain>.tsv` (`Apps.tsv` for walls, `_project.tsv` for the rest): what it holds + what does not go there; never a child file or an Editor number. Deleted folder → delete its row.
- **Limits** (the one table; `ctx.py` reads the same numbers):

| The line | Where | At most, words |
|---|---|---|
| file | its header's line 1 | 12 |
| folder | its registry row | 40 |
| domain or wall root | its registry row | 80 |

- **Checked:** `round_check` runs `ctx.py --links --since <Base>`: red on a code file added or changed without its line 1 or over 12 words, a folder without its row (a folder named only by its shape still needs one), a row over its limit, a row whose folder is gone; in a domain whose registry head says `# links: strict`, an owner a doc names that is not on disk (a planned one is written `novo:<name>` until it is built).
- **`ctx.py` missing or failing:** `round_check` is red; stop and report it (GATE item).

## 1. Where a new thing goes
### 1.1 Framework / Apps
- `Assets/Framework/` = same for every wall. `Assets/Apps/<Wall>/` = one self-contained wall.
- Framework never names a wall; walls never name each other. To Framework only when a 2nd wall needs it unchanged.
- A wall's data: `Apps/<Wall>/Data/`, one JSON per document (`_6.3_M1_Data_Kit`); builds bake `StreamingAssets/<Wall>/` (git-ignored).

### 1.2 Runtime / Editor / Tests / Dev
- `Runtime/` ships: assembly `TileStories.<Domain>`; `Data/` joins `TileStories.Data`.
- `Editor/` → `TileStories.Editor` by `.asmref` (POI Editor home: `PoiEditor/Editor/`).
- `Tests/` → test assemblies by `.asmref`. `Dev/` → `TileStories.DevTools` (Editor + dev builds): intentional, never in the build list.
- Nearest `.asmdef`/`.asmref` above decides. Runtime never references Editor.

### 1.3 Menus
- Per-wall config → POI Editor window. `[MenuItem("TileStories/...")]` only if a wall developer would click it.

### 1.4 Domain shape, assemblies
- Group by what it does; no catch-all utils.
- Shape: `Runtime/{Data/, Rules/, <Feature>/{Screen,World}/}`, `Editor/`, `Tests/{EditMode,PlayMode}` (+ `Live/` only for Editor→Play Mode push), `Dev/` (galleries, demo spawners). Why: `_6.0_Unity_Plan_Inputs/verdict_structure.md` §3.
- Tests with their domain; shared fixtures, test asmdefs, architecture guards → `Framework/TestKit/`.
- One runtime asmdef per domain, born with its first file; namespace `TileStories.<Domain>`, sub-folders add none. All `Data/` = one `TileStories.Data`. Time = `WallTime` (avoids `UnityEngine.Time`).
- **Registries, one idiom.** Runtime: an instance, composed by a pure function in AppShell (called by boot, the Editor, the bake and tests) from each domain's `<Domain>Registrations.Register(...)` (document families and new registries; actions keep `<Domain>Actions.Register(ActionRegistry)`), reset by `StaticState`. Editor discovery: an attribute + `TypeCache`, the `TileStories.Editor` assembly only. `.Shared` only where a wall app already extends one (`ctx.py --find Shared`); never a new one. Never an unguarded hand list another domain must remember.
- **Levels guard assemblies, not data:** any domain reads any record through `TileStories.Data`.
- **Editor drawers:** static `Draw(EditorPartContext)` + `[EditorPart(id)]` in `<Domain>/Editor/`; no new `partial class POIEditorToolWindow`.
- **Editor rows:** a plain row = an index line (`field` + `cell` + `options` | `range` | `source`) on a part in `indexParts`; storage that is no plain field = one `[EditorRow(id)]`; a list owned by code = `[EditorRowOptions(source)]`. Guard: `EditorRowBindingTests`.
- **A wall document:** one `WallDocumentFamily`; never a new root field on `WallConfigData`, never an own loader.
- **Guarded composition:** `CompositionRootGuardTests` (actions, families), `StaticStateGuardTests`, `DomainShapeTests`. Source roots are computed (`SourceRoots`), never hand-listed.
- **Live push:** one `ILivePlayModeApplier` with a free `Order`, discovered (no list). A list's count: `[EditorPart(id, Count = nameof(X))]`.
- **`Rules/`:** pure and stateless: every file under `Rules/` and rule-named files elsewhere; no scene type (`MonoBehaviour`, `GameObject`, `UIElements`), no mutable static (`RulePurityTests`). `Data/` inert: plain values, enums, records; names only Services (`DataInertTests`). Allow-lists: a reason per line, shrink only.
- **Words:** visitor text = `List<ScopeCell>` + `[VisitorText]` (`WordCellsGuardTests`).
- **New domain:** `proj_guides/DOMAIN_TEMPLATE.md`; its level from `AssemblyLevelTests`, the one table of levels, planned domains included (`ctx.py --level L1` prints a domain's refs).
- **Arrows point down** (`AssemblyLevelTests`). Upward need → a registry or typed event the lower domain owns.
- One thin host per domain on the session object: `<Host>.Of(session)`. The session names no domain above it.
- Runtime never names dev code: a dev hook is owned by the runtime domain and filled from `DevTools`. A component a built scene holds = runtime code.

### 1.5 UI boundary is spatial
- World-space on the wall → uGUI, a feature's `World/`. Screen-space → UI Toolkit, a feature's `Screen/`.
- Draws on any panel → `Runtime/Blocks/`, `Runtime/Elements/`; never names the sheet/host (`RenderTargetGuardTests`).
- A UI part, element or skeleton → the App tab kit (`Services/Runtime/Ui`, catalogue `proj_guides/domains/app-tab/kit.md`), never a domain.

### 1.6 One home for paths, assets, statics
- Folders/assets named only via `FrameworkPaths` (`Services/Runtime/Paths`), `EditorPaths` (`PoiEditor/Editor`), `TestPaths` (`TestKit/PlayMode`). Not `Resources.Load` keys.
- USS/UXML refs: absolute (`/Assets/...`) or same-folder. Never `url("../`.
- Nothing large in a runtime `Resources/` (ships in every build). Test assets → an Editor folder's `Resources/`. `LivingRoomDeviceBuildTests`: shipped `Resources/` < 8 MB.
- Source-scanning guards assert > 0 files scanned.
- Mutable statics reset by `StaticState.ResetAll()` or allow-listed in `StaticStateGuardTests`.
