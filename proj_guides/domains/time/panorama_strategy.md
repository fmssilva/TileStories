# Panorama on 20 Jan, LivingRoom until then · strategy · v1

Status: plan (29 Dec), no Unity, nothing built or committed. Checked on disk today.
Builds on `integration_plan.md` (D1-D13, rounds #1-#14, converter `tools/wall_content_build.py`); this file only adds what changes.
`PD` = `TileStories/Assets/Apps/Panorama/Data/`, `LD` = `…/Apps/LivingRoom/Data/`, `SM` = `TileStories/SourceMedia/Panorama/`.

**How to correct:** write under `### Notas` with `> GUARDAR:`, `> MUDAR:` or `> TIRAR:`. No note = stays.

> **Tens de decidir (só isto)**
> - **P1 · Where do the final POIs live?** Rec.: **in the Panorama app data** (`PD/places/torre_de_belem.json`, canonical ids), authored there. The converter copies their content keys into LivingRoom (`camera_military`) so every LivingRoom round shows the real Torre. This changes `integration_plan` §2.1 (it wrote LivingRoom first, Panorama later). D10 stays: no rename in LivingRoom.
> - **P2 · Which POIs become final now?** Rec.: **Torre de Belém (full) + Castelo de São Jorge (full)**. Both are on a print (v2-A, v1-C). **Not the Paço da Ribeira:** its centre is at panel x 1756.7 and no print covers it (v1-C starts at 1919.9), so it cannot appear in the 25-31 Jan tests. The Paço stays LivingRoom's reference card (`painting`) and gets ported for the museum after the tests. The other 24 print POIs get a lighter «Guide-ready» tier (see §3).
> - **P3 · Rehearse the switch at home?** Rec.: **yes**. The prints already hang in the living room, so by ~15 Jan run the Panorama app on map 146267 with the 3 points measured on the home prints. On 20 Jan only the map and the 3 points change. Without the rehearsal, 20 Jan is the first time the Panorama runs on a device.
> - **P4 · The DGPC 360 tour («test use only»).** Rec.: **ask DGPC this week** for written permission for the user tests. If there is no yes by 15 Jan, the 360 block uses `pano360.jpg` (chapel photosphere, Commons, CC BY-SA 4.0, R. Nevell), which is already on disk.
> - **P5 · The 3D model comes from a YouTube drone video (no licence) + Commons photos.** Rec.: **use it in the tests as "test use only"** (no public build, a credit line on the item). Remake it from Commons photos only (or his own photos) before any public release. Or decide now to rebuild it from Commons photos only.
> - **P6 · Back up SourceMedia (git-ignored, ~1 GB for the Torre alone, the only copy).** Rec.: **yes**, one archive on his cloud drive now. Commit only a manifest with hashes (`tools/wall_content/sources.json`) so the converter can see when a source is missing or has changed.

---

## 1. Which POIs, where they live

### 1.1 The options
| Option | How | For | Against |
|---|---|---|---|
| **A** · LivingRoom first (what `integration_plan` §2.1 says) | final content in `LD/places/camera_military.json`; on 20 Jan `--app Panorama` | nothing new until 20 Jan | the hand-written card ends up in a test file; on 20 Jan it must move the other way (LivingRoom → Panorama) = two directions, not one run; the Guide's `show_place(id)` and its library would use `camera_military` |
| **B** · Panorama is the home, LivingRoom gets a mirror (**rec.**) | final content in `PD/places/torre_de_belem.json` + `PD/media/`; the converter writes the content keys into `camera_military` | one home and one direction; real ids for the Guide; 20 Jan moves no content | needs a «mirrored, edit in Panorama» notice on the LivingRoom Editor row (S) |
| C · Panorama in the living room now | the LivingRoom scene loads `Panorama` today | the end state at once | breaks the test fixtures (`TestPaths.Wall = "LivingRoom"`, 26 places, ~200 test references to `lamp`/`painting`); Panorama has no `time.json`, `eras.json`, `terms.json`, `geo.json`, `app/screens.json` and no build media |
| D · a third «content» folder outside both apps | converter writes both | neutral | the Editor cannot edit it; a third home |

**Rec.: B now, C as the home rehearsal (P3) and after 20 Jan.**

### 1.2 The mirror rules (B)
- **Direction:** always Panorama → LivingRoom. Never the other way, except for the one-time Castelo port below.
- **Copied keys (content):** `name`, `summary`, `card`, `built`, `lost_in`, `today`, `search_keywords`, and the media records (as `m_torre_de_belem_<n>`, real names, D10).
- **Kept keys (the test wall's own):** `id`, `position` (room metres), `category`, `hierarchy_level_key`, `has_status`/badge/status, `regions`. Tests read them: `SearchSceneTests` (military), `LODControllerEvaluateTests` (category), `MarkerDesignAuthoringTests`, `DocumentHistoryTests`.
- **Mirror only into places with no fixture card:** `camera_military` (0 blocks) yes. **Never into `lamp` (46 blocks) or `painting` (29 blocks):** they are card fixtures.
- **Castelo, once:** port the card from `LD/places/lamp.json` (46 blocks) into `PD/places/castelo_de_sao_jorge.json` (has 1 block today). After that they diverge: `lamp` stays the fixture, the Panorama Castelo is real. The Castelo is not mirrored back.
- **Id map:** `tools/wall_content/livingroom_ids.json` (as in `integration_plan` §2.1), now with a flag `mirror: true|false` per pair.

## 2. What makes 20 Jan one script run

### 2.1 Done before 20 Jan (so nothing is new that day)
- The Panorama has every file a wall needs: `time.json`, `eras.json`, `terms.json`, `geo.json`, `app/screens.json`, `markers.json` (with `squares_landscape`), written by the converter or copied once (U-PANO-READY).
- The Panorama media are out of `Panorama/Editor/Resources/` (they do not go into a build) and in `Content/Media/places/<id>/` (M2a). Pulled forward from `integration_plan` #12.
- A runtime Panorama scene is in the build (today only `Dev/PanoramaDevScene.unity`, Editor fake AR).
- `plane.faces[].anchors` (3 pairs: face cm ↔ map point) and `faces[].map` are read by `WallFaceRule` (U-FACE-POSE). Positions stay in panel cm (`integration_plan` §3.3).
- A device dev tool records the 3 map points: tap a print's corner TL, TR, BL in AR → writes `anchors_<site>.json` (U-FACE-MEASURE).
- Rehearsed at home on map 146267 (P3, U-PANO-REHEARSAL).

### 2.2 The day (≈ 1 h on site)
1. Scan the prints at the test site with Immersal → map id + `.bytes`.
2. Put the `.bytes` in `Apps/Panorama/Content/Tracking/`.
3. On the tablet, record the 3 corners per print (U-FACE-MEASURE) → `tools/wall_content/anchors_test_site.json`. A 4th corner shows the error; aim ≤ 1 cm.
4. `python tools/wall_content_build.py --app Panorama --map <id> --anchors tools/wall_content/anchors_test_site.json`, which writes `wall.json › immersal_map_id`, `faces[].map`, `faces[].anchors`. No place file changes.
5. Run it again: zero diff. `--check`, then `round_check`.
6. Device build (skill `device-session`), walk the 26 POIs, adjust one by hand only if it is > 2 cm off (Editor, panel cm).
- **«Remove the test POIs»:** nothing is removed. The Panorama has no test POIs. LivingRoom stays the test wall for good (the fixtures need it).

## 3. Data checklist per POI

**Tiers.** A = full final (Torre, Castelo). B = Guide-ready (the other 24 print POIs). C = the rest, `soon` (no work).
Who: **Dev** = the developer (facts sign-off, licences, on site). **W** = a worker (AI drafts from the named sources, records, converter). Every AI-written fact is `review: draft` until Dev signs it.

| Item | File · key | Source | A | B | Who | By |
|---|---|---|---|---|---|---|
| Name PT + EN, today's name | `name`, `today.name` | `printed_dev_wall_pois.csv` (name_pt/en) | ✓ | ✓ | W, Dev checks | 5 Jan |
| Summary PT + EN (Expert; Fun = the same text until after the tests) | `summary` | CSV `history`/`why`, Wikidata, DGPC page | ✓ | ✓ | W, Dev checks | 5 Jan |
| «About» text PT + EN, 3-5 short paragraphs (the Guide's library) | `card` story block | as above + `time_layer.json` lifecycle | ✓ | ✓ (1 block) | W, Dev checks | 5 Jan |
| Position + outline | `position`, `regions` (panel cm) | print drafts (±0.3 cm) | ✓ | ✓ | exists; Dev checks on the print | 15 Jan |
| 1755 badge + evidence | `has_status`, `badge_category` | CSV `badge_evidence` | ✓ | ✓ | exists | — |
| Time dates (only after the §3.1 fixes) | `built[]`, `lost_in`, `today.state`; `md` on events (§3.2) | `time_layer.json` via converter | ✓ | ✓ when known; else none (warn, never invent) | W (converter), Dev signs | 8 Jan |
| Card blocks: header (hero + then), quick facts, story, before/after (1892 ↔ now), gallery, details (regions on a photo), 3D, 360, practical info | `card.blocks[]` | Torre: `SM/places/torre_de_belem/index.html`; Castelo: `LD/places/lamp.json` | ✓ | — | W | 8 Jan |
| Media records with credit | `PD/media/m_<id>_<n>.json`: `file`, `caption` PT+EN, `credit` (author · licence · page), `when`, `regions`, `review` | `media/credits.json` (Torre, 15 complete); Castelo: 4 of 12 have a credit | ✓ | 1 photo, if a free one exists | W; Dev for Castelo's missing 8 | 8 Jan |
| 3D at real scale | record `kind: model`, `model.size_m` = real longest side (m) | `model_3d.glb` (0.45 units tall, not to scale) | Torre | — | W measures the ratio in U-GLB-SPIKE | 8 Jan |
| 360 | `kind: panorama`, 8-12 nodes, `links {to, yaw}`, `group`, `north` | `tour_graph.json` + `equirect_2048/`; fallback `pano360.jpg` | Torre | — | W; Dev the DGPC ask (P4) | 15 Jan |
| Suggested questions PT + EN (3-4) | Guide data (`SuggestedAsksRule`) | the about text | ✓ | — | W | 8 Jan |
| Search words | `search_keywords` | names | ✓ | ✓ | W | 5 Jan |

- **Torre's dates:** 1520 with `approx` (D4); `today.state: standing`.

### 3.1 Time layer fixes before any conversion (`time/study/study.md` §2.1)
All fixes go into `_6.5/time_layer/tools/build_time_layer.py` (+ `time_curated.py` for the data). Never patch the app files. Who: W fixes, Dev signs the dates. By 2 Jan, before U-TL-CONVERT.

| Defect | Fix | Check (in the build script) |
|---|---|---|
| `function_change` revives lost places (Trindade, São Francisco: gone in 1756, standing in 1900) | the state reads only the 6 classes (start, exists, damaged, ruin, ends, planned); `function_change`, `listed`, `event`, `renamed`… are life text only | no place goes from gone to standing without a `rebuilt` event |
| `built_start` without `built_end` = under construction forever (Carmo 1389-1755) | add the Carmo's end date; the rule closes a build after N years only when it is marked `approx` | no place is «under construction» for more than 50 years unless it is listed as a long build |
| Roman galleries «standing» 1300-1756 (buried, found in 1771) | a buried/found pair: before 1771 «not visible», never standing | per-place spot check list (10 hero places) |
| Santa Engrácia «standing» 1682-1966 | `built_start 1682` + `built_end 1966` → under construction in between | same 50-year check, with Santa Engrácia as the listed exception |
| Successors land 100-200 cm from the Paço (Ópera do Tejo x 1542, Praça do Comércio x 1668, Paço x 1757) | a city place that succeeds a panel place, or stands next to one, inherits that place's position | successor ↔ panel place distance ≤ 10 cm |
| Torre 1519 vs 1520 | 1520 `approx` (D4) | — |

### 3.2 «On this day» dates (`time/study/study.md` §1.4)
- New key `md` (`"MM-DD"`) on `time.json › events[]` and on place events. Empty = not offered.
- 13 dates to verify (W drafts with a source, Dev signs): 25 Oct 1147, 1 Dec 1640, 13 Feb 1668, 31 Mar 1755, 1 Nov 1755, 1 Feb 1908, 5 Oct 1910, 28 May 1926, 25 Apr 1974, 25 Aug 1988, 22 May 1998, 13 Dec 2007, 3 Sep 2025. Plus 6 Aug 1966 on the Ponte 25 de Abril place.
- **3 Sep 2025 (Glória funicular accident, people died):** `editorial_hold: true`. The converter skips it as an offer and as a mark until Dev signs an editorial review. On the place it stays «damaged», with no celebration.
- Not needed for 20 Jan (U-TIME-TODAY is optional), but the dates go in with the U-TL-SOURCE fixes so they are ready if the offer goes in.
- **The Guide** needs only the text rows by 5 Jan (`guide/study/study.md` D8). The 3D and 360 can come later.

## 4. Risks
| Risk | What | Do |
|---|---|---|
| CC BY-SA 4.0 (9 of 15 Torre images) | attribution + share-alike; `then_1892_aligned` is a derivative → also BY-SA | `credit` filled from `credits.json`; the item page shows it; keep the derivative's licence BY-SA |
| DGPC tour «test use only» | no publication without permission | P4; never in a public build |
| GLB from a YouTube video (no licence) | derivative of an unlicensed source | P5 |
| Castelo media (Lab era) | 8 of 12 records have no credit | Dev fills them or swaps them for Commons files before 8 Jan |
| SourceMedia git-ignored | 1 GB, one copy, on one disk | P6; the converter fails clearly when a source is missing |
| Git size | Panorama `Content/PanoramaWall` (265 MB + faces) is excluded in `.git/info/exclude`; `.glb` has **no LFS rule** in `.gitattributes` (jpg/png/mp4 do) | add `TileStories/**/*.glb lfs` before the first Torre commit; commit only the picked set (~15 images ≈ 5 MB, GLB 2 MB, 8-12 nodes ≈ 15 MB); masters never |
| Disk | 6.5 GB free (integration_plan §4.1) | one heavy import at a time; ≥ 4 GB free |
| Build size | 77 × 2048 360 nodes ≈ 95 MB in Unity | 8-12 nodes only (D9) |
| Untracked sources | `time_layer/` and `all_pois/` untracked | D11: commit them (without the 2.8 MB preview) |
| Unity time | Guide 6-13 Jan (Guide D7), markers, kit rounds | if tight, keep the must-haves (§5 ★) and let U-TORRE-ITEM be checked through prints of existing blocks |
| A switch that does not fit | the test site's prints hang differently | per-face anchors absorb any layout; positions never change |

## 5. Rounds in order
★ = must have for 20 Jan. Numbers in brackets = `integration_plan` §4.

| # | Round | Size | Unity | Design/kit | Code | Editor | Data | Settings | Navigation | When |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 ★ | U-TL-SOURCE (#1), now with the §3.1 fixes and §3.2 `md` | **M** (was S) | no | n/a | local paths in `time_layer/tools`; state = 6 classes; successor position; the 3 checks of §3.1 | n/a | 1520, `wd` 76, tour graph 77 nodes, Carmo/Santa Engrácia/Roman galleries dates, 13 + 1 `md` dates, Glória `editorial_hold` | n/a | n/a | 30 Dec-2 Jan; Dev signs dates by 5 Jan |
| 2 ★ | **U-PANO-TEXTS** | M | no | n/a | none | n/a | tier A + B text rows of §3, PT + EN, `review: draft` | n/a | n/a | 30 Dec-5 Jan; Dev reviews 4-5 Jan |
| 3 ★ | U-TL-CONVERT (#2), **master = Panorama + mirror** | M | no (EditMode at the end) | n/a | `wall_content_build.py`: `--app`, `--mirror LivingRoom`, `--map/--anchors`, `--check`; id map with `mirror` flag | n/a | Torre records, dates, Castelo port once | n/a | n/a | 2-6 Jan |
| 4 | U-GLB-SPIKE (#3) | S | yes, short | n/a | GLB import, KHR_materials_specular | n/a | `size_m` | n/a | n/a | when Unity is free |
| 5 ★ | **U-PANO-READY** (M2a for the Panorama + missing wall files) | M | yes | n/a | none new (M2a paths) | n/a | `Editor/Resources` → `Content/Media/places/<id>/`; `time/eras/terms/geo/screens` | n/a | n/a | 6-10 Jan |
| 6 | U-TORRE-ITEM (#4) | M | yes | kit only (card, item page, gallery exist) | none | existing Media rows + «mirrored» notice on LivingRoom rows (skill `editor-rows`) | binaries, 3D, 360 nodes | n/a | the existing item page path; 360 links via `panorama.links` | 8-13 Jan |
| 7 ★ | U-FACE-POSE (#6) | M | yes | n/a | `WallFaceRule` reads `anchors` | face row: 3 points + error | `plane.faces[].anchors`, `faces[].map` | n/a | n/a | 9-13 Jan |
| 8 ★ | **U-FACE-MEASURE** | S | yes + device | dev panel only | tap 3 corners → anchors file | n/a | `anchors_<site>.json` | dev panel only, no visitor key | n/a | 12-14 Jan |
| 9 ★ | **U-PANO-SCENE** | S | yes | n/a | runtime scene with `WallSession.wallFolder = "Panorama"`, in the build list | n/a | `wall.json › immersal_map_id` | n/a | app start → Panorama wall | 12-14 Jan |
| 10 | U-TIME-DATA (#7) | S | EditMode | n/a | none | Identity › Built/Lost/Today | dates on the Panorama + mirror | n/a | n/a | after 3 |
| 11 ★ | **U-PANO-REHEARSAL** (P3) | S | yes + device | n/a | none | n/a | `anchors_home.json` on map 146267 | n/a | n/a | 14-16 Jan |
| — | 20 Jan on site (§2.2) | — | — | — | — | — | — | — | — | 20 Jan |
| 12 ★ | U-PANO-SWITCH (#12), now **S** | S | yes + device | n/a | none | n/a | `--map --anchors` only | n/a | n/a | 20-21 Jan |
| 13+ | U-TIME-LIFE, U-CITY-BANDS, the time rounds (#8-#11, #13, #14) | as there | yes | — | — | — | — | — | — | after the tests |

**The 6 dimensions, in one line each**
- **Design/kit:** no new kit part; the final POIs use the existing card, item and gallery parts. The 360 floor plan (B2) waits for its mockup (not before 20 Jan).
- **Code:** two small owners: `WallFaceRule` reads the anchors; the converter (Python, outside Unity) does everything else.
- **Editor:** the face row gets 3 points and the error; LivingRoom mirrored rows say «mirrored from Panorama, edit there». The POI Editor already opens another wall (`_wallDataFolder`).
- **Data:** one home (Panorama), positions in panel cm, the mirror writes content keys only, every binary has its record and credit.
- **Settings:** no new visitor key. Which wall the app opens = the scene in the build. The anchors tool is dev panel only.
- **Navigation:** unchanged paths (card → item page → 3D/360, Back by the skeleton's `PathPage`); 360 node-to-node moves through `panorama.links`; the Guide's `show_place` uses the real ids.

### Notas
