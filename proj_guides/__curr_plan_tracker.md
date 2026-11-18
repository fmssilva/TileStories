# Plan tracker: Lab round P3.3a · the card's chrome onto the components (COMPONENT_MAP §5 P3.3, the chrome half)

Brief: `__AI_worker.md` "And now". Lab: `_4.2_TileStories_Lab/lab_src`. No git writes. No FULL run; close on the self-test over every
walk (bad=0), `run_tests.js --core`, every edited non-core test alone. Power: on mains (Win32_Battery status 2) at the start.
Ratchet before: 622 colours / 186 sizes under 13 / 274 durations / 74 curves. HEAD captures: scratchpad `p33a/before_*.png`.

## Decisions (autonomous)
- **Card-only parts are registry components with no app options:** their variants are declared properties the card sets from its own
  data (`D.card.ctl.*`, `D.card.secCfg`, Unity's CardConfigData), so the data and its rows stay at 4.1 / 4.2 / 4.6 (one switch);
  1.2 › Components shows their section with a reference row to their 4.6 foldout (`home`). New family `components/card.js`
  ("Card parts"): navBar, locatePin, openRow, sectionOpener, blockFrame, pageFoot, nextUp. Shared parts reuse sheet, topBar,
  iconButton, button, chip, chipRow, list, state, message.
- **The sheet:** `ts-sheet` split into the surface (base) + `--sized` (the kit's fixed stops) + `--placed` (a sheet its host places by
  the stop rule: the card's `#scr`); the grabber `ts-sheet__grab` (`--placed`, `--over-media` over the hero); the peek row is the
  sheet's head part. The ids `#scr`, `#grab`, `#navbar` stay (the host's handles); the B classes go (no aliases).
- **Next card peek (4.1):** B's peek line, rebuilt: at Peek a suggestion chip naming the next point in the wall's order (`poiList`),
  a tap opens that point's card; its foldout `s1peek` with its row, Aa and demo. The hard-coded "Lisbon Cathedral" goes. Unity's
  `peek_next_card` is the strips' slice (Card layout › Swipe strips): said in the help; an index clarification proposed.
- **I6:** one foot band owned by the card (`ts-sheet__foot`, the sheet's foot part): from just above the highest floating part (✦,
  Azu, Locate pin, sticky action) down under the bar, solid; the scroll's foot room grows by it. `gbBand` moves out of the guide.
- **I7:** the demo tile is LAB: drawn only while the Editor shows it (Preview & Test's switch), never in the visitor's view.
- **I14:** back and pager chevrons = icon button S (36 disc) in the 48 target; page chips = chip (32 visual, 48 target).

## Steps
1. [x] Components: sheet split (+ head part, foot part, grabber placed / over-media), topBar props (lead, trail, surface, crumb),
   new `components/card.js` + `card.css` (navBar, locatePin, openRow, sectionOpener, blockFrame, pageFoot, nextUp), each with kit()
   and Playful frame; `COMP_FAMILIES`; build 0.
2. [x] Sheet, grabber, peek row, Next card peek on the components (`phone/sheet.js`, `phone/grabber.js`, `card/peek.js`,
   `card/controls.js`); old CSS out (`phone/sheet.css`, `phone/grabber.css`, `card/controls.css`, `card/hero.css`).
3. [x] Top band, page top bar, close and settings, back (I14) on topBar / iconButton (`card/chrome.js`, `card/chrome-pinned.js`,
   `card/sections.js`, `phone/shell.js`); old CSS out.
4. [x] Nav bar on navBar (inline styles to the stylesheet) (`card/sections.js`, `card/controls.js`); old CSS out.
5. [x] Sticky action (button), Locate pin (locatePin), Open Row (openRow) (`card/chrome.js`, `card/sections.js`, `card/locate.js`,
   `card/blocks.js`).
6. [x] Section opener, block frame, page foot, page chrome (page chips, pager, tabs, accordion head), Up next.
7. [~] Contents (sheet + chipRow + list): done. The card's states and cues: moved to P3.3b (session budget; COMPONENT_MAP §5's P3.3b row names the mapping).
8. [x] I6 foot band; I7 dev-only demo tile.
9. [x] Editor: 4.6 foldouts (Page chrome, Page foot, Section opener, Block frame new; each part: rows, declared properties, Aa,
   demo); 4.1 Next card peek; 4.2 opener and Next up; 1.2 reference rows; `tree.js` TODO lines removed.
10. [x] LOOK: four looks × Half, Full, story page, block page beside HEAD (scratchpad `p33a/cmp_*.png`); click counts (1 each
    from a fresh Detail Card tab).
11. [x] Tests: `tests/test10z.js` [chrome] [rows] [targets] [clear] [dev-only], MUTATE=1 each red; update the tests that read the
    old selectors (test8f, 8g, 9h, 9k, 9n, 9x, 10a, 10b, 10d, 10e, 10h, 10j, 10s, 10v, 10w as needed).
12. [x] Self-test every walk (`ok=2010 behaviour=2205 bad=0`), `--core` (its reds fixed and rerun alone), edited non-core files
    alone; ratchet `--lower` (622/186/274/74 -> 589/176/263/70); docs. test10a's two [focus] "nothing darker" checks: the region
    above the told block starts below the hero's photo (the tile now off, the tour's scroll leaves the photo's foot in view; the
    Lab's preview bar covered it in the "before" picture only); 28 / 0, MUTATE red. test10x 40 / 0, test10y 37 / 0.
