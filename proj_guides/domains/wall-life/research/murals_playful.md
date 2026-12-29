# Wall life research: AR murals, live colouring, playful AR

Web research only; nothing tested. "Proposal" / "(inference)" = our reading, not a source claim.
Source depth: "excerpt" = search result summary only, page not opened.

## 1. Verdict: 5 ideas to take
1. Figures step out of the tiles: 2.5D cut-out layers with a painted-in background behind, small slow movement.
2. Ground every pop-out: soft shadow cast on the wall, shading, occlusion, sound; never a flat sticker floating.
3. "Colour a figure, watch it live": the visitor's colours on a pre-authored 2D/3D figure through a UV lookup (Disney method).
4. "Look beneath / look closer" layer: reveal the drawing, a detail or a lost state of the panel, with audio story.
5. Design the share moment: each activation ends in a framed photo/clip worth posting, with the wall visible.

## 2. Ideas and products

### 2.1 Layered 2.5D parallax from the painting (main technique for a tile panel)
- Does: splits a still into foreground/midground/background at different depths; they shift at different speeds as the view moves. https://pixverse.ai/en/blog/parallax-photo-animation
- Premium: subtle drift reads more cinematic than a wide sweep; symmetric ease-in/out so loops do not snap; feathered edges. Same source.
- Built: hand cut-outs or a grayscale depth map, plus inpainting of the uncovered background. Same source.
- Related: web "dynamic paintings" use depth + normal + texture maps as a stack of planar layers (excerpt). https://arxiv.org/pdf/2311.15354
- Cost: hours not stated. Per figure: cut, inpaint, set depth, key the motion (inference).
- Proposal: in URP, quads or meshes per layer anchored to the tracked panel; camera motion gives real parallax for free.

### 2.2 Break-out / pop-out moment
- Does: a singer "bursts through the poster" with glass-shattering effects; teacups break in a Leon Keer scene. https://www.kivicube.com/post/graffiti-augmented-reality/
- Also: creatures and surreal architecture that seem to erupt from walls (César Figueiredo); calligraphy leaping off the wall (Yiying Lu). https://neomaniamagazine.com/street-art-and-augmented-reality/
- Magic (inference): the flat surface is broken once, at a chosen beat, then the figure settles.
- Built: image tracking on the artwork plus animation, video and audio layers. Method per example not stated. https://www.kivicube.com/post/graffiti-augmented-reality/
- Proposal: tiles lift/flip as individual quads, dust particles, ceramic clink, figure emerges, tiles close again.

### 2.3 Reactive rigged characters (Google Playground, Nexus Studios)
- Does: figures perform "hero moves", react to each other and to the user's smile or sad face in selfie mode. https://nexusstudios.com/work/google-playground-sports-ar/
- Premium: shadows and real-world lighting; lifelike reactions. Same source.
- Built: hand animation (Mighty Nice), design by Buda, Google AR tech. Sound not stated. Same source.
- Cost: not stated; rig + clips + reactions is the most expensive option (inference).
- Proposal: a few hero figures with idle / greet / react clips; face reaction only if selfie mode ever exists.

### 2.4 Live colouring (Disney Research, ISMAR 2015)
- Does: child colours a printed line drawing; an animated 3D character wears those colours live, hidden sides too. https://la.disneyresearch.com/publication/live-texturing-of-augmented-reality-characters/
- All points below: the paper, https://la.disneyresearch.com/wp-content/uploads/Live-Texturing-of-Augmented-Reality-Characters-from-Colored-Drawings-Paper.pdf
- Built offline, once per character: UV-mapped mesh from artists, drawing templates, UV "lookup map" that fills hidden areas continuously across seams.
- Built live: clean line art from the camera frame (luminance + adaptive threshold), pick the template, track the page as a deformable surface, rectify, build texture through the lookup.
- Speed on iPad Air 1: about 12 FPS; tracking 41 ms, rectify 17 ms, texture 15 ms (authors say a shader could cut it).
- Limits: drawing needs enough detail for feature points; 12 FPS cannot follow sudden motion; lookup ignores what the user actually coloured.
- Evidence: 40 adults; 60% more motivated to draw, 80% felt more connected to the character.
- Related articles: https://www.awn.com/news/disney-research-app-turns-2d-drawings-3d-characters
- Proposal: colour ON SCREEN (finger on the figure's UV template). No paper, no tracking of a drawing, no lighting problem.

### 2.5 Colouring products
- Purple Glo "AR live colouring": guests scan custom sheets on a tablet, animated 3D models fill with colour as they keep colouring. Content is custom per event; method and user sharing not stated. https://www.purpleglo.co/projects/ar-live-coloring/
- Quiver: print page, scan QR, scan page; it "comes to life just the way you colored it". Needs printed pages; capture method not stated (excerpt). https://apps.apple.com/us/app/id650645305

### 2.6 Image-anchored mural layers (Artivive, BrandXR, Kivicube)
- Does: recognises the artwork and plays video, 2D/3D animation, audio, buttons on top. https://www.brandxr.io/corporate-office-murals
- Museum use: show X-ray/drawing beneath a Schiele, point out missed details, let figures tell their story, photo moment. https://www.artivive.com/discover/how-museums-use-augmented-reality-with-artivive
- Built: upload layers in a no-code browser editor; viewers use the app or a WebAR QR code. Artivive museum page above.
- Targets: straight, evenly lit photos; glare hurts recognition. Audio: headphones or subtitles in quiet galleries. Artivive museum page above.
- Cost: BrandXR says simple projects from 2 weeks, price by quote. https://www.brandxr.io/corporate-office-murals
- Cost: bespoke AR graffiti (mural + digital) from EUR 10,000, six figures at the top. https://www.bookastreetartist.com/ar-graffiti

### 2.7 Video overlay with alpha (for pre-rendered "cinema" shots, incl. Blender/AI video)
- Unity: Android native VP8 lacks alpha support; import with Transcode + Keep Alpha for WebM/VP8 transparency (excerpt). https://docs.unity.com/en-us/engine/6000.3/manual/video/sources/transparency/codecs
- Trade-off (inference): best-looking per effort for one fixed shot, but flat from side angles and not interactive.

### 2.8 3D capture of street art
- Photogrammetry/LiDAR keep depth and surface texture; shown through Artivive or Adobe Aero. Effort not quantified. https://www.renderhub.com/blog/graffiti-reimagined-using-ar-and-3d-to-preserve-street-art-in-digital-space
- Use for us (inference): relief and glaze of real tiles as normal maps so moving light glints on the wall.

### 2.9 Snap Lens Studio (reference for the authoring model)
- Marker tracking puts 3D characters on your own poster/mural; up to 10 markers; marker real size must be set (excerpt). https://developers.snap.com/lens-studio/features/ar-tracking/world/marker-tracking

## 3. Visitor Compose patterns
- Colour it: finger-paint a figure's template, it animates wearing your colours (2.4). Colours also reach hidden sides via the lookup.
- Bring to life: the reward is the movement right after colouring; colour fills while you work. https://www.purpleglo.co/projects/ar-live-coloring/
- Control the character: a study participant asked for it (paper, 2.4). Offer tap-to-act / choose a move.
- Photo moment: named museum goal; also AR postcards/prints in the shop. https://www.artivive.com/discover/how-museums-use-augmented-reality-with-artivive
- Share: design the activation to be worth recording; track scans, dwell, shares. https://www.bookastreetartist.com/ar-graffiti
- Own content = fans' posts: https://www.brandxr.io/corporate-office-murals
- Process time-lapse to share (AR tracing app). https://com-cem-ardrawing-sketch.en.uptodown.com/android
- Tracing helper with opacity slider and step tutorials ("draw this tile motif"). Same source. A different product: paper on a table.
- Stickers: no source in this research. Proposal: period motifs only (ships, birds, tile borders) that snap to the wall plane, cast a shadow and idle-animate.
- Share to Instagram: integration method not researched.

## 4. Anti-patterns (what looks cheap)
- No shadow: objects look ungrounded and floating; no ambient occlusion looks like clip art. https://developers.google.com/ar/design/content/realism
- Unlit materials that ignore room light; flat colours and repeating patterns; textures above 2K; unfinished backsides. Same source.
- No light estimation; visitors feel "wrong" even if they cannot say why (excerpt). https://developers.google.com/ar/develop/lighting-estimation
- Separately anchored objects drift against each other: share one anchor, stay within 8 m (excerpt). https://developers.google.com/ar/develop/anchors
- Too much virtual-camera travel smears edges; smeared or repeated inpaint; jagged cut-outs; loops that snap. https://pixverse.ai/en/blog/parallax-photo-animation
- Weak tracking targets (low contrast, unfocusable). https://www.brandxr.io/corporate-office-murals
- Imperfect tracking ruins the experience (the two who felt less connected, "may be"). Paper, 2.4.
- A hidden layer nobody knows about; purists say screens "sanitise" street art (so keep the real tiles the hero, inference). https://neomaniamagazine.com/street-art-and-augmented-reality/

## 5. Not obtained
- mensxp.com graffiti app: fetch not possible, skipped.
- YouTube -nEvD6xjMjI: only the title "Draw with Flipa Clip Animation on iPad!"; unrelated to AR.
- Particles, sound design and timing values: almost nothing in these sources; needs a game-VFX pass.
