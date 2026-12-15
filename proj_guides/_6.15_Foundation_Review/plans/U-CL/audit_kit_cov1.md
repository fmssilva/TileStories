# Kit audit, coverage pass 1 (files 1..73 of the 146 pattern-scanned files in section F)

Paths are relative to `TileStories/Assets/Framework/Services/`. Findings KIT-1..KIT-40 of audit_kit.md are not repeated; where a finding extends one, it says so.

## Findings

| id | level | path:line | what is wrong | kit part it should use | size |
|---|---|---|---|---|---|
| KIT-C1-1 | dup | Runtime/Ui/Components/Buttons/Buttons.uss:81-92,136-141,270-275; Nav/Nav.uss:265-274; Buttons/ButtonStateRule.cs:23-26; Actions/ActionRecords.cs:32-40; TsButton Roles array | The role tint table (6 roles x 4 selectors in Buttons.uss, pointer kinds 0-4 in Nav.uss, hue degrees in C#, role keys in ActionRoles) is written five times | one role custom property set once per role, read by every consumer | M |
| KIT-C1-2 | C# | Nav/TsNavBar.cs:207,351,356-357,376-377,389-391,598-604; Buttons/ButtonStates.cs:33,48-49 | C# branches on style: `ClosestStyle()` and `playful ?`; ButtonStates detects Playful by whether `GlassRule.Opacity` is missing from the theme. Style belongs in USS (`.ts-style-balloons`) | USS style selectors / tokens | M |
| KIT-C1-3 | C# | Nav/TsNavBar.cs:298-307,325-343,371-372,542-548,560-562,593 | Nav bar look computed in C#: sizes, margins, radii, bold weight, a shadow drawn as 3 offset traces with literal alpha 0.3 and 2px offsets, stroke `lineWidth = 1f`. Items are plain Button/Label; Disc/Hi round buttons are a local copy of TsIconButton (beyond KIT-20) | tokens in USS, TsIconButton, TsText | M |
| KIT-C1-4 | component | Balloon/Balloon.uss:11,21-29; Fields/Fields.uss:128-139; Nav/Nav.uss:30; Controls/Controls.uss | Kit sheets re-skin another component's classes (`.ts-ibtn__disc`, `.ts-frame`, `.ts-icon`, `.ts-ring`, `.ts-ibtn--in-field`, `.ts-subrow__subs > .ts-btn`). Extends KIT-12 | variant or token on the owner component | M |
| KIT-C1-5 | token | Components/Chips/TsChip.cs:28; Buttons/AvatarBadgeRule.cs:26; Buttons/TsIconButton.cs:53-59 (comment :7 says 48 pt); Show/ShowFrameRule.cs:13,22; Runtime TsVoiceRecorder.cs:355 | Touch floor 44 hard-coded in 5+ places, while `--ts-touch-target` is 48px in the theme | `--ts-touch-target` | S |
| KIT-C1-6 | token | Buttons/AvatarBadgeRule.cs:31; Buttons/TsAvatarButton.cs:113-125; Buttons.uss:296-319,306-311 | Avatar sizes 44/52/64 are C# literals set by `style.width/height/minWidth`; no `--ts-icon-button-s`; ring geometry and face crop (`top:7%; height:132%; transform-origin:50% 30%`) literal; `border-radius:50%` where other discs use `--ts-radius-round` | size tokens, `--ts-radius-round` | S |
| KIT-C1-7 | dup | Buttons/TsAvatarButton.cs:171-198 | Second ring-arc painter beside TsProgress.cs:108-123 | TsProgress ring | S |
| KIT-C1-8 | element | Edge/EdgeIndicatorView.cs:268-296; Show/TsDemoHand.cs:17-36,270-279,288-310; TsPointMarker.cs:38,63; SubRowView.cs:238; TsPointer.cs:23; TsPictureLink.cs:19; TsVoiceRecorder.cs:80; PathListView.cs:192 | Own Painter2D chevron and finger glyphs; raw `TsIcon("chev"/"up"/"next")` instead of TsChevron. Extends KIT-36. UiIcons has no hand glyph | TsChevron; UiIcons hand glyph (missing in kit) | M |
| KIT-C1-9 | C# | Edge/EdgeIndicatorView.cs:22-34,64-77,110-115 | `_small.style.*` width, height, padding, radius set in C# although `--ts-edge-small-*` tokens exist; the consts duplicate the defaults | the `--ts-edge-small-*` tokens in USS | S |
| KIT-C1-10 | skeleton | Messages/TsNotice.cs:23; Nav/SubRowView.cs:34,40-41,44; Nav/TsNavBar.cs:32-35 | Static look options (AppLook, AppLines, AppWellLook, AppPeriodLook, AppEdgeLook, AppHighlight, AppHiLook, AppDepth), each with its own ResetStaticState. Extends KIT-32 | one look-option mechanism | S |
| KIT-C1-11 | C# | Fields/TsField.cs:130-135,162; Page/TsItemBar.cs:127; Messages/TsNotice.cs:139 | Rich-text look markup built in C# (`<b>`, `<alpha=#..>`, `<color=#..>`, `<u>`) | TsText role / USS class | S |
| KIT-C1-12 | token | Buttons/ButtonStates.cs:36; Balloon/FullBalloonView.cs:186; Nav/NavBarLookRule.cs:41; Buttons.uss:113-114; Balloon.uss:14-15; Controls.uss:119-121; Nav.uss:183-185; Surfaces/ChosenBlurRule.cs:19-24 | Token names reached by string (runtime-built names; USS string values like `--hand-lip: "--ts-outline-width"`; string token `--ts-chosen-blur` parsed as "0.55 6px 2px"). The "0 undefined tokens" check cannot see these | typed tokens | S |
| KIT-C1-13 | dup | Controls/Controls.uss:91,93,100-108 | `.ts-seg--list` re-implements TsListRow/TsList (touch-target min-height, hairline dividers, check); `.ts-seg__item--on` background set twice (first dead) | TsList / TsListRow | M |
| KIT-C1-14 | dup | Nav/SubRowView.cs:167-180; Nav.uss:278-283,286-293,298-307,308,320-324 | Period keys are plain Button+Label, a local tab control duplicating TsSegmented; stop dots are an eighth dot version (beyond KIT-28); well/inner panels are local surfaces (beyond KIT-24) | TsSegmented, TsDots, TsPanel | M |
| KIT-C1-15 | dup | Nav/Nav.uss:209-230; Media/Media.uss:52-72,87; Media/TsPictureLink.cs:19 | Local pills: `.ts-pointer` (glass pill with chip text), `.ts-plink` (capsule with picture, tag, words, chevron), `.ts-segbar__touched` (glass-panel pill). Beyond KIT-27 | TsChip / TsBadge / TsPanel | S |
| KIT-C1-16 | token | Controls/Controls.uss:79,203; Nav/Nav.uss:151,172,205,134; Fields/Fields.uss:48 | Token misuse: `--ts-chosen-border` as slider pin width, `--ts-tab-underline` as a radius, `--ts-space-4` (16px) as the icon size instead of `--ts-icon-size` (18px), `--ts-chip-radius` on segmented items; literals `--hand-outer: "1.5"` and text-halo `0 1px` | the matching token | S |
| KIT-C1-17 | token | Nav/SubRowView.cs:66 (MistW 32f); Nav.uss:49; Media/TsMediaFrame.cs:19,54 (ArchRise 0.5) | C# constants shadow tokens: MistW 32f vs `--ts-space-6` (32px, 24px in compact); ArchRise 0.5 vs `--ts-arch-rise` (0.32, 0.26 in compact) | the tokens | S |
| KIT-C1-18 | C# | Buttons/TsStatusDot.cs:51,66; Lists/TsStamp.cs:19,60-61,70-73; Nav/TsPointer.cs:17,75,98; Nav/SubRowView.cs:340; Show/TsDemoHand.cs:237,251,261,270-284 | Look literals in C#: beat factors 0.8/0.6/0.3 and `Rotate(180f)`; stamp tilt via `style.rotate`, size via `style.width/height`, `LargeThumbs 2f`; pointer tilts -0.7/0.6 and `style.backgroundColor`; mist opacity from cut fraction; demo-hand widths 6/2/2.2/1.8, alpha 0.35/0.9 | tokens, USS classes | S |
| KIT-C1-19 | dup | Buttons/TsButton.cs:48-124; Buttons/TsIconButton.cs:109-148; Chips/TsChip.cs:106-107 | Cta/Selected/Form/Checked/Role/ShowState machine and ShowPressed/ShowFocus copied across three components; Role setter duplicated | one shared state base | M |
| KIT-C1-20 | component | Controls/TsSegmented.cs:100,106,109; Mini/TsMini.cs:17,25; Page/TsItemBar.cs:132,150; Media/TsSegmentBar; Page/TsPointMarker.cs:18 | Plain Button/Label parts inside kit components. Extends KIT-9 | TsButton, TsText | S |
| KIT-C1-21 | dup | Chips/TsChipRow.cs:22; Nav/SubRowView.cs:64 | FadePainter used again for the mist. Beyond KIT-38 | one fade part | S |
| KIT-C1-22 | skeleton | Actions/ActionRecords.cs:32-40,117 | `ActionRoles.ByKey` hard-codes domain keys ("then_now", "model_screen", "pano", "quiz") in Ui/Actions, though the registry "never names a domain's type". `ActionRoles.Of` is used only at :117 | domain registers its own role | S |
| KIT-C1-23 | dup | Dev/ComponentGallery/ComponentGallerySheet.cs:124; ComponentGalleryTimeline.cs:74; ComponentGalleryPages.cs:64; ComponentGalleryMediaControls.cs:179 | `Section(string, params VisualElement[])` copied 4 times; Study.cs:366 reads the private `_resolvers` field of ThemeAsset by reflection | one shared gallery helper | S |
| KIT-C1-24 | C# | Balloon/FullBalloonRule.cs:18 | Dead constant `TapeWordsPx = 11f`, no use | delete | S |

## Files read in full (73) and result

1. Dev/ComponentGallery/ComponentGallerySheet.cs: KIT-C1-23
2. Dev/ComponentGallery/ComponentGalleryStudy.cs: KIT-C1-23 (reflection note)
3. Dev/ComponentGallery/ComponentGalleryTimeline.cs: KIT-C1-23
4. Dev/ComponentGallery/FrameStripCapture.cs: no new finding
5. Runtime/Ui/Actions/ActionRecords.cs: KIT-C1-1, KIT-C1-22
6. Runtime/Ui/Actions/ActionRegistry.cs: no new finding
7. Runtime/Ui/Actions/ItemListRule.cs: no new finding
8. Runtime/Ui/AssemblyInfo.cs: no new finding
9. Components/Balloon/Balloon.uss: KIT-C1-4, KIT-C1-12
10. Components/Balloon/FullBalloonRule.cs: KIT-C1-24
11. Components/Balloon/FullBalloonView.cs: KIT-C1-12
12. Components/Buttons/AvatarBadgeRule.cs: KIT-C1-5, KIT-C1-6
13. Components/Buttons/AvatarSlots.cs: no new finding
14. Components/Buttons/ButtonStateRule.cs: KIT-C1-1
15. Components/Buttons/ButtonStates.cs: KIT-C1-2, KIT-C1-12
16. Components/Buttons/Buttons.uss: KIT-C1-1, KIT-C1-6, KIT-C1-12
17. Components/Buttons/TsAvatarButton.cs: KIT-C1-6, KIT-C1-7
18. Components/Buttons/TsButton.cs: KIT-C1-1, KIT-C1-19
19. Components/Buttons/TsIconButton.cs: KIT-C1-5, KIT-C1-19
20. Components/Buttons/TsStatusDot.cs: KIT-C1-18
21. Components/Chips/TsChip.cs: KIT-C1-5, KIT-C1-19
22. Components/Chips/TsChipRow.cs: KIT-C1-21
23. Components/Controls/Controls.uss: KIT-C1-4, KIT-C1-12, KIT-C1-13, KIT-C1-16
24. Components/Controls/TsSegmented.cs: KIT-C1-20
25. Components/Controls/TsSlider.cs: KIT-C1-20 (labels only, KIT-9)
26. Components/Controls/TsSwitch.cs: no new finding
27. Components/Edge/EdgeIndicatorView.cs: KIT-C1-8, KIT-C1-9
28. Components/Fields/FieldLinesRule.cs: no new finding
29. Components/Fields/Fields.uss: KIT-C1-4, KIT-C1-16
30. Components/Fields/TsField.cs: KIT-C1-11
31. Components/Icons/IconPathRule.cs: no new finding
32. Components/Icons/TsAnimatedIcon.cs: no new finding
33. Components/Lists/TsList.cs: no new finding
34. Components/Lists/TsListRow.cs: no new finding (TsProgress thin at :113 is OK)
35. Components/Lists/TsStamp.cs: KIT-C1-18
36. Components/Lists/TsTile.cs: no new finding
37. Components/Media/Media.uss: KIT-C1-15
38. Components/Media/MediaTokens.uss: no new finding
39. Components/Media/TsMaskedImage.cs: no new finding
40. Components/Media/TsMediaFrame.cs: KIT-C1-17 (OK: TsBadge tag :69, TsIconButton :88)
41. Components/Media/TsPictureLink.cs: KIT-C1-8, KIT-C1-15
42. Components/Media/TsSegmentBar.cs: KIT-C1-15, KIT-C1-20
43. Components/Messages/TsBadge.cs: no new finding
44. Components/Messages/TsCountdownPill.cs: no new finding (OK: TsProgress ring :17, TsButton tonal s :34)
45. Components/Messages/TsDots.cs: no new finding (KIT-26/28 only)
46. Components/Messages/TsNotice.cs: KIT-C1-10, KIT-C1-11
47. Components/Messages/TsProgress.cs: no new finding
48. Components/Messages/TsRecon.cs: no new finding
49. Components/Mini/IMiniFace.cs: no new finding
50. Components/Mini/MiniDriver.cs: no new finding
51. Components/Mini/MiniRule.cs: no new finding
52. Components/Mini/TsMini.cs: KIT-C1-20
53. Components/Nav/ItemBarRule.cs: no new finding
54. Components/Nav/Nav.uss: KIT-C1-1, KIT-C1-4, KIT-C1-12, KIT-C1-14, KIT-C1-15, KIT-C1-16, KIT-C1-17
55. Components/Nav/NavBarLookRule.cs: KIT-C1-12
56. Components/Nav/NavBarShapeRule.cs: no new finding (KIT-18 only)
57. Components/Nav/ScrollPaper.cs: no new finding
58. Components/Nav/SubRowArc.cs: no new finding
59. Components/Nav/SubRowFitRule.cs: no new finding
60. Components/Nav/SubRowView.cs: KIT-C1-8, KIT-C1-10, KIT-C1-14, KIT-C1-17, KIT-C1-18, KIT-C1-21
61. Components/Nav/TsNavBar.cs: KIT-C1-2, KIT-C1-3, KIT-C1-10
62. Components/Nav/TsPointer.cs: KIT-C1-8, KIT-C1-15, KIT-C1-18
63. Components/Page/TsEmptyState.cs: no new finding (OK: TsText :25,28)
64. Components/Page/TsItemBar.cs: KIT-C1-11, KIT-C1-20
65. Components/Page/TsPointMarker.cs: KIT-C1-8, KIT-C1-20
66. Components/Show/DemoHandRule.cs: no new finding (KIT-17 only)
67. Components/Show/ShowFrameRule.cs: KIT-C1-5
68. Components/Show/TsDemoHand.cs: KIT-C1-8, KIT-C1-18
69. Components/Show/TsDemoRing.cs: no new finding
70. Components/Show/TsShowFrame.cs: no new finding
71. Components/Surfaces/ChosenBlurRule.cs: KIT-C1-12
72. Components/Surfaces/DockHeadRule.cs: no new finding
73. Components/Surfaces/DockHeightRule.cs: no new finding

## Counts

- Files read in full: 73 of 146 (first half). With new findings: 43. No new finding: 30.
- New findings: 24. By level: dup 8, C# 6, token 5, component 2, skeleton 2, element 1. By size: S 16, M 8, L 0.
- OK evidence: EdgeIndicatorView.cs:42 TsText heading; TsEmptyState.cs:25,28 TsText; TsCountdownPill.cs:17,34; TsMediaFrame.cs:69,88; TsField.cs:63 TsIconButton glass s; SubRowView.cs:113,199,204 TsChevron and TsText eyebrow; TsListRow.cs:113 TsProgress thin.
