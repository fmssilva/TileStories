# Plan tracker: Lab round 80 % · Routes (P10.11 More routes: the story route S5, the cameo, themed routes, the Butterfly; calls 178, 190; studies `_4.5.1` §4.1, §4.3, §6.1, `_4.5` T3, T4, T7, T8, §5.4, `_4.9` §5.1, §5.9 S5, F6, F9, Q5)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- 80 % · Routes". Scratch: `...scratchpad\p1011\` (print `p1011\cap\routes.png`). One heavy run
at a time (the `HEAVY_RUNNING` lock, name `builder-p1011`; free memory > 3 GB, CPU < 40 %). No git writes. 8642 stays up. Do not touch `hero/`,
`__cond.md`, `IPCE/`, `___todo.md`. New voice lines registered only (no render). No self-test, no FULL or core tier. No size or performance work. No paid media.
Built to 80 %; the rest under "To 100 %".

## Where it lives (decisions)
- **Step 0 (call 190 a), the prop on the guide's head:** new `mascot/props.js` + `.css` (Unity `MascotProp`, an attachment on the head bone):
  `D.guide.props` (look assets of Guide › 7.1: the wig, the captain's hat; their art in a DATA region), `azPropWear(id)` / `azPropOff()`
  (`G.azProp`); the 3D model wears it through `Azu3D.prop(id)` (a $0 three.js draft parented to the head bone; a drop-on flourish, none
  under Reduce Motion or Calm); every host still showing the model's picture gets the 2D sprite (`.az-prop`). The cameo's card in
  `world/story-show.js` carries the guide's figure (`.st-guide`, an `az3dHost` host after the wall walker), so the costume shows on the
  wall and in the reel; the prop goes on at the cameo's line, off at the guide's after-line. (b) the caption stays above the action bar.
- **Step 1, the story route:** the pure part in `world/story-plan.js` (S5 `s5_ship` on 6.4: Imagined, its own kind line, the captain's
  cameo, one choice (F9, `choice: {a, b}`, the two branch beats played only through it), `link: place` beats, the end `callback` (a find
  on the river; Fun then tells it back); `storyRouteStops(story, plan)` the stops from the links, never typed). The route record in
  `world/wall-route.js` (`D.wall.routes`: `ship_route`, Type: Story, `story: "s5_ship"`, its name the story's); its play in new
  `world/story-route.js`: a Type: Story route with a story is told by the story runner on the wall (`storyPlay(id, {route})`), the guide
  standing on the wall and walking the ledge at each link beat (T4: `azWallStand` walk, the next marker lit and pulsing), the stop n of m
  kept for Continue. Stops: the Tagus (the Arched gate) → the square (the Twin-tower church's card) → the Ribeira Palace → the bells (the
  Domed church: the Twin-tower church is the square's stop) → Castle Hill.
- **Step 2, the cameo voice (Q5):** `services/voice.js` `VOICE_RECIPES.cameo_man` (the set's own voice, pitch -10 %, rate -8 %) and
  `cameo_woman` (the other voice: Sonia · Raquel); a beat's `teller.cast` picks it; the story's lines registered with the recipe;
  `voicebench/render.py` takes a recipe's `voice` (no render). 7.1 › Voice and guide: "The cameo voice" (passive).
- **Step 5, Parallel Tracks:** new `world/route-stack.js` (Unity `RouteStack`): another route started during a route asks the Butterfly
  ("Switch to … ? Your place here is kept"); Switch pushes the playing route on `ui.routeStack` (held as a detour), the new one plays;
  Explore's rows say Continue (stop n of m) for every held route; Continue pops it and resumes at its cut stop (`_4.5.1` §4.3). The pure
  stack rules `routeStackPush` / `routeStackTake` in `world/route-plan.js`.
- **Step 3, themed routes (T3):** new `world/route-themes.js`: `routeThemes` (pure, route-plan.js: a topic with 3 places or more); each an
  automatic route `theme:<topic>` (answered through `routes.auto`), ranked by the visitor's interests; at most 3 at the welcome
  (`welcome.routes`), the rest in Explore; 6.1 "Automatic · topic" with Hide · Make it mine.
- **Step 4:** a written route's Topics and Icon rows in 6.1; Make it mine copies an automatic route into a written one.
- **Step 6:** Explore's Moments row (`explore.secs`, the wall's moments).
- **Step 7, the Editor:** 6.1 › a route › Type: Story › Its story (a picker into 6.4); 6.4 › a beat's Link and Choice; 6.1's topic routes;
  7.1 › Props; the clicks counted.
- **Step 8, lines:** S5's beats, links, cameo, dilemma, end; the Butterfly, Continue, the themed routes' intros; EN + PT; registered.
- **Tests:** `tests/test14l.js` (Node, MUTATE); `tests/test14m.js` (feature: rt_story, rt_choice, rt_theme, rt_butterfly, rt_prop, rt_editor
  from new `world/story-route-scenes.js`, MUTATE), run twice; green alone: test14j, test14k, test14g, test8u.

## Steps (brief order: 0, 1, 2, 5, 3, 4, 6, 7, 8, then the tests)
- [x] 0 the prop on the guide's head (mascot/props.js + .css; Azu3D.prop on the head bone; the cameo card's figure .st-guide; looked at: S1's wig on the wall and in the reel, S5's hat on the walker; the captain's plume added after the look, the explorer model wears its own tricorn)
- [x] 1 S5 and the story route (story-plan.js S5, choice, link, callback end, storyStops; story-route.js; story-show.js links walk the ledge, the dilemma, the callback; looked at: the link, the cameo, the dilemma, the end)
- [x] 2 the cameo voice (VOICE_RECIPES cameo_man / cameo_woman; the registry with recipes; render.py a recipe's voice; 7.1 › The cameo voice)
- [x] 5 the Butterfly and the stack (route-stack.js; route-plan.js routeStack*; route-resume.js rtHeldOffer / rtContinue)
- [x] 3 themed routes (route-themes.js; route-plan.js routeThemes, routeThemesRank; the welcome's route chips, wall-welcome.js)
- [x] 4 topics, icon, Make it mine (route-themes.js expRoute.rows; 6.1's topic routes Hide · Make it mine)
- [x] 6 Explore's Moments row (wall-show.js)
- [x] 7 the Editor (6.1 several routes, ui.routeEd; Type: Story › Its story; 6.4 Link, Choice, Its pick, Its join; 7.1 Props; tree.js)
- [x] 8 the new lines (words.js: rt_switch*, rt_theme_name, rt_theme_intro, rt_story_tour, explore_moments; S5's in story-plan.js)
- [x] tests: test14l ALL PASS 8 + 5 MUTATEs red; test14m green runs 5-6 (runs 1-4 reds mine, fixed) + MUTATE=1 7 reds; green alone: test14j, test14k, test14g, test8u (moved: +6 scenes); print p1011/cap/routes.png; docs (PROTOTYPE_STRUCTURE, tests/README); merge plan 191 "P10.11 done"; build at 0 (build6)

## Notes
- Build at 0 at the start (p1011/build0.txt) and at the end (build6).
- Round end: no strays (Edge 0; the two node processes are the servers from 2026-11-25), the lock free, 8642 up, 8644 not started, 5.4 GB free.
- Python heredocs with apostrophes ran fine when quoted (<<'EOF'); the scripts with quotes were written with the Write tool.

## To 100 % (call 178: built to 80 %; the rest for the final 80 -> 100 % phase)
- (P10.11) A story route's stop plays only its story's beats: P3's "the place's own tour shrunk at each stop" (the route runner's stop tour inside a story route) not built.
- (P10.11) The explorer model already wears a tricorn: the props sit over it (the wig covers it, the captain's hat sits above it, with a plume to read apart); Unity: hide the model's own headwear while a MascotProp is worn (a separate hat mesh), and fit each prop per model (today one fit from the model's top over the head bone).
- (P10.11) The 2D sprite on a still sits at a fixed place on the figure (-14 % from its top); no drop-on flourish in 2D (the 3D prop has it). The card's Dialogue block for a cameo (F6) not built; "in the card" is the guide's figure wherever it shows.
- (P10.11) The woman's cameo voice (Sonia · Raquel) is registered but no story has a woman's cameo yet; the cameo lines (S1's Pombal, S5's captain) await the Architect's render (render.py's recipe voice and prosody).
- (P10.11) The dilemma: "what other visitors chose" after 30 votes (F9, Expert) not built; with no pick the first branch plays after 12 s; the film's picks are tapped in the reel's caption (no scene walks S5 like a film).
- (P10.11) The Butterfly asks for a route playing, or held by a visit to Explore; a route held by another detour (a card, Ask) and then replaced from elsewhere still ends as before; the stack lives in memory only (not in the RoutePlace saves).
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
- (B2) The card's pictures by the date (the Gallery by Depicts) and the zoom's own pictures (the Time 80 % round); the zoom's last two stops
  share the ash still.
- (B2) On the long wall framing the marker names ("· until 1755") and the spots' words compete; a spot's words on focus only at small sizes.
- (B2) Fun's ruler: the first tick's words ("Long, long ago") clipped at the track's left end; inset the end labels.
- (B2) test10x, test10y (the tree against the index: the Tracking heading, wall:geo, pl:geo, the 3.1 and 3.3.2 TODO lines) and test13x
  (3.3.1's Today at today.state) not run.
- (B1) Fun's picture ticks (thumbnails from the stops' stills) and the guide holding a lever; the guide counting the markers as they pop (Fun).
- (B1) Expert's era bands under the track (8.2's eras), the true-spacing switch and the durations between stops.
- (B1) The Timeline block's "Now" picture and the Header's Split then and now are code literals (now today's photo): make them data and
  put them in the Today label check; the check reads only a Before and After's After labelled Today (a Before label, a caption's year not).
- (B1) The fixed rules not built yet: home after a 30 min pause, home at a tour's end (J4, the Time in the card round), one control on screen.
- (B1) G.time holds indices: an Undo that adds or removes a stop sends the wall home; a stop-id position would keep the visitor's stop.
- (B1) The label resolver crowds when several long "· until 1755" names meet (the long wall); a shorter Lost tag or a tag on focus only.
- (B1) Calm's growth "an era at a time, all at once" (today each place fades on its own at its year); the Day axis's control and dial (the Time 80 % round).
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
