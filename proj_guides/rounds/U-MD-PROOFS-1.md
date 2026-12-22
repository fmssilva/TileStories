# U-MD-PROOFS-1 · media · §15 prints and the media Mini close test
Size: S
Stage: build
Base: 6831119
Paths: TileStories/Assets/Framework/AppShell/Tests/PlayMode/MediaItemPageSceneTests.cs; TileStories/Assets/Framework/AppShell/Tests/PlayMode/*Mini*Tests.cs; TestEvidence/rounds/U-MD-PROOFS-1/*; proj_guides/domains/media/unity/* (new file md-15-full.jpg only; unity/md-23.jpg is §23 Coming soon, keep it)
Model: Sonnet + medium

Goal: §15 Full screen and See through have Unity prints in 4 looks beside md-23; the media Mini's ✕ (stop) has a PlayMode test.
Replaces: nothing
Out: no runtime code change. If a print shows a look defect, report it with its kit owner; do not fix it here.
Look: `domains/media/_media.md` §15 (mockup `screens/md-23-full-see-through.jpg`), §22

## Pack
- Decisions in force: MD-233 «See through» becomes a ruler in the same place and starts at 50 %; MD-286 (prints in 4 looks); commands hide after 2 s, a touch brings them back (§15).
- Gaps closed: U-MD-C-AUDIT M8, U-MD-E-AUDIT G-E5 (the ✕ test only; §20/21/24 prints wait for their features).
- Owners: tests `Full_ShowsItsCommands_HidesThem_AndATouchBringsThemBack`, `SeeThrough_OpensItsRulerAtHalf_AndTheCheckClosesIt` (MediaItemPageSceneTests); the media Mini (`miniPlayer`, §22).
- Restrictions: skills visual-check and unity-playmode-fixture; one Unity refresh per batch; no focus calls; guarded lock release. Say in the report whether See through shows the camera or only the picture's alpha (C-audit Q6), with the print as proof.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Full (commands shown, then hidden) and See through at 50 % in PL, PD, YL, YD, md-23 mockup (screens/md-23-full-see-through.jpg) beside | img: proj_guides/domains/media/unity/md-15-full.jpg | 390 phone | open: missing proj_guides/domains/media/unity/md-15-full.jpg |
| 2 | code | the media Mini's ✕ stops the sound and removes the Mini | test: MediaItemPageSceneTests | green, with the two §15 tests | open: no results newer than the code in TestEvidence/rounds/U-MD-PROOFS-1 |
| 3 | editor | n/a: no Editor change | n/a: proofs only |  | done |
| 4 | data | n/a: no data change | n/a: proofs only |  | done |
| 5 | settings | n/a: no keys | n/a: proofs only |  | done |
