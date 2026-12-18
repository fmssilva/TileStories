# U-CL KIT-AUDIT · plan sheet (STEP 1, plan gate)
AT-261 (dev 18 Dec): before anything is propagated, the App-tab kit is (1) one clean set of global tokens whose STYLE values equal the final mockups, (2) one component per role, bigger components built from base ones, old variants gone, (3) one demo page per mockup screen. Sizes/spacing are not targets (AT-260). U-CL PROPAGATE waits for this round.

**Reference (never the Lab):** V12 final `at1/v12/v12_mock.html?final=1` = `v12_tokens.js` TK (Theme HEAD of b41ca06, 17 Dec 16:12) › TK_V10A (AT-244/245) › TK_V12D (AT-252/255) › TK_AT253, plus the page's named CSS recipes (`.well.deep`, `.v::after` glint line, `.c3` faces); V11 `at1/v11/v11_mock.html` CSS look layers (Guide/CTA: `--L1..3`, `--crw`, `--chalo`, `--fLive`, `--handN`); AT-258 (decided on the Unity option sheet `u_cl/v11_glint_options_yd.jpg`, `v11_edges_*`). Faces are compared **seen-equal**: Unity stores the alpha that renders like the mock's sRGB blend in Unity's linear blend (`plans/U-CL-GUIDE/seen_alpha_v11.py`, `unity_ahead_tokens.md` row «--ts-glass-panel …»).
**Tools made for this round (re-run for the after table):** `parity.py` (+ `resolve.py`, `load.py`) in this folder: resolves every token per look from `Theme.default.uss` (CSS cascade) + the asset's shadow lists, compares with the mock layers → `parity_before.tsv` (2 211 rows: 1 686 equal, 163 differ, 361 no mock value, 1 missing).

## 0. Base (what exists, paths)
| Area | Owner | Count today |
|---|---|---|
| Theme | `Services/Runtime/Resources/TileStories/Themes/Theme.default.asset` → `Ui/Theme/Generated/Theme.default.uss` (4 949 lines); Unity-ahead rows `Editor/Theme/ThemeTableImport.cs` `UnityAhead` + `design_review/unity_ahead_tokens.md` | **1 142** token names, 164 families; **89 face tokens in 61 distinct values** (pl) for 4 decided faces; **17 volume kinds** in the asset + 7 USS-only kinds |
| Kit | `Services/Runtime/Ui/Components/` (125 .cs/.uss files, 20 447 lines) | **138** classes, **83** `Ts*` types |
| Demo pages | `Services/Dev/ComponentGallery/` (`ComponentGalleryHarness.Page`, 21 files, 9 450 lines) | **61** pages; 9 study files (C3–C8, Glint, Study, V8 page) |
| Prints | `design_review/at1/u_cl/kit/*.jpg` | 61 pages × 4 looks |
| Fixtures | PlayMode: DemoPagesGalleryTests, KitV12GalleryTests, GuideV11GalleryTests, GlobalsGalleryTests, K10PrintsTests, V8SweepGalleryPrintsTests, ComponentKitViewTests, TimelineGalleryTests, MediaControlsGalleryTests · EditMode: ThemeTokenGuard, ThemeUssStale, ThemeParity, ThemeContrast, GlassRoleGuard, GlassRows, VolumeRule, GlintRule, HandShapeRule, K9bKitValue, KitForms · TestKit guards: GlobalSkinGuard, KitUseGuard, CommandRowsGuard, ControlGuard, PageTopGuard, LiteralGuardSpec, MutableStaticScan | — |
| Editor rows | 1.2.10 Materials › Glass (`GlassRows.cs` exposes `--ts-glass-media` etc.), 1.2.7 Live | rows change only where a face token is retired (step C1) |

## A. Inventory (full rows: the two kit audits, kept in the Architect's session; this table = the marks)
### A.1 Token families — duplicates (D) and dead (X)
| Role (decided) | Kept token | Duplicates / dead today | Mark |
|---|---|---|---|
| panel face (V10A .92 / .94) | `--ts-glass-panel` | `--ts-glass-narrow`, `--ts-glass-plate`, `--ts-navbar-glass` (all = panel; AT-222/252 made them equal) | D ×3 |
| bar face (V10A .88 / .90) | `--ts-glass-bar` | `--ts-app-glass`, `--ts-chevron-face`, `--ts-glass-tab`, `--ts-glass-media` (= bar in pl; Playful light bar still raw .88, see B) | D ×4 |
| disc face (V10A .92) | `--ts-button-glass` | `--ts-glass-over` (old V8 .736/.746/.70, Playful dark old navy 38,46,107), `--ts-chrome-glass`, `--ts-glass-read`, `--ts-glass-firm`, `--ts-subrow-key-face` (dead), `--ts-period-key-face` (transparent, TK_V12D value never landed) | D ×6 |
| nested face (.96 / .94) | `--ts-glass-nested` | `--ts-chip-face` (AT-258 = nested), `--ts-stack-1-face`, `--ts-stack-2-face` (dead) | D ×3 |
| sunk well (`.well.deep`) | `--ts-well-face` + `--ts-well-volume/-drop` | `--ts-commands-item-face`, `--ts-stack-well-face`, `--ts-track-face` (shallow switch well, keep as a well *depth*), `--ts-period-rule` lines | D ×3 |
| solid face | `--ts-panel`, `--ts-bar` | `--ts-chrome-band`, `--ts-sheet-open`, `--ts-period-lit-face` (same value), Playful dark `--ts-panel` = old navy 38,46,107 | D ×3 |
| sheet / stacked glass | `--ts-glass-sheet`, `--ts-glass-stack` | `--ts-chrome-glass-hero` (yd = stack) | D |
| period key edge | `--ts-control-edge` rim | `--ts-period-key-edge` (transparent), `--ts-era-key-edge`, `--ts-subrow-key-edge` | D ×3 |
| volume kinds | glass, nested, control, cta, well, solid, live, track, track-floor, chosen | `raised` (wears «well»: misnamed, 0 clients), `stack-1/-2/-well`, `world`, `knob`, `commands-item/-all` (no `--vol` user), USS-only `subrow`, `c3glow/c3sheen` (study), `topbar-glow` (= a halo), `notice-light-*` ×3 (own kinds of one notice) | X ×9, D ×2 |
| study/option tokens | — | `--ts-chevron-light-face/-alpha/-edge` (AT-250c base: keep), `--ts-chevron-stroke-bold` (keep, V12d), KitOptions `Chevron`, `TitleWeight`, `ButtonShine` (study only, app never sets), `--ts-subrow-v12-*` (name carries a version) | X ×3 options, rename 10 |
| glow (CTA) | `--ts-glow-*`, `--ts-cta-halo` (AT-247) | `--ts-topbar-glow-drop` (none in pl/yl: dead), `TsVoiceRecorder.PaintGlow` own gold radial | D |

### A.2 Kit components — DUPLICATE (D), OLD/unused (O), OWN PAINT (P: should be built from a base part)
| Component | Mark | Evidence (file:line) | Kept / target |
|---|---|---|---|
| **TsNavBar** | P | body painted in Painter2D from `--ts-navbar-glass`/`--ts-bar` (TsNavBar.cs:342-349, 540-580); hard-coded shadow `shade.a *= 0.3f`, 3 offset copies (546-548); chosen disc / Hi = bare elements via `KitPaint` (125-146, 359-384), not TsIconButton | body = panel material (`--ts-glass-panel` + TsVolume glass drop; shape stays NavBarShapeRule −1 cradle, AT-250/252); chosen disc + lit Hi = **TsIconButton** (glass/control; main+Cta) in the cradle |
| Guide item in bars | D ×3 | card bar = TsAvatarButton Azu (NavBarView.cs:107-114) · main bar = ✦ glyph lit by TsNavBar's own HiIcon (AppShellSettings.cs:109, TsNavBar.cs:373-380) · `ItemLook.Face` (TsNavBar.cs:64-66, 226-228; 0 clients, only V12 page:385) · Guide-me card = ✦ disc (DemoV12Cards; mock = Azu, D56) | mock: main bar = CTA disc with ✦ (`v12_final_bars`); card bar + Guide-me card = Azu face (`v12_final_cards`, review D56). Two faces of ONE kit Guide disc: TsAvatarButton (Azu) and TsIconButton main+Cta (✦). Delete `ItemLook.Face` + `.ts-navbar__face` |
| **TsTopBar** | P (surface) | discs are kit TsIconButton/TsChevron ✓ (341-347, 418-425); surface = TsPanelBar own FadePainter (TsPanelBar.cs:89-111); capsule plate own `--ts-glass-bar` (Page.uss:73-92); pinned ground own `--ts-glass-sheet` (Page.uss:61-71); disc glow = TsVolume kind `topbar-glow` (Page.uss:307) | capsule + pinned = **TsSurface** kinds (bar / sheet); disc glow → TsHalo (or nothing: mock head discs carry only the control volume, `v12_final_item`) |
| **TsItemBar** | P | frame = a TsNavBar with Fill glass (TsItemBar.cs:48-92) remapping navbar-glass (Page.uss:100); thumbs own CSS (Page.uss:107-131) vs `TsMediaFrame.Thumb`; mark chip own (122-131) vs TsBadge | frame = TsPanel glass (bar face); thumbs = TsMediaFrame.Thumb; mark = TsBadge tag; Guide = TsAvatarButton ✓ |
| **TsCommandRows** | P/D | floors own `--ts-commands-item/-all-*` faces (Page.uss:137-146) + TsVolume well (148); Banded/One on `--ts-glass-narrow` | row 1 = TsSurface **well** (the `.well.deep` of `v12_final_item`), row 2 on the panel; slots = TsIconButton ✓ |
| **TsChoice** | P | icon disc own `--ts-button-glass` + TsVolume control (Talk.uss:226-235) | icon disc = TsIconButton (glass) or TsAvatarButton (Guide me) |
| **TsVoiceRecorder** | P | plate/pill/lock own `--ts-glass-stack` plates (Talk.uss:133-146, 172-183); own gold radial glow (263-279) | TsSurface `sheet`/stack kind; glow = TsHalo |
| **TsShowFrame** close | P | own dark disc `--ts-frame-close` in a TsPressable (Show.uss:40-50) | TsIconButton plain |
| **TsChevron** | P (minor) | repaints its TsIconButton disc with KitPaint (TsChevron.cs:100-110) | face = `--ts-chevron-light-*` through the TsIconButton face hook (one disc painter) |
| **SubRowView** | P/D | own plates: row `--ts-glass-bar` (Nav.uss:55), well (259-260), era keys `--ts-glass-panel` (331), inner nested (334); keys TsPressable vs **TsPeriodHead** keys (Timeline.uss:247-257) = 2 period-key parts | plates = TsSurface kinds (bar / well / nested); **one period-key part** (raised key, `--vol control`) used by SubRowView and TsPeriodHead |
| TsNotice | D | own volume kinds `notice`, `notice-light-*` (Messages.uss:413-432) | TsSurface solid + one status light; looks `edge`/`tile` = option values the app never picks (O) |
| TsDots pill | P | paints own `--ts-glass-panel` (Messages.uss:116) | TsSurface glass |
| TsRecon | D/O | own dark glass (Messages.uss:357) vs TsBadge tag glass; 0 clients | delete (TsBadge tag) |
| TsPanel.Nested vs kind `nested` | D | TsPanel.cs:41, Surfaces.uss:80-95; Nested 0 clients | keep kind, delete `Nested` |
| TsPanelBar `floating` vs TsTopBar capsule | D/O | Surfaces.uss:185-192, 0 clients | delete `floating`, `side bottom` |
| TsPanelBar glass/opaque | D | `--ts-chrome-band`/`--ts-panel` = surface glass/solid | wear TsSurface kinds; keep its fades |
| Surface kind `raised` | D/O | wears `--vol well` (Surfaces.uss:26-27), 0 clients | rename to `well` (the one well kind, used by SubRow well, command row 1, segmented track) |
| Surface kind `plate` | O | V11 gallery only | delete (AT-222 plate = panel) |
| TsButton kind `cta` | D/O | = tonal + Cta (Buttons.uss:56-57), 0 clients | delete; tonal + `Cta` |
| TsButton `text` vs `soft` | D? | one rule, ink differs (Buttons.uss:47, 53-54); soft 2 clients | Q1 |
| TsButton `Selected`, TsIconButton `Open` | D (alias) | aliases of `Strong` (TsButton.cs:54, TsIconButton.cs:115) | one name `Strong`; client call sites renamed (8 sites, no structure change) |
| TsButton Form=checked vs TsChip on | D (look) | own check (TsButton.cs:56, 90-104) | one checked look: TsButton checked reads the chip's on tokens |
| Fades | D | TsPanelBar, TsTopBar foot line, SubRow mist each run a FadePainter vs TsFade | all through TsFade |
| Gold glows | D | TsVoiceRecorder.PaintGlow, `topbar-glow` vs TsHalo | TsHalo |
| Hit-slop | D (code) | TsIconButton.cs:48-65 ≈ TsChip.cs:49-68 | one copy in TsPressable.TouchBound |
| Tap base bypassed | D (code) | TsAvatarButton, TsTile, TsRecon derive from `Button` | TsPressable |
| Round progress | D | TsProgress ring, TsSpinner, TsCountdownPill ring (all 0 clients) | TsProgress.StrokeArc only |
| Inline wall dot ×3 | D | TsStatusDot `--xs` (0) vs TsText.WallDot vs TsField.Dot alias | TsText.WallDot |
| **Unused types (0 clients)** | O | TsPointer, TsDialog, TsTextPanel, TsChipRow, TsStamp (card re-draws it locally: Play.uss:346-361 → PROPAGATE), TsTile, TsRecon, TsStatusRow, TsCountdownPill, TsSkeleton, TsSpinner | delete, except TsTextPanel + TsStatusRow: built in V12 cycle 3 for the item text panel / AR status mock frames → keep **only if** the client of that screen adopts them (item page, ArStatusPanelView); else delete (Q2) |
| **Unused variants** | O | TsButton size l, roles ×6, tone danger, OverMedia · TsIconButton role play, tone system, LabelRole/LabelWeight · AvatarState Think/Normal, Selected · TsChip OverMedia, Dot() · TsField Form plain/outlined, Material solid, State focus/error/loading/disabled, Error, LabelWords · TsDivider hair · TsList none · TsText roles open/stat/ornament, Align start/end, On picture, Italic · TsProgress segments/ring/CountWords · TsSlider Marks · TsBadge accent/soft/correct/dot · TsNotice Below/Closed (V12d close mark never shown) · FullBalloon TapeBeside/TapeRole · TsMini.Up (no rule) · KitPaint.Edge · TsNavBar Halo · SubRow `--edge-arc*`, `--vol subrow` · TsTopBar compact/Low/SetMinimise/WhereLit/title medium · TsChevron Alert, bold/bold-light looks · TsMaterial balloon · TsSheet Side · TsBubble tails up/left/right, glass, Secret, Floating · TsTimeline Lanes · TsMediaFrame arch/Control/Bleed/Progress/DimOff/Tag/Caption · TsMediaTile Mark · TsHalo Sparks=false | delete (each: 0 non-demo, non-test uses, re-checked by direct grep) |
| Silent bug | — | `ComponentGalleryV12Page.cs:253 new TsPanel("stack-1")` falls back to solid | fixed by the kind list |

### A.3 Demo pages (61) → one demo page per mockup screen
| Mockup screen (reference) | Kept demo page | Old pages it replaces (delete) |
|---|---|---|
| `v12_final_item` | DemoV12Item | DemoItem, DemoCommands, DemoV8 (V8 panel/disc frame now inside the V12 item + V11 pages) |
| `v12_final_alerts` | DemoV12Alerts | (States keeps the catalogue) |
| `v12_final_controls` | DemoV12Controls | DemoSettings |
| `v12_final_cards` (choice + downloads) | DemoV12Cards, DemoV12Downloads → **one page** «DemoV12Cards» with both, as the sheet | — |
| `v12_final_bars` | DemoV12CardBar, DemoV12HomeBar, DemoV12SubRow | DemoSubRow, DemoWorld (its world bar = HomeBar) |
| `v12_final_media` | DemoV12Media1, DemoV12Media2 | DemoGallery, DemoTimeline (Timeline *view* grid AT-209 has no mockup: stays a catalogue section on Timeline) |
| `v12_final_ontap` | DemoV12OnTap | — |
| `v12_final_parts` | DemoV12Parts | — |
| `v11_card`, `v11_chat`, `v11_cta` | DemoV11Card, DemoV11Chat, DemoV11Cta | DemoGuide |
| **Catalogue pages** (one per kit family, no mockup screen; option sheets per rule 8) | Kit, Globals, Controls, Lists, Talk, Overlays, Media, MediaControls, Nav, PageBars, PageMarks, Marks, Fields, States, Avatar, Recorder, Read, Sheet, Timeline, Effects | merge: EffectsDense → Effects (a dense section), HelloRead → Read; Globals vs Kit overlap (Q3) |
| **Templates** (page skeletons, no mockup) | TplSheet, TplFull, TplList, TplForm, TplAr | keep (Refresh: one skeleton per feature on the App tab) |
| **Client previews** (real AppShell views, not kit) | Start, Hello, Choose, Consent, Guardian, Assent, Camera, CameraOff, Downloads, Explore | not kit demo pages: stay as the onboarding client's previews, out of this round's look scope (PROPAGATE group «Onboarding») |
| Study files | — | ComponentGalleryC3Study … C8Study, GlintStudy, ComponentGalleryStudy's option cells (kit options `Chevron`/`TitleWeight`/`ButtonShine`, f12/f13), ComponentGalleryV8Page: delete |
Target: 61 → **≈ 45** pages (15 screen pages, 18 catalogue, 5 templates, 10 client previews; the exact count is reported after).

## B. Token parity (style values; Unity vs mock, per look). Full rows: `parity_before.tsv`.
Legend: **=** equal · **=s** equal seen (stored seen alpha) · **=d** equal to a later decided Unity sheet/mock (ID) · **≠** differs → fix · **n/m** no mockup value (named) · **size** = AT-260, not a target.
| Part · token | pl | pd | yl | yd |
|---|---|---|---|---|
| Base panel face `--ts-glass-panel` | =s .895 (.92) | =s .985 (.94) | =s | =s navy 17,26,72 |
| Panel rim / drop `--ts-glass-volume/-drop` | = | = | = | = |
| Raised/nested face `--ts-glass-nested` | = .96 | =s .965 (.94) | = | =s .955 (.94) |
| Nested drop `--ts-nested-drop` | **≠** U = glass drop (V11 generic) vs V12 TK `0 6px 12px -8px .30` (Q4) | = | = | = |
| Nested line `--ts-nested-line` (Playful) | — | — | =d .60 (AT-258.3) | **≠** .70 vs V11 `--handN` .45 (no AT names .70) |
| Sunk well face/volume/drop (`.well.deep`) | =d (page recipe) | =d | =d | =d |
| Period/era keys face `--ts-period-key-face/-edge` | **≠** transparent vs V12D .92 + rim .40 (dead token; keys wear panel face: Q5) | **≠** | **≠** | **≠** |
| Period rule `--ts-period-rule(-width)` | **≠** 1px line vs mock 0 | **≠** | **≠** | **≠** |
| Bar face `--ts-glass-bar` (+aliases) | =s .845 (.88) | =s .975 | **≠** raw .88 (seen .845) | =s |
| Chevron face `--ts-chevron-face` | =s | =s | **≠** raw .88 | =s |
| Disc face `--ts-button-glass` | = .92 | =s .92 (.925) | = | **≠** .95 vs seen .93 |
| Disc face alias `--ts-glass-over` (+ chrome-glass, glass-read, glass-tab…) | **≠** .736 vs .92 | **≠** .746 | **≠** 255,248,236 .70 | **≠** old navy 38,46,107 .92 vs 17,26,72 |
| Solid face Playful dark `--ts-panel`, `--ts-chrome-band` | — | — | — | **≠** old navy 38,46,107 vs AT-244 deeper navy |
| Control rim/drop `--ts-control-volume/-drop` | = | = | = | = |
| Knob drop `--ts-knob-drop` | missing in Unity (mock has one; dead kind) | — | — | — |
| Chip face `--ts-chip-face` | = | = | =d nested .96 (AT-258.2) | =d? 24,32,80 .94 = V11 `.c3` fNest; `.navy` says 10,16,50 (Q6) |
| Field face/edges | = | = | = | = |
| CTA rim/halo `--ts-cta-*`, `--ts-glow-*` | =d (AT-247/255 cycle 3: halo off in dark, D28/D37) | =d | =d | =d; `--ts-cta-line` .88 =d (G-A row 131) |
| CTA spark `--ts-halo-spark-*` | =d 2.6 / 0 (G-A row 127) | =d | =d | =d |
| Top-bar disc glow `--ts-topbar-glow-drop` | **≠** none vs gold `0 0 16px 3px` (TK) — mock head discs show none → n/m, delete token | — | **≠** | — |
| Glints `--ts-glint-line*`, `-points` | =d A (AT-258.1) | =d | =d | =d |
| Glint corner arc `--ts-glint-stroke` | — | — | =d .9 (G-A row 131) | — |
| Hand line `--ts-outline`, `--ts-hand-*` | = | — | = | **≠** .88 vs TK solid 255,248,236 (V11 page `--hand` .88: =d V11) |
| Guide lights `--ts-live-light-1..3`, frost, ground | =d V11 `--L1..3` | =d | =d | =d |
| Comet width `--ts-live-comet-width` | **≠** 3px vs V11 `--crw` 2px (AT-247 row says 3) | **≠** vs 1.5px | = | = |
| Accent `--ts-accent` / `--ts-on-accent` | = | = | = | **≠** ivory 226,216,198 / 26,18,6 vs AT-253 sky #93B5EE / navy #10173A |
| Sizes (`--ts-button-pad`, `--ts-chip-height/-radius`, `--ts-navbar-inset/-label`, `--ts-size-chip`) | size | size | size | size |
| n/m (98 names): `--ts-live-cloud-*`, `--ts-notice-*`, `--ts-stack-*`, `--ts-track-*`, `--ts-subrow-v12-*`, `--ts-textpanel-*`, `--ts-chip-disc*`, `--ts-balloon-tag-*`, `--ts-cta-volume/-drop/-star`, `--ts-hand-nested`, `--ts-glint-line-width`… | named one by one in the after table (decided after b41ca06 → each with its AT row) | | | |

**Differs today, real (to fix): 11 families** — disc-face aliases (4 looks), Playful dark old navy (solid + disc), Playful light bar/chevron raw alpha, Playful dark disc .95, accent yd (AT-253 never applied), period key face/edge + rule, nested-drop pl, nested-line yd, comet width pl/pd, topbar glow (dead), knob drop (dead).

## C. Fix list (STEP 2, in this order; one Unity owner; theme edits through the asset + regenerate)
**C1 · Tokens: one per role, mock values**
1. Re-value: `--ts-accent`/`--ts-on-accent` yd = #93B5EE / #10173A (AT-253); `--ts-glass-bar`/`--ts-chevron-face` yl = seen .845; `--ts-button-glass` yd = seen .93; Playful dark solid faces (`--ts-panel`, chrome-band) = 17,26,72 navy family (AT-244); `--ts-period-rule-width` 0 (mock has no rule); after Q4–Q6 the three open values.
2. Merge the face aliases into the 4 faces + well + sheet/stack (A.1): every theme role (`role:` in the asset), kit USS and the 3 client uses (`ArStatus.uss` glass-over, `OnTapView.cs` glass-read, `GlassRows.cs` glass-media → Editor row 1.2.10 re-points to `--ts-glass-bar`) re-pointed to the kept token; retired names removed from the asset, `ThemeTableImport.UnityAhead` and `unity_ahead_tokens.md`; ThemeTokenGuard gets a **retired-names list** (a use = red).
3. Delete dead tokens/kinds: `stack-1/-2/-well`, `world`, `knob`, `commands-item/-all` volumes, `--ts-topbar-glow-drop`, `subrow` + `c3*` kinds, `--ts-period-key-*`/`--ts-era-key-edge`/`--ts-subrow-key-*` (→ the one key part's `--ts-control-*`), KitOptions `Chevron`/`TitleWeight`/`ButtonShine` + their USS; rename `--ts-subrow-v12-*` → `--ts-subrow-*` (no version in names).
4. Re-run `parity.py` → `parity_after.tsv`: every style row = / =s / =d (ID) / n/m (named) / size.

**C2 · One component per role** (A.2 «kept/target» column; removed variant → kept one inside the kit, client code compiles)
| Removed | Client today | Maps to |
|---|---|---|
| TsButton `cta` | none | tonal + Cta |
| `Selected` / `Open` aliases | 4 + 4 sites (MediaItemPage, TimeRows, GalleryFilterBar, NavSlots…; listed at STEP 2 by grep) | `Strong` (call site renamed, no structure change) |
| TsPanel `Nested`, kinds `raised`→`well`, `plate` | none / V11 page | kind `nested` / `well` / `glass` |
| TsPanelBar floating, side bottom | none | TsTopBar capsule |
| TsNavBar `ItemLook.Face`, Halo | V12 page only | Guide disc (TsAvatarButton) |
| TsNotice looks edge/tile, Below, Closed | options only (AppDesignSettings default disc) | disc; the V12d close mark goes into the default notice if the alerts mock shows it (it does: `v12_final_alerts`) |
| Unused types/variants (A.2) | none (demo/tests only) | deleted with their demo cells and test cases |
| TsRecon, TsDots pill paint, TsChoice disc, ShowFrame close, recorder plates/glow, SubRow plates, TsItemBar frame/thumbs, TsCommandRows floors, TsTopBar capsule/pinned/glow, TsNavBar body/discs | their clients keep calling the same API | rebuilt inside on TsSurface / TsIconButton / TsAvatarButton / TsHalo / TsFade / one period-key part |
Code health in the same pass: hit-slop once in TsPressable; TsAvatarButton/TsTile/TsRecon on TsPressable; TsStatusDot beat → TsLoader helper; stale comments (Page.uss:135, TsSurface.cs:1, TsPanel.cs:35, EdgeIndicatorView.cs:17/279 literal → `PlateR`).

**C3 · Demo pages** (A.3): delete DemoItem, DemoGallery, DemoSettings, DemoGuide, DemoSubRow, DemoTimeline, DemoCommands, DemoV8, DemoWorld, EffectsDense, HelloRead, the study files and Study option cells; DemoV12Downloads folds into DemoV12Cards; fixtures that print them (DemoPagesGalleryTests, V8SweepGalleryPrintsTests, K10PrintsTests, GlobalsGalleryTests cases) re-pointed to the kept page or deleted with the guarantee named; the `u_cl/kit/` prints of deleted pages removed.

**C4 · Demo pages = the mockup** (style, not pixels: AT-260): fix at the owner the open style items of `review_GA2.md` that are kit-owned and style (Playful hand-line weights/glint arcs D5/D29/D38/D48/D53/D61/N5/N13, N2 pd nested face, N3 era-key glints + olive track D11, N6 lit-disc halo, N8 Guide label ink ≥ 7:1, D32 notice light line, D46 accent glyphs, D47 off-track, D56 Guide-me Azu, N1 clip box, N16 item-bar inside the frame, D27 play badge). Not built parts (D62-D67 balloons/parts, D35/D67 Azu on the wall) = Q7.

## D. Proof plan
1. **Tokens:** `parity_after.tsv` — 0 rows «≠»; every n/m named; the seen faces proven on the sheet (face mean ≤ 6/255, `seen_alpha_v11.py` method).
2. **Duplicates:** before/after counts table (tokens, face tokens / distinct values, volume kinds, kit types, variants, demo pages, study files); grep proof per retired name = 0 outside the retired list; KitUseGuard + ThemeTokenGuard (retired names) + GlobalSkinGuard green, each with **a planted red** (a retired token in a kit USS; a domain painting a disc).
3. **Built from base parts:** a kit-composition test in ComponentKitViewTests: TsNavBar chosen disc is a TsIconButton, TsItemBar frame a TsPanel, TsCommandRows row 1 a `well` surface, TsChoice disc a TsIconButton/TsAvatarButton, TsTopBar capsule a TsSurface (red before C2, green after).
4. **Prints:** every kept demo page re-printed ×4 (gallery fixtures' `[Explicit]` print walks) → sheet mockup | Unity per screen ×4 (`plans/U-CL-V12/v12_sheets.py`, `U-CL-GUIDE/v11_sheets.py`), each viewed by me; diff list per sheet: style item = / fixed / named (sizes out, AT-260). Catalogue pages re-printed ×4 and viewed (no mockup: judged on `30` §3 + the tokens).
5. **Tests (no FULL):** EditMode: the Theme/guard fixtures listed in §0 + K9bKitValue, KitForms, HandShapeRule, VolumeRule, GlintRule (by name); PlayMode: KitV12GalleryTests, GuideV11GalleryTests, DemoPagesGalleryTests, GlobalsGalleryTests, ComponentKitViewTests, TimelineGalleryTests, MediaControlsGalleryTests, + the client fixtures of the 3 re-pointed client files (ArStatus, OnTap, GlassRows) by name; runs per `unity-test-run` (watcher, Unity behind, nudge 0).
6. Contrast floors (AT-260 §4) on the after prints: text ≥ 4.5 (7 Guide/bar labels), edges ≥ 3:1 or = mock.

## E. Decisions checklist
| ID | Says | Where |
|---|---|---|
| AT-217 | gold only CTA, Guide, direction | B CTA/glow rows; C1 topbar glow deleted |
| AT-222 | plate = panel level | A.1 panel aliases; kind `plate` deleted |
| AT-227 / AT-253 | Playful dark Selected = sky | B accent yd ≠ → C1.1 |
| AT-233..240 | V8 glass, rim, drop, glints | B panel/control rows = |
| AT-241 | sizes stay | B «size» rows |
| AT-243 | command rows on glass kinds | A.2 TsCommandRows → well/panel |
| AT-244/245/247 | V10A faces, Playful deeper navy, V11 Guide/CTA | B faces =s; yd old navy ≠ → C1 |
| AT-249/250/252 | deep well, raised keys, nav −1 cradle on panel material | A.2 TsNavBar, SubRow, period-key part; B well =d |
| AT-251 | finals from existing tokens, no new recipes | C1 merges only, no new values except named ones |
| AT-254/257/258 | glints A, chip face, nested line, all-round edges | B glint/chip/nested rows |
| AT-255/256 | V12d decided; App tab first | the whole round |
| AT-259/260 | gates; style not pixels, structure kept | D; C2 «client compiles, same API» |
| AT-261 | this audit | all |
| NB-101 | −1 cradle | TsNavBar shape kept |

## F. Five answers
- **Replaces:** 30+ face tokens → 4 faces + well + sheet/stack (merged); 9 dead volume kinds (deleted); ~70 unused variants and 9–11 unused types (deleted); 11 old demo pages + 9 study files (deleted); own paint in 10 bigger components (rebuilt on base parts).
- **Ambiguous:** which mock wins where V11 and V12 disagree (nested drop, Playful dark nested navy); comet width; whether TsTextPanel/TsStatusRow stay without a client.
- **Seen first (fresh, default):** the same pages; Playful dark gets the sky Selected and the deeper navy on solid parts and discs; Playful light bars slightly more see-through (seen-equal to the mock).
- **Not testable automatically:** «looks right» — proven by the side-by-side sheets I view.
- **Missing:** mock-only parts not built (balloons/parts D62-D67, Azu on the wall) — Q7.

## G. Questions (recommendation taken unless the Architect says otherwise)
- **Q1** TsButton `soft` (grey text button, 2 clients) vs `text` (accent): no mockup shows the grey one → fold into `text`. Rec: fold (the 2 clients get the accent text ink).
- **Q2** TsTextPanel / TsStatusRow (built for the V12 frames, 0 clients): keep them as the item-text and AR-status parts and hand their adoption to PROPAGATE. Rec: keep.
- **Q3** Globals vs Kit catalogue overlap: rec. keep Kit (catalogue), fold Globals' sections in.
- **Q4** nested drop Premium light: V11 (soft generic drop, G-A row 136) vs V12 TK (`0 6px 12px -8px .30`). Rec: V12 (the newer decided page, AT-255).
- **Q5** period keys: V12D named `--ts-period-key-face/-edge` (disc face + control rim) vs Unity era keys on the panel face. Rec: one key part on the disc face + control rim = V12D.
- **Q6** Playful dark chip/nested face: 24,32,80 (V11 `.c3`) vs 10,16,50 (`.navy`, AT-244 deeper navy). Rec: 10,16,50 (AT-244 «deeper navy» applies to every Playful dark face).
- **Q7** mock parts not built (world parts 2-7, category balloon, big place balloon, Azu on the wall): building them is new work outside a cleanup. Rec: named «not built → U-CL V12 parts round», excluded from this round's «looks right».
- **Q8** comet width 3 px (AT-247 Unity row) vs V11 mock 2 / 1.5 px: rec. the mock (2 / 1.5).

## H. Plan sheet images (mock | today's kit print; per screen the page that must match)
| Screen | Final mockup | Kit today |
|---|---|---|
| Item (well, raised discs, item bar, top head) | ![](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_item.jpg) | ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Item.jpg) |
| Alerts (notice, status light) | ![](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_alerts.jpg) | ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Alerts.jpg) |
| Controls (segmented well, switch, slider) | ![](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_controls.jpg) | ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Controls.jpg) |
| Cards + Downloads (choice cards, Guide me = Azu) | ![](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_cards.jpg) | ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Cards.jpg) ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Downloads.jpg) |
| Bars (nav −1 cradle on panel material, home bar ✦ CTA disc, sub-row D) | ![](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_bars.jpg) | ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12CardBar.jpg) ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12HomeBar.jpg) ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12SubRow.jpg) |
| Media filter panel, 2 levels (period keys, well, sub-row) | ![](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_media.jpg) | ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Media1.jpg) ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Media2.jpg) |
| On tap (Playful) | ![](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_ontap.jpg) | ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12OnTap.jpg) |
| 7 parts | ![](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_parts.jpg) | ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Parts.jpg) |
| Guide panel on the card | ![](../../../_4.2_TileStories_Lab/design_review/at1/v11/v11_card.jpg) | ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV11Card.jpg) |
| Guide chat | ![](../../../_4.2_TileStories_Lab/design_review/at1/v11/v11_chat.jpg) | ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV11Chat.jpg) |
| CTA forms | ![](../../../_4.2_TileStories_Lab/design_review/at1/v11/v11_cta.jpg) | ![](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV11Cta.jpg) |
Per component, the design / code / Editor / data line: design = the mock column above; code = the owner in A.2 «kept/target»; Editor = none moves except 1.2.10 Glass rows re-pointed (C1.2); data = none (theme asset only).
