# Plan tracker: Lab round P3.3b1 · the global styles (call 24, G1-G12) and the blocks onto them

Brief: `__AI_worker.md` "And now". Lab: `_4.2_TileStories_Lab/lab_src`. No git writes. No FULL run; close on the self-test over every
walk (bad=0), `run_tests.js --core`, every edited non-core test alone. Power: on mains (Win32_Battery status 2) at the start.
Ratchet before: 589 colours / 176 sizes under 13 / 263 durations / 70 curves. Before captures (tree = `cea2c2d`): scratchpad
`p33b1/before_*.png` (`p33b1/shots.js`).

## Decisions (autonomous)
- **Roles as references in the table:** a token whose value names another (`"--ts-line"`) is written `var(--ts-line)` (USS supports
  `var()`): `--ts-control-edge` (Clear = `--ts-line`, Quiet = `--ts-hair`), `--ts-radius-card` (Medium = `--ts-radius-m`, Large =
  `--ts-radius-l`). Three new knobs on the theme's own mechanism (`edges`, `cards`, `shadows`), app default + wall override (D23) like
  roundness and density.
- **Shadows:** kind `shadows`, Lab-only geometry (`lab: true`), recipes floating / raised / overlay on `--ts-elevation-1/2/3`, a halo ring
  (accent, on-scrim) and a text halo (one shadow: Unity draws one); knob Off / Standard / Strong. Additions list them with their Unity
  path (tinted 9-slice sprites) as `recipe` rows.
- **Tints:** numbers `--ts-tint-faint 7 / -wash 14 / -ring 30`, used as `color-mix(in srgb, var(--fam|--ts-accent) calc(var(--ts-tint-*) * 1%), transparent)`; Unity `FamilyTint(family, step)`.
- **Type:** `--ts-size-stat` 34, `--ts-size-ornament` 64 (Playful x1.0625: 36, 68); the type component gains Stat, Ornament and Label caps;
  the text floor (13) is applied when the step is precomputed (Text S cannot go under 13).
- **Media frame:** new family module `components/media.js` + `media.css` (1.2 › Components; Unity `MediaFrame`): options Dim, Shape,
  Bleed; props shape / bleed / fill / caption; HTML only from `compHtml("media", …)`; the dim is one overlay child (`ts-media__dim`).
- **Gutter:** `--ts-card-gutter` in `D.theme.card` (a CardTokens metric, proposed), Compact 16 in the density knob; its Editor row is a
  read-only row in 1.2 under Density (the only knob that changes it); no 4.1 row (4.1 owns the card's picks, not the theme's metrics).
- **Demo cards Lab-only:** `/* LAB ONLY { */ … /* } LAB ONLY */` regions the ratchet skips; the swatches' colours a `/* DATA { */` region.

## Steps
1. [x] theme.js tokens, knobs, refs, floor, additions; profile.js picks; app-tab rows; motion reduced/cut lists; wall rows
2. [x] components: media (new) + build.py; panel's In a card; chips/segmented/choice edge; type roles; badge/choice use for G11
3. [x] blocks CSS onto tokens: blocks.css, card-base.css, elements.css, hero.css, controls.css (overrides gone), base.css elements/demos
4. [x] blocks JS: pictures through the Media frame (blocks.js, elements.js, pages.js), inline literals, Sources badges, KC marks
5. [x] the seven dense widgets (Status scale, viewer counter -> Progress dots, Hold label, chips)
6. [x] ratchet: regex fixes, Lab-only and data regions, `--lower`; lint ratchet lowered
7. [x] captures after, judged beside before; knob captures
8. [x] tests: new `tests/test11a.js` (7 checks + MUTATE); pinned values updated (test10g, test10w, test10v, ...)
9. [x] self-test (every walk) bad=0; `run_tests.js --core`; edited non-core files alone
10. [x] docs: THEME_MAP, COMPONENT_MAP, PROTOTYPE_STRUCTURE, DESIGN_REVIEW, STATE_MAP, README, merge plan tracker

## State
- Ratchet after: 488 / 135 / 217 / 66 (lowered); lint 428 -> 399 items (lowered).
- `tests/test11a` ALL PASS (52 s), MUTATE=1: 8 red (every mutated section). test10g, test10v, test10w updated and green.
- Self-test every walk ok=2022 behaviour=2205 bad=0 (8.2 min); card and app walks again on the final build bad=0. CORE 35 files: 2 red (test10j capfade, test10y round regex), both fixed in the tests and green alone; test11a, test9n green alone on the final build.
