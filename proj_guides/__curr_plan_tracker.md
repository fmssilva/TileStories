# Plan tracker: Lab round B2 (Where: the wall in the world, and today's city on the tiles; calls 178, 184; study `_4.10` §2, §3.3, §5.1-5.4, §5.6, §6.2 P10.M1 + the core of P10.M2)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- B2". Scratch: `...scratchpad\b2\` (print `b2\cap\where.png`). One heavy run at a
time (the `HEAVY_RUNNING` lock, name `builder-b2`; free memory > 3 GB, CPU < 40 %). No git writes. 8642 stays up. Do not touch `hero/`,
`__cond.md`, `IPCE/`, `___todo.md`. New voice lines registered only. No self-test, no FULL or core tier. No size or performance work. No paid media.
A foundation (call 178): later rounds read `geoToWall` / `wallToGeo`, the site and each place's today spot. Built to 80 %; the rest under "To 100 %".
Data: one Overpass query (ODbL, credited) for the Lab section; Google never an input to a bake (the build refuses it).

## Where it lives (decisions)
- **Step 0 (call 184), on B1's time model:** `world/time-plan.js` gains `timeSweep` (pure: the years between two positions paced so each
  place's Built year arrives on its own beat, in time order; Calm slower, Reduce Motion steps), the axis's `highlights` (span, name, zoom with
  its stops naming the quake's stills and acts), `setZoom` (the zoom's one writer, `G.time.zoom`), "map" in `TIME_RULES.by`; Fun's fourth
  tick (1147 "Long, long ago", importance 1). `world/time-control.js`: a tap on a tick, ⌂ and a step's move sweep (`tcGlide` on `timeSweep`);
  the ruler uniform (no accent ticks), the highlight band + chip in `--ts-highlight` (new token, proposed, orange in both modes); the zoom
  ruler under the global one (the connector lines, its own ticks, ×). `world/time-wall.js`: the rings and badges always on (fix B1's ring
  hidden at a standing date); the 3D model (rp1) follows the date; `world/wall-acts.js`: the region's pictures (1758 arcades, today's photo)
  follow the ✦ ruler too, and the zoom's stills (before, cracks, river, ash) draw from `G.time.zoom`. Editor: 3.1 › Time › an axis's
  **Highlights** (in place, + Add). Tests in the feature file: `tm_sweep`, `tm_rings`, `tm_highlight` (time-scenes.js).
- **Step 1, the georeference** `world/geo-plan.js` (pure, Node-tested; Unity `WallGeoreference`, `GeoWarp`, `StripCameraProjection`):
  `D.wall.geo` {demo, map_id, aligned, site {lat, lon, facing_deg, verified}, shore (today's, from the OSM fixture), terrain (demo profile),
  points (11 demo control points), camera.sections, warp {tps, lambda}, fit (passive)}; `geoFit` (stage 1 monotone along the river, stage 2
  the strip camera per section by variable projection, stage 3 the TPS, the fold check), `geoToWall`, `wallToGeo`, `geoProblems`,
  `geoDistance`, `geoBearing`, `geoWords` (the passive fit line). Editor 3.1 › Tracking (heading over `wall:scale`) › **Georeference**
  (`wall:geo`, `editor`-side rows in `world/geo-editor.js`): the Immersal map record line, the site and facing, the fit line, the points as
  an accordion (Confirm · Off, its error in m and tiles, ▶), the handles on the Lab's wall (drag = one Undo step, refit + re-bake).
- **Step 2, today's spot:** `poi.today` a record {state, at {lat, lon}, from, demo, name}; one reader `placeToday(p)` (state) and
  `placeTodaySpot(p)` (world/places.js); the readers moved (find-plan, find, suggest, time-plan, time-wall, world-rows); 3.3.1 › Today ›
  Where it stands today (Confirm the OSM proposal · Pick on the wall · Same as painted); 3.3.2 › Painted spot (derived, read only, the drift).
- **Step 3, the wow** `world/map-layers.js` + `.css` (Unity `MapLayerAsset`, `MapLayerView`): kind **map layer** in `core/effects.js`
  (Library › 5.2) with `ml_streets`, `ml_shore`, `ml_spots`; three uses on 3.1 › On the wall (cue Button); the bake (`geoBake`, into the
  media records `geo_streets`, `geo_shore`, `geo_spots`, kind map, make.how geo, ODbL) at boot and on every refit; the OSM fixture
  `world/geo-osm-lab.js` (one Overpass query, credited); the one look rule (dim ≤ 30 % / Calm 15 %, constant width, ≤ 5 names (Fun and
  text L 3), a reveal along the river (RM a fade), the art under every layer); the time link (the layers' When is Today: at Today the
  control offers See today's city; ✦ › Today's city sweeps to Today by "map"; ⌂ fades them); the city bar (title, the three switches,
  the credit, Expert's honesty line, text L's list, ⌂).
- **Step 4, the Editor:** 3.1 › Georeference; 5.2 › Map layer looks (automatic in Looks by kind); 3.3.1 › Today; each row's ▶.
- **Step 5, lines:** ml_offer, ml_streets_line, ml_shore_line, ml_spots_line, ml_honest_line (Fun + Expert, EN + PT), registered only.
- **Tests:** `tests/test14h.js` (Node, MUTATE: the synthetic camera recovered within 1 %, a moved point raises the worst, crossed points
  fold, a street's points within the fit's error, the credit on, Google refused, the layers' When is Today; the sweep's order); `tests/test14i.js`
  (feature: tm_sweep, tm_rings, tm_highlight, geo_points, geo_streets, geo_shore, geo_spots, geo_time + the Editor, MUTATE), run twice.
  Green alone: test14f, test14g (moved: Fun's four ticks), test14b, test14c, test14d, test12s, test8u (scenes count moves).
- **Editor index (proposed to the Architect):** 3.1 › **Tracking** heading › **Georeference** (part `wall:geo`); 3.1 › Time › an axis's
  **Highlights**; 3.3.1 › Today › **Where it stands today**; 3.3.2 › **Painted spot** (part `pl:geo`); 5.2 › **Map layer looks**; 3.1 ›
  On the wall: the three map uses (cue Button); the ✦ menu's **Today's city** row.

## Steps (brief order: 0, 1, 2, 3, 4, 5, then the tests)
- [x] 0 (built; looked at: z_pl sweep frames, the band, the zoom with its lens, the Editor's Highlights) call 184: the sweep, the rings always on (+ the 3D model and the region's pictures follow), the highlight and its zoom ruler, 3.1 › Time › Highlights
- [x] 1 (built; Node fit: Median 31 m · 90 % under 48 m · worst Chagas 56 m; looked at: Georeference, the handles, a drag + Undo) geo-plan.js (fit, API, problems), D.wall.geo (São Paulo section, 11 demo points), 3.1 › Tracking › Georeference, the handles
- [x] 2 (built; readers moved: find-plan, find, suggest, time-plan, time-wall, world-rows; test13x's selector moved to .today.state) poi.today record, one reader, 3.3.1 › Where it stands today, 3.3.2 painted spot
- [x] 3 (built; Overpass query made once (the 2nd try; the 1st 502, no data); looked at: the streets, shore, spots, the bar, the offer at Today) the OSM fixture, the bake, the map layer looks, the drawing, the city bar, the ✦ row, the time link, the forms
- [x] 4 (built) the Editor rows' ▶, 5.2 looks, the passive lines
- [x] 5 (words.js: tc_zoom_line, ml_offer, ml_streets_line, ml_shore_line, ml_spots_line, ml_honest_line; Fun + Expert, EN + PT) new guide lines registered
- [x] tests: test14h ALL PASS 10 + 9 MUTATEs red; test14i ALL PASS (runs 3-7) + 8 MUTATEs red (shore's made red by counting the drawn points); green alone: 14f (moved), 14g (moved), 14b, 14c, 14d, 12s, 8u (moved: +8 scenes); test9x [name] green, [voice] 2 reds only for the 24 new recordings
- [x] print b2/cap/where.png (six rows: the four looks, text L, Calm; looked at and fixed: the framing, the street names' room (four stretches each), the spots' words before the streets', Fun's shorter Gone stamp, text L's list capped at six, the control's acts wrapping); [x] docs (PROTOTYPE_STRUCTURE, STATE_MAP, tests/README); [x] merge plan 185 "B2 done"; build at 0 (build8)

## Notes
- Build at 0 at the start (b2/build0.txt).
- Overpass: the first try returned 502 (the server at capacity; no data); the retry gave the fixture (255 KB raw, 182 streets, 25 places, the coastline), trimmed into world/geo-osm-lab.js (35 KB).
- test14h (Node) ALL PASS 10 checks, its 9 MUTATEs each red; test14i run 1-2 reds were mine (the reveal's wait, Fun's setup, Reduce Motion's fade read in ms), fixed; runs 3-4 below.
- The fit's error metric: metres along the river by the section's scale and inland by the eye's local scale (capped 6x): near the eye's level a wall unit covers too much ground.

## To 100 % (call 178: built to 80 %; the rest for the final 80 -> 100 % phase)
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
