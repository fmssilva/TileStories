# Plan tracker: Lab round P6.2v (the wall's vocabularies, one definition each)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P6.2v". HEAD 12770a6 (41482d7 briefs it; 12770a6 adds a review page only).
Model: `design_review/vocabularies_1.html` (R1 + R2, call 72). Scratch: `...scratchpad\p62v\` (before: `p62v\before\`, HEAD on 8644 from
`p62v\head\`; after: `p62v\after\`).

## Homes (no new data module: the lists stay where the wall's tables are)
- `world/places.js`: `D.wall.cats` becomes a table (array, like `D.wall.levels`): key, name (EN, PT), colour, symbol (a UI icon key).
  `D.wall.conditions`: the 5 steps in order: key, name (EN, PT), line (one of the four line styles = the four outline levels in order),
  badge (a UI icon key; Lost's is `gone`, a house of dots: the close mark read as the card's close button). The line styles' catalogue `OUTLINE_LINES` (full, dashed, short, dotted with their dash rhythm). Lookups
  `wallCat(p)`, `conditionStep(key)` here. `CONDITION` (core/catalogues.js), `D.wall.outlineLevels`, `WALL_ICONS`, `wallIcon`, the badge's
  3 groups and `WALL_ART`'s condition colours go, no alias. The words `status_intact..lost` leave the card's strings (they are the rows').
- `components/registry.js`: new glyphs `anchor`, `bridge`, `tilde`, `crack`, `ruins`; `uiIconPath(k)` (the same glyph as a canvas Path2D).
- `editor/world-rows.js`: 2.1 `cat:table` and 2.4 `cond:table` parts (table + the selected row's fields, add / delete blocked while used,
  Used by with links), demos on the wall; back-links on the users' foldouts (4.3 Status, Compare, Quick Facts, Related; 1.3 On tap,
  Explore, Main AR; 2.4 Marker looks). `editor/tree.js`: 2.1 built, 2.4 gains Condition.
- `tools/vocab_check.js` (the lists' check, in build.py's CHECKS): a block, screen or world module holding a list's key, word or colour.

## Steps
- [x] S0 before captures (HEAD on 8644): wall markers + badges, Status/Compare, On tap, Explore, chips, Marker Config 2.1/2.4.
- [x] S1 data + lookups + icons; canvas markers (symbol, outline, 5-step badge).
- [x] S2 card: Status and Compare look "As on the markers" (default), Scale and Ring read the table; Quick Facts and Related read the lists.
- [x] S3 lists: On tap, Explore, chips, search results draw the symbol.
- [x] S4 Editor 2.1 / 2.4 tables, Used by, back-links, demos, signature.
- [x] S5 the check (0 offenders), build 0.
- [x] S6 look: captures after, judge, fix.
- [x] S7 test12f ([one] [badge] [card] [copy] [facts]) + MUTATE; self-tests card and global; test11w.
- [x] S8 docs: EDITOR_INDEX 2.14.0, PROTOTYPE_STRUCTURE, README, merge plan "P6.2v done", this tracker.

## Results
- Build: every check 0, the new lists' check 0 copies in 47 modules.
- test12f 18/18 (MUTATE=1: 11 red, every section); self-tests global ok=982 bad=0, card ok=774 bad=0; test11w all pass (31 s);
  test12c 22/22 and test12d 11/11 after their update to the new default.
- Captures: `p62v/before/`, `p62v/after/` (marks sheet, wall, On tap, chips, Explore, Status, Compare, Quick Facts; Editor 2.1, 2.4).
