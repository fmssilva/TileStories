# Unity-ahead tokens (U-AT1, 2026-12-08)
Tokens a Unity round decided before the Lab. Source: `ThemeParityTests.UnityAhead` (TileStories/Assets/Framework/Services/Tests/EditMode/ThemeParityTests.cs); values from `Theme.default.asset` / the generated `Theme.default.uss`. The Lab catches up by writing each into `lab_src/src/core/theme.js`; then delete it from `UnityAhead`.
- Selectors are under `.ts-app.ts-theme-default`; "base" = the mode set every style starts from; Premium = `ts-style-glass`, Playful = `ts-style-balloons`.

| token | why (decision) | Unity value |
|---|---|---|
| `--ts-navbar-cta-ink` | NB-58 Premium light darker CTA gold | Premium light `rgb(178,124,22)`; Premium dark `var(--ts-wall-mark)` |
| `--ts-glass-volume` | NB-57 volume to read on the AR screen; ST-87 Premium light softer (U-AT1) | Premium light `inset 0 1px 0 rgba(255,255,255,.9), inset 0 0 0 1px rgba(255,255,255,.45), inset 0 18px 20px -14px rgba(255,255,255,.26), inset 0 -16px 20px -10px rgba(20,17,13,.2)`; Premium dark `inset 0 1px 0 rgba(255,255,255,1), inset 0 0 0 1px rgba(255,255,255,.34), inset 0 18px 20px -14px rgba(255,255,255,.26), inset 0 -16px 20px -10px rgba(0,0,0,.62)` |
| `--ts-glass-drop` | NB-57 | Premium light `0 0 0 1px rgba(20,17,13,.36), 0 3px 6px rgba(20,17,13,.22), 0 22px 40px -12px rgba(20,17,13,.52)`; Premium dark `0 0 0 1px rgba(0,0,0,.5), 0 2px 4px rgba(0,0,0,.4), 0 14px 30px -8px rgba(0,0,0,.6)` |
| `--ts-role-guide` | UAR1 #10b Guide role | base light `rgba(255,255,255,.94)`, dark `rgba(28,26,23,.94)`; buttons Soft light `rgb(255,231,163)`, dark `rgb(192,138,18)`; Bold `rgb(255,200,61)` |
| `--ts-role-guide-lip` | UAR1 #10b | base clear; Soft light `rgb(255,200,61)`, dark `rgb(122,86,0)`; Bold `rgb(214,154,0)` |
| `--ts-role-guide-ink` | UAR1 #10b | base light `var(--ts-pal-glass-stone-950)`, dark `var(--ts-pal-glass-stone-50-b)`; Soft/Bold `rgb(27,20,70)` |
| `--ts-mat-balloon-lip` | OT-110 Balloon material's lip | light and dark `var(--ts-wall-mark)` |
| `--ts-role-saved` | OT-131 Saved role (a saved place's Save button; TsButton.Roles) | base = the glass face (light `rgba(255,255,255,.94)`, dark `rgba(28,26,23,.94)`); Soft light `rgb(200,16,46)`, dark `rgb(179,32,47)`; Bold `rgb(200,16,46)` |
| `--ts-role-saved-lip` | OT-131 | base clear; Soft light `rgb(138,10,31)`, dark `rgb(107,15,26)`; Bold `rgb(138,10,31)` |
| `--ts-role-saved-ink` | OT-131: the heart (Premium red on the glass; Playful cream on the red) | base light `rgb(200,16,46)`, dark `rgb(255,107,122)`; Soft/Bold `rgb(255,248,236)` |
| `--ts-glass-bar` | ST-84 glass role: bars, Mini, Sub-row, discs | base `var(--ts-app-glass)` (Premium: `--ts-glass-over`) |
| `--ts-glass-panel` | ST-84/ST-82 glass role: panels over the camera | base `var(--ts-app-glass)`; Premium light `rgba(251,250,247,.72)`, dark `rgba(26,27,30,.78)`; Bright light `var(--ts-app-glass)` |
| `--ts-glass-sheet` | ST-84/ST-86 glass role: sheets (card Half/Full, search) | base `var(--ts-sheet-open)`; Premium light `rgba(251,250,247,.84)`, dark `rgba(26,27,30,.90)`; Bright light `var(--ts-app-glass)` |
| `--ts-glass-stack` | ST-88 glass role: a sheet over another (guide options over the card, stop sheet) | base `var(--ts-sheet-open)`; Premium light `rgba(251,250,247,.96)`, dark `rgba(26,27,30,.96)`; Bright light `var(--ts-app-glass)` |
| `--ts-glass-opacity` | ST-85 Premium light bars 62 % (linear) | Premium light `0.62` (Lab `0.82`), dark `0.92` |
| `--ts-glass-over` | derived from `--ts-glass-opacity` (GlassRule.Css) | Premium light `rgba(251,250,247,.808)` (Lab `.916`); sun-bright `.984` |
| `--ts-glass-read` | same derivation as `--ts-glass-over` | Premium light `rgba(251,250,247,.808)` (Lab `.916`) |
| `--ts-duration-page-open` | AT-C1 page opens in ~0.3 s (U-FX3) | base `0.3s` (Lab `0.42s`); Reduced/Calm overlays unchanged |

- Lab readers to add with the tokens: `.ts-sheet--stacked { background: var(--ts-glass-stack) }` on the guide options sheet and the stop sheet; the bars, panels and sheets read `--ts-glass-bar/-panel/-sheet` instead of the raw glass.
- App tab rows (Unity, 1.2.1 Tokens): Glass opacity, Panel glass, Sheet glass, Stacked sheet glass; one design cell per Theme x Mode. The Lab's Editor index gets the same three new rows.
| `--ts-gold-ink` | DC-95/101 Gold ink: thin gold marks on a light panel (the recorder's wave, the record dot's ring) | Premium light `rgb(158,119,47)`; Playful light `rgb(160,120,69)` (the wall's gold 62 % + the ink); both dark `var(--ts-wall-mark)` |
| `--ts-veil` | DC-78/99 the Voice recorder's veil over its panel ("Listening...") | base light and dark `rgba(28,26,23,.98)` (blended linear: reads as the Lab's 94 %) |
| `--ts-field-raised` | DC-100 a / DC-102 the ask bar raised off the lit panel; LY2-34 (U-DC13): both styles, the chips too, also in the base modes (light `rgb(253,252,250)`, dark an opaque `rgb(48,50,84)`; Premium dark now an opaque `rgb(50,47,42)`: the see-through face over the gold lights gave the chip words 2.5:1) | Premium light `rgb(253,252,250)`; Premium dark `rgba(255,255,255,.22)` in the Lab = `.07` in Unity (blended linear; placeholder 4.5:1 or more) |
| `--ts-frame-under` | DC-173 the show frame's dark line under its gold corners (TsShowFrame, U-DC15) | base light and dark `rgba(20,17,13,.6)` |
| `--ts-frame-close` | DC-174 the show frame's soft ✕: dark glass 42 % (U-DC15) | base light and dark `rgba(20,17,13,.42)` |
| `--ts-read-head` | DC-175 / LY2-07 the read-along's head word (TsReadAlong, U-DC14) | base light `rgba(242,181,68,.58)`; dark `rgba(242,181,68,.24)` (Unity blends in linear: .58 looks like the mockup's 46 %; dark tuned to text ≥ 4.5:1 on real pixels) |
| `--ts-read-tail` | DC-175 the read-along's tail at its strongest (TsReadAlong, U-DC14) | base light `rgba(242,181,68,.44)` (≈ 34 % as seen); dark `rgba(242,181,68,.18)` |
| `--ts-live-light-1..3` | DC-152 / LY2-33 the Live lights behind the guide's panels, both styles (TsLight.Live, U-DC13) | base light gold `rgba(242,181,68,.8)`, accent `rgba(233,138,90,.12)`, cream `rgba(255,231,184,.6)`; dark gold `.22`, aurora blue `rgba(76,123,240,.18)`, warm `rgba(255,217,138,.12)` |
| `--ts-live-comet-width` | DC-151 the Live comet's head (RimSweep, TsComet) | base 2 pt; Balloons 3 pt |
| `--ts-veil-glass` | DC-155 the recorder's veil as the mode's glass over the blurred panel (U-DC13; `--ts-veil` stays for the old opaque veil until removed) | base light `rgba(251,248,242,.72)`; dark `rgba(28,26,23,.82)` |
| `--ts-raised-volume` / `--ts-raised-drop` | LY2-34 R «Levantadas»: suggestion chips + ask bar raised, no hairline, one plane (TsVolume kind `raised`, U-DC13) | light: top light white 1 / drop `0 1px 2px rgba(20,17,13,.16), 0 3px 8px rgba(20,17,13,.14)`; dark: top light white .32 / drop `0 2px 4px rgba(0,0,0,.45), 0 6px 12px -2px rgba(0,0,0,.45)` |
| `--ts-glass-media` | MD-02 / MD-385 glass role: the see-through behind media on the camera (U-MD2a) | base `var(--ts-app-glass)` (Playful: its solid face); Premium light `rgba(251,250,247,.40)`, dark `rgba(26,27,30,.48)`; Bright light `rgba(251,250,247,.70)` / `rgba(26,27,30,.70)` |
| `--ts-glass-stage` | MD-252 / MD-385 glass role: the 3D stage on a page, 30 % in both styles and modes (U-MD2a) | base `var(--ts-app-glass)`; Premium light `rgba(251,250,247,.30)`, dark `rgba(26,27,30,.30)`; Playful its face colour at `.30` |
| `--ts-glass-tab` | MD-312 / MD-385 glass role: the button tab under a piece and the ⌃ disc = the over glass, derived beside `--ts-glass-over` (GlassRule.Tab; Bright light follows) (U-MD2a) | base `var(--ts-app-glass)` (Playful: its opaque face); Premium = `--ts-glass-over`
| `onWall`, `compose`, `animate` (UiIcons, not tokens) | MD-578 the item page's base bar and head (U-MD6b-2): On the wall (the Where disc too, `tablet` until now) and Compose from the mockup's lymd.js (its arrow group and sparkles flattened to plain strokes), Animate drawn to match md-09 (a film frame round a picture) | the Lab's UI_ICONS takes them when the Media page is built there; keep them when re-exporting UiIcons |
| `--ts-scrub-band` / `--ts-scrub-clear` / `--ts-segbar-names` / `--ts-segbar-knob` / `--ts-segbar-mark` (component tokens in `Components/Media/Media.uss`, not the theme asset) | MD-343 / MD-477 / MD-561 the time bar `TsSegmentBar` (U-MD7b): 32 pt touch band, >= 12 pt clear under it, the names row, the knob, the current name's top mark | `32px` / `12px` / `24px` / `16px` / `2px`, every style and mode |
