# Plan tracker: Lab round P4.0 (the effects foundation)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P4.0". HEAD 1531ef1. No git writes.
Scratch: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p40\`
(`before/` captures from a git archive of HEAD served on 8644; `after/` the same captures on this tree; `tests/` the runs).
Port 8642 is not mine: untouched.

## The plan (short)
- `src/core/effects.js` (new, after services/motion.js): the five layers.
  - Look = `EffectDefinition` (a look of one kind: its knobs, `calm`, `reduced`, `still`, `cost`, `cue`).
  - Media here = `EffectUse` `{look, intensity, placement, cue}` (intensity on the wall only).
  - Cue = `EffectCue` (`EFFECT_CUES`, one list).
  - App policy = `D.app.policy.effects` (one showcase, 3 loops) + the wall's budget `D.wall.budget` (3.1).
  - Visitor gate = `effectGate(look, ctx)` (`EffectGateRule`): reads services/motion.js's MOTION_KINDS cell, picks full / calm /
    reduced / still, a floor can only lower.
  - Resolver = `effectResolve(use, ctx)` (`EffectResolver`): the look's knobs, its form, the intensity.
  - `EFFECT_KINDS` (the `EffectLibrary`'s kinds): each kind's home node, surface, motion kind, knobs, list.
- Data: the card's looks stay in `D.blocks.motions` / `D.blocks.effects` (index 4.4's data), each gains calm / reduced / still /
  cost / cue; the pushes of card/effects.js and card/motion.js move into core/state.js's literal. W's region, point, On tap and
  Wall Life styles, and the markers' two effects (pin pulse, found ring), go into `D.effects.looks` (core/effects.js), with each
  kind's default pick `D.effects.picks`; W's two wall rows become `D.wall.onWall` uses.
- Call sites onto the resolver: card/motion.js, card/elements.js, card/blocks.js, card/sections.js, card/controls.js,
  card/effects.js, phone/shell.js, world/markers.js, phone/sheet.js (found). The old gates out: base.css `.mv` / `.drift` /
  `.shine,.pulse` reduced rules, sheet.css `.mk` reduced rule, the motionOf calls in card/motion.js.
- Library › 5.2 Media looks: a "Looks by kind" foldout: every kind, each look with "Used by N" and its uses (Go to); the
  Library's own kinds (Wall Life) editable in place (one Undo step), the others "Edit in its home ›".
- Build checks: `tools/effects_check.js` (Node, in build.py's CHECKS): every look declares calm, reduced, still, cost; the wall's
  uses within its budget. check_structure.js: look reads outside the resolver = 0; old gates in the effect files = 0.
- Ride-alongs: P tag (kit.js propTag, kVariesPlace hides P first); Show less (present.js/css: own control at the line's end, its
  tap area clear of the words; look Checkbox / Button / Link, "On help the visitor asked for" Off; words in 8.2 EN/PT); PT tour
  word span on steps 6-7 (catalog.js).
- Tests: tests/test11v.js ([resolve] [library] [build] [less] [p]) + MUTATE=1; reruns test9q, 9qs, 9f, 9se, 9sc, 11u, 10z, 8j;
  self-tests every tab.

## Steps
- [x] 1 core/effects.js + data (looks declared, W's looks, uses), build 0
- [x] 2 Call sites onto the resolver, old gates out, structure checks, captures before / after equal
- [x] 3 Library 5.2 Looks by kind
- [x] 4 Build checks (effects_check.js)
- [x] 5 Ride-alongs: P, Show less, PT span
- [x] 6 test11v + mutations; reruns; self-tests
- [x] 7 Docs: EDITOR_INDEX v2.4.0, PROTOTYPE_STRUCTURE, README, merge plan, this tracker

## Notes as it goes
- Captures before / after (`before/`, `after/`, 40 each: 4 looks x phone / Reduced x the wall + the card at 4 scrolls): 37 equal; the 3 that
  differ are noise (`before2/` vs `before/` differs on the same card2100 ones; the wall one is the mascot's pose). An entrance's Reduced
  form keeps `clip-path:none` (`.fx-reduced`), else the text antialiasing changed.
- The found ring under Calm: the old `.ts-motion-calm .mk span` stopped it by accident (the gate's "feedback" plays under Calm); it now
  plays (decision in the report). A look that keeps playing takes its level's form (a still edge: "reduced" under Reduced).
- test11v: 18/0 (97 s); MUTATE=1: every section red (8 FAILED). Reruns alone (`tests/reruns1/`, `tests/reruns2/`): test9q 48/0 (after
  stale fixes: the PT seam g5, the word box in the bar's language, the rows' labels, the words' audience cells), test9qs 15/0, test9f
  60/0 (its taps land on the words, not on Show less), test11u 17/0, test10z 9/0, test8j 19/0; red, named: test9se 1 (the words
  button's own ±20 px audit: Show less is inside its box), test9sc 2 (the same, and a two-line tip's Show less above its centre: the
  line above), test11t 2 (the old Show less design: link wrap, 44 x 44 centred). Self-test every tab: ok=2515 behaviour=2391 bad=0.
- Show less's tap area: the touch target (down and right past the words when needed), up only to under the line above's middle (a
  one-line tip: the bubble's top).
- Servers: 8644 (pid 18908, mine: HEAD's copy) stopped; 8642 (pid 15400) untouched.
