# Plan tracker: Lab round P3.5a · the Editor's tree (EDITOR_MIGRATION_MAP §5.1)

Brief: `__AI_worker.md` "And now". Lab: `_4.2_TileStories_Lab/lab_src`. No git writes. No FULL run; close on CORE.

## Steps
1. [x] Registry + engine: `editor/tree.js` (ED_TABS, ED_NODES, ED_PLAN, ED_SOURCES, ED_ROOTS), `editor/plan.js` (edDraw, edBody, edPart,
   node titles, data-node, planned nodes, "Not placed yet" + console warning, edDepths, edFind, edPaths, reference rows); `shell.js` draws
   the eight tab buttons from ED_TABS; the page.html buttons and the three self-running inserts gone; build.py MODULES.
2. [x] Tab id `marker` -> `places` (src + tests); ST_TABS / STW_TABS from ED_TABS; runtest8.ps1's walks name the eight tabs.
3. [x] The moves of §1 as ED_PLAN parts (App 1.1-1.6, Global 2.1-2.7, Places 3.1-3.3.10 with the places' tree, Detail Card 4.0-4.7,
   Library 5.1-5.7, Experiences 6.0-6.3, Guide 7.0-7.6, Languages & Terms 8.1-8.3); edPart for Feedback, Sound, Media, the Settings
   note, the topic list, Who's exploring, Audience in Settings, the wall's Theme, the starters; reference rows (Expand Row -> 4.1, First
   pages -> 7.4); no module writes a section number. Differences from the map: EDITOR_MIGRATION_MAP §8.
4. [x] 0 · Editor tools on every tab: Open to level, Find (every row and foldout), the card's chips, the accordion bar; the steps bar
   (Block layouts, one listener, 4-5 open Places); Follow my edits.
5. [x] The retired words (§1.9) out of the eight tabs (test10x: 0); Status -> Condition left to P6.1.
6. [x] D23: `D.app.theme` + `D.wall.theme` `{}`, one resolver `wallTheme()`; readers moved; Places › 3.1 › Theme (Overridden · Reset).
7. [x] `check_structure.js` (unplaced, sectionNumbers) at 0; `tests/test10x.js` green, MUTATE red on [plan] and [parity]; D23 by real clicks.
8. [ ] LOOK (after the self-test): the eight tabs at level 1 and full depth, phone Premium light + Playful dark; click counts.
9. [~] CORE: green but test9da and test9se (page load over 30 s: the PC on battery, every draw about 3x slower); the self-test rerun on the final build
   (the reference row's `at` fix); the edited non-core test files not rerun (mechanical: tab id and the theme's setup lines).
11. [x] Plan call 22: the 7 awaiting tokens approved in core/theme.js (light and dark), test10g updated and green.
10. [ ] Docs: PROTOTYPE_STRUCTURE [x], STATE_MAP [x], EDITOR_INDEX [x], EDITOR_MIGRATION_MAP §8 [x], README (core set, the walks) [x].
