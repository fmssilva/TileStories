# Plan tracker: Lab round 80 → 100 % · The map, part 2 (calls 178, 219, 220; `_4.11` §8.3)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- 80 → 100 % · The map, part 2". Scratch: `...scratchpad\m100b\` (print
`m100b\cap\map100b.png`; outputs `m100b\out\`). One heavy run at a time (the `HEAVY_RUNNING` lock, holder `m100b-builder`; stop a batch
by killing its process tree). No git writes. 8642 stays up (stop 8644 by its port's process). Do not touch `__cond.md`, `IPCE/`,
`___todo.md`, `__night_diary.md`, `.secrets`. Media $0 (public domain or CC0 only, 1-2 drafts, the record names source and licence;
Overpass and Wikidata keyless; the S1 sounds from `scratchpad\fs\`, never Freesound itself). No size or performance work, no Unity code.
Order: 0, 1, 2, 3, then the reruns. If long: finish 0 and 1, hand off 2 and 3 here. The core tier is not due.

## Handoff carried from the previous round (80 → 100 % · The map and the card's today, part 1)
- HANDED OFF (the next sub-step was 3a): 3 (Today's city's polish, the rise, the old plans, M16), 4 (the Editor's georeference) and
  5 (bin c: test8p, test11a, test12h, test13o). Item 219's review adds step 0: the palace's one true today (call 220), no offer over an
  answer, S1's beds.
- (Unity / historian / account) as listed in `_4.11` §8.3.

## Steps
- [x] plan: read the rules, the maps (the structure's and the index's map rows, by grep: both files are about 0.5 MB), the code; build at 0 (m100b/build0.txt)
- [x] 0a the palace's today is the Praça do Comércio (Wikidata Q999002's spot) everywhere; the OSM fixture gains the strip east to it (one keyless Overpass query, m100b/osm_east_*.py; footprints hero/H8/source/osm_buildings_east.json); the static maps redrawn (the city map to the Praça and the river south, no street names; the palace's window round the Praça; Fun's dark treasure form); the wall holds a spot past the painting at its edge with an arrow and "0.7 km east" (`geoBakeEdge`, `mlSpotEdge`, the sticker taken); the demo-only spots listed in `_4.11` §8.3
- [x] 0b no ambient offer over an answer (`answerOpen` in `askFree` and `ambFree`): it waits, then comes once the answer closes
- [x] 0c S1's beds: `D.wall.daySounds` (dawn birds; the night watchman composed: crickets + steps then hand bell now and then), 3.1 › The day rows with a demo, five media records from fs/picked.json (CC0, Freesound)
- [x] 1a Today's city: Expert's street names (`csStreets`, short forms, never under a pin) and scale bar, the search's filters on the pins and rows, Show me on the wall flies (Calm and RM cut)
- [x] 1b the route's line over a casing, Fun's treasure trail to an X, the dark treasure form, Fun's chalk lines (Library 5.2 › Map layer looks › Chalk lines: Off · For Fun · Always)
- [x] 1c the rise: Fun's pop and soft tick, Expert's heights on tap (`world/geo-heights-lab.js` from `hero/scripts/m6_heights.py`), the sources line
- [ ] 1d the old plans: NOT BUILT (handed off): the 1756-58 plan covers the Baixa, past the Lab painting's east end; Tinoco's 1650 plan needs a public-domain scan and hand-marked control points, then the drape
- [~] 1e M16: three Where today questions, Warm/Cold then Warmer/Colder with Expert's metres off, Expert's drag; the bank's Add a spot handed off with 2a (a spot is picked on a map)
- [ ] 2a-2d the Editor's georeference: NOT BUILT (handed off; the brief's rule: finish 0 and 1, hand off 2 and 3)
- [~] 3 bin (c) reds rerun alone, not fixed (handed off): test8p 3 fails, test11a 1, test12h 1, test13o 11 (as in `_4.11` §8.12); red ones 0-2 touched fixed: test15c, 14h, 14i and geo_spots / geo_go (stale by call 220)
- [x] test15d (new, 11 checks + no page errors, 137 s) green alone; MUTATE=1: 10 red; reruns alone (m100b/rr, rr2): 15c, 14h, 14i, 14s, 14x, 15a, 15b, 10x, 10y green; test9x waits for the render of 36 new lines
- [x] print m100b/cap/map100b.png (m100b/pr_print.js + compose.py); weak: the wall's edge words sit away from the arrow (the sticker takes the room); the route's lines thickened after the print
- [x] docs: PROTOTYPE_STRUCTURE (rows + geo-heights-lab), tests/README (test15d), EDITOR_INDEX 2.35.0, `_4.11` ticks (§8.3, §8.2's S1), merge plan 221

## Notes
- the fixture's bake is unchanged by the east strip (89 streets, 457 points, 31 shore points, the same seven proposals: checked in Node)
- the palace's spot bakes past the right end (x 1115.7 of 640): its edge at x 640, 0.7 km east

## To 100 %
- HANDED OFF (the next sub-step is 2a): 1d (Tinoco's 1650 plan draped on the Lab section; the 1756-58 plan waits for a panel section showing the Baixa), 1e's bank Add a spot (with 2a), 2a-2d (the Editor's map picker, nudge and snapping, Wikidata proposals and the point proposer, the per-section fit, the 22 m panel's piecewise scale, the section blending), 3 (bin c: test8p, test11a, test12h, test13o; their state in m100b/rr).
