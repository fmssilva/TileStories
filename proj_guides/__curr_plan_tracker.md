# Plan tracker: Lab round 80 % · Time (P10.T2 time in the card, P10.T3 the zoom into 1755 and the day; calls 178, 184, 193; study `_4.8`)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- 80 % · Time". Scratch: `...scratchpad\time\` (print `time\cap\time80.png`). One heavy run
at a time (the `HEAVY_RUNNING` lock, name `builder-time`; free memory > 3 GB, CPU < 40 %). No git writes. 8642 stays up. Do not touch `hero/` (except the
new `hero/scripts/t3_night.py`), `__cond.md`, `IPCE/`, `___todo.md`, `__night_diary.md`. New voice lines registered only (no render). No self-test, no FULL
or core tier. No size or performance work. Paid: at most 2 night drafts (~$0.27 in all). Built to 80 %; the rest under "To 100 %".

## Where it lives (decisions)
- **Step 0 (call 193 b), any detour keeps the route:** `world/route-stack.js` `rsPlaying`: a route held by any detour (a card, Ask, a scene,
  the Stop, Explore) is "held" for every start of another route (not only from Explore), so the Butterfly asks and Switch pushes it on the
  stack; Continue resumes at the cut stop. Scene `rt_butterfly` extended (a card holds the wall tour; the welcome's route chip asks).
  **The pills over Explore:** `screen/main.js` `mainPaint`: the tour's pointers-only layer draws on the main screen only.
- **Step 1, the zoom (A2, J3):** `world/time-plan.js` the zoom stops gain `h` (the hour, for the clock) and `parts` (the scene's parts
  shown); `whenFits` reads a zoom tag (`{zoom, stops}`) and a Day tag; `world/time-control.js`: the ⌕ on a highlighted tick (a tap opens its
  zoom), the breadcrumb "1755 › 1 November" (1755 is the way back), Expert's clock face; J3 "The morning of 1 November" a 6.4 story
  (`world/story-plan.js`, its beats the zoom's stops, Solemn: no music, its quiet end), offered in the zoom (Watch the morning) for Expert
  at Classic and Deep (never Fun, never Quick); uses with a zoom When (the ships at the quay at 09:30 only) and every other use waits while
  the zoom is open (the Solemn frame).
- **Step 2, the day (A3, L1, W4):** new `world/time-day.js` (Unity `TimeDayDial`, `DayLookVolume`): the Day axis's dial in the time control
  (dawn · morning · dusk · night; a drag turns it, a tap glides; at most one light change a stop, the glide >= 0.4 s a stop: under 3 a
  second); the looks Dawn, Dusk, Night (`D.wall.dayLooks`, Library › 5.2): each a grade on the wall's copy (Dawn cool and pale + mist on
  the river; Dusk warm; Night a multiply by the night blue, then a floor (canvas `lighten` with the painting's darkest blue: the painting
  never goes below it), the windows' and lanterns' glows), blended between two stops; Night's painted part (the draft, else the library
  picture) as a region patch on the palace. W4: the lanterns (a new use, `D.wall.onWall`, When the Day axis's dusk and night) and the
  carriage (When before 1755). Pure rules in `time-plan.js`: `dayGrade(look, k)`, `nightFloor`, `dayGlide`.
- **Step 3, offers (A4, A5):** `time-plan.js` `sunPhase(date, lat, lon)` (NOAA's formula); `time-day.js`: the Lab clock (the preview bar's
  "The hour", cycling dawn · noon · dusk · night · this computer's), the offer at the one pace (ambient): "It's evening here too: see the
  city at dusk?" (Show me · Not now), once a visit; on 1 November (Test › Today is) the anniversary's sober offer, Expert only.
- **Step 4, time in the card (C1-C4):** new `world/time-card.js` (Unity `TimelineEventYearField`, `CardTimeChip`, `QuickFactsLifeLine`):
  C1 the Timeline's strip opens on the lit event, each event matching a stop has See it on the wall (the card lowers, the wall sweeps there,
  the control opens); C2 Before and After's Source Two stops (its sides from the stops' records); C3 the In 1758 × chip under the hero (the
  card opened from the control keeps the wall's time; × home); C4 the life line in Quick Facts (built · lost · today, each a tap to that year).
  The ✦'s control no longer sends the wall home when a card opens (it closes and comes back when the card closes).
- **Step 5:** J4 `world/step-onwall.js` (a step's Go to a time; the tour's end goes home); G1 `world/wall-sort.js` (the fly-back opens the
  control and sweeps to each card's year).
- **Step 6, S1:** `world/sound-walk.js` a bed's When (dawn birds, night quiet, the quake's silence) from the existing beds.
- **Step 7, the Editor:** 3.1 › Time › The day (its stops, each its look); a highlight's zoom stops (parts, uses); 5.2 › Dawn · Dusk · Night;
  3.3.7 Timeline › See it on the wall; Before and After › Two stops; 3.3.8 a step's Go to a time; each with ▸ demo and ? help.
- **Step 8, lines:** registered EN + PT, Fun + Expert.
- **Tests:** `tests/test14n.js` (Node, MUTATE), `tests/test14o.js` (feature: tm_zoom, tm_day, tm_now, tm_card, tm_step from new
  `world/time-day-scenes.js`, MUTATE), run twice; green alone: test14f, test14g, test14j, test14k, test8u, test14m (route-stack), test14i.

## Steps (brief order: 0, 1, 2, 3, 4, 5, 6, 7, 8, then the tests)
- [x] 0 call 193 b (route-stack rsPlaying: any held route asks) + the pills over Explore (main.js mainPaint: main screen only); rt_butterfly extended (card hold, Take me there)
- [x] 1 the zoom: ⌕ on the band, the breadcrumb (‹ 1755 › 1 November), Expert's clock face (zoomHour, clockHands), stops' h and life, the Solemn frame (life.timeWait), J3 the zoom's telling (storyOf("zoom:hl_quake")), Watch the morning
- [x] 2 the day: world/time-day.js (the dial, the looks: grade + floor + parts), D.wall.dayLooks, the night draft (media t3_night), W4 (ow_lanterns + wl_lanterns part glow; the carriage's When; effectAlone for a use resting out of its When)
- [x] 3 sunPhase, the Lab clock (preview bar The hour), the offers (hour, 1 November) in time-day.js
- [x] 4 world/time-card.js (C1 See it, the strip on the lit event; C3 the chip; C4 the life line, 4.3 Quick Facts › Its life line); C2 media/compare.js Two stops; time-control keeps the time when a card opens
- [x] 5 J4 step-onwall.js (atTour(poi).time by ref, autotour's onWallTime; home at the next step and at the end); G1 wall-sort.js
- [x] 6 S1 sound-walk.js (a bed's at: always / by day / at night; the day's loudness; the zoom's silence)
- [x] 7 the Editor: 3.1 › Time › The day (Its look a stop, Offer it at the real hour); 5.2 › The time of day (tod:looks: Grade, Strength, the windows' glows, Mist); Before and After › Source Two stops (Then stop, Now stop); 4.3 › Quick Facts › Its life line; 3.3.8 › a step › Go to a time; 3.2 › a section › Its sound › When; each row its ▸ demo (rowDemos) and ? help
- [x] 8 the new lines (core/words.js: tc_zoom_watch, tm_crumb_line, tc_day_aria, tm_dial_line, tm_offer_dusk, tm_offer_night, tm_offer_1nov, tm_offer_yes, tm_chip*, tm_seeit, tm_life*, pbar_hour*; Expert's in the expert map; J3's five beats on the highlight's telling); registered in voice.lines, not rendered
- [x] tests, print, docs, merge plan 194: test14n ALL PASS 12 + 6 MUTATEs red; test14o green runs 4, 6, 7 (runs 1-3, 5 reds mine, fixed) + MUTATE=1 10 reds; green alone: test14f, test14g, test14j, test14k, test14l, test14h, test14m, test14i, test8u (moved +5 scenes); print time/cap/time80.png; PROTOTYPE_STRUCTURE, tests/README; merge plan 194 "Time 80 % done"; build at 0 (build5 + the run2 build)

## Notes
- Build at 0 at the start (time/build0.txt) and at the end. Round end: no strays (0 Playwright Edge; the two node processes are the servers of 2026-11-25), the lock free, 8642 up, 8644 not started, about 6.5 GB free.
- A stray copy of the lock (HEAVY_RUNNING in _4.2_TileStories_Lab, written by a mistyped path of mine) was removed. hero/: only the new scripts/t3_night.py and the ledger rows it wrote (COSTS.json, run t3).

## Media
- Searched: the Lab's media (core/media.js, MEDIA_MAP.md: no night or dawn picture; only the Epoch repaint template) and the web (Wikimedia
  Commons / public domain: no night view of the riverfront in the tile style; the Gabriel del Barco panorama is the day). Made: 2 takes
  with Nano Banana 2.1 on H7's palace crop (hero/scripts/t3_night.py, ledger rows run t3): take 1 $0.0457, take 2 $0.0453, $0.091 in all
  (ledger total $3.1681). Picked take 1 (more lit windows, the wow) -> lab_src/assets/media/t3_night_take1.jpg, record media:t3_night.

## To 100 % (call 178: built to 80 %; the rest for the final 80 -> 100 % phase)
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
