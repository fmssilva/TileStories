# U-ICONS-PLAYFUL · Playful in every icon, and the gold CTA in Playful (23 Dec)

This is a read-only study. It used no Unity and commits nothing. It extends `proj_guides/_4.2_TileStories_Lab/design_review/icons_pick.html` with these sections: «Playful: todos os ícones» (the recommended version, the options, contrast), «CTA no Playful», «Playful: no kit» and «Playful · Decisões a confirmar». The prints are in `design_review/icons_pick/`: `pf_places.jpg`, `pf_all.jpg`, `pf_options.jpg`, `pf_contrast.jpg`, `pf_cta.jpg`, `pf_kit.jpg`.
Decisions in force (U-ICONS-1, `_app-tab.md`): Premium stays simple mono line. Normal stroke 2 in all looks and bold 2.6 only when chosen. One drawing per function. Mood colours for states (U-ICONS-STUDY2).

## 1. Recommendation: A · Duotone
- **One drawing, a systematic treatment.** The closed sub-shapes of each drawing get a fill in the **function's family colour**. The closed shapes are the subpaths ending in `Close`, plus circles and rects: the search lens, heart, book, play triangle, map, wall, cube faces. The fill is offset 0.9 grid units (~0.8 px at 20 px), like a hand print. The ink stroke stays on top at normal weight 2.
- **Open drawings stay line**, for example back, close, minimise, download, the arrows and the 10 s jumps. The rule decides this, so nobody keeps a list by hand. Chrome stays calm and the content functions carry the colour.
- **Colour comes from the family**, never from the page. The families are those the card and nav bar already use: Média/RA/Guias blue, About teal, Stories amber, Games/Community coral, Visit green, Navigation lime, CTA gold, and a new `app` family (violet) for you, settings, language, text size, mode and download. Meta (Sources) gets no fill. States keep the STUDY2 mood, for example the orange slash for offline, and the mood wins over the family.
- **States.** Chosen = strong face + bold 2.6. The fill becomes a veil of the face (white .30 in light, navy .16 in dark), so it does not fight the face. In the nav bar the family colour is already on the chosen face. Pressed = scale only. Disabled = 42 %. CTA = gold fill.
- **Contrast, computed on the page.** Every pair passes 3:1 in both Playful looks. Ink on the face: 16.4 / 9.5. Ink over the fill: light ≥ 9.8, dark 3.7–4.5. Chosen: 3.9 / 7.0. Nav-bar family ink on the bar: ≥ 6.0 / ≥ 11.3. Family ink over its fill: light ≥ 4.4, dark 3.2–3.7. The values were measured on solid colours read from the decided prints, not on real glass over the wall.

## 2. Options (same drawings, side by side in `pf_options.jpg`)
| Option | What | Verdict |
|---|---|---|
| **A Duotone** (rec.) | closed shapes filled with the family tint, offset | Reads like today's line with colour behind it. Arrows stay clean. One colour token per family. One extra fill pass in TsIcon. |
| B Colour blob | a hand-drawn round dab of family colour behind every icon | Runner-up: the most colourful, and every icon gets colour. Why not: it puts a disc inside the disc, eight blobs in a command row are noisy, and on the chosen face the blob fights the strong face. |
| C Lively stroke | wobbling stroke like the brush + the smallest sub-shape in an accent colour | Why not: at 20 px the wobble lowers legibility (360, knight, gear). A single coloured dot reads weakly. A per-icon brush costs a repaint each time. |

The developer's question «um segundo conjunto desenhado à mão?» gets the answer **no**. The duotone gives the playful tone from the same drawings. A second set would double the upkeep of all 42 functions, their pairs and the animated frames.

## 3. CTA in Playful: gold outline → yes, **B: the CTA brush itself in gold**
- Today, Playful draws the CTA brush in the look's ink (navy / cream) at 2.2, with gold sparks and a halo. The gold that marks every other CTA is missing.
- **B (rec.):** the same brush is painted with the Premium gold gradient (`--ts-line-outline-cta`). Sparks and halo stay. This is the same grammar as the Premium CTA (one gold outline) in the Playful hand stroke. In Playful light the gold edge is ~1.8:1 on the light glass, the same as Premium light today. The shadow and halo close the shape, and the CTA is never shown by colour alone.
- C (navy brush + 2 px gold ring inside) was not chosen: two lines on a 44 px disc look heavy and read like a chosen ring.
- The recommended mockups (places, the 42 functions) already show B.

## 4. Kit, one owner (based on `kit.md` TsIcon/TsIconButton/TsPressable and `valores.md`)
| Token / part | Value PL / PD / YL / YD | Note |
|---|---|---|
| `--ts-icon-treat` (new, level 1) | `line` / `line` / `duotone` / `duotone` | TsIcon reads it. No part or page chooses it. `blob`/`lively` are not built. |
| `--ts-family-<f>-tint` (new, one per family; + new family `app`) | Premium `none`. Playful light: media `#A8CBF6`, about `#9EE0D6`, stories `#F6CF8C`, play `#F9B4A8`, visit `#AEE2B8`, navigation `#D6E59A`, app `#D3C6F5`. Playful dark: `#3F7FD0`, `#1C8C81`, `#A8761F`, `#C94E40`, `#2E8A50`, `#6F8A22`, `#7A63C6`. ar/guides use the media value and community uses play. | Same home as `--ts-family-<f>` (AT-269). |
| `--ts-icon-tint-cta` (new) | `none` / `none` / `#F7D27A` / `#A87424` | The CTA wins over the family. |
| `--ts-icon-tint-chosen` (new) | `none` / `none` / `rgba(255,255,255,.30)` / `rgba(20,26,74,.16)` | Switched on by `ButtonStateRule.Strong`, like the bold. |
| `--ts-icon-fill-offset` (new) | `0` / `0` / `0.9` / `0.9` (grid units) | 0 = clean duotone |
| `--ts-icon-stroke` 2 · `--ts-icon-stroke-bold` 2.6 | as STUDY2 | unchanged |
| `TsIcons` registry | each function gains a `Family`. `Mood` (states) wins. Optional `Fill = auto|none` per drawing, only where the automatic fill misreads. | U-ICONS-1. The Icons page shows the treatment in the 4 looks. |
| `TsIcon` | new `Function` property (drawing + family). Two passes over the same `IconOp`: (1) fill the closed subpaths (`IconPathRule` splits at `Move` and keeps those ending in `Close`) with the tint, offset; (2) today's stroke | `Filled`/`IsSolid` unchanged. Painter2D fills the path with `fillColor` before `Stroke()`. |
| `--ts-line-outline-cta` in Playful | `—` → the Premium gold gradient | `HandPenRule` takes a gradient instead of `--ts-hand-ink` for the CTA only. `--ts-hand-cta` 2.2, sparks and halo stay. |

Nav-bar icons keep their family ink (as today) and gain the family tint. No new drawings are needed.

## 5. Questions for the developer (recommendation in bold)
1. The Playful treatment for all icons → **A Duotone** (B blob if he wants more colour on every icon, including the arrows).
2. Colour per function family, plus a new violet `app` family for you/settings/language/text size/mode/download → **yes**.
3. Fill offset («hand print») → **0.9** (0 = clean).
4. Arrows, close and back stay plain line → **yes** (the rule, not a list).
5. CTA in Playful with the gold outline → **yes, B: the brush itself in gold**.

## 6. Not verified
- The colours are solid swatches read from the decided prints. They were not measured on real glass over the wall or the sun wall (as in STUDY2). The dark blue tint on the navy Playful-dark disc is the weakest pair to see (tint/face 2.46). It is decorative, but it needs checking on the device.
- Duotone at 16 px or below (dense icons such as 360 and the knight) was not tested.
- The page draws the brush with its own JS approximation of `HandPenRule`, and the treatment is SVG, not Unity Painter2D. The closed-subpath rule was applied to the page's SVG symbols, not to `UiIcons.cs` paths.
- Choices that look odd automatically, such as `fit` filling the whole frame and `points` filling the whole circle, are flagged as candidates for `Fill = none`. The developer should judge them in `pf_all.jpg`.
