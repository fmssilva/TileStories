# M0b checks: what the moves touch besides the files

Everything here was checked on disk on 2026-11-30, against master `71fb5fb` (the Unity tree is unchanged since `e4145f4`, M0). The
scan scripts read type names in code, with comments and strings blanked. The compiler stays the judge: a phase 2 error the scan missed
is handled by the rule in section 5.4, not by a code fix.

Sections:
1. The `Resources/` folders
2. The path tables, and the callers that need more than a new value
3. USS `url("/Assets/...")` and other asset-to-asset paths
4. Scenes, prefabs and assets: all by GUID
5. The asmdef and `.asmref` files
6. The cross-owner code edges M0b does not cut (the allow-list)
7. Other things checked

---

## 1. The `Resources/` folders: inner paths kept, so no `Resources.Load` string changes

| Today | After M0b | What `Resources.Load` asks for (unchanged) |
|---|---|---|
| `Framework/Runtime/Resources/TileStories/CardMediaLibrary.asset` | `Framework/Services/Runtime/Resources/TileStories/CardMediaLibrary.asset` | `TileStories/CardMediaLibrary` (`CardMediaLibraryLookup.FrameworkResourcesPath`) |
| `Framework/Runtime/Resources/TileStories/CardMedia/**` (README, audio, models, panoramas, pictures, video) | `Framework/Services/Runtime/Resources/TileStories/CardMedia/**` | `TileStories/CardMedia/...` (`ResourcesMediaSource`) |
| `Framework/Runtime/Resources/TileStories/Themes/Theme.default.asset` | `Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset` | `TileStories/Themes/Theme.default` (`ThemeController`, `ThemeModeRuleTests`) |
| `Framework/Runtime/Resources/TileStories/PanoramaUnlit.mat` | `Framework/Card/Runtime/Resources/TileStories/PanoramaUnlit.mat` | `CardPreviewStage.PanoramaMaterialResource` |
| `Framework/Runtime/Resources/TileStories/Card/{RimSweep,SectionGlass}.mat` | `Framework/Card/Runtime/Resources/TileStories/Card/...` | `CardLight.GlassMaterialPath`, `SweepMaterialPath` |
| `Apps/LivingRoom/Resources/LivingRoom/**`, `Apps/LivingRoom/MarkerAssets/Resources/MarkerSymbols/**` | stay | `LivingRoomCardTexts.TableResourcePath`, `MarkerSymbols/...` (`WallSession`, `MarkerGalleryTests`, `MarkerIconLibraryRuntimeTests`) |

- Two folders hold `Resources/TileStories/` after M0b: Services and Card. Unity merges every `Resources/` folder, and no file name
  repeats between them, so nothing shadows anything.
- The 18 `Resources.Load` call sites were read (grep `Resources.Load` under `Framework/` and `Apps/`). None builds a path from a
  folder name that moves.
- `CardMediaLibraryGenerator.RootFolder` (`FrameworkPaths.FrameworkResources`) writes the stock media and the library: the table's
  new value (section 2) points it at the Services copy.

## 2. The path tables

`FrameworkPaths` moves to `Framework/Services/Runtime/Paths/FrameworkPaths.cs`, `EditorPaths` to `Framework/PoiEditor/Editor/EditorPaths.cs`
and `TestPaths` to `Framework/TestKit/PlayMode/TestPaths.cs`. Their namespaces and names stay the same.

### 2.1 `FrameworkPaths`: every entry

Three folders no longer exist as one folder: `Runtime`, `Ui` and `Dev`. Their constants are **removed**, so every caller fails to compile
and is edited (2.4). None can pass vacuously on a missing folder.

| Entry | Today | After M0b |
|---|---|---|
| `Framework` | `Assets/Framework` | unchanged |
| `Runtime` | `Framework + "/Runtime"` | **removed** -> `RuntimeRoots` (new, below) |
| `Dev` | `Assets/Dev` | **removed** (the galleries move into each domain's `Dev/`) |
| `Apps`, `StreamingAssets` | | unchanged |
| new `ServicesRoot`, `WallRoot`, `FindRoot`, `CardRoot`, `AppShellRoot` | | `Framework + "/Services"`, `"/Wall"`, `"/Find"`, `"/Card"`, `"/AppShell"` |
| new `WallDev`, `CardDev` | | `WallRoot + "/Dev"`, `CardRoot + "/Dev"` |
| new `RuntimeRoots` (`static readonly string[]`) | | `{ ServicesRoot + "/LookKit", ServicesRoot + "/Runtime", WallRoot + "/Runtime", FindRoot + "/Runtime", CardRoot + "/Runtime", AppShellRoot + "/Runtime", DevTools, WallDev, FindRoot + "/Dev", CardDev }`: exactly the 418 files today's `Framework/Runtime/` holds (verified, none missing, none extra) |
| `Blocks` | `Runtime + "/Blocks"` | `CardRoot + "/Runtime/Blocks"` (only a prefix today) |
| `BlocksAr` | `Blocks + "/Ar"` | `CardRoot + "/Runtime/ArPlacement"` |
| `BlocksPreview` | `Blocks + "/Preview"` | `CardRoot + "/Runtime/Preview"` |
| `BlocksState` | `Blocks + "/State"` | `ServicesRoot + "/Runtime/Saves"` (the two files `VisitorStateIsolationTests` allow-lists live there) |
| `DevTools` | `Runtime + "/DevTools"` | `Framework + "/DevTools"` |
| `FrameworkResources` | `Runtime + "/Resources/TileStories"` | `ServicesRoot + "/Runtime/Resources/TileStories"` |
| `Ui` | `Runtime + "/UI"` | **removed** (`UiRenderTargetGuardTests` gets roots, 2.4) |
| `UiBlocks` | `Ui + "/Blocks"` | `CardRoot + "/Runtime/Blocks"` |
| `UiComponents` | `Ui + "/Components"` | `CardRoot + "/Runtime/Elements"` |
| `UiShared` | `Ui + "/Shared"` | `ServicesRoot + "/Runtime/Ui/Shared"` |
| `LookKit` | `Ui + "/LookKit"` | `ServicesRoot + "/LookKit"` |
| `Theme` | `Ui + "/Theme"` | `ServicesRoot + "/Runtime/Ui/Theme"` (`ThemeGenerated`, `ThemeFonts` follow) |
| `Cards` | `Ui + "/Screen/Cards"` | `CardRoot + "/Runtime/Sheet/Screen"` |
| new `CardNavigation` | | `CardRoot + "/Runtime/Navigation/Screen"` (`Navigation.uss` was inside `Cards/` before) |
| new `CardViewFolders` (`static readonly string[]`) | | `{ Cards, CardNavigation, CardRoot + "/Runtime/Audio/Screen", CardRoot + "/Runtime/Video/Screen", BlocksAr, CardRoot + "/Runtime/Rules/ArPlacement", BlocksPreview, CardRoot + "/Runtime/Rules/Preview", UiComponents }` plus each family folder under `UiBlocks` (2.4) |
| `Search` | `Ui + "/Screen/Search"` | `FindRoot + "/Runtime/Screen/Search"` |
| `Zoom` | `Ui + "/Screen/Zoom"` | `WallRoot + "/Runtime/Zoom/Screen"` |
| `Markers` | `Ui + "/World/Markers"` | `WallRoot + "/Runtime/Markers/World"` |
| `ThemeDefaultAsset`, `ThemeDefaultUss`, `ThemeTss`, `PanelSettings`, `ComponentsUss`, `CardTokensUss`, `PoiCardUss`, `ZoomControlUxml`, `ZoomControlUss`, `MarkerPrefab`, `ClusterPrefab`, `MarkerIconLibrary`, `MarkerFontLibrary`, `MarkerSymbolCircle`, `MarkerFontOswaldBold`, `MarkerFontRobotoBold` | built on the folders | unchanged formulas: each file moved with its folder (verified in `move_map.csv`) |
| `CardStrings` | `Cards + "/CardStrings.asset"` | `ServicesRoot + "/Runtime/Words/CardStrings.asset"` |
| `GalleryVideo` | `DevTools + "/GalleryVideo"` | `CardDev + "/GalleryVideo"` |
| `CardGalleryScene` | `Dev + "/CardGallery/CardGalleryScene.unity"` | `CardDev + "/CardGallery/CardGalleryScene.unity"` |
| `CardNavGalleryScene` | `Dev + "/CardNavGallery/..."` | `CardDev + "/CardNavGallery/CardNavGalleryScene.unity"` |
| `GalleryBackdrop` | `Dev + "/MarkerGallery/Backdrops/backdrop.png"` | `WallDev + "/MarkerGallery/Backdrops/backdrop.png"` |

The constant names (`Blocks*`, `Ui*`, `Cards`) keep today's words, so their ~150 callers do not change. Renaming them is part of
M0c's renames.

### 2.2 `EditorPaths`

| Entry | Today | After M0b |
|---|---|---|
| `Root` | `Framework + "/Editor"` | `Framework + "/PoiEditor/Editor"` (the Editor assembly's home; `POIEditorAddPoiTests` checks the icons sit under it, and they do) |
| new `EditorRoots` (`static readonly string[]`) | | `{ Root, Framework + "/Services/Editor", Framework + "/Wall/Editor", Framework + "/Card/Editor", Framework + "/AppShell/Editor" }`: exactly today's 124 Editor files |
| `PoiEditor` | `Root + "/POIEditor"` | `Root` |
| `PoiEditorGlobalScene` | `PoiEditor + "/GlobalScene"` | `PoiEditor + "/MarkerConfig"` |
| `PoiEditorPopups` | `PoiEditor + "/Shared/Popups"` | `PoiEditor + "/Popups"` |
| `InfoIcon`, `SelectIcon`, `DetailsIcon` | `PoiEditor + "/Shared/Icons/..."` | `PoiEditor + "/Kit/Icons/..."` |
| `EditIcon`, `FocusIcon`, `AddIcon` | `PoiEditor + "/SpecificMarker/Icons/..."` | `PoiEditor + "/Places/Icons/..."` |
| `DefaultWall*` | | unchanged |

### 2.3 `TestPaths`

| Entry | Today | After M0b |
|---|---|---|
| `Tests`, `TestsEditor`, `TestsRuntime` | `Framework/Tests`, `/Editor`, `/Runtime` | **removed** (the tests are spread by domain) |
| `TestsLive` | `TestsEditor + "/Live"` | `Framework + "/Card/Tests/Live"` (the Live asmdef stays with its five fixtures, so `PlayModeEntryRuleTests` needs only this value) |
| new `TestKitEditMode`, `TestKitPlayMode` | | `Framework + "/TestKit/EditMode"`, `"/TestKit/PlayMode"` |
| new `ServicesTestsEditMode`, `CardTestsEditMode`, `PoiEditorTestsEditMode` | | `Framework + "/Services/Tests/EditMode"`, `"/Card/Tests/EditMode"`, `"/PoiEditor/Tests/EditMode"` |
| `Wall*` (the LivingRoom) | | unchanged |

### 2.4 Callers that need an edit (paths only; no rule changes)

These are the only C# edits M0b makes besides the tables. Each one keeps its guard's set of scanned files or its result as today.
Three guards were emulated on the new layout (their regexes ported to Python): `UiRenderTargetGuardTests`, `CardViewSourceRulesTests`
and the file sets of `StaticStateGuardTests` / `ThemeTokenGuardTests` / `LivingRoomSceneWiringTests`.

| File (new place) | Today | Edit |
|---|---|---|
| `TestKit/EditMode/UiRenderTargetGuardTests.cs` | scans `UiRoot/{Blocks,Components,Screen,World}` | Scan groups instead of one root: any-panel = `UiBlocks`, `UiComponents`; UI Toolkit = every `Framework/*/Runtime/**/Screen/` folder; world = every `Framework/*/Runtime/**/World/` folder; relative paths from `Framework/`. Allow-list key becomes `"Card/Runtime/Blocks/Navigation/NavContentsBlockView.cs | sheet-type"`. `TheScan_ReadsTheRealFolders`: (any-panel, 60, `Card/Runtime/Blocks/About/HeaderBlockView.cs`), (screen, 60, `Card/Runtime/Sheet/Screen/PoiCardSheetView.cs`), (world, 15, `Wall/Runtime/Markers/World/MarkerView.cs`); the "Components/ exists" line checks `UiComponents`. The planted test keeps its own throwaway root. **Emulated:** the same one violation, counts 88 / 70 / 17 (today 61 / 85 / 25). 23 non-view files leave the scan (rules, query state, Selection, the key libraries); 27 kind files join the any-panel scan, all clean. |
| `Card/Tests/EditMode/CardViewSourceRulesTests.cs` | `ScannedFolders = { Cards, UiBlocks, BlocksPreview, BlocksAr }` | `FrameworkPaths.CardViewFolders.Concat(Directory.GetDirectories(FrameworkPaths.UiBlocks))`. Scanning `UiBlocks` whole would add `BlockFieldReader.cs` (it calls `ColorUtility.`, a red); the family folders do not. **Emulated:** 154 files (today 118), 0 hits, every "not vacuous" name still found. `ComposedBlockView.cs` moves to `Elements/`, which is now scanned. |
| `TestKit/EditMode/StaticStateGuardTests.cs` | `new[] { FrameworkPaths.Runtime }` | `FrameworkPaths.RuntimeRoots` (+ the walls' `Scripts/`); fix the message. Same 418 files. |
| `TestKit/EditMode/VisitorStateIsolationTests.cs` | `StartsWith(FrameworkPaths.Runtime + "/")`; `TestPaths.TestsEditor + "/Blocks/CardLocalStateTests.cs"`, `"/VisitorStateIsolationTests.cs"` | `FrameworkPaths.RuntimeRoots.Any(r => s.Path.StartsWith(r + "/"))`; `TestPaths.CardTestsEditMode + "/CardLocalStateTests.cs"`, `TestPaths.TestKitEditMode + "/VisitorStateIsolationTests.cs"`. The planted sample paths are made-up data: unchanged. |
| `Services/Tests/EditMode/CardStringsTests.cs:153` | `AssertEveryKeyReadInSourceIsListed(FrameworkPaths.Runtime, ...)` | one call per `RuntimeRoots` entry (each call checks a subset, so the union is today's check) |
| `Apps/LivingRoom/Tests/EditMode/LivingRoomBlocksTests.cs:142` | `new[] { FrameworkPaths.Runtime, EditorPaths.Root }` | `FrameworkPaths.RuntimeRoots.Concat(EditorPaths.EditorRoots)` |
| `PoiEditor/Tests/EditMode/EditorDecisionTests.cs:111, 117` | scans `EditorPaths.Root`; `EndsWith("Shared/Popups/EditorDecision.cs")` | scan every `EditorRoots` entry; `EndsWith("/Popups/EditorDecision.cs")` (a literal M0 missed: without it the dialog's own file turns red) |
| `Card/Tests/EditMode/CardContextBuilderTests.cs:124` | `FrameworkPaths.DevTools + "/CardGalleryHarness.cs"` | `FrameworkPaths.CardDev + "/CardGalleryHarness.cs"` |
| `Services/Tests/EditMode/ThemeTokenGuardTests.cs:26` | "card" = `Cards` + `UiBlocks` + `Apps` (*.uss, recursive) | add `CardNavigation`. Verified: the same 13 card sheets as today. |
| `Wall/Tests/EditMode/LivingRoomSceneWiringTests.cs:104` | `{ cards, blocks, components }` | add `FrameworkPaths.CardNavigation`. Verified: the same sheets. |
| `PoiEditor/Tests/EditMode/POIEditorTableLayoutTests.cs`, `POIEditorVisualHierarchyTests.cs`, `POIEditorWindowChromeTests.cs` | `ReadSource(@"Framework\Editor\POIEditor\GlobalScene\...")` and so on (41 literals M0 missed: backslash paths) | replace `Framework\Editor\POIEditor\` with `Framework\PoiEditor\Editor\`, then `\GlobalScene\` with `\MarkerConfig\`, `\SpecificMarker\` with `\Places\`, `\Shared\` with `\Kit\` (better: build them from `EditorPaths`) |
| `Services/Tests/EditMode/ShippedTextGlyphTests.cs:123-124` | `url("/Assets/Framework/Runtime/UI/Theme/Fonts/...")` | `url("/Assets/Framework/Services/Runtime/Ui/Theme/Fonts/...")` (better: `FrameworkPaths.ThemeFonts`) |
| `PoiEditor/Tests/EditMode/MarkerSymbolTexturePostprocessorTests.cs:22, 92` | `TestPaths.TestsEditor + "/MarkerAssets"`, `+ "/postprocessor_out_of_scope.png"` | `TestPaths.PoiEditorTestsEditMode + ...` (the scratch folder keeps `/MarkerAssets/` in its path, so the postprocessor still fires) |
| `Services/Tests/EditMode/UssVariableChainTests.cs:18` | `TestPaths.TestsEditor + "/UssVariableChain/"` | `TestPaths.ServicesTestsEditMode + "/UssVariableChain/"` (its two fixture sheets move there) |
| messages only (no effect on results) | `ClusterPrefabTests:102`, `PanelSettingsTests:20`, `POIEditorAddPoiTests:110` | update the quoted paths when convenient |

No other caller needs more than the table's new value. The callers of `EditorPaths.PoiEditor` (`DomainTestFoldoutTests`,
`POIEditorPopupEditTests`), of `PoiEditorGlobalScene` (`HierarchyPriorityAndPickerTests`, `LodZoomEditorTabTests`), of
`PoiEditorPopups` (`EditorPopupTests`), of `LookKit` (`LookKitRulesTests`), of `ThemeGenerated`, `ThemeFonts` and `FrameworkResources`
(generators, `ThemeTokenGuardTests`) and of `TestsLive` (`PlayModeEntryRuleTests`) keep the same files.

The tab names `"GlobalScene"` and `"SpecificMarker"` in tests are values of the window's `TabSelection` enum, not folders: unchanged.

## 3. USS `url("/Assets/...")` and other asset-to-asset paths

`move.py` rewrites these in phase 1 (they are paths, not code; Unity does not rewrite a USS url on a move). The dry run lists all six:

| Sheet (new place) | Old path | New path |
|---|---|---|
| `Card/Runtime/Elements/Components.uss:608` | `/Assets/Framework/Runtime/UI/Blocks/Media/hero_scrim.png` | `/Assets/Framework/Card/Runtime/Blocks/Media/hero_scrim.png` |
| `Services/Runtime/Ui/Theme/Generated/Theme.default.uss:545-548` (4 urls) | `/Assets/Framework/Runtime/UI/Theme/Fonts/{AtkinsonHyperlegibleNext,Fraunces}/... UITK[ Halo].asset` | `/Assets/Framework/Services/Runtime/Ui/Theme/Fonts/...` |
| `Theme.default.uss:1` (the GENERATED header) | `Assets/Framework/Runtime/Resources/TileStories/Themes/Theme.default.asset` | `Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset` |

- `ThemeUssGenerator` writes these same strings from `AssetDatabase.GetAssetPath`, so after the rewrite `ThemeUssStaleTests` sees a sheet
  identical to what the generator would write. Regenerating it from the Theme asset's inspector gives the same file.
- The relative references need nothing: `ZoomControlView.uxml` -> `ZoomControlView.uss` (same folder), and `TileStoriesTheme.tss` ->
- **Correction after M0b:** a relative reference that crosses folders breaks when its sheet moves: `Card/Runtime/Blocks/About/About.uss` loaded the five marker rings through `../../World/Markers/Rings/`, which 9 PlayMode tests caught (fixed with absolute `/Assets/...` paths). After any move, search every `.uss` / `.uxml` / `.tss` for `url("../` and read the import logs for "Invalid asset path" before the gates.
  `Generated/Theme.default.uss` (the Theme folder moves whole).
- `PanelSettings.asset`, the materials, the font assets and `RimSweep` / `SectionGlass.shadergraph` reference their assets by GUID.

## 4. Scenes, prefabs and assets: all by GUID

- **No `.unity`, `.prefab`, `.asset` or `.shadergraph` under `Framework/`, `Dev/` or `Apps/LivingRoom/` contains an `Assets/` path**
  (grep). Every script and asset reference is a GUID, and the GUIDs move with the `.meta` files.
- `ProjectSettings/EditorBuildSettings.asset` lists `Assets/Scenes/SampleScene.unity` (off) and `Assets/Apps/LivingRoom/LivingRoomScene.unity`:
  neither moves. The five gallery scenes are not in the build list.
- **Which scripts each scene holds, and in which assembly after phase 2** (from the GUIDs in the files):
  - `LivingRoomScene.unity`: 8 scripts, none in `TileStories.DevTools`. Its `MockLocalizationProvider` is the reason that file is held in the
    runtime assembly (section 6). Without the hold, a release build (no `DEVELOPMENT_BUILD`) would lose the component: a behaviour change.
  - The gallery scenes hold `CardGalleryHarness`, `CardNavGalleryHarness`, `ClusterGalleryHarness`, `MarkerGalleryHarness`,
    `OrientationGalleryHarness`: all in `TileStories.DevTools` after phase 2. That is fine, since they are never built.
  - `POI_Marker.prefab` (9 scripts), `POI_Cluster.prefab` (3) and the key-library, theme, strings and media-library assets: all
    `TileStories` or `TileStories.Services` scripts, every one compiled in every build.
- There are 0 `[SerializeReference]` uses and no `Type.GetType` of the project's own types (the only `Type.GetType` is
  `UnityEditor.GameView`). A script changing assembly keeps its GUID, so nothing serialized breaks.

## 5. The asmdef and `.asmref` files

### 5.1 Phase 1 (moves): 28 `.asmref` files, no assembly change

Unity puts a file in the assembly of the nearest asmdef or `.asmref` above it. Today four asmdef roots hold everything
(`Framework/Runtime`, `Framework/Editor`, `Framework/Tests/Editor` (+ `Live`), `Framework/Tests/Runtime`). After the move those trees are
gone, so each new folder that leaves an asmdef's tree joins **its assembly of today** through an `.asmref`. These are not new assemblies:
without them the moved files would fall into `Assembly-CSharp` and nothing would compile.

| Folder | Joins | Phase 2 |
|---|---|---|
| `Services/Runtime` | `TileStories` | replaced by the `TileStories.Services` asmdef |
| `Services/Runtime/Ui`, `Services/Runtime/Words` | `TileStories` | stay (Ui is M0c's `Services.Ui`; Words: section 6) |
| `Find/Runtime`, `Card/Runtime`, `AppShell/Runtime` | `TileStories` | stay (their asmdefs are M0c's) |
| `DevTools` | `TileStories` | replaced by the `TileStories.DevTools` asmdef |
| `Wall/Dev`, `Find/Dev`, `Card/Dev` | `TileStories` | retargeted to `TileStories.DevTools` |
| `DevTools/NamedByRuntime`, `Wall/Dev/NamedByRuntime`, `Find/Dev/NamedByRuntime`, `Card/Dev/NamedByRuntime` | `TileStories` | stay (section 6) |
| `Services/Editor`, `Wall/Editor`, `Card/Editor`, `AppShell/Editor` | `TileStories.Editor` | stay |
| `{Services,Wall,Find,Card,PoiEditor,AppShell}/Tests/EditMode` | `TileStories.Editor.Tests` | stay |
| `{Services,Wall,Find,Card}/Tests/PlayMode` | `TileStories.Tests.Runtime` | stay |

The existing asmdefs move with their folders and keep their GUIDs: `TileStories` -> `Wall/Runtime/`, `TileStories.LookKit` ->
`Services/LookKit/`, `TileStories.Editor` -> `PoiEditor/Editor/`, `TileStories.Editor.Tests` -> `TestKit/EditMode/`,
`TileStories.Tests.Runtime` -> `TestKit/PlayMode/`, `TileStories.Editor.Tests.Live` -> `Card/Tests/Live/`. Each `.asmref` names its
assembly by GUID, so M0c can rename `TileStories` to `TileStories.Wall` without touching them. The runtime's `AssemblyInfo.cs`
(`InternalsVisibleTo` x3) travels with its asmdef.

### 5.2 Phase 2: the two new asmdefs (the only new assemblies)

- **`Services/Runtime/TileStories.Services.asmdef`**: `references: []`. Its 24 files use only `UnityEngine`. Its GUID is
  `3f24dde17f4a2f3ae723341928fca91d` (stable: md5 of its path).
  - It holds Audio (7), Media (6, with `MediaPathRule`), Saves (4), Metrics (2), Logging (`DevLog`), Speech (`ITranscriber`,
    `VoiceStateMachine`), Web (`UrlOpener`) and Paths (`FrameworkPaths`).
  - The scan's only flag, `FrameworkPaths -> CardStrings`, is a false positive: it is the constant's own name.
- **`DevTools/TileStories.DevTools.asmdef`**: `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]`, `autoReferenced: false`.
  - `references`: `GUID:9684a9ac...` (TileStories), `TileStories.Services`, `TileStories.LookKit`, `Unity.InputSystem`, `Immersal.Core`,
    `Unity.TextMeshPro`. These are the runtime's own references plus the two it builds on.
  - It holds 28 files, none named by the runtime or a built scene:
    - the five gallery harnesses with their definitions (`Card`, `CardNav`, `Cluster`, `Marker`, `Orientation`, plus
      `DisplacementGalleryDefinitions`);
    - `CardGalleryMedia`;
    - the four `Manual*` doubles;
    - `SearchDemoCheck`.
  - Its GUID is `56d57c1c461d4ef14ae9f01a9a5cefca`.
- **`DevTools/AssemblyInfo.cs`** (new, 3 lines): `InternalsVisibleTo` the three test assemblies. `OrientationGalleryTests` calls the internal
  `OrientationGalleryHarness.SpawnEntry`, which compiles today because the runtime grants the tests. No Services member is internal, so
  Services needs no grant.
- **References added to existing asmdefs** (only what the scan shows used, plus DevTools / Services on the test assemblies):

  | asmdef (new place) | + references |
  |---|---|
  | `Wall/Runtime/TileStories.asmdef` | `TileStories.Services` |
  | `PoiEditor/Editor/TileStories.Editor.asmdef` | `TileStories.Services`, `TileStories.DevTools` |
  | `TestKit/EditMode/TileStories.Editor.Tests.asmdef`, `TestKit/PlayMode/TileStories.Tests.asmdef`, `Card/Tests/Live/TileStories.Editor.Tests.Live.asmdef` | `TileStories.Services`, `TileStories.DevTools` |
  | `Apps/LivingRoom/Tests/EditMode/TileStories.LivingRoom.Editor.Tests.asmdef` | `TileStories.Services` (`LivingRoomBlocksTests` reads `FrameworkPaths`) |
  | `Apps/LivingRoom/Tests/PlayMode/TileStories.LivingRoom.Tests.asmdef` | `TileStories.Services`, `TileStories.DevTools` |
  | `Apps/LivingRoom/Scripts/TileStories.LivingRoom.asmdef` | none (it names only `TileStories` types; the words stay there) |

- **The assembly check on the new layout is clean.** The scan's reference graph shows no file referencing a type in an assembly its asmdef
  cannot see, and no partial class spanning two assemblies.
  - File counts per assembly after phase 2: `TileStories` 358, `TileStories.Services` 24, `TileStories.DevTools` 28,
    `TileStories.LookKit` 8, `TileStories.Editor` 124, `TileStories.Editor.Tests` 220, `TileStories.Editor.Tests.Live` 5,
    `TileStories.Tests.Runtime` 114, LivingRoom 6 + 1 + 3.

### 5.3 What is not added in M0b

- `TileStories.Services.Ui`, `TileStories.Data`, `TileStories.Wall`, `TileStories.Find`, `TileStories.Card` and the `AssemblyLevelTests`
  guard are M0c's.
- The per-domain Editor and test assemblies come after M1.

### 5.4 If phase 2 shows a compile error the scan missed

Do not fix code. Move the file that names the other side into its domain's `NamedByRuntime/` (for a runtime -> DevTools reference) or
give its folder an `.asmref` to `TileStories` (for a Services -> runtime reference). Add it to section 6's list. M0c cuts it.

## 6. The cross-owner code edges M0b does not cut (allow-listed)

All of these stay inside the `TileStories` assembly, so they compile as today. M0c cuts them (verdict section 8 step 2). The verdict's
`upward_out.txt` (`scratchpad\uplan\verdict\`) was re-run with top-level types only, on the new places. Its noisy names (`Action`, `Stop`,
`Repeat`: nested types) drop out, and the 21 `UI/Components` edges disappear by placement (they are now `Card/Runtime/Elements`).

**Held in the runtime assembly through `NamedByRuntime/` (19 files):**

| Named by | Held files (new place) |
|---|---|
| `Wall/Runtime/Session/WallSession.cs` (the demo spawners) | `Wall/Dev/NamedByRuntime/`: `DemoFieldSpawner`, `DemoFieldStage`, `DisplacementDemoSpawner`, `EffectsPreviewFocus`, `EffectsPreviewSpawner`, `OutlinePreviewFocus`, `OutlinePreviewSpawner`; `Find/Dev/NamedByRuntime/`: `SearchDemoLayout`, `SearchDemoSpawner` |
| those held files themselves | `Wall/Dev/NamedByRuntime/`: `DemoFieldLayout`, `DisplacementDemoLayout`; `DevTools/NamedByRuntime/`: `DevCameraInput`, `DevPreviewCameraDolly`, `DevPreviewGridLayout` |
| `Find/Runtime/Screen/Search/TranscriberFactory.cs`, `AppShell/Runtime/StaticState.cs` | `Find/Dev/NamedByRuntime/DebugTranscriber` |
| `Card/Runtime/Sheet/Screen/PoiCardHost.cs` | `Card/Dev/NamedByRuntime/`: `CardDemoOpener`, `CardDemoRule` |
| `Apps/LivingRoom/LivingRoomScene.unity` (the build scene holds the component) | `Wall/Dev/NamedByRuntime/MockLocalizationProvider` and the `EditorCameraLook` it calls |

**Held through the `Services/Runtime/Words/` `.asmref`:** `CardStrings`, `CardStringSources` and `CardStringTable` name
`CardStringEntry` / `LocalizedEntry`, which are declared inside `Card/Runtime/Data/CardConfigData.cs`. `GlossaryMarkup` names
`CardGlossary`, which stays in `Card/Runtime/Blocks/` because it reads `BlockFieldReader` and `GlossaryEntry`.

**Upward edges between runtime domains (same assembly; listed so M0c starts from them):**

| From | To | Files |
|---|---|---|
| Services (Words) | Card | the four above |
| Wall | Card | `Wall/Runtime/Data/WallConfigData.cs` -> `POICardData`, `CardSettings`, `BlockInstanceData`, `LocalizedEntry` (data to data: the M0c Data assembly); `Wall/Runtime/Session/WallSession.cs` -> `CardSettings`, `POICardData`; `Wall/Runtime/Tracking/WallArSurface.cs` -> `IArWall` (declared in `Card/Runtime/ArPlacement/ICardArPlacement.cs`; verdict: `IArWall` goes to Wall) |
| Wall | Find | `WallConfigData.cs` -> `SelectFilterSearchSettings`, `SynonymGroup`; `WallSession.cs` -> `POISearchIndex`, `SelectFilterSearchSettings`, `SynonymGroup` (verdict: the index goes to Find's host); `Selection/SelectionHighlightController.cs`, `Selection/ZoomOnSelectController.cs` -> `SelectFilterSearchOptions`, `ZoomOnSelectSettings` (records in `SelectFilterSearchSettings.cs`) |
| Wall, Find, Card | Dev | the `NamedByRuntime` rows above |

**Of the verdict's 7 records**, three were their own files and move into `Data/` now: `SynonymGroup` (Find), `MarkerEffectFlags`
(Wall) and `ElementOptions` (Card). The other four are declared inside other files, so moving them is a cut, not a move, and waits for
M0c: `LocatePin` is a Painter2D view file and stays in `Card/Runtime/Navigation/Screen`; `SearchMatchMode`, `SearchOptions` and
`SearchPrefixScope` live in `POISearchIndex.cs`.

## 7. Other things checked

- **Test names and assemblies unchanged.** No namespace or class changes, and every test file keeps its file name. The four test
  assembly names, the `InternalsVisibleTo` strings, `RedesignQuarantine`'s full names, `FixtureTimesTests`' sample names and
  `TextChecks`' `type.Namespace != "TileStories"` all hold.
- **`AssemblyInfo.cs` of the Editor** moves with its asmdef to `PoiEditor/Editor/`.
- **`MarkerSymbolTexturePostprocessor`** acts on paths containing `/MarkerAssets/` or `/Icons/`. Every icon folder after the move still has
  `/Icons/` in its path (`Kit/Icons`, `Places/Icons`, `Markers/World/Icons`), and no new folder gains either word by accident.
- **`PlayModeEntryRuleTests`** scans every `Assets/**/*.cs` for `new EnterPlayMode` outside `TestsLive`. The Live fixtures and the Live
  asmdef stay together in `Card/Tests/Live`.
- **No file is renamed**: `move.py` checks that each move keeps its file name.
- **No target exists today**, every source has a tracked `.meta`, and no two rows share a target (all checked by `gen.py` and again by
  `move.py`).
- **Folder retirement.** After the moves `Framework/Runtime`, `Framework/Editor`, `Framework/Tests` and `Assets/Dev` hold no file.
  Phase 1 removes those 114 folders and their `.meta` files (`--keep-empty` skips this). They include the empty scaffolds the verdict
  retires (`Runtime/{AI,Circuits,Telemetry}`, `UI/World/GuideCharacter`, `UI/Screen/{Onboarding,Scanning,Sharing,Gamification,Circuits}`,
  `Editor/{Baker,Dev,Validation,Wizard}`, `Tests/EditMode`, `Tests/Editor/MarkerAssets`, `Dev/PoiEditorLayout`). `Assets/Resources`
  (empty) is outside this map and is left for step 5's renames block.
