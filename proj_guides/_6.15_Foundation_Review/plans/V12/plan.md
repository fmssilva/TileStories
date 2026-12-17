# V12 · App tab · every component without a V8 look: mockup study, 4 looks · plan sheet
Worker, 17 Dec · round §9 «V12» (64c89b2) · study only (no Unity, no Lab src, nothing committed, 1 browser) · plan gate: waits for the GO.
Developer's ask (AT-246): «faz página demo … barra afundada … alertas do sistema … versão diferente de CTA talvez … ecrã home como base … todos os restantes componentes em falta» + «para decidirmos rápido».

## 1. Base (what exists)
- **Decided glass = V8 final** (AT-240, in Unity AT-241; values AT-238): graded rim, light line, drop; Playful = + hand line (AT-210) + glints on it; flat faces (AT-233/234).
  ![V8 decided](../../../design_examples/glass_panels/v8_final_DECIDED.jpg)
- **Decided 3 colours = V10 A** (AT-245): faces near solid (light .92/.96/.88/.92 · dark .94/.94/.90/.92), Playful dark deeper navy `rgb(17,26,72)`, gold only Guide + CTA (AT-217), light-look gold text ink `#7A5A1E`; chosen chips = accent (navy · ivory `#E2D8C6` · sky `#93B5EE`, AT-227).
  ![V10 A light](../../../_4.2_TileStories_Lab/design_review/at1/v10/v10_3c_light.jpg)
  ![V10 A dark](../../../_4.2_TileStories_Lab/design_review/at1/v10/v10_3c_dark.jpg)
- **What is off** (SWEEP, `plans/U-CL-SWEEP/off_list.md`): segmented track + thumb, switch/slider track + knob, card kind (Choose/Hello cards, Downloads plate), field button box, sub-row well, nav bar raised disc (bump); notices by design solid (PR-27; the toast's glass at `Surfaces.uss:84` contradicts it).
  ![sweep settings](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/sweep_settings_after.jpg)
  ![sweep entry](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/sweep_entry_after.jpg)
  ![sweep media](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/sweep_media_after.jpg)
  ![sweep world (Home)](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/sweep_world_after.jpg)
- **Kit index** (`domains/app-tab/_kit_index.md`): 81 parts; 7 without a demo page (FullBalloonView, EdgeIndicatorView, TsAnimatedIcon, TsOpenRow, TsMini, TsDemoArc, TsShowFrame).
- **Mockup base to reuse:** `design_review/at1/v10/v10_mock.html` (wall, phone 390, V8 CSS × 4 looks with the V10 A faces, hand painter, glints, `notext` contrast capture `v10_contrast.js`). On the GO it is copied to `at1/v12/v12_mock.html`; V10 stays untouched. The Lab is not the base (rule 7). V11 (Guide panel, running beside) is not touched: the Guide disc/panel appear only as decided V10 A context.
- **References (AT-246, private stock):** `design_examples/controls_alerts/` — sunken toggles (inset track, raised knob) = the base idea for the sunken bar and the tracks; glass keys with a coloured bottom glow = the alert's status light; neon rings / outline sliders = an option only; frosted cards over pastel = card option.

## 2. Feature search
**Queries:** every `decisions/*.md` (live + struck lines) for `afundad|sunken|inset|well`, `toast|aviso|notice|offline|alerta|alert|banner`, `switch|interruptor|toggle`, `slider|deslizador`, `segment`, `Downloads|pack|pacote`, `Choose|choice|TsChoice|Guide me`, `bump|disco levantado|raised disc|chosen disc|hi-face`, `Command rows|AT-208|MD-475/476`; `EDITOR_INDEX.md` 1.2.4 / 1.2.7 / 1.2.10; Unity headers `TsNotice`, `NetworkNoticeView`, `PackOfferView`, `AppUnprompted`, `AppOfflineForms`, `ArStatusPanelView`, `KitOptions`; `git log --all -i -E --grep` same words (25 commits: 03abadc/1464765 C6, 9ae95e3/f485a48 C8, fc16407 AT-132..135 hooks, 7cbed14 U-AT4, a759dff K6, 173b443 K5, ccbeda7 A5 switch); `__mixed_TODOs.md`, `___todo.md`, `domains/app-tab/_todo.md` (nothing open on these looks); Refresh §10.

**Timeline (oldest → newest; newest wins, older details kept unless dropped):**
| Date | ID / print | Kept detail |
|---|---|---|
| 03 Dec | EN-12/14 | unasked things one at a time, system notice first |
| 04-05 Dec | PR-27, PR-31, ST-40/ST-83 | notices **never glass** (solid ink), sheets/dialogs solid; every notice closes (OK or ✕); Playful notices NOT hand-drawn (ST-83 «não avançam») |
| 05 Dec | ST-22, ST-44 | Premium segmented = raised thumb; the toast wears the solid volume |
| 06 Dec | AR-14/16/18/19/20, AR-C1 | AR notices grow from the AR button and go back to it; two-choice notice in one line; icon pulse (slow alive, strong on warn/error), ~5 s; one at a time; ✕ on every AR notice |
| 07 Dec | ST-51, ST-54 | Playful light switch «off» keeps the dark line; Premium dark chosen segment = lit grey + rim |
| 08 Dec | NB-06, NB-18, NB-20, NB-55/56 | chosen = the bar deforms round the chosen disc; the lit CTA doesn't deform; one depth slider −1..1 |
| 10 Dec | DC-118 | full card with a section chosen: the Unity bar as is (raised disc deforming the bar) |
| 11-12 Dec | MD-148/150/166, MD-475/476, MD-247 | When block = Sub-row well (sunk default; raised/glow options; MD-166 then made raised the default); item page two floors (item's commands · gradient rule · base bar of commons, 4 fixed slots right, On the wall CTA); item bar at the foot |
| 14 Dec | AT-67, AT-69/76/84/89/90, NB-101 | no hand line on switches/segmented/chips; bar chosen = raised disc in group colour + soft blur; depth −1 = the cradle (bar sinks under the disc, a ring of air) |
| 14 Dec | SE-02, SE-18, EN-21 | segmented too narrow → list; Your visit = Downloads; Entry only App-tab pieces (language = Segmented) |
| 15 Dec | AT-112, AT-132/133 | Playful segmented wears the hand line (newer than AT-67 for segmented); relief hooks on track/knob/chosen exist, no tokens set |
| 16 Dec | AT-155, AT-161, AT-165, AT-201, AT-208 | Choose/Hello = paper page; a notice's text action underlined; notice status dot info/warn/ok; notice look = kit option (disc · edge · tile); item rows must read clearly separate |
| 17 Dec | AT-217, AT-221/227 | gold = CTA + Guide only (chosen, segmented, accents non-gold); dark accents ivory / sky |
| 17 Dec | AT-219, **AT-225** | Sub-row = r11 + DC-94; **D compact**, ⌄ glyph bolder, disc see-through, Playful dark blue |
| 17 Dec | **AT-226** | **Command rows D = row 1 in a sunk well**, less inner shadow at the top, no labels by default |
| 17 Dec | AT-230, AT-233/234, AT-238/240/241 | Premium light control drop (also knob drop); flat faces, relief from edges; V8 decided |
| 17 Dec | AT-243 | command floors wear glass; nav bar body V8; Playful chosen disc control volume |
| 17 Dec | **AT-245**, **AT-246** | V10 A 3 colours; this study |

**Found, brief missed:** **AT-226 D** already puts row 1 (the item's own buttons) in a sunk well → it IS the developer's «barra afundada»: the recommended sunken bar = AT-226 D in V8, not a new idea. **PR-27 / ST-83** (notices solid, Playful not hand-drawn) and the existing 1.2.4 row «App-state notices» (inverse plate, docked under the search, looks disc · edge · tile) → the alerts' recommended version keeps them. **AR-14..20, AR-C1, PR-31, EN-12/14** (alert behaviour). **NB-101** (cradle −1 decided) and **AT-112 vs AT-67** (segmented hand line). **MD-148/166** (well look rows exist: 1.2.4 Sub-row › Well look). **AT-227** Playful light Selected «marigold until a pick» — open, and V10 A (decided) shows Playful light chosen = navy.

**Prints opened:** the 5 refs, `v8_final_DECIDED`, `v10_3c_light/dark`, `sweep_media/settings/entry/world_after`, `c6_options_premium_light`, `c8_subrow_settings`, `kit/Marks.jpg`, `at1_navbar_folha_19`, `md-12-item-photo`, `md-31-wall-lost`.

## 3. Duplication audit (one home each; the mockup copies none)
| Element | Unity owner (under `Framework/Services/Runtime/Ui/Components/` unless said) | Note |
|---|---|---|
| Item rows, sunken row 1 | `Page/TsCommandRows.cs` + `Page.uss` `--ts-commands-*`, `--vol` | one home (G-CR guard); well = a TsVolume kind (`VolumeRule` reads inset) |
| Sub-row well | `Nav/SubRowView.cs` + `Nav.uss`; KitOption `SubRowWell` | one home; C8 p2 WIP paused in the tree |
| System alerts | `Messages/TsNotice.cs` (kinds system/toast, statuses info/warn/ok, looks disc/edge/tile) + `KitOptions.Notice`; clients `AppShell/Runtime/Notices/NetworkNoticeView`, `PackOfferView`, `Wall/.../ArStatusPanelView`, slot `AppUnprompted` | one home confirmed; AR panel = TsPanel (A2) |
| Switch / slider / segmented | `Controls/TsSwitch`, `TsSlider`, `TsSegmented` + `Controls.uss`; tokens `--ts-track-*`, `--ts-knob-*`, `--ts-chosen-*` (AT-132/133 hooks) | one home each |
| Choice cards | `Talk/TsChoice.cs` on `TsSurface` card kind (`Surfaces.uss`) | one home |
| Downloads plate | `TsSurface` card kind (`ts-downloads-plate`, Settings) | the plate is the card kind; no own look |
| Nav bar raised disc | `Nav/TsNavBar.cs` + `NavBarShapeRule` (bump painted by the rule) | volume on the bump = code (off list) |
| The 7 no-demo parts | their files in the kit index | gallery page owed (Unity round, not here) |

## 4. Components: decided image + what the page shows + 4 dimensions
Each sheet: **A RECOMENDADO first, 4 looks** (Premium light · Premium dark · Playful light · Playful dark); options **B, C only in Premium light + Playful dark** (as V10), one «why not» line each. Phone 390 × 844, 2×.

| # | Component | Decided print(s) | Sheet: A (rec) · B · C | design | code | Editor | data |
|---|---|---|---|---|---|---|---|
| 1 | **Item page** (item panel + row 1 the item's buttons + row 2 commons + item bar) | `md-12-item-photo` (layout, MD-475/476/247), `c6_options_premium_light` col D (AT-226), V8/V10 A | `v12_item.jpg`: **A = AT-226 D in V8**: row 1 in a sunk well inside the panel (inset from the edges only: darker top inner edge, light lower lip, flat face, AT-233), its V8 discs raised in it; gradient rule; row 2 = the V8 glass floor with On the wall lit CTA; no labels (AT-226) · **B** deep soft inset (ref sunken toggles: wider well, rounder lip, discs as knobs) · **C** groove: the well runs edge to edge of the panel (open sides, one engraved line top) | sunken = the panel's own well kind, never a domain look | `TsCommandRows` row-1 floor wears TsVolume kind `well` | 1.2.4 Command rows › Row 1 look (Sunk (default) · Deep · Groove) — the row exists as a kit option only if B/C picked | `design.json › theme` `--ts-well-volume/-drop` per Theme × Mode |
| 2 | **System alerts** on Home | `sweep_world_after` (Home frame), `kit/Marks.jpg` (today's notice), 1.2.4 «App-state notices», PR-27 | `v12_alerts.jpg`: 6 states: offline · download (pack offer + progress) · AR lost · camera permission · error · success (back online). **A = «status light»**: the decided solid inverse plate (PR-27) docked under the search, now with the V8 solid rim + drop (ST-44) and a soft light along its bottom edge in the status colour (ref glass_keys: the CTA's lit language, never gold); status disc look; ✕/OK (PR-31); blocking ones (permission, AR lost) = the same plate grown into a panel with two buttons in one line (AR-16) from the AR disc (AR-14) · **B** toast pill: one line above the nav bar, status dot pulse (AR-18), auto 5 s · **C** «status ring» glass (ref neon rings: V8 glass panel, a ring disc in the status colour) — contradicts PR-27, shown as the developer's «different CTA» idea | alerts read as the app talking, never as a place | `TsNotice` new state light (`--ts-notice-light-*`); no new part | 1.2.4 Toast and banner › App-state notices (+ «Status light» On/Off if A) | `app.design:components.notice` |
| 3 | **Switch · slider · segmented** | `sweep_settings_after` (frame), `c8_subrow_settings` (today's controls), ST-22/51/54, AT-112/132/133 | `v12_controls.jpg` (Settings demo frame): **A = sunken track + raised V8 knob**: the track a small well (same kind as #1), the knob the V8 control volume (rim + light line; Playful glints on the hand line), on-fill = accent (navy · ivory · navy · sky, AT-227/217); segmented = sunken track + raised chosen thumb (ST-22/54, AT-133), Playful hand line on the track (AT-112) · **B** flat hairline track (today's form) + V8 knob · **C** outline track with a point light on the rim (ref neon sliders) | one track kind for the three | `Controls.uss` sets the existing `--vol: track/knob/chosen` hooks | none new (1.2.4 rows exist) | `--ts-track-*`, `--ts-knob-*`, `--ts-chosen-*` per Theme × Mode |
| 4 | **Entry choice cards** (Pick a look, Guide me / On my own) | `sweep_entry_after` (choose, hello) | `v12_cards.jpg` part 1: **A** = V8 nested card (level-2 kind) on the paper page, chosen = accent ring + ✓ disc (non-gold) · **B** raised solid card (V8 solid) · **C** frosted card over soft pastel blobs (ref) | card kind = nested | `TsSurface` card → nested volume | none | theme tokens |
| 5 | **Downloads plate** (4 states) | `sweep_settings_after` (downloads) | `v12_cards.jpg` part 2: **A** = V8 panel (level 1) on the page, progress = kit TsProgress, Download = V8 button · B/C = as #4 | — | `TsSurface` card kind | none | — |
| 6 | **Nav bar with the raised chosen disc** | `at1_navbar_folha_19` (DC3 b01 maqueta), V10 A bar, NB-06/18/101, AT-84/89 | `v12_bars.jpg` part 1: **A** = cradle −1 (decided) with the V8 rim running round the cradle, the disc = V8 control volume in the group colour + soft blur; Guide lit CTA not deforming (NB-18) · **B** depth 0 (disc floats, bar straight) · **C** depth +1 (bump) | — | `TsNavBar` + `NavBarShapeRule`: volume follows the painted shape (code, Unity round) | 1.2.4 Navigation bar › Depth (exists) | `nav.depth` |
| 7 | **Sub row** | `at1_subrow_maqueta_r11`, `dc3/d06_sub`, `c8_subrow_settings` D (AT-225) | `v12_bars.jpg` part 2: **decided D compact** drawn in V8 (well = #1's kind, ⌄ bolder glyph, see-through disc, Playful dark navy not purple) — no options, «Visto» to confirm | — | `SubRowView` (C8 p2) | 1.2.4 Sub-row › Well look (exists) | — |
| 8 | **The 7 parts without a demo page** | FullBalloonView OT-107/116 (`sweep_world_after` on tap Playful); EdgeIndicatorView DC-178/272; TsAnimatedIcon MD-137; TsOpenRow AT-48; TsMini `at1_mini_folha_09`; TsDemoArc AT-170; TsShowFrame `at1_showframe_dc08` | `v12_parts.jpg`: each in V8 × 4 looks, no options (decided looks; gold only where AT-217 keeps it: show frame, edge guide) | — | each its file; a «Parts» gallery page owed in Unity | none | — |

**Decided prints per component (embedded):**
- #1 Item page: `md-12-item-photo` (layout) and `c6_options_premium_light` (column D = AT-226, row 1 sunk well).
  ![md-12 item photo](../../../domains/media/screens/md-12-item-photo.jpg)
  ![C6 options, column D decided](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/c6_options_premium_light.jpg)
- #2 Alerts: Home frame `sweep_world_after` (above) + today's notice `kit/Marks.jpg`.
  ![today's notice](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Marks.jpg)
- #3 Controls / #7 Sub row: `c8_subrow_settings` (controls + D) and `at1_subrow_maqueta_r11` (r11 decided).
  ![C8 sub-row + controls](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/c8_subrow_settings.jpg)
  ![r11 sub row decided](../../../_4.2_TileStories_Lab/design_review/at1/at1_subrow_maqueta_r11.jpg)
- #6 Nav bar raised disc: `at1_navbar_folha_19` (DC3 b01 maqueta, left).
  ![nav bar sheet 19](../../../_4.2_TileStories_Lab/design_review/at1/at1_navbar_folha_19.jpg)
- #8 Mini and Show frame: `at1_mini_folha_09`, `at1_showframe_dc08`.
  ![mini](../../../_4.2_TileStories_Lab/design_review/at1/at1_mini_folha_09.jpg)
  ![show frame](../../../_4.2_TileStories_Lab/design_review/at1/at1_showframe_dc08.jpg)

**GO adds (Architect, 17 Dec):** (1) the prints above embedded; (2) alerts = a varied exploration: ≥ 5 forms on Home — A solid plate + status light (rec), B banner under the search (edge strip), C toast pill above the nav bar, D centred panel (blocking), E status-ring glass (CTA-like), F inline chip by the AR disc — the 6 states each shown at least once; (3) the controls sheet adds the SWEEP pieces with no look yet: the «Through time» pill (A13, `TimeControl.uss`) and the AR head badge (A2, `ArStatus.uss`).

**Add 2 (Architect, 17 Dec) — bar labels NB-99 ≥ 7:1:** V11 measured the bar «Guide» label 4.1-4.6:1 in the light looks (face .88). Done in the nav bar rec: bar face raised to the panel level **.94 in all 4 looks** (`--fBar`); measured: .94 alone left light «Guide» 4.4-4.5 and the role labels 4.7-6.2 (worst pixel = the disc drop + dark tiles). So the light label inks go one step deeper too: new token `--guideLbl` light `#4E380C` (bar Guide label only; the gold text ink `#7A5A1E` elsewhere unchanged), dark `#F6C766`; role inks light `#084A47 / #5A3A18 / #134080 / #7E1F17 / #0F4A24`, dark slightly lighter. Result on the final pixels, rec A: every bar label (Guide, About, Stories, Media, Games, Visit, Explore, You) ≥ 7.8:1 in all 4 looks (`v12_contrast.jpg`).

**Motion** (`v12_motion.jpg`, 3-4 frames + Reduce motion still): alert enters (Effects «Grow» Premium / «Bounce» Playful, from the dock or the AR disc), status light breathes once then rests; switch knob slides; a row-1 disc press sinks into the well.
**Contrast** (`v12_contrast.jpg`): V10 `notext` method on the final pixels, worst pixel under each text: body ≥ 4.5:1, alert titles ≥ 7:1, labels on wells ≥ 4.5:1; status colour vs CTA gold ΔE printed.

## 5. ID checklist (planned; the report repeats it with the print)
| ID | What it says | Where · image |
|---|---|---|
| AT-246 | the study's asks | §4 #1-#8 · all sheets |
| AT-240/241, AT-238, AT-233/234 | V8 decided; flat faces; relief from the edges | every A · `v8_final_DECIDED` |
| AT-245 (AT-244 V10 A) | 3 colours, deeper navy, gold text ink | every sheet · `v10_3c_*` |
| AT-217, AT-221, AT-227 | gold only CTA/Guide; dark accents ivory/sky | chosen fills, alerts (no gold) · #2, #3 |
| AT-226, AT-208, MD-475/476, MD-247 | row 1 sunk well, no labels; rows read separate; 4 fixed slots; item bar | #1 · `c6_options_premium_light` D, `md-12` |
| AT-243 | command floors glass; nav bar body V8; Playful chosen disc control | #1 row 2, #6 |
| PR-27, ST-44, ST-83, PR-31 | notices solid + volume, not hand-drawn, always close | #2 A · `kit/Marks` |
| AR-14/16/18/19/20, AR-C1, EN-12/14 | AR notices from the AR disc, one line two choices, pulse, one at a time, ✕ | #2 A (blocking), B, motion |
| AT-161, AT-165, AT-201 | text action underline; notice status dot; notice look kit option | #2 |
| ST-22, ST-51, ST-54, AT-67, AT-112, AT-132/133, AT-230 | segmented thumb raised; Playful light switch off line; Premium dark chosen grey; hand line rules; relief hooks; knob drop | #3 |
| SE-02, SE-18, EN-21, AT-155 | segmented → list when narrow; Downloads in Your visit; Entry App-tab pieces; paper page | #3, #4, #5 |
| NB-06, NB-18, NB-20, NB-55/56, NB-101, DC-118, AT-84/89/90 | raised chosen disc, cradle −1, CTA not deforming, group colour + blur | #6 · `at1_navbar_folha_19` |
| NB-99 | bar icons + labels ≥ 7:1 both modes | #6 · face .94 + deeper label inks · `v12_contrast` |
| AT-219, AT-225, MD-148, MD-166 | Sub-row D compact; well look rows | #7 · `c8_subrow_settings`, r11 |
| OT-107/116, DC-178/272, MD-137, AT-48, AT-170, DC-173 | the 7 parts' decided looks | #8 |
| AT-231/242 | Guide panel / CTA (V11's) | context only, untouched |

## 6. Questions (recommendation taken)
1. **Alerts vs «a different CTA»** — the alert tells the visitor about the app (offline, AR lost…). PR-27 says never glass; the developer asks for a CTA-like version. → **Rec A:** keep the solid plate (reads over any camera pixel) and give it the CTA's light language in the status colour (bottom light), never gold; C (glass ring) shown beside it.
2. **Warn colour vs CTA gold** — amber «warn» sits next to gold (AT-217). → **Rec:** warn = terracotta/orange measured ΔE ≥ 20 from the CTA gold; printed on the contrast sheet.
3. **Playful light chosen colour on switches/segmented** (AT-227 «marigold until a pick») — marigold reads gold. → **Rec:** navy, as V10 A decided for chosen chips in Playful light; one line on the page.
4. **Sub row** — decided (AT-225 D), C8 p2 paused. → **Rec:** draw only D in V8 to confirm; no options.
5. **Nav bar bump volume** — the bump is painted by `NavBarShapeRule`; TsVolume is a rounded rect. → **Rec:** the mockup draws the V8 rim along the cradle; the Unity round makes the volume follow the shape (code), noted for the Architect.
6. **c8 sheets' Playful dark is purple** (pre AT-221). → drawn navy (AT-221 wins).

## 7. Out
Unity, Lab src, the Guide panel (V11), commits. Outputs only under `design_review/at1/v12/` (page `v12_mock.html`, sheets `v12_*.jpg`). One browser (another worker runs one).
