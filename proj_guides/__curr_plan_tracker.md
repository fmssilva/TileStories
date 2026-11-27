# Plan tracker: Lab round P10.6 (put the tiles back, Fun's quest "Azu's lost tiles", family roles; calls 118 c, 137; study `_4.5` G4, G8, G9, §5.5)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- P10.6". Scratch: `...scratchpad\p106\` (print `p106\cap\quest.png`). One heavy run at
a time (the `HEAVY_RUNNING` lock, free memory > 3 GB, CPU < 40 %; `p106/heavy.sh`). No git writes. 8642 stays up. New voice lines registered only.
No self-test, no core / FULL tier.

## Where it lives
- `world/game-plan.js` (new, pure, Node-tested; Unity PROPOSED `SnapRule`, `PuzzlePlan`, `QuestPlan`, `FamilyRoles`): `PUZZLE_FORMS` (Fun 3 big
  magnetic pieces, Expert 5 with a tighter snap), `puzzlePieces` (a section's find zones first, then evenly spread tiles), `snapRule`,
  `questDraft` ("Lost things": one find a section first, then the rest, in wall order), `questAccepts` / `questNext` (the clue order),
  `familyPsst` / `familyPass` / `familyStars` (the roles' line choice, "Pass the phone!", the team stars).
- `world/zone-plan.js`: `zoneSectionName` (a section's name: the author's own, else from its places); `world/zones.js` `ZONE_NAMES_LAB`
  (call 137 a: warm hand-written names, EN / PT); a new Cut still names from the places. The ten find boxes tightened by eye (mark 3).
- `world/wall-puzzle.js` + `.css` (new; Unity `WallPuzzle`, `SnapRule`, pieces as quads under the wall root): G4 on 6.2 (kind "puzzle", its
  section), the gaps drawn on the wall (a plaster patch, the detail faint), the pieces in a tray beside the wall (bob, Calm none), the drag
  in wall coordinates (worldFromScreen), the snap + `tiles_clink` (wsSndLoad), RM fade, never on a Solemn point, the rest view playable,
  the restorer's line; `puzzleRun(pieces, opts)` the quest's put-back step. 6.0 › Games › Put it back (passive), 6.2's "Put the tiles back".
- `world/wall-hunt.js`: `huntStart(why, host)`: a host (the quest) gives the list, the card's eyebrow and prompt and takes the found;
  the voice registry drops the rungs that never play for an audience (Expert's Knock and Come closer: mark 4).
- `world/wall-quest.js` + `.css` (new; Unity `WallQuest`, `QuestClue`): kind "quest" "Azu's lost tiles" (Fun; Expert's "The merchant's lost
  letter" declared later), the sneeze (five tiles fly off, their gaps), each clue a find (the hunt as host) then its tile put back
  (puzzleRun, one piece), its story line, the end (a sweep show, Azu celebrates, the stamps card); Play (Fun) offers it first, the hunt
  beside it; 6.2 › the quest (clues in order, each in place; story lines; the ending; "Lost things" template).
- `world/game-family.js` (new; Unity `FamilyMode` in the profile): `P.profile.together` from Choose's new "Exploring together?" (App › 1.3 ›
  Onboarding › Ask Exploring together); 6.0 › Games › With a family (Roles / Off); the roles' offer (Seeker, Reader), the Reader's psst
  (the Secret line's bubble: a find's "For the grown-up" line, else the hint), "Pass the phone!" between finds, the team stars.
- Marks: 137 b Azu steps to the ✦'s other side (`wall-welcome.js` `wlAzuSide`, `.az-swap` in `wall-welcome.css`); the quiet doors' hairline in
  Premium; the strip's number joins the You label (`wall-strip.js` `wstYouChapter`).
- Tests: `tests/test13g.js` (Node, MUTATE snap, order, roles, names), console `wt_quest` (`world/route-scenes.js`), `tests/test13h.js`
  (feature, MUTATE, twice); test13e / test13f updated where the boxes or the marks changed.

## Steps (brief order 4, 5, 1, 2, 3, 6, then the tests)
- [x] 4a section names: `zoneSectionName` (zone-plan), `ZONE_NAMES_LAB` (zones: Up on the hill, At the castle's feet, By the river, Towers and domes)
- [x] 4b Azu changes sides: `wall.labelsPlaced` (world.js) -> `wall-welcome.js` steps Azu along the bar clear of the label (mainbar) / row turned (corner ✦); seen at text L (Azu right, the palace label free)
- [x] 5 marks: doors' hairline in Premium (`wall-welcome.css`); the strip's number joins the You label (`wstYouChapter`, gap space-2: recheck); ten find boxes tightened (`p106/cap/finds_before|after.png`); the hunt's rungs registered only where they play (Expert: no Knock, no Come closer)
- [x] 1 G4: `world/game-plan.js` (pure), `world/wall-puzzle.js/.css` (top card, tray, drag, snap, clink, mortar gaps, RM fade, Calm no bob, Solemn, still photo), 6.0 rows (pipe `exp.gamerules`), 6.2 `GAME_EDIT.puzzle`; `wall-hunt.js` 6.2 list of kinds (`GAME_EDIT`, `gameCur`, `gameOfKey`), Explore's `explore.games`
- [x] 2 G8: `world/wall-quest.js/.css` (sneeze + flying tiles, the hunt as host: `huntStart(why, host)`, put back, story caption, show, end card with stamps; Play's offer `welcome.play`; Explore, ✦; 6.2 rows with Lost things); tree TODOs 6.0 / 6.2
- [x] 3 G9: `world/game-family.js` (Exploring together? via `aud.extra` on Choose's who and the first card's screen; 1.3 row via `s8onb.rows`; 6.0 With a family; roles offer `game.roles`; psst on `hunt.said`; pass `game.between` / `hunt.find`; stars `game.stars`); Reader lines on the eight finds
- [x] 6 words: `pz_*`, `quest_*`, `fam_*` (LABSTR + TXAUD); voice.lines in wall-puzzle, wall-quest, game-family
- [x] test13g (Node) 16/0; MUTATE snap, order, roles, names each red
- [x] looks 1-5 (`p106/l1`..`l5`): mortar gaps, the pan past the lower edge, wall models hidden while a game plays, the put-back after the sticker, stamps S, the show's glide; wt_quest passes alone (107 s, a real clink); wt_hunt presses the hunt in Fun's offer
- [x] test13h written; first run: 3 test-side reds fixed (aim strokes, the Off wait, the clue foldout open); test13f's 6.0 row count relaxed
- [x] the batch `p106/batch.sh a` (log `p106/logs/sum.a.txt`): test13f 15/0, 13e 20/0, 13d 14/0, 13c 10/0, 13b 12/0, 12z 17/0, 12v 23/0, 8q 14/0, 13g 16/0; test13h's [order] red was the test's aim (a marker under the ring takes no pan; past the picture's edge the pan resists): aim from the bare wall, up to 48 strokes (`p106/probe4.js`)
- [x] test13h MUTATE=1: [scene], [snap] x3, [order], [roles], [names], [marks] red (`sum.b.txt`); test13h's [order] turns back to the carriage with one camera drag (`whAim`, as the scenes do); final: 12/0 twice (`sum.e.txt`, 176 s and 178 s); the build at 0
- [x] docs: PROTOTYPE_STRUCTURE (4 new modules, hunt / welcome / strip / zones lines), STATE_MAP, tests/README, `_4.5.1` §6 P10.6 ✓
- [x] print `p106/print.js` + `p106/compose.py` -> `p106/cap/quest.png` (seen: the quest in the five looks, G4 Fun / Expert / the photo, Exploring together?, the names, the palace label, the marks, the boxes, the Editor); 62 new lines (31 EN, 31 PT, 5,021 characters), Expert's 10 unplayed rung lines out
- [x] merge plan item 138; the report
