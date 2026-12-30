# U-KIT-LAYERS · K2 (L3 elements) · W1 findings
Slice files (under `TileStories/Assets/Framework/Services/Runtime/Ui/Components/`): `Buttons/*` (TsAvatarButton, TsButton, TsButtonStack, TsIconButton, TsPressable, TsStatusDot, TsTap, ButtonStateRule, ButtonStates, AvatarBadgeRule, AvatarSlots, Buttons.uss) · `Chips/*` · `Fields/*` · `Icons/TsIcon.cs`, `Icons/TsIcons.cs` · `Timeline/TsPeriodKey.cs` · `Messages/TsProgress.cs`, `Messages/TsRingMark.cs` (+ their selectors in Messages.uss) · `Controls/*` · `Helpers/TsStars.cs`.
Checked against acceptance 1-5 and checklist 6-47. Code only, nothing compiled. kit_lint/token_lint: no hit in these files.

## Changes (2)
- `Chips/TsChipRow.cs:14-15,33,39-44` + `Chips/Chips.uss:42,53`: the chip row's far-edge fade painted its own colour `--ts-chiprow-fade: var(--ts-bg)` (opaque page colour: a solid strip over glass; checklist 6/24/26) → the kit's one fade colour, the L1 `TsFade` owner's `--fade-colour` at `--fade-colour-alpha` (the fade element carries `ts-fade`; it reads `TsFade.ColourProperty`/`ColourAlphaProperty`; its own place stays by the more specific `.ts-chiprow > .ts-chiprow__fade`, `left: auto`). Name `--ts-chiprow-fade` removed from Chips.uss (no other reader in code or tests). Screens: every chip row that overflows (Find/search chips, filters, Media chips, Level4/Pages/Sheet/Situations/V11 demo pages). `SurfaceCensus`/`GlassSeenSceneTests` already exempt `ts-fade`.
- `Controls/Controls.uss:38,45`: Playful switch track hand face `--hand-face: var(--ts-line)` (off) and `var(--ts-accent)` (on) wrote the face apart from the pick (checklist 25 style twin: an opaque line-colour face in Playful only) → `--hand-face: var(--ts-clear)`; the face is the pick `--ts-el-switch-track` (sunk) / `--ts-el-switch-on` (sunk chosen) worn by the track volume in every style; the hand frame keeps the line and the lip (raised effect). Screens: Settings and every page with a TsSwitch, in Playful.

## Not fixed: needs a missing token or kit part (W4 / K1)
- `Buttons/TsStatusDot.cs:148` beat shares `0.8f / 0.6f / 0.3f` per status (ok/look/gone) × `--ts-duration-pulse`: motion values outside tokens (15). Needs 3 tokens (K1, theme), then read them here. Screens: status dots (Settings downloads, wall rows, gallery Marks).
- `Buttons/TsAvatarButton.cs:23,65` own 33 ms frame ticker for the Think ring; the same 33/16/60 ms tickers sit in HelperBeacon, TsOpenRow, TsNavBar, TsVoiceWave, CelebrateEffect, PathListView (15). Needs one kit frame-time constant/ticker (UiMotion, K1).
- `Buttons/AvatarBadgeRule.cs:53` `OutContrast = 3.4f` (and `EdgeIndicatorView.ContrastMin = 3f`): contrast floors as literals; needs one accessibility contrast token/constant (UIAccessibility, K1).
- `Buttons/Buttons.uss:140,158` avatar face crop `top: 7%; height: 132%` and badge icon `58%`: picture/icon shares as literals (14); need avatar tokens (K1).
- `Icons/TsIcon.cs:26,160` `_baseStroke = 2f` unthemed fallback repeats a number of `--ts-icon-stroke` (3); keep as fallback or read `KitTheme.Number(StrokeToken)` once K1 confirms it is safe without a theme (EditMode).
- `Helpers/TsStars.cs:81` inner-star share `0.48f`: shape geometry literal; token if the developer wants it tunable.
- `Messages/Messages.uss:225-228,246-248` (TsProgress segments and time spans) paint their own `--ts-progress-track` / `--ts-accent` / `--ts-ink-2`, while the bar wears picks `--ts-el-progress-track` (sunk) / `-fill` (flat chosen) (24 partial owner). Fix = segments and spans wear the same picks; the «current» segment (`--ts-ink-2`) has no pick → needs a pick row (K1) or a developer decision with prints. Screens: steps progress (Guide/Games), media time bar.
- `Media/Media.uss:286` restyles `.ts-progress__track` from Media with `--ts-media-progress-track` (rgba white .45, one value in all looks) (9 skin override, 23 look-blind): owner K3/K4 (Media L4) → an «over media» role of TsProgress in the kit.
- `Buttons/Buttons.uss:56-60` Playful system-tone button: glass hand face + its own `--hand-face-alpha: var(--ts-surf-glass-a)` while the same button has no face in the other styles (TsButton.ShowState → `TsSurface.Bare`) (13/25). Developer decision with prints: a notice's button raised (glass + lip in all looks) or bare (all looks). The repeated glass alpha belongs to K1's `TsRoughFrame` (plan §0 C).
- `Buttons/Buttons.uss:204` balloon face: already the glass tint (plan row 4, done by K1); its `--hand-face-alpha: var(--ts-surf-glass-a)` repeat waits for the same `TsRoughFrame` change.

## Redundant names (listed, not deleted)
- `TsField.Material` / `Materials {glass, solid}` and `TsField.Lift` / `Lifts {raised}`: they only add `ts-field--material-*` / `ts-field--lift-raised`, which no USS reads; no runtime caller (Lift only in `GestureClientPrintsTests.cs:101`, `TsVoiceRecorderViewTests.cs:73`). Remove after those tests drop `Lift`.
- `.ts-chiprow` custom property `--ts-chiprow-fade` (removed above; nothing else read it).

## Look setters of L3 parts used by callers (for the caller's slice, not changed here)
- `TsIconButton.Group =`: `Card/Runtime/Sheet/Screen/SectionSheets.cs` (C1), `Wall/Runtime/Panel/World/WorldPiece.cs` (C3), `ComponentGalleryLevels.cs` (K5), `TsNavBar.cs` (K3/K4).
- `TsIconButton.LabelRole/LabelWeight/Light`: `Nav/SubRowView.cs` (K3/K4). `HaloShape`: `Balloon/TsPlaceFloat.cs`. `Face`/`FaceHeld`: `Balloon/FullBalloonView.cs`. `HeadPick`: `Page/TsTopBar.cs`. `TsButton.OwnPick`: `Messages/TsTransfer.cs` + Editor rows (App tab, allowed).

## Checked, kept (no change)
- Every L3 face is worn through its pick (`ButtonStates.Wear/WearDisc` → `TsSurface.Wear` → TsVolume, the one glass + raised/sunk by pick): TsButton, TsIconButton, TsChip, TsField, TsSegmented, TsSlider, TsSwitch, TsPeriodKey, TsProgress bar. Avatar disc/badge: `TsSurface.Glass`; selected disc and accent badge = CTA accent; `--ts-wall-mark` badge on lit states = mark.
- C# `style.*` sets in the slice are geometry from tokens (hit slop, avatar size from `AvatarBadgeRule`, measured min-widths, progress spans, switch pill radius from height), not look values. Text weights set inside the elements are their own states (chosen → bold), kept in the owner.
- Raw `TextField`/`Toggle`/`Slider`/`ScrollView` only inside their kit wrappers (TsField, TsSwitch, TsSlider, TsChipRow).

## W3 (after the W2 kit audit)
Changes (6), code only, nothing compiled:
- `Chips/TsChipRow.cs` + `Chips/Chips.uss:53-54` (audit K2 l.10 and l.35, checklist 1, 6, 11, 26): the W1 fade was still a painted strip on a raw ScrollView → the row scrolls in the kit's `TsScroll(ScrollViewMode.Horizontal)` (the `Scroll` property keeps its name and type `ScrollView`) and its chips fade by alpha with `TsScroll.MaskFade(contentContainer, Mask.Edges)` (FadeEdgeRule, MD-170); `FadeOff` → `Mask.Off`. The painter, the colour read and `.ts-chiprow--over/--end/--fade-off > __fade` rules are gone; the empty `fade` element (`ts-chiprow__fade`, `display: none`) stays only because tests name it (redundant, W4).
- `Buttons/TsStatusDot.cs:58` + `Messages/Messages.uss:134-135` (audit l.32, item 26): the stop dot painted `--ts-surface` (opaque) and its on state `--ts-accent` → it wears the dot pick `--ts-el-dot` like the event dot (the one glass raised; chosen when on); USS bg clear; edge line, sizes and the soft halo kept. Screens: sub-row stop dots, wall rows.
- `Messages/TsProgress.cs:174-175,276` (audit l.34, item 34): time-bar span names cut by `Ellipsis` → a name that does not fit its span drops whole (`Measure` ≤ span width, else hidden). Screens: media time bar chapters.
- `Messages/TsProgress.cs` `WearParts` + `Messages/Messages.uss:216-227,245-247` (my W1 open item, 24 partial owner): segments and time spans now wear the bar's picks (`--ts-el-progress-track`, read segment and span fill `--ts-el-progress-fill`) through `ButtonStates.Wear`, hooked on attach and look change; own `--ts-progress-track` / `--ts-accent` backgrounds removed. `span[0]` → `span.Q(className: "__span-fill")` (the pick inserts volume children). The current segment keeps `--ts-ink-2` until K1 adds its pick (needed row: `--ts-el-progress-now`). Screens: story chapters, steps (Guide/Games), media time bar.
- `Buttons/TsAvatarButton.cs:10,41-64,123` (audit l.36, item 11): raw `Button` + own `TsTap.Hook` → `TsPressable` base (`base(Block, clicked)`: still click, `Presses(_disc)` gives the same `Answer`); `State` is `new AvatarState State` (hides TsPressable's button state; callers unchanged).
- `Fields/TsField.cs` (W3 rule: no decision on record → removed): `Material` / `Materials {glass, solid}` and `_material` deleted (no caller, no USS, no UXML). `Lift` kept (2 tests set it; no USS reads its class) → W4 drops it with `GestureClientPrintsTests.cs:101`, `TsVoiceRecorderViewTests.cs:73`.

Waits for K1 (its token / type role names in `U-KIT-LAYERS.K1.md`, none written yet when this ran):
- weight by argument (audit l.31): `TsButton.cs:72`, `TsChip.cs:132`, `TsField.cs:29`, `TsSlider.cs:90`, `TsIconButton.cs:25` → the type roles K1 adds; then those lines go.
- numbers → tokens: `TsStatusDot.cs:148` beat shares, `TsAvatarButton.cs:23` frame tick (one kit ticker), `AvatarBadgeRule.cs:53` contrast floor, `Buttons.uss:140,158` avatar shares, `Messages.uss:87` disc mark 55%, `TsIcon.cs:26` stroke fallback, `TsStars.cs:81` inner share, `TsAvatarButton.cs:224` Think arc start 130°.
- the current-segment pick (above).

For W4 (shared/test files, not edited by fixers):
- `ComponentKitViewTests.cs:860-870` `ChipRow_FadesOnlyWhileItOverflows` asserts the painted `fade` element (display flex, `--ts-space-6` wide): rewrite to the alpha fade (last visible chip opacity < 1 while over, all 1 when it fits); then delete `_fade` / `ts-chiprow__fade` and `GlassSeenSceneTests.cs:516`.
- `token_lint --baseline` for the removed `--ts-chiprow-fade` (K1 note).
- Check: `TsScroll.MaskFade` writes chip `style.opacity`; a disabled chip's USS opacity is overridden while it is faded.
