# Plan tracker: Lab round P10.7 (the quiz rally, the timeline sort, the route's stamps; call 140; study `_4.5` G5, G6, G7, D19; `_4.5.1` §6)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.7". Scratch: `...scratchpad\p107\` (print `p107\cap\rally.png`). One heavy run at a
time (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %; from 23:30 the Architect's FULL tier holds it ~4 h: build only). No git
writes. 8642 stays up. New voice lines registered only. No self-test, no core / FULL tier. Do not touch `_4.6_*`.

## Where it lives
- `world/game-plan.js` (pure, Node-tested; Unity PROPOSED `RallyPlan`, `NearMissRule`, `SortPlan`, `BadgeRule`): `RALLY_RULES` (hold 1.2 s,
  tap pad, near pad, Fun 2 tries + stars, Expert 1 try + score), `rallyPick` (the bank filtered by audience, places, used; a stop's
  place first; n per length Quick 3 / Classic 5 / Deep 8), `rallyJudge` (right / near / wrong / none from a point and the candidates'
  boxes), `SORT_RULES` (3 tries; Fun 4 with pictures, Expert 6 with 1755 and the Pombaline years), `sortEra` ("c. 1500", "1580s",
  "1755" -> a span), `sortDeck` (one card a stop, then topped up, distinct eras), `sortJudge` (eras tie), `badgesEarned` (the work plan's
  trigger kinds: route completed, first of a category, first of a status, a count of places).
- `world/wall-questions.js` (new; Unity `GuideQuestion` assets on the wall): D19, `D.wall.questions` (10 questions, answers as places or a
  section, choices, explanation, EN / PT, Fun / Expert), Places › 3.1 The wall › Questions (the bank as its accordion, each in place).
- `world/wall-rally.js` + `.css` (new; Unity `QuizRally` over `GuideQuestion`): kind "rally" on 6.2; the ring held (the hunt's ring and
  settle rule), a tap on the wall, or a choice; near miss counts; the ladder (Remind, Come closer, I'll show you); along a route (a
  question at a stop via `route.afterStop`) or one finale; Expert score kept / Fun stars, Try again, co-op (game.between, game.stars);
  pauses for Ask and Solemn; the rest view's still form; Expert's Play offers the rally first and the hunt beside it.
- `world/wall-sort.js` + `.css` (new; Unity a UI Toolkit drag list, then the fly-back in world space): kind "sort"; a card per stop (route
  layer) or from every place; the strip (tap to swap, drag); Check, 3 tries, then the answer; the fly-back to each place (RM: fade).
- `screen/album.js`: the stamps (a route completed: its stamp; the badges `D.app.badges`, "Explorer" the first route), a Stamps set in the
  album, the sticker; `screen/you.js`: Expert's plain count "Stamps n of m"; `world/wall-route.js`: `route.completed`.
- Editor: 6.2 `GAME_EDIT.rally`, `GAME_EDIT.sort`; 6.0 › Games rows (code declarations); 3.1 › Questions (`wall:questions` in tree.js);
  App › 1.3 › Album › Stamps (proposed index change).
- Content: the square's Timeline gains 1775 and 1875 (Expert's six eras).
- Tests: `tests/test13i.js` (Node, MUTATE pick, near, sort, badges), console `wt_rally` (`world/route-scenes.js`), `tests/test13j.js`
  (feature, MUTATE, twice); test13h, 13g, 13f, 13e, 13d, 12v, 8q alone.

## Steps (brief order 1-6, then the tests)
- [x] 1 D19 bank + 3.1 Questions (`world/wall-questions.js`: 10 questions, 9 per audience; the accordion; tree part `wall:questions`)
- [x] 2 G6 rally (`game-plan.js` rules; `wall-rally.js/.css`: hold / tap / choice, near, ladder, Fun Try again + stars, Expert score + best, route stops (`rallyWants`, never the first stop) / finale, Expert Play offer, Explore, ✦; 6.2, 6.0); probe1/2 seen
- [x] 3 G5 sort (`wall-sort.js/.css`: a vertical list oldest on top, tap-swap + drag, 3 tries, eras, the fly-back with the view gliding to each place, the timeline drawn on the wall; a card a stop (`ui.srtGot`), the route's end after the rally; 6.2 cards in place, 6.0); the palace card has no Timeline block: cards from the river, the Torreão and the square (1775, 1875 added)
- [x] 4 stamps (`route.completed` in wall-route.js; `D.wall.badges` 5 + route stamps in album.js; the Stamps panel, "New stamp!" sticker, Fun's line; Expert You "Stamps n / m"; the Stamp's glyph)
- [x] 5 Editor rows (6.2 `GAME_EDIT.rally` / `.sort`, 6.0 via `exp.gamerules`, 3.1 `wall:questions`, 1.3 Album Route stamps + Badges `ab:<id>`)
- [x] 6 words + voice registry (45 rows, 26 Expert; registries in wall-rally, wall-sort, album)
- [x] build at 0; looks `p107/l1`, `l2`, `l3` (compact rally card so the ring stays clear; the sort a vertical list; models hidden while a game plays; "New stamp!"; the wrong line with a colon)
- [x] test13i (Node) 16/0; MUTATE pick, near, sort, badges each red
- [x] wt_rally (81 s) + test13j 9/0 twice (249 s, 251 s), MUTATE=1 5 red, MUTATE=stop [scene] red; batch a/b: 13i, 13g 16/0, 13e 20/0, 12v 23/0, 8q 14/0, 13h 12/0 (its Expert Play now the rally offer), 13f 15/0 (P.found holds stamps; wt_hunt presses the hunt in either offer); 13d [ambient]: the Off button sat under 6.0's sticky heading (clickDoc now centres) -> test13d 14/0 alone (`sum.c.txt`); test13j 9/0 a third time after the sort's end view (`sum.d.txt`)
- [x] docs: PROTOTYPE_STRUCTURE (3 new modules, game-plan, album, you, wall-route, route-scenes), STATE_MAP, tests/README, `_4.5.1` §6 P10.7 ✓
- [x] print `p107/cap/rally.png` (`p107/print.js`, `compose.py`): the rally and the sort in the five looks, the stamps, a stop's question, the Editor; 194 new lines (97 EN, 97 PT, 12,335 characters)
- [x] merge plan item **142** (141 is the Architect's call 141); the report
