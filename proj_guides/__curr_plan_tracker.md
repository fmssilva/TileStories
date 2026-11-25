# Plan tracker: Lab round P9.0 (the tour on the wall, v0; calls 106, 108)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P9.0". HEAD 8f1e833 briefs it. Study `_4.3_Tour_In_The_World_Study.md` §4 a, b, e, f, g, §8.
Scratch: `...scratchpad\p90\`. Runs one at a time (free memory > 3 GB, CPU < 40 %, no stray node / Edge / bash test process). No git writes.
Server 8642 stays up. Out: the earthquake and scenes, the step's On the wall row, the flip tile, voice renders, new models, Unity, FULL.
Provisional (shown on the print): Q6 (a) words in the balloon, 2 lines, the teleprompter at text L and up; Q10 (a) Azu on a ledge, edge lean when away.

## Where it lives (PROTOTYPE_STRUCTURE: world/ owns the wall; one home per feature)
- `src/world/balloon-leash.js` (pure, BalloonLeashRule): the leash in m from the standing spot's angle, the dead zone, the target on the
  wall plane clamped to the leash, the critically damped spring (Fun: one soft overshoot), the string's sag and thinning.
- `src/world/look-away.js` (pure, LookAwayRule): In view, Edging, Away, Lowered, Lost; a step needs the wall from its stage.
- `src/world/tour-stage.js` (pure, TourStageResolver): the stage ladder, a step's Where › its kind's declared default › Balloon, the
  missing part one stage quieter, the balloon size per stage.
- `src/world/world-tour.js` + `.css` (WorldTourController, TourBalloon, RestView): the tour on the wall, the balloon (the On tap tag's
  panel in its Playing state), the string, the spring loop, ⤢ to the card and Back to the wall, the end as What next?, Azu on the
  ledge and at the edge, the docked Bead, the rest view, the Rest button, the preview bar's Lower the phone; its Editor rows and demos.
- `src/world/world-stage.js`: the three kinds on the wall (Quick facts pinned with leader lines, Before / After on the wall, 3D standing).
- `src/world/tour-scenes.js` (Lab only): tw_start, tw_leash, tw_away, tw_lower, tw_card.
- Edits at their owners: `screen/router.js` (the tour action's stage), `guide/tour.js` (runStep asks `tour.onWall`), `guide/focus.js`
  (stepEl asks the stage's element), `guide/teleprompter.js` (In the balloon), `guide/dock.js` (the Mini's extra controls), `mascot/walk.js`
  (the walker's wall host kept for the tour), `mascot/azu3d.js` (look-at on the wall host), `blocks/registry.js` (each kind's stage),
  `world/places.js` (the palace's parts, the standing spot, the leash), `core/theme.js` + `editor/app-tab.js` (balloon tokens),
  `editor/tree.js` (placements), `core/words.js` (words), `build.py`.

## Editor rows (index nodes)
- Marker Config › 2.3 Labels and tags: part `tag:playing` (each tag look's Playing state).
- App › 1.2 Design system › Depth and motion: the balloon's tokens (read only, the table).
- App › 1.5 Policy: part `pol:comfort` (dead zone, grace, tilt, longest phone-up, Lowering the phone).
- Places › 3.1 The wall: part `wall:leash` (standing spot distance, the leash "1.2 m ≈ 25°").
- Guide › 7.2 The tour: foldout `gt:world` In the world (Where the tour plays, the size per stage); 7.1's Words during a tour + In the balloon.
- Detail Card › 4.3 Blocks › each kind: In the world row; Places › 3.3.8 Guide script: each step's Where row (passive line + pick).

## Steps
- [x] 0. Build at 0; reads; subagent maps (Editor rows, test8w, test9ea / test9ja).
- [x] 1. Pure rules + their Node test (`tests/test12o.js`).
- [x] A. The balloon (Playing state, three sizes, string, spring + leash, Mini controls, In the balloon, Editor rows).
- [x] B. Tour from On tap, ⤢ to the card, Back to the wall, the end, More in the card.
- [x] C. Three kinds staged; In the world rows; the step's Where row and fallback line.
- [x] D. Azu on the ledge, look and point, the edge lean when away, RM / Mascot Off.
- [x] E. LookAwayRule live: Away (Bead + arrow, the wait), Return (resumeAt), the rest view, Rest, Lower the phone, Comfort rows.
- [x] G1. Hand tests in the console (tw_*); look and the print `p90/cap/tw_sheet.png`.
- [x] G2. The world-tour feature file (`tests/test12p.js`) with MUTATE.
- [x] F1. test9ea cut (one row a foldout, `tests/test9e.js` PART 2). [x] F2. test8w [mouth]: stale check (a paused recorded line holds the mouth at rest every frame, mouth.js mouthHeld); the test stops the line. [x] F3. test9ja finger: two ~1 s WebGL starts (the card's inline 3D and 360 under SwiftShader) swallow the 1.65 s drag; the scene arms the cue once the card draws calmly (`gdScCalm`).
- [x] T. Runs alone: test12o, test12p, test8w, test9ea, test9ja, the On tap / card / tour files, test11l.
- [x] M. Maps, merge plan "P9.0 done", report.

## State
- Build at 0 at the start (16:25); at 0 after A-E.
- test12o 8/0 (MUTATE 6 red). The five console scenes pass from a probe (tw_start, tw_leash, tw_away, tw_lower, tw_card).
- Print v1 `p90/cap/tw_sheet_v1.png`; fixed after it: the docked Bead's arrow (an accent disc), Azu under the Bead, the end panel full width.
- Maps: PROTOTYPE_STRUCTURE (6 new modules, walk, teleprompter, tour, focus, router), tests/README (12o, 12p), STATE_MAP, LANG_MOTION_MAP, VOICE_MAP, COMPONENT_MAP.
- Runs alone (p90/rerun_final, p90/rerun_final2, p90/rerun_t8w): test12o 9/0 (MUTATE 7), test12p 24/0 176 s (MUTATE 3 + 8), test8w 17/0,
  test9ea 10/2 178 s, test9ja 49/1 685 s, test11x 30/0, test9da 57/0, test12n 25/0, test9z 22/0, test11l 7/0 (re-recorded: three named changes).
