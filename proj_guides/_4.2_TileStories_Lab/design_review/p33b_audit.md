# P3.3b audit: the blocks onto the global styles

Read-only audit, 2026-11-18. Nothing in the repo was written. The data comes from a parser I ran over the CSS (rule by rule, so every literal has its selector and its real line number), checked against `tools/theme_ratchet.json`.

## Summary

1. **In scope for P3.3b (CSS):** 100 colour literals, 44 font sizes under 13 px, 35 duration literals (22 fit a token, 13 are loops that have none), 5 easing curves. The ratchet's four counts for the files I read match my parser exactly, file by file (table A1).
2. **Not counted by the ratchet but in scope:** 88 other font sizes, 102 radii, 22 shadows, about 203 spacing values off the 4 pt grid (6, 10, 14, 20, 22 px), 1 colour and 3 sizes in the term popup, which sits in `src/editor/texts.css` (the ratchet skips the Editor folder).
3. **JS is almost clean.** The block kinds' JS writes 2 real colours (the Today Map's inline SVG, `elements.js:39`) and a few inline sizes. Of the ratchet's JS hits in these files, 1 colour (`#fade` in `blocks.js:206`) and 13 durations (`1580s`, `10s`, `20s`, decade words) are false positives. P3.3b should fix the two regexes in `theme_ratchet.py` (this lowers the counts for free).
4. **Files with most literals in scope:** `card/blocks.css` (36 colours, 25 under 13 px, 31 radii, 32 sizes), `card/card-base.css` (25 colours, 9 under 13 px, 12 durations, 27 radii), `core/base.css` lines 109-213 (23 colours, 11 durations, the elements and the demos), `card/elements.css` (9 colours, 14 radii).
5. **Confidence:** colours 24 exact, 71 near, 6 none; sizes under 13 px are all "near" (raising to the 13 pt floor); radii 58 exact, 44 near; durations 8 exact, 14 near, 13 none.
6. **The ratchet's left-out part is large.** In the files I read, 212 colours and 54 sizes under 13 px belong to P3.3a (chrome), the Lab shell, the Lab's editing marks or the POI Editor, not to P3.3b. Most of `core/base.css` (139 of 162 colours) is the Lab frame and the POI Editor.
7. **Strongest Part B 1: one Media frame for every block picture.** `--ts-picture-dim` (call 17 F27) is defined and read by nothing; 20 picture rules each carry their own radius and ground colour.
8. **Strongest Part B 2: block controls break two fixed rules.** Their only edge is `--ts-hair` (1.3 to 1.5 to 1, against a 3 to 1 edge rule) and about 10 of them are 36 to 44 pt tall (the rule is 48). W's chip has the same edge, so this needs one decision, not a B-to-W copy.
9. **Strongest Part B 3: the blocks sit on a 6-point rhythm and a 27-size type scale that the tokens do not know,** so the Density, Roundness and Text-size knobs reach only part of the card. Part B 3 to 5 close this with no new look. Part B has 12 items: B1 to B9 are proposals, B10 is the honest list of where B or W wins, B11 and B12 are smaller.
10. **No proposal changes a value from calls 9, 15, 17 or 22.** Two Part A mappings follow call 17 F18/F19 (Verified and Draft badges) and visibly change B's green and amber; they are flagged in B 11.

---

# Part A: the map for P3.3b

## A0. How I counted

- **Method.** A rule-by-rule CSS parser (comments blanked, newlines kept) lists every colour, font size, radius, shadow, duration and curve with its file, line, selector and property. The ratchet's regexes are the reference. My per-file counts of colours, sizes under 13, durations and curves equal the ratchet's in all 10 CSS files I read.
- **Shadow rows are not extra literals.** A shadow's colour is already one colour literal. The shadow rows add the geometry (offset, blur) because the theme has no token for it.
- **A literal counts once per place it is written.** Several places with the same value are one design value; section A2 lists them.
- **In scope** = block kinds' CSS and JS, the elements, the interactive widgets (Before and After, Hotspot, Turntable, Panorama, Animation, Flip, Hold, Deck, Scroll story, Tilt, Choice, Audio, Knowledge Check), the hero's own rules (the Header block; P3.3a's list does not name it), the term popup, the viewer, Settings (`.vset`, `phone/settings.js`), See it as and Who's exploring (`audiences/*`), Explore (`screen/screen.css`), the pictures for `--ts-picture-dim`.
- **Left out and why** is printed under each file. Rules shared by Settings and Contents (`.vset,.csheet`, `controls.css:6`) are listed once, in scope, and marked shared.
- **Scope calls I made that you may want to reverse:** (a) the hero rules are in; (b) `core/base.css:109-213` (the elements, and the "motion demos" and "effect demos") are in, the demo cards are Lab pages inside the card, 23 colour literals, cheap to move; (c) `.bprev .bt`, `.bprev h3`, `.bprev p` (block titles and text inside a block) are in; the block frame around them (`.bprev.fr-*`, `.rimlit`, `.glasslit`) is out.

## A1. Per-file counts, checked against the ratchet

Each cell reads: ratchet total in that file / in P3.3b's scope / left out. The left-out part is P3.3a's, the Lab shell's or the POI Editor's.

| File | colours (ratchet / P3.3b / left out) | under 13 px | durations | curves | other literals in scope (sizes 13+, radii, shadows) |
|---|---|---|---|---|---|
| audiences/audiences.css | 13 / 5 / 8 | 4 / 0 / 4 | 3 / 3 / 0 | 1 / 1 / 0 | 5 sizes, 3 radii, 1 shadows |
| audiences/lenses.css | 0 / 0 / 0 | 2 / 2 / 0 | 3 / 3 / 0 | 0 / 0 / 0 | 1 sizes, 2 radii, 0 shadows |
| card/blocks.css | 37 / 36 / 1 | 26 / 25 / 1 | 3 / 3 / 0 | 0 / 0 / 0 | 32 sizes, 31 radii, 5 shadows |
| card/card-base.css | 43 / 25 / 18 | 15 / 9 / 6 | 15 / 12 / 3 | 1 / 1 / 0 | 16 sizes, 27 radii, 6 shadows |
| card/controls.css | 4 / 1 / 3 | 7 / 1 / 6 | 2 / 0 / 2 | 1 / 0 / 1 | 3 sizes, 5 radii, 3 shadows |
| card/elements.css | 9 / 9 / 0 | 3 / 3 / 0 | 2 / 2 / 0 | 0 / 0 / 0 | 8 sizes, 14 radii, 2 shadows |
| card/hero.css | 13 / 0 / 13 | 2 / 0 / 2 | 1 / 1 / 0 | 1 / 1 / 0 | 0 sizes, 0 radii, 0 shadows |
| card/hints.css | 6 / 1 / 5 | 0 / 0 / 0 | 4 / 0 / 4 | 0 / 0 / 0 | 1 sizes, 1 radii, 0 shadows |
| core/base.css | 162 / 23 / 139 | 33 / 4 / 29 | 15 / 11 / 4 | 2 / 2 / 0 | 19 sizes, 18 radii, 4 shadows |
| editor/texts.css | n/a (Editor folder) / 1 / 25 | n/a (Editor folder) / 0 / 6 | n/a (Editor folder) / 0 / 0 | n/a (Editor folder) / 0 / 0 | 3 sizes, 1 radii, 1 shadows |
| **Total, CSS** | 101 in scope, 212 left out | 44 / 54 | 35 / 13 | 5 / 1 | |


**Totals to check against the ratchet (whole repo, from the json):** 622 colours, 186 sizes under 13 px, 274 durations, 74 curves in 64 files. The 19 files I read (CSS and JS) hold 308 / 93 / 61 / 6 of them. Of the 308 colours: 100 are P3.3b's CSS, 2 are P3.3b's JS (inline SVG), 5 are swatch demo data (not styling), 1 is a false positive, the rest are P3.3a's, the Lab's or the Editor's. When P3.3b lands, expect the ratchet to drop by about 100 colours, 44 sizes under 13, 22 durations and 4 curves, plus the 14 false positives if the regexes are fixed (`1580s` and `#fade`).

## A2. One value, many places (these become one token each)

| Value | Places in scope | What it is | One token |
|---|---|---|---|
| `#fff` | 26 | words and icons on a dark chip or photo, plus a few white discs and rims | `--ts-on-scrim` (or `--ts-ink` on the `--ts-tag` plate, call 17 F3/F20) |
| `font-size 12px` | 23 | the second-smallest label: captions, counters, chip words, notes | `--ts-size-eyebrow` (13). It is the floor, so 12 is raised. |
| `font-size 11px` | 12 | eyebrows, counters, small badges | `--ts-size-eyebrow` (13) |
| `#111` / `#222` / `#000` / `#0B0A09` | 9 + 2 + 1 + 1 | the dark ground under a picture or video | `--ts-video-letterbox` (#000). One ground, not four. |
| `rgba(0,0,0,.55 / .6 / .65 / .72 / .78)` | 5 + 4 + 1 + 1 + 1 | a label or caption over a picture (four alphas for one role) | the over-media badge surface |
| `rgba(255,255,255,.9 / .92)` | 2 + 2 | a light round button over a photo (Play disc, arrows, Listen) | `--ts-action-button` (white at .94 in light, dark plate in dark) |
| radius `12px` | 27 | pictures, buttons, small cards | `--ts-radius-m` (exact) |
| radius `14px` | 12 | block cards (Audio, Knowledge Check, Next-along, Dialogue bubbles, Actions sticky) | `--ts-radius-m` (near) |
| radius `999px` | 13 | pills and chips | `--ts-pill-radius` / `--ts-chip-radius`; no 999 px (_4.1.7 §3.3) |
| radius `50%` | 17 | discs | `--ts-radius-round` (exact) |
| `.2s` | 5 | a chip or button state change | `--ts-duration-fade` or `--ts-duration` |
| `.35s` / `360ms` | 4 + 3 | a panel or picture move | `--ts-duration-slow` (360 ms) |
| `cubic-bezier(.2,.8,.2,1)` | 3 | the card's entrance and hero ease | `--ts-ease` |
| `26s` / `28s` | 2 + 2 | slow pan and zoom of a picture | none: a new loop token (Part B 7) |
| `1.8s` | 3 | pulse and draw loops | none: a new loop token (Part B 7) |
| `#1F4E9C` and `rgba(31,78,156,…)` | 3 + 3 | azulejo blue in the Family sticker and the pulse | `--ts-accent` |
| shadow `0 8px 20px` / `0 10px 26px` / `0 14px 34px` / `0 12px 28px` | 1 + 1 + 1 + 1 | raised and overlay shadows, written four ways | the elevation 2 and 3 recipes (Part B 6) |

## A4. Every literal, by file

One row per distinct literal in a rule; `x3` means three places, and the lines are listed. Shadow rows repeat colours already counted: they are listed for the geometry. Confidence: exact = same value or same role with the same value; near = nearest token, the value or the role differs a little (the note says how); none = no token covers it.

#### audiences/audiences.css

In scope: 5 colour, 5 font size 13 and over, 3 radius, 1 shadow, 3 duration, 1 easing curve.
Left out (counted by the ratchet, not P3.3b): Editor (Marker > Audiences coverage cells): 2 radius, 4 font size under 13, 8 colour.

| Kind | file:line | Literal | What it styles | Nearest token / component | Conf. |
|---|---|---|---|---|---|
| colour | audiences/audiences.css:4 | `#1F4E9C` x3 | Family ornament: a tile sticker on eyebrows | --ts-accent (azulejo blue (#1E3A8A)) | near |
| colour | audiences/audiences.css:4 | `#F4EEE3` x1 | Family ornament: a tile sticker on eyebrows | --ts-bg | near |
| colour | audiences/audiences.css:5 | `rgba(31,78,156,.35)` x1 | Family ornament: a tile sticker on eyebrows | --ts-accent (through color-mix) (the pulse halo is the accent) | near |
| size | audiences/audiences.css:12 | `26px` x1 | Who's exploring title | --ts-size-display | near |
| size | audiences/audiences.css:17 | `17px` x1 | Who's exploring title | --ts-size-body-open | exact |
| size | audiences/audiences.css:17 | `14px` x1 | Who's exploring title | --ts-size-caption | exact |
| size | audiences/audiences.css:18 | `15px` x1 | Who's exploring Skip | --ts-size-chip | exact |
| size | audiences/audiences.css:19 | `13px` x1 | Who's exploring note | --ts-size-eyebrow | exact |
| radius | audiences/audiences.css:4 | `3px` x1 | Family ornament: a tile sticker on eyebrows | --ts-radius-s | near |
| radius | audiences/audiences.css:13 | `20px` x1 | Who's exploring choice card | --ts-radius-l | exact |
| radius | audiences/audiences.css:15 | `14px` x1 | Who's exploring choice icon | --ts-radius-m (14 sits between m 12 and l 20) | near |
| shadow | audiences/audiences.css:5 | `inset 0 0 0 1px rgba(31,78,156,.35)` x1 | Family ornament: a tile sticker on eyebrows | elevation 1 recipe (0 space-1 0 elevation-1, as components/controls.css:12) | near |
| duration | audiences/audiences.css:9 | `.4s` x1 | Who's exploring screen | --ts-duration-slow (0.36 s) | near |
| duration | audiences/audiences.css:13 | `.2s` x2 | Who's exploring choice card | --ts-duration-fade (0.2 s) or --ts-duration (0.22 s) | near |
| curve | audiences/audiences.css:9 | `cubic-bezier(.2,.8,.2,1)` x1 | Who's exploring screen | --ts-ease (ease-out-cubic) ((.2,.8,.2,1) is an ease-out, close to ease-out-cubic) | near |

#### audiences/lenses.css

In scope: 2 font size under 13, 1 font size 13 and over, 2 radius, 3 duration.

| Kind | file:line | Literal | What it styles | Nearest token / component | Conf. |
|---|---|---|---|---|---|
| size<13 | audiences/lenses.css:4 | `12px` x1 | See it as label | --ts-size-eyebrow (raises 12 to 13: the 13 pt floor) | near |
| size<13 | audiences/lenses.css:11 | `11px` x1 | See it as badge on a block | --ts-size-eyebrow (raises 11 to 13: the 13 pt floor) | near |
| size | audiences/lenses.css:7 | `14px` x1 | See it as chips | --ts-size-caption | exact |
| radius | audiences/lenses.css:7 | `999px` x1 | See it as chips | --ts-pill-radius (24) (a 44-48 pt pill: no 999 px radius (_4.1.7 §3.3)) | near |
| radius | audiences/lenses.css:11 | `999px` x1 | See it as badge on a block | --ts-chip-radius (16) (a 32 pt chip: no 999 px radius (_4.1.7 §3.3)) | near |
| duration | audiences/lenses.css:7 | `.2s` x3 | See it as chips | --ts-duration-fade (0.2 s) or --ts-duration (0.22 s) | near |

#### card/blocks.css

In scope: 36 colour, 25 font size under 13, 32 font size 13 and over, 31 radius, 5 shadow, 3 duration.
Left out (counted by the ratchet, not P3.3b): block frame (P3.3a): 1 colour, 2 shadow, 2 radius; page chips, page chrome (P3.3a): 1 radius, 1 font size under 13.

| Kind | file:line | Literal | What it styles | Nearest token / component | Conf. |
|---|---|---|---|---|---|
| colour | card/blocks.css:12 | `#000` x2 | Story preview caption fade mask | not a design colour: a mask uses alpha only (keep; any opaque value) | exact |
| colour | card/blocks.css:31 | `#1F4A2A` x1 | Sources list | accent badge (call 17 F18: Verified keeps the accent badge) (B paints Verified green (#1F4A2A); the approved rule has no green status badge) | near |
| colour | card/blocks.css:31,36,37,44,45,47,48 | `#fff` x9 | Sources list; Header split-look labels; Header loop badge (+4 more) | --ts-on-scrim (dark glass) or --ts-ink (the --ts-tag plate) (words/glyph on a dark chip or photo) | exact |
| colour | card/blocks.css:31 | `#6B5313` x1 | Sources list | soft badge (call 17 F19 dropped the status tone: Draft is the soft badge) (B paints Draft amber (#6B5313)) | near |
| colour | card/blocks.css:34 | `rgba(255,255,255,.92)` x1 | Header Listen button | --ts-action-button (icon button surface, hero) (a light disc over a photo (#FFFFFF@0.94)) | near |
| colour | card/blocks.css:34 | `#1A1814` x1 | Header Listen button | --ts-ink | near |
| colour | card/blocks.css:36,37 | `rgba(0,0,0,.55)` x2 | Header split-look labels; Header loop badge | over-media badge: --ts-tag plate (default, call 17 F3/F20) or --ts-chrome-glass-hero (hero) (a dark label over a picture; the plate follows the mode, so its words turn --ts-ink (alpha 0.55 now)) | near |
| colour | card/blocks.css:38 | `rgba(0,0,0,.72)` x1 | Header words scrim | --ts-scrim-hero (fixed shade under hero words (#0A0806@0.94)) | near |
| colour | card/blocks.css:38 | `rgba(0,0,0,0)` x1 | Header words scrim | --ts-scrim-hero (fixed shade under hero words (#0A0806@0.94)) | near |
| colour | card/blocks.css:38 | `rgba(0,0,0,.9)` x2 | Header words halo | --ts-text-halo (words halo (#000@0.85)) | near |
| colour | card/blocks.css:43 | `#000` x1 | Video player frame | --ts-video-letterbox (black under video / photos) | exact |
| colour | card/blocks.css:43 | `rgba(255,255,255,.9)` x1 | Video play disc | --ts-action-button (icon button surface, hero) (a light disc over a photo (#FFFFFF@0.94)) | near |
| colour | card/blocks.css:43,45 | `#111` x2 | Video play disc; Video control bar | --ts-ink (glyph on a white disc (#14110D)) | near |
| colour | card/blocks.css:44 | `rgba(0,0,0,.78)` x1 | Video caption | over-media badge: --ts-tag plate (default, call 17 F3/F20) or --ts-chrome-glass-hero (hero) (a dark label over a picture; the plate follows the mode, so its words turn --ts-ink (alpha 0.78 now)) | near |
| colour | card/blocks.css:45 | `#111` x1 | Video control bar | --ts-video-letterbox (dark ground under a picture or video (#000)) | near |
| colour | card/blocks.css:45,47 | `#555` x2 | Video control bar; Picture viewer close button | --ts-chrome-line-hero (a hairline on the dark viewer (#FFFFFF@0.32)) | near |
| colour | card/blocks.css:45 | `#fff` x1 | Video control bar | --ts-on-scrim | near |
| colour | card/blocks.css:47 | `#0B0A09` x1 | Picture viewer | --ts-video-letterbox (dark ground under a picture or video (#000)) | near |
| colour | card/blocks.css:47 | `#F1EEE8` x1 | Picture viewer | --ts-on-scrim-2 (warm off-white on the always-dark viewer (#F1E9DA)) | near |
| colour | card/blocks.css:48 | `#666` x1 | Picture viewer counter chips | --ts-chrome-line-hero (a hairline on the dark viewer (#FFFFFF@0.32)) | near |
| colour | card/blocks.css:48 | `#fff` x1 | Picture viewer counter chips | none (a photo frame's white rim) (Playful's --ts-outline is the nearest look; else a decor role) | none |
| colour | card/blocks.css:49 | `#BDB6AA` x2 | Video caption | none (a muted text on always-dark) (a --ts-on-scrim-3 role; solid, 9:1 on #0B0A09) | none |
| size<13 | card/blocks.css:2,6,15,19,27,36,37 | `11px` x7 | block title eyebrow; Status scale chips; Dialogue bubbles (+4 more) | --ts-size-eyebrow (raises 11 to 13: the 13 pt floor) | near |
| size<13 | card/blocks.css:7,29,31 | `10px` x3 | Quick Facts chips look; Today Map then/now; Sources list | --ts-size-eyebrow (raises 10 to 13: the 13 pt floor) | near |
| size<13 | card/blocks.css:8,10,11,13,18,19,20,23..+6 | `12px` x15 | Quick Facts big-numbers look; Actions circles; Actions sticky look (inside the block) (+11 more) | --ts-size-eyebrow (raises 12 to 13: the 13 pt floor) | near |
| size | card/blocks.css:4,8,16,25,32,44,46,49 | `14px` x8 | Timeline/Related card tile; Quick Facts big-numbers look; Dialogue reply buttons (+4 more) | --ts-size-caption | exact |
| size | card/blocks.css:4,5,7,9,13,14,23,28..+1 | `13px` x9 | Timeline/Related card tile; Status/Compare ring row; Quick Facts chips look (+6 more) | --ts-size-eyebrow | exact |
| size | card/blocks.css:5,17,30 | `16px` x3 | Status/Compare ring row; Poll option; Related Next-along card | --ts-size-body | exact |
| size | card/blocks.css:8 | `34px` x1 | Quick Facts big-numbers look | --ts-size-hero-narrow | exact |
| size | card/blocks.css:11,15,23,26,28 | `15px` x5 | Actions sticky look (inside the block); Dialogue bubbles; Collect block (+2 more) | --ts-size-chip | exact |
| size | card/blocks.css:20 | `17px` x1 | Knowledge Check true/false | --ts-size-body-open | exact |
| size | card/blocks.css:22 | `18px` x1 | Knowledge Check score | --ts-size-lede | near |
| size | card/blocks.css:24 | `30px` x1 | Feedback stars | --ts-size-display | near |
| size | card/blocks.css:30,47 | `22px` x2 | Related Next-along card; Picture viewer close button | --ts-size-quote | exact |
| size | card/blocks.css:31 | `13.5px` x1 | Sources list | --ts-size-caption | near |
| radius | card/blocks.css:4,16,25,26,43 | `12px` x5 | Timeline/Related card tile; Dialogue reply buttons; Feedback thumbs (+2 more) | --ts-radius-m | exact |
| radius | card/blocks.css:6,45 | `8px` x2 | Status scale chips; Video control bar | --ts-radius-s (8 is between s 6 and m 12) | near |
| radius | card/blocks.css:7,19 | `999px` x2 | Quick Facts chips look; Audio chapter chips | --ts-chip-radius (16) (a 32 pt chip: no 999 px radius (_4.1.7 §3.3)) | near |
| radius | card/blocks.css:9,13,23,34 | `999px` x4 | Actions pill row; Story resume row; Collect block (+1 more) | --ts-pill-radius (24) (a 44-48 pt pill: no 999 px radius (_4.1.7 §3.3)) | near |
| radius | card/blocks.css:10,27,43,47,48 | `50%` x5 | Actions circles; Wall Locator strip; Video play disc (+2 more) | --ts-radius-round | exact |
| radius | card/blocks.css:11,15,20,26,30 | `14px` x5 | Actions sticky look (inside the block); Dialogue bubbles; Knowledge Check true/false (+2 more) | --ts-radius-m (14 sits between m 12 and l 20) | near |
| radius | card/blocks.css:21,27,29 | `10px` x3 | Knowledge Check picture answers; Wall Locator strip; Today Map then/now | --ts-radius-m | near |
| radius | card/blocks.css:31 | `4px` x1 | Sources list | --ts-radius-s | near |
| radius | card/blocks.css:36,37,44 | `6px` x3 | Header split-look labels; Header loop badge; Video caption | --ts-radius-s | exact |
| radius | card/blocks.css:42 | `2px` x1 | Story chapter bar | --ts-radius-s (a bar end) | near |
| shadow | card/blocks.css:26 | `0 0 0 3px color-mix(in srgb,var(--ts-accent) 30%,transparent` x1 | Place in AR focal button | a focus/halo ring: none (accent mixed 30 %) (W has no glow-ring recipe) | none |
| shadow | card/blocks.css:27 | `0 0 0 4px color-mix(in srgb,var(--ts-family-visit) 30%,trans` x1 | Wall Locator strip | a focus/halo ring: none (accent mixed 30 %) (W has no glow-ring recipe) | none |
| shadow | card/blocks.css:35,38 | `none` x2 | Header text-only look; Header words scrim | --ts-shadow-hard / elevation none | exact |
| shadow | card/blocks.css:38 | `0 0 14px rgba(0,0,0,.9),0 0 4px rgba(0,0,0,.9)` x1 | Header words halo | elevation 1 recipe (0 space-1 0 elevation-1, as components/controls.css:12) | near |
| duration | card/blocks.css:39 | `26s` x1 | Header slow pan / zoom | none: an ambient or authored loop (26s) (a new --ts-duration-ambient family) | none |
| duration | card/blocks.css:39 | `28s` x1 | Header slow pan / zoom | none: an ambient or authored loop (28s) (a new --ts-duration-ambient family) | none |
| duration | card/blocks.css:49 | `.25s` x1 | Picture viewer picture | --ts-duration (0.22 s) | near |

#### card/card-base.css

In scope: 25 colour, 9 font size under 13, 16 font size 13 and over, 27 radius, 6 shadow, 12 duration, 1 easing curve.
Left out (counted by the ratchet, not P3.3b): Lab shell (.ph frame, preview tool bar): 2 duration, 8 colour, 4 radius, 2 shadow, 2 font size under 13; section opener (P3.3a): 1 font size under 13; Open Row (P3.3a): 1 font size 13 and over, 1 duration; Editor/Lab-only (.chip, .bcard, .sub2, .assets): 10 colour, 3 font size under 13, 3 radius.

| Kind | file:line | Literal | What it styles | Nearest token / component | Conf. |
|---|---|---|---|---|---|
| colour | card/card-base.css:48 | `#1F6B3A` x1 | Knowledge Check question | --ts-correct (right answer rim (#17541B)) | near |
| colour | card/card-base.css:48 | `rgba(31,107,58,.08)` x1 | Knowledge Check question | --ts-correct-fill (#17541B@0.10) | near |
| colour | card/card-base.css:48 | `#8A2C1D` x1 | Knowledge Check question | --ts-wrong (wrong answer rim (#8E1B12)) | near |
| colour | card/card-base.css:48 | `rgba(138,44,29,.07)` x1 | Knowledge Check question | --ts-wrong-fill (#8E1B12@0.08) | near |
| colour | card/card-base.css:54,55,59 | `#fff` x3 | Before/After handle; Hotspot pin | --ts-action-button (icon button surface, hero) + --ts-ink glyph (a white disc over a photo; alpha .94 and it flips in dark) | near |
| colour | card/card-base.css:54 | `rgba(0,0,0,.4)` x1 | Before/After handle | --ts-elevation-1 (shadow colour) (the colour of the shadow below) | near |
| colour | card/card-base.css:55 | `#111` x1 | Before/After handle | --ts-ink (glyph on a white disc (#14110D)) | near |
| colour | card/card-base.css:56,64 | `rgba(0,0,0,.6)` x2 | Before/After label; 3D Model turntable | over-media badge: --ts-tag plate (default, call 17 F3/F20) or --ts-chrome-glass-hero (hero) (a dark label over a picture; the plate follows the mode, so its words turn --ts-ink (alpha 0.6 now)) | near |
| colour | card/card-base.css:56,64,91 | `#fff` x3 | Before/After label; 3D Model turntable; Hold-to-reveal picture | --ts-on-scrim (dark glass) or --ts-ink (the --ts-tag plate) (words/glyph on a dark chip or photo) | exact |
| colour | card/card-base.css:59 | `rgba(0,0,0,.35)` x1 | Hotspot pin | --ts-elevation-1 (shadow colour) (the colour of the shadow below) | near |
| colour | card/card-base.css:60 | `rgba(255,255,255,.7)` x1 | 0% | none (a pulse ring around a white pin) (color-mix(--ts-on-scrim, transparent)) | none |
| colour | card/card-base.css:60 | `rgba(255,255,255,0)` x1 | 50% | none (a pulse ring around a white pin) (color-mix(--ts-on-scrim, transparent)) | none |
| colour | card/card-base.css:63 | `#111` x1 | 3D Model turntable | --ts-video-letterbox (dark ground under a picture or video (#000)) | near |
| colour | card/card-base.css:73 | `#E9E4D8` x1 | Today Map picture | --ts-surface-2 (one token for both modes (#F4F0E8 / #302D28)) | near |
| colour | card/card-base.css:74 | `#2A2721` x1 | Today Map picture (dark) | --ts-surface-2 (one token for both modes (#F4F0E8 / #302D28)) | near |
| colour | card/card-base.css:90 | `#fff` x1 | Hold-to-reveal picture | --ts-on-scrim (progress arc over a photo) | exact |
| colour | card/card-base.css:90 | `rgba(255,255,255,.25)` x1 | Hold-to-reveal picture | --ts-chrome-line-hero (empty part of a ring over a photo) | near |
| colour | card/card-base.css:91 | `rgba(0,0,0,.55)` x1 | Hold-to-reveal picture | over-media badge: --ts-tag plate (default, call 17 F3/F20) or --ts-chrome-glass-hero (hero) (a dark label over a picture; the plate follows the mode, so its words turn --ts-ink (alpha 0.55 now)) | near |
| colour | card/card-base.css:94 | `rgba(0,0,0,.25)` x1 | Swipe deck | --ts-elevation-2 (shadow colour) (the colour of the shadow below) | near |
| colour | card/card-base.css:99 | `rgba(0,0,0,.12)` x1 | Scroll story | --ts-elevation-1 (shadow colour) (the colour of the shadow below) | near |
| size<13 | card/card-base.css:28,85 | `11px` x2 | block title eyebrow; Flip-card callout | --ts-size-eyebrow (raises 11 to 13: the 13 pt floor) | near |
| size<13 | card/card-base.css:37,44,91 | `12px` x3 | Quick Facts grid; Audio player; Hold-to-reveal picture | --ts-size-eyebrow (raises 12 to 13: the 13 pt floor) | near |
| size<13 | card/card-base.css:56,64,72,79 | `11.5px` x4 | Before/After label; 3D Model turntable; Animation element (+1 more) | --ts-size-eyebrow (raises 11.5 to 13: the 13 pt floor) | near |
| size | card/card-base.css:29 | `21px` x1 | block preview title | --ts-size-heading | near |
| size | card/card-base.css:30,39,55,105 | `15px` x4 | block preview text; Audio Play button; Before/After handle (+1 more) | --ts-size-chip | exact |
| size | card/card-base.css:37 | `16px` x1 | Quick Facts grid | --ts-size-body | exact |
| size | card/card-base.css:46 | `17px` x1 | Knowledge Check question | --ts-size-body-open | exact |
| size | card/card-base.css:47,49,78 | `14.5px` x3 | Knowledge Check question; Practical Info rows; Timeline (vertical) | --ts-size-chip | near |
| size | card/card-base.css:59 | `13px` x1 | Hotspot pin | --ts-size-eyebrow | exact |
| size | card/card-base.css:61,103 | `13.5px` x2 | Hotspot note; Choice element | --ts-size-caption | near |
| size | card/card-base.css:78,99 | `14px` x2 | Timeline (vertical); Scroll story | --ts-size-caption | exact |
| size | card/card-base.css:86 | `15.5px` x1 | Flip-card callout | --ts-size-body | near |
| radius | card/card-base.css:38,45,94 | `14px` x3 | Audio player; Knowledge Check card; Swipe deck | --ts-radius-m (14 sits between m 12 and l 20) | near |
| radius | card/card-base.css:39,55,59,77,90,91 | `50%` x6 | Audio Play button; Before/After handle; Hotspot pin (+2 more) | --ts-radius-round | exact |
| radius | card/card-base.css:40 | `2px` x1 | Audio progress bar | --ts-radius-s (a bar end) | near |
| radius | card/card-base.css:47,61,99 | `10px` x3 | Knowledge Check question; Hotspot note; Scroll story | --ts-radius-m | near |
| radius | card/card-base.css:51,57,63,65,66,73,83,87..+2 | `12px` x10 | Before/After picture; Hotspot picture; 3D Model turntable (+7 more) | --ts-radius-m | exact |
| radius | card/card-base.css:56,64 | `6px` x2 | Before/After label; 3D Model turntable | --ts-radius-s | exact |
| radius | card/card-base.css:79 | `8px` x1 | Swatches element | --ts-radius-s (8 is between s 6 and m 12) | near |
| radius | card/card-base.css:103 | `999px` x1 | Choice element | --ts-pill-radius (24) (a 44-48 pt pill: no 999 px radius (_4.1.7 §3.3)) | near |
| shadow | card/card-base.css:54 | `0 0 6px rgba(0,0,0,.4)` x1 | Before/After handle | elevation 1 recipe (0 space-1 0 elevation-1, as components/controls.css:12) | near |
| shadow | card/card-base.css:59 | `0 2px 8px rgba(0,0,0,.35)` x1 | Hotspot pin | elevation 1 recipe (0 space-1 0 elevation-1, as components/controls.css:12) | near |
| shadow | card/card-base.css:60 | `0 0 0 0 rgba(255,255,255,.7)` x1 | 0% | elevation 1 recipe (0 space-1 0 elevation-1, as components/controls.css:12) | near |
| shadow | card/card-base.css:60 | `0 0 0 8px rgba(255,255,255,0)` x1 | 50% | elevation 1 recipe (0 space-1 0 elevation-1, as components/controls.css:12) | near |
| shadow | card/card-base.css:94 | `0 8px 20px rgba(0,0,0,.25)` x1 | Swipe deck | elevation 2 recipe (0 --ts-space-1 --ts-space-4 --ts-elevation-2, as components/surfaces.css:13) (raised card) | near |
| shadow | card/card-base.css:99 | `0 2px 10px rgba(0,0,0,.12)` x1 | Scroll story | elevation 1 recipe (0 space-1 0 elevation-1, as components/controls.css:12) | near |
| duration | card/card-base.css:42 | `8s` x1 | Audio player | none: an ambient or authored loop (8s) (a new --ts-duration-ambient family) | none |
| duration | card/card-base.css:59 | `2s` x1 | Hotspot pin | none: an ambient or authored loop (2s) (a new --ts-duration-ambient family) | none |
| duration | card/card-base.css:69,70 | `1.8s` x2 | Animation element | none: an ambient or authored loop (1.8s) (a new --ts-duration-ambient family) | none |
| duration | card/card-base.css:69 | `2.4s` x1 | Animation element | none: an ambient or authored loop (2.4s) (a new --ts-duration-ambient family) | none |
| duration | card/card-base.css:70 | `.9s` x1 | Animation element | none: an ambient or authored loop (.9s) (a new --ts-duration-ambient family) | none |
| duration | card/card-base.css:81 | `.6s` x1 | Flip-card callout | --ts-duration-slower (0.5 s) | near |
| duration | card/card-base.css:88 | `.5s` x1 | Hold-to-reveal picture | --ts-duration-slower (0.5 s) | exact |
| duration | card/card-base.css:94 | `.35s` x2 | Swipe deck | --ts-duration-slow (0.36 s) | near |
| duration | card/card-base.css:98 | `.4s` x1 | Scroll story | --ts-duration-slow (0.36 s) | near |
| duration | card/card-base.css:101 | `.15s` x1 | Tilt picture | --ts-duration-fast (0.12 s) | near |
| curve | card/card-base.css:81 | `cubic-bezier(.65,0,.35,1)` x1 | Flip-card callout | --ts-ease (ease-out-cubic) (an ease-in-out for the flip; no token for it) | none |

#### card/controls.css

In scope: 1 colour, 1 font size under 13, 3 font size 13 and over, 5 radius, 3 shadow.
Left out (counted by the ratchet, not P3.3b): Lab-only PROPOSED badge: 1 font size under 13, 1 radius, 2 colour; peek row (P3.3a): 1 font size 13 and over, 1 font size under 13; Contents (P3.3a): 2 radius, 2 font size under 13, 1 font size 13 and over; Contents / page tabs (P3.3a): 3 font size 13 and over; page foot, Up next (P3.3a): 2 radius, 2 font size under 13, 2 font size 13 and over; top bar breadcrumb pages (P3.3a): 1 radius, 1 font size 13 and over; section opener (P3.3a): 1 duration, 1 easing curve; block frame, rim light (P3.3a): 1 colour, 1 shadow, 1 radius; nav bar (P3.3a): 1 radius, 2 shadow; sticky action (P3.3a): 1 duration.

| Kind | file:line | Literal | What it styles | Nearest token / component | Conf. |
|---|---|---|---|---|---|
| colour | card/controls.css:6 | `rgba(0,0,0,.32)` x1 | Settings and Contents sheet (one shared rule) | --ts-elevation-3 (shadow colour) (the colour of the shadow below) | near |
| size<13 | card/controls.css:9 | `11px` x1 | Settings sheet | --ts-size-eyebrow (raises 11 to 13: the 13 pt floor) | near |
| size | card/controls.css:7 | `17px` x1 | Settings title row | --ts-size-body-open | exact |
| size | card/controls.css:8 | `14px` x1 | Settings title row | --ts-size-caption | exact |
| size | card/controls.css:11 | `13px` x1 | Settings option pills | --ts-size-eyebrow | exact |
| radius | card/controls.css:6 | `20px` x1 | Settings and Contents sheet (one shared rule) | --ts-radius-l | exact |
| radius | card/controls.css:8 | `50%` x1 | Settings title row | --ts-radius-round | exact |
| radius | card/controls.css:11 | `999px` x1 | Settings option pills | --ts-pill-radius (24) (a 44-48 pt pill: no 999 px radius (_4.1.7 §3.3)) | near |
| radius | card/controls.css:27 | `4px!important` x1 | roundness override of block parts | delete the rule: the roundness knob already sets --ts-radius-s/m/l (Sharp 4/8/12, Round 8/16/24) (B wrote a second, hand-made roundness) | exact |
| radius | card/controls.css:28 | `24px!important` x1 | roundness override of block parts | delete the rule: the roundness knob already sets --ts-radius-s/m/l (Sharp 4/8/12, Round 8/16/24) (B wrote a second, hand-made roundness) | exact |
| shadow | card/controls.css:6 | `0 14px 34px rgba(0,0,0,.32)` x1 | Settings and Contents sheet (one shared rule) | elevation 3 recipe (0 --ts-space-2 --ts-space-6 --ts-elevation-3, as components/surfaces.css:70) (a popup or sheet) | near |
| shadow | card/controls.css:12 | `inset 0 0 0 1px var(--ts-ink)` x1 | Settings option pills | --ts-chosen-border with --ts-outline (the chosen ring) | near |
| shadow | card/controls.css:35 | `none` x1 | term popup | --ts-shadow-hard / elevation none | exact |

#### card/elements.css

In scope: 9 colour, 3 font size under 13, 8 font size 13 and over, 14 radius, 2 shadow, 2 duration.

| Kind | file:line | Literal | What it styles | Nearest token / component | Conf. |
|---|---|---|---|---|---|
| colour | card/elements.css:8 | `#fff` x1 | postcard picture frame | none (a photo frame's white rim) (Playful's --ts-outline is the nearest look; else a decor role) | none |
| colour | card/elements.css:8 | `rgba(0,0,0,.18)` x1 | postcard picture frame | --ts-elevation-2 (shadow colour) (the colour of the shadow below) | near |
| colour | card/elements.css:10,13,21 | `#fff` x3 | Steps element; video badge on a picture; Gallery grid | --ts-on-scrim (dark glass) or --ts-ink (the --ts-tag plate) (words/glyph on a dark chip or photo) | exact |
| colour | card/elements.css:13,21 | `rgba(0,0,0,.55)` x2 | video badge on a picture; Gallery grid | over-media badge: --ts-tag plate (default, call 17 F3/F20) or --ts-chrome-glass-hero (hero) (a dark label over a picture; the plate follows the mode, so its words turn --ts-ink (alpha 0.55 now)) | near |
| colour | card/elements.css:24 | `rgba(255,255,255,.9)` x1 | Gallery arrows | --ts-action-button (icon button surface, hero) (a light disc over a photo (#FFFFFF@0.94)) | near |
| colour | card/elements.css:24 | `#111` x1 | Gallery arrows | --ts-ink (glyph on a white disc (#14110D)) | near |
| size<13 | card/elements.css:16 | `11px` x1 | Audio speed chip | --ts-size-eyebrow (raises 11 to 13: the 13 pt floor) | near |
| size<13 | card/elements.css:19 | `10.5px` x1 | Swatches element | --ts-size-eyebrow (raises 10.5 to 13: the 13 pt floor) | near |
| size<13 | card/elements.css:25 | `12px` x1 | Gallery marks | --ts-size-eyebrow (raises 12 to 13: the 13 pt floor) | near |
| size | card/elements.css:10,13 | `13px` x2 | Steps element; video badge on a picture | --ts-size-eyebrow | exact |
| size | card/elements.css:12 | `15px` x1 | Steps element | --ts-size-chip | exact |
| size | card/elements.css:12,17 | `14px` x2 | Steps element; Audio caption line | --ts-size-caption | exact |
| size | card/elements.css:21,24 | `20px` x2 | Gallery grid; Gallery arrows | --ts-size-heading | exact |
| size | card/elements.css:26 | `64px` x1 | picture placeholder initial | --ts-size-dropcap | near |
| radius | card/elements.css:2,22 | `6px` x2 | inverse title element; Gallery filmstrip thumbs | --ts-radius-s | exact |
| radius | card/elements.css:7,22,23,24 | `12px` x4 | inverse quote element; Gallery filmstrip; Gallery stack (+1 more) | --ts-radius-m | exact |
| radius | card/elements.css:8 | `6px!important` x1 | postcard picture frame | --ts-radius-s | exact |
| radius | card/elements.css:10,13,24,25 | `50%` x4 | Steps element; video badge on a picture; Gallery arrows (+1 more) | --ts-radius-round | exact |
| radius | card/elements.css:15 | `999px 999px 12px 12px!important` x1 | Pair-of-pictures element | --ts-pill-radius over --ts-radius-m (the arch frame; radius tokens do not give an arch) | near |
| radius | card/elements.css:16 | `999px` x1 | Audio speed chip | --ts-chip-radius (16) (a 32 pt chip: no 999 px radius (_4.1.7 §3.3)) | near |
| radius | card/elements.css:21 | `10px` x1 | Gallery grid | --ts-radius-m | near |
| shadow | card/elements.css:8 | `0 8px 20px rgba(0,0,0,.18)` x1 | postcard picture frame | elevation 2 recipe (0 --ts-space-1 --ts-space-4 --ts-elevation-2, as components/surfaces.css:13) (raised card) | near |
| shadow | card/elements.css:22 | `0 0 0 2px var(--ts-ink)` x1 | Gallery filmstrip thumbs | --ts-chosen-border (2px) with --ts-ink | near |
| duration | card/elements.css:27 | `28s` x1 | picture slow zoom / pan | none: an ambient or authored loop (28s) (a new --ts-duration-ambient family) | none |
| duration | card/elements.css:27 | `26s` x1 | picture slow zoom / pan | none: an ambient or authored loop (26s) (a new --ts-duration-ambient family) | none |

#### card/hero.css

In scope: 1 duration, 1 easing curve.
Left out (counted by the ratchet, not P3.3b): Lab-only (preview tool bar, test tile): 2 font size 13 and over, 13 colour, 2 font size under 13, 1 radius; peek row (P3.3a): 1 radius.

| Kind | file:line | Literal | What it styles | Nearest token / component | Conf. |
|---|---|---|---|---|---|
| duration | card/hero.css:5 | `.35s` x1 | Header picture | --ts-duration-slow (0.36 s) | near |
| curve | card/hero.css:5 | `cubic-bezier(.2,.8,.2,1)` x1 | Header picture | --ts-ease (ease-out-cubic) ((.2,.8,.2,1) is an ease-out, close to ease-out-cubic) | near |

#### card/hints.css

In scope: 1 colour, 1 font size 13 and over, 1 radius.
Left out (counted by the ratchet, not P3.3b): cues (P3.3a): 5 colour, 1 font size 13 and over, 2 radius, 3 shadow, 4 duration.

| Kind | file:line | Literal | What it styles | Nearest token / component | Conf. |
|---|---|---|---|---|---|
| colour | card/hints.css:11 | `rgba(0,0,0,.15)` x1 | Settings how-to box | --ts-hair (a hairline) | near |
| size | card/hints.css:11 | `14px` x1 | Settings how-to box | --ts-size-caption | exact |
| radius | card/hints.css:11 | `12px` x1 | Settings how-to box | --ts-radius-m | exact |

#### core/base.css

In scope: 23 colour, 4 font size under 13, 19 font size 13 and over, 18 radius, 4 shadow, 11 duration, 2 easing curve.
Left out (counted by the ratchet, not P3.3b): Lab shell (Game view frame, Unity-skinned bars): 44 colour, 4 font size 13 and over, 6 font size under 13, 7 radius, 2 shadow; chrome icon (P3.3a): 1 radius, 2 colour, 1 font size 13 and over; dead section rules, Lab test tile, nav bar (P3.3a / Lab): 7 colour, 4 radius, 2 font size under 13, 6 font size 13 and over, 1 shadow; Lab editing marks, top bar, page chrome (P3.3a / Lab): 2 radius, 2 font size 13 and over, 3 duration, 8 colour, 2 font size under 13, 1 shadow; POI Editor: 78 colour, 17 radius, 19 font size under 13, 4 shadow, 1 duration, 4 font size 13 and over.

| Kind | file:line | Literal | What it styles | Nearest token / component | Conf. |
|---|---|---|---|---|---|
| colour | core/base.css:58,132 | `#222` x2 | Header picture; picture element | --ts-video-letterbox (dark ground under a picture or video (#000)) | near |
| colour | core/base.css:59 | `rgba(0,0,0,.6)` x1 | Header photo shade | --ts-hero-glow (the photo shade under the words (#0A0806@0.72)) | near |
| colour | core/base.css:59 | `rgba(0,0,0,.25)` x1 | Header photo shade | --ts-hero-glow (the photo shade under the words (#0A0806@0.72)) | near |
| colour | core/base.css:59 | `rgba(0,0,0,0)` x1 | Header photo shade | --ts-hero-glow (the photo shade under the words (#0A0806@0.72)) | near |
| colour | core/base.css:60,147,168,196 | `#fff` x4 | Header words; Video element; motion demo traveller (+1 more) | --ts-on-scrim (dark glass) or --ts-ink (the --ts-tag plate) (words/glyph on a dark chip or photo) | exact |
| colour | core/base.css:60,196 | `rgba(0,0,0,.5)` x2 | Header words; tone-band effect demo | --ts-text-halo (words halo (#000@0.85)) | near |
| colour | core/base.css:60 | `rgba(0,0,0,.4)` x1 | Header words | --ts-text-halo (words halo (#000@0.85)) | near |
| colour | core/base.css:144,165 | `#111` x2 | Video element; motion demo traveller | --ts-video-letterbox (dark ground under a picture or video (#000)) | near |
| colour | core/base.css:146 | `rgba(255,255,255,.92)` x1 | Video element | --ts-action-button (icon button surface, hero) (a light disc over a photo (#FFFFFF@0.94)) | near |
| colour | core/base.css:146 | `#111` x1 | Video element | --ts-ink (glyph on a white disc (#14110D)) | near |
| colour | core/base.css:147 | `rgba(0,0,0,.65)` x1 | Video element | over-media badge: --ts-tag plate (default, call 17 F3/F20) or --ts-chrome-glass-hero (hero) (a dark label over a picture; the plate follows the mode, so its words turn --ts-ink (alpha 0.65 now)) | near |
| colour | core/base.css:168 | `rgba(0,0,0,.6)` x1 | motion demo traveller | over-media badge: --ts-tag plate (default, call 17 F3/F20) or --ts-chrome-glass-hero (hero) (a dark label over a picture; the plate follows the mode, so its words turn --ts-ink (alpha 0.6 now)) | near |
| colour | core/base.css:174 | `#9FD1FF` x1 | shine demo text | --ts-accent-shine (the light stop of the shine; a lighter accent) | near |
| colour | core/base.css:177 | `rgba(31,78,156,.45)` x1 | 0% | --ts-accent (through color-mix) (the pulse halo is the accent) | near |
| colour | core/base.css:177 | `rgba(31,78,156,0)` x1 | 50% | --ts-accent (through color-mix) (the pulse halo is the accent) | near |
| colour | core/base.css:193 | `rgba(0,0,0,0)` x1 | fade-band effect demo | --ts-clear (the transparent end of a gradient) | exact |
| colour | core/base.css:196 | `rgba(0,0,0,.35)` x1 | tone-band effect demo | --ts-text-halo (words halo (#000@0.85)) | near |
| size<13 | core/base.css:147,163,168 | `12px` x3 | Video element; motion demo head; motion demo traveller | --ts-size-eyebrow (raises 12 to 13: the 13 pt floor) | near |
| size<13 | core/base.css:164 | `9.5px` x1 | motion demo path tag | --ts-size-eyebrow (raises 9.5 to 13: the 13 pt floor) | near |
| size | core/base.css:62,110 | `30px` x2 | Header words; .el-title | --ts-size-display | near |
| size | core/base.css:63 | `14px` x1 | Header words | --ts-size-caption | exact |
| size | core/base.css:112,196 | `22px` x2 | heading element; tone-band effect demo | --ts-size-quote | exact |
| size | core/base.css:114 | `18.5px` x1 | lede element | --ts-size-lede | near |
| size | core/base.css:115 | `16.5px` x1 | paragraph element | --ts-size-body-open | near |
| size | core/base.css:116 | `56px` x1 | paragraph element | --ts-size-dropcap | near |
| size | core/base.css:122 | `15.5px` x1 | callout element | --ts-size-body | near |
| size | core/base.css:124 | `25px` x1 | quote element | --ts-size-quote | near |
| size | core/base.css:125 | `72px` x1 | quote element | none | none |
| size | core/base.css:127 | `18px` x1 | quote element | --ts-size-lede | near |
| size | core/base.css:129 | `16px` x1 | list element | --ts-size-body | exact |
| size | core/base.css:136 | `13px` x1 | picture element | --ts-size-eyebrow | exact |
| size | core/base.css:146 | `20px` x1 | Video element | --ts-size-heading | exact |
| size | core/base.css:162,186 | `14.5px` x2 | motion demo head; effect demo card | --ts-size-chip | near |
| size | core/base.css:174 | `15px` x1 | shine demo text | --ts-size-chip | exact |
| size | core/base.css:176 | `13.5px` x1 | pulse demo button | --ts-size-caption | near |
| radius | core/base.css:117,132,143,144,165,166,171 | `12px` x7 | callout element; picture element; carousel element (+3 more) | --ts-radius-m | exact |
| radius | core/base.css:118 | `2px` x1 | callout element | --ts-radius-s (a bar end) | near |
| radius | core/base.css:134 | `999px 999px 12px 12px` x1 | picture element | --ts-pill-radius over --ts-radius-m (the arch frame; radius tokens do not give an arch) | near |
| radius | core/base.css:139 | `10px` x1 | Pair-of-pictures element | --ts-radius-m | near |
| radius | core/base.css:146 | `50%` x1 | Video element | --ts-radius-round | exact |
| radius | core/base.css:147,168 | `6px` x2 | Video element; motion demo traveller | --ts-radius-s | exact |
| radius | core/base.css:160,185 | `14px` x2 | motion demo card; effect demo card | --ts-radius-m (14 sits between m 12 and l 20) | near |
| radius | core/base.css:163,176 | `999px` x2 | motion demo head; pulse demo button | --ts-pill-radius (24) (a 44-48 pt pill: no 999 px radius (_4.1.7 §3.3)) | near |
| radius | core/base.css:164 | `4px` x1 | motion demo path tag | --ts-radius-s | near |
| shadow | core/base.css:60 | `0 1px 1px rgba(0,0,0,.5),0 0 8px rgba(0,0,0,.4)` x1 | Header words | elevation 1 recipe (0 space-1 0 elevation-1, as components/controls.css:12) | near |
| shadow | core/base.css:177 | `0 0 0 0 rgba(31,78,156,.45)` x1 | 0% | elevation 1 recipe (0 space-1 0 elevation-1, as components/controls.css:12) | near |
| shadow | core/base.css:177 | `0 0 0 10px rgba(31,78,156,0)` x1 | 50% | elevation 1 recipe (0 space-1 0 elevation-1, as components/controls.css:12) | near |
| shadow | core/base.css:196 | `0 1px 1px rgba(0,0,0,.5),0 0 8px rgba(0,0,0,.35)` x1 | tone-band effect demo | elevation 1 recipe (0 space-1 0 elevation-1, as components/controls.css:12) | near |
| duration | core/base.css:174 | `2.4s` x1 | shine demo text | none: an ambient or authored loop (2.4s) (a new --ts-duration-ambient family) | none |
| duration | core/base.css:176 | `1.8s` x1 | pulse demo button | none: an ambient or authored loop (1.8s) (a new --ts-duration-ambient family) | none |
| duration | core/base.css:178 | `2.6s` x1 | float demo pin | none: an ambient or authored loop (2.6s) (a new --ts-duration-ambient family) | none |
| duration | core/base.css:190 | `.5s` x1 | tile-row effect demo | --ts-duration-slower (0.5 s) | exact |
| duration | core/base.css:190 | `.35s` x1 | tile-row effect demo | --ts-duration-slow (0.36 s) | near |
| duration | core/base.css:202 | `360ms` x3 | entrance motion (every block) | --ts-duration-slow (0.36 s) | exact |
| duration | core/base.css:202 | `0ms` x3 | entrance motion (every block) | none: a delay of 0 (drop it) | exact |
| curve | core/base.css:190 | `cubic-bezier(.3,1.35,.5,1)` x1 | tile-row effect demo | --ts-ease-emphasis (ease-out-back) (overshoot, Expressive) | near |
| curve | core/base.css:202 | `cubic-bezier(.2,.8,.2,1)` x1 | entrance motion (every block) | --ts-ease (ease-out-cubic) ((.2,.8,.2,1) is an ease-out, close to ease-out-cubic) | near |

#### editor/texts.css

In scope: 1 colour, 3 font size 13 and over, 1 radius, 1 shadow.
Left out (counted by the ratchet, not P3.3b): POI Editor: 25 colour, 6 font size under 13, 6 radius.

| Kind | file:line | Literal | What it styles | Nearest token / component | Conf. |
|---|---|---|---|---|---|
| colour | editor/texts.css:22 | `rgba(0,0,0,.28)` x1 | term popup | --ts-elevation-3 (shadow colour) (the colour of the shadow below) | near |
| size | editor/texts.css:22 | `14px` x1 | term popup | --ts-size-caption | exact |
| size | editor/texts.css:23 | `16px` x1 | term popup | --ts-size-body | exact |
| size | editor/texts.css:29 | `13.5px` x1 | term popup | --ts-size-caption | near |
| radius | editor/texts.css:22 | `14px` x1 | term popup | --ts-radius-m (14 sits between m 12 and l 20) | near |
| shadow | editor/texts.css:22 | `0 12px 28px rgba(0,0,0,.28)` x1 | term popup | elevation 3 recipe (0 --ts-space-2 --ts-space-6 --ts-elevation-3, as components/surfaces.css:70) (a popup or sheet) | near |


## A5. JS that writes styles (in scope)

| file:line | Literal | What it styles | Nearest token / component | Conf. |
|---|---|---|---|---|
| `card/blocks.js:11, 144` | inline `height:170px; border-radius:12px` | the Story preview picture | `--ts-radius-m` (exact); the 170 height has no token (`--ts-media-height` is 220): a Media frame ratio option | exact / none |
| `card/blocks.js:11, 144, 16` | inline `margin-top:12px`, `margin-top:6px` | spacing under a picture, a second dl in Practical Info | `--ts-space-3` (exact); 6 is a half-step, `--ts-space-2` (near) | exact / near |
| `card/blocks.js:95` | SVG `stroke-width="7"`, `font-size="14"`, `r=26` in a 64 viewBox | the Status and Compare ring | the Progress ring form, `--ts-progress-height`; 14 in a 64 box renders about 14 px: `--ts-size-caption` | near |
| `card/blocks.js:206` | `#fade#` | not a colour: a string marker (ratchet false positive) | fix the regex | n/a |
| `card/elements.js:39` | `fill="#9FC1D6"`, `fill="#2E5870"`, `font-size="11"` | the Today Map's drawn water and its "Tagus" label | none: the map is authored art. The 11 is under the floor: `--ts-size-eyebrow`. A map in dark mode keeps light water. | none / near |
| `card/elements.js:42` | `#1F4E9C #C99A3B #B4572E #EFE9DC #4E7A6B` | the swatches element's five sample colours | not styling: demo content, the visitor-facing colour list of a wall. Exempt them from the ratchet (data, not theme). | n/a |
| `card/elements.js:38, 43, 44` | inline `height:60px`, `margin:16px -20px`, `--h:16 / 24 / 40` | a spacer and the full-bleed strip | `--ts-space-4`, `--ts-space-5`, the 20 px gutter (Part B 4) | exact / none |
| `card/interactions.js:13-17` | `translateX(±400px) rotate(±25deg)`, `translateY(6px) scale(.92)` | the swipe deck's throw and stack | none: gesture math, not design values | n/a |
| `card/terms.js:29` | `+6` px | the term popup's gap under the word | `--ts-space-2` (8) | near |
| `card/terms.js:3`, `card/pages.js:7, 13`, `core/content.js`, `core/words.js` | `1580s`, `10s` | decade words and a string key | not durations (ratchet false positives, 12 of the 13) | n/a |
| `card/controls.js:16` | `20s` in an SVG path | not a duration (false positive) | fix the regex | n/a |
| `phone/settings.js`, `audiences/*.js`, `screen/*.js` | none | they write classes only; all style is in the CSS above | nothing to do in JS | n/a |

JS left out: `card/effects.js` (3 colours, 1 size: the section opener's demos, P3.3a), `card/controls.js:120` (`#8A8072`, the section tint, P3.3a), `core/assets.js` (5 colours: the Locate pin, P3.3a).

## A6. Other design values the ratchet does not count

**Touch targets under 48 pt** (`_4.1.7` §2: 48 × 48, 8 between). All should come from the registry's parts, which pad a small visual to a 48 pt target.

| file:line | Size now | What | Registry part |
|---|---|---|---|
| `card/blocks.css:9` | 44 high | Actions pills | Button S (40 visual) or Chip, in a 48 target |
| `card/blocks.css:16, 25` | 44 high | Dialogue replies, Poll, True/False, Feedback thumbs | Choice |
| `card/blocks.css:24` | 44 × 44 | Feedback stars | Icon button M (44 in a 48 target) |
| `card/blocks.css:47` | 44 × 44 | viewer close | Icon button M, surface hero |
| `card/blocks.css:48` | 32 × 32 | viewer counter chips | Progress dots (the viewer's chips become dots, COMPONENT_MAP §2.1 row 16) |
| `card/card-base.css:39` | 42 × 42 | Audio Play | Icon button L (52), kind main |
| `card/elements.css:24` | 36 × 36 | gallery arrows | Icon button S in a 48 target |
| `card/controls.css:8` | 36 × 36 | Settings close | `--ts-chrome-disc` 36 in a 48 target (matches call 15 D1) |
| `card/controls.css:11`, `audiences/lenses.css:7` | 40 high | Settings pills, See it as chips | Segmented (40 track) and Chip (32 in 48) |
| `audiences/audiences.css:18` | 44 high | Skip | Button, kind text |

**Spacing off the 4 pt grid** (about 203 values in `padding`, `margin`, `gap`, `min-height` in scope; `card/blocks.css` 72, `card/card-base.css` 45, `core/base.css` 45, `card/controls.css` 13, `card/elements.css` 12, `audiences/lenses.css` 9, `audiences/audiences.css` 7). Most common: 6 px (42), 14 px (42), 10 px (36), 20 px (11, plus 8 negative bleed margins), 22 px (8), 2 px (6), 9 / 7 / 5 px (5 each), 13 px (4), 11 / 18 / 3 px (3 each). The 20 px page gutter is the big one: it is on the 4 pt grid but not on the space scale (16 / 24). The theme has `--ts-space-1..6` (4 to 32) and no gutter. Nearest-token rule for a token-only pass: 6 to `--ts-space-2` (8) in a gap and to `--ts-space-1` (4) in a tight gap; 10 to 8 (gap) or 12 (padding); 14 to 12 or 16; 22 to 24; 20 stays until Part B 4 settles it.

**Border widths in scope:** 1 px (20), 1.5 px (9), 2 px (4), one 6 px (the postcard frame). Tokens: `--ts-line-width` 1, `--ts-chosen-border` 2, `--ts-choice-border` 2. The 1.5 px is B's option-button edge (Actions pills, Dialogue replies, Poll, thumbs, Settings pills, See it as chips, Who's exploring cards): `--ts-line-width` unchosen, `--ts-chosen-border` chosen.

**`--ts-picture-dim` has no reader.** It is defined (`core/theme.js:149`, `:220`) and used nowhere. The picture rules that need it (each also writes its own radius, ground and `object-fit`): `card/blocks.css:4` (.rcard img), `:21` (.kpic), `:29` (.tnmap), `:30` (.nextalong), `card/card-base.css:52` (.ba), `:58` (.hs), `:88` (.hold), `:95` (.deck), `:98` (.scrub), `:101` (.tilt), `card/elements.css:21-24` (gallery grid, filmstrip, stack, one-at-a-time), `core/base.css:135, 139, 143, 145` (picture, pair, carousel, video), `:167` (traveller demo); backgrounds as images: `card/blocks.css:26` (.arstill), `:36` (.hsplit), `card/elements.css:22` (thumbs), `card/card-base.css:63, 65` (turntable, panorama). `card/blocks.js:11, 144` writes an inline `<img>` for the Story preview. The hero keeps its own shade (call 17 F27).

**Two roundness systems.** `card/controls.css:27-28` forces `4px` (Sharp) and `24px` (Round) on seven block selectors with `!important`. The theme's roundness knob already sets `--ts-radius-s/m/l/xl` (Sharp 4/8/12/16, Round 8/16/24/32). Of the 31 block radii in `blocks.css`, only these seven selectors follow the knob today. Once the blocks use the tokens, delete both rules.

**The text step is applied twice.** Every block size is written `calc(Npx*var(--ts-text-step,1))` (135 declarations in scope). The theme already multiplies every `--ts-size-*` token by the step in `applyTokens` (`core/theme.js:400`). When a size moves to a token, drop the `calc`.

**Term popup lives in the Editor folder.** `.gpop` and `.gterm` are in `src/editor/texts.css:21-29`, so the ratchet skips them: `14px` radius, `0 12px 28px rgba(0,0,0,.28)` shadow, `14px` and `16px` and `13.5px` sizes, all literals. They style a visitor-facing popup. Move them into the card's CSS in P3.3b (or tell the ratchet to count them). The card-side hook is `card/controls.css:35` (`.gpop.under`) and `card/terms.js:24-29`.

---

# Part B: where the global styles could improve the whole

Ranked by how much of the card each one fixes. Every option below is an Editor option with a default (the developer's rule: never either/or). "Unity" says how it is built in the ThemeAsset, `Theme.default.uss`, `CardTokens.uss` and UI Toolkit. UI Toolkit has no `color-mix`, no `box-shadow`, no backdrop blur and (6.3) no `cubic-bezier` in USS, so those need a C# path or a sprite.

## B1. One Media frame for every picture: radius, ground and the dim in one place

- **Problem.** Block pictures are drawn 20 different ways (list in A6). Each writes its own radius (6, 8, 10, 12, 14, or the 999 px arch), its own ground (`#111`, `#222`, `#000`, `#0B0A09`), and its own object-fit. The approved `--ts-picture-dim` (call 17 F27: 0 in light, black at 8 % in dark) is read by nothing, so dark mode shows undimmed photos next to dimmed UI. The video poster fakes a dim with `opacity:.85` (`blocks.css:43`, `base.css:145`): a second, unrelated dim that is also present in light mode.
- **Options.** (a) A registry part `media-frame` (radius token, ground `--ts-video-letterbox`, a dim overlay, arch, bleed, caption) that every picture uses. Recommended default. (b) Write the dim as an overlay rule per picture class (20 places). (c) Leave the video's `.85`. Editor options on the part: Dim Off / Standard (default); Shape Rounded (default) / Arch; Bleed Off / On.
- **Unity.** `MediaFrame`: a rounded `overflow:hidden` element, the picture inside, one child overlay tinted `--ts-picture-dim`. The arch is a mask sprite (a 999 px per-corner radius gives the "egg" problem the theme already avoids for pills). `--ts-picture-dim` is already proposed for the ThemeAsset.
- **Approved values:** uses call 17 F27 exactly; changes none. Flag: the video poster's `.85` (a design value of B's, not approved anywhere) goes away.

## B2. Controls: the edge is too faint and the target is too small

- **Problem.** The only edge of an answer or option button is `--ts-hair`: `blocks.css:9, 16, 25`, `controls.css:11`, `lenses.css:7`, `audiences.css:13`, `card-base.css:47, 103` (23 uses). `--ts-hair` is #D9D2C6 in light: 1.50 to 1 on white and 1.32 to 1 on `--ts-surface-2` (my arithmetic, sRGB). The fixed rule says edges 3 to 1 (`_4.1.7` §2). W's own chip (`components/chips.css:4`) draws the same hair edge, so W has the same gap. In dark `--ts-hair` #3C3A37 on #1C1A17 is about 1.5 to 1. The role that passes is `--ts-line` (#6F665A, 5.6 to 1 on white), which only `talk.css` uses today. Also, 10 controls are 36 to 44 pt (list in A6) against a 48 pt target.
- **Options.** (a) **Control edge role** `--ts-control-edge` = `--ts-line` for a control whose edge is its only boundary (answer, option, choice, segmented), `--ts-hair` stays for dividers and panel rims. Editor option "Control edges": Clear (`--ts-line`, default for choices) / Quiet (`--ts-hair` plus the tonal fill, W's chip today). (b) Keep Quiet everywhere and decide the 3 to 1 rule means only icons and focus rings (WCAG 1.4.11 asks 3 to 1 only where the edge is the sole sign of a control). (c) Make the unchosen fill a step darker so the shape reads without an edge.
- **Targets.** Take them from the parts: Chip, Choice, Segmented, Icon button already pad to 48. No new token.
- **Unity.** `--ts-line` exists. The new role is one alias in `Theme.default.uss`; the ChoiceView and ChipView take it as `border-color`.
- **Approved values:** none changed (`--ts-line` and `--ts-hair` keep their values). Needs the developer's reading of the 3 to 1 rule: see Open questions 1.

## B3. A closed type scale: 27 sizes become 14, and the blocks use roles

- **Problem.** In scope the blocks use 27 distinct font sizes in 135 declarations, 8 of them half-pixels (9.5, 10.5, 11.5, 13.5, 14.5, 15.5, 16.5, 18.5). The theme has 14 size tokens. 44 declarations are under the 13 pt floor (12 px 23 times, 11 px 12 times, 11.5 px 4, 10 px 3). Line heights take 8 values (`/1` 36 times, 1.2, 1.3, 1.35, 1.4, 1.45, 1.18) and there are no line-height or weight tokens. The type roles (`components/type.css`) already bundle size, weight and line height.
- **Options.** (a) Snap each size to the nearest token and move the font shorthand to the type roles (recommended; token-only, no redesign): 9.5 to 12 px labels go to `--ts-size-eyebrow` (13); 13.5, 14, 14.5 to `--ts-size-caption` (14); 15, 15.5 to `--ts-size-chip` (15) for buttons or `--ts-size-body` (16) for paragraphs; 16.5 to `--ts-size-body-open` (17); 18, 18.5 to `--ts-size-lede` (19); 21 to `--ts-size-heading` (20); 22 and 25 to `--ts-size-quote` (22); 30 to `--ts-size-display` (28); 34 stays `--ts-size-hero-narrow`. (b) Add three roles the blocks need and the table lacks: `--ts-size-stat` (34, Quick Facts big numbers and the Knowledge Check score: today it borrows `hero-narrow`), `--ts-size-ornament` (64, the picture placeholder initial and the quote mark; today 56, 64, 72 for three glyphs, against `--ts-size-dropcap` 48), and a type role "label caps" (13, 700, tracking `--ts-open-eyebrow-tracking`) that B's 8 small-caps labels share. (c) Keep half-sizes: not recommended (the Playful ×1.0625 step then rounds them again).
- **Risk to flag.** Raising 11 to 12 px labels to 13 widens seven dense widgets: the Status scale's five cells (`blocks.css:6`, five cells across about 320 px), the viewer counter discs (`blocks.css:48`, 32 px discs with 12 px digits), the hold ring's "Hold" label (`card-base.css:91`, a 54 px disc with a 54 px line height), the 9 and 10 px chips in `card-base.css`. Each needs a layout pass (wrap, or a 2 line label).
- **Unity.** Sizes are USS custom properties already; the three roles are three ThemeAsset lengths plus USS classes `.ts-type-stat` and so on. The text step is applied to the tokens in C# (`ThemeController`), so the `calc` wrapper goes.
- **Approved values:** none changed. `--ts-size-eyebrow` is 13 (call 15 E5/E6 raised Unity's 12). The new roles are additions.

## B4. The 6-point rhythm and the 20 px gutter: the blocks ignore the Density knob

- **Problem.** About 203 spacing values are off the 4 pt grid: 6 (42 times), 14 (42), 10 (36), 22 (8) and the 20 px page gutter (11, plus 8 negative bleed margins). The theme's spacing knob does not reach them: Compact sets `--ts-space-2..6` one step down (`core/theme.js:305`), but the blocks write px, so the Expert audience (Compact) gets the same block padding as Explorer. Also the Compact option itself sets `--ts-space-2` to 6 px, which is off the 4 / 8 grid the fixed rules require.
- **Options.** (a) Snap by the nearest-token rule (A6) and add one card metric `--ts-card-gutter` = 20 px (a CardTokens.uss value, with its own Compact value 16). Recommended: no layout jump bigger than 2 px, and the gutter keeps today's look. (b) Move the gutter to `--ts-space-4` (16): matches Explore and the App screens, but every block reflows (a redesign, not a token pass). (c) Leave the 6 / 10 / 14 steps and add `--ts-space-half` (6): keeps B exactly but adds an off-grid token. Rejected.
- **Unity.** `--ts-card-gutter` goes next to `--ts-touch-target` in `CardTokens.uss`; Compact overrides it in the density class. Block views read the space tokens instead of C# constants.
- **Approved values:** none changed. Call 15 B1 ("no `--ts-space-7`") is respected; the gutter is a card metric, not a space step. It does add a CardTokens entry (call 9's list is about sizes where W and Unity differ; this is a new one). Compact's 6 px is a value from the theme gate (call 15): I only point at it; do not change without a yes.

## B5. Radii: one set, and the knob must reach every block

- **Problem.** 102 radii in scope: `12px` 27, `50%` 17, `999px` 13, `14px` 12, `6px` 10, `10px` 8, and the rest. Only seven selectors follow the roundness knob, through two hand-written override rules (`controls.css:27-28`). `14px` (12 block cards: Audio, Knowledge Check, Next-along, Dialogue bubbles, Actions sticky) sits between `--ts-radius-m` (12) and `-l` (20). The Roundness table in `_4.1.7` §3.3 says cards and panels use the 20 step. The 13 `999px` pills break the "no 999 px" rule.
- **Options.** (a) Snap 14 and 10 to `--ts-radius-m`, 8 and 6 to `--ts-radius-s`, pills to `--ts-pill-radius`, 32 pt chips to `--ts-chip-radius`, delete `controls.css:27-28`. Recommended. (b) Block cards take `--ts-radius-l` (20) as the spec says: rounder, a look change. (c) Both, as an Editor option "Block cards": Medium (default, today's look) / Large (the spec's). The option is one alias token `--ts-radius-card` that resolves to m or l.
- **Unity.** Radii are USS lengths; the alias is one ThemeAsset length. Unity sets radii per corner in USS, so the arch frame (A6) is a mask, not a token.
- **Approved values:** none changed. Option (b)/(c) touches the Roundness table's "cards, panels" column from `_4.1.7`, which is the developer's spec, not a numbered call.

## B6. Shadows: three recipes with their geometry, one text halo, one ring

- **Problem.** The theme has the shadow colours (`--ts-elevation-1/2/3`: 0.20, 0.32, 0.40) but not the geometry. W writes it in each component from the space tokens (`components/surfaces.css:13` `0 --ts-space-1 --ts-space-4`, `:70` `0 --ts-space-2 --ts-space-6`). B writes eight raw shadows: `0 8px 20px .25` (Deck), `0 8px 20px .18` (postcard), `0 2px 10px .12` (Scroll story step), `0 2px 8px .35` (Hotspot pin), `0 0 6px .4` (Before and After knob), `0 14px 34px .32` (Settings), `0 12px 28px .28` (term popup), and soft rings `0 0 0 3 / 4 / 8 / 10 px` with accent or white mixes (Place in AR, Wall Locator, pin pulse, shine pulse). The hero words and the tone band write the same two-layer text shadow (`0 1px 1px .5, 0 0 8px .4`) next to a `--ts-text-halo` colour that has no geometry either.
- **Options.** (a) Name three recipes: floating (elevation 1: 0 / 2 / 8), raised (elevation 2: 0 / 4 / 16), overlay (elevation 3: 0 / 8 / 32), a "halo ring" (width `--ts-chosen-border`, colour accent or `--ts-on-scrim`) and a "text halo" (0 1 1 plus 0 0 8). Every block shadow takes the nearest. Editor option "Shadows": Off / Standard (default) / Strong, already in `_4.1.7` §3.4, picks the recipe set. (b) Leave geometry inline as W does now, and only map the colours. (c) Pure tokens for offset and blur (`--ts-shadow-y-1`, `--ts-shadow-blur-1`...).
- **Unity.** USS has no `box-shadow`. The `surfaces.css` comments already say "unity: sprite (tinted --ts-elevation-N)": three 9-slice sprites (`card_block_shadow` and two more), tinted by the elevation colours. So the geometry is Lab-only data (like the layers, `lab:true`); the Unity truth is the sprite's baked blur. Do not put offsets in the ThemeAsset. Playful's hard shadow (`--ts-shadow-hard`, offset `--ts-outline-width`) is a second recipe the same way.
- **Approved values:** none changed. The elevation colours keep their values; dark panels keep "no shadow" (`--ts-elevation-3` note).

## B7. Motion: a loop family, an ease-in-out, and one entrance curve

- **Problem.** 22 of 35 durations in scope fit the five global ones (.12, .22, .36, .5, fade .2). 13 do not: the hero and picture pan and zoom (26 s, 28 s: `blocks.css:39`, `elements.css:27`), pulse and shine loops (1.8, 2, 2.4, 2.6 s: `card-base.css:59, 69`, `base.css:174-178`), the Audio demo bar (8 s), the Animation element's draw (.9, 1.8, 2.4 s). Easing: the flip needs an ease-in-out (`.65,0,.35,1`, `card-base.css:81`) and there is none in the theme; `.mv` (every block's entrance, `base.css:202`) and three more places use `(.2,.8,.2,1)`, close to but not equal to `--ts-ease` (ease-out-cubic, about `.33,1,.68,1`).
- **Options.** (a) Add `--ts-duration-pulse` (1.8 s), `--ts-duration-drift` (26 s) and `--ts-ease-in-out` (ease-in-out-cubic, which is exactly `.65,0,.35,1`); map `(.2,.8,.2,1)` to `--ts-ease`. Recommended. (b) Leave loops outside the theme (they are ambient, not UI timing) and exempt them from the ratchet. (c) A single `--ts-duration-ambient` for all loops. The loops obey Calm and Reduced already (`base.css:182`, `motion.js`); say so in the token note.
- **Unity.** Durations are USS `transition-duration` or C# tweens; loops are C# tweens from the motion service. `ease-in-out-cubic` is a USS keyword (like `ease-out-cubic`, which `--ts-ease` already uses), so it is buildable without `cubic-bezier`. The entrance curve change (.2,.8,.2,1 to ease-out-cubic) is a small visual change.
- **Approved values:** none changed (120 / 220 / 360 / 500 / fade 200 stay). Three additions.

## B8. Washes: a closed tint scale instead of `color-mix` at eight percentages

- **Problem.** Blocks mix the section colour (`--fam`) or the accent with transparent at 7, 12, 14, 22, 30, 35, 40 and 70 % (`blocks.css:15, 26, 27`, `elements.css:11, 53, 54`, `controls.css:25`, `audiences.css:9, 15`, `base.css` `--famtint`). The theme has two washes (`--ts-result-fill` 14 %, `--ts-family-*-glass` 55 %) and the approved answer fills (10 %, 8 %).
- **Options.** (a) Three steps: faint 7 % (a block's ground), wash 14 % (selected, result fill, the dialogue's "you" bubble), ring 30 % (a halo); each usable with `--fam` or `--ts-accent`. Recommended. (b) Keep per-use percentages. (c) Pre-resolve one tint colour per family per mode in the ThemeAsset (10 families x 3 steps).
- **Unity.** UI Toolkit has no `color-mix`. So tints are computed in C#: `FamilyTint(family, step)` in the theme controller (like the contrast helpers already compose in linear light), or pre-resolved in the asset (option c). Option (a) with a C# helper is buildable.
- **Approved values:** none changed (`--ts-result-fill`, `--ts-correct-fill`, `--ts-wrong-fill` are the same family of values).

## B9. The always-dark role set (viewer, video, captions): add the one missing step

- **Problem.** The viewer and video player use 5 hand-picked darks: ground `#0B0A09`, text `#F1EEE8`, secondary text `#BDB6AA`, edges `#555`, `#666` (`blocks.css:43-49`). Four have tokens (`--ts-video-letterbox`, `--ts-on-scrim-2`, `--ts-chrome-line-hero`, `--ts-on-scrim`). The muted step (caption credit and counter) has none.
- **Options.** (a) Add `--ts-on-scrim-3` (#BDB6AA, 9.8 to 1 on #0B0A09, solid, no alpha: the rule). Recommended for hierarchy. (b) Use `--ts-on-scrim-2` for both (17 to 1; loses the caption/credit difference). 
- **B is better here:** the two-step text hierarchy on dark is a good rule W lacks.
- **Unity.** One more colour in the ThemeAsset, same value in both modes (always dark).
- **Approved values:** none changed. Small.

## B10. Honest list: where B's design beats W's global rule, and where W's rule must win

- **B better.** (1) Nested block surfaces are flat tonal (`--ts-surface-2`, no shadow). W's own Playful spec says "nested panels sit flat", but W's `.ts-panel--solid` has a hair rim and a shadow by default. Blocks should use Panel with elevation none, and that should be the Panel's default inside a card. (2) The two-step text on the always-dark viewer (B9). (3) `--fam` as a per-section parameter with a `--famtint` wash: W has no such concept; keep it (B8 makes it a closed scale). (4) The hero's radial shade (`--ts-hero-glow` is already that, so B and Unity agree).
- **W must win.** The 48 pt target (B has 36 to 44 in 10 places), the 13 pt floor (44 sizes), no 999 px pills (13), no half-pixel sizes (8 sizes), one text-step mechanism (W precomputes tokens; B multiplies each literal), and border widths 1 or 2 px (B's 1.5 px).
- **Hand-written duplicates to delete:** roundness overrides (`controls.css:27-28`), `calc(…*text-step)` on token sizes, the video poster's `.85`.

## B11. Status colours: B's green and amber badges against calls 17 F18 / F19

- **Problem.** `.srcs em.v` and `.srcs em.d` (`blocks.css:31`) paint Verified green `#1F4A2A` and Draft amber `#6B5313` on white (7.3 to 1 and 10.1 to 1: they pass). Call 17 F18 says Verified keeps the accent badge and F19 dropped the status tone (Draft is the soft badge). The Knowledge Check's `.ok` / `.no` (`card-base.css:48`) mark a right or wrong answer by colour alone; call 22 R3 says a wrong answer is always with a ✗.
- **What P3.3b should do.** Map to the approved result (accent badge, soft badge, ✓ / ✗ marks). That is a visible change of B's colour coding. B's green and amber are quicker to scan; I do not propose reversing F18 / F19.
- **Approved values:** this follows calls 17 and 22. Flagged because it changes how Sources and the quiz look on screen.

## B12. Smaller items worth a line each

- **The Family ornament** (`audiences.css:4-5`): a tile sticker drawn with azulejo blue and cream hand-written colours. Map to `--ts-accent` and `--ts-bg`; keep the audience option (B's ornament by audience is a good knob W lacks).
- **Persistent literal in the term popup** in the Editor folder (A6): the ratchet cannot see it.
- **Ratchet:** fix the duration regex (`\b\d+s\b` matches `1580s`) and the colour regex (`#fade`); exempt the swatches' sample colours as data. This is a build-tool change, not a style change.
- **Lab demo cards** (`base.css:159-213`, 23 colours): tokenise cheaply, or mark them Lab-only so the ratchet can reach 0 at P3.4.

---

# Open questions

1. **Edge contrast.** Is the 3 to 1 edge rule (`_4.1.7` §2: "icons and edges 4.5:1 / 3:1") meant for the edge of an answer, option or chip when its text already says it is a control? If yes, W's chip and B's options both fail with `--ts-hair` and B2 option (a) applies; if no, B2 option (b) and the rule's wording should say so. I did not measure real renders: my ratios are sRGB arithmetic on the token values.
2. **Hero in or out of P3.3a?** The hero's own rules (`core/base.css:58-63`, `blocks.css:34-40`) are not in P3.3a's list. I counted them as P3.3b. They hold 6 colours, 2 sizes under 13, 2 durations.
3. **Demo cards** (`base.css:159-213`): visitor UI or Lab pages? I put them in scope (23 colour literals).
4. **`.bprev .bt` and the block's own title and text** (`card-base.css:28-30`): block frame (P3.3a) or block content (P3.3b)? I counted them as P3.3b.
5. **Card radius** (B5): keep B's 12 / 14 look (Medium) or move to the spec's 20 (Large)? I recommend Medium as the default and Large as an option.
6. **Gutter** (B4): keep 20 px as a new card metric, or move to 16? I recommend keeping 20.
7. **Term popup:** move its CSS out of `editor/texts.css` into the card's CSS in P3.3b? It cannot be counted while it stays there.
8. **Contrast of white words on black at 55 % over a white photo** (`.hsplit em`, `.hloop`, `.vbadge`, `.cgrid em`): 4.74 to 1 by arithmetic, just above the 4.5 floor for words on a photo. The approved `--ts-tag` plate replaces them, so the question disappears if F3/F20 are followed. Not measured on a real pixel.
9. **Where W's chip meets Compact:** Compact sets `--ts-space-2` to 6 px (off the 4 / 8 grid). I did not check if the density knob was an approved value (it is proposed, not marked developer-approved in `theme.js`).
10. **I did not read** `tests/`, the Editor's Design system rows or `guide/*.css`. If a test pins a block's literal (for example the viewer's `#0B0A09`), P3.3b will need to update it; I could not check that.
