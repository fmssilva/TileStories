# Plan tracker: Lab round P7.1 (One Lab closed: the archive's links, test9x by round 19.7's rule, Atkinson 500, test9da's drag, tests/README)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P7.1". HEAD 6159a05 briefs it. Model: merge plan, call 89 (`_3.9`),
`p70\ARCHIVE_PLAN.md`, `p70\DS_DIFF.md` 1. Scratch: `...scratchpad\p71\` (runs one at a time through `p71\runs.sh`: CPU <= 40 %, >= 3 GB
free before each). No git writes. Out: Azu's solver and gestures (P8), Unity, the FULL tier.

## Steps
- [x] S0 build at 0 at HEAD (`p71\build0.txt`, 23 check lines); test9x alone at HEAD: 26/1, [tap here] red (tail `down`, 2.8 px).
- [x] A1 the links: W's path prefixed `_archive/` in the 6 `_4.1.x` guides, `_4.2.1`, the 8 lab_src maps, A2_lab_W, the 2 code comments;
      `_3.2:9`, `_3.3:8`, `_3.4:5`, `__Architect_Handoff:439`, the merge plan's W and B lines; `_4.1.13`'s snapshots row (deleted) to git history.
- [x] A2 `proj_guides/_archive/README.md`: one row per item, what it was, its live link; the `_3.3.1` canvas's picture ids.
- [x] A3 the folder README's records section points to `_archive/README.md`.
- [x] A4 `p71\oldpaths.py`: 7 hits left, none a live doc's link (3 Unity comments, P7.0's call record, the thesis's temp copy).
- [x] B test9x [tap here]: the rule check (beside, or above with no side free by the test's arithmetic), a side-free case (pan 0.5),
      [reduced motion] at both pans; the reason in the comment.
- [x] C Atkinson 500: `media/FONT_ATK500.txt` from Unity's `AtkinsonHyperlegibleNext-Medium.ttf` (sha1 360acb19e75f, byte for byte),
      `fonts.css` face + header, `build.py` EMBED; build at 0 (page 3.75 -> 3.82 MB); before / after captures; test10v [faces] + mutation.
- [x] D test9da `drag`: waits up to 3 s for the box, then fails one named check.
- [x] E `tests/README.md` without history (176 asserted replacements: round / merge / call labels, splits, new / old; 0 left by grep).
- [x] T runs, one at a time (`p71\runs_1`, `runs_2`): test9x 28/0; MUTATE 14 red (every named group); the "above" copy and the tail-off copy red;
      test9da 67/0 (299 s); the null-box copy 1 named FAIL, no crash; test10b 17/0, test10f 10/0, test10v 9/0 (MUTATE 5 red incl. [faces]),
      test10w 6/0, test10z 9/0, test11c 6/0, test12j 8/0.
- [x] The full self-test (`p71\runs\selftest_full.txt`): bad=0, ok=3055, 7.6 min; peaks 507 / 411 / 792 / 857 MB.
- [x] Close: the merge plan's "P7.1 done" (90); `_4.2.1` and `_4.1.7` to today's truth; README's test9da time; build at 0 (`p71\build_final.txt`,
      23 check lines as at HEAD); EDITOR_INDEX and PROTOTYPE_STRUCTURE unchanged (no row or module added or moved); nothing of mine running.
