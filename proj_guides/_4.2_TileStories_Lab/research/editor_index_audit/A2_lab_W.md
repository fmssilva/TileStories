# A2 · Editor index audit: the frozen World Editor Lab (W)

Auditor A2, 2026-11-17. Read only. Audited against `lab_src/EDITOR_INDEX.md` v1 (§0-§9) and `_4.2_Lab_Merge_Plan.md` §5 calls 7 and 19.

**Scope:** every tab, foldout, sub-foldout and row of W, read row by row:
- `W:20_editor_kit.js`, `21_tab_global.js`, `22_wall_life_rows.js`, `23_tab_specific.js`, `24_tab_app.js`, `25_editor_cards.js`, `26_tab_experiences.js`, `27_tab_decisions.js`, `28_editor_shell.js`, `29_json.js`;
- the Editor parts of `31_main.js`, `32_design.js`, `33_markers.js`, `34_profiles.js`;
- `35_kids_kit.js` and `36_kids_flows.js`, which have **no Editor rows**. Their hard-coded data is listed as "no row" items, because each still needs a home;
- the Editor shell `_archive/_4.1.2_Prototype/lab_src/shell_body.html` (`shell:`), plus the data files feeding rows (`01_data.js`, `30_tap.js`).

`W:` = `proj_guides/_archive/_4.1.2_Prototype/lab_src/js/`.

**How each item was run:**
- The decision tree of index §3 was applied exactly as written: the first "yes" wins. "T2" means step 2, and so on.
- The result was then compared with the index's §4 tables and §5.2 inventory.

**Statuses:**
- **OK:** the tree and the index agree.
- **MISSING:** no node fits.
- **AMBIGUOUS:** the tree allows two or more nodes.
- **MISPLACED:** the index puts it where the ownership rule (§1, D17, call 18) contradicts.
- **CONFLICT:** the index's tables or inventory and its decision tree disagree, or two parts of the index disagree.

Fix references (F1…) point to part B.

---

## A · Coverage table

### A.1 · Outside the tabs (the Editor shell)

| # | Item | file:line | Tree → node | Index places it | Status | Fix |
|---|---|---|---|---|---|---|
| 1 | Editor header: which wall and config file is open | shell:43 | T10 → the wall (3.1)? It is Editor chrome, not data | not listed ("Outside the tabs" names only the profile bar, Undo/Redo, preview bar) | MISSING | F21 |
| 2 | Load & Populate Rig (Unity only) | shell:45 | no step fits (an Editor command) | not listed | MISSING | F21 |
| 3 | Save All to JSON (Unity only) | shell:45 | no step fits | not listed | MISSING | F21 |
| 4 | Undo / Redo (Editor top and view bar) | shell:19-20, :45; `W:11_play_hud.js:63` | outside the tabs | Outside the tabs | OK | |
| 5 | Profile bar › Look (also picks **which look the design rows save into**) | `W:34_profiles.js:122` | T2 (the visitor picks a look) → P; but it is also the editing scope | "the visitor's profile, a Lab stand-in" | AMBIGUOUS | F1, F22 |
| 6 | Profile bar › Mode (colours save into this mode) | `W:34_profiles.js:124` | same as 5 | same | AMBIGUOUS | F1, F22 |
| 7 | Profile bar › Audience (Profiles › Visitors rows save into this option) | `W:34_profiles.js:125` | same as 5 | same | AMBIGUOUS | F1, F22 |
| 8 | Profile bar › Time (Profiles › Time rows save into this option) | `W:34_profiles.js:126` | same as 5 | same | AMBIGUOUS | F1, F22 |
| 9 | Profile bar › Text (preview only) | `W:34_profiles.js:127` | T2 fires first (the visitor picks a text size) → P / Settings and You. The Lab-tool step comes too late | Outside the tabs (a Lab stand-in) | CONFLICT | F1 |
| 10 | Tabs row: App · Global Scene · Specific Marker · Detail Card (disabled) · Experiences · Guide (disabled) · Decisions | shell:47-55 | the 8-tab tree | §0. Note: the index's W inventory lists the order "Global, Specific, Experiences, App, Decisions" and cites `W:28_editor_shell.js:12`. The real order is the one shown here (`shell:48-54`), and the tab dispatch is at `W:28_editor_shell.js:13`. | OK | F32 |
| 11 | Scene views: Wall / Style / Precision / Wall Life / App | shell:5-11; `W:11_play_hud.js:57` | T3 Lab | the phone's preview bar (LAB ONLY); call 14 makes them a "Phone \| Scene" switch | OK | |
| 12 | Device: phone / tablet, portrait / landscape | shell:12-15; `W:12_device.js:119-123` | T3 Lab | preview bar (LAB ONLY) | OK | |
| 13 | Play ▶ / Replay ↻ | shell:18; `W:11_play_hud.js:11-12` | T3 Lab | preview bar (LAB ONLY) | OK | |
| 14 | Keys help ⌨ | shell:21, 32-38; `W:11_play_hud.js:61` | T3 Lab | preview bar (LAB ONLY) | OK | |
| 15 | HUD | shell:17 | T3 Lab | preview bar (LAB ONLY) | OK | |
| 16 | Scene tools: Edit, Polygon, Path, Points, Rectangle | shell:24-30 | T9 position → Places | 3.3.2 | OK | |
| 17 | Camera sliders (closer, tilt, walk around) | `W:12_device.js:124-127` | T3 Lab | preview bar (LAB ONLY) | OK | |
| 18 | Help "?" buttons and their texts (HELP: styles, width … reduce) | `W:20_editor_kit.js:2-35, 47-48` | T4 "Is it a word?" → yes → Aa, every language. But these are **author-facing** Editor words | not addressed | AMBIGUOUS | F3 |
| 19 | Row scope tag ("from Premium", own value ↺) | `W:20_editor_kit.js:49-56`; `W:34_profiles.js:70-77` | the based-on / Overridden · Reset pattern | §1.4 (D17 marking) | OK | |
| 20 | List element controls: ↑ "Move up", ⧉ Duplicate, − Remove, "used by N" | `W:24_tab_app.js:364-373`; `W:31_main.js:151`; `W:21_tab_global.js:60-61` | "used by N" is V3 (OK). "Move up" is the glossary's word for moving a **home** (§2.3), but W uses it to reorder a list. §1.5 says "Duplicate exists only for blocks and templates", yet W and B both duplicate looks | glossary §2.3; §1.5 | CONFLICT | F8, F33 |
| 21 | Opening a foldout plays its demo on the phone | `W:20_editor_kit.js:59-73, 96-110` | §8.5 demo (▸) | §8.5 | OK | |

### A.2 · App tab (W `appTab`, `W:24_tab_app.js:462-501`)

| # | Item | file:line | Tree → node | Index places it | Status | Fix |
|---|---|---|---|---|---|---|
| 22 | App tab (W's first tab) | `W:24_tab_app.js:466-500` | tab 1 | §0 tab 1 | OK | |
| 23 | **0 · Profiles** (section) | `W:24_tab_app.js:468`; `W:34_profiles.js:313-346` | T2 fires: "Does the visitor choose it on the phone?" Yes, the visitor picks an audience and a time → "the visitor (P); its Editor part is one row in Settings and You" | 1.1 Profiles [R] | CONFLICT | F2 |
| 24 | Visitors › Shown as | `W:34_profiles.js:324` | T4 word → the audience's content field | 1.1 | OK | |
| 25 | Visitors › Look (the audience's default look) | `W:34_profiles.js:325` | T2 → "the author's default at the thing's home"; T10 → 1.1 | 1.1 ("look") | OK | |
| 26 | Visitors › Children's text | `W:34_profiles.js:326` | T10 → 1.1 | 1.1 | OK | |
| 27 | Visitors › Azu the mascot (joins the coach mark and tips) | `W:34_profiles.js:327` | T10 → 1.1 (an audience's pick) | 1.1 ("the mascot's liveliness") | OK | |
| 28 | Visitors › Games first | `W:34_profiles.js:328` | T10 → 1.1 | 1.1 | OK | |
| 29 | Visitors › Coach line (per audience) | `W:34_profiles.js:329` | T4 word: the coach mark's Aa (1.3 Main AR), the audience's field (1.1), or a first tip (7.4)? The step's "or" has no tie-breaker | 1.1 ("its words on it") | AMBIGUOUS | F3, F27 |
| 30 | Visitors › Preview: Sticker earned, Tile album | `W:34_profiles.js:330` | T3 Lab → "the owning tab's Preview & Test" | the App tab has no Preview & Test node | MISSING | F7 |
| 31 | Time › Shown as | `W:34_profiles.js:333` | T4 → the time option's content field → 1.1 | 1.1 | OK | |
| 32 | Time › About (minutes) | `W:34_profiles.js:334` | T10 → 1.1 | 1.1 | OK | |
| 33 | Time › POIs at rest (levels shown) | `W:34_profiles.js:335` | T10 → 1.1 (a pick, V8) | 1.1 | OK | |
| 34 | Time › Card text (layer) | `W:34_profiles.js:336` | T10 → 1.1 | 1.1 | OK | |
| 35 | Time › Deep-dive block | `W:34_profiles.js:337` | T10 → 1.1 | 1.1 | OK | |
| 36 | Time › Pointers at most | `W:34_profiles.js:338` | T10 → 1.1 | 1.1 (it caps 1.3 Pointing › How many; see C14) | OK | |
| 37 | Time › Longest tour | `W:34_profiles.js:339` | T10 → 1.1 | 1.1 | OK | |
| 38 | Interests › Emphasis (a glow and ★ on the marker, first among pointers) | `W:34_profiles.js:342` | T10: users = every marker plus the pointers → Global Scene (a marker default) or App 1.1 | the word "interests" appears nowhere in 1.1 | AMBIGUOUS | F15 |
| 39 | Interests › Preview chips | `W:34_profiles.js:343` | T3 → the App tab's Preview & Test | no node | MISSING | F7 |
| 40 | Interest list: 6 interests keyed to categories, with **their own labels** ("Royal life" vs the category "Royal Government") (no row) | `W:34_profiles.js:139` | T4 for the labels; the list itself is a wall vocabulary → E7 → Global Scene › 2.1? | not addressed | AMBIGUOUS | F15 |
| 41 | **1 · Design system** (section) | `W:24_tab_app.js:469`; `W:32_design.js:293-350` | T6 the theme and UI components → 1.2 | 1.2 | OK | |
| 42 | Look and mode › Titles face | `W:32_design.js:303` | T6 → 1.2 | 1.2 | OK | |
| 43 | Look and mode › Outline | `W:32_design.js:304` | T6 → 1.2 | 1.2 | OK | |
| 44 | Look and mode › Shadow style | `W:32_design.js:305` | T6 → 1.2 | 1.2 | OK | |
| 45 | Look and mode › **Markers** (a look dresses every POI in one point style; Playful → Storybook) | `W:32_design.js:306`; `W:33_markers.js:68` | Not itself a look: it is a theme picking a **marker** look. T10 → every marker → Global Scene (2.4 default picks), or 1.1 ("any domain's look by name") | not addressed | AMBIGUOUS | F16 |
| 46 | Light and dark › In the app (default) | `W:32_design.js:308` | T2 → P (Settings › Light or dark) + the author's default at its home → 1.2 | 1.2 "look and mode" | OK | |
| 47 | Colour › Accent (closed list) | `W:32_design.js:310` | T6 → 1.2 | 1.2 | OK | |
| 48 | Colour › Glass (blur / solid) | `W:32_design.js:311` | T6 → 1.2 | 1.2 | OK | |
| 49 | Colour roles › Glass: colour, opacity, blur | `W:24_tab_app.js:543-544` | T6 → 1.2 | 1.2 | OK | |
| 50 | Colour roles › Text, Secondary text, Border, Border opacity, Accent, Text on accent (+ contrast badges) | `W:24_tab_app.js:545-547, 538-540` | T6 → 1.2 | 1.2 | OK | |
| 51 | Colour roles › Icon buttons: Button, opacity, Icon, Label pill, Label text | `W:24_tab_app.js:548-549` | T6 → 1.2 | 1.2 | OK | |
| 52 | Colour roles › Panels: Panel, opacity, Text, Secondary text | `W:24_tab_app.js:551-552` | T6 → 1.2 | 1.2 | OK | |
| 53 | Colour roles › Copy from the other mode | `W:24_tab_app.js:556, 560` | an action on 1.2 | 1.2 | OK | |
| 54 | Type › Titles | `W:32_design.js:315` | T6 → 1.2 | 1.2 | OK | |
| 55 | Type › Text size (the look's scale) | `W:32_design.js:316` | T6 → 1.2. The visitor's own size is P, by T2 | 1.2 | OK | |
| 56 | Spacing and shape › Corners | `W:32_design.js:318` | T6 → 1.2 | 1.2 | OK | |
| 57 | Spacing and shape › Density | `W:32_design.js:319` | T6 → 1.2 | 1.2 tokens. 1.1 also lists "density" as an audience's named pick (see C13) | OK | |
| 58 | Spacing and shape › Icon line | `W:32_design.js:320` | T6 → 1.2 | 1.2 | OK | |
| 59 | Depth and motion › Shadows | `W:32_design.js:322` | T6 → 1.2 | 1.2 | OK | |
| 60 | Depth and motion › Motion (follow the phone / full / reduced) | `W:32_design.js:323` | T2 → P + the author's default → 1.2 | 1.2 "Under Reduce Motion" | OK | |
| 61 | Depth and motion › Motion style | `W:32_design.js:324` | T6 → 1.2 | 1.2 | OK | |
| 62 | Components › Buttons › Action button size | `W:32_design.js:327` | T6 → 1.2 Buttons | 1.2 (example 4) | OK | |
| 63 | Components › Buttons › Action button shape | `W:32_design.js:328` | T6 → 1.2 | 1.2 | OK | |
| 64 | Components › Panels (a guide only) | `W:32_design.js:330-331` | T6 → 1.2 | 1.2 (⚡ DC3 "Panel") | OK | |
| 65 | Components › Controls › Selected chips | `W:32_design.js:333` | T6 → 1.2 | 1.2 | OK | |
| 66 | Components › **Lists and messages** (rows, toast, banner, badges, loading, progress; a guide only) | `W:32_design.js:335`; kit page `:178-186` | T6 → 1.2, but no sub-node: 1.2 names "buttons, icons, panels, controls, lists, navigation, sheets" and leaves out messages, badges, progress and loading | 1.2 (partly) | MISSING | F38 |
| 67 | Patterns › Navigation › Current tab | `W:32_design.js:338` | T6 → 1.2 | 1.2 | OK | |
| 68 | Navigation › Bar | `W:32_design.js:339` | T6 → 1.2 | 1.2 | OK | |
| 69 | Navigation › Fill | `W:32_design.js:340` | T6 → 1.2 | 1.2 | OK | |
| 70 | Navigation › **Destinations** (3: Wall, Explore, You · 4: + Saved · 5: + Tours) | `W:32_design.js:341` | Not a look: it is the app's information architecture. T10 → App, but 1.2 or 1.3? | 1.2 (inventory, as a whole) | AMBIGUOUS | F18 |
| 71 | Navigation › Labels | `W:32_design.js:342` | T6 → 1.2 | 1.2 | OK | |
| 72 | Navigation › Page titles | `W:32_design.js:343` | T6 → 1.2 | 1.2 | OK | |
| 73 | Sheets › Opens at (peek / half / full) | `W:32_design.js:346` | T6 UI component → 1.2. Yet 4.1 Card › Sheet and the On-tap "Screen card" (#144) also set the card sheet's stop | 1.2 | AMBIGUOUS | F17 |
| 74 | Sheets › Grabber | `W:32_design.js:347` | T6 → 1.2 | 1.2 | OK | |
| 75 | Kit page background on the phone: Dimmed / Tiles / Plain | `W:32_design.js:117-120` | T3 → the App tab's Preview & Test | no node | MISSING | F7 |
| 76 | Fixed tokens with no row: durations 120 / 220 / 360 / 500, the scrim rule, the sheet dim | `W:32_design.js:48-50, 331, 346` | T1 code (a fixed rule) | §3 step 1 | OK | |
| 77 | The Playful look's tokens and colours (no row; a delta on Premium) | `W:34_profiles.js:96-99`; `W:35_kids_kit.js:6-9` | T6 the theme → 1.2 | 1.2 | OK | |
| 78 | Playful kit: doodle icons, the decor palette (no row) | `W:35_kids_kit.js:13, 29-42` | T6 → 1.2 (icons, tokens) | 1.2 | OK | |
| 79 | Azu's images (wave, point, cheer, head; light and dark) (no row) | `W:35_kids_kit.js:14-19, 44-45` | T10 the mascot → Guide 7.1 (look) | 7.1 | OK | |
| 80 | Playful-only icon per experience (tour_1 → compass…) (no row) | `W:35_kids_kit.js:23-24` | the experience's own icon (6.x) or the look's icon set (1.2)? | not addressed | AMBIGUOUS | F29 |
| 81 | **2 · Start** › Loading lines (toggle) | `W:24_tab_app.js:470` | T10 → 1.3 Start | 1.3 | OK | |
| 82 | Start screen words: eyebrow, title, body, and the loading line **per audience** | `W:32_design.js:266-269` | T4 word → the Start screen's Aa, but it varies by audience: the Aa or 1.1? | 1.3 (per-audience words not addressed) | AMBIGUOUS | F3 |
| 83 | **3 · Onboarding** › Show onboarding | `W:24_tab_app.js:471` | T10 → 1.3 Onboarding | 1.3 | OK | |
| 84 | Onboarding › Ask the look | `W:24_tab_app.js:472` | T2: the visitor picks the look, so "its Editor part is one row in App › Screens › **Settings and You** (offered or not)". But this "offered" row is in **Onboarding** | 1.3 Onboarding | CONFLICT | F2 |
| 85 | Onboarding › Quick icons (light / dark, language, text size) | `W:24_tab_app.js:473` | same as 84 | 1.3 Onboarding | CONFLICT | F2 |
| 86 | Onboarding › Ask who the tour is for | `W:24_tab_app.js:474` | same as 84 | 1.3 Onboarding | CONFLICT | F2 |
| 87 | Onboarding › Ask how long | `W:24_tab_app.js:475` | same as 84 | 1.3 Onboarding | CONFLICT | F2 |
| 88 | Onboarding › Ask interests | `W:24_tab_app.js:476` | same as 84 | 1.3 Onboarding | CONFLICT | F2 |
| 89 | Onboarding › Language icon | `W:24_tab_app.js:477` | same as 84 (T2 fires before T5 Languages) | 1.3 Onboarding | CONFLICT | F2 |
| 90 | Onboarding screen words and the audience example card (with its tag lists) | `W:34_profiles.js:179-230` | T4 → the screen's Aa → 1.3 | 1.3 | OK | |
| 91 | Playful onboarding decoration: Azu says "Olá!", parallax layers (no row) | `W:36_kids_flows.js:14-45` | T10 table: "the mascot → Guide" and "the screens around the wall → App" both fit | not addressed | AMBIGUOUS | F34 |
| 92 | **4 · Main AR screen** › Search (at the top, at the bottom, off) | `W:31_main.js:128` | T10 → 1.3 Main AR (an instance of the Search component) | 1.3 "search". But **2.6 also owns "the Search box … component with its Aa"** | CONFLICT | F11 |
| 93 | Search › Shape (pill / bar) | `W:31_main.js:129` | a declared property of the instance → 1.3 | 1.3 | OK | |
| 94 | Search › Voice | `W:31_main.js:129` | → 1.3 | 1.3 | OK | |
| 95 | Search › Filter button | `W:31_main.js:129` | → 1.3 | 1.3. But 2.6 owns "the … Filters button component with its Aa" | CONFLICT | F11 |
| 96 | Search › Settings gear | `W:31_main.js:129` | → 1.3 | 1.3 | OK | |
| 97 | Category filter (behind the filter button / under the search / above the buttons / off) | `W:31_main.js:131` | T10 → 1.3 "category filter" or 2.6 "filters" | both nodes claim it | AMBIGUOUS | F11 |
| 98 | Where am I › Wall mini-map | `W:31_main.js:133` | T2 → P (Settings › Wall mini-map) + the author's default → 1.3 | 1.3 "where am I" | OK | |
| 99 | Where am I › POI dots on the map | `W:31_main.js:134` | → 1.3 | 1.3 | OK | |
| 100 | Where am I › "Near …" | `W:31_main.js:135` | → 1.3 | 1.3 | OK | |
| 101 | Action bar › Arrange (bar / corners) | `W:31_main.js:158` | T10 → 1.3 | 1.3 "action bar" | OK | |
| 102 | Action bar › Buttons (the list, its order, remove) | `W:31_main.js:150-152, 159` | → 1.3 | 1.3 | OK | |
| 103 | Action bar › Add a button. Its catalogue BAR (Explore, Azu, You, Tours, Play, Saved, Map, Settings) is code; the labels and tips are words | `W:31_main.js:24-33, 154-155` | T1 for the catalogue; T4 → Aa for the words | 1.3 | OK | |
| 104 | Action bar › Azu (mascot button / plain button / off) | `W:31_main.js:160` | T10 table: "the mascot → Guide" vs "the screens around the wall → App". 7.2 owns the tour's "ways in" | 1.3 | AMBIGUOUS | F34 |
| 105 | Action bar › Explore | `W:31_main.js:161` | → 1.3 | 1.3 | OK | |
| 106 | Action bar › You (in the bar / avatar / inside Explore) | `W:31_main.js:162` | → 1.3 | 1.3 | OK | |
| 107 | Help › Coach mark (Azu: "Tap a glowing building") | `W:31_main.js:138` | T10 → 1.3 Help, or 7.4 (a first tip said by the mascot) | §4.1 1.3 "help", but the §5.1 inventory sends **B's equivalent** ("Onboarding hints › Wall hint") to **7.4** | CONFLICT | F27 |
| 108 | Help › Hint when the wall is out of view | `W:31_main.js:139` | → 1.3 | 1.3 | OK | |
| 109 | Wall labels › Label colours (Label, opacity, Label text) | `W:31_main.js:140-141`; `W:24_tab_app.js:553` | T6 "the theme → 1.2" (a colour role); 1.3 Main AR lists "wall labels"; 2.3 owns "the marker labels' typography" | three nodes | AMBIGUOUS | F10 |
| 110 | Pointing › When it leaves the screen (pointer / close / keep) | `W:24_tab_app.js:520` | → 1.3 (it is stored in `D.app.tap`) | 1.3 "pointing" | OK | |
| 111 | Pointing › Its pointer (name + arrow / arrow) | `W:24_tab_app.js:521` | → 1.3 | 1.3 | OK | |
| 112 | Pointing › Keep other pointers while a POI is open | `W:24_tab_app.js:522` | → 1.3 | 1.3 | OK | |
| 113 | Pointing › Point to (none / the best few / all) | `W:24_tab_app.js:524` | T2 → P (Settings › Arrows) + the author's default → 1.3 | 1.3 | OK | |
| 114 | Pointing › How many | `W:24_tab_app.js:525` | → 1.3 | 1.3 | OK | |
| 115 | Pointing › Pick by | `W:24_tab_app.js:527` | → 1.3 | 1.3 | OK | |
| 116 | Pointing › Only from level | `W:24_tab_app.js:528` | → 1.3 | 1.3 | OK | |
| 117 | Pointing › Look (chip / arrow / dot) | `W:24_tab_app.js:529` | → 1.3 | 1.3 | OK | |
| 118 | Pointing › Show how far | `W:24_tab_app.js:530` | → 1.3 | 1.3 | OK | |
| 119 | Main AR words: the search placeholder **per audience**, the hint, "Near" | `W:31_main.js:64, 99` | T4 → the element's Aa, but it varies by audience | 1.3 | AMBIGUOUS | F3 |
| 120 | **5 · On tap** (section) | `W:24_tab_app.js:480-489` | T6 On tap → 1.3 | 1.3 On tap | OK | |
| 121 | Base elements › Button order (priority) | `W:24_tab_app.js:405-406` | → 1.3 (D10) | 1.3 | OK | |
| 122 | Base elements › Button label | `W:24_tab_app.js:408` | T4 → the button's Aa → 1.3 | 1.3 | OK | |
| 123 | Short labels for the same buttons (ROWL, SHORT; no row) | `W:30_tap.js:135-136` | T4 → the button's Aa → 1.3 (a second word per button) | 1.3 | OK | |
| 124 | Base elements › Shows (auto / always / off); the NEEDS rules are code | `W:24_tab_app.js:409-410`; `W:30_tap.js:31-35` | T10 → 1.3; T1 for NEEDS | 1.3 "Auto rule" | OK | |
| 125 | Action type registry ACTIONS (shown read only per row) | `W:24_tab_app.js:411`; `W:01_data.js:122-136` | T1 code | §2.1 note | OK | |
| 126 | Base elements › Button look: use the Design system's buttons, Size, Shape, Surface | `W:24_tab_app.js:415-420` | T6 → 1.2 (dropped from On tap) | example 4: dropped | OK | |
| 127 | Tag components › Name (+ add / duplicate / remove) | `W:24_tab_app.js:429, 437` | T6 On tap → 1.3 looks | 1.3 | OK | |
| 128 | Tag components › Kind (label, chip, card, immersive, panel) | `W:24_tab_app.js:430` | → 1.3 | 1.3 | OK | |
| 129 | Tag components › Width (immersive) | `W:24_tab_app.js:431` | → 1.3 | 1.3 | OK | |
| 130 | Tag components › Picture (photo / video / none, from the POI) | `W:24_tab_app.js:432` | → 1.3 (a declared content reference) | 1.3 | OK | |
| 131 | Tag components › Category, One-line summary, Buttons inside | `W:24_tab_app.js:433-434` | → 1.3 | 1.3 | OK | |
| 132 | Tag components › **Tag colours** (the `tags` role per mode) | `W:24_tab_app.js:438, 550` | T6: "the theme → App › Design system" (1.2) | inventory: On tap › its looks (1.3) | CONFLICT | F14 |
| 133 | Action components › Name | `W:24_tab_app.js:446` | T6 → 1.3 | 1.3 | OK | |
| 134 | Action components › Kind (radial, capsule, in the tag, dock, tiles) | `W:24_tab_app.js:447` | → 1.3 | 1.3 | OK | |
| 135 | Action components › At most | `W:24_tab_app.js:448` | → 1.3 | 1.3 | OK | |
| 136 | Action components › Labels under the icons | `W:24_tab_app.js:449` | → 1.3 | 1.3 | OK | |
| 137 | On-tap styles › Default for the whole app | `W:24_tab_app.js:375` | → 1.3 | 1.3 "the default layout pick" | OK | |
| 138 | On-tap style › Name | `W:24_tab_app.js:382` | → 1.3 | 1.3 | OK | |
| 139 | On-tap style › Focus (ring / pulse / spotlight / none) | `W:24_tab_app.js:383` | → 1.3 | 1.3 (overlaps the region style's Focus; see C6) | OK | |
| 140 | On-tap style › Tag | `W:24_tab_app.js:384` | → 1.3 | 1.3 | OK | |
| 141 | On-tap style › Tag placement | `W:24_tab_app.js:385` | → 1.3 | 1.3 | OK | |
| 142 | On-tap style › Actions | `W:24_tab_app.js:386` | → 1.3 | 1.3 | OK | |
| 143 | On-tap style › Distance to the marker | `W:24_tab_app.js:387` | → 1.3 | 1.3 | OK | |
| 144 | On-tap style › **Screen card** (none / peek / half) | `W:24_tab_app.js:393` | T6 → 1.3 look; but it picks the card sheet's stop, which 1.2 Sheets and 4.1 Card › Sheet also set | 1.3 | AMBIGUOUS | F17 |
| 145 | On-tap style › Focus, Tag, Actions on the wall; Distance from the wall | `W:24_tab_app.js:389-391` | → 1.3 | 1.3 | OK | |
| 146 | On-tap style › Ask field | `W:24_tab_app.js:394` | → 1.3 (it places Ask; Ask itself is 7.5) | 1.3 | OK | |
| 147 | Coming soon › Badge, Line, Page text (per audience) | `W:24_tab_app.js:510-511`; `W:34_profiles.js:157-162` | T4 → "its UI element's Aa". Call 14 says "Coming soon is a **card state**", so the element is 4.6 Loading and states | 1.3 On tap › Coming soon | CONFLICT | F9 |
| 148 | Coming soon › Preview (On the wall / What's coming page) | `W:24_tab_app.js:512` | T3 → the App tab's Preview & Test | no node | MISSING | F7 |
| 149 | When the phone moves › Screen card makes way | `W:24_tab_app.js:487` | → 1.3 | 1.3 | OK | |
| 150 | When the phone moves › Keep the tap UI inside the screen | `W:24_tab_app.js:488` | → 1.3 | 1.3 | OK | |
| 151 | **6 · Explore menu** › Tours | `W:24_tab_app.js:491` | → 1.3 Explore (entries) | 1.3 | OK | |
| 152 | Explore › Games | `W:24_tab_app.js:491` | → 1.3 | 1.3 | OK | |
| 153 | Explore › Moments on the wall | `W:24_tab_app.js:491` | → 1.3 | 1.3 | OK | |
| 154 | Explore › Wall layers | `W:24_tab_app.js:491` | → 1.3 | 1.3 | OK | |
| 155 | **7 · Settings and You** › On the wall (area offered) | `W:24_tab_app.js:496` | T2 → 1.3 Settings and You | 1.3 | OK | |
| 156 | Settings and You › Sound and motion (area) | `W:24_tab_app.js:497` | T2 → 1.3 | 1.3 | OK | |
| 157 | Settings and You › Help and about (area) | `W:24_tab_app.js:498` | T2 → 1.3 | 1.3 | OK | |
| 158 | Settings and You › Preview (Settings / You buttons) | `W:24_tab_app.js:499` | T3 → the App tab's Preview & Test | no node | MISSING | F7 |
| 159 | The phone's Settings rows: Tour for, Time, Interests, Look, Light or dark, Text size, Language, Wall mini-map, Names, Arrows, Highlight my interests, Life on the tiles, Sounds, Vibration, Reduce motion, the help rows, Privacy, About (no Editor row each) | `W:34_profiles.js:233-273` | T2 → P; the Editor offers them by area | 1.3 Settings and You | OK | |
| 160 | Tile album: its sets of finds per wall area, and its entry in Explore (Playful; no row) | `W:36_kids_flows.js:5-11, 65-93`; `W:32_design.js:279` | a collection over places: Experiences › Games (6.2), Guide › Games on the tour (7.3, find-it words), or the Collect block (4.3, call 16)? | not addressed | AMBIGUOUS | F28 |
| 161 | Sticker earned: card, haptic, chime (no row) | `W:36_kids_flows.js:49-63` | T10 → 1.4 Sound and haptics (the moments table) | 1.4 | OK | |
| 162 | The You screen: the visit at a glance, saved places, collection (no row) | `W:34_profiles.js:276-299` | → 1.3 Settings and You | 1.3 | OK | |

### A.3 · Global Scene tab (W `globalTab`, `W:21_tab_global.js:1-44`)

| # | Item | file:line | Tree → node | Index places it | Status | Fix |
|---|---|---|---|---|---|---|
| 163 | Global Scene tab, groups 1-6 (the group headers dissolve) | `W:21_tab_global.js:4-38` | tab 2 | §0 | OK | |
| 164 | 1 · Wall › Config (read only) | `W:21_tab_global.js:6` | T10 → the wall → 3.1 | 3.1 | OK | |
| 165 | Wall › Wall mesh (reference) | `W:21_tab_global.js:6` | T10 → 3.1 | 3.1 | OK | |
| 166 | Wall › **Alignment error** (cm, measured on the device) | `W:21_tab_global.js:7` | T3 (Play Mode simulates it) or T10 (a measured property of the wall → 3.1)? | **4.2 2.7 owns "the measured alignment error"**, while the **§5.2 inventory sends the whole Wall fold to 3.1** | CONFLICT | F13 |
| 167 | Geo-reference (planned): control points, fit quality, derived lat / lon | `W:21_tab_global.js:9` | T9 position → Places 3.1 | 3.1 | OK | |
| 168 | Categories › Category label | `W:21_tab_global.js:11` | T4 → the content field in its row → 2.1 | 2.1 | OK | |
| 169 | Categories › Colour | `W:21_tab_global.js:11` | T10 (a table) → 2.1 | 2.1 | OK | |
| 170 | Categories › Icon (placeholder) | `W:21_tab_global.js:11` | → 2.1 | 2.1 (§9: icon sets not checked) | OK | |
| 171 | Text & Fonts (locked, "existing") | `W:21_tab_global.js:14` | → 2.3 | 2.3. The W inventory has no row for it; 2.3's "From" omits W | OK | F32 |
| 172 | 2 · Looks › Point styles › Default for the whole app | `W:33_markers.js:221` | T6 marker → 2.4 "default picks" | 2.4. The label says "app" while the index says wall | OK | |
| 173 | Point styles table: swatch, name, used, duplicate | `W:33_markers.js:222-226` | T6 → 2.4 + V3 | 2.4 | OK | |
| 174 | Point style › Name | `W:33_markers.js:239` | → 2.4 | 2.4 | OK | |
| 175 | Point style › Shape | `W:33_markers.js:241` | → 2.4 | 2.4 | OK | |
| 176 | Point style › Size | `W:33_markers.js:242` | → 2.4 | 2.4 | OK | |
| 177 | Point style › Fill | `W:33_markers.js:243` | → 2.4 | 2.4 | OK | |
| 178 | Point style › Category shows as | `W:33_markers.js:244` | → 2.4 | 2.4 | OK | |
| 179 | Point style › Rim, Rim colour | `W:33_markers.js:245` | → 2.4 | 2.4 | OK | |
| 180 | Point style › Shadow | `W:33_markers.js:246` | → 2.4 | 2.4 | OK | |
| 181 | Point style › Icon (line / symbol / none) | `W:33_markers.js:248` | → 2.4 | 2.4 | OK | |
| 182 | Point style › Icon size, Icon line | `W:33_markers.js:249` | → 2.4 | 2.4 | OK | |
| 183 | Point style › **Label** (always / when tapped / off) | `W:33_markers.js:251` | T6 marker → 2.4, but 2.3 owns "the marker labels' typography" | 2.4 via the point styles; 2.3 by its "owns" column | AMBIGUOUS | F10 |
| 184 | Point style › Label style (glass chip / halo) | `W:33_markers.js:252` | same as 183 | 2.3 vs 2.4 | AMBIGUOUS | F10 |
| 185 | Point style › Label size | `W:33_markers.js:252` | same (typography) | 2.3 vs 2.4 | AMBIGUOUS | F10 |
| 186 | Point style › Label face | `W:33_markers.js:253` | same (typography) | 2.3 vs 2.4 | AMBIGUOUS | F10 |
| 187 | Point style › Label position (right / below) | `W:33_markers.js:253` | same | 2.3 vs 2.4 | AMBIGUOUS | F10 |
| 188 | Point style › Status ring, Ring gap | `W:33_markers.js:255-256` | → 2.4 (the outline look) | 2.4 | OK | |
| 189 | Point style › Badge, Badge size | `W:33_markers.js:257` | → 2.4 | 2.4 | OK | |
| 190 | Point style › Effect, Strength | `W:33_markers.js:259-260` | → 2.4 (marker effect) | 2.4 | OK | |
| 191 | Point style › Intro (pop / fade) | `W:33_markers.js:261` | → 2.4 | 2.4 | OK | |
| 192 | Status levels table: Intact, Partial damage, Destroyed, Unknown, each with its dash and badge mark (no row) | `W:33_markers.js:25-30, 151-159` | T10 (a wall table) → Global Scene → 2.4 `outline_levels` | 2.4 | OK | |
| 193 | Line icon and symbol art per category (no row) | `W:33_markers.js:12-23` | → 2.1 (icon) | 2.1 | OK | |
| 194 | Region styles › Default for the whole app | `W:21_tab_global.js:19` | T6 → 2.4 | 2.4 | OK | |
| 195 | Region styles table: name, preview, precision chip, used, duplicate, delete, add | `W:21_tab_global.js:51-69` | → 2.4 + V3 | 2.4 | OK | |
| 196 | Region style › Precision ("hides ≈X cm") + notice | `W:21_tab_global.js:75-76` | → 2.4 (it compares with 2.7's measured error) | 2.4 | OK | |
| 197 | Line › Width | `W:21_tab_global.js:80` | → 2.4 | 2.4 | OK | |
| 198 | Line › Min / max | `W:21_tab_global.js:81` | → 2.4 | 2.4 | OK | |
| 199 | Line › Corner smoothing | `W:21_tab_global.js:82` | → 2.4 | 2.4 | OK | |
| 200 | Line › Colour, Fixed colour | `W:21_tab_global.js:83-84` | → 2.4 | 2.4 | OK | |
| 201 | Line › Opacity | `W:21_tab_global.js:85` | → 2.4 | 2.4 | OK | |
| 202 | Line › Pattern, Dash, Gap | `W:21_tab_global.js:88-89` | → 2.4 | 2.4 | OK | |
| 203 | Line › Offset outward / Bracket margin | `W:21_tab_global.js:90` | → 2.4 | 2.4 | OK | |
| 204 | Line › Glow, Glow width, Glow intensity | `W:21_tab_global.js:91-92` | → 2.4 | 2.4 | OK | |
| 205 | Line › Double line, Double gap | `W:21_tab_global.js:93-94` | → 2.4 | 2.4 | OK | |
| 206 | Vertices › Show at | `W:21_tab_global.js:98` | → 2.4 | 2.4 | OK | |
| 207 | Vertices › Mark | `W:21_tab_global.js:100` | → 2.4 | 2.4 | OK | |
| 208 | Vertices › Size | `W:21_tab_global.js:101` | → 2.4 | 2.4 | OK | |
| 209 | Vertices › Colour, Fixed colour | `W:21_tab_global.js:102-103` | → 2.4 | 2.4 | OK | |
| 210 | Fill › Fill mode (none, tint, gradient, spotlight, pattern, media) | `W:21_tab_global.js:107` | → 2.4 | 2.4 | OK | |
| 211 | Fill (media) › **Fit** | `W:21_tab_global.js:109` | T6 has two bullets that fit: "a marker → Global Scene › Markers" and "a media kind → Library › Media looks" | 2.4 | AMBIGUOUS | F5 |
| 212 | Fill (media) › **Opacity** | `W:21_tab_global.js:110` | same as 211 | 2.4 | AMBIGUOUS | F5 |
| 213 | Fill (media) › **Video plays** (loop / on tap) | `W:21_tab_global.js:111` | same as 211 | 2.4 | AMBIGUOUS | F5 |
| 214 | Fill › Edge feather | `W:21_tab_global.js:112, 129` | → 2.4 | 2.4 | OK | |
| 215 | Fill (spotlight) › Dim the wall | `W:21_tab_global.js:115` | → 2.4 (overlaps the On-tap spotlight; see C6) | 2.4 | OK | |
| 216 | Fill › Colour, Fixed colour | `W:21_tab_global.js:116-117` | → 2.4 | 2.4 | OK | |
| 217 | Fill › Blend | `W:21_tab_global.js:118` | → 2.4 | 2.4 | OK | |
| 218 | Fill (gradient) › Shape, Angle, Alpha from, Alpha to | `W:21_tab_global.js:120-123` | → 2.4 | 2.4 | OK | |
| 219 | Fill (pattern) › Pattern, Scale, Opacity | `W:21_tab_global.js:125-127` | → 2.4 | 2.4 | OK | |
| 220 | Motion › Intro: Preset, Duration, Segment delay, Direction | `W:21_tab_global.js:132-137` | → 2.4 | 2.4 | OK | |
| 221 | Motion › Idle: Preset, Period, Intensity, Count | `W:21_tab_global.js:138-142` | → 2.4 | 2.4 | OK | |
| 222 | Motion › Focus (on tap): Preset, Amount, Duration | `W:21_tab_global.js:143-147` | → 2.4 (see C6) | 2.4 | OK | |
| 223 | Tag styles (planned): from a plain label to a small card, anchored on the wall; the level's **T layer at rest** uses it | `W:21_tab_global.js:22, 152` | T6: at rest it is a marker part (2.4 or 2.3); on tap it is an On-tap look (1.3) | inventory: 1.3 On tap › its looks | AMBIGUOUS | F37 |
| 224 | Model styles (planned): scale, base and shadow, occluder, rise-out | `W:21_tab_global.js:23` | T6: "a media kind → 5.2", or a marker layer (the levels' M layer) → 2.4? | inventory: 5.2 (guess) | AMBIGUOUS | F36 |
| 225 | 3 · Levels › Level name (read only) | `W:21_tab_global.js:154` | → 2.2 | 2.2 | OK | |
| 226 | Levels › Layers P / R / T / M | `W:21_tab_global.js:155` | → 2.2 | 2.2 | OK | |
| 227 | Levels › Point style pick | `W:21_tab_global.js:156` | → 2.2 | 2.2 | OK | |
| 228 | Levels › Region style pick | `W:21_tab_global.js:157` | → 2.2 | 2.2 | OK | |
| 229 | Levels › On tap pick | `W:21_tab_global.js:158` | → 2.2 | 2.2 | OK | |
| 230 | Levels › Reveal delay | `W:21_tab_global.js:159` | T10 → Global Scene; 2.2 is the nearest node, though its "owns" column does not name it | 2.2 | OK | F23 |
| 231 | 4 · Life › Wall Life (wall level): the rows table (name, kind, anchor, trigger, ▶, delete) | `W:22_wall_life_rows.js:10-23, 64-70` | Each row is a prefab plus its configuration (T8 → 3.1 Media) **and** a use with a cue (3.1 On the wall) | inventory: 3.1 / 3.2 On the wall | AMBIGUOUS | F24 |
| 232 | Wall Life › Add a row from a kind template (K5, K6) | `W:22_wall_life_rows.js:24-32, 69` | Creating the row creates a component at its home (3.1 Media) and a use (On the wall) | On the wall | AMBIGUOUS | F24 |
| 233 | Row › Kind, Lives, Made with (read only) | `W:22_wall_life_rows.js:46-47` | T1 code (help where a kind is chosen) | §2.1 | OK | |
| 234 | Row › Name | `W:22_wall_life_rows.js:48` | an author-facing name | On the wall | OK | |
| 235 | Row › Anchor (sky band) | `W:22_wall_life_rows.js:52` | the use's placement → 3.1 On the wall | 3.1 On the wall | OK | |
| 236 | Row › Trigger (reveal, loop, focus, unfocus, every; lapse later) | `W:22_wall_life_rows.js:55`; `W:01_data.js:44` | the use's cue → On the wall. The trigger list is code (T1) | On the wall (⚡ "Trigger" is not in the glossary) | OK | F8 |
| 237 | Row › Every from / to, Delay | `W:22_wall_life_rows.js:56-57` | the cue's parameters → On the wall | On the wall | OK | |
| 238 | Row › **Reduce motion** (still frame / hidden), per row | `W:22_wall_life_rows.js:58` | T10 lands on the place (the tree accepts it). Call 18: "a use stores only pick + intensity + placement + cue"; "every effect declares Calm, Reduced and a still" | On the wall | MISPLACED | F25 |
| 239 | Row › K5 Particles settings: Sprite, Count, Speed | `W:22_wall_life_rows.js:43` | component configuration (D9, 3.1 Media) or look values (5.2)? | On the wall | AMBIGUOUS | F6 |
| 240 | Row › K6 Screen guest settings: Edge, Stay, Hide while a card is open (the "Mascot peek" row) | `W:22_wall_life_rows.js:44`; `W:01_data.js:115` | T10 table: "the mascot → Guide" vs the wall (DC23, open) | On the wall | AMBIGUOUS | F35 |
| 241 | Row › Prefab path + Edit prefab (Unity) | `W:22_wall_life_rows.js:60-61` | T8 a file → its home: 3.1 Media | inventory: On the wall | MISPLACED | F24 |
| 242 | Row › ▶ Trigger now | `W:22_wall_life_rows.js:19, 61` | T3 → the owning tab's Preview & Test. Wall Life's owner is Places, which has none | no node | MISSING | F7 |
| 243 | Wall Life › Settings › Reduce motion (the wall default: still / hidden) | `W:22_wall_life_rows.js:72` | T2 (the visitor's Reduce Motion) → "the author's default at the thing's home": the wall (3.1), App › Policy (1.5), or each look's Reduced form (5.2)? | not mapped | AMBIGUOUS | F25 |
| 244 | Wall Life › Settings › Show regions (Lab) | `W:22_wall_life_rows.js:73` | T3 → the owning tab's Preview & Test (Places has none) | not mapped | MISSING | F7 |
| 245 | Ambient sound (planned): clip, volume, trigger; wall and per POI | `W:21_tab_global.js:32` | T8 file → Media; its use → On the wall; but 1.4 Sound and haptics owns "sounds" | inventory: 3.1 / 3.2 On the wall | AMBIGUOUS | F26 |
| 246 | 5 · Behaviour › Orientation (locked) | `W:21_tab_global.js:35` | → 2.5 | 2.5 | OK | |
| 247 | Behaviour › LOD (locked) | `W:21_tab_global.js:35` | → 2.5 | 2.5 | OK | |
| 248 | Behaviour › Zoom (locked) | `W:21_tab_global.js:35` | → 2.5 | 2.5 | OK | |
| 249 | Behaviour › Displacement (locked) | `W:21_tab_global.js:35` | → 2.5 | 2.5 | OK | |
| 250 | Behaviour › Select, Filter & Search (locked) | `W:21_tab_global.js:35` | → 2.6 | 2.6 | OK | |
| 251 | Wayfinding helpers (planned): edge arrows, numbers, seen / unseen, favourites, suggested next | `W:21_tab_global.js:36` | Splits five ways: arrows → 1.3 Pointing; numbers and seen marks → 2.4; favourites → P; suggested next → 6.1 or Guide | inventory: all to 1.3 Pointing | AMBIGUOUS | F30 |
| 252 | 6 · Test › Reduce motion (a Lab stand-in) | `W:21_tab_global.js:40` | T2 fires first ("the visitor chooses Reduce Motion") → P. The Lab-tool step comes too late | 2.7 | CONFLICT | F1 |
| 253 | Test › notes on the Style and Precision screens | `W:21_tab_global.js:41` | T3 → 2.7 | 2.7 | OK | |
| 254 | config.json (live preview): region styles, wall life, **app profiles and the app's On tap**, levels | `W:21_tab_global.js:42`; `W:29_json.js:15` | §1.6: "Each tab's json box shows only what that tab stores." This one mixes App (1.1, 1.3) and Places (Wall Life) data | inventory: 2.7 | MISPLACED | F20 |

### A.4 · Specific Marker tab (W `specificTab`, `W:23_tab_specific.js:1-36`) → Places

| # | Item | file:line | Tree → node | Index places it | Status | Fix |
|---|---|---|---|---|---|---|
| 255 | POI header (name, ⌖ Select in Scene) | `W:23_tab_specific.js:5-10` | the Places tree | 3.3 | OK | |
| 256 | 1 · Identity › Category | `W:23_tab_specific.js:17` | → 3.3.1 | 3.3.1 | OK | |
| 257 | Identity › Hierarchy Level | `W:23_tab_specific.js:18` | → 3.3.1 | 3.3.1 | OK | |
| 258 | Identity › Keywords & summary (existing) | `W:23_tab_specific.js:19` | T4 → content field → 3.3.1 | 3.3.1 | OK | |
| 259 | 2 · Position › Position (m) + drag handle | `W:23_tab_specific.js:20` | T9 → 3.3.2 | 3.3.2 | OK | |
| 260 | Position › Lat / lon (derived, planned) | `W:23_tab_specific.js:20` | T9 → 3.3.2 | 3.3.2 | OK | |
| 261 | 3 · Presentation (section) | `W:23_tab_specific.js:21` | splits across 3.3.2, 3.3.3, 3.3.5 | split | OK | |
| 262 | At rest › Layers (point / region / both, overriding the level) | `W:23_tab_specific.js:23` | T10 → the POI → 3.3.3 | 3.3.3 does not list it | OK | F23 |
| 263 | At rest › Region style pick | `W:23_tab_specific.js:24` | → 3.3.3 | 3.3.3 | OK | |
| 264 | At rest › Point style pick | `W:23_tab_specific.js:25` | → 3.3.3 | 3.3.3 | OK | |
| 265 | At rest › Content: Ready / Coming soon | `W:23_tab_specific.js:26` | → 3.3.1 | 3.3.1 | OK | |
| 266 | At rest › **Status** (the wall's outline level: intact … unknown) | `W:23_tab_specific.js:27` | T10 → the POI. It is a **fact about the place** (its condition), not a look pick | 3.3.1 lists "status"; **3.3.3 lists `status_level_key`** | CONFLICT | F12 |
| 267 | Shapes table: name, type, knots, ✎ edit, delete | `W:23_tab_specific.js:63-75` | T9 → 3.3.2 | 3.3.2 | OK | |
| 268 | Shapes table › per-shape **Style** pick | `W:23_tab_specific.js:69` | a shape's look pick: 3.3.2 (owns shapes) or 3.3.3 (owns looks)? | 3.3.2 / 3.3.3 | AMBIGUOUS | F23 |
| 269 | Shapes › + Polygon, + Path, + Points, + Rectangle | `W:23_tab_specific.js:76-77` | T9 → 3.3.2 | 3.3.2 | OK | |
| 270 | Shapes › Capture from Scene, Apply to Scene (Unity) | `W:23_tab_specific.js:78` | → 3.3.2 | 3.3.2 | OK | |
| 271 | Shape › Uses style, Size (read only) | `W:23_tab_specific.js:85-86` | → 3.3.2 | 3.3.2 | OK | |
| 272 | Shape › **Media** pick + "Load an image or video…" | `W:23_tab_specific.js:87-90`; `W:01_data.js:159-165` | The file → 3.3.4 (T8). The pick: a declared content swap of the region look (D17, 3.3.2 / 3.3.3) or a Media here on the wall (3.3.5)? | not mapped | AMBIGUOUS | F5 |
| 273 | Shape › Default corner | `W:23_tab_specific.js:91` | → 3.3.2 | 3.3.2 | OK | |
| 274 | Knot › Position, Corner, Radius, Remove knot | `W:23_tab_specific.js:92-96` | T9 → 3.3.2 | 3.3.2 | OK | |
| 275 | On tap › On-tap style pick | `W:23_tab_specific.js:121` | → 3.3.3 | 3.3.3 | OK | |
| 276 | On tap › Override: **Distance to the marker** | `W:23_tab_specific.js:123` | T10 → the POI → 3.3.3. **The tree accepts it**, but §1.4, D17 and DC21 say no (it becomes a pick) | 3.3.3 "picks only" | CONFLICT | F4 |
| 277 | On tap › Override: **Tag component** | `W:23_tab_specific.js:125` | same as 276 | 3.3.3 | CONFLICT | F4 |
| 278 | On tap › Override: **Action component** | `W:23_tab_specific.js:126` | same as 276 | 3.3.3 | CONFLICT | F4 |
| 279 | On tap › Override: **Focus** | `W:23_tab_specific.js:127` | same as 276 | 3.3.3 | CONFLICT | F4 |
| 280 | On tap › Buttons (show / hide per POI) | `W:23_tab_specific.js:128-133` | → 3.3.6 (D10 By hand) | 3.3.6 | OK | |
| 281 | Alive › Export wall canvas, Import wall art (Unity) | `W:22_wall_life_rows.js:81` | T8 they make media files → 3.3.4 Media | inventory: 3.3.5 | MISPLACED | F24 |
| 282 | Alive › Wall Life rows table | `W:22_wall_life_rows.js:82` | the component (3.3.4) + the use (3.3.5) | 3.3.5 | AMBIGUOUS | F24 |
| 283 | Alive › Add a row (K1-K5) | `W:22_wall_life_rows.js:83` | same as 282 | 3.3.5 | AMBIGUOUS | F24 |
| 284 | Row › Anchor shape (+ "needs a shape" notice) | `W:22_wall_life_rows.js:51, 53` | the use's placement → 3.3.5 | 3.3.5 | OK | |
| 285 | Row › Trigger, Every, Delay | `W:22_wall_life_rows.js:55-57` | the cue → 3.3.5 | 3.3.5 | OK | |
| 286 | Row › Reduce motion (per row) | `W:22_wall_life_rows.js:58` | as 238 | 3.3.5 | MISPLACED | F25 |
| 287 | K1 Repaint › Look (night relight / cartoon / then) | `W:22_wall_life_rows.js:39`; values `W:08_wall_life.js:57` | the use picks a look → 3.3.5; the look's values → 5.2 | 3.3.5 + 5.2 | OK | |
| 288 | K1 Repaint › Reveal, Reveal time, Edge feather, Strength | `W:22_wall_life_rows.js:39` | look values (5.2), configuration (3.3.4), or for Strength the use's intensity (3.3.5)? | 3.3.5 | AMBIGUOUS | F6 |
| 289 | K2 Flat animation › Subject, Cloth colour, Wave, Speed, Cover patch | `W:22_wall_life_rows.js:40` | same split question as 288 | 3.3.5 | AMBIGUOUS | F6 |
| 290 | K3 Hinged 3D piece › Open angle, Duration, Interior box, Close on unfocus | `W:22_wall_life_rows.js:41` | same as 288 | 3.3.5 | AMBIGUOUS | F6 |
| 291 | K4 Agent on a path › Sprite, Size, Speed | `W:22_wall_life_rows.js:42` | same as 288 | 3.3.5 | AMBIGUOUS | F6 |
| 292 | K5 Ambient particles (per POI) › Sprite, Count, Speed | `W:22_wall_life_rows.js:43` | same as 288 | 3.3.5 | AMBIGUOUS | F6 |
| 293 | Row › Prefab path + Edit prefab | `W:22_wall_life_rows.js:36, 60-61` | T8 file → 3.3.4 | 3.3.5 | MISPLACED | F24 |
| 294 | Row › ▶ Trigger now | `W:22_wall_life_rows.js:61` | T3 → Places' Preview & Test (none) | no node | MISSING | F7 |
| 295 | 4 · Content for actions (section) | `W:23_tab_specific.js:31` | splits to 3.3.4, 3.3.6, 3.3.8 | split | OK | |
| 296 | 3D model › Model file | `W:23_tab_specific.js:46` | T8 → 3.3.4 | 3.3.4 | OK | |
| 297 | 3D model › Visitor may rotate / zoom / move | `W:23_tab_specific.js:47` | configuration (D9, 3.3.4) or "shown controls" of a media look (5.2)? | 3.3.4 (inventory) | AMBIGUOUS | F6 |
| 298 | 3D model › Moments table (button label, plays) + Add moment | `W:23_tab_specific.js:48-50` | T8 configuration → 3.3.4 (D9: "Animations") | 3.3.4 (⚡ DC16) | OK | |
| 299 | 360 visit (planned) › 360 file | `W:23_tab_specific.js:51` | T8 → 3.3.4 | 3.3.4 | OK | |
| 300 | Today on the map (planned) › lat / lon, street-view link | `W:23_tab_specific.js:52` | → 3.3.4 (lat / lon from 3.3.2) | 3.3.4. ⚡ The name clashes with the wall layer "Today's map" (example 13) | OK | F8 |
| 301 | Then & now (planned) › photo, 4 corner points on the wall | `W:23_tab_specific.js:53` | T8 → 3.3.4 (one Compare component, call 14) | 3.3.4 | OK | |
| 302 | Quiz (planned) › questions, answers, difficulty | `W:23_tab_specific.js:54` | → 3.3.8 Questions | 3.3.8 | OK | |
| 303 | 5 · Card (locked) | `W:23_tab_specific.js:32` | → 3.3.7 | 3.3.7 | OK | |
| 304 | config.json (selected POI) | `W:23_tab_specific.js:34`; `W:29_json.js:16-20` | Places' own json | §1.6 | OK | |
| 305 | A POI's media: hero, today, pano, night (no row) | `W:01_data.js` (the POI records) | T8 → 3.3.4 | 3.3.4 | OK | |
| 306 | A POI's **story in layers per Time** (quick ⊂ classic ⊂ deep) plus a children's version (no row) | `W:01_data.js:167-176`; `W:34_profiles.js:147-151` | T4 content → 3.3.7 Card, but per **time**: 3.3.9 covers audiences only, and no node says "per time" | not addressed | MISSING | F19 |
| 307 | The wall's media list (sample files; "Load an image or video…" adds here) (no row) | `W:01_data.js:159-165` | T8 → each file's home Media (3.1 / 3.3.4) | 3.1 / 3.3.4 | OK | |

### A.5 · Experiences tab (`W:26_tab_experiences.js:1-20`) and Decisions tab (`W:27_tab_decisions.js`)

| # | Item | file:line | Tree → node | Index places it | Status | Fix |
|---|---|---|---|---|---|---|
| 308 | Tours & routes: name, theme, stops, minutes. The theme also serves as a topic lens | `W:26_tab_experiences.js:5-8` | T10 one route → 6.1 | 6.1 (⚡ DC13; the theme vs 4.7 topics, C17) | OK | |
| 309 | Moments on the wall: name, plays | `W:26_tab_experiences.js:9-11` | → 6.3 | 6.3 | OK | |
| 310 | Games: name, type, rule (Put it back, Quiz rally) | `W:26_tab_experiences.js:12-15` | → 6.2 | 6.2 | OK | |
| 311 | Wall layers (planned): layer type, asset, geo-reference, **time slider** | `W:26_tab_experiences.js:16` | A toggle → On the wall, cue Button (3.1); the asset → 3.1 Media; a time slider → a Moment (6.3, D11) or a kind's control (code)? | inventory: 3.1 On the wall + 1.3 Explore | AMBIGUOUS | F31 |
| 312 | Capture & share (planned): tools on / off, credit / watermark, share targets | `W:26_tab_experiences.js:17` | → 1.3 Capture and share | 1.3 (planned) | OK | |
| 313 | Decisions › the settled list | `W:27_tab_decisions.js:2-21, 27-34` | T3 Lab | dropped (call 14) | OK | |
| 314 | Decisions › open cards, Accept the recommendations, Copy answers | `W:27_tab_decisions.js:22-55` | T3 Lab | dropped (call 14) | OK | |

---

## B · Every non-OK item, with its fix

**Structural fixes to the decision tree.** These come first because they remove most of the AMBIGUOUS and CONFLICT items.

| Fix | Problem (items) | Concrete change |
|---|---|---|
| **F1** | Step 2 runs before step 3, so the Lab stand-ins of a visitor choice go to "the visitor (P)": Test › Reduce motion, profile bar › Text (#9, #252; also #5-8) | **Swap steps 2 and 3**, and add to step 3: "A Lab stand-in for a visitor choice (the profile bar, Test › Reduce motion) is a Lab tool." |
| **F2** | Step 2 sends every "offered or not" row to Settings and You, and catches the audience and time definitions themselves (#23, #84-89) | Reword step 2: "**Is it the visitor's own pick, stored in `P`?** → the visitor. Its *offered or not* row lives **on the screen that asks it** (App › Screens › Onboarding or Settings and You). Its default lives at its home. **The options the visitor picks from, and what each option changes, → App › Profiles.**" |
| **F3** | Step 4 ("Is it a word?") has no tie-breaker between "its UI element's Aa" and "its content field". It catches author-only words (Editor help, style and shape names), and it says nothing about words that change by audience (#18, #29, #82, #119; also #147) | Step 4 becomes: "**Is it a word the visitor sees?** (Editor labels and help are not: one language, app-agnostic.) A word that **names a definition** (a category, an audience, a time, a look) is that definition's content field. A word **on a UI element** is that element's Aa. A word that **varies by audience** stays on its element's Aa with one column per audience, and App › Profiles lists it (V8)." Add "audience words" to V8. |
| **F4** | The tree has no step for "an instance changes a value of what it uses". Step 10 therefore lands W's per-POI On-tap overrides in 3.3.3 as valid (#276-279), against §1.4, D17 and DC21 | Add **step 6b**: "**Is it an instance changing a value of a definition it uses?** → allowed at the instance only if the definition **declares** that property (D17). Otherwise use 'Save as a new look…' at the definition's home." |
| **F5** | Step 6 lets two domains claim a look that contains another domain's part: the region fill's Media options (#211-213), the per-shape media pick (#272) | Add to step 6: "**The look belongs to the system that draws the whole thing.** A nested medium is referenced: the region look declares 'media: fit, opacity, plays', and the shape sets the file as a declared content property (D17)." Add to 2.4's owns column: "the region fill's media options". Add to 5.2's never-owns: "media drawn inside a marker". |
| **F6** | The line between a component's **configuration** (D9, its home) and a **media look** (5.2) is not drawn. Hit: the 3D model's "Visitor may rotate / zoom / move" (#297) and every Wall Life kind's settings (#239, #288-292) | New glossary row and a sentence in §1.2: "**Configuration** is what is specific to this content (which file, its clips, hotspots, subject, sprite, the colour of *this* cloth). **The look** is how a kind presents and which controls it allows (fit, speed, reveal style, rotate allowed). **The use** holds pick, intensity, placement and cue only. A per-component switch of a control is a declared property of the look." |
| **F7** | Step 3 sends Lab tools to "the owning tab's Preview & Test", but App and Places have none (#30, #39, #75, #148, #158, #242, #244, #294) | Add **1.0 App › Preview & Test (LAB ONLY)**: the kit page background, "Preview" buttons, Sticker earned. Add **3.0 Places › Preview & Test (LAB ONLY)**: Trigger now, Show regions. Then state in §8.5: "a row's own demo (▸) stays on its row; only standalone Lab controls go to Preview & Test." |
| **F8** | Glossary collisions seen in W (#20, #236, #300; also C6, C11) | Add to §2.3:<br>• "**Move up**" only for homes; list reorder is "**Move earlier / later**".<br>• **Look** (named look of one kind) vs **Premium / Playful**: name the latter "**Theme**" (and "theme's tokens") everywhere, including the profile bar.<br>• W's "**Trigger**" → retired; "**Cue**".<br>• "**Status**" → "**Condition**" for the outline levels (intact … unknown); "**Readiness**" for Ready / Coming soon.<br>• "**Today on the map**" (a POI's map and directions) vs "**Today's map**" (a wall layer).<br>• "**Tag**" at rest (the level's T layer) vs the On-tap tag.<br>• "**Focus**" (a tap's emphasis) vs "Focus on what I edit" (B). |
| **F33** | §1.5 says "Duplicate exists only for blocks and templates", yet W and B duplicate looks (#20) | Reword §1.5: "Never **copy a thing to give it a second home**. Duplicating a look to make a **new named look** is allowed (it is 'Save as a new look…')." |

**Fixes to nodes and owns / never-owns columns:**

| Fix | Items | Concrete change |
|---|---|---|
| **F9** | #147 Coming soon texts | Move **Coming soon** to **4.6 Card Controls › Loading and states** (a card state, call 14), with its Aa per audience. 1.3 On tap keeps only "what a tap on a not-ready POI opens". Fix 1.3's owns column and the §5.2 inventory row "App › 5 › Coming soon". |
| **F10** | #109, #183-187 wall labels | One home for marker labels. **2.3 Labels, Text & Fonts** owns label behaviour and typography: shown always / on tap / off, chip or halo, size, face, position. A point look *picks* a label look. **1.2** owns the `labels` colour role. 1.3 Main AR keeps only "names on the wall offered". Add "label colours (→ 1.2)" to 2.3's never-owns and "label looks (→ 2.3)" to 2.4's. |
| **F11** | #92, #95, #97 search and filter | Apply §1.4. **1.2** defines the Search box and Filter button components (options, Aa). **1.3 Main AR** places them (position, shape, voice, gear, category filter placement). **2.6** owns only search behaviour (fields, results, synonyms link, selection). Remove "the Search box and Filters button components with their Aa" from 2.6. |
| **F12** | #266 Status | "Condition" (outline level) lives in **3.3.1 Identity**: it is a fact about the place. 3.3.3 only *shows* it. Remove `status_level_key` from 3.3.3's data column. |
| **F13** | #166 alignment error | The measured error is the wall's data: **3.1 the wall › Georeference / tracking**. **2.7** shows it read only and holds the Lab's simulated error. Fix the 2.7 owns column and the inventory row "Global › 1 Wall". |
| **F14** | #132 Tag colours | Tag colours are the theme's `tags` role → **1.2**. 1.3's tag looks reference it. Fix the inventory row "App › 5 › Tag components". |
| **F15** | #38, #40 interests | Add **Interests** to 1.1 (the emphasis, and which categories are offered). The list is **2.1 Categories**, with an optional "as an interest" label column. Drop W's separate INTEREST table. |
| **F16** | #45 the theme's "Markers" row | A theme may not pick another domain's look. Move "Markers by look" to **1.1** (an audience's named picks, V8), or declare a "theme's default marker look" in 2.4. Decision needed: **new D18**. |
| **F17** | #73, #144 sheets | **1.2** defines the sheet (its stops, grabber). **4.1 Card › Sheet** sets the card's declared "opens at". **1.3 On tap**'s "screen card" is a pick of that declared property, not a third definition. Add these to the never-owns columns. |
| **F18** | #70 nav destinations | **1.3** gets a "Navigation" entry: which destinations the app has. This is information architecture and sits beside the Main AR action bar, which is also navigation. 1.2 Navigation keeps only the bar's look. |
| **F19** | #306 per-time story layers | Rename 3.3.9 **"Audiences and times"**: what each audience and each time reads on this place (Quick ⊂ Classic ⊂ Deep, the children's version). |
| **F20** | #254 config.json box | Split W's global json: region styles and levels → Global Scene; wall life → Places; profiles and On tap → App (§1.6). |
| **F21** | #1-3 Editor header | Add to "Outside the tabs": the open wall and its config file, Load, Save. |
| **F22** | #5-8 profile bar | Describe the profile bar as two things: the visitor stand-in (preview), and **the editing scope**. Its Theme / Mode / Audience / Time pick *which variant* the rows of 1.1 and 1.2 edit, with the "from Premium · ↺" marking (§1.4 "based on"). |
| **F23** | #230, #262, #268 | 2.2's owns: add "reveal delay". 3.3.3's owns: add "layers (point / region / both) over its level's, a declared property" and "a shape's look pick (per shape)". 3.3.2 then owns geometry only. |
| **F24** | #231, #232, #241, #281-283, #293 Wall Life | Split each Wall Life row. The **kind** is code. The **prefab, painted art and content settings** are a media component (wall effect) at the place's **Media** (3.1 / 3.3.4). Its **look** is in 5.2. The **use** (anchor, cue, delay, intensity) is in **On the wall**. Fix the inventory rows "Global › 4 Wall Life" and "Specific › 3 › Alive". |
| **F25** | #238, #243, #286 reduce motion | Remove the per-row Reduce motion choice: the look or kind declares Calm / Reduced / still (call 18). The wall-level "still or hidden" default becomes the look's Reduced form (5.2). The visitor's choice is P. |
| **F26** | #245 ambient sound | The clip is in Media (its home). The use (volume = intensity, cue) is in On the wall. Add to 1.4's never-owns: "sounds played on the wall (→ Places › On the wall)". |
| **F27** | #29, #107 coach mark | Pick one home. Recommended: **7.4 The mascot speaks up** (a first tip), as B's Wall hint already maps there. 1.3 Main AR › Help keeps the tracking hint only. The per-audience coach line becomes that item's words. Fix 1.3's owns column. |
| **F28** | #160 tile album | The album is a collection game: **6.2 Games** (its sets of finds, per wall area). Its face on the card is the Collect block (4.3, call 16), and its per-place find words stay in 3.3.8. State this in 6.2's owns column. |
| **F29** | #80 per-theme experience icons | Each experience has an icon field in 6.x, with a per-theme variant as a declared property. 1.2 owns only the icon set. |
| **F30** | #251 wayfinding | Split it in the inventory: edge arrows → 1.3 Pointing; numbers and seen marks → 2.4 (marker looks); favourites → P and 1.3 You; suggested next → 6.1 / Guide. |
| **F31** | #311 wall layers | Tighten D11: "a **continuous control** (a time slider) is a control of the kind (code) shown by its look. A **named order** of Media here is a Moment." A layer is then a Media here with the cue Button on the wall. |
| **F32** | #10, #171 | Fix §5.2's tab line to "App · Global Scene · Specific Marker · [Detail Card] · Experiences · [Guide] · Decisions (`shell_body.html:48-54`)". Add a W row for Text & Fonts (`W:21_tab_global.js:14`) and add W to 2.3's "From". |
| **F34** | #91, #104 Azu on screens | Add to 7.1's owns: "the mascot's portrait and moments on any screen". Add to 1.3's owns: "where the mascot's button sits". Add a tie-breaker to step 10: "a screen element that shows the mascot: placement → App; what the mascot looks like and says → Guide." |
| **F35** | #240 K6 Screen guest (Mascot peek) | Settle DC23: when the guest **is the mascot**, it is one of the mascot's moments (7.1). Other screen guests are a placement "screen edge" of On the wall. |
| **F36** | #224 Model styles | The model's look on the wall → **5.2** (a media look). The level's **M layer** (2.2) picks it. State both in 2.2 and 5.2. |
| **F37** | #223 Tag styles at rest | Decision needed (**new D19**): is the at-rest Tag (the level's T layer, "label inside Tag", W decision 18) a marker look (2.3 / 2.4), or the same look as On tap's tag components (1.3)? Recommended: one Tag look family in 2.3, which On tap's tag components reference. |
| **F38** | #66 messages | 1.2's component list: add "messages (toasts, banners), badges, loading and progress", matching call 17's `ToastView`, `BadgeView` and `ProgressView`. |

---

## C · Sibling boundaries that overlap (W's evidence)

| # | Siblings | Evidence in W | Suggested line |
|---|---|---|---|
| C1 | 1.2 Design system ↔ 1.3 On tap looks | Tag colours sit in On tap (`W:24_tab_app.js:438`). A button-look override sits in Base elements (`:415-420`). Main AR says "light or dark and the glass come from On tap › Base elements" (`W:31_main.js:126`, stale) | F14; tokens and component definitions are only in 1.2 |
| C2 | 1.2 ↔ 1.3 Main AR ↔ 2.3 Labels | Wall label colours (`W:31_main.js:141`); label typography inside point styles (`W:33_markers.js:251-253`) | F10 |
| C3 | 1.2 Controls ↔ 1.3 Main AR ↔ 2.6 Search | The search box appears in three places (`W:32_design.js:170`, `W:31_main.js:128-131`, locked 2.6) | F11 |
| C4 | 1.2 Navigation ↔ 1.3 Main AR action bar | Two navigation sets: nav bar destinations (`W:32_design.js:341`) and action-bar buttons (`W:31_main.js:19, 147-163`) | F18 |
| C5 | 1.2 Sheets ↔ 1.3 On tap "screen card" ↔ 4.1 Card › Sheet | `W:32_design.js:346`; `W:24_tab_app.js:393`; plus B's s1 Sheet | F17 |
| C6 | 2.4 marker looks' **Focus** ↔ 1.3 On-tap **Focus** | Region focus has brighten, redraw, lock-on, spotlight, appear (`W:21_tab_global.js:144`). On-tap focus has ring, pulse, spotlight (`W:30_tap.js:3`). The point marker "lifts" on focus (`W:33_markers.js:108`). Two systems decide what a tap does to the marker | Decision needed: the marker look owns **how the marker itself reacts**; the On-tap look owns **what appears around it** (ring, spotlight on the rest of the wall). Write it in both never-owns columns |
| C7 | 2.3 ↔ 2.4 | Label rows live inside the point style | F10 |
| C8 | 2.4 ↔ 5.2 | The region fill's media options; Model styles; the levels' M layer | F5, F36 |
| C9 | 3.x Media (configuration, D9) ↔ 5.2 Media looks | Visitor may rotate / zoom / move (`W:23_tab_specific.js:47`); Wall Life kind settings | F6 |
| C10 | 3.x Media ↔ 3.x On the wall | Wall Life rows carry the prefab, the configuration and the use together | F24 |
| C11 | 1.3 On tap ↔ 4.6 Loading and states | Coming soon (`W:24_tab_app.js:485, 505-514`) vs call 14 ("a card state") | F9 |
| C12 | 1.3 Help ↔ 7.4 ↔ 1.1 | The coach mark is on the main screen, Azu says it, and its line is per audience (`W:31_main.js:138`, `W:34_profiles.js:329`) | F27 |
| C13 | 1.1 Profiles ↔ 1.2 Design system | "Density" is a theme token in W (`W:32_design.js:319`) and an audience pick in 1.1. W's look also picks markers (`:306`) | 1.1 picks a theme; tokens are only in 1.2; F16 |
| C14 | 1.1 Time ↔ 1.3 Pointing | Two caps on the pointers: "Pointers at most" (`W:34_profiles.js:338`) and "How many" (`W:24_tab_app.js:525`). The smaller wins | OK as V8, but say "1.1 only caps; 1.3 owns the pointers" |
| C15 | 1.5 Policy ↔ 3.1 the wall ↔ 5.2 | The Wall Life wall-level reduce state (`W:22_wall_life_rows.js:72`); "No attention budget" (`:74`, superseded by call 18) | F25 |
| C16 | 2.7 Test ↔ 3.1 the wall | The alignment error | F13 |
| C17 | 6.1 a route's theme ↔ 4.7 See it as topics ↔ 2.6 filters | "themes double as topic lenses for filters" (`W:26_tab_experiences.js:8`) | A route *picks* topics from 4.7; it does not define new ones |
| C18 | 3.3.1 ↔ 3.3.3 | Status | F12 |
| C19 | 6.3 Moments ↔ 3.1 On the wall | Wall layers with a time slider (`W:26_tab_experiences.js:16`) | F31 |
| C20 | 1.3 ↔ 7.1 / 7.2 | Azu's button in the action bar (`W:31_main.js:160`); call 11 puts his portrait there | F34 |
| C21 | 7.x Guide ↔ Wall Life (3.1) | The "Mascot peek" row (`W:01_data.js:115`) | F35 |
| C22 | 6.2 Games ↔ 7.3 ↔ 4.3 Collect block | The Playful album (`W:36_kids_flows.js:5-11`) | F28 |

**Other observations (not counted):**
- **Dead reference in W.** W's help text and its settled decision 10-12 name a "Global Scene › Interaction" group (`W:20_editor_kit.js:15`, `W:27_tab_decisions.js:12`) that W never builds. Nothing to map.
- **Point styles cited by heading only.** The index's 2.4 "From" cites `W:21_tab_global.js:17-23` for W's point styles. That line only calls the fold; the rows are at `W:33_markers.js:220-263`. This is version 0's heading-only mapping.

---

## D · Counts

| Status | Items |
|---|---|
| OK | 226 |
| MISSING | 13 |
| AMBIGUOUS | 48 |
| MISPLACED | 6 |
| CONFLICT | 21 |
| **Total** | **314** |

- **The tree misses:** most non-OK items come from five tree gaps: the order of steps 2 and 3 (F1), step 2's wording (F2), step 4's tie-breaker (F3), no step for overrides (F4), and no line between configuration and look (F6).
- **The node tables miss:** App and Places have no Preview & Test (F7), and Wall Life is mapped whole instead of split (F24).
