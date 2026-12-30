# All the Panorama's POIs, and placing them from 4 hand-checked points

Written 2026-12-14 in a planning chat. These are drafts for framework tests (hierarchy, categories, labels, LOD, clusters), not content. The Architect decides the round that uses them.
Context: `../HANDOFF.md` (the prints, the frames, the face images).

## 1 · The strategy: place the poster, not each POI
Every POI already has its exact position **on its poster** (face cm). What is unknown is **where each poster is** in the Immersal map or Unity world.

- **Place 3 or more known points by hand per poster.** Best: the 4 corners of the printed image.
- **Fit the poster's pose:** position, rotation, and a scale check.
- **Every POI on that poster follows.** No per-POI interpolation, nothing re-typed.

**Why corners, not 4 POIs.** Simulated, with three random poster poses and 5 mm of error on each hand-placed point (`wall_anchor_fit.py`):

| Anchors | Mean / max error over all POIs |
|---|---|
| **4 corners** | **0.14 to 0.29 / 0.26 to 0.46 cm** |
| 4 POIs nearest the corners | 0.46 to 0.68 / 0.91 to 1.43 cm |
| 4 corners + 2 POI check points | 0.24 to 0.50 / 0.35 to 0.62 cm |

The POIs on v2-A and v1-C all sit in the upper half (the river is below), so POI-only anchors leave the vertical poorly fixed. The corners span the whole poster and are exactly known. Use 2 POIs as **check points**: their residuals show a bad tap or a shifted sheet.

**How it fits the framework.**
- Places keep `position` in **panel cm**, as the schema and `WallFaceRule` expect.
- `WallFaceRule.Position` already turns panel cm into metres in a face's chain frame (top-left = origin, x along, y = -down, z = 0). That is `face_local_m` in the data.
- **The missing piece is in the code: the pose of each chain in the map.** `wall.json › tracking` says "no maps yet", and `WallFace` has `map` but no pose. The fit's `pose` (top-left position, rotation quaternion, normal, scale) is what that slot would hold.
- **Recommendation for the Architect:** store one pose per face, e.g. `WallFace.map_pose {position, rotation}`. Then `world = pose ∘ WallFaceRule.Position(panel cm)`.
- **Old format.** The fit also writes `world` xyz per POI, for testing with the LivingRoom's older 3D positions. That copy is derived: re-fit, never hand-edit.
- **`position_verified`.** The schema's field already exists. Set it true on the POIs used as check points once they pass.

## 2 · How to do it (per poster)
1. **Fill a template.** Copy `anchors_<face>.template.json` and fill x, y, z in metres for the 4 corners and the 2 check points.
   - **Editor:** drop a marker on each point over the Immersal map's point cloud and read its position. Corners are easiest where the point cloud shows the poster's edge.
   - **Phone:** tap each point in AR (a raycast on the wall plane) and log the hit in map space. This is more precise than the point cloud if the poster's plane is detected.
2. **Run the fit:** `python wall_anchor_fit.py panorama_all_pois.json anchors_print_v2_a.json -o fitted_print_v2_a.json` (Python 3 + numpy).
3. **Read the checks.**
   - `rms_cm` under about 1 cm and `scale` within 0.98 to 1.02: good.
   - A large residual on one point: re-tap that point.
   - A scale off on every point: the print or the map is off. Measure the 10 cm bar on a sheet.
4. **Check the print itself (optional, no map needed).** Use `"mode": "poster"` with tape measures in cm from the poster's top-left corner. It reports `scale_x`, `scale_y` and shear for the whole print, and flags a shifted sheet: simulated, a 1.5 % print error was found as 1.0159 / 1.015, and an 8 mm sheet shift showed as the largest residual.

## 3 · The data: `panorama_all_pois.json` (+ `.csv`)
**What it holds.**
- All **150** monuments of the source site: 62 on the prints (52 whole, 10 cut by an edge) and 88 elsewhere on the wall.
  - v2-A: 14
  - v2-B: 34
  - v1-C: 14
- **Ids are stable.** The kit's 21 and the drafts' 26 ids are kept; the rest are slugs. The two Forte de S. João are `forte_de_sao_joao` (Terreiro do Paço, the kit's) and `forte_de_sao_joao_junqueira`.

| Field | What, and why it helps testing |
|---|---|
| `id`, `site_id`, `name_pt`, `name_en`, `name_en_status` | Label tests. `name_en` is a mechanical draft for 133 places, checked for 17 |
| `category`, `site_category` | The 7 wall categories, mapped from the site's 5 (§4) |
| `level`, `level_key`, `level_why` | **3 levels**: 10 / 51 / 89. Level 1 = the plan's 10 heroes on the panel + São Bento; level 2 = a major church or convent, a royal or military landmark, or a building ≥ 500 cm²; level 3 = the rest (ASSUNÇÃO: a rule, not a judgement) |
| `badge_1755`, `badge_evidence` | 8 sourced (destroyed: Paço da Ribeira, Conceição Velha; partial: Torre, Jerónimos, Castelo, Sé, São Vicente, São Bento); 142 `unknown_damage` = TO RESEARCH |
| `panel_cm` {cx, cy, x0, y0, x1, y1, w, h}, `polygon_panel_cm` | The wall position (what a place stores) and its outline |
| `face`, `on_print`, `face_cm`, `face_local_m` {x, y, z}, `sheet` | On a print: position on the poster (cm), in the face's own metres, and the A3 sheet (L row-C column) |
| `size_class` | tiny (21) / small / medium / large: marker size and LOD tests |
| `cluster`, `nearest_cm`, `neighbours_20cm`, `overlaps` | 16 clusters (centres < 12 cm apart), 87 places whose boxes overlap another: displacement and clustering tests |
| `test_tags` | hub, tiny, long_thin, cluster, overlap, edge_cut, long_label (> 40 chars: 36), badge_sourced, anchor |
| `anchor_for` | The 4 POIs nearest each poster's corners: the templates' check points |
| `in_kit`, `in_drafts` | Merge, don't duplicate: the kit's `places/` and `printed_dev_wall/drafts/` |

**Per-print test coverage.**

| Print | POIs | Clusters | Tiny | Overlapping | Cut by the edge | Long labels |
|---|---|---|---|---|---|---|
| v2-A | 14 | 0 | 3 | 10 | 1 | 5 |
| v2-B | 34 | 6 | 5 | 20 | 3 | 13 |
| v1-C | 14 | 1 | 0 | 7 | 6 | 1 |

v2-B is the density and LOD test bed; v1-C holds the heroes and the edge cases.

## 4 · Category mapping (from the site's polygon colour)
| Site category | Wall category |
|---|---|
| Civil (orange, 54) | `royal_government` for Paço da Ribeira, Paço Real de Alcântara, Passadiço Real, Tribunal da Vedoria, Limoeiro, Casa do Governador da Torre; `economic` for the Armazéns da Companhia Geral and the Casa das Carnes; else `residential` |
| Religiosa (purple, 62) | `religious` |
| Militar (green, 14) | `military` |
| Equipamentos (brown, 13) | `economic` for the Alfândega, the Mercado da Ribeira, the two Tercenas, the Moinho de Maré; else `infrastructure` (fountains, bridges, Alcaçarias) |
| Outros (black, 7) | `squares_landscape` (squares, crosses, arches); the Ribeira das Naus goes to `military`, as the LivingRoom already has it (the royal shipyard) |

Totals: religious 62, residential 46, military 15, infrastructure 8, economic 7, royal_government 6, squares_landscape 6.

## 5 · Limits
- **Positions are the site's polygon boxes.** They are good centres but coarse outlines. Only the Sé's was fixed by eye.
- **Levels and categories are rules.** Change a POI's value; never rename its id.
- **The 133 mechanical EN names need review before anyone reads them.**
- **142 badges are unresearched**, not historically unknown.

## 6 · Files
| File | What |
|---|---|
| `panorama_all_pois.json` / `.csv` | The data (§3); the CSV uses `;` with decimal commas, UTF-8 BOM |
| `wall_anchor_fit.py` | The fit: `world` mode (pose + every POI's xyz) and `poster` mode (print check) |
| `anchors_print_v2_a/_v2_b/_v1_c.template.json` | Fill-in templates: 4 corners + 2 POI check points |
| `check_print_*.jpg` | Every POI on each poster (box in the category colour, dot sized by level) and the anchors |
| `tools/build_all_pois.py` | Rebuilds the data from the masters (cloud-side paths) |
