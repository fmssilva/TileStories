# U-LIFE-KIT-1 · plan sheet (L) · no code changed yet
30 Dec, 07:20. Base 526a46b + gate 78e5d84 (`ap:wall-life-kit` in the index). `ctx.py --round U-LIFE-KIT-1 --verify` fresh; `compile.py Wall` 0 errors; the Unity MCP answers.
**Read:** L0, L1 Wall, L1 TestKit, the kit card, «Regras de todos os ecrãs» (all in `context.md`), the round file, `U-LIFE-KIT-1.review.md`, `_wall-life.md` l.1-84 and l.166-182.
**Opened:** the 41 v4 prints (as 3 contact sheets), plus `ed_kit.jpg` at full size.
**Code read:** `EffectDirector`, `WallLifePlayer`, `WallLifeLooks`, `WallLifeLookRule`, `CelebrateDemo`, `CelebrationRows`, `KitTheme`, `TsLight` (API), `WorldDepth`, `WallShape`, `WallShapeRule`, `WallFaces`, `WorldStackRule` (Surface steps), `FlatWallView`, `UiMotion`.
**Owner missing from the pack (a question, recommendation taken):**
- No `RegionMaskRule` exists (`_wall-life.md` names it): `ctx --find "region mask"` and a grep for `Triangulat|EarClip` both found none. → It is made here as a pure rule (§3, step 1.4).

## 1. Options (WHERE × HOW). Rows 1-3 were settled by the Architect on 30 Dec; rows 4-5 are new
| # | Question | a (rec., taken) | b | c |
|---|---|---|---|---|
| 1 | Where the kit lives | `Wall/Runtime/WallLife/Kit/`. Wall → Data, Services, Services.Ui point down, so it takes a `WallShape`. Media, Guide, Card, AppShell, WallTime, Find and DevTools all reach it. | `Services/Runtime/Ui/Effects/Life/`. Services.Ui cannot see Data, so shapes would have to arrive as textures. Every client would bake its own masks: a second path. | A new `WallLife` asmdef under Wall. An extra assembly for 5 materials; Wall would still be its only parent. |
| 2 | Who owns the light (B3) | `TsLight` gains a world mode: `TsLight.World(Renderer host)` → `Halo`, `Pool`, `Sweep` quads. The `LifeLight.shader` sits in `Surfaces/Light/`, so `TsLightOwnerTests` passes unchanged. | Luz lives in the Wall kit, with a written exception in the guard. | — |
| 3 | The entry (HOW) | One static `WallLife.Play(string recipe, LifeTarget target, string cue) → LifeHandle`. `LifeTarget` = `Wall(session)`, `Shape(session, placeId, key)`, `Place(session, placeId)`, `Item(RenderTexture)`, `Photo(Texture)`. | A component per recipe on a GameObject the client adds. Many entries, and look fields on components. | Through `EffectDirector.Templates` only. Item and photo have no wall, so they would need a second path. |
| 4 | **How the 5 materials are written** (new) | Hand-written URP ShaderLab/HLSL `.shader` files, like `HelperMatcap.shader`: one pass, `CBUFFER_START(UnityPerMaterial)` (SRP Batcher), `half` maths, sample count readable in the diff. Defaults are neutral (0/1), so there are no look values in assets (check 44, G5). | Shader Graph, as `_wall-life.md` l.33 says «5 Shader Graphs». The developer can open them visually. But the `.shadergraph` JSON stores look defaults, and its sample count is unreadable in review. | Mixed: Luz as a graph next to `RimSweep.shadergraph`, the rest hand-written. |
| 5 | **Gold on the wall** (new) | The life light is a material token: lamp amber `#FFB347` (the ed_kit Premium column), not the UI gold `--ts-wall-mark`. AT-217's «gold in three places» governs UI, and the wall's light is matter. | Reuse `--ts-wall-mark`, making a 5th gold exception. | — |

## 2. Tokens (one value each, the same in all 4 looks; asset-level block of `valores.md` + `Theme.default.asset`; `KitTheme` is the only reader)
- **Two reasons per row:**
  - each row carries «wall-side, one value in 4 looks, U-LIFE-KIT-1»;
  - the block's header line «O Unity não as lê» gets a clause «except `--ts-mat-life-*`, read by `KitTheme`».
- **Values are first drafts read off `ed_kit` and the e-prints.** The option sheets then show each one against 1-2 others.

| Group (Editor row) | Tokens · first value |
|---|---|
| light | `-light` `#FFB347` · `-light-peak` 0.55 (additive alpha) · `-halo-cm` 2.4 · `-pool-cm` 5 · `-sweep-s` 2.2 |
| edge | `-edge-cm` 1.5 (reveal front width) · `-edge-light` 0.7 (front glow alpha) · `-edge-grain` 0.35 (irregular front) |
| lift | `-lift-cm` 0.6 (**`WorldDepth.LifeLiftCm` reads it, the only reader**) · `-shadow` 0.35 · `-shadow-cm` 0.5 · `-rim` 0.45 |
| rhythm | `-enter-s` 1.2 · `-breath-s` 6 · `-gust-s` 4 · `-flow-s` 4 · `-lamp-step-s` 0.35 · `-settle` 0.3 (overshoot share) |
| particles | `-dust` `#FFE2B0` · `-dust-count` 24 · `-dust-cm` 0.25 · `-leaf-count` 10 · `-shard-count` 12 (≤ 40 in all) |
| strength (one per recipe) | `-colour` 1 (R1/R2) · `-dusk-dark` 0.45 · `-dusk-shade` `#2F3E6B` · `-quake-cm` 0.6 · `-crack-s` 2.5 · `-sway-cm` 1.2 · `-flow-cm` 0.35 |
| paint (R2 vivid, the draft plate) | `-ink` `#5A3A1E` · `-ground` `#E8C77A` (a luminance gradient map: blue ink → brown ink on ochre, as in `e2_vivid` / `th_cor`; the joints stay dark) |

## 3. Steps (exists / none found · owner per dimension)
- **Stage**
  - **1.1 Entry:** `Wall/Runtime/WallLife/Kit/WallLife.cs` (`Play`, `LifeTarget`, `LifeHandle`) and `LifeRecipes.cs`. The recipes are content only: id, material, kind (transition / loop), still form, gate class, and the token groups each one reads.
    - Existing: `EffectDirector`, which gets a `LifeClock`: every handle steps in `Step`. A handle with `WallBound = false` (item, photo) keeps stepping while `Suspend` is set (G2).
    - none found: «wall effect drawing», «region mask».
  - **1.2 Tokens:** `Kit/LifeTokens.cs` reads `KitTheme` into `MaterialPropertyBlock` and particle modules, again on a theme change (G6).
  - **1.3 Gate:** `Kit/LifeGate.cs` asks `UiMotion.MotionNow()` and `EffectGateRule`.
    - Calm: loops still, requested plays.
    - Reduced: `still` only, no shake, no particles, the quake in 3 frames.
    - Flashes go through `WallLifeFlashRule`.
    - Sound and haptic only through `UiCueService` / `IHaptics`; Reduced gives 1 pulse.
  - **1.4 Shapes:** `Rules/WallLife/RegionMaskRule.cs` (pure). `WallShapeRule.Outline` → an ear-clipped mesh with wall-space UVs, plus a feather ring (alpha per vertex, no blur). Shared with the Markers' «em destaque» later.
  - **1.5 Seats:**
    - Surface recipes: `WorldLayers.Seat(r, Surface, rank: Repaint/FlatAnimation/Highlight)`.
    - Lifted pieces: the `Floating pieces` row, at `WorldDepth.Off(face, LifeLiftCm)`.
    - Frames come from `WallFaces`.
    - `WorldDepthGuardTests.FrameScopes` gains `Wall/Runtime/WallLife/` and `Wall/Dev/WallLifeKitDemo.cs`.
  - **1.6 Wall copy:** the source is the Wall-photo row's texture (`FlatWallView`) through the world container. AR alignment is not verified until 20 Jan.
  - **1.7 Stage:** `Wall/Dev/WallLifeKitDemo.cs`, modelled on `CelebrateDemo` (existing). `Wall/Dev/WallLifeKit/fixture.json` holds the roles and points over the Panorama shapes (all 36 have only `outline` today):
    - `window` / `lamp` points on a Panorama palace;
    - `river` / `sky` / `tree` / `sail` zones;
    - the boat cut-out for R7;
    - Torre = `torre_de_belem`.
    - The item is a Panorama image item (U-WL-ART not present yet).
    - The uses have the `EffectUse` shape.
  - **1.8 Editor:** `Services/Editor/Design/WallLifeKitRows.cs` under `ap:wall-life-kit`. Rows (added to the part in the index, never to its tree):
    - 6 token groups, using the theme writer the surface rows use (`SurfaceRows`);
    - Motion (Full · Calm · Reduced; writes `motion.reduce` through `AppSettings`, restored on close);
    - Play (recipe × target ▶ + cost: ms CPU/GPU, draw calls, particles);
    - Option sheet ▶.
  - The «Wall life kit» row in `kit.md` comes from a regenerated catalog.
- **1b. Seed → roles (B5):**
  - `WallLifeLookRule.Knobs` gains a `Look` flag: colour, feather, strength, wipe_s, flicker, flicker_hz, size_cm, speed_cm_s, amp_cm, speed, period_s, flow_cm, palette_lock, angle_deg, dur_s, cross_s.
  - `Seed` drops those values and names roles; the mapping is `wl_colour`→R1, `wl_flow_*`→R5, `wl_lanterns`→R4, `wl_curtain`→R3, `wl_window`→R6/R7, `wl_golden`→R10.
  - `Library` lets a wall's look add a recipe, never override a look knob; `Problems` names one.
  - `EffectUse.intensity` and `WallShape.look` are not read by the kit.
  - 5.1 «New look…» and 1.2.9 Animate are listed «to clean in U-WL-EDITOR».
- **2. Luz:** `Services/Runtime/Ui/Components/Surfaces/Light/LifeLight.shader` + `TsLight.World`, as additive quads (halo with a soft radial gradient, a floor pool, a sweep). Overdraw is at most 2 layers.
  - **R6 on place and item.** The lift and the contact shadow come in slice 3.
  - **R4:** windows light one by one (`-lamp-step-s`), each with a halo and a pool.
- **3. Relevo:** `Kit/LifeRelief.shader`. A cut-out region of the wall copy rises at `WorldDepth.Off`, with a contact shadow (an offset darker band, soft gradient) and a rim light. The plate underneath is the wall copy darkened at `-shadow`.
  - R7: the boat, plus Balanço sway on the hull.
  - R6: lift + shadow.
- **4. Superfície:** `Kit/LifeSurface.shader` (reveal from a point with a noise front and an edge glow · tint · flow by a flow map · gradient map). At most 4 samples: photo, mask/noise, flow, plate.
  - R1 · R2 vivid / photo / art (photo and art take the item's own media as content) · R5 · R10 dusk (the wall copy only, down to −45 %, `-dusk-shade` in the shadows).
  - The day simulation = R10 then R4.
- **5. Particles:**
  - `Kit/LifeParticles.cs`: ParticleSystem prefabs with module defaults only; the tokens are fed at play.
  - Dust (R1/R6), leaves (R3), and tile shards cut from the wall photo itself for R11 (no bought art).
  - R11 stays within the Celebration budget (≤ 4 draw calls, ≤ 40 particles).
- **6. Fissura:** `Kit/LifeCrack.shader`. A crack mask grows along the joints (the joint grid from the wall's tile pitch, plus noise), then the wall copy shakes (`-quake-cm`), backlit dust, a sound and a haptic.
  - Calm: 3 frames. Reduced: 3 still frames and 1 pulse.
- **7. Balanço:** `Kit/LifeSway.shader` (vertex bend from the foot, gust `-gust-s`). R3 on tree and sail.
- **8. Close:** the recipes sheet, `four_looks.jpg`, `options_sheet.jpg`, `cost.txt`, `gles3.txt`, round_check.

| Dimension | Owner |
|---|---|
| design | the `--ts-mat-life-*` tokens; `TsLight` world mode; `Kit/*.shader` |
| code | `Wall/Runtime/WallLife/Kit/` |
| Editor | `ap:wall-life-kit` (`WallLifeKitRows`) |
| data | `fixture.json` (dev-only); `WallLifeLooks.Seed` (roles) |
| settings | no new key; `motion.reduce` and the `sound.*` keys through their owners |
| navigation | 1.2.7 row ▶ → stage on the running wall; closing restores the fixture, `motion.reduce` and the row/scroll |

## 4. The falsifiable look checks (acceptance row 1; `tools/life_frames.py`, used ≥ 3 times)
| Check | Threshold |
|---|---|
| (1) grout | mean luminance on the joint mask (grid from the wall's tile pitch, 3 px) changes ≤ **15 %** from frame 0 to peak |
| (2) no flat tint | luminance std-dev inside the region at peak ≥ **0.08** and ≥ **60 %** of frame 0's |
| (3) loop seam | mean abs difference last vs first ≤ **2 %** |
| (4) R6/R7 | the band offset under the piece is ≥ **8 %** darker than at frame 0 |
| (5) Reduced | the 5 frames differ by ≤ **0.5 %** |

## 5. Tests (confirming the round's names)
| Test | What it proves |
|---|---|
| `WallLifeKitEntryTests` (EM) | one entry; a `use` built the 3.3.5 / 3.1.5-by-role / item-preset way reaches it with no look field |
| `WallLifeDemoEqualsAppTests` (PM) | the same material properties, seat row/cm and particle counts |
| `WallLifeKitGateTests` (PM) | the gate (acceptance row 10) |
| `WallLifeDirectorTests` (extended) | wall lost → the item effect keeps playing |
| `WallLifeAssetDefaultsTests` (EM) | `life` materials and particle prefabs keep shader/module defaults |
| `WallLifeKitRowsTests` (EM, one real test per button) | the rows and their buttons |
| `WallLifeLookRuleTests` (extended) | the seed names roles; a wall look never overrides a look knob |

- `TsLightOwnerTests`, `WorldDepthGuardTests` and `MotionGateGuardTests` run as they are.
- OneSurfaceSweep: n/a until U-ONE-SURFACE.

## 6. Questions (recommendation taken until he answers)
1. Shader Graph vs hand-written: rec. **hand-written**, for the budget proof and no defaults in assets (§1 row 4).
2. The wall's light colour: rec. **lamp amber as a material token**, not a 5th UI-gold exception (§1 row 5).
3. R2 vivid without U-WL-ART: rec. **a gradient-map plate (draft)**, swapped for the painted plate when U-WL-ART lands (no code change: the plate is content).
4. Repeated: Playful's own values (paint + stars, spring) become a question only when a print shows the need; until then, one value.
