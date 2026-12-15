# U-CL · audit KIT · coverage pass 2 (read-only)
Scope: the SECOND HALF of the «G» (pattern-scanned) list in `audit_kit.md` §F. §F lists 146 G files; this pass took files 74..146 = **73 files, 10,657 lines, every file read in full** (HandShapeRule.cs … ThemeTable.cs, in §F order). Paths are under `TileStories/Assets/Framework/Services/`; `Ui/…` = `Runtime/Ui/…`. Section B of `audit_kit.md` was read first; nothing below repeats KIT-1..40 (where a row extends one, it says «adds to KIT-n»). Four greps were run to confirm cross-file claims (TsLight owners, `.ts-enter-*` USS rules, luminance functions, `ts-style-` parsing, touch-target values).

Levels: token / element / component / bar / surface / skeleton / dup / C#. Size S ≤ 30 min, M a sheet, L a round.

## B2. New findings
| id | level | path:line | what is wrong | kit part it should use | size |
|---|---|---|---|---|---|
| KIT-C2-1 | token (C#) | Ui/Components/Surfaces/GlowRule.cs:26-29; TsHalo.cs:71-79 | The glow table is 4 looks × 14 numbers (ring width/alpha, halo alpha/blur/spread, edge peak/mid, burst, two drop radii/alphas, rim alpha) written as C# `static readonly`. The look is chosen by two booleans derived in C#: `Glass` = «the theme holds `--ts-glass-opacity`» and `Dark` = «`--ts-ink` luminance > 0.5» (TsHalo.cs:75-77). Style family (Premium/Playful) and mode are inferred, not declared; a third style or mode cannot carry its own glow. KIT-17 lists TsHalo's constants but not this table, which is the main one. | `--ts-glow-*` tokens per style × mode in the Theme asset, read through ThemeResolver (as TsChevron already does) | M |
| KIT-C2-2 | token (C#) | Surfaces/HandShapeRule.cs:20,234,348,351 (`Lw 2.1`, `Lo .8`, `Hi 1.22`, `RingGap 3`, `BalloonPear .17`, volume mix `.16`, `up = Lw*1.3`); Type/ReadAlongBandRule.cs:22-49 (`Light .46/.34`, `Dark .28/.34`, `Sliver 6`, `SentenceShare .6`); Surfaces/TopBarRule.cs:10 (`RampKnee .35`, `KneeAlpha .55`, `GradientHold .45`); Effects/Comet/CometRule.cs:12-16; Surfaces/Light/LiveStateRule.cs:55-64; Light/TsLight.cs:27 (`SweepPeriod 5`); Type/TsReadAlong.cs:24,65 (`PadX 4`, `PadY 1`, `Underline 2`, radius fallback `6f`); Components/TsRing.cs:13; Surfaces/TsRoughFrame.cs:14,15,218,269 (`TallPill 72`, `TailHalfShare .8`, `4.4f`, dash `5/4`); Talk/TsVoiceWave.cs:18-22 (`Rest[]`, `Pace[]`, `StillShare .28`, `BarShare .42`); Talk/TsVoiceRecorder.cs:22-24,229-232 | About 60 more look values (alphas, widths, shares, periods, easing shapes) in C# that KIT-17 does not list. Several are mode-dependent by hand (`ReadAlongBandRule.Dark`, chosen by a `dark` bool). Not readable from the theme, not editable on the App tab. | Theme asset entries (`--ts-read-head-alpha`, `--ts-topbar-fade-*`, `--ts-comet-*`, `--ts-hand-*` …) read via ThemeResolver. Extends KIT-17 | L |
| KIT-C2-3 | token (C#) | Light/TsLight.cs:421 (`: 2f`) vs Effects/Comet/TsComet.cs:16,69 (`DefaultWidth = 3f`); TsLight.cs:337 (`: 24f`); Surfaces/TsRoughFrame.cs:199 (`: 3`) vs Components/TsRing.cs:13 (`_gap = 2f`) vs Surfaces/TsHalo.cs:39 (`_radius = 16f`) | The same token has different fallbacks per reader: `--ts-live-comet-width` falls back to 2 px in TsLight and 3 px in TsComet (the doc comment on TsComet says «3 when the look names none»); `--ts-focus-gap` falls back to 3 in TsRoughFrame and 2 in TsRing; the live surface's radius falls back to a literal 24 where the token `--ts-radius-xl` is read just before. A theme without the token draws a different comet and ring per part. | one fallback per token (theme default) or no fallback | S |
| KIT-C2-4 | dup | Surfaces/TsRoughFrame.cs:60,156-157 vs Effects/Comet/CometRule.cs:12 | `CometTailShare = 0.22f` is a second copy of `CometRule.TailShare = 0.22f`; changing one leaves the other. Also two comet drawers (the RimSweep shader through TsLight.cs:275, and the Painter2D `TsComet`) plus the read-along's third use of `CometRule.AlongTail` (ReadAlongBandRule.cs:148). | `CometRule.TailShare` only | S |
| KIT-C2-5 | dup / C# | Shared/UIAccessibility.cs:20 (sRGB piecewise); Theme/Rules/GlassRule.cs:71-84 (piecewise on 0-255); Surfaces/HandShapeRule.cs:82 (Unity `.linear`); Surfaces/VolumeRule.cs:96 (`GammaToLinearSpace`); Buttons/ButtonStateRule.cs:80; LookKit/Tone.cs:76 (grep) | Six relative-luminance functions with three different formulas, each feeding a «dark or light» decision with its own threshold: TsHalo.cs:76 (`ButtonStateRule.Luminance(ink) > 0.5`), GlassRule.cs:47 (`< 0.18`), HandShapeRule.cs:80 (ground vs ink). The same colour can be «dark» for the glow and «light» for the glass. Colour text is parsed three ways too: ThemeTableRule.cs:92 (`#RRGGBB@a`), VolumeRule.cs:188-202 (`#`, `rgb()`, `rgba()`), `ColorUtility` (VolumeRule.cs:192). | one `Luminance` and one `ThemeMode.IsDark` flag from the theme; one colour parser | S |
| KIT-C2-6 | dup / C# look | Effects/UiEffects.cs:30,201-207; Nav/TsNavBar.cs:602 (grep); Light/TsLight.cs:395,423-428 | Three readers walk the parents looking for a `ts-style-*` class to learn the style; TsLight hard-codes the style name `"balloons"` for the ✦ at the comet head (a look branch by style name in C#). `ThemeController.StyleShown` (ThemeController.cs:118) already holds the answer. | one `ThemeController.StyleOf(element)`; the ✦ as a theme option (`--ts-comet-star`) | S |
| KIT-C2-7 | dup | Type/TsSkeleton.cs:14,50-72; TsSpinner.cs:15,32-61; TsTiles.cs:17,55-89; Type.uss:29,78,93 | Three loaders carry the same Retime/Stop beat code (read `--ts-duration-slower`, toggle a class every beat, still under Reduce Motion) and the same `BeatToken` constant three times. Type.uss declares `--ts-loader-beat` on each loader «so the element is told when its style resolves», but C# never reads it (it reads `--ts-duration-slower`): a dead declaration. | one `TsLoader` base (beat, still, retime) | S |
| KIT-C2-8 | element | Timeline/Timeline.uss:89-91,97-99,182-198,210-212,130-144; TsTimeline.cs:397-398 vs :93,159 | In one component, lane labels are `TsText` (title/body, TsTimeline.cs:159) but the event date and title are plain `Label`s (:397-398). The sheet then restates size/weight on the `TsText` parts (`.ts-timeline__label` bold body size, `.ts-timeline__name` caption size): a kit class overridden by its own consumer, so the TsText role no longer decides the look. The «now» tag is a `TsText caption` turned into an accent pill by the sheet (bg accent, pill radius, bold, `--ts-timeline-tag-text` 11 px; KIT-11) = a 7th pill beside KIT-27's six. | TsText roles (+ weight option); TsBadge accent form for the tag | M |
| KIT-C2-9 | token | Timeline.uss:51-54,164,204 (radius from `--ts-timeline-now` / `--ts-timeline-dot`); Type.uss:31-33,79-82,103-104,55-58,64-67,72-73,90,119 | Radii taken from size tokens (circle = size) instead of `--ts-radius-round`; `border-radius` shorthand mixed with the four longhands in one sheet (:51-54 vs :164). Layout tokens borrowed for another purpose: the spinner's size is `--ts-icon-button-m`, its ring `--ts-segment-height`, the skeleton picture `--ts-chrome-disc`, a tile `--ts-space-5` (as KIT-31, in Type.uss). Percent/angle literals: `74%`, `-37%`, `38%`, `24%`, `28%`, `60%`, `±4deg`, `360deg` (KIT-16 lists 72-73, 90 only). | `--ts-radius-round`; `--ts-loader-size` / `--ts-loader-ring` tokens | S |
| KIT-C2-10 | dup | Timeline.uss:65-82 (`__card`), :13-20 + :168-174 (rail, event-rail), :48-58 + :160-166 (ring, dot) | Three more copies the duplicate lists in section C of `audit_kit.md` miss: a card (border, radius m, bg surface-2; the now lane re-skins it with `--ts-chosen-border` + `--ts-accent-ring`: a local «chosen» kind) — add to KIT-24; two line parts — add to KIT-26; ring and dot with their own size tokens — add to KIT-28. | TsPanel card kind + `chosen`; TsProgress thin; TsStatusDot | M |
| KIT-C2-11 | dup | Timeline/TsTimeline.cs:338-356 vs Surfaces/TsRoughFrame.cs:267-287 (dashed line, two painters); Components/TsRing.cs:42-47, Type/TsReadAlong.cs:419-429, Surfaces/TsHalo.cs:156-171 (the rounded-rect Painter2D path, three copies); TsHalo.cs:115-123 (7 bands) vs Talk/TsVoiceRecorder.cs:259-275 (10 bands) (soft glow, two painters); Effects/Celebrate/CelebrateEffect.cs:119-134 («its own Painter2D band, not TsLight's moving light»), TsLight RimSweep, TsVoiceRecorder glow (three «light» painters); TsHalo.cs:208-228 (own Painter2D gold ticks) beside `TsIcon("sparkles")` (TsLight.cs:264) and `TsIcon("spark")` (TsBubble.cs:44) (UiIcons.cs:39,62: two keys for one ✦) | Own glyphs and shapes the brief asks to route through one kit part; the painters differ only in numbers. | one `PaintKit` (round rect, dash, soft glow); one ✦ icon key | M |
| KIT-C2-12 | dup | Timeline/TsTimeline.cs:263-270 (own `DateTime.Now.Ticks` tween with `1-(1-t)^3`); Theme/Rules/GeneratedSheetSpec.cs:64-78 (`EaseCurves`); Motion/UiMotion.cs:70-71 (`EasingOf`); Rules/Effects/EffectCurveRule.cs (the kit's curves, used by ReadAlongBandRule.cs:117, UiEffects.cs:54) | Four definitions of «ease-out-cubic» and friends: the timeline's glide ignores the effects driver, the theme's `--ts-ease`, and the USS transition; it runs a per-frame loop (`Every(0)`) on a wall-clock tick. | `UiEffects.Driver` (a play on the scroll) with the theme's ease | M |
| KIT-C2-13 | skeleton / C# | Timeline/TsTimeline.cs:127 (public `ReduceMotion` the client sets); Talk/TsVoiceWave.cs:57 (same); Type/TsReadAlong.cs:37 (`ThemeController.Motion`); Light/TsLight.cs:212-215 (`Reduced` func → `UiMotion.MotionNow().Reduce`); Type/TsSkeleton.cs:53, TsSpinner.cs:35, TsTiles.cs:57 (`TsParts.LoopsStill`) | Reduce Motion is read four different ways. Two parts (Timeline, VoiceWave) only follow it if the client remembers to pass a bool; a client that forgets plays full motion for a Reduce Motion visitor. Calm is not separated from Reduced in the timeline (it only has one bool). | one `UiMotion.MotionNow()` read inside the part | S |
| KIT-C2-14 | C# / dup | Surfaces/TsRoughFrame.cs:186 (`HandLine.For(ThemeController.Load(DefaultThemeKey))`); Effects/UiEffects.cs:21; Motion/UiMotion.cs:57-58; Theme/ThemeController.cs:80-176 (every setter `Load(DefaultThemeKey)`) | TsRoughFrame reads the balloon material's `volume` option from the default theme asset while it already holds the element's resolver (`TryResolverFor`, :182); UiEffects builds its library from the default asset. `TryResolverFor` honours any `ts-theme-<key>` class (ThemeController.cs:288), so the kit is half multi-theme: a root with another key resolves its tokens from that theme but its hand volume and effects from `default`. | read through the element's resolver | S |
| KIT-C2-15 | component | Effects/Celebrate/CelebrateEffect.cs:73,140-153,77,21 | The gold seal is drawn as a square (four corners) round the element: `DrawSeal` ignores the host's corner radius, so on a rounded card or chip the stroke cuts the corners. The glow `new TsHalo { Shape = Box }` gets no `Radius` (TsHalo.cs:39 default 16f), so it does not follow the host's either. The «In place» / «Yes!» words are plain `Label`s (:77). `Roles` (:21) repeats the keys of `ButtonStateRule.RoleHue`. Literals `0.06`, `0.25`, `0.04` in the draw code. | TsHalo with the host's radius; a rounded-rect stroke; TsBadge for the chip | M |
| KIT-C2-16 | token | Shared/UIAccessibility.cs:63 (`44f`); Path/PathLineView.cs:239 (`MinTarget = 48f`, comment «the theme's --ts-touch-target» but never read); Buttons/AvatarBadgeRule.cs:26 (`TargetFloor 44f`, grep); Shared/ScreenBandRule.cs:127 (`Math.Max(22, …)`); Talk/TsVoiceRecorder.cs:355 (reads the token, falls back to 44) | One finger target, four numbers (44, 48, 22, theme). PathLineView's press band is 48 while the theme says what a target is. | `--ts-touch-target` | S |
| KIT-C2-17 | element | Path/PathLineView.cs:220-227,23,172 | New beyond KIT-4: the step between path parts is a text `›` in a `Label` (`StepWords`) where `TsChevron`/`TsIcon("chev")` exist; a cut part fades by writing `<alpha=#xx>` per glyph into rich text (:172, `FadeWidth = 36f`), a second fade mechanism beside LookKit's FadeEdge painter used by TsPanelBar/TsChipRow. Width is re-measured with `MeasureTextSize` per glyph (:169, O(n²) on every layout). | TsChevron separator; the shared fade part | M |
| KIT-C2-18 | surface / C# | Path/PathListView.cs:19,245-257,123,234-242,94-100,115-116 | `BottomRoom = 96f` literal; the panel is placed by inline `style.top/left/width/maxHeight` and followed by a 16 ms poll (`Every(16)`) while open (a USS layout would not need it); `IconOf(kind)` maps domain page kinds (`card`, `gallery`, `item`, `viewer`, `story`, `game`) to icon keys inside the kit; the themed root is found by the string `"ts-app"`; `catch (ArgumentException)` swallows a router without the path overlay. (KIT-21/22 cover the panel's look.) | a placed panel part with a safe-area token; kind→icon in the domain's PathRow | M |
| KIT-C2-19 | dead code | Motion/EnterExitPreset.cs:55-58,45; EnterExitPresetRule.cs:68-69,92-93; EnterExitPlan.StartClass/EndClass (EnterExitPreset.cs:90-91); Theme/ThemeAsset.cs:175 | `StartClass`/`StartClassRight`/`EndClass` (`ts-enter-*`, `ts-exit-*`) have no rule in any `.uss` (grep over Assets: none) and UiMotion no longer adds them (UiMotion.cs:8-11 delegates to UiEffects); only tests read them (EnterExitPresetRuleTests.cs:36-37,155-156). Stale comments: «as the USS-transition player reads it» (EnterExitPreset.cs:45); the shadows tooltip says «tinted 9-slice child» while TsVolume draws a mesh (TsVolume.cs:83-100). | delete the class names and plan fields; fix the comments | S |
| KIT-C2-20 | dup | Light/TsLight.cs:8-17 vs Surfaces/TsPanel.cs:69, Talk/TsBubble.cs:74, Card/Runtime/Sheet/Screen/BlockStackView.cs:353 (grep) | TsLight is described as «the ONE owner of the light materials», yet three owners create their own instance: each makes its own material copies, a 33 ms schedule and a `ModeChanged` subscription. Every Live bubble or panel adds one. | one TsLight per root (a static or per-panel owner) | M |
| KIT-C2-21 | dup / element | Talk/TsChoice.cs:34-66; Talk/TsBubble.cs:26-29,129-150; Talk/TsVoiceRecorder.cs:30-44,35,39,44,42,80,229 | (a) A TsChoice option is a second TsListRow: `Button` base with its class removed, icon disc, words, sub-line, trailing check mark, a `__opt--on` chosen state. (b) The Premium bubble tail is a Painter2D triangle in C# (`DrawTail`), the Playful tail is TsRoughFrame's: two tail implementations, one not from the theme. (c) The recorder has its own pill (`_pill`, `_lock`, each with frame and volume), its own dot (`_dot`, `_pillDot`: an 8th dot beside KIT-28), five plain `Label`s (`_title`, `_hint`, `_time`, `_pillTime`, `_pillWords`), arrow hints as raw icons (`TsIcon("back")`, `("up")`: KIT-36), and a `BlurPx = 6f` literal with inline `sibling.style.filter` while the theme already holds a blur token (`ChosenBlurRule.Token`, TsHalo.cs:127). | TsListRow `chosen` for the choice; TsBubble tail as a kit part; TsBadge/TsStatusDot/TsText; blur token | M |
| KIT-C2-22 | token | Talk/TsVoiceWave.cs:24,129; Talk.uss:185; TsRoughFrame.cs:17-35 (`--hand-*`); TsVolume.cs:14 (`--vol`); Type.uss:29 (`--ts-loader-beat`) | Component-private custom properties outside the theme names (`--wave-rest`, `--hand-*`, `--vol`): the contract between a USS rule and a C# part, not in the generated theme, so they are invisible to the App tab's token pages. `TsVoiceWave.Draw` reads `Time.realtimeSinceStartup` directly (:129) where TsVoiceRecorder, TsLight, TsReadAlong inject a `Clock`. | theme-declared tokens; an injected clock | S |
| KIT-C2-23 | skeleton (layering) | Ui/Screens/ScreenRegistries.cs:10-293; PagePlace.cs; PagePlaceRule.cs; ScreenRouter.cs; ServicesUiRegistrations.cs:17; Show/ShowNode.cs; ShowTarget.cs:17,28-32; ShowTargetRegistry.cs; Shared/ScreenBandRule.cs; ScreenUIHit.cs; PinchRule.cs; TwoFingerPinch.cs:10; TapRule.cs; TextBoxes.cs; SafeAreaHelper.cs; FontKeyLibrary.cs; SpriteKeyLibrary.cs; Cues/UiCueService.cs; Path/LongPress.cs | 19 of the 73 files are not kit parts: router and section registries (screens, overlays, `PathRow`), the wall's world place, the show-target address language (prefixes `poi:`, `s:`, `b:`, `m:`, `d:`, `p:`, `w:` and the names «the Card domain», «the Media domain», «the Wall domain», ShowTarget.cs:28-32), AR/world hit tests, gesture rules whose «first client» is Media's gallery (TwoFingerPinch.cs:10), the Downloads section, marker font/sprite libraries. They sit in the App-tab kit folder, so the kit assembly depends on the domains by name. `SpriteKeyLibrary.NormalizeKey` / `CopyFrom` are copied into FontKeyLibrary (self-declared, FontKeyLibrary.cs:8-12). | move to Services/Runtime/Navigation, Show, Gestures, Libraries | M |
| KIT-C2-24 | token / data | Theme/Rules/GeneratedSheetSpec.cs:162-170 (`EntryHelloSize 40`, `EntryFigureSize 180`, `EntryTitleCompact .85`, `EntryFigureCompactThumbs 1.5`, `--ts-entry-*` family); Theme/Rules/ScreenFormatRule.cs:118-119,121-126; Theme/ThemeAsset.cs:227-235 | The theme generator holds the Start/Hello page sizes as C# constants and writes a domain-specific token family (`--ts-entry-title`, `-hello`, `-figure`…) into the kit theme; the title-size list names «hero», «quote», «dropcap» etc. in C#; the four formats' widths (560/640/880/348/300 px) exist in `ScreenFormats.Defaults()` and again in the asset; default font keys (`fraunces_semibold`, `atkinson_next_*`) are C# field defaults. | Theme asset rows (formats, entry sizes, fonts) only | M |
| KIT-C2-25 | dup | Surfaces/TsMaterial.cs:12,19,35-40 vs Theme/ThemeAsset.cs:42,309-320 | A fourth surface-kind list beside KIT-25's three: TsMaterial's C# `Kinds` (5) vs the asset's Materials (Glass, Solid, Ink, Balloon, Paper, Wood, Brass, Photo scrim: 8) each with its own `cls`. `ClassOf` maps by string surgery (`Replace("-lip","--lip")`), and the `frame` kind adds a tape element from C#. | one list, from the asset | S |
| KIT-C2-26 | dup | Shared/SafeAreaHelper.cs:63-100 (`ApplyAsOffsets`, `ApplyToRoot`); Theme/Rules/ScreenFormatRule.cs:45-60,96,193 (`SafeInsets`, `ScreenFormatNow.Insets`); Shared/ScreenBandRule.cs:28-42 (`ScreenInsets`) | The safe area is carried in three struct types and two apply paths (padding vs offsets) with conversions between px and dp in two places. | one `SafeInsets` | S |
| KIT-C2-27 | token | Surfaces/TsVolume.cs:42-43,78; Surfaces/VolumeRule.cs:61-83,188-202; Theme/Rules/GeneratedSheetSpec.cs:293 | Premium's depth is the one look that bypasses USS: shadow recipes are kept as text tokens (`--ts-<kind>-volume`/`-drop`), parsed with a CSS-like parser on every refresh and drawn as mesh quads; the sheet never writes them (`InUss` false). The part also branches on `QualitySettings.activeColorSpace` (TsVolume.cs:78). The recipe text cannot be previewed or checked by USS or the App tab's colour rows. | structured shadow tokens (offset, blur, spread, colour roles) | M |

## C2. Counts
- Files read in full: **73** (10,657 lines); files with ≥ 1 new finding: **58**; «no new finding»: **15**.
- New findings: **27** (KIT-C2-1..27). By primary level: token 8 (1, 2, 3, 9, 16, 22, 24, 27) · dup 9 (4, 5, 7, 10, 11, 12, 20, 25, 26) · C#/look dup 2 (6, 14) · element 3 (8, 17, 21) · component 1 (15) · surface 1 (18) · skeleton 2 (13, 23) · dead code 1 (19). Sizes: S 11 · M 14 · L 1 (KIT-C2-2) · 1 mixed S/M counted M.
- Section B claims re-checked while reading: «every var() defined» and «no hex in USS» hold for the two USS files read here (Timeline.uss, Type.uss use only `var(--ts-…)`, 0, %, deg and the literals listed in KIT-C2-9).

## F2. Files read in full, with result
Paths under `Runtime/Ui/`.
| file | result |
|---|---|
| Components/Surfaces/HandShapeRule.cs | KIT-C2-2, 5 |
| Components/Surfaces/Light/LiveStateRule.cs | KIT-C2-2 |
| Components/Surfaces/Light/TsLight.cs | KIT-C2-2, 3, 6, 11, 20 |
| Components/Surfaces/SheetDrag.cs | no new finding |
| Components/Surfaces/SheetMotion.cs | no new finding |
| Components/Surfaces/SheetStopRule.cs | no new finding |
| Components/Surfaces/TopBarRule.cs | KIT-C2-2 |
| Components/Surfaces/TsHalo.cs | KIT-C2-1, 2, 3, 5, 11 |
| Components/Surfaces/TsHills.cs | no new finding |
| Components/Surfaces/TsMaterial.cs | KIT-C2-25 |
| Components/Surfaces/TsRoughFrame.cs | KIT-C2-2, 3, 4, 11, 14, 22 |
| Components/Surfaces/TsVeil.cs | no new finding |
| Components/Surfaces/TsVolume.cs | KIT-C2-22, 27 |
| Components/Surfaces/VolumeRule.cs | KIT-C2-5, 27 |
| Components/Talk/TsBubble.cs | KIT-C2-20, 21 |
| Components/Talk/TsChoice.cs | KIT-C2-21 |
| Components/Talk/TsVoiceRecorder.cs | KIT-C2-2, 11, 21 |
| Components/Talk/TsVoiceWave.cs | KIT-C2-2, 13, 22 |
| Components/Talk/VoiceRecorderRule.cs | no new finding |
| Components/Timeline/Timeline.uss | KIT-C2-8, 9, 10 |
| Components/Timeline/TsTimeline.cs | KIT-C2-8, 11, 12, 13 |
| Components/TsRing.cs | KIT-C2-2, 3, 11 |
| Components/Type/DisplayFitRule.cs | no new finding |
| Components/Type/ReadAlongBandRule.cs | KIT-C2-2 |
| Components/Type/TsMark.cs | no new finding |
| Components/Type/TsReadAlong.cs | KIT-C2-2, 11, 13 |
| Components/Type/TsSkeleton.cs | KIT-C2-7, 13 |
| Components/Type/TsSpinner.cs | KIT-C2-7, 13 |
| Components/Type/TsTiles.cs | KIT-C2-7, 13 |
| Components/Type/Type.uss | KIT-C2-7, 9 |
| Cues/UiCueService.cs | KIT-C2-23 |
| Effects/Celebrate/CelebrateEffect.cs | KIT-C2-11, 15 |
| Effects/Comet/CometRule.cs | KIT-C2-2, 4 |
| Effects/Comet/TsComet.cs | KIT-C2-3, 4 |
| Effects/EffectHandle.cs | no new finding |
| Effects/UiEffectDriver.cs | no new finding |
| Effects/UiEffects.cs | KIT-C2-6, 14 |
| Motion/EnterExitPreset.cs | KIT-C2-19 |
| Motion/EnterExitPresetRule.cs | KIT-C2-19 |
| Motion/UiMotion.cs | KIT-C2-12, 14, 19 |
| Path/LongPress.cs | KIT-C2-23 |
| Path/PathLineView.cs | KIT-C2-16, 17 |
| Path/PathListView.cs | KIT-C2-18 |
| Screens/PagePlace.cs | KIT-C2-23 |
| Screens/PagePlaceRule.cs | KIT-C2-23 |
| Screens/ScreenRegistries.cs | KIT-C2-23 |
| Screens/ScreenRouter.cs | KIT-C2-23 |
| ServicesUiRegistrations.cs | KIT-C2-23 |
| Shared/FontKeyLibrary.cs | KIT-C2-23 |
| Shared/PinchRule.cs | KIT-C2-23 |
| Shared/SafeAreaHelper.cs | KIT-C2-23, 26 |
| Shared/ScreenBandRule.cs | KIT-C2-16, 23, 26 |
| Shared/ScreenUIHit.cs | KIT-C2-23 |
| Shared/SpriteKeyLibrary.cs | KIT-C2-23 |
| Shared/TapRule.cs | KIT-C2-23 |
| Shared/TextBoxes.cs | KIT-C2-23 |
| Shared/TwoFingerPinch.cs | KIT-C2-23 |
| Shared/UIAccessibility.cs | KIT-C2-5, 16 |
| Show/ShowNode.cs | KIT-C2-23 |
| Show/ShowTarget.cs | KIT-C2-23 |
| Show/ShowTargetRegistry.cs | KIT-C2-23 |
| Theme/Rules/BrightLightRule.cs | no new finding |
| Theme/Rules/GeneratedSheetSpec.cs | KIT-C2-12, 24 |
| Theme/Rules/GlassRule.cs | KIT-C2-5 |
| Theme/Rules/GlowRule.cs | KIT-C2-1 |
| Theme/Rules/ScreenFormatRule.cs | KIT-C2-24, 26 |
| Theme/Rules/ThemeCellRule.cs | no new finding |
| Theme/Rules/ThemeTableRule.cs | KIT-C2-5 |
| Theme/ThemeAsset.cs | KIT-C2-19, 24, 25 |
| Theme/ThemeAssetTable.cs | no new finding |
| Theme/ThemeController.cs | KIT-C2-13, 14 |
| Theme/ThemeResolver.cs | no new finding |
| Theme/ThemeTable.cs | no new finding |

Note on «no new finding»: SheetDrag, SheetMotion, SheetStopRule, VoiceRecorderRule, DisplayFitRule, ThemeCellRule, ThemeAssetTable, ThemeResolver, ThemeTable, EffectHandle, UiEffectDriver, BrightLightRule are pure logic or data plumbing; their constants are behaviour numbers (flick, hold, slop), not look values, and are not flagged. TsVeil.cs and TsMark.cs use the kit correctly (TsMark.cs:17 `TsText`; TsVeil is the one veil, as KIT-37 says).
