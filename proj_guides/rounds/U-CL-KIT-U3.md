# U-CL-KIT-U3 · App tab · level 3, elements
Size: L
Stage: build
Base: 666528c
Paths: TileStories/Assets/Framework/Services/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/app-tab/valores.md
Model: opus, medium

Goal: the demo screen of the App tab shows level 3 (elements over the U1 surfaces and U2 lines) in the 4 looks over the 3 walls: disc states (disabled, light, normal, coloured, CTA, chosen, CTA + chosen; label; sizes), text button, chip, field, switch, slider, segmented, Azu, status dot, period key, badge, progress. Each element only picks a level-1 surface and level-2 lines; none holds a look value.
Replaces: element kinds and variants the kit_types study retired (`valores.md` «Nome antigo → nome novo», `kit_types.html` §2): merged or switched off inside the kit; types clients still use stay until U6.
Out: components (U4), client pages, Editor renumbering (U5), folder moves (U6).
Look: `domains/app-tab/_app-tab.md` §3, §8 and «Regras de todos os ecrãs»

## Pack
- Decisions in force: AT-266, AT-269, AT-249, AT-253, AT-217, AT-262, AT-272, AT-277, AT-261; their lines are in `_app-tab.md` §3, §8 and its rules.
- Mockups (open all): `domains/app-tab/screens/elementos.jpg`, `elementos-looks.jpg`, `controlos.jpg`, `controlos-looks.jpg`; level-3 demo: `design_review/kit_types/r3_d3_elementos.jpg`; chevron: `design_review/kit_types/r3_sublinha_chevron.jpg`
- Owners: `Services/Runtime/Ui/Components/` (TsIconButton, TsButton, TsChip, TsField, TsSegmented, TsSwitch, TsSlider, TsAvatarButton, TsStatusDot, TsPeriodKey) · `Theme.default.asset` · Editor «Elements» node (free number until U5, the U2 way)
- Carried from U1: the group colour on the nav disc (Premium dark mockup = group colour, not accent): group colours get their one home in the theme (AT-269) here, with values from `kit_types.html` ROLE; the coloured disc state reads them.
- Developer's words (18 Dec night), in force for every kit round: «confirma bem o que já temos no unity e decide: merge de ideias, usar as da maqueta ou as que já estão no unity? o que é mais wow? … que nomes de tipos devem ser reorganizados… garantir composição de global tokens, não hard coded local… limpar ronda a ronda um grupo de cada vez» and «no editor mete todos os componentes a ir buscar as superfícies e linhas selecionadas para mudarmos linhas e superfícies e mudar tudo; tudo composto com tokens e elementos globais da app tab, não hard local coded».
- Carried from U2: `--ts-outline`, `--ts-cta-line`, `--ts-chosen-border` (components) still read old names: migrate the element ones here.
- Restrictions: elements pick surfaces and lines only; no colour, alpha, blur or line literal in element code; contrast ≥ 4.5:1 for text and icons on the 3 walls.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | demo screen at level 3, 4 looks, normal wall, beside the mockup | img: TestEvidence/rounds/U-CL-KIT-U3/normal.jpg | same hierarchy, material, light | open |
| 2 | design | the same over the sun wall and the dark wall | img: TestEvidence/rounds/U-CL-KIT-U3/sun.jpg, TestEvidence/rounds/U-CL-KIT-U3/dark.jpg | every state reads apart | open |
| 3 | design | disc states sheet: the 7 states + label + sizes, 4 looks | img: TestEvidence/rounds/U-CL-KIT-U3/disc_states.jpg | as `r3_d3_elementos.jpg` | open |
| 4 | design | per element: what Unity has today, its print, and the call (mockup · Unity · merge) with the reason; names kept, merged or renamed | file: TestEvidence/rounds/U-CL-KIT-U3/today_vs_mock.md | every element in §3 and §8 has a row | open |
| 5 | design | text and icon contrast measured on the Unity pixels | file: TestEvidence/rounds/U-CL-KIT-U3/contrast.md | ≥ 4.5:1 on the 3 walls | open |
| 6 | code | state → surface + lines; chevron colour follows its line (accent → accent, CTA → gold) | test: ButtonStateRuleTests | all pass | open |
| 7 | code | elements only compose: no backgroundColor/opacity/border literal outside the level-1/2 owners | test: KitUseGuardTests | red with a planted literal, green without | open |
| 8 | editor | the Elements node edits the states and group colours and the demo screen follows | test: ElementsEditorNodeTests | one real click per row | open |
| 9 | data | group colours and element values equal `valores.md` in the 4 looks | test: ThemeValuesMatchTests | 0 differences | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
