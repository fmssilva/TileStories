# The TileStories Editor index (version 0, 2026-11-17)

The map of the merged TileStories Editor: every tab, section, sub-section and row, with one owner each.
Use it before you add anything to the Editor. Each thing has exactly one home. Siblings never share a responsibility.

**Sources read** (read only, 2026-11-17):
- the decisions: `research/EFFECTS_ORGANISATION.md` (§1-§8), `../_4.2_Lab_Merge_Plan.md` (§1-3, §5 calls 1-18);
- **B**, the home Lab: `lab_src/src/editor/*.js`, `src/guidance/editor.js`, and the modules that join the Editor's points;
- **W**, the frozen World Editor Lab: `_4.1.2_Prototype/lab_src/js/20-28*.js`, `31_main.js`, `32_design.js`;
- **U**, Unity's POI Editor: `TileStories/Assets/Framework/Editor/POIEditor/`;
- **M**, the organisation mock: `design_review/media_org/media_org_mock.html` (its `DB`, lines 229-463).

**Marks:**
- **From:** B, W, U, M (the mock) or **new**.
- ✱ **duplicate:** two places own the same thing. ⚡ **conflict:** one thing is split, or one word names two things.
- **(guess)** marks an inference, not something read in code or a decision.
- **D1-D13** are the open decisions of §6. "Settled" cites the decision that settles it.

Paths: `B:` is `proj_guides/_4.2_TileStories_Lab/lab_src/src/`, `W:` is `proj_guides/_4.1.2_Prototype/lab_src/js/`,
`U:` is `TileStories/Assets/Framework/Editor/POIEditor/`, `M:` is the mock file.

---

## 0 · The tree at a glance (the target)

Eight tabs, broad to narrow, then the two that cut across (order: D7).

1. **App** · the app around every wall
   1. Profiles · audiences, times, Who's exploring
   2. Design system · look and mode, colour, type, spacing and shape, depth and motion, UI components, navigation, sheets, Free colours (LAB ONLY)
   3. Screens · Start, Onboarding, Main AR screen, On tap, Explore menu, Settings and You, Capture and share (planned)
   4. Sound and haptics
   5. Policy · how much plays at once; the visitor gate (read only); packs (P5.3)
   6. On every wall · App-level Media here, App-level routes (links), the App Library (only with several walls)
2. **Global Scene** · every marker of this wall at once
   1. Categories
   2. Hierarchy Levels (each level picks its layers and its looks)
   3. Labels, Text & Fonts
   4. Marker defaults · marker, badge, outline, marker effects: the wall's default picks and their tables
   5. Orientation · LOD · Zoom · Displacement
   6. Select, Filter & Search
   7. Test & validate (LAB parts marked)
3. **Places** (was Specific Marker) · one place at a time: the wall → its zones → its POIs
   1. The wall · identity and frame, georeference, budget, On the wall, Everything on this wall (read only)
   2. A zone · its shape, On the wall
   3. A POI · 1 Identity, 2 Position and shape, 3 Marker look, 4 On the wall, 5 Buttons on tap, 6 Card, 7 Guide script, 8 Audiences, 9 Lenses
4. **Detail Card** · the design every card and page follows
   0. Preview & Test (LAB ONLY)
   1. Card · sheet, look, sound, next card peek, mini player
   2. Sections · all sections, each section
   3. Blocks · each block kind's defaults
   4. Templates · card starters, block templates, page templates
   5. Card Controls · navigation bar, jumps, top bar, page chrome, locate button, sticky action, contents sheet, hints (a view), loading and states
   6. See it as · the lenses' settings and the wall's topics
5. **Library** · the wall's reusable media and looks
   1. Media files · by home: Wall, Zones, POIs, Routes (+ Framework stock); filters
   2. Media components · by home (switch: by what it does)
   3. Looks · In a card, On the wall, On tap, Markers, Card parts
   4. Wall Kits (after P6)
   - help, not a section: the Kinds and cues reference (D5)
6. **Experiences** · across places, in an order or with a goal
   1. Routes · stops, each with a target, a guide line and a page
   2. Games · hunts, quiz rallies
   3. Moments · wall-wide timelines (D11)
7. **Guide** · the mascot and everything it says or does
   1. The mascot · 2 The tour · 3 Games on the tour · 4 The mascot speaks up · 5 Ask the mascot · 6 Preview & Test
   - read only: Lines that play media
8. **Languages & Terms** · the words in every language
   1. Languages · 2 Terms · 3 Texts check

Outside the tabs: the profile bar (the visitor's profile, a Lab stand-in), Undo / Redo, the phone's preview bar (LAB ONLY).

---

## 1 · The model in one screen

### 1.1 · The layers, from code to visitor

The starting proposal is confirmed, with three corrections (below the table).

| # | Layer | One sentence | Owner (where it is edited) | Needed? |
|---|---|---|---|---|
| 1 | **Kinds** | What a thing *can* be and do: its controls, knobs, presentations, Calm and Reduced forms, cost, default cue. Written in code, never edited. | Code. Shown as help in every "Add…" menu (D5). | Yes. |
| 2 | **Library content** | **Media files** (one record per file, in a home folder) and **media components** (one or a few files plus their own content: captions, hotspots, tour stops, 3D animations). Reusable on any surface. | Library › Media files, › Media components. | Yes. |
| 3 | **Looks** | A named way *one kind* looks and behaves in *one presentation*: which controls show, their defaults. Linked: editing a look changes every use ("Used by N", Undo). | Library › Looks (D3). The app's theme looks (Premium, Playful) stay in App › Design system. | Yes. |
| 4 | **Templates** | A ready-made *arrangement of several things*: a card's blocks, a block's element rows, a page's blocks. **Copied** when applied; nothing stays linked. | Detail Card › Templates. | Yes. |
| 5 | **Instances** | One place's or one page's concrete content: a POI's card filled from a template, a zone's wall media, a route stop's page. Each "Media here" is one instance. | Places › the place; Experiences › the page. | Yes. |
| 6 | **Experiences** | Routes, games and moments: they reference places and media, fire cues, and own pages. They never own a file. | Experiences. | Yes. |
| 7 | **App policy** | How much plays at once, the device tiers, the budget rules, what the visitor may change. | App › Policy, App › Screens › Settings and You. | Yes. |
| 8 | **Visitor settings** | How little: the visitor's choices (`P`), which can only make things quieter. | The app's Settings on the phone. The Editor only says what is offered. | Yes. |

**Corrections to the starting proposal:**
- **Kinds are several registries, one idea.** Block kinds (U `Runtime/Blocks/BlockKindDefinition.cs`), element kinds (U `Runtime/Blocks/Elements/ElementRegistry.cs`, B `core/catalogues.js:3`), media component kinds (M:360), cues (M:431), action types (W `27_tab_decisions.js:16`: "action types are framework code"), Wall Life kinds (W `01_data.js:31-41`), marker shapes. All are code; none is a tab.
- **"Panel" is a block.** The mock's panel (M:320) is "a block on a page" (EFFECTS §7: "panels (the card's blocks…)"). Unity, B and the card already call it a block. "Panel" is kept for the UI surface (D1).
- **Patterns are looks, not templates.** B's patterns are linked (`B:editor/shell.js:74` adds a slot to every row that uses a pattern; `B:editor/components.js:106`: "A pattern owns its rows' styles; a marker only fills its content"). Unity's block templates and card starters are copied (`U:DetailCard/BlockTemplates.cs:3-5`, `U:SpecificMarker/CardStarters.cs:3-5`). Both are kept, named apart (D4).

### 1.2 · Block, template, look, component: the four words

| Word | Is | Is not | Linked or copied | Example |
|---|---|---|---|---|
| **Media component** | a file (or a few) + its own content, shown by a kind's controls | a look (it has no style of its own) | referenced by every Media here that shows it | "Paço · 3D viewer" (M:301) |
| **Look** | named settings of one kind in one presentation | content (it holds no file and no words of a place) | **linked**: edit once, every use changes | "3D viewer · Kids" (M:343) |
| **Block** | one cell of a page: a kind (Story, Quick Facts, Inline…) with this page's content; may hold Media here cells | reusable (it belongs to one page, EFFECTS §8.11) | an instance | the Paço card's "Then and now" block (M:323) |
| **Template** | a ready-made list of blocks, or of a block's element rows, with looks but no content | linked | **copied** on apply ("Re-apply" adds back missing rows) | "AR point" starter (`B:editor/marker-tab.js:51`) |

All four are needed. A look answers "how does this kind look here?". A template answers "what do I start this page with?". A component answers "which media, with which captions?". A block answers "what is on this page, in which order?".

### 1.3 · One word per concept (the glossary, D1)

| Concept | Word on screen | Code / data | Retired words (and where they are used today) |
|---|---|---|---|
| a file in the Library | **Media file** | `D.media[]`, `media:<id>` (plan P5.3, EFFECTS §5.10) | "Element" (M:275); kept for UI atoms (U `ElementRegistry`) |
| a UI atom of a block (title, paragraph, picture row) | **Element** | U `BuiltInElements`, B `KINDS` | -- |
| a file + its controls and content | **Media component** | `D.library.components[]` (proposed; M `library.components`) | "Component" alone (M:296) |
| a button, chip, sheet, toast… | **Component** (UI) | U `Runtime/UI/Components/`, plan §2 | W's "Tag components / Action components" (`W:24_tab_app.js:482-483`) become On-tap looks |
| a cell of a page | **Block** | U `BlockKindDefinition`, `D.poi.card` | "Panel" (M:320) |
| a glass / solid / photo surface | **Panel** (UI component) | W `32_design.js:330` | -- |
| a named look of one kind | **Look** | `EffectDefinition` (EFFECTS §1) | "Preset" (M:335), "style" (W region / point / On-tap styles; B element styles) |
| a ready-made arrangement, copied | **Template** (and **Card starter** for a whole card) | U `BlockTemplates`, `CardStarters` | -- |
| a linked layout of element rows | **Block layout** | B `D.blocks.patterns` | "Pattern" (`B:core/state.js:96`) |
| "this media, on this surface, with this look, when this happens" | **Media here** | `EffectUse` | "use" (EFFECTS §7 already says so) |
| the guide's narrated tour of one place | **Tour** | `D.tour.guideSteps` (`B:guide/tour.js:7`) | -- |
| a walk across places | **Route** | `D.wall.routes[]` (proposed) | W's "Tours & routes" (`W:26_tab_experiences.js:5`); the cue "Tour step" (M:437) becomes **Route stop** |
| a wall-wide timeline the visitor starts | **Moment** | `D.wall.moments[]` (proposed) | the 3D component's clips become **Animations** (W `23_tab_specific.js:48` "Moments"); the mascot's moments stay "the mascot's moments" |
| glow / pulse on a marker | **Marker effect** | U `EffectDefaults` (`WallConfigData.cs:248`) | "Effects" (U Global Scene) |
| a section start, a divider | **Edges and dividers** | B `D.blocks.effects` | "Effects" (`B:editor/components.js:90`) |
| an effect played on the wall | **Wall effect** (a media component kind) | `EffectDefinition` | -- |

---

## 2 · Where does X go? (the decision tree)

Ask the questions in order. The first **yes** gives the one home.

1. **Is it code:** a new kind of thing, its controls, a cue, a shape type, a fixed rule a build check holds?
   → **Code.** It shows in the Editor only as help in the "Add…" menus and the "When" picker (D5).
2. **Does the visitor choose it on the phone?**
   → **The visitor (`P`).** Its Editor part is one row in App › Screens › Settings and You (offered or not) and the author's default in the node that owns the thing.
3. **Is it only a Lab or developer tool, never in the app?**
   → the owning tab's **Preview & Test**, marked LAB ONLY (`B:editor/shell.js`, `LAB_ONLY`).
4. **Is it a translation, a language, or a term?**
   → **Languages & Terms.** A word's first wording sits on its UI element's foldout (Aa); every visitor word is translated here (EFFECTS §8.10).
5. **Is it a file** (image, video, 3D, 360, sound, animation)?
   → **Library › Media files**, in the home of the place it was made for.
6. **Is it a file plus its own content and controls** (captions, hotspots, stops, 3D animations), or an effect with no file?
   → **Library › Media components** (EFFECTS §8.17: effects with no file are components too).
7. **Is it a named way one kind looks, which several places pick** (edit it once, all change)?
   → **Library › Looks.** The app's theme looks are the one exception: **App › Design system**.
8. **Is it a ready-made arrangement of several blocks or rows, copied when applied?**
   → **Detail Card › Templates.**
9. **Is it about the mascot itself, or a guide line that no single place or route owns** (tips, remarks, answers, the tour's rules)?
   → **Guide.** A place's tour lines → Places › the POI › Guide script. A route stop's line → Experiences › the route.
10. **Does it apply to the whole app:** every wall, the screens around the wall, the theme, what plays at once?
    → **App.**
11. **Does it act on every marker of this wall at once** (a system, a default, a per-level or per-category table)?
    → **Global Scene.**
12. **Is it set once for every card or page** (its chrome, its sections, a block kind's defaults)?
    → **Detail Card.**
13. **Does it belong to one place** (the wall, a zone, a POI): where it is, what plays on it, its buttons, its card's content, its tour?
    → **Places › that place**, in the foldout of its surface.
14. **Does it run across places, in an order or with a goal?**
    → **Experiences.**

If none says yes, the tree is missing a node: update this index first (§7).

### 2.1 · Fifteen worked examples

| # | Thing | Questions | Home |
|---|---|---|---|
| 1 | A new image of a POI | 5 | Library › Media files › POIs › that POI (`<wall>/media/pois/<poi>/`, EFFECTS §7). It reaches the card through a media component and a Media here cell in Places › the POI › 6 Card. |
| 2 | A new carousel kind | 1 | Code (a media component kind, e.g. `CarouselKind`, proposed in M:363). Its looks: Library › Looks › In a card. |
| 3 | A new card layout | 12, 8 or 7 | Three different things. How every card lays out its sections (scroll, tabs, pages, accordion): Detail Card › 1 Card › Look › Layout (`D.card.cardCfg.layout`, `B:editor/card-tab.js:23`). A ready-made sequence of blocks: Detail Card › 4 Templates › Card starters. A grid of element rows inside one block: Library › Looks › Card parts › Block layouts. |
| 4 | A new button style | 10 | App › 2 Design system › UI components › Buttons (W `32_design.js:326`; P3's `ButtonView` options). On tap's buttons use it; no second button look in On tap (W's override at `W:24_tab_app.js:415-420` is dropped, plan §2). |
| 5 | The guide's new line | 4, 9, 13 or 14 | A tip, remark or page: Guide › 4 The mascot speaks up › its item › Says. A step of a place's tour: Places › the POI › 7 Guide script. A route stop's line: Experiences › 1 Routes › the stop. Its other languages: Languages & Terms. |
| 6 | A new route | 14 | Experiences › 1 Routes (`wall.json`; `app.json` only when it crosses walls, M:451). |
| 7 | A game's rule | 1, 9 or 14 | A fixed rule: code. A setting of a mini-game inside a place's tour: Guide › 3 Games on the tour. A standalone game's setting (targets, found by, reward): Experiences › 2 Games. |
| 8 | A wall-wide night effect | 1, 7, 13 | The kind (Window light) is code. Its look ("Warm dusk", M:347): Library › Looks › On the wall. Placing it with its cue (Time / date): Places › the wall (or the zone over the windows) › On the wall. |
| 9 | A new language word | 4 | Its first wording on its UI element's foldout (Aa) in the tab that owns the element; its translations: Languages & Terms › 3 Texts check. A new language: Languages & Terms › 1 Languages. |
| 10 | The visitor's text size | 2 | The visitor (`P.profile.text`), in the app's Settings, always offered (`B:editor/app-tab.js:106-112`, `appSettingsRows`). The text steps themselves: App › 2 Design system › Type. |
| 11 | A 3D model's look for kids | 7 | Library › Looks › In a card › "3D viewer · Kids" (M:343). An audience may pick it: App › 1 Profiles (an audience picks named options, never values, `B:editor/app-tab.js:75`). |
| 12 | A block type | 1 | Code (U `BlockKindDefinition`, `Blocks/BuiltInBlocks.<Family>.cs`). Its defaults: Detail Card › 3 Blocks. Its uses: Places › the POI › 6 Card, Experiences › a page. |
| 13 | Today's map | 1, 7, 13 | The kind (`TodaysMapKind`, M:393) is code. Its looks: Library › Looks › On the wall. The one use: Places › the wall › On the wall, cue **Button** (EFFECTS §8.2). It needs Places › the wall › Georeference. Its entry in the menu: App › 3 Screens › Explore menu. |
| 14 | A marker shape | 1, 13 | The shape types (point, region, line, cells, whole wall, zone) are code. Drawing one: Places › the POI › 2 Position and shape, or Places › the zone. Its look: Library › Looks › Markers. The default per level: Global Scene › 2 Hierarchy Levels. |
| 15 | A cue | 1 | Code (the fixed `EffectCue` list, M:431). A media's cue is picked on its Media here row ("When"); the list shows as help in that picker. |

---

## 3 · The index (the target tree, in detail)

Each table is one tab. Columns: what the node **owns**; what it **never owns**, and the sibling that does; its **data**; its **Unity** counterpart; where it comes **from**.

### 3.1 · App

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 1.1 Profiles | the audiences' named picks (look, roundness, density, ornaments, the mascot's liveliness, guidance preset); the times; Who's exploring (where it is asked) | a look's values (→ Library › Looks, App › 2); the visitor's pick (→ `P`) | `D.app.audiences`, `D.app.times`, `D.app.onboarding` (`B:core/profile.js:23-30`) | `config.json` app settings (new) | B `ap:prof` (`B:editor/app-tab.js:81`), W `app_prof` (`W:24_tab_app.js:468`) |
| 1.2 Design system | the theme's tokens per look and mode: look and mode, colour, type, spacing and shape, depth and motion (incl. Under Reduce Motion: Fades / Cuts), the UI components' options (buttons, panels, controls, lists, navigation, sheets); Free colours (LAB ONLY) | a kind's look (→ Library › Looks); card chrome options (→ Detail Card › 5) | `D.theme` (`B:core/theme.js:18`), `D.wall.theme` (`:295`), `D.app.motion` (`B:services/motion.js:14`) | ThemeAsset, `Theme.default.uss`, `CardTokens.uss`, `Runtime/UI/Components/` | B `ap:look`, `ap:depth`, `ap:free` (`B:editor/app-tab.js:82-88`); W `app_ds` (`W:32_design.js:300-345`) |
| 1.3 Screens | Start; Onboarding (the Choose page); Main AR screen (action bar, search, category filter, where am I, help, wall labels, pointing); On tap (the default layout pick, the base button order and Auto rule, Coming soon, when the phone moves); Explore menu (which entries show); Settings and You (areas offered, the guide's choices, language); Capture and share (planned) | the content an entry opens (→ Experiences, Places); On-tap looks (→ Library › Looks › On tap); a place's buttons (→ Places › POI › 5) | `D.app.settings` (`B:core/state.js:32`), `D.app.main`, `D.app.explore`, `D.app.tap` (W) | UI Toolkit screens (new) | W `app_start`…`app_set` (`W:24_tab_app.js:470-500`); B `ap:set` (`B:editor/app-tab.js:87`) |
| 1.4 Sound and haptics | haptics, strength, sounds, volume, the moments table (which tap buzzes or clicks) | the guide's music (→ Guide › 2); sound media (→ Library) | `D.card.fb` (`B:phone/feedback.js:2`), to move to `D.app.feedback` (guess) | AudioSource one-shots; native haptics (`B:editor/card-tab.js:115`'s note) | B `s4h` (`B:editor/card-tab.js:116`) ⚡ moved |
| 1.5 Policy | showcase moments at once, loops in view, device tier, battery saver, "lower the phone", freeze frame; the visitor gate's rule (read only); packs and the pack meter (P5.3) | a wall's budget value (→ Places › the wall); a kind's cost (→ code) | `D.app.policy` (proposed; M `app.policy`, M:233) | `EffectDirector`, `EffectGateRule` (EFFECTS §1) | M App tab (M:921-945), new |
| 1.6 On every wall | App-level Media here (plays on every wall); App-level routes (links to Experiences); the App Library (only with several walls, EFFECTS §8.18) | wall-level media (→ Places › the wall) | `app.json` media here (M:398) | `EffectUse` at App scope | M (M:942-944) |

### 3.2 · Global Scene

The wall's marker *systems*. "Where things are" moved to Places; named looks moved to the Library (P4.0, call 18).

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 2.1 Categories | the category table: label, colour, icon | a POI's category pick (→ Places › POI › 1) | `config.json` categories | `DefaultCategoryStyles` | W `cats` (`W:21_tab_global.js:10`) |
| 2.2 Hierarchy Levels | each level: its layers (point, region, tag, model) and its look picks (marker, region, On-tap layout) | the looks themselves (→ Library › Looks) | `D.levels` (W) | Hierarchy Levels (`U:GlobalScene/…GlobalScene.cs:36`) | W `levels` (`W:21_tab_global.js:26`), U |
| 2.3 Labels, Text & Fonts | the marker labels' typography | a label's words (→ Places › POI › 1, translations → L&T) | `WallConfigData` label fields | `LabelsAndFonts.cs` | U (`GlobalScene.cs:12`), B locked (`B:editor/global-tab.js:8`) |
| 2.4 Marker defaults | the wall's default marker / badge / outline / marker-effect picks and their per-category tables | the named marker looks (→ Library › Looks › Markers) | `WallConfigData.effect_defaults` (`WallConfigData.cs:114`), badge, outline | `MarkerDesign.cs`, `Effects.cs` (`GlobalScene.cs:16-32`) | U, B locked |
| 2.5 Orientation · LOD · Zoom · Displacement | how markers face, thin out, zoom and make room | a single POI's override (→ none: picks only) | `WallConfigData` | `Orientation.cs`, `LodZoom.cs`, `Displacement.cs` | U, B locked |
| 2.6 Select, Filter & Search | selection, filters, results, keyword fields | synonyms (→ L&T › 2 Terms, `B:editor/global-tab.js:5`) | `WallConfigData` search | `SearchFilter.cs` | U, B |
| 2.7 Test & validate | the measured alignment error (developer); the domain tests | — | `D.test` (W) | each section's Test | W `rs_test` (`W:21_tab_global.js:39`) |

### 3.3 · Places (was Specific Marker)

A tree: the wall, then its zones (shapes with no card), then its POIs (each opens a card). Picking a node shows its foldouts. Every Media here is edited here, on its target (EFFECTS §5.9, §7).

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 3.1 The wall | name; Immersal map id; reference photo; planes and their photo poses (EFFECTS §8.5); Georeference (tie points, fit); Budget (value + meter); **On the wall** Media here; **Everything on this wall** (read only, each row says where it is edited) | the budget rules (→ App › 5); the marker systems (→ Global Scene) | `D.wall` (`WallConfigData`, `immersal_map_id` at `WallConfigData.cs:12`); M `walls[]` (M:237-255) | `WallConfigData`, `ImmersalWallTracker` | M (M:764-779), W `wall`, `georef` (`W:21_tab_global.js:5-9`) |
| 3.2 A zone | name, shape (area, line, point); **On the wall** Media here; its media home | a card (zones have none) | `D.wall.zones[]` (proposed; M:256) | `WallZone` (EFFECTS §1) | M, new |
| 3.3.1 POI · Identity | name, category, level, keywords and summary, Ready / Coming soon, status | the category table (→ Global Scene › 1) | `D.wall.pois[]` (SCREENS_MAP collision 10) | Specific Marker › Search keywords (`SpecificMarker.cs:270`) | W `id_` (`W:23_tab_specific.js:16`), U |
| 3.3.2 Position and shape | position, region shapes, knots (in the wall's map frame) | the shape types (→ code) | `poi.position`, `poi.world.shapes` | Position (`SpecificMarker.cs:243`), `MarkerSceneEdit.cs` | W `pos_`, `shapes_` (`W:23_tab_specific.js:20-28`), U |
| 3.3.3 Marker look | picks only: point look, region look, On-tap layout (default: its level's) | values (→ Library › Looks; plan §2 "never overridden one by one") | `poi.world.point_style`, `style_override`, `on_tap.tap_layout` | Marker Style, Badge Style, Outline (`SpecificMarker.cs:251-264`) | W `rest_`, `tap_` (`W:23_tab_specific.js:22,29`), U |
| 3.3.4 On the wall | this POI's Media here on the wall (W's Alive rows become these) | the media (→ Library) | `D.wall.mediaHere[]` surface `wall` (proposed; M:396) | `EffectUse` | M (M:794-796), W `content_` (`W:23_tab_specific.js:30`) |
| 3.3.5 Buttons on tap | the quick buttons shown when the marker is tapped (Media here, surface `buttons`); Automatic or by hand (D10) | the button order and look (→ App › 3 On tap, App › 2) | surface `buttons` (M:410-412) | new | M (M:797-801), W `acts_` (`W:23_tab_specific.js:31`) |
| 3.3.6 Card | Sections on this card; Card starter (applies a template); the blocks in order with their picks (section, entrance, tap, look); each block's content and Media here cells; the pages (Story, Gallery, Header / hero); the card's warnings | block kinds' defaults (→ Detail Card › 3); templates (→ Detail Card › 4) | `D.poi.card` (`B:core/content.js:3`), `D.poi.story` (`:13`), `D.poi.hero` (`B:card/hero.js:2`), `D.poi.poiSec` (`B:card/sections.js:19`) | Card Content (`SpecificMarker.cs:273`), `CardStarter.cs`, `ComposedBlock.cs` | B `m0`, `mcard`, `mpages` (`B:editor/marker-tab.js:35-47`), U |
| 3.3.7 Guide script | the place's tour: steps, words, Tell me more, the step's time; the place's game words (quiz questions, guess, Don't say it!, Find it), jokes | the tour's rules (→ Guide › 2); a game's settings (→ Guide › 3) | `D.tour.guideSteps` (`B:guide/tour.js:7`), `D.tour.tourQ`, `tourGuess`, `tourWord`, `tourFind`, `ptJokes` (`B:guidance/catalog.js:205-668`) | GuideTour (new) | B `m3` (`B:guide/tour.js:168`) |
| 3.3.8 Audiences | what each audience reads on this place; which blocks each audience sees | the audiences (→ App › 1) | `D.words.ov` (`B:audiences/audiences.js:16`), `D.app.audiences[a].hidden` | new | B `m4` (`B:audiences/audiences.js:80`) |
| 3.3.9 Lenses | this place's topic tags on blocks, rows and steps | the topics list (→ Detail Card › 6) | `D.wall.tags` (`B:audiences/lenses.js:6`) | new | B `m5` (`B:audiences/lenses.js:52`) |

### 3.4 · Detail Card

The design every card follows, set once for the wall. No place's content lives here. Experience pages use the same block kinds and templates.

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 4.0 Preview & Test | the demo card, the reference marker, Focus on what I edit, Show each row's demo (LAB ONLY) | anything the visitor sees | `LAB.test`, `LAB.rowDemo` | none (Lab) | B `s0` (`B:editor/card-tab.js:14`, `B:editor/demo.js:62`) |
| 4.1 Card | Sheet (enabled, opens at, half height, tap outside), Look (layout, top band), Sound (two sounds at once, keep audio), Next card peek, Mini player | the media folder (→ Library); haptics (→ App › 4) | `D.card.cardCfg` (`B:card/sections.js:8`) | Card Container (`U:DetailCard/…DetailCard.cs:47`) | B `s1` (`B:editor/card-tab.js:19-26`), U |
| 4.2 Sections | all sections (look, start, divider, colour, intensity, tint, block order); each section (name, icon, colour, start, shown, its block kinds) | a place's hidden sections (→ Places › POI › 6) | `D.card.secCfg`, `D.card.sections` (`B:card/sections.js:9-10`) | Sections (`DetailCard.cs:48`) | B `s2` (`B:editor/card-tab.js:28-46`), U |
| 4.3 Blocks | each block kind: enabled, default look, its own options, its preview (entrance, tap, Open Row), its full page (chrome, starts with) | a block's look values (→ Library › Looks › Card parts); a place's blocks (→ Places) | `D.card.blockDefs` (`B:card/blocks.js:20`) | Block Library: kind, family, enabled, default variant (`DetailCard.cs:205-224`) | B `s3b` (`B:editor/card-tab.js:102-108`), U |
| 4.4 Templates | Card starters (Simple, Rich, AR, From scratch); Block templates ("Story -- magazine", "Story -- short", a wall's own); Page templates for experience pages (new) | linked layouts (→ Library › Looks › Card parts › Block layouts) | `card_settings.block_templates`; starters in code | `BlockTemplates.cs`, `CardStarters.cs` | U; B starters (`B:editor/marker-tab.js:51`), "Save as template…" (`:78`) |
| 4.5 Card Controls | Navigation Bar, Jumps, Top Bar, Page Chrome, Locate Button, Sticky Action, Contents sheet (planned), Hints (a view of the guidance), Loading and states | Settings (→ App › 3); the picture viewer's and video player's options (→ Library › Looks › In a card) | `D.card.ctl` (`B:card/sections.js:17`), `D.card.states` (`B:card/states.js:2`) | Navigation, Locate Button, Card Components (`DetailCard.cs:49-52`) | B `s5` (`B:editor/card-tab.js:65-75`, `B:card/hints.js:63`, `B:card/states.js:43`), U |
| 4.6 See it as | lenses on / off, the minimum tags, the wall's topics | a place's tags (→ Places › POI › 9) | `D.card.lensCfg`, `D.wall.lenses` (`B:audiences/lenses.js:2-5`) | new | B `s8` (`B:audiences/audiences.js:66`) |

### 3.5 · Library

Per wall for now (EFFECTS §7). Only reusable things. Each item shows "Used in N places", with a link to each.

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 5.1 Media files | one record per file: home, type, source, licence, AI record, evidence and certainty, LODs, still fallback, label, review state, pack, versions (§8.15); "Add" copies the file to the home of what is selected; the framework's stock media (read only) | where it plays (→ Places, Experiences, Detail Card's blocks) | `D.media[]` (plan P5.3), `library.json` | Media Library (new); `CardDefaultMedia` folds in | M (M:275-295, M:851-867), B `s1m`, `s6m` ✱ |
| 5.2 Media components | a kind + its files by reference + its own content (caption, labels, hotspots, image-tour stops, 3D animations); effects with no file too | a look (→ 5.3); a place (→ Places) | `D.library.components[]` (proposed; M:296-319) | `*Kind` (proposed, M:361-394) | M (M:868-873), W `acts_` 3D model (`W:23_tab_specific.js:46-50`) |
| 5.3 Looks | named looks of one kind and one presentation: shown controls, defaults, scope (framework / this wall), based on (one level, §8.9), used by N. Groups: **In a card**, **On the wall**, **On tap** (layouts, tags, button groups), **Markers** (point, region, badge, outline, marker effects), **Card parts** (element styles, block layouts, motions, interactions, edges and dividers) | content (→ 5.1, 5.2); the app's theme (→ App › 2) | `D.library.looks[]` (proposed; M:335-358); `D.blocks.styles`, `.motions`, `.inter`, `.effects`, `.patterns` (`B:core/state.js:33-96`) | `EffectDefinition`, `EffectLibrary` | M presets, W styles (P4.0), B `s3e`, `s3p`, `s4m-s4f` (D3) |
| 5.4 Wall Kits | named sets of looks and components copied onto a wall, "Compare with the kit" | — | (after P6) | `WallKit` | EFFECTS §5.7 |
| help | the Kinds and cues reference: each kind's controls, knobs, presentations, cost, tier, Calm and Reduced forms, default cue; each cue's meaning | nothing editable | code | the kind registries | M (M:889-899) → D5 |

### 3.6 · Experiences

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 6.1 Routes | name, type (itinerary, circuit), theme, minutes; stops (target place, guide line, page of blocks); route-only media home `media/routes/<route>/` (§8.14) | the media on the wall that a stop fires (→ Places, cue Route stop) | `D.wall.routes[]` (proposed; M:443-456) | new | M (M:903-915), W `tours` (`W:26_tab_experiences.js:5`) |
| 6.2 Games | hunts (targets, found by, reward), quiz rallies (choices, answer), each with its page | a place's questions (→ Places › POI › 7, D12); the mini-games inside a tour (→ Guide › 3) | `D.wall.games[]` (proposed; M:457-462) | new | M, W `games` (`W:26_tab_experiences.js:12`) |
| 6.3 Moments | wall-wide timelines the visitor starts (the 1755 earthquake, day to night): an order of existing Media here, by reference | a single toggle (→ Places › the wall › On the wall, cue Button) | `D.wall.moments[]` (proposed) | Timeline (guess) | W `moments` (`W:26_tab_experiences.js:9`) → D11 |

### 3.7 · Guide

Unchanged from B's six sections (`B:editor/guide-tab.js:16-21`); the details are in `PROTOTYPE_STRUCTURE.md` (`editor/guide-tab.js`, `guidance/editor.js` rows).

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 7.1 The mascot | who, look (model tools LAB ONLY), voice and guide (sets, coverage, speed, a line with no recording), speech on screen, manner, the mascot's moments | which voice choices the visitor sees (→ App › 3 Settings) | `D.guide`, `D.guide.voice` (`B:core/state.js:12-21`) | `GuideConfig`, `GuideVoiceSettings` (call 12) | B `s7mascot`, `s7vg` |
| 7.2 The tour | fixed rules, tour from the card, Tell me more, music, captions, focus, invite to try, guide panel, ways in, the end | a place's script (→ Places › POI › 7) | `D.guide.*`, `D.tour.tours` | GuideConfig | B `gt1` |
| 7.3 Games on the tour | the tour's mini-games: on, rhythm, who plays, their rules | their per-place words (→ Places › POI › 7); standalone games (→ Experiences › 2) | `D.guidance` group `ontour` | new | B `gd:g:ontour` |
| 7.4 The mascot speaks up | tips, remarks, play, walkthroughs, first pages; limits and presets | the card's hints' look (→ Detail Card › 5 shows a view) | `D.guidance` (`B:guidance/catalog.js:21`) | `GuidanceCatalog` asset | B `gt4` |
| 7.5 Ask the mascot | what the visitor sees, what it knows, the engine | — | `D.agent` (`B:agent/agent.js:2`) | GuideConfig (Ask) | B `gt3` |
| 7.6 Preview & Test | Start the app, Today is, the visitor, Simulate a visit, the voice test (LAB ONLY) | — | `LAB`, `ui` | none | B `gt0` |
| read only | Lines that play media (Media here with cue Guide line) | editing them (→ Places, on the target) | computed | — | M (M:817-822) |

### 3.8 · Languages & Terms

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 8.1 Languages | the wall's languages, locales, Ready for visitors, fallback, Opens in | the visitor's language (→ `P.profile.lang`) | `D.wall.langs` (`B:services/language.js:22`) | `LanguageService`, `CardLanguageRule` | B `w1` (`B:editor/words-tab.js:43`) |
| 8.2 Terms | the glossary and the search's synonyms | — | `D.wall.terms` (`B:card/terms.js:3`), `D.words.glossary` (`B:card/sections.js:20`) | `CardGlossary.cs` | B `w2` (`:54`), U |
| 8.3 Texts check | every visitor word in one list by owner, each language; ↺ back to the framework's wording; new owners from the organisation: captions, image-tour texts, disclosure labels, button labels, block names, route stop lines (§8.10) | a word's first wording (→ its UI element's Aa) | `D.words.tx` (`B:core/words.js:416`) | `CardStrings.asset`, `CardTexts.cs` | B `w3` (`:60`), U |

---

## 4 · The inventory map (every existing foldout, mapped)

### 4.1 · B (the home Lab)

Tab order today: Global Scene, Specific Marker, Detail Card (`B:page/page.html:25-27`), then Guide after Detail Card (`B:editor/guide-tab.js:62-63`), App after Guide (`B:editor/app-tab.js:22-23`), Languages & Terms last (`B:editor/words-tab.js:91`).

**Global Scene** (`B:editor/global-tab.js:2-11`)

| Today | Target | Flag |
|---|---|---|
| Labels, Text & Fonts (locked) | 2.3 | |
| Marker; Badge; Outline; Effects (locked) | 2.4; named looks → 5.3 Markers | ⚡ "Effects" = marker effects (glossary) |
| Orientation; LOD; Zoom; Displacement (locked) | 2.5 | |
| Hierarchy Levels (locked) | 2.2 | |
| Select, Filter & Search (Synonym Groups link to Terms) | 2.6; synonyms 8.2 | |
| 11 · Onboarding hints › Wall hint (a link to the guide) | 7.4 | a link row, fine |

**Specific Marker** (`B:editor/marker-tab.js:33-49`)

| Today | Target | Flag |
|---|---|---|
| Marker (select) | the Places tree | |
| Position & Visual, Labels (locked, `:33`) | 3.3.2, 3.3.3 | |
| 0 · Sections on this card (`:35`) | 3.3.6 | |
| 1 · The card: Card starter (`:61`), blocks, warnings (`:54-58`), per-block picks (`:66-75`) | 3.3.6; starters' definitions 4.4 | ✱ block "Look" pick per POI is fine (a pick); its values → 5.3 |
| 2 · Pages: Story (rows, styles, preview rows), Gallery, Header (`:88`) | 3.3.6 | hero and pages pick files from `ASSETS` (`:89-91`); → `media:<id>` (5.1) |
| "Save as template…", "Save these rows as a pattern…" (`:78`) | 4.4 and 5.3 Block layouts | ⚡ DC7 |
| 3 · Guide script (`B:guide/tour.js:168`, joined by `autotour.js:536`, `tell-more.js:96`, `guidance/editor.js:848,1278`) | 3.3.7 | |
| 4 · Audiences (`B:audiences/audiences.js:80`) | 3.3.8 | |
| 5 · Lenses (`B:audiences/lenses.js:52`) | 3.3.9 | |

**Detail Card** (`B:editor/card-tab.js:7-82`, joiners `:100-120`)

| Today | Target | Flag |
|---|---|---|
| Open to level, Find, category chips (`:11-12`) | Editor tools (every tab) | |
| 0 · Preview & Test (`:14`; Show each row's demo `B:editor/demo.js:62`) | 4.0 | |
| 1 · Card › Sheet, Look, Sound (`:19-26`); Next card peek, Mini player (`B:editor/texts.js:54-56`) | 4.1 | |
| 1 · Card › Media: Media folder, Own stock media (`B:editor/texts.js:51-53`) | 5.1 | ✱ DC10 |
| 2 · Sections (`:28-46`) | 4.2 | |
| 3 · Blocks & Components › Elements (`:49`) | 5.3 Card parts › Element styles (D3) | ⚡ DC1 (word), DC5 (media kinds) |
| 3 › Patterns (`:50`) | 5.3 Card parts › Block layouts (D4) | ⚡ DC7 |
| 3 › Blocks (`:51-59`, by section `:102-108`; own options `B:card/blocks.js:83-87`) | 4.3 | |
| 4 · Motion & Effects › Motion, Interaction, Effects (`:62`) | 5.3 Card parts (D3) | ⚡ DC30 ("Effects") |
| 4 › Feedback (`:116`) | 1.4 | ✱ DC12 |
| 5 · Card Controls (renamed at `:120`): Navigation Bar, Jumps, Top Bar, Page Chrome, Locate, Sticky (`:65-75`) | 4.5 | |
| 5 › Picture viewer, Video player, Placed model chip (`B:card/controls.js:93-95`) | viewer and player options → 5.3 In a card; chip → 4.5 | ⚡ DC19 |
| 5 › Settings panel (`B:editor/texts.js:71`) | 1.3 Settings and You | ✱ DC11 |
| 5 › Contents sheet (planned, `B:editor/texts.js:73`) | 4.5 | |
| 5 › Hints (a view, `B:card/hints.js:63`), Loading & states (`B:card/states.js:43`) | 4.5 | a view, fine |
| 6 · Shared Content › Card Texts, Glossary (`:77-80`) | 8.3, 8.2 | ✱ DC9 |
| 6 › Default Media (`:79`) | 5.1 (framework stock) | ✱ DC10 |
| 6 · See it as (`B:audiences/audiences.js:66`) | 4.6 | numbered "6" like Shared Content: two sixes |
| 7 · Guide (`B:guide/tour.js:163`; taken to the Guide tab) | 7.x | ⚡ DC27 (code home) |
| json "config.json · card_settings" (`:81`) | 4 (each tab keeps its json) | |

**Guide** (`B:editor/guide-tab.js:16-21`): 1-6 map one to one onto 7.1-7.6. Music (`B:guide/tour.js:151-158`) → 7.2, its tracks → 5.1 (⚡ DC22).

**App** (`B:editor/app-tab.js:76-88`)

| Today | Target | Flag |
|---|---|---|
| Profiles › Audience, Time, Who's exploring, Audience in Settings | 1.1 | |
| Look and mode; Depth and motion (incl. Under Reduce Motion) | 1.2 | edits `D.wall.theme`: the wall's picks (guess: becomes app-wide only with a second wall) |
| Settings (`ap:set`) | 1.3 Settings and You | |
| Free colours (LAB ONLY) | 1.2 | |

**Languages & Terms** (`B:editor/words-tab.js:43-60`): 1 Languages → 8.1, 2 Terms → 8.2, 3 Texts check → 8.3.

### 4.2 · W (the frozen World Editor Lab)

Tabs: Global, Specific, Experiences, App, Decisions (`W:28_editor_shell.js:12`).

| W today | Target | Flag |
|---|---|---|
| App › 0 Profiles (`W:24_tab_app.js:468`) | 1.1 | settled: B's profile model (SCREENS_MAP collision 2) |
| App › 1 Design system (`W:32_design.js:300-345`) | 1.2 | ⚡ its "Panels" are surfaces (DC3) |
| App › 2 Start, 3 Onboarding, 4 Main AR screen (`W:24_tab_app.js:470-479`) | 1.3 | |
| App › 5 On tap › Base elements (`:481`, `:403-421`) | 1.3 On tap (order, Auto) | ✱ DC18 with per-POI buttons |
| App › 5 › Tag components, Action components, On-tap styles (`:482-484`) | 5.3 On tap (P4.0) | ⚡ DC2 ("components") |
| App › 5 › Coming soon; When the phone moves (`:485-489`) | 1.3 On tap | |
| App › 6 Explore menu (`:490-492`) | 1.3 Explore menu (entries only) | settled: content in Experiences (DC14) |
| App › 7 Settings and You (`:493-500`) | 1.3 | settled: one Settings (collision 1) |
| Global › 1 Wall, Geo-reference (`W:21_tab_global.js:5-9`) | 3.1 | ⚡ DC17 |
| Global › 1 Categories (`:10`) | 2.1 | |
| Global › 2 Looks: Point styles, Region styles, Tag styles, Model styles (`:17-23`) | 5.3 Markers, On tap, On the wall (P4.0) | settled by call 18 |
| Global › 3 Hierarchy Levels (`:26`) | 2.2 | |
| Global › 4 Wall Life (`:30`), Ambient sound (`:32`) | 3.1 / 3.2 On the wall; kinds → code | ⚡ DC31 (kinds), DC23 (K6) |
| Global › 5 Orientation, LOD, Zoom, Displacement, Search (locked, `:35`); Wayfinding (`:36`) | 2.5, 2.6; wayfinding → 1.3 Main AR › Pointing | |
| Global › 6 Test, config.json (`:39-42`) | 2.7 | |
| Specific › 1 Identity (`W:23_tab_specific.js:16`) | 3.3.1 | |
| Specific › 2 Position (`:20`) | 3.3.2 | |
| Specific › 3 Presentation › At rest, Shapes (`:22-28`) | 3.3.3, 3.3.2 | |
| Specific › 3 › On tap (`:29`, with per-POI overrides) | 3.3.3 (a layout pick) | settled: overrides become a pick (plan §2) |
| Specific › 3 › Alive · Wall Life rows (`:30`) | 3.3.4 | |
| Specific › 4 Content for actions: 3D model, 360, Today on the map, Then & now, Quiz (`:31`, `:46-56`) | 5.2 components; 3.3.5 buttons; quiz → 3.3.7 | ⚡ DC8, DC15 |
| Specific › 5 Card (locked, `:32`) | 3.3.6 | |
| Experiences › Tours & routes (`W:26_tab_experiences.js:5`) | 6.1 | ⚡ DC13 ("tour") |
| Experiences › Moments on the wall (`:9`) | 6.3 | D11 |
| Experiences › Games (`:12`) | 6.2 | ⚡ DC15 |
| Experiences › Wall layers (planned, `:16`) | 3.1 On the wall (cue Button) + 1.3 Explore entry | |
| Experiences › Capture & share (planned, `:17`) | 1.3 (planned) | |
| Decisions (`W:27_tab_decisions.js`) | dropped | settled: call 14 |

### 4.3 · U (Unity's POI Editor)

Three tabs: Global Scene, Specific Marker, Detail Card (`U:POIEditorToolWindow.cs:18-23`).

| Unity today | Target | Flag |
|---|---|---|
| Global Scene › Labels, Text & Fonts; Marker; Orientation; Badge; Outline; Effects; Hierarchy Levels; LOD; Zoom; Displacement; Select, Filter & Search (`U:GlobalScene/…GlobalScene.cs:12-52`) | 2.2-2.6; named marker looks → 5.3 | proposed: `MarkerVisualSettings` presets (call 14) |
| Specific Marker › Position; Marker Style; Badge Style; Outline; Search keywords; Card Content (`U:SpecificMarker/…SpecificMarker.cs:243-273`) | 3.3.2; 3.3.3; 3.3.3; 3.3.3; 3.3.1; 3.3.6 | Marker / Badge style values per POI → picks |
| Specific Marker › Card Content › Card Starter (`CardStarters.cs`), composed block (`ComposedBlock.cs`) | 4.4 (definitions), 3.3.6 (apply) | |
| Detail Card › Card Container; Sections; Navigation; Locate Button (`U:DetailCard/…DetailCard.cs:47-50`) | 4.1; 4.2; 4.5; 4.5 | |
| Detail Card › Block Library (`:51`, kind, family, enabled, default variant `:205-224`); Templates (`BlockTemplates.cs`) | 4.3; 4.4 | |
| Detail Card › Card Components (Open Row, Page Chrome; `CardComponents.cs:1-5`) | 4.5 | ⚡ DC2 ("components") |
| Detail Card › Card Texts; Glossary; Default Media (`DetailCard.cs:53-55`) | 8.3; 8.2; 5.1 | ✱ DC9, DC10 |

### 4.4 · M (the organisation mock)

Tabs: Card, Guide, Marker, Languages & Terms, Global, App, Library, Experiences (M:947).

| Mock today | Target | Flag |
|---|---|---|
| Card › Card of (POI) + Panels of this card (M:810-816) | 3.3.6 (the instance); 4.x stays the design | ✱ DC4 |
| Guide › Lines that play media; Route stop lines (M:817-822) | 7 read only; 6.1 | |
| Marker › Places tree, inspector, On the wall, Buttons on tap, Georeference, Everything on this wall (M:764-803) | 3.1-3.3 | |
| Languages & Terms (M:823-826) | 8.3 (the open question is settled by §8.10) | |
| Global › "keeps only the app-wide look" (M:827-829) | 2 keeps the marker systems; the app's look is 1.2 | ⚡ the note contradicts B and U (D8) |
| App › Policy, budget, visitor gate, On every wall, App Library, App-level routes (M:921-945) | 1.5, 3.1 (budget value), 1.6 | ⚡ DC17 (budget) |
| Library › 1 Elements (M:851-867) | 5.1 | ⚡ DC1 (word) |
| Library › 2 Components (M:868-873) | 5.2 | grouping D6 |
| Library › 3 Panels (M:874-880) | dropped (blocks belong to one page, §8.11) | ✱ DC4 |
| Library › Presets (looks) (M:881-888) | 5.3 | |
| Library › Kinds reference, Cues (M:889-899) | help (D5) | ⚡ DC26 |
| Experiences › Routes, Games (M:903-919) | 6.1, 6.2 | |

### 4.5 · Duplicates and conflicts, with recommendations

| # | Kind | What | Where (cited) | Recommendation |
|---|---|---|---|---|
| DC1 | ⚡ word | "Element" = a UI atom and a media file | `B:core/catalogues.js:3`, U `ElementRegistry.cs`; M:275 | "Media file" for files (D1) |
| DC2 | ⚡ word | "Component" names five things | M:296; plan §2 Components; `W:32_design.js:326-335`; `W:24_tab_app.js:482-483`; `U:DetailCard/…CardComponents.cs:3`; `B:editor/components.js:114` | "Media component" in the Library; "component" for the UI registry only (D1) |
| DC3 | ⚡ word | "Panel" = a card block, a UI surface, the guide panel | M:320; `W:32_design.js:330`; `B:editor/texts.js:3` (`s7dock`) | "Block" for the card cell (D1) |
| DC4 | ✱ | A POI's card blocks are edited in three places | `B:editor/marker-tab.js:46`, U `SpecificMarker.cs:273`; M:814; M:874-880 | Places › POI › 6 Card only; Detail Card is the design; Library › Panels dropped (D2) |
| DC5 | ⚡ | Media kinds are defined three times: B element kinds with styles, block kinds, mock component kinds | `B:core/catalogues.js:3-10`, `B:core/state.js:70`; `B:core/catalogues.js:50`, BLOCKS_MAP §0; M:360-378 | One media component kind each; the media block kinds hold one media component (D13); B's media element styles become In-a-card looks |
| DC6 | ✱ | Named looks live in six homes | `B:core/state.js:33-96`; `W:21_tab_global.js:17-23`; `W:24_tab_app.js:482-484`; `WallConfigData.cs:248`; M:335 | Library › Looks (D3; P4.0 already moves W's) |
| DC7 | ⚡ | Patterns are linked, templates are copied, both called templates in places | `B:editor/shell.js:74`, `B:editor/components.js:106`; `U:DetailCard/BlockTemplates.cs:3-5`; `B:editor/marker-tab.js:78` | Keep both, named apart (D4) |
| DC8 | ⚡ | The 3D configuration's home | MEDIA_MAP §0 decision 2 (call 14: "its home the card block"); EFFECTS §7 (components in the Library) | The Library media component (D9) |
| DC9 | ✱ | Card words and glossary shown in Detail Card and in Languages & Terms | `B:editor/card-tab.js:77-80`, U `CardTexts.cs`, `CardGlossary.cs`; `B:editor/words-tab.js:54-60` | Languages & Terms only; settled by §8.10 |
| DC10 | ✱ | Media homes in the card and in the Library | `B:editor/texts.js:51-53`; `B:editor/card-tab.js:79`, U `CardDefaultMedia.cs`; EFFECTS §7 | Library › Media files (framework stock + `_wall`) |
| DC11 | ✱ | Two Settings | `B:editor/texts.js:71`; `B:editor/app-tab.js:87` | App › Screens › Settings and You; settled by collision 1 |
| DC12 | ✱ | Haptics and sounds under the card, but app-wide | `B:editor/card-tab.js:116`; SCREENS_MAP collision 15 | App › 4 Sound and haptics; settled by collision 15 |
| DC13 | ⚡ word | "Tour" = one place's narrated tour, W's routes, and the mock's cue "Tour step" | `B:guide/tour.js:7`; `W:26_tab_experiences.js:5`; M:437 | "Route" for walks; the cue becomes "Route stop" (D1) |
| DC14 | ⚡ | Experiences: folded into App › Explore (call 14) or a tab (§7) | plan line 215; EFFECTS §7 | The tab (the later decision); App › Explore lists entries only (W already says so, `W:24_tab_app.js:492`) |
| DC15 | ⚡ | Games in three places | `B:editor/guide-tab.js:18`; `B:guidance/catalog.js:605-668`; `W:26_tab_experiences.js:12`, `W:23_tab_specific.js:54`; M:457 | Boundaries in §3.6-3.7; one question bank per place (D12) |
| DC16 | ⚡ word | "Moments" = W's wall timelines, a 3D model's clips, the mascot's moments, guidance's Fun moments | `W:26_tab_experiences.js:9`; `W:23_tab_specific.js:48`; `B:editor/guide-tab.js:40` | Glossary (D1) |
| DC17 | ⚡ | The wall record is split: W's Global, the mock's Marker tree, the mock's App tab (budget) | `W:21_tab_global.js:5-9`; M:770-775; M:931-935 | Places › the wall (D8) |
| DC18 | ✱ | Buttons on tap: app-wide Auto list and per-POI lists | `W:24_tab_app.js:403-412`; `W:23_tab_specific.js:31`; M:797-801 | Automatic from the place's media, by hand as an option (D10) |
| DC19 | ⚡ | The viewer's and player's options in Card Controls and in the media looks | `B:card/controls.js:93-94`; M:340 | The looks (5.3 In a card) |
| DC20 | ✱ (fine) | Card Controls › Hints is a view of the guidance | `B:card/hints.js:63` | Keep it as a read-only view with a link |
| DC21 | ⚡ (settled) | W's per-POI On tap value overrides | `W:23_tab_specific.js:29` | A layout pick (plan §2) |
| DC22 | ⚡ | The guide's music tracks are files outside the Library | `B:guide/tour.js:39`; EFFECTS §5.23 | The tracks become media files (framework / app scope); Guide › 2 picks one (guess) |
| DC23 | ⚡ | Wall Life K6 "Screen guest" lives on the screen, not one of the five surfaces | `W:01_data.js:41`; EFFECTS §7 | Open. A guess: a placement "screen edge" of On the wall, so it keeps the cue and the budget |
| DC24 | ✱ (fine) | B's Global Scene shows locked copies of Unity's sections | `B:editor/global-tab.js:8-11` | They become the real 2.x rows in P4 |
| DC25 | ⚡ (settled) | "Lens" = W's category filter and B's See it as | SCREENS_MAP collision 16 | B keeps "lens" |
| DC26 | ⚡ | Code lists shown as Library content | M:847, M:889-899 | Help (D5) |
| DC27 | ⚡ code | The Guide tab's foldouts are built inside the Detail Card's document | `B:editor/card-tab.js:5-7`, `B:guide/tour.js:163` | A ratchet: each moves to `edGuide.html` when touched (plan §2, Editor row) |
| DC28 | ⚡ word | "Effects" = marker glow, card edges and dividers, wall effects | `U:GlobalScene/…GlobalScene.cs:32`; `B:editor/components.js:90`; EFFECTS §1 | Glossary (D1) |
| DC29 | ⚡ | Wall Life kinds overlap the mock's wall kinds (K1 Repaint ≈ Restyle, K2 ≈ Living panel / Curtains, K5 = Particles); K3 Hinged piece and K4 Agent on a path have no mock kind | `W:01_data.js:31-41`; M:379-392 | One list of wall kinds; K3 and K4 join it as media component kinds (guess) |
| DC30 | ⚡ scope | The App tab's look writes the wall's picks | `B:editor/app-tab.js:28-36, 82-85` (`D.wall.theme`) | Keep until a second wall; then app-wide (guess, not blocking) |

---

## 5 · Answers to the developer's questions

### Q1 · Elements: are they all the media files? How are they grouped?

**Yes.** The mock's elements are the files: images, videos, 3D models, 360s, sounds, animations (M:275-295). The word clashes with Unity's elements (the rows of a block, `ElementRegistry`), so the screen says **Media files** (D1).

**Grouping: by home folder, level by level** (EFFECTS §7, §8.14). The mock already draws it this way (M:855-866).

```
Framework stock (read only; was Default Media and "Own stock media")
Wall · Belém panel            media/_wall/
Zones                         media/zones/<zone>/
  · Upper windows · Square · River …
POIs                          media/pois/<poi>/
  · Paço da Ribeira · Torre · Bom Sucesso …
Routes                        media/routes/<route>/
  · Belém in four stops
App (only with several walls)
```

Each group folds. On top of the tree:
- **type chips:** Image · Video · 3D · 360 · Sound · Animation (several at once);
- **review chips:** Draft · In review · Approved · Retired (only Approved ships, §8.16);
- **Unused** (used in 0 places), **Outside its home** (allowed, shown as a badge, M:860);
- a search field.

"Add" copies the file to the home of the selected place (M:852-854). The home never limits where the file is used.

### Q2 · Components: a grouping not by media type

A carousel can mix files of any type, so media type is the wrong axis. **Recommended (D6): the same home tree as the files**, plus a **Group by** switch:
- **By place** (the default): Wall, each zone, each POI, each route. A component's home is the place it was made for. It answers "what does the Paço have?".
- **By what it does** (the second view):
  - *Look:* captioned picture, carousel, image tour;
  - *Compare:* then and now;
  - *Explore:* 3D viewer, 360;
  - *Watch and listen:* video, sound;
  - *Change the wall:* restyle, portal, living panel, window light, curtains, particles, glint;
  - *Overlay:* Today's map.
- **Unused** and **Draft parts** as filters, as for files.

Free tags (collections) are a later option, when a wall holds more than about 50 components (guess). Both views read the same data, so the framework rule ("merge all good options") holds.

### Q3 · Panels vs the Card tab vs the specific markers: are we duplicating?

**Yes, the mock duplicates.** A POI's blocks appear in three places: Specific Marker › 1 The card (`B:editor/marker-tab.js:46`; Unity's Card Content, `SpecificMarker.cs:273`), the mock's Card tab (M:814), and Library › Panels (M:874-880).

**Your reading is right, and B and Unity already work this way:**
- **Detail Card = the design** every card follows: the sheet, the sections, each block kind's defaults, the card's controls, and the **templates**. Unity's Detail Card tab is exactly `card_settings` (`U:DetailCard/…DetailCard.cs:47-55`).
- **Places › the POI › Card = the instance:** this place's blocks, filled from a starter, with its own content.
- **Experiences › a page = another instance:** a route stop's page uses the same block kinds and the same templates.

So:
- the mock's "Panels of this card" moves to Places › the POI › Card;
- **Library › Panels is dropped.** A block belongs to one page (§8.11), so it is not reusable, and the Library holds only reusable things. "Used in N places" on each component replaces it as an index.
- Detail Card gains **4 · Templates**, which includes page templates for experience pages (D2).

### Q4 · Presets (looks) vs panels vs templates: is it worth having both?

They are three different things, and all three are needed (§1.2):
- **A block** is content on one page.
- **A look** (the mock's preset) is how *one kind* looks: "3D viewer · Kids" shows rotate, zoom, play animation and place it in your room, with bright light and big buttons (M:343). It is linked: edit it once, and every use changes.
- **A template** is a ready-made *sequence of blocks*, which is what you described: "a detail card with a good sequence of blocks". Unity already has them: Card Starters (a whole card) and Block Templates (a block's rows). They are copied, never linked, so a place owns its card after applying one.

**Homes:** looks → Library › Looks (D3). Templates → Detail Card › Templates (D2).

### Q5 · Kinds reference: what is it, and is it needed?

It is the catalogue of what each kind can do, written in code: its controls, knobs, presentations, cost, device tier, Calm and Reduced forms, and default cue (M:360-394). Nobody edits it, so as a sibling of Elements and Looks it reads like content, and it seems to duplicate the Looks list.

**Recommended (D5): no tab.** Show it where a choice is made:
- in every "Add…" menu, each kind with one line ("3D viewer: rotate, zoom, cutaway; needs a .glb with LODs and a still; tier 1+");
- on each look, as "What this kind can do" (the controls it may show or hide);
- in the "When" picker, each cue's one-line meaning.

One read-only **Reference** page stays reachable from the Library's help, for developers. W settled the same for actions: "No action-library section: action types are framework code" (`W:27_tab_decisions.js:16`).

---

## 6 · The decisions for the developer

Each is written so the Architect can ask it as is. What the rules already settle is listed first, as settled.

### 6.0 · Already settled (no question)
- Every Media here is edited on its target, plus read-only lists (EFFECTS §5.9, §7).
- Five surfaces, each with one edit place (EFFECTS §7).
- A block belongs to one page; reusing means duplicating (§8.11). So the Library holds no blocks.
- The Experiences tab exists (§7). It overrides call 14's "fold into App › Explore".
- Every visitor word is translated in Languages & Terms (§8.10). So Card Texts and Glossary leave Detail Card.
- One Settings (SCREENS_MAP collision 1); sound and haptics are one app-wide service (collision 15).
- Define, assign, place: no per-value override; a place picks a named look (plan §2).
- W's region, point, On tap and Wall Life styles become Library looks (call 18, P4.0).
- The Decisions tab is dropped (call 14); the Card tab's Preview language row is removed (call 13).
- The App Library exists only with several walls (EFFECTS §5.3, §8.18).
- Looks are linked (edit applies everywhere, EFFECTS §5.6); templates are copied (Unity `BlockTemplates.cs:3-5`, `CardStarters.cs:3-5`).

### D1 · One word per concept
**The feature:** the Editor uses the same few words for different things. "Element" means a file in the mock and a row of a block in Unity. "Component" names five things. "Panel" is both a card block and a glass surface. "Tour" means one place's narrated tour and a walk across places. An author or an agent then puts things in the wrong place.
**Question:** adopt the glossary of §1.3 for every label, message and doc?
- **A (Recommended):** adopt it: Media file, Media component, Look, Block, Template, Block layout, Media here, Tour (one place), Route, Moment, Marker effect, Edges and dividers, Wall effect; the cue "Tour step" becomes "Route stop". Why: it keeps Unity's existing words (elements, blocks, components) and renames only the mock's new ones.
- B: keep the mock's words (Elements, Components, Panels, Presets), and rename Unity's instead.
- C: keep both sets and add a "means" tooltip.

### D2 · The Detail Card tab's role
**The feature:** today the card's design lives in Detail Card and each POI's blocks live in Specific Marker. The mock added each POI's panels to the Card tab and to the Library too.
**Question:** what does the Detail Card tab hold?
- **A (Recommended):** the design every card follows, plus **Templates** (card starters, block templates, and page templates for experience pages). A POI's blocks stay in Places › the POI › Card; experience pages in Experiences. Library › Panels is dropped. Why: one home each; B and Unity already split it this way.
- B: the mock's way: the Card tab edits each POI's blocks (Specific Marker loses its card).
- C: rename the tab "Cards and pages" and put every page instance in it (cards and experience pages).

### D3 · Where the named looks live
**The feature:** a look is a named way one kind looks ("Carousel · Swipe", "Paragraph · Drop cap", a marker's point style). Today they live in six places: the Card tab (element styles, motions, edges), W's Global (marker styles), W's App (On-tap layouts), Unity's Global Scene (marker effects) and the mock's Library.
**Question:** where are looks edited?
- **A (Recommended):** all in **Library › Looks**, grouped In a card / On the wall / On tap / Markers / Card parts. Each tab keeps a "Look" picker with "Edit this look ›". Why: one rule ("a named look → Library"), one "Used by N", one Undo pattern; call 18 already moves W's looks there.
- B: Library holds media, wall-effect, marker and On-tap looks (call 18); the Card tab keeps the card parts' looks (element styles, block layouts, motions, edges).
- C: every look stays in its domain's tab.

### D4 · Block layouts (B's patterns) and templates
**The feature:** a B pattern is a named list of element rows with their styles (a "Chapter Opener"). It is linked: changing it changes every story that uses it. A Unity block template is the same shape, but copied: the place owns its rows afterwards.
**Question:** which do we keep?
- **A (Recommended):** both, named apart: **Block layout** (linked, a look, Library › Looks › Card parts) and **Template** (copied, Detail Card › Templates). Why: the framework rule keeps every good option; both have uses (one look across a wall, a starting point for one place).
- B: only copied templates (B's patterns become templates).
- C: only linked layouts (Unity's templates become layouts).

### D5 · The Kinds reference and the cue list
**The feature:** the catalogue of what each kind can do, and the fixed list of cues, both written in code.
**Question:** where do they show?
- **A (Recommended):** as help where a choice is made: every "Add…" menu, each look's "What this kind can do", the "When" picker; plus one read-only Reference page from the Library's help. No tab. Why: nothing in it is editable; as a tab it looks like content and like a copy of Looks.
- B: keep a Library sub-tab, read only.
- C: show it nowhere in the Editor (only in the code docs).

### D6 · How media components are grouped
**The feature:** the Library's list of components (carousel, then and now, 3D viewer, image tour, wall effects).
**Question:** how is the list grouped?
- **A (Recommended):** by place, like the files (Wall, zones, POIs, routes), with a **Group by** switch to "what it does" (Look, Compare, Explore, Watch and listen, Change the wall, Overlay), and filters Unused and Draft parts. Why: the same tree as the files; a carousel mixes media types, so the type is not an axis.
- B: by "what it does" only.
- C: by free tags (collections) the author makes.

### D7 · Tab names and order
**The feature:** Specific Marker will hold the wall and its zones, which are not markers. Two new tabs arrive (Library, Experiences).
**Question:** what are the eight tabs called, and in which order?
- **A (Recommended):** App · Global Scene · **Places** · Detail Card · Library · Experiences · Guide · Languages & Terms. "Places" replaces "Specific Marker" (a proposed Unity rename). Why: broad to narrow, then the cross-cutting tabs; "Places" names what the tab holds.
- B: keep "Specific Marker", today's order, with Library and Experiences added at the end.
- C: the mock's "Marker" and its order (Card, Guide, Marker, Languages & Terms, Global, App, Library, Experiences).

### D8 · What stays in Global Scene, and where the wall record lives
**The feature:** W's Global holds the wall's record and georeference; the mock puts them on the wall node of the places tree and says Global keeps "only the app-wide look" (M:828), which is the App tab's job.
**Question:** what does Global Scene own?
- **A (Recommended):** the wall's marker systems: categories, levels, labels, marker defaults, orientation, LOD, zoom, displacement, search. The wall record (Immersal map, photo, planes, georeference, budget value) moves to Places › the wall. Why: Global = "every marker at once"; Places = "where things are and what plays there".
- B: W's six groups as they are (the wall record stays in Global).
- C: the mock's note: Global keeps only the app-wide look.

### D9 · The home of a medium's configuration (supersedes part of call 14)
**The feature:** a 3D model's settings (its file, what the visitor may do, its animations) are read by the card, On tap and the wall. Call 14 put them in the card block; EFFECTS §7 puts them in a Library component.
**Question:** where is the one configuration?
- **A (Recommended):** the **Library media component**. The card block, the button on tap and the wall each hold a Media here that points at it; Unity's `ArPlacementRequest.BlockKey` becomes a component key (a proposed change). Why: §7's four levels; a component is reusable, a block belongs to one page (§8.11).
- B: keep call 14: the card block, read by key from On tap and the wall.

### D10 · Buttons on tap
**The feature:** when a marker is tapped, quick buttons show before the card (3D, Then and now, Video). W has one app-wide list with "Auto: when the POI has a 3D model". The mock lists each POI's buttons by hand.
**Question:** how is a POI's set of buttons made?
- **A (Recommended):** **Automatic** by default (from the place's media, in App › On tap's order), **By hand** as an option per POI. Why: the framework rule merges both; a new POI gets sensible buttons at once.
- B: by hand only.
- C: automatic only.

### D11 · Moments (wall-wide timelines)
**The feature:** W's "Moments on the wall": the 1755 earthquake over the whole wall, day to night, started from the Explore menu.
**Question:** what is a moment?
- **A (Recommended):** an Experience (Experiences › Moments): a named order of existing Media here on the wall, with optional guide lines. A single effect the visitor switches on (Today's map) stays one Media here with the cue Button. Why: a timeline has an order, like a route; one toggle does not.
- B: every moment is just a Media here with the cue Button (no Moments section).

### D12 · A place's quiz questions
**The feature:** a place's questions are used by the tour's quiz (Guide › Games on the tour) and by a quiz rally (Experiences › Games). Today they are per tour step (`B:guidance/catalog.js:605`), and W planned a separate per-POI Quiz (`W:23_tab_specific.js:54`).
**Question:** where do they live?
- **A (Recommended):** one question bank per place, in Places › the POI › Guide script › Questions, read by both games. Why: one home; the same question never drifts in two copies.
- B: each game keeps its own questions.

### D13 · Media blocks
**The feature:** Unity has block kinds for media (Gallery, 3D Model, 360, Before and After). The new model has media components that blocks show.
**Question:** what happens to the media block kinds?
- **A (Recommended):** they stay block kinds (their page, preview and Open Row), and each holds **one Media here cell** that points at a Library media component. B's Inline block becomes the free grid of components and text. Why: Unity's block registry stays; the media and its look move to the Library without a second copy.
- B: the media block kinds go; every media block becomes an Inline grid with one cell.

---

## 7 · How to use this index (for agents and the developer)

1. **Before you add an Editor row, place it.** Walk the tree of §2. Name its node in §3 (tab › section › sub-section). If no node fits, or two fit, **update this index first**, then build.
2. **One home per thing.** A row never copies another node's data. Another tab may show a read-only view with a link ("Edited in Places › the POI › Card ›").
3. **Each new row states, in its brief or commit:** its node, its data path (`D.*`, `P.*` or the Library), its **demo (▸)**, its one **Undo** step, its Unity counterpart (or "new"), and the owner of its words (Aa; translations in Languages & Terms).
4. **Labels and messages name things, never ids** ("Paço · 3D viewer", not `c_paco_3d`).
5. **A design question becomes an option with a default,** placed by this tree (the framework rule).
6. **When a decision of §6 is taken,** update this file: move it to 6.0, fix the tree and the tables, and cite the decision.
7. Keep `PROTOTYPE_STRUCTURE.md` (code homes) and this file (Editor homes) in step: a module's "Editor sections" column must name nodes of this tree.

---

## 8 · Not verified

- Line numbers in W and Unity were read on 2026-11-17; B's `src/` is being edited by round P2.3b while this was written, so B's line numbers may shift by a few lines.
- The proposed data paths (`D.media`, `D.library.components`, `D.library.looks`, `D.wall.mediaHere`, `D.wall.zones`, `D.wall.routes`, `D.wall.games`, `D.wall.moments`, `D.app.policy`, `D.app.feedback`) are guesses that follow the mock's `DB` and the plan's names; none exists in code yet.
- Unity's Global Scene sections were mapped from their foldout titles and file names only, not row by row.
- The Guide tab was mapped at section level from `GUIDE_SECS` and `PROTOTYPE_STRUCTURE.md`; its several hundred rows were not re-listed here.
- W's `31_main.js` (Main AR screen) and `32_design.js` were mapped by their headings only.
