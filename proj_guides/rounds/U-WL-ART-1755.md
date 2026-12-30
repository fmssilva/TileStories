# U-WL-ART-1755 · M · wall life · the art of the 1755 day, by the cheap ladder (v8.1 round 6)
Size: M
Stage: build (go 30 Dez)
Base: da7c44bb9
Paths: TileStories/SourceMedia/Panorama/wall/**; TileStories/SourceMedia/AppData/**; proj_guides/_4.2_TileStories_Lab/hero/**; proj_guides/domains/wall-life/study/img/**; tools/wall_content/sources.json; proj_guides/rounds/U-WL-ART-1755*; TestEvidence/rounds/U-WL-ART-1755/*

What: the day's art through twin → draft → contact sheet on the wall → his pick → final at phone size (`study/swarm/pipelines.md`), one agent per kind, each writing its `READY.json`. Sources outside Assets (`SourceMedia/`, git-ignored, hashed by `wall_sources.py`); no record is written here before U-WL-DOCS-2's contract, every file is born with its `when`, `make`, `evidence`, `inputRights`.
- **First, for U-WL-SLICE-QUAKE (by 2 Jan):** the crack mask (H2c), one fire/smoke flipbook (3 takes for D10: a CC0 remapped, b Mantaflow posterised 12 fps + brush, c AI-painted fire; contact sheet `hero/F1/contact.png`), the roof clip `hero/H2/roofline_fall.glb` checked at ≤ 100 nodes.
- Then, by act and at the level of the picked BF: 1700 plates, live panels (wave, quay), camera-ready layers (boat, figures), cutouts (people and boats of the panel), crowds, light atlases, models (the statue's horse, cart, hull: his free Meshy first, T/A pose, then fal), sounds (Lab + CC0, ElevenLabs 5-6 s), 4-6 PD engravings (`when` 1755-1757, low confidence) with the science beside them (Baptista et al. 2019/2022, high confidence).
- `COSTS.json` row before every paid call; a ceiling of $10 a month per provider; estimate $8-12 for the round.
- Academic-only inputs (CC BY-SA, the Torre model) carry `inputRights {scope: academic, clean: "<path>"}`.
- Look: the BF picks are the target; the v4 sheet is the floor; engravings go cobalt by the converter's LUT, never by style transfer.
Why: `_wall-life.md` v8.1 round 6 (D9 routes 1+2, D10 fire inside the quake, P2 Meshy free first).

| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | the D10 fire sheet: 3 takes on the wall crop, beside dev04 and BF-2 | img: proj_guides/_4.2_TileStories_Lab/hero/F1/contact.png | 3 takes, same frame | |
| 2 | design | one contact sheet per act on the wall crop (drafts), then the finals of his picks | img: TestEvidence/rounds/U-WL-ART-1755/act1_1700.jpg, TestEvidence/rounds/U-WL-ART-1755/act2_quake.jpg, TestEvidence/rounds/U-WL-ART-1755/act3_rebuild.jpg | 1 sheet per act | |
| 3 | code | no change of this kind | n/a: no Unity code; generation scripts stay in hero/scripts | - | |
| 4 | editor | no change of this kind | n/a: import rows are U-WL-EDITOR-0 | - | |
| 5 | data | every delivered file has a READY.json entry (kind, when, make, evidence, inputRights, size) and its hash in the source index | run: python tools/wall_sources.py check | exit 0 | |
| 6 | data | spend logged before each paid call | file: proj_guides/_4.2_TileStories_Lab/hero/COSTS.json | rows for every call, total ≤ $12 | |
| 7 | settings | no change of this kind | n/a: no visitor choice | - | |
| 8 | navigation | no change of this kind | n/a: no page, path or Back changes | - | |
| 9 | time | each file's `when` fits its act (c.1700 · 1 Nov 1755 · 1756-1775 · today); engravings 1755-1757 | file: TestEvidence/rounds/U-WL-ART-1755/when_list.txt | one line per file, no empty `when` | |

Needs the developer: picks on each contact sheet (D10 first, with the slice); his free Meshy models in T/A pose.
Not in this round: conversion to ASTC/atlas/meshopt (U-TL-CONVERT), records in `Data/media/` (U-MD-RECORD-2 + the converter), the 1755 film (after 20 Jan).

## Go (30 Dez, Architect)
Plan accepted as written. Build the slice pieces first (crack mask, the 3 fire-sheet takes for D10 on `hero/F1/contact.png`, roof clip check) by 2 Jan, then the acts in order. Paid calls within the pack budget, each with its COSTS row first; stop and report at $6 spent in this round.
