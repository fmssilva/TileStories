# C · The Editor's information architecture (independent review)

- Read only. Sources: `TileStories/Assets/Framework/PoiEditor/EditorIndex.json` (index 1, 2026-12-01), `lab_src/src/editor/*.js`, the Lab's saved `selftest_*.json`, `PoiEditor/Editor/**`, `Services/Editor/Design/`.
- Counts are from the JSON by script; "rough" marks an estimate. Nothing was run in Unity or the Lab.
- Tabs, top-level nodes and cross-tab moves are the developer's call: every move below is a proposal.

## 0. Numbers

| Tab | Rows | decided | later | Unity-only | Milestones touched |
|---|---|---|---|---|---|
| 0 Editor tools | 49 | 35 | 3 | 11 | 4 |
| 1 App | 197 | 183 | 13 | 1 | 14 |
| 2 Marker Config | 30 | 17 | 5 | 8 | 3 |
| 3 Places | 108 | 88 | 15 | 5 | 9 |
| 4 Detail Card | 43 | 38 | 4 | 1 | 7 |
| 5 Library | 34 | 22 | 11 | 1 | 4 |
| 6 Experiences | 44 | 33 | 11 | 0 | 6 |
| 7 Guide | 79 | 70 | 7 | 2 | 6 |
| 8 Languages & Terms | 10 | 10 | 0 | 0 | 1 |
| **All** | **594** | **496** | **69** | **29** | |

- 92 nodes, 183 parts. Unity drawers registered: 32 ids, covering 31 parts (17 %).
- Decided rows by block: M2.0 63 (+8 shared with M2), **M2 84**, **M3 80**, M5 61, M11 21, M10 17, M6 17, M9 17.
- Densest nodes (rows): 1.3.5 On tap 24 · 1.2.1 Looks 20 · 3.3.6 Card 17 · 7.2 The tour 15 · 1.3.2 / 1.3.3 / 6.1 14 each.
- 61 decided rows bundle several things in one name ("A · B · C"): 151 elements. The real row count is nearer 700; 4.6 holds 20 elements in 6 rows, 1.3.5 holds one per row. Counts are not comparable between nodes.
- Of 380 decided, editable, shipped rows (row / list / group / itemList / words; no LAB or DEV): **170 have a row-unique data key, 197 share a key with other rows, 13 have none.**

---

## 1. MUST FIX BEFORE M2

### M1 · Unity cannot draw a row from the index: it reads parts, not rows
- `Shell/EditorIndex.cs:42-46`: `Row` holds `Id, Name, Part, To, Status, Flag`. No `help`, `data`, `kind`, `registry`, `max`. The outline (`Shell/POIEditorToolWindow.Outline.cs:119-144`) draws a part by its hand-written drawer or one dimmed line.
- So 594 rows of (i) text, the "source of truth", are prose Unity never shows. The drawers retype them: `Services/Editor/Design/POIEditorToolWindow.DesignSystem.cs:31-37` (`KnobNames` copies 14 row names), `:79-92` and `:109` (help strings written again, different from the index's).
- Legacy cost of that habit: `MarkerConfig/` 3,952 lines (1,325 in `*Help.cs`), `DetailCard/` 3,832 (1,006 help), `Places/` 3,955.
- The index cannot feed a generic drawer today either: 197 decided rows share a key (`D.guide` × 21, `D.card.ctl` × 8, `D.wall.onWall` × 8, `D.card.blockDefs` × 7, `D.wall.routes` × 6…), options live in help prose ("Sharp · Soft · Round"), the cell's dimensions live in help prose ("A design cell (Style · Mode)", 33 rows).
- **Index change:** each decided row gets `data` = its exact path, `options` (the closed list, keys + names), `cell` (`none | style-mode | audience | depth | audience-depth | language`), `default`. `render_index.py` fails a decided editable row without them, block by block (M2 rows first: 84). Unity's `Row` reads `Help`, `Data`, `Kind`, `Options`, `Cell`; drawers take name and help from the row.

### M2 · The registry check enforces M1 only; `shown` is stale
- `Shell/EditorPartRegistry.cs:17`: `BuiltNowBlock = "M1"`. The legend promises "a part whose block is in BuiltBlocks". M2.0 is done and unchecked.
- Index says `shown: planned` for 1.2.1-1.2.5; all nine of their parts have drawers. Index says `shown: built` for 4.3 Blocks and 4.5 with **no** part drawn under their ids (`s3` is not registered; `tpl:*` neither); 2.6 `built (part)` 1 of 5.
- `places:pois` is a drawer id that is no part (a list node's items): fine by the rule, but it hides 3.3.1-3.3.7's 20 parts from the check.
- **Index change:** `shown` generated from the registry, never typed. `BuiltBlocks = { M1, M2.0 }`, M2 added at its close.

### M3 · "decided" rows the Lab itself reports as NO EFFECT
- Last saved self-tests (`lab_src/selftest_*.json`, 30 Nov-1 Dec): card 8, exp 12 (+1 NO DEMO), global 8, guide 7, library 384. `ROUND_L3.md:19` records "Rec A: Unity backlog", yet the index keeps them `decided` ("settled in the Lab: data shape, rows, flow, look").
  - 4.3 › In the world (`blockDefs.*.stage`, 4 kinds).
  - 7.2 › In the world (`tourWhere = card`, `wtSize.*` × 6).
  - 2.3 › Playing (`D.app.tagPlaying.*.pic` × 5; the index's key says `D.effects.looks`: wrong).
  - 2.6 › Search box › What it finds; 1.3.6 › Today's city Off.
  - 6.0 › Games › With a family; 6.2 › Games › Order, Shows as × 8, Quick plays; 6.1 › Interests · Icon (no demo).
  - 5.1 › Each record › Input rights (384 = one field × records × values: metadata, the self-test classes it wrongly).
- **Index change:** those ten rows get `effect: "unproven in the Lab"` and their block's builder brief names the behaviour to build. `decided` stays for the data shape only.

### M4 · On tap: two models, in four nodes (the known miss, wider than reported)
- 1.3.5 keeps five pre-L2b rows beside Recipe + Compose (none has a `block` or a `mark`):
  - **The app's default layout** (`D.effects.picks`) vs Recipe (`D.app.onTap.recipe`).
  - **On-tap layouts** [list, `D.effects.looks`]: "placement, actions, distance, the screen card" vs Compose › Body, Facing, Buttons place and Line at most.
  - **Button groups** [list]: "Radial, capsule, in the tag, dock, tiles; at most; labels under icons" vs Compose › Buttons place, Button look and the item lists' `max`.
  - **Button labels · when the phone moves · Ask field** vs each item's words and Compose › Facing.
  - Lab code: `editor/world-rows.js:241` still appends `ownbar("tap:looks")+ownPanels("tap:looks")` after the composer (`:235`).
- The old picks are still wired outside 1.3.5: 2.4 › The wall's default picks ("On-tap layout"), 2.2 › Each level ("picks: point, region, tag, model, On-tap"), 3.3.3 › On-tap layout (`on_tap.tap_layout`) beside 3.3.3 › On tap › Marker with a model or region (new).
- 2.3 › The tag looks is `later` ("label, chip, card, immersive, panel") while decided rows pick from it (2.2, 1.3.5); Compose › Body is the same family under new names.
- **Index change:** retire the five rows; 2.2 / 2.4 / 3.3.3 pick a **Recipe** (wall, level, place: the same cascade, one vocabulary); 2.3 › The tag looks becomes "the recipes' bodies at rest" or retires. Add the Lab's reference row "Its categories → 2.1" (`world-rows.js:235`), missing from the index.

### M5 · Cues and sound: one list split over two nodes, a circular pointer, six homes
- One array, two nodes: `D.app.cues.cues` is filtered by id into 1.2.5 › Cues (six UI cues) and 1.4 › Cues (`editor/card-tab.js:124-127`). The index gives 1.4 › Cues the key `D.app.sound`: wrong. Same row name on both nodes.
- Circular: 1.4 › The cues' channels is a reference **to 1.2.5**; Unity's 1.2.5 drawer says "Haptics, their strength and Sounds: 1.4 Sound and haptics (M2)" (`DesignSystem.cs:303-304`). Nobody draws the channels. The index row 1.2.5 › Cues › Haptics · Strength · Sounds · Volume has `part: null`.
- 1.3.3 › Settings shows still says "Haptics in 1.4".
- Sound also lives in: 1.5 › Sound (key `D.card.cardCfg`: an app policy written into the card's config), 4.1 › Sound (no data key; "which Cue (1.4)"), 1.4 › The audio mix vs 7.1.2 › Music › Under the voice, 1.3.3 › Sound and motion, 3.1.4 › The year's sounds / The day's beds.
- **Index change:** one node owns the whole cue list and its channels (1.4, M2); 1.2.5 keeps Motion only and a reference. 1.5 › Sound gets its own key. 4.1 › Sound gets `data` and `kind: ref-pick` of 1.4. Fix the three stale pointers.

### M6 · No row creates a wall; publish has no home
- "New wall", "Add a wall", "Duplicate": 0 hits in the index. 0.1 › The wall picker only picks. 3.1.1 › Start from a kit is `later` M14.
- Publish is spread over 0.9 (in the chrome tab, not a tab), 8.3, 8.1 › Ready for visitors, 5.1 › Review queue, 5.5, 5.6 (`later`), 3.1.5 › Budget, 3.3.6 › The card's warnings, 0.2 › ⚠ n empty. No build or publish action row outside 0.7 (DEV).
- **Index change:** 0.1 gains `+ New wall` (name, languages, from: empty · a copy · a kit) at M2 with the picker. 0.9 becomes the last visible tab "Publish" [V]: one line per check, each a link to its home; "Before publishing" stays M14.

### M7 · App scope vs wall scope is not stated, and leaks
- Tab 1's line: "A wall's own values are in Places › The wall." Yet tab 1 writes wall or guide roots: 1.1 › Language (`D.wall.langs.opensIn`), 1.3.6 › Moments (`D.wall.moments`), 1.9.1 What next? (`D.guide.teSec`).
- Tab 2's line: "every marker on this wall". Yet 2.6 writes `D.app.main` (Search box, Filters button, Wall mini-map).
- 6.0 "Shared rules" are `D.wall.*`: per wall, named as if app-wide. 7 Guide (`D.guide`) and 4 Detail Card (`D.card`): scope unsaid.
- With the wall picker arriving in M2, an author cannot tell which edit changes the other walls.
- **Index change:** every node gets `scope: app | wall`; the outline shows it as a chip; a row whose key root disagrees with its node's scope fails `render_index.py`.

### M8 · Wall-specific names in framework rows
- Row names: 3.1.7 "All of Lisbon around you", 6.3 "The morning of 1 November", 6.3 "A day in 1700", 1.3.6 "1650 plan", 3.1.5 "Under the river (Fun)", 6.2 "Expert's quest" ("The merchant's lost letter"), 7.4 "Azu the mascot", 7.4 "Azu's offers", 7.1.2 "ElevenLabs model".
- Help: 2.6 Filters ("the 1755 fate"), 3.1.5 The map uses ("Tinoco's plan of 1650"), 2.4 Through time ("until 1755"), 3.1.4 ("13 June", "the night watchman").
- Breaks the skill's §4 (app-agnostic help) at the index, before any drawer copies it.
- **Index change:** rename to the framework's thing ("The city around you", "A journey over a zoom's hours", "A show along the day", "The oldest plan", "Below the picture's edge", "The mascot joins", "The mascot's offers", "Voice render model"); the wall's example moves to `note`.

---

## 2. Structure: the author's journey

| Step | Tabs touched | Where they hunt or meet it twice |
|---|---|---|
| New wall | 0 → 3 → 8 → 3 | No create row (M6). Languages are tab 8, the last, though every text needs them first. Tracking 3.1.2 and Georeference 3.1.7 are split by Standing, Time, On the wall and Questions; two scales (3.1.2 › The wall's scale, 3.1.7 › The tile size + The sections' scale). |
| Places | 2 → 8 → 3 | Categories, levels and the condition scale (tab 2) and Terms (tab 8) must exist before 3.3.1 › What it is and Its facts can pick. |
| Look | 1 → 3 → 2 → 1 → 4 → 5 | 1.2.1 knobs · 3.1.1 › Theme (the wall's own pick of each) · 2.3 / 2.4 marker looks · 1.3.5 On tap (in the App tab) · 4.1-4.4 the card's own styling · 5.2 media looks. Six homes, three models (§3 F1). |
| Guide | 7 → 3 → 1 → 3 | The tour's end in three places: 7.2 › The tour's end, 1.9.1 What next? (App tab, key `D.guide.teSec`), 3.3.7 › The tour's end here. 7.1.2 › Music picks a track "from 7.0", and 7.0 is `later` M14. Standing is 3.1.3 with a reference in 7.2. |
| Stories | 6 → 3 → 7 → 1 → 5 | 6.4 Stories · 3.3.6 › Story block › Its story (same fields, other record) · 3.1.5 › A scene / The scene's acts (owner stories, inside Places) · 6.3 Moments · 6.0 › Stories · 7.2 › Stories (the story words, in the Guide's tour node) · 1.3.6 › The shelf · 5.7 › Each kind (the story panel). |
| Games | 6 → 7 → 3 → 1 | 6.2 the list · 6.0 the rules · 7.3 the pacing · 3.3.7 › Questions, Game words · 3.1.6 the wall's bank · 3.2 › A find ("its words are 6.2's, stored on its first zone") · 1.9.3 › Medals → 6.2 · 1.3.3 › Quiz along the tour → 6.2. |
| Publish | 0 · 8 · 5 · 3 | M6. |

- **The App tab is a third of the Editor** (197 rows, 20 nodes, 14 milestones): design tokens, screens, On tap, feedback, phones together, keepsakes, album. It is "everything not on a marker".
- **Proposed cut (same eight visible tabs + Publish):**
  - 1.3.5 On tap → tab 2 as 2.7. Owner wall, block M3, and 2.2 / 2.4 / 3.3.3 already pick from it. 2.4's `never` list already says "what appears around a tapped marker → 1.3".
  - 2.6 Select, Filter & Search → 1.3 as "Find" (owner find, M10, key `D.app.main`). The mini-map is today one element over 2.6 › Wall mini-map, 1.3.4 › Where am I · the wall strip and 1.3.6 › Today's city.
  - 1.9 After the visit → tab 6 as 6.5 (owner album; a visit's end is an experience).
  - 3.1.7 Georeference → 3.1.3, next to Tracking; its role [D] under an [I] parent goes [I].
  - 8.1 Languages: a reference row in 3.1.1 (first thing a new wall asks).
  - After the moves: App ≈ 150, Marker ≈ 44, Experiences ≈ 69.
- Tab 8 (10 rows) and tab 2 (17 decided rows) are thin; tab 5 has 11 of 34 `later`. Thin is fine; hidden prerequisites are not (Places step above): 3.3.1's pickers need "+ Add a category / term here" in place.

---

## 3. Consistency: families and their odd ones out

### F1 · A design choice (three models)
- **Knob** (closed choice in a Style × Mode cell): 1.2.1's 14 rows. Unity: one loop (`DesignSystem.cs:100-118`).
- **Named look + default pick** (`D.effects.looks` / `D.effects.picks`, `D.blocks.*`): 2.4 Marker looks + The wall's default picks; 2.4 › The wall's default label and tag picks (no key); 5.2 Looks by kind + Each media kind's default look pick (`later`); 4.4 Card motions / Interactions / Card effects + The default card-effect picks; 4.1 › Look; 4.2 › The section style; 4.3 › Element looks.
- **Recipe + Compose** (one pick sets all, each part overridable, a dot, Back): 1.3.5 only.
- Same idea under four other names: a Style and "(style's own)" (`DesignSystem.cs:108`), a Card starter (4.5: copied), a Wall Kit (5.4: copied), 3.1.1 › Theme ("the app's default, or its own pick of each closed choice").
- Odd ones out: 4.2 / 4.4's card styling predates the design system and overlaps it (4.2 › All sections "glass light, rim light" and 4.4 "living glass" vs 1.2.1 Glass; 4.3 Element looks "title, eyebrow, lede" vs 1.2.3 Type roles "title, eyebrow, body"). 6.1 › Icon is a cell "by Style" only. 2.1 Each category's colour and 2.4 Condition's colour are single values: no Mode cell, so no dark or sunlit variant (the outdoor-contrast rule cannot be met per cell).
- **Index change:** one family, **Preset + Compose**: header pick, "From the preset" first, dot when overridden, Back to the preset; `link: live | copied` declared per family. Named looks stay as registries a Compose row picks from.

### F2 · A list of items
- **itemList** (16; registry, scope, max; Unity `Kit/POIEditorToolWindow.ItemListField.cs`, 0 callers yet).
- Odd ones out, an item list **plus** its old per-item rows at node level:
  - 1.3.2 › Onboarding › Questions + "Ask the style", "How long · Where to ask", "Interests · Where to ask", "Who's exploring · Where to ask", "Exploring together · Where to ask" (their help says "Inside Questions ›").
  - 1.3.6 › Explore › Sections + "Places · Tours · Search", "Stories", "Moments".
  - 1.9.1 › Sections + "Suggested questions", "Ask right away", "Explore nearby", "Go see it".
  - 1.3.3 › Settings › Areas + "Settings shows" [view] + nine rows.
- Odd ones out, hard-wired entries decided while their item list is `later`: 7.2 › Ways in ("the ✦ menu and its entries") + The ✦ menu; 4.6 › Back · Breadcrumb · Top bar + Top bar buttons; 4.6 › "Locate button · Sticky action" + "Sticky action" (same name twice in one node); 1.9.2 › The postcard · The selfie composite + Buttons.
- `ItemListField.cs:37`: an item's word is one text box, not one per language (the skill's Aa).
- **Index change:** an item's options are nested `rows` of its itemList, never node rows; where the list is `later`, the old row is marked `until: <itemList id>`.

### F3 · A value by Audience or Depth (content cells)
- Declared only in help prose: 7.1.1 Character, 7.1.4 Liveliness, 7.1.5 Idle variety, 7.1.6 Stops at, 7.3 At most a tour (Depth), 7.4 Talkativeness (Audience × Depth), 7.4 Azu the mascot, 1.3.6 Explore › Sections (order per Audience), 6.0 › The shelf.
- Design/content mixes:
  - 7.1.1 › Character: the 3D model per Audience is a look varying by audience (the same reason `retired: ornaments` gives).
  - 1.9.3 › Album help: "On · Off, per style … never by Style" contradicts itself.
  - 2.2 › Each level: Name and Priority (what shows per depth: content) with its look picks.
  - 2.1 / 2.4 Condition / 4.2 Each section: a taxonomy's words with its colour and symbol in one item.
  - 1.2.1 holds Bright light + its threshold: a state and a policy number among looks.
- **Index change:** `cell` field (M1); Character splits into "Who the visitor meets" (content, by Audience) and its model (a look, by Style); the taxonomies keep words in the item and move colour and symbol to a "Look" sub-row with a Style × Mode cell.

### F4 · Sounds
- §1 M5. Add: 7.0's tracks, 3.1.4's beds and 5.1's records are three ways to name an audio file.

### F5 · Words
- **Aa on the element** (the rule) vs `words` rows pointing at the shared pool `D.words.tx`: 1.3.3 › Audience in Settings, 1.7 › The consent's words, 1.8 › Its join words, 7.1.1 › The mascot's words, 7.2 › Stories. Five word bags in broad sections.
- 7.2 › Stories is the Stories domain's words inside the Guide's tour node.
- **Index change:** each `words` row names its element; 7.2 › Stories → 6.0 › Stories.

### F6 · Motion
- Three entrance vocabularies: 1.2.5 presets (Rise · Pop · Fade · Grow…), 4.4 Card motions (Entrance, transition…), 1.3.5 Compose › Entrance (Grow · Inflate · Pop · Swing · Slap · Fly).
- Four "less motion" switches: 1.2.1 Motion level, 1.2.5 Under Reduce Motion, each gesture's Under Calm / Under Reduce Motion (7.1.5), 0.2's preview.
- 1.2.5 › Frame guard writes `D.app.effectPolicy.guard`: 1.5 Policy's root, in the design system's node.
- **Index change:** Compose › Entrance and 4.4's entrances pick a 1.2.5 preset (their extras join the preset list); Frame guard → 1.5, next to What plays at once and the device tiers.

### F7 · Read-only code declarations
- Named five ways: "passive", "Fixed rules", "declarations", "(code)" as a data key (`TAP_DECL (code)`, `STARTERS (code)`), constants in a name ("PUZZLE_FORMS, RALLY_RULES…", 6.0).
- **Index change:** `kind: passive` + `source: <Unity type>`; no constant names in help.

### F8 · References
- 14 `ref` rows have `to`; at least nine more are references in prose only: 1.2.4 › Components › Navigation bar ("here a reference row to each", key `D.card.ctl`), 1.2.4 › Pointer (`D.app.pointing`, edited in 1.3.4), 5.2 › Picture viewer vs 4.6 › Picture viewer · Video player, 1.5 › The pack tier budgets and the Wi-Fi rule vs 5.5 › What is offered before the visit (1.5's own `never` says packs → 5.5), 7.5 › Ask about the view ("Edit › to 7.4"), 3.3.4 › The place's media, 8.1 › Opens in, 3.3.6 › Its Stories section, 7.4 › Lines no single place owns · the suggested next place.
- 7.2 › What next? says "Reference to 1.3"; its `to` is 1.9.1.
- **Index change:** `kind: ref` + `to` on each; the registry test already checks `to`.

---

## 4. Other parallel models (item 6's siblings)

| # | Old | New | Where | Change |
|---|---|---|---|---|
| 1 | named On-tap layouts, Button groups, picks | Recipe + Compose + item lists | 1.3.5, 2.2, 2.4, 3.3.3 | M4 |
| 2 | 1.4 Cues (`D.app.sound`) | 1.2.5 Cues (`D.app.cues`) | 1.2.5, 1.4, 4.1 | M5 |
| 3 | 3.1.3 › Standing spot (`standM`, one distance) | Safe standing spots (`spots`, a list with reach) | 3.1.3 (note: "one vocabulary", yet both rows) | `standM` becomes the default reach of a spot, or retires |
| 4 | card styling (4.2 section style, 4.4 effects, 4.3 Element looks) | design system knobs, type roles, presets | tab 4 vs 1.2 | card rows pick from 1.2; keep only what is card-only |
| 5 | Mode a visitor starts on in `CardSettings.default_mode`, also drawn on 4.1 (`DetailCard/POIEditorToolWindow.DetailCard.cs:119`) | 1.2.1 row (`DesignSystem.cs:84-86`: "Also shown on 4.1") | Unity | one row; 4.1 a reference, at M2 as the comment plans |
| 6 | per-item rows | item lists | 1.3.2, 1.3.6, 1.9.1, 1.3.3, 7.2, 4.6, 1.9.2 | F2 |
| 7 | the place's story (`D.poi.story`) | the wall's stories (`D.wall.stories`) | 3.3.6, 6.4 | one record, a one-place story is a story with one place; 3.3.6 edits it in place |
| 8 | the place's question bank (`D.tour.tourQ`) | the wall's bank (`D.wall.questions`, "one record, its Kind") | 3.3.7, 3.1.6 | one record with an optional place |
| 9 | script Written | Tour from the card | 3.3.7 › Its source, 7.2 | fine as a mode; say which rows of 3.3.7 are dead under From the card |
| 10 | 2.2 "Unity's Hierarchy Levels section" (`hierarchy_levels`), 2.3 "The marker label looks" (`label_*`), 2.6 "Unity's Select, Filter & Search section" | the Lab rows beside them (`D.wall.levels`, search box, filters) | tab 2 | 2.1 and 2.4's notes say "becomes these rows, never drawn beside them"; 2.2, 2.3, 2.6 have no such note: add it, with the field map |
| 11 | 4.1 Mini player (the card's audio) | the guide's Mini (7.1.3 › The panels, 7.2 › Guide panel "controls at Mini") + 1.3.4 › The Mini player's place | tabs 1, 4, 7 | one element, one foldout; the others reference it |
| 12 | 1.5 device tier row (Unity-only, no key) | the M3 kit's runtime device tiers (commit 52186c8) + 1.2.5 Frame guard | 1.5, 1.2.5 | one "Performance" group in 1.5 with keys |

---

## 5. Ownership and names (can wait unless a block touches the node)

- **Wrong owner:** 1.2.4 › Navigation bar (key `D.card.ctl`); 1.5 › Sound (`D.card.cardCfg`); 1.2.5 › Frame guard; 7.2 › Stories; 1.3.4 › Zoom buttons ("stored per wall in Unity": a wall value in an app node); 1.3.4 › The wall's welcome (owner routes); 3.1.5 › A scene and The scene's acts (owner stories: two rows hold ~20 fields).
- **Decided rows that pick from a `later` home:** 7.1.2 › Music → 7.0 (M14); 2.2 / 1.3.5 → 2.3 › The tag looks; 3.3.6 → 5.6 credits.
- **Decided, editable, no data key (13):** 0.2 Style, Mode, Language, Audience, Depth (Editor state: mark `data: ui.scope`); 1.1 › The visitor's defaults; 1.2.4 › Card; 2.4 › The wall's default label and tag picks; 3.1.1 › Quiet hours; 3.2 › Other shapes; 3.3.1 › Takes part; 4.1 › Sound; 8.1 › Ready for visitors: alt text and captions (a count: `passive`).
- **62 decided rows have only their node's multi-milestone block** ("M3 · M6 · M12" on 3.3.6's 14 rows; 4.1-4.6; 1.3.3; 6.0; 7.5): nobody knows which milestone builds which row. Each row gets one block.
- **Same name, different thing:** Cues (1.2.5, 1.4) · Sound (1.5, 4.1) · Stories (1.3.6, 6.0, 7.2) · Games (6.0, 6.2) · In the world (4.3, 7.2) · Glass (1.2.1, 1.2.2) · Media (1.3.5 item list, 3.1.1 row, 7.0 node) · Depth (1.1) vs World depth (1.2.1) · Today's city (1.3.6 × 2, 2.6) · Sticky action (4.6 × 2).
- **Names that say nothing:** 2.3 Playing · 4.1 Look · 7.4 Overall · 3.1.4 Rules · 3.3.1 Shown, Today, Takes part · 5.7 Each kind · 7.1.1 Who, Model (beside Character's "3D model") · 1.2.6 Lab tools.
- **Bundled rows against "one foldout per phone UI element":** 4.6 "Navigation bar · Section pager · Open Row · Expand Row", "Back · Breadcrumb · Top bar · Page chrome", "Placed model chip · jump motion · Page foot · section opener · block frame", "Glossary popup · Term page · Contents sheet", "Picture viewer · Video player"; 7.1.4 "Size · Liveliness · Mouth · How it moves · Moods"; 7.2 Guide panel (12 fields in one help line); 1.3.5 "Button labels · when the phone moves · Ask field".
  - **Index change:** split at each node's block (4.6 at M12, 7.x at M5): one row per element, its fields nested.
- **Tab 0** mixes author tools (scope bar, preview, readiness) with developer chrome (0.5, 0.7) and Lab-only rows (0.4: 7 of 13 LAB; 0.8). The author's tools want their own first group.

---

## 6. Scale: what should collapse

- **1.2.1 Looks (20 rows, 14 knobs × 4 cells = 56 values).** A Style already is the recipe. Draw it as 1.3.5 does: Style on top, "Compose" folded, n overridden in the header. Rows at rest: 5.
- **1.2.2 Tokens (12 DEV lists).** One DEV row "Tokens (11 families)"; Unity already draws it read-only (`DesignSystem.cs:147-180`).
- **1.3.5 On tap (24 → 19 after M4).** Recipe, Compose (12 parts, folded), three item lists, Line at most, Coming soon: 7 at rest. Good pattern; it is the template.
- **7.1 The mascot (32 rows) + 7.4 (9).** A **Manner** recipe (Calm docent · Lively companion · Quiet): sets Size, Liveliness, gesture gain, Idle variety, Talkativeness, Stops at, Introduction. Compose folded.
- **7.2 The tour (15, the densest by fields).** A **Tour look** recipe: Focus, movement, panel, In the world, balloon sizes.
- **4.2 + 4.4 (9 rows, ~25 fields).** A **Card style** recipe: section style, card effects, default picks, motions.
- **2.2 + 2.4 (10 rows).** A **Marker set** recipe per level: point, region, label, tag, On-tap recipe.
- **6.0 › Routes + Games (2 rows, ~15 fields).** A **Pace** recipe (Guided · Free · Family).
- **3.3.6 Card (17).** Per-kind rows (Header, Before and After, Compare Points, Story block, Learn more) are block content: they belong inside "The blocks" list item, not at node level. Rows at rest: 6.
- **Places at 300 POIs:** 0.6 declares the virtual list; 3.3.1's 12 rows × 300 has no bulk edit (category, level, Shown for many places at once). `later` at best; name it.

---

## 7. Unity cost

- **What exists:** 31 of 183 parts drawn. The 20 legacy parts (tabs 2-4) cost ~11,700 lines; the 11 design-system parts cost 363 lines (`DesignSystem.cs`), because 14 knob rows are one loop and nine parts are read-only lines.
- **What the Design drawer reveals:**
  - Cheap: a closed choice in a cell (19 lines for 14 rows), a read-only declaration (1-3 lines each).
  - Costly: anything with its own demo (`TryCue`, `:335-347`, reflection into `AudioUtil`), anything read-only that the index calls editable. 1.2.4 Components is `decided` "each with its options, words (Aa) and demo"; Unity draws seven text lines and says "its options are on the screen that uses it" (`:240`). 1.3.1 says "used in: no list yet" as a constant (`:359`).
  - Missing: the scope bar. Knob edits land "in the start look's cell" (`:95-96`, `:113`); every cell row built before 0.2 is built twice.
- **Families that one generic drawer each would cover** (decided, shipped rows; rough):

| Family | Rows | Today | Generic drawer needs |
|---|---|---|---|
| Closed choice / switch / number (no cell) | ~200 | hand-written, ~10-40 lines + help each | `data`, `options`, `default` in the index |
| Design or content cell | ~45 | 1.2.1's loop only | `cell` + the scope bar |
| Item list | 16 | `ItemListField` built, 0 callers | `registry`, `scope`, `max` (already in the index) |
| List accordion (a list is its items) | ~30 | each hand-written (`SymbolTable.cs` 447 lines, `ComposedBlock.cs` 731) | item title, fields, add / remove / move, Used by n |
| Reference | 14 (+9) | none | `to` (exists) |
| Passive declaration | ~45 | lines | `source` |
| Words (Aa) | 5 + every element | none generic | element id → text keys |
| Preset + Compose | 1 (→ 6 with §6) | none | preset registry, parts, override dot |
| View | ~10 | bespoke | stays hand-written |

- Eight drawers reading the index would draw roughly 350 of the ~400 decided rows not yet built. At the legacy rate (very rough: 60-90 lines a row with its help) that is 20,000-30,000 lines not written; the hand-written remainder is the views, the map and Scene tools, the card's block editor.
- **Order that pays:** M1 (row fields) → the choice / cell / ref / passive drawers with the scope bar in M2 → Preset + Compose at M3 with On tap.
- **Do not port per-row demos** (the skill's §3 already says so): the index has no `showIt` per element. Add `show: <state>` on the element's row so the one ▶ is generic too.

---

## 8. Severity list

**Must fix before M2**
1. M1: row fields in the index and in `EditorIndex.Row`; names and help from the index.
2. M5: cues and sound (M2's own node 1.4): one list, one owner, the circular pointer, `part: null`.
3. M7: `scope: app | wall` on every node (the wall picker lands in M2).
4. M6: `+ New wall` on 0.1.
5. M2: `shown` generated; `BuiltBlocks`.
6. M3: mark the ten NO EFFECT rows.
7. M8: wall-specific row names.
8. One block per row (62 rows), at least for the M2 ones (1.3.3 × 8).
9. F2: nested item options for the M2.0 / M2 lists (1.3.2, 1.3.3, 1.3.6).

**Before M3**
10. M4: On tap's five old rows and the three picks outside it.
11. F1: Preset + Compose as a family, before a second composer is written.
12. §4 #3 standing, #10 Unity sections beside Lab rows, #12 device tiers.
13. Move On tap to tab 2 (or decide not to) before its drawer is registered.

**Can wait (at each node's block)**
14. The tab re-cut (§2), Publish tab.
15. Recipes for the Guide, the tour, the card style, marker sets, pace (§6).
16. Splitting bundled rows (4.6, 7.x); the unclear and duplicate names (§5).
17. Stories and questions as one record each (§4 #7, #8).
18. Category and condition colours as Style × Mode cells; Character's split (F3).
19. Bulk edit for places.
