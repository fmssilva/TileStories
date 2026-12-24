# U-WC2-8c · world-container · permanent aids Follow / Stay
Size: M
Stage: plan
Base: 96d1a5f
Paths: TileStories/Assets/Framework/Wall/Runtime/Rules/World/*; TileStories/Assets/Framework/Wall/Runtime/Panel/World/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/StreamingAssets/*; proj_guides/domains/world-container/*; proj_guides/domains/app-tab/valores.md; TestEvidence/rounds/U-WC2-8c/*
Model: Opus, medium

Goal: after a piece snaps, the visitor can turn the phone away and back. In Follow (visits, the default), the active piece leaves its place when less than 50 % of it is in the free camera area, waits 100 % visible at the nearest edge with the phone chevron and glow pointing the true way, and flies back (soft party) when 60 % of its place is in view again. In Stay (Games, Compose), it snaps and stays with the wall. The developer picks the mode in the Editor.
Replaces: today's «snap once, then the aids end»: the snap-and-keep logic merges into `SnapAidRule.Keep`.
Out: gestures and the transform rule of 8g/8h/8QA (no change in feel); the 8b edge indicator look (U-KIT-HELPERS / U-WC2-7 own it); lost-wall flow (8d).
Look: `domains/world-container/_world-container.md` §19 R4, §20c item 1, §20d (camera-area edge); state: plan ready, look = today's kit parts.

## Pack
- Decisions in force: §19 R4 (whole text) · §19 header rule (6 dimensions per round, skeleton only, demo before client) · §20c 1 (permanent vs snap-only, developer choice per domain) · §20d (chevrons on the camera-area edge, not the screen edge) · 8a Party Full/Soft/None (a return = Soft) · 8g: a piece the visitor moved stays where he put it · 8b `EdgeGuideRule.Bearing` + `EdgeIndicatorView` Angle.
- Mockups: `design_review/wc2c.html` (permanent aids) and `wc2d_world.html` (camera-area edge); print paths in §20c/§20d.
- Owners: `SnapAidRule` (pure) · `WorldPiece` (detach/re-attach) · `PlacingAids` (`Hold`) · `WorldStatesDemo` · Editor 1.2.8 › Placing hints (`WorldRows.cs`) · data `app/world.json › placing {hold, keep_share, back_share}`.
- Restrictions: no new kit part; new token only `--ts-cmp-placing-rest-share` if a look value is needed; clients make no call change (Visit = Follow by default; Games/Compose presets get Stay); flat wall: pan away follows the same way (1 print or n/a with reason).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Follow state: the piece detached at the edge, with chevron and glow, and back in place; Stay leaves with the wall; 4 looks + flat wall | img: TestEvidence/rounds/U-WC2-8c/follow.jpg | readable, true direction, piece 100 % inside the free area | open: missing TestEvidence/rounds/U-WC2-8c/follow.jpg |
| 2 | code | 50/60 hysteresis on both sides of each threshold; Stay never follows; a moved piece never follows; Lowered freezes; only the active piece follows | test: SnapAidRuleTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-8c |
| 3 | code | real phone turn in PlayMode (Mock rotates): detach after 0.3 s, return with Soft party | test: PlacingHoldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-8c |
| 4 | editor | 1.2.8 › Placing hints: «After it snaps» Follows the visitor · Stays on the wall, Lets go under, Comes back at; ▶ opens Follow / Stay demo | test: PlacingHintsEditorTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-8c |
| 5 | data | `placing {hold "follow", keep_share 0.5, back_share 0.6}` read with defaults; old files load | test: SnapAidRuleTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-8c |
| 6 | settings | `wall.hints` off hides the chevron/glow but the piece still holds; `motion.reduce`: return without flight | test: PlacingHoldSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-WC2-8c |
| 7 | navigation | n/a: a state of the same page, no path entry | n/a: state of the same page | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`.
