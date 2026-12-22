# U-KIT-FIX-A · app-tab · two leftovers of block A: filter field overflow, TsScrollPage demo
Size: S
Stage: build
Base: 9d91bff
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Tests/PlayMode/Media*; proj_guides/domains/app-tab/kit.md; proj_guides/domains/media/unity/*
Model: Opus, medium

Goal: the filter field never runs past its panel; the new skeleton TsScrollPage has its demo row.
Replaces: nothing
Out: no Media page code; the fix is at the kit owner (CLAUDE.md rule 8).
Look: `domains/media/_media.md` §2 (filters panel, mockup md-22); state: pronto

## Pack
- U-MD-A-BUILD print `TestEvidence/rounds/U-MD-A-BUILD/rows/b2_filters_second_line.jpg`: with a period chosen the field «All · 3 · 1755 ⌃» runs ~4 pt past the panel's inner box. Cause: the Segmented keeps a min width that fits its words. Fix in the kit (TsField button words ellipsize, or the head row gives the field the remaining width) — never in the page.
- TsScrollPage (L5, `Services/Runtime/Ui/Components/Page/TsScrollPage.cs`) was added by U-MD-A-BUILD without a ComponentGallery demo row.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | filters head with a period chosen fits in 4 looks at 390 and 320 pt | img: TestEvidence/rounds/U-KIT-FIX-A/filters.jpg | no overflow | open |
| 2 | code | LayoutFit / NoClipNoOverlap covers the field in the panel head | test: MediaGallerySceneTests | green | open |
| 3 | design | TsScrollPage demo row in the ComponentGallery | test: KitFormsTests | green | open |
| 4 | data | kit.md regenerated | run: python tools/kit_catalog.py --check | ok | open |
| 5 | editor | n/a | n/a: no author choice | — | open |
| 6 | settings | n/a | n/a: no visitor choice | — | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
