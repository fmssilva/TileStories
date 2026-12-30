# Wall life · swarm lane (a) REFERENCES · the «wow» bar by feature (30 Dec)

Lane (a) of the wall-life swarm (`__AI_Architect.md` §6b). For the builders: **copy what is in «what makes it wow»**, scaled to the phone cost. It adds to what is already there and doesn't repeat it: the developer's 10 refs (`../../refs_dev_30dez/`, called **dev01–dev10** below), his 20 refs of 29 Dec (`../../../references/`), and the 3 research notes (`../../../research/`: Zubr, Chronos, Portyl, Disney live colouring, Kivicube/Artivive, parallax, the anti-patterns). Read those first. Nothing here is a decision. It is the bar.

**Images.** The files in this folder are public domain or CC (licence, author and page are in **Image credits** at the end and in `credits.json`). CC BY / BY-SA files need the credit line wherever they are shown. Games, films and apps are **links only** (copyrighted): open them for the look. «Ours» = our reading, not the source's claim.

**Phone cost** on our stack: Android GLES3, URP without HDR (no screen bloom), no VFX Graph, budget about 6 ms GPU for all of wall life (`_wall-life.md` §Factos, D6).
- **cheap**: 1 material or a few additive quads on a small area. Shader time only.
- **medium**: layered quads + ≤ 40 particles, or 1 flipbook, or a flow map over a large area.
- **heavy**: a large video with alpha, many animated figures, 3D falling pieces (VAT), anything full-screen.

---

## 0. What makes all the best refs wow (one paragraph per rule)
1. **One light story per shot.** AAA medieval frames (dev01, dev02, Kingdom Come 2, Ghost of Tsushima) always have one warm source against a cold ambient. On the wall that is lamp amber `#FFB347` (decided 30 Dec) against the blue of the tile. Never several colours of glow.
2. **Things move in layers at different speeds.** Ghost of Tsushima: «everything needed to move», but the near leaves are fast and the far clouds slow. A wall where only one layer moves looks like a GIF.
3. **The effect belongs to the medium.** Arcane and Spider-Verse draw their fire and smoke **by hand at 12 fps**, *on twos*, in the film's own style. For us the medium is blue tin-glaze painted with a brush and the 1755 copper engraving. Fire and smoke painted in cobalt strokes beat realistic fire stuck onto a tile.
4. **Build-up, peak, settle.** Okami's cursed-zone restoration, the Snap Lamassu assembly, the Quake museum's timed scenes: every wow has an anticipation beat, one peak, then a calm «after» frame that holds. Nothing switches on or off.
5. **Truth is labelled, and the truth is the drama.** The 1755 engravings exaggerate; the science gives the real timing: the shaking 3.5–6 min, the wave about 40 min later (Wikipedia; Santos et al. 2019 model about 60 min), then fire from the All Saints' candles. A sequence that follows the real clock and cites the engraving earns trust (Louvre/Snap «proposes» colours and says so).

---

## 1. Light (lamps, windows, halos, light shafts, the late-afternoon glow)
| Ref | What makes it wow | Phone |
|---|---|---|
| **dev01** (FPS frame, `refs_dev_30dez/ref01.webp`) | volumetric shafts with dust motes inside them; the shaft is brighter at its edge than in its middle | shafts as additive cards with a scrolling noise mask = **cheap**; real volumetrics = no |
| **Joseph Wright of Derby, *The Orrery*** (`a04_wright_orrery_candle.jpg`, PD) | one hidden candle lights every face; warm rim on the edges, deep shadow everywhere else. *This* is the «light story» for R4/R10 | rim + pool of light = **cheap** |
| **Kingdom Come: Deliverance II**: candle-lit interiors and village dusk. Tech analysis https://gamingbolt.com/kingdom-come-deliverance-2-tech-analysis-ps5-vs-pc-comparison-graphics-overview-and-more | warm pools of light on cold stone; the windows glow from inside before the sky is dark | lit windows = emissive mask + halo quad = **cheap** |
| **Ghost of Yōtei**, «a living painting»: art director in GamesRadar https://www.gamesradar.com/games/open-world/ghost-of-yoteis-art-director-wanted-the-rpg-to-look-like-a-living-painting-but-the-detail-required-stresses-even-me-out-when-the-wind-blows-the-trees-know-how-strong-the-wind-is | painterly light that still reads as light: golden hour is a colour grade plus a few hot highlights, not physics | wall-copy tint + highlights = **cheap** |
| **Fake volumetric shafts in URP**: shapes + Shader Graph, no post (https://saifjouda.github.io/SaifJouda/volumetric) | shows the cheap route: geometry cards, depth fade, no screen pass | **cheap** (screen-space god rays = **heavy**, and URP-Performant has no HDR) |

Build lesson (ours): halos are drawn quads (already decided), never bloom; light shafts only in one hero moment (dusk over the Paço, the sun through the smoke after the quake).

## 2. Fire
| Ref | What makes it wow | Phone |
|---|---|---|
| **dev04** (illustrated 1755, `refs_dev_30dez/ref04.png`) | fire as **shapes** (flame tongues with a hot core and a soft edge) under a heavy grey plume; the plume is the larger mass | flipbook of painted fire, 16 frames = **medium** |
| **Arcane** (Fortiche): fire and smoke are **hand-drawn 2D at 12 fps**, composited over 3D. https://redsharknews.com/why-netflixs-arcane-looks-so-good-how-fortiche-ramped-up-the-animation-pipeline · https://vfxvoice.com/riot-games-and-fortiche-get-revolutionary-with-arcane-season-2/ | stepped timing + painted edges make the fire belong to the art, not to a physics engine | 4×4 flipbook on a few quads = **cheap/medium** |
| **Manuel Maria de Macedo, *Fire of the Hospital Real de Todos os Santos, 1755*** (`q05_fire_hospital_macedo.jpg`, PD, c.1877) | night fire on the real Lisbon building of the panel's era: orange underlight on the smoke, silhouettes in front | our sim's fire beat, on the real place = reference for the «then» |
| **Joseph Wright of Derby, *Vesuvius in Eruption*** (`a03_wright_vesuvius.jpg`, PD) | the fire lights the smoke from below and the water reflects it; the sky goes dark around it | underlit smoke = tint on the flipbook + reflection strip on the river = **cheap** |
| **Stylized flipbooks** (VFX Apprentice: «what are flipbooks», 4×4 cap) https://www.vfxapprentice.com/blog/what-are-flipbooks-in-games · procedural shader fire https://80.lv/articles/check-out-this-fully-procedural-stylized-fire-vfx-made-with-shaders | the two cheap routes: painted sheet (made outside) or a noise shader with 2–3 colour bands (ours) | **cheap** |

Build lesson (ours): fire in **cobalt-and-amber brush strokes** on the tile, stepped at 12 fps, never a photo-real particle fire.

## 3. Smoke, dust, atmosphere
| Ref | What makes it wow | Phone |
|---|---|---|
| **Ghost of Tsushima** wind + leaves («vorticles», 60,000 leaves, «everything needed to move»): https://blog.playstation.com/2021/01/12/how-stunning-visual-effects-bring-ghost-of-tsushima-to-life/ · GDC «Blowing from the West» https://gdcvault.com/play/1027350/Blowing-from-the-West-Simulating | the smoke, leaves, grass and banners all lean the **same way**: one wind is felt everywhere | one global wind token read by sway + particles = **cheap** (the 60k leaves = no; 20–40 = yes) |
| **dev03** (grand strategy, `ref03.webp`) | many thin smoke columns over a city read as «alive» even when still | 3–6 smoke flipbook columns on chimneys = **medium** |
| **«Destruction de Lisbonne» engraving** (`q01_engraving_ships_fire_wave.jpg`, PD) | the engraver draws smoke as **rolling curls with hatching**: our style target for smoke over a 1700 view | hatched-curl flipbook = **medium** |
| **«Lisbone Abysmée»** (`q02_lisbone_abysmee.jpg`, PD, BnF) | smoke that sweeps diagonally across the whole city = a single direction sells the wind of the fire | **medium** |
| **Quake museum dust/light** (Jora Vision; projection mapping, show lighting): https://blooloop.com/museum/news/jora-vision-quake-lisbon-2/ | dust in a light beam after the shaking, as the beat that says «it's over» | dust particles in the light shaft = **cheap** |

## 4. Water, river, tsunami
| Ref | What makes it wow | Phone |
|---|---|---|
| **Hokusai, *The Great Wave*** (`a01_hokusai_great_wave.jpg`, PD) | a wave made of **graphic claws of foam** in two blues: the same palette as azulejo. It is the tsunami language that fits a tile panel | the wave as a painted layer pushed along a mask = **medium** |
| **«Destruction de Lisbonne»** (`q01`, PD) | the Tagus full of tossed ships at angles; the water is a field of small curls | ships rocking (sway) + flow map = **cheap/medium** |
| **Sea of Thieves** water (SIGGRAPH 2018 «The Technical Art of Sea of Thieves»): https://history.siggraph.org/wp-content/uploads/2022/09/2018-Talks-Ang_The-Technical-Art-of-Sea-of-Thieves.pdf | stylized foam that gathers and disperses, a colour ramp from shallow to deep | foam mask + ramp, no vertex waves = **cheap** |
| **Flow maps aligned to the flow** (Catlike Coding «Directional flow»): https://catlikecoding.com/unity/tutorials/flow/directional-flow/ | the pattern itself turns with the current; a distorted isotropic noise looks wrong in a still frame | **cheap** (R5) |
| **NOAA tsunami animation, Lisbon 1755** https://sos.noaa.gov/catalog/datasets/tsunami-historical-series-lisbon-1755/ · **Tsunami-HySEA (Málaga)** https://edanya.uma.es/hysea/simulations/tsunami-hysea/video/simulation-of-the-tsunami-generated-by-the-1755-lisbon-earthquake-general-view | the science view: rings leaving the fault, reaching Lisbon, Cádiz, Morocco; travel-time map `q14_tsunami_travel_times.jpg` (PD) | as an **inset map** in the moment («the wave is coming»): pre-rendered clip or 1 shader = **cheap** |
| **Santos et al. 2019**, «The historical reconstruction of the 1755 earthquake and tsunami in downtown Lisbon» (JMSE 7(7):208): https://www.mdpi.com/2077-1312/7/7/208 | the true script: the wave reaches the Terreiro do Paço tens of minutes after the shaking (the paper's model: about 60 min) and goes up to about 200 m inland; then the fire | data for the timeline, not an image |

Build lesson (ours): the tsunami on the wall = the **water layer rising over the Ribeira** (mask by height) with Hokusai-style foam claws in two blues, ships tilting. Never a realistic 3D wave.

## 5. Quake, cracks, collapse
| Ref | What makes it wow | Phone |
|---|---|---|
| **dev05 / dev06** (poster + «Lisbon 1755» cinematic) | towers leaning *before* they fall; the fall is short and the dust cloud long | lean (vertex) + cut-out drop + dust = **medium** |
| **Copper engravings 1755–57**: «Lisbone réduit en cendre» `q03`, «Vorstellung der fürchterlichen Erd-Erschütterung» `q04`, «Lisabon oder Ruinen» `q16`, «Tremblement de terre» `q15` (all PD, BnF / Commons) | the contemporary visual grammar: buildings broken open, people tiny, fire and water in one frame. These are the art we can quote **inside** the sim (rule 5) | stills; a crossfade = **cheap** |
| **Jacques-Philippe Le Bas, ruins 1757**: Sé `q09`, Patriarcal `q10`, Ópera do Tejo `q11`, S. Paulo `a07` (PD) | the «after» frame: walls standing with empty windows, sky showing through. The calm still the sequence ends on | the place's still = **cheap**; good for Reduced (3 stills) |
| **João Glama Ströberle, *O Terramoto de 1755*** (MNAA) `q08`, detail `a08` (PD) | the human scale: rescue, prayer, the painter helping a woman. The only painted colour view by a Lisbon painter of the time | quoted still with credit = **cheap** |
| **Assassin's Creed Rogue**, «Kyrie Eleison» (the 1755 Lisbon quake as a playable collapse; Shay runs through falling buildings to the ship): https://assassinscreedwiki.accesstheanimus.com/wiki/1755_Lisbon_earthquake | the AAA staging of *our* event: the ground opening in the street, facades slumping into the river, a run to the water | as a reference only; level 2 (falling tiles in 3D) = **heavy** (VAT, tested first) |
| **Quake – Lisbon Earthquake Centre** (Belém, 2022; Jora Vision): moving church pews, projection mapping, timed scenes https://blooloop.com/museum/news/jora-vision-quake-lisbon-2/ · **Lisboa Story Centre** 1755 room (All Saints' Mass, candles, the shaking): photos `q12`, `q13` (photos CC; the film shown is copyrighted: reference only) | the story starts **inside** the Mass of All Saints with candles lit, so the fire that follows has a cause; the shaking comes with sound and the floor | the candles beat = R4 lights then the quake = **cheap** story device |

Destruction tech, for level 2: prefractured pieces + «projecting impacts onto precomputed fracture modes» (arXiv 2111.05249, https://arxiv.org/pdf/2111.05249) = cheap at runtime because everything is baked. GMTK «How games do destruction» https://gmtk.substack.com/p/how-games-do-destruction. Real fracture at runtime = **heavy**, out.

## 6. Crowds and figures
| Ref | What makes it wow | Phone |
|---|---|---|
| **Pieter Bruegel the Elder, *Netherlandish Proverbs*** (`a06_bruegel_proverbs_crowd.jpg`, PD) | hundreds of tiny figures, each doing **one readable thing**; a painted crowd needs gestures, not walking | 2–4 frame loops per figure on a path = **cheap** each; ≤ 20 at once = **medium** |
| **Assassin's Creed Unity** crowds: 10,000 on screen with 40 real AIs and 120 hi-res models, the rest recycled (GDC 2015 «Massive Crowd… AI Recycling») https://www.gdcvault.com/play/1022141/Massive-Crowd-on-Assassin-s | the trick: **few smart, many dumb**. Our version: 3 hero figures with clips + many 2-frame «extras» | **medium** |
| **A Plague Tale: Requiem**: 300,000 rats moving as a **wave**, not a swirl (https://www.gamesradar.com/a-plague-tale-requiem-utilizes-new-gen-tech-for-hundreds-of-thousands-of-rats/) | a crowd reads as one fluid mass with a front edge: the crowd fleeing to the river in 1755 | a scrolling crowd texture on a mask = **cheap**; individual agents = **heavy** |
| **Pentiment** (Obsidian): a whole game drawn like a Northern Renaissance woodcut/manuscript; figures move inside the period art https://www.gamedeveloper.com/art/deep-dive-the-art-of-pentiment | proof that figures **in the period style** (not 3D people) feel premium; academics checked the art | flat figures with few frames = **cheap** |
| **Manor Lords** (villagers working, carrying, at the market) and **dev03** | daily-life micro-loops (carrying water, rowing, a cart) make a city feel lived in before anything dramatic happens | **cheap** each |

Build lesson (ours): «A day in 1700» = boats rowing, a cart on the quay, washerwomen, all **cut from the panel itself** (the painter already drew them), 2–4 frames each, cobalt only.

## 7. Colour back (the tile wakes up)
| Ref | What makes it wow | Phone |
|---|---|---|
| **Okami**: a cursed zone is restored by a brush stroke, and colour, flowers and green burst outward from it (PC Gamer: «Why I love restoring nature in Okami» https://www.pcgamer.com/why-i-love-restoring-nature-in-okami) | the colour **spreads from a gesture**, with a flower/petal burst at the front edge; the most-loved moment of the game | radial noise mask + petal particles at the edge = **cheap/medium** (R1) |
| **Snap × Louvre Abu Dhabi, «Living Legacies»**: the Lamassu fragments assemble, then the **proposed original colours** are shown and labelled as a proposal https://newsroom.snap.com/living-legacies-louvre-abu-dhabi | colour as an honest hypothesis: assembly first, colour second, label always | **medium** |
| **«The Incredible Unknowns of the Louvre»** (Snap, Feb 2026): lost forms, materials and colours of 6 works, by QR on the label https://www.louvre.fr/en/explore/life-at-the-museum/the-incredible-unknowns-of-the-louvre-augmented-reality-gives-new-life-to-masterpieces | museum-grade: curators sign the reconstruction | — (the bar for D7 labels) |
| **Puss in Boots: The Last Wish** / **Spider-Verse**: painterly look on 3D, on twos, hand-inked lines (SIGGRAPH «Non-photorealistic compositing of the Spider-Verse» https://history.siggraph.org/learning/non-photorealistic-compositing-of-the-spider-verse-by-davignon-and-st-clair/) | the «colour» layer keeps visible brush texture; flat digital colour is the anti-pattern | painted colour plate made outside = **cheap** at runtime |
| Already covered: Chronos (Parthenon in colour), Disney live colouring → `research/heritage_realestate.md`, `research/murals_playful.md` | | |

## 8. Lift-out 3D (a piece leaves the wall)
| Ref | What makes it wow | Phone |
|---|---|---|
| **Museu de Lisboa model of Lisbon before 1755** (`a09_model_lisbon_pre1755.jpg`, CC BY 4.0 Kent Wang) | the same city as our panel in physical relief, lit from above with soft shadows: what «the wall becomes a model» should feel like | 2.5D relief of 1 building = **cheap**; the whole city in 3D = **heavy** |
| **Lisbon pre-1755 «City and Spectacle»** 3D reconstruction (Terreiro do Paço, Ópera do Tejo): https://lisbon-pre-1755-earthquake.org/category/projects/ · film https://vimeo.com/89791575 | scholarly 3D of the very buildings on our panel: the source for any 3D lift-out of the Paço | import a simplified model = **medium** (talk to them about licence) |
| **Snap Lamassu assembly** (above) | pieces fly in and **lock** with a small settle: the reverse of our R7 «comes out» | **medium** |
| Already covered: pop-up books, characters stepping out of paper, contact shadow → `references/`, `research/murals_playful.md` §2.1–2.2 | | |

## 9. Then & now
| Ref | What makes it wow | Phone |
|---|---|---|
| **«Lisbon before and after the 1755 earthquake»** (`q07_before_after_1755.jpg`, PD): the same river view stacked, intact over burning | the strongest possible then&now: **same viewpoint, same frame** | wipe/slider between two plates = **cheap** |
| **Grande Panorama crops** (CC BY-SA 4.0, Commons «Grande Vista de Lisboa (c. 1700)»): Torre de Belém `p01`, Ribeira das Naus `p02`, Castelo `p04`, Carmo `p05`; Terreiro do Paço `p03`; the panel in the museum `p06`, `p07` | the «then» side **at the panel's own framing**: 70+ named crops already exist on Commons, one per landmark | — (source plates for R2 «real image») |
| **Lisbon now** (dev07–dev09; `n01_aerial_belem.jpg` CC, `n04_aerial_praca_comercio_baixa.jpg` CC BY 2.0, `n02_aerial_lisbon.jpg`; 1919 view `n03_lisbon_1919_view.jpg` PD) | the «now» from the river, the same side the 1700 painter stood on. **Match the angle** or the overlay fails | **cheap** |
| **Museum of London «Streetmuseum»** (2010–14): the archive photo fades over the live camera at the same spot, plus «hybrid» half-old/half-new images https://petapixel.com/2010/05/24/museum-of-london-releases-augmented-reality-app-for-historical-photos · https://londonist.com/2014/02/museum-of-london-revamps-app-with-stunning-oldnew-images | the **ghost** overlay: old photo at 50 % over the present, aligned. Simple and still the most shared then&now format | **cheap** |
| **Google Street View «See more dates»** timeline (back to 2007) https://developers.google.com/maps/documentation/earth/historical-street-view | a time slider on the same spot; the visitor scrubs | (360 «now» side; licence: Google terms, link-out only) |

Build lesson (ours): every then&now pairs **one place** with 3 states in this order: c.1700 tile → 1755 engraving (ruin) → today's photo from the river.

## 10. 360 entry (zoom into a place and «enter»)
| Ref | What makes it wow | Phone |
|---|---|---|
| **Portal AR** (Scotland, Smithsonian): place a doorway, **walk through** into a 360° view of Edinburgh Castle etc. https://www.smithsonianmag.com/smart-news/step-scotlands-natural-historic-wonders-immersive-ar-app-180969270/ | the doorway frame shows the other world *inside it* before you enter (window → room) | inverted sphere + stencil mask = **cheap/medium** |
| **AR Portal – 360 photo to AR** (Street View panoramas as portals): https://apps.apple.com/us/app/ar-portal/id1585482493 | any 360 (incl. Street View) becomes a portal: shows the «now» route is easy | **cheap** |
| **TimePortals** (Berlin AEG site: 8 themed portals with historical photos, 3D and audio): https://apps.apple.com/lb/app/timeportals/id6737768374 | heritage portals **per station**, each with a then and a now: the closest product to «360 entry points on the wall» | — |
| **Notre-Dame «Augmented Exhibition»** (Histovery HistoPad): 850 years, choose an era and look around https://www.npr.org/2024/12/04/nx-s1-5194487/augmented-reality-exhibition-highlights-notre-dame-cathedrals-850-history | an **era picker inside the 360**: same viewpoint, different centuries | **medium** (one 360 per era) |
| **Google Arts & Culture: the Grande Panorama** split into sections with zoom (Belém, Alcântara, Chiado…) https://artsandculture.google.com/exhibit/grande-panorama-de-lisboa/KgKiceMYFOAfIA | gigapixel zoom into the real panel: «zoom in until you are inside the tile» is the entry gesture | — |

Build lesson (ours): the 360 entry = a lit place on the wall → its frame opens like a window showing the 360 inside → tap «Enter» → era chip (1700 · 1755 · today). The «1700» side has no photo: a painted 360 (made outside) or the panel crop in a cylinder.

## 11. Celebration and Compose (the share moment)
| Ref | What makes it wow | Phone |
|---|---|---|
| **Pokémon GO Snapshot**: per-creature **contact shadows**, placement by throwing, and a **surprise photobomb** saved as a second version https://pokemongo.com/en/post/gosnapshot-devinsights | delight inside the photo itself (Azu sneaking into the postcard = our photobomb) | **cheap** |
| **Snap mural Landmarker lenses**: Verizon Venice Beach, P-22 the mountain lion steps out of the mural; Bollywood Art Project murals animated with sound https://www.mediainfoline.com/art-n-culture/bollywood-art-project-now-comes-to-life-on-snapchat | the share moment is **the mural moving behind you** in the clip, not a sticker | 10 s clip of R7 = **medium** |
| **Snap × Disney Cinderella Castle mural** (AR mural at Disney World, 2022) https://techcrunch.com/2022/04/22/snap-and-disney-team-up-to-create-an-ar-cinderella-castle-mural-at-disney-world | sparkle and fireworks that stay inside the art's palette; a short, loopable peak | ≤ 40 particles (R11 budget) = **cheap** |
| **Lumina «Tiles of Portugal»** (interactive azulejo installation, Web Summit 2017) https://mail.lumina.pt/index.php/en/work/video-mapping · OCUBO Lisbon mapping | a Lisbon studio has already animated azulejo patterns at scale: tiles flip and recolour **one by one**, in a grid | tile-flip burst on the postcard frame = **cheap** |

---

## A. 1755 sequence, as the refs tell it (for the moment builders)
In the real order (Wikipedia https://en.wikipedia.org/wiki/1755_Lisbon_earthquake; Santos et al. 2019; Lisboa Story Centre; Quake). For each beat, the ref to copy:
1. **09:40, All Saints' Day, Mass**: candles lit in every church (`q12`, `q13`: Story Centre film). → R4 lights in the churches of the panel (Carmo `p05`, Sé).
2. **The shaking, 3.5–6 min (contemporary reports)**: towers lean, then fall; dust (dev05/06, AC Rogue). → R9 level 1: shake of the wall copy, cracks along the joints, dust in a shaft of light.
3. **People run to the open docks** (Terreiro do Paço) (Glama `q08`, Bruegel-style crowd). → a crowd texture moving to the water.
4. **The sea draws back, then the wave**, about 40 min after the quake (Wikipedia; Santos et al. model about 60 min) (`q01`, Hokusai `a01`, NOAA/HySEA inset `q14`). → the water layer rises over the Ribeira, ships tilt.
5. **Fire: All Saints' candles knocked over, a firestorm for hours (some sources say days)** (`q05` Macedo, Wright `a03`, dev04). → painted 12 fps fire + underlit smoke columns.
6. **The ruins** (Le Bas `q09`–`q11`, `a07`) → 7. **Today** (`n04`, dev07–09): then & now closes the moment.
Calm/Reduced: beats 1, 6, 7 as three stills (already decided: 3 frames).

## B. What I could not get
- Game and film stills (KCD2, Ghost of Tsushima/Yōtei, Arcane, AC Rogue/Unity, Plague Tale, Pentiment, Sea of Thieves, Spider-Verse, Puss in Boots, the Snap lenses, Quake): copyrighted. **Links only**; open them for the look.
- Turner, *Burning of the Houses of Parliament* and Bruegel, *Carnival and Lent*: Commons file names not found (Commons search was down, «too busy»). The Wright and Bruegel files above stand in for them.
- Quake: the museum doesn't publish room-by-room technique (tsunami and fire rooms not described). The Commons category «Quake – Centro do Terramoto de Lisboa» exists but wasn't read.
- Gris (colour returns chapter by chapter): no source came back from the search. Okami stands in for it.
- Azulejo projection-mapping videos: only the Lumina listing; no video found.

## Image credits (files in this folder)
Generated from `credits.json` (Wikimedia Commons metadata). PD = public domain. CC BY / BY-SA: show the author + licence where the image appears.

| File | Work | Author | Date | Licence | Source |
|---|---|---|---|---|---|
| `a01_hokusai_great_wave.jpg` | Tsunami by hokusai 19th century.jpg | Katsushika Hokusai | c. 1831 | Public domain | https://commons.wikimedia.org/wiki/File:Tsunami_by_hokusai_19th_century.jpg |
| `a03_wright_vesuvius.jpg` | Joseph Wright of Derby - Vesuvius in Eruption, with a View over the Islands in the Bay ... | Joseph Wright of Derby | c. 1776 | Public domain | https://commons.wikimedia.org/wiki/File:Joseph_Wright_of_Derby_-_Vesuvius_in_Eruption,_with_a_View_over_the_Islands_in_the_Bay_of_Naples_-_Google_Art_Project.jpg |
| `a04_wright_orrery_candle.jpg` | Wright of Derby, The Orrery.jpg | Joseph Wright of Derby | c. 1766 | Public domain | https://commons.wikimedia.org/wiki/File:Wright_of_Derby,_The_Orrery.jpg |
| `a06_bruegel_proverbs_crowd.jpg` | Pieter Brueghel the Elder - The Dutch Proverbs - Google Art Project.jpg | Pieter Bruegel the Elder | 1559 | Public domain | https://commons.wikimedia.org/wiki/File:Pieter_Brueghel_the_Elder_-_The_Dutch_Proverbs_-_Google_Art_Project.jpg |
| `a07_lebas_ruinas_sao_paulo.jpg` | Ruinas da Igreja de S. Paulo após o Terramoto de 1755 - Jacques Philippe Le Bas, 1757.png | Jacques Philippe Le bas | 1757 | Public domain | https://commons.wikimedia.org/wiki/File:Ruinas_da_Igreja_de_S._Paulo_ap%C3%B3s_o_Terramoto_de_1755_-_Jacques_Philippe_Le_Bas,_1757.png |
| `a08_glama_detail_rescue.jpg` | O Terramoto de 1755 (1756-92) - pormenor do pintor acudindo uma senhora.png | João Glama Ströberle | 1756–92 | Public domain | https://commons.wikimedia.org/wiki/File:O_Terramoto_de_1755_(1756-92)_-_pormenor_do_pintor_acudindo_uma_senhora.png |
| `a09_model_lisbon_pre1755.jpg` | Model of Lisbon before the 1755 Earthquake 80.jpg | Kent Wang | 2026-07-14 1 | CC BY 4.0 | https://commons.wikimedia.org/wiki/File:Model_of_Lisbon_before_the_1755_Earthquake_80.jpg |
| `n01_aerial_belem.jpg` | Aerial view of Belém, Lisboa (48212310956).jpg | pedrik | 2019-06-29 0 | CC BY 2.0 | https://commons.wikimedia.org/wiki/File:Aerial_view_of_Bel%C3%A9m,_Lisboa_(48212310956).jpg |
| `n02_aerial_lisbon.jpg` | Aerial photograph of Lisbon.jpg | Neitram | 2016-09-26 | CC BY-SA 4.0 | https://commons.wikimedia.org/wiki/File:Aerial_photograph_of_Lisbon.jpg |
| `n03_lisbon_1919_view.jpg` | Vista de Lisboa - foto de Serra Ribeiro (Ilustração Portuguesa 22 Set 1919).jpg | Serra Ribeiro | 1919-09-22 | Public domain | https://commons.wikimedia.org/wiki/File:Vista_de_Lisboa_-_foto_de_Serra_Ribeiro_(Ilustra%C3%A7%C3%A3o_Portuguesa_22_Set_1919).jpg |
| `n04_aerial_praca_comercio_baixa.jpg` | Aerial view of Praça do Comércio and Baixa Pombalina (cropped and retouched).jpg | Deensel | 2017-08-28 | CC BY 2.0 | https://commons.wikimedia.org/wiki/File:Aerial_view_of_Pra%C3%A7a_do_Com%C3%A9rcio_and_Baixa_Pombalina_(cropped_and_retouched).jpg |
| `p01_panorama_torre_belem.jpg` | Torre de Belém (Grande Panorama de Lisboa, MNAz).png | RickMorais | 2017-05-20 | CC BY-SA 4.0 | https://commons.wikimedia.org/wiki/File:Torre_de_Bel%C3%A9m_(Grande_Panorama_de_Lisboa,_MNAz).png |
| `p02_panorama_ribeira_naus.jpg` | Ribeira das Naus (Grande Panorama de Lisboa, MNAz).png | RickMorais | 2017-05-20 | CC BY-SA 4.0 | https://commons.wikimedia.org/wiki/File:Ribeira_das_Naus_(Grande_Panorama_de_Lisboa,_MNAz).png |
| `p03_panorama_terreiro_paco.jpg` | Terreiro do Paço Lisboa.jpg | Yelkrokoyade | 2010-07-14 | CC BY-SA 3.0 | https://commons.wikimedia.org/wiki/File:Terreiro_do_Pa%C3%A7o_Lisboa.jpg |
| `p04_panorama_castelo.jpg` | Castelo de São Jorge (Grande Panorama de Lisboa, MNAz).png | RickMorais | 2017-05-20 | CC BY-SA 4.0 | https://commons.wikimedia.org/wiki/File:Castelo_de_S%C3%A3o_Jorge_(Grande_Panorama_de_Lisboa,_MNAz).png |
| `p05_panorama_carmo.jpg` | Convento do Carmo (Grande Panorama de Lisboa, MNAz).png | RickMorais | 2017-05-20 | CC BY-SA 4.0 | https://commons.wikimedia.org/wiki/File:Convento_do_Carmo_(Grande_Panorama_de_Lisboa,_MNAz).png |
| `p06_panorama_wall_museum.jpg` | Lisbon panorama (1755) in blue tiles (21745712404).jpg | Bex Walton from London, England | 2015-10-20 1 | CC BY 2.0 | https://commons.wikimedia.org/wiki/File:Lisbon_panorama_(1755)_in_blue_tiles_(21745712404).jpg |
| `p07_panorama_museum_goers.jpg` | Lisbon on tiles and Museum Goers (49554160782).jpg | Pedro Ribeiro Simões from Lisboa, Portugal | 2014-12-30 1 | CC BY 2.0 | https://commons.wikimedia.org/wiki/File:Lisbon_on_tiles_and_Museum_Goers_(49554160782).jpg |
| `q01_engraving_ships_fire_wave.jpg` | 1755 Lisbon earthquake.jpg | unknown | 1755 | Public domain | https://commons.wikimedia.org/wiki/File:1755_Lisbon_earthquake.jpg |
| `q02_lisbone_abysmee.jpg` | Lisbone Abysmée - estampe - btv1b52524679j.jpg | Bibliothèque nationale de France | 1755 | Public domain | https://commons.wikimedia.org/wiki/File:Lisbone_Abysm%C3%A9e_-_estampe_-_btv1b52524679j.jpg |
| `q03_lisbone_cendre.jpg` | Lisbone réduit en cendre par un tremblem(en)t de terre arrivé le 1er. novembre 1755 - b... | Bibliothèque nationale de France | 1755 | Public domain | https://commons.wikimedia.org/wiki/File:Lisbone_r%C3%A9duit_en_cendre_par_un_tremblem(en)t_de_terre_arriv%C3%A9_le_1er._novembre_1755_-_btv1b532672212_(1_of_2).jpg |
| `q04_vorstellung_erdbeben.jpg` | Vorstellung der fürchterlichen Erd-Erschütterung durch welche die Königl. Residenzstadt... | Bibliothèque nationale de France | 1756 | Public domain | https://commons.wikimedia.org/wiki/File:Vorstellung_der_f%C3%BCrchterlichen_Erd-Ersch%C3%BCtterung_durch_welche_die_K%C3%B6nigl._Residenzstadt_Lisabon_in_Portugall,_den_I._nov._1755_j%C3%A4mmerlich_verw%C3%BCstet_worden..._-_btv1b53227067d_(1_of_3).jpg |
| `q05_fire_hospital_macedo.jpg` | Fire of the Hospital Real de Todos os Santos, 1755.jpg | Manuel Maria de Macedo | c. 1877 | Public domain | https://commons.wikimedia.org/wiki/File:Fire_of_the_Hospital_Real_de_Todos_os_Santos,_1755.jpg |
| `q06_earthquake_at_lisbon_1883.jpg` | Earthquake at Lisbon.jpg | unknown | 1883 | CC BY-SA 4.0 | https://commons.wikimedia.org/wiki/File:Earthquake_at_Lisbon.jpg |
| `q07_before_after_1755.jpg` | Lisbon before and after 1755 earthquake.jpg | unknown | 2014-11-02 1 | Public domain | https://commons.wikimedia.org/wiki/File:Lisbon_before_and_after_1755_earthquake.jpg |
| `q08_glama_terramoto.jpg` | O Terramoto de 1755 (1756-92) - João Glama (MNAA).png | João Glama Ströberle | 1756–92 | Public domain | https://commons.wikimedia.org/wiki/File:O_Terramoto_de_1755_(1756-92)_-_Jo%C3%A3o_Glama_(MNAA).png |
| `q09_lebas_ruinas_se.jpg` | Ruinas da Sé de Lisboa após o Terramoto de 1755 - Jacques Philippe Le Bas, 1757.png | Jacques Philippe Le bas | 1757 | Public domain | https://commons.wikimedia.org/wiki/File:Ruinas_da_S%C3%A9_de_Lisboa_ap%C3%B3s_o_Terramoto_de_1755_-_Jacques_Philippe_Le_Bas,_1757.png |
| `q10_lebas_ruinas_patriarcal.jpg` | Ruinas da Praça da Patriarcal após o Terramoto de 1755 - Jacques Philippe Le Bas, 1757.png | Jacques Philippe Le bas | 1757 | Public domain | https://commons.wikimedia.org/wiki/File:Ruinas_da_Pra%C3%A7a_da_Patriarcal_ap%C3%B3s_o_Terramoto_de_1755_-_Jacques_Philippe_Le_Bas,_1757.png |
| `q11_lebas_opera_tejo.jpg` | Opera do Tejo ruins by Jacques Philippe Le Bas 1757.jpg | Jacques Philippe Le bas | 1757 | Public domain | https://commons.wikimedia.org/wiki/File:Opera_do_Tejo_ruins_by_Jacques_Philippe_Le_Bas_1757.jpg |
| `q12_story_centre_video_a.jpg` | 1755 Lisbon earth quake video at Lisbon Story Centre (53756913566).jpg | Elliott Bledsoe from Brisbane, Australia | 2024-05-19 1 | CC BY 2.0 | https://commons.wikimedia.org/wiki/File:1755_Lisbon_earth_quake_video_at_Lisbon_Story_Centre_(53756913566).jpg |
| `q13_story_centre_video_b.jpg` | 1755 Lisbon earth quake video at Lisbon Story Centre (53757111898).jpg | Elliott Bledsoe from Brisbane, Australia | 2024-05-19 1 | CC BY 2.0 | https://commons.wikimedia.org/wiki/File:1755_Lisbon_earth_quake_video_at_Lisbon_Story_Centre_(53757111898).jpg |
| `q14_tsunami_travel_times.jpg` | Lisbon 1755 tsunami travel times.jpg | NOAA's National Geophysical Data Center (NGDC) | — | Public domain | https://commons.wikimedia.org/wiki/File:Lisbon_1755_tsunami_travel_times.jpg |
| `q15_tremblement_1755.jpg` | Tremblement de Terre de Lisbonne, en 1755.jpg | Clerc-Rampal, G. | 1913 | Public domain | https://commons.wikimedia.org/wiki/File:Tremblement_de_Terre_de_Lisbonne,_en_1755.jpg |
| `q16_lisabon_ruinen.jpg` | Lisabon, oder Ruinen dieser Mächtig und Prächtig gewesnen Sdatt, wie selbige den 1. nov... | Herrliberger, David (1697-1777). Auteur du texte | 1756 | Public domain | https://commons.wikimedia.org/wiki/File:Lisabon,_oder_Ruinen_dieser_M%C3%A4chtig_und_Pr%C3%A4chtig_gewesnen_Sdatt,_wie_selbige_den_1._november_1755._an_dem_fest_Aller_Heilligen,_durch_eine_Erschr%C3%B6kliche_Erd-Erch%C3%BCtterung_ausgesehen..._-_btv1b53227068v_(1_of_2).jpg |

Note: `q12`, `q13` are CC photos of the Lisboa Story Centre room; the film on its screens is copyrighted, so they are reference only. `dev01–dev10` (in `../../refs_dev_30dez/`): credits unknown, reference only.
