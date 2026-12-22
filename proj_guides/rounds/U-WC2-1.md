# U-WC2-1 · world-container · hierarchy + guards (the skeleton every world client calls)
Size: M
Stage: build (plan: TestEvidence/rounds/U-WC2-REPLAN/plan.md §2 and §3 «U-WC2-1»; the developer's go, 22 Dec) — starts when Unity is free (after U-SET1 and U-NAV-CRUMB)
Base: 6eeec50
Paths: TileStories/Assets/Framework/Wall/Runtime/**; TileStories/Assets/Framework/Wall/Tests/**; TileStories/Assets/Framework/Services/Runtime/Ui/**; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/AppShell/Runtime/**; TileStories/Assets/Framework/AppShell/Tests/**; TileStories/Assets/Framework/Editor/**; tools/kit_catalog.py; tools/notes/*.tsv; proj_guides/domains/app-tab/kit.md; proj_guides/rounds/U-WC2-1.md; TestEvidence/rounds/U-WC2-1/*
Model: Opus, medium

Goal: the world hierarchy (wall › zone (data) › place › piece) as one skeleton: `PlaceWorldGroup` + pure `PlaceGroupRule` decide what shows in each place state; `WorldLayer.Hold/Place` makes the wall inert while a piece is handled; `WorldBudgetRule` caps pieces at once; `IWorldStage` lets Services-side parts reach it; a guard stops any client from placing world UI itself.
Replaces: D8 (moved), any client-side world-space placing found by the guard (baseline them honestly, each with its owner round).
Out: placing aids (U-WC2-2), wall view and off-wall question (U-WC2-3), flight/printer (U-WC2-4), visitor position (U-WC2-5), Editor «Match 3 points» (U-WC2-6), skin (U-WC2-7). No new look: kit parts and tokens as they are.
Look: `domains/app-tab/_app-tab.md` «Regras de todos os ecrãs» (no new look; demo scene prints only)

## Pack
- Plan: `TestEvidence/rounds/U-WC2-REPLAN/plan.md` (whole; §1 kit map, §2 skeleton map + guards, §3 U-WC2-1, §5 risks).
- Decisions in force: `domains/world-container/_world-container.md` §11–§20b (states table §12; inert wall looks the same, only stops taps; navigation: On tap is not a path line, Back closes it; only the item page is a path line, through `PathPage`).
- Skills: `page-build`, `unity-playmode-fixture`, `unity-test-run`, `visual-check`.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | place state table: 7 states → what each level shows | test: PlaceGroupRuleTests | all green | open |
| 2 | code | inert wall: a real tap on a marker does nothing while a piece is held | test: WorldLayerHoldSceneTests | all green | open |
| 3 | code | budget: the oldest piece returns when over the cap; WallPanelSceneTests + OnTapSceneTests still green | test: WallPanelSceneTests | all green | open |
| 4 | code | guard red on a planted WorldSpace panel outside the world owners; kit.md has the generated «World container» section | test: WorldOwnerGuardTests | all green | open |
| 5 | design | demo stage print, one scene per state (Premium light) | img: TestEvidence/rounds/U-WC2-1/states.jpg | 1 sheet | open |
| 6 | editor | 1.2.8 › Place states and At once (read-only) with ▶ opening the demo scene | test: WorldContainerEditorTests | all green | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
