# Plan tracker: Lab round P4.1 (W's world on the effects foundation)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P4.1". HEAD 1e15a3a. No git writes.
Scratch: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p41\`.
Port 8642 is not mine (pid 15400): untouched.

## The plan (short)
- **The wall's places** (`world/places.js`, new; Unity `WallConfigData`): W's panorama is the authored wall (call 14, SCREENS_MAP
  decision 1): `D.wall.pois` (W's six places: pos, category, level, status, world.shapes in wall px, world.onWall uses), the
  Ribeira Palace placed on it with B's card, `D.wall.levels`, `D.wall.cats` (Color32), `D.wall.statusLevels`. The picture
  `assets/wall/lisbon_1755.jpg` (from W's PANORAMA data URI). `WALLS.lisbon` = the panorama as a Lab wall; its B points (u, v)
  derived from `D.wall.pois` (one list). Default wall stays Ribeira this round (decision D1).
- **Geometry** (`world/geometry.js`, new, pure): W's 04 + 05's corner rounding (`wallShape`, offset, slice, window, pointAt, length,
  bbox, `wallRound`).
- **The world layer** (`world/world.js`, new): one canvas over the camera picture, placed by `camGeom`, one frame loop that sleeps
  when nothing moves or the wall is not seen; regions and points drawn with their looks **through `effectResolve`** (pick chain:
  shape › place › level › `D.effects.picks`); W's drawing (05 regions, 33 point marker, labels) with art colours as Color32 data and
  the label chip on tokens; a tap on the wall hits a place (point radius or region polygon) -> On tap.
- **Wall Life** (`world/wall-life.js`, new): W's 08 drawings (repaint, flat, hinged, agent, particles, guest) playing the wall's uses
  (`D.wall.onWall` + each place's `world.onWall`), each resolved; the director (`EffectDirector`): `D.app.effectPolicy` (1 showcase,
  3 loops in view); the gate's still form hides / stills.
- **On tap** (`world/on-tap.js` + `.css`, new): the place's On-tap look (resolved): focus (ring, pulse, spotlight), tag (label,
  chip, card, immersive, panel) on the panel component, the quick buttons (iconButton: Story, Tour, Ask) radial / capsule / in tag /
  dock / tiles, the sheet peek / half; Story -> `doAction("card", id)`.
- **Input**: B's drag / pinch / wheel on the camera (world/wall.js) kept; the tap on a place added.
- **Effects**: `effectWallUses()` (wall + places) for the budget check and the director; structure check counts `D.effects.looks`
  / `effectLook(s)` reads outside the resolver's homes too.
- **Editor rows** (kit only): 2.4 Markers: the wall's default point / region / marker effect picks + the point and region looks read
  only with Used by (W's drawing); 2.2 levels' picks; 3.1 The wall: On the wall (its uses: look, intensity, cue) + Budget meter;
  3.3.3 Marker look of the open place (point, region, On-tap picks); 3.3.5 its On the wall; 1.3 On tap: the default layout. Each
  with its demo (▶) and the self-test's signature.
- **Ride-alongs**: knob labels declared with the knobs (`EFFECT_KINDS[k].labels`), looks.js reads them (and in the forms); the
  Show less audits in test9se, test9sc (test9s.js part c), test11t judge the words by their own text (as test11v).
- **Tests**: `tests/test11w.js` [draw] [life] [tap] [labels] [regress] (W's regress checks ported) + MUTATE; reruns test9se,
  test9sc, test11t, test11v, test10z, test8j; self-tests every tab bad=0.
- **Docs**: EDITOR_INDEX v2.5.0, PROTOTYPE_STRUCTURE, README (tests), STATE_MAP rows, merge plan "P4.1 done" (call 52), tracker.

## Steps (status: built, looked at, tested; see the round report)
1. [x] Assets + places data + geometry + world layer (regions, points) + tap hit -> build 0
2. [x] On tap + Story -> card
3. [x] Wall Life + director + gate
4. [x] Structure check tightening + effectWallUses
5. [x] Editor rows + demos + self-test signatures
6. [x] Ride-alongs (labels, audits)
7. [x] Look: captures (Premium / Playful x light / dark, Reduced, Calm), W's own capture beside
8. [x] test11w + mutations; reruns; self-tests
9. [x] Docs

## Notes
- test11w: 28 checks green; MUTATE=1: 10 red across all five sections.
- Reruns alone: test11v ALL PASS (85 s), test9se ALL PASS (Show less judged by its own tap area and the tip's words by their text,
  tests/g15lib.js), test9sc ALL PASS (258 s), test11t ALL PASS (its [less] judged by the control's own extents), test10z,
  test8j, test8v (the third wall), test10x, test10y (the places in the POI list) ALL PASS.
- Self-tests: card 700 / 80, guide 98 / 1281, places-to-exp 2719 / 1030, bad 0 (after two fixes: the world's offscreen canvases
  kept, not one per frame; the texts walk leaves the Lisbon wall first; the signature covers every marker and On-tap look).
