# U-LIFE-KIT-1 · wall-life · the animations kit: a demo stage in the App tab, effect by effect in Unity
Size: L
Stage: plan (revised 30 Dez after `U-LIFE-KIT-1.review.md`: B1-B5, G1-G16, stale lines)
Base: 526a46b
Paths: TileStories/Assets/Framework/Wall/Runtime/WallLife/*; TileStories/Assets/Framework/Wall/Runtime/Rules/WallLife/*; TileStories/Assets/Framework/Wall/Runtime/Rules/World/WorldDepth.cs; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Services/Editor/Design/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/* (only with WHERE option a); TileStories/Assets/Framework/Services/Runtime/Ui/Effects/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/*; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/*; TileStories/Assets/Framework/TestKit/*; proj_guides/domains/app-tab/valores.md (the asset-level block only); proj_guides/domains/app-tab/kit.md; tools/*.baseline; tools/theme_values.py + its test (lookup of `shared` for asset rows only, Architect 30 Dec); TileStories/Assets/Framework/Services/Runtime/Records/UiCueRecords.cs (one «quake» cue line, Architect 30 Dec); TileStories/Assets/Framework/Services/Runtime/Rules/Cues/UiCueRule.cs (quake id + About, Architect 30 Dec); TileStories/Assets/Framework/PoiEditor/EditorIndex.json (only rows with part ap:wall-life-kit; render_index.py --check green) + proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md (regenerated); TestEvidence/rounds/U-LIFE-KIT-1/*; tools/life_frames.py (the strip checks, moved from TestEvidence by the Architect's Close 2)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round only adds --ts-mat-life-* shared numbers)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss — U-THEME-RENAME (generated from the theme asset; the off-prefix names move kit-wide there)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs — U-THEME-RENAME (its --ts-light-* names move with the kit-wide rename; this round only adds the window material)
Model: Opus, high (new shared kit part every client copies; shaders and visual finish). Subagents it starts: the `subagents` ceiling (Opus + medium).

Goal: in the App tab, under 1.2.7 Effects and motion, the row «Wall life kit» plays every recipe of the kit except R8 for real in Unity, one at a time, on the running wall (a place, a zone, the whole wall, an item, a Compose photo), so the developer judges the real finish (light, depth, material, rhythm) before any client uses it. Each look value lives once, in a `--ts-mat-life-*` token edited in that row; the demo and every later client call the kit with content only (recipe + target + cue), never a look.
Replaces: nothing (no `WallFx*` or `ILifeTemplate` implementation exists; `ComponentGalleryEffects` stays the UI motion page).
Out: the director's templates and their registration, `wall.life` read, `InView`, LivingRoom `wall-life.json` (U-WL-STAGE); ▶ / dock md-29 (U-WL-PLAY); the item page painter G-D6 (U-WL-ITEM); moments engine and the quake as a moment (U-WL-QUAKE-1); the Compose page (U-AL-COMPOSE-0); Editor rows 3.1.5 / 3.3.5 / 5.2 / 6.3 / 3.3.2 Role and the clean-up of 5.1 «New look…» and 1.2.9 Animate (U-WL-EDITOR); R8 Construção (U-WL-MORE, D1 alternative); agents, video clip, VAT quake level 2 (U-WL-MORE, U-WL-QUAKE-2); an in-app gallery page for the kit; any device build (skill `device-session`); any client page change; any file under `Apps/`.
Look: `proj_guides/domains/wall-life/_wall-life.md` §3 (lines «## 3. O kit de efeitos» to «## 4. As 6 dimensões»), §4 rows Design/Código/Editor/Dados/Definições, §4.1, §4.2, §7 D1/D2/D6, «### 29 Dez — decisões dele»; no effect has a decided Unity print yet: this round makes them.

## Pack
- **Decisions in force** (his, 29 Dez, on the v4 page; newer than D8/D2, they win). Not to be asked again:
  - «Próximo passo: um kit de animações na tab App (página demo), elemento a elemento em Unity, para confirmar o acabamento real de cada efeito antes dos clientes; depois agentes em paralelo aplicam-no na parede final na última semana.»
  - «Estilos: os tokens são iguais em Premium e Playful por omissão; só há dois estilos onde fizer mesmo sentido.» → one value per token in all 4 looks. A second value only after his decision with prints; a print that shows such a case becomes a report question then, not before.
  - «Pacote wow: realce de alguns lugares e itens, um Compose fixe e simulações sobre lugar, zona ou parede; nada de linhas e regiões transparentes tipo paint.» → a flat tint over a region is the anti-pattern; every effect carries light, depth or material.
  - «Entardecer: pode ficar mais escuro.» (D2: the wall copy only; camera and UI untouched.)
  - «Simulação de um dia (vinda do Tempo, D4): é daqui.» → R10 + R4 in order, no moments engine.
  - No blur (BOARD 29 Dez); softness = smooth or irregular gradients.
  - §3 facts: Android = OpenGL ES 3 only → no VFX Graph, splats, compute; URP-Performant HDR off → no Bloom, no full-camera LUT; glow = drawn additive halos. URP 17.3, Shader Graph, ParticleSystem, VideoPlayer are enough. Nothing bought.
  - §3.1 the 5 levels, §3.2 recipes R1-R11 and the seed map (`wl_colour`→R1 …); D1 wow pack; D6 guard (33 ms, 1 showcase, ≤ 3 loops, flashes ≤ 3/s; all wall life ≤ 6 ms GPU on the tablet); §4.1 R6 = the look of the Markers' «em destaque» (the state stays theirs).
  - THE look rule (`__AI_worker.md` §3) and CLAUDE.md rule 8, word for word.
- **Mockups (open all, design language only):** `proj_guides/domains/wall-life/study/img/v4/` (41 files): e1_cor … e9_sismo (Premium + Playful), cmp_base/looks/vida/celebrar, d2_regra_premium, ed_kit, ed_poi, th_*; rhythm reference = `loop_cor/luzes/rio/sismo/vento.webp`. Premium prints = the language of the one default style. **R10 and the day simulation** have no e-print: their language = `d2_regra_premium` + `e4_luzes_premium` + `th_entardecer`. The bar: `wall-life/references/` (README: cinema/top-game, never flat paint).
- **Research (read in full):** `research/reactions_unity_build.md` §3-§5, `research/murals_playful.md` §2.1-2.2 + §4, `research/heritage_realestate.md` §3-§4.
- **Owners (checked on disk 30 Dez):**
  - Director: `EffectDirector` / `ILifeTemplate` (`Wall/Runtime/WallLife/EffectDirector.cs:132,143`; one per `WallSession`, waits while the wall is lost); this round gives the drawing entry the templates will wrap, it registers none. Rules: `WallLifeLookRule.Parts`, `WallLifeLooks.Seed/Library`, `WallLifeFlashRule`, `EffectGuardRule` (`Wall/Runtime/Rules/WallLife/`).
  - World: `WallShape` (`key, type, knots, role, look`), `WorldLayers.Seat(Renderer, WorldLayerId, cm, rank)` on the `WorldStackRule` steps, Floating pieces; depth = `WorldDepth.Off` (`Wall/Runtime/Rules/World/WorldDepth.cs`); frames = `WallFaces`.
  - Tokens into code: `KitTheme.Number/Colour` («the kit's own values, the same in every look», `Services/Runtime/Ui/Theme/KitTheme.cs`), the theme asset `Resources/TileStories/Themes/Theme.default.asset`.
  - Light: `TsLight` + `RimSweep`/`SectionGlass` (`Services/Runtime/Ui/Components/Surfaces/Light/`, UI elements only today; `TsLightOwnerTests` allows only that folder, the Comet and one spike to name the materials); `HelperMatcap.shader`.
  - Motion, sound, haptic: `MotionRule` / `frame.Motion` / `UiMotion.Of`; `UiCueService` + `IHaptics` (read `sound.cues`, `sound.effects_volume`, `sound.vibration`, `sound.haptic_strength`); `motion.reduce` through `AppSettings`.
  - Celebration: `Helpers.Celebrate` (1.2.7 Celebration, ≤ 4 draw calls, ≤ 40 particles) for R11.
  - Demo precedent: 1.2.7 Celebration (`Services/Editor/Design/CelebrationRows.cs` → `Wall/Dev/CelebrateDemo.cs` on the running wall) and 1.2.8's ▶ (`Wall/Dev/WorldStatesDemo.cs`, `ItemPageWorldDemo.cs`, prints on the Panorama wall). `Services/Editor/*` compiles into `TileStories.Editor`, which references Wall and DevTools.
  - Prints: `FrameStripCapture` (`Services/Dev/ComponentGallery/`, used, not edited) + `ScreenPrint` (check 46).
- **Assembly facts for the WHERE options:** Wall → Data, Services, Services.Ui (down, OK). Media, Guide, Card, AppShell, WallTime, Find, DevTools → Wall (OK). Services.Ui → Services, LookKit only: it cannot take a `WallShape`. Album has no asmdef (`Album/Runtime/Words` only).
- **Editor:** node 1.2.7 Effects and motion (`app.design-system.motion`, `EditorIndex.json:8234`) gets the part «Wall life kit». It is not in the index today; the Architect adds it in U-WL-DOCS before the go (the worker proposes rows, never edits the index's tree). Absent at the go → stop, ask. Rows = token groups (edge, light, lift, rhythm, particles, strength) + a ▶ per recipe; no keyframes, no curves.
- **Demo fixture (dev-only, never `Apps/`):** the Panorama wall (its places have shapes; LivingRoom 0/26). Torre = `torre_de_belem` (has a shape). The Paço is not on Panorama → R4 on a Panorama palace with windows, named in the fixture. Item: the Torre item of U-WL-ART if present, else a Panorama image item (no Torre media record exists today). Roles and points in `Wall/Dev/WallLifeKit/fixture.json`, laid in memory over the wall's shapes through the same `WallShape.role` field; uses in the same `EffectUse` shape (look, placement.anchor, cue), no second format. U-WL-ART art present → used; absent → masks from the Panorama shapes. Drafts only, no paid generation.

## Restrictions
- Size L: plan sheet with 2-3 options, wait for the go; the developer sees the sheet.
- **Where the kit lives** (3 WHERE × 3 HOW, skill `domain-planning` «Options»; question 1): one owner the demo and the Wall templates reach with no upward arrow. Rec.: WHERE `Wall/Runtime/WallLife/Kit/` (entry + materials); HOW one static entry `WallLife.Play(recipeId, LifeTarget, cue) → handle`, `LifeTarget` = wall · shape key · place · item texture · photo texture.
- **One drawing entry for everyone:** the demo calls exactly what U-WL-STAGE templates, Markers (R6), Média, Guia, Tempo, Histórias and Compose will call; no second path (check 7).
- **Kit API = content only:** recipe id, target, cue. `EffectUse.intensity` is not read by the kit (question 2). Strength is one token value per recipe that needs it, never calm · normal · forte per use; Calm/Reduced come from the gate.
- **Tokens (B1, B2):** names `--ts-mat-life-*` (material level, AT-272; passes `token_lint` LEVELS with no tool change). `valores.md` is generated from `design_review/kit_types.html` CFG_D: the `life` rows go in its asset-level block («Células só do tema»: level `asset`, each with its reason «wall-side, one value in 4 looks, U-LIFE-KIT-1»), the values in the theme asset; `theme_values.py` keeps them equal. Check 23 «look-blind» does not apply (one value by decision). The worker never edits a lint to get green.
- **One reader of the tokens (G6):** `KitTheme` is the only place a `life` number enters a material or a particle system (property block / module values, refreshed on theme change). Assets keep shader defaults (check 44, G5).
- **Light (B3):** no second light owner. Option a (rec.): `TsLight` gains a world mode (halo, pool, sweep on a `Renderer`) and the kit calls it. Option b: Luz lives in the Wall kit and the guard's allowed list gets a written exception with its decision. Never just a path added to the list.
- **Depth (B4):** R6's lift and R7's 2.5D = `WorldDepth.Off(face, cm)`. The cm number lives once, in `--ts-mat-life-lift-cm`; `WorldDepth` is its only reader; no second `LiftCm`. Frames from `WallFaces`, never the spawn root's axes; `WorldDepthGuardTests.FrameScopes` gains `Wall/Runtime/WallLife/` and `Wall/Dev/WallLifeKitDemo.cs`.
- **Seed = roles (B5):** slice 1b sorts every `WallLifeLooks.Seed` knob into content/behaviour (part, sprite, count, subject, field, cue, every_s, forms) or look (colour, feather, strength, wipe/flicker timing, size, speed, ease); look knobs become tokens, the seed keeps role names. `Library` stops letting a wall's `wall-life.json › looks` override a look knob (question 2). `WallShape.look` is the Markers' region look (U-REGION-1); the kit never reads it.
- **Clock (G2):** nothing per frame outside the director's clock. Item and photo targets run on the same clock with a target-scoped «not wall-bound» flag, so they keep playing when the wall is lost.
- **Gate (G13):** Full = all; Calm = loops still, a requested effect plays; Reduced = `still` only, no shake, no particles, the quake as 3 still frames; flashes ≤ 3/s. The stage's Full/Calm/Reduced switch writes `motion.reduce` through `AppSettings` (restored on close), never a demo bool. Sound and haptic only through `UiCueService`/`IHaptics`.
- **Wall copy (R9 shake, R10 dusk):** source = the wall panel picture through the world container (the flat wall's photo on LivingRoom/Panorama). AR alignment of the copy on real tiles: not verified until 20 Jan.
- **Shader budget (G4), per material:** ≤ 4 texture samples, half precision, no `clip`/discard on large quads, SRP Batcher compatible, ≤ 2 overlapping additive layers per pixel (overdraw print). Proof: `ShaderUtil.GetShaderMessages(shader, ShaderCompilerPlatform.GLES3x)` per graph; no build-target switch during a run.
- No package added (`Packages/manifest.json` unchanged): no Timeline, VFX Graph, DOTween, post volume, Bloom, blur.
- Element by element: a slice ends with its sheet in `TestEvidence/rounds/U-LIFE-KIT-1/` and one progress line; the next slice does not wait for his verdict (the default stays until he decides); a sheet that fails self-review is not sent.

## Order of slices (each = one material + its recipes + its token rows + its sheet)
Order follows D1 (the wow pack starts with highlights), not the research's cheapest-first (sway → lamps → reveal → flow → quake); Balanço goes last because R3 is not in the pack.
1. **Stage:** `Wall/Dev/WallLifeKitDemo.cs` on the running wall (Play), opened by the 1.2.7 › Wall life kit ▶ like `CelebrateDemo`; the fixture; the Full/Calm/Reduced switch; a cost readout (ms, draw calls, particles) per recipe; the `--ts-mat-life-*` tokens through `KitTheme`; the Editor row shell; the kit entry.
1b. **Seed → roles** (B5) and the `Library` rule.
2. **Luz** → R6 Destaque (place + item), R4 Luzes acendem (`window`/`lamp` points).
3. **Relevo** → R7 Sai da parede (boat), R6's lift and contact shadow (through `WorldDepth`).
4. **Superfície** (reveal · tint · flow) → R1, R2 (vivid · real photo · art style) on place and item, R5, R10 Entardecer (darker allowed, wall copy only) + the day simulation as R10 + R4 in order.
5. **Particles** (ParticleSystem, Celebration budget) → dust and leaves for R1/R3/R6, R11 on the Compose photo.
6. **Fissura** → R9 Sismo level 1 on zone and wall (shake of the wall copy, cracks along the joints, backlit dust, sound + haptic through the cues), Calm/Reduced forms.
7. **Balanço** → R3 Vento (tree, sail).
8. **Close:** all recipes on one sheet (Premium print language | Unity), the cost table, round_check.

## Acceptance
Test names are proposals; the plan sheet confirms them.
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | R1-R7, R9-R11 on each target §3.2 lists, as a 5-frame strip + a `.webp` clip beside its v4 print; per recipe the falsifiable checks: (1) grout luminance changes ≤ the plan's x % from frame 0 to peak; (2) luminance spread inside the region at peak > y (no flat tint); (3) loop seam: last ≈ first; (4) R6/R7 a darker band offset under the piece; (5) Reduced: 5 frames identical | run: python tools/life_frames.py --all TestEvidence/rounds/U-LIFE-KIT-1/strips TestEvidence/rounds/U-LIFE-KIT-1/strips_reduced | every check ok (checks.txt; a check that cannot hold by design is n/a with its reason); the sheet TestEvidence/rounds/U-LIFE-KIT-1/recipes_sheet.jpg self-reviewed | open: exit 1: checks: 2 uses failed |
| 2 | design | one style: Premium/Playful × light/dark show the same effect values | img: TestEvidence/rounds/U-LIFE-KIT-1/four_looks.jpg | identical in 4 looks | done |
| 3 | design | option sheets only choose a token's default (edge, light, lift, rhythm, particles, strength); none reachable from a client | img: TestEvidence/rounds/U-LIFE-KIT-1/options_sheet.jpg | default + 1-2 options, labelled | done |
| 4 | code | every look value of the kit once, in a `--ts-mat-life-*` token; no look literal in kit, demo or Wall code | run: python tools/token_lint.py | green (kit_lint and theme_values run as round_check's fast checks) | done |
| 5 | code | the demo calls the entry later clients call, content only; demo and a plain `WallSession` use with the same recipe/target/cue give the same material properties, seat row/cm and particle counts. OneSurfaceSweep: n/a until U-ONE-SURFACE (BOARD l.148) | test: WallLifeKitEntryTests, WallLifeDemoEqualsAppTests | pass | done |
| 6 | code | the 5 materials compile for GLES3 within the shader budget; no package, Bloom, blur, post volume or full-camera LUT | file: TestEvidence/rounds/U-LIFE-KIT-1/gles3.txt | 0 errors, budget met per material; manifest diff empty | blocked: a GLES3 variant compile needs the Android build target (device session 20 Jan); the Editor compiles only its own platform (gles3.txt) |
| 7 | code | cost per recipe in the Editor (ms GPU/CPU, draw calls, particles, overdraw layers) vs D6 (≤ 6 ms GPU) and the Celebration budget for R11 | file: TestEvidence/rounds/U-LIFE-KIT-1/cost.txt | within budget or named | done |
| 8 | code | tablet ms per recipe with AR tracking on | n/a: blocked until the 20 Jan device session; the measuring scene is left ready | — | done |
| 9 | code | one owner of light and depth: no light material named outside its owner; every normal offset through `WorldDepth`, frames from `WallFaces` | test: TsLightOwnerTests, WorldDepthGuardTests | pass | done |
| 10 | code | the gate: Calm = loops still, requested plays; Reduced = still only, no shake, no particles, quake = 3 frames; flashes ≤ 3/s; wall lost with the item open → the item effect keeps playing; sound off → no audio source plays on R9/R11 | test: MotionGateGuardTests, WallLifeDirectorTests, WallLifeKitGateTests | pass | done |
| 11 | code/data | `life` materials and particle prefabs keep shader/module defaults in their assets; tokens feed them at play | test: WallLifeAssetDefaultsTests | pass | done |
| 12 | editor | 1.2.7 › Wall life kit rows edit the token defaults with a ▶ per recipe; a token change shows on the demo and a second wall copy together; a `use` built the way 3.3.5, 3.1.5-by-role and an item preset build it reaches the same entry with no look field | test: WallLifeKitRowsTests, WallLifeKitEntryTests | pass (skill `editor-rows`, one real test per button) | done |
| 13 | data | `WallLifeLooks.Seed` names roles and parts, never values; a wall's looks add content-only recipes; tokens in the asset-level block = the theme asset; fixture and drafts dev-only | test: WallLifeLookRuleTests | green (theme_values and kit_catalog --check run as round_check's fast checks) | done |
| 14 | settings | no new key; `motion.reduce` written and read through `AppSettings` and the gate only; sound/haptic keys only through the cue service | run: python tools/settings_lint.py | green | done |
| 15 | navigation | the 1.2.7 row's ▶ opens the stage on the running wall; closing returns to the same row and scroll, the wall as it was (fixture and `motion.reduce` restored) | test: WallLifeKitRowsTests | pass | done |
| 16 | proof | round_check green | run: python tools/round_check.py U-LIFE-KIT-1 --compile | green | open: round_check cannot prove itself |

## How the clients will call it (the plan proves each line has one entry and no look argument)
- **Wall / zone / place (U-WL-STAGE):** each `ILifeTemplate` is a thin caller of the entry for its part, seated by `WorldLayers.Seat` on its `WorldStackRule` step; a use = recipe × `placement.anchor` (a `WallShape`) × cue.
- **Markers (U-REGION-1):** «em destaque» calls R6 on the place's shape; one region mask rule shared with the Markers.
- **Item (U-WL-ITEM, Média):** the same entry on the item's RenderTexture; `animation.preset` = recipe id; thumbnails = `still`.
- **Card › Animate › Wall ▶ (U-WL-PLAY, MD-255/267):** → `WallLifePlayer.Fire` → the same entry.
- **Guia:** `show w:<place>/anim/<id>` → `WallLifePlayer.Fire` → the same entry.
- **Tempo:** a `TimePatch` repaint = the same Repaint step and drawer (§4.1); the day simulation (R10 + R4) and Tempo's patches share that step.
- **Histórias:** `onWallWord` beats → `Fire` → the same entry.
- **Compose (U-AL-COMPOSE-0):** recipes marked `visitor` (R1/R2/R10), R3/R4/R5 by role, R7 pieces, R11 on the postcard photo through the same entry.

## Questions for the plan sheet (recommendation taken until he answers)
1. **Where the kit lives and who owns its light:** rec. `Wall/Runtime/WallLife/Kit/` + `TsLight` world mode (option a), against b (Luz in the Wall kit, guard exception written) and a third WHERE of the sheet.
2. **Look values in data:** rec. the kit never reads `EffectUse.intensity` (dropped in U-WL-EDITOR); a wall's `looks` may add content-only recipes, never override a look knob; 5.1 «New look…» copies content only (cleaned in U-WL-EDITOR). Closes the gap between MD-328 and the 29 Dez look rule; MD-328 stays closed.
3. **Haptic in Reduced:** rec. R9's rumble stays (it is not motion), at most 1 pulse.

## Architect, 30 Dec: open questions settled by recommendation
1. Kit lives in `Wall/.../Kit/`; light only through `TsLight`.
2. `EffectUse.intensity` dropped; look values only in tokens.
3. Quake haptic in Reduced motion: 1 pulse.
Plan accepted; builds after U-KIT-LAYERS-2.

## Close 2 (30 Dec) — fresh review: cannot close. Fix all blockers, then re-shoot and re-run only the affected tests
Review findings (worst first; file:line in the reviewer's report, copied here):
1. Broken looks: R2 photo/art (ragged muddy fragments in a 3-tile strip instead of the place as photo/painting); R5 joints bend into waves + square pixel blocks (flow applied to joints, LifeSurface.shader:111; flow-cm 2 vs plan 0.35; the grout check measures luminance only → add a joint-geometry check); R9 grid of grey rectangles (LifeCrack.shader:65 chips), cracks don't follow joints, no dust/shards vs e9_sismo_premium; R7 crude polygon halo, dithered edges, black corner ticks.
2. Regions become rectangles: WallLife.cs:222-226 Clip and :165-170 Inside replace the outline by its bounding box across pieces; R6 lifts a box frame instead of the tower silhouette (e6_destaque_premium) — the shape must be the region's own outline (RegionMaskRule).
3. Frames: WallLife.cs:23 parents to MarkerSpawnRoot, LifePieces.cs:36-38, 81-85, 168 write face-frame coords as local positions, ReliefPiece (LifePieces.cs:94) keeps root rotation → wrong on a turned face (WallFaces.cs:39-43). Draw in the face's frame; add a test on a turned face.
4. Look values outside tokens: LifeSurface.shader:111-125, LifeCrack.shader:58-68, LifeRelief.shader:64-67, LifeLight.shader:52-64, LifeCommon.hlsl:52-60, LifePieces.cs:183,214,285,357-360, WallLife.cs:73,141-143 → each to a --ts-mat-life-* token (or a named physical constant with a reason).
5. Proofs: cost.txt with ms (CPU at least) and overdraw per recipe; R4/day halos overlap (halo-cm 4 → quads 8 cm, windows ~2 cm apart) vs «≤ 2 additive layers» — fix the effect or the claim; GLES3 compile: state honestly as unverified until the Android target (row 7 stays open, named).
6. Options sheet must show visible differences per option (particles 12/24/40, lift, rhythm) at sheet size.
7. Editor: a Stop/Close row for the stage; closing restores the fixture, motion.reduce override, row and scroll — with a test.
8. Later (do if cheap): WallLifeKitDemo.cs:194 Inside duplicates WallShapeRule.Inside (WallShapeRule.cs:312); LifeRecipeRule.cs:109 Length unused; TileCm only from the dev fixture; Play's cue argument unused.
Also: rewrite your own acceptance proof cells so round_check can run them (rows 1, 4, 12, 13); add `Base: 526a46b`. Move life_frames.py to tools/. Never switch off a tool's safety check (CLAUDE.md #6).

## Close 2 result (30 Dez, Architect)
- Closed as the framework proof: the kit, the Editor rows (1.2.7), tokens `--ts-mat-life-*`, the print-walk test, EM 57/57, PM 9/9. Prints looked at: every recipe plays on the wall; the finish is still far from the developer's refs (R1 colour faint, R9 cracks thin, R10 dusk mauve, R2 photo/art plate placement, R7 rim crude, R4 round glows).
- Accepted: check 5 counts cuts; check 1 is relative to tile faces.
- Carried: row 1 (R2 photo/art) and the whole finish → U-WL-LOOK (v8, one owner of `Kit/`, tuned against the beauty frames + art made outside); row 6 GLES3 compile → U-AR-PKG tablet probe; row 16 (round_check self-proof) → U-TOOLS-HEALTH; EffectKinds.cs and WallLifeDocument.cs came in with U-WL-DOCS 78e5d84 (already committed).
