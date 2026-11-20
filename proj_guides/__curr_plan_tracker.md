# Plan tracker: Lab round P3.5b1 · the scope core (one resolver, one write, cells per option, no visible change)

Brief: `__AI_worker.md` "And now" (+ the coordinator's call-34 change: no "what shows" cells; Shown / hidden / Keep-Skip stay for b6).
Lab: `_4.2_TileStories_Lab/lab_src`. No git writes. Close on: self-test bad=0, `run_tests.js --core`, test11k, test11l, the 19 bar
tests and every other edited non-core test alone. Power before every timed run (2 = mains). Before copy: `git archive HEAD` in
scratchpad `p35b1/before` on 8643 (stop it at the end). Build before: every check 0.

## Decisions (autonomous)
- **Cells in place:** a declared field's value in D IS its cell table (`{"style:premium|mode:light": "heritage", ...}`), keyed by the
  field's dimensions in the fixed order style, mode, lang, audience, length. A declared field holding a plain value is an error (pv throws).
- **One read, one write for every path:** `pv(path)` = the cell for the phone's options (or "" when empty); an undeclared path reads
  `getPath`. `scopeSet(path, v, {fill, at})` = the cell (fill: copy into empty cells only; default For everyone); undeclared = `setPath`.
- **Options are data in their one owner:** style = the theme's look options, mode = the theme's modes, lang = the wall's languages,
  audience = `D.app.audiences`' keys, length = `D.app.times`' keys.
- **Kinds (call 33 g, call 34):** design = Style · Mode; words = Language · Audience. No "what shows" kind. Row declarations:
  the card's named looks (secCfg start/divSec/divider/motion, sections.*.start, cardCfg.topBand) = Style · Audience (call 33 g's
  D4 row); the mascot's character (azuStyle, azuModel) = Audience alone (1.1's column is one value per audience, whatever the style).
- **Declared this round:** D.app.theme / D.wall.theme's 9 knobs (design; the wall field absent = the app's, D23), the 5 component
  options with `varies` (design; Playful's component picks move into the Playful cells, compLookPick goes), the card's named looks,
  the character (D.app.audiences.<a>.character moves into the cells; azCharApply goes).
- **Stays this round (b3):** Playful's own KNOB picks and the audiences' named picks (roundness, density...) stay in R1's
  chain `style pick > audience pick > cell`: moving the Style picks into the cells would let Expert's Sharp beat Playful's Round.
- **Expansion:** `scopeExpandAll()` at boot's start and after a config load: every declared field's plain value into all its cells,
  then the per-profile values into their own cells.

## Steps
- [x] 1. `core/scope.js` (dims, kinds, declarations, scopeKey, pv, scopeSet, scopeCells, scopeExpandAll) + `tests/test11k.js` (Node, MUTATE)
- [x] 2. Readers through pv: profile.js (ctx split), theme.js (wallThemeAt), registry.js (compOpt), card controls/sections/blocks/chrome, selftest modelSig, mascot readers
- [x] 3. Writes through scopeSet: card-tab.js @path rows, app-tab.js:71 wall theme, selftest curOf, kit pseg/psel/pslider read pv
- [x] 4. Expansion + moves (components' Playful picks, character), tests that write declared fields directly -> scopeSet
- [x] 5. Renames: P.profile.style / length, r.style / length / lengthLocked, lengthNow / lengthDef, word keys style_* / length_*, D.app.audiences.<a>.style / length, D.guide.panel captions
- [x] 6. `tests/bar.js` + the 19 bar tests on it
- [x] 7. azCharApply gone; the character read through pv
- [x] 8. `tests/test11l.js` (baseline from HEAD on 8643, every combination; one cell changes one combination; MUTATE)
- [x] 9. Pixel diff vs HEAD (390x844, Premium/Playful x light/dark, the listed screens)
- [x] 10. Self-test bad=0, CORE, reruns
- [x] 11. Docs: PROTOTYPE_STRUCTURE, STATE_MAP, THEME_MAP, README, merge plan item 33, this tracker
