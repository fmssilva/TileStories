# U-KIT-LAYERS-2 · K0 (kit_lint rules, baseline, kit catalogue, chrome over content c, chosen-in-well 3, flush sunk-bar buttons) · code only
Files: `tools/kit_lint.py`, `tools/kit_lint.baseline`, `tools/token_lint.baseline`, `tools/tests/test_kit_lint.py`, `proj_guides/domains/app-tab/kit.md` (generated), `valores.md`, the theme asset + generated USS, the small kit lines below.

## Status (newest on top)
- 04:30 · wave 2 done: tokens for K1/K2/K3/C asks (below), kit swaps, AUDIT_WAITING + allowances, divider Ink exempt, sheet chrome role; final regen kit.md + every lint run; compile.py 0 errors (Services.Ui, Services, Card, Editor, Editor.Tests, Tests.Runtime) · next: hand-off
- 03:05 · done: kit_lint §28 (5 rules, 11 tests green), base 1f634db proof (every audited site of the 5 categories red), K1 tokens renamed to allowed prefixes, kit.md regenerated · next: hand-off (kit.md to be regenerated again once every slice is done)
- 02:40 · done: chrome step token + TsVolume/bars, chosen-in-well 3, flush in sunk bars, K1 tokens + swaps, TsClock allowance, C2/C3 USS baseline rows
- 01:55 · started

## His picks as kit defaults
- **Chrome over content = c**: token `--ts-surf-glass-chrome` = 0.25 (4 looks; valores row, asset, generated USS, `SurfaceRule.GlassChrome` in `SurfaceRule.Tokens`). `SurfaceRule.ChromeAlpha(theme, a)` = min(1, a + step). `TsVolume`: a glass face and the top band (`_topMax`) take the step when the volume's host or an ancestor has `TsSurface.ChromeClass` (`ts-chrome`) and no ancestor has `TsSurface.OverWorldClass` (over the camera / world: the glass as it is). The role is carried by the kit bars: `TsTopBar` and `TsNavBar` constructors. **Open:** panels over content (the Guide panel over the card, the camera card) carry no role yet: their owners are C2 (`GuidePanelView`, `CameraPageView`); the clean way is a kit host role, not a page class. The page classes `ts-over-content` (Card NavBarView, PoiCardSheetView, TsScrollPage) are NOT the chrome role (they mark whole layers).
- **Chosen in a well = 3**: `--ts-el-segmented-key` = `raised n3 chosen` in the 4 looks (asset + valores); the Premium override in `Surfaces.uss` that put the glass face on a raised chosen key in a round well is gone; the ink is the kit's `.ts-surf--chosen .ts-type → --ts-on-accent`. `TsSegmented.Wear` still calls `TsSurface.Solid(key, true)`: harmless now (Solid only touches a glass face), K1 may drop it.
- **Flush sunk-bar buttons**: `TsVolume.InSunk`: a part whose nearest surface around it is sunk (command rows, period keys, segmented well) draws no outer shadow layers (relief and lines stay).

## K1 token requests (done)
`--ts-line-halo-rim-ink` (look level: Premium light `var(--ts-wall-mark)` = today's fallback, Playful light `var(--ts-shine)`, dark `var(--ts-ink)`) → `TsHalo.RimToken`, the `Dark` branch and the unused `TsHalo.Dark` removed. `--ts-cmp-readalong-head` (mode level 0.46 / 0.28) → `ReadAlongBandRule.For(mode)` (Light/Dark kept, `LookFor` gone, its one test caller switched); `-head-light/-head-dark` retired (asset, USS, K9bTokens, token_lint baseline). `--ts-cmp-avatar-badge-contrast` 3.4 → `AvatarBadgeRule.OutContrast` (allowance dropped). `TsClock.cs` BeatMs/HoldMs in `KitUseAllowances` (behaviour). Not done (client lines K1 lists: ElementTokens.uss, HeroWordsOnPicture, 94 % width, WallPanel, OnTap scrim, Azu/Guide numbers): each needs its client slice to name the reader; ask with the token name and value and I add it.

## kit_lint §28 «audited looks» (born at 0, no baseline but AUDIT_WAITING = `.ts-media-stage--solid`, his open decision)
28a button kind by caller (+ look switches Light/Line/Pill/OnScrim/Thin/Tight/Look/Selected/WellLook/PeriodLook/Context/Halo/Tone/ListPoint Size+Ink/Divider Strong+Colour, SetLook/SetDiscs/Slot size/Thumb look/TsTap look, a client putting a kit class on) · 28b TsText/TsMark Weight/Caps/Gold/LeadRule per instance (AT-146/147 row exempt) · 28c opaque ground under a picture · 28d demo page / demo sheet with no glass source · 28e look by code branch. Base 1f634db: 168 lines red, covering every audited site of these categories. Today (03:00) 40 left, listed by `python tools/kit_lint.py`:
- C1 Card: TsTap look (FunFact, QuickFacts, MediaPreview, Composed, ItemTap, CardTextView), ListElement ListPoint Ink/Size, PullQuote/OpenSection Divider.Colour, NavBarView/PoiCardSheetView OverContentClass + PaperClass, CardFlowHeader HostClass + SetLook, TakeoverView SetLook, DialogueBlockView TsBubble.ThreadClass (extra, not in the audit).
- C2: MainScreenHost OverWorldClass, EntryPageView SetLook + `Kind =` (decided EN-22/AT-109 faces: needs an act or an AUDIT_WAITING line with its id), SearchOverlayView `TsField.Context =`.
- C3: AudioPiece TsDots.OnScrim, ModelPiece StageSolid class (his solid decision), OnTapView/OnTapScrimRule mode branch.
- K1: TsField.cs:272 `_ask.Kind = send ? "main" : null` (→ Act).
- K2: TsStage OnScrim, TsBubble Thumb look, TsGrabber/PathLineView TsTap look, TsPlaceFloat Dark feed, TsHelperFigure/TsHelperArrow/HelperBody playful branches, CelebrateEffect "cta", CelebrateRule playful counts, Media.uss `.ts-media-tile--stage`, Page.uss illustration tile/disc.
Extras beyond the audit lines (the rules found them): DialogueBlockView, TsGrabber, PathLineView, HelperBody, TsHelperArrow, CelebrateRule, TsStage, illustration__disc.

## Wave 2 (tokens, swaps, lint lines)
**Tokens added** (asset + generated USS; theme_values 0 differences, token_lint 0). Shared numbers unless marked:
- durations `--ts-duration-demo-beat` 0.6 s, `-demo-hold` 2.4 s, `-mascot-jump` 0.576 s, `-mascot-fade` 0.2 s.
- lengths `--ts-cmp-bar-width-share` 94 %; Card's ElementTokens: `--ts-el-gap` (→ space-4), `-gap-tight` (space-1), `-gap-heading` (space-2), `-gap-section` (space-6), `-page-inset` (space-4), `-page-bleed` -16 px, `-space-s` (space-4), `-space-m` (space-6), `-space-l` 48 px, `-touch` (→ `--ts-touch-target`), `-gap-media` (space-5), `-media-radius` (radius-m), `-page-top-bleed` -24 px, `-media-overscan-start` -10 %, `-media-overscan-size` 120 %, `-carousel-cell` 280 px, `-carousel-gap` 10 px, `--ts-page-card-gap` 10 px; `--ts-demo-stage-s` (→ `--ts-pill-min-width`).
- numbers `--ts-preview-max` 0.5, `--ts-preview-picture-min` 120; `--ts-cmp-azu-width` 76, `-azu-height` 88, `-azu-gap` 6, `-azu-step` 4, `-azu-margin` 12, `-azu-inset` 4, `-azu-carried-scale` 1.08; `--ts-cmp-guide-pill-from` 24; `--ts-cmp-mascot-lift` 60, `-mascot-mid-scale` 0.75, `-mascot-end-scale` 0.3; `--ts-cmp-media-ease-share` 0.25; `--ts-cmp-ontap-min-scale` 0.92, `-ontap-bunch-min-scale` 0.78, `-ontap-part-max` 12; `--ts-cmp-place-room` 1.15, `-place-marker-ring` 1.18, `-place-disc-share` 0.66; `--ts-cmp-hero-words-contrast` 4.5, `-worked-contrast` 4.75, `-ring` 4, `-halo-reach` 0.375; `--ts-cmp-world-card-width` 390, `-height` 560, `-hero` 280; `--ts-cmp-arrow-solid` 0.
- per style (style level): Premium `--ts-cmp-helper-outline` 0 (shared 0.06 stays Playful's); Playful `--ts-cmp-arrow-face-shine` 0, `--ts-cmp-arrow-solid` 1. Per look colours: `--ts-cmp-arrow-edge` (Premium → `--ts-wall-mark`, Playful → `--ts-line-ink`), `--ts-cmp-standing-rim` (Premium → `--ts-positive` = today's fallback, Premium has no `--ts-shine`; Playful → `--ts-line-ink`). Same look as before in all 4 looks (checked branch by branch).
- K9bTokens: + demo beat/hold, world-card ×3, arrow-solid.

**Kit swaps done**: `TsClock.BeatMs/HoldMs` → tokens (allowance dropped); `TsWorldCard.DesignSize/HeroPx` → tokens (allowance dropped; `Card/OnWall/World/CardOnWallView.cs:16` const → `static float HeroPx =>`, one line, needed to compile); `HelperBody.LookNumber(token)` (the look's resolver, shared fallback) + `Outline` (was `OutlineFor(playful)`; callers TsHelperArrow:65, TsHelperFigure:73, TsMoveArrows:107,125); `TsHelperArrow` edge/fill/face on `EdgeToken`/`SolidToken`/`FaceShineToken`; `TsHelperFigure` rim on `StandingRimToken`.

**Client swaps (for the close; the token is in the theme now)**:
- AppShell `Main.uss:13`, Wall `ArStatus.uss:4`: `width: 94%` → `width: var(--ts-cmp-bar-width-share)`.
- Card: delete `Elements/ElementTokens.uss` (every name now in the theme, same values) and its sheet registration.
- Card `HeroWordsOnPicture.cs:14-21` → `KitTheme.Number("--ts-cmp-hero-words-contrast" | "-worked-contrast" | "-ring" | "-halo-reach")`.
- Guide `AzuPlacement.cs:54,60` Width/Height/Gap/Step/Margin/Inset → `--ts-cmp-azu-*`; `AzuOnCardView.cs:29 CarriedScale` → `--ts-cmp-azu-carried-scale`; `GuideShowDirector.cs:47 PillFrom` → `--ts-cmp-guide-pill-from`; `MascotPresence.cs:24 JumpS` → `--ts-duration-mascot-jump`; `MascotJumpView.cs:133,140-141` → `--ts-cmp-mascot-lift/-mid-scale/-end-scale`, fade → `--ts-duration-mascot-fade`. (A `const` read in a const expression becomes `static … =>`.)
- Media `ModelPiece.cs:20-21,277-283`, `PanoramaPiece.cs:198-204` → `--ts-cmp-media-ease-share`.
- Wall `OnTapView.cs:17-18` → `--ts-cmp-ontap-min-scale/-bunch-min-scale`, `OnTapHost.cs:18` → `--ts-cmp-ontap-part-max`; `PlaceWorldGroup.cs:43` → `--ts-cmp-place-room/-marker-ring/-disc-share`.
- Dev `ComponentGallery.uss:3` drop the `--ts-demo-stage-s` alias (the theme has it; `-m`/`-l` aliases stay, not asked).
- Card `NavBarView.cs:22`, `PoiCardSheetView.cs:166`: drop `AddToClassList(TsSurface.OverContentClass)` (TsNavBar and TsSheet carry `TsSurface.ChromeClass`; the Playful tint rule `Surfaces.uss:302` now keys on `.ts-chrome, .ts-over-content`).

**kit_lint**: AUDIT_WAITING + `Media.uss .ts-media-tile.ts-media-tile--stage` (MD-679, MediaEntriesSceneTests:267) and `ModelPiece.cs TsMediaFrame.StageSolid` (his solid-stage decision; the client kit-class check honours AUDIT_WAITING); `BRANCH_ALLOWED` (with reasons): OnTapView.cs + OnTapScrimRule.cs (contrast rule), CelebrateRule.cs (decided particle budget per style, U-KIT-HELPERS-3; K2 offered token or allowance: a count, not a look value). Not flagged any more: `TsListPoint.Ink`, `TsDivider.Ink/Colour` (§28 switches) and a bar's/divider's `Ink` in §27 (only `Paper` left), the content colour from data like `TsText.Ink`; test `test_27_an_ink_is_content_not_a_look` added (91 tests, the only red = tree-green test, below).
**Chrome role refined**: `TsSheet` (both forms) carries `TsSurface.ChromeClass` (K1's file, one line each, coordinator's leave). `TsVolume.Chrome` now stops at the nearest surface around the host: only the bar/sheet's own face takes +0.25; a disc on a bar or a panel inside the sheet sits on a surface, not over the content (decision c: «only bars and panels over content»). Over the world still wins.

**Not done**: `DemoHandRule.Width/Height` 30×39 (consts in a const expression, TsDemoHand.FingerScale; design shape numbers like TipX) and `ShowFrameRule.Settle` 0.6 (a share of the motion, a public const): left as they are, K2 can ask again if wanted.

**Final run (04:30)**: kit.md regenerated (121 parts, `--check` up to date); theme_values 0 differences; token_lint 0; owner_lint green; kit_lint 5 problems / 150 known, all §28 in client files:
- C2 `AppShell/Onboarding/Screen/EntryPageView.cs:107` `TsButton.Kind =` (decided EN-22/AT-109 face: needs an act or an AUDIT_WAITING line with its id).
- C1 `Card/Elements/ListElement.cs:78` `TsListPoint.Size =` (authored element option, C1: data + Editor change, no decision id).
- C1 `NavBarView.cs:22`, `PoiCardSheetView.cs:166` OverContentClass (swap above).
- C2 `Find/Screen/Search/SearchOverlayView.cs:37` `TsField.Context =`.

## Not verified / notes
- No Unity: chrome step, flush and well 3 need the walk prints (4 looks, over content and over the camera).
- `test_the_tree_is_green_against_its_baseline` is red until the 5 §28 lines left are fixed (by design).
- No Unity: the new tokens are read in Unity only after an import; ThemeReadTests / generated-USS tests and the 4-look prints of helpers (arrow, figure), world card, sheet chrome step and Playful sheet tint not run.
- compile.py at 03:10: Services.Ui 0 errors (the `TsTopBar.Host<T>` clash at 03:00 was fixed by its owner); TileStories.Editor red at `Media/Runtime/Page/Pieces/FloatingVideo.cs:35` (VisualElement → Image, C3's in-progress edit); earlier `EdgeIndicatorView.cs:199 TsHalo.Glass` is present again (TsHalo.cs:62).
