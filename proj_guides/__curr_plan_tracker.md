
# Plan tracker: Lab round P10.3 (You lead: circuits, the ambient pivot, Story with rule 8, 6.0's The line, the floor; calls 121, 126; study `_4.5.1` §3-§6, `_4.5` C4, T7)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.3". Scratch: `...scratchpad\p103\` (prints `p103\cap\`). One heavy run at a time
(the `HEAVY_RUNNING` lock via `p103/heavy.sh`, free memory > 3 GB, CPU < 40 %, no stray process). No git writes. 8642 stays up; 8644
stopped by its port's pid if started. No paid generation: new lines registered only.

## Where it lives
- `world/route-plan.js` (pure; Unity PROPOSED `RoutePlanner`): `routeFit`'s floor (`ctx.floor`, the Quick plan's seconds); the free
  order = the nearest unseen chain (`routeNearest`); the wake (`routeWake`, `ROUTE_FLEX.wake_s` 1.2 s; `routeWakeable`); rule 8
  (`routeKeptStart`).
- `world/route-lead.js` (new; Unity PROPOSED `RouteLeadRule`, `OpenCircuitRule`): the visitor leads between stops (phase `lead`: no
  balloon, the line and the pointer lead, the wake after 1.2 s in the middle), You, in order and You, open, the story's start (Walk
  there / Start here on the picture), the lead's lines.
- `world/wall-route.js`: Who leads plays all three (`ROUTE_WHO`), 6.1's Type row (List / Story), the floor in `rtFitCtx`, the link
  hands over to the lead when the visitor leads, Continue into the lead.
- `world/route-ambient.js` (new; Unity PROPOSED `AmbientPivotRule`): with no route, 12 s on one place -> Azu offers it once a visit.
- `world/route-way.js`: 6.0 › Routes › The line (Along the foot / On the path zone / Off), the lead's pointer first.
- `world/wall-strip.js`: You, open's seen marks (a tick, no numbers ahead).
- The three marks: the Playful start balloon (`world/world-tour.css` or `wall-route`'s chip), Azu off the Reconstruction label with
  the strip open (`world/world-tour.js` wtAzu), the drop line's wording (`core/words.js`).
- `world/route-scenes.js`: the console scene `wt_lead`. Tests: `tests/test13a.js` (Node), `tests/test13b.js` (feature, MUTATE). `wt_time`'s drop beat moved to Classic's Stops at most 2 (the floor stops time drops).

## Steps
- [x] 6 the floor: routeFit + rtFitCtx (Quick plan's seconds)
- [x] 7 the three marks (before prints first)
- [x] 1 You, in order (lead phase, wake 1.2 s, strip/line)
- [x] 2 You, open (nearest unseen, wake any order, strip ticks)
- [x] 3 the ambient pivot
- [x] 4 Type: Story + rule 8 (walk there / on the picture; never reorders or drops)
- [x] 5 6.0's The line
- [x] 8 new lines (EN/PT, Fun/Expert) registered
- [x] T1 test13a (Node) + MUTATE
- [x] T2 wt_lead scene
- [x] T3 test13b + MUTATE; test12z (twice), 12y, 12x, 12w, 12v, 12p, 11l alone
- [x] T4 print p103/cap/lead.png
- [x] D docs: PROTOTYPE_STRUCTURE, tests/README, STATE_MAP, merge plan item 127; EDITOR_INDEX changes in the report

## Result
All steps done. Build at 0. test13a 18/0, test13b 12/0 (six runs), every MUTATE red; test12z twice, 12y, 12x, 12w, 12v (two checks moved), 12p, 11l green alone. Print: p103/cap/lead.png. Merge plan item 127 written.
