# U-WL-ART-2 · M · wall life · the art that is missing, for both bases: piecesets, split fire, dust and people, canvas plates (v9.1 round 6b)
Size: M
Stage: plan
Base: 5a3380372
Paths: proj_guides/_4.2_TileStories_Lab/hero/scripts/pieces_blender.py (new); proj_guides/_4.2_TileStories_Lab/hero/scripts/fire_split.py (new); proj_guides/_4.2_TileStories_Lab/hero/scripts/cinema_gen.py; proj_guides/_4.2_TileStories_Lab/hero/scripts/cin_depth.py; proj_guides/_4.2_TileStories_Lab/hero/scripts/art_*.py; proj_guides/_4.2_TileStories_Lab/hero/COSTS.json; tools/plate_registration.py (new, promoted from hero/scripts/cin_overlay.py); tools/tests/test_plate_registration.py (new); tools/wall_content/sources.json; TileStories/SourceMedia/Panorama/wall/pieces/**; TileStories/SourceMedia/Panorama/wall/fire/**; TileStories/SourceMedia/Panorama/wall/canvas/**; TileStories/SourceMedia/Panorama/wall/dust/**; TileStories/SourceMedia/Panorama/wall/act1_1700/**; TileStories/SourceMedia/Panorama/wall/act3_rebuild/**; proj_guides/rounds/U-WL-ART-2*; TestEvidence/rounds/U-WL-ART-2/*
Model: Opus, medium

Goal: the finals the slice, the canvas and wave 2 play, each with its `READY.json` (contract names; the playback format under `play`), `when`, and hash:
- **Piecesets** (2-3 buildings: the domed church first, then the Carmo and one Baixa block): building mask → course cut by `tools/wall_pieces_build.py` (the slice's tool, called, never edited) → Blender rigid body constrained to the wall as in H2 → the track in the slice's format + crack mask + the «magic fill» cover: one plate of what is behind the building, made from the wall around it (Nano Banana 2.1 edit, ≈ $0.034 a take), for every spectrum stop. Fix what the study sheet shows: a broken rim and torn beams in the hole, uneven darker rubble, denser dust. The Baixa's rebuild pieceset is cut from the reconstruction plate (B4).
- **Fire:** flame and smoke of takes b and d as separate renders (Mantaflow two passes; test it first), motion vectors for frame blending, the ignition-time mask per area; fixes the thin flames and the flat smoke band of the study.
- **Dust and people cut-outs:** finals (today drafts).
- **Canvas plates:** S2 and S3 for 1700, the 1755 peak and 1756 (today = the then & now photo), always from the original crop, prompt «keep the exact composition… no tile grid», 2-4 takes, pick by SP4, SeedVR2 2048; depth (Depth Anything V2 Small, grid stripped) and 2-6 cards for the 1756 and 1700 peeks (Qwen-Image-Layered or SAM 3 + cover patch). ≈ $1.3.
- **Registration check:** `cin_overlay.py` becomes `tools/plate_registration.py`: the wall's cobalt lines over a plate; a key region off by > ½ tile → retry (Kontext pro or a canny ControlNet from the ink map).
Replaces: `hero/scripts/cin_overlay.py` as the check (the script stays as the study's).
Out: nothing under `TileStories/Assets/` (U-WL-MEDIA-BUILD converts at the close); `SourceMedia/Panorama/wall/quake/` (the slice's and round 6's); no chained AI edits; no key printed; ledger row before every paid call; ceiling $10 a month per provider.
Look: `domains/wall-life/_wall-life.md` rounds 6b, 5 («O partir e o fogo com vida»), 5b and «A tela da parede»; prints `study/img/break/contact.jpg`, `study/img/cinema/contact.jpg`, `study/img/bf/contact.jpg`, `dev04`. Takes go on contact sheets on the wall crop for his pick; until he picks, the kit default = the recommendation.

## Pack
- Decisions in force:
  - [ ] WL-24 · D9 Vias 1 + 2: código (gémeo) + arte feita fora tocada pelo kit; via 3 (filme) depois de 20 jan · Dev ✅ 30 dez · WL8.1 «Como chega o acabamento» · —
  - [ ] WL-25 · D7 Licenças até à tese: CC BY-SA, vídeo como entrada de fotogrametria, termos «só pessoal» e a nossa Torre permitidos, marcados `inputRights {scope: academic, clean}` e listados pela 9.2 sem bloquear; Google Street View/3D Tiles/Earth Studio fora por razões técnicas; substitui a parte «plano pago / perguntar ao dono» do WL-19 · Dev ✅ 30 dez · WL8.1 «Licenças até à tese» · —
  - [ ] WL-26 · D10 Fogo e fumo entram já, dentro do sismo; a fonte do flipbook (a CC0 · b Mantaflow · c IA) escolhe-se na folha `hero/F1/contact.png` · Dev ✅ 30 dez (entra); a folha aberto, rec. (b) · WL8.1 ronda 6 · —
  - [ ] WL-30 · P2 Meshy: primeiro os modelos grátis dele, prontos a rigar (T/A), depois o fal; nunca para edifícios, árvores do azulejo, água, fogo ou multidões · Dev ✅ 30 dez (a ordem); as restrições rec. · WL8.1 ronda 6 · —
  - [ ] WL-19 · D7 Arte de IA e fotos: permitidas como média offline (placas de cor, estilos, clips pequenos mascarados), rótulo «Reconstrução · IA», revisão histórica item a item, plano pago; fotos de terceiros só com licença e crédito (5.6); direitos do painel para derivados de IA: perguntar ao dono · em parte substituído por WL-25 (licenças até à tese); aberto, rec. · WL5 «Arte de IA e fotos (D7)» · —
  - [ ] WL-34 · O contrato do registo (14 campos, 9 verificações) em `domains/media/record_contract.md`; dono Média · rec. · WL8.1 ronda 3 · —
- Decided by him (🔵) and still open (🔴, made at the recommendation meanwhile):
  - 🔵 **B1** (30 Dez, 14:29): no grey mortar hole. When a building falls the wall shows what is behind it (white mosaic around, the hill, trees, other buildings): a **«magic fill»** cover plate made from the wall's own surroundings, at every spectrum stop. How to make it well: `break_fire_v2.md`.
  - 🔴 **B2** · O padrão do partir: blocos por fiadas / cacos de azulejo / azulejos inteiros. **Julgar em:** `brk/row1_cuts`. 🟢 **Recomendado: blocos por fiadas nos edifícios (dão a reconstrução por fiadas), cacos junto às fendas (R9), azulejos inteiros só no lado mosaico.**
  - 🔴 **B4** · A reconstrução: as mesmas peças por fiadas, ou o quarteirão pombalino novo a subir dos escombros. **Julgar em:** `brk/row2_rebuild`, `H7/act3_plan_1756`. 🟢 **Recomendado: os dois, pelo mesmo componente: a Baixa com peças novas cortadas da placa da reconstrução; o Carmo fica ruína.**
  - 🔵 **F1-F3** (30 Dez, 14:29): the idea is right (the `fire-life` curve, b → d, the 4 ranges), but the quality must be far better: real fire and smoke well integrated, never a grey smudge for smoke, wow and premium like take a of the frames or better, and light on the phone in AR. How: `break_fire_v2.md`.
  - 🔴 **SP4** · O ponto de vista e a profundidade a cada distância e altura (a 5-6 m uma pintura; a 2 m barcos à volta e a cidade por cima; encostado quase street view; de lado o rio à frente da parede; deitado as fachadas e os peixes, de pé os telhados, alto quase planta; animações à volta do visitante; «entrar na animação»). **Julgar em:** `cin/s3_cinema`, `cin/take_s3_1700_b`, `cin/r1756_cinema`, `cin/take_s3_1756_b` (e as folhas do `immersive.md`, a chegar). 🟢 **Recomendado, até ao estudo: o ponto de vista do painel para a placa; a proximidade pelo espreitar e pelos cartões; toma a para 1700 e para 1756.**
  - 🔴 **SP5** · O alcance do espreitar. **Julgar em:** `cin/peek_front`, `cin/peek_closer_up`, `cin/peek_above`. (o `immersive.md` responde se dá para mais 3D e imersivo e leve no telemóvel). 🟢 **Recomendado, até ao estudo: a opção A (estêncil + grelha deslocada + 2-6 cartões), o painel inteiro como janela, primeiro a reconstrução de 1756 e o porto de 1700; dono o Contentor; uma prova ≤ 15 min no fecho 1.**
  - 🔵 **SP6** (30 Dez, 14:29): **as juntas ficam**, para manter a parede sempre viva (ténues no S3; placas sem grelha). O `immersive.md` confirma como ficam com animações mais fundas e 3D.
- Restrictions: Depth Anything V2 Small only (Base/Large are non-commercial); every plate labelled «Reconstrução · IA» with `inputRights {scope: academic}`; Nano Banana 3 tried once before relying on it.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | the pieceset sheet: break and rebuild of each building on the wall crop, the hole and rubble fixed | img: TestEvidence/rounds/U-WL-ART-2/pieces_sheet.jpg | broken rim, uneven rubble, denser dust | open |
| 2 | design | the fire sheet: the life curve with split flame/smoke b and d | img: TestEvidence/rounds/U-WL-ART-2/fire_sheet.jpg | flame cores kept; smoke with volume | open |
| 3 | design | the canvas sheet: S2 and S3 per act + the peek depth, with the registration overlays | img: TestEvidence/rounds/U-WL-ART-2/canvas_sheet.jpg | key regions within ½ tile | open |
| 4 | code | the registration check | test: tools/tests/test_plate_registration.py | all pass | open |
| 5 | editor | no change of this kind | n/a: no Editor row; import rows are U-WL-EDITOR-0 | - | open |
| 6 | data | every delivered file has its READY entry and hash; sources unchanged otherwise | run: python tools/wall_sources.py check | exit 0 | open |
| 7 | settings | no change of this kind | n/a: no visitor choice | - | open |
| 8 | navigation | no change of this kind | n/a: no page, path or Back changes | - | open |
| 9 | time | each file's `when` fits its act (c. 1700 · 1 Nov 1755 · 1-6 Nov 1755 fire · 1756-58) | file: TestEvidence/rounds/U-WL-ART-2/when_list.txt | no empty `when` | open |
