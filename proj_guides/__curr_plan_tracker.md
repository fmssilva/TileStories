# Plan tracker: Lab round P6.4 (the Play and Community blocks designed anew; the Editor's in-place leftovers; a lighter self-test)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P6.4". HEAD 7b795e0 briefs it. Model: calls 70 d, 73, 75, 77
(`_4.2_Lab_Merge_Plan.md`), EDITOR_INDEX §0.1, `p63\HANDOFF.md`, `design_review/blocks_4.html`, `p60\P6_PLAN.md` (M2, M6, M13).
Scratch: `...scratchpad\p64\` (HEAD built in `scratchpad\h4\` for 8644; before: `p64\before\`; after: `p64\after\`; runs: `p64\runs\`).
Order (brief): C.2, then B, then A, then C.1. Feature tests only; one Edge at a time, every self-test through `tests/runtest8.ps1`,
free memory > 3 GB and CPU < 40 % checked before each timed run (`p64\runs.sh`).

## Homes
- C.2: `editor/selftest.js` (a throwing control is an ERROR result, the walk goes on; the before-signature drawn once per context,
  stBefore; each tab's cost in the JSON), `editor/selftest-texts.js` (the same per pass), `tests/runtest8.ps1` (prints TAB / TEXTS lines).
- B.1: `audiences/lenses.js` (kTopicsRow; 3.3.10 = refs to 4.7 + tagged count with links; 4.7 topics one foldout each),
  `editor/marker-tab.js` (Topics in each block / story row foldout), `guide/tour.js` (in each step).
- B.2: `editor/app-tab.js` (APP_SET_ROWS with homes, appSetRow, edPart set:*; Settings shows = refs), `editor/tree.js` (7.1 parts, 1.3
  Onboarding), `editor/app-main.js` (On the wall), `editor/card-tab.js` (sound in 1.4), `editor/words-tab.js` (language in 8.1).
- B.3: `guide/tour.js` (gstepFo: one foldout per step; pipes gscript.note/top/list/end, gstep.line/first/words/last), the joiners in
  `guide/autotour.js`, `guide/focus.js`, `guide/person.js`, `guide/tell-more.js`, `mascot/azu2d.js`, `guidance/editor.js`,
  `guide/dock.js`, `guide/game-ask.js` (tq.why); `tools/inplace_check.js` (slot tables: a ratchet at 0).
- B.4: `editor/app-tab.js` appFonts (each face row holds its Aa and key; no tables).
- B.5: `editor/global-tab.js` FIND_ROWS (2.6's Search box, Filters button, Wall mini-map each with its switches), `editor/app-main.js`
  (1.3 Main AR: a reference row), `editor/texts.js` (COMP g:10m).
- A: `card/blocks.js` KPREV (Knowledge Check, Poll, Collect, Feedback) on the components; `components/*` (a Stamp part for the album, its
  sticker and Collect); `core/content.js` KWORDS; `blocks/registry.js`; `screen/album.js`.
- C.1: `media/stage.js` / `world/world.js` (the wall's 3D object under the card's sheet).
- Tests: `tests/test12h.js` (+ MUTATE), test12g; the full self-test once.

## Steps
- [x] S0 build at 0 at HEAD; HEAD built for 8644 (`scratchpad\h4`).
- [x] S1 C.2 measured: `-tabs places` hung (an uncaught error in one control stopped the slices: TIMEOUT); fixed (ERROR result, walk goes
      on) -> 17 s, 658 MB; 11 bad found (Open Row, Look, pt9's Block layout, 3 media rows' demos).
- [x] S1b C.2: the 11 places bads fixed (Story's Open Row in the signature; a one-style Look not offered; pt9's twin renamed pt11; the Then
      & now rows' demos; open_block_button drawn by no kind on the card); the group walk measured per tab and per texts pass (11.6 min, 1740 MB:
      the texts walk ~10 min, words 281 s, guide 194 s); the signature compares its views first (sigChanged); the runner's fourth walk
      (words, with the texts); gc() between slices under the runner (the renderer grew while the JS heap stayed ~100 MB).
- [x] S1c C.2: `-tabs words` re-measured (first try stopped by hand at 2.3 GB free, near the guard): with gc() 2051 -> 1383 MB, bad=0, 11.2
      min; then the Editor out of the layout while worked and a field whose miss is never a fault judged on the views alone.
- [x] S2 B.3 the Guide script one foldout per step, its hooks joined by name; the in-place check fails a slot table (0).
- [x] S3 B.1 Topics rows (block, story row, step), 3.3.10 refs + tagged links, 4.7 topics as foldouts.
- [x] S4 B.2 Settings' switches in their elements; Settings shows (read only).
- [x] S5 B.4 Fonts folded into the face rows.
- [x] S6 B.5 the finding parts' switches in 2.6.
- [x] S7 before captures on 8644 (the four blocks x 4 looks, PT, L; the Editor nodes 1.2 Fonts, 1.3 Settings / Main AR, 2.6, 3.3.7, 3.3.8,
      3.3.10, 4.3, 4.7, 7.1).
- [x] S8a A built (Question role, Stamp component, thumb icons, Poll results, Collect stamp, Feedback icons; options Progress, Results, Look).
- [x] S8 A: look (before / after / picked captures, mosaics `p64\mos\M_*.png`), fixes (the Poll's votes data, Collect's count after Add).
- [x] S9a C.1 built: the wall's model canvas and its label inserted before #scr (media/model.js).
- [x] S9 C.1 frames (`p64rames_before\`, `p64rames_after\`, `p64\mos\F.png`): no 3D over the hero after.
- [x] S10 look: Editor nodes after (`p64fter\ed_*.png`, `p64\mos\E1.png`, `E2.png`), judged; two sub lines fixed.
- [x] S11a tests: test12h 15/15, MUTATE=1 10 red (every section); test12g 21/21.
- [x] S11b the full self-test: bad=0, 8.2 min; walks card 1.4 min / 482 MB, guide 1.7 / 391, places+global+app+library+exp 2.0 / 791,
      words with the texts 3.1 / 840 (each under 1.5 GB).
- [x] S12 docs: EDITOR_INDEX v2.16.0, PROTOTYPE_STRUCTURE, README, merge plan "P6.4 done", this tracker.
