# Plan tracker: Lab round P8.5 (call 102: Azu at Full, the gesture's size, the wave at the start; every red of the FULL tier on 80d9d19)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P8.5". HEAD 1fe5327 briefs it. Calls 89-103 (102, 103).
Scratch: `...scratchpad\p85\`. Runs one at a time (free memory > 3 GB, CPU < 40 % before each). No git writes. Server 8642 stays up.
Out: voice renders, new sounds, new gestures, Unity, the FULL tier.

## Steps
- [x] 0. Build at 0; the 31 red files rerun alone on HEAD (one background script, `p85/rerun.sh head`): the "load" candidates.
- [x] A1. (a) The panel at Full: the tour's change of place fades (no glide, no hop) while the panel covers the figure
      (`guide/dock.js`); an Expression gesture (not the told part's point) plays on the panel's avatar `.gd-av`: the one live canvas moved
      there (`mascot/azu3d.js` az3dHost), the still back after it. Unity: the same RenderTexture in the avatar's element.
- [x] A2. (b) The size while a gesture plays: `D.guide.gestureGrow` {scale 1.25, calm 1.1} (the Expression family's knob, 7.1 › Gestures,
      its mark); eased in at the start, out at the end, about the feet; never under Reduce Motion; Calm (motion level or liveliness) 1.1;
      not grown where the grown figure would cover words (counted on the Ribeira Palace's tour). `mascot/expression.js`, `azu3d.js`.
- [x] A3. (c) The wave at the tour's start arrives with its words (`ctx.arrive`), decided before the first words show.
- [x] A4. THE LOOK: point / wave / think / shrug at 64 px and grown (explorer, soldier); the panel at Full with the avatar's shrug and
      celebrate. Prints in `p85/cap`.
- [x] A5. Tests: test12k [size] [wave]; test12m [avatar]; MUTATE.
- [x] B1. Stale checks updated to their calls (clips, 9r keys, 9g rows, 9x foldouts, 10g count, 11v kinds and copy, 11l base, 9ja hop,
      9f / 9g tip waits, 8q, 11g), each naming its call; real bugs fixed in src (9x ladder rows' demo / help, the clip report's
      "seven", gd4_how's wait, the contrast token, the Sonia · Raquel pick crash).
- [x] B2. The edge lean's hit area: 44 × 44 inside the phone (`.az-hit`), g15lib's [44 px] / [inside] count it (calls 95-96).
- [x] B3. Voice: `export_script.js`; the missing lines counted per set × language and their round; nothing rendered.
- [x] B4. The 31 files rerun alone (one background script); load ones twice.
- [x] C. test12k-test12n; the full self-test once (time, peaks); the maps; the merge plan's "P8.5 done"; HANDOFF if short.

## State
- A built and looked at (`p85/cap/sheet_size.png`, `sheet_panel.png`, `avatars_x4.png`); test12k 24/0, test12m 17/0, MUTATE red (wave, size, avatar).
- B: fixes in the tree; `export_script.js` run (601 lines); the 28 missing lines a set are P8.3's ladder lines (d6d1548).
- One rerun loop at a time (`p85/rerun.sh` now holds a lock: `p85/RERUN_RUNNING`); after3 is the reliable one (after1/after2 overlapped).
- Self-test bad=0 (ok=3051) in 8.2 min, peaks 736 / 633 / 487 / 975 MB. Open reds listed in the merge plan's call 104.
