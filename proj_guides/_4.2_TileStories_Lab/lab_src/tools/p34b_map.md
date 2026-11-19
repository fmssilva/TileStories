# P3.4b map: the theme ratchet's last literals (read-only, 2026-11-19)

Snapshot: `lab_src` at HEAD `6e16b19`; counts and line numbers below are HEAD's. **P3.4a wrote while this was read**: by the end
its working copy had lowered world/guide-button.css small_type 4 → 1 (total 776 → 773) and edited guidance/present.css and
present.js (Settings › The guide only: `.vset .vagain/.vnote/.vtry` on tokens, `.vgames` deleted at present.css:285, the
`settingsSlot.guide` hooks). No P3.4b literal changed, but **present.css lines after 285 shift by −1** in its copy.
Nothing in the repo was written. The ratchet and the lint were **copied** into `p34b_map/tools/` and run from there (the real
`theme_ratchet.py` writes its json on `--lower` **and whenever the json is empty**, see §5). Helper scripts there:
`literals.py` (every counted literal with file:line, kind, property, selector: `literals_p34b.tsv`), `incomment.py`,
`deadcss.py`, `lint_all.txt` (the Unity lint's `--all` listing).

---

## 1 · The ratchet now

`ok   theme ratchet: 408 colour literals, 117 phone sizes under 13 px, 187 duration literals and 64 easing curves in 40 files`
(allowed = now: 0 increases, 0 to lower). **776 literals.**

### How it counts (`tools/theme_ratchet.py`)
| Kind | Regex (line) | Counts | Does not count |
|---|---|---|---|
| colours | `COLOUR` :23 | `#hex` (3/4/6/8 digits), `rgb(`, `rgba(`, `hsl(`, `hsla(` | named colours (`white`, `transparent`…), `color-mix(`, `oklch(` |
| small_type | `SIZE` :34 | `font-size:Npx`, `font-size:calc(Npx…`, a `font:` shorthand's first px; **only N < 13** | every size ≥ 13 px, radii, spaces, widths |
| durations | `DURATION` :29 | `0.3s`, `200ms`, an `animate()` option `duration:<digit>` | decades (`1580s`), SVG `s` commands, `duration:PO_MS`, `duration:g?1700:1000` |
| curves | `CURVE` :33 | `cubic-bezier(`, an `animate()` option `easing:"…"` (keywords too) | CSS keywords `ease`, `ease-in-out`, `linear` |

- Files: every `.js` / `.css` under `src/` except `src/editor/` (SKIP_DIRS :20) and `core/theme.js` (SKIP_FILES :21). Not `.html`.
- Regions removed before counting (:31): `/* LAB ONLY { */ … /* } LAB ONLY */` and `/* DATA { */ … /* } DATA */` (CSS and JS alike).
- Comments are **not** stripped: a literal in a comment counts (§7).
- Rule: per file and kind, a count going up, or a file not in the json having any, fails; lower counts ask for `--lower`.

### Per file (owner: P3.4a = guide/*, world/guide-button.*, world/camera-ask.*, agent/*.css)
| File | colours | <13 px | durations | curves | total | owner |
|---|---|---|---|---|---|---|
| core/base.css | 136 | 29 | 5 | 0 | **170** | P3.4b |
| guidance/editor.css | 135 | 32 | 1 | 0 | **168** | P3.4b |
| guidance/present.css | 30 | 9 | 32 | 13 | **84** | P3.4b |
| mascot/azu2d.js | 49 | 0 | 0 | 0 | **49** | P3.4b |
| guidance/present.js | 0 | 0 | 10 | 15 | **25** | P3.4b |
| card/page-open.js | 0 | 0 | 0 | 5 | **5** | P3.4b |
| core/assets.js | 5 | 0 | 0 | 0 | **5** | P3.4b |
| guidance/editor.js | 3 | 0 | 2 | 0 | **5** | P3.4b |
| card/effects.js | 3 | 1 | 0 | 0 | **4** | P3.4b |
| **P3.4b, 9 files** | 361 | 71 | 50 | 33 | **515** | |
| guide/dock.css | 0 | 8 | 32 | 6 | 46 | P3.4a |
| guide/autotour.css | 12 | 7 | 0 | 0 | 19 | P3.4a |
| guide/tour-end.css | 0 | 3 | 12 | 4 | 19 | P3.4a |
| agent/agent.css | 8 | 7 | 0 | 0 | 15 | P3.4a |
| guide/tour.css | 0 | 2 | 10 | 2 | 14 | P3.4a |
| guide/focus.css, guide/teleprompter.css | 1 / 0 | 1 / 2 | 9 / 8 | 1 / 2 | 12 + 12 | P3.4a |
| world/guide-button.css, world/camera-ask.css | 0 / 0 | 4 / 2 | 6 / 6 | 0 / 0 | 10 + 8 | P3.4a |
| guide/tell-more.css, agent/scenes.css | 4 / 5 | 3 / 2 | 1 / 0 | 0 / 0 | 8 + 7 | P3.4a |
| 14 more guide/* files (1-6 each) | 2 | 2 | 21 | 4 | 29 | P3.4a |
| **P3.4a, 25 files** | 32 | 43 | 105 | 19 | **199** | |
| mascot/azu2d.css | 3 | 0 | 19 | 6 | 28 | **nobody** |
| mascot/azu-gl.css | 0 | 0 | 11 | 6 | 17 | **nobody** |
| phone/sheet.css | 10 | 1 | 2 | 0 | 13 | **nobody** |
| mascot/tile-styles.css, azu3d.css, models.css | 1 / 0 / 1 | 1 / 1 / 0 | 0 | 0 | 2 + 1 + 1 | **nobody** |
| **Unassigned, 6 files** | 15 | 3 | 32 | 12 | **62** | |

"The ratchet at 0" needs the 62 unassigned too (§6 gives them a round).

### What the 515 really are (P3.4b)
| Disposition | Count | Where |
|---|---|---|
| Lab chrome: into `LAB ONLY` regions | **360** | editor.css 167, base.css 156, present.css 34, editor.js 3 |
| Art: into `DATA` regions | **41** | azu2d.js 38, present.css 3 (the mascot's flinch and shake) |
| Dead: delete | **24** | azu2d.js:6 (11), base.css:283-285 `.vseg` (11), editor.css:61 `.gdmove` (1), present.css:232 `4s` (1) |
| Counting errors: fix the ratchet | **10** | page-open.js:6 comment (1), double-counted `easing:"cubic-bezier(` (6), base.css:196 `0ms` ×3 |
| Phone: onto tokens | **80** | present.css 46, present.js 21, editor.js 2, page-open.js 2, effects.js 4, assets.js 5 |

---

## 2 · Per file: groups, tokens, Lab-only verdicts

Rule used: **LAB** only when the thing never ships in the app (the Editor, the Lab page, a developer-only screen, a stand-in for
native OS UI). Anything a visitor sees on the phone is tokenised, however small.

### guidance/editor.css (168): the Editor's Guide tab, all LAB
The file's own header (:1-2) says it: "The Guide tab and its Guidance rows (the Editor, IMGUI in Unity)". Its one phone rule,
`.gdchip` (:107), holds no literal. **Verdict: one `LAB ONLY` region around the whole file** (or a `SKIP_FILES` entry; the region is
the uniform mechanism). Not tokenised: the Editor is never themed (THEME_MAP §1.2 last rows, §2.2 "Not a dark mode of the app").

| Group (by colour role) | n | Lines (first ones) | If ever consolidated |
|---|---|---|---|
| gold accent: tab, cues, Custom, changed | 39 | 3, 10, 13, 23, 29, 33, 54, 55, 59, 64, 65, 69… (`#E2C36B` ×13, `#F0D58A` ×5) | `--u-warn` #E8B04A (exact ×2 at :137, :158) |
| text greys: labels, notes, axes | 44 | 9, 13, 21, 23, 24, 28… (`#9AA0A6` ×7 ≈ `--u-dim` #9A9A9A, `#E2E2E2` ×6) | `--u-dim`, `--u-text` |
| grounds and lines | 24 | 19, 20, 42, 45, 47, 49… (`#3A3A3A` ×5, `#1E1E1E` ×3) | `--u-bg`, `--u-field`, `--u-edge` (exact ×4) |
| info blue | 10 | 14, 23, 69, 112, 125, 141, 154 | `--u-sel`, `--u-help` |
| timeline lane kinds (SVG) | 8 | 51, 66 (same 4 colours twice: lanes and legend) | own set |
| red / green / violet | 10 | 93, 103, 120, 126-128 | own set |
| small type (calc 9-12.5 px) | 32 | 11, 15, 18, 19, 28, 31… | none (Editor) |
| duration `.3s` | 1 | 158 (`.gdland` outline fade) | none (Editor) |

By feature: item row :1-15 (9), Preview & Test :16-24 (11), values/help/mix tables :25-40 (12), **curve + simulator timeline
:41-69 (52)**, item form + Editor toast :70-106 (45), seasonal/jokes/sequences :107-129 (22), groups/says/land :130-162 (17).
Only 6 of 135 colours equal an existing `--u-*` value: a consolidation onto the skin is optional, not needed for the ratchet.

### core/base.css (170): 167 LAB, 3 phone
| Lines | What | Literals | Verdict, why |
|---|---|---|---|
| 5, 13, 14 | the Lab page's palette `--bg --ink --muted --accent --rule`, light + 2 dark copies | 15 c | LAB: the page around the phone (THEME_MAP §2.2 row 1) |
| 9-11 | the Editor skin `--u-*` (15 vars) | 15 c | LAB: THEME_MAP §1.2, §4 "one `--u-*` set" |
| 20, 26, 29 | page header `.kicker`, `.steps` | 1 c + 2 t | LAB |
| 30 | `button:focus-visible,…{outline:2px solid #6FA8FF}` | 1 c | **split**: global, it also rings the phone's buttons (§7) |
| 35-46 | the Game view frame `.view .vbar .vtab .ubtn .stagebg` | 8 c + 3 t | LAB: Unity's Game view stand-in |
| 51 | `.ph` bezel `#0F1012` + drop shadow | 2 c | LAB: the device's case, not the app |
| 55 | `.hint` label "The card · title" over the phone (phone/shell.js:26) | 2 c + 1 t | LAB: a Lab annotation |
| 69-75 | `.testtile` "Test · not in the app" (card/demo-card.js:19-21) | 6 c + 2 t | LAB: developer-only, never in a build (DevFeatureBuildGuard) |
| 90-98 | Demo Components marks: `.item.flash` (flashRef, phone/shell.js:31-32), `.tag`, `.item.focus` "EDITING" | 8 c + 2 t + 1 d | LAB: the Editor pointing into a developer-only screen |
| 196 | `.mv` `var(--delay,0ms)` ×3 | 3 d | phone, but **zero**: no token; the ratchet should ignore `0s`/`0ms` (§5) |
| 208-286 | the POI Editor (IMGUI): `.ed .fo .badge .row .seg .tbl .kicon .sc .json .tip .vseg…` | 78 c + 19 t + 1 d | LAB; **`.vseg` :283-285 is dead (11)** |

The LAB rows are already in three blocks (:4-55, :69-98, :208-286); with the existing region at :146-158 that is 4-5 region pairs.

### guidance/present.css (84): 34 LAB, 3 DATA, 1 dead, 46 tokens
**LAB (34)**, both already named LAB in THEME_MAP §1.2 and tests/test10t.js:53:
| Lines | What | n |
|---|---|---|
| 69-70 | `.gdchip`, the Editor's ×10 demo clock (`#16181C #F4F1EA`, shadow, 12.5 px) | 5 |
| 142-164 | the OS permission alert and OS Settings **stand-ins** (`.gdpg-scrim/alert/abtn/standin/set/setback/setrow/sw`): native UI in the app, never drawn by it | 29 (26 c, 1 t, 2 d) |

**Phone (50)**: every colour is already a token; what is left is motion and small type.
| Group | n | Lines | Token |
|---|---|---|---|
| curve `.2,.8,.2,1` / `.2,.8,.3,1` / `.3,.9,.4,1` | 8 | 22, 34, 39, 138, 170, 208, 283, 333 | `--ts-ease` (call 24 G7: ".2,.8,.2,1 is --ts-ease") |
| overshoot `.2,.8,.3,1.4` / `.2,.8,.3,1.5` | 2 | 273, 303 | `--ts-ease-emphasis` (ease-out-back) |
| `.4,0,.2,1` (Azu walking to the found point) | 2 | 338 ×2 | `--ts-ease-in-out` |
| `.22s` | 2 | 22, 170 | `--ts-duration` (exact) |
| `.25s`, `.26s` | 3 | 208, 327 ×2 | `--ts-duration` (0.22) |
| exit fades `.16s` ×4, `.2s` ×3, `.3s` (opacity) | 8 | 23 ×3, 36, 104, 210 ×2, 231 | `--ts-duration-fade` (0.2) |
| `.3s`, `.32s`, `.35s`, `.4s`, `.42s` | 8 | 60 ×2, 62, 138, 273, 279, 283, 303 | `--ts-duration-slow` (0.36) |
| ring pulse `.9s` | 2 | 34, 39 | `calc(var(--ts-duration-pulse) / 2)` = 0.9 exact (precedent card-base.css:78) |
| seek ring spin loop `2.4s` | 1 | 328 | `--ts-duration-pulse` (1.8: spins faster, ask the developer) |
| found glint `1.1s`, walk to it `1s` ×2 | 3 | 333, 338 ×2 | **no token fits**: PROPOSED `--ts-duration-long` 1.1s ("a one-shot that leads the eye to a place: the glint, the walk, the demo finger"; also present.js ×7) |
| bar drain `4s` | 1 | 232 | **delete**: both creators set it inline (present.js:515, :668) |
| small type 10-12 px | 7 | 94, 179, 197, 221, 245, 275, 300 | `--ts-size-eyebrow` (13); :179 and :245 are glyphs (✓ in a 22 px disc, ✕ in a 24 px mark): an icon would be better |
| Azu's flinch `.5s` + `.3,1.4,.5,1`, shake `.6s` | 3 | 321, 323 | DATA: a mascot reaction (a Rive state, like azu2d.css's), not theme motion |

### guidance/present.js (25 = 21 values + 4 double counts): phone, `motionMs()` / `motionEase()`
| Line | What | Literal | Token |
|---|---|---|---|
| 168 | Azu's hop to the bubble | 420, `.3,.7,.4,1` | `motionMs("slow")`, `motionEase("out")` |
| 268 | the glint's sweep | 1100, `.45,0,.3,1` | long (new), `motionEase("inout")` |
| 269 | the glint's halo | 1300, `ease-in-out` | long ×1.2 (derived, precedent phone/grabber.js:14), `inout` |
| 297, 299 | the ghost finger, its ripple | 1400, 650, `ease-out` ×2 | long ×1.25, `slower`; `out` |
| 304 | the finger's tap or drag | `ease-in-out` (and 1700/1000, **uncounted**) | `inout`; long ×1.5 / long |
| 377, 378 | first pages: page in, alert in | 320 + `.2,.8,.2,1`; 200 + `ease-out` | `slow` + `out`; `fade` + `out` |
| 384-386 | Azu forms from the tile | 1150 ×2, 1100; `.2,.8,.2,1`, `ease-out`, `ease-in-out` | long; `out`, `out`, `inout` |

### guidance/editor.js (5)
| Line | What | Verdict |
|---|---|---|
| 391 | `gdDemoSwipe`: the bubble swiped away on the phone, `translate .3s ease, opacity .3s ease` | phone motion (the demo must match the visitor's swipe): `motionMs("slow")` / `var(--ts-duration-slow)` |
| 522 | `GD_KIND_INK` app/content/fun: the Editor timeline's kind colours | LAB |

### card/page-open.js (5 = 2 real + 1 comment + 2 double counts)
| Line | Literal | Token |
|---|---|---|
| 6 | `cubic-bezier(.2,.8,.2,1)` in the header comment | reword ("the theme's ease") |
| 40 | opening `easing:"cubic-bezier(.2,.8,.2,1)"` | `motionEase("out")` (= `--ts-ease`) |
| 54 | closing `easing:"cubic-bezier(.3,0,.2,1)"` | `motionEase("inout")` |
| 13 | `PO_MS=460`, `PO_BACK_MS=380` (**uncounted**) | `motionMs("slower")` 500, `motionMs("slow")` 360 |

### card/effects.js (4)
| Line | What | Token |
|---|---|---|
| 28 | Tone band shade `rgba(0,0,0,.55) / .25 / 0` (a card effect, phone) | the hero's ramp: `--ts-hero-glow`, `--ts-top-shade` @50 %, `--ts-clear`, as `.hero::after` (base.css:61, `unity: ramp`) |
| 30 | "Replay: …" caption, 12 px (a Demo Components frame) | `--ts-size-eyebrow` (one inline edit; LAB would need a region inside a JS string) |

### core/assets.js (5): the Today Map's pin (`PIN`, used only at card/elements.js:41)
`#7fe3c4`, `#0e9a7c` ×2, `#0b7a62`, `#fff`. **Preferred:** the Locate pin's classes (components/card.css:56-61:
`.ts-locate--c-teal`, `__hi`, `__lo`, `__body`, `__disc`, `__dot`) = `--ts-locate-teal-hi/-lo`, `-rim` (#086C56 light, #7FE3C4
dark: `#0b7a62` has no exact match), `--ts-locate-disc`. **Fallback:** a DATA region (it only draws inside the map's DATA art).

---

## 3 · The mascot

### mascot/azu2d.js (49): no UI styling at all
| Lines | What | n | Verdict |
|---|---|---|---|
| 6 | the first `MASCOT` svg | 11 | **dead**: line 9 reassigns `MASCOT` before anything reads it (states.js:8, models.js:31, azu-gl.js:75 read it at run time) |
| 9-19 | `MASCOT` 2.5D: tile gradient `#FFFFFF #F4EEE3 #E2D6C1`, depth `#173E7E`, rim/feet/glaze `#1F4E9C` ×6, eyes and mouth `#1A1814` ×3, eye lights and glint `#fff` ×3, cheeks `#E79AB7` ×2, ground shadow `rgba(0,0,0,.2)` | 19 | DATA: palette + path data |
| 26 | `azMouth2d`'s open-mouth fill `#7A2333` | 1 | DATA: hoist into the region as a named const |
| 77-80 | `AZPROPS` water, cookie, fan, scarf | 18 | DATA: the props' art |

38 live uses, 21 distinct colours. Suggested shape: one `DATA {}` region at the top holding a palette object (`AZ_ART`) plus the
`MASCOT` and `AZPROPS` strings built from it. THEME_MAP §1.2 already says "#1F4E9C … in mascot/azu2d.js are the mascot's art, not
theme". Unity: the Rive file / sprites (azu2d.js:46). The MOUTH paths (:21-22) and MOODS hold no literal; the Editor rows (:108-127) none.

### The mascot's CSS (unassigned, but needed for 0)
| File:lines | What | n | Verdict |
|---|---|---|---|
| azu2d.css:4 | brow stroke `#1A1814` | 1 | DATA (the art's ink) |
| azu2d.css:5, 14-28, 36 | blink `.09s`; reactions giggle, spin, jump, laugh, fall, chew, drink; water drain, prop use | 13 | DATA (Rive states) |
| azu2d.css:2, 3, 4 | Azu moving (`top .6s`, `right .7s`, 2 curves), turning `.35s`, mood change `.2s` ×2 | 7 | tokens: `slower`/`emphasis`, `slower`/`in-out`, `slow`, `duration` |
| azu2d.css:33, 39 | the prop button (shadow, `propin .4s` overshoot, pulse 1.4 s) and the bubble (shadow, `.25s`) | 7 | tokens: `--ts-shadow-raised` (+ `unity: sprite`), `slow`/`emphasis`, `pulse`, `duration` |
| azu-gl.css:4-7, 16 | the same reactions again for the light Azu, plus enter | 14 | DATA (duplicates azu2d.css: §7) |
| azu-gl.css:2, 10 | turn `.35s`; peek rise `.6s` + overshoot | 3 | tokens: `slow`; `slower`/`emphasis` |

---

## 4 · Unity lint in the P3.4b files (`tools/unity_lint.py`, CSS only)
| File | Items | Kinds | In LAB parts | On the phone |
|---|---|---|---|---|
| core/base.css | 23 | translate 5, clip-path 4, inherit 3, perspective 2, gradient 2, 3D rotate, @keyframes, background-clip:text, dashed, filter, outline, soft shadow (1 each) | 9 (`.ph`, `.testtile` ×3, `.tbl`, `select.u`, `.focusing .item`, `flash`, the global focus ring) | 14: `.mv` clip-path ×4 + translate, `bob` ×2 / `drift` ×2 translate, `.tilerow` perspective + rotateY, `.trv` perspective, `.shine` clip-text, `.prev` inherit |
| guidance/editor.css | 10 | outline 4, dashed 2, soft shadow 2, `:has()` 1, inherit 1 | 10 | 0 |
| guidance/present.css | 56 | @keyframes 14, soft shadow 14, cubic-bezier 12, inherit 5, translate 5, filter 2, outline 2, dashed 1, gradient 1 | 1 (`.gdchip`) | 55 |

- The lint does **not** skip `LAB ONLY` regions: moving Lab chrome into regions lowers the theme ratchet, not the lint.
- present.css's 12 cubic-beziers go with the ratchet's curves. Its 13 phone shadows: depth (`.gdbub`, `.gdtail`, `.gdtry`,
  `.gdbeat`, `.bt-paper`, `.bt-range` thumb, `.gdshowback`, the strip's chips, `.tl-word/-msg/-heard`) onto `--ts-shadow-floating /
  -raised / -overlay` tagged `unity: sprite` (**dark panels then lose them**: the elevation colours are clear in dark, today's
  `--ts-glass-shadow` is not); glows (`.gdglint.still`, `.gdfound`) a glow sprite. 14 `@keyframes` need `/* tween: */` tags.
- JS animations the lint cannot see: page-open.js:38-40, 52 animate `clipPath` (Unity: no clip-path) and `transform: translate`;
  present.js:269 animates `boxShadow` (Unity: a sprite's tint/scale instead).

---

## 5 · "The build refuses new literals"

**Today build.py already fails** when the ratchet fails (build.py:733, after writing the page). What breaks the promise:

| # | Problem | Where | Effect |
|---|---|---|---|
| A | `if '--lower' in sys.argv or not base:` re-baselines when the json is **empty** | theme_ratchet.py:65 | at 0 the json is `{}`: the next build writes the new counts into it and passes. The goal state disables the ratchet. |
| B | `--lower` writes `now` as is | :66 | running it blesses increases too |
| C | comments counted; `easing:"cubic-bezier(` counted twice; `0ms` counted | :23-33 | 10 false counts in P3.4b |
| D | forms not counted | | durations in constants or ternaries (page-open.js:13, present.js:304), named colours, `color-mix(` |
| E | publish ignores the checks | tools/publish.py:33-35 only checks the page exists | a failed build's page still publishes |
| F | regions are unchecked | | anyone can wrap phone UI in `LAB ONLY` |

**Smallest design (theme_ratchet.py, about 10 lines; build.py unchanged):**
1. Initialise only when the json **file** is missing (`not os.path.exists(JSON)`), never when it is `{}`. With `{}` every file is
   "new": any literal fails (the unity lint's STRICT mode, same idea).
2. `--lower` lowers only: per file and kind `min(now, base)`; drops files at 0; never adds a file; still prints and fails increases.
3. Count accurately: strip `/* */` comments first; `CURVE` = `cubic-bezier\(|\beasing\s*:\s*["'](?!cubic-bezier)`; skip zero
   durations (`(?!0*\.?0+m?s\b)`).
4. Print the number of `LAB ONLY` / `DATA` regions per file and keep it in the json as a fifth kind (`regions`): a new region is an
   increase, so it shows in review (answers F with no list to maintain).
5. tools/publish.py runs the three checks before uploading (E).

Risks:
- test10t.js:62 asserts the guide's colour share `> 0` (and ≤ 70); it includes guidance/present.css. At 0 it fails: make it `=== 0`.
- test10t.js:53's LAB selector list duplicates the regions: once present.css has its regions, read the region-stripped text instead.
- test11b.js:107 checks `SKIP_DIRS` holds `'editor'` and not `'card'`: keep SKIP_DIRS as is (prefer the region over a skip entry).
- Changing the counting (step 3) changes counts: ship it with its json in the same commit (the one allowed raise is none: every
  change lowers).
- Counting D's forms would raise counts: leave named colours and `transparent` (= `--ts-clear`, 96 uses) out; count the JS
  constants by convention instead (a duration is `motionMs()`), or accept them as known gaps.

---

## 6 · Proposed split (rounds so far: ~80-100 literals + tests)

| Round | Scope | Literals off | Visible change | Tests |
|---|---|---|---|---|
| **P3.4b1** | regions: LAB 360, DATA 41 (azu2d.js, present.css :321-324); deletes 24; ratchet fixes 1-4 (§5); test10t/11b updates | **~435** (mechanical) | none (only the dead code goes) | a ratchet self-test on a fixture (each literal form, a comment, a double easing, `0ms`, `{}` json stays strict, `--lower` never raises); a capture-equality check of the Guide tab, the Editor, the stand-ins |
| **P3.4b2** | the 80 phone literals: guidance/present.css + .js, editor.js:391, page-open.js, effects.js, assets.js; `--ts-duration-long` proposed; present.css's lint (shadows, tween tags, translate) | **80** (+55 lint) | yes: timings, dark-mode shadows on the beats and the strip, the seek ring's spin | Reduced / Cuts reach every guidance animation (bubble, ring, finger, glint, beat, first pages, page opening); dark captures of the beats and strip; developer review of the duration table |
| **P3.4b3** | after P3.4a lands: the 62 unassigned (azu2d.css 28, azu-gl.css 17: DATA vs tokens per §3; phone/sheet.css's wall markers 13; tile-styles/azu3d/models 4: Editor previews, LAB) + any P3.4a remainder; json → `{}`; publish.py runs the checks | **62** | small (Azu's move, bubble, prop; the wall markers) | the build fails on one new literal anywhere (a test writes a temp file in a copy, not in `src/`) |

Order: b1 first (it fixes the counts b2 is measured by, and touches no P3.4a file), then b2, then b3 last. **Overlap to avoid:**
present.css :89-91, :187-188, :285 are "Settings › The guide" (`.vset`), which P3.4a owns and is already rewriting (and
present.js's `settingsSlot.guide` hooks): b1/b2 start from P3.4a's committed present.css/js, re-run `literals.py`, and leave
those rules alone (they hold no ratchet literal). The `--ts-duration-long` proposal needs the developer before b2 builds.

---

## 7 · Surprises

| What | Where | Note |
|---|---|---|
| Dead first `MASCOT` | azu2d.js:6 | overwritten at :9 before use: 11 literals |
| Dead `.vseg` (4 rules) | base.css:283-285 | no reference anywhere: 11 literals |
| Dead `.gdmove` | editor.css:61 | no reference (editor.js draws `.gdghost` only) |
| Dead value `4s` | present.css:232 | `.bt-bar`'s duration is always set inline (present.js:515, :668) |
| Undefined variables | editor.css:19 `--u-line`; editor/texts.css:20 `--u-panel` | never declared: the fallback literal always wins |
| Ratchet counts a comment | page-open.js:6 | 1 |
| Ratchet double-counts | page-open.js:40, :54; present.js:168, :268, :377, :384 | `easing:"cubic-bezier(` matches both alternatives: 6 |
| Ratchet misses | page-open.js:13 `PO_MS=460`, `PO_BACK_MS=380`; present.js:304 `1700:1000` | durations in names and ternaries |
| Ratchet self-disables at 0 | theme_ratchet.py:65 | §5 A |
| Global focus ring hits the phone | base.css:30 | `button:focus-visible…{outline:2px solid #6FA8FF}` styles the phone's buttons too: split into a LAB rule and a phone rule on `--ts-accent` (or the halo ring) |
| Editor sizes multiply a phone variable | editor.css (32), base.css :208-286 | `calc(Npx*var(--ts-text-step,1))`: the step is set only on `.ts-app` roots (theme.js:474), so in the Editor it is always 1 |
| Reactions duplicated | azu2d.css:14-28 and azu-gl.css:4-7 | same 7 timings and curves twice (10 + 12 literals) |
| Page dark palette written twice | base.css:13 and :14 | the prefers-color-scheme and `data-theme` copies (10 literals; the usual pattern, LAB anyway) |
| Lab chrome lives outside `src/editor/` | guidance/editor.css, base.css | why the "Editor is skipped" rule never reached them |
