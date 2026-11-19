# Plan tracker: Lab round P3.4a2 · the guide's parts on the registry, Azu during the tour

Brief: `__AI_worker.md` "And now". Lab: `_4.2_TileStories_Lab/lab_src`. No git writes. No FULL run; close on the self-test over every
walk (bad=0), `run_tests.js --core`, test9s x3 and every edited non-core test alone. Power: on mains (Win32_Battery status 2).
Ratchet before: 376 colours / 74 sizes under 13 / 82 durations / 45 curves. Unity lint before: 309 items (35 ratchet, 31 strict).
Before Lab: `git archive 333c855` in scratchpad `p34a2/before` (built; same bundle size as HEAD), served on 8643. Captures: scratchpad `p34a2/`.

## Decisions (autonomous)
- **One prop for the host's hooks:** `hook` on the components the guide uses (button, iconButton, chip, chipRow, message, bubble, panel,
  list rows, progress): the host's class names for its place in its layout and its tests' handles, never its look (Unity: the element's
  name in the host's UXML). The behaviour hooks stay `data-*` through `attrs`.
- **Icon button kinds** `plain` (the glyph on its panel, no disc ground: the dock's transport) and `outline` (a hairline ring), and main
  over media (the light disc: the Teleprompter capsule's Play). Props, not options: no Editor row.
- **Message:** a toast takes actions too (objects: label, kind, attrs, hook), a `sub` line and a `role`; the guide's toasts honour the
  message's **Place** option (top / bottom).
- **Chip / button `after`:** the host's live child (a countdown bar) inside the part.
- **The dock's surface stays the guide's four Looks** (the panels' look sk-light / aurora / dark is a guide option the Panel does not
  model; merging `D.guide.darkPanels` with the Panel's Dark panels' light is a Global Styles note). Its controls, chips, Mini progress and
  eyebrow are registry parts; the seek bar (stops of their own length, a knob, a drag) and Ink's ring (Azu inside) stay the dock's own.
- **Play** on the Icon button L (52, call 15 D3 "the one Play in view"); every other dock control M (44 disc in a 48 target).
- **Azu A / B:** `D.guide.azuWait` "beside" (A, default) / "star" (B). A: the place is computed every frame but applied only at rest
  (no tour scroll tween, the scroll unchanged for one frame) or when the told line changes; B: when no free room is beside the told words,
  Azu parks above the ✦ in the foot band (or the dock's right end where the dock stands for the ✦). Row "Where Azu waits while the words
  scroll" on 7.1 › Manner. Under Reduced the move is a cut.
- **SICON** joins `UI_ICONS`; the section keys are `SECTION_ICONS`; book and play (other glyphs under the same name) enter as `bookOpen`
  and `playRound`; pin, star, chat, map, people, heart take the CardIcons drawing (the sections'). `uiIcon(k, mod, px)`.
- **The eyebrow at Text XL** wraps (the head row grows, min 44); never under a control.
- **g15lib's hit area** is the probes' (21.5 px each side), not the drawing's box: a 32 pt chip in its 48 pt target passes.

## Steps
- [x] 1. Components: hook, iconButton kinds, message actions/sub/role, chip/button after, uiIcon size; SICON into UI_ICONS
- [x] 2. Dock onto the registry (dock.js markup, dock.css cleanup and geometry on tokens, MORPH_MS / radius from tokens)
- [x] 3. Eyebrow at Text XL
- [x] 4. Beat bubble + chips; toasts; tour end; game layer; ✦ menu; Ask about the view (+ its chips)
- [x] 5. Azu A / B + the 7.1 row + demo
- [~] 6. Build 0 (yes); captures before / after in the four looks taken and judged on an earlier build: NOT retaken after the last edits (handoff)
- [x] 7. Tests: new test11f (guide-parts, cchips, dock-xl, sicon) and test11g (azu-place); MUTATE each; reach test's guide half
- [~] 8. Self-test bad=0 (yes); core (36 files; 3 reds fixed and green alone); test9s NOT green (07 [44 px] Paper Open's control row, [4.5:1] the g5 line in Ink Open): handoff
- [x] 9. Docs: COMPONENT_MAP, THEME_MAP, PROTOTYPE_STRUCTURE, STATE_MAP, LANG_MOTION_MAP, DESIGN_REVIEW, README, merge plan tracker

## The finish (second builder, from the first builder's tree)
Scratch: `p34a2b/` (its capture script `gshots3.js`: the G.gb fold reset, the 712 tall block in A and B, the section icons; mosaics `mos.py`).
- [x] F1. test9s 07 [44 px]: the controls row starts where the seek's hit area ends (Paper and Ink, composed of space tokens); Read all at the Button's M (the S 40 failed the 44 px rule in the Player and the Teleprompter)
- [x] F2. test9s 07 [4.5:1]: the cause is the words' roll (`tpup`, 24 px up from .35 opacity, unchanged since before 333c855) sampled mid-roll; the audit is taken again after a roll (g15lib `rolling`); at rest the line is 8.5:1
- [x] F3. test11g's intermittent A failure: a told-line move begun just before the tap on Next glided on into the scroll; the move now stops where it is on `tourScroll.start`
- [x] F4. Captures' fixes: Ask's button wraps (a full-width Button grows down); Ask's chips no longer shrink (the chip's min width let them overlap); the ✦ Guide label is a scene difference (it folds after being seen: G.gb reset); the beat card keeps a floating card's padding, gap and overlay elevation
- [x] F5. test11f: [cchips] chips whole and side by side, [ask-words], [beat-card], with their mutations
- [x] F6. Captures retaken in the four looks, before / after, judged (and the scenes the later fixes touch retaken: `p34a2b/ca2`)
- [x] F7. The tests that pin the guide's markup (9o, 9w, 9x, 9z, 9db, 8p, 8s, 9h, 9m, 9v, 9sb, 9sc, 9sd) and the known reds (9i, 9l, 9p, 9q, 8h), alone
- [ ] F8. Closing: self-test bad=0; core; test9s x3, test11g x3; test11f, 10j, 10h, 10t alone
- [x] F8b. Fixes the WHAT 3 runs found: the S Button in a 48 pt target (toasts, game row, tour end; the tour end's scrolling rows give the targets room); the controls row inside Paper's and Ink's padding (it overflowed); the eyebrow's non-breaking stop and Ink's head at Text M; B behind the ✦ over the told words' fade; the mascot waits under the open panel when no free height is beside the words (test9sd 24-26 at 712)
- [x] F9. Docs: COMPONENT_MAP §4 §5, THEME_MAP §1.5, PROTOTYPE_STRUCTURE, LANG_MOTION_MAP, README (g15lib's rest, test11f's checks)
