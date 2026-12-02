# D · Lab features against the Unity plan, structure and Editor index (2026-12-02, read-only)

- **Question:** which behaviours a visitor or author can do in the Lab are not named by `_6.0` (406-line version, commit 2184936), the domain folders or `EditorIndex.json`?
- **Read:** `_6.0` (all, current); `EditorIndex.json` (flattened: 874 lines, every row); `DOMAINS.md`; Lab source `lab_src/src/**` (6.2 MB, 412 files) through six module inventories (file:line each) + mechanical extraction of every `D.*` branch, `P.*` key, `actionDef`, scene array, `localStorage` key.
- **Not done:** no Unity, no tests, no Lab build, no browser. Another agent was editing `lab_src/src` (L2c): line numbers are the working tree's, may drift by a few lines.
- **Marks:** **[V]** re-checked by me in source · **[A]** read in source by a module inventory (file:line given), not re-checked · **[S]** suspected.
- **Paths:** relative to `proj_guides/_4.2_TileStories_Lab/lab_src/src/`. `_6.0:N` = line N of the plan today. Index ids shortened (`…` = the node's prefix).
- **Status:**
  - `covered` = a plan line names it and an index row configures it (or it needs no setting);
  - `index-only` = an index row holds it, the plan's block names only the title;
  - `plan-only` = the plan names it, no index row or no data key;
  - `implied` = only a block's title covers it; no line, no row;
  - `missing` = neither names it;
  - `not-in-Lab` = the plan names it, the Lab never designed it (Unity would design it, against `_6.0` §9 "a domain enters Unity decided").

## 0 · Verdict

- **Counts (rows below):** covered 153 · index-only 71 · plan-only 8 · implied 37 · missing 32 · not-in-Lab 18 (319 rows; one row often groups several small behaviours).
- The big features all have a block. The gaps are the **second level**: what a "runner", a "tour" or a "control" does when the visitor skips, pauses, leaves, comes back, is a child, uses a screen reader.
- **Three kinds of hole:**
  1. visitor state: 25 `P.*` keys + 2 stores, the Lab's Forget clears 10 [V];
  2. behaviours that cross domains upward (Wall reading Routes, Find reading Games, WallTime yielding to Geo): no registry named;
  3. index rows whose `data` key is not the code's key (22 found): F0b's "a `data` key the records lack fails" will hit them outside M2 (L2d fixes M2's 84 rows only).
- **Guide (M5) is the most under-named block:** 89 `D.guide.*` keys sit under about 12 rows that say `data=D.guide`; 30 of its 55 rows are index-only, implied or missing; 1.25 weeks.

---

## 1 · Tables per Lab module

### 1.1 Wall (world/wall*, markers, labels, places, zones, on-tap*, pointing, standing-spots, wall-strip, caption-anchors, under-river, bright-light, core/effects) → Unity `Wall/` (M3), effects in `Services/`

| Feature | Evidence | Plan | Unity owner | Editor node | Status |
|---|---|---|---|---|---|
| Wall plane, scale px/cm, Verified flag gates every distance | world/places.js:6; long-wall.js:75 | M3 "plane + faces" | Wall | …tracking.the-wall-s-scale (key `D.wall.plane`; flag is `D.wall.scaleOk`) | covered |
| Tap picks a point or the smallest region; features answer first | world/world.js:293-303 | §1 "selection" | Wall | — | covered |
| Faces (the U), a marker / region / On tap at a corner | Lab wall is flat (long-wall.js) | M3; L3 "one decision print each" | Wall | — | not-in-Lab |
| AR session states (7) | only the out-of-view hint: world/camera.js:33 | M3; L3 "prints of the 7 AR session states" | Wall | …main-ar-screen.hint-when-the-wall-is-out-of-view | not-in-Lab |
| Flat wall without AR: Flat or Explore | screen/main.js:57; ontap-scenes.js:76 | M3 "flat wall without AR" | Wall / AppShell | — (`D.app.main.noAR` has no row) | plan-only |
| Visitor's place "You" + distance to a place | world/wall.js:26-31 | — | Wall | — | implied |
| Pan/zoom range hooks (hunt, Real length, show's good spot) | world/wall.js:18-22 | — | Wall | — | missing |
| Point looks (5), region looks (9), look cascade shape › place › level › wall | core/effects.js:190-215; world.js:24-31 | M2 "media records + looks" | Wall | global.markers.marker-looks; …the-wall-s-default-picks | covered |
| Marker effects: pin ring, Locate's found ring | world/markers.js:11-17 | — | Wall | global.markers.the-wall-s-default-picks | index-only |
| Categories, hierarchy levels (layers, priority, delay) | world/places.js:21-30,85-91 | L3 "Its categories → 2.1" | Wall | global.categories; global.hierarchy-levels | covered |
| Condition scale → ring + badge | world/places.js:41-55 | M3 "condition badge" | Wall | global.markers.condition | covered |
| Label displacement (algorithm, who gives way, leader lines) | world/labels.js:1-13 | — | Wall | global…displacement (Unity-only; key `displacement_settings` ≠ `D.wall.displacement`) | index-only |
| Wall labels keep off open controls (time control, city bar, loupe) | world/wall-hosts.js:212-216 | — | Wall ← WallTime, Geo, Find | — | missing |
| Numbers on the places; topic rank ×1.3 / ×0.8 | world/place-numbers.js:1-19 | M3 "numbers, topic rank" | Wall | global.labels-and-tags.numbers…; …markers-by-the-visit-s-interest | covered |
| Region roles (river, roofline, tile, window) read by quake, river, flip card, day glows | world/places.js:77-83,177-192 | L3 "passive rows for place vocabularies" | Wall | — (`REGION_ROLES` lists only window) | plan-only |
| Sections auto-cut; finds; section names and sounds | world/zones.js:15-90; zone-plan.js:10-27 | M3 "sections" | Wall | places.a-zone.* (`D.wall.sectionsN` no key) | covered |
| On tap: focus + tag + buttons + card; ≤ 5 buttons; media slot / chooser | world/on-tap.js:1-53 | M3 "On tap composer" | Wall | app.screens.on-tap.* | covered |
| On tap composer: 12 part registries, needs + fallback, cascade place › level › app | world/on-tap-compose.js:22-34 | M3 | Wall | app.screens.on-tap.compose.* (12 rows) | covered |
| **12 recipes** in code; plan and L2b say 9 | world/on-tap-compose.js:6,97-110 [V] | `_6.0:146`, `:273` "9 recipes" | Wall | app.screens.on-tap.recipe | covered |
| Spot solver (free wall within Line at most; no spot → docked card) | world/on-tap.js:13-17,172 | L0 | Wall | …on-tap.line-at-most | covered |
| Float grows with closer zoom (TAP_SCALE 1.25) | world/on-tap.js:45 | — | Wall | — | missing |
| Summary card for a search pick off screen | world/on-tap.js:22-25,295 | — | Wall ← Find | …on-tap.found | index-only |
| Effects: 10 cues, 19 kinds, forms full → calm → reduced → still | core/effects.js:1-60 | M2 "effects (kinds + cues registered)" | Services | library.media-looks.looks-by-kind | covered |
| Cost classes 0/1/2/4, wall budget 25 points, a scene counts alone | core/effects.js:27,334-345 | — | Services / Wall | …on-the-wall.budget | index-only |
| Policy: 1 showcase, ≤ 3 loops (Lab fixed; plan 1/3/5 by tier) | core/effects.js:295 | M3 "loop cap 1/3/5" | Services | app.policy.what-plays-at-once | covered |
| Frame guard 33 ms / 2 s / 10 s | core/effects.js:301-312 | M3 | Services | …motion.frame-guard | covered |
| During a tour the rest of the wall Dimmed / As is; loops outside pause | world/wall-life.js:14-17 | — | Wall ← Guide | guide.the-tour.during-a-tour-the-rest-of-the-wall | index-only |
| Wall Life uses keep off the told place's box and name | world/wall-life.js:16,105-115 | — | Wall ← Guide | — | missing |
| Wall Life: 6 templates, 17 looks, a step fires one run (TTL 8 s) | world/wall-life.js:1-98 | M3 "Wall Life (LifeTemplateRegistry)" | Wall | …on-the-wall.its-media-here; a-poi.on-the-wall.each-use | covered |
| Use intensity Soft / Normal / Strong | core/effects.js:29 | — | Wall | a-poi.on-the-wall.each-use (help) | index-only |
| File hosts: living panel, flow, depth layers, HRTF sound on a region, sprite sheet, mask reveal | world/wall-hosts.js:1-22,98-190 | M6 "grid-reveal + wipe" only | Wall | — | implied |
| Media ladder file › code twin › still, never silent | world/wall-hosts.js:2-4; core/media.js:505-523 | — (kit `MediaLadderRule`) | Services | a-poi.on-the-wall.plays-make-media-for-this-use | index-only |
| Edge pointers ≤ 2 (the tour's bead counts), rank, slide apart | world/pointing.js:1-32 | M3 "edge pointers (≤ 2)" | Wall | …main-ar-screen.pointing | covered |
| Pointer target = the route's next stop; filter hides pointers | world/pointing.js:13-20 | — | Wall ← Routes, Find | — | implied |
| Safe standing spots; "Stand by …" pill; SS_RULES | world/standing-spots.js:1-26 | M3; L3 | Wall | …standing.safe-standing-spots (SS_RULES no row) | covered |
| A step back (nearer than 1 m) | world/standing-spots.js:9-12 | — | Wall | …standing.too-close | index-only |
| The strip / mini-map as one element | world/wall-strip.js:1-18 | M3 "the strip" | Wall | …where-am-i-the-wall-strip | covered |
| Caption anchors; under the river | world/caption-anchors.js; under-river.js | M3 | Wall | …on-the-wall.caption-anchors; …under-the-river-fun | covered |
| Bright light Auto / Off + threshold | world/bright-light.js:13-18 | M2.0 "the sun state" | Services | …looks.bright-light | covered |
| Visitor switches: Names, Arrows, Life on the tiles, mini-map Auto/Always/Off | phone/settings.js:78-81 | — | AppShell / Wall | settings-shows (view; `P.prefs.*` no key) | implied |
| Quiet hours | no Lab code found [S] | M3 "quiet hours" | Wall | …identity-and-theme.quieter-overrides | not-in-Lab |
| Readiness report | only languages' "Ready for visitors": services/language.js:59 | M3 | PoiEditor | tools.readiness-and-publishing.the-readiness-report | not-in-Lab |

### 1.2 Time (world/time-*) → `WallTime/` (M1, M4)

| Feature | Evidence | Plan | Unity owner | Editor node | Status |
|---|---|---|---|---|---|
| Axes Years + Day, stops, one clock (`setTime` the only writer) | world/time-plan.js:1-17,158-167 | M1 "TimeState + control" | WallTime | …the-wall-s-time.the-axes / the-stops | covered |
| Visible stops by audience / depth (imp_max fun 1, quick 2) | world/time-plan.js:43,135 | — | WallTime | the-stops (Importance) | index-only |
| Automatic stop proposals: Accept / Hide | world/time-plan.js:249 | — | WallTime | the-axes (help) | index-only |
| The sweep between stops (glide 0.6-2 s, places on their own beat) | world/time-control.js:8-9; time-plan.js:185 | — | WallTime | — | missing |
| Highlights: event band, zoom ruler, 09:40 stops, breadcrumb | world/time-control.js:10-13,141-196 | M4 "the 1755 zoom" | WallTime | …highlights | covered |
| ⌂ As painted; Done or 25 s untouched closes and goes home (TC_RULES) | world/time-control.js:14-22 | L4 "rows for TC_RULES" | WallTime | — | plan-only |
| Home after a pause; one control on screen (the city bar takes its place) | world/time-control.js:224,277; map-layers.js:49-50 | — | WallTime ← Geo | …the-wall-s-time.rules | index-only |
| Markers through time: Hide / Ghost / Always, told place never hidden | world/time-wall.js:1-21 | M3 "Through time" | WallTime | global.markers.through-time | covered |
| Guide says "the city grows" / the first lost place, once | world/time-wall.js:11 | — | WallTime → Guide | — | missing |
| Cue Time and date; When on blocks, story rows, media | world/time-wall.js:12-15 | — | WallTime | a-poi.on-the-wall.its-cue-time-and-date; …a-block-s…when | index-only |
| Card time chip "In 1758 ×" | world/time-card.js:3-5,24 | M1 "card time chip" | WallTime / Card | — | covered |
| Card condition line "In 1758: in ruins" (ruins 10 years) | world/time-card.js:17-22 | — | WallTime / Card | — | missing |
| Timeline lit at the wall's year + "See it on the wall"; life line | world/time-card.js:6-10 | — | Card | card.blocks.quick-facts-its-life-line | index-only |
| Visitor's time panel (real minutes; Expert slider, Fun less / more) | world/time-panel.js:1-32 | M10 "visit time" | Routes | exp.shared-rules.routes.the-visitor-s-time | covered |
| Day dial, day looks, night floor, window glows | world/time-day.js:2-104 | M4 "day looks + day dial, night floor" | WallTime | …the-day; library…time-of-day-looks | covered |
| Fun lever, "Wake the city", the guide's yawn | world/time-day.js:31,59-65 | — | WallTime | — | missing |
| Lit like now; 1 November offer (Expert, solemn) | world/time-day.js:107-157; time-plan.js:390 | M4 "date offers" | WallTime | …the-day-date-offers (later) | covered |
| Sun to the minute (Lisbon coordinates + DST in code) | world/time-plan.js:372; time-day.js:111 | M4 "Sun (reads geo.json's site)" | WallTime | …the-wall-s-time.sun (later) | covered |
| Expert's hour by its bell | world/time-journey.js:15-17 | — | WallTime | the-day (Its bell) | index-only |
| Time loupe, What changed, Time detective stamp | world/time-loupe.js:1-23 | M4 | WallTime | …the-time-loupe | covered |
| Loupe edge arrow, Expert's change list, glass kept inside a scene | world/time-loupe.js:18-27 | — | WallTime | — | missing |
| Acts c. 1700 → quake → 1758 → today; quick acts | world/time-plan.js:24-37,262-305 | M4 "quick acts as wall data" | WallTime / Stories | …the-scene-s-acts; …quick-acts (later) | covered |
| The placed model rises / sinks crossing 1755 | world/time-journey.js:18-21,66 | — | WallTime ↔ Card | — | missing |
| Year's sounds, the day's beds | world/time-day.js:184-197 | M4 "time sounds" | WallTime | …the-year-s-sounds; …the-day-s-beds | covered |

### 1.3 Geo (world/geo-*, map-layers, city-screen) → `Geo/` (M9)

| Feature | Evidence | Plan | Unity owner | Editor node | Status |
|---|---|---|---|---|---|
| The fit (3 stages), site + facing verified, control points, picker + snap | world/geo-plan.js:51,163,209; geo-pick.js:3-7 | M9 "Georeference + Editor picker, snap" | Geo | …tracking.the-fit / the-site… / the-control-points | covered |
| Wikidata + point proposers, Accept / Refuse | world/geo-pick.js:10-12; geo-plan.js:300,313 | M9 | Geo | …tracking.proposals | covered |
| Warp stiffness, terrain profile, shore axis | world/geo-plan.js:55,71,73 | — | Geo | — (`D.wall.geo.warp/terrain/shore`) | missing |
| The bake (streets, shore, spots into media; re-bake in one Undo; Google refused) | world/geo-plan.js:44,228,244 | M9 "static textures" | Geo | parent help only | implied |
| Build check `geoProblems` (no site, Google source, credits) | world/geo-plan.js:254 | — | Geo | — | missing |
| A place's Today (pick on map / wall / proposal; Standing · In part · Gone) | world/geo-wall.js:15-17 | M9 "the card's today" | Geo | a-poi.identity.today | covered |
| Today's city on the wall: layers, look rule, pins by state | world/map-layers.js:1-87,161-176 | M9 "layers, pins on the condition scale" | Geo | library…map-layer-looks; …the-pins-and-the-legend | covered |
| "Show me today!" chip at the Today stop; leaving Today fades the layers | world/map-layers.js:62-69 | — | Geo ↔ WallTime | — | implied |
| A spot past the painting held at the edge (never a false spot) | world/map-layers.js:178-192 | — | Geo | — | implied |
| Text L: streets listed in words | world/map-layers.js:23-33,88 | — | Geo | — | implied |
| City in 3D rise | world/geo-rise.js:1-7,45-52 | M9 "3D rise (own LiDAR mesh)" | Geo | map-layer-looks | covered |
| Rise tick sound made in code (not a cue); Expert heights on tap | world/geo-rise.js:22,35-43,54-75 | — | Geo | — | missing |
| 1650 plan draped (Expert) | world/geo-oldmap.js:1-16 | M9 | Geo | …today-s-city.1650-plan | covered |
| Today's city screen (static map, numbered pins, You arrow, route stops) | world/city-screen.js:1-10,61-103 | M9 "map component" | Geo | …today-s-city.today-s-city | covered |
| Pin summary, Show me on the wall (the wall flies), filters carried to the map | world/city-screen.js:83-111 | — | Geo ↔ Wall, Find | — | implied |
| Expert street names + scale bar; Fun treasure map + trail (CS_RULES) | world/city-screen.js:12-58 | — | Geo | …the-city-bar-s-profiles | index-only |
| **You are here = the museum's site, never the phone's location** | world/geo-way.js:2 [V] | `_6.0:152` "You are here (the location ask + its denied path)" | Geo | …you-are-here-the-way-to-the-places | covered |
| Direction badge (bearing − facing, walk minutes, transit) | world/geo-way.js:69-88 | M9 "direction" | Geo | same (passive) | covered |
| Hold a place 1.5 s to focus it | world/geo-way.js:70-76 | — | Geo | — | missing |
| Ring "All of Lisbon around you" | world/geo-way.js:92-106 | — | Geo | …all-of-lisbon-around-you | index-only |
| Go see it sheet, maps hand-off, Street View link, Save for later | world/geo-way.js:109-130 | M9 | Geo | …what-next.go-see-it; …maps-app | covered |
| Expert opening-hours line (from Practical Info) | world/geo-way.js:122 | — | Geo ↔ Card | — | missing |
| Route's end offers Go see it / today's city; a tour step's today form | world/geo-way.js:175-178,193-195 | — | Geo ↔ Routes, Guide | — | missing |
| Ask `show_today` (+ offline EN/PT regex) | world/geo-way.js:180-191 | M9 | Geo → Guide | guide.ask-the-mascot.its-tools | covered |

### 1.4 Find (world/find*, wall-loupe, loupe-plan) → `Find/` (M10)

| Feature | Evidence | Plan | Unity owner | Editor node | Status |
|---|---|---|---|---|---|
| One search field, rows as you type, finder rules (accents, typo, synonyms) | world/find.js:1-150; find-plan.js:1-22 | M10 "Find: search" | Find | global…search-box; …declarations | covered |
| Filters: chips, lasting pill, Explore sheet (category, interest, 1755 fate, today) | world/find.js:20-96,249-268 | M10 "filters" | Find | …filters-button | covered |
| Recent (Expert), Near you, Highlights | world/find.js:15-17,123-127 | — | Find | search-box (help; `P.findRecent` no key) | index-only |
| A running game hides its answers; a hint row climbs the ladder | world/find.js:21-22,135,186 | — | Find ← Games | exp.shared-rules.games.search-during-a-game | index-only |
| Combobox keys + live region ("4 places. 1 already in the list.") | world/find.js:9-14,152-214 | — | Find | — | missing |
| Voice in the field | world/find.js:228-247 | M10 "voice search (on M5's speech input)" | Find | …voice-indicator (later) | covered |
| Era filter | world/find.js:64-65 | M10 | Find | …era-filter (later) | covered |
| A hunt detail found outside a game opens its own docked card | world/find.js:190 | — | Find ↔ Wall | — | implied |
| Wall loupe (drag, zoom steps, clusters, picks) | world/wall-loupe.js:1-104 | M10 "wall loupe" | Find | …declarations | covered |
| Loupe forms (Expert ticks, Fun round glass, text L 200 pt) | world/wall-loupe.js:13-15 | — | Find | declarations (help) | index-only |
| Loupe for a screen reader: one slider by section | world/wall-loupe.js:20-22,79-83 | — | Find | — | missing |
| Mini-map size, projection, bounds | not in these files | M10 "mini-map" | Find | …minimap-size-projection-bounds (later) | not-in-Lab |

### 1.5 Routes and suggestions (world/route-*, suggest*, wall-route, wall-welcome, visit-time) → `Routes/` (M10)

| Feature | Evidence | Plan | Unity owner | Editor node | Status |
|---|---|---|---|---|---|
| Route record; tour of the wall built, never stored; visit-time fill | world/route-plan.js:1-78 | M10 "planner, state, runner, visit time" | Routes | exp.routes.* | covered |
| Flexible planner (Held-Karp ≤ 12, replans at clear moments), ROUTE_FLEX | world/route-plan.js:80-193 | M10; L10 | Routes | exp.shared-rules.route-flexibility | covered |
| Measured walking pace; "past your time" said once | world/route-plan.js:76-78,214-217 | — | Routes | route-flexibility; …the-visitor-s-time | index-only |
| The link between stops: balloon glides or docks, mascot walks, "→ 2 m" | world/wall-route.js:15-20,221-250 | — | Routes ↔ Guide | exp.routes.the-route-s-words… | index-only |
| Stops list in the Mini + jump; "From the beginning" | world/wall-route.js:21-22,274-300,370-375 | — | Routes | — | missing |
| At each stop by depth: Go on · Ask · Choices | world/route-choices.js:1-23,44-100 | — | Routes | exp.shared-rules.routes | index-only |
| Skip → Seen it / Later; Later offered again; End here → What next? | world/route-choices.js:9-12,26-40 | — | Routes | — | missing |
| Resume: detour holds, 8 s offer, Stopped at 2 min, Continue (stop n of m) | world/route-resume.js:1-16,33-92 | — | Routes | guide.the-tour.ways-in (Continue only) | implied |
| Saved route place across visits (`tilestories.routePlace.<id>`, 7 days) | world/route-resume.js:12-27 [V key] | M5 "saved place" (the tour's) | Routes | — | implied |
| Route stack ≤ 3, Butterfly prompt | world/route-stack.js:1-30 | M10 "stack" | Routes | — | covered |
| You lead (in order / open): a stop wakes when held 1.2 s | world/route-lead.js:1-15,45-63 | — | Routes | exp.routes.who-leads | index-only |
| Story route: stops = beats' links; "Walk there · Start here on the picture" | world/story-route.js:1-10; route-lead.js:16-21 | — | Routes ↔ Stories | exp.routes.a-story-route | index-only |
| Crowd: Another first · On the picture · Wait | world/route-crowd.js:1-53 | M10 "crowd" | Routes | exp.shared-rules.routes | covered |
| Route line (foot / path / off), beads, bead tap = jump | world/route-way.js:1-60 | M10 "line (Splines)" | Routes | exp.shared-rules.routes | covered |
| Interest routes; Hide · Make it mine; Topics + Icon | world/route-themes.js:1-63 | M10 "interest routes" | Routes | exp.routes.the-interest-routes | covered |
| Route event log (started / stop / skipped / completed / abandoned) | world/wall-route.js:261-262 | M10 "route stamps emitted" | Routes | — | implied |
| My list = route "mine", sheet, Go | world/route-mine.js:1-112 | M10 "My list" | Routes | exp.routes.your-own-route | covered |
| My list reorder, "Let the guide order it" | world/route-mine.js:17-20,61-128 | — | Routes | — (`P.myRoute`) | missing |
| Take me there (`take`), Make it mine, Make it a route (Editor) | world/route-mine.js:21-23,129-159 | — | Routes | on-tap.buttons; your-own-route | index-only |
| Welcome: the wake, doors (tour, topic routes, Play, Watch, Just look) | world/wall-welcome.js:7-120 | M10 "welcome" | Routes | …the-wall-s-welcome | covered |
| Ambient offer (place held 12 s) | world/route-ambient.js:1-47 | M10 "ambient offer" | Routes | exp.shared-rules.routes | covered |
| Depth drives places shown (+1 prepared level, quieter) and "More about this place" | world/visit-time.js:1-38 | M10; M12 "importance row" | Services / Card | app.profiles.depth.* | covered |
| Written routes from scratch; a stop's own lines + page | not in Lab code | M10; L10 | Routes | exp.routes.written-routes… (later) | not-in-Lab |
| Suggestion graph + ranker (facets, noisy-or, MMR, thresholds) | world/suggest-graph.js:1-25; suggest-plan.js:1-55 | M10 "suggestions (For you, graph)" | Routes | exp.shared-rules.suggestions | covered |
| Linked places accordion; a block's Facts | world/suggest.js:68-124 | — | Routes | a-poi.identity.linked-places; …facts (key `D.wall.facts`) | index-only |
| Look suggestion answers: Take me there · Keep it · Not now · Not this kind | world/suggest-moments.js:8-9,66-95 | — | Routes | azu-s-offers (pace only) | implied |
| Stop's end: "Add X? · about N min", another stop first | world/suggest-moments.js:5-7,53-65 | — | Routes | — | missing |
| **Offer pace** (Rarely 8 / Sometimes 4 / Off; ask > ambient > look; a show once a visit) | world/suggest-plan.js:53-60 | — | Routes (used by Guide, Stories) | guide.the-mascot-speaks-up.azu-s-offers | index-only |
| Visit memory (weights, halved every 10 min, never saved) | world/suggest-plan.js:15-25 | — | Routes | the-guide-suggestions (key says `P.suggest`; pref is `P.prefs.suggest`) | index-only |

### 1.6 Stories and moments (world/story-*, moment-*, wall-show, show-watch, wall-acts, wall-scene, wall-moments, sound-walk) → `Stories/` (M6)

| Feature | Evidence | Plan | Unity owner | Editor node | Status |
|---|---|---|---|---|---|
| Story on the wall: beats lit, aim + edge arrow, caption, Next | world/story-show.js:2-9,130-142 | M6 "beats…, runner" | Stories | exp.stories.each-story | covered |
| Like a film (reel): 9:16, segments, Calm rules | world/story-show.js:9-12,136-180 | M6 "reels" | Stories | exp.shared-rules.stories | covered |
| Kind label + How sure + How we know | world/story-plan.js:3-4,23 | L6 | Stories | exp.stories.each-story | covered |
| Disputed beat "people say"; cameo quote sourced or "as he might have said" | world/story-plan.js:8,26 | — | Stories | exp.stories.the-beats | index-only |
| A beat's When moves the wall's clock; a beat's find (aim + hold); the one dilemma | world/story-show.js:113-129,185-200 | — | Stories ↔ WallTime | the-beats rows | index-only |
| Ends (question, verdict, tells it back, offer, callback…); never two asks in a row | world/story-show.js:201-228 | M6 "endings" | Stories | exp.stories.the-end | covered |
| Look up: "Another story here · Back to the wall" | world/story-show.js:229-239 | — | Stories | — | implied |
| Tile comic panel; Close your eyes | world/story-show.js:82-112 | M6 | Stories | …a-panel-s-caption (later) | covered |
| Stories by reference (acts, moment, album set read as stories) | world/story-plan.js:10-12,221-231 | — | Stories | — | implied |
| Ready / problems check; Reached from | world/story-plan.js:345-362 | — | Stories | — | implied |
| Expert finale "Tell me the story" after the quake's acts | world/story-show.js:16,281-282 | — | Stories ↔ WallTime | — | missing |
| Shelf (Explore › Stories), card's Stories section, Heard ✓ | world/story-shelf.js:5-63 | M6 "shelf"; M12 "Stories here" | Stories | …explore-menu.stories; …its-stories-section | covered |
| Story memory across visits only with Remember + Suggestions | world/story-shelf.js:2-4,22-31 | — | Stories | — (`P.stories`) | implied |
| Weave: tease → payoff, ≤ 2 teasers, callback | world/story-weave.js:1-12 | M6 "weave" | Stories | exp.shared-rules.stories | covered |
| A heard story's question joins the rally bank | world/story-shelf.js:12,84; wall-questions.js:108 | — | Stories → Games | — | missing |
| Show "The wall comes alive": parts at seconds, length per depth | world/moment-plan.js:8-36 | M6 "Moments: shows" | Stories | exp.moments.a-show | covered |
| Show forms (Calm stills, Azu conducts), offered as every tour's finale | world/wall-show.js:7-13 | — | Stories ↔ Guide | exp.moments.a-show | index-only |
| Two ways to watch (film / on the wall), asked once | world/show-watch.js:2-5 | — | Stories | …a-show.how-to-watch | index-only |
| Good-spot meter (step back / side, Start here); the show spot ends the tour | world/show-watch.js:11-19,66-92 | — | Stories ↔ Wall | …the-good-spot…; …a-spot-to-watch-the-show | index-only |
| Dusk: windows glow one by one + warm grade | world/wall-show.js:14-15; moment-plan.js:72-77 | — | Stories | — | implied |
| Quake scene: offered never forced (Show me / Just tell me), Skip, rebuilding always follows | world/wall-scene.js:1-120 [key `D.wall.scenes` V] | M6 "acts on Timeline"; L4 | Stories | …on-the-wall.a-scene (key `D.wall.onWall`) | covered |
| Scene settings: scope wall / region (low tier + Quick → region), length per depth, haptics under RM | world/wall-scene.js:331-358 | — | Stories | a-scene (help) | index-only |
| **Sensitive content: notice, minimum age (Fun 7, else 12 in code), Solemn mood, < 3 flashes/s** | world/wall-scene.js:38; wall-moments.js:13-14 | — | Stories | m3:solemn (the point only) | implied |
| Acts: grid reveal, today photo crossfade + credit | world/wall-acts.js:1-80 | M6 "grid-reveal + wipe shaders" | Stories | …the-scene-s-acts | covered |
| Journeys; A day in 1700; the morning of 1 November | world/time-journey.js:3-23 | M6 | Stories | exp.moments.* | covered |
| A moment on a date | not in Lab code [S] | M6; L6 | Stories | exp.moments.how-one-starts-a-date (later) | not-in-Lab |
| Sound walk: section beds crossfade by where the visitor stands | world/sound-walk.js:2-59 | M6 "sound walk" | Stories | a-section.its-sound | covered |
| Sound walk ducking / silence (under the voice, Calm, mute, a scene) | world/sound-walk.js:5-7,55 | — | Stories ↔ Services | …the-audio-mix | index-only |
| Job cards for sounds not yet made | world/sound-walk.js:90-98 | — | Services (authoring) | library.authoring.jobs | index-only |

### 1.7 Games (world/wall-hunt, wall-puzzle, wall-quest, wall-rally, wall-sort, wall-questions, game-*, time-games, screen/challenge, guide/game-ask) → `Games/` (M7)

| Feature | Evidence | Plan | Unity owner | Editor node | Status |
|---|---|---|---|---|---|
| One games list (hunt, puzzle, quest, rally, sort, guess, pairs), Shown by audience | world/wall-hunt.js:22,170-196 | M7 | Games | exp.games.games | covered |
| Hunt: ring hold 1.2 s or tap, any order, found line + stamp | world/wall-hunt.js:4-12,76 | M7 "hunt" | Games | exp.shared-rules.games | covered |
| Hunt hint ladder at 2× pace (the guide's ladder) | world/wall-hunt.js:13-15 | — | Games ↔ Guide | guide…asking-the-visitor.each-rung | index-only |
| Hunt pauses for Ask / Solemn / a screen over the wall; still form | world/wall-hunt.js:16-19 | — | Games | — | implied |
| Puzzle, quest (lost tiles), rally + scoring, sort, Guess the year, Which came first | world/wall-puzzle.js; wall-quest.js; wall-rally.js; wall-sort.js; time-games.js | M7 | Games | exp.games.games; …each-game-kind-s-rules | covered |
| "Lost things" drafts the quest's clues from the hunt's finds | world/game-plan.js:9-10 | — | Games | — | implied |
| One question bank (Fun/Expert × EN/PT, Where today, Year) | world/wall-questions.js:4-9 | M7 "one WallQuestion bank" | Games | places.the-wall.questions.* | covered |
| Games along a route (rally ≤ 2/3/5, sort one card a stop) | world/wall-rally.js:12-13,177-189 | M10 "games along a route" | Games ↔ Routes | exp.games.games | covered |
| Family roles (Seeker / Reader), Pass the phone, team stars | world/game-family.js:6-58 | M7 "family roles"; M8 "Pass the phone" | Games | exp.shared-rules.games | covered |
| Reader's psst (whisper): the find's grown-up line | world/game-family.js:9-10,46-50 | — | Games ↔ Guide voice | places.a-zone.a-find | index-only |
| Medals (facet + value + count) | world/game-plan.js:109-121 | M7 "medal facts emitted" | Games → Album | exp.games.medals | covered |
| Month's challenge + desk code (no server) | screen/challenge.js:1-36 | M7 | Games | exp.games.the-month-s-challenge | covered |
| Expert's quest, written hunts, a game's page + icon | TODO only: world/wall-quest.js:12-13 | M7; L7 | Games | exp.games.* (later) | not-in-Lab |
| **Asking during a game:** pause chip, back by itself 2-8 s, hint ladder (where to look → one answer out → tell me), detection Loose / Normal / Strict | guide/game-ask.js:5-21,63-70,327-336 | — | Guide ↔ Games | guide.games-on-the-tour.asking-during-a-game (key `D.guidance.kinds`; code `D.guide.ga*` [V]) | index-only |
| Games on the tour: quiz steps, coach, beats (promise, finale, Don't say it!, Find it, breather) | guidance/catalog.js:59-64,585-650 | M7 "games on the tour" | Guide (`TourBeatRegistry`) | guide.games-on-the-tour.* | covered |

### 1.8 Guide (guide/*, mascot/*, guidance/*, agent/*, services/voice*, world/world-tour, tour-*, guide-button, camera-ask) → `Guide/` (M5)

| Feature | Evidence | Plan | Unity owner | Editor node | Status |
|---|---|---|---|---|---|
| Written tour per point; step text by audience + depth tags | guide/tour.js:13-24 | M5 "tour (stage, balloon, dock, panel…)" | Guide | …guide-script.the-steps | covered |
| Kind Request (tap / drag / turn on a block, waits for a real touch) + insistence ladder | mascot/attention.js:3-37 | — | Guide | …a-step-s-kind; …asking-the-visitor.* | index-only |
| Step mood, gesture at word N, On the wall at a word | mascot/face.js; expression.js:4-7; tour.js:18-21 | M5 "gestures, face + mouth" | Guide | …a-step-s-gesture; …a-step-s-where-and-on-the-wall | covered |
| Step Go to a time; step world use | world/step-onwall.js:1-12,82-121 | — | Guide ↔ WallTime, Wall | …a-step-s-go-to-a-time | index-only |
| Introduction step (first tour / every / off), mascot name | guide/person.js:2,24; mascot-profile.js | — | Guide | …introduction-walks-to-the-wall-try (`P.introSeen`) | index-only |
| Pause / resume from its word; scroll pauses or not | guide/person.js:2,9-15,55 | — | Guide | the-tour.guide-panel (`data=D.guide`) | implied |
| Stop: Undo toast or Ask first; resume point | guide/controls.js:1-12,51 | §2 "Continue step 5 of 13" | Guide | the-tour.ways-in | covered |
| Previous says the sentence again; −10 s / +10 s | guide/controls.js:1,68,80 | — | Guide | — | missing |
| Dock heights Compact / Mini / Peek / Full; four looks; panel or captions bar | guide/dock.js:1-27,273-286 | M5 "dock, panel"; L5 | Guide | the-tour.guide-panel | covered |
| Mini controls, teleprompter words, voice bars, speed chip, earcons, bubbles | guide/dock.js:4-6,234,285-289 | — | Guide | guide-panel (`data=D.guide`) | index-only |
| Talk button: tap / hold, 6 states, interrupts the tour | guide/dock.js:19,236-250 | M5 "speech input (Ask by voice)" | Guide | guide-panel | covered |
| Words during a tour: balloon / teleprompter strip / bubble / off; highlighter (4) | guide/teleprompter.js:1-23; highlight.js:1-17 | M5 "balloon, read-along" | Guide | …where-the-words-show; …highlight-what-is-read | covered |
| Captions-only fallback after 1.5 s with a "no voice" notice | guide/readalong.js:3-6 | — | Guide | …a-line-with-no-recording | index-only |
| Focus (left bar / dim / ring), picture zoom, mascot points, **demo hand** operates blocks | guide/focus.js:1-16; demo-hand.js:1-31 | — | Guide ↔ Card | the-tour.focus-the-spotlight-the-demo-hand… | index-only |
| Natural scroll; the told block placed above the panel | guide/tour-scroll.js:1-17; person.js:28-35 | — | Guide ↔ Card | the-tour.the-tour-s-movement | index-only |
| Tour from the card: per-kind rules (26), caps, hook, intro sets, checks, Make it mine | guide/autotour.js:1-190,375,443 | §2 "Guide (tour from the card)" | Guide | the-tour.tour-from-the-card | covered |
| "Make it more fluid with AI" (stored lines) | guide/autotour.js:462-477 | — | Guide (author tool) | tour-from-the-card ("With AI") | index-only |
| Tell me more; start deep for no one / tour lovers / everyone | guide/tell-more.js:1-9,96 | M5 | Guide | the-tour.tell-me-more | covered |
| Tell me more pace learning (3 in a row goes deep, 3 skips lighter) | guide/tell-more.js:6-8,15 | — | Guide | — | implied |
| Saved place: Continue (step n of m), recap | guide/saved-place.js:1-14 | M5 "saved place" | Guide | the-tour.ways-in | covered |
| Saved place forget after 1/7/30 days; a changed tour restarts and says so | guide/saved-place.js:5-8,16-17 | — | Guide | — (`svForget`) | implied |
| Tour end: showcase scroll, the "After the tour" line, What next? pill | guide/tour-end.js:1-34,304-307 | M5 "the tour end's own questions" | Guide / Album | the-tour.the-tour-s-end | covered |
| Tour in the world: stage ladder (7), balloon sizes, a tap goes up one size | world/tour-stage.js:1-29; world-tour.js:7-9 | M5 "stage, balloon" | Guide | the-tour.in-the-world | covered |
| Leash + spring; look-away (5 states); Away: bead docked as an edge pointer | world/balloon-leash.js; look-away.js:1-12 | M5 "leash, look-away" | Guide | app.policy.comfort | covered |
| Lowered → rest view or Pause; longest phone-up tip (45 s) | world/world-tour.js:16-17,271 | — | Guide | app.policy.comfort | index-only |
| Tour plays on the wall photo without a camera | world/world-tour.js:27-28,71 | — | Guide ↔ Wall | — | implied |
| **In-tour asks** (interests, quiz, together, captions): 1 per 4 min, ≤ 3 a visit, never near Solemn | world/tour-asks.js:1-40,80 | — | Guide | onboarding *-where-to-ask; …ask-when-the-sound-is-off | index-only |
| ✦ button + menu (Continue, Ask, view, settings, try…) | world/guide-button.js:1,54-86 | M5 "✦ menu grouped … item list" | Guide | the-tour.the-star-menu (later) | covered |
| During a tour the ✦ sits in the dock slot with a progress ring | world/guide-button.js:17-22,103-109 | — | Guide | — | implied |
| Mascot: 5 models, clips, size, liveliness, cameo props, gesture library (20), moods, mouth, idle, walk | mascot/*.js | M5 | Guide | guide.the-mascot.* | covered |
| Tap on the mascot: play, poke reactions (9), tickle, knock over; prop moments | mascot/play.js:30-80 | — | Guide | …tap-on-the-mascot-try | index-only |
| Gesture director (one at a time by rank, not while reading, budget, touch cancels) | mascot/director.js:1-23 | — | Guide | — | implied |
| Peek and sit on the told block's top edge (the plan's "peek" is the action-bar portrait) | mascot/peek.js:1-9; placement.js | M5 "peek" (other sense) | Guide ↔ Card | — | implied |
| Seasonal looks, portrait + Mascot peek, coach mark | not in Lab code [S] | M5; L5 | Guide | guide…seasonal-looks etc. (later) | not-in-Lab |
| Voice resolver: recorded › live › device / silent; answers live › recorded › device | services/voice.js:17-45 | §9 "Voices: Ryan · Duarte only" | Guide / Services | …voice-and-guide.the-voice | covered |
| **Live voice (Azure / ElevenLabs) for unrecorded lines and Ask's answers; cache of 4** | services/voice-live.js:1-66 | — | Services | …elevenlabs-model (DEV) | index-only |
| Visitor picks a voice set (only complete ones), speed, spoken answers | services/voice.js:8-26; voice-coverage.js:46-56 | — | Guide | …the-voice; …speeds-speed | index-only |
| Mute (the dock's sound button) | services/voice.js:150 | — | Guide | — (`P.guide.mute`) | missing |
| **Music bed** (tracks, own file, 75 %, ducks to 30 under the voice, visitor's pick) | guide/tour.js:56-110 | — (no "music" in `_6.0` [V]) | Guide / Services | …voice-and-guide.music; guide.media (M14, later) | index-only |
| Guidance service: visit clock, visit ends after 30 min away, memory | guidance/service.js:1-29 | M5 "guidance, speaks up" | Guide (clock: Services) | …speaks-up.overall | covered |
| Scheduler gates (one at a time, never over a sentence, phone moving, card's first 1.5 s) | guidance/scheduler.js:4-29 | — | Guide | — | implied |
| Limits, learning (×2 after 3 ignored), stage score | guidance/scheduler.js:10-18 | M5 | Guide | …speaks-up.talkativeness | covered |
| Catalog: 3 kinds, 10 groups, 33 items; per-point items; seasonal lines; Solemn day | guidance/catalog.js:40-66,203-220 | M5; L2c "guidance buttons as registry picks" | Guide | …the-groups-and-their-items | covered |
| Card cues (6) + cue room 5 s; How to use the card (5 steps) | guidance/catalog.js:23,43-46 | — | Guide ↔ Card | …speaks-up.overall | index-only |
| Tip bubble: tap acts, swipe dismisses, long press "Fewer like this?" | guidance/present.js:280-298 | — | Guide | — | implied |
| Tips levels All · Essentials · Off; **Tips stay until tapped (WCAG 2.2.1)** | guidance/catalog.js:27-32; service.js:27 | — | Guide | speaks-up.overall (`P.gdVisitor.prefs.stay` none) | missing |
| Screen-reader path for tips and beats (live region, tip in the dock) | guidance/present.js:352,578 | M2 "screen-reader labels" | Guide | — | implied |
| Things to try sheet; pull "How does this work?" | guidance/present.js:298,495,513 | §9 ✦ menu | Guide | the-tour.ways-in | covered |
| Ask: Off / Search / AI; offline reading | guide/ask.js:16-43 | M5 "offline reading" | Guide | …ask-the-mascot.the-engine | covered |
| Ask engine: providers, tier, limits 400 tokens / 3 steps / 12 s / 40 a session | agent/agent.js:2-25,147-150 | §9; M15 "Ask proxy" | Guide | the-engine (DEV) | covered |
| Ask: prompt by audience, general knowledge with a badge, cited sources, link cards, Suggest / Confirm chips | agent/agent.js:72-163; tools.js:16-20 | — | Guide | …knowledge; …what-the-visitor-sees | index-only |
| 11 tools with policy Auto / Suggest / Confirm / Off | agent/tools.js:8-62 | M5 "tools (AskToolRegistry)" | Guide | …its-tools | covered |
| ASK_RULES (list max 5, offline 3, minutes) | world/ask-plan.js:11 | L5 "the ASK_RULES row" | Guide | — | plan-only |
| Camera Ask: pins in view, chips, kids' treasure hunt, "Make me a route" | world/camera-ask.js:18-101 | M5 "camera Ask (off at the pilot)" | Guide | …ask-about-the-view (`D.wall.camCfg` no key) | covered |
| An open answer holds every unprompted offer | guide/ask.js:22-25 | — | Guide | — | implied |

### 1.9 Card, blocks, media, lenses (card/*, blocks/*, media/*, audiences/lenses, core/media, core/content) → `Card/` (M1, M12), media records in `Services/` (M2), authoring M14

| Feature | Evidence | Plan | Unity owner | Editor node | Status |
|---|---|---|---|---|---|
| Sheet stops, layouts (scroll / tabs / pages / accordion), sections, nav bar, pager, next up | card/sections.js; controls.js | §1 "sheet" | Card (Unity has it) | card.card.*; card.sections.*; card.card-controls.* | covered |
| 28 block kinds with shared per-kind settings | blocks/registry.js:28-83; card/blocks.js:21-118 | §2 `BlockRegistry` | Card (Unity has 27; Learn more missing) | card.blocks.each-block-kind | covered |
| Block-look variants Unity lacks (Status "as on the markers", Timeline rail, Dialogue script, Gallery "every picture" + filters, 360 sweeping, Sources footnotes, Related list, Collect row…) | card/blocks.js:69-118 | — | Card | each-block-kind | implied |
| **Page opening: the page zooms out of the tapped preview and back** (shared with the tour's hand) | card/page-open.js:1-63 | — | Card | — | missing |
| "In the world" stage per kind (balloon / wall / out / full) | blocks/registry.js:11-14 | — | Card → Guide | card.blocks.in-the-world | index-only |
| Block nesting (a quiz inside a Story, max 2) | blocks/registry.js:21-24; core/state.js:108 | — | Card | card.blocks.block-layouts | index-only |
| Swipe strips: next item's edge or whole items | card/controls.js:26 | — | Card | card.card.card-layout | index-only |
| Sections hidden on this card | card/controls.js:12 | — | Card | …sections-hidden… (key `D.poi.card`; code `D.poi.poiSec`) | index-only |
| Term page (a term's own small page) | card/terms.js:3,77 | M2 "Terms" | Card (Unity lacks) | …glossary-popup-term-page… | covered |
| Learn more block; Sources block; Knowledge Check's picks; Place in AR defaults; top bar + sticky | card/blocks.js:100-116,397-401 | M12 | Card | a-poi.card.* (later rows) | covered |
| Elements: text (8), media (4), data / structure | core/catalogues.js:3-11 | §1 "elements" | Card (Unity has it) | card.blocks.element-looks | covered |
| Animation element (Lottie / Rive / video+alpha / Unity) + imported motions | core/catalogues.js:8,28-29; core/state.js:49-52 | — | Card | …look-assets | index-only |
| Scroll Story element; Hold to Reveal; Tilt to Look | card/elements.js:23-33; interactions.js:2-7 | — | Card | …interactions | index-only |
| Swipe Deck, Choice Point: Editor previews only, no card element draws them | core/state.js:57,60 | — | Card | …interactions | index-only |
| Picture-turn transitions (cube, deck, flip, zoom); emphasis (shine, pulse, float) | core/state.js:43-48 | — | Card | …card-motions | index-only |
| Entrances, scroll + self motions, edge / line / light effects | core/state.js:35-71 | M2.0 "UiMotion presets" | Card (Unity has it) | card.motion-and-card-effects.* | covered |
| Viewers: picture viewer, gallery layouts, compare, 3D model, 360, video, audio, mini player | media/*.js; card/mini-player.js | §1 "viewers" | Card (Unity has it) | card.card-controls.picture-viewer-video-player | covered |
| 3D model standing on the wall with its rise look | media/model.js:6-12,241 | — | Card ↔ Wall | library…looks-by-kind | index-only |
| Audio policy: earbuds out, screen locked, resume | card/controls.js:3,27 | M2 "audio interruption" | Services | app.policy.sound (key `D.card.cardCfg`) | index-only |
| Card states: loading (5 looks), wall not found, empty, offline, coming soon | card/states.js:4-47 | §4.4 4f | Card (Unity lacks) | …loading-and-states | covered |
| Done feedback: on the button / toast / mascot | card/states.js:10,31 | — | Card | loading-and-states | index-only |
| Card sound cues on 5 events | phone/feedback.js:33,39 | M12 "the card's sound cue"; L2d | Card / Services | card.card.sound (no data key) | covered |
| Locate button (looks, label folds after 4 s) | card/locate.js:1-37 | — | Card (Unity has it) | …locate-button-sticky-action | covered |
| See it as (lenses): chips, other topics step aside | audiences/lenses.js:2,16-38 | M12 | Card (Unity lacks) | card.see-it-as.lenses | covered |
| **The tour plays core steps + the chosen lens's steps** | audiences/lenses.js:40; audiences.js:25-27 | — | Guide ← Card | — | missing |
| Audience × depth filter; "More about this place (n)" | audiences/audiences.js:28-38,93-95 | M12 "M2's ShownRule" | Services / Card | …a-block-s-importance | covered |
| Quiz answers + votes session-only (`ui.kq`, `ui.chosen`); `P.kqDone` cleared, never written | card/blocks.js (kqHtml); phone/settings.js:33 [V] | — | Card (Unity persists: `CardLocalState`) | card.test.saved-answers-forget (LAB) | implied |
| Continue reading (`P.storyRead`) | card/blocks.js:283-289 | — | Card | — | implied |
| Media records: 13 kinds, rights, credit, alt, review, tier, evidence | core/media.js:1-44,391 | M2 "media records + looks" | Services | library.all-media.each-record | covered |
| Reconstruction label + How we know; AI disclosure label | core/media.js:401-405 | M14 "5.6 labels" | Services | …the-label-rules (later) | covered |
| Publish gate (unapproved in a pack, no still, unknown rights…) | core/media.js:410-427 | M14 "0.9 Before publishing" | PoiEditor | …before-publishing (later) | covered |
| Make media: flow, 14 kinds, providers, caps, style guide, templates, jobs, review on the wall | media/make.js:1-160; core/media.js:457-557 | M14 "5.7 Authoring (Make media)" | Services (Editor) | library.authoring.* | covered |
| Component kit (23) + options `D.app.components.<id>.<key>` | components/*.js | M2.0 | Services.Ui (Unity has it) | app.design-system.components (key says `D.theme`) | covered |

### 1.10 Screens, profile, services (screen/*, phone/*, services/*, core/*) → `AppShell/`, `Services/` (M2.0, M2), `Album/` (M11)

| Feature | Evidence | Plan | Unity owner | Editor node | Status |
|---|---|---|---|---|---|
| Router, 14 screens, 7 overlays, back order | screen/router.js:1-76 | §2 registries | AppShell | — | covered |
| 23 actions (`actionDef`); **none defines `pin`** | screen/router.js:22-26,78-87 and 9 other files | §2 "label(ctx), offers(ctx), pin" | Services.Ui | app.screens.actions | covered |
| Start, later launch, loading lines | screen/start.js:1-20 | M2.0 "entry screens" | AppShell | app.screens.start.* | covered |
| Choose: look, who's exploring, how long, interests, together; order as an item list; quick icons | screen/choose.js:18-72 | M2.0 | AppShell | app.screens.onboarding.* | covered |
| Choose layout one page / one question per page | screen/choose.js:26,60 | — | AppShell | …quick-icons-layout | index-only |
| Consent sheet (Yes / No thanks / More), privacy sheet with the switch | feedback/feedback.js:7-11,43-66 | M2a "consent" | Services | app.feedback.the-consent-s-words | covered |
| Guardian consent + child assent screens | not in Lab | M2a; L2d | Services | — | not-in-Lab |
| Settings: 7 areas as an item list; look, reading, sound, downloads, help | phone/settings.js:58-92 | M2b | AppShell | app.screens.settings-and-you.* | covered |
| Session id + version / build in Help and about | not shown (`P.fb.session` exists: feedback/feedback.js:69) | M2a; PR | AppShell | — | not-in-Lab |
| **Forget / New visitor as a visitor control** | only an Editor button: card/controls.js:28 → phone/settings.js:33 [V] | §3; M2a; L2d | Services | card.test.saved-answers-forget (LAB) | not-in-Lab |
| Show me tips and questions again (partial reset) | guidance/service.js:379; world/tour-asks.js:81 | — | Guide | …show-me-tips-and-questions-again | index-only |
| You: chips, stats, My list | screen/you.js:26-50 | M2b "You" | AppShell | …settings-and-you.you | covered |
| Main AR screen chrome rule; action bar ≤ 5; ✦ in the middle | screen/main.js:23-63 | M2b | AppShell | …main-ar-screen.action-bar | covered |
| "Near …" placeholder; zoom buttons; action bar look cells | screen/main.js:18-22,39-44,61 | — | AppShell | zoom-buttons; the-action-bar-s-look | index-only |
| Explore: sections per audience, places by section, tours | screen/explore.js:16-87 | M2b | AppShell | app.screens.explore-menu.* | covered |
| Permission asks + denied paths (camera, mic, location, nearby, photos) | a comment only: screen/explore.js:11 | M2b, M5, M8, M9, M11 | each domain | — | not-in-Lab |
| Profile: 5 dimensions; scope cells; defaults; traits (5 `audTrait` calls yet) | core/profile.js:1-109; core/scope.js:1-150 | M2a | Services | app.profiles.*; tools.the-scope-bar.* | covered |
| Age band in code (Fun = 7-11, else 12+) | core/profile.js:71 | — | Services | — | missing |
| Words table (2058 lines), audience UI words, language resolver, grammar packs | core/words.js; services/language.js:9-100 | M2a; L5 "lang.packs" | Services | words.* (packs: no row) | covered |
| Draft with AI (rewrites one audience's words) | editor/words-tab.js:112-125 | — | PoiEditor | — | missing |
| Theme 4 cells, 14 knobs, text steps, Reduce Motion (16 kinds → play / fade / cut / still) | core/theme.js; services/motion.js:1-37 | M2.0 | Services | app.design-system.* | covered |
| Cues (13), haptic patterns (10), UI sounds (9), Under the voice | phone/feedback.js:1-39 | M2.0; M2b | Services | app.sound-and-haptics.*; …motion.cues | covered |
| Network states, notice, slow wait, "Back online" with the sent count | services/network.js:11-60 | M2a | Services | app.policy.without-a-network | covered |
| Offline forms registry: 8 forms (send, links, ask, tour, you, pack, voice, wall) | services/offline.js:1-14 + 8 owners | M2a `OfflineFormRegistry` | Services | …each-feature | covered |
| Packs: tiers, budgets, Wi-Fi rule, offer before the visit, Downloads row | services/packs.js:1-63 | M2a | Services | library.packs.*; …pack-tier-budgets… | covered |
| Outbox (in memory: `LAB.outbox`) | feedback/feedback.js:12,36-38 | M2a "outbox queue" | Services | — | plan-only |
| Device formats (4); the full tablet layout | screen/device.js:1-11 | §6; M15 | AppShell | …formats-the-tablet-layout (later) | covered |
| Battery saver; audio interruption by a call | no Lab code found [S] | M2a; M2b | Services | app.policy.device-tier-battery-saver… (Unity-only) | not-in-Lab |

### 1.11 Album, capture, feedback, shared play (screen/album, capture*, clip, postcard-story, visit-card; feedback/*; phone/shared-play, session-plan) → `Album/` (M11), `Feedback/` (M13), `SharedPlay/` (M8)

| Feature | Evidence | Plan | Unity owner | Editor node | Status |
|---|---|---|---|---|---|
| **Album shown by Style (Playful only / Every style / Off)**; plan says by Audience | screen/album.js:49-50 [V] | `_6.0:154` "shown by Audience"; L11 "album by Audience" | Album | app.screens.album.album | covered |
| Stamps, sets, sticker, 11 medal rules | screen/album.js:2-45,70-118 | M11 | Album | app.screens.album.* | covered |
| Fun hears a new stamp named once the mascot is quiet | screen/album.js:22,136 | — | Album ↔ Guide | — | missing |
| Capture: postcard, selfie composite, frame, stickers, credit line | screen/capture.js:3-24 | M11 "keepsakes" | Album | app.screens.capture-and-share.* | covered |
| Visit card: path as walked, places, stories, city, stamps / score | screen/visit-card.js:1-14 | M11 | Album | …the-visit-card (`D.app.capture.rows.*` no key) | covered |
| Keeps only the visitor's own photo, in memory | screen/capture-plan.js:14,17 | — | Album | — | implied |
| Postcard as a story; clip 10 s; share | screen/postcard-story.js; clip.js; capture.js:193-196 | M11 | Album | …the-postcard-as-a-story; …a-short-clip | covered |
| The postmark (Lab stamps the wall's time on the postcard) | world/time-games.js:10-11,85 | M11 | Album ↔ WallTime | …the-postmark (later) | covered |
| What next?: sections in order, suggested questions, nearby, For you | guide/tour-end.js:21-24,297-301 | M11 | Album | app.after-the-visit.what-next.* | covered |
| Corrections / Add something; opinion; study mode (SUS, UEQ-S); experiments | feedback/*.js | M13 | Feedback | app.feedback.* | covered |
| Metrics: one schema; **13 emit sites** (card, route, scene, keepsake, learn more, answers, error) | feedback/feedback.js:79-89 | M2a "metrics port"; M13 "every domain's metric events checked" | Services | app.feedback.automatic-metrics | covered |
| Anonymous id + session | feedback/feedback.js:69 | M2a | Services | — (`P.fb`) | plan-only |
| Delete a session by id | not in Lab | M13 | Feedback | — | not-in-Lab |
| Shared play: sync time, scenes, shows, route state; roles; big screen | phone/shared-play.js:2-100 | M8 | SharedPlay | app.together.* | covered |
| Shared hunt finds (Lab sends only the time loupe's finds) | phone/shared-play.js:47,92 | M8; L8 | SharedPlay | — | not-in-Lab |
| Late joiner (missed stops offered); messages cleaned to their kind's fields | phone/session-plan.js:3-23 | — | SharedPlay | app.together.the-late-joiner | index-only |
| SESSION_RULES (≤ 4 phones, fields, events) | phone/session-plan.js:10-16 | L8 "session rules row" | SharedPlay | — | plan-only |
| Transport, nearby-devices ask | Lab uses BroadcastChannel | M8 (spike) | SharedPlay | — | not-in-Lab |

### 1.12 Editor (editor/*) → `PoiEditor/` (M1, F0, M2c, M14)

| Feature | Evidence | Plan | Unity owner | Editor node | Status |
|---|---|---|---|---|---|
| Tree from the index, outline, accordion, open to level, Find | editor/tree.js; shell.js:135-167 | §7; M2c | PoiEditor | tools.editor-navigation.* | covered |
| Scope bar (⚠ n empty, varies, fill rule, hold rule) | editor/kit.js:118-215,351-433 | M2a | PoiEditor | tools.the-scope-bar.* | covered |
| Undo / Redo (300 named steps) | core/undo.js:1-9 | §3 | PoiEditor | tools.editing.undo-redo | covered |
| Item list rows; generic row kit | editor/kit.js:13-116,434-474 | §7; F0b | PoiEditor | 16 itemList rows | covered |
| Row demos "Show it"; Follow my edits (a foldout shows its part on the phone) | editor/demo.js; focus.js | §4.4 4e (demo) | PoiEditor | …show-each-row-s-demo; …follow-my-edits | index-only |
| Preview bar (start, device, camera, hour, network, phones, crowd) | phone/preview-bar.js:1-51 | M2b "scenario runner + dev panel" | DevTools | tools.the-preview-bar.* | covered |
| 148 console scenes (17 arrays) | agent/scenes.js:30 and 16 scene files | §6 "scene flows, one per Lab console scene" | DevTools / tests | — | plan-only |
| Self-test (works every control, compares the phone's signature) | editor/selftest.js:1,17 | §6 "one walk over every Editor row" | TestKit | …lab-tools.the-self-test (LAB) | covered |
| Texts check; export / import (a note only in the Lab) | editor/words-tab.js:3,36,88 | M2a | PoiEditor | words.texts-check.* | covered |
| + New wall; Profile differences; the assistant's panel; wall kits; cross-wall routes; the visitor's wall choice; second reviewer; moderation | not in Lab | M2c, M14; L14 | PoiEditor / Services | later rows | not-in-Lab |

---

## 2 · Data: `D.*` branches and `P.*` keys against §3 of the plan

### 2.1 `D.*` roots → authored files (§3 names 12 files + 6 item folders + `media/` + `app/`)

| Lab root | Plan file | Note |
|---|---|---|
| `D.wall` (plane, cats, levels, conditions, pois, zones, spots, captions, onWall, budget…) | `wall.json`, `markers.json`, `places/`, `zones/`, `wall-life.json` | ok |
| `D.wall.time`, `timeMarkers`, `dateSounds`, `daySounds` | `time.json` | ok |
| `D.wall.geo` | `geo.json` (v1 site in M3, v2 in M9) | ok |
| `D.wall.routes`, `routeRules`, `routeThemes`, `suggest`, `offers`, `games`, `gameRules`, `medals`, `challenge`, `stories`, `storyRules`, `moments` | `experiences.json`, `routes/`, `games/`, `stories/`, `moments/` | ok; which keys sit in `experiences.json` is not written |
| `D.wall.questions`, `D.wall.terms` | `questions.json`, `terms.json` | ok |
| `D.wall.langs` | not named (`wall.json`?) | say it |
| **`D.wall.scenes`** (the quake: scope, lengths, min age, parts, sounds) | **no home**: not `moments/` (other record), the index says `D.wall.onWall` | new `scenes/` family, or fold into `moments/` |
| **`D.wall.tags`** (interests per block / row / step), **`D.wall.facts`** | **no home** | `places/<id>.json` (per item) or `terms.json` |
| `D.card`, `D.blocks` | `card.json`, `card-library.json` | ok |
| `D.poi`, `D.tour` | `places/<id>.json` | ok |
| `D.guide`, `D.guidance` | `guide.json`, `guidance.json` | ok |
| **`D.agent`** (Ask engine, tool policies, knowledge) | **not named** | `guide.json` › ask, or `ask.json` |
| **`D.authoring`** (caps, kinds, style, templates, jobs) | **no home** (M14) | `app/authoring.json`; jobs are work state, not config |
| `D.media` | `media/<home>.json` | ok |
| `D.effects` (looks, picks) | not named (`markers.json` + `wall-life.json`?) | say it |
| `D.app.*` (30 branches), `D.theme` | `app/` | ok; one file per 1.x node to be listed |
| `D.words.tx` | Localization tables | ok |

### 2.2 `P.*` visitor state → save slices (§3 "one file per slice"; L2d "each `P.*` key named as a save slice")

- The Lab persists nothing of `P` (memory only) except two `localStorage` stores [V].
- The Lab's Forget (`phone/settings.js:33` + `core/profile.js:113` [V]) clears: `P.vis`, `P.prefs`, `P.suggest`, `P.asksDone`, `P.favourites`, `P.findRecent`, `P.found`, `P.kqDone`, `P.guide`, `P.profile`. It leaves the 12 marked ✗.

| Key | Owner (file:line) | Holds | Lab Forget | Proposed slice (domain) |
|---|---|---|---|---|
| `P.profile.{style,mode,lang,audience,length,text,motion,asked,interests,together}` | core/profile.js:57-60 | the profile | ✓ | `profile` (Services) |
| `P.prefs.{minimap,labels,pointers,life,suggest,rallyAlong,maps}` | phone/settings.js:27-29 | Settings picks | ✓ | `prefs` (Services; each domain declares its keys) |
| `P.vis.{sounds,vibration,ambience}` | phone/settings.js:23-24; services/packs.js:53 | channels | ✓ | `prefs` |
| `P.guide.{voice,speed,captions,music,musicVol,mute}` | core/state.js:110-112 | guide choices | ✓ | `guide` (Guide) |
| `P.gdVisitor.{visits,visit,ever,used,met,pages,prefs{tips,stay,games},quizBest}` | guidance/service.js:28-29 | guidance memory + Tips settings | ✗ | `guidance` (Guide); `prefs.*` belongs with `prefs` |
| `P.introSeen` | guidance/present.js:523; guide/autotour.js:581 | intro heard | ✗ | `guide` |
| `P.asksDone` | world/tour-asks.js:18 | in-tour asks done | ✓ | `guide` |
| `tilestories.tourPlace.<poi>` (localStorage) | guide/saved-place.js:17-26 | the tour's saved place | ✗ (own drop) | `guide` |
| `P.favourites`, `P.myRoute.{order,ids,roles}` | screen/you.js:10; world/route-mine.js:20 | My list + own order | ✓ / ✗ | `routes` (Routes) |
| `P.routeTime` | world/time-panel.js:23 | the visitor's minutes per route | ✗ | `routes` |
| `tilestories.routePlace.<id>` (localStorage; has its own `v`) | world/route-resume.js:17-22 | a route's saved place | ✗ (own drop) | `routes` |
| `P.suggest` (visit memory; "never saved" by design) | world/suggest-moments.js:23-24 | signals, dismissed | ✓ | none: session only (say so) |
| `P.findRecent` | world/find.js:31 | recent searches | ✓ | `find` (Find) |
| `P.cityLater` | world/geo-way.js:22 | To see in the city | ✗ | `geo` (Geo) |
| `P.found` | screen/album.js:24 | stamps | ✓ | `album` (Album) |
| `P.stories`, `P.storyRead` | world/story-shelf.js:18; card/blocks.js:283 | heard stories; read fraction | ✗ | `stories` (Stories); `card` (Card) |
| `P.lens` | audiences/lenses.js:2 | See it as pick | ✗ | `card` |
| `P.kqDone` (dead) + `ui.kq`, `ui.chosen` (session) | phone/settings.js:33 | quiz answers, votes | — | `card` (Unity's `CardLocalState` already persists) |
| `P.packs.{full,offered}` | services/packs.js:17 | pack state | ✗ | `packs` (Services); Forget must **not** delete downloaded packs: say it |
| `P.fb.{consent,id,session,variant,asked,open}` | feedback/feedback.js:27 | consent, anonymous id | ✗ | `consent` (Services); New visitor = a new id + consent asked again |

### 2.3 Index `data` keys that are not the code's key (22; F0b's guard will fail on each when its block is built)

| Index row | Index says | Code uses |
|---|---|---|
| …on-the-wall.a-scene | `D.wall.onWall` | `D.wall.scenes` [V] |
| guide.games-on-the-tour.asking-during-a-game | `D.guidance.kinds` | `D.guide.gaOn / gaBack / gaBackS / gaH1-3 / gaStrict` [V] |
| …speech-on-screen-and-captions.the-panels | `D.guide` | `D.app.components.panel.light` |
| …settings-and-you.the-guide-suggestions | `P.suggest` | `P.prefs.suggest` |
| …a-block-s-audiences-interests-facts | `D.poi.card.tags` | `D.wall.tags`, `D.wall.facts` |
| …sections-hidden-on-this-card | `D.poi.card` | `D.poi.poiSec` |
| …guide-script.jokes-remarks-suggested-questions | `D.tour.ptJokes` | + `D.tour.guideAsks` |
| …georeference.the-tile-size | `D.wall.geo` | `D.wall.tiles` **and** `GEO_RULES.tile_cm` (two copies of 14.1) |
| …tracking.the-wall-s-scale | `D.wall.plane` | + `D.wall.scaleOk` |
| places.a-zone.cut-into-n-sections | `D.wall.zones` | + `D.wall.sectionsN` |
| global…displacement | `displacement_settings` | `D.wall.displacement` |
| app.design-system.components | `D.theme` | `D.app.components.<id>.<key>` |
| app.policy.sound | `D.card.cardCfg` | audio policy keys (L2d moves them) |
| card.card.sound | none | `D.card.sound` (L2d) |
| guide.ask-the-mascot.ask-about-the-view | `D.agent` | `D.wall.camCfg` |
| 12 Guide rows | `D.guide` | 89 separate `D.guide.*` keys |
| no row at all | — | `D.app.main.noAR`, `D.blocks.family`, `D.blocks.replay`, `D.poi.galleryImgs`, `D.poi.previewRows`, `D.app.capture.rows.*`, `D.app.feedback.sus/ueqs`, `D.wall.geo.warp/terrain/shore`, `D.wall.pois[].world.parts`, `P.prefs.{minimap,labels,pointers,life}`, `P.guide.*`, `D.guide.teOn/teStart/svForget/onScroll` |

---

## 3 · Behaviours that fall between domains

**Upward needs with no registry named (§2: "an upward need goes through a registry the lower domain owns"):**

| Behaviour | Lower domain needs | From higher | Evidence | Proposed |
|---|---|---|---|---|
| Wall labels yield to open controls | Wall L4 | WallTime L5, Geo L6, Find L7 | world/wall-hosts.js:212-216 | Wall `KeepOutRegistry` (a control registers its screen box) |
| Edge pointer's target = the route's next stop; filter hides pointers; topic rank reads the route | Wall L4 | Find L7, Routes L11 | world/pointing.js:13-20; place-numbers.js:16-17 | Wall `PointerTargetPort` + `MarkerWeightRegistry` |
| Wall Life pauses / dims outside the told place; uses keep off its box | Wall L4 | Guide L9 | world/wall-life.js:14-17,105-115 | Wall "told place" port (Guide sets it) |
| The time control steps aside for the city bar and for the card | WallTime L5 | Geo L6, Card L8 | world/map-layers.js:49-50; time-card.js:3-5 | Services.Ui "one control" slot (owner of the foot slot) |
| Find hides a running game's answers; hint row | Find L7 | Games L12 | world/find.js:21-22,135,186 | Find `HiddenAnswerRegistry` |
| Offer pace shared by shows, tour asks, story offers, look suggestions ("ask > ambient > look") | Guide L9, Stories L10 | Routes L11 (`OFFER_PACE`, `sgPace`) | world/suggest-plan.js:53-60; tour-asks.js:56-66; wall-show.js:40-84 | `OfferPaceRule` in Services (or Guide, with guidance's scheduler): one arbiter for every unprompted offer |
| Solemn point / Solemn day gate | Guide L9 | read by Games L12, Routes L11, Stories L10 | guidance/scheduler.js:19-24; world/wall-hunt.js:16,90; suggest-moments.js:122 | Wall owns `solemn.now` (point + date), everyone reads down |
| The card's condition line and model rise follow the wall's time | Card L8 reads WallTime L5 | — (downward: fine) | world/time-card.js:17-22; time-journey.js:66 | name it in M4 |

**Downward but unnamed (a higher domain reads a lower one; needs a line, not a registry):**
- Lens filters the tour's steps (Guide reads Card): audiences/lenses.js:40.
- A heard story's question joins the rally bank (Games reads Stories): world/wall-questions.js:108.
- Route's end offers Go see it (Routes reads Geo): world/geo-way.js:193-195.
- A new stamp named aloud for Fun (Album reads Guide): screen/album.js:136.
- The hunt uses the guide's insistence ladder at 2× pace (Games reads Guide): world/wall-hunt.js:13-15.
- Expert finale "Tell me the story" after the acts (Stories reads WallTime): world/story-show.js:281.

**Sound: six voices on one mix, two ducking rules.**
- Guide voice · music bed (`D.guide.musicDuck`, guide/tour.js:94) · sound walk beds · scene sounds (ducked by `D.guide.musicDuck`, world/wall-scene.js:153) · UI sounds (`D.app.sound.underVoice`) · code-made sounds outside the cue registry (rise tick world/geo-rise.js:35-43; earcons guide/dock.js:234).
- The plan has "UI sounds, cues, mix" (M2b) and no word "music".

**Audiences × depth × language.**
- `audienceNow()` is called 128 times [V]; `audTrait` 5 times (traits exist, barely used).
- `LAB.wall==="lisbon"` gates features 105 times [V] (strip, pointers, caption anchors, under the river, ring, ambient…).
- Per domain, behaviour-driving literals [A]: Wall + Time ≈ 160 · Geo + Find + Routes ≈ 175 · Stories + Games + tour ≈ 328 (raw) · Guide ≈ 60 · Card ≈ 110 · screens ≈ 51 comparisons.
- Coordinates, dates and ages in code: `SUN_RULES` Lisbon lat/lon + DST (world/time-plan.js:372), the whole georeference (world/geo-plan.js:46-73), `TIME_OFFERS` 11-01 (time-plan.js:390), ages 7 / 12 (world/wall-scene.js:38; core/profile.js:71).
- Every L-round already carries "audience/depth branches … count before → 0" (`_6.0:262`); wall, place, date, coordinate and age are not in that sentence.

---

## 4 · Ranked gaps, each with its edit

### G1 · Visitor state: 12 keys + 2 stores escape Forget; no visitor control; no slice list [V]
- §2.2: `P.gdVisitor`, `P.introSeen`, `P.myRoute`, `P.routeTime`, `P.cityLater`, `P.stories`, `P.storyRead`, `P.lens`, `P.packs`, `P.fb`, and the two saved-place stores.
- The Lab's own Unity notes say PlayerPrefs per marker / route (guide/saved-place.js:13; world/route-resume.js:1) against §3 "never PlayerPrefs outside Services".
- Quiz answers are session-only in the Lab, persisted in Unity (`CardLocalState`): undecided.
- **Edit (L2d item "each `P.*` key named as a save slice"):** paste §2.2 as the list; add three rules: (a) New visitor = a new anonymous id, consent asked again, packs kept; (b) `P.suggest` is session-only; (c) "Show me tips again" = a named partial clear of the `guidance` slice.
- **Edit (`_6.0` §3, the visitor's state):** "slices: profile, prefs, consent, packs (Services) · guide, guidance (Guide) · routes · find · geo · album · stories · card; a slice's keys are declared by its domain".

### G2 · M9 asks for the phone's location; the Lab decided "never the phone's location" [V]
- `_6.0:152` "You are here (the location ask + its denied path)" vs world/geo-way.js:2, geo-way-plan.js:7.
- **Edit (M9 row):** "You are here = the wall's site (no location permission)"; drop the location ask from M9 and from §4.4 4f's examples, or record a decision to add GPS (then the Lab needs a round: L9).

### G3 · Guide (M5): 30 of 55 rows unnamed by the plan, behind 12 rows that say `data=D.guide` [A]
- Request steps + the insistence ladder, the demo hand, focus + picture zoom, natural scroll, in-tour asks (`TOUR_ASKS`), asking during a game (wrong key), autotour caps and intro sets, Previous / ±10 s, tap-to-play, the gesture director, scheduler gates, the tour's lens filter.
- **Edit (L5):** "7.1-7.4's bundled rows split, one per key (as L12 does for 4.6); `ga*` keys onto 7.3; passive rows for the director's and the scheduler's gates, `TOUR_ASKS`, `TM_ROW`, `SKIP_S`".
- **Edit (M5 row):** add "request steps + insistence ladder; demo hand, focus, tour scroll; in-tour asks; asking during a game; Previous / ±10 s; mute". Re-size M5 (1.25 weeks) or split M5a mascot + voice, M5b tour, M5c guidance + Ask.

### G4 · No arbiter for unprompted offers across domains [A]
- Guidance (Guide), look suggestions + ambient offer (Routes), story offer (Stories), the show as finale (Stories), in-tour asks (Guide), Go see it (Geo), the pack offer (Services), the opinion (Feedback) each pace themselves; the Lab ties them with `sgPace` + guidance's gates.
- `_6.0` has "`ActionRegistry` (offers included)" = which offers exist, not when.
- **Edit (§2 registries, Services):** "`OfferPaceRule` + `OfferRegistry` (kind, priority, once-a-visit, gap): every unprompted offer asks it; guidance's scheduler is its first client". **Edit (M2a):** build it with the visit clock.

### G5 · Six upward reads have no registry (§3 table) [A]
- **Edit (§2 registries, Wall row):** add "keep-out boxes, the told place, pointer targets, marker weights"; **Find row (new):** "hidden answers (Games)"; **Services.Ui:** "the foot control slot (time control, city bar, loupe)".
- **Edit (M3 row):** "Wall's ports for the tour, routes and finder (told place, pointer target, keep-out)".

### G6 · Index `data` keys ≠ the code's keys: 22 rows outside M2 (§2.3) [A; 2 re-checked V]
- L2d makes the index true for M2 only; F0b's guard fails "a `data` key the records lack".
- **Edit (§5, the every-round sentence, `_6.0:262`):** add "its rows' `data` keys made true (the record's real path), bundled rows split".
- **Edit (§3 files):** homes for `D.wall.scenes`, `D.wall.tags`, `D.wall.facts`, `D.agent`, `D.authoring`, `D.effects`, `D.wall.langs` (§2.1).

### G7 · Routes (M10): the runner's second level is unnamed [A]
- Skip / Later / End here, the Stops list + jump, From the beginning, resume + Stopped + the saved route place, choices at a stop, You lead, the link, My list reorder, "Add X?".
- **Edit (M10 row):** "runner: link, choices at a stop, skip / later / end here, stops list + jump, resume + saved place; My list reorder". **Edit (L10):** rows for `RT_AT_STOP`, `OFFER_PACE`, the resume thresholds (70 % / 20 %, 2 min, 8 s).

### G8 · Sound: no music in the plan, two ducking rules, sounds outside the cue registry [V for "music"]
- **Edit (M2b):** "the mix as one table: voice › scene › music bed › place beds › UI; one ducking rule (replaces `D.guide.musicDuck` + `D.app.sound.underVoice`)"; **M5:** "music bed (tracks, visitor's pick)"; **L2d:** the rise tick and the earcons become cues.

### G9 · Live voice for unrecorded lines and for Ask's answers has no Unity path [A]
- Lab: Azure / ElevenLabs live, cache of 4, device voice as the last rung (services/voice.js:17-45; voice-live.js). Plan: recorded packs + "Ask proxy (M15)"; nothing says what speaks an Ask answer on the pilot tablet.
- **Edit (§9, Ask):** "an answer is spoken by the device voice until the proxy also serves TTS (M15); a line with no recording follows `noRec`"; **M5:** "voice resolver: recorded › device; live TTS behind the proxy".

### G10 · Children and sensitive content: ages in code, no plan line [A]
- Scene notice, minimum age, Solemn mood, < 3 flashes/s (world/wall-moments.js:13-14; wall-scene.js:38); age band 7-11 / 12+ (core/profile.js:71); Ask prompt "a family" (agent/agent.js:92).
- **Edit (R row):** "the quake scene's notice and minimum age in the ethics text"; **L6:** "minimum age = a field on the audience (trait), flashes < 3/s as a passive rule + a test"; **M6:** "sensitive-content frame (offer, notice, Skip, the rebuilding always follows)".

### G11 · Accessibility behaviours the Lab already built are not named [A]
- Search combobox keys + live region (world/find.js:152-214); the loupe as a slider (wall-loupe.js:79-83); tips stay until tapped, WCAG 2.2.1 (guidance/service.js:27); screen-reader path for tips (present.js:352,578); text L forms (street list, fewer rows, bigger crop).
- **Edit (M2b, beside `A11yGuardTests`):** "text L forms are a declared variant per view"; **M5:** "tips stay until tapped; tips to the screen reader"; **M10:** "the finder's keyboard and screen-reader path; the loupe as a slider".

### G12 · Metrics: the Lab emits 13 events, none for the tour, games, Find, time or dwell [A]
- The pilot's RQ3 wants dwell time, POI taps, circuit completion (A_plan B1). The Lab has card opened, route started / completed, scene, keepsake, learn more, answers.
- **Edit (M2a):** "the declared event list v1: place tapped, card opened + dwell, tour started / step / stopped / completed, route events, time moved, search used, game started / completed"; each later block adds its own (4e).

### G13 · The card's main transition and three engine decisions [A]
- Page opening zoom (card/page-open.js) is in no row; Animation element sources (Lottie, Rive, video+alpha); block nesting; Swipe Deck + Choice Point exist only as Editor previews.
- **Edit (L12):** "page opening (zoom from the preview); the Animation element's sources decided (packages + size) or cut; Swipe Deck and Choice Point: build or retire; nesting depth". **Edit (§8 Packages):** Lottie / Rive if kept.

### G14 · Plan numbers and words that disagree with the Lab [V]
- "9 recipes" (`_6.0:146`, `:273`): the code has 12.
- "album … shown by Audience" (`_6.0:154`, L11): the Lab gates by Style (`D.app.album.on` = playful / all / off); `_6.0` §9's own rule is "Style is design, audience is content".
- "the action's `label(ctx)`, `offers(ctx)`, `pin`": no Lab action defines `pin` (L5 promises it for the ✦ groups only).
- "loop cap 1/3/5" by tier: the Lab fixes 3 (the kit's `DeviceTierRule` carries the rest).
- **Edit:** fix the three numbers / words; L11 decides Style or Audience for the album.

### G15 · 148 console scenes against "one scene flow per Lab console scene" [A]
- 17 scene arrays; the matrix alone is 16 rows × 14 columns (world/matrix-scenes.js:20-129).
- One PlayMode flow each breaks the FULL cap (60 min).
- **Edit (§6):** "each Lab scene = one scenario-runner scene (data); a PlayMode flow only for the ~10 cross-domain seams + one smoke per domain; the kit lists which".

### G16 · Second-level behaviours with no line and no row (32 `missing`): smaller, one line each
- Wall: `TAP_SCALE`; pan/zoom range hooks. Time: the sweep; the loupe's edge arrow + change list; the Fun lever; the condition line; the model rising with time.
- Geo: warp / terrain / shore fields; `geoProblems`; hold-to-focus; heights on tap; opening hours.
- Stories: Expert's "Tell me the story"; story question → rally bank.
- Album: the stamp named aloud. Services: the age band. Editor: Draft with AI.
- **Edit:** each goes to its L-round's Items as "design or cut" (L3, L4, L6, L9, L11).

### G17 · Features the plan names that the Lab never designed (18 `not-in-Lab`)
- Already owned by a Lab round: corners + AR states (L3), consent + assent + Forget + states (L2d), written routes (L10), Expert's quest + written hunts (L7), shared hunt finds (L8), seasonal looks + coach mark (L5), a moment on a date (L6), M14's rows (L14).
- **No round owns:** permission asks and their denied paths (5), quiet hours, battery saver, audio interruption, the mini-map's size and bounds, the readiness report's content, the shared-play transport's join flow, delete a session.
- **Edit:** L2d + "the camera ask and its denied path (print)"; L3 + "quiet hours, the readiness report's lines"; L5 / L8 / L9 / L11 + their permission ask; L10 + mini-map bounds; L13 + delete a session.

---

## 5 · Verified and suspected

- **[V] by me in source:** Forget's clear list; "never the phone's location"; 12 recipes; the album's Style gate; `D.wall.scenes`; `D.guide.ga*`; no "music" in `_6.0`; `audienceNow()` 128 and `LAB.wall==="lisbon"` 105 occurrences; the full `D.*` / `P.*` key lists (grep over `src/`); the index (every row read).
- **[A] by the six inventories (file:line, not re-checked):** every other row of §1; the literal counts per domain; the 148 scenes; the metric emit sites; the offline forms.
- **[S] suspected:** "no Lab code" for quiet hours, battery saver, audio interruption, seasonal looks, a moment on a date (searched by name only); the level's On tap recipe row; whether Unity's Card already has the by-hand reading time.
- **Counts** are of this file's rows (a row may group several behaviours), not of Lab functions; treat them as proportions.
