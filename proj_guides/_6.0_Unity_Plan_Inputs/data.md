# The wall's data in Unity: files, folders, formats and schemas

**Planning input. Nothing in the project was changed.** Measurements come from the files on disk (2026-11-30). Estimates are marked
"(inferred)". Lab paths are relative to `proj_guides/_4.2_TileStories_Lab/lab_src/`, Unity paths to `TileStories/Assets/`.

**The recommendation in five lines**
1. **Authoring stays JSON, but split.** There is one file per domain for the settings, and one file per item for the lists whose
   items have their own foldout (places, zones, stories, routes, games, moments). Media records get one file per media home. Each
   field has one home.
2. **The POI Editor keeps one in-memory model** and loads and saves **documents** (one per file). It has per-document Undo, dirty
   flags, Save and the live Play Mode push. Today it snapshots the whole wall on every GUI scope, which does not scale.
3. **The runtime copy is generated, not committed.** A bake writes a compact **index** (everything the wall needs at start) plus
   **per-section** and **per-experience** files. Bytes (media, voice) go through **Addressables** groups, by section × tier and by
   voice set × language.
4. **Content words live inline with their owner**, as Language × Audience cells (one home, edited where used). **Interface words**
   live in word tables (Unity Localization or the framework's own tables: the developer's call). **Voice clips are keyed by a hash
   of their text**, as in the Lab, widened to 64 bits.
5. **Every file carries `format` + `version`.** Migrations run only in the Editor, as tested one-way steps. A validator runs on
   load, on save, and blocking at build.

---

## 1 · What exists today (verified)

**The files**
- `Apps/LivingRoom/config.json`: **883,623 bytes**, 16,238 lines, written by `JsonUtility.ToJson(_config, prettyPrint: true)`
  (`Editor/POIEditor/ConfigData/POIEditorToolWindow.ConfigFileIO.cs:30-31`).
- A byte-identical copy sits in `StreamingAssets/LivingRoom/config.json` ("Copy to StreamingAssets", `ConfigFileIO.cs:129-144`).
  Both copies are committed, and tests assert the two are byte-identical (`ElementDataRoundTripTests`).
- The runtime reads the whole file in one call: `WallConfigLoader.cs:42` (`JsonUtility.FromJson<WallConfigData>`). The path is
  `WallSession.configPath = "LivingRoom/config.json"` (`WallSession.cs:12`).

**What the bytes are**
- The 37 top-level keys are listed in Appendix A.
  - `pois` (26 places) is 212 KB compact, out of 226 KB.
  - Two cards hold almost everything. The Lamp has 62 blocks (358 KB pretty) and the Ribeira Palace 37 blocks (324 KB pretty).
  - That is **~6-9 KB of pretty JSON per block**.
- The visitor's words are 1,043 `LocalizedEntry` values, **42,544 characters**. They are about **5 % of the file**. The rest is
  structure and defaults:
  - **Indentation:** pretty print with a 4-space indent multiplies the size by 4.3. The file is 206 KB compact.
  - **Defaults:** 36 % of the compact form is default values. It drops to 131 KB with defaults removed.
  - **Every slot of every field:** `JsonUtility` writes them all, so every block field carries
    `number/flag/value/asset/asset_by_language/items` whether it uses them or not.
  - **Float noise:** `"badge_size_ratio": 0.36000001430511477`.
- There is no `schema` / `config_schema_version` field. `_0_work_plan.md:2618` planned one.

**The Editor's save path and history**
- **The history:** `DrawConfigMutationScope` (`ConfigHistory.cs:10-32`, 14 call sites) serializes **the whole config twice** around
  each drawn scope. Each step stores **the whole config as a string**, and the history has no cap (`ConfigHistory.cs:152-195`).
- **The live push:** after every change it fingerprints each domain and deep-copies the whole config
  (`LivePlayModeConfigDispatcher.cs:35-40`).
- **Validation:** `ConfigValidation.cs` gives non-blocking warnings. `Editor/Validation/` and `Editor/Baker/` are empty scaffolds
  ("Stage 4 config schema validator", "JSON to ScriptableObject bake step", `10-structure.md:839-840`).

**Words and media**
- The framework's interface words are a ScriptableObject, `CardStringTable` (`Runtime/UI/Screen/Cards/CardStrings.asset`, 42 KB
  YAML). The app has its own table (`LivingRoomCardStrings.asset`), and the wall rewords in `card_settings.strings`.
  - Unity's YAML escapes some non-ASCII strings (`CardStrings.asset:61`: `value: "N\xE3o avaliado"`).
- Media load through Resources (`ResourcesMediaSource`). `IMediaSource.cs:5-6` says "Addressables replace it at packaging time".

**Packages and git**
- No Addressables, no Unity Localization. Newtonsoft (`com.unity.nuget.newtonsoft-json` 3.0.2) is only a transitive dependency
  (`Packages/packages-lock.json:15`).
- `TileStories/.gitattributes` sends media (`*.mp3/.png/.jpg/.mp4`) to LFS and `*.asset` to `unityyamlmerge`. `*.json` has no rule.
- **(29 Dez)** Outdated. Addressables 5.0 and glTFast 6.19 are installed, with `m_BuildRemoteCatalog: 0`. The LFS rules live in the root `.gitattributes`, scoped to `TileStories/**`. They have no rule for `.glb` or `.bytes` (DH-18).

**Decisions on record that this report revisits**
- `EDITOR_INDEX.md:1061` **E6**: "One `config.json` per wall and one `CardStrings.asset` stay … Splitting files per POI would
  harm saving, Undo and loading."
  - That was judged at LivingRoom scale. §3 shows each of those three reasons reverses at the Panorama's scale.
  - E6's first sentence stays true and is the core of this design: "**the rule decides where you edit, not which file stores it**."
- `_0_work_plan.md:403-421`: JSON is the portable source of truth, and a baked `WallConfigAsset` is the runtime cache.
- `EDITOR_INDEX.md:2246`: media sub-folders per home (`_wall/`, `zones/<zone>/`, `pois/<poi>/`, `routes/<route>/`,
  `games/<game>/`, `guide/`), "a `home` field (guess: one `library.json` per wall)".

---

## 2 · Sizing: the Lab measured, the Panorama estimated

**The Lab, measured** (source literals, so roughly compact-JSON sized)

| Lab data | Where | Size | Count |
|---|---|---|---|
| Places (`D.wall.pois`) | `src/world/places.js` | ≤ 14.5 KB | 7 places, ~2 KB each with regions and On-the-wall uses |
| The showcase card (`D.poi.card` + `D.poi.story`) | `src/core/content.js` | 28.9 + 4.4 KB | 10 blocks, 11 story rows |
| The other places' cards (`POINTS`) | `src/core/content.js` | 12.7 KB | 21 blocks over 5 places (~2.5 KB each) |
| Stories (`D.wall.stories`) | `src/world/story-plan.js` | 55.0 KB | 5 stories, ~44 beat lines (~11 KB a story) |
| The question bank (`D.wall.questions`) | `src/world/wall-questions.js` | 22.5 KB | 16 questions (~1.4 KB each, Language × Audience) |
| Time (`D.wall.time`) | `src/world/time-plan.js` | 23.0 KB | 12 dated stops on its axes |
| Media records (`D.media`) | `src/core/media.js` | 66.8 KB | 59 records (~1.1 KB each); 25 pictures, 9 sounds |
| The guidance catalogue (`D.guidance`) | `src/guidance/catalog.js` | 84 KB | ~35-40 items |
| Terms, medals, scenes, the wall's uses | various | 2-4 KB each | 14 terms |
| Interface words | `src/core/words.js` + `realstrings.json` | ~1,450 + 173 rows | each `[key, owner, where, en, pt, fate, part]` |
| Voice set Ryan · Duarte | `voicebench/out/voicesets.js` | text 314k chars; word timings 0.91 MB; mouth 2.09 MB | 3,819 clips (1,920 EN, 1,899 PT); ~2,800 are current lines (brief) |
| Its audio | `voicebench/out/azure-ryan-duarte/pack-*.js` | 18 × 7.0 MB base64 = ~95 MB of MP3 | **~25 KB per line** |

The Lab's content words vary by **Language × Audience**: EN and PT × Expert and Fun, 4 cells (`src/core/scope.js` SCOPE_KINDS,
`src/core/profile.js:32`). Interface words vary by language only.

**The Panorama, estimated (inferred)**
- It is a 22 m U panel with ~10 sections (`_4.11:367`).
- The museum's building list is "150 POIs" (`_0_work_plan.md:2470`). The brief says hundreds: I size for **150-300 places**.

| Family | Count | Canonical authoring JSON | Loaded when |
|---|---|---|---|
| Places, head (identity, marker, position, regions, time, today, facts) | 150-300 | 2-4 KB each, **0.5-1 MB** | at start (index) |
| Places, card (hero, blocks, story rows) + guide script | 150-300 | 3-6 KB a short card, 30-60 KB a showcase (~30 of them), **2-3 MB** | per section / on open |
| Zones (≈10 sections + finds) | 50-80 | **~0.2 MB** | at start |
| Stories (with beats) | 20-40 | ~11 KB each, **0.3-0.5 MB** | heads at start, body on start of the story |
| Routes, games, moments | 10-20, 7-15, 5-10 | **< 0.2 MB** (written routes' pages more) | heads at start |
| The question bank | 200-400 | **~0.4 MB** | when a game starts |
| Time axes and looks, georeference, map layer settings | 1 each | **~0.15 MB** | at start |
| Terms (glossary, synonyms, people, styles, eras, motifs, interests) | 200-500 | **0.1-0.2 MB** | at start (search) |
| Media records | 1,000-1,500 | ~1.1 KB each, **~1.5 MB** authoring; ~0.3 KB baked | the baked library at start |
| Interface words (app + framework) | 1,600-2,000 rows × 2 languages | **~0.4 MB** | at start, per language |
| Voice lines per voice set | ~6,000-10,000 (per place ~30-50 lines over 2 audiences × 2 languages, + ~1,500 app lines) | manifest ~40 B/line = **0.3 MB**; timings + mouth ~0.8 KB/line, read with each clip | per language, by section |
| Voice audio per set | as above | ~25 KB/line, **~150-250 MB per set**, half per language | download after install |
| Media files | ~1,000-1,500 | pictures 100-150 KB, plus videos, layers, models: **~150-400 MB** | per section × tier |

**Totals (inferred)**
- Authoring data is **~6-9 MB** of canonical JSON over ~400-700 files.
- The runtime data is **~3-5 MB** compact, of which **< 1 MB is needed at start**.
- In today's format (one file, `JsonUtility` pretty, every default, ~6-9 KB per block, ~2,000-3,000 blocks), the Panorama's
  `config.json` extrapolates to **~20-25 MB**, and the same again for its committed copy.

---

## 3 · The options compared

### 3.1 One JSON vs split files

| | One file (today, E6) | Split per domain | **Split per domain + per item (recommended)** |
|---|---|---|---|
| Save | rewrites ~20 MB per Save | rewrites the touched domain (places alone ~3 MB) | rewrites only the dirty documents (5-60 KB each) |
| Undo memory and time (today's mechanism) | two whole-wall serializations per GUI scope; each step a whole-wall string (§1): **unusable at 20 MB** (inferred) | still MBs per step for any place edit | one document per step |
| Live push | whole fingerprint + deep copy per change | per domain | per document (one place re-applied) |
| Git diff and merge | one huge file; parallel sessions collide on it; GitHub truncates the diff | the places file still collides | a conflict only when two sessions edit the same place |
| Loading on the phone | all or nothing | all places or none | an index + per section (from a bake, §3.10) |
| Cross-file references | none needed | some | many, so validation is required (§3.6) |
| File count | 1 | ~20 | ~400-700 (+ `.meta` each) |

- **Granularity rule (uniform across domains):**
  - **A list node whose items open on their own sub-sections gets one file per item.** These are EDITOR_INDEX's [I] lists:
    places, zones, stories, routes, games and moments.
  - **A [D] node, or a list of plain rows, gets one file for the node.** Examples: Marker Config, Detail Card, Time, Terms,
    questions.
  - **Media records** get one file per media home (D20's folders), so a record and its files move together ("Move up").
- **A place stays one file** (identity → card → guide script):
  - its sub-sections are edited together, and the bake reads its head for the index;
  - a folder per place (`place.json`, `card.json`, `tour.json`) would triple the file count for little gain.

### 3.2 JSON vs ScriptableObjects vs both

| | A. JSON only (today) | B. SOs only | **C. JSON source + generated runtime copy (recommended; the work plan's shape)** | D. SO source + baked JSON |
|---|---|---|---|---|
| Edit outside Unity (agents, Python, a Lab exporter, translators) | yes | YAML: fragile (`m_Script` GUIDs, `[SerializeReference]` rids) | yes | no |
| Diffs | clean once canonical (§3.8) | noisier (YAML headers, `\xE3` escapes, `CardStrings.asset:61`) | clean | noisier |
| Undo / Save | own history (to fix, §3.9) | Unity Undo + per-asset dirty for free | own per-document history | Unity Undo |
| References | string ids, validated | GUIDs (rename-safe) | string ids; the bake resolves media ids to addresses | GUIDs |
| Polymorphic block fields | the generic field bag (today) | `[SerializeReference]` (brittle merges) | the field bag | either |
| Runtime parse | `JsonUtility` on the phone | none | compact JSON, small and split; an SO bake if spike 2 asks (§7 D3) | compact JSON |
| Cost from today | 0 | rewrite the Editor, the tests and the Lab port | the split + the bake | the highest |
| Fit with the rules | "configured in the Editor" | "Unity's normal way" | both: the Editor is the only writer; Unity's own assets (Timeline, prefabs, ThemeAsset, icon and media libraries) stay SOs | |

- **Why C.** It keeps everything already tested: `WallConfigData` and its round-trip tests, the 14 Editor scopes, the live
  appliers, and the shipped-config fixtures.
- **It keeps the Lab-to-Unity port a script.** The Lab's D.* are JSON-shaped.
- **It still uses ScriptableObjects where Unity's tools author the thing:**
  - `ThemeAsset` and the design tokens;
  - the icon, font and media libraries;
  - Timeline `.playable` assets for the acts and shows;
  - mascot prefabs and `MapLayerAsset`.
- **Read with JsonUtility, write with an Editor-only writer.** The runtime reads with `JsonUtility`, which is native and fast. The
  Editor writes the canonical form with an Editor-only writer: Newtonsoft (made an explicit dependency) or a small writer of our
  own.

### 3.3 StreamingAssets vs Addressables / a remote catalogue

| | StreamingAssets (today) | Addressables, local groups | Addressables, remote catalogue (CDN) | Play Asset Delivery / iOS ODR |
|---|---|---|---|---|
| In the install | yes | yes | no (downloaded) | per pack mode |
| Android 150 MB base cap (`_0_work_plan.md:2068-2073`) | the data fits; media and voice do not | the same | **yes** | yes |
| Update content without a store release | no | no | **yes** (catalogue update) | no |
| Partial load by section / language | by file paths (our code) | by labels | by labels, downloaded on demand | coarse packs |
| Offline after the first open | yes | yes | yes once cached | yes |
| Rule 20 ("use Addressables for wall content packaging") | no | yes | yes | Addressables can target PAD (inferred) |

**Recommended**
- **Data:** the baked runtime data goes in the install. Today that is a generated StreamingAssets folder. It can become a local
  Addressables group when Addressables arrive. Data must open offline and must match the code version.
- **Bytes:** Addressables **remote** groups.
  - Media are labelled `section:<n>` × `tier:essential|full|showcase`, which are the Library's pack tiers (5.5) and App › Policy's
    Wi-Fi rule (1.5).
  - Voice is grouped by `voice:<set>` × `lang:<xx>`.
- **Spike 3** (`_4.11 §10`) measures the download and the first open before this is fixed.
- **(29 Dez)** The limits, checked online:
  - Play Asset Delivery: 1.5 GB a pack, 4 GB in total, and the base ≤ 200 MB compressed.
  - iOS On-Demand Resources: deprecated from iOS 27, and new apps can no longer upload them from early 2027.
  - Apple Background Assets: Apple-hosted, 200 GB and 200 packs an app.
  - The remote catalogue on our own host stays the choice. Groups per wall × section × tier, the host and the runtime source: `data-homes.md` DH-19..22.

### 3.4 Unity Localization vs the framework's own word tables

- **Rule 20** says to use the Localization package "if and when text localization is implemented". The project instead built
  `CardStringTable` + `LocalizedEntry` + the wall → app → framework chain (E4).

| | Unity Localization (String Tables) | Own tables (today's `CardStringTable`, extended) |
|---|---|---|
| Interface words | Smart Strings (`{0}`, `{name}`, plurals), the system locale, pseudo-localization, CSV/XLIFF/Google Sheets round-trips, per-locale loading on Addressables | already built and tested; `{0}` / `{name}` by hand |
| The wall → app → framework chain | a resolver over three table collections (our code) | built |
| Audience variants | not native (key suffixes or a `choose` Smart String) | `LocalizedEntry` + an `aud` field |
| Content words (cards, stories, beats) | would move every word away from its place: **breaks "one home, edit where used"** | inline, with their owner |
| Voice clips | Localized Asset Tables could hold them | a manifest per set × language |
| Dependency | Localization requires Addressables | none |

**Recommended**
- **Content words stay inline** in the content files, as Language × Audience cells, whatever the choice. A table would split a
  place from its words.
- **For interface words: Unity Localization**, with one String Table Collection per owner domain (card, guide, onboarding,
  routes, play, …).
  - Smart Strings and translator round-trips are worth more than the existing tables once there are ~2,000 rows.
  - Addressables come anyway.
- **The wall's rewordings** become a wall-level table that the chain's resolver reads first.
- This is a developer decision (§7 D5), because it replaces a working mechanism.

### 3.5 IDs, references and stable keys

**Identity**
- **Every item has an `id`.** It is a lowercase slug, unique within its kind in the wall, set at creation, **never renamed and
  never reused**. It equals the file name: `places/ribeira_palace.json` has `"id": "ribeira_palace"`.
  - A display name is a word, never a key (the rule "never change an existing POI's identity fields").
- **Nested ids are unique within their parent**, with key memory as today (`POICardData.last_block_number`). Seen from outside,
  they are path-qualified: `ribeira_palace/block_13`, `the_kings_move/beat_4`.

**References**
- A reference is the target's id, never a copy (`_4.11 §3` "→").
- The field's schema declares its kind: an attribute such as `[RefTo(RefKind.Place)]` (inferred name), read by the validator and
  by the Editor's pickers.
- **A field that can name several kinds uses a typed prefix**, as the Lab already does: `media:<id>`, `place:<id>`, `zone:<id>`,
  `stop:<axis>/<stop>`, `term:<id>`, `story:<id>`.
- **Order is data at the list's owner.** `wall.json` holds `place_order[]` and `zone_order[]`, and `experiences.json` holds the
  experience lists' orders. A file missing from the order is a validator finding, and the Editor appends it.
- **Derived, never stored:**
  - "Used by N", which the Editor's reference index builds at load;
  - a place's section, which the bake computes from the zones' shapes;
  - the index files.

**Voice clips**
- A clip is keyed by **a hash of `lang|text`**, the Lab's rule (`VOICE_MAP.md §0`). The key is the content: an edited word shows
  at once as a missing recording, and identical lines share a clip.
- **Widen FNV-1a to 64 bits.**
  - At ~10,000 lines per set, the 32-bit collision chance is ~1 % (birthday bound n²/2³³) (inferred arithmetic).
  - The validator also checks for collisions.

### 3.6 Validation

`WallDataValidator` is pure C#, EditMode-tested, and fills the empty `Editor/Validation/`. Its findings name things, never ids
(`MessagesNameRowsNotKeysTests`). It checks four layers:
1. **Shape:** the `format` / `version` are known; required fields are present; enums and ranges are valid.
2. **Identity and references:** ids are unique, the file name equals the id, every reference resolves to the right kind, every
   item is in its order list, there is no orphan file, and voice hashes do not collide.
3. **Domain rules**, each kept in its domain's Rules and called from here. Examples:
   - a duplicated home (the Today Map block's own geo vs `place.today.at`, `_4.11 §3`);
   - missing words in a language or audience (Languages & Terms › 8.3 Texts check);
   - voice coverage;
   - `mediaProblems` (not approved, no still, no code twin, unknown input rights).
4. **Budgets:** the pack sizes against App › Policy's tier budgets.

It runs at three moments:
- **at load**: non-blocking;
- **at Save**: non-blocking, as today;
- **at build**: blocking on errors, through an `IPreprocessBuildWithReport` like `DevFeatureBuildCheck`.

### 3.7 Schema versions and migrations

**The version header**
- Every file starts with `"format": "<family>"` and `"version": <int>`, each family versioned on its own.
  - The runtime data classes carry the two fields.

**Migration steps**
- Migrations are Editor-only. Each is one step `vN → vN+1` over the raw JSON object (Newtonsoft `JObject` in the Editor
  assembly).
- They run at load, and the migrated document is marked dirty ("Save to keep it", like `TaxonomyRowKeys.RepairKeys` today).
- **The runtime never migrates.** The bake writes only current versions, and refuses older ones.

**Testing and removal**
- Each step is tested on a frozen fixture file (`Tests/Editor/Data/Migrations/<family>_v<N>.json`).
- A step is **deleted once no wall in the repo needs it** (a ratchet). This keeps to "no shims": no reader carries old shapes
  forever.
  - Today's "an old config loads on defaults" tests become migration tests.

### 3.8 Git-friendliness

**The canonical writer** has one implementation, used by Save, migrations and import scripts:
- UTF-8 without BOM, LF, a 2-space indent;
- the class's field order;
- floats in their shortest round-trip form (`0.36`, not `0.36000001430511477`);
- **fields equal to their initializer omitted.** `JsonUtility` restores them on read, so the writer compares against a fresh
  `new T()` and the round trip stays exact. A reflection test asserts it, the way `CardConfigRoundTripTests` does today.

**What that buys**
- Expected size: about 2.5 × the compact-no-defaults form, so ~330 KB for today's LivingRoom instead of 884 KB (inferred).
- Each Save touches only dirty files.
- Many small files are better for git than one huge one. Conflicts follow real overlap, and the history of a place is
  `git log places/<id>.json`.

**Attributes and generated files**
- Add `Apps/*/Data/**/*.json text eol=lf` to `.gitattributes`.
- Voice and media stay in LFS (already the case for `mp3/png/jpg/mp4`).
- **(29 Dez)** What goes where:
  - git = `Data/**` + the sources' hashes;
  - LFS = `Content/**` (add `.glb`, `.gltf`, `.ktx2`, `.webm`, `.m4a`, `Content/Tracking/*.bytes`);
  - backup only, never git = `SourceMedia/**` (2.1 GB for the Panorama) and the Editor-only backgrounds;
  - GitHub Free LFS gives 10 GiB of storage + 10 GiB of bandwidth a month (DH-18).
- **The runtime copy is generated and git-ignored**, which ends the 2 × 884 KB committed duplicate. The "both copies
  byte-identical" tests are replaced by a bake test.

### 3.9 Undo / Redo / Save and live sync to Play Mode

**`WallDocuments`, the in-memory side (Editor)**
- It holds one document per file: path, family, version, dirty flag, last-saved text.
- `WallConfigData` (extended per domain) is still assembled in memory, so readers, rules and tests keep one model:
  - `WallDataFiles.Split(config) → documents`;
  - `WallDataFiles.Assemble(documents) → config`;
  - both pure, with the round-trip test `Assemble(Split(c)) == c`.

**Undo**
- Each Editor node declares the document it writes: the open place, `markers`, `card`, …
- `DrawConfigMutationScope` snapshots **that document only**, so a step holds 5-60 KB instead of the wall.
- An edit across documents (deleting a place that stories point at, an id fix) is **one step with several document entries**.
- The history gets a cap in MB (inferred: 64 MB), with the oldest steps dropped.
- The alternative is Unity's Undo over hidden per-document ScriptableObject holders (`Undo.RecordObject`, as
  `EDITOR_INDEX.md:2250` proposes). It integrates with Edit › Undo History, but records whole holders and mixes with Scene Undo.
  **Keep the own history, per document** (§7 D7).

**Save**
- Save writes the dirty documents only, atomically (a temp file, then a rename).
- It runs inside `AssetDatabase.StartAssetEditing()/StopAssetEditing()`, so hundreds of `TextAsset` imports batch into one
  refresh.
- The runtime copy is no longer a manual "Copy to StreamingAssets":
  - **Play Mode in the Editor reads the authoring files directly**, through a `WallDataSource` with two implementations:
    Authoring (Editor) and Baked (device).
  - The build bakes the device copy.

**Live sync**
- `LivePlayModeConfigPush` sends **the changed documents**.
- The dispatcher's appliers subscribe by family (`place:*`, `markers`, `card`, `time`, …). A place edit re-applies that place's
  marker and its open card only.
- There is no more whole-wall fingerprint or deep copy per change.

### 3.10 Loading on a phone, and partial loading by section

**Order of loading (runtime, device)**
1. **At start:** read `index.json`, < 1 MB compact (inferred).
   - It holds the wall settings, Marker Config, card settings, time, geo, terms, the shared rules, the guide and guidance,
     **every place's head**, the zones, and the experiences' heads (name, hook, length, icon).
   - That is enough for markers, labels, LOD and clusters on the whole U, for Search / My list over every place, for the time
     control, and for Explore's lists.
   - `JsonUtility` on < 1 MB is tens of ms on a mid-range phone (inferred; spike 2 measures it).
2. **On localisation in a section:** read `sections/<n>.json`, 0.2-0.5 MB.
   - It holds that section's place cards and guide scripts, and its zones' and places' wall-life uses.
   - The section's `tier:essential` media and the voice manifest are prefetched.
   - Neighbouring sections load as the camera moves.
3. **On demand:** a card from another section loads its section file. An experience loads its own file (a story's beats, a
   game's questions) when it starts.
4. **Never preloaded:** media and clips. They load when a block binds and are released when it unbinds
   (`work plan performance rule 3`, `IMediaSource`).

**Cost**
- The bake makes the split, so authoring stays per place while the runtime gets few, section-sized files.
- **The cost is a rebuild of the runtime copy per build** (seconds; inferred), plus a bake test that a baked wall assembles to
  the same model as its authoring files.

---

## 4 · The recommended folder tree

```
Assets/Apps/Panorama/                       -- the wall's self-contained folder (no other wall referenced)
  Data/                                     -- AUTHORING source of truth: canonical JSON, written by the POI Editor only (and import scripts)
    wall.json                               -- Places > 3.1 The wall: identity, plane, languages + fallback, tracking ids, standing spots, budget, rights, theme override, place_order, zone_order
    markers.json                            -- Marker Config (tab 2): categories, levels, labels and tag looks, marker looks, badges, condition scale, orientation, LOD, zoom, displacement, Select Filter Search
    card.json                               -- Detail Card (tab 4) 1-2, 6-7: card, sections, components, kinds, locate, navigation, card controls, lenses' card rules
    card-library.json                       -- Detail Card 3-5: the Block Library (motions, interactions, effects, element styles, patterns) and block templates
    time.json                               -- Places > 3.1 > Time: axes, stops, highlights, the loupe, the day's looks and sounds
    geo.json                                -- Places > 3.1 > Tracking > Georeference + the map layers' settings (the bake writes Content/MapLayers)
    terms.json                              -- Languages & Terms > 8.2: one list (glossary, synonyms, person, style, era, function, motif, interest)
    questions.json                          -- Places > 3.1 > Questions: the question bank (WallQuestion)
    wall-life.json                          -- Library > 2 Media looks + the wall's own On the wall uses (EffectUse) and WallScene settings
    experiences.json                        -- Experiences > 0 Shared rules: route rules, themes, story rules, game rules, suggestions, offers, medals, the month's challenge, the experience lists' order
    guide.json                              -- Guide > 1-5: GuideConfig (the mascot, voice settings, ladder, tour defaults, games on the tour, Ask)
    guidance.json                           -- Guide > 4 The mascot speaks up: the GuidanceCatalog
    dev.json                                -- developer-only switches (demo field, previews, demo card); never baked into a release build (DevFeatureBuildGuard reads it)
    places/<place_id>.json                  -- Places > POIs: ONE place (3.3.1-3.3.10: identity, position and regions, marker picks, time and today, facts, links, On the wall, buttons on tap, card, guide script, lenses)
    zones/<zone_id>.json                    -- Places > Zones: ONE zone (section or find): shape, On the wall
    stories/<story_id>.json                 -- Experiences > 6.4: ONE story and its beats
    routes/<route_id>.json                  -- Experiences > 6.1: ONE route (written stops and their pages)
    games/<game_id>.json                    -- Experiences > 6.2: ONE game
    moments/<moment_id>.json                -- Experiences > 6.3: ONE moment (show or journey)
    media/<home>.json                       -- Library > 5.1: the MediaRecords of ONE media home (_wall.json, guide.json, pois/<place>.json, zones/<zone>.json, routes/<route>.json, games/<game>.json)
    words/<domain>.json                     -- the wall's rewordings of interface words (the chain's wall level); replaced by a wall String Table if D5 picks Localization
  Content/                                  -- the Unity assets the data names, authored with Unity's tools (LFS for binaries)
    Media/<home>/...                        -- media files by home, mirroring Data/media (replaces Resources/<Wall>/CardMedia; Addressables groups by section x tier)
                                            -- (29 Dez) today the records are flat in Data/media/m_<id>_<n>.json and the files sit by kind in Resources/<Wall>/CardMedia; target DH-16: Data/media/places/<id>/ + Content/Media/places/<id>/ + SourceMedia/<Wall>/places/<id>/ (same path, 3 trees)
    Voice/<set_id>/<lang>/<hash>.mp3        -- rendered guide lines, one clip each (generated by the render script; LFS)
    Voice/<set_id>/<lang>/manifest.json     -- hash -> duration, address (+ timings/mouth sidecars per clip or per pack)
    Scenes/<scene_id>.playable              -- Timeline assets for acts, shows and wall scenes (WallSceneActs)
    MapLayers/<layer>.asset                 -- GeoBake output (MapLayerAsset), generated in the Editor
    Tracking/<map_id>-<name>.bytes          -- Immersal maps (the file prefix is the map id, as today) and reference photos
    MarkerAssets/Resources/MarkerSymbols/   -- the wall's icon library (as LivingRoom today)
  Scripts/                                  -- the wall's own code (assembly TileStories.Panorama), as LivingRoom
  Tests/EditMode, Tests/PlayMode            -- the wall's own tests
  PanoramaScene.unity                       -- the playable AR scene

Assets/Apps/<App>/App/                      -- (D6) the app around every wall: App tab files
  profiles.json                             -- 1.1 audiences, visit lengths, depth, the visitor's defaults
  screens.json                              -- 1.3 Start, Onboarding, Main AR, On tap and its looks, Explore, Settings and You, Capture, Album
  components.json                           -- 1.2 the shared UI components' options and words (tokens stay in ThemeAsset)
  sound.json                                -- 1.4 UI sounds, haptics, the mix
  policy.json                               -- 1.5 what plays at once, device tier, comfort, pack tier budgets, the Wi-Fi rule
  every-wall.json                           -- 1.6 app-level uses and cross-wall routes
  feedback.json                             -- 1.7 FeedbackSettings and experiments (the endpoint's key is in the build settings, never here)

Runtime copy (GENERATED by the bake; git-ignored)
  StreamingAssets/Panorama/                 -- or a local Addressables group (D3)
    index.json                              -- everything needed at start (section 3.10)
    sections/<n>.json                       -- one section's place cards, guide scripts and wall-life uses
    experiences/<kind>/<id>.json            -- one story / route / game / moment, compact
    questions.json                          -- the bank, compact
    media.json                              -- the baked MediaLibrary: id -> address, kind, still, focus, caption, credit, label (no author-only fields)
    words/<lang>.json                       -- interface words per language (own tables only; Localization ships its own tables)
  Addressables remote groups                -- media: section:<n> x tier; voice: voice:<set> x lang:<xx>

Outside the wall (not wall data)
  ProjectSettings/TileStoriesAuthoring.json -- account-wide authoring settings (providers, caps, spend; never keys); Editor-only (inferred home)
  EditorPrefs / SessionState                -- the Editor's UI state (scope bar, foldouts, selection: the Lab's `ui`)
  The phone's save file / PlayerPrefs       -- the visitor's profile and progress (the Lab's `P`: RouteState, StoryMemory, the album, consent)
```

---

## 5 · Schema sketches: top-level keys and the one home of each field

**How to read the sketches**
- `T` is a word in every language. `TA` is a word cell list over Language × Audience, `[{lang, aud?, value}]`, where an empty
  `aud` means every audience (`LocalizedEntry` + `aud`).
- `→kind` is a reference by id.
- **Every file** also has `format`, `version` and (for items) `id`.
- Fields marked **author-only** (prompts, costs, jobs, notes, where-notes) are dropped by the bake.

**wall.json** (`WallDefinition`; it absorbs today's `wall_id`, `wall_name`, `immersal_map_id`, and `card_settings.languages` per
DC32)
```
{ id, name: T, plane {w, h, cm_per_unit}, languages {list, fallback}, picture: →media,
  tracking {immersal_map_ids[], reference_photos: →media[], gps_unlock_m, qr},
  standing_spots[], budget, rights {artwork_licence, scanning_permission}, theme_override,
  sections_count, place_order: →place[], zone_order: →zone[], label_numbers, under_river, topic_rank, captions[] }
```
One home: the wall's identity, languages and orders. Never a place's or a zone's own field.

**markers.json** (today's marker keys and taxonomies of `WallConfigData`, moved as they are)
```
{ marker {shape, badge_shape, outline_mode, ..., label_font_key}, categories[], badge_categories[], outline_levels[],
  hierarchy_levels[], condition_scale[], tag_looks[], effect_defaults, lod, zoom, displacement, orientation,
  select_filter_search, search_fields[] }
```
One home: every marker look and behaviour. A place only **picks** (category, level, condition).

**card.json / card-library.json** (today's `card_settings` minus `languages` → wall, `glossary` → terms, `strings` → words,
`demo_card` and `preview_language` → dev / Editor-only)
```
card.json:         { enabled, media_defaults, container, navigation, sections, components, kinds[], locate, controls, lenses }
card-library.json: { family, replay, motions[], interactions[], effects[], styles {<element>: [style]}, patterns[], block_templates[] }
```

**places/<id>.json** (`PlaceData`, the successor of `POIData`; `_4.11 §3` Place + Card + the GuideTour per marker)
```
{ id, name: T, summary: TA, keywords: T, category, also[], level, condition, status_pct,
  position {x, y}, position_verified, rotation {x, y, z}, regions[] {key, name, type, look, role, knots[]},
  custom_symbol, built[], lost_in, today {state, at {lat, lon}, from, wikidata, name: T},
  facts {people[] {term: →term, role}, styles: →term[], functions: →term[], motifs: →term[]}, interests[], links[] {place: →place, why: TA, state},
  on_wall: EffectUse[], buttons_on_tap[], soon, tags,
  card { hero {title: TA, eyebrow: TA, line: TA, focus, pictures: →media[], crop}, blocks[] {key, kind, variant, display, emphasis, when, tags, fields[]},
         story[] {key, words: TA, beat {...}}, hidden_sections[], last_block_number },
  tour { source: written|from_card, steps[] {id, text: TA, gesture, kind, request, after: TA, line_kind}, quiz[], guess[], word[], find[], jokes[], asks[] },
  learn_more[] {kind, title: T, url}, note (author-only) }
```
- **Not here (each has its own home):** the media records (→ `media/pois/<id>.json`), the section (derived from the zones), the
  questions (wall-level `questions.json`), the place's order (`wall.json`), and "Used by" (derived).
- **Block fields stay the generic bag** (`BlockFieldValue` / `BlockItemData`). The canonical writer drops the unused slots.
- A media field holds a `media:<id>` string instead of `asset` paths (`EDITOR_INDEX.md:2236`).

**zones/<id>.json**: `{ id, kind: section|find, name: T, reader: T, shape {type, knots[]}, on_wall: EffectUse[], finds_detail }`

**stories/<id>.json** (`StoryDefinition`)
```
{ id, name: T, kind, sure, sources[] {by, title: T, url}, hook: TA, teller, beats[] {key, line: TA, after_s, when {axis, stop|act|zoom},
  where {part|frame|spot|use|region|place}, what {media: →media, effect: →use, question: →question}, act, disputed, find, len},
  end {kind, line: TA, answer, offer}, tease: TA, gist: TA, callback: TA }
```

**routes/<id>.json**
```
{ id, name: T, from: places|story|mine|topic, story: →story, topics[], who, type, roles {}, lengths[], icon,
  stops[] {place: →place, line: TA, page: blocks[]}, words {start, arrive, links, end}: TA }
```
(`RouteState` is the visitor's: in the save file.)

**games/<id>.json**: `{ id, kind: hunt|puzzle|quest|rally|sort|guess|pairs, name: T, shown, + its kind's fields, collections[] }`

**moments/<id>.json**
```
{ id, kind: show|journey, name: T, along, scene: →scene, axis, len {}, base_s, parts[] {use: →use, at_s},
  stops[] {act|stop, seconds, line: TA}, stills[], words: TA, finale, watch }
```

**time.json** (`WallTimeDefinition`)
```
{ axes[] {id, kind: years|day, name: T, home: →stop, scale, stops[] {id, date, name: T, fun: T, imp, scene: →scene},
  highlights[] {span, name: T, zoom}}, loupe {on, stop, look, calm}, day_looks[], day_sounds[], date_sounds[], time_markers[] }
```
- `day_looks` folds into the looks' family if `_4.11 §9` q9 is accepted.
- `TimeState` is runtime only.

**geo.json** (`WallGeoreference`)
```
{ map_id, aligned, site {lat, lon, facing_deg, verified, name: T}, shore[], terrain[],
  points[] {wall {x, y}, map {lat, lon, z}, source, state, weight}, sections[], warp, fit (derived: written by the Editor, read only), layers[] {id, kind, on, source, style} }
```

**questions.json**: `{ questions[] {id, kind: place|where_today|year, shown, q: TA, ok: [→place|→zone] | ans, choices: →place[], why: TA, shows} }`

**terms.json**: `{ terms[] {id, kind: glossary|synonyms|person|style|era|function|motif|interest, words: T, definition: T, page: blocks[], span, short_name: T} }`
(This merges today's `card_settings.glossary` and `synonym_groups`.)

**media/<home>.json** (`MediaRecord`, `_4.11 §3`)
```
{ home, records[] {id, kind, name, file (relative to Content/Media/<home>/), size, role, files {per target}, format,
  fits {...}, source {by, from, url}, licence, credit: T, input_rights, caption: T, evidence {kind, sure, how: T},
  make {how, tool, model, prompt, takes, cost, job} (author-only but `how`), lods[], moves, still: →media, fallback,
  review, tier, focus [x, y]} }
```

**wall-life.json**
```
{ looks[] (EffectDefinition: id, kind, params, calm, reduced, still, cost), uses[] (the wall's own EffectUse),
  scenes[] {id, name: T, timeline (Content/Scenes asset path), stills} }
```

**experiences.json**
```
{ route_rules, route_themes[], story_rules, game_rules, suggest, offers[], medals[], challenge {on, id, name: T, goal, from, to, prize: T},
  order {routes[], stories[], games[], moments[]} }
```

**guide.json / guidance.json**: `GuideConfig` (the Lab's `D.guide` + `D.agent`, e.g. `voice {set, live, device, no_rec, speed,
speeds, answers}`, `ladder[]`, `gestures[]`, …) and `GuidanceCatalog` (`D.guidance`: `on`, `pace`, `ratio`, `items {id: …}` as
`items[]`).

**App files**: `profiles.json`, `screens.json`, `components.json`, `sound.json`, `policy.json`, `every-wall.json`,
`feedback.json` (`{endpoint_name, content, ask, study, sus, ueqs, metrics, experiments[] {id, what, on}}`).

**Interface words** (own tables, or the Localization table's metadata)
```
words/<domain>.json: { rows[] {key, owner, part, where (author-only), text: T, fate: new|retired} }
```

**Voice manifest**: `{ set, lang, provider, voice, lines[] {hash, dur_s, address} }`
- The word timings and the mouth data sit in a sidecar read with the clip.

**Runtime `index.json`** (derived, never edited)
```
{ wall, markers, card, card_library, time, geo, terms, experiences, guide, guidance, words_version,
  places[] {head fields + section}, zones[], heads {stories[], routes[], games[], moments[]} {id, name, hook, len, icon} }
```

---

## 6 · The Lab's D.* trees, mapped

| Lab root (STATE_MAP) | Goes to |
|---|---|
| `D.wall.pois[]` (`src/world/places.js`) + `D.poi.card / hero / story / solemn` + `POINTS` (`src/core/content.js`) | `places/<id>.json` (head, `card`) |
| `D.tour.*` (guideSteps, tours, tourQ, tourGuess, tourWord, tourFind, ptJokes, guideAsks) | `places/<id>.json` › `tour` (GuideTour per marker) |
| `D.wall.wallPois` | derived (the index); not stored |
| `D.wall.plane, langs, camCfg, scaleOk, standM, leashM, tooCloseM, budget, showSpot, spots, sectionsN, tiles, genSource, theme, labelNumbers, underRiver, topicRank, captions` | `wall.json` |
| `D.wall.zones` (`src/world/zones.js`) | `zones/<id>.json` (sections from `zone-plan`) |
| `D.wall.cats, levels, conditions, tags, displacement` | `markers.json` |
| `D.wall.time, timeMarkers, daySounds, dateSounds` | `time.json` |
| `D.wall.geo` | `geo.json` (baked layers → `Content/MapLayers`) |
| `D.wall.stories` | `stories/<id>.json` |
| `D.wall.routes` | `routes/<id>.json`; `routeRules, routeThemes, storyRules, gameRules, suggest, offers, medals, challenge` → `experiences.json` |
| `D.wall.games` | `games/<id>.json` |
| `D.wall.moments` | `moments/<id>.json` |
| `D.wall.scenes, onWall` (`src/world/wall-moments.js`, `src/core/effects.js`) | `wall-life.json` (+ Timeline assets) |
| `D.wall.questions` | `questions.json` |
| `D.wall.terms, facts` (`src/card/terms.js`) + `D.words.glossary` | `terms.json` |
| `D.wall.lenses` | `card.json` › `lenses` (the wall's); a place's own → `places/<id>.json` |
| `D.media[]` (`src/core/media.js`) | `media/<home>.json` by `home`; files → `Content/Media/<home>/` |
| `D.card.*` (ctl, secCfg, cardCfg, blockDefs, sections, states, hints, lensCfg, fb) | `card.json` |
| `D.blocks.*` (motions, inter, effects, styles, patterns, family, replay) | `card-library.json` |
| `D.guide.*`, `D.agent.*` | `guide.json` (GuideConfig; the mascot's models are prefabs) |
| `D.guidance` (`src/guidance/catalog.js`) | `guidance.json` |
| `D.words.tx` (UI words; `src/core/words.js`, `realstrings.json`) | interface word tables (framework / app / wall); `D.words.ov` (the wall's rewordings) → `words/<domain>.json` |
| `D.app.audiences, times, depth, defaultAudience, defaultLength, you` | `App/profiles.json` |
| `D.app.theme` / `D.theme` | the existing `ThemeAsset` (SO) + the app default in `App/components.json` |
| `D.app.components` | `App/components.json` |
| `D.app.start, onboarding, welcome, main, explore, settings, onTap, pointing, capture, album, shared` | `App/screens.json` |
| `D.app.effectPolicy, comfort, policy, motion, tagPlaying` | `App/policy.json` |
| `D.app.feedback` | `App/feedback.json` |
| `D.authoring` | `ProjectSettings/TileStoriesAuthoring.json` (account-wide, Editor-only) |
| `P.*` | the phone's save file / PlayerPrefs |
| `ui`, `D.poi.previewRows` | Editor-only state |
| `LAB` | nothing (PlayMode tests) |

A Lab exporter (Node, in `lab_src/tools/`, inferred) can write these files from D.*. This gives the Panorama its first real content
(the Ribeira Palace, the stories, time, geo) and gives Unity's tests the Lab's fixtures.

---

## 7 · The migration from today's single config.json

Each step is a block with its tests. The model (`WallConfigData`) is untouched until the domain blocks extend it.

1. **Add the header.** Add `format` + `version` to `WallConfigData` (version 1 = today's shape). Write the canonical writer and
   its round-trip test against the shipped LivingRoom config: every field survives, and defaults are restored on read.
2. **Split storage, same model.**
   - Write `WallDataFiles.Split / Assemble` and `WallDocuments` in the Editor, with `Assemble(Split(shipped)) == shipped`.
   - The POI Editor loads and saves the file tree.
   - A one-time Editor command writes LivingRoom's tree (`wall.json`, `markers.json`, `card.json`, `card-library.json` if any,
     `dev.json`, `places/*.json` ×26).
   - The dev switches (`outline_preview`, `demo_field`, `displacement_demo`, `search_demo`, `card_settings.demo_card`) move to
     `dev.json`. `preview_language` goes (`EDITOR_INDEX.md:2239`).
3. **Per-document Undo, Save and live push** (§3.9). The existing `ConfigUndoGroupingTests` and `LivePlayModeConfigTests` are
   re-pointed, and new tests cover a cross-document step and a one-place push.
4. **The runtime.**
   - `WallDataSource`: Authoring in the Editor, Baked on device.
   - The bake (fills `Editor/Baker/`) writes `index.json` and the section files at build.
   - `WallSession` loads the index, then sections.
   - Delete `config.json`, `config.json.backup` and both StreamingAssets copies.
   - Re-point the fixtures that read "the shipped config" (`ShippedWall`, `ReferenceCard`, `DemoWallIdentityTests`,
     `TextChecksTests`, `ShippedTextGlyphTests`, …) to the store.
   - Update `10-structure.md`.
5. **Validation:** `WallDataValidator` in `Editor/Validation/`, with the build gate.
6. **Media homes:** `Content/Media/<home>/` + `media/<home>.json` replace `Resources/<Wall>/CardMedia` and block `asset` paths.
   This is §6's block 1 ("Services: MediaRecord").
7. **Each new domain adds its file** at version 1 as its block is built, in `_4.11 §6`'s order: time → geo → the card's time and
   today → stories and moments → routes and Search → play → the end.
8. **Addressables** for media and voice after spike 3. The data group too, if D3 chooses it.
9. **The Panorama's tree** is created by the same tools, filled by the Lab exporter, then by the museum's real list.

---

## Decisions only the developer can take

**D1 · Where the wall's data is stored (amends E6)**
- The decision: whether the wall keeps one `config.json`. E6's first sentence (the rule decides where you edit, not which file
  stores it) stays either way.
- Options:
  - (a) one file;
  - (b) one file per domain;
  - (c) one file per domain + one per item for the [I] lists + media records per home.
- **Recommended: (c).** At the Panorama's size, one file is ~20-25 MB. Each Save, Undo step and live push would carry all of it,
  and every session would conflict on it.

**D2 · The authoring format**
- The decision: what the Editor writes and git stores.
- Options:
  - (a) JSON, the source of truth, with a generated runtime copy (the work plan's choice);
  - (b) ScriptableObjects only;
  - (c) SO source with baked JSON.
- **Recommended: (a).** It keeps every tested piece and lets scripts and the Lab exporter write content. Unity-authored assets
  (Theme, libraries, Timeline, prefabs) stay ScriptableObjects or assets.

**D3 · The runtime copy of the data**
- The decision: how the device gets the data.
- Options:
  - (a) baked compact JSON in StreamingAssets, generated at build and git-ignored;
  - (b) the same in a local Addressables group, which later allows content updates through a remote catalogue;
  - (c) a baked ScriptableObject (`WallConfigAsset`, `_0_work_plan.md:419`).
- **Recommended: (a) now, (b) when Addressables arrive.** Choose (c) only if spike 2 measures the JSON parse as a problem.

**D4 · Delivering media and voice after install**
- The decision: how the heavy bytes reach the phone. They are ~150-400 MB of media and ~150-250 MB per voice set (inferred).
- Options:
  - (a) Addressables remote groups on a CDN (which host: Unity CCD or a static host of our own);
  - (b) Play Asset Delivery / iOS On-Demand Resources;
  - (c) everything in the install. This breaks Android's 150 MB cap.
- **Recommended: (a)**, with labels by section × tier and by voice set × language, downloaded on the museum's Wi-Fi per App ›
  Policy. Spike 3 confirms. The host is your choice.
- **(29 Dez)** The host: Cloudflare R2 is recommended (no egress fee, free up to 10 GB). Also: one publish command, a manifest per wall, and download, update and delete per wall. All in `data-homes.md` DH-19..23, as an open question to the developer (Q-DH22).

**D5 · Interface words**
- The decision: which system holds the app's and framework's ~2,000 interface word rows.
- Options:
  - (a) Unity Localization String Tables (rule 20's default), one collection per domain, with a wall table first in the chain;
  - (b) the framework's own tables (`CardStringTable`), extended.
- Content words stay inline with their owner either way.
- **Recommended: (a)**, for Smart Strings and translator round-trips at this size.

**D6 · The home of the App tab's data**
- The decision: where app-level data lives when one app ships several walls (the work plan's museum app: Panorama, Chafariz,
  Mural).
- Options:
  - (a) inside each wall's folder (one app = one wall);
  - (b) an app folder `Apps/<App>/App/` that the app's walls share, while walls never reference each other.
- **Recommended: (b).** `EDITOR_INDEX` already names `app.json` for cross-wall routes and app media.

**D7 · Undo in the POI Editor**
- The decision: which Undo system the Editor uses.
- Options:
  - (a) keep the Editor's own history, made per document;
  - (b) Unity's Undo over hidden per-document ScriptableObject holders. This is Edit › Undo History integration, as
    `EDITOR_INDEX.md:2250` proposes.
- **Recommended: (a).** It is the smallest change to a tested mechanism, and it does not mix with Scene Undo.

---

## Appendix A · Today's config.json, key by key → its new home

| Key (compact size) | New home |
|---|---|
| `wall_id`, `wall_name`, `immersal_map_id` | `wall.json` |
| `marker_shape` … `label_font_library_resources_path`, `marker_icon_library_resources_path`, `contour_spin_deg_per_s` | `markers.json` › `marker` |
| `category_styles` (1.2 KB), `badge_categories` (0.8), `outline_levels` (0.8), `hierarchy_levels` (2.1) | `markers.json` |
| `effect_defaults` (1.4), `lod_settings` (0.9), `zoom_settings`, `displacement_settings`, `orientation_settings`, `select_filter_search` (1.2), `search_fields` | `markers.json` |
| `synonym_groups` | `terms.json` |
| `pois` (212 KB; 26 places) | `places/<id>.json` |
| `card_settings` (2.4 KB) | `card.json`, except `languages` → `wall.json`, `glossary` → `terms.json`, `strings` → `words/`, `demo_card` → `dev.json`, `preview_language` → removed |
| `outline_preview`, `demo_field`, `displacement_demo`, `search_demo`, `effect_defaults.preview`, `orientation_settings.edit_mode_preview_enabled` | `dev.json` |

## Appendix B · Method and caveats

**What was measured**
- `config.json` was measured with Python: top-level sizes, per-POI and per-block sizes, compact and no-defaults forms, and the
  `LocalizedEntry` count and characters.
- The Lab data were measured as JS literals by a bracket-matching script (`scratchpad/uplan/data/measure.py`).
  - Where a comment broke the match, the figure was re-taken by hand (`D.media` 66.8 KB / 59 records; places ≤ 14.5 KB).
  - The figures are literal sizes, close to compact JSON. The Lab's `T()` / `TAud()` helpers are shorter than the JSON they
    expand to.
- The voice set was measured from `voicebench/out/voicesets.js` (manifest) and the pack sizes on disk.
- Nothing was run in Unity or in the browser.

**What was estimated (inferred)**
- The Panorama's place count (150-300) and its card mix.
- The voice lines per place, phone parse times, and download sizes.
- Spikes 2 and 3 should replace them with measurements.
