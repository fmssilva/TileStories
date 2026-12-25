# U-WC2-8d · world-container · real wall loss v2, start-up, «Wall found»
Size: M
Stage: plan
Base: df42aab2f
Paths: proj_guides/domains/app-tab/kit.md; TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/AppShell/Runtime/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/world-container/_world-container.md; TestEvidence/rounds/U-WC2-8d/*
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

## Plan (worker, 25 Dez; base df42aab2f; `ctx.py --round U-WC2-8d --verify` fresh; MCP answers; `compile.py` 0 errors in 25 projects)
Read: context.md whole (L0, rules, L1 Wall/AppShell/PoiEditor, kit card, app-tab rules, World + Wall EditMode cards); `_world-container.md` §19 R7 (l.412-419), §19c q1 (l.467), §20 (l.483-488), §20c (l.505-507), §20d (l.541); `wc2d_world.html` §4 + its tree; prints q1_ask, q2_cont, q3_found, q4_after, q5_home (opened); STUDY4 study.md §4. Owners missing from the pack: `ScanFrameView` (AppShell/Runtime/Onboarding/Screen, not a kit part), `WallArSessionHost` (content channel), `UiCueService` (haptic) = question 4.

### Today vs target (file:line)
| # | Today | Target | Owner |
|---|---|---|---|
| T1 | `WallViewRule.Step` (Wall/Runtime/Rules/Session/WallViewRule.cs:12-48): Lost → `FloatPieces` at once, asks at `AskAfterS`; no fade time, no found | + `FadeAfterS` (Lost ≥ 1 s → `Faded`), + `Found` (a loss that reached Faded, then Tracking/Limited → `step.Found`, `FoundS` counts to `FoundS` limit, `DismissFound`); `FloatPieces` becomes `Faded` (0-1 s nothing). Pure | exists: extend |
| T2 | `WallViewInput/Status/Step` (Records/WallViewRecords.cs:7-33) | + `FadeAfterS`, `FoundForS`, `Faded`, `FoundS`, `Found` | exists: extend |
| T3 | `OffWallFlow.Tick` (Panel/World/OffWallFlow.cs:53-98) enters the group `Lost` at the first Lost frame (l.73-79) | applies the rule's Faded: the content channel off (T5), group `Lost` (T4), Wall Life waits; Found → `FoundShown` + one light haptic (`UiCueService.Haptic(UiCueRule.WallFound, Light)`, honours `sound.vibration`) + event `Found`; reads `fade_after_s`, `found_s` | exists: extend |
| T4 | `PlaceGroupRule.Of(Lost)` (Rules/World/PlaceGroupRule.cs:35): page Dock, laid Float (pieces go to gallery slots), others Kept | Lost = page **Kept** (the page read stays; the wall panel freezes on the glass), laid **Frozen** (new `PlaceSeen.Frozen`: the active piece freezes on the glass, the others fade), region None, others Kept (faded by the channel). `PlaceWorldGroup.Apply` (Panel/World/PlaceWorldGroup.cs:56-96) applies Frozen | exists: extend |
| T5 | `WallArSessionHost.ContentShown` (Session/WallArSessionHost.cs:33) = the session's; Lost keeps content (§20) | + `Faded` gate set only by `OffWallFlow`: `ContentShown = _flat \|\| Session.ContentShown && !Faded`; markers, labels, clusters already follow (l.188-203); `WorldLineView` and laid non-active pieces follow it too (new `WorldPiece.Fade(bool)` through `UiMotion.Of`, `PictureQuadContent` alpha) | exists: extend |
| T6 | `EffectDirector` suspends on `!ar.ContentShown` (WallLife/EffectDirector.cs:125) | waits on `WallViewRule.IsLoss(ar.State) \|\| !ar.ContentShown` (from 0 s, R7) | exists: extend |
| T7 | `WorldPiece.Find` (Panel/World/WorldPiece.cs:300-315) flies back with `SnapCause.Found` = no party (SnapAidRule.cs:118-119) | kept; Frozen piece leaves the glass by the same settle flight; test proves no party | exists: keep |
| T8 | `ArStatusRule` (Rules/Session/ArStatusRule.cs:62-114): Ask notice = title `off_wall_title` + line; no Found | Ask: eyebrow `off_wall_title` «Wall lost» + icon `ArSearching` (scan), message `off_wall_line`; + id `Found` (input `Found`): notice, Status ok, icon `Check`, words `ar_found`, one action `ActOk` (`ar_found_ok`); `Stays(Found)` (the flow times it); after Continue the NoWall mark (compact) says `off_wall_point` «Point at the wall to see everything again» with the scan icon | exists: extend |
| T9 | `ArStatusPanelView.ShowNotice` (Session/Screen/ArStatusPanelView.cs:23-43): Column, `off_wall_screen` then `off_wall_continue` main | order ✓ Continue as you are (`Check`) then Continue on screen (`ToScreen`), both the soft kind; eyebrow via the kit (T11); Found: `Status = ok`, OK closes; `ActOk` | exists: extend |
| T10 | `ArPopHost` (AppShell/Runtime/Main/ArPopHost.cs:58-107 Sync, 189-209 Input, 211-223 OnActed, 227-233 Answer): Answer folds NoWall quiet (no pill after Continue) | Input `.Found = OffWall.FoundShown`; `ActOk` → `OffWall.DismissFound()`; after Continue the mark stays (not quiet); the scan corners: shown while lost and continued, `Found()` (opens 700 ms) when the flow raises Found | exists: extend |
| T11 | `TsNotice` (Services/Runtime/Ui/Components/Messages/TsNotice.cs:24-25, 167-177): no eyebrow; 2 system acts forced to `glass` | kit first: option `Eyebrow` (a `TsText` eyebrow over the words) + Column acts wear the kit's soft face (`tonal`); kit.md regenerated, demo page V12Page shows both | kit: extend (question 2) |
| T12 | `ScanFrameView` (AppShell/Runtime/Onboarding/Screen/ScanFrameView.cs:14, 42-47, 58-67): locks by itself after 1800 ms (stand-in) | `Play(layer, hold)`: `hold` breathes until `Found()` (loss and start-up); start-up's lock = the session's first Tracking (ArPopHost calls `Found()` on it, no 1800 ms timer when a session exists); motion.reduce → no breathing, no open motion (already through `UiMotion`) | exists: extend (question 3) |
| T13 | data `WorldOffWall { ask_after_s }` (Runtime/Data/WorldData.cs:75-79); `WorldClassResolver.AskAfterOf` (Rules/World/WorldClassResolver.cs:127) | + `fade_after_s`, `found_s` (Empty → 1, 4); `FadeAfterOf`, `FoundForOf`; app/world.json of LivingRoom and Panorama unchanged (defaults) | exists: extend |
| T14 | Editor 1.2.8 › Off the wall (Wall/Editor/WorldRows.cs:421-468; EditorIndex.json:8636-8682, 2.5 at 14276): Ask after, What happens (one ▶ lose/find), The words | rows Fades after (1 s) · Asks after (2 s) · Found notice for (4 s) (app + 2.5 wall copies), What happens text rewritten, ▶ per state: Start · Lost · Continued · Found; The words: the 6 keys; EDITOR_INDEX.md synced | exists: extend |
| T15 | words (Wall/Runtime/Words/Wall.words.json:266-292): «We lost the wall.» etc. | `off_wall_title` «Wall lost» · `off_wall_line` «Point your phone at the wall to see everything again.» · `off_wall_continue` «Continue as you are» · `off_wall_screen` «Continue on screen» · new `off_wall_point`, `ar_found` «Wall found. AR is working again.», `ar_found_ok` «OK» (en + pt) | exists: extend (question 1) |
| T16 | demo `WorldStatesDemo.OffWall` (Wall/Dev/WorldStatesDemo.cs:613-635): lose/find toggle | `OffWallState(session, Start\|Lost\|Continued\|Found)` on the Mock (Start = `Mock` restarts localising; Lost = lay + lose + wait the ask; Continued = Answer Continue; Found = `mock.Lock()`) | exists: extend |
| T17 | Start-up: `ArStatusRule` Finding notice at 3 s with [Use the wall photo] [Keep AR on] (ArStatusRule.cs:108, ArStatusPanelView.cs:30-34) exists; Localising never `IsLoss` (WallViewRule.cs:10) | kept; proved: never asks, never Found; a page opened before the lock shows its piece on screen and flies at the first snap (test only) | exists: keep |
| T18 | Navigation: `ActScreen` → `PathPage.ToScreenHere()` (ArPopHost.cs:218; PathPage.cs:196); ‹ → `AppScreensHost.cs:187` `CloseQuestion` | kept; drop the `MediaGalleryMount.Current?.ToScreen()` fallback if the Media page answers `ToScreen` (one owner) | exists: check |
| T19 | guard: none for the loss | new `OffWallOwnerTests` (Wall/Tests/EditMode): outside the owners (`OffWallFlow`, `WallViewRule`, `WallArSessionHost`, `ArPopHost`, `ArStatusPanelView`, `ArStatusRule`) no `SetContentShown(`, `.Faded =`, `PlaceState.Lost`, `ArStatusRule.Ask/Found` notice built, `"off_wall_`/`"ar_found` words; planted case red | none found: `ctx --find "lost wall guard"`, `--find "loss notice owner"`, grep `SetContentShown` |

### Six dimensions, per part (mockup print → owner)
| Part (print) | design | code | Editor | data | settings | navigation |
|---|---|---|---|---|---|---|
| Fade at 1 s (q1 background: markers gone, piece frozen) | n/a (no new look; the marker reveal length) | T1, T3, T4, T5, T6 | 1.2.8 Fades after | `off_wall.fade_after_s` 1 | motion.reduce: fade 0 s (motion door) | page stays, path row same |
| The question at 2 s (q1) | `TsNotice` system Column + Eyebrow, `TsButton` soft + `TsIcons.Check`/`ToScreen`, scan icon | T1, T8, T9, T10 | Asks after; The words | `ask_after_s` 2; session `continued[place]` (`OffWallFlow._continued`) | — | ‹ closes it first |
| Continued (q2) | `TsNotice` compact mark + `ScanFrameView` hold | T10, T12 | ▶ Continued | — | motion.reduce: no breathing | — |
| Continue on screen | — | T18 | — | — | — | same page Screen place, same path row, pieces to the dock |
| Found (q3, q4, q5 home) | `TsNotice` system Status ok, one text act OK; `ScanFrameView.Found` 700 ms | T1, T3, T7, T8, T10 | Found notice for; ▶ Found | `found_s` 4 | `sound.vibration` off → no buzz; motion.reduce → corners just go | — |
| Start-up (scan corners, 3 s notice) | `ScanFrameView`, existing Finding notice | T12, T17 | ▶ Start | — | motion.reduce | — |
| Flat wall | n/a: no loss there (R7) | — | — | — | — | — |

Kit recipe lines: skeleton n/a (no page; the AR pop is the existing host) · parts from the kit (T11 adds one option first) · icons by function · look: tokens only, zero literals in ArStatus.uss changes · world: no new world thing (pieces fade/freeze through `WorldPiece`) · settings: `motion.reduce` via `UiMotion`, `sound.vibration` via `UiCueService` · prints 4 looks.

### Demo + prints
- 1.2.8 › Off the wall ▶ Start · Lost · Continued · Found (`WorldStatesDemo`, Mock), LivingRoom.
- `OffWallSceneTests.Print_*` writes to `TestEvidence/rounds/U-WC2-8d/` (today U-WC2-3): start, lost-fade (1.5 s), ask, continued, found, after (5 s), home-found; 4 looks; `tools/sheet.py` → `offwall.jpg` (mockup q1-q5 | Unity). First sheet within 45 min of the first build step.

### Tests (named only)
- EditMode: `WallViewRuleTests` (+ fade at 1 s, not at 0.9; found only after a faded loss; found times out at found_s; start-up Localising never asks/founds; looking away/Lowered fades nothing), `ArStatusRuleTests` (+ Found notice, Ask words/order, mark after Continue), `PlaceGroupRuleTests` (Lost row), `OffWallEditorTests` + `ComponentsEditorNodeTests` (3 rows, ▶ per state, words row), new `OffWallOwnerTests` (green + planted red).
- PlayMode: `OffWallSceneTests` (real taps; rows 2, 5, 6, 7 of the acceptance: haptic counted on a test `IHaptics`, vibration off → 0; motion.reduce → `ScanFrameView.Breathing` false; ‹ closes; Continue on screen = same path row, pieces docked; Wall Life suspended in Lost).
- Selection run once at the end: Wall EditMode guard + rule fixtures above, `OffWallSceneTests`, `StandingSceneTests` + `WallArSessionSceneTests` + `MainScreenSceneTests` (they read the session/AR pop).

### Risks
- Cleaning whole files: `WallArSessionHost`, `WallArSession`, `EffectDirector`, `ScanFrameView` carry comments inside code → they lose them (comments_check); I keep the touch set small (no `AppLaunchHost`: start-up's lock goes through `ArPopHost`).
- `PlaceSeen.Frozen` changes U-WC2-3's Float on loss: `WorldArrangeRule` slots no longer used in Lost; `PieceHandlingQaTests`/`StandingSceneTests` read Lost → run them.
- Fading pieces needs an alpha on `PictureQuadContent` (Sprites/Default colour) — one new member, motion-gated.
- Found after a short Relocalising from the background counts as a loss (≥ 1 s): intended (R7 Lost/Relocalising).

### Questions (recommendation taken until answered)
1. Words: the pack says «8.2 Terms» keys; 8.2 is the glossary (`words.terms`), the off-wall words are interface words (Wall.words.json, shown read-only in 1.2.8 › The words, translated in 8.3). `ar_ok` already exists («AR is on»). **Rec.: interface words in Wall.words.json, new `ar_found_ok` for the OK, no 8.2 rows; acceptance row 4 reads «The words row».**
2. Kit: the question needs an eyebrow and soft stacked buttons; `TsNotice` has neither (two system acts are forced to `glass`). **Rec.: `TsNotice.Eyebrow` option + Column acts `tonal` in the kit, kit.md regenerated, V12Page demo; no new part.**
3. `ScanFrameView` lives in AppShell (not the kit) and fakes the start lock at 1800 ms. **Rec.: keep it in AppShell this round, add `hold` (until `Found()`); start-up opens at the real first lock; a move to the kit only if a 2nd client appears.** Corners «where the wall was» = its fixed screen box (the last pose is unreliable when lost).
4. Owners not in the pack: `WallArSessionHost` (fade gate), `UiCueService` + new cue id `wall_found`. **Rec.: use them as above.**
5. Found after a glitch shorter than fade_after_s: **Rec.: no notice (nothing faded, nothing to tell).**

### Acceptance (unchanged; proofs as in the table above)

## Go (Architect, 25 Dez)
Accepted all 5: (1) interface words in `Wall.words.json`, OK word `ar_found_ok`, no 8.2 rows; row 4 checks «The words». (2) `TsNotice` gains `Eyebrow` and Column buttons take the `tonal` face, in the kit first, kit.md regenerated (kit.md added to Paths). (3) `ScanFrameView` stays in AppShell with hold-until-found; start-up opens at the real first lock; «where the wall was» = its fixed screen box. (4) `WallArSessionHost` fade gate + `UiCueService` cue `wall_found`. (5) no «Wall found» after a loss shorter than the fade time. If a needed file sits outside Paths (e.g. Wall.words.json's folder), add that one file and say so. Files you touch are cleaned whole. Reviewer comes before the final selection run. Build.
