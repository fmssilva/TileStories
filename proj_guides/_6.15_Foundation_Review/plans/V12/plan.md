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

## 8. V12b · revisions after AT-249 (17 Dec) — plan update

**Decided, untouched:** alerts A, controls A, the 7 parts (AT-249). **Base:** the V12 page `at1/v12/v12_mock.html` (one page; the V12 sheets that V12b replaces are re-captured under the same names, the old prints kept as `*_v12.jpg` so the developer sees before | after). **Search (this round):** `decisions/app-tab.md` AT-225/226/243..249; `media.md` MD-127/147/150/167/168/184/185/480/481/637/641 (filter panel + the 2 timeline levels); `ontap.md` OT-01/12/13/19/22/24/97/120..122/128/130/131/133/134; `navbar.md` NB-06/18/20/99/101; Unity `NavBarShapeRule.cs` (today = a fluid **bell bump** rising around the chosen disc: the V12 «C +1» shape, not the −1 cradle); Unity data `places/painting.json` category `royal_government` = **#D97706** (`DefaultCategoryStyles.cs`), the Ribeira Palace's colour.

| # | Change (AT-249 words) | Decided / today image | What the sheet shows (one version, rec, 4 looks unless said) | Owner (Unity) | IDs |
|---|---|---|---|---|---|
| b1 | Item sunk well **deeper**, raised buttons' tops **level with the panel face** | `v12_item` (V12 A), `c6_options_premium_light` D | `v12_item.jpg` again: well depth = disc height (≈ 44 + 6 pt), so the disc tops sit flush with the panel face; inner shadow top edge firmer, light lip below; a side-cut detail (section line) beside one look to prove «flush». No options. | TsVolume kind `well` (depth token) | AT-226, AT-249, AT-233/234 |
| b2 | Segmented Premium ‖ Playful = **the same sunk well**; text-size slider track **visible in the dark looks** | `v12_controls` A, `sweep_settings_after`, `kit/Controls` | `v12_controls.jpg` again: segmented = the b1 well, chosen thumb raised flush; slider track = the same well, thin, with a light lower lip in the dark looks; **track ≥ 3:1 against the panel** measured on the final pixels (non-text). | `Controls.uss` hooks → well kind | ST-22/54, AT-112/133, AT-249 |
| b3 | Nav bar = **today's bar shape**, only the new style (V8 volume, glass, transparency, glints); no options | `sweep_media_after` (card bar), `sweep_world_after` (Home bar), `kit/Nav` | `v12_bars.jpg` again: the card bar (Guide · About · Stories · Media · Games · Visit) with today's bell bump around the chosen disc + the Home bar (Explore · Guide · You), each in V8 (rim along the bell, light line, drop, glass face .94, Playful glints on the hand line); labels ≥ 7:1 as in V12. `v12_bars_opts` deleted. Sub row moves to b5. | `NavBarShapeRule` path + TsVolume rim along it | NB-06/18/20/99, AT-84/89/243, AT-249 |
| b4 | Balloon **keeps its category colour**; On tap in **Playful light + dark** for a real POI (Ribeira Palace) | `sweep_world_after` world_ontap (Yl, Yd), `st1/ontap_media_playful_dark`, `v12_parts` #1 | `v12_ontap.jpg` (new): the Ribeira Palace On tap, Playful light + dark, on the wall: main balloon in the category colour (#D97706) with its eyebrow «Lisbon · c. 1500 to 1755», name + brush highlight, line (S wave) to the marker, the small balloons in paper colours (Guide sun with ✦ CTA, About sky, Media pink, Save mint), ribbon labels; + `v12_parts` #1 redrawn with a category colour. | `FullBalloonView` colour = category | OT-01/12/13/19/22/24/97/120..122/128/130, AT-217, AT-249 |
| b5 | Sub row **in the Media panel**, filter button open, **both timeline levels** | `md-22-filters-open`, `m10_f_d2`, `at1_subrow_maqueta_r11`, `c8_subrow_settings` D | `v12_media.jpg` (new): the Media page (Ribeira Palace) with the filter Field open (MD-168/184/481: one panel incl. line 1); the kind rail = the sub row D (compact, accent line, ⌄ in a see-through disc); the When block = the b1 well with eras + period points; **level 1** (1755 closed, ⌄) and **level 2** (1755 open: «1 November 1755 · 4», 9:40 · 10:00 · 11:00 · 2 Nov) side by side, 4 looks × 2 levels. | `SubRowView` skin + `FilterBar` (Media) | AT-225/219, MD-127/147/150/167/168/184/185/480/481, AT-249 |

![today card bar](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/sweep_media_after.jpg)
![today nav kit](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Nav.jpg)
![today On tap](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/sweep_world_after.jpg)
![On tap Playful dark](../../../_4.2_TileStories_Lab/design_review/st1/ontap_media_playful_dark.jpg)
![filters open, 2 levels](../../../domains/media/screens/md-22-filters-open.jpg)
![filters titled sections](../../../_4.2_TileStories_Lab/design_review/md2_media/m10_f_d2.jpg)
![V12 item (b1 base)](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_item.jpg)
![V12 controls (b2 base)](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_controls.jpg)
![settings today](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/sweep_settings_after.jpg)

**Contrast:** text as V12 (titles/bar labels ≥ 7:1, rest ≥ 4.5:1) + non-text: slider track and well edge ≥ 3:1 vs the panel (dark looks), balloon words on #D97706 ≥ 4.5:1. **Motion:** none new (V12 motion stands).

**V12b questions (recommendation taken unless the GO says otherwise)**
- b-q1 **Balloon in #D97706 sits close to the CTA gold** (AT-217: gold only Guide/CTA). → **Rec:** keep the category colour (the developer's words; it is data, not UI gold); the Guide small balloon keeps the lit ✦ so the CTA still reads apart; words on the balloon in dark ink (≥ 4.5:1 measured); a 1-line note if ΔE to the CTA gold < 20.
- b-q2 **Today's shape = the bell bump** (Unity `NavBarShapeRule`), which supersedes the NB-101 cradle −1 drawn in V12 A. → **Rec:** draw the bump (the developer: «usa a barra mais como está»); NB-101 marked replaced by AT-249 in the report.
- b-q3 **«Sub row style» in the Media panel** — MD-481 says the open filter panel is one panel with no beak/blue line; sub row D has an accent line in arc. → **Rec:** the kind rail wears D (compact keys, accent arc under the chosen), no beak; the When 2nd line keeps MD-167 (⌃ disc on its top edge).
- b-q4 **Well depth flush** may crowd row 1 on small phones. → **Rec:** depth = disc height + 4 pt, row height unchanged (the well eats into the panel's padding, not the content).

**V12b GO (Architect, 17 Dec): q1-q4 as recommended. Built:** `v12_item`, `v12_controls`, `v12_bars`, `v12_parts` (re-captured; V12 prints kept as `*_v12.jpg`), new `v12_ontap`, `v12_media`, `v12_contrast` (+ non-text ≥ 3:1 rows). The V12 option sheets that V12b replaces (`item_opts`, `controls_opts`, `bars_opts`) left the page; their V12 prints stay as history. Category amber `#D97706` vs CTA gold `#F2B544`: ΔE76 ≈ 27 (≥ 20, no conflict note needed beyond the line on the sheet).

## 9. V12c · revisions after AT-250 (17 Dec) — plan update

**Decided, untouched:** item well (b1), controls (b2), the On tap balloon (b4) except its labels, the rest of V12b (AT-250). Same page, same capture; the V12b prints being replaced are kept as `*_v12b.jpg` (before | after).

| # | Change (AT-250 words) | Images | What the sheet shows (one version, rec) | Measure | IDs |
|---|---|---|---|---|---|
| c1 | Nav bar «mantém a afundar»: −1 cradle under the chosen disc; the bell is dropped | `v12_bars_v12.jpg` (V12 A cradle, the base), `at1_navbar_folha_19`, `v12_bars.jpg` (b3 bell, replaced) | `v12_bars.jpg`: the V12 A cradle (bar sinks under the chosen disc, an air ring, V8 rim along the cradle, disc = group colour + soft blur) on the card bar + the Home bar, 4 looks; the Media sheet's card bar follows | every bar label ≥ 7:1 (8 labels × 4 looks) | NB-06/18/20/99/101, AT-84/89/243, AT-250 (AT-249 «as is» replaced) |
| c2 | On tap ribbon labels: light in Playful light, dark in Playful dark | `v12_ontap.jpg` | `v12_ontap.jpg`: ribbons swap — light look = cream tag + dark ink; dark look = navy/ink tag + cream ink, the hand line on the tag in the look's line colour | ribbons ≥ 4.5:1 | OT-22/24, AT-250 |
| c3 | Media filter panel: depth, light and shadow per look so **panel › timeline 1 › sub timeline 2** reads, above all in the dark looks; sub-row chevron discs on a more transparent base, the glyph lighter | `v12_media.jpg` (b5, the base), `md-22-filters-open` | `v12_media.jpg` again, 4 looks × 2 levels: **panel** = raised nested glass (V8 rim + light line + drop), clearly lighter than the page in the dark looks; **timeline 1** = the deep well (dark floor, lit lower lip); **sub timeline 2** = a raised plate inside the well (lighter face than the well, top light line, short drop onto the well floor); chevron discs (the 2nd-line ⌃, the footer ⌃, the field ⌃ glyph) = see-through base (≈ .35 alpha, hairline rim) and a 1.6 px glyph instead of 2.2 | each level's edge vs its parent ≥ 3:1 (panel vs page, well vs panel, sub plate vs well), 4 looks; text as before | MD-127/147/167/481, AT-225/233/234, AT-250 |

![V12 cradle (c1 base)](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_bars_v12.jpg)
![nav bar decided folha 19](../../../_4.2_TileStories_Lab/design_review/at1/at1_navbar_folha_19.jpg)
![V12b bars (bell, replaced)](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_bars.jpg)
![V12b On tap (c2 base)](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_ontap.jpg)
![V12b Media (c3 base)](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_media.jpg)
![filters open, 2 levels](../../../domains/media/screens/md-22-filters-open.jpg)

**V12c questions (recommendation taken unless the GO says otherwise)**
- c-q1 **Unity today draws the bell** (`NavBarShapeRule` bump), so the cradle needs the −1 branch the rule already has (Deformation below 0, `EdgeRise`). → **Rec:** the mockup draws the V12 A cradle; the Unity round sets the bar's deformation to −1 (a value, not new code) and the V8 rim follows the path.
- c-q2 **«chevrons da sub linha»** = which discs? → **Rec:** every chevron disc in the filter panel (the 2nd-line ⌃, the footer ⌃) and the sub row ⌄ disc (AT-225 D) share the one lighter recipe; the Field's ⌃ is a glyph only (no disc), it gets the thinner stroke too.
- c-q3 **3:1 for nested surfaces in the dark looks** may need visible rims. → **Rec:** reach it with the V8 light line on the raised levels (panel, sub plate) and the lit lip on the well, faces stay flat (AT-233); if a level can't reach 3:1 without a hard outline, report the number and the trade-off.

**V12c GO (Architect, 17 Dec): q1-q3 as recommended. Built:** `v12_bars` (−1 cradle, NB-101 stands), `v12_ontap` (ribbons follow the mode), `v12_media` (panel › timeline 1 › sub timeline 2 hierarchy + lighter chevrons), `v12_contrast`; the V12b prints kept as `*_v12b.jpg`. Premium light: the raised levels carry a 1 px ink hairline (the graded rim off on them) to reach 3:1; the dark looks reach it with the light line and the lit well lip.

## 10. V12 FINAL · drawn FROM the global tokens and the kit (AT-251) — plan update

**Rule (AT-251):** no new recipe. Every part reads the Theme tokens of its look — `TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss` blocks `.ts-style-glass.ts-mode-light|dark` (Premium) and `.ts-style-balloons.ts-mode-light|dark` (Playful) + the volume shadow lists `--ts-<kind>-volume/-drop` (`Resources/TileStories/Themes/Theme.default.asset`, kinds glass · nested · raised · control · cta · solid · chosen · subrow · well · picture). **Method:** a small export script writes those values into `at1/v12/v12_tokens.js` (per look, the exact strings); the final page uses `var(--ts-…)` from it, never a literal colour/shadow. Playful = the kit painter (`HandShapeRule`, kinds Box · Pill · Circle · Balloon · Line) with `--ts-hand-normal/-bold/-amp/-lo/-hi/-swell/-corner-thin` + glints `--ts-glint-*` on **every** part (panels, wells, filter levels, chips, tapes/labels, bar). Look proof = the kit print beside each final sheet. Sheets: `v12_final_*.jpg`.

| Component | Unity kit print (copied) | Tokens it copies | New (named, asked by a decision) |
|---|---|---|---|
| Item page | `kit/DemoItem`, `kit/DemoCommands`, `v8_unity_*` | `--ts-glass-panel`, `--ts-glass-volume/-drop`, `--ts-commands-item-inset/-all-inset`, `--vol: control` discs (`--ts-control-drop`), `--ts-cta-volume`, `--ts-chosen-face/-volume`, `--ts-itembar-inset`, hand + glints (Playful) | the sunk well depth (AT-249): `--ts-well-volume/-drop` re-valued as a sunk well (today = AT-108 raised well, md-22) → named in the report as the one value change |
| Alerts A | `kit/Marks`, `kit/States`, `kit/Overlays` | `--vol: solid` (`--ts-solid-volume/-drop`) plate, `--ts-status-0..3`, `--ts-glass-over-ink`, toast = `--vol: glass` | none (the status light = `--ts-status-n` on the plate's lower edge, AT-246 A decided) |
| Controls (+ A13 pill, A2 badge) | `kit/Controls`, `kit/DemoSettings` | `--ts-track-*`, `--ts-knob-*`, `--vol: control`, `--ts-chosen-face/-border`, segmented in the sunk well; pill = `--ts-glass-bar` + `--vol: glass`; badge = `--ts-status-0` | the slider/segmented sit in the AT-249 sunk well (same named value) |
| Cards · Downloads | `kit/Choose`, `kit/Hello`, `kit/Downloads` | `--ts-glass-nested` + `--ts-nested-volume/-drop`, `--ts-chip-face`, progress = `--ts-track-*` | none |
| Nav bar + sub row | `kit/Nav` (shape), `kit/DemoSubRow`, `v8_unity_*` | **`NavBarShapeRule` at −1** (the bell mirrored: crest hugs the disc `HugDegrees` 50°, soft shoulders `ShoulderEase` .55 → the rounded corners), `--ts-navbar-cradle-gap`, `--ts-navbar-glass`, `--ts-navbar-stroke/-hair-width`, `--ts-navbar-disc-raised`, `--ts-chosen-blur-*`, `--ts-navbar-label`, `--ts-navbar-cta-ink`; Playful `--ts-hand-*` irregular line + `--ts-glint-*`; sub row `--ts-subrow-*` (`-line`, `-arc-sweep/-fade`, `-close`, `-close-alpha`, `-row-edge`, `-kind-*`), `--ts-subrow-volume/-drop` | none |
| On tap (Playful ×2) | `sweep_world_after` (world_ontap), `kit/Overlays` | `--ts-mat-balloon/-2/-lip` + category colour (data), `--ts-balloon-string/-bead/-halo/-caption`, tapes `--ts-balloon-tape-h/-pad/-tilt-share/-wave/-tail` on the paper/`--ts-tag` face, `--ts-ontap-ink/-ink-2/-line/-face`, hand line on tapes + balloon | none |
| Media filters (2 levels) | `kit/DemoTimeline`, `kit/Timeline`, `kit/Media`, `md-22` | panel = `--ts-glass-nested` + `--ts-nested-volume/-drop`; timeline 1 = the sunk well; sub timeline 2 = `--ts-glass-over` + `--ts-raised-volume/-drop`; keys `--ts-period-key-face/-edge/-height`, points `--ts-period-face/-edge/-lit-face`, rule `--ts-period-rule/-width`; chevrons `--ts-chevron-face/-light-face/-light-alpha/-stroke-bold` (thin = the kit's light chevron); Playful hand line on each level | the hierarchy (AT-250) = these existing kinds stacked; if a level edge < 3:1 the fix is a token value, named |
| Parts (7) | `kit/Overlays`, `kit/Effects`, `kit/PageMarks`, `kit/Marks` | `Balloon.uss` (`--ts-mat-balloon`), `Edge.uss` (`--ts-edge-glow-depth/-mid-depth/-chevron-inset`), `Mini.uss`, `Show.uss` (`--ts-show-bar-inset`), animated icon (`--ts-family-animate-*`), open row (`Lists.uss`), demo arc (`--ts-demo-hand-*`) | none |

**Sub-timeline ⌃ (AT-251):** centred exactly under the chosen key (1755): x = the chosen point's centre, from the same layout as the points.

**Questions (recommendation taken unless the GO says otherwise)**
- f-q1 **Bar face:** the token `--ts-navbar-glass` is .70-.98 per look; V12 raised the light bar to .94 for NB-99 (labels ≥ 7:1). → **Rec:** draw with the token; if a label measures < 7:1, the fix is one named token value (`--ts-navbar-glass` light → .94), reported, not a local recipe.
- f-q2 **Sunk well vs today's `--ts-well-volume`** (AT-108 raised well with a top light). → **Rec:** AT-249 asks a sunk well: re-value `--ts-well-volume/-drop` (one token, every well user follows), named as the change.
- f-q3 **Hand line strength on small parts** (chips, tapes): the kit uses `--ts-hand-corner-thin` / `HandShapeKind.Pill`. → **Rec:** the same kinds the Unity kit draws on those parts (`kit/Nav`, `kit/Talk` show them), no new stroke.

**Build note (V12 FINAL, GO AT-251):** tokens read from `git show HEAD:` (Theme.default.uss / .asset) into `v12/v12_tokens.js` (`TK` per look + `TK_HAND`), plus one named layer `TK_V10A` (AT-244/245 faces: light panel .92 · nested .96 · bar .88 · disc .92; dark .94/.94/.90/.92; `--ts-gold-ink` #7A5A1E light). Page `v12_mock.html?final=1` draws every phone from those vars (`applyTokens()`); Playful bar line = `--ts-hand-lo/-hi/-amp/-normal` on the `NavBarShapeRule` −1 path. Sheets `v12_final_{item,alerts,controls,cards,bars,ontap,media,parts,contrast}.jpg`, each with its kit prints. Named value changes: AT-249 sunk well (`--ts-well-volume/-drop`), AT-250 filter hierarchy (existing kinds stacked). f-q1: the token bar face .88 passes (lowest label Guide 7.14 light) → no NB-99 value needed. Contrast on final pixels: 246 rows, 0 below (text min 5.27, bar labels ≥ 7.14, non-text edges ≥ 3.12).

## 11. V12d · polish after AT-252 (17 Dec) — plan update

**Decided, untouched:** the nav bar **shape** (`NavBarShapeRule` −1 cradle), alerts A, controls A, cards, the 7 parts, On tap ribbons, filter hierarchy order (AT-250). **Source rule (AT-251, stands):** HEAD Theme tokens (`v12_tokens.js` `TK`) + the named `TK_V10A` layer + the kit looks; a value that must change = a **named re-value of an existing token**, never a new recipe. **Base:** `v12_mock.html?final=1`; the V12 FINAL prints are kept as `v12_final_<x>_before.jpg` so the developer sees before | after; the new ones keep the names `v12_final_<x>.jpg`.

**Search (this round):** `decisions/app-tab.md` AT-226/233/234/243..252; `navbar.md` NB-06/18/20/99/101; `media.md` MD-127/150/167/168/184/481 (period keys, the When line, the ⌃ disc); Unity (read only, HEAD): `Theme.default.uss` `--ts-navbar-glass`, `--ts-glass-panel/-volume/-drop`, `--ts-period-key-face/-edge/-height` (face + edge **transparent** in all 4 looks today: that is why the keys read flat), `--ts-control-volume` (Premium/Playful light = a 2.5 px **gradient rim**, which the FINAL page drops when it maps the token to `box-shadow`: that is why the item buttons lost their volume), `--ts-chevron-stroke-bold` (2.6 · 2.6 · 3.2 · 2.4); `TsVolume`/`VolumeRule` (the gradient rim = an inner ring layer, drawn here with `::before` like the glass rim); kit prints `kit/Nav`, `kit/DemoTimeline`, `kit/Timeline`, `kit/DemoItem`, `kit/DemoCommands`, `kit/Controls`; the V12b well pick `v12_item.jpg` (AT-249/250 b1).

| # | Change (AT-252 words) | Kit print / decided image | Tokens drawn from | Named re-value (the only value change) | Proof on the final pixels | IDs |
|---|---|---|---|---|---|---|
| d1 | Nav bar body = **each look's normal panel material** | `kit/Nav`, `v12_final_bars` (shape), any panel on `v12_final_item` | face `--ts-glass-panel` (V10A .92 light · .94 dark), volume `--ts-glass-volume` (+ its light-look gradient rim, as the panels) + `--ts-glass-drop`; Playful the same painter line (`--ts-hand-*`, `--ts-outline`); disc/labels unchanged | `--ts-navbar-glass` → **= `--ts-glass-panel`** per look (today .736/.746/.70/.90 in HEAD, .88/.90 in V10A); the bar's volume pair → the glass pair (no own bar volume) | crop bar vs panel side by side per look: same face/rim/drop pixels (Δ median ≤ 2/255 on the flat face); 8 labels × 4 looks ≥ 7:1 | NB-06/18/20/99/101, AT-243/251/252 |
| d1b | Stray tick near «Visit» (Playful dark) | `v12_final_bars` (yd, right end) | — | none | cause named in the report (the bar's corner glint at the wrong end / an open end of the painter path), removed; zoom crop before/after | AT-252 |
| d2 | Period keys (Medieval · The Palace · Pombaline · Modern) **more solid, more relief** | `kit/DemoTimeline`, `kit/Timeline`, `md-22` | `--vol: control` (`--ts-control-volume` incl. the light-look gradient rim + `--ts-control-drop`), height `--ts-period-key-height` 36, ink `--ts-ink`, chosen era = `--ts-chosen-face`/`--ts-accent` as the kit | `--ts-period-key-face` transparent → **`--ts-glass-over`** (V10A) per look; `--ts-period-key-edge` transparent → **the control rim colour** (`--ts-control-volume` top line) | key edge ≥ 3:1 vs the well (non-text), key words ≥ 4.5:1; keys read raised above the sunk well in all 4 looks | MD-127/150/167/481, AT-250/252 |
| d3 | Sub-row chevron **glyph bolder** | `kit/PageMarks` (chevron), `kit/DemoSubRow` | base `--ts-chevron-light-face` × `--ts-chevron-light-alpha` (AT-250 see-through, kept); glyph stroke **`--ts-chevron-stroke-bold`** (2.6/2.6/3.2/2.4) instead of the V12c thin 1.4 | none | glyph ≥ 3:1 vs its base; ⌃ still centred under 1755 (x diff ≤ 1 px) | MD-167, AT-250/252 |
| d4 | Item well: **real depth again, buttons with volume and relief, tops level with the face** | `v12_item.jpg` (V12b b1 pick), `kit/DemoItem`, `kit/DemoCommands` | well = `--ts-well-volume/-drop` (AT-249 sunk re-value, stands); discs = `--vol: control` **with the gradient rim restored** (`::before` ring, as TsVolume draws it) + `--ts-control-drop`; CTA = `--ts-cta-*` | the AT-249 well value re-stated (no new token): top inner shadow + light lower lip as V12b b1; depth = disc height + 4 pt | side cut: disc top row = panel face row (± 1 px); well edge ≥ 3:1; disc rim visible (rim row Δ ≥ 3:1 vs disc face in light looks) | AT-226/233/234/249/252 |
| d5 | **The set polished as one** (hierarchy, depth of sub-parts, relief, volume, glints, glass) | all `v12_final_*` + their kit prints | the same token pairs per kind: page → panel (`glass`) → nested (`nested`) → well (`well`, sunk) → controls/discs (`control`, raised) → over plates (`raised`); glints `--ts-glint-*` (Playful) / rim light (Premium) | none beyond d1/d2/d4; the gradient-rim mapping fix (d4) applies to **every** control and solid user (switch knobs, slider knob, seg thumb, Save/Map, bar disc, alert plate) | a depth-ladder strip per look on the contrast sheet: each step's edge ≥ 3:1 vs its parent; every sheet viewed beside its kit print, diff list (empty or each line why) | AT-233/234/243..252 |
| d6 | **Playful dark choice colour = sky** (AT-253; HEAD ivory is the defect) | AT-227, `v11_mock.html` `.lyd --fSel #93B5EE / --onSel #10173A` (V11 Guide panels), `kit/Controls` yd | `--ts-accent`, `--ts-on-accent` (every chosen state reads them: Grid/segmented thumb, ▶ play disc, 1755 key, chosen bar disc, ✓ chips, Light/Dark, M, EN, switch on, slider fill, Save, Let's go) | **`--ts-accent` (Playful dark) ivory rgb(226,216,198) → sky #93B5EE**; **`--ts-on-accent` (Playful dark) → navy #10173A**; in the token layer as a named re-value (`TK_AT253`) | every yd chosen state redrawn; on-accent words/glyphs on sky ≥ 4.5:1 (labels) / 7:1 (titles); sky chosen edge ≥ 3:1 vs its well/panel | AT-227/253 |

![today bar (shape decided)](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_bars.jpg)
![today item (well lost volume)](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_item.jpg)
![the V12b well pick](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_item.jpg)
![today media (flat keys, thin chevron)](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_media.jpg)
![kit Nav](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Nav.jpg)
![kit DemoTimeline](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoTimeline.jpg)
![kit DemoItem](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoItem.jpg)

**4 dimensions:** design = the kinds above, no domain look; code (Unity path, out this round) = `NavBar.uss` reads the glass pair, `Timeline.uss` keys `--vol: control`, `TsVolume` gradient ring for control/solid already exists; Editor = none; data = `design.json › theme` re-values `--ts-navbar-glass`, `--ts-period-key-face/-edge`.

**ID checklist:** AT-226 · AT-227 · AT-233 · AT-234 · AT-243..253 · NB-06/18/20/99/101 · MD-127/150/167/168/184/481 · OT (On tap untouched, re-captured) — each ticked in the report with its print.

**V12d questions (recommendation taken unless the GO says otherwise)**
- d-q1 **Bar = panel material makes the bar more opaque** (.88 → .92/.94). → **Rec:** take it (the developer's words); labels gain contrast; the cradle still reads by its shape and drop.
- d-q2 **Period-key face: `--ts-glass-over` vs `--ts-chip-face`.** → **Rec:** `--ts-glass-over` (exists in all 4 looks, V10A; `--ts-chip-face` is not set in every look in HEAD).
- d-q4 **AT-253 sky also lights the CTA-free «Save» / «Let's go» buttons in Playful dark** (they read `--ts-accent`). → **Rec:** yes, they follow the token (gold stays only CTA + Guide, AT-217).
- d-q3 **The gradient-rim mapping fix touches every control/solid user** (not only the item row). → **Rec:** apply everywhere (one mapping, the token as written), re-capture all 8 sheets.

**V12d build note (GO 17 Dec: d-q1..q4 as recommended):** layers in `v12/v12_tokens.js` after `TK_V10A`: `TK_V12D` (`--ts-navbar-glass` = `--ts-glass-panel`; `--ts-period-key-face` = `--ts-glass-over`; `--ts-period-key-edge` = the control rim colour) and `TK_AT253` (Playful dark `--ts-accent` #93B5EE, `--ts-on-accent` #10173A). **Root cause of the lost volume (d4/d5):** the FINAL page split a shadow list on commas with a regex that broke on the nested `linear-gradient(rgba(...))`, so in both light looks every `.v` lost its gradient rim **and** its whole drop (computed `box-shadow: none`); fixed with a top-level splitter, so the rim and drop come back on every panel, control, disc and plate. Stray tick (d1b) = a second Playful glint stroke drawn at the bar's right end; removed (the kit glint sits top-left only). Sheets re-captured (all 8 + contrast; `_before` copies kept); the item sheet carries a V12b | V12d crop of row 1. Contrast on the final pixels: 250 rows, 0 below; bar labels ≥ 7.5; period-key edges 3.97 / 16.5 / 6.1 / 14.0; Playful dark navy on sky 8.36.
