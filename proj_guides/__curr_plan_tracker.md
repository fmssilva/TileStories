# Plan tracker: Lab round P3.5a2 · the Editor as an outline (merge plan call 23, EDITOR_INDEX v2.3 §0.1, §0.2, §4.3)

Brief: `__AI_worker.md` "And now". Lab: `_4.2_TileStories_Lab/lab_src`. No git writes. No FULL run; close on the self-test (bad=0),
`run_tests.js --core`, and every edited non-core test file alone.

## Steps
1. [x] Registry (`editor/tree.js`): Marker Config label; each tab's first line (§0.2, word for word) + its (i) help (what the old intro
   note said that §0.2 does not); `todo:[[part, round]]` on every planned node and every partly built node (index §4 "Owns");
   Places' three lists (`list` on 3.1 / 3.2 / 3.3, `items` from the module); the Experiences tab's class `exp` (was `xp`, which the
   Explore screen's `.xp` root rule also styled: the dim tab); `open` dropped (every tab is an outline).
2. [x] Kit (`editor/kit.js` + `kit.css`): `kFirstLine`, `todoLine`, `plannedNode`; `kTree` and `.ktree` removed with the picker;
   `planned()` loses its id path (only the engine used it).
3. [x] Engine (`editor/plan.js`): the first line on top; planned nodes as dim foldouts with TODO lines; partly built nodes' TODO
   lines after their parts; list nodes (`edList`): items as level-2 foldouts, the current item holding the node's parts and child
   nodes; the outline rule in `edDepths` (a level-1 node opens if it is a list or holds a level-2 foldout; else one collapsed line);
   counts on level 1 and level 2 ("4 POIs", "5 parts", "3 to do", "8 rows").
4. [x] Accordion (`editor/accordion.js`): depth 1 opens at level >= 1 on every tab; Collapse all = back to the outline (this tab's
   opens forgotten, level 1); Open to level forgets only this tab's opens (`shell.js`).
5. [x] Places (`editor/marker-tab.js`): the wall list (one item) and the POIs list (`D.wall.wallPois`' card points, in order); opening
   a POI = `pointOpen` (the phone's current POI), other POI items close; Move earlier / Move later (one Undo step); the picker
   (`places:tree`, the dead "Marker" select in `edMarkerV3`, `setOpt` m.poi, its row demo) removed. `explorePoints` → `core/content.js`
   `poiList()` (one home for the order); Explore numbers its rows "N." from that order. `POINTS.painting.label` loses its "7.".
6. [x] Intro notes moved into the first line's help: App (`app-tab.js`), Marker Config (`global-tab.js`), Languages & Terms
   (`words-tab.js`), Detail Card (`setup-note.js` deleted, `build.py` MODULES).
7. [x] Global Scene → Marker Config: `texts.js` COMP paths, comments, `page.html`, tests' words; test10x's retired words get it.
8. [x] DC37: 7.5 Ask about the view › The mascot comments = a reference row (`world/wall.js`, `edRefRow` shows On / Off); test8s,
   test9e, test9g updated; test10x's allowed duplicate removed.
9. [x] Build 0; LOOK: eight tabs at first open × (Premium light, Playful dark), Places with a POI open, the list after Move later;
   click counts (P3.5a's three tasks + "open the Ribeira Palace's card blocks").
10. [x] Tests: new `tests/test10y.js` ([outline], [todo], [places], [name], MUTATE=1 each red); update test9y, test9r, test10a,
    test10x (and test8s, test9e, test9g, test9n words); the self-test (bad=0, baselines once); `--core`; edited non-core files alone.
11. [x] Docs: PROTOTYPE_STRUCTURE (outline rule, TODO lines, how a round removes one, rows of changed modules), STATE_MAP (`ui.op`
    per tab, the POI order's path), EDITOR_MIGRATION_MAP §8, README (baselines, core set line), the merge plan tracker.
