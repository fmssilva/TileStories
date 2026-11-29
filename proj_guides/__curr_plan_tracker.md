# Plan tracker: Lab round 80 % · Play and extras (P10.T4, P10.T5, P10.12; calls 178, 202; study `_4.8` W5, G2-G6, J1, J2, V2, M1, L2, C5; `_4.5` E8)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- 80 % · Play and extras". Scratch: `...scratchpad\play\` (print `play\cap\play80.png`). One heavy
run at a time (the `HEAVY_RUNNING` lock, name `builder-play`; free memory > 3 GB, CPU < 40 %). No git writes. 8642 stays up. Do not touch `__cond.md`,
`IPCE/`, `___todo.md`, `__night_diary.md`. New voice lines registered only. No self-test, no FULL or core tier. No size or performance work. Media $0
(the palace's existing patches, the existing palace model). Built to 80 %; the rest under "To 100 %".

## Where it lives (decisions)
- **Pure rules** in new `world/time-play-plan.js` (Node-tested by `tests/test14t.js`; Unity PROPOSED `TimeLoupeRule`, `WhatChangedRule`, `YearScoreRule`,
  `AskTimeParse`, `JourneyRule`, `DayShowRule`, `GalleryOrderRule`, the era facet in `FacetFilterRule`): the loupe's stops and stop pick, the circle,
  `whatChanged` (the changes between two stops: the patches, the lost and built places; Expert's "what stayed"), `loupeOver` (the find in the glass),
  `yearScore` / `yearChoices` (Guess the year: close · right, never a fail), `parseAskTime` (Ask's `set_time`), `placeEras` (L2), `galleryByDate` (C5),
  `journeyPlan` (J1, the through-time journey's stops identical to the acts), `dayShowV` (J2, the Day axis along the show's clock).
- **The shared session** pure in new `phone/session-plan.js` (Unity PROPOSED `SharedSessionRule`): the messages (only the clock and the events), a
  find ticks once per phone, the late joiner's rest view.
- **UI:** new `world/time-loupe.js` (+css: W5 the glass on the wall, G3 What changed, ✦ › Time loupe / Magic glass, 3.1 › Time › The time loupe);
  new `world/time-journey.js` (J1 journeys as 6.3 moments, V2 the film through the story reel, J2 A day in 1700, M1 the palace model's rise);
  new `world/time-games.js` (+css: G2 Guess the year, G4 Fun's pairs, G5 Ask's `set_time`, G6 the postcard's stamp, L2, C5's rows);
  new `phone/shared-play.js` (+css: P10.12, the second phone frame, BroadcastChannel, Lab only, developer-only); scenes in new `world/play-scenes.js`.
- **Tests:** `tests/test14t.js` (Node, MUTATE), `tests/test14u.js` (scenes tm_loupe, tm_journey, tm_dayshow, tm_guess, tm_ask, mp_two, MUTATE), run twice.

## Steps (brief order: 0-7, then the tests)
- [x] 0 the map's answers (call 202): nothing to build; facing as built; the map's To 100 % carried forward
- [x] 1 the loupe (W5) + What changed (G3): print of two forms (play/cap/loupe_forms.png); the clear glass chosen (registration on the real tiles), the magnifier an option
- [x] 2 J1 journeys as 6.3 moments (through_time = the acts by reference; palace_lives authored), V2 the film (story reel), J2 A day in 1700 (day1700 along the Day axis)
- [x] 3 M1 the palace's model rises again as the years return before 1755 (its use stands down with its place)
- [x] 4 G2 Guess the year (kind Year questions), G4 pairs (Fun), G5 set_time (tool + offline), G6 the postmark, L2 the era facet (Expert), C5 the Gallery's order (row To 100 %)
- [x] 5 several phones (P10.12): session-plan.js, shared-play.js, 6.0 › Shared play, Add a phone, the late joiner
- [x] 6 Editor rows (3.1 › Time › The time loupe, Games through time; 6.3 journeys; 6.0 › Shared play; 3.1 › Questions' Year), demos registered
- [x] 7 lines registered (47 words, 26 with a voice; Fun + Expert, EN + PT)
- [x] tests, print, docs, merge plan 203: test14t ALL PASS (MUTATE=1: 10 red; each named mutation red alone); test14u ALL PASS on its last run (runs before: tm_loupe's drag panned the wall, fixed; mp_two's find already ticked by tm_loupe, fixed), MUTATE=1 7 red; green alone: test14b, 14j, 14k, 14l, 14m, 14o, 14q, 14r, 14s, 14e, test8u (+6 scenes); test14c: ct_acts fixed (act 4 says today's city's line since the map round), ws_film red ("the tour's end offered no show", not yet traced); test9x red only on [voice] (new lines, not rendered); test13z [budget] red (26 of 25; Time 80 %'s To 100 % says it was not run since the lanterns); print play/cap/play80.png; PROTOTYPE_STRUCTURE, tests/README; build at 0

## Notes
- Build at 0 at the start (play/build0.txt).

## To 100 % (call 178: built to 80 %; the rest for the final 80 -> 100 % phase)
- (Play 80 %) test14c's ws_film red (the tour's end offered no show) after ct_acts: trace it against the committed tree (is it this round's journeys in 6.3, or the pace after ct_acts?); test13z's [budget] 26 of 25.
- (Play 80 %) The print: A day in 1700's dawn, dusk and night grades read faintly in the captures (JN.day passes them all; judge the grade on the phone); the two phones' frame sits below the stage (scroll); the loupe's dark and Playful frames were taken behind Ask's leftover panel.
- (Play 80 %) The loupe: Expert's How we know per change, the edge arrow to a change off the screen, a fade-in of the inside at open; the glass inside a scene or a story not offered (it closes); the clear glass's other time drawn on the camera's frame without the true perspective (Unity's stencil-masked TimePatch under a screen-space circle).
- (Play 80 %) What changed's finds: the patch's box is the scene's whole region (one change, the arcades); Expert's change list per region in Unity's several regions; the Time detective stamp's sticker art.
- (Play 80 %) Journeys: The city through time's stops are edited on the scene's foldout and in 6.3 (the same data); "The acts' rows move to 6.3" stays a link (test14c pins the scene's rows); Add a stop / Remove a stop in 6.3 not built; J3 (the morning) not yet a journey.
- (Play 80 %) A day in 1700: the night's lanterns are its last part (the painted night picture at the palace only); the bells' hour names (Expert: prime, vespers) and Fun's guide waking the city not said; the show's Along: The day is data (no 6.3 row yet).
- (Play 80 %) M1: the model's sink is a cut (it stands down with its place); the rise follows the replay, not the sweep's own year; the gaiola at 1758 waits for its Blender model; 3.3.5 › the model's use › When not built (it follows its place).
- (Play 80 %) Guess the year: along a route (one question a stop) not wired; Expert's free slide counts the control's year (the track's stops are uneven); Fun's choices are three stops, no picture ticks; the confetti (and its Reduce Motion off) not built.
- (Play 80 %) Which came first?: from the places' Built years and the wall's tiles (tapPicture), not the sort's own cards; 6.2 › the timeline sort › Pairs for Fun proposed (the switch is on 3.1 › Time › Games through time).
- (Play 80 %) Ask through time: the offline reading answers "show / see / what was" questions only; the live agent's set_time is registered but not tried with a key (no paid call); "a year with no content moves only the markers" said in the answer's words.
- (Play 80 %) The postcard's stamp: the visit card's stops visited not listed; the selfie carries the same postmark.
- (Play 80 %) The era filter: Search's chips row not given the eras (the sheet only); 2.6 › Filters › Era (On / Off) is data `D.app.main.search.eras` with no row yet. The Gallery by date: 5.2 › Gallery looks › Order's row and the year band under the counter not drawn (`galleryYears` is built).
- (Play 80 %) Several phones: the second frame is this whole page again (its load doubles the page's); the show's clock is not shared (each phone plays from the event), a scene ended on one ends on the other; the bench's missed stops are recorded (sp.bench) but not played as a reel; the QR code and "Pass the phone" not built; Unity's Netcode / Relay or Nearby.
- (Play 80 %) test10x / test10y (3.1 › Time's new foldouts, 6.3's journeys, 6.0's Shared play against EDITOR_INDEX) and the self-test not run.
- (The map 80 %) H8 and the static maps are drawn from the streets alone: the footprints' Overpass query failed twice (502, a mirror's timeout) and the round's cap is two, so no third was sent. Run `hero/H8/h8_fetch.py` once, then h8_mesh, h8_project, h8_blender and `hero/scripts/m13_static_maps.py`: the massing becomes buildings, the maps gain them. DGT LiDAR heights in Unity.
- (The map 80 %) The rise is the picture revealed cell by cell (each cell sliding up out of its tile); Fun's pop and soft tick, Expert's heights on tap and the sources line not built; the massing a few cm proud of the wall (true parallax) is Unity's.
- (The map 80 %) Act 4's wipe runs on the act's own time (both: the photo first); a wipe the visitor drags, or follows the time control, is Unity's shader mask (`_4.8`'s control). The grid is today's streets inside the palace's region; the old streets of the 1756-58 plan (faint, "Reconstruction") and the whole Baixa await the plan's georeference (half a day of points); M8 (Tinoco's 1650 plan draped) not built.
- (The map 80 %) You are here shows with Today's city (and the strip during a route); on the Wall Locator and in the welcome not yet; Expert's "the Madre de Deus convent, 1509" line not written (the site's name shows).
- (The map 80 %) The badge's place in focus is a tapped place (On tap); a place held in view, the "all of Lisbon around you" ring and Reduce Motion's no-swing not built; the arrow's angle is the facing's, not yet the tracked camera's yaw (Unity GeoDirectionRule).
- (The map 80 %) Go see it: Expert's walking and transit times and the opening line from Practical Info not shown; the geo: URL (Android's default) is declared but the Lab offers Google and Apple; Fun's "Let's go!" shown to the family's reader (the Reader) not wired.
- (The map 80 %) The card's Today Map: its words (Praça do Comércio, Baixa) are the block's own and the Lab's demo spot is the Praça Dom Luís I (one source: the block reads today.at, B2's To 100 %); the reference card holds no Today Map block, so the page (Visit › Map today) is where it shows.
- (The map 80 %) Today's city: street names in Expert drawn on the image (Python), a scale bar, the search's filters on the pins, Calm's no fly-to, the route's line through every stop; the treasure map's lines heavier than they should be; a dark treasure form.
- (The map 80 %) M16: one Where today question (the station); Expert's "drag today's pin onto the painting", the distance off in metres, the hint ladder's "Warmer" by distance not built; the bank's Editor shows the kind (passive) but no Add a spot.
- (The map 80 %) App › 1.2 › Components › Map (the Map component's looks per theme, moved up from 4.3's element) proposed to the index, not built: the static images carry the looks (light, dark, treasure).
- (The map 80 %) test10x / test10y (the new 2.6, 3.1, 4.3, 1.3 rows against EDITOR_INDEX) and the self-test not run.
- (The map review) The Ribeira Palace's today spot reads "Praça Dom Luís I" in Today's city's list while its Today Map page says "Praça do Comércio" (one today per place, from one home); act 3's grid and act 4's wipe shots covered by the tour's tap card in the print; City in 3D faint (street blocks); test14i's geo_shore flaky once.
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
- (B2) The fit's along-river stage is one line for every section; the 22 m panel needs a scale a stretch (piecewise, joined smoothly); the section blending of the camera is built but only tested on one section.
- (B2) The terrain is a demo profile inland of the river (d -> z), not the DGT LiDAR; the points' heights typed by hand.
- (B2) Half-automatic registration: the Wikidata proposals by name (a place's Q id field on 3.3.1), the point proposer of §5.5; the proposal today is the nearest named feature of the OSM fixture within 400 m.
- (B2) "Pick on the map" is Pick on the wall (no map in the Editor yet): the map round's screen gives a real map picker.
- (B2) The Today Map block still has its own geo field: it should read the place's today.at (one source; the card round).
- (B2) A tour step's today form (cue Tour step, the palace: "Today, this is the Praça…"), Ask the guide's show_today tool, the route's end's offer (_4.10 §5.4); the "this way" arrow and the facing (the map's 80 % round).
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
