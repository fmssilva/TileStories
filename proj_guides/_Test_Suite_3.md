# Test Suite Review 3 -- is CORE only what is needed, and is there no unneeded test? (M2.0, AUDIT)

AUDIT only: no test run, Unity untouched (a builder owned it). Developer's question (2026-12-01): "have the old tests been cleaned and
filtered, so CORE holds only what is really needed and there is no unnecessary test?"

**Short answer.** Partly.
- Cleaned: the 160 old-navigation tests are deleted (Review 2 F1). The 198 PlayMode tests on looks M2.0 redesigns are quarantined. They are
  skipped, cost 0 s and wait for their rewrite.
- Not filtered: **CORE still tags 15 whole fixtures**, which breaks `40` §3 ("never slow classes or option matrices"). It costs 10.6 min for
  what 2.8 min proves.
- Not cleaned: 4 matrices still run axes that change nothing they assert. The biggest is the NavBar drag walk ×4 = 368 s. A finished
  measuring instrument still runs, and about 14 scene tests repeat gallery checks.
- The big lever was never pulled: **a fresh wall scene for every test** (2.1 s each, measured). Review 2 F9 and plan step T are both open.

## 1. Evidence (read only)
| source | what |
|---|---|
| scratchpad `m1/runs/part2_full_playmode_1.xml` | last FULL PlayMode, 2026-12-01 02:36: 1157 tests, 936 passed, 0 failed, 221 skipped, **48.1 min** |
| scratchpad `m1/runs/part2_em_full_3.xml` | full EditMode, 12-01 03:29: 2369 tests, 0 failed, **3.0 min** |
| scratchpad `m20/core_play_1.xml` (+ `core_base_play.xml`, `m1/runs/part3_core_*.xml`) | CORE PlayMode, 12-01 15:56: 179 tests, **10.6 min** (11.1 and 9.5 in the other two runs); CORE EditMode 120 tests, 0.2 min |
| LocalLow `TestResults.xml` (copied to scratchpad `tsr3/latest_1621.xml`) = `Harness/fixture_times.csv` | the builder's Feature run, 12-01 16:12: NavBar + Locate only, **8.6 min** |
| `Harness/TestRunRecorder.log` (2026-10-24, TestStart / BodyStart / BodyEnd / TestEnd stamps) | set-up vs body per test: **wall scene set-up median 2.1 s, gallery set-up median 1.07 s** |
| sources | `[Category("Core")]` (39 files), `SearchSceneFixture`, `CardTestInput.Settle`, `RedesignQuarantine` (53 methods = 198 cases) |
Scripts: scratchpad `tsr3/parse.py`, `tsr3/bymethod.py`, `tsr3/coreset.py`.

## 2. Times by tier (today)
| tier | measured | cap | note |
|---|---|---|---|
| Feature, EditMode half | 3.0 min (2491) | | |
| Feature, PlayMode selection | **8.6 min for 2 fixtures** (NavBar 417.6 s + Locate 100.9 s) | 10 | one more fixture breaks the cap; a grep set over the card is the 30-min run (§9 F7) |
| CardSmoke | 1.2 min (22) | | |
| CORE | **10.8 min** (PlayMode 10.6 + EditMode 0.2) | 15 | 9.5-11.1 over 3 runs |
| FULL | **51.1 min** (PlayMode 48.1 + EditMode 3.0) | 60 | plan target ≤ 50 after step T |

Where FULL's PlayMode goes: 362 wall-scene tests 33.0 min · 409 gallery tests 12.6 min · 165 other 2.6 min. Of that:
- set-up alone is about 12.7 min (wall: 362 × 2.1 s, with a fixed `Wait(0.8f)`) + about 7.3 min (gallery: 409 × 1.07 s);
- bodies are mostly fixed sleeps: `CardTestInput.Settle` is a real-time wait (0.45 s by default) at about 600 call sites, and each
  fixture's `Open` helper sleeps about 1.4 s.

## 3. Top 20 fixtures (last FULL)
| # | fixture | s | tests (skipped) | where it goes |
|---|---|---|---|---|
| 1 | CardGalleryTests | 560 | 304 | EveryBlockEntry 170 × 1.5 (262); EveryHeader 40 (78); EveryKind compact row 34 (73); set-up 1.07 s per case |
| 2 | **PoiCardNavBarSceneTests** | **418** | 48 (38) | **RealDragsToEachGroupInTurn 4 × 92 = 368 s (88 %)** -- §4 |
| 3 | PoiCardSceneTests | 205 | 54 | the floor: 54 × (2.1 set-up + ~1.7 body) |
| 4 | PoiCardPageChromeSceneTests | 120 | 28 (1) | TheTopBar 12 cases (46); Foot / Back / Gallery 3 × 4 cases (59) |
| 5 | SearchSettingsFieldTests | 105 | 33 | one scene per setting: the floor |
| 6 | PoiCardLocateFabSceneTests | 103 | 24 (10) | TheDefault 2 × 18; ARealTap 4 × 4.7; Size 4 × 3.6 |
| 7 | PoiCardNavSceneTests | 101 | 18 | spy walk 16.6; OpensBlockLeadsNowhere 16.1; 16 × ~4.5 |
| 8 | PoiCardSectionsSceneTests | 77 | 33 (25) | RealDrags 3 × 12; ARealJump 2 × 9; Reveal 13.5 |
| 9 | PoiCardLiveUpdateTests | 69 | 16 | 16 × 4.3 |
| 10 | EffectsPreviewRenderTests | 62 | 7 | **size sweep 39.4 s** (5 effects × 3 sizes, a `WaitForSeconds(0.2)` + frames each) |
| 11 | PoiCardHeroSceneTests | 62 | 57 (41) | 3 methods × 4 cases (40) |
| 12 | PoiCardPlaceInArSceneTests | 57 | 7 | 7 × 8 (real placement) |
| 13 | PoiCardStorySceneTests | 56 | 11 (1) | 2 methods × 4 cases (45) |
| 14 | PoiCardPagesSceneTests | 53 | 8 | real swipes 8 × 6.6 |
| 15 | PoiCardModel3DSceneTests | 49 | 9 | leak test 9.9 |
| 16 | PoiCardShowAfterReadingSceneTests | 45 | 3 | **Pages and Tabs 2 × 19.5**: 12 px wheel notches over every Lamp section |
| 17 | PoiCardAudioSceneTests | 40 | 11 | the floor |
| 18 | CardStoryMediaGalleryTests | 38 | 21 (8) | frame sequences |
| 19 | SearchDemoTests | 37 | 7 | 10 fixed `Wait()`, EachDemoControl 13.8 |
| 20 | PoiCardTapZoomTests | 36 | 11 (1) | the floor |
| + | HeroMeasureSceneTests | 19 | 4 | **a finished instrument still running**: `TestEvidence/Hero/MEASURING` says "after" |

## 4. Why 48 tests with 38 skipped cost 417 s
- **The 38 skips cost 0.0 s.** They are `[Ignore]` (the redesign quarantine): no set-up, no body.
- **The 10 that run cost 417.6 s.** `RealDragsToEachGroupInTurn` alone takes 4 × 88-97 s = 368 s.
  - It walks the whole golden card in strokes of 15 % of its height. Since F3 the card has 37 blocks, not 18, so the walk went from
    56 s (Review 2) to 92 s per case.
  - At every group it rests on, it waits for the bar to settle and saves a render: `Save()` = `GrabStill` + PNG.
  - It runs the walk ×2 for light / dark. The mode changes no motion: that axis was there for the renders, whose look tests are
    quarantined.
  - It runs the walk ×2 for bottom / top. The follow rule is one function (`NavBarShapeRule.BumpX`); top differs only in which way the
    bump points, and `RaisedAtTop_TheBumpHangsDown` already proves that.
- The other 9 tests cost 49 s together. Each pays the 2.1 s wall set-up plus `Open` (about 1.4 s of fixed `Settle`).
- **Cheapest proof:** one walk (bottom, light), renders only behind an evidence switch, plus `RaisedAtTop` and the EditMode
  `NavBarShapeRule`. **418 s → about 128 s.** Fallback if the developer wants a walk at top too: keep the position axis, drop mode,
  about 200 s.

## 5. Cheapest proof per slow fixture (same guarantee)
| fixture / test (s now) | guarantee kept | cheapest proof | saves |
|---|---|---|---|
| NavBar RealDrags (368) | the bump and disc follow every group under a real finger | §4 | ~290 s |
| PageChrome TheTopBar (46, 12 cases) | one line; the middle part gives way first; readable; a big target | 3 cases (one per point length; en-light, pt-dark, en-dark). Language only swaps words. Contrast belongs to the token guard | ~34 s |
| PageChrome Foot / Back / AnotherBlocksPage (59, 3 × 4) | page turn, back keeps the stop and scroll, chrome on a block page | 1 case each, the language and mode axes spread across the 3 | ~44 s |
| Story ARealTap + Preview (45, 2 × 4) | the story page flow; the preview's parts | 1 case each (en-light / pt-dark) | ~34 s |
| Hero AtRest / AtHalfAndFull / AtFull (40, 3 × 4) | where the hero's words sit (geometry) | 2 cases each (lamp-en, painting-pt) | ~20 s |
| ShowAfterReading Pages + Tabs (39) | `ContentSeenRule.HasReadCard` per layout | EditMode rule over the 3 layouts + one wiring scene (the short section, then one long section: scroll offset set to near its end, real wheels for the last notches) | ~30 s |
| Effects size sweep (39) | an effect's reach scales with the symbol radius | EditMode rule (reach in symbol radii) + 1 render, 1 effect at 7 and 30 cm; `WaitForSeconds` → frames | ~33 s |
| Sections RealDrags (36, 3 cases) | the Start row's tiles follow its place; Reduce Motion keeps them whole | 2 cases (the default pass + Reduce Motion); "Once" is the rule's | ~12 s |
| Locate ARealTap 4 / Size 4 (33) | the tap shows the point; size scales the pin | 2 + 2 cases | ~16 s |
| HeroMeasureSceneTests (19) | none: a finished P4.4a instrument | delete `TestEvidence/Hero/MEASURING`; move the phase check before the scene load (it now runs after a 2.1 s set-up) | ~19 s |
| **every wall test (2.1 s set-up × 362)** | a clean card + visitor per test | **step T**: load `LivingRoomScene` once per fixture; between tests reset (close the card, reapply the config, `StaticState` reset, new `IsolatedVisitorState`) + its guard (`VisitorStateIsolation`, `StaticStateGuard`) | **~9 min FULL** (≈1.7 s × ~320) |
| **every gallery case (1.07 s × 409)** | each entry built fresh | gallery scene once per fixture; `_harness.Show(i)` rebuilds the entry | **~6.5 min FULL** |
| **fixed sleeps** (`Settle` 0.1-1 s at ~600 sites; `Open` ≈ 1.4 s; set-up `Wait(0.8f)`; 30 `Wait()` in Search / LOD) | the UI at rest before measuring | `CardTestInput.UntilStill(sheet)` / `UntilSettled` (they exist) + a 2-frame layout pass, capped at the old time; SHARED GROUND (`CardTestInput`) | **~3-6 min FULL** (estimate; measure on NavBar first) |
| SearchSettingsField (105, 33 × floor) | every search setting changes the UI | keep all 33 (each a setting); step T makes it ~40 s | (in T) |
| CardGallery EveryKind compact row (73, 34) | per kind: lazy bind, its own view, files given back | **keep** (a per-kind contract); step T halves it | (in T) |

## 6. Duplicate, obsolete, Lab-only
**Duplicates: the gallery (Phase A) and the Lamp scene (Phase B) assert the same behaviour.** Checked on Poll: the same question,
options, tick, "Your choice", thanks, no %, one event, remembered. The scene adds only the wall-scoped store key, which
`TheCardsOwnState_IsTheDeviceStoreScopedByTheWall_ARealAnswerReachesIt` already owns.
- The scene copies below also hard-code Lamp block keys (`"block_48"`), which breaks `40` §2 ("never a hard-coded key").
- Remove the scene copy and keep the gallery's. Fold any scene-only assert (bus, wall store, PT words) into the one seam test it belongs to.
- Verify each pair in FIX before deleting.

| scene copy (PoiCardSceneTests.*) | its gallery owner (CardGalleryTests.*) |
|---|---|
| TheLamp_Poll_ARealTapVotes_... | Poll_ARealTapVotes_ShowsYourChoiceAndAThankYou_... |
| TheLamp_Feedback_ARealTapOnAThumbAndOnAStar_... | Feedback_Stars_... + Feedback_Thumbs_... |
| TheLamp_Dialogue_ARealTapRevealsOneLineAtATime_... | Dialogue_ARealTapRevealsOneLineAtATime_... |
| TheLamp_KnowledgeCheck_MultipleChoice_ / _TrueFalse_ / _ImageChoice_ | KnowledgeCheck_MultipleChoice_ / _TrueFalse_ / _ImageChoice_ |
| TheLamp_Collect_ARealTapAddsTheItem_... | Collect_ARealTapAddsTheItem_TheCountIsReadFromTheWallsConfig_... |
| TheLamp_BeforeAfter_ARealDragOnTheRealCard_... | BeforeAfter_ARealDragMovesTheHandle_... |
| TheLamp_FunFacts_FlipOpensOnARealTap_... | FunFact_Flip_ + FunFact_Postcard_ |
| TheLamp_HotspotImage_ARealTapOnASpot..._ALoupeToo_ | HotspotImage_Numbered_ + HotspotImage_Loupes_ |
| TheLamp_ShowsItsQuickFacts_InEachLook_ (a look matrix in a scene) | QuickFacts_EachLookLaysTheFactsOutAsItPromises |
| TheLamp_HeaderPicture_..._ARealWheelDrivesItsParallax | HeaderImageParallax_ARealScroll_... |
| TheLamp_ARealTapOnAGalleryPicture_OpensItFullScreen_... | Gallery_ARealTapOpensTheLightbox_... |
| TheStorysPreviousAndNext_StayInOnePlace_... | StoryChapters_NextStaysInOnePlace_... |
About 14 tests, about 50 s. Kept in the scene, as seams the gallery cannot reach: WallLocator with the real camera, Related / NextAlongWall
through the bus, ShowOnWall with the real markers, CardsOwnState, MediaSource.

**Duplicates across fixtures** (verify, then keep the cheaper owner):
- "pulled below Peek closes": `PoiCardSceneTests.PullingTheCardDownBelowPeek_ClosesIt` = `SheetDrag.ADragPastTheTop_..._OnePulledBelowThePeek_ClosesTheCard`.
- "a lone tap on empty space closes": `PoiCardSceneTests.ATapOnEmptyCameraSpace_Closes_...` ≈ `TapZoom.OneRealTap_OnEmptySpace_ClosesTheCardAfterTheWindow_...`.
  TapZoom owns the tap window; the scene test keeps "a tap on the card or a marker does not".
- The story page flow is tested 3 times: Story `ARealTap_OpensTheStoryPage_..._BackReturns` vs PageChrome `TheStoryPage_ARealTapOnBack_...` +
  `TheFoot_RealTapsOnNextAndPrevious_...`. In FULL each asserts its own part. **In CORE one is enough** (§7).

**Obsolete:**
- HeroMeasureSceneTests runs in every FULL because the flag was left on (§5).
- The 198 quarantined cases are past their date: their reason says "M2 - the card onto the global tokens", and M2.0 is that block (§8).
- The Cards-look fixtures (SectionSheet 11, CardLight 6, ThemeFrame 7, all quarantined): Open replaced Cards.
  - If Cards stays an option, it gets gallery cases on the new tokens.
  - Otherwise delete them: 3 files, 24 skipped tests. M2.0 decides.
- On tap: nothing in Unity yet (the composer is M3), so no On-tap test to drop.

**Lab-only:** none. No Unity test reads `lab_src`. `ThemeParityTests` is the Lab → Unity token contract: keep, and keep it in CORE.

**Never dropped** (all kept above): token guards (`ThemeTokenGuard`, `ThemeUssStale`, `UiKitGuard`, `ThemeParity`), field round-trips
(`CardConfigRoundTrip`, `BlockKindRoundTrip`, `LiveSyncFieldMatrix`), `RedesignQuarantine`, architecture guards, `StaticStateGuard`,
`VisitorStateIsolation`, `PoiCardLiveUpdateTests.ALivePush_RefitsTheHerosWords...` (the DPI-warning regression), the leak tests (Model3D,
Panorama), every gallery fit / contrast / 44 px check.

## 7. CORE: is each tag the cheapest critical path?
Rule: the cheapest critical path per domain on the shipped default + the cross-domain seams. No whole slow classes, no matrices.

| Core tag today | CORE s | verdict | proposed Core | s |
|---|---|---|---|---|
| PoiCardLiveUpdateTests (class, 16) | 66.0 | too much | TheFirstLivePushOfARun_AppliesEveryDomainOnce, AnEditedText_ShowsOnTheOpenCard, ABlockAddedAndDeleted | 13.3 |
| PoiCardStorySceneTests (class, 10) | 60.0 | matrix | ARealTap_OpensTheStoryPage_..._BackReturns ("en","light") | 6.6 |
| PoiCardModel3DSceneTests (class, 9) | 49.6 | too much | TheLamp_TakeoverTeaser_ARealTap..., ClosingTheCard_ReleasesBothModelSlots | 9.8 |
| PoiCardAudioSceneTests (class, 11) | 44.3 | too much | ARealTapOnTheHerosListenAtFull_Plays..., ClosingTheCard_WithKeepAudioPlayingOn_ShowsTheMiniPlayer | 7.8 |
| PoiCardPageChromeSceneTests (2 methods, 8 cases) | 42.0 | duplicates Story's flow | none (FULL keeps them) | 0 |
| PoiCardExpandableSceneTests (class, 8) | 39.0 | non-default display | TheLamp_AllExpandable_HoldsNoMediaUntilARealTapOpensARow | 3.5 |
| SearchDemoTests (class, 7) | 38.2 | a dev demo, not the visitor's path | EveryTestCase_IsFoundByItsQuery_ThroughTheRealSearchUi | 3.2 |
| PoiCardLanguageSceneTests (class, 6) | 37.7 | too much | ARealTap_ShowsThePortugueseCardInPlace_... | 5.5 |
| PoiCardVideoSceneTests (class, 7) | 30.5 | too much | TheAudioGuidePauses_WhenARealTapStartsTheVideo_... (video + the audio seam) | 3.9 |
| PoiCardFullViewSiblingsSceneTests (class, 4) | 23.0 | too much | Video_PlayedInTheFullView_ARealSwipeToTheNextVideo_... | 4.7 |
| PoiCardNavSceneTests (2) | 20.4 | the spy walk duplicates NavBar's "FollowsRealDrags" | AJumpFromPeek_... | 4.1 |
| PoiCardPanoramaSceneTests (class, 3) | 18.9 | too much | TheLamp_GyroTakeover_ARealTap... | 4.4 |
| PoiCardLocateFabSceneTests (4 cases) | 18.5 | matrix | ARealTap ("half","pin") | 4.8 |
| PoiCardFullHeightSceneTests (class, 3) | 17.1 | too much | AtFull_ToTheTopReachesTheSafeAreasTop_... | 5.8 |
| PoiCardSheetDragSceneTests (class, 4) | 14.8 | overlaps PoiCardScene's drags | WhileTheFingerIsDown_TheSheetFollowsItExactly_... | 3.4 |
| PoiCardThemeSceneTests (class, 2) | 14.4 | | TheAppOpensLight_ARealTapOnDark_Recolours... | 6.7 |
| PoiCardHeroSceneTests.AtFull (4 cases) | 12.1 | matrix | ("painting","en") | 2.9 |
| PoiCardChromeSceneTests (class, 2) | 11.3 | | NothingShowsAtPeek | 7.7 |
| PoiCardLayoutSceneTests (class) | 5.4 | Accordion, not the default (Scroll) | none | 0 |
| PoiCardSceneTests (5), Sections (1), NavBar (2), Painting (1) | 34.9 | the sheet, sections, bar, golden card | keep | 34.9 |
| Wall / Find / Services: LodWall, Search (3), ThemePipeline, Displacement, LodRealPipeline, ARZoom ×2, MarkerConfig, MarkerView, OrientationWallSession, LivingRoomConfig | 33.7 | cheap seams | keep | 33.7 |
| EditMode: CardConfigRoundTrip, LiveSyncFieldMatrix (118), ThemeParity, UiKitGuard, VisitorStateIsolation | 15 | contracts | keep | 15 |

**Proposed CORE: 85 PlayMode tests, 2.8 min** (computed from the CORE run's per-test times, scratchpad `tsr3/coreset.py`), + EditMode.
- Recommendation: run the **full EditMode suite** in CORE (3.0 min, the plan's §6 Core definition). Then every guard and contract runs at
  CORE, not just 5 of them. **CORE ≈ 6 min** (≈ 4.5 after step T), cap 15.
- Cases inside a `[Values]` method can't carry their own Category. FIX turns those into `[TestCase(..., Category = "Core")]` lists
  (Story, Locate, Hero, PageChrome).
- M2.0 adds one Core case: the ComponentGallery's 4 looks at phone portrait + tablet landscape (`40` §5).

## 8. Rewrite in M2.0 / M3 (not fixed now)
Rule: a test on a view the block redesigns that goes red in that block → `[Ignore("redesign: <what>; M2.0")]` in `RedesignQuarantine`,
never fixed. The block rewrites it on its new view.
| block | tests | rewrite as |
|---|---|---|
| **M2.0** (now) | the 198 quarantined cases (53 methods): Hero tone / halo / words, NavBar looks + EveryOptionValue, Sections looks + EveryOptionValue, Locate style / colour, BrightPage, ChromeMarks, Story sheets, Settings button | ComponentGallery cases (4 looks) + EditMode token / contrast rules; one render per part, not per option |
| M2.0 | Cards-look fixtures (24, quarantined) | the M2.0 decision on Cards (§6) |
| M2.0 | PageChrome TheTopBar (`PageTopBar` → `TopBarView`) | trim to 3 now (§5); rewrite on TopBarView |
| M2.0 | CardSettingsGalleryTests' choice / segment looks (`.card-settings__choice` → `SegmentedView` / Switch) | gallery case per component |
| M2.0 | CardAudioGallery's scrubber + chip looks (`AudioScrubber` → `SliderView`, chip → `ChipView`); behaviour asserts stay | ComponentGallery |
| M2.0 | SearchSettingsField DotStyle / VoiceIndicator / Highlight looks (SearchUI chips, rows → `ChipView`, `ListRowView`); setting behaviour stays | ComponentGallery + kept behaviour |
| M2.0 | **guard against a 4× matrix:** CardGallery's 170 block entries stay on the default look. Premium / Playful × light / dark belongs to the ComponentGallery (per component), never × every block (it would add about 17 min) | `40` §2 "look × content matrices only in the gallery" |
| M3 | EffectsPreviewRender + MarkerEffectConfig (`EffectDirector`, effect looks, frame guard) | after the §5 trim; M3 rewrites on EffectDirector |
| M3 | the marker-tap → card flow (`ARealMarkerTap_OpensTheCard` in PoiCardScene, Search, SearchSettings) once On tap sits between tap and card | stays green until M3 changes the flow; then tap → On tap → Story → card |

## 9. FIX chunks
| # | chunk | what | saves | tier to confirm |
|---|---|---|---|---|
| F1 | **CORE re-aim** | §7 tags (method / TestCase level); CORE runs full EditMode; `_Test_Suite_1.md` §3 + `unity-test-run` §5 | CORE 10.8 → ~6 min (true to the default) | CORE once |
| F2 | **NavBar walk** | §4: one walk, renders behind an evidence switch (`TestEvidence/NavBar/RENDERS`, like MEASURING) | FULL −4.8 min; Feature (NavBar) 7 → 2 min | NavBar fixture |
| F3 | **Matrices → one case per behaviour** | PageChrome ×4, Story ×2, Hero ×3, Sections, Locate ×2, ShowAfterReading (rule + wiring), Effects (rule + 1 render) | FULL −3.7 min | those fixtures + EditMode |
| F4 | **Duplicates + obsolete** | §6 table (~14 scene copies; first fold their scene-only asserts into the seam tests), 2 cross-fixture duplicates, HeroMeasure flag + gate before set-up | FULL −1.2 min; fewer hard-coded keys | PoiCardScene + Gallery |
| F5 | **Step T, the scene once per fixture** (plan M2) | `SearchSceneFixture` → `[UnityOneTimeSetUp]` load + per-test reset + guard; the gallery fixtures the same; measure one fixture's set-up first | **FULL −15 to −16 min**; CORE −1.3 min; every Feature run −2 s per test | SHARED GROUND: CORE + FULL |
| F6 | **Condition waits** | `Settle(x)` → until-still / until-settled with a cap; the `Open` helpers; set-up `Wait(0.8f)`; Search / LOD `Wait()` | FULL −3 to −6 min (measure on NavBar + PoiCardScene first) | SHARED GROUND: CORE + FULL |
| F7 | **Feature-tier rule** (`40` §3) | if the grep set's estimate passes 10 min (a SHARED GROUND change such as CardTokens.uss, ThemeController or NavBarView finds every card fixture: the 30-min run), run the component's selection (`_Test_Suite_2` §3.2) + CardSmoke, and CORE closes the round | Feature stays ≤ 10 min | rule text (Architect) |
| F8 | **M2.0 quarantine closure** | the 198 cases rewritten or deleted by M2.0 step 4/6 (§8); Cards decision; the 4× guard written into the M2.0 brief | −198 skipped; honest totals | M2.0's own tiers |
Order: F1 + F4 (cheap, now, beside M2.0, test files only), then F2 + F3, then F5 (M2 step T), then F6. F7 and F8 are briefs and rules.

## 10. Before → after
| tier | before | after F1-F4 | measured after F1-F4 (T1) | after F5 | after F6 |
|---|---|---|---|---|---|
| Feature (EditMode half + NavBar + Locate) | 3.0 + 8.6 min | 3.0 + ~3.5 | 3.0 + **3.5** (NavBar 131 s, Locate 80 s) | 3.0 + ~2.5 | 3.0 + ~2 |
| CORE | 10.8 min (179 + 120) | **~6 min** (85 + full EditMode 2369) | **~9.0 min**: PlayMode 86 = 2.8 min + full EditMode 2522 = 6.2 min (the Live fixtures ~2.4 min of it; the suite grew since this audit) | ~4.5; **measured (T1b): PlayMode 87 = 2.6 min** + full EditMode 2600 = 6.3 min | **measured (T1b): PlayMode 2.6 min** + full EditMode 8.6 min (machine under load; 6.3 an hour earlier) |
| FULL | 51.1 min | **~41.5** | not run (the Architect's night FULL); PlayMode 1199 -> 1145 tests | **~26**; T1b estimate ~36 (about 154 shared-wall tests x 1.4 s + the F6 sites; 12 wall fixtures stay per-test, galleries not moved: ~7 min left there) | not run (no FULL in T1b) |

Per fixture, measured (s, before -> after): NavBar 418 -> 131, PageChrome 120 -> 38, Story 56 -> 23, Hero 62 -> 40, Sections 77 -> 65,
Locate 103 -> 80, ShowAfterReading 45 -> 29, Effects 62 -> 51, PoiCardScene 205 -> 182, HeroMeasure 19 -> 0 (skipped before set-up).
Measured in T1b (s, S1 before -> F5 shared wall -> F6 condition waits; one machine, memory varied 1.6-9 GB, see the round report):
- Shared wall: PoiCardScene 133 -> 92 -> 60/65, NavBar 133 -> 157 (1.6 GB free) -> 112/110, LiveUpdate 69 -> 96 (1.6 GB) -> 38, Sections 65 -> 59 -> 52,
  ShowAfterReading 29 -> 24 -> 23, PageChrome 38 -> 29 -> 20, Story 23 -> 19 -> 15, TapZoom 36 -> 24 -> 22, Language 38 -> 33 -> 22, Model3D 49 -> 40 -> 37,
  PlaceInAr 57 -> 49 -> 44, FullHeight 17 -> 15, Panorama 19 -> 14, Theme 14 -> 7, Chrome 11 -> 9, SheetDrag 15 -> 10.
- Per-test (reason in the fixture): Nav 101 -> 91, Locate 80 -> 62, Pages 53 -> 44, Audio 40 -> 39, Hero 40 -> 36, Expandable 39 -> 33, Video 31 -> 27,
  FullViewSiblings 23 -> 19, SearchSettingsField, SearchScene, SearchDemo, TimeControl (search UI / wall time: no reset seam).
- Set-up per test: 1.47 s median (PoiCardScene) -> 0; reset 0.07-0.3 s. The ready wait reaches its 0.8 s cap on every load (markers still revealing): no gain there.

## 11. Not verified here
- No run. Every "after" number is computed from per-test times in the runs above, not measured.
- Set-up cost comes from the 2026-10-24 recorder. The scene is the same, but F5 measures one fixture before the change.
- The §6 duplicates: one pair read in full (Poll); the others matched by name and family. F4 reads each before deleting.
- Condition-wait savings are an estimate from fixed-sleep counts, not a measurement.
- The 30-minute run the developer saw has no XML left. §9 F7 explains it from the Feature rule (a grep over a shared card file selects
  every card fixture).
