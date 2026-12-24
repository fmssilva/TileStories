# U-KIT-TOPBAR-C · app-tab · the top bar skeleton done right before any client
Size: M
Stage: build
Base: ceb9e45
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Editor/Design/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; proj_guides/domains/app-tab/*; TestEvidence/rounds/U-KIT-TOPBAR-C/*; TileStories/Assets/Framework/AppShell/Tests/PlayMode/CardTopFormatsSceneTests.cs; TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardChromeMarksSceneTests.cs; TileStories/Assets/Framework/AppShell/Tests/PlayMode/MediaGallerySceneTests.cs
Model: Opus, medium

Goal: `TsTopBar` (and `TsTopBar.Filters`) is one skeleton every page uses the same simple way: full width of its parent, up to the parent's top edge, a smooth gradient over the whole bar height, every head element inside it on the gradient, kit buttons only; the optional filter row only adds height and the separator line.
Replaces: any bar look that leaves gaps, a band gradient, or head elements outside the bar: merged into `TsTopBar`.
Out: client pages (Card Half/Full + menu → U-CL-CARD-2; dock in the world → after the dock mockup; Takeover → U-CL-CARD-3; Explore → U-CL-SHELL). This round changes the kit and its demo page only; clients pick it up through the skeleton where they already use it, and any client that breaks is listed, not patched locally.
Look: `_app-tab.md` row U-KIT-TOPBAR-C (his rule, 24 Dez), rows U-KIT-TOPBAR ✓ (line A, solid band for filters) and U-TOPBAR-AUDIT; defect print: `TestEvidence/rounds/U-TOPBAR-PRINTS/topbars.jpg` row card_full (bar narrower than the parent, gap on top, gradient jumps in the last mm, ✕ outside the bar, black non-kit buttons).

## Pack
- His rule (24 Dez): (1) full width of the parent container, up to its top edge; (2) smooth gradient from 0 (bottom) to 90 % (top) across the whole bar height; (3) ✕ / ‹, title, path, action buttons all inside the bar, over the gradient; (4) buttons are kit buttons (glass, states, touch); (5) with filters only the total height changes and the separator line (line A) enters.
- Owners: `TsTopBar`, `TsTopBar.Filters`, `TopBarRule`, `TsScrollPage`/`PageView` (who hosts the bar), tokens of the bar gradient; Editor 1.2.3 rows of the bar if any.
- Guard: a test that fails if a page puts a head element (close/back/title/actions) outside `TsTopBar`, and a pixel/geometry test that the bar spans the parent's width and top and that the gradient is monotonic over its full height.
- Skills: page-build, visual-check, unity-test-run, editor-rows (if rows change).
- Plan first (M): what the skeleton does today vs the rule (with file:line), why the card_full print looks as it does (is it TsTopBar or a card-owned head?), the 6 dimensions, the demo page states, the list of clients that will change look through the skeleton and the ones that need their own round, risks, questions with recommendations; then wait for my go.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | demo page of the bar in 4 looks: title only; title + path; + 2 buttons; + filters; card Full and dock cases reproduced on the demo | img: TestEvidence/rounds/U-KIT-TOPBAR-C/topbar.jpg | his rule 1-5; matches the decided mockup language | open |
| 2 | code | head elements only inside `TsTopBar`; bar spans parent width and top; gradient smooth 0→90 % over full height | test: TopBarRuleTests | green | open |
| 3 | editor | n/a unless a bar row changes (then real click test) | n/a: no row planned | n/a | open |
| 4 | data | n/a: look only | n/a: look only | n/a | open |
| 5 | settings | n/a: no visitor key | n/a: no visitor key | n/a | open |
| 6 | navigation | ✕ / ‹ inside the bar keep their path behaviour | test: TopBarRuleTests | green | open |

## Plan (worker, 24 Dez; waiting for the go)
Read: context.md (fresh, `--verify` green), `_app-tab.md` rows 18-20 + «Vidro opaco» (l.100), valores.md l.245-255, `topbars.jpg`; code below. Owners missing from the pack: `CardFlowHeader.cs` + `PoiCardSheetView.cs` (the card head, out of scope but the cause), `ComponentGalleryLevel4.TopBars` (the demo page), `Services/Editor/Design/BarRows.cs` (Editor rows of the bar's tokens), `ComponentsLevelSceneTests` + `PageTopGuardTests` (today's proofs).

### 1. Today vs his rule
| Rule | Today | file:line |
|---|---|---|
| 1 full width, up to the parent's top | the band `_top` is `left/right/top: 0` of the **bar itself**, so it is only as wide and as high as wherever the client puts the bar; only the filter band is spanned to the parent (`SpanFilters`) | `Page.uss:63`, `TsTopBar.cs:62-64`, `:250-257` |
| 2 one smooth 0→90 % gradient over the whole height | up to **three painters** stacked: `_top` (`TsSurface.Top` + `TsVolume.TopBand`: solid to the row's foot, then `--ts-topbar-fade-tail` 20 px), the `TsPanelBar` band (`TopBarRule.Page`: solid at `--ts-topbar-alpha` 0.94 to foot + `--ts-topbar-under` 6 px, then a 22 px ramp through a knee 0.35/0.55), and the filters band (solid at the glass-solid opacity, then a 12 px tail). All solid-then-short-ramp, the "jump in the last mm" | `TsTopBar.cs:166-185`, `TopBarRule.cs:12-42`, `TsPanelBar.cs:86-96` |
| 3 head elements inside | the bar has Close/Lead/Trail/Back/Down slots, but nothing stops a client from placing its own ✕ beside it | `TsTopBar.cs:69-102`, `:389-410` |
| 4 kit buttons | slots are `TsIconButton` glass with `HeadPick = TopBarDisc`; a client's own button gets neither the pick nor the bar's `OverMedia=false` | `TsTopBar.cs:412-419`, `:447` |
| 5 filters change only height + line A | filters add a second, **solid** band (U-KIT-TOPBAR ✓ decision) and switch the row's tail off | `TsTopBar.cs:171-185`, `_app-tab.md:100` |
| over a picture | `OverMedia` paints `TopBarRule.Veil` over `StatusBar` height, which **no caller sets** → nothing, only the path capsule | `TsPanelBar.cs:84,92` |

### 2. Why `card_full` (and `dock_open`) look as they do: a card-owned head around the kit bar
- The ✕ is the card's own `TsIconButton` (`PoiCardSheetView.cs:213-217`, `PoiCard.uss:55-66`, top at `--ts-bar-top`), not the bar's Close; the bar has `onClose: null` (`CardFlowHeader.cs:44`).
- `CardFlowHeader.Lay` places the bar from the ✕'s right edge, centred on the ✕, width = sheet − ✕ (`CardFlowHeader.cs:96-105`): so the bar, and its `_top` band, start right of the ✕ and below the sheet's top → "narrower than the parent, gap on top".
- On the picture the card hides its full-width band (`PoiCard.uss:91-94`, opacity 0) but the bar's `_top` (Row form) stays: the "empty opaque strip with a hard edge" is `_top`'s solid part + 20 px tail.
- Buttons: map and ⌄ are the bar's kit discs (dark in the dark looks by `--ts-cmp-topbar-disc`); the ✕ is a kit disc without the bar's pick and with its own `OverMedia` (`PoiCardSheetView.cs:347`); the menu is a raw `Button` + `CardIconKeys` (`:230-236`) = non-kit.
- `dock_open` is the same head: in the world the media page hands its head to the card's `Flow.Bar` (`AppMediaHost.cs:348`).
- So: half skeleton (bands per bar, solid+ramp), half card (own ✕/menu, own placement). This round fixes the skeleton; the card's own ✕/menu/`Lay`/`PlaceTopStrip` go in U-CL-CARD-2.

### 3. The skeleton after (one way for every client)
- **One band, one painter.** `TsTopBar` owns exactly one band (the existing `TsPanelBar`, created always; `_top`'s `TsSurface.Top` paint and the filters band go). `Surface` only picks its **colour**: page sheet (Page/Gradient/Auto off-picture) or the over-media ink (Auto on a picture). `BandIn` keeps its signature so the card compiles.
- **Spans its host.** The band reaches the host's left, right and top edge (the `SpanFilters` way, generalised): host = the surface the bar heads (nearest `TsScreen`, sheet surface or page root; `Host` settable), so a status-bar inset never leaves a gap. A client never sizes the band (card's `PlaceTopStrip` goes in U-CL-CARD-2).
- **The gradient.** New `TopBarRule.Bar(colour, height)`: 90 % at the top, 0 at the bar's foot, smooth and monotonic over the whole height, curve from one token; `Page`/`Gradient`/`Veil`/`SolidTo` and the knee go. Height = row (+ search, + large title, + filters) + one foot token.
- **Filters**: the same band, taller; line A at the seam (unchanged `TsDivider` Light Fine). Nothing else changes.
- **Head inside**: ✕, ‹, title, path, up to 3 trails: only through `Close`/`SetClose`/`Lead`/`AddTrail`/`SetEnd` (exists). All discs wear `TopBarDisc` and follow the bar's over-media state.
- Tokens: `--ts-topbar-top-alpha` 0.90 (rule), `--ts-topbar-curve` (option sheet), `--ts-topbar-foot` (one pad under the last row) replace `--ts-topbar-alpha`, `-fade`, `-under`, `-fade-knee`, `-fade-knee-alpha`, `-fade-tail`, `-gradient-ramp`, `--ts-cmp-topbar-filters-tail`, `--ts-surf-top-fade(-height)` in valores.md → theme → generated USS (`theme_values` green); «Vidro opaco» loses the filters line.

### 4. Six dimensions
| Dim | Owner | Step |
|---|---|---|
| design | `TsTopBar`, `TsPanelBar` (top side), `TopBarRule`, `Page.uss`, `Surfaces.uss`, valores.md/theme | feito aqui (kit) |
| code | `Services/Runtime/Ui/Components/{Page,Surfaces}`; `PageView.cs` sheet page Opaque → the one band | feito aqui |
| editor | `BarRows.cs` 1.2.5 Bars and rows: `topbar-fade-tail` + `topbar-filters-tail` → `topbar-foot` + `topbar-curve` pick; EditorIndex.json; real-click test (skill editor-rows) | feito aqui (row 3 is no longer n/a) |
| data | n/a: look only (the card's `container.top_band` Glass key → U-CL-CARD-2) | n/a |
| settings | n/a: no visitor key | n/a |
| navigation | ✕/‹/long-press list keep `PageView`/`PathPage` wiring; nothing moves | do esqueleto |

### 5. Demo page (`DemoTopBars`, Editor 1.2.5 > Open the top bars page), 4 looks, phone 390×844, each bar in a framed host with a picture behind
1 title only · 2 title + path · 3 + 2 trail buttons · 4 + filters (closed chips) · 5 card Full: a rounded sheet host, picture under, ✕ via `SetClose` + title + map + ⌄, over-media · 6 dock in the world: wall backdrop, ✕ + title + to-screen + ⌄ + filters · 7 the curve option sheet (A linear, B smoothstep, C ease-out) on page and on picture. Print: `TestEvidence/rounds/U-KIT-TOPBAR-C/topbar.jpg` (+ `curves.jpg`); he approves before any client round.

### 6. Proofs
- `TopBarRuleTests` (EditMode): `Bar` stops start at 0.90·alpha at 0, end at 0 at height, never rise, no flat run > 1 px, no step steeper than the curve allows; filters only change height.
- New `TopBarSceneTests` (PlayMode, Services/Tests): on the demo, each band's rect = its host's width and top (±0.5 px), band foot = bar foot; a column of the print's band over the flat ground is monotonic; no visible `TsIconButton` inside a band's rect that is not the bar's own; ✕ and ‹ real clicks fire close/back, long press opens the list.
- `PageTopGuardTests`: + a rule: outside the kit, no ✕/‹/menu button placed at the top (`--ts-bar-top` or C# placed beside a `TsTopBar`); `Allowed` = `PoiCardSheetView` ✕ + menu → U-CL-CARD-2 (ratchet).
- Update `ComponentsLevelSceneTests` top-bar asserts (`:89-135`) to the one band.

### 7. Clients
- Change look through the skeleton, no client code: Media gallery + item (`PageView` Page/Auto), Takeover (`PageView`), entry strip (gains the gradient to the top of its host), Explore (Large; still inset by its own safe column → U-CL-SHELL), card Half/Full + dock (band now spans the sheet; ✕/menu still outside → U-CL-CARD-2).
- Unchanged: `InPanel` (Guide panel, `TsSheet` head) and `Pinned` (rec. Q4); the main world bar ("Search or ask") is not a `TsTopBar` (U-CL-FIND).
- Will go red outside Paths (they assert the old solid+ramp): `CardTopFormatsSceneTests.cs:139-157`, `PoiCardChromeMarksSceneTests.cs:159-167`, `MediaGallerySceneTests.cs:189`; `PoiCardSheetView.cs:812-820` reads `--ts-topbar-under/-fade` (→ 0 when they go: compiles, band = buttons' foot).

### 8. Risks
- Words low in the ramp over a busy picture (path line, subtitle) may miss 5:1 → the foot token + curve choice; contrast measured on the prints; if it fails, ask, never a solid band back.
- Filter chips over a 10-30 % band: scrolled content shows through behind the chips (chips keep their own glass).
- Playful glass blur mask must follow the same curve (one painter, else two edges).
- Reaching the host's top under a status bar: host resolution must not climb past a sheet into the screen.

### 9. Questions (recommendation taken if no answer)
1. Filters band: the solid band (U-KIT-TOPBAR ✓) vs his rule (5) → **rec: his rule (newer)**, same gradient, solid band and the «Vidro opaco» filters line go.
2. Curve: A linear · B smoothstep · C ease-out, 90 % → 0 → **rec B**, picked on the option sheet.
3. Over a picture: **rec the same shape in the over-media ink** (today: nothing but the capsule) vs page colour.
4. `Pinned` and `InPanel` outside this rule → **rec yes** (a held row over a scroll, a panel's head: not a page head).
5. Top `Opaque`/`Floating` variants (sheet page demo, V12 demo) → **rec drop** (one band); `Glass` (card's wall setting) → U-CL-CARD-2.
6. Paths: add the 3 client test files above for their band asserts only → **rec yes** (else they stay red until U-CL-CARD-2).
7. Acceptance: row 2/6 proof `TopBarRuleTests` + `TopBarSceneTests`; row 3 becomes the `BarRows` real-click test → **rec update the rows**.

## Go (Architect, 24 Dez)
Q1-Q7 as recommended. Q1: his rule of 24 Dez wins over the solid filters band (U-KIT-TOPBAR ✓); the «Vidro opaco» filters line goes from `_app-tab.md`. Q2: the curve is picked by him on the demo option sheet (A/B/C, B first). Q6: the 3 client test files are in Paths for their band asserts only; no client runtime file changes in this round (Card head ✕/menu/`CardFlowHeader` → U-CL-CARD-2 after he approves the prints). Q7: acceptance rows as you proposed (TopBarRuleTests + new TopBarSceneTests; row 3 = BarRows real click).
- Deliver `topbar.jpg`: the demo page in 4 looks (title; + path; + 2 buttons; + filters; over a picture; the card Full and dock cases reproduced in the demo) + the curve option sheet. He approves it before any client.
- Compile outside Unity first; prints + fixtures in ONE job per test mode by test_names.
