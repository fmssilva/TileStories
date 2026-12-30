# Wall life · lane (b) HOW TO MAKE IT (swarm, 30 Dec 2026)

Lane (b) of the wall-life swarm (`__AI_Architect.md` §6b). For each kind of wall life: make it **in our code** (kit effect, Editor, Compose), **outside and imported** (which tool, which format, how it is matched on the wall), or **fully outside** (a finished film). Then one import pipeline and the short list of what the developer does outside.
No Unity was opened and no code was changed. Facts carry their source; «judgement» marks a recommendation. The domain lead merges this into `_wall-life.md`, with lanes (a) references and (c) integration.

**Read first:** `_wall-life.md` v5 (recipes R1-R11, 5 levels, D1-D8, the 30 Dec decisions) · `study/refs_dev_30dez/` (the bar) · `TestEvidence/rounds/U-LIFE-KIT-1/recipes_sheet.jpg` (today's Unity finish) · Lab `hero/` H2-H8 + `hero/COSTS.json` · `__Services_And_Keys.md` · `_4.4` §4 (Make media) · `_4.4.1` (platforms, prices) · `research/reactions_unity_build.md` §3-5 · `_4.2_TileStories_Lab/design_review/decisions/data-homes.md` DH-16..22 · `_6.15_Foundation_Review/I_data_and_assets.md`.

---

## 0 · What already exists (checked in the repo, 30 Dec)

### 0.1 Accounts, plans, MCPs and tools the developer already has
| What | State | Source |
|---|---|---|
| **ElevenLabs Creator** (sound effects, music, voices; MCP) | working; 1,320 credits spent on H6 beds, the rest of the month free | `__Services_And_Keys` §2, `COSTS.json` |
| **Azure Speech F0** (voices with word times) | working, free | same |
| **Gemini API paid tier** (Omni 1.2 Flash video, Nano Banana Pro / 2.1 images) | on since 28 Nov, about €20 prepaid | same |
| **fal.ai credit** (Wan 2.2 VACE masked video, Kling 3.0, SAM 3, TRELLIS.2, Rodin) | credit bought 28 Nov; used by H5 | same, `COSTS.json` rows 24-27 |
| **Claude Pro/Max** (Claude Code, the agents) | held | same |
| **Blender 5.2** on this PC | installed (`C:/Program Files/Blender Foundation/Blender 5.2`); used headless by H2, H3 and H8 scripts | disk |
| **MCP servers** | `UnityMCP`, `blender` (blender-mcp), `elevenlabs` (`~/.claude.json`) | disk |
| Unity packages | URP 17.3 (Shader Graph), ParticleSystem, VideoPlayer, **glTFast 6.19**, **Addressables 5.0**, AR Foundation 6.3, Immersal. Not installed: VFX Graph, Timeline, Alembic, 2D Animation, Splines | `Packages/manifest.json` |
| Not held | Houdini, EmberGen, After Effects, Spline, Rive, Runway, Kling direct, a 360 camera, Meshy/Tripo keys, Anthropic API key | `__Services_And_Keys` (Meshy/Tripo «none set») |

**Money spent so far on media:** $3.33 + 1,320 ElevenLabs credits, cap $10 a month per provider (`COSTS.json`). The rule in force: **drafts first, the final only after the developer's pick** (`_4.4` §4.6); Lab = drafts only.

### 0.2 Assets already made (Lab `hero/`, each with a `READY.json` that says format, placement and timing)
| Id | What | Format already chosen | Reuse for |
|---|---|---|---|
| H2 | the roofline falls (quake) | **glTF `.glb`, 40 nodes, one clip «fall»**, cm units, wall plane z = 0, unlit painted faces; **stacked-alpha H.264** 720 × 1440 (colour over alpha); cover patch PNG; first/end frames | quake level 2 (collapse), the template for every «pieces fall» asset |
| H2c | the quake's cracks | crack mask RGBA 2560 × 1766 + grey **reveal map** (when each pixel cracks) | R9 Fissura (already the kit's input) |
| H3 | the palace in 4 depth layers + a walking carriage | RGBA layers + `layers.json` (`depth_cm` per layer), sprite sheet + `sprite.json`, grout overlay | R7 lift-out, crowds/agents |
| H4, H5 | the living quay (AI video drafts): Gemini Omni, Wan VACE masked, Kling | mp4 drafts, boat mask (SAM 3) | living panels, water |
| H6 | colour back + cover patch (Nano Banana) + river/market sound beds (ElevenLabs, 20 s loops) | PNG takes, mp3 | R1/R2, ambience |
| H7 | the city through time at the palace (act 3 AI, act 4 today's photos with credit) | JPGs fitted to a region box in wall units | then & now |
| H8 | today's city from the painter's eye (OSM → Blender ortho render, cobalt Freestyle lines) | RGBA PNG | then & now, «the city rises» |
| source | the wall photo registered with Commons photos | **homography per source** (`registration.json`, feature inliers) | the matching method for every imported picture |
| sfx | quake (rumble, tiles clink, dust, bell, rebuild chord), time (dawn, bells, fireworks, crickets…), ui | mp3 + `sfx.json` (prompt, seconds, source = ElevenLabs) | 🔵 effects reuse them (30 Dec) |

### 0.3 The gap the bar sets
`recipes_sheet.jpg`: every recipe now plays in Unity (45/45 look checks), but the peak frames still read as **tints and thin overlays** next to the v4 mockups, and far from `refs_dev_30dez` (ref01 light shafts and dust, ref03 a crowded living scene with smoke and fire, ref04-06 painted 1755 drama). Judgement: the kit (code) is the right **stage**, but the finish of those refs comes from **art made outside**: painted plates, fire and smoke flipbooks, baked debris, sprite crowds, AI living panels. Code alone cannot paint fire, a wave or 200 people. So the answer for almost every feature is **way 1 + way 2 together**: the kit effect plays an imported asset, with a code twin when the asset is missing (`_4.4` §4.7 ladder).

---

## 1 · The three ways and the rule

| Way | What | Finish | Phone cost | Who |
|---|---|---|---|---|
| **1 · Our code** | a kit recipe: 5 materials (Superfície, Balanço, Relevo, Luz, Fissura) + particles + `TsLight` world mode, configured by tokens | exact registration with the tiles; reacts to cues; joints kept; limited «art» | lowest (shader on a masked area) | agents (Unity rounds) |
| **2 · Made outside, imported** | an asset the kit plays: flipbook, stacked-alpha video, glTF clip, VAT, depth layers, plates, equirect, sound | film/game level texture and motion inside the kit's placement and timing | medium (texture memory, one decoder) | agents with scripts + Blender/AI on held accounts; the developer for picks, paid finals and captures |
| **3 · Fully outside** | a finished linear film or 360 tour shown as a **Media item** (screen), never registered to tiles | highest (any tool) | one video decoder, screen only | developer + agents (edit), or a studio |

**The rule (judgement, fits `_4.4.1` §1 «library first» and `_4.4` §4.1):**
1. Anything that must **sit on the tiles** and **react** (light, flow, sway, reveal, cracks, highlight, lift) is a code recipe. Its art (plate, mask, flow map) may come from outside.
2. Anything with **rich matter or many actors** (fire, smoke, debris, crowds, a wave, a living figure) is an **imported asset played by a code recipe**, never a bespoke script. Each asset kind has one player in the kit (§3).
3. Anything **linear and long** (> 10 s, a story with cuts, a full tsunami film) is a Media item (way 3), opened from the wall by «On the wall / Animate», shown on the screen.
4. Never a fourth runtime. No VFX Graph (GLES3), no Alembic (desktop only), no Gaussian splats (GLES3), no Lottie/Rive renderer for now, no Timeline (`_wall-life.md` D5, «Fora»).

**Hard facts that decide formats**
- Android = **OpenGL ES 3 only**; URP-Performant **HDR off**, so glow = drawn additive halos, no Bloom (`_wall-life.md` §U-LIFE-KIT-1).
- **Alembic for Unity builds only for Windows, macOS, Linux** → bake to VAT or glTF ([Unity Alembic docs](https://docs.unity3d.com/2022.3/Documentation/Manual/com.unity.formats.alembic.html)).
- **VP8 alpha on Android needs Transcode + Keep Alpha**; transcoding doubles the width and VP8 is often software-decoded ([Unity 6.3 codecs](https://docs.unity.com/en-us/engine/6000.3/manual/video/sources/transparency/codecs), [overview](https://docs.unity3d.com/Manual//VideoTransparency.html)) → our standard is **stacked-alpha H.264** (colour over alpha, hardware decode), as H2 already made it. One video decoder for wall life (decided).
- **OpenVAT** (Blender add-on, Unity URP Shader Graph examples, v1.1 Dec 2025, Blender 5 ready) is the VAT route; mobile claim is the author's own ([Blender extensions](https://extensions.blender.org/add-ons/openvat/), [Unity forum](https://discussions.unity.com/t/vertex-animation-textures-an-elegant-solution-for-baked-simulations-and-advanced-deforming-animation-openvat/1680369)). Tablet test first (already the plan for U-WL-QUAKE-2).
- glTFast plays glTF animation clips; a `.glb` with ≤ ~100 animated nodes (H2: 40) needs **no VAT** (judgement: one transform per node is cheap; VAT pays from hundreds of pieces or deforming meshes).

---

## 2 · Per feature

Columns: **Finish** (★ to ★★★★ vs the refs) · **Phone** (B cheap ≤ 1 ms, M 1-3 ms, A > 3 ms or a decoder; judgement until the 20 Jan tablet session) · **Effort** (S/M/L for us) · **Who** (A = agent, D = developer outside). ✅ = recommended.

### F1 · Light (lamps, windows, halos, pools, god rays, dusk) — R4, R6, R10
| Way | How | Finish | Phone | Effort | Who |
|---|---|---|---|---|---|
| 1 ✅ | `TsLight` world mode: halo, pool, sweep, rim quads, additive; **amber `#FFB347` = `--ts-mat-life-light`** (🔵 30 Dec); dusk = Superfície.tingir on the wall copy only (D2) | ★★★ | B | S (built, tune) | A |
| 2 ✅ (art) | a small **light texture pack**: 4-6 soft halo/flare/ray cards and window-glow masks, painted in Krita/Photoshop or rendered in Blender (volumetric cone, ortho, RGBA); dust motes as a particle flipbook | ★★★★ (ref01 shafts) | B | S | A (Blender script) |
| 3 | — | | | | |
**Recommended:** code + the texture pack. God rays = 2-3 tilted additive cards with a scrolling noise and dust particles inside (ref01), never a screen-space pass.

### F2 · Fire (the city burning after 1755, candles, torches) — new recipe «Fire»
| Way | How | Finish | Phone | Effort | Who |
|---|---|---|---|---|---|
| 1 | procedural flame shader (scrolling noise × gradient on cards) | ★★ (cartoon) | B | S | A |
| 2 ✅ | **fire flipbook**: Blender Mantaflow fire (free, on this PC) or **EmberGen** (paid, real-time, exports flipbooks; indie about $300 permanent, check [jangafx](https://jangafx.com/software/pricing)) → 8 × 8 atlas, 1024-2048 px, ASTC; played by ParticleSystem Texture Sheet Animation on cards in the wall plane; + flicker on `TsLight` + ember particles + smoke (F3). Painted look: post the frames through the palette lock (`_4.4.1` §1) or a light painterly filter so it matches ref04/ref05 | ★★★★ | M (overdraw: ≤ 2 layers per pixel, G4) | M | A (Blender) or D (EmberGen) |
| 2b | AI video of fire (Omni/Kling) masked on a region | ★★★ but drifts, hard to loop | A (decoder) | M | A |
| 3 | fire as part of the 1755 film (F13) | ★★★★ | screen | L | D + A |
**Recommended:** way 2 flipbook. Start with Blender (free, already scripted by agents); buy EmberGen only if Blender's flipbooks look weak on the print (one month of indie rent is enough for a library of 10-20 sims).

### F3 · Smoke, dust, clouds
| Way | How | Finish | Phone | Effort | Who |
|---|---|---|---|---|---|
| 1 | Superfície.fluir on a smoke plate (drifting sky, slow smoke) | ★★ | B | S | A |
| 2 ✅ | **smoke/dust flipbooks** (same pipeline as F2; 4-6 sims: column, billow, dust burst, settle, drift); lit by the light token (lighten towards amber on the fire side) | ★★★★ (ref03, ref06) | M | M | A / D |
**Recommended:** flipbooks for columns and bursts; flow plate for slow sky. Sound from `sfx/quake/dust_settle.mp3`.

### F4 · Water: river, sea and the tsunami — R5 + new «Wave»
| Way | How | Finish | Phone | Effort | Who |
|---|---|---|---|---|---|
| 1 ✅ (river) | R5 flow map + glints; foam particles | ★★★ | B | S (built) | A |
| 1 (wave) | a wave front plate lifted by Relevo + flow + foam particles, as a code twin | ★★ | B | M | A |
| 2 ✅ (wave) | **the wave as stacked-alpha video** (≤ 8 s, 720p): Blender FLIP/ocean sim rendered ortho in the painter's camera with the toon/cobalt look, or an AI living panel (Omni / Wan VACE with the river mask, frame 0 = the wall, H4/H5 method) | ★★★★ | A (the one decoder) | M-L | A drafts, D picks |
| 2b | Blender sim → **VAT** mesh rising off the wall in 2.5D | ★★★★ (depth) | M-A | L | A; tablet test first |
| 3 ✅ (story) | the full «1755: quake, fire, tsunami» film as a Media item (F13) | ★★★★ | screen | L | D + A |
**Recommended:** on the wall, a short wave clip over the river region + flow + foam + rumble; the long version is the film. VAT only after the quake VAT passes the tablet test.

### F5 · Quake: shake, cracks, falling tiles, collapse — R9, U-WL-QUAKE-1/2
| Way | How | Finish | Phone | Effort | Who |
|---|---|---|---|---|---|
| 1 ✅ (level 1) | Fissura (H2c reveal map) + shake of the wall copy + chips + dust + haptic + `quake_rumble.mp3` | ★★★ | B-M | built | A |
| 2 ✅ (level 2) | **glTF clips** from Blender rigid-body (H2's `roofline_fall.glb`, 40 nodes, «fall» clip; cover patch behind) for ≤ ~100 pieces; **OpenVAT** for whole façades (hundreds of pieces) | ★★★★ | M | M (one asset per collapsing building) | A (Blender MCP / headless) |
| 2b | stacked-alpha video of the collapse (H2 also has it) | ★★★ (flat, no parallax) | A | S | A |
**Recommended:** level 1 code; level 2 glTF (already the H2 format), VAT only when the piece count needs it. Every collapse ships its **cover patch** (what shows after the pieces leave).

### F6 · Crowds and figures (people fleeing, a market, boats, carriages, birds)
| Way | How | Finish | Phone | Effort | Who |
|---|---|---|---|---|---|
| 1 | particles with tiny sprites along a path (AgentTemplate) | ★★ | B | S | A |
| 2 ✅ | **sprite sheets**: figures cut from period engravings (Rijksmuseum/Commons CC0, SAM 3 cut-out, 2-4 frame wobble, H3 carriage method), or **3D figures** (Quaternius/Mixamo-free rigs, library first) rendered in Blender in the azulejo look (cobalt line, glaze palette) to 8-12 frame walk/run cycles from the painter's angle; one atlas for 30-60 agents, GPU-instanced quads on paths | ★★★★ (ref03 crowd) | M (1-2 draws) | M | A |
| 2b | VAT crowd (3D, instanced) | ★★★★ | M-A | L | A — later, not before 20 Jan |
| 2c | AI video of figures on a masked region (H5 Kling/VACE) | ★★★ hero only | A | M | A drafts, D picks |
**Recommended:** baked sprite atlases (from 3D in Blender for consistency, from engravings for authenticity); paths are `WallShape` `path` roles (`figure`, D4). Licence: Mixamo/Asset Store figures never sent to an AI generator (`_4.4.1` §1).

### F7 · Colour back and painting styles (R1, R2: vivid, real photo, oil, comic)
| Way | How | Finish | Phone | Effort | Who |
|---|---|---|---|---|---|
| 1 ✅ (reveal) | Superfície.revelar from a point, light edge, dust; joints re-laid | ★★★ | B | built | A |
| 2 ✅ (plates) | **plates** registered pixel to pixel: Nano Banana Pro colour back (H6, 6 takes), style takes (oil, comic), today's photo (licensed, credit); batch API 50 % off for bulk; later a FLUX.2 klein style LoRA on our own photos (`_4.4.1` §4.2) | ★★★★ | B (one texture) | S per plate | A drafts, D picks, historian check |
**Recommended:** exactly this pair; the finish rises only with better plates. The plate is **the** biggest lever for R1/R2 (today's Unity peak reads flat because the demo uses fallback tints/masks, `recipes_sheet`).

### F8 · Lift-out and depth (R6, R7: the piece rises, 2.5D, 3D objects)
| Way | How | Finish | Phone | Effort | Who |
|---|---|---|---|---|---|
| 1 ✅ | Relevo via `WorldDepth.Off` (B4), contact shadow, rim light | ★★★ | B | built | A |
| 2 ✅ | **depth layers** (H3: SAM 3 cut + Nano Banana 2.1 cover patch for the hole + Depth Anything locally → 2-8 RGBA layers, `layers.json` with `depth_cm`) and **glTF objects** (library first, then TRELLIS.2 on fal $0.30) with a gradient-map glaze material | ★★★★ | B-M | S-M | A |
**Recommended:** layers for painted scenes, glTF for objects that turn (boat, carriage, statue).

### F9 · Then & now overlays (pictures and video over the wall: before/after, today's Lisbon)
| Way | How | Finish | Phone | Effort | Who |
|---|---|---|---|---|---|
| 1 ✅ | the same Repaint step (R2 reveal): wipe along the grid, onion slider, the year from Time (`time.json › patches.world` shares the drawer, `_wall-life.md` U-WL-STAGE) | ★★★ | B | S | A |
| 2 ✅ | **registered pictures**: «then» = engravings/plans (ref10), «now» = today's photos from the painter's viewpoint (ref07-09 kind; own photos or CC0/CC BY), H8 massing render; matched by the **homography tool** (`hero/source/registration.json`: ≥ 4 matched points, or 3 for an affine crop) into a region box in wall units; tone-matched; credit in the record | ★★★★ | B | S per pair | A matching, D photos |
| 2b | a «then → now» short video (AI morph between the two registered frames, Omni start/end frame) | ★★★ | A | S | A drafts |
| 3 | a then & now film (F13) | ★★★★ | screen | L | D + A |
**Recommended:** registered stills + code wipe; the data already exists (`MediaThenNow {now}`, Editor 5.1 › Now, MD-110). Licence: CC BY-SA photos are **never** offered (closed app, `_4.4.1` §1) — so not Mapillary.

### F10 · 360 entry points on the wall («zoom in and step inside», then & now 360, a continuous visit)
| Way | How | Finish | Phone | Effort | Who |
|---|---|---|---|---|---|
| 1 ✅ | **Portal** recipe: an arched/round mask on the place shows the equirect with parallax by device yaw (a light «window into 1755»); tap → zoom through it into the existing 360 item page (screen, MD: «360 stays on the screen»); then & now = two equirects aligned by `north` with a wipe/crossfade; continuous visit = the node graph (`tour_graph.json`, 8-12 nodes, `links {to, yaw}`, panorama_strategy) with auto-advance | ★★★★ | B-M (one 2048 × 1024 ASTC per node) | M | A |
| 2 ✅ (content) | **today**: own capture (a 360 camera or phone photosphere, D) or the DGPC tour with written leave (P4), Commons CC0/CC BY; **then**: AI equirect reconstructions (Skybox AI by Blockade, paid plans include commercial licence, [plans](https://skybox.blockadelabs.com/plans); or Nano Banana outpaint + seam fix) labelled «Reconstruction · AI» + historian check; or a Blender scene of the period square rendered as equirect | ★★★★ | B | M | D capture, A generate/render |
| ✗ | Google Street View: storing images is governed by the Google agreement (only pano IDs may be cached) → only a live online view through the token service; not offline, not matched ([policy](https://developer.google.com/maps/documentation/streetview/policies)). Gaussian splats: GLES3, rejected | | | | |
**Recommended:** the portal recipe + own/DGPC captures + AI «then» equirects. Not before 20 Jan except one portal on the Torre if lane (c) puts it in the wow pack.

### F11 · Video overlays and living panels (any short clip on a region)
| Way | How | Finish | Phone | Effort | Who |
|---|---|---|---|---|---|
| 2 ✅ | **stacked-alpha H.264** 720p (H2 layout), frame 0 = the wall, feathered 2 cm, grout over it, ping-pong or one run; ≤ 8 s; one decoder; code twin when not ready (`_4.4` §4.1 «Living panel»). Generators: Omni 1.2 Flash default, Kling, Wan VACE when only a masked part may move (H4/H5). **Re-run a short bake-off before January**: the leaders moved (Seedance 2.5, MetaMuse on the arenas; the Sora 2 API shut on 24 Sep 2026) ([MarkTechPost Nov 2026](https://www.marktechpost.com/2026/11/13/best-ai-video-generation-models-2026/), [Arena](https://arena.ai/leaderboard/video/image-to-video)) | ★★★★ | A | S per clip | A drafts, D picks |
| 2b | true-alpha generators (Wan-Alpha, Apache-2.0; Adobe Firefly transparent video) for elements with no wall behind (a bird flock, a flag) | ★★★ | A | S | A |
| 3 | long video = Media item | | screen | | |

### F12 · Compose: celebrations, filters, stickers (visitor)
| Way | How | Finish | Phone | Effort | Who |
|---|---|---|---|---|---|
| 1 ✅ | R11 particles (≤ 4 draws, ≤ 40 particles), looks R1/R2/R10 on the postcard photo, R7 pieces with contact shadow; sound + haptic through `UiCueService`/`IHaptics` | ★★★ | B | M (U-AL-COMPOSE-0) | A |
| 2 ✅ | sprite assets: tile-confetti, gold flakes, sticker set as flipbooks (Blender or drawn), celebration sound from Lab `sfx/ui/reward.wav` / `rebuild_chord.mp3`, new ones by ElevenLabs only when missing | ★★★★ | B | S | A |
| ✗ | Lottie/Rive runtimes (extra renderer, CPU raster), face filters (front camera, later) | | | | |

### F13 · The 1755 simulation (a moment that chains the above) + reference inserts
| Segment (≈ 40 s, `moments[] {use, at_s}`) | Way | Asset |
|---|---|---|
| calm morning of 1 Nov, bells | 1 | R10 light + `sfx/time` bells |
| quake: shake, cracks, dust, falling tiles, roofline collapse | 1 + 2 | H2c, H2 glb + cover patch, dust flipbooks, `sfx/quake/*` |
| fires break out, smoke columns | 2 | fire + smoke flipbooks (F2, F3), amber flicker |
| the tsunami over the river front | 2 | wave clip (F4) + flow + foam |
| **reference insert**: a period print of the disaster shown as a framed card beside the region, with its credit and «a 1755 print, exaggerated» line | 1 (kit card) + 2 (the scan, public domain) | Commons engraving record, `evidence: record` |
| rebuilding: Pombaline square rises | 1 + 2 | R8 order mask, H7 act 3 plate |
| today | 1 + 2 | H7 act 4 photo / H8 render (then & now) |
| Way 3 twin: the same story as a 60-90 s film on the item page, cut in DaVinci Resolve (free) from the same assets + AI shots | 3 | D + A |
Judgement: the inserts keep honesty (the label system already exists, `_4.4` §4.5); they are cards, not textures on the tiles.

### F14 · Sound (cross-cutting)
Way 2 only: library first (Freesound CC0, Sonniss), then **ElevenLabs SFX v3** on the Creator plan (220 credits a 20 s loop, measured), MCP `elevenlabs` already registered. 🔵 Reuse the Lab sounds first (`sfx/quake`, `sfx/time`, `sfx/ui`, H6 beds). Unity: AudioClips (Vorbis) as media records, played only through `UiCueService`.

---

## 3 · What the kit must gain to play imported assets (one player per kind)
All are existing parts of `WallLifeLookRule.Parts` (no new mechanism, `_4.4` §4.1); each takes a media record id and the same placement, cue, gate and budget; each has a code twin and a still.
| Player (part) | Plays | Feature |
|---|---|---|
| `particles` + **flipbook** input | atlas + `{cols, rows, fps, loop}` via ParticleSystem Texture Sheet Animation, cards in the wall plane | F1 dust, F2, F3, F12 |
| `video` = **Living panel** | stacked-alpha H.264 on a region, feather, grout, ping-pong | F4 wave, F11, F9b |
| `hinged` / guest = **Baked clip** | glTF clip (glTFast) or OpenVAT mesh + textures, cm units, wall plane z = 0 | F5 level 2, F4b, F8 objects |
| `layers` = **Depth layers** | `layers.json` + RGBA layers | F8 |
| `agent` = **Sprite crowd** | atlas + `{frames, fps}` + a `path` shape, instanced | F6 |
| `repaint` (exists) | a plate record (colour, style, photo, then/now) | F7, F9 |
| `sound` (exists) | audio record | F14 |
| **portal** (new recipe on `repaint` + a 360 record) | equirect in a mask with yaw parallax → 360 item page | F10 |
Developer (Editor): the asset arrives through **Make media** (`_4.4` §4.2) on the use's row («Art» line: «Plays: … · Approved» or «Plays its code look»). Visitor (Compose): only recipes marked `visitor` (R1/R2/R10 looks, R3/R4/R5 life, R7 pieces, R11) — imported assets play inside them, no extra choice.

---

## 4 · The import pipeline (consistent with DH-16..22 and `_4.4` §4.3)
```
SourceMedia/<Wall>/places/<id>/<type>/        sources + work files (.blend, sims, masters, takes) + sources.json   — backup only, never git
   │  make: agent scripts (hero/scripts style), Blender headless / blender-mcp, fal/Gemini/ElevenLabs on held keys, EmberGen (D)
   │  review: takes side by side ON THE WALL (Lab or Unity demo), developer picks (drafts first)
   ▼  converter  tools/wall_content_build.py  (encode, atlas, ASTC hints, stacked alpha, c2pa sign, hash)
Apps/<Wall>/Content/Media/places/<id>/<role>[_nn].<ext>     app-ready binaries, LFS
Apps/<Wall>/Data/media/places/<id>/m_<id>_<n>.json          one record per file (credit, licence, make, fits, fallback)
   ▼  Unity batch: Addressables groups generated from records (<wall>-s<n>-<tier>; address = media id)
January: all installed (InstalledPackSource) · after PUB: essential local, full/showcase remote on Cloudflare R2 (DH-19..22)
```
**Record fields for wall-life assets** (the `_4.4` §4.3 shape; new keys marked +):
- `kind`: picture · video · **flipbook+** · **clip3d+** (glTF/VAT) · layers · sprite · panorama · sound; `role`: plate · living · cutout · mask · layer · fire · smoke · debris · crowd · cover · then · now · bed · oneshot.
- `format` per kind: flipbook `{cols, rows, fps, loop, px}` (≤ 2048, ASTC 6×6); video `{codec:"h264-stacked-alpha", w, h, fps, s, loop}` (≤ 8 s, 4-8 Mb/s); clip3d `{via:"gltf"|"vat", clip, frames, units:"cm", plane:"z0"}`; layers `{depth_cm[]}`; panorama `{w:2048,h:1024, north, yaw0}`.
- `fits` = **how it is matched on the wall**: `{wall, box (wall units), H (3×3 homography from ≥ 4 points, or affine from 3), mask (record id), frame0, feather_cm, grout, palette}` — the registration tool writes `H`, as `hero/source/registration.json` does.
- `timing+`: `{at_s, for_s, loop, hold_last, cue}`; the moment's `{use, at_s}` places it in a sequence.
- `make` (how, tool, model, version, prompt, takes, picked, cost, steps), `inputRights`, `credit`, `licence`, `evidence`, `fallback` (the code twin), `still`, `review`, `tier`.
**Checks** (the existing `mediaProblems` + these): a file with no record; a record with no credit/licence; a moving file with no code twin; a flipbook over 2048 px or a clip over 8 s / 720p on the wall; two videos on one wall use; a `fits.box` outside the wall; NC/ND/SA licences; a generated record with `inputRights: unknown`.
**Runtime download**: unchanged (DH-21 `AddressablesPackSource`, Wi-Fi rule, bundles ≤ ~16 MB). Video bundles stored uncompressed if Android cannot stream a `VideoClip` from a compressed bundle (spike, `I_data_and_assets.md` §4).

---

## 5 · Recommended order (judgement; the lead fits it to rounds)
1. **Before 20 Jan, no new tools bought:** plates (F7) and light pack (F1) for the wow pack; fire/smoke/dust flipbooks from Blender (F2, F3) as one new «Fire & smoke» recipe; H2 glTF collapse as quake level 2 test asset; one wave clip draft (F4); flipbook + living panel players in the kit (§3). These lift the existing recipes most for the least cost.
2. **After 20 Jan (tablet ms known):** sprite crowds (F6), portal + 360 (F10), VAT (F5 façades, F4b), the 1755 film (F13 way 3), then & now pairs per place (F9).
3. **Agents' working method:** one asset kind per agent in parallel (no shared files), each with a `READY.json` like H2-H8, drafts only, the developer's pick on a contact sheet, then the converter.

---

## 6 · What the developer must do outside (short list)
1. **Nothing to buy for the wow pack.** Held: ElevenLabs Creator, Gemini paid, fal credit, Blender 5.2, MCPs `blender` + `elevenlabs` + `UnityMCP`.
2. **Picks:** choose takes on the contact sheets (plates, wave clip, fire/smoke looks, sound beds) — drafts first, finals only after the pick (rule in force).
3. **Top-ups when asked:** Gemini prepaid (about €20 left at most) and fal credit; the $10/month/provider cap stays unless you raise it (a rich wall ≈ $85 in the `_4.4.1` §8 mix).
4. **Optional, only if Blender flipbooks look weak on the prints:** EmberGen indie (about $300 permanent or monthly rent-to-own; check the official page) — for fire, smoke, explosions.
5. **Photos and 360 captures:** today's views from the painter's viewpoint for then & now (phone is fine), and 360 nodes (a 360 camera or phone photosphere; or ask DGPC for written leave to use their tour, P4, by 15 Jan).
6. **Rights:** ask the panel's owner whether AI derivatives of the panel are allowed (D7, still open); public-domain or CC0/CC BY only for inserts.
7. **Later (after 20 Jan, optional):** Skybox AI one month (paid plan, commercial licence) for «then» 360s; Houdini Indie ($299/yr) is **not** needed (Blender + OpenVAT cover it); Adobe After Effects / Spline / Rive / Runway **not** needed (no runtime for them, or covered by held tools).
8. **Keys:** a new key goes only into `.secrets/keys.env` (`__Services_And_Keys` §4); never in a chat.

---

## Sources (web, checked 30 Dec 2026)
- [Unity Alembic, supported build platforms](https://docs.unity3d.com/2022.3/Documentation/Manual/com.unity.formats.alembic.html) · [Alembic known issues 2.3](https://docs.unity3d.com/Packages/com.unity.formats.alembic@2.3/manual/known-issues.html)
- [Unity 6.3 video transparency codecs](https://docs.unity.com/en-us/engine/6000.3/manual/video/sources/transparency/codecs) · [overview](https://docs.unity3d.com/Manual//VideoTransparency.html) · [forum: VP8 alpha opaque on Android](https://discussions.unity.com/t/issue-with-webm-vp8-video-transparency-in-unity-for-android/947065)
- [OpenVAT (Blender extensions)](https://extensions.blender.org/add-ons/openvat/) · [OpenVAT Unity forum post](https://discussions.unity.com/t/vertex-animation-textures-an-elegant-solution-for-baked-simulations-and-advanced-deforming-animation-openvat/1680369)
- [JangaFX pricing](https://jangafx.com/software/pricing) · [RFP.wiki EmberGen vs Unity](https://www.rfp.wiki/design-multimedia/media-entertainment/3d-animation-vfx-software/embergen/unity) · [Flipbook shader for EmberGen, Asset Store](https://assetstore.unity.com/packages/vfx/shaders/flipbook-shader-for-embergen-276899)
- [SideFX buy](https://www.sidefx.com/buy) · [Houdini pricing 2026 (shade.inc)](https://shade.inc/blog/sidefx-houdini-pricing-2026-fx-core-indie-license-costs)
- [Wan-Alpha](https://huggingface.co/htdong/Wan-Alpha/blob/main/README.md) · [Adobe Firefly transparent video](https://helpx.adobe.com/firefly/web/work-with-audio-and-video/work-with-video/generate-videos-with-transparent-backgrounds.html)
- [MarkTechPost, best AI video models 2026](https://www.marktechpost.com/2026/11/13/best-ai-video-generation-models-2026/) · [Arena image-to-video](https://arena.ai/leaderboard/video/image-to-video)
- [Blockade Labs Skybox plans](https://skybox.blockadelabs.com/plans)
- [Street View Static API policies](https://developer.google.com/maps/documentation/streetview/policies) · [Mapillary licences](https://help.mapillary.com/hc/en-us/articles/115001770409-CC-BY-SA-license-for-open-data)
- Earlier web facts reused (not re-checked today): `research/reactions_unity_build.md` §3, `_4.4.1` §2 and §4.
