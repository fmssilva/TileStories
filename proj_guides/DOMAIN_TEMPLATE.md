# Domain template
How a new `Framework/<D>` domain is added. Paths under `TileStories/Assets/Framework/` unless they start with `Apps/`. Rules: `.clinerules/10-structure.md`. Example to copy → after each step.

## Steps
1. **Search first:** `ctx.py --find` (2 wordings) + grep for the name; pick the level (`10` §2). → `AssemblyLevelTests.Levels`
2. **Folders:** `<D>/Runtime/{Data,Rules,<Feature>/{Screen,World}}`, `Editor/`, `Tests/{EditMode,PlayMode}`, `Dev/` (only those it needs; `Tests/EditMode` always). → `WallTime/`
3. **Runtime asmdef:** `Runtime/TileStories.<D>.asmdef`, references only lower levels; namespace `TileStories.<D>`. → `WallTime/Runtime/TileStories.WallTime.asmdef`
4. **`.asmref` per folder:** `Runtime/Data` → Data, `Editor` → Editor, `Tests/EditMode` → Editor.Tests, `Tests/PlayMode` → Tests.Runtime, `Dev` → DevTools. → `WallTime/**/*.asmref`, `Find/Dev/Find.Dev.asmref`
5. **Referenced by** the asmdefs of `AppShell/Runtime`, `PoiEditor/Editor` (Editor), `TestKit/EditMode` (Editor.Tests), `TestKit/PlayMode` (Tests.Runtime), `DevTools`. → `AppShell/Runtime/TileStories.AppShell.asmdef`
6. **Level line:** `TestKit/EditMode/AssemblyLevelTests.cs` `Levels` holds `<D>` (planned domains already listed).
7. **Paths:** nothing to add for the guards (source roots are computed: `TestKit/EditMode/Guards/SourceRoots.cs`). A domain's own asset paths → a `<D>Paths` in the domain when it names any. An `Editor/` folder: nothing (`SourceRoots.EditorFolders()`). A new test assembly: nothing for dialogs (every run is unattended: `TestRunBoundary` arms `EditorAutomation`).
8. **Internals for tests:** `Runtime/AssemblyInfo.cs`, `InternalsVisibleTo` the test assemblies. → `Find/Runtime/AssemblyInfo.cs`
9. **Records:** `Runtime/Data/`, namespace `TileStories.Data`, `[Serializable]`, plain fields, defaults in initializers. → `WallTime/Runtime/Data/WallTimeDefinition.cs`
10. **Document:** one `WallDocumentFamily<T>` (id = the file's `format`, file, version, owner, `Scope` App · Wall) in `Runtime/<D>Registrations.cs` + its line in `AppShell/Runtime/AppDocumentFamilies.cs`. Never a field on `WallConfigData`, never an own loader; the host reads it through `WallSession.Documents`. → `WallTime/Runtime/WallTimeRegistrations.cs`
11. **Rules:** `Runtime/Rules/<Feature>/`, static pure functions, no mutable static, no scene type; EditMode tests first. → `Card/Runtime/Rules/Sheet/SheetStopRule.cs`
12. **Host:** `<D>Host : MonoBehaviour` with `Of(session)` + `Bind`; listens to `WallSession` events; never adds to `WallSession`. → `Find/Runtime/Query/FindHost.cs`
13. **Upward need:** a registry or typed event the lower domain owns; never a reference up (`10` §1.4).
14. **Screens:** UI Toolkit under `Screen/`, `ThemeController.Apply(root)`, kit components, tokens only. → `Services/Runtime/Ui/Components/`
    - A screen of the app: a `ScreenDef` (an overlay: `OverlayDef`) in the owner's `Runtime/<D>Registrations.cs` `Register(ScreenRegistry)` + its line in `AppShell/Runtime/AppScreens.cs` `Build`; its view's factory by key in `AppScreens.Views`. A screen changes only through the router (`ScreenRouter.Current`, the port `IScreenRouter`), never a view shown by hand. → `AppShell/Runtime/AppShellRegistrations.cs`, `AppLaunchHost.Boot`
    - A view = a plain C# class building `Ts*` components in `Runtime/<Feature>/Screen/` + one USS beside it (imported by the TSS); no UXML, no `style.*` literal; words from `AppWords.Get`; each control `UIAccessibility.SetRoleAndLabel`. It enters and leaves through `UiMotion` presets; words that leave before the view: `IScreenLeave`. Loaders: `TsTiles`, `TsSpinner`, `TsSkeleton`. → `AppShell/Runtime/Onboarding/Screen/StartView.cs`
    - Formats: no media query. USS keys the root's classes `ts-fmt-<id>` (`phone-p`, `phone-l`, `tablet-p`, `tablet-l`), `ts-fmt-land`, `ts-fmt-wide` (beside `ts-style-*`, `ts-mode-*`, `ts-text-*`, `ts-motion-*`); lengths are the format's tokens (`--ts-fmt-*`), entry type sizes `--ts-entry-*`; panel units are dp; the safe area is padding of an inner container (`ThemeController.Format.Insets`). → `AppShell/Runtime/Onboarding/Screen/Entry.uss`
15. **World views:** uGUI under `World/`. Cues `UiCueService.Play`; motion `UiMotion` presets.
16. **Words:** no visitor string in code. Visitor text in data = `List<ScopeCell>` + `[VisitorText]` (word cells). → `WallTime/Runtime/Data/TimeStop.cs`
    - A label = a word of the domain's `Runtime/Words/<Domain>.words.json` (written by Tools > TileStories > Import Lab words from the Lab's CSV, never by hand) read with `AppWords.Get(key)`: the visitor's language and audience, never another language (no words there = nothing shown). A wall-only word lives in the wall's words file (`Data/words/card.json`). → `Services/Runtime/Words/AppWords.cs`
    - Every `List<ScopeCell>` field of a Data record carries `[Scoped(kind)]` (Design, Words, Ui) or `[Scoped(dimensions)]` (`ScopedCellsGuardTests`). → `Services/Runtime/Rules/Scope/ScopedAttribute.cs`
    - A text of a record = `List<ScopeCell>` + `[Scoped(ScopeKind.Words)]`, read by `WordCellRule.For` (`WordAt`) at the visitor's language and audience; no other language stands in (a block whose required text is empty there is left out). → `Card/Runtime/Blocks/BlockFieldReader.cs`
17. **Visitor state:** one save slice in `Runtime/<D>Registrations.cs` `Register(SaveSliceRegistry)` (its id, its keys, Clear or Keep by New visitor) + its line in `AppShell/Runtime/AppSaveSlices.cs` `Build`; read and write through `DeviceStateStore.Current` only (the store routes each key to its slice's file and refuses an undeclared key), never `PlayerPrefs`; a host that caches visitor state listens to `VisitorReset.Done`. → `Find/Runtime/FindRegistrations.cs`
    - The visitor's options (style, mode, language, audience, depth, text size, motion): ask `AppProfile.Service` (`Profile`, `Resolved`, `Changed`), never the store; a pick is `Set(field, value, source)`. → `Services/Runtime/Profile/ProfileService.cs`
    - The visitor's language: `AppProfile.Service.Language` (one resolve: pick, phone, fallback), never the wall's list; `Scope` = options + language.
18. **Actions:** `Runtime/<D>Actions.cs` `Register(ActionRegistry)` + its line in `AppShell/Runtime/AppActions.cs` `Build`. → `Card/Runtime/Sheet/CardActions.cs`
18b. **Metric events:** the domain's features and evs in `Runtime/<D>Registrations.cs` `Register(MetricEventList)` + its line in `AppShell/Runtime/AppMetricEvents.cs` `Build`; one `AppMetrics.Log(feature, ev, what, ms, n)` where it happens (ids and numbers only, never a name nor typed words; an undeclared pair writes nothing). → `Card/Runtime/CardRegistrations.cs`, `PoiCardHost.LogClose`
18c. **Network and logs:** a feature that needs the network asks `AppNetwork.Service` at each call (`State`, never cached), registers its form without one in `Runtime/<D>Registrations.cs` `Register(OfflineFormRegistry)` + its line in `AppShell/Runtime/AppOfflineForms.cs` `Build` (read through `OfflineRule.Form`), and a live request reports its time (`NetworkService.Requested(ms, timedOut)`); a send that may wait goes through `AppNetwork.Outbox`. Every log line through `TsLog` (`Info`, `Warn`, `Error`; detail behind its `LogDomain`: `TsLog.Detail`), never a raw `Debug.Log(` (`RawDebugLogRatchetTests`). Content that depends on the phone's power reads `AppDevice.Tier` (Services), never measures the phone itself. → `Guide/Runtime/GuideRegistrations.cs`
18d. **Unprompted:** anything the domain shows unasked (a notice, an ask, an offer, a tip) is one record in `Runtime/<D>Registrations.cs` `Register(UnpromptedRegistry)` (its class, priority, pace, once, holds while drawn) + its line in `AppShell/Runtime/AppUnprompted.cs` `Build`; before it shows it asks `AppUnprompted.Host.May(id)` and tells `Show` / `Answer` (a system notice: `SystemNotice(id, on, mark)`, drawn in the dock `AppNoticesHost`), never its own timer for the slot. → `Services/Runtime/ServicesRegistrations.cs`, `AppShell/Runtime/Notices/NetworkNoticeView.cs`
19. **Mutable static:** avoid; else `ResetStaticState()` + an entry in `AppShell/Runtime/StaticState.cs`. → `AppActions.ResetStaticState`
20. **Editor rows:** node + parts in `EditorIndex.json` first (Architect); drawer = `[EditorPart("<id>")] static void Draw(EditorPartContext ctx)` in `<D>/Editor/`; a list node's count = `[EditorPart("<id>", Count = nameof(X))]`, `static int X(EditorPartContext)`. Never a new `partial class POIEditorToolWindow`. → `WallTime/Editor/WallTimeEditorPart.cs`. **A plain row = an index line:** the part in the index's `indexParts`, the row with `field` (`<family id>:<key path>`), `cell`, `options` | `range` | `source`, `default`: drawn with no C# (`_6.1_Editor_Index/README.md` "How Unity reads it" 6). Storage that is no plain field, a view or a passive value: `[EditorRow("<row id>")] static void X(EditorPartContext, EditorIndex.Row)`; a list owned by code: `[EditorRowOptions("<source>")]`. → `Services/Editor/Design/DesignRows.cs`
21. **Live push:** one `ILivePlayModeApplier` class in the Editor assembly (top-level, parameterless constructor, a free `Order`): discovered, no list to edit. → `PoiEditor/Editor/LivePlayModeConfig/LivePlayModeDesignApplier.cs`
22. **Validation + migration:** `IWallDocumentRules` for the family (found by id); version bump + fixture pair on a schema change. → `WallTime/Editor/WallTimeDocumentRules.cs`
23. **Dev:** gallery in `Dev/`; a runtime dev hook filled in `DevTools/DevHooks.cs`; dev-only switches registered in `AppShell/Editor/Build/DevFeatureBuildGuard.cs`. → `Wall/Dev/MarkerGallery/`
24. **Tests:** `Tests/EditMode` (rules), `Tests/PlayMode` (gallery + one scene flow), fixtures from `TestKit`, each class with `[Category("<D>")]` (`DomainCategoryGuardTests`); the block joins the index's `builtBlocks` (`EditorIndex.json`, top level). → `Find/Tests/PlayMode/SearchSceneTests.cs`
25. **Finish:** a header comment on every file; `ctx.py --check`; full EditMode (every guard) green.

## Hand edits left, each guarded
| Edit | Guard |
|---|---|
| `AssemblyLevelTests.Levels` line | `AssemblyLevelTests` ("not in the level table") |
| the 5 consumer asmdef references + each folder's `.asmref` | `DomainShapeTests` |
| `AppActions.Build` line | `CompositionRootGuardTests` (actions) |
| `AppDocumentFamilies.Build` line | `CompositionRootGuardTests` (families) + `WallDocumentFamilyTests` (every file has a family) |
| `AppSaveSlices.Build` line | `CompositionRootGuardTests` (save slices) |
| `AppMetricEvents.Build` line | `CompositionRootGuardTests` (metric events) |
| `StaticState.Entries` entry | `StaticStateGuardTests` |
- Everything else is computed or discovered: source roots (`SourceRoots`), live-push appliers (`LivePlayModeConfigPush`), Editor drawers and list counts (`EditorPartRegistry`).
- Also held: rules pure + stateless (`RulePurityTests`), no option-name literal (`NoProfileLiteralsTests`), no new `Resources/` (`NoNewResourcesFolderTests`), visitor text = word cells (`WordCellsGuardTests`).

## A wall's data
```
Assets/Apps/<App>/                       one app with one wall until M14b (each folder its own app)
  Data/                                  AUTHORED JSON only; git text; written by the POI Editor and import scripts
    app/                                 APP scope (the App tab), one file per owner: design.json profiles.json screens.json
                                         sound.json (every cue) policy.json feedback.json every-wall.json authoring.json
    wall.json                            identity, languages, plane, tracking ids, place_order, zone_order
    markers.json time.json geo.json card.json card-library.json terms.json questions.json wall-life.json
    guide.json (Ask under `ask`) guidance.json find.json
    routes.json stories.json games.json album.json     each domain's shared rules (never one experiences.json)
    words/<domain>.json                  this wall's rewordings of interface words
    places/<id>.json                     ONE place: identity, position, picks, texts (every language), card, guide script, tags, facts
    zones/ routes/ stories/ scenes/ games/ moments/    ONE item per file
    media/<home>.json                    the media RECORDS of one home
  Content/                               BINARIES the data names; loaded by media id -> Addressables address, never by path
    Media/<home>/  Voice/<set>/<lang>/  Maps/  Scenes/  Tracking/  Symbols/
Assets/Framework/<Domain>/Runtime/Words/<Domain>.words.json    the domain's interface words
Assets/Framework/<Domain>/Runtime/Resources/TileStories/       ONLY what boot needs by name: a ratchet list
TileStories/SourceMedia/<App>/           OUTSIDE Assets, git-ignored, backed up: raw, drafts not picked, working files
```
- A family's `Scope` picks its folder: App → `Data/app/`, Wall → `Data/` (`WallDocumentScopes.Folder`). Items always under `places/`, never `pois/`.
- The rule:
  1. **Owner first.** One place uses it → that place's folder. Two owners → the nearest common owner (`zones/<id>`, then `wall`, then `app`). Never a copy.
  2. **Text or bytes.** Settings and words → `Data/` JSON. A file a phone plays or shows → `Content/` + one record in `Data/media/<home>.json`.
  3. **Ids, not names.** An item's id = a lowercase snake slug = its file name; never renamed, never reused. Display names are words (cells).
  4. **File names:** `<role>[_<nn>][.<lang>].<ext>`; the language only when the file differs by language; no spaces, capitals or wall name.
  5. **Draft or final = the record's `review` field,** never a folder.
  6. **Generated things are never committed and never edited:** `StreamingAssets/**`, `Content/Voice/**`, Addressables groups, `Theme/Generated`.
- The device copy = the automatic build step (`PoiEditor/Editor/Documents/Bake/WallDataBakeStep.cs`): removes every `StreamingAssets/<folder>` but Addressables' `aa`, then bakes this build's walls, every family. No menu; tests bake to a temp folder through `WallDataBaker.Bake`.
