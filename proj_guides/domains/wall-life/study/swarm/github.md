# Wall life · lane (e) GITHUB (swarm, 30 Dec 2026)

Lane (e) of the wall-life swarm (`__AI_Architect.md` §6b). Open-source code and tools that make the wall-life recipes faster or richer in Unity 6.3 URP on Android (GLES3, HDR off), and agent-friendly tools for making the imported assets of lane (b) `howto.md`.
**Method:** searched live today through the GitHub REST search API (`gh` is not installed on this PC; unauthenticated API, so no code search) + licence files read raw + 3 web checks. Stars and last push are from the API on 30 Dec 2026. Nothing was cloned; no Unity; no code changed.
**Verdicts:** **adopt** = take it (code into the kit or tool into the pipeline) · **try** = one spike/draft before deciding · **study** = read for technique, write our own · **skip**.
**Licence rule:** only MIT / Apache-2.0 / BSD / Unlicense / CC0 / Unity Companion for code we **ship**. ⚠ = copyleft or restricted: tool use outside the app only, never code in the build. «Tool» = runs outside, its output is ours (a texture, a .glb).
**Howto map:** each table says what it replaces or adds in lane (b) (F1-F14, §3 players, §4 pipeline).

---

## 0 · The short answer (judgement)

1. **Nothing here replaces the kit.** The best shader repos are small, permissive, and mostly *study material* for the 5 materials; the kit already has the stage. The gains are in **making the assets**: flipbooks, VAT, sprite crowds, cut-outs, depth layers.
2. **Five to adopt now:** `Cyanilux/BakeShader` (bake any Shader Graph to a flipbook, MIT) · `fuqunaga/VatBaker` or `codewriter-packages/Mesh-Animation` (VAT player, MIT) for whatever Blender/OpenVAT bakes · `sinanata/unity-3d-to-sprite-baker` (3D figure → sprite atlas, MIT) for F6 crowds · `ZhengPeng7/BiRefNet` (cut-outs, MIT) beside SAM 3 · **LitMotion** (MIT) if the kit ever needs a tween library (PrimeTween and DOTween are not open-licence).
3. **OpenVAT is GPL-3.0** (the Blender add-on) and its Unity repo has **no licence**: use the add-on as a tool (the baked textures are ours), but write our own VAT shader or take an MIT one (`VatBaker`, `Mesh-Animation`, `BillVAT`). Lane (b) F5 stays, with this correction.
4. **The «Rust Blender» claim** = **Sculta** (`wrong-nebula/sculta`, MIT, pure Rust, 1.2 MB, MCP). It is real but it is a **CAD/B-rep modeller for parts** (boxes, cuts, STEP/3MF/glb), **not** a Blender for animation, sims, fire, smoke or rendering. 42 k stars in 4 weeks (created 2 Dec 2026) is unusual; its own README warns of fake download sites. → skip for wall life (maybe props later). The useful Rust finds are **rust-blender-mcp** (Apache-2.0, drives *real* Blender, typed tools, transactions, renders, «30× faster tool calls») → **try** as a replacement for our current `blender` MCP, and **vork** (MIT/Apache, Rust VFX engine for agents, fire/smoke/fluids) → **skip here**: on Windows it needs a recent NVIDIA GPU and this PC has **Intel Iris Xe** (cloud is paid).
5. **Our current Blender MCP** (`ahujasid/mcp-for-blender`, ex blender-mcp) is now **GPL-3.0** — fine as a tool, never in the build.
6. **Image-to-3D: licence trap.** Hunyuan3D's licence **does not apply in the EU** (Portugal) → skip. Stable Fast 3D = Stability community licence (revenue cap). SAM 3 = SAM licence (custom). TRELLIS / TRELLIS.2 = **MIT** (and already on fal). Depth Anything V2: **Small = Apache-2.0, Base/Large = CC-BY-NC** → only Small for shipped outputs.

---

## 1 · URP mobile shaders (the kit's 5 materials, R1-R10) — study, rarely adopt
Replaces nothing; feeds the Superfície/Relevo/Luz/Fissura passes. All are Shader Graph/HLSL that must be checked for GLES3 + HDR off.
| Repo | ★ | Last push | Licence | What it gives us | Verdict |
|---|---|---|---|---|---|
| [Scrawk/Tiled-Directional-Flow](https://github.com/Scrawk/Tiled-Directional-Flow) | 133 | 2022-01 | MIT (file) | tiled directional flow (no flow-map pulsing) for R5 river/water F4 | **study** → better flow than 2-phase blend |
| [EricHu33/FFT-Flipbook-Water-Shader-Unity](https://github.com/EricHu33/FFT-Flipbook-Water-Shader-Unity) | 29 | 2023-04 | MIT | water from a baked flipbook (cheap on mobile) | study (F4) |
| [aniruddhahar/URP-WaterShaders](https://github.com/aniruddhahar/URP-WaterShaders) | 335 | 2023-03 | MIT | procedural water + caustics, URP | study (caustic glints, F4) |
| [RogelioKG/explain-waterbody](https://github.com/RogelioKG/explain-waterbody) | 1 | 2026-12 | MIT | Unity 6 URP stylized water, step-by-step | study |
| [daniel-ilett/dissolve-urp](https://github.com/daniel-ilett/dissolve-urp) | 81 | 2020-04 | MIT | dissolve with edge glow, Shader Graph | study (R2 reveal edge; we have it) |
| [ColinLeung-NiloCat/UnityURPToonLitShaderExample](https://github.com/ColinLeung-NiloCat/UnityURPToonLitShaderExample) | 7 927 | 2026-07 | MIT | the reference mobile toon lit shader | study (lit glTF pieces, painted look) |
| [ColinLeung-NiloCat/UnityURP-BillboardLensFlareShader](https://github.com/ColinLeung-NiloCat/UnityURP-BillboardLensFlareShader) | 502 | 2023-02 | MIT | quad lens-flare, no post, depth-tested | **try** for F1 halos (no Bloom, HDR off) |
| [ColinLeung-NiloCat/UnityURPUnlitScreenSpaceDecalShader](https://github.com/ColinLeung-NiloCat/UnityURPUnlitScreenSpaceDecalShader) | 1 358 | 2022-09 | MIT | unlit decal (needs depth texture) | skip (wall copy is a mesh; extra depth pass) |
| [ColinLeung-NiloCat/UnityURP-MobileDrawMeshInstancedIndirectExample](https://github.com/ColinLeung-NiloCat/UnityURP-MobileDrawMeshInstancedIndirectExample) | 1 715 | 2020-11 | MIT | 1 M instances on mobile (indirect) | study for F6 sprite crowd (needs compute → check GLES3.1) |
| [you-ri/LiliumToonGraph](https://github.com/you-ri/LiliumToonGraph) | 607 | 2026-11 | MIT | toon in Shader Graph, maintained | study |
| [Cyanilux/URP_ShaderGraphCustomLighting](https://github.com/Cyanilux/URP_ShaderGraphCustomLighting) | 791 | 2025-07 | MIT | custom-light sub-graphs (amber light on lit pieces) | **adopt** as reference sub-graphs |
| [Cyanilux/URP_WatercolourShaders](https://github.com/Cyanilux/URP_WatercolourShaders) | 225 | 2020-10 | MIT | watercolour look | study (R1 style takes) |
| [keijiro/KinoAqua](https://github.com/keijiro/KinoAqua) | 581 | 2026-12 | Unlicense | watercolour **post** effect, URP | try on Compose postcard only (post on full screen = cost) |
| [TxN/UnityURP_Kuwahara](https://github.com/TxN/UnityURP_Kuwahara) | 12 | 2024-06 | MIT | oil-paint Kuwahara render feature | try on a **plate** offline (R1 oil), not live |
| [ItsTanPI/2DURP-GodRays](https://github.com/ItsTanPI/2DURP-GodRays), [Ninedark9/Volumetric-Light-Shafts-](https://github.com/Ninedark9/Volumetric-Light-Shafts-), [nakatimat/URP-Volumetric-Clouds-Fog](https://github.com/nakatimat/URP-Volumetric-Clouds-Fog) | 19 / 4 / 0 | 2025-26 | MIT | post / ray-marched god rays | **skip** (screen-space or ray-march; howto F1 = tilted additive cards + dust) |
| [phi-lira/UniversalShaderExamples](https://github.com/phi-lira/UniversalShaderExamples) | 837 | 2020-12 | none | URP examples by a Unity dev | ⚠ no licence → study only |
| [bomul0327/Unity-Matcap-Generator](https://github.com/bomul0327/Unity-Matcap-Generator) | 25 | 2022-01 | Unlicense | makes matcap textures | try for the glaze look on glTF pieces (one texture, no lights) |
| [DeGGeD/ShaderStory](https://github.com/DeGGeD/ShaderStory) | 190 | 2026-12 | NOASSERTION | tutorial library (HLSL + Shader Graph) | study only |
| Parallax occlusion / depth-from-2D shaders | — | — | — | GitHub has almost nothing current for URP mobile (1 hit, NOASSERTION) | write our own (Relevo already does layers) |

## 2 · Flipbooks, particles, VFX authoring (F1 dust, F2 fire, F3 smoke, F12)
Adds: the **flipbook player** input (§3) and faster ways to make atlases.
| Repo | ★ | Last push | Licence | What it gives us | Verdict |
|---|---|---|---|---|---|
| [Cyanilux/BakeShader](https://github.com/Cyanilux/BakeShader) | 221 | 2024-03 | MIT | bakes any shader/Shader Graph to Texture2D/3D **or a flipbook** in the Editor | **adopt** (code-twin fire/smoke → baked atlas; mask & noise bakes) |
| [HarukiExplorer/TsubuNova](https://github.com/HarukiExplorer/TsubuNova) | 522 | 2026-12-30 | MIT | browser/offline VFX editor (particles + shaders), exports **transparent PNG flipbooks** and Unity packages; **MCP**; 88 ready 64-frame sheets | **try** (agent-made sparks/embers/magic; game-style look → pass through palette lock) |
| [Tuatara-VFX/TFlow](https://github.com/Tuatara-VFX/TFlow) | 9 | 2022-09 | none | motion-vector maps for flipbooks (smooth slow-mo with fewer frames) | ⚠ no licence → use the idea; motion vectors also come from Blender |
| [aki-null/UnityFlipbookMotionBlending](https://github.com/aki-null/UnityFlipbookMotionBlending) | 1 | 2024-06 | MIT | motion-vector flipbook blending shader | **try** (halves frames for fire/smoke = less texture memory) |
| [thnewlands/unity-surfaceshader-flipbook](https://github.com/thnewlands/unity-surfaceshader-flipbook) | 54 | 2017 | MIT | old built-in pipeline | skip |
| Unity VFX Graph samples | — | — | — | not on GLES3 (howto rule 4) | skip |
**Finding:** there is still **no open-source EmberGen**. Fire/smoke flipbooks = Blender Mantaflow (scripted) or TsubuNova (stylized) or EmberGen (paid), as howto F2 says.

## 3 · VAT — vertex animation textures (F5 level 2, F4b, F6b)
Adds the **Baked clip** player's VAT branch.
| Repo | ★ | Last push | Licence | What it gives us | Verdict |
|---|---|---|---|---|---|
| [sharpen3d/openvat](https://github.com/sharpen3d/openvat) | 299 | 2026-12-19 | ⚠ **GPL-3.0** | Blender 4.2/5.x add-on, v1.1.2: bakes Geometry Nodes, modifiers, **simulations** (rigid body, cloth, fluid) to VAT + `remap_info.json` with clips | **adopt as tool** (outside; outputs are ours) |
| [sharpen3d/openvat-unity](https://github.com/sharpen3d/openvat-unity) | 51 | 2025-08 | ⚠ **none** | the Unity URP Shader Graph decoder for OpenVAT | **skip the code** (no licence = no right to ship); copy the format, not the files |
| [fuqunaga/VatBaker](https://github.com/fuqunaga/VatBaker) | 312 | 2025-03 | MIT (file) | bakes VAT from AnimationClip + sample shaders | **adopt** as base for our VAT decoder |
| [codewriter-packages/Mesh-Animation](https://github.com/codewriter-packages/Mesh-Animation) | 537 | 2022-12 | MIT | GPU vertex animation library (VAT/morph), mobile-oriented | try (alternative decoder) |
| [billtruong003/BillVAT](https://github.com/billtruong003/BillVAT) | 0 | 2026-10 | MIT | Unity 6 / URP VAT bake + play «hundreds of meshes» | try (newest, Unity 6; tiny, verify) |
| [Gaxil/Unity-AlembicToVAT](https://github.com/Gaxil/Unity-AlembicToVAT) | 323 | 2024-08 | MIT | Alembic → VAT in the Editor (Alembic stays editor-only) | try if a sim arrives as Alembic |
| [keijiro/HdrpVatExample](https://github.com/keijiro/HdrpVatExample) | 952 | 2021-12 | Unlicense | Houdini VAT in Shader Graph (HDRP) | study (shader maths) |
| [Teeinn0730/AdvancedVAT](https://github.com/Teeinn0730/AdvancedVAT) | 0 | 2026-12-29 | ⚠ GPL-3.0 | Blender fluid/rigid/soft VAT + URP shader | skip (GPL, 0 ★) |
| [chenjd/Render-Crowd-Of-Animated-Characters](https://github.com/chenjd/Render-Crowd-Of-Animated-Characters) | 1 780 | 2024-12 | MIT | animation baker + instancing for crowds | study (F6b, after 20 Jan) |

## 4 · Fracture and destruction (F5)
| Repo | ★ | Last push | Licence | What it gives us | Verdict |
|---|---|---|---|---|---|
| [sinanata/unity-mesh-fracture](https://github.com/sinanata/unity-mesh-fracture) | 55 | 2026-07 | MIT | Unity 6 URP Voronoi fracture, watertight fragments, **pre-bake cache**, alpha-fade dissolve | **try** for runtime chips/relief pieces (R7, Compose) — level 2 collapses stay Blender-baked glTF |
| [dgreenheck/OpenFracture](https://github.com/dgreenheck/OpenFracture) | 1 151 | 2024-07 | MIT | mesh slice/fracture at runtime or in Editor | try (Editor-time pre-fracture of tile slabs) |
| Blender Cell Fracture + rigid body (built in) | — | — | GPL (tool) | the H2 path | keep (howto F5) |

## 5 · Crowds, figures, sprites (F6, F12)
Adds: the **Sprite crowd** player and the atlas makers.
| Repo | ★ | Last push | Licence | What it gives us | Verdict |
|---|---|---|---|---|---|
| [sinanata/unity-3d-to-sprite-baker](https://github.com/sinanata/unity-3d-to-sprite-baker) | 45 | 2026-07 | MIT | Unity 6 URP: bakes any animated 3D character to a sprite atlas | **adopt** (Mixamo/Quaternius walk cycles → azulejo sprites inside Unity; alternative to Blender renders) |
| [jaisurya-dev-art/rigby2d](https://github.com/jaisurya-dev-art/rigby2d) | 824 | 2026-12-30 | Apache-2.0 | open 2D skeletal editor; **AutoRig layered PSDs**, meshes, IK | **try** (figures cut from engravings → small loops, exported as frames) |
| [JaySpiffy/GameAssetStudio](https://github.com/JaySpiffy/GameAssetStudio) | 609 | 2026-12 | NOASSERTION | local AI 2D art, Wan 2.2 animation | skip (licence unclear) |
| [Shinao/Unity-GPU-Boids](https://github.com/Shinao/Unity-GPU-Boids) | 406 | 2018 | MIT | GPU boids (compute) | study (birds over the river; compute → GLES3.1 check) |
| [nvjob/nvjob-boids](https://github.com/nvjob/nvjob-boids) | 104 | 2023-04 | MIT | simple CPU flocks (birds, fish) | **try** for F6 birds/gulls (cheap, no compute) |
| AI sprite generators (spritebrew AGPL, PixelForge MIT, SpriteGenIA Apache) | ≤ 111 | 2026 | mixed | pixel-art oriented | skip (wrong style) |

## 6 · Depth, cut-outs, image-to-3D (F8 lift-out, H3 layers, F11 alpha)
Run outside (Python/ComfyUI/fal) unless marked Unity.
| Repo | ★ | Last push | Licence | What it gives us | Verdict |
|---|---|---|---|---|---|
| [DepthAnything/Depth-Anything-V2](https://github.com/DepthAnything/Depth-Anything-V2) | 9 448 | 2026-03 | code Apache; **Small Apache, Base/Large ⚠ CC-BY-NC** | the H3 depth step | **adopt Small only** |
| [ByteDance-Seed/Depth-Anything-3](https://github.com/ByteDance-Seed/Depth-Anything-3) | 6 904 | 2026-07 | Apache (code); check each model card | multi-view depth + pose, glb export | try (painted scene → better layer split); check weights licence first |
| [localai-org/depth-anything.cpp](https://github.com/localai-org/depth-anything.cpp) | 1 364 | 2026-09 | MIT | C++/ggml DA2+DA3, CPU (fits Iris Xe PC) | **try** (agents run depth without Python/CUDA) |
| [ashkonk/DepthAnythingSentis](https://github.com/ashkonk/DepthAnythingSentis), [julienkay/tools.doji.midas](https://github.com/julienkay/tools.doji.midas) | 0 / 65 | 2026 | MIT | on-device depth in Unity (Sentis/Inference Engine) | skip for now (we bake layers; on-device depth = later visitor photos) |
| [ZhengPeng7/BiRefNet](https://github.com/ZhengPeng7/BiRefNet) | 4 583 | 2026-12 | MIT | high-res cut-outs (figures, boats, statues) | **adopt** beside SAM 3 for clean alpha edges |
| [facebookresearch/sam3](https://github.com/facebookresearch/sam3) | 12 644 | 2026-12 | ⚠ SAM licence (custom) | promptable masks (already used on fal) | keep as tool; read the licence before shipping masks commercially |
| [WeChatCV/Wan-Alpha](https://github.com/WeChatCV/Wan-Alpha) | 428 | 2026-10 | MIT | text-to-video **with alpha** (CVPR 2026) | try (howto F11 2b: birds, flags, smoke with no wall behind) |
| [lllyasviel/LayerDiffuse](https://github.com/lllyasviel/LayerDiffuse) | 2 226 | 2024-06 | Apache-2.0 | transparent image generation | try for stickers/overlays (old SD base) |
| [microsoft/TRELLIS.2](https://github.com/microsoft/TRELLIS.2) | 14 229 | 2026-07 | MIT | image → textured 3D (already on fal $0.30) | **keep** (howto F8) |
| [Bingeljell/image-to-3dlab](https://github.com/Bingeljell/image-to-3dlab) «AssetFurnace» | 1 592 | 2026-12-29 | Apache-2.0 | picture → textured, retopo'd game asset pipeline | try (check which models inside and their licences) |
| [Tencent-Hunyuan/Hunyuan3D-2.1](https://github.com/Tencent-Hunyuan/Hunyuan3D-2.1) | 4 979 | 2026-12 | ⚠ licence **excludes the EU** | image → PBR 3D | **skip** (Portugal) |
| [Stability-AI/stable-fast-3d](https://github.com/Stability-AI/stable-fast-3d) | 2 069 | 2025-01 | ⚠ Stability community licence | fast image → mesh | skip (revenue-capped licence; TRELLIS.2 covers it) |

## 7 · AR anchoring on flat walls, portals, 360 (F10, placement)
| Repo | ★ | Last push | Licence | What it gives us | Verdict |
|---|---|---|---|---|---|
| [Unity-Technologies/arfoundation-samples](https://github.com/Unity-Technologies/arfoundation-samples) | 3 438 | 2026-09 | Unity Companion | image tracking, plane (vertical) detection, occlusion samples for AR Foundation 6 | **study** (we use Immersal + AR Foundation 6.3; copy patterns, Companion licence allows Unity-only use) |
| [craigkj312/unity-arkit-portal](https://github.com/craigkj312/unity-arkit-portal), [TheWiselyBearded/ARKit-Portals](https://github.com/TheWiselyBearded/ARKit-Portals) | 80 / 6 | 2017-18 | Apache / none | stencil portal into a 360 | study only (old; stencil mask idea for the Portal recipe) |
| 360 viewers / equirect shaders for Unity | ≤ 2 | — | — | nothing maintained on GitHub | write our own (an inverted sphere + equirect is a few lines; URP has Skybox/Panoramic) |
| [Oskars-glitch/overspray](https://github.com/Oskars-glitch/overspray), [reachlovneo/rekha](https://github.com/reachlovneo/rekha) | 1 | 2026-11/12 | none | AR spray / mural tracing on real walls (ARKit, Quest) | skip (no licence, not Unity Android) |
**Finding:** no open-source «AR mural» framework worth taking; the closest products (Kivicube, BrandXR in the developer's links) are closed. Our Immersal + kit stays ahead.

## 8 · UI motion (Lottie-free) and tweens
| Repo | ★ | Last push | Licence | What it gives us | Verdict |
|---|---|---|---|---|---|
| [annulusgames/LitMotion](https://github.com/annulusgames/LitMotion) | 2 389 | 2026-12 | MIT | zero-alloc tweens, fast | **adopt if** the kit needs a tween lib (check the kit's own motion first — rule: motion from the kit) |
| [Garume/MeatMotion](https://github.com/Garume/MeatMotion) | 155 | 2026-12 | MIT | seekable tweens for Unity 6.3+ (LitMotion API) | try (seekable = scrub a moment's timeline) |
| [KyryloKuzyk/PrimeTween](https://github.com/KyryloKuzyk/PrimeTween) | 2 048 | 2026-11 | ⚠ custom (free in binaries, redistribution only via its npm) | | skip (not an open licence) |
| [Demigiant/dotween](https://github.com/Demigiant/dotween) | 2 711 | 2026-12 | ⚠ custom (no modified redistribution) | | skip |
| [rive-app/rive-unity](https://github.com/rive-app/rive-unity) | 214 | 2026-12-30 | MIT | official Rive runtime | skip (howto rule 4: no extra renderer) |
| [gindemit/unity-rlottie](https://github.com/gindemit/unity-rlottie), [thorvg/thorvg.unity](https://github.com/thorvg/thorvg.unity) | 274 / 14 | 2026 | MIT | Lottie to texture | skip (same rule) |

## 9 · Agent-friendly creative tools and MCPs (making the assets)
| Repo | ★ | Last push | Licence | What it is really | Verdict |
|---|---|---|---|---|---|
| [CoplayDev/unity-mcp](https://github.com/CoplayDev/unity-mcp) | 17 207 | 2026-12-30 | MIT | the Unity MCP we already run (`UnityMCP`) | keep |
| [IvanMurzak/Unity-MCP](https://github.com/IvanMurzak/Unity-MCP), [CoderGamester/mcp-unity](https://github.com/CoderGamester/mcp-unity), [AnkleBreaker-Studio/unity-mcp-server](https://github.com/AnkleBreaker-Studio/unity-mcp-server) | 4 918 / 2 026 / 570 | 2026 | Apache / MIT / NOASSERTION | alternatives | skip (one owner, one Unity MCP) |
| [ahujasid/mcp-for-blender](https://github.com/ahujasid/mcp-for-blender) | 42 561 | 2026-12-29 | ⚠ **GPL-3.0** | our current `blender` MCP (renamed from blender-mcp) | keep as tool |
| [EL4CTEO/rust-blender-mcp](https://github.com/EL4CTEO/rust-blender-mcp) | 1 839 | 2026-12-23 | Apache-2.0 | Rust MCP driving **real Blender 4.2+**: 21 typed tools (model, UV, **bake, animate, render, export**), `batch` of 200 calls, one undo per change + rollback, renders multi-camera, image diff; measured vs mcp-for-blender on Windows 11: 19 ms vs 1 s start | **try** (one asset lane on Blender 5.2; keep the old MCP until it passes) |
| [arjun988/blender-skills](https://github.com/arjun988/blender-skills), [EL4CTEO/blender-skills](https://github.com/EL4CTEO/blender-skills) | 10 336 / 8 424 | 2026-12 | MIT | Agent Skills for Blender workflows (Claude Code) | try (read their sim/bake/render skills; copy what fits into our hero scripts) |
| [wrong-nebula/sculta](https://github.com/wrong-nebula/sculta) | 42 200 | 2026-12-29 | MIT (web listings said GPL earlier) | **the «Rust Blender»**: pure-Rust B-rep/mesh **CAD modeller** for agents, MCP, glb/usdz/step; self-benchmark 95.5 % vs 79.1 % pass vs Blender Python. No sims, no fire/smoke, no painterly render. Created 2 Dec 2026 — star count unusual | **skip** for wall life (props only, later) |
| wrong-nebula family: [bonedry](https://github.com/wrong-nebula/bonedry) (rigging/procedural animation, MIT), [jolteon](https://github.com/wrong-nebula/jolteon) (headless renderer, MIT), [hullyeah](https://github.com/wrong-nebula/hullyeah) (decimate/UV/LOD, NOASSERTION) | 273 / 351 / 185 | 2026-12 | mixed | headless Rust pieces | skip (young; Blender covers it) |
| [voyager-so/vork](https://github.com/voyager-so/vork) | 2 914 | 2026-12-30 | MIT or Apache-2.0 | Rust/Vulkan/Metal 3D + VFX + motion engine for agents (fluids, fire, smoke, rigid bodies, path tracing, glTF/USD in); claims faster than EEVEE | **skip now**: Windows needs a recent NVIDIA GPU, this PC = Intel Iris Xe; cloud is paid. Revisit if a GPU arrives |
| [ppmpreetham/BUI](https://github.com/ppmpreetham/BUI) | 2 992 | 2026-12 | ⚠ GPL-3.0 | Blender's UI toolkit split out | skip (not a 3D tool) |
| [heygen-com/hyperframes](https://github.com/heygen-com/hyperframes) | 116 655 | 2026-12-30 | Apache-2.0 | agent video editor (HTML → video) | try for the way-3 1755 film rough cuts (F13) |
| [b-editor/beutl](https://github.com/b-editor/beutl) | 1 268 | 2026-12-30 | MIT | motion-graphics/compositing, humans + agents on one timeline | try (F13 titles, then&now film) |
| [kajisho5/ffmpeg-skill](https://github.com/kajisho5/ffmpeg-skill) | 19 231 | 2026-12-30 | NOASSERTION | FFmpeg skill for agents | study (we already script FFmpeg: stacked alpha) |
| [artokun/comfyui-mcp](https://github.com/artokun/comfyui-mcp) | 1 062 | 2026-12-29 | MIT | MCP for local ComfyUI | skip now (Iris Xe can't run ComfyUI models well; fal covers it) |
| [scenario-labs/skills](https://github.com/scenario-labs/skills) | 6 213 | 2026-12-30 | MIT | skills for the Scenario MCP (paid service) | skip (not held) |
| [agmmnn/awesome-blender](https://github.com/agmmnn/awesome-blender) | 8 242 | 2026-12-29 | CC0 | curated list incl. AI/MCP tools | read when choosing add-ons |
| [kajisho5/blender-skill](https://github.com/kajisho5/blender-skill) | 6 | 2026-12-27 | MIT | headless Blender inspect/convert/optimize/render skill | study |
| [TimvanScherpenzeel/texture-compressor](https://github.com/TimvanScherpenzeel/texture-compressor) | 204 | 2022 | MIT | ASTC/ETC to KTX CLI | skip (Unity compresses on import) |

## 10 · Godot / three.js / web — only if they export assets
- **TsubuNova** (§2) is the one web tool that exports usable Unity assets/flipbooks → try.
- [antzGames/OpenVAT-for-Godot](https://github.com/antzGames/OpenVAT-for-Godot) (MIT, 126 ★) and [HK416/bevy_open_vat](https://github.com/HK416/bevy_open_vat) (Apache, 21 ★): **permissive OpenVAT decoders** → read them to write our MIT-clean Unity decoder of the OpenVAT format.
- three.js/2.5D parallax repos (depth-parallax, SceneShift, banana-3d-studio): browser demos, ≤ 1 ★ → skip (the Lab already does 2.5D).

---

## 11 · What changes in `howto.md` (for the domain lead)
1. F5/F4b/F6b VAT: OpenVAT add-on as a **tool only** (GPL); the Unity decoder = ours, based on `fuqunaga/VatBaker` (MIT) + the format read from the MIT Godot/Apache Bevy decoders; never copy `openvat-unity` (no licence).
2. F2/F3: add `Cyanilux/BakeShader` (code-twin → atlas) and motion-vector blending (`aki-null`, MIT) to cut frames; TsubuNova for stylized sparks/embers.
3. F6: add `unity-3d-to-sprite-baker` (MIT) as the in-Unity route for 3D-figure sprite atlases; `rigby2d` for engraving cut-outs; `nvjob-boids` for birds.
4. F8/H3: Depth Anything **V2 Small only** (others NC); `depth-anything.cpp` runs on this CPU; BiRefNet for edges; **Hunyuan3D excluded (EU)**.
5. F11 2b: Wan-Alpha is **MIT** (confirmed) → alpha clips are allowed.
6. Tools: try `rust-blender-mcp` in place of the GPL `mcp-for-blender`; the «Rust Blender» (Sculta) is a CAD modeller, not useful for wall life; vork needs NVIDIA.
7. Developer outside: nothing to buy. Optional: install `rust-blender-mcp` (npm/crates) when the lead says so; no keys needed.

## Sources
GitHub REST API search + repo metadata, 30 Dec 2026 (stars, `pushed_at`, `license.spdx_id`); LICENSE files read raw for: arfoundation-samples, Tiled-Directional-Flow, PrimeTween, DOTween, VatBaker, Hunyuan3D-2.1, sam3, stable-fast-3d, image-to-3dlab, vork; READMEs read for: sculta, vork, rust-blender-mcp, TsubuNova, openvat, unity-mesh-fracture, Depth-Anything-V2 (licence section), Depth-Anything-3.
Web: [Sculta on AlternativeTo](https://alternativeto.net/software/sculta/about/) · [Astana Hub: Sculta vs Blender Rust CLI](https://astanahub.com/en/blog/blender-rust-cli-vs-sculta-kakoi-instrument-dlia-ii-agentov-luchshe) · [ai-tldr: Sculta](https://ai-tldr.dev/tools/sculta/) · [livedoor news: Sculta](https://news.livedoor.com/article/detail/33166172/).
Not done: GitHub **code** search (needs a logged-in `gh`; installing `gh` + `gh auth login` is a 2-minute developer task if a later lane needs it).
