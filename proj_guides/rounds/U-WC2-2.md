# U-WC2-2 · world-container · placing: one aids sequence + each place state's look
Size: L
Stage: build (go 23 Dec after the plan TestEvidence/rounds/U-WC2-2/plan.md; the developer, 22 Dec: «depois de refinar o plano podes implementar» — the Architect checks the plan and gives the go; look details stay for U-WC2-7)
Base: 5e0bd4c
Paths: TileStories/Assets/Framework/Wall/**; TileStories/Assets/Framework/Media/Runtime/**; TileStories/Assets/Framework/Services/Runtime/**; TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/PoiEditor/Editor/**; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/Media/Editor/MediaRecordRows.cs; proj_guides/domains/settings/keys.md; TileStories/Assets/Framework/TestKit/**; TileStories/Assets/StreamingAssets/**/app/world.json; tools/kit_lint.baseline; tools/token_lint.baseline; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/valores.md; proj_guides/domains/world-container/_world-container.md; TestEvidence/rounds/U-WC2-2/*
Model: Opus, medium

Goal: a piece leaves the dock and reaches its spot on the wall by one aids sequence owned by the world container (fly → outline + arrow when the visitor carries it → one overlap snap → frame + cue + haptic + celebrate); a spot off screen puts the piece at the nearest side with the phone chevron. Each of the 7 place states looks different through the group's `PlaceView`. Games and Compose only change the overlap value and switch aids off.
Replaces: any client-side placing / snapping / edge guiding (the WC2-1 architecture guard keeps it out); the old «10 % in view» + «magnet 5 cm/5°» as two things (one overlap rule now, §20).
Out: no new kit part (only the options listed on existing parts); no client page changes (Media, On tap, card wall, Guide stay as they are — clients come in round 9+); look details (chevron style, outline variant, colours) are U-WC2-7: use the parts' existing tokens; wall view / lost wall (U-WC2-3); flight + printer + command bar (U-WC2-4); visitor position (U-WC2-5); 3-point match (U-WC2-6).
Look: `domains/world-container/_world-container.md` §19 row 3, §20, §20b; build plan `TestEvidence/rounds/U-WC2-REPLAN/plan.md` §1 (kit map), §2 (skeleton map), §3 «U-WC2-2»; state of the doc: pronto for this round

## Pack
- Decisions in force (§20, §20b, developer 22 Dec):
  - Aids are steps of one sequence, not options: leaves the dock → flies → (spot on screen) outline + arrow → snap → celebrate. If the spot is on screen the piece flies straight to it and snaps (no arrow); the arrow appears only when the visitor carries the piece (drag, game).
  - Arrow = soft gold ribbon, «3D», translucent (~60 %).
  - One snap rule, one value: the piece's overlap with its spot. Aid snaps from 10 %; games raise it (easy ~50 %, hard ~90 %). `app/world.json › placing.snap_overlap`, Editor row 1.2.8.
  - Spot off screen: (a) the piece rests at the screen side nearest the spot; (b) a chevron on that side with a phone icon; (c) a soft edge glow; (d) slow pulse. With 2 pieces each chevron sticks to its own piece's edge.
  - Games only switch aids off and raise the overlap; every aid lives in the container.
  - Seal and gold sparks on snap in Premium: an accepted written exception to the gold rule (22 Dec).
  - While a piece is held, the wall is inert (WC2-1, keep).
- Follow-ups from U-WC2-1 (§19 row 3): the group applies each state's look through the rule's `PlaceView` (today Lost/Handling/Inside look the same; the held piece's glow is invisible on the light card; the Show frame corners in Placing cover the card's end); the wall drops «hold»s left when leaving; tests that `MarkerClusterSelectable`/`WallShowTargets` are inert and hold inside hold.
- Owners: kit options on `TsShowFrame` (look `target`), `TsComet` (Ribbon), `EdgeIndicatorView` (Icon/Pair/Anchor); rules `SnapAidRule`, `WorldMediaRule`, `PlacingAids`; entry `group.Lay`; Editor 1.2.8 › Placing hints (+ ▶ to the Panorama demo stage), 5.1 › In the world › «Its place on the wall» picks `w:`; data `app/world.json › placing {snap_overlap}` (wall override same shape); settings keys `wall.hints`, `wall.pointers` (registry, U-SET1), read `motion.reduce`, `sound.cues`, `sound.vibration`.
- Navigation: placing is a state of the item page, never a path row; ‹ returns the piece to the dock.
- Restrictions: Unity one owner; Unity open → never checkout; never touch others' files (CardMenuOverlay.cs, NavBarRuleTests.cs, PoiEditor tests listed as modified in git status); size limits are warnings; follow the «Regras de todos os ecrãs» recipe in `_app-tab.md`.

- Plan answers (Architect, 23 Dec): Q-1 the 3 paths added; Q-2 demos on the same stage as U-WC2-1 (`WorldStatesDemo`, LivingRoom flat wall); Q-3 `EdgeIndicatorView` Pair in U-WC2-5; Q-4 no «In place» pill this round; Q-5 measure `TsHalo` first, a new `TsHalo` option is allowed if none reaches 3:1 (an option on an existing part, not a new part); Q-6 token `--ts-comet-ribbon-alpha` 0.6 yes.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | one overlap rule: 10 % snaps, 9 % not; a game mask hides outline/arrow and raises the value | test: SnapAidRuleTests | green | open |
| 2 | code | real drag of a piece onto its spot snaps → frame + cue + haptic + celebrate; planted break «first corner» goes red | test: WorldPlacingSceneTests | green | open |
| 3 | design | the 7 place states look different (Lost, Handling, Inside included); held glow visible on the light card; Placing corners don't cover the card | img: TestEvidence/rounds/U-WC2-2/states.jpg | 4 looks, each state readable | open |
| 4 | design | spot off screen → piece at the nearest side + phone chevron + edge glow; 2 pieces → each chevron at its piece | img: TestEvidence/rounds/U-WC2-2/offscreen.jpg | 4 looks | open |
| 5 | editor | 1.2.8 › Placing hints (overlap %, aids on) + ▶ opens the demo stage; 5.1 «Its place on the wall» picks `w:` | test: PlacingHintsEditorTests | real click per row type | open |
| 6 | data | `app/world.json › placing.snap_overlap` read (wall override same shape); `wall.hints`/`wall.pointers` keys in the registry | run: python tools/settings_lint.py | 0 problems | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
