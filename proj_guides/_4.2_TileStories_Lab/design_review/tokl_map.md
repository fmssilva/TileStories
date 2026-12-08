# TOK-L · component tokens for Unity's literals (2026-12-08)
Source of truth: `lab_src/src/core/theme.js` (`shared.lengths` / `shared.colours`, flagged `proposed:true`, note starts "TOK-L:"). Every token is shared: the value is the same in every look and mode (a drawn object keeps its own colours; sizes do not change per look). Unity: Generated theme sheet via `export_lab_theme.js`, then the USS/C# reads `var(--ts-...)`.
- "existing" = a token the theme already has (no new one).
- "Lab uses" = the Lab CSS now reads the token (same rendering; prints in `design_review/tokl/`). "Lab: none" = the Lab has no twin literal yet (the Lab twin is a different drawing); the token carries Unity's value.
- Added: 50 tokens (34 lengths, 16 colours). Lab literals replaced: 5 in `components/nav.css` (Edge indicator).

## Balloon/Balloon.uss (6 px)
| literal | token | value | Lab |
|---|---|---|---|
| disc width 46px | `--ts-fullballoon-w` | 46px | none (Lab: aspect 44 / 54 in on-tap-compose.css) |
| disc height 57px | `--ts-fullballoon-h` | 57px | none |
| padding-bottom 8px | `--ts-fullballoon-foot` | 8px | none |
| icon 25px (x2) | `--ts-fullballoon-icon` | 25px | none |
| tape words font-size 11px | existing `--ts-size-caption` | 14px (Lab's tape word); 11 is under the 13 pt floor | Lab uses (`.tcp-rib__word`) |

## Nav/Nav.uss (44 px + 4 rgb)
| literal | token | value | Lab |
|---|---|---|---|
| close disc 28px (x2) | `--ts-subrow-close` | 28px | none |
| close icon 16px (x2) | `--ts-subrow-close-icon` | 16px | none |
| mist width 32px, padding-right 32px | existing `--ts-space-6` | 32px | Lab uses |
| kind min-width 44px | existing `--ts-icon-button-m` | 44px | n/a |
| kind padding 5px / 8px / 4px / 8px | `--ts-subrow-kind-pad-top` (5px); existing `--ts-space-2` (8), `--ts-space-1` (4) | | none |
| kind radius 16px (x4) | `--ts-subrow-kind-radius` | 16px | none |
| kind disc 24px x 22px | `--ts-subrow-kind-disc-w` / `-disc-h` | 24 / 22px | none |
| kind icon 20px (x2) | `--ts-subrow-kind-icon` | 20px | none |
| kind label 12px | `--ts-subrow-kind-label` | 12px (under the 13 pt floor: open) | none |
| layout-row radius 18px (x4) | `--ts-subrow-row-radius` | 18px | none |
| layout-row border-top 3px | `--ts-subrow-row-edge` | 3px | none |
| layout-scroll width 120px (x2) | `--ts-scroll-width` | 120px | none |
| scroll row padding 21px / 12px / 25px / 12px | `--ts-scroll-pad-top` (21), `--ts-scroll-pad-bottom` (25); sides existing `--ts-space-3` (12) | | none |
| scroll kind padding 2px / 6px, min-height 54px | `--ts-scroll-kind-pad-top` (2), `--ts-scroll-kind-pad-bottom` (6), `--ts-scroll-kind-height` (54) | | none |
| scroll kind disc 34px x 28px | `--ts-scroll-kind-disc-w` / `-disc-h` | 34 / 28px | none |
| scroll kind disc radius 11px (x4) | `--ts-scroll-kind-disc-radius` | 11px | none |
| scroll kind disc border 1.5px | `--ts-scroll-kind-disc-edge` | 1.5px | none |
| scroll kind disc border-color rgba(62,37,12,.55) | `--ts-scroll-ink-edge` | #3E250C@0.55 | none |
| scroll kind icon + label colour rgb(62,37,12) | `--ts-scroll-ink` | #3E250C | none |
| scroll kind label 11.5px | `--ts-scroll-kind-label` | 11.5px (under the 13 pt floor: open) | none |
| scroll close right 12px | existing `--ts-space-3` | 12px | n/a |
| scroll close top -2px | `--ts-scroll-close-top` | -2px | none |
| scroll close icon rgba(255,236,200,.9) | `--ts-scroll-close-ink` | #FFECC8@0.9 | none |

## Nav/ScrollPaper.cs (15 colours; a drawn object: same in light and dark, every look)
| literal | token | value |
|---|---|---|
| WoodLight / WoodMid / WoodDeep / WoodEdge | `--ts-scroll-wood-light` / `-wood-mid` / `-wood-deep` / `-wood-edge` | #D9A868 / #B07A3C / #7A4A1E / #4A2B10 |
| Knob / Handle | `--ts-scroll-wood-knob` / `-wood-handle` | #8A5828 / #5A3414 |
| PaperRim / PaperMid / PaperSide / PaperEdge | `--ts-scroll-paper-rim` / `-paper-mid` / `-paper-side` / `-paper-edge` | #C99A5C / #EFD8A8 / #E3C48F / #9A6A2E |
| roller shadows `new Color(90,52,20,.22 / .18)` | `--ts-scroll-shadow-top` / `-shadow-bottom` | #5A3414@0.22 / @0.18 |
| roller shine `new Color(1,236,200,.55)` | `--ts-scroll-sheen` | #FFECC8@0.55 |
| `Color.clear` (x2) | existing `--ts-clear` | transparent |
- Lab: none. The Lab has no Scroll layout yet (OT-76 lives only in `design_review/ot5/src/inject6.js`, `O.parch`, drawn SVG with gradients); when the Lab builds it, it reads these tokens.
- Unity reads a colour token in C# through `theme.TryColour(token, out c)` (as `EdgeIndicatorView.Inked` does), never `new Color`.

## Edge/EdgeIndicatorView.cs (8 inline styles)
| literal | token / fix | value | Lab |
|---|---|---|---|
| `style.left/top/right/bottom = 0` (x3: root, paint, ring) | no token: a USS class `position:absolute; left/top/right/bottom:0` (layout, not a design value) | | n/a |
| `_small.paddingTop/Bottom = 6` | `--ts-edge-small-pad` | 6px | Lab uses |
| `_name.marginLeft = 10` | `--ts-edge-small-gap` | 10px | none (Lab gap is `--ts-space-2` = 8: open) |
| `_photo.flexGrow = 1`, `_photoClip.flexShrink = 0`, `_name.flexShrink = 1` | no token: USS classes (flex layout) | | n/a |
- Unity constants that were never flagged (C# consts) now have a token too, so Lab and Unity share one value: `ChevronPt` -> `--ts-edge-chevron` 26px, `SmallW` -> `--ts-edge-small-w` 210px, `SmallH` -> `--ts-edge-small-h` 64px, `SmallPhoto` -> `--ts-edge-small-photo` 52px. Lab uses all four (replaced `26px / 210px / 64px / 52px` in `components/nav.css`).

## Open (for the Architect)
- Full balloon pear: Unity 46 x 57 (foot 8, icon 25) vs Lab 44 x 54 (aspect 44 / 54): tokens carry Unity's; one of the two should follow the other.
- Tape words: Unity 11px vs Lab `--ts-size-caption` 14px; map says use the Lab token (Unity's text grows from 11 to 14).
- Edge small panel gap: Unity 10 vs Lab 8.
- Two Unity words (12px and 11.5px) are under the 13 pt floor.

## Proof (Lab prints, `design_review/tokl/before|after|after2`)
- Pixel diff (pixels differing by more than 8/255), before vs after the token edit, against the Lab's own run-to-run noise (the same code run twice: after vs after2; On tap's line draw, bunch jitter and the edge blink are time-dependent):
  - On tap open (4 looks): before-vs-after 0.75 / 0.79 / 8.8 / 5.4 %; noise 1.4 / 2.1 / 6.0 / 7.9 % (Premium light / dark, Playful light / dark).
  - Media open (4 looks): before-vs-after 1.7 / 2.6 / 9.2 / 9.7 %; noise 1.4 / 0.7 / 9.5 / 11.2 %.
  - Small edge panel (cw + tap, 8 prints): before-vs-after 0.00-0.55 %; noise 0.02-0.49 %.
  - Every difference sits inside the noise; the only Lab CSS changed is the Edge indicator (same values through tokens), so the other prints cannot move.
- Tests: build.py clean (theme ratchet 0 colours, 0 under 13 px, regions 29 = 29; unity lint 0 increases); test16i ALL PASS (12), test10g ALL PASS (8), otl_rules ALL PASS (5), otl_prints ALL PASS (9, 47 s), wcl2_prints ALL PASS (36).
