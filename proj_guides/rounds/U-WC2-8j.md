# U-WC2-8j · world-container · position notices beside the visitor figure
Size: S
Stage: build
Base: 535ee33ae
Paths: TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/AppShell/Runtime/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/*; proj_guides/domains/world-container/_world-container.md; proj_guides/domains/app-tab/kit.md; TestEvidence/rounds/U-WC2-8j/*
Model: Opus, medium

Goal: «Move this way», «Come closer» and «A step back from the wall» show beside the visitor figure (bottom centre of the free area), no longer in the system notice row at the top. With hints off, «A step back from the wall» (safety) still shows in the same spot, without the figure.
Replaces: the position pills in the top system notice row: moved.
Out: the pill words, timing (4 s, 1×/30 s, Too close rule), StandingRule numbers, figure look, the system notice dock for every other notice.
Look: `domains/world-container/_world-container.md` «Avisos da posição junto ao boneco (25 Dez, dele)»; reference prints `TestEvidence/rounds/U-WC2-8i/visitor_*.png`.

## Pack
- Decisions in force: the 25 Dez line above; the pill waits for Azu to finish; Too close may show while Azu speaks; one sentence «Move this way» for every direction.
- Owners: `StandingPillView` / `StandingFlow` · the figure through `Helpers.Show` · `SystemNoticeDock` keeps every other system notice.
- Restrictions: the pill is the kit pill already used (no new part); sits beside the figure, never over the figure's chevrons, the Guide button, the dock or a kit button; follows the free area (`Area`); landscape and tablet too.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | pill beside the figure in left/right/far/near/diagonal + Too close with hints off, 4 looks, phone + tablet landscape | img: TestEvidence/rounds/U-WC2-8j/pills.jpg | looked at | open |
| 2 | code | pills never enter the system notice row; screen box beside the figure, clear of chevrons, Guide, dock, buttons; Too close with hints off in the same spot | test: StandingFigureSceneTests | green | open |
| 3 | editor | n/a: no new row (1.2.8 Visitor position unchanged) | n/a: no Editor change | — | open |
| 4 | data | n/a: no data key | n/a: no data change | — | open |
| 5 | settings | wall.hints off → only Too close shows | test: StandingFigureSceneTests | green | open |
| 6 | navigation | n/a: a state of the world page | n/a: no path entry | — | open |
