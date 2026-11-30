# Plan tracker: Lab round · Decision pass, step 1: the sheets' gaps (calls 226, 230)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- Decision pass, step 1". Scratch: `...scratchpad\dp1\` (print
`dp1\cap\dp1.png`). One heavy run at a time (the `HEAVY_RUNNING` lock, holder `dp1-builder`). No git writes. 8642 stays up. `_4.12` is
the Architect's (not touched). Only to "decided"; no Unity code, no size work, $0, no network.

## Plan (short)
- **1 Services: one name for the middle length (Normal)** (calls 143, 147 a): the words table already says Normal (`length_classic`);
  every author-read string still saying Classic follows: 1.7's experiment option (`feedback/feedback.js`), 6.4's beat Length and Plays in
  (`world/story-editor.js`), 6.1's story route help (`world/story-route.js`), 6.0's At each stop help (`world/route-choices.js`), 6.3's
  finale help (`world/wall-show.js`), 6.2's helps (`world/wall-hunt.js`, `world/wall-rally.js`, `world/time-games.js`), 7.3's help
  (`guidance/editor.js`), the reel's limits (`world/story-weave.js`), the console scenes' labels and expects, 6.3's Who and when (no dead
  audience key). The data key `classic` stays. Tests that read the word follow (call 147 a).
- **2 The wall: Safe standing spots** (3.1 › Tracking; new `world/standing-spots.js`): data `D.wall.spots[]` {id, name, x, backM,
  reach {x0, x1}} and `D.wall.tooCloseM`; 3.1 › Tracking › Safe standing spots: the floor plan (top view), the spots as an accordion
  (Name, Along the wall, From the wall, Its reach), + Add a spot, Remove (one Undo each), Too close; the flow: at a tour's start on the
  wall the guide's pill names the spot whose reach holds the place (once a spot a visit); nearer than Too close, "A step back" (said once
  a visit when the guide is quiet). Unity path: the floor plan from the tracking spike (StandingSpot, StandingSpotRule, StepBackHint).
- **3 The guide: the card's ✦ menu at Half**: the wall's games (hunt, quest, rally, sort) and A story here offered on the wall only
  (`ui.stop==="closed"`), as the moments are (`wall-show.js`). New check in test9m [half]; 9s, 9h, 9m rerun.
- **4 Stories and moments: the Editor's beats and stops**: 6.4 a beat's Move earlier / Move later / Remove, + Add a beat, Its place (a
  picker per beat); 6.3 a journey's + Add a stop / Remove this stop. In place, one Undo step each. A test file for them (test15h).
- **5 test12j split** by its own sections: test12j ([reach], [matrix], the ▶ walk Premium light) and test12jb (the ▶ walk Playful dark,
  [ar], [credit], [compares]); same checks, same mutations, each under 300 s.
- **6 Reds 1-5 touch; docs** (merge plan 231, `_4.11` ticks, README / structure map / tests README), the print, the report.
- **Tests (each alone):** test15h (new), test9m, test9s, test9h, test12j, test12jb, test10x, test10y, test9x, and the Classic readers
  touched (test11s, test11u, test9i; test11t if touched).

## Steps
- [x] 0 Baseline build at 0
- [x] 1 Normal everywhere (31 src files; no test read the changed words: test15h [normal] checks them)
- [x] 2 Standing spots (data, Editor, flow, words; the pill is shown, not said: no new voice line)
- [x] 3 ✦ menu at Half (guard + test9m [half])
- [x] 4 6.4 beats, 6.3 stops (+ test15h, green 9/0, 84 s)
- [x] 5 test12j split: first in two (399 s and 328 s today: over), then in three (test12j; test12jb, test12jc the ▶ walk a profile each)
- [x] 6 Build at 0 (final); captures light and dark, Editor at a tall viewport; print dp1/cap/dp1.png
- [x] 7 Tests each alone: test15h 9/0 (84 s; MUTATE red 4 sections), test9m 33/0 (MUTATE: [half], [tips off] red), test12j 7/0 (204 s; MUTATE 5 red), test12jb 2/0 (219 s), test12jc 2/0 (264 s), test10x 40/0, test10y 37/0, test9x 28/0, test9h 40/0, test9s 56 pass and [open] 01 light red once (the known flaky first state; green in the second run, which timed out at 420 s at state 07 with 1.9 GB free)
- [x] 8 Docs: structure map, tests README, `_4.11` ticks, merge plan 231; final report
