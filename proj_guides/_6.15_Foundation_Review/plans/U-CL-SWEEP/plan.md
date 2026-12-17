# U-CL SWEEP · plan sheet · the V8 glass on every real page + the final kit index (AT-240/241)
Worker 17 Dec. Plan gate: nothing is built before the go. Paths: `D` = `../../../_4.2_TileStories_Lab/design_review/`, `K` = `TileStories/Assets/Framework/Services/Runtime/Ui/Components/`.

## The reference (the only look reference)
Decided V8 (`design_examples/glass_panels/v8_final_DECIDED.jpg`, AT-238/239/240):
![V8 decided](../../../design_examples/glass_panels/v8_final_DECIDED.jpg)
Accepted in Unity (AT-241, sizes stay): the DemoV8 sheets, one per look. These four Unity crops are the per-look reference every page is held against (panel, level-2 card, button row, disc, CTA disc, main/secondary/back buttons):
![Pl](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/v8_unity_premium_light.jpg)
![Pd](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/v8_unity_premium_dark.jpg)
![Yl](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/v8_unity_playful_light.jpg)
![Yd](../../../_4.2_TileStories_Lab/design_review/at1/u_cl/v8_unity_playful_dark.jpg)

## Base (what exists, checked on disk)
- **The V8 mechanism is global already** (b659079): `K/Surfaces/TsSurface.Wear` adds a `TsVolume`; `TsVolume` gives its parent one `TsGlint`; kinds are chosen in kit USS by `--vol` (`Surfaces.uss:81-89` glass/stage/plate/solid/nested; `Buttons.uss:315-331` control/raised/world; `Chips.uss`, `Controls.uss`, `Fields.uss`, `Nav.uss:96-151`, `Page.uss:147-148,306`, `Talk.uss:146`). Theme kinds with all 4 looks: glass, solid, nested, control, world, topbar-glow; raised/well/picture/chosen only 2 rows; `commands-item`, `commands-all`, `stage` read no own token (stage rides `glass`). Glint tokens `--ts-glint-*` ×4.
- **So a piece is on V8 iff** it is a kit part whose kind reaches a V8 volume token; it is off V8 if it paints its own face/edge (domain USS background/border, PNG frame, a private `TsVolume`, a kind with no token).
- **Known off-kit today (guards):** `GlobalSkinGuardTests` 42 allowances + look-switch counts (Entry 16, PoiCard 7, Choose 6, GuidePanel 6, Navigation 4, Components 3, Camera 2, ArStatus/Explore/Media 1), owners A1-A12; `PanelGuardTests` 18 files (Camera, Choose, ArPopHost, card blocks, PoiCard, Navigation, OnTap.uss, WallPanel.uss). Notable: `OnTap.uss:12` sets `--vol:"picture"` locally and `Wall/OnTap/World/OnTapView.cs:255` adds its own `TsVolume` (A12).
- **Page drivers that exist (no new driving code needed for most pages):** `AppShell/Tests/PlayMode/DcScreensPrintsTests.Prints_Screens_Phone` ×4 (main/world + search + nav = dc-11, half/full card dc-01/02/13/15, guide panel dc-03, chat dc-04, recorder dc-05, Mini dc-06, offer dc-16); `MediaItemPageSceneTests.Prints_Screens_Phone` ×4; `MediaGallerySceneTests.Prints_Dock(look)`; `TopBarPrintsTests.Prints_C2Pages_Phone` (Explore); `FormatsSceneTests`, `St1PrintsSceneTests` (entry pages, Choose); `ArScreenSceneTests` (AR screen, its own capture); `Wall/OnTapSceneTests` (On tap, own capture); `Services/DemoPagesGalleryTests` (DemoSettings, DemoV8).
- **Not built:** a real Settings page (U-CL master §2.1 «Settings (not built)»; only the App-tab DemoSettings tree, AT-202, and `Ui/Packs/DownloadsView`). No kit index anywhere (`grep -ri "kit index|kit_index"`: only the §9 entry). No runtime surface census (searched: census, OffKit, LocalPaint, walkers of `resolvedStyle.backgroundColor` in TestKit: none).

## Feature search (queries, timeline)
Queries: decisions/*.md for `glass|vidro|volume|brilho|glint|reflex|V8|aro|rim` (app-tab 75, media 47, styles 40, detail-card 21, ontap 9, navbar 8, layouts 2, wall-panel 3, process 4, ar-screen 1, card 1); `git log --grep` V8/VOL/sweep/kit index; code `TsGlint|TsVolume|--vol:`; guards; print folders `at1/u_cl`, `at1/v8`, `design_examples/glass_panels`.
Timeline (newest wins, older details kept unless dropped):
- 04-05 Dec PR-27 notices never glass (solid ink); PR-28 dark less see-through, no Premium inside Playful.
- 07 Dec ST-53..57 V7l «linha com brilho» (light B, dark A), ≤ 4 layers (ST-56); WP-02/03 wall panel Premium edge; OT-24 On tap only kit parts.
- 08 Dec ST-84..89 one glass per role (bar/panel/sheet/stack), no part with own alpha; NB-57/59 search bar + nav glass volume, On tap panel picture volume (`--ts-picture-volume`).
- 09-12 Dec DC-10 card = Sheet glass; DC-99/155 recorder plates glass, live veil; MD-252/385/395 media/stage/tab glass roles (media .40/.48 on purpose more see-through).
- 15 Dec AT-136..141 one page frame; every page only kit blocks; glass less transparent, more glow.
- 16 Dec AT-203 Pd panel .94; AT-207 level-2 panel; AT-210..213 Playful line/glass by context; AT-216/217 neutral glow, gold only CTA/Guide.
- 17 Dec AT-222 one glass ladder; AT-224/232 panels B + nested kind; AT-233 flat faces; AT-234 volume from the edge; AT-235..239 V8 study; **AT-240 V8 decided; AT-241 accepted in Unity, sizes stay; next V9 (Guide/CTA/effects).**
Prints opened: `v8_final_DECIDED.jpg`, `v8_unity_premium_light.jpg` (+ the 3 others listed in the U-CL VOL sheets); the c3_p2/c4p2 real-page prints are the «before V8» row of the sweep.

## Per page (what «on V8» means there, and how it is proven)
The decided image for every page row = the V8 piece of the same kind above (no page mockup is re-decided). Each page: print ×4 looks (390×844, the existing driver) + the census list (below) + a sheet row `V8 piece crop | page ×4`.

| page | its glass pieces (kind expected) | driver | known off-V8 (owner) |
|---|---|---|---|
| Entry (Start, Hello, Consent, Privacy, Choose, Camera, Explore) | top bar discs (control), consent/choose panels (glass/solid), buttons (control) | Formats / St1 / TopBarPrints `e0-explore` | Entry.uss 16 look switches + icon paints (A1), Camera/Choose panels (A1), Explore cam row (A2) |
| Home / world | search bar (world), nav bar (glass/world), zoom discs (world), main guide panel (glass, Live) | DcScreens dc-11 | zoom chip opacity? (census) |
| AR status | AR panel (glass), head badge, rows | ArScreenSceneTests | head badge paint, ArPopHost panel (A2) |
| On tap | world card (picture volume), discs, Sub-row | OnTapSceneTests | `--vol:"picture"` local + OnTapView own TsVolume (A12; **OnTapView = paused C8 file: listed, not touched**) |
| Card (half, full, nav bar, Mini, offer) | sheet (solid/sheet glass), sections (glass), blocks (raised/solid), nav bar, CTA | DcScreens dc-01/02/06/13/15/16 | PoiCard/Navigation/CardParts/Components/blocks (A6-A11) |
| Media item + gallery | plate/stage (glass), command rows (`commands-*`: no token), panel (glass), dock (sheet), tiles | MediaItemPage ×4, MediaGallery `Prints_Dock` | `commands-item/-all` kinds without a V8 token (owner C6 p2, AT-226), MediaPage info rows (A4) |
| Guide panel (+ chat, recorder) | Live panel (glass + TsLight cloud), chips (raised), ask field (raised), recorder plates (glass) | DcScreens dc-03/04/05 | GuidePanel bubbles/ask field (A3); the Live surface itself = V9 (out) |
| Settings | DemoSettings tree (panels, rows, switch, segmented, Sub-row) + Downloads | DemoPagesGalleryTests | real page not built → U-ST1 (listed) |

## Steps
1. **Census (new, dev/test only):** `TestKit/PlayMode/SurfaceCensus.cs` (one static, pure walk over a panel root): every visible box (face alpha > 0.05 or a border, area ≥ 300 pt²) → `kit-V8` (a `TsVolume` child whose kind has layers, + its `TsGlint`) · `kit-no-volume-by-design` (text, icon, notice ink PR-27, media picture, media glass role MD-385) · `off` (anything else) with its classes, the USS rule that paints it (`GlobalSkinGuardSpec` lookup by class) and the owner round from the guard allowances. Writes `TestEvidence/U-CL/sweep/<page>_<look>.tsv`. Called from one new Explicit fixture `AppShell/Tests/PlayMode/V8SweepPrintsTests` that reuses the drivers above (their public steps, no copy) and prints each page ×4 into `TestEvidence/U-CL/sweep/`. Settings/DemoV8 via the gallery scene in the same fixture file.
2. **Sheets:** `plans/U-CL-SWEEP/sweep_sheets.py` (pattern of `U-CL-VOL/v8_sheets.py`): one sheet per page, `V8 crop | Pl | Pd | Yl | Yd`, ≤ 1600 px wide, numbered census lines under it → `D/at1/u_cl/sweep_<page>.jpg`; plus one `off_list.md` (page · piece · file:selector · why off · owner round · fixed here?).
3. **Fix at the App-tab owner (rule 8), only what the census proves and only in kit files:** expected candidates: (a) `commands-item/-all` and `stage` kinds read the glass V8 tokens (kit USS/theme rows; AT-226 C6 p2 values untouched → if C6 owns the look, listed only); (b) `raised/well/chosen` rows missing in 2 looks get the V8 control/nested values where V8 decided that piece; (c) any kit part found without `TsSurface.Wear`/volume. Domain-local paint is **not** fixed here: it stays with its A-round owner, listed (rule 8 says the owner fixes it; the A rounds are queued). Never touched: SubRowView, KitOptions, ComponentGallery*Pages, DemoPagesGalleryTests C8 methods, OnTapView, and the other uncommitted files in the tree (AppDesignHost, CardMenuOverlay, GalleryFilterBar, TsLight, PoiEditor tests).
4. **Kit index** `proj_guides/domains/app-tab/_kit_index.md`: one row per kit part in `K/` (~70: Buttons, Chips, Controls, Fields, Icons, Lists, Media, Messages, Mini, Nav, Page, Show, Surfaces, Talk, Timeline, Type, Edge, Balloon + Effects Comet/Celebrate): name · file · App-tab demo page (`ComponentGallery*` page that shows it; «none» flagged) · decision IDs (grep of the part's names in decisions/*.md, newest first) · its V8 print (crop from the DemoV8 sheets or from a new ×4 capture of the gallery pages `GlobalsGalleryTests.Prints_EveryPage`, `crops/<part>.jpg`) · «use this, never a copy». Draft from a script (`kit_index.py`: header lines + greps), then every row checked by hand and every crop opened. Grouped as U-CL master §1 (page, bars, buttons, rows, progress, surfaces, elements, fields, effects).
5. **Re-print after fixes** the pages a fix touched (before | after ×4), recheck the census (off count down, no new off).

## Tests (TEST PLAN: prints ×4 + GlobalSkinGuard; runs per `40` §4)
- GlobalSkinGuardTests, PanelGuardTests, ThemeTokenGuardTests, ThemeUssStaleTests (any theme row), ComponentKitViewTests + the fixtures a grep for each fixed kind finds; the census helper gets one EditMode test on a built tree (a planted local-painted box → `off`, a `TsSurface.Wear` box → `kit-V8`; seen red once). Explicit print walks run alone. Watcher method, nudge count 0. No CORE/FULL.

## Checklist (every ID → where)
| ID | what it says | where in the plan + image |
|---|---|---|
| AT-241 | V8 accepted; sizes stay; next V9 | reference = the 4 Unity sheets; sizes never changed; Guide/CTA look out (V9) |
| AT-240 | V8 decided; every page follows the tokens | the whole sweep · V8 decided image |
| AT-239 | Pl no point stars; Pd .74; Yl glints on hand line; Yd .78 | census `TsGlint` per look; sheets per look · Unity sheets |
| AT-238 | values + contrast per look | page sheets judged against the 4 Unity sheets; contrast spot check on the worst glass page per look |
| AT-237 / AT-236 / AT-235 | shine incl. buttons; glints; glass style reference | census counts glint on panels/discs/buttons · V8 image |
| AT-234 / AT-233 | volume from the edge; flat faces | census kind check; flat-face read on the sheets |
| AT-232 / AT-224 / AT-207 / AT-203 | panels, nested kind, Pd .94→.74 | census kinds glass/nested on Card, Media, Guide, Settings |
| AT-222 | one glass ladder (plate = panel) | census: plate kind reads the panel row (Media item title plate) |
| AT-223 / AT-230 | controls relief | control kind on discs/buttons in every page |
| AT-216 / AT-217 | neutral world glow; gold only CTA/Guide | Home/world row; census flags any gold edge outside CTA/Guide |
| AT-210..213 | Playful hand line; glass by context (over-content firm) | Playful columns of every sheet; over-content class on card/gallery |
| AT-136 | every page only kit blocks; guard | the off list + guard allowances re-checked |
| AT-137 | Playful line hand-drawn everywhere | Playful columns |
| AT-138 | Playful dark palette | out (palette, AT-221); prints only |
| AT-139 | glass less transparent, text contrast | contrast spot check step 1 |
| AT-140 | top bar / nav gradient + glass buttons | Entry/Home/Card/Media rows |
| AT-141 | early picks | superseded by AT-224/240 (kept as history) |
| ST-53..57, ST-84..89 | V7l line; one glass per role | superseded in values by AT-238; role ladder kept → census uses roles |
| NB-57 / NB-59 | bars and On tap picture volume | Home row; On tap row (A12, not touched) |
| PR-27 | notices never glass | census class `kit-no-volume-by-design`; conflict check with `Surfaces.uss:84` toast glass (q3) |
| DC-10 / DC-99 / DC-155 | card sheet glass; recorder plates glass; live veil | Card and Guide rows |
| MD-252 / MD-385 / MD-395 | media/stage/tab glass roles, more see-through | Media row, `by design` class |
| OT-24 / WP-02 / WP-03 / AR-14 | On tap kit parts; wall panel edge; AR panel | On tap, AR rows |

## Five answers
1. **Replaces / sits beside:** nothing replaced; the census and sweep fixture are new test-only parts; kit fixes migrate kinds to V8 tokens at the owner; domain paints stay with their A-round owner (listed, not merged); the kit index is new (U-CL master §1 stays the target-kit plan, the index is the built state).
2. **Ambiguous (recommendation taken):** (q1) «Settings» has no real page → print DemoSettings (the real tree, AT-202) + Downloads, row «not built → U-ST1». (q2) «fixed at the owner» vs domain paint: domain-local paint is not moved in this round (that is the A-rounds' job and touches many domain files); only kit-owner gaps are fixed here; everything else listed with its owner. (q3) PR-27 «notices never glass» vs the toast's glass volume (`Surfaces.uss:84`): report only, no change (toast ≠ system notice; Architect decides). (q4) Guide Live panel: V8 applies to its glass/edge; the cloud and comet are V9 (out).
3. **First thing the developer sees:** 8 page sheets (`sweep_<page>.jpg`, V8 crop beside the page ×4), the off list, and the kit index with a print per component.
4. **Not testable:** «looks like V8» beyond the census kinds — the sheets prove it by eye.
5. **Missing:** a real Settings page; V8 tokens for `commands-*` and `stage` kinds (owner question: C6 p2); the On tap fix sits in a paused C8 file; the uncommitted non-C8 changes in the tree (AppDesignHost, CardMenuOverlay, GalleryFilterBar, TsLight, ~50 PoiEditor tests) have no named owner — I will not touch or print through them knowingly; the Architect should confirm whose they are before my Unity runs compile them.
