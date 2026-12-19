# U-CL-KIT-U4B · App tab · level 4, messages, Guide and small parts
Size: L
Stage: build
Base: dae7a49
Paths: TileStories/Assets/Framework/Services/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/app-tab/valores.md
Model: opus, medium

Goal: the App tab level-4 components that are not bars are built only from level-3 elements over level-1/2 picks, in the 4 looks over the 3 walls, each beside its mockup: system notice, CTA and lit Guide, Guide panel, Guide chat, choice cards, Guide mini, transfers, On-tap balloon (Playful), small parts (small balloon, edge arrow, Animate icons, open row, demo arc, show frame), TsTimeline lanes. Azu is the 3D explorer everywhere (AT-262).
Replaces: components that paint their own face (KitPaint in TsNotice, ButtonStates/TsBadge `KitPaint.Face`, TsTimeline rings/card colours); `--ts-notice-light`; dead `--ts-cta-line`; dead nav `Blur` halo; component reads of `--ts-chosen-border` (Nav.uss included); G-E letting any `var()` on a non-colour property through.
Out: bars and rows (done in U4A); client pages and Card domain tests (PROPAGATE); Editor renumbering (U5); folder moves and deleting old types (U6).
Look: `domains/app-tab/_app-tab.md` §7, §9–§16 and «Regras de todos os ecrãs»

## Pack
- Decisions in force: AT-245, AT-247, AT-250/251, AT-261, AT-262, AT-264, AT-268, AT-269, AT-272, AT-275, DC-288, DC-313, MD-667; lines in `_app-tab.md`.
- Architect's night decision (developer away): notice with two actions → both buttons the same neutral face; colour only in the state disc and bottom halo (AT-268).
- Mockups (open all): `domains/app-tab/screens/alertas.jpg`, `cta.jpg`, `guia.jpg`, `conversa.jpg`, `escolhas.jpg`, `mini.jpg`, `transferencias.jpg`, `balao.jpg`, `pecas.jpg` (+ each `-looks`); `design_review/kit_types/r3_d4_componentes.jpg`, `r3_ambientes.jpg`. Where a print shows the old tile Azu, use the 3D explorer Azu.
- Owners: `Services/Runtime/Ui/Components/` TsNotice, TsStatusDot, TsAvatarButton, TsHalo, TsComet, TsLight, TsBubble, TsReadAlong, TsChoice, TsDots, TsMini, TsProgress, FullBalloonView, TsPointer, EdgeIndicatorView, TsAnimatedIcon, TsOpenRow, TsDemoArc, TsShowFrame, TsTimeline, KitPaint · `Theme.default.asset` · Editor node «Bars and rows» 1.2.15 or a sibling «Messages and Guide» (free number until U5).
- Carried in: KitV12Gallery `EveryFrame…NothingIsClipped` red — TsButton words overflow in DemoSub1/1b (level-3 owner: fix the element, not the page). U4A reviewer list in `domains/app-tab/_todo.md` if present.
- Developer's words, in force for every kit round: «confirma bem o que já temos no unity e decide: merge de ideias, usar as da maqueta ou as que já estão no unity? o que é mais wow? … garantir composição de global tokens, não hard coded local… limpar ronda a ronda um grupo de cada vez» and «no editor mete todos os componentes a ir buscar as superfícies e linhas selecionadas… tudo composto com tokens e elementos globais, não hard local coded».
- Restrictions: a component composes elements and picks only; no colour, alpha, blur or line literal in component code or USS; text ≥ 4.5:1 on the 3 walls; Reduce motion stops the cloud and comet. Progress line + mockup|Unity sheet per component, ≤ 30 min.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | demo screen at level 4 with notice, Guide panel, chat, mini, 4 looks, normal wall, beside the mockup | img: TestEvidence/rounds/U-CL-KIT-U4B/normal.jpg | same hierarchy, material, light | open |
| 2 | design | the same over the sun wall and the dark wall | img: TestEvidence/rounds/U-CL-KIT-U4B/sun.jpg, TestEvidence/rounds/U-CL-KIT-U4B/dark.jpg | text reads on all | open |
| 3 | design | one sheet per component, mockup above Unity, 4 looks (balloon: 2 Playful looks) | img: TestEvidence/rounds/U-CL-KIT-U4B/parts/notice.jpg, TestEvidence/rounds/U-CL-KIT-U4B/parts/guide.jpg, TestEvidence/rounds/U-CL-KIT-U4B/parts/chat.jpg, TestEvidence/rounds/U-CL-KIT-U4B/parts/choices.jpg, TestEvidence/rounds/U-CL-KIT-U4B/parts/mini.jpg, TestEvidence/rounds/U-CL-KIT-U4B/parts/transfers.jpg, TestEvidence/rounds/U-CL-KIT-U4B/parts/balloon.jpg, TestEvidence/rounds/U-CL-KIT-U4B/parts/small.jpg, TestEvidence/rounds/U-CL-KIT-U4B/parts/timeline.jpg | each as its mockup, Azu 3D | open |
| 4 | design | per component: what Unity has today, its print, the call (mockup · Unity · merge) and why; names kept, merged or renamed | file: TestEvidence/rounds/U-CL-KIT-U4B/today_vs_mock.md | every component in §7, §9–§16 has a row | open |
| 5 | design | text and icon contrast on the Unity pixels | file: TestEvidence/rounds/U-CL-KIT-U4B/contrast.md | ≥ 4.5:1, 4 looks × 3 walls | open |
| 6 | code | components only compose elements and picks; G-E covers level 4 incl. KitPaint.Face and var() on non-colour props | test: KitUseGuardTests | red with a planted literal, green without | open |
| 7 | code | no frame clips its words | test: KitV12GalleryTests | all pass | open |
| 8 | code | Azu is the 3D explorer in every component | test: AzuFaceGuardTests | 0 tile-Azu uses in the kit | open |
| 9 | editor | the node edits these components and a level-1/2 pick change reaches them | test: ComponentsEditorNodeTests | one real click per row | open |
| 10 | data | component values equal `valores.md` in the 4 looks | test: ThemeValuesMatchTests | 0 differences | open |
| 11 | code | the demo opens over the 3 walls; Reduce motion stops cloud and comet | test: ComponentsLevelSceneTests | all pass | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
