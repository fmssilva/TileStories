# Plan tracker: Lab round P6.3 (the Stories, Visit and Navigation blocks designed anew; the Editor edits in place)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P6.3". HEAD 3c379b0 briefs it. Model: calls 70 d, 73, 75
(`_4.2_Lab_Merge_Plan.md`), EDITOR_INDEX §0.1 "Edit in place, next to the thing", `design_review/blocks_3.html`, `vocabularies_2.html`.
Scratch: `...scratchpad\p63\` (before: `p63\before\`, HEAD on 8644 from `p63\head\`; after: `p63\after\`; runs: `p63\runs\`).
Order (brief): B, then C, then A, then D. Feature tests only; one timed run at a time, power / CPU / memory checked first.

## Homes
- B: `core/theme.js` (the steps' colours are Unity's status roles `--ts-status-0..4` plus a proposed deep red `--ts-status-5` and the
  symbol's `--ts-on-status`, per mode; `--ts-alpha-faint` for Lost's line); `world/places.js`
  (each condition step's `colour` names a role; `OUTLINE_LINES` gains a fifth style, Faint and broken, Lost's); `world/world.js` (the
  badge disc and the ring read them); `card/blocks.js` (Status's badge takes the colour; Status reads `pointPlace().status`, the block
  keeps only its year); `card/hero.js` (the Header's line: the place's category from 2.1 with its symbol, and its step); `editor/world-rows.js`
  (2.4 row's Colour).
- C: `editor/world-rows.js` (2.1 / 2.4: the accordion is the table); `editor/card-tab.js` + `card/sections.js` (a Section row in each 4.3
  block; 4.2 lists its blocks as links); `editor/app-tab.js` (1.1 audiences / visit lengths one accordion each; Style and Mode move to 1.2
  Theme and mode); `editor/marker-tab.js` (3.3.7: one accordion per block, placement + content + its page, the embedded block's words in
  place); `editor/words-tab.js` (8.1 one accordion per language; 8.2 terms as accordions); `audiences/lenses.js` (3.3.10: Topics row in
  each block / row / step); `tools/inplace_check.js` (the new build check, in `build.py`'s CHECKS).
- A: `card/blocks.js` KPREV (Timeline, Dialogue, Today Map, Related, Practical Info, Sources, Contents) on the components
  (`components/*`), CSS in `card/blocks.css` on tokens only; new options in KOPT; `core/content.js` KWORDS (PT words, place words);
  `blocks/registry.js` (parts, own); `tools/block_ratchet.json` (Dialogue reuse 3 -> 0).
- D: the Header's thumbnail on 4.3 (`libThumb`); the ✦ and the hero title (`world/guide-button.js` / `card/hero.js`).
- Tests: `tests/test12g.js` (a section per block; [badge] [status] [inplace]) + MUTATE; self-tests card and global; test12f; test12d.

## Steps
- [x] S0 before captures on 8644: the 7 blocks x 4 looks (PT, L), marks sheet, Status, Header, the Editor nodes.
- [x] S1 B: colour roles + step colour; badge disc + Status badge; Lost's own line; Status reads the place; Header reads 2.1.
- [x] S2 C: 2.1 / 2.4 accordions; 4.2 / 4.3 Section row; 1.1 / 1.2 Style and Mode; 3.3.7 one accordion per block (the Header's and the
      Story's page in place, Ends with + the embedded quiz's words); 1.1 audiences / visit lengths; 8.1 languages; 8.2 terms.
- [ ] S2b C, left in `p63\HANDOFF.md` (budget): 3.3.10 Lenses' Topics rows, 1.3 Settings' switches, 4.7 topics, 1.2 Fonts' tables, 1.3 Main AR's finding
      switches, the Guide script's step table (guide/tour.js:178).
- [x] S3 C: `tools/inplace_check.js` at 0, in the build.
- [x] S4 A: each block, its bold version written, then built; its options kept with their ▶.
- [x] S5 D: the Header's thumbnail drawn; the ✦ over the hero title not reproduced (frames in `p63rames\`, HANDOFF).
- [x] S6 look: after captures, mosaics, judged; fixes.
- [x] S7 tests: test12g + MUTATE; self-tests card, global; test12f; test12d.
- [x] S8 docs: EDITOR_INDEX v2.15.0, PROTOTYPE_STRUCTURE, README, merge plan "P6.3 done", this tracker.

## Results
- Build: every check at 0; the in-place check 0 lists drawn twice (1 slot table listed, guide/tour.js:178); blocks' [reuse] 4 -> 1
  (Dialogue 3 -> 0; Place In AR 1 left for P6.5); literal 0.
- test12g 20/20 (94 s); MUTATE=1 13 red, one or more in every section but [embed], whose mutation was fixed: MUTATE=embed 1 red.
- test12f 18/18 and test12d 11/11 after bringing them to call 75's rules (each step its colour, Lost's own line, Status reads the place,
  Related's new cards); the Detail Card self-test ok=914 behaviour=86 bad=0; the Marker Config self-test ok=1012 behaviour=7 bad=0.
- Captures: `p63efore\`, `p63fter\` (mosaics `p63fter\M_*.png`), the card opening `p63rames\`.
- Left: `p63\HANDOFF.md`.

