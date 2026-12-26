# U-CL-GUIDE-WORLD · guide · the Azu in the world: the Azu and the chosen-place frame are world content of the place group (the group gives the spot, depth, give-way and fade), one call, no own projection in the Guide
Size: M
Stage: build
Base: a616828e3
Paths: TileStories/Assets/Framework/Wall/*; TileStories/Assets/Framework/Guide/*; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/world-container/*; proj_guides/domains/app-tab/*; proj_guides/domains/ontap/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/kit_lint.baseline; tools/token_lint.baseline; tools/kit_lint.py; tools/tests/*; TestEvidence/rounds/U-CL-GUIDE-WORLD/*; proj_guides/domains/settings/keys.md; proj_guides/domains/guide/*
Model: Opus, medium

Goal: the Azu is a child of its place (the group gives its spot; R1: a side row of the band, never covered and never covering a panel button or pill); the chosen-place frame comes from `group.Spot`; `AzuWorldView` (`Project` ×3) and `ChosenPlaceGuide` (`Project` ×1) lose their own projection and their baseline/allowance lines; the Azu's trail fade is one token read by `MascotPresence.TrailFadeS` (the flaky «trail left on screen after he arrives» is fixed at its cause); the Azu's speech waits/holds with the system notices as today.
Replaces: own projection in `AzuWorldView` / `ChosenPlaceGuide` (§14 lines → 0); raw trail fade number.
Out: the card on the wall (U-CL-CARD-WORLD); the Guide's page/voice content; Azu look values (skin rounds).
Look: `domains/world-container/_world-container.md` §19b Guide/Azu row, §20–§20i (newest wins), the U-CL-WALL-WORLD close (Azu steps out when crowded, `WorldLayer.AzuSpot`); `domains/ontap/_ontap.md`; the Guide mockups named there.

## Pack
- Decisions in force: §19b Guide row (Azu a child of the place; chosen frame from `group.Spot`; a Guide link to a picture opens the item page, screen or wall by `media.place`); R1 side row, never covered; Azu gives way when crowded (U-CL-WALL-WORLD); one depth order (`WorldStackRule`).
- Owners: `WorldLayer`/`PlaceGroup`, `WorldStackRule`, `Helpers.Show`, `MascotPresence`; Guide a thin client; Editor 1.2.8.
- Restrictions: container first; WorldOwnerGuardTests and kit_lint §14/§22 green and the Guide/Azu lines go to 0; missing pieces go into the container and its demo first.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Azu at home, walking to a place, at the chosen place with its frame, crowded (steps out), 4 looks; beside the Guide mockups | img: TestEvidence/rounds/U-CL-GUIDE-WORLD/azu_world.jpg | matches the mockups; Azu never covers a button or pill | open: missing TestEvidence/rounds/U-CL-GUIDE-WORLD/azu_world.jpg |
| 2 | code | Azu and chosen frame placed by the group; no own `Project` | test: AzuWorldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-CL-GUIDE-WORLD |
| 3 | code | guards: Guide/Azu §14 lines 0; a planted projection line goes red | test: WorldOwnerGuardTests | green, planted red | open: no results newer than the code in TestEvidence/rounds/U-CL-GUIDE-WORLD |
| 4 | code | trail fade from one token; no trail left after arrival (the old flake, 10 reruns) | test: AzuWorldSceneTests | green 10/10 | open: no results newer than the code in TestEvidence/rounds/U-CL-GUIDE-WORLD |
| 5 | editor | 1.2.8 row for the Azu in the world (▶ demo) in step with EditorIndex + EDITOR_INDEX.md | run: python tools/kit_lint.py | green | done |
| 6 | data | n/a unless the plan finds a key | n/a: no new data | — | done |
| 7 | settings | Reduced motion: the Azu jumps, no trail; voice volume key read where it plays, if in reach | test: AzuWorldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-CL-GUIDE-WORLD |
| 8 | navigation | a Guide link opens the item page (screen/wall by `media.place`); ‹ order unchanged | test: ShowPathSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-CL-GUIDE-WORLD |

## Go
Plan A: the group gives the Azu's spot (`PlaceView.Azu` → `PlaceWorldGroup.AzuAsk`, one holder in `WorldLayer`); one projection pass in `WorldLayer` shared by `Tuck` and `WallShowTargets`; chosen frame from `group.Spot()`, `MarkerBox` goes; trail fade owned by `TsComet.FadeS`, read by `MascotPresence`; flake proved first (10 traced reruns), then fixed at its cause. Q2: keys.md added to Paths — wire the voice volume where the Azu's voice plays if that player is in reach, else name the gap. Q3 as written. Q4: write the §0 decisions table as a new domain doc `proj_guides/domains/guide/_guide.md` (newest per line, sources named). Q5 rename. Reviewer before the final run.
