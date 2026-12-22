# U-MD-A-BUILD · plan (Size M; built without waiting, the Architect reviews as it goes)
Read: `__AI_worker.md`, round file, `context.md` (L0, L1 Media, kit card, app-tab rules, L2 cards), `kit.md` (L5/L4/L2 rows), skill page-build, visual-check; `_media.md` §1–5; mockups md-01, filtros, timeline, md-02, md-28 + unity md-01..05; U-KIT-SCAN `domains.md` C4/C5. Owners missing from the pack: `TsDivider` (L2, for M2), `TsIllustration` (C4), `MediaPagePrints` + `MediaGallerySceneTests` (prints), `tools/round_check.py` (feature_check hook) → none blocks.

## Steps (exists / none found)
1. **M1 Undated lane** — exists: `Media/Runtime/Rules/TimelineLanesRule.cs` (extend: a last lane `StopId = ""` with the records `MediaWhenRule.Date == ""`, only when some exist and at least one dated lane exists). `MediaTimelineView`: the Undated lane has no stop (index -1) → never writes the clock; word `md_tl_undated` (Media.words.json). Test: replace `AnUndatedRecord_IsInNoLane` by `UndatedRecords_AreALastUndatedLane_OnlyWhenSomeExist`.
2. **M2 rule line** — exists: kit `TsPeriodHead` (L4). Add part `Rule` = kit `TsDivider` (L2), grows to the end; no look line outside the kit's Timeline.uss. Page code unchanged.
3. **C4** — exists: kit `TsEmptyState` (L4) + `TsIllustration`. TsEmptyState gets an `Art` kind option (azulejo default, effect, camera-off, none) and brings its own illustration; the gallery stops adding one.
4. **C5 skeleton** — none found: `ctx.py --find "scroll page"`, `"page scroller skeleton"`; grep `TsScroll + TsTopBar Pinned + TsDots`. Compose L5 `TsScrollPage` in `Ui/Components/Page/` from the largest parts: TsScroll (the page) + pinned TsTopBar (hidden until pinned) + TsVeil + TsDots (density, hidden) as one root; «Level 5» header; demo row in ComponentGallery Pages; regenerate kit.md. `MediaGalleryPage` builds on it (keeps its fields as aliases to the skeleton's parts so tests stay). EntryPageView/ExploreView (C5's other callers): out of Paths → report line.
5. **Q1/Q4/Q6/Q8** — check on prints: Q6 «Roomy» none found in code (done); Q1 open panel wears `--ts-cmp-filters-body` (glass face, n1) — check no second surface; Q4 segmented compact Playful no hand stroke — check print; Q8 grabber on the large dock print, missing → TsSheet (kit) fix.
6. **M3 demo data** — the prints' set (test fixture `WithTheMockupKinds`) gets a first tall video + one audio + dates on some records (timeline), in the test, not in shipped data.
7. **Prints** — `MediaGallerySceneTests.Prints_BlockA` (Explicit): gallery, filters, filters with 2nd line open, timeline (with Undated), dock 440, dock low, 4 looks → sheet `blockA_sheet.jpg` (mockup | PL PD PlL PlD) by a round sheet script.
8. **tools/feature_check.py** `<domain> [§a-b]`: reads `_<d>.md` sections' features tables; every ✓ row's proof names a test (exists in code + passed in the newest results XML of TestEvidence) or a print file that exists; planted ✓ with a missing test → red (self-test `--selftest`). round_check runs it for the round's sections (`run:` row already does).
9. **Doc** — `_media.md` §1–5 in the section format; all ✓ with proofs; merged §1–5 lines removed from `arquivo/*` and `_todo.md` (only §1–5 lines; `_todo.md` holds non-§1–13 items → kept, question).
10. Tests: TimelineLanesRuleTests, MediaKitRowsTests, KitUseGuardTests (EditMode); MediaGallerySceneTests, MediaTimelineSceneTests (PlayMode, non-Explicit + the prints).

## page-build checklist (gallery page)
| # | line | status |
|---|---|---|
| 1 | kit parts + tokens only, no labels | done here (skeleton + TsEmptyState art); kit_lint |
| 2 | motion/sound/haptic from the kit | done by the parts (TsSegmented, TsField, TsSheet motion); enter motion = U-KIT-MOTION rounds (out) |
| 3 | router Visit/PageReturned | exists (AppMediaHost / MediaService page stack; gallery = the card's page slot) — n/a new |
| 4 | rules pure | done here (TimelineLanesRule) |
| 5 | Editor rows | exists: 1.2.9 Gallery 12 rows × App + Wall; MediaKitRowsTests; nothing new to edit (Undated lane has no author choice) |
| 6 | data | n/a: no new author data; demo dates live in the print fixture |
| 7 | settings | `MediaState.ColumnsPinned` → U-SETTINGS (named in §1) |
| 8 | proof | 4-look prints + LayoutFit (`TheGallery_NoClipNoOverlap`), OneGlass/Composition via MediaPagePrints.Shot |

## Questions (recommendation taken)
- Q-a: mockup timeline shows unlit period keys as plain bold text (only the lit one framed); Unity frames all. Rec: keep (not in the pack); ask.
- Q-b: `_todo.md` is not §1–5 content; Rec: keep it, remove nothing.

## Built (as planned; differences)
- Step 4: no kit demo row for TsScrollPage (the demo pages live in Services/Dev, outside the round's Paths); kit tests in KitFormsTests instead.
- Step 9: `arquivo/decisions.md` kept (the MD-NNN registry the §1–5 tables cite); `media_plano_longo.md` already holds no §1–5 screen; `_todo.md` holds no §1–5 line → kept.
- Extra: TimelineClockRule.LaneAt skips a -1 lane (else the Undated lane would always be «the wall's»); comment/header checks forced short header line 1 in 13 touched files.
