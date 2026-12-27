# U-CL-CARD-WORLD · plan (L) · the card on the wall through the world container; card world bits through the kit

Read: `__AI_worker.md`; round file; `context.md` (`ctx.py --round U-CL-CARD-WORLD --verify` fresh; L0, rules, L1 Card/Wall/TestKit, kit card, app-tab rules 1-7, cards Panel/World, OnTap, Helpers, Wall/Tests/EditMode, data app.world); `_world-container.md` §1-3, §7, §10 (D1-D8), §19b, §19c; `kit_use_audit.md` C5, C10, C13, C33 (+ U-CL-CARD-WORLD line 179); `ctx --level L2 ed:4.9`; EditorIndex 4.9 rows; the U-CL-WALL-WORLD plan (how On tap went through the same door).
Code read: `CardOnWallView`, `PoiCardHost` (flow: GoTo, FlowChanged, Show, Close, ViewerOnTheWall), `CardFlowRule`, `CardShowMark` (416 lines), `PlacedModelChipView`, `ShowOnWallBlockView`, `WallLocatorBlockView`, `PoiCardSheetView.TryGetViewer`, `IBlockHost` (3 implementors), `CardOnTheWall` data, `WorldRows` 4.9 rows; container: `WorldPanelAsk` (PanelAsk, IWorldPanel), `WorldPanel`, `PlaceWorldGroup.Open/ClosePanel`, `WallPanelView` (LineCell, LineKind, HeldShape, HoldGuide, Take), `WorldLayer.ReturnLaid`, `StandingFlow`; kit: `Helpers.Show` (Highlight = `TsShowFrame` on screen, `WallHighlightView` on the wall), `TsShowFrame`, `ShowFrameRule` (bar timing already in the kit), `TwoFingerPinch`, `TsScroll` (GlideTo, Reveal), `UiEffects.Driver`; `OnTapHost` (its ask); `AppScreensHost.InnerBack` order; guards `WorldOwnerGuardTests`, kit_lint §11/§12/§13/§14/§21.
Mockups opened: `wp1/tab__premium.jpg`, `wp2/sw1__premium.jpg`, `wp1/sw1__playful.jpg`, `u_ot1/wc_look_premium_light.png`; the On tap's Unity sheet `TestEvidence/rounds/U-CL-WALL-WORLD/ontap_world.jpg`. Today's card on the wall: `TileStories/TestEvidence/Card/CardFlow_tablet_{premium_light,playful_dark}.png` (19:35 today, CardFlowSceneTests) — enough, Unity not run.
Today (prints): panel placed by the solver, soft S line kind `string`, no entrance (appears at once), no edge-guide piece B (no photo + name handed: D5 not met), the marker sits under the Mini (line runs into the Mini). Card body cut at the frame's sides (facts touch the edge) = the card's look → U-CL-CARD-SHEET (Out), named only.
Owners missing from the pack: `PoiCardHost`, `CardFlowRule`, `StandingFlow`, `TsShowFrame`/`ShowFrameRule` (Components/Show), `TwoFingerPinch`, `ZoomPanRule` (Media), `WallPanelDemo`/`OnTapWorldDemo` (Wall/Dev), `ComponentGalleryHelpers` (Services/Dev): read on disk. Several sit outside Paths → Q1.
Unity: MCP answers (console read). `compile.py`: 0 errors in 25 projects (csproj stale on 17 deleted files; a Unity refresh fixes it).

## 1. What is world / own-kit code in the card today (all of it leaves)
- `CardOnWallView`: `WallPanelView.Make` (guard door, `Allowed` 1), `panel.LineCell/LineKind/HeldShape` writes, `Object.Destroy(panel.gameObject)`; reads no edge-guide photo/name; no entrance/exit.
- `CardShowMark` (C13, C5): `new TsShowFrame` (§21), bar drawn by hand + breath on `Every(16)`, halo placed on `Every(100)`, zoom ease (own cubic on `Every(16)`), own pointer pinch + Ctrl-wheel (drag), `track.ScrollTo` (§13).
- `PlacedModelChipView`, `ShowOnWallBlockView`, `WallLocatorBlockView` (C33): `new Button` ×5 (§11), the locator's own viewer-follow tick `Every(250)`.

## 2. Gaps found in the container (go in first, with their demo — §19b)
| # | Gap | Proof today |
|---|---|---|
| G1 | **D8 swap is not a swap via the ask door**: `Open(PanelAsk)` closes the open ask with `Close(false)` → `Gone` → `ClosePanel` destroys the panel (it still holds the old content) → a new panel is spawned → new side and line. Only the old raw `Open(cls, cell, content)` keeps the container (`Take`). | `PlaceWorldGroup.Open(PanelAsk)` lines 160-169 + `WorldPanel.Gone`; `OnTapWorldSceneTests` D8 case uses the raw door |
| G2 | `PanelAsk` has no line cell (card: `on_the_wall.line`) | `WorldPanelAsk.cs` |
| G3 | ‹ order: `ReturnLaid` closes **any** open ask before the page's `BackLast`, so the card's panel would be closed by the world, not by the app path (row 9 asks the app path) | `AppScreensHost.InnerBack`, `WorldLayer.ReturnLaid` l.553 |
| G4 | `WorldLayer.Standing` has no visitor position for a reader (only the lead piece's hints) | `StandingFlow` |
| G5 | Highlight on screen = corners only: no bar form, no follow of a moving target, no guide zoom, no pinch handover | `Helpers.Show`, `TsShowFrame` |

## 3. The main choice A: where the show mark's bar, follow and zoom go (C13)
| | What | Cost / risk |
|---|---|---|
| **A (rec.)** | Helpers grows the missing forms in `Ui/Components/Helpers/`: `HelperTarget.Form` = `corners` (today) · `bar` (new `HelperBar`: the 4 pt gold bar, fade + breath from `ShowFrameRule`, motion gate Cue → still) · `ring` (TsHalo Box placed by the helper); `HelperTarget.Follow` (an element) + `Clip` (a rect func) → the handle follows it (one kit tick, not the card's). Guide zoom = `HelperHandle.Zoom(picture, to, seconds)` driven by `UiEffects.Driver` (kit ease; Reduce motion = the fade), handover by `TwoFingerPinch` + Ctrl-wheel in the kit, reporting `(factor, at)` to the client; the client keeps the zoom maths (`ZoomPanRule`, Media, MD-530) and `ShowFrameRule.Factor`. `CardShowMark` becomes: pick the mark (bar / ring / corners / picture), one `Helpers.Show`, the zoom target, Clear (~416 → ~150 lines). Strip scroll → `TsScroll.Reveal` (horizontal: add to the kit if it is vertical only). | 2 new kit pieces in Helpers/, a demo row (1.2.7 Helpers: bar, ring, zoom) — demo file outside Paths (Q1); kit.md regenerated; HelpersOwnerTests + a Helpers census line |
| B | Only the corners go through Helpers; bar breath and zoom move onto `UiEffects.Driver` inside `CardShowMark` | smaller, but the card still draws a look element (the bar) and owns a follow tick: audit C13 says no own frame/breath/ease → does not close C13 |
| C | Everything into `TsShowFrame` (Components/Show) + move `ZoomPanRule` from Media into the kit | one part holds it all, but goes outside Paths twice and against MD-530 (zoom's owner is Media) |

## 4. Choice B: the visitor's position for the locator (C33 follow tick)
| | What | Note |
|---|---|---|
| **A (rec.)** | `StandingFlow.Viewer` (camera in the wall's frame, `Vector3?`, set every tick before the lead-piece work) + `event Action Walked` (fires when the visitor moved ≥ a step along/away from the wall, or appears/disappears; step = a named rule constant). `IBlockHost` gains `event Action ViewerMoved` (PoiCardSheetView forwards `WorldLayer.Of(session).Standing.Walked`; `TryGetViewer` reads `Standing.Viewer`). The block subscribes, no tick. | flat wall: no visitor position (§19 U-WC2-8c) → «You are here» hides on the flat wall (today it shows the camera's place) — Q4 |
| B | the block reads `Standing` directly | a block would know the world: no |

## 5. Steps (container first, then the card; each `exists:` / `none found:`)
1. **Red first**: `WorldOwnerGuardTests.Allowed` → `{}` (red: CardOnWallView 1); new `CardWorldLines` guard (Card/Runtime/OnWall: no `WallPanelView.Make/Spawn`, `.LineKind =`, `.LineCell =`, `.HeldShape =`, `Destroy(…panel…)`, `.HoldGuide(`) + kit_lint §14 mirror «world line in the card»; `CardFlowSceneTests` D8 swap case (On tap open → card «Wall» → same `WallPanelView` instance, same `State.Side`, same anchor, line kept, one panel) — red on G1. exists: `OnTapWorldSceneTests.OneCall_…_D8…`, `WallPanelSceneTests.OnePanelPerPlace…`.
2. **Container** (Panel/World; exists): `PanelAsk.LineCell` (G2); `PanelAsk.BackOwned` (default false; true = the client's page answers ‹, `ReturnLaid` skips it; G3); `Open(PanelAsk)` on a place whose panel is open: the old ask **hands over** (`WorldPanel.HandOver`: unhooks its tick/events, raises its `Closed` with `Swapped = true`, no leave, no destroy, marker kept if both choose it) and the panel `Take`s the new content: same anchor, side, line; the new entrance plays on the content only (G1). The old raw `Open(cls, cell, content)` and `WallPanelView.Make` lose their last client → deleted (their tests move to the ask door).
3. **Standing** (G4, choice B-A): `Viewer`, `Walked`; EditMode test of the step rule; PlayMode in `PoiCardSceneTests` (locator follows a moved stand-in pose, no `Every` in the block).
4. **Kit Helpers** (G5, choice A-A): `HelperBar`, `Form`, `Follow/Clip`, `Zoom` + pinch handover; `HelpersOwnerTests` (each form, Reduce motion still, follow under a scroll, zoom ease and fade, pinch hands over), census line; demo rows on the 1.2.7 Helpers page; `kit_catalog.py` regenerates kit.md.
5. **Client · card on the wall**: `CardOnWallView` keeps the frame/page/blocks/WallHost (content) and asks `WorldLayer.Of(session).Place(poiId).Open(new PanelAsk { Class = Panel, Cell = on_the_wall.world, LineCell = on_the_wall.line, Content, State = Inside, Line = "string", GuidePhoto/GuideName = the place's photo + name (D5 piece B), Enter = the style's role (Premium rise, Playful bounce_anchor, as On tap), BackOwned = true, ChoosesMarker = true })` → `IWorldPanel`; `Close(seen)` = the handle's. `PoiCardHost` hears `Closed` (not swapped) → flow to Mini (Q3). `OnTapHost.SortingOrder` loses its last reader → deleted (comment line in OnTapHost cleaned).
6. **Client · ‹** (row 9): the card's `PathPage.BackLast` at Tablet closes the panel (handle `Close(true)`) and goes where ‹ goes from the Mini (Q3); `AppPathSceneTests` case.
7. **Client · show mark** (C13, C5): `CardShowMark` per choice A-A; baseline lines 488 (ScrollTo) and 507 (TsShowFrame) go; no `Every(` left.
8. **Client · blocks** (C33): `PlacedModelChipView` → `TsChip` (words, link when another card) + `TsIconButton`/`TsButton` (Remove, label from kit.md «Labels by opt-in» if listed, else Q5); `ShowOnWallBlockView` → `TsButton` (main) + `TsChip` per neighbour; `WallLocatorBlockView` → `TsButton` neighbours (chevron inside the kit button), follow via `ViewerMoved`. Look of the blocks stays (U-CL-CARD-3 Out): only classes the kit part carries; card USS rules that styled the raw buttons go if dead. Baseline lines 440/444/462 go. Each touched file cleaned whole (icons by function, stale comments, header ≤ 3 lines).
9. **Editor + data**: 4.9 rows unchanged (`WorldRows` Card/Line/LineHide still write `card.json › card_settings.on_the_wall.{world,line}`; now read live each frame through the ask's funcs). Data shape kept; `CardContextBuilderTests` + an old-wall load case (missing `on_the_wall` → defaults). «Show blocks up to» (`D.card.onWall.imp`) has no Unity field today → Q6.
10. **Prints**: LivingRoom tablet, 4 looks × (open beside its place · D8 swap from On tap · edge guide 2 m and burst piece B · show highlight on a card block and a picture) → `card_world.jpg` beside `wp1/tab__*`, `sw1__*`, `u_ot1/wc_look_*`, the On tap sheet. First sheet within 45 min of the first build step.
11. **Docs**: `_world-container.md` §19b card row → done; `kit_use_audit.md` C13, C33 (+ C5 CardShowMark) → done; `kit.md` regenerated; BOARD line.
12. «ready for review» → reviewer → final run (only these): `WorldOwnerGuardTests`, `HelpersOwnerTests`, `CardFlowSceneTests`, `PoiCardSceneTests` (Ar, Visit), `AppPathSceneTests`, `OnTapWorldSceneTests`, `WallPanelSceneTests`, `ShowFrameSceneTests`, `EditorIndexTests`, `CardContextBuilderTests`, `BlockBindContextTests`, StandingFlow EditMode; `round_check U-CL-CARD-WORLD --compile`.

## 6. Dimensions
- **design**: from the kit/container: panel, line, entrance, edge guide B, show frame/bar/ring (Helpers), buttons/chips (kit); new kit pieces `HelperBar` + zoom in Helpers/ with demo rows; no look line in Card.
- **code**: done here: Panel/World (ask fields, hand-over, BackOwned), StandingFlow, Helpers/, Card (OnWall, Sheet/Screen CardShowMark + PoiCardHost, 3 block files, IBlockHost), OnTapHost (SortingOrder gone), guards.
- **editor**: from the existing rows: 4.9 «In the world», «Its line», «Under an open control» (no new row; Q6 for «Show blocks up to»).
- **data**: unchanged shape: `card.json › card_settings.on_the_wall.{world,line}`.
- **settings**: n/a: no visitor choice (`wall.pointers` hides the guide's chevron/glow as for On tap: container, already done).
- **navigation**: from the skeleton: card ‹ at Tablet through its `PathPage.BackLast` (container yields it: BackOwned); D8 swap keeps the place; another place closes it (container).

## 7. Acceptance (the round's table; proofs as named, + what each row adds)
| # | Dimension | Proof | Plan note |
|---|---|---|---|
| 1 | code | test: WorldOwnerGuardTests | Allowed = {}; + CardWorldLines planted-line case |
| 2 | code | test: CardFlowSceneTests | + D8 swap case: same view instance, side, anchor, line |
| 3 | code | run: python tools/kit_lint.py | lines 488, 507 removed; no `Every(` in CardShowMark |
| 4 | code | test: PoiCardSceneTests | chip/neighbours are kit parts; locator follows Walked; lines 440/444/462 removed |
| 5 | design | img: card_world.jpg | 4 looks × open / swap / edge guide / highlight |
| 6 | editor | test: EditorIndexTests | 4.9 world/line rows drive the panel (live cell read) |
| 7 | data | test: CardContextBuilderTests | + old wall without `on_the_wall` loads |
| 8 | settings | n/a: unchanged | |
| 9 | navigation | test: AppPathSceneTests | + ‹ at Tablet closes the panel through BackLast |

## 8. Questions (recommendation taken unless told)
- **Q1 Paths**: needed outside the round's Paths: `Wall/Dev/WallPanelDemo.cs` + `OnTapWorldDemo.cs` (the container's demo for the D8 hand-over, «container and its demo first»), `Services/Dev/ComponentGallery/ComponentGalleryHelpers.cs` (Helpers demo rows), `Services/Runtime/Ui/Components/Page/TsScroll.cs` (only if Reveal is vertical-only), `Card/../Ar.uss|Visit.uss|PoiCard.uss` are inside Card/* (fine), `PoiEditor/Tests/EditMode/LiveSyncFieldMatrixTests.cs` (its exemption «on_the_wall: no running reader until WC W7» becomes false). **Rec.: add these 4 paths.**
- **Q2 Choice A (show mark)**: **rec. A** (Helpers forms + kit zoom glide/pinch; zoom maths stays Media's).
- **Q3 ‹ and the panel closed from the world** (Tablet): rec. ‹ closes the panel and the card goes to the Mini (Tablet = Mini + wall, CardFlowRule: the wall goes, the Mini stays); a close from the container (another place opens, Lost) does the same. Alternative: ‹ closes the whole card.
- **Q4 Flat wall «You are here»**: through Standing it hides on the flat wall (no visitor position, §19). **Rec.: accept.**
- **Q5 Chip/neighbour words**: the chip's «Remove» and the neighbour titles are content words (place names / an action word); if kit.md «Labels by opt-in» does not list the chip's Remove, rec. an icon button (TsIcons.Close-by-function «remove») with the word as tooltip.
- **Q6 «Show blocks up to»** (4.9, `D.card.onWall.imp`): decided in the Lab, no Unity field or drawer. Rec.: out of this round (adds a data key; round says keep the shape) → U-CL-CARD-3 or its own S round; row 6 proves the three world rows.
- **Q7 Entrance**: the decided flight sheet → wall (WP-62, `sw0-2`) needs a screen origin in `PanelAsk` (`From` rect); rec. this round uses the style's role (as On tap) and the flight is a later container line, named in §19b.
