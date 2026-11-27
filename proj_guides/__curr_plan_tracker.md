# Plan tracker: Lab round P10.7t (the visit's time: importance, the real times and the Editor; calls 143, 145, 147; study `_4.6.1` v1.1 §5, §6.2-§6.4, V3, V8-V10, §9; `_4.7` §6.6)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.7t". Scratch: `...scratchpad\p107t\` (print `p107t\cap\time.png`). One heavy run at a
time (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %; from 23:30 the Architect's FULL tier holds it ~4 h: build only). No git
writes. 8642 stays up. New voice lines registered only. No self-test, no core / FULL tier. Do not edit `_4.6*`, `_4.7*`, `_2.3*`.

## Where it lives (decisions)
- **Thresholds** `DEPTH_LEVELS {quick:3, classic:6, deep:10}` in `core/scope.js` (the one reader of what shows). `tags.imp` (1-10) replaces
  `tags.len` "classic"/"deep"; Never stays `tags.len:"none"`; `tags.more` = a block's / step's Tell me more importance; `tags.interests` = its
  interests (moved from `D.wall.tags` / `step.topics`). `scopeImp(item)`; a step: its own imp, else its item's (the item gates only audience
  and Never for a step with its own words).
- **M3** (`scopeImpM3`, pure, + its table `IMP_M3` as data) a branch of `scopeTagsMigrate`: classes W/G/V/T, the heart, opening words, a
  game's answer (`ans` on quiz blocks / steps), the guard; the written tour's read steps write their item; Tell me more 7 (pictures) / 8.
- **levelRank(p)** in `world/places.js` (Node-loadable) beside the levels; `D.wall.levels[i].priority` 1/2/3; readers: find-plan, pointing,
  world.js labels, rtValue, the fill. Marker Config › 2.2: Priority row + passive "Used for".
- **Interests**: `D.wall.terms` rows of `kind:"interest"` (the seven); `wallInterests()`; See it as, Settings, Choose read them;
  `placeInterests(p)` (roll-up weighted by seconds) in `world/visit-time.js`; `rtValue` fixed.
- **The estimator** `lineSecs(text, speed, lang)` in `services/voice.js`; `stepSecs`, `rtSecs`, `atSecs` call it.
- **The fill** in `world/route-plan.js`: `routeUnits`, `routeFillOrder`, `routeTellAt`, `routeNotchFor`, `routeLevelTimes`, `routeRefill`,
  `routeOverNotice`, `routePlan(stops, {level|target|notch}, o)`. Retired: `ROUTE_PACE`, `ROUTE_LENS`, `routeStopTrim`, `routeFitSecs`, `routeFit`,
  `routeReduce`'s fit path, `routeLate`, `rtLeft`, `rtCap`, `rtFitCtx`, `rtFloor`, `rtPace`, the drop offer (`rt_drop*`), `rt_late`,
  `D.app.times.*.minutes/stops/stopS`, App › 1.1's three rows.
- **The experience's Depth** (call 147 a) `world/visit-time.js` `depthOf(len)`: blocks imp <= th shown on the card, th < imp <= th + extraImp
  behind the card's "More of this place" (one tap, in place); places rank <= rank(len) + extraLevels shown. App › 1.1: per level "Places up
  to level" and "Prepared beyond: +levels, +importance" (`D.app.depth`). Choose and Settings show the real times.
- **Editor**: `kImp` (the two-click dropdown, coloured groups, Never chip) in `editor/kit.js`, on each block's and step's collapsed row
  (3.3.7, 3.3.8); kTags keeps Audiences (+ Never); the POI header chip "1 · Hub"; passive times on the Guide script header and each row; 6.1's
  three times and notches; passive checks.

## Steps (brief order 1, 2, 3, 4, 5, 7, 8, 6, 9, then the tests)
- [x] 1 the one estimator `lineSecs` (services/voice.js; stepSecs, atSecs, rtSecs call it)
- [x] 2 `tags.imp`, M3 (scopeImpM3 + IMP_M3, impM3Place; `ans` on the quizzes, g9 ans g4; scopeMoreImp), readers (scopeTagsOff, stepShown, stepFits, rtInfos, tmLover, guidance words), kImp + kTags in kit.js (+ kit.css), listeners in audiences.js; Deep blocks t_deep q_deep v_deep (Deep only)
- [x] 3 Priority + `levelRank` (places.js) + readers (find-plan, pointing, world.js labels) + 2.2 Priority row and Used for
- [x] 4 interests as Terms (terms.js termsOf/wallInterests, 8.2 interestRowsHtml, 4.7 passive), Interests row, interestRollup (places.js), placeInterests (visit-time.js), rtValue fixed
- [x] 5 the fill (route-plan.js) + retirements (wall-route rtPlan/rtInfos/startTour.before, route-choices drop, wall-welcome, route-lead, route-scenes wt_time/wt_welcome, profile times, app-tab 1.1, words rt_drop* rt_late)
- [x] 7 Classic -> Normal (length_classic, LENGTH_NAMES, scope bar Depth, 1.1 default, scheduler, wall-scene)
- [x] 8 Editor: kImp on block/row/step rows (+ Tell me more in the foldout), POI chip, Guide script head (times, bar, level, interests, checks), 6.1 Plays at / notches / checks
- [x] 6 Depth: visit-time.js depthOf/depthPlaceOk/cardItemShown, card More (audiences.js), Choose + Settings real times, 1.1 Places + Prepared beyond
- [x] 9 lines: depth_pick_quick/classic/deep (Fun + Expert, EN + PT; registered in choose.js voice.lines); UI word depth_more
- [x] test13o (Node) all pass, 8 MUTATEs red; Node guards updated + green: 12u (MUTATE=1 8 red), 13c, 12y, 13a, 13k (Terms parse); test13p 11/0 (1st run); `vt_rank` in world/route-scenes.js; 12v updated (plan, editor rows); runs1 = 13p 2nd, 13n, 13l, 13j, 13h, 12v, 11y, 8q (background); runs2 = 13p MUTATE=1, the print, then 13b 13d 10k 12z 8m 11r 12h (to name reds). Was: `vt_rank` scene; test13p (feature, MUTATE, twice); 13n 13m 13l 13j 13h 12v 12u 13c 11y 8q
- [~] print `p107t/cap/time.png` (look.js + compose.py, in runs2); [x] docs (PROTOTYPE_STRUCTURE rows + visit-time.js, tests/README, STATE_MAP); [x] merge plan item 152; [x] report (handed back)

Notes:
- Probe (in page): wall tour 2.0 / 4.8 / 6.2 / 8.1 (Deep grew by the 3 new Deep blocks), 31 notches; palace head = study V9 example; Quick card 5 behind More.
- Storage of interests kept in D.wall.tags[ref] / step.topics (not moved to tags.interests): fewer breaks; open for the Architect.
- Tests to update after the engine: 12u, 12y, 13a, 13b, 13c, 13d, 10k (minutes slider), 12z (rtPace), 8m/11r/12h (topics list moved to 8.2).
- runs1: 13p 11/0, 13n 10/0, 13l 11/0, 13j 9/0, 13h 12/0, 11y 30/0, 8q 14/0, 12v 21/3 (voice regex Classic->Normal fixed; [jump] rerun alone in runs3).
- runs2: 13p MUTATE=1 8 red; the print made; reds outside the brief's list, testing retired features: 13b (floor, drop), 13d (late joiner, drop), 12z (rtPace), 10k (the Quick minutes slider), 8m (4.7 topics editor, chips), 11r (topic names list); 12h green. Handed to the Architect.
- runs3: test12v 22/2 alone: voice fixed; [jump] still red (after a jump from the palace the teleprompter holds the arrival line; the link lands, jl and jarr true) -> open for the Architect (HEAD rerun to tell if it is this round's). Print redone (frames 3/4 scrolled to the blocks).
- Review fixes: test12v [jump] was this round's (HEAD 12v ALL PASS on a read-only copy, 8644) -> R.saidLink kept through the guidance's delayed redraw; Next up skips the Depth's hidden blocks; 13b 13d 12z 10k 8m 11r rewritten (runs4: 12v 23/0, 10k 16/0, 8m 19/0, 13p 11/0; 12z 17/0 alone; runs5: 13b 13d 11r).
