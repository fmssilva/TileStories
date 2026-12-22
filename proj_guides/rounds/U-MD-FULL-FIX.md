# U-MD-FULL-FIX · media · §15 Full screen matches md-23
Size: S
Stage: build
Base: d89382b
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Media/Runtime/Page/*; TileStories/Assets/Framework/AppShell/Tests/PlayMode/MediaItemPageSceneTests.cs; proj_guides/domains/media/unity/md-15-full.jpg; proj_guides/domains/app-tab/kit.md
Model: Opus + medium

Goal: Full screen reads like md-23 in all 4 looks: commands in one glass capsule, the picture's points shown, the top bar with its line under the title, no stray square.
Replaces: nothing
Out: no new tokens; no labels under the buttons (buttons have no label by default, 21 Dec); no Media page USS rule for a look defect (fix at the kit owner); Editor, data, settings untouched.
Look: `domains/media/_media.md` §15; mockup `domains/media/screens/md-23-full-see-through.jpg`; today's print `domains/media/unity/md-15-full.jpg` (row 1 = Full commands shown)

## Pack
- Decisions in force: §15 «comandos numa cápsula, barra de itens em baixo»; one glass per look (a grouping container paints nothing; the capsule IS the one glass); buttons without labels by default; Q1 (21 Dec) top bar line = path from the 3rd level counting from Home; B1: points = `TsPointLayer` (colour per number, chosen ring, gold frame).
- Seen in md-15-full.jpg row 1: (a) the commands are bare discs over the picture, no capsule; (b) points 1 and 2 not shown in Full (they show in See through); (c) top bar thinner, no «Photo · 1662» line; (d) Playful dark: a square outline behind the eye disc.
- Owners: `TsCommandRows` (capsule; `FullViewRule` decides what Full shows), `TsPointLayer` + `MediaItemPage` (points in Full), `TsTopBar` (line), `TsIconButton` Playful dark face (square).
- Restrictions: header line 1 ≤ 12 words, comments only in the header; one Unity refresh per batch; no focus calls; guarded lock release. If (c) is the decided compact top bar of Full, say so with the decision id and leave it.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Full: commands in one glass capsule, points shown, top bar line, no square; mockup beside, 4 looks | img: proj_guides/domains/media/unity/md-15-full.jpg | 3 rows × 4 looks as today | done |
| 2 | code | Full keeps hide-after-2 s and touch-to-show; points tappable in Full | test: MediaItemPageSceneTests | green | open: no results newer than the code in TestEvidence/rounds/U-MD-FULL-FIX |
| 3 | data | kit.md regenerated if a kit part changed | file: proj_guides/domains/app-tab/kit.md |  | done |
| 4 | editor | n/a: no Editor rows | n/a: look fix only |  | done |
| 5 | settings | n/a: no keys | n/a: look fix only |  | done |
