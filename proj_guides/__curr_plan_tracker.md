# Plan tracker: Lab round P10.8 (The wall comes alive: moments 6.3, E2 the show, E4 b the window glows, E5 the sound walk; calls 115, 170; study `_4.5` §4 (E) E2, E4 b, E5, §5.1, §5.3)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.8". Scratch: `...scratchpad\p108\` (print `p108\cap\alive.png`). One heavy run at a
time (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %). No git writes. 8642 stays up. Do not touch `hero/`. New voice lines registered
only. No self-test, no FULL or core tier. No size or performance work. No paid media.

## Where it lives (decisions)
- **The moments' pure rules** (`world/moment-plan.js`, new, after wall-moments.js; also run by `tools/effects_check.js` and the Node test;
  Unity PROPOSED `WallMomentDefinition`, `WallMomentRule`, `DuskRule`, plain C#): `D.wall.moments` (The wall comes alive: its parts
  `{use, at_s}` in time order, its lengths Quick 45 / Classic 75 / Deep 90, its four stills, its words; Dusk: automatic from the regions with
  the role Window or door), `MOMENT_RULES`, `momentAuto(uses)` (6.3's first row: every use that points at the content, left to right),
  `momentPlan(m, ctx)` (the parts in time order at this length, never sped up; Calm's 4 stills cross-faded, Reduce Motion's stills; Fun's
  beats Azu conducts; Expert's end line), `duskPlan(windows, ctx)` (one by one left to right, under 3 light changes a second; Calm all at
  once; RM a still), `momentProblems` (the build check: order, the uses exist, the cost alone within the budget, four stills, lengths).
- **The one pace** (`world/suggest-plan.js` `offerPace` kind "show"): one show a visit, none within 10 min of another show or scene, never
  two shows in a row (OFFER_PACE.show_gap_min, show_max).
- **The show and Dusk on the wall** (`world/wall-show.js` + `.css`, new, after wall-scene.js; Unity `WallMoment` a Timeline firing EffectUses;
  Dusk region materials with an emissive tint): run through the scene frame (`world/wall-scene.js` generalised: a scene of kind show / dusk,
  an offer without a notice, an end line, `then` at its end, the Skip bar outside a tour); fires its parts through `lifeFire` (`world/wall-life.js`
  LIFE.show: the show's uses play together, every other use waits); Classic's and Deep's finale (`route.afterStop`), the welcome's Watch the
  wall, the ✦ menu; Calm's stills; Fun's conductor; the glows. Editor: Experiences › 6.3 Moments (a list node: Automatic first, the show,
  Dusk; each moment's parts in place).
- **The sound walk** (`world/sound-walk.js`, new; weights pure in `world/zone-plan.js` `walkWeights`; Unity AudioSources per section,
  spatialBlend 1): each section's sound (`D.wall.zones[].sound`) crossfaded by `visitorAlongWall()`, under Azu's voice; Calm low; Sounds Off
  silent; captions "[bells]". Editor: Places › 3.2 Zones › a section › Its sound (in place, through `zone.rows`). Missing sounds: job cards.
- **Region roles** (`world/places.js` `REGION_ROLES`, a shape's `role`; Editor Places › 3.3.2 › its shapes' Role, part `pl:shapes`).
- **The answers:** (a) `routeReduce` insert forces the added place next; (b) the article per name and language (Castle Hill / A Colina do
  Castelo; the copies' names); (c) the ambient look uses the central band (`routeBandPick`).

## Steps (brief order: 5, 1, 2, 3, 4, 6, 7, the FULL fold-ins, then the tests)
- [x] 5 the answers (a) (b) (c)
- [x] 1 moment-plan.js + 6.3 (list node, parts in place) + lifeFire show mode + cue "In a moment" + the budget alone
- [x] 2 E2 the show (scene frame generalised; finale via route.finale; Watch the wall; ✦; Calm / RM / Fun / Expert / Quick)
- [x] 3 E4 b Dusk (roles, glows, grade)
- [x] 4 E5 the sound walk (sections' sounds, crossfade, captions, job cards, Zones rows)
- [x] 6 new lines registered (EN, PT, Fun, Expert)
- [x] 7 What next?'s For you eyebrow (built; to look at in the print)
- [x] FULL fold-ins touched by this round (names: test12f, 12j, 12g's name, 12e, 13h's regex; test8u's count; test12s's price); the rest handed off below
- [x] tests: Node test13z (MUTATE), scenes wl_show wl_calm wl_glow wl_walk, feature file test14a x2 + MUTATE, the green-alone list (batch1; batch2 reruns)
- [x] print p108/cap/alive.png; docs (PROTOTYPE_STRUCTURE, STATE_MAP, tests/README); merge plan item 171; report

## Notes
- Built (build at 0): route-plan.js insert forces next; places.js / long-wall.js names (Castle Hill, the copies' articles); route-ambient.js
  ambLookedAt (the band); core/effects.js cue "moment", looks wl_walkers, wl_golden, the ambient budget leaves moment uses out; places.js
  uses tw3 dc2 sq1 rp5, shape_6 The square, shapes' role, REGION_ROLES; wall-life.js LIFE.show + lifeFire(id,why,o), walkers, golden,
  a repaint on a part's box; moment-plan.js (new); suggest-plan.js offerPace "show" + paceAfter played; wall-scene.js frame generalised
  (sceneOffer o, sceneShow, scene.play / frame / end, then, end line, the free Skip bar, ui.wt guards); wall-route.js route.finale;
  wall-show.js (new); zones.js ZONE_SOUNDS_LAB + zone.rows; long-wall.js sounds; zone-plan.js walkWeights, walkGain; sound-walk.js + .css
  (new); make.js job numbering; words.js 6 words + Expert cells; tree.js 6.3 list, 3.3.2 built part pl:shapes, 3.2's TODO gone;
  world-rows.js pl:shapes; suggest-moments.js + tour-end.css For you eyebrow; tools/effects_check.js momentProblems; build.py modules.
- Probes (p108/out_probe*.txt): the show fires its 9 parts in order; the finale offered at the route's end (Expert line, Show me / Just tell
  me), Skip -> the end line; Quick 45 s plan; Calm 4 stills; Fun beats; the menu lists both moments; Dusk lights left to right; the walk
  crossfades, the caption shows, Sounds Off silent. Tests updated for call 170 b: test12f, 12j, 12g, 12e, 13h (names); sg_stop (next).

- The developer's two additions (the Architect, mid-round): E5 plays H6's beds (`h6_bed_river` +20 dB, `h6_bed_market` +12 dB, Drafts,
  Web Audio loops; read from hero/H6, never edited); MEDIA_PRICES' ElevenLabs SFX row 11 credits a second (checked 2026-11-28); the tours'
  music on by default (the Explorer track at 75 %, ducked under Azu; the visitor's pick wins). test9o, test11e, test12s, test14a updated.
- batch1 (09:42-10:40): test14a twice ALL PASS; its MUTATEs fire, finale, calm, glow, walk each red; test13z ALL PASS (its 6 MUTATEs red);
  green alone: test13y, 13x, 13w, 13u, 13l, 12s, 11y, 8q, 12e, 13e. Red, fixed and rerun in batch2: test12r (a scene's wsSay wrote ui.wt
  outside a tour), test13d (the same: Watch the wall's show), test13b (a finale offer outlived its route: now ended with it), test12f,
  test12j (stale names), test12t (job numbering: the walk's jobs gone now H6's beds play). test12q: the dust's sound 1.3 s late (tolerance
  1.2): rerun alone. test12g [inplace] and test13h [roles] [editor]: checks of other rounds' features (the tags and Shown; P10.7g's asks,
  6.2's games): handed off.
- batch2-4 (10:44-11:46, each file alone): test14a c and d ALL PASS (after the additions); test12t, 12f, 9o, 11e, 13d, 12q ALL PASS;
  test13b: wt_lead PASSES (the palace in the central band, the ambient offer after 12.3 s; the scene starts the visit's memory again),
  its later "Cannot read properties of null (reading 'state')" remains (the null state of item 169: open); test12r: tw_spot's tram shown
  inside the palace's box in 1 frame of 9 and tw_word's "On tap's Tour was not there" (once): flaky under load, its quake part green
  alone in a debug run; test12j [matrix] (two 4.3 rows' rings out of view: the tags and Shown group, handed off); test12g [inplace] and
  test13h [roles] [editor]: other rounds' features, handed off. Round done; report sent.
## FULL fold-ins handed off by P10.7g (each still to do unless ticked above)
- test10m [every] [keep]x3 (a complete stand-in set as test10q / test9x); test10n [offer] [composed]; test11n (108 shipped empty cells:
  fill them, or count relative to the base); test10y [todo] (node 6.2: the TODO lines the test expects); test12b (POINTS.square.card.3.c.events.3
  and 4 have an empty media ref: name a record); test9b (its header says no network, the live answer is a real MP3); the tags and Shown
  (test11s, test11t, test12g, test8l, test11u); routes and the strip (test12x, test12z, test13b, test8p, test12r); the tour's words and minutes
  (test9t x6, test9u x2: the articles change [article]); test10x, test10h, test12m, test9s, test9i, test8n, test11q, test11v; test11l
  (re-baseline only if explained). Flaky (P10.8 makes their waits deterministic): test13y ask_quiz, test9da's drag and Compact.
