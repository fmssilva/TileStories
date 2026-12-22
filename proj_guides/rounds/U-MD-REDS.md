# U-MD-REDS · media · 3 PlayMode reds after U-KIT-PAGE-B / U-SET1
Size: S
Stage: build
Base: 45a3202
Paths: TileStories/Assets/Framework/Media/**; TileStories/Assets/Framework/Services/Runtime/Ui/Screens/PathPage.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/*; TileStories/Assets/Framework/AppShell/Tests/PlayMode/MediaGallerySceneTests.cs; TileStories/Assets/Framework/Card/Runtime/Media/**; TileStories/Assets/Framework/Card/Tests/PlayMode/CardAudioGalleryTests.cs; TestEvidence/rounds/U-MD-REDS/*
Model: Opus, medium

Goal: the 3 reds found by U-SET1 are green for the right reason (cause found and fixed in the owner, never the test bent), so the Media fixtures are a clean base for U-NAV-CRUMB and U-WC2.
Replaces: nothing
Out: no look change; PathPage behaviour «as you left it» stays (U-KIT-PAGE-B tests stay green).
Look: n/a (behaviour only)

## Pack
- U-SET1 report (22 Dec): all 3 failed the same in 3 runs; evidence `TestEvidence/rounds/U-SET1/playmode_media.xml`, probe `playmode_gyro_key_off_probe.xml` (the gyro setting key is NOT the cause).
  1. `MediaItemPreviewSceneTests.TurnWithThePhone_ASimulatedSensorTurnsTheView_StepInIsFull`: «sensor follower let go», `DeviceAttitude.Users` 1 instead of 0 after `Media.Close()`. Suspect: U-KIT-PAGE-B keeps the page (Full / restore) so the 360 piece never gets `Leave`. U-SET1 added in `PanoramaPiece`: sensor only while on screen, never restarts after `Leave`.
  2. `MediaGallerySceneTests.TheDock_ScalesWithItsHeight_ByARealHandleDrag_AndSideways`: dock 157/189 instead of 440. Suspect: PathPage restore of the dock height / panel stop.
  3. `CardAudioGalleryTests.TheMiniPlayer_…`: title contrast 1.12 < 4.5. No earlier result; find whether a token/theme change or the test's look reading is wrong.
- Find the cause first (bisect with `git stash`-free means: read diffs of 583bdf7, de78b57, 45a3202 on the touched files); the fix lives in the owner (PathPage, the page skeleton, the piece, a token), per CLAUDE.md rule 8.
- Restrictions: Unity one owner; run only the named fixtures plus the U-KIT-PAGE fixtures (AppPathSceneTests, MediaItemPageSceneTests) to prove nothing else broke.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | leaving the item page (Close) releases the phone sensor; cause written in report | test: MediaItemPreviewSceneTests | green | open |
| 2 | code | the gallery dock scales by a real handle drag | test: MediaGallerySceneTests | green | open |
| 3 | design | Mini player title meets contrast 4.5 in the 4 looks (fix at the token/kit owner if the look is wrong) | test: CardAudioGalleryTests | green | open |
| 4 | code | U-KIT-PAGE behaviour unchanged | test: AppPathSceneTests | green | open |
| 5 | editor | — | n/a: no Editor change | | open |
| 6 | data | — | n/a: no data change | | open |
| 7 | settings | — | n/a: settings keys untouched (U-SET1 proved) | | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
