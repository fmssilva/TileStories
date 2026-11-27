# Plan tracker: Lab round P10.7e (search everywhere: games, the mic and Ask, Explore merged with its filters, the removals; calls 141, 150, 158, 159)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.7e". Scratch: `...scratchpad\p107e\` (print `p107e\cap\find.png`). One heavy
run at a time (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %; from 23:30 the Architect's FULL tier holds it ~4 h: build and
Node only). No git writes. 8642 stays up. New voice lines registered only. No self-test, no core / FULL tier. Do not edit `_4.6*`, `_4.7*`.
**Changed by the Architect mid-round:** the binary audio banks fold-in is DROPPED (no edits to pack.py, publish.py, voice.js's packs); only
the Ryan · Duarte set is rendered from now on (a test needing every Azure set is scoped to it, named in the report).

## Where it lives (decisions)
- **Games hide their answers** (S8): `findQuery` (world/find-plan.js) also counts the hidden entries the words match (`res.hid`); the hunt
  (world/wall-hunt.js) and the quest (world/wall-quest.js) answer `find.hidden` with their finds' tags while they play; find.js shows the
  hint row (`pick:"hint"`) in their place; a tap answers `find.hint` (the hunt's `huntHint`: the ladder's next rung), nothing found.
  2.6 › What it finds defaults to Everything. A detail found outside a game opens its own docked card (world/on-tap.js `tapDetailOpen`:
  the crop, A detail · its section, its Reader line, Show me: the camera turns to it and it glints; no ♥).
- **The mic fills the field** (S9): the field's mic (both hosts; 2.6 › Voice: Fills the field / Opens Ask / Off); `findMic` (world/find.js)
  over the browser's recogniser, its interim words typed into the field; with none (or `LAB.noMic`), the Lab's stand-in
  (phone/lab-mic.js, LAB ONLY): a plain block of three phrases to "say", each filling the field word by word.
- **Ask** (S9, `_4.6.1` §9): pure `world/ask-plan.js` (new: `askMinutes(q)` EN/PT time phrases, `askPlaces(inView, max)`); camera-ask's
  route chip and a typed time phrase offline: "Add N places to my list?" → My list (+ the target's nearest notch, `P.routeTime.mine`) →
  Go (`mineGoList`, the planner's order); a time phrase during a route sets the time left (`vtSetTarget`, nearest notch); the agent's
  `make_route` becomes `list_add` (same `askListAdd`); `G.cam.route` and the numbered pins go.
- **Explore merged** (S4, S11, `_4.7` §6.6): sections My list (Go) · Places by section · Tours · Games; the field with the same rows and
  chips; a Filters button opening the filter sheet (categories main+Also, interests, the 1755 fate Lost · Damaged · Survived; several at
  once, counts); one reader `facetFilter(p, f)` (find-plan.js) used by the finder, `findCatOk` (markers, pointers, the maps) and Explore;
  `placeFate(p)` (places.js, the condition scale's ends); state `ui.findFilter {cats, ints, fates, sec}`.
- **The removals** counted by check_structure.js (`removed`: G.cam.route, mainLenses, xpMatch, routeStopTrim, routeFit, routeLate,
  ROUTE_PACE, rt_drop, make_route) at 0.
- **Make it a route** (6.1, author): the preview phone's My list → a new written route (`routeCopyStops`), one Undo step.
- Fold-ins: the list pill's heart; Playful's "A bit more" on one line; Text L's last line; test9x [name] ({name}, "the guide") and
  [voice] (9000 lines); the wake band (route-lead.js: held anywhere in the view's central vertical band).

## Steps (brief order: fold-ins, 1, 3, 4, 2, 5, 6, 7, tests)
- [x] F fold-ins (pill, A bit more, text L line, test9x name + voice fixture, wake band)
- [x] 1 games hide answers + hint row + detail card with Show me + Everything
- [x] 3 Ask: ask-plan.js, list_add, the route chip, time phrases
- [x] 4 Explore merged + filter sheet + facetFilter
- [x] 2 the mic + Lab stand-in
- [x] 5 removals + structure counts
- [x] 6 Make it a route (6.1)
- [x] 7 new lines registered
- [x] tests: Node test13u; scenes fs_game, fs_ask, fs_explore, fs_wake; feature file test13v x2 + MUTATE; regressions alone
- [x] print p107e/cap/find.png; docs (PROTOTYPE_STRUCTURE, STATE_MAP, tests/README, EDITOR_INDEX); merge plan item 160; [x] report

Notes:
- Built and seen in probes (scratch p107e/cap): fs_game, fs_ask, fs_explore, fs_wake pass in the console (long wall).
- test13u (Node) 16/0, each of its 8 MUTATEs red. test13k, test13m moved to the new names (facetFilter, findFacetCounts, the hidden rule).
- Decisions: the fates' keys fate_lost / fate_damaged / fate_survived (the lists check counts "lost" as a copy of a condition key); Ask
  offline offers the 3 places nearest the view (one place is often all a phone sees on the long wall); "only 30 more minutes" on the Lab
  wall keeps the top notch (3 places are about 8 min), so fs_ask also asks "only 3 more minutes" (moves down).
- Fold-in text L's clipped line: the time-left sheet sits above the dock now (vtSheetLift), seen in v_tl.
- Green alone: test13v 17/0 x3 (MUTATE=1 8 red), test13u 16/0, 13t 13s 13r 13n 13l 13k 13m 12v 11y 11x 8q 8t 8u; test9x 26/2 ([voice] until
  the 52 new lines are rendered). Print p107e/cap/find.png. Merge plan item 160.
