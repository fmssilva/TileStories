# Media sourcing: 3D models, video and their organisation (version 0, 2026-11-17)

The synthesis of three research reports, for the developer's decisions and for P5 / P6 / after the merge:
- `R1_3d_models.md`: 3D sourcing, generation, capture and delivery.
- `R2_video_animation.md`: AI video, runtime animation, delivery and sound.
- `R3_features_organisation.md`: the features and how the app and the framework organise them.

Prices, plans and leaderboards are as of November 2026. Each report marks its guesses and cites its sources.

## 1 · The recommendation in one page

**3D: four tiers, never one tool** (R1 §9).

| Tier | Route | Cost / model | Human gate |
|---|---|---|---|
| A · Lost hero buildings (Paço da Ribeira, Ópera do Tejo, Patriarcal) | 1. a partner model (the Museu de Lisboa's pre-1755 city model; CHAIA / Univ. Évora's "City and Spectacle")<br>2. otherwise a hybrid: Claude builds the massing in Blender (Blender MCP) from plans, AI image-to-3D makes the details (portals, domes), and the result is optimised | negotiated, or $5-30 + 2-5 days | historian, at two gates |
| B · Standing buildings | RealityScan photogrammetry (free under $1M revenue), or DGT LiDAR + OSM + a procedural Pombaline facade kit | $0-50 | capture on site, permissions |
| C · Objects and props | CC0 first (Poly Haven, Smithsonian, Sketchfab CC0), then paid Tripo / Meshy / Rodin | $0-0.80 | period check |
| D · Squares and streets | OSM (ODbL) + DGT LiDAR (CC BY 4.0) + procedural, never Google or Cesium geometry | $0-100 | historic layout, art direction |

- A whole building made by AI from one engraving looks plausible and is historically wrong. Use it as a sketch only, never as a hero.
- **Delivery:** GLB with meshopt or Draco compression, KTX2 textures and 2-3 LODs, loaded per wall (glTFast in Unity). The same GLB serves the Lab, as `.glb.js` on the host.
- **Gaussian splats:** fine on the web (Spark), but unproven on phones in Unity. They stay a Lab ambience until a device test passes.

**Video and animation: shaders first, AI video for real movement** (R2 §7).

| Use | Chain | Cost / clip | On the phone |
|---|---|---|---|
| Living tiles | a shader (flow map, glints, parallax) over the tile photo; Wan VACE masked video only when needed | $0-4 | shader textures, or a 6 s stacked-alpha H.264 (0.5-2 MB) |
| A painted square comes alive | Gemini Omni 1.2 Flash (Arena #1 for image-to-video, $0.07-0.10/s); Kling / Seedance as the fallback | $5-12 | H.264 10 s on an AR quad, with the grout overlay (2-4 MB) |
| A lost building | a keyframe by Nano Banana Pro / GPT Image, then a first-to-last-frame video, or a depth-parallax still | $10-20 + historian | H.264 8 s (1-4 MB) |
| A card hero cinemagraph | a shader, or a short 720p clip | $0-2 | ~720×900, 5 s, through a RenderTexture (0.5-1 MB) |
| A story clip | Kling / Seedance + ElevenLabs voice, sound effects and music | $10-30 | H.264 + AAC 1080p 15 s, streamed (4-8 MB) |

- **No model keeps the tile grid.** Animate the painting without its grout lines, lay a static grout and glaze layer over it in the shader, and lock the colours to the panel's cobalt palette.
- **Loops:** let the motion run naturally, then ping-pong or crossfade it with ffmpeg.
- **Transparency in Unity:** "stacked alpha" H.264 (the colour on top, the matte below, one shader). Every phone plays it, and the Lab uses the same file. Check it on a device.

**Organisation: a Media Library with provenance and review** (R3 §4).
- One record per asset:
  - where it comes from and its licence;
  - whether AI made it (model, prompt, seed);
  - the evidence, and how sure we are;
  - its versions and LODs;
  - a still image for Reduce Motion;
  - its disclosure label;
  - its review state (Draft → In review → Approved → Retired);
  - its pack tier (Essential / Full / Showcase).
- Only approved assets ship: a build check, like the voice coverage test.
- **The law:** EU AI Act Article 50 has applied since 2 Aug 2026. Every reconstruction carries a small "Reconstruction" tag, plus the EU icon when AI took part, and one tap opens "How we know". Every AI clip carries a C2PA manifest.
- **The visitor's rule, "lift, look, lower":** an AR moment lasts under a minute, Azu introduces it, it ends in the card, and it works without the camera.
- **Claude + MCP as the author's assistant:** it finds, generates, optimises, checks and places, but writes Drafts only. People decide the historical claims, the licences, the spending, the approval and the publishing.

## 2 · Licence traps (must-read; full lists in R1 §10 and R2 §9)
- **Google Photorealistic 3D Tiles, Cesium ion content and Mapbox geometry:** none may be stored offline, extracted or turned into models. Use them at most as a live backdrop, never shipped.
- **Hunyuan3D, HunyuanVideo and MiniMax H3 open weights exclude the EU,** so they are unlicensed in Portugal. That includes the Blender MCP's Hunyuan generator. Use Rodin, Tripo or Meshy on paid plans.
- **Free tiers of Meshy and Tripo** are CC BY or non-commercial. CyArk is CC BY-NC.
- **Scaniverse and Postshot** need paid plans for commercial use. The original INRIA splat code is non-commercial.
- **LTX** is free only under $10M revenue.
- **Eleven Music below the Scale plan** is for individuals only, and its rights exclude "Studio Games". Suno's free output is non-commercial. Udio has had no downloads since Oct 2025.
- **Sora 2's API shut down** on 24 Sep 2026. The Veo 3.1 preview has left the Gemini API (Veo is GA on Google Cloud).
- **OSM (ODbL)** needs attribution, and its share-alike terms apply to derived databases.

## 3 · Where it lands (R3 §6)

| Phase | What |
|---|---|
| P4 | the living tiles' framework (Wall Life); On tap's media buttons; Settings' Downloads, Detail level and Sound of the place rows |
| P5.1-5.2 | Model + "Show it on the wall"; the rising clip; panorama; Compare; depth layers; Azu's portrait |
| **P5.3 (PROPOSED)** | the Media Library v0: the `D.media` records, a Media tab (Library, Review, Labels and credits, the Packs meter), the label component, the still-fallback build check, `media:<id>` references, and a test that fails on an unapproved asset (~8 files, one round) |
| P6 | the media blocks pick from the Library; video with captions and transcript |
| After the merge | generation jobs and the assistant; Unity Addressables packs and offline; the souvenir photo; the period sound bed; time of day; period scenes; portals; shared moments; splats |

## 4 · The developer's decisions (R3 §1; each "which default for this Editor option")
- D1: the Library lives in a new seventh Editor tab, **Media**.
- D2: a new **P5.3** round builds it; the jobs and the assistant come after the merge.
- D3: only approved assets ship (a fixed rule).
- D4: a second reviewer is Off by default, On for institutions.
- D5: the reconstruction tag shows at first view, and one tap opens "How we know".
- D6: "How sure are we?" is shown on demand.
- D7: the pack download is offered before the first visit, on Wi-Fi (Essential + Full); Showcase streams when near.
- D8: every moving asset needs a still fallback (a build check).
- D9: "Lower the phone" after 45 s.
- D10: "Place it in your room" happens in the app.
- D11: the souvenir photo carries the label and the credit.
- D12: the period sound bed is Off until chosen.
- D13: the detail level is Auto, with a battery saver below 20 %.
- D14: every paid job asks first, with a monthly cap per provider.
- D15: the assistant may find and draft; placing asks.
- D16: blocks refer to assets by library key (`media:<id>`).

## 5 · For the developer (not code)
- **Partners** for the lost buildings: the Museu de Lisboa (its pre-1755 city model and the 22 Baroque buildings), CHAIA / University of Évora's "City and Spectacle" (the Ribeira Palace), and the Grande Panorama de Lisboa tile panel as a source. Reuse terms need a request.
- **Accounts:**
  - the ElevenLabs connector needs re-authorising in the claude.ai connector settings before any generation;
  - a paid plan on one image-to-3D service (Rodin, Tripo or Meshy) for commercial output;
  - the Unity MCP refused its connection in this session.
- **Spending:** nothing has been generated yet. Each batch would be quoted first (D14).
