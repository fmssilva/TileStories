# Undo, Save, the live push, the validator and the migrations, per document

How the POI Editor works on the split tree in M1, mapped onto today's code.
- Paths are under `TileStories/Assets/Framework/`, with line numbers as of 2026-11-30.
- "(after M0b)" gives the target folder once the restructure has moved things. The M1 builder uses whichever tree exists when M1 starts.

Sources: `_6.0` §3, `data.md` §3.6-§3.9 and §7, `verdict_structure.md` §2.3, and EDITOR_INDEX §5.8.

## 0 · Today (verified)

| What | Where | How it works |
|---|---|---|
| **The history** | `Editor/POIEditor/ConfigData/POIEditorToolWindow.ConfigHistory.cs` | `DrawConfigMutationScope(draw, refreshRig)` (l. 10-32) serialises the **whole** `WallConfigData` before and after each drawn scope, on every IMGUI event. `RecordConfigChange` (l. 152-196) keeps whole-config strings in `_configHistory` (`POIEditorToolWindow.cs:316`), with no cap. A gesture (a text field's focus, a slider drag) widens the last step (l. 157-173). Undo and redo (l. 214-238) replace `_config` by `FromJson(snapshot)` and push. |
| **The mutation scopes** | 14 call sites | `POIEditorToolWindow.cs:402/405/409` (the three tabs); `LabelsAndFonts.cs:136`; `PositionTabs.cs:54/256/271`; `SpecificMarker.cs:199/207` (reorder), `:334` (delete a place), `:800` (insert), `:908` (rename); `ConfigHistory.cs:123` (`ApplyPopupEdit`, every popup) |
| **Popups** | `ConfigHistory.cs:38-126` | The popup factories wrap the write-back in `ApplyPopupEdit`. `IsStillEditing(_config)` closes a popup once `_config` is **replaced** by an undo or a reload. |
| **Save** | `ConfigData/POIEditorToolWindow.ConfigFileIO.cs:10-35` | `SaveAllToJson` captures the rig's positions, runs `ValidateAndAlert("before save")`, then `File.WriteAllText(_configPath, ToJson(_config, pretty))` and `AssetDatabase.Refresh()`. |
| **Load** | `ConfigFileIO.cs:37-106` | `FromJson<WallConfigData>`, then null-list guards and seeding of the default taxonomies (when empty). Then the repairs that mark the config dirty: `TaxonomyRowKeys.RepairKeys`, `SeedBlockKeyMemory`, `FillUnsetLevelPriorities`. Then the library lookups, `InitializeConfigHistory`, and `ValidateAndAlert("after load")`. |
| **Copy to StreamingAssets** | `ConfigFileIO.cs:129-144` | `File.Copy` of the whole file |
| **The live push** | `Editor/POIEditor/LivePlayModeConfig/LivePlayModeConfigPush.cs`, `LivePlayModeConfigDispatcher.cs:20-46` | 12 appliers. Each push fingerprints every applier's slice and deep-copies the **whole** config (`FromJson(ToJson(config))`) when any slice changed. |
| **Validation** | `ConfigData/POIEditorToolWindow.ConfigValidation.cs` | Seven non-blocking checks: hierarchy keys, marker taxonomy references, taxonomy rows, density thresholds, LOD bands, search enum fields, forced search fields. `Editor/Validation/` and `Editor/Baker/` are empty. |
| **The paths** | `POIEditorToolWindow.cs:262-263` (`_configPath`, `_streamingConfigPath`); `Editor/EditorPaths.cs:23-26` (`DefaultWallConfig`, `DefaultWallStreamingConfig`); `Tests/Runtime/TestPaths.cs:15-18` (`WallConfig` ×40 uses, `WallStreamingConfig` ×19) | |
| **The runtime load** | `Runtime/Core/WallConfigLoader.cs` (one `FromJson`); `WallSession.cs:12` (`configPath = "LivingRoom/config.json"`), `:166` | |
| **The developer-switch guard** | `Editor/DevFeatureBuildGuard.cs` (7 switches read off `WallConfigData`), `Editor/DevFeatureBuildCheck.cs` (scans `StreamingAssets/**/config.json`) | |

## 1 · The documents

**`WallDataFileMap`** (runtime, pure; `Runtime/Core/Data/`, *after M0b* `Wall/Data/Files/`)
- It is the **one** table of file → family → `(file key, WallConfigData path)`.
- It is the C# twin of `livingroom_split.py`'s `NODE_FILES`, `EDITOR_STATE` and `PLACE_ORDER_KEY`, and it must hold the same rows (`files.md`).
- A test asserts that every serialised `WallConfigData` path has exactly one home or is a developer switch. It walks the type by reflection, as the Python split does.

**The file classes** (runtime, inert, one per node family). Each carries `format` and `version` plus its keys, under the file's key names. `JsonUtility` reads and writes them.

| Class | File |
|---|---|
| `WallFileData` | `wall.json`, with `place_order` |
| `MarkersFileData` | `markers.json` |
| `CardFileData` | `card.json` |
| `CardLibraryFileData` | `card-library.json` |
| `TermsFileData` | `terms.json` |
| `CardWordsFileData` | `words/card.json` |

- **A place file has no class of its own.** It is `POIData` plus a `DocumentHeader {format, version, id}`. Both are read from the same text: `JsonUtility` ignores the keys a class does not have.

**`WallDataFiles`** (runtime, pure)
- `Split(WallConfigData) → IReadOnlyDictionary<WallDocKey, object>` and `Assemble(docs) → WallConfigData`.
- `SerializeDoc(config, key) → string`: the compact JsonUtility text of one document, used as the undo snapshot.
- `ApplyDoc(config, key, text)`: puts one document back into the in-memory model.
- `WallDocKey` is `(family, itemId)`: `markers`, `place:lamp`.
- The round-trip test is `ToJson(Assemble(Split(c))) == ToJson(c)` on the shipped LivingRoom, the C# twin of `--check` 1 and 2.

**`WallDocuments`** (Editor; `Editor/POIEditor/Documents/`, *after M0b* `PoiEditor/Documents/`)
- It holds one entry per file: key, path, family, version, the last saved text, `Dirty`, and a `Generation` counter.
- `Generation` goes up on every `ApplyDoc`. It replaces `IsStillEditing(_config)`: a popup captures `(key, generation)` and closes when its document is re-applied.
- **Load** (`WallDataStore.LoadAuthoring(wallFolder)`), for each file under `Data/`:
  1. read the header;
  2. migrate if it is older (§4);
  3. apply it.

  A node file that is missing means defaults. A file outside the known families is a validator finding. After that:
  - the Editor fills the developer switches from Editor state (`DevSwitchStore`: SessionState for `enabled`, EditorPrefs per wall for the rest; EDITOR_INDEX §5.8);
  - today's repairs (`RepairKeys`, `SeedBlockKeyMemory`, `FillUnsetLevelPriorities`, the default taxonomies) run as before, and each marks **only the documents it changed** as dirty.

## 2 · Undo per document

**What changes in `ConfigHistory.cs`**
- The history moves out of the window into a plain C# class, `DocumentHistory` (`Editor/POIEditor/Documents/DocumentHistory.cs`), which can be EditMode-tested without a window.
- A step is `{label, entries: [(key, before, after)]}`. `before` or `after` is `null` when the file did not exist: an added place or a deleted place.
- The gesture rule is kept as it is (one step per typed word or slider drag), now compared per entry.
- **A cap:** the history holds at most 64 MB of entry text (inferred; tune after the 300-place measurement) and drops the oldest steps.

**`DrawConfigMutationScope(WallDocSet docs, Action draw, bool refreshRig)`**
- The scope serialises only `docs`, before and after.
- **It does nothing on `EventType.Layout` and `EventType.Repaint`.** Drawing never writes, which `DrawingNeverWritesTests` already guards, so these events cannot change data. That removes most of today's serialisations.
- Changed entries become one step. `_hasUnsavedChanges` becomes "any document dirty", and the push sends the changed keys.

**Each scope's documents** (in M1's shell, each node part declares its set):

| Today's scope | Documents |
|---|---|
| `POIEditorToolWindow.cs:402` Global Scene tab | `markers`, `terms` (the synonym groups are drawn in SearchFilter) |
| `:405` Specific Marker tab | `place:<the open place>` |
| `:409` Detail Card tab | `card`, `card-library`, `terms` (glossary), `wall` (languages, media folders), `words:card` |
| `LabelsAndFonts.cs:136` | `markers` |
| `PositionTabs.cs:54/256/271` | `place:<poi>` |
| `SpecificMarker.cs:199/207` reorder | `wall` only (`place_order`) |
| `SpecificMarker.cs:800` insert a place | `wall` + `place:<new>` (one compound step; `before = null`) |
| `SpecificMarker.cs:334` delete a place | `wall` + `place:<id>` (`after = null`), plus every document that refers to it once references exist |
| `SpecificMarker.cs:908` rename | `place:<id>` (a display name; the id never changes) |
| `ApplyPopupEdit` (`ConfigHistory.cs:120-126`) | the factory passes the row's document: the symbol picker → `markers` or `place:<id>`; a Details note → its table's document; the Card Starter and template pickers → `place:<id>` |

**Undo and redo** apply each entry's `before` or `after` with `ApplyDoc`, deleting or creating a place file's in-memory entry when it is `null`. They mark those documents dirty, refresh the rig if a `markers` or `place:*` entry changed, and push the keys.

**Labels:** in M1 the label is the node and the row (from the part registry). M2 adds the scope bar's options ("Card edge → Doodle (Playful · Light)", EDITOR_INDEX §1.4).

**Tests**
- Re-point: `ConfigUndoGroupingTests` (three gestures).
- New:
  - an edit on one place records one `place:*` entry, smaller than 10 % of the wall;
  - inserting a place undoes in one step, restoring `place_order` and removing the file;
  - the cap drops the oldest step;
  - a popup closes when its document is re-applied;
  - Repaint never records.

## 3 · Save and the live push

**Save** (`WallDataSaver`, Editor) replaces `SaveConfig` (`ConfigFileIO.cs:22-35`):
1. `CapturePositions` as today; the positions land in the `place:*` documents.
2. `WallDataValidator.Run(Save)` (§5): non-blocking, alerts by name as today.
3. For each **dirty** document:
   - write the canonical text (`CanonicalJsonWriter`) to `<path>.tmp`;
   - then `File.Replace` or `File.Move` it over the file (atomic).

   A document whose canonical text equals the last saved text is skipped, so a no-op Save touches nothing.
4. A deleted place's file is removed with its `.meta`.
5. All of it runs inside `AssetDatabase.StartAssetEditing()` / `StopAssetEditing()`, then one `AssetDatabase.Refresh()`.

**`CanonicalJsonWriter`** (Editor only)
- Reflection over the document object:
  - a field equal to the same field of a fresh `new T()` is dropped, recursively, and list elements are compared to `new TElement()`;
  - the header first, then keys sorted ordinally;
  - 2-space indentation, LF, UTF-8 without a BOM;
  - floats in their shortest float32 round-trip form, positional, with `.0` when integral.
- **Its golden test:** for the shipped LivingRoom, its output is **byte-identical** to `_6.3_M1_Data_Kit/sample_output/Data/` (copied into `Tests/Editor/Data/Golden/`). If .NET's float formatting differs on an edge case, the writer formats floats itself: the shortest digits, then positional.
- **The writer needs no Newtonsoft.** The Editor-only Newtonsoft dependency is only for migrations (§4).

**The live push** (`LivePlayModeConfigPush.PushToRunningWall(config, changedKeys)`)
- Each applier declares the families it reads (`ILivePlayModeApplier.Families`):

  | Applier | Families |
  |---|---|
  | `Marker`, `PoiLevel` | `markers` + `place:*` |
  | `Lod`, `Zoom`, `Displacement`, `Orientation`, `Effects`, `Search` | `markers` (+ `terms` for Search) |
  | `Card` | `card`, `card-library`, `terms`, `words`, `place:*` |
  | the demo appliers | the developer switches (pushed by `DevSwitchStore`, no document) |

- The dispatcher runs only the appliers whose families intersect `changedKeys`. Its fingerprints stay, to tell apart the appliers inside one document (LOD vs Zoom inside `markers`).
- **The copy:** the dispatcher keeps a runtime mirror `WallConfigData`. On a push it replaces only the changed documents in the mirror, by `ApplyDoc(mirror, key, afterText)`, reusing the undo entry's text. This ends the whole-config deep copy (`LivePlayModeConfigDispatcher.cs:39`).
- A new Play Mode session rebuilds the mirror once.
- Tests: re-point `LivePlayModeConfigTests` and `LiveSyncFieldMatrixTests`, and add one test: an edit on one place pushes only `Marker`, `PoiLevel` and `Card`.

## 4 · Versions and the migrations

**Headers:** every file has `format` and `version`. The current version of each family is a constant in `WallDataFileMap.Current`. M1 ships every family at **1**.

**`WallDataMigrator`** (Editor only; `Editor/POIEditor/Documents/Migrations/`)
- It works over the raw text as a Newtonsoft `JObject`. That makes `com.unity.nuget.newtonsoft-json` an **explicit** Editor dependency: today it is only transitive (`packages-lock.json:15`).

| At load | What happens |
|---|---|
| `version > current` | The file is refused, with "made by a newer Editor". Nothing is loaded, so nothing can be overwritten. |
| `version < current` | The steps run in order, `vN → vN+1`. The document is marked dirty, with the notice "*<file> was updated to version N; Save to keep it*", the same wording as today's `RepairKeys` notice. |

- **The runtime never migrates.** The bake refuses a document that is not at the current version (`runtime_bake.md` §1).
- **Removal:** a step is deleted once no wall in the repo needs it.

**The legacy import (once, not a migration step)**
- The menu command **TileStories › Data › Split config.json** (`Editor/Import/LegacyConfigImport.cs`) reads `Apps/<Wall>/config.json` and writes `Data/` with `WallDataFiles.Split` and the canonical writer.
- It writes the non-default developer switches into Editor state. For the LivingRoom these are `demo_field.level_counts`, `effect_defaults.preview.base_poi_id` and `card_settings.demo_card.poi_id` (`sample_output/editor_state_seed.json`).
- It is checked by the round trip and by the golden test. After the LivingRoom is split, the command and `config.json` are deleted (`README.md`, step 9).

**Step `v1 → v2`: the localized lists become cells**

The first real step, because the schemas already define cells (`schemas/common.schema.json` `Words`, `LangWords`). It converts every `List<LocalizedEntry>` by its kind (Lab `src/core/scope.js` `SCOPE_KINDS`; EDITOR_INDEX §1.4 "Loading an older file").

| Field | Kind | v1 | v2 |
|---|---|---|---|
| `BlockFieldValue.text`, `BlockItemFieldValue.text`, `GlossaryEntry.definition`, `CardNavBarItem.label` | content words (Language × Audience) | `[{lang:"en", value}]` | `[{key:"en|expert", value}, {key:"en|fun", value}]`: every audience cell gets the value it showed |
| `BlockFieldValue.asset_by_language`, `BlockItemFieldValue.asset_by_language`, `CategoryStyleEntry.label_by_language`, `CardStringEntry.text` | Language only | `[{lang:"en", value}]` | `[{key:"en", value}]` |

- The order of the cells is the wall's languages, then the audiences.
- An empty value writes no cell: an empty cell shows nothing.
- The audiences come from their owner, 1.1 Profiles (`app/profiles.json`, M2). The step takes them as an input, so it can be tested before that owner exists.
- **Fixtures:**
  - `sample_output/_fixtures/migrations/{places_lamp, terms, markers, card}_{v1,v2}.json` are the frozen pairs (`Tests/Editor/Data/Migrations/`). For the lamp, v1 is 150,782 bytes and v2 is 240,245 bytes.
  - The test is `Migrate(v1) == v2`, byte for byte through the canonical writer.
- **Also listed in the step, so it stays the one rule:**
  - the plain-string `POIData.name` and `summary` stay plain in v2 (identity fields, Language-keyed later by their own block);
  - the design cells (Style × Mode: card sections' start, divider and motion, the top band) are a v3 step that comes with ProfileValues.

**When v2 goes live** is an open question (README Q1). The recommendation: M1 builds the migrator, the step and its fixture tests with the current version still 1, and M2 sets `Current = 2` in the block that builds `ProfileValues`. M2 also re-points the 48 files that read `LocalizedEntry` to the cell reader (`ProfileValues.Get`).

**Defaults are data too.** Because the writer drops fields equal to their initializer, changing an initializer silently changes every wall that omitted the field.
- `DefaultsPinnedTests` freezes `JsonUtility.ToJson(new T())` for every data class (a golden file).
- Changing an initializer fails it. The change then needs a migration step that writes the old value into the walls that relied on it, or an explicit "every wall takes the new default" note in the test's update.

## 5 · The validator: M1's first rules

**`WallDataValidator`** (pure C#; fills `Editor/Validation/`; EditMode-tested)
- Its findings name things, never ids (`MessagesNameRowsNotKeysTests`).
- It runs at three moments:
  - **load**: non-blocking;
  - **Save**: non-blocking, as today;
  - **build**: blocking on errors (`WallDataBakeStep`).

| # | Layer | Rule | Level |
|---|---|---|---|
| V1 | shape | `format` is a known family and the file sits at that family's path; `version` is an integer ≤ current | error |
| V2 | shape | No key outside the family's schema (a stray or misspelt key) | warning at load and Save; error at build |
| V3 | identity | An item's `id` equals its file name and is a slug (`^[a-z0-9][a-z0-9_]*$`); ids are unique per kind | error |
| V4 | identity | `place_order` lists every `places/*.json` exactly once, and nothing else. The Editor offers to append a missing file. | error |
| V5 | identity | No file outside the known families under `Data/`; no developer-switch key in any file | error |
| V6 | references | A place's `category`, `hierarchy_level_key`, `badge_category`, `status_level_key` and `search_keyword_fields[].field_key` resolve in `markers.json`; a block's place reference resolves to a place file | warning (today's level) |
| V7 | words | Every localized entry's language is one of the wall's languages; a word missing a language is listed (8.3 Texts check) | warning |
| V8 | domain rules | Today's seven checks, moved unchanged from `ConfigValidation.cs` into pure functions called from here: hierarchy keys, marker taxonomy references (part of V6), taxonomy rows, density thresholds, LOD bands, search enum fields, forced search fields | as today |

Later layers come with their blocks: voice-hash collisions, `mediaProblems`, pack budgets (`data.md` §3.6).

## 6 · Classes and files to change (M1)

| File (today's path) | Change |
|---|---|
| `Runtime/Core/WallConfigData.cs`, `CardConfigData.cs` | No field changes in M1. The developer switches stay (they are Editor-filled, and the bake never writes them); they move to DevTools in the restructure. `[AuthorOnly]` goes on the fields listed in `runtime_bake.md` §4. |
| **new** `Runtime/Core/Data/WallDataFileMap.cs`, `WallDataFiles.cs`, `DocumentHeader.cs`, `WallFileData.cs` (+ the five other file classes), `AuthorOnlyAttribute.cs` | §1 |
| **new** `Runtime/Core/Data/WallDataSource.cs` | `IWallDataSource`: `AuthoringWallDataSource` (Editor, reads `Data/`) and `BakedWallDataSource` (device, reads `index.header.json` + `index.json`) |
| `Runtime/Core/WallConfigLoader.cs`, `WallSession.cs:12,166` | Load through `IWallDataSource`; `configPath` becomes the wall's folder name |
| `Editor/POIEditor/ConfigData/POIEditorToolWindow.ConfigHistory.cs` | The history moves to `DocumentHistory`; `DrawConfigMutationScope` takes a `WallDocSet`; the popup factories pass the row's document; `IsStillEditing` uses generations |
| `Editor/POIEditor/ConfigData/POIEditorToolWindow.ConfigFileIO.cs` | `SaveConfig` → `WallDataSaver`; `LoadConfig` → `WallDataStore.LoadAuthoring` plus today's repairs; `CopyToStreamingAssets` is deleted |
| `Editor/POIEditor/ConfigData/POIEditorToolWindow.ConfigValidation.cs` | Its seven checks move into `WallDataValidator`; the file keeps only the alert drawing |
| `Editor/POIEditor/POIEditorToolWindow.cs:262-263, 316, 402-409` | `_configPath` → `_wallDataFolder`; `_streamingConfigPath` and `_configHistory` go; the three tab scopes declare documents; the "Copy to StreamingAssets" button goes |
| `Editor/POIEditor/SpecificMarker/*.cs`, `PositionTabs.cs`, `GlobalScene/LabelsAndFonts.cs` | The scopes listed in §2 declare their documents |
| `Editor/POIEditor/LivePlayModeConfig/ILivePlayModeApplier.cs`, `LivePlayModeConfigDispatcher.cs`, `LivePlayModeConfigPush.cs`, the 12 appliers | `Families`, the changed keys, the mirror (§3) |
| `Editor/EditorPaths.cs:25-26`, `Tests/Runtime/TestPaths.cs:17-18` | `DefaultWallConfig` → `DefaultWallData` (`…/LivingRoom/Data`); the streaming constants go |
| `Editor/DevFeatureBuildGuard.cs`, `DevFeatureBuildCheck.cs` | The switches are read from `DevSwitchStore` (Editor state) for the Play / Build gate. The scan of the shipped config is deleted, because the bake test proves no switch ships. |
| **new** `Editor/POIEditor/Documents/WallDocuments.cs`, `DocumentHistory.cs`, `WallDataStore.cs`, `WallDataSaver.cs`, `CanonicalJsonWriter.cs`, `DevSwitchStore.cs`, `Migrations/WallDataMigrator.cs`, `Migrations/LocalizedListsToCells.cs` | §1-§4 |
| **new** `Editor/Validation/WallDataValidator.cs`; `Editor/Baker/WallDataBaker.cs`, `WallDataBakeStep.cs`; `Editor/Import/LegacyConfigImport.cs` | §5, `runtime_bake.md`, §4 |
| Tests | Re-point the 40 `TestPaths.WallConfig` and 19 `WallStreamingConfig` readers to one `TestWall.Load()`; also `ShippedWall`, `ReferenceCard` and the round-trip tests (`CardConfigRoundTripTests` and others). New: `WallDataFilesTests` (the round trip and the one-home map), `CanonicalJsonWriterTests` (golden), `DocumentHistoryTests`, `WallDataMigratorTests`, `WallDataValidatorTests`, `WallDataBakeTests`, `DefaultsPinnedTests`, `AuthorOnlyFieldsTests`. |
| `Apps/LivingRoom/config.json`, `config.json.backup`, `generate_config.py` (+ `.meta`); `StreamingAssets/LivingRoom/*` | Deleted after the import. `generate_config.py` writes a shape that is two models old. Git removal is the developer's step. |
