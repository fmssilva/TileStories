# _6.3 · M1's data kit: the wall's data split

This is the specification the M1 builder works from for M1's first part: splitting the wall's one `config.json` into documents, once, for the LivingRoom (`_6.0_Unity_Implementation_Plan.md` §3, §4 M1, §9).

The decision is made. The design is `_6.0_Unity_Plan_Inputs/data.md`, as corrected by `verdict_structure.md` §2.3 and §7:
- there is no `dev.json`;
- a place is one file holding its card and its guide script;
- the first bake writes one `index.json`.

## The kit

| File | What it is |
|---|---|
| `files.md` | Every file of `Apps/<Wall>/Data/`: its purpose, its keys, each key's source in today's `WallConfigData` (or "new" with its `_4.11` §3 source), and its EditorIndex node |
| `schemas/*.schema.json` | One JSON Schema per family (22 files).<br>- **Generated from the C# model** by `livingroom_split.py --schemas`: `wall`, `markers`, `card`, `card-library`, `terms`, `words`, `place`. Each carries its defaults, `x-from` and `x-editor-node`, and the drafts of its future keys.<br>- **Hand-written drafts:** `zone`, `story`, `route`, `game`, `moment`, `time`, `geo`, `questions`, `wall-life`, `experiences`, `guide`, `guidance`, `media`, `app`.<br>- **Shared:** `common` holds the header, ids, references, `ShownTags`, and the cells `Words` (Language × Audience, `"en|fun"`), `LangWords` (`"en"`) and `DesignCell` (`"style:premium|mode:light"`), as `src/core/scope.js` defines them. |
| `livingroom_split.py` | The reference Split / Assemble / canonical writer, reading the model's fields and defaults from the C# sources. `--check` proves the round trip; `--fixtures` writes the v1/v2 migration pairs. |
| `sample_output/` | Its result for the LivingRoom: `Data/` (30 files), `editor_state_seed.json`, `SIZES.md`, `_fixtures/migrations/`. **It is also the golden file** for the C# writer. |
| `runtime_bake.md` | What the generated `StreamingAssets/<Wall>/index.json` and the later section files hold, and when the bake runs |
| `undo_and_io.md` | Per-document undo, Save, the live push, the migrations (v1 → v2) and the validator's first rules, mapped to `ConfigHistory.cs`, `ConfigFileIO.cs` and the live push. It lists the classes and files to change. |

Run it again with `python livingroom_split.py sample_output --check --fixtures`. It reads `TileStories/Assets/...` and writes only into the folder you give it; it refuses a folder inside Assets.

## The result (2026-11-30)

| | Bytes |
|---|---:|
| **Before:** `Apps/LivingRoom/config.json` | **883,623** (the same again in `StreamingAssets`, and two `.backup` copies) |
| Before, compact | 205,871 |
| **After:** `Data/`, 30 canonical files (`wall`, `markers`, `card`, `terms`, 26 `places/*`) | **312,887** (−65 %) |
| The runtime `index.json` the first bake would write | ≈ 119,700 |
| … of which the place heads (what a later index keeps) | 12,709 |

`--check`:

| Check | Result |
|---|---|
| assemble(split(c)) == c, with the dropped defaults ignored | **PASS** |
| defaults restored and Editor state merged == c, every float as the same float32 | **PASS** |
| the split is idempotent (same bytes) | **PASS** |
| the files on disk match the canonical text, byte for byte | **PASS** |
| every file, and every fixture, validates against its schema | **PASS** |

The model: 58 classes and 217 constants were read, with **no unresolved initializer** and **no config key outside the model**. Every `WallConfigData` path has exactly one home.

## The M1 builder's steps

Each step comes with its tests (`40-testing.md`). Each new test is seen failing once.

1. **The map and the file classes** (`undo_and_io.md` §1): `WallDataFileMap` (the rows of `files.md`), the six file classes, and `DocumentHeader`.
   - Test: every serialised `WallConfigData` path has one home.
2. **`WallDataFiles.Split` / `Assemble`**, pure.
   - Test: `ToJson(Assemble(Split(shipped))) == ToJson(shipped)`.
3. **`CanonicalJsonWriter`**, Editor only.
   - Golden test: its output for the LivingRoom is byte-identical to `sample_output/Data/`.
   - `DefaultsPinnedTests`.
4. **`LegacyConfigImport`**: the menu command writes `Apps/LivingRoom/Data/` and seeds Editor state from the old switches (`DevSwitchStore`).
   - Run it once. The written tree must equal `sample_output/Data/`.
5. **Loading:** `WallDataStore.LoadAuthoring`, `IWallDataSource` (Authoring, Baked) and `WallSession` through it.
   - Re-point the 40 + 19 fixture readers to `TestWall.Load()`.
6. **Per-document undo, Save and the live push** (`undo_and_io.md` §2-§3).
   - Re-point `ConfigUndoGroupingTests` and `LivePlayModeConfigTests`, and add the new ones.
7. **`WallDataValidator`** V1-V8 (`undo_and_io.md` §5), with today's seven checks moved in.
8. **`WallDataMigrator`** with the `v1 → v2` step and its fixture tests, `Current` still 1 (see Q1). Newtonsoft becomes an explicit Editor dependency.
9. **The bake** (`runtime_bake.md`): `WallDataBaker`, `WallDataBakeStep`, `index.header.json` + `index.json`, and `WallDataBakeTests`.
   - Then delete `config.json`, `config.json.backup`, `generate_config.py`, the StreamingAssets copies and the "Copy to StreamingAssets" button.
   - Add the `.gitignore` line. The git removal is the developer's step.
10. **Update** `10-structure.md` (the new files, the gone ones) and EDITOR_INDEX §5.8's storage line (Q3).

## Acceptance

- [ ] `Apps/LivingRoom/Data/` exists and is byte-identical to this kit's `sample_output/Data/`. No `config.json` remains in `Apps/LivingRoom` or `StreamingAssets`.
- [ ] The C# round trip, the golden writer test, the one-home test, `DefaultsPinnedTests` and the bake tests are green. The Core tier is green, with the same test names (re-pointed fixtures only).
- [ ] An edit on one place records a step that holds only that place (smaller than 10 % of the wall), saves only `places/<id>.json`, and pushes only `Marker`, `PoiLevel` and `Card`.
- [ ] Undo restores an inserted or deleted place in one step: the file and `place_order`.
- [ ] A build bakes `StreamingAssets/LivingRoom/index.json` (≈ 120 KB). It is cancelled by a validator error, and no developer-switch key ships.
- [ ] The app on the Android phone loads the LivingRoom from the baked copy: the same markers and cards as before (the M1 device check).
- [ ] The **300-place measurement** (M1's Editor item) runs on a synthetic tree made by copying LivingRoom places with new ids. It records load, Save of one place, one undo step and a repaint, for the shell decision.

## Open questions, with recommendations

**Q1 · When content words become cells (v2) in the data**
- **What it is about:** the files keep today's per-language lists at version 1. Version 2 stores each content word as Language × Audience cells (`"en|fun"`) and each interface word as a language cell. This is the shape the Lab's scope model uses and the schemas already describe. Turning it on means the runtime reads cells: the 48 files that use `LocalizedEntry` would change.
- **Options:**
  - (a) M1 builds the migrator, the step and its fixture tests, and M2 turns it on with ProfileValues;
  - (b) M1 turns it on too;
  - (c) everything waits for M2.
- **Recommendation: (a).** The step is decided, pure and small, and the fixtures exist. Re-pointing 48 readers belongs with ProfileValues and the scope bar (M2), not in a walking skeleton.

**Q2 · How cells are stored**
- **What it is about:** the full cell table writes the same text once per audience ("For everyone" fills every empty cell). The lamp's file grows from 151 KB to 240 KB at v2. A folded form (one cell for every audience) would be smaller, but it is a base "All", which the cell model retired.
- **Options:**
  - (a) the full table, as decided (plan §3, EDITOR_INDEX §1.4);
  - (b) a folded encoding.
- **Recommendation: (a).** Words are about 5 % of the content. The growth is mostly indentation, which costs nothing at runtime (the bake is compact). It keeps "every option is equal".

**Q3 · EDITOR_INDEX §5.8's storage line contradicts the plan**
- **What it is about:** §5.8 (hand-written) says content words go into "Unity Localization's content table keyed by locale and audience". `_6.0` §3 and `data.md` §3.4 say content words stay inline with their owner, and Localization holds interface words only.
- **Recommendation:** correct §5.8 to the plan's rule: content inline, interface words per decision D5. This kit follows the plan.

**Q4 · Dropping defaults makes initializers data**
- **What it is about:** a file omits every field equal to its C# initializer. Changing an initializer later changes every wall that omitted it. The LivingRoom's `languages` is omitted, for example, because it equals the default `["en","pt"]`.
- **Options:**
  - (a) drop every default, and pin the initializers with `DefaultsPinnedTests`, so a change needs a migration or an explicit note;
  - (b) never drop identity fields (languages, ids, names);
  - (c) never drop anything.
- **Recommendation: (a).** One uniform rule, the 65 % saving, and the risk caught by a test.

**Q5 · Whether JsonUtility restores dropped fields inside nested objects and list elements**
- **What it is about:** the design assumes `JsonUtility` fills a missing field from its initializer at every depth: in a list element and in a nested class. The Python check proves the logic, not Unity's behaviour.
- **Recommendation:** make the C# round-trip test (step 2) M1's first test. If Unity leaves a list element's field at the type default instead of the initializer, the writer keeps that class's defaults inside lists (one switch in `CanonicalJsonWriter`). The round-trip test shows which.

**Q6 · Where the developer switches live during M1**
- **What it is about:** they leave the data, but the runtime spawners read them on `WallConfigData`.
- **Options:**
  - (a) keep the fields on `WallConfigData` for M1, filled from Editor state and never saved or baked;
  - (b) move them to DevTools records now.
- **Recommendation: (a).** It is no behaviour change for the spawners, and the move belongs to the restructure's DevTools domain.

**Q7 · The trigger for section files**
- **What it is about:** the first bake writes everything into one `index.json` (≈ 120 KB for the LivingRoom). Section files come when the start budget asks.
- **Recommendation:** set the budget with spike 2 on the reference phone. Until then, use parse ≤ 50 ms or index ≤ 1 MB (inferred). The Panorama will cross it; the LivingRoom will not.

## Notes

- **No Unity was opened and no test was run.** Every C# claim above is a plan, checked against the code as read (line numbers 2026-11-30).
- If M0b moves the folders before M1, the "(after M0b)" paths in `undo_and_io.md` apply.
