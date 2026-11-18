# The Editor migration map: round P3.5 · The Editor on the index (read-only map, 2026-11-18)

This map prepares round P3.5 of `../../_4.2_Lab_Merge_Plan.md` (§5 calls 19 and 20, table row "P3.5"). It says, for the Lab's Editor as it is today:
- where every tab, foldout and row goes in the index (`EDITOR_INDEX.md` v2.2.2);
- how tabs and foldouts are registered, and what must change so the order comes from one registry;
- how the scope bar of `../research/PROFILE_CONTEXT_EDITING.md` v2 is built in the Lab;
- the tests, the split into rounds, and the real risks.

Nothing was built or run for it. A builder (P3.2) was editing `src/` while this was written (it touched `core/theme.js` and the new `src/components/` during the read).

**How to read the citations:**
- Paths are under `lab_src/src/` unless they start with `lab_src/`, `tests/` or `../`.
- Line numbers are the working tree's on 2026-11-18 (commit `28d21f2` plus P3.2's edits). They will shift, so each citation also names its function or point.
- "Joiner" means a function joined to an extension point with `on("edCard.html", …)` (`core/ext.js`).
- The Detail Card and Global Scene trees were read from the self-test's DOM dumps (`lab_src/dom_card.txt`, 2026-11-18 01:12; `lab_src/dom_markerwordsglobalapp.txt`, 01:15). The other tabs were read from code.

**Effort:** S = a placement, a label or a few lines. M = code and data in one or two modules, with a test. L = a new mechanism, or many modules.

---

## 0 · The short answer

| Question | Answer |
|---|---|
| One round or two? | **Two:** **P3.5a · The tree and the moves**, then **P3.5b · The scope bar**. P3.5b has a clean cut line if a smaller round is wanted (b1 values, b2 words and Shown, §5). |
| Size | P3.5a: about 40 source files (3 new), about half of them a word or a label only; about 25 test files updated, most of them mechanically. P3.5b: about 28 source files (4 new), about 18 test files updated. Docs: 5 in each round. |
| Order | P3.2 (now) → **P3.5a** → P3.3 → P3.4 → **P3.5b** → P4 (recommended, §5.3). The plan's order, P3.3 → P3.4 → P3.5a → P3.5b, also works. |
| The extension point | Generalise the Guide tab's placement plan (`editor/guide-tab.js` `GUIDE_PLAN`, `gtBody`) into one registry for all eight tabs: `ED_TABS` / `ED_NODES` / `ED_PLAN`, in the index's order. Modules keep making their foldouts; the registry places them. |
| The scope bar | A new `core/scope.js`: the `Profiled` record, `variesBy()` declarations made by each domain module, one pure resolver, one write (`scopeSet`). `editor/kit.js` gets the bar, the field mark, the toast and the tint. Rows built with `pseg` / `psel` / `pslider` get the bar with no change to their module. |
| Top risks | (1) Code that reads a declared field directly breaks once the field holds `{all, by}`. (2) The phone's preview: the bar's scope against the visitor's own `P.profile` picks. (3) Cross-tab moves make one tab build another tab's document, which is slow (the Guide tab's 1.3 s lesson). (4) Renaming the tab ids touches 60 test files. (5) Every file P3.3 and P3.4 rewrite also holds Editor rows. Each risk has a recommendation in §6. |

---

## 1 · The migration table

### 1.0 · The tabs, today and in the index

| Today (order on screen) | Code home | → Index tab | Move | Effort |
|---|---|---|---|---|
| Global Scene | `page/page.html:25`; `editor/global-tab.js` `edGlobal` :2 | 2 · Global Scene | stays (2nd) | S |
| Specific Marker | `page/page.html:26`; `editor/marker-tab.js` `edMarker` :33 | 3 · **Places** | renames | M (the tree, §1.3) |
| Detail Card | `page/page.html:27`; `editor/card-tab.js` `edCard` :4 | 4 · Detail Card | stays | S |
| Guide | inserted after Detail Card by `editor/guide-tab.js:62-64` | 7 · Guide | moves (7th) | S |
| App | inserted after Guide by `editor/app-tab.js:22-24` | 1 · App | moves (1st) | S |
| Languages & Terms | appended by `editor/words-tab.js:91` | 8 · Languages & Terms | stays (last) | S |
| (none) | -- | 5 · **Library** | new | S (it receives moved parts, §1.8) |
| (none) | -- | 6 · **Experiences** | new | S (planned nodes only, §1.8) |

Target order: App · Marker Config · Places · Detail Card · Library · Experiences · Guide · Languages & Terms (index §0).

### 1.1 · Outside the tabs → 0 · Editor tools

| Today | Code home | Data | → Node | Move | Effort | Risk |
|---|---|---|---|---|---|---|
| Undo / Redo | `page/page.html:23`; `editor/shell.js` `undoBar` :34, the write point `edUndoOpen` :27 | `core/undo.js` history | 0 · Editing | stays | S | The bar's Undo must name the scope ("Undo: Section start → Arches (Playful only)"). `undoSnap` (`core/undo.js:11`) takes no label today: add one (P3.5b). |
| Load & Populate Rig, Clear Rig, Save All to JSON, Copy to StreamingAssets (disabled) | `page/page.html:23` | -- | 0 · Editing (Save) and Unity-only chrome (DEV) | stays | S | -- |
| The steps bar (1 Define … 5 A page) | `page/page.html:6-12`; two listeners: `editor/shell.js:119-126` and `editor/card-tab.js:95-98` | `ui.step`, `ui.op` | 0 · Editor navigation | stays. "Patterns" → "Block layouts"; steps 4-5 open Places. | S | Two listeners set `ui.op` for one click. Merge them into one when the file is touched. |
| The page lede (lists the tabs, "Patterns", "Specific Marker") | `page/page.html:5` | -- | Editor words | renames | S | -- |
| **The profile bar** (Look · Mode · Audience · Time · Text · Motion · Language) | `editor/kit.js` `profileBar` :106-116, `renderProfileBar` :117-119, its click :120-123 | `P.profile` through `setProfile` (`core/profile.js:68`) | 0 · **the scope bar** | replaced (P3.5b) | L | §3 |
| Open to level; Find; the category chips | `editor/card-tab.js` `edCardDoc` :11-12 | `ui.level`, `ui.q`, `ui.cat` | 0 · Editor navigation, over every tab | moves | S | Find only filters blocks today (`matchQ`). |
| The accordion bar (Collapse all, One open at a time) | `editor/accordion.js` `accBar` :22; `ACC_TABS` :15 (card, global), `editor/guide-tab.js:59` (guide) | `ui.single` | 0 · Editor navigation | stays; on for all eight tabs, from the registry | S | -- |
| Each tab's json box | `editor/json.js` `jsonBox`; called by each tab | -- | 0 · Editor navigation | stays | S | -- |
| The file:// notice | `editor/shell.js` `fileOnlyNotice` :19-20 | `LAB.fileNote` | 0 · Editor navigation | stays | S | -- |
| The setup note at the top of Detail Card | `editor/setup-note.js:3` | -- | Editor words on 4 | renames ("Specific Marker", "Patterns") | S | -- |
| Aa and Demo content toggles (the owner bar) | `editor/texts.js` `ownbar` :32-35, `ownPanels` :36 | `ui.op["own:…"]` | on each part's foldout | stays | S | -- |
| The preview bar on the phone: Focus, Phone language, Phone Reduce Motion (+ device, camera, wall joined by `screen/device.js`, `screen/explore.js`, `world/markers.js`) | `phone/preview-bar.js` `ptool` :10-15, clicks :18-24 | `LAB.previewBar`, `LAB.focusOn`, `LAB.phone` | 0 · the preview bar | stays. Focus → "Follow my edits". Phone language and Reduce Motion become read-only and are set from the scope bar (P3.5b, §3.6). | S / M | §6 Q3 |
| Show each row's demo (▸) | `editor/demo.js` :62-65, `rowDemos` :30 | `LAB` | 0 · Editor navigation | stays | S | -- |

### 1.2 · Global Scene → 2 · Marker Config

`editor/global-tab.js` `edGlobal` :2-6 over `GSECS` :8-11. All but the last two are locked (Unity's sections).

| Today (`data-fo`) | Code / data | → Node | Move | Effort | Risk |
|---|---|---|---|---|---|
| (none) | -- | 2.1 Categories | new, planned. Takes the category table out of Marker (citation fix, index §5.1 #14) | S | -- |
| Labels, Text & Fonts (`g:0`, locked) | `GSECS[0]` | 2.3 **Labels and tags** | renames (D25) | S | -- |
| Marker (`g:1`, locked): shape, icon, the category table | `GSECS[1]` | 2.4 Markers; its table → 2.1 | splits | S | -- |
| Orientation (`g:2`), LOD (`g:7`), Zoom (`g:8`), Displacement (`g:9`), all locked | `GSECS[2,7,8,9]` | 2.5 Orientation · LOD · Zoom · Displacement | merges (four into one node) | S | -- |
| Badge (`g:3`), Outline (`g:4`), locked | `GSECS[3,4]` | 2.4 Markers (badge categories, the condition scale) | merges | S | -- |
| Effects (`g:5`, locked) | `GSECS[5]` | 2.4 Markers › **Marker effects** | merges + renames ("Effects" alone is retired) | S | -- |
| Hierarchy Levels (`g:6`, locked) | `GSECS[6]` | 2.2 Hierarchy Levels | moves (2nd) | S | -- |
| Select, Filter & Search (`g:10`) › Synonym Groups (a link row), Search box (`g:10s`), Filters button (`g:10f`) with their Aa | `edGlobal` :3-5; owners `COMP["g:10s"]`, `COMP["g:10f"]` (`editor/texts.js:12`) | 2.6 Select, Filter & Search; the link is a reference row to 8.2 | stays | S | -- |
| Onboarding hints (`g:11`) › Wall hint (a link to the Guide) | `edGlobal` :6 | 7.4 owns it (The start). The index has no Marker Config node for it. | drops from Marker Config | S | `tests/` that open `g:11`, and `goOwner("gd:g:start")` from it. |
| (none) | -- | 2.7 Test | added with W's tools in P4 (no B content) | -- | -- |

### 1.3 · Specific Marker → 3 · Places

`editor/marker-tab.js` `edMarker` :33-49, its joiner :59-95, and 13 modules joined to `edMarker.html` (15 joiners).

| Today › foldout › row | Code home | Data | → Node | Move | Effort | Risk |
|---|---|---|---|---|---|---|
| Marker (select) | `edMarker` :33; its change `marker-tab.js:113` (`pointOpen`) | `ui.m.poi` | **the Places tree**: The wall › its POIs (every wall point, `D.wall.wallPois`) | renames into a tree | M | A tree widget is new to the kit (`kTree`). Keep the key `m.poi` so demos and tests hold. |
| (none) | -- | -- | **3.1 The wall** (identity, Tracking, Media, Theme…) | new node; receives Detail Card's Media rows (§1.4) and the wall's Theme override (§1.6) | M | -- |
| (none) | -- | -- | 3.2 A zone; 3.3.5 On the wall; 3.3.6 Buttons on tap | planned (P4) | S | -- |
| Position & Visual (locked) | `edMarker` :33 `locked()` | -- | 3.3.2 Position and shape + 3.3.3 Marker look | splits (two planned nodes) | S | -- |
| Labels (locked) | `edMarker` :33 | -- | 3.3.1 (the label's words = the POI's name) + 3.3.3 (its label look pick) | splits | S | -- |
| 0 · Sections on this card (chips) | `edMarker` :34-35 (`m0`) | `D.poi.poiSec` | 3.3.7 Card › Sections hidden on this card | merges into Card | S | -- |
| 1 · The card › Card starter (+ its Replace box) | joiner `marker-tab.js:60-63`; `STARTERS` :51 | `D.poi.card` (replaced) | 3.3.7 (apply). The starters themselves → 4.5 Templates, read only, with "Picked in" | splits | S | -- |
| 1 · The card › the blocks table (#, Preview, Block, Section, ^ v, + Add block) | `edMarker` :36-45 | `D.poi.card[]` | 3.3.7 | stays; "^ v" → "Move earlier / Move later" | S | -- |
| › a placed block: Section, Entrance, Tap, Open Row, Look, Preview, Frame, Reading time, Minutes, Open Row words · EN / PT, Pattern (Inline) | `edMarker` :38-44; joiner :65-75; `cb.*` keys in `editor/shell.js` `setOpt` :90 | `D.poi.card[i].grp, enter, tap, orow, k_look, preview, frame, minsMode, mins, orw.<lang>, pattern` | 3.3.7, its declared properties | stays; "Pattern" → "Block layout". Look declares theme and audience; Open Row words declare audience and visit length (P3.5b) | S | -- |
| › On this card (the warnings) | `cardWarnings` :54-58 | computed | 3.3.7, the card's warnings | stays | S | -- |
| 2 · Pages › Page of | joiner :88-94; `card/gallery.js:3-5` | `ui.sel.page` | 3.3.7 (the pages: Story, Gallery, Header) | stays | S | -- |
| › Story rows (element, style picker, content fields, move, duplicate, Checked) | `edMarkerV3` :17-28; joiner :77-87; `editor/components.js` `fieldsFor` :125 | `D.poi.story[]` (`r.c.text {en, pt}`), `r.checked` | 3.3.7 | stays; its content words declare audience and visit length (P3.5b) | M | -- |
| › Re-apply, Save as template…, Save these rows as a pattern… | joiner :78 | -- (the Lab only answers) | 3.3.7 (apply) and 4.5 (save as template) | renames: "as a block layout…" | S | -- |
| › Preview rows (Link a page row, Add own row, Unlink) | joiner :79-80 | `D.poi.previewRows` | 3.3.7 | stays | S | -- |
| › Gallery · its pictures | `card/gallery.js:3-5` | `D.poi.galleryImgs` | 3.3.7 now; the files → 3.3.4 Media at P5.3 | stays | S | -- |
| › Header › Title · EN / PT | joiner :88-89 | `D.poi.hero.title` | 3.3.7, the Header's own title (default: the POI's name) | stays | S | -- |
| › Header › Picture, Second picture | joiner :90-91 | `D.poi.hero.pic`, `pic2` | 3.3.7 (Media here cells; the files → 3.3.4 at P5.3) | stays | S | -- |
| › Header › Focus across, Focus down | joiner :92 | `D.poi.hero.fx`, `fy` | **3.3.4 Media** (the picture's focal point, in its record) | moves | S | The data stays on `D.poi.hero` until P5.3's records. Note it in `STATE_MAP.md`. |
| › Header › Loop clip, Model (read only) | joiner :93 | -- | 3.3.4 Media (later) | moves | S | -- |
| 3 · Guide script › Solemn point | `mascot/azu2d.js:116-117` | `D.poi.solemn` (15 readers, unchanged) | **3.3.1 Identity** | moves (by its row key) | S | -- |
| › Jokes (a Point picker, 0-3 jokes in every language) | `guidance/editor.js` `gdJokesBlock` :842-847, joiner :848 | `D.tour.ptJokes[poi]` (word keys in `D.words.tx`) | 3.3.8 | stays. The Point picker drops: the tree picks the POI | S | -- |
| › the tour's source notice, and the list made from the card | `guide/autotour.js` `atNoticeHtml` :491, joiner :536-541 | `D.tour.tours[poi].src` | 3.3.8 (its source) | stays | S | -- |
| › the steps table (#, Shows, Does, Says) | `guide/tour.js` joiner :165-168 | `D.tour.guideSteps[]` | 3.3.8 | stays | S | -- |
| › a step: Does, Keep, Order | `guide/tour.js` `gstepCtl` :171-173 | `st.act`, `st.skip`, the order | 3.3.8 | stays; "^ Earlier / v Later" → "Move earlier / Move later" | S | Keep / Skip says the same as Shown Off on All (§6 Q8). |
| › a step: Says · EN / PT | `guide/tour.js:167` (`data-gtext`) | `st.text` | 3.3.8 | stays; declares audience and visit length (P3.5b) | M | -- |
| › a step: **Time** (Every time / Not on Quick / Deep only) | `audiences/audiences.js` joiner :71, the row at :81-82 (`data-glen`) | `st.len` | 3.3.8, **the step's Shown** (varies by audience and visit length) | renames + data change (P3.5b) | M | -- |
| › a step: After the gesture · EN / PT | `guide/person.js:96-98` | `st.after` | 3.3.8 | stays | S | -- |
| › a step: Spots it names, mood | `guide/focus.js:99-101`; `mascot/azu2d.js:118` | `st.cues`, `st.mood` | 3.3.8 | stays | S | -- |
| › a step: Tell me more | `guide/tell-more.js:96-98` | `st.more` | 3.3.8 | stays | S | -- |
| › a step: the quiz question, the guess, their hints | `guidance/editor.js` `gdTqHtml` :1171, joiner :1195; `guide/game-ask.js:335-337` | `D.tour.tourQ`, `D.tour.tourGuess` | 3.3.8 Questions | stays | S | -- |
| › a step: From the card · Regenerate this step | `guide/autotour.js:540-541` | `st.at` | 3.3.8 | stays | S | -- |
| › Don't say it!'s word and span, Find it's point, step and name | `guidance/editor.js` `gdWordHtml` :1262, joiner :1278 | `D.tour.tourWord`, `D.tour.tourFind` | 3.3.8, the one editor (DC36) | stays; the Guide tab's copy becomes read-only (§1.5) | S | -- |
| › Suggested questions | `guide/dock.js:288-290` | `D.tour.guideAsks` | 3.3.8 | stays | S | -- |
| (in the Guide tab) The tour's end › This point's picks, The block, own questions | `guide/tour-end.js` `teEdHtml` :273-292 | `D.guide.tePicks[poi]`, `D.guide.teBlock[poi]` | 3.3.8, the tour's end for this place | moves in from the Guide tab | M | The Places tab must then build the guide's part of the document (fast, `edCardDoc("guide")`). |
| 4 · Audiences › the words per audience (a table, then one field open: the Default beside it, EN / PT, Back to the default, Draft with AI, Reviewed, Still right) | `audiences/audiences.js` joiner :71-83, `ovEditor` :88, `ovDraft` :97, handlers :102-112 | `D.words.ov[field][audience]` | **3.3.9 Audiences and times**, a review view (V12). The values move onto the fields as own values (3.3.7, 3.3.8) | splits: view + data move (P3.5b) | L | It is the one place with Draft with AI. Keep it on the field's own value. |
| › Blocks shown to each audience (Shown / Hidden) | `audiences/audiences.js:78-79`, its click `data-ovh` :105 | `D.app.audiences[a].hidden[ref]` | each block's **Shown** in 3.3.7; V12 lists them | data move (P3.5b) | M | -- |
| 5 · Lenses › the topics (Topic, EN, PT, Remove, + Add) | `audiences/lenses.js` joiner :45-47 | `D.wall.lenses` | **4.7 See it as**, the wall's topics | moves to Detail Card | S | The topic list is not a foldout of its own today: make it one. |
| 5 · Lenses › the tag matrix (Belongs to × topic) | `audiences/lenses.js:48-51` | `D.wall.tags`, `st.topics` | 3.3.10 Lenses (its words: "topics") | stays | S | -- |
| the json box | `marker-tab.js:48` | -- | 0 · Editor tools | stays | S | -- |

### 1.4 · Detail Card → 4 · Detail Card (and its parts that leave)

`editor/card-tab.js` `edCardDoc` :7-82, then 41 joiners of `edCard.html` in 41 modules. `editor/texts.js` (joiner :42-97) rebuilds 0, 1, 2, 5 and the Guide's 7. `editor/guide-tab.js:109` (`edCard.tab`) takes the Guide out.

| Today › foldout › row | Code home | Data | → Node | Move | Effort | Risk |
|---|---|---|---|---|---|---|
| Open to level, Find, chips | `edCardDoc` :11-12 | `ui.*` | 0 · Editor tools | moves (§1.1) | S | -- |
| **0 · Preview & Test** (`s0`) | `edCardDoc` :14-17; rebuilt by `texts.js:45-49` | -- | **4.0 Test** | renames | S | -- |
| › Demo card (`s0card`): Tile on every card, Demo Components, Demo card, Saved answers | `texts.js:46-48`; `card/controls.js:40` | `LAB.test.on`, `LAB.test.poi`, `LAB.demoCard` | 4.0 | stays | S | -- |
| › Preview bar (`s0bar`) › Shown | `texts.js:49` | `LAB.previewBar` | 0 · the preview bar, its Shown switch | moves | S | -- |
| › Focus on what I edit | `edCardDoc:16` (replaced by `texts.js`) | `LAB.focusOn` | 0 · the preview bar, **Follow my edits** | renames | S | -- |
| **1 · Card** (`s1`) | `edCardDoc` :19-26 | `D.card.cardCfg` (`card/sections.js:8`) | 4.1 Card | stays | S | -- |
| › Sheet (`s1a`): Enable Detail Card, Opens at, Half height max, Full height, Tap outside closes, Phone's Back button | `edCardDoc` :19-21; `card/controls.js:28-32` | `cardCfg.enabled, openAt, halfMax, fullHeight, tapOutside, backBtn` | 4.1 Sheet | stays | S | -- |
| › Look (`s1b`): Layout, Open one at a time, Top band, Swipe strips | `edCardDoc` :22-24; `card/controls.js:33-35` | `cardCfg.layout, openOne, topBand, strips` | 4.1 | renames: "Card layout and top band". Top band declares theme and audience (P3.5b). | S | -- |
| › Sound (`s1c`): When another sound starts, When earbuds disconnect (PROPOSED) | `edCardDoc` :25; `card/controls.js:36-37` | `cardCfg.audioOverlap` (3 readers), `cardCfg.earbuds` (2) | **1.5 Policy** (App) | moves | S | The data stays in `cardCfg` until P4 brings `D.app.policy` (proposed). Note it in `STATE_MAP.md`. |
| › Mini player (`s1mini`): Shown, With the screen locked (PROPOSED), Resume where the visitor left (PROPOSED) | `texts.js:56`; `card/controls.js:38-39` | `cardCfg.keepAudio, lockScreen, resume` | Shown and Resume: 4.1 Mini player. With the screen locked: **1.5 Policy** | splits | S | as above |
| › Media (`s1m`): Media folder, Own stock media | `texts.js:51-53` | read-only text | **3.1 The wall › Media** (Places) | moves | S | -- |
| **2 · Sections** (`s2`) | `edCardDoc` :28-46; `card/controls.js:42-59`; `texts.js:60-64` | `D.card.secCfg`, `D.card.sections` (`card/sections.js:9-10`) | 4.2 Sections | stays | S | -- |
| › All sections (`s2cfg`): Style, Glass light, Rim light, Block order | as above | `secCfg.look, glass, rim, order` | 4.2 | stays | S | -- |
| › Section start (`s2start`): Style, Motion | `card/controls.js:46-47` | `secCfg.start, motion` | 4.2, the section style | stays; both declare theme and audience (P3.5b) | S | 21 readers of `secCfg.start / divider / divSec / motion` (§3.1) |
| › Divider (`s2div`): Between sections, Between blocks | `card/controls.js:48-49` | `secCfg.divSec, divider` | 4.2 | stays; both declare theme and audience | S | as above |
| › Section tint (`s2tint`): Colour, Intensity, Tint depth | `card/controls.js:50-51` | `secCfg.colour, intensity, tint` | 4.2 | stays | S | -- |
| › Next Up (`s2next`) › Shown | `card/controls.js:52-53` | `secCfg.nextUp` | 4.2 | stays | S | -- |
| › each section (`sec:about` … `sec:visit`): Name · EN / PT, Icon, Colour, Start, Shown, its block kinds; ^ Up, v Down, Delete; + Add section; Reset to the framework's sections | `edCardDoc` :35-45; `card/controls.js:54-59` | `D.card.sections[i]` | 4.2 | stays; "^ Up / v Down" → "Move earlier / Move later" | S | -- |
| **3 · Blocks & Components** (`s3`) | `edCardDoc` :48-60 | -- | **4.3 Blocks** | renames | S | -- |
| › Elements (`s3e`): Text, Structure and Data kinds (title, eyebrow, heading, lede, paragraph, callout, pull quote, list; divider, spacer; map, timeline, swatch row) with their styles, Aa and Demo content | `editor/components.js` `edCardV3` :92-104 (`eg:*`, `el:*`) | `D.blocks.styles` | 4.3, element looks | stays | S | -- |
| › Elements: the Media and Interactive kinds (picture, picture pair, carousel, video, audio, animation; before / after, hotspot, 3D model, 360, scroll story) | `components.js:99-104` (`eg:Media`, `eg:Interactive`) | `D.blocks.styles[picture…scrolly]` | **5.2 Media looks** (Library); the card motions they pick stay 4.4 | moves (11 foldouts, by id) | M | `ownerPath` (`texts.js:16`) and step 1 of the steps bar point into `s3e`: read them from the registry. |
| › Patterns (`s3p`, `pt:pt1` … `pt:pt10`) | `components.js:106-113` | `D.blocks.patterns` | 4.3 **Block layouts** | renames | S | Retired word in about 10 files. |
| › Blocks (`s3b`): by section (`bs:*`), each kind (`bd:*`, 27): Preview on the card (Entrance, Tap, Open Row), Full page (Page chrome, Breadcrumb, Previous / Next, Starts with), its own options | `card-tab.js` joiner :100-109; `card/blocks.js:83` (`KOPT`) | `D.card.blockDefs` | 4.3 | stays | S | -- |
| › Blocks › the media kinds' Look and media options; Video's Captions | `card/blocks.js:44-50` | `D.card.blockDefs.<kind>.k_*` | **5.2** (presentation). A source choice (Gallery's Pictures from, Audio Guide's Chapters) → the component's configuration at its home's Media (P5.3; stays until then) | moves (rows by key) | M | The Library tab would build the Detail Card's whole document (§6 Q5). |
| › Blocks › Place In AR: distance, height | `card/blocks.js:56-59` | `blockDefs["Place In AR"]` | 4.3 | stays | S | -- |
| › Blocks › Status | `card/blocks.js` (`LIB`) | -- | 4.3; its name on screen → **Condition** | renames | S | -- |
| **4 · Motion & Effects** (`s4`) | `edCardDoc` :62-63 | -- | **4.4 Motion and card effects** | renames | S | -- |
| › Motion (`s4m`: `mt:*` ×6, `mo:*` ×26, Imported animation's File) | `components.js:46-71` | `D.blocks.motions` | 4.4 (the file: a look asset) | stays | S | -- |
| › Interaction (`s4i`: `in:*` ×8) | `components.js:78-79` | `D.blocks.inter` | 4.4 | stays | S | -- |
| › Effects (`s4f`: Edges, Line dividers, Light, Moving; `fx:*` ×22; Import an edge, Own strip picture) | `components.js:82-90` | `D.blocks.effects` | 4.4 **Card effects** | renames | S | -- |
| › Feedback (`s4h`): Haptics, Strength, Sounds, Volume, the moments table | `card-tab.js` joiner :111-116 | `D.card.fb` (22 reads in 2 files) | **1.4 Sound and haptics** (App) | moves | S | The table binds card events to a haptic and a sound. The index splits it: named feedback events in 1.4, the card's pick per event in 4.1. Leave the split to P4 (W's feedback events); keep the data path for now. |
| (none) | -- | -- | **4.5 Templates** (Card starters; the block pages' "Starts with") | new, read only, with "Picked in" | S | -- |
| **5 · Card Controls** (`s5`) | `edCardDoc` :65-75; rebuilt in order by `texts.js:66-83`; rows by `card/controls.js:62-95` | `D.card.ctl` (`card/sections.js:17`) | **4.6** Card Controls (numbered 6) | stays | S | -- |
| › Top Bar (`s5top`): Title on the bar | as above | `ctl.top.title` | 4.6 | stays | S | -- |
| › Settings panel (`s5settings`, a note) | `texts.js:71`; `card/controls.js:64` | -- | **1.3 Settings and You** | moves | S | -- |
| › Navigation Bar (`s5bar`): Enabled … Hide while scrolling, A tap moves the card, After a tap the card is at | `card/controls.js:65-75`; `texts.js:67-72` | `ctl.bar.*`, `ctl.jump.*` | 4.6 (jump motion included) | stays | S | -- |
| › Contents sheet, Section pager | `card/controls.js:76-83` | `ctl.contents.*` | 4.6 | stays | S | -- |
| › Open Row (`s5openrow`) › Default look | `texts.js:66, 75` | `ctl.openrow` | 4.6 | stays; "Default look" names a closed option, not a named look: rename (guess: "Default emphasis", the word its help uses) | S | -- |
| › Expand Row (`s5expand`) › Open one at a time | `card/controls.js:84` | `cardCfg.openOne`, the same value as 4.1's | 4.6, a **reference row** ("Edit in Card ›"), not a second control (DC38, index §1.6 rule 3) | renames into a reference | S | -- |
| › Back button (Page chips), Breadcrumb, Previous / Next, Locate Button (Shown, Style, Colour, Size, Float), Hints (a view, V6), Loading & states, Sticky Action, Placed model chip, Glossary popup, Term page | `card/controls.js:85-95`; `texts.js:73-83`; `card/hints.js:49`; `card/states.js:39` | `ctl.*` | 4.6 | stays | S | -- |
| › Picture viewer (`s5viewer`) › Counter | `card/controls.js:93` | `ctl.viewer.counter` | **5.2** (presentation); 4.6 keeps the viewer's words and Shown | splits | S | -- |
| › Video player (`s5player`) › Captions | `card/controls.js:94` | `ctl.player.captions` | **5.2**; 4.6 keeps its words and Shown | splits | S | -- |
| 6 · Shared Content (`s6`): Card Texts, Glossary, Default Media | built by `edCardDoc` :77-80, removed at once by `texts.js:43` | `D.words.texts`, `D.words.glossary`, `ASSETS` | dropped (dead code); Default Media → 5.3 Framework stock if shown | drops | S | -- |
| 7 · Guide (`s7`): built in this document by `guide/tour.js:148-164` and about 35 modules | removed by `guide-tab.js:109` | `D.guide`, `D.tour`, `D.agent`, `D.guidance` | the Guide tab (§1.5) | stays where it is drawn (DC27, a ratchet) | -- | §2 |
| 6 · See it as (`s8`) › Lenses (`s8lens`): Lenses, On the story page too, Shown from | `audiences/audiences.js:66-68`; `audiences/lenses.js:37-42` | `D.card.lensCfg` | **4.7** See it as (numbered 7); receives the topic list (§1.3) | stays | S | -- |
| the json box | `edCardDoc` :81 | -- | 0 · Editor tools | stays | S | -- |

### 1.5 · Guide → 7 · Guide

`editor/guide-tab.js`: `GUIDE_SECS` :15-21, `GUIDE_PLAN` :27-51, `edGuide` :85-97 over `edCardDoc("guide")`, plus `guidance/editor.js` (5 `edGuide.html` joiners) and `guide/game-ask.js:331`.

| Today › foldout › row | Code home | Data | → Node | Move | Effort | Risk |
|---|---|---|---|---|---|---|
| (none) | -- | -- | **7.0 Media**: the music tracks (and later the voice files), each with its record (credit, licence) | new node; the track list read from `music/tracks.js` (`guide/tour.js` `musicTracks`) | S | -- |
| **1 · The mascot** (`s7mascot`) | `GUIDE_SECS[0]`; `GUIDE_PLAN.s7mascot` :32-41 | `D.guide` (`core/state.js:12-21`) | 7.1 The mascot | stays | S | -- |
| › Who (`s7who`) | `guide/mascot-profile.js:36-45` | `D.guide` | 7.1 | stays | S | -- |
| › Look (`gt:look`): Character, Mascot source, Glaze, Pattern, Light, Corners, Preview, Model; Model tools (LAB: 3D model, Play a clip, Import…, Generate from a picture) | `mascot/azu2d.js:108`, `tile-styles.js:22`, `models.js:22`, `azu3d.js:84-91` | `D.guide.azuStyle, azuModel, azuGlaze, azuMotif, azuLight, azuShape` | 7.1 look | stays. The character and source pick declares theme and audience (P3.5b); the tile's values declare nothing (D-S5) | S | §6 Q12 |
| › Voice and guide (`gt:voice`): The voice … ElevenLabs model; Music bed, Music volume, Under the voice, Track, Credit, Playing now | `editor/guide-voice.js:7-8`; `guide/tour.js:151-157` | `D.guide.voice`, `D.guide.music*` | 7.1 Voice and guide. Track's files and "Add your own…" → 7.0 Media (the pick stays 7.1) | splits | S | -- |
| › Speech on screen (`gt:speech`) | from `s7cap` (`texts.js:88`) and the teleprompter (`guide/teleprompter.js:74`) | `D.guide.*` | 7.1 | stays | S | -- |
| › Manner (`gt:manner`): Size, Liveliness, Mouth, How it moves, Moods, Tap on the mascot | `mascot/size.js:16-18`; `mascot/azu2d.js:110`; `mascot/mouth.js:50` | `D.guide.azuSize`, `D.guide.life` … | 7.1. Liveliness declares audience (P3.5b) | stays | S | -- |
| › Moments (`gt:moments`): Introduction, Walks to the wall | `guide/person.js:90` | `D.guide.intro, insist, insistAfter, onScroll` | 7.1 **The mascot's moments** | renames ("Moments" alone is the Experiences' word) | S | -- |
| **2 · The tour** (`gt1`) | `GUIDE_PLAN.gt1` :42-44 | -- | 7.2 The tour | stays | S | -- |
| › Fixed rules | `guide/tour.js:162`, made a row by `texts.js:85` | -- | 7.2 | stays | S | -- |
| › Tour from the card (`s7auto`, What each block says `at:rules`); its "Tour of {point}" | `guide/autotour.js:492-508` | `D.guide.atHook, atRule, atCap…`; `D.tour.tours[poi].src` | 7.2; the place's source → 3.3.8 (7.2 shows it read only, "Edit in the Paço ›") | splits | S | -- |
| › Tell me more (`s7more`) | `guide/tell-more.js:90-92` | `D.guide.tmStart` ("lover" reads `D.app.times.<k>.deepDive`, :20) | 7.2; whether it offers its deep parts → Deep's own value (D31, P3.5b) | stays | M (b) | -- |
| › The tour's end (`s7end`): What next? panel, Where the tour ends, Start as, its parts, The mascot asks, Questions from, How many, Order | `guide/tour-end.js:294-295`, `teEdHtml` :273-292 | `D.guide.te*` | 7.2 | stays; This point's picks, The block, own questions → 3.3.8 (§1.3) | M | -- |
| › Captions (`s7cap`) › Shown | `guide/tour.js:158` → `texts.js:88` | `D.guide.captions` | **7.1 Voice and guide** (call 4) | moves | S | -- |
| › focus (`s7focus`), movement (`s7move`), Invite to try (`s7coach`) | `guide/focus.js:88`; `guide/tour-scroll.js:49`; `texts.js:88` | `D.guide.*` | 7.2 | stays | S | -- |
| › Guide panel (`s7dock`) + Tour controls' words | `guide/dock.js:272-287`; `GUIDE_PLAN.gt1` :43 | `D.guide.panel, look, talk, chips, pSpeed…` | 7.2 Guide panel | stays | S | -- |
| › Ways in (`gt:ways`) › Guide button (`s7gbtn`) | `world/guide-button.js:134-139` | `D.guide.gbtn, gbIcon, gbSide, gbFold` | 7.2; its slot in the action bar → 1.3 (P4) | stays | S | -- |
| › Ways in › Start the guide (`s7hero`): Shown; glows | `guide/tour.js:149`; `guide/hero-start.js:29-30` | `D.guide.heroButton` | Shown → **4.3** (a Header option); the glow stays 7.2 | splits | S | -- |
| › Ways in › Guide block (`s7block`) › Shown | `guide/tour.js:150` | `D.guide.block` | **4.3** (a block kind of the Block Library) | moves | S | -- |
| › Ways in › Continue the tour (`s7resume`) | `guide/saved-place.js:79-82` | `D.guide.svOn, svForget` | 7.2 | stays | S | -- |
| **3 · Games on the tour** (`gd:g:ontour`) | `guidance/editor.js:1066-1251` | `D.guidance` group `ontour` | 7.3 | stays | S | -- |
| › On, Liveliness, every, at most a tour / a Quick tour / a Deep tour, On per audience | `guidance/editor.js:1074-1075` | group `life, every, perTour, perQuick, perDeep, auds.<a>` (`guidance/catalog.js:51`); items' `auds` and `tourLen` | 7.3. The per-audience and per-visit-length columns → own values (P3.5b) | stays | M (b) | 14 reads in `guidance/catalog.js`, 5 in `scheduler.js` |
| › Don't say it!'s word and span; Find it's point, step and name | `guidance/editor.js:1233-1249, 1256-1279` | `D.tour.tourWord`, `tourFind` | 3.3.8 owns them; 7.3 shows them read only, "Edit in the Paço ›" (DC36) | renames into a reference | S | -- |
| **4 · The mascot speaks up** (`gt4`): warnings, Overall, App, Content, Fun, Sequences, + Add guidance | `guidance/editor.js:282-318` (Overall), :785-790 | `D.guidance` (`guidance/catalog.js:21`) | 7.4 | stays | S | -- |
| › Overall › **Preset** | `guidance/editor.js` `gdPresetRow` :500-501 | `D.guidance.preset` | 7.4 **Guidance level**; declares audience (P3.5b) | renames | S | 82 hits of "Preset" in 8 files (labels, help, tests) |
| › Overall › The visitor's controls › Things to try | `guidance/editor.js:1011-1016` | `D.guidance.tryMenu` | **7.2** Ways in › the ✦ menu | moves | S | -- |
| › App › First pages (`gd:g:pages`) | `guidance/catalog.js` group `pages` | `D.guidance` items `form:"page"` | **1.3 Onboarding** (App); 7.4 keeps a reference row "Edit in App › Onboarding ›" (D28) | moves | M | The App tab must build the guide's document part. |
| › Content › What's in view (its one switch) | `world/wall.js:40-43` | `D.wall.camCfg…` | 7.4 owns it (DC37) | stays | S | -- |
| › Sequences › How to use the card › In Settings, In the ✦ menu | `guidance/editor.js:888-889` | `D.guidance` | In Settings → 1.3 Settings and You; In the ✦ menu → 7.2 | splits | S | -- |
| **5 · Ask the mascot** (`gt3`) | `GUIDE_PLAN.gt3` :45-51; `agent/agent.js:140-165` | `D.agent` | 7.5 | stays | S | -- |
| › What the visitor sees (`s7ask`): Answers from, Ask about the view (`s7cam`), the answers' voice, Link cards, Trace, words | `world/camera-ask.js:68-72`; `agent/agent.js` | `D.agent`, `D.wall.camCfg` | 7.5. Ask about the view shows What's in view's state with "Edit ›" to 7.4 | stays | S | -- |
| › Ask about the view › Names on the points | `agent/scenes.js:67-69` | `D.wall.camCfg` | 7.5, a LAB row; its data → `LAB` (Q2b) | data move | S | -- |
| › Knowledge (`gt:know`): App context, What is sent, Photo of the view, **Library**, General knowledge, tools, Targets, Actions | `GUIDE_PLAN.gt3` :47-48 | `D.agent.*` | 7.5; "Library" → **What it reads** | renames | S | `GUIDE_PLAN` places the row by its label "Library": change both together. |
| › The engine (`s7agent`): Guide mode, the model rows, Services and keys (LAB), Limits, Test console (LAB) | `GUIDE_PLAN.gt3` :49-51 | `D.agent.*`, keys | 7.5 | stays | S | -- |
| **6 · Preview & Test** (`gt0`) | `GUIDE_SECS[5]`; `GUIDE_PLAN.gt0` :29; `guidance/editor.js:260-281, 958-960, 1165-1166` | `LAB`, `ui` | **7.6 Test** | renames | S | -- |
| › Start the app (A first run / A later launch) | `guidance/editor.js:958-960` | `LAB.gdLaunch` | **0 · the preview bar** | moves | S | -- |
| › Today is | `guidance/editor.js:264` | `LAB.gdToday` (12 reads) | **0 · the preview bar** ("the clock") | moves | S | -- |
| › Show next now, Why not now?, Log; The visitor (New visit, Leave for 31 min, Reset); Details (`gd:visitor`); Simulate a visit (`gd:sim`) | `guidance/editor.js:266-281` | `G.gd`, `P.gdVisitor`, `LAB.gdSim` | 7.6 | stays | S | -- |
| › The visitor's settings: Tips, Tips stay until tapped, Games on the tour | `guidance/editor.js:278-279, 1165-1166` | `P.gdVisitor.prefs` | 7.6 | stays | S | -- |
| › The visitor's settings › Screen reader on | `guidance/editor.js:280` | `ui.gdSR` / `LAB.gdSR` (14 reads) | **the scope bar's preview group** (read by several tabs) | moves (P3.5b) | S | -- |
| › The Lab's wall (Wall (the Lab), borrowed from `s7cam`) | `GUIDE_PLAN.gt0` :29 | `D.wall.camCfg` / the Lab's wall | **0 · the preview bar** (Lab wall) | moves | S | -- |
| › Voice test (`s7vtest`) | `guide/voice-test.js:25-36` | `LAB` | 7.6 | stays | S | -- |

### 1.6 · App → 1 · App

`editor/app-tab.js` `edApp` :80-90; P3.2 adds App › Design system › Components (`src/components/registry.js`, `D.app.components`).

| Today › foldout › row | Code home | Data | → Node | Move | Effort | Risk |
|---|---|---|---|---|---|---|
| **Profiles** (`ap:prof`) | `appProfiles` :74-78 | `D.app` (`core/profile.js:23-30`) | 1.1 Profiles | stays | S | -- |
| › Audience (`s8look`) › Age band (read only) | `appAudienceTable` :57 | derived | 1.1, a definition column | stays | S | -- |
| › Audience › Look | `appAudienceTable` :58 | `D.app.audiences.<a>.look` | 1.1, a definition column: **the theme it opens in** | renames ("Look" for the theme is retired) | S | -- |
| › Audience › Time | `appAudienceTable` :59 | `.time` | 1.1, a definition column: **the visit length it starts with** | renames | S | -- |
| › Audience › Roundness, Density | `appAudienceTable` :60-61 | `.roundness`, `.density` | own values `audience:<a>` of **1.2**'s closed choices | data move (P3.5b) | M | -- |
| › Audience › Ornaments | `appAudienceTable` :62 | `.ornaments` (read by `audiences.js:46`) | an own value of **4.4 Ornaments** (a new field there; guess, index 4.4) | data move (P3.5b) | M | -- |
| › Audience › The mascot (liveliness) | `appAudienceTable` :63 | `.mascotLife` (read by `core/profile.js` `guideLife` :66) | an own value of **7.1** Liveliness (`D.guide.life`) | data move (P3.5b) | S | -- |
| › Audience › Character | `mascot/size.js:20` (`appAudienceRows`) | `.character`; `azCharApply` (`mascot/size.js:9-10`) writes it into `D.guide.azuStyle` | an own value of **7.1** Character | data move (P3.5b) | S | `azCharApply` writes `D` from the visitor's audience. The own value removes that write. |
| › Audience › Guidance preset | `appAudienceTable` :64 | `.guidancePreset` (read by `guidance/catalog.js:305`, `guidance/editor.js:650`) | an own value of **7.4** Guidance level (`D.guidance.preset`) | data move (P3.5b) | S | -- |
| › Time (`ap:time`) › About | `appTimeTable` :69 | `D.app.times.<k>.minutes` | 1.1 **Visit length**, a definition column | renames | S | -- |
| › Time › A short tour, Deep dive | `appTimeTable` :70-71 | `.shortTour`, `.deepDive` (read by `audiences.js:38` `stepFits`, `guide/tell-more.js:20`) | retire (D31): each step's Shown (3.3.8) and Deep's own value of 7.2 Tell me more | drops (P3.5b) | M | -- |
| › Who's exploring (`s8onb`): Where to ask, Try, its Aa | `audiences/audiences.js:62-64` | `D.app.onboarding.askAudience` (25 reads) | its choices and their words: 1.1. The page, Where to ask and Try: **1.3 Onboarding** (D28) | splits | S | -- |
| › Audience in Settings (`s8set`, Aa) | `audiences/audiences.js:65` | `D.words.tx` | **1.3 Settings and You** | moves | S | -- |
| (none) | -- | -- | 1.1: What an audience changes (V8), What a visit length changes (V11), **Try as a visitor** | new (P3.5b) | M | -- |
| **Look and mode** (`ap:look`): Default mode, Accent, Look | `edApp` :82-84; `appAccentRow` :34-38; `appKnobRow` :28-32 | `D.wall.theme.mode, accent, look` (`core/theme.js:341`) | renames: **Theme and mode**. **1.2**, the app default; the wall's other value: **3.1 Theme**, a declared override, slot by slot (D23) | splits + data split | M | The App tab writes the wall's values today (DC30). §3.6 splits `D.wall.theme` into `D.app.theme` + `D.wall.theme`. P3.2 is editing `core/theme.js` now. |
| **Depth and motion** (`ap:depth`): Roundness, Density, Glass, Motion level, Under Reduce Motion | `edApp` :85-86; `appMotionRows` :108-110 | `D.wall.theme.roundness, density, glass, motion`; `D.app.motion.reduced` | 1.2 (the app default) + 3.1 (the override); Under Reduce Motion stays 1.2 | splits | M (with the row above) | -- |
| **Settings** (`ap:set`): the 6 offered rows | `appSettingsRows` :120-121 | `D.app.settings.*` (18 reads) | **1.3 Settings and You** | moves | S | -- |
| **Additions for the ThemeAsset** (`ap:adds`) | `appAdditions` :99-103 | `themeAdditions()` | 1.2, a LAB row | stays | S | -- |
| **Free colours** (`ap:free`, LAB) | `appFreeRows` :47-52, `appFreeScope` :41, handlers :127-134 | `D.theme` (the bar's look and mode set) | 1.2, a LAB row: light and dark side by side on Mode All; scoped by the bar's Theme | stays (P3.5b changes how it scopes) | M | Today "Premium" writes the base. Under the bar, All writes the base and Premium writes Premium's own values (§3.6). |
| P3.2's Components (App › Design system) | `src/components/registry.js` `componentDef` :21 | `D.app.components.<id>.<key>` | 1.2 | stays | S | -- |
| (none) | -- | -- | **1.3 Screens** (receives Onboarding, Settings and You); **1.4 Sound and haptics** (receives Feedback); **1.5 Policy** (receives the card's Sound rows); **1.6 On every wall** (planned) | new nodes | S | -- |

### 1.7 · Languages & Terms → 8 · Languages & Terms

`editor/words-tab.js` `edWords` :36-62.

| Today › foldout | Code home | Data | → Node | Move | Effort | Risk |
|---|---|---|---|---|---|---|
| 1 · Languages (`w1`): the table, Fallback language, Opens in, Same language another region, Add | `edWords` :37-43 | `D.wall.langs` | 8.1 | stays | S | -- |
| 2 · Terms (`w2`): the terms, Words, Definition per language, the term page, Delete, + Add term, Try a word | `edWords` :44-54 | `D.wall.terms` | 8.2 | stays | S | -- |
| 3 · Texts check (`w3`) | `edWords` :55-60; `locRefs` | computed | 8.3, a view | stays; add the missing sources (the hero's title, quiz questions, jokes, the audience words, Open Row words, topic names; index §5.1). In P3.5b: own values' boxes, and the bar's "PT 3 missing" opens it | M | -- |

### 1.8 · The new tabs

| Node | Receives from today's Lab | Move | Effort |
|---|---|---|---|
| 5.1 All media [V] | nothing (P5.3) | planned | S |
| 5.2 Media looks | Detail Card's Media and Interactive element looks; the media blocks' Look and media options and Video's Captions; Picture viewer › Counter; Video player › Captions (§1.4) | receives | M |
| 5.3 Framework stock | Default Media, once drawn (dead `s6m` today) | receives | S |
| 5.4-5.7 Wall Kits, Packs, Labels credits and partners, Authoring | nothing | planned | S |
| 6.0-6.3 Shared rules, Routes, Games, Moments | nothing (W's rows come in P4) | planned | S |

**Recommendation:** draw every index node, the empty ones as `planned()` foldouts (`editor/kit.js:75`) with the round that fills them ("PLANNED · P4"). The tree is then visible, and the structure test can hold the registry to the index (§4.1).

### 1.9 · The retired words (index §2.3, §5.6)

Counts are files under `src/` that contain the word, with comments included (`grep`, 2026-11-18). Only the words shown on screen must change. Help text is Editor words and changes too.

| Retired | → | Files | Where it shows |
|---|---|---|---|
| Specific Marker | Places | 26 | tab, help, links, notes, the setup note |
| Preview & Test | Test | 15 | 4.0, 7.6 titles, help |
| Patterns / Pattern | Block layouts / Block layout | 10 | 4.3, 3.3.7, the steps bar |
| Preset (guidance) | Guidance level | 8 | 7.4, App's Audience table, help |
| Look (for the theme), Look and mode | Theme, Theme and mode | 11 / 2 | the bar, App, help |
| Time (the option) | Visit length | 4 | the bar, App, a step's row |
| Effects (alone) | Marker effects / Card effects | 11 | Marker Config, 4.4 |
| Library (Ask's) | What it reads | 2 | 7.5 |
| Status (the block) | Condition | 13 | 4.3 |
| Focus on what I edit | Follow my edits | 3 | the preview bar |
| ^ Up / v Down (list order) | Move earlier / Move later | -- | 4.2, 3.3.7, 3.3.8 |
| Moments (the mascot's) | The mascot's moments | -- | 7.1 |

Words inside code ids (`data-fo`, `ui.tab`, word owners) are not on screen. Rename them only where §6 Q4 says so.

---

## 2 · The extension points

### 2.1 · How tabs, foldouts and rows are registered today

| Mechanism | Where | What it decides | The problem |
|---|---|---|---|
| Tab buttons | 3 in `page/page.html:25-27`; Guide inserted after Detail Card (`guide-tab.js:62-64`), App after Guide (`app-tab.js:22-24`), Languages & Terms appended (`words-tab.js:91`) | the tab order | The order is the HTML plus the order of three self-running functions in `build.py`'s `MODULES`. |
| A tab's body | `editor/shell.js` `renderEditor` :9: `firstAnswer("renderEditor.tab")`, else card / marker / global | which function draws | fine |
| A tab's sections | one HTML string per tab: `edCardDoc` (`card-tab.js:7-82`), `edMarker` (`marker-tab.js:33-49`), `edGlobal` over `GSECS` (`global-tab.js:2-11`), `edApp` (`app-tab.js:80-90`), `edWords` (`words-tab.js:36-62`), `edGuide` over `GUIDE_SECS` / `GUIDE_PLAN` (`guide-tab.js:15-97`) | section order and numbers | Numbers are written into titles in modules (`sectionTitle("1", …)`, `card/sections.js:65`; "3 · Guide script" in `guide/tour.js:168`). |
| Joiners | `edCard.html`: 41 joiners in 41 modules; `edMarker.html`: 15 in 13; `edGuide.html`: 6 in 2; `appProfiles.html`, `appAudienceRows`, `edCard.tab`: 1 each | which foldouts and rows exist, and where they sit | Each joiner parses the HTML, then inserts at its own anchor ("after `s7more`", "before the json box"), or moves rows by their label (`setRow`, `addRows`, `dropRow`: `shell.js:127-131`; `takeRow`: `texts.js:38`). The order depends on module order and on anchors. A label used as a key breaks when the label is renamed. |
| Re-arrangers | `texts.js` joiner :42-97 rebuilds 0, 1, 2, 5 and 7 in its own order (names in `COMP` :3-12); `GUIDE_PLAN` moves foldouts by id, rows by label, nodes by class | the final order | Two re-arrangers for one document, plus each joiner's anchor. |
| Where an owner lives | `texts.js` `ownerPath` :16, `goOwner` :107; `guide-tab.js` `guidePaths` :116-120; `guidance/editor.js` `guidePath.answer` :36 | where "Go to ›" lands, and in which tab | hard-coded per id prefix |
| Depth | `kit.js` `isOpen` :70 with `isOpen.answer` (`accordion.js:20`); `guide-tab.js` `guideDepths` :101-104 | open to level | per tab |
| Walks | `selftest.js` `ST_TABS` :21; `selftest-texts.js` `stwTab` :9; `demo.js` `rowsWithoutDemoAll` :86; `tests/runtest8.ps1` | the tabs walked | a list of tab ids |

**What already works:** the Guide tab's plan (round 14). Modules keep making their foldouts in one source document. `GUIDE_PLAN` places each one by id (a foldout), by label (a row) or by class (a node). What it cannot place is shown at the end with a console warning, never lost (`gtLeft` :83-84). This is the pattern to generalise.

### 2.2 · The target: one registry, in the index's order

A new `editor/tree.js` (the registry) and `editor/plan.js` (the engine, moved out of `guide-tab.js`):

```js
/* the index's tabs and nodes, in its order (EDITOR_INDEX.md §0, §4): the one place an order is written */
var ED_TABS=[{id:"app",label:"App"},{id:"global",label:"Marker Config"},{id:"places",label:"Places"},{id:"card",label:"Detail Card"},
  {id:"library",label:"Library"},{id:"exp",label:"Experiences"},{id:"guide",label:"Guide"},{id:"words",label:"Languages & Terms"}];
var ED_NODES=[{id:"1.1",tab:"app",title:"Profiles",sub:"…",role:"D R V"}, … {id:"4.6",tab:"card",title:"Card Controls",sub:"…",role:"D"}, …];
/* where each module's part goes: parts as GUIDE_PLAN has them (a foldout by id, whole; a row by its key; a node by its class; a
   foldout made here with parts); src names the document the part is drawn in */
var ED_PLAN={"1.4":[{fo:"s4h",src:"card"}], "4.6":[{fo:"s5top"},{fo:"s5bar"}, …, {ref:"D.card.cardCfg.openOne",to:"4.1"}], …};
```

| Piece | What it does |
|---|---|
| `ED_TABS` | the tab buttons, drawn by `shell.js` (the 3 buttons in `page.html` and the 3 self-running functions go) |
| `ED_NODES` | each node's number, title, sub-title and role. The engine writes the titles, so no module writes a number. |
| `ED_PLAN` | each node's parts, in order. A row is placed by its **key** (`rowKey`, `editor/demo.js:32`: its `@path`) first, by its label only when it has no key. `{ref:path,to:node}` draws a reference row ("Edit in Card ›"). |
| `ED_SOURCES` | the documents a tab needs: `card` = `edCardDoc()`, `guide` = `edCardDoc("guide")`, `marker`, `app`, `global`, `words`. Built once per draw and kept until the next `configChanged`. |
| `edDraw(tab)` | builds the sources its nodes name, places every part, marks each node's foldout `data-node="4.6"` (rows inherit it), and sends what is left over to a "Not placed yet" block, with a console warning that the structure test fails on. |
| Reused | a node whose today's foldout maps one to one keeps that foldout and its id (`s5` becomes node 4.6, re-titled), so `ui.op`, word owners and tests keep working. A node made of several sources is a new foldout `n:<id>`. |

**What changes in the modules:** almost nothing for a pure move. The plan moves a foldout by its id and a row by its key. Code changes only where:
- a row becomes a reference row (DC36, DC37, DC38);
- a label is a retired word;
- the data changes (P3.5b).

**What stops the order spreading again:**
- the static check fails on a section number written in a module (`sectionTitle("N", …)` with a literal, a title starting "N · ");
- the runtime structure test fails on a part the plan does not place, and on an order that differs from `ED_PLAN` (§4.1);
- the rule for new rows: a module adds a row to a foldout it owns, and the plan places that foldout. It never anchors next to another module's foldout to get an order. This is a ratchet: existing anchors move to the plan when their module is touched.

**Cross-tab moves.** Some parts leave their tab's document: Feedback → 1.4, Sound → 1.5, Media → 3.1, the topics → 4.7, the media element looks → 5.2, First pages → 1.3, the tour's end per point → 3.3.8. A tab then builds another tab's source. The guide's part is fast. **The whole Detail Card document is not:** the Guide tab took about 1.3 s while it built it (`card-tab.js:5-6`). Two rules:
- the small moved parts (Feedback, Sound, Media, the topic list, the Settings note, the viewer and player rows) become **parts drawn alone**: `edPart(id, draw)`, a function that returns that one foldout, so App and Places never build the card's document;
- the Library builds it (5.2 needs the element looks and the block options) and is measured: one draw under 300 ms on the developer's computer, or 5.2's parts also become `edPart`.

---

## 3 · The scope bar in the Lab

### 3.1 · The `Profiled` value and its paths

| Rule | The Lab |
|---|---|
| A field with no own value | stays a plain value (`D.card.secCfg.start = "tiles"`) |
| Its first own value wraps it | `{all: "tiles", by: {"theme:playful": {v: "arches", basedOn: "tiles"}}}` |
| The last own value reset | unwraps it back to the plain value |
| Keys | `option:value`, joined with `\|` in the order theme, audience, length: `theme:playful`, `audience:family\|length:quick` |
| Peers inside the value | words `{en, pt}`; colours `{light, dark}` |
| Words | `{all: {en, pt}, by: {"audience:family": {v: {pt: "…"}, basedOn: {en: "h:…", pt: "h:…"}, source: "ai", reviewed: false}}}`. An own value may fill only some boxes; `basedOn` is kept per box (index §1.4, a guess at the shape) |
| The same record at every owner | framework (the ThemeAsset's look options), app (`D.app.*`), wall (`D.wall.*`), POI (`D.poi.*`) |
| How to tell it from a plain object | `isProfiled(v)`: an object with exactly `all` and `by`. The static check confirms that no `D` default has both keys. |
| Never saved | the scope itself: `ui.scope = {theme, mode, lang, aud, len}`, each `"all"` when the Editor opens; `ui.viewOnly`; `ui.tryVisitor` |

**Theme tokens keep the ThemeAsset's form** (index §5.8, study §7.9): the base is `Theme.default` (`D.theme.modes[m].tokens`), and Premium's and Playful's own values are the knob options `look:premium` / `look:playful`, each with its per-mode sets (`core/theme.js` `themeOptions` :355, `themeModeSet`). The scope writes into them through the tokens' declared storage form. It is a second storage shape for one family, written down in one place. It is not a mapping layer.

### 3.2 · Where it lives in code

| Piece | Home | What |
|---|---|---|
| The records and the resolver | **new `core/scope.js`** | `isProfiled`, `wrap` / `unwrap`, `keyOf(scope, declared)`, `scopeResolve(rec, ctx, box)` (pure: Node-testable, as `tests/test10i` runs `profileResolve`), `pvOwners([records], ctx, box)` (slot by slot), `pv(path, ctx)` (the phone's value) |
| The declarations | each domain module, next to its rows (memory "Domain-centric, lowest owner") | `variesBy("D.card.secCfg.start", ["theme","audience"])`, with patterns for arrays (`"D.poi.card.*.shown"`). `core/scope.js` keeps the registry `VARIES`. A path with no declaration is never scoped. |
| The one write | `core/scope.js` `scopeSet(path, v, box)` | Writes the slot the bar names for what the field declares, and All for the rest. Wraps on a first own value and writes `basedOn`. Raises the toast's cases. Refuses while View only is on. |
| The Editor's value of a field | `core/scope.js` `scopeEdit(path)` | `{v, state: base / from / own / same, key, chips, check, conflict}`: everything the field mark needs |
| ↺ and Use for all | `scopeReset(path, key)`, `scopeUseAll(path, key)` | as index §1.4; Use for all on a combined value keeps single own values and the toast names them |
| Counts and reviews | `scopeOwn(filter)` over `VARIES`, kept until the next `configChanged` | the tab counts; V8, V9, V10, V11, V12 |
| The bar, the mark, the toast, the tint | `editor/kit.js` + `editor/kit.css` (`src/editor/` is outside the theme's ratchet, `tools/theme_ratchet.py:17`) | `scopeBar()` replaces `profileBar()` (:106-123); `scopeMark(path)` uses the row's existing mark slot (`row(…, mark)` :16, today `lookMark` :90); `scopeToast()`; `ed.closest(".ed")` gets the tint class |
| The rows that come for free | `pseg` / `psel` / `pslider` (`kit.js:94-96`) read `scopeEdit(path).v`. `row()` sees a declared `@path` in its control and adds the mark. Their write already passes one point: `setOpt.answer` → `setPath` (`card-tab.js:85-88`, and the input handlers :89-93), which becomes `scopeSet`. | Most declared fields need no change in their module. |
| The word boxes | a new kit widget, `kWords(path, opts)` | Language All: every box side by side, empty ones "PT missing". Language PT: the PT box only, with the EN source as a grey line above. The mark, per box. It is used by `txInputs` (`texts.js:21`), `fieldsFor` (`components.js:125`), a step's Says (`guide/tour.js:167`), the Header title and Open Row words (`marker-tab.js:74, 89`), section names (`card-tab.js:36`), topic names (`lenses.js:46`). One widget, every word box. |
| View only | `editor/shell.js` | A capture listener on `#ed` stops clicks, changes and typing on controls, and the kit draws them disabled, in the bar's tint. |
| The review views | **new `editor/reviews.js`**: one list (Field, Own value for, Value, All's value, ↺, Use for all, bulk) | used by V8 and V11 (App › 1.1), V9 (App › 1.2), V10 (Editor tools, a drawer under the bar), V12 (Places › 3.3.9); the bar's "PT 3 missing" opens V1, the Texts check |

The mock's code (`design_review/media_org/media_org_mock.html`: `PF` :1723-1731, `recGet` / `recSet` :1734-1735, `resolveKey` :1740-1746, `editKey` :1756-1761, `pfWidget` :1785-1801, `pfWrite` :1802-1823, `pfReset` / `pfUseAll` :1824-1833, `ownEntries` :1847, `renderScopeBar` :1867-1882) is the reference for each piece. It has two gaps the Lab must close:
- It resolves only the record of one owner. The Lab needs owners slot by slot (`pvOwners`).
- It resolves words whole. The Lab resolves them one box at a time (D-S3 rule 4: for each language, the most specific slot whose box is filled).

### 3.3 · The resolver

```
scopeResolve(rec, ctx, box):                       ctx = {theme, audience, length} (null = All); box = a language or mode, or none
  candidates = the keys of rec.by whose every part matches ctx      (an Expert visitor matches length:deep too: the lock)
  if box: keep the keys whose v has that box filled; drop an AI draft not reviewed (the phone shows the base until it is reviewed)
  sort: the most parts first; ties Theme, then Audience, then Visit length
  return {v: by[top].v or rec.all, key: top, conflict: the other keys with as many parts as top}

pvOwners(records from the framework up to the POI, ctx, box):
  merged.all = the lowest owner's all that is set; merged.by[k] = the lowest owner's by[k], key by key ("slot by slot", D23)
  return scopeResolve(merged, ctx, box)
```

It matches what the Lab already does. Today's knob order (`core/profile.js` `profileResolve` :48: the look's pick, then the audience's, then the wall's) and P3.2's option order (`src/components/registry.js` `compOpt` :29: the look's pick, then the author's) become:
- the framework's `theme:playful` slot (the ThemeAsset's look option) beats the app's base: an own value beats a base at every owner;
- a theme slot beats an audience slot of the same size (the tie rule).

The phone sees no change on the day the switch is made, and a test can prove it (§4.3).

### 3.4 · The phone's context: the scope, or the visitor

| Situation | What the phone resolves |
|---|---|
| The Editor, the bar on All | the base: no own values; theme base (no look option); mode = the wall's Default Mode; language = the wall's Opens in, through the phone's language stand-in. The bar says it beside All ("All · phone: EN"). |
| The bar on a value | that value: `ctx.theme = "playful"`, and so on. Language PT sets the phone's language; Mode Dark its mode. |
| Text, Motion, Screen reader (preview only) | written to their stand-ins: `P.profile.text`, `P.profile.motion`, `LAB.gdSR` |
| **Try as a visitor** (App › 1.1) | `P.profile`, Auto theme included: the visitor's own resolution, as the profile bar does today |

`profileNow()` (`core/profile.js:59`) keeps one resolution and takes its profile from `previewProfile()`: the scope, unless Try as a visitor is on. On All the audience is `null` for own values. `"explorer"` (the default audience) stays for the definition reads (age band, the start visit length).

### 3.5 · The marks, the toast, the counts, the tint

As index §1.4 and study §7.3-7.4. The Lab's details:

| Piece | The Lab |
|---|---|
| The marks | Base; From All (grey italic); Own ("Playful ↺": bold, the blue bar, the same look as `lookMark` today); Same for every … (Theme, Audience and Visit length tabs only, D-S7); Check (amber, Keep · Use All's); Conflict; Defines an option (1.1, 8.1); View only |
| The toast | under the bar, one at a time, about 6 s and longer while hovered. Only for a new own value, or a base written while the bar is off All (the peer tabs included). Undo calls `undo()`; Use for all calls `scopeUseAll`. Editor words name things, never ids (memory). |
| The counts | per tab value ("Playful 12"): every own value naming it at every owner on the open wall, combined values in each tab they name; Language: missing boxes ("PT 3 missing"), from the Texts check's list (`words-tab.js` `locRefs`) |
| The tint | the first off-All tab's colour on the Editor's frame and the Editing line, Language and Mode included. Editor CSS in `editor/kit.css`. |
| The Editing line | "Editing: All (every profile)" or "Editing: Playful · Family", Back to All, Differences N (V10). On Language and Mode it also says once what the tab changes ("PT changes only words; other edits apply to every language", D-S7). |
| Expert | Audience Expert → the Visit length tab shows "Deep, locked"; writes land in `audience:expert` alone |

### 3.6 · What migrates into it (no aliases: each old home is removed in the same round)

| Today | Where | Becomes | Effort |
|---|---|---|---|
| **The profile bar** writes the visitor's `P.profile` (look, mode, audience, time, text, motion, lang) | `kit.js:106-123`; `core/profile.js` `setProfile` :68 | The scope bar writes `ui.scope`. Look → Theme, Time → Visit length; each edit tab gains All; Auto leaves for Try as a visitor; Text and Motion are preview only. `PBAR_LABEL` / `PBAR_MOTION` (`kit.js:102-105`) go. | L |
| **`LAB.phone`** (the phone's language and Reduce Motion stand-ins) | `phone/preview-bar.js:9`, buttons :18-24; read by `profileEnv` (`core/profile.js:57`) and the language service | It stays the one home of the Lab's stand-ins for the phone's own system settings. Its two preview-bar buttons become read-only labels. The scope bar sets it: the "phone: EN" chip beside Language All cycles the phone's language (This computer's, en-GB, pt-PT, pt-BR, fr-FR), so the region fallbacks can still be tested; Motion's Phone value is `LAB.phone.reduce`. One value each (index §4.0). | M |
| **The audience words** (`D.words.ov`, per field and audience; Explorer is the base) | `audiences/audiences.js:16-36` (`ovState` :23, `setOv` :24, the `L.answer` joiner :26) | Own values on the fields: `"r:<row>"` → `D.poi.story[i].c.text`, `"g:<step>"` → `D.tour.guideSteps[j].text`, keyed `audience:family` / `audience:expert`. The states: **inherited** → From All; **draft** (`source:"ai"`, not reviewed) → the Draft mark (the phone shows the base until it is reviewed); **stale** (`basedOn` ≠ the base) → **Check**, now per box; **own** → Own. The Explorer column "Default" is All. The `L.answer` joiner and `OVMAP` go: `L()` (`core/words.js:8`) resolves wrapped words itself. | L |
| **`hidden` per audience** | `D.app.audiences[a].hidden` (`core/profile.js:24-26`; `audiences.js:47` in the `renderPhone.after` joiner, `stepFits` :38) | Each block's **Shown** (`D.poi.card[i].shown`), varying by audience and visit length. Expert's hidden Knowledge Check → `{all: true, by: {"audience:expert": {v: false}}}`. A step whose block is not Shown is left out. | M |
| **A step's `len`** (`notquick`, `deep`) | seeded at `audiences.js:36-37`; the Time row :81-82 | The step's **Shown**: `notquick` → `{all: true, by: {"length:quick": {v: false}}}`; `deep` → `{all: false, by: {"length:deep": {v: true}}}` | M |
| **`D.app.times.<k>.shortTour`, `.deepDive`** | `core/profile.js:28`; `appTimeTable` :70-71; `tell-more.js:20` | removed (D31): the steps' Shown, and `D.guide.tmStart`'s Deep own value (its "lover" choice goes) | S |
| **An audience's named picks**: roundness, density, ornaments, mascotLife, character, guidancePreset | `core/profile.js:24-26`; `appAudienceTable` :60-64; `mascot/size.js:9-10, 20` | own values `audience:<a>` on the fields at their homes: 1.2's closed choices, 4.4 Ornaments, `D.guide.life`, `D.guide.azuStyle` / `azuModel`, `D.guidance.preset`. `.look` and `.time` stay as definition columns. | M |
| **The guidance's own per-profile columns** | `guidance/catalog.js:51` (`perQuick`, `perDeep`, `auds`), the items' `auds` and `tourLen`; read in `guidance/scheduler.js` (5), `guidance/editor.js` (7) | own values: `perTour` with Quick's and Deep's own values; the group's and each item's Shown by audience | M |
| **The theme's Premium base and Playful differences** | `D.theme` base + knob options `look:premium` (empty) / `look:playful` (`core/theme.js:263-266`) | Theme All edits `Theme.default`; Premium and Playful edit their option's sets (their own values); Mode All shows light and dark side by side. The look's picks (Playful → Cobalt, Round, Solid) stay in the ThemeAsset as **the framework's `theme:playful` slot** of the closed choices: no data moves, and `pvOwners` reads them. | M |
| **Free colours** | `appFreeScope` :41: on Premium it writes `Theme.default` | All → the base; Premium → `look:premium`'s set; Playful → `look:playful`'s; light and dark side by side on Mode All | S |
| **The wall's theme picks** | `D.wall.theme` (`core/theme.js:341`), edited in App | **`D.app.theme`** (the app default, 1.2) + **`D.wall.theme`** (3.1, the wall's declared override, empty at first), resolved slot by slot (D23). Readers: `core/profile.js:45-48`, `services/motion.js:4`, `core/theme.js:385`, `app-tab.js`. | M (P3.5a: the split; P3.5b: the slots) |
| **P3.2's component options** | `src/components/registry.js` `compLookPick` / `compOpt` :26-29 (`varies:"theme"`, Playful's pick in the look option's `components`) | `D.app.components.<id>.<key>` may hold `{all, by}`. The look option's pick is the framework's slot. `varies` becomes the same declaration as `variesBy`. | S |

### 3.7 · Which existing field declares what (index §1.4's table, applied to the Lab)

Everything not listed declares nothing ("Same for every …") until its domain's round declares it (P4-P6).

| Lab field | Node | Family (§1.4) | Varies by | Storage |
|---|---|---|---|---|
| `D.theme` base tokens and the `look:premium` / `look:playful` sets (Free colours, LAB) | 1.2 | Theme tokens | Theme (layer), **Mode (peer)** | the ThemeAsset's form |
| `D.app.theme.look`, `.mode` and `D.wall.theme.look`, `.mode` | 1.2, 3.1 | which theme and mode a wall opens in | nothing | plain |
| `D.app.theme.accent, roundness, density, glass, motion` and the wall's override | 1.2, 3.1 | a wall's closed theme choices | Theme, Audience | `{all, by}`; framework slot: the look option's picks |
| `D.app.components.<id>.<key>` with `varies` (P3.2) | 1.2 | component options | each declares its own (Theme today) | `{all, by}`; framework slot: the look option's `components` |
| `D.card.cardCfg.topBand` | 4.1 | default-look picks (the sheet and top band) | Theme, Audience | `{all, by}` |
| `D.card.secCfg.start, divSec, divider, motion` | 4.2 | default-look picks (the section style) | Theme, Audience | `{all, by}` |
| `D.card.sections[i].start` | 4.2 | a section's own pick over the section style (guess: as an owner's pick) | Theme, Audience | `{all, by}` |
| `D.poi.card[i].k_look` | 3.3.7 | an owner's pick (a block's look pick) | Theme, Audience | `{all, by}` |
| `D.guide.azuStyle`, `azuModel` | 7.1 | the mascot's default look pick | Theme, Audience | `{all, by}` |
| `D.guide.life` | 7.1 | component option (liveliness) | Audience | `{all, by}` |
| `D.guidance.preset` | 7.4 | Guidance level | Audience | `{all, by}` |
| `D.guidance` group `ontour`: `on, life, every, perTour`; `auds` → Shown | 7.3 | the tour games' rows | Audience; `perTour` also Visit length | `{all, by}` |
| 4.4 Ornaments (new; from `.ornaments`) | 4.4 | component option (guess) | Theme, Audience | `{all, by}` |
| Knowledge Check's Try again (`KOPT`, "retry"; the key is a guess) | 4.3 | a kind's declared option | Audience | `{all, by}` |
| `D.words.tx.<key>` (every part's Aa) | the part | UI words | Language (peer), Audience, Visit length | `{all: {en, pt}, by}` |
| … except the visitor words of a definition (an audience's Shown as, `aud_*`; a section's name; a topic's name) | 1.1, 4.2, 4.7 | words of a definition | Language only | `{en, pt}` |
| `D.poi.story[i].c.text` and the rows' other words | 3.3.7 | content words | Language, Audience, Visit length | `{all: {en, pt}, by}` |
| `D.tour.guideSteps[j].text`, `.more`, `.after`; `D.poi.hero.title`; `D.poi.card[i].orw`; `D.tour.guideAsks`; `D.tour.tourQ.*`; the jokes | 3.3.7, 3.3.8 | content words | Language, Audience, Visit length | as above |
| `D.poi.card[i].shown` (new) | 3.3.7 | Shown | Audience, Visit length | `{all, by}` |
| `D.tour.guideSteps[j].shown` (new) | 3.3.8 | Shown | Audience, Visit length | `{all, by}` |
| `D.guide.tmStart` | 7.2 | what a visit length changes (Tell me more's deep parts, D31) | Visit length | `{all, by}` |
| `D.app.audiences.<a>.look, .time`; `D.app.times.<k>.minutes`; `D.wall.langs.*` | 1.1, 8.1 | the definitions of an option | nothing ("Defines every audience") | plain |
| `D.blocks.styles / motions / effects / patterns` values; the mascot tile's glaze, pattern, light, corners | 4.3, 4.4, 7.1 | a look's own values | nothing (D-S5) | plain |
| `D.poi.solemn`; `D.card.cardCfg.openAt, halfMax, …`; `D.card.ctl.*`; `D.app.settings.*` | various | facts, or options nothing declares yet | nothing | plain |

**The readers that must change** (they read a declared field directly):
- `secCfg.start / divider / divSec / motion`: 21 reads;
- `cardCfg.topBand`: 7;
- `D.wall.theme.*`: 15;
- the audience picks: about 6;
- `guideLife()` callers: 6.

Each becomes `pv(path)`. Words need nothing: they pass through `L()`, except the code that reads `x.text[lang]` directly (`guide/tour.js:167, 181`; `guidance/editor.js` `stepTextIn` :1194; the jokes' `txInputs`). Those use the same per-box read.

---

## 4 · The tests

### 4.1 · "Every Editor row sits on one index node"

| Part | How |
|---|---|
| Tagging | The engine (`edDraw`) puts `data-node="<id>"` on each node's foldout; a row placed alone carries its own. A row's node is its closest `[data-node]`. No module writes a node id. |
| The runtime test (new, `tests/test10?`: the next free name after P3.2's) | Over the local server, by real clicks on each tab's button, at Open to level 9: every `.row` and every editable table cell has a closest `[data-node]`; that node exists in `ED_NODES` and belongs to the tab drawn; no "Not placed yet" block; the drawn order of the nodes and of their parts equals `ED_PLAN`. With `MUTATE=1`: drop one part from `ED_PLAN` → the test fails. |
| The index parity | The same test reads `EDITOR_INDEX.md` §0 and §4's node rows (the "1.1 Profiles" cells) and checks that `ED_TABS` / `ED_NODES` have the same ids, names and order, so the registry cannot drift from the index. |
| The static check (`lab_src/check_structure.js`) | Counts a literal foldout id passed to `fo()` / `comp()` that no `ED_PLAN` part places (dynamic ids like `"sec:"+id` are placed through their parent), and a section number written in a module. The baseline is 0. |
| The retired words | The runtime test collects every label, summary, note and help text of the eight tabs and fails on a word of §1.9's list, with word boundaries and an allow list ("Card layout", "the mascot's moments"). This is the plan's "No row keeps a retired word". |

### 4.2 · The nine hand tests, by real clicks

The study's tests (§8) used the mock's fields. Here they run on the Lab's own fields. Each step is a click the developer can make (memory "Tests run in the prototype, by hand"). The test seeds its own values by clicks, never by writing `D`.

| # | Lab field | Real clicks | Then check | Mutation that must fail it |
|---|---|---|---|---|
| 1 | Detail Card › 2 Sections › Section start › Style (`D.card.secCfg.start`) | Theme Playful; Style → Arches (seeds Playful's own); Back to All; Style → Wave | The phone's section starts are Wave; the field shows the chip "Playful: Arches ↺"; `all` is wave and Playful's own is arches | `scopeSet` writes every slot |
| 2 | Divider › Between blocks (`D.card.secCfg.divider`) | Theme Playful; pick Hairline | The Editor is tinted; the line reads "Editing: Playful"; the toast reads "Saved for Playful only. Every other theme keeps None."; its **Undo** puts `D` back as it was | the toast's Undo does nothing |
| 3 | the same field | Playful; pick Tile Ornament; the toast's **Use for all themes**; Back to All | The base is Tile Ornament; no Playful chip; the field is a plain value again | Use for all keeps the own value |
| 4 | Card › Sheet › Half height max (`cardCfg.halfMax`: declares nothing) | Theme Playful; the field shows "Same for every theme"; drag it | The toast reads "Saved for every theme…"; `halfMax` stays plain | the tag missing on an undeclared field |
| 5 | Places › Ribeira Palace › Card › Pages › Story › a paragraph (`D.poi.story[r2].c.text`) | Language PT | One PT box, with the EN source as a grey line above; Language All → the EN and PT boxes side by side | PT shows both boxes |
| 6 | the same paragraph | Family, type a Family text; Back to All; Quick, type a Quick text; then Family + Quick | **Conflict:** "Family's words win over Quick's here". Type → "Family + Quick ↺", and the conflict goes. (The study's §8 wording, "Family alone shows the conflict mark", predates the confirmed rule, index §1.4 "Conflict", v2.2.1; this follows the index.) | the tie decided silently |
| 7 | the same paragraph | All; change its EN words | Family's own value shows **Check** ("All changed since…") on EN only; Keep and Use All's work | Check compares the whole value, not the box |
| 8 | the bar's "Playful N" count | click "Playful 1" (after test 1) | V9 opens and lists Section start; ↺ there clears it; the count goes | the count ignores app-level slots |
| 9 | View only | View only, Theme Playful | every Editor control is disabled; a click changes nothing in `D`; the phone shows Playful (`.ts-look-playful`) | View only lets a select change |

Toast buttons are tested one by one (memory "popup buttons and per-button tests"): Undo (2), Use for all (3), and the toast's close.

### 4.3 · The guard against direct readers

**The wrap-all test** (new, part of the scope test): load the Lab with a probe that wraps every declared field as `{all: v, by: {}}`. Compare the phone's self-test signature (`modelSig`, `editor/selftest.js:16`) on card, story, demo and gallery with the plain load. They must be identical. Any module that still reads a declared field directly changes the signature and fails. Run it again with one Playful own value per field, comparing against `pv`.

**The resolver's table test** (Node, as `tests/test10i`): about 40 rows over index §1.4:
- precedence, ties, the Conflict cases, owners slot by slot, the Expert lock;
- peers per box, a Draft excluded;
- wrap and unwrap, Use for all on a combined value.

### 4.4 · The self-test's impact

| Piece | Change |
|---|---|
| The tabs walked | `ST_TABS` (`selftest.js:21`), `stwTab` (`selftest-texts.js:9`), `tests/runtest8.ps1` read `ED_TABS`. Library and Experiences add only the moved rows (5.2) and planned nodes. |
| The scope during the walk | The walk sets the bar to All, View only off, Try as a visitor off. It writes the base, as today. Writes on a value are covered by §4.2 and §4.3, not by the walk. |
| `curOf` | (`selftest.js:7`) reads `scopeEdit(path).v` for a declared path; `getPath` would hand it a wrapped record and the "already this value" skip would misfire. |
| `BEHAVIOUR` | (`selftest.js:15`, extended in `app-tab.js:153`, `audiences.js:113`) loses `D.app.audiences.*.(look|time|ornaments|roundness|density|guidancePreset|character|mascotLife|hidden)` and `D.app.times.`: those rows leave or become definitions. |
| NO DEMO | (`demo.js:88`) Moved rows keep their keys and demos. New rows need a demo: a block's or step's Shown, the bar's own rows, the reference rows (exempt: no control). |
| Baselines | Every walk's counts change (rows leave App, reference rows replace duplicates). The per-tab `selftest_*.json` and README's baseline are written again once, in P3.5a and again in P3.5b, with `bad=0`. |

**Other tests touched** (by `grep` of `tests/`):
- 60 of 82 files name a tab id;
- 16 name `"marker"`;
- 50 name a `data-fo` id;
- 14 use the profile bar (`pbar` / `data-pf`): `test10a, 10d, 10h, 10j, 10k, 10m, 10s, 10u, 8f, 8g, 8l, 8z, 9l, 9n`;
- 3 use `D.words.ov` (`test8l`, `test9s`, `test9sb`);
- 1 uses `D.app.times` (`test10k`).

Most of the tab and foldout uses survive if the ids stay (§6 Q4).

---

## 5 · The split into rounds

### 5.1 · P3.5a · The tree and the moves (one round)

The eight tabs from the registry, every row on its node (§1), the retired words (§1.9), the D23 data split, the structure test.

| Group | Files | Count |
|---|---|---|
| New | `editor/tree.js` (the registry), `editor/plan.js` (the engine from `guide-tab.js`), the structure test | 3 |
| Editor | `editor/shell.js`, `kit.js` (`kTree`, planned badges), `card-tab.js`, `marker-tab.js` (the tree, the wall node), `global-tab.js`, `guide-tab.js`, `app-tab.js`, `words-tab.js`, `texts.js` (`COMP`, `ownerPath`, `goOwner` from the registry), `accordion.js`, `selftest.js`, `selftest-texts.js`, `setup-note.js`, `page/page.html` | 14 |
| Moves that need code | `card/controls.js` (the Expand Row reference row; `edPart` for Sound, Mini player, viewer, player), `audiences/lenses.js` (the topic list as its own part), `audiences/audiences.js` (`edPart` for Who's exploring), `guidance/editor.js` (DC36 read-only, the jokes' picker, Guidance level, Things to try), `world/wall.js` / `world/camera-ask.js` (DC37), `guide/tour-end.js` (the per-point rows), `core/theme.js` + `core/profile.js` + `services/motion.js` (`D.app.theme` / `D.wall.theme`) | about 10 |
| Retired words only | help texts and labels in about 12-15 more modules (§1.9) | about 13 |
| Tests | the structure test (new, above); the self-test baselines; mechanical updates where a label or a tab id changed | about 25 |
| Docs | `PROTOTYPE_STRUCTURE.md` (the registry and its rule), `README.md`, `STATE_MAP.md` (`ui.tab`, `D.app.theme`, the data whose Editor home moved), `EDITOR_INDEX.md` (§5.1 marked done, the Lab's node ids), the plan's tracker | 5 |

**About 40 source files**, about half of them a word or a label only. Tier: shared ground (every tab), so the round closes on **CORE**.

### 5.2 · P3.5b · The scope bar (one round)

| Group | Files | Count |
|---|---|---|
| New | `core/scope.js`; `editor/reviews.js` (V8-V12); the resolver's Node table test; the real-click test (the nine hand tests and the wrap-all test) | 4 |
| Core | `core/profile.js` (`previewProfile`, the named picks and times out), `core/theme.js` (the tokens' form, the slots), `core/words.js` (`L()` and wrapped words) | 3 |
| Editor | `editor/kit.js` + `kit.css` (the bar, the mark, `kWords`, the toast, the tint), `shell.js` (View only, the toast's slot, labelled Undo), `card-tab.js` (the write point), `app-tab.js` (1.1 definitions only, V8 / V11, Try as a visitor, Free colours), `texts.js` (`txInputs` → `kWords`), `words-tab.js` (the Texts check's own boxes), `components.js` (`fieldsFor` → `kWords`), `selftest.js` (`curOf`) | 9 |
| Domains | `audiences/audiences.js` (ov → fields, hidden → Shown, V12), `guide/tour.js` (Says, Shown), `guide/tell-more.js`, `mascot/size.js`, `guidance/catalog.js` + `scheduler.js` + `editor.js` (Guidance level, the games' columns), `card/sections.js` + `card/controls.js` (+ about 2 more readers of `secCfg` / `topBand`), `phone/preview-bar.js`, `src/components/registry.js` | about 12 |
| Tests | the 18 above (profile bar, ov, times), and the self-test baselines | about 18 |
| Docs | `PROTOTYPE_STRUCTURE.md` (the scope rule), `STATE_MAP.md` (`ui.scope`, the removed keys, the new `shown` fields), `THEME_MAP.md` §3-4, `LANG_MOTION_MAP.md` (the phone's stand-ins), `README.md` | 5 |

**About 28 source files.** The study guessed 15-20 (§7.14). The difference is the guidance's own per-profile columns, the direct readers and the word boxes.

**The cut line, if a smaller round is wanted:**
- **P3.5b1 · values:** `core/scope.js`, the bar, the mark, the toast, the tint, View only, the theme and Free colours, the closed choices, the card's picks, the component options, the mascot and guidance picks; hand tests 1-4, 8 and 9; the wrap-all and resolver tests. About 16 files.
- **P3.5b2 · words and Shown:** `kWords`, `D.words.ov` onto the fields, hidden and `len` → Shown, the guidance's columns, the times' columns, V8, V11 and V12; hand tests 5-7. About 14 files.

### 5.3 · The order, and the rounds that share these files

| File or area | P3.2 (now) | P3.3 | P3.4 | P3.5a | P3.5b |
|---|---|---|---|---|---|
| `core/theme.js` | yes (editing now) | -- | -- | `D.app.theme` split | the slots, the tokens' form |
| `src/components/registry.js` (+ families) | yes (new) | uses it | uses it | -- | `compOpt` by scope |
| `editor/app-tab.js` | Design system rows (guess) | -- | -- | moves | 1.1, Free colours |
| `editor/kit.js` | maybe | -- | -- | `kTree`, planned | the bar, the mark, `kWords` |
| `card/controls.js`, `card/sections.js` | -- | yes (markup, inline styles) | -- | Editor rows, reference row | `secCfg` / `topBand` readers |
| `card/hints.js`, `states.js`, `contents.js`, `elements.js`, `blocks.js` | -- | yes | -- | labels, placement | maybe |
| `audiences/*` (3) | -- | yes (Who's exploring, See it as) | -- | `edPart`, topic list | ov, Shown, V12 |
| `phone/settings.js`, `phone/preview-bar.js` | -- | `settings.js` | -- | -- | `preview-bar.js` |
| `guide/*.js` that build markup (about 12) | -- | -- | yes | labels (Preview & Test…), `tour-end.js` | `tour.js`, `tell-more.js` |
| `guidance/present.js` | -- | -- | yes | -- | -- |
| `guidance/editor.js`, `catalog.js`, `scheduler.js` | -- | -- | -- | labels, DC36 | the games' columns, Guidance level |
| `world/*.js` | -- | -- | yes (2) | DC37 | -- |
| `mascot/*` | -- | -- | `azu2d.css` | -- | `size.js` |

Every round of the table edits Editor rows in the files it rewrites. Only one builder works in `src/` at a time (memory). Two orders work:

| Order | For | Against |
|---|---|---|
| **P3.2 → P3.5a → P3.3 → P3.4 → P3.5b → P4** (recommended) | P3.3 and P3.4 add their component rows straight into nodes of a tree that exists (the plan's rule: "a new Editor row is placed in a node"). P3.5a moves rows before those rounds rewrite the same files, so nothing is moved twice. P3.5b comes after P3.4, once the chrome's and the dock's declared options exist, and after both have rewritten the readers it changes. | P3.5a lands between two theme rounds. The P3 ratchet's end (P3.4) moves one round later. |
| P3.2 → P3.3 → P3.4 → P3.5a → P3.5b → P4 (the plan's) | It keeps P3's components together. | P3.3 and P3.4 place new rows in today's foldouts, and P3.5a moves them again. Their Editor rows have no node to land on. |

---

## 6 · Risks and open questions

| # | Risk or question | Recommendation |
|---|---|---|
| Q1 | **Direct readers.** A declared field becomes `{all, by}` on its first own value. Any code still reading it as a plain value breaks, maybe silently (a select shows nothing, a class reads `[object Object]`). | `pv(path)` for every reader of a declared path (§3.7's counts); the **wrap-all test** (§4.3) in the core set; declare a field only in the round that changes its readers. |
| Q2 | **The phone: the scope or the visitor?** On the phone, Settings and Who's exploring write `P.profile`. If the phone follows the scope, a tap on the phone's Settings › Dark seems to do nothing. | A visitor pick made on the phone turns on **Try as a visitor**, and the Editing line says so at once ("The phone plays the visitor's own picks · Back to the scope bar"): no silent fallback (PROTOTYPE_STRUCTURE's rule). The developer's call: **ask**. |
| Q3 | **`LAB.phone` and the bar's Language and Motion.** The index says the bar sets the phone's language and Reduce Motion, "one value each". The bar's Language holds only the wall's languages, but the region tests need en-GB, pt-BR, fr-FR. | Keep `LAB.phone` as the one home of the phone's system stand-ins. Set it from the bar ("All · phone: EN" cycles it; Motion's Phone value is `LAB.phone.reduce`), and make the preview bar show it read only. |
| Q4 | **Tab ids.** Renaming `ui.tab` `"marker"` → `"places"` (and `"words"`) touches 16 to 60 test files, the self-test's baselines and `runtest8.ps1`. Keeping `"marker"` leaves a retired word in code. | Rename the tab ids in P3.5a, in one mechanical pass with the test updates, because the index is the vocabulary. Keep the foldout ids (`s5bar`, `gd:*`, `ap:*`): they are word owners, saved open states and test anchors, and never shown. |
| Q5 | **Speed of cross-tab sources.** Building the whole Detail Card document for App, Places or the Library would bring back the Guide tab's 1.3 s. | `edPart` for the small moved parts (§2.2); the Library measured (under 300 ms, else its parts become `edPart` too); the sources kept until `configChanged`. |
| Q6 | **D23 in the Lab.** Today one `D.wall.theme` is edited in App. The index puts the app default in 1.2 and the wall's override in 3.1. | Split it in P3.5a (`D.app.theme` = today's values; `D.wall.theme` = `{}`), resolved app → wall slot by slot. P3.5b adds the profile slots. P3.2 is editing `core/theme.js` now: start after it. |
| Q7 | **Editor homes that move before their data.** Feedback → 1.4 (`D.card.fb`), Sound → 1.5 (`cardCfg.audioOverlap`, `earbuds`, `lockScreen`), the focal point → 3.3.4 (`D.poi.hero.fx`, `fy`). The index's new paths are guesses or "proposed". | Move the rows now and keep the data paths. Note each one in `STATE_MAP.md`, and move the data with its domain (P4 for policy and feedback, P5.3 for records). |
| Q8 | **Keep / Skip and Shown on a step.** "Skip: the tour leaves this step out" is the same as Shown Off on All. Two controls for one meaning. | Merge them: Skip becomes Shown Off on All, and the Keep row goes. The developer's call (it changes a built row): **ask**. |
| Q9 | **Hand test 6's wording** in the study (§8) conflicts with the Conflict rule the index confirmed (v2.2.1). | Use §4.2's version: seed Family's and Quick's own values, then Family + Quick shows the conflict. |
| Q10 | **P3.2's `varies:"theme"`** is a string, and the Playful pick sits in the theme's look option. | Ask P3.2's builder now (it is cheap mid-round) to make `varies` a list (`["theme"]`). P3.5b then reads it as the same declaration as `variesBy`, and reads the look option's pick as the framework's slot (§3.6). No data moves. |
| Q11 | **The guidance's own per-profile columns** (`auds`, `perQuick`, `perDeep`, `tourLen`) are a third per-profile storage the index does not name. | Move them to own values in P3.5b (index 7.3 and 7.4: "set with the scope bar"), with the scheduler's 5 reads through `pv`. |
| Q12 | **The mascot has values, not named looks** (glaze, pattern, light, corners). Under D-S5 a Playful mascot with another glaze needs a named mascot look, which the Lab does not have. | Declare only the character / source pick (`azuStyle`, `azuModel`) by theme and audience now. Named mascot looks are their own feature (7.1, later). |
| Q13 | **Empty nodes:** draw the index's empty nodes or hide them? | Draw them as planned foldouts with the round that fills them (§1.8): the tree is visible, and the parity test holds the registry to the index. |
| Q14 | **Seeding.** The hand tests need own values. Seeding them in `D`'s defaults would make the Lab open with marks. | Seed by real clicks inside each test. The Lab opens with no own values, except the ones that come from migrated data (the Family and Expert words, Expert's hidden quiz, the Quick and Deep steps). |

---

## 7 · Not verified

- **No browser run.** The Places, Guide, App and Languages & Terms trees were read from code. The Detail Card and Global Scene trees were read from DOM dumps written by the self-test on 2026-11-18 at 01:12 and 01:15; rows in foldouts the dumps had closed were read from code.
- **P3.2 was editing during the read.** `core/theme.js`'s `D.wall.theme` moved from line 305 to 341 between two reads. `src/components/` is new and was only skimmed (`registry.js` :1-35).
- **Counts of readers, files and tests** are `grep` counts (comments included). The rename counts in §1.9 cover files, not words on screen.
- **Not measured:** the 300 ms budget, and the claim that the whole Detail Card document is slow for other tabs (it rests on `card-tab.js:5-6`'s comment about the Guide tab).
- **Guesses** (marked in the text): the Knowledge Check's "retry" key, 4.4 Ornaments as a new field, `D.card.sections[i].start` declaring theme and audience, the "Default emphasis" rename, the shape of `basedOn` per box (index §1.4 marks it a guess too), the test names (`test10?`).

---

## 8 · P3.5a as built: where it differs from this map, and why

P3.5a and P3.5a2 are built (`editor/tree.js`, `editor/plan.js`, `tests/test10x`, `tests/test10y`). These parts of §1 and §2 were built differently:

| Map | Built | Why |
|---|---|---|
| §1.1 the preview bar's Shown (`s0bar`) and Show each row's demo move to 0 · Editor tools | They stay in 4.0 Test; Open to level, Find, the category chips and the accordion bar are 0 · Editor tools (the tab's top bar, on all eight tabs) | A row outside every node fails "every row on a node"; the scope bar (P3.5b) is the Editor tools' new home and takes them. |
| §1.1 Find filters blocks only | Find filters every row and foldout of the tab drawn (`edFind`), blocks still by `matchQ` | Find sits over every tab now; filtering only the card's blocks there would mislead. |
| §1.3 the Places tree: picking the wall shows 3.1, a POI 3.3 | Places is three lists (P3.5a2, index §4.3): The wall (one item), Zones (its TODO lines: no zone data yet) and the POIs in the wall's order (`poiList()`, `D.wall.wallPois`); a POI's line, opened, makes it the open point and holds 3.3's nodes; Move earlier / Move later on each line; the picker is gone | One draw for the structure test and the self-test; one wall in the Lab; the Lab's two wall points with no card (the city on the hill, the arcades) are zones by the index (3.2) and stay in `D.wall.wallPois` until P4 gives zones their data |
| §1.3 the Header's Focus across / down, Loop clip, Model → 3.3.4 Media | They stay in 3.3.7 Card › Pages › Header; 3.3.4 is planned (P5.3) | They show only when Page of is Header: placed in 3.3.4 they would leave an empty node most of the time. P5.3 moves them with the media records. |
| §1.3 the tour's end per point → 3.3.8 | This point's picks and The block move (by key); the point's own questions stay in 7.2 › The tour's end | The questions are a table with its own buttons, not rows: moving them needs `tour-end.js` split (P4, with the place's records). |
| §1.4 Picture viewer › Counter, Video player › Captions → 5.2 | They stay in 4.6 | The Library would build the card's document for two rows (Q5); they move with P5.3's media looks. |
| §1.4 Status → Condition (its name on screen) | Not renamed | The block's name is its key in `D.card.blockDefs`; P6.1 renames the blocks to Unity's keys and gives each a display name. |
| §1.5 Start the app, Today is, the Lab's wall → 0 · the preview bar | They stay in 7.6 Test | They are filled by `edGuide.html` after placement; the preview bar is redrawn in P3.5b with the scope bar. |
| §1.5 Things to try → 7.2 Ways in; In Settings → 1.3 | They stay in 7.4 | Drawn by `edGuide.html` once 7.4 is placed (the plan cannot place a row a joiner adds later). |
| §1.5 / D28 First pages → 1.3 Onboarding, 7.4 a reference row | First pages stays in 7.4; 1.3 Onboarding has a reference row to it ("Edit in Guide › The mascot speaks up") | Its form is built by `guidance/editor.js` inside the guide's document: App would build the guide's document for it. P4 (Onboarding's screens) moves it. |
| §1.6 Settings → 1.3 Settings and You, Who's exploring split | `ap:set`, Audience in Settings and the Settings panel's words in 1.3 Settings and You; Who's exploring whole in 1.3 Onboarding | Its rows (Where to ask, Try) are the page's; the choices are the audiences 1.1 defines. |
| §1.8 5.2 Media looks: the media blocks' Look and media options | The Media and Interactive element looks only (`edCardDoc("library")`, one draw about 225 ms) | The blocks' rows sit in each block's foldout; moving them by key needs the whole card document (900 ms). They move with P6's blocks. |
| §1.8 4.5 Templates with "Picked in" | The card starters, read only, each "Picked in: Places › 3.3.7 Card" | As mapped; the block pages' "Starts with" stays on each block (4.3). |
| §1.1 the accordion on all eight tabs | On all eight, as the outline (P3.5a2, index §0.1): level 1 opens every tab's level-1 nodes, a node with no level-2 part stays one collapsed line, a list node always opens; Collapse all goes back to it | The developer's call 23: each tab reads in 2 seconds |
| §1.5 DC37: 7.5 Ask about the view shows What's in view's state with "Edit ›" | As mapped (P3.5a2): The mascot comments is a reference row (`edRefRow`, On / Off read only, "Edit in Guide › The mascot speaks up ›" to 7.4 › Content › What's in view) | -- |
| §2.2 `ED_SOURCES` kept until the next `configChanged` | Built once per draw | A source depends on `ui` too (open foldouts, the selected block): a cache would draw stale parts. Every tab draws under 300 ms but Detail Card (about 900 ms, as before) and Guide. |
