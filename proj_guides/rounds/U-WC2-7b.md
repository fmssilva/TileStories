# U-WC2-7b · world-container · the skin option sheet made decision-ready (staged like the mockups, options that differ), frame A matching its mockup, two inherited reds
Size: M
Stage: build
Base: 7bf81182f
Paths: TileStories/Assets/Framework/Wall/*; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Tests/*; TileStories/Assets/Framework/TestKit/*; proj_guides/domains/world-container/*; proj_guides/domains/app-tab/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/kit_lint.baseline; tools/token_lint.baseline; tools/sheet.py; tools/tests/*; TestEvidence/rounds/U-WC2-7b/*
Model: Opus, medium

Goal: the developer can choose every open world-container skin value from one sheet: each part staged as in its mockup (the item page over the whole wall, no black void, pieces clear of the bar), a close-up row where the part is large, and options spread so they visibly differ. Frame A looks like its mockup.
Replaces: the U-WC2-7 staging (SkinDemo / SkinPrintsSceneTests stages) | nothing else
Out: token names and the U-WC2-7 code stay; no new kit part; no value is chosen here (defaults = mockup); decided parts are shown, not reopened.
Look: `domains/world-container/_world-container.md` §19 R11, §20–§20i; frame A mockup `TestEvidence/rounds/U-WC2-FRAME-STUDY/shots/FINAL.png`; U-WC2-7 sheet `TestEvidence/rounds/U-WC2-7/skin.jpg` (what to fix)

## Pack
- Decisions in force: as U-WC2-7 (§19 R11; frame A: glass + running light, chosen = gold, 3D no frame; photos may overlap ~10 %).
- What was wrong in U-WC2-7's sheet (Architect's look + reviewer): the demo wall fills only the top half and the lower half is black; pieces sit under the item bar and chevrons; frame run light, ghost, shadow at 45°, figure light: options identical at sheet size; frame A shows thin square off-white edges instead of the mockup's rounded glass frames with depth and a gold chosen piece; Playful light About card title unreadable.
- Owners: SkinDemo, SkinPrintsSceneTests, WorldStatesDemo (staging only); PieceFrameView / PieceFrameRule / ShowFrameRule (frame A look); tokens in the theme (option values only in the sheet trial, not committed as defaults unless = mockup).
- Inherited reds to fix at their owners: `WallPanelSceneTests.OffTheScreen…` «chevron at the left edge» 41 > 36 (since U-KIT-HELPERS-5 plate/run floor: the bound or the edge view, decide by the decided H1/H2 look); `EditorIndexTests.TheLevelNodes…` on «1.2.5 Wall highlight (passive)» (since U-KIT-HELPERS-4).
- Also, if cheap: the frame light pauses while a video plays (WorldPiece.cs ~1039); the 3 owed prints (half-hidden medallion, a marker under a floating piece, tablet «A step back»).
- Restrictions: kit and tokens only; prints are Unity, beside the mockup cell at the same size.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | every open part: mockup | 3 options × 4 looks, staged like the mockup, plus a close-up row; options visibly differ at sheet size | img: TestEvidence/rounds/U-WC2-7b/skin.jpg | no black void, nothing covers the part, each option tellable | open |
| 2 | design | frame A beside FINAL.png: rounded glass rim, soft depth, chosen gold with glow, overlapping photos read apart | img: TestEvidence/rounds/U-WC2-7b/frame.jpg | matches the mockup's language | open |
| 3 | code | WallPanelSceneTests and EditorIndexTests green at their owners | test: WallPanelSceneTests | green | open |
| 4 | code | SkinSceneTests + WorldOwnerGuardTests still green | test: SkinSceneTests | green | open |
| 5 | editor | 1.2.8 Skin ▶ opens the new staging for each token | run: python tools/kit_lint.py | green | open |
| 6 | data | n/a: staging and look only | n/a: no data | — | open |
| 7 | settings | n/a: no new setting (Reduced motion proved in U-WC2-7) | n/a: unchanged | — | open |
| 8 | navigation | n/a: no page or state change | n/a: unchanged | — | open |

## Go
Plan accepted (TestEvidence/rounds/U-WC2-7b/plan.md). Q1 A (LivingRoom, the real item page in the world). Q2 A2: round the picture itself (mesh or a rounded mask at PieceFrameView/PictureQuadContent), not painted corners — overlapping photos must read with true rounded corners. Q3 yes, on a piece (check the token first). Q4 yes, defaults unchanged. Q5 that reading. Red 1: test bound follows the decided 2-chevron run; Red 2: ▶ row. Look at every skin_<part>.jpg beside its mockup at full size before the reviewer.
