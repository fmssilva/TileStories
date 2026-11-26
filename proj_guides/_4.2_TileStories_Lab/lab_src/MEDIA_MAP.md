# The Media Map: every 3D, 360, compare and gallery path, and one component per medium

Version 0. **Audited at commit `73b2614`** ("Brief the parallel screens and media maps in the worker guide"). B's code was read from
`git archive 73b2614`, not from the working tree, where the P2.1 + P2.2 builder is changing `src/`. The mascot's GLBs
(`assets/mascot/`, not committed) were read on this computer. W is the frozen World Editor Lab (`_archive/_4.1.2_Prototype/lab_src`, v20.1).
Unity was read on disk (`TileStories/Assets/Framework/Runtime/`, read only). Nothing was run: no browser, no tests, no captures.

This is the same kind of map as `VOICE_MAP.md`, for the media. Merge P5 (`_4.2_Lab_Merge_Plan.md` §2 "Media", §3 the P5 row, §5
call 11) builds from it. Names: **B** = this Lab, **W** = the World Editor Lab. "(guess)" marks a judgement that was not measured.
**PROPOSED** = a new option or a Unity change for the developer to approve. References are `src/<path>:<line>` (B at `73b2614`),
`js/<file>:<line>` (W) and `Runtime/<path>` (Unity).

## 0 · Summary
- **Neither Lab draws real 3D or a real 360 today.** Both are mock-ups:
  - B's 3D Model is a picture whose `background-position` moves with a drag (`src/card/elements.js:35`, `card/interactions.js:6`); its
    360 is a picture strip dragged sideways (`:36`, `:7`). B's only real 3D is the mascot (`mascot/azu3d.js`, three.js r160).
  - W's 3D is a CSS cube (`preserve-3d`, `rotateY`, `css/tap.css:100-102`) that cannot be dragged; its 360 is the same kind of
    strip; its Then & now is a `clip-path` wipe. The cube and the wipe are **Browser-only** (W's own Unity lint flags them).
- **Unity already has the real thing,** in the card: `model_3d` (`ModelTurntableBlockView`, `TurntableRule`, `ModelFitRule`),
  `panorama_360` (`PanoramaBlockView`, an inside-out sphere, `PanoramaViewRule`, gyro by `PanoramaGyroRule`), both drawn on demand
  into a 512² RenderTexture by one `CardPreviewStage`; `before_after` (`BeforeAfterBlockView`, an `overflow: hidden` clip); `gallery`
  (`GalleryBlockView`, `PictureViewer`); and on the wall `place_in_ar` (`ArPlacementService`, `ArPlacementRule`). Its hosts are the
  block's **Display** modes: inline, expandable, takeover (full screen).
- **So P5 ports Unity's design into the Lab, on W's look,** and adds what neither has: the same 3D configuration on the wall
  (W's "3D here"), Then & now on the wall (Design Review X14), the lost building rising (X13), hero depth layers (X11) and Azu's
  portrait in the bar's disc (X6 b), per plan call 11.
- **The one rule:** one **stage** (`src/media/stage.js`, Unity's `CardPreviewStage`): one three.js renderer for the whole page, one
  parse per model, a canvas per host, drawn on demand. The mascot moves onto it, so the page has one WebGL context.
- **Four components, not five** (decision 1): model, panorama, compare (before / after **and** Then & now: one wipe, two sources),
  gallery. Plus two consumers of the stage: the hero's depth layers and Azu's portrait.
- **One configuration, its home the card block** (decision 2): On tap's 3D / 360 / Then & now actions and the wall object read the
  POI's block by its key, as Unity's `ArPlacementRequest.BlockKey` already does. W's `p.actions.model` and `p.media.pano / today`
  become blocks.
- **P5's size (guess):** 2 rounds, about 34 files touched, 9 of them new (§4). It needs P3 (components, tokens) and P4 (the wall,
  On tap, the nav bar's disc) first.

## 1 · Every media path today

### 1.1 · B (this Lab)
| Path | Files | Config | Hosts | Interaction | Unity counterpart |
|---|---|---|---|---|---|
| **3D Model** (element `model_3d`, block "3D Model") | `card/elements.js:35, 100`, `card/interactions.js:6`, `card/card-base.css:62-63`, `card/elements.css:18`, `card/pages.js:10` | style `st37` "Turntable" `{spin:"on"}` (`core/state.js:74`); options `fit` yaw / sphere / rest / visible (`elements.js:65`), `spin` (`core/catalogues.js:38`); field `img` "Model (stand-in picture)" (`catalogues.js:79`); block option `room` "See it in the room" (`card/blocks.js:48`) | inline (block preview), page (`kpage`, `pages.js:10`) with "See it in the room" (`.arfocal`, no action) | a horizontal drag moves the picture (`dx*0.3` %); fit = `background-size` 80-100 %; **no model loaded** | `model_3d` / `ModelTurntableBlockView`; `fit` = `ModelFitRule` (the same four values) |
| **360 Panorama** (element `panorama`) | `elements.js:36, 101`, `interactions.js:7`, `card-base.css:63-64` | style `st38` "Look Around" `{gyro:"on"}` (`state.js:75`), forced to `off` at load (`elements.js:71`); field `img` | inline, page (`pages.js:11`) | a drag moves a `repeat-x` strip, no clamp, no pitch, no zoom | `panorama_360` / `PanoramaBlockView` (variants drag / gyro) |
| **Before / After** (element `before_after`, block "Before and After", pattern `pt7` "Then and Now") | `elements.js:33`, `interactions.js:5`, `card-base.css:50-55` | style `st35` "Slider" `{start:"50"}` (`state.js:72`); fields `before`, `after`, `blabel`, `alabel` (`catalogues.js:78, 90`) | inline only | a real pointer drag sets `--x` (0-100 %, no edge clamp); the top picture is cut by **`clip-path`** (in the lint ratchet) | `before_after` / `BeforeAfterBlockView` (`BeforeClip` width, `Mathf.Clamp01`) |
| **Gallery** (element `carousel`, block "Gallery", the Gallery page, the viewer) | `elements.js:27-29, 78-85`, `card/gallery.js`, `card/pages.js:20-22`, `card/blocks.css:47-49` | layouts peek / one / grid / film / stack, marks dots / count / none (`elements.js:51, 58`); `D.poi.galleryImgs` (`gallery.js:4`); `D.card.ctl.viewer.counter` chips / count / none; block option `from` own / all (`blocks.js:44`) | inline, page (`gallery`), full screen (`viewer`, always dark) | swipe strip, one-at-a-time turns (`t_slide` / deck), tap → viewer at that picture, tap in the viewer = 2× | `gallery` / `GalleryBlockView` (carousel / grid / filmstrip / stack), `PictureViewer`, `CarouselElement` |
| **The hero's looks** | `card/blocks.js:28, 189-195`, `card/hero.js`, `card/hero.css` | Header `look`: compact / text / parallax / split / spotlight / video / model; `motion` panzoom / pan / zoom / none | the card's top | `split` draws two pictures side by side; `model` and `video` only draw a "3D" / "▶ loop" label | `header` variants (`image_parallax`, `split_then_now`, `model_turntable`, `video_loop`…), `HeroMotionRule` |
| **Today Map, Then and now look** | `blocks.js:61, 168` | `look` map / thennow | inline, page | two pictures side by side | -- (Unity's `split_then_now` is the hero's) |
| **The mascot in 3D** | `mascot/azu3d.js` (102 lines), `mascot/models.js` (31): the mascot's one source | `D.guide.azuModel` (5 models, default explorer) | the guide's mascot, the peek from behind a block, the walk to the wall (`az3dPlace`, `:70`, polled every 150 ms) | clips by the guide's state, morphs by the mouth, blink | -- (an imported asset; the plan's X6) |

**How B loads 3D** (`mascot/azu3d.js`), the code P5 generalises:
- three.js and `GLTFLoader` by `import()` from `cdn.jsdelivr.net/npm/three@0.160.0` (`:14`, `:17`), only when the 3D mascot is on.
- A model's bytes come from `assets/mascot/<id>.glb.js`, a script that registers base64 in `window.AZ3D_GLB` (`az3dBytes`, `:7`):
  the published artifact serves no `.glb` (`tools/publish.py` `SERVED`), and a script also loads from `file://`. `build.py` writes the
  `.glb.js` beside each `.glb`.
- Each model is parsed once (`cache`, `:25`); its box from the rest pose (`bounds`); the camera framed from the box (`use`, `:33`).
- Its own `WebGLRenderer` on one 256² canvas, drawn every frame while shown (`frame`, `:41`); Reduce Motion holds the clip at 0.
- The self-test never loads it (`isSelfTest`, `:47`): every host shows the model's still (`mascotStill()`).
- Tests: `tests/test8w.js`, `test8x.js` drive WebGL by SwiftShader with three.js from jsdelivr, and read `Azu3D.pixel()` / `fits()`.

**Assets on disk:** `assets/` holds 6 pictures (1.2 MB: the Belém wall 785 KB, the palace hero, three gallery pictures, `paco_before_1755`).
`assets/mascot/`: 5 GLBs of 1.3-1.9 MB, each 1.8-2.6 MB as `.glb.js`. **No 360 photo and no heritage 3D model exist in B.**

### 1.2 · W (the World Editor Lab, frozen)
| Path | Files | Config | Hosts | Interaction | Path in Unity |
|---|---|---|---|---|---|
| **3D** (actions `model_wall` "3D here", `model_screen` "3D viewer") | `js/30_tap.js:301-308`, `css/tap.css:13, 100-102`, rows `js/23_tab_specific.js:45-50` | per POI `p.actions.model = {file, controls:{rotate, zoom, move}, moments:[{name, plays}]}` (`js/01_data.js:137-140`): church `twin_tower_church.glb` (2 moments), castle `castle_photogrammetry.fbx` (`move:true`); the button shows only with a file (`NEEDS`, `30_tap.js:31-35`) | the full-screen action view `.tv` for both: "on the wall" is only a title | none: a cube spins (9 s); the Rotate / Zoom / Move / ▶ moment chips do nothing | **Browser-only** (CSS 3D). Its help names the real path: a prefab from any format, or a GLB by glTFast; a moment = an Animator trigger or a Timeline (`js/20_editor_kit.js:16-17`) |
| **360** (action `pano`) | `30_tap.js:290-294`, `tap.css:94` | `p.media.pano = "castle_walls"` on every POI | full-screen action view | an unclamped horizontal drag | stub "phase B": an equirectangular photo or video, `POIs/<id>/pano/` |
| **Then & now** (action `then_now`) | `30_tap.js:295-300`, `tap.css:95-99` | `p.media.today` (only the castle) | full-screen action view | the whole view drags; `f` 0.5, clamped 0.02-0.98; labels "1700s tiles" / "Today"; a POI without the photo says how to add one | **Browser-only** (`clip-path`); stub: the photo plus **4 corner points on the wall** |
| **Media fill** (a region's image or video, on the wall) | `js/02_media.js`, `js/05_render_regions.js:41-52` | style `fill.mode="media"`, `fit` cover / contain / stretch, `media_play` loop / on_tap; `shape.media` | the wall (canvas) | none | a region mesh with planar UVs, Texture2D or VideoPlayer RT (`js/20_editor_kit.js:18`). **P4's** (a region style), not P5's |
| **Wall Life K3 "Hinged 3D piece"** | `js/08_wall_life.js:95, 198` | `angle_deg` 70, `dur_s` 0.9… | the wall (a 2D fake) | on focus | ProBuilder slab. **P4's** (Wall Life) |

W has no gallery, no viewer, no real video or audio player. Its only media tests: `tests/regress.py:92-95` (the cube, `.pano`,
`.wipe` render), `:113-114` (the castle has a real photo), `:159` (no model file, no 3D button). They become P5's tests (§4).

### 1.3 · Unity (read only)
- **Blocks** (`Runtime/Blocks/BuiltInBlocks.Media.cs`, `.Ar.cs`): kind strings `model_3d`, `panorama_360`, `before_after`, `gallery`,
  `zoom_image`, `hotspot_image`, `video`, `place_in_ar`. Fields are `BlockFieldDefinition`s on `BlockInstanceData` (JSON in
  `config.json`, not ScriptableObjects); a block's `display` is `inline` / `expandable` / `takeover`.
  - `model_3d`: `model` (Asset, `MediaKind.Model`, required), `fallback`, `fit` (default `yaw_safe`), `auto_spin`, `title`.
  - `panorama_360`: variants `drag` (default) / `gyro`; `panorama`, `fallback`, `start_heading` 0-360, `title`.
  - `before_after`: variant `slider`; `before`, `after`, `before_label`, `after_label`, `start` 0-1 (0.5).
  - `gallery`: variants carousel / grid / filmstrip / stack; items `pictures` {image, caption, credit}.
  - `place_in_ar`: its **own** `model` field, `anchor` (`poi_on_wall` only), `offset_from_wall_cm` 0-200 (10), `scale` real_size /
    height_cm (1-500, 30) / marker_multiple (0.5-20, 3), `button_label`, `keep_on_switch`.
- **Rules** (`Runtime/Blocks/Preview/`): `TurntableRule` + `TurntableState(yaw, pitch, zoom, idleSeconds)`: pitch ±80°, zoom 1-3,
  auto-spin 12°/s, resumes 2 s after the last touch. `ModelFitRule` (fill 0.8 of the shorter side, frame fill 0.88, visible-yaw step
  10°). `PanoramaViewRule` + `PanoramaViewState(yaw, pitch, fov)`: fov 70 (40-100), pitch ±85°. `PanoramaSphereRule` 64 × 32. 
  `EquirectRule` (2:1). `PanoramaGyroRule`, `DeviceAttitude`. `HeroMotionRule` (26 s, 12 pt/s, zoom 1.06, parallax 0.45).
- **The stage:** `ICardPreview` / `CardPreviewService` / `IPreviewStage`, real `CardPreviewStage` (`UI/Screen/Cards/`): a disabled
  camera 8000 m from the wall, one RenderTexture per slot (512² at first, then the view's own size), the model a prefab glTFast made
  at import time, rendered after a gesture, not every frame. Tests use `ManualPreviewStage`.
- **The wall:** `ArPlacementService.Place(ArPlacementRequest {Poi, BlockKey, ModelPath, …})` instantiates the prefab under the wall's
  root at `ArPlacementRule.Place(...)`; one model at a time; `PlacedModelChipRule` / `PlacedModelChipView` take it away.
- **Sample assets** (`Runtime/Resources/TileStories/CardMedia/`): `models/azulejo_arch.glb` (15 KB), `panoramas/tiled_room_360.jpg`
  (289 KB), six small pictures. LivingRoom: `146267-LivingRoom2-tex.glb` (15.4 MB, a room scan).
- **Missing in Unity:** no orbit of the placed model, no moments, no Then & now on the wall, no rising model, no hero depth layers,
  no mascot portrait, no 360 outside the RenderTexture.

## 2 · One component per medium
Each component is one module in a new folder `src/media/` (Unity: the block view + its rule + `CardPreviewStage`). Each has hosts
that **never change the component**, only where its canvas or frame sits:
- **inline** (the card block; Unity `display: inline / expandable`);
- **page** (the block's own page, `kpage`; Unity `BlockFullView`);
- **full screen** (On tap's action view and Unity's `display: takeover`, `TakeoverView`); the router's `actionDef` keys
  `model_screen`, `pano`, `then_now` (`screen/router.js`, which already names them for P5);
- **wall** (World, P4's wall and AR view; Unity `World/`, `10-structure` 1.5): a 3D object or a quad anchored to the POI;
- **portrait** (the bar's disc and the dock: Azu only).

### 2.0 · The stage (shared by every 3D and 360 host)
`src/media/stage.js` (new, about 130 lines; from `mascot/azu3d.js:7-40`). Unity: `CardPreviewStage` (+ `ICardPreview`).
- `Stage.lib()`: three.js + GLTFLoader by `import()`, pinned 0.160.0, once, on the first request (lazy).
- `Stage.model(id)`: the bytes from `assets/media/<id>.glb.js` (or `assets/mascot/`), parsed once, cached; `Stage.texture(path)`.
- `Stage.slot(hostEl, {w, h})` → a slot with `request(kind, path)`, `renderNow(turntableState | panoramaState)`, `resize`, `release`,
  `state()` {loading, failed, err, frames}. **One WebGLRenderer** draws into its own canvas, then `drawImage` copies the frame
  onto the slot's 2D canvas: the RenderTexture per slot of Unity, and one WebGL context for the page (browsers cap them at about 16).
- **Drawn on demand:** after a gesture, an auto-spin tick or a clip frame; nothing when still (Unity: "renders after gestures, not
  per frame").
- **Fallback, never silent:** while loading, when three.js or the file fails, and in the self-test, the slot shows the block's
  Fallback Picture and the Editor's row says why (`Feature_Prototyping` 3.5 "No silent fallback").
- The mascot's `Azu3D` keeps its clips, morphs and mouth but draws through a stage slot; `az3dPlace`'s 150 ms poll becomes the
  slot's host change (`renderGuide.after`, `screenChanged`).

### 2.1 · Model (`model_3d`) — one configuration, four hosts
`src/media/model.js` (new, about 160 lines) + `src/media/rules.js` (new, pure, shared with the panorama and compare).
- **API:** `Model.mount(hostEl, blockKey, host)` with `host` = `inline` / `page` / `full` / `wall`; `Model.state(blockKey)` = the
  one `TurntableState` {yaw, pitch, zoom, idle} the hosts share, so "Put it on the wall" carries the yaw (X16).
- **Rules (`media/rules.js`, a port of Unity's):** `turntable(state, drag | pinch | idle, dt)`: pitch ±80, zoom 1-3, auto-spin
  12°/s, resume after 2 s, still under Reduce Motion; `modelFit(box, aspect, mode)`: yaw_safe / sphere / at_rest / visible.
- **Config in `D`** (the block in `D.poi.card`, Unity's field keys; new keys PROPOSED for Unity):

  | Field | Kit widget | Default | Unity |
  |---|---|---|---|
  | `model` | `kSelect` of the Lab's models + Import… (a file picker, checked as `Azu3D.importFile` does) | `azulejo_arch` | `model` (exists) |
  | `fallback` | picture picker (`ASSETS`) | the hero picture | `fallback` (exists) |
  | `fit` | `seg` Yaw safe / Sphere / At rest / Visible | Yaw safe | `fit` (exists) |
  | `auto_spin` | `onOff` | On (off under Reduce Motion, fixed) | `auto_spin` (exists) |
  | `rotate`, `zoom`, `move` | `onOff` each ("Visitor may rotate / zoom / move") | On / On / Off (W) | PROPOSED toggles; `move` = drag along the wall, wall host only |
  | `start_yaw` | `slider` 0-360 | 0 | PROPOSED (as `panorama_360.start_heading`) |
  | `moments` | a table: name, plays (+ Add, trash) | none | PROPOSED Items field; plays = an Animator trigger or a Timeline (W's help) |
  | `title` | text per language | -- | `title` (exists) |
  | `on_wall` | `onOff` "Show it on the wall" | On (B's "See it in the room") | PROPOSED: `place_in_ar` reads this block (decision 3) |
  | `offset_cm`, `scale`, `height_cm`, `marker_multiple`, `keep_on_switch` | indented under On the wall: `slider`, `seg`, `slider`s, `seg` | 10, real, 30, 3, take | `place_in_ar`'s fields (exist), moved |
  | `rise` | `onOff` "Rises from the tiles" (X13) | Off | PROPOSED; Build (below) |
- **Hosts:**
  - inline: a 4:3 frame in the card (B's `.turn` box, on P3's media frame);
  - page: the block's page, with "Put it on the wall" (P3's button) when `on_wall`;
  - full screen: On tap's "3D viewer" (`model_screen`) and Unity's takeover, the moments as chips that play;
  - wall: On tap's "3D here" (`model_wall`) and "Put it on the wall": the model stands at the POI, `offset_cm` out of the wall, sized
    by `scale`; a drag turns it (yaw only, upright: a fixed rule on the wall); `move` drags it along the wall. In the Lab: a
    transparent WebGL canvas over P4's wall canvas whose camera is W's device camera (`js/12_device.js` `camMatrix`, focal `dev.P`):
    fov = 2·atan(SH/2 / P), the model's matrix = camMatrix × the POI's anchor (guess: exact enough; the test checks it to 1 px).
- **Editor:** Card tab › the 3D Model kind (its look and options) and Specific Marker › the POI's 3D Model block (its content). Each
  row's demo: `fit`, `auto_spin`, `start_yaw`, `rotate`, `zoom` → the card's block; `moments` → the full screen; the On the wall group
  and `rise` → the wall with the camera on the POI.
- **Unity paths:** inline, page, full screen = **Native** (a RenderTexture in UI Toolkit, `CardPreviewStage`, exists) + **Import**
  (GLB by glTFast); wall = **Native** (a URP mesh under the wall root, `ArPlacementService`, exists) + **Build** (the turn and the move
  gestures on the placed model, `TurntableRule` reused: cheap); moments = **Import** (Animator / Timeline in the prefab);
  `rise` = **Build**: a world-height clip in the model's URP shader rising over 1.2 s, then a translucent ghost (cheap: one model on
  screen); the Design Review's tile-grid dissolve is the later, richer form (medium) (guess).

### 2.2 · Panorama (`panorama_360`)
`src/media/panorama.js` (new, about 90 lines).
- **API:** `Panorama.mount(hostEl, blockKey, host)`; rules in `media/rules.js`: `panoramaView(state, drag | pinch | attitude)` with
  fov 70 (40-100), pitch ±85, yaw wrapping; the sphere is 64 × 32 segments inside out (`PanoramaSphereRule`).
- **Config:** `panorama` (picture picker, a 2:1 picture: a notice when it is not, `EquirectRule`), `fallback`, `look` `seg`
  Dragging / Turning the phone (default Dragging, decision 5; it falls back to dragging with no sensor, and in the Editor's preview),
  `start_heading` `slider` 0-360 (0), `title`. All exist in Unity.
- **Hosts:** inline (a 190 pt strip, as B's), page, full screen (On tap's "360°", `pano`; Unity takeover). No wall host: a 360 is
  around the visitor, not on the wall.
- **Demo asset:** Unity's `tiled_room_360.jpg` (289 KB), copied into `assets/media/` so the Lab and Unity show the same panorama.
- **Unity paths:** **Native** (the sphere into the RenderTexture: exists); Turning the phone = **Native** (`AttitudeSensor`,
  `DeviceAttitude`, exists). In the Lab: `deviceorientation` (iOS asks permission once on the first tap).

### 2.3 · Compare (`before_after`, and On tap's Then & now)
`src/media/compare.js` (new, about 80 lines). One wipe for both: B's before / after and W's Then & now are the same idea, a handle
over two aligned pictures (decision 1).
- **API:** `Compare.mount(hostEl, blockKey, host)`; rule `wipe(x, width)` → position clamped 0.02-0.98 (W's clamp: the knob never
  leaves the frame; Unity's `Clamp01` becomes it, PROPOSED), the start from the config.
- **Drawn without `clip-path`:** the before picture sits in a wrapper with `overflow: hidden` whose width is the position, exactly
  Unity's `BeforeClip` (`BeforeAfterBlockView.SetPosition`). This removes B's `clip-path` from the lint ratchet
  (`card/card-base.css:52`).
- **Config:** `before`, `after` (picture pickers), `before_label`, `after_label` (text per language; defaults "Before 1755" / "Today"),
  `start` `slider` 0-1 (0.5), and for the wall: `corners` (four points on the wall, set by dragging four handles on the wall in the
  Editor's Scene view, the real authoring action) and `wall_picture` `seg` "The live tiles" / "The after picture" (default the live
  tiles). All but `corners` and `wall_picture` exist in Unity.
- **Hosts:** inline (the card block), full screen (On tap's "Then & now", `then_now`), wall (X14: the old picture over the live tiles,
  aligned by its corners, the visitor dragging the wipe on the screen). The hero's "Split then and now" stays the hero's still look.
- **Unity paths:** inline and full screen = **Native** (UI Toolkit `overflow: hidden`, exists); wall = **Build**: a world quad on the four
  corners with an alpha-mask threshold in its material (cheap).

### 2.4 · Gallery (`gallery`, the picture viewer)
`src/media/gallery.js` (new, about 110 lines): B's carousel (`card/elements.js:27-29, 78-85`), the Gallery page (`card/gallery.js`)
and the viewer (`card/pages.js:20-22`) moved into one module.
- **API:** `Gallery.mount(hostEl, blockKey, layout)`, `Gallery.open(blockKey, index)` (the viewer, full screen).
- **Config:** `pictures` (items: image, caption, credit, as Unity), `look` `seg` Peek strip / One at a time / Grid / Filmstrip / Stack
  (default Peek strip; Unity's `carousel` is Peek strip, and **One at a time** is PROPOSED for Unity), `marks` dots / count / none,
  `from` its own / every picture on the card, and Card Controls › Picture viewer › Counter chips / "3 of 12" / none.
- **Hosts:** inline, page (the Gallery page), full screen (the viewer: swipe, pinch, double tap to 2×, always dark: a fixed rule).
  On tap gains no gallery action (W has none); the card's Gallery is one tap away.
- **Unity paths:** **Native** (`GalleryBlockView`, `CarouselElement`, `PictureViewer`, `ZoomPanSurface`: exist). No three.js.

### 2.5 · The stage's two other users (call 11)
- **Hero depth layers (X11, "a living painting").** `src/media/hero-depth.js` (new, about 60 lines). An option per hero
  (Specific Marker › Header): `depth` `onOff` (default Off: call 11, the developer's choice per hero), `layers` (items: picture,
  depth 0-1; 2-3 layers cut once per POI in an image tool), `drift` `slider` 2-12 pt (6). The layers translate apart as the sheet
  moves and with the slow drift; a hero without layers keeps the Ken Burns drift. Reduce Motion: still. No three.js: each layer is
  an element. **Unity: Import** (the cut layers) + **Native** (each layer a VisualElement translated, as `HeroMotionRule.Parallax`);
  PROPOSED `HeroDepthRule` beside `HeroMotionRule` (no clash found).
- **Azu's 3D portrait.** The bar's centre disc (P3 / P4's nav bar) shows Azu live through a stage slot (256², drawn when he moves,
  else a still); it opens the ✦ menu (call 11). The dock's face: Premium shows the same portrait; the **tile cube is Playful's
  sticker only** (a row per look, Guide tab › Azu). He stands on the wall only during a tour (the default). **Unity: Build** (one
  256 px RenderTexture from a second camera, about 1 ms when he moves, a sprite otherwise: Design Review X6) + **Import** (the GLB).
  PROPOSED name: `MascotPortraitView` (no clash found).

### 2.5b · The wall's file hosts (round P9.3, study `_4.4` §4.1, §9.5)
- **The rule:** a wall use plays its look (code); a look that takes a file plays its record (`use.media`) down the fixed ladder
  (call 115 g): the approved file › its code twin (a tier 0 phone, a load failure, Calm, another video playing, a Draft) › its still
  (Reduce Motion, loading) › nothing; the use's line in 3.3.5 says which rung plays and why (`mediaRung`, `world/wall-hosts.js`).
- **Living panel** (`wl_living`, `part:"video"`): a stacked-alpha H.264 MP4 (colour on top, matte below, Q4 a) decoded through the
  stage's one WebGL renderer into the wall canvas at the record's box: feathered, the grout re-laid from the wall's own picture, the
  palette locked to the wall's art (k-means, the style guide), frame 0 grown from the wall. One decoder at a time. Its code twin: a flow
  look. Unity: VideoPlayer -> RenderTexture -> a stacked-alpha Shader Graph on the region's mesh (VP8 WebM with Keep Alpha the fallback).
- **Flow looks** (`wl_flow_sky`, `wl_flow_river`, H1): the wall's picture displaced along a flow field, two phases crossfaded; the
  period divides 60 s, so the loop has no seam; the grout and the palette as the video's. Unity: a Shader Graph flow map.
- **Depth layers** (`wl_layers`): each layer at its cm (`camLift`: registered from the front, apart as the phone turns), the grout
  overlay unshifted on top, the crop's left and right edges feathered; flat under Reduce Motion. Unity: quads at z under the wall root.
- **A GLB on a part with its clip** (`modelClipDraw`): the scene's fall track picks a model record; its clip plays from the part's start
  over the box (registered by `fits.origin` in cm, or fitted). Unity: glTFast + its Animation clip, the wall as occluder.
- **A sound on a region** (`wl_sound`): its record looped through an HRTF PannerNode at the region; silent with why when the visitor's
  Sounds is Off; low at Calm; kept under Reduce Motion. Unity: AudioSource (spatialBlend 1) + Steam Audio.
- **A figure's sprite sheet** (`wl_carriage` and the agent template): its frames at its fps along the path, its cover patch under it.
- **A mask with its reveal map** (round P9.4, H2c, `whMaskDraw`): the quake's cracks as an asset over the whole wall (`hero/H2c/`):
  `alpha = mask.a * clamp((k - r) / soft + 1, 0, 1)`, r the reveal map (linear data), k the cracks part's progress eased out (Fun
  stops at 0.35); drawn over the fall's cover patch and under its shards, through the stage's WebGL over the wall's part on the screen.
  Its code twin: the scene's hairlines (1-2 px at the wall's framing, a 1 px light edge). Unity: a transparent unlit Shader Graph on a
  quad over the wall, `_Progress` from the WallScene Timeline.
- The hero records (H2, H3, H2c in `../hero/`): approved by the developer (call 117: H2's GLB the fall's default and its still, H3's
  layers with no label, the carriage and its still; H2's video stays a Draft choice; H2c played by the P9.4 brief). Every record made
  from the CC BY-SA photos is `inputRights: "prototype"` (call 117 b): credited in How we know (`howknow.with`: the files a scene plays)
  and on the credits page (Settings › Help and about › About; `mediaCredits`), carried by the Lab's publish, refused by
  `python build.py --published` (`mediaProblems`' shipped stage). `tools/publish.py` stages every `hero/` file a record names
  (`mediaRecFiles`, `media_check.js --files`), a GLB as its `.glb.js` made in `stage_hero/`, never `hero/source/`. The hosts' tests use
  the fixtures (`assets/fixtures/`, `fx_*`).

### 2.6 · Names (checked against `Assets/`)
| Lab | Unity, existing | Unity, PROPOSED |
|---|---|---|
| `media/stage.js` | `CardPreviewStage`, `ICardPreview`, `CardPreviewService` | -- |
| `media/rules.js` | `TurntableRule`, `ModelFitRule`, `PanoramaViewRule`, `PanoramaGyroRule`, `EquirectRule` | `CompareWipeRule` (the clamp and the start; today inside `BeforeAfterBlockView`), `HeroDepthRule` |
| `media/model.js` | `ModelTurntableBlockView`, `PreviewBlockView`, `ArPlacementService`, `ArPlacementRule`, `PlacedModelChipView` | fields `rotate`, `zoom`, `move`, `start_yaw`, `moments`, `on_wall`, `rise` on `model_3d`; `place_in_ar.model` becomes a block reference |
| `media/panorama.js` | `PanoramaBlockView`, `PanoramaSphereRule`, `DeviceAttitude` | -- |
| `media/compare.js` | `BeforeAfterBlockView` | fields `corners`, `wall_picture`; a wall quad (`World/`) |
| `media/gallery.js` | `GalleryBlockView`, `CarouselElement`, `PictureViewer`, `ZoomPanSurface` | variant `one` |
| `media/hero-depth.js` | `HeroMotionRule`, `HeaderBlockView` | `HeroDepthRule`, header fields `depth`, `layers`, `drift` |
| Azu's portrait | -- | `MascotPortraitView` |

B's block kinds are display names ("3D Model", "360 Panorama", "Before and After"); Unity's are keys (`model_3d`, `panorama_360`,
`before_after`). P5 uses Unity's keys inside `src/media/`; renaming every block kind is one pass for P6's start (open item, §6).

## 3 · Performance and publishing
**Mobile cost per medium (Unity, mid-range phone; guesses unless measured):**
| Medium | Cost | Why |
|---|---|---|
| Model, inline / full | one 512² RT (about 1 MB GPU), a render only after a gesture or a spin tick (under 1 ms each, guess) | the stage renders on demand |
| Model, wall | one URP mesh in the AR frame (a few thousand triangles: the arch is 15 KB); `rise` a clip in the shader | one model at a time (Unity's rule) |
| Panorama | the sphere (2 k triangles) + one 2:1 texture (4096 × 2048 is about 3.7 MB as ASTC 6×6, guess); the gyro reads the sensor each frame while shown | a 2048 × 1024 texture is enough at a 70° view on a phone (guess) |
| Compare | two pictures; on the wall one quad | negligible |
| Gallery | pictures, loaded as they near the screen | negligible |
| Hero depth | 2-3 layer pictures instead of one | small |
| Azu's portrait | 256² RT, about 1 ms when he moves (X6) | a still sprite otherwise |

**The Lab and the host:**
- **Web types only:** the artifact serves no `.glb`; a model is published as `<id>.glb.js` (base64, about 4/3 of its size). The host
  takes **16 MB a file**, so a GLB above about **12 MB** cannot be published (the LivingRoom scan, 15.4 MB, cannot). `build.py`
  should refuse a model over 12 MB (PROPOSED check), and a showcase model should stay under 2 MB (the mascots are 1.3-1.9 MB).
- A publish takes 64 MB and 255 files; the Lab is already two publishes (README "Publish"). P5 adds about 0.3 MB (the arch, the
  panorama, a few pictures) plus any heritage model.
- three.js stays pinned at `three@0.160.0` from jsdelivr (an allowed host), as the mascot (decision 7).
- **Lazy loading:** three.js loads on the first model or panorama slot that comes within a screen of the view (an
  `IntersectionObserver`), or when the 3D mascot is on; a model's `.glb.js` when its first host shows; a panorama's picture with its
  block. Unity already loads on demand (`CardPreviewService.Request` at bind). A test counts the requests (§4).
- **The self-test** never loads three.js (as today): every slot shows its fallback picture there, so `bad=0` stays deterministic.
- **The lint:** P5 adds no `clip-path`, `perspective`, `preserve-3d` or 3D rotate; it removes B's `clip-path` (§2.3). The WebGL
  canvas is a picture in UI terms (Unity: the RenderTexture), so it is not a UI Toolkit limit.

## 4 · The order of work
Plan §3 gives P5 two rounds. Sizes are guesses.

1. **P5.1 · The stage, Model and Panorama.** About 20 files, 6 of them new.
   - New: `src/media/stage.js` (~130), `media/rules.js` (~110, pure), `media/model.js` (~160), `media/panorama.js` (~90),
     `media/media.css` (~40, tokens only), `tests/test11a.js` (+ `tests/rules_media.js`, the Node test).
   - Touched: `mascot/azu3d.js` (onto the stage; ~-40 lines), `mascot/models.js`, `card/elements.js` (`model_3d`, `panorama` drawn by
     the components), `card/interactions.js` (the two fake drags go), `card/pages.js` (the pages and "Put it on the wall"),
     `card/blocks.js` (KOPT: 3D Model gains the On the wall group; Place In AR reads the block), `core/catalogues.js` (the fields),
     `core/state.js` + `STATE_MAP.md` (the block fields, Unity keys), `core/assets.js` (the media files), `screen/router.js`
     (`actionDef` `model_screen`, `model_wall`, `pano`), P4's wall module (the wall host's canvas over the wall), `build.py` (copy
     `assets/media/`, write `.glb.js`, the 12 MB check), `tools/publish.py`, the docs (PROTOTYPE_STRUCTURE, README, this map).
   - **Tests** (real input, each with `MUTATE=1`; WebGL by SwiftShader as `test8w`):
     - Node: `rules_media.js`, every rule of `turntable`, `modelFit`, `panoramaView` (clamps, auto-spin and its 2 s resume, Reduce
       Motion still, yaw wrap), mutated;
     - **[one config, three hosts]** (core): one 3D Model block; its card block, On tap's "3D viewer" and "3D here" on the wall each
       draw it (a pixel that is not the background), the model parsed once (`parses === 1`); an Editor change of `fit` and `start_yaw`
       reaches all three; Undo returns them;
     - [inline] a real drag turns it (the yaw and the pixels change), a wheel or pinch zooms within 1-3, auto-spin stops on the touch and
       resumes after 2 s, none under Reduce Motion;
     - [wall] the model's anchor projects within 1 px of W's `camProject()` for the POI while the camera moves (`camTo`); the yaw from
       the card carries to the wall; Keep it standing / Take it away; the placed model chip removes it;
     - [panorama] drag pans, pitch stops at ±85, pinch keeps fov 40-100; Turning the phone follows a synthetic
       `deviceorientation` and falls back to dragging without one; the start heading from the Editor;
     - [lazy] no three.js request before a 3D or 360 nears the view (3D mascot off); **one WebGL context** in the page with the mascot
       and two media slots shown (core);
     - [fallback] a missing model shows the fallback picture and the Editor's notice; the self-test reads `bad=0` (core);
     - [publish] the staged published layout (as `test10f`) loads a model by `.glb.js` and asks for no `.glb`;
     - W's regress checks carried: no model file → no 3D button; every action view opens and closes.
2. **P5.2 · Compare, Gallery, hero depth and Azu's portrait.** About 14 files, 3 of them new.
   - New: `src/media/compare.js` (~80), `media/gallery.js` (~110, moved), `media/hero-depth.js` (~60).
   - Touched: `card/elements.js` and `card/gallery.js` and `card/pages.js` (the carousel, the Gallery page and the viewer move out),
     `card/card-base.css` (the `clip-path` goes; the ratchet lowered), `card/hero.js` + `card/blocks.js` (Header's depth rows),
     `screen/router.js` (`then_now`), P4's wall (the Then & now quad and its corner handles), P3 / P4's nav bar (Azu's portrait in the
     disc), `guide/dock.js` (the tile cube as Playful's sticker only), the docs.
   - **Tests:** Node: `wipe` and the depth layers' offsets, mutated; [compare] a real drag sets the position, it stops at 0.02 / 0.98,
     the start and the labels from the Editor, no `clip-path` in the page's CSS; [then & now] the old picture's corners land on the four
     wall points within 1 px while the camera moves; [gallery] each look, a tap opens the viewer at that picture, a swipe turns it, the
     counter option; [depth] the layers move apart as the sheet moves, still under Reduce Motion, a hero without layers keeps its
     drift; [portrait] the disc shows Azu (a pixel) in Premium, the dock's tile cube only in Playful; the Editor rows' demos.
   - **Look** (both rounds): the profile matrix (Premium / Playful × light / dark, text L, phone and tablet, portrait and landscape)
     at each host, judged as a designer; the motion as frame sequences (the spin, the rise, the wipe, the drift).

**What it needs first:**
- **P3:** the components (the media frame, the icon button's `hero` surface, the viewer's chrome, the button for "Put it on the
  wall", chips for the moments) and the ratchet at 0, so `media.css` uses tokens only.
- **P4:** the wall and its camera (the wall host), On tap's action views by key (full screen), and the nav bar's disc (Azu's
  portrait). P2.3 is not needed.

**What can run alongside, safely (outside `src/`):**
- the showcase models (a lost building per showcase POI, under 2 MB, with Blender: plan "MCPs") and the 2-3 depth layers per showcase
  hero (about 15 minutes each, guess);
- copying Unity's sample panorama and arch into `assets/media/` once P5.1 starts (`build.py` is P5.1's);
- during P5.1, the Architect's read-only look at Unity for the PROPOSED field names. Nothing in `src/` runs beside P5 (one builder in
  `src/` at a time).

## 5 · Open decisions
Each is "which default for this Editor option", with a recommendation.

1. **Then & now and before / after: one component or two?** The plan lists them apart; in the code they are the same wipe (B's slider,
   W's Then & now). **Recommended: one Compare component, two sources** ("Two pictures" in the card, "The live tiles" on the wall).
   One rule, one test set, one Unity view; the wall source is an option, not a second component.
2. **Where one 3D configuration lives.** **Recommended: in the POI's card block** (`model_3d`), with On tap's 3D actions and the wall
   reading it by its key, as `ArPlacementRequest.BlockKey` already does. On tap's "3D here" / "3D viewer" show "auto" when the POI has
   such a block. The other way, a POI media list referenced by blocks and actions, is a new Unity shape for the same thing.
3. **Place In AR: its own model, or the 3D Model's?** **Recommended: "Show it on the wall" On by default on the 3D Model block,** with
   Place In AR's distance and size rows inside it; Unity's `place_in_ar` block keeps its button but reads the model block (PROPOSED
   Unity change). One model, never picked twice.
4. **Turning the model on the wall.** **Recommended defaults:** Visitor may rotate On (yaw only, the model stays upright: a fixed
   rule), may zoom Off on the wall (the visitor walks closer; zoom stays in the card), may move Off.
5. **360: Look around by.** **Recommended: Dragging** (Unity's default variant), with Turning the phone offered; it falls back to
   dragging with no sensor. B's style says gyro but its code forces it off.
6. **The lost building rises (X13).** **Recommended: Off by default, On for the showcase places,** done in P5.1 as a rising clip
   (cheap) and the tile-grid dissolve later if the developer wants more.
7. **three.js: from the CDN or a copy beside the page?** **Recommended: the CDN, pinned at 0.160.0,** as the mascot does today; the
   tests already use it. A failed load shows the fallback picture and says so.
8. **Hero depth layers.** **Recommended: Off by default per hero** (call 11), On for the 5-6 showcase places once their layers are cut.
9. **The wipe's clamp.** Recommended: 0.02-0.98 everywhere, a fixed rule (not an option), as a PROPOSED change to Unity's `Clamp01`.
10. **Gallery look.** Recommended: Peek strip by default (Unity's `carousel`), with One at a time PROPOSED for Unity.

## 6 · What blocks
- **P3 and P4 must land first** (§4). P5.1's wall host needs P4's wall camera; Azu's portrait needs the nav bar's disc.
- **No heritage 3D model exists** for a showcase POI (W's `twin_tower_church.glb` and `castle_photogrammetry.fbx` were never files).
  P5.1 can demo with Unity's `azulejo_arch.glb`; the "lost building rises" needs a real model, made in Blender (the developer's call).
- **The block kinds' names** (display names in B, keys in Unity) are not P5's to rename alone; one pass, at P6's start, is the
  recommendation.
- WebGL in the tests needs the network (three.js from jsdelivr), as `test8w` / `test8x` already do.
