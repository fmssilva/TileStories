# Plan tracker: Lab round P3.3b2 · the card's states, cues and panels onto the global styles

Brief: `__AI_worker.md` "And now". Lab: `_4.2_TileStories_Lab/lab_src`. No git writes. No FULL run; close on the self-test over every
walk (bad=0), `run_tests.js --core`, every edited non-core test alone. Power: on mains (Win32_Battery status 2) at the start.
Ratchet before: 488 colours / 135 sizes under 13 / 217 durations / 66 curves. Unity lint before: 399 items (38 ratchet, 27 strict).
Before captures (the P3.3b1 tree `d792f00`, served on 8643): scratchpad `p33b2/b_*.png` (`p33b2/shots.js`).

## Decisions (autonomous)
- **States** (`card/states.*`): loading skeleton / tiles / spinner drawn by the `states` component (new prop `look`, a use's pick over
  the app option; new prop `shape: "card"` for the card's own skeleton); the offline banner and every toast-like pill (done toast, scan
  pill, Still loading) by `message`; empty and offline-mascot by `states` empty (new prop `art`: the mascot in place of the icon disc);
  the done button by `button` state done (Save answer, then the done state); the mascot's words by `bubble` (tail left); the AR scan and
  lost looks kept, redrawn on `--ts-on-scrim` + the text halo; the lost words on `panel` solid. Icons from `uiIcon()` (new `frame`).
- **Cues** (`card/hints.*`): the tip drawn by `message` (toast) inside its `.hinttip` place; the bar ring = the accent at the ring tint
  growing out; the term glow = the wash tint; the sweep and the strip's slide read `--ts-duration-pulse` and `--ts-ease-in-out` from the
  theme (`motionToken()`); Reduced: the ring and the tip become fades; the sweep and the slide do not play (cue `reduce: skip`).
- **Terms:** CSS moves to a new `card/terms.css` (the term's home is `card/terms.js`); the popup is the **Panel** solid with `anchor`
  (F15, built for it) -- not a sheet (no stops, it points at a word) and not a dialog (not modal, no scrim); Under the paragraph = the
  same panel `nested` (Inside a card: Flat). Read more = button text S.
- **Settings:** the `sheet` component at Full (as Contents), head + close icon button; the profile groups = `segmented`; Feedback a
  `switch`; group labels the type role eyebrow. The guide's groups inside Settings (voice, speed, captions, music, tips, games: P3.4's
  markup) keep `.vset .vo` rules, tokenised. No rule is shared with Contents any more (`.vset,.csheet` went in P3.3a).
- **See it as:** `chipRow` (scroll) + `chip` filters; the label the eyebrow role (13 floor); the badge the `badge` accent. Who's exploring:
  on the tokens (choice edge, chosen ring, radius l, type roles), Skip = button text, icons from `uiIcon()` (new `people`, `compass`,
  `expert`); Family ornament on `--ts-accent` / `--ts-bg`, percent geometry.
- **Explore:** rows = `list` (picture lead, new per-row `attrs` already there), the close = `iconButton`, the wall's button = `button`
  glass with `uiIcon("list")` (new); 56 / 72 / 52 onto tokens.
- **Assets (1.2):** two new parts in App › 1.2 Design system: **Fonts** (`ap:fonts`: each face of `THEME_FONTS` with its role, Aa in the four
  looks, its Unity key; the display face per look a closed choice of the theme; the marker labels a reference row to 2.4) and **UI icons**
  (`ap:icons`: the `UI_ICONS` grid by `uiIcon()` with names; the icon line read only, with where it changes; no Playful doodles yet: they
  live in W, `35_kids_kit.js`). The TODO line goes.
- **Carry-overs:** `.ptool`, `.chip`, `.bcard`, the test tile in card-base.css / hero.css are Lab-only -> `LAB ONLY` regions; `.devbtns`
  (preview bar) -> `LAB ONLY`.

- **Look fixes after the first captures:** the skeleton's shapes on the ink at the wash tint (`--ts-surface-2` vanished on the cream
  sheet); the component's tiles drawn as azulejos (B's motif merged into W's tiles); the cue ring from twice the ring tint; the glow on the
  ring tint; the chosen option's line and tile on the accent's words; the popup's `position` won over the panel's (`.gpop.ts-panel`).
- **Ratchet after:** 408 / 117 / 187 / 64; Unity lint 347 items (36 on the ratchet, 30 strict).

## Steps
1. [x] registry: button `attrs`, states `look`/`shape`/`art`, segmented item `attrs` + `cls`, switch `attrs`; new UI icons
2. [x] states.* onto the registry + tokens
3. [x] hints.* cues on tokens; motion helper
4. [x] terms: terms.css, panel popup, build.py
5. [x] Settings: sheet, segmented, switch; `.vset` rules tokenised
6. [x] audiences/* and lenses: chip row, badge, ornament, Who's exploring
7. [x] Explore: list, icon button, glass button; LAB ONLY regions
8. [x] 1.2 Fonts and UI icons; TODO line out
9. [x] look: captures after, judged; fix
10. [x] tests: test11b ([states] [cues] [terms] [panels] [assets]) and test11c ([reach-card]); MUTATE each; pinned tests updated
11. [x] ratchet --lower; self-test bad=0; core; edited non-core alone
12. [x] docs: THEME_MAP, COMPONENT_MAP §4 §5, PROTOTYPE_STRUCTURE, DESIGN_REVIEW I10, STATE_MAP, README, this tracker

## Results so far
- test11b ALL PASS (227 s); test11c ALL PASS (153 s, core); test11d ALL PASS (172 s); MUTATE: 11b 4 red ([states] re-run with the
  banner's words), 11c 1 red, 11d 1 red.
- Edited non-core: test11a 17/17 (the `.lensbar` exclusion gone); test8m 19/19 (aria-checked, alpha blended); test8h 42/43, the known red
  (s5states words 12 vs 11, the same in the P3.3b1 Lab); test8l 31/31; test8g 23/24 -> the sweep's window widened to the pulse (rerun).
- Self-test: card ok=705 bad=0, guide ok=95 bad=0, places..exp ok=1222 bad=4 (1.2's display-face rows: NO EFFECT) -> the faces joined the
  signature (`modelSig.sig`), the walk again: ok=1226 bad=0.
- Core (36 files, 36 min): 35 green, test10w red ([reach]: the skeleton's colour-mix is not a theme value) -> the skeleton on
  `--ts-hair`, the tiles' and the option tile's ground on `--ts-result-fill`; test10w alone ALL PASS; test8g's sweep window widened
  to the pulse: 24/24.
- Final build: test11c, test11d, test11b rerun.
