# A1 · Editor index audit · the merged Lab's current Editor (B)

Auditor A1, 2026-11-17. Read only. Audited against `lab_src/EDITOR_INDEX.md` v1 (the tree §0, the rule §1, the decision tree §3, the tables §4, the inventory §5.1) and `_4.2_Lab_Merge_Plan.md` §5 call 19.

**Scope:** every tab, foldout, sub-foldout and row the Lab's Editor draws today, from `src/editor/*.js`, `src/guidance/editor.js` and every module that adds rows through the Editor's extension points: `edCard.html` (35 modules), `edMarker.html` (13), `edGuide.html` (6), `appProfiles.html`, `appAudienceRows`, `ptool.html` (4), `txPanel.html`, `renderEditor.tab`. Found with a grep of `on("ed…`, `on("app…`, `on("ptool.html"`, plus an extraction of every `fo(`, `comp(`, `row(`, `prow(` call (711 calls). Cross-checked with `tools/review/inventory.json` (2026-11-17 15:04; 463 foldouts).

**Paths:** `file:line` is under `lab_src/src/` unless it says otherwise. `inv` is `tools/review/inventory.json`.

**How each item was judged:**
1. I ran it through §3's questions in order, as written, and wrote down the first **yes** (Q1-Q10) and the node it gives.
2. I compared that with the §4 table and the §5.1 inventory row.

Rows that share one verdict are listed together in one item. A row that lands somewhere else is split out as its own item.

**Status key:**
- **OK**: the tree and the tables agree.
- **MISSING**: no node fits.
- **AMBIGUOUS**: the tree allows two or more nodes.
- **MISPLACED**: the index puts it where the ownership rule (§1) says it does not belong.
- **CONFLICT**: the index's tables or inventory and its decision tree disagree.

"B today" notes where B draws the thing now, when that differs from the target. A difference in B alone does not change the status.

---

## A · Coverage table

### A.0 · Outside the tabs (the Editor's chrome and the Lab's stand-ins)

| # | Item (its rows) | file:line | Tree lands on | Index tables / inventory | Status | Note |
|---|---|---|---|---|---|---|
| 1 | Undo / Redo (buttons, Ctrl+Z / Ctrl+Y) | `page/page.html:23`; `editor/shell.js:26-41` | No question fits: Q1-Q10 are about app content | §0 "Outside the tabs: … Undo / Redo" | CONFLICT | §0 has the node, but the tree cannot reach it |
| 2 | Profile bar: Look, Mode, Audience, Time, Text, Motion, Language | `editor/kit.js:98-123` | Q2 (the visitor chooses it) → App › Screens › Settings and You | §0 "the profile bar (the visitor's profile, a Lab stand-in)" outside the tabs | CONFLICT | Q2 fires before Q3, so a Lab stand-in for `P` is sent to an app screen |
| 3 | Preview bar: Focus, Phone language, Phone Reduce Motion | `phone/preview-bar.js:10-24` | Q3 → "the owning tab's Preview & Test", but no tab owns it | §0 "the phone's preview bar (LAB ONLY)" | CONFLICT | Q3 assumes one owning tab |
| 4 | Preview bar, added by modules: Start the app, Later launch; Device (phone / tablet); Camera; Wall (Ribeira / Belém) | `guidance/editor.js:963`; `screen/device.js:31`; `screen/explore.js:22`; `world/markers.js:21` | as #3 | as #3 | CONFLICT | as #3 |
| 5 | The preview bar's own words (`pbar_label`, `pbar_focus`… owned by `s0bar`) | `core/words.js:30-35` | Q3 (Lab tool) and Q4 (word) both say yes; Q3 wins by order | V1 "every word of the wall" lists them: `editor/words-tab.js:5` takes every TXO owner | AMBIGUOUS | Lab-only words show in the wall's Texts check and its translator export |
| 6 | Steps bar: 1 Define, 2 Compose, 3 Blocks, 4 The card, 5 A page | `page/page.html:7-11`; `editor/shell.js:119-126`; `editor/card-tab.js:95-98` | Q3, no owning tab | not in §0, §4 or §5.1 | MISSING | |
| 7 | Accordion bar: Collapse all; One section open at a time | `editor/accordion.js:23-26, 35` | Q3, Editor-wide (card, global and guide tabs) | not in §0 or §4 | MISSING | |
| 8 | Detail Card's top: Open to level, Find a setting or part, the category chips | `editor/card-tab.js:11-12` | Q3, Editor-wide | §5.1 "Editor tools (every tab)", but no §0 or §4 node | MISSING | The inventory names a node the tree does not have |
| 9 | The Aa and Demo content toggles on each part (ownbar) | `editor/texts.js:32-36` | Q4 → on the element's foldout | §1.2 (UI word), 4.3 | OK | |
| 10 | Each tab's JSON box (card_settings; the point's card; wall level; guide) | `editor/card-tab.js:81`; `editor/marker-tab.js:48`; `editor/words-tab.js:61`; `editor/guide-tab.js:97` | (a view of the tab's own data) | §1.6 "Each tab's json box shows only what that tab stores" | OK | |
| 11 | file:// notice above every tab | `editor/shell.js:19-20` | not a row | – | OK | needs no node |
| 12 | "Setting up a card, in order" note | `editor/setup-note.js:3` | help, not a row | – | OK | It names "Specific Marker" and "Patterns": old words (D1) |

### A.1 · Global Scene (`editor/global-tab.js`)

| # | Item (its rows) | file:line | Tree lands on | Index tables / inventory | Status | Note |
|---|---|---|---|---|---|---|
| 13 | Labels, Text & Fonts (locked) | `global-tab.js:8` | Q10 every marker → Global Scene | 2.3; §5.1 → 2.3 | OK | B's sub-line says "the marker labels' words"; 2.3 never owns words |
| 14 | Marker (locked): "shape, icon and the category table" | `global-tab.js:8` | Q6 marker look → 2.4; its table: Q10 → Global Scene | 2.4 and 2.1; §5.1 → 2.4 only | OK | §5.1 should send the category table to 2.1 |
| 15 | Orientation (locked) | `global-tab.js:8` | Q10 → Global Scene | 2.5 | OK | |
| 16 | Badge, and its table (locked) | `global-tab.js:9` | Q6 / Q10 → Global Scene | 2.4 | OK | |
| 17 | Outline, and its levels (locked) | `global-tab.js:9` | Q6 / Q10 → Global Scene | 2.4 | OK | |
| 18 | Effects: glow, pulse, the marker effects, with their Test grid (locked) | `global-tab.js:9` | Q6 → 2.4 | 2.4 (DC28 word) | OK | |
| 19 | Hierarchy Levels (locked) | `global-tab.js:10` | Q10 → Global Scene | 2.2 | OK | |
| 20 | LOD, Zoom, Displacement (locked) | `global-tab.js:10-11` | Q10 → Global Scene | 2.5 | OK | |
| 21 | Select, Filter & Search: selection, search, filters, results, **minimap, voice**, keyword fields | `global-tab.js:11` | Q10: "every marker" (Global Scene) **or** "the screens around the wall" (App) | 2.6; 1.3 Main AR screen also owns "search, category filter" | AMBIGUOUS | The minimap and voice search have no node at all |
| 22 | › Synonym Groups (a link row to Terms) | `global-tab.js:4` | a reference to 8.2 | 2.6 → 8.2 | OK | |
| 23 | › Search box (component: options, Aa) | `global-tab.js:4`; `editor/texts.js:12` | Q6 "the UI components → App › Design system"; or Q10 → Global Scene; or App › Screens (Main AR, search) | 2.6 names it (`g:10s`) | AMBIGUOUS | three nodes |
| 24 | › Filters button (component: options, Aa) | `global-tab.js:4` | as #23 | 2.6 (`g:10f`) | AMBIGUOUS | three nodes |
| 25 | Onboarding hints › Wall hint (a link to the guide) | `global-tab.js:6` | a reference to 7.4 | §5.1 → 7.4 | OK | |

### A.2 · Places (B's Specific Marker: `editor/marker-tab.js` plus 12 modules)

| # | Item (its rows) | file:line | Tree lands on | Index tables / inventory | Status | Note |
|---|---|---|---|---|---|---|
| 26 | Marker (the select) | `marker-tab.js:33` | – | §5.1 "the Places tree" | OK | |
| 27 | Position & Visual (locked) | `marker-tab.js:33` | Q9 → Places; the look picks Q10 → 3.3.3 | 3.3.2, 3.3.3 | OK | |
| 28 | Labels (locked) | `marker-tab.js:33` | Q4 (the label's words = the POI's name → 3.3.1) or a label-style pick (3.3.3) | §5.1 lumps it with 3.3.2 and 3.3.3 | AMBIGUOUS | Unity has no per-POI "Labels" foldout (§5.3). What it holds is not stated. |
| 29 | 0 · Sections on this card (hide here, one chip per section) | `marker-tab.js:34-35` | Q10 one POI → Places | 3.3.7 | OK | |
| 30 | 1 · The card › Card starter (the select and its Replace / Keep dialog) | `marker-tab.js:59-63, 104-106` | apply: Q10 → 3.3.7; the starters' definitions: Q7 → 4.5 | 3.3.7 + 4.5 | OK | B's starters are code (`:51`) |
| 31 | › the blocks table: preview, block, section, move, delete; + Add block | `marker-tab.js:36-45` | Q10 → 3.3.7 | 3.3.7 | OK | |
| 32 | › each placed block: Section, Entrance, Tap, Open Row, Pattern (Inline), Look, Preview (Story), Frame, Reading time, Minutes | `marker-tab.js:38-43, 66-73` | Q10 → 3.3.7 (declared properties, D17) | 3.3.7 lists Unity's set (variant, display, emphasis, Component Overrides) | OK | 3.3.7 should also name B's set (Section, Entrance, Tap, Frame, Reading time) |
| 33 | › each placed block: Open Row words · EN / PT | `marker-tab.js:74` | Q4 → the block's own field | 3.3.7 (Component Overrides, DC33) | OK | |
| 34 | › "On this card" warnings; "N to check" | `marker-tab.js:54-58, 64, 76` | Q10 → 3.3.7 | 3.3.7 "the card's warnings" | OK | |
| 35 | 2 · Pages › Page of (Story, Gallery, Header) | `marker-tab.js:29`; `card/gallery.js:4` | Q10 → 3.3.7 | 3.3.7 | OK | |
| 36 | › Story › Started from, Re-apply, Save as template…, Save these rows as a pattern… | `marker-tab.js:78` | apply → 3.3.7; what it saves → 4.5 (E2) and 4.3 Block layouts | 3.3.7, 4.5, 4.3 (DC7) | OK | |
| 37 | › Story › Preview rows: Linked / Own row, Unlink (make a copy), Remove, + Link a page row, + Add own row | `marker-tab.js:79, 109` | Q10 → 3.3.7 | 3.3.7 | OK | |
| 38 | › Story › its rows: element, Style picker, content fields per language, picture picks | `marker-tab.js:17-26`; `editor/components.js:125-132` | Q4 content field → 3.3.7; a picture pick references a file (Q8 → 3.3.4) | 3.3.7, 3.3.4 | OK | B picks from a flat `ASSETS` list (no home yet) |
| 39 | › Story › Duplicate, Checked / To check, drag | `marker-tab.js:85-86` | Q10 → 3.3.7 | 3.3.7 | OK | |
| 40 | › Story › + Add element, + Add pattern | `marker-tab.js:27-28` | Q10 → 3.3.7 | 3.3.7 | OK | |
| 41 | › Gallery › Pictures | `card/gallery.js:5` | Q10 → 3.3.7; the files Q8 → 3.3.4 | 3.3.7 | OK | |
| 42 | › Header · the hero › Title · EN / PT | `marker-tab.js:89` | Q4 content field → 3.3.7 **or** the POI's name → 3.3.1 | 3.3.7 (hero) and 3.3.1 (name, "every language", DC34) | AMBIGUOUS | Is the hero's title the POI's name? The index has two homes for what may be one word. |
| 43 | › Header › Picture, Second picture, Loop clip, Model | `marker-tab.js:90-93` | picks → 3.3.7; the files Q8 → 3.3.4 | 3.3.7 | OK | |
| 44 | › Header › Focus across, Focus down (the crop's point) | `marker-tab.js:92` | Q8 "a file plus its own configuration" → 3.3.4, **or** Q10 the use → 3.3.7 | – | AMBIGUOUS | Is a picture's focal point part of the file or of each use? |
| 45 | 3 · Guide script › Solemn point | `mascot/azu2d.js:117` | Q10 one POI → Places, but which foldout: 3.3.1 Identity ("status") or 3.3.8? | not in any owns list | AMBIGUOUS | It turns Fun off on the whole point, not only in the script |
| 46 | › Jokes: Point (a select), 0-3 jokes in every language, + Add a joke | `guidance/editor.js:842-848` | Q10 → 3.3.8 | 3.3.8 "jokes" | OK | The Point select is a stand-in for one page per POI |
| 47 | › the tour's notice: Written / From the card, Make it mine, Regenerate this step | `guide/autotour.js:536-541` | Q10 → 3.3.8 | 3.3.8 | OK | |
| 48 | › the steps table (Shows, Does, Says) | `guide/tour.js:165-168` | Q10 → 3.3.8 | 3.3.8 | OK | |
| 49 | › a step: Does, Keep, Order | `guide/tour.js:177-180` | → 3.3.8 | 3.3.8 | OK | |
| 50 | › a step: Says · EN / PT | `guide/tour.js:167` | Q4 → the step's field | 3.3.8 | OK | |
| 51 | › a step: Time (Every time / Not on Quick / Deep only) | `audiences/audiences.js:82` | → 3.3.8 | 3.3.8 ("the step's time") | OK | |
| 52 | › a step: The mascot's mood | `mascot/azu2d.js:119` | → 3.3.8 | not named | OK | owns list silent |
| 53 | › a step: Tell me more · EN / PT | `guide/tell-more.js:96-101` | Q4 → 3.3.8 | 3.3.8 | OK | |
| 54 | › a step: Spots it names | `guide/focus.js:99-105` | → 3.3.8 | not named | OK | owns list silent |
| 55 | › a step: After the gesture · EN / PT | `guide/person.js:96-99` | Q4 → 3.3.8 | not named | OK | owns list silent |
| 56 | › a step: Quiz question (Question, Answer 1-3, Why, Draft with AI, Reviewed, The right one) | `guidance/editor.js:1172-1182` | Q10 → 3.3.8 Questions | 3.3.8 (D12) | OK | |
| 57 | › a step: Guess (Question · lang, The number, Range from / to, Unit) | `guidance/editor.js:1184-1190` | → 3.3.8 | 3.3.8 "guess" | OK | |
| 58 | › a question: Hint | `guide/game-ask.js:335-338` | → 3.3.8 | not named | OK | owns list silent |
| 59 | › Don't say it! · the word (per language: The word, Or type it, The span, Reviewed, Suggestions) | `guidance/editor.js:1256-1279` | → 3.3.8 | 3.3.8 | OK | B has a second editor of the same value: #171 |
| 60 | › Find it on the wall (a read line and its link) | `guidance/editor.js:1276-1278` | → 3.3.8 | 3.3.8 | OK | |
| 61 | › Suggested questions (EN / PT, + Add a question) | `guide/dock.js:287-288` | Q10 one POI → 3.3.8 | not named | OK | owns list silent |
| 62 | 4 · Audiences › each field per audience: Inherited, Own words, AI draft, Hidden; its editor (EN / PT, Draft with AI, Reviewed, Back to the default) | `audiences/audiences.js:71-90` | Q4 + Q10 → 3.3.9 | 3.3.9 | OK | |
| 63 | › Blocks shown to each audience | `audiences/audiences.js:79-80` | → 3.3.9 | 3.3.9 | OK | |
| 64 | 5 · Lenses › the topic list (id, EN, PT, + Add a topic, Remove) | `audiences/lenses.js:45-46` | Q10: every card, the story and the guide steps → the wall (E7) → Detail Card | 4.7 owns "the wall's topics"; 3.3.10 never owns them | OK | B today: in Places (a wall vocabulary edited on a POI) |
| 65 | › the tag matrix (card blocks, story rows, guide steps × topics); the tagged count | `audiences/lenses.js:47-50` | → 3.3.10 | 3.3.10 | OK | |

### A.3 · Detail Card (`editor/card-tab.js`, `components.js`, `texts.js`, `demo.js` and the `card/`, `audiences/` modules)

| # | Item (its rows) | file:line | Tree lands on | Index tables / inventory | Status | Note |
|---|---|---|---|---|---|---|
| 66 | 0 · Preview & Test (the section) | `card-tab.js:14`; `texts.js:45` | Q3 → 4.0 | 4.0 | OK | |
| 67 | › Demo card: Tile on every card, Demo Components, Demo card | `card/hints.js:51-54` | Q3 → 4.0 | 4.0 | OK | |
| 68 | › Demo card › Saved answers (Forget saved answers) | `card/controls.js:40` | Q3 → 4.0 | not named | OK | |
| 69 | › Preview bar › Shown | `texts.js:49` | Q3 → whose Preview & Test? The bar serves every tab | §5.1 "0 · Preview & Test → 4.0"; §0 puts the bar outside the tabs | AMBIGUOUS | |
| 70 | › Show each row's demo; On marker; Focus on what I edit | `editor/demo.js:62`; `card-tab.js:15-16` | Q3 → 4.0, but they act on every tab | 4.0 names them | AMBIGUOUS | `texts.js:45` replaces s0's body. inv shows s0 with 0 rows of its own, so these may no longer be drawn (guess; handler order not checked). Focus moved to the preview bar. |
| 71 | 1 · Card › Sheet: Enable Detail Card, Opens at, Half height max, Full height, Tap outside closes, Phone's Back button | `card-tab.js:19-21`; `card/controls.js:28-32` | Q10 every card → Detail Card | 4.1 | OK | |
| 72 | › Look: Layout, Open one at a time, Top band, Swipe strips | `card-tab.js:22-24`; `card/controls.js:33-35` | → Detail Card | 4.1 | OK | |
| 73 | › Sound: When another sound starts, When earbuds disconnect | `card/controls.js:36-37` | Q10: the users are every card's audio and video **and** the guide's voice → App (what plays at once) or Detail Card | 4.1 "sound"; 1.5 "how much plays at once"; 1.4 "sounds" | AMBIGUOUS | |
| 74 | › Mini player: Shown (keep audio), With the screen locked, Resume where the visitor left | `texts.js:56`; `card/controls.js:38-39` | Q10: it is drawn on the wall after the card closes → App › Screens (Main AR) **or** Detail Card | 4.1 | AMBIGUOUS | |
| 75 | › Media: Media folder, Own stock media | `texts.js:51-53` | Q8 → the wall's Media home | 3.1 the wall › Media (DC10) | OK | B today: in Detail Card |
| 76 | 2 · Sections › All sections: Style (Open / Cards), Glass light, Rim light, Block order | `card-tab.js:28-34`; `card/controls.js:42-44` | → Detail Card | 4.2 | OK | |
| 77 | › Section start: Style, Motion | `card/controls.js:46-47` | → 4.2 | 4.2 | OK | |
| 78 | › Divider: Between sections, Between blocks | `card/controls.js:48-49` | → 4.2 | 4.2 | OK | |
| 79 | › Section tint: Colour, Intensity, Tint depth | `card/controls.js:50-51`; `texts.js:62` | → 4.2 | 4.2 | OK | |
| 80 | › Next Up: Shown | `card/controls.js:53` | → 4.2 | 4.2 | OK | |
| 81 | › each section (×6): Name · EN / PT, Icon, Colour, Start, Shown, its block kinds, Up / Down / Delete; + Add section; Reset to the framework's sections | `card-tab.js:35-45`; `card/controls.js:54-58` | → 4.2; the names: Q4 → the section's field | 4.2 | OK | |
| 82 | 3 · Blocks & Components › Elements: 5 groups; the text, data and structure kinds (Title, Eyebrow, Heading, Lede, Paragraph, Callout, Pull quote, List, Map, Timeline, Swatch Row, Divider, Spacer), each with its styles and the selected style's rows (Name, its options, Entrance), Make default, Add style (copy), Delete | `components.js:92-104` | Q6 card part → 4.3 | 4.3 | OK | |
| 83 | › Elements, the media and interactive kinds' styles: Picture, Picture Pair, Carousel, Video, Audio, Animation, Before / After, Hotspot, 3D Model, 360 Panorama, Scroll Story (with Transition, With the scroll, By itself) | `components.js:99-100`; `card/elements.js:113` | Q6 gives two bullets: "a card part → Detail Card › Blocks" and "a media kind → Library › Media looks" | §5.1 "media element styles → 5.2" (DC5) | AMBIGUOUS | The inventory settles it; the tree cannot |
| 84 | › Elements › each kind's Aa words | `texts.js:91-92` | Q4 → on the element | 4.3 | OK | |
| 85 | › Elements › each kind's Demo content (its fields; Back to the framework's demo) | `texts.js:27-28` | Q3 (a Lab tool) → 4.0 | 4.3 "element styles, with their Aa and demo" | CONFLICT | |
| 86 | › Patterns (10): Name, rows (element, style), move, delete; + Add element; Delete pattern; + Add pattern | `components.js:105-113` | Q6 card part → 4.3 Block layouts | 4.3 (D4) | OK | B still says "Pattern" (D1) |
| 87 | › Blocks (27 kinds, grouped by section) › Its own options (Offered on this wall, the kind's options, Frame); Preview on the card (Entrance, Tap, Open Row); Full page (Page chrome, Breadcrumb, Previous / Next); Aa; its demo on the demo card | `card-tab.js:102-108`; `card/blocks.js:75-90` | Q10 every card → 4.3 | 4.3 | OK | |
| 88 | › Blocks › the media kinds' Look and media options: Gallery (Look, Pictures from), Before and After, Hotspot Image, 360 Panorama (Look), Video (Look, Captions), 3D Model (Look, See it in the room), Audio Guide (Look, Chapters) | `card/blocks.js:44-50` | Q6: a card part (4.3) **or** a media kind (5.2); Video's Captions also Q10 → 4.6 | 4.3; 5.2; 4.6 Video player (DC19) | AMBIGUOUS | D13: the block holds one Media here cell; who owns its look? |
| 89 | › Blocks › Place In AR: Distance from the wall, Size, Height, Times the marker, When the visitor picks another point | `card/blocks.js:56-59` | Q10 → 4.3 (the kind's defaults), **or** Q8 → the 3D model's component (D9) | 4.3 | AMBIGUOUS | |
| 90 | 4 · Motion & Effects › Motion: Motion Family, Replay, the fixed rules; 6 types (Entrance 8, Transition 6, With the scroll 3, Emphasis 3, Imported 4, By itself 2), each preset's rows; Delete; + New preset | `components.js:62-71`; `card/motion.js:50` | Q6 card part → 4.4 | 4.4 | OK | |
| 91 | › Motion › Imported animation: Source, **File** (a Lottie, Rive, video or prefab in the wall's folder), Plays | `components.js:46` | Q6 → 4.4 for the look, **and** Q8 → the wall's Media for its file | §2.2: a look "holds no file" | CONFLICT | |
| 92 | › Interaction (8): Turn, Hold, Start at, Throw at, Strength | `components.js:73-79` | Q6 → 4.4 | 4.4 | OK | |
| 93 | › Effects › Edges (10), Line dividers (6): Height, Colour | `components.js:82-88` | Q6 → 4.4 | 4.4 "edges and dividers" | OK | |
| 94 | › Effects › Light (Fade, Tone, Living glass, Rim light), Moving (Reveal, Drift): Height, Spread, Speed | `components.js:82-87` | Q6 → Detail Card › Motion and edges | 4.4 owns only "motions, interactions, and edges and dividers"; the glossary maps `D.blocks.effects` to "Edges and dividers" | MISSING | no node or word for card-part light and moving effects |
| 95 | › Effects › + Import an edge (SVG or a PNG strip); "Own strip picture" | `components.js:89`; `card/elements.js:115`; `card/controls.js:22` | as #91 | as #91 | CONFLICT | |
| 96 | › Feedback: Haptics, Strength, Sounds, Volume, the moments table (Haptic, Sound, Try) | `card-tab.js:111-116` | Q10 → App | 1.4 (DC12) | OK | B today: in Detail Card |
| 97 | 5 · Card Controls › Top Bar: Title on the bar (the settings button is always shown) | `card-tab.js:70`; `card/controls.js:62-63` | → 4.6 | 4.6 | OK | |
| 98 | › Settings panel (a note; Aa) | `card/controls.js:64`; `texts.js:71` | Q4 on its element = the Settings screen → App › Screens | 1.3 Settings and You (DC11) | OK | B today: in Card Controls |
| 99 | › Navigation Bar: Enabled, Position, Indicator, Raised depth, Shape, Fill, Chosen icon, Chosen colour, Icon colour, Labels, Hide while scrolling, Shown from, Shown at, Shown from the start, Items before More, A tap moves the card, After a tap the card is at | `card-tab.js:65-69`; `card/controls.js:65-75` | Q10 every card → Detail Card | 4.6 | OK | |
| 100 | › Contents sheet: Shown, Rows, Read ticks, Filter chips, Open it on the phone | `card/controls.js:76-81` | → 4.6 | 4.6 says "(planned)" | OK | It is built |
| 101 | › Section pager (a note) | `card/controls.js:82-83` | → 4.6 | 4.6 | OK | |
| 102 | › Open Row: Default look (+ the one-glow warning) | `texts.js:75`; `card/elements.js:116` | → 4.6 | 4.6 | OK | |
| 103 | › Expand Row: Open one at a time | `card/controls.js:84` | → Detail Card | not in 4.6's list | MISSING | B: one value drawn in two foldouts (here and Card › Look, #72) |
| 104 | › Back button: Page chips | `card/controls.js:85` | → 4.6 | 4.6 "Back" | OK | |
| 105 | › Breadcrumb: Shown; Previous / Next: Shown | `texts.js:78-79` | → 4.6 | 4.6 | OK | |
| 106 | › Locate Button: Shown, **Style** (Floating Pin / Pin + Label / Glass + Ping), Colour, Size, Float | `card-tab.js:72-73`; `card/controls.js:89-90` | if Style is a named look, Q6's bullets give App › Design system ("UI components") or Detail Card › Blocks / Motion and edges, never 4.6; if it is an option, Q10 → Detail Card | 4.6 "each control with its options" | CONFLICT | Q6 has no Card Controls bullet, and no test of "named look" against "option" |
| 107 | › Hints (a view): Hints (On / Off + its link), the table, How to use the card (link) | `card/hints.js:56-63` | a view (§1.6) | 4.6 Hints (V6) | OK | |
| 108 | › Loading & states: each state's Look and Try; Loader shows after | `card/states.js:40-43` | → 4.6 | 4.6 | OK | |
| 109 | › Sticky Action: Shown, Slides away while reading | `texts.js:81`; `card/controls.js:86` | → 4.6 | 4.6 | OK | |
| 110 | › Picture viewer: Counter (Chips / 3 of 12 / None) | `card/controls.js:93` | DC19 splits "words and switches" (4.6) from "look values" (5.2); Counter is neither clearly | 4.6 and 5.2 | AMBIGUOUS | |
| 111 | › Video player: Captions (On at start) | `card/controls.js:94` | Q10 → 4.6, or a media look → 5.2; the Video block's Captions → 4.3 (#88) | three places | AMBIGUOUS | |
| 112 | › Placed model chip (a note; Aa) | `card/controls.js:95` | → 4.6 | 4.6 | OK | |
| 113 | › Glossary popup: Opens as, Underline a term | `card/controls.js:87-88` | → 4.6 | 4.6 | OK | |
| 114 | › Term page (Aa) | `texts.js:83` | → 4.6 | 4.6 | OK | |
| 115 | 6 · See it as › Lenses: Lenses, On the story page too, Shown from; Aa | `audiences/lenses.js:37-42`; `audiences/audiences.js:66` | Q10 → Detail Card | 4.7 | OK | |

### A.4 · App (`editor/app-tab.js`, `audiences/audiences.js`, `mascot/size.js`)

| # | Item (its rows) | file:line | Tree lands on | Index tables / inventory | Status | Note |
|---|---|---|---|---|---|---|
| 116 | Profiles (the section and its "Now:" note) | `app-tab.js:74-81` | Q10 → App | 1.1 | OK | |
| 117 | › Audience table: Age band (read only), Look, Time, Roundness, Density, Ornaments, The mascot, Guidance preset, Character | `app-tab.js:55-67`; `mascot/size.js:20` | Q10 → App | 1.1 (V8) | OK | |
| 118 | › Time table: About, A short tour, Deep dive | `app-tab.js:68-73` | → 1.1 | 1.1 "the times" | OK | |
| 119 | › Who's exploring: Where to ask, Try, Aa | `audiences/audiences.js:62-63` | Q10 → App, but it is a screen: 1.1 Profiles **or** 1.3 Screens › Onboarding; it is also a page of Guide › First pages (#151) | 1.1 "Who's exploring (its words on it)"; 1.3 "Onboarding" | AMBIGUOUS | |
| 120 | › Audience in Settings (Aa words only) | `audiences/audiences.js:64` | Q4 → on its UI element = the visitor's Settings → 1.3 Settings and You | §5.1 → 1.1 | CONFLICT | |
| 121 | Look and mode: Default mode, Accent, Look (write `D.wall.theme`) | `app-tab.js:82-84` | Q6 "the theme → App › Design system" | 1.2 (DC30: "keep until a second wall") | MISPLACED | §1.4 says a wall's picks are an instance, so they belong in Places › the wall |
| 122 | Depth and motion: Roundness, Density, Glass, Motion level (write `D.wall.theme`) | `app-tab.js:85-86` | as #121 | 1.2 | MISPLACED | |
| 123 | › Under Reduce Motion, a transition (Fades / Cuts) and its "Now on the phone" line | `app-tab.js:94-96` | Q10 every wall → App | 1.2 "Under Reduce Motion" | OK | |
| 124 | Settings: The visitor may change the language; The voice; Speed; Captions; Music; The mascot | `app-tab.js:100-107` | Q2 → 1.3 Settings and You | 1.3 | OK | No "offered" row for Tips or Games on the tour (#159) |
| 125 | Free colours (LAB ONLY): Ink, Secondary ink, The card's ground, A block's surface, Chips and wells, with contrast badges and ↺ | `app-tab.js:47-52, 88` | Q3 → "the owning tab's Preview & Test", but App has none | 1.2 "Free colours (LAB ONLY)" | CONFLICT | |

### A.5 · Languages & Terms (`editor/words-tab.js`)

| # | Item (its rows) | file:line | Tree lands on | Index tables / inventory | Status | Note |
|---|---|---|---|---|---|---|
| 126 | 1 · Languages › the table (code, name, locale, role, order, delete) | `words-tab.js:66-68` | Q5 → L&T | 8.1 | OK | |
| 127 | › each language: its locale; ready for visitors (read only) | `words-tab.js:70-75` | Q5 → 8.1 | 8.1 | OK | |
| 128 | › Fallback language, Opens in, Same language another region, + Add language | `words-tab.js:38-41` | Q5 → 8.1 | 8.1 | OK | |
| 129 | 2 · Terms › the table (Words, Definition, Used by); each term: Words, Definition · per language, Its page (elements), Delete; + Add term | `words-tab.js:44-52` | Q5 → 8.2 | 8.2 | OK | |
| 130 | › Try a word | `words-tab.js:53` | a checking tool; L&T has no Preview & Test | 8.2 (not named) | OK | not Lab-only: a check an author also needs |
| 131 | 3 · Texts check: counts, Find, filters (All, Interface, Content, Missing a language, New, Retired, App texts), the table edited in place, Go to, the export note; ↺ in the Aa panels | `words-tab.js:55-60, 79-84` | a view (§1.6) | 8.3 (V1, D16) | OK | B's list covers interface words, section names, story fields, term definitions and guide steps only (`:4-11`): the hero's title, quiz questions, jokes, audience words, Open Row words and lens names are missing (a B gap) |

### A.6 · Guide (`editor/guide-tab.js` GUIDE_PLAN, `guidance/editor.js` and the `guide/`, `mascot/`, `agent/`, `world/` modules)

| # | Item (its rows) | file:line | Tree lands on | Index tables / inventory | Status | Note |
|---|---|---|---|---|---|---|
| 132 | The tab's six sections (an accordion) | `guide-tab.js:15-21, 95` | Q10 → Guide | 7.1-7.6 | OK | |
| 133 | 1 · The mascot › Who: Name, First introduction, Where the name shows | `guide/mascot-profile.js:37-45` | Q10 → Guide | 7.1 "who" | OK | |
| 134 | › Look: Character, Mascot source, Glaze, Pattern, Light, Corners, Preview, Model | `mascot/azu3d.js:85`; `mascot/tile-styles.js:28-32`; `mascot/models.js:24` | Q6 (named characters and styles, picked per audience by `mascot/size.js:20`), but Q6 has no mascot bullet; Q10 → Guide | 7.1 "look" | AMBIGUOUS | |
| 135 | › Look › Model tools (LAB ONLY): 3D model, Play a clip, Import…, Generate from a picture | `mascot/azu3d.js:88-91`; `guide-tab.js:34` | Q3 → 7.6; Import and Generate make a file, Q8 → the Guide's media home | 7.1 "model tools LAB ONLY" | CONFLICT | |
| 136 | › Voice and guide: The voice, Offered to visitors (read only), Coverage, Speaking now, Speeds, Speed, A line with no recording, Spoken answer, Voice of the answers, ElevenLabs model | `editor/guide-voice.js:10-28` | Q10 → Guide | 7.1 "voice and guide" | OK | |
| 137 | › Voice and guide › Voice in this browser (LAB ONLY) | `editor/guide-voice.js:22` | Q3 → 7.6 | 7.1 | CONFLICT | |
| 138 | › Voice and guide › Music: Music bed, Music volume, Under the voice, Track (with Add your own…), Credit, Playing now | `guide/tour.js:151-157`; `guide-tab.js:36` | Q10 → Guide (the tree does not choose a section); Add your own… is a file: Q8 → the Guide's media home | 7.2 "music"; §5.1 "Music → 7.2" | CONFLICT | B draws it in 7.1; no Guide › Media node |
| 139 | › Speech on screen: Highlight what is read, Highlight style, Trail, Glide, Words during a tour, Its height, A tip's bubble, The panels in dark mode, Try | `guide/highlight.js:60-63`; `guide/teleprompter.js:75-77`; `guide/panel-look.js:22` | Q10 → Guide | 7.1 "speech on screen" | OK | "The panels in dark mode" is the guide panel's look (see #149) |
| 140 | › Manner: Size, Liveliness, Mouth, How it moves, Moods, Tap on the mascot, Try | `mascot/size.js:18`; `mascot/azu2d.js:109-113`; `mascot/mouth.js:51` | → Guide | 7.1 "manner" | OK | |
| 141 | › Moments: Introduction, Walks to the wall, Try; the mascot's Aa | `guide/person.js:94`; `mascot/azu-gl.js:98-99` | → Guide | 7.1 "the mascot's moments" | OK | |
| 142 | 2 · The tour › Fixed rules | `guide/tour.js:162` | → Guide | 7.2 | OK | |
| 143 | › Tour from the card: With AI, Words a step, Teaser words, Story pages; Aa | `guide/autotour.js:495-508` | → Guide | 7.2 | OK | |
| 144 | › Tour from the card › **Tour of {point}** (Written / From the card: `D.tour.tours.<poi>.src`) | `guide/autotour.js:497` | Q10 one POI → Places › 3.3.8 | §5.1 maps Guide 1-6 "one to one" onto 7.x | CONFLICT | |
| 145 | › What each block says: Header · the teaser; the mascot's intro lines per kind (EN \| PT, + Add a line, Remove, Back to the defaults); one rule per block kind | `guide/autotour.js:500-503` | Q4 (the mascot's own lines, at their owner) and Q10 → Guide | 7.2 | OK | |
| 146 | › Tell me more: Tell me more, Start deep for | `guide/tell-more.js:91-92` | → Guide | 7.2 | OK | |
| 147 | › The tour's end: What next? panel, Where the tour ends, Start as, its parts (On, order), How many (chips), Questions from, the templates' words, How many (cards), Order, The mascot asks | `guide/tour-end.js:278-291` | → Guide | 7.2 "the end" | OK | |
| 148 | › The tour's end › **This point's picks**, **The block** (per POI), **this point's own questions** | `guide/tour-end.js:280-288` | Q10 one POI → 3.3.8 | §5.1 → 7.2 | CONFLICT | |
| 149 | › Guide panel: Panel, Look, Words, Voice moving, Speed button, Starts at, Controls at Mini, Swipe down to Compact, The mascot's own words, Talk button, Sounds, Suggested questions (Shown), Stop, Try; the Tour controls' words | `guide/dock.js:272-285`; `guide/controls.js:45`; `guide-tab.js:43` | Q10: a UI part on the screen ("the screens around the wall → App") **or** "the mascot → Guide" | 7.2 "guide panel"; glossary: "Panel" is a UI component (1.2) | AMBIGUOUS | |
| 150 | › Captions: Shown | `guide/tour.js:158`; `guide-tab.js:42` | as #149 | 7.2 | AMBIGUOUS | |
| 151 | › Ways in › Guide button: Guide button, Icon, Side, Label folds after 4 s | `world/guide-button.js:136-139` | as #149: App › Screens (Main AR screen) or Guide | 7.2 "ways in" | AMBIGUOUS | |
| 152 | › Ways in › Start the guide: Shown, Start the guide glows | `guide/tour.js:149`; `guide/hero-start.js:30` | a control on the Header block → Detail Card › Blocks, **or** Guide | 7.2 | AMBIGUOUS | |
| 153 | › Ways in › Guide block: Shown | `guide/tour.js:150` | a block kind → Detail Card › Blocks, **or** Guide | 7.2 | AMBIGUOUS | It is not in the Block Library (`card/blocks.js:27`) |
| 154 | › Ways in › Continue the tour: Remember where the visitor stopped, Forget after, Kept now | `guide/saved-place.js:81-83` | → Guide | 7.2 | OK | |
| 155 | › Focus: Focus, How dark, Into pictures, The mascot points, When the visitor scrolls, Try | `guide/focus.js:90-94`; `guide/person.js:93` | → Guide | 7.2 "focus" | OK | |
| 156 | › The tour's movement: The visitor's hand, Show blocks in use, The scroll | `guide/demo-hand.js:151-152`; `guide/tour-scroll.js:50` | → Guide | 7.2 | OK | |
| 157 | › Invite to try: Shown, Insists, Waits | `guide/tour.js:159`; `guide/person.js:91-92` | → Guide | 7.2 | OK | |
| 158 | 3 · Games on the tour: On, One beat per, At most a tour / on Quick / on Deep, Liveliness, one row per audience | `guidance/editor.js:1066-1075` | → Guide | 7.3 | OK | |
| 159 | › each game (The quiz promise + The quiz, Guess the year, Don't say it!, Find it on the wall, The breather + Cookie): Identity, Says, Place, The visitor, Needs and pairs, Who and when, Its look (Prop, Shows) | `guidance/editor.js:1084-1120` | → Guide | 7.3 | OK | |
| 160 | › Don't say it! › The game: **The word · lang, The span · lang** (`D.tour.tourWord`) | `guidance/editor.js:1233-1240` | Q10 one POI → 3.3.8 | 3.3.8 owns "the place's game words"; §5.1 → 7.3 | CONFLICT | B: two editors of one value (also #59) |
| 161 | › Don't say it! › Tap window, False taps, Play my slip back | `guidance/editor.js:1241-1243` | → Guide | 7.3 | OK | |
| 162 | › Find it on the wall › The point: **The point, After step, Its name · lang** (`D.tour.tourFind`) | `guidance/editor.js:1246-1249` | Q10 one POI → 3.3.8 | 3.3.8 "Find it"; §5.1 → 7.3 | CONFLICT | |
| 163 | › Find it on the wall › Give up after, Hint after | `guidance/editor.js:1250-1251` | → Guide | 7.3 | OK | |
| 164 | › Asking during a game: Ask during a game, Back by itself, Its delay, Where to look, One answer out, Tell me no star, Detection, Each question's own hint, Back to the game lines | `guide/game-ask.js:320-332` | → Guide | 7.3 | OK | |
| 165 | 4 · The mascot speaks up › Overall: Guidance, Preset, Talkativeness, Help (2 tables), Breathing room, Cue room, At most a minute, At most a visit, Freshness, Mix along the visit, Ignored three in a row, After a dismissal, Fewer like this?, Remember across visits, the long press's words | `guidance/editor.js:283-298, 498-540` | → Guide | 7.4 "limits and presets" | OK | |
| 166 | › Overall › The visitor's controls › Things to try (in the ✦ menu: Shown / Hidden) | `guidance/editor.js:1014` | the ✦ menu has no node: App › Screens? Guide › Ways in › Guide button? 7.4? | – | AMBIGUOUS | |
| 167 | › App (On, At most a visit, Gap) and its groups: The start (Opening message, Tap a marker), The wall (Ask about the view, The ✦), The card (cues: Grabber nudge, Locate label, Navigation Bar, Before / After, Swipe strips, Underlined words), The guide (pulled: Pause the guide); each group's On, Weight, At most a visit, Gap | `guidance/editor.js:296-316, 1028-1040` | → Guide | 7.4 | OK | |
| 168 | › each item's form: Identity (Label, Group); Says (lines, Per audience, Returning visitor, Spoken); About; Show (Form, Prop, Mascot goes, Points at it, Focus, Dim the rest, Shows the gesture, Button); When (the event, its seconds); Only if (Screen, Audience, Visit, Has used, Has not used, Not on Solemn points, Lively only, Earliest, Latest); How much (Importance, Essential, Along the visit, Shows, At most, Again after, Done when, Teaches, After a dismissal, Expires, On screen for, Seconds, During a tour); Things to try (In Things to try) | `guidance/editor.js:140-228, 987` | Q4 for its words, Q10 → Guide | 7.4 "each with its words" | OK | |
| 169 | › Content: What's in view ({point} in the middle; Lines per point), Tours (A tour of {point}) | `guidance/editor.js:160, 310-316` | → Guide | 7.4 "remarks" | OK | |
| 170 | › Fun › Play: A joke, {point}'s joke (its lines come from each point's Jokes, #46), Treasure hunt?, Seasonal (Says by date) | `guidance/editor.js:161-163` | → Guide | 7.4 "play" | OK | |
| 171 | › Sequences › How to use the card: On, Aa, its 5 steps (Label, Says, Focus) | `guidance/editor.js:885-891, 147-152` | → Guide | 7.4 "walkthroughs" | OK | |
| 172 | › Sequences › How to use the card › **In Settings**, **In the ✦ menu** | `guidance/editor.js:888-889` | entries on app screens → App › Screens (Settings and You) **or** Guide | 7.4 | AMBIGUOUS | |
| 173 | › Sequences › First pages: On, the run line, Aa; the pages Hello, Who's exploring, The camera, Straight to the wall and custom pages (Label, Says, The mascot, Language chip, Button 1-2, Where to ask, Duplicate, Delete) | `guidance/editor.js:895-935` | Q10: the app's first-run screens → App › Screens › Onboarding, **or** the mascot's pages → Guide | 1.3 "Onboarding" **and** 7.4 "first pages" | AMBIGUOUS | |
| 174 | 5 · Ask the mascot › What the visitor sees: Answers from, The answers' voice, Link cards, Trace under each answer; the panel's and the answers' words | `guide/tour.js:161`; `guide/mascot-profile.js:46`; `agent/agent.js:159`; `agent/scenes.js:68` | → Guide | 7.5 | OK | |
| 175 | › Ask about the view: Ask about the view, Suggestions, The mascot comments (a link that switches What's in view's On in place), Try | `world/camera-ask.js:70-72`; `world/wall.js:43` | → Guide | 7.5 | OK | One value, two switches: here and 7.4's What's in view |
| 176 | › Ask about the view › Names on the points (All in view (testing) / The middle one) | `agent/scenes.js:69` | Q3 (a testing switch) → 7.6, but it is saved in `D.wall.camCfg` | 7.5 | AMBIGUOUS | |
| 177 | › Knowledge: App context, What is sent, Photo of the view, **Library** (read only), General knowledge, Its tools, Targets, Actions in the app | `agent/agent.js:151-160` | → Guide | 7.5 "what it knows" | OK | The word "Library" clashes with the Library tab (glossary) |
| 178 | › The engine: Guide mode, Model, Gemini model, Claude API model, Claude tier, Longest answer, Cost, Text and voice, Model steps, Timeout, Questions a session | `agent/agent.js:143-165` | → Guide | 7.5 "the engine" | OK | |
| 179 | › The engine › Services and keys (Paste a key, Test the key), Test console (LAB) | `agent/agent.js:162-163`; `guide-tab.js:51` | Q3 → 7.6 | 7.5 | CONFLICT | |
| 180 | 6 · Preview & Test: The Lab's wall (Wall (the Lab)), Voice test (Line), Start the app, Today is, Show next now, Why not now?, Log, The visitor (New visit, Leave for 31 min, Reset the visitor), Details, Simulate a visit (The visitor, Speed) | `guide-tab.js:29`; `guide/voice-test.js:29-36`; `guidance/editor.js:264-276, 593-601, 959` | Q3 → 7.6 | 7.6 | OK | |
| 181 | › The visitor's settings (stand-ins): Tips, Tips stay until tapped, Games on the tour, Screen reader on | `guidance/editor.js:278-280, 1166` | Q2 (the visitor chooses it) fires first → App › Screens › Settings and You | 7.6 "the visitor" | AMBIGUOUS | as #2 |

**Index entries with no B item** (not counted; the inventory is stale):
- 4.1 "Next card peek": removed (`card/controls.js:27`).
- §5.1 "6 · Shared Content › Card Texts, Glossary, Default Media": the whole section is removed from the tab (`editor/texts.js:43`).
- §5.1 Detail Card "7 · Guide": taken out of the Detail Card tab (`editor/guide-tab.js:109`). It is only a source document now.
- 4.0 "the reference marker, Focus on what I edit": not drawn per inv. Focus is on the preview bar.
- Top Bar "Settings button": dropped (`card/controls.js:62`).

---

## B · The problems and their fixes

Ordered by impact: how many items each one decides, and whether it sends work to the wrong tab.

### B1 · The tree cannot place the Editor's own chrome or the Lab's stand-ins (#1-8, #69, #70)
- **What fails:**
  - The tree starts at "Is it code?", so Undo, the steps bar, the accordion bar and Open to level / Find have no question that leads to them (#1, #6-8).
  - Q2 sends the profile bar's Lab stand-ins to App › Settings and You (#2).
  - Q3 assumes one owning tab, but the preview bar, Show each row's demo and Focus serve every tab (#3, #4, #69, #70).
- **Fix: a new node.** "0 · Editor tools (outside the tabs)" [LAB unless marked]. It owns:
  - Undo / Redo (Unity too);
  - the profile bar;
  - the preview bar and its Shown switch;
  - the steps bar;
  - the accordion bar;
  - Open to level, Find and its chips;
  - Show each row's demo;
  - the file:// notice.

  It never owns anything saved in `D`.
- **Fix: a new first question.** "**Q0 · Is it the Editor's own tool, or a stand-in for the visitor (`P`) or for the phone (`LAB.phone`)?** → 0 · Editor tools if every tab uses it; else that tab's Preview & Test."
- **Fix: §5.1.** Move "0 · Preview & Test › Preview bar" from 4.0 to node 0.

### B2 · Q3 versus Lab-only rows inside a real foldout, and the tabs with no Preview & Test (#85, #125, #135, #137, #138, #179)
- **What fails:** Q3 pulls every Lab-only row into "the owning tab's Preview & Test". The tables keep these rows where they are:
  - Free colours in 1.2;
  - Model tools in 7.1;
  - Voice in this browser in 7.1;
  - the keys and the test console in 7.5;
  - each element's Demo content in 4.3.

  App, Places, Library, Experiences and Languages & Terms have no Preview & Test, so Q3 also leads nowhere for them.
- **Fix: reword Q3.**
  - "Is it a Lab or developer tool that is **not** about one feature's row? → the owning tab's Preview & Test (or 0 · Editor tools)."
  - "A LAB ONLY row that tunes one feature stays in that feature's foldout, badged LAB ONLY."
  - "A part's own demo content stays on its foldout (one foldout per UI element: options, Aa, demo)."
- **Fix: §0.** Say that each tab gets a Preview & Test only when it has a tool, and add "App › 7 Preview & Test (LAB ONLY): Free colours" if Free colours should leave 1.2.

### B3 · Per-place data drawn in the Guide tab: the tree and the inventory disagree (#144, #148, #160, #162)
- **What fails:** §5.1 says "Guide 1-6 map one to one onto 7.1-7.6". That hides five per-POI values that Q10 sends to Places › the POI › Guide script:
  - Tour of {point} (`D.tour.tours.<poi>.src`);
  - the tour end's This point's picks (`D.guide.tePicks.<poi>`);
  - the tour end's The block (`D.guide.teBlock.<poi>`);
  - the tour end's own questions;
  - Don't say it!'s word and span (`D.tour.tourWord`) and Find it's point, step and name (`D.tour.tourFind`).

  B edits the Don't say it! word in both places (✱, #59 and #160).
- **Fix: a sharper owns sentence.** 3.3.8 owns: "the tour's source (Written / From the card); the tour's end for this place (its picks, its end block, its own questions); its Suggested questions (Ask's chips); Solemn point (or 3.3.1, see B12); each step's mood, Spots it names and After the gesture".
- **Fix: 7.2 and 7.3 never own** "any value keyed by a place (`…<poi>`, `D.tour.tourWord`, `D.tour.tourFind`) → Places › the POI › Guide script". The Guide shows them read only, with "Edit in the Paço ›".
- **Fix: §5.1.** Split the Guide's one-to-one line into these rows.

### B4 · The UI parts the guide draws have no domain (#149-153, #166, #172)
- **What fails:** The domain list says "the mascot → Guide" and "the screens and UI parts around the wall → App". Neither covers:
  - the guide panel (the dock);
  - Captions;
  - the Guide button;
  - the ✦ menu;
  - Start the guide on the hero;
  - the Guide block.

  The glossary also says "Panel" is a UI component (1.2), while the guide panel sits in 7.2.
- **Fix: reword the domain bullet** (§1.1 and the Q10 table). "the mascot **and the UI only the guide draws** (its panel, captions, its button and the ✦ menu, Continue the tour) → Guide. A part placed on a card (Start the guide on the hero, the Guide block) is a block or a Header option in Detail Card › Blocks; the Guide owns only what it does."
- **Fix: a new node.** "7.2 › Ways in › the ✦ menu (its entries: Things to try, How to use the card, What next?)". Then #166 and #172 have one home.
- **Fix: the glossary.** "Guide panel": a Guide-owned surface. "Panel" alone stays the UI surface.

### B5 · Q6's bullets overlap, and one control has no bullet (#83, #88, #106, #110, #111, #134)
- **What fails:**
  - A media element's style in a card fits both "a card part" and "a media kind" (#83, #88).
  - A Card Controls look (Locate Button Style) fits no bullet (#106).
  - The mascot's styles fit no bullet (#134).
  - Video captions sit in three places: 4.3 Video block, 4.6 Video player and 5.2 (#88, #111).
- **Fix: reword Q6.**
  - "a **media** kind, in any presentation, In a card included → Library › Media looks;"
  - "a non-media element, a block layout, a motion, an interaction, an edge, divider or card effect → Detail Card;"
  - "a card control → Detail Card › Card Controls;"
  - "the mascot → Guide › The mascot".
- **Fix: add a test before Q6.** "An option with a closed list on a definition (Indicator: Raised / Pill) is not a named look: go on to Q10."
- **Fix: one sentence for DC19.** "A media control's default (captions on at start, the viewer's counter) is a media look value → 5.2. Card Controls keeps only its words and its Shown." 4.3's media kinds keep only their Media here cell (D13).

### B6 · Search and filters sit in three nodes (#21, #23, #24)
- **What fails:** 2.6 owns "the Search box and Filters button components". 1.3 Main AR screen owns "search, category filter". 1.2 owns "the UI components". The minimap and voice search have no node.
- **Fix: owns / never owns.**
  - 2.6 owns "what search and filters find, and the Search box, Filters button, results and minimap components with their Aa".
  - 1.3 Main AR screen never owns them: "it places them (order, Shown) → their options and words: Global Scene › Select, Filter & Search".
  - 1.2 Design system "defines the generic controls they are built from".
  - Voice search goes to 2.6.

### B7 · The first run has three homes (#119, #173, #181, #172)
- **What fails:**
  - 1.3 "Onboarding" and 7.4 "first pages" are the same screens.
  - Who's exploring is in 1.1, is a page of 7.4's first run, and is a screen.
  - Q2 sends the visitor-settings stand-ins (#181) to App.
- **Fix (recommended):**
  - Guide › The mascot speaks up › First pages owns the first-run pages: their order, form and words.
  - App › Profiles owns Who's exploring's choices and words, and its Where to ask.
  - App › Screens › Onboarding becomes a reference row: "First pages: Guide › … ›". It owns nothing of its own.
- **Fix: §5.1.** Map "Audience in Settings" (#120) to 1.3 Settings and You, since its words are the Settings screen's.

### B8 · Looks that hold a file (#91, #95)
- **What fails:** §2.2 says a look holds no file. B's Imported animation presets carry a file (Lottie, Rive, video, prefab). "Import an edge" and "Own strip picture" make one.
- **Fix: a §2.2 sentence.** "A look may reference a media file by id. The file lives at its home (the wall's Media for a wall look), never in the look."
- **Fix: the Q8 answer.** Add "…, or the wall when a wall-level look uses it".

### B9 · The wall's theme picks are in the App tab (#121, #122), MISPLACED
- **What fails:** Look and mode and Depth and motion write `D.wall.theme`: a wall's picks of the app's theme. By §1.4 (definitions in App, a wall's picks are an instance) and Q1 ("how low": the wall), they belong at Places › the wall. The index keeps them in 1.2 under DC30.
- **Fix (choose one):**
  - (a) Split 1.2 into [D] "the theme's options (the knobs' lists, the tokens)" and a new 3.1 row, "the wall › Look (its picks of the theme)".
  - (b) Write DC30 as a named exception, "E9: while there is one wall, the wall's theme picks are edited in App › Design system", so the tree and the table stop disagreeing.

### B10 · Missing nodes
- **Guide › Media** (#135, #138). Call 19 lists "the Guide" among the places with a Media foldout. §4.7 has no Media node. The music tracks, Add your own… and the mascot's model files have nowhere to be edited. Add "7.0 Media (home `media/guide/`)" or a "Media" row in 7.1.
- **4.4 Light and Moving effects** (#94): Fade, Tone, Living glass, Rim light, Reveal, Drift.
  - Change 4.4 to own "edges, dividers, and the card's light and moving effects".
  - Glossary: "Card effect" for `D.blocks.effects`, or rename the B groups.
- **4.6 Expand Row** (#103). Add it to 4.6's list, and state that its "Open one at a time" is Card › Look's one value (show it once; the other place is a reference).
- **Node 0 · Editor tools** (B1); **the ✦ menu** (B4); **the minimap and voice search** (B6).
- **3.3.8's owns list** (B3).

### B11 · Card sound and the Mini player (#73, #74)
- **What fails:** "When another sound starts" and "When earbuds disconnect" govern the guide's voice too, so they are not only the card's. The Mini player is drawn on the wall.
- **Fix: owns / never owns.**
  - 4.1 owns "how a card's audio and video behave on the card".
  - 1.5 Policy owns "what plays at once across the app (the card, the guide, the wall), earbuds, the locked screen". Move "When another sound starts", "When earbuds disconnect" and "With the screen locked" there.
  - The Mini player's look stays 4.1. Its place on the wall is 1.3 Main AR screen (a reference).

### B12 · Small ambiguities, one sentence each
- **#28 Labels (locked):** say what it holds. If it is the label's words, it is 3.3.1 (the name). If it is a label-style pick, it is 3.3.3.
- **#42 Hero title vs the POI's name:** decide whether they are one word. If yes, 3.3.1 owns it and the Header block shows it. If no, add "the hero's display title" to 3.3.7.
- **#44 Focus across / down:** add to 3.3.4 "a picture's focal point (the file's own)", or to 3.3.7 "per use". I recommend the file, so every crop agrees.
- **#45 Solemn point:** 3.3.1 Identity ("status: Solemn"), because it changes the whole point, not only the script.
- **#89 Place In AR:** 4.3 owns the kind's defaults; the 3D model's size stays in its component (D9).
- **#110 Counter:** 5.2 (see B5).
- **#176 Names on the points:** a testing value saved in `D` → move it to 7.6 and keep it in `LAB`.
- **#5 Lab words in the Texts check:** V1 "lists the wall's words; a LAB ONLY tool's words are not the wall's" (B should give them their own owner kind).

### B13 · The glossary (§2.3)
- **"Library":** Ask's Knowledge › Library (the texts the mascot answers from) clashes with the Library tab. Rename it on screen: "What it reads" or "The wall's texts".
- **"Effects":** B's Effects group holds light and moving effects, not only edges (B10).
- **"Pattern":** B still says Patterns (`editor/components.js:106`, `editor/setup-note.js:3`, `editor/marker-tab.js:78`). D1 settles it as "Block layout". This is B's change, not the index's.
- **"Moments":** B has "the mascot's moments" (7.1) and none of W's. D1 keeps both; fine.
- **"Guide panel"** (see B4).

---

## C · Sibling boundaries that overlap (judged from B)

| Siblings | The overlap B shows | Evidence | Proposed boundary |
|---|---|---|---|
| 1.2 Design system / 4.6 Card Controls / 2.6 Select, Filter & Search | UI components with their options and Aa sit in three tabs | `editor/texts.js:3-12` (COMP owners in Card Controls and Global Scene) | 1.2 defines the generic controls; 4.6 owns card chrome; 2.6 owns the finding components (B6) |
| 1.3 Onboarding / 1.1 Who's exploring / 7.4 First pages | the first run's screens in three places | `audiences/audiences.js:62`; `guidance/editor.js:905-935` | B7 |
| 1.3 Settings and You / 7.6 the visitor's settings / 7.4 How to use the card › In Settings | the Settings screen's rows and the stand-ins for its choices | `app-tab.js:100-107`; `guidance/editor.js:278-280, 888` | 1.3 owns what is offered; 7.6 previews; In Settings becomes an entry of 1.3 that references 7.4 |
| 1.4 Sound and haptics / 1.5 Policy / 4.1 Card › Sound | sound rules split three ways | `card-tab.js:111-116`; `card/controls.js:36-39` | B11 |
| 4.3 Elements / 5.2 Media looks (In a card) | a media element's style is both | `components.js:92-104` | B5: media → 5.2 |
| 4.3 media block kinds / 4.6 Video player / 5.2 | video captions in three places | `card/blocks.js:47`; `card/controls.js:94` | B5 |
| 4.4 Motion and edges / Places › the wall › Media | imported motions and edge strips carry files | `components.js:46, 89` | B8 |
| 7.1 The mascot / 7.2 The tour | music, captions and highlighting: B draws music in 7.1 and borrows Captions' rows into 7.1's Speech on screen; the index says 7.2 | `guide-tab.js:36-37`; `guide/tour.js:151-158` | Decide once: music → 7.1 Voice and guide (as B), and change 7.2's owns list and §5.1 |
| 7.3 Games on the tour / 3.3.8 Guide script | per-place game words edited in both | `guidance/editor.js:1233-1251` and `:1256-1279` | B3 |
| 7.2 Ways in / 4.3 Blocks (Header, Guide block) | the guide's entry points on the card | `guide/tour.js:149-150` | B4 |
| 7.4 What's in view / 7.5 Ask about the view | one switch (`D.guidance…inview.on`) drawn as an editable row in both | `world/wall.js:43`; `guidance/editor.js:312` | 7.4 owns it; 7.5 shows a read-only state with "Edit ›" (§1.6 rule 3: a view edits only bulk tasks) |
| 4.7 See it as / 3.3.10 Lenses | the wall's topic list is edited on a POI | `audiences/lenses.js:45-46` | Index is right (4.7); B must move it |
| 2.1 Categories / 2.4 Markers | B's and Unity's Marker section holds the category table | `global-tab.js:8` | §5.1: the category table → 2.1 |
| 1.2 Design system / 3.1 the wall | the wall's theme picks | `app-tab.js:82-86` | B9 |
| 4.1 Card / 3.1 the wall › Media | media folders still under Card (B) | `texts.js:51-53` | Index is right (DC10) |

---

## D · Counts

181 items (a foldout, or a group of rows that share one verdict, as listed in §A).

| Status | Count | Items |
|---|---|---|
| OK | 127 | the rest |
| AMBIGUOUS | 29 | 5, 21, 23, 24, 28, 42, 44, 45, 69, 70, 73, 74, 83, 88, 89, 110, 111, 119, 134, 149, 150, 151, 152, 153, 166, 172, 173, 176, 181 |
| CONFLICT | 18 | 1, 2, 3, 4, 85, 91, 95, 106, 120, 125, 135, 137, 138, 144, 148, 160, 162, 179 |
| MISSING | 5 | 6, 7, 8, 94, 103 |
| MISPLACED | 2 | 121, 122 |

Tallied by a script from the §A table.
- Among the 127 OK items, 8 have a B-only difference (B draws them elsewhere today): #64, #75, #96, #98, and four rows the 3.3.8 owns list does not name: #52, #54, #55, #61.
- 5 index entries have no B item (listed under §A.6).

**Not checked:**
- the phone's live draw (no browser);
- the order in which `edCard.html` handlers run, so whether #70's rows still draw is a guess based on the inventory;
- the hunt's own Editor rows: none were found, and Experiences has no B rows;
- whether every Guide item group (`gd:f:*`) shows each row for every item kind: I read the form builders, not each item.
