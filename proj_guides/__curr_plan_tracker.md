# Plan tracker: Lab round B3 (The beat: one shape for stories, acts and routes; calls 178, 187; study `_4.9` §2.3, §5.1-5.4, §5.6, §5.8, §5.9 S1 + S4, §6.2 P10.11a)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- B3". Scratch: `...scratchpad\b3\` (prints `b3\cap\beat.png`, `b3\cap\map_contrast.png`). One heavy run
at a time (the `HEAVY_RUNNING` lock, name `builder-b3`; free memory > 3 GB, CPU < 40 %). No git writes. 8642 stays up. Do not touch `hero/`,
`__cond.md`, `IPCE/`, `___todo.md`. New voice lines registered only. No self-test, no FULL or core tier. No size or performance work. No paid media.
The last shared foundation of call 178: later rounds read `storyOf`, `storyPlan`, `storyReach`, a beat's When / Where / What. Built to 80 %; the rest under "To 100 %".

## Where it lives (decisions)
- **Step 0 (call 187), on B2's map layers:** `core/effects.js` Map layer knobs `casing_pt`, `band_pt`, `ring_pt` (names in `EFFECT_KNOB_NAMES`), the
  streets 3.4 pt over a 2.2 pt dark casing, glow 12; the shore a 16 pt water band; the spots' rings 8 pt with a casing disc; `core/theme.js`
  `--ts-map-ink` #FFFBF0, `--ts-map-glow` #FFB547 (alpha 1), `--ts-map-water` #9BEBFF, new `--ts-map-casing` #140C04@0.78 and `--ts-map-water-band`
  #3FB8E8@0.34 (both modes, proposed + awaiting); `world/map-layers.js` `mlPath` / `mlCasing` (every casing of a layer before any line); the dim
  cap stays 0.3 (the painting at 70 %). Fun's ruler: a tick inside a highlight with the band's own words drops its label (`tcSameWords`,
  `world/time-control.js`).
- **Step 1, the beat** `world/story-plan.js` (pure, Node-tested; Unity `StoryDefinition`, `StoryBeat`, `StoryRule`): `STORY_RULES`; `D.wall.stories`
  (S1 on 6.4); a one-place story is its card's Story block (`b.c.story`: kind, sure, sources, hook, teller, end) + the page rows as beats (each
  row's `beat`: when, frame, use, act, moment, disputed, find, tags.len); `storyOf(id)` ("card:<point>" or a 6.4 id), `storyList()`,
  `storyBeatWhen` (B1: a stop, or an act's stop, plus a zoom stop), `storyBeatWhere` (B2: a part, a `box_cm` frame, a place's spot today
  through `geoToWall`, else its place's marker), `storyPlan(story, {len, aud, motion, lang, text})`, `storyReach(story)`, `storyProblems`
  (run in the build by `tools/effects_check.js`), the adapters `storyFromActs(scene)` and `storyFromMoment(moment)` (by reference, no copy).
- **Step 2, two hosts** `world/story-show.js` + `.css` (Unity `StoryRunner`, `ReelView`, `HonestyLabelView`): `G.story`; `storyPlay(id, {way, by})`;
  On the wall (each beat's target lit with the show's aim target (`aimTargetDraw`, extracted from show-watch's aim), its use fired
  (`lifeFire`), its When set (`setTime` / `setZoom` by "story"), the guide pointing, the line said; the arrow when off screen); Like a film
  (the rest view framing each beat's detail upright 9:16 by pan and zoom (`wchFilmPut`), captions, the segments, a tap forward, Look up at
  the end with the aim target, "Another story here · Back to the wall"); the default way: the camera on the wall first, else
  `sgMem().showWay`, else the film.
- **Step 3, the stories:** S1 "Bury the dead, heal the living" on 6.4 (E3's acts by reference); S4 "The empty square" on the square's card
  (its find, its end offer: the show's square part `sq1`, labelled the app's addition). Quick / Classic / Deep, Fun / Expert, EN / PT.
- **Step 4, the kind label:** History · Legend · Curiosity · Imagined (the `recon` message's variant), "people say" on a disputed beat, How we
  know (a Deep beat or a row).
- **Step 5, triggers:** the card's Story block (▶ Watch · Tell it on the wall); the finale's "Tell me the story" (Expert, after E3's acts, in
  the control's acts); a story as a suggestion kind and an offer at the one pace.
- **Step 6, the Editor:** 3.3.7 › the Story block: its story rows (Kind, How sure, Hook, Teller, The end) + each row's beat (When, Frame, On
  the wall, Disputed, Find), passive length and reach lines, Try ▶; Experiences › **6.4 Stories** (new list node, first row "Automatic ·
  from the cards"); Guide › 7.2 › **Stories** (the story words, Aa).
- **Step 7, fold-ins:** g3's "Now the story." a warm hook; T7's "1750" → c. 1700.
- **Step 8, lines:** the kind lines, "people say", Look up, Another story here, the two stories' beats; EN + PT, Fun + Expert; registered.
- **Tests:** `tests/test14j.js` (Node, MUTATE); `tests/test14k.js` (feature: st_wall, st_film, st_pombal, st_square, st_editor from
  `world/story-scenes.js`, MUTATE), run twice; green alone: test14h, test14i, test14f, test14g, test14d, test8u.
- **Editor index (proposed to the Architect):** Experiences › **6.4 Stories** (list node, items `exp:stories`, part `exp:story`); 3.3.7 › the
  Story block's story rows (part of the block's foldout); Guide › 7.2 › **Stories** (words foldout `gt:stories`).

## Steps (brief order: 0-8, then the tests)
- [x] 0 call 187 (built; looked at: `b3/cap/map_contrast.png`, before / after in the four looks; Fun's ruler "The big shake" once)
- [x] 1 story-plan.js, the record, the reader, plan, reach, problems, adapters (built; test14j ALL PASS 8, its 5 MUTATEs red; storyProblems in the build: 0)
- [x] 2 the two hosts (story-show.js / .css; looked at: wall p1, p3 cameo, Look up; film p1, p7 arcades, How we know; S4 find and offer; the card's two ways in)
- [x] 3 S1 (D.wall.stories) and S4 (POINTS.square's Story block + rows)
- [x] 4 the kind label (recon's story variant) and How we know (the sheet; S1's How we know a Deep Expert beat)
- [x] 5 triggers: the card's ▶ Watch · Tell it on the wall, the ✦ menu's A story here, the finale's Tell me the story, the guide's offer at a held place (OFFER_PACE ambient)
- [x] 6 the Editor (world/story-editor.js: 3.3.7 › the Story block's story rows and each row's beat; 6.4 Stories (Automatic first, S1 in place); 7.2 › Stories words; st_editor green)
- [x] 7 fold-ins (g3 in guide/tour.js and guide/focus.js: "Want to see the palace as it really was?"; T7's 1750 → c. 1700 in _4.5 and _4.9 §2.2)
- [x] 8 new lines (words.js gt:stories: 30 rows, 12 Expert words; the stories' beats in the voice registry)
- [x] tests: test14j ALL PASS 8 + 5 MUTATEs red; test14k green runs 3-4 (runs 1-2 reds mine: the people-say tag during its lead-in, the find's hold region, the palace rows' frames all one marker, the test's Calm via twMotion; fixed) + 7 MUTATEs red; green alone: 14h, 14i, 14f, 14g, 14d, 8u (moved: +5 scenes); print b3/cap/beat.png (five looks, text L; the Editor) and b3/cap/map_contrast.png; docs (STATE_MAP, PROTOTYPE_STRUCTURE, tests/README); merge plan 188 "B3 done"; build at 0 (build12)

## Notes
- Build at 0 at the start (b3/build0.txt); after step 0 (build1).
- Step 0's before shots were taken on the B2 build (the same page) before the step-0 build.
- Round end: no strays (node, Edge), the lock free, 8642 up, 5.3 GB free; build at 0 (build12).
- A sed with \S broke story-plan.js and story-show.js once (both rewritten whole): never sed a regex class into code.

## To 100 % (call 178: built to 80 %; the rest for the final 80 -> 100 % phase)
- (B3) A beat's length is its own tag (a 6.4 beat's `tags.len`, a card row's `beat.len`), beside the tags' importance (scopeShown): fold it onto the importance when beats become guide steps.
- (B3) The cameo: the wig drawn on the guide's head (a look asset, Guide › 7.1) and its second voice (P10.11; Sonia · Raquel, call 178 b); today a card with the prop beside the words.
- (B3) S1's p4 (the parish questions) frames the palace front: its engraving or document scan (Stock); p6's gaiola as the 3D cage (F7, the Blender model).
- (B3) A story as a kind in the suggestions' facets (world/suggest.js); today the ✦ menu's A story here and the guide's offer at a held place.
- (B3) Experiences › 6.0 › Shared rules › Stories (the reel's code declarations, the thread On / Off, the end's pace) not built.
- (B3) 6.4: Add / Move / Remove a beat, a place picker per beat, Choice, Link before a stop; Automatic's Edit in its card opens 3.3.7 only when that place is the open one.
- (B3) The Story block's Starts (a date, E9), How we know as a row, Ready · n of m reviewed (the historian's tick a beat).
- (B3) The guide's point aimed at the beat's target (the director's point is plain today); the wall caption can cover a target low on the screen (its arrow points).
- (B3) The reel's landscape letterbox when the phone is turned; Calm's slow cross-fades between frames (a glide today); pause and resume at a beat (§5.8 rule 10).
- (B3) Heard ✓ and the visit's `heard` across visits (P10.11c's shelf); the square's Story block preview shows the palace's picture (one storyPic).
- (B3) The finale's Tell me the story is tested on the time control's journey host with a stand-in scene, not after a played scene.
- (B3) test10x, test10y (the 6.4 node, 7.2 › Stories, the parity with EDITOR_INDEX) and the self-test (6.4's rows' demos) not run; the new lines and g3's changed words to render in Ryan · Duarte.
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
- Round end: no strays (node, Edge), the lock free, 8644 not started, 8642 up, 5.1 GB free; build at 0 (build12).
