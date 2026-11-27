# Plan tracker: Lab round P10.7d (Go, your own route, the time panel and the time left; calls 141, 143, 147, 153)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.7d". Scratch: `...scratchpad\p107d\` (print `p107d\cap\go.png`). One heavy
run at a time (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %; from 23:30 the Architect's FULL tier holds it ~4 h: build only).
No git writes. 8642 stays up. New voice lines registered only. No self-test, no core / FULL tier. Do not edit `_4.6*`, `_4.7*`, `_2.3*`.

## Where it lives (decisions)
- **Pure rules** (`world/route-plan.js`, Node-tested): `routeKind` reads a visitor's own order (`route.order === "mine"`) as kept;
  `routeOrderExtraM(left, ctx)` the walking a kept order adds over the plan; `routeNotchBy(order, fr, k, dS, th)` Fun's one-minute step
  (at least one notch); `routeCopyStops(route, stops)` (Make it mine); `routeRefill` / `routeOverNotice` (P10.7t) used for real now.
- **Your own route** (`world/route-mine.js` + `.css`, new; Unity PROPOSED `VisitorRoute`, `VisitorList`): `P.myRoute = {who, order, ids,
  roles}`; the record answered through `routes.visitor` (`rtRoute("mine")` everywhere); its stops live from My list (the wall's order as
  the tie order), frozen at Go while it plays or is held; My list's sheet (over Main AR from the list pill by the search field, and in
  place in You › My list): rows in the planner's order from where the visitor stands, the passive line, the line on the wall and the
  strip (`route.preview` read by `rtWayState`), Go, "I'll explore them myself"; reorder (the handle's drag by real index, Move up / Move
  down) keeps the visitor's order; "Let Azu order it" with the walking it saves; Take me there (`mineGo({one})`: on-tap's button and a
  one-place list; the lead to the place when it is away, its tour on arrival); Make it mine from Explore's route sheet.
- **The time panel** (`world/time-panel.js` + `.css`, new; Unity PROPOSED `VisitDepthPanelView`, `ContentDepthSlider`, `RouteStopToggleBar`):
  `vtPanelHtml(ctx)`: the three levels with real times (choice grid), the time control (Expert: the slider with Quick / Normal / Deep
  ticks, − / +, the finish time and the parts; Fun: A bit less / A bit more), the place bar (in / out, at least one in); the route's
  sheet `vtSheet` (Explore's route rows' clock button: the panel, Go, Make it mine), the start balloon's "Change the time", the Mini's
  Stops' time left; `P.routeTime[id] = {target, out}` the visitor's pick per route; `rtPlan(r, {target, out})` (wall-route.js).
- **The time left** (V7): the sheet in "left" mode refills only the places to come (`routeRefill` over the play order), the current place
  untouched; the over-target notice at a place's end, once a place (`routeOverNotice`), with Change the time; the finish times.
- **Cuts named:** the strip's `st.dropped` and its `route.dropped` listener (the drop's last readers), the late joiner's comments
  (route-resume, wall-welcome, words), tests/README's drop and late-joiner lines, 6.1's "a late joiner said".
- **Editor:** 6.1 gains the read-only item "Your own route (the visitor's)" (an item carrying its own rows: `edItems` `it.html`);
  6.0 › Routes gains the passive line "The visitor sets the time..."; words owners `exp:mine`, `exp:time`.

## Steps (brief order 1-6, then the tests)
- [x] 1 your own route: record, sheet (order live, passive line, line on the map), Go, explore myself, Take me there
- [x] 2 reorder: handle drag, Move up / down, visitor's order kept, Let Azu order it + saving
- [x] 3 the panel + both bars + Fun's buttons on the 4 hosts
- [x] 4 the time left during a tour; the notice; finish times; the cuts named
- [x] 5 Make it mine (routeCopyStops) + 6.1's passive row
- [x] 6 new lines EN/PT, Fun/Expert, registered
- [x] tests: Node fixtures (test13s), scenes vt_panel, vt_left, fs_go, fs_reorder, feature file (test13t) x2, regressions
- [x] print `p107d/cap/go.png`
- [x] docs (PROTOTYPE_STRUCTURE, STATE_MAP, tests/README, EDITOR_INDEX), merge plan item 157; [x] report

Notes:
- Built and seen in probes (scratch p107d/cap): the four scenes fs_go, fs_reorder, vt_panel, vt_left pass in the console (long wall).
- Fixed on the way: the wall's pan took the sheets' drags (world/wall.js skips .mine-sheet, .vt-sheet); Normal's stops end with the choices
  (vt_left taps Go on).
- Tests rewritten to the new model: test13n [card] (Take me there on, call 141 a), test13l [list] (My list in the planner's order).
- Green alone: test13s 9/0 (6 MUTATEs red), test13t 19/0 x3 (MUTATE=1 12 red), 13r 13q 13p 13o 13n 13l 12v 11y 8q 13c.
- Also done: a long-wall copy one level below its source (call 156, long-wall.js lwLevelBelow). Print p107d/cap/go.png.
