# Plan tracker: Lab round P6.8 (the last FULL reds: the 4 lines, the slow frames, the 360 after the 3D; the safe cuts)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P6.8". HEAD 813ac4a briefs it. Model: calls 16, 17, 64-85
(`_4.2_Lab_Merge_Plan.md`), `scratchpad\p67\` (reds.md, HANDOFF.md, probes). Scratch: `...scratchpad\p68\` (runs one at a time through
`p68\runs.sh`: CPU < 40 %, > 3 GB free before each).
Order (brief): A, then B.1, then B.2-B.4, then C, then D.

## Steps
- [x] S0 build at 0 at HEAD (`p68\build0.txt`).
- [x] A the 4 lines: `p68\render_plan.txt` (8 renders, 424 characters: within), rendered in both Azure sets (212 + 212 characters),
      packed (629 lines a set in 4 packs); test10m 14/0, 10n 12/0, 10p 22/0, 10q 13/0, 9x [voice] green (`p68\runs_a1\`).
- [x] B.1 the slow frame: owner `media/stage.js` `stageDraw` (three.js `setSize` every draw: the buffer reallocated, ~1 s a draw on
      SwiftShader); fixed (the buffer only grows, a viewport + scissor corner). 3D 1.7 -> 10.3 fps, 360 1.3 -> 10.3; the Lisbon panorama
      1.3 -> 1.3-2: its owner is the world canvas's per-frame 2D drawing rasterised by the software GPU (6.3 fps with CPU 2D canvas): no
      Lab fix, a decision for the developer. Captures before/after identical (`p68\caps_b1\`). test12a [360] green (the same cause).
- [x] B.2 the landing events at their owners: `guide/tour-scroll.js` `tourScroll.landed` (`TS.landedAt`), `guidance/present.js`
      `gdTip.placed` (`c.placedAt`, after Azu's hop); `tests/pw.js` `tourLanded` / `tipPlaced` (polled each frame). test9sf, 9sg, 9da,
      11g, 9h (the sheet's own landing), 9f, 9g, 9k, 9x wait for them. Stale after it: test9k's band (the card's solid foot band, a
      space-2 above the ✦) and round 6's capture (its link is gone). Open: test9x [tap here] (the solver's choice: a side covers the
      Torreão's dot; a decision).
- [x] B.3 test12a [360]: held by the same per-draw resize (green after B.1).
- [x] B.4 test9f's 15-minute scene: the ✦ menu left open held every tip ("quiet while the ✦ menu is open") until the card opened at
      2:10; `guidance/scenes.js` gdScSetup closes it.
- [x] C the quiz showcase's head (question and answers) whole above the panel and Azu's bubble (`teShowHead`, `teShowTop`); test9v
      [written] says so; captures `p68\caps_c\sheet_c.png` (before row 1, after row 2).
- [x] D the four cuts, each naming what covers it at the check: test11t 447 -> 316 s, test9db 309 -> 161 s, test9dc 174 -> 51 s,
      test9ja 278 -> 234-253 s, test9v 275 -> 242 s (`p68
uns_a4\`).
- [x] Tests: the 15 alone (14 green; test9x 26/1, [tap here] open: `p68\reds.md`); each cut file alone (green; test9ja's BA scene
      red once, green on its rerun); the core tier 38 of 38 files green (844 checks, 35 min); the full self-test bad=0 (ok=3055,
      7.8 min; peaks 497 / 412 / 791 / 796 MB). Build at 0.
- [x] Docs: PROTOTYPE_STRUCTURE (stage, tour-scroll, tour-end, present, tests/pw.js), README (the waits), voicebench README (575
      lines), the merge plan's "P6.8 done" (86), this tracker; EDITOR_INDEX unchanged (no node moved).
