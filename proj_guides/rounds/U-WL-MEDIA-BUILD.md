# U-WL-MEDIA-BUILD · M · wall life · the media half of the converter: SourceMedia + READY.json → app-ready files + record drafts (v9 round 7)
Size: M
Stage: plan
Base: 0ecc38ed7
Paths: tools/wall_content/media_build.py; tools/wall_content/__init__.py; tools/tests/test_media_build.py; tools/tests/fixtures/media_build/**; proj_guides/rounds/U-WL-MEDIA-BUILD*; TestEvidence/rounds/U-WL-MEDIA-BUILD/*
Model: Opus, medium

Goal: one command turns a wall's delivered art (`TileStories/SourceMedia/<Wall>/…` + its `READY.json`) into the files the app plays and one record draft per file, by the record contract, so the players (U-WL-ELEMENTS) and the records (U-MD-RECORD-2) read real files. `python tools/wall_content/media_build.py --wall Panorama --out <dir> [--check]`.
Replaces: nothing. Time's U-TL-CONVERT (`tools/wall_content_build.py`, places + eras + time, waits for U-TL-SOURCE) imports this module for its media step; it never re-implements it.
Out: no file under `TileStories/Assets/` in this round (Unity is held by U-ONE-SURFACE): the tool writes to `--out`; the first real run into `Apps/<Wall>/Content/Media/<owner>/` + `Data/media/<owner>/` is at close 1 (U-WL-LOOK), by the Unity agent. `tools/wall_content/sources.json` and `tools/wall_sources.py` are U-DATA-LFS's (read only).
Look: `domains/wall-life/_wall-life.md` «Como chega o acabamento» + round 7; contract `domains/media/record_contract.md`. No screen.

## Pack
- Decisions in force:
  - [ ] WL-24 · D9 Vias 1 + 2: código (gémeo) + arte feita fora tocada pelo kit; via 3 (filme) depois de 20 jan · Dev ✅ 30 dez · WL8.1 «Como chega o acabamento» · —
  - [ ] WL-25 · D7 Licenças até à tese: CC BY-SA, vídeo como entrada de fotogrametria, termos «só pessoal» e a nossa Torre permitidos, marcados `inputRights {scope: academic, clean}` e listados pela 9.2 sem bloquear; Google Street View/3D Tiles/Earth Studio fora por razões técnicas; substitui a parte «plano pago / perguntar ao dono» do WL-19 · Dev ✅ 30 dez · WL8.1 «Licenças até à tese» · —
  - [ ] WL-34 · O contrato do registo (14 campos, 9 verificações) em `domains/media/record_contract.md`; dono Média · rec. · WL8.1 ronda 3 · —
  - [ ] DH-16 · **Pasta do lugar = o mesmo caminho nas 3 árvores.** Para a Torre:
    - `Apps/Panorama/Data/places/torre_de_belem.json`: o lugar, o texto e o cartão;
    - `Apps/Panorama/Data/media/places/torre_de_belem/m_torre_de_belem_<n>.json`: um ficheiro por registo, como a U-CARD-MEDIA-DATA construiu. Substitui o `media/<home>.json` único de `_6.0` §3;
    - `Apps/Panorama/Content/Media/places/torre_de_belem/<role>[_<nn>].<ext>`: os binários prontos para a app;
    - `SourceMedia/Panorama/places/torre_de_belem/`: as fontes.
    - O Editor ganha no nó do lugar um botão «Pastas do lugar», que abre as 3.
    - **Alternativa: uma só pasta** `Apps/<Wall>/Places/<id>/` com tudo. Rejeitada: as fontes (vídeo, fotogrametria, `.blend`, equiretangulares mestres) teriam de entrar em `Assets/` e o Unity importava-as; também partia `Data/` ≠ `Content/`, de que vivem o bake, as famílias e o validador.
    - rec. · `_6.0` §3 regra 1 · —
  - [ ] DH-17 · **Fonte vs exportação, por lugar.** Em `SourceMedia/<Wall>/places/<id>/` uma pasta por tipo: `media/`, `model_3d/`, `photogrammetry/`, `tour_360/`, `video/`, `audio/`. Cada uma traz:
    - os originais e os ficheiros de trabalho (`.blend`, fotogramas, mestres 4096);
    - um `sources.json` com, por ficheiro: url, autor, licença, página, data e hash. É o formato do `credits.json` da Torre.
    - Só o conversor passa ficheiros para `Content/`: o conjunto escolhido, já exportado.
    - **A casa do crédito e da licença na app é o registo de média** (`credit`, `licence`, `review`). O `sources.json` é só a entrada do conversor. Nunca há um `LICENCES.md` à parte.
    - Uma exportação derivada (ex.: `then_1892_aligned`) herda a licença da fonte.
    - rec. · `torre_de_belem/README.md`, `panorama_strategy` §4 · —
  - [ ] DH-18 · **Git, LFS e backup.**
    - **Git (texto):** `Data/**`, `tools/wall_content/sources.json` (os hashes das fontes, P6) e os README das fontes.
    - **LFS (binários prontos para a app):** `Content/**`. Juntar a regra `TileStories/**/*.glb lfs` antes do primeiro commit da Torre, e o mesmo para `*.gltf`, `*.ktx2`, `*.webm`, `*.m4a` e `TileStories/Assets/Apps/*/Content/Tracking/*.bytes`.
    - **Só backup, nunca git:** `SourceMedia/**` e os fundos só do Editor (`PanoramaWall`, até DH-12 os mudar para `Dev/`; nessa altura passam para `.gitignore`, não `.git/info/exclude`).
    - **Os números:**
      - LFS em uso hoje: ~54 MB;
      - o GitHub Free dá 10 GiB de armazenamento + 10 GiB de tráfego por mês, e um clone novo descarrega o LFS todo ([GitHub](https://docs.github.com/en/billing/concepts/product-billing/git-lfs));
      - o conjunto escolhido da Torre ≈ 25 MB; uma parede pronta para a app ≈ 150-400 MB (`data.md` §2): cabe;
      - as fontes do Panorama, 2,1 GB, não cabem;
      - o pack do repositório já tem 3,23 GiB.
    - **A regra do backup:** depois de cada fonte nova, `tools/wall_sources.py backup <Wall>` corre `rclone sync` para o destino de P6 e atualiza o `sources.json`. O conversor falha com uma mensagem clara quando falta uma fonte ou o hash mudou.
    - rec. · `panorama_strategy` P6 · —
- Mockups: none (a tool). Delivered inputs to run on: `TileStories/SourceMedia/Panorama/wall/quake/` (crack mask, crack reveal, fire/smoke atlas, roof clip), `…/wall/act1_1700/cutouts/`, `…/wall/engravings/`, `TileStories/SourceMedia/AppData/fx/`, `…/AppData/sound/` (each with `READY.json`; `takes/` folders are never converted).
- Owners: the tool (wall life) · record fields (Media, `record_contract.md`) · folders (DH-16: `Content/Media/<owner>/`, owner = `app` · `wall` · `zones/<id>` · `places/<id>`; AppData has no `app/` prefix in Data, DH-02/03).
- What it does per `kind` (only the delivered kinds; the others say «not yet» and exit 0):
  - picture / mask / plate: copy at ≤ 2048 px long side (masks keep their registration, `format.registration` passed through); PNG with alpha, JPG without; Unity compresses to ASTC on import (no ASTC encoder here);
  - flipbook: frames → one atlas ≤ 2048 px, `format {frames, fps, cols, rows, alpha}` written;
  - engraving: the cobalt LUT (one LUT file, `tools/wall_content/cobalt_lut.png`, made once from the panel's palette), never style transfer;
  - clip3d / model: glTF → GLB; meshopt via `npx gltfpack` when present, else copied with a «not optimised» note; ≤ 100 nodes checked;
  - sound: WAV/MP3 → Vorbis `.ogg` via the `imageio-ffmpeg` binary (pip) when present, else copied with a note;
  - video (none delivered yet): stacked-alpha ≤ 720p, same ffmpeg; written, tested on a 1 s fixture.
  - every output: `sha256`, `bytes`, and a record draft `m_<owner>_<role>_<nn>.json` carrying the READY fields by the contract names (`kind, role, when, licence, inputRights, evidence, fallback, make, format, timing, tier`), `file` = the Content path, `still` = the first frame / the picture.
- Restrictions: running twice = zero differences; never deletes; a READY entry with no `when` → a warning line, still converted with `when: []`; nothing installed globally (pip/npx only); no key used; output names snake_case; a file over its limit (atlas > 2048, clip > 8 s) → a warning, never a silent resize of a mask.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | no change of this kind | n/a: a tool; the look lives in the art and the kit tokens | - | open |
| 2 | code | per kind: atlas maths, LUT, record draft fields, idempotence, the no-`when` warning, the over-limit warning | test: tools/tests/test_media_build.py | all pass | open |
| 3 | code | a dry run over the real Panorama + AppData sources writes nothing and lists every output with its owner folder | run: python tools/wall_content/media_build.py --wall Panorama --check | exit 0, one line per output | open |
| 4 | editor | no change of this kind | n/a: the Editor's import row is U-WL-EDITOR-0 | - | open |
| 5 | data | a full run to a scratch folder: the outputs + record drafts, and a list with sizes vs the ≈ 45 MB day budget | file: TestEvidence/rounds/U-WL-MEDIA-BUILD/outputs.txt | every delivered file, records valid by the contract | open |
| 6 | settings | no change of this kind | n/a: no visitor choice | - | open |
| 7 | navigation | no change of this kind | n/a: no page, path or Back changes | - | open |
| 8 | time | every record draft carries the READY `when` unchanged; empty ones listed | file: TestEvidence/rounds/U-WL-MEDIA-BUILD/when.txt | 0 changed, empties named | open |
