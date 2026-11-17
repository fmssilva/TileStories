# R2 — Video and animation for TileStories: models, runtimes, provenance and a production pipeline

Research date: 17 November 2026. Web search and page fetches only. Nothing was generated and no credits were spent.

**How claims are marked**
- No mark: taken from a primary page (vendor docs, leaderboard, official terms) cited in the Sources section.
- **(secondary)**: from a blog, reseller or aggregator. These sources often disagree with each other, so check the vendor page before budgeting.
- **[guess]**: my own estimate, arithmetic or design proposal. It is not a sourced fact.
- **⚠ LICENCE TRAP**: a term that could block or complicate shipping in a commercial app from Portugal (EU).

---

## 0. Executive summary

1. **Most of the animation does not need AI video.** Water shimmer, drifting clouds, glints on glaze, a ship bobbing and a flag waving can be shader work on the tile photo: UV scroll, flow maps, per-tile masks, small flipbooks. It costs about 0 MB of video, plays on any phone and loops perfectly. Keep AI video for scenes where things truly move: people walking, ships sailing, a lost palace rising, period vignettes. [guess, design proposal]
2. **The state of the art in November 2026 for image-to-video.** The Arena image-to-video board (8 Nov 2026) ranks Google **Gemini Omni 1.2 Flash** first, **Seedance 2.5** second, **MiniMax H3** third, then Omni 1.1, Wan 3.0 and Seedance 2.0. **Kling 3.0 Pro** is 21st, Veo 3.1 is 15th, and Runway, Luma and Pika rank far lower. Gemini Omni 1.2 Flash went GA on 5 Nov 2026 at about **$0.07/s at 720p** and **$0.104/s at 1080p**. It is the best value for TileStories.
3. **Two models have shut down.** The **Sora 2 API shut down on 24 Sep 2026**. The **Veo 3.1 preview models were removed from the Gemini API on 22 Oct 2026**: Veo now runs GA on Google Cloud, and the Gemini API path is Omni Flash. Do not build on either.
4. **Loops: generate the motion freely, then close the loop in post.** Use ping-pong or a short crossfade done with ffmpeg. A first-frame-equals-last-frame request loops well only because it suppresses motion. **Luma Ray** is the only model with a native `loop: true` flag (minimum 5 s).
5. **Keeping the tile grid is the azulejo-specific problem.** No model guarantees fixed grout lines. Recommended fix [guess, design proposal]:
   - animate the painted image;
   - re-composite a **static grout and glaze layer** on top in the shader;
   - **lock the colours to the cobalt and white palette** with a LUT.

   The grid then cannot swim, whatever the model does.
6. **Open models and EU licences.** **Wan 2.2 (Apache 2.0)** is the clean open model. Its sibling **Wan VACE** accepts masks, which suits per-tile motion. ⚠ **MiniMax H3** and **HunyuanVideo** open weights **exclude the EU** under their own licences, so they are unusable from Portugal. ⚠ **LTX-2.x** is free only under $10M revenue.
7. **Image models for preparing frames.** OpenAI **GPT Image 2.5 Sunburst** tops the image-edit Arena (12 Nov 2026). **Nano Banana Pro / 2.1** is strong at multi-reference composition and restoration, and stamps SynthID on every output. **FLUX 3 Image** combines up to 10 references, and its open "Klein" variant can be fine-tuned on an azulejo style. **Ideogram 4.5** handles inscriptions.
8. **MCP access.** Hosted MCP servers now exist for **fal, Replicate, Runway, BFL, Krea, Higgsfield, OpenArt, Magnific (ex-Freepik), Ideogram and ElevenLabs**, so Claude can drive generation end to end. **The ElevenLabs MCP already in this session** reaches about 55 video models (Omni 1.2, Veo 3.1, Kling 2.5–4.0, Seedance 2.0/2.5 with edit and extend, FLUX 3, Wan, MiniMax H3, LTX 2, Runway Gen-4.5/Aleph 2), about 33 image models, SFX with a **loop** flag, music and a timeline composer. It has an `estimate_only` cost preview. It currently **needs re-authorisation** (`/mcp`) before use.
9. **Unity delivery.** H.264 MP4 is the only universally hardware-decoded format. Unity's VideoPlayer carries alpha only via **VP8 WebM** (software-decoded, needs transcode on Android) or **ProRes 4444**, and does not support **HEVC-with-alpha**. Recommended [guess, verify on device]: **H.264 "stacked alpha"** (colour on top, matte below, one shader) for both the Unity app and the web Lab, so one asset works everywhere. **Rive** has a Unity runtime but **no UI Toolkit support yet**. Lottie has no official Unity runtime.
10. **Disclosure is now law, not etiquette.** **EU AI Act Art. 50 applies from 2 Aug 2026.** A realistic reconstruction of a real Lisbon place or event is the kind of "deep fake" that deployers must disclose. The final EU Code of Practice (10 Jun 2026) provides an "AI GENERATED" icon. Plan:
    - a visible "AI reconstruction" badge on every clip;
    - a "what is sourced vs. imagined" note;
    - a **C2PA manifest** on each file.
11. **Sound.** ElevenLabs SFX (paid plan) is fine for commercial use, and its SFX node can render seamless loops.
    - ⚠ **Eleven Music.** Free to Pro plans are "individual use only". The rights table excludes film, TV, radio and "Studio Games", and an interactive monetised app could be read as one. Get Scale, Business or Enterprise and ask for written confirmation.
    - ⚠ **Suno.** Free output is non-commercial, downloads are capped, and UMG and Sony litigation is still open.
    - ⚠ **Udio.** No downloads at all since Oct 2025. Do not use it.
12. **Budget [guess]** (prices from the cited sources, multiplied by take counts I assumed):

    | Use | Cost per approved clip |
    |---|---|
    | Living-tile loop | about $2–4 |
    | Wall-square scene | about $5–12 |
    | Lost-building reconstruction | about $10–20, plus historian time |
    | Card cinemagraph | about $1–2 |
    | 15 s story clip with sound | about $10–30 |

    300 clips of mixed types come to **about $1.5k–4k** of generation, before human review time.

**Top recommendation.**
- **Default generator:** Gemini Omni 1.2 Flash (cheap, #1, first and last frame, 15 s, extend to 30 s).
- **Second model:** Seedance 2.5, for long, reference-heavy story clips.
- **Option:** Kling 3.0 / 4.0 for multi-shot scenes.
- **Masked per-tile motion:** Wan 2.2 / VACE (Apache).
- **Frame preparation:** GPT Image 2.5 Sunburst or Nano Banana Pro.

Drive all of it from Claude through MCP (ElevenLabs now, fal or Replicate for the open models). Loop and encode with ffmpeg as H.264 stacked-alpha. Ship as RenderTextures on AR quads and UI Toolkit cards. Label every clip, with a C2PA manifest and a sources note.

---

## 1. AI video models (November 2026)

### 1.1 Leaderboard snapshot

The Arena image-to-video leaderboard, last updated 8 Nov 2026, ranks blind human votes:

| Rank | Model | Org | Licence |
|---|---|---|---|
| 1 | Gemini Omni 1.2 Flash (preliminary) | Google | proprietary |
| 2 | Seedance 2.5 (720p) | ByteDance | proprietary |
| 3 | MiniMax H3 | MiniMax | open (H3 community licence) |
| 4 | Gemini Omni 1.1 Flash | Google | proprietary |
| 5 | Wan 3.0 | Alibaba | proprietary |
| 6 | Seedance 2.0 | ByteDance | proprietary |
| 7 | SkyReels V4 | Skywork | proprietary |
| 10 | Grok Imagine Video 1.5 | SpaceXAI | proprietary |
| 11 | FLUX 3 Video | Black Forest Labs | proprietary |
| 13 | Wan 2.7 | Alibaba | proprietary |
| 15 | Veo 3.1 (audio) | Google | proprietary |
| 20 | Vidu Q3 Pro | Shengshu | proprietary |
| 21 | Kling 3.0 Pro | KlingAI | proprietary |
| 27 | PixVerse V5.6 | PixVerse | proprietary |
| 31 | Hailuo 2.3 | MiniMax | proprietary |
| 39 | Luma Ray3 | Luma | proprietary |
| 42 | HunyuanVideo 1.5 | Tencent | open (Tencent licence) |
| 45 | Wan 2.2 A14B | Alibaba | **open, Apache 2.0** |
| 47 | LTX-2 19B | Lightricks | open (LTX community licence) |
| 49 | Runway Gen-4 Turbo | Runway | proprietary |
| 50 | Pika 2.2 | Pika | proprietary |

Kling 4.0 (mid-Oct 2026, beta), Runway Gen-4.5 and Luma Ray 3.2 are not yet ranked on that board. The ranking measures general realism. None of the sources found tests **stylised painted or tile artwork**. Expect to run a small head-to-head on 3–4 TileStories panels before committing. [guess]

### 1.2 Model-by-model table

Prices are per generated second, API, without audio unless stated. The main source is OpenRouter's image-to-video comparison (updated 15 Oct 2026), cross-checked with vendor pages where available.

| Model | First frame / last frame | Native loop | Length | Max res | $/s (approx.) | API | Commercial / licence notes |
|---|---|---|---|---|---|---|---|
| **Gemini Omni 1.2 Flash** (GA 5 Nov 2026) | first + last; up to 6 reference images; conversational edit and extend | no | 3–15 s, extend to 30 s | 360p/720p native; 1080p/4K upscaled | 0.023 (360p) · **0.07 (720p)** · 0.104 (1080p) · 0.209 (4K) | Gemini API (Interactions API), Google Cloud, ElevenLabs MCP | SynthID on every video. ⚠ Editing or extending **uploaded** videos is **not available in the EEA, CH or UK**. No free tier. |
| **Veo 3.1** std / Fast / Lite | first + last | no | 4/6/8 s | 4K (Lite: 1080p) | 0.40 / 0.10 / 0.05 at 720p (Gemini price list, secondary); OpenRouter 0.20–0.60 / 0.08–0.30 / 0.03–0.08 | ⚠ Preview IDs **shut down on the Gemini API on 22 Oct 2026**; GA Veo on Google Cloud; OpenRouter; ElevenLabs MCP | Google does not claim ownership of outputs (secondary). ⚠ Pre-GA terms bar commercial use (secondary), so use GA endpoints only. |
| **Seedance 2.5** (ByteDance, Jul 2026) | first + last; up to 10 image/video/audio references; edit and extend variants | no | 4–30 s | 480p/720p on OpenRouter (4K "rolling out" per ElevenLabs guide) | from 0.103 (480p); about 0.23 at 720p (secondary: $1.156 per 5 s) | BytePlus ModelArk, OpenRouter, fal-type resellers, ElevenLabs MCP | Commercial terms via BytePlus were not found. ⚠ Check before shipping. |
| **Seedance 2.0 / Fast / Mini** | first + last | no | 4–15 s | 4K (Fast/Mini 720p) | from 0.067 / 0.040 / 0.034 (480p) | as above | as above |
| **Kling 3.0 Pro / Std** | first + last; Elements (multi-angle references); multi-shot up to 6 angles | no | 3–15 s | 720p on OpenRouter (4K/60 fps on Kling's own platform per ElevenLabs guide) | 0.112 Pro / 0.084 Std (no audio) | Kling API, OpenRouter, fal, ElevenLabs MCP | ⚠ Free tier non-commercial. Paid tiers commercial (secondary). Kling takes a broad licence to your content (secondary). |
| **Kling 4.0** (beta, about 15 Oct 2026) | start + end frame, or up to 10 reference images, 5 reference videos and 7 elements; up to 10 keyframes (secondary) | no | 3–30 s | 720p/1080p (4K claimed, secondary) | not published | ElevenLabs MCP (beta); Kuaishou API status unclear | Beta. ⚠ Beta features are often outside indemnities. |
| **MiniMax H3 / Hailuo 3** (Jul 2026) | first **or** last (0–2 frames); references up to 9 images | no | 4–15 s | 2K | 0.13 (2K); H3-Max 0.05–0.08 | MiniMax API, OpenRouter, ElevenLabs MCP | ⚠ Open weights' community licence **excludes EU, UK, US and South Korea**, requires "MiniMax H3" attribution in commercial products, and needs authorisation over $20M revenue. Using the hosted API is a separate contract; check it. |
| **Wan 3.0** (Alibaba, proprietary) | first only | no | 2–30 s | 1080p | 0.05 (480p) – 0.20 (1080p) | Alibaba Model Studio, OpenRouter | API terms. |
| **Wan 2.7** | first + last | no | 2–10 s | 1080p | 0.10 | as above | — |
| **Wan 2.2 A14B / 5B** (open) | first + last via `wan2.2-kf2v`; **Wan VACE takes masks** | no | about 5 s (81–121 frames) | 720p | self-host GPU, or a few cents/s on fal/Replicate (secondary) | weights; fal; Replicate | **Apache 2.0: no field, revenue or territory limits.** The cleanest licence. |
| **FLUX 3 Video** (BFL) | first + last | no | 5–20 s, with audio | 4K | 0.17 (720p) – 0.41 (4K) | BFL API/MCP, OpenRouter, ElevenLabs MCP | Proprietary. Early access since Jul 2026. |
| **Runway Gen-4.5** | first only | no | 2–10 s | 720p | 0.12 (12 credits/s at $0.01) | Runway API; **Runway MCP**; ElevenLabs MCP | Runway output has no audio. Runway may use inputs and outputs for training (secondary). |
| **Runway Aleph 2.0** (video-to-video edit) | n/a, edits an existing clip | no | follows source | — | 28 credits/s (≈ $0.28/s) | as above | Good for restyling a 3D blockout into "painted tile" style. [guess] |
| **Luma Ray 3.2** | multi-keyframe, up to 16 per clip | **yes, `loop: true`** (5 or 10 s; cannot combine with end image) | 5/10 s | 1080p (HDR option) | unclear; credit-based, from $4 per 1,200 credits (secondary) | Luma API | Only native loop flag found in the market. |
| **PixVerse V6** | first + last | not documented | — | 1080p | 0.025–0.15 depending on reseller (secondary) | PixVerse API, resellers | — |
| **Grok Imagine Video 1.5** | first only | no | 1–15 s | 1080p | 0.08–0.25 | xAI, OpenRouter | — |
| **LTX-2.5** (Lightricks, open, Aug 2026) | first frame; LTX-2.5-fast first + last | no | up to 20 s (720/1080p) or 10 s at 4K | 4K | self-host; ElevenLabs MCP (LTX 2 Pro/Fast/Retake) | weights | ⚠ Free only below **$10M** annual revenue. Outputs may not train other models. |
| **HunyuanVideo 1.5** (open) | first | no | — | — | self-host | weights | ⚠ **Licence excludes the EU, UK and South Korea.** Not usable from Portugal. |
| **Kandinsky 6.0 Video** (open, 6 Oct 2026) | — | no | — | — | self-host | weights | MIT (secondary, unverified). |
| **Vidu Q3 Pro** | — | — | — | — | pricing not found | Shengshu API | Ranked #20. Not investigated further. |
| **Pika 2.2** | — | — | — | — | no 2026 API information found | — | Ranked last (#50). Not recommended. |
| **Sora 2 / 2 Pro** | — | — | — | — | historical: 0.10 / 0.30–0.70 | ⚠ **API shut down 24 Sep 2026** | Do not use. |

### 1.3 Quality for animating a still artwork (painted style plus tile grid)

What the evidence says:
- **Anchoring both ends cuts drift by an order of magnitude.** In a September 2026 test, the same still given as first and last frame showed region "churn" of about 2–3, against 17–34 with first-frame-only. The test compared Wan 2.2 kf2v with Wan 2.6 i2v; Veo 3.1 Lite gave a drift of 2.5 against 29.3. The catch is that it also suppresses motion.
- **Prompt wording barely matters for motion amount.** It shifted motion by −28% to +10%. What constrains the result is anchoring the frames.
- **Video models drift towards photo-realism**, re-render textures and let fine regular patterns "swim". Grout lines, crackle glaze and the hand-painted brushwork of cobalt on tin-white are exactly that kind of pattern. This is my reading of the general evidence on temporal stability, not a tested result on azulejos. **[guess, test first]**

Recommended technique for TileStories [guess, design proposal; each step has a named Unity path]:
1. **Rectify** the wall photo to a flat orthographic panel with an OpenCV homography. Do this deterministically, not with AI.
2. **Separate layers.**
   - (a) A *painting layer*: the image with grout lines in-painted away. GPT Image 2.5 Sunburst or Nano Banana does this, or a simple morphological fill.
   - (b) A *grid layer*: a grout-line mask plus a glaze highlight or normal map made from the photo.
3. **Animate only the painting layer** with image-to-video, or with **Wan VACE using a mask** so only chosen tiles or figures move.
4. **Re-composite in the shader:** `final = lerp(original, animated, motionMask) × groutMask + glazeSpecular`. Grout and glaze are static textures, so the grid never moves.
5. **Palette-lock** with a 3D LUT or a nearest-colour quantise to the panel's own 4–6 colours (cobalt shades, manganese, yellow ochre, tin white). This removes AI colour drift and keeps the "painted" look.

The same compositing runs in the web Lab as a WebGL shader over the same textures, which keeps the Lab Unity-buildable.

### 1.4 Control features

| Feature | Where it exists (Nov 2026) |
|---|---|
| **First + last frame** | Omni 1.2, Veo 3.1 (all tiers), Seedance 1.5–2.5, Kling 3.0/O1/4.0, Hailuo 3, Wan 2.7 and 2.2-kf2v, FLUX 3 Video, LTX-2.5-fast, PixVerse V6. **First only** (a second image is silently ignored): Wan 3.0, Runway Gen-4.5, Hailuo 2.3, Kling 2.6, Grok. |
| **Multi-keyframe** | Luma Ray 3.2 (up to 16); Kling 4.0 (up to 10, secondary). |
| **Native loop** | Luma Ray only (`loop: true`, at least 5 s). Everyone else: close the loop in post. |
| **Motion brush / region masks** | Mostly web-UI only. Kling's API exposes it only on v1/v1.5. **Wan VACE is the mask-native API model** (fal, Replicate). Kling and Runway "motion control" transfer motion from a reference video. |
| **Camera control** | Prompt-level everywhere ("locked-off camera", "slow push-in"). Kling and Seedance follow cinematic terms well, per their model guides. For an AR wall overlay, always ask for a **locked camera**: the phone supplies the parallax. [guess] |
| **Edit an existing clip** | Runway Aleph 2, Kling 4.0 / O3 Edit, Seedance 2.5 Edit, FLUX 3 Edit, LTX Retake, Omni 1.2 conversational edit. ⚠ Omni's upload edit is blocked in the EEA. |
| **Extend** | Omni 1.2 (+3–10 s steps to 30 s), Seedance 2.5 Extend. |

**Loop recipe** (from the September 2026 measurements):
- Seam error with no treatment: 25.6.
- Model keyframe loop: 2.9.
- Local crossfade: 2.7.
- **Ping-pong: 1.3.**

Generate natural motion, then ping-pong or crossfade with ffmpeg, which is free. Ping-pong suits water, smoke, flags and swaying figures. Crossfade suits one-directional motion such as clouds or ships, combined with a matched start and end.

---

## 2. Image models for preparing frames

| Model | Image-edit Arena (12 Nov 2026) | Best TileStories use | Notes |
|---|---|---|---|
| **GPT Image 2.5 Sunburst / Flare** (OpenAI, 8 Sep 2026); 2.6 also listed | #1 / #2 (2.6 Sunburst #3) | Precise local edits: in-paint grout lines, remove glare, scaffolding and graffiti from wall photos; consistent successive edits. | Same price list as gpt-image-2 (secondary: $30 per 1M image output tokens). Up to 10 reference images (ElevenLabs guide). |
| **Nano Banana 2.1 / Nano Banana Pro** (Gemini 3 Pro Image) | #9 / #16 | Multi-reference composition (e.g. "the Paço da Ribeira as shown in this tile panel, seen from today's camera position"); **photo restoration and colourisation**; character consistency for the guide mascot. | **SynthID on every output**, and C2PA in the Gemini app. Good for disclosure, but it marks restored archive photos as AI-edited. |
| **FLUX 3 Image** (BFL API, Oct 2026) / **FLUX 3 Image Klein** (open weights, 15 Oct 2026) | not in top 20 | Native 2K/4K. Combines up to 10 references. **Klein can be LoRA-fine-tuned on TileStories' own azulejo photos**: the strongest route to one art direction across hundreds of frames. | ⚠ Klein is under the "FLUX Kommunity" licence (secondary: free under $5M revenue; paid tiers above). Read the licence text. |
| **Seedream 5.5** (ByteDance) | 5.0 Pro #14 | Multi-round edits that keep the rest intact; transparent backgrounds; up to 4K. | — |
| **Ideogram 4.5** | — | Inscriptions, cartouches and captions *inside* a tile image. | Has its own MCP. |
| **Krea 3** | #11 (Ultra) | Art-directed looks, style exploration. | — |
| **Topaz Image / Video Upscale** | — | Upscale 720p AI output to 1080p for the cards; sharpen old scans. | In the ElevenLabs MCP. |

**Restoring, extending and colourising historic images** [guess, practice notes]:
- **Restoring missing tiles (lacunae).** Conservation ethics (the principle of distinguishable infill) applies to digital work too. Show AI-filled tiles as distinguishable, for example with a toggle "show restored tiles" or a subtle outline.
- **Extending (outpainting)** a panel to fill a 9:16 or 16:9 frame invents content. Label it and keep it plausible: repeated border patterns are safe, invented figures are not.
- **Colourising** black-and-white photographs: colour is a hypothesis. Say so ("colours are imagined"), unless backed by a written source.
- **Perspective rectification** should be geometric (OpenCV), never generative, so that measurement and tracking images stay faithful.

---

## 3. Platforms, aggregators and MCP servers

### 3.1 Creative suites

| Platform | What it is | Models | Price entry (secondary) | Commercial use | MCP |
|---|---|---|---|---|---|
| **Higgsfield** | Creator suite with its own presets and workflows | 30+ image/video | from about $15–19/month | paid plans only | `https://mcp.higgsfield.ai/mcp` (OAuth; spends Higgsfield credits; no built-in cost quote) |
| **Krea** | Real-time and art-directed image/video | many; `list_models`, `get_model_schema` | free 100 units/day; Basic $9/month | Basic and up (secondary) | `https://api.krea.ai/mcp` (OAuth or token; **`preflight: true` returns a quote**) |
| **OpenArt** | Wide catalogue, "Smart Shot" | 16 image, 19 video | from $14/month | not confirmed | `https://mcp.openart.ai/mcp` (OAuth) |
| **Magnific** (Freepik rebranded 28 Apr 2026) | Suite plus stock, upscaler, voice and music | 30+ image/video (Kling, Seedance, Veo…) | Premium about $20/month | commercial AI licence from Premium (secondary) | `https://mcp.magnific.com` (236 tools including stock and 3D) |
| **Artlist** | Stock music/footage plus AI credits | "100+ models" (vendor claim) | AI Creator about $16/month; Max about $34/month (secondary) | not verified | Artlist MCP announced (vendor claim; no free tier) |

### 3.2 API aggregators

| Aggregator | Why use it | MCP |
|---|---|---|
| **fal.ai** | 1,000+ models, fastest access to new open models (Wan VACE, LTX, Kling, Seedance…); pay per run | **Official**: `claude mcp add --transport http --scope user fal https://mcp.fal.ai/mcp-relay`, then `/mcp` → Authenticate (OAuth). An older API-key form uses `https://mcp.fal.ai/mcp` with a Bearer header. Docs MCP at `https://docs.fal.ai/mcp`. |
| **Replicate** (owned by Cloudflare; deal announced Nov 2025, reported closed early 2026, API unchanged per secondary sources) | Open models and LoRA hosting; good for a **Wan 2.2 / FLUX Klein LoRA trained on TileStories tiles** | **Official** hosted `https://mcp.replicate.com/sse` (OAuth or API key; in the MCP Registry since Feb 2026). It is a thin, generic API bridge: `search_models`, `create_predictions`. |
| **OpenRouter** | Now sells video too: 26 image-to-video models with uniform pricing | not investigated |
| **Runway** | Its MCP also exposes Seedance 2.5, Kling 3.0, Veo 3.1, GPT Image 2 and Nano Banana Pro | `https://mcp.runwayml.com/mcp` (Pro $35/month or Max) |
| **Black Forest Labs** | FLUX images and FLUX 3 video | `https://mcp.bfl.ai` |
| **Ideogram** | Text in images | `https://mcp.ideogram.ai/mcp` |

⚠ **Memory note for this developer.** Register MCP servers with `--scope user`; local-scope servers never reach the VS Code chat. Open a new conversation to load them.

### 3.3 The ElevenLabs MCP already in this session

I inspected it read-only with `creative_get_flow_node_types` and `creative_get_model_guide`; nothing was generated. The account-usage call **failed for missing OAuth scopes**, and the server then asked for re-authentication. Run `/mcp` → elevenlabs → re-authenticate before any generation.

**What it can do for TileStories:**
- **Video generation**, with `start_frame`, `end_frame`, `reference_images`, `reference_video` and `reference_audios` input ports:
  - Veo 3.1 / Fast / Lite;
  - **Gemini Omni Flash 1.0 / 1.1 / 1.2, plus Extend**;
  - Kling 2.5 Turbo, 2.6 Pro (+ Motion Control), 3.0 Pro (+ Motion Control), O1/O3 (+ Edit), **4.0 (+ Edit)**;
  - **Seedance 1 Pro, 2.0 / Fast / Mini, 2.5 / Flash / Edit / Extend**;
  - FLUX 3 / Max / Edit; Wan 2.5 / 2.6; **MiniMax H3 / Max / Recast / Lipsync**; LTX 2 Pro / Fast / Retake / Audio-to-Video;
  - Runway Gen-4 Turbo, Gen-4.5, **Aleph 2.0**, Act-Two, Ruby;
  - Topaz video upscale; video background removal; lip-sync (Sync 3, Veed, OmniHuman 1.5, HeyGen Avatar 4, Creatify Aurora).
- **Common video parameters:** aspect 21:9, 16:9, 4:3, 1:1, 3:4 and 9:16; resolution 480p, 720p, 1080p and 4K; duration 4–30 s; `generate_audio`.
- **Image generation and editing:** Nano Banana 1 / 2 / 2 Lite / 2.1 / Pro, GPT Image 1.5 / 2 / 2.5 / 2.6 (Flare and Sunburst), FLUX.1 Kontext, FLUX.2 Pro, FLUX 3, Ideogram 4.5, Krea 2 / 3, Seedream 4–5.5, Recraft V4 / 4.1 (incl. vector), Runway Gen-4 Image, Wan 2.5 Image, Kling O1 Image, Topaz upscale, background removal. Resolution 1K, 2K or 4K; many aspect ratios.
- **Deterministic image editor** (`eleven_image_transform`): crop, resize, layers, masks and colour filters. Useful for batch rectifying and compositing without AI.
- **Audio:**
  - TTS: eleven_v3 and **eleven_v4**, plus voice design and voice changer.
  - **Sound effects v2:** 0.5–30 s, with a **`loop` flag for seamless loops**.
  - **Music v1 / v2 / v2.5:** 3–600 s, instrumental option.
  - **Video-to-music:** scores a clip to its pacing.
  - Audio effects: rooms, street, distance.
  - Dubbing and speech-to-text.
- **Composition node:** a timeline that mixes video, music, voice and SFX with ducking. It can output a finished story clip.
- **LLM nodes**, including Claude, inside flows; **brand kits**, which could store the TileStories palette and style references; **flows**, an editable canvas the developer can open.
- **`estimate_only: true`** prices a run before spending, so every automated batch can be quoted and approved first.
- ⚠ **Terms.** ElevenLabs image and video terms were updated 10 Apr 2026. Image & Video launched as a beta, and beta features are reported to be **excluded from indemnification** (secondary). Third-party model terms (Kling, Google) may also apply. Read them before shipping.

---

## 4. Non-AI and runtime animation that stays light on a phone

### 4.1 Rive and Lottie

- **Rive.**
  - **Unity runtime:** official, on the Asset Store and GitHub `rive-app/rive-unity`.
  - **Platforms:** Metal on iOS/macOS, OpenGL on Android, D3D11 and OpenGL on Windows, WebGL. Vulkan and D3D12 are planned.
  - **Jan 2026 update:** responsive layouts, data binding, vector and raster assets.
  - ⚠ **UI Toolkit: "Not yet, but we're working on it."** Options today are uGUI via the Rive Canvas Renderer, or rendering to a RenderTexture on a mesh. Workaround [guess, verify]: render Rive into a RenderTexture and show it as a UI Toolkit `VisualElement` background.
  - **Best for:** the guide mascot (state machines, lip and eye states) and UI micro-animation. Not for painted tile scenes.
  - **Pricing:** shipping commercial work needs a paid seat, Cadet from about $9/month (secondary).
- **Lottie.**
  - No official Unity runtime.
  - Community rlottie-based players render to `Texture2D`: gilzoide/unity-lottie-player and unity-rlottie.
  - An Asset Store UI Toolkit Lottie player exists (unverified).
  - Fine for small vector UI icons. Weaker than Rive for interactive characters.

### 4.2 Shader-based tile animation (recommended for "living tiles")

This is cheap, deterministic and resolution-independent [guess, design proposal; standard real-time techniques]:
- **UV scroll and flow maps:** water in a river scene, clouds and smoke. Use a painted flow-map texture plus a two-phase flow to avoid stretching. It costs one extra texture.
- **Per-tile masks:** a tile-ID texture (each tile's index in R/G) lets the shader animate selected tiles. Examples:
  - a "wave" of glints running across the panel;
  - one tile "breathing";
  - tiles flipping in sequence to reveal a story card.

  The tile grid is known from rectification, so the IDs are free.
- **Flipbooks:** Shader Graph's Flipbook node indexes a sprite sheet. Use it for small hand-made or AI-made cycles: a bird flapping, a flame, a ship bobbing. 16 frames of 256² in ASTC 6×6 come to about 0.47 MB of GPU memory. [arithmetic: 65,536 px × 3.56 bpp ÷ 8 ≈ 29 KB per frame]
- **Depth parallax (2.5D):** estimate a depth map with Depth Anything V3 (hosted on WaveSpeed/Replicate, or open via ComfyUI). Offset UVs by depth × gyro tilt, or by a slow scripted "camera drift". It makes card hero photos and "lost building" stills feel alive with no video. DepthFlow is an open-source reference implementation.
- **Glaze specular:** a static normal/roughness map from the photo plus the AR light estimate makes tiles glint as the visitor moves. It is very convincing in AR. [guess]

### 4.3 Unity VideoPlayer on mobile

| Topic | Finding |
|---|---|
| **Best codec** | **H.264** is "optimal for most platforms" with hardware decode. H.265 is hardware-decoded on iOS A9+, software elsewhere on iOS. VP8 is supported but "consumes more resources". **VP9 import is not supported.** |
| **Alpha** | Only **Apple ProRes 4444** (large files; transcode with Keep Alpha) and **WebM VP8**. On Android, native VP8 alpha varies by device, so enable **Transcode + Keep Alpha**. Unity's issue tracker logs failures of VP8 alpha above 1920×1080 on Android. **HEVC-with-alpha is not supported by Unity's VideoPlayer**. RenderHeads **AVPro Video** (v3.3.6, Feb 2026) supports HEVC+alpha on iOS/macOS since v2.4. Apple HEVC alpha exists since iOS 13. No Android HEVC-alpha path was found. |
| **Recommended alpha path** [guess, a standard technique to verify on device] | **Stacked alpha in plain H.264.** The frame is double height: RGB on top, alpha as greyscale below. A 3-line shader samples both. It gets hardware decode on every phone and browser, and needs no plugin, so **the same MP4 works in the web Lab** (WebGL shader) and in Unity. Cost: double the pixels. Use 720×1440 for a 720×720 overlay. |
| **Render path** | VideoPlayer → `RenderTexture` (sized exactly to the video, as Unity recommends) → (a) material on an AR quad, or (b) UI Toolkit `style.backgroundImage = Background.FromRenderTexture(rt)` for cards [guess, verify API on Unity 6]. |
| **Memory** [arithmetic] | A 720p RGBA32 RenderTexture is 3.7 MB, 1080p is 8.3 MB, plus decoder buffers. Keep at most 1–2 active players and `Prepare()` ahead. Stop or release players when the card closes. |
| **Battery** [guess] | Hardware H.264 decode is cheap. The AR camera, SLAM and GPU dominate. Pause video when the marker is lost, the card is hidden or the app is backgrounded. Honour a "reduce motion" setting. |
| **Bitrate and size** [arithmetic: MB ≈ Mbps × s ÷ 8] | 6 s loop at 720p and 2 Mbps ≈ **1.5 MB** · 10 s at 1080p and 3 Mbps ≈ **3.75 MB** · 15 s at 1080p and 4 Mbps ≈ **7.5 MB**. HEVC saves about 30–40% where hardware-decoded [guess]. Ship per-POI clips as remote Addressables or downloads, not in the base app. |

### 4.4 Video as a texture on an AR wall plane

- **Image tracking** (ARKit and ARCore via AR Foundation) gives a pose and the physical size of the panel. Spawn a quad at the tracked image's transform, scale it to the image's physical size and aspect ratio, and play when tracking state is `Tracking`.
- **Blend with the real wall** [guess, design]:
  - render only the moving parts (stacked alpha), so the real tiles show through;
  - add a 2–4% edge feather;
  - multiply by the AR light estimate;
  - add the static grout overlay so the virtual paint sits "in" the tiles.
- **Painting over the camera feed** avoids the "sticker" look. Re-lighting and the glaze specular help it read as ceramic.
- Test the render path on device; a black video quad under AR is a known class of bug.

### 4.5 Cinemagraph techniques

1. **AI image-to-video with a locked camera + mask-blend + ping-pong** (§1.4). The mask keeps everything except the region (water, flag, smoke) pixel-identical to the photo.
2. **Shader-only** (§4.2): flow map plus depth parallax. 0 MB of video; best for the card hero.
3. **After Effects:** Puppet tool, Displacement Map, Turbulent Displace and a mask, then Render Queue to a PNG sequence → ffmpeg H.264 or flipbook.
4. **Blender:** camera-project the photo onto simple blockout geometry (or use Depth Anything's depth as displacement), then animate a slow dolly. Grease Pencil handles hand-drawn tile-style figures. A Blender MCP is configured in this session and can script these renders; it was not used here.

---

## 5. Production and authenticity

### 5.1 Law and labelling (Portugal = EU)

- **EU AI Act Art. 50 applies from 2 Aug 2026.**
  - Providers must machine-mark AI output (Art. 50(2)).
  - **Deployers must disclose "deep fakes"** (Art. 50(4)): AI-generated or manipulated image, audio or video "resembling existing persons, objects, places, entities or events" that would falsely appear authentic. A photo-real Paço da Ribeira in AR over today's square is squarely that.
  - For evidently artistic or creative works, disclosure may be done "in an appropriate manner that does not hamper the display or enjoyment", but it is still required.
- **Code of Practice on Transparency of AI-generated Content** (final, 10 Jun 2026): section 1 covers providers (marking and detection), section 2 covers deployers (labelling). It ships **EU icons**, including "AI GENERATED". The Commission's Art. 50 guidelines followed; sources date them 20 Jul or 5 Nov 2026.
- **Museum practice:**
  - The Austrian Museums Association published AI-labelling guidelines and its own icon (via NEMO).
  - A UNESCO–ICOM survey (Sep 2026) found 55% of museums have no AI policy.
  - Practitioner guidance recommends labels that **separate evidence, inference and speculation**.

### 5.2 Recommended TileStories disclosure model [guess, design proposal]

- **Badge on every AI asset:** "AI reconstruction" (for lost places and people) or "Animated with AI" (for living tiles), using the EU icon. Tap it to see:
  - **Sources:** e.g. "Grande Panorama de Lisboa, tile panel c. 1700, Museu Nacional do Azulejo; engraving X; historian Y".
  - **What is imagined:** e.g. "people, colours of clothing, weather".
  - **Reviewed by:** a name and date.
- **C2PA Content Credentials on every shipped file.** The C2PA spec (v2.4; Deployment Guidance Jul 2026) supports **MP4**. Sign with the open-source `c2patool` in the encode step [guess: tool choice]. Platforms often strip manifests, so keep the **sidecar JSON** too and show it in-app.
- **SynthID:** Google outputs (Omni, Veo, Nano Banana) already carry it. Don't try to remove it.

### 5.3 Risks for historical accuracy [guess, practice notes]

| Risk | Mitigation |
|---|---|
| Models "default" to generic Europe, wrong era or Hollywood costume: tricorn hats in 1650, Victorian dress, wrong ship rigging, wrong urban fabric before 1755 | Historian-written prompt facts per scene; a reference board of period engravings; reject list. |
| Gender and ethnic make-up of 17th–18th-century Lisbon flattened or stereotyped | Brief from sources (Lisbon had a significant African population, for example); review. |
| Invented inscriptions or heraldry | Avoid text in generations; add verified text in the UI instead. |
| Reconstructions mistaken for period photographs | Never output "photo-real archive" looks for pre-photography periods; use a painterly or tile-like style for reconstructions. The style itself then signals interpretation. |
| AI-filled tile lacunae read as original | Distinguishable infill toggle. |

### 5.4 Keeping one art direction across hundreds of clips [guess, design proposal]

1. **Style bible** as data: palette (hex values for cobalt, manganese, ochre, white), line weight, motion rules ("slow, ≤ 2 actions per clip, locked camera, figures move like painted figures, no camera shake"), negative prompts ("no photorealism, no 3D render, no lens flare, no morphing").
2. **Prompt templates**: Claude fills a per-shot YAML slot, never free-writes. Same order of layers as the Kling and Seedance guides recommend: shot, subject, action, setting, style.
3. **Reference images on every call:** 2–3 approved "golden frames" passed as references (Omni up to 6, Seedance up to 10, Kling elements).
4. **A fine-tuned style:** LoRA on **FLUX 3 Klein** (images) and/or **Wan 2.2** (video), trained on the project's own panel photos. Run on Replicate or fal. Apache or Kommunity licences permit it; read the Klein licence.
5. **Post-grade:** one 3D LUT plus the palette-lock shader on everything, which absorbs model-to-model differences.
6. **Automated QA metrics** (see pipeline): mean colour ΔE against the palette, grid-edge stability, loop-seam score, flicker score. Reject anything outside thresholds before a human sees it.
7. **Pin model versions** per season. Re-generating with a newer model changes the look.

### 5.5 Source-image rights ⚠ [legal notes, not legal advice]

- 17th–18th-century panels are public domain. Under **EU DSM Directive Art. 14**, faithful reproductions of public-domain visual art are not protected by copyright unless they are themselves original. **Museum terms of use and photography rules still apply.** Shoot your own photos where possible.
- ⚠ **20th-century azulejo art is still in copyright** (author's life plus 70 years). Examples: Lisbon Metro stations by Maria Keil, and works by Júlio Pomar, Vieira da Silva and others. Animating or restyling them needs the rights holder's permission. Verify each author's death date.
- ⚠ Uploading partner archive scans to a model API can grant the vendor a licence (Kling and Runway terms, secondary). Check before uploading third-party images.
- ⚠ **Purely AI-generated output is generally not copyrightable** (US position; the EU requires human authorship). Competitors could copy raw clips. Keep and document human authorship: compositing, masks, edits and the storyboard.

---

## 6. Sound

| Tool | Commercial use for a company app | Notes |
|---|---|---|
| **ElevenLabs Sound Effects v2** | **Paid plans: commercial, royalty-free** (secondary). ⚠ **Free plan: personal only, attribution required.** | Can't resell SFX as standalone sample packs. In the MCP: **`loop: true`**, 0.5–30 s. Ideal for ambient beds per POI: river, gulls, carts, church bells. |
| **Eleven Music v1–2.5** (terms updated 9 Oct 2026) | ⚠ **Free, Starter, Creator and Pro are "individual use only".** ⚠ Media rights exclude **film, TV, radio and "Studio Games"**. A Studio Game is "a video game or other interactive or playable experience made available to the public" that is monetised; Indie Games under $500k lifetime revenue are exempt. A monetised interactive AR app could be argued to fall inside. Entities need **Scale** (fewer than 10 employees), **Business** (fewer than 50) or **Enterprise**. Only **Enterprise (Music)** has no listed exclusions. | Get written confirmation from ElevenLabs that TileStories is not a "Studio Game", or stay under the Indie threshold. Free plan requires an "Eleven Music" credit. |
| **Suno** (after the Warner settlement) | ⚠ Free-tier songs are non-commercial; downloads only on paid plans, with monthly caps (Pro about 20, Premier about 60; secondary). Licensed v6 models (Sep 2026, secondary). ⚠ UMG and Sony litigation is still active. | Usable on a paid plan for background music, but the legal risk is not zero. Prefer ElevenLabs or licensed stock (Artlist, Magnific). |
| **Udio** | ⚠ **Downloads disabled since 29 Oct 2025** (UMG settlement), on every plan; licensed platform still in development. | **Do not use.** |

Recommendation: ElevenLabs SFX (loops) plus a paid ElevenLabs plan at the right tier for short music stings, or licensed stock music for longer beds. Generate audio separately from the video model (set `generate_audio: false`) so it can be reviewed and licensed on its own. [guess]

---

## 7. Recommendations per use

### 7.1 Per-use chains

**A. Living tiles** (a panel's figures or patterns come alive in AR)
- **Chain:**
  1. Own photo → OpenCV rectify.
  2. GPT Image 2.5 Sunburst (via MCP) to in-paint grout and glare → a "painting layer".
  3. Generate motion with one of two routes:
     - (i) **Shader-first:** a flow map, tile-ID glints and depth parallax, painted or generated once. No video model needed.
     - (ii) For figures: **Wan VACE with per-tile mask** (fal/Replicate, Apache) or **Omni 1.2 Flash 720p** with first frame = last frame and a locked camera, 6–8 s.
  4. ffmpeg ping-pong loop.
  5. Matte the moving parts.
  6. Palette-lock.
- **Cost:** about $0.25–0.60 per take; with 4–6 takes plus image prep, **about $2–4 per approved loop** [guess]. Shader-only: $0.
- **Delivery:** H.264 stacked-alpha, 720×720 overlay (720×1440 encoded), 6 s, 2 Mbps ≈ **1.5 MB**. Or a flipbook atlas of about 0.5–2 MB VRAM (ASTC). Static grout and glaze textures about 0.5 MB.
- **Claude automates:** prompts from the style bible, MCP generation, `estimate_only` quotes, ffmpeg loop and encode, QA metrics, C2PA signing. The developer approves.

**B. Wall square scene** (a painted square with people and ships moving)
- **Chain:**
  1. Rectified panel → in-paint grout.
  2. **Omni 1.2 Flash 1080p** (default) or **Seedance 2.5 / Kling 3.0 Pro** (if Omni's motion is too timid), 8–10 s, locked camera.
  3. "Figures walk slowly across the square, ships drift on the river" in a painted style.
  4. Crossfade loop.
  5. Grout recomposite, palette-lock.
  6. Optional ElevenLabs looping ambient SFX.
- **Cost:** Omni 1.2 at 1080p for 10 s ≈ $1.04 per take; Kling 3.0 Pro 10 s ≈ $1.12; Seedance 2.5 720p 10 s ≈ $2.3. With 5 takes, **about $5–12 per approved scene** [guess].
- **Delivery:** 1080p (or 720p) H.264, 10 s, 3 Mbps ≈ **3.75 MB**, full-panel opaque video on the tracked quad with feathered edges and a grout overlay; streamed per POI.
- **Claude automates:** as A, plus a contact sheet of takes for review.

**C. Lost building shown as it was** (e.g. the Paço da Ribeira, destroyed 1755)
- The Museu Nacional do Azulejo's **Grande Panorama de Lisboa** (c. 1700) depicts the riverside palace and is itself the primary visual evidence [panel facts from the museum and Google Arts & Culture].
- **Chain:**
  1. Historian brief and source pack.
  2. **Nano Banana Pro or GPT Image 2.5 Sunburst** composes a reconstruction keyframe from today's camera viewpoint, using sources as references. Alternatively, Blender camera projection onto a blockout for exact geometry.
  3. **Historian approves the still.** This is the main gate.
  4. Video: **first frame = today's photo, last frame = reconstruction** with Omni 1.2 or Veo 3.1 GA (Google Cloud), giving a 6–8 s "time dissolve".
  5. **Or the cheapest, most honest option:** the still plus a Depth Anything depth map with parallax, no video model at all.
- **Cost:** image iterations about $1–3 total; video about $0.5–3 per take × 4. **About $10–20 per approved reconstruction**, excluding historian time [guess].
- **Delivery:** 8 s 1080p H.264 ≈ 3–4 MB, or still plus depth (2 textures, about 1–2 MB). Always with the "AI reconstruction" badge and a sources sheet.

**D. Card hero cinemagraph**
- **Chain:**
  1. Hero photo.
  2. Shader route (flow map + depth parallax) **by default**.
  3. If real motion is needed (water, flag, pigeons): Omni 1.2 at 360p/720p or Seedance 2.0 Mini/Fast, 4–6 s, locked camera; mask-blend back onto the original photo; ping-pong.
- **Cost:** about $0.15–0.45 per take, **about $1–2 per approved** [guess]; shader route $0.
- **Delivery:** about 720×900 H.264 (no alpha needed), 5 s, 1.5 Mbps ≈ **0.9 MB**. Shown via VideoPlayer → RenderTexture → UI Toolkit background. Show a poster frame first; play only while the card is visible; respect reduced motion.

**E. Short period scenes for story cards**
- **Chain:**
  1. Claude drafts a storyboard from the card text; the historian corrects facts.
  2. Keyframes with Nano Banana Pro or GPT Image 2.5, using mascot and character references.
  3. **Kling 3.0 Pro / 4.0** (multi-shot, Elements for character consistency) or **Seedance 2.5** (up to 30 s, 10 references) or Omni 1.2 (15 s + extend).
  4. ElevenLabs narration in the guide's voice, SFX and music stings.
  5. The **Composition** node mixes it.
  6. Burn-in or side-car captions.
- **Cost:** about $1–4 per take × 2–3 shots × 3–4 takes, **about $10–30 per approved 15 s clip** [guess].
- **Delivery:** 15 s 1080p H.264 + AAC at 4 Mbps ≈ **7.5 MB** (720p at 2 Mbps ≈ 3.75 MB); streamed or downloaded on demand; captioned; badge.

### 7.2 Comparison table

| Use | Best chain (primary → fallback) | Cost per approved clip [guess] | Format on phone | Size [arithmetic] | Automatable by Claude + MCP |
|---|---|---|---|---|---|
| Living tiles | Shader (flow map, tile-ID glints, parallax) → Wan VACE masked / Omni 1.2 720p | $0 (shader) – $2–4 | Shader textures; H.264 stacked-alpha 720p 6 s; ASTC flipbook | 0.5–2 MB | Prompting, generation, loop, matte, palette-lock, QA, C2PA. Human: pick and approve. |
| Wall square scene | Omni 1.2 1080p → Kling 3.0 Pro / Seedance 2.5 | $5–12 | H.264 1080p/720p 10 s, opaque on AR quad + grout overlay | 2–4 MB | Same as above, plus SFX loop. |
| Lost building | Nano Banana Pro / GPT Image 2.5 keyframe → Omni 1.2 / Veo 3.1 first→last dissolve; or depth-parallax still | $10–20 + historian | H.264 1080p 8 s, or still + depth | 1–4 MB | Drafting and generation. **Historian gate cannot be automated.** |
| Card cinemagraph | Shader parallax/flow → Omni 1.2 360–720p / Seedance 2.0 Mini | $0 – $1–2 | H.264 about 720×900, 5 s, in UI Toolkit via RenderTexture | 0.5–1 MB | Fully, except the final pick. |
| Story clip | Kling 3.0/4.0 or Seedance 2.5 + ElevenLabs voice, SFX, music + Composition | $10–30 | H.264 + AAC 1080p 15 s, streamed | 4–8 MB | Storyboard draft, keyframes, video, audio, mix, captions. Human: facts and approval. |

---

## 8. Pipeline sketch: prompt → generate → review → approve → encode → ship

```
 shot list (YAML per POI)      style bible (palette, motion rules, negatives, golden frames)
        │                                   │
        ▼                                   ▼
 [1 PROMPT]  Claude fills the prompt template + picks model per use (table §7.2)
        │     ↳ source pack + historian notes attached for C/E
        ▼
 [2 PREP]    MCP image tools: rectify (deterministic), in-paint grout/glare, keyframes
        │     ↳ estimate_only / preflight → cost quote → developer OK for the batch
        ▼
 [3 GENERATE] MCP video: N takes (3–6) per shot, locked camera, first/last frames, refs
        │     (ElevenLabs MCP today; fal / Replicate for Wan VACE + LoRA; Runway/BFL/Krea optional)
        ▼
 [4 AUTO-QA]  ffmpeg + Python: loop-seam score, flicker score, palette ΔE, grid-edge
        │     stability, duration/res check → reject or rank; build a contact sheet
        ▼
 [5 REVIEW]   developer (art) + historian (facts) review in a Lab review page
        │     (pressable controls in the prototype); comments go back to [1]
        ▼
 [6 APPROVE]  record: model+version, prompt, seed, refs, sources, reviewer, date
        ▼
 [7 ENCODE]   ffmpeg: ping-pong/crossfade loop → matte → stacked-alpha H.264
        │     (High profile, 720p/1080p, 1.5–4 Mbps) + optional HEVC variant + poster PNG
        │     → c2patool signs MP4 with a C2PA manifest (AI-generated, sources)
        ▼
 [8 SHIP]     Unity Addressables / CDN per POI + sidecar JSON (badge text, sources,
              "what is imagined") → Lab uses the same MP4 + same shader
```

**What stays human:**
- art approval at [5] and [6];
- the historian's fact gate for reconstructions and story clips;
- spend approval at [2];
- final legal checks on any new model or plan.

Everything else can be scripted by Claude through MCP plus local ffmpeg and Python. [guess, design proposal]

---

## 9. Licence-trap checklist

1. ⚠ **Free tiers are non-commercial**: Kling, Higgsfield, ElevenLabs SFX (free), Suno. Eleven Music free requires attribution.
2. ⚠ **Eleven Music:** individual-only plans below Scale; "Studio Games" exclusion; film, TV and radio excluded below Enterprise (Music).
3. ⚠ **Open-weight territory bans:** MiniMax H3 (excludes EU, UK, US and South Korea; attribution; ≤ $20M revenue) and HunyuanVideo (excludes EU, UK and South Korea). **Unusable from Portugal as weights.**
4. ⚠ **Revenue-capped open licences:** LTX-2.x (≥ $10M revenue needs a paid licence); FLUX Kommunity (Klein; read the text). **Wan 2.2 Apache 2.0 has no such limits.**
5. ⚠ **Discontinued APIs:** Sora 2 (24 Sep 2026); Veo 3.1 *preview* on the Gemini API (22 Oct 2026). ⚠ Pre-GA Google terms may bar commercial use.
6. ⚠ **EEA feature gaps:** Gemini Omni upload-edit and extend are unavailable in the EEA, CH and UK.
7. ⚠ **Beta features and indemnity:** Kling 4.0 and ElevenLabs Image & Video beta are reported to be excluded from indemnification.
8. ⚠ **Vendor licences to your inputs and outputs** (Kling, Runway): don't upload third-party archive images without permission.
9. ⚠ **Copyright of AI output** is weak. Document human authorship.
10. ⚠ **Modern azulejo artworks are still in copyright** (life + 70). Museum photo terms apply even for public-domain panels.
11. ⚠ **EU AI Act Art. 50:** disclosure is mandatory for realistic reconstructions of real places and events. Use visible labels, machine-readable marks and C2PA.
12. ⚠ **Udio**: no downloads. **Suno**: UMG and Sony litigation open.

---

## 10. Open questions / what was not found

- The specific viral reel "I animated every Portuguese tile" could not be located by web search. It may only exist on Instagram or TikTok. The closest finds were "Surrealejos" (Luca Colapietro), "The Tile Project" (2018, hand-animated) and Emanuele Kabu's "Azulejos" music video.
- No published test of any video model on **tile or mosaic artwork**. Run a 4-panel bake-off before choosing: Omni 1.2 vs Seedance 2.5 vs Kling 3.0 vs Wan VACE. It would cost about $20–40 [guess].
- Kling 4.0 API pricing, Luma Ray 3.2 per-second price, Vidu Q3 pricing and Seedance 2.5 BytePlus commercial terms were not published or not found.
- Rive's UI Toolkit support is pending. `Background.FromRenderTexture` in UI Toolkit, and stacked-alpha performance on low-end Android, need a device test.
- The ElevenLabs MCP needs re-authorisation, and the plan tier and credit balance are unknown.

---

## Sources

**Video models: rankings, specs, prices**
- Arena, Image-to-Video leaderboard (updated 8 Nov 2026): https://arena.ai/leaderboard/video/image-to-video
- OpenRouter, "Best Image-to-Video AI Models in 2026, Compared" (29 Sep, updated 15 Oct 2026): https://openrouter.ai/blog/insights/image-to-video-models-compared/
- MarkTechPost, "Best AI Video Generation Models in 2026" (13 Nov 2026; seen in search only, page blocked): https://www.marktechpost.com/2026/11/13/best-ai-video-generation-models-2026/
- mer.vin, "Which AI video models actually take a first and last frame" (Sep 2026): https://mer.vin/2026/09/which-ai-video-models-actually-take-a-first-and-last-frame/
- systemdesign.academy, "Gemini Omni 1.2 Flash: what's new, pricing and API": https://www.systemdesign.academy/explained/gemini-omni-1-2-flash
- DataStudios, "Gemini Omni 1.2 Flash pricing: $0.07 per second": https://www.datastudios.org/post/google-gemini-omni-1-2-flash-0-07-per-second-30-percent-below-omni-1-1
- eesel, "Gemini Omni Flash pricing": https://www.eesel.ai/blog/gemini-omni-flash-pricing
- Google AI Studio docs, video (Veo 3.1 preview shutdown 22 Oct 2026): https://aistudio.google.com/docs/video
- The Decoder, "Google's Veo 3.1 Lite cuts video generation costs": https://the-decoder.com/googles-veo-3-1-lite-cuts-video-generation-costs-by-more-than-half/
- BenchLM, Veo pricing: https://benchlm.ai/media-pricing/veo
- OpenAI, Sora 2 model page: https://developers.openai.com/api/docs/models/sora-2
- eesel, "Sora 2 in the API pricing: final rates after the shutdown": https://eesel.ai/blog/sora-2-in-the-api-pricing
- Runway, unified pricing: https://runway.com/news/company-news/working-smarter-with-runway-unified-pricing
- Magic Hour, "Runway Gen-4.5 pricing": https://magichour.ai/blog/runway-gen-45-pricing
- Luma API: https://lumalabs.ai/api
- Luma pricing information: https://lumalabs.ai/learning-hub/dream-machine-support-pricing-information
- fal, "What is Kling 4.0?": https://fal.ai/learn/tools/what-is-kling-4-0
- Creaa, Kling 4.0 release tracker: https://creaa.ai/blog/kling-4
- Kling, Terms of Paid Service (21 Apr 2026): https://kling.ai/docs/payment-policy
- ConductAtlas, Kling AI terms summary: https://conductatlas.com/platform/kling-ai/kling-ai-terms-of-service/
- PixVerse V6 API docs: https://docs.platform.pixverse.ai/v6-2056814m0
- CometAPI, Seedance 2.5 API pricing: https://www.cometapi.com/seedance-2-5-api-pricing/
- Fuser, "Best Open-Source Video Models (2026): Licenses Compared": https://fuser.studio/articles/best-open-source-video-models
- Hugging Face blog, "What is MiniMax H3 (Hailuo 3.0)?": https://huggingface.co/blog/ResterChed/minimax-h3-hailuo-3-0
- Wikipedia, LTX-2: https://en.wikipedia.org/wiki/LTX-2
- Automate Digital, "Open image and video model licences": https://automatedigital.ai/blog/open-image-video-model-licences
- Magic Hour, "How to make seamless AI video loops": https://magichour.ai/blog/how-to-make-seamless-ai-video-loops
- LicenseOrg, "AI Video Licensing in 2026": https://www.licenseorg.com/blog/ai-video-licensing-2026
- UGCVids, "Who owns the video your AI ad tool made?": https://ugcvids.ai/blog/who-owns-ai-generated-video-ads
- HackerNoon, commercial-use checklist tool by tool: https://hackernoon.com/can-you-use-ai-generated-video-commercially-heres-the-checklist-tool-by-tool

**Image models**
- Arena, Image Edit leaderboard (12 Nov 2026): https://arena.ai/leaderboard/image-edit
- OpenAI, "Introducing ChatGPT Images 2.5": https://openai.com/da-DK/index/introducing-chatgpt-images-2-5/
- eesel, "ChatGPT Images 2.5: API models and pricing": https://www.eesel.ai/blog/chatgpt-images-2-5
- Google DeepMind, Gemini 3 Pro Image: https://deepmind.google/models/gemini-image/pro/
- Google, "Developers can build with Nano Banana Pro": https://blog.google/innovation-and-ai/technology/developers-tools/gemini-3-pro-image-developers/
- VentureBeat, "Black Forest Labs launches FLUX 3": https://venturebeat.com/ai/black-forest-labs-launches-flux-3-capable-of-generating-images-and-20-second-video-with-audio-but-in-limited-release-to-start/
- Digital Applied, "FLUX 3 Image Klein open weights": https://www.digitalapplied.com/blog/flux-3-image-klein-open-weights-8gb-gpu

**Platforms and MCP**
- BudgetPixel, "Best MCP Servers for AI Image and Video Generation" (28 Oct 2026): https://budgetpixel.com/learn/best-mcp-servers-image-video
- LUVI Creator, "MCP connectors compared" (updated 8 Nov 2026): https://www.luvicreator.com/blog/comparisons/ai-generation-mcp-connectors-compared
- Artlist, "Best MCP connectors for AI image & video": https://artlist.io/blog/the-best-mcp-connectors-for-ai-image-and-video-generation-in-2026/
- fal docs, MCP for Claude Code: https://fal.ai/docs/documentation/setting-up/mcp/claude-code
- fal blog, "Connect your AI to 1,000+ models with the fal MCP Server": https://blog.fal.ai/connect-your-ai-to-1-000-models-with-the-fal-mcp-server
- Replicate MCP: https://mcp.replicate.com/
- Replicate blog, remote MCP server: https://replicate.com/blog/remote-mcp-server
- Replicate changelog, MCP registry (10 Feb 2026): https://replicate.com/changelog/2026-02-10-mcp-server-auto-discovery
- Business Wire, "Cloudflare to Acquire Replicate": https://www.businesswire.com/news/home/20251117400765/en/Cloudflare-to-Acquire-Replicate-to-Build-the-Most-Seamless-AI-Cloud-for-developers
- Tech.eu, "Freepik rebrands as Magnific" (28 Apr 2026): https://tech.eu/2026/04/28/freepik-rebrands-as-magnific-unifying-its-ai-creative-stack-as-enterprise-and-no-collar-growth-accelerates/
- AI Media Studio, "Higgsfield vs Krea vs Freepik": https://www.ai-media-studio.com/higgsfield-vs-krea-vs-freepik
- ElevenLabs, Image & Video terms: https://elevenlabs.io/pl/image-and-video-terms
- ElevenLabs, "Introducing ElevenLabs Image & Video": https://elevenlabs.io/pt/blog/introducing-elevenlabs-image-and-video
- ElevenLabs MCP in this session: `creative_get_flow_node_types` and `creative_get_model_guide` (kling-4, bytedance-seedance-v2.5), read 17 Nov 2026.

**Unity, runtime and real-time techniques**
- Unity 6.6 manual, transparency codecs: https://docs.unity.com/en-us/engine/6000.6/manual/video/sources/transparency/codecs
- Unity manual, video encoding compatibility: https://docs.unity3d.com/Manual/video-encoding-compatibility.html
- Unity scripting API, VideoPlayer.targetTexture: https://docs.unity3d.com/ScriptReference/Video.VideoPlayer-targetTexture.html
- Unity issue tracker, VP8 alpha above 1920×1080 on Android: https://issuetracker.unity3d.com/issues/editor-android-videoplayer-fails-to-play-a-vp8-video-with-alpha-above-when-dimensions-are-bigger-than-1980x1080
- RenderHeads AVPro Video, transparency: https://renderheads.com/content/docs/AVProVideo/articles/feature-transparency.html
- RenderHeads, AVPro Video product page: https://www.renderheads.com/products/avpro-video/
- Apple WWDC19, HEVC video with alpha: https://developer.apple.com/videos/play/wwdc2019/506/
- Unity Shader Graph, Flipbook node: https://docs.unity3d.com/Packages/com.unity.shadergraph@7.4/manual/Flipbook-Node.html
- Unity ARCore image tracking: https://docs.unity3d.com/Packages/com.unity.xr.arcore@6.3/manual/features/image-tracking.html
- EasyAR, ImageTracking video sample (side-by-side transparent video): https://help.easyar.com/EasyAR%20Sense%20Unity%20Plugin/latest/Samples/ImageTracking/ImageTracking_Video.html
- Rive Unity FAQ (UI Toolkit "not yet"): https://rive.app/docs/game-runtimes/unity/faq
- rive-unity GitHub: https://github.com/rive-app/rive-unity
- Rive blog, Unity features and platform compatibility: https://rive.app/blog/rive-for-unity-new-features-and-platform-compatibility
- Rive pricing: https://rive.app/blog/new-pricing
- unity-rlottie: https://www.github.com/azukizuki/unity-rlottie
- DepthFlow (2.5D parallax): https://huggingface.co/spaces/BrokenSource/DepthFlow/blob/main/README.md
- WaveSpeed, Depth Anything V3: https://wavespeed.ai/models/wavespeed-ai/depth-anything-v3/image

**Authenticity, law and provenance**
- European Commission, Art. 50 transparency FAQ: https://digital-strategy.ec.europa.eu/en/faqs/transparency-obligations-under-article-50-ai-act
- European Commission, Code of Practice on AI-generated content: https://digital-strategy.ec.europa.eu/en/policies/code-practice-ai-generated-content
- AI Act Explorer, Art. 50 guide: https://artificialintelligenceact.eu/transparency-rules-article-50/
- Orrick, Art. 50 obligations (Aug 2026): https://www.orrick.com/en/Insights/2026/08/EU-AI-Act-Transparency-Obligations-for-AI-Generated-Content-Article-50
- NEMO, Austrian Museums Association AI labelling guidelines: https://www.ne-mo.org/news-events/article/austrian-museums-association-publishes-guidelines-for-ai-transparency-and-content-labelling/
- Kowalski, SSRN, Art. 50 in museums: https://papers.ssrn.com/sol3/papers.cfm?abstract_id=7692784
- C2PA, Content Credentials Deployment Guidance (Jul 2026): https://c2pa.org/wp-content/uploads/sites/33/2026/07/Content-Credentials-Deployment-Guidance.pdf
- c2paviewer, OpenAI and Google, C2PA and SynthID 2026: https://c2paviewer.com/articles/openai-google-c2pa-synthid-2026
- Xsite, "AI-generated historical images: keeping them accurate": https://xsite.com/blog/ai-generated-historical-images/
- Museu Nacional do Azulejo, Grande Panorama de Lisboa: https://museunacionaldoazulejo.pt/en/vista-lisboa
- Google Arts & Culture, Grand Panorama of Lisbon, Ribeira Royal Palace: https://artsandculture.google.com/asset/grand-panorama-of-lisbon-ribeira-royal-palace/zAEzUKmNN9GdGg

**Sound**
- ElevenLabs, Eleven Music model-specific terms (9 Oct 2026): https://elevenlabs.io/eleven-music-model-specific-terms
- ElevenLabs, Music terms: https://elevenlabs.io/music-terms
- ElevenLabs, Sound Effects terms: https://elevenlabs.io/sound-effects-terms
- Billboard, Suno and Udio licensing deals: https://www.billboard.com/pro/what-suno-udio-licensing-deals-mean-future-ai-music/
- Jason Colapietro, the Suno and Udio settlements explained: https://jasoncolapietro.substack.com/p/the-suno-and-udio-settlements-explained
- HappyCapy, Suno, UMG and Sony licensing stalemate 2026: https://happycapyguide.com/blog/suno-umg-sony-licensing-stalemate-ai-music-copyright-2026

**Azulejo animation references**
- Vice, Emanuele Kabu's animated Lisbon video: https://vice.com/en/article/premiere-animated-lisbon-psychedelic-music-video
- Behance, The Tile Project (animated tiles): https://www.behance.net/gallery/70058115/The-Tile-Project
- inkl, Surrealejos: https://www.inkl.com/news/24-portuguese-tile-designs-by-surrealejos-that-turn-traditional-art-into-something-unexpected
