# U-MD-B1 · media · item block (one glass panel) + points
Size: M
Stage: build (stop 1 done; stop 2 = category colours sheet; then build)
Base: 7c65b96
Paths: TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Tests/PlayMode/Media*; proj_guides/domains/media/_media.md; proj_guides/domains/media/unity/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset; proj_guides/domains/app-tab/valores.md (step 2: the category palette in the theme); TileStories/Assets/Framework/PoiEditor/EditorIndex.json (Editor rows); TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs (ratchet down only)
Model: Opus, medium

Goal: the item page (skeleton of every item kind) is one glass panel with the stage and the commands, and the points work as decided; §6, 7, 9, 11, 13 match their mockups where «ver aqui» says.
Replaces: the intermediate panel around the two command bars (deleted)
Out: no other Media section; look values only from tokens (kit first, kit.md); no new UI class in Media unless kit.md has none and this file names it.
Look: `proj_guides/domains/media/_media.md`

## Pack (read only these)
- Your plan: `_media.md` lines 29–45 («Ronda 1 · U-MD-B1»): what to build, the two option sheets, the images with «ver aqui».
- Sections, only their «Decidido 21 Dez», «Visto no print», features table ✗/~ rows: §6 lines 238–281, §7 282–320, §9 356–397, §11 436–470, §13 506–543.
- Kit: `proj_guides/domains/app-tab/kit.md` (TsCommandRows, TsSurface, TsSheet, TsListRow, points/frames) and the kit rules in `_app-tab.md` (no labels by default; a container that only groups paints nothing).
- Stop 1: sheets (a) item block: proposal + 2 alternatives; (b) points: colour per number + selected effect (frame / 3D part), on photo and 3D; mockup | 4 looks, self-reviewed. Hand back for the developer's pick. Build only after the pick is written in `_media.md`.
- Stop 1 done (9695b3b): picks are in `_media.md` B1 «Decisões tuas», §6, §7, §13 and `_app-tab.md` «Regras de todos os ecrãs» (category colours, gold frame). Next = step 2: Stop 2 (short): the 8 category colours sheet, 4 looks, contrast per colour; then build steps 3-5 without stopping.
- Restrictions: compile + fast checks before Unity; one Unity refresh per batch of edits; no window-focus calls; status every 30 min.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | option sheets (a) item block, (b) points | img: TestEvidence/rounds/U-MD-B1/options.jpg | 2 sheets, 4 looks | blocked: stop-1 sheets taken (9695b3b); the stop-2 sheet is TestEvidence/rounds/U-MD-B1/palette.jpg; rows 1-6 close after steps 3-5 |
| 2 | design | §6, 7, 9, 11, 13 built as decided (picked options; §11 text + no eye; §9/§7 title + Make it yours at the end; points list closed, tap opens and selects; §13 link; top bar path from level 3, Home = 1) | img: TestEvidence/rounds/U-MD-B1/b1_sheet.jpg | mockup | blocked: step 3, waits for the stop-2 pick |
| 3 | code | one glass panel: no intermediate face (census) + composition 0 new | test: OneGlassCensusTests | green | blocked: steps 3-4, wait for the stop-2 pick |
| 4 | code | missing tests: §11 drag, §7 chapter name, time regions, point tap opens + selects | test: MediaItemPageSceneTests | green | blocked: steps 3-4, wait for the stop-2 pick |
| 5 | editor | colour per point + §6 missing rows | test: MediaKitRowsTests | green | blocked: steps 3-4, wait for the stop-2 pick |
| 6 | data | `_media.md` §6, 7, 9, 11, 13 rows ✗→✓ with proofs; `unity/md-06,07,09,11,13.jpg` replaced | run: python tools/feature_check.py media 6-13 | green (if the script exists, else file: _media.md) | blocked: step 5, waits for the stop-2 pick |
| 7 | settings | n/a | n/a: no visitor choice in this round | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
