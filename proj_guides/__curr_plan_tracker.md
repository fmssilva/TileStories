# Plan tracker: Lab round P6.2 (the About blocks, designed anew)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P6.2". HEAD d43fc70 (4f59b27 added a review page only).
Scratch: `...scratchpad\p62\` (before: `p62\before\`, HEAD served on 8644 from `p62\head\`; after: `p62\after\`).

## Look first (done before any edit)
- [x] L0 before captures, PT at text L, the four looks: each About block (`before\M_<kind>.png`), the card's top (`before\M_cardtop.png`),
      the demo card's top, the hero in motion, the Fun Fact turning (`before\look\`).
- Findings: the Header is the hero; its motion is gated by the old `motionOf("ambient loop")`, no depth on scroll, the title at display
  size, and the demo card draws an empty item for it. The Fun Fact turns by a CSS 3D rotateY (perspective 900 px, a literal), with no cue.
  The Story shows two "continue" rows (a hand-drawn pill and the Open Row); "beira-rio" breaks. Quick Facts' second value wraps in PT at L
  ("1 de novembro de / 1755") in a two-column grid. Actions: hand-drawn buttons, `sicon` px sizes; Share on its own line in EN.
  Ride-alongs: PT place names already right at HEAD in Compare, Related, Neighbours and the Compare page (probe); Compare in Playful dark
  is full strength in a still capture (the review's faded capture: to check with motion on).

## Build (each from the shared parts; options keep the other good directions)
- [x] B1 Header (`card/blocks.js` hero hook, `card/hero.js`, `card/hero.css`): the title on the hero size, the eyebrow tracked with the
      era's digits on the numerals face, the line, the guide row; its ambient drift from `effectResolve` (self_pan / self_zoom: still
      under Calm and Reduced, `.fx-still`); depth: the words lift away and fade with the scroll from the shared Parallax look
      (`effectResolve`, still under Reduced). New options on 4.3 › Header: Title (Large / Regular), Scroll depth (Words lift away / Off).
      The demo card's empty Header item gone.
- [x] B2 Inline / Fun Fact (`card/elements.js` callout flip, `card/card-base.css`): the cue (a turn icon + `fun_fact_hint`) on the front,
      the back on its own plate, the turn as scale X 1 → 0 → 1 with the faces swapped at the middle (Unity: style.scale), or a cross-fade
      (the callout's new option Turn: Turn over / Cross-fade); Reduced: a fade (or a cut); no perspective, no rotateY. A `turn` icon in
      the one line set (1.2 UI icons).
- [x] B3 Story (`KPREV.story`): one row, the Button component "Continue reading · N min left" (the pill only; the Open Row hidden while
      it shows), the title's hyphenated words never break (a no-break span: Unity `<nobr>`), the lede's fade on tokens.
- [x] B4 Quick Facts: Look gains Rows (the default): one fact a row, its label left and its serif value right, on hairlines; a value
      moves under its label rather than break; Grid, Chips, Big numbers stay.
- [x] B5 Actions: the Button component: one main (full width) and the quiet ones (tonal) two by two (Share never alone); Circles on the
      Icon button with its label; Sticky the main Button L. 0 literals, 0 re-implemented parts; out of the ratchet.
- [x] B6 Ride-alongs: PT place names (pinned by [names]); Compare in Playful dark with motion on: full strength once its entrance
      has played (the review's capture caught the entrance mid-fade: not real, pinned by [names]). Found by [names]: the demo card's hero
      showed "The Ribeira Palace" once the eyebrow had its Type role (demo-card.js replaced the whole small): fixed.
- [x] B7 Registry parts (`blocks/registry.js`): each About kind's css / js / reach values for its new parts; ratchets down
      (`--lower`): literal actions, inline, story 0; reuse actions, story 0.

## Look after, then tests
- [x] L1 after captures (same set, 8642), the Header in motion (3 frames), the Fun Fact turning (3 frames), the card's top from the
      Header to the Story; the Editor's 4.3 rows on the dark skin.
- [x] T1 `tests/test12e.js` (+ MUTATE): [header] [inline] [story] [facts] [actions] [names].
- [x] T2 the Detail Card self-test (`tests/runtest8.ps1 -tabs card`): first run bad=3 (the Story's Open Row look had no effect while
      Continue reading stands in its place): the signature draws the Story with Continue reading Off; rerun bad=0.
- [x] T3 test12d (named by the brief).

## Docs
- [x] D1 EDITOR_INDEX v2.13.0 (top note); PROTOTYPE_STRUCTURE (the About blocks); README (test12e); the merge plan's "P6.2 done";
      this tracker.
