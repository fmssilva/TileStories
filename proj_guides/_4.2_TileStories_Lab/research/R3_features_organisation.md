# R3 · 3D and video in TileStories: the features, and how the app and the framework organise them

Research and design study, 2026-11-17. Scope: the **product** (which 3D, AR and video features, for whom, at what cost) and the
**organisation** (how an author finds, makes, checks, places and ships them in the framework). The tools themselves (3D sourcing
and generation; AI video and animation) are covered by the two sibling reports (R1, R2); this one names them only where the
organisation needs them.

Grounded in, read only: `proj_guides/_4.2_Lab_Merge_Plan.md` (§1-5, the phase table, calls 11, 14, 16),
`_4.2_TileStories_Lab/lab_src/MEDIA_MAP.md`, `BLOCKS_MAP.md`, `SCREENS_MAP.md`, `DESIGN_REVIEW.md`, `PROTOTYPE_STRUCTURE.md` (the
Editor tabs), and Unity on disk (`Framework/Runtime/Blocks/MediaPathRule.cs`, `Blocks/Media/IMediaSource.cs`,
`Core/CardConfigData.cs`, `Blocks/BuiltInBlocks.Media.cs` / `.Meta.cs`). Nothing in the repository was changed or run.
"(guess)" marks a judgement that was not measured. **PROPOSED** marks a new option, field or Unity change for the developer to approve.
Production paths are the project's: **Native** (a Unity feature as is), **Build** (code or a shader we write), **Import** (an asset from
another tool); nothing below is Browser-only.

---

## 0 · Executive summary

- **What makes heritage 3D "wow" in 2026 is not the 3D, it is the place changing in front of you.** The products that are remembered
  put the lost thing back *where it stood* (CityViewAR's fallen Christchurch buildings, Notre-Dame's "time portal", Streetmuseum's old
  photos over the street), keep the moment short, let a voice lead it, and are honest about what is evidence and what is guess. The
  tiresome ones ask the visitor to hold the phone up for minutes, download at the site, drain the battery, move the camera for them,
  or show 3D for its own sake. Pokémon Go players switch AR off; 8th Wall's hosted platform closed on 2026-02-28, taking its cloud
  localisation with it.
- **TileStories already has the right skeleton.** The merge plan's P5 media components (one 3D stage, Model, Panorama, Compare,
  Gallery, hero depth, Azu's portrait), P4's wall, Wall Life and On tap, and P6's blocks cover 10 of the 14 candidate features.
  Unity already has the blocks (`model_3d`, `panorama_360`, `before_after`, `gallery`, `video`, `place_in_ar`), a media kind per file
  type, an `IMediaSource` that Addressables replace "at packaging time", a `CardMediaLibrary` of keyed defaults, and credit / licence
  fields in Gallery and Sources.
- **What is missing is the organisation around the files:** one place that says where every asset came from, who may use it, whether
  AI made it, who checked it, what the visitor sees when motion is reduced, how big it is, and which download it ships in.
- **Feature priorities.** **Must:** Then & now on the card and on the wall; 3D objects to turn (card → "Put it on the wall"); 360 period
  views; video with captions; Azu in 3D; a still for every moving asset. **Should:** the lost building rising (showcase places only, as
  call 14 settled); living tiles (Wall Life + region video); hero depth layers; place it in your room; photo with the 3D; collectible 3D
  tiles (Playful); period sound beds; look-closer pins on models. **Later:** time of day / seasons; animated period scenes in 3D; AR
  portals; shared moments; Gaussian-splat captures.
- **One design rule for the visitor, from the scan:** *lift, look, lower.* Every AR moment is under a minute, is introduced by Azu,
  ends by itself in the card, and has a non-camera twin (the non-AR path the plan already requires).
- **The organisation, in one line:** *define once in a Media Library, assign by key in a block, place on the wall in the Scene view,
  ship in a per-wall pack.* It follows the plan's "define, assign, place" and MEDIA_MAP decision 2 (the configuration lives in the
  card block; the wall and On tap read it by key).
- **Data model:** a `MediaAsset` record (kind, words and alt text per language, files with versions and LODs, provenance, evidence
  and certainty, accessibility fallbacks, disclosure label, review state, budget class, usage), a `MediaJob` record (prompt → provider →
  cost → candidates → review), and a `WallPack` record (tiers Essential / Full / Showcase with sizes). All PROPOSED, no name clash found
  in `Assets/`.
- **Editor:** a new **Media** tab (the seventh, an accordion like the others): Library, Review, Jobs, Packs and offline, Labels and
  credits, Preview & Test. Every block's asset row becomes a picker on the Library with Find… and Generate… entries. Placement stays
  in the block (Specific Marker) and the Scene view (P4's Phone | Scene switch).
- **Review workflow:** Draft → In review → Approved → Retired (Rejected returns to Draft). **Only Approved assets ship** (a build
  check, the same pattern as "no key in a build" and "a voice offered to visitors covers 100 %"). A "Ready for visitors" line per wall,
  as the Languages tab already has per language.
- **Disclosure:** EU AI Act Article 50 applies from 2026-08-02; the Commission's final Code of Practice and three EU icons (basic,
  fully AI-generated, partially AI-modified) exist. Heritage practice (London Charter, Seville Principles) asks for more: evidence vs
  hypothesis, levels of certainty. So every reconstruction carries a small label on first view ("Reconstruction", plus the EU icon
  when AI took part) and one tap opens "How we know" (sources, certainty, who checked, which tool). Shared photos keep the label.
- **Claude + MCP as the author's assistant:** it finds (licensed models, archive pictures), generates (through Blender / video MCPs),
  optimises (decimate, compress, LODs, posters, captions), checks (the review checklist, budgets, alt-text drafts) and places (writes
  the block fields as Editor events, so Undo works). It **writes only Drafts and never approves**. Humans decide: historical claims and
  certainty, licences and permissions, spend above the threshold, likenesses of real people, the label level, approval, publishing.
- **Where it lands:** P4 (Wall Life, region video fill, On tap's media buttons, album), P5.1-P5.2 (the components, the rise, Compare on
  the wall, depth, portrait), **a new P5.3 "Media Library v0"** (records, review, labels, still fallbacks, the pack meter; one round,
  PROPOSED), P6.5 (the media blocks as hosts, video with captions, look-closer pins), and after the merge: jobs and the assistant,
  Addressables packs and offline, capture and share, sound beds, place-in-room in Unity, time of day, portals, shared moments.

## 1 · The decisions for the developer

Each is "which default for this Editor option", with a recommendation. Every other option stays in the Editor (a framework).

| # | The feature, in plain words | Editor option | Recommended default | Other choices kept |
|---|---|---|---|---|
| D1 | One list of every picture, model, panorama, clip and sound a wall uses, with where it came from | Where the Media Library lives | **A new Media tab** (seventh tab, an accordion); every block's asset row picks from it | Per-block files only (today's path fields) as a developer-only view |
| D2 | When the Library is built | Merge phase | **A new P5.3 round** (records, review state, labels, still fallbacks, the pack meter); jobs and the assistant after the merge | Everything after the merge |
| D3 | Only checked assets reach visitors | Ship only approved assets | **On, a fixed rule for visitor packs and published builds**; the Editor and the Lab preview show drafts with a Draft badge | -- (not an option) |
| D4 | A second person checks before approval | Second reviewer | **Off** (a solo author approves and the record says so); On for institutions | On |
| D5 | Visitors learn that a reconstruction is a reconstruction, and when AI made it | Reconstruction label | **A small tag at first view on the media frame or beside the wall object ("Reconstruction", with the EU icon when AI took part); one tap opens "How we know"** | Tag at first view, then only in the card; for photoreal AI content the tag is a fixed rule |
| D6 | How sure we are about each part of a reconstruction | Show certainty | **On demand:** a "How sure are we?" switch in the full-screen view tints hypothetical parts; the risen ghost is already translucent | Always / Off |
| D7 | The wall's media is on the phone before the walk | Download pack | **Ask before the first visit, on Wi-Fi, Essential + Full pre-selected; Showcase streamed when near** | Essential only / Everything / Stream all |
| D8 | Moving media never makes anyone dizzy | Still fallback for a moving asset | **Required (build check);** default per kind: model at its start view, rise shown risen with a 0.2 s fade, video as poster + Play, loops still under Calm | Per asset: Still / Poster with Play / Hide |
| D9 | AR moments stay short | "Lower the phone" hint | **On after 45 s** of a held AR moment; the moment then offers the card | Off / 30 s / 60 s |
| D10 | Looking at a model at home | Place it in your room | **In-app** (the same model, label and offline pack) | Hand off to AR Quick Look / Scene Viewer; Off |
| D11 | A souvenir photo with the 3D | Photo with the 3D | **On; the label and the credit line are drawn into the photo** (the label a fixed rule for AI content) | Credit Off for non-AI content |
| D12 | The sound of the place in 1750 | Sound bed | **Off until the visitor chooses it** (call 11's "music off until chosen"); it ducks under Azu | On at start |
| D13 | Quality that fits the phone | Detail level | **Auto** (device tier; Battery saver below 20 %) | High / Medium / Low / Battery saver |
| D14 | Paid generation | Spend | **Every paid job asks first, with its estimate;** a monthly cap per provider shown as a meter (as the Azure voice credits) | Ask above an amount |
| D15 | What the assistant may do alone | Assistant | **Find and draft** (it writes Drafts and fills provenance; placing asks) | Off / Find, draft and place |
| D16 | How a block refers to a file | Asset reference | **By library key** (`media:<id>`, beside Unity's existing `default:<key>`), the file path kept inside the record | By path (today) |

## 2 · Competitive scan (current as of November 2026)

### 2.1 · What each one does with 3D, AR and video

| Product | What it offers | What makes it "wow" | What makes it tiresome or risky | Lesson for TileStories |
|---|---|---|---|---|
| **Google Arts & Culture** | Art Projector (real-size artworks in AR), Pocket Gallery (a whole gallery in AR you walk into), 3D models of at-risk sites (Heritage on the Edge, with CyArk and ICOMOS), Art Selfie; it also hosts the **Grande Panorama de Lisboa**, the 23 m azulejo panorama that W's wall is | Scale: a real painting at real size in your room; a site you could never visit in 3D | A download per Pocket Gallery (guess on its size); AR as a separate mode far from the story | The panorama TileStories uses already lives on Arts & Culture: a natural partner source with provenance. Real-size is a strong cheap wow for tiles |
| **Smartify** | Audio tours, **Timed Images** (pictures change in sync with the narration), AI-personalised tours (by time, access needs, taste) with real artists' voices kept, an AR game for the Smithsonian American Art Museum, immersive ASMR soundscapes (Cutty Sark), audio description at the Science Museum | The voice leads and the screen follows; AI personalises but humans curate | Mostly 2D; AR is a side game | Azu already is the leading voice; the media should be *cued by the narration* (the tour's focus), not found by the visitor |
| **Timelooper** | First-person historical moments (Washington's inauguration, a 360 of 1980 New York); today an immersive exhibition design studio | Being *there* at the moment | Headsets, staged reenactments presented without saying they are modern productions | A period scene must say it is a reconstruction (MuseumNext's lesson) |
| **Lithodomos / Rome Reborn** | Scholarly reconstructions of ancient sites (Rome Reborn 4.0, Flyover Zone's guided "Flight over Ancient Rome") | Scientific accuracy as the selling point; a guide's narration over the flight | Paid, VR or desktop, not on site | Accuracy and a named expert are part of the value; show who checked |
| **CityViewAR** (Christchurch, after the 2010-11 earthquakes) | Geo-located 3D of buildings the earthquakes destroyed, seen on the empty sites | The closest analogue to Lisbon 1755: the lost building, on its own ground | geo-located by 2012 phone sensors, so the model drifts off its site (guess); outdoor glare | The emotional core is right; anchoring must be precise. TileStories anchors to the tile wall's markers, which is more precise than GPS |
| **Streetmuseum** (Museum of London) | Historic photographs laid over today's street at the same spot; D&AD-awarded | Then and now, aligned, in your hand | Needed the right standpoint; image only | Then & now on the wall (X14) with four corner points is the same idea, better aligned |
| **Notre-Dame, the Augmented Exhibition** (Histovery) | A HistoPad tablet; **20 fully reconstructed key moments** over 850 years, a "time portal" per moment, from the foundations to the restoration site | Many short moments, each one tap, all in one object | A dedicated device; long visits | Many short moments beat one long one; a moment per place, chosen by the guide |
| **Lisboa Story Centre** (Terreiro do Paço) | Sets, multimedia, a multilingual "storyteller", a sensory theatre for the 1755 earthquake, an interactive virtual scale model of the centre | The story told in a voice, then the place shown | Indoors only, away from the real walls | TileStories brings the storyteller to the real wall; the model of the centre is a good "place it on your table" use |
| **Quake** (Lisbon Earthquake Museum) | Video mapping, special effects, a 1755 earthquake simulator | Strong physical drama | Accessibility: the full simulator needs chairs that shake; Quake offers a watch-only area | Every dramatic effect needs a calm twin (the Reduce Motion rule) |
| **City and Spectacle: a vision of pre-earthquake Lisbon** (CHAIA, University of Évora, with Beta Technologies) | A research reconstruction of the Ribeira Palace exteriors, Chapel Street, the Clock Tower, the Patriarchal Piazza and the Opera do Tejo, in OpenSimulator | Scholarly, documented, about exactly TileStories' wall | A virtual world, not on site; reuse terms not stated | The best evidence source for "the lost building rises" at the Ribeira Palace; ask before reuse, cite it in "How we know" |
| **Niantic / 8th Wall** | Lightship VPS (centimetre localisation at mapped places), 8th Wall WebAR | Content locked to real places | **8th Wall's hosted platform ended 2026-02-28**; hosted projects stay live until 2027-02-28; VPS for Web is not in the open-source engine | Do not depend on a third party's cloud localisation. The tile wall's own image markers are the anchor; geospatial is an option, never the base |
| **Snapchat Lenses** (Landmarkers, Custom Landmarkers) | AR content locked to famous buildings, and to any building a creator scans | Shareable: the effect is made for a photo | A lens is a moment, not a visit | The photo is part of the wow; build "Photo with the 3D" with the label kept |
| **Apple AR Quick Look / Google Scene Viewer** | "View in your space" for USDZ / glTF from a page or an app, no app of one's own needed | Zero friction, real scale | Leaves your app: your label, words and guide are gone | "Place it in your room" stays in-app by default (D10) |
| **ARCore Geospatial / Streetscape Geometry** | Building meshes within 100 m, rooftop anchors, geospatial depth to 65 m | Occlusion by real buildings outdoors | Needs Street View coverage and a network; Google-only service | A later option for street-scale scenes; the wall stays marker-anchored |
| **Pokémon Go** | AR+ placement, buddy in AR | Creatures in your world | Many players turn AR off: battery, heat, slower play | AR must earn its place; everything works without the camera |
| **Gaussian splats** (Scaniverse, SuperSplat, Cesium 3D Tiles with LOD) | Photoreal captures of today's rooms and streets | Photorealism from a phone scan | Not native in Unity or Unreal as of September 2026 (a community package exists); heavy | Later: a capture of *today's* interiors, not of the past |

### 2.2 · What makes the best of them "wow"
1. **The place itself changes,** at its real spot and scale: the lost building on its ground, the old picture over the live tiles.
2. **Short, authored moments** (Notre-Dame's 20 key moments), each one tap, rather than an open AR sandbox.
3. **A voice leads** (the Story Centre's storyteller, Smartify's timed images): the media appears when the story points at it.
4. **Honesty adds trust:** a named reconstruction, its sources, and a scholar's name (Rome Reborn's selling point).
5. **Something to take home:** a photo, a collected item.

### 2.3 · What makes them tiresome
| Problem | Why it happens | TileStories' answer |
|---|---|---|
| **Battery and heat** | camera + tracking + GPU + decoding at once; heat throttles and drains faster | AR only in moments; the stage renders on demand (MEDIA_MAP §2.0); one model on the wall at a time (Unity's rule); Detail level Auto with a Battery saver (D13) |
| **Arm fatigue** ("gorilla arm") | holding the phone up for minutes | lift, look, lower: the "Lower the phone" hint at 45 s (D9); the card works with the phone down |
| **Downloads at the site** | big files on a weak network in a square | per-wall packs fetched before the visit on Wi-Fi (D7); posters and stills always in the Essential pack |
| **Motion sickness** | camera moves the visitor did not make, parallax, spinning, fast zooms | no automatic camera moves in AR; Reduce Motion and Calm (call 13); a still for every moving asset (D8); yaw-only turning on the wall (call 14) |
| **Gimmicks** | 3D with no story; effects for every place | showcase rule: the rise only on 5-6 places (call 14); one wow moment per place, cued by Azu |
| **Platform risk** | a cloud service shuts (8th Wall) | marker anchoring owned by the app; open formats (glTF, MP4, WebVTT); assets in the wall's own pack |
| **False history** | vivid reconstructions read as fact | the label and "How we know" (D5, D6) |
| **Exclusion** | effects that need a body able to stand, shake, see or hear | calm twins, captions, transcripts, alt text, audio description |

### 2.4 · The rules this gives the product
1. **Lift, look, lower.** An AR moment is under a minute, starts from Azu or a button, and ends in the card.
2. **Everything has a non-camera twin** (the plan's non-AR path: Explore → card, with the guide).
3. **One wow per place,** chosen by the author; the showcase places get the rise.
4. **The wall is the anchor** (markers), never a third-party cloud.
5. **Nothing moves without a still** (Reduce Motion, Calm).
6. **Every reconstruction says what it is** and how we know.
7. **Download before, not at the wall.**
8. **The visitor can take the moment home** (a photo, a collected tile), with its label and credit.

## 3 · The features

### 3.1 · Each feature, its value, its cost and its path
Author effort is per place (guess). Device cost: **Low** (pictures, one quad), **Medium** (a 512² render target on demand, a 360 texture,
hardware video decode, one model in AR), **High** (sustained 3D + decode in AR, stencils, many animated meshes).

| # | Feature | Visitor value | Author effort | Device cost | Unity path | Hosts | Priority | Lands |
|---|---|---|---|---|---|---|---|---|
| F1 | **Then & now** (Compare: two pictures in the card; the old painting over the live tiles on the wall, with a wipe) | sees what the wall was, aligned | 15-30 min: a licensed old picture, four corners dragged in the Scene view | Low | card: **Native** (`overflow: hidden`, `BeforeAfterBlockView`); wall: **Build** (a world quad on four corners with an alpha-mask threshold, cheap) | card, full screen, wall | **Must** | P5.2; the block in P6.5 |
| F2 | **3D objects to turn** (the turntable; "Put it on the wall" carries the yaw) | holds the object, sees its back | 30 min with a licensed model; 2-6 h to capture or generate and clean | card Low-Medium; wall Medium | **Native** (`CardPreviewStage` render texture) + **Import** (GLB by glTFast) + **Build** (yaw-only drag on the placed model, `TurntableRule` reused) | card, page, full screen, wall | **Must** | P5.1; P6.5 |
| F3 | **The lost building rises** (first tap: the 1755 building grows from the tiles, settles as a translucent ghost) | the story of 1755 without words | High: a documented model, 2-10 days scholarly, or 0.5-2 days for an AI draft + expert review (guess); evidence notes | Medium (one model; a 1.2 s world-height clip) | **Import** + **Build** (clip in the URP shader; the tile-grid dissolve later, medium) | wall, full screen | **Should** (On for showcase places only: call 14) | P5.1 (the rising clip); the dissolve after the merge |
| F4 | **360 period views** (inside the palace, the square in 1750) | stands inside a lost space | 2-4 h if a render or a painting-derived 360 exists, + review | Medium (a 2:1 texture) | **Native** (`PanoramaBlockView`, gyro by `PanoramaGyroRule`) | card, page, full screen | **Must** (the block exists) | P5.1; P6.5 |
| F5 | **Video** (archive film, a short animated painting, a period clip; the hero's loop) with captions and a transcript | motion and sound where a still is not enough | 1-4 h a clip with captions (AI-animated clips: R2) | Medium (hardware H.264) | **Native** (`VideoPlayer`, `VideoBlockView`, `MediaKind.Captions` .vtt) + **Import** | card, page, full screen, hero | **Must** (block); Should (AI-animated) | P6.5 (block), P6.2 (the hero's `video_loop`) |
| F6 | **Living tiles** (figures on the panel move: a bird, a cloth, a hinged door, a guest walking past; or a clip playing inside a region's outline) | the wall feels alive, invites looking closer | 1-3 h an effect (cut layers, sprites); an AI-animated tile clip 1-2 h + review | Low (2D sprites) to Medium (a video on a region) | **Build** (Wall Life kinds K1-K6) + **Import** (PSD Importer and 2D Animation, Particle System, video on a region mesh with planar UVs) | wall | **Should** | P4.3 (Wall Life), P4.1 (a region's media fill); AI clips after the merge |
| F7 | **Hero depth layers** (the living painting: 2-3 layers drift apart) | the card opens with depth | ~15 min a hero | Low | **Import** (layers) + **Native** (translated elements); PROPOSED `HeroDepthRule` | the card's hero | **Should** (showcase heroes, call 11) | P5.2 |
| F8 | **Azu in 3D, three homes** (the bar's disc portrait, the dock, on the wall during a tour) | one warm character everywhere | done (5 GLBs) | Low (256² portrait when he moves) | **Build** (second camera to a render texture) + **Import** | bar, dock, wall | **Must** (call 11) | P4.3 (the disc), P5.2 (the portrait) |
| F9 | **Look-closer pins on a model** (numbered pins on parts of the model open a note, as the Hotspot Image block does on pictures) | learns what each part is | 15 min a model | Low | **Build** (pins projected from the model to the render texture; Hotspot's pin component) | card, full screen | **Should** | P6.5 (PROPOSED `model_3d.hotspots` field) or after the merge |
| F10 | **Place it in your room** (the model, or a scale model of the old centre, on a table at home) | the visit continues at home; schools | none: reuses F2 with a scale preset | Medium | **Native** (AR Foundation plane detection; `ArPlacementService` exists for the wall) + PROPOSED `place_in_ar.anchor = on_surface` | AR at home, from Explore | **Should** | P5.1 (the option and a Lab mock); Unity after the merge |
| F11 | **Photo with the 3D** (the wall with the risen palace and Azu, shared) | a souvenir; word of mouth | none per place | Low (one capture) | **Native** (AR camera image + UI composite, `ScreenCapture`) + **Import** (a share plugin) | wall | **Should** | after the merge (W's planned "Capture & share" row) |
| F12 | **Collectible 3D tiles** (a found place adds a tile you can turn in the album) | a reason to walk to the next wall | none if the tile is made by script from the place's picture | Low | **Native** (a stage slot) + **Build** (the tile mesh by script) | album, Collect block | **Should** (Playful) | P4.4 (album), P6.4 (Collect), the 3D face P5.2 or after |
| F13 | **Period sound beds** (bells, the river, a market of 1750), ducked under Azu | atmosphere with eyes free | 30-60 min a place (CC0 libraries or generated + review) | Low | **Native** (`AudioSource`, streamed) | wall, card | **Should** (Off until chosen, D12) | P4.4 (the Settings row and the sound service hook); the content after the merge |
| F14 | **Time of day and seasons** (the reconstruction lit like now, or an authored light: the morning of 1 November 1755, a festival night) | the ghost belongs to the real scene | 30 min a preset | Low (light estimation) to Medium (shadows) | **Native** (AR Foundation light estimation, DESIGN_REVIEW X4) + **Build** (presets) | wall, full screen | **Later** | after the merge |
| F15 | **Animated period scenes in 3D** (a procession, a ship arriving) | the street alive | very high: days to weeks a scene | High | **Import** (Animator, Timeline) + **Build** | wall, full screen | **Later** (use F4, F5 and model moments first) | after the merge |
| F16 | **AR portals** (a doorway on the wall opens into the 1755 interior) | stepping into the past | Medium (a 360 + a door frame) | Medium-High; walking blind in public; motion sickness | **Build** (stencil shader) + **Native** (the panorama sphere) | wall | **Later** | after the merge; the full-screen 360 covers it until then |
| F17 | **Shared moments** (two visitors see the same rising together; a wall event on 1 November; reactions left at a place) | social, memorable | a framework service, then light per place | network | **Build** + a server (after the token Worker) | wall, Explore's Moments | **Later** | after the merge (Explore's Moments stays hidden until it opens something: SCREENS_MAP decision 7) |
| F18 | **Splat captures of today's interiors** | photoreal "now" | a phone scan + cleaning | High | **Import** (community Unity package; not native as of 2026-09) | full screen | **Later** (watch) | after the merge |

### 3.2 · How the visitor finds them (the app's organisation)
- **On the wall:** On tap's buttons (3D here, 3D viewer, 360, Then & now) show only when the place has the block (W's `NEEDS` rule;
  MEDIA_MAP decision 2). The Radial default (call 11) keeps them one tap away. The showcase rise plays once on the first tap.
- **In the card:** the media blocks, gesture blocks opening from their Open Row (call 16), the label row on each.
- **With the guide:** the tour's focus cues the media ("Look up: the palace stood right here"), as Smartify's timed images. A guide
  line words it warmly, never "Now: 3D Model".
- **Without the camera:** Explore → card shows every medium in the card hosts; wall-only features are hidden (SCREENS_MAP decision 7).
- **Settings** (W's five areas): Your visit gains **Downloads** (this wall: size, downloaded, remove); On the wall gains **Detail level**;
  Sound and motion holds **Sound of the place**, Reduce Motion and Calm.

## 4 · The organisation in the framework (the author's side)

### 4.1 · What exists to build on
| Part | Unity today | Lab today | What this report adds |
|---|---|---|---|
| File kinds | `MediaKind` Image, Audio, Captions, Video, Model, Panorama (`MediaPathRule.cs`) | `core/assets.js`, `assets/`, `.glb.js` | Splat (later); no other kind needed |
| Where files live | the wall's `media_resources_path` inside Resources; `default:<key>` into the Framework's `CardMediaLibrary`, a wall override possible | `assets/media/` (P5.1) | a record per asset, with provenance and versions |
| Loading | `IMediaSource` (lazy, released when unbound); "Addressables replace it at packaging time (work plan Stage 6) behind this same interface" | the stage loads on demand (MEDIA_MAP §3) | per-wall packs behind the same interface |
| Credits | Gallery items' `credit`; element media's credit; Sources' `licence`, `content_status` (Verified / Draft) | the same fields | provenance on the asset, so a credit is written once |
| Checks | the build refuses a key in assets; `DevFeatureBuildGuard` | the build's 12 MB check (PROPOSED in MEDIA_MAP) | the build refuses an unapproved asset in a visitor pack |

### 4.2 · The data model (PROPOSED; Unity names, no clash found in `Assets/`)

**`MediaAsset`** (one per asset; Lab: `D.media.assets[<id>]`; Unity: a wall's `MediaLibrary` asset, grown from `CardMediaLibrary`)

| Field | Type | Notes |
|---|---|---|
| `id` | key | `ribeira_palace_1755`; blocks store `media:<id>` (D16) |
| `kind` | `MediaKind` | Image / Panorama / Model / Video / Audio / Captions |
| `title`, `alt` | text per language | `alt` required: what it shows, for screen readers and the guide |
| `versions[]` | list | each: `version`, `date`, `note`, `files[]`, `status`; one version is `current` |
| `files[]` (per version) | list | each a rendition: `role` (`master`, `lod0`, `lod1`, `lod2`, `poster`, `still`, `captions_<lang>`, `transcript_<lang>`, `audio_description_<lang>`), `path`, `bytes`, `hash`; models: `triangles`, `texture_px`, `compression` (KTX2, meshopt); video: `width`, `height`, `seconds`, `codec` |
| `budget_class` | enum | `essential` / `full` / `showcase`: which pack tier it ships in |
| `provenance.origin` | enum | `captured` (photo, scan), `authored` (made by a person), `scholarly_reconstruction`, `ai_assisted`, `ai_generated` |
| `provenance.source` | text, url | institution, archive reference, page |
| `provenance.creator`, `rights_holder` | text | -- |
| `provenance.licence` | enum + text | CC0, CC BY 4.0, CC BY-SA 4.0, With permission, Own work, **Unknown** (never shippable) |
| `provenance.attribution` | text per language | the credit line drawn under the media and in shared photos |
| `provenance.permission` | file or note | for "With permission" |
| `provenance.generator` | object | AI only: `tool`, `model`, `model_version`, `prompt`, `seed`, `inputs[]` (asset ids), `job` (a `MediaJob` id), `cost`, `date` |
| `provenance.c2pa` | yes / no | whether the file carries a Content Credentials manifest (kept, never stripped) |
| `evidence.sources[]` | links | to the card's Sources block items (one list of sources, not two) |
| `evidence.certainty` | enum | `documented` / `inferred` / `hypothetical`; optional per part (`parts[]`: name, certainty) for D6 |
| `evidence.note` | text per language | the "How we know" paragraph (paradata in a sentence or three) |
| `motion.still` | file role | required for every moving asset (D8) |
| `motion.reduced` | enum | `still` / `poster_play` / `hide` |
| `motion.calm` | enum | `no_loops` (default) / `as_follow` |
| `disclosure.label` | enum | `none` / `reconstruction` / `ai_assisted` / `ai_generated` |
| `disclosure.eu_icon` | enum | `none` / `basic` / `ai_modified` / `ai_generated` (derived from origin; the reviewer confirms) |
| `review` | object | `state` (Draft / In review / Approved / Rejected / Retired), `requested_by`, `reviewer`, `date`, `checklist{}`, `notes` |
| `usage` | computed | which blocks, places and walls use it; a Retired asset in use is an error |
| `tags` | list | free |

**`MediaJob`** (Lab: `D.media.jobs[]`; Unity: an Editor-only record, never in a build)

| Field | Notes |
|---|---|
| `id`, `type` | `generate_model`, `generate_video`, `animate_picture`, `generate_panorama`, `generate_sound`, `optimise_model` (decimate, LODs, KTX2), `make_poster`, `cut_depth_layers`, `transcribe` (captions), `render_voice` |
| `provider`, `via` | the service and the route (an API, an MCP server, Blender) |
| `prompt`, `inputs[]`, `params` | inputs are asset ids (a painting, a photo) |
| `estimate`, `spent`, `approved_spend_by` | D14 |
| `requested_by` | a person or `assistant` |
| `state` | Queued / Running / Done / Failed / Cancelled, with the log |
| `outputs[]` | new `MediaAsset` ids, always Draft, provenance filled from the job |

**`WallPack`** (Lab: `D.media.packs[<wall>]`; Unity: an Addressables group per wall and tier, PROPOSED)

| Field | Notes |
|---|---|
| `wall`, `version`, `built` | -- |
| `tiers` | `essential` (words, pictures, posters, stills, captions, the chosen language's voice), `full` (LOD1 models, 360s, video at 720p), `showcase` (LOD0, the rising models) |
| `bytes` per tier | shown in the Editor and in the visitor's Downloads |
| `budget` per tier | defaults (guess, to measure): Essential ≤ 60 MB, Full ≤ 250 MB, Showcase streamed; a model's LOD1 ≤ 5 MB, a showcase model ≤ 15 MB in Unity and ≤ 2 MB in the Lab (MEDIA_MAP §3) |
| `languages`, `voices` | which ship |

**The visitor's side (`P`):** `P.downloads[<wall>]` (tier, version, bytes), `P.prefs.detail` (D13), `P.prefs.soundBed` (D12). Settings
writes `P`, never `D` (plan, P2).

### 4.3 · The Editor screens
Today's tabs: Detail Card, Guide, Specific Marker, Languages & Terms, Global Scene, App. PROPOSED: **Media**, the seventh, an accordion
with sticky headers like the Guide, Detail Card and Global tabs, each row with its ▸ demo and ? help.

1. **Library.** A grid of thumbnails with filters (kind, review state, origin, licence, used by, budget class) and a search. Each
   asset opens as a foldout:
   - *Preview* (its demo: the stage slot turns the model; a video plays; a 360 pans), with the device tier and Reduce Motion switches
     of the profile bar applied;
   - *Files and versions* (a table: role, size, triangles or pixels, against the tier's budget as a green / amber / red badge; Make
     LODs…, Make poster…, Restore a version);
   - *Where it comes from* (origin, source, creator, licence, attribution per language; the AI job's details read only);
   - *How we know* (evidence links to Sources, certainty, the note per language; a preview of the visitor's second layer);
   - *Accessibility* (alt text per language, captions and transcript per language, audio description, the still and the Reduced and
     Calm behaviour, each with its demo);
   - *Label* (the tag as the visitor sees it, the EU icon);
   - *Used by* (every place and block, each a link that opens it in Specific Marker);
   - *Review* (state, checklist, notes, Approve / Reject / Retire).
2. **Review.** The queue of assets In review, oldest first, each with its checklist and a side-by-side preview at the wall's
   position. Approve is a human Editor event (never available to the assistant, §5).
3. **Jobs.** New job (type, provider, prompt, inputs picked from the Library, estimate) → running jobs → finished jobs with their
   candidates; a spend meter per provider per month (the same look as the voice coverage and Azure credit rows).
4. **Packs and offline.** Per wall: each tier's size against its budget, the largest assets, what is missing a still or a poster,
   Build pack (Unity), Simulate offline (Preview & Test).
5. **Labels and credits.** The label rules (D5, D6), the credits page the app generates from every shipped asset's attribution, and
   the AI disclosure words in each language.
6. **Preview & Test** (Lab only, marked LAB ONLY): device tier, battery saver, offline, slow network, Reduce Motion and Calm.

**In the other tabs:**
- **Specific Marker › a block's asset row** becomes a picker on the Library (search, thumbnail, state badge) with **Find…** (search
  licensed sources) and **Generate…** (opens a job prefilled with the place and the block). A Draft asset shows on the phone with a
  Draft tag in the Editor's preview only.
- **Global Scene › the Scene view** (P4's Phone | Scene switch) places what is on the wall: the 3D model's offset, scale and yaw
  handles, Then & now's four corners, a region's video fill, Wall Life anchors. The values stay in the block (MEDIA_MAP decision 2).
- **App › Settings** offers Downloads, Detail level and Sound of the place to the visitor (each On / Off, as P2.3a's rows).
- **Languages & Terms › Ready for visitors** gains one line per language: alt text, captions and transcripts N of M.

### 4.4 · The review workflow
```
Find… / Import / Generate…   →  Draft  →  In review  →  Approved  →  (in a pack)  →  Retired
                                   ↑            │
                                   └─ Rejected ←┘   (with a note; a new version goes back to Draft)
```
**The checklist** (each line checked by the Editor where it can be, by the reviewer where it cannot):

| Check | Who checks | All kinds | Models | Video / audio | Reconstructions | AI-made |
|---|---|---|---|---|---|---|
| Licence known (not Unknown) and attribution written | Editor + human | ✓ | | | | |
| Alt text in every wall language | Editor | ✓ | | | | |
| A still and its Reduced / Calm behaviour | Editor | moving only | | | | |
| Within the tier's budget | Editor | ✓ | triangles, textures | resolution, length | | |
| Upright, metres, origin at its base, faces the wall | Editor (bounds) + human | | ✓ | | | |
| Captions and transcript per language; no flashing above 3 a second (WCAG 2.3.1) | Editor + human | | | ✓ | | |
| At least one evidence source and a certainty level | Editor + human | | | | ✓ | |
| The label level and the EU icon confirmed | human | | | | ✓ | ✓ |
| The job record attached (tool, model, prompt, inputs, cost) | Editor | | | | | ✓ |
| No likeness of a real person made without a basis | human | | | | | ✓ |

**Gates (fixed rules, not options):** a visitor pack and a published build contain only Approved assets (the build refuses, as it
refuses a key); a Retired asset in use fails the Editor's check; Approve is a human Editor event. **Options:** a second reviewer (D4).
**A test** fails when a place offered to visitors uses an asset that is not Approved, the same shape as the voice coverage test.

### 4.5 · Generation jobs from the Editor
- **Prompt → job → review → approve.** A job is started from the Library, from a block's Generate…, or by the assistant (as a draft
  request the author confirms when it costs money, D14).
- **Prefilled from the place:** the place's name and period, its card's Sources, the wall's picture crop and, for a reconstruction,
  the evidence pictures as inputs. The prompt is shown and editable.
- **Results are Drafts** with provenance filled from the job; Content Credentials manifests from the provider are kept.
- **Keys:** as for the voices, a provider key lives on the author's machine (Lab: `keys.local.js`; Unity: EditorPrefs), never in a
  published page or a build (the existing build check).
- **Which providers:** the sibling reports (R1 3D, R2 video). The organisation is provider-neutral: a provider is a row with its
  route (API, MCP server, Blender), its price unit and its monthly cap.

### 4.6 · Placement on the wall
- The anchor is the place's marker on the tile wall (image tracking), never GPS or a cloud service (§2.1, 8th Wall).
- The values live in the block (MEDIA_MAP decision 2): `on_wall`, `offset_cm`, `scale`, `height_cm`, `start_yaw`, `rotate`, `zoom`,
  `move`, `rise`; Compare's `corners`, `wall_picture`. The Scene view's handles write them; Undo steps through them.
- Fixed rules on the wall: one model at a time (Unity), yaw only and upright (call 14), zoom by walking.

### 4.7 · Per-wall packs and offline
- **Before the visit:** the first open of a wall asks, on Wi-Fi: "Ribeira · 84 MB for the walk, so the 3D and the voices work
  without a signal" (D7; the size is an example). Essential is always fetched with the wall's words.
- **At the wall:** everything in the pack works offline: cards, media, recorded voices, the tour. What needs the network says so
  plainly: live answers (the device voice, labelled, as the plan already does), generation, sharing.
- **Unity path:** Addressables with a remote catalog, a group per wall and tier, labels per tier (**Native** package; the
  `IMediaSource` swap is already planned for Stage 6); glTF with KTX2 textures and meshopt compression imported by glTFast
  (**Import**). Pre-download is an Addressables call with progress. The Lab mirrors it with the pack meter and Simulate offline only.

### 4.8 · Accessibility and Reduce Motion for every moving asset
**The rule:** nothing moves without a still, and the visitor's motion level decides (Follow the phone / Calm / Reduced, call 13).

| Moving asset | Follow the phone | Calm | Reduced |
|---|---|---|---|
| Model auto-spin | spins (12°/s) | still at `start_yaw` | still; drag kept |
| The rise | 1.2 s clip | the clip (the visitor started it) | shown risen, a 0.2 s fade |
| Video loop (hero, region fill) | loops | poster | poster + Play |
| Video the visitor plays | plays | plays | plays (it is chosen) |
| Hero drift, depth layers | drift | still | still |
| Wall Life | per row | no loops the visitor did not start | the row's own setting: static or hidden |
| 360 by turning the phone | follows | follows | dragging only |
| Portal (later) | opens | opens with a fade | the 360 in the card instead |
| Sound bed | as chosen | as chosen | as chosen; never autoplays with Reduced |

Also: alt text for every model and picture; captions (`.vtt`, Unity's `MediaKind.Captions`) and a transcript for every clip with
speech; audio description for showcase clips; the label readable by screen readers. **Unity path:** Unity 6's `AccessibilitySettings`
exposes font scale, bold text and closed captions on iOS and Android, **not Reduce Motion**, so the OS setting needs a small native
bridge (**Build**: iOS `UIAccessibility.isReduceMotionEnabled`; on Android the system's remove-animations setting, guess at its exact
key), feeding the motion service of P2.3b.

### 4.9 · Disclosure labels
- **Why:** heritage practice asks that a visualisation "accurately convey ... the status of the knowledge that it represents, such as
  distinctions between evidence and hypothesis" (London Charter); the Seville Principles ask to show "the different levels of
  accuracy". In the EU, Article 50 of the AI Act applies from 2026-08-02: AI-generated images or video that resemble existing places
  or events and could pass as authentic must be disclosed at first exposure, the label must stay visible when content is reshared,
  and the Commission published three icons (basic, fully AI-generated, partially AI-modified). A conversational guide must say it is
  an AI (Article 50(1)): Ask Azu's panel should say so in its first answer. Text on matters of public interest is exempt when a person
  reviewed it and holds editorial responsibility, which the review workflow documents. (Not legal advice; the developer should confirm
  how a fictional mascot's synthetic voice and an artistic reconstruction are classed.)
- **The label component:** P3's badge on the `over-media` surface (call 17), words from the word table: "Reconstruction" /
  "Reconstruction · AI-assisted" / "AI-generated" with the EU icon; a tap opens **How we know** (a sheet: sources, certainty, the
  reviewer and the date, the tool). On the wall: a small tag beside the placed model and in the full-screen chrome. In shared photos:
  drawn into the image (D11). In the guide: Azu's line can say it ("This is how historians think it looked").

## 5 · Claude + MCP: the author's assistant

### 5.1 · What it does
| Task | How (the tools exist today) | Writes |
|---|---|---|
| **Find** licensed assets | Sketchfab search with licence filters (also through the Alexandria `sketchfab-com` provider), Poly Haven, Poly Pizza (Blender MCP `search_assets`), Wikimedia Commons, Europeana, the Grande Panorama on Arts & Culture; it reads each licence and fills provenance | Draft assets |
| **Generate** | Blender MCP `generate_3d` (one textured model from text or a picture) and `generate_gaussian_world`; video and image generators (R2; the ElevenLabs creative connector needs re-authorising in this session) | a `MediaJob`, Draft outputs |
| **Optimise** | Blender MCP `execute_blender_code` (decimate, bake, set the origin and the scale, export GLB with LODs; `look` to see it); glTF compression tools | new versions of the asset |
| **Check** | the checklist's automatic lines; bounds and budgets; drafts of alt text, captions (transcription) and the "How we know" note from the card's Sources | checklist results, draft words |
| **Place** | in the Lab, the block's fields as Editor events (Undo works); in Unity, the official Unity MCP server (beta, Unity 6 with the AI Assistant package; a client must be accepted in Project Settings › AI › Unity MCP before it connects) | block fields |
| **Explain** | a summary per wall: what is missing for "Ready for visitors", what costs what | notes |

### 5.2 · What stays a human decision
- **Approval** of any asset into a visitor pack (the data model lets only a human Editor event set Approved).
- **Historical claims:** the certainty levels, the "How we know" text, which hypothesis is shown.
- **Licences and permissions:** accepting a licence, asking an institution (City and Spectacle, Arts & Culture's partners).
- **Spend** above the threshold (D14), and which provider.
- **People:** any likeness of a real person.
- **The label level** (the assistant proposes from the origin; the reviewer confirms).
- **Publishing** a pack or a build; retiring an asset in use; choosing the showcase places.

### 5.3 · Guardrails
The assistant writes Drafts only; every action is logged on the asset; costs are estimated before a job; keys never leave the author's
machine; MCP servers are user-scoped and each connection approved (the Unity MCP's Accept step; the project's note on `--scope user`);
the assistant's panel in the Lab is LAB ONLY until the developer says otherwise. **Where it lands:** after the merge (plan: "MCPs: none
until P5"; Blender only where models must be made or fixed). Research and model making can run alongside any round, outside `src/`.

## 6 · Where each feature lands in the merge

| Phase | What lands (from this report) | Needs |
|---|---|---|
| **P4** | F6 living tiles' framework (Wall Life K1-K6, P4.3; a region's media fill, P4.1); On tap's media buttons by content (P4.2); F8 Azu's disc (P4.3); F12's album (P4.4); Settings' Downloads, Detail level and Sound of the place rows as planned rows (P4.4) | P3 |
| **P5.1** | F2 model + "Put it on the wall"; F3 the rising clip (showcase); F4 panorama; F10's `on_surface` option and Lab mock | P3, P4 |
| **P5.2** | F1 Compare on the card and the wall; F7 depth layers; F8 the portrait; F12's 3D tile face (if small) | P5.1 |
| **P5.3 (PROPOSED)** | the Media Library v0: `D.media` records, the Media tab (Library, Review, Labels and credits, Packs meter), the label component on media frames and wall objects, the still fallback rule and its build check, `media:<id>` references (D16), the "Ready for visitors" line, a test that fails on an unapproved asset | P5.2 |
| **P6** | P6.2 the hero's `video_loop`; P6.4 F12 Collect as the album's face; P6.5 F5 video with captions and transcript, the media blocks as hosts with Library pickers, F9 look-closer pins | P5 (and P5.3) |
| **After the merge** | Jobs and the assistant (§5); Unity Addressables packs and offline; F11 photo with the 3D; F13 sound bed content; F10 in Unity; F3's tile-grid dissolve; F14 time of day; F15 period scenes; F16 portals; F17 shared moments (after the token Worker); F18 splats | the developer's go for Unity |

**Size of P5.3 (guess):** one round, about 8 files: `src/media/library.js` (~200 lines), `src/media/label.js` (~60), `editor/media-tab.js`
(~300), `editor/media-tab.css` (tokens only), `core/state.js` + `STATE_MAP.md` (`D.media`), `build.py` (the approved-only and still
checks), a test file, the docs. It touches the P5 components only to read assets by key.

## 7 · What blocks, and open questions
- **No heritage model exists yet** (MEDIA_MAP §6). The rise needs one documented model of the Ribeira Palace: the City and Spectacle
  project (CHAIA, University of Évora) is the obvious scholarly source; reuse terms are not stated on its site, so it needs a request.
- **The pack budgets** above are guesses until P5.1 measures the stage and a showcase model on a mid-range phone.
- **Android's Reduce Motion setting** needs checking on devices before the native bridge is written.
- **The legal classing** of a fictional mascot's synthetic voice and of artistic reconstructions under Article 50 is the developer's
  call (with advice); the recommended labels are safe either way.

## Sources
Competitive scan
- Google Arts & Culture: https://artsandculture.google.com/ ; AR projects: https://artsandculture.google.com/project/ar ; app listing (Art Projector, Pocket Gallery): https://play.google.com/store/apps/details?id=com.google.android.apps.cultural&hl=en_US ; Heritage on the Edge: https://artsandculture.google.com/project/heritage-on-the-edge ; Grande Panorama de Lisboa: https://artsandculture.google.com/exhibit/grande-panorama-de-lisboa/KgKiceMYFOAfIA
- Smartify: https://smartify.org/ ; App Store notes (Timed Images): https://apps.apple.com/us/app/smartify-arts-and-culture/id1102736524 ; SAAM case study (AI tours, AR game): https://smartify.org/partners/case-studies/ar-game-smithsonian-american-art-museum ; case studies (Cutty Sark soundscape, Science Museum audio description): https://smartify.org/partners/case-studies
- Timelooper: https://www.timelooper.com/ ; MuseumNext, "How Virtual Reality Brings Heritage Sites into View" (Timelooper, Lithodomos, Open Heritage; lessons on evidence): https://www.museumnext.com/article/how-virtual-reality-is-bringing-historical-sites-to-life/
- Rome Reborn: https://en.wikipedia.org/wiki/Rome_Reborn ; https://www.flyoverzone.com/rome-reborn-flight-over-rome/
- CityViewAR: https://dl.acm.org/doi/pdf/10.1145/2379256.2379281 ; https://store.computer.org/csdl/proceedings-article/ismar-amh/2012/06483989/12OmNC4wtuT
- Streetmuseum: https://www.dandad.org/work/d-ad-awards-archive/streetmuseum
- Notre-Dame, the Augmented Exhibition: https://notredameexpo.com/en/ ; https://hnoc.org/exhibitions/notre-dame-de-paris-augmented-exhibition
- Lisboa Story Centre: https://www.lisboastorycentre.pt/en/content/city-memories-what-it ; https://www.visitportugal.com/en/NR/exeres/84ECA261-E106-406F-B53F-36A950782619
- Quake, Lisbon Earthquake Museum: https://lisbonquake.com/en-GB ; accessibility: https://lisbonquake.com/en-GB/plan-your-visit
- City and Spectacle, pre-1755 Lisbon: https://lisbon-pre-1755-earthquake.org/en/about/ ; Rodrigues 2016: https://dspace.uevora.pt/rdpc/bitstream/10174/22182/1/SPRINGER%20HM_PR.pdf.pdf
- 8th Wall wind-down FAQ: https://8thwall.org/docs/migration/faq ; Lightship VPS for Web: https://info.nianticspatial.com/blog/introducing-lightship-vps-for-web
- Snap Landmarkers: https://developers.snap.com/lens-studio/features/location-ar/guide ; Custom Landmarkers: https://techcrunch.com/2022/03/16/snapchats-custom-landmarkers-feature-lets-creators-build-ar-experiences-in-their-communities/
- Apple AR Quick Look: https://developer.apple.com/quick-look-gallery/ ; Google Scene Viewer: https://developers.google.com/ar/develop/scene-viewer
- ARCore Geospatial: https://developers.google.com/ar/develop/geospatial ; Streetscape Geometry: https://developers.googleblog.com/build-transformative-augmented-reality-experiences-with-new-arcore-and-geospatial-features/
- Pokémon Go AR off: https://www.reddit.com/r/TheSilphRoad/comments/1btjbnd/niantic_disabled_regular_ar_its_only_ar_now/ ; https://medium.com/@vssabarinath2005/pok%C3%A9mon-go-an-ar-evolution-or-just-a-battery-drain-18afbdb549a0
- AR battery and heat: https://connect.goodmaps.com/docs/arcore-arkit/ ; smartphone thermal analysis for VR/AR: https://yaoliu-yl.github.io/publications/aivr20.pdf ; arm fatigue: https://www.purdue.edu/newsroom/archive/releases/2017/Q2/study-researches-gorilla-arm-fatigue-in-mid-air-computer-usage.html
- Gaussian splat platforms 2026: https://ar-go.co/blog/gaussian-splatting-platforms/

Standards, law and accessibility
- London Charter: https://londoncharter.org/introduction.html ; Seville Principles: https://www.cipaheritagedocumentation.org/wp-content/uploads/2018/12/L%C3%B3pez-Menchero-Grande-The-principles-of-the-Seville-Charter.pdf
- EU AI Act Article 50: https://artificialintelligenceact.eu/article/50/ ; practical guide: https://artificialintelligenceact.eu/transparency-rules-article-50/ ; Code of Practice: https://digital-strategy.ec.europa.eu/en/policies/code-practice-ai-generated-content ; EU icons: https://digital-strategy.ec.europa.eu/en/policies/eu-icons-labelling-ai-generated-content ; final guidelines (2026-07-20): https://www.paulweiss.com/insights/client-memos/eu-finalises-transparency-rules-for-ai-generated-content
- C2PA Content Credentials: https://spec.c2pa.org/specifications/specifications/2.4/explainer/Explainer.html
- WCAG 2.3.3 Animation from Interactions: https://www.w3.org/WAI/WCAG22/Understanding/animation-from-interactions.html
- Unity Accessibility module (font scale, bold text, captions): https://docs.unity.com/en-us/engine/6000.5/manual/accessibility/module-intro ; mobile accessibility: https://docs.unity3d.com/6000.0/Documentation/Manual/mobile-accessibility.html

Tools and pipeline
- Unity Addressables remote content: https://docs.unity3d.com/Packages/com.unity.addressables@2.0/manual/get-started-remote-content.html ; pre-download: https://docs.unity3d.com/Packages/com.unity.addressables@2.1/manual/remote-content-predownload.html
- Unity MCP (official, beta): https://unity.com/blog/unity-ai-mcp-how-to-get-started ; https://docs.unity3d.com/Packages/com.unity.ai.assistant@2.0/manual/unity-mcp-get-started.html ; community bridge: https://github.com/CoplayDev/unity-mcp
- Sketchfab open access for heritage: https://sketchfab.com/blogs/community/sketchfab-launches-public-domain-dedication-for-3d-cultural-heritage/ ; licence uncertainty on Sketchfab heritage models (about half "Unknown"): https://www.mdpi.com/2227-9709/13/3/36

Project files (read only): `proj_guides/_4.2_Lab_Merge_Plan.md`; `proj_guides/_4.2_TileStories_Lab/lab_src/MEDIA_MAP.md`, `BLOCKS_MAP.md`,
`SCREENS_MAP.md`, `DESIGN_REVIEW.md`, `PROTOTYPE_STRUCTURE.md`; `TileStories/Assets/Framework/Runtime/Blocks/MediaPathRule.cs`,
`Blocks/Media/IMediaSource.cs`, `Core/CardConfigData.cs`, `Blocks/BuiltInBlocks.Media.cs`, `Blocks/BuiltInBlocks.Meta.cs`.
