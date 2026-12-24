# U-WORLD-LAYERS-0 · world-container · fast guards for world draw order (no Unity)
Size: S
Stage: build
Base: d751226
Paths: tools/kit_lint.py; tools/kit_lint.baseline; tools/doc_check.py; tools/*.py; proj_guides/domains/app-tab/_app-tab.md; proj_guides/domains/world-container/_world-container.md; TestEvidence/rounds/U-WORLD-LAYERS-0/*
Model: Opus, medium

Goal: agents can no longer add a world draw order, a wall offset or a saved order outside the one owner without a fast check going red, before Unity runs.
Replaces: nothing (guards only; the Unity-side guards stay).
Out: any C# change (the door `WorldLayers.Seat`, `ScreenStack`, the census → U-WORLD-LAYERS-1); client migrations.
Look: n/a (no look change).

## Pack
- Study: `TestEvidence/rounds/U-WORLD-LAYERS-STUDY/study.md` §4 (guards) and §1 (inventory with file:line); `_world-container.md` §20h; `_app-tab.md` rule 4b (world layers table).
- Build, as the study recommends: kit_lint §18 (sortingOrder/renderQueue/sortingLayer writes outside `WorldStackRule` across all of Assets/Framework and Assets/Apps), §19 (wall-normal offsets / lifts outside `WorldDepth`, incl. `fr.Normal *` style), §20 (non-zero orders saved in .prefab/.unity under world roots); each with a baseline that only shrinks, every baseline line naming the round that removes it (from the study's migration table). A doc_check that the 4b table rows equal the bands declared in `WorldStackRule`.
- Fix the 4b table's piece-controls row (✕, scale, move, reset are on the world's screen layer; only the move-arrows mesh uses the 7200 band).
- Run the new checks on the whole repo; they must be green with the baseline; prove each one goes red on a planted sample (then remove the sample).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | §18/§19/§20 green with baseline; each red on a planted sample | run: python tools/kit_lint.py | 0 problems | open |
| 2 | code | 4b table equals the code's bands | run: python tools/doc_check.py | ok | open |
| 3 | design | n/a: no look change | n/a: guards only | n/a | open |
| 4 | editor | n/a: no row | n/a: guards only | n/a | open |
| 5 | data | n/a: no data | n/a: guards only | n/a | open |
| 6 | settings | n/a: no visitor key | n/a: guards only | n/a | open |
