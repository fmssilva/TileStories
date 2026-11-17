# R1: 3D models for TileStories (Lisbon heritage AR): workflow, platforms, licences

Research date: 17 November 2026. Scope: ready-made libraries, Lisbon and Portuguese sources, city and map data, AI text/image-to-3D, capture (photogrammetry and Gaussian splats), procedural and manual Blender work driven by Claude through MCP, and the delivery chain into a Unity 6 mobile AR app and the three.js Lab.

Labels used in this report:
- **[verified]**: confirmed on the vendor's or publisher's own page during this research.
- **[secondary]**: found only on third-party or aggregator pages, or the sources disagree.
- **[guess]**: my own estimate or inference. Check it before relying on it.

---

## 1. Executive summary

1. **No single tool covers everything.** The best results come from a tiered pipeline. Each class of asset gets the cheapest source that reaches "wow":
   - ready-made CC0 libraries for props;
   - AI image-to-3D for objects and ornaments;
   - open geodata plus procedural Blender for massing and streets;
   - captures (photogrammetry or splats) for buildings that still stand;
   - for the hero lost buildings, a human-reviewed **hybrid**: Claude builds the massing in Blender from historical plans, AI generates the details, and a historian signs off.
2. **AI image-to-3D is excellent for objects and poor for whole lost buildings.** Tripo P2.0, Meshy 7.1, Rodin Gen-2.5, Hunyuan3D 3.x and TRELLIS.2 now give clean, textured, often quad meshes for about **$0.25-0.80 per model**. Fed one engraving of the Paço da Ribeira, they invent the hidden sides, the depth and the proportions. They have no idea of scale or of historical truth. Use them for **parts** (portals, towers, domes, statues, fountains, carriages, ships), not for the whole palace. Research on single-image reconstruction from archive photos says the same: it works best on symmetric, clear, high-resolution sources and breaks down on irregular buildings and poor images (Univ. L'Aquila 2025 study).
3. **Google Photorealistic 3D Tiles, Cesium-hosted content and Mapbox cannot be shipped offline or turned into models.** Google's policy says: "Don't export, extract, or scrape Google Maps Content…", "don't… build 3D or terrain models", "Offline uses" are prohibited. Your own 3D objects may be overlaid only if they "aren't extracted, traced, or otherwise derived by hand or machine from Photorealistic 3D Tiles". Cesium ion's ToS says: "You may not copy, store, or redistribute any portion of Cesium Data Output". **Blosm's "import Google 3D cities" is therefore a licence trap for a shipped app.** Use it only for private look-dev, if at all.
4. **The shippable geodata is open:**
   - **OpenStreetMap** (ODbL: attribution required; share-alike applies to derived *databases*);
   - **DGT national LiDAR** (CC BY 4.0, 10 pts/m², LAZ + DSM/DTM);
   - **Lisboa Aberta** datasets (mostly CC0, but 2D: no official 3D city model was found).
5. **Lisbon has content worth licensing rather than rebuilding:**
   - the **Museu de Lisboa** pre-1755 *maqueta* (about 10,000 miniature buildings) and its multimedia exhibit with **3D models of 22 Baroque Lisbon buildings**;
   - the Univ. Évora/CHAIA **"City and Spectacle"** virtual reconstruction of pre-earthquake Lisbon (Ribeira Palace, Opera, Patriarcal);
   - the **Grande Panorama de Lisboa** tile panel (c. 1700, Museu Nacional do Azulejo, about 22.5 m long), which shows the Paço da Ribeira at the centre.

   A partnership is the fastest route to accurate hero models. All three need permission.
6. **Library licence traps:**
   - **CyArk / Open Heritage 3D** is CC BY-NC: no commercial use.
   - **Hunyuan3D open weights** exclude the EU, UK and South Korea, so they are unlicensed in Portugal.
   - The **free tiers of Meshy and Tripo** are CC BY 4.0, non-commercial or disputed: generate only on paid plans.
   - **Postshot free** cannot export PLY and is not commercial.
   - **The original INRIA 3DGS training code** is non-commercial.
   - **Poly Pizza** is mostly CC-BY; check each model.
   - **Sketchfab** is per-model CC, and many heritage models are NC or ND.
7. **Splats.** On the web (the Lab), **Spark 2.x** (World Labs, three.js) streams splats with LOD even on phones. In **Unity mobile**, splats are still experimental. Aras-p's package says "mobile may or may not work" and is now frozen. Newer community packages (UnitySplats, GaussPlatUnity) claim mobile support but have no published phone benchmarks. Because of the project rule that Lab features must be Unity-buildable, **ship meshes (glTF) as the primary format** and treat splats as an optional "ghost" or ambience layer, only after a device test.
8. **Delivery:**
   - **GLB + EXT_meshopt_compression (or Draco) + KTX2 (Basis) textures + 2-3 LODs**;
   - loaded in Unity with **glTFast** (needs the separate Draco, KTX and meshopt packages);
   - packaged per wall either as Unity **Addressables** (prefabs) or as raw GLBs loaded at runtime with glTFast. Raw GLBs are recommended: the same file then serves the Lab and the app.
9. **Claude + MCP can automate about 70-80% of the mechanical work [guess]:**
   - collect public-domain sources;
   - generate massing in Blender with `execute_blender_code`;
   - generate details with `generate_3d` / Tripo MCP / Meshy MCP;
   - import CC0 props with `search_assets`/`import_asset`;
   - camera-match renders against the engraving with `look`;
   - decimate, bake, export and compress (gltf-transform), then validate budgets.

   Two things stay human: the **historical accuracy review** and final art direction.

## 2. Top recommendation (one paragraph)

Run four tiers.
- **Hero lost buildings (Paço da Ribeira, Ópera do Tejo, Patriarcal):**
  1. Approach the Museu de Lisboa and Univ. Évora/CHAIA first, to license existing reconstructions or scan the maqueta.
  2. Otherwise, Claude builds a Blender massing from historical plans and engravings and fills the details with paid-tier Rodin/Tripo/Meshy generations of cropped engraving parts.
  3. A historian reviews at the massing and final stages.
  4. Budget: about €0-50 in credits plus 2-5 human days per building [guess].
- **Standing buildings:** Capture with RealityScan (free under $1M revenue) or Scaniverse/KIRI. Or build from DGT LiDAR + OSM footprints + procedural facades.
- **Props:** Poly Haven / Smithsonian CC0 first, then paid-tier Tripo/Meshy at about $0.3-0.8 each.
- **Squares and streets:** OSM + DGT LiDAR → Blosm (OSM mode only) or OSM2World → Buildify-style procedural facades. Never Google, Cesium or Mapbox geometry.

Deliver everything as meshopt- or Draco-compressed GLB with KTX2 textures, per-wall bundles, and glTFast in Unity. Use the same GLB in the three.js Lab.

---

## 3. Ready-made libraries

| Source | What it has | Licence | Commercial in a paid app? | Access for Claude |
|---|---|---|---|---|
| **Sketchfab** | Largest pool of heritage scans (museums, universities, Portuguese accounts) | Per model: CC0, CC BY, BY-SA, BY-NC, BY-ND, Standard/Editorial | Only CC0, CC BY (credit), BY-SA (share-alike on the model), Standard. **NC and ND are out.** | Download API kept "for the foreseeable future" [verified, Sketchfab blog]; Blender MCP `search_assets`/`import_asset` |
| **Fab (Epic)** | Ex-Sketchfab store; free and paid packs | Fab Standard / CC BY | Yes, under each licence | No public download API confirmed as of Nov 2026 [secondary] |
| **Poly Haven** | High-quality props, textures, HDRIs | **CC0 (all)** [secondary, consistent] | Yes, no credit needed | Blender MCP |
| **Poly Pizza** | About 10k low-poly models | **Mostly CC BY, some CC0**, per model [secondary] | Yes with credit; check each | Blender MCP |
| **Smithsonian Open Access** | 3D scans, glTF/GLB/OBJ | **CC0 where marked** [verified FAQ] | Yes for CC0 items | 3d.si.edu, S3 bulk mirror |
| **Europeana** | Aggregates EU heritage, including some 3D | Per item rights statement (CC0 to In Copyright) | Varies; the 2025 Public Domain Charter encourages CC0 | Europeana API |
| **CyArk / Open Heritage 3D** | Laser scans of world heritage sites | **CC BY-NC 4.0** [verified CyArk Data Use Policy] | **No.** "does not provide for commercial use"; contact info@cyark.org | Download per project |
| **Unity Asset Store / Fab packs** | Generic period props, cobbles, carriages | Store EULA | Yes | Manual purchase [guess on fit] |

**Sketchfab status, Nov 2026.**
- The store closed on 22 Oct 2024 and moved to Fab.
- Only CC BY and Standard models migrate to Fab. **CC0, BY-SA, BY-NC and Editorial stay on Sketchfab** (Epic docs).
- Sketchfab promised "plenty of notice before free downloadable content is no longer supported". Mid-2026 guides say free downloads and the API still work [secondary].
- **Risk:** this source is shrinking. Mirror anything you rely on, with its licence page archived.

**Portuguese content on Sketchfab (found, licences not checked per model):**
- Centro de Virtualização (Coimbra), with about 82 models including azulejo scans;
- the Az / Rede Azulejo account (ULisboa art-history institute);
- Museu de Engenharia Civil (IST);
- ERA Arqueologia (67);
- GEODRONE (91, including Lisbon sites);
- Hands-on Cultural Heritage (Lisbon);
- a "Campo das Cebolas, Lisboa" model;
- a train-station azulejo project.

No downloadable Torre de Belém or Jerónimos model was confirmed.

### 3.1 Lisbon and Portuguese sources (data, references, partners)

| Source | Use for TileStories | Licence / access |
|---|---|---|
| **Lisboa Aberta** (dados.cm-lisboa.pt / dadosabertos.cm-lisboa.pt, geodados ArcGIS hub) | 2D heritage inventories (Arquitetura Civil/Militar/Industrial), building footprints, solar-potential layer | Mostly **CC0** per catalogue [secondary]. **No official 3D/CityGML city model found.** An IST thesis built a partial CityGML LoD model, but it is academic and not published as open data. |
| **DGT national LiDAR** (Centro de Dados, cdd.dgterritorio.gov.pt) | Real heights, roofs and terrain for every standing building and square; DSM/DTM GeoTIFF; LAZ 10 pts/m², vertical accuracy < 10 cm | **CC BY 4.0**, "acesso público sem restrições" (DGT, Jul 2025) [verified in DGT slides]. Attribution required. |
| **Museu de Lisboa (Palácio Pimenta)**: *Maqueta de Lisboa antes do Terramoto* | About 10,000 miniature buildings over more than 10 m × 4 m, including Paço da Ribeira and Ópera do Tejo. The multimedia exhibit has **3D models of 22 Baroque Lisbon buildings**. The museum also holds the drawing "Vista de Lisboa … palacio … na vespara do terremoto de 1755". | **Permission needed.** Best partnership target. |
| **Univ. Évora CHAIA, "City and Spectacle: a Vision of Pre-Earthquake Lisbon"** (Gago da Câmara, Murteira, Simões Rodrigues; modelling Beta Technologies) and ThESEUS "Lisbon Ribeira Palace" | Research-backed reconstruction of the Ribeira Palace, Patriarcal and Opera (Second Life/OpenSim era, 2008-2017, later revised) | Academic. **Permission needed.** Expert reviewers. |
| **Museu Nacional do Azulejo, Grande Panorama de Lisboa** (c. 1700, attrib. Gabriel del Barco; 114 × 2247 cm) | Primary visual source for the Paço da Ribeira (centre of the panel). Zoomable on Google Arts & Culture. Crops on Wikimedia Commons. | Panel is public domain. **Photos:** under the EU DSM Directive art. 14, transposed in Portugal by DL 47/2023, non-original reproductions of public-domain visual art are not protected. The Google Arts & Culture site terms still apply to *scraping* its viewer. Prefer Commons or museum-supplied files. |
| **Arquivo Municipal de Lisboa** (photo archive, engravings) | Photos of streets before and after demolitions; engravings | Reuse terms **not found online**. Its journal is CC BY-NC. Ask the archive (Law 26/2016 reuse framework). Old PD works are free; the archive's own photos may not be. |
| **Biblioteca Nacional Digital, Wikimedia Commons** | Engravings (e.g. Dirk Stoop's Terreiro do Paço, c. 1650/1662), Tinoco's 1650 plan, Braun & Hogenberg | Mostly public domain [guess per item; check each file page] |

---

## 4. City and map data, with exact licence terms

### 4.1 Google Photorealistic 3D Tiles (Map Tiles API)

What the official policy page says (developers.google.com/maps/documentation/tile/policies) [verified]:
- "Cache or store Google Maps Content only as expressly permitted under the Google Maps Platform Service Specific Terms."
- "you must not pre-fetch, index, store, or cache any Content except under the limited conditions stated in the terms."
- Client caching must respect the HTTP headers: "your client must respect the `max-age` value, the `stale-while-revalidate` value, the `must-revalidate` directive, and the `private` directive".
- **Prohibited:** "Offline uses". "Don't export, extract, or scrape Google Maps Content for use outside the Services." "Don't create content based on Google Maps Content." "don't trace or digitize features from satellite imagery, build 3D or terrain models".
- **Overlays:** "You may overlay your own 3D objects on Photorealistic 3D Tiles as long as the 3D objects aren't extracted, traced, or otherwise derived by hand or machine from Photorealistic 3D Tiles."
- **Attribution:** "You must aggregate, sort, and display in a line, all attributions for displayed tiles" and "You must display the `reportProblemLink` hyperlink in the bottom right-hand corner".
- Google's FAQ adds that programmatically reading measurements (heights, distances) from the 3D imagery counts as derivative and is prohibited [secondary, Google Cloud blog FAQ].

Pricing: Enterprise SKU, about **1,000 free root-tileset requests/month, then about $6 per 1,000**. A cap of 10,000 root requests/day applies [secondary]. The $200 monthly credit ended 28 Feb 2025 [verified, usage page].

**Verdict for TileStories:**
- **Allowed:** online-only streaming as a live backdrop, for example a "fly to the next wall" map view, with attribution.
- **Not allowed:** cache it, ship it inside the app, or trace or measure buildings from it.
- Lisbon coverage is very likely but was not checked [guess].

### 4.2 Cesium ion and Cesium for Unity

- **Cesium for Unity** (v1.23.2, May 2026) supports Android (ARM64, IL2CPP) and iOS [verified]. Google's ARCore **Geospatial Creator** for AR Foundation is built on it.
- Cesium ion ToS (major update 20 Aug 2025) [verified]:
  - "You may not copy, store, or redistribute any portion of Cesium Data Output";
  - caching is allowed only as "a general caching mechanism for performance";
  - after the term ends, "neither You nor any third party may continue to display or otherwise use Cesium Data Output";
  - the licence "does not permit you to include ion in your own solution that you make commercially available" without an integration licence.
- Cesium's Google terms: "You will not cache Google Maps Content except as expressly permitted…"; "download Google Maps tiles … for storage or rehosting" is prohibited; "You will not create content based on Google Maps Content."
- Commercial use needs a paid ion plan (plan FAQ).

**Verdict:** Cesium for Unity as a *renderer of your own 3D Tiles* is fine. The plugin is Apache-2.0 [guess, not re-checked]. Cesium-hosted World Terrain, OSM Buildings and Google tiles cannot be bundled offline.

### 4.3 OpenStreetMap (raw data, Blosm, OSM2World, Cadmapper)

- **ODbL** allows any use, including commercial, with **attribution** ("© OpenStreetMap contributors", visible "in the vicinity of the produced work or in a location where customarily attribution would be expected").
- A rendered or modelled output is generally a **Produced Work**: credit is required, and it can be licensed as you like. However, a recipient "can ask for a copy of both: our data and any Derivative Database you use". Whether a 3D model *file* is a database or a produced work is "totally unclear" in OSM community discussion.

  **Practical rule:** credit OSM in the app's credits screen and be ready to publish the OSM-derived footprint and height database under ODbL. Your hand-made facades, textures and AI details stay yours.
- **Blosm** (Blender add-on, GPL; Pro version paid, about $1.50-17.80 depending on listing [secondary]):
  - **OSM mode is safe** (ODbL);
  - **Google 3D Tiles mode is a trap.** It downloads Google tiles into Blender, which the Google terms above forbid for shipped content.
- **OSM2World** (FOSDEM 2026): glTF/GLB export with PBR, texture atlases and merged meshes. Default style textures are **CC0**. The licence of the tool itself was not confirmed [guess: open source].
- **Cadmapper** [verified, cadmapper.com]:
  - free up to 1 km²; larger areas (up to 100 km²) "for a small fee";
  - "Downloaded CAD files are distributed under ODbL";
  - data from OSM, NASA and USGS.
- **TopoExport**: exports OBJ, DXF, IFC, STL and more from "global data", with LoD2 roofs only in Germany and Switzerland. The commercial-use FAQ answer could not be read [unverified]. Portugal is not in its listed coverage, so it is low value here.

### 4.4 Mapbox

- The current Mapbox ToS grants a "non-exclusive, non-transferable, non-sublicensable, revocable licence".
- On termination you must "immediately destroy any materials or other data or content provided by, downloaded from" the Services.
- Offline packs are allowed only inside the SDK (≤ 750 unique tile packs, counted in MAU billing).
- The **Unity SDK v2 is no longer in active development**; v3 has been "in development" [verified, Mapbox docs].

**Verdict:** not a source of shippable building geometry. Skip it.

---

## 5. AI text-to-3D and image-to-3D

### 5.1 Commercial services (Nov 2026)

| Service (latest model) | Strength | Price per textured model | Commercial licence | API | MCP |
|---|---|---|---|---|---|
| **Tripo** (P2.0, Sep 2026; H3.1) | Native **quad meshes**, target face count (up to about 50k), Mesh Edit (regenerate a region), Smart UV, Smart Low Poly. Strongest game-ready topology. | Pro $19.90/mo for 3,000 credits. About 40 credits per HD-textured image model [secondary] → **about $0.27** [derived]. API billed per credit; failed tasks are free [verified docs]. | Paid plans include commercial rights. **The free-tier licence is disputed** (CC BY 4.0 per Tripo's blog, non-commercial per others) → generate only on paid. | Yes (platform API) | **Yes:** `tripo-mcp` (VAST-AI-Research, alpha, drives Tripo's Blender add-on) |
| **Meshy** (7.1, API since 18 Sep 2026; N1 texturing, Nov 2026) | Good all-rounder, strong texturing/PBR, remesh and retexture tools | Pro $20/mo for 1,000 credits; Meshy 6 about 30 cr, 7.1 about 35 cr → **about $0.60-0.70** [secondary, prices checked 1 Nov 2026] | "All paid plans include commercial-use rights" [Meshy docs]. **Free = CC BY 4.0, and the free plan has no API.** API results kept only 3 days (non-enterprise) [secondary]. | Yes (Pro+) | **Yes, official:** `@meshy-ai/meshy-mcp-server` [verified, Meshy docs] |
| **Rodin / Hyper3D** (Gen-2.5, May 2026; Agentic Mode) | Very high detail ("sculpt-level"), 4K textures and high-poly quad on Business | Gen-2.5 High 0.5 credit (Creator $30/mo for 30 credits) → **about $0.50**. Through fal/Krea about **$0.40/request**. Direct API needs **Business at $120/mo**. | Commercial use depends on the plan ("export … for private or commercial use depending on your subscription plan") [secondary, terms page only partly readable] | Yes (Business, or via fal.ai) | Through **Blender MCP** (`generate_3d`, Hyper3D) |
| **Hunyuan3D (Tencent, hosted 3.0/3.1)** | Strong shapes and PBR | About $0.38 (25 credits at $15 per 1,000) [secondary] | Hosted terms = Tencent Cloud ToS (not checked for EU use) [unverified] | Tencent Cloud API | Through **Blender MCP** (`generate_3d`, Hunyuan) |
| **Hitem3D** (v2.1/3.0) | Good geometry | About $0.80 (v3.0 Quality + texture) [secondary] | Not stated | Not stated | No |
| **CSM** (Cube, mesh-parts topology, early 2026) | Part-based outputs | Plans $20-$2,000/mo; **API rate sheet not published** [secondary] | Plan-dependent | Tier-gated | Not found |
| **Luma Genie** | – | – | **Sunset 1 Jan 2026** (Luma app store notice) | – | – |
| **World Labs Marble** (1.1) | Whole **worlds** as Gaussian splats or meshes from an image or text. Good for ambience, not for accurate buildings. | Plans about $20-95/mo. API: $1 = 1,250 credits; **PLY splat export free; HQ mesh export 3,500 credits ($2.80)** [verified docs] | **GLB export and commercial rights need Pro** [verified docs] | Yes | Probably what the session's `generate_gaussian_world` uses [guess] |
| **3D AI Studio** (aggregator) | One subscription for Meshy, Tripo, Rodin, Hunyuan, TRELLIS 2 and more | $19-29/mo; about $0.25-0.33 per model [secondary, vendor page] | Not stated (inherits each provider?) [unverified] | API platform | No |

### 5.2 Open models (run locally or on a GPU host)

| Model | Licence | Notes |
|---|---|---|
| **TRELLIS.2** (Microsoft, Dec 2025, 4B) | **MIT** [verified model card] | Image → PBR mesh. Widely rated the best open model in 2026. Needs a 24 GB+ NVIDIA GPU, or Replicate/fal at cents per run. **Safest open choice for a commercial EU app.** |
| **Hunyuan3D 2.0 / 2.1 / Omni** (open weights) | Tencent Hunyuan 3D Community Licence. **"Territory" = worldwide *excluding the EU, UK and South Korea*.** "Any such use outside the Territory is unlicensed." | **Licence trap: unlicensed in Portugal.** Do not run or ship its outputs from the EU without written approval (hunyuan3d@tencent.com). |
| **Stable Fast 3D / SPAR3D** (Stability) | Stability Community Licence: free commercial use **under $1M annual revenue**; Enterprise above | Very fast (< 1 s), lower quality; fine for small props. The model cards contradict each other on the boundary wording. |
| **SAM 3D Objects** (Meta, Nov 2025) | SAM Licence: royalty-free commercial use with restrictions (military, ITAR, sanctions) | Reconstructs objects from everyday photos, including partly hidden ones. Mesh and splat output. Useful for props from museum photos. |
| **Pixal3D** (May 2026) | MIT [secondary] | Single and multi-view. Newer, less tested. |
| **Hi3D** (Oct 2026), Hi3DGen | Hi3D Open Licence [unverified terms] | Geometry refinement only, no textures. |
| **TripoSG, Step1X-3D** | Not verified this round | Earlier open shape models; superseded in quality by TRELLIS.2 [secondary] |

### 5.3 Quality for architecture vs objects, and engravings of lost buildings

- **Objects and props** (azulejo-clad fountains, a carriage, a caravel, a statue, a sedan chair, a market stall): **high wow**. Paid Tripo, Meshy and Rodin produce usable textured meshes in 1-3 minutes.
- **Architecture:** good on **compact, symmetric pieces** (a portal, a tower with dome, a chafariz, a pelourinho, a window bay). **Weak on whole façades and complexes:**
  - the models compress depth;
  - they hallucinate the unseen sides;
  - they ignore scale and repeated bays;
  - texture is baked-in "painted" light;
  - window counts and proportions drift.
- **From an engraving or painting of a lost building, it is possible, but only as an input to a human-reviewed rebuild.** Engravings carry false perspective, artistic licence, hatching (which the model reads as geometry noise) and only one viewpoint. The L'Aquila 2025 study on archive photos found accuracy depends on "image resolution, detail clarity, and architectural symmetry", with problems on "irregular structures and low-quality historical images". A CEUR paper tested OpenAI + Meshy for archaeological reconstruction, with mixed reliability.
- **What works in practice [guess, consistent with the sources]:**
  1. Cross-reference several sources (Grande Panorama tile panel, Dirk Stoop engraving, Museu de Lisboa drawing and maqueta, Tinoco plan).
  2. Build **massing procedurally** in Blender from plan dimensions.
  3. Use image-to-3D only on **cropped, perspective-corrected, cleaned-up details**. Optionally pass the crop through an image model first to turn hatching into a shaded render; flag this as a hallucination risk.
  4. Assemble, unify the materials (azulejo, lioz limestone, roof tiles) and bake.
  5. Present it in-app as a "reconstruction hypothesis" with its sources.

---

## 6. Capture: photogrammetry and Gaussian splatting

### 6.1 Capture apps

| Tool | Output | Price / licence | Notes |
|---|---|---|---|
| **RealityScan 2.x** (Epic, ex-RealityCapture; 2.2, Jun 2026) | Photogrammetry meshes (desktop and mobile) | **Free under $1M annual gross revenue**; $1,250/seat/yr above [verified site] | Best free desktop photogrammetry. Facades from many photos; drone or pole for roofs. |
| **Scaniverse** (Niantic Spatial) | Mesh + **splats (SPZ, PLY)**, on-device | Classic mode free. **Commercial resale rights only in Pro/Enterprise** (Plus $20, Pro $50/mo) [verified pricing page, partly secondary] | SPZ is Niantic's open splat format, adopted in glTF compression drafts. |
| **Polycam** | LiDAR/photo mesh, splats | Free (GLTF export only on LiDAR), Basic $30/mo, Business $400/yr [secondary, conflicting] | Easy; check commercial terms per plan. |
| **KIRI Engine** | Photo/LiDAR mesh, 3DGS incl. Android, "mesh-inclusive splats" | Free tier; Pro about $10-18/mo [secondary, conflicting] | Blender 3DGS render add-on. |
| **Postshot** (Jawset) | Desktop splat training | **Free = personal/education, no PLY export (since Mar 2026); Postshot Plus about $99/yr for commercial** [secondary] | High quality on your own GPU. |
| **Luma** | Capture app still exports old scans | Genie and Flythroughs sunset (1 Jan 2026) | Do not build on it. |
| **Original INRIA 3DGS code** | – | **Non-commercial licence** | Trap if a pipeline silently uses it. Aras-p's README warns about this. |

**Drones over Lisbon's riverfront** are heavily restricted (airport proximity) [guess, not researched]. Check ANAC/AAN rules before planning roof captures, or use the DGT LiDAR DSM for roofs instead.

### 6.2 Splats in Unity on mobile

- **aras-p/UnityGaussianSplatting** (MIT; v2.0 loads PLY and SPZ 1-4):
  - D3D12, Metal and Vulkan only, **no OpenGL ES**;
  - "mobile may or may not work… not tested on mobile or web and probably doesn't work there";
  - "not planning any significant further development" (Nov 2026);
  - 28-60 bytes per splat in memory [verified README].
- **UnitySplats** (redmond418): Unity 6 package covering Built-in, URP and HDRP; PLY, SOG, SPZ and GLB; runtime loading; GPU or CPU sorting; claims XR, mobile and WebGL 2; minimum GLES 3.1; prefer Vulkan [secondary, README].
- **GaussPlatUnity** (denisislamov): URP, "mobile and web first", SPZ/PLY; the author has not yet measured on real phones [secondary].
- **XGRIDS LCC Unity SDK:** mobile Android/iOS, tied to the LCC format.
- A third-party guide estimates about **200-500k splats for 30 fps** on current phones [secondary, unsourced].
- **Standard:** Khronos **KHR_gaussian_splatting** reached release candidate in Feb 2026. One secondary source says it was ratified on 3 Sep 2026 [unverified]. SPZ compression is a nested draft extension.
- **Verdict:** splats in the Unity AR app are a **spike, not a foundation**. Test UnitySplats on the target mid-range Android (Vulkan) and iPhone with about 300k splats before committing.

### 6.3 Splats on the web (three.js Lab)

- **Spark 2.x** (sparkjs.dev, World Labs, MIT [guess]): three.js integration, LOD + streaming since 2.0 (Apr 2026), "fast even on low-powered mobile devices" [vendor claim]. A WebGPU path ("Radix") is experimental.
- Alternatives: PlayCanvas/SuperSplat (SOG format), gsplat.js [not re-checked].
- **Lab rule:** only show splats in the Lab once the Unity path (UnitySplats or another) is verified on a device. Otherwise the Lab promises an effect the app cannot ship.

---

## 7. Procedural and manual: Blender, add-ons, and the Blender MCP pipeline

### 7.1 Blender add-ons for buildings

- **Buildify** (Pavel Oliva): free Geometry Nodes library that builds modular buildings from footprints. It can dress Blosm/OSM footprints into whole streets. Compatibility with Blender 4.x/5.x is not confirmed.
- **Auto-Building** (Julien Gauthier): GN generator with facade and roof scattering, pillars and modular roofs.
- **MBG** (about $150): facade layout and window/door distribution.
- **Procedural Building Generator** (Blender Market).
- **SkyscrapX.**
- **BRiCKiTECT** (Blender 4.0-4.4).

**Fit for Lisbon (Pombaline and Baroque) [guess]:** none ships Pombaline presets. The winning approach is a **custom Geometry Nodes "Pombaline block" kit**:
- standardised bays, cantaria window frames, azulejo façade material slots, mansard roofs;
- authored once by a human artist, then instanced by Claude across OSM footprints with DGT heights.

Pombaline Baixa is highly regular, which makes it ideal for this.

### 7.2 What the Blender MCP in this session can do

From the session's MCP instructions:
- `execute_blender_code` (full bpy);
- `look` (viewport capture);
- `get_scene_info`, `get_addon_status`;
- `search_assets` / `import_asset` (Poly Haven, Sketchfab, Poly Pizza);
- `generate_3d` (one textured model from text or an image, 1-3 min, Hyper3D Rodin or Hunyuan3D, "may cost the user a credit");
- `generate_gaussian_world`.

The upstream project (ahujasid/blender-mcp, now `mcp-for-blender` on PyPI) documents Hyper3D Rodin, Hunyuan3D, Sketchfab and Poly Haven. Newer listings mention Tripo. Separate official servers exist for Meshy (`@meshy-ai/meshy-mcp-server`) and Tripo (`tripo-mcp`).

**Licence notes for this MCP:**
- (a) `generate_3d` through **Hunyuan** uses the Tencent hosted API. Its EU terms are unverified, and the open-weight licence excludes the EU. **Prefer Rodin on a paid plan, or Tripo/Meshy MCP.**
- (b) Hyper3D's built-in free trial key is limited per day, and commercial rights depend on the plan.
- (c) `import_asset` from Sketchfab: **record each model's licence**, and filter out NC and ND models.

### 7.3 End-to-end agent pipeline (Claude + MCPs), with human gates

| # | Step | Who | Tools |
|---|---|---|---|
| 1 | **Source dossier:** collect engravings, panels, plans and photos. Record URL, author, date and licence for each. Flag gaps and conflicts. | Claude | Web search/fetch, Commons/BND/Europeana APIs |
| 2 | **Gate A: historian reviews the dossier and picks the canonical sources.** | **Human** | – |
| 3 | **Massing:** script the footprint, storey heights, bays and roofs from the plans in bpy. Standing buildings use OSM footprint + DGT LiDAR height. | Claude | `execute_blender_code` |
| 4 | **Camera-match:** set a Blender camera to the engraving's viewpoint, overlay the image and iterate until the silhouettes align. | Claude | `execute_blender_code`, `look` |
| 5 | **Gate B: historian reviews the massing against the sources** (cheap to fix now). | **Human** | renders from `look` |
| 6 | **Details:** crop and clean engraving parts, then `generate_3d` / Tripo / Meshy MCP for portals, domes, statues and fountains. Generic props come from Poly Haven / Poly Pizza. | Claude | `generate_3d`, `search_assets`, `import_asset`, Tripo/Meshy MCP |
| 7 | **Assembly + materials:** scale generated parts with the reported bounding boxes, snap them to the massing, and apply a shared material library (lioz, azulejo, telha, wood). | Claude (+ artist polish) | bpy |
| 8 | **Optimisation:** remesh/decimate, UV, bake to 1-3 texture sets, build LOD0/1/2, check triangle and texture budgets. | Claude | bpy |
| 9 | **Export + compress:** GLB → `gltf-transform` (meshopt or Draco, KTX2 ETC1S/UASTC, dedup, prune) → glTF Validator. | Claude | CLI (Bash) |
| 10 | **Test:** load in the three.js Lab and in Unity (glTFast) on device; screenshot. | Claude + human on device | Lab, Unity MCP |
| 11 | **Gate C: final historical and art sign-off.** In-app label: "reconstruction based on…". | **Human** | – |
| 12 | **Provenance JSON** per asset: sources, licences, AI tools and versions, reviewers, confidence level. | Claude | – |

---

## 8. Delivery chain for mobile AR (Unity 6) and the Lab (three.js)

**Format.** One **GLB** per asset (glTF 2.0, PBR metallic-roughness).

**Geometry compression:**
- **EXT_meshopt_compression** (gltfpack / gltf-transform) decodes fast and also compresses animation. **Draco** gives slightly smaller static meshes but decodes more slowly [general knowledge].
- glTFast supports both, through separate packages:
  - **Draco for Unity** (`com.unity.cloud.draco`, ≥ 5.4.0 for glTFast 6.15);
  - **meshoptimizer decompression for Unity** (described as preview in a 2025 Unity forum post) [verified docs, secondary on preview status].
- **Trap:** gltfpack silently marks meshopt as *required*. Install the matching package, or the file will not load.

**Textures.** **KTX2 / Basis Universal** (`KHR_texture_basisu`) through **KTX for Unity**:
- ETC1S for albedo and ORM (small);
- UASTC for normals and hero albedo (quality).

KTX2 stays compressed on the GPU, which saves memory on phones. Three.js uses `KTX2Loader`, `DRACOLoader` and `MeshoptDecoder`.

**Budgets for mid-range phones** [guess, engineering rule of thumb; anchors: Apple Quick Look guidance of about 100k triangles and 2048² textures, reported in Apple forums]:

| Asset class | LOD0 triangles | Textures | GLB size (compressed) |
|---|---|---|---|
| Hero lost building (seen at 5-50 m) | 80-150k (split into 2-4 meshes) | 2-4 × 2048² KTX2 sets + shared tiling materials | 8-15 MB |
| Standing building / facade | 20-60k | 1-2 × 2048² | 2-6 MB |
| Prop / object | 3-20k | 1 × 1024² | 0.3-2 MB |
| Square / street block | 100-250k total, heavy instancing | Trim sheets + atlases | 5-20 MB |
| Whole scene on screen | ≤ 300-500k triangles, ≤ 100-150 draw calls, ≤ 300 MB GPU textures | – | – |

LODs: 2-3 levels at about 50% / 15%, plus impostor or billboard for far squares.

**Unity loading.**
- **Option A (recommended): raw GLB per wall + glTFast at runtime.**
  - The same file serves the Lab and the app.
  - Hot-updatable from a CDN without an app build.
  - Simple provenance.
  - Downsides: materials map to glTFast shaders (URP supported), and import is costed at runtime.
- **Option B: Addressables (asset bundles) per wall.**
  - Unity-native prefabs with custom shaders, lightmaps and LOD groups.
  - Smaller and faster to instantiate.
  - Downsides: must be rebuilt per Unity version and platform, and cannot be reused in the Lab.
- **Hybrid [guess, best]:** GLB as the source of truth. CI imports it at build time (glTFast editor import) into Addressables for the app and serves the same GLB to the Lab. Download per wall on first approach, cache on device (your own content, so no licence issue), and prefetch neighbouring walls.

---

## 9. Recommended tiered workflow for TileStories

### Tier A: hero LOST buildings (Paço da Ribeira, Ópera do Tejo, Patriarcal, Torre do Rei / Terzi tower)
- **Tools:**
  - partnership first (Museu de Lisboa maqueta and 22-building 3D exhibit; Univ. Évora CHAIA);
  - otherwise the §7.3 pipeline: Blender + custom GN kit, Tripo P2/Meshy 7.1/Rodin 2.5 (paid) for details, TRELLIS.2 (MIT) as a free/local option, gltf-transform.
- **Cost:** AI credits about $5-30 per building (10-40 detail generations) [guess]. 2-5 days of Claude-assisted work + 0.5-1 day of historian review [guess]. Commissioning an artist instead would cost about €1.5-5k per building [guess].
- **Time:** 1-2 weeks elapsed per building including review.
- **Wow:** high, once the materials are unified and baked. The story value is also highest here.
- **Licence risk:** low with paid-tier generators, PD sources and an MIT model. **High** if Hunyuan open weights, CyArk data or Google tiles creep in.
- **Claude automates:** dossier, massing, camera-match, detail generation, assembly, optimisation, export, validation, provenance.
- **Humans do:** source choice, massing and final accuracy review, art polish of the facade rhythm and silhouettes.

### Tier B: EXISTING buildings (Arco da Rua Augusta, Sé, Igreja de São Roque, Casa dos Bicos, tile-clad façades)
- **Tools:**
  - RealityScan 2.x (free < $1M), with photos from the street plus pole;
  - or Scaniverse Pro / KIRI for quick mesh and splat;
  - or DGT LiDAR (CC BY) + OSM footprint + GN facade kit for clean stylised versions;
  - a CC0/CC BY Sketchfab model if one exists.
- **Cost:** $0-50 per building; 0.5-2 days (capture, clean, retopo, bake) [guess].
- **Wow:** photoreal (scan) or clean stylised (procedural).
- **Licence risk:**
  - low if you capture it yourself;
  - check image rights inside private buildings or museums;
  - give DGT and OSM attribution;
  - Scaniverse commercial use needs Pro.
- **Claude automates:** cleanup scripts, decimation and baking, LiDAR-to-mesh roof extraction, procedural rebuild, export.
- **Humans do:** on-site capture, permissions, quality check.

### Tier C: small OBJECTS and props (fountains, carriages, ships, statues, market goods, azulejo panels as relief, street furniture)
- **Tools:**
  1. Poly Haven (CC0), Smithsonian CC0, Sketchfab CC0/CC BY via `search_assets`;
  2. then paid Tripo P2 (quads, face budget) or Meshy 7.1 through MCP;
  3. TRELLIS.2 or SAM 3D for free/local work; Stable Fast 3D for instant drafts (under $1M revenue).
- **Cost:** $0 (library) or about $0.25-0.80 per generation; minutes each.
- **Wow:** high for organic and ornamental objects; medium for mechanical ones.
- **Licence risk:** low on paid tiers with per-model licence logging. **The free tiers are the trap.**
- **Claude automates:** almost everything (search, generate, scale, optimise, export).
- **Humans do:** spot-check for period plausibility (no 19th-century items in a 1700 scene).

### Tier D: whole SQUARES and STREETS (Terreiro do Paço before and after 1755, Rossio, Baixa grid, Alfama alleys)
- **Tools:**
  - OSM (Blosm **OSM mode** or OSM2World GLB, or Cadmapper ≤ 1 km² free, ODbL) + DGT LiDAR DSM/DTM for heights and terrain;
  - GN facade kit (Buildify-style) + trim sheets;
  - optional Marble/World Labs splat or Scaniverse splat for Lab ambience only;
  - Google 3D tiles only as a live online backdrop, if ever.
- **Cost:** $0-100 per square; 1-3 days [guess].
- **Wow:** medium-high with good materials and light. Pombaline regularity suits procedural generation very well.
- **Licence risk:** **ODbL attribution and possible share-alike of the derived database.** Google, Cesium and Mapbox are forbidden for shipped geometry.
- **Claude automates:** fetching OSM and LiDAR tiles, building massing with heights, instancing facades, LODs, export.
- **Humans do:** historical street layout for lost periods (pre-1755 street grid ≠ OSM), art direction.

### 9.1 Comparison table

| Tier / route | Main tools | Cost per model | Time | Wow (1-5) | Licence risk | Automatable by Claude + MCP | Human must |
|---|---|---|---|---|---|---|---|
| A: partner reconstruction (Museu de Lisboa, CHAIA) | Licence + convert + optimise | Negotiated | Weeks (paperwork) | 4-5 (expert-accurate) | Low once contracted | Conversion, optimisation | Negotiate, review |
| A: hybrid rebuild (massing + AI details) | Blender MCP, Tripo/Meshy/Rodin paid, TRELLIS.2, gltf-transform | $5-30 + 2-5 days | 1-2 weeks | 4-5 | Low (paid tiers, PD sources) | ~70-80% [guess] | Sources, 2 accuracy gates, polish |
| A: single-image AI of the whole building | Any image-to-3D | ~$0.5 | Minutes | 2 (looks plausible, historically wrong) | Low-medium | 100% | **Reject for heroes**; OK as a concept sketch |
| B: photogrammetry | RealityScan 2.x, phone/pole | $0-50 | 0.5-2 days | 5 (photoreal) | Low | Processing, cleanup, export | Capture on site, permissions |
| B: LiDAR + OSM + procedural | DGT CC BY, OSM, GN kit | $0-20 | 0.5-1 day | 3-4 | Low (attribution) | ~90% | Kit authoring once, QA |
| C: CC0 library | Poly Haven, Smithsonian, Sketchfab CC0 | $0 | Minutes | 3-5 | Very low (log licence) | ~100% | Period check |
| C: AI generation | Tripo P2 / Meshy 7.1 / Rodin 2.5 paid; TRELLIS.2 | $0.25-0.80 | 1-3 min | 3-5 | Low on paid; **trap on free** | ~100% | Period check |
| D: OSM + LiDAR + procedural | Blosm-OSM / OSM2World / Cadmapper, DGT, GN | $0-100 | 1-3 days | 3-4 | ODbL obligations | ~80% | Historic layout, art direction |
| D: splat capture (Lab ambience) | Scaniverse Pro, Postshot Plus, Spark | $0-50/mo | Hours | 5 on web; Unity mobile unproven | Medium (plan terms; INRIA code) | Processing | Capture, device test |
| D: Google 3D Tiles | Map Tiles API / Cesium | $6 per 1k sessions | – | 5 visually | **Forbidden** offline, extraction or derivation | – | Avoid except as a live backdrop |

---

## 10. Licence traps (explicit list)

1. **Google Photorealistic 3D Tiles:** no offline use, no caching beyond the HTTP headers, no extraction, no "build 3D … models", no measuring. Your objects must not be "derived by hand or machine" from the tiles. **Blosm's Google import and any "rip Google Earth" tool are out.**
2. **Cesium ion content:** "may not copy, store, or redistribute any portion of Cesium Data Output". Bundling ion in a commercial product needs an integration licence.
3. **Mapbox:** revocable licence; content must be destroyed on termination; no shippable geometry. The Unity SDK is stalled.
4. **Hunyuan3D open weights:** the licence territory **excludes the EU** → unlicensed in Portugal. Also check the hosted Tencent API terms before using `generate_3d` with Hunyuan.
5. **CyArk / Open Heritage 3D:** CC BY-NC. No commercial use without a separate deal.
6. **Sketchfab:** NC and ND licences are common on heritage scans. BY-SA forces share-alike on the model. Some Portuguese uploads add "no generative-AI training" notes. Log every licence and archive the page.
7. **AI free tiers:** Meshy free = CC BY 4.0 (attribution), no API. Tripo free is disputed (non-commercial or CC BY). Rodin commercial use depends on the plan. World Labs export and commercial use need Pro. **Generate production assets only on paid plans, and keep invoices and plan screenshots.**
8. **Scaniverse:** commercial resale only on Pro/Enterprise. **Postshot:** commercial use needs Plus. **INRIA 3DGS code:** non-commercial.
9. **Stability (SF3D/SPAR3D):** free only under $1M revenue.
10. **OSM (ODbL):** attribution in the app is mandatory. Recipients may request the derived OSM database. Keep OSM-derived data separable from your own art.
11. **Archive images:** the old artwork is PD, and DL 47/2023 makes non-original reproductions free. However, *archive-made* photos and platform terms (Google Arts & Culture viewer, Arquivo Municipal) may still restrict reuse. Use Commons or BND files, or get written permission.
12. **AI outputs may have no copyright** in some jurisdictions (US Copyright Office, Part 2 report, Jan 2025). Competitors could copy pure-AI models. Human-authored assembly and texturing strengthen ownership [general knowledge].

## 11. Not verified, or guesses

- Exact current plan prices for Tripo, Polycam, KIRI, Hyper3D and CSM (the sources conflict). Check the live pricing pages before buying.
- Tripo per-model credit cost (about 40 credits per textured model) and the derived about $0.27.
- Whether Hyper3D's terms grant full ownership on Creator vs Business (the page was not fully readable).
- Tencent Cloud hosted Hunyuan3D terms for EU users.
- KHR_gaussian_splatting ratification date (3 Sep 2026, one secondary source).
- Spark's licence (assumed MIT) and the latest version (2.1-2.4).
- Mobile frame rates for UnitySplats / GaussPlatUnity (no benchmarks published).
- Google 3D Tiles coverage quality over Lisbon.
- Licence of the OSM2World tool, and the TopoExport commercial-use answer.
- Whether the Museu de Lisboa's 22 building models or CHAIA's models can be licensed (needs contact).
- All cost, time and budget figures marked [guess] are engineering estimates.
- Drone rules over central Lisbon (not researched).
- The backend of the session's `generate_gaussian_world` (assumed World Labs Marble).

---

## 12. Sources

**Google / Cesium / Mapbox / OSM**
- Google Map Tiles API policies: https://developers.google.com/maps/documentation/tile/policies
- Google Map Tiles API usage and billing: https://developers.google.com/maps/documentation/tile/usage-and-billing
- Google Cloud blog FAQ on Photorealistic 3D Tiles: https://cloud.google.com/blog/products/maps-platform/commonly-asked-questions-about-our-recently-launched-photorealistic-3d-tiles
- Pricing summary (secondary, Mar 2026): https://nicolalazzari.ai/articles/understanding-google-maps-apis-a-comprehensive-guide-to-uses-and-costs
- Cesium ion Terms of Service (Aug 2025): https://cesium.com/legal/terms-of-service/
- Cesium terms for Google: https://cesium.com/legal/terms-for-google/
- Cesium content usage guide: https://cesium.com/learn/ion/content-usage-and-attribution-guide/
- Cesium for Unity supported platforms: https://cesium.com/learn/cesium-unity/ref-doc/supported-platforms.html
- Mapbox ToS: https://www.mapbox.com/legal/tos
- Mapbox offline docs: https://docs.mapbox.com/help/dive-deeper/mobile-offline.md
- Mapbox Unity docs: https://docs.mapbox.com/unity/maps/guides/
- OSMF Licence and Legal FAQ: https://osmfoundation.org/wiki/Licence_and_Legal_FAQ
- OSMF Attribution guideline: https://osmfoundation.org/wiki/Attribution
- OSM community, ODbL in 3D: https://community.openstreetmap.org/t/odbl-in-the-3d-topic/62486
- Blosm: https://github.com/vvoovv/blosm
- Blosm Google 3D cities wiki: https://github.com/vvoovv/blosm/wiki/Import-of-Google-3D-Cities
- Blosm Pro: https://prochitecture.gumroad.com/l/blosm
- OSM2World FOSDEM 2026 slides: https://fosdem.org/2026/events/attachments/BMMGNT-osm2world_3d_rendering_openstreetmap_data/slides/266053/osm2world_49jn01v.pdf
- OSM2World default style (CC0): https://tiles.osm2world.org/styles/default/README.md
- Cadmapper home: https://cadmapper.com/
- Cadmapper terms: https://cadmapper.com/terms
- TopoExport: https://topoexport.com/

**Libraries and heritage**
- Sketchfab, "what you need to know now that Fab's live": https://sketchfab.com/blogs/community/sketchfab-update-what-you-need-to-know-now-that-fabs-live/
- Epic, migrating assets to Fab: https://dev.epicgames.com/documentation/fab/migrating-assets-to-fab
- 80.lv on Sketchfab migration: https://80.lv/articles/historians-are-concerned-about-epic-games-sketchfab-to-fab-migration
- Cinevva free 3D sites 2026: https://app.cinevva.com/guides/free-3d-model-sites
- Poly Haven: https://polyhaven.com
- Smithsonian Open Access FAQ: https://www.si.edu/openaccess/faq
- Smithsonian CC0 3D: https://3d.si.edu/cc0
- CyArk Data Use Policy: https://www.cyark.org/data-use-policy
- Open Heritage 3D FAQ: https://openheritage3d.org/faq
- Europeana 2025 Public Domain Charter: https://leuven2012.europeana.eu/files/Europeana_Professional/IPR/the_2025_europeana_public_domain_charter.pdf
- Europeana, 3D models and rights management: https://leuven2012.europeana.eu/post/3d-models-and-rights-management-report
- Portuguese Sketchfab accounts: https://sketchfab.com/centrodevirtualizacao , https://sketchfab.com/az.redeazulejo , https://sketchfab.com/mec_ist , https://sketchfab.com/ERAarqueologia , https://sketchfab.com/geodrone/models , https://sketchfab.com/3d-models/campo-das-cebolas-lisboa-99f92efbbbb749319d5c17fd2ce8eb75

**Lisbon / Portugal**
- Lisboa Aberta, Arquitetura Civil: https://dados.cm-lisboa.pt/vi/dataset/arquitectura-civil
- Lisboa Aberta, buildings tag: https://dadosabertos.cm-lisboa.pt/en/tag/Edif%C3%ADcios
- IST CityGML thesis (R. Salero): https://fenix.tecnico.ulisboa.pt/downloadFile/1126295043837309/Dissertacao%20Rafael%20Salero.pdf
- DGT LiDAR webinar (Jul 2025): https://www.dgterritorio.gov.pt/sites/default/files/ficheiros-artigos/Apresentacoes/2025/5-Webinar_LiDAR_15jul2025.pdf
- SNIG meeting (Dec 2025): https://snig.dgterritorio.gov.pt/sites/default/files/documentos/895/Reuniao-37-CO-SNIG_R27-CCC_17dezembro2025.pdf
- GMT tutorial, DGT LiDAR: https://www.generic-mapping-tools.org/GMTjl_doc/tutorials/dgt_lidar/tut_dgt_lidar.html
- Museu de Lisboa, maqueta: https://museudelisboa.pt/en/events/model-Lisbon-before-1755-earthquake
- Time Out on Palácio Pimenta: https://www.timeout.pt/lisboa/pt/coisas-para-fazer/museu-de-lisboa-palacio-pimenta-reabre-com-nova-exposicao-de-longa-duracao
- Museu de Lisboa, "Vista de Lisboa… palacio… vespara do terremoto": https://museudelisboa.pt/en/collections/drawing/vista-de-lisboa-en-se-reprezenta-o-palacio-de-sa-magestade-fedilissima-conforme-estava-na-vespara-d-terumoto-de-1755
- City and Spectacle (UÉvora): https://rdpc.uevora.pt/handle/10174/20735
- City and Spectacle (UCP): https://ciencia.ucp.pt/en/publications/city-and-spectacle-a-vision-of-pre-earthquake-lisbon/
- lisbon-pre-1755-earthquake.org: https://lisbon-pre-1755-earthquake.org/category/projects/
- ThESEUS Ribeira Palace: https://www.theseus.uevora.pt/projects.html
- Grande Panorama de Lisboa (Google Arts & Culture): https://artsandculture.google.com/asset/grand-panorama-of-lisbon-ribeira-royal-palace/zAEzUKmNN9GdGg
- Grande Panorama de Lisboa (MNAz): https://www.museunacionaldoazulejo.pt/en/vista-lisboa
- Arquivo Municipal de Lisboa on Google Arts & Culture: https://artsandculture.google.com/partner/arquivo-municipal-lisboa
- DL 47/2023 transposition (Europeana wiki): https://europeana.atlassian.net/wiki/spaces/EF/pages/2406187359
- DL 47/2023 transposition (Morais Leitão alert): https://www.mlgts.pt/en/knowledge/legal-alerts/Legal-Alert-Transposition-of-Directives-EU-2019789-and-2019790-into-Portuguese-law/24285/

**AI 3D generation**
- 3D AI Studio price comparison (checked 1 Nov 2026): https://www.3daistudio.com/3d-generator-ai-comparison-alternatives-guide/ai-3d-generator-pricing-compared
- Cinevva AI 3D timeline 2026: https://app.cinevva.com/guides/ai-3d-model-generation-timeline-2026
- Tripo developer billing: https://developers.tripo3d.com/en/docs/billing.md
- Tripo models v3.1: https://developers.tripo3d.com/en/models/v3-1
- Tripo commercial-use blog: https://www.tripo3d.ai/blog/commercial-use-ai-3d-models
- Tripo P2.0 (VoxelMatters): https://www.voxelmatters.com/tripo-ai-launches-p2-0-model-to-generate-native-quad-meshes-for-production-pipelines/
- Tripo P2.0 test (Digital Production): https://digitalproduction.com/2026/09/29/tripo-p2-0-put-quad-mesh-generation-to-the-test/
- Tripo MCP: https://glama.ai/mcp/servers/VAST-AI-Research/tripo-mcp
- Meshy pricing docs: https://docs.meshy.ai/pricing
- Meshy MCP guide: https://www.meshy.ai/tutorials/meshy-mcp-guide
- Meshy MCP repo: https://github.com/meshy-dev/meshy-mcp-server
- Meshy AI integration docs: https://docs.meshy.ai/en/api/ai
- Hyper3D pricing: https://hyper3d.ai/pricing
- Hyper3D terms: https://hyper3d.ai/legal/terms
- Krea Rodin 2.5: https://www.krea.ai/docs/api-reference/3d/rodin-v25.md
- fal Rodin 2.5: https://fal.ai/models/fal-ai/hyper3d/rodin/v2.5/llms.txt
- Rodin Gen-2.5 launch: https://www.barchart.com/story/news/2134263/hyper3d-launches-rodin-gen-2-5-bringing-sculpt-level-detail-and-production-control-to-ai-3d-generation
- Luma Genie sunset (radiancefields): https://radiancefields.com/luma-ai
- Luma 3D Capture app store notice: https://apps.apple.com/MX/app/id1615849914
- CSM pricing: https://www.csm.ai/pricing
- World Labs API pricing: https://docs.worldlabs.ai/api/pricing
- World Labs splat export: https://docs.worldlabs.ai/marble/export/gaussian-splat/index.md
- TRELLIS.2 model card: https://huggingface.co/microsoft/TRELLIS.2-4B
- Hunyuan3D-2 licence: https://huggingface.co/tencent/Hunyuan3D-2/blob/main/LICENSE
- Hunyuan 3D licence (scancode): https://scancode-licensedb.aboutcode.org/tencent-hunyuan-3d-2.0-cla.html
- Stable Fast 3D announcement: https://stability.ai/news/introducing-stable-fast-3d
- Stability licence: https://stability.ai/license
- SPAR3D: https://huggingface.co/stabilityai/stable-point-aware-3d
- SAM licence (Roboflow): https://roboflow.com/model-licenses/segment-anything-3
- SAM 3 licence file: https://huggingface.co/facebook/sam3/blob/main/LICENSE
- AI from archive photos, L'Aquila 2025: https://disegnarecon.univaq.it/index.php/disegnarecon/article/view/1357
- CEUR OpenAI + Meshy heritage paper: https://ceur-ws.org/Vol-4295/paper11.pdf
- Coloring the Past (TU Dresden): https://fis.tu-dresden.de/portal/en/publications/coloring-thepast-neural-historical-monuments-reconstruction-fromarchival-photography(fb22144a-e9a0-40dd-9223-741003772ec0).html
- US Copyright Office AI Part 2 report: https://www.copyright.gov/ai/Copyright-and-Artificial-Intelligence-Part-2-Copyrightability-Report.pdf

**Capture and splats**
- RealityScan: https://www.realityscan.com/
- RealityScan 2.2: https://radiancefields.com/realityscan-2.2-adds-360-and-amd-gpu-support
- Niantic Spatial / Scaniverse pricing: https://www.nianticspatial.com/pricing
- Polycam vs Scaniverse (2026): https://www.skyebrowse.com/news/posts/polycam-vs-scaniverse
- Splat apps guide: https://polyvia3d.pages.dev/guides/best-gaussian-splatting-apps
- KIRI Android 3DGS: https://www.kiriengine.app/blog/3d-gaussian-splatting-now-available-on-android-for-the-first-time
- aras-p UnityGaussianSplatting: https://github.com/aras-p/UnityGaussianSplatting
- UnitySplats: https://github.com/redmond418/UnitySplats
- GaussPlatUnity: https://github.com/denisislamov/GaussPlatUnity
- XGRIDS LCC Unity SDK: https://github.com/xgrids/LCC-Unity-SDK
- Splats in Unity and Unreal guide: https://polyvia3d.pages.dev/guides/gaussian-splatting-unity-unreal
- glTF splats (CG Channel, Feb 2026): https://www.cgchannel.com/2026/02/3d-gaussian-splats-are-being-added-to-the-gltf-standard/
- radiancefields on Khronos: https://radiancefields.com/platforms/the-khronos-group
- Spark: https://github.com/sparkjsdev/spark
- Spark docs: https://sparkjs.dev/docs/overview/
- Spark Radix: https://radiancefields.com/spark-radix-brings-webgpu-splat-rendering-to-threejs

**Blender and pipeline**
- Blender MCP: https://github.com/ahujasid/blender-mcp
- Buildify (CG Channel): https://www.cgchannel.com/2022/07/download-free-blender-3d-building-generator-buildify/
- Auto-Building (80.lv): https://80.lv/articles/julien-gauthier-s-procedural-building-generator-for-blender-updated
- MBG: https://superhivemarket.com/products/mbg-building-geometry-nodes
- glTFast installation (packages): https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.9/manual/installation.html
- glTFast changelog: https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.15/changelog/CHANGELOG.html
- Unity forum on Draco/meshopt in glTFast: https://discussions.unity.com/t/how-to-load-draco-compressed-gltfs-in-gltfast/1552913
- Apple forum on USDZ sizes: https://developer.apple.com/forums/thread/693867
- Sketchfab glTF/USDZ help: https://help.sketchfab.com/en/articles/16152669-gltf-glb-and-usdz
- gltf-transform: https://gltf-transform.dev
