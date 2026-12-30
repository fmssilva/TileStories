# The wall's canvas: mosaic ↔ cinema spectrum + peek inside (study, lanes a+b, 30 Dec)
Source of the question: `dev_inputs_30dez.md` «30 Dez, 13:03-13:40» (BF · Espectro mosaico ↔ cinema · Paralelizar a vida da parede · Reconstrução / espreitar para dentro). Feeds `_wall-life.md` «A tela da parede» (SP1) and rounds 5b, 6b, 16.
Frames: `../img/cinema/` (= `cin/`), sheet `cin/contact.jpg`. 6 paid takes, $0.26 (COSTS run `cin`); the rest derived locally with `hero/scripts/cin_*.py`. Target look: `refs_study_only/dev_cinema_30dez_01..07` (study only).
Web/GitHub facts searched live 30 Dec; URLs at the end.

## In 8 lines
1. **The spectrum = 4 stops on one line, moved by a reveal, not a slider.** S0 tiles · S1 tinted · S2 painted · S3 cinema (`cin/s0..s3`). Each stop is the same wall in the same registration; the wall's real joints are drawn over every stop by the code.
2. **S0 → S1 → S2 may cross-fade; S2 → S3 never fades.** S1 is made from the wall itself (exact); S2 keeps the masses within ~½ tile; S3 redraws ships and quay, so a fade shows two towers (`cin/r1756_fade_ghost`). S3 arrives by a front that turns the wall tile by tile (`cin/ramp_continuous`).
3. **Who sets it: the developer, in data, per moment and per target** (wall, zone, place). It is content (which plate record shows), never a look number. The visitor gets no new setting: `wall.life` off = S0; his live control is the Time loupe showing the canvas inside the glass.
4. **At rest the wall is tiles (S0)**; the ambient 1700 preview may sit at S1; a cinematic moment rises to S3 from its origin, plays, and settles back («entra, pico, assenta»). Animations run on top of any stop: the plate is the Repaint rung, every component is above it.
5. **How it is made:** Nano Banana 2.1 edit from the original crop only (never chained), 2-4 takes per act and stop, pick, SeedVR2 upscale, registration check by the wall's ink overlay; a drifting key region → Kontext pro or a canny ControlNet from the ink map. ≈ $0.15 per act and stop.
6. **Peek inside = a diorama re-projected from the painter's eye, behind the wall, seen through the panel as a window.** From 2 m in front it is identical to the flat plate (`cin/peek_front`), so it starts flush with no switch; raise the phone and you look down onto the quay (`cin/peek_closer_up`).
7. **On GLES3 it is light:** a stencil window, one depth-displaced grid (~33k vertices) and 2-6 alpha cards for the tall near things. No splats, no compute, no POM. Estimate ≤ 1.5 ms; **a tablet probe is needed.**
8. **Owner of the peek = the World container's THROUGH (window) way**, with a `diorama` content next to the 360. No new owner.

## F1 · The spectrum (what it is)
| Stop | What the visitor sees | Made by | Registration | Frame |
|---|---|---|---|---|
| **S0 tiles** | the wall as it is (AR: the camera; flat: the photo) | — | exact | `cin/s0_tiles` |
| **S1 tinted** | the wall's own drawing with colour back in the glaze | **code**: the wall's light × a painted plate's colour (blurred), `LifeSurface` plate + keep | exact (from the wall) | `cin/s1_tinted` |
| **S2 painted** | a period oil painting of the same view, the tiles still felt | AI edit plate | masses held within ~½ tile (`cin/reg_s2`) | `cin/s2_painted` |
| **S3 cinema** | a living film matte painting: light, haze, crowds, smoke, emotion | AI edit plate + living parts | horizon, hills and tower held; ships and quay redrawn (`cin/reg_s3`) | `cin/s3_cinema`, `cin/r1756_cinema` |
- **Continuous or levels → both, in two different axes.** The stops are levels in *content* (4 records at most per act). The movement between them is continuous in *space and time*: a front turns the wall tile by tile from the moment's origin (`cin/ramp_continuous`), or only one region (`cin/region_riverside`). A global «amount» slider is rejected: between S2 and S3 it ghosts (`cin/r1756_fade_ghost`).
- **Per wall, zone, place:** a use targets a `LifeTarget` (wall, zone, shape, place) with the stop's record. Tile-snapped mask with one tile of feather (the joints never move, the reveal follows them).
- **The wall behind is always there:** the real joints are drawn over every stop (faint at S3); the plates are generated **without** a tile grid (the AI's grid is not the real one and leaks into depth, `cin/peek_depth`).
- **Gap vs the refs (honest):** `dev_cinema_01/02/05` are street-level close-ups with big foreground people. On the wall the canvas must keep the panel's viewpoint (high, far), so S3 reads as a matte painting of the panorama, not a street shot. The closeness comes from (a) the peek, (b) lifted cards of figures and boats (F8 depth layers), (c) the SCREEN way (the item page). → open decision **SP4**.

## F2 · How the canvas is made (pipeline, cheap first)
| Step | Tool (already in the project) | Cost | Output |
|---|---|---|---|
| 1 · wall crop | `face_print_v2_a` (SourceMedia), the BF crop (`bf/bf_wall_crop.jpg`, panel from y = 140) | $0 | 1600 × 900 |
| 2 · draft stops S2, S3 per act | `hero/scripts/cinema_gen.py` (Nano Banana 2.1 1K, Gemini key, ledger first); **always from the original crop**, prompt: «keep the exact composition… », next time add «no tile grid» | $0.04 a take, 2-4 takes | PNG 1376 × 768 |
| 3 · S1 | `cin_spectrum.py` `tinted()` (in Unity: `LifeSurface` plate mode, `_Keep`) | $0 | — |
| 4 · registration check | `cin_overlay.py`: the wall's cobalt lines in red over the plate; a key region (the target of a use) off by > ½ tile → retry | $0 | `reg_*.jpg` |
| 4b · if it drifts | FLUX.1 Kontext pro on fal ($0.04, reported pixel-accurate) or ComfyUI Qwen-Image + InstantX Union ControlNet (canny/lineart from the ink map, scale 0.8-1.0, Apache-2.0) | $0.04 / $0 local | |
| 5 · final | the pick → SeedVR2 upscale 2048 (pipelines.md §2.1; never regenerate at high res) | $0.004 | 2048 ASTC 6×6 ≈ 1.2 MB with mips |
| 6 · living parts | not a whole-frame video: masked living panels (water glitter, smoke, flags) as Omni Flash 360p first = last frame ($0.14) or flipbooks; the components of round 10 on top | as `pipelines.md` | stacked-alpha ≤ 720p |
| 7 · depth for the peek | Depth Anything V2 **Small** (Apache-2.0; Base/Large are NC) local ONNX on CPU, `cin_depth.py`, grid stripped by a median first | $0 | R8 1024 × 512 |
| 8 · cards for tall near things | Qwen-Image-Layered on fal (Apache-2.0, $0.05) with inpainted background; else SAM 3 cut + cover patch (H3 method) | $0.05 | 1 atlas 2048, `depth_cm` |
- **Per act:** S2 + S3 = ≈ $0.3 drafts + $0.01 final; 4 acts (1700, 1755 peak, 1756 rebuild, today) ≈ **$1.2**; the peek for 2 acts ≈ $0.1. Inside ronda 6b's budget.
- **Weight:** 8 plates ≈ 10 MB + 2 depth maps 1 MB + 2 card atlases 4 MB ≈ **15 MB**, the «placas ≈ 15 MB» line of the plan.
- **Today** is not an AI plate: S3 for «hoje» = the then & now photo (H8 / photos from the river), same Repaint drawer.
- **Labels:** every plate is «Reconstrução · IA» with `inputRights {scope: academic}` (licences rule of the plan).

## F3 · How it runs in Unity (GLES3, tablet)
- **Drawer:** the existing `LifeSurface` (Wall/Runtime/WallLife/Kit/Shaders): `_PlateTex` + reveal from `_Origin` + joints held from `_JointTex` (≤ 3 samples, half precision, SRP Batcher). A stop = a plate; the S2 → S3 front needs the outgoing plate in place of `_MainTex`, so it stays at 3 samples.
- **Rung:** `WorldStackRule` Surface › `Repaint` (the same drawer as Time patches and R2, decided WL5). TimeOfDay is under it: a cinema plate carries its own light; window glows, lamps, smoke are components above (FlatAnimation and pieces).
- **Cost:** one opaque plate pass over the panel ≈ the existing Surface cost (< 0.5 ms on Mid). The 6 ms budget is untouched by the canvas itself.
- **AR:** the plate covers the camera image of the panel; registration = the Immersal pose + `LifePictures` (the copy's alignment still to be verified on the tablet).

## F4 · Peek inside (the «espreitar»)
**Answer to «é possível?»: yes, and light, by a diorama built from the painter's eye.**
- **Geometry** (`cin_peek.py`): each plate pixel is pushed along the ray from the painter's eye (2 m in front, at the horizon height) to a ground plane at the panel's bottom edge (so the river starts **flush with the wall**) or a far backdrop (14 m). Standing things get the depth of their foot: the depth map is calibrated on the ground rows. From the painter's eye the diorama is pixel-identical to the plate (`cin/peek_front`): the flat plate can hand over to the diorama with no visible switch.
- **What the visitor does:** walks closer and raises the phone → looks down onto the quay and the river (`cin/peek_closer_up`); higher → into the city, the joints stay on the glass as mullions (`cin/peek_above`).
- **Defect the frame proves:** the tall near tower smears into streaks (`cin/peek_above`, red label). Fix = the dioramas' rule: tall near things on their own cards with the background inpainted (F2 step 8), 2-6 cards per act.
| Option | GLES3 | Cost | Look | Verdict |
|---|---|---|---|---|
| **A · stencil window + displaced grid (256 × 128) + 2-6 cards** | yes (vertex work + alpha cards) | est. ≤ 1.5 ms (to probe) | true parallax, ground to look down on | 🟢 **recommended** |
| B · 3-6 parallel cards only (layers.json) | yes | < 1 ms | layered «pop-up», no ground; looking down shows empty space (tried: black below the cards) | only for lift-outs (F8) |
| C · parallax occlusion / interior mapping in the plate shader | yes | many samples per pixel, no published mobile ms | moves only inside the panel's pixels, cannot look down | no |
| D · Gaussian splats / image-to-3D worlds (SHARP, Marble, HunyuanWorld) | **no** (aras-p splats: no GLES; sort 267-506 ms on a Snapdragon 8 Gen 2) | — | — | no (offline source only; licences: SHARP research-only, HunyuanWorld excludes the EU) |
- **Stencil:** URP Render Objects, refs/masks 0-15 only (URP reserves the rest); known AR bug: a portal turns white with occlusion on → check the renderer asset.
- **No AR (fake AR):** the gyroscope moves the virtual eye; the same diorama works.
- **Animations inside:** v1 = the rebuild act (cranes sway on cards, dust flipbook cards at depth) and the 1700 harbour (boats on the ground plane). Pieces get a depth **behind** the wall: `WorldDepth` today only knows «in front» (0..200 cm) → the container adds «behind» for the window content only.
- **Tracking error:** the window is the whole panel, its edge = the panel frame; a few cm of Immersal drift slides the edge, not the city. To verify on the tablet.

## F5 · How it plugs into what exists
- **Kit levels (v8.1/v9):** Token: the reveal look (front width, grain, edge light, feather, speed) = the existing `--ts-mat-life-*` of `LifeSurface`; no per-use number. Element: Surface (plate mode) = the canvas; the diorama = a container content. Component: «a tela sobe» (canvas rises: front from the origin, joint-snapped). Animation: the moment's first part «canvas → S3 at 0 s», its last «canvas → rest at the end».
- **`MomentRule` (round 11):** a part `{show: canvas-use, at_s, for_s}`; the canvas use is just another use, ordered first.
- **Preview vs cinematic:** preview tier = S0/S1 only, no peek; cinematic = up to S3 + peek.
- **`WorldLayers`/`WorldStackRule`:** Repaint rung (canvas) · FlatAnimation (flat parts) · pieces above; the diorama = THROUGH content behind the wall, stencil.

## The 7 dimensions
| Dim. | Spectrum (F1-F3) | Peek (F4) |
|---|---|---|
| **Design/kit** | the 4 stops; the reveal look in the existing life tokens; 1.2.7 › Elements › Surface › «Canvas» row with ▶ through the stops on the demo wall (option sheet only for the default front) | 1.2.7 › Components › «Look inside» ▶ on the demo wall |
| **Code** | `Wall/Runtime/WallLife/Kit` (LifeSurface plate mode exists; the joint-snapped tile mask + two-plate front are new) · `wall_content_build.py` takes the plate | World container THROUGH: stencil window + `DioramaContent` (displaced grid + cards) + «behind» depth |
| **Editor** | 3.3.5 «+ Add life» › Canvas (pick the plate record per stop) · 6.3 Moment row «canvas → stop» | the window region's content: 360 · **diorama** |
| **Data** | plate = Media record kind `plate` + `canvas.stop` (`tinted·painted·cinema`), `when`, `world.match`, credit + AI label; use `{recipe: canvas, target, record, when, cue}` in `wall-life.json` | `layers` record + `depth` map + `eye {dist_m, height_m}` + `ground` + cards (`depth_cm` < 0 = behind) |
| **Settings** | **no new key**: `wall.life` off → S0; `motion.reduce` calm → 1 s fade S0..S2 only, reduced → cut | `motion.reduce` reduced → the front view only (no parallax) |
| **Navigation** | a wall state (md-29), no page; the Time loupe shows another stop in its glass | a view state, no page, Back unchanged |
| **Time** | one plate per clock stop (c. 1700 · 1 Nov 1755 · 1756-58 · today); chosen by `Overlaps` (until U-TIME-PERIOD: `WhenFits`); dusk ramp only over S0/S1 | the diorama per act with `when` (1756-58 first) |

## Open decisions for the developer (each with the frame to judge on)
- 🔴 **SP1 · Continuous or levels.** 🟢 **Recommended:** 4 stops (S0 tiles · S1 tinted · S2 painted · S3 cinema), reached by a front that turns the wall tile by tile; never a global fade S2↔S3. **Judge on:** `cin/contact.jpg` row 1 + `cin/ramp_continuous` + `cin/r1756_fade_ghost`.
- 🔴 **SP2 · Who regulates it.** 🟢 **Recommended:** the developer, per moment and per target, in data (wall, zone, place); the visitor only via `wall.life` and the Time loupe, no new setting. **Judge on:** `cin/region_riverside` (cinema only on the river zone).
- 🔴 **SP3 · The wall at rest.** 🟢 **Recommended:** S0 tiles at rest; S1 only while the ambient 1700 preview plays. **Judge on:** `cin/s0_tiles` vs `cin/s1_tinted`.
- 🔴 **SP4 · The S3 viewpoint.** The canvas keeps the panel's high, far viewpoint (a matte painting of the panorama), not the street-level shots of `dev_cinema_01/02/05`; closeness comes from the peek and lifted figure cards. 🟢 **Recommended:** yes, keep the panel's viewpoint; take **a** for 1700 (golden sun, glittering river) and **a** for 1756. **Judge on:** `cin/s3_cinema` vs `cin/take_s3_1700_b`, `cin/r1756_cinema` vs `cin/take_s3_1756_b`.
- 🔴 **SP5 · Peek scope.** 🟢 **Recommended:** option A (stencil window + displaced grid + 2-6 cards), the whole panel as the window, acts 1756 rebuild and 1700 harbour first, owned by the World container's THROUGH; a ≤ 15 min tablet probe in fecho 1. **Judge on:** `cin/contact.jpg` row 3.
- 🔴 **SP6 · Joints over the cinema.** 🟢 **Recommended:** the real joints always, faint at S3 («a parede por trás é a base»); plates made without a grid. **Judge on:** `cin/s3_cinema` (faint) vs `cin/s2_painted`.

## Not verified
- GPU ms of the plate front and of the diorama on the tablet (estimates only; no published mobile numbers for POM/interior mapping either).
- Registration is checked by eye (ink overlay); a block phase-correlation metric was unreliable on restyled content and is not reported.
- Immersal drift at the window edge; the copy's alignment on real tiles (20 Jan session / fecho 1 probe).
- Nano Banana 3 (GA 8 Dec 2026, hard masks, layer split) comes from one secondary source: try it in 6b before relying on it.

## Sources (searched 30 Dec 2026)
- Kontext pro $0.04 https://fal.ai/models/fal-ai/flux-pro/kontext · prompting https://docs.bfl.ai/guides/prompting_guide_kontext_i2i · Seedream 4.5 edit https://fal.ai/models/fal-ai/bytedance/seedream/v4.5/edit
- Nano Banana drift https://community.adobe.com/bug-reports-699/nano-banana-generate-tool-changes-size-of-image-when-generating-667733 · compounding grid https://discuss.ai.google.dev/t/bug-nano-banana-3-compounding-mosaic-grid-artifacts-on-every-edit-pass-100-repro-via-3x-keep-unchanged-test/213377
- Qwen-Image ControlNet Union https://huggingface.co/InstantX/Qwen-Image-ControlNet-Union · ComfyUI https://docs.comfy.org/tutorials/image/qwen/qwen-image
- Veo 3.1 first-last https://fal.ai/models/fal-ai/veo3.1/first-last-frame-to-video · Wan 2.2 FLF2V https://blog.comfy.org/p/wan22-flf2v-comfyui-native-support
- Depth Anything V2 (Small Apache-2.0) https://github.com/DepthAnything/Depth-Anything-V2 · DA3 https://huggingface.co/depth-anything/DA3-BASE · Qwen-Image-Layered https://github.com/QwenLM/Qwen-Image-Layered
- Splats not on GLES https://github.com/aras-p/UnityGaussianSplatting · mobile 3DGS timings https://arxiv.org/html/2511.16298v1 · SHARP https://github.com/apple/ml-sharp · Marble export https://docs.worldlabs.ai/marble/export/specs
- URP stencil https://docs.unity.com/en-us/engine/6000.7/manual/visual-effects/stencils.md · portal https://learn.unity.com/tutorial/limit-the-visibility-of-the-portal-world · white-portal bug https://community.nianticspatial.com/t/stencil-portal-turns-white-when-occlusion-is-enabled/2141/2
- Prior art: Louvre × Snap AR (Feb 2026) https://www.louvre.fr/en/explore/life-at-the-museum/the-illustrious-unknowns-of-the-louvre-augmented-reality-gives-new-life-to-masterpieces · QUAKE Lisbon https://www.inparkmagazine.com/pwl-quake/ · restraint argument https://edizionicafoscari.unive.it/editorial-files/journals/000017/2024/000346/ef_art_002011_mag_5_1_farretorras-crespillomari-soares_-18157_2024-06-25_11-49-23.html
