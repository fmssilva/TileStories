# The Screens Map: W's world and App screens in the home Lab

Version 0. **Audited at commit `73b2614`** ("Brief the parallel screens and media maps in the worker guide"). B's code was read from
`git archive 73b2614`, not from the working tree, where the P2.1 + P2.2 builder is changing `src/`. W is the frozen World Editor Lab
(`proj_guides/_archive/_4.1.2_Prototype/lab_src`, v20.1), read on disk. Unity was read on disk (`TileStories/Assets/Framework/Runtime/`, read
only). Nothing was run: no browser, no test, no capture. The pictures are the design review's (`../design_review/sbs_01`…`sbs_11`,
`issues_1.jpg`; `DESIGN_REVIEW.md`).

This map prepares merge **P4** (`_4.2_Lab_Merge_Plan.md` §3: "Port W's camera, wall, markers, regions, Wall Life, On tap (named
styles only) and the App screens … W's regress and sweep are ported into the Node runner"). It is the same kind of map as
`VOICE_MAP.md`, `COMPONENT_MAP.md` and `LANG_MOTION_MAP.md`. Names: **W** = the World Editor Lab, **B** = this Lab. "(guess)" marks a
judgement that was not measured. References are `src/<path>:<line>` at `73b2614` (B's lines are long, so a line number points at a
region) and `W js/<file>:<line>` / `W tests/regress.py:<line>`.

## 0 · Summary
- **B has none of W's world or App screens.** B's wall is a picture standing in for the camera (`world/wall.js:9-14`: the Ribeira
  painting, a Belém photo), with DOM markers (`world/markers.js`), a pan / zoom (`ui.camX`, `camY`, `camZoom`) and two markers of which
  one opens the card. There is no 3D camera, no regions, no levels, no Wall Life, no On tap, no Start, no Main AR chrome, no You, no
  album and no Coming soon. What B has and W lacks: the router with history and overlays (`screen/router.js`), the non-AR path
  (`screen/explore.js`), W's four devices (`screen/device.js`), the one profile and its bar (`core/profile.js`, `editor/kit.js:104`),
  the first pages and Who's exploring (`guidance/service.js:378-450`, `audiences/audiences.js:53-60`), a Settings overlay
  (`phone/settings.js:12-26`) and the whole card and guide.
- **W's code is one global script built on its own UI kit and profile engine.** On tap needs W's design system (`dsBtn`, `applyDS`,
  `applyGlass`) and profiles (`forKids`, `storyOf`, `isSoon`); the screens need the same. P1b already replaced W's theme and profile
  engine in B, and P3 replaces W's kit with the component registry. So **P4 ports W's behaviour and data, never W's kit or theme code**:
  each screen is rebuilt on P3's components, B's tokens, B's router and B's kit.
- **W's screens speak English only.** No W string switches on the language (`D.profile.language` is read by nothing,
  `LANG_MOTION_MAP.md` §1.3). Every W word becomes a words key with EN and PT (guess: about 250 strings over the four rounds).
- **W's world is a canvas wall under a CSS 3D camera, drawn every frame** (`W js/09_handles_loop.js:24`, no pause), at W's unit
  `--u` (3.9 px a pt). No three.js anywhere in W (P5 brings it).
- **Collisions:** about 15 things both Labs own (§4): Settings, the profile, the language, motion, the "dock" (two different things
  with one word), the card's opening, onboarding, Explore, the wall and its points, the camera, undo, the Editor kit, the coach mark,
  "saved", "lens", sound and haptics. Each gets one owner here, from plan calls 7 and 9-13.
- **W's checks:** 168 regress checks (`W tests/regress.py`, 159 call sites, three loops) and the sweep (2,640 poses a run, twice).
  About 110 are ported into new `test11*` files, about 23 merge into existing B tests, 20 go to P3 or P5 with their areas, and
  about 19 are dropped as W-only editor or theme mechanics (§3). The Unity lint is already ported (P0).
- **P4's size (guess): 4 rounds, about 45 new files and 45 touched,** porting about 330 KB of W's JS and about 300 KB of its CSS (most
  of the CSS is replaced by P3's components, so the ported CSS is far smaller). Order: the wall and the camera, then On tap, then
  Main AR with Explore and Wall Life, then the first launch with Settings, You and the album (§5).
- **P4 needs first:** P2.3a (the language service and the App tab's Settings section), P2.3b (the motion service) and P3 complete
  (the registry, the card's chrome, the ✦ component). P4.1 alone needs only P2.3b (§5).

## 1 · Every W part P4 ports

### 1.0 · The state, moved
W keeps everything in `D` (a `let`, replaced on undo, `W js/03_state.js:9`) and in ad hoc `ui` fields; its visitor's choices sit in
`D.profile`. The merged roots (`STATE_MAP.md` rules: `D` the author's, `P` the visitor's, `ui` now, `LAB` the Lab's):

| W key | What | Merged path | Unity home |
|---|---|---|---|
| `D.pois[]` (`W js/01_data.js`) | the wall's points: id, name, category, level, status, pos, summary, media, story, content (ready / soon), actions, on_tap, world | `D.wall.pois[]` (absorbs B's `D.wall.wallPois`: year, card, cat; B's u / v become `pos`) | `WallConfigData.pois` (`POIData`, exists) |
| `D.styles[]`, `D.region_default` | the region styles (line, vertices, fill, motion) | `D.wall.region_styles`, `D.wall.region_default` | new (W's `29_json.js` names `region_styles`); no Unity code yet |
| `D.levels[]` | the hierarchy levels: layers P R T M, region style, point style, On tap style, reveal | `D.wall.levels` | `WallConfigData.hierarchy_levels` (exists; `POI/MarkerHierarchyResolver`) |
| `D.point_styles`, `D.point_default`, `D.status_levels` | the marker presets and the status rings | `D.wall.point_styles`, `D.wall.point_default`, `D.wall.status_levels` | `WallConfigData.marker_*` + `outline_levels` (exist, one set per wall); the named presets are PROPOSED (decision 6) |
| `CATS` (`W js/01_data.js:2`, `33_markers.js:7`) | the six categories | `D.wall.categories` | `WallConfigData.category_styles` (exists) |
| `D.life.wall`, `D.life.settings`, per POI `world.content[]` | Wall Life rows | `D.wall.life`, per POI `world.content` | new (guess `UI/World/WallLife/`) |
| `D.tap_actions`, `D.tap_button`, `D.tap_tags`, `D.tap_action_comps`, `D.tap_layouts` (`W js/30_tap.js:15-100`) | On tap's base elements, components and named styles | `D.wall.on_tap.{actions, button, tags, action_comps, styles}` | new: the wall's `config.json` On tap part (plan §2) |
| `D.app.tap` | the default style, off-screen, keep inside, card yields | `D.wall.on_tap.default` + `D.app.tap.{offscreen, keep_inside, card_yields}` | `config.json` app settings (guess) |
| `D.app.main`, `D.app.pointing`, `D.app.explore`, `D.app.start`, `D.app.onboarding`, `D.app.settings`, `D.app.soon`, `D.app.profiles.interests_emphasis` | the screens' options (§1.7-1.14) | the same paths under B's `D.app` (B's `D.app.onboarding.askAudience` and P2.3's `D.app.settings.guide` / `.language` join them) | `config.json` app settings (STATE_MAP) |
| `D.experiences` | tours, games, moments for Explore | `D.app.explore.items` (guess) | `Runtime/Circuits/` for the routes (exists, guess for its fit) |
| `D.media[]`, `PHOTOS`, `SRC` | media and the panorama | files in `assets/` (`assets/wall/`, guess), named by path | the wall's media; the panorama is Lab-only (the camera stands in) |
| `D.test.error_cm` | the alignment error the Precision view simulates | `LAB.alignError` | Lab-only |
| `D.test.reduce_motion`, `D.ds.motion`, `prefs.motion` | three reduce-motion switches | gone: `P.profile.motion` + `D.wall.theme.motion` through the motion service (P2.3b) | the visitor's setting + the OS |
| `D.profile.{visitors, time, look, appearance, text, language}` | the visitor's choices | `P.profile.*` (done in P1b; language `P.profile.lang`, call 13) | PlayerPrefs (guess) |
| `D.profile.interests`, `D.profile.prefs` | interests; minimap, labels, pointers, interests, life, sound, haptics | `P.profile.interests`, `P.prefs` (THEME_MAP §3's row) | PlayerPrefs (guess) |
| `tapState.favs`, `ui.seen`, `ui.kidsFound` | saved places, found places (two sets) | `P.favourites`, `P.found` (one set) | PlayerPrefs (guess) |
| `ui.coachDone` | the first tips shown | gone: the guidance's memory, `P.gdVisitor` (§4 row 13) | -- |
| `ui.appStep` (`start`, `onboarding`, `main`, `tapped`, `explore`, `settings`, `you`, `album`) | W's screen | `ui.view` through the router; `tapped` is not a screen but `ui.tap = {poi, preview}` on the main screen | the UI Toolkit screen stack |
| `tapState.view = {p, a}` | the action view open | `doAction(key, id, "tap")` (router) | -- |
| `ui.cam = {cx, cy, z, r, yaw, pitch}` | the camera pose | `ui.cam` (replaces B's `ui.camX`, `camY`, `camZoom`) | the AR camera (`Tracking/`) |
| `ui.lens`, `ui.lensOpen`, `ui.mapOpen`, `ui.previewLayout`, `ui.compPreview`, `ui.tapAnchor`, `ui.forceMode` | the main screen's now, the Editor's previews | `ui.catFilter` (renamed, §4 row 16), `ui.catOpen`, `ui.mapOpen`; the previews `LAB.tapPreview`; `ui.forceMode` gone (`P.profile.mode`) | -- |

### 1.1 · The camera and the device
- **W:** `W js/12_device.js` (159 lines, 12.8 KB): `DEVICES` (`:4`), `buildDevice` (`:92`: the frame with `perspective`, the `.room`
  blur, `.world` holding the canvas and `.glue`, the `.ui` layer), the unit `dev.U`, `CAM0` (`:13`), `camMatrix` (`:23`), `camProject`
  (`:28`), `unproject` (`:35`), `wallToClient` (`:44`), `onScreen`, `edgePoint` (`:46`), `camPoseFor` (`:51`, a Newton solve),
  `centreOn` (`:61`), `camTo` (`:75`), `cameraTour` (`:84`), `wireNav` (`:129`: drag looks, Alt+drag orbits, Shift+wheel tilts, wheel
  zooms 0.5-4; F, 0, Home). Wall constants `IW`, `IH`, `PXCM`, `ORIGIN` (`W js/00_core.js:2`). CSS in `W css/lab.css` (`.ph .dev
  .world .glue .room .notch .sb`).
- **State:** `ui.device`, `ui.cam`, `ui.tapAnchor`.
- **B counterpart, merged:** `screen/device.js` (34 lines) already has W's four devices, their buttons and the card's side sheet in
  landscape (P1a.2). It gains the world layer (perspective, `.world`, `.glue`) and W's unit. B's picture pan (`world/wall.js:16-24`,
  `ui.camX/camY/camZoom`, `phone.moved`) is replaced by the camera; its seven readers move to the camera's API (`centreOn`, `onScreen`,
  `camTo`): `agent/agent.js`, `agent/scenes.js`, `guidance/scenes.js`, `guidance/editor.js`, `guide/tour-end.js`, `world/camera-ask.js`,
  `world/markers.js` (STATE_MAP rows `camX`, `camY`, `camZoom`).
- **Home in B:** `world/camera.js` (new: the pose, the projection, the navigation; emits `phone.moved` as B's wall does today);
  `screen/device.js` keeps the frame.
- **Editor rows:** none of its own (W has none). The device buttons stay Lab-only (`LAB`).
- **Unity:** `Tracking/` (`WallArSurface`, `IWallTracker`, `ImmersalWallTracker`; the Editor's `EditorCameraLook`), the zoom
  `ARZoomController` / `ARZoomMath` (W's wheel zoom). The projection is the AR camera's; nothing to write.

### 1.2 · The wall, the frame loop and the Scene view
- **W:** `W js/06_render_wall.js` (76 lines, 5.8 KB: `fit` `:5`, the canvas at the camera's zoom, DPR-aware, capped near 9 Mpx;
  `spotlight` `:23`; `drawWorld` `:34`); the frame loop `W js/09_handles_loop.js:24` (redraws every frame, never pauses); the Style
  and Precision views `W js/07_screens.js` (77 lines, 6 KB: `draw` `:2` routes by `ui.screen`, `drawPrecision` `:52`, `drawStyleScreen`
  `:34`, `styleCycle` `:21`); the Scene handles and the input `W js/09_handles_loop.js:2-15`, `W js/10_input.js` (128 lines, 9.3 KB:
  drawing polygons, paths, points, rectangles, knots; keys on `window`); Play and the HUD `W js/11_play_hud.js` (64 lines: `setScreen`,
  `togglePlay`, `renderTapWall`). W's top bar switches five views: Wall, Style, Precision, Wall Life, App.
- **State:** `D.test.error_cm`, `ui.screen`, `ui.tab`, `ui.poi`, `ui.tool`, `ui.shape`, `ui.knot`, and the globals `playing`, `focus`,
  `focusT0`, `playT0`, `styleT0`.
- **B counterpart, merged:** `world/wall.js` (48 lines: `WALLS`, `camGeom`, `camPaint`). B's two pictures become **Lab walls**
  (Preview & Test, `LAB.wall`), and W's panorama is the wall (decision 1). B has one stage, the phone; `LAB.screen` exists
  (`core/state.js:95`, "phone").
- **Home in B:** `world/wall.js` rewritten (the canvas, the spotlight, the draw order, **one frame loop that sleeps while the wall is
  not seen**: Explore, the card at Full, a page; the builder's timing tests run under load); `editor/scene.js` and
  `editor/scene-input.js` (new, Editor: W's Wall view with handles and drawing tools, and the Style, Precision and Life views as its
  modes, decision 5). The panorama goes to `assets/` (from `W media/PANORAMA.txt`, a data URI today).
- **Editor rows** (Global Scene): **Wall** (Alignment error 0-8 cm `pslider`, LAB; Config and Wall mesh read only `rowRo`); **Test**
  (W's Reduce motion row: dropped, the profile bar's Motion does it). Demo: `{view:"main", scene:"precision"}` (a new demo key, §1.4).
- **Unity:** the wall is the camera image; the canvas, the panorama and the Scene view are Lab-only. The Precision view is the POI
  Editor's preview of a style's tolerance (`HELP.unity`, `W js/20_editor_kit.js:30`). The Scene view is Unity's own.

### 1.3 · Regions and shapes
- **W:** `W js/04_geometry.js` (100 lines, 6.3 KB: `build` `:2` knots to points with sharp / rounded / smooth corners, `offsetPts`
  `:34`, `tolerance` `:86`, `verdict` `:94`); `W js/05_render_regions.js` (241 lines, 18.2 KB: `drawFill` `:13` none / tint / gradient /
  pattern / media / spotlight, `chaikin`, `WALL_INK` `:118`, `drawRegion` `:126` with intro, idle and focus motion, `drawLabel` `:228`);
  the resolver `W js/03_state.js:12-24` (`styleKeyFor` = shape › POI › level › wall default; `presenceOf`; `isQuiet`).
- **State:** `D.wall.region_styles` (9 presets), `D.wall.region_default`, per POI `world.{presence_override, style_override,
  shapes[{key, name, type, style, media, default_corner, knots}]}`.
- **B counterpart:** none. B's "points in view" grid (`world/camera-ask.js`, `camView()` 3×3) is not a region; it reads the points'
  positions only.
- **Home in B:** `world/geometry.js` (new, pure: no DOM, so a Node test runs it), `world/regions.js` (new: the drawing and the motion
  presets; the defaults set here, once).
- **Editor rows:** Global Scene › **Region styles** (default `psel`; the table of styles with swatch, precision chip, used count,
  duplicate, delete: the kit's reorderable list, `LANG_MOTION_MAP.md` §4) and **Style · <name>** with its folds Line (width 0.2-5 cm,
  corner smoothing, colour, opacity, placement, offset, pattern, dash, gap, glow, double), Vertices, Fill (mode, fit, opacity, video
  plays, feather, dim, blend, gradient, pattern, scale) and Motion (Intro, Idle, Focus presets): `pslider`, `pseg`, `psel`, `onOff`.
  Specific Marker › **Shapes** (table; + Polygon, Path, Points, Rectangle; Shape: style, media, default corner; Knot: corner, radius).
  Demo: `{view:"main", scene:"style", poi}` for a style, `{view:"main", poi, cam:"frame"}` for a shape. W's "Capture from Scene /
  Apply to Scene" stay disabled, labelled Unity only.
- **Unity:** none yet. W's help names it: each shape a `SplineContainer` child of the POI, sharp = tangent Linear, smooth = Auto, a
  radius per knot (`SplineData<float>`); the drawing a world mesh or line renderer (guess: `Runtime/UI/World/Regions/`; `10-structure`
  1.5 names only `Markers/` in World today, so it is a structure change for the developer). Glow and gradients are allowed on the wall.

### 1.4 · Markers, point styles, levels and categories
- **W:** `W js/33_markers.js` (268 lines, 28.2 KB): `mkPoint` `:32` (the marker's 24 fields), `D.point_styles` `:56` (glass chip, pin
  dot, medallion, tile, the Playful **Tile disc** `:61`), `pointStyleOf` `:68` (preview › the look's preset › POI › level › default),
  `drawMarker` `:94` (one routine for the wall and the phone), `drawMarkerLabel` `:169`, `markerCanvas` `:209`, `liveMarkers` `:205`.
  The marker's place on the phone: `W js/24_tab_app.js:5` (`lblPos`), `:68-125` (`fitLabels`, `hideCoveredLabels`, `stackPointers`).
- **State:** `D.wall.point_styles`, `D.wall.point_default`, `D.wall.levels`, `D.wall.status_levels`, `D.wall.categories`; per POI
  `world.point_style`, `level`, `status`, `category`, `content`.
- **B counterpart, merged:** `world/markers.js` (54 lines: DOM `.mk` buttons, `placeMarkers`, the Wall switch). Rewritten: the
  markers are W's, drawn on the canvas on the wall and as canvases on the phone; a marker tap goes to On tap (P4.2). The Wall switch
  stays Lab-only. B's pins of Ask about the view (`.cpin`, `world/camera-ask.js`) become the markers' labels (COMPONENT_MAP §2.2, Ask
  about the view composite).
- **Home in B:** `world/markers.js` rewritten; `world/levels.js` (new, small: the levels and what each shows).
- **Editor rows:** Global Scene › **Point styles** (default `psel` + table) and **Point style · <name>** (shape, size 10-60 pt, fill,
  category shows as, rim, rim colour, shadow, icon, icon size, icon line, label, label style, label size 13-20, label face, label
  place, status ring, ring gap, badge, badge size, effect, strength, intro: `pseg`, `pslider`, `onOff`); **Hierarchy Levels** (table:
  P R T M, point style, region style, On tap style, reveal 0-2 s); **Categories** (table). They fill B's existing headings "Marker",
  "Badge", "Outline", "Effects" and "Hierarchy Levels" (`editor/global-tab.js:8`, today headings with no rows). Specific Marker ›
  **1 · Identity** (category, level), **2 · Position** (read only), **3 · Presentation › At rest** (layers, region style, point style,
  content ready / soon, status). Demo: `{view:"main", cam:"wall"}` (W's `pointDemo`, the whole wall), `{view:"main", poi}`.
- **Unity:** `UI/World/Markers/` (`POI_Marker.prefab`, `MarkerView`, `MarkerLayout`, `MarkerHaloEffect`, `MarkerPulseEffect`,
  `MarkerRevealEffect`, `MarkerLeaderLine`), `POI/MarkerVisualSettings`, `MarkerVisualResolver`, `MarkerHierarchyResolver`,
  `CategoryPalette`, `StatusRamp`; the fields in `WallConfigData.marker_*`. W's comments name `_2.2.1`-`_2.2.4` and the ratios
  (`W js/33_markers.js:2-6`, `:40-50`). Named point styles are PROPOSED (decision 6).

### 1.5 · Wall Life (K1-K6)
- **W:** `W js/08_wall_life.js` (218 lines, 16.9 KB: `lifeState` `:14`, `triggerNow` `:46`, `drawRepaint` `:58`, `drawFlat` `:81`,
  `drawHinged` `:95`, `drawAgent` `:119`, `drawParticles` `:146`, `drawGuest` `:166`, `drawLife` `:188`); `W js/22_wall_life_rows.js`
  (87 lines, 8.9 KB); the kinds and triggers `KINDS`, `TRIGS`, `mkContent` (`W js/01_data.js:34-37`).
- **State:** `D.wall.life.{wall[], settings{reduce_motion_state, show_regions}}`, per POI `world.content[]` (kind, anchor, trigger,
  delay, every, reduce, p).
- **B counterpart:** none.
- **Home in B:** `world/wall-life.js` (new; its motion through the motion service, the row's own "under Reduce Motion" kept,
  `LANG_MOTION_MAP.md` §2.2); `editor/wall-life-rows.js` (new).
- **Editor rows:** Global Scene › **Wall Life** (the wall's rows; Settings: under Reduce Motion static / hidden, show regions LAB);
  Specific Marker › **Alive · Wall Life rows** (table; + Add a row from a kind; per row: name, anchor shape, trigger, every from / to,
  delay, reduce; the kind's settings: K1 look, reveal, time, feather, strength; K2 subject, cloth colour, wave, speed, cover; K3 open
  angle, duration, interior, close on unfocus; K4 sprite, size, speed; K5 sprite, count, speed; K6 edge, stay, hide while a card is
  open); **Trigger now** (a button). Demo: `{view:"main", poi, scene:"life", act:"trigger"}`. "Edit prefab", "Export wall canvas",
  "Import wall art" stay disabled, Unity only.
- **Unity:** none yet; W's kinds name the tools (PSD Importer and 2D Animation, ProBuilder, Spline Animate, Particle System, UI Toolkit
  or Rive; Animator triggers, Timeline, `ParticleSystem.Play`, `VideoPlayer.Play`; `W js/20_editor_kit.js:31-35`). Home (guess):
  `Runtime/UI/World/WallLife/`.

### 1.6 · On tap
- **W:** `W js/30_tap.js` (310 lines, 35.5 KB): base elements `D.tap_actions` (`:15`, keys card, model_wall, model_screen, pano,
  then_now, play, map, favourite, ask, navigate, share, tour, quiz; `NEEDS` `:31`, the content rule for "auto"), tag components
  (`:85`: label, chip, card, immersive, panel), action components (`:92`: radial, capsule, in tag, dock, tiles), the six named styles
  (`:100`: Minimal, Radial, Immersive card, Floating panels, Sheet with tiles, Card only), the resolver `tapStyleOf` / `tapLayoutOf`
  (`:118-126`), `tapUI` (`:177`), `tapButtons` (`:168`), `tapAction` (`:263`), `actionView` (`:270`: card, pano, then & now, the 3D
  cube). The placement on the phone and on the wall: `paintTap`, `paintGlue`, `fitInside` (`W js/24_tab_app.js:182-360`, about 25
  KB). CSS: `W css/tap.css` (42 KB), `prem_tap.css` (14 KB), `kids_40_tap.css` (32 KB).
- **State:** `D.wall.on_tap.*`, `D.app.tap.{offscreen, keep_inside, card_yields}`, per POI `on_tap = {style, buttons:{key: show |
  hide}}` (W's `tap_layout` + `over.buttons`; W's `over.{gap, tag, actions, focus}` dropped: plan §2, a POI picks a named style),
  per level `tap_layout`, `ui.tap`.
- **What W's "card" is:** a placeholder (`W js/30_tap.js:283-290`: hero, chip, name, `storyOf(p)`, four grey bars, "THE DETAIL CARD
  (its own Lab) OPENS HERE"). The Story action, the tag itself and the screen card's CTA all route to it. **In the merge, Story is
  `doAction("card", id, "tap")`:** B's card at half, with the shared-element move of the photo (DESIGN_REVIEW X8, Q2).
- **The action views:** card → B's card; pano, then & now, model_wall, model_screen → **P5's components** (their buttons stay in the
  base elements; until P5 a tap shows W's own "coming later" toast, as W does for map, navigate, tour, quiz, share); favourite →
  `P.favourites`; ask → `doAction("ask")` (B); tour → `doAction("tour")` (B: the guide's tour of that place, decision 7); play, map,
  navigate, share, quiz keep W's toast.
- **B counterpart, merged:** the router's action views (`screen/router.js:59-62`, the keys card, tour, ask; its comment `:15-16`
  reserves model_screen, pano, then_now for P4 / P5). B's marker click (`phone/sheet.js:18`) goes through On tap; W's style **Card
  only** is B's behaviour today (the card at once), kept as a named style.
- **Default:** the **Radial** style (call 11), not W's Immersive card (`W js/01_data.js` `D.app.tap.default_layout = "tap_layout_3"`
  changes to the Radial's key).
- **Home in B:** `world/on-tap.js` (new: the catalogue, the resolver, the renderer), `world/on-tap-place.js` (new: on the phone, off
  screen, glued to the wall), `world/on-tap.css` (new, on P3's components: the tag is P3's tile and panel, the buttons P3's icon
  buttons; W's three CSS files are not copied), `editor/on-tap-rows.js` (new).
- **Editor rows:** Global Scene › **On-tap styles** (default `psel`; per style: name, focus, tag, tag place, actions, distance 0-20,
  focus / tag / actions on the wall, distance from the wall 0-40 cm, screen card, ask field), **Base elements** (reorderable list:
  label, show auto / always / off; use the app's buttons, or size, shape, surface), **Tag components** (name, kind, width, picture,
  category, summary, buttons inside), **Action components** (name, kind, at most 1-8, labels); App › **On tap** (off screen pin /
  close / keep, keep inside, card yields); Specific Marker › **On tap** (the style, `psel`; each button show / hide). Demo:
  `{view:"main", poi, tap:{preview:"buttons" | "tag" | "act" | <style>}, cam:"frame"}` (W's `frameForDemo`). Decision: the styles
  defined in Global Scene with the other named styles, the app-wide behaviour in App (W had both in App).
- **Unity:** none yet. The screen parts are UI Toolkit placed by the marker's projection (guess `UI/Screen/OnTap/`, like
  `LocatePin`); the parts glued to the wall (`on_wall`, `depth_cm`) are world parts with the markers (`MarkerLeaderLine` exists for the
  floating panel's line). W's tag colours and glass name `Theme.default.uss` roles (`W js/30_tap.js:37-42`).

### 1.7 · Start
- **W:** `startScreen` `W js/32_design.js:263-273` (about 1 KB: the panorama under a warm shade, "Lisbon · before 1755",
  "TileStories", a tile-row loader, a line of humour, Start); CSS `ds.css` (`.ds-start`, `.ds-hero`, `.ds-tiles`, about 2.7 KB),
  `kids_30_main.css`, `kids_50_flows.css`.
- **State:** `D.app.start.loading_lines`; the copy by audience (`forKids()`).
- **B counterpart:** none (the first pages start at Hello). Sheet `sbs_01`.
- **Home in B:** `screen/start.js` (new; `screenDef("start")`), the app's first screen; next: the first pages if they run, else the
  main screen (W `W js/24_tab_app.js:22-23`, with W's "Onboarding is off: Start opens the camera" notice in the Editor).
- **Editor rows:** App › **Start**: Loading lines (`onOffKey`). Demo `{view:"start"}`.
- **Unity:** `UI/Screen/Onboarding/` (an empty scaffold today). Always dark by rule (`_4.1.7` §5).

### 1.8 · Onboarding, merged with the first pages and Who's exploring
- **W:** `onboardingScreen` `W js/34_profiles.js:179-217` (about 4 KB) with `lookSample` `:167-177`, `audienceExample` `:219-232`,
  the Playful decoration `KF.decorateOnboarding` (`W js/36_kids_flows.js:41-47`, the parallax, Azu's greeting `:16-21`). One scrolling
  page: quick icons (light / dark, language, text), the look (two cards with a sample), who (7-11 | 12+ with one example card), time,
  interests; Let's go / Skip. CSS: `ds.css` (about 13 KB), `kids_50_flows.css` (about 16 KB), `prem_flows.css`.
- **State:** `D.app.onboarding.{on, ask_look, quick, ask_visitors, ask_time, ask_interests, ask_language}` (`ask_look`, `quick` added at
  `W js/34_profiles.js:155`); writes `D.profile.*` (moves to `P.profile.*` through `setProfile`).
- **B counterpart, merged:** the guidance's **First pages** (`guidance/catalog.js:36`: Hello, Who's exploring, the camera, the wall;
  run by `guidance/service.js:378-450`: first launch only, skip, the stand-in camera permission; painted by
  `guidance/present.js:330-391`) and **Who's exploring** (`audiences/audiences.js:53-60`, asked at the start, on the first card or
  never: `D.app.onboarding.askAudience`). Sheets `sbs_01` (S1, S2), issues I8, I18, I20.
- **The merged flow** (DESIGN_REVIEW S1-S2): Start › Hello (B's 3D Azu standing on W's tile hero, B's language segment and progress
  dots) › **Choose** (W's one page: look, who with B's three audiences as W's option cards and the live example, time, interests) ›
  the camera › the wall. The sequence, the launch rules and Skip stay the guidance's; W's `ask_*` say what Choose asks; W's "Show
  onboarding" is the group's On. `askAudience` "start" puts who on Choose; "card" asks it on the first card (B's today).
- **Home in B:** the pages stay in the guidance (`guidance/catalog.js`, `service.js`); their painting moves from
  `guidance/present.js` to `screen/first-pages.js` (new, guess: Editor and painting out of a 785-line module, the plan's ratchet),
  rebuilt on P3's components.
- **Editor rows:** App › **Onboarding**: Show onboarding (`onOffKey`; off hides the rest), Ask the look, Quick icons, Ask who, Ask
  how long, Ask interests, Language icon (each `onOffKey`), Where Who's exploring is asked (`pseg` start / card / never, B's), the
  pages' layout (decision 12). Demo `{view:"start", pages:"choose"}`. The pages' words: Words tab.
- **Unity:** `UI/Screen/Onboarding/` (empty), `UI/Screen/Scanning/` (empty: the camera and "point at the wall" pages). W's parallax
  names its path (`W js/36_kids_flows.js:30-32`: `AttitudeSensor`, a low-pass, a translate per layer; none under Reduce Motion).

### 1.9 · Main AR (the wall's chrome) and Pointing
- **W:** `W js/31_main.js` (165 lines, 18 KB): `D.app.main` and the `BAR` catalogue `:14-34`, `nearPoi` `:37`, `wallAway` `:43`,
  `mainDemo` `:46-52`, `mainChrome` `:56-110` (search pill with voice, filter and gear; category chips; mini-map `:111-121`; Near; the
  action bar or corners; the raised Azu disc; the coach mark), the Editor's `mainBody` `:122-145`, `actionBarBody` `:147-164`;
  Pointing `W js/24_tab_app.js:234-239` (`howFar`, `pointers`), `:518-532` (rows); `paintAR` `W js/24_tab_app.js:29-66`. CSS:
  `tap.css` (about 9 KB), `ds.css` (about 5.5 KB; the disc `:541`, `:613`), `kids_30_main.css` (about 10 KB), `prem_main.css`.
- **State:** `D.app.main.{search, lenses, minimap, near, buttons{arrange, items, azu, explore, profile}, hints{tracking, coach}}`,
  `D.app.pointing.*`, `D.app.tap.offscreen`; `P.prefs.{minimap, labels, pointers}`; `P.profile.interests`; `ui.catFilter`,
  `ui.mapOpen`, `ui.cam`.
- **B counterpart, merged:** the wall screen (router id `card`: the wall with the card sheet) and its loose controls: ✦
  (`world/guide-button.js:30-34`), Azu, the Explore pill (`screen/explore.js:19-20`), the hint (`#hint`). DESIGN_REVIEW S3, S7 (sheets
  `sbs_02`, `sbs_09`, issue I6): W's chrome wins; the action bar is P3's nav bar component (64 / 48 / 13, call 9) with **the ✦ in its
  centre disc, showing Azu's live portrait** (call 11, COMPONENT_MAP decision 5); Azu stands on the wall only during a tour. W's Azu
  button had no handler (`W js/31_main.js`, title "Ask Azu" only): it now opens the ✦ menu.
- **Home in B:** `screen/main.js` (new: the chrome; the router's wall screen, renamed `main`, decision 4), `world/pointing.js` (new:
  off-screen pointers, how far), `editor/app-main.js` (new).
- **Editor rows:** App › **Main AR screen**: search at top / bottom / off, shape pill / bar, voice, filter button, settings gear,
  category filter at filter / search / bottom / off, wall mini-map lost / bottom / top / off, dots on the map, Near search / chip / off;
  › **Action bar**: arrange bar / corners, buttons (a reorderable list of 2-5 from explore, azu, you, tours, play, saved, map,
  settings), Azu mascot / button / off, Explore, You bar / corner / explore; › **Help**: coach mark (a guidance item, §4 row 13),
  hint when the wall is out of view; › **Pointing**: when it leaves the screen pin / close / keep, its pointer, keep others while a
  point is open, point to off / top / all, how many 1-8, pick by, only from level, look, how far off / degrees / metres; › **Label
  colours** (W's per-mode label colours: dropped, the tokens decide; P3). Demos `{view:"main"}`, `{view:"main", cam:"away"}`,
  `{view:"main", act:"coach"}`, `{view:"main", poi, cam:"offscreen"}` (W's `mainDemo` kinds).
- **Unity:** `UI/Screen/Search/` (`SearchUIHost`, `VoiceSearchController`, exist), `UI/Screen/Filter/FilterTrayView` (exists),
  `UI/Screen/Minimap/MinimapView` (exists), `NavBarView` (moving to `Components/`), the bubble component for the coach tip; the screen
  itself new (guess `UI/Screen/Main/`). W: "one UI Toolkit screen over the camera" (`W js/31_main.js:4`), "one ScriptableObject row"
  per bar item (`:23`).

### 1.10 · Explore
- **W:** `exploreScreen(close)` `W js/32_design.js:274-290` (about 2 KB): sections Tours, Games, Moments on the wall, Wall layers
  (from `D.experiences`; Tours capped by the time's `tour_max`; games first for children), a You row when the bar has no You, the
  Playful album door first (`KF.entry`, `W js/36_kids_flows.js:88-94`). **Every row's handler is empty** (`on: () => {}`) but You and
  the album. The Experiences tab (`W js/26_tab_experiences.js`) shows read-only tables.
- **State:** `D.app.explore.{tours, games, moments, layers}`, `D.experiences`.
- **B counterpart, merged:** `screen/explore.js` (31 lines, the non-AR path, §2): the points with a card as rows with a picture
  thumb; a row opens the card at Full. DESIGN_REVIEW S9 (sheet `sbs_06`): W's sections and row component with B's picture thumbs; B's
  points become a **Places** section (COMPONENT_MAP row PROPOSED leading `picture`).
- **Home in B:** `screen/explore.js` rewritten (W's look; the name `exploreScreen` is in both Labs: one function, B's file);
  `editor/app-explore.js` (new; the Experiences tables fold in, decision 11).
- **Editor rows:** App › **Explore**: Places, Tours, Games, Moments on the wall, Wall layers (each `onOffKey`, defaults decision 7);
  the tables of tours, games and moments (read only until their phase). Demo `{view:"explore"}`.
- **Unity:** `UI/Screen/Results/ResultsListView` (exists) for the rows; the routes `Runtime/Circuits/` and `UI/Screen/Circuits/`
  (scaffold); the screen new (guess `UI/Screen/Explore/`).

### 1.11 · Settings
- **W:** `settingsScreen(close)` `W js/34_profiles.js:233-274` (about 5 KB): five areas: **Your visit** (tour for, time, interests),
  **Look and reading** (look, light or dark, text size, language), **On the wall** (mini-map, names, arrows, highlight my interests,
  life on the tiles), **Sound and motion** (sounds, vibration, reduce motion), **Help and about** (see the welcome again, show the
  first tips again, Privacy and About: empty rows). Two columns on a tablet. CSS: `ds.css` (about 4.3 KB), `kids_50_flows.css`.
- **State:** `D.app.settings.{wall, sound, help}` (`W js/34_profiles.js:156`); writes `P.profile.*`, `P.prefs.*`.
- **B counterpart, merged:** the Settings overlay (`phone/settings.js:12-26`: language, audience, time, look, appearance, text,
  motion, feedback; Forget) and Settings › The guide (`world/guide-button.js:111-123`; P2.3a moves it to the voice service's rows,
  `D.app.settings.guide`). DESIGN_REVIEW S8 (sheet `sbs_05`, issue I9): W's five areas win; B's groups become W rows: **The guide**
  (voice, speed, captions, music, the mascot, tips: P2.3's group) as a sixth area, B's feedback as Sounds and Vibration.
- **Home in B:** `phone/settings.js` rewritten; it stays the router's overlay `settings` (decision 3). Its rows are P3's segmented,
  switch and row. Forget clears `P` whole.
- **Editor rows:** App › **Settings and You**: On the wall, Sound and motion, Help and about (each `onOffKey`: the area shown); The
  guide's offer (P2.3a's rows: voice, speed, captions, music, mascot); Language (P2.3a, `D.app.settings.language`). Demo
  `{view:"main", overlay:"settings", scroll:<area>}`.
- **Unity:** `UI/Screen/Cards/CardVisitorSettingsView` (exists: the card's visitor settings, its Language group) grows into the app's
  Settings (guess `UI/Screen/Settings/`). W: "two columns in one ScrollView" (`W js/34_profiles.js:241`).

### 1.12 · You
- **W:** `youScreen(close)` `W js/34_profiles.js:276-299` (about 4.5 KB): a profile card with three stat tiles (found, saved, album),
  a progress line, the saved places (each reopens that place's tap on the wall), Settings and the album rows; Playful words for
  children. CSS `ds.css` (about 4.5 KB), `kids_50_flows.css`.
- **State:** `P.found`, `P.favourites`, the album's count; `P.profile`.
- **B counterpart:** B's Contents (the card's sections with minutes and ticks) is not this screen; B's saved place (`guide/saved-place.js`,
  resume a tour) is another idea with the same word (§4 row 17). DESIGN_REVIEW S10 (sheet `sbs_07`): W's You as it is.
- **Home in B:** `screen/you.js` (new). A saved place's row opens the main screen framed on it (`camTo`) with its tap open.
- **Editor rows:** none of its own in W (You's place in the bar is a Main AR row). Demo `{view:"you"}` from Settings and You.
- **Unity:** `UI/Screen/Gamification/` (empty scaffold, `10-structure` stage 3).

### 1.13 · Coming soon
- **W:** `isSoon(p)` `W js/34_profiles.js:161`, `soonText()` `:162`; the badge on every tap style (`W js/30_tap.js:169`, `:185-187`,
  `:204`), the "What's coming" page (`:273-282`: hero, badge, category, name, Azu's bubble for children, the body, three slots The
  story / Pictures / 3D, Save, Back to the wall); the Editor `W js/24_tab_app.js:504-516`. CSS about 4.3 KB in `ds.css`.
- **State:** `D.app.soon.{adults, children}.{badge, line, body}` (to B's audiences: Family's words and Explorer's; Expert reads
  Explorer's, guess); per POI `content: "soon"`.
- **B counterpart:** none (DESIGN_REVIEW S14: kept from W; sheet `sbs_04`; issue I5 for P4: a sticky foot).
- **Home in B:** the badge and line in `world/on-tap.js`; the page as a **state of the card** (`card/states.js` gains `soon`,
  decision 8), so the place's one page is the card.
- **Editor rows:** On-tap styles › **Coming soon**: Badge, Line, Page text (`kField`, per audience, the profile bar's audience), the
  preview On the wall / What's coming page. Demo `{view:"main", poi:<a soon place>, tap}` and `{view:"main", stop:"half",
  state:"soon"}`.
- **Unity:** the card's state view (COMPONENT_MAP `StateView`).

### 1.14 · The album and the sticker (Playful)
- **W:** `KF` in `W js/36_kids_flows.js` (95 lines, 8 KB): `KF.SETS` `:4-10` (three sets of places), `celebrate` `:53-69` (the
  sticker card, Azu cheering, a vibration; called only from the Editor's preview button, `W js/34_profiles.js:325`), `album(close)`
  `:71-86`, `entry` `:88-94`; the Playful kit `KIDS` (`W js/35_kids_kit.js`, 45 lines: Azu's poses, tile art, row doodles). CSS
  `kids_50_flows.css` (about 11 KB of its 44 KB), `prem_flows.css` (about 5 KB).
- **State:** `P.found` (one set with the found places), the sets (`D.app.album.sets`, guess; W keeps them in code).
- **B counterpart:** none. B's mascot is 3D; W's Playful Azu drawings stay Playful's 2D (DESIGN_REVIEW P9, call 11: the cube face
  is Playful's sticker only).
- **Home in B:** `screen/album.js` (new) and the celebration in it; the sprites in `assets/playful/` (COMPONENT_MAP §7 moves them in
  P3).
- **Editor rows:** App › **Album** (new: on for Playful / every look / off; the sets, a table; Sticker earned and Tile album previews,
  from W's Profiles › Visitors). Demo `{view:"album"}`, `{view:"main", act:"sticker"}`.
- **Unity:** `UI/Screen/Gamification/`; W: "a ScriptableObject list (set → items)" (`W js/36_kids_flows.js:4`), "success haptic + a
  short chime" (`:60`).

### 1.15 · The new demo keys
B's `rowDemos` spec (`editor/demo.js:19-28`: view, stop, block, page, past, wall, tour, dock, intro, scroll, act, wait, ring) gains:
`poi` (a place opened or framed), `cam` (`frame`, `wall`, `away`, `offscreen`: W's `frameForDemo` and `mainDemo`), `tap` (the On
tap preview), `scene` (the Scene view's mode: wall, style, precision, life), `overlay`, `pages`, `state`. Every ported row has a demo;
the self-test's NO DEMO rule holds (`ROW_DEMO_EXEMPT` only for W's three plans with nothing built: Geo-reference, Ambient sound,
Capture & share).

## 2 · The non-AR path (Explore → card, with the guide)
**What exists (B):**
- `cameraOn()` (`screen/explore.js:9`) stands for the phone's camera; the preview bar's Camera / No camera (`LAB.noCamera`) switches.
- Without the camera, Explore is home (`cameraSet`, `:23`), the card opens at Full (`screen/router.js:60`) and closing it goes back to
  Explore (`:33`). The card's tour plays there as on the wall (`PROTOTYPE_STRUCTURE.md` "Every core feature works without the camera").
- With the camera, the wall shows an Explore pill (`:19-20`).
- Test: `tests/test10d.js` (the router and the non-AR path by real taps).

**What is missing:**
1. **The way in from the first launch.** B's camera page has a refuse (`gdCamBack`, `guidance/service.js`), but nothing makes Explore
   home after a refusal or on a phone without AR (`cameraOn()` reads only `LAB.noCamera`). Needed: `cameraOn()` = AR available and
   the permission given (`G.gd.camPerm`), so the refusal leads to Explore.
2. **The guide on Explore.** The ✦ is drawn only on the wall screen (`world/guide-button.js:31`). Without the camera the action bar
   (P4.3) carries the ✦ disc on Explore too, so the guide's menu (a tour, ask, how) is one tap away.
3. **W's look and sections** (§1.10), with Places first without the camera.
4. **A tour from Explore.** A Places row's trailing "tour" (or Tours' rows) runs `doAction("tour", id)`: the card at half and the tour
   (B's). Today only the card opens.
5. **Settings and You without the camera:** the bar reaches them from Explore (W's bar items).
6. **Things that need the wall, said honestly:** Find it on the wall, Ask about the view, Show me where (the Locate pin), Wall Life
   and the On tap styles have nothing to show without the camera. Each is hidden, or says "needs the camera" (decision 7's rule). Today
   `guidance` games check the wall picture (guess: Find it runs on the Lab wall even without the camera).

**The test that proves it** (`tests/test11f.js`, new, in the core set; real clicks, `MUTATE=1`):
- A fresh visitor: Start › Hello › Choose › the camera page › **Not now** → Explore is home, no wall drawn.
- A Places row → the card at Full; the ✦ → Start the tour → a step speaks (`voiceNow()` names its source) → the card's close → back on
  Explore, the history clean.
- The bar's Settings → change the text size → Explore's rows grow (the profile reaches it); Forget → the first launch again.
- With the camera: the wall, the bar's Explore → Explore → a row → the card at half over the wall.
- Each wall-only feature is hidden or labelled without the camera (Find it, Ask about the view, Locate).
- Phone portrait and tablet portrait; once in PT.
- Mutations: `cameraOn()` forced true (the refusal test fails), the ✦ dropped from Explore's bar (the guide test fails), the card's close
  sent to the wall (the history test fails).

## 3 · W's checks
W's net (`W tests/run_checks.py`): build › `regress.py` (168 checks; a report of check name → ok, the Editor's headers and row counts
per tab, the screens) › `compare.py` against `report_baseline.json` › `sweep.py` twice (Premium, then Playful by
`SWEEP_INIT="setProfile('visitors','children')"`) › `unity_lint.py`. W's checks drive W's globals (`ui.appStep`, `renderPhone()`,
`tapState`, `camPoseFor`, `setProfile('visitors', …)`) and assert on the DOM and the state, never on pixels; almost none use real
input. So **nothing is copied: each kept check is rewritten in B's form** (`tests/pw.js`, `LAB.run`, `ok(name, cond)`, real clicks where
a visitor would act, B's profile names), in the file of the area it guards.

| W checks (`regress.py` lines) | What they assert | Count | Verdict | Into |
|---|---|---|---|---|
| `:30`, `:187`, `:234`, `:235`, `:274`, the tabs' headers and row counts (`:29-31`) | sections start collapsed, App numbered 0-7, the App tab opens on Profiles then Design system, titles stick | 5 + record | **DROP**: W's Editor mechanics; B's accordion, `tools/review/inventory.py` and the self-test cover the intent | -- |
| `:258`, `:259` | every section has a demo; a click inside puts the phone on it | 2 | **MERGE** | `test9n` (every row's demo), `test10k` |
| `:125` ×4, `:154`, `:155` | four devices, click again turns, no side panel | 6 | **MERGE** | `test10e` |
| `:33-38` (screens record), `:206`, `:207`, `:209` | the wall views draw; the room fills the screen; the tablet's unit is 1.2× the phone's; from the side the needle stands on the marker | 3 + record | **PORT** | `test11a` (the wall) |
| `:126`, `:281`, `:287` | unproject inverts the projection; corner smoothing rounds an outline and a sampled one | 3 | **PORT** (Node, no browser: pure functions) | `test11b` |
| `:45`, `:46`, `:48`, `:49`, `:51`, `:52`, `:280`, `:283`, `:284`, `:288`, `:289` | nine region presets, precision in cm, six fill modes, focus presets, levels' layers, categories editable, every style has a demo shape, brackets and spotlight, Point styles preview on the wall, ranges are sliders | 11 | **PORT** | `test11a` |
| `:277`-`:279`, `:282`, `:285`, `:286`, `:156`, `:157` | point styles and their default; levels pick them; markers drawn as canvases; the wall ink the same in both modes; status marks never by colour alone; the label past its marker; a level with no style and a region with no style use the defaults | 8 | **PORT** | `test11a` |
| `:59`, `:61`, `:63` | draw a polygon by clicks; Undo removes it; a shape's media | 3 | **PORT** (`:61` uses B's Undo, `test10b`'s pattern) | `test11a` |
| `:64`, `:114`, `:94` pano / then_now / model_wall | a model's moments; then & now uses the castle's photo; three action views | 5 | **to P5** with the media components | P5's test |
| `:145` | each POI uses its own photo or tile crop | 1 | **PORT** with the points' media | `test11a` |
| `:70`, `:71`, `:73`, `:85`-`:88`, `:91` ×5, `:94` card, `:97`, `:101`, `:103`, `:105`, `:120`, `:159`, `:160`, `:163`, `:164`, `:173`, `:177`, `:181`, `:182`, `:184`, `:185`, `:200`-`:203`, `:230`, `:232`, `:272`, `:333` | On tap: the default style, focus and deselect, levels pick a style, radial's 4 + more, every style renders, the card view, favourite, the demo finger, one fold a style, buttons from content, a POI hides a button, distance, tag without picture, the galleries and previews, glued panels, tiles frame the POI, labels toggles, the immersive card's Story first | 38 | **PORT** (`:94` card becomes: Story opens B's card at half) | `test11c` |
| `:158` | a POI's field override (gap 6, the rest inherited) | 1 | **DROP**: plan §2, a POI picks a named style; replaced by "a POI's style pick and button hide" | `test11c` |
| `:116`, `:117`, `:128`, `:133`, `:136` | off screen a pin, inside the phone; floating panels glued, moving with the wall, parallax from the side | 5 | **PORT** | `test11c` |
| `:335`, `:338`, `:340` | Coming soon: marked, the badge and the honest line per audience, the page with Save, every style shows the badge | 3 | **PORT** | `test11c` |
| `:76`, `:78` | the six kinds present; shutters open on focus | 2 | **PORT**, plus every kind's trigger and its Reduce Motion row | `test11g` |
| `:83`, `:143`, `:166`, `:168`, `:224` | the edge arrow; pointing off / best 1 / all; how far in m and degrees; Pointing under Main AR | 5 | **PORT** | `test11e` |
| `:214`-`:223`, `:229`, `:271`, `:299`, `:307`, `:331`, `:332` | Main AR: calm defaults, the filter, every part on and off, the coach mark and its end, a category dims the others, the mini-map follows, out of view, corners layout, inside every device, the state demos, Quick shows the top levels, a hidden place is not tappable, the bar 2-5, Settings off the bar while the gear shows | 16 | **PORT** (the coach mark checks through the guidance item, §4 row 13) | `test11e` |
| `:107`, `:301` | Explore lists tours, games, moments; children: the mascot's coach line, games first | 2 | **MERGE** with the non-AR path | `test10d`, `test11f` |
| `:273`, `:315`, `:319`, `:255` | onboarding off: Start opens the camera; the look first, then 7-11 / 12+ with an example, then time and interests; a tap restyles the page; the screens use the kit | 4 | **PORT** | `test11h` |
| `:302`, `:308`, `:110`, `:292`, `:312`, `:314`, `:300` | onboarding sets the profile; a phone choice refreshes the Editor's profile; Kids opens Playful; the profile bar's segments; card text by time and audience | 7 | **MERGE** | `test10j` (the bar, Settings), `test10i` (resolution), `test8l` (per-audience words) |
| `:303`, `:309`, `:322`-`:324`, `:327` | Settings changes everything; the visitor's dark leaves the app's default; five areas; areas switched off by the Editor; prefs apply at once; a switch changes the phone | 6 | **MERGE** `:303`, `:309` into `test10j` / `test10h`; **PORT** the rest | `test11i` |
| `:328` | You: the counts and the saved places | 1 | **PORT** (not B's saved place) | `test11i` |
| `:147`, `:305` | the config.json preview carries On tap and the profiles | 2 | **PORT** with B's JSON preview (`editor/json.js`) | `test11a` |
| `:298` | undo keeps the views | 1 | **DROP**: W's views were Proxies over `D`; B has none (`test10b` covers Undo) | -- |
| `:190`-`:198`, `:293`-`:297` | W's two designs and per-look token edits (light / dark design pairs, scope marks, back to base) | 12 | **DROP**: P1b replaced them with one token table and one mode (`test10g`, `test10h`) | -- |
| `:239`, `:240`, `:242`, `:243`, `:246`, `:247`, `:249`, `:250`, `:253`, `:254`, `:264`, `:268`, `:269`, `:210`, `:267` | tokens reach the components; the kit pages; nav bar and sheet; controls respond; nothing under 13 pt; 48 / 32 pt; the raised disc; no monospace; solid glass | 15 | **to P3** (the registry's component test and the reach test) | P3.2's tests |
| `:262`, `:266`, `:270`, `:304` | the faces embedded; the accent a closed list; light the default mode; the Playful face embedded | 4 | **MERGE** | `test10g`, `test10h` |

**The sweep** (`W tests/sweep.py`, 82 lines): for every device × On tap style × 80 poses (5 × 4 screen places, 2 distances, 2
tilts), plus 40 side views, 80 poses with big markers and the three off-screen behaviours, it checks six rules: R1 every part inside
the screen; R2 the tag never covers the point; R3 buttons overlap each other or the tag by at most 20 %; R4 a small button never
covers the point; R5 the screen card hides no tag or button; R6 the screen card never covers the point. About 2,640 poses a run, run
twice. **PORT** as `tests/test11d*.js`, one file per device (B's 300 s rule), in the **full tier only** (the feature tier of P4.2 runs a
sample: one pose cell per rule); its pose code is reused through `page.evaluate` on B's On tap layer; the two runs are Explorer
(Premium) and Family (Playful). A per-cell count that may only go down stands in for W's "every cell clean" if a cell is red at the
port (guess: W's report was clean).

**The rest of W's net:**
- `compare.py` (a check renamed or missing fails): **MERGE** into the runner: `tests_baseline.json` gains each file's check names
  (today only counts), so a lost check is caught.
- `unity_lint.py`: **already ported** (P0: `tools/unity_lint.py`, `tools/unity_lint_ratchet.json`). New CSS files are strict, so the
  ported On tap and screen CSS must be clean (W's `kids_*` and `prem_*` were strict; `ds.css` and `tap.css` carried counts, and they are
  not copied).
- `tools/review/`: `inventory.py`, `section_shots.py`, `state_shots.py` already ported (P1a.2, `tools/review/labpage.py`). P4 adds
  its states (start, choose, main, main_coach, main_away, tapped per style, explore, settings, you, album, soon). `fitcheck.py`
  **MERGE** into `tests/g15lib.js` (inside the phone, the 48 pt targets); `probe.py`, `AGENT_PROMPT.md`, `BRIEF_v20_example.md`
  **DROP** (`labpage.py` and B's briefs).

**Counts** (from the table): port 109 (into 9 new files `test11a`-`test11i`, plus the sweep's `test11d`), merge 23, to P3 15, to P5
5, drop 19: 171 by the rows, against W's 168 (a few checks are counted in two groups; guess, not reconciled one by one).

## 4 · Collisions: one owner each

| # | Thing | W has | B has | The one owner | By |
|---|---|---|---|---|---|
| 1 | **Settings** | a screen of five areas (`W js/34_profiles.js:233`) | an overlay (`phone/settings.js`) + The guide (`world/guide-button.js:111`) | **W's five areas plus The guide, as B's overlay** `settings` (one Settings from the gear, the bar, the ✦ menu and the card); `D.app.settings` W's shape with P2.3's `.guide` and `.language` | call 7, call 12, DESIGN_REVIEW S8 |
| 2 | **The visitor's profile** | `D.profile`, `setProfile` (`W js/34_profiles.js:110`), its profile bar | `P.profile`, `setProfile` (`core/profile.js:65`), the bar of 7 | **B's** (done in P1b); W's interests and prefs join `P.profile.interests`, `P.prefs`; W's bar and `setProfile` are not ported | THEME_MAP §3 |
| 3 | **Language** | `D.profile.language`, read by nothing | `P.lang`, `L()`, `TXT()`; the language service in P2.3a | **The language service** (`P.profile.lang`, call 13); every W word a words key in EN and PT | call 13 |
| 4 | **Motion** | `reducedMotion()` (`W js/32_design.js:41`), `D.test.reduce_motion`, `prefs.motion` | `reduceMotion()`, the motion service in P2.3b | **The motion service**; W's three switches gone; Wall Life's per-row "under Reduce Motion" stays (`LANG_MOTION_MAP.md` §2.2) | call 13 |
| 5 | **"Dock"** | an On tap action component kind `dock` (`W js/30_tap.js:92`) and the main screen's bar `.mbar` | the Guide Dock (`guide/dock.js`) | **The Guide Dock keeps the word.** W's bar is "the action bar" (P3's nav bar component); W's action component `dock` is renamed **`strip`** (guess on the word; no alias) | plan §1 (no aliases) |
| 6 | **The centre disc and Azu** | the raised Azu disc in the bar, no handler | the ✦ guide button, Azu on the wall | **The ✦ component in the bar's centre disc, with Azu's live portrait; it opens the ✦ menu.** Azu on the wall only during a tour. W's "Azu: mascot / button / off" row stays | call 11, COMPONENT_MAP decision 5 |
| 7 | **The card's opening** | a placeholder action view | `doAction("card", id, why)` from a marker, Explore, the guide | **B's `doAction("card")`, the one way**: from On tap's Story (why `tap`, at half, with the shared element), Explore (`explore`, at Full), the guide, You's places; a marker tap goes to On tap first (Radial), "Card only" keeps B's direct way | call 11, DESIGN_REVIEW Q2 |
| 8 | **Onboarding** | one page (`W js/34_profiles.js:179`) | the First pages and Who's exploring | **The guidance's First pages run the flow** (launch, order, skip); W's page is the Choose page; `D.app.onboarding` holds both Labs' asks | §1.8, DESIGN_REVIEW S1-S2 |
| 9 | **Explore** | a menu with empty rows | the non-AR path | **B's `screen/explore.js`, W's look** and sections, Places first | §1.10, §2 |
| 10 | **The wall and its points** | the panorama, `D.pois` in wall px with shapes and On tap | two pictures, `D.wall.wallPois` in u / v, `POINTS` (the cards) | **W's panorama and one list `D.wall.pois`** (Unity's `WallConfigData.pois`); B's fields join each point; B's pictures are Lab walls; the cards stay `POINTS` → `D.poi` | plan §1 ("W's app is ported: the wall"), decision 1 |
| 11 | **The camera** | `ui.cam`, a 3D pose | `ui.camX/camY/camZoom`, a picture's pan | **W's camera** (`world/camera.js`); B's seven readers move to its API | plan §1 |
| 12 | **Undo** | a JSON snapshot of all of `D` before each field (`W js/03_state.js:7`) | `core/undo.js` at the Editor's one write point | **B's** (the same idea, one write point) | P1a.1 |
| 13 | **The coach mark and first tips** | the coach mark (`W js/31_main.js`, `ui.coachDone`), "Show the first tips again" | the guidance's tips said by the guide (`editor/global-tab.js`: "Onboarding hints … now said by the guide") | **The guidance**: the coach mark is a guidance item (place: the main screen, once, its bubble W's coach tip with Azu's head); "Show the first tips again" resets the guidance's memory | B's guidance rounds; COMPONENT_MAP row 17 |
| 14 | **The Editor kit** | `fold`, `row`, `fSelect`, `fRange`, `fToggle`, the Prefab-style override marks | `editor/kit.js` (`fo`, `row`, `pseg`, `psel`, `pslider`, `onOffKey`, `kField`) | **B's kit**; the override marks only where Unity has the idea (a look over Premium); W's per-POI On tap overrides become a style pick | plan §2 "Define, assign, place" |
| 15 | **Sound and haptics** | `prefs.sound`, `prefs.haptics`, `D.app.settings.sound` | `phone/feedback.js` (`D.app.cues`, `P.vis.sounds`, `P.vis.vibration`) | **B's `feedback()`** (the plan's Sound and haptics service); the visitor's two switches `P.prefs.sound`, `P.prefs.haptics`; defaults haptics on, sounds follow the silent switch, music off | call 11 |
| 16 | **"Lens"** | the main screen's category filter (`ui.lens`) | See it as, the card's topics (`audiences/lenses.js`, `P.lens`) | **B keeps "lens"**; W's is renamed the **category filter** (`ui.catFilter`) | -- |
| 17 | **"Saved"** | saved places = favourites (`tapState.favs`, a heart) | the saved place = where a tour resumes (`guide/saved-place.js`) | **Both stay, named apart:** W's `P.favourites` ("Saved" on the phone), B's saved place unchanged | -- |
| 18 | **Global names** | `renderPhone`, `setProfile`, `exploreScreen`, `row`, `fit`, `draw`, `DEVICES`, `$`, `h`, `.row`, `.tag`, `.sel`, `--acc`… (one scope) | the same names for other things (`renderPhone`, `setProfile`, `exploreScreen`, `row`, `DEVICES`) | **B's names win**; nothing of W is pasted, so W's names enter only as rebuilt functions with B's prefixes (`cam*`, `tap*`, `wall*`) | plan §1 |
| 19 | **Sizes** | the nav bar 64, disc 48, labels 13 pt, close 32 | `CardTokens.uss` 62 / 40 / 11 / 36 | the rule decides (13 pt floor, 48 targets: W's); P3 settles it before P4 | call 9 |
| 20 | **Dark** | W's warm layered dark, Playful's navy | B's cool dark (being replaced) | W's (P3.1) | call 10 |

## 5 · The order of work
Each round ends green on its feature tests, with its captures of the profile matrix (Premium / Playful × light / dark × text L; phone
and tablet, portrait and landscape: landscape matters here, W's screens have it), its Editor rows with demos, and its words in EN and
PT. File sizes are W's source being ported (guess for the result, which is smaller on P3's components).

| Round | What | New files | Touched | Tests | Needs first |
|---|---|---|---|---|---|
| **P4.1 · The wall and the camera** | the camera and the world layer (§1.1); the canvas wall and one sleeping frame loop, the panorama in `assets/` (§1.2); geometry and regions (§1.3); markers, levels, categories (§1.4); the Scene view with drawing and the Style / Precision modes; `D.wall.pois` with B's points merged; B's seven camera readers moved | about 11: `world/camera.js` (from 7 KB), `world/geometry.js` (6 KB), `world/regions.js` (18 KB), `world/levels.js` (2 KB), `world/world.css`, `editor/scene.js` (12 KB), `editor/scene-input.js` (9 KB), `editor/world-rows.js` (20 KB: Wall, Categories, Point styles, Region styles, Levels), `editor/marker-world.js` (10 KB), 2 tests | about 16: `world/wall.js`, `world/markers.js` (28 KB), `screen/device.js`, `core/state.js`, `world/camera-ask.js`, `agent/agent.js`, `agent/scenes.js`, `guidance/scenes.js`, `guidance/editor.js`, `guide/tour-end.js`, `editor/global-tab.js`, `editor/marker-tab.js`, `editor/demo.js` (the new keys), `build.py`, STATE_MAP, PROTOTYPE_STRUCTURE | `test11a` (browser), `test11b` (Node); B's tests that read the wall (Find it, Ask about the view, the tour's end: grep `camX`, `wallPois`) run alone | P2.3b (motion). Not P3: the wall draws on a canvas from the tokens (decision 9) |
| **P4.2 · On tap** | the catalogue and the resolver (named styles only), the renderer, the placement on the phone, off screen and glued to the wall (§1.6); Story → B's card at half with the shared element; the other actions' keys; favourites; Coming soon's badge and the card's `soon` state (§1.13); the Radial default | about 7: `world/on-tap.js` (from 35 KB), `world/on-tap-place.js` (from 25 KB), `world/on-tap.css`, `editor/on-tap-rows.js` (12 KB), `test11c`, `test11d` ×4 (the sweep per device) | about 10: `screen/router.js` (the action keys), `phone/sheet.js` (the marker's tap), `card/states.js`, `card/page-open.js` or `card/hero.js` (the shared element), `world/markers.js`, `core/state.js`, `core/words.js`, `editor/global-tab.js`, `editor/marker-tab.js`, docs | `test11c`; the sweep's sample (its full run in the full tier) | P4.1; P3.2 (tile, panel, icon button, badge), P3.3 (the card's sheet) |
| **P4.3 · Main AR, Explore, Wall Life** | the main screen's chrome and the action bar with the ✦ disc (§1.9); Pointing; the coach mark as a guidance item; the router's wall screen renamed `main`; Explore rewritten with Places and the bar on it (§1.10); the non-AR path's missing parts (§2); Wall Life (§1.5) | about 9: `screen/main.js` (from 18 KB), `screen/main.css`, `world/pointing.js` (5 KB), `world/wall-life.js` (17 KB), `editor/app-main.js` (8 KB), `editor/app-explore.js` (3 KB), `editor/wall-life-rows.js` (9 KB), `test11e`, `test11f`, `test11g` | about 14: `screen/router.js`, `screen/explore.js`, `world/guide-button.js`, `guidance/catalog.js`, `guidance/present.js`, `guidance/service.js` (`cameraOn` and the refusal), `phone/sheet.js`, `phone/shell.js`, every `goScreen("card")` caller and test (the rename, decision 4: about 20 test files touched by a search and replace, guess), `core/words.js`, docs | `test11e`, `test11f` (core), `test11g`; `test10d` and `test10e` again | P4.2; P3.4 (the ✦ component, the bubble) |
| **P4.4 · First launch, Settings, You, the album** | Start (§1.7); the first pages with the Choose page (§1.8); Settings rewritten in five areas plus The guide (§1.11); You (§1.12); the album and the sticker (§1.14); `P.prefs`, `P.favourites`, `P.found`; Forget clears all | about 9: `screen/start.js`, `screen/first-pages.js` (from `guidance/present.js:330-391`), `screen/you.js`, `screen/album.js`, `editor/app-start.js` (Start, Onboarding rows), `editor/app-you.js` (Settings and You, Album rows; joins P2.3a's Settings section), `test11h`, `test11i`, the album's sprites | about 10: `phone/settings.js` (rewritten), `guidance/catalog.js`, `guidance/service.js`, `guidance/present.js`, `audiences/audiences.js` (Who's exploring onto Choose), `core/profile.js` (`profileForget`), `core/state.js`, `core/words.js`, `editor/app-tab.js`, docs | `test11h`, `test11i`; `test10j` again; then **CORE** (the screens are shared ground) | P4.3; P2.3a (Settings' guide group, the language) |

**In all (guess):** about 36 new modules and tests plus 9 test files, about 45 files touched (some in two rounds), four rounds. The
words: about 250 W strings written in EN and PT over the four rounds (no W string is in PT today).

**What can run alongside each round safely** (one builder in `src/` at a time; `look-for-safe-parallel-work`):
- the core or full tier on a `git worktree` of `master` (P4.1's start is a good full run: the last full ran before P2);
- the **media map** (P5, being written now) and the **P6 plan** for the blocks, read only;
- **voicebench**: the lines P4 adds to the voice registry (the coach mark said by the guide, the Choose page, the album's cheer) are
  rendered for both Azure sets with `render.py` after each round, outside `src/` (`VOICE_MAP.md` §5);
- the **hero depth layers** (call 11, X11) cut in an image tool, into `assets/`, the developer's choice of places;
- the **panorama and W's pictures as files** (`W media/*.txt` data URIs → `assets/wall/`) can be made before P4.1, outside `src/`
  (a script in the scratch folder), so P4.1 starts with them.

**What P4 does not do:** the media components (P5: pano, then & now, 3D on the card, on the AR screen and on the wall); the blocks
(P6); the token Worker (after the merge); Geo-reference, Ambient sound, Capture & share (W's plans with nothing built: they stay
planned rows); carrying anything into Unity.

## 6 · Open decisions
Each is a default for an Editor option, with a recommendation; the other options stay in the Editor (framework completeness).

1. **Which wall the Lab opens on.** W's Grande Panorama (W's six places, the regions, the levels) or B's Ribeira painting (the card's
   own picture, six points, the guide's games tuned to it). **Recommended: the panorama is the wall** (the plan ports W's wall), and
   the Ribeira Palace is placed on it as a place with B's card (guess: the panorama shows the palace; if it does not, it stands at the
   panorama's riverside as the Lab's sample); the Ribeira painting and the Belém photo stay **Lab walls** under Preview & Test
   (`LAB.wall`). Cost: the guide's wall games (Find it, Ask about the view, nearby) are re-tuned to the panorama's places in P4.1.
2. **The card's opening stop from On tap's Story.** Half (the wall stays in view, DESIGN_REVIEW Q2), Peek, or Full. **Recommended:
   Half,** with the photo's shared-element move; B's Peek stays for the "Card only" style, where the card opens at once.
3. **Settings: an overlay sheet or a screen.** **Recommended: the overlay** (B's), drawn as W's sheet with W's five areas: one
   Settings reached from the gear, the bar, the ✦ menu and the card, and Back closes it. A screen would leave the card's Settings to
   be a second one.
4. **The wall screen's name in the router.** Today `card` (the wall with the card sheet). **Recommended: rename it `main`** in P4.3
   (W's and the Editor's "Main AR screen"), no alias, with the tests' calls changed in the same round. Keeping `card` makes every
   main-screen row and test read as the card's.
5. **W's Wall, Style, Precision and Life views.** B has one stage, the phone. **Recommended: a Phone | Scene switch over the stage**
   (`LAB.screen`, which exists), the Scene being W's Wall view (Unity's Scene view) with its drawing tools; Style, Precision and Life
   are the Scene's modes, opened by their folds' demos. All of it Lab-only (the Editor), so nothing of it is ported to Unity.
6. **Point styles: named presets or one marker per wall.** Unity's `WallConfigData` has one set of marker fields per wall; W has
   five named point styles that levels and places pick. **Recommended: W's named styles** (define, assign, place), proposed to Unity
   as a list of `MarkerVisualSettings` presets with a default; Playful's look picks the Tile disc.
7. **Explore's sections, and what has nothing behind it yet.** **Recommended defaults:** Places **on** (first without the camera);
   Tours **on**, listing the wall's routes first ("A tour of the wall", round P10.0, `world/wall-route.js`), then B's guided tour of each place (it runs); Games and Moments **off** until they open something (W's rows were
   empty); Wall layers **off** (W's). A wall-only feature without the camera is **hidden** (not shown with "needs the camera").
8. **Coming soon's page: a state of the card or a page of its own.** **Recommended: a state of the card** (`card/states.js`: the hero,
   the badge, what is on its way, Save), so a place has one page; W's page is the look of that state.
9. **P4.1 before P3?** The wall, the camera, the regions and the markers draw on a canvas and need only the tokens and the motion
   service. **Recommended: keep the plan's order** (P3, then P4.1), unless the developer wants to see the wall sooner: then P4.1 can
   run right after P2.3b, and the markers' labels are restyled in P3.
10. **The search field on the main screen.** W's pill searches places (inert in W); its children's placeholder says "or ask Azu".
    **Recommended: one field** that finds a place first (Unity's `POISearchIndex`) and hands any other question to Ask (B's
    `guide/ask.js`); Editor option "Search: places / places and questions" (default places and questions).
11. **W's Experiences and Decisions tabs.** **Recommended:** the Experiences tables join App › Explore; the Decisions tab is dropped
    (decisions live in the docs: this map, `AUDIT_decisions/_index.md`).
12. **The Choose page: one page or one question per page.** W asks look, who, time and interests on one page with a live example; B
    asks one calm question. **Recommended: one page** (W's, DESIGN_REVIEW S2), with "one question per page" kept as an Editor option.
13. **The album.** W's sticker only ever showed from an Editor button. **Recommended:** a place counts as found when its card opens;
    the sticker shows once per new find; the album **on for Playful** (default), with "every look" and "off" as options.

## 7 · What blocks P4
- **P2.3a and P2.3b** (the language service, the App tab's Settings section, the motion service): W's screens need them for their
  words, their Settings rows and their reduced motion.
- **P3** (the registry, the card's chrome, the ✦ component, the dock): every W screen is rebuilt on its components; P3's call 9 sizes
  and call 10's dark come first.
- **The developer's decisions** 1 (the wall) and 4 (the rename) before P4.1 and P4.3; the others can be settled in their round's brief.
- Nothing else found. The router, the devices, the capture tools and the Unity lint are in place (P0, P1a.2).

## 8 · System vs content: every app-state surface (round L2)

**The rule:** what the app or the phone says about itself (the network, the downloads, AR and the wall's tracking, a missing sensor) is
the **system** family: a notice in the system dock under the search (or over the bar), one solid look, never glass, no Azu, no tilt, no
role colour (`components/messages.js` `sysNotice`, form `system`; the order `SYS_ORDER`). What the guide offers or says is **content**
(Azu's toast or bubble). The phone's own permission and share dialogs stay **native**: the app shows its reason before the first one
(the permission texts, M2). One surface, one family; never both.

| Surface | Family · form | Lab home | Unity path |
|---|---|---|---|
| Offline (banner, then the mark) · slow network · back online (and what was sent) | system · notice (warn, ok) | `services/network.js` | `SystemNoticeDock` + a `ToastView` with the system class (Services.Ui, M2); `Application.internetReachability` (Native) |
| A feature that needs the network said offline (Ask, the live voice, a link) | system · notice (warn) | `services/network.js` `netSay`, the offline forms (`NET_FEATURES`) | the same dock; `OfflineFormRegistry` (Services, M2) |
| The visit pack offer (download before the visit) | system · notice (info, its buttons) | `services/packs.js` | the same dock; Addressables download (M2) |
| A phone without AR: the flat wall's mark | system · mark (info, compact) | `screen/main.js` `mainHintHtml` | the same dock; `ARSession.state` Unsupported (Native, M2/M3) |
| The wall out of view (point your phone at the tiles) | system · notice (info) | `screen/main.js` | the same dock; the tracking states (M3: localising, limited, lost, relocalising) |
| AR tracking states | system · notice (planned) | none yet (M3) | the same dock (M3) |
| The microphone or the camera cannot be used | chrome · the field's own line (`find_mic_none`, `guide_no_mic`) | `world/find.js`, `guide/ask.js` | the field's help label (Services.Ui) |
| Permission to use the camera, the microphone, the location | native · the phone's dialog, after the app's reason | the Lab's browser prompts | `Permission.RequestUserPermission` (Android), the reason text in the string table (M2) |
| Share a keepsake | native · the share sheet | `screen/capture.js` | Android share intent (Native plugin, M11) |
| Consent to the metrics | system · its own plain sheet (Yes = No, nothing ticked, no Azu) | `feedback/feedback.js` `fbConsentShow` | the consent screen (AppShell, M2) |
| The guide's offers (the welcome's doors, the ambient offer, Play, a story here, a route's offer) | content · Azu's toast (the Stop toast's Message) | `world/wall-welcome.js`, `world/route-ambient.js`, `world/wall-quest.js`, `world/story-show.js` | the guide's toast by the mascot (Guide, M5) |
| Downloads' state in Settings | chrome · a Settings row | `phone/settings.js`, `services/packs.js` | Settings view (AppShell, M2) |
| New visitor in Settings (Help and about's end) | chrome · a Settings row, then one confirm in place (Start again · Cancel), then a done line | `services/slices.js` | Settings view (AppShell, M2a: New visitor / Forget over SaveSliceRegistry) |

## 9 · The four formats (round L2e)

One layout rule set on tokens: the screen's size picks the format (`core/theme.js` `formatOf`: a shortest side of 600 or more is a tablet;
wider than tall is landscape); the root carries `ts-fmt-phone-p | phone-l | tablet-p | tablet-l` (and `ts-fmt-land`, `ts-fmt-wide`);
`screen/formats.css` lays the shell out on the format's tokens (`--ts-fmt-column`, `-side-sheet`, `-bar-max`, `-col`, `-search`) and the
device's safe area (`--ts-safe-*`). Unity: `FormatRule` sets the same classes on the root (USS has no media query), `SafeAreaHelper` pads.

| Screen | Phone portrait | Phone landscape | Tablet portrait | Tablet landscape |
|---|---|---|---|---|
| Start | base: the words on a band of the page's ground at the foot, the picture clear above | designed: the words left, the loader row and Start right, on one line at the foot | designed: the reading column, the type at 1.4 | designed: the words left, Start right, the type at 1.4 |
| The first pages, Who's exploring | base: on the entry's backdrop (Hello and the camera a clear band of the wall's picture, Choose and Who's exploring the picture faint) | designed: split at the foot, the band shorter | designed: the reading column, the foot at the search's width | designed: split at the foot |
| The camera ask and its refusal | base | designed (the pages' split) | designed | designed |
| The consent, the guardian, the assent, the privacy sheet | base: a page of its own on the entry's backdrop, the words then the foot | designed: the words left (they scroll), the foot right | designed: the reading column | designed: the words left, the foot right |
| The wall: search, notices, mini-map, zoom | base | designed: the search compact at the leading edge, the dock under it | designed: the search and the dock at 480 | designed |
| The action bar and the ✦ | base | designed: a rail on the trailing edge, the ✦ in its middle | designed: centred at 560 | designed: centred at 560 |
| The card | base: a bottom sheet | designed: the side sheet (360) | designed: a centred sheet in the column (640) | designed: the side sheet (440) |
| Explore | base | designed: sections in 2 columns | designed: 2 columns | designed: 3 columns |
| You | base | designed: 2 columns | designed: 2 columns | designed: 3 columns |
| Settings, Help and about | base | designed: a centred sheet (560) | designed: a centred sheet at the controls' width (560), one column | designed: the same |
| The notices dock | base | designed: under the search, its width | designed | designed |
| The Mini player | base | designed: the leading corner (the rail is the trailing edge) | designed: centred at the search's width | designed |
