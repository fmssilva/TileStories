# Plan tracker: Lab round P8.0b (one mascot source: the 3D models; the 2.5D tile and the Tile of light removed; three small fixes)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P8.0b". HEAD b4e1df6 briefs it. Calls 92-93 of the merge plan.
Scratch: `...scratchpad\p80b\`. Runs one at a time (free memory > 3 GB, CPU < 40 % before each). No git writes.
Out: P8.1 (placement gestures), new gestures and clips, Unity, the FULL tier.

## Architecture (where it lives)
- Options weighed for the code the 2D files hold that the 3D still uses: (1) one renamed module for all of azu2d.js's kept parts;
  (2) each part at its lowest owner: the face, the play, the peek, the walk as their own mascot modules, `moveMascot` with the dock's
  placers; (3) fold them into `azu3d.js`. Chosen (2): domain-centric, each module one job; (1) keeps a grab-bag file, (3) makes the 3D
  renderer own guide behaviour it does not draw.
- New modules (at the MODULES / STYLES places of the files they leave, so every join runs in the same order):
  - `mascot/face.js`: the moods, the mouth by the letters (`azMouth(shape)` -> the model's visemes), Mouth / Moods rows, Solemn point,
    the step's mood (from azu2d.js);
  - `mascot/play.js` + `play.css`: pokes, tickle, fall, the moments and their props (`AZPROPS`, its DATA region with the props' palette),
    the taps on Azu, the bubble, Tap on the mascot / Liveliness / Try (from azu2d.js and azu2d.css);
  - `mascot/peek.js` + `peek.css`: the peek from behind a block (from azu-gl.js / .css);
  - `mascot/walk.js` + `walk.css`: the walk to the wall, Walks to the wall, the Try row (peek, walk, think) (from azu-gl.js / .css);
  - `moveMascot` -> `guide/dock.js` beside `besideWords` / `azuPlace`.
- Deleted: `mascot/azu2d.js`, `azu2d.css`, `azu-gl.js`, `azu-gl.css`, `tile-styles.js`, `tile-styles.css`; the drawn arm `.marm`
  (dock, guide button, tips); `D.guide.azuStyle`, `azuGlaze`, `azuMotif`, `azuLight`, `azuShape`; `az3dOn`, `mascotIsModel`.
- Editor index: no node moves. 7.1 › Look loses Mascot source, Glaze, Pattern, Light, Corners, Preview (tree.js parts); the 7.1
  subtitle gains "gestures". EDITOR_INDEX §4.7's 7.1 Owns cell still says "characters, glaze, pattern, light, corners, model, preview":
  proposed to the Architect, not edited (brief).

## Implementation (how)
- The host's own drawing is the still (`mascotStill()`), everywhere: the tour's `.mascot`, the peek, the walker, the states loader;
  `az3dPlace` hides `.azstill` where the canvas goes, shows it again where it leaves. The `.light` host class -> `.live`.
- The reactions, the entrance, the pointing tilt: `:is(.azgl,.azstill)` (the canvas, else the still), never `svg`.
- The 1.1 Character column: the model per audience (`azCharOf` / `azCharSet` on `D.guide.azuModel`); scope declares only azuModel.
- The walk in Ask about the view: the condition was "Tile of light and Walks to the wall"; now "Walks to the wall" alone (the row works
  with the 3D model: a decision, reported).
- Mouth: `azMouth(shape)` calls `Azu3D.viseme` (the `azMouth.after` point goes: its only other joiner was the shader); mouth.js keeps
  the curves and the loudness on the morphs; the 2D blink, brows and drawn mouth go.
- B1: rows "When the mascot is Calm (liveliness)" and "At the motion level Calm" (+ ": turn / tilt / lean"); the angle: clamp(g*r, g*m)
  = g*clamp(r, m), one reduction; a comment says so and test12k checks Calm = 0.6 x Lively for a near and a far target.
- B2: find test12k's red check by repeated runs; wait for its own event (the Editor's draw settled, the foldout's toggle recorded).
- B3: tree.js 7.1 sub "... manner, moments and gestures".

## Steps
- [x] 0 Before captures (HEAD's build, tree unchanged, on 8642): peek, walk, guide figure fallback (models blocked), 7.1 top rows.
- [x] 1 Source: new modules, deletions, callers (states, tour, dock, guide-button, present, service, voice-live, mouth, size, models,
      azu3d, scope, gestures text, guide-gestures), CSS (person, focus, tour, guide-button, present, size, reactions, states), build.py
      lists, ratchet jsons; `python build.py` at 0.
- [x] 2 Look: after captures (same four), light and dark; fix.
- [x] 3 B1 + B3 (labels, comment, subtitle).
- [x] 4 Tests: each of the 20 files (+ test8k) kept / changed / deleted; README of tests; catalogue (`tests_baseline.json`).
- [x] 5 Runs: each changed file alone; test10x; test12k x5 through run_tests.js; the full self-test once.
- [x] 6 Words: Editor help, guides (_3.7, _3.9 §1, maps, README), merge plan "P8.0b done", this tracker.
- [x] 7 Grep acceptance (MASCOT, AzuGL, azu2d, azuStyle, "Tile of light") in src/ and the live docs; stop started processes; report.
