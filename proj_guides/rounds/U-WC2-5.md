# U-WC2-5 · world-container · visitor position: where to stand for each piece
Size: M
Stage: build (go 23 Dec after TestEvidence/rounds/U-WC2-5/plan.md; look details stay for U-WC2-7)
Base: c08d371
Paths: TileStories/Assets/Framework/Wall/**; TileStories/Assets/Framework/Media/Runtime/Data/**; TileStories/Assets/Framework/AppShell/Runtime/**; TileStories/Assets/Framework/Services/Runtime/**; TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/**; TileStories/Assets/Framework/TestKit/**; TileStories/Assets/StreamingAssets/**; tools/kit_catalog.py; TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryV12Page.cs; tools/kit_lint.baseline; tools/token_lint.baseline; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/valores.md; proj_guides/domains/settings/keys.md; proj_guides/domains/world-container/_world-container.md; TestEvidence/rounds/U-WC2-5/*
Model: Opus, medium

Goal: for the piece in hand the app knows the best spot to stand (by default the piece fills a fraction f = 50 % of the screen; the author may set his own distance) and, when the visitor is too close, too far or off to a side, shows the person chevron beside the phone chevron plus a short pill now and then («Step back», «Come closer», «A step to the left/right»). The best spot snaps to the wall's safe spots.
Replaces: nothing (new); the old Lab-only spots move into wall data.
Out: no new kit part (`EdgeIndicatorView` options Icon `user` + Pair; `TsNotice` compact); no client page changes; the 3-point match (U-WC2-6); the Guide explaining it in the tour (Guide domain); look details (U-WC2-7).
Look: `domains/world-container/_world-container.md` §19 (his rule above the table) and row 6, §14, §20 («Posição do visitante», «Sítio fora do ecrã»), §20b (chevrons); build plan `TestEvidence/rounds/U-WC2-REPLAN/plan.md` §3 «U-WC2-5»; state: pronto for this round

## Pack
- Decisions in force:
  - Distance (22 Dec, his simple rule): the piece fills a fraction `f` of the screen (default 50 %, 40–60 %, row 1.2.8). Width: `d = L / (2·tan(hfov/2)·f)`; height the same with the height and `vfov`; the larger of the two (the piece fits whole). Example: 4 m wide → about 6 m; 1.4 m → about 2 m. The developer may set his own distance (`MediaWorld.stand_m`).
  - The best spot snaps to the wall's safe spots («Too close» 1 m); outside them, the nearest.
  - `StandingRule` (pure, `Wall/Runtime/Rules/Session`, beside `LookAwayRule`): OK · Step back · Come closer · A step to the left/right; hysteresis 0.2 m, wait 1.5 s.
  - Chevrons (§20, §20b): the phone and the person chevron alike, soft, slow pulse, both on the screen side nearest the spot, never covering each other; with a piece, each sticks to its piece's edge. A short label now and then; one pill at a time under the top line, never over an Azu sentence. Look (CTA style) decided later in U-WC2-7; today the kit parts as they are.
  - Settings: `wall.hints` switches the pills and chevrons; not a key: the ideal distance.
- From U-WC2-2: a gallery with 2 pieces (mockup b1_two) vs the budget of 1 Snap (MD-196) — rec. a gallery lays as one Snap entry; decide it here with the Pair.
- Owners: `StandingRule`, `EdgeIndicatorView` (Icon `user`, Pair), `TsNotice` compact; Editor 3.1.3 Standing (safe spots, Too close, show spot) + ▶ (demo stage `WorldStatesDemo`), 1.2.8 › Visitor position (f), 5.1 «Best seen from» (Auto ≈ x m in grey or own value; «Stand here» puts the Editor camera there, §17); data `wall.json › standing {spots, too_close_m, show_spot}`, `MediaWorld.stand_m`; settings `wall.hints`; nav: none.
- Restrictions: Unity one owner; Unity open → never checkout; never touch others' files (CardMenuOverlay.cs, NavBarRuleTests.cs, PoiEditor tests, design_review/otl + wcl2 pngs); size limits are warnings; the «Regras de todos os ecrãs» recipe in `_app-tab.md`.

- Plan answers (Architect, 23 Dec): gallery = ONE Snap entry (one best spot from all its pieces, one person chevron, each piece keeps its phone chevron); Q1 «Too close» is a safety notice: shows even with `wall.hints` off and may show over Azu (row 2 reads with that exception); Q2 pill under the top line, beside-the-pair is a U-WC2-7 option; Q3 one shared `GuideSpeaking` fed to `UnpromptedRule.Busy` (every slot client waits for Azu — test one other client still shows); Q4 5.1 row drawn from `Wall/Editor/StandingRows.cs` via `[EditorRow]`; Q6 the rule uses the real camera's two fields of view — the 4 m → ~6 m example holds at ~67°, test it there plus one portrait case; Q7 the gallery page file added to Paths; Q8 OK band 0.5 m, pill hold 4 s, same hint at most once per 30 s (rule constants, named); Q9 the newest laid piece/entry drives the hint.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | distance rule: 4 m → ~6 m, 1.4 m → ~2 m at f 50 % and ~67° hfov, plus a portrait case; own value wins; snaps to safe spots; hysteresis 0.2 m / 1.5 s | test: StandingRuleTests | green | open |
| 2 | code | one pill at a time, never over an Azu sentence; `wall.hints` off hides pills and chevrons | test: StandingSceneTests | green | open |
| 3 | design | person + phone chevrons on the same side, not covering each other, each at its piece; one pill; 4 looks | img: TestEvidence/rounds/U-WC2-5/standing.jpg | readable, kit parts only | open |
| 4 | editor | 3.1.3 Standing + ▶, 1.2.8 › Visitor position, 5.1 «Best seen from» (Auto in grey / own value, «Stand here») | test: StandingEditorTests | real click per row type, 1 Undo per edit | open |
| 5 | data | `wall.json › standing`, `MediaWorld.stand_m` round trip; settings unchanged except reads | run: python tools/settings_lint.py | 0 problems | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
