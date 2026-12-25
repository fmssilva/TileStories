# U-WC2-8i · world-container · the visitor figure in the demo and on the scene (states + acceptance)
Size: S
Stage: build
Base: 0dd4f3692
Paths: TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/*; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/world-container/_world-container.md; TestEvidence/rounds/U-WC2-8i/*
Model: Opus, medium

Goal: the developer opens the demo «Visitor position» (1.2.8 ▶) and steps through its states: the place to the left, right, far, near, diagonal, and the arrival; each shows the 3D figure (H4-D, built in U-KIT-HELPERS-2) with its green floor chevrons, over a real wall. The scene proves the right arrow in all 8 directions and the arrival once.
Replaces: the demo states that still show the old 2D person chevron: deleted.
Out: TsHelperFigure / Helpers look (closed in HELPERS-2) — no look change; StandingRule numbers; the phone chevron stays on the piece; «Move this way» pill and «Too close» stay.
Look: `domains/world-container/_world-container.md` §19 R6 (8i), §20e (figure D); prints of HELPERS-2 `TestEvidence/rounds/U-KIT-HELPERS-2/h4_*.png` are the reference (reuse, do not restyle).

## Pack
- Decisions in force: §19 R6 lines «R6 · U-WC2-8i» + «U-KIT-HELPERS-2 (25 Dez)»; figure at the bottom centre of the free area, not tied to a piece; arrival gold + ✓ once then all fades; never covers the phone chevron; flat wall n/a.
- Mockups: `TestEvidence/rounds/U-KIT-HELPERS/captures2/h4_light.png`, `h4_dark.png`.
- Owners: `Helpers.Show` (only owner of the figure) · `StandingFlow` · Editor 1.2.8 › Visitor position · data n/a.
- Restrictions: the figure only through `Helpers.Show`; no new kit part; HELPERS-2 follow-up to prove here: the «Toward» edge light must read when it falls over a large medallion — show one demo state with the chosen place off screen over the wall (not LivingRoom) and say whether it reads.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | demo states over the wall: left, right, far, near, diagonal, arrival, Toward off-screen, 4 looks; figure never covers the phone chevron or a kit button | img: TestEvidence/rounds/U-WC2-8i/visitor.jpg | 7 states × 4 looks, looked at | open |
| 2 | code | the right figure arrow in all 8 directions; arrival gold + ✓ once; no 2D person chevron left | test: StandingFigureSceneTests | green | open |
| 3 | editor | 1.2.8 › Visitor position: «Shows as: Figure» read-only + ▶ opens the demo | test: ComponentsEditorNodeTests | green | open |
| 4 | data | n/a: no new key (figure_size from HELPERS-2) | n/a: none | — | open |
| 5 | settings | wall.hints off hides the figure; motion levels from the one motion door | test: StandingFigureSceneTests | green | open |
| 6 | navigation | n/a: a state of the world page, no path entry | n/a: none | — | open |
