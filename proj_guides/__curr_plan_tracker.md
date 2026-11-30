# Plan tracker: Lab round 80 → 100 % · Time, part 3 (calls 178, 211, 213, 214; `_4.11` §8.2)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- 80 → 100 % · Time, part 3". Scratch: `...scratchpad\t100c\` (print
`t100c\cap\time100c.png`; outputs `t100c\out\`). One heavy run at a time (the `HEAVY_RUNNING` lock; stop a batch by killing its
process tree). No git writes. 8642 stays up (stop 8644 by its port's process). Do not touch `__cond.md`, `IPCE/`, `___todo.md`,
`__night_diary.md`. Media $0 (public domain / CC0 only, 1-2 drafts, the record names source and licence). No size or performance
work, no Unity code. Order: 0, 1, 2, 3, 4, then the reruns. If long: finish 0 and 1, hand off 2 and 3 here.

## Handoff carried from the previous round (80 → 100 % · Time, part 2)
- (1c) S1's dawn birds and the night watchman: no CC0 / public-domain recording on Commons; Freesound needs an account (the
  developer's call). Stays listed.
- (1e) G1's fly-back as marks, (1f) J3 as a 6.3 journey -> this round's 2.
- (2a-2d) the loupe, What changed, A day in 1700, M1 -> this round's 1.
- An era's short name -> decided (item 214): an optional author row -> this round's 0.
- (Unity) the gaiola at 1758 (its Blender model), the eyewitness quotes (the historian), night's whole wall and the shader floor, the
  massing's parallax, the caption beside its target: as listed in `_4.11` §8.1, §8.2.

## Steps
- [x] plan: read the rules, the maps, the code; build at 0 (t100c/build0.txt)
- [x] 0 eras' optional Short name row (Languages & Terms › eras), today's rule its fallback; test15a follows ([short], green)
- [x] 1a the loupe (test15b [loupe]): Expert's How we know per change, the edge arrow, a fade-in, the glass inside a scene or a story
- [x] 1b What changed (test15b [loupe], [stamp]): Expert's change list per region, the Time detective stamp's art ($0 SVG draft)
- [x] 1c A day in 1700 (test15b [day]): the bells' hour names (Expert), Fun's guide waking the city, its 6.3 row "Along: the day is data"
- [x] 1d M1 (test15b [m1]; the sink a reverse rise, Calm a fade, RM a cut): the sink a cut, the rise follows the replay (the gaiola at 1758 stays listed)
- [x] 2a G1's (test15b [g1]) fly-back: the cards land on the ruler's track as marks
- [x] 2b J3 (test15b [j3]; test14n's stale expectation updated) as a 6.3 journey, a rebuilding line after the quiet (eyewitness quotes stay listed)
- [x] 3 the date-sound (test15b [dates]) rows' demos (13 June, Christmas: sound and volume) for the self-test
- [x] 4 anything red that 0-3 touch: test14n (J3's journey), tm_zoom's story id, test9x [name] (the coverage label "Azu conducts" → "the guide conducts")
- [x] tests (each alone, under the lock; log t100c/out/reruns.log): test15b, 15a, 14u, 14o, 14z, 14y, 14x, 14g, 13z, 10x, 10y, 10v, 10w, 14n, 14t green; test9x red only by the 8 lines awaiting render (EN+PT); self-test places bad=582 / exp bad=13 (none of this round's rows, all pre-existing), words bad=0; mutations: test15b's nine, test15a's short red. Was: of touched files (each alone), test15a, 14z, 14y, 14x, 14g, 13z, 10x, 10y, 9x
- [x] print t100c/cap/time100c.png
- [x] docs: PROTOTYPE_STRUCTURE, tests/README, EDITOR_INDEX 2.33.0, `_4.11` ticks, merge plan 215

## Notes
- 0: `eraShortOf` (world/time-control.js: the author's `t.short`, else `eraShort`), the fit ladder name → own short → the rule's cut →
  initial (`tcErasFit`, data-cut); row Languages & Terms › Eras › an era › Short name (editor/words-tab.js, `data-ftshort`, kind inherit,
  placeholder the rule's cut); the Lab's Manueline "Manu."; the open ruler redraws after a term edit.
- 1a/1b: `loupeArrow`, `changesOfSection` (world/time-play-plan.js, pure); `tlHow`, `tlLeft`, `tlArrow`, `tlList`, `tlListDraw`
  (world/time-loupe.js); the glass stays inside a scene / a wall story (closes only for a film); `.tlp--in` fade, `.tlp__arrow`,
  `.tlp-list` (time-loupe.css); `MEDAL_ART` + `albumMarkArt` (screen/album.js), the stamp's `art` prop (components/lists.js, .css);
  words tl_list_head, tl_list_stayed, tl_how_gone, tl_how_gone_card, tl_how_built, tl_how_stayed, tl_arrow_aria (screen words).
- 1c: Day stops' `bell` (world/time-plan.js), `dayKnots` + day1700.day shares (world/time-play-plan.js), `jnBellNow` + ws.topLabel,
  Fun's wake (`JN.wake`, azMood big, beat `dy_wake`) (world/time-journey.js); rows 3.1 › Time › The day › a stop › Its bell
  (world/time-day.js), 6.3 › the show › Along, each Day stop's share and Quick's, a part's At (hour), a still's hour (world/wall-show.js).
- 1d: `MODEL_SINK`, `modelWallSinking` (media/model.js); time-journey places the models as the years cross.
- 2a: the slider's `lands` prop (components/controls.js, .css `.ts-slider__land`), `tcLands` (world/time-control.js), sort.landed pushes
  `ui.tc.lands` (world/wall-sort.js).
- 2b: journey `morning_1755` (world/time-play-plan.js: zoom stops, story, end), `journeyStops`, `journeyOfZoom`; storyOfJourney's zoom
  beats and end kind "quiet" (world/story-plan.js STORY_RULES.ends + quiet_s, P.end.when; world/story-show.js stEnd); the highlight's
  telling removed (world/time-plan.js), `storyOfZoom` and the "zoom:" prefix gone; tcMorningStory finds the journey; jnRows zoom-aware;
  words jn_morning_* (the same texts: their recordings keep) + jn_morning_rebuild (new); time-day-scenes tm_zoom expects the journey.
- 3: rowDemos + modelSig "#dates" for D.wall.dateSounds (world/time-day.js).
- tests: tests/test15b.js (new, ALL PASS), test15a [short] (ALL PASS), test14n (stale J3 updated, ALL PASS), test14t ALL PASS.

## To 100 %
- (1c S1) dawn birds and the night watchman: no CC0 / public-domain recording on Commons; Freesound's CC0 needs an account (the
  developer's call).
- (1d M1) the gaiola at 1758 (Unity: its Blender model).
- (2b J3) the eyewitness quotes as How we know (the historian's pick).
- (Unity) the clear glass's true perspective (a stencil-masked TimePatch), night's whole wall and the shader floor, the massing's
  parallax, the caption beside its target: as listed in `_4.11` §8.1, §8.2.
