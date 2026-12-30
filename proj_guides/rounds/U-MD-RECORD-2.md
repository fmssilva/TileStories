# U-MD-RECORD-2 · L · media · the record grows by the contract: new fields, kinds, blend, the 9.2 checks (v9 round 8)
Size: L
Stage: plan
Base: 0ecc38ed7
Paths: TileStories/Assets/Framework/Media/Runtime/Data/MediaRecords.cs; TileStories/Assets/Framework/Media/Runtime/Data/MediaKinds.cs; TileStories/Assets/Framework/Media/Runtime/Data/MediaRecordContract.cs (new: the nested types); TileStories/Assets/Framework/Media/Editor/MediaRecordRows.cs; TileStories/Assets/Framework/Media/Editor/MediaRecordDocumentRules.cs (new); TileStories/Assets/Framework/Media/Tests/EditMode/MediaRecordContractTests.cs (new); TileStories/Assets/Framework/Media/Tests/EditMode/MediaRecordDocumentRulesTests.cs (new); TileStories/Assets/Framework/Media/Tests/EditMode/MediaRecordRowsTests.cs; proj_guides/rounds/U-MD-RECORD-2*; TestEvidence/rounds/U-MD-RECORD-2/*
Model: Opus, medium

Goal: every media record can say how it was made, what it rests on, what plays if it is missing, its rights (with the academic mark), its timing and how it meets the tiles; Editor 5.1 shows these read-only; 9.2 lists what is missing as warnings. The art and the converter already write these names (`READY.json`, U-WL-MEDIA-BUILD).
Replaces: nothing (additive; an empty field is never written, as today).
Out: no look field on a record (colour, size, intensity: tokens only); `world.match` stays the only «where»; record files do not move (DH-16 move = U-PANO-READY); `EditorIndex.json` is not edited here (shared file): the 5.1 / 9.2 index lines go to `TestEvidence/rounds/U-MD-RECORD-2/index_patch.json`, applied by the close agent.
Look: `domains/media/record_contract.md` (the whole file = the spec) + `domains/wall-life/_wall-life.md` round 8. Editor rows by the skill `editor-rows`; the 5.1 look is today's 5.1 (read-only rows in the existing kit row style).

## Pack
- Decisions in force:
  - [ ] WL-34 · O contrato do registo (14 campos, 9 verificações) em `domains/media/record_contract.md`; dono Média · rec. · WL8.1 ronda 3 · —
  - [ ] WL-25 · D7 Licenças até à tese: CC BY-SA, vídeo como entrada de fotogrametria, termos «só pessoal» e a nossa Torre permitidos, marcados `inputRights {scope: academic, clean}` e listados pela 9.2 sem bloquear; Google Street View/3D Tiles/Earth Studio fora por razões técnicas; substitui a parte «plano pago / perguntar ao dono» do WL-19 · Dev ✅ 30 dez · WL8.1 «Licenças até à tese» · —
  - [ ] WL-19 · D7 Arte de IA e fotos: permitidas como média offline (placas de cor, estilos, clips pequenos mascarados), rótulo «Reconstrução · IA», revisão histórica item a item, plano pago; fotos de terceiros só com licença e crédito (5.6); direitos do painel para derivados de IA: perguntar ao dono · em parte substituído por WL-25 (licenças até à tese); aberto, rec. · WL5 «Arte de IA e fotos (D7)» · —
  - [ ] WL-32 · Tempo como 7.ª dimensão: `when` (TimeTag) em cada uso e registo; épocas = paragens em `eras.json`; a pré-visualização de 1700 nunca toca depois de 1 Nov 1755 9h40; luz por época chama/gás (1848-c.1930)/elétrica em tokens · Dev ✅ 30 dez (a dimensão); as regras rec. · WL8.1 «As 7 dimensões» · —
  - [ ] WL-33 · Os registos têm uma só casa, a DH-16 (pasta por dono: app, parede, zona, lugar); a época e o momento nunca são pasta; tudo instalado em janeiro, tiers e R2 depois da PUB (Q-DH16/19/22) · rec. (líder; ele pode vetar) · WL8.1 ronda 4 · —
  - [ ] DH-17 · **Fonte vs exportação, por lugar.** Em `SourceMedia/<Wall>/places/<id>/` uma pasta por tipo: `media/`, `model_3d/`, `photogrammetry/`, `tour_360/`, `video/`, `audio/`. Cada uma traz:
    - os originais e os ficheiros de trabalho (`.blend`, fotogramas, mestres 4096);
    - um `sources.json` com, por ficheiro: url, autor, licença, página, data e hash. É o formato do `credits.json` da Torre.
    - Só o conversor passa ficheiros para `Content/`: o conjunto escolhido, já exportado.
    - **A casa do crédito e da licença na app é o registo de média** (`credit`, `licence`, `review`). O `sources.json` é só a entrada do conversor. Nunca há um `LICENCES.md` à parte.
    - Uma exportação derivada (ex.: `then_1892_aligned`) herda a licença da fonte.
    - rec. · `torre_de_belem/README.md`, `panorama_strategy` §4 · —
- Mockups: Editor 5.1 as it is today (no saved print: the close agent prints it before and after) — new rows only extend it; `domains/wall-life/study/img/v4/e2_photo_premium.jpg` (an AS item meeting the tiles: `world.blend`).
- Owners: `MediaRecord` (Media) · rows 5.1 › «How it was made», «Rights», «Timing», «On the wall» (blend) read-only · 9.2 lines by `MediaRecordDocumentRules : IWallDocumentRules` (family `media`) · data `Apps/<Wall>/Data/media/*.json`.
- Fields (names, types, empties exactly as `record_contract.md` §1): `still`, `fallback`, `make {route, tool, prompt_id, takes, picked}`, `evidence {kind, sure, how}`, `review {by, on, note}`, `tier`, `licence`, `inputRights {scope, clean}`, kinds `flipbook, clip3d, layers, sprite, sound`, `role`, `format`, `timing {in_s, peak_s, out_s, loop}`, `world.blend {feather_cm, grout, palette, frame0}`, `then_now.now` on panorama and video.
- 9.2 checks (warn, never block), §3 of the contract: no credit · moves with no `fallback` · flipbook > 2048 px · clip > 8 s · 2 videos in one use · a reconstruction with no `evidence` · a portal with no `window` region · no `when` · `inputRights.scope: academic` → the academic report line.
- Restrictions: JSON round-trip of every existing record unchanged byte for byte (the 11 LivingRoom + Panorama records); no new settings key; tests are EditMode only (no Unity until close 1: `tools/compile.py` for this slice, the fixtures run at close).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | 5.1 with the new read-only rows on a record from the art (the crack mask), Premium light | img: TestEvidence/rounds/U-MD-RECORD-2/editor_51.jpg | rows in the existing style, names not ids | open |
| 2 | code | the slice compiles with no Unity | run: python tools/compile.py | exit 0 | open |
| 3 | code | every field reads and writes; empties never written; existing records round-trip unchanged | test: MediaRecordContractTests | all pass | open |
| 4 | editor | 5.1 rows show the fields, read-only; one real test per row | test: MediaRecordRowsTests | all pass | open |
| 5 | data | the 9 checks fire on planted records and stay silent on clean ones; never block | test: MediaRecordDocumentRulesTests | all pass | open |
| 6 | settings | no change of this kind | n/a: no visitor choice; no new key | - | open |
| 7 | navigation | no change of this kind | n/a: no page, path or Back changes | - | open |
| 8 | time | `when` stays the only field with years; «no `when`» is a 9.2 warning; `always` = empty list passes | test: MediaRecordDocumentRulesTests | all pass | open |
