# Plan tracker: Lab round P3.4a · call 25's styles, the dock and the guide's panels

Brief: `__AI_worker.md` "And now". Lab: `_4.2_TileStories_Lab/lab_src`. No git writes. No FULL run; close on the self-test over every
walk (bad=0), `run_tests.js --core`, every edited non-core test alone. Power: on mains (Win32_Battery status 2) at the start.
Ratchet before: 408 colours / 117 sizes under 13 / 187 durations / 64 curves. Unity lint before: 347 items (36 ratchet, 30 strict).
Before Lab: `git archive 71d08a3` in scratchpad `p34a/before`, served on 8643. Captures: scratchpad `p34a/`.

## Decisions (autonomous)
- **G13** a chip prop `dot` stays (a section's dot); the page chips' use gets the row **Section dot** (Show / Hide, default Hide) at 4.6
  (`D.card.ctl.pageChipDot`); search / filter chips keep theirs. One row, on the use that differs (define, assign, place).
- **G14** the chip row's option renamed **Edge fade** (On / Off, default On); the fade and end padding only when the row overflows
  (`ts-chiprow--over`, set by one measure after draw); the fade reads `--ts-fade-card`.
- **G15** `--ts-fade-card`: a gradient role (its stops: clear, then the card's ground), Unity a tinted ramp sprite; the top band, the
  chip row's edge and the guide's fades over the card read it; `--ts-top-fade` stays for the app's ground.
- **G16** `--ts-tint-cue` 60 in the tints; the cue ring and the term glow read it.
- **G17** the motion table (`MOTION_TABLE` in `core/theme.js`): a `cue` row, Reduced = still at full strength for its reading time, then
  a fade; the cues (hints, the guide's focus ring, told bar) read it.
- **G18** message option **Cue surface** (Ink / Glass, default Ink); prop `surface:"ink"` on cue uses; Ink = `--ts-ink` ground, the
  sheet's ground as words; toasts stay Glass.
- **G19 / G21** confirmed and pinned in the new test.
- **G20** states option **Tiles** (Azulejo / Plain).
- **G22** the segmented grows with its words (min 40, wrap at a space); a group whose word still does not fit becomes a list of rows
  with a ✓ (one measure after draw: `ts-seg--list`).
- **G23** label caps follows the type option (renamed Small labels: Capitals / Sentence case); Settings' group labels use it.
- **G24** Premium's raised thumb takes `--ts-control-edge`.
- **Settings slots:** `settingsPanel()` pipes named slots (`settingsSlot.guide`, `settingsSlot.help`); the guide adds its groups by slot;
  each group the segmented or the switch.
- **Floor:** `.gstart` and `.gblock` small text on type tokens (13 at Text S); test11a's exclusions removed.

## Steps
1. [x] theme: tint-cue, fade-card, motion cue row; registry options G13 G14 G18 G20 G22 G23 G24
2. [x] uses: page chips, chip rows, top band, cues (hints), tip Ink, loaders
3. [x] Settings slots + the guide's groups on segmented / switch; labels
4. [x] floor: .gstart, .gblock
5. [ ] test9s: the mascot over the words (cause found, not fixed: P3.4b)
6. [x] the guide's files onto the tokens (ratchet categories, radii, shadows, type); LAB ONLY regions
7. [x] icons onto uiIcon()
8. [x] look: before / after captures, judged
9. [x] tests: new test11e (+ 11f if long); MUTATE; pinned tests updated
10. [x] ratchet --lower; self-test bad=0; core; edited non-core alone
11. [x] docs

## Results so far
- test11e ALL PASS (72 s); MUTATE=1: 11 red, every group red at least once.
- Ratchet after the guide's files: 376 / 74 / 82 / 45 (guide/, world/, agent/: 0 items).
- Not done this round (P3.4b): the dock's own geometry (widths, heights, offsets px); the dock's controls, chips, bubbles and toasts still the
  guide's own markup on tokens (not registry parts); SICON's 32 section emblems; the reach test's guide half.
- Ratchet lowered: 376 / 74 / 82 / 45; Unity lint 309 items (35 ratchet, 31 strict).
- Self-test: ok=2031 behaviour=2205 bad=0 (three walks, 12 min).
- Core (36 files, 35 min): 32 green; 10j, 10q, 10v, 9da red on pins this round changed -> updated, rerun alone.
- Reruns alone after the pin updates: test10j 21/21, test10q 13/13, test10v 8/8, test9da ALL PASS, test10b 17/17, test10r 19/19, test10p 21/21,
  test11a 17/17, test11b ALL PASS, test11e ALL PASS. test9s: 06 / 08 still intermittent (the cause is in the report; P3.4b).
