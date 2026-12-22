# U-WC2-PLAN · world-container · the whole world skeleton, planned once
Size: L
Stage: plan (plan only; the developer gives the go to build)
Base: 6162235
Paths: proj_guides/domains/world-container/*; TestEvidence/rounds/U-WC2-PLAN/*
Model: Opus, high

Goal: one complete plan of the world container v2 in the 5 dimensions (design · code · Editor · data · settings), so every client (Media World page, placing, wall lost, the placing game, Azu, On tap, 3D) only calls it; written into `_world-container.md` as sections, with rounds in order.
Replaces: nothing yet (plan); MD-276's never-done "WC review"
Out: no code, no Unity, no Lab build; no page built for a single client; no mockups (they are U-WC2-STUDY, next).
Look: `domains/world-container/_world-container.md` §11 (the 22 Dec decisions and the order of rounds)

## Pack
- Decisions in force: `_world-container.md` §11 word for word (22 Dec, the developer); §1–§10 (v1, built in U-WC4); MD-121, 124, 144, 180, 188, 189, 195, 210, 216, 226, 227, 229, 230, 233, 234, 249, 250, 251, 270, 276, 321, 325, 332 in `domains/media/arquivo/decisions.md`; WP-48, 98, 99–102 in `_4.2_TileStories_Lab/design_review/decisions/wall-panel.md`; `_media.md` §14–17.
- Sources: `TestEvidence/rounds/U-MD-C-AUDIT/gaps.md` (M1–M8, Q1–Q7), `_6.15_Foundation_Review/plans/U-MD/U-MD10.md`, `U-MD11.md`, `domains/world-container/_estudos.md`, `wc_close_check.md`; Lab "Safe standing spots" (`_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md` lines 1425-1445, `PROTOTYPE_STRUCTURE.md` 637).
- Owners today: Unity `Wall/Runtime/Rules/World/`, `WallPanelView`, `WorldLayer`, `WorldShowFrameRule`, `EdgeGuideRule`, `LookAwayRule`, `CelebrateEffect`, `SeeThroughRule`, `FullViewRule`; Editor App 1.2.8 In the world, 5.1 › In the world; data `app/world.json`.
- The plan must give: the hierarchy (wall › zones › places › pieces) and what each parent decides per state; the placing helpers and the per-game off switches; the visitor-position guidance (ideal distance per piece); the developer's Editor for corners, 3D anchors and ideal distance (how it stays easy); see-through live vs offline; wall lost; the printer fly; inert wall while a piece is handled; the Full background (options); the one World page for all kinds; the demo pages on the App tab; the owner of snap (Wall vs world container); the mockups U-WC2-STUDY must draw; build rounds in order (engine first), each ≤ 6 acceptance rows.
- Restrictions: write in PT-PT into `_world-container.md` (new sections after §11), evidence notes in `TestEvidence/rounds/U-WC2-PLAN/`; a question you cannot settle = a question with a recommendation in the doc.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | hierarchy, owners, rules, existing reused (each piece: «existe: <dono>» or «nada encontrado: <pesquisas>») | file: TestEvidence/rounds/U-WC2-PLAN/plan.md | ≤ 4 pages | open: missing TestEvidence/rounds/U-WC2-PLAN/plan.md |
| 2 | design | list of mockups for U-WC2-STUDY, each with what to look at | file: TestEvidence/rounds/U-WC2-PLAN/plan.md | 1 section | open: missing TestEvidence/rounds/U-WC2-PLAN/plan.md |
| 3 | editor | the developer's Editor: nodes, rows, how corners / anchors / distance are set | file: TestEvidence/rounds/U-WC2-PLAN/plan.md | 1 section | open: missing TestEvidence/rounds/U-WC2-PLAN/plan.md |
| 4 | data | data shape (world.json, per piece, per wall) | file: TestEvidence/rounds/U-WC2-PLAN/plan.md | 1 section | open: missing TestEvidence/rounds/U-WC2-PLAN/plan.md |
| 5 | settings | visitor keys (placing hints, distance help…) in `settings/_settings.md` terms | file: TestEvidence/rounds/U-WC2-PLAN/plan.md | 1 section | open: missing TestEvidence/rounds/U-WC2-PLAN/plan.md |
| 6 | code | build rounds in order, written into `_world-container.md` | file: proj_guides/domains/world-container/_world-container.md | table | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
