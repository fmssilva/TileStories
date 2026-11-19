# Plan tracker: Lab round P3.4b1 · the Lab's chrome and the art in regions, the dead code, a strict ratchet

Brief: `__AI_worker.md` "And now". Lab: `_4.2_TileStories_Lab/lab_src`. No git writes. No FULL run; close on the self-test over every
walk (bad=0), `run_tests.js --core`, test10t, test11b and the new test file alone. Power: check before every timed run (2 = mains).
Ratchet before: 376 colours / 73 sizes under 13 / 82 durations / 45 curves in 15 files. Unity lint before: 305 items (34 ratchet, 32 strict).
Before Lab: `git archive f4aae3c` in scratchpad `p34b1/before`, served on 8644 (8643 held by a stale p34a2 server). Captures and diffs: scratchpad `p34b1/`.

## Decisions (autonomous)
- **The focus ring split, no visible change:** the Lab rule `button:focus-visible:where(:not(.ts-app *)),…` in a LAB region keeps
  #6FA8FF; the phone's rule `:where(.ts-app) button:focus-visible,…` keeps the same value (no token has #6FA8FF, and a token of
  another value is a visible change: P3.4b2 moves it onto a token). `:where()` keeps the old specificity (0,1,1) on both sides.
- **The `.ph` rule is the device (LAB):** `#ph` itself is the case; the app is what is inside it. The regions test checks `#ph`'s descendants.
- **Lab-only elements inside the phone** (the Demo marks, `.testtile`, the stand-ins, the ×10 chip, the preview tools) are found from the
  regions themselves: a class or id that appears only in LAB ONLY selectors is a Lab mark; an element under one is Lab. No second list.
- **The ratchet's json is re-initialised once** (deleted, then the first run writes it: the one allowed init), after checking per file
  and kind that no count of the four kinds went up against the old json; `regions` enters as the fifth kind for every file with a region.
- **An unclosed region marker fails the ratchet** (it would count the rest of the file anyway; this names it).
- **[art] compares against the round's start** (`git show f4aae3c:…azu2d.js`): no copy of the art in the test.
- **The phone is tested as the app shows it:** the wall's points named "The middle one" ("All in view" is a Lab testing mode toggled on #ph).
- **present.css:104 split:** `.gdpages:focus` stays; `.gdpg-alert:focus,.gdpg-set:focus` moved into the stand-ins' region (found by test11h).
- **One new test file `tests/test11h.js`** (Node parts and one browser walk).

## Steps
1. [x] Ratchet: init only when the file is missing; `--lower` = min(now, base), files at 0 drop, none added, increases still fail;
   strip `/* */` after the regions; one count for `easing:"cubic-bezier(`; zero durations skipped; `regions` the fifth kind; unclosed marker fails.
2. [x] Unity lint skips LAB ONLY regions (DATA stays linted).
3. [x] Regions: editor.css whole file; base.css (page palette + `--u-*`, header, focus ring LAB half, Game view, `.ph`, `.hint`;
   `.testtile`; Demo marks; POI Editor); present.css (`.gdchip` clock, the OS alert and Settings stand-ins LAB; flinch and shake DATA);
   editor.js `GD_KIND_INK` LAB; azu2d.js one DATA region at the top (`AZ_ART`, `MASCOT`, `AZPROPS`), `azMouth2d`'s fill from it.
4. [x] Dead code: first `MASCOT`, `.vseg`, `.gdmove`, `.bt-bar`'s `4s` (each proved dead first).
5. [x] Build; ratchet json re-initialised; lint json lowered; counts before/after recorded.
6. [x] LOOK: pixel diff before (8643) / after (8642): phone states, Lab parts, stand-ins, focus rings, Premium light + dark.
7. [x] test11h: [ratchet] [regions] [art] [dead] [lint], each with MUTATE red.
8. [x] test10t (:53 region-stripped text, :62 `=== 0`: the guide's share is 0 today), test11b SKIP_DIRS unchanged.
9. [x] Docs: THEME_MAP, README, COMPONENT_MAP §5, PROTOTYPE_STRUCTURE, DESIGN_REVIEW, notes for b2/b3.
10. [x] Close: self-test bad=0, CORE, test10t / test11b / test11h alone.

After: ratchet 24 / 10 / 71 / 37 (142) + 27 regions in 27 files; Unity lint 269 items (31 ratchet, 35 strict). Pixel diff: 0 everywhere (the Guide tab differs only by its live log and the before copy having no voicebench). test11h 16 PASS; MUTATE 15 red. test10t green, MUTATE 5 red.
Close: self-test ok=2031 behaviour=2206 bad=0 (8.6 min); CORE 33/34 files green, test9n 1 timing check red, rerun alone ALL PASS; test10t 7/7, test11b 11/11, test11h 16/16 alone.
