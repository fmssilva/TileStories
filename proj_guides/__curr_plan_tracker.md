# Plan tracker: Lab round 80 → 100 % · The wall and Time (calls 178, 207, 208; `_4.11` §8.1, §8.2, §8.12, §9 q9)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- 80 → 100 % · The wall and Time". Scratch: `...scratchpad\t100\` (print
`t100\cap\time100.png`; the runner `t100\run.sh`, outputs `t100\out\`). One heavy run at a time (the `HEAVY_RUNNING` lock). No git
writes. 8642 stays up (8644 was not running). Do not touch `__cond.md`, `IPCE/`, `___todo.md`, `__night_diary.md`. Media $0. No size or
performance work, no Unity code. Order: 0, 1, 2, 3, 6, 7, then 4 and 5 (handed off: the budget, see "To 100 %"), then the reruns.

## Steps
- [x] 0 the matrix catches overlapping rows: `mxOverlap` in `world/matrix-scenes.js` (flex rows over each other, a row squeezed below its
  words) in `mxShown` and on the ✦ menu before its tap (`mxMenu`, `MX.menuWhy`); `tests/mxlib.js` MUTATE=rows (item 207's fix taken out)
- [x] 1 one look system: the kind "time of day" (`core/effects.js`, motion none, Calm / Reduced "same", a still, light, cue time); the
  three looks in `D.effects.looks`; `dayLookOf` through `effectResolve`; `effectNamesOf`; Library › 5.2 › Looks by kind edits them in
  place (`editor/looks.js`: an own kind, nested knobs, the demo `tdShowLook`); the foldout `tod:looks` retired (`editor/tree.js`); Dusk
  warmer ([255,150,72] at 0.62, still a screen); the self-test's signature gets each look's frame (`tdFrame`); one Day axis a wall (the
  validator); Fun's lever on the dial and the yawn at night (`tm_yawn`, Fun only)
- [x] 2 the time state: `G.time.pos` stop ids (`timePos`, `timeVOfPos`, getters keep `TS.years`); the Undo rule that sent the wall home
  retired; `D.wall.time.rules` (home_min 30, oneControl) with 3.1 › The wall's time › Rules; `timePauseHome` + `tmPauseCheck`; one
  control (`mlOpen` hides the control, `tcShow` closes the city bar; geo_time presses the bar's ⌂); the Timeline's `nowPic` and the
  Header's `then` / `pic2` as data (+ the Then picture row); Calm's sweep an era at a time (`sweep.era_s`); the ruler's end ticks inside
- [x] 3 the card in time: C3's reorder (`cardRuns.runs`, `story.rows` pipes), the condition line (`tm_cond*`), Fun's picture ticks
  (`stop.pic`, 3.1 › a stop › Fun's picture) and the guide on the ruler's lever, Expert's eras (`tcEras`, the slider's `eras`), True
  spacing (`ui.tc.spacing`), the eras' years; a step's stop picker per step (`stepTimeKey`, `sowStepK`). Not done: Fun's lever and the
  Expert's date said aloud as a step moves time (To 100 %)
- [x] 6 the wall: the Lost tag Short "–1755" / Full / On focus (`D.wall.timeMarkers.tag`, `twlTag`, world.js), the spots' words on focus
  when closer than 90 px (`ML_RULES.spot_gap_px`), a 0-size canvas never drawn (`worldDraw` returns, `WORLD.empty`)
- [x] 7 bin (c): test10r green (each module asks `motionOf(kind)`), test11v's copy is the whole src and the kinds 19, test11m's `time_glass`
  renamed `tm_detective`
- [ ] 4 the zoom and the day: handed off (To 100 %)
- [ ] 5 play through time: handed off (To 100 %)
- [x] new test file `tests/test14z.js` ([ids], [rules], [looks], [dial], [ruler], [card], [wall]; MUTATE 7)
- [x] tests (each alone under the lock): Node test10r, 14h, 14n, 14f, 14b, 13z, 14t, 11k, 13i green; on the final builds: test14v, 14w,
  14x, 14y green twice (e1, e2; 14x a third time after the ruler's room), test14z green five times (11 checks), test14o, 14i, 14g, 11v,
  10x, 10y green; mutations red: test14z MUTATE ids, pause, one, cond, eras, lever, ends (each its checks), test14w MUTATE=rows (mx_hunt,
  mx_rally, mx_quest: the ✦ menu squeezed); test9x red only by the new line tm_yawn waiting for its render (2580 of 2582); test11m red
  only by Settings' words (bin c, not this round's); the self-test: library bad=328 (all the media records' Input rights / fallback,
  none of the day's looks), places bad=580 and global bad=8 (none of this round's rows)
- [x] print t100/cap/time100.png
- [x] docs: PROTOTYPE_STRUCTURE, tests/README, EDITOR_INDEX 2.31.0, `_4.11` ticks, merge plan 209

## Notes
- Build at 0 (t100/build5.txt). The look: dusk visibly warm at 390 px (t100/cap/_s1.png); the rulers and dial (_s2.png); the labels (_s3.png).

## To 100 %
This round's items left, with why (the other domains' lists: `proj_guides/_4.11_Unity_Plan_Input.md` §8.3-§8.12).
- (3) Fun's lever and the Expert's date said aloud as a tour step moves time: the lead-in belongs in the step's voiced line (the tour's
  words, its read-along and its rendered clip), which the tour's word tests pin: a round of its own with the Architect's render.
- (4) The zoom's own pictures (Le Bas's 1757 engravings, public domain) and a use tagged to a zoom hour; Lit like now's sunset minute
  (Expert) and the museum's hours; S1's beds (dawn birds, a night watchman), 13 June and Christmas (CC0 library sounds); Before and
  After's Two stops showing the place's tiles at the other stops; G1's fly-back marks; J3 as a 6.3 journey with a rebuilding line: not
  started (this round's budget went to 0-3, 6, 7; the brief's order).
- (5) The loupe (Expert's How we know per change, the edge arrow, the fade-in, the glass in a scene or a story), What changed's change list
  per region and the detective stamp's art, A day in 1700's bells' hour names, Fun's guide waking the city and its 6.3 row, M1's sink as
  a cut and the rise following the replay: not started (the same).
- (Unity) the gaiola at 1758 (its Blender model), the eyewitness quotes (the historian), night's whole wall and the shader floor, the
  massing's parallax, the caption beside its target: as listed in `_4.11` §8.1, §8.2.
