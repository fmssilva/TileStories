# U-CL-KIT-U2 · App tab · level 2, lines and light
Size: L
Stage: build
Base: b550239
Paths: TileStories/Assets/Framework/Services/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/app-tab/valores.md
Model: opus, medium

Goal: the demo screen of the App tab shows level 2 (lines and light over the U1 surfaces) in the 4 looks over the 3 walls: outline lit on top and shaded below, light line fading at the ends, halo only on CTA and notice state, divider; in Playful a fine, soft, irregular hand brush on every element.
Replaces: the line, rim, glint, halo and hand-line tokens and kinds named in `valores.md` «Nome antigo → nome novo» for level 2: migrated inside the kit. Types clients still use stay, reading the new tokens, until U6.
Out: elements (U3), components (U4), client pages, Editor renumbering (U5), folder moves (U6).
Look: `domains/app-tab/_app-tab.md` §2 and «Regras de todos os ecrãs»

## Pack
- Decisions in force: AT-272, AT-274, AT-275, AT-262 (brush); their lines are in `_app-tab.md` §2 and its rules. Values: `domains/app-tab/valores.md` (level 2 rows), never retyped by hand.
- Mockups (open all): `domains/app-tab/screens/linhas.jpg`, `linhas-looks.jpg`, `pincel.jpg`; outline B: `design_review/kit_types/r3_contornos_ABC.jpg`; walls: `design_review/kit_types/r3_ambientes.jpg`
- Owners: `Services/Runtime/Ui/Components/` (TsRoughFrame, HandShapeRule, HandPenRule, TsGlint, TsHalo) · `Theme.default.asset` · Editor 1.2.3 (new node, the U1 way)
- Developer's words (18 Dec night), in force for every kit round: «confirma bem o que já temos no unity e decide: merge de ideias, usar as da maqueta ou as que já estão no unity? o que é mais wow? … que nomes de tipos devem ser reorganizados… garantir composição de global tokens, não hard coded local… limpar ronda a ronda um grupo de cada vez» and «no editor mete todos os componentes a ir buscar as superfícies e linhas selecionadas para mudarmos linhas e superfícies e mudar tudo; tudo composto com tokens e elementos globais da app tab, não hard local coded».
- Carried from U1: the gold ring around the chosen time dot and the dark-look CTA glow strength are level 2 (this round).
- Restrictions: one hand-line painter chain only; no look value outside the theme; contrast minimums win over any tolerance.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | demo screen at level 2, 4 looks, normal wall, beside the mockup | img: TestEvidence/rounds/U-CL-KIT-U2/normal.jpg | same hierarchy, material, light | open: missing TestEvidence/rounds/U-CL-KIT-U2/normal.jpg |
| 2 | design | the same over the sun wall and the dark wall | img: TestEvidence/rounds/U-CL-KIT-U2/sun.jpg, TestEvidence/rounds/U-CL-KIT-U2/dark.jpg | outline reads on every face | open: missing TestEvidence/rounds/U-CL-KIT-U2/sun.jpg |
| 3 | design | Playful brush at 2x beside `pincel.jpg` | img: TestEvidence/rounds/U-CL-KIT-U2/brush_2x.jpg | variable width, wobble, tapered ends, overshoot, one line | open: missing TestEvidence/rounds/U-CL-KIT-U2/brush_2x.jpg |
| 4 | design | per line/light part: what Unity has today, its print, and the call (mockup · Unity · merge) with the reason | file: TestEvidence/rounds/U-CL-KIT-U2/today_vs_mock.md | every level-2 part in `valores.md` has a row | open: missing TestEvidence/rounds/U-CL-KIT-U2/today_vs_mock.md |
| 5 | code | brush rule: width limits, taper, overshoot, stable seed | test: HandPenRuleTests | all pass | open: no results newer than the code in TestEvidence/rounds/U-CL-KIT-U2 |
| 6 | code | light line fades 0/22/78/100 % | test: GlintRuleTests | all pass | open: no results newer than the code in TestEvidence/rounds/U-CL-KIT-U2 |
| 7 | code | no line, rim, glint or halo literal in kit or demo code | test: KitUseGuardTests | red with a planted literal, green without | open: no results newer than the code in TestEvidence/rounds/U-CL-KIT-U2 |
| 8 | editor | the Lines and light node (1.2.13 until U5) edits outline, brush, light line, halo, divider and the demo screen follows | test: LinesEditorNodeTests | one real click per row | open: no results newer than the code in TestEvidence/rounds/U-CL-KIT-U2 |
| 9 | data | theme level-2 values equal `valores.md` in the 4 looks | test: ThemeValuesMatchTests | 0 differences | open: no results newer than the code in TestEvidence/rounds/U-CL-KIT-U2 |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
