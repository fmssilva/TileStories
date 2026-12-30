# U-WC2-FRAME-STUDY · Moldura das peças no mundo (foto/vídeo; 3D sem moldura)

Page `frames.html` (animated) · sheet `frames.jpg` (A-D in 4 looks + 40 % overlap + 4 stills of the run) · stills in `shots/` · `capture.js` (Edge headless, 1 browser). Tokens from `valores.md`. The camera is the same in all 4 looks; the look changes only the material.

## Recommendation: A · Glass rim + running light
- A 3 pt glass rim (4 pt in Playful), using `--ts-surf-glass-tint` at `-glass-a`. It carries the kit outline `--ts-line-outline` (light on top, shade at the bottom) and a 0.75 pt dark line outside (`--ts-frame-under`).
- Separation comes from 3 cues together: the light rim, the dark line, and the upper piece's shadow on the piece below. That shadow grows with depth (10 / 15 / 20 cm). At 40 % overlap every image still reads as its own piece, on a light wall and on a dark one.
- Normal pieces: a faint white comet goes round in 12 s (Playful 9 s, shorter tail), and each piece starts at a different point of the lap.
- Chosen piece (last touched): the gold CTA outline (`--ts-line-outline-cta`, 2 pt), the CTA halo (`--ts-halo-cta`) and a gold comet with a white head going round in 6 s.
- 3D: no frame, only a contact shadow.
- Owners: `TsShowFrame` / `ShowFrameRule` get a **piece** look (the whole rim). The light is the kit's **Comet** (`CometRule`, 1.2.7). No new frame and no new light owner.

## Options
| | Separation | Wow | Phone cost | Verdict |
|---|---|---|---|---|
| **A · Glass + running light** | very good (rim + line + shadow) | high | 1 line mesh per piece (~80 verts), 1 Unlit transparent material, no texture, no blur. The comet = `CometRule.Alpha` + `_Time` in the shader. The glow = 2 wider strips of the same mesh with falling alpha. The mesh is rebuilt only on resize, and with the same material on every piece it batches (SRP batcher). The shadow already exists (`PictureQuadContent`). | **rec.** |
| B · Thin bright edge + deep shadow | good, through the shadow | low (paper cut-out) | 1 thin line, no animation | the white edge vanishes on light photos |
| C · Gold inner bevel | very good | medium, but old-fashioned | 9-slice mesh/texture | gold on every piece kills the CTA meaning, and the bevel eats 5 pt of image |
| D · Only the chosen glows | poor: blue tile photos merge into the blue tile wall | medium | cheapest | misses the separation goal |

Reduce Motion: the comet stops; the rim and the gold stay.

## Questions (with recommendations)
1. Frame form → **Rec.: A.**
2. The light on normal pieces: always running (faint, 12 s), one lap on landing then still, or none → **Rec.: always running, faint, different phases.** This is the requested "glass glow", and the cost is the same.
3. Chosen piece: CTA outline + gold comet, without the H13 corners → **Rec.: yes, no corners.** The corners mean "look here"; being chosen is a state.
4. Rim thickness: 3 pt Premium / 4 pt Playful → **Rec.: yes.**
5. Chosen 3D model: no frame, the piece bar is enough → **Rec.: yes.**
6. Video: the same frame, with the comet paused while it plays → **Rec.: yes.**

## Six dimensions (short)
- **Code:**
  - `ShowFrameRule` gets the piece-look shape and `TsShowFrame` draws it on screen (Painter2D).
  - In the world, a new `PieceFrameView` (`Wall/Runtime/Panel/World/`) builds the line mesh. It is the same mesh HELPERS-3 plans for H13 on the wall, so build it once.
  - A new `PieceFrame.shadergraph` (URP Unlit) sits next to `RimSweep` (`Services/Runtime/Ui/Components/Surfaces/Light/`).
  - `PictureQuadContent` asks for the frame, and paints it CTA when its piece is the active piece (8c).
  - The frame is seated with its piece through `WorldLayers.Seat`, never with its own order.
- **Editor:**
  - 1.2.7 Show frame (read only): + look piece, with a ▶ demo.
  - 1.2.7 Comet (read only): + "the piece frame's light".
  - 5.1 All media › item › In the world: + **Frame in the world** (U-WC2-8f2).
- **Data:** `MediaWorld.frame` = "" (by kind: photo/video on, 3D off) · "on" · "off", in `Data/media/<home>.json › items[id].world.frame`. No migration.
- **Settings:** none new (Reduce Motion already exists).
- **New tokens:**
  - `--ts-cmp-piece-frame-rim` (3 / 4 pt)
  - `--ts-duration-piece-frame-lap` (12 s / 9 s)
  - `--ts-duration-piece-frame-lap-chosen` (6 s)
  - `--ts-cmp-piece-frame-run-alpha` (0.9 chosen, faint on normal pieces)
  - the tail = `--ts-comet-tail-share`
- **Rounds:** the look and the shader go in U-WC2-7, or in HELPERS-3 together with the H13 wall mesh. The per-piece row goes in U-WC2-8f2.

## Caveats
- The 3D model in the mockup is the explorer illustration with its background cut out, standing in for a rendered model.
- The CSS conic-gradient comet runs at uneven speed round a rectangle. In Unity it is uniform along the perimeter (uv.x).
- On light looks the white comet on normal pieces reads mostly as a soft bloom outside the rim. On the device, check that it is visible but not busy.
- Nothing committed.
