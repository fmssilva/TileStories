# Plan tracker: Lab round P10.7f (the facets, the graph and the medals; calls 145, 147, 161; study `_4.7` v1 §4, §6.6, §6.8, §9)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.7f". Scratch: `...scratchpad\p107f\` (print `p107f\cap\graph.png`). One heavy
run at a time (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %); **from 23:30 the Architect's FULL tier holds it ~4 h: build,
Node tests and `python build.py` only; browser tests after it ends.** No git writes. 8642 stays up. New voice lines registered only (Ryan ·
Duarte renders). No self-test, no core / FULL tier. Do not edit `_4.6*`, `_4.7*`.

## Where it lives (decisions)
- **The graph** (pure, `world/suggest-graph.js`, Unity `SuggestGraph` PROPOSED): `SUGGEST_C` (confidences Expert / Fun), `SUGGEST_TIER`,
  `SUGGEST_RULES` (propose 0.40, top 3, near 2.8 m); `facetSpec(places)`, `edgeOf(a, b, spec, links, aud)`, `graphOf(places, links, aud)`,
  `topLinks(id, graph, k)`, `linkDots(s)`. A place in it: `{id, m (metres along the wall), soon, vals: {facet: [values]}}`; a link
  `{a, b, why, state: own | confirmed | hidden, facet}` (hidden with a facet leaves that facet out; without one hides the pair for good).
- **The Lab's glue** (`world/suggest.js`, new): `placeFacetVals(p)` (the place's facets for the graph and the medals), the graph made once
  per D change (`sgGraph(aud)`), `placeLinks(p)` (its rows), `suggestLine(edge, from, aud, lang)` (§4.7's templates, words `sg_*`), the
  Editor's **Linked places** accordion (Places › 3.3.1, part `pl:links`) with Confirm · Edit the why · Hide (one Undo step each, the Editor's
  write point), + Link a place; the voice lines (the Lab's card-to-card edges).
- **The facets**: Terms (`card/terms.js`) gain kinds person, style, era (a span), function (a phrase), motif (with interest); the place
  (`world/places.js`) gains `today`, `built`, `facts {people [{t, role}], style, fn, motif}`, `ints` (own interests), `links`; a find zone a
  `motif`. Editor: 3.3.1 What it is (`pl:cats` + Today, Built) and Its facts (`pl:facts`: pickers in place); 8.2 the facet terms (Kind,
  name, words, span, phrase, Used by n places, + Add); a block's Facts (passive, from its text, accepted in place) beside its Interests row.
  `placeInterests(p)`: the place's own picks, plus the roll-up of the blocks it really tells (its card's point stands on it). Explore's sheet
  gains **Still standing** (`facetFilter`'s `today`).
- **The old picks migrated**: `D.guide.tePicks` (3.3.8's "This point's picks") -> the place's own and confirmed links (`tePicksOf` reads
  them); `KWORDS.related.hand` -> the Related block's **Linked** source (`relatedPlaces("linked")`); both counted in check_structure's
  `removed`.
- **The medals** (`world/game-plan.js` `medalsEarned`, replacing `badgesEarned`; `screen/album.js` `D.wall.medals`, the eleven, the four
  section medals from the sets, the locked hints; Experiences › 6.2's Medals item, an accordion; App › 1.3 › Album passive).
- **P10.7e defaults**: Ask's offline chip fills to the minutes asked (at most 5); `placeFate` reads Ruin as Lost.
- **test10q**: [editor], [set], [offer] to one published Azure set; the pick and the Undo on a complete stand-in set (as test9x).

## Steps (brief order: 2, 1, 3, 4, 5, 6, then the tests)
- [x] 2 the graph: suggest-graph.js + Node test (graph.js fixtures, MUTATE)
- [x] 1 the facets: Terms kinds, place facts, finds' motifs, pickers, 8.2 rows, block Facts, Still standing, the demo facets
- [x] 3 the Linked places accordion (+ migration of tePicks, related.hand)
- [x] 4 the medals (medalsEarned, D.wall.medals, 6.2 › Medals, album stamps and hints)
- [x] 5 P10.7e defaults (offline chip fill, Ruin as Lost); test10q's three checks
- [x] 6 new lines registered (sg_* reasons, medals)
- [x] tests: Node; scenes sg_graph, md_lost; feature file x2 + MUTATE; the regressions alone (after FULL)
- [x] print p107f/cap/graph.png; docs (PROTOTYPE_STRUCTURE, STATE_MAP, tests/README, EDITOR_INDEX notes); merge plan item 163; report

Notes:
- test13w (Node, new) 18/0, each of its 6 MUTATEs red. In-page probe (p107f/probe.txt): the Lab's graph = the fixture's 9 edges (gate-palace 0.97:
  the gate keeps no Economic Also, so test13u/13m's counts stand; convent-house 0.55: the palace's roll-up carries Daily life).
- Moved: test13u [fate] (Ruin reads Lost), test13v [ask] (the chip's fill), test13i ([badges] -> test13w [medals]; its places regex now
  reads an Also: it read 5 of 7 places at HEAD). Node tests green: 13u 13w 13i 13k 13m 13o 13q 13s 13e 13g 12s 12u 10g 10i 10l 10o 10r 10t 11k.
- Built and green before FULL (23:05-23:24, alone under the lock): test13x 12/0 twice (about 45 s), each MUTATE alone red (confirm, hide,
  facts, today, medal); sg_graph, md_lost pass; test13v 17/0; test8q 14/0; test10q all but [editor] (Ryan · Duarte 1815 of 1885: the 70
  new or changed lines to render). Stickers now queue (a place's, then each medal it completes). test13x gained [why] (not run yet).
- Docs done: PROTOTYPE_STRUCTURE (new rows, Lab-only), STATE_MAP, tests/README, merge plan item 163. EDITOR_INDEX: proposals in the report.
- Waiting: p107f/after_full.sh (background) waits for FULL's lock to come and go, then the print (look.js x5, compose.py) and test13t,
  13n, 13l, 12v, 11y, 13j, 9v, 9x alone; log p107f/runs.txt. Then: test13x twice (with [why]); update item 163's test line; report.
- After FULL (04:02-04:24, alone): the print p107f/cap/graph.png made; test13t 19/0, 13n 10/0, 13l 11/0, 12v 23/0, 11y 30/0, 13j 9/0, 9v 28/0,
  9x 26/2 ([voice]: 70 lines to render); test13x 13/0 twice with [why]. Round done; report sent.
