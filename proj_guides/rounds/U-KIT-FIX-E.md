# U-KIT-FIX-E · Services kit · Playful chosen disc icon, edge points
Size: S
Stage: build
Base: a962661
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Tests/PlayMode/MediaItemPageSceneTests.cs; proj_guides/domains/media/unity/md-15-full.jpg; proj_guides/domains/app-tab/kit.md
Model: Opus + medium

Goal: in Playful the chosen (strong) disc shows its icon clearly; a point held at the screen edge in Full is whole, never cut.
Replaces: nothing
Out: no new tokens unless the kit has no owner for the value; no Media page rules; Editor, data, settings untouched.
Look: `domains/media/_media.md` §15; print `domains/media/unity/md-15-full.jpg` row 1 (last disc «Full» in both Playful looks; point 2 at the right edge)

## Pack
- Decisions in force: AT-275 Playful = glass + relief like Premium; AT-264 / U-KIT-CLEAN marks ≥ 3:1 on their face; B1 points = `TsPointLayer`; U-MD-FULL-FIX: a point outside the crop waits at the nearest edge (`PointMarkerPlaceRule.InView`).
- Owners: `TsIconButton` strong/chosen face in Playful (icon colour vs face), `PointMarkerPlaceRule.InView` (margin so the whole marker stays inside).
- Restrictions: header line 1 ≤ 12 words, comments only in the header; one Unity refresh per batch; no focus calls; guarded lock release.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Playful chosen disc icon clearly visible; edge points whole; 4 looks, md-23 beside | img: TestEvidence/rounds/U-KIT-FIX-E/full.jpg | rows as md-15-full.jpg | open: missing TestEvidence/rounds/U-KIT-FIX-E/full.jpg |
| 2 | code | chosen disc icon ≥ 3:1 on its face in every look; edge marker inside the view with the kit margin | test: ComponentKitViewTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-FIX-E |
| 3 | data | kit.md regenerated | file: proj_guides/domains/app-tab/kit.md |  | done |
| 4 | editor | n/a: no Editor rows | n/a: kit look only |  | done |
| 5 | settings | n/a: no keys | n/a: kit look only |  | done |
