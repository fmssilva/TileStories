# U-CL-KIT-U2 · plan sheet · App tab level 2 (lines and light)
Size L · Stage plan · Base b550239 (HEAD 39d5590) · Unity MCP answers, console 0 errors (18 Dec).
Look reference: `domains/app-tab/_app-tab.md` §2 + «Regras»; values `domains/app-tab/valores.md` (level 2); the level-2 table and CSS of `design_review/kit_types.html` §1d (lines 296-320, 744-829), which valores.md is drawn from.

## 0. The decided prints (opened)
| What | Print |
|---|---|
| Level 2, one look | ![](../../../domains/app-tab/screens/linhas.jpg) |
| Level 2, 4 looks | ![](../../../domains/app-tab/screens/linhas-looks.jpg) |
| Playful brush at 2x | ![](../../../domains/app-tab/screens/pincel.jpg) |
| Outline A · **B (final)** · C | ![](../../../_4.2_TileStories_Lab/design_review/kit_types/r3_contornos_ABC.jpg) |
| The 3 walls | ![](../../../_4.2_TileStories_Lab/design_review/kit_types/r3_ambientes.jpg) |
| Parts map (my reading, L1-L11) | ![](parts_map.jpg) |
| Unity today, demo screen (level 1 only, no lines; U1 close) | ![](../../../../TestEvidence/rounds/U-CL-KIT-U1/normal.jpg) |
| Unity today, lines on a page (V12 item, 4 looks; U1 did not touch any line file or token: `git diff 98708a1 b550239` on them is empty) | ![](../U-CL-KIT-U1/today_unity_v12item.jpg) |

Biggest gaps: (1) **Premium has no outline** (`--ts-outline-width: 0`; only a 1 px flat `--ts-app-glass-edge` hair); the mockup has a 1.5 px ring lit on top and shaded below on every raised face, 1 px on n2/n3, gold on CTA. (2) **Playful's line is the old pen** (2.1 px, 2 wobbles, corner thinning, a dark lip copy under it); the mockup is a fine brush (1.6/1.1/2.2 px, 3 wobbles, slow + fast width, long tapers, 10 px overshoot, no lip). (3) The light line fades 0/30/70/100 at 4 px soft; mockup 0/22/78/100 at 1.5 px, 9 % inset; discs get a 10 o'clock arc, not a star.

## 1. Search (exists / none found)
- `ctx --find "outline gradient"`, `"rim light"`: none found as a part; grep `--ts-outline` → 12 uses (border colour of Controls/Fields/Lists, hand ink of TsRoughFrame, TsHalo edge, FullBalloonView tape edge).
- exists: `Surfaces/VolumeRule.cs` `ShadowLayer.Graded` (top → mid@MidAt → bottom colour, per vertex row) + `TsVolume` band mesher → **the outline engine** (an inset layer, spread = width, graded = the 3 stops). Extend.
- exists: `Surfaces/TsRoughFrame.cs` → `HandShapeRule.Centre` → `HandPenRule` (the only hand-line chain; `TsTopBar`, `TsSurface.Strip`, `TsParts.Frame` all make a TsRoughFrame; `TsHalo` only reads `BalloonOutline`). `DemoHandRule` is the pointer hand, not a line. Extend the chain, no second painter.
- exists: `Surfaces/GlintRule.cs` + `TsGlint.cs` (line, streak, star, low streak, Playful shine strokes) + `GlintRuleTests.cs`. Extend.
- exists: `Surfaces/TsHalo.cs` + `Theme/Rules/GlowRule.cs` (`--ts-glow-*`, `--ts-cta-halo`, `--ts-halo-rim`, sparks) → halo CTA. `Messages.uss` `--ts-notice-light` → halo state.
- exists: `Lists/TsDivider.cs` (track · rail; `--ts-progress-track`, `--ts-line`). Extend.
- exists: `Editor/Theme/SurfaceValues.cs` + `SurfaceTokenImport.cs` (valores.md reader, level 1 only: regex `\|\s*1\s*\|`) → extend to level 2. `ThemeValuesMatchTests`, `KitUseGuardSpec/Tests`, `ThemeTokenGuardTests` → extend.
- exists: `Editor/Design/SurfaceRows.cs` (1.2.2, `DemoOf` normal/sun/interior) → the row pattern. `Dev/ComponentGallery/ComponentGalleryLevels.cs` (DemoLevel1 x 3 walls) → add level 2.
- none found: `HandPenRuleTests`, `LineRule`, `LinesEditorNodeTests`, `--ts-line-*`, `--ts-halo-cta/-state`, `--ts-divider-*` (new).
- **Editor 1.2.3 is taken** by «Elements» today (EditorIndex); renumbering is U5 (Out) → D5.

## 2. Parts: today vs mockup, call, owners (the 4 dimensions)
Design = kit part + token · Code = `Services/Runtime/Ui/Components/` folder · Editor = row of the new node · Data = theme key (style x mode).
| ID | Part (print) | Unity today | Call · reason | Design | Code | Editor row | Data |
|---|---|---|---|---|---|---|---|
| L1 | outline normal, n1, 1.5 px, light top → shadow bottom (3 stops) | Premium: none (width 0), flat 1 px hair; Playful: hand line | **merge**: Unity's graded inset layer (TsVolume), mockup stops (AT-274 B) | `LineRule` picks it for raised n1; Premium + dark looks; Playful → L11 instead (kit_types §1d «substitui o contorno no Playful») | `Surfaces/` | Outline · normal (top, mid, mid at, bottom, width) | `--ts-line-outline-top/-mid/-mid-at/-bottom`, `--ts-line-outline-width` |
| L2 | outline fine, n2 · n3, 1 px (2 stops) | `--ts-nested-line` (Playful ink), Premium none | **merge** as L1 | step n2/n3 | `Surfaces/` | Outline · fine | `--ts-line-outline-fine-top/-bottom`, `-fine-width` |
| L3 | outline chosen, accent 2.5 px (chosen point: 2 px face gap + 2 px accent) | `--ts-chosen-border` 2 px solid border | **merge**: Unity's border (cheap, exact), mockup width; gap ring = 2 outer layers | tone Chosen | `Surfaces/` | Outline · chosen width | `--ts-line-outline-chosen-width`, colour = `--ts-accent` |
| L4 | outline CTA, gold 2 px, #FFF1C8 → #F2B544 45 % → #B8802C | TsHalo gold ring band | **merge**: graded layer (L1 engine), mockup gold stops; Playful: brush CTA (L11) | tone Cta | `Surfaces/` | Outline · CTA | `--ts-line-outline-cta-*` (values not in valores.md: Q1) |
| L5 | light line, 1.5 px at 2.5 px from top, 9 % inset, fades 0/22/78/100 | TsGlint line 0/30/70/100, 4 px soft, 6-8 % inset | **merge**: TsGlint/GlintRule, mockup stops, width, inset | raised, not disc | `Surfaces/` | Light line (colour, fade, width) | `--ts-glint-line`, `--ts-glint-fade`, `-line-width`, `-line-inset`, `-line-y` |
| L6 | disc light: 10 o'clock arc, 1.6 px, 34 x 30 % at 18/12 %, -12°, .9 | star blob (off: `--ts-glint-points 0`); Playful shine strokes | **mockup**: arc as GlintForm.Disc; streak/star/strokes off by token (D4) | raised disc, not light, not CTA | `Surfaces/` | Light line · disc arc | `--ts-glint-arc-*` |
| L7 | halo CTA: gold `0 0 14px 1px` (.42 light / .30 dark) + .75 px ring; Playful + 3 gold ticks | TsHalo + GlowRule; dark glow strength too strong (carried from U1); sparks | **merge**: TsHalo engine + sparks, mockup values; renamed `--ts-halo-cta*` | tone Cta | `Surfaces/` | Halo · CTA (colour, blur, spread, strength) | `--ts-halo-cta`, `-blur`, `-spread` |
| L8 | halo state: 2 px light line at the bottom 14-86 % + 10 px glow + soft pool under (state colour) | `--ts-notice-light` in Messages.uss | **merge**: TsHalo gets a State kind (one halo part, AT-261), mockup values | tone Inverse + state colour | `Surfaces/` (Messages.uss only drops its local look) | Halo · state | `--ts-halo-state-*` |
| L9 | divider: 2 px, radius 2, ink2 at 30 % | TsDivider track (`--ts-progress-track`) / rail (`--ts-line`) | **merge**: TsDivider, mockup values; one look for track and rail | divider | `Lists/` | Divider (thickness, colour) | `--ts-divider-width`, `--ts-divider` |
| L10 | gold ring on the now/CTA time dot (2.5 px + glow 10 px 2 px .55) and the gold ring of the light disc under it (carried) | none (U1 demo: plain n3 dot, plain light disc) | **mockup**: L4 + L7 on a disc of tone Cta (gold = CTA/path, AT-217) | tone Cta on a disc | `Surfaces/` | (L4, L7 rows) | (L4, L7 tokens) |
| L11 | Playful brush, every raised/sunk/light face; normal 1.6 · fine 1.1 · CTA 2.2 px; wobble 1.1 px at 3/8/19; width ±35 % slow + ±22 % fast; taper 9 x 2 px to 12 %; overshoot 10 px; soft 0.25 px; no lip | old pen: 2.1/1.4/3.4 px, wobble 3+7, swell 2, corner thin .55, seam 8, end .25, lip copy | **mockup** shape inside **Unity's chain** (TsRoughFrame → HandShapeRule → HandPenRule): one painter (Restriction) | style balloons, weight by step/tone (fine = n3, sunk, light) | `Surfaces/` | Brush (3 weights, wobble, taper, overshoot, soft, ink, fine ink) | `--ts-hand-normal/-fine/-cta`, `--ts-hand-wobble/-taper/-overshoot/-soft`, `--ts-hand-ink/-ink-fine` |
Every level-2 row of `valores.md` (3 tokens + the 4 «Medidas» lines) maps to L1, L2, L5, L11; L3, L4, L7-L10 have values only in kit_types.html (Q1). `today_vs_mock.md` (#4) = this table + a Unity crop per row.

## 3. Decisions needing the go (recommendation first)
**D1 · How the outline is drawn** (UI Toolkit borders are one colour a side)
- **A (rec.)** one more TsVolume layer: inset, spread = width, `Graded` (top, mid@at, bottom). The engine exists (U1's relief uses it), follows every radius, one mesh, no new element.
- B · a TsOutline child stroking with painter2D: strokes are one colour, so a gradient needs N segments with seams.
- C · per-side border colours (top light, sides mid, bottom dark): free, but hard joins in the corners and no 35 % stop; fails AT-274's print.

**D2 · Who picks the lines: `LineRule.Of(style, depth, tone, step)`** (pure) → outline kind + width, glint form, halo kind, brush weight + ink. `TsSurface.Wear(el, depth, tone, step)` wears them (hand line made only in Playful), so every component that wears a surface gets its lines from the same pick (developer's Editor line). Old `Wear(el, kind, hand)` maps through the same rule until U6.
- B · each component sets its `--hand-*`/border lines in its USS (today's way): keeps 40+ local line settings, against «global tokens, not local».

**D3 · The brush** in the one chain: `HandPenRule.Brush(spec)` = the mockup's `brushPath` (kit_types.html l. 748), reading `--ts-hand-*`; `HandShapeRule.Centre` calls it when the look has a brush (Playful); the old pen branch and its tokens (`-corner-thin`, `-seam`, `-swell`, `-lo/-hi`, `-amp`) become unused → deleted in U6 (clients' Playful lip stays set by their USS until U4).
- Soft edge: **A (rec.)** one feather ribbon (+2 x soft, 35 % of the ink) round the fill; B · rely on the mesh's antialiasing (0.25 px is under a pixel at 1x, visible at 2x).

**D4 · Old tokens and variants**: as U1: old names stay as `role:` aliases of the new (`--ts-outline` → `--ts-hand-ink`, `--ts-nested-line` → `--ts-hand-ink-fine`, `--ts-cta-line` → `--ts-line-outline-cta-mid`, `--ts-chosen-border` → `-chosen-width`, `--ts-cta-halo` → `--ts-halo-cta`, `--ts-hand-bold` → `--ts-hand-cta`); the kit stops reading them (ThemeTokenGuard retired list, kit scope). Glint streak, star, low streak and Playful shine strokes have no level-2 print: set to 0 by token now (`--ts-glint-points 0`, `--ts-glint-stroke` clear), code deleted in U6 (AT-261).

**D5 · Editor node number**: 1.2.3 is «Elements» until U5.
- **A (rec.)** new node «Lines and light» at **1.2.13** now (free number, key `app.design-system.lines`), listed in `moved` for U5 to make it 1.2.3; tests find it by key, never by number. Rows: L1, L2, L3, L4, L5, L6, L7, L8, L9, L11 (one design cell Theme x Mode each, SurfaceRows' write-asset + regenerate) + «Open the demo screen» (level 2, wall picker normal · sun · interior).
- B · rows under 1.2.2 Surfaces: one node for two levels, against AT-272 «one demo per level».
- C · renumber now: violates Out.

**D6 · Outline data shape**
- **A (rec.)** split each valores gradient into colour + number tokens (`-top`, `-mid`, `-mid-at`, `-bottom`): existing slots, colour cells in the Editor, the reader splits `linear-gradient(...)`; ThemeValuesMatch rebuilds the text and compares.
- B · a new `ThemeColourStops` slot: a new data type through asset, generator, table, resolver and drawer, for 3 tokens.

## 4. Build steps (each: exists/new · proof)
1. **Theme data**: `SurfaceValues` reads level-2 rows and the 4 «Medidas» lines (D6 A) and lays them per look; aliases (D4); regenerate USS. Extend · ThemeValuesMatchTests (#9).
2. **LineRule + TsVolume outline layer** (D1 A, D2) + `TsSurface.Wear` wears lines. New/extend · LineRuleTests (in GlintRuleTests' folder), first 4-look sheet within 45 min of this step.
3. **Light line** (L5, L6): GlintRule stops/inset/width from tokens, disc arc. Extend · GlintRuleTests (#6).
4. **Brush** (D3) in HandPenRule. Extend · HandPenRuleTests (#5): width in [0.05, 1.57] x base, taper to 12 % over 9 steps, overshoot 10 px, same seed = same polygons; brush_2x.jpg beside pincel.jpg (#3).
5. **Halo CTA + state, divider, gold ring** (L7-L10), dark-look CTA glow strength. Extend.
6. **Demo screen level 2**: `ComponentGalleryLevels` builds level 1 or 2 (pages DemoLevel2/-Sun/-Dark), nothing local. Extend · normal/sun/dark.jpg via `tools/sheet.py` (#1, #2) + outline contrast (n1 top edge ≥ 1.6:1 vs its face, kit_types acceptance) with `tools/surface_contrast.py`.
7. **Kit migration**: kit sheets/parts drop line literals and old names → `--ts-line-*`/`--ts-hand-*`/`--ts-glint-*`/`--ts-halo-*`/`--ts-divider-*`; KitUseGuard new guard G-W (a width/colour literal on a line, rim, glint or halo in kit or demo code) with a planted-literal self-test (#7).
8. **Editor 1.2.13** (D5) · LinesEditorNodeTests, one real click per row (#8).
9. **today_vs_mock.md** (#4), `round_check`, fresh reviewer.

## 5. ID checklist
| ID | Line | Plan |
|---|---|---|
| AT-272 | 5 levels; only 1-2 carry values; one demo per level | L1-L11 all theme tokens; demo level 2; node 1.2.13 opens it; G-W guard |
| AT-274 | outline light top → shadow bottom, all looks (B) | L1, L2, L4, D1 A, D6 A; Playful = brush (kit_types §1d) |
| AT-275 | Playful: glass + relief as Premium, fine brush on every element (1.6/1.1/2.2, slow + fast, tapers, 10 px, soft) | L11, D3; level-1 relief untouched |
| AT-262 (brush) | natural thin fluid brush, variable width and wobble; demo = global parts only | L11 (3 wobbles, 2 width waves), D3, step 6 «nothing local» |
| AT-217 | gold only CTA, Guide, path | L4, L7, L10 only on tone Cta |
| AT-261 | one part per function; unused variant goes | one halo (CTA + State kinds), one divider look, glint variants off (D4) |
| Carried U1 | gold ring on the chosen time dot; dark CTA glow strength | L10, L7 step 5 |
| Dev 18 Dec | merge/mockup/Unity per part; rename types; global tokens; one group per round; Editor: all components read the selected lines | §2 Call column; D2 LineRule; D4; D5 |
| Restrictions | one hand-line chain; no look value outside the theme; contrast wins | D3 in HandPenRule; G-W; step 6 contrast |

## 6. Questions (recommendation taken if no answer)
- Q1 valores.md has only 3 level-2 rows + the brush «Medidas»; the CTA gold outline, chosen width, halo CTA/state, disc arc and divider values exist only in kit_types.html (l. 30-46, 296-320). Rec.: the domain lead adds them to valores.md (its source table `TN`, l. 744) before build; if not, I read them from those lines, name each line in `today_vs_mock.md`, and ThemeValuesMatch covers only valores' rows.
- Q2 Playful: the mockup hides the outline (brush instead) and has no lip; AT-274 says «all looks». Rec.: follow the print (brush replaces the outline in Playful; outline in the 2 Premium looks), lip off in the level-2 pick; clients' USS lips go in U4.
- Q3 Node number (D5): 1.2.13 until U5. Rec.: A.
- Q4 The mockup's nav bar has the cradle (outline follows it); U1's demo nav bar is a plain pill. Rec.: the demo keeps the pill (cradle = U4, with the 2 NavBarShapeRule reds on the BOARD).
