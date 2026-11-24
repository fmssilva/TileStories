# Plan tracker: Lab round P8.3 (Azu's attention: the Request step, the insistence ladder per audience, the knock, "I'll show you", the idle variety; the Secret line's voice recipe, the stopped tour's timer)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P8.3". HEAD bc41f30 briefs it. `_3.9` §3-§8, calls 89-98.
Scratch: `...scratchpad\p83\`. Runs one at a time (free memory > 3 GB, CPU < 40 % before each). No git writes. Server 8642 stays up;
HEAD's copy for "before" prints on 8644 (a short %TEMP% path), stopped by its pid. Out: any voice render, new sounds, Unity, the FULL tier.

## Audit (on disk, HEAD)
- A step waits today only as `act: "try"` (`guide/person.js`: the coach, a 9 s timer, Insists 0-2 at Waits 5 s, `guide_nudge_*` lines,
  then "No problem. Let's keep going."; `afterTry` reads the flipped back or the After words). No Request kind, no ladder, no hand at a give-up.
- The tour's next step: `tour.js` `setTimeout(next, 700)` after a line, `person.js` afterTry `setTimeout(next, 700)` and insist's 500 ms:
  none cancelled by `stopTour`, so a tour started right after a stop can be advanced by the old one's timer (test12m waits 800 ms for it).
- The hand (`guide/demo-hand.js`): `dhTapIn`, `dhDragIn`, the strip's slide inside `dhUse`, `dhShown()`, `motionOf("hand")`, `DH.touching`.
- Haptics and sounds: `phone/feedback.js` events (App › 1.4); the sounds are tick, whoosh, chime, buzz, stamp, ping: no knock.
- `azFall` (`mascot/play.js`): a long press knocks Azu over (a reaction); the new knock must be named apart.
- The voice: `recFile(text)` finds a recording by FNV of "lang|text"; `voicebench/render.py`'s `ssml_for` has no per-line settings;
  `export_script.js` exports key, lang, text, where, owner.
- Liveliness: `guideLife()` = the audience's `mascotLife` (Fun "lively", Expert "" = the guide's own, Lively by default).

## Architecture (where it lives)
- Options: (1) the Request inside `guide/person.js` beside the try (one file, but the mascot's ladder mixed into the guide's person);
  (2) `mascot/attention.js` (the Request's play, the ladder per audience, the knock's ripple and haptic, the step's rows and marks),
  `mascot/idle.js` (the idle variety), `editor/guide-ladder.js` (7.1's ladder foldout), each through the director; (3) one
  `guide/request.js` for everything incl. the idle. Chosen (2): the P8.2 pattern (`mascot/expression.js`): the Attention and Idle families
  each one home; the tour gets one extension point (`tourStep.hold`) and one timer (`tourNextLater`).
- Data at its lowest owner: the step's `kind` ("" | "request"), `request {act, on}`, `asks {remind, closer, knock, show}` (words);
  the ladder `D.guide.ladder.{remind_s, closer_s, knock_s, show_s, stop}` declared by Audience (Fun 8/15/25/35 knock; Expert 8/15/25/20
  remind); `D.guide.idleOn` by Audience (Fun on). Records in `mascot/gestures.js`: remind, closer, knock (Attention), shift, around (Idle).
- Editor index: the Request's rows on 3.3.8 (a step's rows); the ladder on 7.1 (a new part after Gestures, `gt:ladder`); the idle
  records in 7.1 › Gestures; the knock's feedback event on 1.4. Proposed index lines in the report.

## Steps
- [x] 1. F2: `tourNextLater` (tour.js, person.js), cancelled on stop; test12m waits for its own event.
- [x] 2. Records: remind, closer, knock, shift, around; families Attention, Idle; the knock clip in AZ3D_CLIPS.
- [x] 3. C: the knock pose in `rig_meshy.py`, keyed on the 5 models (Blender 5.2, one at a time); old clips hashed equal; build.
- [x] 4. A+B+D: `mascot/attention.js` (+ .css): the ladder, the Request (hold, rungs, touch, done, give up through `dhDo`), words, voice registry, rows, marks.
- [x] 5. azu3d.js: remind's look and point, closer's lean and growth, knock's clip and growth, the idles' poses; the hand point for the ripple.
- [x] 6. `editor/guide-ladder.js` (7.1 › Asking the visitor), the tree; the idle row in Gestures; the knock's feedback event.
- [x] 7. E: `mascot/idle.js`.
- [x] 8. F1: the voice recipe (services/voice.js, the registry, export_script.js, render.py): no render.
- [x] 9. The look: the ladder strips (Fun, Expert), the knock strip (explorer, soldier), the idle strips, the Editor prints; tune.
- [x] 10. tests/test12n.js + MUTATE; test12m, 12l, 12k, 10a; the full self-test once.
- [x] 11. Docs: PROTOTYPE_STRUCTURE, tests/README, STATE_MAP, VOICE_MAP, LANG_MOTION_MAP, _3.9, the merge plan's "P8.3 done", this tracker.

## Notes (as built)
- Step 1: `tourNextLater(ms)` (tour.js) is the tour's one next-step timer, owned by the run that set it (`G.run`) and cleared by stopTour;
  tour.js's 700 ms, person.js's afterTry 700 ms and insist's 500 ms use it. test12m's fixed 800 ms wait removed.
- Step 3: the knock keyed twice (the first read as a reach with no knock at 64 px); the second nods the body (+12°) and the head (+6°) into
  each knock; the eleven old clips hashed identical on all five GLBs both times (scratchpad p83/clips_*.txt).
- Step 4: the tour's in-use demo flipped a Request's flip card before the visitor was asked: demo-hand.js skips a Request's block.
  I'll show you comes at least 1 s after the last rung that plays.
- Step 5: the knock's push: a 0.04 pulse on the canvas' scale at each knock (not eased), on top of the 1.2 growth.
- Step 9: idle look around widened to 32°, the shift to 5° (subtle at the 64 px figure).
- Step 10: test12n 25/0 (MUTATE=1 11 red, every section); test12m 15/0 (its celebrate hooks five + 1), test12l 14/0 and test12k 19/0 (sixteen
  gestures), test10a 28/0; the full self-test ok=3051 bad=1 (the idle row had no demo: given one, the guide walk ok=96 bad=0).
