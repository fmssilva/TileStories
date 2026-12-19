# U-CL-KIT-U3 · plan sheet · App tab level 3 (elements)
Size L · Stage plan · Base 666528c (HEAD ac67de0) · Unity MCP answers, console 0 errors (19 Dec 00:3x).
Look reference: `domains/app-tab/_app-tab.md` §3, §8 + «Regras»; values `valores.md`; the level-3 table and grids of `design_review/kit_types.html` §2 (l. 934-961), §4 (group colours, l. 994-1005), §9.4 U3 row (l. 1140).

## 0. The decided prints (opened)
| What | Print |
|---|---|
| Level 3, one look | ![](../../../domains/app-tab/screens/elementos.jpg) |
| Level 3, 4 looks | ![](../../../domains/app-tab/screens/elementos-looks.jpg) |
| Level-3 demo (the target of #1-#2) | ![](../../../_4.2_TileStories_Lab/design_review/kit_types/r3_d3_elementos.jpg) |
| Controls, one look · 4 looks | ![](../../../domains/app-tab/screens/controlos.jpg) ![](../../../domains/app-tab/screens/controlos-looks.jpg) |
| Chevron in the colour of its line (AT-277) | ![](../../../_4.2_TileStories_Lab/design_review/kit_types/r3_sublinha_chevron.jpg) |
| Disc states table + grids (kit_types §2, captured 19 Dec from the page; the target of #3) | ![](disc_states_mock.jpg) |
| Parts map (my reading, E1-E21) | ![](parts_map.jpg) |
| Unity today, per element, 4 looks (kit audit crops, 18 Dec; U1 renamed faces to `--ts-surf-*`, U1/U2 changed no element shape; the build's first sheet re-prints today) | ![](today_unity_elements.jpg) |
| Unity today, the demo screen (level 2, U2 close) | ![](../../../../TestEvidence/rounds/U-CL-KIT-U2/normal.jpg) |

Biggest gaps: (1) **elements paint themselves**: 6 element sheets set `background-color`, `border-*`, `opacity`, `--hand-*`, `--vol` (Buttons.uss alone: 18 face, 12 border, 26 hand lines) and `ButtonStates.Paint` writes an HSL role face in C#; none wears `TsSurface.Wear`, so 1.2.2/1.2.13 edits don't reach them. (2) **no light disc state** (AT-266): TsChevron is its own face (`--ts-chevron-*`). (3) **group colours in 4 copies**, Unity's `--ts-family-*` (UnityKeeps) ≠ the mockup's ROLE (l. 385), and the coloured button uses a second family `--ts-role-*`. (4) **TsButton has 8 kinds, the decision 5** (outline, outline-bold, cta go); slider/switch track is the old «calha» (`--ts-track-floor`).

## 1. Search (exists / none found)
- `ctx --find "button state"`, `"disc state"`, grep `ButtonStateRule` → exists: `Buttons/ButtonStateRule.cs` (State Normal/Cta/Selected/CtaSelected, role hue HSL) + `ButtonStates.cs` (classes, halo, `Paint`) + `ButtonStateRuleTests` (6 tests). **Extend** (the one state owner).
- exists: `Surfaces/TsSurface.Wear(el, depth, tone, step, size, mark)` + `SurfaceRule` + `LineRule` (U1/U2) → the only painters the elements will call. `SurfaceTone.Chosen` face = `--ts-accent` (no group hue yet) → extend.
- exists: `Page/TsChevron.cs` (Primary/Secondary, 3 wears) → becomes the light disc state (D5). `ctx --find "light disc"`, `"chevron light"`: none other.
- exists: group colours `--ts-family-*` (`Editor/Theme/ThemeTableImport.UnityKeeps`, `Theme.default.asset`), `--ts-role-*` + `--ts-role-hue-*` (ButtonStateRule) → one home (D3). `DefaultCategoryStyles.cs` (balloon categories) is the wall's: not touched (kit_types §4).
- exists: `Dev/ComponentGallery/ComponentGalleryLevels.cs` (DemoLevel1/2 × 3 walls) → add level 3; `DemoV12Controls` page (controls print) exists → the controls sheet.
- exists: `Editor/Design/SurfaceRows.cs` (`Cell`, `Demo`) + `LineRows.cs` (1.2.13) → the row pattern; `SurfaceValues`/`SurfaceTokenImport` (valores reader, levels 1-2) → extend to the level-3 «escolhas» and group colours; `ThemeValuesMatchTests` → extend.
- exists: `TestKit/EditMode/Guards/KitUseGuardSpec.cs` (`FaceOwners`, `LineOwners`, G-W) → add the element guard (#7).
- exists: `tools/surface_contrast.py` (step pairs) → add text/icon pairs (#5).
- none found: `ElementsEditorNodeTests`, `--ts-el-*`, `DiscState`, a disabled alpha token, a demo of disc states (queries: `ElementsEditor`, `--ts-el-`, `Disabled`, `disc-states`, `DemoDisc`).
- Editor key `app.design-system.elements` is free (0 hits); 1.2.3 «Elements» = fonts/type/icons (renamed in U5).

## 2. Parts: today vs mockup, call, owners (the 4 dimensions)
Design = the level-1/2 pick (no value) · Code = `Services/Runtime/Ui/Components/` · Editor = row of node 1.2.14 · Data = theme choice token (style × mode).
| ID | Element (print) | Unity today | Call · reason | Pick (level 1 + 2) | Code | Editor row | Data |
|---|---|---|---|---|---|---|---|
| E1 | disc **normal** (top bar, search discs, close) | TsIconButton glass: own volume + frame, sheet face | **merge**: Unity's TsIconButton (48 pt hit, dot, label, faces), the mockup's pick | raised n2 (step auto by nesting) · outline fine + disc arc · Playful brush | `Buttons/` | Disc · states | `--ts-el-disc-normal` |
| E2 | disc **light** (kind row, sub-row keys, ⌃ chevrons) | none; TsChevron's own face | **mockup** (AT-266): a state of the disc | raised light · no outline · Playful fine brush · icon bold `--ts-disc-light-icon-stroke` 2.4 | `Buttons/` | Disc · states | `--ts-el-disc-light` |
| E3 | disc **coloured** (nav items not chosen) | `--ts-role-*` light HSL face when hues on | **mockup**: face stays n2, icon + label in the group colour | as normal; ink = `--ts-family-<group>` | `Buttons/` | Disc · states | `--ts-el-disc-coloured` |
| E4 | disc **chosen** (nav Media, kind «All» on light = ring) | `--selected`: accent ring or HSL strong face | **mockup**: tone Chosen, hue = accent or the group colour; on a light disc = the chosen ring | tone Chosen (hue token) · no outline; light + Chosen mark = accent ring | `Buttons/`, `Surfaces/` (hue, D3) | Disc · states | `--ts-el-disc-chosen` |
| E5 | disc **CTA** (Guide in the nav, Azu) | TsHalo gold ring + GlowRule | **merge**: Unity's halo engine (U2 L4/L7), the level-3 pick | n2 + Cta mark (gold outline + halo; Playful CTA brush + ticks) | `Buttons/` | Disc · states | `--ts-el-disc-cta` |
| E6 | disc **CTA + chosen** (✦ Guide open) | `CtaSelected` = HSL face + halo | **mockup** | tone Chosen + Cta mark | `Buttons/` | Disc · states | `--ts-el-disc-cta-chosen` |
| E7 | disc **disabled** | `opacity: var(--ts-alpha-faint)` in Buttons.uss | **mockup**: the normal pick, whole element at 42 % | normal pick + `--ts-surf-disabled-alpha` (level 1, D4) | `Surfaces/` | Disc · states | `--ts-el-disc-disabled` |
| E8 | disc **label + sizes** S 36 · M 44 · L 56, label gap 2 | sizes s/m/l by sheet px; label `ts-ibtn__label` | **merge**: Unity's sizes/label, the mockup's numbers as tokens | — | `Buttons/` | Disc · sizes, label gap | `--ts-disc-s/-m/-l`, `--ts-disc-label-gap` (valores «Medidas») |
| E9 | **chevron** in the colour of its line (AT-277) | TsChevron Primary/Secondary, own face | **mockup** inside **Unity's** TsIconButton: TsChevron = a light disc with `Line` accent → accent icon · CTA → no face, gold-ink path ring (U2 L10 `LineMark.Path`) + gold icon | light · ink accent / Path mark + `--ts-gold-ink` | `Page/TsChevron.cs` → `Buttons/` | Chevron (line: accent · CTA) | `--ts-el-chevron-accent`, `-cta` |
| E10 | **text button** (Story order, Save, Map) | 8 kinds: main tonal glass outline outline-bold text positive cta | **merge**: decided 5 types (kit_types §2) + Cta/Chosen states as on the disc; outline/outline-bold → glass, cta → glass + Cta (D6) | main = Chosen (accent) · glass = n2 · tonal = n2 opaque (Q2) · text = flat · positive = Chosen with `--ts-status-ok` hue | `Buttons/` | Text button · 5 types | `--ts-el-button-<type>` |
| E11 | **field as button** («All · 12», open = chosen ring) | TsField kind button, own border `--ts-chosen-border` | **merge** | raised n2 + Chosen mark when open | `Fields/` | Field (button) | `--ts-el-field-button` |
| E12 | **field · search** (over the camera) / content field | TsField glass/solid, `--ts-field-raised` | **mockup**: search = raised n1, content = sunk | raised n1 · sunk | `Fields/` | Field (search · content) | `--ts-el-field-search`, `-content` |
| E13 | **segmented** (Grid/Timeline, Premium/Playful) | sunk + thumb (`--ts-chosen-face`) | **merge**: Unity's TsSegmented, the per-style pick | sunk + chosen key raised n3 (Premium) · Chosen tone + ✓ (Playful) | `Controls/` | Segmented | `--ts-el-segmented-key` (per style) |
| E14 | **switch** | accent track + knob, Controls.uss | **mockup** (AT-249): sunk track, n3 knob, on = Chosen tone track | sunk · n3 · Chosen | `Controls/` | Switch | `--ts-el-switch-track/-knob/-on` |
| E15 | **slider** | `--ts-track-floor` («calha») + accent fill | **mockup**: «calha» deleted (kit_types §2) | sunk track · Chosen fill · n3 knob | `Controls/` | Slider | `--ts-el-slider-*` |
| E16 | **Azu disc** (Live, nav Guide) | TsAvatarButton, old tile portrait | **merge**: Unity's 2 faces (Azu · ✦), the CTA pick; the face picture is the Guide domain's (Q4) | n2 + Cta mark | `Buttons/` | Azu | `--ts-el-azu` |
| E17 | **status dot** (AR status, notice state) | TsStatusDot 7 kinds, own ring `--ts-dot-ring` | **merge**: Unity's kinds/statuses, the pick | raised n3 small, Bare; colour = `--ts-status-*` hue | `Buttons/` | Status dot | `--ts-el-dot` |
| E18 | **time point** plain · chosen · CTA (1755) | demo only (U2: Bare + Chosen + Cta marks) | **Unity** (U2 L10 is already the mockup) | n3 Bare · Chosen ring · Cta point halo | `Buttons/TsStatusDot` kind `event` | Status dot · time | (same) |
| E19 | **period key** (MEDIEVAL …) | TsPeriodKey (static class, SubRowView), `--ts-period-*` | **merge** | raised n3 (step auto in the sunk) · on = Chosen | `Timeline/` | Period key | `--ts-el-period-key` |
| E20 | **badge** | TsBadge 5 forms, own faces | **mockup**: tone Chosen (small) | Chosen | `Messages/` | Badge | `--ts-el-badge` |
| E21 | **progress** | TsProgress bar/segments/time, `--ts-progress-track` | **mockup**: sunk + Chosen fill | sunk · Chosen | `Messages/` | Progress | `--ts-el-progress` |
| G | **group colours** (About, Stories, Media, Games, Visit; Guide stays gold) | `--ts-family-*` (UnityKeeps, other values) + `--ts-role-*` | **mockup** values (ROLE l. 385, per look; Games = `play`) in **Unity's** `--ts-family-*` (AT-269); `--ts-role-*` → aliases of `--ts-family-*`, the kit stops reading them | — | `Theme/` | Group colours (one cell per group × look) | `--ts-family-about/-stories/-media/-play/-visit` |
| C | **chip** (TsChip) | n2 face + accent on | **merge**: n2; on = Chosen + ✓ (no level-3 print; kit_types §2 table) | n2 · Chosen | `Chips/` | Chip | `--ts-el-chip` |
`today_vs_mock.md` (#4) = this table + a Unity crop per row, today and after.

## 3. Decisions needing the go (recommendation first)
**D1 · Where an element's pick lives** (developer: «no editor … todos os componentes a ir buscar as superfícies e linhas selecionadas»; AT-272 «only levels 1-2 carry values; the others choose»)
- **A (rec.)** a choice token per element state in the theme, per look (`--ts-el-disc-normal: "raised n2"`, `"raised light"`, `"chosen · cta"` …): the 4 looks differ where the print does (segmented key); the Editor's popup cells and ThemeValuesMatch come almost free (SurfaceRows' cell); defaults = the mockup.
- B · a new `ElementPicks` ScriptableObject: a second store, drawer and generator for one table.
- C · a C# table only: the Editor could show it, not change it; fails #8.

**D2 · One pure owner: `ButtonStateRule.Pick(element, state, look) → (depth, tone, step, mark, hue token, ink token)`**, reading the D1 tokens; the elements call `TsSurface.Wear` with it and drop their own volume, frame, `KitPaint.Face` and sheet faces/borders. `State` grows to the 7 disc states (Disabled, Light, Normal, Coloured, Chosen, Cta, CtaChosen; `Of(cta, selected)` kept). The HSL role machinery (`--ts-role-hue-*`, StrongOf/LightOf) stops being read (deleted U6).
- B · a new `ElementRule` beside ButtonStateRule: two owners of «a button's state».

**D3 · Group colour on the face** (AT-269): `TsSurface.Wear(…, hue: "--ts-family-media")` → `SurfaceRule.Of` tone Chosen face = hue ?? `--ts-accent`: the face stays painted by level 1, from a token name. Ink on a filled face: `--ts-on-accent` for the accent; for a group hue the luminance rule picks `--ts-ink`/`--ts-bg` (ButtonStateRule.OnStrong, kept) through `KitPaint.Ink` (the one C# ink write).
- B · a 5th tone per group: 5 more tones in SurfaceRule for one state.

**D4 · Disabled 42 %**: a level-1 token `--ts-surf-disabled-alpha` 0.42 (row added to valores.md from kit_types §2), applied by TsSurface; elements' `--ts-alpha-faint` goes. B · a level-3 value: against AT-272.

**D5 · Chevron**: TsChevron keeps its type and API for its 15 client files and builds a TsIconButton light disc with `Line` = Accent | Cta (Primary/Secondary → one look; the 3 wears → step by nesting); its own face tokens (`--ts-chevron-*`) become aliases. B · delete TsChevron now: client pages are Out.

**D6 · Names**: kept: TsIconButton, TsButton, TsChip, TsField, TsSegmented, TsSwitch, TsSlider, TsAvatarButton, TsStatusDot, TsPeriodKey, TsBadge, TsProgress. Merged inside the kit (setter maps, old names stay accepted until U6): TsButton `outline`, `outline-bold` → `glass` (16 uses), `cta` → glass + Cta (2); TsIconButton `solid` → `glass` (2), `main` → Chosen (6), `plain` → flat (1); slider/switch «calha» (`--ts-track-floor*`) → sunk. Old tokens → aliases (`--ts-role-*` → `--ts-family-*`, `--ts-chosen-border` → `--ts-line-outline-chosen-width`, `--ts-cta-line`, `--ts-outline` in element sheets → gone), retired-list in ThemeTokenGuard (kit scope).

**D7 · Demo**: **A (rec.)** `DemoLevel3` (+Sun, +Dark) = the level-2 demo with the real elements at the print's places (#1, #2); a `DemoDiscStates` page = the §2 grids (7 states × S/M/L + label, 4 looks) for #3; controls on the existing `DemoV12Controls` vs `controlos-looks.jpg`. B · put switch/slider/badge/progress into the demo screen: the r3 print has none of them.

**D8 · Editor node**: new «Elements» at **1.2.14** (key `app.design-system.elements`, `moved` for U5 → 1.2.4), the U2 way. Rows: Disc states (7 pick cells) · Disc sizes + label gap · Light icon stroke · Chevron (accent · CTA) · Text button (5 types) · Field (button · search · content) · Segmented · Switch · Slider · Azu · Status dot · Period key · Badge · Progress · Chip · **Group colours** (5 groups × look; moves to 1.2.1 Base › Cores globais in U5, AT-270) · Demo screen (level 3, wall picker) · Disc states demo.

## 4. Build steps (each: exists/new · proof)
1. **Data**: valores.md gets «Escolhas (nível 3)» (one row per D1 token, 4 looks, from kit_types §2) + group colours (ROLE l. 385) + `--ts-surf-disabled-alpha`; SurfaceValues/SurfaceTokenImport read them; UnityKeeps family rows replaced; regenerate. Extend · ThemeValuesMatchTests (#9).
2. **Rule**: ButtonStateRule.Pick + 7 states, chevron line, D3 hue in SurfaceRule/TsSurface. Extend · ButtonStateRuleTests (#6): each state × 4 looks → depth/tone/step/mark; chevron accent → accent ink, CTA → Path ring + gold ink; disabled → normal pick + alpha.
3. **Disc** (TsIconButton, ButtonStates, TsChevron, TsAvatarButton): wear the pick; Buttons.uss loses faces/borders/hand/vol. First 4-look sheet (disc_states.jpg vs disc_states_mock.jpg) within 45 min of this step.
4. **Other elements**: TsButton (5 types), TsField, TsSegmented, TsSwitch, TsSlider, TsChip, TsStatusDot, TsPeriodKey, TsBadge, TsProgress; their sheets keep layout and type only.
5. **Demo**: DemoLevel3 ×3 walls + DemoDiscStates (D7), nothing local · normal/sun/dark.jpg + disc_states.jpg via `tools/sheet.py`; controls sheet vs controlos-looks.jpg.
6. **Contrast** (#5): `surface_contrast.py` text/icon pairs (label on face, icon on disc, group ink on n2, on-accent ink) on the Unity pixels, 3 walls × 4 looks → contrast.md; a pair under 4.5 → fixed at its level-1/2 token or the D1 pick, never in an element.
7. **Guard** (#7): KitUseGuard G-E: in the element files (C# + their USS) no `style.backgroundColor/opacity/border*` write, no `background-color`/`border-*-color`/`border-*-width`/`opacity`/`--hand-*`/`--vol` line; planted-literal self-test; KitPaint.Ink the only allowance.
8. **Editor 1.2.14** (D8) · ElementsEditorNodeTests, one real click per row (#8).
9. **today_vs_mock.md** (#4), round_check, fresh reviewer.

## 5. ID checklist
| ID | Line | Plan |
|---|---|---|
| AT-272 | only levels 1-2 carry values; elements choose | D1 choice tokens, D2 one rule, G-E guard, D4 alpha at level 1 |
| AT-266 | light disc = a state, no outline, bold icon | E2, `--ts-disc-light-icon-stroke` |
| AT-277 | chevron in the colour of its line; gold → transparent disc | E9, D5, test #6 |
| AT-269 | group colours one home in the theme, same in bar, balloon, buttons | G, D3, `--ts-role-*` → aliases |
| AT-253 | accent = blue (light) · ivory `#E2D8C6` (Premium dark) · sky `#93B5EE` (Playful dark) | Chosen tone reads `--ts-accent` (already U1); ThemeValuesMatch checks it |
| AT-249 | segmented + slider in a sunk well; track always visible; switch accent when on | E13, E14, E15 |
| AT-217 | gold only CTA, Guide, path | E5, E6, E9 CTA, E16, E18 only |
| AT-262 | Azu = the 3D explorer | E16 face content: Q4 |
| AT-261 | one part per function; unused variant goes | D6 merges, «calha» gone, TsChevron → disc state |
| Carried U1 | group colour on the nav disc, values from ROLE | G, E3/E4 |
| Carried U2 | `--ts-outline`, `--ts-cta-line`, `--ts-chosen-border` in element sheets | D6, step 3-4 |
| Dev 18 Dec | merge/mockup/Unity per element; names; global tokens; Editor drives all | §2 Call column, D6, D1, D8 |
| Restrictions | no literal; text/icons ≥ 4.5 on 3 walls | G-E, step 6 |

## 6. Questions (recommendation taken if no answer)
- Q1 valores.md has no level-3 picks and no group colours; acceptance #9 compares them. Rec.: I add «Escolhas (nível 3)», «Cores dos grupos» and the disabled alpha to valores.md from kit_types §2 and l. 385 (valores.md is in this round's Paths), naming the lines.
- Q2 «tonal = elevado n2 opaco»: level 1 has no opaque n2. Rec.: tonal picks raised n3 (face .92, the most opaque raised face); else a level-1 `--ts-surf-raised-n2-solid` from today's `--ts-tonal`.
- Q3 Group colours: ROLE has 5 groups; Unity also has guides, community, animate. Rec.: the 5 take ROLE's values (Games = `play`); the other 3 keep Unity's; their `-text`/`-light` companions stay until the nav-bar/balloon owners (U4) use them.
- Q4 Azu disc face: the print is a blank disc; Unity shows the old tile portrait. Rec.: level 3 does the disc (n2 + CTA); the face stays whatever the Guide domain gives (3D explorer pose when it lands, 6 Jan); no portrait change here.
- Q5 Changing elements changes every client page (intended: global owner). Rec.: run, besides the 4 named tests, the element neighbours that pin today's look (`ButtonCheckedFormTests`, `FieldButtonStateTests`, `KitFormsTests`, `K9bKitValueTests`, `KitCompositionTests`, PlayMode `ButtonStatesSceneTests`) and fix the tests that pin a retired look, one line each in the report.
