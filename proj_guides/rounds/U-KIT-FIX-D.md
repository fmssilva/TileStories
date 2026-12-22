# U-KIT-FIX-D · Services kit · dots pill over a picture in Playful
Size: S
Stage: build
Base: 93abbd0
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Tests/PlayMode/MediaGallerySceneTests.cs; proj_guides/domains/app-tab/kit.md
Model: Opus + medium

Goal: the dots pill on a gallery picture reads clean in all 4 looks: every dot visible, no brush stroke over the dots.
Replaces: nothing
Out: no Media page rules; no new tokens unless the kit has no owner for the value; Editor, data, settings untouched.
Look: `domains/media/_media.md` §1; print `TestEvidence/rounds/U-KIT-FIX-C/dots.jpg` (YL: a dark smear over the 3rd-4th dot; YD: the dots barely show on the light picture)

## Pack
- Decisions in force: AT-275 Playful = glass + relief like Premium, fine hand brush on every element; one glass per look; contrast rules of U-KIT-CLEAN (text and marks readable on any picture).
- Owners: TsDots (pill), LineRule / TsRoughFrame brush, GlintRule (44 pt pill floor from FIX-C).
- Restrictions: header line 1 ≤ 12 words, comments only in the header; one Unity refresh per batch; no focus calls; guarded lock release.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | dots pill on a picture: brush stays on the pill edge, never across the dots; dots readable on light and dark pictures | img: TestEvidence/rounds/U-KIT-FIX-D/dots.jpg | 390+320, 4 looks, md-22 beside | open: missing TestEvidence/rounds/U-KIT-FIX-D/dots.jpg |
| 2 | code | a test fails if a dot is covered or below the kit contrast floor on the pill | test: ComponentKitViewTests | green | open: no results newer than the code in TestEvidence/rounds/U-KIT-FIX-D |
| 3 | data | kit.md regenerated | file: proj_guides/domains/app-tab/kit.md |  | done |
| 4 | editor | n/a: no Editor rows | n/a: kit look only |  | done |
| 5 | settings | n/a: no keys | n/a: kit look only |  | done |
