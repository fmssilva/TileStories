# Wall life: reactions and how to build premium effects in Unity (web research, Dec 2026)

Research only, not a decision. `_wall-life.md` decides. "(judgement)" = my recommendation, no source. Prices are store pages or search snippets; sales move them.

## 1. Verdict
1. Build with what is installed: URP + Shader Graph 17.3 + Particle System + VideoPlayer. Most of the wow is our own shaders on cut-out layers of the wall (judgement).
2. Android graphics API is OpenGL ES 3 only (`ProjectSettings.asset`, `m_APIs: 0b000000`). VFX Graph and Gaussian splats do not run on it (§3). Do not use either.
3. Baked beats live: layers, masks and vertex textures made in Blender/AI offline; the phone only plays them (judgement).
4. Buy little: DOTween (free) now; Feel optional; a water or particle pack only if our own version fails the option sheet (judgement).
5. Reactions: a button always, gestures later and only on the front camera; effects layered around the person, not a flat sticker.
6. No source gives a mid-range Android particle or overdraw budget: measure on the target tablet.

## 2. Reaction, face and group effects (visitor Compose / share)
**What exists**
- FaceTime has eight effects (hearts, thumbs up/down, fireworks, rain, balloons, confetti, lasers), by hand gesture or by a button menu; gestures need hands away from the face and a short pause. https://apple.gadgethacks.com/how-to/use-facetimes-secret-hand-gestures-and-reaction-buttons-add-animated-screen-effects-your-video-feed-0385445/
- They are 3D and move around and behind the people, so the room looks filled; AR versions need recent hardware (A14 on iPad). https://www.tapsmart.com/tips-and-tricks/facetime-gestures-ipad/
- Messenger Group Effects change everyone's picture at once (games, a cat crossing every screen), 70+ at launch, built on a multi-peer API. Old news (2021). https://www.auganix.org/facebook-announces-new-group-effects-feature-for-multi-user-ar-experiences-on-messenger-video-calls/
- Face filters: try-on, 3D character overlays, expression-triggered reactions. https://www.kivicube.com/post/ar-face-tracking/

**Ideas worth taking (judgement)**
| Idea | Why it fits | How built |
|---|---|---|
| "Celebrate" button: azulejo confetti, petals, lanterns, fireworks | one tap, screen-filling, no tracking | Particle System, 2-3 depth layers, sound + haptic |
| Figures from the panel react (wave, throw confetti, pop beside the visitor) | our own art, not generic emoji | hinged/flat layers + DOTween |
| Gesture trigger (thumbs up, victory, open palm) on selfie | magic moment | MediaPipe gesture recognizer |
| Azulejo frame / period hat on the face | souvenir | ARCore Augmented Faces |
| Group moment: two or more faces or hands fire a bigger effect | group reward on one device; no networking | count hands/faces |

**What makes it feel premium**
- Effects in front of AND behind the person (tapsmart, above). Behind needs person segmentation; without it, keep particles around the frame edges (judgement).
- Stable tracking, held frame rate, on-device, continuous mouth signals; Banuba quotes 25-30 FPS one face on Android (vendor figure; SDK price on request, 14-day trial). https://www.banuba.com/blog/3d-face-animation-real-time-apps
- Smooth only when the face is still, without lag in fast moves; lighter models save time but jitter more at lips and eyes. https://research.google/blog/real-time-ar-self-expression-with-machine-learning/

**Build facts**
- Canned gestures: Closed_Fist, Open_Palm, Pointing_Up, Thumb_Up, Thumb_Down, Victory, ILoveYou (no two-hand heart); whole pipeline 16.8 ms CPU / 20.9 ms GPU on a Pixel 6. https://developers.google.com/edge/mediapipe/solutions/vision/gesture_recognizer
- Unity route is the community plugin; I did not confirm it exposes the gesture task (else: Android bridge). https://github.com/homuler/MediaPipeUnityPlugin
- Augmented Faces uses the front camera, so it is a selfie mode apart from the wall session. https://developers.google.com/ar/develop/unity-arf/augmented-faces/developer-guide
- Not read: iF "AR Emoji" page (HTTP 403). https://ifdesign.com/en/winner-ranking/project/ar-emoji/281608

## 3. Unity build table
"Part" = the code's `WallLifeLookRule.Parts` mapping (judgement). Cost/risk without a URL note is judgement.
| Technique (part) | Gives | Package / cost | Mobile cost and risk | Source |
|---|---|---|---|---|
| Vertex sway on a cut-out mesh (flat) | wind in trees, curtains, flags | Shader Graph, installed, free | low; needs layer cut + painted-in background; displace every pass if it casts depth/shadow | https://unity.com/blog/engine-platform/nature-shaders-with-shader-graph-in-2022-lts |
| Flow map / UV distortion (flow) | river, sea, drifting sky, smoke | Shader Graph, installed | low, unlit, masked area only; tutorial is pre-URP, port it | https://catlikecoding.com/unity/tutorials/flow/texture-distortion/ |
| Dissolve / threshold reveal (repaint) | "paint the building" colour / photo / art style, night to day | Shader Graph, installed | low; images must align pixel to pixel | https://github.com/daniel-ilett/dissolve-urp |
| Height reveal with emissive edge (repaint/layers) | building being constructed | Shader Graph, installed | low; by painted order mask, not just Y | https://github.com/daniel-ilett/dissolve-urp |
| Additive glow sprites + emissive mask (glow) | lamps lighting one by one, windows, POI highlight | installed | low if small; large soft quads cost overdraw | https://unity.com/how-to/mobile-game-optimization-tips-part-2 |
| URP Bloom | soft halo on emissive | URP, installed | "mobile-friendly" with High Quality Filtering off; full-screen, would also bloom the camera feed (judgement); `URP-Performant.asset` has HDR off | https://docs.unity.com/en-us/engine/6000.3/manual/post-processing-and-full-screen-effects/urp/integration-with-post-processing |
| Colour grading / LUT | dusk mood | URP, installed | same list; grades the whole camera, so prefer a per-layer tint (judgement; "never darken the camera" is decided) | same URL |
| Camera-facing additive quad (glow) | god rays, light shafts | installed | cheap; screen-space god-ray assets cost full-screen passes | https://assetstore.unity.com/packages/vfx/shaders/fullscreen-camera-effects/screen-space-god-rays-urp-2d-3d-vr-272250 |
| Particle System (particles, agent) | birds, leaves, dust, rain, confetti, sparks | installed | Unity's mobile choice; keep count and size small | https://unity.com/how-to/mobile-game-optimization-tips-part-2 |
| VFX Graph | huge particle counts | not installed | rejected: preview on mobile, no OpenGL ES, needs compute + SSBO | https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.3/manual/System-Requirements.html |
| Shake of overlay layers + crack mask + dust (layers) | earthquake, level 1 | installed | low; overlay must be an opaque copy of the wall or the real tiles show (judgement) | no source |
| Vertex animation texture, baked (hinged) | earthquake level 2: tiles/blocks falling; cloth bake | OpenVAT (tool GPL-3.0, engine side MIT) or SideFX Houdini VAT | one draw per baked mesh; EXR textures; URP and GLES3 support unverified | https://github.com/sharpen3d/openvat , https://www.sidefx.com/forum/post/308035 |
| Alembic playback | same | not installed | avoid: VAT is the mobile route (judgement) | no source |
| Video layer, VP8 alpha (video) | living water/sky/people clip over the wall | VideoPlayer, installed | on Android enable Transcode + Keep Alpha; one decoder (decided) | https://docs.unity.com/en-us/engine/6000.3/manual/video/sources/transparency/codecs |
| Gaussian splatting | 3D "real photo" scene | aras-p, MIT (not installed) | rejected: no OpenGL ES, mobile untested; INRIA licence note for training code | https://github.com/aras-p/UnityGaussianSplatting |
| Rive | interactive 2D UI animation, reaction stickers | rive-unity git package, not installed | adds a renderer; check OpenGL ES on device | https://github.com/rive-app/rive-unity |
| Lottie | ready-made 2D vector animations | gilzoide/unity-lottie-player (rlottie), not installed | CPU rasterises to texture; keep small; Unity 6 unconfirmed | https://github.com/gilzoide/unity-lottie-player |
| DOTween / Pro | sequencing tweens (lamps, pops) | free / $15 (seen at -50%) | negligible | https://assetstore.unity.com/packages/tools/animation/dotween-hotween-v2-27676 , https://assetstore.unity.com/packages/tools/visual-scripting/dotween-pro-32416 |
| Feel (More Mountains) | juice: shake, flash, sound, haptic presets | €23 (list €46); URP ok, 6000.x listed | large package; overlaps our motion kit and NiceVibrations | https://assetstore.unity.com/packages/tools/utilities/feel-183370 |
| Stylized Water 3 | polished water shader | €23 (list €46); URP, 6000.3 listed | made for 3D water; poor fit for painted water (judgement) | https://assetstore.unity.com/packages/slug/287769 |
| Epic Toon VFX 3 | ready fireworks/sparks prefabs | €20.24; URP | style may clash with azulejo art; check overdraw | https://assetstore.unity.com/packages/slug/173759 |
| MK Toon | cel shading for 3D items | $29.95 (list $59.90); URP, Unity 6 unconfirmed | not needed now | https://assetstore.unity.com/packages/vfx/shaders/mk-toon-stylized-shader-178415 |
| Amplify Impostors | fake distant 3D as billboards | $60 | not needed: no heavy distant 3D | https://assetstore.unity.com/packages/tools/utilities/amplify-impostors-119877 |

**AI video and style (offline, developer side)**
| Tool | Use | Licence note (mostly secondary sources; read the terms before shipping) | Source |
|---|---|---|---|
| Runway | living-photo loops | no ownership claim, commercial use allowed; free has watermark; broad training licence on your content | https://runwayml.com/terms-of-use , https://licenseorg.com/blog/ai-video-licensing-2026 |
| Kling | same | free output non-commercial; paid members may use commercially | https://kling.ai/docs/user-policy , https://higgsfield.ai/blog/ai-video-commercial-use |
| Luma / Pika | same | Luma: commercial only on a paid plan; Pika: sources disagree on free tier | https://higgsfield.ai/blog/ai-video-commercial-use |
| Stable Diffusion (style images) | art-style and colour versions of the panel | free commercial under US$1M yearly revenue; ControlNet checkpoints carry their own licences | https://stability.ai/license |

The panel's own image rights (museum/owner) must also allow AI derivatives (judgement, open question).

## 4. Recommended stack (judgement; facts cited above)
**Install:** DOTween free. Nothing else for the wall: no VFX Graph (GLES3), no splats, no Timeline for this research's sake (moments can be a list of seconds; `_wall-life.md` D5 decides). MediaPipe plugin only when gesture reactions are approved, after a spike.
**Own shaders (the reusable library):** sway, flow, reveal (paint/build), glow-mask, shake+crack. Five graphs with masks cover trees, curtains, water, sky, lamps, painting, construction, quake and highlights.
**Buy:** nothing yet. Feel only if the developer wants drag-and-drop juice for effect authoring; a particle pack only if our fireworks look weak.
**Bake in Blender:** layer cut-outs with painted-in background, masks and flow maps, paint-order mask for construction, falling tiles as VAT (spike one mesh on the target tablet first), short alpha clips when a shader cannot do it.
**AI video:** only for what shaders cannot (people, animals, complex water) and for draft motion studies. Keep it a short loop on a small masked region: AI drifts from the painted tiles, so a full-frame clip will not register (judgement). Always from a paid plan.
**Style/colour/photo versions:** still images made offline, revealed by the repaint shader; a historian checks them.
**Developer ease:** a look = one of these shaders + mask + knobs in the existing Effect preset; **visitor ease:** Compose offers 6-8 named reactions with no settings.
**First spike (order):** sway on one tree and curtain → lamp chain → repaint reveal → flow water → VAT quake. Each measured on the tablet before the next.

## 5. Performance budget numbers found
| Number | Value | Source |
|---|---|---|
| Frame time | 33.3 ms at 30 fps, 16.7 ms at 60 fps | https://unity.com/how-to/mobile-game-optimization-tips-part-2 |
| Mobile with thermal headroom | about 22 ms (as summarised from Unity's guidance) | https://unity.com/blog/games/tackling-profiling-for-mobile-games-with-unity-and-arm |
| Camera CPU cost, low-end mobile | up to 1 ms per camera | https://unity.com/how-to/mobile-game-optimization-tips-part-2 |
| Draw calls, mid-range | under 100-150, unsourced rule of thumb | https://gamedev.net/tutorials/programming/why-your-unity-game-starts-lagging-on-mobile-and-how-to-fix-it-1-r6169 |
| Particle count | not stated | https://unity.com/how-to/mobile-game-optimization-tips-part-2 |
| Overdraw | not stated; transparency stacks cost, check the Overdraw view | same |
| Effect ms per frame | not stated | same |

Project's own guard: 33 ms, 1 showcase, ≤ 3 loops, flashes ≤ 3/s (`_wall-life.md` §2.1). Suggested test target (judgement): all wall life adds ≤ 6 ms GPU on the tablet with AR tracking on.

**Not verified:** any of this on a device; VAT on GLES3; MediaPipe gesture task in Unity; Lottie/Rive on Unity 6.3.
