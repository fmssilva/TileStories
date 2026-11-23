# Plan tracker: Lab round P6.1 (the blocks' shared rules)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P6.1". HEAD 5cd4d61. Scratch: `...scratchpad\p61\`.
Plus call 68 (sent while the round ran): nested block layouts (element / component / block rows, depth 2).

## STEP A
- [x] A1 test9w's 2 reds: cause = `gaCardLeave`'s late `put` timers (250 / 600 ms) scrolling the card back to the quiz after the next
      screen moved it (the poll out of view); fix at the owner (`guide/game-ask.js`: a new phone drawing or the visitor's input ends
      them); rerun test9w alone.
- [x] A2 call 67 a/b/c: the condition scale as a step bar (five joined segments filled to the step, its name under it) in Status and
      Compare; one condition declaration (5 steps, each its outline level: Ruin and Lost share the last) read by the card and the
      wall's marker outline; `--ts-tap-slop` and `wall_locator_this` approved (their P marks dropped).
- [x] A3 the audio bar: the Progress track its own role token, 3:1 against the fill in the four looks.

## STEP B (P6_PLAN's P6.1 rows)
- [x] B1 the rename to Unity's keys (one pass, no alias) and `src/blocks/registry.js`: one `blockKind()` per kind (family, Editor
      name, visitor name key, label row default, Open Row words key, the reach parts); `tests/reachblocks.js` and LIB folded in.
- [x] B2 M3 visitor names everywhere (Up next, the page's top bar, chips, Contents); `kind_inline`, `kind_model_3d`,
      `kind_panorama_360`, `kind_nav_contents` words EN / PT; Related's place names in PT.
- [x] B3 M7 label row (Auto / Own words / None) on every block, from the registry; Practical Info "Visiting".
- [x] B4 M8 Open Row words per kind, 44 px, the arrow its own element still under Reduce Motion.
- [x] B5 M1 strips snap to the inset; the gallery's dots follow the scroll.
- [x] B6 M2 / M6 Poll and Feedback on Choice (one question role), See more -> See less (chevron turned), Collect "Added".
- [x] B7 `--ts-block-gap`, no block's own margins.
- [x] B8 the digits without the slashed zero.
- [x] B9 call 68: layout rows of three kinds (element / component / block), depth 2 checked by the build, the demo card's case,
      the Editor's row picker and nested foldout.
- [x] B10 the ratchets down for every kind touched.

## Tests, captures, docs
- [x] test12d.js: [names] [label] [openrow] [strip] [chosen] [scale] [audio] [nest], each with MUTATE.
- [x] reruns alone: test9w 31/0, test12c 22/0, self-tests card bad=0 (777 ok), app bad=0 (251 ok); test12d 11/0, MUTATE 10 red.
- [x] captures (p61efore, p61fter, p612, p612mid, p61\look).
- [x] docs: EDITOR_INDEX v2.12.0, PROTOTYPE_STRUCTURE, README, merge plan "P6.1 done", this tracker.
