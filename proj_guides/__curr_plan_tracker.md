
# Plan tracker: Lab round P10.1 (the flexible route and the way along the wall; call 121, study `_4.5.1` §4, §5, §8)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.1". HEAD a4400ec briefs it. Scratch: `...scratchpad\p101\`. One heavy
run at a time ACROSS the agents (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %, no stray test process). No git writes.
8642 stays up; 8644 stopped by its port's pid if started. Never write in `hero/`. No paid generation, voice or sound. Order: 1, 2, 3, then 4, 5, 6.

## Where it lives
- `world/route-plan.js` (pure; Unity PROPOSED `RoutePlanner`, `RouteState`): `ROUTE_FLEX` (the tokens: pace 0.5 m/s, story 2 s,
  first walk x2, cut 70 % / 20 %, the offer 8 s, kept 2 min, pause / walk-off 2 min, pivot 12 s, moved 1.5 m), `routeMetres`,
  `routeKind`, `routeLeft`, `routeLinkCost`, `routeOrder` (Held-Karp <= 12, the sweep + 2-opt above; pins; ties), `routeNext`,
  `routeCutState`, `routeReduce` (rule 9's events, no `blocked`), `routeWalkSecs`; `routePlan` takes the measured walks.
- `world/wall-route.js` (Unity PROPOSED `RouteRunner`): `ui.route.state`; `rtStart` plans from `visitorAlongWall()` (no pose); each stop's
  end -> `routeNext`; a jump (the Mini's Stops, a tap on a stop's marker) re-plans; the start line (here, behind you, the way) with the
  "From the beginning" chip; the Editor's 6.1 rows (Order, each stop's Role, From here, Try from here).
- `world/route-resume.js` (new; Unity PROPOSED `RouteResume`, PlayerPrefs `RoutePlace.<id>`): a detour suspends (`ui.routeHeld`), the
  offer (the Message toast by Azu, 8 s), dimmed 2 min, the ✦ menu and Explore's row; Pause -> Stopped after 2 min, a walk-off; the cut
  stop (`routeCutState`); the saved place `tilestories.routePlace.<id>` (saved-place.js's rules and words); the Lab clock (+2 min).
- `world/route-way.js` + `.css` (new; Unity a LineRenderer on the wall root): the route line along the foot (solid behind, dotted ahead,
  the next stretch lit, numbered beads filled / hollow; Premium gold hairline, Playful cobalt dotted; Calm at once, RM no drawing), the
  pointer's distance ("→ 2 m", hidden until the scale is verified), the Lab's "Real length" switch (preview bar; 22.5 m, one section).
- Small named hooks: `world/world-tour.js` (the dock's distance), `world/pointing.js` (a pointer's distance), `world/guide-button.js`
  (`gb.items`, `gb.item`, `gb.go`), `guide/controls.js` (`stopToast.offer`, `stopToast.continue`), `guide/saved-place.js` (`sv.noSave`),
  `world/world.js` (`world.tap`), `world/wall.js` (`cam.zoomLock`), `screen/router.js` (`doAction`'s from).
- `world/route-scenes.js`: the console scene `wt_flex`.
- Tests: `tests/test12w.js` (Node, the planner, §4.4's fixtures, MUTATE), `tests/test12x.js` (the runner's flexibility by real taps, MUTATE).

## Steps
- [x] 1 the planner (route-plan.js) + test12w (the waiting rule added: walking past a stop still to tell counts double, so §4.4's B holds)
- [x] 2 the runner (wall-route.js): plan from here, routeNext, jump re-plans, start line + chip, ui.route.state
- [x] 3 interrupt and resume (route-resume.js; pagehide saves the place)
- [x] 4 the way along the wall (route-way.js): line, beads, distance, Real length (the line along the places' foot)
- [x] 5 the Editor (6.1 rows; 3.1 The wall's scale)
- [x] 6 the new lines (EN, PT, Fun, Expert), registered
- [x] T1 test12w green + MUTATE (5 groups red)
- [x] T2 wt_flex scene (passes, 13 s)
- [x] T3 test12x green (run 1: 64 s) — run 2 and MUTATE in the background script `p101/runs.sh`
- [x] test12v adjusted to P10.1 (the visitor stands at the start before Explore's tap; a jump lets the stops it passed play): green alone; wt_route green
- [x] T4 test12u 16/0, test12v 23/0 twice, test12p 25/0, test11l 7/0, test12x 12/0 twice + MUTATE (plan, detour, offer, save, far each red)
- [x] T5 prints p101/cap/route_line.png (+ the offer)
- [x] D docs: PROTOTYPE_STRUCTURE, tests/README, STATE_MAP, merge plan call 122; EDITOR_INDEX changes in the report (not applied)

## Part F (the coordinator, mid-round): the four core reds of the run after P10.0 (`scratchpad\core_p100.txt`)
- [x] test10b [roots]: STALE (call 114/116, P9.3): `D.authoring` is a proper root (5.7 Authoring, the account-wide settings asset,
      STATE_MAP's row); the list gains it. Alone: ALL PASS.
- [x] test10c [http]: STALE (call 116, P9.3): the page names 7 models (+ the fixture arch_fall.glb). "No page errors" ["Event"]: REAL
      BUG (P9.3, world/wall-hosts.js): from disk (file://) the wall's picture cannot be read into WebGL (CORS) and stageTexture's
      rejection was unhandled; now caught (`WH.gl.wallFailed`, the hosts keep their code twins). Alone: ALL PASS.
- [x] test10f [list]: STALE (calls 116, 119): assets/ has 26 files (the 6 fixtures named one by one). Alone: ALL PASS.
- [x] test9r: REAL BUG (P9.0, world/world-tour.js): its four parts (gt:world, tag:playing, pol:comfort, wall:leash) passed no depth to
      fo(), so they never opened at the Editor's level (Expand all left them closed and empty); now depth 2, as wall:theme. Alone: 28/0.
