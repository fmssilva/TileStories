# U-KIT-FIX-B · app-tab · old Playful reds, skeleton dots, page layout lines against the kit
Size: S
Stage: build
Base: 2066fcf
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Media/Runtime/Page/MediaGallery.uss; TileStories/Assets/Framework/AppShell/Tests/PlayMode/Media*; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/_app-tab.md
Model: Opus, medium

Goal: the kit's PlayMode suite has no old reds, the scroll skeleton's dots never sit on content, and the gallery page holds no layout line that fights the kit.
Replaces: `.md-gallery__field { flex-shrink: 0 }` (deleted)
Out: no look value changes except where a decision below names one.
Look: `domains/app-tab/_app-tab.md` «Regras de todos os ecrãs»; state: pronto

## Pack
- 3 reds in `ComponentKitViewTests` since 21 Dec (`TestEvidence/rounds/U-KIT-CLEAN/playmode_rerun4.xml`): `EveryAppTabPart_WearsTheGenerator_InPlayfulOnly`, `Segmented_ThePlainOne_…HandLine`, `TheThreeLabelFamilies_…`. Decide per red: the code is wrong vs the decided rule (fix the code) or the assert is older than a decision in `_app-tab.md` (fix the assert, quote the decision). Rule in force: Playful has the same glass and relief as Premium, with a fine brush hand line on all elements (AT-275); Playful compact segmented has no hand stroke (§2 Q4, 21 Dec).
- TsScrollPage dots (`top: space-6`) sit over the first content row; the pinned bar lets the faint eyebrow show through in the scrolled demo (`TestEvidence/rounds/U-KIT-FIX-A/scroll_page_demo.jpg`).
- `MediaGallery.uss` `.md-gallery__field { flex-shrink: 0 }` fights the kit's filter-head rule (U-KIT-FIX-A): delete it, check the closed top line at 320.
- Check in the filters print (`TestEvidence/rounds/U-KIT-FIX-A/filters.jpg`): «Then & now» key is cut at the panel's right edge at 390 — if the kind row is a scroll row it must show it is (fade at the edge, kit); if not, it must fit.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | the 3 old reds green, each with its reason (code fixed or assert matched to a quoted decision) | test: ComponentKitViewTests | green | open |
| 2 | design | scroll skeleton dots clear of content; pinned bar covers the eyebrow when scrolled | img: TestEvidence/rounds/U-KIT-FIX-B/scroll_page.jpg | 4 looks | open |
| 3 | design | gallery top line at 320 fits without the page rule; kind row edge shows it scrolls (or fits) | img: TestEvidence/rounds/U-KIT-FIX-B/filters.jpg | 4 looks, 390 + 320 | open |
| 4 | data | kit.md regenerated | run: python tools/kit_catalog.py --check | ok | open |
| 5 | editor | n/a | n/a: no author choice | — | open |
| 6 | settings | n/a | n/a: no visitor choice | — | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
