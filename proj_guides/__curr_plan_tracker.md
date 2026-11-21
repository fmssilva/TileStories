# Plan tracker: Lab round P3.5b7b (Show less on the words' row; which guidance level is in force)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P3.5b7b". Scratch: `scratchpad/p35b7b/` (full path:
`C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p35b7b\`).
Ports: 8642 (pid 15400) is NOT mine: leave it. My HEAD copy (git archive f604b6d, `p35b7b/head/`) on 8644, pid 3560 (mine): stop it at the end.
No git writes. HEAD f604b6d (b7's code e9ee3fd; the pre-b7 layout adbf8ad: b7's own captures in `scratchpad/p35b7/shots/before_*`).

## STEP 1 (plan) -- done
- Item 2's rule (one rule: the Guidance level and every value it writes are cells by Audience, `scopeDeclare` in
  guidance/catalog.js; 7.4 edits the bar audience's cells; 1.1's Guidance level row goes; `guidancePreset` migrates) touches
  about 8 src files and the setups of about 9 test files (9e, 9f, 9g, 9h, 9i, 9l, 9x, 10m, 11p write `D.guidance.breathing=5` and
  the like, which a declared field refuses). **Beyond a short round:** per the brief, its plan is in `scratchpad/p35b7b/PLAN.md`
  and item 2 is NOT built this round. Item 1 is built (the brief's "good green point").

## Item 1: Show less on the words' row
- [x] 1.1 present.js: `gdWordsHtml(c)` (the words + a spacer `.gdlessgap` of the link's width at their end, App tips only), used by
      `gdBubHtml` and the renderPhone.after refresh; the link right after the words in the DOM; `gdLessAt(b)` (called by gdPlace)
      lays the link over the spacer (at the words' left edge when it wrapped to its own row).
- [x] 1.2 present.css: `.gdlessgap` (inline-block, hidden, nowrap, its ::before the word in the link's face), `.gdless` absolute
      in the words' font, its ::before the 44 x 44 tap area (overflows, the row keeps its height).
- [x] 1.3 editor.js: Show less row's help ("at the end of an App tip's words").
- [x] 1.4 build.py: every check at 0.
- [x] 1.5 Look: before (8644, f604b6d) / after (8642) captures, light and dark; long tip that wraps; the panel; pixel diff
      against adbf8ad (b7's before_ph_tip.png) -- named.
- [x] 1.6 test11t: [less] beside Azu + same height as without the link; [less] tap rect >= 44 x 44 (hit test + real tap at its
      edge); [less] a long tip: the link wraps to its own row at the words' left edge; MUTATE: the link on its own row.
- [x] 1.7 Reruns alone: test9i (red before: item 2, expected), 9ja, 9p, 9t, 11t (+MUTATE), 11s; self-tests guide, app.
- [x] 1.8 Docs: EDITOR_INDEX v2.3.17 (the row's help only: no row moved), STATE_MAP (nothing changes: checked), PROTOTYPE_STRUCTURE
      (present.js / present.css lines), README (test11t's checks), merge plan "P3.5b7b done" (item 1; item 2 planned), tracker.
- [x] 1.9 Stop every server I started (8644); final report.

## Results so far
- Captures: `p35b7b/shots/` (before_* on 8644, after_* on 8642; cap.js; mosaic_phone_after.png, zoom_tip.png).
- Pixel diff (pdiff.py): Show less Off = adbf8ad exactly (0 px); with the link, 4729 px in (227,704)-(319,781): the link and the
  bubble's paper and shadow growing right by the link (68 px); left, top, height, tail, Azu, markers unchanged. Two rows: 470 px, the link only.
- test11t: 34 PASS, 0 FAIL, 220 s; MUTATE: 8 FAILED (the 2 new [less] row checks among them).
- Reruns: test9i 36/4 (the 4 reds are item 2: [aud], [talk] x2, the Fun scene), 9ja 50/0, 9p 61/0, 9t 50/0, 11s 25/0; self-tests guide bad=0, app bad=0.
- Server 8644 (pid 3560) stopped. Round closed: item 1 built, item 2 planned (PLAN.md).
