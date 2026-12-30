# Wall life swarm · lane (c) INTEGRATION · how animations, simulations and media fit together (30 Dec)

Lane (c) of `__AI_Architect.md` §6b. Input for the domain lead, who merges it with (a) references and (b) how-to into `../../_wall-life.md`. No Unity, no code. Code paths are relative to `TileStories/Assets/Framework/`. Lab paths are relative to `proj_guides/_4.2_TileStories_Lab/lab_src/src/`.

**Marks:** **B** built (file) · **D** decided (id, date) · **C** conflict (with what) · **O** open (with a 🟢 recommendation, taken until he answers) · **N** new (proposed here).

**Read for this lane, in full or by section:** `_wall-life.md` v5 + decisions `wall-life.md` (WL-01..20) + `refs_dev_30dez/README.md` · `world-container/_world-container.md` §0 + Clients · `media/_media.md` §0-§12, §110-§126, «Em falta» · `media/arquivo/decisions.md` MD-196, 216, 270 · `time/_time.md` v5, `integration_plan.md` §1, `panorama_strategy.md` · `markers/_markers.md` round 7 (U-REGION-1) · `settings/keys.md` · `_4.10_Map_Overlay_Study.md` (all) · `_4.12_Decision_Sheets.md` §2-§4 · `_4.3` (D5 portal, the stage table) · `_4.4` §3.8 (360), §4 (make) · `_4.1.5` §5 F · Lab `research/R6_wall_effects_feasibility.md` §2.6, `EFFECTS_ORGANISATION.md` §3 · `editor_index_audit/A4_planned.md` #73 · `PoiEditor/EditorIndex.json` (3.1.4, 3.1.5, 3.2, 3.3.4, 3.3.5, 5.1, 5.2, 6.3, 1.2.7) · Lab `world/wall-scene.js`, `wall-acts.js`, `wall-hosts.js`, `moment-plan.js`, `time-plan.js`, `time-loupe.js`, `time-control.js` (zoom picture), `geo-rise.js`, `story-plan.js`, `core/media.js` · Unity `Wall/Runtime/WallLife/Kit/` (U-LIFE-KIT-1, in progress), `WallLife/`, `Rules/WallLife/`, `Rules/World/WorldMatchRule.cs`, `WorldMediaRule.cs`, `WorldBudgetRule.cs`, `Data/WallLifeDocument.cs`, `Data/ZoneData.cs`, `Services/Runtime/Rules/Effects/EffectKinds.cs`, `Media/Runtime/Data/MediaKinds.cs`, `MediaRecords.cs`, `Media/Editor/MediaRecordRows.cs`, `Media/Runtime/Rules/OverTheWallRule.cs`, `Geo/Runtime/Data/WallGeoreference.cs`, `WallTime/Runtime/Rules/*` · app data `Apps/LivingRoom/Data`, `Apps/Panorama/Data` · git log to 43c95058e.

---

## 1. The finding in one page

Almost everything he asked on 30 Dec already has a home, often a decided one, but in four domains that never met in one picture. Nothing new is needed at the level of the model; what is missing is **one rule for «which owner draws this»**, a few data fields and the rounds that draw them.

**The one rule: four ways a media item meets the wall.** Every picture, clip, 3D model or 360 meets the wall in one of four ways. The way decides the owner, the data and the Editor row. Nothing else does.

| Way | What the visitor sees | Owner (draws it) | Verb / call | Built today |
|---|---|---|---|---|
| **ON** · a piece on the wall | a framed item lying on its tiles (or floating beside its place), with its own controls; the visitor can move it, close it, open its page | **World container** (`group.Lay`) + the Media item page | `world.verb` = `fit` (on `w:`, matched) · `float` · `pass` · `over` (MD-196, MD-270) | **B** (`WorldMediaRule`, `WorldMatchRule`, `PagePlace.World`; photo, video, 3D, gallery printer) |
| **AS** · the wall itself changes | no frame: the tiles change in place (colour returns, today's photo shows through, the cracks grow, the water rises); the grout stays on top | **Wall life** (kit recipe on a `LifeTarget`) and the **Time** patches on the same Repaint rung | `WallLife.Play(recipe, target, cue)` / an `EffectUse` with `media` | **B** kit entry + targets (U-LIFE-KIT-1, in progress); drawers **0** (U-WL-STAGE) |
| **THROUGH** · a window in the wall | a door or window of the painting opens onto another place: a 360 (then or now), a diorama; walking closer shows more; «Step in» surrounds you | **World container** (a piece fitted to a door/window region, a stencil body) + Media's 360 page for Step in | `fit` with `w:<region>`, body = a 360 window | **D** (R6 §2.6, `_4.3` D5 «later», MD-216 rec., index 5.2 «portals»); **B** only the 360 page (`PanoramaPiece`, Step in) |
| **SCREEN** · on the phone | the item page, Full, Step in, the gallery, the Animate page | **Media** (+ Album for Compose) | `Item.OpenIn(PagePlace.Screen)`; `media.place` | **B** (7 kinds; animation without painter) |

**And two things that cut across all four:**
- **When** = the wall's one clock (`TimeState`, Time D2: «never a second time value»). Every use has `when`; every record has `when` (Depicts). A then & now, a 360 pair, a simulation's acts and a reference engraving all ask the clock, never keep their own year. **B** (`WallLifePlayer.cs:64` plays a use only if its `when` fits; `TimeSpanRule.Overlaps` is U-TIME-PERIOD).
- **In what order** = a **moment** (6.3, `moments[] {parts:[{use, at_s}]}`, D11, WL «moments»): the only way to sequence things across the wall. A simulation is a moment whose parts are uses (AS), pieces laid beside (ON: the engravings) and clock moves (the acts are Years stops). **D** (Lab `moment-plan.js`, `wall-acts.js`); Unity **0** (D5: data rule, never Timeline).

**What each of his asks becomes, in one line each** (detail in §3):
1. **360 entry points** = THROUGH: a portal piece on a door/window region of a place; tap → the window grows (the container's fly) → Step in = the 360 page in Full; a then/now pair of 360s follows the clock, and «automatic continuous» is a Time journey that sweeps then → now.
2. **Then & now over wall areas** = AS when it should become the tiles (today's photo crossfades in place, the loupe, the wipe), ON when it is a piece to look at (the item laid on its spot with the drag line). One record, matched once.
3. **Before/after simulations with reference media** = a moment: AS parts (quake, water, fire recipes), clock moves (acts = stops), and ON parts (the 1757 engraving laid beside the zone with its credit and an honesty line). Already decided in pieces: the scene frame, the acts, the zoom stop's own picture.
4. **The developer's «any simulation over the wall»** = three levels he already has the nodes for: compose recipes on a target (3.1.5 / 3.2 / 3.3.5), import a clip made outside as a Media record and match it on the wall (5.1 › In the world + the Scene view's Match 3 points), order them in 6.3 Moments.
5. **The visitor's Compose** = Album's page with this domain's engine; then & now and a frozen simulation frame become postcard bases.

---

## 2. The hierarchy and its owners

The world container's four levels (`_world-container.md` §0.1: wall › zone › place › piece) plus the two that this domain adds (region, item surface). Each pure parent rule decides its children (R0); this domain never adds a level.

| Level | What it is (data) | ON (pieces) | AS (wall life) | THROUGH (portals) | Owner of the level | State |
|---|---|---|---|---|---|---|
| **Wall** | `wall.json` (plane, faces, standing, sections); `wall-life.json` (looks, uses, budget; **moments N**); `time.json`; `geo.json` (site) | the gallery printer on the wall (U-MD11); §26 «whole wall» pins (Media §11, O) | `LifeTarget.Wall`: R5 river and sky, R10 dusk, R9 quake, the show E2; every place enters `WallAnimating` (`PlaceGroupRule`) | — (a portal always belongs to a place or a zone) | World container (layer), Wall life (uses) | B container; B target; uses hand-written until U-WL-EDITOR |
| **Zone / section** | `zones/<id>.json` (`kind` section · find, `shape` WallShape, `spot`, `story`) | — (reserved, `ZoneWorldGroup` never made) | `LifeTarget.Zone(key)`: R3 wind on `tree` shapes, R4 by role, the quake on a section | a zone may own a portal (a city gate, the river mouth) via a region of the zone, **N** | Wall (3.2), Wall life (uses with `anchor` = the zone key) | B data (Panorama 3 zones); C 3.2 «Its Media · On the wall» = later (see §8, C4) |
| **Place (POI)** | `places/<id>.json` (`regions` with `role`, `on_wall[]`, `world.identity`, `built`, `lost_in`, `today`, `media`) | its item pages, 3D on its spot, On tap, the card on the wall | `LifeTarget.Place(id, plate)`: R6 highlight (Markers' «Spotlight» state calls it), R1, R2, R7, R8 | **its door/window region opens** (`role` window/door) | Places (3.3), Markers (state + region drawing U-REGION-1), Wall life (look) | B data; LivingRoom 0/26 with regions, Panorama 36/36 |
| **Region** (a place's or zone's shape) | `WallShape {key, type, knots, role, look}` | the `w:` target a piece fits on | the mask (`RegionMaskRule`, B) of every AS recipe | the stencil of a portal | Markers (drawing, states), Wall life (mask, roles) | B shape; roles: only `window` in the Lab (D4 O) |
| **Item (Media record)** | `media/<id>.json` (`kind`, `when`, `then_now`, `world`, `spot`, `panorama`, `animation`, `regions`) | itself, laid (`world.verb`) | `LifeTarget.Item` (the open item's picture, RT) · `animation.preset` = a recipe id | a `panorama` record is what a portal shows | Media (5.1); Wall life gives the painter (U-WL-ITEM) | B record; painter 0 (G-D6) |
| **Compose photo** | Album `album.compositions[]` | Compose pieces (`PlacingAids.Compose()`) | `LifeTarget.Photo` (R1, R2, R10 «looks», R3-R5 «life», R11 celebrate) | — | Album (page), Wall life (engine) | B target; page 0 |

**Who decides what (unchanged, written once):** look = the kit default only (1.2.7 › Wall life kit tokens; rule 8); content = the target's owner node; behaviour numbers = 1.2.8 In the world (client › wall › App tab › code, WP-67). Clients (Media, Guide, Markers, Stories, Time, Album) never draw an effect: they ask a recipe by id or an address (WL5 «A página demo»).

**The drawing order on the wall** (`WorldStackRule` rungs, B): TimeOfDay · Repaint · Patch · FlatAnimation · Highlight on the Surface; pieces above. Decided: Time's patch and R2 = the same Repaint rung and drawer (🔵 WL5 U-WL-STAGE). **N:** a portal's window body sits in **Opaque 3D** (it is a piece), its light spill in **Floating pieces** (Light material); a then & now crossfade in place is **Repaint**; a reference engraving laid beside is a **piece** (Float).

---

## 3. Each of his asks, integrated

### 3.1 360 entry points: zoom in and «enter» a then & now 360 / street view

**What already exists**
| Piece | Where | Mark |
|---|---|---|
| 360 item page: window on the stage, drag looks, pinch = field of view, double tap = entry view, «Turn with the phone», labels to the next rooms, numbered points, mini-plan with compass and cone, groups and order, **Step in** = full screen | `Media/Runtime/Page/Pieces/PanoramaPiece`, `PanoramaGroupRule`, `PanoramaPlanRule`, `PanoramaGyroRule`, `CommonSlotsRule.StepIn`; Editor 5.1 › 360 view | B (Media §110) |
| The record: `panorama {name, group, order, entry_view, north, links[] {to, yaw, pitch}, points[]}` | `MediaKinds.cs` `MediaPanorama` | B |
| Where a photo or 360 was taken: `spot {w, model, node, lat, lon, facing_deg}` | `MediaSpot`; Editor rows in `MediaRecordRows.cs:193-205` | B |
| 360 on the wall «fits as a window, drag inside looks, Step in = full» | MD-216 | D rec. · **C** with Media v2 §0 «360 e áudio ficam no ecrã» |
| Portal into the past: a door or window of the painting opens on a 360 behind a stencil; walking closer shows more; robust to tracking error; tier 1, 1-2 ms | Lab `research/R6` §2.6, `EFFECTS_ORGANISATION` §3 #1 (top wow-to-risk) | D research |
| `panorama_360` stage «Through the wall ★»: «Step in» surrounds the visitor, «Step out» brings back the wall; Editor: the kind's stage + a Window or door region role | `_4.3` D5 («an option; later»), table l. 264 | D later |
| Portals in the index: «Portal · Basic», «Portal · Before 1755», the cue Point at, the fallback to 360 | `A4_planned.md` #73 → 5.2 Looks by kind («Wall Life looks, portals, art styles») | D (index text only) |
| 360 of 1755: a Blender 360 render of a sourced blockout first (free), Skybox AI only with a month of Business | `_4.4` §3.8 | D rec. |
| Real 360 content on disk: Torre de Belém DGPC 3DVista tour, **77 nodes, 359 links with yaw, 8 plans**, 2048 equirects (46 MB) | `SM/places/torre_de_belem/tour_360/` (`integration_plan.md` §1.3) | B files · **O** licence «test use only» |
| LivingRoom 360: `m_lamp_4` «The tiled room»; Panorama `m_castelo_de_sao_jorge_8` | `Apps/*/Data/media` | B data |
| Street View: hand-off link «See it in Street View» (`GEO_WAY_RULES.url.streetview`, `Application.OpenURL`) | `_4.11:735` | D |
| Street View live in a window (M12): 10,000 free / month, then $7 per 1,000; no cache; Google logo; open photos (Commons, Mapillary) first | `_4.10` M12, §6.4 «kept for later» | D later |
| Today's spot of a place `today {state, at {lat, lon}, from, name_today}` | `_4.10` §5.3, `_4.12` §4 | D (Lab) · Unity only `today.state` |
| A portal kind / a Point-at cue in Unity | `EffectKinds.cs` (no `portal` kind; cues found…moment, no point-at) | missing |

**Integration (🟢 recommendations, N unless marked)**
- **A portal is a piece, not a wall life part.** It is MD-216's «360 fits as a window» laid by the container on a place's **door or window region** (`world.verb` = `fit`, `world.w` = `w:<place>/<region key>`), with a new body `PanoramaWindowContent` (inside-out sphere behind a stencil, GLES3-safe, `IPieceBody`) beside `PictureQuadContent` and `Object3DContent`. Wall life adds only its finish: the recipe **R12 «A window opens»** (Relief + Light: the frame lifts 0.3 cm, amber light spill `--ts-mat-life-light` #FFB347 on the sill, dust; Calm = still frame; Reduced = cut). Why: one owner for gestures, fly, Follow/Stay and loss (the container), no second 360 viewer, the Step-in flight already exists (`WorldFlyRule` wall ↔ screen). Resolves C1.
- **The visitor's flow** (no new page):
  1. At rest, a place with a portal shows a tiny glint at its door (the R12 «ajar» still, 1 showcase budget); the On tap of that place gets the button «Look through» (`TsIconButton`, kit icon 360).
  2. Tap the glint or «Look through» → the door region opens (R12), the window shows the 360 at its `entry_view` turned to the painting's heading; moving the phone parallaxes it (true parallax, the R6 «walk closer, see more»).
  3. Drag inside looks; the time line under it says the side shown («1755» / «Today»).
  4. **Step in** (the window's command, or pinch past 1.6×) → the container's flight wall → screen into the **360 item page in Full** (`PanoramaPiece`); the wall is behind; links walk to the next views (Torre: 77).
  5. **Step out / ‹** → the flight back, the door closes (R12 reversed), the wall as it was (`PathPage` restores).
- **Then & now 360 = the existing pairing, extended to the 360 kind.** `then_now.now` today is «a picture with the 2nd image» (MD-247/475). Extend: a `panorama` record may name its pair in `then_now.now` (another `panorama` record, same heading convention via `north`). Each side has its own `when`. **The side shown follows the wall's clock** (`TimeState` reading; `CoverYearRule`): before the «now» side's first year = then, else now; between the two the page offers the compare (Slide ‖ Fade, `media.compare`, B), as the picture then & now does.
- **«Automatic, continuous then → now»** = a **journey** (6.3, «A journey», D) over the pair's stops: the clock glides from the then year to today with `TimeSweepRunner` (B), the 360 crossfades as the clock passes, the look-around keeps the same heading; the visitor can still drag. In Calm: two stills with one fade; Reduced: a cut. No new player, no own year (Time D2). If he wants it without the clock (a looping crossfade), that is the item's own Fade, auto — 🟢 not recommended (two time sources).
- **Street View**: a third rung of the same window, never the first. The record's `panorama` side can be **live** (`source: streetview`, the pano id and heading only; no file; Google logo + «Report a problem» in the frame; Wi-Fi rule of the packs). The ladder (Lab `mediaRung`: file → twin → still) gives: live → an open photo (Mapillary / Commons, offline in the pack) → the place's still. Default in the pack = the open photo (library first, `_4.10` §6.1 3). Hand-off «See it in Street View» stays the free path.
- **What a 360 portal needs from data**: a door/window region on the place (`regions[] {role: "door"|"window"}`), a `panorama` record with `world {verb: fit, w: <region>}`, optionally its pair. The «Portal · Before 1755» look of the index becomes **R12 with the then side** — not a separate look (D8: same recipe, never one per style).
- **Phone cost**: one sphere + one 2048×1024 texture (~0.6 MB JPG on disk; ~8 MB as raw RGBA, ~1.2 MB as ASTC 6×6 with mips); one portal open at a time (the container's «1 Overlay» budget, `WorldBudgetRule`, B); the 360 page's gyro only in Full.

### 3.2 Then & now photos and videos laid over wall areas (Lisbon today, Panorama crops)

**What already exists**
| Piece | Where | Mark |
|---|---|---|
| Then & now item: two pictures with the year each side, Slide ‖ Fade, drag the handle; one slider for item page and card | `ThenNowPiece` (`TsCompare`), `ThenNowRule`; `then_now.now`; Editor 5.1 › Now | B (Media §111) |
| On the wall: then & now **fits** with the drag line (40 pt handle) | MD-216; code accepts, **no print** (Media «Estado por tipo», §8) | D · B partly |
| A piece matched on its spot by 3 point pairs (Horn), the 4th measures the error | `WorldMatchRule`, `world.match[]`; Scene view «Place it / Match 3 points» (0.5 Handles, R9 U-WC2-6) | B |
| The city through time (4 acts: c. 1700 · the quake · the rebuilding · today): act 4 = **today's river front crossfades in over the palace region** (CC BY 4.0 photo from the Tagus, cropped and graded to the box) | Lab `world/wall-acts.js`, `time-plan.js`; `hero/H7` | B Lab |
| Two Commons photos registered to the wall photo by homography (RMS ~1.1 px) | `hero/source/registration.json` | B tool |
| **The time loupe**: a round glass dragged over the wall; inside, another stop (today by default) with its patches and its lost places; «No change here»; «What changed» game | Lab `world/time-loupe.js` (W5, G3); Unity `WallTime/Runtime/Rules/Loupe/TimeLoupeRule.cs` (rule, no view); Editor 3.1.4 › The time loupe | D · B rule · Unity view 0 (Time «Lupa, jogos · L» after 20 Jan) |
| M7 the then/now **wipe** across the wall to today's city from the painter's eye; act 4 «Today shows: the photo · today's city · both» | `_4.10` M7, Lab `world/geo-rise.js`; Editor 3.1.5 › The scene's acts | D · B Lab |
| Time patches `time.json › patches.world` = repaint on the Repaint rung; the same drawer as R2 | WL5 U-WL-STAGE 🔵; `WhatChangedRule` (`TimePatch` PROPOSED) | D |
| R2 «Paint the building · real image» (today's photo, with credit) | WL-03 | rec. |
| A record's fit on the wall in the Lab: `fits {wall, box, frame0, feather_cm, grout, palette, cover}` | Lab `core/media.js` (P9.3) | B Lab · Unity **missing** |
| Panorama crops as «then» pictures (`castle_then.jpg` ↔ `m_castelo_de_sao_jorge_4`) | `Apps/Panorama/Data/media/m_castelo_de_sao_jorge_3.json` | B data |
| Torre then 1892 aligned «by eye» | `SM/places/torre_de_belem/media/then_1892_aligned.jpg` | B file, alignment unproven |
| Lisbon today photos (Baixa from the river, Castle + Praça, Belém aerial) as the «now» look target | `refs_dev_30dez` ref07-ref09 | refs only (credits unknown: not content) |

**Integration**
- **One record, matched once, two ways to show it.** A then & now record (`picture` with `then_now.now`, or a `video` with its pair) carries **where it fits once**, in `world {w, match[]}` (B). Then:
  - **ON** (the visitor looks at it): Media lays it as a piece (`fit`), handle on the wall (B, needs the print, Media §8).
  - **AS** (the wall becomes it): Wall life plays R2 «real image» or a Time patch with that record as `EffectUse.media`; the drawer reads the record's `match` to place the picture **inside the region mask**, grout re-laid on top, feathered edge. The clock decides the side (a use's `when`; the patch's stop).
  - 🟢 Lab's `fits.box` folds into `world.match` (+ three AS-only finishes `feather_cm`, `grout`, `palette` in a new `world.blend {}`), so there is never a second «where it sits» (C2).
- **Three visitor gestures for then & now on the wall, one engine:**
  1. **The clock** (Time bar): drag to «Today» → every AS then & now on the wall crossfades in place (Repaint rung, 250 ms, Time U-TIME-WALL's fade). This is act 4 generalised: any place with a today record joins.
  2. **The loupe** (W5, decided): the round glass shows the other stop inside it only. Same Repaint drawer, masked by a circle instead of the region (`TimeLoupeRule` B + a view). After 20 Jan with the Time «lupa» round; 🟢 pull it before 20 Jan only if U-WL-STAGE is done early (it is cheap once the Repaint drawer exists, and it is the most «magic» then & now gesture on a real wall).
  3. **The wipe** (M7): a vertical handle swept across a zone; inside left = then, right = now. The compare handle already exists in `TsCompare`; on the wall it is the same mask with a moving edge (Surface.revelar with a line origin, kit L2). Its door: Card › Animate › Wall (md-14) «Then & now» row, and a tour step.
- **Videos over an area**: a «now» clip (today's riverfront with moving boats) is a `video` record with `world.match`; ON = the video piece (B, md-13); AS = the Living panel (Lab part `video`, stacked-alpha MP4 / VP8 WebM alpha, the grout and palette re-laid; Unity VideoPlayer → RT → Surface material). **One video decoder at a time** (decided, «1 video of life on the wall»).
- **Lisbon today photos**: open-licence photos taken **from the river** match the painter's eye best (H7 lesson). They are Media records with credit (5.6) and `spot {lat, lon, facing_deg}` (B), so the same photo can also mark «where this was taken» (§26 whole-wall pins) and feed «Where is this today?» (M16).
- **Panorama crops**: the «then» side of a wall then & now *is the wall*; a crop record is needed only for the screen (item page, card). On the wall AS-form, only the «now» record is needed (the tiles are the «then»). 🟢 the Editor's «Make then & now from the wall» (5.1 › Now): one click crops the place's region from the wall photo into the then side (N, S).

### 3.3 Before/after simulations (1755 earthquake, tsunami, fire) that weave reference media in

**What already exists**
| Piece | Where | Mark |
|---|---|---|
| **The scene frame** (one for every scene, never a quake special): offered with its length («About 40 seconds»), Show me / Just tell me, takes the wall (Wall life suspended), Reconstruction label + How we know, Skip, lowered view, Solemn mood, haptic per rumble beat, the rebuilding line always follows | Lab `world/wall-scene.js` (P9.1-P9.2, calls 111, 113); Editor 3.1.5 › A scene (Told at, Scope Wall · Region, Length per depth, **Sensitive notice, Minimum age**, Haptics under Reduce Motion, The offer, The quiet line) | D · B Lab |
| **The acts** = stops of the Years axis (c. 1700 → 1755 → 1758 → today): the clock moves, markers follow | Lab `wall-acts.js`; Editor 3.1.5 › The scene's acts (per act: length per depth, line Fun · Expert, Calm still, **its media record**; Act 3 the new grid; Act 4 Today shows) | D · B Lab |
| **Moments** = a named order of existing uses at seconds; the show E2 | Lab `moment-plan.js` (D11); WL5 D5 `{use, at_s, for_s}` data rule, never Timeline | D (Lab, index 6.3) · O D5 · Unity 0 |
| **The zoom of 1755** (the hours of 1 November) with **a picture per stop**: «Le Bas's 1757 engravings at Noon and the day after, shown under the zoom's ruler as a print with its caption and credit, beside the scene's still on the wall» | Lab `world/time-control.js:211` (`tcZoomPic`); Editor 3.1.4 › Highlights › its stops «its picture»; `_4.12` §3 | D · B Lab · Unity `TimeZoomStop.picture` PROPOSED · moved to Wall life (Time v5) |
| A story beat showing Le Bas's engraving of the opera's ruins (1757, public domain), «myth or fact» | Lab `world/story-plan.js:164-185` | B Lab |
| R9 Quake level 1 (shake of the wall copy, cracks in the grout, dust with backlight, falling shards, low sound + vibration; Calm 3 frames; no onomatopoeia) · level 2 VAT after a tablet test | WL-10; U-LIFE-KIT-1 (Fissura material, `UiCueRecords.cs` quake cue, 88b03011d); sounds `sfx/quake/*` (ElevenLabs, with records, 🔵 30 Dec) | rec. · B in progress |
| «The earthquake» = a `w:` record of 40 s with transcript | MD-633 | D (Media lead), to do |
| The Guide shows / animates / lays with one verb: `show {target, says}`; addresses `w:paco/anim/fire`, `w:wall/quake` | MD-188/189, DC-211/213 | D |
| Tsunami, fire as recipes | — (`refs_dev_30dez` ref04-ref06 show them painted) | missing |
| Media honesty: evidence kind + certainty (`MEDIA_SURE` high/medium/low), disclosure label (EU AI Act Art. 50), «Reconstruction · AI», How we know | Lab `core/media.js`; D7 | B Lab · O D7 · Unity record has none of these fields |

**Integration**
- **A simulation = a scene (the frame) playing a moment.** No new engine. Three kinds of part, all already addressable:
  - **AS parts** — uses of recipes on a target: R9 quake (Fissura), **R13 «The water comes»** (N: Surface.fluir from the `river` role up a mask of order, spray particles, the wall copy darkens to −45 % at most, D2), **R14 «Fire»** (N: Light pools + embers particles + a smoke flipbook made outside on the Relief rung; glow by drawn halos, no bloom). Names and recipes: lane (b) decides how; lane (a) the look target.
  - **Clock parts** — an act = a Years stop; the moment moves the clock (`TimeState.SetTime` with a scene mover, N, beside the built `TimeMover.Ask` planned for the Guide), so the markers, the gallery and the card follow (Time D2). After the scene the wall stays at the last act until ⌂ (Lab behaviour, 3.1.4 Rules «Home after a pause»).
  - **ON parts — the reference media.** 🟢 A moment part may **show a media record**: the engraving (Le Bas 1757, the German broadsheets of 1755, the later tsunami paintings) is **laid by the container as a Float piece beside the zone it shows** (`group.Lay(item, PlacingAids.Visit())`, the same call as the gallery printer), framed, with its caption, credit and a **source chip** («Engraving · 1757 · drawn from accounts, exaggerates the wave»: its How we know, evidence `sure: low`). It stays 4-6 s, the voice line names it, then it tucks to the dock (the visitor can tap it → its item page). This is the Lab's zoom «its picture» generalised from the time ruler to the wall, and the Guide's `show m:<id>` inside a moment.
- **The moment part's shape** (🟢, resolves the D5 gap with the Guide's verb): `{show: <address>, at_s, for_s}`, where the address is a use (`w:wall/quake`, `w:<place>/anim/<id>`), a media item (`m:<id>`), or a stop (`t:<stop id>`). A use id alone stays valid (D5's `{use, at_s, for_s}` reads as `show: w:…`). One verb for the Guide, the moment and the story beat (MD-188/189).
- **His worry «the paintings exaggerate more than our simulation»** → honesty is data, not prose: each reference record has `evidence {kind: period_image, sure: low, how: «drawn in Augsburg from letters; the wave is larger than accounts say»}`; the chip shows «Period engraving» and, in Expert, «How sure we are · low». Our own simulation carries «Reconstruction · AI» or «Reconstruction» (D7). The sequence teaches the difference: the wall shows our measured version, the piece beside it shows how Europe imagined it in 1755.
- **Media item pages link back**: a reference record's page lists «Shown in · The earthquake (0:18)» (Media «Pontos e ligações», `opens`, backlink B); its `when` = 1755 so it enters the gallery when the reading overlaps (Time D2); Animate page (Media §9) lists the scene under «Wall».
- **Tragedy rules** (decided, keep): offered never forced, Sensitive notice + Minimum age (3.1.5), Solemn mood, no onomatopoeia, no Playful stickers (Playful = clouds and tremor marks only, WL-10), haptic 1 pulse in Reduced (🟢 30 Dec).
- **Phone budget**: the scene counts alone in the budget (Lab, 3.1.5); ≤ 1 decoder; the 6 ms GPU target (D6) applies to the whole moment; level 2 (VAT tiles falling) only after the tablet test.

### 3.4 What the developer builds in the Editor: «any kind of simulation over the wall», made here or imported

Three levels, all already nodes in the index (see §5 for rows). Nothing is keyframed in the Editor (WL5: «nada de keyframes nem curvas»).

| Level | He does | Where | Mark |
|---|---|---|---|
| **1 · Compose recipes on a target** | pick a recipe (R1-R14) on the wall, a zone, a place or an item; its cue (Focus, Tap, Button, Tour step, Time, In a moment); ▶ plays on the flat wall | 3.1.5 / 3.2 / 3.3.5 On the wall › + Add life (3 clicks); 1.2.9 › Animate / 5.1 › Animation for items | D (U-WL-EDITOR, after 20 Jan) |
| **2 · Import a clip made outside and match it** | add the file as a Media record (video with alpha, flipbook sprite sheet, depth layers, VAT bundle, glTF, 360, image sequence), its still, its code twin, its credit/AI record; **match it**: Scene view «Match 3 points» (3 pairs record ↔ wall, 4th measures, B) or «Fit the region» (the region's box); then use it with the recipe **«Play a clip»** (parts video / layers / agent / sound) on its target | 5.1 › each record › In the world + **Blend on the wall (N)** · 0.5 Scene view handles (B) · 3.3.5 › Plays · Make media for this use (D) | B match; D make flow; N blend + kinds |
| **3 · Order it** | a moment: parts at seconds (uses, a stop, a reference record), per depth length; or a scene (the frame) with acts | 6.3 Moments; 3.1.5 › A scene / The scene's acts | D (index; Lab B) · Unity 0 |

- **What an imported simulation must carry to be «matched on the wall»** (🟢, from the Lab record, P9.3; Unity lacks all of it): `world.match` (B) · `world.blend {feather_cm, grout, palette, frame0}` (N: grout re-laid so the grid never swims; palette locked to the panel; frame 0 grown from the wall) · `still` (Reduced, loading, thumbnails) · `fallback` (the code twin: a recipe id) · `make {how: upload|generate|blender|code|capture|stock|geo, tool, prompt, inputs, cost}` (the AI record is derived, never typed) · `evidence {kind, sure, how}` · `review` (Draft › In review › Approved; only Approved ship) · `tier` (Essential · Full · Showcase; DH-19 packs).
- **The import formats that fit Android GLES3 + URP-Performant** (facts from WL5 «Factos»; lane b owns the full table): stacked-alpha MP4 or VP8 WebM alpha (1 decoder) · flipbook PNG/KTX sheets (particles, smoke, fire) · depth layers PNG at cm (true parallax, the H3 trick) · VAT textures (OpenVAT runtime MIT) · glTF via glTFast (B, 6.19) · 360 equirect JPG · **not**: VFX Graph, Gaussian splats, Alembic, screen bloom, a whole-camera LUT.
- **«Make it fit» checks in the Editor** (Publish 9.x, N, passive): a moving record without a still · without a code twin · a box outside the wall · a reconstruction without How we know · inputs of unknown rights · a 2nd decoder in one moment · a 360 portal on a region without role door/window. (All Lab `mediaProblems` checks, B Lab.)
- **The demo before the client** (rule of the kit): each new part (portal window, clip blend, wipe, reference piece) first plays in **1.2.7 › Wall life kit** (demo page, no arguments) and, for pieces, in 1.2.8 In the world's demo stages (`WorldStatesDemo`), then the walls use it.

### 3.5 What the visitor does in Compose

**Exists:** Compose = Album's page, last level `compose/<base>`, on every item except 360 (MD-78, MD-254, MD-263); U-AL-COMPOSE-0 flow: Looks (R1/R2/R10 marked `visitor`) → Life (R3-R5 by role) → Pieces (wall cut-outs with R7 + Azu) → Celebrate (R11) → PNG 1080 × 1920 (D3 O: base = wall photo + pieces; share open, C in WL5 «Em falta» 6). Engine = `LifeTarget.Photo` (B).

**Integration (🟢):**
- **Then & now postcard**: from a then & now item › Compose, the base is the pair split by the handle where the visitor left it (the visitor's own wipe); Looks applies only to the then side; the year chips are burnt in with the credit (5.6).
- **«I was there» frame of a simulation**: from the scene's end (or its lowered view), Compose takes the frozen frame of the moment (the cracked wall still, Calm frame) as the base; Celebrate R11 is **off** for tragedies (the scene's Sensitive notice turns it off; the stamp «Lisbon · 1 Nov 1755» instead). 🔴 O: ask him whether a tragedy frame may be a postcard at all (🟢 yes, solemn, no confetti, no stickers).
- **360**: stays out of Compose (MD-254); a view of the 360 can be captured as a picture first (Step in › camera icon → a picture record in the album) — 🟢 later, not v0.
- **Reference engravings** are pieces the visitor may add to the postcard (they are records with credit), like the wall cut-outs.

---

## 4. Data shapes (one home each; additive, empty never written)

| Home | Field | Shape | Mark |
|---|---|---|---|
| `media/<id>.json` | `world` | `{verb fit·float·pass·over, w, depth, path[], stand_m, width_cm, frame, match[] {item, wall}}` | B |
| | `world.blend` | `{feather_cm, grout: bool, palette: "panel"|"", frame0: bool}` (AS only) | N (from Lab `fits`) |
| | `then_now.now` | a record id; **also on `panorama` and `video` kinds** | B picture · N other kinds |
| | `panorama.source` | `"" (file) | "streetview" {pano, heading}`; live never cached | N (`_4.10` M12 D later) |
| | `spot` | `{w, model, node, lat, lon, facing_deg}` | B |
| | `still`, `fallback`, `make {}`, `evidence {kind, sure, how}`, `review`, `tier` | as Lab `core/media.js` | B Lab · N Unity |
| `places/<id>.json` | `regions[].role` | + `door`, `window` (portal), `river`, `sky`, `tree`, `lamp`, `building`, `path`, `figure` | O D4 (only `window` exists, Lab) |
| | `on_wall[]` | `EffectUse {look, media, placement {anchor, box, path, height_cm}, cue, when, points}` | B class · data 0 |
| | `today` | `{state, at {lat, lon}, from, name_today}` | B `state` · D rest (`_4.10` §5.3) |
| `zones/<id>.json` | (none new) | zone uses live in `wall-life.json › uses` with `placement.anchor` = the zone key | 🟢 (C4) |
| `wall-life.json` | `looks`, `uses`, `budget` | B class; file 0 in apps | B |
| | `moments[]` | `{id, name, scene?, parts: [{show: address, at_s, for_s}], lengths {quick, classic, deep}}` | N (D5 + the show verb) |
| | `scenes[]` | `{id, told_at, scope wall·region, sensitive, min_age, acts: [{stop, media, line, calm_still}]}` (3.1.5 rows) | D (Lab) · N Unity |
| `time.json` | `axes[].highlights[].stops[].picture` | a record id (the zoom's own picture) | D (Lab) · N Unity |
| | `patches.world` | the Repaint uses of the clock | D |
| `geo.json` | `site {lat, lon, facing_deg, verified}` | B (`WallGeoreference`); points/warp of `_4.10` §5.1 = later | B / D later |
| `Services EffectKinds` | kind `portal`? | 🟢 **no new kind**: the portal is a piece (`world.verb` fit + window body) + recipe R12 | — |
| `EffectKinds.Cues` | `point` (Point at) | 🟢 later, with hand tracking; today Tap + Focus cover the portal | O |

---

## 5. Editor rows (where in the index; 3 clicks max; look never chosen here)

| Need | Node › row | State in the index | Mark |
|---|---|---|---|
| The finish of every recipe (portal opening, water, fire, wipe edge, reference piece frame) | **1.2.7 › Wall life kit** (`ap:wall-life-kit`): token groups + ▶ per recipe | decided (78e5d847a) | D |
| A portal on a place | **3.3.5 › On the wall › + Add life › R12 A window opens** (target = the place's door/window region; media = a 360 record) — or from the record: **5.1 › 360 view › In the world** (verb Fits a place, `w:` = the region) | 3.3.5 planned; 5.1 › In the world built | B/D · N row «Opens on» (the 360) |
| The door/window region | **3.3.2 › Region shapes and knots › Role** (U-REGION-1 drawer) | planned | O D4 |
| A 360 pair (then & now 360) | **5.1 › 360 view › Now** (the pair's other side), like 5.1 › Now for pictures | Now exists for pictures | N |
| Then & now on the wall, AS | **3.3.5 › + Add life › R2 Real image** (media = the then & now record) · or **3.1.4 › In the world › patches** (by stop) | planned · decided | D |
| «Make then & now from the wall» | 5.1 › Now › «Crop from the wall» (1 click) | — | N |
| The loupe | **3.1.4 › The time loupe** (On · Off, Opens on, Look, At Calm) | decided | D |
| Import a clip and match it | **5.1 › each record › In the world** (verb, place, size, frame, Best seen from, ▶) + **Blend on the wall** (feather, grout, palette, frame 0) · **0.5 Scene view › Handles › Match 3 points** | built (In the world, Handles) | B · N Blend |
| Make media for a use (AI, Blender, upload) | **3.3.5 › Plays · Make media for this use**; **3.3.4 › + Make media**; **5.1 › Review queue** | decided | D |
| A simulation (scene + acts) | **3.1.5 › A scene · The scene's acts** (each act: stop, media, lines, Calm still) | decided (index says «WallMoment (Timeline)») | D · **C** Timeline (C5) |
| The order of parts | **6.3 Moments › A show / A journey** (+ «Show a picture here» part = a reference record) | decided («Timeline» unityTool) | D · C5 · N part kind |
| The zoom's picture per stop | **3.1.4 › Highlights › its stops › Its picture** | decided | D |
| Zone life | **3.2 › Its Media · On the wall** (lists the zone's uses stored in wall-life.json) | later | C4 → 🟢 bring forward to U-WL-EDITOR |
| Map layers (Today's city, the 3D Baixa) | 3.1.5 › The map uses; 5.2 › Map layer looks | decided | D (after 20 Jan, `_4.10`) |
| Checks | **9.2 / 9.6** passive lines (§3.4 list) | partly (9.2 «Looks by kind») | N lines |

---

## 6. Settings keys

**🟢 No new visitor key.** Everything above reads keys that exist (`settings/keys.md`, 40 keys):
- `motion.reduce` (phone · full · calm · reduced) — every recipe's Calm/Reduced/still form; the portal's parallax off in Reduced; the 360 auto-journey = 2 stills in Calm, a cut in Reduced.
- `wall.life` (on) — ambient life only; a requested scene, a portal opened by a tap and the loupe always play (a request is not ambient: WL5 «Calm = loops parados, o pedido toca»).
- `sound.cues`, `sound.effects_volume`, `sound.vibration`, `sound.haptic_strength`, `sound.place` — simulation sound beds and haptics only through `UiCueService`/`IHaptics`.
- `media.place` (wall · screen) — whether a reference engraving opened from a moment opens on the wall or the screen; `media.compare` (slide · fade) — the then & now pair, 360 included; `media.gyro` — the 360 page; `media.plan360` — the plan in Step in; `visit.maps` — the «See it in Street View» hand-off.
- **Not keys** (author data or fixed rules): Sensitive notice / Minimum age (3.1.5), the live Street View rung (record + the packs' Wi-Fi rule, DH-21), the loupe's Calm default (3.1.4), the portal glint (budget).
- 🔴 O only if he wants it: «Live views (uses data)» — 🟢 not needed while the open photo is the default rung.

---

## 7. Navigation (pages, path, back)

| From | Action | Lands | In the path? | Back |
|---|---|---|---|---|
| Wall (base) | tap a portal glint or On tap › «Look through» | **state of the wall**: the window open on the place (no page) | no (a world state, like the On tap) | ‹ closes the window, then the On tap (WC §0.2 step 10 order) |
| Portal window | Step in | **360 item page, Full** (`m:<id>`), the page's own Step in state | yes: «Home › <place>» above, the page title = the 360 name (shown from the 3rd level, NB-95) | ‹ = Step out: the flight back to the window, `PathPage` restores |
| Card › Animate › Wall (md-14) / Guide `show w:wall/quake` / tour step / 3.1.5 cue Button | ▶ a scene | **wall playing** (md-29 dock: commands, read-along, hour pill) — a state, not a page | no | ■ or ‹ = «as you left it» (`PathPage`), clock stays at the last act until ⌂ |
| Wall playing | a reference piece appears; tap it | its **item page** (on the wall or screen by `media.place`) | yes «Home › <zone/place> › The earthquake» | ‹ back to the paused scene (resume asks, M2 «Continue / From the start») |
| Card › Media / gallery | a then & now tile | then & now item page | «Home › <place> › Media» | ‹ gallery, same filter |
| Item page | On the wall | the piece fitted on its spot (ON) | no | ‹ deletes the piece, then the page (WC order) |
| Item › Compose | — | `compose/<base>`, the last level | yes, last | ‹ back to the item |
| Time bar | drag to Today / tap «Today» stop | the wall's AS then & now crossfade; the loupe from the Time panel | no | ⌂ c. 1700 |
| Guide addresses (decided) | `w:<place>/anim/<id>`, `w:wall/<id>`, `m:<id>`, `d:<region>`; 🟢 new: `w:<place>/portal` → opens the window | — | — | — |

---

## 8. Conflicts and gaps found (each with a recommendation)

1. **C1 · 360 on the wall:** MD-216 (rec.) «360 fits as a window, Step in = full» vs Media v2 §0 and «Estado por tipo» «360 fica no ecrã» vs `_4.3` D5 «portal, later» vs index 5.2 «portals» as a look family. 🟢 One answer: the portal is MD-216's window piece on a door/window region (container), the finish is recipe R12 (Wall life), not a look family; Media's table changes «fica no ecrã» to «janela num lugar com porta/janela» when U-WL-PORTAL-1 lands.
2. **C2 · Two «where it sits» for a record:** Unity `world.match` (container) vs Lab `fits.box/feather/grout` (life hosts) vs `time.json › patches.world` placement. 🟢 `world.match` is the one placement; AS finishes in `world.blend`; a patch names a record, never a box.
3. **C3 · The Unity media record lacks the Lab's honesty and pipeline fields** (`still`, `fallback`, `make`, `evidence`, `review`, `tier`; the disclosure label) while D7 (AI art) and the reference-media honesty depend on them. 🟢 a Media round (U-MD-RECORD-2, S/M) before U-WL-ITEM; Media is the owner.
4. **C4 · Zone life:** WL5 says a use's target can be a zone (3.1.5 «alvo = a zona»); the index's 3.2 «Its Media · On the wall» is «later»; `ZoneWorldGroup` is reserved. 🟢 zone uses stored in `wall-life.json › uses` (anchor = zone key), edited from both 3.1.5 and a 3.2 row brought into U-WL-EDITOR; no zone file field.
5. **C5 · Timeline still in the index:** 3.1.5 `unity` «WallMoment (Timeline)», 6.3 `unityTool` «Timeline», Lab comments «a Timeline in Unity», vs WL5 D5 «Timeline never» (package not installed). 🟢 change the index text with U-WL-DOCS-2 to «moments data rule → the director»; D5 needs his yes.
6. **C6 · Moment part shape:** D5 `{use, at_s, for_s}` cannot show a reference picture or move the clock; the Guide's one verb is `show {target}`. 🟢 `{show: address, at_s, for_s}` (a use id reads as before). Open with D5.
7. **C7 · The zoom of 1755 / «A day in 1700» owner:** Time v5 moved them to Wall life, but no Wall life round builds the zoom ruler with its pictures (Time «Em falta» 5; WL5 «Em falta» 9). 🟢 U-WL-MOMENTS takes «the morning of 1 November» = a journey over the zoom's hours with each stop's picture shown as a reference piece; the ruler itself stays the Time bar's (`TsTimeBar` zoom form, Time owns the control).
8. **C8 · Portal look «Portal · Before 1755»** (index) vs D8 «same recipe in both styles, never one per style»: not a style conflict but a duplicate concept. 🟢 R12 with the then side; the name goes.
9. **C9 · Torre 360 tour licence** «DGPC 3DVista, test use only» — the best then/now 360 candidate cannot ship. 🟢 developer asks DGPC (outside task, §10); until then: LivingRoom `m_lamp_4` and a Blender 360 of a sourced blockout (`_4.4` §3.8).
10. **C10 · Compose of a tragedy frame:** Celebrate R11 (confetti) vs the scene's Solemn mood; nothing decided. 🟢 R11 off and a date stamp when the base comes from a scene with a Sensitive notice; ask him.
11. **Gap · roles:** portals need `door`; D4's list has `window` but not `door` (Lab «Window or door» = one role). 🟢 keep one role `window` labelled «Window or door» (as the Lab) — fewer roles.
12. **Gap · today's spot in Unity** (`today.at`, `name_today`) for Street View and «Where is this today?»: only `MediaSpot` on records has lat/lon. 🟢 not before 20 Jan; the portal uses the record's `spot`.
13. **Gap · the then & now on the wall has no print** (Media §8) — needed before any AS then & now is judged against the ON form.
14. **Gap · reference media records:** Le Bas, the 1755 broadsheets and tsunami paintings are not Media records in the apps (only Lab URLs in `story-plan.js`). 🟢 U-WL-ART adds 4-6 public-domain records with credit, `when` 1755-1757, evidence `period_image` + `sure`.

---

## 9. Rounds proposal (parallel by owner folder; nothing two agents share)

Order of the BOARD stays (markers + regions → wall life + Animate + Compose → Guide). Sizes S/M/L; «Unity» = needs the one Unity close (§6b step 5).

| Round | Owner folder | Size | Before 20 Jan? | Depends | Builds (6 dimensions) |
|---|---|---|---|---|---|
| **U-WL-DOCS-2** | `proj_guides`, `PoiEditor/EditorIndex.json` | S, no Unity | yes, first | this lane merged | the four ways (§1) written in `_wall-life.md`, `_media.md` 360 line (C1), index text Timeline → moments (C5), 3.2 row status (C4), new rows marked N |
| **U-MD-RECORD-2** | `Media/Runtime/Data`, `Media/Editor` | S/M | yes | — | data: `still, fallback, make, evidence, review, tier`, `world.blend`, `then_now` on panorama/video; Editor 5.1 rows; checks 9.2; no look |
| **U-WL-ART** (exists, extended) | `Apps/*/Data/media`, `Content/Media` | S, no Unity | yes | U-MD-RECORD-2 | + 4-6 reference engravings (PD), 1 today riverfront photo per demo zone (open, credited), the Torre «now» photo, a LivingRoom then/now 360 pair (draft) |
| **U-WL-STAGE** (exists) | `Wall/Runtime/WallLife/Templates` | M, Unity | yes | U-LIFE-KIT-1, U-REGION-1 | + the Repaint drawer reads `media` + `world.match` + `blend` (AS then & now), so act 4 and R2 real image are the same drawer |
| **U-MD-THENNOW-WALL** | `Media/Runtime/Page`, container clients only | S, Unity | yes | U-MD-TIDY | Media §8: then & now ON print, the drag line on the wall, size of the piece; prints 4 looks |
| **U-WL-PORTAL-1** | `Wall/Runtime/Panel/World` (body `PanoramaWindowContent`), `WallLife/Kit` (R12) | M, Unity | 🟢 yes if U-WL-STAGE closes by ~12 Jan, else first after | U-WL-STAGE, U-REGION-1 | design: R12 tokens in 1.2.7 demo; code: window body + stencil, Step in via `WorldFlyRule`; Editor: 3.3.5 R12 row + 5.1 «Opens on»; data: region role window, `world.w`; settings: reads only; nav: §7 rows 1-2 |
| **U-MD-360-THENNOW** | `Media/Runtime/Page/Pieces` | S, Unity | after | U-WL-PORTAL-1, U-TIME-PERIOD | the 360 pair follows the clock; compare in the 360 page; journey then → now (TimeSweep); Calm/Reduced |
| **U-WL-QUAKE-1** (exists, extended) | `Wall/Runtime/WallLife` (moments rule), `Wall/Runtime/Rules/WallLife` | M, Unity | yes (first to drop, D1) | U-WL-STAGE, D5/C6 | moments `{show, at_s, for_s}`; the scene frame; acts = stops; **reference pieces** via `group.Lay`; honesty chip; tragedy rules |
| **U-WL-WATER-FIRE** (in U-WL-MORE) | `Wall/Runtime/WallLife/Kit` | M, Unity | after | U-WL-QUAKE-1; lane b's art | R13 water, R14 fire; flipbooks/clips imported with `blend` |
| **U-WL-MOMENTS** (exists) | `Wall/Runtime/WallLife`, Editor 6.3 | M | after | U-WL-QUAKE-1, U-TIME-BAR | journeys, the morning of 1 November with each stop's picture (C7), the show E2 |
| **U-TIME-LOUPE** (Time's «lupa») | `WallTime/Runtime` view + the Repaint drawer | M, Unity | 🟢 after (pull before only if STAGE is early) | U-WL-STAGE, U-TIME-WALL | the glass view over `TimeLoupeRule`; What changed |
| **U-WL-EDITOR** (exists) | `Wall/Editor`, `PoiEditor` | M | after | U-WL-STAGE | + 3.2 zone life row, Blend row, «Crop from the wall», portal row, Match 3 points from 3.3.5 |
| **U-AL-COMPOSE-0** (exists) | `Album/` | M | if room | U-WL-STAGE | + then & now base, scene frame base (C10) |
| **U-GEO-1…4** (`_4.10` P10.M1-M4 in Unity) | `Geo/` | L | after (Jan 2027+) | georeference points | today's city layers, today spots, Street View live window, the 3D Baixa (`_4.12` §4 Q1 A) |

**Parallel without Unity now (§6b step 4):** U-WL-DOCS-2 · U-MD-RECORD-2 data classes (compile.py) · U-WL-ART · the R12/R13/R14 token rows and demo data. **One Unity close** after U-LIFE-KIT-1.

---

## 10. What the developer does outside (integration side only; lane b lists platforms)

1. **Ask DGPC** whether the Torre de Belém 3DVista 360 tour (77 nodes) may ship in the app (today «test use only»). Without it the then/now 360 demo uses a Blender 360 or the LivingRoom room.
2. **Pick 2-3 doors or windows** on the Panorama where a portal makes sense (a gate of the city, the palace door, the Torre) — a historian's choice, 10 min.
3. **Say yes/no** to: C1 (portal = window piece + R12), C5/C6 (moments, the `show` part), C10 (tragedy postcard), and whether Street View live is worth a Maps key later (`_4.10` Q3, still open).
4. **Today photos taken from the river** (open licence or his own, ferry Cacilhas–Cais do Sodré): the best «now» for the painter's eye; one per demo zone.

### Notas
