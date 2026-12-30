# Wall life · lane (b) BREAK + FIRE LIFE (swarm, 30 Dec 2026)

Lane (b) study (`__AI_Architect.md` §6b) for two of his 30 Dec asks (`dev_inputs_30dez.md` «30 Dez, 13:03-13:40»): **the quake really breaks the wall** (building pieces cut out of the picture, falling, breaking, rubble on the ground, «quase inverso à construção»), and **a fire with a life** (takes b + d: small → spreads → peak → fire 50 % smoke max → fire 10 % → smoke only → gone; driven by area + start moment + end moment, or a part of that life). By feature, in the 7 dimensions, tied to v8.1 (`_wall-life.md`: 4 kit levels, `MomentRule`, `when`). Drafts on the real face v2-A: `../img/break/contact.jpg` ($0; scripts `_4.2_TileStories_Lab/hero/scripts/wl_break_draft.py`, `wl_fire_life_draft.py`).

## In 10 lines
1. **Break = one component, «Pieces»**: a building's mask is cut once, offline, into 40-150 pieces. One simulation is baked into a **per-piece track** (x, y, angle, lift). The tablet only plays the track: no live physics.
2. **2.5D by default**: the pieces stay near the wall plane, at `on-wall` lift with a contact shadow. They sample **the wall copy itself** (UV polygons), so they need no new texture. **3D glTF** (the H2 path) is only for one hero collapse per act that falls out toward the visitor (`breakout`, cinematic only).
3. **The cut lines are the cracks**: R9's crack mask for a breaking building comes from the same piece borders, so cracks run where it will break (row 1, frame 2).
4. **Fracture by courses** (staggered masonry blocks, joints as hard cuts). That gives **«the reverse of construction» for free**: the same pieces go back home course by course, eased (row 2). This is not a time-rewind, which reads as magic (web §3).
5. **Rubble is not a new thing**: it is the Pieces' last frame. It holds as a **state by the clock** from the quake until the rebuild moment uses it up.
6. **What shows in the hole is the spectrum**: at the mosaic end the mortar bed shows (the tile is gone). At the cinema end the city goes on behind it (a cover plate). It is one field of the record, chosen by the spectrum level, never per use (row 1, frames 6 and 7).
7. **Fire = one component, «Fire (life)»**: a flame atlas + a smoke atlas + amber light + embers + sound. Everything reads **one life value u**: fire F(u), smoke S(u), the spread front, the b → d look and the light.
8. **The curve is a kit token** (`fire-life`, the 8 keys from his words). Per use he gives only **content**: area, ignition point, start moment, end moment, and optionally a **range** of the life (e.g. «only burning» u 0.22-0.58). That obeys the look rule (no look argument per use).
9. **Time**: in a moment, u comes from `at_s`/`for_s`. On the clock (the fire burned 1-6 Nov), u comes from the date inside `when`. So a Compose still on 3 Nov shows «smoke max», never a looped peak.
10. **Rounds**: a 2.5D Pieces player is small code. 🟢 Recommended: it goes into the **slice (round 5)** in place of `roofline_fall.glb`, whose face is not on v2-A (its `READY.json` note). The fire flipbook of the slice already reads u. Art round 6 adds two pipelines: piecesets and the flame/smoke split atlases.

## A · The wall breaks (R9 grows: cracks → pieces → rubble; R8 = the same pieces rising)
### A1 · How the pieces are cut
| Step | How | Who / tool | Cost |
|---|---|---|---|
| Building mask | the region with role `building` (U-WL-STAGE roles; Markers' U-REGION-1 draws it) or, until then, SAM 3 «building» on the face + a hand fix | script / SAM 3 | $0-0.005 |
| Hard cuts | tile joints (the face's joint map, U-LIFE-KIT-1) — the wall breaks at joints first, the twin's crack rule | `h2c_face.json` pitch/offsets | $0 |
| Pieces | **course-blocks**: seeds on a staggered grid (course height ~1.2-1.5 cm on the wall, block 1.7-2.9 cm), anisotropic Voronoi (wide, flat blocks), jitter for broken edges; edge pieces below the roof line may stay standing (a ruin keeps walls) | `wl_break_draft.py` today → `tools/wall_pieces_build.py` (converter step, U-TL-CONVERT) | $0 |
| Alternatives | **tile shards** (Voronoi inside a tile, glaze cracks: R9 «cacos» near cracks) · **whole tiles** fall (the mosaic end, «partir a parede mesmo») | same script, `pattern` = kit token per spectrum level | $0 |
- Draft: 55 pieces, of which 33-42 fall (the ground floor and some side walls stay).
- Every value here (course cm, block cm, standing share) is a **token**. The developer picks the building, never the piece size.

### A2 · How they fall and settle (on the tablet)
| Way | What | GLES3 cost | Verdict |
|---|---|---|---|
| 2D flat | pieces turn in the wall plane only | ~free | ✗ reads as a paper cut-out |
| **2.5D baked track** ✅ | x, y, angle in the plane + lift z (`on-wall` ≤ 12 cm) + a small baked tilt that shades the piece; contact shadow from the lift; pieces overlap in depth, so the pile is a low cone, not a tower | **1 mesh, 1 draw call**, pieces sample the copy already in memory; CPU rewrites ≤ 150 quads/polygons a frame; track ≈ 20-60 KB (int16, 15 fps) | **adopt** for every building |
| 3D baked clip | Blender Cell Fracture + rigid body → glTF (H2: 40 nodes, 994 tris, 277 KB) | 40-100 transforms, 1-2 draw calls | **keep** for one hero collapse per act, cinematic, `breakout` |
| VAT rigid (pivot + rotation textures) | same data as the track, read in a vertex shader | needs vertex texture fetch (GLES 3.0 has it; not tested on our tablet) | only if a facade needs > 300 pieces (after 20 Jan) |
| Live physics (PhysX / Physics2D) | simulate on the device | no credible ms figure for 50-200 bodies on a mid tablet; Unity 6.3's new low-level 2D physics says it «works on platforms that support compute shaders» | ✗ skip: different on every device, no art direction, risk to the 6 ms |
- **The sim is offline.** Draft = our 2D sim (gravity at the H2 scale 10.3 cm/s², a rubble heightfield, 35° angle of repose, depth share 0.3). Final = Blender rigid body (generalise `h2_blender.py` to a mask + N buildings), constrained to the wall like H2 (`TILT_KEEP`). Its output is **both** the 2.5D track and, for the hero building, the glTF. $0.
- **Order and timing**: the crack reaches the top first; release goes from the top down; the tower goes before the nave. Everything is at rest by ~4 s, and the clip ends when the last piece is still (H2 P9.4 rule).
- **Dust** = the existing flipbook player in an amber shaft. **Sound** = clatter one-shots at landings. **Haptic** = `quake-rumble`, plus one pulse per landing cluster (Reduced = 1 pulse).

### A3 · Rubble and the «reverse construction» are one component
- **Pieces** `{pieceset, direction: break | build, order: courses | release}`. Direction and order come from the **recipe**, never from the use:
  - R9 break = `break` + `release`;
  - R8 rise = `build` + `courses`.
- **Build** starts from the break's last frame (the rubble pose). Each course moves home in turn, bottom first, eased out with a small hop (row 2). A pure time-reverse is kept only as a Lab toy: it reads as magic, not building.
- **Rubble** is the pose at the track's last frame, held as a **state**. Before the quake the building is whole. During the quake moment the track plays. Afterwards the rubble pose + cover stay until the build moment's `when` (1756-58) consumes them.
- 🟢 **History**: the Baixa was not rebuilt with the same churches. So R8 on the Baixa uses a **new pieceset cut from the reconstruction plate** (the Pombaline block), rising from the rubble zone. It is the same component with a different pieceset. The church rises with its own pieces only where it was really rebuilt as it was. The Carmo never was: it stays a ruin to this day.

### A4 · The hole (what shows when a piece leaves): the spectrum decides
| Level | Cover | Art | Frame |
|---|---|---|---|
| mosaic end | the **mortar bed** (grey-beige, mottled) with the dark broken rim (the shard-hole token) | none: a kit material | row 1, frame 6 |
| cinema end | the **city behind** the building: an AI cover plate «ruins of <building>, same hand» (Nano Banana 2.1, $0.034 a take) | 1 plate per building | row 1, frame 7 (the draft inpaint is a smear, a placeholder only) |
- The record carries both covers. The **spectrum level** chooses which one plays (the other lane's study). It is never chosen per use.

### A · 7 dimensions
| Dim. | What |
|---|---|
| **Design/kit** | Tokens: `pieces-course-cm`, `pieces-block-cm`, `pieces-stand-share`, `pieces-pattern` (by spectrum level), `rubble-repose`, `rubble-depth-share`, `fall-g`, `cover-mortar`, shard-hole rim; reuse `on-wall`, contact shadow, `quake-rumble`. Element: **Piece track** player (new, `Kit/Players/`). Components: «Building breaks» / «Building rises» = **Pieces**; «Rubble» = the Pieces state, not a 3rd component. Animations: R9 grows (cracks → pieces), R8 uses `build`. |
| **Code** | `Kit/Players/PieceTrackPlayer` (one mesh; reads polygons + track; draws the shadow as a 2nd pass of the same mesh, offset and dark); `Kit/Components/pieces.json`; the clock state (whole / track / rest / build) in the director; offline `tools/wall_pieces_build.py` (cut → sim → track → R9 crack mask from the borders). |
| **Editor** | 1.2.7 › Components › «Building breaks» ▶ and «Building rises» ▶ on the fixture, with a scrub bar. 3.3.5 «+ Add life» › Breaks: pick building region → when → ▶; **«Make pieces»** runs the offline tool (Editor only) and writes the record. Moment row as is. No slider for size or speed (tokens, 1.2.7). |
| **Data** | Record `kind: pieceset` `{mask, polygons (UV), course[], release_s[], track (bin, fps, frames, rest_frame), covers {mortar: token, plate: recordId?}, make {tool, seed}, when}`, in the owner folder (DH-16: a named building → `places/<id>/`, a generic one → `wall/`). Use: `{recipe: R9, target: {region: "building:<id>"}, cue, when}`. |
| **Settings** | No new key. `motion.reduce` → 3 stills cross-faded (intact · cracks · rubble), 1 pulse; Calm → the same 3 stills (QuakeRule); `wall.life` off → nothing; `sound.*`, `sound.vibration`, `sound.haptic_strength` for clatter and pulses. |
| **Navigation** | None new. Plays inside a moment; the ruin state shows whenever the clock sits between the quake and the rebuild. |
| **Time** | The track plays at 1 Nov 1755, 9h40 (`at_s` inside the moment). From 9h40 to the build's `when` the rubble holds. The build plays 1756 → 1758. The preview never shows a fall (tragic, still only). |

## B · Fire with a life (R14 «Fire» + the slice's fire)
### B1 · One life value drives everything
- `u` = 0 at the start moment and 1 at the end moment. With a range `[u0, u1]`, `u_eff = u0 + (u1 − u0) · u`.
- **Curve token `fire-life`** (keys from his words; row 3, under the strip):

  | u | 0 | 0.05 | 0.22 | 0.40 | 0.58 | 0.74 | 0.86 | 1 |
  |---|---|---|---|---|---|---|---|---|
  | fire F | 0 | 0.15 small | 0.60 spreads | **1.0 peak** | 0.50 | 0.10 | 0 | 0 |
  | smoke S | 0 | 0.08 very light | 0.35 more | 0.55 mid | **1.0 max** | 0.60 mid | 0.30 | 0 |

  Smoothstep between keys.
- **What u drives:**
  - **The spread front** crosses the area from the ignition point by `fire-spread-end` (u 0.40 = at the peak). A card ignites when the front reaches it and grows with its own age. Final: a grey **ignition-time mask** per area (geodesic distance along roofs from the ignition point), thresholded by u. This is the «fire spreads» of current practice (Far Cry 2 cells, web §4) at zero runtime cost.
  - **Look b → d**: take b while small (u < 0.08), cross-fading to take d by u 0.33. That is his «fogo b pequeno … topo»: one recipe, two atlases.
  - **Flame cards**: size and alpha from F × age.
  - **Smoke cards**: alpha from S. They lift off the roofs as F drops (smoke only at the end) and turn cooler grey as the fire dies.
  - **Amber light** on the wall (`#FFB347` token) from F. **Embers** from F > 0.5. The **sound bed** fire crackle follows F, and the wind follows S.
  - **Scorch** (Surface tint, token `scorch`) grows with the integral of F. Like rubble, it is a state that stays after the fire (the «ruins under smoke» Calm frame).
- **Art requirement**: **flame and smoke as two separate atlases** (Mantaflow flame and smoke grids rendered as two passes; EmberGen exports passes). The draft splits them by colour, which loses the flame cores (thin flames in row 3). That is the draft's limit, not the method's. Motion-vector blending (web §4, a fragment UV offset, fine on GLES3) halves the frames.

### B2 · Cost on GLES3
- Per burning building ≤ 5 flame + 5 smoke cards. ≤ 2 overlapping layers per pixel (G4).
- Atlases: b small at 1024 (≈ 0.5 MB ASTC 6×6), d at 2048 (≈ 1.9 MB) × flame/smoke = **≈ 5 MB** for all fires (inside the plan's 11 MB flipbook line).
- Estimate (not measured): ~1-1.5 ms GPU at «smoke max» over a third of the screen. Smoke overdraw is the cost, so the slice's 1-layer fallback applies to smoke first.

### B · 7 dimensions
| Dim. | What |
|---|---|
| **Design/kit** | Tokens: `fire-life` (the 8 keys), `fire-spread-end`, `fire-look-bd` (0.08 → 0.33), `fire-cards-per-m`, `smoke-lift-cm`, `scorch`, amber `#FFB347`, `breakout` for the smoke column. Elements: flipbook (round 9) ×2 layers, light, embers (particles), sound, Surface tint. Component: **«Fire (life)»**. Animation: R14 = uses of it. |
| **Code** | `Kit/Components/fire_life.json`; one `LifeCurve` evaluator (token → F, S), shared by every fire; the flipbook player gains `alpha × curve` and `size × curve` inputs (no new player); the ignition-time mask from the converter. |
| **Editor** | 1.2.7 › Components › «Fire (life)» ▶ with a **u scrub bar** and the curve drawn read-only (the curve is edited only in its token row). 3.3.5 «+ Add life» › Fire: **area** (pick a region or draw it) → **ignition** (tap) → **start / end** (dates from `when`, or `at_s`/`for_s` in the Moment row) → **range** chips: whole life · only burning (0.22-0.58) · only smoke (0.58-1) · from the peak (0.40-1) → ▶. |
| **Data** | Use `{recipe: R14, target: {region|polygon}, ignite: [x, y], when, range?: [u0, u1]}`; records: flame atlas, smoke atlas (b and d), ignition mask (derived). `range` is content (which part of the story), not look. |
| **Settings** | No new key. `motion.reduce` → the still at the use's middle u, no flicker; `sound.*` for the bed; `wall.life`. |
| **Navigation** | None new. |
| **Time** | Two clocks, one curve. **In a moment**, u = (t − at_s) / for_s. **On the clock**, u = the date's place inside `when` (1 → 6 Nov 1755), so a stop at 3 Nov shows «fire 50 %, smoke max». Tragic: never a looped preview; the Compose gets the still at u. |

## C · Where it lands in v8.1
| Round | Adds |
|---|---|
| 5 slice | 🟢 **Recommended:** Pieces 2.5D for **one v2-A building** (the domed church in the draft, or the Carmo once its region exists) in place of `roofline_fall.glb`, whose face is not on v2-A. The slice fire flipbook reads `fire-life` u. Small code: one player + one curve. The tablet ms number covers both. |
| 6 art | Two new pipeline rows. **Piecesets**: mask → cut → Blender sim → track + crack mask + covers, 2-3 buildings, $0 + 1 cover plate each ≈ $0.1. **Fire**: flame/smoke split renders of b and d, $0. |
| 7 converter | `wall_pieces_build.py` step; ignition masks |
| 9 elements | Piece track player (generalised); flipbook `× curve` inputs |
| 10 components | Pieces (break/build), Fire (life); R8 «arcada a subir por fiadas» = Pieces `build` |
| 11 stage | the clock states (whole / rubble / rising; scorch) in the director; u from `when` |
| 14, 16 | the quake uses them; the rebuild consumes the rubble state |
| 18 Editor | «Make pieces», fire area/ignition/range rows |

## D · Web and GitHub, live 30 Dec 2026 (lane agent; [S] = seen in a search result only)
- **Picture fracture.**
  - [mjholtzem/Unity-2D-Destruction](https://github.com/mjholtzem/Unity-2D-Destruction) (MIT, 2018): Voronoi pre-fractured in the Editor; its author discourages runtime. Borrow the cutter idea.
  - [sinanata/unity-mesh-fracture](https://github.com/sinanata/unity-mesh-fracture) (MIT, 2026-07): URP Voronoi + pre-bake cache; its sprite demo keeps the atlas UVs. Study.
  - [Unity PhysicsExamples2D `SpriteDestruction`](https://github.com/Unity-Technologies/PhysicsExamples2D) (Unity Companion License, 2026-12): the closest to our case, a building picture cut and falling. But the 6.3 low-level 2D physics needs compute shaders ([manual](https://docs.unity.com/en-us/engine/6000.3/manual/unity2d/2d-physics-api/get-started/introduction)), so it is usable at most for Editor baking.
- **Baked playback.**
  - The glTFast clip ([features](https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.14/manual/features.html)) stays for the 3D hero.
  - [Houdini Labs VAT 3.0 rigid mode](https://www.sidefx.com/docs/houdini/nodes/out/labs--vertex_animation_textures-3.0.html) (pivot + rotation textures) is the encoding to copy if we ever go VAT.
  - [OpenVAT](https://github.com/sharpen3d/openvat) (GPL tool) has no per-piece rigid mode in its README.
  - Live PhysX: no credible mobile ms figure found. Sleeping bodies are not updated ([physics manager](https://docs.unity.com/en-us/engine/6000.3/manual/unity-editor/editor-settings-reference/comp-manager-group/class-physics-manager)); `Physics.Simulate` (Script mode) allows baking in the Editor.
- **Reverse construction.**
  - [Doctor Strange reverse destruction](https://vfxblog.com/2016/11/16/howd-they-do-that-hong-kong-reverse-destruction-in-doctor-strange) [S]: a rewind reads as magic. Building reads as courses + ease + settle.
  - Blender «AutoReverse» (MIT, 2017): skip, reversing our own track is trivial.
- **Fire life.**
  - Far Cry 2 fire spread [S] ([interview](https://gamedeveloper.com/game-platforms/interview-how-i-far-cry-2-i-s-fire-fuels-spreads)): cells heat their neighbours and burn out. For a fixed painting, a painted ignition-time mask thresholded by u is enough.
  - [Motion-vector frame blending](https://www.klemenlozar.com/frame-blending-with-motion-vectors/): adopt.
  - EmberGen render passes [S]: separate emissive/alpha/MV.
  - The Mantaflow flame/smoke split is **not verified**: test it by rendering flame-only and smoke-only.
  - No mobile-ready open fire-spread repo: [FireSpreadingUnity](https://github.com/georgethejournalist/FireSpreadingUnity) is a compute shader and never burns out, so skip.

## E · The drafts, looked at critically (`../img/break/contact.jpg`)
- **Row 1, break**: the order reads right (cracks → dome → courses → pile → rest), and the pile sits on the square as a low cone with contact shadows. Weak points:
  - the mortar hole still reads as a stencil (it needs a stronger broken rim and torn beams);
  - the rubble blocks are too even and too bright on their white glaze backs;
  - the dust is faint;
  - frame 7's inpaint is a smear, a placeholder for the cover plate.
- **Row 2, rebuild**: the same pieces go home course by course, and the whole matches frame 0 exactly. The 35 % frame shows the mortar hole above the rising courses, which is right for the mosaic end.
- **Row 3, fire life**: the life reads left to right as he described it, and the curve under it is aligned to the frames. Weak points:
  - the flames are thin and low, far from `dev04` (the colour split lost the flame cores);
  - at «smoke max» the smoke is a brownish flat band;
  - u 0.05 is barely visible and u 0.86 is faint.
  - Final art (separate flame/smoke renders, the card count from `fire-cards-per-m`) is the fix; the curve stays.

## F · Open decisions (for him; the kit default stays until he picks on the frames)
- 🔴 **B1 · The hole: mortar or city behind.** **Judge on:** row 1, frames 6 and 7. 🟢 **Recommended:** it follows the spectrum level, mortar at the mosaic end and the plate at the cinema end. The slice uses mortar (no art, «partir a parede mesmo»).
- 🔴 **B2 · Fracture pattern.** Options: course-blocks / tile shards / whole tiles. **Judge on:** row 1, frame 2 (the cut lines). 🟢 **Recommended:** course-blocks for buildings (they give the rebuild by courses), tile shards for the R9 cacos near cracks, whole tiles only at the mosaic end.
- 🔴 **B3 · 2.5D for every building, 3D only for one hero per act.** **Judge on:** row 1, frames 4-5 next to `H2/roofline_fall_end_on_wall.png`. 🟢 **Recommended:** yes.
- 🔴 **B4 · The rebuild.** The same pieces by courses, or the new Pombaline block rising from the rubble. **Judge on:** row 2 next to `H7/act3_plan_1756`. 🟢 **Recommended:** both through the one component. The Baixa takes a new pieceset from the reconstruction plate; the Carmo stays a ruin.
- 🔴 **F1 · The life curve** (the 8 keys) as the one `fire-life` token. **Judge on:** row 3 and its curve. 🟢 **Recommended:** yes, as drawn.
- 🔴 **F2 · Take b while small, cross-fading to d by u 0.33.** **Judge on:** row 3, frames 1-3, next to `hero/F1/contact.png` b and d. 🟢 **Recommended:** yes, with separate flame/smoke renders in the final.
- 🔴 **F3 · The client's range presets** (whole · only burning · only smoke · from the peak). **Judge on:** the shaded band under row 3. 🟢 **Recommended:** these 4 chips, with a free range only in the Moment row.
- 🔴 **R5 · Swap the slice's glb for Pieces 2.5D on a v2-A building.** **Judge on:** row 1. 🟢 **Recommended:** yes. The glb face is not on the printed wall, and Pieces is what he asked for.
