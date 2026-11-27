# Plan tracker: Lab round P10.7b (one finder, suggestions as you type, one list; calls 137 e, 141 a, 143; study `_4.6` S1, S5, S10, §2.4, §5.2-§5.3, §8; `_4.6.1` §0, V10)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.7b". Scratch: `...scratchpad\p107b\` (print `p107b\cap\search.png`). One heavy run at a
time (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %; from 23:30 the Architect's FULL tier holds it ~4 h: build only). No git
writes. 8642 stays up. New voice lines registered only. No self-test, no core / FULL tier. Do not edit `_4.6*`, `_4.7*`.

## Where it lives
- `world/find-plan.js` (new, pure, Node-tested; Unity PROPOSED `PlaceFinder`, `SearchIndex`): `FIND_RULES` (5 rows, 4 at text L, one typo from
  5 letters, Recent 6 kept / 3 shown), `foldText` (lower case, accents off, EN and PT), `findEntriesOf` (places: names, keywords, category
  names, the synonyms of 8.2 Terms that touch them; sections; the hunt's details), `findQuery(entries, q, ctx)` (all words or any word; tiers
  name prefix > name substring > keyword > synonym > category > typo; kind order place > section > detail; then your section, the metres, the
  level, the wall's order; `ctx.hidden` ids left out), `findTypo` (Damerau 1).
- `world/places.js` `placeRow(p, o)`: the one place row (picture, name with its bold letters, category and symbol or its own line, the Coming
  soon badge, distance, ♥, chevron); Explore's Places, You's My list, the Mini's Stops and search's rows draw it.
- `world/find.js` (new; Unity PROPOSED `SearchFieldView`, `SuggestionListView`, `RecentSearches`): the field (a grid combobox: role
  combobox, aria-activedescendant, Down / Up / Right / Left / Enter / Escape), the popup (Main AR floating, Explore in place), at most 5 rows
  (4 at text L) + Ask Azu last, the live region (300 ms after typing pauses), S10's focus view (Recent for Expert with ✕, its empty line;
  Near you), the no-result line + one "Did you mean", `P.findRecent` (Forget clears it), `find.hidden` hook, Azu's lines once a visit.
- `screen/you.js`: My list (Saved renamed), `favHeart` (the one ♥), every ♥ through `favToggle`.
- `screen/main.js`: `mainResults`, `mainResultsHtml` gone; the field from find.js; `mainLookAt` (the camera's turn, shared).
- `screen/explore.js`: `xpMatch`, `xpPlaceRows`' builder and its input handler gone; the field from find.js; places by `placeRow` with ♥.
- `agent/tools.js`: `find` runs `findQuery` over the agent's targets (any word).
- `world/wall-route.js`: `rtListHtml` rows by `placeRow`; `explore.tourRows` with no filter.
- Editor: 2.6 › Search box (Suggestions, What it finds, Recent searches; a passive line; a passive check; its words Aa, owner `g:10s`);
  3.3.1 › Keywords (`pl:keywords`, EN / PT in place); 8.2 Terms (synonym groups, content); 1.3 › You: "My list".
- Content: each place's keywords EN / PT; synonym groups (church / igreja / sé, palace / paço, river / rio / Tejo, castle, gate, convent,
  house); the two Coming soon summaries ("its story is on its way").
- Tests: `tests/test13k.js` (Node, MUTATE fold, prefix, typo, cat, section, near, hidden); scenes `fs_suggest`, `fs_keys`
  (`world/find-scenes.js`); structure count `oldFinders` (check_structure.js); `tests/test13l.js` (feature, MUTATE, twice); test11x updated
  (its search checks); test13j, 13h, 13f, 13d, 12v, 11y, 8q alone.

## Steps (brief order 1, 2, 4, 3, 5, 6, 7, then the tests)
- [x] 1 the finder `world/find-plan.js` (+ build.py)
- [x] 2 `placeRow` + Explore / You / Stops switched (lists.js: role grid / rowgroup)
- [x] 4 one list: My list, `favHeart` (one ♥ handler in you.js), On tap's ♥ filled, words
- [x] 3 `world/find.js` + `find.css`: field, rows, keys, live region, Recent, empty states; Main AR (`mainLookAt`) + Explore; agent's find; old matchers gone
- [x] 5 Editor rows (2.6 Search box via pipe `find.editRows`, 3.3.1 `pl:keywords`, tree todos, 1.3 You › My list)
- [x] 6 content (keywords EN/PT on 7 places, Terms t3-t7, two summaries)
- [x] 7 lines + voice registry (14: 7 EN, 7 PT)
- [x] build at 0; looks `p107b/l1` (z-index fix: the popup over the pointers), `l2` (Editor)
- [x] test13k (Node) 11/0; MUTATE each of 7 red; MUTATE=1 8 red
- [x] scenes fs_suggest, fs_keys (pass); structure count `oldFinders` 0 (red on a re-added xpMatch); test13l 11/0 twice (63 s), MUTATE=1 8 red; test11x 30/0 (updated); 13j 9/0, 13h 12/0, 13f 15/0, 13d 14/0, 12v 23/0, 11y 30/0, 8q 14/0 (`p107b/logs/sum.a.txt`)
- [x] docs: PROTOTYPE_STRUCTURE (3 new modules + 9 rows), STATE_MAP (ui.find, P.favourites, P.findRecent, keywords, terms), tests/README
- [x] print `p107b/cap/search.png` (`p107b/print.js`, `compose.py`): 5 looks x 8 frames + the Editor (2.6, 3.3.1, 8.2, 1.3 You)
- [x] merge plan item **146** (145 is the Architect's call 145); the report
