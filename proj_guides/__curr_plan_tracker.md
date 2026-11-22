# Plan tracker: Lab round P5.0 (FULL's reds, then Compare and the gallery)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P5.0". HEAD 5bab871. Scratch: `...scratchpad\p50\`.
The HEAD copy for "before" runs and captures: `p50\head\` served on 8644 (pid noted in p50\HANDOFF or the report; stopped at the end).

## Step 1 table (W file -> home, merge, index node, Unity)
| W file | Home | Merges with B's | Index node | Unity |
|---|---|---|---|---|
| `js/30_tap.js` actionView `then_now` (the tiles wiped over today's photo, clamp 0.02-0.98, labels, title, close) + `css/tap.css` `.wipe/.handle/.yr` | `src/media/compare.js` + `compare.css` (new): one Compare, two sources (Two pictures / The tiles on the wall), hosts inline (the card's Before and After block, the story row) and full screen (screen `compare`, On tap's `then_now` action) | B's Before / After element (`card/elements.js` before_after case, `card/interactions.js` [data-ba], `card/card-base.css` .ba with its clip-path): gone | 5.2 › Interactive › Before / After look (start, labels, full-screen button); 3.3.4 Media (the place's source, pictures, labels); 1.3 On tap (the button) | `BeforeAfterBlockView` (+ PROPOSED `CompareWipeRule`, field `source`), `TakeoverView` |
| (W has no gallery) `30_tap.js` D.tap_actions' auto rule (NEEDS) | `src/media/gallery.js` + `gallery.css` (new): the strip (Peek, the default), One at a time (a real swipe, the look's turn through effectResolve), the Gallery page and the viewer (full screen, swipe) | B's carousel (`card/elements.js` carousel + carouselStill), `card/gallery.js` (gone), the viewer and `initTransitions`/`turn` (`card/pages.js`, `card/motion.js`) | 5.2 › Media › Carousel look; the viewer's options move 4.6 -> 5.2; 1.3 On tap (the button) | `GalleryBlockView`, `CarouselElement` (variant `one` PROPOSED), `PictureViewer`, `ZoomPanSurface` |
| `30_tap.js` D.tap_actions (then_now "auto") | `world/on-tap.js`: the media buttons (Then & now, Gallery), shown when the place's card has the block | P4.1's On tap buttons | 1.3 Screens › On tap | `OnTapLayout` buttons |

## Steps
- [x] 1. STEP A: the 44 reds rerun alone on the HEAD copy (8644), sorted stale / real / flaky (p50\REDS.md).
- [x] 2. STEP A: stale tests brought to the P4 design; real faults fixed at their owner; each rerun alone (the reds left are in p50\REDS.md and p50\HANDOFF.md).
- [x] 3. test11w, test11x, test11y into tests_baseline.json.
- [x] 4. Call 57: Start's button on the first run only, later a loading screen that hands over (Show Start stays).
- [x] 5. Call 57: Settings › Sound and motion: Sounds and Vibration (P.vis), each reaching feedback().
- [x] 6. Call 57: the First pages' foldout on App › 1.3 › Onboarding; Guide › 7.4 a link.
- [x] 7. Call 57: Start's loading line in Premium 4.5:1 (measured: --ts-on-scrim white over the 0.94 scrim in the four looks; the review's faint capture not reproduced, nothing changed).
- [x] 8. Compare (media/compare.js): inline + full screen, two sources, the wipe 0.02-0.98, no clip-path; B's .ba gone.
- [x] 9. Gallery (media/gallery.js): Peek strip default, One at a time by a real swipe, inline + the viewer.
- [x] 10. On tap's media buttons -> their full-screen hosts.
- [x] 11. Editor rows on their nodes (5.2, 3.3.4, 1.3), each with its ▶, the self-test's signature; TODO lines.
- [x] 12. Look: captures (Premium / Playful x light / dark; the Editor dark) in p50\shots.
- [x] 13. Tests: tests/test11z.js ([compare] [gallery] [ontap] [start] [sound]) + MUTATE; reruns; self-tests bad=0.
- [x] 14. Docs: EDITOR_INDEX v2.8.0, PROTOTYPE_STRUCTURE, README, merge plan "P5.0 done", this tracker.
