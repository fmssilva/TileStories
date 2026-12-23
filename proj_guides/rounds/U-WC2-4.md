# U-WC2-4 · world-container · flight, printer, command bar (+ ‹ and the dock band from WC2-2/3)
Size: M
Stage: build (go 23 Dec after TestEvidence/rounds/U-WC2-4/plan.md; look details stay for U-WC2-7)
Base: 811797b
Paths: TileStories/Assets/Framework/Wall/**; TileStories/Assets/Framework/AppShell/Runtime/**; TileStories/Assets/Framework/Services/Runtime/**; TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/TestKit/**; TileStories/Assets/StreamingAssets/**/app/world.json; tools/kit_lint.baseline; tools/kit_catalog.py; tools/token_lint.baseline; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/valores.md; proj_guides/domains/settings/keys.md; proj_guides/domains/world-container/_world-container.md; TestEvidence/rounds/U-WC2-4/*
Model: Opus, medium

Goal: pictures fly out of the dock (the «printer») to their place with a trail; pieces that don't fit the wall (Float) fly and rest in the world, stay visible while the visitor reads about them in the dock and stay put when the dock closes; scrolling back in the dock returns a picture; leaving the page or ‹ flies every laid piece back to the dock. Each laid piece carries its command bar, centred on its base. The resting band keeps the dock (and the Guide) clear.
Replaces: the plain motion-gated move used for the flight since U-WC2-2 (`WorldPiece` flight → `WorldFlyRule`).
Out: no new kit part (options on `TsComet` and `TsCommandRows` only); no client page changes (Media etc. come in round 9+, they only call `group.Lay`/the item skeleton); visitor position (U-WC2-5); 3 points (U-WC2-6); look details (U-WC2-7).
Look: `domains/world-container/_world-container.md` §19 (his rule above the table: 6 dimensions, demo before clients) and rows 5 + 8b, §20 (printer, command bar), §20b (command bar); build plan `TestEvidence/rounds/U-WC2-REPLAN/plan.md` §1-§3 «U-WC2-4»; state: pronto for this round

## Pack
- Decisions in force (§20, §20b, 22 Dec):
  - Printer: in the normal scheme (flight, chevrons when the spot is off screen). Float pieces fly and rest in the world, stay visible while the dock reads about them; when the dock closes they stay at their world spot.
  - Command bar in the world: always attached to the piece, centred on its base; width = the piece's, never below the minimum where the buttons fit the finger, never above 90 % of the screen; base off screen → the bar moves up inside the piece. No tap to grow. The item panel keeps the common buttons, the sunk bar the type's (as on the item page).
  - Flight times 300/400/450 ms; Reduce motion → appear in place. At most 3 Float at once (budget, MD-196: 1 Snap).
- From U-WC2-2: ‹ returns the laid piece to the dock (not built in 2). From U-WC2-3 (§19 8b): `WorldLayer.Band` doesn't register the dock (or the Guide character) as a row, so a resting piece hides under the dock — fix in the band.
- Owners: `TsComet` (trail), `TsCommandRows` Form World + `CommandRowsWidthRule`, `WorldFlyRule`, `WorldPrintRule`, `WorldLayer.Band`; Editor 1.2.8 › Flight + ▶ (demo stage `WorldStatesDemo`); data `app/world.json › fly`; settings read `motion.reduce`; nav: laid/flying pieces are states of the page, never path rows.
- Restrictions: Unity one owner; Unity open → never checkout; never touch others' files (CardMenuOverlay.cs, NavBarRuleTests.cs, PoiEditor tests, design_review/otl + wcl2 pngs); size limits are warnings; the «Regras de todos os ecrãs» recipe in `_app-tab.md`.

- Plan answers (Architect, 23 Dec): Q1 flight times = theme tokens by default, `app/world.json › fly` overrides when set (one reader); Q2 `TsComet` as is; Q3 ‹ order: page inner states → laid pieces fly back (stay on the page) → card steps → leave; Q4 `tools/kit_catalog.py` added to Paths (update the World container section: `WorldPiece`, `Print`, `Return`); Q6 reproduce the real dock first, one `layer.Add` in the host if missing; Q7 Form `world` = the type's buttons only.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | flight 300/400/450 ms, Reduce motion appears in place; ≤ 3 Float; scroll back returns a picture; leaving / ‹ flies all back | test: WorldFlyRuleTests | green | open |
| 2 | code | bar width: min for the finger / ≤ 90 % / moves inside the piece when the base is off screen | test: CommandRowsWidthRuleTests | green | open |
| 3 | code | resting band keeps the dock and the Guide clear; printer flight real in the scene | test: WorldPrintSceneTests | green | open |
| 4 | design | 3-frame strip of a print flight + a laid piece with its bar, visible beside the dock, 4 looks | img: TestEvidence/rounds/U-WC2-4/flight.jpg | readable, kit parts only | open |
| 5 | editor | 1.2.8 › Flight + ▶ opens the demo; `app/world.json › fly` read | test: FlightEditorTests | real click per row type | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
