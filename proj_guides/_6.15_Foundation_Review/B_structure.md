# 6.15 · Foundation review B: structure

- Scope: read-only review of `TileStories/Assets/Framework` + `Apps` as of 2026-12-01 (branch `unity/m2-services`). No test run, no Unity.
- Question: is each of the 14 coming domains cheap and uniform to add?
- Verdict: **layers and guards are sound; the Editor and the data path are not yet a pattern.** Runtime arrows are clean (0 violations, empty allow-list). The cost sits in 5 central files + 1 god class every domain must edit, and in a second, incomplete data path (WallTime) that the next domains would copy.
- Paths below are relative to `TileStories/Assets/Framework/` unless they start with `Apps/` or `proj_guides/`.
- Block labels: **M2** = before the next block's builder starts; **later** = with the block named.

## 1. Assemblies: the real graph

```
L0  LookKit            -> (nothing)
L1  Services           -> (nothing)
L2  Services.Ui        -> Services, LookKit, TMP
L3  Data               -> Services               (fed by 6 Data/ folders through .asmref)
L4  Wall               -> Data, Services, Services.Ui, InputSystem, Immersal, TMP
L5  WallTime           -> Wall, Data, Services, Services.Ui
L7  Find               -> Wall, Data, Services, Services.Ui
L8  Card               -> Find, WallTime, Wall, Data, Services, Services.Ui, LookKit, InputSystem
L9  Guide              -> Wall, Data, Services, Services.Ui, Addressables
L15 AppShell           -> Card, Guide, Find, WallTime, Wall, Data, Services.Ui, Services, LookKit, NiceVibrations, ARFoundation
above: DevTools, Editor, Editor.Tests, Editor.Tests.Live, Tests.Runtime -> every runtime assembly
Apps: LivingRoom -> Card, Data, Services
```

- No cycle, no upward arrow, no Framework → wall arrow. `AssemblyLevelTests` reads the real asmdefs and has a planted-violation test. Good.
- Namespaces match the domain everywhere (`TileStories.<Domain>`; `Data/` = `TileStories.Data`). Good.
- AppShell (15 files, 1 178 lines) is thin; it names domains in exactly 3 places: `AppActions.cs:23`, `StaticState.cs:37-55`, `AppDesignHost.cs`. Good shape, see S3/S4 for the cost.

**Smells**
- **A1. Services is not domain-free in names or paths.** `Services/Runtime/Paths/FrameworkPaths.cs:16-80` names Card, Find, Wall, WallTime, Guide folders and assets; `Metrics/ICardEvents.cs` (`CardEvent`, `PoiId`, `BlockKey`), `Saves/ICardStateStore.cs` (the whole app's key-value store, card-named), `Words/CardStrings*.cs`, `Media/CardMediaLibrary*.cs`. Compiles clean (no reference), but the 5th domain will either reuse card-named ports or add parallel ones.
- **A2. One Editor assembly, one EditMode test assembly, one PlayMode test assembly for all domains.** Every domain edits 5 asmdefs by hand (`AppShell`, `DevTools`, `Editor`, `Editor.Tests`, `Tests.Runtime`), plus `Editor.Tests.Live` and the LivingRoom test asmdefs when needed. Today `Editor.Tests.Live` and both LivingRoom test asmdefs already lack WallTime and Guide: no guard says whether that is meant.
- **A3. Test namespaces are flat** (`TileStories.Editor.Tests` × 218 files, `TileStories.Tests` × 179); categories are only `Core`, `CardSmoke`, `PlayerLoop`. The "feature tier = the domain's own tests" (`_6.0` §6) has no handle but hand-listed class names.
- **A4. Data is one flat assembly**: any domain reads any other domain's records through `WallSession.Config` (`WallConfigData.cs:147-155` holds `card_settings`, `guide`, `app_design`). The level table does not cover data reads. Accepted by design; say it in the rule so a builder does not think levels protect data.

## 2. The patterns a new domain must follow

| Pattern | State today | Example to copy | Where the 5th domain hurts |
|---|---|---|---|
| Runtime host | **one pattern** | `Find/Runtime/Query/FindHost.cs:38-46` (`Of(session)` + `Bind`) | nothing; `CardHost.Of` skips `Bind` (minor) |
| Rules vs views | **one pattern**, guarded | `Card/Runtime/Rules/Sheet/SheetStopRule.cs` | guard is by file suffix only (G3) |
| Data records | **two competing** | (a) field on `WallConfigData` + key in `WallDataFileMap`; (b) own record + own loader (`WallTimeHost.cs:54-71`) | S1 |
| Registries | **five idioms** | see S5 | S5 |
| Editor drawers | **one pattern, wrong owner** | `WallTime/Editor/POIEditorToolWindow.WallTime.cs` | S2 |
| Live push | **one pattern, central list** | `LivePlayModeDesignApplier.cs` | S4 |
| Theme / tokens | **one pattern**, guarded | `ThemeController.Apply(root)` + `ThemeResolver` | global static, one theme key (W3) |
| Motion / cues | **one pattern** | `UiCueService.Play`, `UiMotion` | static service; fine |
| Static state | **one pattern**, guarded | `StaticState.Entries` | central list + scan roots by hand (S4) |
| Paths | **one pattern** | `FrameworkPaths` | central file in Services (A1) |
| Dev hooks | **one pattern** | `DevTools/DevHooks.cs` | fine (2 lines per domain) |

## 3. Findings, severity-ranked

### Must fix before the next domain block (M2)

- **S1. A new document family has no end-to-end pattern; WallTime shows the gap.**
  - Evidence: `time.json` is outside `WallDataFileMap.NodeFiles` (`Wall/Runtime/WallData/WallDataFileMap.cs:49-67`); skipped by name in `WallDataSource.cs:59`, `PoiEditor/Editor/Documents/WallDataStore.cs:55`, `Validation/WallDataValidator.cs:42` (`OtherOwnersFiles = { "time.json" }`); own loader `WallTimeHost.cs:54-71`; own bake `WallTime/Editor/WallTimeBakeStep.cs`; Editor part read-only (`POIEditorToolWindow.WallTime.cs:33`), so no undo, no live push, no migration, no validator through the shared path.
  - Cost: `_6.0` §3 plans ~12 node files + 6 item folders (`stories/`, `routes/`, `games/`, `moments/`, `zones/`, `media/`). Each either grows the `WallConfigData` god record (898 lines, `Wall/Runtime/Data/WallConfigData.cs`) or copies WallTime's half path and adds another line to three skip lists.
  - Smallest fix: one `WallDocumentFamily` descriptor (file or folder pattern, record type, version, validate, bake, live-push family) in a registry owned by Wall (`Wall/Runtime/WallData/`); the store, validator, baker, migrator and dispatcher iterate it. Move `time.json` onto it first as the proof. `WallConfigData` keeps its current families; new ones never join it.
  - Block: M2 (before M3's `wall-life.json` / zones).

- **S2. Every Editor drawer must be an instance method of `POIEditorToolWindow`.**
  - Evidence: `PoiEditor/Editor/Shell/EditorPartRegistry.cs:40` refuses any other class. Result today: 61 partial files, 14 259 lines, 415 uses of `_config`, per-drawer foldout fields serialized on the window (`POIEditorToolWindow.WallTime.cs:18-22`). 12 of the 35 `[EditorPart]` drawers live outside `PoiEditor/` (Services 11, WallTime 1); Wall's, Find's and Card's (~12 000 lines: `PoiEditor/Editor/{MarkerConfig,DetailCard,Places}`) are still inside the "shell only" folder, against `10-structure` §1.2 and `_6.0` §7.
  - Cost: ~300 more parts are indexed for M2-M15 (`EditorIndex.json` block counts). All land as private members of one class: any drawer can touch any other's state; one compile unit; name collisions.
  - Smallest fix: let the registry also accept a static method `Draw(EditorPartContext ctx)` on any class of `TileStories.Editor` (context = documents, undo, kit rows, live push). New domains use only that form; the legacy partials stay and move later. No rewrite.
  - Block: M2. Moving the Wall/Card/Find partials to their domains' `Editor/`: later, with each domain's own block (pure moves).

- **S3. `EditorPartRegistry.BuiltNowBlock = "M1"` is one stale string.**
  - Evidence: `EditorPartRegistry.cs:17,62`. M2.0 is built (56 index entries, 11 drawers in `Services/Editor/Design`), yet a missing M2.0 drawer does not fail `EditorPartRegistryTests`. `_6.0` §4.4c and §7 call for a `BuiltBlocks` set; it does not exist in code.
  - Smallest fix: `BuiltBlocks = { "M1", "M2.0" }` (a set), `Required` reads it; each block's gate adds its id.
  - Block: M2 (one line + one test line).

- **S4. Central lists a new domain must remember, with no failure when it forgets.**
  - `FrameworkPaths.RuntimeRoots` (`FrameworkPaths.cs:28-32`, hand-listed): `StaticStateGuardTests` scans only these. A new domain not added = its mutable statics are unguarded, silently. (`RulePurityTests` discovers folders itself: the better model.)
  - `LivePlayModeConfigPush.cs:17-29`: 13 appliers `new`-ed by hand in PoiEditor.
  - `AppActions.Build` (`AppShell/Runtime/AppActions.cs:23`): one domain registered; a domain with actions and no line here just has no buttons.
  - `StaticState.Entries` (`AppShell/Runtime/StaticState.cs:37-55`): guarded, fine.
  - `AssemblyLevelTests.Levels`: guarded ("not in the level table"), fine.
  - `POIEditorToolWindow.Outline.cs:35-38` `ItemCountOf` switch: each list node adds a case inside the shell.
  - Smallest fix: (1) `RuntimeRoots` computed from `Directory.GetDirectories(Framework)` + `/Runtime` and `/Dev`, with a "≥ N roots" precondition; (2) appliers found by `TypeCache.GetTypesDerivedFrom<ILivePlayModeApplier>()`; (3) a guard: every runtime assembly holding a `*Actions.Register(ActionRegistry)` is called from `AppActions.Build`; (4) item counts through the part's drawer/context, not the shell.
  - Block: M2 for (1) and (3); (2) and (4) with S1/S2.

- **S5. Registries: five idioms, no stated default.**
  - (a) instance built by AppShell: `ActionRegistry` via `AppActions.Build`; (b) lazy static `.Shared` self-filled, allow-listed as un-reset: `BlockRegistry`, `ElementRegistry`, `NavElementRegistry`, `CardServices`, `CardStringSources` (`StaticStateGuardTests.cs:22-24`); (c) attribute + `TypeCache`: `EditorPartRegistry`; (d) hard-coded list: live-push appliers; (e) static factory delegate: `DevHooks`.
  - The plan's other registries (`ScreenRegistry`, `OverlayRegistry`, `SectionRegistry`, `CueRegistry`, `EffectKindRegistry`, `OfflineFormRegistry`, `LifeTemplateRegistry`, router port, `ItemListField`) do not exist yet: 8+ to be written, each free to pick an idiom.
  - Smallest fix: one rule line in `10-structure` §1.4: runtime registry = idiom (a) (instance, built at boot by AppShell from `<Domain>Registrations.Register(...)`, reset by `StaticState`); Editor discovery = idiom (c); `.Shared` only for wall-app extension points that already use it. No code moves.
  - Block: M2 (rule only).

### Should fix soon (with the block named)

- **W1. Per-wall config lives in process-global statics inside `Rules/`.** `Wall/Runtime/Rules/MarkerHierarchyResolver.cs:61-64`, `CategoryPalette.cs:46-47`, `BadgeCategoryPalette.cs:22`, `StatusRamp`, `MarkerOverlapResolver.cs:23`. "Pure" rules with state; two walls or a gallery beside a wall share it. Reset is covered (`StaticState`), so it is safe today. Fix: no new domain copies it (guard G3); move to a per-session object when M3 touches markers. Block: M3.
- **W2. `WallSession` is the Wall domain's god host** (612 lines, 10 `Apply*` live-edit methods, `Wall/Runtime/Session/WallSession.cs:216-470`). Fix: when M3 adds Wall Life / zones / pointers, each gets its own host (`FindHost` shape), not a new `Apply*` on the session. Block: M3.
- **W3. Theme is one global look.** `ThemeController` is static, loads only `DefaultThemeKey` from `Resources` (`ThemeController.cs:43-52,66`). Fine for one app = one wall; SharedPlay's big screen or a second look on screen at once needs `ApplyLook` (exists, non-following). Note only. Block: M8.
- **W4. Card-named ports in Services (A1).** Rename when the 2nd user arrives, not before: `ICardStateStore` → the visitor store (already used by search and cues through `DeviceStateStore`), `ICardEvents` → the metrics port (`_6.0` lists "metrics port" + consent in Services). Block: the block that adds the metrics port.
- **W5. `FrameworkPaths` holds each domain's paths.** Fix: keep roots in Services; a domain's own asset paths go to a `<Domain>Paths` in the domain when next touched. Also two `Components.uss` exist (`Card/Runtime/Elements/` and `Services/Runtime/Ui/Components/`); `FrameworkPaths.ComponentsUss:67` points at the card's. Rename one. Block: M2 card restyle.
- **W6. Feature-tier handle.** Add `[Category("<Domain>")]` at fixture level for new domains (or per-domain test namespaces). Block: step T / test-suite review.
- **W7. Hosts attach lazily (`Of(session)` → `AddComponent`)**: order is implicit, and `_6.0` plans "the rig prefab (one Host per domain)" in AppShell. Decide one before Guide/Stories hosts land; lazy `Of` is fine if the rule says so. Block: M2 (AppShell router work).

### Can wait
- `UiKitGuardTests` ratchet: 15 legacy files, 248 literals (103 in `CardTokens.uss`, 74 in `SearchUI.uss`); already planned for the M2 restyle.
- `RenderTargetGuardTests` sheet-type regex is a hand list of card types (`:23`); other domains' hosts are not covered. Extend when a 2nd domain owns `Blocks/`.
- `DevTools` asmdef references no `Wall` by name but `DevHooks.cs` uses `TileStories.Wall` (resolved through the GUID reference); cosmetic.

## 4. Size hot spots (15 largest C# files)

| # | Lines | File | Action |
|---|---|---|---|
| 1 | 3 261 | `Services/Tests/EditMode/LabThemeExpected.cs` | generated fixture; leave (could be a `.txt` asset: can wait) |
| 2 | 2 510 | `PoiEditor/Tests/EditMode/DetailCardEditorTabTests.cs` | 60 tests on one fixture; split by drawer when the card drawers move (S2) |
| 3 | 1 133 | `Wall/Runtime/Markers/LODController.cs` | 6 types in one file; split types out before M3 adds marker layers |
| 4 | 1 057 | `Card/Tests/PlayMode/PoiCardHeroSceneTests.cs` | leave |
| 5 | 985 | `Services/Tests/EditMode/LabThemeFixture.cs` | leave |
| 6 | 959 | `Card/Tests/PlayMode/PoiCardNavBarSceneTests.cs` | leave |
| 7 | 922 | `Wall/Tests/PlayMode/LODControllerEvaluateTests.cs` | follows #3 |
| 8 | 922 | `PoiEditor/Editor/Places/POIEditorToolWindow.SpecificMarker.cs` | **before M3**: every per-place domain (stories, routes, guide script) adds rows to a place; split into per-part drawers on the S2 context |
| 9 | 898 | `Wall/Runtime/Data/WallConfigData.cs` | **before M3**: one file per record group (markers, effects, demo switches); stop adding root fields (S1) |
| 10 | 890 | `Wall/Runtime/Rules/MarkerOverlapResolver.cs` | leave; drop the static (W1) |
| 11 | 858 | `Wall/Runtime/Markers/World/MarkerView.cs` | 47 fields; split only when M3 adds marker layers |
| 12 | 773 | `Wall/Tests/EditMode/LODControllerTests.cs` | leave |
| 13 | 756 | `Card/Tests/PlayMode/PoiCardSectionsSceneTests.cs` | leave |
| 14 | 740 | `Card/Runtime/Sheet/Screen/BlockStackView.cs` | 4 types, 40 methods; split with the M12 card blocks |
| 15 | 731 | `PoiEditor/Editor/Places/POIEditorToolWindow.ComposedBlock.cs` | follows #8 |

- Also: `Card/Runtime/Data/CardConfigData.cs` (705 lines, 20 records, ~300 fields) = the second god record; split by record group with M12.
- Domain weight: Card 71 607 lines (421 files, tests included), PoiEditor 37 660, Wall 27 184, Services 21 502. Card is 4× the next runtime domain: stories, games and the album must not land in it.

## 5. Guards missing

| # | Invariant not guarded | Why now | Smallest guard |
|---|---|---|---|
| G1 | Every `Framework/<Domain>/Runtime` is in the static-state scan | S4: silent hole | compute the roots; assert each domain folder with a `Runtime/` is scanned |
| G2 | Parts of every built block have a drawer | S3 | `BuiltBlocks` set; test fails when the tracker's done blocks ≠ the set |
| G3 | `Rules/` folders are pure **and stateless** | `RulePurityTests.cs:26` scans by suffix (`*Rule|Rules|Resolver|Plan.cs`), not by folder; a `Rules/Foo.cs` or a static cache passes | scan every file under `Runtime/Rules/`; add "no mutable static" (allow-list the 5 of W1) |
| G4 | `NoProfileLiteralsTests` | named in `_6.0` §1 and §4.4b; the class does not exist | write it before M2 lands audience/depth behaviour |
| G5 | Every Data file on disk has exactly one family | S1: three hand skip lists | with the family registry: unknown file under `Apps/<Wall>/Data/` fails |
| G6 | Domain folder shape | nothing checks `Runtime/`, `Tests/EditMode`, the `.asmref` set, or that a domain's asmdef is referenced by `AppShell`, `Editor`, `Editor.Tests`, `Tests.Runtime`, `DevTools` | one test over `Directory.GetDirectories(Framework)` |
| G7 | Every `ILivePlayModeApplier` type is in the push list | S4 | `TypeCache` count == list count |
| G8 | Every domain's actions are registered at boot | S4 | reflection: each `*Actions.Register(ActionRegistry)` reachable from `AppActions.Build` |
| G9 | No test fixture outside its domain's `Tests/` and no new `partial class POIEditorToolWindow` outside the legacy list | S2 | ratchet list of the 61 files; only shrinks |

- Existing guards are well made (real-file preconditions, planted cases, shrink-only allow-lists). Keep that form.
- Not verified here: that the guards are green today (no test run allowed in this review).

## 6. New domain checklist (none exists today; from the code as it is)

1. `ctx.py --find` + grep for the name; pick the level in `10-structure` §2.
2. Folders: `Framework/<D>/Runtime/{Data,Rules,<Feature>/{Screen,World}}`, `Editor/`, `Tests/{EditMode,PlayMode}`, `Dev/`.
3. `Runtime/TileStories.<D>.asmdef`: references only lower levels. Namespace `TileStories.<D>`.
4. `.asmref` (copy from `WallTime/`): `Runtime/Data` → Data, `Editor` → Editor, `Tests/EditMode` → Editor.Tests, `Tests/PlayMode` → Tests.Runtime, `Dev` → DevTools.
5. Add the asmdef to: `AppShell`, `DevTools`, `PoiEditor/Editor` (Editor), `TestKit/EditMode`, `TestKit/PlayMode` asmdefs.
6. `AssemblyLevelTests.Levels`: check the line exists.
7. `FrameworkPaths`: `<D>Root` + add `Runtime` (and `Dev`) to `RuntimeRoots` (until G1).
8. `Runtime/AssemblyInfo.cs`: `InternalsVisibleTo` the 3 test assemblies (copy `Find/Runtime/AssemblyInfo.cs`).
9. Records in `Runtime/Data/`, namespace `TileStories.Data`, `[Serializable]`, plain fields, defaults in initializers.
10. Document: new family = own record + own file (after S1: one `WallDocumentFamily` line; today: copy `WallTimeHost.Load` + `WallTimeBakeStep`, and say so in the report).
11. Rules: `Runtime/Rules/<Feature>/*Rule.cs`, static pure functions, no statics, EditMode tests first.
12. Host: `<D>Host : MonoBehaviour` with `Of(session)` + `Bind` (copy `FindHost.cs:38-55`); listen to `WallSession` events; never add to `WallSession`.
13. Upward need → a registry or event the lower domain owns; never a reference up.
14. Screens: UI Toolkit under `Screen/`, `ThemeController.Apply(root)`, kit components (`Services/Runtime/Ui/Components`), tokens only (`UiKitGuardTests` allowance = 0).
15. World views: uGUI under `World/`. Cues: `UiCueService.Play`. Motion: `UiMotion` presets.
16. Words: no visitor string in code; table rows + keys.
17. Visitor state: `DeviceStateStore.Current` only, never `PlayerPrefs`.
18. Actions: `<D>Actions.Register(ActionRegistry)` + one line in `AppShell/Runtime/AppActions.cs` `Build`.
19. Mutable static: avoid; else a `ResetStaticState()` + an entry in `AppShell/Runtime/StaticState.cs`.
20. Editor rows: node + parts in `EditorIndex.json` first; drawer `[EditorPart("<id>")]` in `<D>/Editor/` (today: a `partial class POIEditorToolWindow`; after S2: a static drawer on the context).
21. Live push: one `ILivePlayModeApplier` (copy `LivePlayModeDesignApplier.cs`) + its line in `LivePlayModeConfigPush.cs`.
22. Validation + migration: rules for the new document; version bump + fixture pair on a schema change.
23. Dev: gallery in `Dev/`; a runtime dev hook filled in `DevTools/DevHooks.cs`.
24. Tests: `Tests/EditMode` (rules), `Tests/PlayMode` (gallery + one scene flow), fixtures from `TestKit`; the block joins `BuiltBlocks`.
25. `ctx.py --check`; header comment on every file; full EditMode suite (every guard) green.

- Home for it: `10-structure.md` §1.4 as a link to one file (`proj_guides/DOMAIN_TEMPLATE.md`), or a `ctx.py --new-domain <D>` that prints it with the names filled.

## 7. What is good and should not change
- Level table held on the asmdef files; allow-list empty.
- `Data` inert in one assembly; `DataInertTests` checks shape by reflection.
- `<Host>.Of(session)` + typed events on `WallSession`: Find, Card, WallTime are uniform.
- Dev code behind runtime-owned hooks; DevTools define-constrained.
- `ILivePlayModeApplier` (families + fingerprint): right seam, only the list is central.
- Theme: one generated sheet, C# and USS read the same data.
- Guard style: real-file precondition, planted violation, shrink-only allow-list.
