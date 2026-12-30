# U-WL-CANVAS · M · wall life · the wall's canvas: 4 stops (tiles · tinted · painted · cinema) reached by a tile-by-tile front (v9.1 round 5b)
Size: M
Stage: plan
Base: 5a3380372
Paths: TileStories/Assets/Framework/Wall/Runtime/WallLife/Kit/Shaders/LifeSurface.shader; TileStories/Assets/Framework/Wall/Runtime/WallLife/Kit/Shaders/LifeCommon.hlsl; TileStories/Assets/Framework/Wall/Runtime/WallLife/Kit/LifePieces.cs (the Surface piece's plate mode only); TileStories/Assets/Framework/Wall/Runtime/WallLife/Kit/LifePictures.cs; TileStories/Assets/Framework/Wall/Runtime/Rules/WallLife/CanvasFrontRule.cs (new); TileStories/Assets/Framework/Wall/Runtime/Rules/WallLife/CanvasStopRule.cs (new); TileStories/Assets/Framework/Wall/Dev/WallLifeKit/canvas/** (new: canvas.json + 2-4 study plates, Dev only); TileStories/Assets/Framework/Wall/Tests/EditMode/CanvasFrontRuleTests.cs (new); TileStories/Assets/Framework/Wall/Tests/EditMode/CanvasStopRuleTests.cs (new); TileStories/Assets/Framework/Wall/Tests/PlayMode/WallLifeCanvasSceneTests.cs (new); proj_guides/rounds/U-WL-CANVAS*; TestEvidence/rounds/U-WL-CANVAS/*
Model: Opus, medium

Goal: the second base from the start. A use `{recipe: canvas, target, record, when, cue}` turns the target (wall, zone, place) from S0 tiles to a stop's plate by a front that runs tile by tile from the moment's origin, snapped to the real joints, the joints drawn over every stop (faint at S3); S1 is computed from the wall itself; S2 → S3 never cross-fades; at the end it settles back. Every animation runs on top unchanged.
Replaces: nothing (the `LifeSurface` plate mode exists; the joint-snapped tile mask and the two-plate front are new).
Out: the peek (round 16, World container sub-slice); no file of U-WL-SLICE-QUAKE's or U-WL-STAGE's Paths; no new token file edit: the front's look uses the existing `--ts-mat-life-*` tokens; a missing one goes to `TestEvidence/rounds/U-WL-CANVAS/token_patch.md`, and the canvas recipe line for `LifeRecipeRule.cs` + the 1.2.7 «Canvas» row for `WallLifeKitRows.cs` go to `TestEvidence/rounds/U-WL-CANVAS/kit_patch.md`, all applied at the close; the `plate` kind and `canvas.stop` field are Media's (asked of U-MD-RECORD-2, fixture JSON meanwhile); no new settings key.
Look: `domains/wall-life/_wall-life.md` «A tela da parede» + round 5b; prints `study/img/cinema/contact.jpg`, `s0_tiles`, `s1_tinted`, `s2_painted`, `s3_cinema`, `ramp_continuous`, `region_riverside`, `r1756_fade_ghost` (what must never happen). Kit default = each 🔴's 🟢.

## Pack
- Decisions in force:
  - [ ] WL-22 · Os 4 níveis do kit: tokens → elementos (5 materiais + leitores de arte feita fora) → componentes → animações (receita = molde, uso = receita colocada, momento = usos por ordem); substitui o L3/L4 do WL-01 · Dev ✅ 30 dez · WL8.1 «Os quatro níveis» · —
  - [ ] WL-23 · Dois patamares: pré-visualização (deixa ambiente, Compose, miniaturas) e cinemático (momento, passo do Guia); a pré-visualização deriva do cinemático por regra (1.ª camada, sem breakout, só a cama, 1 loop); só os componentes ambiente de 1700 afinados à mão; trágicos (R9, R13, R14) nunca sozinhos · Dev ✅ 30 dez (os 2 patamares); a regra rec. · WL8.1 «Dois patamares» · —
  - [ ] WL-32 · Tempo como 7.ª dimensão: `when` (TimeTag) em cada uso e registo; épocas = paragens em `eras.json`; a pré-visualização de 1700 nunca toca depois de 1 Nov 1755 9h40; luz por época chama/gás (1848-c.1930)/elétrica em tokens · Dev ✅ 30 dez (a dimensão); as regras rec. · WL8.1 «As 7 dimensões» · —
  - [ ] WL-20 · D8 Premium vs Playful: a mesma receita nos dois estilos; os tokens são iguais em Premium e Playful por omissão (um valor por token nos 4 looks); um segundo valor só depois da decisão dele com prints · Dev ✅ 29 dez · WL5 «Premium vs Playful (D8)» · —
  - [ ] WL-14 · D2 O entardecer pode ficar mais escuro, só na cópia da parede (até −45 %, mais azul nas sombras); câmara e UI intactas; a noite completa é uma pintura (média); substitui o D2 do v3 e o «nunca mais escuro» de `_4.8` #8 · Dev ✅ 29 dez · WL5 «Profundidade do entardecer (D2)» · —
- Open, built at the recommendation meanwhile (the developer decides on `study/img/cinema/contact.jpg`):
  - 🔴 **SP1** · Contínuo ou níveis. **Julgar em:** `cin/contact`, `cin/ramp_continuous`, `cin/r1756_fade_ghost`. 🟢 **Recomendado: 4 paragens, alcançadas por uma frente azulejo a azulejo; nunca um fade global S2↔S3.**
  - 🔴 **SP2** · Quem o regula. **Julgar em:** `cin/region_riverside`. 🟢 **Recomendado: o developer, em dados, por momento e por alvo (parede, zona, lugar); o visitante só via `wall.life` e a lupa do Tempo, sem definição nova.**
  - 🔴 **SP3** · A parede em repouso. **Julgar em:** `cin/s0_tiles`, `cin/s1_tinted`. 🟢 **Recomendado: S0 em repouso; S1 só enquanto a pré-visualização de 1700 toca.**
  - 🔴 **SP4** · O ponto de vista do S3: o do painel (alto e longe, um matte painting do panorama), não o da rua de `so/dev_cinema_30dez_01`; a proximidade vem do espreitar e dos cartões de figuras. **Julgar em:** `cin/s3_cinema`, `cin/take_s3_1700_b`, `cin/r1756_cinema`, `cin/take_s3_1756_b`. 🟢 **Recomendado: sim, o do painel; toma a para 1700 e a para 1756.**
  - 🔴 **SP6** · As juntas sobre o cinema. **Julgar em:** `cin/s3_cinema`, `cin/s2_painted`. 🟢 **Recomendado: as juntas reais sempre, ténues no S3; placas feitas sem grelha.**
- Owners: `CanvasStopRule` (pure: the stop for a target at the clock by the record's `when`; S0 at rest; S1 only while the 1700 ambient preview plays; preview tier ≤ S1) · `CanvasFrontRule` (pure: per-tile reveal time from the origin, one tile of feather, settle back) · `LifeSurface` plate mode (≤ 3 samples, half precision, SRP Batcher: outgoing plate in place of `_MainTex`) · `LifePictures` (the plate registered to the copy) · the Repaint rung of `WorldStackRule` (exists).
- Restrictions: code slice with no Unity (`tools/compile.py`); shader and scene checked at close 1; GLES3; one opaque pass ≈ today's Surface (< 0.5 ms Mid, to measure); `motion.reduce` calm → 1 s fade S0..S2 only, reduced → cut; `wall.life` off → S0.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | the 4 stops on the Panorama wall + the front mid-way + a region-only reveal, Premium light, next to the study frames | img: TestEvidence/rounds/U-WL-CANVAS/stops.jpg, TestEvidence/rounds/U-WL-CANVAS/front.jpg | joints held, no ghosting, front snapped to tiles | open |
| 2 | design | an animation on top of S3 (the slice's dust or a lamp) unchanged | img: TestEvidence/rounds/U-WL-CANVAS/on_top.jpg | same component, same look | open |
| 3 | code | the slice compiles with no Unity | run: python tools/compile.py | exit 0 | open |
| 4 | code | the front: per-tile times from the origin, feather, settle; S2 → S3 never a global fade | test: CanvasFrontRuleTests | all pass | open |
| 5 | editor | the 1.2.7 «Canvas» row ▶ through the stops (applied from the kit patch at the close) | file: TestEvidence/rounds/U-WL-CANVAS/kit_patch.md | the row and the recipe line | open |
| 6 | data | uses carry content only (recipe, target, record, when, cue); plates as records with `canvas.stop` and `when` in the fixture | test: CanvasStopRuleTests | all pass | open |
| 7 | settings | `wall.life` off → S0; `motion.reduce` calm/reduced forms | test: WallLifeCanvasSceneTests | all pass | open |
| 8 | navigation | the canvas is a wall state; places stay tappable; no page | test: WallLifeCanvasSceneTests | all pass | open |
| 9 | time | one plate per clock stop (c. 1700 · 1 Nov 1755 · 1756-58 · today) by `WhenFits` until `Overlaps`; S1 only while the 1700 preview plays | test: CanvasStopRuleTests | all pass | open |
