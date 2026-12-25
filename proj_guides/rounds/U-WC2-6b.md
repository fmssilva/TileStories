# U-WC2-6b · world-container · See through (live + flat wall) and the Full view background, through the world container and the item skeleton
Size: M
Stage: build
Base: 999e32412
Paths: TileStories/Assets/Framework/Wall/*; TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/world-container/*; proj_guides/domains/media/_media.md; proj_guides/domains/app-tab/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/kit_lint.baseline; tools/token_lint.baseline; tools/kit_lint.py; tools/tests/*; TestEvidence/rounds/U-WC2-6b/*
Model: Opus, medium

Goal: on an «Encaixar» item (photo, then-and-now, animation) the visitor turns on See through: live, the piece sits in its place, translucent over the camera; on the flat wall, the wall photo cut by the same 3 points shows behind the frame. In the item's Full view, when the picture shrinks, the background is the camera (live, wall marks inert) or the picture itself blurred (flat wall).
Replaces: Media's own See through code (`SeeThroughRule`, `SeeThroughRuler` in Media/Page/Pieces: merged into the container / skeleton owner or deleted; the plan says which) | Full background that each page sets (none must remain)
Out: placing, magnets, depth order (WorldStackRule) and the item skeleton's split/full behaviour stay as they are; no new kit part unless 2+ clients need it; look values only as tokens (choice in U-WC2-7).
Look: `domains/world-container/_world-container.md` §19 R10, §20–§20g; `domains/media/_media.md` (MD-321, See through); state: decided, the skin comes in U-WC2-7

## Pack
- Decisions in force: §19 R10 (the row is the brief); MD-321 (Full background: live transparent + inert marks, flat = the picture blurred); See through only for Encaixar kinds (photo, then-and-now, animation; not video, audio, 3D, 360); live uses the camera with the piece snapped to its place, offline uses the wall photo; the 3-point fit (`match[3]`, U-WC2-6) is the one geometry; wall marks go inert while a piece is handled or full view is on (U-WC2-1 states).
- Mockups: §20 sheets of the world container (See through / Full cells); the item skeleton prints `TestEvidence` of U-KIT-ITEM for Full.
- Owners: world container (`WorldLayer`, `PlaceGroup`, `PictureQuadContent`, `IWorldStage`), item skeleton (`TsItemPage`, `ItemFullRule`), `TsGlassSource`; Editor 1.2.8 (World container) row «Full background» (read only) and «See through»; settings key `wall.photo`.
- Restrictions: client pages make one call and pass data; the page recipe (page-build skill) applies; a guard goes red if a client draws See through or sets the Full background itself.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | See through live and on the flat wall, Full with the picture shrunk (live + flat), 4 looks, beside the §20 mockup cells | img: TestEvidence/rounds/U-WC2-6b/seethrough.jpg | cut matches the wall, translucency from the token, Full background per MD-321 | open |
| 2 | code | one owner draws See through (container content option reading `match[3]`); the item skeleton's Full asks `IWorldStage` for its background; Media keeps no See through / background code | test: SeeThroughSceneTests | green; cut error ≤ the 4th point pair's error | open |
| 3 | code | guard: a client drawing See through or setting the Full background itself goes red (planted line) | test: WorldOwnerGuardTests | green, planted case red | open |
| 4 | code | only Encaixar kinds offer See through (video, audio, 3D, 360 never show the key) | test: SeeThroughRuleTests | green | open |
| 5 | editor | 1.2.8 rows «See through» (▶ demo) and «Full background» (read only), EditorIndex + EDITOR_INDEX.md in step | run: python tools/kit_lint.py | green | open |
| 6 | data | n/a: uses the existing `match[3]` fit; no new key | n/a: no data change | — | open |
| 7 | settings | `wall.photo` (flat wall) picks the flat branch; Reduced motion → See through appears without a fade | test: SeeThroughSceneTests | green | open |
| 8 | navigation | See through and Full are states of the same page (not in the path); ‹ leaves the state first and puts the world back as it was (marks live again) | test: SeeThroughSceneTests | green | open |

## Go
Plan A accepted (TestEvidence/rounds/U-WC2-6b/plan.md). Questions 1-7: the recommendations (A flat branch = piece laid at its spot over the flat wall photo; slider kept, token = first value; then-and-now and animation get See through; Full always takes its background from the world, demo proves it with a fitted picture; no spot → no key; look reference md-23 + snapped piece, skin in U-WC2-7; flat branch follows whether the flat wall is shown, AppLaunchHost untouched → settings round). Merged/deleted Media parts as in the plan table. Print the states in 4 looks and look at them beside md-23 / wc2 s6a/s6b before the reviewer.
