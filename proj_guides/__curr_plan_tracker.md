# Plan tracker: Lab round P6.7 (the FULL tier's reds: rerun alone, sort, fix; a reliable FULL tier)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P6.7". HEAD c461014 briefs it. Model: calls 16, 17, 64-83
(`_4.2_Lab_Merge_Plan.md`), `p60\P6_PLAN.md`, `brief_p65.md` B.1 (the same method). The FULL run: `scratchpad\full_out_656dd52\`.
Scratch: `...scratchpad\p67\` (runs: `p67\runs_*\`, one at a time through `p67\runs.sh`: CPU < 40 %, > 3 GB free before each).
Order (brief): A.1 for all 41 first (the sorting, `p67\reds.md`), then the real bugs, then the stale ones, then B.

## Steps
- [x] S0 build at 0 at HEAD; the FULL run's 41 reds listed (`p67\reds_dump.txt`).
- [x] S1 A.1 the 41 files rerun alone on this tree (`p67\runs_a1\`): all 41 red alone too (test12a's [360] passes alone); `p67\reds.md`.
- [x] S2 A.2 sorted: none the environment (the copy's build makes assets/mascot and assets/media); stale, real, blocked (4 lines
      not recorded), open (the slow-frame family: probes 1-6, `p67\probe*.txt`).
- [x] S3 the real bugs at their owners: `guide/demo-hand.js` (the hand's 3D turn, `[data-m3d="inline"]`), `mascot/azu-gl.js` (the
      morph eases by the clock), `core/media.js` (the voice records name the set's voices, not the voice service's ids).
- [x] S4 the stale checks updated (each names what moved); the bases recorded again on this tree (test11l, test11s, `RECORD=1`);
      `voicebench/script.json` exported again (no rendering).
- [x] S5 B.1 `tests/local_paths.txt`; README ("Levels", the copy's local files) and PROTOTYPE_STRUCTURE (Build, prove) say how.
- [x] S6 B.2 the ten slowest files and the proposed cuts (in the report; no cut made).
- [x] S7 the edited files rerun alone (`p67\runs_a2\` to `runs_a5\`): 26 of the 41 green; the core tier once (31 of 38 green, its
      7 reds named in `p67\reds.md`); the full self-test once (bad=0, 8.0 min, peaks 495 / 400 / 744 / 817 MB).
- [x] S8 docs: PROTOTYPE_STRUCTURE, README, the merge plan's "P6.7 done" (84), this tracker; EDITOR_INDEX unchanged (no node moved).
- Open (HANDOFF in the report): the slow-frame family (test9da, 9sf, 9sg, 11g; 9f, 9g, 9k, 9h, 9v, 9x [tap here]); the 4 lines
  to record (test10m, 10n, 10p, 10q, 9x [voice]).
