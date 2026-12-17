# V12 · Architect checklist (plan gate, 17 Dec)
Plan: `plan.md`. Images opened by me: the 7 embedded (v8_final_DECIDED, v10_3c_light/dark, sweep_settings/entry/media/world_after) + the decided prints it names: `u_cl/c6_options_premium_light.jpg` (AT-226 D = row 1 sunk well), `at1/at1_navbar_folha_19.jpg` (nav bar raised disc), `sweep_world_after` (Home + Explore).

| # | Check | Result |
|---|---|---|
| 1 | Every ask of AT-246: sunken item bar · system alerts on Home, varied · switch/slider/segmented · Entry choice cards · Downloads plate · nav raised disc · sub row · 7 parts without a demo page | ✓ 6 sheets |
| 2 | Decided work found, not reinvented: AT-226 D (= the «barra afundada»), NB-101 cradle, AT-225 D sub row, PR-27/ST-83/PR-31 alerts, AT-112 > AT-67 for segmented | ✓ |
| 3 | Recommended first in 4 looks; B/C in Premium light + Playful dark | ✓ |
| 4 | Alerts: «a different CTA» asked by the developer → shown as an option even though PR-27 says alerts are never glass; the developer decides | ✓ q1 (A solid + status light rec, C glass ring shown) |
| 5 | Warn colour apart from the CTA gold (ΔE ≥ 20, measured) | ✓ q2 |
| 6 | Playful dark navy (AT-221), Playful light chosen = navy (V10 A) | ✓ q3/q6 |
| 7 | Contrast on the final pixels; motion strip | ✓ |
| 8 | 4 dimensions per component; Unity path named (NavBarShapeRule for the cradle volume) | ✓ q5 |
| 9 | No Unity, no commit, 1 browser | ✓ |

Add at GO:
- Embed in the plan the decided prints you name per component (c6_options col D, md-12-item-photo, at1_navbar_folha_19, at1_subrow_maqueta_r11 / c8_subrow_settings), not only their names (§3.5).
- Alerts: make the exploration varied as the developer asked: at least 5 forms on the Home (A rec + e.g. banner under the search, toast, centred panel, status-ring CTA-like, inline chip), each with the same 6 states shown at least once.
- Add the SWEEP «off» pieces that have no look yet: the «Through time» pill (A13) and the AR head badge (A2), in the controls sheet.
GO, q1-q6 as recommended.

## V12b gate (plan §8, 17 Dec)
Images opened by me: `md-22-filters-open`, `m10_f_d2`, `u_cl/kit/Nav`, `st1/ontap_media_playful_dark` (+ the V12/sweep ones earlier).
| # | Check | Result |
|---|---|---|
| 1 | AT-249's 5 revisions each a sheet, one version, 4 looks (On tap: Playful ×2) | ✓ b1-b5 |
| 2 | Nav bar «as it is» = today's bump (NavBarShapeRule), only V8 style; NB-101 cradle recorded as replaced | ✓ q2 |
| 3 | Balloon keeps the category colour (Ribeira = amber #D97706); ΔE vs CTA gold noted, ✦ keeps the CTA apart | ✓ q1 |
| 4 | Media filters open at 2 timeline levels (md-22 decided frame), sub row D in the kind rail, MD-481/167 kept | ✓ q3 |
| 5 | Item well flush (buttons' tops at the face), row height kept | ✓ q4 |
| 6 | Dark slider track ≥ 3:1 measured | ✓ b2 |
| 7 | V12 prints kept as `*_v12.jpg` for before/after | ✓ |
GO, q1-q4 as recommended.

## V12c gate (plan §9, 17 Dec)
Images: all already opened by me this day (v12_bars of V12 = cradle, at1_navbar_folha_19, v12_ontap, v12_media, md-22-filters-open).
| # | Check | Result |
|---|---|---|
| 1 | AT-250's 3 revisions, one version each, before kept as `*_v12b.jpg` | ✓ c1-c3 |
| 2 | Cradle −1 back (NB-101); Unity has the −1 branch in NavBarShapeRule (value change) | ✓ q1 |
| 3 | Ribbon labels follow the mode (light in light, dark in dark) | ✓ c2 |
| 4 | Filter hierarchy measured per level ≥ 3:1 vs its parent, faces flat (AT-233); numbers reported if a level can't reach it | ✓ c3, q3 |
| 5 | One lighter chevron recipe for the whole family | ✓ q2 |
GO, q1-q3 as recommended.

## V12 FINAL gate (plan §10, 17 Dec, AT-251)
| # | Check | Result |
|---|---|---|
| 1 | Every component names its Unity kit print + the tokens it copies (the proof table) | ✓ §10 |
| 2 | Values exported from the Theme (uss + asset) into `v12_tokens.js`; the page reads only `var(--ts-…)` | ✓ |
| 3 | Playful = the kit painter stroke (`--ts-hand-*`) on every part, small parts with the kit's thin corners | ✓ q3 |
| 4 | Nav bar = NavBarShapeRule at −1 (rounded cradle, kit/Nav) | ✓ |
| 5 | Only new value named: the sunk well (re-value `--ts-well-*`, AT-249/250) | ✓ q2 |
| 6 | ⌃ centred under the chosen key | ✓ |
| 7 | Bar label 7:1: draw with the token; a failing label = one token value reported | ✓ q1 |
Add at GO: read the tokens from git HEAD (`git show HEAD:<path>`), not the working tree — the U-CL GUIDE worker is editing the Theme now; then apply the decided V10 A face values (AT-244/245: .92/.96/.88/.92 light, .94/.94/.90/.92 dark, the gold text ink) as the one named override layer, since they are decided but not yet in HEAD.
GO, q1-q3 as recommended.

## V12d plan gate (AT-252, AT-253) · Architect, 17 Dec

Images opened: v12_final_bars, v12_final_item, v12_final_media, v12_final_ontap, v12_item (V12b b1 pick), u_cl/kit/Nav, kit/DemoTimeline, kit/DemoItem.

| # | Developer's words / decision | In the plan? | Proof I will check on the sheets |
|---|---|---|---|
| 1 | Nav bar «materiais de painéis normais de cada estilo» (AT-252) | yes, d1: `--ts-navbar-glass` = `--ts-glass-panel`, glass volume/drop pair | bar crop beside a panel crop, same face/rim; −1 cradle shape unchanged; labels ≥ 7:1 |
| 2 | Stray tick near «Visit», Playful dark | yes, d1b | zoom before/after, cause named |
| 3 | Period keys «mais sólidos e com mais relevo» | yes, d2: face `--ts-glass-over`, edge = control rim, `--vol: control` | keys read raised over the sunk well in all 4 looks; edge ≥ 3:1; words ≥ 4.5:1 |
| 4 | Chevron «icon mais bold» | yes, d3: `--ts-chevron-stroke-bold` | visibly bolder than V12c; base stays see-through; ⌃ under 1755 |
| 5 | Item bar: buttons lost volume; deep well, relief, «tudo à face» | yes, d4: cause found (gradient rim dropped by the box-shadow mapping) | looks like the V12b pick (v12_item.jpg) or better; side cut disc top = face ±1 px |
| 6 | The set as one: hierarchy, depth, relief, volume, glints, glass | yes, d5: depth ladder per look | ladder strip; every sheet beside its kit print + diff list |
| 7 | Playful dark choice colour = sky #93B5EE (AT-253) | yes, d6 (TK_AT253 re-value of `--ts-accent`, `--ts-on-accent`) | every Playful dark chosen state sky (Grid, ▶, 1755, bar disc); on-accent navy contrast |
| 8 | Source rule AT-251 (global tokens, no new recipes) | yes: only named re-values of existing tokens | §10/§11 proof table complete per change |

Questions: d-q1 (bar more opaque) yes; d-q2 `--ts-glass-over` yes; d-q3 rim fix everywhere yes; d-q4 Save + Let's go follow `--ts-accent` (sky in Playful dark), gold stays CTA + Guide only, yes.
