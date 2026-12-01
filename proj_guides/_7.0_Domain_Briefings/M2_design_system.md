# M2 · Design system: Lab vs Unity (2026-12-01)

- Lab: `lab_src/src/core/theme.js`, `components/`, `core/effects.js`, `services/motion.js`.
- Unity: `Services/Runtime/Ui/Theme/` (ThemeAsset → `Services/Editor/Theme/ThemeUssGenerator.cs` → `Generated/Theme.default.uss`) and `Card/Runtime/Sheet/Screen/CardTokens.uss`.
- Counts are unique token names (D.theme vs the two .uss files).

## 1 · Tokens

- Lab: 290 names. 179 = Unity's; 13 approved (11 in Unity with the OLD value); 98 proposed (20 awaiting approval).
- Unity: `Theme.default.uss` 167 (shared values repeated in each mode); `CardTokens.uss` 159 card metrics (no mode).

| Family | Lab | Unity | Missing in Unity (examples) |
|---|---|---|---|
| Colour | 149 | 114 | panel, tonal, outline, shadow-hard, highlight, aurora ×2, notify, system ×6, map ×6, time ×2, status-5 |
| Tints (%) | 6 | 0 | faint, wash, ring, cue, focus, focus-halo |
| Gradient | 1 | 0 | fade-card |
| Type | 20 | 14 | size-display, -chip, -eyebrow, -title-large, -stat, -ornament |
| Space | 10 | 8 | card-gutter, tap-slop |
| Radius | 8 | 7 | radius-card (a role) |
| Line | 4 | 2 | outline-width, system-edge |
| Shadow | 11 | 3 | floating, raised, overlay, ring ×2, text, elevation-3, shadow-hard |
| Glass | 23 | 20 | app-glass, app-glass-edge, app-glass-blur |
| Motion | 12 | 2 | 8 durations, ease-emphasis, ease-in-out |
| Effects | 3 | 2 | alpha-faint |
| Layers | 5 | 0 | sheet 10, guide 14, cue 16, toast 18, dialog 20 |
| Sizes | 38 | 23 (card only) | touch-target, button S/L, row ×2, icon-button M/L, switch ×3, slider-thumb, bubble-tail |
| Fonts | 5 | 4 | fredoka_semibold |

| Cell | Light | Dark |
|---|---|---|
| Premium | Lab ✓; Unity ✓ (the base theme, without the 98 additions) | Lab ✓; Unity ✓ but 4 values old (surface, surface-2, hair, sheet-open) and 4 absent |
| Playful | Lab ✓; Unity **✗** | Lab ✓; Unity **✗** |

- Knobs: Lab 10 knobs, 26 options, one cell per style × mode. Unity: 4 accent options in the asset, **0 generated**.
- Text steps: Lab 4 (S 0.9 / M 1 / L 1.2 / XL 1.36, 13 pt floor). Unity: 0; the kit's `TextStepRule` is ready.
- Reduced and Cut duration sets (0.2 s / 0 s): Lab ✓, Unity ✗.
- `ThemeTokenSet` lacks the kinds tints, shadows and gradients. Port them as a number, a sprite key with a tint, and a colour pair.

## 2 · Premium vs Playful

| Aspect | Premium | Playful | Change |
|---|---|---|---|
| Light | paper `#F4F0E8`, ink `#14110D` | cream `#F7F2E7`, navy `#1B1446` (18 overrides) | colour |
| Dark | warm black `#100F0D` / `#26231F` | azulejo navy `#10173A` / `#263070` (23 overrides) | colour |
| Accent | Heritage | Cobalt | colour |
| Radius | Soft 6/12/20/30 | Round 8/16/24/32 | value |
| Outline | 0 px | 2 px, ink | border |
| Shadow | soft blurred, 3 elevations | hard 2 px offset, no blur | recipe |
| Glass | Blur | Solid | value |
| Type | Fraunces; ×1 | Fredoka (rounded); 16 sizes ×1.0625 | font |
| Icon stroke | 2 px | 3 px | value |
| Pressed | scale | moves into its shadow | motion |
| Options | 5 vary by style: icon button glass/solid, chip tint/fill, segmented thumb/fill, choice ring/fill, eyebrow caps/sentence | | variant |
| **Shape** | radius + border | **hand-drawn 9-slice frames** (`border-image`, radius 0): 9 frames × flat/raised × light/dark = 34 SVGs (`components/frames.css`) | **shape** |

- **Border or colour only:** colours, accent, outline, icon stroke, type sizes, the 5 variants.
- **A different shape:** buttons, chips, the input, panels, the nav bar, block frames, tiles, bubbles, choices, messages, the sheet.
- **Unity path:** PNG 9-slice sprites (`background-image` + `-unity-slice-*`), keyed per mode in `.ts-style-playful.ts-mode-<m>`.

## 3 · Components (30 in the Lab registry)

Target: `Services/Runtime/Ui/Components/<Family>/XxxView` (`[UxmlElement]`) + one USS per family, tokens only.

| Family | Lab variants | Unity today | Unity path |
|---|---|---|---|
| Button | main/tonal/glass/outline/text/soft; pill/rounded; S 40/M 48/L 56 | `.card-pill` (About/Play.uss) | `ButtonView : Button`, `.ts-btn--<kind>--<size>` |
| Icon button | circle/rounded; glass/solid; M 44/L 52 | card discs | `IconButtonView` + `CardIcons` |
| Chips (2) | filter/suggestion; tint/fill; ✓; scroll/wrap, fade edge | `.facet-chip` (SearchUI.uss), `.card-audio__chip`, `NavStrip.cs` | `ChipView : Toggle`, `ChipRowView` + `FadePainter` |
| Controls (3) | segmented thumb/fill; switch ✓; slider value | `ViewModeControl.cs`, `.card-settings__choice`, `AudioScrubber.cs` | `SegmentedView` (ToggleButtonGroup), restyled `Toggle`, `SliderView` |
| Lists (3) | dividers inset/full/none; leading icon/dot/picture; tile solid/glass; stamp seal/frame | `CompactRowView.cs`, `.result-row`, `.card-related`; stamp ✗ | `ListRowView`, `TileView`, `StampView` |
| Panel | glass/solid/photo/ink; aurora; nested flat/raised; anchor | ✗ (`CardMenuOverlay.cs` only) | `PanelView`, shadow child, aurora sprite |
| Sheet, top bar, dialog | peek/half/full; large/inline, fade/glass; side/stacked | `PoiCardSheetView.cs` + `SheetStopRule` (card only), `PageTopBar.cs`, `CardMenuOverlay.cs` | host-free `SheetView`, `TopBarView`, `DialogView` |
| Messages (4) | toast/banner/system; ink/glass; top/bottom; edge/tile; info/warn/ok; badge plate/glass; progress bar/dots/segments/ring/countdown/count | `.ts-el-video__badge`, `.nav-item__count`, `.nav-progress`; toast and notice ✗ | `ToastView`, `SystemNoticeView`, `BadgeView`, `ReconstructionLabelView`, `ProgressView` (ring: Painter2D) |
| Talk (2) | speech/floating, signed; choice list/grid/true-false, ring/fill | `TourCaption.cs`, `.card-dialogue__bubble`, `.card-quiz__choice` | `BubbleView` (tail child), `ChoiceView` |
| Type (2) | 11 roles; caps/sentence; skeleton/tiles/spinner | `LineElement.cs`, `.ts-el-*`; `.card-preview__loading` | `.ts-type--<role>`, `StateView` |
| Media | dim; rounded/arch; bleed | `PictureElement.cs` | `MediaFrame` (overflow hidden, dim child, arch mask) |
| Card parts (7) | nav bar, locate pin, open row, opener, block frame, page foot, next up | all ✓ (`NavBarView`, `LocatePin`, `OpenRowView`, `SectionOpenerView`, `BlockFrame`, `PageFootView`, `CompactRowView`) | keep; add the Playful and knob rules |
| Frames | 9 × 2 × 2 | ✗ | 34 PNG sprites |

- 0 of the 23 app components exist as shared views in Unity.
- **Shadows** (no box-shadow in USS): a 9-slice child behind the part, tinted `--ts-elevation-n` (only `card_block_shadow.png` exists). Hard shadow: baked into the raised sprite. Ring or focus: a 2 pt border child.
- **Glass blur** (no backdrop filter in USS): the dense tint in M2 (already measured). Real blur needs the AR camera in a RenderTexture plus a URP blur pass (heavy). Unity 6.3's USS `filter` blurs the element's own content only; verify with `unity_reflect`.
- Text halo: `text-shadow` (in use) or the Halo atlases (exist).

## 4 · Motion and effects

**Lab**
- Tokens: 0.12, 0.2, 0.22, 0.36, 0.5, 1.1, 1.8 and 26 s; spring 0.35 s; out-cubic, out-back, in-out-cubic (USS keywords). Spring has no USS form: out-back, or C# (`BalloonLeashRule`).
- Levels follow / calm / reduced: 14 motion kinds. Reduced = a 0.2 s fade, or a cut.
- Forms: full → calm → reduced → still.
- Costs: none 0, light 1, medium 2, heavy 4. Intensity 0.6 / 1 / 1.4.
- Budget 25 points per wall; 1 showcase at a time; at most 3 loops in view; tour dims the rest; a moment counts alone.
- 19 effect kinds, 10 cues, 35 looks with a cost (20 light, 10 medium, 5 heavy).
- 26 card motions, 8 of them entrances (Rise, Slide In, Pop, Fade, Tilt In, Wipe, by Words, by Letters).

**Entrance and exit per component**
- **With motion:**
  - sheet: slides 0.36 s, body fades;
  - progress: eases;
  - nav bar: icon;
  - open row: nudge or shine loop;
  - opener: tile-in;
  - locate pin: bob;
  - media: drift;
  - bubble: typing dots;
  - states: breathe;
  - buttons: press;
  - chip, segmented, switch: colour.
- **No entrance or exit:** toast/banner/system notice, dialog, panel, bubble appearance, badge, tile, row, stamp, top bar, chip row.
- 122 unique `@keyframes` in 30 files, 8 of them in `components/`. About 31 are feature-local enters and exits, the same 3 recipes with different values: rise (`onbin` space-4, `tapRise` space-3), pop (`gdin` 0.94, `fdlPop` 0.92), fade.

**Gaps**
- No shared enter/exit preset for app surfaces. The card's 8 are card-only.
- No exits except `ts-fade-out`.

**Unity today**
- 2 motion tokens, 17 USS transitions, 0 keyframes, 0 `experimental.animation`.
- Rules: `ElementMotionRule`, `HeroMotionRule`, `NavScrollRule`, `LocateFabRule`, `OpenRowMotionRule`, `SheetStopRule`.
- In the M2 kit, not placed yet: `MotionRule`, `EffectGateRule`, `EffectResolver`, `EffectBudgetRule`, `EffectKinds`.
- Not written: MotionService, EffectDirector.
- **Path for enter/exit:** `UiMotion.Enter(el, preset)` adds a start class, then `--in` on the next frame; the USS `transition` uses the tokens. `.ts-motion-reduced` = fade, Cut = 0 s. Exit is the reverse, removed on `TransitionEndEvent`.

## 5 · M2 step 0: the design system port

| # | Step | Verify | Size |
|---|---|---|---|
| 1 | **Theme data:** the 98 proposed and 13 approved values; the style knob and the 26 options; the Reduced/Cut sets; the kinds tints, shadows and gradient | a Lab → Unity parity test (D.theme as JSON; every name and value per cell; the port of test10g) | M |
| 2 | **Generator, one sheet with classes:** `.ts-mode-<m>`, `.ts-style-<s>.ts-mode-<m>`, `.ts-<knob>-<opt>`, `.ts-text-<step>` (precomputed; USS has no `calc()`), `.ts-motion-reduced`. `ThemeController` sets the classes from `ProfileRule`. Not 4 sheets: the looks are root classes, so knob combinations never multiply sheets and no PanelSettings swap rebuilds the UI | ThemeUssStaleTests; ThemeContrastTests in 4 looks × 5 accents; a probe reads `--ts-bg` in each look | M |
| 3 | **Assets:** Fredoka (UITK + Halo); 34 Playful frames; shadow sprites (3 elevations × standard/strong); the aurora sprite | slice metadata against `frames.css`; the import check | M |
| 4 | **Component kit:** 23 `XxxView` + family USS; the 7 card parts gain the Playful and knob rules; the card-local classes of §3 folded in | EditMode: one class per prop and option | L |
| 5 | **Motion:** place the kit's 5 rules; MotionService; `UiMotion` Rise, Pop, Fade + an exit Fade for toast, dialog, panel, bubble and notice | the kit's 98 tests; PlayMode: each preset ends at opacity 1 within its duration at each level | M |
| 6 | **Gallery** `DevTools/ComponentGallery`: 4 roots (Premium/Playful × light/dark) on one panel, every component in its states | prints against the Lab kit page in the same 4 looks; a numbered checklist | M |
| 7 | **Entry screens from the kit only:** Start (first run), Hello › Choose, consent, Settings. Lab sources: `screen/start.js`, `choose.js`, `you.js`, `feedback/` | prints against the Lab in 4 looks × 4 formats (CORE: phone portrait, tablet landscape) | L |
| 8 | **Guard** `UiKitGuardTests`: no literal colour or px in `Ui/` and screen USS (only 0 and the 1 px hairline); no literal `style.*` in C#; screens built from kit views and `.ts-` classes only. A ratchet allowlist for today's legacy: 16 literal colours (SearchUI 9, ZoomControl 6, TourCaption 1), about 166 px lines in 8 view USS, about 148 `Color(...)` calls | a mutation (insert one literal) turns it red | S |

## 6 · Questions for the developer

1. **Generated sheets.** One sheet with style × mode × knob classes, or 4 sheets? **Recommended: one sheet.** The looks are root classes, and every knob combination stays possible.
2. **Playful's shape.** Port the 34 hand-drawn 9-slice sprites in step 0, or ship Playful as outline + hard shadow + Round only for the pilot? **Recommended: port them.** They are Playful's shape.
3. **Glass.** The dense tint for M2, with the camera blur as a Thursday tablet spike? **Recommended: yes.** Blur draws as the tint until the spike passes.
4. **Entrance and exit presets.** Shared Rise, Pop and Fade plus an exit Fade, on the tokens, for toast, dialog, panel, bubble and notice, replacing about 31 local keyframes? **Recommended: yes,** with the values of the card's Rise, Pop and Fade.
5. **Awaiting tokens.** Approve the 20 awaiting tokens (system ×7, map ×6, time ×2, balloon ×4, spring) and Fredoka at the step 0 gate? **Recommended: yes.** The values are measured, and Fredoka is OFL.
