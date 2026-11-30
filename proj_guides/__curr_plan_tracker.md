# Plan tracker: Lab round 80 → 100 % · Time, part 2 (calls 178, 208, 210, 211; `_4.11` §8.2)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- 80 → 100 % · Time, part 2". Scratch: `...scratchpad\t100b\` (print
`t100b\cap\time100b.png`; outputs `t100b\out\`). One heavy run at a time (the `HEAVY_RUNNING` lock; stop a batch by killing its
process tree). No git writes. 8642 stays up (8644 not running). Do not touch `__cond.md`, `IPCE/`, `___todo.md`, `__night_diary.md`.
Media $0 (public domain / CC0 only, 1-2 drafts, the record names source and licence). No size or performance work, no Unity code.
Order: 0, 1, 2, 3, then the reruns. If long: finish 0 and 1, hand off 2 here.

## Handoff carried from the previous round (80 → 100 % · The wall and Time)
- (3) Fun's lever and the Expert's date said aloud as a tour step moves time: the lead-in belongs in the step's voiced line (the
  tour's words, its read-along and its rendered clip), pinned by the tour's word tests. -> this round's 0c.
- (4) the zoom and the day -> this round's 1. (5) play through time -> this round's 2.
- (Unity) the gaiola at 1758 (its Blender model), the eyewitness quotes (the historian), night's whole wall and the shader floor, the
  massing's parallax, the caption beside its target: as listed in `_4.11` §8.1, §8.2.

## Steps
- [x] 0a Expert's eras over the ruler: their own row, tall enough for their words; narrow eras a short form (full title on tap);
  no highlight label over them; Text L included (print before / after, M and L)
- [x] 0b no wall label (a model's chip) over an open control: the time panel, the city bar, the loupe, the dial (print before / after)
- [x] 0c Fun's lever and Expert's date said aloud as a tour step moves time: lead-in lines EN + PT, the tour's word tests
- [x] 1a the zoom's own pictures (Le Bas, public domain, 1-2 drafts), a use tagged to a zoom hour
- [x] 1b Lit like now: the sunset's minute (Expert), the museum's opening hours
- [~] 1c S1's beds (13 June and Christmas done; dawn birds and the night watchman: no CC0 source found, To 100 %): dawn birds, a night watchman; 13 June and Christmas (CC0 library sounds only)
- [x] 1d Before and After's Two stops: the other stops show the place's tiles
- [ ] 1e G1's fly-back (handed off: To 100 %): the cards land on the track as marks
- [ ] 1f J3 as a 6.3 journey (handed off: To 100 %), a rebuilding line after the quiet (eyewitness quotes stay listed)
- [ ] 2a (handed off) the loupe: Expert's How we know per change, the edge arrow, a fade-in, the glass in a scene or a story
- [ ] 2b (handed off) What changed: Expert's change list per region, the Time detective stamp's art ($0 draft)
- [ ] 2c (handed off) A day in 1700: the bells' hour names (Expert), Fun's guide waking the city, its 6.3 row
- [ ] 2d (handed off) M1: the sink a cut, the rise follows the replay (the gaiola stays listed)
- [x] 3 anything red that 0-2 touch: test9t's [card words] (the lead-in left out of atCheck) and the recap quoting the lead-in (svWordsOf), fixed
- [x] new test tests/test15a.js green twice (14 checks), MUTATE=1 red on its 8 named checks; reruns (each alone, under the lock): test14z, 14y, 14x, 14g, 13z, 10x, 10y, 14o, 14k, 12p green; test9t, 11s, 11w, 11z, 12b red only as in tests_baseline.json; test9x red only by the 4 new step lines awaiting render: the touched files' feature tests, test14z, 14y, 14x, 14g, 13z, 10x, 10y, 9x
- [x] print t100b/cap/time100b.png
- [x] docs: PROTOTYPE_STRUCTURE, tests/README, EDITOR_INDEX 2.32.0, `_4.11` ticks, merge plan 212

## Notes
- Build at 0 at the start (t100b/build0.txt) and after each sub-step (t100b/build8.txt).
- 0a: `tcEras` + `eraShort` + `tcErasFit` + `tcEraTap` (world/time-control.js), the era row's CSS (components/controls.css, world/time-control.css).
- 0b: `whControlsUnder` (world/wall-hosts.js) in `whLabelSpot` and `modelLabelSpot` (media/model.js); labels re-placed on tc/tl/ml open-close.
- 0c: `atSteps.out` pipe (guide/autotour.js), `sowLead` / `sowDateSaid` (world/step-onwall.js), words at_time_lever_back/_on, at_time_back/_on, at_time_at.
- 1a: records lebas_patriarchal_tower / _square (assets/lebas_1757_*.jpg), zoom stops' `pic`, `tcZoomPic`, rows "<hour> · its picture";
  a use's "At a zoom's moment" (world/time-wall.js twlWhenParts/Part/Put). tcHide fixed (an orphan panel when a zoom was open).
- 1b: `sunsetMin`, `hhmm`, `venueOpen` (world/time-plan.js), Day axis `hours`, `tdOfferSub` (world/time-day.js), rows Opens / Closes.
- 1c: `D.wall.dateSounds`, `swDateSound` (world/sound-walk.js), sfx/time/*.mp3 (Commons PD / CC0), rows "<date> · its sound / volume".
- 1d: `compareNow`, `nowTiles` (media/compare.js).

## To 100 %
This round's items left, with why (the other domains' lists: `proj_guides/_4.11_Unity_Plan_Input.md` §8.3-§8.12).
- (1c) S1's dawn birds and the night watchman: no CC0 / public-domain recording on Wikimedia Commons (searched: dawn chorus, birdsong,
  night watchman, town crier: CC BY-SA only); the next library is Freesound's CC0 filter (an account's download), then a $0 draft.
- (1e) G1's fly-back landing on the time control's track as marks, (1f) J3 as a 6.3 journey with a rebuilding line after the quiet:
  not started (the round's budget went to 0, 1a-1d and the reruns; the brief's order: finish 0 and 1, hand off 2).
- (2a-2d) the loupe (Expert's How we know per change, the edge arrow, the fade-in, the glass in a scene or a story), What changed's
  change list per region and the Time detective stamp's art, A day in 1700's bells' hour names, Fun's guide waking the city and its 6.3
  row, M1's sink as a cut and the rise following the replay: not started (handed off, the brief's rule).
- An author's own short name for an era (today a fixed rule from the name: Med., Phil., Pomb.): a question in the report.
- (Unity) the gaiola at 1758 (its Blender model), the eyewitness quotes (the historian), night's whole wall and the shader floor, the
  massing's parallax, the caption beside its target: as listed in `_4.11` §8.1, §8.2.
