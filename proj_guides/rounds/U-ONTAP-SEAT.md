# U-ONTAP-SEAT · wall (On tap) · a tap is never lost while the On tap panel changes seat
Size: S
Stage: build
Base: 62263afb0
Paths: TileStories/Assets/Framework/Wall/Runtime/Panel/World/WallPanelView.cs; TileStories/Assets/Framework/Wall/Runtime/Panel/World/AzuWorldView.cs; TileStories/Assets/Framework/Wall/Runtime/OnTap/*; TileStories/Assets/Framework/Wall/Runtime/Panel/World/WorldPanel.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/AppShell/Tests/PlayMode/CardFlowSceneTests.cs; TileStories/Assets/Framework/TestKit/*; TestEvidence/rounds/U-ONTAP-SEAT/*; TestEvidence/rounds/U-HEALTH/exceptions.md; proj_guides/BOARD.md
Model: Opus, medium

Goal: The first tap on an On tap panel's key (for example About) always lands, in every look. In Playful light the panel currently moves from world space to screen space just as the first touch lands. The key's bound changes from world units (0.93 wide) to screen pixels (56 px), the touch raycast finds nothing, and the tap is lost. The fix: the panel never changes seat under a live pointer, or picking keeps working through the change. The fix goes in the seat's owner, not in a page.
Replaces: nothing (bug fix)
Out: where the panel sits in each look and state (world or screen) once it is at rest; the On tap look.
Look: no look change.

## Pack
- Evidence: `TestEvidence/rounds/U-HEALTH/exceptions.md` row 6 and `rerun_pm4-9.xml`. CardFlowSceneTests.TheFiveStates_ByRealTaps_InTheFourLooks, Playful light: «On tap > About → Half» stays Closed in about 6 of 8 runs.
- Owners: OnTapHost (`Wall/Runtime/OnTap/World/OnTapHost.cs`), WorldPanel (`Wall/Runtime/Panel/World/WorldPanel.cs`), TsPlaceFloat (the balloon form). First find who triggers the world → screen change on the first touch, and why only in Playful light.
- Restrictions:
  - Fix the cause. Don't fix it with a test wait.
  - The same rule protects every panel that can change seat, so the fix sits in WorldPanel or the seat rule, not in On tap alone, if the seat change lives there.
  - Each file you touch is cleaned whole, or gets a `Baseline: kept` line naming its round.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | TheFiveStates passes in all 4 looks, 5 runs in a row (Playful light included) | test: CardFlowSceneTests | green ×5 | open |
| 2 | code | A unit or scene test: a pointer goes down on a panel key while a seat change is pending; the tap lands and the seat changes after the release (or picking survives the change) | test: WorldPanelSeatTests | green | open |
| 3 | design | The On tap panel at rest in the 4 looks, before \| after: the same | img: TestEvidence/rounds/U-ONTAP-SEAT/ontap.jpg | same | open |
| 4 | editor | n/a: no Editor change | n/a: bug fix inside the seat owner | | open |
| 5 | data | n/a: no data change | n/a: bug fix | | open |
| 6 | settings | n/a: no visitor choice | n/a: bug fix | | open |
| 7 | navigation | n/a: the path is unchanged | n/a: bug fix | | open |

When it's green, remove row 6 from `TestEvidence/rounds/U-HEALTH/exceptions.md`.
