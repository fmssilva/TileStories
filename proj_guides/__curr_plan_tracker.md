# Plan tracker: Lab round P3.4b2 · the phone's literals onto tokens, G31 and G36, the focus ring

Brief: `__AI_worker.md` "And now". Lab: `_4.2_TileStories_Lab/lab_src`. No git writes. No FULL run; close on the self-test over every
walk (bad=0), `run_tests.js --core`, test10t, test11b, test11f, test11g, test11h and every other edited non-core test alone. Power: check
before every timed run (2 = mains). Before: `git archive d567131` in scratchpad `p34b2/before` on 8643 (stop it at the end).
Ratchet before: 24 / 10 / 71 / 37, 27 regions. Unity lint before: 269 items (present.css 56: keyframes 14, shadows 13, curves 12,
translate 5, inherit 3, outline 2, filter 2, dashed 1, gradient 1).

## Decisions (autonomous)
- **Durations:** .22/.25/.26 → `--ts-duration`; exit fades .16/.2/.3 (opacity) → `--ts-duration-fade`; .3-.42 moves → `--ts-duration-slow`;
  ring pulse .9 → `calc(var(--ts-duration-pulse) / 2)`; seek spin 2.4 → `--ts-duration-pulse`; glint 1.1, walk 1 → `--ts-duration-long`.
  JS: `motionMs(name)`; derived lengths are multiples of a token (glint halo long×1.2, finger tap long×1.25, drag long×1.5).
- **Curves:** the out curves → `--ts-ease` / `motionEase("out")`; overshoots → `--ts-ease-emphasis`; `.4,0,.2,1` and `ease-in-out` →
  `--ts-ease-in-out`; CSS `ease` keywords on the lines touched → `--ts-ease`; `linear` stays (a spin, the drain bar).
- **`--ts-duration-long`** joins the Reduced (0.2 s) and Cuts (0 s) sets so no duration escapes Reduce Motion.
- **Shadows:** depth → `--ts-shadow-floating/raised/overlay` + `unity: sprite` (the tip's tail none: a recipe on its turned square bled into the bubble); the two gold glows (`.gdglint.still`, `.gdfound`) are not
  depth: their recipe stays, tagged `unity: sprite` (a glow sprite).
- **Focus ring:** a theme knob `focus` (Accent default / Halo), like Control edges; the ring's colour is the accent at the tint
  `--ts-tint-focus` (Accent 100, Halo = `--ts-tint-cue` 60: the cue's halo). App only (no 3.1 wall row: proposed in the report).
- **G31:** the bubble's option `form` (Speech, default / Floating); a use may pick its form (`form` prop); the beat card picks Floating.
- **G36:** the panel's `light` option applies only to the uses that take it (`lit` prop: the guide's panel and teleprompter, read
  by `pSkin()`); every other panel is None. Its default becomes Aurora (the guide as today). `D.guide.darkPanels` goes; 7.2 a reference row.
- **Tests:** new `tests/test11i.js` ([long] [motion] [focus] [floating] [darkpanels] [shadows]), split in two if over 4 min.

## Steps
1. [x] `--ts-duration-long` (theme.js, Reduced/Cuts, 1.2 Motion row); glint, walk, finger read it.
2. [x] Motion literals: present.css, present.js (+1700:1000), editor.js:391, page-open.js (curves, PO_MS/PO_BACK_MS), seek ring; `unity:` tags on JS animations.
3. [x] present.css 6 small sizes; effects.js (tone band, caption); assets.js PIN on the Locate classes.
4. [x] Focus ring knob + token + 1.2 row + demo; contrast table.
5. [x] G31 Floating option; beat card picks it; the guide's rule goes.
6. [x] G36 per-use panel light; `D.guide.darkPanels` gone; 7.2 reference; readers and tests moved.
7. [x] present.css lint: shadows, `tween:` tags, translate.
8. [x] Dock Looks' px sizes onto tokens.
9. [x] `--u-line`, `--u-panel` in base.css.
10. [x] Build 0; captures + mosaics (8642 vs 8643), looked at.
11. [x] test11i (+ MUTATE); update pinned tests; self-test all walks bad=0; `--core`; reruns alone.
12. [x] `build.py --lower`; docs; report.
