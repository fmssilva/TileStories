# Wall life v6 · independent critic (swarm step 3, 30 Dec)

Read-only review of `_wall-life.md` v6 as art director + tech lead. Sources looked at: the plan (261 lines), `refs_dev_30dez/ref04`, `ref06` (+ README for the others), `swarm/refs/refs.md` §0-§4, `howto.md`, `web.md`, `github.md`, `integration.md` §3.4/§3.5/§9, the v4 prints `e4_luzes`, `e5_rio`, `e9_sismo`, `cmp_base` (premium), and today's Unity peaks (`TestEvidence/rounds/U-LIFE-KIT-1/recipes_sheet.jpg` + `strips/kit_r4_2`, `kit_r5_2`, `kit_r7_2`, `kit_r9_wall_2`, `kit_r10_3`), `cost.txt`, `gles3.txt`, `U-LIFE-KIT-1.review.md`.
Line numbers = `_wall-life.md` v6. Worst first. Each finding: what, why, fix (line → change).

**Verdict in one line.** The split code + outside art (D9) is right and the research is good, but as ordered the plan builds 10 rounds blind and tunes the look in one Unity close. And no step fixes the target picture at the refs' level before building. So it ships the kit at today's level (tints, grey quads, squiggles) plus some flipbooks, not ref04/ref06.

---

## 1 · Critical: no target frame at the refs' level; the v4 language is below the bar for the hero beats
- **What.** Each recipe's «Prints» column (L77-88) points at v4 mockups. For the drama beats those mockups are themselves 2010s-looking: `e9_sismo_premium` = thin grey crack lines + 8 small square chips on an unchanged wall; `e4_luzes_premium` = a string of fairy-light dots (reads Christmas, not candle-lit 1755). The refs (`ref04`, `ref06`) show something else: a big smoke mass over the city, fire shapes with a hot core, a wave front, tilted buildings, and one warm light against a cold one. The plan's own bar (L15, «never transparent regions and lines») is not met by the very prints it builds to. Rule 7 says the look reference = the decided prints, so builders will copy v4, not the refs.
- **Fix.** Add a step **0 · beauty frames** to U-WL-ART (L98-100), before PLAYERS/QUAKE-1 start. For each hero beat (quake peak, fire + smoke, wave, dusk with lit windows, then → now), one paint-over still of the **real wall crop**, made with Nano Banana Pro on held credit (≈ 6 × 4 takes) at the ref04 bar, inside the azulejo medium (cobalt + amber). The developer picks them on one sheet and they become the decided prints (rule 7) for those recipes. L77-88: add a column «Beauty frame» next to «Prints», and make the v4 print the floor, not the target. Cost: about $1, half a day.

## 2 · Critical: the look is tuned in one Unity close after 10 blind rounds
- **What.** L46 + L47-60: rounds 2-11 are «sem Unity», and U-WL-UNITY-1 (L222-224) does «one compile, fixes, prints». Wall life is a look domain: PLAYERS (L) writes new shaders (flipbook + motion-vector blend, stacked-alpha video, palette remap, interior mapping), and QUAKE-1 (L) choreographs a 40 s piece. None of it can be judged without prints, and rule 3 says done = prints looked at. A single close turns ~8 slices of compile errors plus every look iteration into one L job. That is the exact «tuned at the end» pattern that produced today's sheet.
- **Fix.** L46 and L47-61: split the Unity work into **two closes**.
  - Close A, right after group A: KIT-1 fixes + PLAYERS + STAGE. Prints of each recipe and player against its beauty frame, and the developer picks.
  - Close B, after group B: PLAY, ITEM, QUAKE-1, GUIDE, COMPOSE.
  - Better still, add a **U-WL-LOOK** lane: one Unity owner who owns `Kit/` and `Kit/Shaders/` all the way through and iterates recipe by recipe with prints. Group A/B code lanes then never touch `Kit/` (rule 4 stays: one owner, one job).
  - L224 «prints of each screen in 4 looks»: also add the falsifiable checks from `U-LIFE-KIT-1.review.md` G8 (joint luminance, no flat tint, loop seam, contact shadow) to every new player.

## 3 · Critical: today's Unity peaks have defects the plan does not name or fix
The plan (L27) says only «the peak still reads as thin paint». The strips show concrete defects. Each one needs a line in KIT-1's close list or in LOOK:
| Recipe | Unity peak today | Why it looks cheap | Fix (where) |
|---|---|---|---|
| R9 (`kit_r9_wall_2`) | translucent **grey rectangles** + free **squiggle lines** crossing tiles | exactly the banned «transparent regions and lines»; the cracks ignore the grout, and the chips have no matter | cracks run along the grout first and then branch into the glaze: drive them from the H2c reveal map (L86 says «máscara H2c»; the strip looks procedural). Chips = tile-textured pieces sampled from the wall copy with a **dark plaster hole** behind (cover), plus contact shadow; never a grey quad. L86 → add «chips sampled from the copy, hole colour token» |
| R5 (`kit_r5_2`) | the whole region is smeared; **joints wave**; blocky dither squares | joints swim (breaks «juntas por cima», L14/L145); isotropic distortion reads as a glitch, not water (refs §4 Catlike: directional flow) | flow only inside the river mask, amplitude ≤ a few px, `LifeJoints` re-laid on top, bilinear feathered mask; directional flow per `Scrawk/Tiled-Directional-Flow` (github §1, study). Compare with v4 `e5_rio`, which is good |
| R7 (`kit_r7_2`) | the lifted boat has a **white halo and rainbow fringe**; a ghost stays in the hole | alpha fringe = sticker look | premultiplied alpha + 1-2 px edge erode; the hole filled by a cover patch (Qwen-Image-Layered, L117); soft contact shadow offset down |
| R10 (`kit_r10_3`) | a flat **mauve multiply** over the whole wall | an Instagram filter; no light story (L15 rule 1) | `Superfície.tingir` gains a **gradient-map mode** (luminance → 3-stop ramp: shadows blue-violet, highlights warm; one 256×1 sample, GLES3-cheap) + a vertical falloff + R4 windows lit. L87 → «grade by ramp, not multiply» |
| R4 (`kit_r4_2`) | an orange blob behind the marker | additive amber on cream tiles in LDR clips to a yellow-white wash; light only reads against dark | R4 always comes with a local darken of the surroundings (the dusk copy), and the glow sits in the **painted window shapes** (emissive mask), not a round halo. L81 → «light reads against a darkened copy» |
| all | big pink markers + white labels on top of every peak | they kill the frame; the prints are not in the play state | the demo must enter `PlaceState.WallAnimating` (exists: `PlaceGroupRule.cs:36` hides places) before the peak capture. L67 «Fim» → «peaks captured in WallAnimating» |

## 4 · High: AR composite is never judged (wall copy vs camera feed)
- **What.** Every AS recipe repaints a **wall copy** that sits over the real tiles. On the tablet the copy and the camera feed differ in white balance, noise, sharpness and exposure, and tracking jitter moves it 1-3 mm. That mismatch is the number-one reason AR murals look like stickers. All plan prints are flat-wall (LivingRoom/Panorama photo). AR alignment is pushed to «fora do domínio» (L225), and `web.md` §2.1's light-estimation match was dropped.
- **Fix.**
  - L225 → bring into the domain: (a) the copy's exposure and tint follow ARCore ambient intensity and colour correction each frame (web §2.1, cheap, two uniforms); (b) a grain token on the copy that matches camera noise; (c) the copy feathers into the feed at the region edge (`world.blend.feather_cm` already exists, L137).
  - L224 → add one **«feed composite» print** per hero recipe: the copy over a tablet photo of the real panel (different WB and noise), so the seam is judged before 20 Jan.

## 5 · High: the 1755 sequence is a 5-second slideshow, and its peaks fall back to static pictures
- **What (L193-204).** Eight beats in 40 s, each 3-6 s and in series. Rule 4 (build-up, peak, settle) cannot fit in 4 s, and the refs are **simultaneous** (ref04/ref06: fire + smoke + wave + collapse in one frame). Three beats drop the drama for a static picture: 18-22 «the crowd» = an engraving laid beside the scene, 22-28 «wave» falls back to engraving q01 + a map, 34-37 «ruins» = Le Bas beside it. Engravings popping up beside the scene mid-climax split the eye on a phone screen.
- **Fix (rewrite L193-203 as 3 overlapping acts).**
  - **Quake** 0-16: bells and candles, then the shake, cracks, chips and roof fall, then dust in the shaft.
  - **Water** 14-26: the sea pulls back, the wave front comes in, boats tilt.
  - **Fire** 22-36: fire on the candles' churches, and the smoke mass grows and **stays** to the end.
  - **Now** 36-40.
  - Layers persist and overlap (smoke never «ends»).
  - Move all ON engravings to a **«How we know» coda** after 40 s (or a chip tap), not inside the climax.
  - Crowd: 10-20 figures cut from the panel itself, sliding along a path (the H3 carriage method, 2-4 frames, already made). That is cheap and stays in the medium. Pull it before 20 Jan instead of an engraving.
  - Wave floor: pull a **code twin** for R13 (the Hokusai claw-foam plate pushed along the river mask + flow + foam particles, howto F4 way 1) into QUAKE-1, so the beat never falls back to a static picture. The video stays the upgrade (L121).

## 6 · High: everything on the wall plane = no AR depth, against the plan's own rule 2
- **What.** L144: flipbooks play «em cartões no plano da parede». The fire, smoke, dust, embers and wave are all flat on z = 0. In AR, moving the phone shows a flat decal. The one thing AR has over a video (parallax) is used only in R6/R7 and in the portal, after 20 Jan. Refs rule 2 (layers at different speeds) becomes layers at different **depths** in AR.
- **Fix.** L144 → the flipbook player takes `depth_cm[]` per card layer:
  - fire tongues stay on the tile (z ≈ 0, the medium);
  - the smoke plume = 2-3 cards at increasing depth (e.g. 2 / 6 / 12 cm; a token, clamped by the outdoor max-lift token from web §1);
  - embers and dust in the shaft at mixed depth;
  - the light-shaft cards tilt off the wall (howto F1).
  - Fade against the wall plane, never soft particles (L14 already).

## 7 · High: the parallel order has hidden dependencies and two owners on shared data
- **U-WL-ART (L52) depends on U-MD-RECORD-2 (L53).** ART writes `Data/media/*.json` records (L100) in the schema that RECORD-2 defines (`still, fallback, make, evidence, review, tier`, kinds `flipbook`, `clip3d`, L134). `integration.md` §9 already lists ART → RECORD-2. Fix: L52 «Depende» → «D7; records after the RECORD-2 schema». Until then ART writes only `SourceMedia/` + `READY.json`. Better: freeze the record JSON shape (fields + kinds) as text in **U-WL-DOCS-2** (L91-95) so ART, RECORD-2 and PLAYERS all read one contract from day one.
- **U-WL-PLAYERS (L54) depends on RECORD-2** (it reads `flipbook`/`clip3d` records and `world.blend`). Fix: L54 «Depende» → «1, 4 (or the DOCS-2 contract)».
- **U-WL-QUAKE-1 (L57) depends on ART** (fire/smoke/dust flipbooks, wave, crack mask) and on **D10** (L114). Fix: L57 → «5, 6, 3, D5, D10». QUAKE-1 ships with the code twins if ART is late.
- **`places/<id>.json › regions[]`**: STAGE writes `role` (L155), and Markers' U-REGION-1 owns the region states (L9, L158). Two rounds on one file. Fix: L155 → «roles written by U-REGION-1's owner (Markers) or in a dev fixture `Wall/Dev/WallLifeKit/fixture.json` (review G11); STAGE only reads».
- **STAGE «sem Unity»** (L54) vs `integration.md` §9 «M, Unity, depends U-REGION-1»: the two docs disagree. Fix: L158 already says «doesn't wait»; also write in L54 «Unity: no (prints in close A)».

## 8 · High: the scope does not fit 21 days; spread wide, the wow ends up thin
- **What.** Today is 30 Dec and the date is 20 Jan. L47-60 lists 11 rounds (4 L) + 11 recipes + 5 players + Compose + Guide + Item, and the «núcleo» (L61) is still 8 rounds with 3 L. Breadth at kit level is what the sheet already shows.
- **Fix.** L61 → name **3 hero moments**, made to beauty-frame level, and keep everything else at kit level:
  1. 1755 (quake + fire/smoke + wave),
  2. dusk with lit windows (R10 grade + R4 in window shapes + interior-mapping TRY from web §3),
  3. then → now crossing (R2 photo, the same Repaint drawer).
  - Drop GUIDE and COMPOSE-0 to «if room», behind ITEM.

## 9 · Medium: fire made from a Mantaflow sim + a gradient remap will not look «painted»
- **What.** L112: Blender Mantaflow fire in grey, remapped by palette. A remapped physical sim reads as «stylized realistic», not the hand-drawn 12 fps fire of ref04/Arcane (refs §2). Also this PC has Intel Iris Xe (github §0.4): sim + render of 64 frames will be slow.
- **Fix.** L112 → a 3-way **bake-off on one print** (the beauty frame):
  - (a) Unity CC0 flipbook remapped (placeholder);
  - (b) Mantaflow, posterized to 3 bands + held on twos (12 fps) + an offline Kuwahara/brush filter on each frame (`TxN/UnityURP_Kuwahara` or ffmpeg, github §1 «try on a plate offline»);
  - (c) an AI painted-fire loop on the wall crop (first = last frame, web §4.2) cut into a flipbook.
  - The developer picks. EmberGen stays after 2.0 (L114 ok).

## 10 · Medium: the developer has no Editor for wall life before 20 Jan
- **What.** L155: uses edited «à mão até U-WL-EDITOR», and U-WL-EDITOR is after 20 Jan (L242). The developer only gets 1.2.7 (the look) and JSON. His ask is «o developer a fazê-las», and the 6.3 moments, 5.1 Blend and Match 3 points are all later.
- **Fix.** Pull a thin **U-WL-EDITOR-0 · S** into group B (`Wall/Editor` + `PoiEditor`, rule `editor-rows`): 3.3.5 «+ Add life» = recipe (thumbnail from `still`) → target → cue → ▶, 3 clicks. Import = drop a file → record + **auto-match by the homography tool** (`hero/source/registration.json`, howto §4) with Match 3 points only as the fallback. The rest stays in U-WL-EDITOR after 20 Jan.

## 11 · Medium: the visitor's Compose «Vida» step does nothing in a PNG
- **What.** L214: Looks → Vida (R3/R4/R5 by role) → Peças → Celebrar → **PNG**. Wind and river flow are motion, so in a still they are invisible, apart from R4. The roles (sky, river, tree) also mean nothing to a visitor.
- **Fix.** L214 → v0 = Looks → Peças (+ Azu) → Celebrar → PNG, with life frozen at its best frame automatically, and **no role toggles for the visitor**. «Vida» comes back with the 10 s clip (U-AL-COMPOSE-1, L243). Note: `cmp_base_premium` (the colour look) is horizontal colour bands (blue/yellow/green/cyan): a gradient-tint look. Use the R1 plate (beauty frame) as the Compose «Cor viva» source, not the code tint.

## 12 · Medium: no early phone cost number before formats are committed
- **What.** L73: «≤ 6 ms GPU on the tablet on 20 Jan». `cost.txt`: GPU ms is not measurable in the Editor. The heaviest beat (full-wall copy at 4 samples + half-screen smoke at 2 layers + one stacked video + the camera background) is first measured after every format is built.
- **Fix.** L225 → ask the developer for a **10-minute tablet probe in close A** (one APK, the worst beat only, Android GPU Inspector or frame timing), per the `device-session` skill. If it is over budget, drop the smoke to 1 layer and the video to 540p before QUAKE-1.

## 13 · Low: too many open questions go to the developer
- **What.** L253: «respond to D3, D4, D5, D7, D9, D10, C1-C14» = 20 items.
- **Fix.** L253 → the lead takes the C items by recommendation (architecture housekeeping: C2, C4-C6, C8, C11, C12, C14). The developer sees only **D3, D7, D9, D10, C10 + the beauty-frame picks**.

## 14 · Low: what is right (keep)
- D9 code + outside art; one player per asset kind with a code twin and a `still` (L139-148).
- Stacked-alpha H.264, one decoder.
- glTF for H2 (40 nodes), with VAT only after the tablet test.
- Licence hygiene: OpenVAT GPL as a tool only, DA V2 Small only, no BY-SA.
- Sculta judged correctly as CAD-only (L252); rust-blender-mcp optional.
- First = last frame loops.
- Tragedy rules and honesty labels.
- No new settings keys.
