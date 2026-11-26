
# Plan tracker: Lab round P10.2 (the strip, the time left and crowds; calls 121, 123; study `_4.5.1` §4, §5, §6)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.2" (+ the coordinator's part 10: the Lab shell's phone column). Scratch:
`...scratchpad\p102\`. One heavy run at a time (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %, no stray test process). No git
writes. 8642 stays up; 8644 stopped by its port's pid if started. Never write in `hero/`. No paid generation, voice or sound.

## Where it lives
- `world/route-plan.js` (pure; Unity PROPOSED `RoutePlanner`, `RouteState`): `ROUTE_PACE.deep`; `routeStopTrim` fills the deep parts (Tell me
  more) up to the budget when asked; `routeValue`, `routeFit` (shrink, then drop; kept never drops), `routePace` (the measured pace),
  `routeLaterNear`; `routeOrder` puts blocked stops last; `routeReduce` gains `blocked` / `unblocked`, runs `routeFit` when given `ctx.fit`.
- `world/wall-route.js` (Unity PROPOSED `RouteRunner`): Deep plays; each stop's budget from the fit; the end-of-stop choices (T6) by
  6.0's At each stop; Skip (the Mini's Next at a stop's start: Seen it / Later); Later offered on the way and at the end; the drop offer;
  the time left (`rtLeft`); honest minutes in the start line and Explore; the measured pace; the events in the Lab's log.
- `world/route-crowd.js` (new; Unity PROPOSED `CrowdRule`, a tracking-quality timer per section): the preview bar's "Crowd in front"
  (developer-only), 6.0's When a stop is blocked, the offer.
- `world/wall-strip.js` + `.css` (new; Unity a UI Toolkit `WallStripView`): the Wall mini-map and the route's strip, one element; folded /
  open; the rest view's mover. `screen/main.js`'s mini-map drawn by it.
- `editor/app-tab.js` (1.1 Visit length: Stops at most, A stop's telling at most); 6.0 Shared rules › Routes (`exp:shared`, in
  wall-route.js); `editor/tree.js` (6.0 built, 6.1's todo).
- `world/route-scenes.js`: the console scene `wt_time`. Tests: `tests/test12y.js` (Node), `tests/test12z.js` (feature, MUTATE).

## Steps
- [x] 1 the strip (wall-strip.js): folded, open, beads, You, the rest view's mover; Settings' Auto = during a route
- [x] 2 the choices at each stop's end + Skip (Seen it / Later), Later re-offered
- [x] 3 routeFit + the drop offer + honest times (start line, strip, Editor's From here)
- [x] 4 Deep's pace, Classic with the deep parts, App › 1.1 rows
- [x] 5 blocked stops + Crowd in front + 6.0 rows
- [x] 6 the measured pace
- [x] 7 the events in the Lab's log
- [x] 8 the review notes (the arch model under Real length; Azu over the held pointer)
- [x] 9 new lines registered
- [x] 10 the Lab shell's phone column (bar below + fold, resizable column, phone fits, keyboard twins)
- [x] T1 test12y (Node) + MUTATE
- [x] T2 wt_time scene
- [x] T3 test12z + MUTATE; test12w, 12x (twice), 12v, 12p, 11l alone
- [x] T4 prints strip.png, shell.png
- [x] D docs: PROTOTYPE_STRUCTURE, tests/README, STATE_MAP, merge plan; EDITOR_INDEX changes in the report
