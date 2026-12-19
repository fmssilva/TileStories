# U-CL-KIT-U4A · App tab · level 4, bars and rows
Size: L
Stage: build
Base: a42e9db
Paths: TileStories/Assets/Framework/Services/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/app-tab/valores.md
Model: opus, medium

Goal: the App tab demo screen at level 4 shows the bars and rows built only from level-3 elements over level-1/2 picks, in the 4 looks over the 3 walls: top bar (full width, gradient), search bar, filters panel, sub-row, command rows (two tiers), nav bar (main and card), each beside its mockup.
Replaces: components that paint their own face (KitPaint, local USS colours/alphas/borders in bars and rows); component reads of `--ts-chosen-border`, `--ts-outline`, `--ts-cta-line`, face-round/face-seal/pin exemptions in guard G-E (U3 Q6).
Out: notices, Guide panel, chat, choice cards, mini, transfers, balloon, Azu migration (U4B); client pages (PROPAGATE); Editor renumbering (U5); folder moves and deleting old types (U6).
Look: `domains/app-tab/_app-tab.md` §4, §5, §6 and «Regras de todos os ecrãs»; `domains/navbar/_navbar.md` §1, §2

## Pack
- Decisions in force: AT-261, AT-264, AT-267, AT-272, AT-273, AT-275, AT-276, AT-277, AT-255, AT-226, NB-18/55/56, NB-101; lines in the two docs above.
- Architect's night decisions (developer away; noted for his morning check):
  - Nav bar words: floor 4.5:1 (AT-264), not NB-99's 7:1; darken only the group colours that miss it.
  - ✦ on the main bar rises as the mockup (~8 pt), not Unity's ~29 pt.
  - Card bar sections: keep the print's list (Guide · About · Stories · Media · Games · Visit); the list is data, the Animate question stays with the developer.
- Mockups (open all): `domains/app-tab/screens/barra-topo.jpg` (+`-looks`), `comandos.jpg` (+`-looks`), `sub-row.jpg` (+`-looks`); `domains/navbar/screens/` bars; `design_review/kit_types/r3_d4_componentes.jpg`, `r3_ambientes.jpg`, `r3_navbar.jpg`, `r3_comandos.jpg`, `r3_sublinha_chevron.jpg`.
- Measures: nav 56 high / disc 50 / icons 20 / Azu 38 / word 2 px under the icon; command rows 132 total, no divider; top band 90 % → 0 over 132 px, blur fading with it.
- Owners: `Services/Runtime/Ui/Components/` TsTopBar, TsFade, TsSearchBar (or its current name), TsFilterPanel, SubRowView, TsTimeline, TsCommandRows, TsTransport, TsNavBar, NavBarShapeRule, KitPaint · `Theme.default.asset` · Editor node «Components» (free number until U5).
- Carried in: 2 red NavBarShapeRule tests (cradle near the pill ends) — fix in the shape rule; U3 Q3 sun wall Premium dark title 4.46 / eyebrow 4.19 — raise via the level-1 scrim owner, not per page.
- Developer's words, in force for every kit round: «confirma bem o que já temos no unity e decide: merge de ideias, usar as da maqueta ou as que já estão no unity? o que é mais wow? … garantir composição de global tokens, não hard coded local… limpar ronda a ronda um grupo de cada vez» and «no editor mete todos os componentes a ir buscar as superfícies e linhas selecionadas… tudo composto com tokens e elementos globais, não hard local coded».
- Restrictions: a component composes elements and picks only; no colour, alpha, blur, radius-look or line literal in component code or USS; text ≥ 4.5:1 on the 3 walls. Progress line + mockup|Unity sheet per component, ≤ 30 min.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | demo screen at level 4 (bars and rows), 4 looks, normal wall, beside the mockup | img: TestEvidence/rounds/U-CL-KIT-U4A/normal.jpg | same hierarchy, material, light | open |
| 2 | design | the same over the sun wall and the dark wall | img: TestEvidence/rounds/U-CL-KIT-U4A/sun.jpg, TestEvidence/rounds/U-CL-KIT-U4A/dark.jpg | text reads on all | open |
| 3 | design | one sheet per component (top bar, search, filters, sub-row, commands, main bar, card bar), mockup above Unity, 4 looks | img: TestEvidence/rounds/U-CL-KIT-U4A/parts/ | each as its mockup | open |
| 4 | design | per component: what Unity has today, its print, the call (mockup · Unity · merge) and why; names kept, merged or renamed | file: TestEvidence/rounds/U-CL-KIT-U4A/today_vs_mock.md | every component in §4–§6 and navbar §1–§2 has a row | open |
| 5 | design | text and icon contrast on the Unity pixels | file: TestEvidence/rounds/U-CL-KIT-U4A/contrast.md | ≥ 4.5:1, 4 looks × 3 walls | open |
| 6 | code | nav measures and shape, cradle at any position | test: NavBarShapeRuleTests | all pass (56/50/2, the 2 reds green) | open |
| 7 | code | command rows 132 high, no divider | test: CommandRowsLayoutTests | all pass | open |
| 8 | code | components only compose elements and picks; G-E without the face-round/face-seal/pin exemptions | test: KitUseGuardTests | red with a planted literal, green without | open |
| 9 | editor | the Components node edits bars and rows, and changing a level-1/2 pick changes every bar | test: ComponentsEditorNodeTests | one real click per row | open |
| 10 | data | component values equal `valores.md` in the 4 looks | test: ThemeValuesMatchTests | 0 differences | open |
| 11 | code | the demo opens over the 3 walls | test: ComponentsLevelSceneTests | all pass | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
