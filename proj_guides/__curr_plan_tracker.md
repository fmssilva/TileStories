# Plan tracker: Lab round · Decision pass, step 0: the notes round's answers (calls 228, 229)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- Decision pass, step 0". Scratch: `...scratchpad\dp0\` (print
`dp0\cap\dp0.png`). One heavy run at a time (the `HEAVY_RUNNING` lock, holder `dp0-builder`). No git writes. 8642 stays up. A parallel
writer owns `_4.12_Decision_Sheets.md` and `scratchpad\sheets\` (not touched here). Only to "decided"; no Unity code, no size work, $0.

## Plan (short)
- **1 One look system for a place's state** (2.6 › Today's city; Marker Config › 2.4 › Condition):
  - `world/city-screen.js`: each pin and each list row carries the wall's condition badge (`conditionStep(p.status)`: the step's
    symbol on a disc in its colour role, as `drawWallPoint` draws it); the legend drawn from `D.wall.conditions` (badge, word, count),
    always on; the switch row `city:pins` and `D.app.main.minimap.pins` gone; `csFate`, the `cs-pin--fate-*` classes gone.
  - `world/places.js`: `placeFateKey` gone (its one reader was the map); words `city_fate_*` gone, `city_legend` added if needed.
  - test15g [fate] -> [state]; EDITOR_INDEX 2.6 (row removed, said so) -> 2.38.0.
- **2 Learn more is a block kind** (`learn_more`, family Visit; 4.3 from the registry, 3.3.7's + Add block):
  - `blocks/registry.js` entry (parts: c, css, js); `card/blocks.js` KOPT (Look: Rows · Chips) and `KPREV.learn_more`, which draws
    `fbLinksHtml(place)` (one drawing with the card's foot, `feedback/feedback-content.js`); fixed rule: a card with the block keeps
    its foot's links out (no link twice). Sections: Visit's kinds gain it (the demo card gets one). Words `kind_learn_more`.
  - 3.3.7's + Add block offers every kind (the first 12 only today, Learn more past them).
  - Tests: test12j/test12c's 27 -> 28; the reach entry; a new check in test15f [learnblock] (placed mid-card by a real click, the
    place's links, the foot's links gone).
- **3 The Lab's frames for several phones** (`phone/shared-play.css` / `.js`): the second phone at its full height; the big screen
  landscape and reading (the wall, the band of what the Guide shows). A print of each.
- **4 Reds that 1-3 touch;** merge plan item 230 "Decision pass step 0 done"; `_4.11` §8.13 lines; print `dp0.png`.
- **Tests (each alone):** test15f, test15g, test11a, test12j, test12c, test10x, test10y, test9x.

## Steps
- [x] 0 Baseline build at 0; looked at the current frames (both squeezed to 152 px by the stage column's flex)
- [x] 1 State scale on Today's city (code, words, test15g [state] green, index)
- [x] 2 Learn more block (registry, KOPT, KPREV, CSS, words, sections, Add block; test15f [learnblock] green; build 28 kinds)
- [x] 3 Frames for several phones (a row under the grid; the big screen's device the page's width, no tips, the band large)
- [x] 4 Print dp0.png; docs (_4.11 §8.13, index 2.38.0, structure map, BLOCKS_MAP, tests README, merge plan 230)
- [x] 5 Done: test10x (40/0), test12c (22/0), test15g (13/0, [caption] fixed: the page scroll) green on rerun alone. History:
      Tests each alone: test15f green, MUTATE learnblock red; test15g [state] green, MUTATE state red; test11a, test10y green;
      test10x red ([once]/[plan]: tree.js still placed city:pins: fixed, rerun in rr2.sh); test12c [literal] red (a stale mutation
      anchor, the Wall Locator's drawing gained wloc.marks: re-anchored, rerun); test12j cut at 298 s (a ~6 min file: [reach] x2 and
      [matrix] green, the rest not reached); test15g [caption] red twice: probe in rr2.sh
- [x] 6 Final report (no strays, lock free, build at 0)
