# Motion patterns (source: sliderrevolution.com)

Read first
- Source = Slider Revolution template pages + Help Center panels + the popups gallery. Fetched as text on 2026-12-02.
- The template pages are marketing pages: they name effects but give NO durations, distances or easing. Live demos (JS) were not watched.
- So: "stated" = on the page. "Panel" = a Slider Revolution editor range from its Help Center (limits, not the templates' values). "Estimated" = my number, tuned for a phone UI. Treat estimates as starting points.
- Distances are relative to the shorter screen side (S) unless said. Durations in ms.
- Previews: `frames/<name>.jpg` (640x360, one still per template; stills show layout, not motion).
- Unity short forms: UITK = UI Toolkit (USS `transition`, `translate`, `scale`, `rotate`, `opacity`, `UIElements.Experimental` / `schedule`); WS = world-space (Transform, TMP, SpriteRenderer, URP).
- UITK lacks: backdrop blur, CSS gradients, CSS 3D transforms (no perspective), blend modes, filters (blur/grayscale/brightness). Substitutes named per entry.

## Layer system the source uses (the base for all parallax entries)
- Per layer: On Scroll X/Y offset (panel: -500..500 px), delay (0..100000 ms), easing (Power0-4 in/out/inOut, Back, Bounce, Elastic ...), scale 0-10, rotate X/Y/Z, fade, blur 0-500 px, grayscale, brightness.
- Per layer: On Mouse Move X/Y (-500..500 px; bigger = reads as closer), easing, origin = module centre or entered point.
- Module: 3D Effect toggle (+ depth, tween speed 3..999999, lower = snappier), Smooth Scroll (smoothing 0.02 laggy .. 1 instant), Disable on Mobile toggle.
- Takeaway: depth = per-layer multiplier on one input, plus a per-layer easing and delay.

---

## 1. Layered mouse parallax scene
- Source: https://www.sliderrevolution.com/templates/wordpress-3d-parallax/ (3D Parallax Scene Hero). Also https://www.sliderrevolution.com/templates/beyond-the-void-parallax-hero-with-particles/ (same preview art). Frame: `frames/beyond-void.jpg`.
- On screen, back to front: sci-fi sky and asteroid backdrop; particle field (stated "stellar particle effects"); astronaut and anomaly mid layer; title text and CTA on top; hotspots (stated "detail hotspots").
- Moves (estimated): pointer offset from centre drives each layer opposite to the pointer. Back 1.5 % of S, mid 3 %, particles 4 %, front text 5 %. Ease-out follow with ~300-500 ms lag (SR old docs: speed 300-500 works best; lower = faster).
- Trigger: pointer move (stated). Mobile: device tilt (gyro, roll/pitch clamped +-15 deg) or camera-pose delta; fall back to slow auto drift.
- Feels good: layers slide at different speeds so the flat art reads as a room.
- Style: Premium (calm, 1-3 %) and Playful (bigger 4-8 %).
- Unity: UITK `translate` set per frame from a tilt value times per-layer factor; WS: child transforms with `localPosition = tilt * factor`. Particles = one ParticleSystem. Cost: trivial (N transform writes); keep layers <= 6 for UITK repaint.

## 2. Focus-shift parallax headline
- Source: https://www.sliderrevolution.com/templates/parallax-effect-wordpress-plugin/ (Focus Parallax Slider; headline "Focus is relative, change your perspective"). Frame: `frames/focus-parallax.jpg`.
- On screen: layered background pictures, mid objects, big headline, buttons.
- Moves (stated: mouse-controlled parallax; rest estimated): background 2 %, objects 4-6 %, headline opposite 2 % so text seems to float apart from the picture.
- Trigger: pointer. Mobile: tilt.
- Feels good: text and picture drift apart, which makes the headline feel in front.
- Style: both.
- Unity: same as #1; headline as separate element with its own factor. Cost: trivial.

## 3. Mountain atmospheric parallax
- Source: https://www.sliderrevolution.com/templates/mountain-wordpress-parallax-header/. Frame: `frames/mountain.jpg`.
- On screen: sky, far ridge, mountain focal point, near ridge/foreground, minimal text. Stated: "minimalist hero, strong focal point, soft atmospheric motion, subtle parallax".
- Moves (estimated): sky 0.5 %, far ridge 1 %, mountain 2 %, foreground 4 %, plus slow idle haze drift 1 % over 12-20 s sine loop.
- Trigger: pointer / scroll. Mobile: tilt + idle drift.
- Feels good: tiny distances, slow follow, calm; focal point barely moves, everything else moves around it.
- Style: Premium.
- Unity: UITK translate per layer; haze = soft alpha sprite with USS-less scheduled sine. Cost: trivial.

## 4. Scroll-driven layered reveal to message
- Source: https://www.sliderrevolution.com/templates/scroll-driven-hero-template-layered-parallax/ (stated: scroll-driven hero, layered parallax transitions, smooth scaling, dynamic typography, "from reveal to bold message"). Frame: `frames/scroll-driven-layered.jpg`.
- On screen: full-bleed picture, foreground cut-out layer, big type.
- Moves (estimated from SR scroll panel): scroll progress 0..1 maps: background scale 1.0 -> 1.15 and Y -6 %; foreground Y -20 % (fast); type fades in at 0.4-0.7 with Y +8 % -> 0 and scale 0.96 -> 1. Smoothing ~0.1 (SR 0.02 laggy..1 instant).
- Trigger: scroll. Mobile: swipe/drag on the panel, or camera approach distance to the wall.
- Feels good: picture "opens" first, message arrives after, in that order.
- Style: Premium.
- Unity: UITK scroll offset -> `translate`/`scale` on layers (ease via smoothed value in C#). WS: lerp on an approach value. Cost: low; avoid per-frame layout (use transform only).

## 5. Spatial scene (mouse-driven 3D depth with blur)
- Source: https://www.sliderrevolution.com/templates/spatial-scenes-3d-parallax-slider-wordpress/ (five scenes: foliage, citrus, crystals, planets, metal). Frame: `frames/spatial-scenes.jpg`.
- On screen, back to front: soft-blurred background; mid object scene; oversized foreground element (stated "oversized foreground elements for drama, soft blur for depth"); copy ("Move your mouse. Let the scene follow.").
- Moves (estimated): background 1.5 %, mid 4 %, oversized foreground 9 % and slightly rotated (+-3 deg); foreground blurred 2-4 px, background 6-10 px.
- Trigger: pointer. Mobile: tilt. Slide change: foreground flies off-edge first, new one enters from the opposite side (stated "orbit": slide 4 moves around you).
- Feels good: big blurred foreground sells distance more than movement does.
- Style: Premium.
- Unity: translate + rotate per layer. Blur has no UITK filter: pre-bake blurred sprite variants (2 levels) per layer, or WS camera depth-of-field (URP Volume). Cost: low with baked blur; DOF is a full-screen pass (medium).

## 6. 3D cube parallax intro
- Source: https://www.sliderrevolution.com/templates/3d-parallax-cubes-slider-template/ (stated: 3D cubes parallax, "eye-opening intro"). Frame: `frames/cubes.jpg`.
- On screen: cubes (3D) floating in layers over a gradient backdrop, title.
- Moves (estimated): each cube rotates +-10 deg per axis against pointer and shifts 2-8 % by depth; near cubes larger, faster.
- Trigger: load (cubes fly in staggered), then pointer. Mobile: tilt.
- Feels good: rotation on top of translation makes it solid.
- Style: Playful.
- Unity: WS only, real 3D meshes or sprites with Transform rotation under a perspective camera. UITK has no perspective: fake with scale per depth + shadow. Cost: low (few meshes); real mesh = draw calls.

## 7. Draggable 3D object with cursor-driven light
- Source: https://www.sliderrevolution.com/templates/depthforge-3d-slider-template-wordpress/ (DepthForge add-on; prompts "move your cursor", "Drag to Orbit"). Frame: `frames/depthforge.jpg`.
- On screen: 3D object, large type behind and/or in front, supporting visuals, lighting, slide counter (02 - 05).
- Moves (stated: draggable objects, cursor-driven motion, layered depth; numbers estimated): drag rotates the object about Y 1 deg per 1 % of S dragged with inertia (decay ~600 ms ease-out); idle: slow 0.05 turn/s spin; cursor moves the light, highlights slide over the surface.
- Trigger: drag/pointer. Mobile: one-finger orbit, tilt moves the light.
- Feels good: inertia + a moving highlight = material.
- Style: both (Premium: metal/glass; Playful: soft plastic).
- Unity: WS: model + rotate by drag, moving Directional/Point light; or pre-rendered turntable frames in a UITK element (frame index = drag). Cost: model medium; flipbook = memory.

## 8. Filmstrip / 3D carousel (drag-driven)
- Source: https://www.sliderrevolution.com/templates/filmstrip-hero-3d-image-carousel-collection/ (ten layouts: curved paths, stacked layers, circular arrangements, cascading strips; draggable and mouse-controlled; "drifting frames, cinematic blur, shallow focus"). Frame: `frames/filmstrip-hero.jpg`. Also https://www.sliderrevolution.com/templates/carousel-design-templates-wordpress-pack/ (floating stacks, rotations, layered cards) `frames/carousel-pack.jpg`.
- On screen: row of picture cards; centre card sharp and big, side cards smaller, blurred, dimmer, tilted.
- Moves (estimated): per card offset d from centre (in card units): scale 1 - 0.12*|d|, opacity 1 - 0.25*|d| (min 0.4), rotateY +-18 deg * d, x spacing 0.85 card width, z-order by |d|. Snap after release 350-450 ms ease-out (cubic-bezier .22 1 .36 1).
- Trigger: drag. Mobile: swipe with fling.
- Feels good: continuous mapping from drag to scale/opacity, never a jump.
- Style: both.
- Unity: UITK: per card `scale`, `opacity`, `rotate` (Z only) computed from d each frame; the Y-rotation look = scale X 0.85 + offset. WS: real rotateY. Cost: low; <= 7 live cards.

## 9. Infinite marquee strip with hover depth
- Source: https://www.sliderrevolution.com/templates/mood-board-infinite-filmstrip-media-gallery/ (stated: constant motion, images glide smoothly, "subtle hover interactions reveal deeper layers"). Frame: `frames/mood-board.jpg`.
- On screen: 1-3 rows of pictures/videos moving horizontally; rows alternate direction.
- Moves (estimated): row speed 4-8 % of screen width per second, rows at 1x / 0.7x / 1.2x, opposite directions; seamless loop by duplicating the set. Hover/touch-hold: strip slows to 20 % over 400 ms, the item scales 1.06 and a caption layer slides up 6 % of card height.
- Trigger: load (idle), hover/press. Mobile: press-and-hold = slow + lift; drag scrubs.
- Feels good: always alive, never demands attention.
- Style: Playful; Premium at half speed.
- Unity: UITK translate wrapped by modulo in a scheduled callback; WS: tiling quads. Cost: low; textures atlas-ed.

## 10. Before/after wipe
- Sources: https://www.sliderrevolution.com/templates/before-after-slider/ , https://www.sliderrevolution.com/templates/classic-cars-before-after-hero/ , https://www.sliderrevolution.com/addons/before-after/ (add-on page: per slide a Before and an After version, draggable divider, vertical or horizontal, initial split % ("Init Split")). Frames: `frames/before-after.jpg`, `frames/classic-cars.jpg`. Template pages themselves give no timing.
- On screen, back to front: after picture; before picture clipped to one side of the divider; divider line with a round handle; labels "Before / After".
- Moves: divider x follows drag 1:1. Intro hint (estimated): from 50 % swing to 35 % then 65 % then rest at 50 %, 1.2 s total, ease-in-out, once on first view. Release: no snap.
- Trigger: drag. Mobile: drag on the picture; gyro tilt as optional scrub.
- Feels good: direct manipulation, the content itself is the control.
- Style: both.
- Unity: UITK: before picture inside a container with `overflow: hidden` whose `width` = split (mask); picture inside kept at full size with `translate` compensation. WS: shader with `_Split` uniform (step on UV.x), or stencil. Cost: trivial. Historical-tile restoration reveal = ideal use.

## 11. Picture-to-X-ray hover reveal
- Source: https://www.sliderrevolution.com/templates/remotion-medical-hero-template-wordpress/ (stated: portrait changes to X-ray on hover; "subtle clinical UI elements and AI imaging cues"; layers: small label, huge headline "Clarity", sub-text, text links, tag). Frame: `frames/remotion.jpg`.
- On screen: portrait; X-ray version stacked on top at opacity 0; scan-line; headline; labels.
- Moves (estimated): on hover/press a scan line sweeps top to bottom in 600-800 ms ease-in-out while the X-ray picture is revealed behind it (mask edge follows the line); reverses on leave in 400 ms.
- Trigger: hover. Mobile: tap-and-hold, or tap toggles; auto-sweep once on appear.
- Feels good: the line gives the reveal a cause and a direction.
- Style: Premium (thin line, soft glow); Playful (fat bright wipe).
- Unity: UITK mask container height animated (as #10, vertical). Line = thin VisualElement moving with the edge. Glow = soft gradient sprite (CSS gradients absent). Cost: trivial.

## 12. Staggered panel and button entrance (popup family)
- Source: https://www.sliderrevolution.com/wordpress-popups/ (24 popups; page text describes entrances: "Follow Us: channels pop in one after another while counts roll up"; "Feedback: five stars pop in"; "Age Check: a ring of light rolls up"; "New Arrival: a light sweeps over the product, then the Shop-now button appears"; "Away Notice: a postcard turns over, a stamp slams the date"; "Event Invite: a calendar page swings down"). No preview image saved (page is a gallery, no single image).
- On screen, back to front: dimmed page backdrop with blur (stated `backdrop-filter: blur(7px)` in the page CSS, fade .15 s); card; card content (title, body); CTA; close.
- Moves (estimated): backdrop fade 150-200 ms; card scale 0.92 -> 1 + translateY 4 % of S -> 0 + fade, 260-320 ms, ease-out (back ease with 8 % overshoot for Playful, none for Premium); children enter after the card with 50-70 ms stagger: title, body, items (each Y +3 % -> 0, fade), CTA last with a small scale pop 0.9 -> 1 (200 ms). Counts roll up 600-800 ms ease-out. Exit = reverse at 70 % of the duration, ease-in, no stagger.
- Trigger: load/open event. Mobile: same; origin from the tapped element.
- Feels good: card first, content follows in reading order, CTA arrives last so it is noticed.
- Style: both (overshoot = Playful).
- Unity: UITK: USS `transition` on `translate`, `scale`, `opacity`; add `.shown` class after one frame; stagger via `transition-delay` per child (delay N*60 ms). Backdrop blur missing: use a dark 55-70 % scrim, or a pre-blurred screenshot, or WS blur via URP full-screen pass. Cost: trivial; blur substitute = one extra texture.

## 13. Different-direction entrances (card, ring, door)
- Source: same popups page, https://www.sliderrevolution.com/wordpress-popups/ . Stated entrances: "Midnight Drop: product drops into a spotlight"; "Black Week Card: black metal card turns out of a slit of light, flips to reveal code"; "Advent Door: door glows at its seams, opens, releases light, snow and the offer"; "Glass Cube: cube charges when tapped, bursts into glass, reward rises from the light"; "Decrypt: code decrypts column by column with glitches"; "Blackout: neon sign buzzes on letter by letter".
- Pattern: each popup picks a different axis so a set never feels repeated. Use as a direction table (estimated distances):
  - drop: Y -12 % -> 0, ease-out with one small bounce (6 %), 450 ms; light cone fades in first (200 ms).
  - turn-out: rotateY 70 deg -> 0 (UITK: scaleX 0.2 -> 1 + fade), 380 ms ease-out; then flip 180 deg (scaleX 1 -> 0 -> 1 with swap at 0) 400 ms.
  - door: two halves translateX +-50 % apart over 500 ms ease-in-out, content scale 0.9 -> 1 behind, light glow alpha 0 -> 1.
  - rise: Y +10 % -> 0, 350 ms ease-out, with glow.
  - decrypt: characters per column switch random glyphs for 40 ms ticks, settle left to right, 60 ms per column.
  - letter-by-letter: 50-80 ms per letter, 2 flickers (alpha .3 / 1) each.
- Trigger: event/tap. Mobile: same.
- Feels good: the entrance tells you what kind of thing it is (reward, warning, secret).
- Style: Playful (drop, cube, door, stamp); Premium (rise, turn-out, decrypt at low contrast).
- Unity: UITK transforms + opacity; letter stagger = one Label per char or TMP per-char vertex alpha in WS; glass burst = ParticleSystem with shard sprites; decrypt = scheduled text swap. Cost: low; particles medium on old phones.

## 14. Ken Burns slow zoom + particles (idle alive)
- Source: https://www.sliderrevolution.com/templates/wordpress-hero-image-header/ (Hero Collection: stated Ken Burns "slow zoom-and-pan on still images", Particle Hero with presets, Bubble Morph Hero "organic morphing", Video Hero). Frame: `frames/starry-zoom.jpg` is the related parallax-zoom slider https://www.sliderrevolution.com/templates/starry-night-parallax-zoom-effect-slider/ (stated: fullscreen slider, "parallax zoom", forward travel through starry skies and terrain, slide counter, up/down arrows).
- On screen: still picture, particle dust/stars above, text on top.
- Moves (estimated): picture scale 1.00 -> 1.06 and pan 2 % of width over 12-20 s, linear or sine ease, alternate; particles drift 1-3 % of S per second with 20-40 % alpha, 20-60 particles. Zoom-slider change: current picture scales 1 -> 1.25 and fades while next scales 0.8 -> 1 and fades in, 900-1100 ms, ease-in-out (feels like flying forward).
- Trigger: load/idle; slide change by arrows/scroll. Mobile: swipe up/down for next.
- Feels good: breath-slow motion that proves the screen is live without stealing focus.
- Style: Premium (slow, 4 %); Playful (faster bubbles/morph).
- Unity: UITK `scale` + `translate` driven by a long scheduled sine; WS: Transform. Particles: ParticleSystem (UITK has none, use a WS overlay camera or a few animated sprites). Cost: trivial; particles low-medium. Stop idle motion in reduced-motion.

## 15. Vertical slide with floating items (flavour slider)
- Source: https://www.sliderrevolution.com/templates/scoop-society-ice-cream-shop-website-slider/ (stated: floating ingredients, playful intros, interactive flavour slides, up/down arrows per slide, buy-now buttons). Not previewed (no image saved).
- On screen: flat colour background per flavour, big product picture, floating ingredient sprites around it, title, buy button, arrows.
- Moves (estimated): on next: old background wipes up (translateY 0 -> -100 %), product exits up 120 % with 80 ms delay, new product enters from below with overshoot 6 %, 550 ms; ingredients float on idle sine (Y +-2 % S, 2.5-4 s, phase offsets) and burst outward 10 % on slide change; title letters stagger 30 ms.
- Trigger: arrow tap / swipe / scroll. Mobile: swipe vertical.
- Feels good: each layer travels at its own pace; idle float keeps a calm screen cheerful.
- Style: Playful.
- Unity: UITK translate with `transition` per layer (different durations 450/550/650 ms) and different delays; idle via scheduled sine. Cost: trivial.

## 16. Bento grid destination slider
- Source: https://www.sliderrevolution.com/templates/bento-grid-travel-slider/ (stated: destination slides Iceland, Japan, Greece, previous/next, cells labelled Explore, Stay, Cuisine, lightbox popups). Frame: `frames/bento.jpg`. Page does not describe the cell animations: all of the following is estimated and is a standard bento pattern.
- On screen: one large hero picture cell and 3-5 smaller info cells with rounded corners.
- Moves (estimated): on slide change cells exit and enter in a staggered wave: each cell scale 0.94 -> 1 + fade + Y 3 % -> 0, delay = index * 55 ms, 320 ms ease-out; tapped cell expands to a lightbox via scale from its own rect (FLIP), 350 ms ease-in-out.
- Trigger: tap/swipe. Mobile: same; shared-element expand from the tapped cell.
- Feels good: wave order shows structure; expand from origin keeps the user oriented.
- Style: both (Playful: overshoot + larger radius).
- Unity: UITK: transition-delay per cell; expand = animate `width/height/left/top` of a clone or `translate`+`scale` from measured rect. Cost: low; animate transform not layout where possible.

---

## Rules we take from these
- Parallax = one input (tilt, scroll, drag) times a different factor per layer. Back 0.5-1.5 %, mid 2-4 %, front 5-9 % of the short side; Premium stays at the low end.
- Far layers move least and are blurred/dimmer; near layers are bigger, sharper and have a soft shadow. Depth = scale + blur + shadow, not translation alone.
- Entrances: container first, content after, CTA last. Stagger 40-80 ms per child, cap total stagger at 400 ms.
- Never everything from the same direction: vary the axis between siblings (one from below, one from the side, one scale-pop); keep one consistent rule inside a single group.
- Ease-out for entering things, ease-in for leaving, ease-in-out for things that stay on screen and move. Enter 260-450 ms, exit 70 % of that. Overshoot (<= 8 %) only for Playful.
- Direct manipulation (drag a wipe, orbit, carousel) maps 1:1 to the finger and adds inertia on release (~350-600 ms decay); no steps.
- Idle motion is slow and small: 12-20 s Ken Burns at <= 6 % scale, floating items +-2 % over 2.5-4 s with phase offsets. One idle motion per screen region; stop when the user acts.
- Reveals/wipes need a visible edge (line or glow) so the direction reads. Reveal duration 600-800 ms.
- Text: reveal by line or word (50-80 ms), never everything at once; big headline last-in after the picture.
- Press feedback within 80-100 ms: scale 0.96 and back 120 ms; hover/hold lifts 1.06 with a soft shadow.
- Tilt/gyro: clamp to +-15 deg, smooth with 300-500 ms lag, recenter slowly, offer an auto-drift fallback when no sensor or permission.
- Reduced motion: replace translate/scale/parallax with 150 ms opacity fades, stop idle loops and particles, keep wipes as instant toggles. Source itself has "Disable on Mobile" for parallax: ours should disable per effect, not per device.
- Animate only transform and opacity; keep panels <= 6-8 animated layers and particles <= 60 on a phone. For the missing UITK effects use a darker scrim (backdrop blur), baked blurred sprites (blur), pre-made gradient textures (gradients), scale+shadow (3D tilt).
