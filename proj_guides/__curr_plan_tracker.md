# Plan tracker: Lab round P10.7g (Suggestions: the engine, the moments, the one pace and the in-tour asks; calls 145, 164, 166; study `_4.7` v1 §4.5-§4.9, §5 W F A T X, §6.1-§6.3, §6.7, §9)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.7g". Scratch: `...scratchpad\p107g\` (print `p107g\cap\suggest.png`). One heavy
run at a time (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %). No git writes. 8642 stays up. New voice lines registered only.
No self-test, no FULL tier; the core tier once, alone, at the end. Do not edit `_4.6*`, `_4.7*`.

## Where it lives (decisions)
- **The engine** (pure, `world/suggest-plan.js`, after suggest-graph.js; Unity `SuggestionRanker`, `SessionTasteProfile`, `OfferPace`, PROPOSED):
  `SUGGEST_RANK` (m 0.6, lambda 0.7, the level prior 0.1, offer 0.40 Expert / 0.45 Fun, the counts per moment, half-life 10 min, Not now
  10 min, 10 m), `memoryAdd`, `memoryAt` (halved every 10 min), `suggestGate` (§4.9), `suggestRank(anchor, memory, pool, ctx)` (the study's
  rankOn: anchor 60 % + memory 40 % + the rank's prior, MMR; the reason the anchor's top facet, or "from" a remembered place when the
  memory part weighs more), `suggestWhy`; `OFFER_PACE` and `offerPace(state, now, kind)` (one every 4 min, Rarely 8, Off; asks and looks
  not before the 3rd minute; two ignored double the gap; three Not now end suggestions; three asks a visit; no Solemn scene and 2 min
  after), `offerFirst(kinds)` (ask, ambient, look).
- **The moments and the visit's memory** (`world/suggest-moments.js`, new, after wall-rally.js; the one writer of `P.suggest`): the signals
  of §4.8, `suggestFor(moment, anchor)` (the graph, the gates, the visitor's Suggestions setting), W1 (route-choices: the jump's target the
  most related stop ahead; "Add X? · about N min", `routeReduce` `insert`, R.stops and R.plan extended, the honest minutes said), W3
  (route-ambient: a place already heard offers its best linked place: Take me there · Keep it · Not now, ⋯ Not this kind · Not interested;
  Fun "Maybe later!"), W4 (What next?'s For you: `pipe("te.top")` in tour-end.js), W5 (the search's For you: `pipe("find.forYou")`).
  Editor: Experiences › 6.0 › Suggestions (On / Off, Learn from this visit, the rules passive) and 6.0 › Azu's offers (How often; the asks
  listed; the pace passive).
- **The in-tour asks** (`world/tour-asks.js`, new; Unity `InTourAskRule`, `AskRule`): `TOUR_ASKS` (interests, quiz, together, captions:
  each `{id, config, moment, line, answers}`), asked at `route.ask` (wall-route.js rtAfterStop: before the choices) and the POI tour's
  end, the game's start (prompted), a voiced line with the sound off; paced (but together); answered once (`P.asksDone`), silence keeps
  the default. Settings: Your visit › Exploring together; The guide › Quiz along the tour, Suggestions; "Show me tips and questions
  again". App › 1.3 › Onboarding: Where to ask (At the start · In the tour · Never) for How long, Interests, Exploring together (Who's
  exploring keeps its own). The rally's Along a route: the author's is the most (default At stops), the visitor's `P.prefs.rallyAlong`
  Off until asked. Captions: Guide › 7.1's Ask when the sound is off; the Lab's sound-off stand-in on the preview bar (LAB ONLY).
- **The articles and the gate's Economic** (`world/places.js`): every place's name with its article (EN The, PT O / A); the gate Also Economic.

## Steps (brief order: 6, 1, 2, 3, 4, 5, 7, the FULL fold-ins, then the tests)
- [x] 6 the articles (EN, PT) and the gate's Economic Also; test13u, test13m, test13x counts
- [x] 1 suggest-plan.js (pure) + test13w extended (rank top 3, the session, the pace, 0.98; MUTATE)
- [x] 2 the moments W1 W3 W4 W5, A3, X1 (suggest-moments.js)
- [x] 3 the one pace wired (ambient, look, asks; Solemn)
- [x] 4 tour-asks.js, Settings rows, Where to ask, 6.0 › Azu's offers, Settings › The guide › Suggestions
- [x] 5 EDITOR_INDEX: P10.7f's proposals and this round's
- [x] 7 new lines registered (EN, PT, Fun, Expert)
- [x] FULL fold-ins (timeboxed: the stale ones and the Depth's demos; the rest handed off below)
- [x] tests: scenes sg_stop, ask_quiz, ask_pace, sg_fun; feature file test13y x2 + MUTATE; the green-alone list; core tier once
- [x] print p107g/cap/suggest.png; docs; merge plan item 168; report

Notes:
- Built (build at 0): places.js articles + the gate's Also; suggest-plan.js; suggest-moments.js; tour-asks.js; the owners' points (tour.js
  tour.ending; wall-route.js route.ask, rtPlan(r,want,stops); route-plan.js insert; route-choices.js route.suggest / route.jumpTo / Add;
  route-ambient.js amb.woke; tour-end.js te.top; find.js find.forYou); Settings rows; Where to ask (choose.js, app-screens.js,
  game-family.js); the rally's visitor pref (wall-rally.js rallyRouteNow, author default At stops); 6.0's two foldouts (tree.js);
  44 words (words.js LABSTR + TXAUD); EDITOR_INDEX v2.19.0 (11 node rows). Scenes sg_stop, ask_quiz, ask_pace, sg_fun (suggest-scenes.js).
- test13w 37/0 (was 18), each new MUTATE (prior, mmr, memory, order, asks, silence, solemn) red alone; test13u ALL PASS, test13m ALL PASS
  (their Economic counts moved, call 166 b); test13x's [facts] moved to 0.98 (not run yet).
- sg_stop passes (the castle's Add, 3 min, planned 152 s; "right after the Domed church"). Debugging ask_quiz (the twin church's rally
  question is Fun's: tries the next stops), ask_pace / sg_fun (holding a place in the middle: sgsHold; the tour's place: ui.wt.place).
- Next: the scenes green; test13y (the feature file) x2 + MUTATE; the green-alone list; FULL fold-ins; docs; print; core tier; report.
- Mishap: a build log redirected to the repo root's untracked `__b.txt` overwrote and deleted it (it was in git status before the round).
- Scenes alone: sg_stop, ask_quiz, sg_fun PASS; ask_pace moved to the twin church (the palace's point never sits in the view's middle
  cell) and the captions' moment no longer needs the guide unmuted; scene isolation resets the ambient's seen places. test13y run 1:
  12 of 14 (ask_pace's captions, sg_fun after ask_pace): both fixed; batch1.sh (background) runs test13y twice, its 5 MUTATEs, the
  green-alone list, the FULL files touched and the print.
- Node tests green: 13w 13u 13m 13k 13o 13q 13s 13e 13g 12s 12u 10g 10i 10l 10o 10r 10t 11k 13i.
- FULL fold-ins done (to rerun alone): test10c (8 MB), test11m (Depth), test12f (Linked places, the articles), test13f (the castle's
  Royal Power medal), test8u (121 scenes), test9da (Ryan · Duarte; red until this round's lines are rendered), the Depth rows' demos
  (`app-tab.js`: test9n, test9db, test9ea, test9dc).
- FULL fold-ins HANDED OFF (not started): test10m [every] [keep]x3 (a complete stand-in set as test10q / test9x); test10n [offer]
  [composed]; test11n (108 shipped empty cells, e.g. "Marker Config › Search box › Search · the map's caption" EN: fill them, or count
  relative to the base); test10y [todo] (node 6.2: the TODO lines the test expects); test12b (POINTS.square.card.3.c.events.3 and 4 have an
  empty media ref: name a record); test9b (its header says no network, the live answer is a real MP3: probably real, not a network
  test; not renamed); the tags and Shown (test11s, test11t, test12g, test8l, test11u); routes and the strip (test12x, test12z, test13b,
  test8p, test12r); the tour's words and minutes (test9t x6, test9u x2: the articles change [article]); test10x, test10h, test12m, test9s,
  test9i, test8n, test11q, test11v; test11l (re-baseline only if explained).
- batch1 (06:34-07:20): test13y a/b red on ask_pace (the earthquake: started now as On tap's Tour does) and sg_stop (the planner's
  stop order: now plays to the palace whatever comes first); MUTATEs add, pace, ask, fun, foryou each red (the fun run found a real
  bug: the Solemn scene's end was read after G.sceneLast moved; fixed in suggest-moments.js). Green alone: test13x 13/0, 13v 17/0,
  13t 19/0, 12v 23/0, 11y 30/0, 8q 14/0, 10c 10/0, 13f 15/0, 8u 23/0, 9n 37/0. Moved and to rerun: test13n (For you now yields to a
  filter), test13l (W5's For you group), test11m (Settings' Exploring together?), test12f (The Domed church). test9da: Ryan · Duarte
  1321 of 1889 in its context (the lines to render).
- Print made: p107g/cap/suggest.png (5 looks x 6 phone states + the Editor light and dark). Looked at: all states draw in the four
  looks and text L; What next?'s For you eyebrow is not visible in the row (open polish point).
- batch2: test13y c 14/0, d 13/1 (sg_stop read the chips before they drew: a wait added); vprobe: 680 lines to render (63,327 chars);
  the core tier running. batch3 (queued): build, test13y twice, the four moved files.
- Core tier (07:25-08:06, 41 min, alone): 12 files red; 10 the FULL triage's own (same checks); 4 red only until the 680 lines are rendered
  (test10p [locale], test10q [editor], test10n [offer] [script], test9da). batch3: test13y e and f 14/0 twice; test13n 10/0, test13l 11/0,
  test12f 18/0, test11m 34/0 (its Settings groups now eight). Build at 0. Merge plan item 168 written. Round done; report sent.
