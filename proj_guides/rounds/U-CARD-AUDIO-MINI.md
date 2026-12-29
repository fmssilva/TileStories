# U-CARD-AUDIO-MINI · detail-card · the place's audio is Média's; the card's Mini shows Média's sound
Size: M
Stage: build
Base: 6456dba0a
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Apps/*/Data/places/*; TileStories/Assets/Apps/*/Tests/*; TileStories/Assets/Framework/TestKit/EditMode/*; tools/owner_lint.baseline; tools/kit_lint.baseline; tools/token_lint.baseline; proj_guides/domains/app-tab/kit.md; TileStories/Assets/Framework/Services/Runtime/Words/CardStrings.cs; TileStories/Assets/Framework/Services/Tests/EditMode/Data/card_strings_before.json; TileStories/Assets/Framework/Services/Tests/PlayMode/ThemePixelSetTests.cs; TileStories/Assets/Framework/Services/Tests/PlayMode/TypefaceMeasureTests.cs; TileStories/Assets/Framework/Services/Tests/EditMode/AudioRulesTests.cs; TileStories/Assets/Framework/Services/Runtime/Audio/*; TileStories/Assets/Framework/Services/Runtime/Media/MediaPathRule.cs; TileStories/Assets/Framework/TestKit/PlayMode/*; TileStories/Assets/Framework/DevTools/Device/MediaSpikeSection.cs; TileStories/Assets/Framework/Wall/Tests/EditMode/WorldOwnerGuardTests.cs; tools/kit_lint.py; tools/tests/test_kit_lint.py; tools/owners.json; tools/notes/Card.tsv; tools/notes/Media.tsv; proj_guides/domains/media/_todo.md; TileStories/Assets/Framework/Services/Runtime/Paths/FrameworkPaths.cs
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Blocks/Media/VideoPanel.cs — U-CARD-ELEMENT-TAPS (R4; owner_lint line, _detail-card.md §4)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Elements/VideoElement.cs — U-CARD-ELEMENT-TAPS (R4; owner_lint lines, _detail-card.md §4)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/IBlockView.cs — U-CARD-FULLVIEW-PAGE (R6; owner_lint line, _detail-card.md §4)
Baseline: kept TileStories/Assets/Framework/Card/Tests/EditMode/NavBarRuleTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round only renamed Card*→Media* types)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardHeroSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round only renamed Card*→Media* types)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardNavBarSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round only renamed Card*→Media* types)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round only renamed Card*→Media* types)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/SectionSheetSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round only renamed Card*→Media* types)
Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/MediaGalleryPage.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round only renamed Card*→Media* types)
Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/Pieces/ModelPiece.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round only renamed Card*→Media* types)
Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/Pieces/PanoramaPiece.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row; this round only renamed Card*→Media* types)
Model: Opus, high

Goal: there is no audio guide block; the place's audio is Média's audio row and its item page (md-04); leaving with sound, the card's Mini shows Média's held sound (md-24) and ⌃/tap returns to the item at the same point; with the card minimised and no sound, the Mini shows the place's face (dc-06); the player types lose «Card» in their names.
Replaces: `AudioGuideBlockView`, `BuiltInBlocks.Guides`, the Guides → Media join in `NavBarRule.DefaultJoins`, `CardAudioCoordinator`, the card's audio branch in `CardMiniFace` → deleted; `CardVideoPlayer` moves to Média; `CardAudioService`, `CardVideoService`, `ICardAudio`, `ICardVideo`, `CardAudioPlayer`, CardPreviewService/Stage → `Media*` names.
Out: story element taps are R4 (U-CARD-ELEMENT-TAPS); the block full view is R6; the Mini's look tokens move with R8 (D′); no new kit part unless the plan names one.
Look: `proj_guides/domains/detail-card/_detail-card.md` §4 R3 (lines «### R3» to «### R4») and §2.3; state: plano do líder (28 Dez).

## Pack
- Decisions in force: §4 R3 «Decisões tuas» word for word (DC-02, DC-15, DC-16, DC-29, Média §8 and §22, MD-389/491/501/508, DC-364/367, MD-303); none to take.
- Mockups (open all): `proj_guides/domains/media/screens/md-04-item-audio.jpg` («Words», the lit phrase), `proj_guides/domains/media/screens/md-24-media-mini.jpg` (cover, chapter, progress, ❚❚), `proj_guides/domains/detail-card/screens/dc-06-mini.jpg` (Mini 2nd line = the hero's overline, DC-315).
- Owners: `MediaService.Held`, Média item page (`MediaItemPage` on `TsItemPage`), `CardMiniFace` (place face + Guide ↺10 only); owner_lint tags U-CARD-AUDIO-MINI (3 lines in `tools/owner_lint.baseline`).
- Data: the records already moved (U-MD7b: m_lamp_3, m_lamp_economic_1, m_lamp_military_1 with transcript); this round removes the audio guide blocks and `card_settings.container.keep_audio_on_close` (old data: skipped on read, dropped on save, as R2).
- Editor: 4.3 «Audio guide · Captions on at start» and «Audio guide · Speeds» leave (1.2.9 › Item page › Captions, Speeds stay); 4.1 «Mini player» loses «Keep Audio Playing» (1.2.9 › Leaving while playing owns it).
- Restrictions: «Owner first, never a port» (`__AI_worker.md` §3); renames by `git mv` with .meta; before/after prints on the same state; confirm a fix with its own tests only.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Lamp card: no audio guide block; the audio row in Best of/gallery → item page as md-04; Mini with sound as md-24; Mini without sound as dc-06; 4 looks | img: TestEvidence/rounds/U-CARD-AUDIO-MINI/audio_mini_before_after.jpg | as md-04, md-24, dc-06 | done |
| 2 | navigation | audio row → item page; leave with sound → Mini; ⌃/tap on Mini → the item at the same point; card minimised without sound → place face, tap opens the card | test: MiniSceneTests | pass | done |
| 3 | code | the deleted types are gone, the renames done, owner_lint has no U-CARD-AUDIO-MINI line left | run: python tools/owner_lint.py | green, 0 lines tagged U-CARD-AUDIO-MINI | done |
| 4 | editor | 4.3 audio rows and 4.1 «Keep Audio Playing» gone; 1.2.9 rows drive captions, speeds, leaving while playing | test: DetailCardEditorTabTests | pass | done |
| 5 | data | old card.json with audio guide blocks and keep_audio_on_close reads (skipped) and saves without them | test: CardConfigRoundTripTests | pass | done |
| 6 | settings | captions and speed read `sound.captions` / `media.speed` (Média) only; one Azu voice at a time | test: OneAzuSceneTests | pass | done |
