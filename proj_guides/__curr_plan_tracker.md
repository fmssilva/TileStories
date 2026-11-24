# Plan tracker: Lab round P7.0 (One Lab: the archive plan, one README and structure guide, the handoff, _4.1.7 v1; the 2D canvas flag)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P7.0". HEAD 041161f briefs it. Model: merge plan §1-§3, calls 85 and 87,
`_4.1.13_Handoff.md`. Scratch: `...scratchpad\p70\` (runs one at a time through `p70\runs.sh`: CPU < 40 %, > 3 GB free before each).
Order (brief): B first (its runs take the longest), then A, C, D, E while the runs go (docs only; no build while a run reads the page).

## Steps
- [x] S0 build at 0 at HEAD (`p70\build0.txt`).
- [x] B.1 fps before (`p70\fps_before.txt`, `fps_matrix.txt`): the tests' own launch (headless, no args) runs on this PC's GPU (Iris Xe,
      D3D11): 3D 60.5, 360 60.5, Lisbon 60.3 fps. Forced SwiftShader (the P6.8 probes' launch): 3D 9.5, 360 9.5-9.8, Lisbon 1-1.3 (2 s frames).
- [x] B.2 the flag at the one launch owner: `tests/pw.js` `LAUNCH_ARGS` on `chromium.launch` and `launchPersistentContext` (the
      self-test's walk takes it through it); `chrome://version` shows it on both, a test's own args kept (`p70\argcheck.js`).
- [x] B.3 fps after (`p70\fps_after.txt`, `fps_after_sw.txt`): GPU 3D 60.5, 360 60.5, Lisbon 22.3 (worst frame 83 ms); SwiftShader
      3D 5-5.3, 360 4.3-4.8, Lisbon 5.8 (worst frame <= 383 ms everywhere, was 2045 ms).
- [x] B.4 the core tier (`p70\runs\core.txt`): 37 of 38 files green, test9da crashed once at 115 s (`drag` on a `.gd-grab` not there,
      test9da.js:87); green alone twice (67/0, 289 s and 303 s; P6.8's were 276-297 s, so not the flag). The full self-test bad=0
      (ok=3055, 7.4 min; peaks 456 / 405 / 460 / 860 MB). The flag kept.
- [x] A the inventory (a read-only Sonnet pass, its code claims re-grepped) and `p70\ARCHIVE_PLAN.md`: 17 rows; no test, build,
      publish or serve step reads any item (2 comments cite W); moves change doc links and 2 memory notes only. Nothing moved.
- [x] C `lab_src/README.md` the one entry (1110 -> 220 lines; the core set verbatim, `--core` reads 38 files); the tests' catalogue
      moved unchanged to `tests/README.md`; PROTOTYPE_STRUCTURE against the tree (`p70\structcheck.py`): 7 modules `--changed` could not
      read (6 rows in `x.js + .css` form, `core/open.js` none) fixed, the build section without its run history, the old-Lab words and
      the 11 "from W's file" citations out; the folder README only its own; voicebench README's record-copy line and dates.
- [x] D `proj_guides/_4.2.1_Handoff.md` written; `_4.1.13_Handoff.md`'s first line points to it.
- [x] E `_4.1.7` v1 (a read-only Sonnet comparison, ~55 values, the differences re-read): 18 doc fixes (the Lab approved or current),
      5 flagged unchanged (Atkinson 500, exits 0.75x, Search 48, list-row padding, the blur's luminance limit): `p70\DS_DIFF.md`.
- [x] Close: build at 0 (`p70\build_final.txt`, the same 23 check lines as at HEAD); the merge plan's "P7.0 done" (88); EDITOR_INDEX
      unchanged (no row added or moved); nothing of mine left running.
