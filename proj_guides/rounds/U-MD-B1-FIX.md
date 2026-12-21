# U-MD-B1-FIX · media + kit · chosen point look, number beside the frame, slider glass → close U-MD-B1
Size: S
Stage: build
Base: c01026e
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/AppShell/Tests/PlayMode/Media*; TileStories/Assets/Framework/Services/Tests/*; proj_guides/domains/media/_media.md; proj_guides/domains/media/unity/*; proj_guides/rounds/U-MD-B1.md; TileStories/Assets/Framework/Services/Editor/Theme/ThemeUssGenerator.cs (generated USS header)
Model: Opus, medium

Goal: the chosen point looks as decided and the B1 round closes green.
Replaces: `TsPointMarker.Glow` accent default; the unused `--ts-point-marker-badge*` tokens and word `md_point_of` (deleted)
Out: the a1 item block and everything else B1 built stays as is.
Look: `domains/media/_media.md` §13 «Decidido» (the «Escolhido» and «Ao escolher um número» bullets) and B1 «Decisões tuas»; state: pronto

## Pack
- Decided (developer, comment on the B1 close print, 21 Dec night): disc always white rim (light and dark); chosen = a 2nd blue line outside the white rim + white glow behind the blue line; the SAME in all 4 looks (blue also in Premium dark, not the cream accent); when a number is chosen: the gold frame appears AND the number moves beside the frame so it does not hide that part of the image.
- Close-print reference: `TestEvidence/rounds/U-MD-B1/b1_sheet.jpg` (today's look).
- `OneGlassCensusTests.EveryFaceIsTheGlass` is red only on 4 `TsSlider` tracker faces in the demo DemoV12Controls: fix at the slider's kit owner (a track is a line/well, not a second glass), never in the demo page.
- U-MD-B1 rows 1 and 3 then become done; row 4b (time regions) moves to U-MD-B2 (write it in `_media.md` B2 row and mark 4b «moved» in U-MD-B1.md).
- Skill page-build checklist applies to the marker.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | chosen point: white rim, blue outer line, white glow, 4 looks identical; number beside the gold frame | img: TestEvidence/rounds/U-MD-B1-FIX/chosen.jpg | mockup-language, 4 looks + 5x zoom | open |
| 2 | code | the slider track paints no second glass | test: OneGlassCensusTests | green | open |
| 3 | code | the chosen point is ONE kit part (L4, `Services/Runtime/Ui/Components/Page/`): marker + gold frame + number beside the frame, its placement a pure kit rule; Picture/Model/Panorama pieces only call it (no Media copy of the composition) | test: PointMarkerPlaceRuleTests | green; kit.md lists the part; the 3 pieces hold no frame/marker layout of their own | open |
| 4 | data | unused badge tokens + md_point_of removed; md-13 print replaced | file: proj_guides/rounds/U-MD-B1.md | state column all done/moved; U-MD-B1 round_check output in the report | open |
| 5 | editor | n/a | n/a: no author choice (fixed by the decision) | — | open |
| 6 | settings | n/a | n/a: no visitor choice | — | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
