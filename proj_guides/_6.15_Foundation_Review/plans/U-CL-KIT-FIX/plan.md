# U-CL-KIT-FIX · plan sheet · the developer's 7 App tab corrections
Size M · Stage plan · Base 6059a3e (HEAD dc5fcc5, docs only since) · Unity MCP answers, tree compiles (Preflight ready); today's prints made by `ComponentsLevelSceneTests.Prints_U4B("screen")` (1 test, 12 s, Unity behind, heavy lock taken and released).
Look: `_app-tab.md` rules, §1, §2, §4 + the developer's 19 Dec words (they win over the older prints). Evidence: `TestEvidence/rounds/U-CL-KIT-FIX/` (today's prints in `today/`).

## 0. Today's prints (base 6059a3e)
| Part | Mockup | Unity today | What the developer's words change |
|---|---|---|---|
| Playful brush 2× | `screens/pincel.jpg` | `today/brush_2x.jpg` (mockup above, Unity below) | Unity matches the mockup: the ink wobbles ±1.1 px (3/8/19 waves) but **every face is a perfect rounded rect** (the face, glass, glint and shadow come from TsVolume's RRect). The outline does not change shape, so it reads as a "thick-thin line", not hand-drawn. |
| Demo screen L4, normal | `screens/superficies-looks.jpg` | `today/normal.jpg`, `today/sheet_surfaces_normal.jpg` | Bar discs (✕, map, ⌄, ⚙, scan) are raised **n2**: opaque, with no blur. The dark n1 is grey `rgba(18,19,22,.72)` (Premium) and navy `.84` (Playful); the light n1 is `.66`. |
| Demo screen L4, interior | (r3_ambientes) | `today/interior.jpg` | the same; the wall is darker |
| Demo screen L4, sun | (r3_ambientes) | `today/sun.jpg` | **goes** (comment 2) |
| Top bar | `screens/barra-topo-looks.jpg` | `today/top_bar.jpg`, `today/sheet_top_bar.jpg` | The row is 48 pt; the band is a fixed 132 pt (`--ts-surf-top-fade-height`). With no search row, the band fades over ~84 pt below the buttons. The discs are solid n2. |

## 1. The 7 comments · owner per dimension
| # | Comment | Design (kit part · token) | Code (folder) | Editor (node) | Data (file · key) |
|---|---|---|---|---|---|
| 1 | Playful brush: the **shape** wobbles | L2 · new `--ts-hand-shape-wobble` (px, low frequency), `--ts-hand-shape-waves` (lobes per loop, 2–3), `--ts-hand-corner-jitter` (share of radius ±); the ink keeps width thin–thick and drops the 19-wave (jagged) share | `Surfaces/`: **HandShapeRule** gets one `ShapeOffset(u)` outline function (seeded). **HandPenRule.BrushSides** walks it. **TsVolume** bends its face, glass, glint, relief and shadow quads along the same outline (today's `VolumeRule.Bend` is one-edge; it is generalised to the closed outline). TsRoughFrame passes the seed to both. | 1.2.3 Level 2 › Brush: 3 new rows beside Wobble (Shape wobble, Shape waves, Corner variation) | `Theme.default.asset` Playful light/dark lengths/numbers; `valores.md` level-2 rows |
| 2 | No «sun» wall | — | `Services/Dev/ComponentGallery` (Page enum `DemoLevel1..4Sun` and the Walls map), `Services/Editor/Design/{Surface,Line,Element,Bar}Rows.cs` wall maps, 4 `*LevelSceneTests` and 5 `*EditorNodeTests` `[Values]`, `tools/surface_contrast.py` PAGES | `EditorIndex.json`: the 5 «Demo screen» option lists lose `sun`, and their help says «normal or a dark interior» | `_app-tab.md`: l. 18 AT-264 becomes «≥ 4,5:1 nas paredes normal e interior», and the 9 «3 paredes» lines become «2 paredes». `valores.md`: none. |
| 3 | Top bar compact | L1 top band: height = content foot (row, or the search row) + `--ts-topbar-fade-tail` (new, pt). The 0–90 % ramp is kept (`TopBarRule.Page` with `SolidTo`), and the row height comes from its content: disc 44, or the title plus the optional path line. | `Page/TsTopBar` (band height from its content via the existing `TopBarRule.SolidTo`), `Surfaces/TsVolume` top band | 1.2.5 › Top bar: the ref becomes a row (fade tail) | asset lengths; `valores.md` «Medidas» `--ts-surf-top-fade` |
| 4 | Top bar buttons glass | L4 new pick `--ts-cmp-topbar-disc` = `raised n1` (level 1 makes n1 the glass step). A chosen or CTA disc keeps its level-3 pick. | `Components/ComponentPicks` (+ token), `Page/TsTopBar` (Slot, Where, chevrons, lead/trail discs wear it via `TsIconButton.Context = InHead`), `Buttons/TsIconButton` (InHead → level-4 pick) | 1.2.5 › Top bar discs (new pick row) | asset picks ×4; `valores.md` level 4 |
| 5 | Search bar + its discs + nav bar glass | L4 new `--ts-cmp-search` (field) = `raised n1` (moved up from L3 `--ts-el-field-search`, which retires to it) and `--ts-cmp-search-disc` = `raised n1`. The nav bar body is already `raised n1`: its glass reads once #6/#7 land (no new pick). | `ComponentPicks`, `Page/TsTopBar.Search`, `Fields/TsField` (search kind reads the L4 pick) | 1.2.5 › Search bar: the ref becomes a pick row, plus Search discs | asset picks; `valores.md` level 3 (retire `--ts-el-field-search`) and level 4 |
| 6 | Dark n1 = deep black glass | L1 `--ts-surf-raised-n1-face` dark: Premium `rgba(0,0,0,a)`, Playful dark deep navy-black (Q2). `--ts-surf-gradient` dark lowered so the white top doesn't grey it; blur/saturate raised before alpha. | `Surfaces/SurfaceRule` unchanged (values only) | 1.2.2 › n1 face (existing rows) | asset colours/numbers; `valores.md` level 1 |
| 7 | Light n1 more transparent | L1 `--ts-surf-raised-n1-face` light alpha `.66` → option sheet | values only | 1.2.2 › n1 face | asset + `valores.md` |

Searches: `none found: --ts-cmp-topbar, --ts-cmp-search` (the round file names them as owners; in the tree they are **ref rows** `bars-rows.top-bar/search-bar` and no token. The U5 plan's «Top bar, Search bar → picks» was not built). So #4/#5 create them: names `--ts-cmp-topbar-disc`, `--ts-cmp-search`, `--ts-cmp-search-disc`. `exists:` HandShapeRule/HandPenRule/TsRoughFrame (#1), VolumeRule.Bend + TsVolume.Follow (one-edge bend, NB-101 cradle → generalised), TopBarRule.SolidTo (#3), ComponentPicks (#4/5), tools/surface_contrast.py (`--ink`, #floor).

## 2. Options (the developer picks from the Unity option sheets; my pick first)
- **#1 shape.** **A (recommended)** one seeded outline shared by the face and the ink, ±2–3 px at 2–3 lobes and corner radii ±20 %, scaled down on small faces (the `LeastWobble` rule). B: only the ink, with a larger amplitude (rejected by the words «não é só a linha»). C: the Lab's full `handShape` polygons per part (heavier; the glass blur clip would need a mask). Option sheet: shape wobble 1.5 / 2.5 / 3.5 px × waves 2 / 3, both Playful looks, at 2×.
- **#6/#7 faces.** Sheet: light n1 alpha .40 / .50 / .58; Premium dark black .38 / .48 / .58; Playful dark navy-black `rgb(2,4,20)` at the same three alphas. Blur 22 → 26 where the ink measure needs it. The row picked = the lowest alpha that keeps ≥ 4.5:1 on both walls.
- **#3 tail.** 12 / 20 / 28 pt under the last row.

## 3. Steps (≈ 4 h build; a progress line + sheet ≤ 30 min each)
1. **Brush shape** (#1): rule + volume bend + tests (`HandShapeRuleTests`/`HandPenRuleTests`: the face polygon and the ink centre agree within 0.5 px; a shape offset with no jag > `--ts-hand-shape-wobble`). **First sheet: `brush_2x.jpg`** (mockup | Unity, 2 Playful looks, 3 options) ≤ 45 min.
2. **Sun out** (#2): enum, maps, index options, tests, tool, docs → `no_sun.txt` (git grep).
3. **Faces** (#6/#7) on option sheets → values in the asset + `valores.md` → `ThemeValuesMatchTests`.
4. **Glass discs + search** (#4/#5): picks, TsTopBar/TsField/TsIconButton, Editor rows → `normal.jpg`, `interior.jpg`.
5. **Top bar compact** (#3) → `top_bar.jpg` (forms Row with and without search, with the path line, 0/1/3 trail discs; 4 looks).
6. Contrast `surface_contrast.py --ink` on both walls → `contrast.md`. KitUseGuard (+ planted literal), the named tests, then `round_check`.

## 4. Acceptance additions (to the round file's 8)
| # | Dimension | Acceptance | Proof |
|---|---|---|---|
| 9 | code | the brush face and its ink follow one outline | test: HandShapeRuleTests |
| 10 | code | the sun-removed fixtures still pass | test: SurfaceLevelSceneTests, LinesLevelSceneTests, ElementsLevelSceneTests, the 5 *EditorNodeTests |
| 11 | Editor | the new rows change the demo at once | test: ComponentsEditorNodeTests, LinesEditorNodeTests |

## 5. Questions (my recommendation is taken if there is no answer, except Q1, which deletes)
- **Q1 · «Apaga tudo de sun».** The tree has a second «sun»: the **Bright light** state (`ts-sun-bright`, `BrightLightRule`, `ThemeController.SetSun`, AppShell's camera light estimate, row 1.2.1 «Bright light», the Lab export knob). It is a device auto-state that makes the glass near solid outdoors, not a style or a wall, and it lives partly in AppShell (outside the round's paths). **Rec: keep it; remove only the sun wall.** The `no_sun.txt` grep is scoped to the wall terms (`DemoLevel*Sun`, wall key `sun`, «Wall in the sun», «sol» in the app-tab docs) and lists the kept `ts-sun-bright` lines by name. If the developer meant it too, that is a separate AppShell + Lab round.
- **Q2 · Playful dark n1.** «Preto profundo» vs the rule «Playful escuro é azul-marinho». **Rec:** Premium dark gets pure black glass and Playful dark gets navy-black glass `rgb(2,4,20)`; it still reads navy over the blur and never grey or purple.
- **Q3 · valores.md source.** Its header says that it is extracted from `kit_types.html` CFG_D. These values come from the developer's words plus the Unity option sheets. **Rec:** edit `valores.md` and the asset directly, with one header line «KIT-FIX (19 Dec): values picked on the Unity sheets; kit_types.html not updated». The mockup page update goes to its lead.
- **Q4 · nav bar.** The words ask for «glass e não sólido». It is already n1 glass, and only its alpha changes (#6/#7). **Rec:** no new nav pick. If it still reads solid on the sheet, its body moves to the same alpha as the bar discs.
