# Heritage / tourism / real-estate AR: ideas for the Lisbon tile wall

Web research. "Src" = the page says it. "Ours" = our proposal or inference, not sourced. "Not stated" = the source gives nothing.
Honest limit: these pages rarely say how effects are built, and almost nothing about sound or pacing.

## 1. Verdict: 5 ideas worth taking
1. Then/now reveal that builds up piece by piece, one place chosen at a time (Zubr).
2. Colour as the surprise: the blue-and-white tile "wakes up" into painted colour (Chronos colour effect).
3. Items return to where they belong, as Chronos puts the sculptures back; for us, figures, boats, lamps.
4. Tap a building for short, layered facts plus a guide character who can answer (Zubr, Chronos, Portyl).
5. Light that agrees with the real room, and a label saying what is documented vs imagined (ARCore, Innowise).

## 2. Products and ideas

### Zubr Acropolis AR - https://zubr.co/case-study/acropolis-ar/
- Does: 1:1 on-site overlay; tabletop miniature; ruins vs 5th-century rebuild; pinch/zoom; info tab; print + QR for class, up to 12 tablets.
- Premium: visitor picks a monument and it gradually reconstructs piece by piece; real-time sun position; AI chatbot/avatar as framework options.
- Build: engine, modelling pipeline, performance, sound: not stated. Three years with academic partners.
- Mid-range Android, ours: piece-by-piece on a flat wall = pre-cut 2D layers + masks; low cost, art is the main effort.

### Chronos (Cosmote, Greek Culture Ministry) - https://www.euronews.com/2023/10/12/a-new-augmented-reality-app-shows-the-acropolis-as-ancient-greeks-knew-it
- Does: phone overlay of the Parthenon as about 2,500 years ago; four monuments; works away from the site too.
- Premium: painted colour (a tourist: seeing it in colour made it more interesting); sculptures back in place; Athena over a shallow pool.
- Guide: AI assistant answering 10,000+ questions per AP coverage, https://www.washingtontimes.com/news/2023/oct/8/app-shows-how-ancient-greek-sites-looked-thousands/ (search summary; Euronews lists it as planned).
- Build: not stated. Cost to user: not stated.

### Portyl - https://thevrcollective.com/historical-landmarks-ar-app/ , https://venturebeat.com/business/portyl-travel-app-brings-ancient-ruins-to-live-with-immersive-ar
- Does: restored Roman sites on the real place; marching soldiers, senators, citizens; AI historian "Saige".
- Premium: inhabited scenes rather than empty buildings; voice in 60+ languages, meant for headphones; short "Espresso" tours.
- Build: Unity, Niantic Spatial VPS/WPS. Transitions: not stated. "Hollywood/AAA" is their marketing claim.
- Cost, ours: many 3D characters are heavy; on tiles use small flipbook/skeletal 2D figures.

### Sheffield castle AR (research) - https://eprints.whiterose.ac.uk/134224/1/EuroVR_Castlegate__Camera_Ready_.pdf
- Depth masking for occlusion and sun position for lighting (from a search summary; the PDF text could not be read).
- Ours: a flat wall needs occlusion only for hands and people in front; optional, test on the real device.

### Kivicube tourism - https://www.kivicube.com/post/augmented-reality-tourism/
- Does: target image triggers video/3D (Berlin Wall footage, restored exhibits, animated postcards and magnets); WebAR by QR.
- Premium: a flat printed thing comes alive. Build: upload target + video/3D, set animations. Performance: not stated.
- Ours: closest to our case (flat art as target). Looping video layers are cheap to run but cannot react to taps.

### AR Locations - https://ar-locations.com/en/reviving-the-echoes-of-the-past-augmented-reality-in-historical-site-restoration/
- Life-size animated scenes started by QR; tap for info, zoom artefacts, photo/video capture and sharing; lost neighbourhoods as a use case. Build: not stated.

### Real estate
- Unbuilt buildings placed on site or tabletop (inCitu); virtual staging; marker brochure triggers a 3D building; often Unity: https://innowise.com/blog/augmented-reality-in-real-estate/
- Same page on premium: light models, sane textures and draw calls, stable tracking, correct scale, test in varied light, label what is staged.
- Hidden systems (pipes, wiring) seen behind walls = x-ray idea; location info overlays: https://www.aurumproptech.in/pulse/blog/how-augmented-reality-is-transforming-real-estate-marketing-and-customer-engagement
- Property facts on pointing at a building; pre-construction preview: https://bigohtech.com/blog/ar-vr-in-real-estate
- No source above shows a floor-by-floor construction animation.

### Other pages (thin)
- AR label beside an exhibit: tap a part of a model to learn its use; "a QR code opening a web page does not, by itself, make the experience AR": https://www.lotostudios.com/en/augmented-reality-ar-applications/augmented-reality-tourism-culture/
- Reconstructed temples, interactive timelines over sites, characters as narrators: https://fourthedesign.gr/en/augmented-reality-in-greece/

### Pre-1755 Lisbon prior work (content reference)
- "City and Spectacle": virtual Lisbon with Royal Opera House, processions, bullfights: https://ciencia.ucp.pt/en/publications/city-and-spectacle-a-vision-of-pre-earthquake-lisbon/
- Proposal for earthquake modelling + AR with period engravings (search summary): https://editura.uauim.ro/pub/eim-545-131.pdf
- Ours: check these with a historian for buildings and daily-life events.

### Tech options
- Dissolve (noise or directional, glowing edge) in URP Shader Graph: https://github.com/daniel-ilett/dissolve-urp ; asset example https://assetstore.unity.com/packages/vfx/shaders/materialize-and-dissolve-shader-urp-254451
- Gaussian splats: https://github.com/aras-p/UnityGaussianSplatting - mobile "may or might not work", untested; no OpenGL ES; some Android devices fail; 6.1M splats = 6.3 ms on an RTX 3080 Ti; no significant development planned. Ours: do not use; we have no physical 3D site and the source is a 2D panel.
- Lighting estimation (main light, ambient, HDR cubemap) makes virtual objects belong: https://developers.google.com/ar/develop/lighting-estimation

## 3. Reveal and transition patterns
"How" column is ours.
| Pattern | What | How (ours) | Source |
|---|---|---|---|
| Piece-by-piece rebuild | chosen monument assembles | layer masks on a timeline | https://zubr.co/case-study/acropolis-ar/ |
| Then/now compare | ruin vs rebuild | finger wipe between two textures | compare: Zubr; the wipe is ours |
| Directional / noise dissolve | build upward with glowing edge | URP shader, one 0-1 value | https://github.com/daniel-ilett/dissolve-urp |
| Colour wake-up | painted colour over monochrome | radial mask from the tap | effect: Euronews Chronos; mask ours |
| Return of the missing | objects go back to their places | fly/fade-in with soft landing | Euronews Chronos |
| Living population | people move in the scene | 2D flipbooks on paths | https://thevrcollective.com/historical-landmarks-ar-app/ |
| X-ray cutaway | see inside a building | circular mask showing interior layer | idea: AurumPropTech hidden systems |
| Info hotspot | tap a part to learn its use | pin + card | https://www.lotostudios.com/en/augmented-reality-ar-applications/augmented-reality-tourism-culture/ |
| Guide narration | character answers, short tours | existing guide domain | VentureBeat Portyl |
| Sun / time of day | light follows real sun | tint + lamp glow parameter | Zubr (sun position) |

Ours, for effects no source covers: wind/trees/curtains = vertex or UV distortion masked per layer; lamps = emissive sprite + bloom-like glow sprite (avoid full post bloom until measured); earthquake = layered shake, cracks mask, dust particles, low rumble, haptic, with a calm opt-out. Test all on the real mid-range device.

## 4. What looks cheap or fails
| Anti-pattern | Source |
|---|---|
| Virtual light that ignores the real room | https://developers.google.com/ar/develop/lighting-estimation |
| Unstable tracking, wrong scale, dropped frames; untested in glare, low light, reflective surfaces (glazed tile is reflective: ours) | https://innowise.com/blog/augmented-reality-in-real-estate/ |
| Heavy app and confusing flow get skipped | Innowise (same) |
| Renovation preview drifting into fantasy, unlabelled | Innowise (same) |
| Abrupt jumps when tracking is lost; no instant feedback; unexplained gestures; several highlights at once | https://developers.google.com/ar/design/content/content-placement |
| Calling a QR-opened web page "AR" | Lotostudios |

## 5. Not obtained
- wric.com (403), lisbonquake.com/en (404), an AOL copy of the AP story (404), dspace.uevora.pt paper (TLS error). Not retried.
- No sourced data on sound design, frame rates or effect budgets on mid-range Android; no usable source for Pompeii/Colosseum technique.
