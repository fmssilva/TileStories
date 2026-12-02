## `And now: Unity block M2a2 -- Services · Perfil e barra de âmbito`
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Starts after M2a1 (8066be0). Heavy lock `%TEMP%/ts_heavy.lock` (mkdir; `owner.txt` = lane | tier | what | time; removed after; waiters give up after 8 min and retry; never held idle) for every Unity run, capture session and index write; a run needs ≥ 1.5 GB available; every run through `EditorAutomation.Preflight()`; `execute_code` with `compiler: codedom`. Commit nothing. No plan gate: this brief is the approved plan; every question below is decided.
GATE state left by the planner (2026-12-02): MCP works; the tree compiles; `ctx.py` runs; no opening test run (8066be0 = green baseline). **Owed, your first act under the lock:** one Game-view capture + one POI Editor capture, opened; the "before" prints of 0.2, 1.1 and 1.3.3 (dark skin, 880 + 620 pt); the Lab's scope bar and 1.1 prints (a ready script: "Read first" 12).
Paths relative to `TileStories/Assets/Framework/` unless they start with `proj_guides/`, `Apps/` or `TileStories/`. Line numbers read on 2026-12-02 at f9bf53a.

Goal: the visitor's profile is one record on the device (`profile` slice), resolved once per change from data and the device; the theme, the card's language and mode, the tour's audience and what shows read that one result. The researcher's Adaptive Off gives every visitor the defaults. In the POI Editor the scope bar sets the window's one scope, and App > 1.1 Profiles is drawn from rows, with the first list edited as its accordion.

Replaces (none survives beside the new one):
- `Services/Runtime/Ui/Theme/ThemeModeRule.cs:8-24` (`Shown`): **merged** into `ProfileRule.Mode`. The file and `Services/Tests/EditMode/ThemeModeRuleTests.cs` are **deleted** (its cases are `ServicesProfileRuleTests.Mode_*`). Caller: `Card/Runtime/Sheet/Screen/PoiCardHost.cs:296`.
- The card's per-wall language + mode picks, `Card/Runtime/State/CardLocalState.cs:96-122` (`Language`, `SetLanguage`, `Mode`, `SetMode`; keys `ts.card.<wall>.language` / `.mode`): **migrated** to the `profile` slice (`ts.profile.*`), then deleted.
  - Callers: `PoiCardHost.cs:202, :235, :243, :277-282, :296`; `PoiEditor/Editor/DetailCard/POIEditorToolWindow.DetailCard.cs:194`.
  - Pins rewritten: `Card/Tests/EditMode/CardLocalStateTests.cs:240-264`; `AppShell/Tests/EditMode/AppSaveSlicesTests.cs:39-40`; `PoiEditor/Tests/EditMode/DetailCardEditorTabTests.cs:2281-2304`.
  - No import of old picks (a dev tablet's test state; say so in the report).
- `PoiEditor/Editor/Shell/POIEditorToolWindow.Outline.cs:149` `new ScopeDimensions(…, null, null)`: **migrated** (audiences and depths from `app/profiles.json`). `:44-51` `StartScope` (the start look + the first language): **merged** into "the bar opens on the visitor's defaults".
- `PoiEditor/Editor/Shell/EditorRowDispatch.cs:47-49, :54-56` (the per-part "Design cells edit …" line, `ScopeLine`): **deleted**; its pins in `EditorRowDrawersTests` move to the bar.
- `card_settings.default_mode` (`Card/Runtime/Data/CardConfigData.cs:51`; file key at `Wall/Runtime/WallData/WallDataFileMap.cs:63`): **migrated** to `AppThemePicks.mode` in `app/design.json` (`Services/Runtime/Data/AppDesignSettings.cs:27-31`).
  - Index row `app.design-system.looks.mode-a-visitor-starts-on` (`PoiEditor/EditorIndex.json:1704-1714`, `field: card:default_mode`) rebinds.
  - The hand row `DetailCard.cs:119` is deleted (4.1 already holds the reference row `card.card.mode-a-visitor-starts-on`).
  - Pins: `DetailCardEditorTabTests.cs:290, :578-585`; `EditorRowDrawersTests.cs:181-216`; `LiveSyncFieldMatrixTests.cs:237`; `Card/Tests/PlayMode/PoiCardThemeSceneTests.cs:97, :111`.
- `AppShell/Runtime/AppDesignHost.cs:39` (motion from `MotionPick.Phone` and phone = false, constants): **migrated** to the resolved profile's motion.
- `Services/Runtime/Study/StudySession.cs:98` `StartWhat("", "", …)` and `AppShell/Runtime/AppStudy.cs:17` `Look`: **migrated** to the resolved profile (audience, depth, style, language).
- `Guide/Runtime/Tour/Screen/TourStepVoice.cs:31-32` (serialized `audience = "fun"`): **migrated** to the profile's audience; the field deleted.
- `Services/Runtime/Rules/Scope/ProfileValues.cs`: **re-copied** from the kit (Unity's lacks `FromLab`, which `ServicesShownRuleTests` uses).
- The POI Editor's Forget, `DetailCard.cs:214-221` `ResetSavedCardState` (this wall's card state only): **merged** into `AppStudy.NewVisitor()`.
- **Stay:** `CardLanguageRule` and `card_settings.preview_language` (M2a3); `CardContainerSettings.reduce_motion` (the wall's switch, OR-ed with the profile's Reduce until the card block); `Rules/Unprompted/*` and `Rules/Pacing/*` (stale snapshots, M2a6 replaces them); `ThemeController.SetMode` and the many tests that call it directly.

First open:
- **Tablet, dev build:** the app looks as before: Premium, light, the wall's first language. The card's Aa picks (mode, language) now hold across walls. Dev panel > Study > Adaptive Off: those picks are ignored until On.
- **POI Editor**, under Save / Undo / Redo and above the tabs, the scope bar:
  - Style `Premium` · Playful; Mode `Light` · Dark; Language `EN` · PT; Audience `Expert` · Fun; Depth Quick · `Normal` · Deep; a dot on each visitor default;
  - set apart, "Preview only": Text size Phone · S · M · L · XL; Reduce motion Phone · On;
  - the two preferences: A pick in the phone's Settings (Moves the bar); Filling an empty field (For everyone);
  - no "(!) n empty" on LivingRoom (it holds no cells yet); it shows once a cell is written with Only this option.
- **App > 1.1 Profiles:** three collapsed foldouts: The visitor's defaults; Audience (2: "Expert · 12+ · the default", "Fun · 7-11"); Depth (3). The three "shown as" rows dimmed "planned, M2a3".
- **1.3.3 > Help and about:** "What the app remembers" draws.

What the builder must read first (in this order; it saves most of the reading):
1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`.
2. Kit `proj_guides/_6.8_M2_Services_Kit/`: `Runtime/Rules/Profile/ProfileRule.cs`, `ShownRule.cs`; `Runtime/Records/VisitorProfile.cs`, `ShownTags.cs`; `Runtime/Data/ProfilesDefinition.cs`; `Runtime/Rules/Scope/ScopeField.cs` (holds `ScopeDeclarations`), `ScopeDimension.cs`; `Runtime/Rules/Words/LanguageRule.cs`; `Tests/EditMode/LabScopeFixture.cs`. README §1 ("the one structural rule"), §3; PORT_MAP §1, §2, §7, §9.
3. M2a1's idiom to copy: `Services/Runtime/ServicesRegistrations.cs`, `Saves/ServicesSaveKeys.cs`, `Saves/VisitorReset.cs`, `Study/StudySession.cs`; `AppShell/Runtime/AppStudy.cs`, `AppSaveSlices.cs`, `AppBoot.cs`; `TestKit/PlayMode/IsolatedVisitorState.cs`.
4. Families: `Wall/Runtime/WallData/WallDocumentFamily.cs`, `WallRegistrations.cs`, `WallDataFileMap.cs:40-75`; `WallTime/Runtime/WallTimeRegistrations.cs` (a record family in 10 lines); `AppShell/Runtime/AppDocumentFamilies.cs`; `TestKit/EditMode/Guards/CompositionRootGuardTests.cs:34-135`.
5. Theme: `Services/Runtime/Ui/Theme/ThemeController.cs:80-200`; `Theme/Rules/ThemeCellRule.cs` (`KnobsAt` is `ProfileRule.Resolve`'s `knobsAt`, `StartLook`); `AppShell/Runtime/AppDesignHost.cs`.
6. The card's side: `Card/Runtime/Sheet/Screen/PoiCardHost.cs:195-300`; `Card/Runtime/State/CardLocalState.cs:96-135`; `Card/Runtime/Blocks/CardContextBuilder.cs`; `Card/Runtime/Data/CardConfigData.cs:398-411` (`BlockInstanceData`).
7. The row model: `PoiEditor/Editor/Shell/EditorPartContext.cs`, `EditorRowDispatch.cs`, `EditorRowRegistry.cs` (the binding rule's comment at :79-92), `EditorRowAttribute.cs`; `PoiEditor/Editor/Kit/EditorRowDrawers.cs:36-200`; `PoiEditor/Editor/Documents/WallDocumentAccess.cs`; `Services/Editor/Design/DesignRows.cs`; `Services/Editor/Study/StudyRows.cs`.
8. The window: `PoiEditor/Editor/POIEditorToolWindow.cs:342-365` (`OnGUI`: where the parts of tab 0 draw); `Shell/POIEditorToolWindow.Outline.cs:20-170` (`PartHost`, `StartScope`, `DrawTabBar` as the wrap model).
9. Data files: `PoiEditor/Editor/Documents/WallDataStore.cs:60-165`, `CanonicalJsonWriter.cs:1-40`, `Migrations/WallDataMigrator.cs:1-60`.
10. The Lab (the approved behaviour and look): `proj_guides/_4.2_TileStories_Lab/lab_src/src/core/profile.js` (whole, 113 lines); `src/editor/kit.js:370-456` (the bar); `src/editor/app-tab.js:99-160` (1.1).
11. The index: nodes 0.2 (`tools.the-scope-bar`), 1.1 (`app.profiles`), 1.3.3 (`app.screens.settings-and-you`), the row at `EditorIndex.json:1704`; `proj_guides/_6.1_Editor_Index/render_index.py:1-40` (what each run checks).
12. Scratch helpers the planner left (reuse or rewrite; a reboot may clear them), in `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\`: `m2a2w_lab_shots.py` (Lab Editor prints of the bar and 1.1, read only, never run), `m2a2w_index_dump.py` (prints index nodes by number; run with `PYTHONIOENCODING=utf-8`).
- `ctx.py Services` is over its cap (alert below): use `ctx.py Services --focus Runtime/Rules`, `ctx.py AppShell`, `ctx.py PoiEditor --focus Editor/Shell` and `--find`.

Traps I saw:
- **The lock is long-held at night.** A kit mutation run held it for more than 16 minutes. Do pixel-free work meanwhile; retry; never run a capture or an index write without it.
- **`ProfileRule.Defaults` does not compile alone:** it names `OpensIn` and `LanguageRule.FollowPhone` (kit `Rules/Words/LanguageRule.cs`, self-contained). Place that file and its 7 tests now.
- **A default profile's `lang` is `"phone"`.** `CardLanguageRule.Shown` treats a pick that is not a wall language as no pick, so the card shows what it shows today. Keep it that way until M2a3 wires `LanguageRule.Resolve`.
- **Services (L1) cannot read Data (L3).** `ProfilesDefinition` compiles into `TileStories.Data` (`Services/Runtime/Data/` has its asmref) with namespace `TileStories.Services`. The service takes a plain `ProfileContext`; the adapter lives in AppShell.
- **`ThemeController` is Services.Ui (L2):** the Services-level service cannot call it. The AppShell host applies the result.
- **`AppDesignHost.Apply` sets the style and the motion** on every scene load and live push. The profile host must run after it (or own those two calls), or the visitor's style is overwritten.
- **A fresh `ProfilesDefinition` has empty lists in the kit.** The framework's defaults go in the initializers. JsonUtility keeps an initializer when the key is absent and replaces the list when present.
- **The canonical writer drops a field equal to its initializer, recursively,** and a record equal to a fresh one is not written (`WallDataStore.cs:161`). So LivingRoom has no `Data/app/` folder, and `BlockInstanceData.tags` at default adds no byte. A list that differs is written whole.
- **Every config family shares `ConfigVersion = 1`** (`WallRegistrations.cs:12`). A bump would run the v1 → v2 words step on every family (`WallDataMigrator.cs:27-34`). No bump this round.
- **`app.design` is a config-node family** (it resolves through `WallDataFileMap` into `WallConfigData.app_design`); **`app.profiles` is a record family** (it resolves on its record). `WallDocumentAccess.Field` treats them differently.
- **The slice store refuses an undeclared key.** Profile keys go under `ServicesSaveKeys.ProfilePrefix` (`ts.profile.`, already declared by `ServicesRegistrations`).
- **Read `DeviceStateStore.Current` at each call** (a `Func`, as `StudySession`), never cached: `IsolatedVisitorState` swaps it per test.
- **`PoiCardHost.OnNewVisitor` (`:277-282`)** drops its cached state and re-applies the mode: the profile's reset must reach it through `VisitorReset.Done`.
- **Never `StaticState.ResetAll` under a running wall** (it drops the wall's palettes).
- **The binding guard (`EditorRowBinding`):** a row has a `field` or an `[EditorRow]`, never both; `options` and `source` never both; a typed `default` must be a fresh record's value; a bound row's help must not contain the word "Lab".
- **The index's Depth options use the Lab's key `classic`;** Unity's is `normal`. Bound rows take their options from the record (a `source`), default `normal`.
- **`EditorPartRegistryTests.cs:41` pins `builtBlocks`** to M1, M2.0, M2a1.
- **Drawers are called as delegates,** never `MethodInfo.Invoke` (it wraps IMGUI's `ExitGUIException`).
- **`EditorShownRule` (the Editor's node `shown`) is not the kit's `ShownRule`** (what a visitor is shown). Two things, two namespaces.
- **The three `set:help` rows of 1.3.3** did not come out of `node.RowsOf("set:help")` in M2a1: find where they are nested before the hoist.
- **No capture helper exists in the repo.** The POI Editor is grabbed with `GUIView.GrabPixels` by reflection (skill `visual-check` §4); M2a1's prints are `TileStories/TestEvidence/Editor/m2a1_after_*.png`. CodeDom is C# 6: split long scripts.
- **The Lab worker is live** on `lab_src/tools/review/editor_shots.py`, `labpage.py` and `__curr_plan_tracker.md`. Import `labpage`, never edit it. Tracker: add your section above L2f's, leave L2f's.
- **The Lab's audiences are a fixed list;** Unity's are data. Add, remove and move have no Lab print: design them on the Lab's accordion.
- **`TourStepVoice`'s serialized `audience`** is held by a scene object: check the scene after the field goes.

Index edits (yours, under the lock, the file re-read first; before the first C#):
1. Retag: nodes 0.2 and 1.1 to `M2a2`; `tools.the-scope-bar.the-other-language-under-a-word` and the three `app.profiles.depth.shown-as.*` rows to `M2a3`.
2. Hoist the three `set:help` rows of 1.3.3 to node level (rows only).
3. Bind 1.1:
   - `app.profiles:default_audience` and `app.profiles:default_length`, each with a `source`; the depth's default `normal`;
   - `app.profiles:depth.extra_levels`, `app.profiles:depth.extra_imp`;
   - the per-item rows by a `field` with `*` for the item: `app.profiles:audiences.*.traits.play_first`, `.plain_time`, `.distance`, `.rewards`; `app.profiles:depths.*.traits.asides`, `.scenes`; `app.profiles:depths.*.places`.
4. Reference rows: `shows` takes Unity's form `<family>:<key path>`, like `field`, written for this round's rows only (`app.profiles.the-visitor-s-defaults.style-mode` → `app.design:theme.style`). The Language reference keeps its Lab `shows` until M2a3 gives the wall's languages their record.
5. Rebind `mode-a-visitor-starts-on` to `app.design:theme.mode`, with Follow the phone beside the theme's modes.
6. Step 10: `builtBlocks` += `M2a2`; `indexParts` += `ap:prof`, `ap:defaults`, `s8look`, `ap:time`. `tools:scope` gets a hand part drawer (a toolbar).
7. Each write: `render_index.py`, then `--check` 0.
- No row added, renamed or moved between nodes.

Build (in order):
0. **Carried over from M2a1.**
   - (a) Index edits 1-2. Acceptance: `--check` 0; the 1.3.3 capture shows "What the app remembers".
   - (b) Forget (4.8) calls `AppStudy.NewVisitor()`; its notice names what was cleared and what was kept. Acceptance: its three tests rewritten to the one contract (a real click clears card, find, prefs, consent and profile; keeps packs and study; never the config).
   - (c) `search use`: a text search and a filter-chip toggle through real input each write one line (`Find/Runtime/Screen/Search/SearchUIHost.cs:157, :232`). Acceptance: PlayMode, LivingRoom, consent Yes, temp root.
1. **Place the kit's part 1 rest** (namespaces only).
   - `Rules/Profile/ProfileRule.cs`, `ShownRule.cs`; `Rules/Words/LanguageRule.cs`; `Records/VisitorProfile.cs`, `ShownTags.cs`; `Data/ProfilesDefinition.cs`; `Rules/Scope/ProfileValues.cs` re-copied.
   - Tests: `LabScopeFixture`, `ServicesProfileRuleTests` (12), `ServicesShownRuleTests` (7), `ServicesProfileValuesTests` (14), `ServicesScopeDeclarationTests` (7), `ServicesLanguageRuleTests` (7).
   - Acceptance: compiles; the 40 (+7) green in Unity; `RulePurityTests` and `DataInertTests` green; the grep that no placed type name existed before, listed.
2. **The `app/profiles.json` family.**
   - `AppShell/Runtime/AppShellRegistrations.cs`: `Profiles = new WallDocumentFamily<ProfilesDefinition>("app.profiles", "app/profiles.json", 1, "Services", WallDocumentScope.App)`; `AppDocumentFamilies.Build` calls its `Register(families)`; `CompositionRootGuardTests` covers it with a planted case.
   - `ProfilesDefinition` in Unity gains, beyond the kit (list them in the report for the kit to mirror):
     - `AudienceDefinition.traits` (`AudienceTraits`): `play_first` (bool), `plain_time` (bool), `distance` (`metres` | `steps`), `rewards` (`score` | `stamps`);
     - `DepthDefinition.traits` (`DepthTraits`): `asides` (bool), `scenes` (`wall` | `region`);
     - the framework's defaults as initializers, the Lab's values: Expert (12+, mascot "", no, no, metres, score); Fun (7-11, mascot lively, yes, yes, steps, stamps); Quick (places 2, asides no, region); Normal (0, yes, wall); Deep (0, yes, wall); `extra_levels` 1, `extra_imp` 2; defaults Expert and Normal.
   - LivingRoom gets no file.
   - Acceptance: load, Save, reload; a fresh wall writes nothing; `WallDocumentFamilyTests` and the validator green.
3. **ProfileService, the device, the host.**
   - `Services/Runtime/Profile/ProfileService.cs` (plain C#; the store, the context and the knobs handed in, as `StudySession`): reads and writes `VisitorProfile` under `ts.profile.*`; `Set(field, value, source)`; `Forget()` = `ProfileRule.Defaults`; resolves once per change; a `Changed` event. The app's one is `AppProfile.Service` (a StaticState entry, as `AppMetrics.Session`).
   - One profile for the whole app, never per wall.
   - `IDeviceAppearance` port: dark or light, Reduce Motion, the font scale mapped to the nearest text step. Android through `AndroidJavaObject` (the form of `Services/Runtime/Secrets/SecretStore.cs:49-61`); the Editor's is a stand-in the bar's two passives set.
   - `AppShell/Runtime/AppProfileHost.cs`: fills `ProfileContext` from `app/profiles.json`, the theme table, `app/design.json` and the device; `knobsAt` = `ThemeCellRule.KnobsAt`; applies the result to `ThemeController` (style, mode, text, motion); listens to `VisitorReset.Done` and the wall's data change. Composed at boot.
   - No new motion service class: the host feeds `ThemeController.SetMotion`, which `UiMotion` already reads.
   - Acceptance (EditMode, a memory store): a pick resolves once and raises one `Changed`; Forget gives the defaults; a relaunch reads the picks back; the phone's dark shows under Mode = Phone; Reduce Motion from the pick, the phone or the wall's knob.
4. **The card reads the profile; the mode's own field.** Finished or reverted, never half.
   - `PoiCardHost` reads the language and the mode from `AppProfile`; the Aa picks call `Set(…, "settings")`; `CardLocalState`'s four members and `ThemeModeRule` go.
   - `AppThemePicks.mode`: Light (the default, kept) · Dark · Follow the phone (`follow`).
   - The file key moves by the map, with no version bump: `card.json`'s old `default_mode` is read into `app_design.theme.mode` and written only in `app/design.json`.
   - `BlockBindContext.ReduceMotion` = the wall's switch OR the profile's Reduce.
   - Acceptance: the card's theme and language scene fixtures green on the new store; New visitor clears the picks; a fixture pair: a `card.json` with `default_mode: dark` opens, Saves, and the value is in `app/design.json` and gone from `card.json`; LivingRoom's files are byte-identical after open + Save.
5. **Adaptive Off, `profile change`, the session start.**
   - Off: the service resolves `ProfileRule.Defaults` for every visitor; picks are stored but ignored; the switch is read at each resolve.
   - `ServicesRegistrations` registers `profile change`; `Set` logs `StudyEventRule.ProfileChangeWhat(field, value, source)` (none for the source `study`).
   - `session start` carries audience / depth / style / language.
   - Acceptance (EditMode): Off + two different picks give the same resolved profile and no `profile change` line; On: one line per pick; the start line holds the four fields; the composed events equal the frozen list's M2a set.
6. **What shows: the first readers.**
   - `BlockInstanceData.tags` (`ShownTags`; absent = everyone); the card's stack skips a block when `ShownRule.IsShown` is false for the profile's audience and depth. No Editor widget this round.
   - `TourStepVoice` says the profile's audience's cell.
   - Acceptance (PlayMode, LivingRoom, a test-owned copy of the config, never the wall's content): a block tagged Expert is absent for Fun and present for Expert; a Deep-only block is absent on Normal; the tour step says Fun's words for Fun.
7. **`[Scoped(kind)]`.**
   - `ScopedAttribute` in Services; on `KnobCells.cells` and each `List<ScopeCell>` Data field that varies; the Editor reads them once (`TypeCache`) into `ScopeDeclarations`.
   - Acceptance: a guard: every `List<ScopeCell>` Data field is declared or allow-listed with its reason (a planted case handed in; > 0 scanned); the declarations give the bar its fields.
8. **0.2 The scope bar** (`PoiEditor/Editor/Scope/`, `[EditorPart("tools:scope")]`, drawn between `tools:editing` and `tools:nav`).
   - Five segmented groups writing `IEditorPartHost.Scope`. Options from their owners: the theme's styles and modes, the wall's languages (the first `pick` source), the record's audiences and depths. Names and (i) from the index rows. The default's dot. Groups wrap whole at 620 pt.
   - The bar is Editor state, never saved; it opens on the visitor's defaults. Its two preferences live in EditorPrefs.
   - While Play Mode runs: a bar pick previews in the running app; a pick in the app moves the bar, unless "Only previews" (then a line says so, with Back to the bar).
   - "(!) n empty" = `ProfileValues.EmptyAll` over the declared fields that are set; it opens the list by row name and options; a line puts the bar on those options and opens the row.
   - Filling an empty field replaces the constant `true` at `EditorRowDrawers.cs:131`.
   - A cell row's choice lists "(style's own)" first, which empties the cell; "varies" after the label when the field's cells differ, its tooltip the cells.
   - Text size and Reduce motion: preview only, never an edit target.
   - A pick never changes another row by a side effect.
   - Acceptance (real window): the bar's scope is the one every cell row reads, over 2 styles × 2 modes × 2 languages; a pick with Only this option leaves the other cells empty and the count rises; For everyone fills only empty cells; "(style's own)" empties one cell, one Undo; Varies shows exactly when cells differ; one real test per control.
9. **1.1 Profiles from rows.**
   - Defaults: two choice rows; two reference rows (Style · Mode to 1.2 with its `shows` value; Language to 8.1).
   - The audiences: the list is its accordion (`EditorRowDrawers.List`, the generic list drawer). Each item's header line; inside it, its age band and its four traits, drawn from the `*` fields against the item, no code per row. The binding guard checks a `*` field against a fresh item.
   - Add, Remove, Move earlier / later: one Undo each. Remove is greyed with its reason for the visitor's default and for the last one. A new audience: the author types its id; the Editor shows the id as its name until M2a3's words.
   - Depth: each level's foldout (Tells passive, Asides, A wall scene plays on, Places), then the two Prepared beyond sliders.
   - The item form of `[EditorRow]` is not built: no row this round has storage that is not a plain field.
   - Live push of `app/profiles.json` to a running app (one `ILivePlayModeApplier`).
   - Acceptance (real window): each row's name and (i) = the index's; each edit one Undo, saved, reloaded; add / remove / move with one Undo each; a new audience gives the bar a new option at once; the dimmed rows carry `M2a3`; `EditorRowBindingTests`, `EditorPartRegistryTests` and `EditorShownRuleTests` green.
10. **Close.** Index edit 6; `shown` regenerated; docs; LivingRoom scene open, no test scene.

LOOK:
- The Lab's bar and 1.1 are the approved look: printed first, matched, never invented.
- Unity prints, dark skin, 880 + 620 pt: the bar at rest; each control pressed; Playful · Dark; the empty list open; Varies; a cell row's choice list; 1.1 collapsed and each foldout open; an audience added.
- Game view: the card in the four looks from the profile; Adaptive Off.
- Good means: one calm line of groups; nothing clipped or wrapped mid-group; the selected option obvious without colour alone; preview-only visibly apart; no doubled title.
- The walk table (action or row | variant | format | print | verdict | fixed or open) goes in the report; no test of a step before its walk is good.

TEST PLAN:
- Baseline: none.
- Feature, per step:
  - 0: `DetailCardEditorTabTests` (the Forget cases), Find's search scene fixture, `EditorPartRegistryTests`, `PoiEditorWindowHostTests`, `render_index.py --check`;
  - 1: the six kit fixtures, `RulePurityTests`, `DataInertTests`;
  - 2: `CompositionRootGuardTests`, `WallDocumentFamilyTests`, `WallDataStoreTests`, `WallDataValidatorTests`;
  - 3: the service fixture, `StaticStateGuardTests`, `AppDesignHostTests`;
  - 4: `CardLocalStateTests`, `AppSaveSlicesTests`, `PoiCardThemeSceneTests`, `PoiCardSceneTests`, `CardSettingsGalleryTests`, `WallDataFilesTests`, `WallDataMigratorTests`, `LiveSyncFieldMatrixTests`, `EditorRowDrawersTests`, `VisitorStateIsolationTests`;
  - 5: `AppStudyTests`, `ServicesStudyTests`, `StudySceneTests`;
  - 6: the shown flow (PlayMode), `TourLineRuleTests`, `WordCellsGuardTests`;
  - 7: the declarations guard;
  - 8: the bar fixture, `EditorRowDrawersTests`;
  - 9: the 1.1 fixture, `EditorRowBindingTests`, `EditorShownRuleTests`, the Lab's `python build.py`.
- End: **one CORE** (`Core` PlayMode, then full EditMode). Shared ground: the visitor's store keys, boot's composition, the theme's mode path, the family registry, the row model.
- Gates: zero failures; new tests present by name, each seen red once; `persistentDataPath` untouched by the runs; captures opened and judged; times per run. FULL = the Architect's night run.

Stop when: 0-10 built, every acceptance shown, CORE green. **Budget stop order:** 0 → 1 → 2 → 3 → 4 → 5 → 8 → 9 → 7 → 6. Past ~450 k tokens, hand off the rest in that order (6 and 7 become M2a3's first steps; the bar then counts only the theme's knobs). Step 4 is finished or reverted, never half.

Docs:
- `proj_guides/DOMAIN_TEMPLATE.md`: a domain that reads the visitor's options asks `AppProfile`, never the store.
- File headers; `tools/structure/notes.tsv` for `Services/Runtime/Profile`, `PoiEditor/Editor/Scope`; `ctx.py --check`.
- Proposed lines in the report (the Architect edits): `_6.0` §3 (the `profile` slice's keys; the mode's field); kit README §8.4 (what landed) and the kit's `ProfilesDefinition` (the trait records and the defaults to mirror).

Out:
- **M2a3:** `LanguageRule.Resolve` wired, `WallLanguages`, the "· Phone" tag, the words rows, `CardLanguageRule` and `preview_language` retired, per-family versions.
- **M2b:** Who's exploring; Settings' audience, depth, text size and Reduce motion controls; the condition.
- **The card block:** the Shown tag widget (3.3.6); `reduce_motion`'s move to the theme's knob.
- **Guide:** the mascot's liveliness per audience (`mascot_life` stays in the data, no row).
- Paid calls: none. Git: none.

Decisions (taken; do not reopen):
- The mode a new visitor starts on stays Light; Follow the phone is offered.
- One profile for the app, not per wall; old per-wall picks are not imported.
- The mode's field moves by the file map, no version bump.
- Block tags and the stack's filter land this round, with no Editor widget.
- Per-item rows are index fields with `*`, drawn by the generic list drawer.
- The bar is Editor state; it previews in a running app, and an app pick moves it unless Only previews.
- A new audience shows its id as its name until M2a3.
- A reference row's `shows` is `<family>:<key path>`.
- The trait records and the Lab's defaults go into Unity's `ProfilesDefinition` now.
- ProfileService is plain C# in Services; the Data-to-context adapter and the theme apply live in AppShell.
- The bar is a hand part drawer whose options and words come from the index rows.
- The device's dark mode, Reduce Motion and font scale come through one port.
- Tracker: your section above L2f's.

Not testable here (say "pending", never done):
- Android's dark mode, Reduce Motion and font scale: device check, Thu 17 Dec.
- The bar matching the Lab's look: judged on prints.
- A tooltip's display: its text is asserted.

ctx alert to copy into the report:
> CTX ALERT: Services over its 70000-char cap at full detail; 18 compression step(s), 3 listing(s) cut (listed in section 9).

WORKER MODEL: Fable + high. Shared patterns later blocks copy: the profile port, the device port, the scope bar, the list drawer, the `*` field. SUBAGENTS: Unity single owner; at most one read-only (the readers of `card_settings.default_mode` and of the card's language and mode picks), Sonnet + medium.
Report: the round-close template + the walk table; the composed slice and event tables; the trait records for the kit; the fixture pair's before / after; each guard's planted case; exact paths; a one-line commit message. System notes: no.
