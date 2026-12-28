# U-CARD-MEDIA-PREVIEW · detail-card · the card shows Média only through its preview
Size: M
Stage: build
Base: 4a0960991
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Apps/*/Data/places/*; tools/owner_lint.baseline; tools/kit_lint.baseline; tools/token_lint.baseline; TileStories/Assets/Framework/AppShell/Tests/PlayMode/*; TileStories/Assets/Apps/Panorama/Tests/PlayMode/*; TileStories/Assets/Framework/TestKit/EditMode/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; proj_guides/domains/app-tab/kit.md; TileStories/Assets/Framework/PoiEditor/EditorIndex.json
Model: Opus, high

Goal: the card body has no author media block; Média appears on the card only through the preview (Best of or strip, + at most one «wow») in About after the facts, and through the bar's Media button; a tile opens the Média item page and ‹ returns to the same place on the card; the rest of the block opens the gallery.
Replaces: author media blocks (gallery ×4 looks, zoom_image, hotspot_image, video, before_after, model_3d, panorama_360) and their views → deleted (data already in records, U-CARD-MEDIA-DATA 4a09609).
Out: no new kit part; the audio guide block and the Mini are R3 (U-CARD-AUDIO-MINI); story element taps are R4; the full view is R6.
Look: `proj_guides/domains/detail-card/_detail-card.md` §4 R2 (lines «### R2» to «### R3»), §2.1, §2.2, §3.1; state: plano do líder (28 Dez).

## Pack
- Decisions in force: §4 R2 «Decisões tuas» word for word. Question 1 = decided by the developer (28 Dez: the card keeps only previews, no author media blocks). Question 3 taken by recommendation unless he answers: «Show on the wall» and «See it here in 3D» move to Visit; «See it here in 3D» opens the Média 3D item page on the wall.
- Mockups (open all): `proj_guides/domains/media/screens/md-25-entries.jpg` (left panel), `proj_guides/domains/media/screens/md-01-gallery-s.jpg` («MEDIA», Grid ‖ Timeline, the card's ⌄, the card bar below).
- Owners: `Card/Runtime/Blocks/Media/GalleryMediaLook.cs`, `Media/Runtime/Rules/MediaHighlightsRule.cs`, `BlockStackBuilder.AddMediaBlocks`, `MediaTileView`, `MediaService.Open` / `PoiCardHost.OpenMedia`; `NavBarRule.Entries`; owner_lint tags U-CARD-MEDIA-PREVIEW.
- Restrictions: «Owner first, never a port» (`__AI_worker.md` §3): every deleted view names its owner via `owner_lint --who`; old card.json with these blocks: skipped on read, dropped on save; before/after prints on the same state.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Ribeira card About: Best of after the facts as md-25; no author media block anywhere (Half, Full), 4 looks | img: TestEvidence/rounds/U-CARD-MEDIA-PREVIEW/card_media_before_after.jpg | as md-25 | open |
| 2 | navigation | tile → item page → ‹ returns to the same card stop and scroll; «Explore all» → gallery → ⌄ | test: PoiCardMediaPreviewSceneTests | pass | open |
| 3 | code | the deleted views are gone and owner_lint has no U-CARD-MEDIA-PREVIEW line left | run: python tools/owner_lint.py | green, 0 lines tagged U-CARD-MEDIA-PREVIEW | open |
| 4 | editor | the Block Library no longer offers the media block kinds; 3.3.4 drives the preview | test: DetailCardEditorTabTests | pass | open |
| 5 | data | old card.json with media blocks reads (blocks skipped) and saves without them | test: CardConfigRoundTripTests | pass | open |
| 6 | settings | n/a: no visitor choice changes; the gallery's own settings stay Média's | n/a: no visitor choice in this round | — | open |
