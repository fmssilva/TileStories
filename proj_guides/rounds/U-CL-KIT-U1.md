# U-CL-KIT-U1 · App tab · level 1, surfaces
Size: L
Stage: plan
Base: <commit after the switch to rules v2>
Paths: TileStories/Assets/Framework/Services/*; TileStories/Assets/Framework/PoiEditor/*
Model: opus, medium

Goal: the demo screen of the App tab shows level 1 (surfaces only) in the 4 looks over the 3 walls, from one `TsSurface` with depth, tone and step, as the mockup.
Replaces: the surface kinds and glass tokens of `valores.md` «Nome antigo → nome novo», for every user inside the kit: migrated here. A type that clients still use stays, reading the new tokens, until U6.
Out: lines and light (U2), elements, components, client pages, Editor numbers, folder moves.
Look: `domains/app-tab/_app-tab.md` §1 and «Regras de todos os ecrãs»

## Pack
- Decisions in force: AT-263, AT-264, AT-265, AT-272, AT-275 (glass and relief only); their lines are in `_app-tab.md` §1 and its rules. Values: `domains/app-tab/valores.md`, never retyped by hand.
- Mockups (open all): `domains/app-tab/screens/superficies.jpg`, `superficies-looks.jpg`; the 3 walls: `design_review/kit_types/r3_ambientes.jpg`
- Owners: `Services/Runtime/Ui/Components/Surfaces/` · `Theme.default.asset` · Editor 1.2.2 (new node) · `design.json`
- Restrictions: no look value outside the theme; the old look of client pages may change only through the tokens.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | demo screen at level 1, 4 looks, normal wall, beside the mockup | img: TestEvidence/rounds/U-CL-KIT-U1/normal.jpg | same hierarchy, material, light | open |
| 2 | design | the same over the sun wall and the dark wall | img: TestEvidence/rounds/U-CL-KIT-U1/sun.jpg, TestEvidence/rounds/U-CL-KIT-U1/dark.jpg | steps still read apart | open |
| 3 | design | contrast between steps measured on the Unity pixels | file: TestEvidence/rounds/U-CL-KIT-U1/contrast.md | n1:wall, n2:n1, sunk:parent, n3:sunk at 1.25 or more; top edge at 1.6 or more | open |
| 4 | code | depth x tone x step gives the right token names | test: SurfaceRuleTests | all pass | open |
| 5 | code | a retired name in the kit turns the guard red | test: ThemeTokenGuard | red with a planted use, green without | open |
| 6 | code | cost of the blur: passes per frame and frame time with the demo screen open, before and after | file: TestEvidence/rounds/U-CL-KIT-U1/blur_cost.md | numbers, plus what a phone with a 60 fps camera can afford | open |
| 7 | editor | node 1.2.2 edits depth, tone and steps and the demo screen follows | test: <fixture the plan names> | one real click per row | open |
| 8 | data | theme values equal `valores.md` in the 4 looks | test: <fixture the plan names> | 0 differences | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
