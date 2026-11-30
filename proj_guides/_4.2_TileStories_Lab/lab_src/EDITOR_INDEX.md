# The TileStories Editor index (version 0, 2026-11-30)

The map of the POI Editor: every tab, node and row, with one home each. It is M1's specification: Unity builds the Editor from it.

**What is source and what is generated.**
- **The source is `proj_guides/_6.1_Editor_Index/EditorIndex.json`.** It holds every tab, node and row with its number, name, owner domain, help, data key, part id and status. It was exported once from the Lab's tree (`src/editor/tree.js`) with the index clean-up applied (`_6.0_Unity_Plan_Inputs/editor.md` P1-P24). From Unity M1 on, Unity owns it (`_6.1_Editor_Index/README.md`).
- **§4 is generated** from the JSON by `_6.1_Editor_Index/render_index.py`, between the two GENERATED markers. Never edit it by hand.
- **Written by hand:** this head, §1.4 (the cell model) and §5.8 (the developer switches, and how Unity reads the index).
- **The old index** (version 2.38.0: its version log, the ownership rule's full text, E1-E8, the glossary, the decision tree Q0-Q14, the views V1-V12, the inventory, the decisions D1-D31 and D-S1-D-S7) is archived verbatim in `_6.1_Editor_Index/EDITOR_INDEX_log_archive.md`. Read it for history and for the reasons behind a home.
- The section numbers §1.4, §4 and §5.8 are kept so that older citations stay true.

**Before you add an Editor row:**
1. **Lowest owner, one home.** A thing lives at the lowest common owner of the places that use it (block → POI → zone → wall → app → framework), in the tab of the system that draws it. Every other place shows it as a reference row ("Edit in … ›"), never a copy. Readers (routes, games, the guide) never move a home.
2. **Define, assign, place.** Looks are defined in their domain's tab (2.x, 4.x, 5.2, 1.2, 1.3 On tap). The wall's default picks and a level's picks assign them. A place only picks. A change no look declares is a new named look.
3. **Modes, never a per-field override.** The scope bar decides which cell an edit lands in (§1.4). What a field varies by is declared in code, never by the author. No row adds its own profile switch, column per audience or "override" button.
4. **Edit in place.** A list is its accordion (the collapsed rows are the table). Every option, word and demo sits inside the element it configures. A view stores nothing and links back.
5. **Every row states:** its node, its data key, its part, its (i) help, its demo, its one Undo step, its Unity counterpart, what it varies by, and DEV or LAB if it is a tool.
6. **Words.** Labels and messages name things, never ids. Editor words are one language and app-agnostic.
7. **A new row goes into `EditorIndex.json` first** (its node, its part, its status); then run `render_index.py`. A new node, or a move between tabs, is the developer's decision.

**Marks used in §4:**
- **Roles:** [D] definitions · [I] instances · [V] a view (stores nothing) · [R] rules.
- **Status:** decided (settled in the Lab: build it as written) · Unity-only (Unity holds it already or builds it its own way) · later (Unity backlog, with its block).
- **Flags:** **DEV** a developer row that also exists in Unity and never ships · **LAB** only the Lab has it; Unity never builds it.
- **In a row's name:** **bold** a group, › a row inside it, → N a reference to node N, [V] a view, (list) an accordion of items, (Aa) a word bar, (button) an action, (read only) a passive line.

**How a tab draws (the outline).** A tab opens on its first line, its level-1 nodes open, and each level-2 part as one collapsed line with its count ("12 POIs", "7 parts"). Nothing deeper opens by itself. A list node (The wall, Zones, POIs, Routes, Games, Moments, Stories) opens on its items; an item opens on its numbered sections. A later node is drawn dimmed, with its rows. The Editor remembers what was opened.

---

## 1 · The rules

### 1.4 · The cell model

The rule for every value that varies by the visitor's options. It is the Lab's `src/core/scope.js` (`STATE_MAP.md` "The cells"); Unity builds it first, as the `ProfileValues` service (§5.8). The old model (a base "All" with own values, ↺, Use for all, the toast, Check, Conflict, `Profiled<T>{all, own}`) is retired.

**Five dimensions, fixed, in this order.** Each one's options are data, read from the dimension's one owner and never copied:

| Dimension | Its options (the Lab) | Their owner |
|---|---|---|
| Style | Premium · Playful | the theme's look options (1.2) |
| Mode | Light · Dark | the theme's modes (1.2) |
| Language | the wall's languages (EN · PT) | 8.1 Languages |
| Audience | Expert · Fun | 1.1 › The audiences (`D.app.audiences`) |
| Depth | Quick · Normal · Deep | 1.1 › Depth (`D.app.times`; the Lab's key for Normal is `classic`, Unity's enum is `Normal`) |

**A declared field holds cells.** A field that varies holds one cell per combination of the options of the dimensions it varies by, in place in the data: its value is its cell table.
- **The key** names the field's dimensions in the fixed order, each `dimension:option`, joined by `|`: `{"style:premium|mode:light": "heritage", "style:playful|mode:light": "doodle", …}`.
- **A word's key** is its options alone: `en|fun` for a content word, `en` for an interface word. So an interface word's `{en, pt}` is already its two cells (the word table), and a content word reads its language and its audience.
- **An undeclared field** is a plain value and never varies.

**What a field varies by is declared once, in code, by kind** (never by the author):

| Kind | Varies by | Fields (the Lab's declarations) |
|---|---|---|
| design | Style · Mode | the theme's closed choices, the app's and a wall's (`D.app.theme.*`, `D.wall.theme.*`: accent, roundness, density, glass, motion, edges, cards, shadows, focus); the card's section start, dividers and motion, each section's start, the top band; the capture frame; every component option that declares it (`components/registry.js`) |
| words | Language · Audience | content words: the blocks' and the story's elements, Open Row words, the hero's title, eyebrow and line, the sections' names, the guide's steps (Says, Tell me more, After the gesture, the asks), the quiz (question, answers, why, hint), the guess, the find's name, the tour's end questions, the terms' names, definitions and phrases, the props' and medals' names, the mascot's introduction and every word a guidance item owns |
| ui | Language | the app's own words (`D.words.tx`: the word table) |
| a row's own list | as declared | the mascot's character (`D.guide.azuModel`), Idle variety (`D.guide.idleOn`) and the ladder (`D.guide.ladder.*`): Audience; the guidance's At most a tour: Depth; Talkativeness's pace and ratio (`D.guidance.pace`, `D.guidance.ratio.*.*`): Audience × Depth |

Design varies only by Style and Mode: an audience changes only content, never the design (call 37 a). Words never vary by style.

**Reading.** A field reads the cell for the phone's options, exactly, never another option's cell. An **empty cell** is decided in one place, by the field's kind:
- an empty **design** cell shows the style's own value (its declaration's, e.g. Playful's Cobalt accent; else the value the field shipped with);
- any other empty cell (a word, a picture) is empty and shows nothing.

**Writing.** Every Editor edit lands in the cell of the scope bar's options, whatever they are. 0 · Editor tools › **Filling an empty field**:
- **For everyone** (the default): the same value also goes into every other **empty** cell of the field (a word only within its own language). A cell that has a value is never touched.
- **Only this option**: the value goes into its own cell only.
- A clear empties its own cell only; it is never copied.

There is no base, no "All", no ↺ per field, no Use for all and no toast: every option is equal. **Undo is the only way back**, its label naming the field and the options ("Card edge → Doodle (Playful · Light)").

**Owners.** The app's value and a wall's value are both declared fields (`D.app.theme.*`, `D.wall.theme.*`). A wall field that is not set follows the app and has no cells of its own. Once set, it holds its own cells: the wall's own pick, one cell at a time (3.1.1 › Theme).

**The marks.**
- **⚠ n empty** (on the scope bar): every empty cell of every declared field that is set, by its row's name and options, each a link that puts the bar on those options and opens the row. A wall field not set is not counted.
- **Varies:** a row whose field varies by a dimension the bar is on. On Language and Mode no per-row mark shows; the Editing line says once what the tab can change.

**What shows is never a cell: the tags.** Each block, story row, guide step, card section and place carries one tag set, `tags = {imp, more, len, aud, interests}`:
- `imp`, its importance (1-10, 1 matters most);
- `more`, its Tell me more's importance;
- `len: "none"` for Never;
- `aud`, the audiences it is for (all of them is never stored);
- `interests`, the wall's interests it is about (8.2).

No tag means every depth and every audience.
- **The depths are thresholds**, never targets: Quick tells importance 1-3, Normal 1-6, Deep all.
- **A place's importance** is its hierarchy level's rank; Depth also says which places show (1.1 › Depth › Places).
- **A guide step** with its own words has its own importance; a step that reads a block or a story row takes that item's.
- **One reader decides for every kind:** `scopeShown(item, options)` (Unity `ShownRule.IsShown`).

**Never varies.**
- An option's own definition (1.1's audiences and depths, 8.1's languages: "Defines every audience"; their visitor words are still language cells).
- Facts, positions, tracking, rights, policy numbers, the order of places.
- **A look's own values:** values inside a look never vary by any option. A style changes the default-look picks, and another value is another named look.
- The scope itself is Editor state, never saved with the wall.

**Loading an older file** (Unity: an Editor migration, tested).
- A declared field still holding a plain value is expanded into its full cell table (every cell the value it showed).
- A table keyed by other dimensions, or by a renamed option (`explorer` → `expert`, `family` → `fun`), is re-keyed. The visitor's default option stands in for a dimension the field no longer has.
- The old stores of what shows (`hidden` per audience, a step's `len` and `skip`) become tags.

---

<!-- BEGIN GENERATED: render_index.py from _6.1_Editor_Index/EditorIndex.json. Do not edit by hand. -->

## 4 · The tree

Generated from `_6.1_Editor_Index/EditorIndex.json` (index version 0, 2026-11-30): 9 tabs, 74 nodes, 515 rows (411 decided, 28 Unity-only, 76 later).
Status: **decided** = settled in the Lab (data shape, rows, flow, look, Unity path): build it as written; **Unity-only** = Unity holds it already or builds it its own way (no Lab design: drawn locked or absent in the Lab); **later** = Unity backlog: not designed in the Lab; its block says when. A row's **Part** is the id of the hand-written part that draws it (§5.8).

### 4.0 · The tree at a glance

- **0 · Editor tools**: 0.1 Editing · 0.2 The scope bar · 0.3 Profile differences (later) · 0.4 The preview bar · 0.5 The Scene view (Unity-only) · 0.6 Editor navigation · 0.7 Unity's developer chrome (Unity-only) · 0.8 The assistant's panel (later)
- **1 · App**: 1.1 Profiles · 1.2 Design system · 1.3 Screens · 1.4 Sound and haptics · 1.5 Policy · 1.6 On every wall (later) · 1.7 Feedback · 1.8 Together
- **2 · Marker Config**: 2.1 Categories · 2.2 Hierarchy Levels · 2.3 Labels and tags · 2.4 Markers · 2.5 Orientation · LOD · Zoom · Displacement (Unity-only) · 2.6 Select, Filter & Search
- **3 · Places**: 3.1 The wall [3.1.1 Identity and theme · 3.1.2 Tracking · 3.1.3 Standing · 3.1.4 The wall's time · 3.1.5 On the wall · 3.1.6 Questions] · 3.2 A zone · 3.3 A POI [3.3.1 Identity · 3.3.2 Position and shape · 3.3.3 Marker look · 3.3.4 Media · 3.3.5 On the wall · 3.3.6 Card · 3.3.7 Guide script]
- **4 · Detail Card**: 4.1 Card · 4.2 Sections · 4.3 Blocks · 4.4 Motion and card effects · 4.5 Templates · 4.6 Card Controls · 4.7 See it as · 4.8 Test
- **5 · Library**: 5.1 All media · 5.2 Media looks · 5.3 Framework stock (Unity-only) · 5.4 Wall Kits (later) · 5.5 Packs · 5.6 Labels, credits and partners (later) · 5.7 Authoring
- **6 · Experiences**: 6.0 Shared rules · 6.1 Routes · 6.2 Games · 6.3 Moments · 6.4 Stories
- **7 · Guide**: 7.0 Media (later) · 7.1 The mascot [7.1.1 Who and look · 7.1.2 Voice and guide · 7.1.3 Speech on screen and captions · 7.1.4 Manner and moments · 7.1.5 Gestures · 7.1.6 Asking the visitor] · 7.2 The tour · 7.3 Games on the tour · 7.4 The mascot speaks up · 7.5 Ask the mascot · 7.6 Test
- **8 · Languages & Terms**: 8.1 Languages · 8.2 Terms · 8.3 Texts check

### 4.0.1 · Each tab's first line

| Tab | Its first line |
|---|---|
| 0 Editor tools | Outside the tabs: Undo and Redo, the wall picker and Save, the scope bar, the preview, the Scene view and the outline's own tools. |
| 1 App | The app around every wall: profiles, the design system, the screens, sound, policy, feedback and phones together. A wall's own values are in Places › The wall. |
| 2 Marker Config | How every marker on this wall looks and behaves. A POI only picks from here; the wall itself (tracking, media, theme) is in Places › The wall. |
| 3 Places | The wall, its zones and its POIs, one list each, in order: each place's own content. Their looks come from Marker Config, Detail Card and the Library. |
| 4 Detail Card | The design every card and page follows. A place's blocks and words are in Places › its POI › Card. |
| 5 Library | All the wall's media, one record each, the media looks, and the packs, credits and authoring rules. A record is edited here; its uses name it. |
| 6 Experiences | Routes, games, moments and stories across places, in an order or with a goal. The places themselves are in Places. |
| 7 Guide | The mascot and everything it says or does on its own. What it says about one place is in Places › that POI › Guide script. |
| 8 Languages & Terms | The wall's languages and its shared words. Every other word is edited where it is used. |

### Tab 0 · Editor tools

> Outside the tabs: Undo and Redo, the wall picker and Save, the scope bar, the preview, the Scene view and the outline's own tools.

A tab gets a Test node only when it has a whole-tab tool (Detail Card 4.8, Guide 7.6). Unity's per-section Test sub-foldouts stay at the end of each section (DEV).

#### 0.1 · Editing [R]

*Undo and Redo, the wall picker, Save*

How an edit is kept and undone, and which wall is open.

- **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M1
- **Data:** `ui`, `history`
- **Parts, in order:** `tools:editing` Editing (Lab: `editor/shell.js`)
- **Unity:** POIEditorToolWindow toolbar; DrawConfigMutationScope (JSON-snapshot ConfigHistory, live push to Play Mode)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Undo / Redo | decided | `history` | `tools:editing` | One Undo step per field edit, its label naming the field and the scope bar's options ("Card edge → Doodle (Playful · Light)"). Undo is the only way back: there is no ↺ per field. |
| The wall picker | later · M1 | `ui` | `tools:editing` | Which wall and which config file the Editor opens. Unity has none today (DefaultConfigPath is the LivingRoom's). |
| Save | Unity-only · M1 |  | `tools:editing` | Unity: Save All to JSON and Copy to StreamingAssets. The Lab saves as it goes. |

#### 0.2 · The scope bar [R]

*the editing scope for every tab: the options an edit lands in, and what the phone previews*

Five dimensions, fixed, in this order; every Editor edit lands in the cell of the bar's options (§1.4). The bar is Editor state, never saved with the wall; it opens on the visitor's defaults.

- **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M2
- **Data:** `ui.scopeSettings`, `ui.scopeFill`, `ui.wordOther`, `ui.scopeHold`, `P.profile`
- **Parts, in order:** `tools:scope` The scope bar (Lab: `editor/kit.js`)
- **Unity:** a toolbar on the POI Editor window; its preferences in EditorPrefs; ScopeDimensions asset; ProfileValues service
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Style | decided |  | `tools:scope` | Premium · Playful: the theme's look options. The visitor's default marked with a dot (its home: 1.1 The visitor's defaults). |
| Mode | decided |  | `tools:scope` | Light · Dark. |
| Language | decided |  | `tools:scope` | The wall's languages (8.1). A follow pick in Settings (Phone) shows the option it resolves to, tagged "· Phone". |
| Audience | decided |  | `tools:scope` | Expert · Fun. Independent of every other dimension: no audience sets the style or the depth. |
| Depth | decided |  | `tools:scope` | Quick · Normal · Deep. *Note: Was "Visit length"; the Lab's data key for Normal is `classic` (P16).* |
| ⚠ n empty [V] | decided | `ui` | `tools:scope` | Shown only while a declared cell is empty: the list of every empty cell by its row's name and options, each a link that puts the bar on those options and opens the row. It also counts the wall's words empty in the bar's language. |
| Varies (read only) | decided |  | `tools:scope` | A mark on a row whose field varies by a dimension the bar is on ("varies by Style"); a row that does not vary carries no mark on Language and Mode (the Editing line says it once). |
| Filling an empty field | decided | `ui.scopeFill` | `tools:scope` | For everyone (the default: a value written for one option also goes into every other option's empty cell; a cell that has a value is never touched; a clear is never copied) · Only this option. |
| A pick in the phone's Settings | decided | `ui.scopeHold` | `tools:scope` | Moves the bar (the default) · Only previews (the bar keeps its options; a line says so, with Back to the bar). |
| The other language under a word | decided | `ui.wordOther` | `tools:scope` | Shown (the default: under each word's box, the same word in the other language, muted and read only) · Hidden. |
| Text size (read only) | decided |  | `tools:scope` | Preview only, never an edit target: Phone · S · M · L · XL. |
| Reduce motion (read only) | decided |  | `tools:scope` | Preview only: Phone · On. |

#### 0.3 · Profile differences [V]

*every cell of the wall that differs between options, with a filter by option*

One view over the cells of the whole wall. It stores nothing: each line links to its row.

- **Owner:** The Editor (POI Editor) · **Status:** later · **Block:** after the pilot
- **Parts, in order:** `tools:diff` Profile differences (new; later)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** It replaces the old views V8 What an audience changes, V9 What a theme changes, V10 Profile differences and V11 What a visit length changes (editor.md §8 #10).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Differences by option [V] | later · after the pilot |  | `tools:diff` | Every field whose cells differ, grouped by home, filtered by Style, Mode, Language, Audience or Depth; Go to opens the row on those options. |

#### 0.4 · The preview bar [R] LAB

*the Lab's stand-ins for a real phone, never in the app*

Under the phone, folded to "EDITOR ▸". Unity replaces it with Play Mode, the Device Simulator and each section's Test sub-foldout.

- **Owner:** Lab only (never built in Unity) · **Status:** decided · **Block:** none
- **Data:** `LAB.phone`, `LAB`
- **Parts, in order:** `tools:preview` The preview bar (Lab: `phone/preview-bar.js`; LAB)
- **Unity:** none: Play Mode, the Device Simulator, DomainTest sub-foldouts
- **Test:** the Lab's own (never in Unity)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Follow my edits **LAB** | decided | `LAB` | `tools:preview` | The phone shows the part being edited. |
| Start the app · A later launch **LAB** | decided | `LAB` | `tools:preview` | Plays Start as on a first or a later launch. |
| Device · Camera **LAB** | decided | `LAB` | `tools:preview` | The phone's frame and the camera stand-in. |
| Lab wall · Long wall **LAB** | decided | `LAB` | `tools:preview` | Ribeira or Belém; the long wall (six copies of the picture, 12 places; `?wall=short` for the older tests). |
| Today is · The hour **LAB** | decided | `LAB` | `tools:preview` | The Lab clock: the date for the year's sounds and the hour for the real hour's offers. |
| The phone and network stand-ins **LAB** | decided | `LAB` | `tools:preview` | Device tier, battery saver, offline, slow network. |
| Add a phone · Add the big screen **LAB** | decided | `LAB` | `tools:preview` | Several phones in one page: a second phone and the museum's big screen (a follower with no camera). |
| Crowd in front **LAB** | decided | `LAB` | `tools:preview` | Developer-only: the next stop blocked. |
| The moves' help (read only) **LAB** | decided | `LAB` | `tools:preview` | "?": drag pans, wheel or pinch zooms, Alt+drag turns, Shift+wheel tilts, arrows pan, Ctrl+arrows turn. |
| The phone's language and Reduce Motion (read only) **LAB** | decided | `LAB` | `tools:preview` | Shown read only: the scope bar sets them. |

#### 0.5 · The Scene view [R]

*where shapes, anchors, corners and offsets are drawn*

Every value it writes belongs to Places or Marker Config; the Scene view only draws handles for them.

- **Owner:** The Editor (POI Editor) · **Status:** Unity-only · **Block:** M1
- **Parts, in order:** `tools:scene` The Scene view (Lab: `world/geometry.js`; Unity-only)
- **Unity:** Unity's own Scene view: move and rotate markers, the Verified lock (MarkerSceneEdit), Focus in Scene
- **Unity tool:** Scene view
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Phone or Scene | Unity-only · M1 | `ui` | `tools:scene` | Which view the Editor's preview shows. |
| Wall, Style, Precision and Life modes | Unity-only · M1 | `ui` | `tools:scene` | The Scene view's overlays. |
| Handles | Unity-only · M1 |  | `tools:scene` | A model's offset, Compare's corners, Wall Life anchors, a zone's shape, the georeference's control points. |
| ✦ Add effect (button) | Unity-only · M1 |  | `tools:scene` | Adds a Media here use on the wall at the pointed spot (its home: the place's On the wall). |

#### 0.6 · Editor navigation [R]

*the outline, the accordion bar, Open to level, Find, the demos*

A tab opens as an outline: its level-1 nodes open, each level-2 part one collapsed line with its count; nothing deeper. The Editor remembers what was opened. Planned nodes are dimmed with their status.

- **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M1
- **Data:** `ui`
- **Parts, in order:** `tools:nav` Editor navigation (Lab: `editor/plan.js`)
- **Unity:** the tree-driven outline (§5.8): one renderer, the parts registered by id
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The outline | decided | `ui` | `tools:nav` | Each tab's first line, its nodes in this index's order, counts ("12 POIs", "7 parts"), planned nodes and their later rows. |
| The accordion bar | decided | `ui` | `tools:nav` | Collapse all · One open at a time. |
| Open to level · Find | decided | `ui` | `tools:nav` | Find a row by its name; a match opens its path. |
| Show each row's demo | decided | `LAB.rowDemo` | `tools:nav` | A ▶ beside a row plays its demo on the phone. Unity: each section's Test sub-foldout and its demo hook. |
| Each tab's json box (read only) **DEV** | decided |  | `tools:nav` | Read only: what the tab stores. |
| The file:// notice (read only) **LAB** | decided | `LAB` | `tools:nav` | The Lab page opened from disk. |

#### 0.7 · Unity's developer chrome [R] DEV

*project-wide machinery that never ships to visitors*

What these import or build belongs to its home (captions to their record, fonts to 1.2, the theme's USS to 1.2).

- **Owner:** The Editor (POI Editor) · **Status:** Unity-only · **Block:** M1
- **Parts, in order:** `tools:chrome` Developer chrome (new; Unity-only; DEV)
- **Unity:** POIEditorToolWindow.cs; DevFeatureBuildCheck.cs; Editor/DevTools, Editor/Fonts, Editor/Theme/ThemeUssGenerator.cs; Shared/…DomainTest.cs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Scene configuration **DEV** | Unity-only · M1 |  | `tools:chrome` | The streaming path, the marker prefab, the rig's wall-mesh field (the mesh itself is 3.1's data). |
| Load & Populate Rig · Clear Rig (button) **DEV** | Unity-only · M1 |  | `tools:chrome` | Builds the wall's rig in the scene. |
| The Play and Build gate · the dev-feature build check **DEV** | Unity-only · M1 |  | `tools:chrome` | Blocks a build with a developer feature left on. |
| Reset Hidden Messages (button) **DEV** | Unity-only · M1 |  | `tools:chrome` | Shows the dismissed notices again. |
| The Dev, Fonts and Log menus **DEV** | Unity-only · M1 |  | `tools:chrome` | Regenerate USS, Regenerate Default Media, Rebuild Font Atlases, the .vtt importer, the generators. |
| Each section's Test sub-foldout **DEV** | Unity-only · M1 |  | `tools:chrome` | At the end of every section, with its three guides (DomainTest). Every new node gets one. |

#### 0.8 · The assistant's panel [R] LAB

*where the Claude or MCP assistant works*

Its jobs, providers and spend are 5.7 Authoring's; its outputs land as drafts in their home's Media.

- **Owner:** The Editor (POI Editor) · **Status:** later · **Block:** after the pilot
- **Parts, in order:** `tools:assistant` The assistant's panel (new; later; LAB)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The assistant's panel **LAB** | later · after the pilot |  | `tools:assistant` | The panel where the assistant works. |

### Tab 1 · App

> The app around every wall: profiles, the design system, the screens, sound, policy, feedback and phones together. A wall's own values are in Places › The wall.

The theme Unity holds (Theme.default) and the profiles a visitor picks: every screen, the card and the guide read them.

#### 1.1 · Profiles [D]

*the audiences and the depths a visitor picks, each defined once, and the visitor's defaults*

Definition rows, never scoped by the bar ("Defines every audience"). What an audience or a depth changes elsewhere is that field's own cells, at its home (§1.4).

- **Owner:** Services · **Status:** decided · **Block:** M2
- **Data:** `D.app.audiences`, `D.app.times`, `D.app.depth`, `D.app.defaultAudience`, `D.app.defaultLength`
- **Parts, in order:** `ap:prof` Profiles · `ap:defaults` The visitor's defaults · `s8look` Audience · `ap:time` Depth
- **Unity:** AudienceSettings, TimeSettings (ScopeDimensions' owners); config.json app settings
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** a look pick or any design value (→ that domain's default picks: design varies only by Style and Mode); the mascot's character and liveliness (→ 7.1.1, 7.1.4); how much the mascot speaks (→ 7.4 Talkativeness); a word's version (→ its holder's cells); a block's or step's Shown (→ 3.3.6, 3.3.7); where and how the visitor is asked (→ 1.3 Onboarding, Settings); the interests (→ 8.2, kind Interest)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| **The visitor's defaults** | decided |  | `ap:defaults` | Each dimension's option the phone starts on, marked on the scope bar; a change moves the preview onto it. |
| › Style · Mode → 1.2 | decided | `D.app.theme.style` | `ap:defaults` | References to 1.2 › Theme and mode, their home. |
| › Language | decided | `D.wall.langs.opensIn` | `ap:defaults` | Phone · the fallback; shown in 8.1 as a reference. |
| › Audience | decided | `D.app.defaultAudience` | `ap:defaults` | Expert (the default) · Fun. |
| › Depth | decided | `D.app.defaultLength` | `ap:defaults` | Quick · Normal · Deep. |
| The audiences (list) | decided | `D.app.audiences` | `s8look` | Expert (12+, the default) and Fun (7-11): each one's name, Shown as (every language) and age band. An audience changes only content, never the design, never the style or the depth. |
| **Depth** | decided | `D.app.depth` | `ap:time` | Quick · Normal · Deep (PT Rápida · Normal · Aprofundada): how much of each place is told. *Note: The Lab's data key for Normal is `classic`; Unity's enum is Normal (P16).* |
| › Shown as | decided | `D.app.times` | `ap:time` | Each depth's visitor name, every language. |
| › Tells (read only) | decided |  | `ap:time` | Passive: Quick tells importance 1-3, Normal 1-6, Deep all (the importance tags, §1.4). |
| › Places | decided | `D.app.depth` | `ap:time` | A hierarchy rank per level: which places show at each depth. |
| › Prepared beyond | decided | `D.app.depth` | `ap:time` | +1 level and +2 importances by default: prepared places show as quieter markers with no name; each further tap on the card's More opens as many importances more. |

#### 1.2 · Design system [D]

*the theme per style and mode, depth and motion, fonts, UI icons and the shared UI components*

The app's default for every closed choice is here; a wall's own pick is 3.1.1 › Theme, one cell at a time. The closed choices are design cells (Style · Mode); an empty cell shows the style's own value.

- **Owner:** Services · **Status:** decided · **Block:** M2
- **Data:** `D.theme`, `D.app.theme`, `D.app.motion`
- **Parts, in order:** `ap:look` Theme and mode · `ap:depth` Depth and motion · `ap:fonts` Fonts · `ap:icons` UI icons · `ap:comp` Components · `ap:adds` Additions for the ThemeAsset (DEV) · `ap:free` Free colours (LAB)
- **Unity:** ThemeAsset, Theme.default.uss, CardTokens.uss, Runtime/UI/Components, FontKeyLibrary
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** a part used on one screen (→ 1.3); card-only parts (→ 4.3, 4.6); the guide's own UI (→ 7.1, 7.2); finding parts (→ 2.6); media looks (→ 5.2); marker symbols (→ 2.4); a wall's own theme pick (→ 3.1.1 Theme)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The style and the mode a new visitor starts on | decided | `D.app.theme.style` | `ap:look` | The theme's own picks (and `.mode`); a wall's own start is 3.1.1 › Theme. They vary by nothing. |
| The theme's tokens **DEV** | decided | `D.theme` | `ap:look` | Per style and mode: colour roles (labels, tags, glass, panels, icon buttons), type and the text steps (Small labels), spacing and shape. Developer rows: the token test pins them. |
| The app's closed choices | decided | `D.app.theme` | `ap:look` | Accent, roundness, Block cards, density (and the card gutter it sets, read only), Control edges, Shadows, glass, the focus ring, motion level: design cells (Style · Mode); Playful's own values (Cobalt, Round, Solid) are its cells. |
| Depth and motion | decided | `D.app.motion` | `ap:depth` | Shadows, blur, scrim, timing, easing, touch thresholds; Tint: cue (read only); the fade role; the chrome's step-back and parallax; Under Reduce Motion (Fades · Cuts) and the app's Reduce Motion default. |
| The tour balloon's sizes (read only) | decided |  | `ap:depth` | Read only: the Bead, Caption and Panel sizes, the string, the spring. |
| Fonts | decided | `D.theme` | `ap:fonts` | One library for the UI and the marker labels; each face row holds its pick, its words (Aa) and its Unity key (DEV). |
| UI icons | decided | `D.theme` | `ap:icons` | The one line set. |
| Playful's doodles in UI icons | later · M2 |  | `ap:icons` | W's kids kit as Playful's icon set. |
| Components (list) | decided | `D.theme` | `ap:comp` | Each shared component with its options (design cells where it declares them), declared properties, words (Aa) and demo: button, icon button, chip (Edge fade), segmented, switch, slider, row and list, tile, panel, sheet, top bar, dialog, messages (Cue surface), badge, progress, loading (Tiles), bubble, choice, the Stamp, the type roles (Question), the Media frame, the Reconstruction label and How we know. |
| The action bar's look | later · M2 |  | `ap:comp` | Current tab, bar, fill, labels. |
| Components › Map | later · M4-M7 |  | `ap:comp` | A shared map component (moved up from 4.3's element look); waits on Unity's map engine. |
| The card-only parts → 4.6 | decided |  | `ap:comp` | Navigation bar, Locate pin, Open Row, section opener, block frame, page foot, Next up: reference rows to 4.1, 4.2 and 4.6. |
| Additions for the ThemeAsset **DEV** | decided |  | `ap:adds` | Tokens the Lab added, each with its approval state. |
| Free colours · the kit page background **LAB** | decided |  | `ap:free` | Lab-only colour tools. |

#### 1.3 · Screens [I]

*the screens around the wall: Start, Onboarding, Settings and You, Main AR, On tap, Explore, Today's city, What next?, Capture and share, the Album*

Each screen's options sit inside the element they configure. On tap also defines its looks [D].

- **Owner:** Screens and the phone · **Status:** decided · **Block:** M2
- **Data:** `D.app.start`, `D.app.onboarding`, `D.app.settings`, `D.app.main`, `D.app.explore`, `D.app.capture`, `D.app.album`, `D.app.you`, `D.guide.teSec`
- **Parts, in order:** `ap:start` Start · `ap:onb` Choose · `s8onb` Who's exploring · `gd:g:pages` First pages · `set:help` Help and about · `ap:set` Settings shows · `s8set` Audience in Settings · `s5settings` Settings panel · `ap:you` You · `ap:main` Main AR screen · `tap:looks` On tap · `ap:explore` Explore menu · `ap:city` Today's city (Lab: `g:10m`) · `ap:whatnext` What next? (Lab: `s7end`) · `ap:capture` Capture and share · `ap:capstory` The postcard as a story · `ap:clip` A short clip · `ap:album` Album
- **Unity:** Runtime/UI/Screen (UI Toolkit screens)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** the first run's options (→ 1.1, 8.2, 8.1); the mascot's look and tips (→ 7.1, 7.4); tag looks (→ 2.3); the finding parts (→ 2.6); the Mini player itself (→ 4.1); the medals (→ 6.2); what an entry opens (→ Experiences, Places)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| **Start** | decided | `D.app.start` | `ap:start` | The app's first screen, every launch. |
| › Show Start | decided | `D.app.start` | `ap:start` | On · Off. |
| › A later launch holds | decided | `D.app.start` | `ap:start` | How long Start stays on a later launch. |
| › Loading lines | decided | `D.app.start` | `ap:start` | Its words (Aa) and its own picture. |
| **Onboarding** | decided | `D.app.onboarding` | `ap:onb` | The whole first run: its pages, their order, the questions and where each is asked. |
| › Ask the style | decided | `D.app.onboarding` | `ap:onb` | Asked on the first pages or not. |
| › How long · Where to ask | decided | `D.app.onboarding` | `ap:onb` | At the start · In the tour (the default) · Never. In the tour, How long is the first route's panel. |
| › Interests · Where to ask | decided | `D.app.onboarding` | `ap:onb` | At the start · In the tour (the default) · Never. |
| › Exploring together · Where to ask | decided | `D.app.onboarding.askTogether` | `ap:onb` | At the start · In the tour · Never: "Exploring together? Yes, together / Just me". |
| › Quick icons · Layout | decided | `D.app.onboarding` | `ap:onb` | The first pages' look. |
| › Who's exploring · Where to ask | decided | `D.app.onboarding.askAudience` | `s8onb` | At the app's start · On the first card · Never: Expert or Fun; Skip = the default. |
| › First pages | decided | `D.guidance.kinds` | `gd:g:pages` | The first pages' items, each with its words (the mascot's line on a page is that page's words). |
| › Help and about | decided | `D.app.settings` | `set:help` | Visitor may change it: Settings offers the first pages again. |
| **Settings and You** | decided | `D.app.settings` | `ap:set` | What Settings shows, each choice switched inside the element it offers, and You. |
| › Settings shows [V] | decided | `D.app.settings` | `ap:set` | Read only: each choice the visitor may change, each switched in its element (the guide's in 7.1, Haptics in 1.4, the language in 8.1, On the wall in Main AR, Help here). |
| › Audience in Settings (Aa) | decided | `D.words.tx` | `s8set` | Who's exploring, the depth, the theme, light or dark, the text size, motion: their words. |
| › The settings panel | decided |  | `s5settings` | The card's top bar's settings: language and light or dark. |
| › Your visit › Exploring together | decided | `P.profile.together` | `ap:set` | The visitor's own switch. |
| › The guide › Quiz along the tour → 6.2 | decided | `P.rallyAlong` | `ap:set` | Off · At stops; shown while 6.2's quiz rally allows Along a route. |
| › The guide › Suggestions | decided | `P.suggest` | `ap:set` | From this visit · What I look at · Off. |
| › Show me tips and questions again (button) | decided | `P` | `ap:set` | Resets what the guide has already asked. |
| › Maps app | decided | `P.maps` | `ap:set` | Ask each time · Google · Apple · Your phone's map app (a geo: link). |
| › You | decided | `D.app.you` | `ap:you` | The action bar's You: Stats (Expert: Places seen n of m; Stamps n of m) and My list (the one list every ♥ writes; its rows in the route's order with Go). |
| › Downloads · Sound of the place | later · M2 |  | `ap:set` | The visitor's offline packs and the place's sound. |
| **Main AR screen** | decided | `D.app.main` | `ap:main` | What the visitor sees over the wall. |
| › Hint when the wall is out of view | decided | `D.app.main` | `ap:main` | The tracking hint. |
| › Zoom buttons | decided | `D.app.main` | `ap:main` | Stored per wall in Unity (zoom_settings.show_ui_buttons). |
| › Action bar | decided | `D.app.main` | `ap:main` | Its buttons (the app's destinations), their order and the mascot's slot. |
| › Pointing | decided | `D.app.pointing` | `ap:main` | Pointers to the places off the screen: Point to, How many (the one cap), Pointer, How far. |
| › The finding parts → 2.6 | decided |  | `ap:main` | One reference row: each finding part's switch, place and words are 2.6's. |
| › Where am I · the wall strip | decided | `D.app.main` | `ap:main` | The mini-map and the route's wall strip are one element: folded to a bar, open on a tap. |
| › The wall's welcome | decided | `D.app.welcome` | `ap:main` | The welcome (On · Off), The wake (The wall wakes · None), Play (On · Off), Watch the wall (On · Off), Try; its words (Aa). |
| › The Mini player's place | later · M2 |  | `ap:main` | Where the card's Mini player sits after the card closes. |
| **On tap** | decided | `D.app.tap` | `tap:looks` | What a tap on a place shows: its looks [D] and the app's default. |
| › The app's default layout | decided | `D.app.tap` | `tap:looks` | A design cell (Style · Mode); a wall's or a level's other pick is 2.4's or 2.2's. |
| › On-tap layouts (list) | decided | `D.effects.looks` | `tap:looks` | What appears around the marker (ring, pulse, spotlight), the tag look it picks from 2.3 and its placement, actions, distance, the screen card. |
| › Button groups (list) | decided | `D.effects.looks` | `tap:looks` | Radial, capsule, in the tag, dock, tiles; at most; labels under icons. |
| › The base button order · the Auto rule | decided | `D.app.tap` | `tap:looks` | Which media buttons a place shows, automatically from its blocks. |
| › Button labels · when the phone moves · Ask field | decided | `D.app.tap` | `tap:looks` | Their words and behaviour. |
| › Coming soon on the wall | decided | `D.app.soon` | `tap:looks` | Its badge and its line. |
| **Explore menu** | decided | `D.app.explore` | `ap:explore` | The places, the stories, the tours, the moments and the search. |
| › Places · Tours · Search | decided | `D.app.explore` | `ap:explore` | Each entry on or off; an entry's word defaults to its target's name. |
| › Stories | decided | `D.app.explore` | `ap:explore` | On · Off: one switch for the shelf and the card's Stories section. |
| › Where it sits | decided | `D.app.explore` | `ap:explore` | After the places · Last. |
| › The shelf now (read only) | decided |  | `ap:explore` | Passive: its stories, kinds and the heard count. |
| › Moments | decided |  | `ap:explore` | A section listing the wall's moments (owner 6.3). |
| › Games · the order by audience | later · M2 |  | `ap:explore` | A Games entry; games before tours for Fun. |
| **Today's city** | decided | `D.app.main.minimap.city` | `ap:city` | The map's second view, a screen of its own: the search's map gains On the wall · Today's city. *Note: Moved from 2.6 › Wall mini-map (P20); its switch is drawn today in `g:10m`.* |
| › Today's city | decided | `D.app.main.minimap.city` | `ap:city` | A second view · Off. |
| › The city bar's profiles (read only) | decided |  | `ap:city` | Passive, code over this row: how much each audience is shown (content): Expert's street names (up to 8) and scale bar, Fun's few names; their type size follows the Style's scale and the visitor's text size, never the audience. The filters; Calm's cut. |
| › The pins and the legend (read only) | decided |  | `ap:city` | Passive: each place's pin carries the wall's condition badge (2.4 › Condition); the legend is drawn from that scale. |
| › Its layers → 5.2 | decided |  | `ap:city` | Reference to 5.2 › Map layer looks. |
| › 1650 plan (read only) | decided |  | `ap:city` | Passive: the bar shows Tinoco's 1650 plan to Expert only (a fixed rule). |
| **What next?** | decided | `D.guide.teSec` | `ap:whatnext` | The panel that ends a tour or a route: its sections, each On · Off and ordered. *Note: Moved from 7.2 › The tour's end (P10); the Lab draws it in `s7end` (`guide/tour-end.js` TE_SECS).* |
| › Suggested questions | decided | `D.guide.teSec.qs` | `ap:whatnext` | On · Off, its place in the panel. |
| › Ask right away | decided | `D.guide.teSec.ask` | `ap:whatnext` | On · Off, its place. |
| › Explore nearby | decided | `D.guide.teSec.near` | `ap:whatnext` | On · Off, its place. |
| › Go see it | decided | `D.guide.teSec.city` | `ap:whatnext` | On · Off, its place: the place's spot today, Directions, See it in Street View (a link). |
| › Small actions | decided | `D.guide.teSec.act` | `ap:whatnext` | On · Off, its place. |
| › The keepsakes → 1.3 | decided |  | `ap:whatnext` | Reference to Capture and share. |
| › The opinion → 1.7 | decided |  | `ap:whatnext` | Reference to 1.7 › Ask for an opinion (five stars and a comment under the keepsakes). |
| **Capture and share** | decided | `D.app.capture` | `ap:capture` | The postcard, the selfie with Azu, the visit card and the share sheet. An edit redraws the open keepsake. |
| › Capture and share | decided | `D.app.capture.on` | `ap:capture` | On · Off. |
| › Where it is offered | decided | `D.app.capture` | `ap:capture` | At the route's end · Only in What next?. |
| › The postcard · The selfie composite | decided | `D.app.capture` | `ap:capture` | Each On · Off. |
| › The frame | decided | `D.app.capture` | `ap:capture` | A clean tile frame · the sticker frame (a design cell: Style · Mode). |
| › Fun's stickers and find count | decided | `D.app.capture` | `ap:capture` | On · Off. |
| › The credit line (read only) | decided |  | `ap:capture` | Read only, fixed; its words in Aa. |
| › The visit card | decided | `D.app.capture.card` | `ap:capture` | Its rows: the time, the strip and the path as walked, the places seen, Fun's stamps, Expert's quiz score, the photo, To see in the city, Your stories. |
| › The postmark | later · M4-M7 |  | `ap:capture` | The wall's year on the postcard (data only so far). |
| › The postcard as a story | decided | `D.app.capture.story` | `ap:capstory` | On · Off: stickers, words and a finger brush before Share; its stickers and brushes read only. |
| › A short clip | decided | `D.app.capture.clip` | `ap:clip` | On · Off: Record ten seconds of the wall, the preview, Share (Unity: the native recorder). |
| **Album** | decided | `D.app.album` | `ap:album` | The wall's places to find, in sets (on per style: a design cell). |
| › Album | decided | `D.app.album` | `ap:album` | On · Off, per style. |
| › Sticker when a place is found | decided | `D.app.album` | `ap:album` | Fun only; Expert has no stickers. |
| › Sets (read only) | decided |  | `ap:album` | Passive, from the wall's sections (3.2): a set's places and finds; a set complete offers Hear the set's story. |
| › Stamps · Route stamps (read only) | decided |  | `ap:album` | Passive: a place's stamp, one automatic stamp per route. |
| › Medals → 6.2 | decided |  | `ap:album` | Reference to 6.2 › Medals. |

#### 1.4 · Sound and haptics [D]

*haptics, UI sounds, the Cues and the audio mix*

A Cue is a named haptic plus a sound that a game, a card, a screen or an On-tap layout picks.

- **Owner:** Services · **Status:** decided · **Block:** M2
- **Data:** `D.card.fb`, `D.app.cues`
- **Parts, in order:** `s4h` Haptics · `ap:cues` UI sounds, Cues and the mix (new; later)
- **Unity:** AudioSource one-shots; native haptics
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Was "feedback events" (P7). UI sounds, the Cues and the audio mix were never designed in the Lab: they are decided in Unity's services block (M2).
- **Never owns:** what plays at once (→ 1.5); the guide's music (→ 7.1.2); sounds on the wall (→ their Media here); which sound a card event plays (→ 4.1); messages to the museum (→ 1.7 Feedback)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Haptics | decided | `D.card.fb.haptics` | `s4h` | On · Off: small vibrations on taps and moments; the visitor can turn them off in Settings. |
| Haptics' strength | decided | `D.card.fb` | `s4h` | How strong. |
| UI sounds | later · M2 | `D.app.cues` | `ap:cues` | Named sounds, look assets. |
| Cues | later · M2 | `D.app.cues` | `ap:cues` | A named Cue: its haptic and its sound ("The mascot knocks": the Double knock). |
| The audio mix | later · M2 | `D.app.cues` | `ap:cues` | The app-wide ducking rule: the voice ducks the music and the sound of the place. |

#### 1.5 · Policy [R]

*what plays at once, comfort on the wall, sound overlap, earbuds and the locked screen*

No lower owner on purpose: a wall may only be quieter, never louder (its quieter overrides are 3.1.1's).

- **Owner:** Services · **Status:** decided · **Block:** M2
- **Data:** `D.app.effectPolicy`, `D.app.policy`
- **Parts, in order:** `pol:fx` What plays at once · `pol:comfort` Comfort · `s1c` Sound
- **Unity:** EffectDirector, EffectGateRule
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** a wall's budget and quieter overrides (→ 3.1.1, 3.1.5); the mix (→ 1.4); the packs (→ 5.5); a tour's look of the rest of the wall (→ 7.2 In the world)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| What plays at once | decided | `D.app.effectPolicy` | `pol:fx` | Showcase moments at once, loops in view, the visitor gate (read only). |
| Comfort | decided | `D.app.comfort` | `pol:comfort` | A tour on the wall: Dead zone, Grace before Away (1 s), Tilt for Lowered (45°), Longest phone-up (45 s), Lowering the phone (Rest view · Pause the tour). |
| Sound | decided | `D.card.cardCfg` | `s1c` | Audio overlap (switch or queue), when earbuds disconnect, with the screen locked, the Android earbud check. |
| Device tier, battery saver, the budget rules | Unity-only · M2 |  | `pol:fx` | Lower the phone, freeze the frame; measured on the phone (spike). |
| The second reviewer | later · after the pilot |  | `pol:fx` | Off; On for institutions. |
| The pack tier budgets and the Wi-Fi rule | later · M2 |  | `pol:fx` | Offer before the visit on Wi-Fi; Showcase streaming. |
| Social switches and moderation | later · after the pilot |  | `pol:fx` | For shared moments and visitor content (visitor content is never Media). |

#### 1.6 · On every wall [I]

*app-level media and the media several walls share*

With one wall, everything stays in the wall's Media; this node opens when a second wall arrives.

- **Owner:** Services · **Status:** later · **Block:** after the pilot
- **Data:** `app.json`
- **Parts, in order:** `ap:everywall` On every wall (new; later)
- **Unity:** EffectUse at App scope
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| App-level Media here | later · after the pilot |  | `ap:everywall` | Uses that play on every wall. |
| App media | later · after the pilot |  | `ap:everywall` | The home of media several walls share. |
| Cross-wall routes [V] | later · after the pilot |  | `ap:everywall` | A read-only list; edited in 6.1. |

#### 1.7 · Feedback [D]

*what the visitor tells the museum and what the app measures: corrections, the opinion, study mode, consent, metrics, experiments*

One event schema (id, session, event, feature, audience, look, depth, language, variant, study, app). Nothing is measured before the visitor's Yes.

- **Owner:** Feedback · **Status:** decided · **Block:** M2
- **Data:** `D.app.feedback`, `P.fb`
- **Parts, in order:** `ap:feedback` Feedback
- **Unity:** FeedbackSettings, FeedbackOutbox (Web3Forms; Unity Analytics; the study sheet by Apps Script), ConsentView, ExperimentRule, MetricsLogger
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** a place's Learn more links (→ 3.3.6); the Cues' haptics and sounds (→ 1.4)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Where messages go | decided | `D.app.feedback.endpoint` | `ap:feedback` | The form service and its form's name (Unity: Web3Forms, to the museum's email). |
| Suggest a correction · Add something | decided | `D.app.feedback.content` | `ap:feedback` | On · Off: every card's foot; a correction picks its block, then the field, the text now and the text proposed, the language and the app's version. Read by a person, applied by hand. |
| Ask for an opinion | decided | `D.app.feedback.ask` | `ap:feedback` | At a tour's or a route's end · At a route's end only · Never: five stars and a comment under What next?'s keepsakes, once a visit. |
| Study mode | decided | `D.app.feedback.study` | `ap:feedback` | Off · On, with SUS and UEQ-S after the stars (their words the standard's, never edited). |
| Compared (the experiments) | decided | `D.app.feedback.experiments` | `ap:feedback` | An accordion: How places show (Markers · Outlines), Depth (Quick · Normal), The style (Premium · Playful); each Off · On; one option a visitor, from the anonymous id, kept for the visit, logged on every event. |
| Automatic metrics | decided | `D.app.feedback.metrics` | `ap:feedback` | On, after consent (the default) · Off (a wall with no analytics account). |
| The event's fields (read only) **DEV** | decided |  | `ap:feedback` | Read only: the one schema. |
| The consent's words (Aa) | decided | `D.words.tx` | `ap:feedback` | Aa. |
| The live log **LAB** | decided | `LAB` | `ap:feedback` | The outbox, Export JSON, the sheet's CSV. |

#### 1.8 · Together [R]

*several phones on one wall: shared play, its roles and its words*

Several phones on one wall: one leads, the others follow or explore.

- **Owner:** Several phones · **Status:** decided · **Block:** M9+
- **Data:** `D.app.shared`
- **Parts, in order:** `exp:sharedplay` Shared play (was on 6.0)
- **Unity:** SharedSession (real networking), roles as a field on the messages
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** New node (P8): Shared play is app data (D.app.shared) and its own domain, moved from 6.0. The preview bar's Add a phone stays an Editor tool.

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Shared play | decided | `D.app.shared.on` | `exp:sharedplay` | On · Off (Off by default). |
| Roles | decided | `D.app.shared.roles` | `exp:sharedplay` | Off · A guide and followers: the Guide (a teacher's tablet) leads the years, scenes, shows and the route; a follower Follows or Explores, and Back to the guide re-joins; the big screen is a follower with no camera. |
| Its join words (Aa) | decided | `D.words.tx` | `exp:sharedplay` | Aa. |
| The late joiner (read only) | decided |  | `exp:sharedplay` | Passive: "You joined at stop 4: hear the first 3 on the bench?". |
| A moment shared by several phones | later · M4-M7 |  | `exp:sharedplay` | A moment started on one phone plays on the others. |

### Tab 2 · Marker Config

> How every marker on this wall looks and behaves. A POI only picks from here; the wall itself (tracking, media, theme) is in Places › The wall.

It also holds how a visitor finds the markers: search, filters and the minimap (2.6). Unity's existing Global Scene sections become these nodes' rows, never drawn beside them.

#### 2.1 · Categories [D]

*the category table: words, colour, symbol*

Categories are what a place is; the interests are 8.2's (kind Interest).

- **Owner:** The wall · **Status:** decided · **Block:** M3
- **Data:** `D.wall.cats`, `category_styles`
- **Parts, in order:** `cat:table` The categories (Lab: `cat:table`, `g:1`)
- **Unity:** Marker › Category Symbols (MarkerDesign.cs), DefaultCategoryStyles
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Unity's Marker › Category Symbols section becomes these rows, never drawn beside them (P14).
- **Never owns:** a POI's category (→ 3.3.1); the symbol files (→ 2.4 Symbols); the interests (→ 8.2)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Each category (list) | decided | `D.wall.cats` | `cat:table` | Its label (every language), colour and symbol pick; its use count includes the places that have it as Also. |
| Each category's keywords | later · M3 | `D.wall.cats` | `cat:table` | The search's extra words for a category. |

#### 2.2 · Hierarchy Levels [D]

*what shows at each level of the wall, and the looks each level picks*

Each level's picks override the wall's defaults (2.4); a POI's override the level's. Which places show at each depth is 1.1 › Depth › Places.

- **Owner:** The wall · **Status:** decided · **Block:** M3
- **Data:** `D.wall.levels`, `hierarchy_levels`
- **Parts, in order:** `g:6` Hierarchy Levels (Unity-only) · `lv:looks` The wall's levels
- **Unity:** Hierarchy Levels (GlobalScene.cs); its Aa button → Label style
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Unity's Hierarchy Levels section | Unity-only · M3 | `hierarchy_levels` | `g:6` | Layers, picks and each level's own declared values: size, show label, label style, marker effect picks, spin ring, reveal delay and duration, facing, keywords. |
| Each level (list) | decided | `D.wall.levels` | `lv:looks` | Its Name (every language), Priority (Hub 1, Landmark 2, Detail 3), its layers and picks (point, region, tag, model, On-tap); a passive Used for line. |
| + Add a level · Remove (button) | decided | `D.wall.levels` | `lv:looks` | A new level goes last with the next Priority; a removed level's places fall back to the last level; one Undo step each. |

#### 2.3 · Labels and tags [D]

*the marker label looks and the tag looks*

Who picks a label look: a point look names one, a level's Label style overrides it, a POI's pick overrides the level's.

- **Owner:** The wall · **Status:** decided · **Block:** M3
- **Data:** `label_*`, `D.wall.labelNumbers`
- **Parts, in order:** `g:0` Labels, Text & Fonts (Unity-only) · `tag:playing` Playing · `lb:numbers` Numbers on the places
- **Unity:** LabelsAndFonts.cs; tag looks new
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The marker label looks | Unity-only · M3 | `label_*` | `g:0` | Shown (always, on tap, off), chip or halo, gap, size, face (a pick from 1.2's Fonts), position. |
| The tag looks | later · M3 |  | `g:0` | One family: label, chip, card, immersive, panel; a level's tag layer uses one at rest, an On-tap layout picks one on tap. |
| Playing | decided | `D.effects.looks` | `tag:playing` | Each tag look as the tour balloon on the wall. |
| Numbers on the places | decided | `D.wall.labelNumbers` | `lb:numbers` | Off · On: each place's name on the wall starts with its number, the same as Today's city's pins. |

#### 2.4 · Markers [D]

*the marker looks, the condition scale and the marker's time*

The wall's default picks are design cells (Style · Mode).

- **Owner:** The wall · **Status:** decided · **Block:** M3
- **Data:** `D.effects.looks`, `D.effects.picks`, `D.wall.conditions`, `effect_defaults`, `badge_categories`, `outline_levels`
- **Parts, in order:** `mk:looks` Marker looks (Lab: `mk:looks`, `g:5`) · `cond:table` Condition (Lab: `cond:table`, `g:3`, `g:4`) · `mk:time` Through time
- **Unity:** MarkerDesign.cs, Effects.cs; SpriteKeyLibrary (IconLibrary.asset); MarkerSymbolTexturePostprocessor.cs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Unity's Badge and Outline sections become the Condition scale's rows; its Marker effects section becomes the marker effect looks (P14).
- **Never owns:** a POI's pick (→ 3.3.3); a level's pick (→ 2.2); label looks (→ 2.3); what appears around a tapped marker (→ 1.3 On tap); media looks on the wall (→ 5.2)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Marker looks (list) | decided | `D.effects.looks` | `mk:looks` | Point, region and marker effect looks (pulse, ripples, halo, beacon), intro, idle, how the marker reacts to a tap; each named, based on a framework look, Used by N. *Note: The Lab's look "Classic" is named Pin (P16).* |
| The wall's default picks | decided | `D.effects.picks` | `mk:looks` | Point, region, label, tag, On-tap layout, marker effects on: design cells (Style · Mode). |
| Condition (list) | decided | `D.wall.conditions` | `cond:table` | The one scale: each step's words, order, outline (level and line style), badge symbol and colour; read by the marker's ring and badge, the card's Status and Compare Points, and Today's city's pins and legend. |
| Through time | decided | `D.wall.markerTime` | `mk:time` | One mode per wall: Before it was built (Hide · Ghost · Always shown); Once it is gone (Hollow · Faded); Its year by the name (Short "–1755" · Full "until 1755" · On focus). |
| A region look's media fill | later · M3 |  | `mk:looks` | Fit, opacity, plays. |
| The wall's default label and tag picks | later · M3 |  | `mk:looks` | Beside the marker picks. |
| Symbols | Unity-only · M3 |  | `mk:looks` | The wall's symbol set and the outline ring sprites (MarkerAssets/), a one-POI symbol (Used by 1), the framework's symbols read only. |

#### 2.5 · Orientation · LOD · Zoom · Displacement [D]

*how markers face, thin out, zoom and make room*

Unity's existing sections, kept as they are (the Lab draws them locked).

- **Owner:** The wall · **Status:** Unity-only · **Block:** M3
- **Data:** `orientation_settings`, `lod_settings`, `zoom_settings`, `displacement_settings`
- **Parts, in order:** `g:2` Orientation (Unity-only) · `g:7` LOD (Unity-only) · `g:8` Zoom (Unity-only) · `g:9` Displacement (Unity-only)
- **Unity:** Orientation.cs, LodZoom.cs, Displacement.cs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Orientation | Unity-only · M3 | `orientation_settings` | `g:2` | How markers, labels and badges face the camera. |
| LOD | Unity-only · M3 | `lod_settings` | `g:7` | How much detail shows with the distance. |
| Zoom | Unity-only · M3 | `zoom_settings` | `g:8` | Range and gestures; the markers follow the zoom. |
| Displacement | Unity-only · M3 | `displacement_settings` | `g:9` | How labels make room for each other: algorithm, who gives way, overlap, max move, leader lines. |

#### 2.6 · Select, Filter & Search [D]

*selection, search, filters, results, minimap, voice, keyword fields*

Its finding parts write the app's main screen (D.app.main): they are drawn here because they find this wall's markers. Today's city is a screen of its own (1.3).

- **Owner:** Routes, search and suggestions · **Status:** decided · **Block:** M4-M7
- **Data:** `D.app.main`, `select_filter_search`, `search_fields`, `D.wall.topicRank`
- **Parts, in order:** `g:10` Select, Filter & Search (Unity-only) · `g:10s` Search box · `g:10f` Filters button · `g:10m` Wall mini-map · `mk:rank` Markers by the visit's interest
- **Unity:** SearchFilter.cs; TileStories.Find (WallLoupe, LoupePlan, FacetFilterRule)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** P24, P20.
- **Never owns:** the main screen's other parts (→ 1.3 Main AR); synonym groups (→ 8.2); a POI's keywords (→ 3.3.1); the answers to questions (→ 7.5); Today's city (→ 1.3)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Unity's Select, Filter & Search section | Unity-only · M4-M7 | `select_filter_search` | `g:10` | Selection, matching, typo tolerance, facets and dimming, results and views, keyword fields; Synonym Groups → 8.2. |
| Search box | decided | `D.app.main` | `g:10s` | Search (at the top · off), Near …; Suggestions (On · Off); What it finds (Places · Places and sections · Everything, the default: a running game hides its answers and offers its hint row); Recent searches (On · Off); Filters (Categories and sections · Categories · Sections · Off); The map (On · Off); Voice (Fills the field, the default · Opens Ask · Off); its words (Aa). |
| The search box's declarations (read only) | decided |  | `g:10s` | Passive: at most 5 results (4 at text L), Ask last, one typo from 5 letters, near you first; the strip and the loupe (160 pt, 200 at text L); every place can be found and tapped in the loupe. |
| Filters button | decided | `D.app.main` | `g:10f` | Filter button (it opens the search on its chips); the facets: categories, sections, interests, the 1755 fate. |
| Era filter | later · M4-M7 |  | `g:10f` | Expert: filter by era (proposed, data only). |
| Wall mini-map | decided | `D.app.main.minimap` | `g:10m` | When and where; Places on the map. |
| Minimap: size, projection, bounds | later · M4-M7 |  | `g:10m` | The mini-map's geometry. |
| Today's city → 1.3 | decided |  | `g:10m` | Reference to 1.3 › Today's city (its switch lives there). |
| Voice indicator | later · M4-M7 |  | `g:10s` | The listening indicator. |
| Markers by the visit's interest | decided | `D.wall.topicRank` | `mk:rank` | On · Off: while an interest route plays or a search filter is on, its places' markers grow (1.3x) and the rest shrink (0.8x). *Note: The Lab's label says "topic" (P6).* |

### Tab 3 · Places

> The wall, its zones and its POIs, one list each, in order: each place's own content. Their looks come from Marker Config, Detail Card and the Library.

Open a POI to edit it: it becomes the POI the phone shows. Move earlier / Move later on a POI's line change the POIs' order (one Undo step each), which the phone's numbering follows.

#### 3.1 · The wall [I]

*the wall's own: identity and theme, tracking, standing, time, on the wall, questions*

The wall's item opens on its sections 3.1.1-3.1.6, collapsed.

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **A list:** The wall (wall, walls)
- **Data:** `D.wall`
- **Unity:** WallConfigData, ImmersalWallTracker
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Split into numbered sections like a POI (P4).

##### 3.1.1 · Identity and theme [I]

*name and config, its media, its theme over the app's default, rights, sources, a kit*

The wall's own theme: the app's default, or this wall's own pick, one cell at a time.

- **Owner:** The wall · **Status:** decided · **Block:** M3
- **Data:** `D.wall`, `D.wall.theme`
- **Parts, in order:** `s1m` Media · `wall:theme` Theme
- **Unity:** WallConfigData (wall_name, immersal_map_id have no Editor row today)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** D23 in the cell model (§1.4).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Name and config | later · M3 | `D.wall` | `s1m` | The wall's name (every language) and its config file. |
| Media | decided | `D.wall` | `s1m` | Where the wall's media files live (`media/_wall/`, the wall's own stock). |
| Theme | decided | `D.wall.theme` | `wall:theme` | This wall uses the app's default, or its own pick of each closed choice (style, mode, accent, roundness, Block cards, density, Control edges, Shadows, glass, motion level): the wall's cells; a cell the wall has not set follows the app. |
| Quieter overrides | later · M3 |  | `s1m` | Quiet hours: a wall may only be quieter than 1.5. |
| Rights and permissions | later · after the pilot |  | `s1m` | Artwork licence, scanning permission. |
| Sources | later · after the pilot |  | `s1m` | The wall's general bibliography (each record's sources are its own). |
| Start from a kit | later · after the pilot |  | `s1m` | Applies a Wall Kit (5.4); Compare with the kit. |

##### 3.1.2 · Tracking [I]

*the wall's scale and its place in the world, beside the Immersal map*

The georeference is one record per wall, derived when the Immersal map is geo-aligned. A new fit re-bakes the map layers in one Undo step.

- **Owner:** The map · **Status:** decided · **Block:** M4-M7
- **Data:** `D.wall.plane`, `D.wall.geo`
- **Parts, in order:** `wall:scale` The wall's scale · `wall:geo` Georeference
- **Unity:** WallGeoreference, GeoWarp, GeoMapPicker, GeoSnap, WikidataProposer, PointProposer
- **Unity tool:** Scene view (control points' handles)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The wall's scale | decided | `D.wall.plane` | `wall:scale` | Not verified · Verified, and its length in metres (passive); the routes' walks and the pointer's distance read it. |
| The Immersal map, reference photo, QR code, fine-lock photos | Unity-only · M3 | `immersal_map_id` | `wall:scale` | Per panel, with light and review date; never shown to visitors. |
| The measured alignment error and field-test results | Unity-only · M3 |  | `wall:scale` | Read only, from the tracking spike. |
| The site · Facing · Facing verified | decided | `D.wall.geo` | `wall:geo` | The museum's site and the compass direction a visitor looks in when facing the tiles; directions show only once Facing is verified. |
| The control points | decided | `D.wall.geo.points` | `wall:geo` | An accordion: each Confirm · Off, its error in metres and in tiles, its handle on the wall; Pick on the map (snapped to a building's corner or a street's line, Alt free; the arrows nudge a metre, Shift 10 m; one Undo step a pick or a burst). |
| The fit (read only) | decided |  | `wall:geo` | Passive: "Median 31 m · 90 % under 48 m · worst: …"; one straight stretch a section, joined (the 22 m panel's piecewise scale). |
| Proposals | decided | `D.wall.geo.refused` | `wall:geo` | Wikidata's items by a place's name and the point proposer's (the painting's ends and its river line each quarter, with today's shore), each Accept · Refuse; a refused one is kept. |
| The sections · The old plans (read only) | decided |  | `wall:geo` | Passive: each section's scale and eye; each old plan's points, fit and reach. |
| You are here · The way to the places (read only) | decided |  | `wall:geo` | Passive: the museum's spot from the wall's site, never GPS; "Facing not verified: directions hidden". |
| All of Lisbon around you | decided | `D.wall.geo.ring` | `wall:geo` | On · Off: with Today's city on the wall and Facing verified, the main places at the screen's edge where their arrows point (never at Calm nor at text L). |

##### 3.1.3 · Standing [I]

*where the visitor stands: safe standing spots, the spot to watch the show, the leash*

The safe standing spots are defined here; a section (3.2) and a show (6.3) refer to them. The guide says where to stand as a lead-in before the tour's first words (the pill is its caption).

- **Owner:** The wall · **Status:** decided · **Block:** M3
- **Data:** `D.wall.spots`, `D.wall.tooCloseM`, `D.wall.showSpot`, `D.wall.leashM`, `D.wall.standM`
- **Parts, in order:** `wall:spots` Safe standing spots · `wall:leash` The leash
- **Unity:** StandingSpot on the floor plan (from the tracking spike), StandingSpotRule, StandHereHint, StepBackHint
- **Unity tool:** Scene view (the floor plan)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** One vocabulary for standing spots (P5). Merge plan item 231 proposed Safe standing spots under 3.1 › Tracking; with 3.1 split (P4) they sit here, and the floor plan reads 3.1.2's scale.

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Safe standing spots | decided | `D.wall.spots` | `wall:spots` | The floor plan from above (the wall, its places, each spot's reach as a wedge, Too close as a band); Every place reached (passive); each spot in place: Its name, Along the wall, From the wall, Its reach (from, to); + Add a spot (the widest stretch no spot reaches) and Remove, one Undo step each. |
| Too close | decided | `D.wall.tooCloseM` | `wall:spots` | 1 m: nearer, the pill says A step back until the visitor is 0.2 m past it (never during the show's good spot). |
| Standing spot | decided | `D.wall.standM` | `wall:leash` | The tour's standing distance. |
| A spot to watch the show | decided | `D.wall.showSpot` | `wall:leash` | Along the wall and from the wall: while the finale is a show, a tour ends there and the good-spot guide starts from it. |
| The leash | decided | `D.wall.leashM` | `wall:leash` | How far the tour balloon follows the phone, shown as "1.2 m ≈ 25°". |

##### 3.1.4 · The wall's time [I]

*the wall's axes and their stops, highlights, the day, the rules, the time loupe*

One clock per wall, written only through one setter; every surface reads it. The time control offers the stops.

- **Owner:** Time · **Status:** decided · **Block:** M4-M7
- **Data:** `D.wall.time`, `D.wall.dateSounds`, `D.wall.daySounds`
- **Parts, in order:** `wall:time` The wall's time
- **Unity:** WallTimeDefinition, TimeAxisDefinition, TimeStop, TimeState, DayAxis, DayLook, TimeLoupe, SectionAudio
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Time is one of the domains, and a findable node (P4; editor.md §8 #2).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The axes | decided | `D.wall.time.axes` | `wall:time` | Through the years and The day, each a foldout with Home and the Automatic proposals (from the places' Built years, the media's Depicts and the Timeline blocks' dates; Accept · Hide). |
| The stops | decided | `D.wall.time.axes` | `wall:time` | An accordion: Date, It is, Name, Fun's words, Importance; ▶ moves the wall's time; a Years stop's Fun's picture. |
| Highlights | decided | `D.wall.time.axes` | `wall:time` | Each: name, Fun's words, span, its zoom (from, to, Hours · Days), its stops (each its hour, "its picture", its life); ▶ opens its zoom ruler; + Add a highlight. Its telling is 6.3's journey. |
| The day | decided | `D.wall.time.axes` | `wall:time` | Opens and Closes (whole hours), Offer it at the real hour (Offer · Off), each stop's Its look (As painted · Dawn · Dusk · Night) and Its bell (every language, optional). |
| The year's sounds | decided | `D.wall.dateSounds` | `wall:time` | Per marked date (13 June, Christmas): its sound (None · a sound record) and its volume; ▶ the phone on that date. |
| The day's beds | decided | `D.wall.daySounds` | `wall:time` | Per Day stop with a bed (Dawn: dawn birds; Night: the night watchman): its sound and its volume; the watchman's now-and-then is a fixed rule. |
| Rules | decided | `D.wall.time.rules` | `wall:time` | Home after a pause (Never · 10 min · 30 min, the default · 1 hour); One control on screen (passive: the time control and Today's city never open together). |
| The time loupe | decided | `D.wall.time.loupe` | `wall:time` | On · Off, Opens on (a stop), Look (Clear glass · Magnifier), At Calm (Off by default), What changed (passive). |
| Games through time (read only) | decided |  | `wall:time` | Passive: Guess the year and Which came first? and who they are shown to (Edit in 6.2 ›), Ask through time (Ask's set_time), the postcard's stamp. |

##### 3.1.5 · On the wall [I]

*the wall's Media here: uses, scenes and acts, map uses, caption anchors, under the river, the budget*

Every use is edited on its target. The budget counts the wall's uses (25, approved for the demo wall; a scene counted alone; the map uses as one group).

- **Owner:** The wall · **Status:** decided · **Block:** M3
- **Data:** `D.wall.mediaHere`, `D.wall.budget`, `D.wall.captions`, `D.wall.underRiver`
- **Parts, in order:** `wall:onwall` On the wall · `wall:captions` Caption anchors · `wall:underriver` Under the river (Fun) · `wall:all` Everything on this wall
- **Unity:** EffectUse; WallMoment (Timeline) for a scene's acts
- **Unity tool:** Timeline (a scene's acts)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Its Media here (list) | decided | `D.wall.mediaHere` | `wall:onwall` | Each use: its look, intensity, placement, cue (Time and date: When, At a zoom's moment), links, Points at the content. |
| A scene | decided | `D.wall.mediaHere` | `wall:onwall` | Told at, Scope (Wall · Region), Length per depth, Sensitive notice, Minimum age, Haptics under Reduce Motion, The offer, The quiet line, The rebuilding line, Mood (read only), Its record, each Part with its forms; For this visit (read only); six Sound rows; The fall plays · Plays now; The cracks play · Cracks now. |
| The scene's acts | decided | `D.wall.mediaHere` | `wall:onwall` | Each act: its length per depth, its line (Fun · Expert), Calm's still, its media record (Edit ›); Act 3 · the new grid (On · Off); Act 4 · Today shows (photo · today's city · both); then The time slider (its four stops). |
| The map uses | decided | `D.wall.mediaHere` | `wall:onwall` | Today's streets, Today's shore, Where they stand today, the Baixa from the painter's eye, Tinoco's plan of 1650 draped (cue Button; Expert only): counted as one group in the budget. Their look picks are design cells: Playful picks the chalk looks (5.2). |
| Caption anchors | decided | `D.wall.captions` | `wall:captions` | An accordion: each printed caption's place and spot (the Lab's two are stand-ins). |
| Under the river (Fun) | decided | `D.wall.underRiver` | `wall:underriver` | On · Off: pointing the phone down past the river line opens the water. |
| Budget | decided | `D.wall.budget` | `wall:onwall` | The value and its meter. |
| Everything on this wall [V] | decided |  | `wall:all` | A view: every use, its cost against the budget. |

##### 3.1.6 · Questions [I]

*the bank of questions about several places*

Read by the quiz rally, Guess the year and Knowledge Check blocks. One question record with its Kind (one WallQuestion), the place's own questions included (3.3.7).

- **Owner:** Play · **Status:** decided · **Block:** M9+
- **Data:** `D.wall.questions`
- **Parts, in order:** `wall:questions` Questions
- **Unity:** WallQuestion (one record, its Kind)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Each question (list) | decided | `D.wall.questions` | `wall:questions` | In place: its answer (a place or a section), its choices, its explanation, Fun · Expert, every language, Shown. |
| Kind Where today | decided | `D.wall.questions` | `wall:questions` | Its answers are today's spots: Its spots (each spot's name in every language and its picker) and + Add a spot (named after the nearest named place). |
| Kind Year | decided | `D.wall.questions` | `wall:questions` | The question, It shows, The explanation, Shown: Guess the year asks it. |

#### 3.2 · A zone [I]

*a shape with no card: a section of the wall or a find*

Opening a zone makes it current; while 3.2 is open the phone's wall draws the sections. The list's action Cut into N sections sits on the Zones heading.

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **A list:** Zones (zone, zones)
- **Data:** `D.wall.zones`
- **Parts, in order:** `wall:sections` The wall's sections (was on 3.1) · `pl:zones` A zone
- **Unity:** WallZone, WallSection
- **Unity tool:** Scene view or Splines (a zone's shape)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Moved from 3.1 (P5).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Cut into N sections (button) | decided | `D.wall.zones` | `wall:sections` | The list's action: one Undo step; each section's story kept by its number; the real wall's count shown passively. |
| **A section** | decided | `D.wall.zones` | `pl:zones` | Name, Its right edge, Its standing spot (a pick of 3.1.3's safe spots), The set's story, its set (passive). |
| › Its sound | decided | `D.wall.zones` | `pl:zones` | A sound record and When (Always · By day · At night). |
| A find | decided | `D.wall.zones` | `pl:zones` | Name, shape (a box for now), the find tag, Motif (8.2), A repeated pattern, Reader line ("For the grown-up"). Its words are 6.2's, stored on its first zone. |
| Other shapes | later · M3 |  | `pl:zones` | A line or a point, drawn with handles on the wall. |
| Its Media · On the wall | later · after the pilot |  | `pl:zones` | A zone's own media and its Media here. |

#### 3.3 · A POI [I]

*one place: its identity, position, marker look, media, on the wall, card and guide script*

The POIs list holds only points with a card; a point with no card is a zone. A POI opens on its sections 3.3.1-3.3.7, collapsed.

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **A list:** POIs (POI, POIs)
- **Data:** `D.wall.pois`, `pois[]`
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

##### 3.3.1 · Identity [I]

*what the place is, its facts, its interests and its linked places*

Its Interests row holds the roll-up from its blocks plus its own picks.

- **Owner:** The wall · **Status:** decided · **Block:** M3
- **Data:** `D.wall.pois`, `D.poi.solemn`
- **Parts, in order:** `m3:solemn` Solemn point (Lab: `m3`) · `pl:cats` What it is · `pl:keywords` Keywords · `tags:place` Shown · `pl:facts` Its facts (Lab: `pl:facts`, `m5`) · `pl:links` Linked places
- **Unity:** Marker Style › Category, Hierarchy Level; Outline › status; Summary & Keywords
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** The old 3.3.10 Lenses folded in (P6).
- **Never owns:** the tables (→ 2.1, 2.2, 2.4); its marker's look (→ 3.3.3)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Solemn point | decided | `D.poi.solemn` | `m3:solemn` | A solemn place: the guide's manner and the wall's play quiet down there. |
| Name and summary | later · M3 | `pois[].name` | `pl:cats` | In every language. |
| What it is | decided | `D.wall.pois` | `pl:cats` | Category and Also (up to 2, one Undo step each), Level, Condition, Built. |
| Today | decided | `D.wall.pois.today` | `pl:cats` | Where it stands today (Pick on the map · Pick on the wall · Confirm the nearest open-data feature · Same as painted; Standing · In part · Gone) and Its name today. |
| Lost in | decided | `D.wall.pois` | `pl:cats` | Beside Built; proposed from the scene's year when Today is Gone, with a read-only presence line. |
| Keywords | decided | `D.wall.pois.keywords` | `pl:keywords` | Every language; the search reads them with 8.2's synonym groups. |
| Shown | decided | `D.wall.pois.tags` | `tags:place` | The place's tags: its audiences and Never (its importance is its level's rank). |
| Its facts | decided | `D.wall.pois.facts` | `pl:facts` | People (each with a role), Style, Function, Motifs: pickers from 8.2. |
| Interests | decided | `D.wall.pois.facts` | `pl:facts` | The roll-up of its blocks' interests plus its own picks (8.2, kind Interest). |
| Linked places | decided | `D.wall.pois.links` | `pl:links` | The author's links and the code's top 3 proposals, each with its reason and strength: Confirm · Edit the why · Hide; n more, weaker; + Link a place. |
| Readiness | later · M3 |  | `pl:cats` | Ready · Coming soon. |
| Takes part | later · M3 |  | `pl:cats` | In search, the minimap and pointers. |

##### 3.3.2 · Position and shape [I]

*position, facing, the Verified lock, region shapes, its painted spot*

Drawn with handles in the Scene view.

- **Owner:** The wall · **Status:** decided · **Block:** M3
- **Data:** `poi.position`, `poi.world.shapes`
- **Parts, in order:** `pl:shapes` Shapes · `pl:geo` Its painted spot
- **Unity:** Position (PositionTabs.cs), MarkerSceneEdit.cs
- **Unity tool:** Scene view
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Position and facing | Unity-only · M3 | `poi.position` | `pl:shapes` | Moved and turned in the Scene view. |
| The Verified lock | Unity-only · M3 | `poi.position` | `pl:shapes` | Locks a verified position. |
| Region shapes and knots | decided | `poi.world.shapes` | `pl:shapes` | Each shape of the place. |
| Its painted spot (read only) | decided |  | `pl:geo` | Read only, from the georeference, with its drift from today's spot. |

##### 3.3.3 · Marker look [I]

*its picks: layers, point, region and label looks, badge, symbol, On-tap layout*

Picks only, plus declared properties; values stay at 2.3 and 2.4.

- **Owner:** The wall · **Status:** decided · **Block:** M3
- **Data:** `poi.world.point_style`, `on_tap.tap_layout`, `badge_category`, `has_custom_symbol`
- **Parts, in order:** `pl:look` Marker look
- **Unity:** Marker Style › Use Custom Symbol; Badge Style
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Layers · point look · region look per shape | decided | `poi.world` | `pl:look` | Over its level's. |
| On-tap layout | decided | `on_tap.tap_layout` | `pl:look` | Default: its level's. |
| Label look | later · M3 |  | `pl:look` | A pick of 2.3's label looks. |
| Badge category and custom symbol | Unity-only · M3 | `badge_category` | `pl:look` | A pick from 2.4's symbols. |

##### 3.3.4 · Media [V]

*this place's media, each a link to the block that shows it, each file with its record*

A view: it edits nothing of its own. Each record's home is 5.1; each block's media is edited in its block (3.3.6).

- **Owner:** The card · **Status:** decided · **Block:** M4-M7
- **Data:** `D.media`, `D.library.components`
- **Parts, in order:** `pl:mediarefs` The place's media · `pl:make` + Make media
- **Unity:** the Media Library window
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** P21.

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The place's media [V] | decided |  | `pl:mediarefs` | Each media block a link to its foldout on 3.3.6. |
| + Make media (button) | decided |  | `pl:make` | The flow in one foldout: kind, source and generator (Code look · Stock · Upload · Blender · Capture · Generate), the quote line, Generate → a job card, Add the files → Draft takes. |
| Add · Move up | later · after the pilot |  | `pl:mediarefs` | Move a component up to the wall when a second place uses it (one Undo step, offered, never automatic). |

##### 3.3.5 · On the wall [I]

*this place's Media here on the wall*

Each use's placement is drawn in the Scene view.

- **Owner:** The wall · **Status:** decided · **Block:** M3
- **Data:** `D.wall.mediaHere`
- **Parts, in order:** `pl:onwall` On the wall
- **Unity:** EffectUse
- **Unity tool:** Scene view (placement)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Each use (list) | decided | `D.wall.mediaHere` | `pl:onwall` | The look it picks, intensity, placement (anchor shape, offset, corners), cue, links. |
| Its cue Time and date | decided | `D.wall.mediaHere` | `pl:onwall` | When (from, to) and At a zoom's moment (Any · each highlight's zoom stop). |
| Points at the content | decided | `D.wall.mediaHere` | `pl:onwall` | Yes · No: Expert plays only those in a tour. |
| Plays · Make media for this use | decided |  | `pl:onwall` | A passive Plays line and the make flow inline. |

##### 3.3.6 · Card [I]

*its sections, its blocks in order and each block's content*

One foldout per block, its content in place. Each block's and row's words are cells (Language · Audience); what shows is its tags (importance, Never, audiences), never a cell.

- **Owner:** The card · **Status:** decided · **Block:** M4-M7 · **Was:** 3.3.7
- **Data:** `D.poi.card`, `D.poi.story`, `D.poi.hero`, `place.learnMore`, `pois[].card`, `BlockInstanceData`
- **Parts, in order:** `m0` Sections and starter · `mcard` The blocks · `pl:stories` Its Stories section · `pl:learnmore` Learn more
- **Unity:** Card Content, CardStarter.cs, ComposedBlock.cs, ElementPreview.cs, ElementRowEditor.cs; LearnMoreBlockView
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** kinds' defaults and card-part looks (→ 4.3, 4.4); media looks (→ 5.2); templates (→ 4.5); a file's caption, credit, licence (→ 5.1); questions (→ 3.3.7, 3.1.6)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Sections hidden on this card · Card starter | decided | `D.poi.card` | `m0` | Apply a starter (4.5); copied, then its own. |
| The blocks (list) | decided | `D.poi.card` | `mcard` | In order, each a foldout: its content first, its picks and declared properties (variant, display, emphasis, Component Overrides, Row options, row motion and tap). |
| + Add block (button) | decided | `D.poi.card` | `mcard` | Offers every kind but the Header. |
| A block's importance | decided | `D.poi.card.tags` | `mcard` | On each block's collapsed row: 1-10 in the three groups' colours, Never after them; a block's Tell me more importance in its foldout. |
| A block's audiences · Interests · Facts | decided | `D.poi.card.tags` | `mcard` | Its audiences; the wall's interests it is about; the people and styles its words name (a draft accepted in place). |
| A block's and a story row's When | decided | `D.poi.card` | `mcard` | Beside Shown and Interests; proposed from the years in its words. |
| Media here cells | later · M3 | `D.poi.card` | `mcard` | Each media cell and its links (Show it on the wall, On by default). |
| Header | decided | `D.poi.hero` | `mcard` | Its own title (default: the POI's name); Then picture (Split then and now's Then side). |
| Before and After › Two stops | decided | `D.poi.card` | `mcard` | Then stop and Now stop. |
| Compare Points › Compares | decided | `D.poi.card` | `mcard` | The place this block compares with (the places still to come left out). |
| A media block's media | decided | `D.poi.card` | `mcard` | In its foldout: the Gallery's pictures and focus points, Before and After's pictures, the 3D model, the 360 picture, the Audio Guide's cover and chapters. |
| Story block › Its story | decided | `D.poi.story` | `mcard` | Kind, How sure, Hook, Teller, The end, Look up, the passive lines and Try ▶; each page row's beat (When, Frame, On the wall, Disputed, Find, Length); the block's picture its own. |
| Its Stories section [V] | decided |  | `pl:stories` | A view: every story touching the place, each with Edit in its home ›. |
| Learn more | decided | `place.learnMore` | `pl:learnmore` | An accordion of the place's links: each Kind, its words, its address, Remove; + Add a link. Read by the card's foot and the Learn more block. |
| A Knowledge Check's picks | later · M9+ |  | `mcard` | From its place's bank or the wall's (3.3.7, 3.1.6). |
| The Sources block | later · after the pilot |  | `mcard` | The place's sources on the card. |
| The card's warnings (read only) | decided |  | `mcard` | Passive: what is missing on this card. |

##### 3.3.7 · Guide script [I]

*the place's tour, its questions, game words, jokes and the tour's end here*

Any value keyed by a place is here, never in the Guide tab. Each step's words are cells (Language · Audience).

- **Owner:** The guide · **Status:** decided · **Block:** M4-M7 · **Was:** 3.3.8
- **Data:** `D.tour.guideSteps`, `D.tour.tours`, `D.tour.tourQ`, `D.tour.tourGuess`, `D.tour.tourWord`, `D.tour.tourFind`, `D.guide.ptJokes`, `D.guide.tePicks`, `D.guide.teBlock`
- **Parts, in order:** `m3` Guide script · `s7end:here` The tour's end here (Lab: `s7end`)
- **Unity:** GuideTour; StepWorldUse
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** the tour's rules (→ 7.2); the games' rules (→ 7.3, 6.2); lines no single place owns (→ 7.4); questions about several places (→ 3.1.6)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Its source | decided | `D.tour.tours` | `m3` | Written · From the card. |
| The steps (list) | decided | `D.tour.guideSteps` | `m3` | One foldout each: Does, its importance and audiences, Interests, Order, Says, mood, the line (Normal · Secret), Spots it names, After the gesture, Tell me more, its quiz question; the head shows the passive times (shortest · Quick · Normal · Deep), the place's level, its interests and its checks. |
| A step's gesture | decided | `D.tour.guideSteps` | `m3` | An Expression gesture: At the start · At the end · At a word (the word tapped in the line, one per version). |
| A step's Kind | decided | `D.tour.guideSteps` | `m3` | Normal · Request · Quiz: a Request's Asks the visitor to (Tap · Drag · Turn · Swipe), On, and the rung lines. |
| A step's Where and On the wall | decided | `D.tour.guideSteps` | `m3` | Where (passive: "On the wall · from its kind"); On the wall: From its block · None · a use · Scene · Today (where it stands, with Today's city's layer), at the start, at the end or at a word. |
| A step's Go to a time | decided | `D.tour.guideSteps` | `m3` | A Years stop picker, each step its own; the wall goes home at the next step and at the tour's end. |
| Questions | decided | `D.tour.tourQ` | `m3` | The place's one bank: quiz and Year questions, each its answers, hints and explanation. *Note: The tour's guess (`tourGuess`) joins the question record as kind Year (P11).* |
| Game words | decided | `D.tour.tourWord` | `m3` | Don't say it!'s word and span; Find it's point, step and name. |
| Jokes · remarks · Suggested questions | decided | `D.guide.ptJokes` | `m3` | About this place. |
| The tour's end here | decided | `D.guide.teBlock` | `s7end:here` | Its end block; its picks are the place's Linked places (3.3.1). |
| The tour's end's own questions | later · M4-M7 |  | `s7end:here` | For this place. |

### Tab 4 · Detail Card

> The design every card and page follows. A place's blocks and words are in Places › its POI › Card.

Setting up a card, in order: 4.3 Blocks (elements and their named styles, the block layouts made of them, then each block's own options, preview and page); 4.1 Card and 4.2 Sections (how the card opens and looks, and its chapters); 4.4 Motion and card effects and 4.6 Card Controls (movement and the parts around the content); then Places › 3.3.6 Card (a place's blocks and their pages' content). Opening any part shows it on the phone.

#### 4.1 · Card [D]

*how the sheet opens and looks, the next card's peek, the mini player*

The card's default-look picks (the sheet and top band) are design cells (Style · Mode).

- **Owner:** The card · **Status:** decided · **Block:** M4-M7
- **Data:** `D.card.cardCfg`, `container`, `navigation.layout`, `accordion_one_open`
- **Parts, in order:** `s1` Card
- **Unity:** Card Container; Navigation › Shape › Layout
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Sheet | decided | `D.card.cardCfg` | `s1` | Enable, opens at, half max, full, tap outside, the phone's Back. |
| Card layout | decided | `D.card.cardCfg` | `s1` | Scroll · Accordion, Open one at a time, top band, swipe strips. |
| Next card peek | decided | `D.card.cardCfg` | `s1` | At Peek a chip names the next place in the wall's order; a tap opens its card at Half. |
| Mini player | decided | `D.card.cardCfg` | `s1` | Its look, resume, keep audio. |
| Look | decided | `D.card.cardCfg` | `s1` | The sheet and top band picks. |
| Sound | later · M2 |  | `s1` | Which Cue (1.4) the card plays on each card event. |

#### 4.2 · Sections [D]

*the card's chapters, one per Navigation Bar item*

- **Owner:** The card · **Status:** decided · **Block:** M4-M7
- **Data:** `D.card.secCfg`, `D.card.sections`, `sections`, `navigation.bar.items`, `families`, `block_order`, `group_by`
- **Parts, in order:** `s2` Sections
- **Unity:** Sections; Navigation › Bar Groups, Block Order, Families
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| All sections | decided | `D.card.secCfg` | `s2` | Open or cards, glass light, rim light, block order, families and group by. |
| The section style | decided | `D.card.secCfg` | `s2` | Start and divider (picks of 4.4's card effects), motion (a pick of 4.4's motions), colour, intensity, tint depth, replay, vary: design cells (Style · Mode). |
| Each section (list) | decided | `D.card.sections` | `s2` | Name (every language), icon, colour, start, its tags and On the bar, its families. |
| Next Up | decided | `D.card.secCfg` | `s2` | The next section's link. |

#### 4.3 · Blocks [D]

*the element looks, the block layouts, each block kind and the guide's entries on a card*

A kind's option may be a design cell (Style · Mode) or a content cell (Audience: Knowledge Check's Try again for Fun).

- **Owner:** The card · **Status:** decided · **Block:** M4-M7
- **Data:** `D.card.blockDefs`, `D.blocks.styles`, `D.blocks.patterns`, `kinds`, `field_defaults`
- **Parts, in order:** `s3` Blocks · `n:guideon` The guide on a card (Lab: `s7hero`, `s7block`)
- **Unity:** Block Library (DetailCard.cs); BlockKindDefinition
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** media kinds' looks and defaults (→ 5.2); a place's blocks (→ 3.3.6); what the guide does when started (→ 7.2)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Element looks (list) | decided | `D.blocks.styles` | `s3` | Title, eyebrow, heading, lede, paragraph, callout, pull quote, list, map, timeline, swatch row, divider, spacer: with Aa and demo content; a picture element's own Frame and Width. |
| Block layouts (list) | decided | `D.blocks.patterns` | `s3` | Linked: a layout owns its rows' styles; a place only fills its content. |
| Each block kind (list) | decided | `D.card.blockDefs` | `s3` | Offered, default variant, its options and declared properties, default words (Aa), its preview, its full page, its demo; every option a row with its ▶. |
| In the world | decided | `D.card.blockDefs` | `s3` | Each kind's default stage and the allowed ones (Inline: Out of the wall, the default · In the balloon), with its ▶ on the wall. |
| Quick Facts › Its life line | decided | `D.card.blockDefs` | `s3` | Shown · Hidden. |
| Today Map › Show it on the wall | decided | `D.card.blockDefs` | `s3` | On · Off; the map reads its place's name and spot from 3.3.1 › Today; Directions hands off to Go see it. |
| Related › Points from | decided | `D.card.blockDefs` | `s3` | Linked (the place's Linked places) · Nearest. |
| Learn more | decided | `D.card.blockDefs` | `s3` | The kind `learn_more` (family Visit): Look (Rows · Chips) and its Label; it reads the place's Learn more; a card holding it keeps its foot's links out. |
| Was this useful? | decided | `D.card.blockDefs` | `s3` | The kind `feedback`: thumbs or stars under a block. *Note: Renamed from "Feedback" (P7); the key is unchanged.* |
| The guide on a card | decided | `D.guide.heroButton` | `n:guideon` | The Header's Start the guide and the Guide block. |
| Place in AR's default distance and height | later · M4-M7 |  | `s3` | A model's real size is its component's; a showing's scale its Media here. |

#### 4.4 · Motion and card effects [D]

*how parts move and shine: motions, interactions, card effects*

The default card-effect picks (the card's edge and its light) are design cells (Style · Mode): Playful's Doodle is Playful's cell.

- **Owner:** The card · **Status:** decided · **Block:** M4-M7
- **Data:** `D.blocks.motions`, `D.blocks.inter`, `D.blocks.effects`
- **Parts, in order:** `s4` Motion and card effects
- **Unity:** new (looks); the Animation window for imported motions
- **Unity tool:** Animation window (imported motions)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Card motions (list) | decided | `D.blocks.motions` | `s4` | Entrance, transition, with the scroll, emphasis, imported, by itself. |
| Interactions (list) | decided | `D.blocks.inter` | `s4` | How parts answer a touch. |
| Card effects (list) | decided | `D.blocks.effects` | `s4` | Edges, line dividers, light (fade, tone, living glass, rim light), moving (reveal, drift); the card's arrival and the dim behind it. |
| Look assets | decided |  | `s4` | Imported animation files, edge strips, divider pictures. |
| The default card-effect picks | decided | `D.blocks.effects` | `s4` | The card's edge and its light. |

#### 4.5 · Templates [D]

*the card starters a place applies (copied)*

Copied, never linked; each shows Picked in.

- **Owner:** The card · **Status:** decided · **Block:** M4-M7
- **Data:** `block_templates`
- **Parts, in order:** `tpl:starters` Card starters · `tpl:blocks` Block templates (new; Unity-only) · `tpl:pages` Page templates (new; later)
- **Unity:** BlockTemplates.cs, CardStarters.cs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Card starters (list) | decided | `D.card.starters` | `tpl:starters` | Copied onto a place's card, then its own. |
| Block templates | Unity-only · M4-M7 | `block_templates` | `tpl:blocks` | Unity has them (drawn inside the Block Library). |
| Page templates | later · after the pilot |  | `tpl:pages` | For experience pages. |

#### 4.6 · Card Controls [D]

*the parts around the content: bar, top bar, page chrome, locate button*

Each card-only part as one foldout: options, declared properties, Aa, demo.

- **Owner:** The card · **Status:** decided · **Block:** M4-M7
- **Data:** `D.card.ctl`, `D.card.states`, `navigation`, `CardComponentSettings`, `strings`
- **Parts, in order:** `s5` Card Controls
- **Unity:** Navigation Bar, Locate Button, Card Components; Card Texts dissolves into each part's Aa
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Navigation bar · Section pager · Open Row · Expand Row | decided | `D.card.ctl` | `s5` | Expand Row shows 4.1's Open one at a time. |
| Back · Breadcrumb · Top bar · Page chrome | decided | `D.card.ctl` | `s5` | Page chrome's Section dot; Hide on page chips by default. |
| Locate button · Sticky action | decided | `D.card.ctl` | `s5` | Locate's Style is a closed option. |
| Glossary popup · Term page · Contents sheet | decided | `D.card.ctl` | `s5` | Their words and look (a term's content is 8.2's). |
| Placed model chip · jump motion · Page foot · section opener · block frame | decided | `D.card.ctl` | `s5` | One part each. |
| Loading and states | decided | `D.card.states` | `s5` | The soon state and its page text, the mascot and AR scan states (the skeleton, tiles and spinner are 1.2's). |
| Hints [V] | decided | `D.card.hints` | `s5` | The guidance as the card shows it (a view). |
| Picture viewer · Video player | decided | `D.card.ctl` | `s5` | Their words and Shown (their look values are 5.2's). |

#### 4.7 · See it as [D]

*the lens settings: the interests a visitor picks on the card*

The lens settings; the list is 8.2's kind Interest; the chips offer only the interests the card's blocks carry.

- **Owner:** The card · **Status:** decided · **Block:** M4-M7
- **Data:** `D.card.lensCfg`
- **Parts, in order:** `s8` See it as · `s8topics` The wall's interests
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Keeps the lens settings only (P6).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Lenses | decided | `D.card.lensCfg` | `s8` | On · Off, the minimum interests, on the story page too, shown from. |
| The wall's interests → 8.2 | decided |  | `s8topics` | Passive: read from 8.2 (kind Interest). |

#### 4.8 · Test [R] LAB

*Editor tools, never in the app: the demo card*

Editor tools, never in the app.

- **Owner:** Lab only (never built in Unity) · **Status:** decided · **Block:** none · **Was:** 4.0
- **Data:** `LAB.test`, `LAB.rowDemo`
- **Parts, in order:** `s0` Test (LAB)
- **Unity:** Card Container › Test (DetailCard.cs) and each section's Test
- **Test:** the Lab's own (never in Unity)
- **Note (for the developer):** Last in the tab (P23). Unity: Show demo card, Demo point and stop, Reset saved card state, Open Gallery (DEV), and each section's Test.

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The demo card **LAB** | decided | `LAB.test` | `s0` | Tile on every card, Demo components. |
| Saved answers · Forget **LAB** | decided | `LAB.test` | `s0` | The visitor's saved card state. |

### Tab 5 · Library

> All the wall's media, one record each, the media looks, and the packs, credits and authoring rules. A record is edited here; its uses name it.

Help, not a section: the Kinds and cues reference (what each kind can be and do) opens from every Add… menu.

#### 5.1 · All media [I]

*every record, the one home of each, with its audits*

- **Owner:** Services · **Status:** decided · **Block:** M2
- **Data:** `D.media`
- **Parts, in order:** `ml:all` All media · `mk:queue` Review queue
- **Unity:** MediaRecord, MediaLibrary; the Media Library window
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Each record (list) | decided | `D.media` | `ml:all` | Source, licence, Credit (every language), Caption, AI record (derived), evidence and certainty (How we know), LODs, still, disclosure label (a fixed rule), review state, pack tier, a picture's focus point, Made by, Input rights, On the wall, Code twin. |
| Depicts | decided | `D.media` | `ml:all` | The year or span the picture shows (proposed from its caption, name or credit); nothing depicting before 1800 is labelled Today. |
| Its role | decided | `D.media` | `ml:all` | Including A story's panel (labelled "Drawn for you by the app · AI"). |
| Used in N places (read only) | decided |  | `ml:all` | A Go to each use. |
| Review queue | decided | `D.media` | `mk:queue` | Takes on the wall beside the code twin, check chips, Approve; the label derived on approval. |
| Group by home · chips · search | later · after the pilot |  | `ml:all` | Type, review, Unused, AI-made, licence. |
| Bulk review and licence | later · after the pilot |  | `ml:all` | Many records at once. |

#### 5.2 · Media looks [D]

*each media kind's named looks, In a card and On the wall*

Values inside a look never vary by any option; a style changes the default-look picks (design cells). Each look has its Calm, Reduced, still, cost and cue.

- **Owner:** Services · **Status:** decided · **Block:** M2
- **Data:** `D.effects.looks`, `D.effects.picks`, `D.blocks.styles`
- **Parts, in order:** `lk:looks` Looks by kind · `eg:Media` Media elements · `eg:Interactive` Interactive elements · `s5viewer` Picture viewer
- **Unity:** EffectDefinition, EffectLibrary; MapLayerView; CarouselElement
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Looks by kind (list) | decided | `D.effects.looks` | `lk:looks` | Wall effects (the Wall Life looks, portals, art styles), a model's look on the wall, 3D on the wall. |
| Time of day looks | decided | `D.effects.looks` | `lk:looks` | Dawn, Dusk, Night, each in place: Grade (Lighter · Darker), Its tint (read only), Strength, Its floor (read only), the windows' glows, Mist on the river, Stars, Its painted part (read only); used by the Day axis's stops. |
| Map layer looks | decided | `D.effects.looks` | `lk:looks` | Today's streets, today's shore, the spots, the city 3D, the grid, An old plan, draped (opacity, a fade); the casing, the glow's strength, the water band. |
| Chalk lines | decided | `D.effects.looks` | `lk:looks` | Off · On inside a look; Playful's map uses pick the chalk looks (a Style option), never an audience value. *Note: Was Off · For Fun · Always (P22, editor.md §8 #9: a look value never varies by audience).* |
| The presentation | decided | `D.blocks.styles` | `eg:Media` | Shown controls, defaults, gallery layouts, the viewer's and player's options, captions on, the counter (Progress dots with "2 of 4"). |
| Carousel › Order | decided | `D.blocks.styles` | `eg:Media` | As listed (the default) · By date (the order of what each depicts, a band of years under them). |
| Interactive elements | decided | `D.blocks.styles` | `eg:Interactive` | Their looks. |
| Picture viewer | decided | `D.card.ctl` | `s5viewer` | Its look values. |
| The video player's options | later · M2 |  | `eg:Media` | Its look values. |
| The wall reveal's looks · the sound of the place's look | later · M2 |  | `lk:looks` | Two look families. |
| Each media kind's default look pick | later · M2 |  | `lk:looks` | In a card and On the wall: design cells (Style · Mode). |

#### 5.3 · Framework stock [R]

*the framework's stock media, read only*

Unity has it (CardDefaultMedia); the Lab only planned it.

- **Owner:** Services · **Status:** Unity-only · **Block:** M2
- **Data:** `CardMediaLibrary`
- **Parts, in order:** `lib:stock` Framework stock (new; Unity-only)
- **Unity:** CardDefaultMedia.cs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The framework's stock media | Unity-only · M2 | `CardMediaLibrary` | `lib:stock` | Read only. |

#### 5.4 · Wall Kits [R]

*sets of looks and uses copied onto a wall*

- **Owner:** Services · **Status:** later · **Block:** after the pilot
- **Parts, in order:** `lib:kits` Wall Kits (new; later)
- **Unity:** WallKit
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The framework's kits | later · after the pilot |  | `lib:kits` | Read only. |
| The wall's own kits | later · after the pilot |  | `lib:kits` | Copied, never linked. |

#### 5.5 · Packs [R]

*what each pack holds and the pack meter*

- **Owner:** Services · **Status:** decided · **Block:** M2
- **Parts, in order:** `ml:packs` Packs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The packs (list) | decided |  | `ml:packs` | Essential, Showcase…: what each holds (by each asset's pack tier) and its size. |
| What is offered before the visit | later · M2 |  | `ml:packs` | On the museum's Wi-Fi. |

#### 5.6 · Labels, credits and partners [R]

*the label rules, the partners, the credits page*

The rule is fixed today: a reconstruction's label, the AI mark.

- **Owner:** Services · **Status:** later · **Block:** after the pilot
- **Parts, in order:** `lib:credits` Labels, credits and partners (new; later)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The label rules | later · after the pilot |  | `lib:credits` | When the Reconstruction label and the AI disclosure show. |
| The partners | later · after the pilot |  | `lib:credits` | Name, logo, reuse terms. |
| The credits page's contents | later · after the pilot |  | `lib:credits` | Computed from the records and the partners. |

#### 5.7 · Authoring [R]

*generation jobs, providers, caps and spend*

Providers, caps and spend are account-wide. Keys are never in the Editor.

- **Owner:** Services · **Status:** decided · **Block:** after the pilot
- **Parts, in order:** `mk:providers` Providers (DEV) · `mk:kinds` Each kind · `mk:caps` Caps and spend (DEV) · `mk:style` The style guide · `mk:templates` Prompt templates · `mk:jobs` Jobs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Providers **DEV** | decided |  | `mk:providers` | Key found yes or no (never the key), prices with their date. |
| Each kind | decided |  | `mk:kinds` | What can be made, including the Story panel (the tile comic, its prompt template). |
| Caps and spend **DEV** | decided |  | `mk:caps` | "Paid jobs ask first", a monthly cap per provider, the spend meter. |
| The style guide | decided |  | `mk:style` | The wall's palette, negatives, motion rules. |
| Prompt templates | decided |  | `mk:templates` | Per kind. |
| Jobs | decided |  | `mk:jobs` | The queue: each job card. |
| The assistant's jobs and guardrails | later · after the pilot |  | `mk:jobs` | What the assistant may make. |

### Tab 6 · Experiences

> Routes, games, moments and stories across places, in an order or with a goal. The places themselves are in Places.

6.0 holds the defaults every route, game or story starts with; an item sets its own value where it declares one.

#### 6.0 · Shared rules [R]

*the defaults every route, game and story starts with, and the suggestions*

The defaults every route, game and story starts with.

- **Owner:** Routes, search and suggestions · **Status:** decided · **Block:** M4-M7
- **Data:** `D.wall.routeRules`, `D.wall.gameRules`, `D.wall.suggest`, `D.wall.storyRules`
- **Parts, in order:** `exp:shared` Routes · `exp:gamerules` Games · `exp:suggest` Suggestions · `exp:storyrules` Stories
- **Unity:** RouteRules, CrowdRule, AmbientPivotRule, SnapRule, FamilyRoles, StoryShelf, StoryWeave
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Azu's offers moved to 7.4 (P9) and Shared play to 1.8 (P8).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| **Routes** | decided | `D.wall.routeRules` | `exp:shared` | At each stop, by depth (Go on by itself · Ask · Choices); When a stop is blocked (Another first · On the picture · Wait); The line (Along the foot · On the path zone · Off); The ambient offer (On · Off, Look for 6-30 s). |
| › The visitor's time (read only) | decided |  | `exp:shared` | Passive: the visitor sets the time and may take places out; past their time the guide says it once a place. |
| Games | decided | `D.wall.gameRules` | `exp:gamerules` | The hunt (found by, the hints' pace, the reward); Put it back (pieces and snap, comfort); With a family (Roles · Off); the rally's answer rule, scoring and route rhythm; the sort's tries and cards; code declarations passive. |
| › Search during a game (read only) | decided |  | `exp:gamerules` | Passive: it hides the answers and offers a hint. |
| Suggestions | decided | `D.wall.suggest` | `exp:suggest` | On · Off, Learn from this visit; the ranker's and the gates' declarations and the moments (passive); their words (Aa). |
| Stories | decided | `D.wall.storyRules` | `exp:storyrules` | The reel's limits, The thread (On · Off), The thread now, The end's pace and The story offer (passive). |

#### 6.1 · Routes [I]

*routes across places: who leads, stops, the plan per depth*

The items are the routes, the automatic "A tour of the wall" first; the visitor's own route is a read-only item after them.

- **Owner:** Routes, search and suggestions · **Status:** decided · **Block:** M4-M7 · **A list:** Routes (route, routes)
- **Data:** `D.wall.routes`
- **Parts, in order:** `exp:route` A route
- **Unity:** WallRoute, RouteStop, RouteRunner, WallRouteBuilder, VisitPlanner, RouteStory, RouteStack, TopicRouteRule
- **Unity tool:** Splines (the route line)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Who leads | decided | `D.wall.routes` | `exp:route` | Azu · You, in order · You, open. |
| Type · Made from · Order | decided | `D.wall.routes` | `exp:route` | List · Story; Made from the places; Order (passive, from Type and Who leads). |
| Each stop | decided | `D.wall.routes` | `exp:route` | Its Role (— · Opens · Finale · Opens and ends); its seconds and blocks per level (passive). |
| Plays at · From here (read only) | decided |  | `exp:route` | Passive: the three depths' real times, the fitted plan, From here at the preview's position. |
| The route's words · Try · Try from here | decided | `D.wall.routes` | `exp:route` | Start, arrival, links by direction, end, Next along the wall, Explore's line. |
| Interests · Icon | decided | `D.wall.routes` | `exp:route` | Its interests (8.2) and its icon (a design cell by Style). *Note: Was Topics (P6).* |
| A story route | decided | `D.wall.routes` | `exp:route` | Its story (a picker into 6.4), Its stops (passive, from the story's Link beats), Plays at; Try ▶. |
| The interest routes | decided |  | `exp:route` | "Automatic · interest" (an interest with at least 3 places with a card): Made from, Shown, Plays at, Hide · Make it mine. *Note: The Lab says "topic routes" (P6).* |
| The welcome (read only) | decided |  | `exp:route` | Passive: what the wall's welcome would offer now to the scope bar's visitor. |
| Your own route [V] | decided | `P.myList` | `exp:route` | A read-only item: Made from (My list), Its rules, Who leads, Make it mine; Make it a route (one Undo step). |
| Written routes from scratch | later · M4-M7 |  | `exp:route` | Add a route, its stops picked. |
| Its stops' own lines and a page of blocks | later · M4-M7 |  | `exp:route` | Per stop. |
| Its Media | later · after the pilot |  | `exp:route` | `media/routes/<route>/`. |
| Routes that cross walls | later · after the pilot |  | `exp:route` | Stored in app.json. |

#### 6.2 · Games [I]

*the wall's games, the medals and the month's challenge*

One list of several kinds; each game's switch is its Shown. Guess the year is one game with two modes.

- **Owner:** Play · **Status:** decided · **Block:** M9+ · **A list:** Games (game, games)
- **Data:** `D.wall.games`, `D.wall.medals`, `D.wall.challenge`
- **Parts, in order:** `exp:game` A game · `exp:challenge` The month's challenge
- **Unity:** WallGame, WallHunt, FindRule, WallPuzzle, PuzzlePlan, WallQuest, QuestClue, QuizRally, SortPlan, YearScoreRule, GuessYearView, MedalRule
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** P11, editor.md §8 #5.
- **Never owns:** questions (→ 3.3.7 one place, 3.1.6 several); hunt zones (→ 3.2); the tour's pacing (→ 7.3); the defaults of a kind (→ 6.0); the Album screen (→ 1.3)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Find it on the wall | decided | `D.wall.games` | `exp:game` | The automatic hunt (from the finds): Order, Quick plays, each find in place (Shows as crop · riddle, the crop, its riddle, When found, Where → 3.2, For the grown-up), the reward (passive), Shown, Try. |
| Put the tiles back | decided | `D.wall.games` | `exp:game` | Kind, Its section, its pieces in place as the scope bar's audience plays them, Shown, Try. |
| Azu's lost tiles | decided | `D.wall.games` | `exp:game` | Kind, Its opening, Lost things, its clues in order (The find, The clue, The story, For the grown-up), Its ending, The reward (passive), Shown, Try. |
| Quiz rally | decided | `D.wall.games` | `exp:game` | Its questions read in place, Its places (Asked · Left out), How many per depth, Scoring (6.0), Along a route (Off · A question at each stop · One finale) with Ask in the tour (On · Off), Shown, Try. |
| Timeline sort | decided | `D.wall.games` | `exp:game` | Automatic · from the timelines; each card in place; On a route; Tries (6.0); Shown; Try. |
| Guess the year | decided | `D.wall.games` | `exp:game` | Made from (3.1.6's and 3.3.7's Year questions), Scoring (passive: within 5 years right, within 25 close), Modes: On the wall (three a round) · On the tour (before a step: the tour's guess), Shown, Try. *Note: One game with two modes (P11); the tour's guess was 7.3's own game.* |
| Which came first? | decided | `D.wall.games` | `exp:game` | Made from (passive: the Built years), Shown (Fun only · Never), Try. |
| Medals | decided | `D.wall.medals` | `exp:game` | An accordion in place: name, icon, Counts, Facet, Value, How many, the locked hint, + Add, the passive checks; a medal's art is code. |
| The month's challenge | decided | `D.wall.challenge` | `exp:challenge` | On · Off, its words, its goal and how many, From, To, its prize, Today's code at the desk, Try. |
| Expert's quest | later · M9+ |  | `exp:game` | "The merchant's lost letter" (optional). |
| Written hunts | later · M9+ |  | `exp:game` | Beside the automatic one; places as finds. |
| Each game's page and icon | later · M9+ |  | `exp:game` | Its page of blocks. |
| Its Media | later · after the pilot |  | `exp:game` | `media/games/<game>/`. |

#### 6.3 · Moments [I]

*shows and journeys: named orders of existing Media here*

Acts and a scene's parts are read by reference, never copied. A journey's stops are picked from 3.1.4.

- **Owner:** Stories and moments · **Status:** decided · **Block:** M4-M7 · **A list:** Moments (moment, moments)
- **Data:** `D.wall.moments`
- **Parts, in order:** `exp:moment` A moment
- **Unity:** WallMomentDefinition (Show, Journey), its TimeState track
- **Unity tool:** Timeline
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| **A show** | decided | `D.wall.moments` | `exp:moment` | Its Media here in order. |
| › How to watch | decided | `D.wall.moments` | `exp:moment` | Asked once a visit: On your phone, like a film · On the wall · Not now; On the phone (the whole wall, then the glide to each part); On the wall (the aim target and its edge arrow). |
| › The good spot · The tour's end → 3.1.3 | decided |  | `exp:moment` | The move-back guide's share of the wall in view; the tour ends by 3.1.3's A spot to watch the show. |
| › Along | decided | `D.wall.moments` | `exp:moment` | Its own time · The day; along the day: each Day stop's share (Normal and Deep; Quick: Not reached), a part's At (hour), a still's hour. |
| A journey | decided | `D.wall.moments` | `exp:moment` | Its scene (a link), its stops (each an act or a stop from 3.1.4, its seconds per depth, its line; Remove this stop; + Add a stop, the next stop of its axis or zoom), How to watch, Its end (passive: the quiet, then The rebuilding line), Its hook, Who and when (passive). |
| The morning of 1 November | decided | `D.wall.moments` | `exp:moment` | The journey over the earthquake zoom's hours. |
| A day in 1700 | later · M4-M7 | `D.wall.moments` | `exp:moment` | A show along The day (its Along data only so far). |
| How one starts: a date | later · M4-M7 |  | `exp:moment` | A moment that starts on its date. |

#### 6.4 · Stories [I]

*stories across places, and every card's story: kind, hook, beats, end*

One Story record on beats (When + Where + What), read by one function. The first row lists every card's story, read only.

- **Owner:** Stories and moments · **Status:** decided · **Block:** M4-M7 · **A list:** Stories (story, stories)
- **Data:** `D.wall.stories`
- **Parts, in order:** `exp:story` A story
- **Unity:** StoryDefinition, StoryBeat, StoryRule, StoryRunner, HonestyLabelView
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** a one-place story (→ 3.3.6 its Story block); the story words (→ 7.2 Stories); an act's media (→ 3.1.5, 6.3)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Automatic · from the cards [V] | decided |  | `exp:story` | Read only, each with Edit in its card ›. |
| Each story (list) | decided | `D.wall.stories` | `exp:story` | Its name, Kind (History · Legend · Curiosity · Imagined), How sure, Hook, Teller, Look up; tease, gist, callback; passive Plays in, Reached from, Ready; Try ▶ (On the wall · Like a film). |
| The end | decided | `D.wall.stories` | `exp:story` | Myth or fact (Its claim, Its verdict, The verdict's words), Tell it back (Fun), For the grown-up; a question shows The rally (passive). |
| The beats (list) | decided | `D.wall.stories` | `exp:story` | Each: its line, When, Frame, On the wall, Disputed, Find and its length (From Normal), Media with Make a panel, Link, Choice (at most one a story), Its pick, Its join. |
| A beat's place and order | decided | `D.wall.stories` | `exp:story` | Its place (a picker; a new place clears the old part); Move earlier · Move later · Remove this beat (the dilemma moves as one); + Add a beat at the story's end; one Undo step each. |
| A panel's caption | later · M4-M7 |  | `exp:story` | Fun's speech bubbles, Expert's dates. |

### Tab 7 · Guide

> The mascot and everything it says or does on its own. What it says about one place is in Places › that POI › Guide script.

Any value keyed by a place is not the Guide's: it lives in Places › the POI › Guide script, shown here read only with Edit ›.

#### 7.0 · Media [I]

*the guide's music tracks and voice files, each with its record*

Their records are Library › 5.1's today.

- **Owner:** The guide · **Status:** later · **Block:** after the pilot
- **Data:** `media/guide/`
- **Parts, in order:** `gd:media` Media (new; later)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Music tracks and voice recordings | later · after the pilot |  | `gd:media` | Each with its record. |
| Add (button) | later · after the pilot |  | `gd:media` | A new track or recording. |
| Lines that play media [V] | later · after the pilot |  | `gd:media` | A view: which guide lines start media (edited on their target). |

#### 7.1 · The mascot [D]

*who it is, its look, voice, speech on screen, manner, gestures and how it asks the visitor*

The mascot's character and liveliness vary by Audience (cells); its default look pick by Style.

- **Owner:** The guide · **Status:** decided · **Block:** M4-M7
- **Data:** `D.guide`
- **Unity:** GuideConfig, GuideVoiceSettings
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Split into numbered sections (P19).

##### 7.1.1 · Who and look [D]

*who it is, its character, its 3D model and props*

- **Owner:** The guide · **Status:** decided · **Block:** M4-M7
- **Data:** `D.guide.azuModel`
- **Parts, in order:** `s7mascot` The mascot's words · `s7who` Who · `gt:look` Look (Lab: `gt:look`, `set:guide.mascot`) · `gt:tools` Model tools (LAB)
- **Unity:** MascotProp (on the head bone)
- **Unity tool:** Prefab Mode (the model and its props)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Who | decided | `D.guide` | `s7who` | Its name and who it is. |
| Character | decided | `D.guide.azuModel` | `gt:look` | The character per audience (a cell by Audience): its 3D model, its still picture, preview; Visitor may change it. |
| Model | decided | `D.guide` | `gt:look` | The 3D model. |
| Props | decided | `D.guide.props` | `gt:look` | A look-asset list (the powdered wig, the captain's hat): each with Worn by (its cameo beats) and Try ▶. |
| Model tools **LAB** | decided | `LAB` | `gt:tools` | The model's clips, Import…, a model from a picture. |
| The mascot's words (Aa) | decided | `D.words.tx` | `s7mascot` | Aa. |
| Seasonal looks | later · M4-M7 |  | `gt:look` | And when they apply. |
| Its portrait in the action bar · the Mascot peek | later · M4-M7 |  | `gt:look` | The mascot on any screen. |

##### 7.1.2 · Voice and guide [D]

*its voice and who may hear which, its speed, the answers, the music under it*

- **Owner:** The guide · **Status:** decided · **Block:** M4-M7
- **Data:** `D.guide.voice`
- **Parts, in order:** `gt:voice` Voice and guide (Lab: `gt:voice`, `s7vg`, `s7voice`, `set:guide.voice`, `set:guide.speed`, `set:guide.music`)
- **Unity:** GuideVoiceService, GuideVoiceSettings
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The voice | decided | `D.guide.voice` | `gt:voice` | The voice set (Visitor may change it), Offered to visitors, Coverage, Speaking now. |
| Speeds · Speed | decided | `D.guide.voice` | `gt:voice` | The offered speeds and the default (Visitor may change it). |
| A line with no recording | decided | `D.guide.voice` | `gt:voice` | What plays when a line has no render. |
| The cameo voice (read only) | decided |  | `gt:voice` | Passive: a man's cameo is the set's voice lowered (pitch −10 %, rate −8 %); a woman's is the set's other voice. |
| Spoken answer · Voice of the answers | decided | `D.guide.voice` | `gt:voice` | How Ask's answers sound. |
| ElevenLabs model **DEV** | decided | `D.guide.voice` | `gt:voice` | The render engine's model. |
| Voice in this browser **LAB** | decided | `LAB` | `gt:voice` | The browser's own voice. |
| Music | decided | `D.guide` | `gt:voice` | Music bed (Visitor may change it), Music volume, Under the voice, Track (a pick from 7.0; its credit is the file's record), Playing now. |

##### 7.1.3 · Speech on screen and captions [D]

*how its words show while it speaks, and the captions*

- **Owner:** The guide · **Status:** decided · **Block:** M4-M7
- **Data:** `D.guide`
- **Parts, in order:** `gt:speech` Speech on screen · `s7cap` Captions (Lab: `s7cap`, `set:guide.captions`)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Highlight what is read | decided | `D.guide` | `gt:speech` | Highlight style, Trail, Glide. |
| Where the words show | decided | `D.guide` | `gt:speech` | Words during a tour (In the balloon, the default; at text L and in the card the teleprompter), Its height, A tip's bubble. |
| The panels | decided | `D.guide` | `gt:speech` | The Mini, the open panel and the teleprompter; the panels in dark mode; Try. |
| Captions | decided | `D.guide` | `s7cap` | On (Visitor may change it) and their look. |
| Ask when the sound is off | decided | `D.guide` | `s7cap` | On · Off: the in-tour ask. |

##### 7.1.4 · Manner and moments [D]

*how big, how lively, how it speaks and moves; its introduction and its walk*

- **Owner:** The guide · **Status:** decided · **Block:** M4-M7
- **Data:** `D.guide`
- **Parts, in order:** `gt:manner` Manner · `gt:moments` The mascot's moments
- **Unity:** AzuDirector
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Size · Liveliness · Mouth · How it moves · Moods | decided | `D.guide` | `gt:manner` | Liveliness is a cell by Audience. |
| Where the mascot waits while the words scroll | decided | `D.guide` | `gt:manner` | Beside the words (the default) · By the ✦. |
| Tap on the mascot · Try | decided | `D.guide` | `gt:manner` | What a tap does. |
| Introduction · Walks to the wall · Try | decided | `D.guide` | `gt:moments` | When it introduces itself, and its walk to the wall. |

##### 7.1.5 · Gestures [D]

*the gesture library: placement, expression, attention, idle*

- **Owner:** The guide · **Status:** decided · **Block:** M4-M7
- **Data:** `D.guide.gestures`, `D.guide.gestureGain`, `D.guide.gestureGrow`, `D.guide.idleOn`
- **Parts, in order:** `gt:gestures` Gestures
- **Unity:** AzuGesture, GestureLibrary, AzuDirector
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Each gesture (list) | decided | `D.guide.gestures` | `gt:gestures` | One foldout each, in place: what it does, its last decision, its knobs, Under Calm, Under Reduce Motion, its budget, Asked by; a mark when it does not play now and why. |
| Its Unity key **DEV** | decided | `D.guide.gestures` | `gt:gestures` | Per gesture. |
| While an Expression gesture plays: grows to | decided | `D.guide.gestureGrow` | `gt:gestures` | 1.25, under Calm 1.1, never under Reduce Motion. |
| The liveliness' gain | decided | `D.guide.gestureGain` | `gt:gestures` | Size and how often. |
| Idle variety | decided | `D.guide.idleOn` | `gt:gestures` | On · Off per audience (Fun only). |

##### 7.1.6 · Asking the visitor [D]

*the insistence ladder, one per audience*

- **Owner:** The guide · **Status:** decided · **Block:** M4-M7
- **Data:** `D.guide.ladder`
- **Parts, in order:** `gt:ladder` Asking the visitor
- **Unity:** AzuLadder, RequestRunner
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Stops at | decided | `D.guide.ladder` | `gt:ladder` | A cell by Audience. |
| Each rung (list) | decided | `D.guide.ladder` | `gt:ladder` | Remind, Come closer, Knock, I'll show you: its time, What happens ▶, Its line here ▶, Try, its own words. |

#### 7.2 · The tour [D]

*the story told: from the card, focus, the panel, the ways in, in the world and its end*

- **Owner:** The guide · **Status:** decided · **Block:** M4-M7
- **Data:** `D.guide`, `D.tour.tours`, `D.app.effectPolicy.tour`
- **Parts, in order:** `gt1:rules` The tour's fixed rules (Lab: `gt1`) · `s7auto` Tour from the card · `s7more` Tell me more · `s7focus` Focus · `s7move` The tour's movement · `s7dock` Guide panel · `gt:ways` Ways in (Lab: `gt:ways`, `s7gbtn`, `s7hero`, `s7resume`) · `gt:world` In the world · `s7end` The tour's end · `gt:stories` Stories
- **Unity:** GuideConfig, WorldTourController, TourStageResolver
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** a place's script and end picks (→ 3.3.7); captions and music (→ 7.1.2, 7.1.3); the Header's Start and the Guide block (→ 4.3); What next? (→ 1.3); a quiz's wait (→ 7.3)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Fixed rules (read only) | decided |  | `gt1:rules` | Passive: the tour's rules. |
| Tour from the card | decided | `D.guide` | `s7auto` | With AI, words a step, teaser words, the mascot's intro lines per block kind. |
| Tell me more | decided | `D.guide` | `s7more` | A block's deeper parts, told by importance. |
| Focus · the spotlight, the demo hand and the beat card | decided | `D.guide` | `s7focus` | How the told place is shown. |
| The tour's movement | decided | `D.guide` | `s7move` | How the guide moves between stops. |
| Guide panel | decided | `D.guide` | `s7dock` | Look, words, voice moving, speed button, starts at, controls at Mini, the talk button, sounds, suggested questions shown; Tour controls' words (Aa). |
| Ways in | decided | `D.guide` | `gt:ways` | The Guide button (icon, side, label folds), the ✦ menu and its entries (Things to try, How to use the card, What next?, Today's city), Start the guide glows, Continue the tour; the ✦ menu at Half shows the card's own items only (a fixed rule). |
| In the world | decided | `D.guide` | `gt:world` | Where the tour plays (On the wall, the default with the camera · In the card) and the balloon's size per stage. |
| During a tour: the rest of the wall | decided | `D.app.effectPolicy.tour` | `gt:world` | Dimmed (the default: the told place in the spotlight) · As is. *Note: Moved from 1.5 Policy (P12); its data key stays.* |
| Where to stand → 3.1.3 | decided |  | `gt:world` | Passive: as a tour starts on the wall, the pill names the safe standing spot whose reach holds the place (3.1.3), once a spot a visit. |
| The tour's end | decided | `D.guide` | `s7end` | The end line and the scroll to the showcase; its rules and templates' words. |
| What next? → 1.3 | decided |  | `s7end` | Reference to 1.3 › What next?, where its sections live. *Note: P10.* |
| Stories (Aa) | decided | `D.words.tx` | `gt:stories` | The story words: the kinds, People say, Look up, Another story here, the offer (Aa). |

#### 7.3 · Games on the tour [D]

*the tour's pacing of its games: the quiz, Don't say it!, Find it on the wall, the breather*

The tour's pacing of its games. Guess the year is 6.2's game with an On the tour mode; the quiz rally's Along a route is 6.2's. These rows vary by Audience, and At most a tour by Depth (cells).

- **Owner:** The guide · **Status:** decided · **Block:** M4-M7
- **Data:** `D.guidance`
- **Parts, in order:** `gd:g:ontour` Games on the tour · `s7coach` A quiz's wait (was on 7.2)
- **Unity:** GuidanceCatalog (group ontour)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Keeps the tour's pacing only (P11).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| On · one beat per · At most a tour | decided | `D.guidance.kinds` | `gd:g:ontour` | At most a tour is a cell by Depth (Quick 2, Normal 3, Deep 5); its Shown (the tags). |
| The games' Liveliness | decided | `D.guidance.kinds` | `gd:g:ontour` | As the mascot · Calm: which games play (not the mascot's liveliness). |
| The quiz | decided | `D.guidance.kinds` | `gd:g:ontour` | The tour's finale, from the place's questions (3.3.7). |
| Guess the year on the tour → 6.2 | decided |  | `gd:g:ontour` | Reference to 6.2 › Guess the year's On the tour mode. |
| Don't say it! · Find it on the wall · the breather | decided | `D.guidance.kinds` | `gd:g:ontour` | Each game's rules and its Shown (Don't say it!'s tap window and false taps; Find it's give up and hint after). |
| Asking during a game | decided | `D.guidance.kinds` | `gd:g:ontour` | What the guide may ask while a game runs. |
| A quiz's wait | decided | `D.guide` | `s7coach` | Quiz hint, Insists, Waits and its words. *Note: Moved from 7.2 (P12).* |

#### 7.4 · The mascot speaks up [D]

*tips, remarks, play and walkthroughs, Azu's offers; the first pages by a link*

How often the mascot speaks unprompted: Talkativeness and Azu's offers sit together.

- **Owner:** The guide · **Status:** decided · **Block:** M4-M7
- **Data:** `D.guidance`, `D.wall.offers`
- **Parts, in order:** `gt4` Guidance · `exp:offers` Azu's offers (was on 6.0)
- **Unity:** GuidanceCatalog asset
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** One home (P9).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Talkativeness | decided | `D.guidance.pace` | `gt4` | The pace (a tip at most every N s) and the ratio (each kind's weight at the start and at the end of the visit): cells by Audience × Depth. |
| Overall | decided | `D.guidance` | `gt4` | Remember across visits, Show less, the cue room, freshness, the learning. |
| The groups and their items (list) | decided | `D.guidance.items` | `gt4` | Each item with its words (content cells), its Shown (in Only if) and its gesture (in Show, with its mark). |
| Azu the mascot | decided | `D.guidance` | `gt4` | Whether the mascot joins the coach mark and the tips (a cell by Audience). |
| What's in view · Fun · sequences | decided | `D.guidance` | `gt4` | The one What's in view switch; joke picks and seasonal lines; How to use the card. |
| Lines no single place owns · the suggested next place | decided | `D.guidance` | `gt4` | Wall-wide or zone remarks; the mascot's suggestion (What next? opens it). |
| Azu's offers | decided | `D.wall.offers` | `exp:offers` | How often (Rarely · Sometimes · Off) for every unprompted offer (the ambient offer's moment, a look suggestion, the in-tour asks); the asks with their moments (passive); their words (Aa). |
| First pages → 1.3 | decided | `D.guidance.kinds` | `gt4` | Reference to 1.3 › Onboarding (Edit in App ›). |
| The coach mark | later · M4-M7 |  | `gt4` | The coach mark's look and moments. |

#### 7.5 · Ask the mascot [D]

*the visitor's questions: what the visitor sees, what the mascot reads, the engine*

For the pilot, Ask runs with real AI on the developer's own device: the key is pasted once in a development-build-only field and kept in the device's secure storage; never in the build or in git.

- **Owner:** The guide · **Status:** decided · **Block:** M4-M7
- **Data:** `D.agent`
- **Parts, in order:** `s7ask` What the visitor sees (Lab: `gt3`, `s7ask`) · `s7cam` Ask about the view · `gt:know` Knowledge · `s7agent` The engine (DEV)
- **Unity:** GuideConfig (Ask); Runtime/AI (Ask, agent tools)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| What the visitor sees | decided | `D.agent` | `s7ask` | Answers from, link cards, the trace under each answer, the answers' voice; the panel's and the answers' words (Aa). |
| Ask about the view | decided | `D.agent` | `s7cam` | Shows What's in view's state (Edit › to 7.4); the Make me a route chip. |
| Knowledge | decided | `D.agent` | `gt:know` | App context, What is sent, Photo of the view, What it reads, General knowledge. |
| Its tools | decided | `D.agent` | `gt:know` | Targets and Actions in the app: list_add (Add to my list), set_time (Auto: moves the wall's time), show_today (Auto: draws a place's spot today and says how far). |
| The engine **DEV** | decided | `D.agent` | `s7agent` | Guide mode, the model, its limits (longest answer, cost, model steps, timeout, questions a session), inputs (text and voice). |
| Services and keys · the test console **LAB** | decided | `LAB` | `s7agent` | This computer's keys (paste, test) and the scenes by hand. |
| The development key field **DEV** | Unity-only · M4-M7 |  | `s7agent` | Development builds only: the key pasted once on the device, kept in its secure storage. |
| Names on the points **LAB** | decided | `LAB` | `s7ask` | Lab-only names on the wall's points for Ask. |

#### 7.6 · Test [R] LAB

*Editor tools, never in the app: the Lab's wall, the voice test, a simulated visit*

Last in the tab. Start the app and the clock are the preview bar's (0.4).

- **Owner:** Lab only (never built in Unity) · **Status:** decided · **Block:** none
- **Data:** `LAB`, `ui`
- **Parts, in order:** `gt0` Test (LAB) · `s7vtest` Voice test (LAB) · `guide:json` The guide's json box (DEV)
- **Unity:** none: each section's Test sub-foldout
- **Test:** the Lab's own (never in Unity)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The Lab's wall **LAB** | decided | `LAB` | `gt0` | Its stand-in for the camera (Wall (the Lab)), never in the app. |
| The voice test **LAB** | decided | `LAB` | `s7vtest` | Show next now, Why not now?, Log. |
| The visitor · Simulate a visit **LAB** | decided | `LAB` | `gt0` | New visit, leave for 31 min, reset, Details; the visitor-settings stand-ins only the Guide reads. |
| The guide's json box (read only) **DEV** | decided |  | `guide:json` | Read only. |

### Tab 8 · Languages & Terms

> The wall's languages and its shared words. Every other word is edited where it is used.

The terms are one list the search and the card both read. The Texts check lists every text of the wall: a text edited there is the same value as at its part.

#### 8.1 · Languages [D]

*the wall's languages, for every text*

- **Owner:** Services · **Status:** decided · **Block:** M2
- **Data:** `D.wall.langs`
- **Parts, in order:** `w1` Languages
- **Unity:** LanguageService; card_settings.languages; Unity Localization
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The languages (list) | decided | `D.wall.langs` | `w1` | Locales, fallback, another region; Opens in (a reference to 1.1 The visitor's defaults). |
| Ready for visitors (read only) | decided |  | `w1` | Read only: words, voice coverage, grammar pack. |
| Ready for visitors: alt text and captions | later · M2 |  | `w1` | N of M. |

#### 8.2 · Terms [D]

*the glossary, the search's synonyms and the facts vocabulary, one list*

Each term has a Kind; the interests (kind Interest) are the wall's interests, read by 3.3.1, 4.7, 6.1 and 2.6.

- **Owner:** Services · **Status:** decided · **Block:** M2
- **Data:** `D.wall.terms`, `glossary`, `synonym_groups`
- **Parts, in order:** `w2` Terms
- **Unity:** CardGlossary.cs; Synonym Groups (SearchFilter.cs); TermEntry
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Each term (list) | decided | `D.wall.terms` | `w2` | Its words, definition and page in every language; Used by; Try a word. |
| Kind | decided | `D.wall.terms` | `w2` | Glossary · Synonyms · Person · Style · Era (a span of years) · Function (a short phrase) · Motif · Interest; a passive Used by n places. |
| An Era's Short name | decided | `D.wall.terms` | `w2` | Every language, optional: the era's short form on Expert's ruler. |
| + Add an interest (button) | decided | `D.wall.terms` | `w2` | A new term of kind Interest. |

#### 8.3 · Texts check [V]

*every text of the wall in one list, for translators*

Nothing of its own: each word with Lives in and Go to; it edits the same value as at its home.

- **Owner:** Services · **Status:** decided · **Block:** M2
- **Data:** `D.words.tx`
- **Parts, in order:** `w3` Texts check
- **Unity:** CardStrings.asset; Unity Localization tables
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Every visitor word [V] | decided | `D.words.tx` | `w3` | Interface, content, words inside components, questions, jokes, audience words, the hero's title, Open Row words, interest names: with Lives in and Go to. |
| Filters | decided |  | `w3` | Missing a language, Empty, Interface, Content, Media, New, Retired, App texts. |
| Export · import (button) | decided |  | `w3` | For translators. |

### 4.9 · The clean-up's record

What version 0 retired, renamed and moved from the Lab's tree and the old index (`_6.0_Unity_Plan_Inputs/editor.md`).

**Retired**

| What | Was on | Why | Proposal |
|---|---|---|---|
| 2.7 Test | 2.7 | Unity's per-section Test sub-foldouts cover it; the Lab's simulated alignment error and the Style and Precision notes were never built (editor.md §8 #10). | §8 #10 |
| 3.3.6 Buttons on tap | 3.3.6 | No row, data or flow was ever built; 1.3 On tap's automatic media buttons cover it unless a per-place hand order is wanted (editor.md §8 #10). Card and Guide script are renumbered 3.3.6 and 3.3.7. | §8 #10 |
| 3.3.10 Lenses | 3.3.10 | A summary that repeated each item's Interests row (call 75); folded into 3.3.1 › Its facts › Interests (P6). Closes the 3.3.9 hole. | P6 |
| What an audience changes (V8) · What a theme changes (V9) · What a visit length changes (V11) | 1.1, 1.2 | One view, 0.3 Profile differences, filters by option; the scope bar's ⚠ n empty and the varies mark cover the rest (editor.md §8 #10). | §8 #10 |
| Try as a visitor | 1.1 | Never in src/; the scope bar previews any visitor's options on the phone. | §8 #10 |
| Interests: the emphasis rule | 1.1 | Covered by 2.6 › Markers by the visit's interest (mk:rank); the interests themselves are 8.2's. | Gap C |
| Each category's interest label | 2.1 | Interests are 8.2's kind Interest (E7, P10.7t). | P17 |
| Shown at rest (2.2) · Story length (4.3) · Deep dive row (4.6) · Longest tour (1.3) | 2.2, 4.3, 4.6, 1.3 | D31's per-feature depth cells, never built, superseded by Depth's importance model (1.1 Tells, Places, Prepared beyond). Pointing › How many stays (a plain number). | P15 |
| Ornaments by audience | 4.4 | A design value varying by audience, against call 37 a (design varies only by Style and Mode). | P15 |
| Album › Badges | 1.3 | No code holds D.wall.badges; the badges became 6.2's Medals. | P13 |
| Collections (6.2), Album: the Collection games (1.3), a Collection's reward (6.0) | 6.2, 1.3, 6.0 | Overtaken by the Album's passive Sets (from sections) and 6.2's Medals. | §8 #10 |
| Settings: Detail level · hand gestures; Policy: Hand tracking used | 1.3, 1.5 | Detail level is Depth (already in Settings); mid-air hand gestures are out of v1 (merge plan item 226). | P17 |
| 3.3.4 Map and directions | 3.3.4 | The Today Map block reads the place's spot from 3.3.1 › Today (one source with Today's city). | P17 |
| 2.6 › Today's city · Pins (By today's state · By fate) | 2.6 | Removed in v2.38.0: the pins carry the wall's one condition scale (2.4). | log 2.38.0 |
| 5.2 › The time of day (tod:looks) | 5.2 | Retired in v2.31.0 into Looks by kind's Time of day looks. | log 2.31.0 |
| 1.1 › About minutes · Stops at most · A stop's telling at most | 1.1 | Retired by Depth (P10.7t): the fill block by block replaces the budgets. | log (P10.7t) |
| 3.1 › Time › Games through time's own switches (D.wall.time.games) | 3.1 | Retired in v2.30.0: the two games are 6.2's; 3.1.4 keeps a passive line. | log 2.30.0 |
| Unity's Marker, Badge, Outline and Marker effects sections drawn beside the new rows | 2.4 | Ported into 2.1's categories, 2.4's Condition scale and 2.4's marker effect looks; never drawn beside them (v2.15.0's own rule). | P14 |

**Renamed**

| From | To | Note | Proposal |
|---|---|---|---|
| Visit length (Quick · Classic · Deep) | Depth (Quick · Normal · Deep) | The Lab's data key for Normal stays `classic`; Unity's enum is Normal (no shim). | P16 |
| Classic (the marker look) | Pin | So "Classic" names nothing. | P16 |
| Topics | Interests | In 3.3.6, 3.3.7, 4.7, 6.1 and 2.6; "topic routes" are interest routes. The Lab's labels still say topic in places. | P6 |
| Feedback events (1.4) | Cues (D.app.cues) | 1.7's D.app.feedback is the Feedback domain. | P7 |
| Feedback (the block kind) | Was this useful? | Key `feedback` unchanged. | P7 |
| Theme · Family · Explorer | Style · Fun · Expert | Today's words in the scope bar and the cell keys. | P3 |
| 3.3.7 Card | 3.3.6 Card | 3.3.6 Buttons on tap retired. | §8 #10 |
| 3.3.8 Guide script | 3.3.7 Guide script | Follows 3.3.6. | §8 #10 |
| 4.0 Test | 4.8 Test | Each tab's Test node last. | P23 |

**Moved**

| What | From | To | Proposal |
|---|---|---|---|
| The wall's parts | 3.1 | 3.1.1-3.1.6 | P4 |
| Cut into N sections (wall:sections) | 3.1 | 3.2 | P5 |
| Shared play and Roles (exp:sharedplay) | 6.0 | 1.8 Together | P8 |
| Azu's offers (exp:offers) | 6.0 | 7.4 | P9 |
| What next?'s sections | 7.2 › The tour's end (s7end) | 1.3 › What next? | P10 |
| Guess the year on the tour | 7.3 | 6.2 › Guess the year (mode On the tour); its questions to the question record | P11 |
| During a tour: the rest of the wall | 1.5 (pol:fx) | 7.2 › In the world | P12 |
| A quiz's wait (s7coach) | 7.2 | 7.3 | P12 |
| Today's city | 2.6 › Wall mini-map | 1.3 › Today's city (2.6 keeps a reference) | P20 |
| The mascot's foldouts | 7.1 | 7.1.1-7.1.6 | P19 |
| Lenses' Interests roll-up (m5) | 3.3.10 | 3.3.1 › Its facts › Interests | P6 |
| Test | 4.0 (first) | 4.8 (last) | P23 |

### 4.10 · The Lab's TODO lines, retagged

Each TODO line of the Lab's `tree.js` with the round it named (rounds that will not run) and what it is now: a row of this tree, with its status and block, or a retired entry (4.9).

| Lab node | The Lab's TODO | Its round | Now |
|---|---|---|---|
| 1.1 | What an audience changes (V8): its own values across the wall | P3.5b | retired: What an audience changes (V8) · What a theme changes (V9) · What a visit length changes (V11) |
| 1.1 | What a visit length changes (V11) | P3.5b | retired: What an audience changes (V8) · What a theme changes (V9) · What a visit length changes (V11) |
| 1.1 | Interests: the emphasis rule (glow and ★ on markers, first among pointers) | P4 | retired: Interests: the emphasis rule |
| 1.2 | What a theme changes (V9): Premium's or Playful's own values across the wall | P3.5b | retired: What an audience changes (V8) · What a theme changes (V9) · What a visit length changes (V11) |
| 1.2 | Playful's doodles in UI icons (W's kids kit) | P4 | 1.2 › Playful's doodles in UI icons (later · M2) |
| 1.2 | The action bar's look | P4 | 1.2 › The action bar's look (later · M2) |
| 1.3 | Main AR screen: the Mini player's place | P6 | 1.3 › The Mini player's place (later · M2) |
| 1.3 | Explore menu: Games and Moments, the order by audience, Longest tour | after P6 | 1.3 › Games · the order by audience (later · M2) |
| 1.3 | Album: the Collection games (6.2) | after P6 | retired: Collections (6.2), Album: the Collection games (1.3), a Collection's reward (6.0) |
| 1.3 | Settings and You: Downloads, Detail level, Sound of the place, hand gestures | after P6 | 1.3 › Downloads · Sound of the place (later · M2) |
| 1.4 | UI sounds, the look assets | P4 | 1.4 › UI sounds (later · M2) |
| 1.4 | Feedback events: a named event, its haptic and sound | P4 | 1.4 › Cues (later · M2) |
| 1.4 | The audio mix: the voice ducks music and the sound of the place | P4 | 1.4 › The audio mix (later · M2) |
| 1.5 | Device tier, battery saver, the budget rules | Unity | 1.5 › Device tier, battery saver, the budget rules (Unity-only · M2) |
| 1.5 | The second reviewer | after the merge | 1.5 › The second reviewer (later · after the pilot) |
| 1.5 | The pack tier budgets and the Wi-Fi rule | after the merge | 1.5 › The pack tier budgets and the Wi-Fi rule (later · M2) |
| 1.5 | Hand tracking used | P5 | retired: Settings: Detail level · hand gestures; Policy: Hand tracking used |
| 1.5 | Social switches and moderation | after the merge | 1.5 › Social switches and moderation (later · after the pilot) |
| 1.6 | App-level Media here: uses that play on every wall | P4.0 | 1.6 › App-level Media here (later · after the pilot) |
| 1.6 | App media: the media several walls share | after the merge | 1.6 › App media (later · after the pilot) |
| 1.6 | Cross-wall routes, a read-only list | P4 | 1.6 › Cross-wall routes (later · after the pilot) |
| 2.1 | Each category's keywords | P4 | 2.1 › Each category's keywords (later · M3) |
| 2.1 | Each category's interest label | P4 | retired: Each category's interest label |
| 2.2 | Shown at rest: a level's POIs before a tap, by visit length | P4 | retired: Shown at rest (2.2) · Story length (4.3) · Deep dive row (4.6) · Longest tour (1.3) |
| 2.3 | The tag looks, one family: label, chip, card, immersive, panel | P4 | 2.3 › The tag looks (later · M3) |
| 2.4 | A region look's media fill: fit, opacity, plays | P5 | 2.4 › A region look's media fill (later · M3) |
| 2.4 | The wall's default label and tag picks | P4 | 2.4 › The wall's default label and tag picks (later · M3) |
| 2.4 | Symbols: the wall's set and the outline ring sprites | P4 | 2.4 › Symbols (Unity-only · M3) |
| 2.6 | Voice indicator | P4 | 2.6 › Voice indicator (later · M4-M7) |
| 2.6 | Minimap: size, projection, bounds | P4 | 2.6 › Minimap: size, projection, bounds (later · M4-M7) |
| 2.7 | The simulated alignment error | P4 | retired: 2.7 Test |
| 2.7 | Notes on the Style and Precision views | P4 | retired: 2.7 Test |
| 3.1 | Name and config | P4 | 3.1.1 › Name and config (later · M3) |
| 3.1 | Tracking: map, reference photo, QR code, fine-lock photos | Unity | 3.1.2 › The Immersal map, reference photo, QR code, fine-lock photos (Unity-only · M3) |
| 3.1 | The measured alignment error and field-test results | Unity | 3.1.2 › The measured alignment error and field-test results (Unity-only · M3) |
| 3.1 | Quieter overrides (quiet hours) | Unity | 3.1.1 › Quieter overrides (later · M3) |
| 3.1 | Rights and permissions | after the merge | 3.1.1 › Rights and permissions (later · after the pilot) |
| 3.1 | Sources: the wall's bibliography | after the merge | 3.1.1 › Sources (later · after the pilot) |
| 3.1 | Start from a kit | after P6 | 3.1.1 › Start from a kit (later · after the pilot) |
| 3.2 | Other shapes: a line or a point; drawn with handles on the wall | P10.6 | 3.2 › Other shapes (later · M3) |
| 3.2 | Its Media | after the merge | 3.2 › Its Media · On the wall (later · after the pilot) |
| 3.2 | On the wall: its Media here | P4.0 | 3.2 › Its Media · On the wall (later · after the pilot) |
| 3.3.1 | Name and summary, in every language | P4 | 3.3.1 › Name and summary (later · M3) |
| 3.3.1 | Level | P4 | 3.3.1 › What it is (decided) |
| 3.3.1 | Readiness: Ready or Coming soon | P4 | 3.3.1 › Readiness (later · M3) |
| 3.3.1 | Condition | P4 | 3.3.1 › What it is (decided) |
| 3.3.1 | Takes part in search, the minimap and pointers | P4 | 3.3.1 › Takes part (later · M3) |
| 3.3.2 | Position and facing | P4 | 3.3.2 › Position and facing (Unity-only · M3) |
| 3.3.2 | The Verified lock | P4 | 3.3.2 › The Verified lock (Unity-only · M3) |
| 3.3.2 | Region shapes and knots | P4 | 3.3.2 › Region shapes and knots (decided) |
| 3.3.3 | Label look | P4 | 3.3.3 › Label look (later · M3) |
| 3.3.3 | Badge category and custom symbol | P4 | 3.3.3 › Badge category and custom symbol (Unity-only · M3) |
| 3.3.4 | Map and directions | P6 | retired: 3.3.4 Map and directions |
| 3.3.4 | Add · Move up | after the merge | 3.3.4 › Add · Move up (later · after the pilot) |
| 3.3.5 | A Media here's placement and links | P4 | 3.3.5 › Each use (decided) |
| 3.3.6 | Automatic or By hand | P4 | retired: 3.3.6 Buttons on tap |
| 3.3.6 | Shown or hidden on this POI | P4 | retired: 3.3.6 Buttons on tap |
| 3.3.6 | Each button cell's look | P4 | retired: 3.3.6 Buttons on tap |
| 3.3.7 | Media here cells and their links | P4.0 | 3.3.6 › Media here cells (later · M3) |
| 3.3.7 | The Sources block | P6 | 3.3.6 › The Sources block (later · after the pilot) |
| 3.3.7 | A Knowledge Check's picks from the question banks | P6 | 3.3.6 › A Knowledge Check's picks (later · M9+) |
| 3.3.8 | The tour's end's own questions for this place | P4 | 3.3.7 › The tour's end's own questions (later · M4-M7) |
| 4.1 | Sound: the named sound for each card event | P4 | 4.1 › Sound (later · M2) |
| 4.3 | Place in AR's default distance and height | P5 | 4.3 › Place in AR's default distance and height (later · M4-M7) |
| 4.4 | Ornaments: Stickers, Base or Off, by theme and audience | P3.5b | retired: Ornaments by audience |
| 4.5 | Block templates | P6 | 4.5 › Block templates (Unity-only · M4-M7) |
| 4.5 | Page templates for experience pages | P4 | 4.5 › Page templates (later · after the pilot) |
| 4.6 | Deep dive row, shown by visit length | P6 | retired: Shown at rest (2.2) · Story length (4.3) · Deep dive row (4.6) · Longest tour (1.3) |
| 5.1 | Group by home; chips: type, review, Unused, AI-made, licence; search | after the merge | 5.1 › Group by home · chips · search (later · after the pilot) |
| 5.1 | Bulk review and licence | after the merge | 5.1 › Bulk review and licence (later · after the pilot) |
| 5.2 | The video player's options | P6 | 5.2 › The video player's options (later · M2) |
| 5.2 | The wall reveal's looks | P4 | 5.2 › The wall reveal's looks · the sound of the place's look (later · M2) |
| 5.2 | The sound of the place's look | P4 | 5.2 › The wall reveal's looks · the sound of the place's look (later · M2) |
| 5.2 | Each media kind's default look pick, by theme and audience | P5.1 | 5.2 › Each media kind's default look pick (later · M2) |
| 5.3 | The framework's stock media, read only | after the merge | 5.3 › The framework's stock media (Unity-only · M2) |
| 5.4 | The framework's kits, read only | after P6 | 5.4 › The framework's kits (later · after the pilot) |
| 5.4 | The wall's own kits | after P6 | 5.4 › The wall's own kits (later · after the pilot) |
| 5.5 | What is offered before the visit | after the merge | 5.5 › What is offered before the visit (later · M2) |
| 5.6 | The label rules' rows (the rule is fixed today: a reconstruction's label, the AI mark) | after the merge | 5.6 › The label rules (later · after the pilot) |
| 5.6 | The partners: name, logo, reuse terms | after the merge | 5.6 › The partners (later · after the pilot) |
| 5.6 | The credits page's contents | after the merge | 5.6 › The credits page's contents (later · after the pilot) |
| 5.7 | The assistant's jobs and guardrails | after the merge | 5.7 › The assistant's jobs and guardrails (later · after the pilot) |
| 6.1 | Written routes from scratch (Add a route, its stops picked) | 80 → 100 % | 6.1 › Written routes from scratch (later · M4-M7) |
| 6.1 | Its stops' own lines and a page of blocks | P10.9 | 6.1 › Its stops' own lines and a page of blocks (later · M4-M7) |
| 6.1 | Its Media | after the merge | 6.1 › Its Media (later · after the pilot) |
| 6.1 | Routes that cross walls | after P10 | 6.1 › Routes that cross walls (later · after the pilot) |
| 6.2 | Expert's quest, “The merchant's lost letter” (optional) | 80 → 100 % | 6.2 › Expert's quest (later · M9+) |
| 6.2 | Written hunts beside the automatic one; places as finds | 80 → 100 % | 6.2 › Written hunts (later · M9+) |
| 6.2 | Collections: Playful's tile album as a game, its reward and sticker | P10.7 | retired: Collections (6.2), Album: the Collection games (1.3), a Collection's reward (6.0) |
| 6.2 | Each game's page and icon | P10.9 | 6.2 › Each game's page and icon (later · M9+) |
| 6.2 | Its Media | after the merge | 6.2 › Its Media (later · after the pilot) |
| 6.3 | How one starts: a date (E9) | 80 → 100 % | 6.3 › How one starts: a date (later · M4-M7) |
| 6.3 | Shared: several phones (E8) | P10.12 | 1.8 › A moment shared by several phones (later · M4-M7) |
| 6.4 | A panel's caption: Fun's speech bubbles, Expert's dates | 80 → 100 % | 6.4 › A panel's caption (later · M4-M7) |
| 7.0 | Music tracks and voice recordings here (their records are Library › 5.1's today) | after the merge | 7.0 › Music tracks and voice recordings (later · after the pilot) |
| 7.0 | Add | after the merge | 7.0 › Add (later · after the pilot) |
| 7.1 | Seasonal looks and when they apply | P4 | 7.1.1 › Seasonal looks (later · M4-M7) |
| 7.1 | Its portrait in the action bar and the Mascot peek | P4 | 7.1.1 › Its portrait in the action bar · the Mascot peek (later · M4-M7) |
| 7.4 | The coach mark | P4 | 7.4 › The coach mark (later · M4-M7) |
| 8.1 | Ready for visitors: alt text and captions, N of M | after the merge | 8.1 › Ready for visitors: alt text and captions (later · M2) |

<!-- END GENERATED -->

---

## 5 · Unity

### 5.8 · The developer switches, and how Unity reads the index

**How Unity draws the index** (`_6.0_Unity_Implementation_Plan.md` §7; `editor.md` §5.4, option B):
- **The window draws the tree from the data.** `EditorIndex.json` (Unity's copy, `PoiEditor/EditorIndex.json`) lists the tabs, their first lines and help, the nodes (number, name, sub, help, list or later), and each node's parts in order, by id.
- **Each part is a hand-written drawer, registered by the same id** (e.g. `[EditorPart("wall:time")]`). It is written with the window's existing helpers: `DrawEditorRow`, `Draw*Field(label, value, helpText)`, `HelpInfoButton`, `DrawDomainTestSubSection`.
- **One generic renderer** draws a tab as the outline. It draws lazily: only open foldouts draw.
- **An EditMode test fails** any node part with no drawer, and any drawer on no node: the Unity twin of the Lab's `tree.js` placement checks.
- **The shell stays IMGUI** unless M1's measurement (300 places, under a repaint budget) says to move the shell to UI Toolkit, hosting the IMGUI parts.
- **Where the work is really Scene-view or asset work,** the node holds an "Edit in … ›" row and hands off to Unity's own tool (each node's "Unity tool" in §4):
  - Scene-view handles: a place's position and shapes, a zone's shape, the georeference's points, the floor plan;
  - Splines: the route line;
  - Timeline: a scene's acts, moments;
  - Prefab Mode: the mascot's model and props;
  - the Animation window: imported card motions.

**The cell model in Unity** (§1.4).
- **One `ProfileValues` service** (plain C#): a cell table per declared field, `Get(field, options)` and `Set(field, value, fill)`.
- It sits over a **`ScopeDimensions` asset**: the five dimensions, each pointing at its options' owner (the ThemeAsset's styles and modes, the wall's languages, AudienceSettings, TimeSettings).
- **The field declarations** are an attribute on the config field, by kind (design, words, ui, or a list of dimensions).
- **Storage:** serialized as `{key, value}` lists. **Words:** content words (cards, stories, tours) stay inline with their owner as Language x Audience cells in the wall's files; only interface words go to Unity Localization's String Tables (`_6.0` section 3). **The tags:** a `ShownTags` struct {Importance, MoreImportance, Never, Audiences, Interests} on `BlockInstanceData`, `StoryRow`, `GuideStep` and the POI, read by `ShownRule.IsShown` and `ImportanceRule`.
- **The scope bar** is a toolbar on the POI Editor window. Its preferences are in EditorPrefs; the scope itself is in SessionState, never saved with the wall. The tint is a tinted background rect (IMGUI).
- **Undo** keeps Unity's own mechanism: the JSON-snapshot history (`ConfigHistory`, `DrawConfigMutationScope`), per document, with the live push to Play Mode. The step's label names the field and the options.

**The developer switches: Editor-only state, never in a wall's data.**

| Switch (where it is today) | In Unity | Its home in the Editor |
|---|---|---|
| `outline_preview`, `demo_field` (`WallConfigData`) | SessionState / EditorPrefs, pushed to the DevTools spawners | each owning section's Test sub-foldout |
| `displacement_demo`, `search_demo` (`WallConfigData`) | SessionState / EditorPrefs | 2.5 and 2.6's Test sub-foldouts |
| `effect_defaults.preview`, `orientation_settings.edit_mode_preview_enabled` | SessionState / EditorPrefs | 2.4 and 2.5's Test sub-foldouts |
| `card_settings.demo_card` (`CardConfigData`) | SessionState | 4.8 Test › The demo card |
| `preview_language` (`CardConfigData`) | removed | the scope bar's Language (0.2) |
| the scope bar's preferences (Filling an empty field, A pick in the phone's Settings, The other language under a word) | EditorPrefs | 0.2 |
| the outline's open state, the open tab, the open item | SessionState | 0.6 |
| Show each row's demo | EditorPrefs | 0.6 |
| each section's Test sub-foldout and its three guides (`DomainTest`) | stays | the end of every section (0.7) |
| the development key field for Ask (the pilot) | development builds only; the key kept in the device's secure storage, never in the build or in git | 7.5 › The engine |
| the dev-feature build check, the Play / Build gate | stays (`DevFeatureBuildCheck`) | 0.7 |

**DEV rows** (developer rows that exist in Unity, never shown to visitors), marked **DEV** in §4:
- the theme's tokens and Additions for the ThemeAsset (1.2);
- a font's and a gesture's Unity key (1.2, 7.1.5);
- the event's fields (1.7);
- the engine and its model (7.5), the voice render model (7.1.2);
- the providers and the caps (5.7);
- each tab's json box (0.6, 7.6);
- Unity's developer chrome (0.7).

**LAB rows have Unity replacements, never ports:**
- the preview bar → Play Mode, the Device Simulator and each section's Test;
- the Lab's wall and Ask's stand-in camera → the real wall, or the dev wall printed 1:1;
- Free colours → none;
- the model tools → Prefab Mode;
- Services and keys and the test console → none (the key never ships);
- the live log → the outbox's own test;
- 4.8 and 7.6 Test → each section's Test.

**Unity's window today, mapped onto the index** (`editor.md` §5.1; verified 2026-11-30):

| Unity today | Index | Note |
|---|---|---|
| 3 tabs (`TabSelection`: GlobalScene, SpecificMarker, DetailCard), hand-written panels, 29 `_showX` bools | the 8 tabs and 0 · Editor tools, drawn from the JSON | M1 builds the shell; the existing panels become parts with no rewrite |
| Global Scene › Labels, Text & Fonts | 2.3 (`g:0`); fonts → 1.2 Fonts | |
| Global Scene › Marker (Category Symbols) | 2.1 (`cat:table`) + 2.4 Symbols | merged, never beside |
| Global Scene › Badge, Outline | 2.4 › Condition (one scale) | `badge_categories` + `outline_levels` |
| Global Scene › Effects | 2.4 › Marker looks (marker effect looks) | |
| Global Scene › Hierarchy Levels | 2.2 (`g:6`); its Aa button → Label style | |
| Global Scene › Orientation, LOD, Zoom, Displacement | 2.5 | kept as they are |
| Global Scene › Select, Filter & Search | 2.6 (synonym groups → 8.2) | |
| Specific Marker › Position | 3.3.2 | Scene-view handles stay |
| Specific Marker › Marker Style, Badge Style, Outline, Summary & Keywords | 3.3.1, 3.3.3 | |
| Specific Marker › Card Content (blocks, Card Starter, composed blocks, element rows) | 3.3.6 (Card Starter → 4.5) | |
| Detail Card › Card Container | split: 4.1, 8.1, 1.2 (default mode, Reduce Motion), 1.5 (audio overlap, earbud check), 4.6 (placed model control) | |
| Detail Card › Sections, Navigation, Locate Button, Card Components | 4.2, 4.1 / 4.2 / 4.6, 4.6, 4.6 | a mapping of `navigation.bar.items` and `families` to 4.2 is needed |
| Detail Card › Block Library (+ Templates) | 4.3 (+ 4.5) | |
| Detail Card › Card Texts | dissolves into each part's Aa and 8.3 | needs a key → owner map |
| Detail Card › Glossary | 8.2 | |
| Detail Card › Default Media | 5.3 Framework stock; the wall's own stock → 3.1.1 › Media | |
| `wall_name`, `immersal_map_id` (no Editor row) | 3.1.1 › Name and config, 3.1.2 | |
| Visitor words in one language (badge, outline, level labels, search labels, no-results message, a POI's name and summary) | localized where the visitor reads them | |
| `ThemeAsset` knobs (no field for a wall's pick) | 1.2's closed choices; a wall's own cells in 3.1.1 › Theme | |
| One `config.json` per wall | the data split in M1 (`_6.0` plan §3) | the rule decides where you edit, not which file stores it |
