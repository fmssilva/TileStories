# U-KIT-ONE-LOOK-CLIENTS (M, code only, 4 parallel slices + 1 compile worker) — 29 Dec, due 21:00
Rule: `__AI_worker.md` §3 THE look rule (biggest kit part as it is, no look arguments, each value once in its token). Surface values decided 29 Dec: glass .74/.69/.64/.75 (U-KIT-ONE-LOOK).

**Goal:** `tools/kit_lint.baseline` holds no look entry for your slice. Every look-kind entry (client look, domain USS block, domain UI class, raw control, one glass, helper by hand, hand scroll) in your folders is fixed by using the biggest existing kit part with no look arguments, and its USS/C# look code is deleted. `print by hand` entries (tests) are not part of this round.

**Slices (disjoint; touch only your folders; never edit the kit, Theme or another slice):**
- S1 `Framework/Card/Runtime`
- S2 `Framework/AppShell/Runtime`
- S3 `Framework/Find/Runtime` + `Framework/Media/Runtime`
- S4 `Framework/Wall/Runtime` + `Framework/Guide/Runtime` + `Framework/WallTime/Runtime` + `Apps/LivingRoom/Scripts` + `Framework/Services/Runtime` (only its 4 baseline entries)

**Per slice:**
1. List your baseline look entries (`python tools/kit_lint.py`, the «known (baseline)» lines under your folders).
2. Fix each: replace hand-built UI with the biggest kit part (`proj_guides/domains/app-tab/kit.md`) created with no look arguments; delete the domain USS look blocks. If the kit default looks different from what the page had, the default wins (no argument, no override). If no kit part can do the job, do not build one: list it (part needed, file:line) in your report.
3. Remove your fixed entries from `tools/kit_lint.baseline` (only your lines). `python tools/kit_lint.py` must show 0 problems.
4. No Unity, no compile. Keep C# compiling by reading the kit APIs you call. Report ≤ 12 lines: entries fixed / left (with reason), kit parts missing, files changed.

**Compile worker (U-KIT-ONE-LOOK builder) after all 4:** one compile, fix errors, prints of the app pages touched (4 looks) + demo = app test, round_check.

## Slice results → compile worker list
**S3 (Find done, 39 off; Media 2 left):**
- kit_lint 3 problems: KitUseAllowances.cs G-L → 0 for FilterTrayView.cs, ResultsListView.cs; drop SearchUI.uss from UiKitGuardTests allowance; ControlGuardTests.cs:35, GlobalSkinGuardTests.cs:175 name SearchUI.uss.
- Find tests: `Q<Toggle>("facet-…").value` → `Q<TsChip>` / `.On` (SearchUiRulesTests, SearchDemoTests, SearchSceneTests, SearchSettingsFieldTests).
- Unused token `--ts-minimap-dot-edge`.
- Prints to check: search row width (trailing buttons squeeze?), minimap placement, results panel height.
- Kit parts missing (Media, next kit round): filter line outside TsFilterPanel head; dock media strip; grid density fade (cut under Reduce Motion); TsScrollPage section gaps; zoom-stops row.
**S2 (AppShell: 32 off, 19 left):**
- Tests to fix: GlobalSkinGuardTests.cs 22-24, 445-446 (Entry.uss rules gone); ThemeTokenGuardTests.cs:220 (counts Entry.uss); OffWallSceneTests:217 uses ScanFrameView.DimClass (kept).
- Left (kit parts missing → next kit round): onboarding/entry page skeleton; notice dock; AR-screen chrome skeleton; Helpers.Show scan kind. Page classes subclass TsScreen (type change touches AppShell/Tests + ComponentGalleryPages).
- Look overrides still in place, developer decision with prints: `--ts-entry-*` font sizes, `TsTopBar.Large`, hills offsets. `TsList Marker="bullet"` counted as content.
**S4 (43 off, 19 left):**
- TestKit: KitUseAllowances.cs → TimeControlView, SizeComparisonBlockView, GuideCardStrip 0; AzuOnCardView 1. UiKitGuardTests.cs TimeControl.uss 18 → 2.
- GuideCardStrip.cs:33 `Wave.style.flexGrow = 1` (kit: TsVoiceWave fills its TsTransport row by default, Mini.uss/Talk.uss).
- Tests likely red: GlobalSkinGuardTests 20-21, 27-28, 38, 176, 178, 183, 447; SizeComparisonGalleryTests TheStyleSheet_IsWhatDrawsIt. LivingRoom.Editor.Tests: 5 errors in S1's Tier3GroupBRulesTests.
- Left: 7 Guide classes (guide panel, options sheet, mascot capsule/figure, tour caption: kit parts missing); 2 layout-only Guide USS; 6 marker colour literals (→ Markers D13/D14); ArStatus `.ar-pop` placement (ArPopHost); Services one-glass 3 lines (paper tape, Playful guide brush at .94 = material, developer decision).
- Kit parts missing: round TsPanel (coin), tick dots on time bar, ground shadow under carried figure, wave fills row.
- Architect: part form/role keys («time», «lede», «caption») are roles, not looks: allowed.
**S1 (Card: 56 off, 32 left, all layout-only domain blocks):**
- Kept for tests only: BlockFrame.RimClass/ShadowClass, SectionSheets.EdgeClass (delete with tests).
- Tests to update: ThemeFrameSceneTests, CardLightSceneTests (PartCount now 1), hero/sections/gallery tests reading colours/fonts; S4 reports 5 errors in Tier3GroupBRulesTests.
- Check usings: CardTextView.cs, SectionOpenerView.cs (`using TileStories.Services`).
- Prints: hero words on picture (on-scrim colour + halo gone), footer ground, Components callout/pull-quote tones.
- Kit parts missing: card skeleton (TsSheet/PageView form: layers, header, stack, footer), hero part, positioned float/layer part, bottom bar whose content excludes its own parts.

## Next kit round (U-KIT-SKELETONS, after this): the missing parts above, then the 89 layout-only entries go.
