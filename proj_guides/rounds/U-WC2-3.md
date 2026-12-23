# U-WC2-3 · world-container · wall view: nothing fades when looking away; the question only on real loss
Size: M
Stage: build (go 23 Dec after TestEvidence/rounds/U-WC2-3/plan.md; look details stay for U-WC2-7)
Base: dfc3b5e
Paths: TileStories/Assets/Framework/Wall/**; TileStories/Assets/Framework/AppShell/Runtime/**; TileStories/Assets/Framework/Services/Runtime/**; TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/**; TileStories/Assets/Framework/TestKit/**; TileStories/Assets/StreamingAssets/**/app/world.json; tools/kit_lint.baseline; tools/token_lint.baseline; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/valores.md; proj_guides/domains/settings/keys.md; proj_guides/domains/world-container/_world-container.md; TestEvidence/rounds/U-WC2-3/*
Model: Opus, medium

Goal: when the visitor points away from the wall (tired arms, phone down) nothing fades: pieces stay normal and the aids from U-WC2-2 bring them back. Only when the wall is really lost (localisation lost, not just out of view) the question appears once per place — «We lost the wall.» / «Point at the wall to find it again, or see it all on screen.» with «See it on screen» and «Continue on the wall», each button with its icon. On relocalising, snapped pieces show as Float for 300 ms and settle.
Replaces: MD-234 fade-out (superseded by §20/§20b); any fade on looking away.
Out: no new kit part (`TsNotice` + kit buttons with icons; a «Labels by opt-in» line in kit.md if needed); no client page changes; flight/printer/command bar (U-WC2-4); visitor position (U-WC2-5); look details (U-WC2-7).
Look: `domains/world-container/_world-container.md` §19 row 4, §20 («Parede perdida»), §20b (texto); build plan `TestEvidence/rounds/U-WC2-REPLAN/plan.md` §3 «U-WC2-3» and §5 risk 2; state: pronto for this round

## Pack
- Decisions in force (§20, §20b, 22 Dec): nothing fades when the visitor points away; the question only when the wall is really lost (the localiser no longer knows where it is); each button has its icon; text «We lost the wall.» / «Point at the wall to find it again, or see it all on screen.» (replaces MD-234). «See it on screen» = the same page on screen (`PagePlaceRule.Toggle`, same path line, never a new path row); ‹ closes the question and stays on the wall. The question waits for the Guide's sentence if he is speaking; it never jumps by itself. Once per place per session (`off_wall.continued[place]`).
- Risk (plan §5.2): real loss needs Immersal's state; `ArSessionRule` may only give tracking loss → build on a simulated state on the dev stage, and write what the device spike must check.
- Owners: `WallViewRule`, `OffWallFlow`, the question in `ArPopHost`; Editor 1.2.8 › Off the wall + ▶ (same stage as U-WC2-1/2, `WorldStatesDemo`), 8.2 Terms (2 sentences + 2 button words); data `app/world.json › off_wall`; settings read `motion.reduce`.
- From U-WC2-2: Lost's own mark = this question (states.jpg Lost: markers stay, piece floats at the dock).
- Restrictions: Unity one owner; Unity open → never checkout; never touch others' files (CardMenuOverlay.cs, NavBarRuleTests.cs, PoiEditor tests modified in git status); size limits are warnings; follow the «Regras de todos os ecrãs» recipe in `_app-tab.md`.

- Plan answers (Architect, 23 Dec): the markers no longer fade on Lost (`ArSessionRule.LostFadeS` goes; the tests asserting the fade change with it — §20 decision); Q1 words read-only in 1.2.8, not 8.2; Q2 button faces stay the kit's system notice, faces in U-WC2-7; Q3 Wall Life on a lost wall → follow-up row in §19 (not this round); Q5 `off_wall.ask_after_s` 2 s; Q6 ‹ and the self-close both count as answered; token `--ts-duration-piece-settle` 0.3 yes.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | looking away fades nothing; real loss → question once per place; never jumps by itself; waits for the Guide | test: WallViewRuleTests | green | open |
| 2 | code | «See it on screen» toggles the page place on the same path line; ‹ closes the question; «Continue» remembered per place; relocalise = Float 300 ms then settle | test: OffWallSceneTests | green | open |
| 3 | design | the question in 4 looks (icons on both buttons), over a page with a laid piece | img: TestEvidence/rounds/U-WC2-3/question.jpg | readable, kit parts only | open |
| 4 | editor | 1.2.8 › Off the wall + ▶ opens the demo; the 2 sentences + 2 button words shown read-only in 1.2.8 › Off the wall (interface words stay in Wall.words.json, not 8.2) | test: OffWallEditorTests | real click per row type | open |
| 5 | data | `app/world.json › off_wall` read; session memory only (no settings key) | run: python tools/settings_lint.py | 0 problems | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. The Architect sets `Stage: build` on the go. Closed round → the file is deleted (git keeps it).
