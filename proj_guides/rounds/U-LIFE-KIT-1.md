# U-LIFE-KIT-1 · wall-life · the animations kit: a demo page in the App tab, effect by effect in Unity
Size: L
Stage: plan
Base: set at the go (after U-KIT-LAYERS closes; today bdf697afe)
Paths: TileStories/Assets/Framework/Wall/Runtime/WallLife/*; TileStories/Assets/Framework/Wall/Runtime/Rules/WallLife/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/*; TileStories/Assets/Framework/Services/Runtime/Ui/Effects/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/TestKit/*; proj_guides/domains/app-tab/valores.md; proj_guides/domains/app-tab/kit.md; tools/*.baseline; TestEvidence/rounds/U-LIFE-KIT-1/*
Model: Opus, high (new shared kit part that every client copies; shaders and visual finish; 3D/visual design rung)

Goal: in the App tab, under 1.2.7 Effects and motion, a demo page «Wall life kit» shows every effect of the wall life kit built for real in Unity, one effect at a time, on the test wall, a place, a zone, the whole wall, an item (Torre) and a Compose photo, so the developer judges the real finish of each effect (light, depth, material, rhythm) before any client uses it. Each look value lives once, in a `--ts-life-*` token edited in the App tab Editor row; the demo and every later client call the kit with content only (recipe + target + cue), never a look.
Replaces: nothing (no `WallFx*` or `ILifeTemplate` implementation exists; `ComponentGalleryEffects` stays the UI motion page).
Out: the director's templates and their registration, `wall.life` read, `InView`, LivingRoom `wall-life.json` (U-WL-STAGE); ▶ / dock md-29 (U-WL-PLAY); the item page painter G-D6 (U-WL-ITEM); moments engine and the quake as a moment (U-WL-QUAKE-1); the Compose page (U-AL-COMPOSE-0, Álbum); Editor rows 3.1.5 / 3.3.5 / 5.2 / 6.3 / 3.3.2 Role (U-WL-EDITOR); agents, video clip, R8 construction, VAT quake level 2 (U-WL-MORE, U-WL-QUAKE-2); any device build (only the evening before a device session, skill `device-session`); any client page change.
Look: `proj_guides/domains/wall-life/_wall-life.md` §3 (lines «## 3. O kit de efeitos» to «## 4. As 6 dimensões»), §4 rows Design/Código/Editor/Dados/Definições, §4.1, §4.2 item 6, §7 D1/D2/D6/D8, «### 29 Dez — decisões dele»; state of that doc: maqueta (v4 validated by his comments; no effect has a decided Unity print yet: this round makes them).

## Pack
- **Decisions in force** (his, 29 Dez, comments on the v4 page; newer than D8/D2 and they win):
  - «Próximo passo: um kit de animações na tab App (página demo), elemento a elemento em Unity, para confirmar o acabamento real de cada efeito antes dos clientes; depois agentes em paralelo aplicam-no na parede final na última semana.»
  - «Estilos: os tokens são iguais em Premium e Playful por omissão; só há dois estilos onde fizer mesmo sentido.» → one value per token for both styles and both modes; a second style value only after his decision with prints (D8 «o estilo muda só tokens» is replaced on the default, kept as the only allowed shape of a difference).
  - «Pacote wow: realce de alguns lugares e itens, um Compose fixe e simulações sobre lugar, zona ou parede; nada de linhas e regiões transparentes tipo paint.» → a flat tint over a region is the anti-pattern (§3); every effect carries light, depth or material.
  - «Entardecer: pode ficar mais escuro.» (D2: the wall copy only; camera and UI untouched.)
  - «Simulação de um dia (vinda do Tempo, D4): é daqui.»
  - No blur (BOARD, 29 Dez: blur costs too much in Unity); where softness helps, smooth or irregular gradients.
  - §3 facts: Android = OpenGL ES 3 only → no VFX Graph, no Gaussian splats, no compute; URP-Performant HDR off → no screen Bloom, no full-camera LUT; glow = drawn additive halos. Installed and enough: URP 17.3, Shader Graph, ParticleSystem, VideoPlayer. Nothing bought.
  - §3.1 the 5 levels (L1 tokens · L2 5 materials Superfície/Balanço/Relevo/Luz/Fissura · L3 surfaces wall/zone/place/item/Compose · L4 the 11 parts of `WallLifeLookRule.Parts` · L5 recipes); §3.2 recipes R1-R11 with the seed map (`wl_colour`→R1 …).
  - D1 (rec. taken): the wow pack = R6 highlight (Torre + 2 places), R1, R5, R4 (Paço), R7 (boat), item Torre with R2 real image, R9 quake level 1, Compose v0.
  - D6 (rec. taken): the director's guard stays (33 ms, 1 showcase, ≤ 3 loops, flashes ≤ 3/s); target all wall life ≤ 6 ms GPU on the tablet.
  - §4.1: R6 is the look of the Markers' «em destaque» state (`_markers.md` D7 «Spotlight» = R6); the state stays the Markers'.
  - THE look rule (`__AI_worker.md` §3) and CLAUDE.md rule 8, word for word in force.
- **Mockups (open all, design language only, never pixel targets):** v4 page prints `walllife_kit/img/` — e1_cor, e2_art/photo/vivid, e3_vento, e4_luzes, e5_rio, e6_destaque, e7_sai, e8_construcao, e9_sismo (premium + playful), cmp_base/looks/vida/celebrar, d2_regra, ed_kit, ed_poi. **Today they sit only in the Architect's scratchpad: the Architect copies them to `proj_guides/domains/wall-life/study/img/v4/` before the go** (missing at plan time → stop, ask). The bar: `proj_guides/domains/wall-life/references/` (20 images, README: cinema/top-game quality, never flat paint on regions). Premium prints = the language for the one default style.
- **Research to use (read in full):** `research/reactions_unity_build.md` §3-§5 (technique per part, budgets, first-spike order sway → lamps → reveal → flow → quake), `research/murals_playful.md` §2.1-2.2 + §4 (contact shadow, feathered cut-outs, loops that never snap), `research/heritage_realestate.md` §3-§4 (colour wake-up from the tap, piece-by-piece, light that agrees with the room, one highlight at a time).
- **Owners:** `EffectDirector` / `ILifeTemplate` (`Wall/Runtime/WallLife/EffectDirector.cs:132,143`; this round gives the drawing entry the templates will wrap, it does not register them); `WallLifeLookRule.Parts`, `WallLifeLooks.Seed`, `WallLifeFlashRule`, `EffectGuardRule` (`Wall/Runtime/Rules/WallLife/`); `WallShape` (`Wall/Runtime/Data/WallShape.cs`); world container `WorldLayers.Seat` + `WorldStackRule` steps (TimeOfDay · Repaint · Patch · FlatAnimation · Highlight) and Floating pieces; motion gate `MotionRule` / `frame.Motion` / `UiMotion.Of`; theme pipeline `valores.md` → `theme_values.py`; App tab demo pages `Services/Dev/ComponentGallery/` (+ `DemoPathRouter`, the skeleton's `PathPage`); existing kit shaders beside `Services/Runtime/Ui/Components/Surfaces/Light/` (RimSweep, SectionGlass) and `HelperMatcap.shader` (reuse before a new graph); Celebration of the kit (`Helpers.Celebrate`, 1.2.7 Celebration, ≤ 4 draw calls, ≤ 40 particles) for R11.
- **Editor:** node 1.2.7 Effects and motion (`app.design-system.motion`, `EditorIndex.json:8235`) gets the part «Wall life kit»; the Architect adds it to `EditorIndex.json` in U-WL-DOCS before the go (the worker proposes rows, never edits the index's tree). Rows = token groups (edge, light, lift, rhythm, particles, strength) with a ▶ per recipe; no keyframes, no curves (§4 Editor).
- **Restrictions:**
  - Size L: plan sheet with 2-3 options and wait for the go; the developer sees the sheet.
  - The plan names **where the kit lives** (3 WHERE × 3 HOW, skill `domain-planning` «Options»): one owner the App tab demo AND the Wall templates reach with no upward arrow; §3.1 says «Wall/Runtime/WallLife/Shaders/ beside the kit's» — the plan settles it.
  - One drawing entry for everyone: the demo calls exactly what U-WL-STAGE templates, Markers (R6), Média (item RT), Guia and Compose will call; no second path for the demo (demo = app, check 7 of U-KIT-LAYERS).
  - Kit API carries content only: recipe id, target (wall · `WallShape` key · place · item texture · photo), cue. `EffectUse.intensity` is a per-use look value → kept out of the kit API until he decides (question in the plan sheet, rec.: drop it; strength is the `life-strength` token).
  - Demo art = drafts only (skill `lab-round` «drafts-only media»): U-WL-ART files if present, else masks made from the test wall's existing shapes; dev-only folder, never in `Apps/`; no paid generation.
  - Every look value once, in its token; `--ts-life-*` are wall-side tokens with one value in all 4 looks (declared so, so check 23 «look-blind» does not apply to them; written in `valores.md`).
  - No package added (`Packages/manifest.json` unchanged): no Timeline, VFX Graph, DOTween, post-processing volume, Bloom, blur.
  - Reduce Motion through the one gate: Full = all; Calm = loops still, a requested effect plays; Reduced = `still` only, no shake, no particles, the quake as 3 still frames. Flashes ≤ 3/s.
  - Nothing per frame outside the director's clock (the demo drives the same clock).
  - Element by element: a slice ends with its sheet in `TestEvidence/rounds/U-LIFE-KIT-1/` and one progress line; the next slice does not wait for his verdict (the default stays until he decides), but a sheet that fails self-review is not sent.

## Order of slices (each = one material + the recipes it carries + its token rows + its sheet)
1. **Stage:** the «Wall life kit» demo page (1.2.7) on the test wall with a place, a zone, the whole wall, an item (Torre) and a Compose photo as targets; the Full/Calm/Reduced switch; a cost readout (ms, draw calls, particles) per recipe; the `--ts-life-*` tokens and the Editor row shell.
2. **Luz** → R6 Destaque (place + item), R4 Luzes acendem (`window`/`lamp` points). First, because the wow pack starts with highlights.
3. **Relevo** → R7 Sai da parede (boat), R6's 0.6 cm lift and contact shadow.
4. **Superfície** (reveal · tint · flow) → R1 A cor volta, R2 (vivid · real photo · art style) on place and item, R5 Rio e céu, R10 Entardecer (darker allowed, wall copy only) + the day simulation as R10 + R4 in order (no moments engine).
5. **Particles** (ParticleSystem, kit Celebration budget) → dust and leaves for R1/R3/R6, R11 Celebrar on the Compose photo.
6. **Fissura** → R9 Sismo level 1 on zone and wall (shake of the wall copy, cracks along the joints, dust with backlight, sound + haptic through the kit cues), with Calm/Reduced forms.
7. **Balanço** → R3 Vento (tree, sail).
8. **Close:** all recipes on one sheet (Premium print language | Unity), the cost table, round_check.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | each recipe R1-R7, R9-R11 on the demo page, on each target it lists in §3.2, as a 5-frame strip + a short clip, beside its v4 mockup print; light, depth or material visible in every one; no flat transparent tint over a region; joints and glaze never painted over | img: TestEvidence/rounds/U-LIFE-KIT-1/recipes_sheet.jpg | one sheet per slice + the close sheet; self-reviewed | open |
| 2 | design | one style: Premium and Playful, light and dark show the same effect values; any second value only with his decision ID | img: TestEvidence/rounds/U-LIFE-KIT-1/four_looks.jpg | identical effect in 4 looks | open |
| 3 | design | option sheets on the demo page only choose a token's default (edge, light, lift, rhythm, particles, strength); none reachable from a client | img: TestEvidence/rounds/U-LIFE-KIT-1/options_sheet.jpg | default + 1-2 options per sheet, labelled | open |
| 4 | code | every look value of the kit exists once, in a `--ts-life-*` token; no look literal in the kit, demo or Wall code | run: python tools/kit_lint.py; python tools/token_lint.py; python tools/theme_values.py | green | open |
| 5 | code | the demo calls the same entry later clients will call, with content only (recipe, target, cue); no look argument anywhere | test: DemoEqualsAppSceneTests (+ the kit's own entry test named in the plan) | pass | open |
| 6 | code | the 5 materials compile for the Android target (OpenGL ES 3, no compute, no SSBO); no package added; no Bloom, blur, post volume or full-camera LUT | file: TestEvidence/rounds/U-LIFE-KIT-1/gles3.txt | 0 errors; manifest diff empty | open |
| 7 | code | cost per recipe in the Editor (ms GPU/CPU, draw calls, particles, overdraw layers) vs D6 (all wall life ≤ 6 ms GPU target) and the Celebration budget for R11 | file: TestEvidence/rounds/U-LIFE-KIT-1/cost.txt | every recipe within budget or named | open |
| 8 | code | tablet ms of each recipe with AR tracking on | n/a: blocked until the 20 Jan device session (`device-session`); the round leaves the measuring scene ready | — | open |
| 9 | code | Reduce Motion through the one gate: Calm = loops still, requested plays; Reduced = still only, no shake, no particles, quake = 3 frames; flashes ≤ 3/s | test: MotionGateGuardTests, WallLifeDirectorTests (+ the kit's gate test named in the plan) | pass | open |
| 10 | editor | 1.2.7 › Wall life kit rows edit the token defaults with a ▶ per recipe; a change shows on the demo and on any later client together | test: named in the plan (skill `editor-rows`, one real test per popup button) | pass | open |
| 11 | data | `WallLifeLooks.Seed` recipes name token roles and parts, never values; tokens in `valores.md` = the generated theme; demo art = drafts in a dev-only folder | run: python tools/theme_values.py; python tools/kit_catalog.py --check | green | open |
| 12 | settings | no new key; `motion.reduce` read through the gate only | run: python tools/settings_lint.py | green | open |
| 13 | navigation | the demo page is a line of the App tab path: opens from 1.2.7, Back returns to the same scroll | test: named in the plan (the gallery's path test) | pass | open |
| 14 | proof | round_check green | run: python tools/round_check.py U-LIFE-KIT-1 --compile | green | open |

One row at least per dimension (design, code, editor, data, settings, navigation): a proof, or `n/a: <reason>`; round_check is red without it.

## How the clients will call it (the plan proves each line has one entry and no look argument)
- **Wall / zone / place (U-WL-STAGE):** each `ILifeTemplate` is a thin caller of the kit entry for its part, seated by `WorldLayers.Seat` on its `WorldStackRule` step; a use = recipe × `placement.anchor` (a `WallShape`) × cue.
- **Markers (U-REGION-1):** «em destaque» calls R6 on the place's shape; one region mask rule shared with the Markers.
- **Item (U-WL-ITEM, Média):** the same entry on the item's RenderTexture; `animation.preset` = recipe id; thumbnails = `still`.
- **Guia:** `show w:<place>/anim/<id>` → `WallLifePlayer.Fire` → the same entry.
- **Compose (U-AL-COMPOSE-0, Álbum):** recipes marked `visitor` (R1/R2/R10), R3/R4/R5 by role, R7 pieces, R11 on the postcard photo through the same entry.

## Questions for the plan sheet (recommendation taken until he answers)
- Where the kit lives (3 WHERE options, rec. in the sheet).
- `EffectUse.intensity`: drop it (rec.) vs keep as a decided look argument.
- Playful second values: none (rec.) until a print shows a style where it «faz mesmo sentido».
