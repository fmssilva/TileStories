# U-CL V12 · plan sheet · the V12d components in the App tab, 4 looks (AT-255/256, gate G-A of AT-259)
Worker, 18 Dec (night). Plan gate: nothing compiled, saved under `Assets/` or run before the GO. Order (AT-256): (1) global tokens + kit owners → (2) App-tab demo frames = the V12d sheets → (3) mockup | Unity | |diff| sheets ×4 + diff list → G-A. Clients = U-CL PROPAGATE (out).
`V` = `../../../_4.2_TileStories_Lab/design_review/at1/v12/` (V12d, commit aa47edd, the only look reference: `v12_mock.html?final=1` + `v12_tokens.js`) · `K` = `../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/` (today's Unity kit prints, contrast only).

## 1. Base (read on disk, HEAD aefc554 + the tree)
| piece | owner today (under `TileStories/Assets/Framework/Services/`) | state |
|---|---|---|
| theme tokens | `Runtime/Resources/TileStories/Themes/Theme.default.asset` → `Runtime/Ui/Theme/Generated/Theme.default.uss`; volume lists `--ts-<kind>-volume/-drop` in the asset; Unity-ahead names in `Editor/Theme/ThemeTableImport.cs` `UnityAhead` + `design_review/unity_ahead_tokens.md` | V8 + V10A faces (seen-alpha, U-CL VOL/GUIDE), V11 Guide/CTA, glints A (AT-258) |
| volume / glints | `Runtime/Ui/Components/Surfaces/TsVolume.cs`, `VolumeRule.cs` (inset + blur + graded layers), `TsGlint.cs`, `GlintRule.cs` | kinds glass · nested · raised · control · cta · solid · chosen · subrow · well · world · live · topbar-glow |
| item rows | `Runtime/Ui/Components/Page/TsCommandRows.cs` + `Page.uss:137-163` (`--ts-commands-item-face/-inset/-radius`; both floors `--vol: "glass"`) | C6 p1 (f34), row 1 not a well |
| alerts | `Runtime/Ui/Components/Messages/TsNotice.cs` + `Messages.uss` (system plate on `--ts-system-bg`, looks disc/edge/tile, statuses info/warn/ok; no volume, no status light) | PR-27 plate, no V8 rim |
| controls | `Runtime/Ui/Components/Controls/TsSwitch.cs`, `TsSlider.cs`, `TsSegmented.cs` + `Controls.uss:141-148` (`--vol` track/knob/chosen hooks, no token set = nothing drawn) | flat tracks |
| choice cards · downloads | `Talk/TsChoice.cs` on `TsSurface`; Downloads plate = `TsSurface` card kind (Settings) | K/Choose, K/Downloads |
| nav bar | `Nav/TsNavBar.cs`, `NavBarShapeRule.cs` (depth −1 default, `DepthDefault`), `Nav.uss:96-156` (body `glass`, over the world `world`, Playful chosen disc `control`) | face `--ts-navbar-glass` .736/.746/.70/.90 |
| sub row | `Nav/SubRowView.cs`, `SubRowArc.cs`, `Nav.uss:258-299`; options `KitOptions.SubRowWell/-Period` | **C8 p2 WIP in the tree (below)** |
| period head (Timeline view) | `Timeline/TsPeriodHead.cs` + `Timeline.uss:236-262` (`--ts-period-*`, defaults = f35 A) | C7 p1; AT-226 picked B |
| On tap balloon | `Balloon/FullBalloonView.cs` (`Inks()`: tape face = the balloon's face, ink = role ink) + `Balloon.uss` | tape = balloon colour |
| the 7 parts | `FullBalloonView`, `Edge/EdgeIndicatorView`, `TsAnimatedIcon`, `TsOpenRow`, `Mini/TsMini`, `TsDemoArc`, `Show/TsShowFrame` | no demo page (kit index) |
| demo + print precedent | `Dev/ComponentGallery/ComponentGalleryV11Page.cs` + `ComponentGalleryHarness.Page` + `Tests/PlayMode/GuideV11GalleryTests.cs`; sheets `plans/U-CL-GUIDE/v11_render.py`, `v11_sheets.py`, `edge_sheets.py`, `seen_alpha_v11.py` | the method to reuse |

**Paused C8 WIP (read, decision per file):** `SubRowView.cs` (main-row mode, `Lines`, `EdgeLook`, `Alone`, `AddButton/AddSub`, `OpenChanged` deleted = AT-225 «delete the old main-row mode») **keep**; `KitOptions.cs` (`SubRowLines`, `SubRowEdge` gone) **keep**; `AppDesignHost.cs` (its `subRow` pick gone) **keep** + the data field `AppComponentPicks.subRow` and its Editor row go too (q9); `GalleryFilterBar.cs`, `OnTapView.cs` (`Alone` dropped) **keep**; `ComponentGalleryDemoPages/MediaControls/Pages.cs` (Sub-row demos on the kinds form) **keep**; `KitFormsTests`, `SubRowLooksTests`, `MediaControlsGalleryTests` (Arc instead of Rule), `ButtonStatesSceneTests`, `ComponentKitViewTests` (main-row tests deleted with the mode) **keep**; `DemoPagesGalleryTests` +4 Explicit print methods: `Prints_V8Demo` **keep** (V8 regression sheet), `Prints_C8Demo`, `Prints_VolDemo`, `Prints_VolBounds` **drop** (superseded by the V12 prints); `GlobalSkinGuardTests.cs` hunk 3 (`tab` reason rewritten, `rule` pending) **keep**, the `rule` strip leaves when its `Nav.uss` rules go (step 2). `TileStories.slnx` = IDE noise, not mine. The PoiEditor test files listed by `git status` = line endings only (no `git diff --stat` content).

Today in Unity (contrast): ![K DemoItem](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoItem.jpg) ![K DemoSettings](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSettings.jpg) ![K Nav](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Nav.jpg) ![K DemoSubRow](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoSubRow.jpg)

## 2. Feature search (§2)
**Queries:** `decisions/app-tab.md` AT-108/112/132/133/208/209/217..259; `navbar.md` NB-01..101; `media.md` MD-127/148/150/166/167/168/184/185/481; `ontap.md` OT-01..134 + OT-C1..C5; `styles.md`/`settings-explore-you.md` ST-22/44/51/54/83, PR-27/31; `ar-screen.md` AR-14..20; `git log --all -i -E --grep "C6 p2|C7 p2|C8 p2|AT-22[56]|period head|sub-row D|command rows"`; code `grep` `period-key-|--vol|well-volume|--ts-track|--ts-knob|chevron-light|system-(bg|info|warn|ok)|TapeFace|surface--raised`; `__mixed_TODOs.md`, `___todo.md`, `domains/*/_todo.md` (no hit on V12/C6-C8 p2); `plans/V12/plan.md` §1-§11 (its own timeline, re-used, not re-derived); `v12_mock.html` CSS read in `final=1`. ctx.py `Services --focus Runtime/Ui/Components` (CTX ALERT below). **Prints opened:** all 8 `V/v12_final_*.jpg`, `K` DemoItem/DemoSettings/Nav/DemoSubRow (inside the V sheets), the token export `V/v12_tokens.js` layers `TK_V10A`, `TK_V12D`, `TK_AT253`.

**Timeline (oldest → newest; newest wins):**
| date | ID | kept detail |
|---|---|---|
| 04-05 Dec | PR-27/31, ST-44, ST-83 | notices solid (never glass), always close, not hand-drawn |
| 06-08 Dec | AR-14..20, NB-06/18/20/55/56, OT-44..77 | AR notices from the AR disc; chosen disc deforms the bar, CTA does not; Sub-row rules |
| 11-15 Dec | MD-148/166/167/185, MD-481, AT-108, AT-112, AT-132/133 | When block = raised well (AT-108 → today's `--ts-well-*`); era keys raised; one filter panel; Playful segmented hand line; relief hooks empty |
| 14 Dec | NB-101, NB-99 | −1 cradle; labels ≥ 7:1 |
| 17 Dec | AT-217/221/227, AT-225 (C8 D), AT-226 (C6 D, C7 B), AT-230, AT-233/234/240/243 | gold = CTA + Guide; sub-row D; row 1 sunk well, no labels; period head B |
| 17 Dec | AT-246 → 249 → 250 → 251 → 252 → **255** | V12 → V12b (deep well flush) → V12c (cradle, ribbons by mode, filter hierarchy) → FINAL (from tokens) → V12d (bar = panel material, raised era keys, bold ⌄, rim+drop restored) **decided** |
| 17-18 Dec | AT-253, AT-256, AT-258, AT-259 | Playful dark accent sky / on-accent navy; order + C6/C7/C8 p2 folded; Playful chip face, nested line; night gates |

**Found (brief / mock missed):**
- **F1** V12d maps the filter era keys to `--ts-period-key-face/-edge`, but in Unity those are read only by `TsPeriodHead` (`Timeline.uss:247-256`, the Timeline view's date key, AT-226 B); the era keys are `.ts-subrow__key` (`Nav.uss:266-293`, `--ts-surface` / `--ts-control-edge`). Re-valuing `--ts-period-key-*` would draw a key in the period head (breaks B). → q1.
- **F2** In `final=1` the mock still paints with literal CSS (not `TK`) the deep wells (`.well.deep`), the slider floors (`.trk.sl.well.deep`), the filter levels (`.lvP`, `.lvS`, and a deeper Premium-dark well inside `.lvP`), the chevron discs (`.v.chev`), the alert plates (`.plate`) + status discs and lights, and the On tap tapes. These literals ARE the decided look; each becomes a named re-value or a new token below.
- **F3** The alert plate's volume (inverse plate: light rim in the light looks) is not the look's `solid` kind (`solid` is drawn for the look's own face). → q4.
- **F4** `--ts-on-accent` Playful dark is `rgb(27,20,70)` in HEAD, AT-253 says `#10173A`; `--ts-accent` is already sky.
- **F5** `--ts-well-volume/-drop` today = AT-108's raised well; its users = `.ts-surface--raised` (non-nested: gallery Globals well) + the Sub-row When block (`well-raised`). The V8/V11 nested panels wear `nested` (higher specificity), so the sunk re-value does not reach them; before = after prints prove it.
- **F6** C7 p2 (period head B) carries a Playful-dark rule colour `#C3A6FF` (lavender) → AT-221 forbids lavender/plum; taken as the panel line's pale blue.
- **F7** The Home bar over the world wears the `world` kind (`Nav.uss:99`); V12d = the panel material everywhere. → q5.

## 3. Components: the decided V12d image + 4 dimensions
Every row: design = the V12d sheet; Editor = none new (1.2.4 rows exist: Sub-row › Well look, Navigation bar › Depth, App-state notices; values only); data = `design.json › theme` values (the token table §4).

| # | component | V12d image | design (what the frame shows) | code (owner) |
|---|---|---|---|---|
| C1 | **Item page**: row 1 deep well, raised discs tops flush, row 2 commons on the glass floor, no labels, item bar | `v12_final_item` (+ the V12b \| V12d row-1 crop) | well depth = disc 44 + 4 pt; inner top shadow + light lower lip; discs = control volume with the graded rim (light looks) + control drop; CTA On the wall = `--ts-cta-*`; Playful: hand line on discs, never on the well (AT-67) | `TsCommandRows` row-1 floor wears `--vol: "well"` + `--ts-commands-item-face` → `var(--ts-well-face)`; row 2 stays `glass` |
| C2 | **Alerts A**: offline, take-the-visit (2 actions), AR lost (2 actions), back online | `v12_final_alerts` | solid inverse plate under the search, V8-style inverse rim + drop, status disc, status light along the bottom edge + soft glow, ✕ / OK / text action underlined | `TsNotice`: new `__light` part (kit, drawn by tokens), `--vol: "notice"` kind; statuses as today (info/warn/ok) |
| C3 | **Controls**: segmented in the deep well (Premium ‖ Playful), switches (track = well, knob = control), text-size slider (lit floor in the dark looks), Save (accent) + Map, AR status badge (A2), Through time pill (A13) | `v12_final_controls` | tracks = the one sunk well (AT-249); chosen = `--ts-accent` / `--ts-on-accent`; Playful hand line on the segmented track only (AT-112) | `Controls.uss`: tracks `--vol: "well"` (the empty `track` hook deleted, q6), knobs + chosen thumb `--vol: "control"`; slider floor `--ts-track-floor` |
| C4 | **Choice cards + Downloads**: Pick a look, Light/Dark, Text size, Guide me / On my own, Let's go; Downloads plate (2 states) | `v12_final_cards` | cards = nested face + nested volume, chosen = accent ring + ✓ disc; plate = panel; progress in the well | `TsChoice` card → `nested` kind; Downloads `TsSurface` → panel (`glass`); `TsProgress` track → well |
| C5 | **Nav bar**: card bar (Guide · About · Stories · Media · Games · Visit) + Home bar (Explore · Guide ✦ · You), −1 cradle | `v12_final_bars` rows 1-2 | body = each look's panel material (face `--ts-glass-panel`, the glass volume pair, no own bar volume); disc in the group colour + chosen blur; Playful irregular painter line + glint A | `Nav.uss`: body `glass` in every place (the `world` override on the bar goes, q5); `--ts-navbar-glass` → `var(--ts-glass-panel)`; shape unchanged (`NavBarShapeRule` −1) |
| C6 | **Sub row D** (compact, ⌄ bold glyph in a see-through disc) | `v12_final_bars` row 3 | the raised row + accent arc, kinds compact; ⌄ disc base see-through + hairline, glyph `--ts-chevron-stroke-bold` | `SubRowView` (C8 WIP kept) + `Nav.uss`; `TsChevron` light form tokens |
| C7 | **Media filter panel, 2 levels**: panel › timeline 1 (deep well) › sub timeline 2 (raised plate); era keys raised; ⌃ exactly under 1755 | `v12_final_media` | panel = stack level 1 (lighter than the page in the dark looks), well, sub plate = stack level 2; era keys = control volume on the over face; chevron discs see-through, bold glyph; every level edge ≥ 3:1 | Sub-row periods/inner in a filter panel; new kit kinds `stack-1`, `stack-2` (q2); keys `.ts-subrow__key` → `--vol: "control"` + new `--ts-subrow-key-face/-edge` (q1); ⌃ x from the chosen point's layout |
| C8 | **On tap Playful** (Ribeira Palace, light + dark) | `v12_final_ontap` | main balloon in the category colour (data, #D97706), S line, small balloons in paper colours, Guide ✦ CTA; tapes = light paper + dark ink (light) / navy + cream (dark), hand line on the tape | `FullBalloonView.Inks()` tape face/ink from new `--ts-balloon-tape-face/-ink` (q7); category colour = the balloon's data face (verify the hook at step 2; missing → kit property first, rule 8) |
| C9 | **The 7 parts** (balloon, edge indicator, animated icon, open row, demo arc, show frame, Mini) | `v12_final_parts` | each as its kit look ×4, gold only on show frame + edge guide (AT-217) | their files; a new demo frame (they have no gallery page today) |
| C10 | **Global**: Playful dark choice colour (AT-253); light-look graded rim + drop on every control/solid/disc (V12d d4/d5) | every sheet | sky `#93B5EE` + on-accent `#10173A`; rim visible on discs (light looks) | theme values; `VolumeRule` already draws graded rims (proof = rim probe, no code) |
| C11 | **Period head B** (C7 p2, the Timeline view) | `../../../_4.2_TileStories_Lab/design_review/at1/u_cl/c7_options_premium_light.jpg` col B (+ `_premium_dark`, `_playful_light`, `_playful_dark`) | A + a hairline rule from the words to the edge; Playful dark rule pale blue (F6) | f35 B cells → real `--ts-period-rule/-rule-width` tokens; study cells deleted |
| C12 | **Demo frames** (App tab) | all of the above | one Unity frame per V12d phone, same 390-wide phone, same wall photo (`design_examples/glass_panels/v8_mock/wall.jpg`), same content | new `Dev/ComponentGallery/ComponentGalleryV12Page.cs` + `ComponentGalleryHarness.Page.DemoV12<Frame>` (enum + dispatch, as DemoV11); every part = the real kit view, no paint in the page |

![V12d item](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_item.jpg)
![V12d alerts](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_alerts.jpg)
![V12d controls](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_controls.jpg)
![V12d cards](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_cards.jpg)
![V12d bars + sub row](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_bars.jpg)
![V12d media 2 levels](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_media.jpg)
![V12d On tap](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_ontap.jpg)
![V12d parts](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_parts.jpg)
![C7 period head options (B decided)](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/c7_options_premium_light.jpg)

## 4. Token table (token → value per look · E = existing as is · R = named re-value · N = new)
Values = the mock's drawn value (`final=1`); faces are stored in Unity as the seen-equivalent alpha (VOL/GUIDE method, `seen_alpha_v11.py`), proven on the sheet (face mean ≤ 6/255). New and re-valued names go to `unity_ahead_tokens.md` + `ThemeTableImport.UnityAhead` with AT-255.
| token | Premium light | Premium dark | Playful light | Playful dark | | comp. |
|---|---|---|---|---|---|---|
| `--ts-glass-panel`, `-nested`, `--ts-glass-over` | V10A .92 / .96 / .92 (in HEAD as seen alpha) | .94 / .94 / .92 | = Pl | navy rgb(17,26,72) .94 / rgb(10,16,50) .94 / .92 | E | all |
| `--ts-navbar-glass` | → `var(--ts-glass-panel)` (today .736) | → (.746) | → (.70) | → (.90) | R d1 | C5 |
| `--ts-accent` / `--ts-on-accent` | #1E3A8A / #FFF | #E2D8C6 / #1A1206 | #1E3A8A / #FFF | #93B5EE (E) / **#10173A** (today rgb(27,20,70)) | R on-accent yd (AT-253) | C10 |
| `--ts-well-face` | rgba(20,17,13,.085) | rgba(0,0,0,.40) | = Pl | rgba(4,8,34,.55) | N | C1 C3 C7 |
| `--ts-well-volume` | inset 0 6 9 -2 (20,17,13,.26) · inset 0 1.5 0 (20,17,13,.20) · inset ring .75 (20,17,13,.14) · inset 0 -2 0 (255,255,255,.95) (today: inset 0 1 0 white = AT-108 raised) | inset 0 6 9 -2 (0,0,0,.75) · inset 0 1.5 0 (0,0,0,.65) · inset 0 -2 0 (255,255,255,.42) | = Pl | inset 0 6 9 -2 (0,0,0,.70) · inset 0 1.5 0 (0,0,0,.55) · inset 0 -2 0 (214,226,255,.55) | R (F5) | C1 C3 C7 |
| `--ts-well-drop` | 0 1.5 0 (255,255,255,.85) (today 0 4 16 .32) | 0 1.5 0 (255,255,255,.18) | = Pl | 0 1.5 0 (214,226,255,.22) | R | C1 C3 C7 |
| `--ts-commands-item-face` | → `var(--ts-well-face)` | → | → | → | R (AT-226 D) | C1 |
| `--ts-track-floor` (slider, lit floor) | rgba(20,17,13,.46) + inset 0 2 2 (20,17,13,.35) + 0 1 0 white .9 | rgba(255,255,255,.42) + inset 0 2 2 (0,0,0,.65) + 0 1 0 white .22 | = Pl | rgba(196,212,255,.50) + inset 0 2 2 (0,0,0,.60) + 0 1 0 (214,226,255,.26) | N (q6) | C3 |
| `--ts-track-*`, `--ts-knob-*` volume hooks | deleted (tracks wear `well`, knobs `control`) | | | | deleted | C3 |
| `--ts-subrow-key-face` | rgba(251,250,247,.92) | rgba(30,31,35,.92) | = Pl | rgba(17,26,72,.92) | N (q1; V12d d2 values) | C7 |
| `--ts-subrow-key-edge` | rgba(20,17,13,.40) | rgba(255,255,255,.24) | = Pl | rgba(214,226,255,.85) | N (q1) | C7 |
| `--ts-period-key-face/-edge` | clear | clear | clear | clear | E (kept: TsPeriodHead B, F1) | C11 |
| `--ts-stack-1-face` / `-volume` / `-drop` (filter panel) | rgba(255,255,255,.985) / inset ring 1 (20,17,13,.55) / 0 12 22 -10 (20,17,13,.45) | rgba(58,59,64,.97) / inset 0 1.5 0 white .55 · inset ring 1 white .30 · 0 0 0 1 (0,0,0,.6) / 0 12 22 -8 (0,0,0,.75) | = Pl | rgba(36,48,118,.97) / inset 0 1.5 0 (214,226,255,.6) · inset ring 1 (214,226,255,.32) / 0 12 22 -8 (0,0,0,.7) | N (q2) | C7 |
| `--ts-stack-2-face` / `-volume` / `-drop` (sub timeline plate) | #FFF / inset ring 1 (20,17,13,.55) / 0 3 6 -1 (20,17,13,.35) | rgba(72,73,79,.98) / inset 0 1.5 0 white .6 · ring 1 white .3 / 0 4 8 -2 (0,0,0,.8) | = Pl | rgba(52,66,146,.98) / inset 0 1.5 0 (214,226,255,.65) · ring 1 (214,226,255,.35) / 0 4 8 -2 (0,0,0,.75); its accent #BFD5FF | N (q2) | C7 |
| `--ts-stack-well-face` / `-volume` (the well inside stack-1) | = well | rgba(0,0,0,.55) / inset 0 6 9 -2 (0,0,0,.8) · inset 0 1.5 0 (0,0,0,.7) · inset 0 -2 0 white .6 · lip white .22 | = well | = well | N (q3) | C7 |
| `--ts-chevron-light-face` × `-alpha` (see-through base) | white × .30 (today glass-over × .75) | white × .07 | white × .30 | white × .07 | R (AT-250 c) | C6 C7 |
| `--ts-chevron-light-edge` (hairline) | rgba(20,17,13,.30) 1 px | rgba(255,255,255,.38) | = Pl | = Pd | N | C6 C7 |
| `--ts-chevron-stroke-bold` | 2.6 | 2.6 | 3.2 | 2.4 | E (d3 uses it) | C6 C7 |
| `--ts-system-bg` (plate) | #1F1D1A (today #14110D) | #F4EFE6 (#F6F1E8, Δ2: E) | #1A1F4D (#1B1446) | #FFF8EC (=) | R pl, yl | C2 |
| `--ts-system-info / -warn / -ok` (disc on the plate) | #8FB6F0 / #F0894A / #7CCB8E (today #9DB4F5 / #F0A04B / #7FCB83) | #2F5FB8 / #C2571A / #1F7A3A | = Pl | = Pd | R | C2 |
| `--ts-notice-light-info / -warn / -ok` | #7FA6EE / #F0894A / #5FCB7E | same | same | same | N (status light colour) | C2 |
| `--ts-notice-light` (shape: line 2 px at 14-86 %, glow 10 px spread 2, soft ellipse 26 px × .55) | numbers | = | = | = | N | C2 |
| `--ts-notice-volume` / `-drop` | 0 0 0 1 (0,0,0,.5) · inset 0 1.5 0 white .55 · inset ring 1.25 white .18 / 0 12 24 -10 (0,0,0,.6) | 0 0 0 .75 (20,17,13,.30) · inset 0 2 0 #fff · inset 0 -2 0 (20,17,13,.18) / 0 12 24 -10 (0,0,0,.7) | ring (10,10,40,.5) · inset top (214,226,255,.6) · ring 1.25 (214,226,255,.2) / = Pl | inset bottom (16,23,58,.18), rest = Pd | N (q4) | C2 |
| `--ts-balloon-tape-face` / `-ink` | — | — | #FBF6EC / #14110D | #111A48 / #FFF8EC | N (q7) | C8 |
| `--ts-period-rule` / `-rule-width` | (20,17,13,.20) / 1px | (255,255,255,.18) | (27,20,70,.25) | (214,226,255,.32) (F6; f35 said #C3A6FF) | R (C7 p2) | C11 |
| `--ts-control-volume/-drop`, `--ts-cta-*`, `--ts-chosen-*`, `--ts-glint-*`, `--ts-hand-*`, `--ts-mat-balloon*`, `--ts-subrow-*`, `--ts-navbar-*` sizes | as HEAD | | | | E | all |

## 5. Steps (on the GO)
0. Preflight (`unity-test-run` §1); the named reds run once as the baseline (EditMode guard set + `PoiCardSectionsSceneTests.ARealJumpToEachGroup`), so each red is attributed before I touch it.
1. **Open reds, green before the demo sheets** (§9 entry): KitUse G-T `GlintRule`/`TsGlint` literals → tokens or a named allowance; PlayfulOutline `TsGlint`; UiKit `TsGlint` + `VolumeRule` 6 > 5; StaticState `ComponentGalleryV8Page._wall` (a print knob, reason line as V11's); `GlintRuleTests` category; ThemeParity ×2 (Playful light accent, Lab side: Unity-ahead names, never the Lab file); `ARealJumpToEachGroup` 'Media' (read the failure first; fix at its owner).
2. **Tokens** (§4) in the asset by its documented path; USS regenerated; ThemeUssStale + ThemeToken green.
3. **Kit owners:** the well kind on row 1 / tracks / When; `stack-1/-2` kinds; era keys; notice kind + light part; chevron light edge; tape tokens in `FullBalloonView`; nav bar body `glass` everywhere; period head B; C8 WIP closed (Nav.uss rule rules deleted, the `rule` strip leaves the guard).
4. **Demo frames** `DemoV12{Item, Alerts×4, Controls, Cards, Downloads, Bars, SubRow, Media1, Media2, OnTap, Parts}` (C12).
5. **Visual walk + sheets:** `plans/U-CL-V12/v12_render.py` (Playwright, 1 browser, `v12_mock.html?final=1&s=<sheet>`, each `.phone[data-look]` at 2× + its `.v,[data-m]` boxes; the mock is never edited) → `v12_sheets.py` (mockup | Unity | |diff| ×3, numbered diff list) + `v12_edges.py` (edge_sheets method, 4 sides) → `at1/u_cl/v12_unity_<frame>_<look>.jpg`; kit prints refreshed `at1/u_cl/kit/*.jpg`. Fix at the owner until the diff list is empty or each line cites an ID.
6. Regression: V8 + V11 demo frames before | after (only the named diffs: bar face d1, on-accent yd) and a card section (F5).
7. Tests (§7), then a fresh reviewer per the night plan (the Architect launches it), report with the G-A table.

## 6. G-A proof per component (each a measured fact or a viewed print)
| G-A item | how, per component C1-C11 ×4 looks (C8 ×2 Playful) |
|---|---|
| 1 sheet | `v12_unity_<frame>_<look>.jpg`: mockup 2× \| Unity 2× \| \|diff\|×3, 390-wide phone, same scale |
| 2 boxes ≤ 2 pt | Unity part bounds (print fixture log) vs mock `.v/[data-m]` boxes, per named part: C1 well + 5 discs + 4 commons + item bar; C2 plate, disc, actions, ✕; C3 seg, 2 switches, slider, knob, Save, Map, badge, pill; C4 4 cards, 3 segmented, 2 choice rows, Let's go, plates, progress; C5 bar, disc, 6/3 labels; C6 row, kinds, ⌄; C7 panel, field, kinds, keys, points, well, sub plate, ⌃ (x ≤ 1 px under 1755); C8 balloon, 4 small, 4 tapes; C9 7 parts. AT-241 sizes listed per line where they differ |
| 3 faces ≤ 6/255 | probes on bare faces: panel, well floor, stack-1, stack-2, plate, keys, chips, bar, tapes; moving grounds none in V12d |
| 4 edges ≥ 3:1, 4 sides | edge sheet per part vs its parent (well vs panel, key vs well, plate vs well, panel vs page, disc vs well, bar vs wall, tape vs wall); exceptions only AT-258 (3) |
| 5 text | worst pixel: ≥ 4.5:1; bar labels and alert titles ≥ 7:1 (the V12d contrast sheet's rows, re-measured on Unity pixels) |
| 6 no clipping | `KitV12GalleryTests.V12Frames_NothingClipped`: every `TextElement` line inside its box's inset, every child inside its parent unless designed (balloons, cradle disc, ⌃ on its line, badges) |
| 7 tokens only | GlobalSkinGuard, KitUse, UiKit, ThemeToken, ThemeUssStale, VolumeRule, GlintRule, PlayfulOutline green; planted red = a literal colour in `Controls.uss` → GlobalSkinGuard red → reverted byte-equal (hash before/after) |
| 8 diff list | every line «ok» or an ID |
| 9-10 | fresh reviewer (Architect) · Architect views every sheet |

## 7. Tests (TEST PLAN)
- **New** `Services/Tests/PlayMode/KitV12GalleryTests.cs`: `V12Frames_BuildFromTheKit_InEveryLook` (each part is its kit view, its volume kind as §4), `V12Frames_NothingClipped` (G-A 6), real taps: the segmented chosen moves, a switch toggles, the alert ✕ closes, the sub-row ⌄ closes; `[Explicit("prints")] Prints_V12(before|after)` (frames + boxes + kinds). Each new test seen failing once.
- **EditMode (Feature half, by name):** GlobalSkinGuardTests, KitUse/UiKitGuardTests, ThemeTokenGuardTests, ThemeUssStaleTests, VolumeRuleTests (+ the new kinds parse, ≤ the layer cap), GlintRuleTests, PlayfulOutlineGuardTests, StaticStateGuardTests, ThemeParityTests, ThemeContrastTests, GlassRowsTests, SubRowLooksTests, KitFormsTests, TsNoticeTests, NavBarShapeRuleTests, SubRowFitRuleTests. (The guards run in the EditMode half; workers may not run CORE/FULL.)
- **PlayMode by name:** ComponentKitViewTests, ButtonStatesSceneTests, DemoPagesGalleryTests (non-Explicit), MediaControlsGalleryTests, TsFieldNavBarTests, FullBalloonSceneTests, TimelineGalleryTests, GuideV11GalleryTests (regression), PoiCardSectionsSceneTests.ARealJumpToEachGroup; + every fixture a grep finds for `TsCommandRows|TsNotice|TsSwitch|TsSlider|TsSegmented|TsChoice|SubRowView|FullBalloonView|TsPeriodHead` (listed in the report).
- Runs per `40` §4 (Unity behind, watcher, nudge 0); one Unity job; no compile during a run.

## 8. Five answers
1. **Replaces / beside:** `--ts-well-*` raised (AT-108) → sunk (migrated; When block + Globals well follow); row-1 glass floor → well; empty track/knob hooks (deleted); bar face `.736..` → panel; bar `world` volume (deleted on the bar); era-key paint `--ts-surface`/`--ts-control-edge` (migrated to the key tokens); notice plate without volume (+ kind, + light); tape = balloon face (migrated to tape tokens); f35/C7 study cells B (migrated to tokens), C8 main-row mode (deleted). Kept: shape −1, V8/V11 panels, TsPeriodHead keys.
2. **Ambiguous:** q1-q10.
3. **First seen:** the App tab's DemoV12 frames in 4 looks + the sheets.
4. **Not testable:** «same look» beyond pixels (sheets + diff list); a designer's judgement (the fresh reviewer).
5. **Missing:** a notice light part, the stack kinds, the sub-row key tokens, the tape tokens, `--ts-well-face`, `--ts-track-floor` — all added at the kit first (rule 8).

## 9. Questions (recommendation taken; the GO may change them)
- **q1** Era keys: V12d named `--ts-period-key-*`, which belong to TsPeriodHead (F1). **Rec:** new `--ts-subrow-key-face/-edge` with V12d's d2 values + `--vol: "control"` on `.ts-subrow__key`; TsPeriodHead untouched (B).
- **q2** Filter panel / sub plate (`.lvP`/`.lvS`) differ from the V8 nested panel (AT-240). **Rec:** two kit kinds `stack-1`/`stack-2` (face + volume + drop), the filter panel and the sub timeline wear them; the V8 nested stays.
- **q3** Premium dark draws a deeper well inside the filter panel. **Rec:** `--ts-stack-well-*` read by a well inside `stack-1` (= the well in the other looks), so the one well value per look holds everywhere else.
- **q4** Alert plate volume ≠ `solid`. **Rec:** a `notice` kind + a `__light` part on TsNotice (status colour tokens); plate/disc colours = named re-values of `--ts-system-*`.
- **q5** Home bar over the world wears `world`. **Rec:** the bar body wears the `glass` pair everywhere (d1 «no own bar volume»); `world` stays for the search bar and world buttons.
- **q6** Tracks: AT-132/133 hooks are empty. **Rec:** tracks wear `well` (one sunk well, AT-249), the empty `track`/`knob` hooks are deleted (no second home); the slider's lit floor = `--ts-track-floor`.
- **q7** Tapes take the balloon's colour today. **Rec:** `--ts-balloon-tape-face/-ink` (AT-250 c2), the main balloon keeps the category colour.
- **q8** Re-valuing `--ts-well-*` moves the When block and the Globals well. **Rec:** take it (they are the timeline-1 well in V12d); before | after printed.
- **q9** C8 WIP leaves `AppComponentPicks.subRow` + its Editor row (1.2.4 Sub-row › Lines) without a reader. **Rec:** delete the field and the row (EditorIndex: the Architect's file — listed, not edited by me unless the GO says so).
- **q10** Formats: the mock is phone portrait only; sizes out (AT-241). **Rec:** phone portrait ×4; tablet/landscape not printed (named).

## 10. ID checklist
| ID | what it says | where · image |
|---|---|---|
| AT-255 | V12d decided incl. the named re-values | all · every V image |
| AT-256 | order; C6/C7/C8 p2 folded | §5 order; C1, C11, C6 |
| AT-259 | night plan, G-A replaces the dev validation tonight | §6 |
| AT-252 / AT-253 | bar on panel material, raised keys, bold ⌄, well depth + disc relief, set polished; Playful dark choice sky | C5, C7, C6, C1, C10 · bars, media, item |
| AT-251 | from global tokens, no new recipe; Playful painter lines on every part; ⌃ under 1755; NavBarShapeRule corners | §4 (F2 named), C7, C5 |
| AT-250 | cradle −1; ribbons by mode; filter hierarchy; lighter-base chevrons | C5, C8, C7, C6 |
| AT-249 | deep well flush; segmented = same well; dark slider track visible; balloon keeps its colour; sub row in Media 2 levels | C1, C3, C8, C7 |
| AT-246 | the study's asks | C1-C9 |
| AT-226 | row 1 sunk well, no labels; period head B | C1, C11 · item, c7 col B |
| AT-225 / AT-219 | sub row D compact, ⌄ glyph bold, disc see-through, Playful dark blue | C6 · bars row 3 |
| AT-220 / AT-209 | Timeline view = grid by periods, period head kit part | C11 [x] kept + B |
| AT-217 / AT-218 / AT-221 / AT-227 | gold only CTA + Guide; Playful dark navy, never plum; dark accents | C2 (no gold status), C10, F6 |
| AT-222 / AT-224 / AT-232 | one glass ladder; panels B; nested kind | [x] kept (E rows) |
| AT-223 / AT-230 | controls relief, control drop | C1, C3 discs/knobs |
| AT-228 / AT-229 / AT-231 / AT-242 / AT-244 / AT-245 / AT-247 / AT-254 | Guide / CTA / V10A / V11 | [x] kept (U-CL GUIDE); V11 regression print |
| AT-233 / AT-234 / AT-235..241 | flat faces, edge relief, V8; sizes stay | every kind in §4 · AT-241 named per box |
| AT-243 | command floors glass, bar V8, Playful chosen disc control | C1 row 2, C5 |
| AT-248 | See it as on the tag plate | [x] N/A (not in V12d) |
| AT-257 / AT-258 | defined all round; glints A, chip face, nested line | G-A 4 (edges), C4 chips |
| AT-108 / AT-112 / AT-132 / AT-133 | raised well (superseded by AT-249); Playful segmented hand line; relief hooks | q8; C3; q6 |
| AT-67 / ST-83 | no hand line on wells/switches/plates; notices not hand-drawn | C1, C2, C3 Playful |
| NB-01..14, NB-18..20, NB-55..59 | one bar, chosen/lit states, chosen deforms, CTA does not, depth row, rest look | C5 [x] kept/applied · bars |
| NB-15..17, NB-50..54, NB-C1..C3 | superseded / open lines already closed by newer | [x] N/A: superseded |
| NB-60..98 | path, breadcrumb, Home naming, page top | [x] N/A: not V12d (AppShell/page top) |
| NB-99 / NB-100 / NB-101 | labels ≥ 7:1; ✦ labelled «Guide»; −1 cradle | C5 · G-A 5 |
| MD-127 / MD-150 / MD-481 | one filter control; panel A2; one panel incl. line 1, no beak | C7 |
| MD-148 / MD-166 | When block well (sunk default → raised default) | superseded by AT-249/250 (q8) |
| MD-167 | 2nd line of a moment, ⌃ disc | C7 (⌃ position: AT-251 newer) |
| MD-168 / MD-184 | Field as the filter button, states | C7 [x] kept (TsField) |
| MD-185 | era keys raised, points 22 pt | C7 (d2 values) |
| OT-19 / OT-22..24 / OT-58 / OT-61 / OT-62 / OT-97 / OT-107..116 / OT-120..123 / OT-128 / OT-130 / OT-131 / OT-133 | balloon, small balloons in paper colours, tapes, lines, S wave, Guide CTA, brush | C8 · ontap |
| OT-44..57, OT-64..66, OT-71..77, OT-103..106, OT-113, OT-117, OT-127 | Sub-row rules | C6 [x] kept (the kinds form; main-row lines OT-45/50/127 retired by AT-225 with the C8 WIP) |
| OT-01..18, OT-20, OT-21, OT-25..43, OT-59, OT-60, OT-67..70, OT-78..80, OT-98..102, OT-118, OT-119, OT-124..126, OT-129, OT-132, OT-134, OT-80..96 (❌), OT-C1..C5 | On tap layout, behaviour, Editor 2.7, Premium panel, superseded lines | [x] N/A: behaviour/layout unchanged; client = U-CL PROPAGATE |
| PR-27 / PR-31 / ST-44 / AR-14..20 / EN-12/14 | notices solid + volume, close, AR from the disc | C2 |
| ST-22 / ST-51 / ST-54 | segmented raised thumb; Playful light switch off line; Premium dark chosen | C3 |
| DC-82 / DC-94 / MD-336 / MD-649 | sub row r11, ⌄ right | C6 |

## 11. Gate state
ctx.py `Services --focus Runtime/Ui/Components` ran: `> CTX ALERT (SEVERE): Services over its 70000-char cap at full detail; 18 compression step(s), 4 listing(s) cut (listed in section 9).` Unity MCP / compile / capture: not touched (brief: nothing before the GO). Unity uptime not read yet (first step after the GO).
