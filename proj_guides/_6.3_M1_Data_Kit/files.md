# The files of `Apps/<Wall>/Data/`

Every file of a wall's authored data: its purpose, its top-level keys, where each key comes from in today's `WallConfigData`, and its EditorIndex node (`_6.1_Editor_Index/EditorIndex.json`).

Sources: `_6.0` §3, `data.md` §4-§5, `verdict_structure.md` §2.3 and §7, `_4.11` §3. The machine-readable forms are `schemas/*.schema.json`. The executable form of the M1 rows is `livingroom_split.py` (`NODE_FILES`, `EDITOR_STATE`, `NEW_KEYS`).

## How to read this

- **"M1 writes"** marks the files that the LivingRoom split writes today, at version 1. The other files are born with their block, at version 1 in their own shape.
- **Source** is the `WallConfigData` path, or **new** with its `_4.11` §3 (or `data.md` §5) source.
- **Node** is the EditorIndex number (`3.3.1` = Places › A POI › Identity).
- **Every file** starts with `format` (its family) and `version` (an integer). An item file also starts with `id`, which equals its file name.
- **Canonical form:**
  - defaults dropped;
  - the header first, then every key sorted;
  - 2-space indentation, LF, UTF-8 without a BOM;
  - floats in their shortest float32 form.

  The rules are in `livingroom_split.py`'s docstring.
- **One home per field.** `livingroom_split.py` refuses to split when a `WallConfigData` path has no home. When it runs on the LivingRoom, every path finds exactly one.

## The tree

```
Apps/<Wall>/Data/
  wall.json               M1 writes   3.1 the wall: identity, languages, media folders, the place order
  markers.json            M1 writes   Marker Config 2.1-2.6
  card.json               M1 writes   Detail Card 4.1, 4.2, 4.6 (the card, its sections, its controls)
  card-library.json       M1 writes*  Detail Card 4.3, 4.5 (the Block Library, the templates)
  terms.json              M1 writes   Languages & Terms 8.2 (glossary + synonym groups; the terms list later)
  words/card.json         M1 writes*  the wall's rewordings of the card's interface words (4.6 Aa, 8.3)
  places/<id>.json        M1 writes   ONE place, 3.3.1-3.3.7: identity, position, marker picks, its card, its guide script
  time.json  geo.json  questions.json  wall-life.json  experiences.json  guide.json  guidance.json      later blocks
  zones/<id>.json  stories/<id>.json  routes/<id>.json  games/<id>.json  moments/<id>.json            later blocks
  media/<home>.json       M2          the media records of one home (_wall, guide, pois/<id>, zones/<id>, ...)
  app/*.json              M2          the App tab's files while one app is one wall
```

`*`: these are written only when they hold something. For the LivingRoom both are empty (no kinds row, no template, no rewording), so the split does not write them. A missing node file means "every field at its default".

**There is no `dev.json`** (verdict §2.3). The developer switches are Editor state (§9 below).

---

## 1 · `wall.json` (family `wall`, node 3.1)

**Purpose:** the wall's identity, its languages, its media folders and the order of its places. It never holds a place's or a zone's own field.

| Key | Source | Node | Note |
|---|---|---|---|
| `wall_id` | `wall_id` | 3.1.1 | Becomes `id` in the block that builds 3.1.1. The wall's folder (`LivingRoom`) is PascalCase, so the rule "id = file name" does not apply here. |
| `wall_name` | `wall_name` | 3.1.1 | → `name: T` later |
| `immersal_map_id` | `immersal_map_id` | 3.1.2 | → `tracking.immersal_map_ids[]` later |
| `languages` | `card_settings.languages` | 8.1 | DC32: the wall's languages, the first is the fallback. Dropped when equal to the default `["en","pt"]` (as for the LivingRoom). |
| `media_resources_path` | `card_settings.media_resources_path` | 3.1.1 › Media | Retired by media homes (M2) |
| `default_media_library_resources_path` | `card_settings.default_media_library_resources_path` | 3.1.1 › Media | The wall's own stock (EDITOR_INDEX §5.8: "the wall's own stock → 3.1.1 › Media") |
| `place_order` | **new** (`data.md` §3.5; `_4.11` §3 `Wall.pois`, whose order was the list's) | 3.3 | Always written. Every `places/*.json` appears in it exactly once. |
| `name`, `plane`, `faces`, `picture`, `tracking`, `standing_spots`, `budget`, `rights`, `theme`, `sections_count`, `zone_order`, `label_numbers`, `under_river`, `topic_rank`, `captions` | **new** (`_4.11` §3 `Wall`; `data.md` §5) | 3.1.1-3.1.5, 2.3, 2.6 | In the schema as drafts (`x-status: draft`). Their blocks write them. |

## 2 · `markers.json` (family `markers`, Marker Config 2.1-2.6)

**Purpose:** every marker look and behaviour on this wall. A place only *picks* (a category, a level, a condition). The keys are today's names, moved as they are (`data.md` Appendix A).

| Keys | Source (`WallConfigData.`) | Node |
|---|---|---|
| `category_styles` | same | 2.1 Categories |
| `hierarchy_levels` | same | 2.2 Hierarchy Levels |
| `label_gap_ratio`, `label_font_size_ratio`, `label_font_key` | same | 2.3 Labels and tags (`label_*`) |
| `marker_shape`, `badge_shape`, `marker_outline_mode`, `outline_uniform_color_hex`, `marker_use_badge`, `badge_corner`, `badge_size_ratio`, `ring_size_ratio`, `icon_color_hex`, `icon_size_ratio`, `contour_spin_deg_per_s` | same | 2.4 Markers (marker looks, Symbols) |
| `badge_categories`, `outline_levels` | same | 2.4 › Condition (one scale) |
| `effect_defaults` (without `preview`) | same | 2.4 › Marker looks |
| `orientation_settings` (without `edit_mode_preview_enabled`), `lod_settings`, `zoom_settings`, `displacement_settings` | same | 2.5 |
| `select_filter_search`, `search_fields` | same | 2.6 Select, Filter & Search (owner: routes) |
| `tag_looks`, `conditions` as one scale, `effect picks`, `through-time` | **new** (`data.md` §5; Lab `D.wall.tags`, `D.wall.conditions`, `D.effects.picks`, `D.wall.markerTime`) | 2.3, 2.4 |

## 3 · `card.json` (family `card`, Detail Card 4.1, 4.2, 4.6)

**Purpose:** how every card of this wall opens, moves and is built around its blocks. Today these are `card_settings` minus the parts that have another home: `languages` → wall, `glossary` → terms, `strings` → words, `kinds` and `block_templates` → card-library, and `demo_card` and `preview_language` → Editor state.

| Key | Source (`WallConfigData.card_settings.`) | Node | Note |
|---|---|---|---|
| `enabled` | `enabled` | 4.1 | |
| `container` | `container` | 4.1 | Its rows are re-homed by EDITOR_INDEX §5.8 (Reduce Motion → 1.2; audio overlap and the earbud check → 1.5). The data moves when M2 builds those nodes; v1 keeps the object whole. |
| `navigation` | `navigation` | 4.2 (`bar.items`, `families`, `block_order`, `group_by`), 4.1 (`layout`, `accordion_one_open`), 4.6 (the rest) | |
| `sections` | `sections` | 4.2 | `start`, `divider`, `motion` and the top band become design cells (Style × Mode) with ProfileValues in M2 |
| `components` | `components` | 4.6 | |
| `locate` | `locate` | 4.6 | |
| `default_mode` | `default_mode` | 1.2 (§5.8) | → `app/components.json` when M2 builds 1.2 |
| `lenses`, `kinds` of the Lab's card (`D.card.ctl`, `states`, `hints`, `lensCfg`, `fb`) | **new** (`data.md` §5; `_4.11` §2) | 4.6, 4.7 | Card blocks M4-M7 |

## 4 · `card-library.json` (family `card-library`, Detail Card 4.3-4.5)

**Purpose:** the wall's Block Library and its own block templates.

| Key | Source | Node |
|---|---|---|
| `kinds` | `card_settings.kinds` (`BlockKindSetting`: switch, default variant, field defaults) | 4.3 |
| `block_templates` | `card_settings.block_templates` | 4.5 |
| `motions`, `interactions`, `effects`, `styles`, `patterns`, `family`, `replay` | **new** (`data.md` §5; Lab `D.blocks.*`) | 4.3, 4.4 |

## 5 · `terms.json` (family `terms`, Languages & Terms 8.2)

**Purpose:** the wall's one list of terms. Today it holds the glossary and the synonym groups. The Lab's one `terms[]` list (glossary, synonyms, person, style, era, function, motif, interest) replaces both in M2; the eras are already their own file, `eras.json` (§5b).

| Key | Source | Node |
|---|---|---|
| `glossary` | `card_settings.glossary` (`GlossaryEntry {term, definition: words}`) | 8.2 |
| `synonym_groups` | `synonym_groups` (`SynonymGroup {word, synonyms}`) | 8.2 |
| `terms[] {id, kind, words, definition: TA, page, span, short_name}` | **new** (`data.md` §5; Lab `D.wall.terms`, `src/card/terms.js`); its eras: §5b | 8.2 |

## 5b · `eras.json` (family `eras`, WallTime; Languages & Terms 8.2 > Eras)

**Purpose:** the wall's eras (Lab `D.wall.terms` of kind era, `src/card/terms.js`): spans of years the gallery's period keys, a media's `when` and a place's dates read. One record, `ErasDocument {format: "eras", version, terms: [TermEntry {key, kind: "era", name, short, from, to}]}`; names and short by language; `from` inclusive, `to` exclusive, "" = open; the key is the Lab's id (`er_baroque`). A missing file = no eras. WallTime's `EraRule` reads it (`TimeRule.Eras`); the Editor draws it at 8.2 > Eras.

## 6 · `words/<domain>.json` (family `words`)

**Purpose:** the wall's rewordings of interface words: the wall level of the wall → app → framework chain. It is replaced by a wall String Table if decision D5 adopts Unity Localization.

| Key | Source | Node |
|---|---|---|
| `strings` (in `words/card.json`) | `card_settings.strings` (`CardStringEntry {key, text}`) | 4.6 (each part's Aa), 8.3 Texts check |

## 7 · `places/<id>.json` (family `place`, Places › A POI 3.3)

**Purpose:** ONE place, edited together and loaded together. It holds the place's identity, position, marker picks, card and, later, its guide script, today spot and links.
- Its `id` equals the file name.
- Its order is `wall.json` › `place_order`.
- Its media records live in `media/pois/<id>.json` (M2), never here.
- **Derived, never stored:** its section (from the zones) and its "Used by".

| Key | Source (`WallConfigData.pois[i].`, `POIData`) | Node |
|---|---|---|
| `id` | `id` (header) | 3.3.1 |
| `name`, `summary` | same | 3.3.1 › Name and summary |
| `category`, `hierarchy_level_key` | same | 3.3.1 › What it is (picks from 2.1 and 2.2) |
| `has_status`, `status_pct`, `status_unknown`, `status_level_key` | same | 3.3.1 (the condition pick from 2.4's scale) |
| `search_keywords`, `search_keyword_fields` | same | 3.3.1 › Keywords |
| `position`, `position_verified`, `editor_rotation_deg`, `editor_rotation_x_deg`, `editor_rotation_z_deg` | same | 3.3.2 Position and shape (Scene-view handles) |
| `badge_category`, `has_custom_symbol`, `custom_symbol_key` | same | 3.3.3 Marker look |
| `card` (`POICardData {blocks[], last_block_number}`) | same | 3.3.6 Card |
| `card.hero`, `card.story[]`, `card.hidden_sections` | **new** (`_4.11` §3 Card) | 3.3.6 |
| `tour {source, steps[], quiz[], guess[], word[], find[], jokes[], asks[]}` | **new** (`data.md` §5; Lab `D.tour.*`). The place's guide script: verdict §2.3, "one file per place". | 3.3.7 Guide script |
| `regions`, `also`, `built`, `lost_in`, `today`, `facts`, `interests`, `links`, `soon`, `tags` | **new** (`_4.11` §3 Place) | 3.3.1, 3.3.2 |
| `on_wall`, `buttons_on_tap` | **new** (`_4.11` §3 `world.onWall`; `data.md` §5) | 3.3.5, 3.3.3 |
| `learn_more`, `note` (author-only) | **new** (`_4.11` §3 LearnMore; `data.md` §5) | 3.3.6, 3.3.1 |

## 8 · The families born later (no M1 data)

| File | Purpose | Its record (C#) | Node | Born in |
|---|---|---|---|---|
| `time.json` | axes, stops, highlights, the loupe, the day's looks and sounds | `WallTimeDefinition` | 3.1.4 | M1 (TimeState) / M4-M7 |
| `geo.json` | georeference, points, warp, fit (derived), layer settings | `WallGeoreference` | 3.1.2 | M4-M7 |
| `questions.json` | the question bank | `WallQuestion[]` | 3.1.6 | M9+ |
| `wall-life.json` | media looks, the wall's own uses, wall scenes | `EffectDefinition`, `EffectUse`, `WallScene` | 5.2, 3.1.5 | M3 |
| `experiences.json` | shared rules, medals, the month's challenge, the experience lists' order | rules records | 6.0 | M4-M7 |
| `guide.json` | the mascot, the voice, the ladder, the tour's defaults, Ask | `GuideConfig` | 7.1-7.5 | M1 (voice set) / M4-M7 |
| `guidance.json` | when the mascot speaks up | `GuidanceCatalog` | 7.4 | M4-M7 |
| `zones/<id>.json` | one section or find | `ZoneData` | 3.2 | M3 |
| `stories/<id>.json` | one story and its beats | `StoryDefinition` | 6.4 | M4-M7 |
| `routes/<id>.json` | one route (written stops and their pages) | `WallRoute` | 6.1 | M4-M7 |
| `games/<id>.json` | one game | `WallGame` | 6.2 | M9+ |
| `moments/<id>.json` | one show or journey | `WallMomentDefinition` | 6.3 | M4-M7 |
| `media/<home>.json` | the media records of one home | `MediaRecord` | 5.1 | M2 |
| `app/{profiles,screens,components,sound,policy,every-wall,feedback}.json` | the App tab, one file per node | app records | 1.1-1.7 | M2 |

Each has a draft schema. Its block writes the C# record and then regenerates the schema from the record, the way `--schemas` does today for the seven M1 families.

## 9 · Not wall data: the developer switches

They leave the wall's data at the split (EDITOR_INDEX §5.8). M1's import writes their LivingRoom values once into Editor state; `sample_output/editor_state_seed.json` shows them.

| Today (`WallConfigData.`) | LivingRoom value (non-default parts) | Goes to | Node (its Test) |
|---|---|---|---|
| `outline_preview` | all default | SessionState (`enabled`) + EditorPrefs (the rest) | 2.4 |
| `demo_field` | `level_counts` 5 × 4 | SessionState + EditorPrefs | 2.5 (LOD) |
| `displacement_demo` | all default | SessionState + EditorPrefs | 2.5 |
| `search_demo` | all default | SessionState + EditorPrefs | 2.6 |
| `effect_defaults.preview` | `base_poi_id: lamp_military` | SessionState + EditorPrefs | 2.4 |
| `orientation_settings.edit_mode_preview_enabled` | default (`true`) | EditorPrefs | 2.5 |
| `card_settings.demo_card` | `poi_id: painting` | SessionState | each section's Test (4.8 is LAB) |
| `card_settings.preview_language` | default (`""`) | removed: the scope bar's Language (0.2) | 0.2 |

**For M1 the fields stay on `WallConfigData`.** The runtime spawners read them there.
- Nothing writes them to `Data/`.
- The bake never writes them, so a device always sees them off.
- The Editor fills them from Editor state at load.
- Moving them into DevTools records is the restructure's job, not M1's.

---

## 10 · The LivingRoom, measured (`sample_output/SIZES.md`)

| | Bytes |
|---|---:|
| `config.json` today (4-space pretty, every default) | 883,623 |
| The same, compact | 205,871 |
| **`Data/`, canonical, 30 files** (wall, markers, card, terms, 26 places) | **312,887** (−65 %) |
| of which `places/lamp.json` and `places/painting.json` (the two showcase cards) | 150,782 + 130,100 |
| the other 24 places | 224 to 9,123 each |

`data.md` §3.8 estimated "~330 KB instead of 884 KB". The measurement agrees.
