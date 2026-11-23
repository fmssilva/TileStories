# Plan tracker: Lab round P6.6 (closing P6: the reach table complete, the whole demo card in the matrix; call 81's small fixes)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P6.6". HEAD c1ff48b briefs it. Model: calls 16, 17, 64-81
(`_4.2_Lab_Merge_Plan.md`), `p60\P6_PLAN.md` (the P6.6 row, the build checks), `design_review/blocks_6.html`, EDITOR_INDEX §0.1.
Scratch: `...scratchpad\p66\` (HEAD for 8644: `scratchpad\h6\`; before: `p66\before\`; after: `p66\after\`; runs: `p66\runs_*\`).
Order (brief): B first (B.1-B.5), then A (A.1-A.3). One Edge at a time (`p66\runs.sh`: CPU < 40 %, > 3 GB free before each run).

## Homes
- B.1 the model's still: its record (`core/media.js`: `azulejo_arch_still`, a picture of the arch drawn by the Lab's own stage,
  `assets/azulejo_arch_still.png`; the model's `still`); Place In AR reads `modelStill` (no hard-coded fallback; no still: Button only),
  on the model's plate (`card/blocks.css .placear .arstill`, `media/media.css` the 3D frame's plate always); `mediaRefs` counts a still.
- B.2 credits: the record's `credit` is words per language (`T()`), read by `mediaCredit(r)` (`core/media.js`) in the Media frame, the
  gallery, the viewer and How we know; Library › 5.1 gets a Credit row (EN · PT, `media/library.js`).
- B.3 Compares: `KWORDS.compare_points.with` (`core/content.js`), `comparePlaces(b)` = this place + the block's `with`
  (`card/blocks.js`); the row in the block's foldout on 3.3.7 (`editor/marker-tab.js`), written by `cbSet` (`editor/shell.js`: `cb.c.*`).
- B.4 intro lines: `atIntroStart` (`guide/autotour.js`): a point's k-th line of a set strides by the number of points.
- B.5 test11a [edge]: on the components (the Chip's and Choice's inset edge); Actions' quiet buttons and the Status cells retired (named).
- A.1 the reach table complete: `tools/block_check.js` [reach] complete (css styles a rule, every drawing helper in js, every styled
  class in css; `block_ratchet.json` `incomplete` at 0); `src/blocks/registry.js` entries; `practicalInfoHtml` (`card/blocks.js`); the
  gallery's Previous / Next on the Icon button (`media/gallery.js`, `.ts-gallery__turn`).
- A.2 the demo card matrix: `tests/test12j.js` [matrix].
- A.3 the five tokens approved (`core/theme.js`: `awaiting` gone; the additions list reads it).
- Tests: `tests/test12j.js` (+ MUTATE); test9t, test11a alone; test12b, test12i (touched); the full self-test once.
- Found on the way: `editor/demo.js` (a ▶ whose act redraws the phone finds its part again); test12b's [focus] at 3.3.7.

## Steps
- [x] S0 build at 0 at HEAD; HEAD's build in `scratchpad\h6`, served on 8644 (pid in `p66\serve8644.pid`).
- [x] S1 B.4 intro lines (probe: no line in two tours).
- [x] S2 B.1 the arch's still, B.2 credits, B.3 Compares, B.5 test11a.
- [x] S3 look: before / after (Place In AR, the Gallery's credit, PT L, four looks), the Compares row (Editor dark, phone), the long
      captures (`p66\after\long_*.png`, mosaics `p66\mos\`).
- [x] S4 A.1 the reach table complete (the check, the entries, Practical Info's function, the gallery's turn buttons).
- [x] S5 A.3 the tokens' marks.
- [x] S6 A.2 test12j 8/8 (MUTATE=1: every section red; its ▶ pass found the quiz's Score / Retry out of view: `editor/demo.js` fixed);
      test9t 50/0; test11a 17/0 (+ MUTATE; [edge] Premium's edge, Playful's frames, the pixel read once the entrance settled); test12b
      19/0 (the pack meter's two showcase records; [focus] at 3.3.7); test12i 13/0; the full self-test bad=0, 11.1 min (501/412/430/891 MB).
- [x] S7 docs: EDITOR_INDEX v2.18.0, PROTOTYPE_STRUCTURE, README, the merge plan "P6.6 done" (82, with P6 in five lines), this tracker.
