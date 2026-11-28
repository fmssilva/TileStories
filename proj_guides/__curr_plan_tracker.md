# Plan tracker: Lab round B1 (When: the wall's shared time, and the city grows; calls 178, 181; study `_4.8` §2, §5, §6 P10.T1)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- B1". Scratch: `...scratchpad\b1\` (print `b1\cap\time.png`). One heavy run at a
time (the `HEAVY_RUNNING` lock, name `builder-b1`; free memory > 3 GB, CPU < 40 %). No git writes. 8642 stays up. Do not touch `hero/`,
`__cond.md`, `IPCE/`, `___todo.md`. New voice lines registered only. No self-test, no FULL or core tier. No size or performance work. No paid media.
A foundation (call 178): every later round reads its state and API. Built to 80 %; the rest under "To 100 %".

## Where it lives (decisions)
- `world/time-plan.js` (pure, Node-tested; Unity PROPOSED `WallTimeDefinition`, `TimeAxisDefinition`, `TimeStop`, `TimeRule`, `PlaceTimeRule`,
  `TimeTag`, `TimeValidator`): `D.wall.time` (the Years axis: 1147, c. 1500, 1580s, c. 1700 home, 1755, 1758, today; the Day axis declared:
  dawn, morning (home), dusk (the Dusk moment), night), `parseDate` (moved from the sort), `axisOf`, `stopYear`, `timeAt(axis, v)`,
  `timeStop`, `timeYear`, `axisStops(axis, ctx)` (by importance: Fun 1, Expert all), `placeAt(place, year)`, `whenFits(tag)`,
  `depictsOf(rec)`, `timeProposals()`, `timeProblems()` (replaces `actsProblems`' fixed order; adds the axes' checks and the Depicts label
  check); the one clock: `G.time` (a position per axis, `zoom`, `by`), `setTime(axis, v, by)` (refuses no `by`), `timeHome`, event `timeChanged`.
- `world/time-control.js` + `.css` (new; Unity `TimeControlView`, a UI Toolkit Slider with tick elements): the control extracted from
  P10.9's slider: ⌂ As painted, ticks from the axis (journey host: the acts' stops; ✦ host: the visible stops), Done, 25 s; the four looks,
  text L (ticks as dots, the stop's name large); Calm / RM snap to stops; a glide home (RM cut). ✦ › Through time. Its lines. Places › 3.1
  The wall › Time (part `wall:time`, in place: the axes and stops as accordions, Automatic proposals with Accept · Hide, each row's ▶).
- `world/time-wall.js` (new; Unity `MarkerPresenter` time layer, `TimeTag.Fits`): the readers on the wall: markers through time (hide /
  ghost / always before built, appear with a pop, Lost look after lost; Calm / RM fade), the cue Time and date (a use's When), Dusk on the
  Day axis; the When rows: 2.4 Markers › Through time (part `mk:time`), 3.3.1 Lost (beside Built, `world-rows.js`), 3.3.5 a use's When
  (`wrUseRows.after`), 3.3.7 a block's / row's When (beside Shown and Topics, `marker-tab.js`), 5.1 Depicts (`media/library.js`).
- `world/wall-acts.js`: the acts read their stops from the axis (`actStops`), draw from `G.time`, open the time control (journey host).
- `world/game-plan.js`: the sort calls `parseDate` (no `sortEra`). `core/content.js`: the palace's Before and After Today = `h7_act4_today`.
- `world/time-scenes.js`: tm_grow, tm_home, tm_fun, tm_cue, tm_editor (+ ct_acts reads `G.time`). `tools/effects_check.js`: `timeProblems`.
- Tests: `tests/test14f.js` (Node, MUTATE), `tests/test14g.js` (feature file: the five scenes + Editor, MUTATE); test14b's [slider] moved to the new API.
- Editor index (proposed to the Architect): 3.1 The wall › **Time** (new part); 2.4 Markers › **Through time** and the **Lost** look; 3.3.1 ›
  **Lost**; 3.3.5 a use's cue Time and date › **When**; 3.3.7 a block's / row's **When**; 5.1 a record's **Depicts**.

## Steps (brief order: 1, 2, 4, 3, 5, 6, 7, then the tests)
- [x] 1 the wall's time (built: time-plan.js D.wall.time, G.time, setTime/timeAt/axisStops/placeAt/whenFits/timeProblems; effects_check runs timeProblems; parseDate moved, test13i + test14b [slider] moved, both green): the five pieces on it (acts, Timeline dates, Built/Lost, Dusk, the cue)
- [x] 2 (built: Lost in 3.3.1, Depicts in 5.1 + the label check that caught the palace's 1757 Today; fixed to h7_act4_today; rp4's cue Time and date until 1755; blocks'/rows' When rows) When on content: places Lost; media Depicts (+ the build's label check; the palace's Today fixed); uses' When; blocks' / rows' When (data)
- [x] 4 (looked at: pr1 cramped one row -> three rows: the stop, the track, ⌂ · Done; lifted above the guide's figure; end labels inset) the time control (time-control.js): ⌂, ticks by importance, ✦ › Through time, after the acts; four looks, text L
- [x] 3 (looked at: 1147 two places, c. 1500 four, 1755 all struck, 1758/today hollow + "until 1755" (Expert); edge pointers and a place's uses follow; labels kept above the control) the wow: the city grows (markers through time, Lost look, Through time mode; Calm / RM fade)
- [x] 5 (looked at: 3.1 › Time with 5 proposals, collapsed stops; 2.4 Through time; Lost in 1755 proposed; Depicts 1757 proposed; Accept = one Undo step) the Editor: 3.1 › Time (axes, stops, proposals, ▶), 3.3.1 Lost, 5.1 Depicts, 2.4 Through time
- [x] 6 call 181 (carried below; test14e's end_card flaky added): nothing to build; P10.10's "To 100 %" carried forward (+ test14e's flaky end_card)
- [x] 7 (words.js: tc_offer, tc_home_line, tm_grow, tm_lost; Fun + Expert, EN + PT; UI words tc_title, tc_menu_line, tc_home, tc_done, tc_aria, tm_lost_tag) new guide lines registered (offer, As painted, growing Fun / Expert, lost)
- [x] tests: test14f ALL PASS 21 + 9 MUTATEs red; test14g ALL PASS x3 (runs 2-4; run 1's 3 reds one cause, fixed) + 5 MUTATEs red; green alone: 14b (moved [slider]), 13i (moved parseDate), 14c, 14d, 14e, 14a, 12s, 8u (moved: 139 scenes); test9x alone (see Notes)
- [x] print b1/cap/time.png (5 looks x the city at each stop, As painted, the card's true Today, the Editor's Time, Through time, Lost in, Depicts); docs (PROTOTYPE_STRUCTURE, STATE_MAP, tests/README); merge plan 182 "B1 done"; build at 0 (build6)

## Notes
- Build at 0 at the start (b1/build0.txt); build3 at 0 after steps 1-2 (the lists check made the presence states before/standing/struck/gone and the field lostIn).
- test14g run 1: 3 reds, one cause: Accept made two Undo steps (the Editor's click step + my undoSnap); undoSnap removed, run 2 ALL PASS.
- Reduce Motion's arrow keys stepped a tenth then snapped back (never moved): they step a whole tick now (build6; test14g run 4 green).
- test9x alone: [name] green (no guide name in the new texts); [voice] 2 reds, only the 8 new lines x EN/PT not rendered yet (1991 of 2007): the Architect's Ryan · Duarte render.
- No strays (node, Edge), 8644 not started, the lock free, 5.9 GB free; build7 at 0; 8642 up. Round done: report sent.

## To 100 % (call 178: built to 80 %; the rest for the final 80 -> 100 % phase)
- (B1) Fun's city growing: Fun's track starts at c. 1700 (its three ticks), so Fun never drags before the painting (question 1 in the report).
- (B1) Fun's picture ticks (thumbnails from the stops' stills) and the guide holding a lever; the guide counting the markers as they pop (Fun).
- (B1) Expert's era bands under the track (8.2's eras), the true-spacing switch and the durations between stops.
- (B1) The 3D model on the wall (rp1, The palace rises) and the scene's own patches do not follow the presence rules (only the markers,
  the pointers and a place's Wall Life uses do).
- (B1) The Timeline block's "Now" picture and the Header's Split then and now are code literals (now today's photo): make them data and
  put them in the Today label check; the check reads only a Before and After's After labelled Today (a Before label, a caption's year not).
- (B1) The fixed rules not built yet: home after a 30 min pause, home at a tour's end (J4, the Time in the card round), one control on screen.
- (B1) G.time holds indices: an Undo that adds or removes a stop sends the wall home; a stop-id position would keep the visitor's stop.
- (B1) The label resolver crowds when several long "· until 1755" names meet (the long wall); a shorter Lost tag or a tag on focus only.
- (B1) Calm's growth "an era at a time, all at once" (today each place fades on its own at its year); the Day axis's control and dial (the Time 80 % round).
- (B1) One stray page error in a look capture at an extreme camera zoom (0.3): "drawImage ... a canvas element with a width or height of 0" (not reproduced).
- (P10.10) Azu's postcard pose: a held raised-hand pose frame (call 181 a: the ledge pose with his still is accepted at 80 %).
- (P10.10) The real front camera in the Lab (getUserMedia behind a tap) beside the stand-in picture; the selfie's face-free layout checked with it.
- (P10.10) The album's "New medal!" toast over the keepsakes sheet at a route's end (delay the toast or the sheet while one shows).
- (P10.10) What next?'s keepsakes row on card tours (call 181 b keeps it on every tour): the panel's tests 9v, 9w, 9z, 10p, 10u, 11f, 11i not run.
- (P10.10) The walked log saved with the route (rtSave keeps done / skipped / partial / order only), so a resumed visit's card keeps its early path.
- (P10.10) The visit card's empty middle when few rows show (balance the layout); the stamps' names for a screen reader.
- (P10.10) test14e's end_card flaky ("What next? has no visit card" once, green on a second run alone).
- (P10.10) test12r tw_spot ("As is, the tram") red alone; tw_word; test12g [inplace], test13h [roles] [editor] (stale).
- The old handed-off FULL list (P10.7g-P10.9: test10m, 10n, 11n, 10y, 12b, 9b, the tags and Shown, routes and the strip, the tour's words,
  test10x, 10h, 12m, 9s, 9i, 8n, 11q, 11v, 11l; flaky 13y ask_quiz, 9da) waits for the final phase (call 178 d).
