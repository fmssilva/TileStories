## `And now: Lab round L2d -- Editor index · made true before F0b: schema, the do-now moves, keys, M2's rows, save slices + Forget`
GATE: Lab. Branch: `unity/m2-services` (Lab paths + `EditorIndex.json`: you are its only writer). Starts after L2c is committed (one builder in `src/`); ends before Unity F0b starts.
- Unity reads `EditorIndex.json` live from disk. Write each structural step (2, 3, 7) in one pass under the heavy lock `%TEMP%/ts_heavy.lock` (no Unity run in progress), `render_index.py --check` green before you release it. Unity-side fixes are never yours: list them (step 0).
Goal: the index says what is true and what F0b can read: every node has a scope, every row a family, the target tree's "do now" moves are in (one commit, one sweep), the known wrong keys are right, M2's 84 rows carry their fields, and the visitor's state is a named list of save slices that one Forget clears. Unity F0b, M2a and M2c then start with nothing open in the index.
Replaces (every old model; none survives beside the new one):
- node 1.3.5 On tap: **migrated** to 2.7 (`moved`; number 1.3.5 retired); node 2.6 Select, Filter & Search: **migrated** to 1.3.7 Find (2.6 retired); node 0.9 Readiness and publishing: **migrated** to tab 9 Publish (0.9 retired);
- 1.2.5 › Cues + 1.4 › Cues (one array filtered into two nodes, `editor/card-tab.js:124-127`): **merged** into 1.4; 1.2.5 becomes "Motion";
- the per-item rows beside their item list (1.3.2, 1.3.3, 1.3.6, 1.9.1): **merged** as the list's nested `rows`;
- prose references and "(code)" declarations: **migrated** to `kind: ref` + `to`, `kind: passive` + `source`;
- typed row keys that are not the code's key (22, `D_lab_features.md` §2.3): **migrated** to the real path;
- the Lab's Forget (`phone/settings.js:33` + `core/profile.js:113`, clears 10 keys, an Editor button only): **migrated** to one slice table + one visitor control; the dead key `P.kqDone`: **deleted**.
- Part ids: unchanged, every one.
First open: the Lab's Editor at the default: tab 2 Marker Config ends with **2.7 On tap** (same 21 rows, same demos); tab 1 › 1.3 shows **1.3.7 Find** and no 1.3.5; **1.4 Sound and haptics** lists every cue with its channels, 1.2.5 reads "Motion"; a tenth tab **9 Publish** lists 9.1-9.7 (lines dimmed until L2e draws its view); every node title carries an App, Wall or Editor chip. On the phone: Settings › **New visitor** asks once and clears the visit. Nothing else moves.
Read:
- `proj_guides/_5.2_Editor_Hierarchy.md` (all: §3 the tree, §4 the migration table, §5 the row families) + the head of `_5.1_Editor_Tab.md` (the 15 rules);
- `proj_guides/_6.15_Foundation_Review/C_editor.md` §1 (M3, M5-M8), §3 (F2, F7, F8), §5; `D_lab_features.md` §2 (2.1 roots, 2.2 the `P.*` table, 2.3 the 22 keys);
- `_6.0` §3 (the slice table), §7; `F0_brief.md` F0b (what it reads);
- `proj_guides/_6.1_Editor_Index/README.md`; `editor/tree.js`, `editor/world-rows.js`, `editor/card-tab.js`, `editor/app-tab.js`, `phone/settings.js`, `core/profile.js`, `STATE_MAP.md`; Lab `README.md`; skills `lab-round`, `editor-rows`.
Editor nodes: 0.1, 0.2, 0.9 → 9.1-9.7; 1.1, 1.2.1, 1.2.2, 1.2.4, 1.2.5, 1.3.2-1.3.4, 1.3.5 → 2.7, 1.3.6, 1.3.7, 1.4, 1.5, 1.9.1, 1.9.2; 2.2, 2.3, 2.4, 2.6 → 1.3.7; 3.1.1, 3.1.3, 3.1.7, 3.3.3, 3.3.6, 3.3.7; 4.1, 4.6; 6.0, 6.4; 7.1.3, 7.2; 8.1; `scope` on every node.
Build (in order; mark each item's Unity path):
0. **Before.** Save to the report: `render_index.py --check` output; counts (tabs, nodes, parts, rows); the set of part ids; the Unity drawer ids (`grep -r "EditorPart(\"" TileStories/Assets/Framework`, no Unity run); every Unity test or source line that names a node number, a node id or a tab count (grep `on-tap`, `"1.3.5"`, `"2.6"`, `"0.9"`, `tabs`), each with the value it will need.
   - Acceptance: the four lists in the report; the Unity list handed to the Architect before step 2 is written.
1. **The schema F0b reads** (`_5.2` §5; documented in `_6.1_Editor_Index/README.md`, checked by `render_index.py`).
   - Node: `scope` (`app` · `wall` · `editor`) from the root → scope map of `_5.2` §1; settle the two doubtful roots (`D.card` / `D.blocks`, `D.guide`: recommendation `app`) and say why. The item list's own `scope` field (its host) keeps its meaning: name the difference in the README.
   - Row: `kind` = one of the families (row, pick, ref, passive, itemList, list, preset, words, cue, media, action, group, view); when needed `check {group, severity}`, `until`, `when`, `effect`, `note`; top level `moved`.
   - `render_index.py`: an unknown field or kind = a named error; a row whose `data` root disagrees with its node's `scope` and is not a `ref` = an error for blocks M2.0 and M2, a printed list for the others; every `to` and `until` resolves (old ids through `moved`).
   - Acceptance: `--check` at 0 errors; one planted unknown kind, one planted broken `until` and one planted scope leak in an M2 node each fail (shown once, removed); every node has a scope (count in the report); `python build.py` at 0.
2. **The moves, one sweep** (`_5.2` §4 #1, #6, #8, #16, #17, #18).
   - 1.3.5 On tap → 2.7 (id `app.screens.on-tap` → `global.on-tap`); 2.6 → 1.3.7 Find (its `D.wall.topicRank` row → 2.4; its Today's city reference dropped); tab 0's order (0.1, 0.2, 0.4, 0.6, then 0.3, 0.5, 0.7, 0.8); 7.2 › Stories words → 6.0 › Stories; 1.2.2's twelve token lists → one DEV row; 3.1.1 gains Languages (a reference → 8.1).
   - Numbers 1.3.5, 2.6, 0.9 retired, never reused; old ids in `moved`; **part ids untouched**.
   - The sweep list of `_5.2` §4 (index numbers, `to` links, help text naming a number, the index head's rule 2, 2.4's `never` text, `tree.js` + the node files, `EDITOR_INDEX.md`, `SCREENS_MAP.md` / `PROTOTYPE_STRUCTURE.md` where they cite a number). Not yours: `_6.0`, `_5.1`, `_5.2`, the open briefs (already say the new numbers); Unity sources.
   - Acceptance: the part-id set after = before (script diff: empty); every Unity drawer id of step 0 is still a part of the index; a grep for `1.3.5`, `2.6 `, `app.screens.on-tap` in the Lab + the index finds only `moved`, `retired` and history-free text (list in the report); the Editor self-test green on tabs app + global (`runtest8.ps1 -tabs app,global`); test15n green (On tap's rows on their new node).
3. **Cues → 1.4, Performance → 1.5** (`_5.2` §4 #4, #5; `C_editor.md` M5).
   - 1.4 owns the whole cue list (`D.app.cues.cues`) + its channels (haptics, strength, sounds, volume): the Lab's 1.4 draws all of it; 1.2.5 = "Motion" (presets, Under Reduce Motion) + one reference to 1.4; the three stale pointers fixed (1.4 › The cues' channels, 1.3.3 › Settings shows, 1.2.5's own).
   - 1.5 › Sound gets its own key (out of `D.card.cardCfg`); 4.1 › Sound = `kind: cue`, `data: D.card.sound`.
   - 1.5 › **Performance** (one group, with keys): device tier, frame guard (`D.app.effectPolicy.guard`, from 1.2.5), battery saver, the bright-light threshold (from 1.2.1).
   - Acceptance: `D.app.cues.cues` is the `data` of exactly one row; no row named "Cues" outside 1.4; 1.2.5 holds no cue or policy row; the Lab's 1.4 shows the 13 cues with their channels and each ▶ plays (the cue test of L2c green); 1.5 › Performance's four rows each change what the Lab does (self-test: 0 NO EFFECT among them, or the row marked in step 4).
4. **References, leaks, marks, names** (`_5.2` §4 #7, #9-#15, the marks of #19, #23, #30; `C_editor.md` M3, M8, §5).
   - Scope leaks → references: 1.1 › Language → 8.1 (its home), 1.3.6 › Moments → 6.3, 1.3.4 › Zoom buttons and The wall's welcome → their wall / routes homes; 2.3 › Playing's key = `D.app.tagPlaying.*.pic`.
   - Item options nested in their list: 1.3.2 Questions, 1.3.3 Areas, 1.3.6 Sections, 1.9.1 Sections. `until: <its item list>` on 7.2 › The ✦ menu's entries, 4.6 › Top bar buttons and Sticky action (named once), 1.9.2 › Buttons.
   - On tap's old picks (index only; the Lab code is L3's): 2.2 › each level, 2.4's default pick, 3.3.3 › On-tap layout → "picks a Recipe" (one cascade: app → wall → level → place); 2.3 › The tag looks → a reference to 2.7's bodies at rest; the row "Its categories → 2.1" added.
   - 4.1 › Mode a visitor starts on → a reference to 1.2.1. The Mini player: 4.1, 7.1.3, 7.2 → references to 1.2.4; 1.3.4 keeps only its place.
   - 2.2, 2.3, 1.3.7: the Unity-only rows get the note "becomes these rows, never drawn beside them".
   - The nine prose references → `kind: ref` + `to`; code declarations → `kind: passive` + `source` (no constant name in a row's name or help); 7.2 › What next? `to` = 1.9.1.
   - Wall-specific row names (8) and helps (4) → the framework's thing, the wall's example in `note` (`C_editor.md` M8's list).
   - The ten NO EFFECT rows: `effect: "unproven in the Lab"` (their block's brief builds the behaviour).
   - One `block` per row (62 rows carry only their node's compound block; M2's first: 1.3.3 × 8).
   - The 13 decided editable rows with no key get one (0.2's five = `ui.scope`; 8.1's count = `passive`).
   - Marks only: `D.wall.standM` row `until` a spot's default reach (L3); 3.1.7's role [I] and The tile size = a reference to 3.1.2.
   - Acceptance: `--check` at 0; no row name of M8's list left (grep); every row has exactly one block (script: 0 compound blocks on rows); 0 decided editable shipped rows without `data` (was 13); the report's before / after table (references with `to`: 14 → n; rows per tab).
5. **The 22 data keys made true + homes for the unhomed roots** (`D_lab_features.md` §2.3, §2.1).
   - Each listed row's `data` = the key the code uses; a row that covers several keys names them all; rows of blocks M2.0 / M2 are split to one key per row now, the others get `note: split in <L5 · L12 · their round>` (the 12 Guide rows over 89 keys: L5).
   - Keys with no row: add the M2 ones here (`P.prefs.minimap / labels / pointers / life` on 1.3.3, with step 9); list the rest with their round (`D.app.main.noAR` → L3; `P.guide.*`, `D.guide.te*` → L5; `D.blocks.*`, `D.poi.*` → L12; `D.wall.geo.*` → L9; `D.app.capture.rows.*` → L11; `D.app.feedback.*` → L13).
   - One table "root → authored file" in `_6.1_Editor_Index/README.md`, from `_6.0` §3: `D.wall.langs` → `wall.json`; `D.wall.scenes` → `scenes/`; `D.wall.tags`, `D.wall.facts` → the place's file / `terms.json`; `D.agent` → `guide.json` › ask; `D.authoring` → `app/authoring.json`; `D.effects.looks` → `app/`, `D.effects.picks` → the wall's files; the shared rules of routes, stories, games and the album → `routes.json`, `stories.json`, `games.json`, `album.json` (never one `experiences.json`); every cue → `app/sound.json`; Find's keys → `find.json`.
   - Acceptance: `render_index.py`'s data-key check (L2c's item o) reports 0 errors for blocks M2.0 + M2 and for every row of §2.3 fixed here; what remains is one printed list, each line with its round (count in the report); the two keys §2.3 marks verified (`D.wall.scenes`, `D.guide.ga*`) read right in the index.
6. **Tab 9 Publish and + New wall, in the index** (`_5.2` §3 tab 9, §4 #2, #3; `G_editor_hierarchy.md` Part 2 §3).
   - Tab 9 with nodes 9.1-9.7 (`kind: view`, `reads` = their homes, blocks as in `_5.2`); `check` on each home row the tab lists (0.2 ⚠ n empty, 8.1 Ready for visitors, 8.3, 5.1 review, 3.3.6 warnings, 3.1.5 budget, 5.5 meter, 5.6; the rig, switches and scene lines of 9.7 are Unity-only rows); 0.9 retired into `moved`.
   - 0.1 gains `+ New wall` (`kind: action`; name · languages · from: Empty · A copy of a wall · A kit `later`).
   - The tab's Lab view and the popup's print: L2e.
   - Acceptance: every line of 9.1-9.6 resolves to a home row carrying `check` with a group and a severity (script); no row stores a value under tab 9; `--check` at 0; the Lab's tree shows the tab with its nodes.
7. **The visitor's state as save slices + one Forget** (`_6.0` §3's table; `D_lab_features.md` §2.2).
   - One declaration in the Lab (slice → its `P.*` keys and stores → its owner module): profile, prefs, consent, packs, card, guide, guidance, stories, geo, routes, find, album; `P.suggest` declared session-only. `STATE_MAP.md`'s `P.*` rows gain their slice.
   - Forget = every slice but `packs`: a new anonymous id, consent asked again, both saved-place stores dropped, `P.kqDone` removed. "Show me tips and questions again" = a named partial clear of `guidance`.
   - A visitor control: Settings › **New visitor** (one confirm; words on the element); the Editor's old Forget button calls the same function.
   - Index rows on 1.3.3: the control (`kind: action`), "What the app remembers" (`kind: passive`, `source: SaveSliceRegistry`, one line per slice); `card.test.saved-answers-forget` → a reference to it.
   - Acceptance: a console scene `forget` (Ask Azu's scenes: fills one value in every key of every slice, presses New visitor, prints what is left) leaves only `P.packs`, a new id and consent unasked; its test asserts the same list; a `P.` key or a `localStorage` key in `src/` that no slice declares fails `build.py` (planted once, removed).
8. **M2's 84 rows carry their fields.** `data` (exact, unique to the row), `options` (`[{key, name}]`) or `range`, `cell` (none · style-mode · audience · depth · audience-depth · language), `default`; the row's `kind` from step 1.
   - Acceptance: `render_index.py` fails a decided editable M2 row without its family's fields → 0 left; 0 M2 rows share a key; every `default` is one of its `options` and equals the Lab's default in `D` (script).
9. **Two one-record shapes named** (`_5.2` §4 #21, #22; no Lab data change): a place's story = a story of the wall's list with one place; a place's question = a question of the wall's bank with an optional place. Field lists in the rows' `note`; the old rows `until` the merged ones (L6, L7).
   - Acceptance: both notes present; `--check` at 0.
Contrast: no look changes; if a moved row's demo changes a print, test15k [contrast].
TEST PLAN:
- Baseline: `render_index.py --check` + `python build.py` before step 1 (seconds; they are this round's gate).
- Tier Feature (≤ 20 min of first runs; reruns of reds reported apart): `render_index.py --check` and `python build.py` after every step; `runtest8.ps1 -tabs app,global` (after 2 and 4), `-tabs tools` (after 6); test15n (after 2); the cue test of L2c (after 3); the new `forget` test (after 7); the files of any module touched.
- Console scenes to add or press: `forget`; the Editor self-test on the moved tabs.
- Heavy lock for every run and for the index's structural writes.
Stop when: 0-9 built, the index committed-ready in one piece, `--check` + `build.py` at 0, feature tests green. **Budget stop order:** 0 → 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9; past the budget hand off 8 (mechanical: a Sonnet round) then 7's Lab code (L2e), never a half-done step 2 or 3.
Docs: `_6.1_Editor_Index/README.md` (the schema, the root → file table, `moved`); `EDITOR_INDEX.md` regenerated; `PROTOTYPE_STRUCTURE.md`, `SCREENS_MAP.md`, `STATE_MAP.md` rows; module headers (≤ 15-word line 1).
Out: Unity (sources, tests, the Unity-side row deletions of `_5.2` §4 #5, #12); On tap's Lab code clean-up, standing spots, taxonomy colours (L3); the consent, states and camera-ask prints, tab 9's Lab view, the + New wall popup (L2e); splitting the Guide's and the card's bundled rows (L5, L12); any recipe; publishing; paid calls. Git: none.
WORKER MODEL: Opus + high, because one index-wide restructuring in one sweep feeds F0b, M2a and M2c: a wrong move or key costs a Unity round. SUBAGENTS: at most one, for step 8's fields and step 4's one-block-per-row (Sonnet + medium), checked by `render_index.py`.
Report extras: step 0's four lists; counts before / after (nodes, rows per tab, references, rows with unique keys, compound blocks); the scope of the two doubtful roots and why; the remaining data-key list with rounds; the Unity pins for the Architect; each item's Unity path; open points for F0b and M2a (should be none).
System notes: yes.
