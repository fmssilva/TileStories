# U-KIT-LAYERS-2 — the walk items left open + his glass picks (size M)
Base: 1f634db
Paths: TileStories/Assets/*; tools/*; proj_guides/domains/app-tab/*; proj_guides/rounds/*
(1f634db = the U-KIT-LAYERS checkpoint; its PlayMode final runs here, closing both rounds.) Same acceptance, ownership and checklist as `U-KIT-LAYERS.md`; proof = the W4b walk prints of the touched screens + DemoEqualsApp + the critics' worst items gone.

## What must be true at the end
1. **Defects (not look questions; the decided look says how they read):**
   - Hello in YD: the EN/PT track and the «1 of 4» dots read on a face (a part over a picture keeps its own face, as fixed for the choose card).
   - demo_media PD: the picture-link pill at rest is not a black pill.
   - Recorder: no ghost chips, avatar or orange blob inside its face; Hold states readable.
   - demo_sheet: GrabZone head has its face; Stops rows inset, chevrons not cut.
   - YD nav bar: the risen disc never touches its neighbours' labels, for any chosen item.
2. **Demo = app structure:** card gallery shows the app's guide panel, map/⌄ keys and ✦ (not Azu); dock_head pair is the same part; demo_choose is the app's page version. (Overlaps U-KIT-DEMO-DEDUP: do it here, DEDUP keeps only removing duplicate demos.)
3. **His glass picks** from https://claude.ai/artifact/UU8JuiqhWFR7qGHwqw5Axi (chrome over content a/b/c/d; chosen in a well 1/2/3), each as ONE token/kit default, no page arguments. Until he answers, the recommendations (c, 3) are NOT applied.

## His decisions 30 Dec 00h
- **Chosen in a well = option 3** (accent fill with its own on-accent ink), one kit default.
- **Sunk bar with buttons (kit part):** the buttons sit flush inside the bar; their shadow never falls outside the bar onto the surface around it.
- Chrome over content (a/b/c/d): still open.

## From the Card ↔ Media review (30 Dec)
- The App tab card demo builds the Best of by hand (`Card/Dev/CardGalleryHarness.cs`) and the demo = app test has no part for it: the demo uses the app's owner, and the test covers it. See `proj_guides/domains/media/review_card_media.md` §4.

## From the no-argument audit, kit + demo pages (30 Dec)
- Fix every line of `proj_guides/rounds/U-KIT-LAYERS.audit-kit.md` (~110 sites kit_lint does not catch) at its owner; clients' list (`U-KIT-LAYERS.audit-clients.md`) joins when it lands.
- Close the hole for good: `kit_lint` gains a rule per category the audit found (button kind strings passed by callers, TsText Weight/Caps/Gold per instance, `--ts-surface*` under pictures, demo page without the glass source, look by code branch), each with a test that fails on a planted case. Done = the audit's sites all red before the fix, all green after.
- For the developer (prints, recommendation): `ts-media-stage--solid`, TsTopBar disc size (`SetDiscs`).


## From the no-argument audit, client pages (30 Dec)
- Fix every line of `proj_guides/rounds/U-KIT-LAYERS.audit-clients.md` (89 breaks: Card 32, AppShell 15, Media 10, Wall 14, Guide 8, Find 6, WallTime 3, Apps 1) at its owner. The 6 doubtful cases: a written decision id, or back to the kit default.
- Shape: code slices in parallel by folder with no Unity (kit + demo first, then clients), then one compile, the print walk in 4 looks, and the round check. The new kit_lint rules must catch every audited site before the fix.

## His decisions 30 Dec 01h
- Chrome over content = **c**: the one glass stays; only bars and panels over content get +0.25 opacity, as one kit role (a token of the glass), never per page. Prints in 4 looks, over content and over the camera.
- Clean everything before moving on: kit + demo + clients, parallel slices with no Unity, then one compile.

## Slices (30 Dec 01h40) — code only, no Unity, in parallel
Each slice: every line of the two audit files in its folders, plus the items above that live there; fix at the owner; replace, never delete a name others use; touch only its folders. Shared files (`tools/kit_lint.py` + baseline + tests, `kit.md`, generated theme) belong to slice K0 only. Findings + changed paths in `U-KIT-LAYERS-2.<slice>.md`; status line every 25 min there.
- **K0** — `kit_lint` rules for every audited category (planted case red → green), baseline, kit catalogue; the chrome «over content» role (c, +0.25) and the chosen-in-well option 3 as kit defaults; flush sunk-bar buttons.
- **K1** — kit L1-L3: surfaces, lines/type, elements (`Services/Runtime/Ui/` Theme, Surfaces, Text, Buttons, Icons).
- **K2** — kit L4-L5: components, skeletons, TsTopBar, sheets, lists, media frames.
- **K3** — App tab demo pages (ComponentGallery, V-pages, Templates, Card/Dev harness incl. Best of through the app's owner); every demo page on the glass source.
- **C1** — Card.
- **C2** — AppShell + Find + Guide.
- **C3** — Media + Wall + WallTime + Apps.
Then ONE Unity close (builder): one compile, defects of §1, the walk prints in 4 looks of every touched screen, DemoEqualsApp, the PlayMode final selection (incl. the reds listed in the U-KIT-LAYERS W4 report §6), round_check.

## PlayMode reds seen before the U-KIT-LAYERS stop (513/717; not proof, must be green at close)
- From U-KIT-ONE-LOOK: CardGalleryTests (actions_pill_row_long, actions_sticky_cta_long, HeaderSpotlightCrop, PullQuote, RichText); ComponentKitView Panel_ANestedPanel.
- New: ComponentKitView (Generator Playful face, MediaFrame motif, ProgressTime, Segmented thumb alpha); CardStoryGallery ATallPreview (light, dark); GlassSeenScene 164 parts (mostly demo pages, sunk/off); LivePanelView veil; MediaGallery order button (glass vs outline); OneGlassCensus 59 faces (notice, inverse, positive, screen ground, tag badge).
- Also: walk items still open — pagebars pinned bar without edge fade; topbarspage scrolled row peeks under the title; Hello PD inactive dots dark on dark; on_tap demo has no crown.

## Architect notes, wave 2 (30 Dec 02h)
- Client slices C2/C3 fixed what they own; the rest waits on kit roles. Wave 2: K0/K1/K2 add the roles listed in `.C1/.C2/.C3.md` (each new role names the client lines it replaces), then the client slices are resumed to swap those lines. «K5» in the findings = K2 (skeletons).
- Domain USS blocks `time-control*`, `guide-cap`, `guide-root`: allowed (they only place kit parts); K0 adds the baseline rows.
- C3 changed the Media time-row «on» pill from outline (md-03, his decision) to the kit's checked state. Look change → print md-03 before/after at close; he decides, the kit toggle default carries his pick.
- Chip ellipsis (K1 wave 2): kept as the kit default only for a chip given a max width (it was already on screen in the Guide panel); the «drop whole parts» rule still governs rows.
- Not code-only: TsLight line/shadow materials (C3 Wall 12-13) → a later round with prints; WallPanel.uss line/halo into the kit sheet → K2 (twin in PlaceFloat.uss).
- K2 wave 1+2 done (`.K2.md`). Architect calls: `TsTopBar.SetLook` → `ShowTitle` (capsule from the card's place), swapped in all callers in wave 2 by the client slices + K3; CelebrateEffect «cta» = `MainAct` (main = CTA); TsFloatPlayer video face on `TsMediaFrame` together with C3's FloatingVideo/VideoPiece in wave 2.
- Deferred to U-KIT-SKELETONS (new parts, size M/L): nav bar rail form, ShowFrame scan states, entry skeleton, caption place above the live dock, guide panel head. Their client lines stay listed until then.
- C1 wave 1 (`.C1.md`). Architect calls: no decided look may be lost by a swap — the kit gets the role (fun-fact postcard paper + tape → TsPanel «postcard»; sticky CTA lit gold → the main act's face). Family ink role → K1 (owns TsText). The 78 `.ts-el*`/`.ts-composed*` selectors are the Card's own element layer: NOT renamed to hide them; they move into the kit as parts → listed for U-KIT-SKELETONS (Card elements into the kit). Doubtful ElementStyle/BlockFrame looks: back to the kit default unless C1 finds a decision id. Card-on-wall entrance (Premium rise → kit grow) and the card menu's clear scrim (32): print items for him at close.
- Tails for the Unity close (small, code first): `TsTopBar.WearSearch` gives its TsField the chrome context (then drop SearchOverlayView:37 `Context`); kit acts for the decided faces EN-22 «positive» and AT-109 «outline-bold» (then EntryPageView.DecidedButton uses Act, no `Kind`); TsDots in a stage foot take the round shape (AudioPiece:115). Recompile AppShell after C1.
- Close tails from C1: drop NavBarView:22 / PoiCardSheetView:166 `OverContentClass` once K0 keys the tint on `.ts-chrome`; ThemeTypeTests:85 drops the stale `haloCopies > 0` precondition; Unity refresh for the deleted NavTint.cs. Card element look options (ElementStyle tone/size/align/width/frame, ListPoint size, BlockFrame emphases) are Editor rows with saved data and no decision id → developer question; until then they stay.

## Unity close (builder, 30 Dec ~03h)
1. Code first, no Unity: the «Client swaps» list in `U-KIT-LAYERS-2.K0.md`, the tails above (WearSearch field context, decided faces EN-22/AT-109 as acts, round dots in a stage foot, the two OverContentClass lines, ThemeTypeTests:85), `DemoHandRule` size + `ShowFrameRule.Settle` tokens. `ListElement.cs:78` waits on his element-options decision (AUDIT_WAITING with that note). kit_lint must be 0 new problems; test_kit_lint green.
2. Restart Unity (open since 29 Dec, orphaned MCP job ced29e4c), then one compile.
3. Print walk of every touched screen in 4 looks (W4b walk + the print items in `.C1/.C2/.C3/.K0/.K2.md`), DemoEqualsApp, the md-03 before/after sheet. Defects at their owner.
4. PlayMode final selection incl. the carried reds; EditMode selection; round_check. Closes U-KIT-LAYERS and U-KIT-LAYERS-2.

## Acceptance (Unity close)
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | walk prints of every demo page and app screen, 4 looks, looked at | img: TestEvidence/rounds/U-KIT-LAYERS-2/walk/demo_hello.jpg, TestEvidence/rounds/U-KIT-LAYERS-2/walk/demo_media.jpg, TestEvidence/rounds/U-KIT-LAYERS-2/walk/demo_sheet.jpg, TestEvidence/rounds/U-KIT-LAYERS-2/walk/demo_recorder.jpg, TestEvidence/rounds/U-KIT-LAYERS-2/walk/app_card_half.jpg, TestEvidence/rounds/U-KIT-LAYERS-2/walk/app_media_item.jpg, TestEvidence/rounds/U-KIT-LAYERS-2/walk/app_entry_hello.jpg, TestEvidence/rounds/U-KIT-LAYERS-2/walk/demo_talk.jpg, TestEvidence/rounds/U-KIT-LAYERS-2/walk/demo_demosub1.jpg, TestEvidence/rounds/U-KIT-LAYERS-2/walk/demo_choose.jpg, TestEvidence/rounds/U-KIT-LAYERS-2/walk/chrome_over_content.jpg, TestEvidence/rounds/U-KIT-LAYERS-2/walk/md03_before_after.jpg | fresh after the last look fix, full length | open: older than the code: TestEvidence/rounds/U-KIT-LAYERS-2/walk/chrome_over_content.jpg |
| 2 | code | demo = app per part and look | test: DemoEqualsAppSceneTests | green | open: DemoEqualsAppSceneTests did not run |
| 3 | code | kit_lint §28 rules catch the audited sites (planted cases) | test: tools/tests/test_kit_lint.py | green | done |
| 4 | code | PlayMode final selection (carried reds + touched) | test: ComponentKitViewTests, CardStoryGalleryTests, GlassSeenSceneTests, OneGlassCensusTests, ThemeTypeTests, PoiCardHeroSceneTests, AzuOnCardSceneTests, OneAzuSceneTests, MediaGallerySceneTests, LivePanelViewTests | green | open: ComponentKitViewTests did not run |
| 5 | code | EditMode selection (guards, theme, touched rules) | test: UiKitGuardTests, ThemeTokenGuardTests, KitUseGuardTests, ConsentViewTests, SearchUiRulesTests, LivingRoomSceneWiringTests, AzuPlacementTests, MascotPresenceTests | green | done |
| 6 | editor | no Editor row changed | n/a: the close touches kit defaults and code only; ListElement element options wait on his decision (AUDIT_WAITING) | n/a | done |
| 7 | data | no data shape changed | n/a: tokens moved into the theme asset only (same values) | n/a | done |
| 8 | settings | no visitor choice changed | n/a: no settings key added or read | n/a | done |
| 9 | navigation | no path change | n/a: no page path, Back or state change | n/a | done |


## Close 2 (30 Dec, base 632c9fe) — what is still owed before the round closes
Last report: TestEvidence/rounds/U-KIT-LAYERS-2/{playmode_final,playmode_reds,editmode_final,editmode_reds}.xml.
1. **PlayMode reds new in this round** (each must pass): MediaEntriesSceneTests 8 (a tap on a card media tile, the strip or «Explore all» must open the Media page — decided 28 Dec: the card shows media previews and opens the Media page); AppPath capsule glass 0; ItemSkeleton 2 (panel height, drag room); IconColourPixel 1; CardStoryGallery short story NaN.
2. **EditMode reds from the slices** (5): Chips.uss type line (chip ellipsis); retired `--ts-line-halo-rim-ink` still in TsHalo; inverse face re-declaring `--ts-ink`/`--ts-ink-2` (Surfaces.uss:37); SearchUiRules 2.
3. **Look defects against decisions in force:**
   - Recorder / guide-panel veil: no blur (developer, 29 Dec: «sobre blur, não vale a pena porque sai mais caro no Unity»; use the veil token / smooth gradient).
   - demo_pagebars pinned bar cuts rows with a hard edge; topbarspage scrolled row peeks under the title → top bar decision 3d (bar at 90 % to the end of title and path, short fading tail, page text never under bar text).
   - R4 residue: Playful hand frame line shows through the held mic; avatar cut at the top in the Tap state.
4. **Prints to re-take:** card hero (Half) and Hello after the hero role, in the 4 looks; the touched pages.
5. **round_check green** (owed baseline lines, stray comments, context.md, links).
Carried reds from earlier rounds stay with their rounds (ComponentKitView, CardStoryGallery tall preview, GlassSeen, OneGlassCensus → U-ONE-SURFACE; LivePanel; MediaGallery order button) — listed in the report, not fixed here.
Out of this round: On tap demo built from LivingRoom place data (later demo round).

### Baselines kept (Close 2)
Baseline: kept TileStories/Assets/Framework/AppShell/Runtime/Main/Main.uss — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS.
Baseline: kept TileStories/Assets/Framework/AppShell/Runtime/Notices/Notices.uss — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS.
Baseline: kept TileStories/Assets/Framework/AppShell/Runtime/Onboarding/Screen/Camera.uss — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS; off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/AppShell/Runtime/Onboarding/Screen/Choose.uss — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS.
Baseline: kept TileStories/Assets/Framework/AppShell/Runtime/Onboarding/Screen/EntryPageView.cs — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS; off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/AppShell/Runtime/Onboarding/Screen/EntryPreview.cs — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS.
Baseline: kept TileStories/Assets/Framework/AppShell/Tests/PlayMode/AppPathSceneTests.cs — print taken by hand in the test moves to the one print path in U-TOOLS-REALPRINT.
Baseline: kept TileStories/Assets/Framework/AppShell/Tests/PlayMode/LivePanelViewTests.cs — print taken by hand in the test moves to the one print path in U-TOOLS-REALPRINT.
Baseline: kept TileStories/Assets/Framework/AppShell/Tests/PlayMode/MediaEntriesSceneTests.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Blocks/Media/Media.uss — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS; off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Elements/Components.uss — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS; off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Elements/ComposedBlockView.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/CardParts.uss — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS.
Baseline: kept TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/PoiCard.uss — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS; off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanel.uss — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS.
Baseline: kept TileStories/Assets/Framework/Guide/Runtime/Ask/Screen/GuidePanelView.cs — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS.
Baseline: kept TileStories/Assets/Framework/Guide/Runtime/Mascot/Screen/AzuOnCardView.cs — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS; off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Guide/Runtime/Mascot/Screen/GuideCapsule.cs — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS.
Baseline: kept TileStories/Assets/Framework/Guide/Runtime/Tour/Screen/TourCaption.cs — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS.
Baseline: kept TileStories/Assets/Framework/Guide/Runtime/Tour/Screen/TourCaption.uss — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS.
Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/MediaGalleryPage.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/Pieces/ModelPiece.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Media/Runtime/Page/Pieces/PanoramaPiece.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGallery.uss — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Dev/ComponentGallery/Options/ComponentGalleryOptions.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/TsPlaceFloat.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/AvatarBadgeRule.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/EdgeIndicatorView.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/HelperBeacon.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/TsHelperArrow.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/TsHelperFigure.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/SubRowView.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/DemoHandRule.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/ShowFrameRule.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoHand.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/SurfaceRule.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsWash.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceRecorder.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/ReadAlongBandRule.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss — the hand face alias goes with the one surface in U-ONE-SURFACE; off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Effects/Celebrate/CelebrateEffect.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Path/PathLineView.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Path/PathListView.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Services/Tests/EditMode/ThemeTokenGuardTests.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/GlobalSkinGuardTests.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
Baseline: kept TileStories/Assets/Framework/Wall/Runtime/Session/Screen/ArStatus.uss — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS.
Baseline: kept TileStories/Assets/Framework/WallTime/Runtime/Control/Screen/TimeControl.uss — domain look lines (USS block, UI class, client look) move to kit skeletons in U-KIT-SKELETONS.
Baseline: kept TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsVeil.cs — off-prefix token names move to level names kit-wide in U-THEME-RENAME (_app-tab.md plan row).
