# Plan tracker: Lab round P10.4 (the welcome and the wall wakes; calls 121, 129; study `_4.5.1` §3-§6, `_4.5` E1)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.4". Scratch: `...scratchpad\p104\` (prints `p104\cap\`). One heavy run at a time
(the `HEAVY_RUNNING` lock via `p104/heavy.sh`, free memory > 3 GB, CPU < 40 %, no stray process). No git writes. 8642 stays up; 8644
stopped by its port's pid if started. No paid generation: new lines registered only. No self-test, no core / FULL tier.

## Where it lives
- `world/route-plan.js` (pure; Unity PROPOSED `RoutePlanner`, `WallWelcome`): `welcomeDoors` (the door order: Continue first with Start
  again beside it, else Take the tour; then Play, Watch the wall, Just look around), `routeLate` (the late joiner: under half the visit
  length's minutes left), `visitClock` (the welcome starts the visit's clock, a route only when none has started), `ROUTE_FLEX.late_share`.
- `world/wall-welcome.js` + `.css` (new; Unity PROPOSED `WallWelcome`, the wake a `WallMoment` Timeline with Signal tracks into the
  EffectDirector): after the app's launch (Start the app, a first or a later launch), the first time the wall is framed: the wake (a light
  sweep, the places glint in turn, Azu steps out by the nearest place and waves; Calm one sweep, Reduce Motion a fade, Fun a pop, Expert a
  quieter glint), Azu's welcome line and the doors in the Stop toast's Message; the visit's clock starts; the Opening message counted as said;
  guidance quiet while it shows. App › 1.3 › Main AR screen › The wall's welcome (On / Off, The wake, Play, Watch the wall) via a pipe in
  `editor/app-main.js`; 6.1's passive line "The welcome" via a pipe in `wall-route.js`'s 6.1 part.
- `guidance/service.js`: `visit.launch` emitted at `gdLaunch`'s start; gdContext's quiet reason also while the welcome shows.
- `world/wall-route.js`: the late joiner's start line (`rt_late`), the clock via `visitClock`, the `expRoute.rows` pipe.
- `world/route-resume.js`: +2 min also once the visit's clock runs.
- Call 129: (a) `world/route-ambient.js` owns 6.0 › The ambient offer (On / Off, Look for 12 s; `D.wall.routeRules.ambient`), the passive row
  leaves `route-way.js`; (b) `rt_drop` says the plan's minutes (`rtMinNow`), EN / PT, Fun / Expert, registered 3/4/5; (c) You, open's unseen
  beads show the place's category icon (strip: `wall-strip.js/.css`; line: `route-way.js`), seen ones the tick.
- Marks: (1) black discs = 6c; (2) the told place's wall label an obstacle for the pointers (`world/pointing.js`); (3) Wall Life keeps off an
  offer by Azu over the wall (the tram under the ambient toast; `world/wall-life.js` lifeAvoid).
- Tests: `tests/test13c.js` (Node, MUTATE), console scene `wt_welcome` (`world/route-scenes.js`), `tests/test13d.js` (feature, MUTATE). Print
  `p104/cap/welcome.png`.

## Steps (brief order 6, 7, 1, 2, 3, 4, 5, 8)
- [x] 6a the ambient switch and Look for (6.0)
- [x] 6b the drop line's plan minutes
- [x] 6c You, open's icon beads (strip + line)
- [x] 7 the three marks (before prints first)
- [x] 1 the welcome: the wake and the four doors
- [x] 2 Continue first
- [x] 3 the late joiner's line
- [x] 4 the clock starts at the welcome
- [x] 5 6.1's passive line
- [x] 8 new lines registered (EN, PT, Fun, Expert)
- [x] tests: test13c, wt_welcome, test13d (+ MUTATE), the named files green alone, test13d and test13b twice; test9l, test9s, test11y green; test11z's two [compare] reds pre-existing (red on the committed copy too)
- [x] print welcome.png (p104/cap/welcome.png); - [x] docs (PROTOTYPE_STRUCTURE, STATE_MAP, EDITOR_INDEX, tests/README), merge plan item 130

Round done: build at 0, no git writes; the Architect commits and runs FULL.

## Notes
- The welcome replaces the Opening message when it shows; test9l, test9s, test11y, test11z and the gd8 scenes now turn the welcome Off (they test the guidance's own start). Run each alone.
- Azu greets from his home by the ✦ (a wave; Fun celebrate): the wall Azu beside the bar's still made two Azus.
