# Wall life · lane «outside sources» (WL-SOURCES, 30 Dec 2026)

Which outside platforms and sources feed the wall's animations and media: 360 / street level, maps, 3D city, single landmarks, era-styled sources. Searched **live** on 30 Dec 2026 (web + the Sketchfab search API); no Unity, no code, nothing downloaded.
**Not repeated** (read there): Google 3D Tiles / Cesium ion / Mapbox / OSM / Blosm / Cadmapper terms → `_4.2_TileStories_Lab/research/R1_3d_models.md` §3.1, §4 (Nov 2026, still true where re-checked below) · libraries (Quaternius, Poly Haven, Smithsonian, Commons PD-Art, Rijksmuseum, Europeana) → `_4.4.1` §7 · how each media kind is made → `pipelines.md` · portal/360 recipe, then & now, H8 OSM massing → `howto.md` F9, F10 · Torre de Belém media already held (photogrammetry GLB 22.7k tris / 2 MB, 79-node DGPC tour, 153 Commons photos) → `TileStories/SourceMedia/Panorama/places/torre_de_belem/README.md`.

**House rules this lane applies** (decided elsewhere): closed app → **CC BY-SA and NC/ND never shipped** (`_4.4.1` §1, `howto.md` F9); credit + licence in each media record (`howto.md` §4); phone weight = GLB ≈ 20-30k tris + one 2048 texture (the Belém model is the yardstick), 360 = 2048 × 1024 ASTC; **time is the 7th dimension** (`_time.md`): every source carries the years it can show, and nothing «today» appears at a 1755 clock.
Verdict: **adopt** · **try** (one test first) · **skip**. «Era» = the clock years the source can honestly show.

---

## 0 · Summary (7 lines)
1. **Nothing outside beats a Lisbon base scene we build once in Blender** from **DGT LiDAR (CC BY 4.0, 10 pts/m², DSM 0.5 m)** + **OSM/Overture footprints (ODbL, produced work = credit)**: it gives today's roofline from the painter's eye, roads, the river line, the «look back: Almada / Cristo Rei / bridge» surround, and every «then» massing — offline, stylable in tile blue, any year. Adopt.
2. **Google (Street View, Photorealistic 3D Tiles, Earth Studio) can never be cached, shipped, traced or restyled**; Earth Studio may not be embedded in apps at all. At most a live online «today, from above» view after the tests. Skip before 20 Jan.
3. **Open street-level platforms are share-alike** (Mapillary, KartaView: CC BY-SA 4.0; Panoramax: per instance, mostly CC BY-SA, IGN = etalab but France only) → skip for shipping; fine as a private reference for composing a shot.
4. **No real-estate / municipal 3D mesh of Lisbon is open**: CML publishes no 3D/CityGML model (only academic ones), no Vexcel/Cyclomedia Lisbon product found, flight-sim Lisbon packs have no rights. Skip.
5. **Landmarks, point by point (Sketchfab API, live):** Cristo Rei CC BY 14.5k faces (adopt after a look); Padrão dos Descobrimentos CC BY 220-290k faces (decimate); **no downloadable 25 de Abril bridge** → make it in Blender (procedural, half a day); Torre de Belém = **ours** (the Sketchfab CC BY ones are 100k-720k faces, no gain); Carmo portal CC BY 85k.
6. **Era sources = public-domain prints, tinted blue by the converter** (a 3-stop duotone LUT, $0, faithful), not AI style transfer: Commons PD-Art, Rijksmuseum (CC0, new LOD/IIIF APIs, no key), Europeana `reusability=open` (free key; drop SA). BNP and Arquivo Municipal: **terms not published** → one email each.
7. **Process: point sourcing per feature with a fixed search ladder**; bulk only twice (the base scene extract; a study-only print pool for 1650-1910).

---

## 1 · Sources, one row each
### 1a · 360 and street level
| Source | Gives | Licence for our app | Cost | Offline / weight | Effort | Era | Verdict · feature |
|---|---|---|---|---|---|---|---|
| **Google Street View** (Map Tiles API: Street View Tiles; Static) | today's street 360s, everywhere in Lisbon | only **pano IDs may be stored**; no pre-fetch, cache or offline; attribution from the `copyright` field + `reportProblemLink` bottom right ([policy](https://developers.google.com/maps/documentation/tile/policies)) | 100k tiles/month free, then $2.00 → $0.20 per 1,000 ([pricing](https://developers.google.com/maps/billing-and-pricing/pricing)) | **online only**; cannot be matched to the wall or restyled | M (online viewer + token) | today | **skip** (F10 «now» 360 = own photosphere / DGPC with leave) |
| **Mapillary** | crowd street photos + some 360, good Lisbon coverage | **CC BY-SA 4.0**; commercial platform use under extra terms ([licence](https://help.mapillary.com/hc/en-us/articles/115001770409-Licenses), [terms](https://mapillary.com/legal)) | free API | downloadable, but SA | S | today | **skip** for the app (SA); ok as private reference to plan a capture |
| **KartaView** | street sequences | **CC BY-SA 4.0** ([Wikipedia](https://en.wikipedia.org/wiki/KartaView), [OSM wiki](https://wiki.openstreetmap.org/wiki/Street-level_imagery_services)) | free | SA | S | today | **skip** (same reason) |
| **Panoramax** (federated, FR) | open street 360s | **per instance**: IGN = etalab-2.0 (ok), OSM-France = CC BY-SA, others mostly SA ([OSM wiki](https://wiki.openstreetmap.org/wiki/Panoramax), [instances](https://explore.panoramax.fr/instances)) | free | downloadable | S | today | **skip** (Lisbon coverage thin, SA where it exists) |
| **DGPC 3DVista tour, Torre de Belém** | 79 interior/exterior nodes, already converted | written leave needed (P4, open) | $0 | held, 2048 × 1024 per node | done | today | **adopt with leave** (F10 portal on the Torre) |
| **Own capture** (phone photosphere or a 360 camera) | any «now» node we need, ours outright | ours | $0 (phone) | 2048 × 1024 ASTC | S per node | today | **adopt** (F10 «now», the surround «look back») |
| **Historic 360 of pre-1755 Lisbon** | — | none public: City & Spectacle (Évora CHAIA, OpenSim) and the Museu de Lisboa maquette are academic/permission ([CHAIA record](https://rc.cplp.org/Record/rcaap_f526e3944ebce4e122b7a8d22e14c531)) | — | — | L (letters) | 1650-1755 | **skip as a source**; make «then» 360s from the base scene (§1c) + prints, `pipelines.md` §2.10 |

### 1b · Maps (top-down → the frontal wall)
| Source | Gives | Licence | Cost | Offline / weight | Effort | Era | Verdict · feature |
|---|---|---|---|---|---|---|---|
| **OpenStreetMap** raw (Geofabrik/Overpass extract) | roads, river line, footprints, names | ODbL; a render or model = produced work → credit «© OpenStreetMap contributors»; be ready to share the derived footprint db (R1 §4.3) | $0 | build-time only; the app ships renders/lines, kB | S | today (roads are mostly post-1758 Pombaline grid in the Baixa) | **adopt** (roads on the wall, «the city rises», then → now) |
| **Protomaps PMTiles** (vector tiles, one file) | a styled top-down map, offline | tiles ODbL produced work; code BSD-3; style CC0 ([repo](https://github.com/protomaps/styles), [downloads](https://docs.protomaps.com/basemaps/downloads)) | $0 (Lisbon extract, few MB) | offline, a few MB for the city | M (a map view in Unity = new owner) | today | **try later** (only if a SCREEN map page is wanted; not wall life) |
| **Overture buildings** | footprints + height, num_floors, roof shape | ODbL (OSM inside) ([guide](https://docs.overturemaps.org/guides/buildings)) | $0 | build-time | S | today | **try** as the height fallback where LiDAR roofs are noisy |
| **Google 2D Map Tiles / Mapbox** | basemap | no caching/offline, no derived content (R1 §4.1, §4.4) | $0.60/1,000 after 100k | online | — | today | **skip** |

**How a top-down map meets a frontal wall** (judgement): never paste the map flat on the painting. Three honest ways, in order: (1) **street mouths** — OSM road centrelines rendered in the base scene from the painter's camera, so a road shows where it opens between façades; the wall gets a thin amber line (`LifeTarget` zone) that runs «into» the painting; (2) **fold-down** — a recipe where the wall copy tilts back to horizontal and becomes the map of the same frame (same camera, 3-4 s), then rises again; one owner: wall life `Relevo` + the base-scene top render; (3) a **SCREEN** map page (Protomaps), never on the wall. All three use the same registration (homography `H` in `make`, `howto.md` §4).

### 1c · 3D city
| Source | Gives | Licence | Cost | Offline / weight | Effort | Era | Verdict · feature |
|---|---|---|---|---|---|---|---|
| **DGT national LiDAR** (cdd.dgterritorio.gov.pt) | LAZ 10 pts/m², DSM/DTM GeoTIFF 0.5 m / 2 m; real roofs, terrain, the Almada bank | **CC BY 4.0**, free download ([DGT webinar Jul 2025](https://www.dgterritorio.gov.pt/sites/default/files/ficheiros-artigos/Apresentacoes/2025/5-Webinar_LiDAR_15jul2025.pdf)) | $0 | build-time; renders/low GLB in the app | M (one base scene, 1-2 agent days) | today (terrain = any year) | **adopt** = the **Lisbon base scene** (with OSM): painter's-eye «now» plate, roads, surround, «then» massing by deleting post-1755 blocks |
| **Google Photorealistic 3D Tiles** | the best-looking 3D Lisbon | online only; no cache/store/extract/trace/measure; attribution line; own objects may be overlaid ([policy](https://developers.google.com/maps/documentation/tile/policies)); restyling to tile blue not checked (likely «derived content») | ~1,000 root req/month free, then ~$6/1,000 (R1 §4.1) | online, tens of MB streamed + the Cesium plugin | M | today only | **skip before 20 Jan**; **try after** only as a live «today, from above» fly-to on SCREEN, never on the wall, never at another year |
| **Cesium ion / Cesium OSM Buildings** | hosted tiles | no store/redistribute; commercial needs a paid plan (R1 §4.2) | paid | online | M | today | **skip** (Cesium for Unity only as a renderer of our own tiles, if ever) |
| **Google Earth Studio** | cinematic flyover renders | **not embeddable in apps**; commercial licence not offered; watermark must stay ([FAQ](https://www.google.com/earth/studio/faq/), [geo guidelines](https://about.google/brand-resource-center/products-and-services/geo-guidelines/)) | free | — | — | today | **skip** |
| **CML / Lisboa Aberta 3D** | — | no official 3D/CityGML model published; only academic ones (IST 2020) and 2D layers (CC0) | — | — | — | — | **skip** (use their 2D heritage layers as data, CC0) |
| **Real-estate / aerial 3D** (Vexcel, Cyclomedia, Nearmap; CGTrader «Lisbon city» packs; MSFS photogrammetry) | meshes | no Lisbon open product found; marketplace packs = per-asset commercial licence, unknown provenance; MSFS = Bing-derived, no rights | $-$$ | heavy | M | today | **skip** (a CGTrader pack only if the base scene looks thin — unlikely) |

### 1d · Single landmarks (Sketchfab API searched live, downloadable only)
| Landmark | Best found | Licence | Weight | Era | Verdict |
|---|---|---|---|---|---|
| **Torre de Belém** | ours (photogrammetry, 22.7k tris, 2 MB); Sketchfab: juanv.0193 100k, stahlmandesign 424k, Vasilakis 719k (CC BY), Digital Archaeology Lab 748k (**NC-SA**) | ours | ours fits | 1520 → | **adopt ours**; Sketchfab no gain |
| **Cristo Rei** | «Cristo Rei Lisbon», Six1Five-Studio, uid `8f40040d68a34c2e8439737c860b8b76` | CC BY | 14.5k faces | **1959 →** | **adopt after a look** (surround «today», then → now) |
| **Padrão dos Descobrimentos** | ANPRI T62/T64/T41, uids `bf802a4b…`, `13c7f418…`, `a984b724…` | CC BY | 220-290k → decimate to ~25k | **1940/1960 →** | **try** (decimate + bake) |
| **Ponte 25 de Abril** | none downloadable; generic CC BY suspension bridges (1-33k faces) | — | — | **1966 →** | **make in Blender** (towers + cables + truss deck from DGT/OSM dimensions; half a day, ours outright) |
| Convento do Carmo | portal only, Artur Coelho, CC BY 85k | CC BY | ok after decimate | ruin 1755 → | **try** (1755 ruin story) |
| Ships, carts, figures | `_4.4.1` §7, `pipelines.md` §2.8-2.9 (Quaternius CC0, TRELLIS.2) | — | — | per year | as there |
Check per model before use: the licence on the model page at download time, the scan's real author (no re-uploads), triangle count after decimation ≤ 30k, credit line into the record.

### 1e · Era-styled sources (1650 → 1910)
| Source | Gives | Licence | Cost | Effort | Era | Verdict · feature |
|---|---|---|---|---|---|---|
| **Wikimedia Commons PD-Art** | Tinoco plan 1650, Stoop c. 1662, Braun & Hogenberg, 1755 disaster prints, Mardel/Eugénio dos Santos 1756-58 plans | PD; faithful photos of PD 2D art carry no new right (EU DSM art. 14, DL 47/2023) | $0 | S per item (check each file page) | 1572-1900 | **adopt** (reference inserts, «then» plates, the reconstruction plan as a then → now layer) |
| **Rijksmuseum** | Dutch prints: ships, 18th-c. figures, tile designs | CC0 for PD objects; new LOD Search + IIIF APIs, OAI-PMH needs no key; old key API deprecated ([docs](https://data.rijksmuseum.nl/docs/), [policy](https://www.rijksmuseum.nl/en/data/policy)) | $0 | S | 1600-1800 | **adopt** (figures cut from engravings, ships) |
| **Europeana** `reusability=open` | aggregates BNP, Rijks and more | per-item rights; metadata CC0; free personal key ([APIs](https://www.europeana.eu/en/apis), [terms](https://europeana.eu/en/rights/terms-of-use)); drop CC BY-SA | $0 | S | all | **adopt** as the search front door |
| **Biblioteca Nacional Digital** (purl.pt) | Lisbon engravings, maps, pre-1755 views | reuse terms **not published** online (site timed out today; R1/`_4.4.1` same) | $0? | email | 1500-1900 | **try**: use the Commons copy of the same PD work; one email for written terms |
| **Arquivo Municipal de Lisboa** | photos 1900-1960 (Benoliel †1932, Eduardo Portugal), engravings | no reuse licence online; reproductions sold by the municipal fee table; credit «© author / AML» | fee per copy | email | **1880-1960** (Republic 1910, Estado Novo) | **try** after the tests: the only good source for 1910/1940 «life» scenes |
| **British Library Flickr**, **Smithsonian OA** | illustrations; CC0 scans | «no known restrictions» / CC0 (`_4.4.1` §7) | $0 | S | — | as there (few Lisbon items) |
| **Museu de Lisboa maquette**, **CHAIA City & Spectacle** | the best pre-1755 3D (10k buildings; 22 Baroque buildings) | permission | ? | L | 1755 | **try** (letter; a partner later, not a source for January) |
| **Style transfer to tile blue** | — | — | — | — | — | **prints: converter duotone LUT** (cobalt / glaze white, 3 stops, ink lines stay ink; $0, faithful) · **photos and renders**: Blender Freestyle cobalt (H8) or the palette-locked Nano Banana pass (`pipelines.md` §2.1) · **skip** neural style-transfer models (licence and faithfulness) |

---

## 2 · Recommended set
1. **One Lisbon base scene** (Blender, build-time only): DGT LiDAR DSM/DTM + OSM roads/footprints (+ Overture heights) around the panel's view and the south bank; camera = the painter's eye, registered to the wall by the existing homography. Feeds: «now» plate (then → now, R2), street mouths and fold-down (maps), the «look left: ocean / look back: Almada, bridge, Cristo Rei» surround (equirect render), «then» massing by year. Credits: «© OpenStreetMap contributors · LiDAR © DGT, CC BY 4.0».
2. **Landmarks per year:** Torre = ours · Cristo Rei = Sketchfab CC BY · Padrão = Sketchfab CC BY decimated · bridge = made in Blender. Each GLB carries `years` so the Time clock hides it before it existed (bridge < 1966, Cristo Rei < 1959, Padrão < 1940).
3. **Era plates and inserts:** Commons PD + Rijksmuseum CC0 + Europeana open, tinted by the converter LUT. One study-only print pool per period (pre-1755 · 1755 · reconstruction 1756-1800 · 1800-1834 liberals · 1910 Republic · 1933-74 Estado Novo · today), rights checked per item before it leaves the pool.
4. **360:** own photospheres for «now»; DGPC Belém with leave; «then» = base-scene equirect renders (+ AI pass after 20 Jan, `pipelines.md` §2.10).
5. **Not used:** Google Street View / 3D Tiles / Earth Studio, Mapillary, KartaView, Panoramax, Cesium ion, Mapbox, real-estate meshes, flight-sim packs.

**Process — point sourcing with one ladder (bulk only for items 1 and 3):** a feature that needs a thing writes a *source card* in its round (what, which years, where on the wall, max weight) and walks: (1) what we hold (`SourceMedia/`, Lab media) → (2) PD / CC0 (Commons, Rijks, Smithsonian, Europeana open) → (3) CC BY (Sketchfab, DGT, OSM produced work) → (4) make it (base scene, Blender, then AI per `pipelines.md`) → (5) ask (BNP, AML, DGPC, Museu de Lisboa). First rung that meets the wall's look wins; the card's answer becomes the media record (`credit`, `licence`, `inputRights`, `make`, `years`). Never SA, NC, ND, Standard/Editorial, or anything online-only on the wall.

---

## 3 · For the developer
- 🔴 **S1 · Google (Street View, 3D Tiles) in the app?** They cannot be cached, restyled or put on the wall; online only, paid past free tiers. 🟢 **No before 20 Jan; after, at most a live «today from above» SCREEN view, if the tablet is online in the room.**
- 🔴 **S2 · «Today» surround and skyline from our own Blender base scene (DGT LiDAR + OSM) instead of photos or Google 3D?** 🟢 **Yes:** offline, ours, any year, stylable in tile blue; one round of 1-2 agent days, after the 3 hero moments (D11).
- 🔴 **S3 · Landmarks:** Cristo Rei and Padrão from Sketchfab CC BY (credit line), bridge made in Blender, Torre = ours. 🟢 **Yes**; look at the Cristo Rei model before it goes in.
- 🔴 **S4 · Letters (one email each, after the tests):** BNP (reuse terms), Arquivo Municipal (1900-1960 photos for 1910 / Estado Novo scenes), Museu de Lisboa (maquette), DGPC (P4, already open). 🟢 **Send in February**; until an answer, only the Commons PD copies are used.
- 🔴 **S5 · Share-alike stays out** (Mapillary, KartaView, Panoramax, Sketchfab BY-SA), as in `_4.4.1` §1. 🟢 **Confirm.**
- 🟢 lane: the media record gains `years` (from/to) so the one clock shows or hides a source by year (feeds U-WL-DOCS-2's record contract; owner Time/Media, not wall life).

## Sources (read 30 Dec 2026)
[Google Map Tiles policies](https://developers.google.com/maps/documentation/tile/policies) · [Google Maps pricing](https://developers.google.com/maps/billing-and-pricing/pricing) · [Earth Studio FAQ](https://www.google.com/earth/studio/faq/) · [Google geo guidelines](https://about.google/brand-resource-center/products-and-services/geo-guidelines/) · [Mapillary licences](https://help.mapillary.com/hc/en-us/articles/115001770409-Licenses) · [Mapillary terms](https://mapillary.com/legal) · [KartaView](https://en.wikipedia.org/wiki/KartaView) · [OSM street-level imagery](https://wiki.openstreetmap.org/wiki/Street-level_imagery_services) · [Panoramax](https://wiki.openstreetmap.org/wiki/Panoramax) · [Panoramax instances](https://explore.panoramax.fr/instances) · [IST CityGML thesis](https://fenix.tecnico.ulisboa.pt/downloadFile/1126295043837309/Dissertacao%20Rafael%20Salero.pdf) · [DGT LiDAR webinar](https://www.dgterritorio.gov.pt/sites/default/files/ficheiros-artigos/Apresentacoes/2025/5-Webinar_LiDAR_15jul2025.pdf) · [Overture buildings](https://docs.overturemaps.org/guides/buildings) · [Protomaps styles](https://github.com/protomaps/styles) · [Protomaps downloads](https://docs.protomaps.com/basemaps/downloads) · Sketchfab search API (`api.sketchfab.com/v3/search`, queries: lisbon, belem tower, padrao dos descobrimentos, cristo rei almada, ponte 25 de abril, 25 april bridge, suspension bridge, carmo convent lisbon) · [Rijksmuseum data docs](https://data.rijksmuseum.nl/docs/) · [Rijksmuseum policy](https://www.rijksmuseum.nl/en/data/policy) · [Europeana APIs](https://www.europeana.eu/en/apis) · [Europeana terms](https://europeana.eu/en/rights/terms-of-use) · [City & Spectacle](https://rc.cplp.org/Record/rcaap_f526e3944ebce4e122b7a8d22e14c531) · AML reproductions ([Lisboa FAQ](https://informacoeseservicos.lisboa.pt/servicos/perguntas-frequentes/cultura)). Not reachable today: bndigital.bnportugal.gov.pt (timeout), Commons search API (busy).
