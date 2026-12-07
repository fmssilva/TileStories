# 10 · Structure
Shared. Where things live. The map is generated (§0), never hand-written.

## 0. The map: `tools/ctx.py`
- **Each round:** `python tools/ctx.py <Domain> [--focus <folder>]`. Prints:
  - big picture: project + Editor tab, levels 1-2, one line each;
  - detail: the domain + its ancestors (with siblings), shared ground (Services, `Services/Ui`, LookKit, TestKit), lower domains it may reference, its Editor nodes + rows, the index head "Before you add an Editor row" + cell model, global tokens + role lines.
- **Before creating:** `ctx.py --find "<words>"` (files, folders, types, members, Editor nodes/rows, tokens, guide headings) in ≥ 2 wordings + grep. List the queries in the plan.
- **Descriptions:** code file → first header-comment line (`20` §3). Folders, non-code → `tools/structure/notes.tsv`. Third-party/Unity folders → folder level only. Creator writes it, same round. `ctx.py --check` at finish.
- **`ctx.py` missing/failing:** GATE item. Fallback `--tree` → archived tree (until the trial ends) → Glob + §1. Say so.
- Spec: `tools/ctx_spec.md`.

## 1. Principles
### 1.1 Framework / Apps
- `Assets/Framework/` = same for every wall. `Assets/Apps/<Wall>/` = one self-contained wall.
- Framework never names a wall; walls never name each other. To Framework only when a 2nd wall needs it unchanged.

### 1.2 Runtime / Editor / Tests / Dev
- `Runtime/` ships: assembly `TileStories.<Domain>`; `Data/` joins `TileStories.Data`.
- `Editor/` → `TileStories.Editor` by `.asmref` (POI Editor home: `PoiEditor/Editor/`).
- `Tests/` → test assemblies by `.asmref`. `Dev/` → `TileStories.DevTools` (Editor + dev builds). Neither ships.
- Nearest `.asmdef`/`.asmref` above decides. Runtime never references Editor.

### 1.3 Menus
- Per-wall config → POI Editor window. `[MenuItem("TileStories/...")]` only if a wall developer would click it.

### 1.4 Domain shape, assemblies
- Group by what it does; no catch-all utils.
- Shape: `Runtime/{Data/, Rules/, <Feature>/{Screen,World}/}`, `Editor/`, `Tests/{EditMode,PlayMode}` (+ `Live/` only for Editor→Play Mode push), `Dev/` (galleries, demo spawners). Why: `_6.0_Unity_Plan_Inputs/verdict_structure.md` §3.
- Tests with their domain; shared fixtures, test asmdefs, architecture guards → `Framework/TestKit/`.
- One runtime asmdef per domain, born with its first file; namespace `TileStories.<Domain>`, sub-folders add none. All `Data/` = one `TileStories.Data` (asmdef in `Wall/Runtime/Data/`). Time = `WallTime` (avoids `UnityEngine.Time`).
- **Registries, one idiom.** Runtime: an instance, composed by a pure function in AppShell (called by boot, the Editor, the bake and tests) from each domain's `<Domain>Registrations.Register(...)` (document families and new registries; actions keep `<Domain>Actions.Register(ActionRegistry)`), reset by `StaticState`. Editor discovery: an attribute + `TypeCache`, the `TileStories.Editor` assembly only. `.Shared` only where a wall app already extends it (`BlockRegistry`, `ElementRegistry`, `NavElementRegistry`, `CardServices`, `CardStringSources`); never a new one. Never an unguarded hand list another domain must remember.
- **Levels guard assemblies, not data:** any domain reads any record through `TileStories.Data`.
- **Editor drawers:** static `Draw(EditorPartContext)` + `[EditorPart(id)]` in `<Domain>/Editor/`; no new `partial class POIEditorToolWindow` (from F0a).
- **Editor rows:** a plain row = an index line (`field` + `cell` + `options` | `range` | `source`) on a part in `indexParts`; storage that is no plain field = one `[EditorRow(id)]`; a list owned by code = `[EditorRowOptions(source)]`. Guard: `EditorRowBindingTests` (from F0b1).
- **A wall document:** one `WallDocumentFamily`; never a new root field on `WallConfigData`, never an own loader (from F0a).
- **Guarded composition:** `CompositionRootGuardTests` (actions, families), `StaticStateGuardTests`, `DomainShapeTests`. Source roots are computed (`SourceRoots`), never hand-listed.
- **Live push:** one `ILivePlayModeApplier` with a free `Order`, discovered (no list). A list's count: `[EditorPart(id, Count = nameof(X))]`.
- **`Rules/`:** pure and stateless: every file under `Rules/` and rule-named files elsewhere; no scene type, no mutable static (`RulePurityTests`).
- **Words:** visitor text = `List<ScopeCell>` + `[VisitorText]` (`WordCellsGuardTests`).
- **New domain:** `proj_guides/DOMAIN_TEMPLATE.md`.
- **Arrows point down §2.** Upward need → a registry or typed event the lower domain owns (`WallSession` events, `BlockRegistry`, `CardServices`, `CardStringSources`). `AssemblyLevelTests` holds it.
- One thin host per domain on the session object: `<Host>.Of(session)` (`FindHost`, `CardHost`). `WallSession` names no domain above it.
- Runtime never names dev code: dev hooks owned by the runtime domain (`WallSession.DemoStagesFactory`, `PoiCardHost.DemoFactory`), filled by `DevTools/DevHooks.cs`. A component a built scene holds = runtime code (mock tracker in `Wall/Runtime/Tracking/`).
- `Rules/` pure (no `MonoBehaviour`, `GameObject`, `UIElements`; `RulePurityTests`). `Data/` inert: plain values, enums, records; names only Services (`DataInertTests`). Allow-lists: a reason per line, shrink only.

### 1.5 UI boundary is spatial
- World-space on the wall → uGUI, `World/` (in practice `Wall/Runtime/Markers/World/`).
- Screen-space → UI Toolkit, `Screen/`.
- Draws on any panel → `Runtime/Blocks/`, `Runtime/Elements/`; never names the sheet/host (`RenderTargetGuardTests`).
- `Services/Runtime/Ui/{Theme,Shared}/` serve both.

### 1.6 One home for paths, assets, statics
- Folders/assets named only via `FrameworkPaths` (`Services/Runtime/Paths`), `EditorPaths` (`PoiEditor/Editor`), `TestPaths` (`TestKit/PlayMode`). Not `Resources.Load` keys.
- USS/UXML refs: absolute (`/Assets/...`) or same-folder. Never `url("../`.
- Nothing large in a runtime `Resources/` (ships in every build). Test assets → an Editor folder's `Resources/`. `LivingRoomDeviceBuildTests`: shipped `Resources/` < 8 MB.
- Source-scanning guards assert > 0 files scanned.
- Mutable statics reset by `StaticState.ResetAll()` or allow-listed in `StaticStateGuardTests`.

## 2. Assembly levels (`AssemblyLevelTests`)
- L0 `LookKit` (`Services/LookKit`), L1 `Services` (`Services/Runtime`): reference nothing of ours.
- L2 `Services.Ui` → Services, LookKit.
- L3 `Data` → Services.
- L4 `Wall` → Data, Services, Services.Ui (+ Input System, Immersal, TMP).
- L5 `WallTime` → Wall, Data, Services, Services.Ui.
- L6 `Geo` → WallTime, Wall, Data, Services.
- L7 `Find` → Wall, Data, Services, Services.Ui.
- L8 `Card` → Find, WallTime, Wall, Data, Services, Services.Ui, LookKit (+ Input System).
- L9 `Guide` → WallTime, Wall, Data, Services, Services.Ui (+ Addressables).
- L14 `Feedback` → Wall, Data, Services.
- L15 `AppShell` → every runtime assembly.
- Planned: Stories 10 (M6), Routes 11 (M10), Games 12 (M7), Album 13 (M11), SharedPlay 14 (M8). Milestones: `DOMAINS.md`.
- Above runtime: `DevTools` (every `Dev/`), `Editor` (every `Editor/`), `Editor.Tests` (`Tests/EditMode`), `Tests.Runtime` (`Tests/PlayMode`), `Editor.Tests.Live` (`Card/Tests/Live`).
- `TileStories.LivingRoom` → Card, Data, Services; Framework never references it.

## 3. Standing facts
- LivingRoom = the only real wall (dev + test). `Panorama/` = kept scaffold (the printed wall's app, `_6.0` §9).
- Wall data: `Apps/<Wall>/Data/`, one JSON per document (`_6.3_M1_Data_Kit`); builds bake `StreamingAssets/<Wall>/index.json` (git-ignored).
- `Dev/` folders are intentional infrastructure, not garbage; never in the build list.
