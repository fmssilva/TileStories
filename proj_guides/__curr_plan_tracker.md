# Plan tracker: Lab round 80 % · Stories (P10.11c stories everywhere, P10.11d story formats; calls 178, 196; study `_4.9`)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- 80 % · Stories". Scratch: `...scratchpad\stories\` (print `stories\cap\stories.png`). One
heavy run at a time (the `HEAVY_RUNNING` lock, name `builder-stories`; free memory > 3 GB, CPU < 40 %). No git writes. 8642 stays up. Do not touch
`hero/` (except the new `hero/scripts/s11_media.py` and its ledger rows), `__cond.md`, `IPCE/`, `___todo.md`, `__night_diary.md`. New voice lines registered
only (no render). No self-test, no FULL or core tier. No size or performance work. Paid: the five-story pilot, under $0.63 in all. Built to 80 %; the rest
under "To 100 %".

## Where it lives (decisions)
- **Step 0 (call 196 (3)), the day is cyclic:** `world/time-plan.js`: the Day axis `cyclic:true`; `timeAt` / `setTime` wrap a cyclic axis on
  [0, n+1) (between night and n+1 the blend is night → dawn); pure `dayForward(from, to, span)` (a tap's target, forward round the clock);
  `world/time-day.js`: a tap and an offer glide forward (`tdGlide`), a drag past night carries on to dawn (`tdVOfPoint` no longer clamps), the
  arrows step with the wrap. Speed rule kept (`dayGlidePlan`). Scene `tm_day` extended: night › dawn without passing dusk.
- **Step 1, the shelf (P10.11c):** pure rules in new `world/story-shelf-plan.js` (Unity PROPOSED `StoryShelfRule`, `StoryMemory`, `RouteSpineRule`,
  `StoryOfferRule`, `StoryEndRule`): `storyShelf` (grouped by the wall's sections, n of m heard), `storyHeardAdd` / `storyHeardOf` (this visit;
  kept across visits only when Remember across visits is On and the visitor's Suggestions remember the visit), `storyEndPlan` (never two asks in a
  row), `routeSpine` (hook, teasers, callback, the cameo stop), `storyOfferDue` (a story's first place, unheard, unoffered, 4 min between story
  offers). The UI in new `world/story-shelf.js` (Unity PROPOSED `StoryShelfView`, `CardStoriesView`): Explore › Stories (`explore.secs`; On / Off
  and Where it sits in App › 1.3 › Explore menu), the card's Stories section (after the hero), Heard ✓, the album's set stories
  (`storyOf("set:<zone>")` one-beat stories in `story-plan.js`), the heard memory written at Look up and at the album's Hear the set's story.
- **Step 5, S2 and S3:** in `world/story-plan.js` `D.wall.stories` (S2 Legend, its kind's line first, its find "a ship on the river with a bird
  above it"; S3 Curiosity with an Imagined panel, its guess); EN and PT, Fun and Expert, Quick / Classic / Deep.
- **Step 4, the endings (F10):** `end.kind` gains `myth` (a claim, its verdict Myth · Fact, How we know's line); a question's `rally:true` joins
  the rally's bank (derived); Fun's tell it back with the Reader's For the grown-up line; `storyEndPlan` keeps two asks apart (the second is told,
  not asked). The host: `world/story-show.js` (Myth · Fact chips, the verdict, stars for Fun).
- **Step 2, the weave (P4):** new `world/story-weave.js` (loaded after the route modules): the wall tour's first stop says the hook (the finale's
  story), the end line pays it off and says the callback; at most 2 teasers (Fun 1, Quick none), each said on the link and paid off at the next
  stop's entry (committed on `route.link`); once a tour a cameo at its story's stop (`route.afterStop`).
- **Step 3, the ambient story offer (P7):** one owner: `amb.woke` (route-ambient's tick, suggest-moments' pace first); the story candidate when
  the woken place is a story's first place (`storyOfferDue`); story-show's own 1 s tick retired.
- **Step 6, formats (P10.11d):** the tile comic (F5): a beat's `media` a picture record with the role Panel, revealed tile by tile beside its
  place on the wall and as the reel's frame, labelled as the app's drawing (Imagined · AI); close your eyes (F8): a beat with a sound bed and
  `look:"none"` (the cue, the bed, Reduce Motion's still, captions "[gulls]").
- **Step 7, the visit card's Your stories (P8):** `screen/capture-plan.js` row `stories`; `screen/visit-card.js` draws it; 1.3 › The visit card ›
  Your stories.
- **Step 8, the Editor:** 1.3 › Explore menu › Stories (On / Off, Where it sits; passive count); 6.0 › Stories (code declarations, The thread
  On / Off, the end's pace passive); 6.4's beat Media (Make media in place: Panel); the Story rows' The end (Myth or fact, its claim, verdict);
  Places › the POI › 7 Card › its Stories section (a view: each with Edit in its home ›); 1.3 › The visit card › Your stories. Each row its ▸ demo
  and ? help.
- **Step 9, lines:** registered EN + PT, Fun + Expert (S2, S3, teasers, callbacks, offers, myth or fact, tell it back, the shelf's words).
- **Tests:** `tests/test14p.js` (Node, MUTATE), `tests/test14q.js` (feature: st_shelf, st_weave, st_offer, st_myth, st_comic, st_card from new
  `world/story-shelf-scenes.js`, MUTATE), run twice; green alone: test14j, test14k, test14l, test14m, test14o, test8u, test9x.

## Steps (brief order: 0, 1, 5, 4, 2, 3, 6, 7, 8, 9, then the tests)
- [x] 0 the day cyclic: time-plan.js `cyclic:true`, `timeWrap`, `dayForward`, timeAt's night → dawn blend; time-day.js tap forward, drag on past night, arrows wrap; realHourOffer by timeStop; tm_day extended (night › dawn forward)
- [x] 1 the shelf: story-shelf-plan.js (pure), story-shelf.js (P.stories memory, Explore › Stories after the places or last, the card's Stories section, album heard, rally bank), storyOfSet / storyShelfList in story-plan.js
- [x] 5 S2 "Two ravens and a ship" (Legend) and S3 "Seven months of opera" (Curiosity) on 6.4, EN/PT, Fun/Expert, Quick/Classic/Deep
- [x] 4 the endings: `myth` (verdict, its find, Fun's stars, tell it back + Reader line), `told` (never two asks in a row), S1's rally question
- [x] 2 the weave: story-weave.js (hook via `route.entryLine`, teasers on `route.afterStop` committed on `route.link`, payoff, end's payoff + callback via `route.exitLine`, the cameo once); wall-route.js gains the two pipes
- [x] 3 the ambient story offer through `amb.woke` (one owner, after the one pace; 4 min between story offers; never a story route's story); story-show's own tick retired
- [x] 6 formats: the tile comic (stMedia: panel unfolding tile by tile on the wall beside its place, over the reel in the film; label); close your eyes (stEyes: bed, dim, cue, sounds caption); media: s11_media.py 4 takes, 2 library engravings
- [x] 7 the visit card's Your stories (capture-plan row `stories`, visit-card.js, 1.3 row)
- [x] 8 the Editor: 1.3 › Explore menu › Stories, Where it sits, The shelf now; 6.0 › Stories (exp:storyrules); 6.4 › The end: Myth or fact rows, The rally; a beat's Media + Make a panel (MEDIA_MAKE `panel`); 3.3.7 › Its Stories section (pl:stories); 1.3 › The visit card › Your stories
- [x] 9 the new lines registered (story-show's voice.lines: S2, S3 beats, kind lines, hooks, verdicts, finds, tell it back, tease/gist/callback; st_myth_right/wrong): not rendered
- [x] tests, print, docs, merge plan 197: test14p ALL PASS 7 + 6 MUTATEs red; test14q green on runs 4 and 5 (runs 1-3 reds mine, fixed) + MUTATE=1 7 reds; green alone: test14j, 14k, 14l, 14m, 14n, 14o (tm_day moved), 14d, 14f, test8u (+6 scenes); test9x red only on [voice] (new lines registered, not rendered); print stories/cap/stories.png; PROTOTYPE_STRUCTURE, tests/README; merge plan 197 "Stories 80 % done"; build at 0

## Notes
- Build at 0 at the start (stories/build0.txt) and after each step.
- test8u's scene count moved +6. test14f: the arms print's name and credit carry no year (a picture's year in its name proposes a stop), the panels carry no depicts.
- The last build (build14) adds two changes after the green runs: a guard in st_weave for a missing weave (only reached under MUTATE) and two badge words taken out of the voice registry (never said).

## Media
- Searched the library first (Wikimedia Commons, public domain): Lisbon's arms (Archivo historico nº 34, 1890) and Le Bas's 1757 engraving of
  the opera's ruins, both recoloured by code into the tile's blue (assets/media/s11_s2_arms.jpg, s11_s3_lebas_ruins.jpg; $0).
- Made: the tile comic's panels, Nano Banana 2.1 at 1K, square, 2 takes each for S2 and S3 (hero/scripts/s11_media.py, ledger run s11):
  s2_1 $0.0412, s2_2 $0.0411, s3_1 $0.0409, s3_2 $0.0413 = **$0.1645** (ledger total $3.3326). Picked s2 take 1 (the ravens large and readable)
  and s3 take 1 (the façade clear, people arriving) -> assets/media/s11_s2_panel_take1.jpg, s11_s3_panel_take1.jpg. No video shot (the painting,
  the living river and the birds show every beat). The other takes stay in the round's scratch (stories/media/).

## To 100 % (call 178: built to 80 %; the rest for the final 80 -> 100 % phase)
- (Stories 80 %) S3's guess is a spoken line (Seventy years? Seven years?): the Guess the year slider in months (§5.9) not built; S3's lady at the opera (Raquel · Sonia cameo) not written.
- (Stories 80 %) The shelf's Fun look (big tiles with the guide's face, the kind as a sticker) and Expert's sources' count not built: one list for all; the set stories are History with their section's name.
- (Stories 80 %) The weave's teasers come only from 6.4 stories with words (tease, gist, callback); a card's Story block has none; the hook is the finale's story (S1) said at the first stop, not in the welcome's own words; the payoff at the route's end line, not after the show.
- (Stories 80 %) The rally takes a heard story's question (S1's) as a point-at-it question; the rally's Editor does not list it (derived).
- (Stories 80 %) Close your eyes plays the river's bed under the line at a fixed level; earbuds suggestion, Expert's period sounds named and Fun's short form with a find after not built; Calm's sound lower only.
- (Stories 80 %) The panel's unfold order is from its place's side along the grid (code); the acts' grid-reveal shader in Unity; the panel's own caption under it at text L, Fun's speech bubbles and Expert's dates in captions not built.
- (Stories 80 %) The kept memory across visits lives in P.stories (in memory, as the guidance's visitor); no saved store.
- (Stories 80 %) The welcome's story door (Deep's fifth door, E9's date) and P10's date start not built.
- (Stories 80 %) test10x / test10y (the new 1.3, 6.0, 6.4, 3.3.7 rows against EDITOR_INDEX) and the self-test not run.
- (Time 80 %) C3's reorder (When-tagged blocks and rows first, `audiences/lenses.js`'s way) and the condition line in that year ("In 1758: in ruins") not built: the chip, the Timeline's follow and See it are.
- (Time 80 %) The Day axis is linear (night to dawn goes back through the day on the dial); a cyclic axis (night → dawn forward) to build; the dial is one per wall (the Day axis), Fun's "lever" and the guide yawning at night not built.
- (Time 80 %) The day's looks are their own list (D.wall.dayLooks, Library › 5.2 › The time of day), not yet a kind of the effects foundation's Looks by kind (EFFECT_KINDS): fold them in (one family, one Calm / Reduce Motion / still declaration each).
- (Time 80 %) Night's painted part is one draft on the palace's region (take 1 of 2, $0.09); the whole wall's night in Unity (about 10 sections × 2 takes); Dawn's painted part is a code mist only; the stars are code.
- (Time 80 %) The night floor is drawn as a canvas lighten over the wall's copy every frame while the day is away from the morning (two full-canvas copies); Unity's max() in the wall copy's shader.
- (Time 80 %) Lit like now: the offer's words do not say the sunset's minute (Expert); the Lab clock picks the first hour of a phase on Test › Today is's date; the museum's opening hours not read. 1 November only (13 June's festival and Christmas's bells need library sounds).
- (Time 80 %) J3 is a 6.4-shaped telling on the highlight (storyOf("zoom:hl_quake")), not yet a journey of 6.3 (J1's runner, P10.T4); its eyewitness quotes (How we know) await the historian; the wall goes home at its end (no rebuilding line after the quiet).
- (Time 80 %) The zoom's stops show the scene's Calm stills (cracks, river, ash; the fire and the day after share the ash); the zoom's own pictures (Le Bas's engravings) not added. The zoom's uses: a stop's life is on (09:30) or the city holds still; no use is tagged to a zoom hour yet (the rule is built and tested).
- (Time 80 %) A step's Go to a time is kept by its content's ref in the point's tour (atTour(poi).time); the palace's Classic tour goes to c. 1500 (Manuel's row r2), the Torreão (r4, 1580s) at Deep; a stop picker per step beside the gesture (3.3.8); Fun's lever and the Expert's date said not built.
- (Time 80 %) G1's fly-back moves the wall's years and opens the control, but the cards do not land on the track as marks.
- (Time 80 %) S1: the beds' When is a section sound's at (Always · By day · At night) and the day's loudness a fixed rule; no dawn birds or night watchman bed yet (library sounds); the vespers bells at dusk are the existing bell bed.
- (Time 80 %) Before and After's Two stops: the pictures come from the quake scene's acts (the rebuilding, today) and the ruins' engraving for 1755; other stops show the place's tiles; the palace's own block stays Two pictures.
- (Time 80 %) test10x / test10y (the new 3.1, 5.2, 3.3.8 and 4.3 rows against EDITOR_INDEX), test13z (the wall's uses with the lanterns), test14b and the self-test not run.
- (P10.11) A story route's stop plays only its story's beats: P3's "the place's own tour shrunk at each stop" (the route runner's stop tour inside a story route) not built.
- (P10.11) The explorer model already wears a tricorn: the props sit over it (the wig covers it, the captain's hat sits above it, with a plume to read apart); Unity: hide the model's own headwear while a MascotProp is worn (a separate hat mesh), and fit each prop per model (today one fit from the model's top over the head bone).
- (P10.11) The 2D sprite on a still sits at a fixed place on the figure (-14 % from its top); no drop-on flourish in 2D (the 3D prop has it). The card's Dialogue block for a cameo (F6) not built; "in the card" is the guide's figure wherever it shows.
- (P10.11) The woman's cameo voice (Sonia · Raquel) is registered but no story has a woman's cameo yet; the cameo lines (S1's Pombal, S5's captain) await the Architect's render (render.py's recipe voice and prosody).
- (P10.11) The dilemma: "what other visitors chose" after 30 votes (F9, Expert) not built; with no pick the first branch plays after 12 s; the film's picks are tapped in the reel's caption (no scene walks S5 like a film).
- (P10.11) The route stack lives in memory only (not in the RoutePlace saves).
- (P10.11) A story route's T4 "walk, then lift" (the phone may come down during a link) and Fun's skipping walk ("Follow me!") not built; the guide walks at the tour's ledge size beside the marker.
- (P10.11) Topic routes: the Lab's wall gives one (architecture); their name is "{topic} along the wall" (the study's "Down to the river" style names need written names: Make it mine); Written routes from scratch (Add a route, a stop picker) not built.
- (P10.11) Explore's Moments row plays at once on the wall; without the camera it is hidden (a film form of a moment from Explore later).
- (P10.11) The self-test and test10x / test10y (6.1's several routes and ui.routeEd, 6.4's Link and Choice, 7.1's Props, the index parity) not run.
- (B3) A beat's length is its own tag (a 6.4 beat's `tags.len`, a card row's `beat.len`), beside the tags' importance (scopeShown): fold it onto the importance when beats become guide steps.
- (B3) S1's p4 (the parish questions) frames the palace front: its engraving or document scan (Stock); p6's gaiola as the 3D cage (F7, the Blender model).
- (B3) A story as a kind in the suggestions' facets (world/suggest.js); today the ✦ menu's A story here and the guide's offer at a held place.
- (B3) Experiences › 6.0 › Shared rules › Stories (the reel's code declarations, the thread On / Off, the end's pace) not built.
- (B3) 6.4: Add / Move / Remove a beat, a place picker per beat; Automatic's Edit in its card opens 3.3.7 only when that place is the open one.
- (B3) The Story block's Starts (a date, E9), How we know as a row, Ready · n of m reviewed (the historian's tick a beat).
- (B3) The guide's point aimed at the beat's target (the director's point is plain today); the wall caption can cover a target low on the screen (its arrow points); beside the target is Unity's (call 190 b).
- (B3) The reel's landscape letterbox when the phone is turned; Calm's slow cross-fades between frames (a glide today); pause and resume at a beat (§5.8 rule 10).
- (B3) Heard ✓ and the visit's `heard` across visits (P10.11c's shelf); the square's Story block preview shows the palace's picture (one storyPic).
- (B3) The finale's Tell me the story is tested on the time control's journey host with a stand-in scene, not after a played scene.
- (B3) test10x, test10y (the 6.4 node, 7.2 › Stories, the parity with EDITOR_INDEX) and the self-test (6.4's rows' demos) not run.
- (B3) Today's city: the contrast tokens judged on the real wall in Unity (the Lab's wall picture is soft); a casing per street class.
- (B2) The fit's along-river stage is one line for every section; the 22 m panel needs a scale a stretch (piecewise, joined smoothly); the
  section blending of the camera is built but only tested on one section.
- (B2) The terrain is a demo profile inland of the river (d -> z), not the DGT LiDAR; the points' heights typed by hand.
- (B2) Half-automatic registration: the Wikidata proposals by name (a place's Q id field on 3.3.1), the point proposer of §5.5; the proposal
  today is the nearest named feature of the OSM fixture within 400 m.
- (B2) "Pick on the map" is Pick on the wall (no map in the Editor yet): the map round's screen gives a real map picker.
- (B2) The Today Map block still has its own geo field: it should read the place's today.at (one source; the card round).
- (B2) A tour step's today form (cue Tour step, the palace: "Today, this is the Praça…"), Ask the guide's show_today tool, the route's end's
  offer (_4.10 §5.4); the "this way" arrow and the facing (the map's 80 % round).
- (B2) Expert's street years ("Rua Augusta, 1760s") and the shore's landfill strip with its decades (the historian); the 1700 shore.
- (B2) Fun's chalk lines: an audience changes only content (call 37 a), so a chalk look is a Playful style option to propose.
- (B2) The bake runs in the Lab at load and on each change (the records keep counts, the lines in memory); Unity bakes into MapLayerAsset files.
- (B2) The control-point handles: no keyboard nudge, no snapping; the fields update the fit on the next draw.
- (B2) The time control and the city bar can both be open (B1's "one control on screen" still to build).
- (B2) The card's pictures by the date (the Gallery by Depicts) and the zoom's own pictures; the zoom's last two stops share the ash still.
- (B2) On the long wall framing the marker names ("· until 1755") and the spots' words compete; a spot's words on focus only at small sizes.
- (B2) Fun's ruler: the first tick's words ("Long, long ago") clipped at the track's left end; inset the end labels.
- (B2) test10x, test10y (the tree against the index: the Tracking heading, wall:geo, pl:geo, the 3.1 and 3.3.2 TODO lines) and test13x
  (3.3.1's Today at today.state) not run.
- (B1) Fun's picture ticks (thumbnails from the stops' stills) and the guide holding a lever; the guide counting the markers as they pop (Fun).
- (B1) Expert's era bands under the track (8.2's eras), the true-spacing switch and the durations between stops.
- (B1) The Timeline block's "Now" picture and the Header's Split then and now are code literals (now today's photo): make them data and
  put them in the Today label check; the check reads only a Before and After's After labelled Today (a Before label, a caption's year not).
- (B1) The fixed rules not built yet: home after a 30 min pause, one control on screen.
- (B1) G.time holds indices: an Undo that adds or removes a stop sends the wall home; a stop-id position would keep the visitor's stop.
- (B1) The label resolver crowds when several long "· until 1755" names meet (the long wall); a shorter Lost tag or a tag on focus only.
- (B1) Calm's growth "an era at a time, all at once" (today each place fades on its own at its year).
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
