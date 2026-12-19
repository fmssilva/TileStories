# U-CL-KIT-U5 · plan sheet · App tab Editor by level
Size M · Stage plan · Base dc4ff61 (HEAD d7c90ff, no `Assets/` change since) · Unity MCP answers; today's tree printed through `PoiEditorWindowHost` (dark skin, heavy lock held and released).
Look reference: `kit_types.html` §5 «No Editor» (tree + old → new table, K8 · AT-270), §4 (K7 · AT-269 Cores globais), §9.4 U5. Rows: skill `editor-rows`.

## 0. Today | target
| Unity today (16 nodes, 243 top-level rows) | Target (§5, AT-270: 10 nodes) |
|---|---|
| ![](today_tree.jpg) | 1.2 Styles<br>1.2.1 **Base** (styles, accent, roundness, density, voice, fonts, type, icons, shapes, **Global colours**: groups, accent, CTA gold, status) <br>1.2.2 **Level 1 · Surfaces**<br>1.2.3 **Level 2 · Lines and light**<br>1.2.4 **Level 3 · Elements**<br>1.2.5 **Level 4 · Components** (bars and rows + messages and Guide)<br>1.2.6 **Level 5 · Pages and templates**<br>1.2.7 Effects and motion · 1.2.8 In the world · 1.2.9 Media kit · 1.2.10 Lab tools |

Seen on the print: numbers out of order (1.2.13-1.2.16 between 1.2.2 and 1.2.3); two nodes named «Elements» (1.2.14, 1.2.3); 1.2.8 and 1.2.6 greyed «planned»; 1.2.1 opens on 4 «planned» rows (Style essentials, Tilt, The seven roles, Glass material); the five group colours are read-only in 1.2.14.
`render_index.py --check` today: exit 1, counts 106/976/873 vs tree 111/1088/985 (fixed by regenerating `counts` in step 1).

## 1. Old → new numbers (node ids stay; titles in English per `editor-rows` §4)
| Old | id | New | New title | How |
|---|---|---|---|---|
| 1.2.1 Tokens | `looks` | **1.2.1** | Base | rename; absorbs 1.2.3 |
| 1.2.3 Elements | `primitives` | — | — | node retired, `moved` → `looks` |
| 1.2.2 Surfaces | `surfaces` | **1.2.2** | Level 1 · Surfaces | rename; absorbs 1.2.7 + 1.2.10 surfaces |
| 1.2.13 Lines and light | `lines` | **1.2.3** | Level 2 · Lines and light | renumber |
| 1.2.14 Elements | `elements` | **1.2.4** | Level 3 · Elements | renumber |
| 1.2.4 Components | `ui-components` | **1.2.5** | Level 4 · Components | renumber; absorbs 1.2.15 + 1.2.16 |
| 1.2.15 Bars and rows | `bars-rows` | — | (group «Bars and rows» in 1.2.5) | node retired, `moved` → `ui-components` |
| 1.2.16 Messages and Guide | `messages-guide` | — | (group «Messages and Guide» in 1.2.5) | node retired, `moved` → `ui-components` |
| 1.2.8 Page templates | `templates` | **1.2.6** | Level 5 · Pages and templates | renumber |
| 1.2.5 Effects | `motion` | **1.2.7** | Effects and motion | renumber; absorbs 1.2.9 |
| 1.2.9 Effect defaults | `effect-defaults` | — | — | node retired, `moved` → `motion` |
| 1.2.7 Panels | `panels` | — | — | node retired, `moved` → `surfaces` |
| 1.2.10 Materials | `materials` | — | — | node retired, rows split (below), `moved` → `surfaces` |
| 1.2.11 In the world | `in-the-world` | **1.2.8** | In the world | renumber |
| 1.2.12 Media kit | `media-kit` | **1.2.9** | Media kit | renumber |
| 1.2.6 Lab tools | `lab-tools` | **1.2.10** | Lab tools | renumber |

`retiredNumbers` += 1.2.11, 1.2.12, 1.2.13, 1.2.14, 1.2.15, 1.2.16 (the vacated ones). Every old → new pair goes to `moved` (old number, new number, `fromId` for the retired node ids). See Q1: 1.2.1-1.2.10 are reused, and `render_index.py` (l. 614) refuses a retired number used again.

## 2. Where each row moves (rows keep their ids; `kind`/drawer named)
**1.2.1 Base** · stays: Styles, Style essentials, Tilt, Roundness, Density, World depth, Type voice, Shape motif, Button colours, Line style, Tokens (DEV) · from 1.2.3: Fonts, Text steps, Type roles, UI icons (+ Animated, To the screen/On the wall), Shapes, Playful frames, Playful's doodles (later) · from 1.2.4: Type roles › Highlight (live, index cell) · new: **Global colours** (§3) · new row «Demo screen» (opens level 4: the nav bar shows the group colours).
Out of 1.2.1: Accent, Gold ink → Global colours · Glass opacity, Sheet/Stacked/Media/Stage glass → 1.2.2 · Tab glass (derived, passive) → retired, `to` Sheet glass · Glass material (planned) → retired, `to` 1.2.2 · The seven roles (planned; `--ts-role-*` leaves in U6) → retired, `to` Global colours › Groups · Bright light, Shadows → 1.2.2 · Control edges → 1.2.3 · Formats · the tablet layout → 1.2.6.

**1.2.2 Level 1 · Surfaces** · its 12 rows + Bright light (field; the «sun» wall) + Shadows (knob; depth) + foldout «Old panels (until U6)»: Glass opacity, Sheet glass, Stacked sheet glass, Media glass, Stage glass, Panel glass (all live; deleted with TsPanel in U6) + from 1.2.10: Volume, Cloud, Cloud from, Cloud to, Cloud drift (index cells, live).
Retired, `to` 1.2.2: 1.2.7 Panels list, Each panel's picks (planned), Panel · States (passive) · 1.2.10 Materials (view), Surfaces (passive), + New material (planned action). Panel · Top row inset (passive) → retired, `to` 1.2.5 sheet.

**1.2.3 Level 2 · Lines and light** · its 11 rows + Control edges (knob) + from 1.2.10: Balloon › Outline, Line normal, Line bold (index cells, live; the balloon wears the base lines).

**1.2.4 Level 3 · Elements** · its 46 rows less the 5 group colours (→ 1.2.1). Retired with `to` their element row: Buttons › Selected › Form → Disc, chosen · Chevron → Chevron, accent line · Point marker → Timeline point · Text field › Lines, Field button → Field rows · Segmented › Size → Segmented rows. Avatar button (passive: ring and ripple timing) → 1.2.7.

**1.2.5 Level 4 · Components** · group «Bars and rows» (27, from 1.2.15) + group «Messages and Guide» (17, from 1.2.16) + live rows from 1.2.4: Toast and banner › App-state notices, Sub-row › Well, Sub-row › Period keys, Navigation bar · Deformation / Highlight / Highlight look (fields; step 1 checks each against the U4A rows Subrow well / Navigation highlight rise, size: the same value → retired `to` the U4A row, else kept) + from 1.2.10: Balloon › Volume, Tape on the card, Category dot, Sign post (beside Balloon body/tape; Tape duplicates `messages-guide.balloon-tape` → retired `to` it if the same token) + Aurora, Live light (fields) beside Guide panel body.
Passive rows made live (Q3): Top bar, Search bar → picks `--ts-cmp-topbar`, `--ts-cmp-search` (ComponentPicks, values from today's composition, ThemeValuesMatch unchanged). Refs kept (reference rows, `editor-rows` §2): Navigation, label gap; Card bar sections.
Out of 1.2.5: Components list items Kinds, Material, Label type, Configured, Text field list, Effects (M2.1 planned parts) → retired, `to` 1.2.5 · Navigation bar (ref), Pointer (ref) → retired (`to` Navigation body, Pin face) · Card (planned) → retired `to` Choice card · Mini player (later) → retired `to` Mini body · Timeline (passive) → retired `to` Sub-row, day line · Voice recorder, Read-along → 1.2.9 · Show frame, Demo hand → 1.2.7 · Panel bar, The path, Item bar, States › Empty, Countdown pill, Sheet › Free height, The card-only parts (ref), Map (later) → 1.2.6.

**1.2.6 Level 5 · Pages and templates** · its 3 + the page rows above + Formats + new «Demo screen» (opens `ComponentGalleryTemplates`). Its «planned» grey stays until a later round makes the templates live (Q4).
**1.2.7 Effects and motion** · its 7 + Effect per role (1.2.9) + Avatar button, Show frame, Demo hand. **1.2.8-1.2.10** unchanged rows.

Count: 16 nodes → 10; 243 top-level rows → ≈ 232 (≈ 25 retired, 11 Global colours + 4 demo/pick rows new).

## 3. Global colours (1.2.1 › group, AT-269) · owners
One home: `Theme.default.asset` per Theme × Mode cell (`SurfaceTokenImport.SetOf(asset, style, mode).colours`), written by a new drawer `Services/Editor/Design/ColourRows.cs` (colour swatch + hex field; one Undo step; regenerate the USS like `SurfaceRows.Cell`), test `GlobalColoursEditorNodeTests`.
| Row | id | Token(s) | Owner today | Shows on the demo |
|---|---|---|---|---|
| Group, About · Stories · Media · Games · Visit | `elements.group-*` (moved, drawer becomes a colour field) | `--ts-family-{about,stories,media,play,visit}` | ElementRows.DrawGroup (read-only, U3 Q5) | nav bar icons/labels, chosen disc fill (level 4) |
| Accent (which variant) | `looks.accent` (moved knob) | knob `accent` | DesignRows.DrawKnob | chosen ring, accent chevron |
| Accent colour | new `looks.colours.accent` | `--ts-accent` of the picked variant (+ `--ts-on-accent`) | theme accent variants (no row) | same |
| CTA gold | new `looks.colours.cta` | `--ts-cta-gold` (Q2) | gold today = CTA line/halo tokens | Azu ring, CTA outline, CTA glow |
| Gold ink | `looks.gold-ink` (moved, passive → colour field) | `--ts-gold-ink` | DesignRows.DrawGoldInk (read-only) | read-along word, CTA chevron |
| Status, info · warning · ok · error | new `looks.colours.status-*` | the state tones (`--ts-status-*`; names read at step 1) | none | notice state disc + state glow |
Derived family tokens (`-glass`, `-ink`, `-light`, `-text`, `-sweep`): step 1 reads whether the generator derives them; if they are static, the row rewrites them from the base by the same rule (no new look value) or Q.

## 4. Demo screen per node
Existing pattern: the «Demo screen» row (`SurfaceRows.Demo`, wall picker normal · sun · interior → `ComponentGalleryLevels` page). 1.2.2 → DemoLevel1, 1.2.3 → DemoLevel2, 1.2.4 → DemoLevel3, 1.2.5 → DemoLevel4 (+ Components/Messages pages kept), new on 1.2.1 → DemoLevel4, new on 1.2.6 → Templates page. No new gallery code. The «top line on 1.2» of §5 (demo · look · wall · level above all nodes) is not built: each node's row does it (Q5).

## 5. Code text and docs
- Code comments naming old numbers: 67 files (grep `1\.2\.(1[0-6]|[1-9])\b`); 22 inside the round's Paths (Services/Editor/Design, Services/Runtime, ComponentGallery), 45 outside (Media, Wall, Card, …). Comment-only edits by the table above (Q6).
- `_5.2_Editor_Hierarchy.md` l. 61-66 (+ l. 122-277 pointers) → the new 10 rows; `_6.1` regenerated (`render_index.py`, counts block), then `--check` exit 0.
- Help texts in the index naming old numbers (e.g. 1.2 help «tokens, elements, components, panels, page templates»; rows citing 1.2.x) rewritten.

## 6. Steps and tests
1. Index: renumber, rename, move rows, retire (with `to`), `moved` + `retiredNumbers`, counts → `render_index.py --check` green. Read the token sources named in §3 (status names, gold, derived family tokens).
2. `ColourRows.cs` (Global colours) + DrawGroup/DrawGoldInk replaced + 2 demo rows + Top bar/Search picks (if Q3 yes).
3. Comments + `_5.2`.
4. Prints: `tree.jpg` (Unity tree | §5 target), `levels.jpg` (1.2.1-1.2.6 demo, one strip each, 4 looks).
5. Tests (named only): new `EditorIndexTests` (1.2 children numbered 1.2.1..1.2.10 in order; 1.2.2-1.2.6 titles start «Level N»; no node uses a `retiredNumbers` entry and 1.2.11-1.2.16 are in it; every row of 1.2.1-1.2.5 has an owner: `[EditorRow]`, `field` or index cell; 0 rows in 1.2.2-1.2.5 that `EditorShownRule` shows planned/later/passive, refs allowed) · new `GlobalColoursEditorNodeTests` (one real click per row: type a hex, assert the theme cell, the regenerated USS, the nav bar item colour on DemoLevel4, Undo restores) · `SurfaceEditorNodeTests`, `LinesEditorNodeTests`, `ElementsEditorNodeTests`, `ComponentsEditorNodeTests` (+ one click on each moved live row they don't cover yet: Bright light, Shadows, Control edges, Volume/Cloud, Balloon lines, Aurora/Live light) · `ThemeValuesMatchTests` · `EditorRowBindingTests`, `EditorShownRuleTests` (moved ids).

## 7. Questions (recommendation taken unless told otherwise)
- **Q1** AT-270 says «old numbers to retiredNumbers», but 1.2.1-1.2.10 are reused and the index rule says a retired number is never used again (checker l. 614). Rec: retire only the vacated 1.2.11-1.2.16; record every old → new in `moved`.
- **Q2** No `--ts-cta-gold` token exists (the gold lives in the CTA line/halo/ink tokens). Rec: add `--ts-cta-gold` per look (today's value), point the CTA line, glow and chevron at it; the row edits that one token.
- **Q3** Top bar and Search bar are passive in 1.2.15. Rec: make them picks (`--ts-cmp-topbar`, `--ts-cmp-search`) so 1.2.5 holds no passive row.
- **Q4** 1.2.6 stays «planned» (no live template rows). Rec: accept; acceptance #3 covers 1.2.2-1.2.5 only.
- **Q5** §5's top line on 1.2 (demo · look · wall · level). Rec: not this round; each node's Demo screen row does it.
- **Q6** 45 files with old numbers in comments lie outside the round's Paths (Media, Wall, Card, Runtime). Rec: widen Paths for comment-only edits in `TileStories/Assets/Framework/**/*.cs`.
- **Q7** The 1.2.5 node keeps the id `ui-components` (its parts and tests); `bars-rows`/`messages-guide` become groups. Rec: yes (ids are internal; rows keep theirs).
