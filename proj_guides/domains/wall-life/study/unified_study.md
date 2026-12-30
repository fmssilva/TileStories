# Wall life · unified study: regions, effects, timeline, Animate and Compose (29 Dec)

> **Substituído** (superseded) by `../_wall-life.md` (v5, 30 Dec) and the WL lines (`_4.2_TileStories_Lab/design_review/decisions/wall-life.md`). Source only: nothing here is in force.

- **What this is:** the one system for everything that moves (region, zone, wall, item, simulation) and for the visitor's Compose, answering his 3 questions (Unity build · developer authoring · visitor authoring).
- **Builds on `study.md`, never repeats it:** D1-D7 there stand as recommended; its §1 inventory, §4 critic and §5 wow list are not copied here. This file adds the shared model (regions + effects + timeline), the effect catalogue, the Compose design, and the corrected phased plan.
- **Mockups here:** `img/u0`-`u4` (study prints, Premium light; generated from the real LivingRoom wall photo, not decided). M1 (`mockups/m1/`, another agent) stays the night/colour/flow mockup; nothing here redoes it.

> ## Tens de decidir (só isto)
> | # | Question | Rec. |
> |---|---|---|
> | U1 | **One record for all four clients?** Use = look × target × cue; a *sequence* = steps `{use, at_s, for_s}`. The developer's moment, the Animate scene and the visitor's Compose template are all sequences | **Yes** |
> | U2 | **Timeline = our own small JSON sequence, not the Unity Timeline package?** (not installed; a `.playable` can't be edited by the visitor or read by the Lab) | **Yes**; Timeline only later, inside one hand-made prefab if ever |
> | U3 | **Region = the existing `WallShape` (polygon/path/points), named by the use's `anchor` key, baked once to a soft mask (SDF) at load?** Painted PNG masks (M1's sky/river) only where an outline can't follow the edge | **Yes**: no new geometry format |
> | U4 | **Region roles drive targets** (`sky`, `river`, `building`, `window`, `path`, `figure`): tag once in 3.3.2, every recipe finds its targets by role | **Yes**: the biggest ease win for the developer and the only way the visitor targets regions |
> | U5 | **One surface shader** (`WallFxSurface`, Shader Graph, keywords: grade · reveal · flow · glow) + 3 extra drawers (particles · agent · clip), instead of one shader per part | **Yes** |
> | U6 | **Grade = a 3D LUT** (the Instagram filter model; made in Photoshop/Lightroom, `.cube` → 32³ strip) | **Yes** |
> | U7 | **Add «reveal» (the graffiti / colour-back brush) to the first stage round**, beside M1's night + flow? Same repaint part, one more mode, +0.5 day | **Yes, if U-WL-STAGE fits before 20 Jan; else first after** |
> | U8 | **Compose for the visitor = templates + filter carousel + «Bring to life» toggles + stickers/text; no timeline, no region drawing.** v0 PNG, v1 6-10 s MP4 | **Yes**; still «Coming soon» until after the tests (`study.md` D5) |
> | U9 | **3D model items:** play their own Animator clips through the same use/cue; the shared surface effects apply only to images, videos and the wall | **Yes** |
>
> Anything not in this box is evidence or plan, not a question.

![system](img/u0_system.png)

---

## 1. The three answers in one screen

| Question | Answer |
|---|---|
| **1 · How in Unity** | Finish what exists (`EffectDirector` → `ILifeTemplate` per part). Add `WallFxSurface` (1 Shader Graph, URP, GLES3-safe) on the wall copy's Surface layer (`WorldStackRule` −60…−32). Masks = `WallShape` → SDF texture. Sequencer = a pure rule stepping `{use, at_s}` into the director. No new packages (`study.md` D2) |
| **2 · Developer, easily** | 3 picks, 0 drawing: **target** (a region by role or name, from 3.3.2) · **recipe** (a look from 5.2) · **when** (cue). Recipes by role fill a whole wall at once («Dusk»: every `window` glows, `sky` warms). ▶ previews on the App tab demo page. Art made outside (LUT, flow map, colour layer, clip) enters as media records |
| **3 · Visitor, easily** | Compose = Instagram/CapCut pattern: pick a **template** («Dusk falls», «Colour comes back»), or swipe **filters**, flip **Bring to life** toggles (river, sky, lanterns), add stickers/text, share. The visitor never sees a timeline or draws a region; looks flagged `visitor` + region roles do the targeting |

---

## 2. Evidence

### 2.1 What exists (only what `study.md` §1 doesn't say)
- **Regions already exist as data:** `WallShape` {key, type polygon/path/points/point/rect, knots, role, look} in `PlaceData.regions` and `ZoneData.shape` (`Wall/Runtime/Data/WallShape.cs`); Panorama places carry them (e.g. `castelo_de_sao_jorge.json` role `outline`). `WallShapeRule` is the pure outline.
- **The link exists too:** `EffectPlacement.anchor` = «a part's key on its place»; `WallShape.role` comment: «the uses' anchors name it by key». So `study.md` F7 («regions are not masks yet») is a missing **drawer**, not a missing format. Only add `feather_cm` to the placement.
- **The Lab's roles:** `REGION_ROLES` = only `window` (`lab_src/src/world/places.js:80`); Dusk already glows every `window` (`_4.5` E4). U4 extends that list.
- **M1 uses painted RGB masks** (`mockups/m1/img/masks.png`: G = sky, R = river): fine for organic edges; U3 keeps them as the exception.
- **Settings:** `wall.life` key is declared (`WallRegistrations.TileLife`) but unread; the global `MotionLevel` {Full, Calm, Reduced} (`Services/Runtime/Rules/Motion/MotionRule.cs`) already exists. No new key needed.
- **Moments:** Lab `D.wall.moments[] {parts:[{use, at_s}]}` (`_4.5` E2) = the sequence of U1, already proven in the Lab; Unity has none.
- **Capture:** Lab `screen/capture.js` (postcard 1080×1350, frames, stickers, Azu); Unity `SessionShare.java` + `SessionFileProvider` (share sheet).

### 2.2 Online research (Dec 2026)
- **VFX Graph on mobile:** needs compute + SSBO, no GLES; URP mobile is «high-end preview»; Unity itself recommends the built-in Particle System for broad mobile. Most Mali GPUs lack SSBO. → keep D2. ([Unity docs](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.3/manual/System-Requirements.html), [roadmap](https://activation.unity3d.com/roadmap/119-urp-support-compute-capable-devices-only-high-end-mobile-support-preview), [forum](https://discussions.unity.com/t/which-urp-platforms-does-visual-effect-graph-support/874154))
- **Mobile AR cost:** fill rate and overlapping alpha are the top costs; avoid full-screen post-processing, HDR off, ARCore shares CPU/GPU and heats the phone. → one surface draw per region, no URP post on the camera, grade only on the wall copy. ([Google ARCore perf](https://developers.google.com/ar/develop/unity/performance), [Unity mobile tips](https://unity.com/how-to/mobile-game-optimization-tips-part-2), [Meta mobile perf](https://developers.meta.com/horizon/documentation/unity/unity-mobile-performance-intro/))
- **Reveal / dissolve:** a threshold of (distance field + noise) against a progress value is the standard Shader Graph dissolve; a painted/SDF mask instead of noise gives the brush. ([dissolve-urp](https://www.github.com/daniel-ilett/dissolve-urp))
- **Flow maps:** see `study.md` §5 sources (catlikecoding).
- **How ordinary users compose:**
  - **CapCut:** templates first (pick, swap your media, done); keyframes exist but are a pro feature. ([CapCut](https://www.capcut.com/resource/motion-graphics-templates))
  - **Instagram Edits (2025):** filters, overlays, AI effects; keyframes added later; less template-driven. ([Buffer](https://buffer.com/resources/how-to-use-instagram-edits/), [TBS](https://www.tbsnews.net/tech/edits-app-instagram-can-it-replace-capcut-1207581))
  - **Reality Composer:** behaviour = trigger (tap, proximity, scene start) + action sequence; = our cue + sequence. ([Kodeco](https://www.kodeco.com/books/apple-augmented-reality-by-tutorials/v2.0/chapters/7-behaviors-triggers-actions))
  - **Lens Studio:** templates + text-to-lens AI (Creator Mode) for non-developers. ([Snap](https://developers.snap.com/lens-studio/features/lens-studio-ai/overview))
  - **Adobe Aero:** discontinued Nov 2025; scenes stopped working Dec 2025 → never depend on a third-party authoring host. ([Adobe](https://helpx.adobe.com/my_ms/aero/faq.html))
  - **Artivive** (animated paintings): artist uploads image + overlay in a browser editor, live in minutes → our «media record + region + look» is the same idea. ([Artivive](https://artivive.com/about/))
  - **Lesson:** every consumer tool hides the timeline behind templates and triggers. Timelines are for authors only (U1, U8).
- **Sharing:** Instagram Stories intent `com.instagram.share.ADD_TO_STORY` needs a Facebook App ID since 2023; Reels have their own intents; Android video share is fragile across Instagram versions → v0 = OS share sheet. ([Meta](https://developers.facebook.com/docs/instagram-platform/sharing-to-stories), [Reels Android](https://developers.facebook.com/docs/android/sharing-to-reels-instagram))
- **Recording video on Android:** NatCorder is subscription-only now; paid alternatives exist (Marevo Video Capture, Vizario); own MediaCodec + MediaMuxer from a RenderTexture is the free path. ([NatCorder](https://npmjs.com/package/ai.natml.natcorder), [Marevo](https://assetstore.unity.com/packages/tools/video/video-capture-cross-platform-recorder-258491))
- **Generative AI fill:** offline only, in the author's Make media pipeline (`_4.4` §3, §5); never on device, never for the visitor (cost, accuracy, children).

### 2.3 Critical notes (what I reject or change)
- **Reject Unity Timeline as the format** (`WallLifeDocument.cs:10` says «scenes = Timeline assets»): not installed, not data, not usable by Compose. Fix the comment at domain close.
- **Reject one shader per part:** 4 overlapping transparent quads on one region = 4× fill; one uber shader = 1 draw per region.
- **Reject URP post-processing / Volume LUT:** it grades the camera feed (people, the room), not the wall. LUT runs inside `WallFxSurface` only.
- **Reject visitor-drawn regions and visitor timelines:** no consumer tool asks that of ordinary users; roles do it.
- **Reject «graffiti» as spray over the real tiles in AR before 20 Jan:** registration drift shows double lines (`study.md` F4); prove on the flat wall first.
- **Risk:** 3D LUT on GLES3 = 2D strip sampled twice (no `sampler3D` cost issue, but bilinear seam): test on the Mali tablet.
- **Risk:** SDF bake per region at load: ~1-3 ms per 256² mask on CPU; bake once per wall, cache in memory.

---

## 3. The model (U1-U5)

### 3.1 Data (one format, 3 layers)
```
Apps/<App>/Data/wall-life.json            (exists as class; no file yet)
  looks[]     { id, part, mode, knobs{…}, calm, reduced, still, cost, visitor:bool }   ← + mode, + visitor
  uses[]      { id, look, intensity, cue, when[], placement{ anchor, box, path, feather_cm } }   ← + feather_cm
  sequences[] { id, name, length_s, offer:"moment"|"animate"|"template", steps:[{use, at_s, for_s}] }   ← NEW (= Lab moments)
  roles_auto  [ { role:"window", look:"lanterns", cue:"time", when:["night"] } ]   ← NEW: recipes by role
Apps/<App>/Data/places/<id>.json › regions[] { key, type, knots, role }   (exists; + roles of U4)
Data/media/<home>.json › wl_lut_dusk (LUT strip), wl_flow_belem, wl_colour_1700, wl_mask_belem   (media records)
visitor profile › album.compositions[] { base:{wall|media:<id>, crop}, template|looks:[{look, strength}], stickers[], text, made_at }   ← NEW, Album domain, local only
```
- **Target resolution order:** `anchor` = `<place>:<shape key>` → that shape; `role:<r>` → every shape with that role; empty + no box → whole wall; `media:<id>` → the item.
- **Visitor composition = a use list with roles**, never coordinates: it replays on any wall that has the roles (also the Panorama after 20 Jan).

### 3.2 Effect catalogue (8 types, all = existing parts)

| # | Type (part · mode) | Wow on this wall | Unity | Cost | Visitor? |
|---|---|---|---|---|---|
| 1 | **Grade** (repaint · grade) | Dusk, Night, Engraving, Cobalt (`img/u2`) | LUT strip in `WallFxSurface` | S | ✅ filter |
| 2 | **Reveal** (repaint · reveal) | «Colour comes back», ink draws on, graffiti spray with a gold edge (`img/u1`) | progress vs (SDF + noise) + colour layer | S | ✅ template |
| 3 | **Flow** (flow) | Tejo runs, clouds drift (M1) | flow map, 2 phases | S-M | ✅ toggle |
| 4 | **Glow** (glow) | lanterns, windows, glaze glint sweep | additive mask + breathe curve | S | ✅ toggle |
| 5 | **Particles** (particles) | gulls, dust, chimney smoke, petals | `ParticleSystem`, emitter = region SDF / box, ≤ 60 | S-M | ✅ toggle |
| 6 | **Agent** (agent) | a ship crosses on a `path` shape | sprite on polyline (no Splines) | M | template only |
| 7 | **Clip** (video) | a living tile (AI clip, offline) | `VideoPlayer`, 1 at a time | S offline | ❌ |
| 8 | **Shake / crack** (repaint · crack + flat-wall shake) | 1755 | crack mask by progress; shake flat only (`study.md` §2.2) | M | ❌ |
| later | layers (2.5D depth), flat (PSD rig), hinged | parallax, curtain, shutters | needs packages (D2) | L | ❌ |

- **Item effects** reuse 1-5 on the item's RenderTexture (`study.md` D1); 3D items = their own clips (U9).
- **Simulations** (quake, the city through time `_4.5` E3) = sequences of these types, never a new type.

![reveal](img/u1_reveal_strip.jpg)

*Animated:* `img/u1_reveal.gif` (2.4 s, recommended preset «Bring the colour back»).

![filters](img/u2_filters.jpg)

### 3.3 Region roles (U4)

![roles](img/u4_region_roles.jpg)

- **Roles v1:** `outline` (exists), `building`, `window`, `sky`, `river`, `path`, `figure`.
- **Recipes by role** (`roles_auto`) = the developer's «one click fills the wall»; the visitor's toggles switch recipes on/off.
- **Precision ladder:** box + feather (today) → `WallShape` SDF (U3) → painted PNG mask (organic edges only).

---

## 4. The 6 dimensions (only what `study.md` §3 doesn't say)

| Dimension | Addition |
|---|---|
| **Design + kit** | Compose needs **1 new kit L5 skeleton** «maker page» (full-bleed stage + bottom glass sheet with a segmented tab row + a thumbnail carousel + strength slider + CTA, `img/u3`); new kit part **`TsThumbCarousel`** (filter/template thumbnails, selected ring = gold CTA ring) if `TsListRow`/gallery cells don't fit — check kit.md first. Motion presets: `reveal.brush` (2.4 s), `grade.crossfade` (0.6 s), `glow.breathe` (4 s) in the Effects library |
| **Code (one owner)** | `Wall/Runtime/WallLife/Templates/SurfaceTemplate` (owns `WallFxSurface`; parts repaint, flow, glow register to it), `ParticlesTemplate`, `AgentTemplate`, `ClipTemplate`; `Wall/Runtime/Rules/WallLife/SequenceRule` (pure: steps at t → uses on/off); `RegionMaskRule` (pure: `WallShape` → SDF bytes) + `RegionMaskCache`; `RoleTargetRule` (pure). Compose: Album domain `ComposePage` on the skeleton; export = `SurfaceTemplate` into a 1080×1920 RT → PNG → `SessionShare` |
| **Editor** | 5.2 Looks: + Mode, + Visitor ☐. 3.3.2 shapes: Role menu (U4). 3.1.5 On the wall: + «Recipes by role» table (role · look · cue · when · ▶). 6.3 Moments = sequences table (step · use · at · for · ▶), templates are moments with offer «template». No keyframes, no curves (follow skill `editor-rows`) |
| **Data** | §3.1. Migration: none (no `wall-life.json` file exists yet); Lab `moments.parts` → `sequences.steps` rename at U-WL-DATA |
| **Settings** | No new key. `wall.life` (on/off, finally read) × global `MotionLevel`: **Full** = all; **Calm** = grades and glows hold, reveals become 0.6 s fades, flow/particles/agents still, 1 loop max; **Reduced** = stills only, no shake, no particles; flashes ≤ 3/s always (`WallLifeFlashRule`). Compose preview follows the same; the export is always full (it's a file) |
| **Navigation** | Item › Animate = in-page list (MD-139, unchanged). Card/tab › Animate = gallery md-14 → ▶ → wall playing md-29 (dock). **Compose** = last level, its own page (path `compose/<base>`), entered from the item's Compose key, the playing dock's ✨ key, and Album; Back returns «as you left it» (`PathPage`). The wall's ambient life has no page |

![compose](img/u3_compose.jpg)

*Compose · study print (not decided): template/filter tab row, Dusk selected, strength, Azu sticker, credit line, share as photo. «Bring to life» tab = role toggles (River · Sky · Lanterns · Gulls).*

---

## 5. Phased plan (replaces `study.md` §7 order; ✚ = new or changed here)

| Phase | Round | Size | What | Mockup | By |
|---|---|---|---|---|---|
| **0 · before 20 Jan** | U-MD-ANIMATE-COLOR | S | as `study.md` | md-14 | ✅ |
| | U-WL-DATA ✚ | S | + `sequences[]`, `roles_auto`, `mode`, `visitor`, `feather_cm`; roles on LivingRoom shapes (sky, river, building, window); LUT strips as media | — | ✅ |
| | U-WL-STAGE ✚ | M | `SurfaceTemplate` + `WallFxSurface` (grade LUT, reveal, flow) + `RegionMaskRule` SDF + `RoleTargetRule`; flat wall, 4 looks, ms measured | M1 + `u1`, `u2` | ✅ (reveal = U7) |
| **1 · after tests** | U-WL-SEQ ✚ | M | `SequenceRule` + 6.3 sequences rows; the quake = a sequence (replaces U-WL-QUAKE's own player) | md-29 | ❌ |
| | U-WL-ITEM | M | as `study.md` (item RT, same shader) | md-08 | ❌ |
| | U-MD9b p2 | M | Animate gallery | md-14 | ❌ |
| | U-WL-EDITOR ✚ | M | + Role menu, Recipes by role, Mode/Visitor cells | — | ❌ |
| | U-WL-MORE | M | glow, particles, agent, clip | M2 | ❌ |
| **2 · Compose v0** | U-KIT-MAKER ✚ | M-L | maker skeleton + `TsThumbCarousel` on the App tab demo page | M3 (`u3` as base) | ❌ |
| | U-AL-COMPOSE-0 ✚ | M | templates + filters + toggles + stickers/text → PNG via `SessionShare`; compositions saved in Album | M3 | ❌ |
| **3 · Compose v1 + later** | U-AL-COMPOSE-1 | L | 6-10 s MP4 (own MediaCodec plugin vs paid recorder: decide then) + Stories intent (App ID in config) | M4 | ❌ |
| | flat / layers / hinged / 2.5D | L | packages (D2) | M5 | ❌ |

- **Panorama by 20 Jan:** nothing extra; roles make every recipe portable: tag the Panorama shapes' roles and the same `wall-life.json` uses replay there.
- **Mockups still to make:** M2 (lanterns, gulls, ship), M3 (Compose: start from `img/u3`, in the decided kit language), M4, M5. Use `design-study` skill and the App tab parts.
