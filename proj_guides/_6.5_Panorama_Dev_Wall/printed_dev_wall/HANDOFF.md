# Hand-off: the printed Panorama dev wall (read this first)

Written 2026-12-13 in a planning chat for the project's agents. It is the entry point and links to the details; it does not repeat them.
**Status: drafts.** Nothing here is wired into the app or committed. The Architect decides the round that uses it.

## 0 · In one paragraph
- **What hangs in the living room.** Three printed stretches of the Grande Panorama de Lisboa, at 1:1 scale (A3 sheets, 22 px/cm source, one azulejo ≈ 14.3 cm):
  - **v1-C**: Castelo and Sé, 120 × 114 cm;
  - **v2-A**: Belém, 240 × 114 cm;
  - **v2-B**: Santos and São Bento, 240 × 114 cm.
- **What this folder gives.** Their exact images, their position on the whole panel, and 26 first POIs as draft place files, each with a one-line summary and its 1755 badge. Use them to build the Panorama wall's first working version: markers on the prints, then the fake AR in the Editor.

## 1 · Where everything is
| What | Path | Git |
|---|---|---|
| **This hand-off** + POI set + previews | `proj_guides/_6.5_Panorama_Dev_Wall/printed_dev_wall/` | untracked |
| **Draft data** (26 places, 3 sections, 3 faces) | `…/printed_dev_wall/drafts/` (`places/*.json`, `zones/*.json`, `faces_draft.json`) | untracked |
| How the POIs were chosen and checked, and the 1755 sources | `…/printed_dev_wall/README.md` | untracked |
| The full-wall images and how they were made | `proj_guides/_6.5_Panorama_Dev_Wall/full_wall_images.md` | untracked |
| **Each print exactly as printed** (fake AR of a poster) | `TileStories/Assets/Apps/LivingRoom/Content/PanoramaWall/Faces/face_print_v1_c.png` (2640 × 2508), `face_print_v2_a.png`, `face_print_v2_b.png` (5280 × 2508), 22 px/cm | untracked, LFS |
| The whole wall, rectified (fake AR of the full panel) | `…/Content/PanoramaWall/Tiles/` (7 × 8192 px) + `panorama_overview_16384.png` + `panorama_manifest.json` | untracked, LFS |
| The site's 150 monuments in panel cm | `…/Content/PanoramaWall/panorama_site_hotspots_panelframe.json` | untracked |
| Masters (raw 51,500 × 2,603 px, the same tiles, the scripts) | `TileStories/SourceMedia/Panorama/wall_full/`; face masters in `TileStories/SourceMedia/Panorama/printed_faces/` | ignored |
| The kit made for **v3** (not printed; see §3) | `proj_guides/_6.5_Panorama_Dev_Wall/` (`README.md`, `places/`, `zones/`, `wall.json`) | tracked |

## 2 · The frames (the one thing to get right)
- **Panel cm** (what `position` and region knots store): x right along the whole panel from its west end, y **down** from its top, 0 to 114. Same frame as the `_6.5` kit, `plane w 2393.4, h 114`.
- **Face cm**: the same, from the print's top-left corner. `panel_x = face.x0_cm + face_x` for v2-A and v2-B, which are rectified, so this is exact. For v1-C, which is not rectified, `panel_x = 1919.9 + face_x × 1.0033`, within ±1 cm.
- **Unity**: 1 unit = 1 m. A point at face `(x, y)` cm sits at `(x/100, -y/100, 0)` from the poster's top-left corner, with y flipped.
- **Pixels**: every face image and tile is 22 px/cm, so `px = cm × 22`, y down.

| Face | Panel x0 → x1 (cm) | Printed | Sheets (40 × 28.5 cm) | Image |
|---|---|---|---|---|
| `print_v1_c` | 1919.9 → 2040.2 | 120 × 114 | 3 × 4 | `face_print_v1_c.png` |
| `print_v2_a` | 303.9 → 543.9 | 240 × 114 | 6 × 4 | `face_print_v2_a.png` |
| `print_v2_b` | 894.2 → 1134.2 | 240 × 114 | 6 × 4 | `face_print_v2_b.png` |

**Checked.**
- The prints' positions: template matching on the full wall, score 0.988 and 0.977 for v2-A and v2-B (scale 1.000); 0.83 for v1-C, the unrectified print.
- The face images: equal to the PDFs within 0.34 mm.
- The kit's places: 9 that appear in both sets agree within ±0.3 cm.

## 3 · What changes in the kit
- **Faces and sections.** The kit's 3 sections and faces describe the **v3** zones, which were never printed. Replace them with the 3 in `drafts/` (`castelo_se`, `belem_torre_jeronimos`, `santos_sao_bento`) or merge them. This is the Architect's call.
- **Places.** 10 of the 26 drafts reuse a kit id (the note says "same id … merge"). Ids are stable: merge into the kit's file, do not duplicate.
  - The positions agree within 0.3 cm.
  - The Sé's outline is now the towers only (x 13.6 to 35.5 face cm). The kit's box took the houses beside it.
- **The other kit places.**
  - 2 are printed but not in this set: `palacio_dos_duques_de_aveiro` (v2-B) and `alfandega_das_sete_casas` (v1-C, cut by the edge). Keep them as they are.
  - The other 9 sit on no print. Leave them in place; they are simply not testable in the living room.

## 4 · The 26 draft places
- **Format.** The kit's empty-place form plus first content:
  - `summary`: one EN line, identity only;
  - the 1755 status: `has_status`, `badge_category`, `status_level_key`, and `status_unknown` when unknown;
  - `today`, for the 7 places with a read source;
  - `soon: true`;
  - the outline as one region;
  - an author-only `note` with face cm, sheet, evidence and history.
- **Validation.** All of them validate against `_6.3_M1_Data_Kit/schemas/place.schema.json` and `zone.schema.json` (jsonschema, 0 errors).
- **Coverage.**
  - All 7 categories, all 5 levels, at least 2 level-1 hubs per print.
  - Clusters, tiny targets, long thin shapes, one place cut by a print edge.
  - The previews show them: `print_*_pois.jpg`.
- **1755 badges.** 7 are sourced (destroyed: Conceição Velha; partial: Torre, Jerónimos, Castelo, Sé, São Vicente, São Bento). The other 19 are `unknown_damage` **because nobody looked yet**, not because history says unknown. Research them before content.
- **Not yet written.** Cards, `built`, `lost_in`, the PT summary, media. The kit's Paço da Ribeira (`places/paco_da_ribeira.json`, version 2) is the model of a complete place, but it is not on any print.

## 5 · What the agent needs to know to use the wall now
1. **Texture import is wrong today.**
   - Unity imported the PanoramaWall PNGs with `maxTextureSize: 2048` (the default). The 8192 tiles are therefore down to about 5.5 px/cm, and `wrapU` is Repeat.
   - Set Max Size 8192 (tiles) or 16384 (overview), Wrap Clamp, Compression None or High Quality. The new `Faces/` images need Max Size 8192 too.
2. **Fake AR, per poster.**
   - Use `MockLocalizationProvider`, as the LivingRoom scene does (`wallOffset (0,0,2)` today).
   - Put a quad for one face: scale `(w_cm/100, 1.14)` m, pivot at the top-left, with that face's image.
   - Place the face's POIs from their **face cm**.
   - Use the face images, not the tiles, for the posters: the v1-C print is not rectified, and only its own image matches it exactly.
3. **Keep the textures out of device builds.** They are Editor and dev backdrops (`full_wall_images.md` §5). In a built scene, `Resources` or Addressables they would break the size and memory targets.
4. **Marker sizes.**
   - The LivingRoom's levels (30 / 20 / 15 / 10 / 7 cm) are bigger than the buildings: the Castelo's box is 12 cm tall, an azulejo 14.3 cm.
   - The Panorama needs its own `markers.json`. Suggested, to try on the print at 1 to 2 m (ASSUNÇÃO): 9 / 7 / 6 / 5 / 4 cm.
5. **Categories.**
   - Keep the six plus `squares_landscape`.
   - Fix the LivingRoom's PT labels, which are English for 5 categories.
   - Consider the label "Praças e marcos" for `squares_landscape`, since it also holds crosses and arches.
6. **Site boxes are coarse.** They are the source site's polygons, good for a centre. Check an outline on the face image before using it as a region. The Sé was fixed; the Jerónimos (47 cm) and the Cadaval estate (57 cm) are wide on purpose.

## 6 · Ask the developer (unknowns no file can answer)
- **The layout.** Which prints are up in the living room, and where. Each poster is one face: its pose, and whether two hang side by side.
- **The tracking.** Is there an Immersal map of the posters? The LivingRoom's map `146267` was made for the room's objects. Each face's `map` is empty until one exists.
- **The scale.** A check of the hung prints: measure the 10 cm bar on one sheet and one azulejo (≈ 14.3 cm). Hand assembly can shift sheets by a few mm.
- **The reading.** "v2 centre and left" was read as A (Belém) and B (Santos). Confirm.
- **The scope.** Whether the 19 unresearched badges and the PT summaries are the next content task.
