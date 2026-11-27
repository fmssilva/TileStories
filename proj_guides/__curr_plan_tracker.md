# Plan tracker: Lab round P10.5 (sections, the hunt and the album by looking; calls 118 b/e, 132, 133; study `_4.5` C5, G1, G7, Q6, Q11)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.5". Scratch: `...scratchpad\p105\` (print `p105\cap\hunt.png`). One heavy run at
a time (`p105/heavy.sh`, `p105/runs.sh`: the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %). No git writes. 8642 stays up. No paid
generation: new lines registered only. No self-test, no core / FULL tier.

## Where it lives
- Part A: the 25 red files (logs `scratchpad\tri104\`), each stale (check updated, its call named) or real (code fixed); three read-only
  triage subagents (Opus medium) diagnosed groups ta / tb / tc, editing only test files; src fixes applied here.
- `world/zones.js` (new; pure + Editor; Unity `WallZone`, `WallSection`): `D.wall.zones` kinds section / find; `zonesCut(n)` (C5's arithmetic,
  each named from its places), `zoneSections()`, `zoneOf(x)`; Places › 3.2 Zones as a list node (each zone a row, opened: kind, shape, standing
  spot, find tag, Reader line); The wall's "Cut into N sections".
- `world/wall-hunt.js` + `.css` (new; Unity `WallHunt`, `FindRule`): `D.wall.games[]` kind hunt (automatic from the finds); the crop / riddle card,
  the ring hold 1.2 s or a tap, the hint ladder, pauses for Ask and a Solemn scene, RM no pulse, text L bigger crop; Play on the welcome, the ✦
  menu, Explore; the rest view's still list. Experiences › 6.0 the hunt's defaults (passive), 6.2 Games list node.
- `screen/album.js`: the sets from the sections, the detail stamp only by looking (`P.found` `zone:<id>`), "Hear the set's story"; You's
  "Places seen n of m" for Expert.
- `world/wall-strip.js`: the beads grouped into the sections' chapters.
- P10.4 marks: Azu off the palace label at the welcome; the smaller doors as buttons (`world/wall-welcome.*`).
- Tests: `tests/test13e.js` (Node, MUTATE), console scene `wt_hunt` (`world/route-scenes.js`), `tests/test13f.js` (feature, MUTATE).

## HANDOFF (the context was compacted during part A: per `__AI_worker.md` 2.4b no new code sub-step was started after it)
- Done: part A (verdicts in the final report and merge plan item 134). Part B not started: no zones, hunt, album, 6.0 / 6.2, marks or
  lines code exists yet. The tree builds at 0.
- Next sub-step: 5 (the two P10.4 marks), with "before" prints first. Notes gathered for it and for 1-2:
  - 5b: `world/wall-welcome.js` `wlToast` passes Play / Watch / Just look around as the message's `quiet` row (text buttons with dots,
    `components/messages.js`); make them buttons (e.g. kind "tonal", size s, the dots hidden in `.wl-doors`), the four looks and text L.
  - 5a: `world/world.js` `wallLabelsDraw` builds `obs` from the markers and `modelWallBoxes()`; add Azu's figure by the ✦ (its phone
    rect through `worldFromScreen`, in wall units) as an obstacle box while the welcome shows, so the palace label moves by the spot rule.
  - 1: the Lab wall's places on the 640 x 441.5 plane: hilltop_convent x149 (soon), arcaded_house x160 (soon), castle_hill 252,
    arched_gate 267, ribeira_palace 395, twin_tower_church 536, domed_church 579. Four equal bands read well (names from their places,
    cards first, soon places never blocking a set). `ROUTE_FLEX.section_m` 2.8 / `real_m` 22.5 and `rtSectionM()` already exist (C5: 8
    for the real wall). Album today: `screen/album.js` `D.app.album.sets` (hand-made W sets), `albumFind` on `card.opened`.
  - 2: finds checked by eye on `assets/wall/lisbon_1755.jpg` (plane units = px / 2): carriage (28,332)-(70,354); a stone cross twice
    (418,343)-(442,372) and (143,222)-(160,240): one find, two zones; small bell tower (145,128)-(166,152); procession (345,336)-(390,352);
    the fence in the water (310,398)-(385,422); domed tower (482,176)-(502,210); three walkers twice (405,398)-(435,418) and
    (130,333)-(160,348); a boatman (598,372)-(632,402). The crop: `tapPicture(null, box)` (`world/on-tap.js`). Find it's rule and
    timings: `guidance/present.js` `gdFind*` (ring radius phone width / 6, settled 1.2 s, hint 10 s, give up 20 s).

## Steps (brief order A, 5, 1, 2, 3, 4, 6, then the tests)
- [x] A part A: a verdict each (see the report); green alone but the files the report names
- [ ] 5 the two P10.4 marks (before prints first)
- [ ] 1 sections (zones, the cut, the strip's chapters, the sets, the standing spots, 3.2)
- [ ] 2 the hunt (finds, crop / riddle, ring hold, tap, ladder, Play, ✦, Explore, still list)
- [ ] 3 the album by looking (detail stamps, sets, the set's story, Expert's seen count)
- [ ] 4 6.0 and 6.2 minimal
- [ ] 6 new lines registered
- [ ] tests: test13e, wt_hunt, test13f (+ MUTATE, twice); test13d, 13c, 13b, 13a, 12z, 12y, 12v green alone
- [ ] print hunt.png; docs (PROTOTYPE_STRUCTURE, STATE_MAP, tests/README, EDITOR_INDEX changes in the report)
- [x] merge plan item 134 (part A done, part B handed off); PROTOTYPE_STRUCTURE: Wall Life's loopCap, the column's 416 px default
