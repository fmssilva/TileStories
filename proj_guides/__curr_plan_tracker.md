# Plan tracker: Lab round P10.10 (The end: the photo, the visit card, share; calls 118 Q9, 177; study `_4.5` §4 (E) E6, E7)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.10". Scratch: `...scratchpad\p1010\` (print `p1010\cap\end.png`). One heavy run at a
time (the `HEAVY_RUNNING` lock, name `builder-p1010`; free memory > 3 GB, CPU < 40 %). No git writes. 8642 stays up. Do not touch `hero/`,
`__cond.md`, `IPCE/`, `___todo.md`. New voice lines registered only. No self-test, no FULL or core tier. No size or performance work. No paid media.

## Where it lives (decisions)
- `screen/capture-plan.js` (new, pure, Node-testable; Unity PROPOSED `VisitPathRule`, `VisitCardModel`, `CaptureOfferRule`, `CaptureFrameRule`):
  the path as walked (`visitPath`: the route state's `walked` log, a skipped stop left out, a detour flagged, a revisit kept), the card's rows
  (`visitCardModel`: strip, places seen, Fun's stamps or Expert's score, the time, the photo), the offer (`captureOfferDue`: at the route's
  end, once a visit), the frame (`captureFrameOf`: tiles or stickers per style, Fun's stickers and find count, the credit line always on),
  what is kept (`CAPTURE_KEEPS`: the photo only).
- `screen/capture.js` + `.css` (new): the photo moment (the postcard: the freeze frame of the camera view with the place in the spotlight, Azu
  on the ledge waving, a tile frame and the wall's name; the selfie composite: the front camera (the Lab's stand-in picture) with Azu beside
  and a crop of the panel behind, said honestly), the share step (Web Share with files; a download fallback), What next?'s keepsakes row
  (te.top) and the end's offer, the voice lines, App › 1.3 › Capture and share (new part `ap:capture`, in place).
- `screen/visit-card.js` (new): the visit card's canvas render (Unity: a UI Toolkit panel rendered to a texture).
- `screen/capture-scenes.js` (new, Lab only): end_postcard, end_selfie, end_card, end_editor.
- `world/route-plan.js`: the state's `walked` log (arrived, detour); the show spot's soft end rule (replaces the far-end rule).
- `world/moment-plan.js`: the film's opening shot frames the show's span. `world/show-watch.js`: the good spot starts from the show spot.
- `world/wall-life.js`: the church door opens dark with a soft warm glow deep inside.
- `world/world-tour.js` (3.1 › The leash): "A spot to watch the show" row (D.wall.showSpot).
- Editor index: 1.3 Screens › Capture and share (planned -> built, in place); 3.1 The wall › The leash › A spot to watch the show; 6.3's
  The tour's end row rewritten (the spot). Proposed index changes go in the report (the Architect edits the index).

## Steps (brief order: 5, 1, 2, 3, 4, 7, 6, then the tests)
- [x] 5 call 177: (b) film opening on the show's span (no floor); (c) the show spot D.wall.showSpot (3.1 › The leash rows, planner's soft rule
      `ctx.spot` replaces the 12 s far end, the good spot starts from it; test14b moved: 21 PASS, 8 MUTATEs red); (d) the door dark, a warm glow
- [x] 5 test12r's null scene: the quake read made atomic and diagnostic; green alone this round (the press hit the chip, the scene held)
- [x] 1 E6 the photo moment (built: capture.js, the offer at What next?'s top; looked at pr1: postcard, selfie, card, share): the postcard (first), then the selfie composite; offered at the route's end (after the finale) and from What next?
- [x] 2 E7 the visit card (visit-card.js; walked log in route-plan.js routeReduce: arrived, detour): the path as walked, places seen, stamps / score, the time, the photo
- [x] 3 share (Web Share with files, download fallback: probe pr1 saved tilestories-visit-card.png): Web Share with files, download fallback
- [x] 4 the Editor (ap:capture on 1.3; tree.js TODO line gone): App › 1.3 › Capture and share (frames per look, the credit line, where offered, the visit card and its rows)
- [x] 7 new lines (words.js: 7 voice lines, Fun + Expert, EN + PT; 26 UI words) registered (offer, poses, the selfie's honesty line, the card's line, share), EN and PT, Fun and Expert
- [ ] 6 fold-ins HANDED OFF (session budget): test12r tw_spot (red alone), tw_word; test12g [inplace], test13h [roles] [editor] (stale); the What next? tests 9v 9w 9z 10p 10u 11f 11i may move (the keepsakes row at What next?'s top; not run): test12r tw_spot / tw_word; test12g [inplace], test13h [roles] [editor]; then the handed-off list
- [x] tests: test14d ALL PASS 15 + 5 MUTATEs red; test14e green x3 (runs 2-4) + 4 MUTATEs red; green alone 14c 14a 13z 13y(moved) 12s 12j 8q 8u; 14b 21 PASS. test14d (Node, MUTATE), test14e (scenes + feature file, MUTATE, twice); green alone: 14c, 14b, 14a, 13z, 13y, 12s, 12j, 8q, 8u
- [x] print p1010/cap/end.png (open: Azu's wave pose does not show in the headless capture); merge plan 178; build at 0 (build8); no strays. print p1010/cap/end.png; docs (PROTOTYPE_STRUCTURE, STATE_MAP, tests/README); merge plan item 178; build at 0; no strays; report

## Notes
- Build at 0 at the start (p1010/build0.txt, 16:15); build3 at 0. test14d (new) 15 PASS, MUTATEs red: path 5, card 4, offer 3, frame 2, keep 2.
- Scenes: end_postcard, end_selfie, end_card (walked at Expert: Fun's stop-end choices show Add, not Skip), end_editor pass (test14e run 1).
- test14e run 1: 2 test-side reds fixed (the 3D stage's CDN script counted as an upload; the varies mark in a label). test14b 21 PASS, 8 MUTATEs red.
- Looks: pass 2 after fixes (Azu's canvas lent to a hidden host so the wave renders; close dots stacked; the card grows at text L; the door's glow).
- test12r: its quake read made atomic and diagnostic (what the press hit, why the scene ended); runs in batch1.
- Docs written: PROTOTYPE_STRUCTURE (4 rows, show-watch, moment-plan, route-plan, wall-life, Lab-only), STATE_MAP (4 rows), tests/README; test8u counts 134.
- Next: batch1 (test14e x2, 4 MUTATEs, 14c 14a 13z 13y 12s 12j 8q 8u 12r), print end.png, merge plan 178, report.

## FULL fold-ins handed off (P10.7g, P10.8, P10.9; each still to do)
- P10.9's: test12r [scenes] tw_spot (As is, the tram) and tw_word inside the file; test12g [inplace] (the tags became importance numbers: the test's Deep only); test13h [roles] [editor] (Exploring together's ask moved, P10.7g).
- test10m [every] [keep]x3 (a complete stand-in set as test10q / test9x); test10n [offer] [composed]; test11n (108 shipped empty cells:
  fill them, or count relative to the base); test10y [todo] (node 6.2: the TODO lines the test expects); test12b (POINTS.square.card.3.c.events.3
  and 4 have an empty media ref: name a record); test9b (its header says no network, the live answer is a real MP3); the tags and Shown
  (test11s, test11t, test12g, test8l, test11u); routes and the strip (test12x, test12z, test13b, test8p, test12r); the tour's words and minutes
  (test9t x6, test9u x2: the articles change [article]); test10x, test10h, test12m, test9s, test9i, test8n, test11q, test11v; test11l
  (re-baseline only if explained). Flaky (P10.8 makes their waits deterministic): test13y ask_quiz, test9da's drag and Compact.
  P10.8's: test12j [matrix], test12g [inplace], test13h [roles] [editor] (decide stale or real).

## To 100 % (call 178: this round built to 80 %; the rest, for the final 80 -> 100 % phase)
- Azu's wave in the postcard: the 3D model stands on the ledge, but the wave clip's raised hand does not show in the capture (force + wait,
  and a held time, both gave the idle pose); a dedicated held "postcard pose" frame, or the director's gesture played before the copy.
- The real front camera in the Lab (getUserMedia behind a tap) beside the stand-in picture; the selfie's face-free layout checked with it.
- The album's "New medal!" toast over the keepsakes sheet at a route's end (delay the toast or the sheet while one shows).
- What next?'s keepsakes row on card tours: the panel's tests 9v, 9w, 9z, 10p, 10u, 11f, 11i not run (they measure the panel; may move).
- The walked log saved with the route (rtSave keeps done / skipped / partial / order only), so a resumed visit's card keeps its early path.
- The visit card's empty middle when few rows show (balance the layout); the stamps' names for a screen reader.
- test12r tw_spot ("As is, the tram") red alone; tw_word; test12g [inplace], test13h [roles] [editor] (stale) -- not reached this round.
- (The old handed-off FULL list above moves to the final 80 -> 100 % phase, call 178.)
