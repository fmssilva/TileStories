# Plan tracker: Lab round P10.7w (the long Lab wall, the phone fitted to the column, a simple keyboard; call 153 a-e)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.7w". Scratch: `...scratchpad\p107w\` (print `p107w\cap\longwall.png`). One heavy
run at a time (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %; from 23:30 the Architect's FULL tier holds it ~4 h: build only).
No git writes. 8642 stays up. New voice lines registered only. No self-test, no core / FULL tier. Do not edit `_4.6*`, `_4.7*`, `_2.3*`.

## Where it lives (decisions)
- **Phone fit** (`phone/lab-column.js` labColumnBox + `screen/device.js` deviceFrame): in the column the phone's scale is the column's width
  over the phone's (no height fit), snapped to 1 within 3 % (crisp at the 416 px default); `.stagebg` scrolls (`core/base.css`).
- **Keyboard stand-in** (`phone/lab-keyboard.js` + `.css`, new, Lab only): `ph--finding` (Main AR's field focused) shows a plain block of
  three keys at the phone's foot, `SEARCH_LAYOUT.kb` tall; the map (strip + loupe) sits just above it (find.css bottom offset by the
  block). A key types its letter into the field (pointerdown keeps the focus).
- **Depth (call 153 d)**: `depthPlacePrepared(p,len)` (visit-time.js) -> world.js draws those markers quieter (alpha, no label);
  `choose.js` says the Depth line on a length pick (`say`, owner screen/choose); More opens the next importances on each tap
  (`ui.cardMore[card]` = the importance shown up to; `cardMoreNext`), to the place's end.
- **2.2 Add a level / Remove** (`editor/world-rows.js`, the vocab pattern): add `level_n` (priority max+1); Remove moves its places to the
  last remaining level; one Undo step each (the Editor's write point).
- **The long wall** (`world/long-wall.js`, new, Lab only, after zones.js): `LONG_WALL` the layout table (each place's copy, its copies with
  own ids and names), `longWallBuild()` (pure-ish: shifts a place by k x 640 units with its shapes, parts and boxes), the plane 3840 wide,
  the picture 6 x 1280 px drawn at runtime by tiling one copy into a canvas (no 6x file), its finds per copy, 6 sections with warm names
  and stories, `D.wall.scaleOk` true (its photo's own scale: 10.1 m); `LAB.wallLen` "long" | "short", `?wall=short` pins the short wall;
  the preview bar's "Long wall" switch (`labWallLength`): rebuilds the wall's places, zones and sections, clears Undo. Real length folded:
  shown only on the short wall (the long wall is long by itself).
- **Tests pin the short wall** in one place: `tests/pw.js` labUrl adds `?wall=short` unless asked `{wall:"long"}`; test10c's URL check
  reads the path without the query.

## Steps (brief order 2, 3, 4, 1, then the tests)
- [x] 2 phone fitted to the column + the column scrolls (labColScale, snap to 1 within 3 %, thin stable gutter)
- [x] 3 keyboard stand-in on focus (phone/lab-keyboard.js; the map above it, the rows' panel clipped above the map)
- [x] 4 call 153 d (quieter prepared markers, Depth line said, More per tap; vt_rank updated to the new More) and e (+ Add a level, Remove, a Name row)
- [x] 1 the long wall (layout, picture, sections, finds, switch, Real length folded, tests pinned in pw.js; test10c's URL check reads the path)
- [x] tests: test13q 9/0 (4 MUTATEs red), test13r 15/0 x3 (MUTATE=1 6 red; keyboard alone red), 13p 13o 13n 13m 13l 13j 13h 13f 12v 11y 8q green, test12z 17/0 ([shell] rewritten for call 153 b)
- [x] print `p107w/cap/longwall.png`
- [x] docs (PROTOTYPE_STRUCTURE rows, STATE_MAP, tests/README), merge plan item 155; [ ] report

Notes:
- test13q (Node) ALL PASS, MUTATE shift/pair/cut/short each red. test13r ALL PASS (run 1, after fixes); lw_walk passes.
- No new voice lines this round: the Depth lines exist (P10.7t); section stories and reader lines are text only (not registered before either).
- Red on HEAD too (read-only HEAD copy on 8644, stopped after): test11l [same]/[one] (base drifted ~24k chars), test10c [http] (page 5.11 MB > 5 MB).
