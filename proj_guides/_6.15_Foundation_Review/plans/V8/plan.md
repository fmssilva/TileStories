# V8 · App tab · glass panels mockup, 4 looks · plan sheet
Worker 17 Dec. Plan gate: nothing is built before the go. `D` = `../../../_4.2_TileStories_Lab/design_review/`, `R` = `../../../design_examples/glass_panels/`.

## Base (what exists)
- **Reference (dev, 17 Dec 13:00, AT-235):** 5 images + README in `design_examples/glass_panels/`. They share a flat face, with the shine on the rim only: a thin bright rim, graded, with short glints where the light hits, and a soft drop.

![navy rim glints](../../../design_examples/glass_panels/dark_navy_thin_rim_corner_glints.png)
![blue neon rim](../../../design_examples/glass_panels/dark_blue_neon_rim_on_pattern.png)
![light frosted soft rim](../../../design_examples/glass_panels/light_blue_frosted_soft_rim.png)
![light grey glints](../../../design_examples/glass_panels/light_grey_frosted_edge_glints.png)
![light clear bevel](../../../design_examples/glass_panels/light_clear_glass_bevel_rim.png)
![dark UI kit controls](../../../design_examples/glass_panels/dark_ui_kit_glass_controls.png)

- 6th reference (dev, 17 Dec): a dark glass UI kit. Smoky flat faces, a thin bright rim at the top and left, a darker lower bevel, clear glass knobs (switch, slider), the chosen tab lit by its rim and a dot. It is the reference for the **controls**: switch, slider, segmented/tabs, search bar. The page adds a controls screen (c) and a controls row on every specimen board; the fill colour is our accent (ivory, sky or blue per look), never the reference's teal and never gold (AT-217).

- **Decided volume language (the base V8 improves, never replaces):** V7l B light (ST-53) and A dark (ST-55). Each piece is a white 2 px top line plus a 1.5 px rim inside a dark thread; dev ✅ «é aplicar no Unity também» (ST-57, 07 Dec).

![V7l light](../../../_4.2_TileStories_Lab/design_review/v7l/paineis_claro.jpg)
![V7l dark](../../../_4.2_TileStories_Lab/design_review/v7l/paineis_escuro.jpg)
![V7l AR panel light](../../../_4.2_TileStories_Lab/design_review/v7l/opcoes_claro.jpg)

- **Today in Unity** (after C4 p2 and C5 p2; VOL's «before»): the rim doesn't read and the panels look grey-edged (AT-234 «onde está o brilho?»).

![today](../U-CL-VOL/today_item_4looks.jpg)

- **Latest decided per-piece prints:** item page panels B (AT-224/232), Playful line a (AT-210), Playful glass (AT-211/213), world bars (AT-216, gold edge later removed by AT-217).

![c4p2 item](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/c4p2_item_zoom.jpg)
![c1 line a](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/c1_line_a_zoom.jpg)
![c1 glass light](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/c1_glass_all_light.jpg)
![c3 world bars](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/c3_zoom_premium_light.jpg)

- **Rejected:** the grey line plus shadow alone (f37 v3, `D/at1/u_cl/c4p2_study_pl.jpg`, AT-234). Faces with a gradient or a shine band (cylinder panels, sphere buttons) are also out (AT-233).
- **Living page:** `D/at1_app_tab.html` (App tab domain; newest section `#u-cl`). V8 adds a section `#v8-vidro` on top, with prints in `D/at1/v8/`. I found no other V8 glass page or prints (searches below). Name clash: `D/v8_catalogo_estilos.html` is the 04 Dec «V8» (catalogue), so the new section is labelled «V8 vidro».
- **Waiting on V8:** U-CL VOL (`plans/U-CL-VOL/plan.md`, Architect GO) holds its option sheets for the V8 pick (5ae8cd8).

## Feature search (queries + timeline)
- Queries: `glass|vidro|glassmorph|rim|aro|brilho|glint|volume|linha com brilho|frosted|fosco|halo|glow|Aurora|Nuvem` over `decisions/*.md` (app-tab 73 hits, styles 44, media 54, detail-card 32, ontap 10, navbar 8, layouts 5, wall-panel 3); `plans/U-CL*`; Refresh §10; `git log --all -i --grep` (glass/vidro/volume/brilho/rim: 40 commits read); `proj_guides/**/*.md` for glassmorph/glint (detail_card/DESIGN.md: «hairline directional rim lighting», old style note, consistent).
- **Timeline (oldest → newest):**
  - 04-05 Dec: ST-04 Premium = Glass, Playful = Balloons. ST-05 one density, no blur. ST-06 light 82 %, dark 92 %. ST-07 light volume (rim 70 %, ring 40 %, inner shadow 10 %, drop 22 %; Nuvem/Deriva off by default). ST-10/11 Balloons solid and opaque.
  - 07 Dec: ST-02/03 («liso… linha com brilho»). ST-53 V7l B. ST-54 dark chosen #48484E. ST-55 dark panels (glass line 85 %, rim 24 %; solid 50 % + 13 %). ST-56 Unity ≤ 4 layers. ST-57 dev ✅.
  - 08 Dec: ST-82/84/85/87/88 glass alphas by role. ST-87 softened the light volume; AT-234 supersedes that part.
  - NB-57/59: more volume and shine on contours; bar and search wear the glass volume.
  - 16 Dec: AT-203 Premium dark panel .94, panels on panels identifiable. AT-206/210 Playful hand line a. AT-211/213 Playful glass (light clear .66, dark milk, firm face over content). AT-216 neutral glow on world bars.
  - 17 Dec: AT-217 gold only for CTA, Guide and direction. AT-221/227 palettes (Playful dark navy; dark accents ivory and sky). AT-222 one glass ladder. AT-223/230 control relief (short drop, no inner shadow). AT-224/232 panels B, level-2 `nested` kind. AT-233 flat faces. AT-234 V7l line, thicker graded contour. **AT-235 the glass_panels style → V8 → VOL.**
- Brief miss: none found. ST-07 «Nuvem/Deriva» and ST-30 Aurora are options of the glass material; they stay off in V8 (Guide panel = AT-231, out of scope).

## Per component (decided image · 4 dimensions)
One recipe for every piece. **Flat face** (one even fill, AT-233). **Rim = the light**: a graded contour, bright at the top and left, fading down the sides, with a darker lower edge or thread (AT-234), plus 1-3 short **glints** on the top edge and corners (AT-235). A **short soft drop** (AT-230). Alphas stay on the AT-222 ladder; palettes stay as today (AT-221, out of scope).

| Component | Decided image(s) | Design · Code · Editor · Data |
|---|---|---|
| **Panel L1** (glass over camera/wall) | `R/*`, `D/v7l/paineis_claro.jpg` B, `paineis_escuro.jpg` A, `D/at1/u_cl/c4p2_item_zoom.jpg` | Design: flat face at today's `--ts-glass-panel` alpha (light .72, dark .94), graded rim 1.5-2 px, glints top-left and top-right, drop · Code (Unity path): the graded rim = existe: `VolumeRule` graded layer colour (top → bottom, 4ca7187, U-CL VOL) drawn by `TsVolume` + one child for the inner 1.5 px line (ST-56). Glints = one small 9-slice/sprite layer (`TsVolume` kind sprite, Build, ~0 cost). Drop = a 9-slice blurred sprite (as today) · Editor: none new (App tab › Tokens › Glass shows the values) · Data: theme tokens `--ts-glass-volume/-drop` + a new `--ts-glass-glint` (opacity, 0 = off) per Theme × Mode |
| **Level-2 card** (glass on panel, «Lights on at dusk») | `D/at1/u_cl/c4p2_item_zoom.jpg` col B (AT-207/224/232) | Design: the same rim one step softer, glints smaller; Premium light: glow on the shadow side (AT-224); reads as a separate level · Code: `nested` kind · Data: `--ts-nested-volume` + glint |
| **Solid card** (sheet, dialog) | `D/v7l/paineis_claro.jpg` B «Solid», `paineis_escuro.jpg` A | Design: opaque flat face, solid thread (26 % light / 50 % + 13 % dark), the rim graded; one glint only · Code: `solid` kind · Data: `--ts-solid-volume` |
| **Buttons** (CTA, secondary, chips) | `D/at1/u_cl/c5_ctl_item.jpg` (AT-223/230), `D/v7l/paineis_claro.jpg` «Open the story / Save», `D/v7l/seg_escuro.jpg` (ST-54) | Design: flat face, thin graded rim, short drop, no inner shadow; CTA keeps its gold ring and halo (AT-221), the only gold; glints off on small controls (noise) · Code: `control` kind · Data: `--ts-control-drop` |
| **Discs** (icon buttons) | `D/at1/u_cl/c5_ctl_item.jpg`, `D/v7l/ar_claro.jpg` | Design: a glass circle like reference 1: rim graded round the circle, one glint at 10-11 o'clock · Code: `control` kind on the disc · Data: same tokens |
| **World bar** (search bar, nav pill over camera) | `D/at1/u_cl/c3_zoom_premium_light.jpg` (AT-216), `D/v7l/opcoes_claro.jpg` | Design: the pill of reference 1/2: bright top rim, glints at both shoulders, neutral glow (never gold, AT-217) · Code: `world` kind · Data: `--ts-world-edge/-volume/-drop` |
| **Controls** (switch, slider, segmented/tabs, search bar) | `R/dark_ui_kit_glass_controls.png` (17 Dec), `D/at1/u_cl/c5_ctl_item.jpg` (AT-223/230), `D/v7l/seg_escuro.jpg` (ST-54) | Design: a glass track with the graded rim; the knob = a small clear glass disc (rim + one glint); the chosen segment lit by a brighter rim + face (ST-54 dark #48484E); fill = the look's accent · Code: `control` kind on track/knob/segment (TsSwitch, TsSlider, TsSegmented, TsField search) · Editor: none · Data: same tokens |
| **Playful (light + dark)** | `D/at1/u_cl/c1_line_a_zoom.jpg` (AT-210), `c1_glass_all_light.jpg`, `c4p2_item_zoom.jpg` rows 3-4 | Design: the same glass (Playful alphas AT-211/213), **the hand line stays the outer contour** (AT-206/210, never a smooth ring). Inside it, the glass rim light as a cartoon touch: 1-2 hand-drawn white glint strokes at the top-left corner (the cartoon window shine) + a lit top edge; colour per role on buttons (ST-14); dark = navy, cream line (AT-221) · Code: the painter is unchanged (`HandShapeRule`/`TsRoughFrame`); glint strokes = a pen stroke kind on HandPenRule (option) · Data: `--ts-hand-glint` per look |

## The page (design-study §2, PT-PT)
1. **Versão recomendada:** 4 looks side by side (Premium light, Premium dark, Playful light, Playful dark), each on 2 phone screens from the decided pages:
   - (a) the item page over the wall (as `c4p2_item`): panel L1 + level-2 card + discs + nav/item bar;
   - (b) the AR screen (as `v7l/opcoes_claro`): search world bar + discs + AR panel + a solid dialog with CTA and secondary.
   - Plus 1 specimen board per look on a pattern ground like the references: panel, level-2, solid card, buttons, disc, bar.
   - Zoom 3× insets of rim and glint.
2. **Opções** (one thing changes at a time; rec first):
   - **A (rec)** «aro graduado + reflexos»: V7l line widths, graded rim, 2 glints, flat face.
   - **B** «V7l B tal e qual, face plana»: the decided line, no glints. Shows what V8 adds.
   - **C** «vidro fosco, aro suave» (refs 3/4): the face more opaque, soft white rim, no glints. Why not: less shine; this is the «liso» complaint.
   - **D** (dark only) «aro néon frio» (ref 2): a blue-white lit rim on top and bottom edges. Why not for Premium: colour noise; kept as a Playful dark candidate.
   - Playful: **A** glass + hand line + cartoon glint strokes (rec) · **B** without glint strokes · **C** a smooth glass rim inside the hand line (double line, risks AT-210).
3. **Decisões a confirmar**, one line each, «Recomendado: …»; contrast numbers per look (worst pixels, ≥ 4.5).
4. **Editor · Código · Dados** sections (4 dimensions, short), and the Unity path per piece (above).

## Capture method (design-study §4)
- A standalone study page in the scratchpad (no Lab copy: the Lab's components lag the decided C1-C5 looks, so injecting them would show the old look under the study layer); Playwright, 1 browser.
- The mockup = the decided page structures (c4p2 item page, v7l AR screen) rebuilt with the Unity kit's part names, the Lab's wall picture and the Unity fonts. The look values come from the **Unity generated theme** `Theme.default.uss` (read only), because the Lab lags the decided C1-C5 looks; the study CSS layer is labelled «estudo V8». No backdrop blur: Unity can't draw it (ST-05).
- 390×844 phone, EN, M; JPEG; zoom insets. Every print opened and judged against the references and the decided prints before it goes on the page. Nothing saved to `lab_src/src`. No Unity, no lock.

## ID checklist
| ID | What it says | Where in the plan · image |
|---|---|---|
| AT-235 | glass_panels style; Playful = glass + cartoon + hand line; page first | whole page; Base refs `R/*` |
| AT-234 | V7l line, thicker graded contour, every piece | recipe + option A/B · `v7l/paineis_*` |
| AT-233 | flat faces, relief from the edges only | recipe; option C keeps the face flat · `c4p2_study_pl` (rejected) |
| AT-232 | panels B tokens, `nested` kind, Playful lit ring | Level-2 row · `c4p2_item_zoom` |
| AT-224 | B in all looks; Premium light glow on the shadow side | Level-2 row |
| AT-206 | Playful hand-drawn lines + glass | Playful row · `c1_line_a_zoom` |
| AT-210 | line a fine-liner | Playful row (contour unchanged) · `c1_line_a_zoom` |
| AT-216 | world bar neutral glow | World bar row · `c3_zoom_premium_light` |
| AT-217 | gold only CTA/Guide/direction | buttons: only the CTA ring is gold; bars neutral |
| ST-53 | light B numbers | recipe A/B · `paineis_claro` |
| ST-54 | dark chosen #48484E | Buttons row · `v7l/seg_escuro.jpg` |
| ST-55 | dark panel numbers | recipe A/B · `paineis_escuro` |
| ST-56 | Unity ≤ 4 layers | Code per row (graded rim via existing VolumeRule, inner line child, glint sprite, drop sprite = 4) |
| ST-57 | apply V7l | option B shows it as is |
| ST-87 | light volume softened (08 Dec) | [x] superseded by AT-234 (newest) |
| AT-203/207 | dark .94; level 2 identifiable | Panel/Level-2 rows (alphas kept) |
| AT-211/213 | Playful glass alphas and context | Playful row (kept) |
| AT-221/222/227 | palettes, one ladder | [x] kept as is (out: colours) |
| AT-223/230 | control relief, no inner shadow | Buttons row |
| AT-231 | Guide panel cloud | [x] N/A: the Guide panel is not in V8 |
| ST-05/06 | one density, no blur | capture: no backdrop blur |
| ST-07/30 | Nuvem/Deriva/Aurora options | [x] kept off, N/A |
| ST-14 | colour per role (Playful) | Playful row |
| NB-57/59 | contour shine on the bars | World bar row |

## Five answers
1. **Replaces / sits beside:** nothing is replaced. V7l and the C4/C5 sheets stay as history; the pick becomes VOL's reference (VOL's f38 options are rebuilt on it).
2. **Ambiguous:**
   - «level-2 card» vs «solid card»: I read level-2 = the nested glass card, solid = the opaque sheet/dialog.
   - «4 looks»: palettes are today's.
   - Section name: `#v8-vidro` on `at1_app_tab.html` (living page) rather than a new page.
3. **First seen at default:** the recommended 4-look strip of the item page.
4. **Not testable here:** Unity cost of the glint sprite and the graded border on device; the perceived shine outdoors.
5. **Missing:** no decided Playful glint form exists (new: an option, AT line proposed in the report). New token `--ts-glass-glint` = a proposal, not built.
