# R4: How the best bring walls and buildings to life with AR (competitor research, November 2026)

**Question from the developer:** "Markers can be a point, a region, or other artistic ways to bring a building to life, like apps that animate graffiti walls in the street. How do the best do it?"

**Scope:** artwork and mural animation tools, platform lenses on landmarks, and heritage and city AR, plus a check on which trigger types suit azulejo walls and Lisbon facades. Web research only, done 2026-11-17. Claims marked **[GUESS]** are my inference or are unverified. Claims marked **[DATED]** come from sources older than 2024 that I could not confirm as current.

---

## 1. Executive summary

1. **The market is consolidating, and three big tools died in 18 months.** Meta Spark closed on 14 Jan 2025. Adobe Aero stopped working on 3 Dec 2025 and its data was deleted on 16 Dec 2025. 8th Wall's hosted platform closed on 28 Feb 2026; its engine went open source but its VPS did not. The surviving location-AR platforms are **Snap Lens Studio**, **Google ARCore Geospatial** (Unity, Android and iOS), **Niantic Spatial** (VPS 2.0 + Scaniverse, April 2026) and **Apple ARKit**, plus the no-code mural tools **Artivive**, **Zappar/Mattercraft**, **Blippar**, **Overly** and **Hoverlay**. A heritage framework that owns its content and runs on AR Foundation is safer than one tied to a hosted creator platform.
2. **Murals are almost always animated the same way.** An image target is the photo of the wall. The first frame of the overlay *is* the painting, so it "comes alive" from the real pixels, in a loop under 45 s, often with sound, and visitors start it from a QR code or sign at the wall (Artivive, Leon Keer, Waterford Walls, Muralink, Behind The Wall). This is cheap and it works. Its failure modes are known: repetitive patterns, flat colour, glare, deep shadow and darkness.
3. **Bringing a whole building to life uses a different stack.** Visual positioning or geospatial anchoring finds where the phone is. A building mesh lets effects wrap the facade: Snap City-scale's "sweep up the buildings, grid, tap ripple", and ARCore Streetscape Geometry for reskinning, occlusion and rooftop anchors. That is where the projection-mapping look comes from.
4. **Heritage "time travel"** has used the same three moves for 15 years: a then-and-now overlay (Streetmuseum 2010, CityViewAR), portals at fixed points (Notre-Dame's 20–21 "time portals" on HistoPads), and GPS-unlocked scenes (Timelooper). The two famous apps are now dead or pivoted: Streetmuseum is unavailable because of OS changes, and Timelooper moved to B2B for US parks.
5. **The best authoring is template plus parameters, with an off-site preview.** Snap ships Landmarker and City-scale templates with ready scan materials, a reference 3D model and Debug Mode. Mattercraft ships project templates and an ImageTracker component. Artivive is a layer timeline on top of a trigger photo. Nobody makes creators code the "wow" from scratch.
6. **For azulejos, the decisive facts are these:**
   - ARCore says to avoid repeating patterns: a repetitive geometric image can score 0 out of 100, and the image must fill ≥25% of the frame to be detected.
   - Apple asks for high-contrast, textured, **non-glossy** flat targets. Glazed tiles are glossy.
   - Pattern-tile facades (*azulejos de padrão*) are poor image targets. Figurative panels and unique crops (panel + door + plaque + ironwork) are good ones.
   - The whole facade should be found with geospatial/VPS anchoring, not image tracking.
7. **Lisbon coverage:**
   - **Google Geospatial / VPS** is built from Street View, and Portugal has Street View. Lisbon's driveable streets are very likely covered [GUESS: confirm with `checkVpsAvailability`]. Alfama's pedestrian lanes are uncertain.
   - **Apple Location Anchors** exclude "gated or pedestrian-only areas". Apple's Look Around covers Lisbon, but Apple's page names no cities, so Lisbon geotracking is unverified.
   - **Snap City-scale** covers only London, Downtown LA and Santa Monica. Snap Custom Landmarkers work anywhere, but only for structures up to about 3 m tall.
   - **Niantic VPS 2.0** gives 3DoF everywhere and 6DoF only where someone has scanned.
8. **No dedicated azulejo AR product exists in Lisbon** that I could find. Local projects are GPS/QR guides (Lisboa Romana), POI overlays (Lisboa Secreta × tagSpace, Around Us), palace games in Sintra and academic prototypes (Lima de Freitas panels, metro tiles). TileStories' niche is open.

---

## 2. Status snapshot (what is alive in November 2026)

| Product | Status Nov 2026 | Replacement or successor |
|---|---|---|
| Meta Spark (Instagram/Facebook effects) | **Closed 14 Jan 2025**; all third-party effects unpublished | None from Meta. Only Meta's own effects remain, and Meta moved to glasses. The market points creators to Snap Lens Studio |
| Adobe Aero | **End of availability 6 Nov 2025; scenes stopped working 3 Dec 2025; data deleted 16 Dec 2025** | None from Adobe. Geospatial Creator still lives in Unity (ARCore Extensions) |
| 8th Wall (Niantic) | **Platform closed 28 Feb 2026.** Hosted projects stay live, locked, until 28 Feb 2027. Engine and tools went open source (MIT) at 8thwall.org, image targets included | Self-hosting via the open source engine (no VPS, no Lightship Maps, no hand tracking). Niantic Spatial VPS 2.0 + NSDK 4 for native apps. Migration targets marketed by Zappar Mattercraft, Blippar, ARLOOPA, Kivicube |
| Niantic Lightship | Rebranded under **Niantic Spatial**; lightship.dev being decommissioned | VPS 2.0 + Scaniverse (7 Apr 2026), NSDK 4.0 (Unity, Swift, Android, ROS 2) |
| TikTok Effect House | **Alive**: free download, Creator Rewards, "Effect House Classic" still downloadable. No shutdown found | n/a |
| Snap Lens Studio | **Alive and investing** in location AR (blog posts April and June 2026) | n/a |
| Streetmuseum (Museum of London) | **Unavailable** ("changes in phone operating systems") | None |
| Timelooper consumer app | Pivoted to B2B: Xplore AR / XploreMuseum / TimeLooperAI for US National Park sites | n/a |
| WallaMe | Status unknown; last press 2016–17, "low amount of users" [DATED] | n/a |

---

## 3. Comparison table

Triggers: IMG = image target, REG = a region/crop of an image, CRV = curved/cylindrical target, VPS = scanned-place localisation, GEO = geospatial anchor (lat/long/alt), MESH = building or city mesh, PLN = plane, QR = QR/Snapcode used as a launcher, GPS = radius/geofence.

| Product | Triggers | What the visitor sees | Authoring | Price (Nov 2026) | Delivery | Status |
|---|---|---|---|---|---|---|
| **Artivive** | IMG (photo of the wall or artwork; Bridge rates it 0–5 stars), QR launcher | Video/animation overlay starting from the painting, 3D (glTF/GLB) layers, sound/narration, timeline and sequences | No-code "Bridge": drop layers on the trigger image; timeline only on Pro Plus and up, and app-only | Free (50 lifetime views); Pro €17.90/mo (1k views/mo); Pro Plus €49.90/mo (5k); Business €999/yr (15k/mo); Enterprise €2,999/yr (white-label +€1,999). Extra views €39.90/2k | App + WebAR | Alive |
| **Zappar / Mattercraft** | IMG, CRV, conical, multi-image, world (instant), face; VPS via Immersal and MultiSet | Anything three.js can draw: 3D, video, particles, occlusion | Visual web IDE with project templates plus code (TS/three.js); built-in AI credits | Developer (non-commercial); Pro ~€300/mo or €2,500/yr, 12k views/yr (forum, Sep 2025); Enterprise custom | WebAR, WebXR, App Clips | Alive; positions itself as the 8th Wall successor |
| **Blippar** | IMG (marker), surface, face | 3D, video, interactive overlays | Blippbuilder (no-code) + WebAR SDK | Blippbuilder Creative £7.99/mo (1 project); SDK pay-as-you-go "from $0.01 per 1,000 views"; trial access ended 15 Apr 2026 | WebAR | Alive |
| **Overly** (Riga) | IMG, object recognition | Video, 3D, overlays | No-code DIY web platform; analytics | G2 lists Starter $7/mo, Pro $14/mo, Enterprise on request [unverified on vendor site] | App + WebAR | Alive; small (App Store 3.5★ from 6 ratings) |
| **Hoverlay** | GPS geo-boundary, QR; "attach to visual features" (method not named) | Photos, video, 3D, audio, links placed around the user | No-code web composer ("Spaces"/channels) | Free personal channel; paid tiers on a separate pricing page [not captured] | App (iOS/Android) | Alive; DTLA public art examples |
| **ARize** | — | — | — | — | — | **Not found as a mural tool**; "ARize" today is a shopping app |
| **Upflow / Living Walls** | — | — | — | — | — | **No AR product found** under these names. "Living Walls" is known as an Atlanta mural festival [GUESS], not an AR app |
| **WallaMe** | GPS + IMG (photo of the wall) | User-drawn hidden messages on walls | Consumer UGC | Free | App | Dormant [DATED] |
| **Leon Keer app / Electrifly / Waterford Walls / Muralink / Behind the Wall** | IMG of each mural; map + GPS to find murals; Keer's app also works off-site from downloaded images | Animated murals, 3D pop-out (Keer's gems shatter and reassemble), collectible murals (Muralink) | Bespoke per festival or artist | Free to visitors; paid by festivals and sponsors | App | Many stale (Waterford Walls last updated Jul 2021; The Journey AR Mural May 2021) |
| **Snap Lens Studio: Landmarkers** | Pre-scanned landmark meshes/point clouds ("hundreds of famous locations") | Facade-locked effects with occlusion, characters on architecture, reskins | Templates with scripts, mesh, occlusion, scale and ground setups; reference 3D model; Debug Mode off-site | Free | Snapchat + Camera Kit Mobile | Alive |
| **Snap Custom Landmarker / Custom Location** | VPS from your own phone scan (Custom Location Creator Lens) → Location ID | Same as above on any local spot | Guided scan; "sweeping figure 8"; upload; Location ID into Lens Studio | Free | Snapchat, Camera Kit Mobile (not Spectacles, not Web) | Alive; **structures up to ~3 m tall**, meshing range 0.2–5 m |
| **Snap City-scale AR (City Landmarker)** | City mesh + location tracking | Built-in scan material: sweep up buildings, grid wrap, tap ripple; physics collisions with the city | City-scale template with 3 example Lenses; drag pins on a map | Free | Snapchat, Camera Kit Mobile | **London, Downtown LA, Santa Monica only** |
| **TikTok Effect House** | Face, hands, world; image/landmark tracking **[unverified]** | Selfie and world effects | Node/visual editor, AI asset tools | Free + Effect Creator Rewards | TikTok only | Alive; no location-AR focus found |
| **Meta Spark** | (was IMG, plane, face) | — | — | — | — | **Closed Jan 2025** |
| **Niantic Spatial VPS 2.0 / Scaniverse / NSDK 4** | VPS (6DoF where scanned), 3DoF "global" GPS correction elsewhere | Whatever the app renders; Gaussian splats and meshes of scanned places | Scan with Scaniverse (phone or 360° camera) → cloud builds VPS map + mesh + splat; Unity/Swift/Android SDK | Scaniverse Free (20k credits ≈ 1,500 VPS queries/mo), Plus $20/mo, Pro $50/mo (≈9k queries); 12 credits per localisation; commercial rights from Pro. Older Lightship page: free to 25k MAU [DATED] | Native apps; **no VPS on Web after 8th Wall** | Alive; robotics and enterprise focus |
| **8th Wall** | IMG, CRV, world, face, sky, VPS | — | — | — | — | **Closed Feb 2026**; open source engine without VPS |
| **Google ARCore Geospatial API** | GEO (WGS84, Terrain, Rooftop anchors), VPS from Street View, Streetscape Geometry meshes (≤100 m radius, LOD1/LOD2), Geospatial Depth to 65 m | Facade reskin, occlusion behind real buildings, content on rooftops and facades | Unity (ARCore Extensions) + **Geospatial Creator** in Unity on Photorealistic 3D Tiles (49 countries, 2,500+ cities) | ARCore API: no published fee found [GUESS: free within quota of 1,000 sessions/min]; Map Tiles API billed above free quota | Native Android and iOS | Alive |
| **Apple ARKit Location Anchors (ARGeoTracking)** | GEO + Apple "localization imagery" (street-level, car-accessible) | Content at lat/long/alt | Code (ARKit/RealityKit); record and replay for off-site testing | Free | iOS (A12+, GPS) | Alive; "over 20 countries"; **excludes pedestrian-only areas** |
| **Apple Reality Composer Pro** | Image/object/plane anchors (AnchoringComponent) | RealityKit scenes | Visual scene composer, mostly for visionOS; iOS image anchoring outside the editor reported unreliable (forum) | Free | visionOS/iOS | Alive; not a location-AR tool |
| **Timelooper** | GPS unlock at the site; phone aligned to the view (2016) | 360°/AR historical scenes (Great Fire of London, Blitz) | Studio-made | Was freemium; now B2B (NPS sites, GSA listing) | App | Pivoted |
| **CityViewAR** (HIT Lab NZ) | GPS + compass | Photos, text and 3D models of pre-earthquake Christchurch buildings; AR + panorama views | Content server + authoring tool | Free (research) | App | Research legacy [DATED] |
| **Streetmuseum** (Museum of London) | GPS + compass ("3D view" button) | Historic photo overlaid on the camera view (then-and-now) | Curated | Free | App | **Unavailable** |
| **Notre-Dame de Paris: The Augmented Exhibition** (Histovery) | Scanning terminals = "time portals" (20–21) | 360° reenacted scenes, interactive reconstructions, 12th c. to the restoration | Studio-made; content updated between tour stops | Ticketed exhibition; HistoPad tablets lent | Dedicated tablets | Touring |
| **Google Arts & Culture** | Plane (Art Projector, Pocket Gallery), face (Art Filter); Geospatial for street art (2023, via Aero) | Life-size artworks in your room, a dollhouse gallery, murals animating across facades (Walala), sculptures bursting out (Eaton) | Google-produced | Free | App | Alive; the 2023 Geospatial street-art pieces were "Google x Adobe Aero", so they were **probably broken by Aero's shutdown** [GUESS] |
| **Lisbon / Portugal** (see §6) | GPS, QR plaques, POI overlays | Info cards, nearby-POI overlays, 3D castle (Almeida) | Bespoke | Mostly free/public | Apps | No azulejo AR product found |

---

## 4. Product profiles

### 4.1 Artwork and mural animation

**Artivive** (Vienna). It is the reference tool for "the painting comes alive".
- **Triggers:** an image target made from "a straight, sharp .jpg or .png of the finished mural or design file". It works on existing walls too: "a straight, sharp photo is all you need". Bridge rates each trigger 0–5 stars. Business and Enterprise plans can put 25–100 artworks behind one QR code.
- **What visitors see:** video (.mp4/.mov/.gif up to 100 MB, three per artwork), 3D glTF/GLB layers, narration and sound. On Pro Plus and up, a timeline sequences the layers (app only, not yet WebAR). The guide says "AR always plays in front of the wall, so people can't stand inside the animation", and suggests designing for selfies.
- **Authoring:** configure once per artwork; edits republish and "viewers see the new version on their next scan". There are no shared effect presets across artworks: each artwork is its own layer stack [GUESS from docs].
- **Pricing:** priced per view (see table). A popular public wall quickly needs Business (€999/yr).
- **Praise and complaints:** praised for ease of use and the fact that thousands of artists use it. Its own guide lists the failures: "Glare, deep shadow, and darkness hurt recognition"; "Plain colour fields and repeating patterns scan poorly"; "Without an on-site sign or QR code, passers-by may not know to scan". It also advises loops under 45 s because "people hold their phones up".
- Sources: artivive.com/pricing; artivive.com/discover/how-to-create-augmented-reality-murals

**Zappar / Mattercraft** (London).
- **Triggers:** flat, curved, conical and multi-image targets. Curved and conical targets "need exact measurements", which matters for tiles wrapped around columns or rounded corners. Also world, face and VPS (Immersal; MultiSet partnership December 2025).
- **Authoring:** a visual IDE on three.js with project templates, plus code. It is positioned as the place 8th Wall studios should move to.
- **Pricing:** about €300/mo or €2,500/yr for 12k views/yr (Zappar forum, Sep 2025). Overage is about $30 per 1k views (third-party).
- **Delivery:** WebAR, WebXR and App Clips. An App Clip is iOS's no-install path, which removes the download barrier without the limits of the web.

**Blippar.**
- **Triggers:** marker (image), surface, face.
- **Authoring:** Blippbuilder no-code (Creative £7.99/mo for one project; full plans quoted) and a WebAR SDK priced per view. Trial access was discontinued on 15 Apr 2026.
- It markets itself as an 8th Wall migration target.

**Overly** (Riga).
- A DIY no-code platform with image and object recognition, for app and WebAR projects, with analytics.
- Third-party listings show low prices ($7–14/mo) and few reviews (G2 4.5 from 13; App Store 3.5 from 6).
- I found no specific mural projects.

**Hoverlay** (US).
- Location-first: content is placed in "Spaces" with optional geo-boundaries, or opened from anywhere with a QR code.
- It is no-code ("no-coding experience needed"), with a free personal sandbox channel.
- The model is "a channel per place", closer to a geo-blog than to a mural animator. It shows DTLA public-art examples.

**Street-art apps and festivals.** None of them is a platform. Each is a bespoke app per artist or festival:
- **Leon Keer** (NL), the 3D/anamorphic pioneer, has his own app. Examples: gemstones float, break and reassemble (Tampa); 15 vintage TVs show animated Iowa nature on an 8,000 sq ft parking-garage mural in Des Moines (Oct 2025, up for six years). His app can also play the murals off-site from downloaded images.
- **INSA "GIF-iti"** murals become loops when photographed or filmed and viewed digitally.
- **Electrifly** (Detroit): a festival app; "hold up your phone to the mural and watch the still, painted walls come alive".
- **Waterford Walls** (Ireland): students animated the festival murals into a free app. Last updated in July 2021, with one rating.
- **Muralink:** a map plus a "radar" to find murals, AR on the piece, and you "collect" them.
- **Behind The Wall** (Street Art for Mankind): AR plus an audio guide.
- **The Journey AR Mural** (Columbus): 4 ratings, last updated in May 2021.
- **Lesson:** each festival builds an app, the app rots, and the walls lose their layer. Street Art Cities (Dec 2025) now proposes a central "AR experience" button and archive so animated murals don't vanish.

**WallaMe** (2016). Users hide messages and drawings on real walls, anchored by a photo of the wall plus GPS. Reviews in 2017 found "glitchy AR" and an "astonishingly low amount of users". This is the user-generated version of the idea, and it died of the empty-network problem [DATED].

**ARize, Upflow, Living Walls.** No matching AR mural product was found (see table). I flag this rather than invent profiles.

### 4.2 Platform lenses on landmarks

**Snap Lens Studio.** This is the most complete free location-AR stack in 2026, and it comes in three tiers:
1. **Landmarkers:** pre-scanned meshes and point clouds of "hundreds of famous locations". The original 2019 set was Buckingham Palace, the Eiffel Tower, the Flatiron Building, the US Capitol and the TCL Chinese Theatre. Later additions include the Arc de Triomphe, Prague's Astronomical Clock and the Brandenburg Gate. The templates include occlusion, a reference 3D model to align content, and Debug Mode to preview "without having to be at the physical location".
2. **Custom Landmarkers / Custom Locations:** you scan with the Custom Location Creator Lens in Snapchat and get a Location ID. Limits:
   - "currently targeted for … structures up to three meters in height"; meshing range 0.2–5 m; stay 1–2 m from the object;
   - avoid dusk and night, shiny or glass surfaces and moving objects;
   - "return to the location under different lighting and weather conditions".
   - Discovery is through a Snapcode/QR at the site or the creator's profile.
3. **City-scale AR (City Landmarker):** a city mesh in a 3×3 grid of tiles, pins dropped on a map, and a stock "City Mesh Scan Material" that sweeps up buildings, wraps a grid and ripples on tap. It includes physics collisions with buildings and built-in guidance UI for localising. Supported cities are **London, Downtown LA and Santa Monica**. Coverage is configured server-side, so it can grow without a Lens Studio update.

Other points:
- **Pricing:** free. Snap's business is ad-funded reach.
- **Praise:** free, huge reach, strong templates, off-site debug.
- **Complaints and limits:** a Snapchat account is required, the ecosystem is closed, a preview video is required to publish, and none of the three tiers runs on the Web or on Spectacles.
- **Fit for TileStories:** Custom Location's 3 m cap matches a **ground-floor tile panel or doorway**, not a whole facade.

**TikTok Effect House.**
- Free; exited beta in 2023; Effect Creator Rewards fund and branded effects.
- It is alive in 2026 (site © 2026, plus an "Effect House Classic" download). I found no shutdown.
- I found no evidence of landmark or VPS features. Effect House is a selfie and world-effect tool, not a location tool [GUESS].
- Its lesson for TileStories is distribution. Effects spread because the camera *is* the social feed (21 billion videos made with Effect House effects by 2023).

**Meta Spark → nothing.**
- Closed 14 Jan 2025; all third-party effects were unpublished.
- Meta said it was moving resources "to the next generation of experiences … like glasses". It named no successor for creators.
- This is a caution about building on a social platform's AR layer.

**Niantic Lightship / VPS → Niantic Spatial; 8th Wall → open source.**
- **8th Wall:**
  - The engine, Image Targets, Face and Sky effects are MIT open source at 8thwall.org.
  - Exports include image targets but **exclude Niantic Spatial VPS, Lightship Maps and hand tracking**.
  - No new web projects can use VPS after 28 Feb 2026. Hosted VPS projects run until 28 Feb 2027.
- **Niantic Spatial (7 Apr 2026):**
  - **VPS 2.0** gives "3DoF positioning worldwide" by correcting GPS drift with visual context, and switches automatically to "near centimeter-accurate 6DoF" where a site has been scanned with **Scaniverse**.
  - Scaniverse captures with a phone or a 360° camera. The cloud builds a VPS map, a mesh and a Gaussian splat, and on-device map previews check coverage on site.
  - NSDK 4.0 covers Unity, Swift, Android and ROS 2.
  - Pricing is credit-based, at 12 credits per localisation. At the Pro top-up rate ($1 = 2,100 credits) that is about **$5.70 per 1,000 localisations**, beyond the monthly allowance.
- **Praise:** the best user-scannable 6DoF VPS, and splats double as content.
- **Concerns:** the company now focuses on robotics and enterprise. Coverage was "particularly robust" only in SF, LA, Seattle, NYC, London and Tokyo [DATED]. Pricing has changed at least twice (MAU → credits).

**Google ARCore Geospatial API.** This is the strongest fit for facade-scale work in a Unity app:
- **Coverage:** VPS from Street View imagery, "nearly all countries". Sub-metre anchoring is available "in areas covered by Google Street View".
- **Anchors:** WGS84, Terrain and Rooftop anchors.
- **Streetscape Geometry:** building and terrain meshes within about 100 m. LOD1 is an extruded footprint; LOD2 is a rough heightmap; "building heights may be inaccurate". It is used for **reskinning buildings, occlusion and placing assets on facades**.
- **Geospatial Depth:** fuses device depth with the meshes up to 65 m.
- **Geospatial Creator:** in Unity, on Google Photorealistic 3D Tiles (49 countries, 2,500+ cities), you place content visually on the 3D city and preview it off-site.
- **Platforms:** works on Android and iOS through ARCore Extensions.
- **Cost:** quota of 1,000 sessions started per minute per project. I found no per-session fee [GUESS: free]. Map Tiles API usage in the editor is billed above its free tier.
- **Showcase:** Google × Global Street Art (2023), with murals by Walala (London), Saner (Mexico City) and Eaton (LA):
  - QR at the wall, then geospatial anchoring;
  - Walala's shapes "animate across the building facade"; Eaton's mural "launches large sculptures";
  - built "without coding", but delivered through **Adobe Aero**, now dead.

**Apple ARKit Location Anchors (ARGeoTrackingConfiguration).**
- Needs A12+ and GPS; "exclusively outdoors". ARKit downloads Apple "localization imagery" captured from the street.
- That imagery "captures views from public streets and routes accessible by car, but doesn't include images of gated or pedestrian-only areas".
- Coverage: "specific areas in over 20 countries, including many metropolitan areas in Australia, Europe, Japan, and North America". Check with `checkAvailability(at:)`.
- Developers outside coverage can test with **record and replay**.
- Apple's own guidance includes user safety (don't look at the device while moving; avoid private property).

**Apple Reality Composer Pro.**
- A scene composer centred on visionOS, with image and object anchors. Developers report iOS image anchoring failing outside the editor (forum, iOS 18.1).
- It is not a location-AR tool. Its relevance is as a **preset scene format** (USD + components), not as a trigger system.

### 4.3 Heritage and city AR

**Timelooper** (2016 → now).
- **Then:** experiences unlock only on site, through VR (Cardboard) or phone AR aligned to the real view; the Great Fire of London in 1666 and the Blitz in Trafalgar Square in London, plus NYC, DC, Budapest, Berlin and İzmir. Praised at TechCrunch Disrupt.
- **Now:** B2B "Xplore AR", XploreMuseum and TimeLooperAI for Pearl Harbor, Gettysburg and other US sites. Its newest app had 0 ratings.
- **Lesson:** the consumer time-travel app did not sustain itself; institutions pay.

**CityViewAR** (HIT Lab NZ, about 2011).
- GPS and compass overlays of photos, text and **3D models of buildings lost in the Christchurch earthquakes**. There was a Google Glass version and later an authoring tool.
- Informal evaluation: AR "improved the user experience" but showed "no difference between AR and non-AR usefulness"; AR and panorama views were the favourite features [DATED, informal slides].
- **Lesson:** AR adds delight more than information. The story must carry the value.

**Streetmuseum** (Museum of London, 2010; 2.0 in 2014 with 103 new locations).
- The first app to overlay historic photos on the live camera, triggered by GPS. "One of the most successful museum apps in the UK".
- **Now unavailable** because "changes in phone operating systems" broke it. This is the clearest heritage example of app rot.

**Notre-Dame de Paris: The Augmented Exhibition** (Histovery).
- Visitors carry a lent **HistoPad** and scan **terminals that act as "time portals"** (20–21 of them) into 360° reenacted scenes from the 12th century to the restoration.
- Toured from Paris to Expo 2020 Dubai, the National Building Museum (2022), Westminster Abbey, Madrid and others.
- Histovery "updates content between exhibits" with news from the building site.
- **Lesson:** a fixed, well-lit, deterministic trigger (a terminal) plus a controlled device gives zero tracking anxiety and a strong "portal" metaphor. That metaphor, not the tracking, is the "wow".

**Google Arts & Culture.**
- AR lives in one Camera tab: **Art Projector** (life-size artworks in your room), **Pocket Gallery** (a dollhouse gallery you walk into), Art Filter (face) and Art Selfie.
- Location AR only through the 2023 Geospatial street-art partnership (see 4.2).
- **Lesson:** one "camera" entry point with a few strong, named modes.

---

## 5. Critical analysis

### 5.1 Ten patterns that make it "wow" and easy to author

1. **Start from the real pixels.** The overlay's first frame matches the wall exactly, then moves (Artivive, INSA GIF-iti, Keer). The illusion is "the wall moved", not "a video appeared". The same move at building scale is Snap's "sweep up the buildings": the effect traces the real geometry first.
2. **Break the frame, keep the anchor.** The best moments leave the wall plane: Eaton's sculptures burst out; Keer's gems shatter and reassemble in front of the mural. This requires a stable anchor *plus* world tracking, so the pop-out stays put when the target leaves the view.
3. **Geometry-aware effects come from a mesh, not hand-placed points.** Snap's City Mesh Scan Material (sweep, grid, ripple) and ARCore Streetscape (reskin, occlusion, rooftop anchors) turn "a building" into one surface an effect can run over. That gives the projection-mapping look for free, with occlusion behind real buildings.
4. **Templates with parameters, never a blank canvas.** Snap ships a template per location type with example Lenses. Mattercraft ships project templates and an ImageTracker component. Artivive is "drop layers on the photo". Creators tune parameters (timing, colour, scale) rather than writing logic.
5. **Coarse-to-fine localisation.** GPS or a geofence picks the candidate place. Vision then locks the pose: VPS 2.0's 3DoF→6DoF, Snap's "trigger only when near the landmark", and Santos et al.'s Belém facade AR, which runs image recognition only for the **nearest POI**. This is cheaper, faster and has fewer false matches.
6. **A portal or then-and-now metaphor for heritage.** Notre-Dame's time portals, Streetmuseum's old photo over the live street and CityViewAR's lost buildings. One gesture (scan, step through, slide) explains the whole feature.
7. **A zero-install entry at the wall.** QR or Snapcode signage, WebAR, App Clips, and up to 100 artworks behind one QR (Artivive Enterprise). The sign is part of the design.
8. **Short loops with sound.** Under 45 s, with narration over the animation (Artivive). An audio guide plus AR (Behind The Wall) lets people lower the phone and keep listening.
9. **Off-site authoring and preview.** Snap Debug Mode with a reference 3D model, Geospatial Creator on Photorealistic 3D Tiles, ARKit record and replay, Scaniverse on-device map preview. The creator configures the effect once at the desk and verifies it once on site.
10. **Guided capture and guided scanning.** Snap's scan Lens ("sweeping figure 8", watch the mesh fill), built-in localisation hint UI, ARCore's "prompt users to frame the image fully". Visitors and creators are coached, not left to guess.

A bonus that recurs: a **collect, map or game layer** (Muralink's collecting and radar, Around Us chests, Aveiro's Art Nouveau Path game). It turns isolated walls into a route.

### 5.2 Ten traps

1. **Platform death and app rot.** Spark (2025), Aero (2025), 8th Wall (2026), Streetmuseum (OS changes), and festival apps frozen since 2021. Google × GSA's Aero-built murals likely went dark with Aero [GUESS]. *Own the content format; keep the runtime replaceable.*
2. **Repetitive or flat targets.** Patterns, plain fields and text cause missed or false detections (ARCore, Vuforia, Artivive). Vuforia's star rating is "a heuristic … not necessarily the run time performance": users report 5-star targets that fail.
3. **Light, glare and gloss.** Glare, deep shadow, dusk and night break recognition (Artivive, Snap). Apple asks for "non-glossy" targets. Outdoor studies report low screen brightness and glare in sunlight. *Azulejos are glazed and specular.*
4. **Scale and angle.** ARCore needs the target to fill ≥25% of the frame and fails at steep angles. A tall facade seen from a narrow Lisbon street is both too big and too oblique.
5. **Assuming coverage.** City-scale covers 3 cities. Apple excludes pedestrian-only areas. Streetscape heights "may be inaccurate". VPS 2.0 is only 3DoF without a scan.
6. **Usage-metered costs that punish success.** Artivive and Zappar charge per view; Niantic charges per localisation. A popular wall moves you up a tier. *Prefer on-device tracking (AR Foundation image tracking is free) and cache localisation.*
7. **Discovery and the download wall.** "Without an on-site sign … passers-by may not know to scan" (Artivive). Unreal City's works were "Unavailable" or region-locked. A Snapchat account is needed for Snap lenses.
8. **Gimmick fatigue.** "Did not break new technical ground"; works "resembled Snapchat filters" (Art Newspaper on Acute Art, 2021). CityViewAR found AR more fun but not more useful. *The story and the craft carry the value; the effect is the reveal.*
9. **Performance and compatibility.** Crashes, non-working buttons, Android incompatibility, a Pixel slowing with two objects (Unreal City). 635 of 5,440 top AR app reviews complain of failures. Drift when the camera moves. Battery fear (Google Design).
10. **Physical ergonomics and safety.** Arms raised for long loops, crowds and traffic in narrow streets. Apple warns against looking at the device while moving and against private property. Artivive notes "AR always plays in front of the wall, so people can't stand inside the animation".

A further trap is **user-generated graffiti without a network**: WallaMe had an empty map. Seed the map with curated content first.

---

## 6. Which trigger types fit azulejo walls and Lisbon facades

### 6.1 What the platform guidance says (image-target quality)

- **ARCore Augmented Images:**
  - Score with `arcoreimg`; aim for ≥75 of 100. "A repetitive, geometric image may score 0".
  - "Avoid repeating patterns, which cause detection and tracking problems"; avoid images with very many or very few geometric features.
  - ≥300×300 px; **colour is ignored**; the target must fill ≥25% of the frame to be detected.
  - Giving the physical size helps, "especially for images over 75 cm".
  - Up to 20 tracked at once, 1,000 per database. Duplicate instances of the same image are not tracked at once.
  - Flat, unobstructed, not at a steep angle. Anchor static images.
- **ARKit reference images:** Xcode warns on "narrow histogram", "uniform color regions, low texture, or low local contrast". Apple guidance asks for "high contrast, good texture, clear edges … flat, non-glossy surface" and the real-world size. Forum advice: avoid large blank areas and "repetitive texture pattern".
- **Vuforia:** aim for 4–5 stars. Features must be contrasting, "distributed evenly … and in a random manner". It warns against "repeated structure, such as … identical windows", and suggests **cropping** to the distinctive part.
- **Snap Custom Location:** avoid shiny, reflective and glass surfaces; scan in good light; revisit in other lighting and weather.

### 6.2 Fit matrix for TileStories

| Wall type in Lisbon | Image target (whole) | Image **region** (crop) | Curved target | Geospatial / VPS (facade) | Streetscape mesh | Plane / tap to place | QR / sign | GPS radius |
|---|---|---|---|---|---|---|---|---|
| **Figurative panel** (e.g. *painéis* of saints, scenes, Lima de Freitas at Rossio, Viúva Lamego facade, Bordallo) | **Good**: unique, high texture. Watch glare; size must fill 25% | **Best** for "points" on the panel (one figure, one cartouche) | Only if on a column or curved wall | Good as a coarse locator | Not needed | Fallback | Yes, as the launcher | Unlock + route |
| **Pattern-tile facade** (*azulejo de padrão*, repeated 2×2 or 4×4 motif over the whole front) | **Poor**: repetition; likely ARCore score near 0 [GUESS until tested] | **Good only if the crop includes non-repeating features**: door, window frame, plaque, street number, ironwork, frieze/border tiles, cracks or missing tiles | n/a | **Best** for the whole-facade effect | **Best** for wrap and sweep effects (LOD2; check heights) | Fallback | Yes | Yes |
| **Single repeated tile or small motif** | Fails (duplicates are not tracked at once; ambiguous pose) | Fails | n/a | n/a | n/a | Use tap-to-place on the wall plane | Yes | Yes |
| **Whole building / square** (Praça do Comércio, church fronts) | Too big; steep angles | Region of a distinctive element (portal, clock, statue base) | n/a | **Best** (Rooftop/Terrain anchors; occlusion) | **Best** | n/a | Yes | Yes |
| **Alfama / Mouraria pedestrian lanes** | Panels: good | Good | Columns: possible | **Uncertain**: Street View car coverage likely thin [GUESS]; Apple excludes pedestrian-only | Uncertain | Fallback | Yes | Yes (but GPS bounces in canyons) |
| **Interiors** (churches, palaces, metro stations) | Good for panels | Good | Possible | No GPS/VPS indoors (Apple: outdoors only) | No | Yes | Yes | No |
| **Ground-floor panel up to ~3 m** | Good | Good | — | Snap Custom Location fits this size; Niantic Scaniverse scan does too | — | — | — | — |

**Glazed tiles: specular glare.** The glaze makes highlights that move with the viewer and the sun. They erase features in the image the tracker compares. Mitigations [design guesses, to test on site]:
- Make several reference images per panel: morning, afternoon, overcast.
- Pick crops that sit in shade at peak hours.
- Prefer feature-rich border and frieze tiles, which tolerate local highlights better.
- Show on-screen coaching ("step left to lose the reflection").
- Use VPS or geospatial anchoring, which uses the whole street scene, as the fallback when the panel itself is washed out.

### 6.3 Does VPS / Geospatial cover Lisbon?

- **Google ARCore Geospatial (VPS):** built from Street View, coverage "spans nearly all countries". Portugal and Lisbon have long had Street View, so **driveable Lisbon is very likely covered** [GUESS: verify per coordinate with `checkVpsAvailabilityAsync` before committing a story]. Photorealistic 3D Tiles (Geospatial Creator preview) cover 2,500+ cities in 49 countries; Lisbon is very likely among them [GUESS]. Pedestrian stairways and *becos* in Alfama may lack imagery [GUESS]. There, GPS-only geospatial accuracy degrades in narrow streets.
- **Apple ARKit Location Anchors:** "over 20 countries", no city list published. Apple's Look Around covers Lisbon (since June 2021), and Time Out reports Apple capturing **pedestrian** Lisbon with backpacks (year unclear). But ARKit localization imagery explicitly **excludes pedestrian-only areas**. Status: **unverified**; test with `checkAvailability(at:)`.
- **Snap:** City-scale is not in Lisbon (3 cities). Pre-scanned Landmarkers in Lisbon: none found [GUESS]. Custom Location works anywhere, for objects up to about 3 m.
- **Niantic Spatial VPS 2.0:** 3DoF anywhere; 6DoF only where you scan with Scaniverse yourself. That is a real option for a curated set of walls, priced per localisation.
- **Immersal (Hexagon):** self-scanned VPS maps, integrated in Mattercraft. Pricing is opaque and enterprise-oriented.

### 6.4 Recommended trigger stack for TileStories (design implication)

This is my synthesis, not a vendor's claim. It is written so each layer has a Unity 6 / AR Foundation path.

1. **Place unlock:** a GPS radius (geofence) wakes the story and chooses which reference images and anchors to load. This is the coarse-to-fine pattern, and it keeps the image database small: one database active at a time, ≤1,000 images (ARCore).
2. **Facade anchor (whole building):** ARCore Geospatial anchors + Streetscape Geometry through ARCore Extensions for Unity, on Android and iOS. This is the "bring the building to life" layer: sweeps, light washes and reskins over the facade mesh, occlusion, rooftop anchors. Fallbacks are a Niantic NSDK 4 scan for priority sites, or Snap only if publishing a Lens.
3. **Markers on the wall:** AR Foundation image tracking (ARKit/ARCore), always on **regions**. The author draws a rectangle or polygon on a straight photo of the wall around a non-repeating area, and that crop becomes the reference image. Show a live quality score in the editor (ARCore ≥75 rule, Vuforia-style feature heatmap) and refuse or warn on pattern-only crops.
4. **Marker shapes for the "artistic" layer, defined in facade or panel space once anchored:**
   - **point:** a hotspot;
   - **region:** a rect/polygon mask that reveals or animates only those tiles;
   - **line/edge:** a cornice, frieze or border that light runs along;
   - **tile-grid cell set:** the repeated pattern used *as content*, not as tracking. For example, tiles flip one by one, a wave runs through the grid, a missing tile glows.
   - **whole facade.**
   
   The repetitive pattern becomes an asset to animate once the anchor comes from elsewhere.
5. **Fallbacks:** tap-to-place on a detected wall plane, aligned by the visitor to a ghost outline. Then a non-AR 2D card with the same story. A QR/sign at every wall as the launcher.
6. **Effect presets × three scopes:**
   - **app defaults:** a reveal style, guide voice, accessibility;
   - **per location:** light and time-of-day profile, which reference-image variants to use, mesh offsets, safe viewing spot;
   - **per artwork or marker:** region, effect preset (reveal, overlay animation, facade sweep, particles, light, portal, 3D pop-out, depth occlusion, sound, then-and-now slider) and its parameters.
   
   This mirrors Snap's template + Location asset + Located-At pins split, and Artivive's per-artwork layers.

---

## 7. Lisbon and Portugal: what exists

| Project | What it is | Trigger | AR? |
|---|---|---|---|
| **Lisboa Romana** (Câmara Municipal de Lisboa / Centro de Arqueologia de Lisboa, 19 municipalities) | Roman sites, photos, videos, routes | GPS notifications near sites + QR pavement plaques ("works independently of QR codes") | **No AR** |
| **Lisboa Secreta × tagSpace** | Point your phone; nearby recommended places appear (e.g. Belém–Alcântara route) | GPS + compass POI overlay | Location AR (overlay), no wall tracking |
| **Around Us** | Lisbon architectural monuments in AR; "open chests" game | GPS POI overlay | Location AR |
| **Parques de Sintra: Palace Thinker** | AR/VR app-game identifying room elements in the Palácio Nacional de Sintra (Erasmus+) | In-room recognition [GUESS: image] | Yes |
| **Monserrate Palace** (ISCTE, 2025) | AR/VR web app for visitors | n/a | Yes (research) |
| **Quinta da Regaleira** (2020 study) | "Phygital" AR | n/a | Yes (research) [DATED] |
| **Aveiro: Art Nouveau Path** (2025) | Location-based AR game over 8 POIs | GPS + AR | Yes (research) |
| **Almeida castle** (X-Plora) | Self-guided tour with a 3D recreated castle | n/a | Yes |
| **Património Cultural 360°** (national portal, July 2026) | 61,000 items online | — | "Does not yet offer AR" |
| **Academic azulejo work** | Lima de Freitas panels web-app proposal (ULisboa); metro tiles itinerary (2019); Belém (Brazil) CNN tile classifier; Santos et al. 2017 hybrid GPS + vision facade AR for historic Belém | Vision / GPS | Prototypes |
| **Street art** | Audio tours (WeGoTrip, VoiceMap, POP UP); Street Art Cities lists 822 Lisbon works | — | No AR found |

**Gap:** no product animates or narrates Lisbon's azulejo walls in place. Turismo de Lisboa notes azulejos are "disappearing from their original locations due to theft". A digital layer that documents panels in situ adds a heritage-protection argument.

---

## 8. Guesses and open checks (to verify before relying on them)

1. Lisbon VPS availability (Google): run `checkVpsAvailabilityAsync` on 10–20 target coordinates, including Alfama lanes.
2. Apple geotracking in Lisbon: `checkAvailability(at:)`.
3. The ARCore score of real pattern-tile photos vs. panel photos: run `arcoreimg eval-img` on 20 samples. I predict pattern-only scores near 0 and panels above 75.
4. The effect of glaze glare on detection at different hours: field test.
5. Whether the Google × GSA 2023 murals still work after Aero's shutdown (likely not).
6. Effect House's image-target and location features (unverified).
7. Overly and Hoverlay current price sheets (third-party figures only).
8. The ARCore Geospatial per-session cost: no fee found; I assume free within quota.
9. Whether the ARize, Upflow and Living Walls names refer to AR products: none found.

---

## 9. Sources

**Closures and successors**
- Adobe Aero end of support FAQ: https://helpx.adobe.com/aero/faq.html ; https://community.adobe.com/t5/adobe-aero-discussions/announcing-adobe-aero-end-of-support/m-p/15450288
- Meta Spark shutdown: https://uploadvr.com/meta-killing-spark-ar-platform ; https://9to5mac.com/2024/08/27/meta-spark-ar-filters-instagram ; https://www.xrtoday.com/?p=54228
- 8th Wall migration FAQ: https://8thwall.org/docs/migration/faq ; https://info.nianticspatial.com/blog/8th-wall-update-engine-distribution-and-open-source-plans ; https://roadtovr.com/niantic-webar-platform-8th-wall-open-source/
- Niantic Spatial VPS 2.0 / Scaniverse: https://nianticspatial.com/blog/vps2 ; https://www.auganix.org/?p=18261 ; https://www.geekwire.com/2026/from-pokemon-go-to-physical-ai-niantic-spatial-unveils-its-global-3d-mapping-platform/ ; pricing https://nianticspatial.com/resources/pricing ; older VPS page https://www.niantic.dev/products/vps/

**Mural and artwork tools**
- Artivive pricing: https://artivive.com/pricing ; mural guide: https://www.artivive.com/discover/how-to-create-augmented-reality-murals
- Zappar Mattercraft: https://docs.zap.works/mattercraft/augmented-reality/image-tracking/ ; https://docs.zap.works/workspaces/workspace-plans/ ; https://www.zappar.com/insights/introducing-immersal-vps-in-mattercraft ; https://www.multiset.ai/post/zappars-mattercraft-and-multiset-partner-to-bring-enterprise-grade-visual-positioning-to-webar ; https://zap.works/mattercraft-for-8th-wall-studio-developers/
- Blippar: https://www.blippar.com/pricing ; https://customercare.blippar.com/portal/en/kb/articles/kb-003-blippar-blippbuilder-webar-sdk-blippar-pricing-overview ; https://docs.blippar.com/webar-sdk/more-information/pricing
- Overly: https://g2.com/products/overly/pricing ; https://apps.apple.com/us/app/overly/id917343353 ; https://en.ain.ua/2022/08/03/startup-of-the-day-latvian-ar-creation-platform-overly
- Hoverlay: https://hoverlay.com/ ; https://apps.apple.com/us/app/hoverlay/id1207928666
- WallaMe: https://en.wikipedia.org/wiki/WallaMe ; https://www.gearbrain.com/amp/wallame-augmented-reality-app-review-2485341122
- Street Art Cities on AR: https://streetartcities.substack.com/p/augmented-reality-and-video-street
- Leon Keer: https://brooklynstreetart.com/2018/11/15/leon-keer-goes-beyond-anamorphic-and-into-augumented-reality ; https://www.iowapublicradio.org/arts-life/2025-10-28/augmented-reality-is-bringing-art-to-life-in-central-iowa ; https://jpost.com/israel-news/culture/article-698826
- Waterford Walls app: https://appadvice.com/app/waterford-walls/1573124795 ; The Journey AR Mural: https://apps.apple.com/us/app/-/id1481507503 ; Muralink: https://apps.apple.com/app/id6443503883 ; Behind The Wall: https://apps.apple.com/us/app/-/id1441805930 ; Electrifly: https://modeldmedia.com/?p=22834
- Kivicube graffiti AR examples: https://www.kivicube.com/post/graffiti-augmented-reality/
- Unreal City (Acute Art) review: https://www.theartnewspaper.com/review/unreal-city-xr-acute-art-review

**Platform lenses and location AR**
- Snap Custom Landmarker launch: https://newsroom.snap.com/custom-landmarkers-launch-in-lens-studio
- Snap Custom Location scan docs: https://docs.lensstudio.com/develop/capabilities/ar/location-and-navigation/custom-landmarker-scan
- Snap City Landmarker docs: https://docs.lensstudio.com/develop/capabilities/ar/location-and-navigation/city-landmarker
- Snap location-AR blog (2026): https://ar.snap.com/blog/best-ar-platform-location-based-ar-landmarkers-lens-studio ; https://ar.snap.com/blog/location-based-ar-lens-studio-landmarkers
- Snap Landmarker guide: https://developers.snap.com/lens-studio/references/templates/landmarker/guide ; 2019 launch: https://www.engadget.com/2019-08-27-snap-lens-studio-tour-templates-landmarkers-update.html
- TikTok Effect House: https://effecthouse.tiktok.com/ ; https://www.digitalmusicnews.com/2023/09/01/tiktok-effect-house-exits-beta-stats/ ; https://newsroom.tiktok.com/en-us/tiktok-effect-creators
- ARCore Geospatial: https://developers.google.com/ar/develop/geospatial ; VPS availability: https://developers.google.com/ar/develop/unity-arf/geospatial/check-vps-availability ; Streetscape Geometry: https://developers.google.com/ar/develop/unity-arf/geospatial/streetscape-geometry ; launch blog: https://developers.googleblog.com/en/build-transformative-augmented-reality-experiences-with-new-arcore-and-geospatial-features/ ; quota: https://developers.google.com/ar/develop/java/geospatial/api-usage-quota ; Geospatial Creator: https://developers.google.com/ar/geospatialcreator/intro
- ARCore Augmented Images guidance: https://developers.google.com/ar/develop/augmented-images
- Apple ARGeoTrackingConfiguration: https://developer.apple.com/documentation/arkit/argeotrackingconfiguration ; detecting images: https://developer.apple.com/documentation/arkit/detecting-images-in-an-ar-experience ; Xcode warnings thread: https://developer.apple.com/forums/thread/97541
- Reality Composer Pro image anchoring thread: https://developer.apple.com/forums/thread/770252
- Vuforia target quality: https://developer.vuforia.com/forum/faq/how-can-i-improve-detection-and-tracking-stability
- Immersal: https://hexagon.com/about/news-media/press-releases/2023/immersal-oy-launches-immersal-city-scale-visual-positioning-system ; https://docs.zap.works/mattercraft/immersal-vps
- Apple Look Around Portugal: https://justinobeirne.com/look-around-release-16 ; https://www.macrumors.com/2024/12/17/apple-maps-web-look-around/ ; Apple pedestrian mapping in Lisbon: https://www.timeout.pt/lisboa/pt/noticias/de-mochila-as-costas-a-apple-anda-a-mapear-a-lisboa-pedonal-042326

**Heritage and city AR**
- Timelooper: https://techcrunch.com/2016/05/10/timelooper-wants-to-put-vr-experiences-in-every-tourist-hangout-around-the-globe ; https://geekdad.com/2016/03/timelooper-app/ ; https://www.timelooper.com/
- CityViewAR: https://ceismic.org.nz/news/hit-labs-cityviewar-app-in-uc-ceismic ; https://www.slideshare.net/slideshow/visualizing-a-new-christchurch/16030161
- Streetmuseum: https://petapixel.com/2010/05/24/museum-of-london-releases-augmented-reality-app-for-historical-photos ; https://www.museumsassociation.org/museums-journal/reviews/2014/05/01052014-web-and-mobile/ ; status: https://museumoflondon.org.uk/discover/museum-london-apps
- Notre-Dame Augmented Exhibition: https://nbm.org/exhibitions/notre-dame-de-paris-the-augmented-exhibition/ ; https://www.npr.org/2024/12/04/nx-s1-5194487/augmented-reality-exhibition-highlights-notre-dame-cathedrals-850-history ; https://www.teo-exhibitions.com/the-story-of-a-world-tour-notre-dame-de-paris-the-augmented-exhibition
- Google Arts & Culture: https://blog.google/outreach-initiatives/arts-culture/explore-art-and-culture-through-new-lens/ ; Geospatial street art: https://artsandculture.google.com/story/the-world-is-your-augmented-canvas-global-street-art-foundation/4QWh1epJ2D_bJQ
- Outdoor AR issues: https://iris.polito.it/bitstream/11583/2981937/1/A%20user%20experience%20analysis%20for%20a%20mobile%20Mixed%20Reality%20application%20for%20cultural%20heritage.pdf ; https://cris.haifa.ac.il/en/publications/enhancing-cultural-heritage-outdoor-experience-with-augmented-rea/ ; AR app review study: https://par.nsf.gov//servlets/purl/10663160 ; https://design.google/library/early-challenges-in-ar-ux

**Lisbon and Portugal**
- Lisboa Romana: https://www.rtp.pt/noticias/pais/app-lisboa-romana-patrimonio-arqueologico-no-ecra-do-telemovel_n1317603
- Lisboa Secreta × tagSpace: https://lisboasecreta.co/a-app-que-te-mostra-o-melhor-da-lisboa-secreta-em-realidade-aumentada/
- Around Us Lisbon: https://aroundus.com/c/204-architectural-monuments-of-lisbon
- Parques de Sintra Palace Thinker: https://www.parquesdesintra.pt/en/digital-resources/digital-experiences/palace-thinker/
- Monserrate: https://ciencia.iscte-iul.pt/publications/enhancing-the-visitor-experience-with-immersive-technologies-and-gaming-the-monserrate-use-case/96249
- Aveiro Art Nouveau Path: https://www.mdpi.com/2571-9408/9/1/4 ; https://blogs.ua.pt/cidtff/?p=80605
- Almeida (X-Plora): https://www.casestudies.com/company/x-plora/case-study/conhecer-almeida-customer-case-study
- Património Cultural 360°: https://theportugalpost.com/posts/portugals-144m-virtual-museum-portal-unlocks-61000-treasures-free-online
- Azulejo academic work: https://repositorio.ulisboa.pt/entities/publication/95c8fadd-b65c-4740-b32f-23ca3275e646 ; https://labvis.ufpa.br/producoes/periodicos/recognizing-and-exploring-azulejos2017 ; https://journals.riverpublishers.com/index.php/JMM/article/view/3789 ; facade tracking: https://dspace5old.zcu.cz/bitstream/11025/10866/1/Martins.pdf
- Turismo de Lisboa azulejos: https://www.visitlisboa.com/pt-pt/locais/azulejos-de-lisboa
- Street Art Cities Lisbon: https://streetartcities.com/cities/lisbon
