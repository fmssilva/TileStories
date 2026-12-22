# U-WC2-STUDY2 · world-container · the 4 mockups the comments reopened
Size: S
Stage: build (design study; from the developer's comments on U-WC2-STUDY, 22 Dec)
Base: faa319b
Paths: proj_guides/_4.2_TileStories_Lab/design_review/wc2b_world.html; proj_guides/_4.2_TileStories_Lab/design_review/wc2b/*; TestEvidence/rounds/U-WC2-STUDY2/*
Model: Opus, medium

Goal: one short decision page with only what the developer reopened, so the world skin (U-WC2-7) can be built: the edge chevrons, the arrow, the command bar width, the off-wall question with icons.
Replaces: nothing (adds to U-WC2-STUDY)
Out: no Unity; nothing saved in the Lab `src/` (clean copy; reuse U-WC2-STUDY's capture scripts in `design_review/wc2/`); everything else of U-WC2-STUDY stays decided.
Look: `domains/world-container/_world-container.md` §20 (his comments, word for word)

## Pack
- Decisions in force: `_world-container.md` §20 whole, §13, §14; the Lab now builds with HEAD (U-LAB-CATCHUP, faa319b; its `left.md` lists what still differs from Unity: say so on the page, it is fine for mockups).
- The 4 mockups (recommended first, 1–2 options each):
  1. **Place off screen:** piece pushed to the nearest screen side + a chevron with a phone icon + soft edge glow + slow pulse; with 2 pieces, each chevron on its own piece's edge.
  2. **Visitor position:** the same chevron model with a person icon («walk here»); phone and person chevrons together on the nearest side without overlapping; a short label now and then; Azu explains the first time (tour). Show step back / come closer / step left.
  3. **The arrow** (only when the visitor carries the piece): a softer «3D», translucent arrow vs today's dotted one.
  4. **Command bar in the world:** width = the piece's, clamped to [min that fits the buttons for a finger, 90 % of the screen], centred on the piece's base; base off screen → the bar moves up inside the piece. Show a tiny piece, a normal one, a huge one (fills the screen).
  5. **Off-wall question:** «See it on screen» / «Continue on the wall» each with its icon; nothing fades before it.
- Skills: `design-study`, `page-build`. Phone portrait, Premium light; the 4 looks only for 1 and 5.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | decision page, recommendation first in each block | file: proj_guides/_4.2_TileStories_Lab/design_review/wc2b_world.html | 1 page, 5 blocks | open |
| 2 | design | contact sheet of every mockup | img: TestEvidence/rounds/U-WC2-STUDY2/sheet.jpg | 1 sheet | open |
| 3 | code | n/a: study only, no code | n/a: study only, no code | — | done |
| 4 | editor | n/a: no new Editor rows beyond §17 | n/a: Editor rows already in §17 | — | done |
| 5 | data | n/a: data shape is in §18 and §20 | n/a: data shape already in §18 | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
