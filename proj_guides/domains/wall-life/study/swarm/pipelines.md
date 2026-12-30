# Wall life · lane (f) PIPELINES: cheap first, final only after the pick (swarm, 30 Dec 2026)

Extra lane of the wall-life swarm (`__AI_Architect.md` §6b), from the developer's inputs of 30 Dec (`dev_inputs_30dez.md`: «low-cost first», Meshy, game/film study images). No Unity, no code, no key read.
**Read with:** `howto.md` (which way and which format per feature: this doc does not repeat it, it adds **how to make each kind cheaply, then well**) · `web.md` / `github.md` (tools) · Lab `hero/` H2-H8 (the method already proven) · `hero/COSTS.json` (the ledger).
Prices: checked live today (sources at the end); «measured» = a real row in `COSTS.json`. Phone weights: the decided ones (`data-homes.md`: images ASTC 6×6, ≤ 2048; 360 = 2048 × 1024) plus judgement until the 20 Jan tablet session.

---

## 0 · Summary (for the domain lead)
1. **One ladder for every kind** (§1): free twin → **draft** (low res, short, few frames, cheapest model that predicts the final) → **contact sheet on the wall** → developer's pick → **final** (only the pick, at the phone's size, not bigger) → converter → phone check. Each paid call has its `COSTS.json` row first (`h4_lib.ledger_open/close`, already written).
2. **«Low res, then upscale» is right, with one correction:** for AI video and images, **upscale the picked draft; do not re-generate it at high res** — a re-generation is a different take (H4 measured: same prompt, 360p and 720p gave different boats). Upscalers are now almost free: SeedVR2 on fal = **$0.001 per megapixel** (an 8 s 720p clip ≈ $0.18; a 2048 px plate ≈ $0.004). Exception to test once: native 720p may beat an upscaled 360p on fine painted detail (🔴 P1).
3. **The phone sets the final size, not the generator.** Plates ≤ 2048 px, wall clips ≤ 720p and ≤ 8 s, flipbooks one 2048² atlas, props ≤ 8k triangles and a 1024 texture. So finals are cheap: almost nothing needs 4K except the masters we keep in `SourceMedia/` for later.
4. **Free first where it is as good:** fire, smoke, dust, collapses, light cards, sprite renders and 360 «then» scenes come from **Blender on this PC ($0)**; AI only where Blender cannot paint (plates, living panels, cover patches).
5. **Meshy** (§3): the best way for a **few hero 3D things that turn or walk** (a horse, an ox, a figure, a statue, a boat seen turning) because it gives the rig and the walk/gallop clips in one go. Not for buildings, trees on the tile, water, fire or crowds. Phone: 3-8k triangles, one 1024 texture (or none: the glaze gradient material). Cheapest: Meshy through **fal** (credit held) until > 8 models, then Meshy Pro one month (🔴 P2).
6. **Whole wow pack before 20 Jan ≈ $8-12 + ~2,500 ElevenLabs credits**, inside the $10/month/provider caps (§5). The 1755 film after 20 Jan ≈ $6-10 more.
7. **Study images** of the copyrighted games/films are in `refs_study_only/` (34 JPGs, README «study only — never shipped», `credits.json` with every source URL).

---

## 1 · The ladder (same for every kind)
| Step | What | Who | Cost |
|---|---|---|---|
| **0 · Twin** | the kit's code twin plays first (`_4.4` §4.7 ladder); the asset only lifts it | agents | $0 |
| **1 · Draft** | lowest res / shortest / fewest frames of **the same model or tool** the final will use (a different model does not predict the final) — 3-4 takes, one prompt each, seeds and prompts saved in `make` | agents, scripts in `hero/scripts` style | cents |
| **1b · Idea check (optional, video only)** | one motion idea in a $0.005-0.01/s model (PixVerse V6, Grok Imagine 1.5) when we do not yet know *what* should move; never used to pick | agents | < $0.05 |
| **2 · Contact sheet** | every take **composited on the registered wall** (H2 `h2_sheet.py`, H4/H5/H6 `contact.png` method), same crop, numbered, + the code twin as take 0 | agents | $0 |
| **3 · Pick** | the developer picks on the sheet (rule in force: drafts first, final only after the pick, `_4.4` §4.6); historian check for anything «then» | developer | — |
| **4 · Final** | only the pick: upscale / longer bake / final model, **at the phone size** (§2 column «phone») + a master for `SourceMedia/` | agents | see §2 |
| **5 · Convert** | `tools/wall_content_build.py` (planned in `howto.md` §4): ASTC hints, stacked alpha, atlas, meshopt, Vorbis, hash, record with `make {tool, model, prompt, takes, picked, cost}` | agents | $0 |
| **6 · Phone check** | the size check in the record (`mediaProblems`: > 2048 px, > 8 s, two videos on a use) + ms on the tablet session | agents + 20 Jan | $0 |

**Money rules (already in force, reused):** one ledger row **before** each paid call (`hero/COSTS.json`, cap **$10 a month per provider**, ElevenLabs cap 5,000 credits a run); Gemini **Batch API = half price** for any batch of finals that can wait (images: 1K $0.0168, 2K $0.0252); a failed or 429 call is not billed (measured rows 1-3). Keys only from `.secrets/keys.env` through `h4_lib.key()`; never printed.

---

## 2 · Per media kind
Columns: **Draft** → **Final** with tool (account held), settings, cost each · **Phone** = the target in the app.

### 2.1 Stills and plates (cover patches, style plates, «then» stills, inserts)
| | Tool (held) | Settings | Cost |
|---|---|---|---|
| Draft | **Nano Banana 2.1** (Gemini) or **Nano Banana 3** (same price) | 1K, 4 takes, the registered crop as input (Commons warp, never the Lab photo: `h4_lib`) | **$0.034** each (measured $0.038-0.046 with thinking); batch $0.017 |
| Final | the picked image → **SeedVR2 image upscale** (fal) to 2048 long side; or, if detail is missing, one **edit pass** of the pick at 2K («keep everything, add brush detail») | 2048 px app copy + 4K master | **$0.004** upscale; $0.05 (2.1 2K) / $0.134 (Pro 2K) edit pass |
| Phone | ≤ 2048 px, ASTC 6×6 ≈ **1.9 MB** (2.5 with mips); one plate per region | | |

### 2.2 Colour-back paintings (R1/R2: vivid, oil, comic, real photo)
| | Tool | Settings | Cost |
|---|---|---|---|
| Draft | **Nano Banana Pro** (`gemini-3-pro-image`, H6 made 6 takes) **or 2.1** first, at 1K | the panel crop pixel-to-pixel; prompt holds the drawing, changes colour only; 4 takes per style | $0.134 Pro / $0.034 2.1 (try 2.1 first: 4× cheaper; Pro only if 2.1 drifts the drawing) |
| Sheet | reveal mock on the wall (Superfície.revelar), takes side by side | | $0 |
| Final | the pick upscaled (SeedVR2) to the panel's 2048 copy; palette lock + joints re-laid (grout overlay, H3) | | **$0.004** |
| Phone | the same as 2.1: one 2048 ASTC per panel, ≈ 1.9-2.5 MB | | |
Historian check before final; label «Colour · AI» (`_4.4` §4.5).

### 2.3 Depth layers (R6/R7 lift-out, 2.5D)
| | Tool | Settings | Cost |
|---|---|---|---|
| Draft | **Qwen-Image-Layered** (fal, Apache-2.0, `web.md` §4.1) — replaces SAM 3 + cover patch; depth by **Depth Anything V2 Small** (local, CPU, Apache-2.0, H3 script) | 1K crop, 3 layers | **$0.05** + $0 |
| Final | same on the 2K crop, 4-8 layers; holes left → one Nano Banana 2.1 2K patch | | $0.05 + $0.05 |
| Phone | 2-8 RGBA layers, each trimmed to its box, all in **one 2048 atlas** (≈ 1.9 MB); `layers.json depth_cm` | | |

### 2.4 Cut-outs (figures, boats, pieces from the painting or from engravings)
| | Tool | Settings | Cost |
|---|---|---|---|
| Draft | **SAM 3** (fal, measured $0.005) or **BiRefNet v2** (fal, ~$0 compute) for soft edges | 1K | $0.005 |
| Final | same at source res; hole behind → cover patch (2.1) or Qwen layered | | $0.005-0.05 |
| Phone | packed into the scene's atlas; no own texture | | |

### 2.5 Living-panel loops (video on a region: water, smoke drift, flags, the quay)
| | Tool | Settings | Cost |
|---|---|---|---|
| Idea (opt.) | PixVerse V6 / Grok Imagine 1.5 (fal) | 360-480p, 4 s | $0.005-0.01/s |
| Draft | **Gemini Omni 1.2 Flash** (default, H4) — **first = last frame = the wall** (seamless loop, `web.md`); masked parts: **Wan VACE 480p** (H5); 3-4 takes; prompt H4 «c» («only what is painted moves, a little») | **360p**, 4-6 s | **$0.023/s → $0.14 a 6 s take** (measured $0.15) |
| Sheet | stacked-alpha preview on the wall (H4 `quay_living_draft_stacked.mp4` method), feather, grout over | | $0 |
| Final | the pick → **SeedVR2 video** to 720p ($0.001/MP: 6 s × 24 fps × 0.92 MP ≈ **$0.13**) — or ByteDance upscaler ($0.0072/s at 1080p); 🔴 P1 once: native 720p regen ($0.07/s → $0.42) vs upscale | 720p, ≤ 8 s, 24 fps (or 12 on twos for painted motion) | **$0.13-0.42** |
| Phone | stacked-alpha **H.264** (colour over alpha), ≤ 720p region, ≤ 8 s, **≈ 0.5-1.5 MB** (H4: 12 s ping-pong = 0.48 MB); one decoder per wall | | |

### 2.6 Fire, smoke, dust flipbooks (R9, R14, «Fire & smoke»)
| | Tool | Settings | Cost |
|---|---|---|---|
| Draft A (default) | **Blender 5.2 Mantaflow** (headless script, H2 style; or `rust-blender-mcp` batches) | domain res 48-64, 32 frames, Eevee 256 px, 4×4 test sheet; bake ~5-15 min on this PC | **$0** |
| Draft B (compare once) | **Omni 1.2 Flash 360p** «fire / smoke on pure black, locked camera, no scene» → frames → luma key → sheet (or Wan-Alpha true alpha) | 4 s | $0.09 |
| Sheet | the flipbook playing **over the wall crop** at its size, beside the study refs `g_tsushima_01`, `g_plague_tale_requiem_01`, `f_arcane_01` | | $0 |
| Final | pick → domain res 128-160, 48-64 frames, render 256 px/frame, **palette lock** (cobalt/amber) or a painterly post; motion vectors for blending (`UnityFlipbookMotionBlending`, MIT) halve the frames; **12 fps on twos** (Arcane/Spider-Verse lesson) | 8×8 of 256 px | **$0** (CPU 1-3 h) |
| Phone | **one 2048² atlas ≈ 1.9 MB ASTC**, ≤ 64 frames (32 with motion vectors), ≤ 2 layers of overdraw, ≤ 40 particles | | |
EmberGen stays «only if Blender looks weak, and wait for 2.0» (`web.md`).

### 2.7 Baked 3D clips and VAT (quake level 2: collapse, falling tiles; wave rising later)
| | Tool | Settings | Cost |
|---|---|---|---|
| Draft | **Blender** rigid body + cell fracture (H2 `h2_blender.py`); 🔵 **rust-blender-mcp trial lane** here (one asset kind, as the developer agreed): building, sim, bake and export in batches of ≤ 200 commands, timed against H2's headless script | 20-40 pieces, 48 frames, Workbench 480p turntable + on-wall end frame | **$0** |
| Final | ≤ 100 nodes → **glTF clip** (glTFast; H2 = 40 nodes, 277 KB); > 100 pieces or a deforming mesh → **OpenVAT** (position + normal textures) | 24 fps (12 for painted pieces), unlit painted faces, cover patch shipped | **$0** |
| Phone | glTF: ≤ 5k triangles a collapse, **≤ 0.5 MB** meshopt; VAT: vertices × frames ≤ 4096 × 128, RGBAHalf ≈ **≤ 4 MB**; tablet ms test first (U-WL-QUAKE-2) | | |

### 2.8 3D props (trees, horses, boats, carts, figures, statues) — see §3 for Meshy
| | Tool | Settings | Cost |
|---|---|---|---|
| Draft 0 | **library first** (Quaternius CC0, Poly Haven, Poly Pizza; `_4.4.1` §1) | | $0 |
| Draft | **TRELLIS.2** (fal, MIT, now **$0.05**) × 3-4 takes from a reference image (an engraving cut-out or a 2.1 still); or **Meshy 6-lite** mesh-only drafts (5 credits) | turntable contact sheet (Blender Workbench, 4 views) | $0.05 / ~€0.10 |
| Final | **Meshy 7.5** image-to-3D, texture 2K, **`add_low_poly`** (+10 credits), then rig + animation if it moves (§3); Blender: decimate to target, one material, glaze gradient-map or vertex colour, bake 1024 | | ~€0.75 (Pro credits) / ~$1.6-1.9 (on fal) |
| Phone | **prop 2-8k tris**, animal or figure 8-15k tris, ≤ 50 bones, **one 1024 texture** (512 if small on the wall) or none, GLB **≤ 1 MB** meshopt; one 3D lift at a time on the wall | | |

### 2.9 Sprite crowds (people fleeing, a market, carriages, birds)
| | Tool | Settings | Cost |
|---|---|---|---|
| Draft | either **engraving cut-outs** (SAM 3, 2-4 frame wobble, H3 carriage method) or **one 3D figure** (Meshy rigged + library walk/run) rendered in Blender **Freestyle cobalt line, glaze palette**, from the painter's angle | 1 figure, 4 frames, 64 px, on the wall at real size | $0.005 / ~€1 |
| Final | 6-10 variants (recolour and swap in Blender, free) × walk + run (+ idle) × 8 frames at 96-128 px | | **$0** after the source figures |
| Phone | **one 2048 atlas** (16×16 cells of 128 px) ≈ 1.9 MB; 30-60 instanced quads on `path` shapes, 1-2 draws | | |
Lesson in `refs_study_only/`: `g_ac_unity_01/02`, `g_kcd2_03` (few smart, many dumb), `g_pentiment_02` (figures in the period art).

### 2.10 360 then / now
| | Tool | Settings | Cost |
|---|---|---|---|
| Now | own capture (phone photosphere or a 360 camera, D) or DGPC with written leave | 8-12 nodes | $0 |
| Then, draft | **Blender** period scene (H8 OSM massing + the plans) rendered **Cycles panoramic equirect** at 1024 × 512; or **Nano Banana 2.1** 2:1 «equirectangular» at 1K + seam check | 2-3 takes a node | $0 / $0.034 |
| Then, final | pick → render 4096 × 2048 master (Blender) or SeedVR2 upscale ($0.008); seam fix; historian check; label «Reconstruction · AI» | | $0-0.01 |
| Phone | **2048 × 1024 ASTC ≈ 1.2 MB** with mips a node; 8-12 nodes ≈ 15 MB (`domains/time/integration_plan.md`) | | |
Skybox AI (paid plan, ~$20-60/month, licence to check) and World Labs only after 20 Jan, if the Blender «then» looks thin.

### 2.11 Sound (effects, beds, voice, music)
| | Tool | Settings | Cost |
|---|---|---|---|
| Draft 0 | **reuse the Lab sounds** (`sfx/quake`, `sfx/time`, `sfx/ui`, H6 beds) and Freesound **CC0** | | $0 |
| Draft | **ElevenLabs SFX v3** (Creator, MCP held), **short duration** (5-6 s) to judge the timbre, 3 takes | | **~11 credits/s** (measured: 220 a 20 s loop) → ~60 a take |
| Final | the picked prompt at full length, loop on (beds 20 s), + loudness match (-16 LUFS beds, -12 one-shots, judgement) | | ~220 a 20 s loop |
| Voice | **Azure Speech F0** (free) for every draft and temp track; the guide's voice lines (Ryan · Duarte) rendered after review (Architect rule) | | $0 / Creator credits |
| Music | drafts with **Eleven Music** (paid plans, ~$0.15/min on the API); 🔴 P3: its self-serve terms are reported to exclude film use → for the 1755 film use a public-domain piece in a **CC0 recording** (Musopen) unless the terms are confirmed | | |
| Phone | Vorbis, one-shots mono q0.4 (≈ 20-60 KB), beds stereo 20 s ≈ 300 KB (H6 = 321 KB), stream anything > 10 s | | |

### 2.12 The 1755 film (way 3: a Media item on the screen, 60-90 s)
| Step | Tool | Settings | Cost |
|---|---|---|---|
| Animatic | 10-14 key stills by **Nano Banana 2.1** 1K + Azure F0 temp voice + Lab sfx, cut in **DaVinci Resolve (free)** | stills held 4-6 s each | **~$0.50** |
| Pick 1 | the developer approves the animatic (story, beats from `_wall-life.md` §9) | | — |
| Shots draft | **Omni 1.2 Flash 360p**, first frame = the still, last frame = the next still (first/last frame), 2 takes a shot | 12 shots × 6 s | **~$3.40** |
| Pick 2 | shot takes on a sheet; reuse wall assets where they exist (collapse, fire flipbooks, wave clip) | | — |
| Final | picked shots → **SeedVR2 / ByteDance upscaler to 1080p master** (~$0.30 a shot / $0.04 a shot); final voice; grade in Resolve | | **~$0.50-4** |
| Phone | delivered **720p H.264 ~1.5-2 Mb/s → 60-90 s ≈ 11-22 MB**, in a remote/showcase pack (DH-19..22), never in the essential pack (🔴 P4) | | |

### 2.13 Light pack (halos, window glows, god-ray cards, dust motes)
Blender ortho renders (volumetric cone, soft discs), drafts at 128 px, finals at 256-512 px in **one 1024 atlas ≈ 0.5 MB**; **$0**. Study: `g_kcd2_01` (shaft), `g_kcd2_02` (lit windows), `g_ghost_of_yotei_01`.

---

## 3 · Meshy: when it is the wow way, and its phone budget
**What Meshy gives that nothing else we hold gives in one call:** image → textured mesh → **auto-rig (humanoid and quadruped)** → **clips from its library** (humanoids 500+; quadrupeds 127 across 11 animal types, **horse walk / run / gallop** included) → GLB/FBX for Unity. The developer already used it (the five mascots, `_3.7` §11: Meshy 7.1 web, CC BY 4.0 credit; 90-190k triangles reduced to 22-24k; its rig and walk were kept).

| Use Meshy ✅ | Use something else |
|---|---|
| a **horse / ox / mule** that walks or gallops (carriage, cart, a rider fleeing in 1755) | **buildings** → Blender massing from plans (`R1_3d_models.md` §7), never a generator |
| **a figure** that must walk in 3D (lift-out moment) or the **source figures** of the sprite crowd (rendered to sprites, §2.9) | **trees on the tile** → a painted card with Balanço sway (azulejo trees are drawn, not volumes); a Meshy tree only for a 3D lift-out moment |
| **a statue, a cannon, a boat hull seen turning** (one hero object per scene) | **crowds of many** → sprites; **water, fire, smoke** → §2.5-2.7 |
| | anything seen flat on the wall → cut-out from the painting (period-true, §2.4) |

**Phone budget for a Meshy model (target, judgement within `R1_3d_models.md` §8):**
- **Triangles:** prop 2-8k; animal/figure 8-15k (Meshy's own guide: < 10k for mobile). Get there by `add_low_poly` (Meshy 7.5) or **Remesh** (5 credits, `target_polycount`, triangle) then Blender decimate with seams kept apart (`_3.7` lesson: welding smeared the face).
- **Texture:** one **1024** base colour (512 when small on the wall); no normal/roughness maps (unlit glaze look): the kit's gradient-map glaze material reads the base colour or vertex colour.
- **Rig:** ≤ 50 bones; keep 1-3 clips (walk, run/gallop, idle) at 24 fps; GLB with meshopt **≤ 1 MB**; one 3D lift at a time per wall.
- **Models:** use **meshy-7.5** (meshy-7 generation retires **31 Dec 2026**, meshy-6 on 28 Jan 2027).

**Cost and account (🔴 P2):**
| Route | Price | Licence | Fits |
|---|---|---|---|
| **Meshy on fal** (fal credit held) | Meshy 7.5 ≈ $1.20 textured, + low poly ≈ $0.40, rig $0.80; fal lists a textured + low-poly + rig + one animation bundle at **$1.92** | output owned (fal/provider terms) | ≤ 8 models: no new account ✅ recommended now |
| **Meshy Pro, one month** | **€19** (Christmas promo €11.40/month on a yearly plan) = 1,000 credits: textured 30 + low poly 10 + rig 5 + 3 clips 9 ≈ **54 credits ≈ €1 a rigged animal**; API for agents | private, customer-owned | > 8 models, or many animal clips |
| Meshy free web (what made the mascots) | 100 credits/month | **CC BY 4.0** (credit «Meshy» in the app) | drafts only; finals need the credit line |

---

## 4 · Decisions for the developer (🔴, each with its prints)
| ID | Decide | Recommendation | Prints to look at |
|---|---|---|---|
| **P1** | Video final: **upscale the picked 360p draft** (SeedVR2, ~$0.13) or **re-generate the pick at 720p** (~$0.42, a different take) | upscale by default; test both once on the first living panel | `_4.2_TileStories_Lab/hero/H4/contact.png` (360p a/b vs the early 720p c) · `hero/H4/quay_living_draft_stacked.mp4` (360p upscaled, on the wall) |
| **P2** | Meshy route: **through fal** (no new account) vs **Meshy Pro one month** (€19) | fal now (≤ 8 models); Pro only if the horse/figure list grows past 8 | `3d/meshy/` (the mascots), `_3.7` §11 |
| **P3** | 1755 film music: Eleven Music (terms reportedly exclude film on self-serve plans) vs a **public-domain piece in a CC0 recording** | CC0 recording; Eleven Music only for drafts unless its terms are confirmed in writing | — (licence) |
| **P4** | 1755 film size: **720p ~1.5-2 Mb/s, 11-22 MB, remote pack** vs 1080p (~45-60 MB) | 720p remote; 1080p master kept in `SourceMedia/` | — (first animatic will be the print) |
| **P5** | rust-blender-mcp trial: on **baked collapses** (§2.7) | yes, one asset (the second collapsing building), timed against `h2_blender.py` | `hero/H2/roofline_fall_end_on_wall.png` |
| **P6** | Flipbook source: **Blender Mantaflow** vs **AI video on black** | both drafts once (≈ $0.09 total), pick on one sheet; Blender as the default after | to make: `hero/F1/contact.png` next to `refs_study_only/g_tsushima_01.jpg`, `g_plague_tale_requiem_01.jpg`, `f_arcane_01.jpg` |
No new account is needed for the wow pack. Another account would help only for «then» 360s after 20 Jan (Skybox AI or World Labs, one month) — ask then.

---

## 5 · Budget, wow pack before 20 Jan (estimate)
| Kind | Count | Drafts | Finals | Total |
|---|---|---|---|---|
| Colour-back / style plates | 6 | 6 × 4 × $0.034 = $0.82 (+ Pro retakes ≤ $1.6) | 6 × $0.004 | **≈ $1-2.5** (Gemini) |
| Living panels + wave clip | 4 | 4 × 4 × $0.14 = $2.24 | 4 × $0.13-0.42 | **≈ $2.8-4** (Gemini + fal) |
| Depth layers + cut-outs + patches | 4 scenes | 4 × $0.06 | 4 × $0.10 | **≈ $0.6** (fal) |
| Fire/smoke/dust, collapses, light pack | 6 + 2 + 1 | $0.09 (AI compare) | $0 | **≈ $0.1** |
| 3D props (Meshy via fal) | 3-5 | TRELLIS.2 4 × $0.05 each | $1.9 each | **≈ $6-10** (fal) |
| Sound | ~10 new | ~600 credits | ~1,500 credits | **≈ 2,100 credits** (ElevenLabs) |
Gemini ≈ $3-6 and fal ≈ $7-11 in the month: **fal may pass its $10 cap if 5 Meshy models are made** → split across two months or raise the cap for January (ask at the time).

---

## 6 · Study images (task 3)
`refs_study_only/` — 34 JPGs ≤ 1280 px, **«study only — never shipped»** README, `credits.json` (page + image URL + date each). Kingdom Come II (4), Ghost of Tsushima (4 + VFX blog), Ghost of Yōtei (1), AC Rogue 1755 «Kyrie Eleison» (4 in-game + 2 concept art), AC Rogue (2), AC Unity crowds (2), A Plague Tale: Requiem (3), Pentiment (3), Sea of Thieves (2), Ōkami HD (2), Arcane (2), Spider-Verse SIGGRAPH card (1), Quake Lisbon centre (1). Not found clean: Puss in Boots, Snap lenses. Rule in the README: never an input to a generator, never in `Apps/`/`Assets/`/the Lab/a page.

---

## Sources (checked 30 Dec 2026)
- Gemini API pricing (Omni 1.2 Flash $0.023/s 360p, $0.07/s 720p; Nano Banana 2.1/3 1K $0.0336, batch $0.0168; 3 Pro Image $0.134): [aistudio.google.com/docs/pricing](https://aistudio.google.com/docs/pricing) · measured: `hero/COSTS.json` rows 10-35
- fal pricing (SeedVR2 image $0.001/MP, TRELLIS 2 $0.05, Meshy 6 $0.8, Meshy rigging $0.8, SAM 3 $0.005, BiRefNet v2, Kling v3 $0.14/s, Wan 3.0 $0.05/s, PixVerse V6 $0.005/s, Grok Imagine 1.5 $0.01/s, Veo 3.1 Fast $0.15/s): [fal.ai/pricing](https://fal.ai/pricing) · [SeedVR2 video, $0.001/MP](https://fal.ai/models/fal-ai/seedvr/upscale/video/llms.txt) · [ByteDance video upscaler $0.0072/s 1080p](https://fal.ai/models/fal-ai/bytedance-upscaler/upscale/video) · [Meshy 7.5 on fal](https://fal.ai/models/meshy/v7.5/image-to-3d/llms.txt) · [fal: video upscalers 2026](https://fal.ai/learn/tools/video-to-video-upscalers)
- Meshy: [API pricing (credits per operation, retirements)](https://docs.meshy.ai/en/api/pricing) · [Remesh API](https://docs.meshy.ai/en/api/remesh) · [plans](https://www.meshy.ai/pricing) · [quadruped animation library](https://www.meshy.ai/animation-library/quadruped) · [rigging and animation API](https://docs.meshy.ai/api/rigging-and-animation) · [Runware: Meshy 7.5 low-poly guide](https://runware.ai/docs/models/meshy-7-5/guides/low-poly-models)
- ElevenLabs: [API pricing](https://elevenlabs.io/pricing/api) · [Eleven Music terms](https://elevenlabs.io/eleven-music-model-specific-terms) · [stork.ai: Eleven Music 2026 (film exclusion, secondary)](https://www.stork.ai/blog/elevenlabs-music-2026)
- Skybox AI: [plans](https://skybox.blockadelabs.com/plans) · [API membership](https://skybox.blockadelabs.com/api-membership)
- Study images: Steam store API (publisher screenshots), [AC wiki: 1755 Lisbon earthquake](https://assassinscreedwiki.accesstheanimus.com/wiki/1755_Lisbon_earthquake), and the article pages in `refs/refs.md` (full list in `refs_study_only/credits.json`).
- Reused (not re-checked): `howto.md`, `web.md`, `github.md`, `_4.4.1`, `R1_3d_models.md` §8, `R2_video_animation.md`, `_3.7` §11, `data-homes.md`.
