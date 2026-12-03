## `And now: Unity block M2a3 -- Services · Línguas e palavras` (four parts, one builder round each)
GATE (every part): Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Starts after M2a2 part 2 (bca93f2); part N starts after part N-1's commit. Heavy lock `%TEMP%/ts_heavy.lock` (mkdir; `owner.txt` = lane | tier | what | time; removed after; waiters give up after 8 min and retry; never held idle) for every Unity run, capture session, index write and the kit's split script; a run needs ≥ 1.5 GB available; every run through `EditorAutomation.Preflight()`; `execute_code` with `compiler: codedom`. Flow per step: implement → compile → visual walk (skill `visual-check` §1) → automatic tests; never touch a script after the last compile before a run. Index writes: under the lock, the file re-read first. Commit nothing. No plan gate: this brief is the approved plan; every question below is decided.
Paths relative to `TileStories/Assets/Framework/` unless they start with `proj_guides/`, `Apps/` (= `TileStories/Assets/Apps/`), `tools/` or `TileStories/`. Line numbers read on 2026-12-03 at bca93f2 (the Unity tree is clean against it). A line marked *(unverified)* was not read in code. A POI Editor partial `POIEditorToolWindow.<Name>.cs` is written `<Name>.cs`, with its folder under `PoiEditor/Editor/` (`DetailCard/` when none is given).

Goal: a visitor reads the app in one language, resolved once: their pick, else the phone's language when the wall has it, else the wall's fallback. Every visitor word is word cells (`[{key, value}]`, key `<lang>` or `<lang>|<audience>`), read in that language only: an empty cell shows nothing and warns the author. Interface words live in one word file per domain, written by the re-runnable importer from the Lab's CSV; a wall rewords in its own file. In the POI Editor a word is edited on its element, in the scope bar's language; 8.1 Languages is drawn from rows; the Texts check is a read-only list of what is missing.

| Part | Name (PT) | Steps | Model | Size |
|---|---|---|---|---|
| **1** | O que falta do perfil, versões por família, a língua do visitante | 0-6 | Opus + high | ~430 k |
| **2** | As palavras da interface: importador, ficheiros por domínio, serviço de palavras | 1-4 | Fable + high | ~420 k |
| **3** | Os textos do cartão em células | 0-2 | Opus + high | ~400 k |
| **4** | As palavras no Editor: 8.1, a caixa de palavra, a lista do que falta | 1-5 | Fable + high | ~430 k |

Replaces (the whole block; none survives beside the new one):
- `Services/Runtime/Words/CardLanguageRule.cs` (41 lines; `Choices`, `Fallback`, `Shown`): **merged** into `LanguageRule.Resolve` + `WallLanguageRule.Codes`; file and `Services/Tests/EditMode/CardLanguageRuleTests.cs` **deleted** (part 1). Callers: `Card/Runtime/Blocks/CardContextBuilder.cs:18, :34`; `Card/Runtime/Sheet/Screen/CardVisitorSettingsView.cs:68`; `Guide/Runtime/Tour/Screen/TourStepVoice.cs:65`; `WallTime/Runtime/Control/Screen/TimeControlView.cs:71`; `PoiEditor/Editor/DetailCard/POIEditorToolWindow.DetailCard.cs:181-193`; `TestKit/PlayMode/CardTestInput.cs:446`.
- `card_settings.languages` (`Card/Runtime/Data/CardConfigData.cs:22`, `List<string>`; file key `Wall/Runtime/WallData/WallDataFileMap.cs:67`): **migrated** to `card_settings.langs` (`WallLanguages`), `wall.json` 1 → 2 (part 1). 35 runtime / Editor reads, ~70 test uses in 31 files.
- `card_settings.preview_language` (`CardConfigData.cs:46-48`; switch path `WallDataFileMap.cs:98`; `AppShell/Editor/Build/DevFeatureBuildGuard.cs:69`; row `DetailCard.cs:147, :176-195`): **deleted**; the scope bar's Language pick previews (part 1).
- `Services/Runtime/Words/CardStringTable.cs`, `CardStrings.asset`, `CardStringEntry.cs`, `CardStringSources.cs`, `Apps/LivingRoom/Resources/LivingRoom/LivingRoomCardStrings.asset`: **migrated** to the domains' word files + `Apps/LivingRoom/Data/words/card.json`, then deleted (part 2). `CardStrings` (`CardStrings.cs`, 382 lines) **stays as the card's bound reader** (`Keys`, `Get(key)`; 189 `Keys.` uses in 79 Card files): its storage and its fallback chain (`:343`) go.
- `LocalizedEntry` (`Services/Runtime/Words/LocalizedEntry.cs`) and `BlockFieldReader.Pick` (`Card/Runtime/Blocks/BlockFieldReader.cs:170-182`): **migrated** to `ScopeCell` + `WordCellRule.For`, then deleted (part 3). Seven Data fields; `place`, `card`, `card-library`, `terms`, `markers` 1 → 2.
- `WallRegistrations.ConfigVersion` (`Wall/Runtime/WallData/WallRegistrations.cs:13, :18, :20`; `WallDataFiles.cs:260`): **migrated** to a version per family (part 1).
- The Card Texts table (`PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardTexts.cs`, part `w3`, `DetailCard.cs:101-107`): **replaced** by the read-only Texts check (part 2). The Languages comma list (`DetailCard.cs:119, :229-243`): **replaced** by 8.1 from rows (part 4).
- `TourStepVoice`'s serialized `audience` (`TourStepVoice.cs:31-32`): **migrated** to the profile's audience (part 1).
- **Stay:** `WallTime/Runtime/Rules/Common/TimeMath.cs:45-62` (WallTime's names, M4); `POIData.name` / `.summary` and the marker labels as plain strings (M3); 8.2 Terms' hand part `w2` (its storage shape changes only); `CardContainerSettings.reduce_motion`; the per-language boxes of the card's own Editor (M12).

Decisions (taken; do not reopen):
- No LanguageService class: `ProfileService` holds the resolved `Language` (`LanguagePick`), one resolve and one `Changed` per change.
- The phone's language comes through the existing device port (`IDeviceAppearance.Language`); the Editor's and the tests' stand-in says "" (the wall's fallback: deterministic runs).
- `WallLanguages` sits at `card_settings.langs` (the same debt as today's `card_settings.languages`); it moves with `WallConfigData`'s split (M3).
- M1's whole v1 → v2 step is turned on, all its fields (block texts, item texts, the glossary's definitions, the bar's labels, a category's names per language, a media file per language): its four frozen fixture pairs stay byte for byte and `LocalizedEntry` goes whole.
- A word lookup is by key over every domain (keys are unique in the CSV); the domain files exist for ownership.
- The importer's owner table stays `WordOwners.Lab()`; the CSV's `Domain` column is a parity check (0 differences on 1790 keys, counted by the planner).
- Every domain's word file is written at its final home; seven domains are born as a folder holding only that file (Album, Feedback, Games, Geo, Routes, SharedPlay, Stories).
- The framework's word files are read at run time through one generated list asset in the framework's existing `Services/Runtime/Resources` (the theme's pattern).
- The POI Editor's word box writes the wall's own wording; the framework's files are written only by the importer (their source is the Lab's CSV).
- This block's rewording layer is the existing family `words` (`words/card.json`, any domain's keys). `Data/words/<domain>.json` and `Data/app/words/<domain>.json` come with M2a5's record-folder family.
- A reworded cell emptied in the Editor is removed: the framework's words show again. A word shows nothing only when no layer has that language.
- A word row's label is the framework's English text (the Editor's language), its (i) the word's `where`; a row of one key keeps the index row's name.
- The word box draws exactly the index's `words` rows; nothing is drawn by owner automatically.
- A block whose required text has no words for the visitor's language and audience is left out, without a warning.
- 28 words the Lab retired but Unity's card still reads stay in `Card.words.json` as orphans until the card's block; `language_name_en` / `_pt` go now (the record holds each language's name).
- An audience's name is the word `aud_<id>`, a depth's `length_<id>` (Normal's key stays the Lab's `length_classic`); a new audience's word is born in the wall's file.
- 9.3 Publish › Words waits for the Publish tab (M2c); its data and its list are built now at 8.3.
- Tracker: one section per part, above the last.

Traps for every part:
- **The lock is long-held at night.** Do pixel-free work meanwhile; retry; never a capture, a run or an index write without it.
- **Play Mode does not migrate.** `AuthoringWallDataSource.LoadFolder` (`Wall/Runtime/WallData/WallDataSource.cs:59-72`) assembles `Data/` as it is; only the POI Editor's load migrates (`PoiEditor/Editor/Documents/WallDataStore.cs:70-87`). A bumped family is green only with LivingRoom re-saved **in the same step**. A test's wall written by `WallDataStore.WriteFolder` is at the current version; a hand-written v1 folder read without the store is not.
- **The canonical writer drops a field equal to its initializer, recursively** (`WallDataStore.cs:161`). LivingRoom's `wall.json` holds no `languages` key; it must hold no `langs` key after.
- **Services (L1) cannot read Data (L3).** `WallLanguages` compiles into `TileStories.Data` (`Services/Runtime/Data/` has the asmref) with namespace `TileStories.Services`; a rule over it lives in Wall (L4) or takes plain arguments.
- **`ThemeController` is Services.Ui (L2).** The Services-level service applies nothing; AppShell's hosts do.
- **Read `DeviceStateStore.Current` and `AppProfile.Service` at each call**, never cached: `IsolatedVisitorState` swaps them per test.
- **Never `StaticState.ResetAll` under a running wall.** A new static holder joins `AppShell/Runtime/StaticState.cs` (`:58` is `AppProfileHost`'s line) or `StaticStateGuardTests` goes red.
- **The binding guard** (`PoiEditor/Editor/Shell/EditorRowRegistry.cs:81-176`): `field` or `[EditorRow]`, never both; `options` and `source` never both; a typed `default` is a fresh record's value; a bound row's help never contains the word "Lab".
- **`EditorNotice` popups freeze an MCP run:** `EditorAutomation.Begin("mcp")` to drive the Editor.
- **Drawers are called as delegates,** never `MethodInfo.Invoke`. **CodeDom is C# 6:** split long scripts.
- **The Lab worker may be live** on `lab_src/` and `__curr_plan_tracker.md`. Read the Lab; write only `lab_src/EDITOR_INDEX.md` through `render_index.py`.
- `ctx.py Services` is over its cap (alert below): use `--focus` and `--find`.

ctx alert to copy into each report (re-read the number):
> CTX ALERT: Services over its 70000-char cap at full detail; 18 compression step(s), 3 listing(s) cut (listed in section 9).

---

## `M2a3 part 1 -- O que falta do perfil, versões por família, a língua do visitante`
GATE state left by the planner (2026-12-03): the tree compiles at bca93f2 (M2a2 part 2's CORE = green baseline); no opening test run. **Owed, your first act under the lock:** one Game-view capture + one POI Editor capture, opened; "before" prints (dark skin, 880 + 620 pt) of the scope bar, 1.1, and Detail Card › Card Container (the Languages row, Test › Preview Language).

First open:
- **Tablet, dev build:** the app opens in the tablet's language when the wall has it (a Portuguese tablet: Portuguese), else English. The card's Aa language pick still wins and holds across walls. A Fun visitor no longer sees a block tagged Expert.
- **POI Editor:** Detail Card › Test has no Preview Language row; the bar's Language pick previews in the running app. The Languages row still lists the codes. Nothing else moved.
- **Play Mode in the Editor:** opens in the wall's fallback (the stand-in device has no language).

What the builder must read first (in this order):
1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`.
2. Kit `proj_guides/_6.8_M2_Services_Kit/`: `Runtime/Rules/Words/` (all six files), `Runtime/Records/WordFile.cs`, `ShownTags.cs`, `Runtime/Data/WallLanguages.cs`, `Runtime/Rules/Scope/ScopeField.cs`; `Tests/EditMode/ServicesWordsTests.cs`, `ServicesWordImportTests.cs`, `LabWordsFixture.cs`. README §1, §3, "Decided by the Architect" item 2; PORT_MAP §3, §7.
3. M2a2's idiom: `Services/Runtime/Profile/ProfileService.cs` (whole, 158 lines), `IDeviceAppearance.cs`; `Services/Runtime/Rules/Profile/ProfileRule.cs`, `ShownRule.cs`; `Services/Runtime/Rules/Words/LanguageRule.cs`; `AppShell/Runtime/AppProfileHost.cs`, `AppDesignHost.cs:20-45`, `AppBoot.cs`, `StaticState.cs`.
4. Data files: `Wall/Runtime/WallData/WallRegistrations.cs`, `WallDataFileMap.cs`, `WallDataFiles.cs:85-130, :255-263`, `WallDocumentFamily.cs`; `PoiEditor/Editor/Documents/Migrations/WallDataMigrator.cs` (whole), `WallDataStore.cs:45-165`, `WallDocumentSet.cs`; `PoiEditor/Tests/EditMode/WallDataMigratorTests.cs` + `Data/Migrations/`.
5. The card's side: `Card/Runtime/Sheet/Screen/PoiCardHost.cs:195-260`, `Card/Runtime/Blocks/CardContextBuilder.cs`, `BlockStackBuilder.cs:60-115`, `Card/Runtime/Data/CardConfigData.cs:15-50, :393-410`, `Card/Runtime/Sheet/Screen/CardVisitorSettingsView.cs:60-95`.
6. Scope: `Services/Runtime/Rules/Scope/ScopeField.cs`, `ProfileValues.cs:40-60, :100-125`; `PoiEditor/Editor/Scope/ScopeBar.cs:1-125, :235-345`; `Services/Editor/Design/DesignRows.cs:20-37`; `TestKit/EditMode/Guards/WordCellsGuardTests.cs` (the guard form to copy).
7. The Lab: `proj_guides/_4.2_TileStories_Lab/lab_src/src/services/language.js` (whole, 104 lines); `src/core/profile.js`.
8. The index: nodes 8.1, 9.3, 1.3.3 (`s8set`); `proj_guides/_6.1_Editor_Index/render_index.py:1-70, :529-560, :633-660`. A dump helper the planner left (a reboot may clear it): `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\m2a3_index.py` (`PYTHONIOENCODING=utf-8 python m2a3_index.py 8.1 1.1`).

Traps I saw (part 1):
- **A fresh `WallLanguages` has an empty list in the kit.** Unity's initializer holds the framework's two: `en` "English", `pt` "Português (Portugal)" (locale "" = the code's default, `fallback` "" = the first, `opens_in` "phone", `near` "use"). JsonUtility keeps an initializer when the key is absent and replaces the list when present.
- **`ShownTags` is never null after a JsonUtility read:** "everyone" is its fresh value (`imp` 0, `len` "", `aud` empty), which the canonical writer drops. `BlockInstanceData.tags` at default adds no byte.
- **`ScopeField.IsWord` fields are skipped by the empty-cell list** (`ScopeField.cs:37-39`): after step 1 the bar's count on LivingRoom is unchanged. Prove the count with a planted Design field.
- **`EditorShownRule` (a node's `shown`) is not the kit's `ShownRule`** (what a visitor is shown).
- **`TourStepVoice`'s `audience` is held by the scene** (`Apps/LivingRoom/LivingRoomScene.unity:1712`, `audience: fun`): re-save the scene after the field goes; `SceneLeakGuardTests` after.
- **LivingRoom's default audience is Expert.** `TourStepVoiceSceneTests` expecting Fun's words must set the profile's audience (isolated state), never the default.
- **`.languages` has 35 reads and ~70 test uses** (`DetailCardEditorTabTests` alone 30). Swap them by script, then compile: reads → `WallLanguageRule.Codes(x.langs)`, writes → `x.langs = WallLanguageRule.Of("en", "pt")`.
- **A reader that holds only `CardSettings`** (`CardContextBuilder`, `BlockStackBuilder.cs:180`, `PoiCardSheetView.cs:417`) keeps working: the record sits on `CardSettings`.
- **`CardLanguageRule.Shown` treated a pick that is no wall language as no pick;** `LanguageRule.Resolve` does the same (`LanguageRule.cs:114-115`). A default profile's `lang` is `"phone"`.
- **`BlockFieldReader.Pick` still falls back in this part** (part 3 removes it): `BlockBindContext.FallbackLanguage` = the resolved pick's `Fallback`.
- **A stored developer-switch file may still hold `preview_language`** *(unverified: how `WallDataFiles.Assemble` treats a switch key it no longer lists)*. Test it: an old switch file loads, the key is ignored.
- **`EditorPartRegistryTests.cs:41` pins `builtBlocks`** to M1, M2.0, M2a1, M2a2: unchanged until part 4.

Index edits (yours, under the lock, the file re-read first; before the first C#):
1. Retag, nothing else:
   - node `words.languages` (8.1) `block` → `M2a3`;
   - row `words.languages.ready-for-visitors-alt-text-and-captions` `block` → `M2a5`;
   - part `s8set` of node 1.3.3 gains `block: M2a3`; row `app.screens.settings-and-you.audience-in-settings` `block` → `M2a3`;
   - node `publish.words` (9.3), its part `pub:words`, its row `publish.words.lines` → `M2c`.
2. `render_index.py`, then `--check` 0. No row added, renamed or moved.

Build (in order):
0. **GATE + index edit 1.** Acceptance: the captures opened; `--check` 0; `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests` green on the retagged index.
1. **`[Scoped(kind)]`** (carried from M2a2 step 7).
   - `Services/Runtime/Rules/Scope/ScopedAttribute.cs`: on a field; `(ScopeKind kind)` or `(params ScopeDimension[] dimensions)`.
   - On each `List<ScopeCell>` field of `TileStories.Data` that varies by the bar:
     - `KnobCells.cells` (`Services/Runtime/Data/AppDesignSettings.cs:45`): Design;
     - `Guide/Runtime/Data/GuideScript.cs:37, :40` (`text`, `more`): Words; `:54` (`on_wall_word`): Ui;
     - WallTime's names (`TimeAxisDefinition.cs:18`, `TimeHighlight.cs:13-14, :47-50`, `TimeStop.cs:19-20, :39`): read each comment: one text per language = Ui; per language and audience = Words;
     - `GuideDocument.cs:38` (`device`, keyed by language): `ScopeDimension.Lang`.
   - Allow-listed with their reason (keyed by something the bar does not hold): `GuideDocument.cs:57` (`ids`), `:78` (`kind_rules`), `:125` (`policies`).
   - The Editor reads the attributes once (`TypeCache.GetFieldsWithAttribute`) into `ScopeDeclarations`. One generic provider joins `ScopeBar.FieldSources` (`PoiEditor/Editor/Scope/ScopeBar.cs:50-51`): it walks the window's documents and yields a `ScopeFieldValue` for every declared field that is set; a type whose owner registered its own provider (the theme's knobs, `DesignRows.cs:22-37`) is skipped.
   - Acceptance: a guard (the `WordCellsGuardTests` form): every `List<ScopeCell>` Data field is declared or allow-listed with its reason; a planted undeclared field handed in is red once; > 0 scanned. The bar counts a planted Design field's empty cells through the generic provider; LivingRoom's count is unchanged.
2. **What shows: the first readers** (carried from M2a2 step 6).
   - `BlockInstanceData.tags` (`ShownTags`; `Card/Runtime/Data/CardConfigData.cs:395-408`). No Editor widget this block.
   - `BlockStackBuilder.Build` (`Card/Runtime/Blocks/BlockStackBuilder.cs:71`) gains the visitor's `ScopeOptions` (null = the author's view: every block). A block `ShownRule.IsShown` refuses is left out, never in `Skipped` (no warning).
   - `PoiCardHost.Show` (`Card/Runtime/Sheet/Screen/PoiCardHost.cs:201`) hands in `AppProfile.Service.Resolved.Options.ToScope(language)`; the open card rebinds when the audience or the depth moves (`:254-257` compares the language and Reduce today).
   - `TourStepVoice` says the profile's audience's cell (`Guide/Runtime/Tour/Screen/TourStepVoice.cs:68`); the field at `:31-32` is deleted; the scene re-saved.
   - Acceptance (PlayMode, LivingRoom, a test-owned copy of the config, never the wall's content): a block tagged Expert is absent for Fun and present for Expert; a Deep-only block is absent on Normal; the tour step says Fun's words for Fun; LivingRoom's place files are byte-identical after open + Save.
3. **A version per family** (no bump in this step).
   - `WallRegistrations.ConfigVersion` → `VersionOf(family id)` from one table, every family 1; used at `WallRegistrations.cs:18, :20` and by `WallDataFiles.Header` (`Wall/Runtime/WallData/WallDataFiles.cs:257-263`).
   - `WallDataMigrator` (`PoiEditor/Editor/Documents/Migrations/WallDataMigrator.cs:19-36`): steps registered per (family, from version); `Migrate` runs a family's own steps in order; a missing step throws naming the family, as `:32` does. A `MigrationContext` (the wall's languages, the app's audiences) replaces the two optional lists at `:26-27`.
   - M1's step (`LocalizedListsToCells.Apply`, `:62-79`) stays built and tested, registered for no family yet.
   - `WallDataStore.LoadAuthoring` (`PoiEditor/Editor/Documents/WallDataStore.cs:47-98`): `wall.json` first (its languages), then `app/profiles.json`'s audiences when the wall has the file, then the other files with that context.
   - Acceptance: every family still writes version 1; LivingRoom byte-identical after open + Save; `WallDataMigratorTests`' four pairs green; a planted family at version 2 with a planted step migrates only its own files; a file of a family with no step is refused with the family's name.
4. **Place the kit's words part** (namespaces only).
   - `Runtime/Rules/Words/{WordCellRule,LanguagePacks,FormatRule,WordCsvRule,WordImportRule}.cs` → `Services/Runtime/Rules/Words/`; `Runtime/Records/WordFile.cs` → `Services/Runtime/Records/`; `Runtime/Data/WallLanguages.cs` → `Services/Runtime/Data/` (plus the initializer above: list it in the report for the kit to mirror); `Editor/Words/{WordOwners,WordImportShell}.cs` → `Services/Editor/Words/`.
   - Tests: `ServicesWordsTests` (9), `ServicesWordImportTests` (9), `LabWordsFixture` → `Services/Tests/EditMode/`.
   - `TourLineRule.Says` (`Guide/Runtime/Tour/TourLineRule.cs:19-34`): its own `Cell` → `WordCellRule.Cell` (its comment at `:13` asks for it). Same results: `TourLineRuleTests` unchanged.
   - Acceptance: compiles; the 18 green in Unity; `RulePurityTests`, `DataInertTests` green; the grep that no placed type name existed before, listed (the planner's grep on 2026-12-03 found none defined).
5. **The wall's languages as a record.** Finished or reverted, never half.
   - `CardSettings.languages` → `CardSettings.langs` (`WallLanguages`); file key `new WallDataKey("langs", "card_settings.langs")` (`WallDataFileMap.cs:67`); family `wall` → version 2.
   - Step (wall, 1): `languages: [codes]` → `langs: { list: [{code, name}] }`, each name from the Editor's list; a file with no `languages` gets no `langs`.
   - `Services/Editor/Words/LanguageNames.cs`: code → its own name, the 28 of `lab_src/src/services/language.js:11-17`. Editor only (the migration, part 4's Add).
   - `Wall/Runtime/Rules/WallLanguageRule.cs` (pure): `Codes(langs)` (blanks and repeats dropped, in order), `Options(langs)` (`LanguageOption` list), `Of(params string[] codes)`, `NameOf(langs, code)` (its name, else the code in capitals), `OpensIn(langs)`, `Near(langs)`.
   - Readers by group, each on `WallLanguageRule`:
     - Card: `CardContextBuilder.cs:17, :34`; `BlockStackBuilder.cs:180`; `PoiCardSheetView.cs:417`; `Card/Dev/CardGalleryDefinitions.cs:213`, `CardGalleryHarness.cs:166`, `CardNavGalleryDefinitions.cs:132`;
     - Guide, WallTime: `TourStepVoice.cs:65`; `TimeControlView.cs:70`;
     - Editor documents: `PoiEditor/Editor/Documents/WallDocumentSet.cs:35`; `Documents/Validation/WallDataValidator.cs:199`; `Documents/Migrations/WallDataMigrator.cs:33`;
     - Editor partials: `BlockFieldDrawer.cs:38`; `BlockTemplates.cs:114`; `CardGlossary.cs:22`; `CardNavigation.cs:211`; `CardNavigationBar.cs:313`; `CardTexts.cs:29`; `MarkerConfig/MarkerDesign.cs:109`; `Places/CardContent.cs:120, :141, :291-294`; `DetailCard.cs:181-193, :232-240`.
   - The Languages comma row (`DetailCard.cs:119, :229-243`) stays until part 4: it edits the codes of `langs.list` (a new code takes its name from `LanguageNames`).
   - The card's language buttons (`CardVisitorSettingsView.cs:64-74, :88-93`) name each language by the record's name; `CardStrings.Keys.LanguageNameEn` / `LanguageNamePt` and their two rows of `CardStrings.asset` are deleted.
   - LivingRoom's `wall.json` re-saved; a new fixture pair `wall_v1` / `wall_v2` (`languages: ["pt", "en"]`).
   - Acceptance: the pair byte for byte; a v1 wall with `["pt", "en"]` opens, Saves: `langs.list` = pt, en with their names, no `languages` key; LivingRoom's `wall.json` differs only by `"version": 2`; `WallDataBakeTests`, `WallDataFilesTests`, `WallDataValidatorTests` green; the card's language list shows the names.
6. **The language, resolved once.** Finished or reverted, never half.
   - `IDeviceAppearance.Language` (a BCP-47 tag; `Services/Runtime/Profile/IDeviceAppearance.cs:9-16`): Android reads `java.util.Locale.getDefault().toLanguageTag()` (the form of `:53-67`); the stand-in says "" unless a test sets it.
   - `ProfileService` (`Services/Runtime/Profile/ProfileService.cs`): a `Func<LanguageContext>` handed in (the wall's `LanguageOption` list, fallback, Opens in, Another region, the phone's tag); `Language` (`LanguagePick`) resolved inside `Resolve()` (`:132-138`) by `LanguageRule.Resolve(profile.lang, …)`; `Scope` = `Resolved.Options.ToScope(Language.Lang)`; `Defaults()` (`:86-87`) takes the wall's Opens in and fallback in place of the constants.
   - `AppProfileHost.UseLanguages(WallLanguages)` (`AppShell/Runtime/AppProfileHost.cs`), fed where the wall's design arrives (`AppDesignHost.cs:41`) and by the live push; it refreshes.
   - Readers: `PoiCardHost.cs:205-206` (the resolved language; `:257` compares it); `CardContextBuilder.Languages` (`:15-19`) deleted; `TourStepVoice.cs:65`; `TimeControlView.cs:70-71`; `StudySession.Lang` (`Services/Runtime/Study/StudySession.cs:29, :107`) set from the service at the session's start, no longer by the card (`PoiCardHost.cs:225`).
   - `CardLanguageRule` and its fixture deleted; its `BlockFieldReader.Pick` cases (`CardLanguageRuleTests.cs:63-115`) move to a `BlockFieldReader` fixture until part 3.
   - `preview_language` deleted with its row, its switch path, its build guard line; its pins rewritten on the bar's Language pick: `DetailCardEditorTabTests.cs:2270-2310`, `LiveSyncFieldMatrixTests.cs:236`, `WallDataBakeTests.cs:135`, `CardContextBuilderTests.cs:39-45`, `PoiCardLanguageSceneTests.cs:153-162`.
   - Acceptance (EditMode, a memory store, a wall with en then pt):
     - no pick, the phone `pt-PT` → pt, why Phone; `pt-BR` → pt, why PhoneOtherRegion; Another region = fallback → en; Opens in = fallback → en; the phone "" → en;
     - a pick `en` wins; a pick the wall dropped counts as no pick;
     - one resolve and one `Changed` per change; New visitor gives the phone's language again.
   - Acceptance (PlayMode, LivingRoom): the card opens in the fallback; the Aa pick switches it and holds on another place; a bar pick previews; `session start` holds the resolved language.

LOOK:
- Prints, dark skin, 880 + 620 pt: Detail Card › Card Container before / after (Preview Language gone, nothing shifted); the bar with a Language pick while Play runs.
- Game view: the card in EN and in PT; a Fun visitor's card beside an Expert's on a test place with a tagged block.
- Good means: no gap where the row was; no clipped label; the tagged block's absence leaves no empty frame.
- The walk table (action or row | variant | format | print | verdict | fixed or open) goes in the report; no test of a step before its walk is good.

TEST PLAN:
- Baseline: none.
- Feature, per step:
  - 0: `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests`, `render_index.py --check`;
  - 1: the declarations guard, `ScopeBarTests`, `ServicesScopeDeclarationTests`, `WordCellsGuardTests`;
  - 2: the shown flow (PlayMode), `TourLineRuleTests`, `TourStepVoiceSceneTests`, `BlockStackBuilderTests`, `SceneLeakGuardTests`;
  - 3: `WallDataMigratorTests`, `WallDataStoreTests`, `WallDataFilesTests`, `WallDocumentFamilyTests`, `WallDataBakeTests`;
  - 4: the two kit fixtures, `RulePurityTests`, `DataInertTests`, `TourLineRuleTests`;
  - 5: the wall pair, `WallDataFileMapTests`, `WallDataValidatorTests`, `DetailCardEditorTabTests`, `NavigationBarEditorTabTests`, `TaxonomyRowIdentityTests`, `ScopeBarTests`, `CardContextBuilderTests`, `CardSettingsGalleryTests`, `LiveSyncFieldMatrixTests`;
  - 6: `ProfileServiceTests`, `AppProfileHostTests`, `ServicesLanguageRuleTests`, `PoiCardLanguageSceneTests`, `PoiCardPortugueseTests`, `StudySceneTests`, `DevFeatureBuildGuardTests`, `StaticStateGuardTests`, `TimeControlSceneTests`.
- End: **one CORE** (`Core` PlayMode, then full EditMode). Shared ground: the wall's file map and versions, the profile service, the card's bind.
- Gates: zero failures; new tests present by name, each seen red once; `persistentDataPath` untouched; captures opened and judged; times per run. FULL = the Architect's night run.

Stop when: 0-6 built, every acceptance shown, CORE green. **Budget stop order:** 0 → 1 → 2 → 3 → 4 → 5 → 6. Past ~450 k tokens, hand off 6 (part 2's first step). Steps 5 and 6 are each finished or reverted, never half.

Docs:
- `proj_guides/DOMAIN_TEMPLATE.md`: a domain that needs the visitor's language asks `AppProfile.Service.Language`, never the wall's list; a cell field of a Data record carries `[Scoped]`.
- File headers; `tools/notes.tsv` for `Services/Runtime/Rules/Words`, `Services/Editor/Words`, `Wall/Runtime/Rules`; `ctx.py --check`.
- Proposed lines in the report (the Architect edits): `_6.0` §3 (`wall.json` 2 holds `langs`; a version per family); kit `WallLanguages`' initializer; kit README question 4 closed.

Out: the "· Phone" tag and 8.1's rows (part 4); the word files and `CardStrings`' storage (part 2); block texts as cells (part 3). Paid calls: none. Git: none.

WORKER MODEL: Opus + high. Hard wiring: a file family's migration, a 100-site reader swap, the language's one path. SUBAGENTS: Unity single owner; at most one read-only (the readers of `.languages` and of `CardLanguageRule`, as a table file:line → new call), Sonnet + medium.
Report: the round-close template + the walk table; the declared-field table (field | kind or allow-list reason); the wall pair's before / after; each guard's planted case; the `.languages` swap's count; exact paths; a one-line commit message. System notes: no.

---

## `M2a3 part 2 -- As palavras da interface: importador, ficheiros por domínio, serviço de palavras`
GATE state: part 1 committed and its CORE green. **Owed, your first act under the lock:** one Game-view capture + one POI Editor capture; "before" prints of 8.3 Texts check (the Card Texts table) and of the card's Aa panel in EN and PT.

First open:
- **Tablet, dev build:** every label reads as before in EN and PT. A label with no words in the visitor's language shows nothing (none today on LivingRoom).
- **Project:** `Assets/Framework/<Domain>/Runtime/Words/<Domain>.words.json`, 15 files, 1790 words + 33 kept orphans; seven new domain folders hold only their file. `CardStrings.asset` and LivingRoom's strings asset are gone; `Apps/LivingRoom/Data/words/card.json` holds LivingRoom's five words.
- **POI Editor › Tools › TileStories › Import Lab words:** a second run changes nothing.
- **8 Languages & Terms › 8.3 Texts check:** a read-only list: words n of m per language, then every word with no text, by domain and element. No boxes.

What the builder must read first:
1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`.
2. Kit: `Runtime/Rules/Words/WordImportRule.cs` (whole, 342 lines), `WordCsvRule.cs`, `WordCellRule.cs`; `Runtime/Records/WordFile.cs`; `Editor/Words/WordImportShell.cs`, `WordOwners.cs`; `_compile_check/split_words.sh`, `SplitRunner.cs`; `WORDS_SPLIT_REPORT.md`. README §7.1, §7.3-§7.5 (questions 13, 15, 16), §7.7; PORT_MAP §15, §20.
3. Today's words: `Services/Runtime/Words/CardStrings.cs:13-20, :290-382`, `CardStringTable.cs`, `CardStringSources.cs`; `Card/Runtime/Blocks/CardContextBuilder.cs`; `Apps/LivingRoom/Scripts/LivingRoomBlocks.cs`, `LivingRoomCardTexts.cs`.
4. Part 1's idiom: `Services/Runtime/Profile/ProfileService.cs:144-157` (`AppProfile`), `AppShell/Runtime/AppProfileHost.cs`, `AppBoot.cs`, `AppShell/Editor/AppStateEditorBoot.cs`, `StaticState.cs`.
5. The theme's load by name: `Services/Runtime/Ui/Theme/ThemeController.cs:40-55`; `TestKit/EditMode/Guards/NoNewResourcesFolderTests.cs:16-30`.
6. The wall's words family: `Wall/Runtime/WallData/WallDataFileMap.cs:81`; `Card/Runtime/Data/CardConfigData.cs:36-38`; part 1's migrator steps.
7. The readers to move: `Guide/Runtime/Tour/Screen/TourStepVoice.cs:20-70`; `WallTime/Runtime/Control/Screen/TimeControlView.cs:20-30, :65-75, :255-262`; `Guide/Editor/VoicePackImporter.cs:55-80`; `Services/Editor/Fonts/ShippedTextCharacters.cs`; `PoiEditor/Editor/DetailCard/POIEditorToolWindow.CardTexts.cs`, `DetailCard.cs:92-107`; `PoiEditor/Editor/LivePlayModeConfig/LivePlayModeCardApplier.cs`.
8. The Lab: `lab_src/ui_words.csv` (its header and ten rows), `lab_src/tools/words_csv.js`, `src/editor/words-tab.js:1-47` (the one list of words and what "empty" means).

Traps I saw (part 2):
- **The CSV has six columns now** (`Key, Id, Shared Comments, English(en), Portuguese(pt), Domain`; 2101 rows, 1790 keys, 311 audience rows, 156 owners, 0 empty texts; counted on 2026-12-03). `WordCsvRule.Parse` reads columns by header, so the sixth is ignored: keep it so.
- **The split script takes the committed Lab** (`git archive HEAD`) and compiles the kit's whole `Runtime/` + `Editor/`, K4's uncommitted files included *(unverified that they compile together; K4's README says its tests pass)*. Its report's title holds a literal commit id (`SplitRunner.cs:44`): say so, do not edit the kit.
- **Expected split:** Album 102, AppShell 111, Card 288, DevTools 82, Feedback 58, Find 52, Games 106, Geo 70, Guide 510, Routes 121, Services 28, SharedPlay 17, Stories 94, Wall 36, WallTime 115 = 1790; 0 unowned; 7160 reads, 0 differ.
- **Unity's 177 card words and the CSV agree:** 142 shared keys hold the same EN and PT text (plus `media_unavailable` in Services, `mascot_called` in Guide); 33 the CSV lacks. No conflict is expected: any conflict in the report is a finding.
- **A word with an audience row holds one cell per audience** (`en|expert`, `en|fun`): the audiences handed to the importer are a fresh `ProfilesDefinition`'s ids.
- **`WordCellRule.For` gives the key only when no entry exists;** an entry with no cell for the language gives "".
- **Seven domains have no folder yet.** `DomainShapeTests` skips a folder with no runtime asmdef (`DomainShapeTests.cs:84-89`); `ctx.py --check` and `DomainCategoryGuardTests` *(unverified)*: run them in step 1 and add `tools/notes.tsv` lines if asked.
- **The framework's Resources folder is allow-listed by folder** (`NoNewResourcesFolderTests.cs:28`): a new file inside passes; a new folder elsewhere does not.
- **Three scenes hold `CardStrings.asset`'s guid** (`d7a0473454ee7e24588c88b2d1b18b1f`): `Apps/LivingRoom/LivingRoomScene.unity`, `Card/Dev/CardGallery/CardGalleryScene.unity`, `Card/Dev/CardNavGallery/CardNavGalleryScene.unity`. Re-save each after the serialized fields go; `LivingRoomSceneWiringTests` after.
- **`ShippedTextCharacters` feeds the font atlas.** With 15 files the collected set may grow: `ShippedTextGlyphTests` then goes red. Rebuild the atlas by its own menu under the lock; list the added characters.
- **Capture the old answers before deleting the asset:** step 3's proof compares against a frozen list.
- **`CardStrings.FallbackLanguage` still has callers** (`NavBarRule.cs:166`, `ActionsRule.cs:65`): it stays until part 3.
- **JsonUtility must read `WordFileJson.Write`'s file back** (nested `cells` and `lab`): kit README §7.7 leaves it to Unity.

Build (in order):
1. **The importer, run.**
   - (a) Outside Unity, under the lock: `bash proj_guides/_6.8_M2_Services_Kit/_compile_check/split_words.sh <scratch folder>`. Acceptance: the expected split above; `WORDS_SPLIT_REPORT.md` refreshed.
   - (b) Seed Unity's own words the CSV lacks, once, by a throwaway script (no shipped code), each with its asset's `where` and its EN and PT cells:
     - into `Card/Runtime/Words/Card.words.json`: the 28 retired keys the card still reads (`visitor_settings`, `settings_appearance`, the ten `family_*`, the six `format_*`, the nine `kind_*` of the list in kit README §7.5 question 15, `nav_more`);
     - into `WallTime/Runtime/Words/WallTime.words.json`: `time_open`, `time_home`, `time_done`, `time_chip`, `time_chip_back`.
   - (c) `Services/Editor/Words/WordImportMenu.cs`: Tools › TileStories › Import Lab words, over `WordImportShell.Run` (CSV `proj_guides/_4.2_TileStories_Lab/lab_src/ui_words.csv`; `readFile` = `JsonUtility.FromJson<WordFile>`; owners `WordOwners.Lab()`); one `AssetDatabase.Refresh`; the report at `TileStories/TestEvidence/Words/import_report.md` and as a notice naming words and domains. Never at Play, never in a build.
   - (d) `Services/Runtime/Words/WordFileSet.cs` (a ScriptableObject: the word files as `TextAsset`s) and its asset `Services/Runtime/Resources/TileStories/Words/Words.asset`, rebuilt by the importer from every `Assets/Framework/*/Runtime/Words/*.words.json`.
   - Acceptance:
     - 15 files; the report's table = the split's, plus Card 28 and WallTime 5 orphans, 0 conflicts, 0 unowned;
     - a second run changes no byte (a hash per file, before and after, in the report);
     - each file read back by JsonUtility and written again is the same bytes;
     - every row's domain = the CSV's `Domain` column (the test reads the column itself);
     - the set lists every word file (a guard; a planted missing file handed in is red once).
2. **The word service.**
   - `Services/Runtime/Words/WordTable.cs` (plain C#): the layers in order, the wall's entries then the framework's files. `Get(key, lang, audience)`: the first layer whose entry holds words in that language's cell for that audience (`WordCellRule.Cell`); none → ""; no layer holds the key → the key, with one dev warning per key. Never another language. `Has`, `Entry(key)` (domain, owner, where), `Keys`.
   - `Services/Runtime/Words/AppWords.cs` (as `AppProfile`, a StaticState entry): `Table`; `Get(key)` at `AppProfile.Service.Language.Lang` and `.Resolved.Options.Audience`; `Changed` when the table, the language or the audience moved.
   - `AppShell/Runtime/AppWordsHost.cs`: `Compose()` at boot after `AppProfileHost.Compose()` (`AppBoot.cs:19`) and in `AppStateEditorBoot.cs:16`; loads the set by name; `UseWallWords(entries)` where the wall's config arrives and on a live push.
   - The wall's words file: family `words` (`words/card.json`) → version 2; `card_settings.strings` (`CardConfigData.cs:38`) becomes `List<WordEntry>`. Step (words, 1): each `{key, text: [{lang, value}]}` → `{key, cells: [{key: lang, value}]}`, an empty value writes no cell. A new fixture pair.
   - LivingRoom's five words (`living_room_object_*`, `living_room_kind_size_comparison`) → `Apps/LivingRoom/Data/words/card.json`, written through the store.
   - `Services/Runtime/Rules/Words/WordCoverageRule.cs` (pure, new; no kit rule exists: its tests are written here and listed for the kit): `Missing(entries, languages, audiences)` = every required cell with no words (an interface word: each language; a word in audience cells: each language × audience); `Counts` per language (have, all).
   - Acceptance (EditMode): the wall's wording wins over the framework's, same language only (a wall's `pt` never answers `en`); blank = nothing; unknown key = the key; a word in audience cells reads its audience's; one `Changed` per change; the words pair byte for byte; `StaticStateGuardTests` green.
3. **The readers move.** Finished or reverted, never half.
   - First, freeze today's answers: every `CardStrings.Keys.All` key in EN and PT, and LivingRoom's five, into `Services/Tests/EditMode/Data/card_strings_before.json`.
   - `CardStrings` keeps `Keys` and `Get(key)`; built from the table, a language and an audience; its chain at `CardStrings.cs:343` and its three lists go.
   - `CardContextBuilder.Build` (`Card/Runtime/Blocks/CardContextBuilder.cs:29-44`) takes the table in place of the two word lists.
   - Deleted: `CardStringTable.cs`, `CardStrings.asset`, `CardStringEntry.cs`, `CardStringSources.cs`, `FrameworkPaths.CardStrings` (`Services/Runtime/Paths/FrameworkPaths.cs:61`), LivingRoom's asset and its registration (`Apps/LivingRoom/Scripts/LivingRoomBlocks.cs:32-42`), `TestKit/EditMode/CardStringTableChecks.cs` (its check becomes: every `CardStrings.Keys.All` key is a word of the composed table).
   - Serialized fields removed, scenes re-saved: `PoiCardHost.cs:39-43, :86`; `Card/Dev/CardGalleryHarness.cs:21-27, :46`; `TourStepVoice.cs:25-26`; `TimeControlView.cs:24-25`.
   - On the table: `TourStepVoice.cs:66-67`; `TimeControlView.cs:260`; `VoicePackImporter.cs:64, :77`; `ShippedTextCharacters.cs:20-21, :36-42` (every framework word file + each wall's words file); `LivePlayModeCardApplier` (the wall's words push).
   - Part `w3` (`DetailCard.cs:101-107`; `POIEditorToolWindow.CardTexts.cs` rewritten): the read-only Texts check. One line per language ("EN · words n of m"); then each missing word as "Card › Close button · PT" (the domain; the index part's name when the word's owner is an index part, else its `where`, cut short; the language; the audience when it has one). No box, no table of every word.
   - Acceptance:
     - every frozen key reads its former EN and PT text through `CardStrings.Get`; LivingRoom's five too (the Size comparison gallery);
     - PlayMode: the card in EN and PT, the tour's `{name}`, the time control's words;
     - no `CardStringTable` or `CardStringSources` name left (grep in the report);
     - `ShippedTextGlyphTests` green (the atlas rebuilt if it grew).
4. **No fallback: the proof and the list.**
   - A word with only `en`, read in `pt`, is "" (an interface word of a framework file, a wall's rewording); the old chain's three cases in `CardStringsTests` are inverted on purpose.
   - The interface words that go empty on LivingRoom (en, pt × expert, fun): `WordCoverageRule.Missing` over the composed table. Expected 0: asserted, and the list printed in the report.

LOOK:
- Prints, dark skin, 880 + 620 pt: 8.3 before (the table) and after (the list), with a test wall that lacks ten words in PT; the import notice.
- Game view: the card's Aa panel, a quiz block, the time control, in EN and PT, before and after: no label changed.
- Good means: the list reads as names, never keys or ids; long `where` texts cut with an ellipsis, none wrapped mid-line; the count line obvious; no leftover "Card Texts" title.

TEST PLAN:
- Baseline: none.
- Feature, per step:
  - 1: the importer fixture (run, re-run, read-back, the column parity, the set guard), `ServicesWordImportTests`, `DomainShapeTests`, `DomainCategoryGuardTests`, `NoNewResourcesFolderTests`, `ctx.py --check`;
  - 2: the table fixture, the coverage fixture, the words pair, `WallDataMigratorTests`, `WallDataFilesTests`, `StaticStateGuardTests`, `CompositionRootGuardTests`, `LivePushFamiliesTests`;
  - 3: `CardStringsTests`, `FamilyIconAndWordsTests`, `CardContextBuilderTests`, `LivingRoomBlocksTests`, `LivingRoomSceneWiringTests`, `SizeComparisonGalleryTests`, `VoicePackImporterTests`, `TourStepVoiceSceneTests`, `TimeControlSceneTests`, `ShippedTextGlyphTests`, `DetailCardEditorTabTests` (its Card Texts cases), `PoiCardSceneTests`, `PoiCardLiveUpdateTests`, `SceneLeakGuardTests`;
  - 4: the no-fallback fixture.
- End: **one CORE**. Shared ground: every label of every screen, boot's composition, the wall's words family.
- Gates: as part 1.

Stop when: 1-4 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 3 → 4. Step 3 is finished or reverted, never half; past ~450 k tokens hand off 4 (part 3's step 0).

Docs:
- `proj_guides/DOMAIN_TEMPLATE.md`: a domain's labels = its `<Domain>.words.json` (the importer writes it) + `AppWords.Get(key)`; a wall-only word lives in the wall's words file.
- File headers; `tools/notes.tsv` for `Services/Runtime/Words`, the seven new domain folders, `<Domain>/Runtime/Words`; `ctx.py --check`.
- Proposed lines in the report: `_6.0` §3 (the framework's word files' run-time path; the rewording layer this block has); kit README §7.5 questions 13, 15 closed; `WordCoverageRule` for the kit.

Out: the word box and every Editor row of words (part 4); block texts (part 3); per-domain and app-scope rewording files (M2a5); the translator's export / import (M2c). Paid calls: none. Git: none.

WORKER MODEL: Fable + high. Shared patterns every later block copies: the word service and `AppWords`, the importer's run, a domain's word file. SUBAGENTS: Unity single owner; at most one read-only (every construction of `CardStrings` and every reader of the two tables, file:line), Sonnet + medium.
Report: the round-close template + the walk table; the import report's table; the hash list of the two runs; the orphan list; the frozen-answers proof; each guard's planted case; exact paths; a one-line commit message. System notes: no.

---

## `M2a3 part 3 -- Os textos do cartão em células`
GATE state: part 2 committed and its CORE green. **Owed, your first act under the lock:** one Game-view capture + one POI Editor capture; "before" prints of a LivingRoom card in EN and PT (lamp, painting) and of Places › a POI › Card › a text block's fields.

First open:
- **Tablet, dev build:** a card reads as before in the language its texts were written in. In a language a text was never written in, that text shows nothing; a block whose required text is missing in that language is left out (before: the other language stood in).
- **Files:** LivingRoom's 26 places, `terms.json`, `card.json` and `markers.json` are version 2; each text is cells (`en|expert`, `en|fun`, …).
- **POI Editor:** the card's text boxes look as before; they edit the scope bar's audience.

What the builder must read first:
1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`.
2. `PoiEditor/Editor/Documents/Migrations/WallDataMigrator.cs` (whole: M1's step and its field table at `:49-59`); `PoiEditor/Tests/EditMode/WallDataMigratorTests.cs`; the four pairs in `PoiEditor/Tests/EditMode/Data/Migrations/`.
3. `Card/Runtime/Blocks/BlockFieldReader.cs` (whole, 202 lines); `BlockStackBuilder.cs:60-115, :175-210`; `Card/Runtime/Data/CardConfigData.cs:276-320, :393-446`; `Card/Runtime/Sheet/Screen/IBlockView.cs` (`BlockBindContext`).
4. Services: `Rules/Words/WordCellRule.cs`; `Rules/Scope/ScopeField.cs`; part 1's `ScopedAttribute` and its guard.
5. The Editor's writers: `PoiEditor/Editor/DetailCard/POIEditorToolWindow.BlockFieldDrawer.cs:30-45, :80-90, :200-210, :280-310`, `BlockFieldDrawer.Assets.cs:80-97`; `PoiEditor/Editor/Scope/ScopeBar.cs:466-487` (`ScopeBarPrefs`).
6. Fixtures: `TestKit/EditMode/PaintingStory.cs:95-170`, `TextChecks.cs:50-70`; `Card/Dev/CardGalleryDefinitions.cs:255-270`.
7. `TestKit/EditMode/Guards/WordCellsGuardTests.cs:18-65`.
8. Kit PORT_MAP §7 (the row on `BlockFieldReader.Pick`: "a decided behaviour change").

Traps I saw (part 3):
- **Size:** `new BlockFieldReader(` 76 sites in 55 files + 61 in 27 test files; `FallbackLanguage` 57 uses in 45 files + 18 in 9 test files; `LocalizedEntry` in 30 test files. Change the reader's signature to a new type so the compiler lists every site; swap by script, then compile.
- **M1's step converts by (record type, field name)** through the current model's types (`WallDataMigrator.cs:69-99`): it keeps working after the fields change type, because their names do not change.
- **Do not change the four frozen pairs.** If a pair goes red, the step's inputs are wrong (languages, audiences), not the pair.
- **`card-library.json` holds blocks too** (`BlockTemplateData.block`, `CardConfigData.cs:127-135`): it bumps with `place`. LivingRoom has no such file.
- **The header block is built from the place's plain name** (`BlockStackBuilder.cs:180-188`: one entry in the wall's first language, read by fallback today). Without fallback it must hold a cell for every wall language (key `<lang>`; a language cell is read by every audience).
- **`WordCellRule.Set` writes a language cell (`en`) for a word that has no audience cells yet,** and the audience's cell once it has them: a new text is for every audience until an author splits it. Keep the kit's rule.
- **Some card tests assert the fallback** (`PoiCardPortugueseTests`, `PoiCardLanguageSceneTests`, the cases moved in part 1 step 6): they change on purpose; list each in the report.
- **Open + Save of LivingRoom is the migration:** do it once, through the POI Editor's own load and Save, then again to prove no byte moves.
- **`TimeMath` and WallTime's names stay** (M4): do not fold them in.
- **Whether the Lab leaves such a block out or draws it empty was not verified;** the rule here is decided: left out.

Build (in order):
0. **Freeze the before.** A fixture file `PoiEditor/Tests/EditMode/Data/Words/livingroom_texts_v1.json`: for every LivingRoom place, block, field and item, the stored `{lang, value}` entries and what today's reader shows in EN and in PT. Written once, under the lock, before any type changes.
1. **Cells.** Finished or reverted, never half.
   - Types → `List<ScopeCell>`: `BlockFieldValue.text` (`CardConfigData.cs:415`), `.asset_by_language` (`:422`); `BlockItemFieldValue.text` (`:439`), `.asset_by_language` (`:444`); `CardNavBarItem.label` (`:286`); `GlossaryEntry.definition` (`:316`); `CategoryStyleEntry.label_by_language` (`Wall/Runtime/Data/WallConfigData.cs:401`). `LocalizedEntry.cs` deleted.
   - Each carries `[Scoped]`: Words for the two `text`, `definition`, `label` (M1's table: Language × Audience); `ScopeDimension.Lang` for the two `asset_by_language` and `label_by_language`.
   - Versions → 2 with M1's step registered: `place`, `card`, `card-library`, `terms`, `markers`. Its `CardStringEntry` line (`WallDataMigrator.cs:58`) left with part 2.
   - The reader:
     - `WordAt` (Services; a language and an audience); `BlockBindContext.Audience` joins `Language`; `FallbackLanguage` is deleted from the context and from `CardStrings`;
     - `BlockFieldReader(instance, WordAt)` (`:17`); `Text`, `ItemText` (`:24, :49`) = `WordCellRule.For`; `Pick` (`:170-182`) deleted;
     - `AssetFor` (`:64-70`): the language's own cell, else the shared file (the same rule);
     - `HasContent`, `HasItemContent` (`:96, :137`): any cell with words (the author's view).
   - `BlockStackBuilder.Build` (`:71`), given the visitor's options: a required text counts only when its cell for that language and audience has words; else the block is left out, never in `Skipped`.
   - Other readers: `Card/Runtime/Blocks/CardGlossary.cs:26`; `Card/Runtime/Rules/Navigation/NavBarRule.cs:25-33, :166`; `Card/Runtime/Rules/Blocks/ActionsRule.cs:65`; `Card/Runtime/Elements/ElementRow.cs:92-94, :158-166, :183-185`; `Card/Runtime/Rules/Elements/ElementRules.cs:125`; `BlockStackBuilder.cs:206-207`; `Wall/Runtime/Rules/TaxonomyNames.cs:17`.
   - The Editor's writers keep their per-language boxes (the card's Editor is M12's); each reads and writes its language's cell at the bar's audience through `WordCellRule.Cell` / `.Set` (fill = `ScopeBarPrefs.FillsEveryone`); a Language-only list writes key `<lang>`: `BlockFieldDrawer.cs:38, :87-88, :205-206, :285-308`; `BlockFieldDrawer.Assets.cs:84-96`; `CardGlossary.cs:48`; `CardNavigationBar.cs:149`; `MarkerConfig/MarkerDesign.cs:104-132`; `Places/ElementRowEditor.cs:186-193`; `Places/ComposedBlock.cs:605`; `Places/CardContent.cs:120, :291-294`.
   - Galleries and fixtures: `Card/Dev/CardGalleryDefinitions.cs:261-269`, `CardGalleryDefinitions.Story.cs:251`, `CardNavGalleryDefinitions.cs:145`; `TestKit/EditMode/PaintingStory.cs:102-165`; `TextChecks.cs:53-65`.
   - `WordCellsGuardTests.cs:20-35`: the seven lines of these fields deleted (shrink-only); `IsLangValueList` (`:40`) goes with the type, the planted record keeps a shape of its own.
   - LivingRoom opened and Saved: 26 places, `terms.json`, `card.json`, `markers.json` at version 2.
   - Acceptance:
     - the four frozen pairs byte for byte through the registered steps;
     - against step 0's file: every text reads the same in each language it was written in, for Expert and for Fun;
     - the cells that are empty where the old chain stood in = the declared list (place › block › field › language), printed in the report, its count pinned by a test;
     - LivingRoom opened and Saved a second time: no byte moves; the bake green;
     - no `LocalizedEntry`, `Pick(` on a text, or `FallbackLanguage` left (grep in the report).
2. **The visitor's side.**
   - Acceptance (PlayMode, LivingRoom + a test-owned copy):
     - the card in EN and in PT shows what it showed for texts written in that language;
     - a block with an EN-only required text is absent for a PT visitor, with no empty frame and no warning;
     - a text given a Fun cell of its own shows it to Fun, the other to Expert;
     - the Aa language pick rebinds the open card.

LOOK:
- Game view, the four formats' default: lamp and painting cards in EN and PT, before and after, side by side; a PT card on the EN-only test block.
- Prints, dark skin, 880 + 620 pt: a text block's fields in Places › Card, the glossary, the bar's labels, a category's names: unchanged layout.
- Good means: no empty block frame, no doubled gap where a block left; the Editor's boxes show the bar's audience's words; nothing else moved.

TEST PLAN:
- Baseline: none.
- Feature, per step:
  - 0: the freeze's own reader test;
  - 1: `WallDataMigratorTests`, `WallDataStoreTests`, `WallDataFilesTests`, `WallDataBakeTests`, `WallDataValidatorTests`, `WordCellsGuardTests`, the declarations guard, `BlockStackBuilderTests`, `BlockKindRoundTripTests`, `ElementDataRoundTripTests`, `CardConfigRoundTripTests`, `CardRulesTests`, `ElementRulesTests`, `GlossaryMarkupTests`, `NavBarRuleTests`, `MediaRulesTests`, `DetailCardEditorTabTests`, `BlockTemplateEditorTabTests`, `NavigationBarEditorTabTests`, `LiveSyncFieldMatrixTests`, `MarkerTaxonomyReferenceValidationTests`, the before / after fixture;
  - 2: `PoiCardSceneTests`, `PoiCardLanguageSceneTests`, `PoiCardPortugueseTests`, `PoiCardNavBarSceneTests`, `PoiCardLiveUpdateTests`, `CardGalleryTests`, `LivingRoomCardSceneTests`.
- End: **one CORE**. Shared ground: every card text, five file families, the Editor's text writers.
- Gates: as part 1.

Stop when: 0-2 built, every acceptance shown, CORE green. **Budget stop order:** 0 → 1 → 2. Step 1 is finished or reverted, never half: if the budget runs out inside it, revert it, keep step 0's file, and say so.

Docs:
- `proj_guides/DOMAIN_TEMPLATE.md`: a text of a record is `List<ScopeCell>` with `[Scoped]`, read by `WordCellRule.For` at the visitor's language and audience; no other language stands in.
- File headers; `ctx.py --check`.
- Proposed lines in the report: `_6.0` §3 :177 (M2a3 bumps `wall`, `place`, `card`, `card-library`, `terms`, `markers`, `words` to 2; M3's `markers.json` bump is 2 → 3; M2a5's `wall` and `place` are 2 → 3); kit PORT_MAP §7 (what landed).

Out: the word box on a card text, the Shown tag widget, 8.2 as one list of terms (the card's and the terms' own blocks); `POIData.name` / `.summary` and the marker labels (M3); media by language as a media id (M2a5). Paid calls: none. Git: none.

WORKER MODEL: Opus + high. One wide, mechanical, risky swap with a data migration in the same step. SUBAGENTS: Unity single owner; at most one read-only (the table of every `new BlockFieldReader(` and `FallbackLanguage` site with its new call), Sonnet + medium.
Report: the round-close template + the walk table; the declared empty list; the tests changed on purpose, one line each; the swap's counts; LivingRoom's file list with sizes before / after; exact paths; a one-line commit message. System notes: no.

---

## `M2a3 part 4 -- As palavras no Editor: 8.1, a caixa de palavra, a lista do que falta`
GATE state: part 3 committed and its CORE green. **Owed, your first act under the lock:** one Game-view capture + one POI Editor capture; "before" prints (dark skin, 880 + 620 pt) of the bar, 1.1 (each foldout open), 1.3.3, 8.1 (a dimmed line), 8.3; the Lab's prints of 8.1, of a word box and of the bar on a follow pick (reuse `lab_src/tools/review/editor_shots.py` by import, never edit it).

First open:
- **8 Languages & Terms › 8.1 Languages:** one foldout per language ("EN · English · en-GB · the fallback · words n of m"); inside it Locale, Move earlier / later, Remove; under the list, a picker + Add language; then Fallback language, Opens in, Same language, another region; Ready for visitors, read only.
- **App › 1.1 Profiles:** each audience's foldout holds Shown as (a word box); Depth › Shown as: three word boxes. Names everywhere are the words ("Normal", not "Classic").
- **App › 1.3.3 › Audience in Settings:** seven word boxes.
- **A word box:** one field in the bar's language; under it, muted, the other language ("EN  Who's exploring?"); a warning mark when the visitor would see nothing.
- **The bar:** "· Phone" after the option a follow pick resolves to (Mode, Language); "(!) n empty" counts the words empty in the bar's language; a third preference, The other language under a word.
- **8.3 Texts check:** each missing word that has a row opens it.

What the builder must read first:
1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`.
2. The row model: `PoiEditor/Editor/Shell/EditorIndex.cs:14-101, :195-215`, `EditorRowDispatch.cs` (whole, 169 lines), `EditorRowRegistry.cs:81-176`, `EditorRowAttribute.cs`, `EditorPartContext.cs`, `EditorPartRegistry.cs:105-125`; `PoiEditor/Editor/Kit/EditorRowDrawers.cs` (whole, 362 lines; `List` at `:186-290`, `EditorListSpec` at `:349-360`); `PoiEditor/Editor/Documents/WallDocumentAccess.cs`.
3. M2a2's rows to copy: `Services/Editor/Profile/ProfileRows.cs` (whole, 83 lines); `Services/Editor/Design/DesignRows.cs`; `PoiEditor/Tests/EditMode/ProfilesEditorTests.cs`, `ScopeBarTests.cs` (the real-window fixtures).
4. The bar: `PoiEditor/Editor/Scope/ScopeBar.cs` (whole, 488 lines).
5. Parts 1-3's pieces: `WallLanguageRule`, `LanguageNames`, `ProfileService.Language`, `WordTable`, `AppWords`, `WordCoverageRule`, `WordCellRule`, the wall's words (`card_settings.strings`).
6. The Lab (the approved behaviour and look): `lab_src/src/editor/kit.js:232-311` (the word box, whole), `:370-456` (the bar, the follow tag at `:390`); `src/editor/words-tab.js:64-70, :96-106` (8.1); `src/editor/app-tab.js:99-160` (1.1).
7. The index: nodes 8.1, 8.3, 1.1, 1.3.3, 0.2; `proj_guides/_6.1_Editor_Index/render_index.py:1-70, :529-560, :633-680`.

Traps I saw (part 4):
- **The C# index model has no `words` kind and reads no `keys`** (`EditorIndex.cs:22-23, :202-207`). `IsValue` is false for a words row, so today's binding rule never asks it to bind (`EditorRowRegistry.cs:129-131`).
- **A part is drawn from rows only when its block is built.** `builtBlocks` += `M2a3` and `indexParts` += `w1`, `s8set` go in the same step as the first bindings, with `EditorPartRegistryTests.cs:41`'s pin.
- **`indexParts` may name only a part with no hand drawer that a built block needs** (`EditorRowRegistry.cs:115-119`): `w1` and `s8set` qualify once their block is `M2a3`; `w2`, `w3` are hand parts.
- **The list drawer finds an item by its `id` field** (`EditorRowDrawers.cs:270-271`); a language's is `code`. Its Add row types an id; a language is picked from a list.
- **An options provider gets `(ctx, row)`, no item** (`EditorRowAttribute.cs:18-27`): Locale's options depend on the item.
- **`render_index.py` wants, for a decided value row of a FIELD block:** `data` (a Lab path that exists), `cell`, `default`, and `options`, `range` or `source` (`:633-655`); `counts.rows` and `counts.decided` equal to the tree (`:668-676`). `D.wall.langs.list.*.locale` as a data key *(unverified: the `*` step against the Lab's model; 1.1's rows use the same form)*.
- **`wall:langs.fallback` resolves through the file map** to `card_settings.langs.fallback` (`WallDocumentAccess.cs:117-125`); a `*` field is read on a fresh `WallLanguage`.
- **The Lab's 1.1 holds Opens in and 8.1 refers to it; the index says the reverse** (8.1 is its home, 1.1 a reference). Follow the index.
- **The Lab draws an "Aa n words" bar and a words table per element.** Not built: a word is a row among the element's rows.
- **A word typed for a key the framework lacks** (a new audience's `aud_<id>`) is born in the wall's file: the table then holds it in one layer only.
- **A word box's label is English, its field the bar's language:** on EN they read alike. Decided; do not add a second name.
- **Tooltips cannot be captured:** their text is asserted.

Index edits (yours, under the lock, the file re-read first; all in step 1):
1. Rows added (five; no other row added, renamed or moved; no help names the Lab):
   - nested under `words.languages.the-languages`: `words.languages.the-languages.locale` "Locale": row, part `w1`, data `D.wall.langs.list.*.locale`, perItem `language`, cell none, default "", source `Languages.Locales`, field `wall:langs.list.*.locale`; help: the language's region: the voice's accent, speech recognition, the AI's answers, how numbers are written; the phone's language matches it exactly first;
   - `words.languages.fallback-language` "Fallback language": row, data `D.wall.langs.fallback`, cell none, default "", source `Languages.Wall`, field `wall:langs.fallback`; help: the language the phone opens in when the visitor's is not one of the wall's; an empty word shows nothing in any language;
   - `words.languages.opens-in` "Opens in": row, data `D.wall.langs.opensIn`, cell none, options `phone` "The phone's language" · `fallback` "The fallback", default `phone`, field `wall:langs.opens_in`; help: the language of a first open, before the visitor picks one;
   - `words.languages.same-language-another-region` "Same language, another region": row, data `D.wall.langs.near`, cell none, options `use` "Use it" · `fallback` "The fallback", default `use`, field `wall:langs.near`; help: a phone in the same language but another region (a Brazilian phone, the wall in European Portuguese); applies while the phone's language is followed;
   - nested under `app.profiles.the-audiences`: `app.profiles.the-audiences.shown-as` "Shown as": words, part `s8look`, block `M2a3`, data `D.words.tx`, keys `["aud_*"]`, perItem `audience`, cell `language`, default null; help: the visitor's name for this audience, every language.
2. Bind: `words.languages.the-languages` gains `field: wall:langs.list`; `app.profiles.the-visitor-s-defaults.language` `shows` → `wall:langs.opens_in`.
3. `counts.rows` 705 → 710, `counts.decided` 603 → 608.
4. `builtBlocks` += `M2a3`; `indexParts` += `w1`, `s8set`.
5. Each write: `render_index.py`, then `--check` 0.

Build (in order):
1. **Words rows in the model; the index edits.**
   - `EditorIndex`: `KindWords = "words"`, `Row.Keys`; a words row's keys = its `keys`, else the last step of `data` under `D.words.tx.`.
   - Bound (`EditorRowDispatch.cs:20-23`): a words row with keys. The guard (`EditorRowBinding.Problems`): a words row of an index part in a built block has keys; each key without `*` is a word of the composed framework table (a function handed in, as `fieldOf`); never beside a `field` or an `[EditorRow]`.
   - Acceptance: `--check` 0; `EditorRowBindingTests` (a planted words row with an unknown key is red once), `EditorPartRegistryTests` (the pin at `:41` updated), `EditorShownRuleTests` green; the five words rows draw as boxes, the dimmed "planned, M2a3" lines are gone.
2. **The word box** (`EditorRowDrawers.Words`, the family drawer of a words row; its own behaviour in `Services/Editor/Words/WordRows.cs`).
   - One field in the bar's language (`ctx.Scope`), showing the word as the visitor of the bar's audience reads it (the wall's wording over the framework's).
   - Typing writes the wall's cell of that key, language and (when the word has audience cells) audience, in `card_settings.strings`: the entry is born at the first edit; a cell equal to the framework's is not kept; an entry with no cell is removed. One Undo step per edit; Save; the live push.
   - Emptying the field removes the wall's cell: the framework's words show again. While the wall has no cell of its own, a muted "the framework's words" follows the field.
   - Under the field, muted and read only: the other language (the wall's fallback; on the fallback, the first other language): its code, then its words, or "<Language> is empty". Hidden by the bar's preference.
   - A warning mark after the label while the visitor would see nothing in the bar's language; its tooltip: "Empty for PT: the visitor sees nothing here. Type its words to fill it."
   - "(varies)" after the label while the word's audience cells differ in the bar's language; its tooltip lists each audience and its words.
   - The label: the index row's name for a row of one key; for a row of several keys, each box is named by the framework's English text (cut at 32 characters), its (i) the word's `where`. A `*` key draws once per item, inside the item (`aud_<id>`).
   - The bar's third preference, The other language under a word (`tools.the-scope-bar.the-other-language-under-a-word`; Shown, the default · Hidden): `ScopeBarPrefs` (EditorPrefs), drawn beside the other two.
   - Acceptance (real window, a test wall with en, pt):
     - typing in PT writes only the wall's `pt` cell of that key; one Undo; saved and reloaded; the running app shows it;
     - the other language's line shows EN, and hides with the preference;
     - emptying puts the framework's words back and removes the entry;
     - a third language added: the box is empty, the mark shows, its tooltip names the language;
     - "(varies)" exactly while two audience cells differ;
     - typing in one box changes no other row and no other cell;
     - one real test per control; each row's name and (i) = the index's.
3. **8.1 Languages from rows.**
   - The list drawer gains, on `EditorListSpec` (`EditorRowDrawers.cs:349-360`): `IdField` (default `id`); `NewOptions` (the items an author may add, by name: the Add row is then a choice + Add, never a typed id); and `EditorRowDrawers.ItemNow` (the item whose rows are being drawn, set around them as `FlatRowId` is).
   - `Services/Editor/Words/LanguageRows.cs`:
     - `Lists["wall:langs.list"]`: noun "language"; editable; `IdField` `code`; the header "EN · English · en-GB · the fallback · words n of m"; `NewOptions` = `LanguageNames` minus the wall's; Remove refused for the last language and for the fallback ("pick another fallback first");
     - `[EditorRowOptions("Languages.Locales")]`: `LanguageRule.LocalesOf` of `ItemNow`'s code; `[EditorRowOptions("Languages.Wall")]`: the wall's languages by name;
     - `[EditorRow("words.languages.ready-for-visitors")]`: a passive line per language: words n of m (`WordCoverageRule.Counts`), grammar pack yes or the count of missing parts (`LanguagePacks.Missing`), voice "with the guide's voices".
   - The comma row is deleted (`DetailCard.cs:119, :229-243`, its help, its tests).
   - Adding a language copies nothing: each word box shows its empty cell, and the bar gains the option at once.
   - Acceptance (real window): add Français from the picker, one Undo, the bar shows FR, a word box on FR is empty with its mark; set its locale to fr-CA; move it earlier / later, one Undo each; remove it; Remove is greyed with its reason on the fallback and on the last language; Fallback, Opens in and Another region each write their field, one Undo, saved, reloaded; the running app re-resolves its language on a live push (Opens in = The fallback → the fallback).
4. **The names: 1.1, 1.3.3, the bar.**
   - The three `app.profiles.depth.shown-as.*` rows and each audience's Shown as draw as word boxes; `s8set`'s row draws its seven.
   - A name anywhere in the Editor (`ProfileRows.cs:43-57, :69-75`; the bar's Audience and Depth options, `ScopeBar.cs:89-90`) = the word in English when it has one (`aud_<id>`; `length_<id>`, Normal's `length_classic` through one map beside `ProfileValues.FromLab`), else the id as words.
   - The bar: "· Phone" after the option a follow pick resolves to, on Mode (`VisitorProfile.Phone`) and Language (`LanguageRule.FollowPhone`; `ScopeBar.cs:283`).
   - "(!) n empty" adds the words empty in the bar's language (`WordCoverageRule.Missing`, that language only); a line opens the word's row when the index has one, else 8.3.
   - Acceptance (real window): a new audience `teen` shows "Teen" until its Shown as is typed, then its word, on the bar and in both lists at once; Normal reads "Normal"; a profile on Phone with the stand-in's language set to `pt-PT` tags PT "· Phone"; the count rises by one when one PT word is emptied in a test wall, and its line opens the row with the bar on PT.
5. **The Texts check's links; close.**
   - Part `w3`: a missing word that has an index row carries "Go to": it opens the row's node with the bar on that language.
   - `shown` regenerated; docs; LivingRoom scene open, no test scene.

LOOK:
- The Lab's 8.1, word box and bar are the approved look: printed first, matched, never invented. Not copied: the "Aa n words" bar and the per-element words table.
- Unity prints, dark skin, 880 + 620 pt: 8.1 collapsed, one language open, the picker, a greyed Remove; a word box at rest, with its mark, with "(varies)", with the other language hidden; 1.1's audience open; 1.3.3's seven boxes; the bar with "· Phone" and the third preference; 8.3 with links.
- Good means: a word box reads as one row among the others; the muted line clearly secondary and never clipped at 620 pt; the mark visible without colour alone; no doubled title; the bar still one calm line of groups.
- Design questions to answer in the walk: does the English label beside an English field read as a duplicate or as a name; does 1.3.3's run of seven boxes need a quieter rhythm; is "the framework's words" needed once the author knows the rule.

TEST PLAN:
- Baseline: none.
- Feature, per step:
  - 1: `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests`, `PoiEditorWindowHostTests`, `render_index.py --check`, the Lab's `python build.py`;
  - 2: the word box fixture, `EditorRowDrawersTests`, `ScopeBarTests`, `LivePushFamiliesTests`;
  - 3: the 8.1 fixture, `ProfilesEditorTests` (the list drawer it shares), `DetailCardEditorTabTests`, `ProfileServiceTests`;
  - 4: `ProfilesEditorTests`, `ScopeBarTests`, the names fixture;
  - 5: the Texts check fixture, `EditorShownRuleTests`.
- End: **one CORE**. Shared ground: the row model, the list drawer, the bar, the wall's words.
- Gates: as part 1.

Stop when: 1-5 built, every acceptance shown, CORE green. **Budget stop order:** 1 → 2 → 3 → 4 → 5. Past ~450 k tokens, hand off the rest in that order (M2a4's first steps); the comma row then stays one more round, and the report says so.

Docs:
- Skill note for the Architect (`editor-rows`): a words row = `kind: words` + `keys`; the word box; a list's `IdField` / `NewOptions`; a per-item options provider reads `ItemNow`.
- File headers; `tools/notes.tsv` for `Services/Editor/Words`; `ctx.py --check`.
- Proposed lines in the report: `_5.2` §5 (the Drawer column: `WordsRow` built at M2a3); `_6.0` §3 (the Missing translations list's home until M2c).

Out:
- **M2a5:** Ready for visitors' alt text and captions; per-domain and app-scope rewording files.
- **M2a6:** 1.7's consent and guardian words (their rows, on this box).
- **M2b:** Settings' own controls; the visitor's language picker beyond the card's Aa.
- **M2c:** Publish › 9.3; the translator's export and import; 8.3's filters.
- **The card's block:** a word box on each card element's labels; the 28 retired words and their uses.
- **Later, named by the Architect:** 8.2 as one list of terms.
- Paid calls: none. Git: none.

WORKER MODEL: Fable + high. Shared patterns later blocks copy: the word box, a words row's binding, a list picked from a catalog, per-item options. SUBAGENTS: Unity single owner; none needed.
Report: the round-close template + the walk table with the three design questions answered; the five added rows as written; each guard's planted case; exact paths; a one-line commit message. System notes: yes (the block's fourth round).

---

## Not testable here (say "pending", never done)
- Android's language tag, on the tablet: device check, Thu 17 Dec.
- The word box and 8.1 matching the Lab's look: judged on prints.
- A tooltip's display: its text is asserted.
- The font atlas on the device after a rebuild: the same device check.

## Decisions that are really the developer's (plain words; the recommendation is taken)
- **A text with no words in the visitor's language.** Today another language stands in. From part 3 the text shows nothing, and a block whose main text is missing is left out of the card. On LivingRoom a Portuguese visitor loses the blocks written only in English; the report lists each. **Taken: left out,** never an empty frame, and the author sees it in the list of what is missing.
- **The big Card Texts table leaves.** It was the one place to reword a card label for a wall. From part 2 that page is a read-only list of missing words. Rewording a card label in the Editor comes back label by label, on each element, with the card's own block; until then a wall's rewording can be written in its file. **Taken: the table goes now.**
- **Where a word typed in the Editor is saved.** In the wall's own file, over the framework's default; the framework's defaults change only through the Lab's word list. **Taken.**
- **The name of a word's row** is its English text ("Who's exploring?"), so the row is recognised by what the phone says. On the bar's English it reads twice. **Taken;** the walk judges it.
- **The developer's Preview Language switch leaves:** the scope bar's Language previews in the running app. **Taken.**
- **Missing translations** live at 8.3 Texts check now and gain their Publish line when the Publish tab is built (M2c). **Taken.**
- **The tablet opens in its own language** when the wall has it (settled rule, now real): a Portuguese tablet opens LivingRoom in Portuguese.

## For the Architect (engineering; edit the docs, nothing blocks)
- `_6.0` §3 :177 and kit decision 6: M2a3 bumps seven families to 2 (`wall`, `place`, `card`, `card-library`, `terms`, `markers`, `words`); M2a5's `wall` and `place` are 2 → 3; M3's `markers.json` 2 → 3, `wall.json` 3 → 4.
- `_6.0` §3 (words): `Data/words/<domain>.json` and `Data/app/words/<domain>.json` wait for M2a5's record-folder family; M2a3 uses `words/card.json` for any key. Add the record-folder family to M2a5's step 3 (media and words share it).
- Kit to mirror: `WallLanguages`' initializer; `WordCoverageRule`; `WallLanguageRule`; `WordRow.Domain` read from the CSV's sixth column (then `WordOwners.Lab()` can retire); README §7.5 questions 13, 15 closed.
- Next Lab round: a `Part` column in `ui_words.csv` (each word's short name on the phone, the Lab's `TXP`); the five `time_*` words added to the CSV; `words_csv.js`'s header still names Localization.
- Index: 8.2's four rows and 8.3's rows stay tagged `M2`: name their block (8.2's one list of terms has no owner block today). Five rows are added by part 4 (listed there): confirm their names.
- `_5.2` §5 (C8): `WordsRow` = M2a3.
- Skill `editor-rows`: the words row, the word box, the list extensions.
- A brief critic for parts 2 and 4 (new shared patterns, `__AI_Architect.md` §6).
