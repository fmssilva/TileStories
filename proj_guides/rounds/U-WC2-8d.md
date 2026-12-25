# U-WC2-8d · world-container · real wall loss v2, start-up, «Wall found»
Size: M
Stage: plan
Base: df42aab2f
Paths: TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Runtime/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/world-container/_world-container.md; TestEvidence/rounds/U-WC2-8d/*
Model: Opus, medium

Goal: the visitor who looks away from a known wall loses nothing; a real loss mid-visit fades the wall content after 1 s, keeps the page being read, and asks once per place after 2 s («Continue as you are» / «Continue on screen»); finding the wall again shows «Wall found. AR is working again.» ~4 s and the pieces fly back without a party. Start-up is never a loss.
Replaces: the U-WC2-3 loss question and its texts: migrated to this flow; any own fade/notice code in clients: deleted.
Out: the arrange/keep/stack rules (8f2, SELECT-1, LAYERS-1); helper looks (HELPERS-1/2); no new panel or kit part.
Look: `domains/world-container/_world-container.md` §19 R7 (8d), §20c-§20e; mockups `design_review/wc2d_world.html` (loss, found, start); state of that doc: pronto for behaviour, skin in U-WC2-7.

## Pack
- Decisions in force: §19 R7 bullet «Faz» (verbatim behaviour: 0-1 s nothing; ≥1 s fade list; ≥2 s question 1×/place/visit, waits for Azu, never jumps; texts; 2 soft stacked buttons, no CTA, no green; found notice green with OK ~4 s; scan corners 700 ms + light vibration; start-up: scan corners + 3 s notice [Use the wall photo] [Keep AR on], never the question nor «Wall found»; Wall Life waits in Lost/Relocalising); U-WC2-3 decisions on Lost detection (≥ 2 s Lost/Relocalising, tunable); §20d «avisos usam o aviso que o kit já tem».
- Mockups: `design_review/wc2d_world.html` loss/found/start panels; `TestEvidence/rounds/U-WC2-STUDY4/` prints.
- Owners: `ArStatusRule` (+ `Found`), `ArStatusPanelView`, `WallViewRule`, `OffWallFlow`, `PlaceGroupRule.Of(Lost)`, `EffectDirector` · Editor 1.2.8 › Off the wall, 8.2 Terms · data `off_wall {fade_after_s, ask_after_s, found_s}`, session `continued[place]` · settings `motion.reduce` (motion door), `sound.vibration` · navigation «Continue on screen» = `PagePlaceRule.Toggle` (same path row), ‹ closes the question.
- Restrictions: kit only (`TsNotice`, `TsButton` tonal + icons via function names, `TsShowFrame`/`ScanFrameView`); texts are Terms keys, never literals; touches go through the kit tap; the loss is simulated in the Editor (Mock) — device facts stay in the U-WC2-3 measure list.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | demo Start, Lost (fade, question, continued), Found in 4 looks; page being read stays; no new panel | img: TestEvidence/rounds/U-WC2-8d/offwall.jpg | looked at, matches wc2d | open |
| 2 | code | looking away fades nothing; real loss: 1 s fade, 2 s question 1×/place, waits for Azu, never jumps; found: notice ~4 s + corners, pieces back without party; start-up never asks | test: OffWallSceneTests | green | open |
| 3 | code | guard: no client fades wall content or shows a loss notice by itself (planted case) | test: OffWallOwnerTests | green, planted case red | open |
| 4 | editor | 1.2.8 › Off the wall: Fades after 1 s · Asks after 2 s · Found notice for 4 s, ▶ per state; 8.2 Terms rows | test: ComponentsEditorNodeTests | green | open |
| 5 | data | `off_wall {fade_after_s 1, ask_after_s 2, found_s 4}` read with defaults; `continued[place]` per visit | test: OffWallSceneTests | green | open |
| 6 | settings | motion.reduce → no corner motion; sound.vibration off → no buzz | test: OffWallSceneTests | green | open |
| 7 | navigation | «Continue on screen» = same page in Screen place, same path row, pieces back to the dock; ‹ closes the question first | test: OffWallSceneTests | green | open |
