# Plan tracker: Lab round 80 → 100 % · The map, part 3 (calls 178, 222, 223; `_4.11` §8.3)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- 80 → 100 % · The map, part 3". Scratch: `...scratchpad\m100c\` (print
`m100c\cap\map100c.png`; outputs `m100c\out\`). One heavy run at a time (the `HEAVY_RUNNING` lock, holder `m100c-builder`; stop a batch
by killing its process tree). No git writes. 8642 stays up (stop 8644 by its port's process). Do not touch `__cond.md`, `IPCE/`,
`___todo.md`, `__night_diary.md`, `.secrets`, `keys.local.js`, `voicebench/.env`, `out-private`, `hero/scripts/__pycache__`. Media $0
(public domain or CC0 only, 1 draft, the record names source and licence; Overpass, Wikidata and Commons keyless; no Freesound). No size
or performance work, no Unity code. Order: 0, 1, 2, 3, then the reruns. If long: finish 0 and 1, hand off 2 and 3 here. Core tier not due.

## Handoff carried from the previous round (80 → 100 % · The map, part 2)
- HANDED OFF (the next sub-step was 2a): 1d (Tinoco's 1650 plan draped on the Lab section; the 1756-58 plan waits for a panel section
  showing the Baixa), 1e's bank Add a spot (with 2a), 2a-2d (the Editor's map picker, nudge and snapping, Wikidata proposals and the point
  proposer, the per-section fit, the 22 m panel's piecewise scale, the section blending), 3 (bin c: test8p, test11a, test12h, test13o;
  their state in m100b/rr). Item 222's review adds step 0 (the wall crowded with Today's city on).

## Plan (short)
- **0 the wall with Today's city** (`world/map-layers.js`, `world/geo-way.js`): the edge arrow's words reserved by the arrow first; You
  are here moves off them; a today label that does not fit the screen's band takes its short form (Expert: the name's short form, Fun: the
  stamp's short form), its full words on focus only; never clipped. Prints before/after, Expert and Fun, 390 px, text M and L.
- **1 the Editor's georeference** (new `world/geo-pick.js`: the map picker, snapping, nudge, proposals; data `world/geo-corners-lab.js`
  and `world/geo-wikidata-lab.js`, fixtures made once by keyless queries; the fit in `world/geo-plan.js`):
  - 1a Pick on the map: the static map `map_city_lab` with the pins (places' today spots, control points), a click picks, one Undo step;
    used by 3.1 › Georeference › a control point (On today's map) and 3.3.1 › Today (Pick on the map).
  - 1b M16's Add a spot: 3.1 › Questions › a Where today question › its spots (accordion) and + Add a spot (the picker; its name proposed
    from the nearest named feature).
  - 1c nudge (arrows, Shift 10x; one Undo step a burst) on the selected wall handle and the picker's spot; snapping on the map picker to a
    building's corner (OSM footprints) or a street's line (OSM streets), Alt for free.
  - 1d proposals: Wikidata by a place's name (fixture; Accept · Refuse); the point proposer (the painting's corners on the river's line,
    and the river's line every quarter: proposed points from the declared river ends).
  - 1e the fit: along the river per section (continuous piecewise line, knots at section joins, never backwards); the 22 m panel's
    piecewise scale (Node test on a synthetic many-section panel); the camera's blending tested on the Lab section split in two.
- **2 M8 Tinoco's 1650 plan** (BNP's 1853 lithograph, purl.pt/4503, public domain by age): one draft cut to the west, 8-12 control
  points marked by hand on it, the drape (`world/geo-oldmap.js`?) as a Map layer look (faint, "1650"), its record in `core/media.js`.
- **3 bin (c)**: test8p, test11a, test12h, test13o: fixed or stale expectation updated with the call.
- **Tests**: new test15e (browser: picker, Undo, Add a spot, nudge, snap, Wikidata, proposer, drape, step 0), test14h gains [along],
  [panel22], [blend] (Node); reruns alone: 15d, 15c, 14i, 14s, geo_* scenes, 14x, 10x, 10y, 9x; self-test -tabs places.

## Steps
- [x] plan: rules, maps (by grep), code read; build at 0 (m100c/build0.txt); Tinoco scan found (subagent, Sonnet medium: BNP purl.pt/4503, m100c/tinoco/)
- [x] 0 the wall's crowding: the phone's chrome over the wall is taken (`mlChromeBoxes`: the city bar, the pointers, the badge, You are here, the guide; the wall's names too via `world.labelChrome` + labelsPlace's hard obstacles); a spot's words try two lines, one line, its short form (Fun `ml_gone_short` "Was here!", `ml_part_short`; Expert the name without its article), else wait for focus; the edge arrow's words first, by the arrow (`kind:"edge"`), You are here moves over them (`gwHereAt(el)`, `ML.edgeRect`); pointers under the city bar and the badge (`pointersFit`). Prints m100c/cap/s0_before_sheet.png, s0_after_sheet.png
- [x] 1e the fit per section (`geoAlongFit`, `geoAlongB`, knots; `geoSectionsWords` on 3.1); test14h [along] [panel22] [blend] + MUTATE along, blend (Node green)
- [x] 1a-1d `world/geo-pick.js` + `editor/geo-pick.css`: the map picker (3.1 control point, 3.3.1 Today's Pick on the map, 3.1 Questions' spots and + Add a spot), snapping (`geoSnap`, `world/geo-corners-lab.js` 14,265 corners by `hero/scripts/geo_corners.py`), nudge (map 1/10 m, wall 1/10 units, a burst one Undo step), proposals (`geoWdProposals` from `world/geo-wikidata-lab.js`, `geoPointProposals`; Accept · Refuse, `D.wall.geo.refused`); a pick and a proposal are the Editor's own click step
- [x] 2 M8 Tinoco: `assets/tinoco_1650_plan.png` (hero/scripts/m8_tinoco.py from BNP purl.pt/4503), record `tinoco_1650` with 9 points (median 21 m), `geoOldFit`/`geoOldPx`, `world/geo-oldmap.js` (bake 40x28, the time accent over a halo), look `ml_oldmap` + use `ow_oldmap`, the bar's 1650 plan (Expert), 3.1's The old plans row; it reaches the painting from x 432 to 640
- [x] 3 bin (c): test13o green (stand-ins read as the study's blocks, each card's own; MUTATE=1 18 red); test8p green (P10.7e's route chip and list_add on Lisbon's wall, 33 words); test11a green (the Today Map drawn by the Media frame); test12h green (the card's top band; MUTATE=stage red)
- [x] step 0 follow-ups from the print: pointers under the badge wait hidden (`gwPtrUnder`); a handle's press never taps the place under it (`ui.geoPressAt`)
- [x] new test15e (11 checks + no page errors, 116 s; MUTATE=1: 9 red, MUTATE=oldmap red after the drawn-frame check)
- [x] print m100c/cap/map100c.png (m100c/pr_print.js + compose.py; before frames from s0.js TAG=before)
- [x] docs: PROTOTYPE_STRUCTURE (rows), tests/README (test15e, test14h, the four bin c lines), EDITOR_INDEX 2.36.0, `_4.11` §8.3 ticks and §8.12's four rows
- [x] reruns alone (m100c/rr/summary.txt, 10:12-10:35; then rr/t15d_2, t14i_2): test15e 12/12, 14h 13/13 (MUTATE=1: 13 red), 15d 12/12 (after its tap avoided the chrome), 15c 12/12, 14i 13/13 (after its six looks), 14s 9/9, 14x 5/5, 10x 40/40, 10y 37/37, 13o 22/22, 8p, 11a, 12h green; test9x 26 + 2 (the new line's render: ml_oldmap_line EN, PT); self-test -tabs places bad=742 (none of this round's rows)
- [x] merge plan 224 · final build at 0 (10:41) · report

## Notes
- Tinoco's plan reaches the painting from x ~430 to 640 only: the 1650 plan stops at the city's west edge (the Bairro Alto); the brief's "it covers it" holds for the painting's east end.
- Wikidata's search by name returns items worldwide (a São Paulo church in Malta): the 1 km rule keeps the right one; the Lab's Igreja de São Paulo is not in its first four (its point already has Q30939114).
- Edits by the Editor's click (a pick, a proposal) are one Undo step through the Editor's own click step (editor/shell.js); a keyboard burst makes its own (`gpBurst`).

## To 100 %
- The wall mark's snapping (to a painted corner): the Lab knows no geometry of the painting; the author's eye and the nudge (Unity: the Scene view's vertex snapping on the panel's mesh, if one is modelled).
- Wikidata live in the Editor (Unity's Editor window); the Lab reads the answers asked once.
- The 1756-58 plan: waits for the 22 m panel's Baixa section (Unity).
- The proposer's rings on the Lab's wall sit at the river line, under the action bar at the default zoom: seen in the Editor's list; a zoom-out demo would show them.
