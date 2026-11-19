# Plan tracker: Lab round P3.4b3 · the literals no round owns, the ratchet at zero, publish runs the checks, the Halo ring

Brief: `__AI_worker.md` "And now". Lab: `_4.2_TileStories_Lab/lab_src`. No git writes. No FULL run; close on the self-test over every
walk (bad=0), `run_tests.js --core`, test10t, test11b, test11h, test11i and every other edited non-core test alone. Power: check
before every timed run (2 = mains). Before: `git archive c6fadbc` in scratchpad `p34b3/before` on 8643 (stop it at the end).
Ratchet before: 15 / 3 / 32 / 12, 27 regions in 23 files. Unity lint before: 226 items.

## Decisions (autonomous)
- **Halo:** the ring stays the Accent ring in both options (`--ts-tint-focus` 100: Halo no longer lowers it). The halo is a new tint
  `--ts-tint-focus-halo` (0 under Accent; Halo = `--ts-tint-cue`) drawn by ONE element per ts-app root, `.ts-focushalo`, placed by
  `phone/shell.js` (not core/theme.js: the Node tests run theme.js without a DOM) over the focused control (its box grown by the ring: offset + width), its soft box-shadow outside it (`unity: sprite`).
  Why an element: a box-shadow on the control would tint the 2 pt gap (inside the ring) and replace the control's own shadows (the
  chip's edge and selected ring); a pseudo-element collides with `.ts-chip::before`, `.ts-btn--s::before`. Unity: a second outline element.
- **Reactions' home:** a new `mascot/reactions.css`, one DATA region: every reaction's keyframes, length and curve (giggle, spin, jump,
  laugh, fall, eat, drink, the blink, the prop's use and the water's drain, the flinch, the shake), each rule naming both drawings
  (`:is(svg,.azgl)`; the flinch and shake keep `>*`), one rule for the jump and the walker's arrival, every keyframe tagged `tween:`.
  azu-gl.css's copies and present.css's DATA go. The moves go onto tokens: the walk (`top`/`right`) slower + emphasis / in-out, the
  turn slow, the mood change fade / duration, the peek's rise slower + emphasis, the prop's entrance slow + emphasis and its pulse the
  pulse token, the bubble duration + ease, the GL entrance the 2D's (`azenter`, pulse + emphasis, one rule in person.css).
  The brows' ink: a DATA region in azu2d.css (AZ_ART.ink's value; the brows outside `.mascot` stay unstroked as today).
  The flinch and shake stay on `>*` (the mascot's arm moves with them, as before).
  Shadows: the prop and the bubble on `--ts-shadow-raised` + `unity: sprite`.
- **Wall markers:** drawn as the camera's pins (world/camera-ask.css's `.cpin`, the same screen): pin `--ts-wall-mark` with
  `--ts-chrome-glass-hero` ink (a lit pin), ring `--ts-chrome-line-hero` (space-1), shadow the top shade (`unity: sprite`); the name on
  `--ts-chrome-glass-hero` / `--ts-on-scrim` at `--ts-size-eyebrow`; dim the plain pin (`--ts-on-scrim`); found the Locate teal to clear
  over `--ts-duration-long` + `--ts-ease`; the pin's pulse `--ts-duration-pulse` + in-out. (First tried the wall-label pair: the name
  turned light beside the other points' dark names on the same wall; moved to the camera pins' roles.)
- **Editor previews:** `.az3dgen` (11 px), `.az3dpick img`, `.azprev` (img, figcaption) are the Editor's chrome: LAB ONLY. `.azstill` stays.
- **Ratchet:** the four kinds strict everywhere (any literal outside a region fails); the json holds the regions only.
- **publish.py:** `build.py` gets `CHECKS` + `run_checks()`; `publish.py --stage/--json` runs it first and refuses on a failure.
- **Lint tags:** the lint honours `unity: sprite` on drop-shadow filters, dashed borders and outlines, `unity: inherits` on `inherit`
  (USS inherits text), and `outline:none` draws nothing. present.css: `.gdfinger`, `.gdfound.edge::after`, the glint, `.gdtail`,
  the seek ring, `.gdshowme` tagged; inherit ×3 tagged or on a token.
- **Tests:** new `tests/test11j.js` ([halo] [reactions] [zero] [publish]); test11i's Halo checks and test11h's ratchet fixture follow.

## Steps
1. [x] Halo: theme.js token + knob + halo element; base.css rule; help notes; look (4 looks).
2. [x] Reactions' home; moves on tokens; azu-gl.css / present.css copies gone; pixel diff + timing table.
3. [x] sheet.css wall markers on tokens; look.
4. [x] Editor previews LAB ONLY.
5. [x] Ratchet strict, json regions only; THEME_MAP rule.
6. [x] build.py CHECKS, publish.py runs them.
7. [x] present.css leftovers + lint tags; lint before/after list.
8. [x] delete tools/p34b_map.md, tools/p34b_literals.py.
9. [x] Mosaics (before 8643 / after 8642), 4 looks.
10. [x] tests/test11j.js + MUTATE; test11i, test11h updated.
11. [x] Self-test all walks bad=0; `--core`; test10t, 11b, 11h, 11i, 11j alone.
12. [x] Docs: THEME_MAP, README, COMPONENT_MAP §5, PROTOTYPE_STRUCTURE, LANG_MOTION_MAP, DESIGN_REVIEW, merge plan item 26, this tracker.
