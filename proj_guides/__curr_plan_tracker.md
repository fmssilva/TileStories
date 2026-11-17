# Plan tracker: Lab round P2.3b (the motion service, Calm, the .reduce rename)

Brief: `__AI_worker.md` "## And now". Spec: LANG_MOTION_MAP §2, §3.2, §4 motion rows, §5 item 2. GATE: Lab (build at 0).

## Steps
- [x] 1. Ratchet first: `tools/theme_ratchet.py` counts duration literals (ms / s) and easing curves (cubic-bezier, JS easing literals)
      per file outside core/theme and src/editor; baseline written on the untouched tree (`--lower`), so it can only go down.
- [x] 2. `src/services/motion.js` (after services/language.js in MODULES): `D.app.motion={reduced:"fade"}`; `MOTION_KINDS` table
      (kind -> Follow / Calm / Reduced: play, fade, cut, still, off); `reduceMotionFor(pick, level, phoneReduce)` -> {reduce, calm, why};
      `motionNow`, `reduceMotion` (moved from core/profile.js), `motionCalm`, `motionLevelOf`, `motionOfFor` (pure), `motionOf`,
      `scrollBehavior`, `motionMs`, `motionEase` (easeCss goes); the Cuts token rule joined at applyTokens' `theme.rules` point.
- [x] 3. core: profileResolve calls reduceMotionFor (r.motion); profileEnv reads `LAB.phone.reduce` first; themeClasses emits the
      resolved `ts-motion-<follow|calm|reduced>`; theme table: Calm option, `--ts-duration-fade` 0.2 s, Reduced = 0.2 s, its Cuts set 0 s,
      `ease-in-out-cubic`. `LAB.phone={lang,reduce}` moves to phone/preview-bar.js (the stand-in's home).
- [x] 4. The 40 `.reduce` CSS lines -> `.ts-motion-reduced` (ambient loops also `.ts-motion-calm`); the media rule in base.css goes;
      the 5 gaps (pin pulse, found flash, haptic flash, typing dots, tile-in); `.mv` fades 0.2 s (Cuts: 0 s); phone/shell.js's
      `reduce` class goes; check_structure counts `.reduce` as a class (0).
- [x] 5. The 92 `reduceMotion()` callers -> `motionOf(kind)` / `scrollBehavior()` per LANG_MOTION_MAP §2.2; Calm stops the
      mascot's idle (3D, GL, 2D blink); transitions fade (motionMs("fade")) or cut.
- [x] 6. Editor rows: Motion level + Calm (theme table), "Under Reduce Motion, a transition: Fades / Cuts" (`D.app.motion.reduced`,
      ▸ a page opening under Reduced), the profile bar's Motion (its why), the preview bar's Phone Reduce Motion (`LAB.phone.reduce`).
      Self-test sees the Cuts row (modelSig: the reduced durations).
- [x] 7. Build at 0; LOOK: phone under Follow, Calm, Reduced (Fade, Cuts): card opening, sheet, a hint, the dock, a tour step; the
      Editor rows. Judge and fix.
- [x] 8. Tests: test10r (Node: reduceMotionFor, motionOf, every kind asked exists), test10s (browser: levels by real clicks, computed
      styles and running animations; Phone stand-in; Editor rows reach the phone + Undo), each with MUTATE=1; update test10i, test10j,
      test9s for the class; core set += test10r, test10s.
- [ ] 9. Self-test every walk bad=0; `node run_tests.js --core`; rerun alone every test reading reduceMotion / .reduce / the knob.
- [x] 10. Docs: PROTOTYPE_STRUCTURE (the motion rule, the count, module rows), README, STATE_MAP, LANG_MOTION_MAP (rows done).
