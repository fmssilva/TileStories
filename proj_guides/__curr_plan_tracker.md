# Plan tracker: Lab round P8.1 (Azu's placement gestures: lean on the screen's edge, sit on a block's edge, hop over a block; test9e)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P8.1". HEAD b2e21bb briefs it. `_3.9` §4, §6-§8 P8.1; calls 89-94.
Scratch: `...scratchpad\p81\`. Runs one at a time (free memory > 3 GB, CPU < 40 % before each). No git writes. Server 8642 stays up.
Out: the Gesture row, the Secret, celebrate, shrug (P8.2); the Request step, the ladder (P8.3); voice; Unity; the FULL tier.

## Audit (on disk, HEAD)
- `gdSolve` (`guidance/present.js:149`): 4 places for Azu beside a target (right, left, above, below) x 4 bubble sides; the phone's edge
  costs x20 (`bounds`), words 500 + area x6; Azu's word cost is its BOX, not its figure.
- `besideWords` (`guide/dock.js:398`): the tour's figure is fixed at `right:8px` (56 x 64 box); only its height is searched.
- The peek (`mascot/peek.js`): a 70 x 52 box at the block's top edge - 52, right - 92: fixed x, so Azu stands over the block above's
  words (`p80b/cap/after_peek.png`: "ask anything any time").
- test9e 46/2 (probe `p81/cap/before_tip_own.png`): Tap a marker at the own pan, Azu right of the Ribeira Palace's marker: its BOX
  bottom 467 sits 0.11 px into the marker's name (top 466.89) = 2.7 px²; the solver's unrounded A (466.88) said 0; its FIGURE's
  pixels end at 459.75 (7 px clear). Same case: no side free for the bubble (the edge right, the marker left) -> above the head.
- The hops: `gdArcFrames` (a fixed 40-70 px arc, whatever lies under it), `moveMascot` (a CSS class hop, flat).
- `#ph` clips (overflow hidden, 390 x 844): a figure past the edge is cut by the phone (Unity: the screen's RectMask).

## Architecture (where it lives)
- Options: (1) each placer grows its own edge / sit / hop code (dock.js and present.js: two copies of the same geometry); (2) one new
  module `mascot/placement.js`: the placement gestures' geometry, pure where it can be (the edge place's box, the sit spot on a block's
  top edge, the hop's arc that clears what lies between), read by both placers and the peek; (3) put the geometry in the gesture
  records (`gestures.js`: data mixed with layout code). Chosen (2): one home per rule, both placers call it, the records stay data.
- `mascot/gestures.js`: three new records (Placement family): `edge` (Lean on the edge), `sit` (Sit on a block's edge), `hop`
  (Hop over a block), each with o / calm / reduced / still / budget / unity; `core/effects.js` gesture kind's knobs list grows.
- `mascot/azu3d.js`: the stance from code after the mixer (the root's yaw, the body bone's lean, the head turned in; the hop's crouch,
  air, land), read from the host's `data-az-place` (edge-left/right, sit, hop) through the director; the front arm drawn in front for
  the sit (a second pass of the `*ArmFront` mesh into its own canvas: Unity's two culling-mask cameras, `_3.7` §4).
- `guidance/present.js`: `gdSolve` + edge candidates; Azu's word cost on its figure (pixels that show, clipped to the phone), its
  place rounded to whole px before it is costed; the tip's hop through `placement.js`'s arc.
- `guide/dock.js`: `besideWords` -> a place {y, at: beside | edge-right | sit | edge-left}; `moveMascot` / `azuPlace` apply it; a
  change of side hops over the block between.
- `mascot/peek.js`: the peek at `placement.js`'s sit spot (no spot: no peek).
- `guidance/scenes.js`'s `gdOverWords`: the figure as shown (the rule's own measure), the bubble's box.
- `editor/guide-gestures.js`: the three records in 7.1 › Gestures with their ▶ (each moves the guide's Azu to its case) and marks.
- Editor index: no new node (7.1 › Gestures holds them). Index changes go in the report.

## Implementation (how)
- Edge lean: the box placed so a named share of the figure stays in the phone (`GESTURE edge.o.in_view`), level with the target or
  above / below it; its bubble inward beside the head; cost = the in-view part only (the part past the edge costs nothing), + a reach
  cost (distance past 120 px from the target), + an order cost after right / left. Variants (a) back to the edge / (b) belly in: one
  knob `o.facing` (back / belly), default after the look.
- Sit: one rule for the peek and the tour: points along the block's top edge, the figure's visible part (above the edge) plus the
  front arm (below it) measured by their opaque pixels, none over text; the nearest free one to the right end; none -> not offered.
- Hop over: one arc, its apex raised until the figure's bottom clears the top of every block / word / marker box between (+ headroom:
  Lively 18 px, Calm 6 px); the pose crouch / air / land by phase; Reduce Motion: a fade out and in (the travel kind's reduced form).
- Director: each is a Placement gesture (plays while reading; never blocks); a placer asks `gesturePlay(id,{why})` when it picks one.

## Steps
- [x] 1. `mascot/placement.js` + the stance in `azu3d.js`; capture both variants (explorer, soldier; both edges); measure the share.
- [x] 2. Edge candidates in `gdSolve` (+ figure word cost, rounded place) and in `besideWords`; the Torreão case; test9e's case.
- [x] 3. Sit: the spot rule, the peek on it, the tour's sit, the front arm; captures before / after.
- [x] 4. Hop over: the arc, the pose, Calm, Reduce Motion, in both placers; a 6-frame strip with the path.
- [x] 5. Records, director, 7.1 › Gestures (▶ cases, marks), Unity keys.
- [x] 6. Captures: the edge sheet (a | b), the sit, the hop strip; judged and tuned.
- [x] 7. Tests: `tests/test12l.js` [edge] [sit] [hop] [editor] + MUTATE; test9x [tap here] at the own pan; test12k's five -> eight.
- [x] 8. Runs, each alone: test12l (+MUTATE), test9x, test9e, test9da, test12k; the full self-test once (time, peaks).
- [x] 9. Docs: PROTOTYPE_STRUCTURE, tests/README, `_3.9` §1/§8, the merge plan's "P8.1 done", this tracker; the report.

## Notes (as built)
- Step 1: the stance tuned by eye: a root tilt toward the edge (tilt_deg 10, "the shoulder on the glass") read as leaning, the side-on
  turn alone read as cut off; in_view 0.65 of the frontal figure -> 0.38-0.62 of the side-on figure measured on the prints.
- Step 2: `AZ_EDGE_COST` 61: wins at the own pan (the old best 68: the bubble above the head), loses at 0.5 (60: above, the bubble beside).
- Step 3: the sit's front arm (a second render pass) NOT built: the body is clipped at the edge, so it reads as peeking, not sitting.
  Pictures are obstacles too (the guide block's icon). The peek's Quick facts case now finds no free point: no peek.
- Step 4: the hop holds x for its first and last fifth (up in its column, across, down); the tour's obstacle is the told block only;
  the wall's are the markers and names. A 205 px arc on the wall's own pan (over the Ribeira Palace's marker on the way up).
