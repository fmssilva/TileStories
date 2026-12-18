# U-CL PROPAGATE · plan sheet · every client page on the kit, 4 looks (AT-259 as changed by AT-260)
Worker, 18 Dec (night). Plan gate: nothing saved under `Assets/`, compiled or run before the GO (Unity busy with FULL).
`D` = `../../../_4.2_TileStories_Lab/design_review/` · `F` = `TileStories/Assets/Framework/` · `K` = `F/Services/Runtime/Ui/Components/`.

## 0. The rule this round builds by (AT-260, night plan §5)
- A page keeps its structure and function. Its local looks are swapped for kit parts and global tokens, one for one. Nothing else changes.
- There is no per-page tuning. A page that looks wrong is fixed at its token or kit part, so every page gains (rule 8).
- Sizes are my call, through global tokens. The mockups are the look language, not a pixel target.
- **Local look** = any look property set by a domain file:
  - in USS: colour, background, border colour or width, radius, opacity, font size, style or definition, text outline or shadow, `--vol`, `--hand-*`, and any `.ts-style-*` / `.ts-mode-*` / `.ts-voice-*` switch;
  - in C#: a G-C / G-P / G-H / G-L hit of `KitUseGuardSpec`.
  - This holds even when the value is a `var(--ts-*)`: the page is then re-making a kit role.
  - Layout (position, margin, padding, flex, size) is not a look.
- **Base** = the kit at HEAD 872a8fc (V12 cycle 3). Uncommitted files in the tree:
  - `CardMenuOverlay.cs` and ~50 PoiEditor tests differ by line endings only (no content). I leave them untouched;
  - `TileStories.slnx` is IDE noise;
  - `Apps/Panorama/Content` belongs to the developer.

## 1. Swap map: local look → kit owner (one home each; "existing" = found on disk)
| # | local look found | swapped for (owner) | existing |
|---|---|---|---|
| M1 | a label's font-size / weight / colour / letter-spacing; a raw `new Label` (G-L) | `TsText` role + tone + weight (`K/Type/TsText.cs`, `Type.uss`; roles display…key, `Ons` scrim/picture) | yes |
| M2 | a box's background / border / radius (census `off`) | `TsSurface.Wear(kind)`: glass · nested · solid · well · raised · plate · stack; or the matching part (`TsChip`, `TsListRow`, `TsBadge`, `TsTextPanel`, `TsStatusRow`) | yes |
| M3 | dots, pills, progress lines (marks allow-list) | `TsDots`, `TsStatusDot`, `TsBadge`, `TsProgress`, `TsDivider` | yes |
| M4 | `--current/--on/--lit` paint (state allow-list) | the part's own state (`Selected`, `Chosen`, `TsProgress` segments) | yes |
| M5 | look switches in domain USS (LookSwitches 38) | a Theme row per look read by the kit part (`Theme.default.asset` → generated USS; Unity-ahead name + AT line) | yes |
| M6 | C# looks: `style.color =` etc. (G-C 99), painters (G-P 6), own heads (G-H 28) | `KitPaint` (data colours such as a category colour), `TsTopBar`, `TsVolume`/`TsGlint`/`TsRoughFrame`; motion opacity stays (behaviour), named one by one | yes |
| M7 | literal values in domain USS (129) | the existing token, else a new named token (Unity-ahead + AT line) | yes |
| M8 | domain token layers: `CardTokens.uss` 100, `ElementTokens.uss` 44, `OnTap.uss` 5, `SearchUI.uss` 7 | colour/look definitions → Theme; size/layout definitions stay (AT-260 (2): sizes through tokens), each named | yes |

Missing kit part (rule 8) → added to the kit first, with an App-tab demo cell, then swapped in. Candidates seen in the code: pull-quote rule, swatch chip, poll/knowledge option row, chapter row, quick-facts cell. Each one is checked first against `TsListRow`, `TsChip`, `TsTextPanel` and `TsStatusRow`, which may already fit.

## 2. Kit defects fixed at the owner on the way (only parts a client wears)
Their sources are `plans/U-CL-V12/review_GA2.md` and AT-257.
| # | defect | owner |
|---|---|---|
| K1 | **Playful all round (AT-257):** rim + lower lip + closed hand line + glint A on control · field · chip · bar · disc kinds (D5, D29, D38, D40, D41, D48, N5, N7); nested parts get the light nested weight, not heavy navy (D53, D61, N13) | Playful volume/hand/glint rows in Theme, `VolumeRule`, `TsGlint`, `TsRoughFrame` |
| K2 | **Contrast:** Guide bar label (N8: 1.8:1 yl, 3.6:1 pl) ≥ 7:1; Explore/You labels (D39); edges < 3:1 where the mock is higher (D68: pl main bar top, text panel, card bar bottom, item bar, notice bottom) | nav label ink tokens; rim/drop tokens |
| K3 | **Clipping and overlap:** Playful filter-panel clip box (N1); «Then & no» clipped (D14); item title ellipsis in Playful (D25); choice card wrap and overlap (D51, N10); item bar at the frame foot (N16); ribbon tails cut (D65); clipped glint (N11) | `SubRowView` viewport, kind label width, `TsCommandRows` / item head, `TsChoice`, `FullBalloonView`, `TsGlint` |
| K4 | **Regressions:** Premium dark nested near-black (N2); era-key glint + olive tracks (N3, D11); Premium dark lit-disc halo (N6); Playful eyebrow serif (N9); grab handle (D31); accent row glyphs (D46); invisible switch off-track (D47); notice light line solid (D32); AR status dot missing (D34); balloon glyph map (N12 glyphs only) | Theme rows, `Nav.uss`, `TsSheet`, `Controls.uss`, `TsNotice`, `UiIcons` glyph map |
| out | pixel offsets (D4, D7, D9, D20, D36, D44, D52, D55 positions, D60, N4, N14, N17), unless they read wrong on a client page; world parts no client uses (parts 2-7, big place balloon, balloon shape/strings D62-D64/D66, Azu on the wall D35/D67) | AT-260 (2), §5 |

## 3. Groups: pages, drivers, census baseline, local-look table
- **Census baseline:** the newest census on disk is `TestEvidence/U-CL/sweep/after/*.tsv` (17 Dec 14:30, pre-V12). It is stale, so step S0 re-runs it before any change. Below, "off" = boxes per look, then the off boxes named.
- **Local looks:** from my scan of the domain USS. Columns: type · box · opacity · look switches · literals (totals in §1), plus the C# guard counts from `KitUseAllowances` and `GlobalSkinGuardTests`.

### G1 · Media (gallery, timeline, filters, item, dock)
![V12d media 2 levels](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_media.jpg) ![V12d item](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_item.jpg) ![Unity kit Media1](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Media1.jpg) ![Unity kit Item](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Item.jpg)
- **Pages:** gallery (in the card) · dock over the wall · filters open (2 levels) · Timeline view md-11 (+1755) · item page (picture, video, audio, 3D, 360, time) · Best of.
- **Drivers:** `V8SweepPrintsTests.Sweep_Media` (gallery, item) · `MediaGallerySceneTests.Prints_Dock`, `Prints_Filters` · `MediaTimelineSceneTests.Prints_Timeline` · `MediaItemPreviewSceneTests.Prints_3D_Phone`, `Prints_360_Phone` · `MediaItemTimeSceneTests.Prints_Screens_Phone` · `MediaBestOfPrintsTests.Prints_BestOf_AndWow`.
- **Census (17 Dec):**
  - gallery: 2 off (the `poi-card` / `poi-card__page-slot` hosts, A6) + 15 kit-flat (media tiles, discs);
  - item: 0 off.
- **Local looks:**
  - `Media/Runtime/Page/MediaPage.uss`: type 13 · box 9 · literal 1;
  - `MediaGallery.uss`: opacity 1;
  - C#: G-C 12 (`MediaItemPanel` 2, Pieces/* 10), G-L 3, G-H 4, G-P 1 (`MiniPlanView`);
  - GlobalSkinGuard: `md-panel__info > .ts-icon`, `.md-panel__line--lit` (A4).
- **Fixtures:** `MediaGallerySceneTests`, `MediaItemPageSceneTests`, `MediaItemTimeSceneTests`, `MediaItemPreviewSceneTests`, `MediaTimelineSceneTests`, `MediaEntriesSceneTests`, `DockSheetSceneTests`.

### G2 · World / card / On tap (home, search, Through time, nav bars, card half/full + every block, path page, On tap)
![V12d bars](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_bars.jpg) ![V12d On tap](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_ontap.jpg) ![V12d cards](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_cards.jpg) ![Unity kit Home bar](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12HomeBar.jpg) ![Unity kit Card bar](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12CardBar.jpg)
- **Pages:** home (search bar, nav bar, zoom, Through time, main Guide panel) · search results · card Half / Full / scrolled body (all blocks of the demo wall) · card nav bar · sections · Stories timeline · path page · On tap (panel + Playful balloons).
- **Drivers:** `V8SweepPrintsTests.Sweep_World`, `Sweep_Card` · `DcScreensPrintsTests.Prints_Screens_Phone` (dc-01/02/11/13/14/15/17) · `CardBodyPrintsSceneTests.Prints_Body_Phone_FourLooks` · `CardTimelinePrintsSceneTests.Prints_StoriesTimeline` · `TopBarPrintsTests.Prints_K5Path` · `St1PrintsSceneTests` (main, search) · `ArScreenSceneTests` (ontap, edge).
  - **New:** one Explicit walk over the card block gallery (every block kind ×4). It reuses `CardGalleryTests`' open step; no copy.
- **Census (17 Dec):**
  - home 1 off (`ts-time-entry`, A13);
  - On tap 1 off (A13);
  - card half 3 off (`poi-card`, `poi-card__stack`, `card-hero__frame`: A6/A10);
  - card full 5 off (+ `card-facts__cell`, A9).
  - The body below the fold was never censused (new walk).
- **Local looks (the bulk of the round):**
  - Card USS: `Blocks/Media/Media.uss` 80·100·0·1·12 · `Navigation/Screen/Navigation.uss` 55·74·2·4·16 · `Blocks/About/About.uss` 63·54·2·0·18 · `Elements/Components.uss` 66·39·0·3·18 · `Blocks/Play/Play.uss` 49·41·0·0·9 · `Sheet/Screen/PoiCard.uss` 13·69·3·5·7 · `Blocks/Stories/Stories.uss` 34·32·0·0·7 · `Blocks/Visit/Visit.uss` 23·27·0·0·3 · `Sheet/Screen/CardParts.uss` 18·15·0·0·3 · `Blocks/Ar/Ar.uss` 15·9 · `Blocks/Guides/Guides.uss` 11·10 · `Blocks/Meta/Meta.uss` 8·8 · `Blocks/Community/Community.uss` 6·0;
  - token layers: `CardTokens.uss` (100 defs), `ElementTokens.uss` (44 defs);
  - others: `Apps/LivingRoom/.../SizeComparison.uss` 4·7 · `Find/.../SearchUI.uss` 10·11·literal 20 · `WallTime/.../TimeControl.uss` 13·23·1·0·5 · `Wall/OnTap/World/OnTap.uss` 5·13·literal 11 · `Wall/Panel/World/WallPanel.uss` 1·1 · `Services/Runtime/Ui/Path/Path.uss` 5·19.
  - C#:
    - Card: G-L 129, G-C 64, G-H 15;
    - Find: G-C 7, G-H 2;
    - Wall: G-C 5, G-P 1, G-H 2 (`OnTapView` own `TsVolume`, A12);
    - WallTime: G-L 2.
  - Guard allow-lists:
    - GlobalSkinGuard: 31 paint/state lines (A6-A12);
    - LookSwitches: PoiCard 7, Navigation 4, Components 3, Media 1;
    - marks: 6;
    - grounds: `.card-takeover`;
    - PanelGuard: 13 Card/Wall files.
- **Fixtures:**
  - `CardGalleryTests` (all partials) + `CardGalleryChecks` and the `PoiCard*SceneTests` set;
  - `CardFlowSceneTests`, `MainScreenSceneTests`, `AppPathSceneTests`, `ShowPathSceneTests`;
  - `OnTapSceneTests`, `OnTapFlowTests`, `FullBalloonSceneTests`, `WallPanelSceneTests`;
  - `SearchSceneTests`, `TimeControlSceneTests`, `TsFieldNavBarTests`.

### G3 · Guide (card panel, chat, offer, recorder, Mini)
![V11 card](../../../_4.2_TileStories_Lab/design_review/at1/v11/v11_card.jpg) ![V11 chat](../../../_4.2_TileStories_Lab/design_review/at1/v11/v11_chat.jpg) ![V11 CTA](../../../_4.2_TileStories_Lab/design_review/at1/v11/v11_cta.jpg) ![Unity kit V11 card](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV11Card.jpg)
- **Pages:** dc-03 panel at rest · dc-04 chat over the wall · dc-05 recorder · dc-06 Mini · dc-07 reading · dc-16 offer · main-screen Guide panel.
- **Drivers:** `DcScreensPrintsTests.Prints_Screens_Phone` ×4 · `St1PrintsSceneTests` (guidepanel, guide_mini) · `LivePanelViewTests.Prints_LivePanels`.
- **Census (17 Dec):** guide_panel 3 off. These are the card hosts (A6/A10), not Guide parts.
- **Local looks:**
  - `Guide/.../GuidePanel.uss` type 3 · `GuideStrip.uss` type 3 · `Mascots.uss` box 4 (`background-image` = the mascot pictures, by design);
  - C#: G-C 5 (`AzuOnCardView` 3, `MascotJumpView` 2), G-P 4, G-H 2, G-L 1 (`GuideCardStrip`);
  - GlobalSkinGuard: 4 lines (ask field size, offer bubble ink, A3).
- **Fixtures:** `LivePanelViewTests`, `GuidePanelPlacesTests`, `GuideShowSceneTests`, `CardAskOfferSceneTests`, `MiniSceneTests`, `OneAzuSceneTests`, `AzuOnCardSceneTests`, `ReadAlongSceneTests`, `TsVoiceRecorderViewTests`, `GuideTourSceneTests`.

### G4 · Settings + You (DemoSettings tree + Downloads)
![V12d controls](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_controls.jpg) ![Unity kit Controls](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Controls.jpg) ![Unity kit Downloads](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Downloads.jpg)
- **Pages:** the App-tab DemoSettings tree (AT-202) · Downloads (`Ui/Packs/DownloadsView`) · the pack offer.
- No real Settings/You page is built; the Settings route opens the same tree. It is printed, not built (out: new features).
- **Drivers:** `V8SweepGalleryPrintsTests`, `DemoPagesGalleryTests` (settings_demo, settings_downloads) · `St1PrintsSceneTests` (settings) · `PackOfferSceneTests`.
- **Census (17 Dec):**
  - settings_demo: 5 off = the page column host (Explore/Entry selectors hit it via look switches) + the toggle input + the slider tracker/fill;
  - Downloads: 1 off.
- **Local looks:** `Ui/Packs/Packs.uss` type 2 · box 3; the column host's off comes from G5/G6 look switches.
- **Fixtures:** `DemoPagesGalleryTests`, `PackPanelSceneTests`, `PackOfferSceneTests`, `NetworkPanelSceneTests`.

### G5 · Onboarding / entry (Start, Consent, Choose, Hello, Camera, scan, Formats)
![V12d cards](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_cards.jpg) ![Unity kit Choose](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Choose.jpg) ![Unity kit Cards](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Cards.jpg)
- **Drivers:** `V8SweepPrintsTests.Sweep_Entry` · `St1PrintsSceneTests` (start…scan, `Prints_ChooseInTheFormats`) · `FormatsSceneTests.Prints_Formats`.
- **Census (17 Dec):**
  - start 2-4 off (`app-screens__ground`, Playful hills);
  - consent 7 (`entry-page__ic` ×6, `ts-time-entry`);
  - choose 3 (`chs-pv`, `chs-pv__card`, time);
  - hello 1-3;
  - camera 3 (`entry-page__body`, `cam-view`, time).
- **Local looks:**
  - `Onboarding/Screen/Entry.uss` 39·19·1·13·3 · `Camera.uss` 8·41·10·2·1 · `Choose.uss` 10·24·0·6·1;
  - C#: G-C 4 (`CameraPageView`, `EntryPreview`, `AppScreensHost` 2), G-H 2 (`ChooseView`);
  - allow-lists: GlobalSkinGuard 5 lines + LookSwitches Entry 16 / Choose 6 / Camera 2; marks `entry-page__dot`; PanelGuard Camera 2, Choose 2.
- **Fixtures:** `CameraFlowSceneTests`, `AppScreensSceneTests`, `FormatsSceneTests`, `St1PrintsSceneTests` (non-Explicit), `SystemNoticeDockSceneTests`.

### G6 · AR screen, Explore
![V12d alerts](../../../_4.2_TileStories_Lab/design_review/at1/v12/v12_final_alerts.jpg) ![Unity kit Alerts](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/DemoV12Alerts.jpg) ![Unity kit Explore](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/kit/Explore.jpg)
- **Pages:** AR status panel · AR notices · AR screen bar + edge small panel · Explore.
- **Drivers:** `V8SweepPrintsTests.Sweep_World` (arstatus, explore) · `ArScreenSceneTests` · `TopBarPrintsTests.Prints_C2Pages_Phone` · `St1PrintsSceneTests` (arpanel).
- **Census (17 Dec):**
  - arstatus 2 off (`ar-panel__head-badge`, time);
  - explore 2 off (`app-screens__ground`, time).
- **Local looks:**
  - `Explore/Screen/Explore.uss` 6·17·0·1·1 · `Session/Screen/ArStatus.uss` 3·5·0·1 · `Router/AppScreens.uss` box 1 (ground);
  - C#: G-C 2 (`ArPopHost`), G-H 2 (`ArStatusPanelView`);
  - allow-lists: GlobalSkinGuard 3 lines, LookSwitches Explore 1 / ArStatus 1, grounds `.app-screens__ground`, PanelGuard `ArPopHost`.
- **Fixtures:** `ArScreenSceneTests`, `WallArSessionSceneTests`, `MainScreenSceneTests`.

## 4. Steps (on the GO; one round, groups in order, no per-group gate)
- **S0 · Baseline.**
  - Preflight; RAM ≥ 4 GB.
  - Run every driver above with the census → `TestEvidence/U-CL/propagate/before/` (PNG + TSV + a `.tree` dump: element types and names, kit painter children skipped).
  - Run each group's fixtures once, so reds are attributed before I touch anything.
- **S1 · Proof tools (test-only).**
  - `V8SweepPrintsTests` gains the missing pages: card body scrolled, Media dock / filters / timeline, Guide chat / recorder / Mini / offer, path, Settings + Downloads, scan. They call the drivers' public steps; nothing is copied.
  - `SurfaceCensus` writes the `.tree` dump.
  - **One home:** `GlobalSkinGuardTests` gains `NoDomainSheet_CarriesALookProperty`, a per-file ratchet over the local-look definition in §0. It may only go down; the target is 0, except named by-design lines (mascot pictures, motion opacity, size tokens). It is turned red once with a planted literal colour.
  - `plans/U-CL-PROPAGATE/propagate_sheets.py` builds, per page: before | after ×4, plus the App-tab kit crop strip and contrast probes on text and edges (reusing `U-CL-SWEEP/label_contrast.py` and `U-CL-GUIDE/edge_sheets.py`), plus a tree diff.
- **S2 · Kit defects K1-K4 at their owners.**
  - The App-tab V12/V11 demo pages are re-printed (`KitV12GalleryTests.Prints_V12`, `GuideV11GalleryTests.Prints_V11`).
  - The no-clipping assertion of `KitV12GalleryTests` stays green.
- **S3-S8 · G1 → G6.** For each file of a group's table:
  - apply M1-M8;
  - compile, print ×4, census, view;
  - fix anything wrong at its owner;
  - run the group's fixtures;
  - take the lines off the allow-lists.
- **S9 · Final.**
  - Every page ×4 re-printed and every sheet viewed.
  - The floors measured (§5).
  - Guards green + planted red.
  - The report.

## 5. Floors = done (measured, night plan §5)
| floor | measure |
|---|---|
| text ≥ 4.5 (Guide main text + bar labels ≥ 7) | contrast probes on every page ×4 (sheet script) |
| edges ≥ 3:1 four sides, or equal to the mock | the edge measure on each kit part as worn on the page |
| no clipping / overlap | `KitV12GalleryTests` assertion green + a print check by eye on every client page |
| census 0 off; no look value in a domain page | TSV per page ×4 = 0 `off`; `NoDomainSheet_CarriesALookProperty` + GlobalSkinGuard / PanelGuard / KitUse allow-lists of client files = 0 or named by-design |
| guards green + planted red | GlobalSkinGuard, PanelGuard, KitUseGuard, UiKitGuard, ThemeTokenGuard, ThemeUssStale, VolumeRule, GlintRule, PlayfulOutlineGuard, PageTopGuard, WorldBarGuard, CommandRowsGuard, ControlGuard |
| page PlayMode fixtures green | the fixtures listed per group, real clicks; no new skip |
| structure unchanged | `.tree` before \| after: only kit swaps differ |

## 6. Checklist (ID → where in the plan + image)
| ID | what it says | where |
|---|---|---|
| AT-260 | structure/function kept; tokens not pixels; builder returns done; floors | §0, §4, §5 |
| AT-259 | night gates; G-B per group | §3 groups, §5 (G-B items 1-7; pixel items dropped by AT-260) |
| AT-258 | glints A; Playful chip face; nested line .60; plate 84 | K1; G3 images |
| AT-257 | Playful defined all round | K1 · every Playful column |
| AT-256 | V12 kit first, then clients | base = 872a8fc (§0) |
| AT-255 / AT-252..249 / AT-246 | V12d decided: well, alerts A, controls A, bars, filter hierarchy, cards | G1 / G2 / G4 / G5 / G6 images; K3, K4 |
| AT-253 | Playful dark accent sky | Theme as HEAD; Playful dark columns |
| AT-254 | glints soft, not points | K1 (glint A) |
| AT-247 / AT-245 / AT-244 / AT-242 | V11 Guide + CTA; 3 colours; chat flat | G3 images |
| AT-243 / AT-248 | commands on glass; nav body V8; eyebrow on tag plate | G1 item, G2 bars, G3 |
| AT-241 | sizes stay (disc 44, chevron 36, nested 88) | §0 sizes = my call via tokens; kept unless a page reads wrong |
| AT-240 / AT-239 / AT-238 / AT-237 / AT-236 / AT-235 | V8 glass | as HEAD; census kit-v8 |
| AT-234 / AT-233 / AT-232 / AT-224 / AT-223 / AT-230 | volume from the edge; flat faces; panels B; control relief | M2 kinds; K1 |
| AT-231 / AT-228 | Guide Live surface, no grain | G3 as HEAD |
| AT-229 | CTA hand line | K1 |
| AT-227 / AT-221 / AT-218 | palettes; no plum; gold not with navy | K4 (olive → token), Theme as HEAD |
| AT-226 / AT-225 / AT-220 / AT-219 | item rows D; sub-row D; period head B | G1 (filters, item, timeline) |
| AT-222 | one glass ladder | M2 |
| AT-217 | gold only CTA + Guide | census gold flag on every page; K2 |
| AT-136 | every page only kit blocks + top bar | the whole round (§1 swap map) |
| NB-57 / NB-59 / NB-99 / NB-101 | bar glass; picture volume; labels ≥ 7:1; −1 cradle | G2 bars; K2 (N8, D39); On tap `OnTapView` own TsVolume → kit (M6) |
| other NB-* | kept as is: structure/function (AT-260 (1)) | — |
| MD-385 / MD-395 / MD-252 | media/stage glass roles, more see-through by design | G1: census `by-design` |
| MD-481 / MD-649 / MD-650 / MD-702 | when block, sub-row, head, strip count | G1 kept; filters K3 |
| other MD-* | kept as is (structure/function) | — |
| OT-24 | On tap only kit parts | G2 On tap: `OnTap.uss` + `OnTapView` → kit (M2, M6, M8) |
| other OT-* | kept as is | — |
| LY2-34 / LY2-26..33 | raised actions; formats | G3 chat; G5 Formats prints |
| other LY2-* | kept as is | — |
| SE-* (ST1) | kept as is; Settings = DemoSettings tree | G4 |
| PR-27 | notices never glass | G6 notices = `TsNotice` solid plate |
| ST-84..89 | one glass per role | M2 kinds |
| AR-14..20 | AR status / notices | G6 |

## 7. Five answers
1. **What this replaces or sits beside:**
   - Domain look rules are deleted, and their elements wear kit parts (migrated).
   - Card-local look tokens move to Theme; size tokens stay (named).
   - Guard allow-lists shrink to 0 or to named by-design lines.
   - New: one guard test (a ratchet in GlobalSkinGuard), the census tree dump, the sheet script, and the card block walk.
2. **Ambiguous (my recommendation, taken):**
   - (a) **A `var(--ts-*)` in a domain sheet still counts as a local look** (§0). Swapping it for a TsText role is the "kit part" the brief asks for.
   - (b) **Card element size options** (`ElementTokens`, AT-49) are a function (an Editor option), so they stay as size tokens.
   - (c) **Motion opacity in C#** is behaviour, so it stays, named one by one.
   - (d) **Settings/You:** there is no real page, so only the DemoSettings tree is printed.
3. **The developer sees first:** per group, the page sheets before | after ×4 beside the kit crops, then the floors table.
4. **Not testable by a check:** "looks good" is judged by me on every sheet.
5. **Missing or at risk:**
   - **Size of the round.** G2 holds ~1,200 of the ~1,450 look lines (Card blocks). Most swaps are mechanical (M1/M2), but the card has ~40 block kinds.
   - Kit gaps for some blocks may need new kit parts (rule 8).
   - **Order inside G2:** blocks are taken by print frequency (About, Media, Stories, Visit, Play first).
