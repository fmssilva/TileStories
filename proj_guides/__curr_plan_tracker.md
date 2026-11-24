# Plan tracker: Lab round P8.2 (Azu's expression: the step's Gesture row, a tip's gesture, celebrate and shrug, the Secret line; the sit fixed)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P8.2". HEAD 1d48551 briefs it. `_3.9` §3-§5, §7, §8 P8.2; calls 89-96.
Scratch: `...scratchpad\p82\`. Runs one at a time (free memory > 3 GB, CPU < 40 % before each). No git writes. Server 8642 stays up;
HEAD's copy for "before" prints on 8644 (`%TEMP%\p82h`, a short path: the scratch path broke Windows' 260-character limit), stopped by its pid.
Out: the Request step, the ladder, the knock (P8.3); any voice render; Unity; the FULL tier.

## Audit (on disk, HEAD)
- The director (`mascot/director.js`): one Expression gesture in play by rank (think 3 > point 2 > wave 1); the tour asks `point` every
  frame (`guide/dock.js` pointAt), so an author's wave would always lose to the tour's point; "the visitor reads" counts a tip's or an
  answer's own words, so a tip's gesture or a shrug with its answer would always be skipped.
- The clip for a gesture: `az3dWant` names think / point / wave only; Reduce Motion holds a clip's first frame (`mixer.setTime(0)`).
- A step's mood: `mascot/face.js` (`gstep.first`, `st.mood`); a step's line: `st.text`; read-along words: `markWord.after` (k, the
  step's words `G.words`); the step's end: `tourStep.ended`.
- A tip's rows: `guidance/editor.js` `gdTipForm` Show group (note "Mood, clip and sound: off by default"); shown: `gdPresent` ->
  `gdPlacedWhen` -> `gdTip.placed`.
- Right answers today: the quiz finale `gdQuizAns` (right: `azReact("r-jump")`), Guess the year `gdGuessReact` (band 1: r-jump),
  Find it `gdFindFound` (r-jump), the treasure `camera-ask.js` (hunt.found); "don't know": Ask's `guide_not_found`; "not here": Ask
  about the view's `cam_none`.
- The sit (`mascot/peek.js` azSitOn): the edge is `gdPR(el).t`, the told element's box; at step 2 (b_fun) the element's top is 227.5,
  the card's painted surface 248 (`p82/cap/before_sit_1x.png`): ~20 px float. No front arm.
- The edge lean's `facing` knob (back / belly) in the record, `az3dStance` and 7.1's GS_KNOBS.

## Architecture (where it lives)
- Options: (1) each caller plays its own gesture (tour.js, present.js, ask.js each with its rules); (2) one module
  `mascot/expression.js`: the author's Expression uses (the step's Gesture row, a tip's gesture, the visitor-action hooks celebrate /
  shrug, the Secret line's play), each through the director, plus their passive mark (one function for both rows); (3) put the rows in
  `editor/guide-gestures.js` (Editor code mixed with play hooks). Chosen (2): one home for "where the author places an Expression
  gesture", the callers keep one line each; the rows join by the existing hooks (`gstep.first`, the tip form's Show group).
- Records (`mascot/gestures.js`): celebrate, shrug, whisper (Expression; whisper is the Secret line's, never picked in a row).
- Director: an author's gesture (`ctx.author`) comes before the automatic ones (the tour's point waits while it plays); a gesture that
  arrives with its words (`ctx.arrive`: a step's start, a tip shown, an answer, after the visitor's action) plays before they are read.
- Clips (`proj_guides/mascote/3d/rig_meshy.py`): `clips(name, arm, only)` keys only the named clips; `add_clips(name, names)` opens the
  model's .blend, keys them, exports, saves. The 7 clips untouched (checked on the GLB's accessors before / after).
- The Secret line: a step's `line: "secret"` (one per place: the second plays as a normal line, marked); its bubble = the bubble
  component's declared property `secret` (`components/talk.js`, tokens only).
- The sit: `azSurface(el)` (`mascot/placement.js`) the block's visible surface; the front arm a second pass (`azu3d.js`: the
  front-arm mesh alone into a second canvas in a box over the block, `.azsit-front`).
- Editor index: the Gesture row and the Secret kind on 3.3.8 Guide script (a step's rows); a tip's gesture on 7.4 (its item); the
  records on 7.1 Gestures. No new node.

## Steps
- [x] 1. E the sit: the surface, captures before/after (1x, 2x); the front arm pass; belly-in removed.
- [x] 2. C clips in Blender (celebrate, shrug, whisper) for the 5 models; the 7 old clips byte-checked; records; az3dWant general; still_t.
- [x] 3. Director: author first, arrive; `mascot/expression.js`: the step's Gesture row (start / end / a word tapped), the tip's gesture, the marks.
- [x] 4. Hooks: celebrate (quiz right, close guess, Find it found, treasure found), shrug (not found, nothing in view).
- [x] 5. D the Secret line: the step's kind, the psst bubble (component prop), whisper clip, one a place + mark; the voices' table.
- [x] 6. Captures: strips (explorer, soldier), psst vs normal (Premium/Playful x light/dark x EN/PT), the sit, the Editor rows.
- [x] 7. tests/test12m.js [row] [tip] [clips] [secret] [sit] + MUTATE; test12l, test12k, test9x, test9e alone; the full self-test once.
- [x] 8. Docs: PROTOTYPE_STRUCTURE, tests/README, STATE_MAP, COMPONENT_MAP, _3.9 §1/§8, the merge plan's "P8.2 done", this tracker.

## Notes (as built)
- Step 1: the surface found 20 px under the element's top at step 2 (227.5 -> 248); the sit box 52 -> 44 px tall (the edge at ~62 % of
  the figure, its chest) so the arms of the new sit clip rest over the edge, the front arm drawn again in front.
- Step 2: the 7 old clips' keyframes hashed identical before/after on all five GLBs (scratchpad p82/glbclips.py). Found and fixed: three.js
  writes a bone only when its value changes, and azu3d.js reset head/body to rest each frame, so a held pose (a still form, a frozen
  frame, listen's tilt) lost its head and body after one frame; now restored to the clip's value after each render. A clip played
  once and finished stays paused: a held time unpauses it.
- Step 3: the step's run starts at runStep.before (a voiceless line can say its words before runStep returns).
- Step 5: the psst bubble is a short cue ("Psst… Just between us…"); the line's words stay in the panel (one place, read-along).
- tests: a stopped tour's next step fires 700 ms after its last line even into a new tour started meanwhile (tour.js, not changed).
