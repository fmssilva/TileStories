# The runtime copy: what the bake writes, and when

The authored `Apps/<Wall>/Data/` is for the Editor and git. A phone reads a **generated** copy instead, `StreamingAssets/<Wall>/`.
- It is compact and current-version only.
- It is stripped of everything author-only.
- It is git-ignored and never edited by hand.

Sources: `_6.0` §3, `data.md` §3.3, §3.10 and §4, and `verdict_structure.md` §2.3 and §7, which narrow data.md: **the first bake writes one `index.json`, and adds section files only when a measured budget asks.**

## 1 · When the bake runs

| Moment | What happens | Code (new) |
|---|---|---|
| **Every player build** | `WallDataBakeStep : IPreprocessBuildWithReport` (runs before the build's own steps), the ONE bake step, automatic, no menu:<br>1. Remove every `StreamingAssets/<folder>` that is not a wall of this build (`aa`, Addressables' own, stays): no stale copy ships.<br>2. For each wall whose scene is in the build: load `Data/`.<br>3. Run `WallDataValidator` in **blocking** mode: an error cancels the build with the findings by name.<br>4. Bake into `StreamingAssets/<Wall>/`, every document family (`AppDocumentFamilies.Build()`). | `Editor/Baker/WallDataBakeStep.cs`, `WallDataBaker.cs` (fills today's empty `Editor/Baker/`) |
| **Play Mode in the Editor** | **No bake.** `AuthoringWallDataSource` reads `Apps/<Wall>/Data/` directly. A saved edit is what Play Mode loads next; an unsaved edit reaches a running wall by the live push (`undo_and_io.md` §3). | `Wall/Data/WallDataSource.cs` |
| **EditMode tests** | Tests load the authoring tree (`TestWall.Load()`). Only the bake's own test bakes, into a temporary folder. | `Tests/Editor/Data/WallDataBakeTests.cs` |

**The bake refuses a document older than the current version.**
- It reports "*<file> is version N; open the POI Editor and Save to migrate it*".
- It never migrates in memory: the committed files and the shipped copy must be the same version (`data.md` §3.7, "the runtime never migrates").

It replaces two things:
- the manual **"Copy to StreamingAssets"** button (`POIEditorToolWindow.ConfigFileIO.cs` `CopyToStreamingAssets`, lines 129-144);
- **`DevFeatureBuildCheck`**'s scan of `StreamingAssets/**/config.json`.

The developer switches can no longer reach a build: they are not in `Data/`, and the bake never writes them. `DevFeatureBuildGuard`'s registry therefore shrinks to the switches that live outside a wall's data, and its config half is deleted (`undo_and_io.md` §6).

## 2 · What the first bake writes (M1)

```
StreamingAssets/<Wall>/          generated, git-ignored (the whole folder)
  index.header.json              format, runtime version, data hash: read first
  index.json                     the wall's config, in ONE file (the first bake)
  <file>.json                    one compact file per RECORD family at its own path (time.json): the authored document without its white space
  <folder>.json                  one PACKED file per ITEM-FOLDER family (zones, stories...): decided, built with the first such family (M3)
```

**Record families** (a family born with its own record, `WallDocumentFamily<T>`): the bake writes the authored file compact; the host reads it with `session.Documents.Read(family, onRead)` (`WallDocuments`), from `Data/` in the Editor and from this copy on a device.

**Item-folder families, the packed file (shape decided; no code until M3's first family):**
- Android cannot list `StreamingAssets`, so a folder is one file: `StreamingAssets/<Wall>/<folder>.json`.
- `{"format": "<family>.pack", "version": <the family's version>, "items": [ ... ]}`.
- `items`: each item's compact document with its own header and `id`, in ordinal id order (an order the visitor sees lives at the list's owner, as `place_order`).
- Read by `session.Documents.ReadItems(family, onRead)`, once, cached as a record is.
- Rejected: one file per item + a manifest (N requests on Android); merged into `index.json` (grows the start's parse).

**`index.json`, as M1 writes it:**
- **Content:** the wall assembled from its documents (`WallDataFiles.Assemble`), as today's `WallConfigData` in its compact JsonUtility form. Three things are left out:
  - the developer switches, which are Editor state;
  - the author-only fields (§4);
  - the fields equal to their defaults, which `JsonUtility` restores on read, so they cost nothing to drop.
- **No header field.** `WallConfigData` has none, and `JsonUtility` does not read the separate `index.header.json` (below).
- **Why it stays `WallConfigData`:**
  - the runtime keeps its one model and its one parse: `WallConfigLoader.LoadFromStreamingAssets` and `JsonUtility.FromJson<WallConfigData>`, unchanged;
  - `WallSession.configPath` changes from `"LivingRoom/config.json"` to `"LivingRoom/index.json"`, and nothing else in the runtime changes in M1.
- **Header file:** `index.header.json`, `{format: "wall-runtime", version: 1, wall: "<wall id>", built: {data_hash, editor_version}}`. The loader reads it first (a few bytes) and refuses a runtime version it does not know: code and data ship together, so a mismatch is a build bug.

**Size for the LivingRoom** (from `livingroom_split.py`; `sample_output/SIZES.md`):

| | Bytes |
|---|---:|
| Today's shipped `StreamingAssets/LivingRoom/config.json` (+ its `.backup`) | 883,623 (+ 883,623 for the backup) |
| **M1's `index.json`** (compact, no defaults, no developer switches) | **≈ 119,700** |

## 3 · The section split (when the start budget asks; not M1)

The same bake gains section files when a measurement says so. The trigger:
- the index's parse on the reference mid-range Android phone takes more than **50 ms** (inferred budget; spike 2 sets it); **or**
- `index.json` exceeds **1 MB** (`data.md` §3.10's start budget).

The LivingRoom, at 120 KB, is far under both. The Panorama's ~150-300 places (2-3 MB of cards, inferred) will cross them.

```
StreamingAssets/<Wall>/
  index.json                     the start: every setting + every place's HEAD + zones + experience heads
  sections/<n>.json              one section's place CARDS + guide scripts + wall-life uses
  experiences/<kind>/<id>.json   one story / route / game / moment, whole (M4+)
  questions.json                 the question bank (when a game starts)
  media.json                     the baked media library: id -> address, kind, still, focus, caption, credit, label (M2)
```

**What goes where**

| Data | `index.json` | `sections/<n>.json` | `experiences/…` | Loaded |
|---|---|---|---|---|
| wall, markers, card, card-library, time, geo, terms, wall-life (looks, scenes), experiences' rules, guide, guidance | ✓ | | | at start |
| A place's **head**: every `POIData` field but `card`, plus the derived `section` | ✓ | | | at start (markers, LOD, clusters, search over every place, My list) |
| A place's **card** (`card`), **guide script** (`tour`), its own **On the wall** uses | | ✓ (by the place's section) | | on localising in that section; neighbours as the camera moves; another section's card when it is opened |
| Zones | ✓ | | | at start |
| Stories, routes, games, moments: **head** `{id, name, hook, len, icon}` | ✓ | | | at start (Explore's lists) |
| … their **body** (beats, stops, pages, a game's kind fields) | | | ✓ | when it starts |
| Questions | | | `questions.json` | when a game starts |
| Media records | | | `media.json` | at start (small: ~0.3 KB/record baked); the bytes come by Addressables (section × tier) |

- **A place's section is derived, never stored.** The bake computes it from the zones' shapes: the section zone that holds the place's position.
- A place in no section goes to section `0`. The LivingRoom has no zones, so everything would be section `0`.

**The LivingRoom, if it were split today:** index with place heads only 12,709 B, and its cards 107,703 B. This shows what the split moves: 90 % of the bytes are two showcase cards.

**Runtime side (when sections land):**
- `WallSession` reads the index, then asks a `SectionLoader` for `sections/<n>.json` as tracking localises.
- A card whose section is not loaded shows the sheet's loading state (Card Controls 4.6 › Loading and states) until the file arrives.
- The section file is `{cards: [{id, card, tour, on_wall}]}`, merged into the places by id.

## 4 · What the bake leaves out

| Left out | Today's fields | Why |
|---|---|---|
| Developer switches | `outline_preview`, `demo_field`, `displacement_demo`, `search_demo`, `effect_defaults.preview`, `orientation_settings.edit_mode_preview_enabled`, `card_settings.demo_card`, `card_settings.preview_language` | Editor state (EDITOR_INDEX §5.8). They also never reach `Data/`. |
| Author-only notes | the taxonomy rows' `details` (`CategoryStyleEntry`, `BadgeCategoryEntry`, `OutlineLevelEntry`, `HierarchyLevelEntry`, `LodBandEntry`, `SearchFieldDefinition`), `BlockKindSetting.details` | "Authoring-only" by their own comments (`WallConfigData.cs:720-725` `LodBandEntry.details`: "the runtime LODController reads only…") |
| Editor key memory | `POICardData.last_block_number` | Read only by `TaxonomyRowKeys.TakeBlockKey` (Editor) |
| Card templates | `card_settings.block_templates` | "The card never reads it" (`CardConfigData.cs:126`) |
| Later: `note`, `make.*` but `how`, review flags | (new families) | `data.md` §5 "author-only" |

- **The mechanism:** an `[AuthorOnly]` attribute on each such field. The bake writes a copy with those fields reset to their defaults, which drops them.
- **The test:** `AuthorOnlyFieldsTests` pins the list by reflection. Adding a field to it is a reviewed change with its reason in the attribute.
- **Verify each with a grep for runtime readers before marking it.** The table is the starting list, not a finding: only the three comments cited were checked.

## 5 · Its tests (`WallDataBakeTests`, EditMode)

1. **Baked = authored.**
   - Bake the LivingRoom into a temp folder.
   - Read `JsonUtility.FromJson<WallConfigData>(index.json)`, then `ToJson`.
   - It must equal `ToJson(Assemble(Load(Data/)))` with the switches at their defaults and the author-only fields reset. This is `redteam.md` T4's missing owner for the bake.
2. **Deterministic:** two bakes give byte-identical files.
3. **Clean:** no developer-switch key and no author-only key appears in any baked file (a key scan, so it also catches a future field).
4. **Refuses old data:** a fixture tree with one `version: 0` file makes the bake fail with the file's name.
5. **Validator gate:** a fixture with a dangling `place_order` id cancels `WallDataBakeStep` (the build preprocessor called directly, as `DevFeatureBuildCheck`'s tests do).

## 6 · Git

- `.gitignore` holds `/[Aa]ssets/StreamingAssets/*/` and `/[Aa]ssets/StreamingAssets/*.meta` (`aa*`, Addressables' own, has its own line): a new family never needs a line.
- `git rm` the committed `StreamingAssets/LivingRoom/config.json` and `config.json.backup` (with their `.meta` files). This is a developer-run step: the M1 builder does no git writes without the developer's go.
- The "both copies byte-identical" assertions are replaced by test 1.
- **Who reads the streaming copy today:** the 19 references to `TestPaths.WallStreamingConfig` are re-pointed to the authoring loader, because in the Editor the authoring tree *is* the source.
