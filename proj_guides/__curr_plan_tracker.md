# Plan tracker: Lab round P10.9 (The city through time, and the show for everyone; calls 118 Q8, 173, 174; study `_4.5` §4 (E) E3, E2; `_4.4` §4)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.9". Scratch: `...scratchpad\p109\` (print `p109\cap\time.png`). One heavy run at a
time (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %). No git writes. 8642 stays up. Do not touch `hero/`. New voice lines registered
only. No self-test, no FULL or core tier. No size or performance work. No paid media. Build at 0 at the start (p109/build0.txt).

## The show's flow (analysed first, brief 2)
- **The offer** (the route's finale at Quick 45 s, Classic 75 s, Deep 90 s; or the ✦ menu): Azu's line with the length, then ONE tap starts it:
  the first time this visit, the chips are the two ways, "On your phone, like a film" · "On the wall", plus "Not now"; once a way is
  picked (remembered for the visit, `sgMem().showWay`), the chips are "Show me" · "Not now". Without the camera only the film exists (no ask).
  Not now closes it (the show stays in the ✦ menu; the one pace never offers it again this visit).
- **The film** (Unity: RestView's quad + a Cinemachine camera per shot on the WallMoment Timeline, blends between shots): the rest view opens
  on the whole wall (letterboxed), then glides to each shot as its parts start (the same shots as the aim), and ends on the palace; Reduce
  Motion cuts; the phone can be lowered (the film ignores the pose); the camera pose comes back at the end.
- **On the wall** (Unity: AR Foundation's live camera; the good spot from the tracked pose and the frustum; the aim a UI Toolkit reticle at
  `Camera.WorldToScreenPoint` of the shot's anchor; the arrow the pointers' edge arrow): first the good spot: Azu asks to step back and to
  the side, a meter shows how much of the show's span is in view (target 70 %) and which way to step; at the spot (or "Start here") the
  show starts. During it the aim target (a pilot's sight) sits on the shot's middle, an arrow at the edge when it is off the screen, Azu
  points; a shot the visitor misses is logged, never replayed.
- **The tour's strategic end:** the planner's soft rule (the finale is a show): among near-equal orders, end at a far end of the stops
  (`ROUTE_FLEX.show_end`, a small weight; pins, kept order, a jump and blocked stops always win).

## Where it lives (decisions)
- `world/time-plan.js` (new, pure, Node-testable; Unity PROPOSED `WallSceneActs`, `ActsRule`, `TimeSliderRule`): E3's acts on the quake
  scene (`sc.acts`: c. 1700 · the earthquake · the rebuilding · today, each its seconds per visit length, its forms, its still, its record and
  label), `actsPlan(sc, quakePlan, ctx)` (act 1 first, the quake's parts shifted after it, acts 3-4 on the palace's region; Quick acts 1-3 in
  40 s; Calm / Reduce Motion four stills, one an act), `TIME_STOPS` / `timeAt(v)` (the slider's four stops, continuous), `actsProblems`.
- `world/wall-acts.js` + `.css` (new): the acts drawn as region patches (act 3: the tinted repaint revealed along the tile grid with the
  arcades rising; act 4: a crossfade to today's look; a picture record when one plays), the act's label in the top bar (Reconstruction ·
  AI / Reconstruction / the photo's credit), the acts' lines, the time slider after the scene (phase `slider`), the Editor's Acts rows on
  Places › 3.1 › On the wall › the scene (in place). `world/wall-scene.js`: the frame's hooks only (the plan through `wsPlan`, the
  rebuilding at act 3, the slider phase).
- `world/moment-plan.js`: `showShots`, `filmPath`, `spotGuide`, `MOMENT_RULES` additions (pure). `world/show-watch.js` + `.css` (new): the two
  ways (the offer's chips, the film, the good spot, the aim target and arrow, the lines). `world/wall-show.js`: Quick's finale, Not now.
- `world/route-plan.js`: `routeEndCost` (the soft rule); `world/wall-route.js` `rtCtx` passes the ends when the finale is a show.
- `core/media.js`: MEDIA_SOURCES in the library-first order, each kind's sources in that order, Stock the default where the kind has it;
  the heroes' draft records (`labDraft`: a draft the prototype plays, call 174 d) and `mediaRung`'s prototype rule.
- `world/wall-life.js` / `wall-hosts.js`: the Repaint host plays a picture record with the grid reveal; the Hinged host lays a cover
  record under the door (with the grain pass); `world/places.js`: rp3 gets the quay's living take, new uses rp6 (the palace in colour) and
  tw4 (the door opens).
- `world/time-scenes.js` (new, Lab only): ct_acts, ws_film, ws_ar, ws_quick, hero_wall. Tests: `tests/test14b.js` (Node, MUTATE), `tests/test14c.js`.

## Steps (brief order: 2 (flow first), 1, 3, 5, 4, then the tests)
- [x] 2 the show for everyone: pure rules, show-watch.js, Not now, Quick's finale, the strategic end (built; scenes being probed)
- [x] 1 E3: time-plan.js, wall-acts.js, the frame's hooks, the slider, Editor Acts, Make media's source order (built)
- [x] 3 the heroes' drafts: the quay plays draft b's finished MP4 as it is (no H.264 encoder on this PC for take 3's finish: imageio-ffmpeg absent, Playwright's ffmpeg has no libx264); cover patch + grain (tw4); palace colour take 2 (rp6); H7 read: acts 3-4 play its picks
- [x] 5 new lines registered (EN, PT; words.js + voice.lines in wall-acts.js, show-watch.js, wall-show.js)
- [x] 4 fold-ins: a tap frees a scene's voice; test12j real, fixed (tour demos face the place), green alone; test13b green alone (scroll to the tour row, clock topped up); test12r's quake crash gone in 4 runs, its console tw_spot / tw_word red inside the file (handed off); test12g, test13h stale (handed off); test12s moved (the drafts' credits fixed)
- [x] tests: test14b ALL PASS + 8 MUTATEs red; test14c run 2 ALL PASS (run 1: one selector fixed) + 6 MUTATEs red; green alone: test12q (moved), 14a, 8u (moved), 13z, 13y, 13x, 13u, 12s (moved), 11y, 8q; reds: 12r, 13b (batch2 reruns)
- [x] print p109/cap/time.png (five looks, 13 phone states, the Editor's Acts and How to watch); docs (PROTOTYPE_STRUCTURE, STATE_MAP, tests/README); merge plan item 175; final: test14c green a third and fourth time (test14c_c, _e), build at 0 (build11), no strays; report sent

## Notes
- Build at 0 (p109/build0.txt, then build6). New: world/time-plan.js, wall-acts.js(+css), show-watch.js(+css), time-scenes.js, tests/test14b.js.
  Changed: wall-scene.js (wsPlan, scene.acts, wsRebuildStart, scene.after, ws.chips, ws.topLabel, hold, Not now), wall-show.js (Quick
  finale, ask, How to watch rows), moment-plan.js (shots, film, spot), route-plan.js (soft end rule), wall-route.js (rtCtx ends),
  wall.js / main.js (cam.zoomRange), wall-life.js (repaint file + grid reveal, hinged cover + grain, cued transitions ramp), effects.js
  (wl_colour), places.js (rp3 media, rp6, tw4), media.js (MEDIA_PROTOTYPE + labDraft, source order, 8 records), make.js (sources),
  words.js (24 words + Expert cells), moment-scenes.js (wmsSetup keeps the film), effects_check.js (actsProblems), build.py.
- test14b ALL PASS; its 8 MUTATEs each red (2-3 checks).
- H7 READY.json read (12:43): act 3 = h7_act3_ai_take1 (Reconstruction · AI), its library pick h7_act3_vista the other choice; act 4 =
  h7_act4_today (photo, CC BY 4.0, credit shown).

## FULL fold-ins handed off (P10.7g, P10.8, P10.9; each still to do)
- P10.9's: test12r [scenes] tw_spot (As is, the tram) and tw_word inside the file; test12g [inplace] (the tags became importance numbers: the test's Deep only); test13h [roles] [editor] (Exploring together's ask moved, P10.7g).
- test10m [every] [keep]x3 (a complete stand-in set as test10q / test9x); test10n [offer] [composed]; test11n (108 shipped empty cells:
  fill them, or count relative to the base); test10y [todo] (node 6.2: the TODO lines the test expects); test12b (POINTS.square.card.3.c.events.3
  and 4 have an empty media ref: name a record); test9b (its header says no network, the live answer is a real MP3); the tags and Shown
  (test11s, test11t, test12g, test8l, test11u); routes and the strip (test12x, test12z, test13b, test8p, test12r); the tour's words and minutes
  (test9t x6, test9u x2: the articles change [article]); test10x, test10h, test12m, test9s, test9i, test8n, test11q, test11v; test11l
  (re-baseline only if explained). Flaky (P10.8 makes their waits deterministic): test13y ask_quiz, test9da's drag and Compact.
  P10.8's: test12j [matrix], test12g [inplace], test13h [roles] [editor] (decide stale or real).
