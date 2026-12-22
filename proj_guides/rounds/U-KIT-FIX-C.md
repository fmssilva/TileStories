# U-KIT-FIX-C · Services kit · gallery filter line leftovers seen in FIX-B prints
Size: S
Stage: build
Base: 50210c3
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Media/Runtime/Page/MediaGallery*; TileStories/Assets/Framework/AppShell/Tests/PlayMode/MediaGallerySceneTests.cs; proj_guides/domains/app-tab/kit.md
Model: Opus + medium

Goal: the gallery filter line reads clean at 390 and 320 in all 4 looks: right control size, no edge box in dark, labels never touch, no stray brush.
Replaces: nothing
Out: no new tokens; no page-level layout rules in Media (a look defect is fixed at its kit owner); Editor, data, settings untouched.
Look: `domains/media/_media.md` §2; prints `TestEvidence/rounds/U-KIT-FIX-B/filters.jpg`, `scroll_page.jpg`

## Pack
- Decisions in force: MD-627 «o escolhido do Segmented compacto segue as prints … sem traço à mão no Playful (MD-186/336)»; MD-480 «Grid ‖ Timeline com texto (nunca menu, nunca só ícones, Playful incluído)»; AT-275 Playful brush on every element except the compact segmented (Q4, 21 Dez).
- Mockups: md-22 (left column of `TestEvidence/rounds/U-KIT-FIX-B/filters.jpg`).
- Owners: TsSegmented (Size compact), SubRowView (edge fade), TsPeriodKey / period row labels, LineRule (brush), TsDots pill.
- Restrictions: header line 1 ≤ 12 words, comments only in the header; one Unity refresh per batch; no focus calls.
- Seen in FIX-B prints: (a) gallery Grid ‖ Timeline uses regular size, so Playful still brushes it; (b) Premium/Playful dark: kinds row right-edge fade draws a visible box (SubRowView takes `--ts-surface`, not the panel glass); (c) 320: «c. 1700» and «1755» touch; (d) Playful: small orange brush marks under the «All · 3» field button when open; (e) Playful dark: dots pill brush curls at its start; (f) 320: the row scrolls but no next kind shows partly (only a faint fade on «Animations»).
- Also report only (outside Paths, change nothing): why `ComponentsEditorNodeTests.TheNode_DrawsItsRows_FromTheIndex` is red (bars rows set vs Editor index) — which commit since U-KIT-CLEAN changed it.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | gallery Segmented compact with words (MD-627/480); no brush on it in Playful; (d)(e) gone | img: TestEvidence/rounds/U-KIT-FIX-C/filters.jpg | 390+320, closed+open, 4 looks, md-22 beside | open: missing TestEvidence/rounds/U-KIT-FIX-C/filters.jpg |
| 2 | design | dark looks: no box at the kinds row edge; the fade blends into the panel | img: TestEvidence/rounds/U-KIT-FIX-C/filters.jpg |  | open: missing TestEvidence/rounds/U-KIT-FIX-C/filters.jpg |
| 3 | code | period labels never touch at 320; next kind shows partly when the row scrolls | test: MediaGallerySceneTests | NoClipNoOverlap at 320 with a gap ≥ kit spacing token | open: no results newer than the code in TestEvidence/rounds/U-KIT-FIX-C |
| 4 | code | kit tests green | test: ComponentKitViewTests | 30/30 | open: no results newer than the code in TestEvidence/rounds/U-KIT-FIX-C |
| 5 | data | kit.md regenerated | file: proj_guides/domains/app-tab/kit.md |  | done |
| 6 | editor | n/a: no Editor row changes | n/a: kit look only |  | done |
| 7 | settings | n/a: no keys | n/a: kit look only |  | done |
