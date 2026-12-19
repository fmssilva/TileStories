# U-CL-KIT-U4A · plan sheet · App tab level 4 (bars and rows)
Size L · Stage plan · Base a42e9db (HEAD b4e0edc) · Unity MCP answers, Preflight ready, `GlobalsGalleryTests.Prints_EveryPage` green (85 s, Unity behind, 19 Dec) → today's prints below.
Look reference: `domains/app-tab/_app-tab.md` §4-§6 + «Regras»; `domains/navbar/_navbar.md` §1-§2; values `valores.md`; target demo `kit_types/r3_d4_componentes.jpg` + `r3_ambientes.jpg`.

## 0. The decided prints (opened) and Unity today (printed today, after U3)
| What | Mockup | Unity today (4 looks: Premium light · dark · Playful light · dark) |
|---|---|---|
| Level-4 demo, 3 walls (target of #1-#2) | ![](../../../_4.2_TileStories_Lab/design_review/kit_types/r3_d4_componentes.jpg) ![](../../../_4.2_TileStories_Lab/design_review/kit_types/r3_ambientes.jpg) | ![](today_demov12media1.jpg) (closest page: V12 Media 1) |
| Top bar + search (§4) | ![](../../../domains/app-tab/screens/barra-topo-looks.jpg) | ![](today_demov12item.jpg) (head) · ![](today_pagebars.jpg) (forms) · ![](today_demov12homebar.jpg) (search row) |
| Command rows (§5) | ![](../../../domains/app-tab/screens/comandos-looks.jpg) ![](../../../_4.2_TileStories_Lab/design_review/kit_types/r3_comandos.jpg) | ![](today_demov12item.jpg) (middle) |
| Sub-row (§6), chevron in its line's colour | ![](../../../domains/app-tab/screens/sub-row-looks.jpg) ![](../../../_4.2_TileStories_Lab/design_review/kit_types/r3_sublinha_chevron.jpg) | ![](today_demov12subrow.jpg) |
| Card bar (navbar §1) | ![](../../../domains/navbar/screens/barra-cartao-looks.jpg) ![](../../../_4.2_TileStories_Lab/design_review/kit_types/r3_navbar.jpg) | ![](today_demov12cardbar.jpg) |
| Main bar (navbar §2) | ![](../../../domains/navbar/screens/barra-principal-looks.jpg) | ![](today_demov12homebar.jpg) (foot) |

Biggest gaps (seen on the prints): (1) **bars paint themselves**: TsNavBar fills its body, disc, pill and underline in C# (`KitPaint.Face` ×4, own tokens `--ts-bar`, `--ts-chrome-glass-hero`, `--ts-hair`, `--ts-navbar-wash`); Nav.uss/Page.uss/Timeline.uss hold 101 colour/border/opacity lines (`--ts-subrow-line`, `--ts-chosen-border`, `--ts-cta-line`, `--ts-commands-rule`, `--ts-surface`, `--ts-period-key-edge`); the top bar is a TsPanelBar band + TopBarRule ramp + capsule + foot line, not level 1's `TsSurface.Top`. So 1.2.2/1.2.13/1.2.14 edits don't reach the bars. (2) **card bar shape inverted**: Unity raises a bell under the chosen disc (About); the decided print sinks the bar into a cradle under it (NB-101) and the 2 shape tests near the pill ends are red. (3) **command rows** keep a divider and three forms; the print has none and 132 px. (4) **search row** holds mic + filter discs inside the field; the print has the filter as an icon only. (5) **no kit filters panel**: Media's `GalleryFilterBar` (domain) builds it; the level-3 demo builds it by hand. (6) Playful dark main bar words unreadable; ✦ rides ~29 pt.

## 1. Search (exists / none found)
- `TsTopBar` (374 l., forms Row/Large/InPanel/Pinned, Lead/Trail/Title/Path, capsule, foot line) · `TsPanelBar` (band) · `TopBarRule` (ramp stops) · `TsFade` (painter) · `TsSurface.Top` (level-1 band, 90 % → 0 / 132 px, blur fading; used by the level demos only) → **extend TsTopBar onto TsSurface.Top**.
- search bar: `ctx --find "search bar"`, grep `TsSearchBar`, `SearchBar`, `search-bar` → **none in the kit**; TsField kind `search` (element E12, `--ts-el-field-search`) + `Find/Runtime/Screen/Search/SearchOverlayView` (domain). 
- filters panel: grep `TsFilterPanel`, `FilterPanel`, `filter-panel` → **none in the kit**; exists `Media/Runtime/Page/GalleryFilterBar.cs` (SubRowView in panel mode + head + foot, Media rules), `ComponentGalleryLevels.Level3` (by hand).
- `SubRowView` (325 l., options Layout row/scroll · Well raised/sunk/glow · Period raised/glow_underline/outline, KitOptions), `SubRowArc`, `SubRowEdgeRule`, `SubRowFitRule`, `ScrollPaper`, `TsTimeline` (478 l., 3 looks), `TsPeriodKey`, `TsPeriodHead`, `TsChevron` (U3: light disc + line) → extend.
- `TsCommandRows` (62 l., Floors/Banded/One, Rule, item floor `Wear("well")`, all floor `TsParts.Volume`); `TsTransport` (Mini/, static keys, main = `"main"` kind l) → extend. Users of Banded/One: `Media/Runtime/Page/MediaItemPage.cs:641` only.
- `TsNavBar` (602 l., Shapes floating/full_width, Fills solid/glass/clear, Indicators raised/pill/underline/none, HiLooks raised/lit, painted body), `NavBarShapeRule` (bell/cradle path, 14 tests, 2 red), `NavBarLookRule` (labels, ink tokens), `ItemBarRule` → extend.
- exists (U3): `ElementPick` + `ButtonStateRule.Pick(theme, token)` + `TsSurface.Wear(el, pick, size, hue)` + `TsSurface.Ink` → the only painters the components call. `TsVolume`, `TsRoughFrame`, `LineRule`, `HandPenRule` paint boxes only (no path entry) → extend (D3).
- Editor: node 1.2.4 «Components» (`app.design-system.ui-components`, old rows: Navigation bar, Deformation, Highlight, Highlight look, Sub-row · Well, Sub-row · Period keys, Panel bar, Chevron, Timeline…) and the row `app.design-system.components` (list) → keys taken. `app.design-system.bars-rows`: 0 hits → free. Next free number: **1.2.15** (1.2.14 = Elements, U3).
- Data: valores «Medidas» has `--ts-navbar-*` 56·50·2·20·38 and `--ts-commands-*` 48·38·44·44·42·8; theme has `--ts-navbar-height`, `--ts-navbar-icon`, `--ts-navbar-hi-over`, `--ts-commands-rule*`, but **not** `--ts-navbar-chosen`, `--ts-navbar-guide`, `--ts-commands-well/-disc/-play/-row2/-cta/-gap`. No level-4 picks (`--ts-cmp-*`: 0 hits).
- Tests exist: `NavBarShapeRuleTests` (Services EditMode), `ThemeValuesMatchTests`, `KitUseGuardTests`/`KitUseGuardSpec` (G-E `ElementOwners`, `ElementKeptRules` incl. face-seal/face-round/__pin), `TimelineGalleryTests`, `ElementsLevelSceneTests` (print pattern), `ElementsEditorNodeTests` (row pattern). None found: `CommandRowsLayoutTests`, `ComponentsEditorNodeTests`, `ComponentsLevelSceneTests`.

## 2. Components: today vs mockup, call, owners
Design = level-3 elements + level-1/2 picks (no value) · Code = `Services/Runtime/Ui/Components/` · Editor = row of the new node 1.2.15 · Data = theme pick token (style × mode) in valores «Escolhas (nível 4)».
| ID | Component (print) | Unity today | Call · why | Composes (level 3 · level 1/2 picks) | Code | Editor row | Data |
|---|---|---|---|---|---|---|---|
| C1 | **Top bar** (✕ · title · ≤3 discs, full width) | TsTopBar row over TsPanelBar band (Gradient/Page/Opaque), capsule over pictures, foot line `--topbar-line` + hand line; in Playful dark the title loses the wall (PageBars print) | **merge**: Unity's TsTopBar API and 4 forms (clients keep them) + the mockup's band: one full-width `TsSurface.Top` (AT-273), no capsule, no foot line; title on the band | ✕/trail = `--ts-el-disc-normal` (TsIconButton) · band = level-1 top fade `--ts-surf-top-fade` + `--ts-surf-top-blur` · title = type role `title` on `--ts-ink` | `Page/TsTopBar` (drops TsPanelBar, TopBarRule ramp, capsule, `LineInk`) | Top bar: band pick · trail max | `--ts-cmp-topbar-band: top` |
| C2 | **Search bar** (field + filter icon; gear · scan discs) | TsField `search` with mic + filter **discs** inside (HomeBar print); the row is the client's | **mockup**: field = `--ts-el-field-search` (raised n1) with a leading search icon and a trailing **bare** filter icon (no disc), trail discs beside it; the row is a TsTopBar part (D2) | field E12 · trail discs `--ts-el-disc-normal` · filter icon = TsIconButton `plain` | `Fields/TsField` (Trail icon), `Page/TsTopBar.Search` | Search bar: trail icon | `--ts-cmp-search-trail: plain` |
| C3 | **Filters panel** (— MEDIA; segmented + «All · 12»; kinds; periods well; Story order · 12 shown · ⌃) | none in the kit; Media's GalleryFilterBar (domain) on SubRowView; demo by hand | **merge**: Unity's GalleryFilterBar structure (head, SubRowView body, foot) lifted into a kit component, the mockup's picks (D1) | body raised n1 · inner raised auto · segmented E13 · field-button E11 · kinds = light discs E2 (chosen ring E4) · periods = C4 well · foot: TsButton glass E10, count `small`, chevron E9 accent | new `Nav/TsFilterPanel` | Filters panel: body · inner | `--ts-cmp-filters-body`, `-inner` |
| C4 | **Sub-row** (accent line fading at the ends, chevron on it; kinds; periods well; 2nd line under the chosen key, AT-255) | SubRowView 3 layouts × 3 wells × 3 period looks; own line `--ts-subrow-line` × `--ts-chosen-border`, inner `--ts-surface`, key borders; kinds wear face-seal/face-round | **merge**: Unity's SubRowView engine (fit, scroll, close, arc, second row) + the mockup's one look: well = sunk, keys = E19, points = E18, 2nd line = raised n3 day card; Well/Period options collapse to the decided pick (AT-261) | line = level-2 glint fade in `--ts-accent` (CTA line: `--ts-gold-ink`) · chevron E9 (line colour, AT-277) · kinds E2/E4 · well sunk · keys E19 · points E18 · day raised auto | `Nav/SubRowView`, `Timeline/TsTimeline` | Sub-row: line · well · day | `--ts-cmp-subrow-body`, `-line`, `-well`, `-day` |
| C5 | **Command rows** (sunk upper tier with transport, lower common row, CTA map; 132, no divider, no words AT-226) | TsCommandRows Floors/Banded/One, `Rule` divider (`--ts-commands-rule*`), all floor own volume; Transport main = `main` kind | **merge**: Unity's API (Item/All, AddSlot, AddGap) + mockup: no Rule (AT-276), heights from tokens; Banded → Floors; One kept for full screen (Q2) | body raised n1 (auto) · item tier sunk · discs E1 38 · play E4 44 · CTA map E5 42 · progress E21 · time text `label` | `Page/TsCommandRows`, `Mini/TsTransport` | Command rows: body · item tier · sizes | `--ts-cmp-commands-body`, `-item`; `--ts-commands-well/-disc/-play/-row2/-cta/-gap` |
| C6 | **Main bar** (Explore · ✦ Guide · You) | TsNavBar floating glass; ✦ raised highlight ~29 pt; Playful dark words lost | **merge**: Unity's TsNavBar engine + mockup: body = level-1 raised n1 along the shape path (D3), items neutral ink, ✦ = CTA disc rising ~8 pt (Architect night decision), open chat → CTA + chosen | body raised n1 · outline normal / Playful brush · ✦ `--ts-el-disc-cta` / `-cta-chosen` · items TsIconButton plain, ink `--ts-ink-2` | `Nav/TsNavBar`, `Nav/NavBarShapeRule` | Navigation: body · ✦ rise | `--ts-cmp-navbar-body`; `--ts-navbar-hi-over` 8 |
| C7 | **Card bar** (Guide · About · Stories · Media · Games · Visit) | same TsNavBar; chosen rises on a **bell**; group words; Guide = TsAvatarButton | **mockup** shape: the chosen disc rises and the bar **sinks** into a cradle (NB-101, AT-250); 56/50/20/38, word 2 px under the icon (AT-267); **Unity** items and slide | chosen = `--ts-el-disc-chosen` + group hue (D3 of U3) 50 · items plain, group ink + words (chosen bold) · Guide = TsAvatarButton as is (Azu migration U4B) · body as C6 | `Nav/TsNavBar`, `Nav/NavBarShapeRule` | Navigation: sizes · sections (data) | `--ts-navbar-chosen` 50, `--ts-navbar-guide` 38, `--ts-disc-label-gap` 2; group colours (darkened where < 4.5) |
| F | TsFade · KitPaint | TsFade paints TopBarRule stops; KitPaint.Face used by TsNavBar | TsFade stays the painter under `TsSurface.Top`; **KitPaint.Face** loses its last component caller (KitPaint.Ink stays the one C# ink write) | — | `Surfaces/`, `KitPaint` | — | — |

`today_vs_mock.md` (#4) = this table + a Unity crop per row, today and after.

## 3. Decisions needing the go (recommendation first)
**D1 · Where a component's picks live** (AT-272; developer «no editor mete todos os componentes a ir buscar as superfícies e linhas selecionadas»)
- **A (rec.)** the U3 way: one choice token per component part per look (`--ts-cmp-navbar-body: "raised n1"`, `--ts-cmp-commands-item: "sunk"`, `--ts-cmp-subrow-line: "accent"`…), parsed by U3's `ElementPick`, worn by `TsSurface.Wear(el, pick)`; slots inside a component wear their element's `--ts-el-*` pick (no new token). valores gets «Escolhas (nível 4)»; ThemeValuesMatch and the Editor cells come from the U3 code.
- B · components hard-pick in C# (`Wear(Raised, N1)`): fewer tokens, but the Editor can only show them (fails #9).
- C · a ComponentPicks ScriptableObject: a second store for one table.

**D2 · Search bar and filters panel owners**
- **A (rec.)** search = `TsTopBar.Search` (a second row the bar holds: TsField search + ≤2 trail discs; uses today's `Hold(row)`), no new type; filters = new kit `Nav/TsFilterPanel` (head slots: segmented, field-button; body: SubRowView panel mode; foot: order button, count, chevron), plain composition, no Media rule inside; GalleryFilterBar adopts it in PROPAGATE.
- B · new `TsSearchBar` type + TsFilterPanel: a second owner of the top band's layout.
- C · leave both in Find/Media; the demo builds them: fails «a component composes» and #3.

**D3 · The nav bar's body on a deformed path**
- **A (rec.)** level 1/2 owners get a path entry: `TsVolume` and `TsRoughFrame`/`LineRule` take an optional outline callback (`Func<Rect, Painter2D path>`); TsNavBar hands them `NavBarShapeRule`'s path and stops painting (fill, line, shadow, wash, pill, underline). The chosen disc becomes a real `TsIconButton` (chosen + group hue); ✦ a TsIconButton CTA; Guide the TsAvatarButton.
- B · the bar a plain rounded TsSurface and the chosen disc floats over it: loses the decided cradle (NB-101).
- C · TsNavBar keeps its painter, reading SurfaceRule colours: still paints itself; G-E can't cover it.

**D4 · One look per component** (AT-261; old names accepted until U6, setters map them)
- TsNavBar: Fill → glass n1 (solid, clear go); Indicator → raised (pill, underline, none go); Shape → floating (full_width goes, unless a client uses it: checked at build, one line); HiLook raised (lit goes).
- SubRowView: Well → sunk, Period → raised n3 (glow, glow_underline, outline go); layouts row/scroll kept (function). Kinds lose face-seal/face-round → light disc E2.
- TsCommandRows: Banded → Floors; One kept (Q2). TsTopBar: capsule and foot line go; 4 forms kept (they are layouts).
- Retired tokens (aliases, kit stops reading; deleted U6): `--ts-subrow-line`, `--ts-commands-rule*`, `--ts-navbar-wash*`, `--ts-chrome-glass-hero`, `--ts-chrome-line-hero`, `--topbar-line`, `--ts-period-key-edge`; component reads of `--ts-chosen-border`, `--ts-outline`, `--ts-cta-line`.
- Editor 1.2.4 old rows (Navigation bar fill/indicator/highlight look, Sub-row · Well, · Period keys, Panel bar) → read-only «decided: …» notes pointing to 1.2.15 (deleted U5/U6).

**D5 · Demo**: `DemoLevel4` (+Sun, +Dark) = the r3_d4 screen with the real TsTopBar + search, TsFilterPanel, TsNavBar card; notice and Live stay level-3 placeholders (U4B). `DemoComponents` page = the parts the screen lacks, at the prints' places: command rows (r3_comandos), sub-row accent + CTA lines (r3_sublinha_chevron), main bar (barra-principal). Per-component sheets (#3) cropped from these by rects.

**D6 · Editor node**: new «Bars and rows» at **1.2.15** (key `app.design-system.bars-rows`, `moved` for U5 → 1.2.5 Componentes). Rows: Top bar (band pick) · Search bar (trail) · Filters panel (body, inner) · Sub-row (line, well, day) · Command rows (body, item tier, 6 sizes) · Navigation (body, sizes 56/50/20/38/2, ✦ rise) · Card bar sections (read-only: the data, 4.2) · Demo screen (level 4, wall picker) · Components page. Every pick cell = U3's popup cell.

## 4. Build steps (each: exists/new · proof)
1. **Data**: valores «Escolhas (nível 4)» (D1 rows, 4 looks, from the prints) + the missing «Medidas» tokens into the theme; group colours that miss 4.5 on the bar darkened (named in valores); regenerate. Extend · ThemeValuesMatchTests (#10).
2. **Shape** (D3 + carried reds): NavBarShapeRule cradle near the pill ends (trough concentric at group 0/last; shoulders keep > half radius by narrowing the cradle, not the disc); path entry on TsVolume/LineRule/HandPenRule. Extend · NavBarShapeRuleTests (#6: 56/50/2, ✦ 8, cradle at any position incl. both ends).
3. **TsNavBar** main + card on the picks; first 4-look sheet (card bar vs barra-cartao-looks) within 45 min of this step.
4. **TsTopBar** + search (D2) on `TsSurface.Top`; **TsFilterPanel**; **SubRowView/TsTimeline** (D4); **TsCommandRows/TsTransport** (no Rule, tokens). Sheet per component as each lands.
5. **Demo** D5 · ComponentsLevelSceneTests (#11) prints normal/sun/dark + `parts/` (#1-#3); sheets mockup above Unity.
6. **Contrast** (#5): `surface_contrast.py` pairs: title on the top band, nav words on n1 body (each group), field placeholder, commands time text, sub-row words, chosen ink on group hue · 3 walls × 4 looks → contrast.md. Carried: sun wall Premium dark title 4.46 / eyebrow 4.19 → raised at the level-1 owner (`--ts-surf-raised-n1-face` dark alpha or `--ts-surf-top-fade` stop), never per page.
7. **Guard** (#8): G-E `ComponentOwners` (TsTopBar, TsFilterPanel, SubRowView, TsTimeline, TsCommandRows, TsTransport, TsNavBar + Page/Nav/Timeline.uss rules of their classes); `ElementKeptRules` loses face-seal, face-round (gone with D4) and `__pin` (slider pin wears `ts-surf--hue-ok`); planted-literal self-test.
8. **Editor 1.2.15** (D6) · ComponentsEditorNodeTests (#9): one real click per row; changing `--ts-surf-raised-n1-face` in 1.2.2 repaints top band, nav body and command rows (pixel compare).
9. CommandRowsLayoutTests (#7, PlayMode on DemoComponents: 132 ± 1, no Rule child, tier heights = tokens); today_vs_mock.md (#4); round_check; fresh reviewer.

## 5. ID checklist
| ID | Line | Plan |
|---|---|---|
| AT-272 | only levels 1-2 carry values; 3-5 choose | D1, G-E on components |
| AT-273 | top bar full width, no capsule, 90 % → 0 / 132, blur fades | C1, D4 |
| AT-276 · AT-226 | commands two tiers, no divider, 132; no words | C5, #7 |
| AT-255 · AT-277 | 2nd line under the chosen key; chevron in its line's colour | C4 |
| AT-267 · NB-101 · AT-250 | 56/50/20/38/2, glass body; chosen rises, bar sinks | C7, D3, #6 |
| NB-18/55/56 | ✦ bigger, gold, doesn't deform the bar | C6 (rise 8: Architect) |
| AT-264 | text ≥ 4.5 on 3 walls (nav words 4.5, not NB-99's 7) | step 6, darken failing groups only |
| AT-275 | Playful = Premium glass + fine brush on every element | D3 brush on the path |
| AT-261 | one part per function | D2, D4 |
| AT-269 | group colours one home | C7 reads `--ts-family-*` only |
| Dev words | merge/mockup/Unity per component; global tokens; Editor drives all | §2 Call, D1, D6 |

## 6. Questions (recommendation taken if no answer)
- Q1 Top bar foot line (AT-214 B) is not in the decided print. Rec.: drop it in every form; a client page that needs a divider gets it in PROPAGATE from level 2 `--ts-divider`.
- Q2 TsCommandRows `One` (full-screen one row, MediaItemPage): not in the print. Rec.: keep as a layout of the same picks (function), Banded → Floors.
- Q3 Page/Opaque top bands (PageBars print, item pages over a picture) → Rec.: all wear the one `top` pick; clients re-checked in PROPAGATE.
- Q4 Search row's mic disc (HomeBar today) is not in the print. Rec.: the mic stays a trail slot the client may fill (Find), hidden in the demo.
- Q5 Changing bars changes every client page (intended). Rec.: run besides the named tests the neighbours that pin today's look (`TsFieldNavBarTests`, `TimelineGalleryTests`, `DemoPagesGalleryTests.SubRowFrame_*`, `TopBarPrintsTests`, `MainScreenSceneTests`, `CardFlowSceneTests`) and fix tests that pin a retired look, one line each.
