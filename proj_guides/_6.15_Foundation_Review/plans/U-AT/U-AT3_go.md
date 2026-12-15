# U-AT3 · App tab: every global element at its final mockup default · M+M · skin + guard (two rounds)
Brief for two worker rounds, one file (**Opus · Opus**). Written 14 Dec by the App-tab lead (AT1) from the developer's order AT-61/62 + MD-687 (`decisions/app-tab.md`, `media.md`, 6b30519).

**Why this block exists.** The developer decided the global elements long ago (the Sub-row DC-82/94, the 4 button states AT-25, the bar labels, the panel volume…). Each new domain instance still draws them wrong, because the Unity default is not the mockup and domains patch them locally. This block makes the default right at the owner, deletes the local re-designs, and adds a guard so a domain cannot re-style a global again. After it, a domain only uses the element; an override needs a written decision.

- **Part 1 (U-AT3a):** the guard; **the top bar (E0, AT-65)**; the Sub-row; chevrons; the 4 button states + the chosen contour; the bar labels (main + card) and the bar's chosen shape; panel surfaces + volume (the contract U-MD4c needs); the demo ring; **the group colours (AT-63, in E5) and the Playful hand line (E13, AT-64)**. All four from the AT2 study (`design_review/at1_app_tab.html#at2`, prints `design_review/at2/`), accepted provisionally by the Architect on 14 Dec.
- **Part 2 (U-AT3b):** segmented; chips; veils; the show frame + the camera frame (one corner painter); the Screen ‖ Wall icons; the guard's allow-list down to layout-only lines.

**Order:** after U-FX8, before any other look block (Architect). **U-MD4c runs right after part 1** and reads its contract (§3). Part 2 may run after U-MD4c.

Read it whole first. Then read:
- `decisions/app-tab.md` whole (AT-01..62, the AT1 lines AT-44..60), `navbar.md` whole, `styles.md` ST-04..89, `ontap.md` OT-11..47, OT-71..127, `detail-card.md` DC-18..94, DC-150..216, DC-283, `media.md` MD-155..186, MD-251, MD-335, MD-483, MD-607, MD-629, MD-649, MD-671, MD-680, MD-683..687, `layouts.md` LY2-23..38, `ar-screen.md` AR-13/20;
- the AT1 page `design_review/at1_app_tab.html` (§A table: owners, users, local copies) — your base inventory, re-verified on disk; its **AT2 section** on top = the look reference for E0, E5 colours, E13 (prints `design_review/at2/at2_*.jpg`);
- `navbar.md` NB-61..101 and `media.md` MD-482, MD-539..578 for the top bar (E0); `layouts.md` LY2-32/38 and `detail-card.md` DC-69/96/183/292 (the strip it replaces);
- the MD2 «Revisão Unity» sheets `design_review/md2_media/rev_umd4b1b_md-22.jpg`, `rev_umd4b1b_md-01.jpg`, `rev_umd4b1b_gal_yd.jpg`, `rev_umd12c_best_pl.jpg` and `plans/AUDIT_maqueta_vs_unity.md` (sheets 09, 19).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1: sheet + diff list; never adapt a look; can't match → stop, ask), `unity-playmode-fixture`, `unity-test-run`, `editor-rows` (only if a 1.2.x row changes), `round-close`.

**ctx:** `python tools/ctx.py Services --focus Runtime/Ui/Components Runtime/Ui/Theme` · part 1 adds `python tools/ctx.py Media --focus Runtime/Page` and `python tools/ctx.py Card --focus Runtime/Navigation Runtime/Sheet` (read only: what to delete) · part 2 adds `python tools/ctx.py AppShell --focus Runtime/Onboarding`.

## 1 · The rule of this block
- **The default lives at the owner** (`Services/Runtime/Ui/Components/<Family>/` + its `*Tokens.uss` + the theme). A value the mockup needs that has no cell → a Unity-ahead token with its decision ID (`ThemeTableImport.UnityAdds` + `design_review/unity_ahead_tokens.md`), never a local value.
- **Domains only use.** A domain sheet may place a kit element (position, margin, flex, size from a token), never paint it (colour, background, border, radius, opacity, shadow, font, the state look). Each local re-design found is deleted in this block, or listed with its owner block if it is not a look (layout only).
- **Latest decision wins; good details of earlier prints stay** unless a later line overrides them (cited per element below).
- **Reference = the mockup prints named per element**, never the Lab. Where an element has no Playful/dark print, build those looks from the style lines (ST-*, MD-336/392) and say «built from lines» in the diff list.

## 2 · The elements (inventory; IDs oldest → newest; the last one wins)
Paths: `Ui/` = `Framework/Services/Runtime/Ui/Components/`; prints under `proj_guides/_4.2_TileStories_Lab/design_review/` unless the path says `domains/`.

### E0 · Top bar of panels and pages (part 1, first; AT-65)
- **IDs:** CA-01 → WP-112 → DC-69 (48 pt targets at 0 from the top, 8 pt sides) → DC-96/183 (strip 36 % → 0) → LY2-32/38 + **DC-292** (one strip, FadePainter; Full: the opaque cut, 22 pt ramp) → MD-41/58/95 → MD-229/278/284 → **MD-482** (Panel bar: Gradient · Opaque · Glass) → MD-539/544 (path line, fades at the end) → NB-61..78 → **NB-79..84** (path R, «Home») → NB-89 ❌ → **NB-90** (✕ · title over path · other place · ‹) → NB-95 (path from the 3rd level) → NB-96 (90 → 0, open) → **NB-97** (glass capsule over a picture) → NB-98 (one ✕, capsule at Half only) → MD-554/570 (no subtitle; `PageTopBar` into Services.Ui) → MD-577/578 (disc S 36 / M 44; `on_wall` icon) → AT-45 (head ⌄/‹ = Primary chevron) → AT-52 (the DC-69 margin lives in `PageTopBar`/`TsPanelBar`) → **AT-65** (Dev 14 dez: a global App-tab element, from tokens up) → **AT2 rec.** (this file's look).
- **Prints:** `at2/at2_topbar_phones.jpg` (4 looks, page scrolling under), `at2/at2_topbar_looks.jpg` (4 looks × 5 grounds), `at2/at2_topbar_tokens.jpg`; layout details kept from `ap1_caminho_app/ap1b_head_R_link.jpg` (title over path, the «…» pill, the CTA disc) and `ap1c_half_A_link.jpg` (capsule over the picture).
- **The look (AT2 rec.):** row 48 pt (`--ts-touch-target`), sides 8 pt, discs S 36 (M 44 on Media's item page), gaps 8 pt; left slot (✕ or ‹) · title (`--ts-font-display`, `--ts-size-heading`, one line, «…») + optional path (body 13 bold, `--ts-accent-text`, fades at the end, MD-539) · 1–2 right buttons (the other place = CTA, gold ring + glow; ‹ or ⌄ = `TsChevron` Primary). No line under it. **Surface, chosen by what is under it:** *Page* = the sheet colour at `--ts-topbar-alpha` (0.94 Premium, 0.96 Playful) down to 6 pt under the buttons, then a 22 pt ramp (alpha × 1 → × 0.55 at 35 % → 0) · *Over a picture* = no band; discs and a title capsule on `--ts-topbar-over-media` (rgba(14,12,10,.80); Playful rgba(27,20,70,.82)) + a 38 % → 0 veil behind the status bar only. Premium discs: glass + `--ts-glass-volume/drop` + 1 pt top sheen (`--ts-topbar-sheen`); Playful discs: the E13 line (normal; CTA bold); the band has no hand line. No backdrop blur (UI Toolkit has none).
- **Contrast (sRGB worst case, white or black under; re-measure on the render, linear blending):** page: title ≥ 12.8:1, path ≥ 6.7:1; over a picture: white title ≥ 9.9:1, path ≥ 8.7:1.
- **Owner:** `Ui/Surfaces/TsPanelBar.cs` Top form (one owner); `Ui/Page/PageTopBar.cs` + `Page.uss` become its path client (MD-570); the strip `Card/Runtime/Rules/Sheet/TopStripRule.cs` + FadePainter paint the *Page* ramp. Clients: the card (`Card/Runtime/Sheet/Screen/CardFlowHeader.cs`), the Media pages, Settings, the Guide panel.
- **Today:** the card uses `PageTopBar` with the DC-292 strip; Media pages and Settings have their own heads; no *Over a picture* surface switch.
- **Fix:** the Top form with the two surfaces and the new tokens (`--ts-topbar-alpha`, `--ts-topbar-fade`, `--ts-topbar-sheen`, `--ts-topbar-over-media`; Unity-ahead with AT-65 until the Lab has them); the client says how far its picture reaches and the bar switches surface as the page scrolls past it; the four clients use it and lose their own head paint. Replaces NB-96 and DC-183/292's 36 % → 0; the Full cut (LY2-32) = the *Page* surface.

### E1 · Sub-row (part 1)
- **IDs:** OT-44, OT-45 (short + long stroke, same colour) → OT-46, OT-47 (one row, overflow fog), OT-57/64 (compact: 32 pt visible, 44 touch, icon over word) → OT-71/77, OT-104/105/113/117 (Premium: raised, rounder corners, softer chevron; close on its own row, top right; the line reaches the tip) → OT-127 (Unity strokes same colour/thickness) → DC-18/25/26/53/60/70 (top line = the plate's top border `--ts-chosen-border`; ≥ 12 px between types) → **DC-82** (09 dez, r11 = App-tab default) → DC-89 ❌ → **DC-94** (⌄ 26 pt, 45 % transparent, top-right corner, sitting on the line without cutting it) → MD-145/166/167/185 (the When well, period keys) → MD-483 (Raised/Sunk variants) → **MD-649** (Dev 14 dez: ONE design = DC-82 for every second row: filters, When, types; override only with a written reason) → **MD-687 / AT-61** (dev: «muito off» in the gallery).
- **Prints:** `dc3/d06_sub.jpg` (FINAL, «Visto», DC-94) · `dc3/r11_media.jpg` (DC-82 base: the plate, the type discs, 12 px gaps) · `domains/media/screens/md-22-filters-open.jpg` (the same row as the When block inside the filter panel) · looks: `md2_media/ly_gal_open_s_{pl,pd,yl,yd}.jpg` (surfaces per look; its chevron/line is pre-MD-649 → the line follows d06).
- **Owner:** `Ui/Nav/SubRowView.cs` + `Nav.uss` + `NavTokens.uss` (`--ts-subrow-close`, `--ts-subrow-close-icon`, `--ts-subrow-close-lift`).
- **Today:** the close is `TsIconButton("up","glass","s")` (`SubRowView.cs:104`) = ⌃, with `opacity: 0.6` literal (`Nav.uss:42`), lifted per layout (`:68`, `:83`); the inner rows use a `TsChevron` instead (`Nav.uss:276`): two closes in one element. Period/well looks (`UsePeriodLook`, `UseWellLook`) draw their own plate. Media's kinds rail and When rows are not on the Sub-row (`MediaPage.uss` `.md-page__kinds`, `TimeRows`). Sheet `rev_umd4b1b_md-22.jpg`: the line cut by the ⌃ chip, keys as outline boxes.
- **Fix at the owner:** one look = d06: plate with the accent top line (rounded ends), the close = E2 `TsChevron` Secondary at 26 pt, alpha 45 % as a token (`--ts-subrow-close-alpha`, AT-61, replaces the 0.6), sitting on the line at the top-right corner. The glyph points where the row goes when it closes (rises above the bar → ⌄; opened below its parent, the When/moment row → ⌃). Well and period variants keep their decided parts (MD-166 raised well, MD-185 raised keys) but take the same line and close. Media clients move onto it in U-MD4c (AT-55); here only the default and the deletion of Sub-row look rules outside `Nav.uss`.

### E2 · Chevrons (part 1)
- **IDs:** MD-82/95 (inner pages ‹, never ⌄; ✕ left ‹ right) → MD-96 (panel chevron S 36) → OT-104 → DC-94 → AT-41/42 (edge chevron 26 pt, gold, fading 1.2 s) → **MD-483** (family: Primary = disc, edge, raised, open/close a panel or page · Secondary = face 40 %, no edge, no shadow, open a row / the filter panel · Alert = gold ring + glow, breathes 1.6 s) → MD-531/639 (Mini ⌃ Primary, panel foot ⌃ Secondary) → MD-649 (Sub-row's own close per E1).
- **Prints:** `md2_media/md18_bd_chev.jpg` (the family) · `dc3/d06_sub.jpg` (Sub-row close) · looks: `md2_media/ly_panel_up_{pl,pd,yl,yd}.jpg` (panel chevron).
- **Owner:** `Ui/Page/TsChevron.cs` + `PageTokens.uss:36-39`.
- **Today (AT1, AT-45):** drawn outside it: `Card/…/Visit.uss` `card-locator__chevron`, `card-related__chevron`; `Card/Runtime/Elements/OpenRowView` and `PageFootView` (own glyph); `SubRowView` close (E1); card head ⌄/‹ in `CardFlowHeader` = `TsIconButton`.
- **Fix:** every chevron above = `TsChevron` of its kind (head ⌄/‹ = Primary; rows and Sub-row = Secondary). The card head swap keeps the head's layout (U-AP1c's), only the piece changes.

### E3 · Buttons: the 4 states (part 1)
- **IDs:** AT-22 ❌ → **AT-25** (07 dez: CTA+Selected » Selected » CTA » Normal; Selected = strong painted face; CTA = normal face lit gold, a little bigger and raised) → AT-32 (role hue; Selected = same hue, deeper) → OT-13/26 → DC-55/61 (CTA always gold, never blue) → DC-75/83 → AT-43 (glow values per style × mode) → MD-155/187/251 (only the 4 App states; Selected ✓) → MD-335 (Dev 12 dez: only App-tab tokens/elements) → MD-607/629 («Checked» form waits the dev; `md-page__key--on` = stand-in).
- **Prints:** `dc3/r13_board_cta.jpg` («Visto»: Normal · CTA · Selected · CTA+Selected for Avatar button, Icon button, Bar item, Button, Panel) · looks: `ot4/bu2__{premium,playful,premium_dark,playful_dark}.jpg` (the lit CTA over the camera), `ly2/s01_half_looks.jpg` (bar CTA).
- **Owner:** `Ui/Buttons/` `TsButton`, `TsIconButton`, `ButtonStateRule`, `ButtonStates`, `Buttons.uss`; glow `--ts-glow-*` + `GlowRule` + `TsHalo`.
- **Today:** 8 local «chosen» paints (AT-46: `MediaPage.uss:149`, `Community.uss:35,65`, `Guides.uss:129`, Card `Media.uss:552`, `Play.uss:296`, `SearchUI.uss:207`, `Entry.uss:144`, `Path.uss:98`). Sheet md-22/md-01: the head's Screen ‖ Wall disc is lit gold where the mockup has a plain raised disc; the CTA type key is a gold line without the soft halo r13 shows.
- **Fix:** the r13 board rebuilt as a gallery specimen and matched per look; CTA = ring + soft halo from `--ts-glow-*` (AT-43 values); each local paint → the element with its state (Card/Find/AppShell views use `TsButton`/`TsChip`/`TsSegmented`); `md-page__key--on` stays only as the guard's one listed exception until MD-629. Find why the head disc is lit (a state passed by the page, or the default) and fix it where it is decided.

### E4 · The chosen contour (part 1)
- **IDs:** AT-25 (Selected = strong face) → ST-54 (Premium dark chosen face `--ts-chosen-face` + volume) → MD-185 (chosen key = accent face) → MD-680 (chosen disc ~30 pt) → **MD-687 / AT-62** (Dev 14 dez: the contour of a chosen point = a soft blur, not two lines).
- **Prints:** `domains/media/screens/md-22-filters-open.jpg` (the 1755 disc and the 10:00 disc: accent disc with a soft halo) · `dc3/r13_board_cta.jpg` (the bar item Selected).
- **Owner:** `Nav.uss:273` (`.ts-subrow__stop--on`: `border-color: var(--ts-surface)` = the second line) and any filled chosen disc (`TsNavBar` disc, `TsPointMarker` selected).
- **Fix:** filled chosen discs get one soft blur (`TsHalo` with a new token `--ts-chosen-blur`: alpha · blur · spread per style × mode, Unity-ahead, AT-62), no white border. AT2 look (`at2/at2_bar_colours.jpg`): the blur takes the disc's own colour (the group colour on the bar), about 45 % alpha, 3 pt blur, 2 pt down; Playful: the disc is a balloon in that colour with the E13 line instead of a blur. Ring-form Selected (icon button ring + ✓, r13) is unchanged (see Q2).

### E5 · Bars: the labels and the chosen shape (part 1)
- **IDs:** NB-01/02/05/06 → NB-09/10 → NB-13/18/19/20 (chosen = the bar deforms, cradle −1 default; CTA never deforms) → NB-55/56/58 (✦ CTA ⅓ above, gold icon, darker gold Premium light) → NB-99 (card bar: icons AND labels in the section colour, base tokens, ≥ 7:1; the lit Guide label bold) → NB-100 (✦ labelled «Guide») → MD-228/648/666 (card bar items, Guide gold, Animate colour) → MD21 «Group» default (`md2_media/md21_nav_bars.jpg` A) → **NB-101** (Dev 14 dez: keep the deforming shape, −1 = cradle: the bar sinks under the disc with a ring of space) → **MD-687 / AT-62** (labels in their button's colour; Guide dark gold; the chosen in its group colour and bold).
- **Prints:** `md2_media/md21_nav_bars.jpg` (A · Group) · `domains/detail-card/screens/dc-15-card-navbar.jpg` · `domains/media/screens/md-01-gallery-s.jpg` (card bar in context) · looks: `ly2/s01_half_looks.jpg`, `ly2/s11_one_looks.jpg` (main bar), `md2_media/ly_gal_s_{pl,pd,yl,yd}.jpg`.
- **Owner:** `Ui/Nav/TsNavBar.cs` (`Paint`: labels take the item's `IconToken`, else `--ts-ink-2`; lit = `--ts-accent-text`, lines 352-360), `NavBarLookRule`, `NavBarShapeRule`, `Nav.uss:114-123`; card wrapper `Card/Runtime/Navigation/Screen/NavBarView`.
- **Today:** sheets md-01/gal_yd: labels grey (no `IconToken` reaches the card bar items), Guide label not dark gold, the chosen label ink; the chosen disc sits raised above the bar, not in the cradle NB-101 describes (code default `DepthDefault = -1f`; find which path draws it raised).
- **Fix at the owner:** the default Icon colour = Group for both bars: each item's label = its icon colour (`--ts-family-<group>` base token); the lit Guide label = `--ts-gold-ink` (DC-106; dark modes `--ts-wall-mark`); the chosen label = group colour + bold; the cradle as NB-101 on every bar that uses the default. Contrast ≥ 4.5:1 per label on the final pixels (NB-99 asks 7:1 for the card bar: measure and report).
- **Group colours (AT-63, AT2 rec.; sheet `at2/at2_bar_colours.jpg`):** new base values of `--ts-family-*` (light · dark; Playful uses its mode's values):

  | Group · token | light | dark |
  |---|---|---|
  | About · `--ts-family-about` (teal) | rgb(9,93,97) | rgb(86,212,218) |
  | Media · `--ts-family-media` (blue) | rgb(11,83,159) | rgb(155,198,253) |
  | Animate · `--ts-family-animate` (magenta) | rgb(140,43,124) | rgb(255,166,235) |
  | Stories · `--ts-family-stories` (sepia) | rgb(115,74,46) | rgb(207,194,158) |
  | Games · `--ts-family-play` (coral red) | rgb(163,30,18) | rgb(254,173,174) |
  | Visit · `--ts-family-visit` (green) | rgb(10,97,26) | rgb(135,212,137) |
  | Guide | `--ts-gold-ink` (Playful light rgb(160,120,69)) | `--ts-wall-mark` |

  Measured on the faces (Premium glass over the page, Playful paper, Playful navy): every pair ≥ 0.093 OKLab ΔE in each look (today Animate–Games 0.014); every label ≥ 7.00:1; icon on the chosen disc ≥ 7.31:1 (light ink `--ts-pal-glass-grey-50` on light-mode colours, dark ink on dark-mode colours). Families that join a group take its colour: `ar`, `guides` → media; `community` → play (else AR ≈ About at 0.013). Re-derive each changed family's `-text` (7:1 rule), `-light`, `-light-2` and `-glass` from the new hue by the rule that made today's, and list the values. The main bar keeps neutral icons; its chosen label = the accent in bold (dark modes: the gold, like the lit Guide — accepted for 3 buttons).

### E6 · Panel surfaces, volume and shadow (part 1; the U-MD4c contract)
- **IDs:** ST-05/06/07 → ST-42/43 → **ST-53** (Dev ✅ Premium light B) / ST-55 → ST-44 (solid pieces on the image with the same volume, one Volume switch) → ST-46/56 (≤ 4 layers in Unity) → ST-82/84..89 (one glass per role; no component with its own alpha) → MD-20/166/169 (plates = panel glass; the well = `--ts-sheet-open` face, `--ts-radius-l`, accent line, `--ts-shadow-raised`, edge `--ts-glass-over-edge`) → MD-481 (open filters = one panel including the top row, no beak) → **MD-686** (Dev 14 dez: the filter panel reads as ONE panel with volume and shadow, the When raised; from the App-tab panel tokens).
- **Prints:** `domains/media/screens/md-22-filters-open.jpg` · `v7l/paineis_claro.jpg`, `v7l/paineis_escuro.jpg` (ST-53/55 volume) · `dc3/r13_board_cta.jpg` (Panel row) · looks: `md2_media/ly_gal_open_s_{pl,pd,yl,yd}.jpg`.
- **Owner:** `Ui/Surfaces/TsPanel.cs` (kinds glass · solid · ink; `TsParts.Volume`) + `VolumeRule.cs` + theme cells `--ts-glass-panel`, `--ts-sheet-open`, `--ts-glass-volume`/`--ts-glass-drop`, `--ts-solid-volume`/`--ts-solid-drop`, `--ts-shadow-raised`, `--ts-glass-over-edge`, `--ts-radius-l`.
- **Today:** `GalleryFilterBar` (`MediaGallery.uss` `.md-filters`) is no surface: loose rows on the sheet (sheet md-22); 8 local glass faces in `MediaPage.uss`.
- **Fix:** `TsPanel` gets the decided **raised well** as a kind (`raised`, MD-166 tokens above) and its `solid` kind matches md-22's panel (face, radius, volume, drop) in the 4 looks; a gallery specimen «panel with a raised well». U-MD4c then makes `GalleryFilterBar` a `TsPanel("solid")` with a `TsPanel("raised")` inside — no Media token.

### E7 · Demo ring (part 1)
- **IDs:** MD-156 (hand demo on the Best of) → DC-218 (Demo hand = App-tab component) → **MD-685** (Dev 14 dez: the rings over 3D/360 more transparent).
- **Prints:** `md2_media/m10_b_motion.jpg`, `md2_media/ly_best_c2_{pl,pd,yl,yd}.jpg`; today `md2_media/rev_umd12c_best_pl.jpg`.
- **Owner:** `Ui/Show/TsDemoRing.cs`, `DemoHandRule.RingOpacity = 0.9f` (`DemoHandRule.cs:30`), `Show.uss:67` (`.ts-demo-ring`: rim `--ts-chrome-glass-hero`, face `--ts-on-scrim`).
- **Fix:** measure face and rim alpha at the ring in `m10_b_motion` (write the measure in the report); one value in `DemoHandRule` (or a token if the 4 looks differ). U-MD4c then only checks its Best of print («U-AT3's value»).

### E13 · The Playful hand line (part 1; AT-64)
- **IDs:** AT-01 (hand-drawn frames) → ST-34/35 (generator) → ST-33/50 (Playful dark line in cream) → AT-26/33 (balloon) → **AT-64** (Dev 14 dez: one well-made line for button, bar and panel, normal and bold, no two offset lines, no gaps) → **AT2 rec. A** (`at2/at2_contour_rec.jpg`; options `at2/at2_contour_options.jpg`).
- **The look:** one closed ribbon, no seam (integer wave frequencies along the perimeter), width ±20 % along the line (Lo 0.8 · Hi 1.22), amplitude ~0.75 pt; **normal 2.1 pt** (bar, panel/sheet, normal button, Sub-row line, top-bar discs, bar discs) and **bold 3.4 pt** (CTA, chosen disc). No second line (no «lip» stroke), no breaks. Volume, where a piece needs it, comes from the face (a deeper face or a soft shadow), never a second stroke.
- **No hand line on:** secondary chevrons and the Sub-row ⌄, the guide's chat balloons, chips and filter keys, segmented, toggles, sliders, fields, list rows, media thumbnails, icons, tags and badges, the top bar's band.
- **Owner:** `Ui/Surfaces/HandShapeRule.cs` + `TsRoughFrame.cs` (one painter; `TsHalo` balloon reads it). Today: `Centre` already uses integer frequencies (`Round(per / 170)` …), so the seam and the gaps come from `Gaps` (`Breaks = 1` default) and `Build` draws a second `Ribbon` offset by `Lip`/`LipDx` (the «two lines ~1 mm apart»).
- **Fix:** `Breaks` default 0; `Build` draws the lip as face only (no ink ribbon) or nothing; Lo/Hi to 0.8/1.22 and Lw 2.1 / 3.4 as the two weights (named, e.g. `HandWeight.Normal/Bold`); 1.2.10 Materials › Balloon rows «Line thin/thick» = normal/bold, «Line breaks» goes. `HandShapeRuleTests` is pinned to the Lab's numbers (`Data/hand_shape_lab.json`): regenerate them from the Lab after the Lab's `frames.js` takes the same change (ask the Architect for the Lab change; if it is not in yet, pin the new numbers from Unity with the AT-64 ID in the assert and say so). The guard (§4) also fails a domain `TsRoughFrame`/`HandSpec` with its own Lw/Breaks/Lip.

### E8 · Segmented (part 2)
- **IDs:** ST-22 (Premium thumb raised; Playful pastel per role) → ST-54 (Premium dark chosen face) → SE-02 → MD-186 (compact 44×40, chosen = accent face, Playful never hand-drawn) → MD-264 → MD-480 (always with words) → MD-627/630 (thumb flush, 12 pt sides, count).
- **Prints:** `domains/media/screens/md-01-gallery-s.jpg`, `md-22` (Grid ‖ Timeline) · looks `md2_media/ly_gal_s_{pl,pd,yl,yd}.jpg`, `v7l/seg_escuro.jpg`.
- **Owner:** `Ui/Controls/TsSegmented.cs` + its USS. **Today:** `Entry.uss:131-147` repaints the chosen (ink fill), `SearchUI.uss:89`, `MediaPage.uss:81-83` restyle it. **Fix:** default = prints; local restyles deleted (layout lines may stay).

### E9 · Chips (part 2)
- **IDs:** OT-125 (44 pt hit) → DC-283/316 (one row, never cut, `FitChipsRule`) → LY2-23/34 (chip = raised Field form: lighter face, top light, elevation-2 shadow, no outline; Premium identical) → MD-07.
- **Prints:** `domains/detail-card/screens/dc-03-guide-panel-rest.jpg`, `dc-04-chat.jpg` · looks `ly2/s03_panel_looks.jpg`, `ly2/s04_chat_looks.jpg`.
- **Owner:** `Ui/Chips/TsChip.cs`, `TsChipRow.cs`, `Chips.uss`. **Today:** card chip-likes are plain `Button`s (`.card-audio__chip`, `.card-takeover__chip`, `.nav-chip__*`). **Fix:** default = prints; those views use `TsChip` (AT-46); HitFloor 44 on by default for chips and S icon buttons (AT-54).

### E10 · Veils (part 2)
- **IDs:** DC-99 → DC-112 ❌ → **DC-155** (live veil = the mode's glass, frosted light B in light styles, 70 % dark glass A in dark; blurred panel under) → DC-286 (`--ts-veil-glass`, 6 pt blur; saver = none) → MD-540 (path list: veil + panel) → DC-270 (demo hand veil off).
- **Prints:** `domains/detail-card/screens/dc-05-recorder.jpg`, `ly2/s05_rec_looks.jpg` · `plans/audit_mu/03_path_list.jpg`.
- **Owner:** tokens `--ts-veil`, `--ts-veil-glass`, `--ts-scrim*`. **Today:** veils set in `Show.uss`, `Talk.uss`, `Path.uss`, `MediaGallery.uss`, `MediaPageTokens.uss`, `Entry.uss`. **Fix:** one veil element (`TsVeil`, or a `TsSheet`/`TsPanel` part if one exists: search first) with the DC-155 look; the six sheets use it.

### E11 · Show frame and camera frame — the «moldura» (part 2)
- **IDs:** AR-13 (the AR button's cube inside the 4 camera corners) → AR-20 (searching: 4 corners breathe; found: they open) → DC-130 ❌ → **DC-173/174/196** (camera corners: 3 pt gold CTA + dark line, 28 % of the short side, 12-26 pt) → **DC-210** (one `TsShowFrame` + `ShowFrameRule`) → DC-214/272 (on the wall, projected) → MD-665/667 → **MD-671** (Dev 14 dez: the point's colour when the visitor taps; gold only when the Guide shows) → AT-50 (AT1: the camera page's corners onto the same painter).
- **Prints:** `domains/detail-card/screens/dc-08-show-detail.jpg` (4 looks) · `ly2/s08_show_looks.jpg` · camera frame: `l3f/s1_pl.jpg`, `l3f/s1_yd.jpg` (AR states).
- **Owner:** `Ui/Show/TsShowFrame.cs` + `ShowFrameRule.cs`. **Today:** `AppShell/…/ScanFrameView.cs` + `Camera.uss:129-152` paint their own corners (`opacity` 0.55 literal, own breathe). **Fix:** `TsShowFrame` gains the colour source (gold for Guide · point colour for a visitor tap, MD-671) and a «Scan» look (ink on the scrim, breathe/open from AR-20); `ScanFrameView` becomes its client.

### E12 · Screen ‖ Wall icons (part 2)
- **IDs:** CA-02 → CA-03 (softer toggle) → WP-C5 (open) → MD-277/285 (one pair app-wide; onWall = arrow at 45° entering the tile square) → **MD-334/625** (Dev 12 dez: phone outline + arrow entering) → MD-284 (one head button with the OTHER place's icon).
- **Prints:** `md2_media/ly_icons_{pl,pd,yl,yd} (m9_icon_pl = the Animate icon, not this).jpg`, `md2_media/ly_icons_{pl,pd,yl,yd}.jpg`.
- **Owner:** `Ui/Icons/UiIcons.cs` (`onWall`, `toScreen`, generated). **Fix:** glyphs match the prints at 22/24 pt; the head button wears E3 states (normal by default; see E3 «today»).

## 3 · The contract other rounds read (names fixed now; U-MD4c gates on part 1)
| Element | A domain uses | Tokens behind it (only the owner reads them) |
|---|---|---|
| Top bar | `TsPanelBar` Top form (left slot · title · path · 1–2 right buttons; surface Auto) | `--ts-topbar-alpha`, `--ts-topbar-fade`, `--ts-topbar-sheen`, `--ts-topbar-over-media` (new, AT-65), `--ts-glass-sheet`, `--ts-glass-volume`/`--ts-glass-drop`, `--ts-touch-target`, `--ts-size-heading`, `--ts-accent-text` |
| Sub-row | `SubRowView` (looks: kinds · well · period) | `--ts-accent` line, `--ts-chosen-border`, `--ts-subrow-close`, `--ts-subrow-close-alpha` (new, AT-61) |
| Chevron | `TsChevron(kind: Primary · Secondary · Alert, dir)` | `PageTokens.uss` `--ts-chevron-*` |
| Button states | `TsButton` / `TsIconButton` / `TsChip` / `TsSegmented` + `ButtonStateRule.State` | `--ts-glow-*`, `--ts-chosen-face`, `--ts-accent` |
| Chosen contour | the element's `Selected` state (no domain call) | `--ts-chosen-blur` (new, AT-62) |
| Bar labels + group colours | `TsNavBar` items with their group (`IconToken` = `--ts-family-<group>`) | `--ts-family-*` (AT-63 values, E5), `--ts-gold-ink`, `--ts-wall-mark` |
| Hand line (Playful) | the element's own Playful look (no domain call) | `HandShapeRule` weights Normal 2.1 · Bold 3.4 (AT-64) |
| Panel + raised well | `TsPanel("solid")` containing `TsPanel("raised")` | `--ts-sheet-open`, `--ts-glass-panel`, `--ts-radius-l`, `--ts-solid-volume`/`--ts-solid-drop`, `--ts-glass-volume`/`--ts-glass-drop`, `--ts-shadow-raised`, `--ts-glass-over-edge` |
| Demo ring | `TsDemoRing` (no domain value) | `DemoHandRule.RingOpacity` (measured) |

## 4 · The guard (part 1 writes it; part 2 shrinks its list)
- **One owner with U-AT2.** U-AT2 (§9) also lists the «chosen» guard (AT-46) and the 44 pt floor (AT-54). Whichever round runs first writes them; the other reads «existe: <round>» and only extends. Rec. (Q6): both move here, and U-AT2 keeps AT-49, AT-51 and the node ids.
- **`GlobalSkinGuardTests`** (EditMode, `Framework/TestKit/EditMode/Guards/`, next to `UiKitGuardTests`):
  1. every `.uss` outside `Services/Runtime/Ui/` and `Services/Dev/`: a selector that names a kit class (`.ts-subrow`, `.ts-chevron`, `.ts-navbar`, `.ts-btn`, `.ts-ibtn`, `.ts-seg`, `.ts-chip`, `.ts-panel`, `.ts-sheet`, `.ts-show-frame`, `.ts-demo-*`, `.ts-mini`, `.ts-field`, `.ts-list-row`, `.ts-halo`, `.ts-notice`, `.ts-item-bar`, `.ts-page-bar`; the list read from the kit's folders, never typed twice) may set only layout properties (position, left/right/top/bottom, margin, padding, flex-*, align-*, justify-*, width/height from a token, display);
  2. no local state class in a domain sheet (`--on`, `--chosen`, `--current`, `--selected`, `--checked` on a domain block) — the element's state comes from `ButtonStates`;
  - an allow-list with one reason per line that only shrinks (the `UiKitGuardTests` ratchet pattern). Today's count from AT1: 42 kit selectors in 10 domain sheets (`Entry.uss` 13, `MediaPage.uss` 11, `Main.uss` 6, `GuideStrip.uss` 3, `GuidePanel.uss` 3, `Camera.uss` 2, `OnTap.uss`, `SearchUI.uss`, `PoiCard.uss`, `Choose.uss` 1 each) + 8 local state classes. Part 1 starts the list with what it does not delete; part 2 ends with only `md-page__key--on` (MD-629) and lines whose owner block is named.
- **Planted break, seen red once each:** a `.md-x .ts-subrow__close { opacity: .9 }` line in a Media sheet → red; a `.card-x--on { background-color: … }` in a Card sheet → red.

## 5 · Sheets (one per element × 4 looks, phone portrait)
- For each E1..E12: `tools/sheet.py` mockup | Unity, Premium light · Premium dark · Playful light · Playful dark, phone portrait.
- Unity side: (a) the element in context (the card bar on the card, the Sub-row in the card's Media and in the md-22 panel, the show frame on dc-08's story) and (b) a specimen page in the Component Gallery (`Services/Dev/ComponentGallery`, its 4 looks), a new page **«Globals»** that lays out each element in its states like the mockup boards (r13 states, md18 chevrons, d06 Sub-row, md21 bars). Extend the existing pages if one already holds the element; never a second gallery.
- Mockup side: the prints in §2; a look without a print → «built from lines» + the lines, in the diff list.
- Diff list per sheet: same / not yet → block / wrong → fixed before the report. A look that cannot match → stop, 🔔 with both prints (`visual-check` §1).
- Publish nothing; the Architect puts the sheets in a «Revisão Unity · tab App» section (MD2 rule).

## 6 · Steps
**Part 1 (U-AT3a)**
1. Base inventory: re-verify the AT1 table rows for E1-E7 on disk (owners, users, copies); list per element «existe: <dono>» and every local re-design with path:line.
2. Guard first (§4), red on today's tree, then the allow-list written from what is found.
3. E0 top bar (first: the card, Media pages, Settings and the Guide panel move onto it); E13 hand line (before the sheets, every Playful sheet depends on it); E1 Sub-row + E2 chevrons (one close); E3 states + E4 chosen contour; E5 bar labels + group colours + cradle; E6 panel kinds; E7 ring. Each: owner fix → delete the local copies that are looks → gallery specimen → sheet ×4 → tests.
4. Walk (`visual-check`): the card (Half, Full, Media chosen with the Sub-row; the top bar over the hero and over the page), a Media page and Settings and the Guide panel (top bar), the md-22 panel as it is today (its rebuild is U-MD4c's), the main AR screen bar, the gallery «Globals» page; 4 looks each.
5. Tests; report the contract (§3) as delivered.

**Part 2 (U-AT3b)**
1. E8 segmented, E9 chips (+ HitFloor default), E10 veils, E11 show frame colour + camera frame, E12 icons: same loop.
2. The guard's allow-list down to the named exceptions; the AT1 copies AT-45/46/50/54 closed or handed on with their block.

## 7 · Tests (per part; never CORE/FULL)
- EditMode: `GlobalSkinGuardTests` (new) · `UiKitGuardTests`, `ThemeTokenGuardTests`, `ThemeUssStaleTests`, `GlassRoleGuardTests`, `LiteralGuardSpecTests` (kept green) · `ButtonStateRuleTests`, `DemoHandRuleTests` (MD-685), `ShowFrameRuleTests` (part 2, MD-671 colour), `VolumeRuleTests` (if E6 changes it) · new rule tests only where a rule changes (e.g. the close glyph by direction).
- PlayMode: `ComponentKitViewTests` (the new specimens), the navbar fixtures (labels colour = family token, chosen bold, cradle depth), `CameraFlowSceneTests` (part 2, the scan frame), the card bar/Sub-row fixtures the change touches (name them at STEP 1).
- Every changed default: its old test value moves with the decision ID in the assert message.

## 8 · Out of scope
- The Media filter panel's build (U-MD4c, AT-55), the dock, the card head layout (U-AP1c), the Mini commands (AT-47), the Open row move (AT-48), the «Checked» form (MD-629).
- Any new look: if a print and a decision disagree, the latest decision wins and the diff list says so; if two prints disagree with no decision, stop and ask.

## 9 · Stop condition
- Part 1: E0-E7 + E13 sheets ×4 with filled diff lists, the guard green with its list, the §3 contract delivered, tests green. A U-MD4c-needed item not delivered → say so first in the report.
- Part 2: E8-E12 sheets ×4, the guard list at the named exceptions, tests green.

## 10 · Report
`round-close` + the sheets' paths + the diff lists + the ring measure + the guard's allow-list (count before/after) + every deleted local re-design (path:line).

## 11 · Open questions (recommendation taken; go on)
1. **The bar's chosen shape.** The md-01/md21 mockups show the chosen disc in a pale pill inside the bar; NB-101 (Dev 14 dez) keeps the deforming bar at −1 (cradle). Rec.: NB-101 wins (newest, explicit); the sheet notes the mockup difference.
2. **Scope of the soft-blur contour (AT-62).** Rec.: filled chosen discs only (period/moment stops, point marker, bar disc); the ring-form Selected (icon button ring + ✓, r13 «Visto») stays a line.
3. **«Dark gold» for the Guide label.** Rec.: `--ts-gold-ink` (DC-95/106) in light modes, `--ts-wall-mark` in dark; no new token; contrast measured.
4. **The Sub-row close glyph.** Rec.: it points where the row goes when it closes (above the bar → ⌄; below its parent → ⌃); size, place and softness from DC-94 for both.
5. **Specimen page.** Rec.: one «Globals» page in the existing Component Gallery (4 looks already there), not a new scene.
6. **Overlap with U-AT2** (AT-46 «chosen» guard, AT-54 44 pt floor). Rec.: both ride U-AT3 (they are look guards, next to `GlobalSkinGuardTests`); U-AT2 keeps AT-49, AT-51 and the node ids. If U-AT2 runs first, U-AT3 reads them as «existe».
7. **Top bar surface vs older strips.** AT2 rec. (*Page* = dense band + 22 pt ramp; *Over a picture* = discs + capsule) replaces NB-96 (90 → 0, open) and DC-183/292 (36 % → 0). Rec.: AT2 wins (AT-65 is newest and asks for it); the Full cut of LY2-32 becomes the *Page* surface; the sheet notes the change.
8. **Joined families' colour.** Rec.: `ar` and `guides` take media's values, `community` takes play's (one group = one colour); their own tokens stay as aliases so data keeps its keys.
9. **Playful chosen disc.** Today a marigold balloon for every group; AT2 rec.: a balloon in the group colour (AT-62, one rule in every look).
10. **Hand-line numbers vs the Lab.** Rec.: the Lab's `frames.js` takes the same three changes first and the fixture is regenerated; if the Lab change is not in when part 1 runs, pin Unity's numbers with AT-64 in the assert and report it.
