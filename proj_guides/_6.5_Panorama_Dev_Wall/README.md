# 6.5 · The Panorama dev wall: the content kit

The development wall is the Panorama itself. The developer prints three real zones of the Grande Panorama de Lisboa at 1:1 (22 px/cm, the panel 114 cm tall, one tile about 14.25 cm). They become `Apps/Panorama`'s first three sections, so what is placed on them is final (`_6.0` "The development wall is the Panorama itself").

This kit holds:
- the three sections and their frames;
- 20 empty places spread over them, for testing the whole app;
- one complete place, the Paço da Ribeira, ported from the Lab's reference card;
- a draft `wall.json`;
- the previews.

Everything follows the M1 data kit (`_6.3_M1_Data_Kit`: `files.md`, `schemas/`, the canonical writer's rules).

**Sources (read only):** `TileStories/SourceMedia/Panorama/wall_photos/`:
- the rectified crops `tilestories_v3_zona{1,2,3}_x…cm_px….png`;
- the overview strip `tilestories_overview_L6_12875x651.png`;
- `TileStories_impressao/v3/`: the three A3 PDFs, `TileStories_v3_monumentos_por_zona.csv` and `make_a3_v3.py`.

They moved there from `Downloads/` on 2026-11-30.

---

## 1 · The files

| File | What it is |
|---|---|
| `places.csv` | The 21 places, one row each: the id, the CSV id, the PT name (as given) and an EN name, the print zone and its section, the category, a suggested level, empty or complete, the box and centre in **section-local cm** (as the CSV), "partial", the same x values in the **panel frame**, and the x values in the **strip frame** (the source file names' frame). `;`-separated, decimal commas, UTF-8 with BOM, like the source CSV. |
| `places/<id>.json` | One place each, family `place`, canonical form.<br>- **The 20 empty places (version 1):** `name`, `category`, `hierarchy_level_key`, `position`, one `regions` outline (the CSV box), the EN name in `search_keywords`, `soon: true`, and an author-only `note` holding the section-local values. The card is empty, so it is absent: a missing field is at its default.<br>- **`paco_da_ribeira.json` (version 2):** see §4. |
| `fallback_v1/places/paco_da_ribeira.json` | The same Paço at version 1: per-language lists, with the **Expert** words kept. It lets an M1 importer that only knows version 1 load it. The Fun words are lost there. |
| `zones/<section>.json` | The three sections as framework zones (3.2, `kind: section`): `comercio_castelo_alfama`, `belem`, `santos_madragoa_cotovia`. Each holds its name EN/PT and its rectangle in the panel frame. |
| `zones/zone_<n>_places.jpg` | The preview of each print zone at 1/4 scale (5.5 px/cm), with the chosen places as boxes in their category colours. Zone 1 also shows the Paço's parts. |
| `wall.json` | The draft wall:<br>- `wall_id: panorama` and `wall_name` "Grande Panorama de Lisboa", with `name` EN/PT;<br>- `languages: [en, pt]`;<br>- `plane` (cm, the panel frame);<br>- `sections_count`, `zone_order`, and `place_order` (west to east);<br>- `faces`: one per print zone, with its width and height, its frame, its print and source, and `on_the_u: unknown`;<br>- `tracking` (no maps yet). |
| `wall_preview.jpg` | The whole panel (from the overview strip, 1/8 of full resolution), with the three sections and the 21 places on it. |
| `media/pois/paco_da_ribeira.json` | The Paço's media records (family `media`, home `pois/paco_da_ribeira`). The kit's rule is that a place's media records live in its media home, never in the place file. |
| `media_needed.csv` | Every file the Paço needs, with its path in the Lab and its status: copy as is / draft / **remake**. It also lists the tour's 48 voice lines (step × language × audience) and their rendered file, or "NOT RENDERED". |
| `tools/make_zone_images.py` | Rebuilds each zone image at 22 px/cm, losslessly, from its crop: the rectification of `v2/rectify.py`, cropped to the print's range. Its output stays outside the kit (see §2). |
| `tools/stitch_pdf.py`, `tools/pdfjpeg.py` | The check: each zone rebuilt from its printed PDF (the sheets' cells without bleed, by the script's geometry), plus the seam measures. `pdfjpeg.py` reads the PDFs' page JPEGs in pure Python, because neither PyMuPDF nor pdf2image is installed. |
| `tools/build_kit.py`, `tools/paco_content.py` | `build_kit.py` writes every file above from the CSV, the frames and the Paço's port. `paco_content.py` is the Lab's content as data, ported by hand with its sources named. |
| `tools/section_frames.json` | The frames: section-local cm → strip cm (every cm), each section's panel start, and the panel frame along the whole strip. |
| `tools/validate.py` | Checks the JSON against the M1 kit's schemas, plus: id = file name, `place_order` complete, every position inside a section. |

**Rebuild:**
```
python tools/make_zone_images.py <out_dir>    # Anaconda base Python (numpy, scipy, Pillow); writes zone_<n>.png + xmap_<n>.json
python tools/build_kit.py <out_dir>           # the kit's files and previews
python tools/validate.py                      # needs jsonschema
```

---

## 2 · The three sections, their frames and the zone images

**Three frames, one place each:**
- **Section-local cm** is the print's frame and the CSV's: x to the right from the print's left edge, y down from the panel's top. It is exact.
- **The panel frame** is real cm along the whole photographed panel, rectified by the same rule as `rectify.py` (the panel is 114 cm tall in every column) and measured on the overview. Each section's start in it is **fixed here as the convention**: 1707.7 for zone 1, 212.2 for zone 2, 1003.0 for zone 3. So `panel_x = start + local_x`, exactly.
  - The check: the overview's frame gives the three printed widths as 359.8, 279.9 and 319.9 cm, against 360, 280 and 320.
  - The panel measures **2393 cm** in this frame. That is an estimate; see the questions.
- **The strip frame** is the source file names' frame: full-resolution px / 22.92. It is **not real cm**. The crops show the panel at 20.2 to 22.5 px per real cm, so 1 strip cm is 1.07 to 1.13 real cm.
  - The simple sum "crop start + print offset + local x" is therefore wrong, by up to about 30 cm at a zone's end.
  - `places.csv` gives the true strip x, mapped through the rectification.

| Print zone | Section id | Size (cm) | Columns × rows | Offset in the crop | Strip x (cm) | Panel x (cm) |
|---|---|---|---|---|---|---|
| 1 Praça do Comércio / Castelo / Alfama | `comercio_castelo_alfama` | 360 × 114 | 9 × 4 | 10 | 1589.7 → 1939.7 | 1707.7 → 2067.7 |
| 2 Belém | `belem` | 280 × 114 | 7 × 4 | 20 | 187.6 → 440.2 | 212.2 → 492.2 |
| 3 Santos / Madragoa / Cotovia | `santos_madragoa_cotovia` | 320 × 114 | 8 × 4 | 66 | 912.4 → 1217.2 | 1003.0 → 1323.0 |

**Places store the panel frame** (`position`, the region knots). Their section is derived from the zones' rectangles, as `files.md` §7 says ("its section: derived, never stored"). A face's own frame is the panel frame shifted by its `panel_x0_cm` (`wall.json › faces[].frame`).

**The zone images.**
- **Built from the crops, as the coordinator asked.** `make_zone_images.py` rebuilds each zone at 22 px/cm, PNG, lossless:

  | Zone | Size (px) | File size |
  |---|---|---|
  | 1 | 7920 × 2508 | 38.8 MB |
  | 2 | 6160 × 2508 | 28.1 MB |
  | 3 | 7040 × 2508 | 33.3 MB |

- **They are not in the kit** (the coordinator: no big PNGs here). Regenerate them where they are needed (§5); the kit keeps only the previews.
- **The check against the printed PDFs.** Each PDF was rebuilt sheet by sheet (`stitch_pdf.py`: cells without bleed, DPI 150, cell 40 × 28.5 cm, margins 1.0 / 0.6 cm, bleed 0.2 cm) and compared:
  - the mean difference is 0.47 to 0.59 grey levels;
  - the best shift is 0, 0.

  So the rebuilt images are the print, without the JPEG and the 150 DPI resampling.
- **The seams.** They are continuous:
  - The difference across a vertical seam (adjacent columns) is 6.4 to 12.7, against 8.6 to 10.8 inside a cell.
  - Three seams measure higher: zone 1 at 120 cm (52.5), zone 2 at 80 cm (31.6), and the horizontal seams (28 to 47, against 25 to 31 inside). The continuous rebuild shows the same values at the same places, so they come from the content, not from the sheets. The horizontal seams fall every 28.5 cm, exactly 2 tiles, so they lie on grout lines.
- **The CSV boxes match the painting** in all three previews, a second check of the frame: for example the Torre de Belém, the Jerónimos and the Sé.

---

## 3 · The 20 empty places

They come from the CSV's 73 monuments: about 7 per zone, spread along each zone and of varied kinds. Every place is a point: a building, or, for `squares_landscape`, an open space. No area was chosen, so there are no area zones. The three `zones/*.json` are the sections only.

| Zone | Id | Name (PT, as given) | Category | Level* |
|---|---|---|---|---|
| 1 | `forte_de_sao_joao` | Forte de S. João (Terreiro do Paço) | military | 2 |
| 1 | `chafariz_de_apolo` | Chafariz de Apolo | infrastructure | 3 |
| 1 | `tribunal_da_vedoria` | Tribunal da Vedoria | royal_government | 3 |
| 1 | `castelo_de_sao_jorge` | Castelo de S. Jorge e Paço da Alcáçova | military | 1 |
| 1 | `se_de_lisboa` | Sé | religious | 1 |
| 1 | `terreiro_do_trigo` | Terreiro do Trigo | squares_landscape | 2 |
| 1 | `alfandega_das_sete_casas` | Alfândega das Sete Casas | economic | 2 |
| 2 | `convento_de_sao_jose_de_ribamar` | Convento de São José de Ribamar (partial) | religious | 2 |
| 2 | `ponte_do_ribeiro_de_alges` | Ponte do Ribeiro de Algés | infrastructure | 3 |
| 2 | `torre_de_belem` | Torre de S. Vicente (ou de Belém) | military | 1 |
| 2 | `quinta_do_duque_de_cadaval` | Quinta do Duque de Cadaval (Pedrouços) | residential | 2 |
| 2 | `convento_do_bom_sucesso` | Convento de N. Sra. do Bom Sucesso | religious | 2 |
| 2 | `mosteiro_dos_jeronimos` | Mosteiro de Santa Maria de Belém (Jerónimos) | religious | 1 |
| 3 | `palacio_dos_duques_de_aveiro` | Palácio dos Duques de Aveiro | residential | 2 |
| 3 | `mosteiro_de_sao_bento_da_saude` | Mosteiro de São Bento da Saúde | religious | 1 |
| 3 | `noviciado_da_cotovia` | Noviciado da Cotovia | religious | 2 |
| 3 | `baluarte_da_porta_do_po` | Baluarte da Porta do Pó | military | 2 |
| 3 | `casas_de_salvador_correia_de_sa` | Casas de Salvador Correia de Sá e Benevides | residential | 3 |
| 3 | `armazens_da_companhia_geral_do_comercio` | Armazéns da Junta da Comp.ª Geral do Comércio | economic | 2 |
| 3 | `palacio_dos_sousa_calhariz` | Palácio dos Sousa (Calhariz) | residential | 3 |

\*The levels are suggestions for the marker LOD and clustering tests.

**The mix:** religious 6, residential 5, military 4, economic 2, infrastructure 2, royal_government 1 (+ the Paço), squares_landscape 1.

**Clusters for the displacement tests:**
- the Castelo and the Sé (zone 1);
- the Terreiro do Trigo and the Alfândega (zone 1);
- the Torre de Belém and the Quinta do Duque de Cadaval (zone 2).

**Categories:**
- **The framework's six:** `royal_government`, `religious`, `military`, `residential`, `economic`, `infrastructure`.
- **The Architect's seventh, `squares_landscape`** ("Squares & landscape" / "Praças e paisagem"), only for open-space points. The Panorama's `markers.json` must declare it in `category_styles`; the previews draw it green (120, 200, 120).
- **Areas are zones, not places:** parishes, neighbourhoods, hills and the river strip.
- **The source:** the Lisboa em Azulejo site is cited as a source only; no text is taken from it.

**Ids** are slugs of the name, with underscores, because the kit's `Id` pattern is `^[a-z0-9][a-z0-9_]*$`. So the Paço's file is `paco_da_ribeira.json`, not `paco-da-ribeira.json`. Ids are stable: never rename them.

---

## 4 · The complete place: the Paço da Ribeira

**Where it is.** It is CSV id 18, in zone 1, with the box x 0 to 202.3 and y 6.5 to 96.7, flagged "partial": the palace continues west of the print. Its domed corner tower, the Torreão, is inside the print at x 5 to 60.

### Ported from the Lab

Read 2026-11-30, at version 2: content words are Language × Audience cells (`en|expert`, `en|fun`, `pt|expert`, `pt|fun`), and a T word is written into both audiences. `name` and `summary` stay plain strings (identity fields, as in `undo_and_io.md`).

- **Identity** (`world/places.js`, `ribeira_palace`):
  - the name (`Paço da Ribeira`; EN "The Ribeira Palace" in the keywords) and its summary;
  - its keywords in EN and PT;
  - its categories: `royal_government`, also `economic` (the Lab's `category_1` / `category_5`);
  - `level_1`;
  - its condition: `destroyed` (the Lab's "lost");
  - `today`: gone; Praça do Comércio; 38.7075, -9.13639; wikidata `Q999002` (as in the Lab: verify);
  - `built` 1500, 1580 and `lost_in` 1755;
  - `facts`: the people `pe_manuel`, `pe_philip` and `pe_terzi`, the styles, the functions and the motifs; these are term ids, which the Panorama's `terms.json` must define;
  - `interests`;
  - three `learn_more` links.
- **The card** (`core/content.js` `D.poi.card` + `KWORDS`, `card/hero.js`), 11 blocks in the Lab's order (Audio Guide second), with field keys as in the LivingRoom's `painting.json`:

  | Key | Kind | Content |
  |---|---|---|
  | `block_1` | header | The hero: eyebrow, title, `image` paco_hero, `image_2` paco_gallery_2, `image_then` paco_before_1755, focus |
  | `block_2` | quick_facts | Royal home for: about 250 years · Lost: 1 November 1755 |
  | `block_3` | audio_guide | Three chapters |
  | `block_4` | inline, `pt6` | The opera house fact and its back |
  | `block_5` | story | Kind history, sure high, its hook and end per audience, its source; its page = the Lab's 11 story rows (r1-r11), flattened into 17 elements. Each element keeps its row, its pattern, its style and its beat (part, length, when). |
  | `block_6` | before_after | paco_before_1755 / h7_act4_today, with its labels |
  | `block_7` | gallery | Four pictures and the caption |
  | `block_8` | model_3d | azulejo_arch, yaw 30, on the wall |
  | `block_9` | panorama_360 | tiled_room_360 |
  | `block_10` | knowledge_check | Three questions with why lines |
  | `block_11` | practical_info | Three rows with icons, the open row |

  Asset fields hold `media:<id>` references, the M2 form, not Resources paths.
- **The tour** (`guide/tour.js`, `guidance/catalog.js`, `guide/dock.js`, `core/words.js`):
  - 12 steps, g0 to g10 plus g7x, with their refs re-pointed to `block:block_N` / `row:rN`, requests, reminders, tags and on-the-wall cues;
  - 6 quiz questions and 1 guess;
  - the Don't-say-it word in EN and PT;
  - a find;
  - one joke;
  - 4 suggested questions.

  The find now points at the part `torreao`: in the Lab, the Torreão was a stand-in point with its own card.
- **The regions:** the CSV outline, plus the Lab's named parts with their names, roles and facts: `palace`, `quay`, `tile`, `roofline`, `river`, `palace_front`, and a new `torreao`.
  - The positions are new: placed by eye on zone 1 and marked `verified: false`. Check them in the Editor (`zones/zone_1_places.jpg` shows them).
- **On the wall** (rp1-rp6): the Lab's six uses, with `placement.part` → `anchor` and the cue `step` → `tour_step`.

### A finding: the Lab's wall is another stretch of the panel

- **The match.** The Lab's wall picture (`lab_src/assets/wall/lisbon_1755.jpg`, plane 640 × 441.5 units at 3.8 units per cm) matches **zone 3, local x 205 to 375 cm**, with a score of 0.90 and a scale within 1 % of the Lab's 3.8.
- **So the Lab's "Ribeira Palace" stands on Santos.** Its marker sits at about zone-3 (310, 92), on the Armazéns da Junta do Comércio by the river, not on the real Paço. The Lab's other stand-in places (the Twin-tower church, the Domed church, …) are in that stretch too, mostly beyond the print's end at 320 cm.
- **What ports as is:** the card's words, the pictures, the 3D stand-in, the 360 and the tour.
- **What does not:**
  - every **wall-bound** file fitted to the Lab's wall: H3's depth layers, H4's living quay and its still, H6's colour repaint (and H6's door patch and H7's act 3, which this card does not use);
  - the Lab's part positions;
  - the wall scene `quake1755` (tour step g7).

  These must be **remade on zone 1**. rp3, rp4 and rp6 keep their records, marked for remaking (`media_needed.csv`).

### The media it needs

The Lab's file names, under `proj_guides/_4.2_TileStories_Lab/`:

| Id | Lab file | Use |
|---|---|---|
| paco_hero | `lab_src/assets/paco_hero.jpg` | Header, story r11 poster |
| paco_gallery_1 | `lab_src/assets/paco_gallery_1.jpg` | Gallery, story r10 |
| paco_gallery_2 | `lab_src/assets/paco_gallery_2.jpg` | Header image_2, Gallery, r10 |
| paco_gallery_3 | `lab_src/assets/paco_gallery_3.jpg` | Story picture, r1, r10, Gallery |
| paco_before_1755 | `lab_src/assets/paco_before_1755.jpg` | Header then, Before/After, r6, Gallery |
| h7_act4_today | `hero/H7/act4_today_halun_9656.jpg` | Before/After, r6 (draft, CC BY 4.0) |
| azulejo_arch (+ `_still`) | `lab_src/assets/media/azulejo_arch.glb`, `lab_src/assets/azulejo_arch_still.png` | 3D Model, rp1 (a stand-in, not the palace) |
| tiled_room_360 | `lab_src/assets/media/tiled_room_360.jpg` | 360 (a sample, not the palace) |
| h3_palace_layers | `hero/H3/layer_0..3_*.png`, `grout_overlay.png` | rp4: **remake** |
| h4_quay_living (+ still) | `hero/H4/quay_living_draft_stacked.mp4`, `quay_living_draft_first.png` | rp3: **remake** |
| h6_palace_colour | `hero/H6/takes/colour_take2.jpg` | rp6: **remake** |

**Voice:**
- 44 of the tour's 48 lines are rendered in `voicebench/out/azure-ryan-duarte/` (hash names, found by text in `set.json`).
- **g3 is not rendered** in its 4 versions: the set holds an older, longer g3.
- The story rows read by g4 and g7 are covered.

---

## 5 · How M1 / M3 import it into `Apps/Panorama/Data/`

1. **M1 (the data split, skeleton first):**
   - Copy `wall.json` and `places/*.json` into `Apps/Panorama/Data/` (`places/` as is). Copy `zones/*.json` only (not the `.jpg`).
   - Until the Panorama's own files exist, the wall also needs a `markers.json` (the LivingRoom's six `category_styles` + `squares_landscape`, the levels, the badge scale with `destroyed`), a `card.json` and a `terms.json` (the Paço's term ids).
   - Load through the M1 reader:
     - the 20 empty places are version 1;
     - the Paço is version 2. Use `fallback_v1/` while `Current` is 1 (README Q1 of the M1 kit), and the v2 file once M2 turns the cells on.
   - The canonical writer would drop `languages` (equal to the default) on its first save. That is harmless.
2. **M2 (media homes):**
   - Copy `media/pois/paco_da_ribeira.json` to `Data/media/pois/`, and the files in `media_needed.csv` ("copy as is") to `Content/Media/pois/paco_da_ribeira/`.
   - The `media:<id>` references in the card then resolve.
3. **M3 (the wall: faces, sections, the tiled wall copy):**
   - `position` and the region knots are cm in the panel frame (`plane.cm_per_unit: 1`). M3 maps them to the world through each face: on the dev wall, three flat prints, each with its own origin; at the museum, the U.
   - The sections are `zones/*.json`, in the panel frame.
   - The tiled wall copy of each section is `make_zone_images.py`'s `zone_<n>.png`, 22 px/cm. Generate it into `Apps/Panorama/Content/` (LFS) when M3 needs it.
   - The Paço's wall-bound media and the `quake1755` scene are remade on zone 1 there.
4. **Check with `tools/validate.py`.**
   - Everything passes except 7 errors per Paço file, all in `on_wall`. The draft `EffectUse` schema lags the Lab:
     - it has no cues `view` / `moment` (it knows only `button` / `tour_step` / `time`);
     - it has no `placement.height_cm`;
     - its `points` is a list, where the Lab uses a flag.
   - The Lab is the decided source, so the schema follows it (see the questions).

---

## 6 · Immersal notes (inferred where marked)

- **One map per printed zone.** Each print is a flat 2.8 to 3.6 m × 1.14 m wall, scanned on its own; the three will probably hang on different walls. Put each map id in `wall.json › tracking.immersal_map_ids` and tie it to its face (`print_zone_<n>`).
- **Several maps at once (inferred):** Immersal can load several maps in one scene and localise against any of them, so the app need not know which print the visitor faces.
- **Register each map to its section's frame** with known points:
  - the print's corners;
  - the **ruler row** (row 3, its top line 57 cm from the panel's top, with marks every 40 cm);
  - the sheet seams every 40 × 28.5 cm.

  Three or more points give the map → face transform.
- **The reference images** are the zone PNGs at 22 px/cm, `make_zone_images.py` (1 px = 0.4545 mm, the panel's true scale). The previews show where things are.
- **Texture is rich and the grid repeats (inferred):** the painted drawing dominates the tile joints, so ambiguity should be low. Paper is matte; the museum's glazed tiles are not, so the dev maps will not transfer to the museum. The section frames and every placed position will.
- **Thursday's session:**
  - scan each print in even light;
  - check localisation from 1 to 3 m;
  - record the map ids and each print's measured size, a check on 1:1 printing (the 10 cm bar on sheet 1).

---

## 7 · Open questions, each with a recommendation

1. **Where positions live.**
   - **Options:** the panel frame (global, stored; the section derived), or section-local cm plus a face key on each place (the schema has none).
   - **Recommendation:** the panel frame, as written. Keep the three section starts (1707.7 / 212.2 / 1003.0) as a fixed convention, never recomputed. A later museum measurement then changes only the face → world mapping, never the places.
2. **The panel's length.**
   - **What it is about:** the photo's rectified frame gives about 2393 cm, against the nominal 22 m U. Either the panel is not 114 cm tall everywhere, or the photo's ends carry extra (folds, borders).
   - **Recommendation:** measure the real U at the museum (M3's 22 m fixture). Keep the photo-cm frame for placement; the U mapping absorbs the difference.
3. **The place's `name`.**
   - **What it is about:** `POIData.name` is one string.
   - **Options:** the PT name as given, with EN in the keywords (as written), or EN with PT in the keywords (as the LivingRoom's `painting.json` does).
   - **Recommendation:** PT as given now, since these are proper names the museum uses. Move to `name: T` (EN/PT, with articles) when that block lands; `places.csv` holds both.
4. **The Paço's version.**
   - **Recommendation:** keep `places/` at v2, the canonical shape with its Fun words, and use `fallback_v1/` only for M1-era loading and tests. Delete the fallback when M2 sets `Current = 2`.
5. **The Lab's wall-bound media for the Paço.**
   - **What it is about:** they were fitted to zone 3's riverfront, not to the Paço.
   - **Options:** remake H3 (layers), H4 (living quay) and H6 (colour) on zone 1 as cheap drafts, or run their code twins (`wl_flow_river`, `wl_colour`) until then.
   - **Recommendation:** code twins for Thursday, and the remakes as 1-2 drafts in the next media round (the rule "prototype media: drafts only").
6. **The parts placed by eye** (palace, quay, tile, roofline, river, palace front, Torreão).
   - **Recommendation:** verify and adjust them in the Editor's Scene view on zone 1, then set `verified`. The Torreão becomes a part, no longer a separate stand-in point.
7. **The Paço is cut by the print's left edge.**
   - **What it is about:** the box starts at 0.
   - **Recommendation:** accept it for the dev wall; the Torreão and most of the front are in. If the developer reprints zone 1, start it about 40 cm further west.
8. **`squares_landscape`'s look.**
   - **What it is about:** the Architect's seventh category needs a colour and a symbol in `markers.json`.
   - **Recommendation:** a soft green (120, 200, 120) and a "square" or "tree" glyph from the UI icons. Noble palaces stay `residential`; the category is only for open-space points.
9. **The empty places as "Coming soon".**
   - **What it is about:** they carry `soon: true`.
   - **Recommendation:** yes. The app's Coming-soon flow is tested, and no empty card is shown as broken.
10. **Their today spots and 1755 conditions are blank.**
    - **Recommendation:** leave them blank. Fill the today spots from Wikidata in the Geo block, and the conditions only with the historian's review. Do not invent them for testing.
11. **The tour's g3 line is not rendered.**
    - **Recommendation:** render g3 (4 versions, Ryan · Duarte) with the next voice batch.
12. **The draft `EffectUse` schema lags the Lab.**
    - **Recommendation:** in M3's Wall Life block, regenerate it from the C# record with the Lab's cues (`view`, `focus`, `step`, `moment`, `time`), `placement.height_cm` and a `points` flag.
13. **Where the zone PNGs live.**
    - **What it is about:** they are about 100 MB together.
    - **Recommendation:** do not commit them now. Generate them into `Apps/Panorama/Content/` under LFS when M3's tiled wall copy needs them; the script reproduces them exactly.
