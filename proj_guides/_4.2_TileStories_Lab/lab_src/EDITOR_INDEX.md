# The TileStories Editor index (version 0, 2026-11-30)

The map of the POI Editor: every tab, node and row, with one home each. It is M1's specification: Unity builds the Editor from it.

**What is source and what is generated.**
- **The source is `TileStories/Assets/Framework/PoiEditor/EditorIndex.json`.** It holds every tab, node and row with its number, name, owner domain, help, data key, part id and status. It was exported once from the Lab's tree (`src/editor/tree.js`) with the index clean-up applied (`_6.0_Unity_Plan_Inputs/editor.md` P1-P24). From Unity M1 on, Unity owns it (`_6.1_Editor_Index/README.md`).
- **§4 is generated** from the JSON by `_6.1_Editor_Index/render_index.py`, between the two GENERATED markers. Never edit it by hand.
- **Written by hand:** this head, §1.4 (the cell model) and §5.8 (the developer switches, and how Unity reads the index).
- **The old index** (version 2.38.0: its version log, the ownership rule's full text, E1-E8, the glossary, the decision tree Q0-Q14, the views V1-V12, the inventory, the decisions D1-D31 and D-S1-D-S7) is archived verbatim in `_6.1_Editor_Index/EDITOR_INDEX_log_archive.md`. Read it for history and for the reasons behind a home.
- The section numbers §1.4, §4 and §5.8 are kept so that older citations stay true.

**Before you add an Editor row:**
1. **Lowest owner, one home.** A thing lives at the lowest common owner of the places that use it (block → POI → zone → wall → app → framework), in the tab of the system that draws it. Every other place shows it as a reference row ("Edit in … ›"), never a copy. Readers (routes, games, the guide) never move a home.
2. **Define, assign, place.** Looks are defined in their domain's tab (2.x with 2.7 On tap, 4.x, 5.2, 1.2). The wall's default picks and a level's picks assign them. A place only picks. A change no look declares is a new named look.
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

**How a tab draws (the outline).** A tab opens on its first line and one collapsed line per node with its count ("12 POIs", "7 parts"): Open to level Closed, the default (round E1). Nothing opens by itself; opening a node shows its options at once (a part named as its node is the node's own body, `inline`), never its title again. A list node (The wall, Zones, POIs, Routes, Games, Moments, Stories) opens on its items; an item opens on its numbered sections. A later node is drawn dimmed, with its rows. The Editor remembers what was opened.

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
| design | Style · Mode | the theme's closed choices, the app's and a wall's (`D.app.theme.*`, `D.wall.theme.*`: accent, roundness, density, glass, motion, edges, cards, shadows, focus); the card's section start, dividers and motion, each section's start; the capture frame; every component option that declares it (`components/registry.js`) |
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

<!-- BEGIN GENERATED: render_index.py from PoiEditor/EditorIndex.json. Do not edit by hand. -->

## 4 · The tree

Generated from `PoiEditor/EditorIndex.json` (index version 1, 2026-12-01): 10 tabs, 105 nodes, 1211 rows (1110 decided, 37 Unity-only, 64 later; 17 item lists). Nodes shown: 37 built, 27 built (part), 32 planned, 6 later, 3 LAB.
Status: **decided** = settled in the Lab (data shape, rows, flow, look, Unity path): build it as written; **Unity-only** = Unity holds it already or builds it its own way (no Lab design: drawn locked or absent in the Lab); **later** = Unity backlog: not designed in the Lab; its block says when. A row's **Part** is the id of the hand-written part that draws it (§5.8).
Shown: **built** = every part is drawn in Unity (a drawer, or a live row of the index); built (part): some are; **planned** = decided, waits for its milestone; **later** = designed in the Lab round before its milestone; **LAB** = only the Lab draws it; **generated** = a node's and a tab's `shown` is written by render_index.py from the C# sources (the [EditorPart] and [EditorRow] ids, the rows with a `field`), never typed; --check fails on a stale value; EditorShownRule is its twin in C#. The Editor dims every part without a registered drawer and shows its milestone as a chip; EditorPartRegistry fails a part whose block is in BuiltBlocks without a drawer.
Block: the Unity milestone that builds it (_6.0 plan §4): M1 … M15 (M2.0 = M2's step 0, the design system; M2a · M2b · M2c = M2's three rounds); LAB = never built; none = no Unity part. A node or tab over several milestones lists them ("M1 · M12"); its parts and rows carry their own.

### 4.0 · The tree at a glance

- **0 · Editor tools**: 0.1 Editing (M1, built) · 0.2 The scope bar (M2a2, built) · 0.4 Phone preview (M2, built) · 0.6 Editor navigation (M1, built) · 0.3 Profile differences (M14, later) · 0.5 The Scene view (M1, built) · 0.7 Unity's developer chrome (M1, built) · 0.8 The assistant's panel (M14, later) · 0.10 Editor preferences (M1 · M2a2, built)
- **1 · App**: 1.1 Profiles (M2a2, built) · 1.2 Styles (M2.0, built) [1.2.1 Base (M2.0, built) · 1.2.2 Level 1 · Surfaces (U-CL-U1, built) · 1.2.3 Level 2 · Lines and light (U-CL-U2, built) · 1.2.4 Level 3 · Elements (U-CL-U3, built) · 1.2.5 Level 4 · Components (M2.0, built) · 1.2.6 Level 5 · Pages and templates (M2.1, built) · 1.2.7 Effects and motion (M2.0, built) · 1.2.8 In the world (M3, built) · 1.2.9 Media kit (U-MD1b, built) · 1.2.10 Lab tools (none, LAB)] · 1.3 Screens (M2.0, built (part)) [1.3.1 Actions (M2.0, built) · 1.3.2 Start and first run (M2a, built (part)) · 1.3.3 Settings and You (M2.0 · M2, built (part)) · 1.3.4 Main AR screen (M2, built) · 1.3.6 Explore and Today's city (M2 · M9, planned) · 1.3.7 Find (M10, built (part))] · 1.4 Sound and haptics (M2, built (part)) · 1.5 Policy (M2, built (part)) · 1.6 On every wall (M14, later) · 1.7 Feedback (M2 · M13, built) · 1.8 Together (M8, planned) · 1.9 After the visit (M11, planned) [1.9.1 What next? (M11, planned) · 1.9.2 Capture and share (M11, planned) · 1.9.3 Album (M11, planned)]
- **2 · Marker Config**: 2.1 Categories (M3, built) · 2.2 Hierarchy Levels (M3, built (part)) · 2.3 Labels and tags (M3, built (part)) · 2.4 Markers (M3, built (part)) · 2.5 In the world (M3, built) · 2.7 On tap (M3, built)
- **3 · Places**: 3.1 The wall (M3, built (part)) [3.1.1 Identity and theme (M3, planned) · 3.1.2 Tracking (M3, built) · 3.1.3 Standing (M3, built) · 3.1.4 The wall's time (M4, built) · 3.1.5 On the wall (M3, planned) · 3.1.6 Questions (M7, built (part)) · 3.1.7 Georeference (M9, planned) · 3.1.8 The wall's media (U-MD1b, built)] · 3.2 A zone (M3, built (part)) · 3.3 A POI (M3, built (part)) [3.3.1 Identity (M3, built (part)) · 3.3.2 Position and shape (M3, planned) · 3.3.3 Marker look (M3, planned) · 3.3.4 Media (M3, built (part)) · 3.3.5 On the wall (M3, planned) · 3.3.6 Card (M3 · M6 · M12, planned) · 3.3.7 Guide script (M5, planned)]
- **4 · Detail Card**: 4.1 Card (M1 · M12, built (part)) · 4.2 Sections (M1 · M12, built) · 4.3 Blocks (M1 · M12, built) · 4.4 Motion and card effects (M12, planned) · 4.5 Templates (M1 · M12, built (part)) · 4.6 Card Controls (M1 · M2.0 · M12, built) · 4.7 See it as (M12, planned) · 4.9 On the wall (M2, built (part)) · 4.8 Test (none, LAB)
- **5 · Library**: 5.1 All media (M2, built (part)) · 5.2 Media looks (M2, planned) · 5.3 Framework stock (M2, built) · 5.4 Wall Kits (M14, later) · 5.5 Packs (M2, built (part)) · 5.6 Labels, credits and partners (M14, later) · 5.7 Authoring (M14, planned)
- **6 · Experiences**: 6.0 Shared rules (M6 · M7 · M10, planned) · 6.1 Routes (M10, planned) · 6.2 Games (M7, planned) · 6.3 Moments (M6, planned) · 6.4 Stories (M6, planned)
- **7 · Guide**: 7.0 Media (M14, later) · 7.1 The mascot (M5, built (part)) [7.1.1 Who and look (M5, built (part)) · 7.1.2 Voice and guide (M5, built) · 7.1.3 Speech on screen and captions (M5, built (part)) · 7.1.4 Manner and moments (M5, built (part)) · 7.1.5 Gestures (M5, planned) · 7.1.6 Asking the visitor (M5, planned)] · 7.2 The tour (M5, built (part)) · 7.3 Games on the tour (M7, planned) · 7.4 The mascot speaks up (M5, planned) · 7.5 Ask the mascot (M5 · M15, built (part)) · 7.6 Test (none, LAB)
- **8 · Languages & Terms**: 8.1 Languages (M2a3, planned) · 8.2 Terms (M2, built) · 8.3 Texts check (M2, built)
- **9 · Publish**: 9.1 Setup (M2c, planned) · 9.2 Content (M3, built) · 9.3 Words (M2c, planned) · 9.4 Media and rights (M2 · M14, planned) · 9.5 Size and budget (M2 · M3, planned) · 9.6 Data checks (M2c, built) · 9.7 Before a build (M2c, built (part))

### 4.0.1 · Each tab's first line

| Tab | Its first line |
|---|---|
| 0 Editor tools | Outside the tabs: Undo and Redo, the wall picker and Save, the scope bar, the preview, the Scene view and the outline's own tools. |
| 1 App | The app around every wall: profiles, the design system, the screens and Find, sound, policy, feedback and phones together. A wall's own values are in Places › The wall. |
| 2 Marker Config | How markers look and behave: the looks every wall shares (On tap, App) and this wall's taxonomies and picks (Wall). A POI only picks from here; the wall itself (tracking, media, theme) is in Places › The wall. |
| 3 Places | The wall, its zones and its POIs, one list each, in order: each place's own content. Their looks come from Marker Config, Detail Card and the Library. |
| 4 Detail Card | The design every card and page follows. A place's blocks and words are in Places › its POI › Card. |
| 5 Library | All the wall's media, one record each, the media looks, and the packs, credits and authoring rules. A record is edited here; its uses name it. |
| 6 Experiences | Routes, games, moments and stories across places, in an order or with a goal. The places themselves are in Places. |
| 7 Guide | The mascot and everything it says or does on its own. What it says about one place is in Places › that POI › Guide script. |
| 8 Languages & Terms | The wall's languages and its shared words. Every other word is edited where it is used. |
| 9 Publish | Is this wall ready, and what stops a build: every line a state, a count and Go to › its home. Warnings never block; only 9.6's errors and 9.7 stop a build. |

### Tab 0 · Editor tools

**Block:** M1 · **Shown:** built (part)

> Outside the tabs: Undo and Redo, the wall picker and Save, the scope bar, the preview, the Scene view and the outline's own tools.

A tab gets a Test node only when it has a whole-tab tool (Detail Card 4.8, Guide 7.6). Unity's per-section Test sub-foldouts stay at the end of each section (DEV).

#### 0.1 · Editing [R]

*Undo and Redo, the wall picker, Save*

How an edit is kept and undone, and which wall is open.

- **Scope:** Editor · **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M1 · **Shown:** built
- **Data:** `ui`, `history`
- **Parts, in order:** `tools:editing` Editing (Lab: `editor/shell.js`)
- **Unity:** POIEditorToolWindow toolbar; DrawConfigMutationScope (JSON-snapshot ConfigHistory, live push to Play Mode)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Undo / Redo | decided | `history` | `tools:editing` | One Undo step per field edit, its label naming the field and the scope bar's options ("Card edge → Doodle (Playful · Light)"). Undo is the only way back: there is no ↺ per field. |
| **The wall picker** | decided |  | `tools:editing` | A dropdown in the toolbar beside Undo and Redo: which wall the Editor and the preview open, the open one named. With unsaved edits it asks first (Save and switch · Switch without saving · Cancel). *Note: Built in the Lab (L2: editor/shell.js edWallBar, the Lab's walls). Unity: the toolbar's picker over the Apps/<Wall>/Data folders (FrameworkPaths); the question an EditorDecision; replaces DefaultConfigPath.* |
| › Wall | decided | `LAB.wall` | `tools:editing` | Which wall the Editor and the preview open. *options Lisbon 1755 wall · Ribeira wall · Belem wall; default "lisbon".* *Note: LAB.wall is undefined at start; the picker and phone treat it as lisbon. Unity: Apps/<Wall>/Data folders, not a fixed list.* |
| + New wall (button) | decided |  | `tools:editing` | A new wall: its name, its languages, and what it starts from (empty, a copy of a wall; a kit later). It opens on the wall's identity. |
| Save | Unity-only · M1 |  | `tools:editing` | Save writes each changed document; the build bakes the runtime copy. |

#### 0.2 · The scope bar [R]

*the editing scope for every tab: the options an edit lands in, and what the phone previews*

Five dimensions, fixed, in this order; every Editor edit lands in the cell of the bar's options (§1.4). The bar is Editor state, never saved with the wall; it opens on the visitor's defaults.

- **Scope:** Editor · **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M2a2 · **Shown:** built
- **Data:** `ui.scopeSettings`, `ui.scopeFill`, `ui.wordOther`, `ui.scopeHold`, `P.profile`
- **Parts, in order:** `tools:scope` The scope bar (Lab: `editor/kit.js`)
- **Unity:** a toolbar on the POI Editor window; its preferences in EditorPrefs; ScopeDimensions asset; ProfileValues service
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Theme | decided | `P.profile.style` | `tools:scope` | Premium · Playful: the theme's look options. The visitor's default marked with a dot (its home: 1.1 The visitor's defaults). *options Premium · Playful; default "premium".* *Note: Dimension of the scope bar; options come from the theme's style knob. Default = D.app.theme.style (wall may override).* |
| Mode | decided | `P.profile.mode` | `tools:scope` | Light · Dark. *options The phone's own · Light · Dark; default "phone".* *Note: Stored value starts 'phone' (D.app.theme.mode=follow): neither tab is on and the bar shows '. Phone'. 'phone' is not a bar option, so default is not in options.* |
| Language (pick) | decided | `P.profile.lang` | `tools:scope` | The wall's languages (8.1). A follow pick in Settings (Phone) shows the option it resolves to, tagged "· Phone". *default "phone".* *Note: Options are the wall's languages (8.1); default 'phone' (follow) unless Opens in names a language.* |
| Audience | decided | `P.profile.audience` | `tools:scope` | Expert · Fun. Independent of every other dimension: no audience sets the style or the depth. *options Expert · Fun; default "expert".* |
| Depth | decided | `P.profile.length` | `tools:scope` | Quick · Normal · Deep. *options Quick · Normal · Deep; default "classic".* *Note: Was "Visit length"; the Lab's data key for Normal is `classic` (P16). Stored key is 'length' (the row's old ui.scope.length).* |
| ⚠ n empty [V] | decided | `ui` | `tools:scope` | Shown only while a declared cell is empty: the list of every empty cell by its row's name and options, each a link that puts the bar on those options and opens the row. It also counts the wall's words empty in the bar's language. *Publish 9.2 (warn).* |
| Varies (read only) | decided |  | `tools:scope` | A mark on a row whose field varies by a dimension the bar is on ("varies by Style"); a row that does not vary carries no mark on Language and Mode (the Editing line says it once). |
| Text size (read only) | decided |  | `tools:scope` | Preview only, never an edit target: Phone · S · M · L · XL. |
| Reduce motion (read only) | decided |  | `tools:scope` | Preview only: Phone · On. |

#### 0.4 · Phone preview [R]

*the phone's simulated state, in groups: The phone, Time, Dev panel (Unity: its equivalents) and Lab only*

One strip at the top of the Editor, folded by default (its state remembered): Also in Unity (each control names Unity's equivalent) and a Lab-only sub-fold.

- **Scope:** Editor · **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M2 · **Shown:** built
- **Data:** `LAB.phone`, `LAB`
- **Parts, in order:** `tools:preview` Preview · Also in Unity (Lab: `phone/preview-bar.js`; M2) · `tools:preview-lab` Preview · Lab only (Lab: `phone/preview-bar.js`; LAB)
- **Unity:** PreviewStrip: an EditorWindow toolbar strip in PoiEditor (First run, Network, Reduce Motion, Clock, No AR, Wall, Follow my edits); DevTools simulate the phone in Play Mode
- **Test:** its Test sub-foldout (DomainTest); the Lab's controls by real clicks
- **Note (for the developer):** The developer's addendum to round L2 (2026-12-01): it left the phone's panel for the Editor's top. Unity: an EditorWindow toolbar strip (First run, Network, Reduce Motion, Clock, No AR, Wall, Follow my edits); the Device Simulator and the Localization package's Game-view locale menu are Unity's own.

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Device · Camera | decided | `LAB` | `tools:preview` | The device (phone or tablet, turned) and AR / No AR, Camera / No camera. Unity: the Device Simulator (native); No AR and No camera: our simulation, AR Foundation's XR Simulation in the Editor. |
| Long wall · Real length **LAB** | decided |  | `tools:preview-lab` | The long wall (six copies of the picture, 12 places) and the wall at its real length. |
| Today is · The hour | decided | `LAB` | `tools:preview` | The hour the phone takes as now, and +2 min on a route's clock. Unity: our clock override. |
| The phone and network stand-ins | decided | `LAB` | `tools:preview` | The network: normal, mobile data, slow, offline. Unity: our simulated network. Unity: the dev panel's Network section. |
| Add a phone · Add the big screen **LAB** | decided | `LAB` | `tools:preview-lab` | Several phones in one page: a second phone and the museum's big screen (a follower with no camera). |
| Crowd in front **LAB** | decided | `LAB` | `tools:preview-lab` | Developer-only: the next stop blocked. |
| The moves' help (read only) **LAB** | decided | `LAB` | `tools:preview-lab` | "?": drag pans, wheel or pinch zooms, Alt+drag turns, Shift+wheel tilts, arrows pan, Ctrl+arrows turn. |
| The phone's language and Reduce Motion (read only) | decided | `LAB` | `tools:preview` | The phone's own language and Reduce Motion (this computer's, Off, On). Unity: the Localization package's Game-view locale menu; Reduce Motion: our simulated setting. |
| Phone · Scene · the poses **LAB** | decided |  | `tools:preview-lab` | Phone or Scene (the wall without the app's chrome), and the poses: Front, Side, Phone up, Phone down. Unity has the Scene and Game views, and XR Simulation moves the camera. |
| Sound on · the stand-ins **LAB** | decided |  | `tools:preview-lab` | The phone's sound at 0, the motion replayed from the top, and the keyboard's and the microphone's stand-ins on the phone. |
| Researcher tools **DEV** | decided | `LAB` | `tools:preview` | The session, Adaptive On / Off (Off: one fixed profile for all, recorded at the session's start), the condition, Mark, Lock, Export sessions. Unity: the dev panel behind a gesture, developer builds only. |
| Battery saver · A call **DEV** | decided | `LAB` | `tools:preview` | Stand-ins for the phone's battery saver (lighter effects, said once) and a call interrupting the audio (the guide pauses; one tap goes on). Unity: the dev panel's simulated states. |

#### 0.6 · Editor navigation [R]

*the outline, the accordion bar, Open to level, Find, the demos*

A tab opens on its first line and one collapsed line per node: its number, name, sub-line, scope chip and count. Nothing opens by itself (Open to level: Closed, the default). The Editor remembers what was opened.

- **Scope:** Editor · **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M1 · **Shown:** built
- **Data:** `ui`
- **Parts, in order:** `tools:nav` Editor navigation (Lab: `editor/plan.js`)
- **Unity:** the tree-driven outline (§5.8): one renderer, the parts registered by id
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The outline | decided | `ui` | `tools:nav` | Each tab's first line, its nodes in this index's order, counts ("12 POIs", "7 parts"), planned nodes and their later rows. |
| **Open to level · Find** | decided |  | `tools:nav` | Find a row by its name; a match opens its path. |
| › Open to level | decided | `ui.level` | `tools:nav` | How deep the foldouts open. Closed (the default): every node one line. 1 the nodes, 2 their foldouts, 3 one level more. *options Closed · 1 · 2 · 3; default "0".* *Note: Control gives strings '0'..'3'; shell.js:136 stores +v (a number).* |
| › Find | decided | `ui.q` | `tools:nav` | Find a row by its name; a match opens its path. *default "".* *Note: Free text, no options.* |
| Only the visible rows draw (read only) | decided |  | `tools:nav` | The Places outline draws only the rows on screen: at most 16 ms per repaint at 300 places with one POI open. |
| Each tab's json box (read only) **DEV** | decided |  | `tools:nav` | Read only: what the tab stores. |
| The file:// notice (read only) **LAB** | decided | `LAB` | `tools:nav` | The Lab page opened from disk. |

#### 0.3 · Profile differences [V]

*every cell of the wall that differs between options, with a filter by option*

One view over the cells of the whole wall. It stores nothing: each line links to its row.

- **Scope:** Editor · **Owner:** The Editor (POI Editor) · **Status:** later · **Block:** M14 · **Shown:** later
- **Parts, in order:** `tools:diff` Profile differences (new; later)
- **Unity:** PoiEditor/Editor/ProfileDiff
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** It replaces the old views V8 What an audience changes, V9 What a theme changes, V10 Profile differences and V11 What a visit length changes (editor.md §8 #10).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Differences by option [V] | later · M14 |  | `tools:diff` | Every field whose cells differ, grouped by home, filtered by Style, Mode, Language, Audience or Depth; Go to opens the row on those options. |

#### 0.5 · The Scene view [R]

*where shapes, anchors, corners and offsets are drawn*

Every value it writes belongs to Places or Marker Config; the Scene view only draws handles for them.

- **Scope:** Editor · **Owner:** The Editor (POI Editor) · **Status:** Unity-only · **Block:** M1 · **Shown:** built
- **Parts, in order:** `tools:scene` The Scene view (Lab: `world/geometry.js`; Unity-only)
- **Unity:** Unity's own Scene view: move and rotate markers, the Verified lock (MarkerSceneEdit), Focus in Scene
- **Unity tool:** Scene view
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Phone or Scene | Unity-only · M1 | `ui` | `tools:scene` | Which view the Editor's preview shows. |
| Wall, Style, Precision and Life modes | Unity-only · M1 | `ui` | `tools:scene` | The Scene view's overlays. |
| Handles | Unity-only · M1 |  | `tools:scene` | A model's offset, Compare's corners, Wall Life anchors, a zone's shape, the georeference's control points; an item's place on the wall (Place it: a picture's corners, a model's anchor; Match 3 points), from 5.1. |
| ✦ Add effect (button) | Unity-only · M1 |  | `tools:scene` | Adds a Media here use on the wall at the pointed spot (its home: the place's On the wall). |

#### 0.7 · Unity's developer chrome [R] DEV

*project-wide machinery that never ships to visitors*

What these import or build belongs to its home (captions to their record, fonts to 1.2, the theme's USS to 1.2).

- **Scope:** Editor · **Owner:** The Editor (POI Editor) · **Status:** Unity-only · **Block:** M1 · **Shown:** built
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
| The validator's findings (read only) **DEV** | Unity-only · M2c |  | `tools:chrome` | Read only: the data checks by name, errors then warnings; ids that refuse a save; a document that did not load. Errors stop a build. *Publish 9.6 (blocks-build); source WallDataValidator.* |
| The config checks (read only) **DEV** | Unity-only · M2c |  | `tools:chrome` | Read only: levels, thresholds, LOD bands, search fields. Errors stop a build. *Publish 9.6 (blocks-build); source WallConfigChecks.All.* |
| Stand-in markers in the scene (read only) **DEV** | Unity-only · M2c |  | `tools:chrome` | Read only: stand-in markers in the scene n, m moved, unsaved edits; Save and clear. *Publish 9.7 (blocks-build); source EditorAutomation.Preflight.* |
| Developer-only switches on (read only) **DEV** | Unity-only · M2c |  | `tools:chrome` | Read only: the developer-only switches left on, each with Go to. *Publish 9.7 (blocks-build); source DevFeatureBuildGuard.* |
| The open scene · the last bake (read only) **DEV** | Unity-only · M2c |  | `tools:chrome` | Read only: the open scene (saved · unsaved · Untitled) and the last bake's result. *Publish 9.7 (blocks-build); source EditorAutomation.Preflight.* |

#### 0.8 · The assistant's panel [R] LAB

*where the Claude or MCP assistant works*

Its jobs, providers and spend are 5.7 Authoring's; its outputs land as drafts in their home's Media.

- **Scope:** Editor · **Owner:** The Editor (POI Editor) · **Status:** later · **Block:** M14 · **Shown:** later
- **Parts, in order:** `tools:assistant` The assistant's panel (new; later; LAB)
- **Unity:** PoiEditor/Editor/Assistant
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The assistant's panel **LAB** | later · M14 |  | `tools:assistant` | The panel where the assistant works. |

#### 0.10 · Editor preferences [R]

*how the Editor behaves on this computer, never saved to the wall*

One fold between the scope bar (Edit as) and the tabs, beside the Phone preview, folded by default and remembered. Each preference is the Editor's own (EditorPrefs), never in a wall's data.

- **Scope:** Editor · **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M1 · M2a2 · **Shown:** built
- **Parts, in order:** `tools:prefs` Editor preferences (new)
- **Unity:** a fold under the scope bar; each row an EditorPrefs key (ScopeBarPrefs holds Fill and Settings today)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Filling an empty field | decided | `ui.scopeFill` | `tools:prefs` | For everyone (the default: a value written for one option also goes into every other option's empty cell; a cell that has a value is never touched; a clear is never copied) · Only this option. *options For everyone · Only this option; default "everyone".* |
| A pick in the phone's Settings | decided | `ui.scopeSettings` | `tools:prefs` | Moves the bar (the default) · Only previews (the bar keeps its options; a line says so, with Back to the bar). *options Moves the bar · Only previews; default "move".* *Note: Row listed ui.scopeHold, but that is the derived hold (profile copy or null); the stored choice is ui.scopeSettings.* |
| The other language under a word | decided | `ui.wordOther` | `tools:prefs` | Shown (the default: under each word's box, the same word in the other language, muted and read only) · Hidden. *options Shown · Hidden; default "shown".* |
| Follow my edits | decided | `LAB.focusOn` | `tools:prefs` | The phone shows the part being edited. Unity: the POI Editor's live push and its focus. *default "true".* |
| Show each row's demo | decided | `LAB.rowDemo` | `tools:prefs` | A ▶ beside a row plays its demo on the phone. Unity: each section's Test sub-foldout and its demo hook. *default "true".* |
| One section open at a time | decided | `ui.accOne` | `tools:prefs` | Opening a section folds the others. Off by default. *options Off · On; default "false".* |

### Tab 1 · App

**Block:** M2.0 · **Shown:** built (part)

> The app around every wall: profiles, the design system, the screens and Find, sound, policy, feedback and phones together. A wall's own values are in Places › The wall.

The theme Unity holds (Theme.default) and the profiles a visitor picks: every screen, the card and the guide read them.

#### 1.1 · Profiles [D]

*the Themes, the audiences and the depths a visitor picks, each defined once, and the visitor's defaults*

Definition rows, never scoped by the bar ("Defines every audience"). What an audience or a depth changes elsewhere is that field's own cells, at its home (§1.4).

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** M2a2 · **Shown:** built
- **Data:** `D.app.audiences`, `D.app.times`, `D.app.depth`, `D.app.defaultAudience`, `D.app.defaultLength`, `D.app.themes`, `D.app.theme.theme`, `D.app.theme.mode`
- **Parts, in order:** `ap:prof` Profiles · `ap:themes` Themes (M2.0) · `ap:defaults` The visitor's defaults · `s8look` Audience · `ap:time` Depth
- **Unity:** AudienceSettings, TimeSettings (ScopeDimensions' owners), each option's Traits record; config.json app settings
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** a look pick or any design value (→ that domain's default picks: design varies only by Style and Mode); the mascot's character and liveliness (→ 7.1.1, 7.1.4); how much the mascot speaks (→ 7.4 Talkativeness); a word's version (→ its holder's cells); a block's or step's Shown (→ 3.3.6, 3.3.7); where and how the visitor is asked (→ 1.3 Onboarding, Settings); the interests (→ 8.2, kind Interest)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| **Themes** | decided |  | `ap:themes` | The visitor's choice (Premium, Playful), the key of every design cell; each picks one style of 1.2 Styles. |
| › Premium | decided | `D.app.themes.premium` | `ap:themes` | The style the Premium Theme draws with: a dropdown of 1.2's styles (Glass by default). *field app.design:themes.premium; source ThemeTable.Styles; default "".* |
| › Playful | decided | `D.app.themes.playful` | `ap:themes` | The style the Playful Theme draws with: a dropdown of 1.2's styles (Balloons by default). *field app.design:themes.playful; source ThemeTable.Styles; default "".* |
| **The visitor's defaults** | decided |  | `ap:defaults` | Each dimension's option the phone starts on, marked on the scope bar; a change moves the preview onto it. |
| › Theme a visitor starts on | decided | `D.app.theme.theme` | `ap:defaults` | Premium · Playful; a wall's own start is 3.1.1 › Theme. It varies by nothing. *field app.design:theme.theme; source ThemeTable.Themes; default "".* |
| › Mode a visitor starts on | decided | `D.app.theme.mode` | `ap:defaults` | Light · Dark · Follow the phone. It varies by nothing. *field app.design:theme.mode; source ThemeTable.Modes.* |
| › Language → words.languages | decided |  | `ap:defaults` | Reference: the language a visitor opens in is the wall's own (8.1 Languages › Opens in), its home. |
| › Audience | decided | `D.app.defaultAudience` | `ap:defaults` | Expert (the default) · Fun. *field app.profiles:default_audience; source Profiles.Audiences; default "expert".* |
| › Depth | decided | `D.app.defaultLength` | `ap:defaults` | Quick · Normal · Deep. *field app.profiles:default_length; source Profiles.Depths; default "normal".* |
| The audiences (list) | decided | `D.app.audiences` | `s8look` | Expert (12+, the default) and Fun (7-11): each one's name, Shown as (every language) and age band. An audience changes only content, never the design, never the style or the depth. *field app.profiles:audiences; default null.* *Note: Object keyed by audience id (expert, fun): mascotLife, traits. Name and Shown-as words are D.words.tx.aud_<id> (language cell).* |
| › **Audience traits** | decided |  | `s8look` | Each audience's traits, content only: Play first, Time in plain words, Distances (metres · steps), Rewards (a score · stamps). Behaviour reads a trait (audTrait), never the audience's name, so a third audience needs no code. |
| › › Play first | decided | `D.app.audiences.*.traits.playFirst` | `s8look` | Trait of each audience, content only. *field app.profiles:audiences.*.traits.play_first; options Yes · No; default false.* |
| › › Time in plain words | decided | `D.app.audiences.*.traits.plainTime` | `s8look` | Trait of each audience, content only. *field app.profiles:audiences.*.traits.plain_time; options Yes · No; default false.* |
| › › Distances | decided | `D.app.audiences.*.traits.distance` | `s8look` | Trait of each audience, content only. *field app.profiles:audiences.*.traits.distance; options Metres · Steps; default "metres".* |
| › › Rewards | decided | `D.app.audiences.*.traits.rewards` | `s8look` | Trait of each audience, content only. *field app.profiles:audiences.*.traits.rewards; options A score · Stamps; default "score".* |
| **Depth** | decided | `D.app.depth` | `ap:time` | Quick · Normal · Deep (PT Rápida · Normal · Aprofundada): how much of each place is told. *Note: The Lab's data key for Normal is `classic`; Unity's enum is Normal (P16).* |
| › **Shown as** | decided |  | `ap:time` | Each depth's visitor name, every language. |
| › › Quick, shown as (Aa) | decided | `D.words.tx.length_quick` | `ap:time` | The visitor's name for the Quick depth, every language. *cell language; default null.* *Note: Lab has no Editor row named Shown as; names live in the word table. Cell: language.* |
| › › Normal, shown as (Aa) | decided | `D.words.tx.length_classic` | `ap:time` | The visitor's name for the Normal depth, every language. *cell language; default null.* |
| › › Deep, shown as (Aa) | decided | `D.words.tx.length_deep` | `ap:time` | The visitor's name for the Deep depth, every language. *cell language; default null.* |
| › Tells (read only) | decided |  | `ap:time` | Passive: Quick tells importance 1-3, Normal 1-6, Deep all (the importance tags, §1.4). |
| › **Places** | decided |  | `ap:time` | A hierarchy rank per level: which places show at each depth. |
| › › Places | decided | `D.app.times.*.places` | `ap:time` | The highest hierarchy rank whose places show at each depth (0 = every level). *field app.profiles:depths.*.places; range 0-10; default 0.* |
| › **Prepared beyond** | decided |  | `ap:time` | +1 level and +2 importances by default: prepared places show as quieter markers with no name; each further tap on the card's More opens as many importances more. |
| › › Prepared beyond, levels | decided | `D.app.depth.extraLevels` | `ap:time` | How many more hierarchy levels of places than the depth asks for show as quieter markers. *field app.profiles:depth.extra_levels; range 0-3; default 1.* |
| › › Prepared beyond, importance | decided | `D.app.depth.extraImp` | `ap:time` | How many more importances than the depth tells stay one tap away on a card. *field app.profiles:depth.extra_imp; range 0-4; default 2.* |
| › **Traits** | decided |  |  | Each Depth level's traits, content only: Asides (a story's callback and its end's question: Quick tells none) and A wall scene plays on (the whole wall · its place's region: Quick's). Behaviour reads a trait (depthTrait), never the level's name. |
| › › Asides | decided | `D.app.times.*.traits.asides` |  | Whether a story tells its callback and the end's question at this depth. *field app.profiles:depths.*.traits.asides; options Told · None; default true.* |
| › › A wall scene plays on | decided | `D.app.times.*.traits.scenes` |  | Where a wall scene plays at this depth. *field app.profiles:depths.*.traits.scenes; options The whole wall · Its place's region; default "wall".* |

#### 1.2 · Styles [D]

*Glass and Balloons, each from its tokens to its templates (light and dark), then the materials and the effects they share*

A style is a whole look; each Theme (1.1) picks one. Its rows are design cells (Theme · Mode): an empty cell shows the style's own value; the scope bar's Theme and Mode decide the cell edited (a style's tab moves the bar to the Theme using it). A wall's own pick is 3.1.1 › Theme. The chain: tokens, elements, components, panels, page templates; materials and effects shared.

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** M2.0 · **Shown:** built
- **Data:** `D.theme`, `D.app.theme`, `D.app.motion`
- **Unity:** ThemeAsset, Theme.default.uss, Runtime/UI/Components, FontKeyLibrary
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** a part used on one screen (→ 1.3); card-only parts (→ 4.3, 4.6); the guide's own UI (→ 7.1, 7.2); finding parts (→ 1.3.7); media looks (→ 5.2); marker symbols (→ 2.4); a wall's own theme pick (→ 3.1.1 Theme); a domain's own panel (→ its domain: the AR panel is 1.4's from V7f)

##### 1.2.1 · Base [D]

*level 0: the style's choices (styles, roundness, density, voice, line style), its fonts, type and shapes, and the global colours (groups, accent, CTA gold, status)*

Every knob is a design cell (Style · Mode); a wall's own pick is 3.1.1 › Theme, one cell at a time.

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** M2.0 · **Shown:** built
- **Parts, in order:** `ap:look` Base (new) · `ap:colours` Global colours (new; U-CL-U5) · `ap:fonts` Fonts · `ap:type` Type · `ap:frames` Shapes and frames · `ap:tok` Token table (Lab: `ap:tok`, `ap:adds`; DEV) · `ap:adds` Additions for the ThemeAsset (new; LAB)
- **Unity:** ThemeAsset (styles, knobs, options); ThemeController sets the root classes
- **Test:** GlobalColoursEditorNodeTests

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Styles (the catalogue) (list) | decided | `D.theme.styles` | `ap:look` | Glass (the Premium default) · Balloons (the Playful default): each a whole look, its palette, its own knob options, fonts and frames; each Theme picks one (1.1 › Themes). Shown as the node's tabs; + New style comes with V7b. |
| **Style essentials** | decided |  | `ap:look` | The top group of a style's Tokens: its main choices together, each row the cell it always had: Opacity per mode (Glass opacity; Balloons opaque), Line (Materials › Balloon › Outline), Corners (Roundness), Line style and the Tilt it sets, Accent, Role colours (Button colours) with the seven roles' swatches and contrast, the Balloon values (line, lip, shine, corners, fill), Tape on the card, Sign post on a place. Nothing copied. |
| Tilt (read only) | decided |  | `ap:look` | Read only: the resting tilt of the loose pieces (the Mini, the tags, the tablet on the wall, a dialog's panel; its buttons straight), set by Line style (--ts-tilt: Sketchy and Doodle 1.4 degrees, Neat 0). Sheets and rows of buttons never tilt. |
| Roundness | decided | `D.app.theme.roundness` | `ap:look` | Sharp · Soft · Round: the radius steps. A design cell (Theme · Mode). *source ThemeTable.Knob; cell theme-mode.* |
| Density | decided | `D.app.theme.density` | `ap:look` | Comfortable · Compact: spaces one step down; the card gutter it sets, read only. A design cell (Theme · Mode). *source ThemeTable.Knob; cell theme-mode.* |
| World depth | decided | `D.app.theme.depth` | `ap:look` | Flat · Layered · Deep: how far the story's parts stand off the wall (label +1 cm, panel +4 cm in Layered), their lean toward the phone (50 %, at most 25 degrees) and their contact shadow. A design cell (Style · Mode); Premium Layered, Playful Flat. *source ThemeTable.Knob; cell theme-mode.* |
| Type voice | decided | `D.app.theme.voice` | `ap:look` | Editorial · Quiet: the entry pages' display line (Display XL 64 / 56 pt, left, tight) or the hero size, centred. A design cell; Premium Editorial, Playful Quiet. *source ThemeTable.Knob; cell theme-mode.* |
| Shape motif | decided | `D.app.theme.motif` | `ap:look` | Arch · Scallop · Cartouche · Soft: the shape of the story's own parts (On tap's picture, a place's name on the wall, entry pictures); never app chrome. A design cell; Premium Arch, Playful Soft. *source ThemeTable.Knob; cell theme-mode.* |
| Button colours | decided | `D.app.theme.buttons` | `ap:look` | Accent · Soft by role · Bold by role: each action its role's face, lip and ink (Story sky, Guide sun, Save coral, Media mint, Play grape), one saturated main per view. A design cell; Premium Accent, Playful Soft by role. *source ThemeTable.Knob; cell theme-mode.* |
| Line style | decided | `D.app.theme.wobble` | `ap:look` | Clean · Sketchy · Doodle (the data keys neat · sketchy · doodle): a drawn frame's wobble along its whole edge. A design cell (Theme · Mode). *source ThemeTable.Knob; cell theme-mode.* |
| Tokens (11 families) [V] **DEV** | decided | `D.theme` | `ap:tok` | Read only: every token by family (colour roles, tints and gradient, type sizes, space, radius, lines, shadows, glass, motion, alphas, sizes), its value in each Style · Mode cell, its contrast and its Addition mark. The layers (Lab only) beside them. *reads app.design-system.tokens.* |
| Fonts (read only) | decided |  | `ap:fonts` | One library for the UI and the marker labels; each face row holds its pick, its words (Aa) and its Unity key (DEV). |
| Text steps (read only) | decided |  | `ap:type` | S 0.9 · M 1 · L 1.2 · XL 1.36; a 13 pt floor. *source TextStepRule.* |
| Type roles (read only) | decided |  | `ap:type` | The eleven type roles (title, eyebrow, body…): font, size step, weight. *source TsText.Roles.* |
| Shapes (read only) | decided |  | `ap:frames` | The content motif (Arch · Scallop · Cartouche · Soft: TsMaskedImage) and Playful's drawn frame from three seeds with a bubble's tail in the same outline (RoughFrame), drawn as samples. *source ThemeTable.Options.* |
| Playful frames (read only) | decided |  | `ap:frames` | The Balloon frames: drawn per style and mode from the tokens (Materials › Balloon › Outline: Hand-drawn, Brush, Generated; each piece a 9-slice sprite with its line, lip and shine), or W's 9 frames x flat/raised x light/dark = 34 pictures (Hand-drawn W); their 9-slice margins (DEV). *source FrameworkPaths.UiFrames.* |
| Type roles › Highlight | decided | `D.app.components.type.highlight` | `ap:type` | Off · Brush: the screen's one marked line (the card's eyebrow; a tag or a quote that asks for it) on a painted brush stroke in the Guide colour, its words the Guide ink. Glass Off, Balloons Brush. Unity: a 9-slice sprite behind the label (Import). *cell theme-mode; options Off · Brush; default "Glass: Off; Balloons: Brush".* |
| Group, About | decided |  | `ap:colours` | The colour of the About group, one home for every place that shows it: the navigation bar's icon and label, the coloured disc and its chosen face, the group's balloons. A design cell (Theme · Mode). *cell theme-mode.* |
| Group, Stories | decided |  | `ap:colours` | The colour of the Stories group, one home for every place that shows it: the navigation bar's icon and label, the coloured disc and its chosen face, the group's balloons. A design cell (Theme · Mode). *cell theme-mode.* |
| Group, Media | decided |  | `ap:colours` | The colour of the Media group, one home for every place that shows it: the navigation bar's icon and label, the coloured disc and its chosen face, the group's balloons. A design cell (Theme · Mode). *cell theme-mode.* |
| Group, Games | decided |  | `ap:colours` | The colour of the Games group, one home for every place that shows it: the navigation bar's icon and label, the coloured disc and its chosen face, the group's balloons. A design cell (Theme · Mode). *cell theme-mode.* |
| Group, Visit | decided |  | `ap:colours` | The colour of the Visit group, one home for every place that shows it: the navigation bar's icon and label, the coloured disc and its chosen face, the group's balloons. A design cell (Theme · Mode). *cell theme-mode.* |
| Accent | decided | `D.app.theme.accent` | `ap:colours` | Heritage · Azulejo · Terracotta · Garden · Cobalt, each measured 7:1. A design cell (Theme · Mode). *source ThemeTable.Knob; cell theme-mode.* |
| Accent colour | decided |  | `ap:colours` | The colour of the accent picked above in this Mode: the chosen ring, the accent line, the accent chevron. A design cell (Theme · Mode). *cell theme-mode.* |
| CTA gold | decided |  | `ap:colours` | The call-to-action gold: the CTA disc's ring and glow, the CTA outline and the guide's light. A design cell (Theme · Mode). *cell theme-mode.* |
| Gold ink | decided |  | `ap:colours` | The gold for thin marks on a light face (a voice wave, a read-along word, the CTA chevron), mixed with ink so it reads on beige. A design cell (Theme · Mode). *cell theme-mode.* |
| Status, info | decided |  | `ap:colours` | The state colour of an information notice: its state disc and its state glow. A design cell (Theme · Mode). *cell theme-mode.* |
| Status, warning | decided |  | `ap:colours` | The state colour of a warning notice: its state disc and its state glow. A design cell (Theme · Mode). *cell theme-mode.* |
| Status, ok | decided |  | `ap:colours` | The state colour of a notice that something worked and the ok dot: its state disc and its state glow. A design cell (Theme · Mode). *cell theme-mode.* |
| Status, error | decided |  | `ap:colours` | The state colour of the error dot: its state disc and its state glow. A design cell (Theme · Mode). *cell theme-mode.* |
| Demo screen | decided |  | `ap:look` | Opens the App tab's demo screen at level 4 (the whole screen: bars, rows, messages) in the Game view, in the four looks, over the wall picked: normal or a dark interior. A global colour edited here shows on it at once. *options Normal wall · Dark interior; default "normal".* |

##### 1.2.2 · Level 1 · Surfaces [D]

*level 1: the three depths (raised, flat, sunk), the steps n1-n3 and the two tones (CTA, inverse); every element and component picks these*

Each face is a depth, a tone and a step (a face inside another rises a step). Its values live in the theme per style and mode (--ts-surf-*); an edit here restyles every surface at once, the demo screen too.

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** U-CL-U1 · **Shown:** built
- **Parts, in order:** `ap:surf` Surfaces (new; U-CL-U1) · `ap:surf-old` Old panels (until U6) (new; U-CL-U5) · `ap:wash` Wash (new; U-CL-CARD-3-D2)
- **Unity:** TsSurface (depth, tone, step) + TsVolume; theme --ts-surf-* (SurfaceRule)
- **Test:** SurfaceEditorNodeTests

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Glass: how see-through every face is | decided |  | `ap:surf` | One glass for every face (bars, search, panels, plates, wells, discs, chips): its opacity over the blurred wall, one cell per Theme and Mode. Steps and depths change only light, rim and shade. *cell theme-mode; range 0-1.* |
| Glass blur (px) | decided |  | `ap:surf` | How far the wall behind the glass is blurred, in points: one blurred copy shared by every glass face (step 1, the bars, the top band). *cell theme-mode; range 0-40.* |
| Glass saturation | decided |  | `ap:surf` | How much colour the blurred wall keeps behind the glass (1 = as it is). *cell theme-mode; range 1-2.* |
| Top bar max opacity | decided |  | `ap:surf` | How solid the top bar's band is where it is flat: from the top of the screen down to its hold point, then it fades smoothly to nothing at its foot. One cell per Theme and Mode (default 93 % light, 94 % dark). A page may pass its own for one bar. *cell theme-mode; range 0.8-1.* |
| Top bar hold point | decided |  | `ap:surf` | Where the top bar's band stops being flat. Auto: the middle of the bar's lowest line (the filters, else the path, else the title, the large title or the search row; a title on two lines counts whole), so each bar shape finds its own. Fixed: a share of the band's height, the same for every bar. One value for every look. *options Auto · Fixed %; default "auto".* |
| Top bar hold point: fixed share | decided |  | `ap:surf` | With the hold point Fixed: the share of the band's height that stays flat (0.1 to 0.9). Greyed while the hold point is Auto. *range 0.1-0.9.* |
| Bright light | decided | `D.app.brightLight.mode` | `ap:surf` | Auto · Off: outdoors in sun, past its threshold (the camera frame's mean brightness: AR Foundation light estimation) the glass and the chips turn near solid and the wall labels' contact shadow stronger, in every look; tokens only (the sun state). Off: the look's own glass. *field app.design:bright_light.mode; options Auto · Off; default "auto".* |
| Shadows | decided | `D.app.theme.shadows` | `ap:surf` | Off · Standard · Strong: the shadow recipes. A design cell (Theme · Mode). *source ThemeTable.Knob; cell theme-mode.* |
| Demo screen | decided |  | `ap:surf` | Opens the App tab's demo screen in the Game view, in the four looks: level 1 (every depth, step and tone) over the wall picked, normal or a dark interior, or the top bar shapes (a large title, one on two lines, a bar with its own max opacity and one with a fixed hold point). Every row above restyles it at once. *options Normal wall · Dark interior · Top bar shapes; default "normal".* |
| Glass opacity | decided | `D.app.theme.glassOpacity` | `ap:surf-old` | How much of the camera the bars' glass hides (the bars, the top buttons, the labels, the chips, the Mini), in linear light: one design cell per Theme and Mode, the style's own value in the theme (the scope bar picks the cell; the other mode shown beside it). A style that draws a solid ground shows it greyed. One edit restyles every screen at once. Under the readability floor measured on the sunlit and shaded walls (each letter: 95 % of its strokes at 4.5:1, none under 3:1) the row warns; never a block. *cell theme-mode; range 0.5-1.* |
| Sheet glass | decided | `D.app.theme.glassSheet` | `ap:surf-old` | How solid the sheets over the camera are (the card at Half and Full, the search sheet): the sheet glass's alpha, one design cell per Theme and Mode, the style's own value in the theme (the scope bar picks the cell; the other mode shown beside it). A style that draws a solid ground shows it greyed. One edit restyles every sheet at once; text on it keeps 4.5:1. *cell theme-mode; range 0.5-1.* |
| Stacked sheet glass | decided | `D.app.theme.glassStack` | `ap:surf-old` | How solid a sheet or panel is when it opens over another one (options over the card, a stop sheet over the guide): the stacked glass's alpha, one design cell per Theme and Mode, the style's own value in the theme. Near solid by default, so what lies under it (a title, a picture) never ghosts through its words. A style that draws a solid ground shows it greyed. *cell theme-mode; range 0.5-1.* |
| Media glass | decided | `D.app.theme.glassMedia` | `ap:surf-old` | The see-through behind media on the camera (the photo, video and then-and-now viewers): the media glass's alpha, one design cell per Theme and Mode, the style's own value in the theme (Premium light 40 %, dark 48 %; Bright light 70 %). A style that draws a solid ground shows it greyed (Playful keeps a solid frame with the camera around it). *cell theme-mode; range 0.2-1.* |
| Stage glass | decided | `D.app.theme.glassStage` | `ap:surf-old` | The see-through stage behind a 3D model on a page (the camera shows through it): the stage glass's alpha, one design cell per Theme and Mode, 30 % in both styles and both modes. The plate under the controls stays the panel glass. *cell theme-mode; range 0.1-1.* |
| Panel glass (old panels) | decided | `D.app.theme.glassPanel` | `ap:surf-old` | How solid the panels over the camera are (the guide's panel, the AR status, dialogs, notices, the panels in the world): the panel glass's alpha, one design cell per Theme and Mode, the style's own value in the theme (the scope bar picks the cell; the other mode shown beside it). A style that draws a solid ground shows it greyed. One edit restyles every panel at once; text on it keeps 4.5:1. Moved to 1.2.2 (U-CL KIT-U1): the old panels' face until they wear the level-1 surfaces (U6); the level-1 panels use Raised, step 1. *cell theme-mode; range 0.5-1.* |
| Wash | decided |  | `ap:wash` | Opens the Marks demo page: a part's ground tinted in its family's colour, deepest at its top and fading to the paper, with its start drawn there (plain, bands, fade, wave, tiles) and its tones (family, accent, neutral). The card's sections wear it; the amount and depth are the card's (4.2 Sections); its option sheet sets today's family colours beside the mockup's. *options Normal wall; default "normal".* |

##### 1.2.3 · Level 2 · Lines and light [D]

*level 2: the outlines (normal, fine, CTA, chosen), the light line and the disc light, the CTA and state glows, the Playful brush; the Separators: five levels from a base line to an important line*

Each surface wears its lines by its depth, tone and step: Premium an outline from light to shadow, Playful a hand-drawn brush; the light line on top, the glows on the call to action and on a notice. Its values live in the theme per style and mode; an edit here restyles every surface at once, the demo screen too.2.3).

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** U-CL-U2 · **Shown:** built
- **Parts, in order:** `ap:lines` Lines and light (new; U-CL-U2) · `ap:separators` Separators (new; U-KIT-SEP-1)
- **Unity:** LineRule (outline, ring, brush, light, halo) on TsSurface + TsVolume, TsGlint, TsRoughFrame; theme level-2 tokens (valores.md); TsDivider (Separators: track, light, symbol, tiles, flourish; --ts-line-* and --ts-cmp-divider-* picks)
- **Test:** LinesEditorNodeTests

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Outline, normal | decided |  | `ap:lines` | The width of the thin light-to-shadow outline around a raised step-1 face (panels, bars, keys on the wall), in points. Premium wears it; Playful draws the brush instead. *cell theme-mode; range 0-3.* |
| Outline, fine | decided |  | `ap:lines` | The width of the outline around a face inside another (steps 2 and 3: keys, chips, small discs), in points. *cell theme-mode; range 0-3.* |
| Outline, CTA | decided |  | `ap:lines` | The width of the gold outline around the one call to action (the guide's panel, its disc), in points. Premium only; Playful marks it with the brush and gold ticks. *cell theme-mode; range 0-4.* |
| Chosen ring | decided |  | `ap:lines` | The width of the accent ring around the chosen item (a picked period, the chosen point), in points. *cell theme-mode; range 0-4.* |
| Light line | decided |  | `ap:lines` | How bright the light line along the top of a raised face is (it fades in and out at the corners): its opacity. *cell theme-mode; range 0-1.* |
| Disc light | decided |  | `ap:lines` | How bright the small arc of light at ten o'clock on a round button is: its opacity. *cell theme-mode; range 0-1.* |
| CTA glow | decided |  | `ap:lines` | How strong the gold glow around the call to action is: its opacity. Usually softer in the dark mode. *cell theme-mode; range 0-1.* |
| State glow | decided |  | `ap:lines` | How strong the soft pool of the state colour under a notice is (its lit line stays): its opacity. *cell theme-mode; range 0-1.* |
| Brush | decided |  | `ap:lines` | The width of the hand-drawn brush line around a Playful face, in points (fine and CTA lines follow it). Premium has no brush. *cell theme-mode; range 0.5-3.* |
| Control edges | decided | `D.app.theme.edges` | `ap:lines` | Clear · Quiet: the controls' outline. A design cell (Theme · Mode). *source ThemeTable.Knob; cell theme-mode.* |
| Demo screen | decided |  | `ap:lines` | Opens the App tab's demo screen for lines and light (every outline, the light lines, the halos, the divider and the brush) in the Game view, in the four looks, over the wall picked: normal or a dark interior. Every row above restyles it at once. *options Normal wall · Dark interior; default "normal".* |
| Reading light | decided |  | `ap:lines` | Opens the Marks demo page: the light on the inner rim of the block being read, in its family's colour, fading from one block to the next. Its band and width are the theme's rim band and sweep arc; the options are on its option sheet. *options Normal wall; default "normal".* |
| Base line | decided |  | `ap:separators` | Level 1 of the separators: the plain line between rows and parts (lists, the time line, a ruler, a card section). Its opacity over the page. *cell theme-mode; range 0-1.* |
| Light line | decided |  | `ap:separators` | Level 2: a hair with a soft glow, strongest at the centre and gone at the ends; the default line between bars. The hair's opacity over the page; its glow follows in proportion. *cell theme-mode; range 0-1.* |
| Light line, fine | decided |  | `ap:separators` | Level 2, fine: the thinner light line, the seam between a top bar and its filters. The hair's opacity over the page; its glow follows in proportion. *cell theme-mode; range 0-1.* |
| Line with symbol: symbol | decided |  | `ap:separators` | Level 3 (and the important line's centre): the kit symbol between the two arms, in the colour of the part it sits in. *cell theme-mode; options Access · Anchor · Azulejo · Book open · Bridge · Church · Clock · Crack · Crown · Flag · Gone · Home · Key · Landmark · Music · Question · Route · Ruins · Ship · Star · Sun · Ticket · Tilde · Tower · Tree · Water; default "azulejo".* |
| Line with symbol: arms | decided |  | `ap:separators` | Level 3: the two arms either side of the symbol. Fade: they fade out to the ends. Solid: one even line to the ends. *cell theme-mode; options Fade · Solid; default "fade".* |
| Line with symbol: size | decided |  | `ap:separators` | Level 3: the symbol's size, in points. *cell theme-mode; range 12-32.* |
| Tile line: pattern | decided |  | `ap:separators` | Level 4: what the tile line draws. Tile row: a row of tiles. Mosaic: woven tesserae, four rows. Fine mosaic: two rows of round tesserae fading to the ends, light enough for long lists. A card's Divider Image, when set, replaces the pattern. *cell theme-mode; options Tile row · Mosaic · Fine mosaic; default "tile-row".* |
| Tile line: motion | decided |  | `ap:separators` | Level 4: Reveal: the tiles turn in one after the other as the line comes into view. Still: always whole. Drift: the pattern slides slowly sideways (a mosaic or a picture only; a tile row reveals instead). Reduce Motion shows it still. *cell theme-mode; options Reveal · Still · Drift; default "reveal".* |
| Tile line: tile size | decided |  | `ap:separators` | Level 4: the side of each tile of the tile row, in points. *cell theme-mode; range 12-32.* |
| Important line: motion | decided |  | `ap:separators` | Level 5: Draw: the curls and the line draw themselves in when the line first shows. Still: always whole. Reduce Motion shows it still. *cell theme-mode; options Draw · Still; default "draw".* |
| Important line: height | decided |  | `ap:separators` | Level 5: the height of the curls and the centre symbol's band, in points. *cell theme-mode; range 24-48.* |
| Demo screen | decided |  | `ap:separators` | Opens the Separators demo page (the five levels on a glass sheet and on the open ground) in the Game view, in the four looks, over the wall picked: normal or a dark interior. Every Separators row restyles it at once. *options Normal wall · Dark interior; default "normal".* |

##### 1.2.4 · Level 3 · Elements [D]

*level 3: the icons by function, then each element (discs, chevrons, buttons, fields, segmented, switch, slider, chips, time points, period keys, badge, progress) picks its surface and lines; disc sizes (the group colours are 1.2.1's)*

An element only picks a surface (depth, step, tone) and its lines; it never paints itself. The disc has seven states (disabled, light, normal, coloured, chosen, call to action, both). Its picks live in the theme per style and mode; an edit here restyles every element at once, the demo screens too.2.4).

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** U-CL-U3 · **Shown:** built
- **Parts, in order:** `ap:icons` Icons (U-ICONS-1) · `ap:elements` Buttons (new; U-CL-U3)
- **Unity:** TsIcons (icons by function); ButtonStateRule (disc states, picks) + ButtonStates.Wear on TsSurface; TsIconButton, TsChevron, TsButton, TsField, TsSegmented, TsSwitch, TsSlider, TsChip, TsStatusDot, TsPeriodKey, TsBadge, TsProgress; theme picks --ts-el-* and --ts-family-* (valores.md)
- **Test:** ElementsEditorNodeTests

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Icons (read only) | decided |  | `ap:icons` | Read only: every icon by its function (map, close, on the wall…), the drawing it shows and its family. A page asks for a function, never a drawing; normal and bold come from the same drawing. |
| Icon line (read only) | decided |  | `ap:icons` | Read only: the icon line per look, and the bold line a chosen or switched-on icon wears (the same drawing, a thicker line). |
| Icons page | decided |  | `ap:icons` | Opens the Icons page in the Game view, in the four looks: every function normal and bold, its pair and its loop, the disc states, the nav bar's line and the line symbols. *options Icons; default "icons".* |
| Use icon colour | decided | `D.app.icons.color` | `ap:icons` | Colour: every icon's closed shapes fill with its group's colour (a soft offset print), a chosen icon with a veil of its face, a call to action's with gold; state icons colour only their warning part; arrows and lines stay plain. Line only: one ink. One choice per Style (Playful colour, Premium line by default). *field app.icons:color; cell theme; options Colour · Line only.* |
| Show icon labels | decided | `D.app.icons.show_labels` | `ap:icons` | On: a short word under every icon button (Map, Save, Close…), the author's Label below when given, else the kit's word in the visitor's language. A button that already names itself keeps its own words. Off by default. *field app.icons:show_labels; default "false".* |
| Icon labels | decided | `D.app.icons.labels` | `ap:icons` | One Label per icon function, shown under the icon when Show icon labels is on. Empty: the kit's word. The drawing is named in each line's (i). |
| Playful's doodles in UI icons | later · M15 |  | `ap:icons` | W's kids kit as Playful's icon set. *Note: Designed in L15.* |
| Disc, normal | decided |  | `ap:elements` | The everyday round button: its surface. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Disc, light | decided |  | `ap:elements` | The light disc (sub-row keys, chevrons): a light face with no outline and a bold icon. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Disc, coloured | decided |  | `ap:elements` | A disc that belongs to a group (the bar to choose from): the face of a normal disc, its icon and label in the group's colour. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Disc, chosen | decided |  | `ap:elements` | A chosen disc: filled with the accent, or with its group's colour. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Disc, call to action | decided |  | `ap:elements` | The most important disc of the screen: its surface; the gold call-to-action line and glow come with it. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Disc, call to action and chosen | decided |  | `ap:elements` | The open Guide's disc: filled, with the gold call-to-action line and glow. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Path disc | decided |  | `ap:elements` | The path's disc (the edge arrow to a place off the screen): filled in the CTA gold, its icon dark. Pick a surface per theme and mode. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Chevron, accent line | decided |  | `ap:elements` | The chevron that opens from an accent line: a light disc, its icon in the accent. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Chevron, gold line | decided |  | `ap:elements` | The chevron that opens from a gold (call-to-action) line: a see-through disc with a gold ring and icon. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Button, main | decided |  | `ap:elements` | The main button with words: its surface (filled with the accent). Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Button, glass | decided |  | `ap:elements` | The glass button with words (outline buttons read as glass); a call-to-action button adds the gold line. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Button, tonal | decided |  | `ap:elements` | The tonal button with words: an opaque face. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Button, positive | decided |  | `ap:elements` | The positive button with words: filled with the success colour. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Field button | decided |  | `ap:elements` | The field that opens a list («All · 12»): its surface; open or chosen adds the chosen ring. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Field in a panel | decided |  | `ap:elements` | A text field inside a panel: its surface. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Segmented, well | decided |  | `ap:elements` | The well the segmented keys sit in. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Segmented, chosen key | decided |  | `ap:elements` | The chosen key of a segmented control (the others have no face). Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Switch, track off | decided |  | `ap:elements` | The switch's track when off. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Switch, track on | decided |  | `ap:elements` | The switch's track when on. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Switch, knob | decided |  | `ap:elements` | The switch's knob. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Slider, track | decided |  | `ap:elements` | The slider's track. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Slider, fill | decided |  | `ap:elements` | The filled part of the slider's track. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Slider, knob | decided |  | `ap:elements` | The slider's knob. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Chip | decided |  | `ap:elements` | A chip (filter or suggestion): its surface. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Chip, on | decided |  | `ap:elements` | A chip that is on (with its check). Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Time point | decided |  | `ap:elements` | A point on the timeline: its surface; chosen fills it and adds the ring, the call to action adds the gold line. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Status disc | decided |  | `ap:elements` | A notice's state on a disc (offline, info, done): its surface, filled with the state's colour, the icon in the light ink. Pick a surface per theme and mode. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Period key | decided |  | `ap:elements` | The key that names a period on the timeline. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Period key, chosen | decided |  | `ap:elements` | The period key when chosen. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Badge, strong | decided |  | `ap:elements` | The strong badge: its surface. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Progress, track | decided |  | `ap:elements` | The progress bar's track. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Progress, fill | decided |  | `ap:elements` | The filled part of the progress bar. Pick a surface per theme and mode; its lines (call to action, chosen ring) stay as decided. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Disc size, small | decided |  | `ap:elements` | The small disc's size, in points. *cell theme-mode; range 24-48.* |
| Disc size, medium | decided |  | `ap:elements` | The medium disc's size, in points. *cell theme-mode; range 32-56.* |
| Disc size, large | decided |  | `ap:elements` | The large disc's size, in points. *cell theme-mode; range 44-72.* |
| Disc label gap | decided |  | `ap:elements` | The gap between a disc and its label, in points. *cell theme-mode; range 0-8.* |
| Timeline point | decided |  | `ap:elements` | The size of a timeline's unchosen point, in points. *cell theme-mode; range 8-24.* |
| Ring mark | decided |  | `ap:elements` | Opens the Marks demo page: the status ring, solid, dashed or dotted, large or small, in a status colour or the wall's own (a place's condition on its card). Its line is a share of its side; the options are on its option sheet. *options Normal wall; default "normal".* |
| Demo screen | decided |  | `ap:elements` | Opens the App tab's demo screen for elements (discs, chevrons, buttons, fields, segmented, time points, period keys, the bar) in the Game view, in the four looks, over the wall picked: normal or a dark interior. Every row above restyles it at once. *options Normal wall · Dark interior; default "normal".* |
| Element sheets | decided |  | `ap:elements` | Opens a sheet of elements in the Game view, in the four looks: the disc's states (light, normal, coloured, chosen, call to action, both, disabled), its sizes and the two chevrons; or the controls page (segmented, switches, slider, buttons, chips). *options Disc states · Controls; default "disc-states".* |

##### 1.2.5 · Level 4 · Components [D]

*level 4: the bars and rows (top bar, search, filters, sub-row, command rows, navigation) and the messages and Guide (notices, Guide panel, chat, choices, Mini, transfers, balloon) pick their surfaces; the bars' sizes; the helpers (direction chevrons and their edge light, the beacon)*

A bar, a row or a message only picks a surface (depth, tone, step) and its lines for each of its parts; the elements inside keep their own picks. Its picks and sizes live in the theme per style and mode; an edit here restyles every component at once, the demo screens too.

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** M2.0 · **Shown:** built
- **Parts, in order:** `ap:bars-rows` Bars and rows (new; U-CL-U4A) · `ap:messages-guide` Messages and Guide (new; U-CL-U4B) · `ap:helpers` Helpers (new; U-KIT-HELPERS-1)
- **Unity:** ComponentPicks (theme picks --ts-cmp-*, valores.md) worn by TsSurface.Wear; TsTopBar, TsFilterPanel, SubRowView, TsTimeline, TsCommandRows, TsTransport, TsNavBar; sizes --ts-navbar-*, --ts-commands-*; ComponentPicks.MessageTokens (theme picks --ts-cmp-*, valores.md) worn by ComponentPicks.Wear; TsNotice, TsBubble, TsChoice, TsMini, TsProgress, FullBalloonView, TsOpenRow; the pin face derived by FullBalloonRule.PinFace; Helpers.Show (Services/Ui/Components/Helpers) builds every helper, HelperLookRule times it; app/helpers.json (AppHelpersSettings)
- **Test:** ComponentsEditorNodeTests

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Top bar, fade below the content | decided |  | `ap:bars-rows` | How far the top bar's one gradient reaches below its last row (the row, the large title, the search or the filters), in points; the gradient runs from the top of the bar's container to there. *cell theme-mode; range 0-48.* |
| Top bar discs | decided |  | `ap:bars-rows` | The top bar's discs (close, back, map, the right-hand buttons) at rest: their surface. Pick a surface per theme and mode; chosen, call-to-action and coloured discs keep the elements' picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Search bar | decided |  | `ap:bars-rows` | The search bar over the camera: its surface. Pick a surface per theme and mode; its filter is a bare icon, no disc. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Search discs | decided |  | `ap:bars-rows` | The discs beside the search bar at rest: their surface. Pick a surface per theme and mode; chosen, call-to-action and coloured discs keep the elements' picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Filters panel, body | decided |  | `ap:bars-rows` | The filters panel's outer body (its title above the inner box). Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Filters panel, inner box | decided |  | `ap:bars-rows` | The filters panel's inner box: the segmented control, the kinds, the periods and the order. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Page panel over the wall | decided |  | `ap:bars-rows` | A page's panel over the wall (a Media item's plate and panel): pick a surface per theme and mode so its words read at 5:1 or more; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Sub-row, body | decided |  | `ap:bars-rows` | The sub-row's body under a card's bar. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Sub-row, period well | decided |  | `ap:bars-rows` | The well that holds the period keys, in the sub-row and in the filters panel. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Sub-row, day line | decided |  | `ap:bars-rows` | The second line under the chosen period key (its days), in the sub-row and in the filters panel. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Command rows, item tier | decided |  | `ap:bars-rows` | The upper tier that holds the item's own commands (play, back, forward). Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Command rows, item tier height | decided |  | `ap:bars-rows` | The upper tier's height, in points. *cell theme-mode; range 36-64.* |
| Command rows, disc size | decided |  | `ap:bars-rows` | The size of the command discs, in points. *cell theme-mode; range 28-48.* |
| Command rows, play size | decided |  | `ap:bars-rows` | The size of the play disc, in points. *cell theme-mode; range 36-56.* |
| Command rows, lower row height | decided |  | `ap:bars-rows` | The lower row's height, in points. *cell theme-mode; range 36-56.* |
| Command rows, call to action size | decided |  | `ap:bars-rows` | The size of the call-to-action disc at the lower row's end, in points. *cell theme-mode; range 32-56.* |
| Command rows, gap | decided |  | `ap:bars-rows` | The gap between the two tiers, in points. *cell theme-mode; range 0-16.* |
| Navigation, body | decided |  | `ap:bars-rows` | The body of the navigation bars (the main bar and the card's bar), along its shape. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Navigation, bar height | decided |  | `ap:bars-rows` | The navigation bar's height, in points. *cell theme-mode; range 44-72.* |
| Navigation, chosen disc | decided |  | `ap:bars-rows` | The chosen item's disc, in points. *cell theme-mode; range 36-64.* |
| Navigation, icon size | decided |  | `ap:bars-rows` | An item's icon, in points. *cell theme-mode; range 16-28.* |
| Navigation, guide size | decided |  | `ap:bars-rows` | The guide's picture in the card's bar, in points. *cell theme-mode; range 28-48.* |
| Navigation, label gap → app.design-system.elements | decided |  | `ap:bars-rows` | Reference: the gap between an item's icon and its word is the discs' label gap (Elements), one home for every disc. |
| Navigation, highlight rise | decided |  | `ap:bars-rows` | How far the highlight disc rises above the bar, in points. *cell theme-mode; range 0-24.* |
| Navigation, highlight size | decided |  | `ap:bars-rows` | The highlight disc's size, in points. *cell theme-mode; range 36-64.* |
| Navigation, cradle half-width | decided |  | `ap:bars-rows` | Half the width of the cradle the bar sinks into under the chosen disc, in points. *cell theme-mode; range 30-90.* |
| Card bar sections → card.sections | decided |  | `ap:bars-rows` | Reference: the card's bar shows one item per section; the sections, their order and their words are the card's (Sections). |
| Navigation bar · Deformation | decided | `D.app.components.navBar.depth` | `ap:bars-rows` | How the bar's edge bends under the chosen button, from -1 to 1. -1 (the default): it sinks into a cradle round the chosen button's disc. 0: the bar stays flat. 1: it rises into a bell round the disc. Only the chosen button bends the bar; the lit button never does (it is bigger and lit instead). Both bars wear it: the action bar and the card's bar of sections. *field app.design:components.navDepth; range -1-1; default -1.* *Note: Decided NB-18..20 (one signed slider, sink by default). Unity: TsNavBar.AppDepth, read by MainScreenHost and the card's NavBarView.* |
| Navigation bar › Highlight | decided | `D.app.components.navBar.highlight` | `ap:bars-rows` | One button can be lit as the more important one: a disc with volume, a little higher than the row (the action bar lights the guide's star). It is a look, not a selection: no button is chosen until the visitor taps it or is on its page; a chosen button shows its ring on top of the light. None: every button is the same. *field app.design:components.navHighlight; options One button · None; default "one".* *Note: Built in the Lab (V7m): components/nav.js navBar highlight. Unity: TsNavBar.Highlight.* |
| Navigation bar › Highlight look | decided | `D.app.components.navBar.hiLook` | `ap:bars-rows` | Lit and raised (recommended): the lit disc stands a little higher than the row. Lit only: the same disc at the row's height. Either way the lit item wears the CTA light (the gold glow), never the Selected accent alone. *field app.design:components.navHiLook; options Lit and raised · Lit only; default "raised".* *Note: Built in the Lab (V7m): components/nav.js navBar hiLook. Unity: TsNavBar.Look.HiLook.* |
| Sub-row › Well | decided | `D.app.components.wellLook` | `ap:bars-rows` | The look of the open Sub-row's well: Raised (the default: the lightest surface on the bar's glass) · Sunk (pressed into it) · Glow (an accent rim). Every Sub-row in the app takes it unless a screen sets its own. *field app.design:components.wellLook; options Raised · Sunk · Glow; default "raised".* |
| Sub-row › Period keys | decided | `D.app.components.periodLook` | `ap:bars-rows` | The look of the period keys over the time dots: Raised (the default) · Glow and underline · Outline. The keys stand 2 pt apart; the dots are 22 pt, the chosen one in the accent, the moment in the wall's gold. *field app.design:components.periodLook; options Raised · Glow and underline · Outline; default "raised".* |
| Demo screen | decided |  | `ap:bars-rows` | Opens the App tab's demo screen for bars and rows (the top bar with its search, the filters panel, the card's bar) in the Game view, in the four looks, over the wall picked: normal or a dark interior. Every row above restyles it at once. *options Normal wall · Dark interior; default "normal".* |
| Components page | decided |  | `ap:bars-rows` | Opens the page of the bars and rows the demo screen lacks (the command rows, the sub-row's lines, the main bar) in the Game view, in the four looks. *default "components".* |
| Top bar, with filters | decided |  | `ap:bars-rows` | Opens the top bars page in the Game view, in the four looks: the top bar alone, with a second line, with three buttons, with its search, and with its filters inside under the light line. *default "top-bars".* |
| Notice plate | decided |  | `ap:messages-guide` | The system notice's plate (an app state: offline, storage full, a download waiting); its status disc and its buttons are Elements'. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Toast plate | decided |  | `ap:messages-guide` | A short message's plate, the one that shows for a moment and goes by itself. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Guide panel body | decided |  | `ap:messages-guide` | The Guide panel's body, around the guide's words, its chips and its asks. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Guide panel chips | decided |  | `ap:messages-guide` | The suggestion chips on the Guide panel (TRY ASKING). Pick a surface per theme and mode; a neutral plate keeps them apart from the lit panel. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Chat: visitor bubble | decided |  | `ap:messages-guide` | The visitor's bubble in the guide's chat. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Chat: Azu bubble | decided |  | `ap:messages-guide` | The guide's bubble in the chat; the phrase being read lights up inside it. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Choice card | decided |  | `ap:messages-guide` | A choice card the visitor has not chosen. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Choice card chosen | decided |  | `ap:messages-guide` | A choice card once chosen. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Mini body | decided |  | `ap:messages-guide` | The guide's mini player: the small bar that stays while the visitor walks. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Transfer plate | decided |  | `ap:messages-guide` | A transfer's plate: a download or an upload with its progress. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Transfer action | decided |  | `ap:messages-guide` | The Transfer's one action (Download, Try again, Remove). Pick a surface per theme and mode: a filled pill on the plate, its words keep the best contrast. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Balloon body | decided |  | `ap:messages-guide` | The On-tap balloon's body; its colour comes from the place's group. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Balloon label tape | decided |  | `ap:messages-guide` | The tape the balloon's name sits on. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Pin face | decided |  | `ap:messages-guide` | Derived, not a surface: a pin's face takes its group's one hue; this value (hsv S V) sets that hue's saturation and brightness per theme and mode. Shown here; it lives in the theme. *cell theme-mode.* |
| Open row plate | decided |  | `ap:messages-guide` | An open row's plate: a row that opens in place to show more. Pick a surface per theme and mode; the elements inside keep their own picks. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Animate icon disc | decided |  | `ap:messages-guide` | The disc under an Animate icon over the wall. Pick a surface per theme and mode; the darks want an opaque dark face. *cell theme-mode; options Raised n1 · Raised n2 · Raised n3 · Raised light · Raised auto · Raised n2 chosen · Raised n3 chosen · Raised auto chosen · Raised n1 call to action · Raised n1 inverse · Flat · Flat chosen · Sunk · Sunk chosen.* |
| Toast and banner › App-state notices | decided | `D.app.components.message.notice` | `ap:messages-guide` | How a notice about the app itself looks (offline, a slow network, back online, the pack offer): a solid inverse plate (dark in light mode, light in dark mode), sans, straight, never glass, docked under the search, so it never reads as a place's label. Status disc (the default): the status icon in a round disc of its colour. Edge strip: its colour down the left edge and on the icon. Icon tile: the icon in a small square of its colour. *field app.design:components.notice; options Status disc · Edge strip · Icon tile; default "disc".* |
| Aurora | decided | `D.app.materials.glass.aurora` | `ap:messages-guide` | On (the default) · Off: the guide's Live panels carry slow lights behind the words, warm in light mode, the aurora in dark; capped so the words keep 7:1; never on another panel. *field app.design:components.aurora; options On · Off.* |
| Live light | decided |  | `ap:messages-guide` | How the guide's Live panels move: Comet (a gold light runs round the edge, faster while it thinks), Still (the lights stand, the edge stays lit) or Off (the CTA light only). Reduce Motion always stands still. *field app.design:components.liveLight; options Comet · Still · Off; default "comet".* |
| Messages page | decided |  | `ap:messages-guide` | Opens the App tab's page of messages and the guide (the notice, the Guide panel, the chat, the choices, the mini, the transfers, the balloon, the small parts) in the Game view, in the four looks. Every row above restyles it at once. *default "messages".* |
| Place float | decided |  | `ap:messages-guide` | Opens the float a place opens on the wall when it is tapped (On tap) in the Game view: the balloon form, its words on the body, its keys on their strings with their tapes, the picture balloon and the knot. The panel form is the same part on a picture; the Balloon body and Balloon label tape rows above restyle it. *default "place-float".* |
| Place float, eyebrow lines at most | decided |  | `ap:messages-guide` | How many lines the eyebrow may take on the float; past it, its last «·» part drops whole (never a cut word). 2 by default. One value for every look. *range 1-3.* |
| Place float, eyebrow width share | decided |  | `ap:messages-guide` | The eyebrow's widest line as a share of the balloon body, so it wraps inside the balloon's round top. One value for every look. *range 0.5-1.* |
| Place float, body sway cap | decided |  | `ap:messages-guide` | How far, in degrees, the closed balloon body may lean on its string. One value for every look. *range 0-20.* |
| Place float, balloon body height | decided |  | `ap:messages-guide` | The balloon body's height in pt (its width is the On tap balloon width, --ts-ontap-balloon-w). Words that do not fit drop whole parts: the subtitle's last part first. One value for every look. *range 180-260.* |
| Place float, picture over the words | decided |  | `ap:messages-guide` | On the panel, how much of the picture shows over the words, in pt. One value for every look. *range 80-160.* |
| Place float, picture balloon | decided |  | `ap:messages-guide` | The picture balloon's size in pt, on the balloon form. One value for every look. *range 60-110.* |
| Place float, subtitle inset | decided |  | `ap:messages-guide` | The subtitle's inset each side inside the balloon body, so its lines stay inside the narrowing balloon. One value for every look. *range 0-32.* |
| Place float, knot | decided |  | `ap:messages-guide` | The knot's radius where the strings meet, in pt. One value for every look. *range 1-6.* |
| Direction chevrons, run length | decided | `D.app.helpers.run_length` | `ap:helpers` | How many chevrons light one after the other in the direction run (the phone's, the visitor figure's on the floor, and the guide to a place off screen). 2 by default: short, so a piece can sit at the screen's edge; 3 for games and tours with room; 5 reads as a runway. *field app.helpers:run_length; range 1-5; default "2".* |
| Edge light | decided | `D.app.helpers.edge_light` | `ap:helpers` | The gold light at the screen's edge where the direction run points. Ellipse: a soft ellipse centred on the run. Rim: the edge of the camera's free area, lit toward the run. Both breathe with the run and pass under the search, the dock and the bars. *field app.helpers:edge_light; options Ellipse · Rim; default "ellipse".* |
| Helpers page | decided |  | `ap:helpers` | Opens the Helpers page in the Game view, in the four looks: the direction run at each edge and a corner, with the dock open, the phone run, run lengths 1, 2, 3 and 5, both edge lights, the beacon on the mini-plan, and the Calm and Reduce motion still forms. *options Normal wall · Interior wall; default "normal".* |
| Pointer arrow | decided |  | `ap:helpers` | Shows the 3D pointer arrow on the running wall in its eight directions (left, right, up, down, the diagonals, toward and away): an extruded arrow with two echo copies lit one after the other, its wide face turned to the camera, leaning 30 degrees when it points toward or away from the visitor, a soft shadow on the wall. Premium draws it fuller, close to Playful. Needs Play mode. |
| Visitor figure | decided |  | `ap:helpers` | Each press shows the next way of the visitor figure on the running wall (left, right, closer, back, a diagonal, then the arrival): a ring with a pointer standing at the foot of the camera's free area, the green chevrons lying on the floor in real perspective toward where the visitor should walk. On arrival the figure turns gold, a gold check rises, then all of it goes. Needs Play mode. |
| Visitor figure, size | decided | `D.app.helpers.figure_size` | `ap:helpers` | The visitor figure's height on the screen, the same at any distance: Small 36 pt, Medium 44 pt, Large 56 pt. Medium by default; Large for walls seen from far, Small for busy screens. *field app.helpers:figure_size; options Small · Medium · Large; default "m".* |
| Move arrows | decided |  | `ap:helpers` | Each press shows the selected piece's move arrows from the next view (head-on, then 45 degrees to the side): six 3D arrows, the same arrow as the visitor figure's, left and right and up and down against the piece's edges, front and back from its centre; front vivid blue, back a ghost blue; an axis that points at the camera turns about 15 degrees to the diagonal so it stays readable. Needs Play mode. |
| Wall highlight | decided |  | `ap:helpers` | Each press shows a region on the wall by the App tab's one frame (1.2.7 Show frame), drawn flush on the wall with a thicker line than on screen, so it reads on the tiles: the gold corners with their dark line over a faint gold glow fly in and click, one white light runs round the edge once, then the corners breathe. No forms to pick, and nothing dims the wall around it; Reduce motion shows the corners still. Needs Play mode. |

##### 1.2.6 · Level 5 · Pages and templates [D]

*six generic skeletons a page picks: each its zones (a pick of 1.2.5 / 1.2.2, On or Off) and its effects by role*

A tab shared by every style, beside Materials and Effects: the structure is the same in every style; the style dresses it and gives the effects' defaults. A page picks a template (the Detail Card Sheet page; a story, a block's page and a term Full page with hero; Explore and You List page; Settings Form page; the AR screen AR screen).

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** M2.1 · **Shown:** built
- **Parts, in order:** `ap:tpl` Page templates (M2.1) · `ap:item` Item page (new; U-KIT-ITEM)
- **Unity:** TsScreen forms page/paper/sheet/over (Kit/Page/TsScreen) + PageView; gallery TplSheet/TplFull/TplList/TplForm/TplAr
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Templates (list) | decided | `D.app.templates` | `ap:tpl` | Sheet page, Full page with hero, List page, Carousel page, Form page, AR screen: each its name, every zone On or Off with its part, its entry, page open and close, hero parallax, list entry, and the pages that use it; + New template. |
| Item page › Item bar | decided | `design.json › templates.item_page.item_bar` | `ap:tpl` | Where the item page's Item bar stands: Bottom (in the card bar's place, the default), Top, or Arrows only (‹ n of 12 › without thumbnails). One place for every item page (Media, Stories, Games). *options Bottom · Top · Arrows only; default "bottom".* *Note: Decided MD-247, MD-304. Unity: TsItemBar (Services/Ui/Components/Page); the setting is read when the item page is built (U-MD6b part 2).* |
| Sheet page (read only) | decided |  | `ap:tpl` | Read only: the page in a sheet. Its head on the Panel bar Opaque (close, the name over the path, the Screen \|\| Wall disc, back), one head row (the page's filters or its controls) and the content. On the screen the row sits flush under the head. In the world the head stays on top; the dock's head is the Top bar In panel (no title): the row held, and the open filters under line A, the dock rising to Half and back. *Note: Decided MD-226, MD-257, MD-264, MD-278, MD-337. With no world host yet (U-MD10) the disc shows the page on the wall the card's way (MD-599).* |
| Formats · the tablet layout (read only) | decided |  | `ap:tpl` | Read only: phone or tablet, portrait or landscape, from the screen's size (shortest side 600 or more: a tablet; wider than tall: landscape); each format's tokens (the reading column, the side sheet, the bar's width, the columns, the search's width) lay the shell out for it; the safe area through SafeAreaHelper. *source FormatRule.* *Note: Lab: D.theme.formats + screen/formats.css (round L2e); the four formats printed in design_review/l2e/.* |
| Panel bar (read only) | decided |  | `ap:tpl` | Read only: the bar at the top or the foot of a page, a panel or the dock. Top bar surfaces, chosen on their own by what is under the bar: Page (the sheet's own colour, flat at the top bar's max opacity down to the middle of its lowest line, then smooth to nothing just under it; no shadow under the bar) or Over a picture (no band: dark round buttons and a dark capsule for the title, with a light veil under the phone's status line). Other surfaces: Opaque (the page's own colour: the dock's head and the full pages'), Glass (the band) and Gradient (a bottom bar's fade). Forms: the Top bar (✕ or ‹ at the left, the title over the path, one or two round buttons at the right; the other place plain, lit as an option) or a row it carries (the item page's head). |
| The path (read only) (read only) | decided |  | `ap:tpl` | The way back through the pages opened this visit, under every page's title off the main screens: it starts with where the visitor started (the main screen, Explore or You), then the place, «…» for the pages between, and the page before. Always shown. ‹ goes one page back (a long press opens the list), a tap on the path opens «Path history» (the current page, then the previous pages), ✕ goes back to where it started. When the line is short it drops whole names, never half a word: «Home › … › previous page»; the pages in the middle go first, Home and the page before always stay, and only when the page before does not fit whole does it end in «…». At most 20 pages, the start kept; this visit only. *Note: Decided NB-60..89, MD-539/540. Unity: PathLineView + PathListView in Services/Runtime/Ui/Path (the router's path, AppShell); under the Panel bar: every page's head carries it (MD-482, 553).* |
| Item bar (read only) | decided |  | `ap:tpl` | Read only: the item page's bar, in the place and at the height of the card's bar (66 pt), on the Navigation bar's frame: the Guide button first, then the list's thumbnails (the open one ringed in the accent, each with its kind's mark), then «3 of 12» (a filtered list counts only its own: «2 of 5»). A swipe goes to the next item, a tap on a thumbnail opens it; at the ends it stops (no wrap). |
| States › Empty (read only) | decided |  | `ap:tpl` | Read only: what a page shows when its target is not there yet. Form Coming soon: the theme's illustration, the light gold pill «Coming soon», the title, one line and the ways on (a main button, Back). Serves the Media and any target not yet published. |
| Countdown pill (read only) | decided |  | `ap:tpl` | Read only: a ring that empties over the seconds, "Closes in N" and Keep open. It goes at the end, on Keep open or on any tap in its panel. Under Reduce motion only the number shows. |
| Sheet › Free height (read only) | decided |  | `ap:tpl` | Read only: the dock rests anywhere between Peek (3 cm) and half the screen where the finger leaves it; a flick snaps to a stop; pulled under 0.6 x 3 cm it closes. A tap on its handle toggles the block's height and half; each block's height is kept for the visit. Its thin head: a 12 pt grab zone and one 40 pt row (filters, or the page's controls with the 3 pt progress edge), the content at 60 pt. *Note: Decided MD-164, MD-191, MD-264, MD-266, MD-267, MD-309, MD-400.* |
| The card-only parts → card.card-controls | decided |  | `ap:tpl` | Navigation bar, Open Row, section opener, block frame, page foot, Next up: reference rows to 4.1, 4.2 and 4.6. |
| Map | later · M9 |  | `ap:tpl` | A shared map component (moved up from 4.3's element look); waits on Unity's map engine. |
| Demo screen | decided |  | `ap:tpl` | Opens a level-5 page template (sheet, full page, list, form, AR screen) of the component gallery in the Game view, in the four looks. *options Sheet · Full page · List · Form · AR screen; default "sheet".* |
| Item block, smallest | decided |  | `ap:item` | The item block's smallest height on an item page, in cm on the screen: the description panel never covers more, so the item always shows whole. One value for every look. *range 3-6.* |
| Panel, hides under | decided |  | `ap:item` | Let go with the description panel lower than this, in cm, and it hides: only the ⌃ stays to bring it back. A flick down hides it too. One value for every look. *range 0.5-2.* |
| Magnet reach | decided |  | `ap:item` | Let go this near the item's natural base, in cm, and the divider snaps to it (half as near to the top: the panel's highest). Elsewhere the divider stays where it was let go; a flick up takes the panel to its highest. Under Reduce motion the snaps are instant. *range 0.2-1.5.* |
| Full view, commands' seconds → app.design-system.media-kit.item-full-controls | decided |  | `ap:item` | Full view is a state of the item page, not a page on the path: the commands show for the client's seconds (Media: 1.2.9's row), then only ⌃ and the head's ‹ stay; a touch brings them back. ‹, the Full button and the phone's back leave it, and the page comes back as it was (panel height and scroll). |
| Item page demo | decided |  | `ap:item` | Opens the item page skeleton with demo data in the Game view, in the four looks, at the picked moment: at rest, dragged, the panel at its highest or hidden with ⌃, full view with its commands and after their seconds, the play list's first playing, a numbered point open, the item laid in the world (a stand-in world without a wall; on the running wall: 1.2.8 › The item page in the world). *options At rest · Dragged · Panel highest · Panel hidden · Full, commands · Full, after the seconds · Animate playing · A point open · Item in the world; default "rest".* |
| Scroll page in the world (read only) | decided |  | `ap:item` | Opens the page bars demo in the Game view at the scroll page in the world (U-MD11): in a dock over a stand-in wall, the page's skeleton prints its first row through the world door, a scroll prints the rows past its edge; on the running wall: 1.2.8 › The gallery on the wall. |

##### 1.2.7 · Effects and motion [D]

*the shared library: motion, sound and haptic presets with their Reduce Motion forms, each role's default effect, and the moving kit parts (Azu, the show frame, the demo hand)*

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** M2.0 · **Shown:** built
- **Parts, in order:** `ap:motion` Motion · `ap:celebrate` Celebration (new; U-KIT-HELPERS-3) · `ap:gestures` Gestures (new; U-KIT-GESTURE) · `ap:fxdef` Effect defaults (M2.0) · `ap:wall-life-kit` Wall life kit (new; U-LIFE-KIT-1)
- **Unity:** UiMotion.Enter/Exit(el, preset); MotionService; UiCueService + IHaptics over app/design.json cues (UiCueSettings)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Motion (list) | decided | `D.app.effects.motion` | `ap:motion` | Every motion preset once: its family, duration and ease tokens, its Reduce Motion form and where it is used; a ▸ each; + New motion (a copy). |
| Snap in place | decided | `D.app.helpers.celebrate.snap` | `ap:celebrate` | What a piece does when it lands in its place on the wall. Rim: it settles, a gold glow swells behind it, a light runs once round its edge, a wave spreads on the wall, then sparks (Premium) or stars (Playful) and a small check in its corner, 1.2 s, a light vibration. Seal: the gold seal drawn round it with a shine and "In place". Burst: confetti in the role colours and "Yes!". Off: the sound and vibration only. Snapping it again later plays the soft form, the light run and the check, with a light vibration and no sound; a piece flying back after the wall is found again gets none. Under Reduce motion: the still glow and the check (a re-snap: the still check only). *field app.helpers:celebrate.snap; options Rim · Seal · Burst · Off; default "rim".* |
| Game goal | decided | `D.app.helpers.celebrate.goal` | `ap:celebrate` | What a game shows when a level or a game is done. Stars: a panel on the kit's plate, "Well done!", the stars the game gives (0 to 3) popping one after the other with sparks and slow gold rays behind. Medal: a gold medal spinning in with a short shower, rays behind and "Route complete!"; it is always the form for a route or a tour done, which has no score. Confetti: confetti over the screen and "Well done!". Every form carries the game's action in the CTA (Next) and stays until it is pressed or Back is; a tap on it never reaches the wall behind. Under Reduce motion: the still panel, stars and medal. *field app.helpers:celebrate.goal; options Stars · Medal · Confetti; default "stars".* |
| Celebration page | decided |  | `ap:celebrate` | Opens the Celebration page in the Game view, in the four looks: every form held at a key moment (Rim at 0.3, 0.6 and 0.9 s, the soft re-snap, Seal, Burst, the stars 3 and 1 of 3, the Medal, Confetti) and the Reduce motion still forms, with the Stars part from 0 to 3. *options Normal wall · Interior wall; default "normal".* |
| Play a form | decided |  | `ap:celebrate` | Plays one form on the running wall: a snap form lays a piece on a place and celebrates it when it snaps; a goal form shows its panel over the screen until Next. Beside it: the form's particles against the phone budget (at most 4 draw calls and 40 particles a celebration, no full-screen flash). Needs Play mode. *options Rim · Re-snap · Seal · Burst · Stars 3 · Stars 1 · Medal · Confetti.* |
| Gestures page | decided |  | `ap:gestures` | Opens the Gestures page in the Game view, in the four looks: a strip that a sideways drag moves (an up or down drag still scrolls the page), a size key that follows the finger at once, a picture that two fingers or Ctrl + wheel enlarge and one finger then moves (a double tap puts it back), and a token that a hold lifts and carries (a drag before the hold scrolls). Its first line says the thresholds every gesture shares: read only. |
| Sound (list) | decided | `D.app.effects.sound` | `ap:motion` | The named UI sounds: the file, its own volume (under the app's), where it is used; ▸; + New sound. |
| Haptic (list) | decided | `D.app.effects.haptic` | `ap:motion` | The named haptic patterns in ms; ▸; + New haptic. |
| Comet (read only) | decided |  | `ap:motion` | Read only: the App tab's one comet -- a sharp gold head and a tail that fades -- and who uses it: the Live edge of the guide's panels, Azu's trail when he jumps, the read-along's tail. |
| Under Reduce Motion | decided | `D.app.motion.reduced` | `ap:motion` | What still moves when the visitor asks for less motion: a fade, or nothing. *field app.design:motion_reduced; options Fades · Cuts; default "fade".* |
| Sound and haptics → app.sound-and-haptics | decided |  | `ap:motion` | Reference: every cue (its sound, its haptic) and their channels are 1.4 Sound and haptics'. |
| Effect per role (list) | decided | `D.theme.styles[].effects` | `ap:fxdef` | One line per role (Content enters, A panel enters, A list enters, Something leaves, A press, Attention, A page opens, A carousel turns, Parallax, Tap sound, Open sound, Success sound, Press haptic, Success haptic): the style's preset from the library, one cell per style (the scope bar's Theme picks the style it wears). Each line offers only its own shelf (an entrance the entrances, a sound the sounds); a dot marks a pick of the style's own. Every button, panel, page and screen plays its role, so one pick restyles them all at once. Defaults: Glass calm (Rise, Dim and shrink, Tick), Balloons bouncy (Bounce in, Lip down, Pop). |
| Avatar button (read only) | decided |  | `ap:motion` | Read only: the guide's one button everywhere (the guide panel's head, the bar, floating at half screen, the Mini): the chosen mascot's face, a ring with the tour's time and a badge with what a tap does (play, pause, stop). Sizes S, M, L; states CTA, Talking, Paused, Listening, Thinking, Out (Azu is elsewhere: the app's ✦ in ink with the ring), plus Selected (the accent behind the face). The gold CTA light stays in every state; the voice moves the ring's width and the face's scale; under Reduce motion it stays still. |
| Show frame (read only) | decided |  | `ap:motion` | Read only: the App tab's one highlight, on the screen and on the wall: four gold corners with a dark line, 28 % of the shorter side (12-26 pt), 44 pt on a point, over a faint gold glow; a new one flies in and clicks, one white light runs round its edge, then the corners breathe; nothing dims around it; Reduce motion shows the corners still. A small detail zooms in by one factor (at most 4x); a soft close after 1.2 s. Used by the card, the 3D model, a chosen point, a piece's spot and the wall. How the guide uses it: 7.2 Focus. |
| Demo hand (read only) | decided |  | `ap:motion` | Read only: the see-through hand that shows the visitor's own way to something: it glides in from about 1.4 cm away from the side that covers no words being read, presses, leaves a soft grey ring and taps the real control; a scroll shows a small pill that bobs the way the page moves. Under Reduce Motion only the ring and the tap. Who uses it: tours, the live guide's shows, Show me, the Lay it on the wall game's hints. On or off: 7.2 The hand shows the way. |
| **Light** | decided |  | `ap:wall-life-kit` | The wall's own light: lamps, windows and the highlight's sweep. One value in the four looks. |
| › Light colour | decided |  | `ap:wall-life-kit` | The colour of every light on the wall (lamps, windows, the sweep, the reveal front): additive, so it reads on the darker tiles. One value in the four looks (--ts-mat-life-light). |
| › Light strength | decided |  | `ap:wall-life-kit` | How bright a light is at its peak (0 off, 1 full); lamps breathe below it. One value in the four looks (--ts-mat-life-light-peak). *range 0-1.* |
| › Halo size | decided |  | `ap:wall-life-kit` | A lamp's or a window's glow radius, in cm on the wall. One value in the four looks (--ts-mat-life-halo-cm). *range 0.5-10 cm.* |
| › Light pool | decided |  | `ap:wall-life-kit` | The width of the pool a lamp throws on the wall below it, in cm. One value in the four looks (--ts-mat-life-pool-cm). *range 1-15 cm.* |
| › Sweep time | decided |  | `ap:wall-life-kit` | How long the light takes to run once across a highlighted or painted part. One value in the four looks (--ts-mat-life-sweep-s). *range 0.5-6 s.* |
| › Lamp step | decided |  | `ap:wall-life-kit` | The pause between one lamp lighting and the next (never faster than 3 a second). One value in the four looks (--ts-mat-life-lamp-step-s). *range 0.1-1.5 s.* |
| **Colour and edge** | decided |  | `ap:wall-life-kit` | How colour comes back to the tiles (A cor volta, Pintar): the palette by role and the front that carries it. |
| › Colour strength | decided |  | `ap:wall-life-kit` | How far the colour comes back (0 the tiles as they are, 1 full colour). One value in the four looks (--ts-mat-life-colour). *range 0-1.* |
| › Role fill | decided |  | `ap:wall-life-kit` | How much a role's colour (water, trees, sky) fills the light glaze, not only the painted strokes. One value in the four looks (--ts-mat-life-fill). *range 0-1.* |
| › Picture light kept | decided |  | `ap:wall-life-kit` | How much of the picture's own light the colour keeps, so the brush marks still read (0 = flat colour). One value in the four looks (--ts-mat-life-paint-light). *range 0-1.* |
| › Light glaze | decided |  | `ap:wall-life-kit` | The colour the light glaze turns to. One value in the four looks (--ts-mat-life-ground). |
| › Land | decided |  | `ap:wall-life-kit` | The mid colour of strokes outside any role (land, hills, buildings). One value in the four looks (--ts-mat-life-paint). |
| › Water | decided |  | `ap:wall-life-kit` | The mid colour inside a shape whose role is river. One value in the four looks (--ts-mat-life-water). |
| › Trees | decided |  | `ap:wall-life-kit` | The mid colour inside a shape whose role is tree, and the falling leaves. One value in the four looks (--ts-mat-life-leaf). |
| › Sky | decided |  | `ap:wall-life-kit` | The mid colour inside a shape whose role is sky. One value in the four looks (--ts-mat-life-sky). |
| › Ink | decided |  | `ap:wall-life-kit` | The colour the darkest strokes turn to. One value in the four looks (--ts-mat-life-ink). |
| › Front width | decided |  | `ap:wall-life-kit` | The width of the reveal's moving front, and the soft edge of every effect's shape, in cm. One value in the four looks (--ts-mat-life-edge-cm). *range 0.2-5 cm.* |
| › Front light | decided |  | `ap:wall-life-kit` | How bright the front glows as it passes; also the river's glints and the highlight's warmth. One value in the four looks (--ts-mat-life-edge-light). *range 0-1.* |
| › Front grain | decided |  | `ap:wall-life-kit` | How irregular the front is (0 a clean circle, 1 ragged like wet paint). One value in the four looks (--ts-mat-life-edge-grain). *range 0-1.* |
| › Reveal time | decided |  | `ap:wall-life-kit` | How long the colour takes to cover the whole shape. One value in the four looks (--ts-mat-life-reveal-s). *range 0.5-8 s.* |
| **Relief** | decided |  | `ap:wall-life-kit` | A part that stands out of the wall (Destaque, Sai da parede): its lift, its shadow and its rim. |
| › Lift | decided |  | `ap:wall-life-kit` | How far the part comes off the wall, in cm (the one value WorldDepth reads for a life piece). One value in the four looks (--ts-mat-life-lift-cm). *range 0-3 cm.* |
| › Shadow | decided |  | `ap:wall-life-kit` | How dark the part's shadow on the wall is. One value in the four looks (--ts-mat-life-shadow). *range 0-1.* |
| › Shadow offset | decided |  | `ap:wall-life-kit` | How far down the shadow falls, in cm, when the part is fully out. One value in the four looks (--ts-mat-life-shadow-cm). *range 0-3 cm.* |
| › Rim light | decided |  | `ap:wall-life-kit` | How bright the light on the part's edge is. One value in the four looks (--ts-mat-life-rim). *range 0-1.* |
| **Rhythm** | decided |  | `ap:wall-life-kit` | How every effect moves in time: its entrance, its breathing loop, the wind and the river. |
| › Entrance | decided |  | `ap:wall-life-kit` | How long an effect takes to arrive. One value in the four looks (--ts-mat-life-enter-s). *range 0.2-4 s.* |
| › Settle | decided |  | `ap:wall-life-kit` | How much an arriving part overshoots before it settles (0 none). One value in the four looks (--ts-mat-life-settle). *range 0-1.* |
| › Breath cycle | decided |  | `ap:wall-life-kit` | One slow breath of a looping effect (lamps, a highlight). One value in the four looks (--ts-mat-life-breath-s). *range 1-15 s.* |
| › Breath depth | decided |  | `ap:wall-life-kit` | How much a looping effect dims at the bottom of its breath. One value in the four looks (--ts-mat-life-breath). *range 0-0.5.* |
| › Gust cycle | decided |  | `ap:wall-life-kit` | One gust of wind (trees, sails, a rocking boat). One value in the four looks (--ts-mat-life-gust-s). *range 1-10 s.* |
| › Sway | decided |  | `ap:wall-life-kit` | How far a tree's top or a sail moves in a gust, in cm; also the leaves' drift. One value in the four looks (--ts-mat-life-sway-cm). *range 0-5 cm.* |
| › Flow cycle | decided |  | `ap:wall-life-kit` | One cycle of the river's flow. One value in the four looks (--ts-mat-life-flow-s). *range 1-10 s.* |
| › Flow reach | decided |  | `ap:wall-life-kit` | How far the water moves in one cycle, in cm. One value in the four looks (--ts-mat-life-flow-cm). *range 0-3 cm.* |
| **Particles** | decided |  | `ap:wall-life-kit` | Dust, leaves and tile shards. At most 40 particles on the wall at once (the celebration budget). |
| › Dust colour | decided |  | `ap:wall-life-kit` | The colour of the backlit dust motes. One value in the four looks (--ts-mat-life-dust). |
| › Dust | decided |  | `ap:wall-life-kit` | How many motes one effect lets float. One value in the four looks (--ts-mat-life-dust-count). *range 0-40.* |
| › Mote size | decided |  | `ap:wall-life-kit` | A mote's size in cm (a leaf is twice it). One value in the four looks (--ts-mat-life-dust-cm). *range 0.1-2 cm.* |
| › Leaves | decided |  | `ap:wall-life-kit` | How many leaves one gust carries. One value in the four looks (--ts-mat-life-leaf-count). *range 0-40.* |
| › Shards | decided |  | `ap:wall-life-kit` | How many tile shards fall in an earthquake. One value in the four looks (--ts-mat-life-shard-count). *range 0-40.* |
| › Shard size | decided |  | `ap:wall-life-kit` | How big a falling shard or a gold flake is. One value in the four looks (--ts-mat-life-shard-cm). *range 0.3-4 cm.* |
| › Leaf size | decided |  | `ap:wall-life-kit` | How big a blowing leaf is. One value in the four looks (--ts-mat-life-leaf-cm). *range 0.3-4 cm.* |
| › Drift | decided |  | `ap:wall-life-kit` | How far dust and flakes drift in one entry time. One value in the four looks (--ts-mat-life-drift-cm). *range 0-15 cm.* |
| **Dusk and earthquake** | decided |  | `ap:wall-life-kit` | The two effects that change the whole wall's mood: dusk and the earthquake. |
| › Dusk shade | decided |  | `ap:wall-life-kit` | The cool colour the shadows take at dusk. One value in the four looks (--ts-mat-life-dusk-shade). |
| › Dusk warmth | decided |  | `ap:wall-life-kit` | The warm colour the light parts and the sky take at dusk. One value in the four looks (--ts-mat-life-dusk-warm). |
| › Dusk darkness | decided |  | `ap:wall-life-kit` | How dark the wall gets at dusk. One value in the four looks (--ts-mat-life-dusk-dark). *range 0-1.* |
| › Dusk turn | decided |  | `ap:wall-life-kit` | At dusk the colour runs from the dusk shade to the warm light by the picture's brightness and its height (the light glaze high up warms); this brightness is the middle of the ramp. One value in the four looks (--ts-mat-life-dusk-mid). *range 0.1-0.9.* |
| › Dusk tint | decided |  | `ap:wall-life-kit` | How much the dusk colours tint the picture; the rest keeps the picture's own colour, so the drawing stays readable. One value in the four looks (--ts-mat-life-dusk-tint). *range 0-1.* |
| › Crack ink | decided |  | `ap:wall-life-kit` | The colour of the cracks. One value in the four looks (--ts-mat-life-crack). |
| › Shake | decided |  | `ap:wall-life-kit` | How far the wall shakes, in cm. One value in the four looks (--ts-mat-life-quake-cm). *range 0-3 cm.* |
| › Shake speed | decided |  | `ap:wall-life-kit` | How fast it shakes. One value in the four looks (--ts-mat-life-quake-hz). *range 1-15 Hz.* |
| › Crack time | decided |  | `ap:wall-life-kit` | How long the cracks take to grow; the shaking fades over the same time. One value in the four looks (--ts-mat-life-crack-s). *range 0.5-6 s.* |
| › Joint width | decided |  | `ap:wall-life-kit` | How wide a tile joint is kept as the wall's: no effect paints, bends or shakes it. One value in the four looks (--ts-mat-life-joint-cm). *range 0.1-1.5 cm.* |
| › Crack width | decided |  | `ap:wall-life-kit` | How wide a joint opens into a crack in an earthquake. One value in the four looks (--ts-mat-life-crack-cm). *range 0.05-1.5 cm.* |
| › Chip size | decided |  | `ap:wall-life-kit` | How big a chipped tile corner is in an earthquake. One value in the four looks (--ts-mat-life-chip-cm). *range 0-4 cm.* |
| › Tiles that crack | decided |  | `ap:wall-life-kit` | The share of tiles whose joints open in an earthquake (half as many get a fracture or a chipped corner). One value in the four looks (--ts-mat-life-crack-share). *range 0-1.* |
| Motion | decided |  | `ap:wall-life-kit` | The visitor's motion setting while the kit plays (Settings > Motion): Full plays everything; Calm holds the loops still; Reduced shows each effect still, the earthquake as 3 frames and 1 vibration. The setting goes back to the visitor's own when the Game view stops. *options Full · Calm · Reduced; default "full".* |
| Play an effect | decided |  | `ap:wall-life-kit` | Plays one effect of the kit on the running wall (a zone, a place, the whole wall, an item or a photo), the camera framing it, with its cost beside it: draw calls, particles and the frame time. Every effect is asked with its content only (which effect, where, its sound); how it looks is the rows above. *options R1 A cor volta · zone · R1 A cor volta · place · R2 Pintar cor viva · place · R2 Pintar imagem real · place · R2 Pintar estilo · place · R2 Pintar cor viva · item · R3 Vento · zone · R4 Luzes acendem · place · R5 Rio e céu · zone · R6 Destaque · place · R6 Destaque · item · R7 Sai da parede · zone · R9 Sismo · zone · R9 Sismo · wall · R10 Entardecer · wall · R10+R4 Um dia · wall · R11 Celebrar · photo; default "kit_r1_zone".* |
| Option sheet (button) | decided |  | `ap:wall-life-kit` | Plays the picked effect with each row group's value and one or two others side by side and prints them in one sheet (TestEvidence), so the default can be chosen from the prints. It never changes a value. |
| Close stage (button) | decided |  | `ap:wall-life-kit` | Stops the effect and gives the wall back as it was: the fixture's shapes taken away, the visitor's motion choice, the camera and the places at rest. The Editor stays on this row. |

##### 1.2.8 · In the world [R]

*every piece placed on the wall: the general rules, the classes, guiding to its place; who uses it*

The world container, defined once for the app (WP-67): the general rules (the screen band, the default turn cap, under an open control; who gives way and how far it reads, read only), the classes table (a row each), Guiding to the place (2 m / 4 m) and a read-only list of who uses it. A wall only changes it (Marker Config › 2.5); each piece changes its own cell in its own node. Who wins: the piece › the wall › the App tab › the code.

- **Scope:** App · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built
- **Data:** `app/world.json (band, turn cap, under controls, classes, guide)`
- **Parts, in order:** `ap:world` In the world (M3)
- **Unity:** AppWorldDocument (app/world.json, family world, App scope) + WorldClasses + WorldClassResolver (Wall/Runtime/Rules/World); EdgeGuideRule (WC-U2)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Screen band margin | decided | `D.app.world.band.margin` | `ap:world` | The free band every piece keeps inside: the screen less this margin, the top row, the bar and every open control reaching below 60 % of the screen's height (that share a rule in code, ScreenBandRule.LowShare). Empty: the theme's space-4 (16 px). A typed field with its step. Unity: ScreenBandRule. *range 0-40 px.* |
| Turn, at most (default) | decided | `D.app.world.turn.cap` | `ap:world` | The cap every capped piece takes unless its class or its own In the world sets one. Empty: 30 (WorldClasses). *range 0-90 deg.* |
| Under an open control (default) | decided | `D.app.world.hide` | `ap:world` | What a piece does under an open control unless its class or its own In the world says. Empty: each class's default (panels, Azu, markers, names hide; lines fade; patches stay). *options Hides · Fades · Stays.* |
| Who gives way (read only) (read only) | decided |  | `ap:world` | The one ladder, in code: an open panel › Azu › the markers › the labels; lines, patches and a 3D object never move; among markers the level, a tie the lower priority. *source PriorityLadder.* |
| Readable (read only) (read only) | decided |  | `ap:world` | Text M on a 60 cm panel at 20 % of the screen reads down to ~11 px at about 1.1 m; farther, the visitor walks closer or pinches. *source WorldSizeRule.* |
| World layers (read only) (read only) | decided |  | `ap:world` | What draws over what, front to back, one line a layer with what hides it, what it does when the wall is lost and who gives way: screen (dev overlays, system notices, pages, screen UI, the world's screen layer) always over the world; bands where depth ties or lies (piece controls, 3D helpers, the wall panel, the held piece, lines, the ghost, the wall photo); the surface flush on the wall in a fixed inner order; the rest by its real distance from the wall (floating pieces, a snapped piece as the wall's skin at 5.5 cm, markers with their leader lines); opaque 3D by the depth buffer. The surface layer's first client is See through (its own row); opaque 3D has none yet: the ▶ shows a placeholder for each reserved layer. One door in code, WorldLayers.Seat over WorldStackRule; a client never sets an order (WorldStackGuardTests, the census WorldLayerCensusTests). The numbers you change live in their own rows: Classes › Marker and Classes › Wall panel › In front of the wall, At once › In front by. *source WorldStackRule.* |
| Classes › Wall panel | decided | `D.app.world.classes.panel` | `ap:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Opens at (cm on the screen) · Follows walking (%) · Pinch, at most (% of the short side) · Under an open control · Line, at most (Wall panel, 3D object) · In front of the wall (cm; On tap stops at 12). Empty: the framework's (WorldClasses). Framework: On tap, the card on the wall: turns toward the camera up to 30°, opens at 6 cm on the screen, follows walking 50 %, 20-60 % of the short side, pinch up to 90 %, hides, line 60 cm, 10 cm in front of the wall. |
| Classes › Azu + balloon | decided | `D.app.world.classes.azu` | `ap:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control · Line, at most (Wall panel, 3D object). Empty: the framework's (WorldClasses). Framework: faces the camera, 15 cm, 64-96 px, hides. |
| Classes › Marker | decided | `D.app.world.classes.marker` | `ap:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control · Line, at most (Wall panel, 3D object) · In front of the wall (cm; a place on a flat wall only, a marker in a 3D room keeps its point). Empty: the framework's (WorldClasses). Framework: up = the world's, the level's cm, at least 44 px, hides, 5 cm in front of the wall. |
| Classes › Label | decided | `D.app.world.classes.label` | `ap:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control · Line, at most (Wall panel, 3D object). Empty: the framework's (WorldClasses). Framework: as its marker, the marker's ratio, hides. |
| Classes › Line | decided | `D.app.world.classes.line` | `ap:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control · Line, at most (Wall panel, 3D object). Empty: the framework's (WorldClasses). Framework: on the wall, 0.4 cm, at least 1 px, fades. |
| Classes › Patch | decided | `D.app.world.classes.patch` | `ap:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control · Line, at most (Wall panel, 3D object). Empty: the framework's (WorldClasses). Framework: on the wall, exact cm on the tiles, stays. |
| Classes › 3D object | decided | `D.app.world.classes.object3d` | `ap:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control · Line, at most (Wall panel, 3D object). Empty: the framework's (WorldClasses). Framework: a model laid in the world (the 3D item page, See it here in 3D; 1.2.8 › 3D in the world): turns up to 30°, the model's cm, 20-60 % of the short side, hides, line 60 cm. |
| Guiding to the place › Squeezed from | decided | `D.app.world.guide.squeeze_m` | `ap:world` | Its place off the screen this far on the wall from its anchor: the panel slides to the edge the line leaves by and is squeezed against it, the chevron and the glow lit there (AT-42). Empty: the framework's (2 m). Unity: EdgeGuideRule (WC-U2). *range 1-6 m.* |
| Guiding to the place › Bursts at | decided | `D.app.world.guide.burst_m` | `ap:world` | This far it bursts into the small panel at that edge: photo and name, a gold rim, the chevron blinking (AT-34/41). Always past Squeezed from, else a warning and the framework's pair. Empty: the framework's (4 m). *range 2-10 m.* |
| Guiding to the place › The edge's glow → app.design-system.looks | decided |  |  | Reference: the glow of the edge, the small panel's rim and the burst are each style's glow tokens (--ts-glow-*, AT-43), 1.2.1 Base. |
| Gestures → app.design-system.media-kit | decided |  | `ap:world` | Reference: the gestures on a piece in the world are 1.2.9 Media kit's. |
| Place states (read only) (read only) | decided |  | `ap:world` | Read only: what a place shows in each of its 7 states (Rest, On tap, Inside, Placing, Wall animating, Wall lost, Handling a piece): its identity, region, On tap, page pieces, laid media, Azu and the other places. One rule in code decides it for every client; while a piece is placed or handled the wall's markers take no tap (inert). The play button shows the next state on the running wall (Play first). *source PlaceGroupRule.* |
| At once (read only) (read only) | decided |  | `ap:world` | Read only: how many pieces the wall holds at the same time, by how each sits: snapped, over a snapped one, floating (up to 10), passing. How many floating pieces fit is the gallery's (At once › Overlap and the cells below): one more than fits sends back the first in Which stay (untagged: the oldest that is not the first). The play button lays several pieces on the running wall, one case a press: one to three floating, a fourth, six, ten, one snapped with two, three or five floating, a tight free area, pieces too large for the card to stay beside them (Play first). *source WorldBudgetRule.* |
| At once › Which stay (read only) | decided |  | `ap:world` | Read only: when there is no room, who goes back to its dock first, from kept longest to first back: the pinned piece (the open item page's own item, the picture the Guide is showing) never goes while its page is open; then the newest or last touched; then the first laid (the main one, whatever its importance); then the ones the visitor moved by hand (only as the last resort, the oldest first); then the rest by their block's importance in its three groups (1-3, 4-6, 7-10; the lower group goes first, the oldest of a group first, a touch renews a piece's age). Snapped pieces go back only for another snapped one: one besides the pinned one. A piece sent back never comes back by itself. No new field: the block's importance (Places › a POI › Card) decides; with no importance every piece counts as 1, so the oldest goes. The play button lays one flow a press on the running wall: About with tagged pictures, before and after, and an item page with its item pinned, before and after two more snapped ones (Play first). *source WorldKeepRule.* |
| At once › Overlap · Overlap at most | decided | `D.app.world.arrange.overlap` | `ap:world` | Several floating pieces make a gallery wall in the camera's free area: the first is the largest, the second at 80 % of its real size, the others at 60 %, laid outward on alternating sides, each covering Overlap of its neighbour. When they do not fit the air on top goes, then the overlap grows in 10 % steps up to Overlap at most (above 30 % only pieces big enough to stay readable), then the small ones shrink, then the first; past that the oldest that is not the first goes back to its dock and the new one takes its place. A snapped piece is the first and may be covered the same way. Overlap at most must not be under Overlap (and at most 90 %), else a warning and the framework's pair. Empty: the framework's (10 % and 50 %). *range 0-80 %.* |
| At once › Layers apart | decided | `D.app.world.arrange.step_cm` | `ap:world` | The first floating piece sits 10 cm off the wall; the others one or two layers behind it toward the visitor, this far apart, alternating, so walking past shows their depth. Empty: the framework's (5 cm). *range 0-50 cm.* |
| At once › Smallest on screen | decided | `D.app.world.arrange.min_cm` | `ap:world` | No floating piece is drawn smaller than this on the screen, on its long side. When a piece's real size is smaller (the visitor far away), this wins and the visitor is asked to come closer. Empty: the framework's (3 cm). *range 1-20 cm.* |
| At once › At most | decided | `D.app.world.arrange.at_most` | `ap:world` | The most floating pieces out at once, whatever the screen; how many fit is usually fewer (a phone upright about 3, lying 3 or 4, a tablet up to 10). Empty: the framework's (10). *range 1-10.* |
| Placing hints › Snap from (overlap) | decided | `D.app.world.placing.snap_overlap` | `ap:world` | A piece snaps into its place on the wall once it covers this share of its spot (one rule, one value). Games raise it per level (easy about 50 %, hard about 90 %); the visitor never has to hit it to the millimetre. Empty: the framework's (10 %). *range 5-95 %.* |
| Placing hints › After it snaps | decided | `D.app.world.placing.hold` | `ap:world` | What a snapped piece does when the visitor turns the phone away. Follows the visitor: the piece being read lets go of its place when less than Lets go under of it is in view, waits fully in view at the edge nearest its place with the phone chevron pointing the true way, and flies back with a soft celebration when Comes back at of its place is in view again; a piece the visitor moved, and the phone held down, never follow. Stays on the wall: it stays snapped and leaves the screen with the wall (games and composing always stay). The play button lays and snaps a piece in this mode, then turns the phone away and back on the running wall (Play first). Empty: the framework's (Follows the visitor). *options Follows the visitor · Stays on the wall.* |
| Placing hints › Lets go under · Comes back at | decided | `D.app.world.placing.keep_share` | `ap:world` | For a piece that follows the visitor: it lets go of its place once less than Lets go under of its place is in the camera's free area for 0.3 s, and comes back once Comes back at is in view again. The gap between the two keeps it from flickering at the edge. Comes back at must be above Lets go under, else a warning and the framework's pair. Empty: the framework's (50 % and 60 %). *range 20-95 %.* |
| Placing hints › The sequence (read only) (read only) | decided |  | `ap:world` | Read only: the aids are steps of one sequence, never options: the piece leaves the dock, flies to its spot (on the screen) or rests at the screen side nearest it with the phone chevron (off the screen), shows the dashed outline and the arrow while the visitor carries it, snaps by the overlap above, then the corners, the sound, the vibration and the celebration; after the snap the piece follows the visitor or stays on the wall (After it snaps). Games and Compose only switch aids off and raise the overlap; the visitor's Hints and Pointers settings hide the outline and arrow, or the chevron. The play button lays a piece on the running wall (Play first). *source SnapAidRule.* |
| Placing hints › Celebrate again (read only) (read only) | decided |  | `ap:world` | Read only: the first snap of a piece gets the full celebration (the 1.2.7 Celebration Snap in place form, its sound and vibration); when the visitor drags it out and snaps it again, a soft one: the light runs once round its edge and a small check shows, a light vibration, no wave, no sparks, no sound. A piece flying back after the wall is found again gets none. *source SnapAidRule.* |
| Handling › Size range | decided | `D.app.world.handling.size_min` | `ap:world` | How small and how big the visitor can make a laid piece with a pinch, as a share of its automatic size. A piece never gets smaller than a touch target on the screen. Empty: the framework's (0.25x to 4x). *range 0.1-8 x.* |
| Handling › Turn speed | decided | `D.app.world.handling.turn_deg_cm` | `ap:world` | How fast two fingers dragged over a piece tilt it, like rolling a ball (degrees per centimetre the fingers travel on the screen, the same near or far), and how long it keeps turning after the fingers let go. Reduce motion: it stops at once. Empty: the framework's (15 deg per finger cm, 0.3 s). *range 0-45 deg per finger cm.* |
| Handling › Tilt at most | decided | `D.app.world.handling.tilt_max` | `ap:world` | How far a flat picture can tilt away from the wall's plane. A 3D model turns freely. The flat wall (a photo of the wall) has no tilt. Empty: the framework's (75 deg). *range 0-90 deg.* |
| Handling › Magnets | decided | `D.app.world.handling.magnet` | `ap:world` | Near its automatic place, size and turn, a piece is pulled back to it with a light vibration: position, turn in the plane, tilt and size, each with its own reach. It snaps back to its place only when every one of them holds. Empty: the framework's (10 cm, 10 deg, 3 deg, 10 %). *range 0-30 cm / deg / %.* |
| Handling › Controls hide after | decided | `D.app.world.handling.controls_hide_s` | `ap:world` | A tap on a piece shows its controls around it (close, size, move, reset); they hide this long after the piece stops moving. Reset stays shown while the piece differs from its automatic place. Empty: the framework's (2 s). *range 1-10 s.* |
| Handling › Depth range | decided | `D.app.world.handling.depth_behind_m` | `ap:world` | How far the move arrows take a piece behind the wall and in front of it, and how near the camera it may ever come. Behind the wall it shows as a ghost; in front, its shadow on the wall grows. Not on the flat wall. Empty: the framework's (0.5 m behind, 2 m in front, never nearer than 0.3 m). *range 0-5 m.* |
| Handling › Move arrows hide after | decided | `D.app.world.handling.gizmo_hide_s` | `ap:world` | The piece's move button opens three pairs of arrows; a tap elsewhere closes them, or they close this long after the last touch. Empty: the framework's (6 s). *range 2-20 s.* |
| Handling › Show it (read only) | decided |  | `ap:world` | Lays a piece on the running wall, turned and sized, with its controls and its move arrows open, at the Depth picked (on the wall, 60 cm in front, 30 cm behind, or through the wall), seen from the View picked (front, 45 degrees left or right, the side, or between the piece and the wall). In the Game view Alt + drag orbits the piece and the wheel changes the distance (Editor only). Play first. *source WorldStatesDemo.* |
| Off the wall › Fades after | decided | `D.app.world.off_wall.fade_after_s` | `ap:world` | How long the wall must be really lost before its content fades: markers, names, lines, regions, Wall Life and the other pieces in the world; the page being read stays and the active piece freezes on the glass. Shorter losses change nothing and bring no «Wall found». Empty: the framework's (1 s). *range 0.5-5 s.* |
| Off the wall › Ask after | decided | `D.app.world.off_wall.ask_after_s` | `ap:world` | How long the wall must be really lost (the localiser no longer knows where it is: the device lost tracking, or it has not found the wall again) before the question shows («Wall lost» · «Point your phone at the wall to see everything again.»), once per place in a visit, for a place with a page or a piece in the world. Pointing away, a lowered phone or tired arms never count. Empty: the framework's (2 s). *range 1-10 s.* |
| Off the wall › Found notice for | decided | `D.app.world.off_wall.found_s` | `ap:world` | How long the green notice «Wall found. AR is working again.» stays (its OK closes it sooner) when the wall is found again after a fade; the scan corners open and the phone buzzes lightly once (Sound and vibration). Start-up never shows it. Empty: the framework's (4 s). *range 2-10 s.* |
| Off the wall › Wall plan after | decided | `D.app.world.off_wall.plan_after_s` | `ap:world` | How long the whole wall must stay out of the free area of the screen (the wall known, the phone not lowered) before the wall plan shows top right under the head: the wall to scale with its places, the open one lit by the beacon, the visitor at the real distance with the camera's real view, a 1 m mark. It hides as soon as any of the wall is back, and never shows while the wall is really lost (only the question then) nor on the wall photo. A visitor can pick always or off (Settings). Empty: the framework's (1 s). *range 0.5-5 s.* |
| Off the wall › What happens (read only) (read only) | decided |  | `ap:world` | Read only: looking away fades nothing and never asks. A real loss (Lost or Relocalising mid-visit): nothing for Fades after, then the wall's content fades, the page being read stays and the active piece (or the wall panel) freezes on the glass; after Asks after, once per place, the question: Continue as you are (closes it; the scan corners breathe and a pill says Point at the wall to see everything again) or Continue on screen (the same page on the screen, the same path line, the pieces to the dock); ‹ closes it. It waits for the guide's sentence and never closes or jumps by itself. Found again after a fade: the corners open (700 ms), one light buzz, the green notice with OK for Found notice for; the pieces fly back without a party. Start-up is never a loss: the scan corners and, at 3 s, Use the wall photo · Keep AR on. Pointing away (the whole wall out of the free area for Wall plan after): the wall plan top right, gone as soon as the wall is back. The play button shows the next state on the running wall: Start, Lost, Continued, Found, Away (Play first). *source WallViewRule.* |
| Off the wall › The words (read only) (read only) | decided |  | `ap:world` | Read only, in the scope bar's language (Wall.words.json): the question's eyebrow and message (off_wall_title, off_wall_line), its two buttons (off_wall_continue, off_wall_screen), the pill after Continue (off_wall_point), the found notice and its button (ar_found, ar_found_ok), the wall plan's scale (plan_metre); a translator changes them with every interface word (8.3). *source Wall.words.json.* |
| Flight › Switch | decided | `D.app.world.fly.switch_ms` | `ap:world` | The flight of a piece between the screen and the wall when the visitor switches a page to the wall (and back). Empty: the theme's --ts-duration-piece-fly (300 ms). Reduce motion: it appears in place. *range 0-1000 ms.* |
| Flight › Item to item | decided | `D.app.world.fly.item_ms` | `ap:world` | The flight from one item's piece to the next on the wall. Empty: the theme's --ts-duration-piece-fly-item (400 ms). *range 0-1000 ms.* |
| Flight › Printer | decided | `D.app.world.fly.print_ms` | `ap:world` | The printer's flight: a picture leaves the dock's top edge tilted as the text scrolls past it, flies with its trail and lands at its spot (or rests in the world). Empty: the theme's --ts-duration-piece-print (450 ms). *range 0-1000 ms.* |
| Flight › What happens (read only) (read only) | decided |  | `ap:world` | Read only: a trail behind every flight; Reduce motion: the piece appears in place; up to 10 floating at once, as many as the gallery wall fits (the oldest goes back); a printed picture that fits the wall snaps at its spot, one that does not rests in the world above the dock, clear of the guide, and stays there when the dock closes; scrolling back returns it; a tap on a printed picture opens its item page on that piece, the other printed pieces stepping back until ‹; Back and leaving the page fly every laid piece back to its dock. Each laid piece carries its bar (the type's buttons) centred on its base. The play button opens the printer on the running stage (Play first). *source WorldFlyRule.* |
| Visitor position › Fills the screen | decided | `D.app.world.standing.fill` | `ap:world` | The share of the screen a piece should fill when the visitor stands at its best spot: the app works out that distance from the piece's size and the camera's field of view (the larger of its width and height, so the piece fits whole), and snaps it to the wall's safe standing spots (3.1.3). A piece's own Best seen from (5.1) wins. Empty: 50 %. *range 40-60 %.* |
| See through (read only) | decided |  | `ap:world` | Read only: a picture, then and now or an animation that has a spot (w:) on its place shows a See through key on its item page; the key opens a ruler at the first value (--ts-cmp-see-through, 50 %; the App tab's token) and the piece is drawn on its spot, over the camera live or framed on the flat wall's photo, through to the wall by the ruler's amount; the page clears to the ruler and Done, and back leaves See through before the full view. Video, audio, 3D, 360 and a piece without a spot have no key. It is the world's surface layer, flush on the wall (World layers). The play button opens it on the running wall over the nearest place, one a press: the first value, 20 %, 80 %, closed (Play first). *source SeeThroughRule.* |
| The item page in the world (read only) | decided |  | `ap:world` | The Media item page on the running wall, through its skeleton and the world container (U-MD10): the visitor's Wall choice (media.place) opens a picture, a then and now, an animation or a video in the world, its piece laid at its place (with a spot) or floating, its commands on the piece's bar, the page's description and its item bar in the dock; full fades the piece in place, See through draws it on its spot, ‹ leaves a state, then the page, and the piece flies back. 3D, 360 and audio stay on the screen. The play button steps through it on the nearest place, one a press: snapped, full, See through, a video floating, closed (Play first). *source ItemPageWorldDemo.* |
| The gallery on the wall (read only) | decided |  | `ap:world` | The Media gallery on the running wall (U-MD11): with the visitor's Wall choice (media.place) the place's gallery opens in its dock over the wall and prints its items through the world container: the first at once, more as the dock's strip scrolls past its edge; a redraw keeps the printed pieces or flies them back; a 3D model prints too (laid by the container, 3D in the world), 360 and audio never print. A tap on a printed piece opens its item page in the world on the same piece; ‹ leaves the item, then the wall, and the pieces fly back. What stays follows Which stay. The play button steps through it on the nearest place, one a press: the card, on the wall, scrolled, a piece tapped, back, closed (Play first). *source GalleryWorldDemo.* |
| On tap in the world (read only) | decided |  | `ap:world` | A place's On tap panel on the running wall, asked of the world container (U-CL-WALL-WORLD): the container draws its line, lifts it off the wall (flat, in front up to 12 cm, or layered with the picture, words and buttons parting as the phone moves), plays its entrance and its idle wave, selects the place's marker and puts the place in On tap; one panel per place, and opening another place closes it. Near the screen's edge it squeezes, then a chevron points to it (only while Pointers is on); with the wall turned away or lost it stays frozen on the glass with no question; ‹ closes it before any laid piece. The play button steps through it on the nearest place, one a press: open, Media open, beside a laid piece, squeezed at 2 m, off screen at 4 m, away, lost, closed (Play first). *source OnTapWorldDemo.* |
| Azu in the world (read only) | decided |  | `ap:world` | The Azu on the running wall, a child of its place (U-CL-GUIDE-WORLD): the place's state says where he stands, through the world container: home at the screen's bottom left; with a place shown (w:) he walks to its frame with his comet (Playful) or looks at it from home (Premium), and stands beside it, never over it; beside the open On tap panel, beside the laid piece while it is inside; looking at the spot while a piece is placed; hidden while the wall animates; with Reduce motion he appears there. He never covers a marker, a label, a panel or a side row, and steps out of his corner when an open panel or a side row (Through time) leaves him no room. The play button steps through it on the nearest place, one a press: home, to the chosen frame, beside On tap, beside a laid piece, looks while placing, hidden while animating, crowded (Through time open over his corner), Reduce motion, back home (Play first). *source AzuWorldDemo.* |
| 3D in the world (read only) | decided |  | `ap:world` | A 3D model on the running wall (U-MD-3D-WORLD), laid by the world container like a picture: the 3D item page with the visitor's Wall choice (media.place) and the card's See it here in 3D. It floats in front of its place over a dashed ring with a soft shadow, turned to the visitor up to the 3D object class's cap and turning slowly (one lap in the model lap time; Reduce motion: still, no flight); with 3 point pairs (5.1 › Its place on the wall › Match 3 points) it stands on its spot and the 4th pair only measures. Its size: Real size (5.1), else the model's own metres; held off its spot, 20-60 % of the short side. No frame; its commands sit under it; a two-finger turn turns it freely. The play button steps through it on the nearest place, one a press: floating on its ring, snapped by 3 points (the 4th pair's error shown), turned 120 deg, Full, Reduce motion, closed (Play first). *source Object3DWorldDemo.* |
| Full background (read only) | decided |  | `ap:world` | Read only: what a full item page stands on, always from the world: live, the camera with the wall's marks inert while it is open; on the flat wall, the picture behind, blurred like the glass. No page sets its own. |
| Skin (read only) | decided |  | `ap:world` | Read only: every look of the world container and the App tab token that holds its value: the frame round a laid photo or video (glass rim, dark under-line, a faint light running round it; the chosen piece in gold), the ghost of a piece behind the wall and its shadow, the move arrows, the light run at the edge of the camera area, See through and the full view's blurred ground, a flight's trail, the figure's light. One line per token with its value; its own play button shows that token's part on the running wall (Play first). The full view's blur is under See through › Full background. The values are the theme's (1.2.2-1.2.3), never a wall's. *source SkinDemo.* |
| Visitor position › Shows as (read only) (read only) | decided |  | `ap:world` | Read only: how the app shows the visitor where to stand. Figure: a 3D visitor figure at the foot of the camera's free area, its green chevrons lying on the floor the way to walk (left, right, toward or away from the wall, or a diagonal); on arrival the figure turns gold, a gold check rises once, then all fades. It never covers the phone chevron at the piece. The figure's size is the App tab's (1.2.5 › Helpers). The flat wall has no visitor position. *source Helpers.* |
| Visitor position › What happens (read only) (read only) | decided |  | `ap:world` | Read only: for the newest laid piece (a gallery's pieces laid together count as one) the app knows the best spot; standing too near, too far or off to a side shows the visitor figure (Shows as) at the free area's foot, beside the phone chevron when its spot is off the screen and, once in a while, a short pill under the top line (one at a time, never over a sentence of the guide). A hint waits 1.5 s and leaves 0.2 m inside the 0.5 m band. Too close is a safety notice: it shows whatever the visitor's settings. The visitor's Hints setting switches the rest. The play button steps a stand-in visitor through the states on the running stage, one a press: the place to the left, to the right, far, near, on a diagonal, the arrival, and Toward (the chosen place off screen) (Play first). *source StandingRule.* |
| Visitor position › The words (read only) (read only) | decided |  | `ap:world` | Read only: the pills in the scope bar's language (Wall.words.json: stand_move, one phrase for every direction, the visitor figure giving it; stand_too_close); a translator changes them with every interface word (8.2). |
| Who uses it and what it changes [V] | decided |  | `ap:world` | Read only: each client (On tap, asking one panel of the container (U-CL-WALL-WORLD), the card on the wall and its line, Azu, the markers, the chosen place at Half (DC-88: no cell of its own), the labels, Time's patches, the 3D object (the 3D item page and See it here in 3D, the framework's class, › 5.2 In the world)) with what its own cell changes, a › to its node; the other lines named with their homes. *source WorldClasses.* |

##### 1.2.9 · Media kit [R]

*how media open, show and play in every place: the gallery, the item page, Animate; who uses it*

The media kit, once for the app: how media open, show and play in every place that uses them. A wall changes only what it needs (3.1.8).

- **Scope:** App · **Owner:** media · **Status:** decided · **Block:** U-MD1b · **Shown:** built
- **Data:** `D.app.media`
- **Parts, in order:** `ap:media` Media kit (new)
- **Unity:** AppMediaDocument (app/media.json, family app.media), MediaKitRule (Media/Runtime/Rules), MediaKitRows (Media/Editor)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Lab: md4_media_kit/12_editor_1212 (mockup); the Gallery look rows come with U-MD4, Gestures with U-MD2; the item bar stays in 1.2.6 (MD-304).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| General rules (read only) (read only) | decided |  | `ap:media` | The same for every app: the pages stack at most 4 deep (Gallery, Item, On the wall, Compose; Animate never stacks); one playback at a time (what just started plays, the others pause and resume where they were); each place's suggested ranges warn and never block. Every page is on the visitor's path (1.2.6 › Panel bar › The path): ‹ goes one page back, ✕ back to where the path started; a page that comes back (‹, or from the path's list) shows as it was left, paused, nothing playing. |
| Presentations (read only) (read only) | decided |  | `ap:media` | Where the kit's pages show: on the sheet (the card), over the camera (On tap), in the world (the World page) and small (the Mini). |
| **Gallery** | decided |  | `ap:media` |  |
| › Media Sub-row | decided | `D.app.media.gallery.subrow` | `ap:media` | Whether the card and On tap also show a Sub-row of the media kinds. Off by default: the gallery's filter already lists them. *options Off · On.* |
| › A single item opens directly | decided | `D.app.media.gallery.single_opens` | `ap:media` | When the gallery opens with one item, the item opens at once. Off by default: the item stays one large tile and one tap opens it. *options Off · On.* |
| › Kinds order | decided | `D.app.media.gallery.kinds_order` | `ap:media` | The order of the kinds in the gallery's filter; only the kinds a place has show. Up and down move a kind. Empty: the framework's order (3D, 360, Animations, Then & now, Photos, Videos, Audio). *options 3D · 360 · Animations · Then & now · Photos · Videos · Audio.* |
| › Columns | decided | `D.app.media.gallery.columns` | `ap:media` | How many columns the gallery's grid starts with, 1 to 6; the visitor's pinch changes it. Empty: 2. *range 1-6 columns.* |
| › Collapse on scroll | decided | `D.app.media.gallery.collapse` | `ap:media` | When the visitor scrolls the grid, the filter panel folds away and only its first row stays; scrolling to the top opens it again. Empty: On. *options On · Off.* |
| › Scroll to the period | decided | `D.app.media.gallery.scroll_to_period` | `ap:media` | In the Timeline, choosing a period in the filters glides the list to its header; Off: the period filters the list, as in the grid. Empty: On. *options On · Off.* |
| › Filter bar look | decided | `D.app.media.gallery.filter_bar_look` | `ap:media` | The filter panel's look. Sub-row: the kinds, the When block and the order in one panel. Titled sections: the same panel with the titles Kind, When and Order over its parts; the order stays one button in its foot. Empty: Sub-row. *options Sub-row · Titled sections.* |
| › Periods look | decided | `D.app.media.gallery.periods.look` | `ap:media` | How the eras stand over the points. Header row: each era a key over its own points. Tabs: the eras as plain tabs with a line between them. Empty: Header row. *options Header row · Tabs.* |
| › Periods: second line | decided | `D.app.media.gallery.periods.inner_open` | `ap:media` | A moment's second line (its hours or days under the point). Closed: it opens when the visitor taps the moment's point. Open: it shows at once. Empty: Closed. *options Closed · Open.* |
| › Best of: Autoplay | decided | `D.app.media.gallery.autoplay` | `ap:media` | A video or an animation in the card's Best of plays muted in a loop in its tile (its chosen part, or the first seconds); off screen it pauses. Off, or Reduce Motion: the still cover. Empty: On. *options On · Off.* |
| › Best of: Hand demo | decided | `D.app.media.gallery.hand_demo` | `ap:media` | Once per card opening, a ring drags across a 3D tile (it turns) and a 360 tile (it pans) for 3 s, then fades and the tile rests. Off, or Reduce Motion: no ring. Empty: On. *options On · Off.* |
| › Breakpoints | decided | `D.app.media.gallery.world_breaks` | `ap:media` | In the dock the grid scales with its height: 3 columns when tall, 4 below the first height, one sideways strip below the second (or in landscape). After the visitor pinches, only the strip break stays. Empty: 400 and 280 pt. *range 120-800 pt.* |
| **Item page** | decided |  | `ap:media` |  |
| › Leaving while playing | decided | `D.app.media.item.leaving` | `ap:media` | Closing an item page while a video or a sound plays: the Mini keeps the sound with its cover and chapter, or the video keeps playing small, floating. Empty: Mini. *options Mini · Floating video.* |
| › 3D stage | decided | `D.app.media.item.stage_3d` | `ap:media` | A 3D model on the screen page stands on a see-through stage (the camera shows behind it) or on a solid one. Empty: See-through. *options See-through · Solid.* |
| › Point label | decided | `D.app.media.item.point_label` | `ap:media` | What a tap on a point of a picture, a 360 or a 3D shows: its entry in the panel (the panel rises to it), a label above the controls, a label at the point, or the panel alone. A second tap on the same point closes it. Empty: Entry in the panel. *options Entry in the panel · Above the controls · At the point · Panel only.* |
| › Full screen commands | decided | `D.app.media.item.full_controls_s` | `ap:media` | In full screen the commands show for this long after a tap, then only the up arrow stays. Empty: 2 s. *range 1-3 s.* |
| › Captions at start | decided | `D.app.media.item.captions` | `ap:media` | A video with captions opens with them on (CC lit) or off; the visitor's CC tap changes it for that video. Empty: On. *options On · Off.* |
| › Speeds | decided | `D.app.media.item.speeds` | `ap:media` | The speeds the 1x button steps through on a video or audio item: the narration set, a wider set, or Off (no 1x button). Empty: Narration. *options Narration · Wide · Off.* |
| › Invitations | decided | `D.app.media.item.invitations` | `ap:media` | The invitation cards at the end of an item's panel (This picture comes alive, On its tiles, Make it yours): shown or none. Off hides them all. Empty: On. *options On · Off.* |
| **Animate** | decided |  | `ap:media` |  |
| › Plays the first at once | decided | `D.app.media.animate.plays_first` | `ap:media` | Animate starts the first animation at once. Empty: On. *options On · Off.* |
| › Scrolls to the list | decided | `D.app.media.animate.scroll_to_list` | `ap:media` | Tapping Animate scrolls the panel to the list of animations (a 300 ms spring; Reduce Motion jumps). Empty: On. *options On · Off.* |
| › Filter | decided | `D.app.media.animate.filter` | `ap:media` | How the Animate list is grouped: by where it plays (Wall, Pictures, 3D), as one row of chips, or as a list with a map toggle. Empty: By group. *options By group · Chips · List / Map.* |
| › View | decided | `D.app.media.animate.view` | `ap:media` | How the Animate page lays out its animations: a list or a grid. Empty: List. *options List · Grid.* |
| Gestures (read only) (read only) | decided |  | `ap:media` | Every gesture on every media surface and what it does, one table for the app (read only; the code's GestureMap). |
| Who uses it (read only) | decided |  | `ap:media` | Read only: each client that hands the kit its set, a link to its node: a place (3.3.4) and its card (4.3), On tap (2.7), the guide (7.2), the whole wall (3.1.8); a zone (3.2) and a route (6.1) are planned. |
| Voice recorder (read only) | decided |  | `ap:media` | Read only: the guide's recorder over its panel. Tap the mic: the panel darkens ("Listening..."), the plate records (dot, time, wave; delete, pause, send); paused it plays the take back (play, wave, time; delete, record more, send). Hold the mic: lifting sends, sliding left cancels, sliding up locks it on. Recording is the CTA gold (the dot and the wave in Gold ink, the time in ink); red only on delete and "Let go to cancel". Plates: glass with light from above (Premium), an opaque drawn plate (Playful). A sound and a vibration at start, cancel and send. |
| Read-along (read only) | decided |  | `ap:media` | Read only: the light on the words being said, wherever they show (captions, the guide's panels, a block's own text, pages). Its look is the theme's read-along tokens: the head word lit with a gold underline, a continuous band per line with a tail fading behind it; dark looks use a lighter head so the lit word keeps its contrast. Its style, trail and glide are the guide's (7.1.3 Highlight what is read). |

##### 1.2.10 · Lab tools [D] LAB

*the Lab's own colour tools and the kit page*

- **Scope:** App · **Owner:** Lab only (never built in Unity) · **Status:** decided · **Block:** none · **Shown:** LAB
- **Parts, in order:** `ap:free` Free colours (LAB)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Free colours · the kit page background **LAB** | decided |  | `ap:free` | Lab-only colour tools. |
| The kit page (button) **LAB** | decided |  | `ap:free` | Opens the kit page: every component in the four looks. |
| Run the self-test (button) **LAB** | decided |  | `ap:free` | Tries every value of every Editor control on every tab; its results open over the page. |

#### 1.3 · Screens [I]

*the screens around the wall: the actions, Start and the first run, Settings and You, the main AR screen, On tap, Explore*

Each screen's options sit inside the element they configure. On tap also defines its looks [D].

- **Scope:** App · **Owner:** Screens and the phone · **Status:** decided · **Block:** M2.0 · **Shown:** built (part) 9 of 22
- **Unity:** Runtime/UI/Screen (UI Toolkit screens)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** the first run's options (→ 1.1, 8.2, 8.1); the mascot's look and tips (→ 7.1, 7.4); tag looks (→ 2.3); the finding parts (→ 1.3.7); the Mini player itself (→ 4.1); the medals (→ 6.2); what an entry opens (→ Experiences, Places)

##### 1.3.1 · Actions [V]

*every action the app's lists can offer, and where each is used*

One registry: a domain registers its actions; every item list picks from it by scope.

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** M2.0 · **Shown:** built
- **Parts, in order:** `ap:acts` Actions
- **Unity:** Services.Ui/Router/ActionRegistry
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The app's actions [V] | decided |  | `ap:acts` | Name, owner, icon, words, offered when, Used in (links). Read only. |

##### 1.3.2 · Start and first run [D]

*Start, and the first run: Choose's questions, who's exploring and where it is asked, the first pages*

- **Scope:** App · **Owner:** Screens and the phone · **Status:** decided · **Block:** M2a · **Shown:** built (part) 2 of 5
- **Data:** `D.app.start`, `D.app.onboarding`
- **Parts, in order:** `gd:launch` Start the app (new; M2) · `ap:start` Start (M2b1) · `ap:onb` Choose (Lab: `ap:onb`, `n:onb`; M2b3) · `s8onb` Who's exploring (M2b3) · `gd:g:pages` First pages (M2a)
- **Unity:** Runtime/UI/Screen (UI Toolkit screens)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Start the app · A later launch | decided | `LAB.gdLaunch` | `gd:launch` | Start the app (a first run: the visitor reset) and Open again (a later launch). Unity: Play mode with a First run toggle (the visitor reset). |
| **Start** | decided | `D.app.start` | `ap:start` | The app's first screen, every launch: a title moment (the wall's picture, its name, the loader), no button (round L3g). |
| › Show Start | decided | `D.app.start.on` | `ap:start` | On: every launch opens on Start. Off: the app opens straight on the wall. *field app.screens:start.on; options On · Off; default true.* |
| › Holds at least | decided | `D.app.start.hold` | `ap:start` | The least time Start stays, in seconds: long enough to read the wall's name, never a wait; it stays longer only while the launch is not ready (the wall's records, the theme). It hands over by itself (no button), on a first run to the consent and the first pages, on a later launch to the wall (round L3g). *field app.screens:start.hold; range 0.6-3 s; default 1.2.* |
| › Loading lines | decided | `D.app.start.lines` | `ap:start` | On: the loader's line of words shows beside the tiles. Off: the tiles alone. *field app.screens:start.lines; options On · Off; default true.* |
| › Picture | Unity-only · M2b1 |  | `ap:start` | The picture Start stands on: one of the wall's own pictures (its media folder's images), or the framework's tile picture. *field app.screens:start.picture; source Screens.Pictures; default "".* |
| **Onboarding** | decided | `D.app.onboarding` | `ap:onb` | The whole first run: its pages, their order, the questions and where each is asked. |
| › Layout | decided | `D.app.onboarding.layout` | `ap:onb` | Two pages (the default, round L3g): the look (the style, light or dark, the text size, with a live preview), then the visit (who's exploring, the language; How long and interests when asked at the start). One page: every question on one page. One question per page: each asked question is a page of its own (the dots count them). *field app.screens:onboarding.layout; options Two pages: the look, the visit · One page · One question per page; default "two".* |
| › Ask the style | decided | `D.app.onboarding.askStyle` | `ap:onb` | Pick a look on the first pages: Premium or Playful, the page restyling as it is picked. Off: the theme's look stands (Settings still has it). *field app.screens:onboarding.askStyle; options On · Off; default true.* |
| › Ask light or dark | decided | `D.app.onboarding.askMode` | `ap:onb` | Light or dark on the look page (round L3g): two answers, the page changing as it is picked; until then the phone's own. Off: the phone's own stands (Settings has it). *field app.screens:onboarding.askMode; options On · Off; default true.* |
| › Ask the text size | decided | `D.app.onboarding.askText` | `ap:onb` | The text size on the look page (round L3g): S, M, L, XL, every word on the page at that size at once (the live preview too). Off: the phone's own stands (Settings has it). *field app.screens:onboarding.askText; options On · Off; default true.* |
| › Ask the language | decided | `D.app.onboarding.askLang` | `ap:onb` | The language on the visit page (round L3g), when the wall has more than one; the guide speaks it too. The top chip of every entry page switches it as well (one field). Off: the chip alone. *field app.screens:onboarding.askLang; options On · Off; default true.* |
| › How long · Where to ask | decided | `D.app.onboarding.askLength` | `ap:onb` | How long: At the start (on Choose) - In the tour (the default: the first route's panel) - Never (the default stands; Settings has it). *field app.screens:onboarding.askLength; options At the start · In the tour · Never; default "tour".* |
| › Interests · Where to ask | decided | `D.app.onboarding.askInterests` | `ap:onb` | Interests: At the start (on Choose, when the wall has interests) - In the tour (the default) - Never. *field app.screens:onboarding.askInterests; options At the start · In the tour · Never; default "tour".* |
| › Who's exploring · Where to ask | decided | `D.app.onboarding.askAudience` | `s8onb` | Who's exploring: At the app's start (the default, round L3g: on Choose's visit page; alone, its own page) - On the first card - Never: Expert or Fun; Skip keeps the default. *field app.screens:onboarding.askAudience; options At the app's start · On the first card · Never; default "start".* |
| › First pages | decided | `D.guidance.kinds` | `gd:g:pages` | The first pages' items, in order (round L3g): the choices (the look, the visit), Azu's welcome (Guide me / On my own), the camera's panel over the wall; each with its words. |
| › Onboarding › Questions (item list) | decided | `D.app.onboarding.questions` | `ap:onb` | Choose's questions, in order: each a section of the onboarding screen (Pick a look, Who's exploring, How long, Interests; a domain registers its own), with its own options inside it: Pick a look's On, How long's and Interests' Where to ask; Who's exploring's Where to ask stays the audiences' own (a reference). Choose asks only those its Where to ask puts At the start. *Item list: SectionRegistry, scope onboarding.* |
| › › Exploring together · Where to ask | decided | `D.app.onboarding.askTogether` | `ap:onb` | At the start · In the tour · Never: "Exploring together? Yes, together / Just me". *options At the start · In the tour · Never; default "never".* |
| › Onboarding › Quick icons (item list) | decided | `D.app.onboarding.quickIcons` | `ap:onb` | The quick icons' actions, in order: Light or dark, the language, the text size (each an action of the app, its words its state now: Light, EN, Text M); none on: no chips. *Item list: ActionRegistry, scope app.* |

##### 1.3.3 · Settings and You [D]

*what Settings shows (each switched in its element), its areas and words, and You*

- **Scope:** App · **Owner:** Screens and the phone · **Status:** decided · **Block:** M2.0 · M2 · **Shown:** built (part) 2 of 7
- **Data:** `D.app.settings`, `D.app.you`
- **Parts, in order:** `ap:set` Settings shows (Lab: `ap:set`, `n:setyou`) · `s8set` Audience in Settings (M2a3) · `s5settings` Settings panel · `set:help` Help and about (M2a1) · `ap:you` You (M2) · `set:downloads` Downloads (M2a4) · `set:ambience` Sound of the place (M2)
- **Unity:** Runtime/UI/Screen (UI Toolkit screens)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Settings shows [V] | decided | `D.app.settings` | `ap:set` | Read only: each choice the visitor may change, each switched in its element (the guide's in 7.1, Haptics in 1.4, the language in 8.1, On the wall in Main AR, Help here). |
| Audience in Settings (Aa) | decided | `D.words.tx` | `s8set` | Who's exploring, the depth, the theme, light or dark, the text size, motion: their words. *cell language; default null.* *Note: Interface words: cell = language only.* |
| **The settings panel** | decided |  | `s5settings` | The card's top bar's settings: language and light or dark. |
| › Settings button on the card's top bar | decided | `D.card.ctl.top.settings` | `s5settings` | The top bar's button that opens language and light or dark. *options Shown · Hidden; default true.* *Note: Row's data D.app.settings is the visitor-area switches (see the other split rows); the language and light/dark button is this key. Language area switch is D.app.settings.language (below).* |
| › Visitor may change the language | decided | `D.app.settings.language` | `s5settings` | Settings offers one button per language of the wall. *options Yes · No; default true.* |
| **You** | decided |  | `ap:you` | The action bar's You: Stats (Expert: Places seen n of m; Stamps n of m) and My list (the one list every ♥ writes; its rows in the route's order with Go). |
| › Stats | decided | `D.app.you.stats` | `ap:you` | Three numbers in You's head and the progress over the wall's places. *options On · Off; default true.* |
| › My list | decided | `D.app.you.saved` | `ap:you` | The one list every heart writes to. *options On · Off; default true.* |
| Settings › Areas (item list) | decided | `D.app.settings.areas` | `ap:set` | Settings' areas, in order: Your visit, Look and reading, On the wall, Sound and motion, Downloads, The guide, Help and about (a domain registers its own). An area switched in another element shows that switch as a reference (On the wall: Main AR; Downloads, Help and about: here); Look and reading and Sound and motion are never off (the text size and Reduce motion are accessibility). *Item list: SectionRegistry, scope settings.* |
| › Your visit › Exploring together | decided | `P.profile.together` | `ap:set` | The visitor's own switch. *options Yes, together · Just me; default false.* *Note: Not set in profileDefaults (undefined); read as === true, so false is the default.* |
| › The guide › Quiz along the tour → exp.games | decided | `P.prefs.rallyAlong` | `ap:set` | Off · At stops; shown while 6.2's quiz rally allows Along a route. |
| › The guide › Suggestions | decided | `P.prefs.suggest` | `ap:set` | From this visit · What I look at · Off. *options From this visit · What I look at · Off; default "visit".* |
| › Show me tips and questions again (button) | decided |  | `ap:set` | Resets what the guide has already asked. |
| › Maps app | decided | `P.prefs.maps` | `ap:set` | Ask each time · Google · Apple · Your phone's map app (a geo: link). |
| › Sound of the place | decided | `D.app.settings.ambience` | `set:ambience` | The wall's ambient sound: On · Off, its volume. *options Yes · No; default true.* *Note: The visitor's own On/Off is P.vis.ambience (default true); the Lab has no author volume key for it.* |
| › **Sound and motion › Sounds · Vibration** | decided |  | `s5settings` | The visitor's two switches: Sounds mutes the cues, the scenes and the place's sound, never the guide or the vibration; Vibration mutes the haptics. Offered when the app plays sounds or haptics (1.4). |
| › › Sounds | decided | `P.vis.sounds` | `s5settings` | The visitor's switch: mutes the cues, the scenes and the place's sound. *options On · Off; default true.* |
| › › Vibration | decided | `P.vis.vibration` | `s5settings` | The visitor's switch: mutes the haptics. *options On · Off; default true.* |
| › On the wall › Wall mini-map | decided | `P.prefs.minimap` | `ap:set` | The visitor's mini-map: Auto (the strip during a route, the mini-map where Find places it) · Always · Off. *options Auto · Always · Off; default "auto".* |
| › On the wall › Names on the wall | decided | `P.prefs.labels` | `ap:set` | The visitor's names on the places: On · Off. *options On · Off; default true.* |
| › On the wall › Arrows to places off the screen | decided | `P.prefs.pointers` | `ap:set` | The visitor's arrows: On · Off. *options On · Off; default true.* |
| › On the wall › Life on the tiles | decided | `P.prefs.life` | `ap:set` | The visitor's Wall Life: On · Off. *options On · Off; default true.* |
| Downloads | decided | `D.app.settings.downloads` | `set:downloads` | The packs a visitor keeps on the phone, and their size. *field app.screens:settings.downloads; options Yes · No; default true.* |
| Help and about | decided | `D.app.settings.help` | `set:help` | Visitor may change it: Settings offers the first pages again. *options Yes · No; default true.* |
| Help and about › New visitor (button) | decided |  | `set:help` | The visitor starts again: one confirm, then every saved slice but the downloads is cleared, with a new anonymous id and consent asked again. The researcher's Forget does the same. |
| What the app remembers (read only) | decided |  | `set:help` | Read only, one line a slice of the visitor's saved state: its owner and whether New visitor clears or keeps it; the visit's own memory is never saved. *source SaveSliceRegistry.* |

##### 1.3.4 · Main AR screen [D]

*the wall in the camera: the composer (the Mini, the AI button, Azu, the guide panel), the action bar, pointers, the hint, the strip*

- **Scope:** App · **Owner:** Screens and the phone · **Status:** decided · **Block:** M2 · **Shown:** built
- **Data:** `D.app.main`, `D.app.pointing`
- **Parts, in order:** `ap:main` Main AR screen · `ap:arcomp` Composer (APPU-B2) · `ap:bar` The action bar
- **Unity:** Runtime/UI/Screen (UI Toolkit screens)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Hint when the wall is out of view | decided | `D.app.main.hints.tracking` | `ap:main` | The AR session's words under the search when the wall is out of view: pointed away, too dark, moving fast, too far, lost, and after a few seconds finding the wall or finding it again. Off: the scan frame's corners and the mini-map only; the camera off and the flat wall's mark always show. *field app.screens:main.hints.tracking; options On · Off; default true.* |
| The AR states (read only) | decided | `AR_STATES (world/ar-states.js)` | `ap:main` | What each state of the AR session shows on the wall: Finding the wall (the scan frame; words after 3 s), Wall found (a visual only: the frame opens to the wall, the markers fade in), Pointed away (words + mini-map), Too dark / Moving fast / Too far (one line each), Lost (markers fade after 1 s, then words), Too close (Standing spots' own pill), Finding it again (the frame, markers ghosted; words after 4 s), the camera off (the flat wall, words + Turn on), a phone without AR (the flat wall's quiet mark). One notice at a time under the search, never over On tap, a card or a tour; Azu steps back while words show. *Note: Lab L3f: the states' prints design_review/l3f/s1_*.jpg, f_find / f_found / f_lost. Kit: TrackingHint gains the reasons (TooDark, MoveSlowly, ComeCloser, FindingAgain).* |
| A phone without AR | decided | `D.app.main.noAR` | `ap:main` | A phone that cannot run AR (or a visitor who prefers not to) opens on The flat wall (the wall's flat copy, moved by a finger, every marker, card, tour and story as offline; a small mark says so) or Explore (the list, as with no camera). *field app.screens:main.noAR; options The flat wall · Explore; default "flat".* |
| Without the camera | decided | `D.app.main.noCam` | `ap:main` | The camera not on (Continue without camera on its panel, or the phone's request refused): The flat wall (the default: the wall's photo with every marker, card, tour and story, and a quiet mark Turn on the camera that opens the camera's panel again) or Explore (the list is home, its first row Turn on the camera). Round L3g. *field app.screens:main.noCam; options The flat wall · Explore; default "flat".* |
| Top buttons (item list) | decided | `D.app.main.top.items` | `ap:main` | The round buttons after the search field, left to right: each an action from the registry, its icon and words, On/Off. An action already on the action bar shows there only. *Item list: actions (ACTION registry), scope app, at most 3.* *default null.* *Note: Default items: settings, arstatus.* |
| › AR button › Panel on a tap | decided | `D.app.main.arPanel.form` | `ap:main` | What a tap on the AR button opens. AR status (the default): the state (its dot, one plain line) and what to do, the camera, the tracking, the connection with the wall's packs, Use the wall's photo or Back to AR, Find the wall again, Settings. The state's words only: the state's notice as it shows by itself. The notices that come out by themselves on a new state stay the state's words either way. *field app.screens:main.arPanel.form; options AR status (every row) · The state's words only; default "status".* |
| › AR button › Connection row | decided | `D.app.main.arPanel.net` | `ap:main` | The AR status panel's Connection: online, slow or offline, and whether the visit pack is on the phone (read from the network and the packs, never copied). *field app.screens:main.arPanel.net; options On · Off; default true.* |
| › AR button › Find the wall again | decided | `D.app.main.arPanel.again` | `ap:main` | The AR status panel's Find the wall again: the session looks for the wall again, then locks on it. Shown while the camera is on and the wall is live. *field app.screens:main.arPanel.again; options On · Off; default true.* |
| › AR button › Offer the wall's photo | decided | `D.app.main.arPanel.photo` | `ap:main` | The AR notices of a session in trouble (finding the wall, moving fast, lost, finding it again) offer a choice: Use the wall photo (grey, it turns AR off: the flat wall) or Keep AR on (it folds the notice). Off: only the notice's close button; the AR status panel keeps its own row. *field app.screens:main.arPanel.photo; options On · Off; default true.* |
| Action bar › Buttons (item list) | decided | `D.app.main.buttons.items` | `ap:main` | The bar's buttons, left to right: each an action from the registry, its icon and words, On/Off (it replaces the five Button n picks). *Item list: actions (ACTION registry), scope app, at most 5.* *default null.* *Note: Default items: explore, menu, you.* |
| Action bar › Lit button | decided | `D.app.main.bar.highlight` | `ap:bar` | Which button the bar lights as the more important one: the guide's star (the default), the first or the last button. Its look is the Navigation bar's Highlight (1.2.5); it is lit, never chosen, until the visitor taps it. *field app.screens:main.barLit; options The guide's star · The first button · The last button; default "menu".* *Note: Built in the Lab (V7m): world/guide-button.js, components/nav.js. Unity: MainScreenHost.DrawBar.* |
| A phone held sideways | decided | `D.app.main.landBar` | `ap:bar` | Where the bar stands on a phone held sideways. Rail at the side (the default): a column at the trailing edge, so the wall keeps the screen's whole height (the scarce side); the Mini goes to the foot's left. Bar at the foot: the same bar as held up, centred at the format's max width; the wall loses its height under it. A tablet keeps the bar at the foot either way. *field app.screens:main.landBar; options Rail at the side · Bar at the foot; default "rail".* *Note: Lab: screen/main.js landBar, screen/formats.css. Unity: MainScreenHost (Rail).* |
| **Action bar › Fill · Labels · Shape** | decided |  | `ap:bar` | The bar's per-use props of the Navigation bar (1.2.5): fill, labels, shape. |
| › Fill | decided | `D.app.main.bar.fill` | `ap:bar` | The bar's background: blurred glass or the panel's colour. *cell theme-mode; options Glass · Solid; default "glass".* |
| › Labels | decided | `D.app.main.bar.labels` | `ap:bar` | Words under each icon, or icons only. *cell theme-mode; options Icon and words · Icon only; default "both".* |
| › Shape | decided | `D.app.main.bar.shape` | `ap:bar` | A rounded floating bar or edge to edge. *cell theme-mode; options Floating · Full width; default "floating".* |
| Pointing | decided | `D.app.pointing` | `ap:main` | Pointers to the places off the screen: Point to, How many (the one cap, 2 by default; the tour's docked bead counts), Pointer, How far. |
| The finding parts → app.screens.find | decided |  | `ap:main` | One reference row: each finding part's switch, place and words are 1.3.7 Find's. |
| Where am I · the wall strip | decided | `D.app.main` | `ap:main` | The mini-map and the route's wall strip are one element: folded to a bar, open on a tap. |
| The wall's welcome → exp.routes | decided |  | `ap:main` | Reference: the wall's welcome (On · Off, the wake, Play, Watch the wall, its words) is the routes' (6.1); this screen only shows it. *Note: Lab: D.app.welcome, drawn in ap:main; its key moves with its block (M10, owner routes).* |
| Mini position | decided | `D.app.main.miniPlayer` | `ap:arcomp` | Where the Mini (the card minimised, or on the wall) stands: Replaces the bar (the default: the action bar and its AI button give it their place; the guide capsule sits in the Mini) · Above the bar (the bar stays; the capsule sits in the AI button, -10 s and the caption in the Mini). On the wall it always takes the bar's place; the top row stays in every state. *field app.screens:main.miniPlayer; options Replaces the bar · Above the bar; default "bar".* |
| The guide capsule (read only) | decided |  | `ap:arcomp` | Passive: one component (Azu's face, the tour's progress as a ring, the voice wave; a tap pauses or resumes, -10 s beside it), in the Mini or in the AI button as the Mini position says. Unity: GuideCapsuleView. |
| Azu starts | decided | `D.app.main.azuStart` | `ap:arcomp` | Where Azu stands when a visitor first meets the wall: Floating, bottom left (the default) · In the AI button. The visitor's own place wins (a drag, Settings › The guide › Azu's place). *options Floating, bottom left · In the AI button; default "float".* |
| The visitor may move Azu | decided | `D.guide.azuDrag` | `ap:arcomp` | On: a drag moves Azu to either edge and he stays there; carried over the AI button, a "drop here" halo rings it and let go there he jumps in. Off: he stays where the author put him. *options On · Off; default true.* |
| AI button side | decided | `D.guide.gbSide` | `ap:arcomp` | Where the AI button stands when the bar does not hold it (on the card, during a tour at Compact): bottom left (the default) or bottom right; Azu beside it, on the inside. *options Left · Right; default "left".* |
| Guide panel | decided | `D.app.main.guidePanel.place` | `ap:arcomp` | Where the guide panel opens, the same place whoever opens it (the AI button or Azu), growing out of the one tapped: Sheet above the bar (the default, full width) · Centred card. What stands under it hides. *field app.screens:main.guidePanel.place; options Sheet above the bar · Centred card; default "sheet".* |
| Guide panel height | decided | `D.app.main.guidePanel.h` | `ap:arcomp` | The panel's height as a share of the screen (46 % by default, the token --ts-guide-panel-h), never past the top row; its rows scroll inside it. *field app.screens:main.guidePanel.h; range 30-60 %; default 46.* |

##### 1.3.6 · Explore and Today's city [D]

*the non-AR path: its sections in order, and the city map*

- **Scope:** App · **Owner:** Screens and the phone · **Status:** decided · **Block:** M2 · M9 · **Shown:** planned
- **Data:** `D.app.explore`, `D.app.main.minimap.city`
- **Parts, in order:** `ap:explore` Explore menu (M2) · `ap:city` Today's city (Lab: `g:10m`; M9; The map)
- **Unity:** Runtime/UI/Screen (UI Toolkit screens)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| **Explore menu** | decided | `D.app.explore` | `ap:explore` | The places, the stories, the tours, the moments and the search. |
| › Explore › Sections (item list) | decided | `D.app.explore.sections` | `ap:explore` | Explore's sections, in order: My list, Places, Stories, Tours, Games, Moments (a domain registers its own). One order per Audience (a cell: Fun's games and moments before the tours); the switches (Places, Tours, Stories) are each section's own, shared, inside its item. *Item list: section (SECTION registry, scope explore), scope explore.* *cell audience; default null.* *Note: One order per audience via scopeDeclare(['audience']).* |
| › › **Places · Tours · Search** | decided |  | `ap:explore` | Places and Tours: each its section's own switch, inside Sections; Search its own row. An entry's word defaults to its target's name. |
| › › › Places | decided | `D.app.explore.places` | `ap:explore` | Whether Explore lists the places. *options On · Off; default true.* *Note: Lab draws it as the section's switch inside Sections (no own row).* |
| › › › Tours | decided | `D.app.explore.tours` | `ap:explore` | Whether Explore lists the tours. *options On · Off; default true.* *Note: Same: inside Sections.* |
| › › › Search | decided | `D.app.explore.search` | `ap:explore` | One field that filters the places and tours. *options On · Off; default true.* |
| › › Stories | decided | `D.app.explore` | `ap:explore` | On · Off, inside Sections › Stories: one switch for the shelf and the card's Stories section. |
| › › Moments → exp.moments | decided |  | `ap:explore` | Reference: the moments Explore lists are 6.3 Moments', the wall's own. *Note: Settled from the code: Explore's Moments lists the wall's moments a visitor may start (D.wall.moments, wmVisitor); D.app.explore.stories is the Stories shelf's switch.* |
| › The shelf now (read only) | decided |  | `ap:explore` | Passive: its stories, kinds and the heard count. |
| **Today's city** | decided | `D.app.main.minimap.city` | `ap:city` | The map's second view, a screen of its own: the search's map gains On the wall · Today's city. *Note: Its switch is drawn today with Find's mini-map (`g:10m`, 1.3.7).* |
| › Today's city | decided | `D.app.main.minimap.city` | `ap:city` | A second view · Off. *effect: unproven in the Lab.* |
| › The city bar's profiles (read only) | decided |  | `ap:city` | Passive, code over this row: how much each audience is shown (content): Expert's street names (up to 8) and scale bar, Fun's few names; their type size follows the Style's scale and the visitor's text size, never the audience. The filters; Calm's cut. |
| › The pins and the legend (read only) | decided |  | `ap:city` | Passive: each place's pin carries the wall's condition badge (2.4 › Condition); the legend is drawn from that scale. |
| › Its layers → library.media-looks | decided |  | `ap:city` | Reference to 5.2 › Map layer looks. |
| › The oldest plan (read only) | decided |  | `ap:city` | Passive: the city bar shows the wall's oldest plan to Expert only (a fixed rule). *Note: This wall's example: Tinoco's 1650 plan.* |

##### 1.3.7 · Find [D]

*selection, search, filters, results, minimap, voice, keyword fields*

How a visitor finds the places: the search box, its filters and results, the wall mini-map and the voice (the main screen's finding parts, D.app.main). Today's city is 1.3.6's.

- **Scope:** App · **Owner:** Search and filters · **Status:** decided · **Block:** M10 · **Shown:** built (part) 1 of 4
- **Data:** `D.app.main`, `select_filter_search`, `search_fields`
- **Parts, in order:** `g:10` Select, Filter & Search (Unity-only) · `g:10s` Search box · `g:10f` Filters button · `g:10m` Wall mini-map
- **Unity:** SearchFilter.cs; TileStories.Find (WallLoupe, LoupePlan, FacetFilterRule)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** P24, P20.
- **Never owns:** the main screen's other parts (→ 1.3.4 Main AR); synonym groups (→ 8.2); a POI's keywords (→ 3.3.1); the answers to questions (→ 7.5); Today's city (→ 1.3.6); markers by the visit's interest (→ 2.4)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Unity's Select, Filter & Search section | Unity-only · M10 | `select_filter_search` | `g:10` | Selection, matching, typo tolerance, facets and dimming, results and views, keyword fields; Synonym Groups → 8.2. *Note: Becomes these rows, never drawn beside them (the field map: its block's kit).* |
| Search box | decided | `D.app.main` | `g:10s` | Search (at the top · off), Near …; Suggestions (On · Off); What it finds (Places · Places and sections · Everything, the default: a running game hides its answers and offers its hint row); Recent searches (On · Off); Filters (Categories and sections · Categories · Sections · Off); The map (On · Off); Voice (Fills the field, the default · Opens Ask · Off); its words (Aa). |
| › What it finds | decided | `D.app.main.search.finds` | `g:10s` | Places · Places and sections · Everything (the default): what a search lists; a running game hides its answers. *effect: unproven in the Lab.* |
| The search box's declarations (read only) | decided |  | `g:10s` | Passive: at most 5 results (4 at text L), Ask last, one typo from 5 letters, near you first; the strip and the loupe (160 pt, 200 at text L); every place can be found and tapped in the loupe. |
| Filters button | decided | `D.app.main` | `g:10f` | Filter button (it opens the search on its chips); the facets: categories, sections, interests, the places' fate. *Note: This wall's example: the 1755 fate.* |
| Era filter | later · M10 |  | `g:10f` | Expert: filter by era (proposed, data only). *Note: Designed in L10.* |
| Wall mini-map | decided | `D.app.main.minimap` | `g:10m` | When and where; Places on the map. |
| Minimap: size, projection, bounds | later · M10 |  | `g:10m` | The mini-map's geometry. *Note: Designed in L10.* |
| Voice indicator | later · M10 |  | `g:10s` | The listening indicator. *Note: Designed in L10.* |

#### 1.4 · Sound and haptics [D]

*every cue and its channels, the UI sounds and the audio mix*

A Cue is a named haptic plus a sound that a game, a card, a screen or an On-tap layout picks.

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** built (part) 1 of 3
- **Data:** `D.app.cues`, `D.app.effects.sound`
- **Parts, in order:** `ap:uicues` Cues · `s4h` UI sounds and the mix · `ap:cues` UI sounds, Cues and the mix (new; later)
- **Unity:** AudioSource one-shots; native haptics
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Every cue is here (D.app.cues: app/sound.json): the design system's six and the others in one list; 1.2.7 Effects and motion refers here.
- **Never owns:** what plays at once (→ 1.5); the guide's music (→ 7.1.2); sounds on the wall (→ their Media here); which sound a card event plays (→ 4.1); messages to the museum (→ 1.7 Feedback)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The cues (list) | decided | `D.app.cues.cues` | `ap:uicues` | Every named moment, a sound and a haptic: Tap, Open, Found, Reward, Soft oops, Page turn and the others a card, a game, a screen or the mascot picks by its name; quiet by default, the phone's silent mode and the visitor's switches keep them quiet. *default null.* *Note: 13 named cues; none is empty at start.* |
| › On | decided | `D.app.cues.cues[].on` | `ap:uicues` | Off: this moment stays quiet and still (no sound, no haptic). *options On · Off; default true.* *Note: Per cue item; on:true set on 7 cues, absent on the rest, and the engine treats only false as off.* |
| › Volume | decided | `D.app.cues.cues[].vol` | `ap:uicues` | Its own level, under the app's Volume. *range 0-1; default 1.* |
| › Haptic | decided | `D.app.cues.cues[].hap` | `ap:uicues` | Its vibration pattern (Soft · Medium · Strong above scales it). *options None · Selection tick · Light · Medium · Heavy · Success · Reward (success twice) · Warning · Double knock · Rumble; default "selection".* *Note: Per cue default differs (light, selection, success, medium...); 'selection' is the most common.* |
| › Sound (pick) | decided | `D.app.cues.cues[].snd` | `ap:uicues` | One of the UI sounds below, or None. *default "none".* *Note: Options are the UI sounds registry, names never ids; per-cue defaults differ.* |
| › Played by (read only) | decided |  | `ap:uicues` | Read only: the events that play it. *source CueRegistry.* |
| › Try (button) | decided |  | `ap:uicues` | Plays the cue as the visitor gets it. |
| UI sounds → app.design-system.effects.sound | decided |  | `s4h` | Reference: the named UI sounds and their volumes are 1.2.7 Effects and motion › Sound's (the one home). |
| The audio mix (read only) | decided |  | `s4h` | Read only: one table, the voice first, then a scene's sounds, the music bed, the sound of the place, UI sounds; one ducking rule: while the guide speaks every other layer plays at Under the voice (Guide 7.1). *source MixLayers.* *Note: Lab: phone/feedback.js MIX_LAYERS + mixGain (round L2e); D.app.sound.underVoice retired, merged into Under the voice (D.guide.musicDuck).* |

#### 1.5 · Policy [R]

*what plays at once, comfort on the wall, sound overlap, earbuds and the locked screen; performance*

No lower owner on purpose: a wall may only be quieter, never louder (its quieter overrides are 3.1.1's).

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** built (part) 5 of 8
- **Data:** `D.app.effectPolicy`, `D.app.offline`, `D.app.packs`
- **Parts, in order:** `pol:access` Accessibility and motion · `pol:fxmasters` Sound and vibration · `pol:fx` What plays at once · `pol:comfort` Comfort · `s1c` Sound · `pol:net` Without a network (M2a4) · `pol:packs` Packs and downloads (M2a4) · `pol:perf` Performance
- **Unity:** EffectDirector, EffectGateRule
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** a wall's budget and quieter overrides (→ 3.1.1, 3.1.5); the mix (→ 1.4); the packs (→ 5.5); a tour's look of the rest of the wall (→ 7.2 In the world)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Focus ring | decided | `D.app.theme.focus` | `pol:access` | Accent · Halo: the ring every focusable part shows. A design cell (Theme · Mode). On 1.5 Policy with the app's other switches (round V7d3). *source ThemeTable.Knob; cell theme-mode.* |
| Motion level | decided | `D.app.theme.motion` | `pol:access` | Follow · Calm · Reduced: the motion forms and duration sets. A design cell (Theme · Mode). On 1.5 Policy with the app's other switches (round V7d3). *source ThemeTable.Knob; cell theme-mode.* |
| Haptics | decided | `D.app.cues.haptics` | `pol:fxmasters` | Small vibrations on taps and moments; the visitor can turn them off in Settings › Sound and motion › Vibration (shown while this is On). *options On · Off; default true.* |
| Strength | decided | `D.app.cues.hapticsStrength` | `pol:fxmasters` | How strong every haptic is: Soft · Medium · Strong. *options Soft · Medium · Strong; default "medium".* |
| Sounds | decided | `D.app.cues.sound` | `pol:fxmasters` | Short UI sounds, Off by default (a museum visitor may have the sound on); never with the phone on silent; the visitor can turn them off in Settings › Sound and motion › Sounds. *options On · Off; default false.* |
| Volume | decided | `D.app.cues.volume` | `pol:fxmasters` | The cues' level, under which each cue's own volume sits. *range 0-1; default 0.5.* |
| **What plays at once** | decided |  | `pol:fx` | Showcase moments at once, loops in view, the visitor gate (read only). |
| › Showcase moments at once | decided | `D.app.effectPolicy.showcase` | `pol:fx` | How many showcase moments play at the same time on a wall. *range 1-3; default 1.* |
| › Loops in view | decided | `D.app.effectPolicy.loops` | `pol:fx` | At most this many Wall Life loops play at once. *range 1-6; default 3.* |
| › During a tour: the rest of the wall | decided | `D.app.effectPolicy.tour` | `pol:fx` | Whether the wall outside the place told dims during a tour. *options Dimmed · As is; default "dim".* |
| › Frame budget | decided | `D.app.effectPolicy.guard.budget_ms` | `pol:fx` | The longest a frame may take before loops step down. *range 16-50 ms; default 33.* |
| › Over the budget for | decided | `D.app.effectPolicy.guard.over_s` | `pol:fx` | How long frames stay over budget before a loop steps down. *range 1-5 s; default 2.* |
| › Back after | decided | `D.app.effectPolicy.guard.back_s` | `pol:fx` | How long frames stay under budget before every loop comes back. *range 5-20 s; default 10.* |
| › Unprompted things (read only) | decided |  | `pol:fx` | Read only: every notice and offer the app shows unasked, in the one manager's order (safety, system notices, then one at a time: the visitor's answer, asks, offers, remarks, tips), each with its class, its pacing and its owner's node, where it is edited. *source UnpromptedRegistry.* *Note: Lab: services/unprompted.js (round L2e); 36 records.* |
| **Comfort** | decided |  | `pol:comfort` | A tour on the wall: Dead zone, Grace before Away (1 s), Tilt for Lowered (45°), Longest phone-up (45 s), Lowering the phone (Rest view · Pause the tour). |
| › Dead zone | decided | `D.app.comfort.dead` | `pol:comfort` | The middle share of the screen inside which the tour balloon stays put. *range 40-80 %; default 60.* |
| › Grace before Away | decided | `D.app.comfort.grace` | `pol:comfort` | How long the place may be off the screen before the balloon lets go. *range 0.5-3 s; default 1.* |
| › Tilt for Lowered | decided | `D.app.comfort.tilt` | `pol:comfort` | How far under the horizon the phone tilts to count as lowered. *range 30-60 degrees; default 45.* |
| › Longest phone-up | decided | `D.app.comfort.phoneUp` | `pol:comfort` | How long the phone is held up before a tip says it may come down. *range 20-90 s; default 45.* |
| › Lowering the phone | decided | `D.app.comfort.lower` | `pol:comfort` | What lowering the phone does to a tour. *options Rest view · Pause the tour; default "rest".* |
| **Sound** | decided | `D.app.audio` | `s1c` | What plays at once: another sound starting, earbuds disconnecting, the locked screen. Unity: AudioSwitchRule, AudioInterruptionRule. |
| › When another sound starts | decided | `D.app.audio.overlap` | `s1c` | What the playing sound does when another one starts (an audio, a video): fade out and switch, lower the other, or queue the new one. *options Fade out and switch · Lower the other · Queue the new one; default "fade".* |
| › When earbuds disconnect | decided | `D.app.audio.earbuds` | `s1c` | Pause (the phones' own convention) or keep playing on the speaker. *options Pause · Keep playing on the speaker; default "pause".* |
| › With the screen locked | decided | `D.app.audio.lockScreen` | `s1c` | Pause, or keep playing so a walking visitor listens with the phone in a pocket. *options Pause · Keep playing; default "pause".* |
| **Without a network** | decided | `D.app.offline` | `pol:net` | The notice (Tell the visitor: Banner, then a mark · A mark only) and A slow network waits (D.app.offline.notice, .slowWait), then one read-only row per feature's form. |
| › Tell the visitor | decided | `D.app.offline.notice` | `pol:net` | When the network drops: a slim banner over the wall (You're offline, what still works, OK), folded after the slow network's seconds to a small Offline mark under the search; the mark opens it again. A mark only: just the mark. When the network is back: Back online, and what waited is sent. *field app.policy:offline.notice; options Banner, then a mark · A mark only; default "banner".* |
| › A slow network waits | decided | `D.app.offline.slowWait` | `pol:net` | Seconds a live request (an answer, a live voice) waits on a slow network before it takes its offline form. *field app.policy:offline.slowWait; range 3-15 s; default 6.* |
| › Each feature without a network (read only) | decided |  | `pol:net` | One row per form, from OfflineFormRegistry (each domain registers its own: the wall, the tours, You, Ask, a live voice, what is sent, links, the pack): its form on Mobile data, Slow and Offline, and the screens it shows on. *source OfflineFormRegistry.* |
| The second reviewer | later · M14 |  | `pol:fx` | Off; On for institutions. |
| Essential's budget (MB) | decided | `D.app.packs.essential` | `pol:packs` | What the app installs with. Past it: a warning on 5.5's meter, never a block. *field app.policy:packs.essential; range 20-200 MB; default 60.* |
| The visit pack's budget (MB) | decided | `D.app.packs.full` | `pol:packs` | The Full pack a visitor downloads. Past it: a warning on 5.5's meter, never a block. *field app.policy:packs.full; range 50-800 MB; default 250.* |
| The visit pack downloads | decided | `D.app.packs.wifi` | `pol:packs` | On Wi-Fi only (the default): on mobile data it waits for Wi-Fi (Settings › Downloads says so). On any network: it downloads on mobile data too, after the visitor's own tap. *field app.policy:packs.wifi; options On Wi-Fi only · On any network; default "wifi".* |
| Showcase streams | decided | `D.app.packs.stream` | `pol:packs` | A Showcase record (a large 3D or video) plays from the network. On Wi-Fi only: on mobile data or offline it shows its still. *field app.policy:packs.stream; options On Wi-Fi only · On any network; default "wifi".* |
| Social switches and moderation | later · M14 |  | `pol:fx` | For shared moments and visitor content (visitor content is never Media). |
| **Performance** | decided | `D.app.effectPolicy.guard` | `pol:perf` | How the app keeps its frame rate: the phone's tier (one scale for media, packs and effects), the frame guard, battery saver, and when Bright light turns on. |
| › The phone's tier (read only) | decided |  | `pol:perf` | Read only: the tier measured on the phone at its start (one scale: media, packs, effects), and what each tier allows. *source DeviceTierRule.* |
| › Frame budget (ms) | decided | `D.app.effectPolicy.guard.budget_ms` | `pol:perf` | The longest a frame may take (33 ms: 30 frames a second); over it for the time below, the loops in view drop one form, the least important first. *field app.policy:effects.guard.budget_ms; range 16-66 ms; default 33.* |
| › Over the budget for (s) | decided | `D.app.effectPolicy.guard.over_s` | `pol:perf` | How long the frames stay over the budget before a loop steps down (2 s). *field app.policy:effects.guard.over_s; range 0.5-10 s; default 2.* |
| › Back after (s) | decided | `D.app.effectPolicy.guard.back_s` | `pol:perf` | How long the frames stay under the budget before every loop comes back (10 s). *field app.policy:effects.guard.back_s; range 2-30 s; default 10.* |
| › Battery saver | later · M2a |  | `pol:perf` | When the phone saves its battery, the loops in view step down as under the frame guard. *Note: No Lab behaviour: designed with M2a's device state (its key is born there).* |
| › Bright light from | decided | `D.app.brightLight.threshold` | `pol:perf` | The camera's brightness (0-1) at which Bright light turns on (0.8 by default: a sunlit wall of pale tiles); the look Bright light gives is 1.2.2's. *field app.design:bright_light.threshold; range 0.5-1; default 0.8.* |

#### 1.6 · On every wall [I]

*app-level media and the media several walls share*

With one wall, everything stays in the wall's Media; this node opens when a second wall arrives.

- **Scope:** App · **Owner:** Services · **Status:** later · **Block:** M14 · **Shown:** later
- **Data:** `app.json`
- **Parts, in order:** `ap:everywall` On every wall (new; later)
- **Unity:** EffectUse at App scope
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| App-level Media here | later · M14 |  | `ap:everywall` | Uses that play on every wall. |
| App media | later · M14 |  | `ap:everywall` | The home of media several walls share. |
| Cross-wall routes [V] | later · M14 |  | `ap:everywall` | A read-only list; edited in 6.1. |

#### 1.7 · Feedback [D]

*what the visitor tells the museum and what the app measures: corrections, the opinion, study mode, consent, metrics, experiments*

One event schema (id, session, event, feature, audience, look, depth, language, variant, study, app). Nothing is measured before the visitor's Yes.

- **Scope:** App · **Owner:** Feedback · **Status:** decided · **Block:** M2 · M13 · **Shown:** built
- **Data:** `D.app.feedback`, `P.fb`
- **Parts, in order:** `ap:feedback` Feedback (M2a1)
- **Unity:** FeedbackSettings, FeedbackOutbox (Web3Forms; Unity Analytics; the study sheet by Apps Script), ConsentView, ExperimentRule, MetricsLogger
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** a place's Learn more links (→ 3.3.6); the Cues' haptics and sounds (→ 1.4)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Where messages go | decided | `D.app.feedback.endpoint` | `ap:feedback` | The form service and its form's name (Unity: Web3Forms, to the museum's email). |
| Suggest a correction · Add something | decided | `D.app.feedback.content` | `ap:feedback` | On · Off: every card's foot; a correction picks its block, then the field, the text now and the text proposed, the language and the app's version. Read by a person, applied by hand. |
| Ask for an opinion | decided | `D.app.feedback.ask` | `ap:feedback` | At a tour's or a route's end (the default) . At a route's end only . Never: five stars and a comment under What next?'s keepsakes, once a visit. Never in study mode: a study visit ends by the researcher's End the visit, whose surveys hold the opinion. *field app.feedback:ask; options At a tour's or a route's end · At a route's end only · Never; default "any".* |
| Study mode | decided | `D.app.feedback.study` | `ap:feedback` | Off . On: the surveys before the visit (after the visitor's Yes) and after it (the researcher's End the visit), in The surveys' order; study mode and the condition ride every event. *field app.feedback:study; options Off · On; default false.* |
| The surveys (list) | Unity-only · M13 |  | `ap:feedback` | An accordion: each questionnaire (the opinion, SUS, UEQ-S, the exit survey, the context questions, the wall's knowledge check) with its moment (before the visit, after it, not asked), its order and On . Off. SUS and UEQ-S are read only (their words the standard's, a draft warning until the validated translation is in); the exit and context questions are edited in place. |
| Adaptation: who decides | Unity-only · M13 |  | `ap:feedback` | Study mode: Researcher (the default) sets each visitor's condition on the researcher's panel, balanced by hand. Automatic: the visitor's Yes picks it from the anonymous id, kept for the visit. *field app.feedback:assign; options Researcher · Automatic; default "researcher".* |
| The study sheet (button) | Unity-only · M13 |  | `ap:feedback` | Pick a folder of session files pulled from the device: one row per session file (the scores, the condition, every answer) is written to tilestories-study-sheet.csv in that folder. |
| Compared (the experiments) | decided | `D.app.feedback.experiments` | `ap:feedback` | An accordion: How places show (Markers · Outlines), Depth (Quick · Normal), The style (Premium · Playful); each Off · On; one option a visitor, from the anonymous id, kept for the visit, logged on every event. It picks any declared scope field. |
| Automatic metrics | decided | `D.app.feedback.metrics` | `ap:feedback` | On, after consent (the default) · Off (a wall with no analytics account). *field app.feedback:metrics; options On, after consent · Off; default true.* |
| The event's fields (read only) **DEV** | decided |  | `ap:feedback` | Read only: the one schema. |
| The consent's words (Aa) | decided | `D.words.tx` | `ap:feedback` | Aa. *cell language; default null.* |
| The live log **LAB** | decided | `LAB` | `ap:feedback` | The outbox, Export JSON, the sheet's CSV. |
| **Who may say yes alone** | decided |  | `ap:feedback` | The age from which a visitor consents alone (study mode: the study's; else the metrics'); younger: the guardian's consent, then the child's assent. |
| › In study mode | decided | `D.app.feedback.ages.study` | `ap:feedback` | 18 (the research norm); the ethics approval may change it. *field app.feedback:ages.study; range 13-21; default 18.* |
| › For the metrics | decided | `D.app.feedback.ages.metrics` | `ap:feedback` | 13 (Portugal's digital consent age, Lei 58/2019). *field app.feedback:ages.metrics; range 13-18; default 13.* |
| The event list v1 (read only) **DEV** | decided |  | `ap:feedback` | Read only: each event a feature and an ev, with the session id, the version and build; a block adds its own when it is built. *source EventListV1.* |
| The session's file (read only) **DEV** | decided |  | `ap:feedback` | Read only: one JSON line an event, one file a session on the tablet; nothing without consent; Export sessions shares it (no cable). *source SessionFileSink.* |
| The guardian's consent and the child's assent (Aa) | decided | `D.words.tx` | `ap:feedback` | Their words, in every language (the child's in a child's words). *cell language.* *Note: Interface words: cell = language only.* |

#### 1.8 · Together [R]

*several phones on one wall: shared play, its roles and its words*

Several phones on one wall: one leads, the others follow or explore.

- **Scope:** App · **Owner:** Several phones · **Status:** decided · **Block:** M8 · **Shown:** planned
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
| A moment shared by several phones | later · M8 |  | `exp:sharedplay` | A moment started on one phone plays on the others. |

#### 1.9 · After the visit [D]

*what a visit leaves: What next?, the keepsakes and the album*

The tour's end and what a visitor keeps.

- **Scope:** App · **Owner:** The album and the end · **Status:** decided · **Block:** M11 · **Shown:** planned
- **Unity:** Album/Runtime
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

##### 1.9.1 · What next? [D]

*the tour's end: its sections, its small actions, the keepsakes and the opinion*

- **Scope:** App · **Owner:** The album and the end · **Status:** decided · **Block:** M11 · **Shown:** planned
- **Parts, in order:** `ap:whatnext` What next? (Lab: `s7end`; The album and the end)
- **Unity:** Album/Runtime (What next?, keepsakes, the album)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Sections (item list) | decided | `D.guide.teSec` | `ap:whatnext` | What next?'s sections, in order, On/Off: each section's options inside its item. *Item list: SectionRegistry, scope guide.* |
| › Suggested questions | decided | `D.guide.teSec.qs` | `ap:whatnext` | On · Off, its place in the panel. |
| › Ask right away | decided | `D.guide.teSec.ask` | `ap:whatnext` | On · Off, its place. |
| › Explore nearby | decided | `D.guide.teSec.near` | `ap:whatnext` | On · Off, its place. |
| › Go see it | decided | `D.guide.teSec.city` | `ap:whatnext` | On · Off, its place: the place's spot today, Directions, See it in Street View (a link). |
| Small actions (item list) | later · M11 | `D.guide.teSec.act` | `ap:whatnext` | On · Off, its place. *Item list: ActionRegistry, scope guide.* *Note: Designed in L11.* |
| The keepsakes → app.after-the-visit.capture-and-share | decided |  | `ap:whatnext` | Reference to Capture and share. |
| The opinion → app.feedback | decided |  | `ap:whatnext` | Reference to 1.7 › Ask for an opinion (five stars and a comment under the keepsakes). |

##### 1.9.2 · Capture and share [D]

*the keepsakes: the postcard, the selfie, the visit card, the story and the clip*

- **Scope:** App · **Owner:** The album and the end · **Status:** decided · **Block:** M11 · **Shown:** planned
- **Parts, in order:** `ap:capture` Capture and share (The album and the end) · `ap:capstory` The postcard as a story (The album and the end) · `ap:clip` A short clip (The album and the end)
- **Unity:** Album/Runtime (What next?, keepsakes, the album)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Capture and share | decided | `D.app.capture.on` | `ap:capture` | On · Off. |
| Where it is offered | decided | `D.app.capture` | `ap:capture` | At the route's end · Only in What next?. |
| The postcard · The selfie composite | decided | `D.app.capture` | `ap:capture` | Each On · Off. *until app.after-the-visit.capture-and-share.buttons.* |
| The frame | decided | `D.app.capture` | `ap:capture` | A clean tile frame · the sticker frame (a design cell: Style · Mode). |
| Fun's stickers and find count | decided | `D.app.capture` | `ap:capture` | On · Off. |
| The credit line (read only) | decided |  | `ap:capture` | Read only, fixed; its words in Aa. |
| The visit card | decided | `D.app.capture.card` | `ap:capture` | Its rows: the time, the strip and the path as walked, the places seen, Fun's stamps, Expert's quiz score, the photo, To see in the city, Your stories. |
| The postmark | later · M11 |  | `ap:capture` | The wall's year on the postcard (data only so far). |
| The postcard as a story | decided | `D.app.capture.story` | `ap:capstory` | On · Off: stickers, words and a finger brush before Share; its stickers and brushes read only. |
| A short clip | decided | `D.app.capture.clip` | `ap:clip` | On · Off: Record ten seconds of the wall, the preview, Share (Unity: the native recorder). |
| Buttons (item list) | later · M11 | `D.app.capture` | `ap:capture` | The keepsake sheet: share, selfie, postcard, card; each an action, its icon and words. *Item list: ActionRegistry, scope keepsake.* *Note: Designed in L11.* |
| Clip › Buttons (item list) | later · M11 | `D.app.capture.clip` | `ap:clip` | The clip's buttons: share, again. *Item list: ActionRegistry, scope keepsake.* *Note: Designed in L11.* |

##### 1.9.3 · Album [D]

*stickers, sets, stamps and medals*

- **Scope:** App · **Owner:** The album and the end · **Status:** decided · **Block:** M11 · **Shown:** planned
- **Parts, in order:** `ap:album` Album (The album and the end)
- **Unity:** Album/Runtime (What next?, keepsakes, the album)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Album | decided | `D.app.album` | `ap:album` | On · Off, per style. Shown by Audience (Fun), its own switch; never by Style. |
| Sticker when a place is found | decided | `D.app.album` | `ap:album` | Fun only; Expert has no stickers. |
| Sets (read only) | decided |  | `ap:album` | Passive, from the wall's sections (3.2): a set's places and finds; a set complete offers Hear the set's story. |
| Stamps · Route stamps (read only) | decided |  | `ap:album` | Passive: a place's stamp, one automatic stamp per route. |
| Medals → exp.games | decided |  | `ap:album` | Reference to 6.2 › Medals. |

### Tab 2 · Marker Config

**Block:** M3 · **Shown:** built (part)

> How markers look and behave: the looks every wall shares (On tap, App) and this wall's taxonomies and picks (Wall). A POI only picks from here; the wall itself (tracking, media, theme) is in Places › The wall.

A mixed tab: 2.7 On tap is the app's, the rest this wall's. Unity's existing Global Scene sections become these nodes' rows, never drawn beside them.

#### 2.1 · Categories [D]

*the category table: words, colour, symbol*

Categories are what a place is; the interests are 8.2's (kind Interest).

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built
- **Data:** `D.wall.cats`, `category_styles`
- **Parts, in order:** `cat:table` The categories (Lab: `cat:table`, `g:1`)
- **Unity:** Marker › Category Symbols (MarkerDesign.cs), DefaultCategoryStyles
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Unity's Marker › Category Symbols section becomes these rows, never drawn beside them (P14).
- **Never owns:** a POI's category (→ 3.3.1); the symbol files (→ 2.4 Symbols); the interests (→ 8.2)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Each category (list) | decided | `D.wall.cats` | `cat:table` | Its label (every language), colour and symbol pick; its use count includes the places that have it as Also. |
| Each category's keywords | decided | `D.wall.cats` | `cat:table` | The search's extra words for a category. |

#### 2.2 · Hierarchy Levels [D]

*what shows at each level of the wall, and the looks each level picks*

Each level's picks override the wall's defaults (2.4); a POI's override the level's. Which places show at each depth is 1.1 › Depth › Places.

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built (part) 1 of 2
- **Data:** `D.wall.levels`, `hierarchy_levels`
- **Parts, in order:** `g:6` Hierarchy Levels (Unity-only) · `lv:looks` The wall's levels
- **Unity:** Hierarchy Levels (GlobalScene.cs); its Aa button → Label style
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Unity's Hierarchy Levels section | Unity-only · M3 | `hierarchy_levels` | `g:6` | Layers, picks and each level's own declared values: size, show label, label style, marker effect picks, spin ring, reveal delay and duration, facing, keywords. *Note: Becomes these rows, never drawn beside them (the field map: its block's kit).* |
| Each level (list) | decided | `D.wall.levels` | `lv:looks` | Its Name (every language), Priority (Hub 1, Landmark 2, Detail 3), its layers and picks (point, region, model); its On tap: a recipe of 2.7 (the app's by default; the Detail level ships Minimal); a passive Used for line. |
| + Add a level · Remove (button) | decided | `D.wall.levels` | `lv:looks` | A new level goes last with the next Priority; a removed level's places fall back to the last level; one Undo step each. |

#### 2.3 · Labels and tags [D]

*the marker label looks and the tag looks*

Who picks a label look: a point look names one, a level's Label style overrides it, a POI's pick overrides the level's.

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built (part) 2 of 4
- **Data:** `label_*`, `D.wall.labelNumbers`
- **Parts, in order:** `g:0` Labels, Text & Fonts (Unity-only) · `tag:playing` Playing · `lb:numbers` Numbers on the places · `wc:labels` In the world (M3)
- **Unity:** LabelsAndFonts.cs; tag looks new
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The marker label looks | Unity-only · M3 | `label_*` | `g:0` | Shown (always, on tap, off), chip or halo, gap, size, face (a pick from 1.2's Fonts), position. *Note: Becomes these rows, never drawn beside them (the field map: its block's kit).* |
| Playing | decided | `D.app.tagPlaying.*.pic` | `tag:playing` | Each tag kind the tour on the wall plays a place in (its picture or words only). *effect: unproven in the Lab.* |
| Numbers on the places | decided | `D.wall.labelNumbers` | `lb:numbers` | Off · On: each place's name on the wall starts with its number, the same as Today's city's pins. |
| In the world | decided | `D.wall.labels.world` | `wc:labels` | The places' names: turn as their marker and the marker's ratio (declared, read only) · Under an open control; an empty field inherits the general rules (2.5 In the world), else the framework's default (WorldClasses), shown greyed; a set value carries Own · Reset. Default: hide. |

#### 2.4 · Markers [D]

*the marker looks, the condition scale and the marker's time*

The wall's default picks are design cells (Style · Mode).

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built (part) 4 of 5
- **Data:** `D.effects.looks`, `D.effects.picks`, `D.wall.conditions`, `effect_defaults`, `badge_categories`, `outline_levels`
- **Parts, in order:** `mk:looks` Marker looks (Lab: `mk:looks`, `g:5`) · `cond:table` Condition (Lab: `cond:table`, `g:3`, `g:4`) · `mk:time` Through time (Time) · `mk:rank` Markers by the visit's interest · `wc:markers` In the world (M3)
- **Unity:** MarkerDesign.cs, Effects.cs; SpriteKeyLibrary (IconLibrary.asset); MarkerSymbolTexturePostprocessor.cs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Unity's Badge and Outline sections become the Condition scale's rows; its Marker effects section becomes the marker effect looks (P14).
- **Never owns:** a POI's pick (→ 3.3.3); a level's pick (→ 2.2); label looks (→ 2.3); what appears around a tapped marker (→ 2.7 On tap); media looks on the wall (→ 5.2)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Marker looks (list) | decided | `D.effects.looks` | `mk:looks` | Point, region and marker effect looks (pulse, ripples, halo, beacon), intro, idle, how the marker reacts to a tap; each named, based on a framework look, Used by N. A point look's label style: Content plate (the default: the story's own words on the wall, a dense paper plate with the display face and the motif's top; Playful's Fredoka on a drawn plate), Glass chip or Words with a halo. *Note: The Lab's look "Classic" is named Pin (P16).* |
| The wall's default picks | decided | `D.effects.picks` | `mk:looks` | Point, region and marker effect: design cells (Style · Mode). On tap's default is 2.7 › Recipe (one cascade: the app's, a level's, a place's). |
| Condition (list) | decided | `D.wall.conditions` | `cond:table` | The one scale: each step's words, order, outline (level and line style), badge symbol and colour; read by the marker's ring and badge, the card's Status and Compare Points, and Today's city's pins and legend. |
| Through time | decided | `D.wall.timeMarkers` | `mk:time` | One mode per wall: Before it was built (Hide · Ghost · Always shown); Once it is gone (Hollow · Faded); Its year by the name (Short "–year" · Full "until 1755" · On focus). *Note: Data in Unity since M4e1: markers.json time_markers (TimeMarkersSettings), read by PlacePresenceRule; drawn by MarkerTimeRow.* |
| A region look's media fill | later · M3 |  | `mk:looks` | Fit, opacity, plays. *Note: Designed in L3.* |
| The wall's default label pick | decided | `markers.json › default_label_look` | `mk:looks` | Beside the marker picks; the tag on tap is 2.7's Recipe. *effect: unproven in the Lab.* *Note: No Lab key (the Lab never drew it): the Unity field its block names.* |
| Symbols | Unity-only · M3b |  | `mk:looks` | The wall's symbol set and the outline ring sprites (MarkerAssets/), a one-POI symbol (Used by 1), the framework's symbols read only. |
| Markers by the visit's interest | decided | `D.wall.topicRank` | `mk:rank` | On · Off: while an interest route plays or a search filter is on, its places' markers grow (1.3x) and the rest shrink (0.8x). *Note: The Lab's label says "topic" (P6).* |
| In the world | decided | `D.wall.markers.world` | `wc:markers` | The places' markers: Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control (size: cm per level, 2.2; at least 44 px); an empty field inherits the general rules (2.5 In the world), else the framework's default (WorldClasses), shown greyed; a set value carries Own · Reset. Defaults: face the camera, up = the world's, hide. |
| › In the world › Turn · At least on the screen | decided | `D.wall.markers.world.turn.mode, D.wall.markers.world.turn.cap, D.wall.markers.world.size.min` | `wc:markers` | Data only before the tablet session (V7f2): W5 (markers enter the container) builds the 44 px floor and the turn. *effect: unproven in the Lab.* |

#### 2.5 · In the world [D]

*what this wall changes of the App tab's In the world (1.2.8): the same fields, empty = the App's; how markers face, thin out and make room*

Only this wall's changes to the world container (the App tab's 1.2.8 In the world: the screen band, the default turn cap, under an open control, the classes, guiding to the place), each field empty = the App's; then Unity's existing sections, kept as they are (the Lab draws them locked).

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built
- **Data:** `world.json (this wall's changes: the same fields as app/world.json; no file = the App's)`, `orientation_settings`, `lod_settings`, `displacement_settings`
- **Parts, in order:** `g:world` This wall changes (M3) · `g:2` Orientation (Unity-only) · `g:7` LOD (Unity-only) · `g:9` Displacement (Unity-only)
- **Unity:** WorldDocument (the wall's override) + WorldClassResolver (Wall/Runtime/Rules/World); Orientation.cs, LodZoom.cs, Displacement.cs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Screen band margin | decided | `D.wall.world.band.margin` | `g:world` | The free band every piece keeps inside: the screen less this margin, the top row, the bar and every open control reaching below 60 % of the screen's height (that share a rule in code, ScreenBandRule.LowShare). Empty: the App tab's (1.2.8). A typed field with its step. Unity: ScreenBandRule. *range 0-40 px.* |
| Turn, at most (default) | decided | `D.wall.world.turn.cap` | `g:world` | The cap every capped piece takes unless its class or its own In the world sets one. Empty: the App tab's (1.2.8). *range 0-90 deg.* |
| Under an open control (default) | decided | `D.wall.world.hide` | `g:world` | What a piece does under an open control unless its class or its own In the world says. Empty: each class's default (panels, Azu, markers, names hide; lines fade; patches stay). *options Hides · Fades · Stays.* |
| Classes › Wall panel | decided | `D.wall.world.classes.panel` | `g:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Opens at (cm on the screen) · Follows walking (%) · Pinch, at most (% of the short side) · Under an open control · Line, at most (Wall panel, 3D object) · In front of the wall (cm; On tap stops at 12). Empty: the App tab's (1.2.8). Framework: On tap, the card on the wall: turns toward the camera up to 30°, opens at 6 cm on the screen, follows walking 50 %, 20-60 % of the short side, pinch up to 90 %, hides, line 60 cm, 10 cm in front of the wall. |
| Classes › Azu + balloon | decided | `D.wall.world.classes.azu` | `g:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control · Line, at most (Wall panel, 3D object). Empty: the App tab's (1.2.8). Framework: faces the camera, 15 cm, 64-96 px, hides. |
| Classes › Marker | decided | `D.wall.world.classes.marker` | `g:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control · Line, at most (Wall panel, 3D object) · In front of the wall (cm; a place on a flat wall only). Empty: the App tab's (1.2.8). Framework: up = the world's, the level's cm, at least 44 px, hides, 5 cm in front of the wall. |
| Classes › Label | decided | `D.wall.world.classes.label` | `g:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control · Line, at most (Wall panel, 3D object). Empty: the App tab's (1.2.8). Framework: as its marker, the marker's ratio, hides. |
| Classes › Line | decided | `D.wall.world.classes.line` | `g:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control · Line, at most (Wall panel, 3D object). Empty: the App tab's (1.2.8). Framework: on the wall, 0.4 cm, at least 1 px, fades. |
| Classes › Patch | decided | `D.wall.world.classes.patch` | `g:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control · Line, at most (Wall panel, 3D object). Empty: the App tab's (1.2.8). Framework: on the wall, exact cm on the tiles, stays. |
| Classes › 3D object | decided | `D.wall.world.classes.object3d` | `g:world` | A row of the classes table, collapsed (the class, who declares it, what this level changes): Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control · Line, at most (Wall panel, 3D object). Empty: the App tab's (1.2.8). Framework: a model laid in the world (the 3D item page, See it here in 3D; 1.2.8 › 3D in the world): turns up to 30°, the model's cm, 20-60 % of the short side, hides, line 60 cm. |
| Guiding to the place › Squeezed from | decided | `D.wall.world.guide.squeeze_m` | `g:world` | Its place off the screen this far on the wall from its anchor: the panel slides to the edge the line leaves by and is squeezed against it, the chevron and the glow lit there (AT-42). Empty: the App tab's (1.2.8) (2 m). Unity: EdgeGuideRule (WC-U2). *range 1-6 m.* |
| Guiding to the place › Bursts at | decided | `D.wall.world.guide.burst_m` | `g:world` | This far it bursts into the small panel at that edge: photo and name, a gold rim, the chevron blinking (AT-34/41). Always past Squeezed from, else a warning and the framework's pair. Empty: the App tab's (1.2.8) (4 m). *range 2-10 m.* |
| Placing hints › Snap from (overlap) | decided | `D.wall.world.placing.snap_overlap` | `g:world` | A piece snaps into its place on the wall once it covers this share of its spot. Empty: the App tab's (1.2.8) (10 %). *range 5-95 %.* |
| Placing hints › After it snaps | decided | `D.wall.world.placing.hold` | `g:world` | What a snapped piece does on this wall when the visitor turns the phone away: Follows the visitor (waits at the edge, flies back) or Stays on the wall. Empty: the App tab's (1.2.8) (Follows the visitor). *options Follows the visitor · Stays on the wall.* |
| Placing hints › Lets go under · Comes back at | decided | `D.wall.world.placing.keep_share` | `g:world` | On this wall: a following piece lets go under this share of its place in view and comes back at the second. Comes back at must be above Lets go under. Empty: the App tab's (1.2.8) (50 % and 60 %). *range 20-95 %.* |
| At once › Overlap · Overlap at most | decided | `D.wall.world.arrange.overlap` | `g:world` | On this wall: how much a newer floating piece covers the one before it, and how far that may grow before the oldest goes back. Empty: the App tab's (1.2.8) (10 % and 50 %). *range 0-80 %.* |
| At once › Layers apart | decided | `D.wall.world.arrange.step_cm` | `g:world` | On this wall: how far apart the floating pieces' depth layers are. Empty: the App tab's (1.2.8) (5 cm). *range 0-50 cm.* |
| At once › Smallest on screen | decided | `D.wall.world.arrange.min_cm` | `g:world` | On this wall: the smallest a floating piece is drawn on the screen. Empty: the App tab's (1.2.8) (3 cm). *range 1-20 cm.* |
| At once › At most | decided | `D.wall.world.arrange.at_most` | `g:world` | On this wall: the most floating pieces out at once. Empty: the App tab's (1.2.8) (10). *range 1-10.* |
| Off the wall › Fades after | decided | `D.wall.world.off_wall.fade_after_s` | `g:world` | How long the wall must be really lost before its content fades. Empty: the App tab's (1.2.8) (1 s). *range 0.5-5 s.* |
| Off the wall › Ask after | decided | `D.wall.world.off_wall.ask_after_s` | `g:world` | How long the wall must be really lost before the question shows. Empty: the App tab's (1.2.8) (2 s). *range 1-10 s.* |
| Off the wall › Found notice for | decided | `D.wall.world.off_wall.found_s` | `g:world` | How long the «Wall found» notice stays. Empty: the App tab's (1.2.8) (4 s). *range 2-10 s.* |
| Off the wall › Wall plan after | decided | `D.wall.world.off_wall.plan_after_s` | `g:world` | How long the wall must be out of view before the wall plan shows. Empty: the App tab's (1.2.8) (1 s). *range 0.5-5 s.* |
| Flight › Switch | decided | `D.wall.world.fly.switch_ms` | `g:world` | The flight of a piece between the screen and the wall when the visitor switches a page to the wall (and back). Empty: the App tab's (1.2.8). *range 0-1000 ms.* |
| Flight › Item to item | decided | `D.wall.world.fly.item_ms` | `g:world` | The flight from one item's piece to the next on the wall. Empty: the App tab's (1.2.8). *range 0-1000 ms.* |
| Flight › Printer | decided | `D.wall.world.fly.print_ms` | `g:world` | The printer's flight: a picture leaves the dock's top edge tilted as the text scrolls past it, flies with its trail and lands at its spot (or rests in the world). Empty: the App tab's (1.2.8). *range 0-1000 ms.* |
| Visitor position › Fills the screen | decided | `D.wall.world.standing.fill` | `g:world` | The share of the screen a piece should fill at its best spot, for this wall. Empty: the App tab's (1.2.8). *range 40-60 %.* |
| Orientation | Unity-only · M3 | `orientation_settings` | `g:2` | How markers, labels and badges face the camera. |
| LOD | Unity-only · M3 | `lod_settings` | `g:7` | How much detail shows with the distance. |
| Displacement | Unity-only · M3 | `D.wall.displacement` | `g:9` | How labels make room for each other: algorithm, who gives way, overlap, max move, leader lines. |

#### 2.7 · On tap [D]

*what a tap on a place shows: its looks, its buttons, where it stands*

What a tap on a place shows: its looks [D], the app's default, and the Immersive card's float composed from parts (a Recipe per Style, each part overridable).

- **Scope:** App · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built
- **Data:** `D.app.onTap`, `D.app.onTap.compose`, `D.app.onTap.recipe`
- **Parts, in order:** `tap:looks` On tap · `wc:ontap` In the world (M3)
- **Unity:** Runtime/UI/Screen (UI Toolkit screens)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Recipe | decided | `D.app.onTap.recipe` | `tap:looks` | The first row: one pick sets every part of the panel a tap opens: Plaque · Balloon bunch · Bubble · Fan-out (Floating panels) · Panel + ring (Radial) · Constellation · Signpost · Pinned note · Lectern · Minimal · Sheet with tiles · Card only. A design cell per Style x Mode: Premium's Fan-out (the picture bleeding under a soft scrim, a pencil line round the model, layered), Playful's Balloon bunch (both modes). A level or a place may pick its own (2.2, 3.3.3). Picking a recipe puts back the overrides that no longer work with it and names them. |
| Its categories → global.categories | decided |  |  | Reference: the panel's symbol and category name are 2.1 Categories'. |
| **Compose** | decided | `D.app.onTap.compose` | `tap:looks` | Body first, then one row per part, each its own registry (an option's Unity path in its (i)); "From the recipe" first; an overridden part shows a dot and Back to the recipe. An option that cannot work with the parts above is greyed with its reason and cannot be picked (a possible one that looks poor stays pickable); a part the body does not draw is a read-only line; only a Body or Recipe pick moves other parts, and the note names each. Design cells (Style · Mode). |
| Compose › Body | decided | `D.app.onTap.compose.body` | `tap:looks` | The first row; it never changes by another pick or by turning the phone. Plaque (shadow box) · Bubble · Card · Lectern · Balloon · Signpost · Pinned note · None (buttons only) · Sheet with tiles · Card only (W's, merged). Its Coming soon words sit under it. |
| Compose › Layers | decided | `D.app.onTap.compose.layers` | `tap:looks` | Single · Fan-out · Constellation (flat plates: a Plaque, Bubble or Card body, else greyed; Constellation 600 pt wide only: a phone yields to Single and says so). |
| Compose › Body colour | decided | `D.app.onTap.compose.tint` | `tap:looks` | The look's · Story (sky) · Guide (sun) · Save (coral) · Media (mint) · Play (grape): the body's ground a role token, its words the role's ink (4.5:1); Balloon, Bubble and Card only, and only where the look tells the roles apart (else greyed). |
| Compose › Picture | decided | `D.app.onTap.compose.picture` | `tap:looks` | Arch window (recessed) · Bleed with scrim (its scrim the least for 4.5:1 on the picture's own pixels) · Round portrait · Top strip · Picture piece (a balloon in the bunch, a floating plate beside a panel) · None. Every picture covers its frame, centred on the place; a balloon holds only its words (the others greyed). |
| Compose › Buttons place | decided | `D.app.onTap.compose.place` | `tap:looks` | In the body (one row) · Arc round the marker · Floating beside the body · On strings (the bunch: small balloons close round the body, each tied onto the one main string to the marker). |
| Compose › Button look | decided | `D.app.onTap.compose.look` | `tap:looks` | Pill + glass discs · Role discs with lips · Mini balloons (role colours, seeded sizes; greyed in the body) · Chips. Media shows it is open (the kit's open state) while its sub-buttons show. |
| Compose › Line | decided | `D.app.onTap.compose.line` | `tap:looks` | Straight · String · Spring · Rod (brass) · Post (wood) · Pencil · None (greyed with the buttons on strings). Every Line draws with every body that draws a line. |
| Compose › Line route | decided | `D.app.onTap.compose.route` | `tap:looks` | Around the model (greyed for a rod or a post) · Direct (x-ray, dashed behind it); not used without a line. |
| Compose › Marker with a model or region | decided | `D.app.onTap.compose.marker` | `tap:looks` | Show (the default: the marker in its selected state while On tap is open) · Small dot · Hide (greyed with the arc). The wall's; a place may pick its own, 3.3.3. |
| Compose › Sub-buttons open | decided | `D.app.onTap.compose.sub` | `tap:looks` | Inline swap (greyed on a balloon) · Arc fan · Ring turn (with the arc only) · Float up. |
| Compose › Lift | decided | `D.app.onTap.compose.lift` | `tap:looks` | Flat on the wall · Lifted in front (10 cm, capped) · Layered pieces (the picture, the words and the buttons each a plane at its depth, real parallax; needs pieces apart). Fan-out's default: Layered. |
| Compose › Entrance | decided | `D.app.onTap.compose.entrance` | `tap:looks` | Grow from the line's end · Inflate · Pop · Swing · Slap · Fly from the marker. |
| Compose › Idle motion | decided | `D.app.onTap.compose.idle` | `tap:looks` | None · Bob · Sway (one of the 3 loops in view; Calm half, Reduce Motion still). |
| Line widths (read only) | decided |  | `tap:looks` | Read only, from the code: the line 3 pt with a 2 pt halo, the ring 24 pt, the joint 9 pt; the bunch (a small balloon 6 pt off the body, its seeded size, its tie on the main string 16-34 pt from the body); the lift (10 cm, at most 12; layered: the picture 0.35, the words 0.65, the buttons 1 of it). *source OnTapFacingRule, OnTapLine, OnTapBunchRule, OnTapDecl.* |
| Buttons (item list) | decided | `D.app.onTap.buttons` | `tap:looks` | The row a tap on a place shows, left to right: each button's action, icon and label (one field per language, in its own item); Save holds its Saved label; the Media item holds its sub-buttons. At most 5 shown, never wrapping. *Item list: ActionRegistry, scope place, at most 5.* |
| Buttons › Save › Label when saved | decided | `D.words.tx.tap_saved` | `tap:looks` | In the Save button's item: its words once the place is in My list, in every language. |
| Buttons › Media › Its sub-buttons (item list) | decided | `D.app.onTap.media` | `tap:looks` | Inside the Media button's item (locality): what Media offers, each with its action, icon and label; one medium shows its own button, several open from Media (Compose › Sub-buttons open). *Item list: ActionRegistry, scope place, at most 5.* |
| From the search (item list) | decided | `D.app.onTap.found` | `tap:looks` | The summary card's row when a place picked in the search is off the screen: each button's label in its item, and the card's Close. *Item list: ActionRegistry, scope place, at most 5.* |
| From the search › Close | decided | `D.words.tx.tap_close` | `tap:looks` | In From the search: the summary card's ✕ (its name for a screen reader), in every language. |
| Coming soon on the wall | decided | `D.words.tx.tap_soon` | `tap:looks` | Under Compose › Body: its badge and its line, each in every language. |
| In the world | decided | `D.app.onTap.world` | `wc:ontap` | On tap's float as a wall panel: Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Opens at (cm on the screen) · Follows walking (%) · Pinch, at most (% of the short side) · Under an open control · Line, at most (cm) · Guiding › Squeezed from · Bursts at (m, WP-105); an empty field inherits the general rules (2.5 In the world), else the framework's default (WorldClasses), shown greyed; a set value carries Own · Reset. Defaults: turns toward the camera up to 30°, opens at 6 cm on the screen, follows walking 50 %, 20-60 % of the short side, pinch up to 90 %, hides, line 60 cm. |
| › In the world › Under an open control | decided | `D.app.onTap.world.hide` | `wc:ontap` | On tap's float under an open control: its block (W7, On tap as the panel's content) builds it. *effect: unproven in the Lab.* |

### Tab 3 · Places

**Block:** M3 · **Shown:** built (part)

> The wall, its zones and its POIs, one list each, in order: each place's own content. Their looks come from Marker Config, Detail Card and the Library.

Open a POI to edit it: it becomes the POI the phone shows. Move earlier / Move later on a POI's line change the POIs' order (one Undo step each), which the phone's numbering follows.

#### 3.1 · The wall [I]

*the wall's own: identity and theme, tracking, standing, time, on the wall, questions*

The wall's item opens on its sections 3.1.1-3.1.6, collapsed.

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built (part) 7 of 16 · **A list:** The wall (wall, walls)
- **Data:** `D.wall`
- **Unity:** WallConfigData, ImmersalWallTracker
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Split into numbered sections like a POI (P4).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| This wall's words → words.texts-check | decided | `D.wall.words` |  | The words this wall says its own way (its Start lines, its welcome): each is edited where it shows, on its element's Aa row marked “this wall's”, and Undo gives back the app's word. 8.3 Texts check lists them with every other visitor word. |

##### 3.1.1 · Identity and theme [I]

*name and config, its media, its theme over the app's default, rights, sources, a kit*

The wall's own theme: the app's default, or this wall's own pick, one cell at a time.

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
- **Data:** `D.wall`, `D.wall.theme`
- **Parts, in order:** `s1m` Media · `wall:theme` Theme
- **Unity:** WallConfigData (wall_name, immersal_map_id have no Editor row today)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** D23 in the cell model (§1.4).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Languages → words.languages | decided |  |  | Reference: the wall's languages and the one it opens in (8.1 Languages, their home). A new wall picks them first: every text has a box per language. |
| Name and config | decided | `D.wall` | `s1m` | The wall's name (every language) and its config file. |
| Media | decided | `D.wall` | `s1m` | Where the wall's media files live (`media/_wall/`, the wall's own stock). |
| Theme | decided | `D.wall.theme` | `wall:theme` | This wall uses the app's default, or its own pick of each closed choice (style, mode, accent, roundness, Block cards, density, Control edges, Shadows, glass, motion level): the wall's cells; a cell the wall has not set follows the app. |
| Quiet hours | decided | `wall.json › quiet_hours` | `s1m` | Quiet hours: a wall may only be quieter than 1.5. *effect: unproven in the Lab.* *Note: No Lab key (the Lab never drew it): the Unity field its block names.* |
| Rights and permissions | later · M14 |  | `s1m` | Artwork licence, scanning permission. |
| Sources | later · M14 |  | `s1m` | The wall's general bibliography (each record's sources are its own). |
| Start from a kit | later · M14 |  | `s1m` | Applies a Wall Kit (5.4); Compare with the kit. |

##### 3.1.2 · Tracking [I]

*the wall's scale and its place in the world, beside the Immersal map*

The georeference is one record per wall, derived when the Immersal map is geo-aligned. A new fit re-bakes the map layers in one Undo step.

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built
- **Data:** `D.wall.plane`
- **Parts, in order:** `wall:scale` The wall's scale
- **Unity:** WallGeoreference, GeoWarp, GeoMapPicker, GeoSnap, WikidataProposer, PointProposer
- **Unity tool:** Scene view (control points' handles)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The wall's scale | decided | `D.wall.plane, D.wall.scaleOk` | `wall:scale` | Not verified · Verified, and its length in metres (passive); the routes' walks and the pointer's distance read it. *Publish 9.1 (warn).* *Note: Split in L3: one key per row.* |
| The Immersal map, reference photo, QR code, fine-lock photos | Unity-only · M3 | `immersal_map_id` | `wall:scale` | Per panel, with light and review date; never shown to visitors. |
| The measured alignment error and field-test results | Unity-only · M3 |  | `wall:scale` | Read only, from the tracking spike. |

##### 3.1.3 · Standing [I]

*where the visitor stands: safe standing spots, the spot to watch the show, the leash*

The safe standing spots are defined here; a section (3.2) and a show (6.3) refer to them. The guide says where to stand as a lead-in before the tour's first words (the pill is its caption).

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built
- **Data:** `D.wall.spots`, `D.wall.tooCloseM`, `D.wall.showSpot`, `D.wall.leashM`, `D.wall.standM`
- **Parts, in order:** `wall:spots` Safe standing spots · `wall:leash` The leash
- **Unity:** WallStanding (wall.json standing: spots, too_close_m, show_spot) read by StandingFlow over StandingRule (Wall/Runtime/Rules/Session); rows StandingRows (Wall/Editor); its play button: WorldStatesDemo.StandAt
- **Unity tool:** Scene view (the floor plan)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** One vocabulary for standing spots (P5). Merge plan item 231 proposed Safe standing spots under 3.1 › Tracking; with 3.1 split (P4) they sit here, and the floor plan reads 3.1.2's scale.

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Safe standing spots | decided | `D.wall.spots` | `wall:spots` | The floor plan from above (the wall, its places, each spot's reach as a wedge, Too close as a band); Every place reached (passive); each spot in place: Its name, Along the wall, From the wall, Its reach (from, to); + Add a spot (the widest stretch no spot reaches) and Remove, one Undo step each. *Publish 9.1 (warn).* |
| Too close | decided | `D.wall.tooCloseM` | `wall:spots` | 1 m: nearer, the pill says A step back until the visitor is 0.2 m past it (never during the show's good spot). |
| Standing spot | decided | `D.wall.standM` | `wall:leash` | The tour's standing distance. *until places.the-wall.standing.safe-standing-spots.* *Note: Becomes a spot's default reach (L3, then M3's wall 2 -> 3).* |
| A spot to watch the show | decided | `D.wall.showSpot` | `wall:leash` | Along the wall and from the wall: while the finale is a show, a tour ends there and the good-spot guide starts from it. |
| The leash | decided | `D.wall.leashM` | `wall:leash` | How far the tour balloon follows the phone, shown as "1.2 m ≈ 25°". |

##### 3.1.4 · The wall's time [I]

*the wall's axes and their stops, highlights, the day, the rules, the time loupe*

One clock per wall, written only through one setter; every surface reads it. The time control offers the stops.

- **Scope:** Wall · **Owner:** Time · **Status:** decided · **Block:** M4 · **Shown:** built
- **Data:** `D.wall.time`, `D.wall.dateSounds`, `D.wall.daySounds`
- **Parts, in order:** `wall:time` The wall's time · `wc:patches` In the world (M3)
- **Unity:** WallTimeDefinition, TimeAxisDefinition, TimeStop, TimeState, DayAxis, DayLook, TimeLoupe, SectionAudio
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Time is one of the domains, and a findable node (P4; editor.md §8 #2).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The axes | decided | `D.wall.time.axes` | `wall:time` | Through the years and The day, each a foldout with Home and the Automatic proposals (from the places' Built years, the media's Depicts and the Timeline blocks' dates; Accept · Hide). |
| The stops | decided | `D.wall.time.axes` | `wall:time` | An accordion: Date, It is, Name, Fun's words, Importance; ▶ moves the wall's time; a Years stop's Fun's picture. |
| Highlights | decided | `D.wall.time.axes` | `wall:time` | Each: name, Fun's words, span, its zoom (from, to, Hours · Days), its stops (each its hour, "its picture", its life); ▶ opens its zoom ruler; + Add a highlight. Its telling is 6.3's journey. |
| The day | decided | `D.wall.time.axes` | `wall:time` | Opens and Closes (whole hours), Offer it at the real hour (Offer · Off), each stop's Its look (As painted · Dawn · Dusk · Night) and Its bell (every language, optional). |
| The year's sounds | decided | `D.wall.dateSounds` | `wall:time` | Per marked date (a feast day, Christmas): its sound (None · a sound record) and its volume; ▶ the phone on that date. *Note: This wall's example: 13 June.* |
| The day's beds | decided | `D.wall.daySounds` | `wall:time` | Per Day stop with a bed (Dawn: dawn birds; Night: a night figure): its sound and its volume; a figure's now-and-then is a fixed rule. *Note: This wall's example: the night watchman.* |
| Rules | decided | `D.wall.time.rules` | `wall:time` | Home after a pause (Never · 10 min · 30 min, the default · 1 hour); One control on screen (passive: the time control and Today's city never open together). |
| The time loupe | decided | `D.wall.time.loupe` | `wall:time` | On · Off, Opens on (a stop), Look (Clear glass · Magnifier), At Calm (Off by default), What changed (passive). |
| Games through time (read only) | decided |  | `wall:time` | Passive: Guess the year and Which came first? and who they are shown to (Edit in 6.2 ›), Ask through time (Ask's set_time), the postcard's stamp. |
| The day › Date offers | decided | `D.wall.time` | `wall:time` | The dates a wall offers (a feast, an anniversary) and what each one changes. *Note: Replaces TIME_OFFERS: time.json date_offers (TimeOfferRule.Due); drawn by WallTimeOfferRows.* |
| Quick acts (item list) | decided | `D.wall.time` | `wall:time` | The wall's quick acts, in order: each from the wall's acts. *Item list: the wall's acts, scope place.* *Note: Replaces ACT_RULES.quick_acts: time.json quick_acts, Years stop ids (empty: every act), read by Stories (M6); drawn by WallTimeOfferRows.* |
| Sun → places.the-wall.georeference | decided |  | `wall:time` | The sun reads the site (3.1.7 › The site). *Note: Replaces SUN_RULES; geo.json site (GeoSiteHost hands it to the wall's time).* |
| In the world | decided | `D.wall.time.patches.world` | `wc:patches` | Time's patches (repaints, scenes): on the wall's plane and exact cm on the tiles (declared, read only) · Under an open control; an empty field inherits the general rules (2.5 In the world), else the framework's default (WorldClasses), shown greyed; a set value carries Own · Reset. Default: stay. |
| › In the world › Under an open control | decided | `D.wall.time.patches.world.hide` | `wc:patches` | No patch in the Lab hides under a control: W10 (patches declare their class) builds it. *effect: unproven in the Lab.* |

##### 3.1.5 · On the wall [I]

*the wall's Media here: uses, scenes and acts, map uses, caption anchors, under the river, the budget*

Every use is edited on its target. The budget counts the wall's uses (25, approved for the demo wall; a scene counted alone; the map uses as one group).

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
- **Data:** `D.wall.onWall`, `D.wall.budget`, `D.wall.captions`, `D.wall.underRiver`
- **Parts, in order:** `wall:onwall` Media here · `wall:captions` Caption anchors · `wall:underriver` Under the river (Fun) · `wall:all` Everything on this wall
- **Unity:** EffectUse; WallMoment (Timeline) for a scene's acts
- **Unity tool:** Timeline (a scene's acts)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Its Media here (list) | decided | `D.wall.onWall` | `wall:onwall` | Each use: its look, intensity, placement, cue (Time and date: When, At a zoom's moment), links, Points at the content. |
| A scene | decided | `D.wall.scenes` | `wall:onwall` | Told at, Scope (Wall · Region), Length per depth, Sensitive notice, Minimum age, Haptics under Reduce Motion, The offer, The quiet line, The rebuilding line, Mood (read only), Its record, each Part with its forms; For this visit (read only); six Sound rows; The fall plays · Plays now; The cracks play · Cracks now. *Note: Split in L6: one key per row.* |
| The scene's acts | decided | `D.wall.onWall` | `wall:onwall` | Each act: its length per depth, its line (Fun · Expert), Calm's still, its media record (Edit ›); Act 3 · the new grid (On · Off); Act 4 · Today shows (photo · today's city · both); then The time slider (its four stops). |
| The map uses | decided | `D.wall.onWall` | `wall:onwall` | Today's streets, Today's shore, Where they stand today, the Baixa from the painter's eye, an old plan draped (cue Button; Expert only): counted as one group in the budget. Their look picks are design cells: Playful picks the chalk looks (5.2). *Note: This wall's example: Tinoco's plan of 1650.* |
| Caption anchors | decided | `D.wall.captions` | `wall:captions` | An accordion: each printed caption's place and spot (the Lab's two are stand-ins). |
| Below the picture's edge (Fun) | decided | `D.wall.underRiver` | `wall:underriver` | On · Off: pointing the phone down past the river line opens the water. *Note: This wall's example: Under the river.* |
| Budget | decided | `D.wall.budget` | `wall:onwall` | The value and its meter. *Publish 9.5 (warn).* |
| Everything on this wall [V] | decided |  | `wall:all` | A view: every use, its cost against the budget. |

##### 3.1.6 · Questions [I]

*the bank of questions about several places*

Read by the quiz rally, Guess the year and Knowledge Check blocks. One question record with its Kind (one WallQuestion), the place's own questions included (3.3.7).

- **Scope:** Wall · **Owner:** Play · **Status:** decided · **Block:** M7 · **Shown:** built (part) 1 of 2
- **Data:** `D.wall.questions`
- **Parts, in order:** `wall:questions` Questions · `wall:knowledge` Knowledge check (new; Unity-only; M13; Feedback)
- **Unity:** WallQuestion (one record, its Kind)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Each question (list) | decided | `D.wall.questions` | `wall:questions` | In place: its answer (a place or a section), its choices, its explanation, Fun · Expert, every language, Shown. |
| Kind Where today | decided | `D.wall.questions` | `wall:questions` | Its answers are today's spots: Its spots (each spot's name in every language and its picker) and + Add a spot (named after the nearest named place). |
| Kind Year | decided | `D.wall.questions` | `wall:questions` | The question, It shows, The explanation, Shown: Guess the year asks it. |
| Knowledge check (list) | Unity-only · M13 |  | `wall:knowledge` | The wall's questions asked before and after the visit in study mode: each its question, its words after the visit (the same content reworded), its type, its options, the right one and Not sure. None: the knowledge check is skipped (a warning). |

##### 3.1.7 · Georeference [I]

*where the wall is in the city: the site, the control points, the fit, the old plans*

The control points tie the wall to the city map; the old plans and the ring of Lisbon read it.

- **Scope:** Wall · **Owner:** The map · **Status:** decided · **Block:** M9 · **Shown:** planned
- **Data:** `D.wall.geo`
- **Parts, in order:** `wall:geo` Georeference (The map)
- **Unity:** Geo/Editor (the control points on the map)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The site · Facing · Facing verified | decided | `D.wall.geo` | `wall:geo` | The museum's site and the compass direction a visitor looks in when facing the tiles; directions show only once Facing is verified. *Note: Data in Unity since M4e1: geo.json's site (WallGeoreference, TileStories.Geo), handed to the wall's time for the sun; the row is Geo's (M9).* |
| The control points | decided | `D.wall.geo.points` | `wall:geo` | An accordion: each Confirm · Off, its error in metres and in tiles, its handle on the wall; Pick on the map (snapped to a building's corner or a street's line, Alt free; the arrows nudge a metre, Shift 10 m; one Undo step a pick or a burst). |
| The fit (read only) | decided |  | `wall:geo` | Passive: "Median 31 m · 90 % under 48 m · worst: …"; one straight stretch a section, joined (the 22 m panel's piecewise scale). |
| Proposals | decided | `D.wall.geo.refused` | `wall:geo` | Wikidata's items by a place's name and the point proposer's (the painting's ends and its river line each quarter, with today's shore), each Accept · Refuse; a refused one is kept. |
| The sections · The old plans (read only) | decided |  | `wall:geo` | Passive: each section's scale and eye; each old plan's points, fit and reach. |
| You are here · The way to the places (read only) | decided |  | `wall:geo` | Passive: the museum's spot from the wall's site, never GPS; "Facing not verified: directions hidden". |
| The city around you | decided | `D.wall.geo.ring` | `wall:geo` | On · Off: with Today's city on the wall and Facing verified, the main places at the screen's edge where their arrows point (never at Calm nor at text L). *Note: This wall's example: All of Lisbon around you.* |
| The tile size → places.the-wall.tracking | later · M9 |  | `wall:geo` | Reference: the tile size is the wall's one scale (3.1.2 › The wall's scale). *Note: Replaces GEO_RULES.tile_cm; designed in L9. Two copies of 14.1 today (D.wall.tiles and GEO_RULES.tile_cm): the reference leaves one (L9).* |

##### 3.1.8 · The wall's media [I]

*the whole wall's media in the author's order, and what this wall changes of the media kit*

The whole wall's media, in the author's order, and what this wall changes of the media kit (empty = the App tab's).

- **Scope:** Wall · **Owner:** media · **Status:** decided · **Block:** U-MD1b · **Shown:** built
- **Data:** `D.mediaKit`
- **Parts, in order:** `wall:media` The wall's media (new)
- **Unity:** MediaKitDocument (media-kit.json, family media-kit), WallMediaSource (Media/Runtime/Sets), MediaKitRows (Media/Editor)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Lab: md4_media_kit (mockup).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The wall's set (list) | decided | `D.mediaKit.set.items` | `wall:media` | The whole wall's media, in the author's order: the media of the wall itself. Pick a record by its name to add it; up, down and remove act here (the record stays in 5.1). |
| **This wall changes** | decided |  | `wall:media` | Only what this wall changes of the media kit: an empty field shows the App tab's value, greyed; a value of its own shows Own · Reset. |
| › Gallery > Media Sub-row | decided | `D.mediaKit.changes.gallery.subrow` | `wall:media` | Whether the card and On tap also show a Sub-row of the media kinds. Off by default: the gallery's filter already lists them. Empty: the App tab's (1.2.9). *options Off · On.* |
| › Gallery > A single item opens directly | decided | `D.mediaKit.changes.gallery.single_opens` | `wall:media` | When the gallery opens with one item, the item opens at once. Off by default: the item stays one large tile and one tap opens it. Empty: the App tab's (1.2.9). *options Off · On.* |
| › Gallery > Kinds order | decided | `D.mediaKit.changes.gallery.kinds_order` | `wall:media` | The order of the kinds in the gallery's filter; only the kinds a place has show. Up and down move a kind. Empty: the App tab's (1.2.9). *options 3D · 360 · Animations · Then & now · Photos · Videos · Audio.* |
| › Gallery > Columns | decided | `D.mediaKit.changes.gallery.columns` | `wall:media` | How many columns the gallery's grid starts with, 1 to 6; the visitor's pinch changes it. Empty: the App tab's (1.2.9). *range 1-6 columns.* |
| › Gallery > Collapse on scroll | decided | `D.mediaKit.changes.gallery.collapse` | `wall:media` | When the visitor scrolls the grid, the filter panel folds away and only its first row stays; scrolling to the top opens it again. Empty: the App tab's (1.2.9). *options On · Off.* |
| › Gallery > Scroll to the period | decided | `D.mediaKit.changes.gallery.scroll_to_period` | `wall:media` | In the Timeline, choosing a period in the filters glides the list to its header; Off: the period filters the list, as in the grid. Empty: the App tab's (1.2.9). *options On · Off.* |
| › Gallery > Filter bar look | decided | `D.mediaKit.changes.gallery.filter_bar_look` | `wall:media` | The filter panel's look. Sub-row: the kinds, the When block and the order in one panel. Titled sections: the same panel with the titles Kind, When and Order over its parts; the order stays one button in its foot. Empty: the App tab's (1.2.9). *options Sub-row · Titled sections.* |
| › Gallery > Periods look | decided | `D.mediaKit.changes.gallery.periods.look` | `wall:media` | How the eras stand over the points. Header row: each era a key over its own points. Tabs: the eras as plain tabs with a line between them. Empty: the App tab's (1.2.9). *options Header row · Tabs.* |
| › Gallery > Periods: second line | decided | `D.mediaKit.changes.gallery.periods.inner_open` | `wall:media` | A moment's second line (its hours or days under the point). Closed: it opens when the visitor taps the moment's point. Open: it shows at once. Empty: the App tab's (1.2.9). *options Closed · Open.* |
| › Gallery > Best of: Autoplay | decided | `D.mediaKit.changes.gallery.autoplay` | `wall:media` | A video or an animation in the card's Best of plays muted in a loop in its tile (its chosen part, or the first seconds); off screen it pauses. Off, or Reduce Motion: the still cover. Empty: the App tab's (1.2.9). *options On · Off.* |
| › Gallery > Best of: Hand demo | decided | `D.mediaKit.changes.gallery.hand_demo` | `wall:media` | Once per card opening, a ring drags across a 3D tile (it turns) and a 360 tile (it pans) for 3 s, then fades and the tile rests. Off, or Reduce Motion: no ring. Empty: the App tab's (1.2.9). *options On · Off.* |
| › Gallery > Breakpoints | decided | `D.mediaKit.changes.gallery.world_breaks` | `wall:media` | In the dock the grid scales with its height: 3 columns when tall, 4 below the first height, one sideways strip below the second (or in landscape). After the visitor pinches, only the strip break stays. Empty: the App tab's (1.2.9). *range 120-800 pt.* |
| › Item page > Leaving while playing | decided | `D.mediaKit.changes.item.leaving` | `wall:media` | Closing an item page while a video or a sound plays: the Mini keeps the sound with its cover and chapter, or the video keeps playing small, floating. Empty: the App tab's (1.2.9). *options Mini · Floating video.* |
| › Item page > 3D stage | decided | `D.mediaKit.changes.item.stage_3d` | `wall:media` | A 3D model on the screen page stands on a see-through stage (the camera shows behind it) or on a solid one. Empty: the App tab's (1.2.9). *options See-through · Solid.* |
| › Item page > Point label | decided | `D.mediaKit.changes.item.point_label` | `wall:media` | What a tap on a point of a picture, a 360 or a 3D shows: its entry in the panel (the panel rises to it), a label above the controls, a label at the point, or the panel alone. A second tap on the same point closes it. Empty: the App tab's (1.2.9). *options Entry in the panel · Above the controls · At the point · Panel only.* |
| › Item page > Full screen commands | decided | `D.mediaKit.changes.item.full_controls_s` | `wall:media` | In full screen the commands show for this long after a tap, then only the up arrow stays. Empty: the App tab's (1.2.9). *range 1-3 s.* |
| › Item page > Captions at start | decided | `D.mediaKit.changes.item.captions` | `wall:media` | A video with captions opens with them on (CC lit) or off; the visitor's CC tap changes it for that video. Empty: the App tab's (1.2.9). *options On · Off.* |
| › Item page > Speeds | decided | `D.mediaKit.changes.item.speeds` | `wall:media` | The speeds the 1x button steps through on a video or audio item: the narration set, a wider set, or Off (no 1x button). Empty: the App tab's (1.2.9). *options Narration · Wide · Off.* |
| › Item page > Invitations | decided | `D.mediaKit.changes.item.invitations` | `wall:media` | The invitation cards at the end of an item's panel (This picture comes alive, On its tiles, Make it yours): shown or none. Off hides them all. Empty: the App tab's (1.2.9). *options On · Off.* |
| › Animate > Plays the first at once | decided | `D.mediaKit.changes.animate.plays_first` | `wall:media` | Animate starts the first animation at once. Empty: the App tab's (1.2.9). *options On · Off.* |
| › Animate > Scrolls to the list | decided | `D.mediaKit.changes.animate.scroll_to_list` | `wall:media` | Tapping Animate scrolls the panel to the list of animations. Empty: the App tab's (1.2.9). *options On · Off.* |
| › Animate > Filter | decided | `D.mediaKit.changes.animate.filter` | `wall:media` | How the Animate list is grouped: by where it plays (Wall, Pictures, 3D), as one row of chips, or as a list with a map toggle. Empty: the App tab's (1.2.9). *options By group · Chips · List / Map.* |
| › Animate > View | decided | `D.mediaKit.changes.animate.view` | `wall:media` | How the Animate page lays out its animations: a list or a grid. Empty: the App tab's (1.2.9). *options List · Grid.* |

#### 3.2 · A zone [I]

*a shape with no card: a section of the wall or a find*

Opening a zone makes it current; while 3.2 is open the phone's wall draws the sections. The list's action Cut into N sections sits on the Zones heading.

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built (part) 1 of 3 · **A list:** Zones (zone, zones)
- **Data:** `D.wall.zones`
- **Parts, in order:** `wall:sections` The wall's sections (was on 3.1) · `pl:zones` A zone
- **Unity:** WallZone, WallSection
- **Unity tool:** Scene view or Splines (a zone's shape)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Moved from 3.1 (P5).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Cut into N sections (button) | decided | `D.wall.zones, D.wall.sectionsN` | `wall:sections` | The list's action: one Undo step; each section's story kept by its number; the real wall's count shown passively. *Note: Split in L3: one key per row.* |
| **A section** | decided | `D.wall.zones` | `pl:zones` | Name, Its right edge, Its standing spot (a pick of 3.1.3's safe spots), The set's story, its set (passive). *Publish 9.1 (warn).* |
| › Its sound | decided | `D.wall.zones` | `pl:zones` | A sound record and When (Always · By day · At night). |
| A find | decided | `D.wall.zones` | `pl:zones` | Name, shape (a box for now), the find tag, Motif (8.2), A repeated pattern, Reader line ("For the grown-up"). Its words are 6.2's, stored on its first zone. |
| Other shapes | decided | `zones/<id>.json › shapes` | `pl:zones` | A line or a point, drawn with handles on the wall. *effect: unproven in the Lab.* *Note: No Lab key (the Lab never drew it): the Unity field its block names.* |
| Its Media · On the wall | later · M14 |  | `pl:zones` | A zone's own media and its Media here. |

#### 3.3 · A POI [I]

*one place: its identity, position, marker look, media, on the wall, card and guide script*

The POIs list holds only points with a card; a point with no card is a zone. A POI opens on its sections 3.3.1-3.3.7, collapsed.

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built (part) 3 of 19 · **A list:** POIs (POI, POIs)
- **Data:** `D.wall.pois`, `pois[]`
- **Unity:** Wall/Editor/Places
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

##### 3.3.1 · Identity [I]

*what the place is, its facts, its interests and its linked places*

Its Interests row holds the roll-up from its blocks plus its own picks.

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built (part) 1 of 6
- **Data:** `D.wall.pois`, `D.poi.solemn`
- **Parts, in order:** `m3:solemn` Solemn point (Lab: `m3`) · `pl:cats` What it is · `pl:keywords` Keywords · `tags:place` Shown · `pl:facts` Its facts (Lab: `pl:facts`, `m5`) · `pl:links` Linked places
- **Unity:** Marker Style › Category, Hierarchy Level; Outline › status; Summary & Keywords
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** The old 3.3.10 Lenses folded in (P6).
- **Never owns:** the tables (→ 2.1, 2.2, 2.4); its marker's look (→ 3.3.3)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Solemn point | decided | `D.poi.solemn` | `m3:solemn` | A solemn place: the guide's manner and the wall's play quiet down there. |
| Name and summary | decided | `pois[].name` | `pl:cats` | In every language. *Publish 9.2 (warn).* |
| Short name | decided | `pois[].short_name` | `pl:cats` | Optional, in every language: the name a sentence uses ("See the palace's 11"), never the path, which cuts the full name. Empty = the full name's words stay. |
| What it is | decided | `D.wall.pois` | `pl:cats` | Category and Also (up to 2, one Undo step each), Level, Condition, Built. *Publish 9.2 (warn).* |
| Today | decided | `D.wall.pois.today` | `pl:cats` | Where it stands today (Pick on the map · Pick on the wall · Confirm the nearest open-data feature · Same as painted; Standing · In part · Gone) and Its name today. *Note: Data in Unity since M4e1: a place's today.state (PlaceToday); its spot, source and name today are Geo's (M9); drawn on each POI by PlaceTimeRows.* |
| Lost in | decided | `D.wall.pois` | `pl:cats` | Beside Built; proposed from the scene's year when Today is Gone, with a read-only presence line. *Note: Data in Unity since M4e1: a place's built (years) and lost_in, read by PlaceTimeRule.FactsOf; drawn on each POI by PlaceTimeRows (Built beside it).* |
| Keywords | decided | `D.wall.pois.keywords` | `pl:keywords` | Every language; the search reads them with 8.2's synonym groups. |
| Shown | decided | `D.wall.pois.tags` | `tags:place` | The place's tags: its audiences and Never (its importance is its level's rank). |
| Its facts | decided | `D.wall.pois.facts` | `pl:facts` | People (each with a role), Style, Function, Motifs: pickers from 8.2. |
| Interests | decided | `D.wall.pois.facts` | `pl:facts` | The roll-up of its blocks' interests plus its own picks (8.2, kind Interest). |
| Linked places | decided | `D.wall.pois.links` | `pl:links` | The author's links and the code's top 3 proposals, each with its reason and strength: Confirm · Edit the why · Hide; n more, weaker; + Link a place. |
| Readiness | later · M3 |  | `pl:cats` | Ready · Coming soon. *Note: Designed in L3.* |
| Takes part | decided | `places/<id>.json › takes_part` | `pl:cats` | In search, the minimap and pointers. *effect: unproven in the Lab.* *Note: No Lab key (the Lab never drew it): the Unity field its block names.* |

##### 3.3.2 · Position and shape [I]

*position, facing, the Verified lock, region shapes, its painted spot*

Drawn with handles in the Scene view.

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
- **Data:** `poi.position`, `poi.world.shapes`
- **Parts, in order:** `pl:shapes` Shapes · `pl:geo` Its painted spot (M9; The map)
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

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
- **Data:** `poi.world.point_style`, `D.wall.pois[].world.tap`, `badge_category`, `has_custom_symbol`
- **Parts, in order:** `pl:look` Marker look
- **Unity:** Marker Style › Use Custom Symbol; Badge Style
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Layers · point look · region look per shape | decided | `poi.world` | `pl:look` | Over its level's. |
| On tap (pick) | decided | `D.wall.pois[].world.tap` | `pl:look` | The recipe a tap on this place opens (2.7's recipes): its level's by default. |
| On tap › Marker with a model or region | decided | `D.wall.pois[].world.tapMarker` | `pl:look` | Show · Small dot · Hide while On tap is open on this place (with a model or a region); empty: the wall's (2.7 › Compose). |
| Label look | later · M3 |  | `pl:look` | A pick of 2.3's label looks. *Note: Designed in L3.* |
| Badge category and custom symbol | Unity-only · M3 | `badge_category` | `pl:look` | A pick from 2.4's symbols. |

##### 3.3.4 · Media [I]

*this place's media, each a link to the block that shows it, each file with its record*

This place's media set: the records it shows, in its own order or, without one, the media of its card in the order the card shows them (greyed, from the card). Each record's home is 5.1; each block's files are edited in its block (3.3.6).

- **Scope:** Wall · **Owner:** media · **Status:** decided · **Block:** M3 · **Shown:** built (part) 1 of 2
- **Data:** `D.poi.media`, `D.media`, `D.poi.card`, `D.authoring.jobs`
- **Parts, in order:** `pl:mediarefs` The place's media · `pl:make` + Make media (Services)
- **Unity:** MediaRecordRows (3.3.4 view, Media/Editor) · PlaceMediaSource (Media/Runtime/Sets)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** P21.

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The place's media [V] | decided |  | `pl:mediarefs` | The place's set: each record by its name and kind, a link to it in 5.1; without a set of its own, the card's media in the order the card shows them, greyed. The suggested ranges per kind warn here, never block. |
| Make this order the place's own (button) | decided |  | `pl:mediarefs` | Writes the set shown now as the place's own list (one Undo step); a card media with no record gets its record. From then on the card's changes no longer reorder it. |
| Media blocks on the card | decided | `D.poi.media.blocks` | `pl:mediarefs` | The media blocks the card adds for this set: Auto (the Best of, plus one wow block when the place has two of a kind and a short card), Best of only, or None. *options Auto · Best of only · None; default "".* |
| + Make media (button) | decided |  | `pl:make` | The flow in one foldout: kind, source and generator (Code look · Stock · Upload · Blender · Capture · Generate), the quote line, Generate → a job card, Add the files → Draft takes. |
| Add · Move up | later · M14 |  | `pl:mediarefs` | Move a component up to the wall when a second place uses it (one Undo step, offered, never automatic). |

##### 3.3.5 · On the wall [I]

*this place's Media here on the wall*

Each use's placement is drawn in the Scene view.

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
- **Data:** `D.wall.onWall`
- **Parts, in order:** `pl:onwall` On the wall
- **Unity:** EffectUse
- **Unity tool:** Scene view (placement)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Each use (list) | decided | `D.wall.onWall` | `pl:onwall` | The look it picks, intensity, placement (anchor shape, offset, corners), cue, links. |
| Its cue Time and date | decided | `D.wall.onWall` | `pl:onwall` | When (from, to) and At a zoom's moment (Any · each highlight's zoom stop). |
| Points at the content | decided | `D.wall.onWall` | `pl:onwall` | Yes · No: Expert plays only those in a tour. |
| Plays · Make media for this use | decided | `D.wall.onWall` | `pl:onwall` | A passive Plays line and the make flow inline. |

##### 3.3.6 · Card [I]

*its sections, its blocks in order and each block's content*

One foldout per block, its content in place. Each block's and row's words are cells (Language · Audience); what shows is its tags (importance, Never, audiences), never a cell.

- **Scope:** Wall · **Owner:** The card · **Status:** decided · **Block:** M3 · M6 · M12 · **Shown:** planned · **Was:** 3.3.7
- **Data:** `D.poi.card`, `D.poi.story`, `D.poi.hero`, `place.learnMore`, `pois[].card`, `BlockInstanceData`
- **Parts, in order:** `m0` Sections and starter (M3) · `mcard` The blocks (M3) · `pl:stories` Its Stories section (M6; Stories and moments) · `pl:learnmore` Learn more (M12; Feedback)
- **Unity:** Card Content, CardStarter.cs, ComposedBlock.cs, ElementPreview.cs, ElementRowEditor.cs; LearnMoreBlockView
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** kinds' defaults and card-part looks (→ 4.3, 4.4); media looks (→ 5.2); templates (→ 4.5); a file's caption, credit, licence (→ 5.1); questions (→ 3.3.7, 3.1.6)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Sections hidden on this card · Card starter | decided | `D.poi.poiSec` | `m0` | Apply a starter (4.5); copied, then its own. *Note: Split in L12: one key per row.* |
| The blocks (list) | decided | `D.poi.card` | `mcard` | In order, each a foldout: its content first, its picks and declared properties (variant, display, emphasis, Component Overrides, Row options, row motion and tap). A place picks a named look, never a per-place override. |
| + Add block (button) | decided | `D.poi.card` | `mcard` | Offers every kind but the Header. |
| A block's importance | decided | `D.poi.card.tags` | `mcard` | On each block's collapsed row: 1-10 in the three groups' colours, Never after them; a block's Tell me more importance in its foldout. It decides what each Depth tells, and which pictures stay in the world when there is no room (the lower group goes back first; 1.2.8 › At once › Which stay). |
| A block's audiences · Interests · Facts | decided | `D.wall.tags, D.wall.facts` | `mcard` | Its audiences; the wall's interests it is about; the people and styles its words name (a draft accepted in place). *Note: Split in L12: one key per row.* |
| A block's and a story row's When | decided | `D.poi.card` | `mcard` | Beside Shown and Interests; proposed from the years in its words. |
| Header | decided | `D.poi.hero` | `mcard` | Its own title (default: the POI's name); Then picture (Split then and now's Then side); Hero Motion (the picture's drift), then Scroll Depth: Words Lift Away (the words rise faster than the picture and fade over the hero's first 60 %) or Off. |
| Compare Points › Compares | decided | `D.poi.card` | `mcard` | The place this block compares with (the places still to come left out). |
| A picture's Details (list) | decided | `media/<id>.json regions[]` | `mcard` | Draw the parts of this picture the guide can show: drag a box on it, name it in each language. A tour step and the live guide pick them by name; the guide frames them and zooms in when they are small. |
| Story block › Its story | decided | `D.poi.story` | `mcard` | Kind, How sure, Hook, Teller, The end, Look up, the passive lines and Try ▶; each page row's beat (When, Frame, On the wall, Disputed, Find, Length); the block's picture its own. *until exp.stories.each-story.* *Note: One record (pair 7): a place's story is a story of the wall's list (D.wall.stories, 6.4) with one place, edited in place from here. Its fields: id, name (words), kind, sure, sources, hook, teller, places [this place], beats [{place, order, words, media}], end. The place's v1 reserves the reference (story:<id>); merged at L6.* |
| Its Stories section → exp.stories | decided |  | `pl:stories` | Reference: every story touching the place is 6.4 Stories' (one record), each edited there. |
| Learn more | decided | `place.learnMore` | `pl:learnmore` | An accordion of the place's links: each Kind, its words, its address, Remove; + Add a link. Read by the card's foot and the Learn more block. |
| A Knowledge Check's picks | later · M12 |  | `mcard` | From its place's bank or the wall's (3.3.7, 3.1.6). |
| The Sources block | later · M12 |  | `mcard` | The place's sources on the card. |
| The card's warnings (read only) | decided |  | `mcard` | Passive: what is missing on this card. *Publish 9.4 (warn).* |
| Dock height (cm) | decided | `pois[].card.blocks[].dock_cm` | `mcard` | How high the dock opens for this block, in cm (2-10). Empty = its family's (4.3 Dock height by family, else the framework's). Visit blocks have none. *Note: Decided MD-194, MD-399. Live: CardDockRule on the running card (PoiCardSheetView.DockCmOf).* |
| On the wall | decided | `pois[].card.blocks[].on_wall` | `mcard` | Whether this block can go on the wall (the page's Screen \|\| Wall disc): On or Off; empty = its family's (on). Visit reads Screen only. *Note: Decided MD-194, MD-399. Live: CardDockRule on the running card (PoiCardSheetView.MayGoOnWall).* |

##### 3.3.7 · Guide script [I]

*the place's tour, its questions, game words, jokes and the tour's end here*

Any value keyed by a place is here, never in the Guide tab. Each step's words are cells (Language · Audience).

- **Scope:** Wall · **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned · **Was:** 3.3.8
- **Data:** `D.tour.guideSteps`, `D.tour.tours`, `D.tour.tourQ`, `D.tour.tourGuess`, `D.tour.tourWord`, `D.tour.tourFind`, `D.tour.ptJokes`, `D.guide.teBlock`
- **Parts, in order:** `m3` Guide script · `s7end:here` The tour's end here (Lab: `s7end`)
- **Unity:** GuideTour; StepWorldUse
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** the tour's rules (→ 7.2); the games' rules (→ 7.3, 6.2); lines no single place owns (→ 7.4); questions about several places (→ 3.1.6)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Its source | decided | `D.tour.tours` | `m3` | Written · From the card. |
| The steps (list) | decided | `D.tour.guideSteps` | `m3` | One foldout each: Does, its importance and audiences, Interests, Order, Says, mood, the line (Normal · Secret), Spots it names, After the gesture, Tell me more, its quiz question; the head shows the passive times (shortest · Quick · Normal · Deep), the place's level, its interests and its checks. |
| Spots it names (list) | decided | `places/<id>.json tour.steps[].cues` | `m3` | A word of what the guide says, and the picture's detail it means (picked by name): when the voice reaches the word, the guide shows that detail. The details are drawn on the picture (3.3.6 Card, a picture's Details). |
| A step's gesture | decided | `D.tour.guideSteps` | `m3` | An Expression gesture: At the start · At the end · At a word (the word tapped in the line, one per version). |
| A step's Kind | decided | `D.tour.guideSteps` | `m3` | Normal · Request · Quiz: a Request's Asks the visitor to (Tap · Drag · Turn · Swipe), On, and the rung lines. |
| A step's Where and On the wall | decided | `D.tour.guideSteps` | `m3` | Where (passive: "On the wall · from its kind"); On the wall: From its block · None · a use · Scene · Today (where it stands, with Today's city's layer), at the start, at the end or at a word. |
| A step's Go to a time | decided | `D.tour.guideSteps` | `m3` | A Years stop picker, each step its own; the wall goes home at the next step and at the tour's end. |
| Questions | decided | `D.tour.tourQ` | `m3` | The place's one bank: quiz and Year questions, each its answers, hints and explanation. *until places.the-wall.questions.each-question.* *Note: The tour's guess (`tourGuess`) joins the question record as kind Year (P11). One record (pair 8): a place's question is a question of the wall's bank (D.wall.questions, 3.1.6) with an optional place. Its fields: id, kind (Choice, Year, Where today...), text (words), answers (words), right, hint (words), place (optional), when. Merged at L7.* |
| Game words | decided | `D.tour.tourWord` | `m3` | Don't say it!'s word and span; Find it's point, step and name. |
| Jokes · remarks · Suggested questions | decided | `D.tour.ptJokes, D.tour.guideAsks` | `m3` | About this place. *Note: Split in L5: one key per row.* |
| The tour's end here | decided | `D.guide.teBlock` | `s7end:here` | Its end block; its picks are the place's Linked places (3.3.1). |
| The tour's end's own questions | later · M5 |  | `s7end:here` | For this place. *Note: Designed in L5.* |

### Tab 4 · Detail Card

**Block:** M1 · M12 · **Shown:** built (part)

> The design every card and page follows. A place's blocks and words are in Places › its POI › Card.

Setting up a card, in order: 4.3 Blocks (elements and their named styles, the block layouts made of them, then each block's own options, preview and page); 4.1 Card and 4.2 Sections (how the card opens and looks, and its chapters); 4.4 Motion and card effects and 4.6 Card Controls (movement and the parts around the content); then Places › 3.3.6 Card (a place's blocks and their pages' content). Opening any part shows it on the phone.

#### 4.1 · Card [D]

*how the sheet opens and looks, the next card's peek, the mini player*

The card's default-look picks (the sheet) are design cells (Style · Mode).

- **Scope:** App · **Owner:** The card · **Status:** decided · **Block:** M1 · M12 · **Shown:** built (part) 1 of 2
- **Data:** `D.card.cardCfg`, `container`, `navigation.layout`, `accordion_one_open`
- **Parts, in order:** `s1` Card (M1) · `s1snd` Sound (M2)
- **Unity:** Card Container; Navigation › Shape › Layout
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Sheet | decided | `D.card.cardCfg` | `s1` | Enable, opens at, half max, full, tap outside, the phone's Back. |
| Card layout | decided | `D.card.cardCfg` | `s1` | Scroll · Accordion, Open one at a time, swipe strips. |
| Next card peek | decided | `D.card.cardCfg` | `s1` | At Peek a chip names the next place in the wall's order; a tap opens its card at Half. |
| Reduce Motion → app.policy | decided |  | `s1` | Reference: the card moves as the whole app does. Set for the whole wall in 1.5 Policy, Motion level; each visitor changes it in Settings. |
| Mini player → app.design-system.ui-components | decided |  | `s1` | Reference: the Mini player is one shared component (1.2.5 › Mini body): its look, resume and keeping the audio; its place on the main screen is 1.3.4's. |
| Mini player › Controls while the guide talks | decided | `D.guide.miniCtl` | `s1` | Row 1 of the Mini while the guide talks, minimised or on the wall: the capsule and -10 s (the default) · the capsule, -10 s and Stop · Tap on the line (no buttons). Row 2 is the live caption. The guide strip at the foot of the card (half and full screen) takes the same choice; its Up to the guide options is always there. *field guide:tour.mini_ctl; options The capsule and -10 s · The capsule, -10 s and Stop · Tap on the line; default "pause".* |
| Mini player › The guide's button with no tour | decided | `D.guide.ask.mini_cta` | `s1` | While the card stands minimised (the Mini only, or the tablet and the Mini) and no tour plays: the guide's lit Avatar button in the Mini (the default), its tap opening the guide's panel over the Mini with the place's questions; Hidden leaves the Mini to the place. While the guide talks its capsule stands there instead. *field guide:ask.mini_cta; options The lit button · Hidden; default true.* |
| Look | decided | `D.card.cardCfg` | `s1` | The sheet picks. |
| Mode a visitor starts on → app.design-system.looks | decided |  | `s1` | Reference: light or dark until the visitor picks is 1.2.1 Looks' (its one row). |
| **Sound** | decided |  | `s1snd` | The cue each card event plays (one pick each from 1.4's cues, with its own Try). |
| › The card opens (cue) | decided | `D.card.sound.open` | `s1snd` | The cue this card event plays, or None. *default "open".* *Note: Options: None + each cue of 1.4; default open/tap/jump/slide/locate (each equals its own id).* |
| › A tap on a block (cue) | decided | `D.card.sound.tap` | `s1snd` | The cue this card event plays, or None. *default "tap".* *Note: Options: None + each cue of 1.4; default open/tap/jump/slide/locate (each equals its own id).* |
| › A jump to a section (cue) | decided | `D.card.sound.jump` | `s1snd` | The cue this card event plays, or None. *default "jump".* *Note: Options: None + each cue of 1.4; default open/tap/jump/slide/locate (each equals its own id).* |
| › A slider or a swipe (cue) | decided | `D.card.sound.slide` | `s1snd` | The cue this card event plays, or None. *default "slide".* *Note: Options: None + each cue of 1.4; default open/tap/jump/slide/locate (each equals its own id).* |
| › Show me where it is (cue) | decided | `D.card.sound.locate` | `s1snd` | The cue this card event plays, or None. *default "locate".* *Note: Options: None + each cue of 1.4; default open/tap/jump/slide/locate (each equals its own id).* |

#### 4.2 · Sections [D]

*the card's chapters, one per Navigation Bar item*

- **Scope:** App · **Owner:** The card · **Status:** decided · **Block:** M1 · M12 · **Shown:** built
- **Data:** `D.card.secCfg`, `D.card.sections`, `sections`, `navigation.bar.items`, `families`, `block_order`, `group_by`
- **Parts, in order:** `s2` Sections (M1)
- **Unity:** Sections; Navigation › Bar Groups, Block Order, Families
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| All sections | decided | `D.card.secCfg` | `s2` | Open or cards, glass light, rim light, block order, families and group by. |
| The section style | decided | `D.card.secCfg` | `s2` | Start and divider (picks of 4.4's card effects), motion (a pick of 4.4's motions), colour, intensity, tint depth, replay, vary: design cells (Style · Mode). |
| Each section (list) | decided | `D.card.sections` | `s2` | Name (every language), icon, colour, start, its tags and On the bar, its families. |
| Next Up | later · M1 | `D.card.secCfg` | `s2` | The next section's link (DC-06: off by default; rebuilt from a mockup if wanted). |

#### 4.3 · Blocks [D]

*the element looks, the block layouts, each block kind and the guide's entries on a card*

A kind's option may be a design cell (Style · Mode) or a content cell (Audience: Knowledge Check's Try again for Fun).

- **Scope:** App · **Owner:** The card · **Status:** decided · **Block:** M1 · M12 · **Shown:** built
- **Data:** `D.card.blockDefs`, `D.blocks.styles`, `D.blocks.patterns`, `kinds`, `field_defaults`
- **Parts, in order:** `s3` Blocks (M1) · `n:guideon` The guide on a card (Lab: `s7hero`, `s7block`; M5; The guide)
- **Unity:** Block Library (DetailCard.cs); BlockKindDefinition
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** media kinds' looks and defaults (→ 5.2); a place's blocks (→ 3.3.6); what the guide does when started (→ 7.2)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Element looks (list) | decided | `D.blocks.styles` | `s3` | Title, eyebrow, heading, lede, paragraph, callout, pull quote, list, map, timeline, swatch row, divider, spacer: with Aa and demo content; a picture element's own Frame and Width. |
| Block layouts (list) | decided | `D.blocks.patterns` | `s3` | Linked: a layout owns its rows' styles; a place only fills its content. |
| Each block kind (list) | decided | `D.card.blockDefs` | `s3` | Offered, default variant, its options and declared properties, default words (Aa), its preview, its full page, its demo; every option a row with its ▶. |
| Animate › Filter | decided | `pois[].card.blocks[].fields.filter` | `s3` | How the visitor narrows the place's animations: by group, with chips, or a list beside a map. Empty: as the media kit (1.2.9 Animate > Filter), named in the row. *options As the media kit · By group · Chips · List / Map; default "".* *Note: Decided MD-575 (the card's Animate section = one block of kind animate, look List). Inherits 1.2.9 (MediaKitRule.ItemValue); the block draws nothing and no card shows it until the Animate page (part 2).* |
| Animate › View | decided | `pois[].card.blocks[].fields.view` | `s3` | The place's animations as a list or a grid. Empty: as the media kit (1.2.9 Animate > View), named in the row. *options As the media kit · List · Grid; default "".* *Note: Decided MD-575 (the card's Animate section = one block of kind animate, look List). Inherits 1.2.9 (MediaKitRule.ItemValue); the block draws nothing and no card shows it until the Animate page (part 2).* |
| In the world | decided | `D.card.blockDefs` | `s3` | Each kind's default stage and the allowed ones (Inline: Out of the wall, the default · In the balloon), with its ▶ on the wall. *effect: unproven in the Lab.* |
| Dock height by family | decided | `D.card.dock.height_cm` | `s3` | How high the dock opens for each kind of block, in centimetres (2-10); empty = the framework's (About 4.5, Media 3, Stories 3.5, Animate 5.5, Games 2, Guide 2). A block can change its own in its card. |
| Quick Facts › Its life line | decided | `D.card.blockDefs` | `s3` | Shown · Hidden. |
| Today Map › Show it on the wall | decided | `D.card.blockDefs` | `s3` | On · Off; the map reads its place's name and spot from 3.3.1 › Today; Directions hands off to Go see it. |
| Related › Points from | decided | `D.card.blockDefs` | `s3` | Linked (the place's Linked places) · Nearest. |
| Learn more | decided | `D.card.blockDefs` | `s3` | The kind `learn_more` (family Visit): Look (Rows · Chips) and its Label; it reads the place's Learn more; a card holding it keeps its foot's links out. |
| Was this useful? | decided | `D.card.blockDefs` | `s3` | The kind `feedback`: thumbs or stars under a block. *Note: Renamed from "Feedback" (P7); the key is unchanged.* |
| **The guide on a card** | decided |  | `n:guideon` | The guide's panel on a place's card, right after the hero: its head (the guide's button, Tap and I'll show you the place, the visit's minutes) starts the visit; the questions and the ask field below it. It replaces the hero's Start the guide and the Guide block. |
| › The guide's panel | decided | `D.guide.ask.card_panel` | `n:guideon` | Where the panel stands on the card: Over the hero's foot (the default: its head rises over the picture's foot and shows at half screen) · After the hero · Hidden (the floating Guide button and the bar's Guide item still open it). *field guide:ask.card_panel; options Over the hero's foot · After the hero · Hidden; default "over_hero".* |
| › Its look | decided | `D.guide.ask.look` | `n:guideon` | Lit (the default: the App tab's Panel in its CTA state, the gold light round it) · Ink (the dark ink panel, no light). It is the panel's look in every place: on the card, floating, over the Mini. *field guide:ask.look; options Lit · Ink; default "lit".* |
| › Questions shown | decided | `D.guide.ask.questions_shown` | `n:guideon` | How many suggested questions the panel shows (0-3, 3 by default): the block in view's own first, then its section's, the place's, the generic ones last; a place with none of its own still gets the two generic ones. *field guide:ask.questions_shown; range 0-3; default 3.* |
| › Or ask field | decided | `D.guide.ask.field` | `n:guideon` | Shown (the default): the ask bar under the questions, its words and its mic (tap or hold to speak); Hidden: the questions alone. *field guide:ask.field; options Shown · Hidden; default true.* |
| Place in AR's default distance and height | later · M12 |  | `s3` | A model's real size is its component's; a showing's scale its Media here. *Note: Designed in L12.* |

#### 4.4 · Motion and card effects [D]

*how parts move and shine: motions, interactions, card effects*

The default card-effect picks (the card's edge and its light) are design cells (Style · Mode): Playful's Doodle is Playful's cell.

- **Scope:** App · **Owner:** The card · **Status:** decided · **Block:** M12 · **Shown:** planned
- **Data:** `D.app.effects.motion`, `D.blocks.inter`, `D.blocks.effects`
- **Parts, in order:** `s4` Motion and card effects
- **Unity:** new (looks); the Animation window for imported motions
- **Unity tool:** Animation window (imported motions)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Card motions (list) | decided | `D.app.effects.motion` | `s4` | Entrance, transition, with the scroll, emphasis, imported, by itself. |
| Interactions (list) | decided | `D.blocks.inter` | `s4` | How parts answer a touch. |
| Card effects (list) | decided | `D.blocks.effects` | `s4` | Edges, line dividers, light (fade, tone, living glass, rim light), moving (reveal, drift); the card's arrival and the dim behind it. |
| Look assets | decided | `D.app.effects.motion` | `s4` | Imported animation files, edge strips, divider pictures. *Note: Settled from the code: an imported animation is a motion of type imported (D.blocks.motions); edge strips and dividers are the effects' (D.blocks.effects).* |
| The default card-effect picks | decided | `D.blocks.effects` | `s4` | The card's edge and its light. |

#### 4.5 · Templates [D]

*the card starters a place applies (copied)*

Copied, never linked; each shows Picked in.

- **Scope:** App · **Owner:** The card · **Status:** decided · **Block:** M1 · M12 · **Shown:** built (part) 1 of 3
- **Data:** `block_templates`
- **Parts, in order:** `tpl:starters` Card starters (M12) · `tpl:blocks` Block templates (new; Unity-only; M1) · `tpl:pages` Page templates (new; later; M12)
- **Unity:** BlockTemplates.cs, CardStarters.cs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Card starters (read only) | decided |  | `tpl:starters` | Read only: the card starters the code declares; one is copied onto a place's card, then it is the place's own. *source CardStarters.* |
| Block templates | Unity-only · M1 | `block_templates` | `tpl:blocks` | Unity has them (drawn inside the Block Library). |
| Page templates | later · M12 |  | `tpl:pages` | For experience pages. *Note: Designed in L12.* |

#### 4.6 · Card Controls [D]

*the parts around the content: bar, top bar, page chrome*

Each card-only part as one foldout: options, declared properties, Aa, demo.

- **Scope:** App · **Owner:** The card · **Status:** decided · **Block:** M1 · M2.0 · M12 · **Shown:** built
- **Data:** `D.card.ctl`, `D.card.states`, `navigation`, `CardComponentSettings`, `strings`
- **Parts, in order:** `s5` Card Controls (M1)
- **Unity:** Navigation Bar, Card Components; Card Texts dissolves into each part's Aa
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Navigation bar · Section pager · Open Row · Expand Row | decided | `D.card.ctl` | `s5` | Expand Row shows 4.1's Open one at a time. The bar's look is the Navigation bar component's (1.2.5); the pager and the rows stay here. |
| Navigation bar · Bar Actions (item list) | decided | `D.card.ctl` | `s5` | The bar's items before its groups: an item list of the app's actions (the Guide by default, drawn as its avatar). Navigation Bar > Bar Actions. *Item list: ?, scope ?.* |
| The Guide button on a Half card | decided | `D.guide.ask.half_button` | `s5` | Floating (the default): the guide's Avatar button at the card's bottom left at half screen (and at full screen on a card with no bar), shown once the head of the card's guide panel is out of view; a tap opens the guide's panel growing from it, the card staying where it was. Hidden: no floating button. *field guide:ask.half_button; options Floating · Hidden; default "floating".* |
| Back · Breadcrumb · Top bar · Page chrome → app.design-system.ui-components.panel-bar | decided |  | `s5` | Reference: the card's top bar is the App tab's one Top bar (close, the page's name over the path, the other place, one page back; its surface by what is under it, AT-65): 1.2.6 › Panel bar. |
| Glossary popup · Term page · Contents sheet | decided | `D.card.ctl` | `s5` | Their words and look (a term's content is 8.2's). |
| Placed model chip · jump motion · Page foot · section opener · block frame | decided | `D.card.ctl` | `s5` | One part each. |
| Loading and states | decided | `D.card.states` | `s5` | The soon state and its page text, the mascot and AR scan states (the skeleton, tiles and spinner are 1.2's). |
| Hints [V] | decided | `D.card.hints` | `s5` | The guidance as the card shows it (a view). |
| Top bar buttons → app.design-system.ui-components.panel-bar | decided |  | `s5` | Reference: the top bar's buttons (left slot ✕ or ‹, 1-2 right buttons) are the App tab's Top bar's, AT-65: 1.2.6 › Panel bar. |
| Sticky action | later · M12 | `D.card.ctl` | `s5` | The one action that stays at the card's foot (a pick from the actions). *Note: Designed in L12.* |

#### 4.7 · See it as [D]

*the lens settings: the interests a visitor picks on the card*

The lens settings; the list is 8.2's kind Interest; the chips offer only the interests the card's blocks carry.

- **Scope:** App · **Owner:** The card · **Status:** decided · **Block:** M12 · **Shown:** planned
- **Data:** `D.card.lensCfg`
- **Parts, in order:** `s8` See it as · `s8topics` The wall's interests
- **Unity:** Card/Editor/SeeItAs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Keeps the lens settings only (P6).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Lenses | decided | `D.card.lensCfg` | `s8` | On · Off, the minimum interests, on the story page too, shown from. |
| The wall's interests → words.terms | decided |  | `s8topics` | Passive: read from 8.2 (kind Interest). |

#### 4.9 · On the wall [D]

*the card as the tablet beside its place: what it shows*

Presentation only: the card on the wall is the phone's card itself, drawn at 390 px and scaled; which blocks it shows. Its place, size and turn are the Wall panel's (2.5).

- **Scope:** App · **Owner:** The card · **Status:** decided · **Block:** M2 · **Shown:** built (part) 2 of 3
- **Data:** `D.card.onWall`
- **Parts, in order:** `cw:onwall` On the wall (M2) · `wc:cardwall` In the world (M3) · `wc:cardline` Its line (M3)
- **Unity:** CardOnWallView (inside WallPanelView)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| What it shows (read only) | decided |  | `cw:onwall` | The phone's card itself at 390 px, scaled as a whole: no header, nav bar, grab handle, margin or buttons; the hero's picture to the frame's edge. Its controls are the Mini's (4.1). |
| Show blocks up to | decided | `D.card.onWall.imp` | `cw:onwall` | Which blocks the tablet shows, by each block's importance (tags.imp): the visitor's Tells by default (their Depth now); the card on the screen keeps them all. *options The visitor's Tells · Importance 1-3 · 1-6 · Every block; default "tells".* |
| The guide's sentence (read only) | decided |  | `cw:onwall` | With the guide the tablet scrolls to the told block; the sentence said is lit there only when the step reads the block's own words; the caption stays in the Mini's row 2. |
| In the world | decided | `D.card.onWall.world` | `wc:cardwall` | The card on the wall (the tablet) as a wall panel: Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Opens at (cm on the screen) · Follows walking (%) · Pinch, at most (% of the short side) · Under an open control · Line, at most (cm) · Guiding › Squeezed from · Bursts at (m, WP-105); an empty field inherits the general rules (2.5 In the world), else the framework's default (WorldClasses), shown greyed; a set value carries Own · Reset. Defaults: turns toward the camera up to 30°, opens at 6 cm on the screen, follows walking 50 %, 20-60 % of the short side, pinch up to 90 %, hides, line 60 cm. |
| In the world › Its line | decided | `D.card.onWall.world.line` | `wc:cardline` | The line from the tablet to its place (the Line class): on the wall's plane (read only) · Size (cm, at least px) · Under an open control; an empty field inherits the general rules (2.5 In the world), else the framework's default (WorldClasses), shown greyed; a set value carries Own · Reset. Defaults: 0.4 cm, at least 1 px, fades. The other lines keep their homes (2.5 lists them). |
| › In the world › Its line › Under an open control | decided | `D.card.onWall.world.line.hide` | `wc:cardline` | The line under an open control: W6 (the lines draw with WorldLineView) builds it. *effect: unproven in the Lab.* |

#### 4.8 · Test [R] LAB

*Editor tools, never in the app: the demo card*

Editor tools, never in the app.

- **Scope:** App · **Owner:** Lab only (never built in Unity) · **Status:** decided · **Block:** none · **Shown:** LAB · **Was:** 4.0
- **Data:** `LAB.test`, `LAB.rowDemo`
- **Parts, in order:** `s0` Test (LAB)
- **Unity:** Card Container › Test (DetailCard.cs) and each section's Test
- **Test:** the Lab's own (never in Unity)
- **Note (for the developer):** Last in the tab (P23). Unity: Show demo card, Demo point and stop, Reset saved card state, Open Gallery (DEV), and each section's Test.

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The demo card **LAB** | decided | `LAB.test` | `s0` | Tile on every card, Demo components. |
| Saved answers · Forget → app.screens.settings-and-you.new-visitor **LAB** | decided |  | `s0` | Reference: the Editor's Forget is the visitor's New visitor (1.3.3 › Help and about). |

### Tab 5 · Library

**Block:** M2 · **Shown:** built (part)

> All the wall's media, one record each, the media looks, and the packs, credits and authoring rules. A record is edited here; its uses name it.

Help, not a section: the Kinds and cues reference (what each kind can be and do) opens from every Add… menu.

#### 5.1 · All media [I]

*every record, the one home of each, with its audits*

- **Scope:** Wall · **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** built (part) 1 of 2
- **Data:** `D.media`
- **Parts, in order:** `ml:all` All media · `mk:queue` Review queue
- **Unity:** MediaRecord (Media/Runtime/Data) · rows MediaRecordRows (Media/Editor) · Details = RegionDrawer (PoiEditor/Editor/Places, U-DC16) · Depicts = TimeTagPicker (WallTime/Editor)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Each record (list) | decided | `D.media` | `ml:all` | The rights of each record: Source, licence, AI record (derived), evidence and certainty (How we know), LODs, still, disclosure label (a fixed rule), review state, pack tier, Made by, Input rights, Code twin. Its name, words, date and media rows are The records'. *effect: unproven in the Lab; default null.* *Note: Array of records (mRec).* |
| **The records** | decided |  | `ml:all` | Each record, collapsed to its name: its words, its date, its place in the world, its details; one home each. |
| › Name | decided | `D.media[].name` | `ml:all` | The author's name for it, read in the Editor only (the visitor never sees it). Empty: its file's name. |
| › Screen reader text | decided | `D.media[].alt` | `ml:all` | What a screen reader says for it, in each language. |
| › Caption | decided | `D.media[].caption` | `ml:all` | Its caption, in each language and depth. |
| › Credit | decided | `D.media[].credit` | `ml:all` | Who made it and whose it is, in each language; the short line under its title. |
| › Depicts | decided | `D.media[].depicts` | `ml:all` | When the media shows: a stop of the wall's time, a year or a span, or a moment, by name; empty, the date is proposed from its caption, name or credit. Nothing depicting before 1800 is labelled Today. *range 1000-2100 year; default "".* *Note: Free text (a year or span), absent until set; no options/range.* |
| › Focus point | decided | `D.media[].focus` | `ml:all` | The point every crop keeps (tiles, covers), 0 to 1 across and down. Empty: the centre. |
| › Highlight | decided | `D.media[].highlight` | `ml:all` | A starred picture joins the card's Best of after the wow kinds (animation, 3D, then & now, 360, video). |
| › Now (then & now) | decided | `D.media[].then_now.now` | `ml:all` | Makes this picture a then & now: its now is another picture or the wall itself. Empty: a plain picture. |
| › In the world | decided | `D.media[].world` | `ml:all` | How it shows on the wall: Fit (on its place, aligned), Float (near the place), Pass (across the wall), Over (on a fitted picture); with a place on the wall it fits with the placing hints, without one it floats. The play button shows it on the running wall as it says: fitting, it flies to its place and snaps (Play first). |
| › Its place on the wall | decided | `D.media[].world.w · world.match` | `ml:all` | The place on the wall this item fits, by name, and how it sits there. With no points it fills its place's outline at its own shape (a place with no outline: at its marker, its own size). Place it (the default): the item at half strength over the wall in the Scene view, with move, turn and size handles; letting go writes its 3 points (one Undo a drag). Match 3 points (precise): click a point on the item, then the same point on the wall, three times; a 4th pair only shows the error in cm. Back to the place's box clears the points. Shown when In the world fits a place or is automatic. *Publish 9.6 (warn).* |
| › Best seen from | decided | `D.media[].world.stand_m` | `ml:all` | How far from the wall the visitor sees this piece best. Empty (grey): Auto, the distance where it fills the share of the screen set in 1.2.8 (Visitor position), for the phone preview's camera; then snapped to the wall's safe standing spots. Auto measures its real size: its place's box or its 3 points, else its Size in the world. Stand here puts the Scene view's camera at that spot, facing the piece's centre on its own face of the wall (a place on the wall first). *Publish 9.6 (warn); range 0.5-20 m.* |
| › Size in the world | decided | `D.media[].world.width_cm` | `ml:all` | Its real width in the world when it floats (the height comes from the picture, never distorted). The visitor sees it at this size, smaller only when several pieces share the screen, never larger. Empty (grey): 40 cm. A piece that fits its place on the wall takes the place's size (read only). Place it shows a floating item at half strength on the wall in the Scene view: sizing it there writes only this size, never a position. *range 3-500 cm.* |
| › Frame in the world | decided | `D.media[].world.frame` | `ml:all` | Whether it shows the frame round it in the world, to tell overlapping pictures apart. By its kind (grey): on for pictures and videos, off for 3D; or On, or Off. The frame's look comes later (U-WC2-7). |
| › Where it was taken | decided | `D.media[].spot` | `ml:all` | Where it was taken or where the view stands: a place on the wall, a point of a 3D model, or a map position. |
| › Chapters (read only) | decided |  | `ml:all` | Read only here: its chapters by time and name (edited with the player's timeline in a later block). |
| › Transcript | decided | `D.media[].transcript` | `ml:all` | The timed words of a video or a sound (a .vtt file): the read-along and the captions. |
| › Length | decided | `D.media[].length` | `ml:all` | Its length in seconds, for 0:55 on its tile and its title line. 0: unknown. |
| › Image of the audio | decided | `D.media[].audio_picture` | `ml:all` | What a sound shows while it plays: the playing effect, a picture, a carousel or a silent video. |
| › Preview | decided | `D.media[].preview` | `ml:all` | Its cover picture and the stretch its moving preview plays in lists (seconds; degrees of the turn for 3D and 360). Empty: the framework's. |
| › About (read only) | decided |  | `ml:all` | Read only here: the blocks its About panel shows, in the author's order. |
| › Points & links | decided | `D.media[].regions · panorama.points · model.points` | `ml:all` | Every point of this media and what each opens: drag a box or click a point on the picture, click a direction on a 360. A point that opens nothing is a label. *Publish 9.6 (warn).* |
| › Linked from (read only) | decided |  | `ml:all` | Read only: every point on this wall that opens this media or one of its points, each a link to it. |
| › **3D model** | decided |  | `ml:all` | What makes this media one 3D model: where it looks first, its real size, how it stands, its parts and its tour. Its points are in Points & links. |
| › › Entry view | decided | `D.media[].model.entry_view` | `ml:all` | Where the model looks when it opens and what a double tap returns to: yaw (turn), pitch (tilt) and zoom (1 normal, 2 twice as close). The app's default: the app's own framing. |
| › › Real size | decided | `D.media[].model.size_m` | `ml:all` | Its size in metres on its largest side, so it can stand in the world at scale (a statue, a bridge, a lamp): the 3D item page and See it here in 3D lay it at this size. 0: not said (the model's own units are metres). |
| › › Stands | decided | `D.media[].model.stands` | `ml:all` | How the model itself stands: on the ground, on a wall or floating. |
| › › Parts | decided | `D.media[].model.parts` | `ml:all` | The model's parts, however many (a palace's towers, a square's buildings, a bridge's arches): each with its words, the nodes of the model it covers, what a tap on it opens and when it stood. Colour: automatic for now. |
| › › Tour | decided | `D.media[].model.tour` | `ml:all` | The stops of a walk through the model, in order: a part or a point, and the view it looks from. No stops: the model's points, in order. |
| › **360 view** | decided |  | `ml:all` | What makes this media one 360 view: its name, the group of views it belongs to, where it opens and where north lies. Its points are in Points & links. |
| › › Name | decided | `D.media[].panorama.name` | `ml:all` | What this view is called, for the visitor (The tiled room, From the viewpoint, North corner). |
| › › Group | decided | `D.media[].panorama.group` | `ml:all` | A free label that groups views: Upper floor, North side. Empty: no group. |
| › › Order | decided | `D.media[].panorama.order` | `ml:all` | Where this view comes in its group (1 first). Views with the same order keep the set's order. |
| › › Entry view | decided | `D.media[].panorama.entry_view` | `ml:all` | Where the 360 looks when it opens and what a double tap returns to: yaw (0 straight ahead, right turns positive), pitch (up positive) and zoom (1 normal, 2 twice as close). The app's default: it looks straight ahead. |
| › › North | decided | `D.media[].panorama.north` | `ml:all` | Degrees from the wall's north to the middle of the picture; the mini-plan's cone turns by it. |
| › **Animation** | decided |  | `ml:all` |  |
| › › Effect preset (read only) | decided |  | `ml:all` | Read only here: the look it plays, one of this wall's Wall Life looks, by name. |
| › › New look... (button) | decided |  | `ml:all` | Makes a new look in this wall's Wall Life library from the look this animation has (or a quiet one that stays still under Calm and Reduce motion), names it Look N and picks it. One Ctrl+Z takes both back. |
| › Used in N places (read only) | decided |  | `ml:all` | Every place and set that holds it, each a link: the place's set (3.3.4, by the place's name) and the wall's set (3.1.8). |
| Its role | decided | `D.media[].role` | `ml:all` | Including A story's panel (labelled "Drawn for you by the app · AI"). *options (none) · Living panel · Repaint · Cover patch · Cut-out · Mask · Depth layers · Sound bed · One-shot · Keyframe · Golden frame · A scene's effect clip · A story's panel (the tile comic); default "".* *Note: Shown read only in library.js:98; the Lab has no pick control for it.* |
| Review queue | decided | `D.media[].review` | `mk:queue` | Takes on the wall beside the code twin, check chips, Approve; the label derived on approval. *Publish 9.4 (warn); options Draft · In review · Approved; default "approved".* *Note: Edited through the Approve button only (draft -> approved).* |
| Group by home · chips · search | later · M14 |  | `ml:all` | Type, review, Unused, AI-made, licence. |
| Bulk review and licence | later · M14 |  | `ml:all` | Many records at once. |

#### 5.2 · Media looks [D]

*each media kind's named looks, In a card and On the wall*

Values inside a look never vary by any option; a style changes the default-look picks (design cells). Each look has its Calm, Reduced, still, cost and cue.

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** planned
- **Data:** `D.effects.looks`, `D.effects.picks`, `D.blocks.styles`
- **Parts, in order:** `lk:looks` Looks by kind · `eg:Media` Media elements · `eg:Interactive` Interactive elements
- **Unity:** EffectDefinition, EffectLibrary; MapLayerView; CarouselElement
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Looks by kind (list) | decided | `D.effects.looks` | `lk:looks` | Wall effects (the Wall Life looks, portals, art styles), a model's look on the wall, 3D on the wall. *Publish 9.2 (blocks-build); default null.* |
| In the world → app.design-system.in-the-world.model3d | decided |  | `lk:looks` | Reference: how a 3D model sits in the world (floating over its ring, or on its spot by 3 point pairs; no frame; its commands under it; turned to the visitor) is the world container's, shown and stepped in 1.2.8 › 3D in the world. |
| **Time of day looks** | decided |  | `lk:looks` | Dawn, Dusk, Night, each in place: Grade (Lighter · Darker), Its tint (read only), Strength, Its floor (read only), the windows' glows, Mist on the river, Stars, Its painted part (read only); used by the Day axis's stops. |
| › Grade | decided | `D.effects.looks.*.o.grade.blend` | `lk:looks` | Whether the look lightens or darkens the wall. *options Lighter · Darker; default "screen".* |
| › Strength | decided | `D.effects.looks.*.o.grade.k` | `lk:looks` | How strongly the grade tints the wall. *range 0-1; default 0.46.* |
| › Window glow | decided | `D.effects.looks.*.o.glows` | `lk:looks` | How much the windows glow. *range 0-1; default 0.* |
| › Mist | decided | `D.effects.looks.*.o.mist` | `lk:looks` | How much mist lies on the river (Dawn only). *range 0-1; default 0.7.* *Note: Only tod_dawn has it (0.7).* |
| **Map layer looks** | decided |  | `lk:looks` | Today's streets, today's shore, the spots, the city 3D, the grid, An old plan, draped (opacity, a fade); the casing, the glow's strength, the water band. |
| › Line width | decided | `D.effects.looks.*.o.width_pt` | `lk:looks` | The map line's width. *range 0-8 pt; default 3.4.* *Note: Not in editor/looks.js's own kinds (LOOKS_OWN): the Lab draws no control for it; range is from LOOKS_RANGE or a proposal.* |
| › Dark casing | decided | `D.effects.looks.*.o.casing_pt` | `lk:looks` | A dark edge under the line. *range 0-6 pt; default 2.2.* *Note: Not in editor/looks.js's own kinds (LOOKS_OWN): the Lab draws no control for it; range is from LOOKS_RANGE or a proposal.* |
| › Glow | decided | `D.effects.looks.*.o.glow_pt` | `lk:looks` | The glow around the line. *range 0-24 pt; default 12.* *Note: Not in editor/looks.js's own kinds (LOOKS_OWN): the Lab draws no control for it; range is from LOOKS_RANGE or a proposal.* |
| › Water band | decided | `D.effects.looks.*.o.band_pt` | `lk:looks` | A band along the shore. *range 0-32 pt; default 0.* *Note: Not in editor/looks.js's own kinds (LOOKS_OWN): the Lab draws no control for it; range is from LOOKS_RANGE or a proposal.* |
| › Spot ring | decided | `D.effects.looks.*.o.ring_pt` | `lk:looks` | A ring around each spot. *range 0-16 pt; default 0.* *Note: Not in editor/looks.js's own kinds (LOOKS_OWN): the Lab draws no control for it; range is from LOOKS_RANGE or a proposal.* |
| › Dims the painting | decided | `D.effects.looks.*.o.dim` | `lk:looks` | How much the painting dims under the map. *range 0-1; default 0.3.* *Note: Not in editor/looks.js's own kinds (LOOKS_OWN): the Lab draws no control for it; range is from LOOKS_RANGE or a proposal.* |
| › Names at most | decided | `D.effects.looks.*.o.labels` | `lk:looks` | The most names shown. *range 0-8; default 5.* *Note: Not in editor/looks.js's own kinds (LOOKS_OWN): the Lab draws no control for it; range is from LOOKS_RANGE or a proposal.* |
| › Reveal | decided | `D.effects.looks.*.o.reveal_s` | `lk:looks` | How long the layer takes to appear. *range 0-10 s; default 2.4.* *Note: Not in editor/looks.js's own kinds (LOOKS_OWN): the Lab draws no control for it; range is from LOOKS_RANGE or a proposal.* |
| › Leaders to the spot | decided | `D.effects.looks.*.o.leaders` | `lk:looks` | A dashed line from each spot to its place. *options On · Off; default false.* |
| **Chalk lines** | decided |  | `lk:looks` | Off · On inside a look; Playful's map uses pick the chalk looks (a Style option), never an audience value. *Note: Was Off · For Fun · Always (P22, editor.md §8 #9: a look value never varies by audience).* |
| › Chalk lines | decided | `D.effects.looks.*.o.chalk` | `lk:looks` | Whether the look draws chalk lines. *options Off · Fun · Always; default "fun".* *Note: Default 'fun' in ml_streets and ml_shore; other map looks have no chalk key. LOOKS_CHOICE offers off/fun/always; the row text says Off or On, so uncertain.* |
| **The presentation** | decided |  | `eg:Media` | Shown controls, defaults, the viewer's and player's options, captions on, the counter (Progress dots with "2 of 4"). |
| › Picture tap | decided | `D.blocks.styles.picture.*.o.pictap` | `eg:Media` | What a tap on a picture does: Opens the item shows its item page in Media when the picture has a record there; with no record a tap does nothing. *options Opens the item · None; default "open_item".* |
| › Pair tap | decided | `D.blocks.styles.picture_pair.*.o.pptap` | `eg:Media` | What a tap on a pair's picture does: Opens the item shows its item page in Media when the picture has a record there; with no record a tap does nothing. *options Opens the item · None; default "open_item".* |
| › Video tap | decided | `D.blocks.styles.video.*.o.vtap` | `eg:Media` | What a tap on a video does: Opens the item shows its item page in Media; on the card the video plays as a muted loop. *options Opens the item · None; default "open_item".* |
| › Speed button | decided | `D.blocks.styles.audio.*.o.speed` | `eg:Media` | The speeds the visitor steps through. *options Narration · Wide · Off; default "narration".* |
| › Captions | decided | `D.blocks.styles.audio.*.o.acap` | `eg:Media` | Whether captions start on. *options On at start · Off at start; default "on".* |
| **Interactive elements** | decided |  | `eg:Interactive` | Their looks. |
| › Player look | decided | `D.blocks.styles.audio.*.o.alook` | `eg:Interactive` | A full player bar or a small chip. *options Player Bar · Chip; default "bar".* |
| › Callout tap | decided | `D.blocks.styles.callout.*.o.calltap` | `eg:Interactive` | Whether a tap flips the callout. *options None · Tap to Flip; default "none".* |
| The video player's options | later · M6 |  | `eg:Media` | Its look values. *Note: Designed in L6.* |
| The wall reveal's looks · the sound of the place's look | later · M3 |  | `lk:looks` | Two look families. *Note: Designed in L3.* |
| Each media kind's default look pick | later · M3 |  | `lk:looks` | In a card and On the wall: design cells (Style · Mode). *Note: Designed in L3.* |
| Wall Life parts · the seven kinds (list) | decided | `D.effects.lifeKinds` | `lk:looks` | Wall Life's seven kinds as records (Repaint, Flat animation, Hinged piece, Agent on a path, Particles, Glowing points, Screen guest): where each stands, when it plays, and its form on a Low, Mid and High phone (Full · Still · Off), edited in place; a kind's looks named. *Note: Lab L3f: lk:lifekinds in Looks by kind › Wall Life looks; prints design_review/l3f/s3_*.jpg. Record: part, name, where (region · path · band · points · edge), when (reveal · loop · focus · every · stand), tiers.low / .mid / .high (full · still · off).* |

#### 5.3 · Framework stock [R]

*the framework's stock media, read only*

Unity has it (CardDefaultMedia); the Lab only planned it.

- **Scope:** App · **Owner:** Services · **Status:** Unity-only · **Block:** M2 · **Shown:** built
- **Data:** `CardMediaLibrary`
- **Parts, in order:** `lib:stock` Framework stock (new; Unity-only)
- **Unity:** CardDefaultMedia.cs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The framework's stock media | Unity-only · M2 | `CardMediaLibrary` | `lib:stock` | Read only. |

#### 5.4 · Wall Kits [R]

*sets of looks and uses copied onto a wall*

- **Scope:** App · **Owner:** Services · **Status:** later · **Block:** M14 · **Shown:** later
- **Parts, in order:** `lib:kits` Wall Kits (new; later)
- **Unity:** WallKit
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The framework's kits | later · M14 |  | `lib:kits` | Read only. |
| The wall's own kits | later · M14 |  | `lib:kits` | Copied, never linked. |

#### 5.5 · Packs [R]

*what each pack holds and the pack meter*

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** built (part) 1 of 2
- **Data:** `D.app.packs`
- **Parts, in order:** `ml:packs` Packs · `ml:offer` What is offered before the visit (M2a4)
- **Unity:** Services/Editor/Packs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The packs (list) | decided | `D.app.packs` | `ml:packs` | Essential, Showcase…: what each holds (by each asset's pack tier) and its size. *Publish 9.5 (warn); default null.* *Note: Object: essential 60, full 250 (MB budgets), plus wifi, stream, offer.* |
| What is offered before the visit | decided | `D.app.packs.offer` | `ml:offer` | Once, after the consent, when the phone is on Wi-Fi and the pack is not on it: a slim banner, Take the visit with you?, with its size, Download and Not now. Never a second modal. Never: no offer; Settings › Downloads still has it. *field app.policy:packs.offer; options On Wi-Fi, once · Never; default "wifi".* |
| The budgets and the Wi-Fi rule → app.policy | decided |  | `ml:offer` | Reference: each tier's budget and the Wi-Fi rule are 1.5 Packs and downloads'. |

#### 5.6 · Labels, credits and partners [R]

*the label rules, the partners, the credits page*

The rule is fixed today: a reconstruction's label, the AI mark.

- **Scope:** App · **Owner:** Services · **Status:** later · **Block:** M14 · **Shown:** later
- **Parts, in order:** `lib:credits` Labels, credits and partners (new; later)
- **Unity:** Services/Editor/Credits
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The label rules | later · M14 |  | `lib:credits` | When the Reconstruction label and the AI disclosure show. |
| The partners | later · M14 |  | `lib:credits` | Name, logo, reuse terms. |
| The credits page's contents | later · M14 |  | `lib:credits` | Computed from the records and the partners. *Publish 9.4 (warn).* |

#### 5.7 · Authoring [R]

*generation jobs, providers, caps and spend*

Providers, caps and spend are account-wide. Keys are never in the Editor.

- **Scope:** App · **Owner:** Services · **Status:** decided · **Block:** M14 · **Shown:** planned
- **Data:** `D.authoring`
- **Parts, in order:** `mk:providers` Providers (DEV) · `mk:kinds` Each kind · `mk:caps` Caps and spend (DEV) · `mk:style` The style guide · `mk:templates` Prompt templates · `mk:jobs` Jobs
- **Unity:** Services/Editor/Authoring
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Providers (read only) **DEV** | decided |  | `mk:providers` | Key found yes or no (never the key), prices with their date. The code list MEDIA_PROVIDERS, read only. |
| Each kind | decided | `D.authoring.kinds` | `mk:kinds` | What can be made, including the Story panel (the tile comic, its prompt template). |
| Caps and spend **DEV** | decided | `D.authoring.caps` | `mk:caps` | "Paid jobs ask first", a monthly cap per provider, the spend meter. |
| The style guide | decided | `D.authoring.style` | `mk:style` | The wall's palette, negatives, motion rules. |
| Prompt templates | decided | `D.authoring.templates` | `mk:templates` | Per kind. |
| Jobs | decided | `D.authoring.jobs` | `mk:jobs` | The queue: each job card. |
| The assistant's jobs and guardrails | later · M14 |  | `mk:jobs` | What the assistant may make. |

### Tab 6 · Experiences

**Block:** M6 · **Shown:** planned

> Routes, games, moments and stories across places, in an order or with a goal. The places themselves are in Places.

6.0 holds the defaults every route, game or story starts with; an item sets its own value where it declares one.

#### 6.0 · Shared rules [R]

*the defaults every route, game and story starts with, and the suggestions*

The defaults every route, game and story starts with.

- **Scope:** Wall · **Owner:** Routes and suggestions · **Status:** decided · **Block:** M6 · M7 · M10 · **Shown:** planned
- **Data:** `D.wall.routeRules`, `D.wall.gameRules`, `D.wall.suggest`, `D.wall.storyRules`
- **Parts, in order:** `exp:shared` Routes (M10) · `exp:gamerules` Games (M7; Play) · `exp:suggest` Suggestions (M10) · `exp:storyrules` Stories (M6; Stories and moments) · `gt:stories` Stories (Stories and moments)
- **Unity:** RouteRules, CrowdRule, AmbientPivotRule, SnapRule, FamilyRoles, StoryShelf, StoryWeave
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Azu's offers moved to 7.4 (P9) and Shared play to 1.8 (P8).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| **Routes** | decided | `D.wall.routeRules` | `exp:shared` | At each stop, by depth (Go on by itself · Ask · Choices); When a stop is blocked (Another first · On the picture · Wait); The line (Along the foot · On the path zone · Off); The ambient offer (On · Off, Look for 6-30 s). |
| › The visitor's time (read only) | decided |  | `exp:shared` | Passive: the visitor sets the time and may take places out; past their time the guide says it once a place. |
| Games | decided | `D.wall.gameRules` | `exp:gamerules` | The hunt (found by, the hints' pace, the reward); Put it back (pieces and snap, comfort); With a family (Roles · Off); the rally's answer rule, scoring and route rhythm; the sort's tries and cards; code declarations passive. *effect: unproven in the Lab.* |
| › Search during a game (read only) | decided |  | `exp:gamerules` | Passive: it hides the answers and offers a hint. |
| Suggestions | decided | `D.wall.suggest` | `exp:suggest` | On · Off, Learn from this visit; the ranker's and the gates' declarations and the moments (passive); their words (Aa). |
| Stories | decided | `D.wall.storyRules` | `exp:storyrules` | The reel's limits, The thread (On · Off), The thread now, The end's pace and The story offer (passive). |
| Route flexibility (read only) | decided |  | `exp:shared` | How far a route bends to the visitor (ROUTE_FLEX), read only. |
| The shelf (read only) | decided |  | `exp:storyrules` | The shelf's teasers as Audience × Depth cells (SHELF_RULES), read only. |
| Each game kind's rules (read only) | decided |  | `exp:gamerules` | PUZZLE_FORMS, RALLY_RULES, SORT_RULES, HUNT_RULES, YEAR_RULES, PAIR_RULES, WQ_RULES, read only. |
| Stories' words (Aa) | decided | `D.words.tx` | `gt:stories` | The story words: the kinds, People say, Look up, Another story here, the offer (Aa). |

#### 6.1 · Routes [I]

*routes across places: who leads, stops, the plan per depth*

The items are the routes, the automatic "A tour of the wall" first; the visitor's own route is a read-only item after them.

- **Scope:** Wall · **Owner:** Routes and suggestions · **Status:** decided · **Block:** M10 · **Shown:** planned · **A list:** Routes (route, routes)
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
| Interests · Icon | decided | `D.wall.routes` | `exp:route` | Its interests (8.2) and its icon (a design cell by Style). *effect: unproven in the Lab.* *Note: Was Topics (P6).* |
| A story route | decided | `D.wall.routes` | `exp:route` | Its story (a picker into 6.4), Its stops (passive, from the story's Link beats), Plays at; Try ▶. |
| The interest routes | decided | `D.wall.routeThemes` | `exp:route` | "Automatic · interest" (an interest with at least 3 places with a card): Made from, Shown, Plays at, Hide · Make it mine. *Note: Settled from the code: the interest routes are made from the places' interests (route-themes.js); the author's record is D.wall.routeThemes (hidden), a route made mine is copied into D.wall.routes.* |
| The welcome (read only) | decided |  | `exp:route` | Passive: what the wall's welcome would offer now to the scope bar's visitor. |
| Your own route [V] | decided | `P.favourites` | `exp:route` | A read-only item: Made from (My list), Its rules, Who leads, Make it mine; Make it a route (one Undo step). |
| Written routes from scratch | later · M10 |  | `exp:route` | Add a route, its stops picked. *Note: Designed in L10.* |
| Its stops' own lines and a page of blocks | later · M10 |  | `exp:route` | Per stop. *Note: Designed in L10.* |
| Its Media | later · M14 |  | `exp:route` | `media/routes/<route>/`. |
| Routes that cross walls | later · M14 |  | `exp:route` | Stored in app.json. |

#### 6.2 · Games [I]

*the wall's games, the medals and the month's challenge*

One list of several kinds; each game's switch is its Shown. Guess the year is one game with two modes.

- **Scope:** Wall · **Owner:** Play · **Status:** decided · **Block:** M7 · **Shown:** planned · **A list:** Games (game, games)
- **Data:** `D.wall.games`, `D.wall.medals`, `D.wall.challenge`
- **Parts, in order:** `exp:games` Games (Lab: `exp:game`) · `exp:game` A game · `exp:challenge` The month's challenge
- **Unity:** WallGame, WallHunt, FindRule, WallPuzzle, PuzzlePlan, WallQuest, QuestClue, QuizRally, SortPlan, YearScoreRule, GuessYearView, MedalRule
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** P11, editor.md §8 #5.
- **Never owns:** questions (→ 3.3.7 one place, 3.1.6 several); hunt zones (→ 3.2); the tour's pacing (→ 7.3); the defaults of a kind (→ 6.0); the Album screen (→ 1.3)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Games (item list) | decided | `D.wall.games` | `exp:games` | The wall's games, in order: each a kind from the registry with its rules, its page and icon. The default list: Find it on the wall, Put the tiles back, Azu's lost tiles, Quiz rally, Timeline sort, Guess the year, Which came first?. *Item list: GameKindRegistry, scope place.* *effect: unproven in the Lab.* |
| Medals | decided | `D.wall.medals` | `exp:game` | An accordion in place: name, icon, Counts, Facet, Value, How many, the locked hint, + Add, the passive checks; a medal's art is code. |
| The month's challenge | decided | `D.wall.challenge` | `exp:challenge` | On · Off, its words, its goal and how many, From, To, its prize, Today's code at the desk, Try. |
| Expert's quest | later · M7 |  | `exp:game` | An optional written quest for Expert. *Note: This wall's example: The merchant's lost letter. Designed in L7.* |
| Written hunts | later · M7 |  | `exp:game` | Beside the automatic one; places as finds. *Note: Designed in L7.* |
| Each game's page and icon | later · M7 |  | `exp:game` | Its page of blocks. *Note: Designed in L7.* |
| Its Media | later · M14 |  | `exp:game` | `media/games/<game>/`. |

#### 6.3 · Moments [I]

*shows and journeys: named orders of existing Media here*

Acts and a scene's parts are read by reference, never copied. A journey's stops are picked from 3.1.4.

- **Scope:** Wall · **Owner:** Stories and moments · **Status:** decided · **Block:** M6 · **Shown:** planned · **A list:** Moments (moment, moments)
- **Data:** `D.wall.moments`
- **Parts, in order:** `exp:moment` A moment
- **Unity:** WallMomentDefinition (Show, Journey), its TimeState track
- **Unity tool:** Timeline
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| **A show** | decided | `D.wall.moments` | `exp:moment` | Its Media here in order. |
| › How to watch | decided | `D.wall.moments` | `exp:moment` | Asked once a visit: On your phone, like a film · On the wall · Not now; On the phone (the whole wall, then the glide to each part); On the wall (the aim target and its edge arrow). |
| › The good spot · The tour's end → places.the-wall.standing | decided |  | `exp:moment` | The move-back guide's share of the wall in view; the tour ends by 3.1.3's A spot to watch the show. |
| › Along | decided | `D.wall.moments` | `exp:moment` | Its own time · The day; along the day: each Day stop's share (Normal and Deep; Quick: Not reached), a part's At (hour), a still's hour. |
| A journey | decided | `D.wall.moments` | `exp:moment` | Its scene (a link), its stops (each an act or a stop from 3.1.4, its seconds per depth, its line; Remove this stop; + Add a stop, the next stop of its axis or zoom), How to watch, Its end (passive: the quiet, then The rebuilding line), Its hook, Who and when (passive). |
| A journey over a zoom's hours | decided | `D.wall.moments` | `exp:moment` | The journey over the earthquake zoom's hours. *Note: This wall's example: The morning of 1 November.* |
| A show along the day | later · M6 | `D.wall.moments` | `exp:moment` | A show along The day (its Along data only so far). *Note: Designed in L6. This wall's example: A day in 1700.* |
| How one starts: a date | later · M6 |  | `exp:moment` | A moment that starts on its date. *Note: Designed in L6.* |

#### 6.4 · Stories [I]

*stories across places, and every card's story: kind, hook, beats, end*

One Story record on beats (When + Where + What), read by one function. The first row lists every card's story, read only.

- **Scope:** Wall · **Owner:** Stories and moments · **Status:** decided · **Block:** M6 · **Shown:** planned · **A list:** Stories (story, stories)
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
| A panel's caption | later · M6 |  | `exp:story` | Fun's speech bubbles, Expert's dates. *Note: Designed in L6.* |

### Tab 7 · Guide

**Block:** M5 · **Shown:** built (part)

> The mascot and everything it says or does on its own. What it says about one place is in Places › that POI › Guide script.

Any value keyed by a place is not the Guide's: it lives in Places › the POI › Guide script, shown here read only with Edit ›.

#### 7.0 · Media [I]

*the guide's music tracks and voice files, each with its record*

Their records are Library › 5.1's today.

- **Scope:** App · **Owner:** The guide · **Status:** later · **Block:** M14 · **Shown:** later
- **Data:** `media/guide/`
- **Parts, in order:** `gd:media` Media (new; later)
- **Unity:** Guide/Editor/Media
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Music tracks and voice recordings | later · M14 |  | `gd:media` | Each with its record. |
| Add (button) | later · M14 |  | `gd:media` | A new track or recording. |
| Lines that play media [V] | later · M14 |  | `gd:media` | A view: which guide lines start media (edited on their target). |

#### 7.1 · The mascot [D]

*who it is, its look, voice, speech on screen, manner, gestures and how it asks the visitor*

The mascot's character and liveliness vary by Audience (cells); its default look pick by Style.

- **Scope:** App · **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** built (part) 6 of 14
- **Data:** `D.guide`
- **Parts, in order:** `wc:azu` In the world (M3) · `gt:panel` The guide's panel (new; M5a)
- **Unity:** GuideConfig, GuideVoiceSettings
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Split into numbered sections (P19).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| In the world | decided | `D.guide.azu.world` | `wc:azu` | Azu and his balloon on the wall, his own cell: Turn (mode + cap) · Size (cm · at least · at most, the class's units; % = of the short side) · Under an open control; an empty field inherits the general rules (2.5 In the world), else the framework's default (WorldClasses), shown greyed; a set value carries Own · Reset. Defaults: faces the camera, 15 cm, 64-96 px (the seen figure at least 56 pt), hides. |
| › Walks to what it shows | decided | `D.guide.azu.world.walks` | `wc:azu` | On the wall the mascot walks to beside what it shows; off: it stays home and looks. Off the screen it leans on that edge. Reduce Motion: it appears there, no walk. One choice per Style (Playful walks, Premium looks by default). *field guide:azu.world.walks; cell theme; options Walks to it · Looks from home.* |
| The guide's panel › Show while talking | decided | `D.guide.ask.show_while_talking` | `gt:panel` | When the guide shows a block or a picture of the card while it talks: Mini (the default) folds its panel into the guide's Mini at the card's foot, so the card shows the block lit, and Up there opens the conversation again; Stay leaves the panel open over the card. The end of its words never reopens the panel. *field guide:ask.show_while_talking; options Mini · Stay; default "mini".* |

##### 7.1.1 · Who and look [D]

*who it is, its character, its 3D model and props*

- **Scope:** App · **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** built (part) 1 of 4
- **Data:** `D.guide.azuModel`
- **Parts, in order:** `s7mascot` The mascot's words · `s7who` Who · `gt:look` Look (Lab: `gt:look`, `set:guide.mascot`) · `gt:tools` Model tools (LAB) · `gt:poses` Poses (new; M5a)
- **Unity:** MascotProp (on the head bone)
- **Unity tool:** Prefab Mode (the model and its props)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Who | decided | `D.guide` | `s7who` | Its name and who it is. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| Character | decided | `D.guide.azuModel` | `gt:look` | The character per audience (a cell by Audience): its 3D model, its still picture, preview; Visitor may change it. |
| Model | decided | `D.guide` | `gt:look` | The 3D model. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| Poses (list) | decided | `guide:mascot.catalog[].poses` | `gt:poses` | The poses the app asks of any mascot. Only Idle is required; a missing pose uses the fallback named on its row and is listed before a build. Names that match the model's clips fill themselves. *Publish 9.7 (warn); source MascotContract.Poses.* |
| Props | decided | `D.guide.props` | `gt:look` | A look-asset list (the powdered wig, the captain's hat): each with Worn by (its cameo beats) and Try ▶. |
| Model tools **LAB** | decided | `LAB` | `gt:tools` | The model's clips, Import…, a model from a picture. |
| The mascot's words (Aa) | decided | `D.words.tx` | `s7mascot` | Aa. |
| Seasonal looks | later · M5 |  | `gt:look` | And when they apply. *Note: Designed in L5.* |
| Its portrait in the action bar · the Mascot peek | later · M5 |  | `gt:look` | The mascot on any screen. *Note: Designed in L5.* |

##### 7.1.2 · Voice and guide [D]

*its voice and who may hear which, its speed, the answers, the music under it*

- **Scope:** App · **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** built
- **Data:** `D.guide.voice`
- **Parts, in order:** `gt:voice` Voice and guide (Lab: `gt:voice`, `s7vg`, `s7voice`, `set:guide.voice`, `set:guide.speed`, `set:guide.music`; M5a)
- **Unity:** GuideVoiceService, GuideVoiceSettings
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The voice set | decided | `D.guide.voice.set` | `gt:voice` | The rendered voice the guide speaks in, a pack per language. A line the set has no recording of is said live in the set's own voice (Azure), else shown as words alone; never the phone's voice. *field guide:voice.set; source GuideVoiceSets; default "azure-ryan-duarte".* |
| Offered to visitors | decided | `D.guide.voice` | `gt:voice` | The sets a visitor may pick in Settings > The guide: only sets that cover every line. |
| Coverage (read only) | decided |  | `gt:voice` | Every line the guide can say, its owner, and whether the set has its recording. |
| Speaking now (read only) | decided |  | `gt:voice` | While the app plays: the line being said, its source (recording, live, words alone) and why the sources before it did not speak. |
| Speeds | decided | `D.guide.voice.speeds` | `gt:voice` | The speeds the speed button offers; Off keeps the voice at its normal speed. *field guide:voice.speeds; options Narration (0.75x to 1.5x) · Wide (0.5x to 2x) · Off (normal speed only); default "wide".* |
| Speed | decided | `D.guide.voice.speed` | `gt:voice` | The speed a visitor starts at (the visitor may change it where Settings offers it). *field guide:voice.speed; range 0.5-2; default 1.* |
| A line with no recording | decided | `D.guide.voice.noRec` | `gt:voice` | What plays when a line has no recording in the set (an edited or new line): the set's own voice made live, cached on the device; offline or failing, the words alone with a notice. *field guide:voice.no_rec; options Live voice, then words · Words only; default "voice".* |
| The cameo voice (read only) | decided |  | `gt:voice` | Passive: a man's cameo is the set's voice lowered (pitch −10 %, rate −8 %); a woman's is the set's other voice. |
| Spoken answer · Voice of the answers | decided | `D.guide.voice` | `gt:voice` | How Ask's answers sound. |
| Voice render model (read only) **DEV** | decided |  | `gt:voice` | Read only: the engine that says a line live, always Azure, in the set's own voice per language. |
| Voice in this browser **LAB** | decided | `LAB` | `gt:voice` | The browser's own voice. |
| Music | decided | `D.guide` | `gt:voice` | Music bed (Visitor may change it), Music volume, Under the voice, Track (a pick from 7.0; its credit is the file's record), Playing now. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |

##### 7.1.3 · Speech on screen and captions [D]

*how its words show while it speaks, and the captions*

- **Scope:** App · **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** built (part) 1 of 2
- **Data:** `D.guide`
- **Parts, in order:** `gt:speech` Speech on screen (M5a) · `s7cap` Captions (Lab: `s7cap`, `set:guide.captions`)
- **Unity:** Guide/Editor/Captions
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| **Highlight what is read** | decided | `D.guide.speech` | `gt:speech` | How the words being said light up wherever they show: Comet (a light runs along the line, the last words fading behind it), Sentence, Fill or Word. Reduce Motion lights word by word. |
| › Highlight style | decided | `D.guide.speech.highlight` | `gt:speech` | Comet (the default): one continuous light along the line from the fading tail to the word being said, which is lit with an underline. Sentence: a soft band over the sentence being said and the light on its word. Fill: every word said stays lit. Word: only the word being said. *field guide:speech.highlight; options Comet · Sentence · Fill · Word; default "comet".* |
| › Trail | decided | `D.guide.speech.trail` | `gt:speech` | Comet only: how many words the fading tail covers behind the word being said (2-14 words, 6 by default). *field guide:speech.trail; range 2-14; default 6.* |
| › Glide | decided | `D.guide.speech.glide` | `gt:speech` | On (the default): the light slides through each word in time with the voice. Off: it steps word by word. Reduce Motion always steps word by word; the tail stays. *field guide:speech.glide; options On · Off; default true.* |
| Where the words show | decided | `D.guide` | `gt:speech` | Words during a tour (In the balloon, the default; at text L and in the card the teleprompter), Its height, A tip's bubble. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| The panels | decided | `D.app.components.panel.light` | `gt:speech` | The Mini, the open panel and the teleprompter; the panels in dark mode; Try. |
| The Mini player → app.design-system.ui-components | decided |  | `gt:speech` | Reference: the Mini is the shared Mini (1.2.5 › Mini body). |
| Captions | decided | `D.guide` | `s7cap` | On (Visitor may change it) and their look. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| Ask when the sound is off | decided | `D.guide` | `s7cap` | On · Off: the in-tour ask. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |

##### 7.1.4 · Manner and moments [D]

*how big, how lively, how it speaks and moves; its introduction and its walk*

- **Scope:** App · **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** built (part) 1 of 3
- **Data:** `D.guide`
- **Parts, in order:** `gt:manner` Manner · `gt:moments` The mascot's moments · `gt:oncard` On the card (new; M5a)
- **Unity:** AzuDirector
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Size · Liveliness · Mouth · How it moves · Moods | decided | `D.guide` | `gt:manner` | Liveliness is a cell by Audience. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| Where the mascot waits while the words scroll | decided | `D.guide` | `gt:manner` | Beside the words (the default) · By the ✦. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| Tap on the mascot · Try | decided | `D.guide` | `gt:manner` | What a tap does. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| On the card | decided | `D.guide.mascot.on_card` | `gt:oncard` | When the guide shows a detail on the card: the mascot walks out and sits by it, or stays in the Mini and looks. Reduce Motion: it stays and looks. One choice per Style (Playful walks out, Premium looks by default). *field guide:mascot.on_card; cell theme; options Walks out · Looks from the Mini.* |
| Long press: pick up | decided | `D.guide.mascot.pick_up` | `gt:oncard` | A long press (0.35 s) lifts the mascot off the card; dropped within 2 cm of its button it goes home, elsewhere it stays until the place ends. The first time, a hand shows the gesture with the words Drag me home. Off: the mascot cannot be dragged. *field guide:mascot.pick_up; options On · Off; default true.* |
| Introduction · Walks to the wall · Try | decided | `D.guide` | `gt:moments` | When it introduces itself, and its walk to the wall. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |

##### 7.1.5 · Gestures [D]

*the gesture library: placement, expression, attention, idle*

- **Scope:** App · **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned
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

- **Scope:** App · **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned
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

- **Scope:** App · **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** built (part) 4 of 10
- **Data:** `D.guide`, `D.tour.tours`, `D.app.effectPolicy.tour`
- **Parts, in order:** `gt1:rules` The tour's fixed rules (Lab: `gt1`) · `s7auto` Tour from the card · `s7more` Tell me more · `s7focus` Focus (M5a) · `s7move` The tour's movement · `s7dock` Guide panel (Lab: `s7dock`, `s7tour`) · `gt:ways` Ways in (Lab: `gt:ways`, `s7gbtn`, `s7hero`) · `gt:resume` The saved place (Lab: `s7resume`; M5a2) · `gt:world` In the world · `s7end` The tour's end
- **Unity:** GuideConfig, WorldTourController, TourStageResolver
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** a place's script and end picks (→ 3.3.7); captions and music (→ 7.1.2, 7.1.3); the Header's Start and the Guide block (→ 4.3); What next? (→ 1.3); a quiz's wait (→ 7.3)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Fixed rules (read only) | decided |  | `gt1:rules` | Passive: the tour's rules. |
| Tour from the card | decided | `D.guide` | `s7auto` | With AI, words a step, teaser words, the mascot's intro lines per block kind. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| Tell me more | decided | `D.guide` | `s7more` | A block's deeper parts, told by importance. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| **Focus · the spotlight, the demo hand and the beat card** | decided | `D.guide.focus` | `s7focus` | How the guide shows what it talks about, on a tour and in a chat: a block, a part of a picture. The demo hand and the beat card come with their own rows. |
| › On a block | decided | `D.guide.focus.on_block` | `s7focus` | How the guide shows a block, on a tour and in a chat: a gold bar at its left by default. Dim the rest is for the tour only. *field guide:focus.on_block; options The left bar · Dim the rest · Soft ring · Off; default "bar".* |
| › Into pictures | decided | `D.guide.focus.into_pictures` | `s7focus` | How the guide shows a part of a picture: camera corners on it, and a small part zooms in (the default); or corners only; or a ring. *field guide:focus.into_pictures; options Corners, zoom when small · Corners · Ring; default "corners_zoom".* |
| The tour's movement | decided | `D.guide` | `s7move` | How the guide moves between stops. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| The hand shows the way | decided | `D.guide.focus.hand` | `s7move` | The guide reaches what it shows the way a visitor would: a hand taps the bar, scrolls, opens the page. Off: the same steps, no hand. Long paths show the first and the last step. A tap by the visitor jumps to the end. *field guide:focus.hand; options On · Off; default true.* |
| Guide panel | decided | `D.guide` | `s7dock` | Look, words, voice moving, speed button, starts at, controls at Mini, the talk button, sounds, suggested questions shown; Tour controls' words (Aa). *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| The Mini player → app.design-system.ui-components | decided |  | `s7dock` | Reference: the guide panel's Mini is the shared Mini (1.2.5 › Mini body). |
| Stop | decided | `D.guide.stopUndo` | `s7dock` | Ask first (the default): X on the Mini while the guide talks, or Stop, pauses the guide and a small sheet asks "Stop the visit?" (Continue the visit / Stop); the Mini stays until it is answered. With the guide silent X closes at once. Undo toast: Stop ends the tour at once, with no question. *field guide:tour.stop_undo; options Ask first · Undo toast; default "ask".* |
| Ways in | decided | `D.guide` | `gt:ways` | The Guide button (icon, side, label folds), the ✦ menu and its entries (Things to try, How to use the card, What next?, Today's city), Start the guide glows; the ✦ menu at Half shows the card's own items only (a fixed rule). *until guide.the-tour.the-star-menu.* *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| Continue the tour | decided | `D.guide.svOn` | `gt:resume` | On: a tour left before its end (Stop, the card closed, another place, the app left) is offered on the next visit too, as "Continue the tour (step 5 of 13)" beside "Start again", the mascot saying "Where we were: ..." first; a tour changed since starts again and says so once. Off: only a Stop in this visit is offered, back to its sentence. *field guide:tour.resume; options On · Off; default true.* |
| Forget after | decided | `D.guide.svForget` | `gt:resume` | How long a place kept from an earlier visit is offered; older, the tour starts from its start. *field guide:tour.forget; options 1 day · 7 days · 30 days · Never; default "7".* |
| The ✦ menu (item list) | later · M5 | `D.guide` | `gt:ways` | The ✦ menu's actions, grouped Play ›, Through time ›, Watch ›; today's order the default. Pins and conditions live in each action (pin, offers). *Item list: ActionRegistry, scope guide.* *Note: Designed in L5; the key is set then. Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| In the world | decided | `D.guide` | `gt:world` | Where the tour plays (On the wall, the default with the camera · In the card) and the balloon's size per stage. *effect: unproven in the Lab.* *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| During a tour: the rest of the wall | decided | `D.app.effectPolicy.tour` | `gt:world` | Dimmed (the default: the told place in the spotlight) · As is. *Note: Moved from 1.5 Policy (P12); its data key stays.* |
| Where to stand → places.the-wall.standing | decided |  | `gt:world` | Passive: as a tour starts on the wall, the pill names the safe standing spot whose reach holds the place (3.1.3), once a spot a visit. |
| The tour balloon's sizes (read only) | decided |  | `gt:world` | Read only: the Bead, Caption and Panel sizes, the string, the spring. |
| The tour's end | decided | `D.guide` | `s7end` | The end line and the scroll to the showcase; its rules and templates' words. *Note: Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |
| What next? → app.after-the-visit.what-next | decided |  | `s7end` | Reference: What next? is 1.9.1's (the element's one home). *Note: P10.* |

#### 7.3 · Games on the tour [D]

*the tour's pacing of its games: the quiz, Don't say it!, Find it on the wall, the breather*

The tour's pacing of its games. Guess the year is 6.2's game with an On the tour mode; the quiz rally's Along a route is 6.2's. These rows vary by Audience, and At most a tour by Depth (cells).

- **Scope:** App · **Owner:** The guide · **Status:** decided · **Block:** M7 · **Shown:** planned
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
| Guess the year on the tour → exp.games | decided |  | `gd:g:ontour` | Reference to 6.2 › Guess the year's On the tour mode. |
| Don't say it! · Find it on the wall · the breather | decided | `D.guidance.kinds` | `gd:g:ontour` | Each game's rules and its Shown (Don't say it!'s tap window and false taps; Find it's give up and hint after). |
| Asking during a game | decided | `D.guide.gaOn, D.guide.gaBack, D.guide.gaBackS, D.guide.gaH1, D.guide.gaH2, D.guide.gaH3, D.guide.gaStrict` | `gd:g:ontour` | What the guide may ask while a game runs. *Note: Split in L7: one key per row.* |
| A quiz's wait | decided | `D.guide` | `s7coach` | Quiz hint, Insists, Waits and its words. *Note: Moved from 7.2 (P12). Split in L5: one key per row (the Guide's 89 D.guide.* keys).* |

#### 7.4 · The mascot speaks up [D]

*tips, remarks, play and walkthroughs, Azu's offers; the first pages by a link*

How often the mascot speaks unprompted: Talkativeness and Azu's offers sit together.

- **Scope:** App · **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned
- **Data:** `D.guidance`, `D.wall.offers`
- **Parts, in order:** `gt4` Guidance · `exp:offers` Azu's offers (was on 6.0)
- **Unity:** GuidanceCatalog asset
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** One home (P9).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Talkativeness | decided | `D.guidance.pace` | `gt4` | The pace (a tip at most every N s) and the ratio (each kind's weight at the start and at the end of the visit): cells by Audience × Depth. |
| Overall | decided | `D.guidance` | `gt4` | Remember across visits, Show less, the cue room, freshness, the learning. |
| The groups and their items (list) | decided | `D.guidance.items` | `gt4` | Each item with its words (content cells), its Shown (in Only if) and its gesture (in Show, with its mark). Each item's Button is a pick from the app's actions (ActionRegistry, scope guide; show and hunt are actions). |
| The mascot joins | decided | `D.guidance` | `gt4` | Whether the mascot joins the coach mark and the tips (a cell by Audience). *Note: This wall's example: Azu the mascot.* |
| What's in view · Fun · sequences | decided | `D.guidance` | `gt4` | The one What's in view switch; joke picks and seasonal lines; How to use the card. |
| Lines no single place owns · the suggested next place | decided | `D.guidance` | `gt4` | Wall-wide or zone remarks; the mascot's suggestion (What next? opens it). |
| The mascot's offers | decided | `D.wall.offers` | `exp:offers` | How often (Rarely · Sometimes · Off) for every unprompted offer (the ambient offer's moment, a look suggestion, the in-tour asks); the asks with their moments (passive); their words (Aa). *Note: This wall's example: Azu's offers.* |
| First pages → app.screens | decided | `D.guidance.kinds` | `gt4` | Reference to 1.3 › Onboarding (Edit in App ›). |
| The coach mark | later · M5 |  | `gt4` | The coach mark's look and moments. *Note: Designed in L5.* |

#### 7.5 · Ask the mascot [D]

*the visitor's questions: what the visitor sees, what the mascot reads, the engine*

For the pilot, Ask runs with real AI on the developer's own device: the key is pasted once in a development-build-only field and kept in the device's secure storage; never in the build or in git.

- **Scope:** App · **Owner:** The guide · **Status:** decided · **Block:** M5 · M15 · **Shown:** built (part) 2 of 5
- **Data:** `D.agent`
- **Parts, in order:** `s7ask` What the visitor sees (Lab: `gt3`, `s7ask`) · `s7cam` Ask about the view · `gt:know` Knowledge · `gt:targets` What the guide can show (new; M5a) · `s7agent` The engine (DEV)
- **Unity:** GuideConfig (Ask); Runtime/AI (Ask, agent tools)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| What the visitor sees | decided | `D.agent` | `s7ask` | Answers from, link cards, the trace under each answer, the answers' voice; the panel's and the answers' words (Aa). |
| Ask about the view | decided | `D.wall.camCfg` | `s7cam` | Shows What's in view's state (Edit › to 7.4); the Make me a route chip. *Note: Split in L5: one key per row.* |
| Knowledge | decided | `D.agent` | `gt:know` | App context, What is sent, Photo of the view, What it reads, General knowledge. |
| Knowledge › App context | decided | `D.agent.ctx` | `gt:know` | On (the default): each question carries where the visitor is in the app, nothing of it kept: the screen, the card's stop, the place, the section and the block in view (its kind and heading), the picture looked at, the tour and its step, the audience, the lens and the language. The guide's panel shows the same as its first line (You're reading About · Quick facts) and picks its suggested questions from it. *field guide:ask.context; options On · Off; default true.* |
| Its tools | decided | `D.agent` | `gt:know` | Targets and Actions in the app: list_add (Add to my list), set_time (Auto: moves the wall's time), show_today (Auto: draws a place's spot today and says how far). |
| What the guide can show [V] | decided |  | `gt:targets` | Read only: everything on the chosen place's card the guide can point at (the place, its sections, blocks and pictures), as the guide and its tools see them. Each row opens its home to edit it. *source ShowTargetRegistry.List.* |
| The engine **DEV** | decided | `D.agent` | `s7agent` | Guide mode, the model, its limits (longest answer, cost, model steps, timeout, questions a session), inputs (text and voice). |
| Services and keys · the test console **LAB** | decided | `LAB` | `s7agent` | This computer's keys (paste, test) and the scenes by hand. |
| The development key field **DEV** | Unity-only · M5 |  | `s7agent` | Development builds only: the key pasted once on the device, kept in its secure storage. |
| Names on the points **LAB** | decided | `LAB` | `s7ask` | Lab-only names on the wall's points for Ask. |
| The Ask service | Unity-only · M15 |  | `s7ask` | The proxy that holds the model key; the dev-build key field until then. |

#### 7.6 · Test [R] LAB

*Editor tools, never in the app: the Lab's wall, the voice test, a simulated visit*

Last in the tab. Start the app and the clock are the preview bar's (0.4).

- **Scope:** App · **Owner:** Lab only (never built in Unity) · **Status:** decided · **Block:** none · **Shown:** LAB
- **Data:** `LAB`, `ui`
- **Parts, in order:** `gt0` Test (LAB) · `s7vtest` Voice test (LAB) · `guide:json` The guide's json box (LAB)
- **Unity:** none: each section's Test sub-foldout
- **Test:** the Lab's own (never in Unity)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Start the app: a first run · a later launch → app.screens.start-and-first-run **LAB** | decided |  | `gt0` | Edit in Apps › 1.3.2 Start and first run › Start the app. |
| The Lab's wall **LAB** | decided | `LAB` | `gt0` | Its stand-in for the camera (Wall (the Lab)), never in the app. |
| The voice test **LAB** | decided | `LAB` | `s7vtest` | Show next now, Why not now?, Log. |
| The visitor · Simulate a visit **LAB** | decided | `LAB` | `gt0` | New visit, leave for 31 min, reset, Details; the visitor-settings stand-ins only the Guide reads. |
| The guide's json box (read only) **DEV** | decided |  | `guide:json` | Read only. |

### Tab 8 · Languages & Terms

**Block:** M2 · **Shown:** built (part)

> The wall's languages and its shared words. Every other word is edited where it is used.

The terms are one list the search and the card both read. The Texts check lists every text of the wall: a text edited there is the same value as at its part.

#### 8.1 · Languages [D]

*the wall's languages, for every text*

- **Scope:** Wall · **Owner:** Services · **Status:** decided · **Block:** M2a3 · **Shown:** planned
- **Data:** `D.wall.langs`
- **Parts, in order:** `w1` Languages
- **Unity:** LanguageService; card_settings.languages; Unity Localization
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The languages (list) | decided | `D.wall.langs.list` | `w1` | Locales, fallback, another region, and Opens in (its home: 1.1 and 3.1.1 refer here). *Publish 9.1 (warn); default null.* *Note: Array {code,name,locale}; fallback, opensIn and near are siblings (D.wall.langs.*).* |
| Ready for visitors (read only) | decided |  | `w1` | Read only: words, voice coverage, grammar pack. *Publish 9.3 (warn).* |
| Ready for visitors: alt text and captions (read only) | decided |  | `w1` | N of M. *Publish 9.3 (warn); source WordCoverageRule.* |

#### 8.2 · Terms [D]

*the glossary, the search's synonyms and the facts vocabulary, one list*

Each term has a Kind; the interests (kind Interest) are the wall's interests, read by 3.3.1, 4.7, 6.1 and 2.6.

- **Scope:** Wall · **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** built
- **Data:** `D.wall.terms`, `glossary`, `synonym_groups`
- **Parts, in order:** `w2` Terms · `w2:eras` Eras (new)
- **Unity:** CardGlossary.cs; Synonym Groups (SearchFilter.cs); TermEntry
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Each term (list) | decided | `D.wall.terms` | `w2` | Its words, definition and page in every language; Used by; Try a word. *default null.* *Note: Array; each term's words are cells by language (name, def, page: scope.js D.wall.terms.*.def/name).* |
| Kind | decided | `D.wall.terms[].kind` | `w2` | Glossary · Synonyms · Person · Style · Era (a span of years) · Function (a short phrase) · Motif · Interest; a passive Used by n places. *options Glossary · Person · Style · Era · Function · Motif · Interest; default "".* *Note: Kinds as stored. No Editor control for it in the Lab, and Synonyms has no stored kind (a glossary-less row with no definition, terms t4-t7, is search-only): row name lists Synonyms but it is derived.* |
| Eras (list) | decided | `eras.json › terms` | `w2:eras` | The wall's eras, each a span of years (the gallery's period keys, a media's or a place's When): an accordion, each Name, Short name, From and To; Remove; + Add an era. Problems (a date that does not read, an end before its start, two eras sharing a year) show as a warning. *default null.* *Note: eras.json terms[] (TermEntry; EraRule reads them). Named by its Name, never its key.* |
| An Era's Name (Aa) | decided | `D.wall.terms.*.name` | `w2:eras` | What the era is called, in every language (the scope bar picks the language). *cell language; default null.* |
| An Era's Short name (Aa) | decided | `D.wall.terms.*.short` | `w2:eras` | Every language, optional: the era's short form where a key is tight ("Manu."). Empty: the name is used. *cell language; default null.* |
| An Era's From | decided | `D.wall.terms.*.from` | `w2:eras` | The year the era starts, inside it (a year, a decade like 1580s, c. 1500). Empty: no start, it runs back for ever. *range 1000-2100 year; default "".* *Note: Free text (a year, a decade like 1580s, c. 1500), empty = open; EraRule reads it; no options.* |
| An Era's To | decided | `D.wall.terms.*.to` | `w2:eras` | The year the era ends, outside it: the next era starts here. Empty: no end, it runs on to today. *range 1000-2100 year; default "".* *Note: Free text (a year, a decade like 1580s, c. 1500), empty = open; EraRule reads it; no options.* |
| + Add an era (button) | decided | `D.wall.terms` | `w2:eras` | A new era starting where the last one ends. |
| + Add an interest (button) | decided | `D.wall.terms` | `w2` | A new term of kind Interest. |

#### 8.3 · Texts check [V]

*every text of the wall in one list, for translators*

Nothing of its own: each word with Lives in and Go to; it edits the same value as at its home.

- **Scope:** Wall · **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** built
- **Data:** `D.words.tx`
- **Parts, in order:** `w3` Texts check
- **Unity:** CardStrings.asset; Unity Localization tables
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Every visitor word [V] | decided | `D.words.tx` | `w3` | Interface, content, words inside components, questions, jokes, audience words, the hero's title, Open Row words, interest names: with Lives in and Go to. *Publish 9.3 (warn).* |
| **Filters** | decided |  | `w3` | Missing a language, Empty, Interface, Content, Media, New, Retired, App texts. |
| › Filter | decided | `ui.txf` | `w3` | Which texts the check lists. *options All · Interface · Content · Empty · New · Retired · App texts; default "all".* *Note: The row text also lists Media and Missing-a-language; the Lab has no such chip (Empty = 'missing').* |
| › Find a text | decided | `ui.txq` | `w3` | Find a text by its words. *default "".* *Note: Free text.* |
| Export · import (button) **DEV** | decided |  | `w3` | For translators. |

### Tab 9 · Publish

**Block:** M2c · **Shown:** built (part)

> Is this wall ready, and what stops a build: every line a state, a count and Go to › its home. Warnings never block; only 9.6's errors and 9.7 stop a build.

Generated from the rows' check (group 9.1-9.7, severity warn · blocks-build); it stores nothing.

#### 9.1 · Setup [V]

*the journey, one line a step: wall, languages, tracking, standing, places*

Stores nothing: each line is a state, a count and Go to › its home (the home row's check).

- **Scope:** Wall · **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M2c · **Shown:** planned
- **Parts, in order:** `pub:setup` Setup (new; M2c)
- **Unity:** PoiEditor/Editor/Publish (generated from the rows' check)
- **Test:** its lines resolve to their homes (render_index.py)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Its lines [V] | decided |  | `pub:setup` | One line per home row whose check names 9.1: its state, its count, Go to ›. *reads words.languages.the-languages, places.the-wall.tracking.the-wall-s-scale, places.the-wall.standing.safe-standing-spots, places.a-zone.a-section.* |

#### 9.2 · Content [V]

*per section: places with a card, a guide script, alt text; empty cells*

Stores nothing: each line is a state, a count and Go to › its home (the home row's check).

- **Scope:** Wall · **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M3 · **Shown:** built
- **Parts, in order:** `pub:content` Content (new; M3) · `tools:ready` Readiness and publishing (new)
- **Unity:** PoiEditor/Editor/Publish (generated from the rows' check)
- **Test:** its lines resolve to their homes (render_index.py)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Its lines [V] | decided |  | `pub:content` | One line per home row whose check names 9.2: its state, its count, Go to ›. *reads tools.the-scope-bar.n-empty, places.a-poi.identity.name-and-summary, places.a-poi.identity.what-it-is, library.media-looks.looks-by-kind.* |
| The readiness report [V] | decided |  | `tools:ready` | Per section: places with a card, a guide script, alt text, credits; the content counts. Warns only. |

#### 9.3 · Words [V]

*missing a language, empty, new; voice coverage, grammar pack, alt text and captions*

Stores nothing: each line is a state, a count and Go to › its home (the home row's check).

- **Scope:** Wall · **Owner:** Services · **Status:** decided · **Block:** M2c · **Shown:** planned
- **Parts, in order:** `pub:words` Words (new; M2c)
- **Unity:** PoiEditor/Editor/Publish (generated from the rows' check)
- **Test:** its lines resolve to their homes (render_index.py)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Its lines [V] | decided |  | `pub:words` | One line per home row whose check names 9.3: its state, its count, Go to ›. *reads words.texts-check.every-visitor-word, words.languages.ready-for-visitors, words.languages.ready-for-visitors-alt-text-and-captions.* |

#### 9.4 · Media and rights [V]

*the review queue, each card's warnings, credits, rights and licences*

Stores nothing: each line is a state, a count and Go to › its home (the home row's check).

- **Scope:** Wall · **Owner:** Services · **Status:** decided · **Block:** M2 · M14 · **Shown:** planned
- **Parts, in order:** `pub:media-and-rights` Media and rights (new; M2)
- **Unity:** PoiEditor/Editor/Publish (generated from the rows' check)
- **Test:** its lines resolve to their homes (render_index.py)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Its lines [V] | decided |  | `pub:media-and-rights` | One line per home row whose check names 9.4: its state, its count, Go to ›. *reads library.all-media.review-queue, places.a-poi.card.the-card-s-warnings, library.labels-credits-and-partners.the-credits-page-s-contents.* |
| Before publishing [V] | later · M14 |  | `tools:ready` | Missing credits, rights and licences listed. Warns; never blocks the build, tests or Play. |

#### 9.5 · Size and budget [V]

*the wall's budget, the packs' sizes, the base size against its cap*

Stores nothing: each line is a state, a count and Go to › its home (the home row's check).

- **Scope:** Wall · **Owner:** Services · **Status:** decided · **Block:** M2 · M3 · **Shown:** planned
- **Parts, in order:** `pub:size-and-budget` Size and budget (new; M2)
- **Unity:** PoiEditor/Editor/Publish (generated from the rows' check)
- **Test:** its lines resolve to their homes (render_index.py)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Its lines [V] | decided |  | `pub:size-and-budget` | One line per home row whose check names 9.5: its state, its count, Go to ›. *reads places.the-wall.on-the-wall.budget, library.packs.the-packs.* |

#### 9.6 · Data checks [V]

*the validator's findings by name, errors then warnings; the config checks*

Stores nothing: each line is a state, a count and Go to › its home (the home row's check).

- **Scope:** Wall · **Owner:** The wall · **Status:** decided · **Block:** M2c · **Shown:** built
- **Parts, in order:** `pub:data-checks` Data checks (new; M2c)
- **Unity:** PoiEditor/Editor/Publish (generated from the rows' check)
- **Test:** its lines resolve to their homes (render_index.py)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Its lines [V] | decided |  | `pub:data-checks` | One line per home row whose check names 9.6: its state, its count, Go to ›. *reads tools.unity-s-developer-chrome.validator-findings, tools.unity-s-developer-chrome.config-checks.* |

#### 9.7 · Before a build [V]

*stand-in markers, developer switches, the open scene, the last bake, the mascot's missing poses (warnings), Build*

Stores nothing: each line is a state, a count and Go to › its home (the home row's check).

- **Scope:** Editor · **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M2c · **Shown:** built (part) 1 of 2
- **Parts, in order:** `pub:before-a-build` Before a build (new; M2c) · `pub:build` Build (new; DEV; M2c)
- **Unity:** PoiEditor/Editor/Publish (generated from the rows' check)
- **Test:** its lines resolve to their homes (render_index.py)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Its lines [V] | decided |  | `pub:before-a-build` | One line per home row whose check names 9.7: its state, its count, Go to ›. *reads tools.unity-s-developer-chrome.stand-in-markers, tools.unity-s-developer-chrome.dev-switches-on, tools.unity-s-developer-chrome.open-scene-and-bake, guide.the-mascot.who-and-look.poses.* |
| Build (button) **DEV** | decided |  | `pub:build` | Builds the app; refused while a 9.6 error or a 9.7 line stands. |

### 4.9 · The clean-ups' record

What the clean-ups retired, renamed and moved: version 0 from the Lab's tree and the old index (`_6.0_Unity_Plan_Inputs/editor.md`), version 1 the final app's index (`_6.12_Plan_Audit/G_index_changes.md`, proposal G).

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
| Additions for the ThemeAsset (part ap:adds) | 1.2 | An Addition mark on each token row plus a family filter "only additions" (1.2.2 Tokens) replace the summary list. | G |
| The base button order · the Auto rule | 1.3 | Three item lists (Buttons, Media, From the search) over the action registry replace it. | G |
| Which came first? | 6.2 | One item of 6.2 › Games (an item list over GameKindRegistry); today's 7 are its default list. | G |
| Guess the year | 6.2 | One item of 6.2 › Games (an item list over GameKindRegistry); today's 7 are its default list. | G |
| Timeline sort | 6.2 | One item of 6.2 › Games (an item list over GameKindRegistry); today's 7 are its default list. | G |
| Quiz rally | 6.2 | One item of 6.2 › Games (an item list over GameKindRegistry); today's 7 are its default list. | G |
| Azu's lost tiles | 6.2 | One item of 6.2 › Games (an item list over GameKindRegistry); today's 7 are its default list. | G |
| Put the tiles back | 6.2 | One item of 6.2 › Games (an item list over GameKindRegistry); today's 7 are its default list. | G |
| Find it on the wall | 6.2 | One item of 6.2 › Games (an item list over GameKindRegistry); today's 7 are its default list. | G |
| Games · the order by audience | 1.3.6 | A cell of Explore › Sections (one order per Audience): Fun's order puts the games before the tours (round L2c). | L2c |
| Haptics' strength | 1.4 | One of the cues' channels, now 1.2.5 › Cues › Haptics · Strength · Sounds · Volume (app/design.json cues, round L2c). | L2c |
| The app's default layout | 1.3.5 | W's On-tap look default: the Recipe (a design cell per Style x Mode) is the one default (round L2c, addendum 2). | L2c |
| On-tap layouts | 1.3.5 | W's six On-tap looks merged into the composer's recipes (Minimal, Sheet with tiles, Card only; Radial = Panel + ring, Floating panels = Fan-out, Immersive card = the composer). | L2c |
| Button groups | 1.3.5 | W's button groups (Radial ring, Capsule, Links in the tag, Dock, Tiles): the composer's Buttons place and Button look parts. | L2c |
| Button labels · when the phone moves · Ask field | 1.3.5 | Merged: each button's words are its item's (Buttons, Media, From the search: Words, Aa); how the panel follows the phone is Compose › Facing. | L2c |
| The tag looks | 2.3 | Merged into On tap's composer: the tag's family (label, chip, card, immersive, panel) is Compose › Body and the recipes (1.3.5); a level's label at rest is 2.3 › The marker label looks. | L2c |
| 2.6 › Today's city (a reference) | 2.6 | Find and Today's city sit on one tab now (1.3.7, 1.3.6): the switch is 1.3.6's own row. | L2d |
| 1.2.2 › Colour roles | 1.2.2 | Merged into one developer row, Tokens (11 families): the tokens are read only, pinned by tests; authors change the look through 1.2.1's knobs and 1.2.4's options. | L2d |
| 1.2.2 › Tints · Gradient | 1.2.2 | Merged into one developer row, Tokens (11 families): the tokens are read only, pinned by tests; authors change the look through 1.2.1's knobs and 1.2.4's options. | L2d |
| 1.2.2 › Type sizes | 1.2.2 | Merged into one developer row, Tokens (11 families): the tokens are read only, pinned by tests; authors change the look through 1.2.1's knobs and 1.2.4's options. | L2d |
| 1.2.2 › Space | 1.2.2 | Merged into one developer row, Tokens (11 families): the tokens are read only, pinned by tests; authors change the look through 1.2.1's knobs and 1.2.4's options. | L2d |
| 1.2.2 › Radius | 1.2.2 | Merged into one developer row, Tokens (11 families): the tokens are read only, pinned by tests; authors change the look through 1.2.1's knobs and 1.2.4's options. | L2d |
| 1.2.2 › Lines and outlines | 1.2.2 | Merged into one developer row, Tokens (11 families): the tokens are read only, pinned by tests; authors change the look through 1.2.1's knobs and 1.2.4's options. | L2d |
| 1.2.2 › Shadows and elevation | 1.2.2 | Merged into one developer row, Tokens (11 families): the tokens are read only, pinned by tests; authors change the look through 1.2.1's knobs and 1.2.4's options. | L2d |
| 1.2.2 › Glass | 1.2.2 | Merged into one developer row, Tokens (11 families): the tokens are read only, pinned by tests; authors change the look through 1.2.1's knobs and 1.2.4's options. | L2d |
| 1.2.2 › Motion | 1.2.2 | Merged into one developer row, Tokens (11 families): the tokens are read only, pinned by tests; authors change the look through 1.2.1's knobs and 1.2.4's options. | L2d |
| 1.2.2 › Alphas | 1.2.2 | Merged into one developer row, Tokens (11 families): the tokens are read only, pinned by tests; authors change the look through 1.2.1's knobs and 1.2.4's options. | L2d |
| 1.2.2 › Sizes | 1.2.2 | Merged into one developer row, Tokens (11 families): the tokens are read only, pinned by tests; authors change the look through 1.2.1's knobs and 1.2.4's options. | L2d |
| 1.2.2 › Layers | 1.2.2 | Merged into one developer row, Tokens (11 families): the tokens are read only, pinned by tests; authors change the look through 1.2.1's knobs and 1.2.4's options. | L2d |
| 1.2.5 › Cues › Haptics · Strength · Sounds · Volume | 1.2.5 | Merged into 1.4's channel rows (Haptics, Strength, Sounds, Volume): one owner for the cue list and its channels. | L2d |
| 1.4 › The cues' channels (a reference to 1.2.5) | 1.4 | The channels are 1.4's own rows now (the cue list's one owner). | L2d |
| 1.4 › Cues (D.app.sound) | 1.4 | Merged into 1.4 › The cues: one list, D.app.cues.cues (its key was wrong). | L2d |
| 1.5 › Device tier, battery saver, the budget rules | 1.5 | Merged into 1.5 › Performance: the device tier (a read-only line), the frame guard, battery saver, Bright light's threshold. | L2d |
| 1.2.5 › Frame guard (one bundled row) | 1.2.5 | Moved to 1.5 › Performance as its three rows (budget, over the budget for, back after): a policy number, not a look. | L2d |
| Block cards | 1.2.1 | merged into Roundness: a block card's corner is the Roundness set's medium radius in every style (V7a; both styles used Medium) | V7a |
| Glass | 1.2.1 | dropped (V7a): Unity draws no blur behind a panel (V6), so Blurred camera and Solid tint look the same on the phone; V7c's Opacity per mode, Volume and Cloud replace it | V7a |
| Style · Mode | 1.1 | replaced by the two rows themselves (V7a): the Theme and the Mode a visitor starts on live in 1.1 now | V7a |
| 0.4 › Wall | 0.4 | a copy of 0.1's wall picker (the one home) | E1 |
| 0.6 › The accordion bar | 0.6 | Collapse all = Open to level › Closed now (a copy); One section open at a time moved to 0.9 | E1 |
| 1.2.5 › Enter and exit presets | 1.2.5 | the Motion table (1.2.5) lists every preset with its values | V7e |
| 2.7 › Compose › Facing | 2.7 | the Wall panel class's Turn toward me (2.5) decides: 90 = it always faces the phone, less = it turns toward the phone up to its cap | V7f2 |
| 2.7 · Place, size and turn | 2.7 | its own In the world part on this node holds the panel's place, size and turn (the developer, 06 dec: each client in its own domain) | V9L2 |
| 4.9 · Place, size and turn | 4.9 | its own In the world part on this node holds the panel's place, size and turn (the developer, 06 dec: each client in its own domain) | V9L2 |
| 1.2.1 · Tab glass | 1.2.1 | derived from Sheet glass; the old panels' glass goes with TsPanel (U6) | AT-270 |
| 1.2.1 · Glass material | 1.2.1 | the surfaces' depth and tone are the material now (K8) | AT-270 |
| 1.2.1 · The seven roles | 1.2.1 | the role colours are the group colours (AT-269, --ts-role-* leaves in U6) | AT-270 |
| 1.2.7 · Panels | 1.2.7 | a panel is a surface (depth, tone, step) now (K8) | AT-270 |
| 1.2.7 · Each panel's picks | 1.2.7 | a panel is a surface (depth, tone, step) now (K8) | AT-270 |
| 1.2.7 · Panel · States | 1.2.7 | a panel is a surface (depth, tone, step) now (K8) | AT-270 |
| 1.2.7 · Panel · Top row inset | 1.2.7 | the sheet's top row is a level-4 component's measure (K8) | AT-270 |
| 1.2.10 · Materials | 1.2.10 | the glass volume and cloud are the surfaces' relief and steps now (K8, §9 U1) | AT-270 |
| 1.2.10 · Surfaces | 1.2.10 | the glass volume and cloud are the surfaces' relief and steps now (K8, §9 U1) | AT-270 |
| 1.2.10 · + New material | 1.2.10 | the glass volume and cloud are the surfaces' relief and steps now (K8, §9 U1) | AT-270 |
| 1.2.10 · Volume | 1.2.10 | the glass volume and cloud are the surfaces' relief and steps now (K8, §9 U1) | AT-270 |
| 1.2.10 · Cloud | 1.2.10 | the glass volume and cloud are the surfaces' relief and steps now (K8, §9 U1) | AT-270 |
| 1.2.10 · Cloud from | 1.2.10 | the glass volume and cloud are the surfaces' relief and steps now (K8, §9 U1) | AT-270 |
| 1.2.10 · Cloud to | 1.2.10 | the glass volume and cloud are the surfaces' relief and steps now (K8, §9 U1) | AT-270 |
| 1.2.10 · Cloud drift | 1.2.10 | the glass volume and cloud are the surfaces' relief and steps now (K8, §9 U1) | AT-270 |
| 1.2.10 · Balloon › Outline | 1.2.10 | the balloon wears the base lines (K8) | AT-270 |
| 1.2.10 · Balloon › Line normal | 1.2.10 | the balloon wears the base lines (K8) | AT-270 |
| 1.2.10 · Balloon › Line bold | 1.2.10 | the balloon wears the base lines (K8) | AT-270 |
| 1.2.10 · Balloon › Volume | 1.2.10 | the balloon body's pick holds its relief (K8) | AT-270 |
| 1.2.10 · Balloon › Category dot on names | 1.2.10 | the category colour is the balloon body's (K8) | AT-270 |
| 1.2.10 · Balloon › Tape on the card | 1.2.10 | one row for the name tape: Balloon label tape (U4B) | AT-270 |
| 1.2.10 · Balloon › Sign post on a place | 1.2.10 | the sign post is the pin's face (U4B) | AT-270 |
| 1.2.4 · Components | 1.2.4 | a read-only list of the kit's families: each family's rows are in 1.2.4 and 1.2.5 now | AT-270 |
| 1.2.4 · Navigation bar | 1.2.4 | the navigation bar's rows live in 1.2.5 itself | AT-270 |
| 1.2.4 · Pointer | 1.2.4 | the pointer is the pin (U4B) | AT-270 |
| 1.2.4 · Card | 1.2.4 | the card is the choice card (K8) | AT-270 |
| 1.2.4 · Buttons › Selected › Form | 1.2.4 | the chosen form is the disc's chosen pick (U3) | AT-270 |
| 1.2.4 · Chevron | 1.2.4 | the chevron rows are elements (U3) | AT-270 |
| 1.2.4 · Point marker | 1.2.4 | the point marker is the timeline point (U3) | AT-270 |
| 1.2.4 · Kinds | 1.2.4 | an M2.1 plan the level picks replace (K8) | AT-270 |
| 1.2.4 · Material | 1.2.4 | an M2.1 plan the level picks replace (K8) | AT-270 |
| 1.2.4 · Label type | 1.2.4 | an M2.1 plan the level picks replace (K8) | AT-270 |
| 1.2.4 · Configured | 1.2.4 | an M2.1 plan the level picks replace (K8) | AT-270 |
| 1.2.4 · Effects | 1.2.4 | an M2.1 plan; effects are 1.2.7's | AT-270 |
| 1.2.4 · Text field and search box › Lines | 1.2.4 | the field is an element (U3) | AT-270 |
| 1.2.4 · Text field and search box › Field button | 1.2.4 | the field button is an element (U3) | AT-270 |
| 1.2.4 · Text field and search box | 1.2.4 | the field is an element (U3) | AT-270 |
| 1.2.4 · Segmented › Size | 1.2.4 | the segmented is an element (U3) | AT-270 |
| 1.2.4 · Timeline | 1.2.4 | the timeline sits in the sub-row's day line (U4A) | AT-270 |
| 1.2.4 · Mini player | 1.2.4 | the Mini is a level-4 component (U4B) | AT-270 |
| 1.2.5 · Top bar | 1.2.5 | a reference row became the top bar's and the search's own level-4 picks (KIT-FIX) | KIT-FIX |
| 1.2.5 · Search bar | 1.2.5 | a reference row became the top bar's and the search's own level-4 picks (KIT-FIX) | KIT-FIX |
| UI icons › Animated | 1.2.1 | The icons by function list shows which icons loop; the loop is endless and stops when hidden (U-ICONS-1). | U-ICONS-1 |
| UI icons › To the screen and On the wall | 1.2.1 | A pair is a property of its function in the icons list (U-ICONS-1). | U-ICONS-1 |
| Light disc icon stroke | 1.2.4 | One bold line for every chosen or switched-on icon (--ts-icon-stroke-bold, U-ICONS-1). | U-ICONS-1 |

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
| 1.3.5 › Placement | 1.3.5 › Compose › Facing | Round L2b: a part of the On-tap composer (D.app.onTap.compose.facing), set by the Recipe, overridable. | L2b |
| 1.3.5 › Line | 1.3.5 › Compose › Line | Round L2b: a part of the On-tap composer (D.app.onTap.compose.line), set by the Recipe, overridable. | L2b |
| 1.3.5 › Picture | 1.3.5 › Compose › Picture | Round L2b: a part of the On-tap composer (D.app.onTap.compose.picture), set by the Recipe, overridable. | L2b |
| 1.3.5 › First action | 1.3.5 › Compose › Button look | Round L2b: a part of the On-tap composer (D.app.onTap.compose.look), set by the Recipe, overridable. | L2b |
| Design system (1.2) | Styles |  | V7a |
| Looks (1.2.1) | Tokens |  | V7a |
| Primitives (1.2.3) | Elements |  | V7a |
| Motion (1.2.5) | Effects |  | V7a |
| Wobble | Line style (Clean · Sketchy · Doodle) |  | V7a |
| Style (the visitor's dimension) | Theme | cells keep Unity's cell value style-mode until the Unity port | V7a |
| Tokens (part ap:tok, 1.2.1) | Token table |  | E1 |
| On the wall (part wall:onwall, 3.1.5) | Media here |  | E1 |
| Sound on · Replay · the stand-ins (0.4) | Sound on · the stand-ins |  | E1 |
| Orientation · LOD · Zoom · Displacement (2.5) | In the world | The world's classes first, then Orientation · LOD · Zoom · Displacement as they were (the V9 study, option B). | V7f2 |
| Hinge · line widths (2.7) | Line widths | The hinge is gone: the Wall panel class's turn (2.5). | V7f2 |
| The world's classes (2.5) | General rules | 2.5 keeps only the container's general rules and a read-only list of its clients; each client's values moved to its own node (the developer, 06 dec). | V9L2 |

**Moved**

| What | From | To | Proposal |
|---|---|---|---|
| Panel glass | 1.2.1 | 1.2.2 | U-CL KIT-U1 (D4) |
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
| Style a visitor starts on | 1.2 | 1.2.1 | G |
| The app's closed choices (one row per knob) | 1.2 | 1.2.1 | G |
| Depth and motion (knobs → 1.2.1, durations → 1.2.2 Motion, tints → 1.2.2 Tints · Gradient, Under Reduce Motion → 1.2.5) | 1.2 | 1.2.1 · 1.2.2 · 1.2.5 | G |
| The theme's tokens (→ Colour roles) | 1.2 | 1.2.2 | G |
| Fonts | 1.2 | 1.2.3 | G |
| UI icons | 1.2 | 1.2.3 | G |
| Playful's doodles in UI icons | 1.2 | 1.2.3 | G |
| Components | 1.2 | 1.2.4 | G |
| The card-only parts | 1.2 | 1.2.4 | G |
| Components › Map | 1.2 | 1.2.4 | G |
| Free colours · the kit page background | 1.2 | 1.2.6 | G |
| Start | 1.3 | 1.3.2 | G |
| Onboarding | 1.3 | 1.3.2 | G |
| Settings and You (the group becomes the node) | 1.3 | 1.3.3 | G |
| Help and about | 1.3 | 1.3.3 | G |
| Downloads · Sound of the place (split in two rows) | 1.3 | 1.3.3 | G |
| Main AR screen (the group becomes the node) | 1.3 | 1.3.4 | G |
| Action bar › Fill · Labels · Shape | 1.2 | 1.3.4 | G |
| On tap (the group becomes the node) | 1.3 | 1.3.5 | G |
| Explore menu | 1.3 | 1.3.6 | G |
| Today's city | 1.3 | 1.3.6 | G |
| What next? (the group becomes the node) | 1.3 | 1.9.1 | G |
| Capture and share (the group becomes the node) | 1.3 | 1.9.2 | G |
| Album (the group becomes the node) | 1.3 | 1.9.3 | G |
| The site · Facing · Facing verified | 3.1.2 | 3.1.7 | G |
| The control points | 3.1.2 | 3.1.7 | G |
| The fit | 3.1.2 | 3.1.7 | G |
| Proposals | 3.1.2 | 3.1.7 | G |
| The sections · The old plans | 3.1.2 | 3.1.7 | G |
| You are here · The way to the places | 3.1.2 | 3.1.7 | G |
| All of Lisbon around you | 3.1.2 | 3.1.7 | G |
| The tour balloon's sizes | 1.2 | 7.2 | G |
| On tap (the node, its 20 rows; part tap:looks kept) | 1.3.5 | 2.7 | L2d |
| Markers by the visit's interest (mk:rank, D.wall.topicRank): a marker look of this wall | 2.6 | 2.4 | L2d |
| Select, Filter & Search, now Find (its rows; parts g:10, g:10s, g:10f, g:10m kept) | 2.6 | 1.3.7 | L2d |
| The story words (gt:stories): the Stories domain's words, out of the Guide's tour | 7.2 | 6.0 | L2d |
| The cues (part ap:uicues): the whole list, its one owner | 1.2.5 | 1.4 | L2d |
| Bright light from (D.app.brightLight.threshold): a policy number, out of the looks | 1.2.1 | 1.5 | L2d |
| Readiness and publishing (part tools:ready): tab 9 Publish, its report in 9.2, Before publishing in 9.4 | 0.9 | 9.2 | L2d |
| Before publishing | 0.9 | 9.4 | L2d |
| Tokens (the token table, DEV) | 1.2.2 | 1.2.1 | V7a |
| Theme a visitor starts on (was Style) | 1.2.1 | 1.1 | V7a |
| Mode a visitor starts on | 1.2.1 | 1.1 | V7a |
| Motion level | 1.2.1 | 1.2.9 | V7a |
| Surfaces | 1.2.3 | 1.2.10 | V7a |
| Filling an empty field | 0.2 | 0.10 | E1 |
| A pick in the phone's Settings | 0.2 | 0.10 | E1 |
| The other language under a word | 0.2 | 0.10 | E1 |
| Follow my edits | 0.4 | 0.10 | E1 |
| Show each row's demo | 0.6 | 0.10 | E1 |
| Start the app · A later launch | 0.4 | 1.3.2 | E1 |
| Haptics | 1.4 | 1.5 | V7e |
| Strength | 1.4 | 1.5 | V7e |
| Sounds | 1.4 | 1.5 | V7e |
| Volume | 1.4 | 1.5 | V7e |
| Line at most | 2.7 | 2.5 | V7f2 |
| Focus ring | 1.2.1 | 1.5 | V7d3 |
| Motion level | 1.2.9 | 1.5 | V7d3 |
| In the world (wall-panel) | 2.5 | 2.7 | V9L2 |
| In the world (azu-and-balloon) | 2.5 | 7.1 | V9L2 |
| In the world (marker) | 2.5 | 2.4 | V9L2 |
| In the world (label) | 2.5 | 2.3 | V9L2 |
| In the world › Its line (line) | 2.5 | 4.9 | V9L2 |
| In the world (patch) | 2.5 | 3.1.4 | V9L2 |
| Who gives way (read only) | 2.5 | 1.2.11 | WC-L1 |
| Readable (read only) | 2.5 | 1.2.11 | WC-L1 |
| Who uses it and what it changes | 2.5 | 1.2.11 | WC-L1 |
| Picture viewer · video player | 4.6 | 1.2.12 | MD-31 |
| The presentation | 5.2 | 1.2.12 | MD-31 |
| Picture viewer | 5.2 | 1.2.12 | MD-31 |
| The video player's options | 5.2 | 1.2.12 | MD-31 |
| Fonts | 1.2.3 | 1.2.1 | AT-270 |
| Text steps | 1.2.3 | 1.2.1 | AT-270 |
| Type roles | 1.2.3 | 1.2.1 | AT-270 |
| UI icons | 1.2.3 | 1.2.1 | AT-270 |
| UI icons › Animated | 1.2.3 | 1.2.1 | AT-270 |
| UI icons › To the screen and On the wall | 1.2.3 | 1.2.1 | AT-270 |
| Playful's doodles in UI icons | 1.2.3 | 1.2.1 | AT-270 |
| Shapes | 1.2.3 | 1.2.1 | AT-270 |
| Playful frames | 1.2.3 | 1.2.1 | AT-270 |
| Type roles › Highlight | 1.2.4 | 1.2.1 | AT-270 |
| Tab glass | 1.2.1 | 1.2.1 | AT-270 |
| Glass material | 1.2.1 | 1.2.2 | AT-270 |
| The seven roles | 1.2.1 | 1.2.4 | AT-270 |
| Group colour, About | 1.2.14 | 1.2.1 | AT-270 |
| Group colour, Stories | 1.2.14 | 1.2.1 | AT-270 |
| Group colour, Media | 1.2.14 | 1.2.1 | AT-270 |
| Group colour, Games | 1.2.14 | 1.2.1 | AT-270 |
| Group colour, Visit | 1.2.14 | 1.2.1 | AT-270 |
| Bright light | 1.2.1 | 1.2.2 | AT-270 |
| Shadows | 1.2.1 | 1.2.2 | AT-270 |
| Glass opacity | 1.2.1 | 1.2.2 | AT-270 |
| Sheet glass | 1.2.1 | 1.2.2 | AT-270 |
| Stacked sheet glass | 1.2.1 | 1.2.2 | AT-270 |
| Media glass | 1.2.1 | 1.2.2 | AT-270 |
| Stage glass | 1.2.1 | 1.2.2 | AT-270 |
| Panels | 1.2.7 | 1.2.2 | AT-270 |
| Each panel's picks | 1.2.7 | 1.2.2 | AT-270 |
| Panel · States | 1.2.7 | 1.2.2 | AT-270 |
| Panel · Top row inset | 1.2.7 | 1.2.5 | AT-270 |
| Materials | 1.2.10 | 1.2.2 | AT-270 |
| Surfaces | 1.2.10 | 1.2.2 | AT-270 |
| + New material | 1.2.10 | 1.2.2 | AT-270 |
| Volume | 1.2.10 | 1.2.2 | AT-270 |
| Cloud | 1.2.10 | 1.2.2 | AT-270 |
| Cloud from | 1.2.10 | 1.2.2 | AT-270 |
| Cloud to | 1.2.10 | 1.2.2 | AT-270 |
| Cloud drift | 1.2.10 | 1.2.2 | AT-270 |
| Control edges | 1.2.1 | 1.2.3 | AT-270 |
| Balloon › Outline | 1.2.10 | 1.2.3 | AT-270 |
| Balloon › Line normal | 1.2.10 | 1.2.3 | AT-270 |
| Balloon › Line bold | 1.2.10 | 1.2.3 | AT-270 |
| Aurora | 1.2.10 | 1.2.5 | AT-270 |
| Live light | 1.2.10 | 1.2.5 | AT-270 |
| Balloon › Volume | 1.2.10 | 1.2.5 | AT-270 |
| Balloon › Category dot on names | 1.2.10 | 1.2.5 | AT-270 |
| Balloon › Tape on the card | 1.2.10 | 1.2.5 | AT-270 |
| Balloon › Sign post on a place | 1.2.10 | 1.2.5 | AT-270 |
| Components | 1.2.4 | 1.2.5 | AT-270 |
| Navigation bar | 1.2.4 | 1.2.5 | AT-270 |
| Pointer | 1.2.4 | 1.2.5 | AT-270 |
| Card | 1.2.4 | 1.2.5 | AT-270 |
| Buttons › Selected › Form | 1.2.4 | 1.2.4 | AT-270 |
| Chevron | 1.2.4 | 1.2.4 | AT-270 |
| Point marker | 1.2.4 | 1.2.4 | AT-270 |
| Kinds | 1.2.4 | 1.2.5 | AT-270 |
| Material | 1.2.4 | 1.2.5 | AT-270 |
| Label type | 1.2.4 | 1.2.5 | AT-270 |
| Configured | 1.2.4 | 1.2.5 | AT-270 |
| Effects | 1.2.4 | 1.2.7 | AT-270 |
| Text field and search box › Lines | 1.2.4 | 1.2.4 | AT-270 |
| Text field and search box › Field button | 1.2.4 | 1.2.4 | AT-270 |
| Text field and search box | 1.2.4 | 1.2.4 | AT-270 |
| Segmented › Size | 1.2.4 | 1.2.4 | AT-270 |
| Timeline | 1.2.4 | 1.2.5 | AT-270 |
| Mini player | 1.2.4 | 1.2.5 | AT-270 |
| Bars and rows | 1.2.15 | 1.2.5 | AT-270 |
| Messages and Guide | 1.2.16 | 1.2.5 | AT-270 |
| Formats · the tablet layout | 1.2.1 | 1.2.6 | AT-270 |
| Panel bar | 1.2.4 | 1.2.6 | AT-270 |
| The path (read only) | 1.2.4 | 1.2.6 | AT-270 |
| Item bar | 1.2.4 | 1.2.6 | AT-270 |
| States › Empty | 1.2.4 | 1.2.6 | AT-270 |
| Countdown pill | 1.2.4 | 1.2.6 | AT-270 |
| Sheet › Free height | 1.2.4 | 1.2.6 | AT-270 |
| The card-only parts | 1.2.4 | 1.2.6 | AT-270 |
| Map | 1.2.4 | 1.2.6 | AT-270 |
| Effect per role | 1.2.9 | 1.2.7 | AT-270 |
| Avatar button | 1.2.4 | 1.2.7 | AT-270 |
| Show frame | 1.2.4 | 1.2.7 | AT-270 |
| Demo hand | 1.2.4 | 1.2.7 | AT-270 |
| Effect defaults | 1.2.9 | 1.2.7 | AT-270 |
| Voice recorder | 1.2.4 | 1.2.9 | AT-270 |
| Read-along | 1.2.4 | 1.2.9 | AT-270 |
| Elements (fonts, type, icons, shapes) | 1.2.3 | 1.2.1 | AT-270 |
| Panels | 1.2.7 | 1.2.2 | AT-270 |
| Materials | 1.2.10 | 1.2.2 | AT-270 |
| Lines and light → Level 2 · Lines and light | 1.2.13 | 1.2.3 | AT-270 |
| Elements → Level 3 · Elements | 1.2.14 | 1.2.4 | AT-270 |
| Components → Level 4 · Components | 1.2.4 | 1.2.5 | AT-270 |
| Page templates → Level 5 · Pages and templates | 1.2.8 | 1.2.6 | AT-270 |
| Effects → Effects and motion | 1.2.5 | 1.2.7 | AT-270 |
| In the world → In the world | 1.2.11 | 1.2.8 | AT-270 |
| Media kit → Media kit | 1.2.12 | 1.2.9 | AT-270 |
| Lab tools → Lab tools | 1.2.6 | 1.2.10 | AT-270 |
| Search bar | 1.2.4 | 1.2.5 | KIT-FIX |
| UI icons | 1.2.1 | 1.2.4 | U-ICONS-1 |

### 4.9.1 · Lab keys with no row yet

Keys the Lab's code defines that no row names yet, each with the Lab round that gives it its row.

| Keys | Its round |
|---|---|
| `D.app.main.noAR` | L3 |
| `P.guide.*` | L5 |
| `D.guide.teOn, D.guide.teStart, D.guide.svForget, D.guide.onScroll` | L5 |
| `D.blocks.family, D.blocks.replay` | L12 |
| `D.poi.galleryImgs, D.poi.previewRows` | L12 |
| `D.wall.pois[].world.parts` | L3 |
| `D.wall.geo.warp, D.wall.geo.terrain, D.wall.geo.shore` | L9 |
| `D.app.capture.rows.*` | L11 |
| `D.app.feedback.sus, D.app.feedback.ueqs` | L13 |

### 4.10 · The Lab's TODO lines, retagged

Each TODO line of the Lab's `tree.js` with the round it named (rounds that will not run) and what it is now: a row of this tree, with its status and block, or a retired entry (4.9).

| Lab node | The Lab's TODO | Its round | Now |
|---|---|---|---|
| 1.1 | What an audience changes (V8): its own values across the wall | P3.5b | retired: What an audience changes (V8) · What a theme changes (V9) · What a visit length changes (V11) |
| 1.1 | What a visit length changes (V11) | P3.5b | retired: What an audience changes (V8) · What a theme changes (V9) · What a visit length changes (V11) |
| 1.1 | Interests: the emphasis rule (glow and ★ on markers, first among pointers) | P4 | retired: Interests: the emphasis rule |
| 1.2 | What a theme changes (V9): Premium's or Playful's own values across the wall | P3.5b | retired: What an audience changes (V8) · What a theme changes (V9) · What a visit length changes (V11) |
| 1.2 | Playful's doodles in UI icons (W's kids kit) | P4 | 1.2.4 › Playful's doodles in UI icons (later · M15) |
| 1.2 | The action bar's look | P4 | 1.3.4 › Action bar › Fill · Labels · Shape (decided) |
| 1.3 | Main AR screen: the Mini player's place | P6 | 1.3.4 › Mini position (decided) |
| 1.3 | Explore menu: Games and Moments, the order by audience, Longest tour | after P6 | app.screens.explore-menu.games-the-order-by-audience |
| 1.3 | Album: the Collection games (6.2) | after P6 | retired: Collections (6.2), Album: the Collection games (1.3), a Collection's reward (6.0) |
| 1.3 | Settings and You: Downloads, Detail level, Sound of the place, hand gestures | after P6 | 1.3.3 › Downloads (decided) |
| 1.4 | UI sounds, the look assets | P4 | 1.4 › UI sounds (decided) |
| 1.4 | Feedback events: a named event, its haptic and sound | P4 | app.sound-and-haptics.cues |
| 1.4 | The audio mix: the voice ducks music and the sound of the place | P4 | 1.4 › The audio mix (decided) |
| 1.5 | Device tier, battery saver, the budget rules | Unity | app.policy.device-tier-battery-saver-the-budget-rules |
| 1.5 | The second reviewer | after the merge | 1.5 › The second reviewer (later · M14) |
| 1.5 | The pack tier budgets and the Wi-Fi rule | after the merge | app.policy.the-pack-tier-budgets-and-the-wi-fi-rule |
| 1.5 | Hand tracking used | P5 | retired: Settings: Detail level · hand gestures; Policy: Hand tracking used |
| 1.5 | Social switches and moderation | after the merge | 1.5 › Social switches and moderation (later · M14) |
| 1.6 | App-level Media here: uses that play on every wall | P4.0 | 1.6 › App-level Media here (later · M14) |
| 1.6 | App media: the media several walls share | after the merge | 1.6 › App media (later · M14) |
| 1.6 | Cross-wall routes, a read-only list | P4 | 1.6 › Cross-wall routes (later · M14) |
| 2.1 | Each category's keywords | P4 | 2.1 › Each category's keywords (decided) |
| 2.1 | Each category's interest label | P4 | retired: Each category's interest label |
| 2.2 | Shown at rest: a level's POIs before a tap, by visit length | P4 | retired: Shown at rest (2.2) · Story length (4.3) · Deep dive row (4.6) · Longest tour (1.3) |
| 2.3 | The tag looks, one family: label, chip, card, immersive, panel | P4 | global.labels-and-tags.the-tag-looks |
| 2.4 | A region look's media fill: fit, opacity, plays | P5 | 2.4 › A region look's media fill (later · M3) |
| 2.4 | The wall's default label and tag picks | P4 | 2.4 › The wall's default label pick (decided) |
| 2.4 | Symbols: the wall's set and the outline ring sprites | P4 | 2.4 › Symbols (Unity-only · M3b) |
| 1.3.7 | Voice indicator | P4 | 1.3.7 › Voice indicator (later · M10) |
| 1.3.7 | Minimap: size, projection, bounds | P4 | 1.3.7 › Minimap: size, projection, bounds (later · M10) |
| 2.7 | The simulated alignment error | P4 | retired: 2.7 Test |
| 2.7 | Notes on the Style and Precision views | P4 | retired: 2.7 Test |
| 3.1 | Name and config | P4 | 3.1.1 › Name and config (decided) |
| 3.1 | Tracking: map, reference photo, QR code, fine-lock photos | Unity | 3.1.2 › The Immersal map, reference photo, QR code, fine-lock photos (Unity-only · M3) |
| 3.1 | The measured alignment error and field-test results | Unity | 3.1.2 › The measured alignment error and field-test results (Unity-only · M3) |
| 3.1 | Quieter overrides (quiet hours) | Unity | 3.1.1 › Quiet hours (decided) |
| 3.1 | Rights and permissions | after the merge | 3.1.1 › Rights and permissions (later · M14) |
| 3.1 | Sources: the wall's bibliography | after the merge | 3.1.1 › Sources (later · M14) |
| 3.1 | Start from a kit | after P6 | 3.1.1 › Start from a kit (later · M14) |
| 3.2 | Other shapes: a line or a point; drawn with handles on the wall | P10.6 | 3.2 › Other shapes (decided) |
| 3.2 | Its Media | after the merge | 3.2 › Its Media · On the wall (later · M14) |
| 3.2 | On the wall: its Media here | P4.0 | 3.2 › Its Media · On the wall (later · M14) |
| 3.3.1 | Name and summary, in every language | P4 | 3.3.1 › Name and summary (decided) |
| 3.3.1 | Level | P4 | 3.3.1 › What it is (decided) |
| 3.3.1 | Readiness: Ready or Coming soon | P4 | 3.3.1 › Readiness (later · M3) |
| 3.3.1 | Condition | P4 | 3.3.1 › What it is (decided) |
| 3.3.1 | Takes part in search, the minimap and pointers | P4 | 3.3.1 › Takes part (decided) |
| 3.3.2 | Position and facing | P4 | 3.3.2 › Position and facing (Unity-only · M3) |
| 3.3.2 | The Verified lock | P4 | 3.3.2 › The Verified lock (Unity-only · M3) |
| 3.3.2 | Region shapes and knots | P4 | 3.3.2 › Region shapes and knots (decided) |
| 3.3.3 | Label look | P4 | 3.3.3 › Label look (later · M3) |
| 3.3.3 | Badge category and custom symbol | P4 | 3.3.3 › Badge category and custom symbol (Unity-only · M3) |
| 3.3.4 | Map and directions | P6 | retired: 3.3.4 Map and directions |
| 3.3.4 | Add · Move up | after the merge | 3.3.4 › Add · Move up (later · M14) |
| 3.3.5 | A Media here's placement and links | P4 | 3.3.5 › Each use (decided) |
| 3.3.6 | Automatic or By hand | P4 | retired: 3.3.6 Buttons on tap |
| 3.3.6 | Shown or hidden on this POI | P4 | retired: 3.3.6 Buttons on tap |
| 3.3.6 | Each button cell's look | P4 | retired: 3.3.6 Buttons on tap |
| 3.3.7 | Media here cells and their links | P4.0 | retired: media-preview |
| 3.3.7 | The Sources block | P6 | 3.3.6 › The Sources block (later · M12) |
| 3.3.7 | A Knowledge Check's picks from the question banks | P6 | 3.3.6 › A Knowledge Check's picks (later · M12) |
| 3.3.8 | The tour's end's own questions for this place | P4 | 3.3.7 › The tour's end's own questions (later · M5) |
| 4.1 | Sound: the named sound for each card event | P4 | 4.1 › Sound (decided) |
| 4.3 | Place in AR's default distance and height | P5 | 4.3 › Place in AR's default distance and height (later · M12) |
| 4.4 | Ornaments: Stickers, Base or Off, by theme and audience | P3.5b | retired: Ornaments by audience |
| 4.5 | Block templates | P6 | 4.5 › Block templates (Unity-only · M1) |
| 4.5 | Page templates for experience pages | P4 | 4.5 › Page templates (later · M12) |
| 4.6 | Deep dive row, shown by visit length | P6 | retired: Shown at rest (2.2) · Story length (4.3) · Deep dive row (4.6) · Longest tour (1.3) |
| 5.1 | Group by home; chips: type, review, Unused, AI-made, licence; search | after the merge | 5.1 › Group by home · chips · search (later · M14) |
| 5.1 | Bulk review and licence | after the merge | 5.1 › Bulk review and licence (later · M14) |
| 5.2 | The video player's options | P6 | 5.2 › The video player's options (later · M6) |
| 5.2 | The wall reveal's looks | P4 | 5.2 › The wall reveal's looks · the sound of the place's look (later · M3) |
| 5.2 | The sound of the place's look | P4 | 5.2 › The wall reveal's looks · the sound of the place's look (later · M3) |
| 5.2 | Each media kind's default look pick, by theme and audience | P5.1 | 5.2 › Each media kind's default look pick (later · M3) |
| 5.3 | The framework's stock media, read only | after the merge | 5.3 › The framework's stock media (Unity-only · M2) |
| 5.4 | The framework's kits, read only | after P6 | 5.4 › The framework's kits (later · M14) |
| 5.4 | The wall's own kits | after P6 | 5.4 › The wall's own kits (later · M14) |
| 5.5 | What is offered before the visit | after the merge | 5.5 › What is offered before the visit (decided) |
| 5.6 | The label rules' rows (the rule is fixed today: a reconstruction's label, the AI mark) | after the merge | 5.6 › The label rules (later · M14) |
| 5.6 | The partners: name, logo, reuse terms | after the merge | 5.6 › The partners (later · M14) |
| 5.6 | The credits page's contents | after the merge | 5.6 › The credits page's contents (later · M14) |
| 5.7 | The assistant's jobs and guardrails | after the merge | 5.7 › The assistant's jobs and guardrails (later · M14) |
| 6.1 | Written routes from scratch (Add a route, its stops picked) | 80 → 100 % | 6.1 › Written routes from scratch (later · M10) |
| 6.1 | Its stops' own lines and a page of blocks | P10.9 | 6.1 › Its stops' own lines and a page of blocks (later · M10) |
| 6.1 | Its Media | after the merge | 6.1 › Its Media (later · M14) |
| 6.1 | Routes that cross walls | after P10 | 6.1 › Routes that cross walls (later · M14) |
| 6.2 | Expert's quest, “The merchant's lost letter” (optional) | 80 → 100 % | 6.2 › Expert's quest (later · M7) |
| 6.2 | Written hunts beside the automatic one; places as finds | 80 → 100 % | 6.2 › Written hunts (later · M7) |
| 6.2 | Collections: Playful's tile album as a game, its reward and sticker | P10.7 | retired: Collections (6.2), Album: the Collection games (1.3), a Collection's reward (6.0) |
| 6.2 | Each game's page and icon | P10.9 | 6.2 › Each game's page and icon (later · M7) |
| 6.2 | Its Media | after the merge | 6.2 › Its Media (later · M14) |
| 6.3 | How one starts: a date (E9) | 80 → 100 % | 6.3 › How one starts: a date (later · M6) |
| 6.3 | Shared: several phones (E8) | P10.12 | 1.8 › A moment shared by several phones (later · M8) |
| 6.4 | A panel's caption: Fun's speech bubbles, Expert's dates | 80 → 100 % | 6.4 › A panel's caption (later · M6) |
| 7.0 | Music tracks and voice recordings here (their records are Library › 5.1's today) | after the merge | 7.0 › Music tracks and voice recordings (later · M14) |
| 7.0 | Add | after the merge | 7.0 › Add (later · M14) |
| 7.1 | Seasonal looks and when they apply | P4 | 7.1.1 › Seasonal looks (later · M5) |
| 7.1 | Its portrait in the action bar and the Mascot peek | P4 | 7.1.1 › Its portrait in the action bar · the Mascot peek (later · M5) |
| 7.4 | The coach mark | P4 | 7.4 › The coach mark (later · M5) |
| 8.1 | Ready for visitors: alt text and captions, N of M | after the merge | 8.1 › Ready for visitors: alt text and captions (decided) |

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
