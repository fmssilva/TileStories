# Wall life swarm · step 3 · COMPLETENESS AUDIT of `_wall-life.md` v6 (30 Dec)

Independent, read-only auditor (`__AI_Architect.md` §6 inventory rule + §6b step 3). Nothing was edited except this file and `rounds/SWARM-WL-audit.progress.md`.
**Read:** v6 · `arquivo/_wall-life_v5_30dez.md` (incl. appendix A.1-A.9) · `study/study.md`, `unified_study.md` · swarm `refs/refs.md`, `howto.md`, `integration.md`, `web.md`, `github.md`, **`dev_inputs_30dez.md`** · decisions `wall-life.md` (WL-01..20, WL-80), `wall-markers.md`, `time.md`, `_index.md` · Lab `research/R6` §2.6-§4.3, `_4.5` §4 (E1-E9) · Lab `world/*` headers (wall-life, wall-hosts, wall-scene, wall-acts, wall-show, show-watch, moment-plan, time-day, time-journey, time-loupe, geo-rise, map-layers, under-river, sound-walk) · domain docs `markers`, `media`, `time`, `world-container` · `BOARD.md` · `EditorIndex.json` · git log · Unity `Wall/Runtime/WallLife/{Kit,*}`, `Rules/WallLife/*`, `Data/WallLifeDocument.cs`, `Services/.../EffectKinds.cs`, `Media/Runtime/Data/*`, `Guide/.../GuideScript.cs`, `ThemeTableImport.cs`.
**Marks:** BUILT (code/Lab) · DECIDED (🔵 his, id/date) · CONFLICT · OPEN · REC (🟢 taken). **«→ v6»** = where it should go.

---

## 0. Top gaps (fix before the page goes to him)

1. **His 30 Dec inputs are not in v6.** `study/swarm/dev_inputs_30dez.md` (commit 4e68cffb2, after v6 7c5276145) holds 7 🔵 decisions. v6 is missing 4 of them and contradicts 2 (§D below): Meshy allowed for figures/trees/horses; a low-cost-first pipeline **per media kind**; game/film stills may be copied as **study-only images** (v6 says «jogos e filmes só por link»); **device-agnostic, Android + iOS, with fallbacks (no AR → wall image with gyroscope)** (v6 says «Android só GLES3» as a hard fact); rust-blender-mcp **tried on one asset lane** (v6 says only «opcional»); every red decision **with its prints beside it** (most D/C items in v6 have no print).
2. **«Who draws the highlighted place» is decided twice, the opposite way.** v6 §6: «o estado é deles; o aspeto é R6 daqui». v5 (Architect, 30 Dec, appendix end): «o aspeto do lugar destacado é dos Marcadores (D7 Spotlight); a R6 só junta o efeito na imagem da parede». `markers/_markers.md` l.192 D7 (🔵 29 Dec 23h) owns Spotlight and never names R6. v6 §2 also says «`_markers.md` diz que Spotlight = R6» — false.
3. **The developer's «import a simulation made outside» has no pipeline in v6.** `howto.md` §4 (SourceMedia → converter `tools/wall_content_build.py` → `Content/Media` + record → Addressables by tier, the DH-16..22 packs), the record's `format`/`timing`/`role` fields, and the Editor's 3 levels (compose a recipe · import + **Match 3 points** (built, 0.5 Scene view) + «Make media for this use» · order in 6.3) from `integration.md` §3.4 were dropped. v6 keeps only «agentes com Blender/IA» and U-WL-EDITOR after 20 Jan. → v6 §«Como chega o acabamento» (pipeline, 6 lines) + §3 U-WL-ART + §4 U-MD-RECORD-2 + U-WL-EDITOR.
4. **Homography vs `world.match` (CONFLICT, not raised).** v6 §3 registers plates «pixel a pixel pela homografia» (`hero/source/registration.json`) and `howto.md` §4 stores `fits.H` (3×3); v6 C2 makes `world.match` (3 point pairs, Horn = rigid/similarity) the only placement. A perspective plate cannot be stored in `world.match` as built. → v6 C2: say where `H` lives (`world.blend.H`, or plates are pre-warped to wall units by the converter so `match` stays rigid).
5. **R12, R13, R14 have no catalogue row, tokens or prints.** v6 «6 dimensões» and §9 use them (R14 fire inside U-WL-QUAKE-1 before 20 Jan, D10), but §1 «Catálogo» stops at R11; the header promises «custo B/M/A» and the table has **no cost column** (v5 had it). Also the built recipe **«R10+R4 · Um dia»** (`LifeRecipeRule.cs:69`) has no row. → §1 catalogue: rows R12-R14 + «Um dia», cost column back.
6. **D4 roles are stale against code.** v6: «Hoje só `window` (Lab)». Built: `LifeRecipeRule.cs:39` roles `window, lamp, river, sky, tree, sail, piece`; `LifeShapes.cs:13` + `WorldMatchRule.cs:153` `outline`. D4's list (céu, rio, árvore, janela, candeeiro, edifício, caminho, figura) lacks `sail`, `piece`, `outline` and the portal's `door` (C11). → §6 D4: list = what the code has + what is new, marked.
7. **The 360 «continuous then → now» request has two readings and neither is put to him.** `integration.md` §3.1: a **journey** that sweeps the clock (`TimeSweepRunner`, B), the 360 crossfades as the clock passes. `howto.md` F10: **auto-advance through the tour's nodes** (`tour_graph.json`, `links {to, yaw}`). v6 keeps one line «U-MD-360-THENNOW (viagem então → agora)», after 20 Jan, no red decision, no print, and drops the visitor flow (glint at rest, On tap «Look through», pinch 1.6× = Step in, era chip 1700 · 1755 · today from `refs.md` §10, Calm 2 stills / Reduced cut). → new 🔴 under U-WL-PORTAL-1 with both readings; flow lines back.
8. **The wall's named experiences are gone.** `_4.5` §4 E1 «The wall wakes» (arrival), **E2 «The wall comes alive» (the show, 60-90 s, Quick 45; Lab `wall-show.js`, `show-watch.js` «two ways to watch it»)**, **E3 «The city through time» (4 acts c.1700 → 1755 → 1758 → today; Lab `wall-acts.js`; Editor 3.1.5 › The scene's acts)**, E4 b Dusk by role, E9 «A date on the wall (1 November)» (moment starts on a date). All BUILT in the Lab; v5 named E2/E4b; v6 has none of them by name, no `scenes[]` data shape (integration §4) and no clock-mover for acts (`TimeState.SetTime` scene mover, N). EditorIndex Explore › **Moments** (`exp.moments`, `D.wall.moments`, l.12975) is a visitor entry v6's navigation omits. → U-WL-QUAKE-1 (acts = Years stops in the beat table, a «relógio» column) + U-WL-MOMENTS (E1, E2, E3, E9 named) + Dados row.
9. **Cross-domain homes missing.** v6 gives rounds to other owners that their docs do not carry: Media has no U-MD-RECORD-2, U-MD-THENNOW-WALL, U-MD-360-THENNOW (`media/_media.md` still says «360 … fica no ecrã», 🟢 29 Dec); Time has no «U-TIME-LOUPE» (its own name is «Lupa, jogos · L», `_time.md` l.133); World container has no `PanoramaWindowContent` / portal body; Markers has no R6 link. BOARD l.31 still lists v5 rounds and sizes (U-WL-ART S, QUAKE-1 M), l.43 lists only D3/D4/D5/D7. → U-WL-DOCS-2 scope.
10. **U-WL-DOCS-2 targets work already done.** `MediaKitRows.cs:21` already says «1.2.9»; `WallLifeDocument.cs:3` already says «never a Timeline asset»; no «PROPOSED» left in `EffectKinds.cs` (fixed in 78e5d847a U-WL-DOCS). The live Timeline is in `EditorIndex.json` l.16969-16970 (3.1.5 `unity`/`unityTool`) — that is C5's real target. Decisions file `wall-life.md` still names v5 as «casa em vigor» and has no lines for D9, D10, R12-R14, C1-C14.

---

## A. Missing from v6 (no drop reason given)

| # | Item | Mark | Source | → v6 |
|---|---|---|---|---|
| A1 | Meshy for concrete components (trees, horses, figures) when best wow + phone-light | DECIDED 🔵 30 Dec | `dev_inputs_30dez.md` | «O que o developer faz fora» 1 + U-WL-ART (crowds/figures); also `web.md` §4.1 Meshy rig on fal |
| A2 | Low-cost-first pipeline per media kind (low-res stills → low-res video → pick → final/upscale) | DECIDED 🔵 30 Dec | `dev_inputs_30dez.md` | U-WL-ART: one line per art kind (plates, flipbooks, wave, layers, 360, sound) |
| A3 | Device-agnostic (Android + iOS via AR Foundation, fallbacks; no AR → wall image + gyro «fake AR»); Base AR study feeds the hard facts; GLES3/occlusion must not lock devices | DECIDED 🔵 30 Dec | `dev_inputs_30dez.md` | «Factos que mandam» (reword as «today's Android build»; iOS Metal = no GLES limit) + §12 note |
| A4 | Each red decision with its prints next to it | DECIDED 🔵 30 Dec | `dev_inputs_30dez.md` | every 🔴 D/C (D4, D5, D9, D10, C1-C14 have none) |
| A5 | Import pipeline: SourceMedia → converter `wall_content_build.py` (atlas, ASTC, stacked alpha, c2pa, hash) → `Content/Media` + one record per file → Addressables `<wall>-s<n>-<tier>`; video bundles uncompressed spike | REC (lane b) · DH-16..22 DECIDED | `howto.md` §4 | §«Como chega o acabamento» + U-WL-ART |
| A6 | Record shape for wall assets: `kind` (+`layers`, `sprite`, `sound`), `role` (plate, living, cutout, mask, fire, smoke, debris, crowd, cover, then, now, bed…), `format` per kind, `timing {at_s, for_s, loop, hold_last, cue}`, `inputRights` | REC | `howto.md` §4 | U-MD-RECORD-2 (v6 lists only `flipbook`, `clip3d`) |
| A7 | Editor «Make media for this use» (3.3.5 › Plays), 3.3.4 › + Make media, 5.1 › Review queue | DECIDED (index) | `integration.md` §5, v5 U-WL-EDITOR step 2 | U-WL-EDITOR |
| A8 | Match 3 points (0.5 Scene view, built, U-WC2-6) as the import's matching step | BUILT | `integration.md` §3.4 | U-WL-EDITOR / §4 |
| A9 | Checks «reconstruction without How we know», «360 portal on a region without role door/window» | REC | `integration.md` §3.4 | U-MD-RECORD-2 checks |
| A10 | `scenes[] {told_at, scope, sensitive, min_age, acts[{stop, media, line, calm_still}]}` | DECIDED (Lab, 3.1.5) · N Unity | `integration.md` §4, Lab `wall-scene.js` | Dados row + U-WL-QUAKE-1 |
| A11 | Clock moves in a moment (`TimeState.SetTime` scene mover), the acts as Years stops; markers/gallery follow | DECIDED Lab · N Unity | `integration.md` §3.3, `wall-acts.js` | U-WL-QUAKE-1 beat table (add a clock column) |
| A12 | E1 wall wakes · E2 the show (+ show-watch) · E3 city through time · E9 date start | BUILT Lab · DECIDED `_4.5` | `_4.5` §4, Lab `wall-show.js`, `show-watch.js`, `wall-acts.js` | U-WL-MOMENTS, named |
| A13 | Explore › Moments (visitor starts a wall moment) | DECIDED (index l.12975) | `EditorIndex.json` | Navegação row |
| A14 | Drawer seats per part: repaint/flow/glow = Surface; particles/agents/Relief/shards = Floating pieces; hinged = Opaque 3D; portal body Opaque 3D + light spill Floating; kit_lint §14 | DECIDED (container 24 Dec) | v5 U-WL-STAGE; `integration.md` §2 | §6 U-WL-STAGE (v6 names the rungs only) |
| A15 | Wall lost → director pauses, drawing fades with the container (1 s) | BUILT (container U-WC2-8d) | v5 STAGE; `_world-container.md` l.376 | §6 one line |
| A16 | `QuakeRule` pure (shake, cracks per second, Calm frames); the wall copy = the panel photo via the container; tile alignment in AR only at 20 Jan | REC v5 | v5 U-WL-QUAKE-1; v1 F4/F16 | §9 |
| A17 | Compose data `album.compositions[] {base, crop, looks, stickers, text, made_at}`; a composition = uses by role, replays on any wall | REC (unified U5) | `unified_study.md` §3.1 | §11 + Dados row |
| A18 | Compose pieces = `group.Lay(item, PlacingAids.Compose())`, Stay + Handle, undo only here (built aid `SnapAidRule.cs:40`); reuse `SessionShare` | DECIDED · BUILT | v5 §Compose; `_world-container.md` l.427 | §11 |
| A19 | Compose: reference engravings as pieces; 360 view capture later; selfie = front camera → face blur / privacy (R6 §3.3, v1 F5) | REC | `integration.md` §3.5; R6 §3.3 | §11 (D3 note) |
| A20 | U-AL-COMPOSE-1 needs a Facebook App ID (`share.instagram_app_id`); MediaPipe gestures later | fact / REC | v5 «Depois» | Depois › U-AL-COMPOSE-1 |
| A21 | Guide: the Ask context carries the recipe names playing on the place in view; address `w:<place>/portal` | REC | v5 U-WL-GUIDE; `integration.md` §7 | §10 |
| A22 | Then & now wipe door: Card › Animate › Wall «Then & now» row + tour step; rephotography «stand here» (built container print `d_best_seen_from_stand_here`) | REC · BUILT | `integration.md` §3.2; R6 §2.8 | §8 |
| A23 | Map layers «Today's city on the tiles» (5.2 Map layer looks, 3.1.5 › The map uses; Lab `map-layers.js`, `geo-rise.js` H8) and U-GEO-1..4 | BUILT Lab · DECIDED `_4.10` | `integration.md` §5, §9 | «Limites» (say: AS form, owner `_4.10`/Geo, after 20 Jan) |
| A24 | Time's day: R10 uses the built WT `Day`/`DayShow`/`Solar` rules; «sons do ano, camas do dia» (3.1.4 planned) | BUILT WT | `_time.md` l.133-134, l.162 | §1 R10 row / U-WL-MORE |
| A25 | D6 detail: «os 25 pontos do Publish passam a aviso» | REC (WL-18) | decisions WL-18 | §1 D6 line |
| A26 | D2 detail: «a noite completa continua a ser uma pintura de noite (média)» (`_4.8` #8) | DECIDED (WL-14) | decisions WL-14 | §1 D2 line |
| A27 | D1 content list (R6 Torre + 2, R1, R5, R4 Paço, R7 boat, Torre R2, R9 L1, Compose v0; alt. R8) | REC (WL-13) | decisions WL-13 | §1 D1 line (v6 keeps only the «núcleo» rounds) |
| A28 | «Fora» list: whole-camera LUT, face filters | DECIDED v5 | v5 «Fora» | «Factos que mandam» |
| A29 | `CardOpen`, `PlantedFrameMs` never set (only `InView` named) | BUILT, unused | v5 A.1 | §6 U-WL-STAGE |
| A30 | Web TRYs not carried: ARCore light estimation scales halo/wall-copy exposure; people occlusion in front of the wall; max-lift token for outdoor walls; the same content from a **print of the panel**; target-lost behaviour; pseudo-volumetric sphere smoke (code twin); World Labs Marble for «then» 360s; Skybox AI later | TRY/REC | `web.md` §1-§4, `howto.md` F10 | §5 / §12 / Depois (one line each, or «skip: why») |
| A31 | «Rust Blender» answer incomplete: `web.md` §5.1 also found **Rust3D** (v0.1.0, modelling + animation + render, «re-check in 6 months»); `web.md` says Sculta TRY low priority for blockouts, `github.md` says skip | OPEN | `web.md` §5.1, `github.md` §9 | «Fora» 7 (he asked this directly) |
| A32 | GitHub TRYs: `MeatMotion` (seekable tweens = scrub a moment), `unity-mesh-fracture` (runtime chips), `rigby2d`, Wan-Alpha (MIT, alpha clips) | TRY | `github.md` §4, §8, §11 | §5 notes |
| A33 | 360 era picker (1700 · 1755 · today); the 1700 side = painted 360 or panel crop in a cylinder | REC (refs) | `refs.md` §10 | U-WL-PORTAL-1 |
| A34 | Sound walk / sound zones (E5, R6 #3, Lab `sound-walk.js`); «under the river» (Lab `under-river.js`, Fun) | BUILT Lab | `_4.5` E5; Lab | «Limites»: say whose (not named anywhere in v6) |
| A35 | v1 #13 «Eu em 1755» (selfie cut-out in the panel) | REC later (v1) | `study.md` §5 | Depois or explicit drop |
| A36 | v4 validation page link (artifact 71TTehRu6DV4JnEKy86SEb) | — | v5 header | header (or say it is replaced) |

## B. Decided twice / contradictory

| # | Conflict | Sides | → v6 |
|---|---|---|---|
| B1 | Highlight look owner | v6 §6 «aspeto = R6 daqui» vs v5 Architect 30 Dec «aspeto = Markers D7 Spotlight, R6 só junta o efeito» vs `_markers.md` D7 🔵 | §6: one sentence, the Architect's; fix §2 claim about `_markers.md` |
| B2 | Study images of games/films | v6 «jogos e filmes só por link» vs 🔵 30 Dec «may be copied as internal study images, folder marked study only» | header «Imagens» |
| B3 | Platforms | v6 «Android só GLES3» as a fact vs 🔵 30 Dec device-agnostic Android + iOS | «Factos que mandam» |
| B4 | Plate placement | homography `H` (v6 §3, howto §4) vs `world.match` only (v6 C2) | C2 (top gap 4) |
| B5 | «Continuous then → now» | clock journey (integration) vs node auto-advance (howto F10) | new 🔴 at U-WL-PORTAL-1 |
| B6 | Portal before 20 Jan | integration «yes if U-WL-STAGE closes by ~12 Jan» + howto «one portal on the Torre if lane c puts it in the wow pack» vs v6 «Depois de 20 Jan» without saying why | U-WL-PORTAL-1: one line «after 20 Jan because …» or a 🔴 |
| B7 | Street View ladder | integration: live → open photo **(Mapillary / Commons)** → still vs howto/D7: CC BY-SA never → no Mapillary | C12: «open photo = Commons CC0/CC BY only» |
| B8 | Roles | v6 D4 «só window» vs code `outline, window, lamp, river, sky, tree, sail, piece` | D4 (top gap 6) |
| B9 | VAT licence | v5/integration «OpenVAT runtime MIT» vs github/v6 «add-on GPL, Unity repo no licence → own decoder from VatBaker» | fine in v6; note in WL decisions when D-lines are written |
| B10 | Reference insert evidence | integration `evidence {kind: period_image, sure: low}` vs howto F13 `evidence: record` | C14: one kind |
| B11 | Calm/Reduced stills of 1755 | v6 «batidas 0, 6, 7» (0-based on its 8 rows) vs refs §A «beats 1, 6, 7» (1-based, 7 beats) | §9: name the beats (missa, ruínas, hoje) |
| B12 | U-LIFE-KIT-1 state | v6 «Construída (45/45)» vs round file «Stage: plan», «Close 2 … cannot close» | §1 «Fim»: the round's own state |
| B13 | Dependencies | U-WL-ART «Depende D7» but writes `evidence/make/still` that only U-MD-RECORD-2 adds (integration: ART depends on RECORD-2); U-WL-PLAYERS reads `flipbook`/`clip3d` kinds from RECORD-2 but depends only on 1; U-WL-QUAKE-1 needs ART (flipbooks, C14 engravings) and C6 | «Ordem das rondas» Depende column |
| B14 | Sculta | web «TRY low priority (blockouts)» vs github «skip»; v6 «fica de fora» | «Fora» 7, one verdict with the reason |
| B15 | U-WL-STAGE and U-REGION-1 | v5/integration «depends on U-REGION-1» vs v6 «não espera» (reason given: `WallShape` + `RegionMaskRule` exist) | OK; tell Markers (their D7 drawing) |

## C. Stale ids, paths and lines in v6

| # | v6 says | Fact | Fix |
|---|---|---|---|
| C1 | `MediaKitRows.cs:21` «1.2.12» | l.21 = «the App tab (1.2.9)» (fixed 78e5d847a) | drop from U-WL-DOCS-2 |
| C2 | «Timeline» em `WallLifeDocument.cs:10` | l.3 «never a Timeline asset» | drop; the live one is `EditorIndex.json` l.16969-16970 |
| C3 | «PROPOSED» em `EffectKinds.cs:46` | none left | drop |
| C4 | `cue` … `EffectKinds.cs:88` | cues at l.78-81; l.88 = `CostPoints` | `EffectKinds.cs:78` |
| C5 | «`_markers.md` diz que Spotlight = R6» | it does not (l.191-192) | B1 |
| C6 | `U-TIME-LOUPE` | not a Time round; Time says «Lupa, jogos · L» (`_time.md` l.133) | use Time's name or ask Time to rename |
| C7 | C8 «Portal · Before 1755 no índice» | not in `EditorIndex.json`; only in `editor_index_audit/A4_planned.md` #73 | cite A4 |
| C8 | BOARD l.31 (v5 rounds, U-WL-ART S, QUAKE-1 M), l.43 (D3/D4/D5/D7 only) | v6: ART M, QUAKE-1 L, + D9, D10, C1-C14 | U-WL-DOCS-2 |
| C9 | decisions `wall-life.md` header: casa = v5; `_index.md` l.29 «R1-R11, D1-D8» | v6 | U-WL-DOCS-2: WL-21+ for D9, D10, R12-R14, C-items |
| C10 | header lists the lanes + refs but not `dev_inputs_30dez.md` | file exists (4e68cffb2) | header |
| C11 | catalogue header «custo B/M/A» | no cost column | add it |
| C12 | Média `_media.md` l.13, l.24, l.55 «360 fica no ecrã» | v6 C1 rec. | Media line when U-WL-PORTAL-1 lands (as v6 says) — also say MD-216 is 🔵 in `_world-container.md` l.241 (22 Dec «360 = janela»), not only a rec. |

## D. His requests (29-30 Dec) — carried?

| Request | v6 | Gap |
|---|---|---|
| Bar = top cinema/games, never transparent regions and lines (29 Dec) | ✓ «A fasquia», 5 rules | — |
| Kit in the App tab, effect by effect, before clients (29 Dec) | ✓ §1 | B12 state |
| Wow pack: highlights, a cool Compose, simulations on place/zone/wall (D1) | ✓ | A27 content list |
| Dusk darker (D2), tokens same in both styles (D8), day is here, amber light, Lab sounds | ✓ | A26 night = painting |
| 360 entry points with continuous then → now | ~ one line, after 20 Jan | top gap 7, B5, B6, A33 |
| Then & now overlays over wall areas (Lisbon today, Panorama crops) | ✓ §8 (ON/AS, 3 gestures, C13) | B4, A22, «Crop from the wall» only in EDITOR |
| 1755 quake / tsunami / fire with reference engravings | ✓ §9 beat table, C6, C14, honesty chip | A10, A11, R13/R14 rows (top gap 5), B11 |
| Developer can place any simulation or import one made outside | ~ via 1/2/3 + U-WL-PLAYERS; Editor after 20 Jan | top gap 3 (pipeline, Match 3 points, Make media, 3 levels) |
| Compose for the visitor | ✓ §11 | A17-A20 |
| Phone-light (fast, efficient on the phone) | ~ D6 guard + 6 ms; formats capped | per-recipe cost column gone (C11); no ms column for R12-R14; A30 light estimation; A3 device-agnostic |
| Search blogs + GitHub, not memory; «Rust Blender» | ✓ lanes d/e merged | A31 Rust3D, B14 |
| 30 Dec inputs (Meshy, low-cost pipeline, study images, look rule on kit, rust-blender-mcp lane, device-agnostic, prints beside red items) | ✗ file not merged | top gap 1, A1-A4, B2, B3 |

## E. Carried correctly (spot-checked, no action)
ON/AS/THROUGH/SCREEN table · 5 kit levels, 11 parts, recipe × target × cue, `WallLife.Play` (`Kit/WallLife.cs:17`), `LifeTarget` Wall/Zone/Place/Item/Photo (`Kit/LifeTarget.cs:34-44`) · GLES3/HDR/no blur/no Timeline facts · amber `#FFB347` · MD-328, MD-255/267, MD-139/153, MD-49, MD-188/189, DC-211/213, MD-506/527, MD-78/105/114/161, MD-254/263, MD-633, MD-632 · C1-C14 from integration (renumbered consistently: lane «Gap 11-14» = v6 C11-C14) · moments name, D5 data rule, C6 `{show, at_s, for_s}` · tragedy rules, Reduced 1 haptic pulse · D7 AI/photo licences (CC BY-SA never) · `EffectUse.intensity` and v4 page source in «Em falta» · Qwen-Image-Layered, DA2 Small/DA3, BiRefNet, BakeShader, VatBaker, LitMotion, OpenVAT GPL, unity-3d-to-sprite-baker, nvjob-boids, interior mapping, motion-vector flipbooks, CC0 placeholders, first = last frame loops, EmberGen after 2.0, ARCore ≥ 6.4.0, ARAnchor at pose, several reference images, `arcoreimg` ≥ 75 + greyscale · UMinho Carmo, DGPC (C9), river photos, 2-3 doors.

### Notas
