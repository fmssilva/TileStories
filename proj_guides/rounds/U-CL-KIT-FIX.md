# U-CL-KIT-FIX · App tab · developer's final corrections (19 Dec)
Size: M
Stage: build
Base: 6059a3e
Paths: TileStories/Assets/Framework/Services/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/app-tab/valores.md; proj_guides/domains/app-tab/_app-tab.md; TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/Wall/*; TileStories/Assets/Framework/Media/*
Model: opus, medium

Goal: the developer's 7 comments on the morning report, fixed at their kit owners (levels 1, 2 and 4), so every page that uses the kit gets them.
Replaces: the «sun» wall everywhere (demo screen, prints, tests, contrast tables, docs); the solid faces of the top-bar, search and nav-bar buttons; the grey dark base layer.
Out: client pages (Media propagation is next); folder moves and old types (U6).
Look: `domains/app-tab/_app-tab.md` «Regras de todos os ecrãs», §1, §2, §4; the developer's words below win over older prints.

## Pack
- Developer's words (19 Dec, morning report comments), in force:
  1. Playful lines: «desenhadas à mão como se fosse um pincel suave e bem definido MAS mais ondulado. Não estamos só a falar em converter uma linha reta… mais grossa ou mais fina. A ondulação e irregularidade é que dá a sensação de desenhada à mão. A linha pode ser suave e bem desenhada, com sítios mais finos e outros mais grossos, mas tudo bem desenhado e leve… a parte de hand drawn é mais a forma mesmo, para ter botões e painéis mais irregulares.» → the level-2 brush owner bends the SHAPE (wobble along the outline, low frequency, never jagged), not only the width; buttons and panels read as hand-drawn shapes.
  2. «Não temos nenhum estilo sun. Apaga isso tudo de sun.» → the demo walls are normal and interior only; remove the sun wall from the demo screen, print fixtures, sheets, contrast tables, tests and docs (AT-264 becomes «text ≥ 5:1, buttons ≥ 3:1, normal and interior walls»).
  2b. (19 Dec, later) «Mas isto é um estilo à parte que o user tem de selecionar? Não quero isto. Quero só premium playfull light dark. Estas são as opções. O bom contraste de ideal pelo menos 5:1 (entre texto e background, porque botões por exemplo pode ser menos porque eles são mais facilmente identificáveis) é dado em todos os estilos» → then, told it is automatic (camera light, Auto), «Se é automático deixa estar então»: KEEP the Bright light state (Auto/Off, BrightLightReader, SetSun); it is not a look. Looks are only Premium/Playful × light/dark.
  3. Top bar: «altura mínima para caber o botão à esquerda, título e opcional linha em baixo para breadcrumbs, e depois opcional 1–3 botões à direita… estreita, para não dar tanta margem abaixo dos botões.» → compact band height from its content; gradient 0–90 % kept.
  4. «Os botões da barra de topo podem ser glass e não sólido.»
  5. «O mesmo para a barra search e seus botões, e nav bar: glass e não sólido.»
  6. «No dark, a primeira layer a ser o mais preto transparente, para ser mais profundo: um preto glass transparente, não sólido e não cinzento. A layer base mais preto profundo.» → dark n1 (and the bars on it) = deep black glass, not grey.
  7. «A layer base no light pode ser mais transparente.» → light n1 more transparent.
- Floor: text ≥ 5:1 against its own background in all 4 looks on the normal and interior walls; buttons/icons/shapes ≥ 3:1 (glass + blur carry it; raise blur/ink before opacity).
- Owners: level 1 `SurfaceRule`/theme picks; level 2 `HandShapeRule`/`HandPenRule`/`TsRoughFrame`; level 4 `--ts-cmp-topbar`, `--ts-cmp-search`, `--ts-cmp-navbar-body` and the bar disc picks; `TsTopBar` layout; demo `ComponentGalleryLevels`.
- Progress line + sheet per item, ≤ 30 min; first sheet: the Playful brush shapes 2×.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Playful brush: wobbly, smooth, thin-thick shapes on panels, buttons, bars; 2× crop, both Playful looks | img: TestEvidence/rounds/U-CL-KIT-FIX/brush_2x.jpg | reads hand-drawn by shape, not only width | done |
| 2 | design | demo screen level 4, 4 looks, normal and interior walls | img: TestEvidence/rounds/U-CL-KIT-FIX/normal.jpg, TestEvidence/rounds/U-CL-KIT-FIX/interior.jpg | glass bars and buttons; deep black dark base; lighter light base | done |
| 3 | design | top bar compact: left button, title, optional breadcrumb line, 0–3 right buttons, 4 looks | img: TestEvidence/rounds/U-CL-KIT-FIX/top_bar.jpg | no extra margin under the buttons | done |
| 4 | design | contrast on the Unity pixels, 2 walls | file: TestEvidence/rounds/U-CL-KIT-FIX/contrast.md | text ≥ 5:1, buttons ≥ 3:1, 4 looks | done |
| 5 | code | no «sun» wall nor Bright light/sun state left in code, tests or docs of the kit | file: TestEvidence/rounds/U-CL-KIT-FIX/no_sun.txt | git grep for sun / SunWall over the kit paths and app-tab docs is empty | done |
| 6 | code | components only compose picks | test: KitUseGuardTests | green, red with a planted literal | done |
| 7 | data | values equal valores.md | test: ThemeValuesMatchTests | 0 differences | done |
| 8 | code | demo opens over the 2 walls | test: ComponentsLevelSceneTests | all pass | done |
| 9 | code | the hand shape bends the outline, face, glass and light together; the top band holds its content | test: HandShapeTests, VolumeRuleTests | green | done |
| 10 | code | the other levels over the 2 walls, their Editor rows (no sun option) | test: SurfaceLevelSceneTests, LinesLevelSceneTests, SurfaceEditorNodeTests, ElementsEditorNodeTests, GlobalColoursEditorNodeTests | all pass | done |
| 11 | Editor | 1.2.5 rows: top bar discs, search bar, search discs, top bar fade tail (field-search moved); the brush shape rows | test: ComponentsEditorNodeTests, LinesEditorNodeTests, EditorIndexTests | all pass | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
