# Plan tracker: Lab round P3.2, the component registry

Brief: `__AI_worker.md` "## And now" (P3.2). Spec: `COMPONENT_MAP.md` §5 row P3.2, §2.1-2.3, §6 decisions 1 and 6; merge plan §5 calls
7, 15 (D2-D9), 17 (F1-F30), 19-20 (`EDITOR_INDEX.md` 1.2, §1.4).

## Decisions (made here)
- **Where:** a new area `src/components/` between the theme and the screens: `registry.js` (componentDef, the option resolver, the kit
  page as a screen) + one module per W kit family (`buttons`, `chips`, `controls`, `lists`, `surfaces`, `messages`, `talk`, `type`), each a
  `.js` (its componentDefs: options, declared properties, html, kit states) and a `.css` (only `var(--ts-*)`), plus `frames.css` (Playful's
  9-slice sprites, `assets/playful/`). Rejected: one W-style `ds.js` (no one home per family); 20 x 2 files (too fine for the families).
- **How:** options are data. `componentDef(id, {name, unity, options:[{key, values, labels, def, varies}], props, html, kit})`; the
  author's picks `D.app.components.<id>.<key>` (set once, by the registry from each option's `def`); an option that declares
  `varies:"theme"` takes the look's pick from the theme table (`D.theme` look option `components`, like `picks`): Playful's values come
  from the theme. The App tab draws every component's rows from the registry (one generic Editor code path, editor/app-tab.js);
  each row's demo opens the kit page at that component. Rejected: Editor rows per module (Editor code in the domain modules);
  per-instance overrides of values (EDITOR_INDEX §1.4: declared properties only).
- **Classes:** Unity's USS names (`ts-btn`, `ts-btn--main`, `ts-btn--s`); every colour, size, radius, space and duration a token.
- **Sizes:** D2-D9 built as approved (call 15); decision 1 settled: the CardTokens values the parts read join `D.theme.card` (pinned to
  the .uss), the call-9 winners (E1-E6) as approved deviations; sizes the registry finds missing are new tokens awaiting approval.
- **Scope:** the registry and its kit page only; the card's chrome, the dock and the panels move onto it in P3.3 / P3.4.

## Steps
1. [x] Tokens: D2-D9 in `core/theme.js`, the card metrics, E1-E6 deviations, the awaiting sizes; D9 layers Lab-only.
2. [x] `src/components/registry.js` + `frames.css` + Playful sprites in `assets/playful/`; build lists.
3. [x] The 20 components in 8 family modules (js + css), each with options, props, kit states.
4. [x] App › Design system › Components: one foldout per component, a row per option (one Undo step), its ▸ demo; modelSig.
5. [x] Build at 0; captures: the kit page in Premium / Playful x light / dark; judge; fix.
6. [x] Tests: `test10v` (every component, every option, real clicks; MUTATE), `test10g` extended (D2-D9, the card metrics), `test10w`
   (the reach test's first half; MUTATE), `test9ea` updated.
7. [x] Approval page `design_review/p32_approvals.html` (D2-D9, the three P3.1 roles, the new sizes; 4 profiles each).
8. [x] Self-test every walk bad=0 (2140 / 2195 / 0, 28 min); `run_tests.js --core` 33 files green after test10f's asset count; test9ea green.
9. [x] Docs: PROTOTYPE_STRUCTURE, README, STATE_MAP, THEME_MAP, COMPONENT_MAP (P3.2 done), the merge plan tracker.

## Notes
- Built: 20 components in `src/components/` (registry + 8 families), App › Design system › Components (one foldout each), the kit page.
- Tokens: D2-D9 built; card metrics pinned; E1-E6 deviations; four sizes awaiting; the dark `--ts-correct-fill` lowered to 10 % (7:1).
- Tests: test10v ALL PASS (mutation red), test10w ALL PASS (mutation red), test10g ALL PASS (mutation red), test9e/9ea Speeds row fixed.
- Varies declarations are lists (`varies: ["theme"]`, the Architect's note for P3.5).
