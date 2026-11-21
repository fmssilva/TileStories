# Plan tracker: Lab round P3.5b8 ("varies" on every Editor row whose declared field differs across its cells)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P3.5b8" (call 46 c, d). HEAD c373670. No git writes.
Scratch: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p35b8\`.
Ports: 8642 (pid 15400) is NOT mine: leave it. My HEAD copy (git archive c373670, `p35b8/head/`, built there, mascot models copied) on
8644, **pid 14588 (mine)**: stop it at the end.

## STEP 1 (plan) -- done
- The rule in one place (editor/kit.js): `row()` adds `rowVaries(ctrl, mark)` after the passed mark and before the ⚠: the row's word
  boxes (`data-kwvaries`, every box of the row) else its control's path (`ROW_PATH`, the ⚠'s); none when the mark passed is a
  `kVaries` (data-varies). `kVariesCells(p)` the cells when they differ (empty counts as "empty"); `kVaries(paths, ctrl)` the mark,
  its tooltip "Varies by <dims>:" + a line per cell, the value in the control's words (`kVariesName`: the segment's / select's label).
- Words (kWords): `kWordVariesCells(w, l)`: the Audience cells of the bar's language only (Language never marks a word); a row's box
  marks the row beside its label; a table cell's box (o.cell) draws the mark in the cell before the box, like its ⚠.
- Hand-passed: the ratio's table (6 paths, kept); Places › 3.1 › Theme's rows (`D.wall.theme.*`, a module's own segment, no path);
  the pace's hand-passed mark goes.
- Marks audit (one per meaning): "varies" `.rvaries` (the cells differ; help colour, outlined; it was `.sct`, the scope slot's chip);
  ⚠ `.rwarn` (the bar's cell is empty); lookMark (`.sct` where it saves / `.sct.own` + ↺: a look's token over Premium, App › 1.2's
  free colours only, a theme table, never a declared field: both stay, never on one row); `.sct.own` "Overridden · Reset" (a wall's
  pick over the app's, D23: in the control). Not row marks: tag chips, "Not on …", the AI draft.
- Rows seen (audit.js at level 9, HEAD defaults): App 8 rows vary (Accent, Roundness, Glass, 5 components' options), Guide 3 (At most a
  tour, the pace, the ratio), 1 word (a 7.4 tip's Says, in a table cell); every other tab 0. The only row of several declared fields:
  The ratio. Suggested questions (several word boxes in one row) is the one row of several words.
- Cost: no memo needed (a declared row's cells are 4-6); measured per tab, with and without (rowVaries stubbed), within 10 % (or 2 ms).

## Steps
- [x] 1 HEAD copy on 8644 (pid 14588), built; audit before (audit_before.json, draw times before).
- [x] 2 kit.js (row, rowVaries, kVariesCells, kVariesName, kVaries, kWordVariesCells, kWordsVariesOf, kWords), kit.css (.rvaries),
      guidance/editor.js (the pace's hand-passed mark gone), app-tab.js (3.1 Theme passes its own). build 0.
- [x] 3 Look: captures before (8644) / after (8642): App 1.2, a 7.4 tip's word, 7.3 At most a tour, 7.4 Talkativeness, a row with all
      cells the same; the phone 0 px. Mosaics.
- [x] 4 Tests: test11u (new): [varies] design, word, At most a tour; [cost]; MUTATE (always shown; Language counted).
- [x] 5 Reruns alone: test11t, test11n (the ⚠ on rows), test9i (data-varies), test11q (the word's ⚠), test11o (the accent's ⚠),
      test10k / test10x (lookMark, Overridden); self-tests of every tab (bad=0). HEAD on 8644 for any red.
- [x] 6 Docs: EDITOR_INDEX v2.3.19, PROTOTYPE_STRUCTURE, README, merge plan "P3.5b8 done", tracker (STATE_MAP names no marks:
      unchanged); 8644 (pid 14588, mine) stopped, 8642 (pid 15400) left running; report.

## Results so far
- Look: `p35b8/shots/` (before_* on 8644, after_* on 8642; cap.js, mosaic.py): mosaic_app_knobs, mosaic_app_chip, mosaic_app_chip_same
  (all cells Tint: no mark), mosaic_tip_expert / _fun (7.4 The quiz promise's Says), mosaic_at_most_tour, mosaic_talk,
  mosaic_topband_same (no mark); every tooltip in shots/after_tips.txt. The phone: 0 px (Premium · Light, Playful · Dark) against HEAD.
- Draw (level 9, ms, audit/cost.js): before (HEAD) app 10-17, global 1, places 173-272, card 888-1345, library 90-94, exp 0, guide 340,
  words 38-40; after app 10.5, global 0.7, places 207, card 1157 (917 in another run), library 97, exp 0.5, guide 352, words 41; the
  mark's own time inside: 0.48 / 0 / 0.76 / 2.26 / 0.3 / 0 / 1.38 / 0 ms.
- test11u: 13 PASS 0 FAIL (47 s); MUTATE: 5 FAILED (the four [varies] "no mark" / "clears" checks and the EN/PT word), as planned.
- Expected red at FULL: test9p.js:205 (reads "At most a tour" as the label's whole textContent; now "At most a tour varies":
  the fix is l.firstChild.textContent). Audit by a Sonnet subagent, checked on disk.
- The first reruns showed the mark's leading space ending the label's first text node ("Text "): test11q [box] x2 and test9i [pace]
  red; the space removed (the CSS margin spaces it), rebuilt, and on the new build (reruns2.txt): test11u 13/0, MUTATE 5 FAILED,
  test11q ALL PASS, test9i ALL PASS (153 s), test11n 32/0, test11o 17/0, test11r 29/0. Before it: test11t 45/0 (402 s); test10k 1 red
  ([onoff] Lenses) and test10x 1 red ([once] 3.3.1 tags:place), the same FAIL lines on HEAD c373670 (8644: h_test10k / h_test10x.txt).
- Self-tests (each tab, reruns.txt): app,global,places,library,exp bad=0; guide bad=0; words bad=0; card bad=0.
- Round closed.
