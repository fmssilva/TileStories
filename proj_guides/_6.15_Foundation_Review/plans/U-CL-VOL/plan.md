# U-CL VOL · plan sheet v2 · the decided V8 glass in Unity, 4 looks (AT-240)
Worker 17 Dec 13:00. Plan gate: nothing is built before the go. v1 (V7l, 12:12) is in git 4ca7187; its graded-colour code is kept and reused here.
`D` = `../../../design_examples/glass_panels/`.

## The reference
Decided print `D/v8_final_DECIDED.jpg` (= `design_review/at1/v8/v8_final.jpg`, 17 Dec, AT-238/239/240):
![V8 final decided](../../../design_examples/glass_panels/v8_final_DECIDED.jpg)

The same page rendered at 2× from `D/v8_mock/mock.html?r=3` (headless Chromium, 390×540 per look, 2 px per pt). This is the side-by-side reference, because the jpg is only 1×:
![V8 render 2x](v8_final_render2x.jpg)
The panel's top-left corner, 2×. Premium light: lit graded rim and 1 px top line, plus a faint top streak (see question 1). Premium dark: V7l line, no glints. Playful light: the hand line with a glint on it. Playful dark: the hand line, a pale lit top and the shine strokes:
![corners](v8_corner_zoom.jpg)
Today's Unity look, for contrast: ![today](today_item_4looks.jpg)

## Values per look (read from mock.html r=3, matching AT-238)
| | Premium light | Premium dark | Playful light | Playful dark |
|---|---|---|---|---|
| contour | rim 2.5 px graded: white 1 → white .72 at 38 % → #14110D .40; thread .75 px #14110D .16 | thread 1 px black .5; top line 2 px white .85; rim 1.5 px white .24 (solid/sec .5 + .13; nested .7 + .2) | as Premium light, thread 0; then the hand line (AT-210, ink #1B1446; nested 1.3 px .35) | hand line cream .88 (nested pale .45); lit top 2 px pale #D6E2FF .85 |
| top line | 1 px, rim + 1 px down, 7 %→93 %, fading at the ends, white 1 | none | 1 px, 14 %→86 % | none |
| glints | top streak + corner star at 1× (faint; question 1) | none | ×1.7 on the hand line, buttons too | ×1.3 + 2 hand-drawn shine strokes top-left, buttons too |
| drop | 0 10px 20px -10px .38 + 0 2px 4px -1px .14 (nested 0 6px 12px -8px .30) | 0 12px 24px -10px black .65 (nested -10 .6) | = Premium light | 0 6px 12px -4px black .5 |
| glass face (panel · bar/row · disc · level-2) | .72 · .62 · .80 · .90 | .74 · .70 · .72 · .80 | = Premium light (AT-237, question 2) | .78 · .76 · .80 · .82 |
| CTA lit disc | gold ring 2 px #F2B544 + .22 halo + glow (today's CTA tokens, AT-217) | same | same + bold hand line 2.6 | same |

## Per component (decided image = V8 final, all 4 columns)
| component | where in the image | design · code · Editor · data |
|---|---|---|
| **panel / glass** | big top panel | design: the look's contour + top line + glints + drop, flat face · code: `glass` TsVolume kind + new `TsGlint` child (one painter: top line, streak, star, shine strokes) · Editor: none · data: `--ts-glass-volume/-drop`, `--ts-glass-panel`, new `--ts-glint-*` per Theme × Mode |
| **level-2 card** | «Lights on at dusk» | design: same rim, softer drop; Playful thin pale hand line · code: `nested` kind + TsGlint · Editor: none · data: `--ts-nested-volume/-drop`, nested face, `--ts-nested-line` |
| **button row (bar)** | the See through · Compose · On the wall · Full panel | design: glass panel at the bar alpha · code: `glass` kind on a TsPanel row · Editor: none · data: `--ts-glass-bar` |
| **disc** | the chevron, film and 4 row discs, the back disc | design: same rim; glint = a corner star at 10 o'clock; no top line · code: `control` kind on `.ts-ibtn__disc` + TsGlint (disc mode) · Editor: none · data: `--ts-control-volume/-drop`, disc face |
| **CTA lit disc** | «On the wall» | design: gold ring + halo over the disc's own glass · code: today's CTA halo (TsHalo), unchanged · Editor: none · data: CTA tokens unchanged |
| **text buttons** | «Open the story» (main), «Save» (secondary) | design: same rim and drop; glints only in Playful (gbtn) · code: `control` kind on `.ts-btn` (not text/soft/plain) · Editor: none · data: control tokens; button faces = palette (out) |
| **Playful hand line** | every Playful piece | design: stays the contour (AT-210), drawn over the rim; Playful light glints sit on the line · code: unchanged painter (`HandShapeRule`/`TsRoughFrame`); TsGlint draws above it · Editor: none · data: `--ts-hand-*` unchanged |
| **demo page** | the whole frame | design: the same frame (panel, panel on a panel, disc row with the lit CTA, main + secondary + back) over the same wall crop (`D/v8_mock/wall.jpg`, 36 % 46 %, height 1180 pt) · code: new App-tab gallery page `DemoV8`, kit parts only, no local look · Editor: none · data: none |

**Code, in order:** (1) VolumeRule/ThemeShadowText take a mid stop: `linear-gradient(c1, c2 38%, c3)` (extends the committed graded colour). (2) `TsGlint` kit child plus its tokens: strength 0 = off, top-line alpha/inset, streak/star scale, shine strokes on/off, colour. (3) Theme tokens migrated to the table above, 4 looks. (4) `DemoV8` page + `Prints_V8Demo` (390×540 at 2×) + sheet script: mockup 2× | Unity per look + a numbered diff list. (5) Delete f38 (`ComponentGalleryVolStudy.cs` and my `Prints_VolOptions`).
**Checks:** ST-56 layer count per kind on the sheets (thread · line + rim · glint · drop ≤ 4); contrast on the worst wall pixel equal to AT-238's (9.4|5.9 · 6.5|4.8 · 9.4|5.9 · 6.0|4.5); face top-to-bottom ≤ 2 % (flat).
**Tests:** VolumeRuleTests (mid stop), ThemeShadowTextTests, a new TsGlint geometry test (pure rule), GlobalSkinGuard, ThemeTokenGuard, ThemeUssStale, ControlGuard, ComponentKitViewTests, DemoPagesGallery prints; runs per `40` §4.

## Checklist
| ID | what it says | where in the plan + image |
|---|---|---|
| AT-240 | V8 final decided: tokens → same demo page → side-by-side | code (1)-(4); V8 final + render 2× |
| AT-239 | Pl A+ along the border, no point stars; Pd B .74; Yl A+ glints on the hand line; Yd .78 shine ++ | values table · corner zoom |
| AT-238 | the values per look and the contrast numbers | values table; checks |
| AT-237 | Pl more shine incl. buttons; Pd more see-through; Yl = Premium light + hand line; Yd more transparent and shinier | values table; question 2 |
| AT-236 | glints: graded rim + streak/star; Playful hand shine strokes; token `--ts-glass-glint` | TsGlint + `--ts-glint-*` · corner zoom |
| AT-235 | the glass_panels style is the reference; Playful = glass + cartoon + hand line | whole plan · render 2× |
| AT-234 | volume from the edge, graded contour, flat face | contour row · corner zoom |
| AT-233 | flat faces | all rows; check «face ≤ 2 %» |
| AT-232 / AT-224 / AT-207 / AT-203 | panels and the nested kind; Pd .94; Playful lit ring | migrated: V8 values replace them (Pd face .74, Playful lit ring → V8 contour) · render 2× |
| AT-223 / AT-230 | controls relief, control drop | disc and text-button rows (V8 rim + drop replace them) |
| AT-216 / AT-217 | world bars neutral glow; gold = CTA + Guide | CTA row (gold only on the CTA); world bars take the glass values, glow unchanged |
| AT-210 / AT-206 | Playful hand line, never a smooth ring | Playful hand line row |
| AT-221 / AT-222 / AT-231 | palettes, glass ladder, Guide panel | out (palette); question 2 |
| ST-53..57, ST-87 (v1 IDs) | V7l line; ST-87 softening | Premium dark keeps the V7l B line (ST-53/55); the rest replaced by AT-238 |
| ST-56 | Unity ≤ 4 layers | checks (layer count on the sheets) |

## Five answers
1. **Replaces / sits beside.** Volume/drop/face tokens of the glass, nested, control, raised and world kinds and the chosen-volume, 4 looks: migrated to the V8 values. The Playful lit ring (AT-232 `--ts-glass-drop`): replaced. f38 study and `Prints_VolOptions`: deleted. Graded-colour code: kept and extended (mid stop). Hand painter, CTA halo, palettes: kept.
2. **Ambiguous** (my recommendation in brackets).
   - (q1) Premium light: AT-238/239 say «no point glints», but the decided page also draws a faint 1× top streak and corner star there (corner zoom) [match the approved print at 1×; the token makes 0 a one-value change].
   - (q2) Playful light in the mock wears the Premium light colours (cream face, navy main button; AT-237 «as cores de Premium claro»), but the brief puts palettes out [take the glass faces (alphas) from V8; keep Playful light's palette (ink, accent, button faces), and list them as explained diff lines].
   - (q3) The mock's world bars and nav are not in the V8 frame [they take the glass values of their look; their neutral glow stays].
3. **First thing the developer sees.** The App tab's `DemoV8` page in the 4 looks, and the sheet mockup | Unity with its diff list; every page that wears these kinds changes with the tokens.
4. **Not testable.** «The same» beyond pixels: the sheet + diff list prove it, not a test. Frosting is not testable either: the mock has no blur, and Unity has none (AT-211), so nothing differs there.
5. **Missing.** No Unity part draws glints or shine strokes yet → `TsGlint` (a kit element first, rule 8). The mock has no Playful light print in Playful colours (q2). The decided jpg is 1×, so the sheet uses my 2× render of the same page.

## Already in the tree
- Committed 4ca7187: graded layer colours, the Playful control hook, f38, the graded tests, plan v1.
- Uncommitted, mine: `Prints_VolDemo`, `Prints_VolOptions`, `Prints_VolBounds` in `DemoPagesGalleryTests.cs` (that file also holds the paused C8 work); new: `v8_final_render2x.jpg`, `v8_corner_zoom.jpg` here.
