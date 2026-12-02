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

<!-- BEGIN GENERATED: render_index.py from PoiEditor/EditorIndex.json. Do not edit by hand. -->

## 4 · The tree

Generated from `PoiEditor/EditorIndex.json` (index version 1, 2026-12-01): 9 tabs, 92 nodes, 590 rows (493 decided, 29 Unity-only, 68 later; 16 item lists). Nodes shown: 21 built, 62 planned, 6 later, 3 LAB.
Status: **decided** = settled in the Lab (data shape, rows, flow, look, Unity path): build it as written; **Unity-only** = Unity holds it already or builds it its own way (no Lab design: drawn locked or absent in the Lab); **later** = Unity backlog: not designed in the Lab; its block says when. A row's **Part** is the id of the hand-written part that draws it (§5.8).
Shown: **built** = its drawer is registered in Unity (built (part): some of its parts are); **planned** = decided, waits for its milestone; **later** = designed in the Lab round before its milestone; **LAB** = only the Lab draws it. The Editor dims every part without a registered drawer and shows its milestone as a chip; EditorPartRegistry fails a part whose block is in BuiltBlocks without a drawer.
Block: the Unity milestone that builds it (_6.0 plan §4): M1 … M15 (M2.0 = M2's step 0, the design system); LAB = never built; none = no Unity part. A node or tab over several milestones lists them ("M1 · M12"); its parts and rows carry their own.

### 4.0 · The tree at a glance

- **0 · Editor tools**: 0.1 Editing (M1, built) · 0.2 The scope bar (M2, planned) · 0.3 Profile differences (M14, later) · 0.4 Preview (M2, planned) · 0.5 The Scene view (M1, built) · 0.6 Editor navigation (M1, built) · 0.7 Unity's developer chrome (M1, built) · 0.8 The assistant's panel (M14, later) · 0.9 Readiness and publishing (M3 · M14, planned)
- **1 · App**: 1.1 Profiles (M2, planned) · 1.2 Design system (M2.0, planned) [1.2.1 Looks (M2.0, planned) · 1.2.2 Tokens (M2.0, planned) · 1.2.3 Primitives (M2.0, planned) · 1.2.4 Components (M2.0, planned) · 1.2.5 Motion and cues (M2.0, planned) · 1.2.6 Lab tools (none, LAB)] · 1.3 Screens (M2.0, planned) [1.3.1 Actions (M2.0, built) · 1.3.2 Start and first run (M2.0, planned) · 1.3.3 Settings and You (M2.0 · M2, planned) · 1.3.4 Main AR screen (M2, planned) · 1.3.5 On tap (M3, planned) · 1.3.6 Explore and Today's city (M2 · M9, planned)] · 1.4 Sound and haptics (M2, planned) · 1.5 Policy (M2, planned) · 1.6 On every wall (M14, later) · 1.7 Feedback (M2 · M13, planned) · 1.8 Together (M8, planned) · 1.9 After the visit (M11, planned) [1.9.1 What next? (M11, planned) · 1.9.2 Capture and share (M11, planned) · 1.9.3 Album (M11, planned)]
- **2 · Marker Config**: 2.1 Categories (M3, built) · 2.2 Hierarchy Levels (M3, built) · 2.3 Labels and tags (M3, built (part)) · 2.4 Markers (M3, built (part)) · 2.5 Orientation · LOD · Zoom · Displacement (M3, built) · 2.6 Select, Filter & Search (M10, built (part))
- **3 · Places**: 3.1 The wall (M3, planned) [3.1.1 Identity and theme (M3, planned) · 3.1.2 Tracking (M3, planned) · 3.1.3 Standing (M3, planned) · 3.1.4 The wall's time (M4, built (part)) · 3.1.5 On the wall (M3, planned) · 3.1.6 Questions (M7, planned) · 3.1.7 Georeference (M9, planned)] · 3.2 A zone (M3, planned) · 3.3 A POI (M3, built (part)) [3.3.1 Identity (M3, planned) · 3.3.2 Position and shape (M3, planned) · 3.3.3 Marker look (M3, planned) · 3.3.4 Media (M3, planned) · 3.3.5 On the wall (M3, planned) · 3.3.6 Card (M3 · M6 · M12, planned) · 3.3.7 Guide script (M5, planned)]
- **4 · Detail Card**: 4.1 Card (M1 · M12, built) · 4.2 Sections (M1 · M12, built) · 4.3 Blocks (M1 · M12, built) · 4.4 Motion and card effects (M12, planned) · 4.5 Templates (M1 · M12, built (part)) · 4.6 Card Controls (M1 · M2.0 · M12, built) · 4.7 See it as (M12, planned) · 4.8 Test (none, LAB)
- **5 · Library**: 5.1 All media (M2, planned) · 5.2 Media looks (M2, planned) · 5.3 Framework stock (M2, built) · 5.4 Wall Kits (M14, later) · 5.5 Packs (M2, planned) · 5.6 Labels, credits and partners (M14, later) · 5.7 Authoring (M14, planned)
- **6 · Experiences**: 6.0 Shared rules (M6 · M7 · M10, planned) · 6.1 Routes (M10, planned) · 6.2 Games (M7, planned) · 6.3 Moments (M6, planned) · 6.4 Stories (M6, planned)
- **7 · Guide**: 7.0 Media (M14, later) · 7.1 The mascot (M5, planned) [7.1.1 Who and look (M5, planned) · 7.1.2 Voice and guide (M5, planned) · 7.1.3 Speech on screen and captions (M5, planned) · 7.1.4 Manner and moments (M5, planned) · 7.1.5 Gestures (M5, planned) · 7.1.6 Asking the visitor (M5, planned)] · 7.2 The tour (M5, planned) · 7.3 Games on the tour (M7, planned) · 7.4 The mascot speaks up (M5, planned) · 7.5 Ask the mascot (M5 · M15, planned) · 7.6 Test (none, LAB)
- **8 · Languages & Terms**: 8.1 Languages (M2, planned) · 8.2 Terms (M2, built) · 8.3 Texts check (M2, built)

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

**Block:** M1 · **Shown:** built

> Outside the tabs: Undo and Redo, the wall picker and Save, the scope bar, the preview, the Scene view and the outline's own tools.

A tab gets a Test node only when it has a whole-tab tool (Detail Card 4.8, Guide 7.6). Unity's per-section Test sub-foldouts stay at the end of each section (DEV).

#### 0.1 · Editing [R]

*Undo and Redo, the wall picker, Save*

How an edit is kept and undone, and which wall is open.

- **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M1 · **Shown:** built
- **Data:** `ui`, `history`
- **Parts, in order:** `tools:editing` Editing (Lab: `editor/shell.js`)
- **Unity:** POIEditorToolWindow toolbar; DrawConfigMutationScope (JSON-snapshot ConfigHistory, live push to Play Mode)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Undo / Redo | decided | `history` | `tools:editing` | One Undo step per field edit, its label naming the field and the scope bar's options ("Card edge → Doodle (Playful · Light)"). Undo is the only way back: there is no ↺ per field. |
| The wall picker | decided | `ui` | `tools:editing` | A dropdown in the toolbar beside Undo and Redo: which wall the Editor and the preview open, the open one named. With unsaved edits it asks first (Save and switch · Switch without saving · Cancel). *Note: Built in the Lab (L2: editor/shell.js edWallBar, the Lab's walls). Unity: the toolbar's picker over the Apps/<Wall>/Data folders (FrameworkPaths); the question an EditorDecision; replaces DefaultConfigPath.* |
| Save | Unity-only · M1 |  | `tools:editing` | Save writes each changed document; the build bakes the runtime copy. |

#### 0.2 · The scope bar [R]

*the editing scope for every tab: the options an edit lands in, and what the phone previews*

Five dimensions, fixed, in this order; every Editor edit lands in the cell of the bar's options (§1.4). The bar is Editor state, never saved with the wall; it opens on the visitor's defaults.

- **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M2 · **Shown:** planned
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

- **Owner:** The Editor (POI Editor) · **Status:** later · **Block:** M14 · **Shown:** later
- **Parts, in order:** `tools:diff` Profile differences (new; later)
- **Unity:** PoiEditor/Editor/ProfileDiff
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** It replaces the old views V8 What an audience changes, V9 What a theme changes, V10 Profile differences and V11 What a visit length changes (editor.md §8 #10).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Differences by option [V] | later · M14 |  | `tools:diff` | Every field whose cells differ, grouped by home, filtered by Style, Mode, Language, Audience or Depth; Go to opens the row on those options. |

#### 0.4 · Preview [R]

*the phone's simulated settings: Also in Unity (a toolbar strip) and Lab only*

One strip at the top of the Editor, folded by default (its state remembered): Also in Unity (each control names Unity's equivalent) and a Lab-only sub-fold.

- **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M2 · **Shown:** planned
- **Data:** `LAB.phone`, `LAB`
- **Parts, in order:** `tools:preview` Preview · Also in Unity (Lab: `phone/preview-bar.js`; M2) · `tools:preview-lab` Preview · Lab only (Lab: `phone/preview-bar.js`; LAB)
- **Unity:** PreviewStrip: an EditorWindow toolbar strip in PoiEditor (First run, Network, Reduce Motion, Clock, No AR, Wall, Follow my edits); DevTools simulate the phone in Play Mode
- **Test:** its Test sub-foldout (DomainTest); the Lab's controls by real clicks
- **Note (for the developer):** The developer's addendum to round L2 (2026-12-01): it left the phone's panel for the Editor's top. Unity: an EditorWindow toolbar strip (First run, Network, Reduce Motion, Clock, No AR, Wall, Follow my edits); the Device Simulator and the Localization package's Game-view locale menu are Unity's own.

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Follow my edits | decided | `LAB` | `tools:preview` | The phone shows the part being edited. Unity: the POI Editor's live push and its focus. |
| Start the app · A later launch | decided | `LAB` | `tools:preview` | Start the app (a first run: the visitor reset) and Open again (a later launch). Unity: Play mode with a First run toggle (the visitor reset). |
| Device · Camera | decided | `LAB` | `tools:preview` | The device (phone or tablet, turned) and AR / No AR, Camera / No camera. Unity: the Device Simulator (native); No AR and No camera: our simulation, AR Foundation's XR Simulation in the Editor. |
| Wall | decided | `LAB` | `tools:preview` | Which wall the phone stands at (the Lab's walls). Unity: the demo-wall pick and an XR Simulation environment. |
| Long wall · Real length **LAB** | decided |  | `tools:preview-lab` | The long wall (six copies of the picture, 12 places) and the wall at its real length. |
| Today is · The hour | decided | `LAB` | `tools:preview` | The hour the phone takes as now, and +2 min on a route's clock. Unity: our clock override. |
| The phone and network stand-ins | decided | `LAB` | `tools:preview` | The network: normal, mobile data, slow, offline. Unity: our simulated network. |
| Add a phone · Add the big screen **LAB** | decided | `LAB` | `tools:preview-lab` | Several phones in one page: a second phone and the museum's big screen (a follower with no camera). |
| Crowd in front **LAB** | decided | `LAB` | `tools:preview-lab` | Developer-only: the next stop blocked. |
| The moves' help (read only) **LAB** | decided | `LAB` | `tools:preview-lab` | "?": drag pans, wheel or pinch zooms, Alt+drag turns, Shift+wheel tilts, arrows pan, Ctrl+arrows turn. |
| The phone's language and Reduce Motion (read only) | decided | `LAB` | `tools:preview` | The phone's own language and Reduce Motion (this computer's, Off, On). Unity: the Localization package's Game-view locale menu; Reduce Motion: our simulated setting. |
| Phone · Scene · the poses **LAB** | decided |  | `tools:preview-lab` | Phone or Scene (the wall without the app's chrome), and the poses: Front, Side, Phone up, Phone down. Unity has the Scene and Game views, and XR Simulation moves the camera. |
| Sound on · Replay · the stand-ins **LAB** | decided |  | `tools:preview-lab` | The phone's sound at 0, the motion replayed from the top, and the keyboard's and the microphone's stand-ins on the phone. |

#### 0.5 · The Scene view [R]

*where shapes, anchors, corners and offsets are drawn*

Every value it writes belongs to Places or Marker Config; the Scene view only draws handles for them.

- **Owner:** The Editor (POI Editor) · **Status:** Unity-only · **Block:** M1 · **Shown:** built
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

- **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M1 · **Shown:** built
- **Data:** `ui`
- **Parts, in order:** `tools:nav` Editor navigation (Lab: `editor/plan.js`)
- **Unity:** the tree-driven outline (§5.8): one renderer, the parts registered by id
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The outline | decided | `ui` | `tools:nav` | Each tab's first line, its nodes in this index's order, counts ("12 POIs", "7 parts"), planned nodes and their later rows. |
| The accordion bar | decided | `ui` | `tools:nav` | Collapse all · One open at a time. |
| Open to level · Find | decided | `ui` | `tools:nav` | Find a row by its name; a match opens its path. |
| Only the visible rows draw (read only) | decided |  | `tools:nav` | The Places outline draws only the rows on screen: at most 16 ms per repaint at 300 places with one POI open. |
| Show each row's demo | decided | `LAB.rowDemo` | `tools:nav` | A ▶ beside a row plays its demo on the phone. Unity: each section's Test sub-foldout and its demo hook. |
| Each tab's json box (read only) **DEV** | decided |  | `tools:nav` | Read only: what the tab stores. |
| The file:// notice (read only) **LAB** | decided | `LAB` | `tools:nav` | The Lab page opened from disk. |

#### 0.7 · Unity's developer chrome [R] DEV

*project-wide machinery that never ships to visitors*

What these import or build belongs to its home (captions to their record, fonts to 1.2, the theme's USS to 1.2).

- **Owner:** The Editor (POI Editor) · **Status:** Unity-only · **Block:** M1 · **Shown:** built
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

- **Owner:** The Editor (POI Editor) · **Status:** later · **Block:** M14 · **Shown:** later
- **Parts, in order:** `tools:assistant` The assistant's panel (new; later; LAB)
- **Unity:** PoiEditor/Editor/Assistant
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The assistant's panel **LAB** | later · M14 |  | `tools:assistant` | The panel where the assistant works. |

#### 0.9 · Readiness and publishing [V]

*what the wall still lacks before visitors see it: warnings only*

Per section: places with a card, a guide script, alt text and credits, and the content counts. It warns; it never blocks a build, a test or Play.

- **Owner:** The Editor (POI Editor) · **Status:** decided · **Block:** M3 · M14 · **Shown:** planned
- **Parts, in order:** `tools:ready` Readiness and publishing (new)
- **Unity:** PoiEditor/Editor/Readiness
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The readiness report [V] | decided |  | `tools:ready` | Per section: places with a card, a guide script, alt text, credits; the content counts. Warns only. |
| Before publishing [V] | later · M14 |  | `tools:ready` | Missing credits, rights and licences listed. Warns; never blocks the build, tests or Play. |

### Tab 1 · App

**Block:** M2.0 · **Shown:** planned

> The app around every wall: profiles, the design system, the screens, sound, policy, feedback and phones together. A wall's own values are in Places › The wall.

The theme Unity holds (Theme.default) and the profiles a visitor picks: every screen, the card and the guide read them.

#### 1.1 · Profiles [D]

*the audiences and the depths a visitor picks, each defined once, and the visitor's defaults*

Definition rows, never scoped by the bar ("Defines every audience"). What an audience or a depth changes elsewhere is that field's own cells, at its home (§1.4).

- **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** planned
- **Data:** `D.app.audiences`, `D.app.times`, `D.app.depth`, `D.app.defaultAudience`, `D.app.defaultLength`
- **Parts, in order:** `ap:prof` Profiles · `ap:defaults` The visitor's defaults · `s8look` Audience · `ap:time` Depth
- **Unity:** AudienceSettings, TimeSettings (ScopeDimensions' owners), each option's Traits record; config.json app settings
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
| › Audience traits | decided | `D.app.audiences.*.traits` | `s8look` | Each audience's traits, content only: Play first, Time in plain words, Distances (metres · steps), Rewards (a score · stamps). Behaviour reads a trait (audTrait), never the audience's name, so a third audience needs no code. |
| **Depth** | decided | `D.app.depth` | `ap:time` | Quick · Normal · Deep (PT Rápida · Normal · Aprofundada): how much of each place is told. *Note: The Lab's data key for Normal is `classic`; Unity's enum is Normal (P16).* |
| › Shown as | decided | `D.app.times` | `ap:time` | Each depth's visitor name, every language. |
| › Tells (read only) | decided |  | `ap:time` | Passive: Quick tells importance 1-3, Normal 1-6, Deep all (the importance tags, §1.4). |
| › Places | decided | `D.app.depth` | `ap:time` | A hierarchy rank per level: which places show at each depth. |
| › Prepared beyond | decided | `D.app.depth` | `ap:time` | +1 level and +2 importances by default: prepared places show as quieter markers with no name; each further tap on the card's More opens as many importances more. |
| › Traits | decided | `D.app.times.*.traits` |  | Each Depth level's traits, content only: Asides (a story's callback and its end's question: Quick tells none) and A wall scene plays on (the whole wall · its place's region: Quick's). Behaviour reads a trait (depthTrait), never the level's name. |

#### 1.2 · Design system [D]

*looks, tokens, primitives, components and motion: the theme every screen, the card and the guide draw with*

The app's default for every closed choice is here; a wall's own pick is 3.1.1 › Theme, one cell at a time. The closed choices are design cells (Style · Mode); an empty cell shows the style's own value.

- **Owner:** Services · **Status:** decided · **Block:** M2.0 · **Shown:** planned
- **Data:** `D.theme`, `D.app.theme`, `D.app.motion`
- **Unity:** ThemeAsset, Theme.default.uss, CardTokens.uss, Runtime/UI/Components, FontKeyLibrary
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** a part used on one screen (→ 1.3); card-only parts (→ 4.3, 4.6); the guide's own UI (→ 7.1, 7.2); finding parts (→ 2.6); media looks (→ 5.2); marker symbols (→ 2.4); a wall's own theme pick (→ 3.1.1 Theme)

##### 1.2.1 · Looks [D]

*the styles, the start a visitor gets and one row per closed choice (knob)*

Every knob is a design cell (Style · Mode); a wall's own pick is 3.1.1 › Theme, one cell at a time.

- **Owner:** Services · **Status:** decided · **Block:** M2.0 · **Shown:** planned
- **Parts, in order:** `ap:look` Looks (Lab: `ap:look`, `ap:depth`)
- **Unity:** ThemeAsset (styles, knobs, options); ThemeController sets the root classes
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Styles (list) | decided | `D.theme.knobs` | `ap:look` | Premium · Playful, declared in the ThemeAsset (a style needs its fonts, frames and contrast tests): each style's own knob options, fonts and frames, read only. |
| Style a visitor starts on | decided | `D.app.theme.style` | `ap:look` | Premium · Playful; a wall's own start is 3.1.1 › Theme. It varies by nothing. |
| Mode a visitor starts on | decided | `D.app.theme.mode` | `ap:look` | Light · Dark · Follow the phone. It varies by nothing. |
| Bright light | decided | `D.app.brightLight.mode` | `ap:look` | Auto · Off: outdoors in sun, past its threshold (the camera frame's mean brightness: AR Foundation light estimation) the glass and the chips turn near solid and the wall labels' contact shadow stronger, in every look; tokens only (the sun state). Off: the look's own glass. |
| Bright light from | decided | `D.app.brightLight.threshold` | `ap:look` | The camera brightness (0-1) at which Bright light turns on; 0.8 by default. |
| Accent | decided | `D.app.theme.accent` | `ap:look` | Heritage · Azulejo · Terracotta · Garden · Cobalt, each measured 7:1. A design cell (Style · Mode). |
| Roundness | decided | `D.app.theme.roundness` | `ap:look` | Sharp · Soft · Round: the radius steps. A design cell (Style · Mode). |
| Block cards | decided | `D.app.theme.cards` | `ap:look` | Medium · Large: the card's corner. A design cell (Style · Mode). |
| Density | decided | `D.app.theme.density` | `ap:look` | Comfortable · Compact: spaces one step down; the card gutter it sets, read only. A design cell (Style · Mode). |
| Control edges | decided | `D.app.theme.edges` | `ap:look` | Clear · Quiet: the controls' outline. A design cell (Style · Mode). |
| Focus ring | decided | `D.app.theme.focus` | `ap:look` | Accent · Halo: the ring every focusable part shows. A design cell (Style · Mode). |
| Shadows | decided | `D.app.theme.shadows` | `ap:look` | Off · Standard · Strong: the shadow recipes. A design cell (Style · Mode). |
| World depth | decided | `D.app.theme.depth` | `ap:look` | Flat · Layered · Deep: how far the story's parts stand off the wall (label +1 cm, panel +4 cm in Layered), their lean toward the phone (50 %, at most 25 degrees) and their contact shadow. A design cell (Style · Mode); Premium Layered, Playful Flat. |
| Type voice | decided | `D.app.theme.voice` | `ap:look` | Editorial · Quiet: the entry pages' display line (Display XL 64 / 56 pt, left, tight) or the hero size, centred. A design cell; Premium Editorial, Playful Quiet. |
| Shape motif | decided | `D.app.theme.motif` | `ap:look` | Arch · Scallop · Cartouche · Soft: the shape of the story's own parts (On tap's picture, a place's name on the wall, entry pictures); never app chrome. A design cell; Premium Arch, Playful Soft. |
| Button colours | decided | `D.app.theme.buttons` | `ap:look` | Accent · Soft by role · Bold by role: each action its role's face, lip and ink (Story sky, Guide sun, Save coral, Media mint, Play grape), one saturated main per view. A design cell; Premium Accent, Playful Soft by role. |
| Wobble | decided | `D.app.theme.wobble` | `ap:look` | Neat · Sketchy · Doodle: Playful's hand-drawn frames drawn in code along the whole edge (RoughFrame), three seeds, a bubble's tail in the same outline. At rest a card with words tilts at most 1 degree, a picture 1.6-2.1, a badge or sticker 2.1-2.6 (one token per kind). Consent and system notices stay plain. A design cell; Playful Sketchy. |
| Glass | decided | `D.app.theme.glass` | `ap:look` | Blur · Solid: the app glass (the dense tint in Unity). A design cell (Style · Mode). |
| Motion level | decided | `D.app.theme.motion` | `ap:look` | Follow · Calm · Reduced: the motion forms and duration sets. A design cell (Style · Mode). |
| Formats · the tablet layout | later · M15 |  | `ap:look` | The phone layout centred on the tablet until M15; the full tablet layout then. *Note: Designed in L15.* |

##### 1.2.2 · Tokens [D] DEV

*every token by family: its value in each cell (Style · Mode), its contrast, its Addition mark*

Developer rows: the token tests pin them; the author changes the look only through the knobs (1.2.1) and the component options (1.2.4). A token the ThemeAsset lacks carries the Addition mark; a family's filter shows only the additions.

- **Owner:** Services · **Status:** decided · **Block:** M2.0 · **Shown:** planned
- **Parts, in order:** `ap:tok` Tokens (Lab: `ap:tok`, `ap:adds`; DEV)
- **Unity:** ThemeAsset → generated Theme.default.uss (ThemeUssStaleTests)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Colour roles (list) | decided | `D.theme` | `ap:tok` | Each role × cell with its contrast badge; the free colours and --ts-on-scrim-3 are rows of it. |
| Tints · Gradient (list) | decided | `D.theme` | `ap:tok` | The tints and the one gradient (the four tint rows of Depth and motion). |
| Type sizes (list) | decided | `D.theme` | `ap:tok` | The type scale, per text step. |
| Space (list) | decided | `D.theme` | `ap:tok` | The spacing scale; the card gutter (Density) is a row of it. |
| Radius (list) | decided | `D.theme` | `ap:tok` | The radius steps, read only per Roundness option. |
| Lines and outlines (list) | decided | `D.theme` | `ap:tok` | Hairlines, outlines and the control edge. |
| Shadows and elevation (list) | decided | `D.theme` | `ap:tok` | Each Shadows option's recipes; --ts-shadow-ring and -text are rows of it. |
| Glass (list) | decided | `D.theme` | `ap:tok` | The glass tints and borders per cell. |
| Motion (list) | decided | `D.theme` | `ap:tok` | The durations, the easings and the stagger (the presets of 1.2.5 read them). |
| Alphas (list) | decided | `D.theme` | `ap:tok` | The effects' alphas. |
| Sizes (list) | decided | `D.theme` | `ap:tok` | Fixed sizes: targets, icons, the tour balloon's. |
| Layers (list) **LAB** | decided | `D.theme` | `ap:tok` | The Lab's stacking layers (UI Toolkit has no z-index: order in the tree). |

##### 1.2.3 · Primitives [D]

*fonts, text steps, type roles, the UI icons, Playful's frames and the surfaces every component stands on*

- **Owner:** Services · **Status:** decided · **Block:** M2.0 · **Shown:** planned
- **Parts, in order:** `ap:fonts` Fonts · `ap:type` Type · `ap:icons` UI icons · `ap:frames` Shapes and frames · `ap:surf` Surfaces
- **Unity:** FontKeyLibrary (Fredoka + Halo), SpriteKeyLibrary (icons), Playful frames as 9-slice sprites
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Fonts | decided | `D.theme` | `ap:fonts` | One library for the UI and the marker labels; each face row holds its pick, its words (Aa) and its Unity key (DEV). |
| Text steps (read only) | decided |  | `ap:type` | S 0.9 · M 1 · L 1.2 · XL 1.36; a 13 pt floor. |
| Type roles | decided | `D.theme` | `ap:type` | The eleven type roles (title, eyebrow, body…): font, size step, weight. |
| UI icons | decided | `D.theme` | `ap:icons` | The one line set. |
| Playful's doodles in UI icons | later · M15 |  | `ap:icons` | W's kids kit as Playful's icon set. *Note: Designed in L15.* |
| Shapes (read only) | decided |  | `ap:frames` | The content motif (Arch · Scallop · Cartouche · Soft: TsMaskedImage) and Playful's drawn frame from three seeds with a bubble's tail in the same outline (RoughFrame), drawn as samples. |
| Playful frames (read only) | decided |  | `ap:frames` | 9 frames × flat/raised × light/dark = 34 pictures; their 9-slice margins (DEV). |
| Surfaces | decided | `D.theme` | `ap:surf` | Glass · Solid · Photo · Ink grounds, elevation 1-3, the aurora light. |

##### 1.2.4 · Components [D]

*every shared component: its variants, parts, states, enter and exit, and the options the author picks*

A part one screen alone uses stays on that screen's node (1.3); the card's own parts are 4.6's.

- **Owner:** Services · **Status:** decided · **Block:** M2.0 · **Shown:** planned
- **Parts, in order:** `ap:comp` Components
- **Unity:** Services/Runtime/Ui/Components/<Family>/XxxView ([UxmlElement]), one USS per family; AppComponents (scope cells)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Components (list) | decided | `D.theme` | `ap:comp` | Each shared component with its options (design cells where it declares them), declared properties, words (Aa) and demo: button, icon button, chip (Edge fade), segmented, switch, slider, row and list, tile, panel, sheet, top bar, dialog, messages (Cue surface), badge, progress, loading (Tiles), bubble, choice, the Stamp, the type roles (Question), the Media frame, the Reconstruction label and How we know. Each component › Variants · Parts · States · Enter and exit (read only, from its declaration; the kit page draws each); a list's rows and a choice's options › Entrance (a design cell: Rise · Alternate sides · Fade · None). |
| › Toast and banner › App-state notices | decided | `D.app.components.message.notice` | `ap:comp` | Edge strip (recommended) · Icon tile: how a notice about the app itself looks (offline, slow, back online, the flat wall, the wall out of view, the pack offer). |
| Components › Navigation bar | decided | `D.card.ctl` | `ap:comp` | One shared component in the Navigation family, two users: the card's bar of sections (4.6) and the action bar (1.3.4). Each sets its own look (indicator, fill, labels, shape); here a reference row to each, with its Variants, Parts, States and Enter and exit. *Note: Built in the Lab (L2): components/nav.js, family nav. Unity: NavBarView in Services/Runtime/Ui/Components/Navigation/.* |
| Components › Pointer | decided | `D.app.pointing` | `ap:comp` | The pointer to a place off the screen (chip, dot, arrow; the target ringed, its distance), drawn by the kit; its look is Pointing's (1.3.4). *Note: Built in the Lab (L2): components/nav.js, world/pointing.js draws with it. Unity: PointerView.* |
| Components › Card | decided |  | `ap:comp` | Thumb, eyebrow, title, line and its actions (an item list), built on Panel; layouts tag, summary and tile: the Tile uses it; On tap's tag and its summary card take it with the On-tap look picked for M3. *Note: Built in the Lab (L2): components/surfaces.js; the Tile on it; On tap left as is while its look is explored (_6.14 R3). Unity: CardView.* |
| The card-only parts → 4.6 | decided |  | `ap:comp` | Navigation bar, Locate pin, Open Row, section opener, block frame, page foot, Next up: reference rows to 4.1, 4.2 and 4.6. |
| Components › Map | later · M9 |  | `ap:comp` | A shared map component (moved up from 4.3's element look); waits on Unity's map engine. |

##### 1.2.5 · Motion and cues [D]

*the shared enter and exit presets, the UI cues, and what Reduce Motion keeps*

- **Owner:** Services · **Status:** decided · **Block:** M2.0 · **Shown:** planned
- **Parts, in order:** `ap:motion` Motion · `ap:uicues` Cues
- **Unity:** UiMotion.Enter/Exit(el, preset); MotionService; UiCueService + IHaptics over app/design.json cues (UiCueSettings)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Enter and exit presets (list) | decided | `D.theme` | `ap:motion` | Rise · Pop · Fade · Grow from its anchor · Reveal · Drop in · Slide from its edge · Alternate sides · Exit fade: what each moves from, its duration and easing tokens (read only); Calm without overshoot, Reduced a 0.2 s fade, Still none. |
| Under Reduce Motion | decided | `D.app.motion.reduced` | `ap:motion` | What still moves when the visitor asks for less motion: a fade, or nothing. |
| Cues › Haptics · Strength · Sounds · Volume | decided | `D.app.cues` |  | The cues' channels (app/design.json cues: haptics, haptics_strength, sound, volume): Haptics On (the visitor's Vibration can turn them off), its strength, Sounds Off by default (the visitor's Sounds mutes the cues, the scenes and the sound of the place, never the guide), the volume under each cue's own. |
| Cues (list) | decided | `D.app.cues.cues` | `ap:uicues` | Tap · Open · Found · Reward · Soft oops · Page turn: each On, its volume, its haptic pattern and its sound (a short file); quiet by default, the phone's silent switch and the visitor's Sounds and Vibration keep them quiet, Reduce Motion keeps them. The other cues stay 1.4's. |
| **Frame guard › Frame budget · Over the budget for · Back after** | decided | `D.app.effectPolicy.guard` | `ap:motion` | When the frame time stays over its budget (33 ms) for 2 s, the loops in view drop one form (Full, Calm, still), the least important first (Wall Life, the markers' effects, an opened panel's idle); after 10 s under budget they come back. The device sessions set the real values. |

##### 1.2.6 · Lab tools [D] LAB

*the Lab's own colour tools and the kit page*

- **Owner:** Lab only (never built in Unity) · **Status:** decided · **Block:** none · **Shown:** LAB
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

- **Owner:** Screens and the phone · **Status:** decided · **Block:** M2.0 · **Shown:** planned
- **Unity:** Runtime/UI/Screen (UI Toolkit screens)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** the first run's options (→ 1.1, 8.2, 8.1); the mascot's look and tips (→ 7.1, 7.4); tag looks (→ 2.3); the finding parts (→ 2.6); the Mini player itself (→ 4.1); the medals (→ 6.2); what an entry opens (→ Experiences, Places)

##### 1.3.1 · Actions [V]

*every action the app's lists can offer, and where each is used*

One registry: a domain registers its actions; every item list picks from it by scope.

- **Owner:** Services · **Status:** decided · **Block:** M2.0 · **Shown:** built
- **Parts, in order:** `ap:acts` Actions
- **Unity:** Services.Ui/Router/ActionRegistry
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The app's actions [V] | decided |  | `ap:acts` | Name, owner, icon, words, offered when, Used in (links). Read only. |

##### 1.3.2 · Start and first run [D]

*Start, and the first run: Choose's questions, who's exploring and where it is asked, the first pages*

- **Owner:** Screens and the phone · **Status:** decided · **Block:** M2.0 · **Shown:** planned
- **Data:** `D.app.start`, `D.app.onboarding`
- **Parts, in order:** `ap:start` Start · `ap:onb` Choose (Lab: `ap:onb`, `n:onb`) · `s8onb` Who's exploring · `gd:g:pages` First pages
- **Unity:** Runtime/UI/Screen (UI Toolkit screens)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| **Start** | decided | `D.app.start` | `ap:start` | The app's first screen, every launch. |
| › Show Start | decided | `D.app.start` | `ap:start` | On · Off. |
| › A later launch holds | decided | `D.app.start` | `ap:start` | How long Start stays on a later launch. |
| › Loading lines | decided | `D.app.start` | `ap:start` | Its words (Aa) and its own picture. |
| **Onboarding** | decided | `D.app.onboarding` | `ap:onb` | The whole first run: its pages, their order, the questions and where each is asked. |
| › Ask the style | decided | `D.app.onboarding` | `ap:onb` | Inside Questions › Pick a look: its On (asked on the first pages or not). |
| › How long · Where to ask | decided | `D.app.onboarding` | `ap:onb` | Inside Questions › How long: At the start · In the tour (the default) · Never. In the tour, How long is the first route's panel. |
| › Interests · Where to ask | decided | `D.app.onboarding` | `ap:onb` | Inside Questions › Interests: At the start · In the tour (the default) · Never. |
| › Exploring together · Where to ask | decided | `D.app.onboarding.askTogether` | `ap:onb` | At the start · In the tour · Never: "Exploring together? Yes, together / Just me". |
| › Layout | decided | `D.app.onboarding` | `ap:onb` | The first pages' layout: one page (the default) or one question per page (the quick icons are their own item list). |
| › Who's exploring · Where to ask | decided | `D.app.onboarding.askAudience` | `s8onb` | At the app's start · On the first card · Never: Expert or Fun; Skip = the default. |
| › First pages | decided | `D.guidance.kinds` | `gd:g:pages` | The first pages' items, each with its words (the mascot's line on a page is that page's words). |
| › Onboarding › Questions (item list) | decided | `D.app.onboarding.questions` | `ap:onb` | Choose's questions, in order: each a section of the onboarding screen (Pick a look, Who's exploring, How long, Interests; a domain registers its own), with its own options inside it: Pick a look's On, How long's and Interests' Where to ask; Who's exploring's Where to ask stays the audiences' own (a reference). Choose asks only those its Where to ask puts At the start. *Item list: SectionRegistry, scope onboarding.* |
| › Onboarding › Quick icons (item list) | decided | `D.app.onboarding.quickIcons` | `ap:onb` | The quick icons' actions, in order: Light or dark, the language, the text size (each an action of the app, its words its state now: Light, EN, Text M); none on: no chips. *Item list: ActionRegistry, scope app.* |

##### 1.3.3 · Settings and You [D]

*what Settings shows (each switched in its element), its areas and words, and You*

- **Owner:** Screens and the phone · **Status:** decided · **Block:** M2.0 · M2 · **Shown:** planned
- **Data:** `D.app.settings`, `D.app.you`
- **Parts, in order:** `ap:set` Settings shows (Lab: `ap:set`, `n:setyou`) · `s8set` Audience in Settings · `s5settings` Settings panel · `set:help` Help and about · `ap:you` You (M2) · `set:downloads` Downloads (M2) · `set:ambience` Sound of the place (M2)
- **Unity:** Runtime/UI/Screen (UI Toolkit screens)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Settings shows [V] | decided | `D.app.settings` | `ap:set` | Read only: each choice the visitor may change, each switched in its element (the guide's in 7.1, Haptics in 1.4, the language in 8.1, On the wall in Main AR, Help here). |
| Audience in Settings (Aa) | decided | `D.words.tx` | `s8set` | Who's exploring, the depth, the theme, light or dark, the text size, motion: their words. |
| The settings panel | decided | `D.app.settings` | `s5settings` | The card's top bar's settings: language and light or dark. |
| Your visit › Exploring together | decided | `P.profile.together` | `ap:set` | The visitor's own switch. |
| The guide › Quiz along the tour → 6.2 | decided | `P.prefs.rallyAlong` | `ap:set` | Off · At stops; shown while 6.2's quiz rally allows Along a route. |
| The guide › Suggestions | decided | `P.suggest` | `ap:set` | From this visit · What I look at · Off. |
| Show me tips and questions again (button) | decided | `P` | `ap:set` | Resets what the guide has already asked. |
| Maps app | decided | `P.prefs.maps` | `ap:set` | Ask each time · Google · Apple · Your phone's map app (a geo: link). |
| You | decided | `D.app.you` | `ap:you` | The action bar's You: Stats (Expert: Places seen n of m; Stamps n of m) and My list (the one list every ♥ writes; its rows in the route's order with Go). |
| Downloads | decided | `D.app.settings.downloads` | `set:downloads` | The packs a visitor keeps on the phone, and their size. |
| Sound of the place | decided | `D.app.settings.ambience` | `set:ambience` | The wall's ambient sound: On · Off, its volume. |
| Sound and motion › Sounds · Vibration | decided | `P.vis.sounds, P.vis.vibration` | `s5settings` | The visitor's two switches: Sounds mutes the cues, the scenes and the place's sound, never the guide or the vibration; Vibration mutes the haptics. Offered when the app plays sounds or haptics (1.4). |
| Help and about | decided | `D.app.settings` | `set:help` | Visitor may change it: Settings offers the first pages again. |
| Settings › Areas (item list) | decided | `D.app.settings.areas` | `ap:set` | Settings' areas, in order: Your visit, Look and reading, On the wall, Sound and motion, Downloads, The guide, Help and about (a domain registers its own). An area switched in another element shows that switch as a reference (On the wall: Main AR; Downloads, Help and about: here); Look and reading and Sound and motion are never off (the text size and Reduce motion are accessibility). *Item list: SectionRegistry, scope settings.* |

##### 1.3.4 · Main AR screen [D]

*the wall in the camera: the action bar, pointers, the hint, the strip, the zoom*

- **Owner:** Screens and the phone · **Status:** decided · **Block:** M2 · **Shown:** planned
- **Data:** `D.app.main`, `D.app.pointing`
- **Parts, in order:** `ap:main` Main AR screen · `ap:bar` The action bar
- **Unity:** Runtime/UI/Screen (UI Toolkit screens)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Hint when the wall is out of view | decided | `D.app.main` | `ap:main` | The tracking hint. |
| Zoom buttons | decided | `D.app.main` | `ap:main` | Stored per wall in Unity (zoom_settings.show_ui_buttons). |
| Action bar › Buttons (item list) | decided | `D.app.main.buttons.items` | `ap:main` | The bar's buttons, left to right: each an action from the registry, its icon and words, On/Off (it replaces the five Button n picks). *Item list: ActionRegistry, scope app, at most 5.* |
| Action bar › Fill · Labels · Shape | decided | `D.app.main.bar` | `ap:bar` | The bar's per-use props of the Navigation bar (1.2.4): fill, labels, shape. |
| Pointing | decided | `D.app.pointing` | `ap:main` | Pointers to the places off the screen: Point to, How many (the one cap, 2 by default; the tour's docked bead counts), Pointer, How far. |
| The finding parts → 2.6 | decided |  | `ap:main` | One reference row: each finding part's switch, place and words are 2.6's. |
| Where am I · the wall strip | decided | `D.app.main` | `ap:main` | The mini-map and the route's wall strip are one element: folded to a bar, open on a tap. |
| The wall's welcome | decided | `D.app.welcome` | `ap:main` | The welcome (On · Off), The wake (The wall wakes · None), Play (On · Off), Watch the wall (On · Off), Try; its words (Aa). |
| The Mini player's place | decided | `D.app.main.miniPlayer` | `ap:main` | Where the card's audio plays on after the card closes (4.1 › Mini player › Shown): The guide's Mini slot (the default: in the guide panel's Look, above the action bar; a tour takes the slot) · Under the search (a slim bar at the top, whatever the Look). |

##### 1.3.5 · On tap [D]

*what a tap on a place shows: its looks, its buttons, where it stands*

What a tap on a place shows: its looks [D], the app's default, and the Immersive card's float composed from parts (a Recipe per Style, each part overridable).

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
- **Data:** `D.app.onTap`, `D.app.onTap.compose`, `D.app.onTap.recipe`
- **Parts, in order:** `tap:looks` On tap
- **Unity:** Runtime/UI/Screen (UI Toolkit screens)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Recipe | decided | `D.app.onTap.recipe` | `tap:looks` | The first row: one pick sets every part of the panel a tap opens: Plaque · Balloon bunch · Bubble · Fan-out (Floating panels) · Panel + ring (Radial) · Constellation · Signpost · Pinned note · Lectern · Minimal · Sheet with tiles · Card only. A design cell per Style x Mode: Premium's Plaque, Playful's Balloon bunch (both modes). A level or a place may pick its own (2.2, 3.3.3). W's six On-tap looks merged in: Minimal, Sheet with tiles and Card only are recipes (Body gains Sheet and Card only), Radial is Panel + ring, Floating panels is Fan-out, the Immersive card is the composer itself. |
| Its categories → 2.1 | decided |  |  | Reference: the panel's symbol and category name are 2.1 Categories'. |
| **Compose** | decided | `D.app.onTap.compose` | `tap:looks` | One row per part, each its own registry (an option's Unity path in its (i)); "From the recipe" first; an overridden part shows a dot and Back to the recipe. Design cells (Style · Mode). |
| Compose › Layers | decided | `D.app.onTap.compose.layers` | `tap:looks` | Single · Fan-out · Constellation (600 pt wide only: a phone falls back to Single and says so). |
| Compose › Body | decided | `D.app.onTap.compose.body` | `tap:looks` | Plaque (shadow box) · Bubble · Card · Lectern · Balloon · Signpost · Pinned note · None (buttons only) · Sheet with tiles · Card only (W's, merged). |
| Compose › Picture | decided | `D.app.onTap.compose.picture` | `tap:looks` | Arch window (recessed) · Bleed with scrim · Round portrait · Top strip · None. |
| Compose › Buttons place | decided | `D.app.onTap.compose.place` | `tap:looks` | In the body (one row) · Arc round the marker · Floating beside the body · On strings (balloons). |
| Compose › Button look | decided | `D.app.onTap.compose.look` | `tap:looks` | Pill + glass discs · Role discs with lips · Mini balloons · Chips. |
| Compose › Line | decided | `D.app.onTap.compose.line` | `tap:looks` | Straight · String · Spring · Rod (brass) · Post (wood) · Pencil · None. |
| Compose › Line route | decided | `D.app.onTap.compose.route` | `tap:looks` | Around the model · Direct (x-ray, dashed behind it). |
| Compose › Marker with a model or region | decided | `D.app.onTap.compose.marker` | `tap:looks` | Show · Small dot · Hide (the wall's; a place may pick its own, 3.3.3). |
| Compose › Sub-buttons open | decided | `D.app.onTap.compose.sub` | `tap:looks` | Inline swap · Arc fan · Ring turn · Float up. |
| Compose › Facing | decided | `D.app.onTap.compose.facing` | `tap:looks` | Wall (sticky, hinge past 30 deg) · Phone. |
| Compose › Entrance | decided | `D.app.onTap.compose.entrance` | `tap:looks` | Grow from the line's end · Inflate · Pop · Swing · Slap · Fly from the marker. |
| Compose › Idle motion | decided | `D.app.onTap.compose.idle` | `tap:looks` | None · Bob · Sway (one of the 3 loops in view; Calm half, Reduce Motion still). |
| Hinge · line widths (read only) | decided | `TAP_DECL (code)` | `tap:looks` | Declared in code, shown read only: the hinge at 30 deg; the line 3 pt + 2 pt halo, the ring 24 pt, the joint 9 pt. |
| Line at most | decided | `D.app.onTap.line_cm` | `tap:looks` | How far from its place the tag may stand, in cm on the real wall (60 by default): the side with the most free wall; none near, it docks. |
| Buttons (item list) | decided | `D.app.onTap.buttons` | `tap:looks` | The row a tap on a place shows, left to right: each button's action, icon and words; at most 4 shown, never wrapping. *Item list: ActionRegistry, scope place, at most 5.* |
| Media (item list) | decided | `D.app.onTap.media` | `tap:looks` | What the row's media slot offers: one medium shows its own button; several, a small chooser. *Item list: ActionRegistry, scope place, at most 5.* |
| From the search (item list) | decided | `D.app.onTap.found` | `tap:looks` | The summary card's row when a place picked in the search is off the screen. *Item list: ActionRegistry, scope place, at most 5.* |
| Coming soon on the wall | decided | `D.words.tx.tap_soon` | `tap:looks` | Its badge and its line. |

##### 1.3.6 · Explore and Today's city [D]

*the non-AR path: its sections in order, and the city map*

- **Owner:** Screens and the phone · **Status:** decided · **Block:** M2 · M9 · **Shown:** planned
- **Data:** `D.app.explore`, `D.app.main.minimap.city`
- **Parts, in order:** `ap:explore` Explore menu (M2) · `ap:city` Today's city (Lab: `g:10m`; M9; The map)
- **Unity:** Runtime/UI/Screen (UI Toolkit screens)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| **Explore menu** | decided | `D.app.explore` | `ap:explore` | The places, the stories, the tours, the moments and the search. |
| › Places · Tours · Search | decided | `D.app.explore` | `ap:explore` | Places and Tours: each its section's own switch, inside Sections; Search its own row. An entry's word defaults to its target's name. |
| › Stories | decided | `D.app.explore` | `ap:explore` | On · Off, inside Sections › Stories: one switch for the shelf and the card's Stories section. |
| › Explore › Sections (item list) | decided | `D.app.explore.sections` | `ap:explore` | Explore's sections, in order: My list, Places, Stories, Tours, Games, Moments (a domain registers its own). One order per Audience (a cell: Fun's games and moments before the tours); the switches (Places, Tours, Stories) are each section's own, shared, inside its item. *Item list: SectionRegistry, scope explore.* |
| › The shelf now (read only) | decided |  | `ap:explore` | Passive: its stories, kinds and the heard count. |
| › Moments | decided | `D.wall.moments` | `ap:explore` | A section listing the wall's moments (owner 6.3). *Note: Settled from the code: Explore's Moments lists the wall's moments a visitor may start (D.wall.moments, wmVisitor); D.app.explore.stories is the Stories shelf's switch.* |
| **Today's city** | decided | `D.app.main.minimap.city` | `ap:city` | The map's second view, a screen of its own: the search's map gains On the wall · Today's city. *Note: Moved from 2.6 › Wall mini-map (P20); its switch is drawn today in `g:10m`.* |
| › Today's city | decided | `D.app.main.minimap.city` | `ap:city` | A second view · Off. |
| › The city bar's profiles (read only) | decided |  | `ap:city` | Passive, code over this row: how much each audience is shown (content): Expert's street names (up to 8) and scale bar, Fun's few names; their type size follows the Style's scale and the visitor's text size, never the audience. The filters; Calm's cut. |
| › The pins and the legend (read only) | decided |  | `ap:city` | Passive: each place's pin carries the wall's condition badge (2.4 › Condition); the legend is drawn from that scale. |
| › Its layers → 5.2 | decided |  | `ap:city` | Reference to 5.2 › Map layer looks. |
| › 1650 plan (read only) | decided |  | `ap:city` | Passive: the bar shows Tinoco's 1650 plan to Expert only (a fixed rule). |

#### 1.4 · Sound and haptics [D]

*haptics, UI sounds, the Cues and the audio mix*

A Cue is a named haptic plus a sound that a game, a card, a screen or an On-tap layout picks.

- **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** planned
- **Data:** `D.app.cues`, `D.app.sound`
- **Parts, in order:** `s4h` Haptics · `ap:cues` UI sounds, Cues and the mix (new; later)
- **Unity:** AudioSource one-shots; native haptics
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Was "feedback events" (P7). The cues' channels (Haptics, Strength, Sounds, Volume) and the six UI cues are 1.2.5's (app/design.json cues, round L2c); here a reference, the UI sounds, the other cues and the mix.
- **Never owns:** what plays at once (→ 1.5); the guide's music (→ 7.1.2); sounds on the wall (→ their Media here); which sound a card event plays (→ 4.1); messages to the museum (→ 1.7 Feedback)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The cues' channels → 1.2.5 | decided | `D.app.cues.haptics` | `s4h` | Reference: Haptics, its strength, Sounds and the volume are 1.2.5 › Cues' (app/design.json cues). |
| UI sounds | decided | `D.app.sound.sounds` | `ap:cues` | Named sounds, look assets. |
| Cues | decided | `D.app.sound` | `ap:cues` | A named Cue: its haptic and its sound ("The mascot knocks": the Double knock). The design system's six UI cues (Tap, Open, Found, Reward, Soft oops, Page turn) are on 1.2.5 Motion and cues; the other cues stay here. |
| The audio mix | decided | `D.app.sound.underVoice` | `ap:cues` | The app-wide ducking rule: the voice ducks the music and the sound of the place. |

#### 1.5 · Policy [R]

*what plays at once, comfort on the wall, sound overlap, earbuds and the locked screen*

No lower owner on purpose: a wall may only be quieter, never louder (its quieter overrides are 3.1.1's).

- **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** planned
- **Data:** `D.app.effectPolicy`, `D.app.offline`, `D.app.packs`
- **Parts, in order:** `pol:fx` What plays at once · `pol:comfort` Comfort · `s1c` Sound · `pol:net` Without a network · `pol:packs` Packs and Wi-Fi
- **Unity:** EffectDirector, EffectGateRule
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** a wall's budget and quieter overrides (→ 3.1.1, 3.1.5); the mix (→ 1.4); the packs (→ 5.5); a tour's look of the rest of the wall (→ 7.2 In the world)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| What plays at once | decided | `D.app.effectPolicy` | `pol:fx` | Showcase moments at once, loops in view, the visitor gate (read only). |
| Comfort | decided | `D.app.comfort` | `pol:comfort` | A tour on the wall: Dead zone, Grace before Away (1 s), Tilt for Lowered (45°), Longest phone-up (45 s), Lowering the phone (Rest view · Pause the tour). |
| Sound | decided | `D.card.cardCfg` | `s1c` | Audio overlap (switch or queue), when earbuds disconnect, with the screen locked, the Android earbud check. |
| **Without a network** | decided | `D.app.offline` | `pol:net` | The notice (Tell the visitor: Banner, then a mark · A mark only) and A slow network waits (D.app.offline.notice, .slowWait), then one read-only row per feature's form. |
| › Each feature without a network (read only) | decided |  |  | One row per form, from OfflineFormRegistry (each domain registers its own: the wall, the tours, You, Ask, a live voice, what is sent, links, the pack): its form on Mobile data, Slow and Offline, and the screens it shows on. |
| Device tier, battery saver, the budget rules | Unity-only · M2 |  | `pol:fx` | Lower the phone, freeze the frame; measured on the phone (spike). |
| The second reviewer | later · M14 |  | `pol:fx` | Off; On for institutions. |
| The pack tier budgets and the Wi-Fi rule | decided | `D.app.packs` | `pol:packs` | Offer before the visit on Wi-Fi; Showcase streaming. |
| Social switches and moderation | later · M14 |  | `pol:fx` | For shared moments and visitor content (visitor content is never Media). |

#### 1.6 · On every wall [I]

*app-level media and the media several walls share*

With one wall, everything stays in the wall's Media; this node opens when a second wall arrives.

- **Owner:** Services · **Status:** later · **Block:** M14 · **Shown:** later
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

- **Owner:** Feedback · **Status:** decided · **Block:** M2 · M13 · **Shown:** planned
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
| Compared (the experiments) | decided | `D.app.feedback.experiments` | `ap:feedback` | An accordion: How places show (Markers · Outlines), Depth (Quick · Normal), The style (Premium · Playful); each Off · On; one option a visitor, from the anonymous id, kept for the visit, logged on every event. It picks any declared scope field. |
| Automatic metrics | decided | `D.app.feedback.metrics` | `ap:feedback` | On, after consent (the default) · Off (a wall with no analytics account). |
| The event's fields (read only) **DEV** | decided |  | `ap:feedback` | Read only: the one schema. |
| The consent's words (Aa) | decided | `D.words.tx` | `ap:feedback` | Aa. |
| The live log **LAB** | decided | `LAB` | `ap:feedback` | The outbox, Export JSON, the sheet's CSV. |

#### 1.8 · Together [R]

*several phones on one wall: shared play, its roles and its words*

Several phones on one wall: one leads, the others follow or explore.

- **Owner:** Several phones · **Status:** decided · **Block:** M8 · **Shown:** planned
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

- **Owner:** The album and the end · **Status:** decided · **Block:** M11 · **Shown:** planned
- **Unity:** Album/Runtime
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

##### 1.9.1 · What next? [D]

*the tour's end: its sections, its small actions, the keepsakes and the opinion*

- **Owner:** The album and the end · **Status:** decided · **Block:** M11 · **Shown:** planned
- **Parts, in order:** `ap:whatnext` What next? (Lab: `s7end`; The album and the end)
- **Unity:** Album/Runtime (What next?, keepsakes, the album)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Sections (item list) | decided | `D.guide.teSec` | `ap:whatnext` | What next?'s sections, in order, On/Off: each section's options inside its item. *Item list: SectionRegistry, scope guide.* |
| Suggested questions | decided | `D.guide.teSec.qs` | `ap:whatnext` | On · Off, its place in the panel. |
| Ask right away | decided | `D.guide.teSec.ask` | `ap:whatnext` | On · Off, its place. |
| Explore nearby | decided | `D.guide.teSec.near` | `ap:whatnext` | On · Off, its place. |
| Go see it | decided | `D.guide.teSec.city` | `ap:whatnext` | On · Off, its place: the place's spot today, Directions, See it in Street View (a link). |
| Small actions (item list) | later · M11 | `D.guide.teSec.act` | `ap:whatnext` | On · Off, its place. *Item list: ActionRegistry, scope guide.* *Note: Designed in L11.* |
| The keepsakes → 1.9.2 | decided |  | `ap:whatnext` | Reference to Capture and share. |
| The opinion → 1.7 | decided |  | `ap:whatnext` | Reference to 1.7 › Ask for an opinion (five stars and a comment under the keepsakes). |

##### 1.9.2 · Capture and share [D]

*the keepsakes: the postcard, the selfie, the visit card, the story and the clip*

- **Owner:** The album and the end · **Status:** decided · **Block:** M11 · **Shown:** planned
- **Parts, in order:** `ap:capture` Capture and share (The album and the end) · `ap:capstory` The postcard as a story (The album and the end) · `ap:clip` A short clip (The album and the end)
- **Unity:** Album/Runtime (What next?, keepsakes, the album)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Capture and share | decided | `D.app.capture.on` | `ap:capture` | On · Off. |
| Where it is offered | decided | `D.app.capture` | `ap:capture` | At the route's end · Only in What next?. |
| The postcard · The selfie composite | decided | `D.app.capture` | `ap:capture` | Each On · Off. |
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

- **Owner:** The album and the end · **Status:** decided · **Block:** M11 · **Shown:** planned
- **Parts, in order:** `ap:album` Album (The album and the end)
- **Unity:** Album/Runtime (What next?, keepsakes, the album)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Album | decided | `D.app.album` | `ap:album` | On · Off, per style. Shown by Audience (Fun), its own switch; never by Style. |
| Sticker when a place is found | decided | `D.app.album` | `ap:album` | Fun only; Expert has no stickers. |
| Sets (read only) | decided |  | `ap:album` | Passive, from the wall's sections (3.2): a set's places and finds; a set complete offers Hear the set's story. |
| Stamps · Route stamps (read only) | decided |  | `ap:album` | Passive: a place's stamp, one automatic stamp per route. |
| Medals → 6.2 | decided |  | `ap:album` | Reference to 6.2 › Medals. |

### Tab 2 · Marker Config

**Block:** M3 · **Shown:** built (part)

> How every marker on this wall looks and behaves. A POI only picks from here; the wall itself (tracking, media, theme) is in Places › The wall.

It also holds how a visitor finds the markers: search, filters and the minimap (2.6). Unity's existing Global Scene sections become these nodes' rows, never drawn beside them.

#### 2.1 · Categories [D]

*the category table: words, colour, symbol*

Categories are what a place is; the interests are 8.2's (kind Interest).

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built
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

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built
- **Data:** `D.wall.levels`, `hierarchy_levels`
- **Parts, in order:** `g:6` Hierarchy Levels (Unity-only) · `lv:looks` The wall's levels
- **Unity:** Hierarchy Levels (GlobalScene.cs); its Aa button → Label style
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Unity's Hierarchy Levels section | Unity-only · M3 | `hierarchy_levels` | `g:6` | Layers, picks and each level's own declared values: size, show label, label style, marker effect picks, spin ring, reveal delay and duration, facing, keywords. |
| Each level (list) | decided | `D.wall.levels` | `lv:looks` | Its Name (every language), Priority (Hub 1, Landmark 2, Detail 3), its layers and picks (point, region, model); its On tap: a recipe of 1.3.5 (the app's by default; the Detail level ships Minimal); a passive Used for line. |
| + Add a level · Remove (button) | decided | `D.wall.levels` | `lv:looks` | A new level goes last with the next Priority; a removed level's places fall back to the last level; one Undo step each. |

#### 2.3 · Labels and tags [D]

*the marker label looks and the tag looks*

Who picks a label look: a point look names one, a level's Label style overrides it, a POI's pick overrides the level's.

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built (part)
- **Data:** `label_*`, `D.wall.labelNumbers`
- **Parts, in order:** `g:0` Labels, Text & Fonts (Unity-only) · `tag:playing` Playing · `lb:numbers` Numbers on the places
- **Unity:** LabelsAndFonts.cs; tag looks new
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The marker label looks | Unity-only · M3 | `label_*` | `g:0` | Shown (always, on tap, off), chip or halo, gap, size, face (a pick from 1.2's Fonts), position. |
| Playing | decided | `D.app.tagPlaying` | `tag:playing` | Each tag kind the tour on the wall plays a place in (its picture or words only). |
| Numbers on the places | decided | `D.wall.labelNumbers` | `lb:numbers` | Off · On: each place's name on the wall starts with its number, the same as Today's city's pins. |

#### 2.4 · Markers [D]

*the marker looks, the condition scale and the marker's time*

The wall's default picks are design cells (Style · Mode).

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built (part)
- **Data:** `D.effects.looks`, `D.effects.picks`, `D.wall.conditions`, `effect_defaults`, `badge_categories`, `outline_levels`
- **Parts, in order:** `mk:looks` Marker looks (Lab: `mk:looks`, `g:5`) · `cond:table` Condition (Lab: `cond:table`, `g:3`, `g:4`) · `mk:time` Through time (Time)
- **Unity:** MarkerDesign.cs, Effects.cs; SpriteKeyLibrary (IconLibrary.asset); MarkerSymbolTexturePostprocessor.cs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Unity's Badge and Outline sections become the Condition scale's rows; its Marker effects section becomes the marker effect looks (P14).
- **Never owns:** a POI's pick (→ 3.3.3); a level's pick (→ 2.2); label looks (→ 2.3); what appears around a tapped marker (→ 1.3 On tap); media looks on the wall (→ 5.2)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Marker looks (list) | decided | `D.effects.looks` | `mk:looks` | Point, region and marker effect looks (pulse, ripples, halo, beacon), intro, idle, how the marker reacts to a tap; each named, based on a framework look, Used by N. A point look's label style: Content plate (the default: the story's own words on the wall, a dense paper plate with the display face and the motif's top; Playful's Fredoka on a drawn plate), Glass chip or Words with a halo. *Note: The Lab's look "Classic" is named Pin (P16).* |
| The wall's default picks | decided | `D.effects.picks` | `mk:looks` | Point, region and marker effect: design cells (Style · Mode). On tap's default is 1.3.5 › Recipe (one cascade: the app's, a level's, a place's). |
| Condition (list) | decided | `D.wall.conditions` | `cond:table` | The one scale: each step's words, order, outline (level and line style), badge symbol and colour; read by the marker's ring and badge, the card's Status and Compare Points, and Today's city's pins and legend. |
| Through time | decided | `D.wall.timeMarkers` | `mk:time` | One mode per wall: Before it was built (Hide · Ghost · Always shown); Once it is gone (Hollow · Faded); Its year by the name (Short "–1755" · Full "until 1755" · On focus). |
| A region look's media fill | later · M3 |  | `mk:looks` | Fit, opacity, plays. *Note: Designed in L3.* |
| The wall's default label pick | decided |  | `mk:looks` | Beside the marker picks; the tag on tap is 1.3.5's Recipe. |
| Symbols | Unity-only · M3 |  | `mk:looks` | The wall's symbol set and the outline ring sprites (MarkerAssets/), a one-POI symbol (Used by 1), the framework's symbols read only. |

#### 2.5 · Orientation · LOD · Zoom · Displacement [D]

*how markers face, thin out, zoom and make room*

Unity's existing sections, kept as they are (the Lab draws them locked).

- **Owner:** The wall · **Status:** Unity-only · **Block:** M3 · **Shown:** built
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

- **Owner:** Search and filters · **Status:** decided · **Block:** M10 · **Shown:** built (part)
- **Data:** `D.app.main`, `select_filter_search`, `search_fields`, `D.wall.topicRank`
- **Parts, in order:** `g:10` Select, Filter & Search (Unity-only) · `g:10s` Search box · `g:10f` Filters button · `g:10m` Wall mini-map · `mk:rank` Markers by the visit's interest
- **Unity:** SearchFilter.cs; TileStories.Find (WallLoupe, LoupePlan, FacetFilterRule)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** P24, P20.
- **Never owns:** the main screen's other parts (→ 1.3 Main AR); synonym groups (→ 8.2); a POI's keywords (→ 3.3.1); the answers to questions (→ 7.5); Today's city (→ 1.3)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Unity's Select, Filter & Search section | Unity-only · M10 | `select_filter_search` | `g:10` | Selection, matching, typo tolerance, facets and dimming, results and views, keyword fields; Synonym Groups → 8.2. |
| Search box | decided | `D.app.main` | `g:10s` | Search (at the top · off), Near …; Suggestions (On · Off); What it finds (Places · Places and sections · Everything, the default: a running game hides its answers and offers its hint row); Recent searches (On · Off); Filters (Categories and sections · Categories · Sections · Off); The map (On · Off); Voice (Fills the field, the default · Opens Ask · Off); its words (Aa). |
| The search box's declarations (read only) | decided |  | `g:10s` | Passive: at most 5 results (4 at text L), Ask last, one typo from 5 letters, near you first; the strip and the loupe (160 pt, 200 at text L); every place can be found and tapped in the loupe. |
| Filters button | decided | `D.app.main` | `g:10f` | Filter button (it opens the search on its chips); the facets: categories, sections, interests, the 1755 fate. |
| Era filter | later · M10 |  | `g:10f` | Expert: filter by era (proposed, data only). *Note: Designed in L10.* |
| Wall mini-map | decided | `D.app.main.minimap` | `g:10m` | When and where; Places on the map. |
| Minimap: size, projection, bounds | later · M10 |  | `g:10m` | The mini-map's geometry. *Note: Designed in L10.* |
| Today's city → 1.3.6 | decided |  | `g:10m` | Reference to 1.3 › Today's city (its switch lives there). |
| Voice indicator | later · M10 |  | `g:10s` | The listening indicator. *Note: Designed in L10.* |
| Markers by the visit's interest | decided | `D.wall.topicRank` | `mk:rank` | On · Off: while an interest route plays or a search filter is on, its places' markers grow (1.3x) and the rest shrink (0.8x). *Note: The Lab's label says "topic" (P6).* |

### Tab 3 · Places

**Block:** M3 · **Shown:** built (part)

> The wall, its zones and its POIs, one list each, in order: each place's own content. Their looks come from Marker Config, Detail Card and the Library.

Open a POI to edit it: it becomes the POI the phone shows. Move earlier / Move later on a POI's line change the POIs' order (one Undo step each), which the phone's numbering follows.

#### 3.1 · The wall [I]

*the wall's own: identity and theme, tracking, standing, time, on the wall, questions*

The wall's item opens on its sections 3.1.1-3.1.6, collapsed.

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned · **A list:** The wall (wall, walls)
- **Data:** `D.wall`
- **Unity:** WallConfigData, ImmersalWallTracker
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Split into numbered sections like a POI (P4).

##### 3.1.1 · Identity and theme [I]

*name and config, its media, its theme over the app's default, rights, sources, a kit*

The wall's own theme: the app's default, or this wall's own pick, one cell at a time.

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
- **Data:** `D.wall`, `D.wall.theme`
- **Parts, in order:** `s1m` Media · `wall:theme` Theme
- **Unity:** WallConfigData (wall_name, immersal_map_id have no Editor row today)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** D23 in the cell model (§1.4).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Name and config | decided | `D.wall` | `s1m` | The wall's name (every language) and its config file. |
| Media | decided | `D.wall` | `s1m` | Where the wall's media files live (`media/_wall/`, the wall's own stock). |
| Theme | decided | `D.wall.theme` | `wall:theme` | This wall uses the app's default, or its own pick of each closed choice (style, mode, accent, roundness, Block cards, density, Control edges, Shadows, glass, motion level): the wall's cells; a cell the wall has not set follows the app. |
| Quiet hours (quieter than 1.5) | decided |  | `s1m` | Quiet hours: a wall may only be quieter than 1.5. |
| Rights and permissions | later · M14 |  | `s1m` | Artwork licence, scanning permission. |
| Sources | later · M14 |  | `s1m` | The wall's general bibliography (each record's sources are its own). |
| Start from a kit | later · M14 |  | `s1m` | Applies a Wall Kit (5.4); Compare with the kit. |

##### 3.1.2 · Tracking [I]

*the wall's scale and its place in the world, beside the Immersal map*

The georeference is one record per wall, derived when the Immersal map is geo-aligned. A new fit re-bakes the map layers in one Undo step.

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
- **Data:** `D.wall.plane`
- **Parts, in order:** `wall:scale` The wall's scale
- **Unity:** WallGeoreference, GeoWarp, GeoMapPicker, GeoSnap, WikidataProposer, PointProposer
- **Unity tool:** Scene view (control points' handles)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The wall's scale | decided | `D.wall.plane` | `wall:scale` | Not verified · Verified, and its length in metres (passive); the routes' walks and the pointer's distance read it. |
| The Immersal map, reference photo, QR code, fine-lock photos | Unity-only · M3 | `immersal_map_id` | `wall:scale` | Per panel, with light and review date; never shown to visitors. |
| The measured alignment error and field-test results | Unity-only · M3 |  | `wall:scale` | Read only, from the tracking spike. |

##### 3.1.3 · Standing [I]

*where the visitor stands: safe standing spots, the spot to watch the show, the leash*

The safe standing spots are defined here; a section (3.2) and a show (6.3) refer to them. The guide says where to stand as a lead-in before the tour's first words (the pill is its caption).

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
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

- **Owner:** Time · **Status:** decided · **Block:** M4 · **Shown:** built (part)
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
| The day › Date offers | later · M4 | `D.wall.time` | `wall:time` | The dates a wall offers (a feast, an anniversary) and what each one changes. *Note: Replaces TIME_OFFERS; kit _6.6 names date_offers; the Lab key is set in L4.* |
| Quick acts (item list) | later · M4 | `D.wall.time` | `wall:time` | The wall's quick acts, in order: each from the wall's acts. *Item list: the wall's acts, scope place.* *Note: Replaces ACT_RULES.quick_acts; designed in L4.* |
| Sun → 3.1.7 | later · M4 |  | `wall:time` | The sun reads the site (3.1.7 › The site). *Note: Replaces SUN_RULES; D.wall.geo.site.* |

##### 3.1.5 · On the wall [I]

*the wall's Media here: uses, scenes and acts, map uses, caption anchors, under the river, the budget*

Every use is edited on its target. The budget counts the wall's uses (25, approved for the demo wall; a scene counted alone; the map uses as one group).

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
- **Data:** `D.wall.onWall`, `D.wall.budget`, `D.wall.captions`, `D.wall.underRiver`
- **Parts, in order:** `wall:onwall` On the wall · `wall:captions` Caption anchors · `wall:underriver` Under the river (Fun) · `wall:all` Everything on this wall
- **Unity:** EffectUse; WallMoment (Timeline) for a scene's acts
- **Unity tool:** Timeline (a scene's acts)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Its Media here (list) | decided | `D.wall.onWall` | `wall:onwall` | Each use: its look, intensity, placement, cue (Time and date: When, At a zoom's moment), links, Points at the content. |
| A scene | decided | `D.wall.onWall` | `wall:onwall` | Told at, Scope (Wall · Region), Length per depth, Sensitive notice, Minimum age, Haptics under Reduce Motion, The offer, The quiet line, The rebuilding line, Mood (read only), Its record, each Part with its forms; For this visit (read only); six Sound rows; The fall plays · Plays now; The cracks play · Cracks now. |
| The scene's acts | decided | `D.wall.onWall` | `wall:onwall` | Each act: its length per depth, its line (Fun · Expert), Calm's still, its media record (Edit ›); Act 3 · the new grid (On · Off); Act 4 · Today shows (photo · today's city · both); then The time slider (its four stops). |
| The map uses | decided | `D.wall.onWall` | `wall:onwall` | Today's streets, Today's shore, Where they stand today, the Baixa from the painter's eye, Tinoco's plan of 1650 draped (cue Button; Expert only): counted as one group in the budget. Their look picks are design cells: Playful picks the chalk looks (5.2). |
| Caption anchors | decided | `D.wall.captions` | `wall:captions` | An accordion: each printed caption's place and spot (the Lab's two are stand-ins). |
| Under the river (Fun) | decided | `D.wall.underRiver` | `wall:underriver` | On · Off: pointing the phone down past the river line opens the water. |
| Budget | decided | `D.wall.budget` | `wall:onwall` | The value and its meter. |
| Everything on this wall [V] | decided |  | `wall:all` | A view: every use, its cost against the budget. |

##### 3.1.6 · Questions [I]

*the bank of questions about several places*

Read by the quiz rally, Guess the year and Knowledge Check blocks. One question record with its Kind (one WallQuestion), the place's own questions included (3.3.7).

- **Owner:** Play · **Status:** decided · **Block:** M7 · **Shown:** planned
- **Data:** `D.wall.questions`
- **Parts, in order:** `wall:questions` Questions
- **Unity:** WallQuestion (one record, its Kind)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Each question (list) | decided | `D.wall.questions` | `wall:questions` | In place: its answer (a place or a section), its choices, its explanation, Fun · Expert, every language, Shown. |
| Kind Where today | decided | `D.wall.questions` | `wall:questions` | Its answers are today's spots: Its spots (each spot's name in every language and its picker) and + Add a spot (named after the nearest named place). |
| Kind Year | decided | `D.wall.questions` | `wall:questions` | The question, It shows, The explanation, Shown: Guess the year asks it. |

##### 3.1.7 · Georeference [D]

*where the wall is in the city: the site, the control points, the fit, the old plans*

The control points tie the wall to the city map; the old plans and the ring of Lisbon read it.

- **Owner:** The map · **Status:** decided · **Block:** M9 · **Shown:** planned
- **Data:** `D.wall.geo`
- **Parts, in order:** `wall:geo` Georeference (The map)
- **Unity:** Geo/Editor (the control points on the map)
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The site · Facing · Facing verified | decided | `D.wall.geo` | `wall:geo` | The museum's site and the compass direction a visitor looks in when facing the tiles; directions show only once Facing is verified. |
| The control points | decided | `D.wall.geo.points` | `wall:geo` | An accordion: each Confirm · Off, its error in metres and in tiles, its handle on the wall; Pick on the map (snapped to a building's corner or a street's line, Alt free; the arrows nudge a metre, Shift 10 m; one Undo step a pick or a burst). |
| The fit (read only) | decided |  | `wall:geo` | Passive: "Median 31 m · 90 % under 48 m · worst: …"; one straight stretch a section, joined (the 22 m panel's piecewise scale). |
| Proposals | decided | `D.wall.geo.refused` | `wall:geo` | Wikidata's items by a place's name and the point proposer's (the painting's ends and its river line each quarter, with today's shore), each Accept · Refuse; a refused one is kept. |
| The sections · The old plans (read only) | decided |  | `wall:geo` | Passive: each section's scale and eye; each old plan's points, fit and reach. |
| You are here · The way to the places (read only) | decided |  | `wall:geo` | Passive: the museum's spot from the wall's site, never GPS; "Facing not verified: directions hidden". |
| All of Lisbon around you | decided | `D.wall.geo.ring` | `wall:geo` | On · Off: with Today's city on the wall and Facing verified, the main places at the screen's edge where their arrows point (never at Calm nor at text L). |
| The tile size | later · M9 | `D.wall.geo` | `wall:geo` | One tile's size in cm: the scale the plans and the map read. *Note: Replaces GEO_RULES.tile_cm; designed in L9.* |

#### 3.2 · A zone [I]

*a shape with no card: a section of the wall or a find*

Opening a zone makes it current; while 3.2 is open the phone's wall draws the sections. The list's action Cut into N sections sits on the Zones heading.

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned · **A list:** Zones (zone, zones)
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
| Other shapes | decided |  | `pl:zones` | A line or a point, drawn with handles on the wall. |
| Its Media · On the wall | later · M14 |  | `pl:zones` | A zone's own media and its Media here. |

#### 3.3 · A POI [I]

*one place: its identity, position, marker look, media, on the wall, card and guide script*

The POIs list holds only points with a card; a point with no card is a zone. A POI opens on its sections 3.3.1-3.3.7, collapsed.

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** built (part) · **A list:** POIs (POI, POIs)
- **Data:** `D.wall.pois`, `pois[]`
- **Unity:** Wall/Editor/Places
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

##### 3.3.1 · Identity [I]

*what the place is, its facts, its interests and its linked places*

Its Interests row holds the roll-up from its blocks plus its own picks.

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
- **Data:** `D.wall.pois`, `D.poi.solemn`
- **Parts, in order:** `m3:solemn` Solemn point (Lab: `m3`) · `pl:cats` What it is · `pl:keywords` Keywords · `tags:place` Shown · `pl:facts` Its facts (Lab: `pl:facts`, `m5`) · `pl:links` Linked places
- **Unity:** Marker Style › Category, Hierarchy Level; Outline › status; Summary & Keywords
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** The old 3.3.10 Lenses folded in (P6).
- **Never owns:** the tables (→ 2.1, 2.2, 2.4); its marker's look (→ 3.3.3)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Solemn point | decided | `D.poi.solemn` | `m3:solemn` | A solemn place: the guide's manner and the wall's play quiet down there. |
| Name and summary | decided | `pois[].name` | `pl:cats` | In every language. |
| What it is | decided | `D.wall.pois` | `pl:cats` | Category and Also (up to 2, one Undo step each), Level, Condition, Built. |
| Today | decided | `D.wall.pois.today` | `pl:cats` | Where it stands today (Pick on the map · Pick on the wall · Confirm the nearest open-data feature · Same as painted; Standing · In part · Gone) and Its name today. |
| Lost in | decided | `D.wall.pois` | `pl:cats` | Beside Built; proposed from the scene's year when Today is Gone, with a read-only presence line. |
| Keywords | decided | `D.wall.pois.keywords` | `pl:keywords` | Every language; the search reads them with 8.2's synonym groups. |
| Shown | decided | `D.wall.pois.tags` | `tags:place` | The place's tags: its audiences and Never (its importance is its level's rank). |
| Its facts | decided | `D.wall.pois.facts` | `pl:facts` | People (each with a role), Style, Function, Motifs: pickers from 8.2. |
| Interests | decided | `D.wall.pois.facts` | `pl:facts` | The roll-up of its blocks' interests plus its own picks (8.2, kind Interest). |
| Linked places | decided | `D.wall.pois.links` | `pl:links` | The author's links and the code's top 3 proposals, each with its reason and strength: Confirm · Edit the why · Hide; n more, weaker; + Link a place. |
| Readiness | later · M3 |  | `pl:cats` | Ready · Coming soon. *Note: Designed in L3.* |
| Takes part | decided |  | `pl:cats` | In search, the minimap and pointers. |

##### 3.3.2 · Position and shape [I]

*position, facing, the Verified lock, region shapes, its painted spot*

Drawn with handles in the Scene view.

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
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

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
- **Data:** `poi.world.point_style`, `D.wall.pois[].world.tap`, `badge_category`, `has_custom_symbol`
- **Parts, in order:** `pl:look` Marker look
- **Unity:** Marker Style › Use Custom Symbol; Badge Style
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Layers · point look · region look per shape | decided | `poi.world` | `pl:look` | Over its level's. |
| On tap | decided | `D.wall.pois[].world.tap` | `pl:look` | The recipe a tap on this place opens (1.3.5's recipes): its level's by default. |
| On tap › Marker with a model or region | decided | `D.wall.pois[].world.tapMarker` | `pl:look` | Show · Small dot · Hide while On tap is open on this place (with a model or a region); empty: the wall's (1.3.5 › Compose). |
| Label look | later · M3 |  | `pl:look` | A pick of 2.3's label looks. *Note: Designed in L3.* |
| Badge category and custom symbol | Unity-only · M3 | `badge_category` | `pl:look` | A pick from 2.4's symbols. |

##### 3.3.4 · Media [I]

*this place's media, each a link to the block that shows it, each file with its record*

A view: it edits nothing of its own. Each record's home is 5.1; each block's media is edited in its block (3.3.6). Make in 5.1 ›

- **Owner:** The card · **Status:** decided · **Block:** M3 · **Shown:** planned
- **Data:** `D.media`, `D.poi.card`, `D.authoring.jobs`
- **Parts, in order:** `pl:mediarefs` The place's media · `pl:make` + Make media (Services)
- **Unity:** the Media Library window
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** P21.

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The place's media [V] | decided |  | `pl:mediarefs` | Each media block a link to its foldout on 3.3.6. |
| + Make media (button) | decided |  | `pl:make` | The flow in one foldout: kind, source and generator (Code look · Stock · Upload · Blender · Capture · Generate), the quote line, Generate → a job card, Add the files → Draft takes. |
| Add · Move up | later · M14 |  | `pl:mediarefs` | Move a component up to the wall when a second place uses it (one Undo step, offered, never automatic). |

##### 3.3.5 · On the wall [I]

*this place's Media here on the wall*

Each use's placement is drawn in the Scene view.

- **Owner:** The wall · **Status:** decided · **Block:** M3 · **Shown:** planned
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

- **Owner:** The card · **Status:** decided · **Block:** M3 · M6 · M12 · **Shown:** planned · **Was:** 3.3.7
- **Data:** `D.poi.card`, `D.poi.story`, `D.poi.hero`, `place.learnMore`, `pois[].card`, `BlockInstanceData`
- **Parts, in order:** `m0` Sections and starter (M3) · `mcard` The blocks (M3) · `pl:stories` Its Stories section (M6; Stories and moments) · `pl:learnmore` Learn more (M12; Feedback)
- **Unity:** Card Content, CardStarter.cs, ComposedBlock.cs, ElementPreview.cs, ElementRowEditor.cs; LearnMoreBlockView
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Never owns:** kinds' defaults and card-part looks (→ 4.3, 4.4); media looks (→ 5.2); templates (→ 4.5); a file's caption, credit, licence (→ 5.1); questions (→ 3.3.7, 3.1.6)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Sections hidden on this card · Card starter | decided | `D.poi.card` | `m0` | Apply a starter (4.5); copied, then its own. |
| The blocks (list) | decided | `D.poi.card` | `mcard` | In order, each a foldout: its content first, its picks and declared properties (variant, display, emphasis, Component Overrides, Row options, row motion and tap). A place picks a named look, never a per-place override. |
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
| A Knowledge Check's picks | later · M12 |  | `mcard` | From its place's bank or the wall's (3.3.7, 3.1.6). |
| The Sources block | later · M12 |  | `mcard` | The place's sources on the card. |
| The card's warnings (read only) | decided |  | `mcard` | Passive: what is missing on this card. |

##### 3.3.7 · Guide script [I]

*the place's tour, its questions, game words, jokes and the tour's end here*

Any value keyed by a place is here, never in the Guide tab. Each step's words are cells (Language · Audience).

- **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned · **Was:** 3.3.8
- **Data:** `D.tour.guideSteps`, `D.tour.tours`, `D.tour.tourQ`, `D.tour.tourGuess`, `D.tour.tourWord`, `D.tour.tourFind`, `D.tour.ptJokes`, `D.guide.teBlock`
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
| Jokes · remarks · Suggested questions | decided | `D.tour.ptJokes` | `m3` | About this place. |
| The tour's end here | decided | `D.guide.teBlock` | `s7end:here` | Its end block; its picks are the place's Linked places (3.3.1). |
| The tour's end's own questions | later · M5 |  | `s7end:here` | For this place. *Note: Designed in L5.* |

### Tab 4 · Detail Card

**Block:** M1 · M12 · **Shown:** built (part)

> The design every card and page follows. A place's blocks and words are in Places › its POI › Card.

Setting up a card, in order: 4.3 Blocks (elements and their named styles, the block layouts made of them, then each block's own options, preview and page); 4.1 Card and 4.2 Sections (how the card opens and looks, and its chapters); 4.4 Motion and card effects and 4.6 Card Controls (movement and the parts around the content); then Places › 3.3.6 Card (a place's blocks and their pages' content). Opening any part shows it on the phone.

#### 4.1 · Card [D]

*how the sheet opens and looks, the next card's peek, the mini player*

The card's default-look picks (the sheet and top band) are design cells (Style · Mode).

- **Owner:** The card · **Status:** decided · **Block:** M1 · M12 · **Shown:** built
- **Data:** `D.card.cardCfg`, `container`, `navigation.layout`, `accordion_one_open`
- **Parts, in order:** `s1` Card (M1) · `s1snd` Sound (M2)
- **Unity:** Card Container; Navigation › Shape › Layout
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Sheet | decided | `D.card.cardCfg` | `s1` | Enable, opens at, half max, full, tap outside, the phone's Back. |
| Card layout | decided | `D.card.cardCfg` | `s1` | Scroll · Accordion, Open one at a time, top band, swipe strips. |
| Next card peek | decided | `D.card.cardCfg` | `s1` | At Peek a chip names the next place in the wall's order; a tap opens its card at Half. |
| Mini player | decided | `D.card.cardCfg` | `s1` | Its look, resume, keep audio. |
| Look | decided | `D.card.cardCfg` | `s1` | The sheet and top band picks. |
| Sound | decided |  | `s1snd` | Which Cue (1.4) the card plays on each card event. |

#### 4.2 · Sections [D]

*the card's chapters, one per Navigation Bar item*

- **Owner:** The card · **Status:** decided · **Block:** M1 · M12 · **Shown:** built
- **Data:** `D.card.secCfg`, `D.card.sections`, `sections`, `navigation.bar.items`, `families`, `block_order`, `group_by`
- **Parts, in order:** `s2` Sections (M1)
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

- **Owner:** The card · **Status:** decided · **Block:** M1 · M12 · **Shown:** built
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
| In the world | decided | `D.card.blockDefs` | `s3` | Each kind's default stage and the allowed ones (Inline: Out of the wall, the default · In the balloon), with its ▶ on the wall. |
| Quick Facts › Its life line | decided | `D.card.blockDefs` | `s3` | Shown · Hidden. |
| Today Map › Show it on the wall | decided | `D.card.blockDefs` | `s3` | On · Off; the map reads its place's name and spot from 3.3.1 › Today; Directions hands off to Go see it. |
| Related › Points from | decided | `D.card.blockDefs` | `s3` | Linked (the place's Linked places) · Nearest. |
| Learn more | decided | `D.card.blockDefs` | `s3` | The kind `learn_more` (family Visit): Look (Rows · Chips) and its Label; it reads the place's Learn more; a card holding it keeps its foot's links out. |
| Was this useful? | decided | `D.card.blockDefs` | `s3` | The kind `feedback`: thumbs or stars under a block. *Note: Renamed from "Feedback" (P7); the key is unchanged.* |
| The guide on a card | decided | `D.guide.heroButton` | `n:guideon` | The Header's Start the guide and the Guide block. |
| Place in AR's default distance and height | later · M12 |  | `s3` | A model's real size is its component's; a showing's scale its Media here. *Note: Designed in L12.* |

#### 4.4 · Motion and card effects [D]

*how parts move and shine: motions, interactions, card effects*

The default card-effect picks (the card's edge and its light) are design cells (Style · Mode): Playful's Doodle is Playful's cell.

- **Owner:** The card · **Status:** decided · **Block:** M12 · **Shown:** planned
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
| Look assets | decided | `D.blocks.motions` | `s4` | Imported animation files, edge strips, divider pictures. *Note: Settled from the code: an imported animation is a motion of type imported (D.blocks.motions); edge strips and dividers are the effects' (D.blocks.effects).* |
| The default card-effect picks | decided | `D.blocks.effects` | `s4` | The card's edge and its light. |

#### 4.5 · Templates [D]

*the card starters a place applies (copied)*

Copied, never linked; each shows Picked in.

- **Owner:** The card · **Status:** decided · **Block:** M1 · M12 · **Shown:** built (part)
- **Data:** `block_templates`
- **Parts, in order:** `tpl:starters` Card starters (M12) · `tpl:blocks` Block templates (new; Unity-only; M1) · `tpl:pages` Page templates (new; later; M12)
- **Unity:** BlockTemplates.cs, CardStarters.cs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Card starters (list) | decided | `STARTERS (code)` | `tpl:starters` | Copied onto a place's card, then its own. |
| Block templates | Unity-only · M1 | `block_templates` | `tpl:blocks` | Unity has them (drawn inside the Block Library). |
| Page templates | later · M12 |  | `tpl:pages` | For experience pages. *Note: Designed in L12.* |

#### 4.6 · Card Controls [D]

*the parts around the content: bar, top bar, page chrome, locate button*

Each card-only part as one foldout: options, declared properties, Aa, demo.

- **Owner:** The card · **Status:** decided · **Block:** M1 · M2.0 · M12 · **Shown:** built
- **Data:** `D.card.ctl`, `D.card.states`, `navigation`, `CardComponentSettings`, `strings`
- **Parts, in order:** `s5` Card Controls (M1)
- **Unity:** Navigation Bar, Locate Button, Card Components; Card Texts dissolves into each part's Aa
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Navigation bar · Section pager · Open Row · Expand Row | decided | `D.card.ctl` | `s5` | Expand Row shows 4.1's Open one at a time. The bar's look is the Navigation bar component's (1.2.4); the pager and the rows stay here. |
| Back · Breadcrumb · Top bar · Page chrome | decided | `D.card.ctl` | `s5` | Page chrome's Section dot; Hide on page chips by default. |
| Locate button · Sticky action | decided | `D.card.ctl` | `s5` | Locate's Style is a closed option. |
| Glossary popup · Term page · Contents sheet | decided | `D.card.ctl` | `s5` | Their words and look (a term's content is 8.2's). |
| Placed model chip · jump motion · Page foot · section opener · block frame | decided | `D.card.ctl` | `s5` | One part each. |
| Loading and states | decided | `D.card.states` | `s5` | The soon state and its page text, the mascot and AR scan states (the skeleton, tiles and spinner are 1.2's). |
| Hints [V] | decided | `D.card.hints` | `s5` | The guidance as the card shows it (a view). |
| Picture viewer · Video player | decided | `D.card.ctl` | `s5` | Their words and Shown (their look values are 5.2's). |
| Top bar buttons (item list) | later · M12 | `D.card.ctl` | `s5` | The card's top bar: close, settings…; each an action, its icon and words. *Item list: ActionRegistry, scope card.* *Note: Designed in L12.* |
| Sticky action | later · M12 | `D.card.ctl` | `s5` | The one action that stays at the card's foot (a pick from the actions). *Note: Designed in L12.* |

#### 4.7 · See it as [D]

*the lens settings: the interests a visitor picks on the card*

The lens settings; the list is 8.2's kind Interest; the chips offer only the interests the card's blocks carry.

- **Owner:** The card · **Status:** decided · **Block:** M12 · **Shown:** planned
- **Data:** `D.card.lensCfg`
- **Parts, in order:** `s8` See it as · `s8topics` The wall's interests
- **Unity:** Card/Editor/SeeItAs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Keeps the lens settings only (P6).

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Lenses | decided | `D.card.lensCfg` | `s8` | On · Off, the minimum interests, on the story page too, shown from. |
| The wall's interests → 8.2 | decided |  | `s8topics` | Passive: read from 8.2 (kind Interest). |

#### 4.8 · Test [R] LAB

*Editor tools, never in the app: the demo card*

Editor tools, never in the app.

- **Owner:** Lab only (never built in Unity) · **Status:** decided · **Block:** none · **Shown:** LAB · **Was:** 4.0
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

**Block:** M2 · **Shown:** built (part)

> All the wall's media, one record each, the media looks, and the packs, credits and authoring rules. A record is edited here; its uses name it.

Help, not a section: the Kinds and cues reference (what each kind can be and do) opens from every Add… menu.

#### 5.1 · All media [I]

*every record, the one home of each, with its audits*

- **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** planned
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
| Group by home · chips · search | later · M14 |  | `ml:all` | Type, review, Unused, AI-made, licence. |
| Bulk review and licence | later · M14 |  | `ml:all` | Many records at once. |

#### 5.2 · Media looks [D]

*each media kind's named looks, In a card and On the wall*

Values inside a look never vary by any option; a style changes the default-look picks (design cells). Each look has its Calm, Reduced, still, cost and cue.

- **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** planned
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
| The video player's options | later · M6 |  | `eg:Media` | Its look values. *Note: Designed in L6.* |
| The wall reveal's looks · the sound of the place's look | later · M3 |  | `lk:looks` | Two look families. *Note: Designed in L3.* |
| Each media kind's default look pick | later · M3 |  | `lk:looks` | In a card and On the wall: design cells (Style · Mode). *Note: Designed in L3.* |
| Wall Life parts (read only) | decided |  | `lk:looks` | The looks Wall Life plays on the wall (glints, shimmer, reveals): the wall's own, read here. |

#### 5.3 · Framework stock [R]

*the framework's stock media, read only*

Unity has it (CardDefaultMedia); the Lab only planned it.

- **Owner:** Services · **Status:** Unity-only · **Block:** M2 · **Shown:** built
- **Data:** `CardMediaLibrary`
- **Parts, in order:** `lib:stock` Framework stock (new; Unity-only)
- **Unity:** CardDefaultMedia.cs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The framework's stock media | Unity-only · M2 | `CardMediaLibrary` | `lib:stock` | Read only. |

#### 5.4 · Wall Kits [R]

*sets of looks and uses copied onto a wall*

- **Owner:** Services · **Status:** later · **Block:** M14 · **Shown:** later
- **Parts, in order:** `lib:kits` Wall Kits (new; later)
- **Unity:** WallKit
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The framework's kits | later · M14 |  | `lib:kits` | Read only. |
| The wall's own kits | later · M14 |  | `lib:kits` | Copied, never linked. |

#### 5.5 · Packs [R]

*what each pack holds and the pack meter*

- **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** planned
- **Data:** `D.app.packs`
- **Parts, in order:** `ml:packs` Packs · `ml:offer` What is offered before the visit
- **Unity:** Services/Editor/Packs
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The packs (list) | decided | `D.app.packs` | `ml:packs` | Essential, Showcase…: what each holds (by each asset's pack tier) and its size. |
| What is offered before the visit | decided | `D.app.packs.offer` | `ml:offer` | On the museum's Wi-Fi. |

#### 5.6 · Labels, credits and partners [R]

*the label rules, the partners, the credits page*

The rule is fixed today: a reconstruction's label, the AI mark.

- **Owner:** Services · **Status:** later · **Block:** M14 · **Shown:** later
- **Parts, in order:** `lib:credits` Labels, credits and partners (new; later)
- **Unity:** Services/Editor/Credits
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The label rules | later · M14 |  | `lib:credits` | When the Reconstruction label and the AI disclosure show. |
| The partners | later · M14 |  | `lib:credits` | Name, logo, reuse terms. |
| The credits page's contents | later · M14 |  | `lib:credits` | Computed from the records and the partners. |

#### 5.7 · Authoring [R]

*generation jobs, providers, caps and spend*

Providers, caps and spend are account-wide. Keys are never in the Editor.

- **Owner:** Services · **Status:** decided · **Block:** M14 · **Shown:** planned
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

- **Owner:** Routes and suggestions · **Status:** decided · **Block:** M6 · M7 · M10 · **Shown:** planned
- **Data:** `D.wall.routeRules`, `D.wall.gameRules`, `D.wall.suggest`, `D.wall.storyRules`
- **Parts, in order:** `exp:shared` Routes (M10) · `exp:gamerules` Games (M7; Play) · `exp:suggest` Suggestions (M10) · `exp:storyrules` Stories (M6; Stories and moments)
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
| Route flexibility (read only) | decided |  | `exp:shared` | How far a route bends to the visitor (ROUTE_FLEX), read only. |
| The shelf (read only) | decided |  | `exp:storyrules` | The shelf's teasers as Audience × Depth cells (SHELF_RULES), read only. |
| Each game kind's rules (read only) | decided |  | `exp:gamerules` | PUZZLE_FORMS, RALLY_RULES, SORT_RULES, HUNT_RULES, YEAR_RULES, PAIR_RULES, WQ_RULES, read only. |

#### 6.1 · Routes [I]

*routes across places: who leads, stops, the plan per depth*

The items are the routes, the automatic "A tour of the wall" first; the visitor's own route is a read-only item after them.

- **Owner:** Routes and suggestions · **Status:** decided · **Block:** M10 · **Shown:** planned · **A list:** Routes (route, routes)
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

- **Owner:** Play · **Status:** decided · **Block:** M7 · **Shown:** planned · **A list:** Games (game, games)
- **Data:** `D.wall.games`, `D.wall.medals`, `D.wall.challenge`
- **Parts, in order:** `exp:games` Games (Lab: `exp:game`) · `exp:game` A game · `exp:challenge` The month's challenge
- **Unity:** WallGame, WallHunt, FindRule, WallPuzzle, PuzzlePlan, WallQuest, QuestClue, QuizRally, SortPlan, YearScoreRule, GuessYearView, MedalRule
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** P11, editor.md §8 #5.
- **Never owns:** questions (→ 3.3.7 one place, 3.1.6 several); hunt zones (→ 3.2); the tour's pacing (→ 7.3); the defaults of a kind (→ 6.0); the Album screen (→ 1.3)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Games (item list) | decided | `D.wall.games` | `exp:games` | The wall's games, in order: each a kind from the registry with its rules, its page and icon. The default list: Find it on the wall, Put the tiles back, Azu's lost tiles, Quiz rally, Timeline sort, Guess the year, Which came first?. *Item list: GameKindRegistry, scope place.* |
| Medals | decided | `D.wall.medals` | `exp:game` | An accordion in place: name, icon, Counts, Facet, Value, How many, the locked hint, + Add, the passive checks; a medal's art is code. |
| The month's challenge | decided | `D.wall.challenge` | `exp:challenge` | On · Off, its words, its goal and how many, From, To, its prize, Today's code at the desk, Try. |
| Expert's quest | later · M7 |  | `exp:game` | "The merchant's lost letter" (optional). *Note: Designed in L7.* |
| Written hunts | later · M7 |  | `exp:game` | Beside the automatic one; places as finds. *Note: Designed in L7.* |
| Each game's page and icon | later · M7 |  | `exp:game` | Its page of blocks. *Note: Designed in L7.* |
| Its Media | later · M14 |  | `exp:game` | `media/games/<game>/`. |

#### 6.3 · Moments [I]

*shows and journeys: named orders of existing Media here*

Acts and a scene's parts are read by reference, never copied. A journey's stops are picked from 3.1.4.

- **Owner:** Stories and moments · **Status:** decided · **Block:** M6 · **Shown:** planned · **A list:** Moments (moment, moments)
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
| A day in 1700 | later · M6 | `D.wall.moments` | `exp:moment` | A show along The day (its Along data only so far). *Note: Designed in L6.* |
| How one starts: a date | later · M6 |  | `exp:moment` | A moment that starts on its date. *Note: Designed in L6.* |

#### 6.4 · Stories [I]

*stories across places, and every card's story: kind, hook, beats, end*

One Story record on beats (When + Where + What), read by one function. The first row lists every card's story, read only.

- **Owner:** Stories and moments · **Status:** decided · **Block:** M6 · **Shown:** planned · **A list:** Stories (story, stories)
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

**Block:** M5 · **Shown:** planned

> The mascot and everything it says or does on its own. What it says about one place is in Places › that POI › Guide script.

Any value keyed by a place is not the Guide's: it lives in Places › the POI › Guide script, shown here read only with Edit ›.

#### 7.0 · Media [I]

*the guide's music tracks and voice files, each with its record*

Their records are Library › 5.1's today.

- **Owner:** The guide · **Status:** later · **Block:** M14 · **Shown:** later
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

- **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned
- **Data:** `D.guide`
- **Unity:** GuideConfig, GuideVoiceSettings
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook
- **Note (for the developer):** Split into numbered sections (P19).

##### 7.1.1 · Who and look [D]

*who it is, its character, its 3D model and props*

- **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned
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
| Seasonal looks | later · M5 |  | `gt:look` | And when they apply. *Note: Designed in L5.* |
| Its portrait in the action bar · the Mascot peek | later · M5 |  | `gt:look` | The mascot on any screen. *Note: Designed in L5.* |

##### 7.1.2 · Voice and guide [D]

*its voice and who may hear which, its speed, the answers, the music under it*

- **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned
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

- **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned
- **Data:** `D.guide`
- **Parts, in order:** `gt:speech` Speech on screen · `s7cap` Captions (Lab: `s7cap`, `set:guide.captions`)
- **Unity:** Guide/Editor/Captions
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

- **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned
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

- **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned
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

- **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned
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

- **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned
- **Data:** `D.guide`, `D.tour.tours`, `D.app.effectPolicy.tour`
- **Parts, in order:** `gt1:rules` The tour's fixed rules (Lab: `gt1`) · `s7auto` Tour from the card · `s7more` Tell me more · `s7focus` Focus · `s7move` The tour's movement · `s7dock` Guide panel (Lab: `s7dock`, `s7tour`) · `gt:ways` Ways in (Lab: `gt:ways`, `s7gbtn`, `s7hero`, `s7resume`) · `gt:world` In the world · `s7end` The tour's end · `gt:stories` Stories (Stories and moments)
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
| The ✦ menu (item list) | later · M5 | `D.guide` | `gt:ways` | The ✦ menu's actions, grouped Play ›, Through time ›, Watch ›; today's order the default. Pins and conditions live in each action (pin, offers). *Item list: ActionRegistry, scope guide.* *Note: Designed in L5; the key is set then.* |
| In the world | decided | `D.guide` | `gt:world` | Where the tour plays (On the wall, the default with the camera · In the card) and the balloon's size per stage. |
| During a tour: the rest of the wall | decided | `D.app.effectPolicy.tour` | `gt:world` | Dimmed (the default: the told place in the spotlight) · As is. *Note: Moved from 1.5 Policy (P12); its data key stays.* |
| Where to stand → 3.1.3 | decided |  | `gt:world` | Passive: as a tour starts on the wall, the pill names the safe standing spot whose reach holds the place (3.1.3), once a spot a visit. |
| The tour balloon's sizes (read only) | decided |  | `gt:world` | Read only: the Bead, Caption and Panel sizes, the string, the spring. |
| The tour's end | decided | `D.guide` | `s7end` | The end line and the scroll to the showcase; its rules and templates' words. |
| What next? → 1.9.1 | decided |  | `s7end` | Reference to 1.3 › What next?, where its sections live. *Note: P10.* |
| Stories (Aa) | decided | `D.words.tx` | `gt:stories` | The story words: the kinds, People say, Look up, Another story here, the offer (Aa). |

#### 7.3 · Games on the tour [D]

*the tour's pacing of its games: the quiz, Don't say it!, Find it on the wall, the breather*

The tour's pacing of its games. Guess the year is 6.2's game with an On the tour mode; the quiz rally's Along a route is 6.2's. These rows vary by Audience, and At most a tour by Depth (cells).

- **Owner:** The guide · **Status:** decided · **Block:** M7 · **Shown:** planned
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

- **Owner:** The guide · **Status:** decided · **Block:** M5 · **Shown:** planned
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
| Azu the mascot | decided | `D.guidance` | `gt4` | Whether the mascot joins the coach mark and the tips (a cell by Audience). |
| What's in view · Fun · sequences | decided | `D.guidance` | `gt4` | The one What's in view switch; joke picks and seasonal lines; How to use the card. |
| Lines no single place owns · the suggested next place | decided | `D.guidance` | `gt4` | Wall-wide or zone remarks; the mascot's suggestion (What next? opens it). |
| Azu's offers | decided | `D.wall.offers` | `exp:offers` | How often (Rarely · Sometimes · Off) for every unprompted offer (the ambient offer's moment, a look suggestion, the in-tour asks); the asks with their moments (passive); their words (Aa). |
| First pages → 1.3 | decided | `D.guidance.kinds` | `gt4` | Reference to 1.3 › Onboarding (Edit in App ›). |
| The coach mark | later · M5 |  | `gt4` | The coach mark's look and moments. *Note: Designed in L5.* |

#### 7.5 · Ask the mascot [D]

*the visitor's questions: what the visitor sees, what the mascot reads, the engine*

For the pilot, Ask runs with real AI on the developer's own device: the key is pasted once in a development-build-only field and kept in the device's secure storage; never in the build or in git.

- **Owner:** The guide · **Status:** decided · **Block:** M5 · M15 · **Shown:** planned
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
| The development key field **DEV** | Unity-only · M5 |  | `s7agent` | Development builds only: the key pasted once on the device, kept in its secure storage. |
| Names on the points **LAB** | decided | `LAB` | `s7ask` | Lab-only names on the wall's points for Ask. |
| The Ask service | Unity-only · M15 |  | `s7ask` | The proxy that holds the model key; the dev-build key field until then. |

#### 7.6 · Test [R] LAB

*Editor tools, never in the app: the Lab's wall, the voice test, a simulated visit*

Last in the tab. Start the app and the clock are the preview bar's (0.4).

- **Owner:** Lab only (never built in Unity) · **Status:** decided · **Block:** none · **Shown:** LAB
- **Data:** `LAB`, `ui`
- **Parts, in order:** `gt0` Test (LAB) · `s7vtest` Voice test (LAB) · `guide:json` The guide's json box (LAB)
- **Unity:** none: each section's Test sub-foldout
- **Test:** the Lab's own (never in Unity)

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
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

- **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** planned
- **Data:** `D.wall.langs`
- **Parts, in order:** `w1` Languages
- **Unity:** LanguageService; card_settings.languages; Unity Localization
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| The languages (list) | decided | `D.wall.langs` | `w1` | Locales, fallback, another region; Opens in (a reference to 1.1 The visitor's defaults). |
| Ready for visitors (read only) | decided |  | `w1` | Read only: words, voice coverage, grammar pack. |
| Ready for visitors: alt text and captions | decided |  | `w1` | N of M. |

#### 8.2 · Terms [D]

*the glossary, the search's synonyms and the facts vocabulary, one list*

Each term has a Kind; the interests (kind Interest) are the wall's interests, read by 3.3.1, 4.7, 6.1 and 2.6.

- **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** built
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

- **Owner:** Services · **Status:** decided · **Block:** M2 · **Shown:** built
- **Data:** `D.words.tx`
- **Parts, in order:** `w3` Texts check
- **Unity:** CardStrings.asset; Unity Localization tables
- **Test:** its Test sub-foldout (DomainTest) and each row's demo hook

| Row | Status | Data | Part | What it is |
|---|---|---|---|---|
| Every visitor word [V] | decided | `D.words.tx` | `w3` | Interface, content, words inside components, questions, jokes, audience words, the hero's title, Open Row words, interest names: with Lives in and Go to. |
| Filters | decided | `ui` | `w3` | Missing a language, Empty, Interface, Content, Media, New, Retired, App texts. |
| Export · import (button) **DEV** | decided |  | `w3` | For translators. |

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

### 4.10 · The Lab's TODO lines, retagged

Each TODO line of the Lab's `tree.js` with the round it named (rounds that will not run) and what it is now: a row of this tree, with its status and block, or a retired entry (4.9).

| Lab node | The Lab's TODO | Its round | Now |
|---|---|---|---|
| 1.1 | What an audience changes (V8): its own values across the wall | P3.5b | retired: What an audience changes (V8) · What a theme changes (V9) · What a visit length changes (V11) |
| 1.1 | What a visit length changes (V11) | P3.5b | retired: What an audience changes (V8) · What a theme changes (V9) · What a visit length changes (V11) |
| 1.1 | Interests: the emphasis rule (glow and ★ on markers, first among pointers) | P4 | retired: Interests: the emphasis rule |
| 1.2 | What a theme changes (V9): Premium's or Playful's own values across the wall | P3.5b | retired: What an audience changes (V8) · What a theme changes (V9) · What a visit length changes (V11) |
| 1.2 | Playful's doodles in UI icons (W's kids kit) | P4 | 1.2.3 › Playful's doodles in UI icons (later · M15) |
| 1.2 | The action bar's look | P4 | 1.3.4 › Action bar › Fill · Labels · Shape (decided) |
| 1.3 | Main AR screen: the Mini player's place | P6 | 1.3.4 › The Mini player's place (decided) |
| 1.3 | Explore menu: Games and Moments, the order by audience, Longest tour | after P6 | app.screens.explore-menu.games-the-order-by-audience |
| 1.3 | Album: the Collection games (6.2) | after P6 | retired: Collections (6.2), Album: the Collection games (1.3), a Collection's reward (6.0) |
| 1.3 | Settings and You: Downloads, Detail level, Sound of the place, hand gestures | after P6 | 1.3.3 › Downloads (decided) |
| 1.4 | UI sounds, the look assets | P4 | 1.4 › UI sounds (decided) |
| 1.4 | Feedback events: a named event, its haptic and sound | P4 | 1.4 › Cues (decided) |
| 1.4 | The audio mix: the voice ducks music and the sound of the place | P4 | 1.4 › The audio mix (decided) |
| 1.5 | Device tier, battery saver, the budget rules | Unity | 1.5 › Device tier, battery saver, the budget rules (Unity-only · M2) |
| 1.5 | The second reviewer | after the merge | 1.5 › The second reviewer (later · M14) |
| 1.5 | The pack tier budgets and the Wi-Fi rule | after the merge | 1.5 › The pack tier budgets and the Wi-Fi rule (decided) |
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
| 2.4 | Symbols: the wall's set and the outline ring sprites | P4 | 2.4 › Symbols (Unity-only · M3) |
| 2.6 | Voice indicator | P4 | 2.6 › Voice indicator (later · M10) |
| 2.6 | Minimap: size, projection, bounds | P4 | 2.6 › Minimap: size, projection, bounds (later · M10) |
| 2.7 | The simulated alignment error | P4 | retired: 2.7 Test |
| 2.7 | Notes on the Style and Precision views | P4 | retired: 2.7 Test |
| 3.1 | Name and config | P4 | 3.1.1 › Name and config (decided) |
| 3.1 | Tracking: map, reference photo, QR code, fine-lock photos | Unity | 3.1.2 › The Immersal map, reference photo, QR code, fine-lock photos (Unity-only · M3) |
| 3.1 | The measured alignment error and field-test results | Unity | 3.1.2 › The measured alignment error and field-test results (Unity-only · M3) |
| 3.1 | Quieter overrides (quiet hours) | Unity | 3.1.1 › Quiet hours (quieter than 1.5) (decided) |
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
| 3.3.7 | Media here cells and their links | P4.0 | 3.3.6 › Media here cells (later · M3) |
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
