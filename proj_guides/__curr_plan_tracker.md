# Plan tracker: Lab round P8.0 (the gesture library and the director, procedural look-at and lean, the live 3D Azu in the tips, 7.1 › Gestures, the nav labels at 500)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P8.0". HEAD 063b3dd briefs it. Model: `_3.9_Azu_Alive_Study.md` §4-§8,
merge plan calls 85-91. Scratch: `...scratchpad\p80\`. Runs one at a time (free memory > 3 GB, CPU < 40 % before each). No git writes.
Out: P8.1-P8.4 (edge lean, sit, hop over, the Gesture row, the Secret, the ladder, the knock), new clips, voice renders, Unity, the FULL tier.

## Architecture (where it lives)
- Options weighed: (1) a gesture library of its own with its own gate; (2) gestures as one kind of the effects library (`EFFECT_KINDS.gesture`,
  home 7.1, motion kind "mascot", looks in `D.guide.gestures`), so `effectGate` / `effectResolve` give its Calm / Reduced form;
  (3) gestures as fields of each caller (the tour, the tips). Chosen: (2). It is smaller than (1) (no second gate), uniform with the effects
  (the same `calm`, `reduced`, `still`, `cost`, `cue`, `motion`, `o` knobs), the build's effects check checks every gesture, and Library ›
  Looks by kind lists it with its home. (3) scatters the budget rules.
- Files: `src/mascot/gestures.js` (the records, data + lookups; Node-loadable), `src/mascot/director.js` (`gestureMay`, `gesturePlay`,
  `gestureEnd`, `gestureCancel`, the reading signal, the touch, the events), `src/editor/guide-gestures.js` (7.1 › Gestures, like
  `editor/guide-voice.js`: Editor code out of the domain modules), `core/effects.js` (the kind), `mascot/azu3d.js` (look-at / lean, the hosts),
  `mascot/models.js` (each model's head and body bones, read from its GLB), `guide/dock.js` (the point through the director),
  `guidance/present.js` (`gdFigure` measures the live canvas), `editor/tree.js` (the foldout's place), `components/card.css` + `core/theme.js`
  (the nav label 500, the gap token). Motion: no new kind; "mascot" exists in `MOTION_KINDS` (play / play / still): the brief's premise is off.

## Implementation (how)
- Director: synchronous decision, one record per decision `{id, played, why, form, gain, at}` emitted as `gesture.decided` and kept in
  `G.gs.log`; one Expression gesture in play (priority think > point > wave, today's order: a higher one replaces, a lower one is skipped);
  Placement is the additive layer (it never blocks). The reading signal: guide words on screen that no voice says (a tour muted, a tip not
  spoken) or the visitor's own scroll / drag in the last 3 s. Touch: `pointerdown` on the phone cancels the Expression gesture in play and
  turns the head to the tap for 1.5 s. Gain: `guideLife()` Lively 1, Calm `D.guide.gestureGain` (size 0.6, often 0.5).
- Look-at: after `mixer.update`, the head and body bones are reset to their rest before the mixer, then a world-space delta (yaw about Y,
  pitch about X, lean about Z) is pre-multiplied in the parent's frame; eased (tau 0.18 s); Reduce Motion: set at once, kept until the target
  changes. Target -> angles: `atan2(dx, Z0)`, `atan2(-dy, Z0)` from the head's point on the phone (Z0 tuned by eye).

## Steps
- [x] S0 build at 0 at HEAD (`p80uild0.txt`); "before" captures taken from 8642 before any edit (the tree was HEAD; no 8644 needed): nav bar matrix, a tip on the wall.
- [x] A gestures.js + the effects kind + effects_check loads it; build at 0.
- [x] B director.js; callers: wave (startTour), point (dock.js pointAt), think (G.busy); events; reading; touch; gain.
- [x] C look-at and lean in azu3d.js; the bones per model; the 3D model row names them; captures (explorer, soldier: left, right, above, tap).
- [x] D the live 3D in `.azfab`; the hosts; `gdFigure` on the canvas; the `mascotStill()` table; captures (tip on the wall, before / after).
- [x] E 7.1 › Gestures (editor/guide-gestures.js, tree.js); passive signals; ▶ through the director (demo flag); captures.
- [x] F nav label 500, `--ts-navbar-gap` (8 px; closer -> `ts-navbar--tight`: the 13 floor, sides at space-1); before / after captures; `_4.1.7` Unity line.
- [x] T test12k 18/0 (MUTATE 13 red, every section); test9x 28/0 (MUTATE 14 red); the effects check red on a gesture without a still; test9da 353 s -> split: test9da 57/0 (245 s) + test9dd 11/0 (137 s); test10v 9/0, test10w 6/0, test11c 6/0; full self-test bad=0, ok=3055, 8.0 min, peaks 505/407/455/942 MB; test12k and test9x again after the last Editor change.
- [x] Close: merge plan "P8.0 done"; `_3.9` status words; PROTOTYPE_STRUCTURE rows; tests/README; LANG_MOTION_MAP; build at 0; nothing of mine running.
