# U-CL-CARD-3 · detail-card · the card's blocks, elements and nav use only the kit
Size: L
Stage: build
Base: 399fdeef0
Paths: TileStories/Assets/Framework/Card/*; TileStories/Assets/Framework/ArPlacement/*; TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Runtime/Gestures/*; TileStories/Assets/Framework/Services/Runtime/Theme/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Services/Editor/Design/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/PoiEditor/*; TileStories/Assets/Framework/TestKit/*; tools/kit_lint.py; tools/kit_lint.baseline; tools/token_lint.baseline; tools/tests/*; proj_guides/domains/detail-card/_todo.md; proj_guides/_4.2_TileStories_Lab/design_review/decisions/detail-card.md; proj_guides/domains/app-tab/_app-tab.md; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/kit_use_audit.md; proj_guides/domains/app-tab/valores.md; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset; TileStories/Assets/Apps/LivingRoom/Tests/EditMode/LivingRoomBlocksTests.cs; TileStories/Assets/Framework/AppShell/Tests/PlayMode/CardFlowSceneTests.cs
Model: Opus, high

Goal: the detail card becomes a thin client of the kit. Every block, element and the card's nav call the largest kit part (TsChoice, TsChip, TsBubble, TsMediaTile/Grid, TsPointLayer, TsProgress, TsNavBar …); the 150 card-local size tokens and the 135 look lines leave for theme tokens; the three kit gaps the card still needs enter the kit first on App tab option sheets. The card looks the same or closer to its mockups, in 4 looks.
Replaces: audit rows C7–C32 still open (`domains/app-tab/kit_use_audit.md` §(a) Card, §(c) item 4) → migrated; CardTokens.uss / ElementTokens.uss local sizes → theme; the card's per-block .uss look lines → deleted where the kit part draws them.
Out: card behaviour, data and Editor rows stay (no new feature); Media, Guide, Wall clients are their own rounds; no new look decided here except what the option sheets put to him.
Look: no `_detail-card.md` yet: decisions in `proj_guides/_4.2_TileStories_Lab/design_review/decisions/detail-card.md` (+ `card.md`); canonical screens `proj_guides/domains/detail-card/screens/` (18 prints); open items `proj_guides/domains/detail-card/_todo.md`; state: maqueta.

## Pack
- Decisions in force:
  - `_app-tab.md` §2 / CLAUDE.md 7–8: a look defect is fixed at its App-tab owner; a missing element enters the kit first; look values picked from Unity option sheets on the App tab demo pages.
  - Audit (b) gaps for this round: 5 reading light (C12), 6 ring mark (C31), 10 card size tokens → theme home (C29). Each: kit part / token first, demo row + option sheet if it has a look choice, then the card uses it.
  - Follow-ups owned by this round (BOARD): (1) FloatingSlot places the placed-model chip from the sheet's layout height, not its seen top (translate), so at Half the chip sits above the screen — place it from the seen top and reshoot the chip; (2) clipped facts (U-CL-CARD-WORLD review); (3) Playful: the card's tab bar (Guide/About/…) lets the page title read through (weak glass over text) — fix at the kit owner of that glass; (4) HeaderBlockView's hand-written auto-spin gate goes (UiMotion AutoSpin now owns it, U-KIT-GESTURE); (5) AudioScrubber (C9) → TsProgress time shape + `Gesture`; (6) the `--ts-chevron` decision is closed (deleted in U-CL-CARD-WORLD).
  - U-ICONS-CARD: the card's icons are register functions; U-KIT-GESTURE(-2): gestures only through `Gesture`.
  - Size: the plan splits this L into slices (e.g. a: kit gaps + tokens; b: blocks C14–C25; c: nav C27 + .uss C26/C28–C30), each closable alone with its own prints.
- Mockups (open all): `proj_guides/domains/detail-card/screens/*.jpg` per screen; `TestEvidence/rounds/U-CL-CARD-WORLD/` sheet for the wall form.
- Owners: Card blocks/elements/nav · kit parts named in the audit rows · theme tokens · kit_lint / token_lint baselines.
- Restrictions: the plan lists, per audit row, the kit part used (or «kit gap → new part, option sheet») and the prints that prove it; the 4.x Editor rows must keep driving the card (no dead row).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Every card block and the card nav, before / after, 4 looks, beside the mockup | img: TestEvidence/rounds/U-CL-CARD-3/card_blocks.jpg | same or closer to the mockup; nothing clipped | blocked: final all-slices sheet, after D |
| 2 | design | Kit gaps (reading light, ring mark) on their App tab demo pages with option sheets | img: TestEvidence/rounds/U-CL-CARD-3/kit_gaps.jpg | options in 4 looks | blocked: retaken after B2-D kit edits |
| 3 | code | Audit rows C7–C32 closed; the card's kit_lint / token_lint baseline lines gone except those naming a later round | run: python tools/kit_lint.py | card lines only with a round | done |
| 4 | code | Card-local size tokens moved to theme; CardTokens.uss / ElementTokens.uss hold no size literal | run: python tools/token_lint.py | green | done |
| 5 | code | The follow-ups (chip at Half, clipped facts, tab-bar glass, auto-spin gate, AudioScrubber) each proven | test: the plan names them | green | blocked: later slices B2-C |
| 6 | editor | The 4.x card rows still drive the card live | test: the plan names them | green, no dead row | blocked: proven in slice D run |
| 7 | data | Saved cards load unchanged | test: the plan names them | green | blocked: proven in slice D run |
| 8 | settings | n/a unless the plan finds a visitor choice | n/a: the plan confirms |  | done |
| 9 | navigation | Card Back / path unchanged (TsSheet owns Back) | test: the plan names them | green | blocked: proven in slice D run |

## Go
Plan `TestEvidence/rounds/U-CL-CARD-3/plan.md` accepted (28 Dez): 7 slices in the order A → B1 → B2 → B3 → E → C → D, one go for all, with a stop after each slice's sheet (I look at it, then you go on). Q1 Paths added (valores.md, Theme.default.asset, LivingRoomBlocksTests, CardFlowSceneTests). Q2 the labels row is in kit.md «Labels by opt-in». Q3 slicing A. Q4 tokens A (a size a kit part draws uses the part's token; card-only structure → `--ts-cmp-card-*` at today's values). Q5 `TsListRow.Value` in slice A. Q6 loupe = round TsMediaFrame crop placed by TsPointLayer (`TsMediaFrame.Crop` into the kit first if missing). Q7 `Initials` option on TsAvatarButton (kit first, B2). Q8 TsSurface `sheet`; if its paper differs from dc-02, a 1.2.2 option sheet for him. Reading light A (TsReadingLight on TsLight), ring mark A (TsRingMark), element classes A (adapters). The reading-light and ring-mark option sheets (slice A) go to him: build with today's look as default, do not wait.
Each slice commits on its own after I look at its sheet: message «U-CL-CARD-3 <slice>: …». Start when U-ICONS-DEMO frees Unity.

## Build notes
- B1: `GlobalSkinGuardTests.EveryDomainSheet…` red on PoiCard.uss `.ts-sheet--paper .poi-card__stack / __page-slot` paint (from U-CL-CARD-SHEET 657c87ea7) goes to slice D, which owns PoiCard.uss.
- B3b1: today_map's bridge stays side by side on kit parts (TsText, TsButton Full); the plan's TsCompare is a then-over-now slider, which would change the block's function (a header picture slid over a street map). Question in the B3b1 report; the thumbnails move with the CardImage adapter in B3b2.
- B3a: `PoiCardLiveUpdateTests.AnEditedText…` scroll-keep red on the long lamp card (17272 expected, 953 got) is the card's → slice D (sheet / scroll). Diagnosis: KeepScroll's hold reaches 17272 and releases; then a second, unkept Show rebuilds the stack content from 0. Passed 27 Dec (U-HEALTH); U-CL-CARD-WORLD (7a8dc81e7) landed after and never ran it. Fix: find the second Show (live push → rebind) and keep the scroll through it, or let one Show carry the edit; a ScrollPart pass-count change did not help (reverted).
- E2a: the `--ts-el-*` type scale maps onto the kit's type tokens through TsText `Size` (Type.uss, role × s / m / l): title 22 / 28 / 32 → `--ts-size-title` / `-display` / `-title-large`; heading 19 / 22 / 28 → `-heading` / `-title` / `-display`; eyebrow 13 / 14 / 16 → `-eyebrow` / `-caption` / `-body`; lede 17 / 19 / 21 → `-body-open` / `-lede` / `-lede-large` (new); body 15 / 17 / 19 → `-body-small` (new) / `-body-open` / `-lede`; quote 19 / 22 / 22 → `-heading` / `-quote` / `-title`; drop cap 52 / 60 / 68 → `-dropcap-small` / `-medium` / `-large` (new); media caption 15 → TsText body s, credit 13 → TsText small. The five new names sit in `shared` only (today's px in every look) and now follow the text step like every `--ts-size-*`; the drop cap's box heights stay px until E2b (C30).

## Baselines
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Elements/Components.uss — U-CL-CARD-3 slice E2 (the text elements' size and tone rules go with the TsText size-token option; their --ts-el-* names map onto kit type tokens)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Elements/ComposedBlockView.cs — U-CL-CARD-3 slice D (it reads the card's preview tokens --ts-preview-max / --ts-preview-picture-min, which move to theme names with CardTokens.uss in D)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Elements/ElementTokens.uss — U-CL-CARD-3 slice E2 (the --ts-el-* size scale maps onto kit type tokens; the preview and page-gap names move in D)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardStorySceneTests.cs — U-CL-CARD-3 slice D (it reads --ts-sheet-open, the sheet paper that becomes TsSurface sheet in D)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/CardStoryGalleryTests.cs — U-CL-CARD-3 slice D (it reads the preview token --ts-preview-max, which moves to theme names with CardTokens.uss in D) and U-THEME-RENAME (--ts-surface, the off-prefix names kit-wide)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/CardTrackGalleryTests.cs — U-CL-CARD-3 slice D (it reads the card tokens --ts-related-card / --ts-timeline-cell / --ts-track-peek; CardTokens.uss is deleted in D)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Blocks/Media/Media.uss — U-CL-CARD-3 slice D (after B3b2 only block structure stays: hero words, takeover, video, before/after, zoom, hotspot pins, media-look heights; their sizes move to theme names with CardTokens.uss in D)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/CardGalleryTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsProgress.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Blocks/Visit/Visit.uss — U-CL-CARD-3 slice D (after B3b2 only the today / related strip structure stays, sized by CardTokens.uss names that move to theme in D)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Navigation/Screen/Navigation.uss — U-CL-CARD-3 slice C (the card nav looks move to kit parts there)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseGuardTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/PanelGuardTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Tests/PlayMode/CardMarksSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Tests/EditMode/ThemeTokenGuardTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/GlobalSkinGuardTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsReadingLight.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryStudy.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryV11Page.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryV12Page.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/PlayfulOutlineGuardTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/CardTokens.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row); this round's slice E moves the card tokens too (plan Q4)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardHeroSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardSceneTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/ControlGuardTests.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs — U-KIT-SKEL (its scrollOffset writes are TsScroll.GlideTo's drive and the refill reset, the baseline row's why)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Theme/KitTheme.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs — U-THEME-RENAME (the off-prefix --ts-* names move to level names kit-wide, _app-tab.md plan row)
