# U-KIT-CLEAN · EditMode reds (row 10)

What this is: the EditMode half (TileStories.Editor.Tests + LivingRoom.Editor.Tests, 4877 tests) before and after this round's fixes.
Run 1 `editmode_half.xml` (after rows 1-3): 28 red. Run 2 `editmode_half_2.xml` (after the fixes below): 9 red, all of them already red at c5b36c3.

## Fixed in this round

| Red | Cause | Since | Fix |
|---|---|---|---|
| ThemeReadTests x2, ThemeTableImportTests x2, ThemeShadowTextTests, ThemeParityTests x2, NoRetiredTokenName | the Lab bridge (theme.json + the importer's lists) still spoke the old names | this round (renames) | `LabThemeJson.Load` reads theme.json through `ThemeTableImport.AssetName` (one old -> new map); the importer's lists use the new names; dead names taken off its lists; GeneratedSheetSpecTests drops the dead `period-key-face` |
| PanelGuard x4, WorldBarGuard x2 | guard regexes matched the old names | this round | regexes match the new names (`surf-glass-panel`, `surf-panel`, `surf-glass-bar`, `surf-raised-n2-face`) |
| KitUseGuard G-E planted mark width | the chosen mark width is now a level-2 line pick (`--ts-line-*`), which G-E allows | this round | case moved to the "stays green" list, with why |
| ThemeTableImport: 44 rows lost on import; ThemeParity sheet (bar sizes, ink-2) | bar sizes per look (KIT-U4A/KIT-FIX) and dark ink-2 (5:1 floor) live in Unity only, not named Unity-ahead | before/at c5b36c3, hidden behind the rename red | named in `UnityAheadAt` (BarSizes, InkFloor) |
| DefaultsPinned | `MediaGallerySettings.scroll_to_period` added (U-CL-PROP-MEDIA) | after c5b36c3 | golden `PoiEditor/Tests/EditMode/Data/defaults_pinned.json` takes the empty default (4 records) |
| RulePurity | `TsMiniPlan.cs` (U-CL-PROP-MEDIA) is a view whose name ends in Plan | after c5b36c3 | allow-listed with why |
| StaticState | `AppGlassHost`, `TsGlassSource` statics (U-CL-PROP-MEDIA) had no reset; `ComponentGalleryLevels` declaration changed | after c5b36c3 | `ResetStaticState` on both + `StaticState.Entries`; allow-list line moved to `_components` |
| PlayfulOutline allowance | outlines moved to the hand painter (Nav, Messages, Page, SubRowArc, TsNavBar) | partly before c5b36c3 | allowances lowered (shrink-only) |

## Still red: already red at c5b36c3 (owner)

| Red | Since | Owner |
|---|---|---|
| AppLaunchTests.TheSheet_ScalesEverySizeOnATablet (title 27.5 vs 30 px) | red on 19 Dec | AppShell / type scale |
| VoicePackImporterTests.AnImport_LeavesTheClipAndManifest | red on 19 Dec | Guide voice |
| WordImportRunTests.EachFile_ReadBackByJsonUtility (CRLF vs LF in Guide.words.json) | red on 19 Dec | Guide words / line endings |
| NoRawModalTests (SurfaceRows.cs:134, line from 18 Dec) | red on 19 Dec | App tab Editor |
| DesignSystemEditorTabTests (ap:comp has no drawer) | KIT-U5, 19 Dec | App tab Editor |
| K9bKitValueTests (FullBalloonView HaloPx, TailStroke, BandStroke, TailDeep gone) | KIT-U4B, 19 Dec | kit (balloon) |
| NoMascotLiteralsTests (AzuFaceGuardTests names MascotStill.png) | KIT-U4B, 19 Dec | Guide / TestKit |
| SubRowLooksTests x2: updated to U4A (default ("sunk","raised"), kinds read `Selected`); still red further on (the chosen badge's check; the well/period pick lookup), `editmode_subrowlooks.xml` | KIT-U4A, 19 Dec | kit (sub-row) |

How "since" was read: the last result file where the test passed, and `git log` of the file the failure names (all before c5b36c3, 21 Dec 08:54).

## PlayMode (4 fixtures where the renamed tokens are read + PoiCardSections)

Runs: `playmode_renamed.xml` (134 tests, 15 red) -> `playmode_rerun1.xml` (9) -> `playmode_rerun2.xml`/`_rerun3.xml` (6/5) -> `playmode_rerun4.xml` (ComponentKit + MediaControls, 3 red). None comes from the renames: the values are byte-equal (theme_values) and the demo prints changed by 0 px.
Each red had several stale asserts in a row; each one was updated as it surfaced.

### Updated: the expectation was outdated (the test now cites the decision)

| Test · assert | Superseded by | Now asserts |
|---|---|---|
| ComponentKit `Ground()` (bubble, panels, stage, segment, fill, families) | U-CL KIT-U1: a level-1 face is painted by its TsVolume | volume face, else hand face, else background |
| ComponentKit bubble/panels/list/stage faces, stage 30 % | ONE GLASS (21 Dec) | `--ts-surf-raised-n1-face`; choice face clear (never two glasses) |
| ComponentKit segmented Premium chosen | ONE GLASS | `--ts-surf-raised-n2-face` |
| ComponentKit slider fill, outline hairline | KIT-U3 (picks, TsVolume outline) | `Ground(fill)`; TsVolume Outline present |
| ComponentKit field hand line ink; plain track ink | KIT-U4A (LineRule) | `LineRule.HandInk`; a sunk track `LineRule.HandInkFine` |
| ComponentKit toast shape/face; frame material face | KIT-U4B AT-268 (toast plate pick raised n1, size m); ONE GLASS (Materials.uss) | Box, face from its volume; `--ts-surf-raised-n1-face` |
| ComponentKit three families: chrome vs system | ONE GLASS (developer: no opaque panel) | >= 1 difference (was 2) |
| MediaControls dots 22 pt | E18 valores.md (`--ts-disc-point`), MD-185 superseded | `--ts-disc-point` |
| MediaControls chosen ring; CTA kind; When well | KIT-U4A (`MarkOf & Chosen`; disc-cta = `raised n2 +cta`; subrow-well `sunk`, AT-108 superseded) | mark / mark / depth |
| OnTap Guide label; kind disc size; raised row face | AT-226 + row 9 (no label); AT-255 V12d (`--ts-subrow-v12-disc` 38, AT-219's r11 disc superseded); KIT-U4A (sub-row body pick) | no `__label`; 38; the row's volume face at its settled step |
| NavBar body; disc over the chosen group; disc colour | KIT-U4A + ONE GLASS (raised n1 + shadow); KIT-U4A cradle (`NavBarShapeRule.CradleX` keeps the corner); KIT-U4A (the disc is a kit icon button, hue on its face volume) | N1 + layers; within half the button; DiscFace volume |

NavBar: 0 red now. MediaControls: 0 red now.

### Still red, a look question (the Architect decides; I did not guess)

| Test | Seen | Owner · recommendation |
|---|---|---|
| ComponentKit EveryAppTabPart, playful dark | the choice has a hand frame (390x71, shown) but no hand spec in dark; light has one | kit (choice) · check the dark line pick draws a hand line on the choice |
| ComponentKit SegPlain, playful | the chosen pill draws its own hand line (V12d AT-255: none, the track's line round it) | kit (segmented) · U4A line picks give every surface a line; recommend the `segmented-key` pick takes `+off` to keep V12d |
| ComponentKit ThreeLabelFamilies, playful | chrome button and system notice both read glass, sans, rounded box | ONE GLASS · recommend: accept in Playful (the notice differs by its state disc + halo, U4B); the test asserts the shape difference in Premium only |
| OnTap OT-22, playful | the four On Tap balloons lost their role paper (now cream `--ts-mat-balloon`, grey tapes) | kit: KIT-U3 `a42e9db` (19 Dec, before c5b36c3) removed the `.ts-ibtn--role-*` hand-face rules · fix at `ButtonStates.Paint` (role paper `--ts-el-role-<role>` + lip) in a kit round, with a sheet. Prints: `ontap_playful_role_paper_17dec.png` (before), `ontap_playful_role_paper_now.png` |

### For the Card round (not fixed here, coordinator's call)

| Test | Seen | Print |
|---|---|---|
| PoiCardSections jump ("fade") | a live layer moves over the hero (x 18-319, y 107-257): never still for 10 frames | `card_jump_fade_1_still_fails.png` |
| PoiCardSections jump ("glass") | the tap on the Media group does not scroll (Start at 1990 vs 58) | `card_jump_glass_1_before_media_tap.png` (the state before the tap) |
