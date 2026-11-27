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

## Part B plan (this session; the HANDOFF notes above stay true)
- **Where:** `world/zones.js` (new, after `world/route-ambient.js`): `D.wall.zones` (sections + finds), the pure cut (`zonesCut`,
  `zoneSectionOf`, `zoneSetsOf`, `zoneFinds`), Places › 3.1 "Cut into N sections" (part `wall:sections`), Places › 3.2 Zones as a list
  node (items `places:zones`, the open zone current, as POIs do), the sections drawn on the wall while 3.2 is open. `world/wall-hunt.js`
  + `.css` (new, after `screen/album.js`): `D.wall.games[]` (the automatic hunt), `HUNT_RULES` (code declarations: hold 1.2 s, tap, the
  ladder at x2 its times, the reward), the hunt card (crop / riddle), the ring hold (Find it's `gdFindR` / `gdFindC` / `.gdseek`), the tap
  on the wall, the ladder (Remind, Come closer + direction, Knock, I'll show you: Azu hops there), pauses (Ask, `solemn.now`), RM no
  pulse, text L bigger crop, Play / the ✦ / Explore, the rest view's still list; Experiences › 6.0 (part `exp:gamerules`, passive) and
  6.2 Games (list node, items `exp:games`; each find in place). `screen/album.js`: sets from the sections, detail stamps `zone:<id>`
  only from the hunt, "Hear the set's story", Expert's "Places seen n of m" in You. `world/wall-strip.js`: the sections' chapters.
- **Words:** a find's words (riddle, Expert's question, found line / explanation) and a section's story live on its zone (TAud, edited in
  place with kWords); the hunt's own lines in LABSTR (owner `exp:hunt`); voice lines registered by `world/wall-hunt.js` (vsSig gains the zones).
- **Marks:** 5a `wlAzuBoxes()` an obstacle in `wallLabelsDraw` while the welcome shows; 5b the three doors as outline buttons, no dots.
- **Tests:** `tests/test13e.js` (Node: cut, sets, hunt from finds, detail stamp only by looking; MUTATE), console `wt_hunt`
  (`world/route-scenes.js`), `tests/test13f.js` (feature, MUTATE, twice); test11y's album set check updated (sets are sections, call 118 b).

## Steps (brief order A, 5, 1, 2, 3, 4, 6, then the tests)
- [x] A part A: a verdict each (see the report); green alone but the files the report names
- [x] test8q: `AZ_SIT_TOUCH` 1 px (mascot/placement.js); test8q 14/0, MUTATE=touch red ([peek])
- [x] 5 the two P10.4 marks: `wlAzuBoxes()` (Azu at home and the doors toast) obstacles in `wallLabelsDraw` while the welcome shows (the palace label moves right, M); the three doors tonal S buttons, fit, wrapping, no dots (`wall-welcome.css`). Before / after: `p105/cap/before`, `p105/cap/after`. Open: text L, the label (181 px) has no free spot beside Azu: the least-covered spot is kept
- [x] 1 sections: `world/zone-plan.js` (pure) + `world/zones.js` (data, 3.1 `wall:sections`, 3.2 list node `places:zones`, the bands drawn while 3.2 is open); the strip's chapters (`wall-strip.js/.css`); the sets (album)
- [x] 2 the hunt: `world/wall-hunt.js` + `.css` (card, ring hold via gdFindR/C, tap, ladder x2, I'll show you, pauses, RM, text L, Play / ✦ / Explore `explore.secs`, still form); Lab-only zoom 2.2 and `cam.panRange` (world/wall.js camPanClamp) so every find reaches the ring
- [x] 3 the album: sets from sections, `albumLook` detail stamps, Hear the set's story, You's Places seen (Expert); test11y's set check to update
- [x] 4 6.0 `exp:gamerules` (passive), 6.2 list node `exp:games` / part `exp:game`
- [x] 6 lines: LABSTR `hunt_*`, `al_*`, `you_seen` (+ Expert TXAUD); find and story words on the zones; `voice.lines` in wall-hunt.js
- [x] tests: test13e 20/0 (MUTATE cut, sets, hunt, stamp each red); wt_hunt passes alone; test13f 15/0 pending its two clean runs; the final batch (`p105/batch.sh`, log `p105/logs/sum.fin.txt`): test13f x2, its 8 MUTATE, test8q MUTATE=touch, test13d-12v, test11y, test8u (24 scenes), every part A file
- [x] print `p105/cap/hunt.png` (frames `p105/prt/`, `p105/strip_*.js` for the strip); docs: PROTOTYPE_STRUCTURE, STATE_MAP, tests/README, `_4.5.1` §6 P10.5 ✓; EDITOR_INDEX changes go in the report
- [x] merge plan item 135; the voice lines counted (134, 8,633 characters); test9ea's NO DEMO fixed (every zone and game row has its demo); test11y sticker for Fun, test11x Explore's Games (stale)
- [x] merge plan item 134 (part A done, part B handed off); PROTOTYPE_STRUCTURE: Wall Life's loopCap, the column's 416 px default
