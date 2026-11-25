# Plan tracker: Lab round P8.4 (the review that closes P8: one way to ask the visitor, every gesture pressable, the review sheets, the Azu feature tests together)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P8.4". HEAD b71c436 briefs it. `_3.9` §8 P8.4, calls 89-100 (100 d).
Scratch: `...scratchpad\p84\`. Runs one at a time (free memory > 3 GB, CPU < 40 % before each). No git writes. Server 8642 stays up;
HEAD's copy for "before" prints on 8644, stopped by its pid. Out: the FULL tier, voice renders, new sounds, new gestures, Unity.

## Audit (on disk, HEAD)
- The old try: `act:"try"` + `wait` flip / drag / answer on g2, g6, g9 (`guide/tour.js`); tour.js's coach chip (`coach`, D.guide.coach
  "Invite to try"), its 9 s wait (dead: person.js's 120 ms interval turns it into Insists at once), the click / pointerdown hooks
  (`gesture(kind)`); person.js's Insists / Waits (`insistLater`, `nudgeN`), `afterTry`, the After row, the voice list; state G.tryKind
  (set, never read), G.tryDone, G.tryWait, G.insistT (also controls.js, tell-more.js); autotour.js makes try steps (ba, flip, quiz) and
  reads `wait` (the teaser's cover, atRegen, its table); words guide_nudge_flip_1/2, _drag_1/2, _answer_1/2, guide_try_moveon,
  guide_after_flip, guide_after_answer, guide_coach_flip / _drag / _answer / _try, guide_your_turn (owner s7coach).
- Tests reading it: test8n (4-5: the flip's try, 8: the rows), test9t (the tour from the card's try steps), test10a ([blocks]: G.tryDone;
  the in-use hand at g2 and g6, which skips a Request's block since P8.3).
- The coach mark A2 F27 is the wall's "Tap a glowing building" (7.4): untouched.

## Design (A)
- One row asks the visitor in 3.3.8: Kind = Normal | Request | Quiz (Quiz offered only where the told block has a quiz). Does loses "Wait
  for the visitor to try it". g2 Request {tap, flip}, g6 Request {drag, compare}; the flip / drag nudges become their Remind / Come closer
  lines (`asks`); g9 Kind Quiz. autotour makes the same.
- The quiz keeps its own wait, in `guide/person.js` (7.2 › A quiz's wait, s7coach): through `tourStep.hold`; the hint chip (Quiz hint,
  D.guide.coach), Your turn…, Insists / Waits with the answer nudges, then "No problem. Let's keep going."; answered: a right answer
  celebrates, then the After words or "Nicely done."; the hand never answers it. State: G.waiting, G.quizDone, G.quizT.
- Removed: tour.js's coach / 9 s / gesture hooks, the Invite to try row, the flip / drag words keys, guide_after_flip, guide_coach_flip /
  _drag / _try, G.tryKind / tryDone / tryWait / insistT, attention.js's "Request waits" mark.

## Steps
- [x] 1. A: tour.js, person.js, attention.js (Kind), autotour.js, controls.js, tell-more.js, texts.js, words.js, voice-test.js; build at 0.
- [x] 2. A tests: test8n, test9t, test10a updated; test12k-n read; run each alone.
- [x] 3. B: scenes az_edge, az_sit (placement.js; az_hop dropped, unstable), az_celebrate, az_shrug (expression.js); test9dd runs the az_ scenes; test8u's
       count; the gesture table.
- [x] 4. C: the contact sheets (Placement, Expression, Attention, Idle; explorer and soldier; phone size) + Reduce Motion; judge.
- [x] 5. D: idle strips at 32° / 5°; P8 Editor rows' words; the maps (PROTOTYPE_STRUCTURE, STATE_MAP, VOICE_MAP, README, tests/README).
- [x] 6. Tests: 12k, 12l, 12m, 12n, 8n, 9t, 10a, 8u, 9dd; the full self-test once (time, peaks).
- [x] 7. The merge plan's "P8.4 done", _3.9 §8, this tracker; the report.

## Notes (as built)
- A: the Quiz's answer celebrates a right answer (the sixth celebrate hook); Show blocks in use's demo moved to the gallery's step (g8).
- B: az_edge needed the visit clock at x1 (a pulled tip's ms is visit time: at x10 it ended in 0.9 s) and a visit with no stopped tour.
- C: prints in p84/cap (sheet_placement / _expression / _attention / _idle / _reduce_motion). The wave never plays at the tour's start
  with the voice muted (the reading rule): its frame shows no wave.
- D: the Calm forms named their knobs by key (tilt_deg, lift_px, bend_deg, weight): labels added in core/effects.js EFFECT_LABELS.
- Tests fixed for facts the round changed: test12m [clips] six hooks, [sit] its colour walk reads color(); test9e's baseline (Quiz hint,
  P8.3's ladder rows); test8o's labels.
