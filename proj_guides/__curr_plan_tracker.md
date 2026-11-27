# Plan tracker: Lab round P10.7c (the search map with the loupe, the filters, the summary card; calls 141 a, 143 k, 145 B4, 147 Q1; studies `_4.6` S2-S4, `_4.6.1` v1.1 B5, §5.6, §6.1, `_4.7` §6.6)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.7c". Scratch: `...scratchpad\p107c\` (print `p107c\cap\loupe.png`). One heavy run at a
time (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %; from 23:30 the Architect's FULL tier holds it ~4 h: build only). No git
writes. 8642 stays up. New voice lines registered only. No self-test, no core / FULL tier. Do not edit `_4.6*`, `_4.7*`.

## Where it lives
- `world/loupe-plan.js` (new, pure, Node-tested; Unity PROPOSED `WallGeometry`, `WallLoupeRules`): `LOUPE_RULES` (160 / 200 pt square, 28 pt
  above, 84 pt a metre or the 44 pt scale rounded up to 10, at most 8x the map, steps 3x / 5.3x / 8x, 16 pt gutters, a 64 pt thumbnail cap),
  `SEARCH_LAYOUT` (the study's phone: 852 pt, 59 top, keyboard 336, home 34, field 60, chips 40, rows 48 / 64, strip 24), `stripGeom`, `pairMin`,
  `loupeScale`, `loupeSteps`, `loupeView`, `loupeCentre`, `searchLayout`, `searchHeight`, `loupeCrop`, `loupeClusters`.
- `world/wall-strip.js`: the strip's third form `wstFindHtml` (the wall as a band or a thumbnail at the panel's foot: matches lit, the focused
  row's ring, ♥ badges, You, the camera's window, the chapters as buttons (the section filter), the loupe's frame); `wstCamBox` shared with
  the mini-map; the mini-map without `ui.mapOpen`.
- `world/wall-loupe.js` + `.css` (new; Unity PROPOSED `WallLoupeView`, `StripScrubManipulator`, `LoupePanManipulator`): the search map's layer
  while Main AR's field is open (the strip docked above the keyboard, the loupe 28 pt above it), the scrub, the release, the fine drag, − / +
  and the pinch, clusters, names, Expert's metres, Fun's glass, RM's fade, the screen reader's adjustable strip; the LAB ONLY keyboard stand-in.
  State `ui.find.loupe`.
- `world/find.js`: the filters (`ui.findFilter {cats, sec}`, `findCatOk` replacing `mainCatOk`, the chips under the field with counts, the
  section chip, the lasting pill in the field); the rows and Near you filtered; a new letter closes the loupe; `find.painted`.
- `world/find-plan.js`: an entry's category keys (main + also), the also categories' names searched, `findFilterOk`, `findCatCounts`, ctx.filter.
- `world/places.js`: `placeCats(p)` (main + up to two also); `also` on Castle hill (Military) and the Ribeira Palace (Economic); 3.3.1's
  Category part `pl:cats` (main select + Also chips, in place).
- `world/on-tap.js`: the docked summary card (`tapOpen(id, {find})`: docked while the place is off the screen, handing over to the anchored
  tag when it comes into view): photo, category · name · distance, summary, Story, ♥, Take me there (disabled until P10.7d), ✕;
  `pointers.target` answered; `main.pointersOnly` while docked.
- `world/pointing.js`: `pointers.target` (one target, first and always kept, its distance); the docked card a bottom obstacle.
- `world/route-way.js`: its pointer reorder becomes a `pointers.target` answer; `rtFar` moved to `world/wall.js` as `wallFar` (callers renamed).
- `screen/main.js`: `ui.mapOpen`, `mainLenses`, `ui.catFilter`, `ui.catOpen`, `mainCatOk`, `D.app.main.lenses` gone; Map and Filter open the search.
- Editor: 2.6 › Search box: The map (On / Off + passive declarations + the 44 pt check), Filters (Categories and sections / Categories /
  Sections / Off); 2.6 › Filters button: the Category filter row gone (moved); 3.3.1 › Category (main + Also); 2.1's uses count Also.
- Words: the map's, the loupe's, the chips', the pill's, the card's; 2 new voice lines x Fun/Expert x EN/PT (empty filter, the loupe's hint).
- Tests: `tests/test13m.js` (Node: the arithmetic + the filter rules, MUTATE); scene `fs_loupe` (`world/find-scenes.js`); `tests/test13n.js`
  (feature, MUTATE, twice); test13l, 13k, 13j, 13h, 11x, 11y, 8q alone (+ test12x for wallFar, test12f's [one] for the chips).

## Steps (brief order 1, 3, 2, 4, 5, then the tests)
- [x] 1a `world/loupe-plan.js` (pure) + build.py
- [x] 1b `wstFindHtml` + `world/wall-loupe.js/.css` (layer, scrub, release, fine drag, zoom, clusters, a11y, profiles, keyboard stand-in)
- [x] 3 the docked card (on-tap), `pointers.target`, `wallFar`, `ui.mapOpen` gone
- [x] 2 the filters (find.js chips, counts, section, pill; findCatOk; main.js lenses gone; places' also)
- [x] 4 Editor (2.6 Search box: The map, Filters; Filters button; 3.3.1 Category; tree todo)
- [x] 5 lines (2 x Fun/Expert x EN/PT) + voice registry
- [x] build at 0; looks `p107c/l1`-`l3*` (fixed: names spilling, card under the ✦, controls glass, pointers hidden while searching), Editor `p107c/ed`
- [x] test13m (Node) 10/0, each MUTATE red; fs_loupe + test13n 10/0 (57 s; fixed: leader clusters, touch slop, stale pointers, the Lab key twin leaves a slider its arrows)
- [x] test13n 2nd run 10/0 (63 s); mutations red alone (follow, gap, dock, target, filter, focus; stay, also, MUTATE=1 rerun after a crash fix; clamp left to test13m); guards alone green: 13l 11/0, 13k 11/0, 13j 9/0, 13h 12/0, 11x 30/0, 11y 30/0, 8q 14/0, 12x 12/0; 12f [one] fixed (reads findChipsHtml), rerun in `runs2.sh`
- [x] docs: PROTOTYPE_STRUCTURE (2 new rows + 12 notes), STATE_MAP, tests/README; self-test signature for 2.6 Search box (find.js modelSig)
- [x] print `p107c/cap/loupe.png` (7 looks x 6 frames, the filters in two looks, the Editor); test12f 18/0; test13n MUTATE=1 8 red, stay, also red
- [x] merge plan item 149; the report

Notes: the Editor part `pl:cats` lives in `editor/world-rows.js` (places.js runs in Node for the checks); prefix `lp` (`wl` is the welcome's); no keyboard stand-in (a LAB ONLY region would raise the theme ratchet): the strip sits at the panel's foot; voice lines named "Search map ·" / "Search filters ·" (test13l counts "Search ·" = 14).
