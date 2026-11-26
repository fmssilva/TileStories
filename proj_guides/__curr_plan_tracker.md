# Plan tracker: Lab round P10.0 (the wall tour v0; call 118, study `_4.5` §2, §4 T2 T4, §5.1-5.2, §8)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.0". HEAD 6dab30b briefs it. Scratch: `...scratchpad\p100\`. One heavy
run at a time ACROSS the agents (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %, no stray test process). No git writes.
8642 stays up; 8644 stopped by its port's pid if started. Never write in `hero/`. No paid generation, voice or sound. Order: A, B, C, D, E.

## Where it lives
- `world/route-plan.js` (new, pure, Node-testable; Unity `WallRoute`, `RouteStop`, `WallRouteBuilder.FromPlaces`, `VisitPlanner`,
  `StopTrimRule`): `ROUTE_WHO` (azu plays; ordered / open declared "later"), `ROUTE_PACE` (Quick and Classic: a stop's telling at
  most, a link's walk; study §5.2's starting values), `routeFromPlaces` (T2: the places with a card, one stop per card, the card's own
  place first, left to right), `routeStopTrim` (the tags first, then the budget: whole steps in order, the stop's show always kept, the
  last one cut at a sentence end), `routePlan` (each stop's budget and planned seconds, the links, the total), `routeLinkDir`.
- `world/wall-route.js` (new; Unity `RouteRunner` over `WorldTourController`, `RouteLink`): `D.wall.routes` (the automatic "A tour of
  the wall"), the runner (a stop = the built world tour with its budget, entry and exit; the link beat: the next place named on the
  edge pointer, Azu walking along the ledge, the balloon moving to it; the end: What next?), the jump (the Mini's Stops and the route's
  list), Explore › Tours' row, Experiences › 6.1 Routes (list node, the automatic row, stops' budgets passive per length, Who leads),
  the voice lines (links, start, end, the cut lines).
- `world/world-tour.js`: two named points: `wt.holds` (a route's link keeps the balloon and Azu between two stops), `wt.title` / the
  dock's name (the link's "Next along the wall: …"); the look-back lines for every place a tour plays on.
- `mascot/walk.js`: `azWallStand`'s walk (Azu walks along the ledge to a new spot, a step bob; RM a cut).
- `core/content.js` / `world/places.js`: call 118 d, three of W's stand-ins carry the Torreão's, the square's and the Tagus's cards.
- `editor/tree.js`: 6.1 built (list node "Routes"); `EDITOR_INDEX.md` change proposed to the Architect (report).
- `world/route-scenes.js` (new, Lab only): the console scene `wt_route`.
- D: `media/make.js` (Download through `claude.use("downloads")`), `media/model.js` (the model's Reconstruction label avoids the names),
  `tests/test12b.js` [ready] to call 117 b.
- Tests: `tests/test12u.js` (Node: planner and route record, MUTATE), `tests/test12v.js` (the runner by real taps, MUTATE).

## Steps
- [x] A1 route record + automatic tour (route-plan.js, D.wall.routes, cards on the stand-ins)
- [x] A2 planner + stop trim (Quick, Classic)
- [x] B  runner: stops via the world tour (budget, entry, exit), links (pointer, walk, balloon), card at each stop, end, jump
- [x] C  Experiences › 6.1 Routes, Explore › Tours row
- [x] D1 Download via downloads; D2 model label avoid; D3 test12b [ready]
- [x] E1 test12u (Node) + MUTATE; E2 wt_route scene; E3 test12v + MUTATE; reruns alone (test12v, test12p x2, test12q, test12r, test12t, test11l)
- [x] E4 print p100/cap/route_link.png; E5 new lines registered
- [x] maps (PROTOTYPE_STRUCTURE, STATE_MAP, SCREENS_MAP, tests/README), merge plan "P10.0 done", this tracker

## Results
- build at 0 (every check). Node: test12u 16/16, MUTATE order / show / cut / pace each red. test12b's Node part ([ready], [still]) green,
  MUTATE ready / still red.
- Console: wt_route PASS (21 s).
- Look: p100/look/s1-s6 (the stop, the link's docked pointer, the list, Explore); fixed: the pointer's lead over the name (was one cut
  line), the list's panel inside the phone, the pill off the model and its label, the model's label hidden off the screen, Azu off
  the edge pointers.
- Tests alone: test12v 23/0 (twice), MUTATE budget / pointer / walk / jump each red alone (link red in MUTATE=1); test12t green with
  [download] (MUTATE download red); test12p green x3 (one earlier red on tw_away's timing, then green twice); test12q green (its [lines]
  held to every place a tour plays on); test12r green (an earlier [flip] red did not repeat); test11l re-recorded (#away, #tapbtns) and
  green; test10x, test10y green.
- test12b: [ready] (tree, call 117 b) green; [records] and the page's [ready] red at HEAD too (a copy of 6dab30b on 8644: P9.2-P9.3's
  data, not this round's); [label] pointer vs the model's band fixed in world/pointing.js.
- Print: p100/cap/route_link.png.

