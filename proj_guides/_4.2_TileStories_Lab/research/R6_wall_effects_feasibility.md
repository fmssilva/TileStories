# R6 · Bringing a wall to life: a tracking and effects feasibility study (version 0, 2026-11-17)

For TileStories: a Unity 6 mobile AR heritage app for Lisbon, with a web design Lab. Visitors point their phones at azulejo panels
and building facades. This report asks which "artistic ways to bring a building to life" are feasible on a phone, at three scales:
**a point** (one figure, one tile), **a region** (a panel, a window, a doorway) and **the whole wall or facade**.

Context read (read only): `lab_src/SCREENS_MAP.md` (§1.1 camera, §1.3 regions, §1.4 markers, §1.5 Wall Life K1-K6, §1.6 On tap),
`lab_src/MEDIA_MAP.md` (§0-§1: the stage, `place_in_ar`, the Then & now stub with "4 corner points on the wall") and
`research/MEDIA_SOURCING.md` (shaders first, stacked-alpha video, "lift, look, lower", D8 still fallbacks, D9 "Lower the phone"
after 45 s, D13 Auto detail). The Unity framework already has a tracking seam: `Tracking/` with `WallArSurface`, `IWallTracker` and
`ImmersalWallTracker` (SCREENS_MAP §1.1).

Nothing was run, nothing was generated and no credits were spent. Facts carry a source. **(guess)** marks a judgement that was not
measured or not found in a source. **(computed)** marks my own arithmetic. Status is as of November 2026.

---

## 0 · Executive summary

1. **Tracking decides the art, not the other way round.** Effects that must sit on a tile's edge (a figure that moves inside its
   painted outline) need centimetre registration, which only image tracking gives, and only at close range (about 1-4 m for a 2 m
   panel). Facade-scale effects with a VPS land within roughly 5-30 cm (guess) and must be drawn with soft edges. Square-scale
   content from the Geospatial API can be off by up to ~5 m and 5° (Google's conservative figure), so it must stand free of real
   geometry: a ghost building, a portal, a soundscape.
2. **Azulejo walls are a hard case for image targets.** Every vendor says to avoid repeating patterns (ARCore, Vuforia), and pattern
   tiles (*padrão*) are exactly that. Glazed tiles also throw moving specular highlights. **Figurative panels (blue-and-white
   narrative scenes) are good targets; pattern facades are not.** For a pattern facade, track the building (VPS), not the tiles.
3. **Use three trackers by scale, behind the one `IWallTracker` seam the framework already has:**
   - image tracking (AR Foundation `ARTrackedImageManager`) for panels up to ~3 m;
   - **Immersal** (already in the framework, SDK 2.5.0) for facades and small squares, mapped by the team;
   - **ARCore Geospatial** (Android and iOS, through ARCore Extensions) for whole squares and lost buildings, if Lisbon has VPS
     coverage at that spot. Apple Location Anchors are a bonus at best: Apple does not list its cities, and its imagery excludes
     pedestrian-only streets. Niantic VPS 2.0 is alive but is a vendor risk after its 2026 pivot.
4. **The best wow-to-risk effects** are the ones that forgive registration error: a **portal into the past**, a **living panel
   re-drawn over itself** (full replacement, not a half-transparent layer), **one figure moving** on a clean plate, **sound zones**,
   a **rephotography before / after** that guides the visitor to the photographer's spot, **glaze glints and light sweeps**, and
   **particles**. The riskiest are full **relighting / time of day** and **depth-occluded characters at facade distance**.
5. **One effect, two backgrounds.** Each effect should take (a) a background picture and (b) a wall-to-screen pose. In AR they are
   the camera image and the tracker's pose; in the non-AR path and in the Lab they are the wall's reference photo and a fixed (or
   gyro-nudged) pose. Then every effect has its fallback for free, and the Lab previews the same shader logic.
6. **Prove tracking on three real walls before making any content** (§6): a figurative panel, a pattern-tile facade and a square.
   One week of field tests with a throwaway Unity test app, and a pass / fail sheet per wall.

---

## 1 · Tracking on azulejo walls

### 1.1 Image targets on tile panels

**What the vendors say:**

| Rule | ARCore (Augmented Images) | ARKit (image detection) | Vuforia (Image Targets) |
|---|---|---|---|
| Quality check | `arcoreimg` score 0-100; "at least 75" recommended | Xcode quality warnings; "high contrast works best" | 1-5 star rating, "aim for 4 or 5"; a heuristic only |
| Repetition | "Avoid images with repeating patterns" | not stated in the doc read | "no repeated motifs (even if rotated and scaled) or strong rotational symmetry"; a checkerboard cannot be told apart |
| Features | not too many, not too few; logos and line art perform poorly | sufficient detail; a plain image cannot be tracked | unique features covering as much of the target as possible, evenly spread |
| Size in frame | must "fill at least 25% of the camera frame" to be first detected | the physical size must be entered accurately, or the anchor sits at the wrong distance | minimum 320 px source image |
| Surface | -- | flat surfaces only; glossy surfaces reflect and interfere | (third-party: matte, not glossy) |
| Scale | up to 1,000 images per database, 20 tracked at once | images are a frame of reference; ARKit does not track a detected image's later moves in detection mode | free Basic plan covers Image Targets; Area / Model Targets are Premium |

Sources: [ARCore Augmented Images](https://developers.google.com/ar/develop/augmented-images),
[ARKit Detecting Images](https://developer.apple.com/documentation/arkit/detecting-images-in-an-ar-experience),
[Vuforia best practices](https://developer.vuforia.com/library/vuforia-engine/images-and-objects/image-targets/best-practices/best-practices-designing-and-developing-image-based-targets/),
[Vuforia forum on stars](https://developer.vuforia.com/forum/faq/how-can-i-improve-detection-and-tracking-stability),
[Vuforia pricing](https://developer.vuforia.com/pricing).

**What that means for azulejos (critical reading):**
- **Figurative panels** (a scene painted across many tiles in cobalt on white, often framed by a baroque border) have unique,
  well-spread features and strong local contrast. They should score well (guess: 70-90 on `arcoreimg`). The grout grid is a
  repeating pattern laid over the picture, but the picture breaks the repetition.
- **Pattern tiles** (*azulejos de padrão*: one 2×2 or 4×4 motif repeated over a whole facade) are close to the vendors' worst case:
  the detector sees many identical patches and cannot tell where it is. Crop the target to include something unique (a doorway,
  a plaque, a broken or replaced tile, a cornice) or do not use an image target at all.
- **Glaze glare.** Glazed tiles are mirrors at grazing angles. The highlight moves with the visitor, so the features under it vanish
  and reappear. In Lisbon's strong sun this is the first cause of lost tracking on a panel (guess, to be measured in §6). Mitigation:
  shoot the reference photo in **diffuse light** (overcast or shade), so the target holds the painting and not a highlight; ask the
  visitor to step a little to the side when the image is not found ("Step a little to the left, the sun is on the tiles").
- **Outdoor light.** The target is matched against a photo taken at one time of day. Hard shadows (a balcony, a tree, a tram wire)
  cut across the painting at other hours. Use **two or three reference images per panel** (morning shade, midday, overcast) in
  the same database; the 1,000-image limit leaves room.
- **Curved and uneven walls.** Many panels sit on slightly bowed walls, around corners or in stairwells. ARKit warns that a
  non-planar target may be found "at the wrong location". Split long or bent panels into flat sections, one target each.
- **Distance and scale (computed).** With a phone's horizontal field of view of about 65° (guess for a typical main camera), the
  frame is about 1.27 × the distance wide. A target that must fill 25 % of the frame (ARCore) must span about half its width. So a
  **2 m panel is first detected from about 3 m or closer**; a 0.6 m single figure from about 1 m; a 20 m facade from about 30 m.
  Once found, tracking holds further out, but jitter grows with distance (guess).
- **Change over time.** Panels get restored, cleaned, graffitied, scaffolded or lose tiles. The reference photos need a review date
  (the Media Library's review state fits, MEDIA_SOURCING §1).

**Verdict:** image tracking is the right trigger for **a point and a region** (a panel up to ~3 m), on figurative panels, with
diffuse reference photos, several lighting variants and flat sections. It is the wrong trigger for a pattern-tile facade and for
anything seen from more than ~5 m (guess).

### 1.2 Whole-facade and square anchoring

| System | What it is | Lisbon? | Accuracy | Status, Nov 2026 | Fit for TileStories |
|---|---|---|---|---|---|
| **ARCore Geospatial API** (+ Streetscape Geometry, rooftop and terrain anchors) | Google's VPS built on Street View imagery; works on Android and iOS via ARCore Extensions for AR Foundation | "spans nearly all countries"; **Lisbon not confirmed in any source found**; Street View covers central Lisbon well (guess), so VPS is likely there (guess). Check per spot with the VPS availability API | conservative: about 5 m and 5° under typical conditions; often sub-metre and sub-degree; yaw varies with VPS data at the spot | live; free within quotas (1,000 sessions/min, 100,000 requests/min per project); camera and location go to Google, with a mandatory disclosure | **the square and the lost building**; Streetscape Geometry (building LOD1 / LOD2 meshes) gives occluders and hit tests |
| **Apple Location Anchors** (`ARGeoTrackingConfiguration`) | Apple's VPS from Look Around imagery; A12+ with GPS | "over 20 countries, including many metropolitan areas in ... Europe"; **no city list published**; imagery is from car-accessible streets and **excludes pedestrian-only areas** | not published (guess: metres) | live but not expanding visibly | a bonus on iOS where `checkAvailability` says yes; never the only path. Rua Augusta and Alfama's lanes are pedestrian (likely excluded) |
| **Immersal** (Hexagon) | build your own point-cloud map of a place (phone or 360 camera), then localize on device or in the cloud | anywhere you map | cm-level claimed by the vendor (guess: 5-30 cm in practice outdoors) | Unity SDK 2.5.0 current; Free (100 images/map), Pro $99/month (500 images/map, commercial), Enterprise custom | **the facade**; already in the framework (`ImmersalWallTracker`); on-device localization keeps camera frames on the phone |
| **Niantic Spatial VPS 2.0** | global 3DoF positioning without scans; near-cm 6DoF where mapped with Scaniverse | needs your own Scaniverse scans for 6DoF | company claims, no independent validation | launched 8 Apr 2026 with NSDK 4.0; Lightship.dev shut 28 Feb 2026; 8th Wall hosted services end 28 Feb 2027 and its engine excludes VPS; the company pivots to enterprise and "physical AI" | **watch, do not adopt now**: vendor and pricing risk (credit plans from free to $50/month, enterprise custom) |
| **Vuforia Area / Model Targets** | a scanned space or a CAD model as the target | anywhere you scan | good indoors (guess); outdoor facades are not its design case (guess) | Premium plan only (quote) | not recommended: Immersal already fills the slot |
| **MultiSet** | another scan-your-own VPS with a Unity SDK (v1.11, Feb 2026) | anywhere you map | vendor claims | live | a fallback vendor if Immersal fails the test |
| **Snap Custom Landmarkers** (Lens Studio) | facade-anchored lenses with a building mesh, custom textures, occluder mode | anywhere you map | good enough for facade lenses (observed in Snap examples) | live; Landmarker templates "not offered for commercial use" | a free **prototyping channel** to show the developer a facade effect on a real Lisbon wall before Unity work; not for the app |

Sources: [ARCore Geospatial](https://developers.google.com/ar/develop/geospatial),
[VPS availability](https://developers.google.com/ar/develop/unity-arf/geospatial/check-vps-availability),
[Geospatial pose](https://developers.google.com/ar/develop/unity-arf/geospatial/obtain-device-pose),
[Geospatial quota](https://developers.google.cn/ar/develop/c/geospatial/api-usage-quota?hl=en),
[Streetscape Geometry](https://developers.google.com/ar/develop/unity-arf/geospatial/streetscape-geometry),
[ARCore privacy requirements](https://developers.google.com/ar/develop/privacy-requirements),
[ARGeoTrackingConfiguration](https://developer.apple.com/documentation/arkit/argeotrackingconfiguration),
[Immersal developer portal](https://developers.immersal.com/), [Immersal pricing](https://immersal.com/pricing),
[Immersal SDK overview](https://developers.immersal.com/docs/immersal-sdk/),
[8th Wall transition](https://info.nianticspatial.com/blog/8th-wall-update-engine-distribution-and-open-source-plans),
[Lightship migration FAQ](https://www.nianticspatial.com/faq/scaniverse-lightship-migration),
[Niantic Spatial VPS 2.0 (Auganix)](https://www.auganix.org/?p=18261), [Niantic Spatial pricing](https://www.nianticspatial.com/pricing),
[GeekWire on Niantic Spatial](https://www.geekwire.com/2026/from-pokemon-go-to-physical-ai-niantic-spatial-unveils-its-global-3d-mapping-platform/),
[MultiSet changelog](https://docs.multiset.ai/quick-access/changelog/version-1.11.0),
[Snap Landmarker guide](https://developers.snap.com/lens-studio/references/templates/landmarker/guide),
[Snap Custom Landmarkers](https://newsroom.snap.com/custom-landmarkers-launch-in-lens-studio).
The search for Google's Unity guide also returned the line "approximately 5 meters ... and 5 degrees"; I could not reopen that
exact page, so treat the figure as Google's conservative bound, not a measured Lisbon value.

**Critical notes:**
- **GPS in Lisbon's old town is poor** (narrow, steep streets in Alfama, Mouraria and Bairro Alto; urban canyons). Any path that
  leans on GPS alone will drift by tens of metres there (guess, common urban-canyon behaviour). VPS or a team-made map is mandatory
  below the Baixa's open squares.
- **Lisbon's VPS coverage is unknown, not unlikely.** The VPS availability call takes a latitude and longitude, so the team can
  check every candidate spot from a desk before going out (§6, step 0).
- **Google's Photorealistic 3D Tiles** (used by Geospatial Creator for authoring) may not be stored or shipped (MEDIA_SOURCING §2):
  authoring preview only.

### 1.3 Hybrids: GPS + plane + image refinement

The robust pattern is a **coarse-to-fine chain**, each stage handing over to a more precise one and never blocking on it:

1. **GPS + compass** (any phone): "you are near the Casa Ferreira das Tabuletas". Unlocks the place, the sound zone and the card.
   Accuracy: tens of metres, heading ±15-30° (guess).
2. **Geospatial VPS or Immersal** (when available): places the facade and the square to within decimetres (Immersal, guess) or
   metres (Geospatial). Unlocks facade-scale and square-scale effects.
3. **Plane detection** (AR Foundation vertical planes): gives the wall's plane, so a portal or a particle field can sit on it
   even when step 2 is missing. Unlocks free-standing effects without knowing where on the wall you are.
4. **Image refinement**: when the visitor walks up to a panel, the tracked image snaps the panel's pose to centimetres; the content
   that was placed by step 2 or 3 eases (not jumps) to the refined pose over ~0.3 s (guess).
5. **World tracking holds it.** Once refined, the content is parented to a world anchor, so it stays when the image leaves the frame
   (ARKit's own advice: use a detected image as a frame of reference, not as a thing to follow).

### 1.4 What works at each scale

| Scale | Example | Primary trigger | Secondary | Registration needed | Realistic error (guess) | Effects that fit |
|---|---|---|---|---|---|---|
| **A 2 m tile panel** (point / region) | a figurative panel at street level | image target (2-3 lighting variants, flat sections) | Immersal map of the street | < 1 cm on tile edges for in-outline animation | 2-10 mm close up, jitter at 4 m+ | living panel, one figure moves, glaze glints, before / after, a portal in the panel |
| **A 20 m facade** (wall) | a tiled building front, often pattern tiles | Immersal map (made by the team, several light conditions) | Geospatial + Streetscape LOD2, plane | 5-30 cm acceptable with soft edges | 5-30 cm (Immersal), 1-5 m (Geospatial) | window glows, light sweeps, tiles spreading, particles, sound |
| **A whole square** | Praça do Comércio (the lost Paço da Ribeira) | Geospatial anchor (if VPS) or Immersal map of landmarks | GPS + compass + manual "align" gesture | 1-5 m acceptable if the content stands free | 1-5 m | lost building rising (ghost), portal, sound zones, weather |

---

## 2 · The effect families

Shared Unity base for all of them: Unity 6, URP, AR Foundation 6.x (`ARSession`, `ARCameraManager`, `ARTrackedImageManager`,
`ARPlaneManager`, `ARRaycastManager`, `AROcclusionManager`, `ARAnchorManager`), ARCore Extensions (Geospatial, Streetscape, Scene
Semantics), the Immersal SDK, glTFast for models (as the framework already does) and stacked-alpha H.264 video
(MEDIA_SOURCING §1). Frame budget: plan for **30 fps (33 ms)** in AR on Android, because the camera feed is usually 30 fps there
(guess, device-dependent), and spend no more than **~8 ms of GPU on effects** on a mid-tier phone (guess, to be measured).

**The uniform fallback (proposed):** every effect is a component with two inputs, `Background` (a texture) and `WallPose` (wall
plane to screen). AR feeds the camera image and the tracker's pose. **Photo mode** (the app's non-AR path and the Lab) feeds the
wall's reference photo and a fixed pose, nudged by the gyro for parallax. The effect code does not know which one it got. In the
Lab this is W's panorama wall with a WebGL shader on it (SCREENS_MAP §1.2).

### 2.1 Overlay animation registered to the artwork ("living tiles", Wall Life K1 repaint)
- **How:** a quad at the tracked image's pose and physical size, drawing an animated version of the panel: shader motion (flow map
  for water and clouds, sine sway for trees, glints) or a stacked-alpha clip; a static **grout and glaze layer** on top so the tile
  grid never warps (MEDIA_SOURCING §1).
- **Key design choice: replace, do not overlay.** A half-transparent animated layer over the real panel shows a double image when
  registration is off by a few millimetres. A **full re-draw of the panel area** (opaque, colour-matched) shows only a small shift.
  Colour-match it to the camera with AR Foundation light estimation (average brightness, colour correction) or by sampling the
  camera image around the panel (guess: the second is more faithful outdoors).
- **Unity path:** `ARTrackedImageManager`, URP Unlit Shader Graph (flow map, flipbook), `VideoPlayer` to RenderTexture for clips.
- **Device:** any ARCore / ARKit phone (tier 1). **Cost:** very low (one quad, one texture).
- **Fails when:** the target is not found (glare, distance), the panel is curved, the sun cuts hard shadows across it (the re-draw
  then looks "lit wrong"), people stand in front (the re-draw paints over them).
- **Fallback:** the same shader on the reference photo (photo mode), and a still under Reduce Motion (D8).

### 2.2 Region masks: only one figure moves (Wall Life K2 cloth, K4 agent)
- **How:** a mask for the figure (from the Editor's region polygons, SCREENS_MAP §1.3), a **clean plate** (the panel with the figure
  painted out), and the moving figure as a separate layer (2D Animation rig, or a masked video). Without the clean plate, the real
  figure stays visible behind the moving copy: the commonest failure of "moving murals" (guess, widely seen).
- **Unity path:** image tracking; Shader Graph with a mask texture; 2D Animation / PSD Importer or a stacked-alpha clip; Animator
  trigger on focus (Wall Life triggers).
- **Device:** tier 1. **Cost:** low at runtime; **the clean plate and the rig are the real cost** (an artist or an AI inpaint plus
  review, per figure).
- **Fails when:** registration slips by more than the mask's feather; the figure is small and far (under ~5 % of the frame, guess).
- **Fallback:** photo mode.

### 2.3 Facade "projection mapping" looks
Three looks, one rule: **adding light is forgiving, removing light is not.**
- **Light sweeps and glaze glints** (additive): a bright band crosses the wall along a world-space direction, brighter on the glaze.
  Error of decimetres is invisible because the band is soft. Tier 1 on a panel (image target), tier 1-2 on a facade (Immersal).
- **Window glows** (additive): the Editor draws window regions on the facade; each gets a warm glow, flicker, a silhouette at dusk.
  Needs the facade pose to ~10 cm (Immersal). Best at dusk; nearly invisible in midday sun (the camera exposes for the bright wall).
- **The facade melting into tiles / tiles spreading** (replacing): a wave of azulejos grows across plain plaster. Needs a facade
  proxy mesh (ProBuilder, or the Immersal map's mesh, or Streetscape LOD2) and a screen-space pass that modifies the camera image
  inside the facade mask (a URP renderer feature). Error shows at the facade's outline: feather the edge and let the wave stop short
  of corners. Tier 2.
- **Night mode** (removing light): darkening the real facade needs the camera image itself to be processed (multiply inside the
  mask). Sky and street stay bright unless also processed, so it reads as "a dim filter", not night (guess). Ranked low.
- **Unity path:** facade proxy mesh as a depth-only occluder plus emissive materials; URP Full Screen Pass / renderer feature for
  camera-image edits; Timeline for the sequences.
- **Fails when:** pose error > feather; sunlight washes out additive light; low-end GPUs choke on full-screen passes (overdraw on
  tile-based GPUs).
- **Fallback:** photo mode at a dusk photo of the facade.

### 2.4 Depth and occlusion
- **What exists:** AR Foundation's `AROcclusionManager` gives environment depth on ARCore and ARKit; **human segmentation
  (stencil and depth) is ARKit only** ([Unity platform support](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.1/manual/features/occlusion/platform-support.html)).
  ARKit's `sceneDepth` needs a **LiDAR** device ([ARFrame.sceneDepth](https://developer.apple.com/documentation/arkit/arframe/scenedepth));
  people occlusion runs on A12+ without LiDAR (guess from Apple's long-standing requirement). ARCore Depth works without a sensor
  on capable devices, range **0-65 m, most accurate at 0.5-5 m**, and needs the visitor to move the phone first
  ([ARCore Depth](https://developers.google.com/ar/develop/depth)). ARCore **Scene Semantics** labels each pixel (sky, building,
  tree, road, person...), **outdoors only, portrait only** ([Scene Semantics](https://developers.google.com/ar/develop/scene-semantics)):
  this is Android's answer to a person mask and a sky mask (guess: Android only in the Unity extensions).
- **Critical point:** at facade distances (10-20 m) estimated depth is coarse. For the wall itself, the **proxy mesh as an
  occluder** is exact and cheap. Sensor depth matters for **things between the visitor and the wall**: passers-by, a tram, a
  lamp post. Use human segmentation (iOS) or the Scene Semantics person label (Android) for people.
- **Effects it enables:** a character steps out of the panel and walks behind passers-by (Wall Life K6 guest); a lost building
  hidden by real buildings in front of it (Streetscape LOD2 as occluder).
- **Device:** tier 2 (Depth / segmentation-capable), tier 3 for LiDAR quality. **Cost:** depth adds GPU and CPU load (guess: 2-4 ms).
- **Fails when:** crowds (constant mask flicker), low light, fast motion, fine structures (railings, wires).
- **Fallback:** draw without occlusion but keep characters inside the panel's area, where nobody stands between.

### 2.5 Particles and weather (Wall Life K5)
- **How:** pigeons lifting from a cornice, jacaranda blossom (Lisbon in May), dust in a sunbeam, rain streaks running down the
  glaze, the 1755 dust (handle with care: it is a disaster with tens of thousands of dead).
- **Unity path:** the built-in **Particle System**, not VFX Graph: Unity's own docs say VFX Graph "isn't out of preview for mobile
  platforms" and does not support OpenGL ES; it needs compute and SSBOs (Vulkan / Metal), and driver issues are reported
  ([VFX Graph requirements](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.3/manual/System-Requirements.html),
  [Unity forum](https://discussions.unity.com/t/vfx-on-mobile-with-unity-2022-3/951037)). VFX Graph only as a tier-3 extra.
- **Device:** tier 1. **Cost:** low if particles are few and small; **full-screen alpha particles are the classic mobile GPU
  killer** (overdraw). Cap the count and render at half resolution on low tiers (guess).
- **Fails when:** too many near the camera; anchored to a wrong plane (particles "fall" through the street).
- **Fallback:** photo mode; a still frame under Reduce Motion.

### 2.6 Portals into the past
- **How:** a doorway or a window on the wall opens onto the past: a 360 panorama or a small 3D diorama behind a stencil mask.
  Walking closer shows more, as through a real window.
- **Unity path:** URP stencil (Render Objects feature or a stencil Shader Graph), an inside-out sphere for 360 (the card already has
  `PanoramaBlockView` and `PanoramaViewRule`, MEDIA_MAP §1.3); anchored by an image target, Immersal or a vertical plane raycast.
- **Why it is robust:** the frame sits on the wall but its inside is virtual, so a few centimetres of error read as "the frame is
  hand-placed". Even plane-only placement works.
- **Device:** tier 1. **Cost:** low (one sphere, one texture of 2-4K).
- **Fails when:** the panorama is low resolution; the visitor steps "through" (handle it: switch to a full 360 view).
- **Fallback:** the 360 panorama block in the card (exists in Unity).

### 2.7 A lost building rising
- **How:** the Paço da Ribeira, the Ópera do Tejo or the Patriarcal rises as a ghost in its square, then solidifies; the visitor
  walks around it.
- **Unity path:** GLB via glTFast with LODs (MEDIA_SOURCING tier A), anchored by an `ARGeospatialAnchor` (terrain anchor) or an
  Immersal map of the square; Streetscape LOD2 meshes as occluders for buildings in front; a dissolve shader on Timeline.
- **Critical:** with 1-5 m and up to 5° error, the building can float off its footprint or face the wrong way. Design so error
  does not show: a translucent "ghost" look, no contact with real buildings, a footprint drawn on the ground as part of the effect,
  a short manual "align" nudge for the visitor. The historian's confidence label (MEDIA_SOURCING §1) must show.
- **Device:** tier 2 (Geospatial needs a GPS phone; occlusion helps). **Cost:** heavy (a model of 1-2 MB compressed, 50-150k
  triangles at LOD0, guess); the thermal budget limits it to ~60 s.
- **Fails when:** no VPS at the spot; crowds; bright sky washing out a translucent model.
- **Fallback:** the rising clip and the 3D model in the card (P5's plan), or photo mode over a photo of today's square.

### 2.8 Before / after wipes on the real wall
- **How:** an old photograph, engraving or tile drawing of the same wall, warped onto the wall by its **4 corner points** (the
  MEDIA_MAP Then & now stub), with a wipe the visitor drags.
- **Rephotography twist:** an old photo was taken from one spot. Overlaid from anywhere else, its perspective is wrong. So guide the
  visitor to the photographer's spot with a ghost outline ("Step back until the outlines meet"), then the wipe is perfect.
- **Unity path:** image target or Immersal; a quad warped by a homography (or a mesh with 4 corners); a wipe shader;
  `CompareWipeRule` shared with the card (MEDIA_MAP §1).
- **Device:** tier 1. **Cost:** very low.
- **Fails when:** the source picture's viewpoint is far from any safe standing spot (a street with traffic, see §3).
- **Fallback:** the card's before / after block (exists in Unity).

### 2.9 Relighting and time of day
- **How:** the facade at sunset, by candlelight in 1750, under the 1755 fire glow. Needs the sun's real direction (computed from
  date, time and position: a solar-position formula, cheap and reliable), the facade's normals (proxy mesh), a camera-image pass to
  re-tint the real wall, and ideally a sky mask to change the sky (Scene Semantics on Android; no ARKit equivalent found, so iOS
  would need a custom ML model, guess).
- **Critical:** the real sun's shadows stay in the camera image. A "sunset" over a midday-lit wall with hard noon shadows looks
  fake. Only the **soft versions** work: a warm grade, a glow, a dusk scene played at dusk.
- **Unity path:** URP main light from a solar calculator; light estimation (`ARCameraManager.frameReceived`, ARCore Environmental
  HDR) for the virtual objects; a URP Full Screen Pass for the camera grade; ARCore Extensions semantics for the sky.
- **Device:** tier 2-3. **Cost:** medium to high (full-screen passes, segmentation).
- **Fallback:** photo mode with pre-made day / dusk / night photos (a crossfade): cheap and honestly more beautiful.

### 2.10 Sound zones
- **How:** the 1700s market, church bells, the river, a fado line: a soundscape that plays when the visitor enters a zone and is
  louder toward its source.
- **Unity path:** GPS geofence (`Input.location`) for the zone; 3D `AudioSource` on the wall's anchor when AR is on; captions for
  every spoken line; the "period sound bed is Off until chosen" rule (D12).
- **Device:** tier 0 (any phone, no AR). **Cost:** negligible GPU; audio files 0.5-2 MB a zone (guess).
- **Fails when:** GPS drifts in narrow streets (zones must be generous, 20-40 m, guess); street noise masks quiet beds.
- **Fallback:** it is its own fallback; plays in the card and on the map.

### 2.11 Families at a glance

| Family | Trigger | Registration need | Min tier | GPU cost (guess) | Main failure | Fallback |
|---|---|---|---|---|---|---|
| Living panel (re-draw) | image | < 1 cm | 1 | 1-2 ms | glare, distance | photo mode, still |
| One figure moves | image | < 1 cm + feather | 1 | 1-2 ms | no clean plate, slip | photo mode |
| Light sweep / glints | image or Immersal | dm | 1 | 1 ms | washed out in sun | photo mode |
| Window glows | Immersal | ~10 cm | 1-2 | 1-2 ms | daylight | dusk photo |
| Tiles spread / melt | Immersal + proxy | ~10 cm + feather | 2 | 3-5 ms | outline error | photo mode |
| Depth-occluded figure | image + depth | cm + depth | 2-3 | 3-5 ms | crowds, range | stay inside panel |
| Particles / weather | plane or any | none to dm | 1 | 1-4 ms | overdraw | photo mode |
| Portal | image, Immersal or plane | cm-dm | 1 | 1-2 ms | low-res 360 | card 360 |
| Lost building | Geospatial or Immersal | 1-5 m tolerated | 2 | 4-8 ms | no VPS, washout | card clip / model |
| Before / after | image or Immersal | cm + spot | 1 | < 1 ms | unsafe spot | card wipe |
| Relighting | Immersal + proxy + semantics | dm | 2-3 | 4-8 ms | real shadows | photo crossfade |
| Sound zones | GPS | 20-40 m | 0 | ~0 | GPS drift | card audio |

---

## 3 · Robustness and comfort

### 3.1 What breaks outdoors
- **Sun glare** on glaze (lost features, §1.1) and on the **screen** (the visitor cannot see the effect). Use bold, high-contrast UI
  over the camera, avoid thin cobalt-on-white text, and favour effects that read in bright light (motion, silhouettes) over subtle
  colour (guess).
- **Crowds:** people stand in front of famous panels (Santa Luzia's viewpoint, the Chiado). They occlude the target, break depth
  masks and get painted over. Keep the trigger on parts above head height when possible; human segmentation on iOS, Scene
  Semantics' person label on Android.
- **Shaking hands:** image poses jitter, more with distance. Smooth the pose (a low-pass "One Euro" style filter, guess) and lock
  content to a world anchor after the first good detection, correcting softly.
- **Low-end Android:** many cheap phones are not ARCore certified at all; others lack Depth; camera at 30 fps; thermal throttling.
  A study found phones running AR/VR kept heating through a 20-minute test despite frequency scaling, with the camera as the main
  energy cost of mobile AR ([SUNY thermal analysis](https://researchconnect.suny.edu/en/publications/a-smartphone-thermal-temperature-analysis-for-virtual-and-augment/),
  [MAR characteristics](https://arxiv.org/pdf/1904.09814.pdf)). Consequence: the **"lift, look, lower" rule (under a minute, D9 at
  45 s) is a technical requirement, not only a comfort one.** The Auto detail level (D13) should pick the tier at start-up from
  the AR Foundation descriptors (`environmentDepthImageSupported`, etc.), not from a device list.
- **Traffic and trams:** Lisbon facades often face narrow streets with trams (line 28 through Alfama and Graça). An effect that
  needs a 20 m facade in frame invites people to step back **into the road**. Every facade effect needs a **safe standing spot**
  set in the Editor (a pavement, a square, a viewpoint), and the guide says where to stand. Apple asks apps to keep people aware of
  their surroundings ([ARGeoTrackingConfiguration](https://developer.apple.com/documentation/arkit/argeotrackingconfiguration)).
- **Theft and attention:** holding an expensive phone up in crowded tourist spots is a known pickpocket moment (guess, common
  advice for Lisbon). Short moments help again.

### 3.2 Comfort and accessibility
- **Holding the phone up:** arm-raised postures cause shoulder discomfort within minutes in VR studies (as little as three
  minutes for an outstretched arm, [OSU study](https://www.halldale.com/safety-critical-industries/16977-osu-study-shows-how-to-reduce-physical-risk-in-vr));
  no handheld-AR figure was found (gap). Keep moments short, let the visitor **freeze the frame** (take the AR frame as a still and
  keep playing the effect on it: photo mode with the visitor's own picture), and offer the non-AR path everywhere.
- **Looking up:** facades make people tilt the phone up; effects high on a 20 m facade strain the neck and are hard for wheelchair
  users (guess). Put the key action at eye level or in the freeze-frame.
- **Motion sickness:** handheld AR is mild compared with headsets, but camera-relative motion (content that moves when the phone
  moves) and big moving fields (a whole facade "melting") can disturb. Keep the world still and the effect local; no virtual camera
  moves.
- **Reduce Motion:** respect iOS's Reduce Motion and Android's "Remove animations"; each effect has a still (D8) and a Wall Life
  row's "under Reduce Motion" setting (SCREENS_MAP §1.5).
- **Flashes:** light sweeps, fire glows and window flicker must stay under **three flashes per second** (WCAG 2.3.1,
  [W3C](https://www.w3.org/WAI/WCAG22/Understanding/three-flashes-or-below-threshold.html)).
- **Captions and transcripts** for every spoken line in sound zones; a visual cue for sound-only moments; haptics as an optional
  extra.

### 3.3 Privacy
- **The camera feed** stays on the phone with image tracking and Immersal's on-device localization. **ARCore Geospatial and Cloud
  features send camera and location data to Google**, and the app must show Google's exact disclosure ("To power this session,
  Google will process sensor data (e.g., camera and location).") with a Learn more link ([ARCore privacy requirements](https://developers.google.com/ar/develop/privacy-requirements)).
  Immersal's cloud localization sends images to its server (guess from "online in the cloud"); prefer on-device maps in the
  download packs (D7).
- **People in frame:** processing frames live is low risk; **saving or sharing** them (the souvenir photo, D11) is personal data
  under the GDPR if strangers are identifiable. Offer a face blur on the souvenir and never upload frames by default (guess, to be
  checked with a Portuguese data-protection adviser; the authority is the CNPD).
- **Analytics:** never log camera frames; log only "found / lost / time to lock" for the test plan.

### 3.4 The legal side
- **Copyright on the artwork.** Most historic azulejos (pre-1900) are in the public domain. **20th- and 21st-century tile works and
  murals are not:** copyright runs 70 years after the author's death (for example Maria Keil, died 2012; Querubim Lapa, 2016;
  Eduardo Nery, 2013; and living street artists; dates from memory, check them). Portugal's freedom of panorama (CDADC art. 75(2)(q))
  covers works permanently in public places, but on a mainstream reading it **does not cover commercial uses**, and adaptation is
  allowed only as far as the permitted use needs. **Moral rights** stay: attribution (art. 76(a)) and the right to oppose changes
  that harm the author's honour and reputation (art. 56) ([IPKat on Portugal's FoP](https://ipkitten.blogspot.com/2017/08/freedom-of-panorama-in-portugal-content.html),
  [COMMUNIA study](https://web.classicistranieri.com/en-communia/wp-content/uploads/2016/06/BCS_Communia_FoP_study.pdf)).
  Animating a living artist's mural is an adaptation: **get a written licence or leave the work alone**. For public-domain panels,
  credit the workshop and the date anyway (the Media Library's credit field).
- **Listed buildings** (Lei 107/2001: national, public or municipal interest; Património Cultural, I.P. advises): a digital overlay
  changes nothing physical, so no works licence applies (guess). **Filming, scanning (Immersal maps, photogrammetry) and events
  inside or on monuments** may need the managing body's permission, and commercial use of images can depend on that body's rules
  ([Lei 107/2001](https://diariodarepublica.pt/dr/detalhe/lei/107-2001-629790)). Ask before mapping a monument's courtyard; streets
  and squares are public.
- **Private facades:** a building's owner has no copyright in an old facade, but scanning from private land or placing markers
  or stickers on a wall needs permission (guess). **Never stick physical markers on tiles.**
- **Truth labels:** reconstructions carry the "Reconstruction" tag and the EU AI Act Article 50 label when AI took part
  (MEDIA_SOURCING §1).

---

## 4 · The recommendation

### 4.1 Device tiers (proposed)

| Tier | Devices (guess where not sourced) | What it unlocks |
|---|---|---|
| **0 · No AR** | any phone; also AR refused or unsupported | photo mode for every effect; sound zones; the card |
| **1 · Basic AR** | ARCore-certified Android (mid-range, about 2020 or later, guess) with Vulkan; iPhone on the current iOS (A13 / iPhone 11 or later, guess) | image tracking, planes, Immersal, Particle System, stencil portals, glints, re-draws |
| **2 · Depth AR** | Android with ARCore Depth and Geospatial; iPhone with people occlusion (A12+) and GPS | Geospatial anchors, Streetscape occluders, Scene Semantics (Android), human segmentation (iOS), lost building |
| **3 · Pro AR** | iPhone / iPad with LiDAR; flagship Android with ToF or strong GPUs | LiDAR scene depth, VFX Graph extras, relighting passes |

Pick the tier at run time from AR Foundation's subsystem descriptors and a short GPU timing test, never from a model list.

### 4.2 The 12 effects ranked by wow-to-risk

Scores 1-5 (guess, by judgement; to be revised after §6). Ratio = wow ÷ risk.

| # | Effect | Scale | Wow | Risk | Trigger | Min tier | Wall Life kind | Fallback |
|---|---|---|---|---|---|---|---|---|
| 1 | **Portal into the past** (a doorway or a window on the wall opens onto the pre-1755 street in 360) | region | 5 | 1 | image target, or Immersal, or a vertical plane | 1 | new kind (portal) | the 360 block in the card; photo mode |
| 2 | **The living panel** (water ripples, clouds drift, a flag stirs: the whole panel re-drawn over itself with a static grout layer) | region | 4 | 1.5 | image target (2-3 light variants) | 1 | K1 repaint | photo mode; still |
| 3 | **Sound zone** (the market, bells, the river, a voice) | square | 3 | 1 | GPS geofence; anchor when AR is on | 0 | new kind (sound) | plays in the card and the map; captions |
| 4 | **Glaze glint and light sweep** (a gleam runs across the tiles, as if the sun moved) | region / wall | 3 | 1 | image target or Immersal | 1 | K1 variant | photo mode |
| 5 | **One figure moves** (a sailor waves, a bird takes off, on a clean plate) | point | 5 | 2 | image target | 1 | K2 cloth / K4 agent | photo mode |
| 6 | **Rephotography before / after** (stand where the photographer stood; drag the wipe) | wall | 4 | 1.5 | image target or Immersal + a "stand here" ghost | 1 | (P5 Then & now on the wall) | the card's before / after |
| 7 | **Particles anchored to the wall** (pigeons lift from the cornice, blossom, rain running on glaze) | wall | 3 | 1.5 | plane or any anchor | 1 | K5 particles | photo mode |
| 8 | **A guest steps out of the panel** (a figure leaves the tiles and walks along the wall, hidden by passers-by) | point / wall | 5 | 3 | image target + occlusion | 2 | K6 guest, K3 hinged | stays inside the panel's area; photo mode |
| 9 | **Window glows at dusk** (windows light up, a silhouette passes) | wall | 4 | 2.5 | Immersal map of the facade | 1-2 | new region fill | dusk photo in photo mode |
| 10 | **Tiles spread across the facade** (azulejos grow over plain plaster, then fade) | wall | 5 | 3.5 | Immersal + facade proxy mesh | 2 | region fill "media" | photo mode |
| 11 | **The lost building rises** (a ghost of the Paço da Ribeira in Praça do Comércio) | square | 5 | 3.5 | Geospatial (if VPS) or Immersal; manual align | 2 | (P5 rising model) | the rising clip and model in the card |
| 12 | **Relighting / time of day** (the facade at dusk or by the 1755 fire glow) | wall | 4 | 4 | Immersal + proxy + sun calc (+ sky mask on Android) | 2-3 | new | day / dusk / night photo crossfade |

Not ranked, and why: **night mode by darkening** (reads as a filter, §2.3); **full facade "melting" geometry** (needs metric
facade meshes the team does not have; #10 gives most of the wow); **1755 earthquake collapse on a real facade** (high wow, but a
sensitivity and accuracy minefield; keep it in a card video with care).

### 4.3 What to build first (guess, for the developer)
- **Phase A (tracking only, no art):** §6's test app and field week. Go / no-go per tracker.
- **Phase B (tier-1 core):** effects 1-7 on one figurative panel and one facade, all with photo mode. These share three pieces:
  image tracking, the re-draw shader with grout, and photo mode.
- **Phase C (tier-2 showcases):** effects 8-11 on the 5-6 showcase places only.
- **Phase D:** relighting, if field tests show the facade proxy holds.

---

## 5 · Lab and fallback notes

- **Every effect above has a Unity path that the Lab can mirror** with a WebGL shader over the wall's photo (the Lab's rule that
  features must be Unity-buildable): re-draw with grout, mask + clean plate, additive sweeps and glows, particles, a stencil
  portal (three.js), a 4-corner warp with a wipe, a photo crossfade for relighting. The Lab **cannot** mirror tracking quality,
  depth, segmentation or thermal limits: label those rows "Unity only" in the Editor, as W does for "Edit prefab".
- **The Editor data each effect needs** maps to what P4 ports: region polygons (masks, window glows, the facade outline), Wall
  Life rows (kind, trigger, under Reduce Motion), the POI's position on the wall. New fields proposed: per wall a **safe standing
  spot**, the **trigger type** (image / Immersal / Geospatial / plane / GPS), the **reference photos** (with light condition and
  review date), and per effect a **minimum tier**.

---

## 6 · Test plan: prove tracking on three real Lisbon walls before building content

**Goal:** a go / no-go for image targets, Immersal and Geospatial at the three scales, with numbers, before any art is made.

### 6.1 The three walls (candidates; the developer picks)
1. **A figurative panel, ~2-3 m, at street level:** the azulejo panels at the **Miradouro de Santa Luzia** (a view of
   Praça do Comércio before 1755, which links to the lost Paço da Ribeira), or another figurative panel in shade. Tests image
   tracking, glare, crowds.
2. **A tiled facade, ~15-20 m, ideally with pattern tiles:** the **Fábrica Viúva Lamego** facade (Largo do Intendente) or the
   **Casa Ferreira das Tabuletas** (Largo Rafael Bordalo Pinheiro, Chiado), both figurative-plus-pattern, both on squares with a
   safe standing spot. Tests Immersal on a facade, image tracking on repetitive tiles, Geospatial.
3. **A square:** **Praça do Comércio** (the Paço da Ribeira's site). Tests Geospatial VPS, Immersal on a large open space, GPS,
   and the lost-building scale.

### 6.2 Step 0: desk checks (free, one day)
- Photograph each wall in **diffuse light** (or use existing photos with permission) and run **`arcoreimg eval-img`** on the whole
  panel and on crops. Record scores; a crop under 75 is a warning (ARCore's own threshold).
- Call the **Geospatial VPS availability** check at each wall's coordinates (it takes a latitude and longitude) and Apple's
  `checkAvailability(at:)` (needs an iPhone; can run from anywhere).
- Check permissions: is any of the three a classified monument whose manager must agree to scanning (§3.4)?

### 6.3 Step 1: a throwaway Unity test app (about 3-5 days, guess)
One scene, no art: AR Foundation 6.x + ARCore Extensions + Immersal SDK 2.5. It shows:
- a **checkerboard of crosses** drawn on the wall at known tile corners (from the reference photo), so registration error is
  visible and photographable;
- an on-screen log: tracker, state, **time to first lock**, % of frames tracked, Geospatial horizontal / yaw accuracy, Immersal
  confidence, fps, GPU frame time, battery %, thermal state;
- a toggle between the three trackers and their hybrid (§1.3);
- **session recording** (ARCore recording and playback; ARKit's recorded sessions) so failures can be replayed at the desk.

### 6.4 Step 2: the field matrix (one week, guess)

| Variable | Values |
|---|---|
| Light | morning shade, midday sun, late-afternoon low sun, overcast; one dusk session for wall 2 |
| Distance | wall 1: 1, 2, 3, 5 m; wall 2: 5, 10, 15, 25 m; wall 3: anywhere in the square |
| Angle | 0°, 30°, 60° from the wall's normal |
| Devices | one low-end ARCore Android, one mid-range Android, one flagship Android (Depth), one non-LiDAR iPhone, one LiDAR iPhone |
| People | quiet hour vs busy hour |
| Motion | standing still; walking 10 m along the wall; turning away and back (relocalize) |

### 6.5 Measures and pass marks (proposed; guess thresholds)

| Measure | How | Pass for a panel (wall 1) | Pass for a facade (wall 2) | Pass for a square (wall 3) |
|---|---|---|---|---|
| Time to first lock | log | < 3 s median | < 5 s | < 10 s |
| Frames tracked | log over 45 s | > 90 % | > 85 % | > 80 % |
| Registration error | crosses vs tile corners, from screenshots | < 1 cm at 2 m | < 20 cm | < 2 m and < 5° |
| Jitter | std. dev. of a cross, phone held still | < 3 mm | < 5 cm | -- |
| Drift after a 10 m walk | crosses re-checked | < 2 cm | < 20 cm | < 2 m |
| Relocalize after turning away | log | < 2 s | < 5 s | < 10 s |
| Thermal / battery | 10 min of AR on the mid Android | no throttling warning; < 8 % battery (guess) | same | same |
| Success across light | per light condition | 3 of 4 conditions | 3 of 4 | 3 of 4 |

### 6.6 Decisions the results drive
- Image targets pass on wall 1 → effects 2, 4, 5, 6 go ahead on figurative panels. Fail in sun → ship with "find shade" coaching
  and more lighting variants, or move them to Immersal.
- Immersal passes on wall 2 → effects 9 and 10 go ahead; fail → facade effects become photo-mode only, and 1, 7 use planes.
- Geospatial has VPS and passes on wall 3 → effect 11 in AR; else Immersal for the square; else the card clip.
- Any tier-1 device fails the thermal line → shorten moments below 45 s and lower the default detail.

---

## 7 · Sources

**Tracking**
- ARCore Augmented Images: https://developers.google.com/ar/develop/augmented-images
- ARKit, Detecting Images in an AR Experience: https://developer.apple.com/documentation/arkit/detecting-images-in-an-ar-experience
- Vuforia, Best practices for image-based targets: https://developer.vuforia.com/library/vuforia-engine/images-and-objects/image-targets/best-practices/best-practices-designing-and-developing-image-based-targets/
- Vuforia forum, detection and tracking stability: https://developer.vuforia.com/forum/faq/how-can-i-improve-detection-and-tracking-stability
- Vuforia pricing: https://developer.vuforia.com/pricing
- ARCore Geospatial overview: https://developers.google.com/ar/develop/geospatial
- ARCore VPS availability (Unity): https://developers.google.com/ar/develop/unity-arf/geospatial/check-vps-availability
- ARCore Geospatial device pose (Unity): https://developers.google.com/ar/develop/unity-arf/geospatial/obtain-device-pose
- ARCore Geospatial quickstart (accuracy thresholds in the sample): https://developers.google.com/ar/develop/java/geospatial/quickstart
- ARCore Geospatial in Jetpack XR (sub-metre statement): https://developer.android.com/develop/xr/jetpack-xr-sdk/arcore/geospatial
- ARCore Geospatial usage quota: https://developers.google.cn/ar/develop/c/geospatial/api-usage-quota?hl=en
- ARCore Streetscape Geometry (Unity): https://developers.google.com/ar/develop/unity-arf/geospatial/streetscape-geometry
- ARCore privacy requirements: https://developers.google.com/ar/develop/privacy-requirements
- Apple ARGeoTrackingConfiguration: https://developer.apple.com/documentation/arkit/argeotrackingconfiguration
- Apple WWDC21 "Explore ARKit 5" (London as first non-US city): https://developer.apple.com/videos/play/wwdc2021/10073
- Immersal developer portal (SDK 2.5.0): https://developers.immersal.com/
- Immersal SDK overview: https://developers.immersal.com/docs/immersal-sdk/
- Immersal pricing: https://immersal.com/pricing
- Hexagon's acquisition of Immersal: https://digitalengineering247.com/article/hexagon-expands-smart-digital-reality-with-acquisition-of-immersal
- Niantic Spatial, 8th Wall transition: https://info.nianticspatial.com/blog/8th-wall-update-engine-distribution-and-open-source-plans
- Road to VR on 8th Wall: https://roadtovr.com/niantic-webar-platform-8th-wall-open-source/
- Niantic Spatial, Lightship migration FAQ: https://www.nianticspatial.com/faq/scaniverse-lightship-migration
- Auganix, Scaniverse and VPS 2.0: https://www.auganix.org/?p=18261
- Niantic Spatial pricing: https://www.nianticspatial.com/pricing
- GeekWire on Niantic Spatial's platform: https://www.geekwire.com/2026/from-pokemon-go-to-physical-ai-niantic-spatial-unveils-its-global-3d-mapping-platform/
- MultiSet changelog v1.11.0: https://docs.multiset.ai/quick-access/changelog/version-1.11.0
- Snap Landmarker guide: https://developers.snap.com/lens-studio/references/templates/landmarker/guide
- Snap Custom Landmarkers: https://newsroom.snap.com/custom-landmarkers-launch-in-lens-studio

**Effects and Unity**
- AR Foundation occlusion platform support (6.1): https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.1/manual/features/occlusion/platform-support.html
- AR Occlusion Manager (6.1): https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.1/manual/features/occlusion/occlusion-manager.html
- ARKit scene depth (LiDAR): https://developer.apple.com/documentation/arkit/arframe/scenedepth
- Unity ARKit occlusion: https://docs.unity3d.com/Packages/com.unity.xr.arkit@6.1/manual/arkit-occlusion.html
- ARCore Depth: https://developers.google.com/ar/develop/depth
- ARCore Scene Semantics: https://developers.google.com/ar/develop/scene-semantics
- VFX Graph system requirements (17.3): https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.3/manual/System-Requirements.html
- Unity forum, VFX on mobile: https://discussions.unity.com/t/vfx-on-mobile-with-unity-2022-3/951037
- Artivive, AR murals: https://www.artivive.com/discover/how-to-create-augmented-reality-murals
- Artivive in public space: https://stories.artivive.com/industry/public-space/

**Robustness, comfort, law**
- SUNY, smartphone thermal analysis for VR and AR: https://researchconnect.suny.edu/en/publications/a-smartphone-thermal-temperature-analysis-for-virtual-and-augment/
- Understanding the characteristics of mobile AR apps (ISPASS 2018): https://arxiv.org/pdf/1904.09814.pdf
- OSU arm-fatigue study (VR): https://www.halldale.com/safety-critical-industries/16977-osu-study-shows-how-to-reduce-physical-risk-in-vr
- WCAG 2.2, Three Flashes or Below Threshold: https://www.w3.org/WAI/WCAG22/Understanding/three-flashes-or-below-threshold.html
- IPKat, Freedom of panorama in Portugal: https://ipkitten.blogspot.com/2017/08/freedom-of-panorama-in-portugal-content.html
- COMMUNIA, Freedom of panorama study: https://web.classicistranieri.com/en-communia/wp-content/uploads/2016/06/BCS_Communia_FoP_study.pdf
- Lei n.º 107/2001 (cultural heritage): https://diariodarepublica.pt/dr/detalhe/lei/107-2001-629790

**Gaps (searched, not found):** Lisbon on Apple's or Google's VPS coverage (check on device, §6.2); a published Immersal outdoor
accuracy figure; a handheld-AR arm-fatigue time; an azulejo-specific AR tracking study; Portuguese case law on animating murals.
