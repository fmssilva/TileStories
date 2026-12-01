# R3 · On tap: panel, line, layouts (2026-12-01, research + sandbox)

The developer's 2026-12-01 feedback answered with research, 5 concepts × 4 looks, a sandbox (`proto.html`) and prints (`prints/`).
Sandbox: open `proto.html` from disk. It has the camera turn (0-60°), a step sideways, the entrance and exit, Media open, the sunlit wall, and every option below.
Tools: `tools/prep.py` (assets), `tools/jobs.py` + `tools/lockshoot.sh` + `tools/shoot.js` (captures under the heavy lock), `tools/sheets.py` (sheets, contrast), `tools/make_sheets.sh`.

## 0 · Recommendation

| Style | Default layout | Line | Media's kinds | Why |
|---|---|---|---|---|
| **Premium** | **1 Panel, as a shadow-box plaque**: light = paper plaque with an arch window and the picture recessed 1.6 cm behind it; dark = an arch-topped plaque, the picture bleeding into the arch over a scrim | **Straight leader**, 3 pt core + 2 pt halo, 24 pt anchor ring, a joint dot; **routed around the model** | **Inline swap** (the lede and row become the 4 kinds + "‹ Media") | the clearest and most legible outdoors, the cheapest in Unity; the recessed picture gives real depth and parallax with no extra planes |
| **Playful** | **5 Object · Balloon bunch**: the main balloon holds the picture + title, the 4 actions are small role-coloured balloons tied to one knot, one string down to the marker | **String** (hand-drawn, 3.5 pt + halo, S-curve around the model) | **Balloons float up** (4 small ones rise beside Media) | the most fun for kids; tied to the place in a way they get at once; still one readable "card" |

These stay configurable per Style: Panel (bubble for Playful), Fan-out (the best Premium "wow" option), Panel + ring, Constellation, Lectern, Signpost, Pinned note.
Not recommended as a default:
- Constellation: it is too wide for a 390 pt phone, has 4 planes to read, and hides the most wall. It is a tablet/landscape option.
- Ring: it covers the wall under the place, and its discs crowd at angles.

## 1 · Comparison (1 = poor, 5 = best; from the prints and the contrast run)

| Concept | Wow | Clarity | Legibility outdoors | Wall kept clear | Perf | Build cost | Kid-fun |
|---|---|---|---|---|---|---|---|
| 1 Panel (shadow box / bubble) | 4 | **5** | **5** | 3 | **5** | **low** (exists; + back layer, hinge) | 3 |
| 2 Constellation (planes at depth) | **5** | 2 | 3 | 2 | 3 | high (4 planes, sorting, layout per width) | 2 |
| 3 Panel + ring | 3 | 4 | 4 | 2 (ring sits on the wall under the place) | 4 | medium | 4 |
| 4 Fan-out (layered cards) | 4 | 4 | 4 | 3 | 4 | medium | 3 |
| 5 Object: Balloon (Playful) / Lectern (Premium) | **5** / 3 | 4 | 4 / 5 | 3 | 4 | medium (balloon sprites, string sway) | **5** |

Per-concept notes:
- **1 Panel.** One block of 290 × 336 pt, one line. Premium light reads as a museum label (paper, Fraunces, a gold passe-partout hairline 7 pt inside). Premium dark keeps today's bleed. Playful keeps the wobble bubble; its tail is the line's joint.
- **2 Constellation.** Title (+9 cm), list (+7.6), about (+6.2) and picture (+3.6) float at different depths, with a thin leader to the "About" plate. The parallax at 30-45° is the most striking of all. But:
  - the planes must be laid out in screen space (a nearer plane is drawn larger), so their layout depends on the phone's width;
  - a front plate's shadow greys the plate behind (contrast);
  - Media is an accordion in the list.
- **3 Panel + ring.** A compact panel (thumbnail + title + lede) plus 4 discs on an arc of R 130 pt under the marker. Good thumb reach. Media "turns the ring": the 4 kinds take the slots and a ✕ sits on the marker. A true second ring does not fit under the place on a phone (its labels fall off the bottom).
- **4 Fan-out.** Three cards (picture z 1 cm, words z 3.4, buttons z 5.8) fly out of the marker fanned ±26° and settle in a cascade. Layered depth with one reading order. Media fans 4 small cards out of its button, like a hand of cards.
- **5 Object.**
  - Lectern (Premium): a plaque held by a brass rod rising from the marker, tilted 9° toward the phone. The rod goes behind the model, x-rayed.
  - Balloon (Playful): the bunch, with an idle bob of ≤ 5 pt (off under Calm or Reduced motion).
  - Signpost (wood plank on a post) and Pinned note (paper + tape; a chalk slate in dark) are options.
  - A kite was not built: its diamond wastes space and wants wind motion. It suits a celebration, not a panel.

## 2 · Answers to the developer (2026-12-01)

1. **Panel and line; line or spring?**
   - The line is now 3 pt with a 2 pt halo (7 pt in all), in two tones so it holds on any wall:
     - Premium light: an ink core with a paper halo;
     - Premium dark: a white core with an ink halo;
     - Playful: a navy string with a cream halo, or cream with navy in dark.
   - It ends in a 24 pt anchor ring at the marker (a 6 pt dot inside when the marker is small or hidden) and a 9 pt dot at the joint. It draws from the marker first.
   - **Line or spring:** Premium a straight line; Playful a **string** (a soft S-curve), with the Spring kept as an option (`prints/options.png`, Line row). Why:
     - the coil is 12 pt wide and reads as noise at phone distance and at angles;
     - a string says "tied to" at once, and it is the balloon's own string.
2. **Camera to the side** (`prints/camera_turn.png`):
   - **Sticky** (confirmed in the prints): the panel's spot and the line's joint stay pinned to the wall.
   - **0-30°:** flat on the wall, plus a 5° forward lean at the top.
   - **Past 30°:** it **hinges on its near edge**, like a door opening toward the phone, so it is never seen at more than 30°:
     - at 60° the hinge is 30°;
     - the 15 pt lede still reads ≥ 13 pt (cos 30° = 0.87);
     - nothing turns into the wall.
   - **A step sideways** (re-aimed) adds to the angle, and the layers shift against each other (the recessed picture, the constellation's planes). That shift is the parallax.
   - **No flip to face the phone:** a billboard swings, loses its tie to the wall and fights the line. "Facing: Phone" stays as an option.
3. **Light mode really light; Premium more high-end:**
   - Premium light is now a paper plaque (`#FBF8F2`, opaque) with ink type, a gold hairline passe-partout, and the picture recessed behind an arch window (`prints/c1_panel_0_45.png`).
   - Playful light is a cream bubble or a pastel-yellow balloon.
   - Dark stays for the dark looks only.
4. **Which On tap is best?**
   - One panel beats a floating set for clarity and legibility.
   - Depth is better built *into* the one panel (the shadow box) than spread across 4 planes.
   - The floating set (Constellation) is the most spectacular, but it needs width and hides the wall: keep it as an option for tablets.
   - Buttons floating around a compact panel (Ring) give good reach but cover the wall under the place.
   - Recommended: §0.
5. **Sub-buttons (Media → 4 kinds)** (`prints/media_open.png`). One Editor row, *Sub-buttons open*, its default set by the layout:
   - **Inline swap** (Panel, Lectern, Signpost, Note): the lede and the row become a 2 × 2 grid of kinds and a "‹ Media" back. The panel stays in its spot, so the placement solver needs nothing new.
   - **Accordion** (Constellation): the kinds open as rows under Media.
   - **Ring turn** (Ring): the kinds take the ring's slots, with ✕ on the marker.
   - **Arc fan** (Fan): 4 cards fan out of the Media button.
   - **Float up** (Balloon): 4 small balloons rise beside Media.
6. **Line behind the model or the region:**
   - **Default: route around.** When the straight line would cross the model's box, the line takes a rounded elbow (Premium, 16 pt radius) or an S-curve (Playful) on the free side (`prints/options.png`, Route).
   - **Option "Direct":** the line goes straight, hidden by the model, with the hidden part drawn as 5/5 pt dashes at 75 % (x-ray). In Unity:
     - the line material uses ZTest LEqual, so the model's depth hides it;
     - a second pass with ZTest Greater draws the dashes.
   - **The region** is flat paint on the wall, so there is nothing to occlude. The line runs over its fill, and the region's outline stays on top.
   - **Real people or objects in front:** the AROcclusionManager's environment depth (ARCore Depth API, Fastest mode only, depth-capable phones). Recommended off by default, as an option.
7. **Marker when a model or region exists** (`prints/options.png`, Marker):
   - **Show** (disc + name) · **Small dot** (14 pt dot inside the line's ring) · **Hide** (only the ring, while On tap is open).
   - The model or region itself becomes the tap target.
   - Recommended default **Small dot**: the line keeps a visible origin, and the model stays the hero.
   - Editor: the wall's default, with a place's override.
8. **More fun Playful:**
   - The **Balloon bunch** (`prints/c5_object_0_45.png`):
     - it inflates from the knot, the action balloons pop in one by one, and it bobs;
     - Media's balloons float up;
     - on Exit it deflates back into the marker.
   - Options: Signpost (wood) and Pinned note (paper and tape; a chalk slate in dark).
9. **Make On tap wow:**
   - **Lines first:** the line draws from the marker (0.3 s), the panel grows out of its end, the picture reveals through the arch, then the words and buttons stagger in (0.04 s each). See `prints/entrance_strip.png`.
   - **Real depth:** the picture sits 1.6 cm behind the plaque's window, so it shifts as the phone moves. A soft contact shadow lies on the wall.
   - **Wall first:** the region's outline glows when the place opens.
   - **Light-matched:** AR Foundation's light estimate (`ARCameraFrameEventArgs.lightEstimation`: average brightness, main light direction on ARCore's Environmental HDR) tilts the contact shadow and dims the panel a little at dusk. A Unity spike.
   - **Juice:** a haptic tick on tap and a soft "tok" sound. Playful also has the balloon's squash on landing.
   - Story still morphs the panel into the card sheet (approved).

## 3 · Legibility and contrast

- **Floor:** all words ≥ 13 px. Eyebrows went from 11.5 to 13 px, so the floor now holds everywhere.
- **Check:** on the sunlit wall (wall brightness ×1.32, contrast 0.8, plus a warm wash), every text's own glyph box is measured against the real pixels behind it. The tool takes the 10th-percentile WCAG ratio. Need: 4.5:1, or 3:1 for text ≥ 18.7 px. Result: **148 texts in 20 frames (5 concepts × 4 looks), 0 below the need.**
  - The worst is the Playful eyebrow on the balloon: 5.0:1 (light) and 5.0:1 (dark).
  - Next come the Playful-light eyebrows (5.75), then Premium light (≥ 5.96), Playful dark (≥ 6.68) and Premium dark (≥ 8.3).
  - Fixes on the way to this result:
    - eyebrow `#7A5A22` → `#6B4D17` (Premium light);
    - lighter plate shadows (a front plate's shadow had greyed the plate behind);
    - the Fan's Playful button card made taller (its labels sat on its outline, 1.0:1).
  - Seen but not measured (only text is measured): in the sun, Premium-light white discs on the bright wall (Ring) lose their edge. They need a 1.5 pt ink rim when they sit on the wall.
- **Lines outdoors:** the halo gives ≥ 3:1 on either wall tone, because one of the two tones always contrasts. Research backs a solid backing behind text over a halo or outline alone (Gabbard et al.; Jankowski et al.). So text always sits on a ground, and only lines and rings use halos.
- **Grazing angles:** the hinge keeps a plane ≤ 30° off the line of sight. Small billboards (ring discs, balloons) face the phone.

## 4 · The Lab round that would build it (L-next, "On tap R3")

1. **Premium shadow-box plaque:** light paper with an arch window and the recessed picture, dark with the arch bleed. Panel 290 pt, contact shadow (`world/on-tap.js|css`).
2. **Line recipe:**
   - 3 + 2 pt halo, 24 pt ring, joint dot, draw-on;
   - **route around the model** (elbow or S-curve), Direct + x-ray as an option;
   - Line options: Straight · String · Spring · None.
3. **Hinge rule** (sticky ≤ 30°, hinge on the near edge beyond) in `world/camera.js camPlace`. Facing: Wall · Phone.
4. **Marker with a model or region:** Show · Small dot · Hide (wall default, place override).
5. **Media's sub-buttons:** inline swap, arc fan, ring turn, float up. The row *Sub-buttons open*.
6. **Playful Object · Balloon bunch:** idle bob tied to Motion; Signpost and Note as options.
7. **Layout row per Style:** Panel · Constellation · Panel + ring · Fan · Object.
8. **Prints** of this matrix, with contrast on the sunlit wall. Feature tests through Ask Azu's scenes (short tier).

## 5 · Unity notes (Unity 6.3 LTS, AR Foundation 6.x)

| Part | Unity path | Verified |
|---|---|---|
| Panel, plates, cards | World Space UI Toolkit: PanelSettings render mode World Space; `UIDocument.worldSpaceSize` with size mode Fixed; Pixels Per Unit sets the density. A world-space panel can be occluded by scene objects. | 6.3 docs (`UIDocument.worldSpaceSize`, 6.3 LTS). The size-mode enum moved to the top-level `WorldSpaceSizeMode` in 6.5, so check the name in 6.3. |
| Recessed picture (shadow box) | a quad (MeshRenderer, arch-mask unlit shader) 1.6 cm behind the panel's UIDocument. A world-space panel is flat, so the depth comes from a second object. | design |
| Plaque face with the arch hole, bubble, wobble | Painter2D in `generateVisualContent` (BezierCurveTo, Arc; even-odd fill for the window, to verify) | 6.3 manual (Painter2D: Arc, BezierCurveTo) |
| Line + halo | 1 LineRenderer with a 3-band texture (halo · core · halo) across its width. `alignment = TransformZ` (flat on the wall), `numCapVertices` for round caps. String: 24 points; spring: a coil of ~100 points, updated only on change. | API names from LineRenderer (stable) |
| X-ray | a second material pass: ZTest Greater, dashes from UV.x × length (`textureMode Tile`); ZWrite Off | URP forum practice, to spike |
| Real-world occlusion | AROcclusionManager `environmentDepthMode` (ARCore: Disabled · Fastest), with AR Camera Background | AR Foundation 6.x docs |
| Hinge, route, marker mode | plain C# rules (OnTapFacingRule, OnTapRouteRule), EditMode-tested | design |
| Balloon | sprite body per role tint + highlight; strings as LineRenderers; bob = sine on a transform | design |
| Contact shadow | a blob-shadow quad on the wall plane (no realtime shadows) | design |

**Performance, estimated** (Adreno 6xx class; measure at the device session):

| Layout | UIDocuments | LineRenderers | Extra draws | Notes |
|---|---|---|---|---|
| Panel | 1 | 1 | 1 quad (picture) | cheapest |
| Constellation | 4 | 1 | — | 4 transparent planes to sort |
| Panel + ring | 5 | 1 | — | small docs, cheap |
| Fan | 3 (+4 open) | 1 | — | — |
| Balloon | 5 (+4 open) | 6 | sprites | per-frame bob is a few transforms, cheap |

## 6 · Editor rows (App › 1.3 On tap; design cells per Style; edit in place)

| Row | Options | Default |
|---|---|---|
| Layout | Panel · Constellation · Panel + ring · Fan · Object | Premium **Panel**; Playful **Object** |
| Object (when Object) | Premium: Lectern. Playful: Balloon · Signpost · Pinned note | Balloon |
| Panel depth | Shadow box · Flat | Shadow box |
| Line | Straight · String · Spring · None. An Object brings its own: rod, string, post, pencil | Premium Straight; Playful String |
| Line route | Around the model · Direct (x-ray) | Around |
| Marker with a model or region | Show · Small dot · Hide (wall default, place override) | Small dot |
| Sub-buttons open | Inline · Accordion · Ring turn · Arc fan · Float up | from the layout |
| Facing | Wall (sticky + hinge) · Phone | Wall |
| Idle motion | follows Motion (Calm or Reduced: still) | — |
| Real-world occlusion | Off · On (depth phones) | Off |

The hinge angle (30°) and the line widths are code declarations, not rows.

## 7 · Research (sources)

- **visionOS ornaments:** an ornament floats in a plane parallel to its window, slightly in front of it. It moves with the window, is kept visible, and is no wider than the window ([Apple HIG, Ornaments](https://developer.apple.com/design/human-interface-guidelines/ornaments)). This is the model for a compact panel with a ring "ornament" and for the shadow box's front layer.
- **Google Maps Live View:** shows only the most immediately helpful information in AR, and anchors labels to places ([TechCrunch](https://techcrunch.com/2020/10/01/google-maps-gets-improved-live-view-ar-directions/), [Android Authority](https://www.androidauthority.com/google-maps-live-view-ar-signs-1226974)). This supports one panel and few words.
- **Outdoor AR text:** white text on a semi-opaque black billboard (or the reverse) is the most legible, ahead of plain, shadowed or outlined text. Outdoor lighting and backgrounds change legibility ([Gabbard et al. 2007](https://ed-swan.github.io/publications/papers/2007_Gabbard-etal_Text-Drawing-Styles_IEEE-VR.pdf); review in [Springer VR 2024](https://link.springer.com/article/10.1007/s10055-024-00949-6)). Label placement and readability: [Azuma & Furmanski 2003](https://www.cs.unc.edu/~azuma/ismar2003.pdf); [Kruijff et al.](https://www2.inf.h-brs.de/~ekruij2m/Kruijff_TVCG2018preprint.pdf).
- **Text size:** head-worn studies give a 14-16 dmm minimum and 21-23 dmm comfortable (about 0.8 / 1.2°) ([Frontiers VR 2023](https://frontiersin.org/journals/virtual-reality/articles/10.3389/frvir.2023.1243387/full)). The phone's 13 pt floor is stricter at 30-40 cm.
- **Radial menus:** equal distance and direction-based picking make them fast, with 3-12 items. Nested pie menus can hide the parent ([Wikipedia, Pie menu](https://en.wikipedia.org/wiki/Pie_menu)). Hence the ring turn, not a second ring, on a phone.
- **AR business card** (the developer's refs a/b; [Unity AR business card templates](https://discussions.unity.com/t/business-card-for-unity-ar-and-non-ar-template-project-with-multiple-image-tracking/942345)):
  - planes parallel to the anchor at depths;
  - a thin white leader with a ring;
  - parallax by motion.
  These are copied in concept 2. The fine type there works because the card is held 30 cm away; a wall at 1-3 m does not allow it.
- **Occlusion:** [AR Foundation Occlusion Manager](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.1/manual/features/occlusion/occlusion-manager.html) (environment depth; ARCore Fastest only; needs AR Camera Background). [ARCore Depth in AR Foundation](https://developers.google.com/ar/develop/unity-arf/depth/developer-guide) (Depth Optional or Required; off by default).
- **World Space UI Toolkit:** [UIDocument.worldSpaceSize (6.3 LTS)](https://docs.unity3d.com/ScriptReference/UIElements.UIDocument-worldSpaceSize.html), [Create a World Space UI](https://docs.unity3d.com/Manual/ui-systems/create-world-space-ui.html), [PanelRenderMode.WorldSpace](https://docs.unity3d.com/ScriptReference/UIElements.PanelRenderMode.WorldSpace.html).
- **Painter2D:** [Generate 2D visual content (6.3)](https://docs.unity3d.com/Manual/UIE-generate-2d-visual-content.html).
- **Depth on the web** (the orpetron list): the [orpetron "10 websites… 3D"](https://medium.com/orpetron/10-websites-harnessing-the-power-of-3d-for-engaging-user-experiences-9c991e66ce45) page returned 403. From the general parallax canon ([Awwwards](https://www.awwwards.com/30-great-websites-with-parallax-scrolling.html)): layers moving at different speeds read as depth; 2-4 layers suffice. Hence the shadow box's 3 layers (picture, face, words and buttons).
- **Kids:** Duolingo-style chunky role colours with lips, tails toward the speaker, things arriving from where they come from ([R2 §0](../R2_playful_kids.md)). Hence the balloon inflating from its knot.

## 8 · Open questions (each with a recommendation)

1. **Playful default:** Balloon bunch, or the bubble panel? → **Balloon**, with the bubble as the option for older audiences.
2. **Premium "wow" option:** Fan-out, or Constellation? → **Fan-out** as the option. Constellation only on tablets or landscape.
3. **Marker with a model:** Small dot, or Hide? → **Small dot**.
4. **X-ray (Direct route):** offer it at all? → **yes, as an option**. Default: route around.
5. **Real-world occlusion** (depth): spike it at the device session? → **yes, off by default**.

## 9 · Prints (`prints/`, PNG ≤ 700 KB)

| File | What |
|---|---|
| `c1_panel_0_45.png` … `c5_object_0_45.png` | each concept × 4 looks, at 0° and 45° |
| `sun_all.png` | the sunlit wall, 5 concepts × 4 looks (the contrast frames) |
| `media_open.png` | Media's sub-buttons open, per concept (Premium light, Playful dark) |
| `entrance_mid.png` | the entrance mid-frame per concept (Premium 0.40 s, Playful 0.45 s) |
| `entrance_strip.png` | the defaults' entrance at 0.08 · 0.20 · 0.35 · 0.50 s · end |
| `camera_turn.png` | 0 · 30 · 45 · 60°, a step of −30 cm, and 30° + a step of 30 cm (Panel PL, Bubble YD, Balloon YL) |
| `options.png` | marker Show · Small dot · Hide; route Around · Direct (x-ray); line Straight · String · Spring; Signpost and Note in light and dark |
| `hero_*.png` | the 4 recommended defaults at full size |
