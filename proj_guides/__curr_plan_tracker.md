# Plan tracker: Lab round P9.1 (the wall acts; calls 110, 111)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P9.1". HEAD 7dabe69 briefs it. Study `_4.3` §4 (c) C1-C2, (d) D0-D3, §8.
Scratch: `...scratchpad\p91\`. Runs one at a time (free memory > 3 GB, CPU < 40 %, no stray node / Edge / bash test process). No git writes.
Server 8642 stays up; "before" captures from a `git archive` of HEAD on 8644 (stopped by its pid). No self-test this round. No renders.
Out: the gaiola's model, new sound effects, the portal / 360, D4's data overlay, fire and the tsunami, Unity, the FULL tier.

## Where it lives (PROTOTYPE_STRUCTURE: world/ owns the wall; one home per feature)
- `src/world/wall-moments.js` (new, pure; Unity `WorldMomentRule`, `WallSceneDefinition` + `WallSceneRule`): the step's world use for a
  visitor (`worldUsePlays`: Fun every one, Expert only "points at the content", Calm / RM the use's own form), the step's pick
  (`stepWorldPick`: its own, else its block's use at the start), the wall's scenes `D.wall.scenes` (the earthquake v0), `scenePlan`
  (offered or not and why, scope, length per visit length, version Expert / Fun, form full / calm / reduced, the parts' times, haptics),
  `sceneProblems` (forms, still, notice, minimum age, flashes under 3 a second, cost within the budget) run by `tools/effects_check.js`.
- `src/world/step-onwall.js` (new; Unity `GuideStep.worldUse` + `StepWorldUse`): the step's On the wall row (pick + when, beside
  Gesture, gstep.first; `st.onWall`, `st.onWallAt` like `st.gesture` / `gestureAt`), its run (start / word / end through the director),
  its passive marks; the uses' "Points at the content" row (Places › POI › On the wall).
- `src/world/wall-scene.js` + `.css` (new; Unity `WallScene` = a Timeline `PlayableDirector`, `WallSceneRunner`): the scene frame
  (offer as a Request with a choice on the ladder's times, Show me / Just tell me, the notice, Solemn, Reconstruction + How we know,
  Skip, lowered goes on in the rest view, ambient suspended, budget), the earthquake's drawing (the rumble: the wall's own copy shaken,
  feathered, decaying, dust from the rooflines; the cracks on the tile grid; the quiet in ash grey + its line; Fun's gentle version:
  tiles falling like cards, then the rebuilding line with the gaiola's labelled placeholder; Calm's four stills; RM's cuts / 0.2 s),
  haptics (`feedback("rumble")`, the preview bar's pulse), the music ducked; Places › The wall › On the wall's scene foldout.
- Edits at their owners: `world/world-tour.js` (A2 close + string, A3 the dock, A5 Azu's side, A6 the tip, `world.told`, look-back
  lines registered and said), `world/world.js` (A1 the spotlight: dims, `world.drawUnder`), `world/wall-life.js` (A1 pauses, A4
  avoidance, the cue moments `lifeFire`, the ship sprite, the scene's suspension), `world/world-stage.js` (D the flip tile),
  `world/tour-stage.js` (a kind's `fall`), `blocks/registry.js` (inline's flip stage), `world/places.js` (the palace's tile part, the
  river front path, the ships use), `core/effects.js` (the ships look, the budget 15 PROPOSED), `editor/world-rows.js` (1.5's During
  a tour row, the scene in 3.1, Points at the content), `guide/tour.js` (`stepText.answer`), `mascot/attention.js` (`stepAsk.answer`),
  `mascot/face.js` (Solemn while a scene plays), `phone/feedback.js` (the rumble event), `guide/tour.js` steps g3 / g7 picks,
  `core/words.js`, `world/tour-scenes.js` (five scenes), `build.py`, `tools/effects_check.js`.

## Editor rows (index nodes)
- App › 1.5 Policy › What plays at once: During a tour: the rest of the wall (Dimmed / As is).
- Places › 3.1 The wall › On the wall: the scene's foldout (scope, length per visit length, notice, minimum age, haptics under RM,
  its parts with their forms, Reconstruction, How we know, Solemn read only).
- Places › 3.3.5 On the wall: each use's Points at the content.
- Places › 3.3.8 Guide script › a step: On the wall (pick + when + the word), beside Gesture.
- Detail Card › 4.3 Blocks › Inline › In the world (from the registry's declaration).

## Steps
- [x] A. Balloon fixes: spotlight + policy row; close + string; the dock pill; Wall Life avoidance; Azu on the balloon's side; the tip.
- [x] B. The step's On the wall row: rule, run, Editor row, the palace's ships at "river" (g3), the default at a block's start.
- [x] C. The scene frame + the earthquake v0 (Expert, Fun, Calm, RM; wall and Region), Editor foldout, build check.
- [x] D. The flip tile (inline's stage, the tile part, tap the tile, the Panel fallback).
- [x] E. Lines registered (EN, PT); export counts them.
- [x] G1. Console scenes tw_spot, tw_onwall, tw_quake, tw_quake_calm, tw_flip; look; the prints tw_sheet2, quake_sheet.
- [x] G2. Feature file test12q (MUTATE); test12o, test12p, test11l alone; test12q and test12p alone twice.
- [x] M. Maps, merge plan "P9.1 done", report.

## State
- Build at 0 at the start (21:14); at 0 after A-E.
- Console scenes pass from a probe: tw_spot, tw_onwall, tw_quake (48 s), tw_quake_calm (47 s), tw_flip.
- Design fixes after the looks: the balloon's candidates round the place's box (above it, Azu on the top ledge at its free end), the
  pointers step off the balloon, the spot's cut opaque, Azu's least-cover fallback, the ships to g4's "river" (g3's line is focus.js's),
  the tile on a whole cell of the panel's grid (D.wall.tiles), the ship rocking right of the name, the cracks a zigzag on the joints.
- test12q 26/0 alone (286 s, q16). test12p red after the first closing run: the flip step now the tile (call 111), the phone-up a
  tip (call 110 d): its checks moved to the new truth; [spring] / tw_leash red from the balloon hugging the screen's edge (the side-aligned
  candidates above the place): those candidates dropped (centred above, Azu under its end).
- Closing run final2 (one background script): test12q x2, test12p x2, test12o, test11l, the two MUTATEs, test11l's compare with HEAD,
  the export, tw_quake / tw_quake_calm from the console, the prints.
- Final: test12q 26/0 x2 (288, 289 s), test12p 25/0 x2, test12o 9/0, test11l 7/0 (re-recorded after the compare), MUTATE 12q 7 red / 12p 3 red, export 643 (+42), console quake scenes pass, prints in p91/cap.
