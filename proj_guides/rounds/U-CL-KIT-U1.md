# U-CL-KIT-U1 · App tab · level 1, surfaces
Size: L
Stage: build
Base: cedcadf
Paths: TileStories/Assets/Framework/Services/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*
Model: opus, medium

Goal: the demo screen of the App tab shows level 1 (surfaces only) in the 4 looks over the 3 walls, from one `TsSurface` with depth, tone and step, as the mockup.
Replaces: the surface kinds and glass tokens of `valores.md` «Nome antigo → nome novo», for every user inside the kit: migrated here. A type that clients still use stays, reading the new tokens, until U6.
Out: lines and light (U2), elements, components, client pages, Editor numbers, folder moves.
Look: `domains/app-tab/_app-tab.md` §1 and «Regras de todos os ecrãs»

## Pack
- Decisions in force: AT-263, AT-264, AT-265, AT-272, AT-275 (glass and relief only); their lines are in `_app-tab.md` §1 and its rules. Values: `domains/app-tab/valores.md`, never retyped by hand.
- Mockups (open all): `domains/app-tab/screens/superficies.jpg`, `superficies-looks.jpg`; the 3 walls: `design_review/kit_types/r3_ambientes.jpg`
- Owners: `Services/Runtime/Ui/Components/Surfaces/` · `Theme.default.asset` · Editor 1.2.2 (new node)
- Developer's words (18 Dec night), in force for every kit round: «confirma bem o que já temos no unity e decide: merge de ideias, usar as da maqueta ou as que já estão no unity? o que é mais wow? glass morphism… que nomes de tipos devem ser reorganizados… garantir composição de global tokens, não hard coded local… limpar ronda a ronda um grupo de cada vez» and «no editor mete todos os componentes a ir buscar as superfícies e linhas selecionadas para mudarmos linhas e superfícies e mudar tudo; tudo composto com tokens e elementos globais da app tab, não hard local coded».
- Restrictions: no look value outside the theme; the old look of client pages may change only through the tokens. Contrast minimums win over the «within −10 %» tolerance. Removing types that clients still use waits for U6 (after PROPAGATE).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | demo screen at level 1, 4 looks, normal wall, beside the mockup | img: TestEvidence/rounds/U-CL-KIT-U1/normal.jpg | same hierarchy, material, light | open: missing TestEvidence/rounds/U-CL-KIT-U1/normal.jpg |
| 2 | design | the same over the sun wall and the dark wall | img: TestEvidence/rounds/U-CL-KIT-U1/sun.jpg, TestEvidence/rounds/U-CL-KIT-U1/dark.jpg | steps still read apart | open: missing TestEvidence/rounds/U-CL-KIT-U1/sun.jpg |
| 3 | design | contrast between steps measured on the Unity pixels | file: TestEvidence/rounds/U-CL-KIT-U1/contrast.md | n1:wall, n2:n1, sunk:parent, n3:sunk at 1.25 or more; top edge at 1.6 or more | open: missing TestEvidence/rounds/U-CL-KIT-U1/contrast.md |
| 4 | code | depth x tone x step gives the right token names | test: SurfaceRuleTests | all pass | open: no results newer than the code in TestEvidence/rounds/U-CL-KIT-U1 |
| 5 | code | a retired name in the kit turns the guard red | test: ThemeTokenGuard | red with a planted use, green without | open: no results newer than the code in TestEvidence/rounds/U-CL-KIT-U1 |
| 6 | code | cost of the blur: passes per frame and frame time with the demo screen open, before and after | file: TestEvidence/rounds/U-CL-KIT-U1/blur_cost.md | numbers, plus what a phone with a 60 fps camera can afford | open: missing TestEvidence/rounds/U-CL-KIT-U1/blur_cost.md |
| 7 | editor | node 1.2.2 edits depth, tone and steps and the demo screen follows | test: SurfaceEditorNodeTests | one real click per row | open: no results newer than the code in TestEvidence/rounds/U-CL-KIT-U1 |
| 8 | data | theme values equal `valores.md` in the 4 looks | test: ThemeValuesMatchTests | 0 differences | open: no results newer than the code in TestEvidence/rounds/U-CL-KIT-U1 |
| 9 | design | per surface part: what Unity has today, its print, and the call (mockup · Unity · merge) with the reason | file: TestEvidence/rounds/U-CL-KIT-U1/today_vs_mock.md | every part in `valores.md` §1 has a row | open: missing TestEvidence/rounds/U-CL-KIT-U1/today_vs_mock.md |
| 10 | code | every kit part that paints a face reads it from the surface tokens; no face colour, alpha or blur literal left in kit or demo code | test: KitUseGuard | red with a planted literal, green without | open: no results newer than the code in TestEvidence/rounds/U-CL-KIT-U1 |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
