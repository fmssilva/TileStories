# U-CL VOL · plan sheet · the volume language = the decided mockup (AT-234 + AT-233)
Worker 17 Dec. Plan gate: nothing more is built before the go. Image root `D` = `../../../_4.2_TileStories_Lab/design_review/`.

## Today (Unity, before) and the reference it must match
Today, item page, Premium light · Premium dark · Playful light · Playful dark: the white rim does not read on the near-white face, the panels look flat and grey-edged («onde está o brilho?», AT-234).
![today](today_item_4looks.jpg)

The decided volume language: V7l B light (ST-53, Dev ✅) and V7l A dark (ST-55), «é aplicar no Unity também» (ST-57). Pages 07 Dec.
![V7l panels light](../../../_4.2_TileStories_Lab/design_review/v7l/paineis_claro.jpg)
![V7l panels dark](../../../_4.2_TileStories_Lab/design_review/v7l/paineis_escuro.jpg)

Rule that changes the mockup's face: AT-233 (17 Dec) flat faces, form only from the edges; AT-234 (17 Dec) the V7l line, with a thicker contour graded light (top) to dark (bottom). Rejected: grey line + shadow alone (f37 v3, 17 Dec 11:45).
![rejected f37 v3](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/c4p2_study_pl.jpg)

## One rule for every component
- **design** · every piece = V7l layers in this order: dark thread round the outside (light: #14110D 30 % glass / 26 % solid; dark: black 50 %), white top line 2 px + white rim 1.5 px inside it (dark: 85 % + 24 % glass, 50 % + 13 % solid), a deeper drop (contact + ambient); face flat (AT-233: the V7l body gradient is not carried); the contour thicker than V7l and graded top→bottom (AT-234). How much thicker = the option sheet.
- **code** · one owner: the theme's `--ts-<kind>-volume` / `--ts-<kind>-drop` tokens per Theme × Mode, drawn by `TsVolume` + `VolumeRule` (kit). A layer colour may be graded (`linear-gradient(top, bottom)`), drawn by `VolumeRule.At`. No domain page is touched; a piece that does not wear its kind is fixed at its kit kind.
- **Editor** · none (no POI Editor row). App tab: the existing volume tokens; no new row.
- **data** · `Theme.default.asset` shadow token text only (typed `ThemeShadow` layers, AT-194); a graded colour round-trips as text; no schema change, no migration step.
- **options** · study family f38 on the App-tab demo pages (item, settings, guide, world) × 4 looks: ref = the V7l values 1:1 (proves the port matches the print), opt 1 = flat face + graded contour at V7l widths, opt 2 = the same contour thicker (recommended: AT-234 says «thicker»). Defaults stay until the pick. Sheet = mockup print | Unity option, numbered checks.

## Per component (newest decided prints)
| component | decided print(s) · date · IDs | design · code · Editor · data |
|---|---|---|
| **panel / glass** | `D/at1/u_cl/c4p2_item_zoom.jpg` 17 Dec (AT-224 B applied, AT-232, AT-203 .94); `D/v7l/paineis_claro.jpg` + `paineis_escuro.jpg` 07 Dec (ST-53/55); item mockup `D/md2_media/ly_is_wide_*.jpg` 12 Dec | design: glass thread 30 % / dark 50 %, line + rim, graded contour, flat face, deeper drop; Premium dark face .94 kept · code: `glass` kind tokens · Editor: none · data: glass-volume/-drop per look |
| **solid card** | `D/v7l/paineis_claro.jpg` + `opcoes_claro.jpg` 07 Dec (ST-44/53/55, solid 26 % / dark 50 + 13 %) | design: as glass with the solid numbers · code: `solid` kind · Editor: none · data: solid-volume/-drop |
| **level-2 card** | `D/at1/u_cl/c4p2_item_zoom.jpg` 17 Dec (AT-207, AT-224, AT-232 «nested»); `D/at1/u_cl/c4_panels_item.jpg` col B 17 Dec | design: one step lighter contour than its parent, glow on the shadow side only (light), more shine in Playful dark · code: `nested` kind · Editor: none · data: nested-volume/-drop |
| **button** | `D/at1/u_cl/c5_ctl_item.jpg` 17 Dec 02:38 (AT-223/230); `D/v7l/opcoes_claro.jpg` + `seg_escuro.jpg` 07 Dec (ST-53/54 chosen #48484E) | design: flat face, graded contour, short soft drop (no blob, no inner shadow); Playful = its hand line + lit top edge · code: `control` / `chosen` kinds (Playful hook in Buttons.uss) · Editor: none · data: control-volume/-drop, chosen-* |
| **disc** | `D/at1/u_cl/c5_ctl_item.jpg` 17 Dec; `D/v7l/ar_claro.jpg` + `ar_escuro.jpg` 07 Dec (NB-03) | design: as button on a circle · code: `control` kind on `.ts-ibtn__disc` · Editor: none · data: same tokens |
| **world bar** | `D/at1/u_cl/c3_zoom_premium_light.jpg` 16 Dec 23:56 (AT-216 B, neutral glow, no gold); `D/v7l/ar_claro.jpg` 07 Dec | design: V7l line on the bar + neutral glow drop (gold only CTA/Guide, AT-217) · code: `world` kind · Editor: none · data: world-volume/-drop |
| **Playful hand line** | `D/at1/u_cl/c1_line_a_zoom.jpg` + `c1_glass_all_{light,dark}.jpg` 16 Dec 21:20 (AT-210/211); `c4p2_item_zoom.jpg` 17 Dec (AT-232 lit ring) | design: the hand line stays the contour (never a smooth ring, AT-206/210); the volume = lit top edge inside it + the lit ring + short drop; flat face · code: unchanged painter (`HandShapeRule`/`TsRoughFrame`), TsVolume kinds under it · Editor: none · data: Playful volume tokens |

![c4p2 item zoom](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/c4p2_item_zoom.jpg)
![controls](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/c5_ctl_item.jpg)
![V7l options light](../../../_4.2_TileStories_Lab/design_review/v7l/opcoes_claro.jpg)
![V7l AR light](../../../_4.2_TileStories_Lab/design_review/v7l/ar_claro.jpg)
![world bars](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/c3_zoom_premium_light.jpg)
![Playful line a](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/c1_line_a_zoom.jpg)

## Proof (after the go)
Sheet per page × look: mockup print | Unity opt 1 | opt 2, numbered checks; measured: thread vs ground, rim vs face, face top-bottom ≤ 2 % (flat). Tests: Feature tier + VolumeRuleTests, ThemeShadowTextTests, GlobalSkinGuardTests, ComponentKitViewTests; watcher runs, nudge 0.

## Checklist
| ID | what it says | where in the plan + image |
|---|---|---|
| AT-234 | volume = V7l B line with shine, thicker graded contour, flat face, every look | rule; all rows · paineis_claro, c4p2_study_pl (rejected) |
| AT-233 | flat faces; form only from edges | rule «face flat» · c4p2_study_pl |
| AT-232 | panels B tokens; nested kind; Playful lit ring | panel, level-2, Playful rows · c4p2_item_zoom |
| AT-231 | Guide panel no grain (colours) | out (colour) |
| AT-230 | control drop, no inner shadow | button, disc · c5_ctl_item |
| AT-225 | sub-row D (C8) | out (C8, paused work kept) |
| AT-224 | panels B every look; glow on shadow side | panel, level-2 · c4_panels_item, c4p2_item_zoom |
| AT-223 | controls relief per look (Pl B, Pd A, Yl A + shine opt, Yd A) | button, disc · c5_ctl_item |
| AT-222 | one glass ladder (plate = panel) | out (alpha, not volume); kept |
| AT-221 | palettes | out (colour) |
| AT-216 / AT-217 | world bars neutral glow; gold = CTA + Guide | world bar · c3_zoom_premium_light |
| AT-213 / AT-211 | Playful glass by context; light b / dark a | Playful row · c1_glass_all_* |
| AT-210 / AT-212 / AT-206 / AT-137 / AT-64 | Playful fine-liner a; lighter dark strokes; hand-drawn everywhere | Playful row · c1_line_a_zoom |
| AT-207 | level-2 panel; narrow panels darker | level-2 · c4p2_item_zoom |
| AT-203 | Premium dark glass .94; level-2 identifiable | panel, level-2 · c4p2_item_zoom |
| AT-194 | typed theme shadows | rule «data» |
| AT-150 / AT-152 | one surface kind set; dialog = glass | rule «code» (kinds) |
| AT-139 / AT-140 | glass parts more glow/volume; head buttons glass + volume | panel, disc · c4p2_item_zoom |
| AT-132..135 | track/knob/chosen/glass hooks for Playful | button, Playful · c5_ctl_item |
| AT-108 / AT-77 / MD-686 / MD-688 / MD-148 / MD-166 / MD-185 | raised well and filter panel = solid kind with volume | solid card · opcoes_claro (raised kind follows solid) |
| AT-43 / AT-25 | glows per look; state hierarchy | out (CTA halos, C5) |
| AT-04 | App tab «Style essentials» volume row | rule «Editor» (no new row) |
| ST-53 | light B line with shine, thread 30/26 %, deeper drop | rule; panel, solid · paineis_claro |
| ST-54 | dark chosen #48484E + line 50 % rim 20 % | button · seg_escuro |
| ST-55 | dark panels solid 50+13 %, glass 85+24 % | panel, solid · paineis_escuro |
| ST-56 / ST-46 | Unity ≤ 4 layers | rule «code» (TsVolume = thread, line + rim, drop) |
| ST-57 | «aplicar no Unity também» | whole round |
| ST-42 / ST-43 / ST-07 / ST-06 | earlier volume steps (V7j, V7d) | history; superseded by ST-53/55 |
| ST-44 / ST-45 | solid pieces same volume; dark elevation 45/55/60 | solid card · paineis_escuro |
| ST-87 | light volume softened (rim 45, shine 26, shadow 20) | superseded by AT-234 (newer); question 1 |
| ST-82 / ST-84..86 / ST-88 / ST-89 | glass alphas per role | out (alpha); kept |
| ST-02 / ST-03 | «falta volume, a linha com brilho» | the problem this round fixes |
| ST-10 / ST-12 / ST-18 / ST-33 / ST-34 / ST-36 / ST-38 / ST-41 / ST-50 | Playful lip, hand line, volume option, cream line | Playful row · c1_line_a_zoom |
| ST-22 | Premium segmented raised thumb | button · seg_escuro |
| ST-05 / ST-30 / ST-32 / ST-83 | one glass density; Aurora | out (alpha/effects) |
| ST-04, ST-08/09, ST-11, ST-13..17, ST-19..21, ST-23..29, ST-31, ST-35, ST-37, ST-39/40, ST-47..49, ST-51/52, ST-80/81 | styles, colours, type, wall labels, contrast, contradictions | out (not volume) |
| NB-03 / NB-57 / NB-59 | lit disc with volume; more contour light; bar = glass volume | disc, world bar · ar_claro |
| DC-99 / DC-100 / DC-102 / DC-286 / LY2-29 / LY2-34 | raised ask bar and chips with volume | solid card (raised kind) · opcoes_claro |
| OT-24 / OT-61 / OT-71 / OT-108 / MD-232 | On tap balloons, sub-row raised | out (On tap, C8) |
| PR-28 | dark with volume, no Premium in Playful | rule (per-look tokens) |

## Five answers
1. **Replaces / sits beside.** Theme volume/drop tokens per look: migrated (values replaced in `Theme.default.asset` after the pick). Their body-gradient layers (inset white glow, inset dark foot): deleted (AT-233). ST-87's softened light values: replaced. C4 f37 study cells: deleted once the pick lands (AT-233 applies to f37). TsVolume / VolumeRule / ThemeShadowText: kept, extended (graded colour). Playful lit ring (AT-232) and hand painter: kept.
2. **Ambiguous.** (a) «every look» for Playful vs «never a smooth ring» (AT-206/210) → rec: the hand line stays the contour, the graded light sits inside it. (b) ST-87 (softer, [x]) vs AT-234 (stronger) → rec AT-234, newer. (c) AT-223 says Premium dark A; the c5 sheet's REC tag marks D → rec the decision text (A). (d) «thicker» has no number → the option sheet.
3. **First thing the developer sees.** Fresh default = today (defaults unchanged until the pick); he sees the option sheet: decided print | opt 1 | opt 2 per page and look.
4. **Not testable.** «the shine reads» → measured proxies only (thread vs ground, rim vs face, flat face ≤ 2 %); over a live camera only on device.
5. **Missing.** No decided print of flat face + graded thick contour (AT-233 + AT-234 together): the picked option becomes it. The Lab's theme.js still holds ST-87's softened light glass (the Lab is not the reference).

## Built already (kept in the tree unchanged, uncommitted)
- `Runtime/Ui/Components/Surfaces/VolumeRule.cs`, `Runtime/Ui/Theme/Rules/ThemeShadowText.cs`, `Runtime/Ui/Components/Surfaces/TsVolume.cs`: a layer colour may be `linear-gradient(top, bottom)`; non-graded output unchanged.
- `Runtime/Ui/Components/Buttons/Buttons.uss`: Playful buttons/discs read the `control` kind (Playful theme sets none, so nothing changes).
- `Dev/ComponentGallery/ComponentGalleryVolStudy.cs` (f38): its values came from the void brief text; rewritten to this plan after the go.
- Tests: `DemoPagesGalleryTests` + `Prints_VolDemo`, `Prints_VolOptions`, `Prints_VolBounds`; `VolumeRuleTests` graded test; `ThemeShadowTextTests` graded asserts (not run yet).
- Before prints: `TileStories/TestEvidence/U-CL/vol/before/` (run 12:06, 2/2 passed).
