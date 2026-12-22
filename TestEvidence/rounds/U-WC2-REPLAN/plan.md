# U-WC2-REPLAN · the world container v2 build plan (6 dimensions, kit first)
Base 418bcf1 · plan only (no Unity, no code) · input `_world-container.md` §11–§20b, `_media.md` §6/§14–§17, `_navbar.md` §3, `settings/keys.md`, `app-tab/kit.md`.
Nodes read: L0 (context.md), kit.md (all levels), `_app-tab.md` U-KIT-PAGE/U-KIT-ITEM rows and «Esqueleto novo de página», code: `Wall/Runtime/{Panel,Rules,Lines}/World`, `Rules/Session`, `Services/Runtime/Ui/{Screens,Effects,Components/Edge,Show,Icons}`, `Services/Runtime/Navigation/PagePlace*`, `AppShell/Runtime/AppMediaHost.cs`, `ArPopHost.cs`, `Media/Runtime/{Data/MediaKinds,Show,Page}`, `Wall/Runtime/Data/WorldData.cs`, `EditorIndex.json` (0.5, 1.2.8, 2.5, 3.1.3, 3.3.x, 5.1).
Owners missing from the pack: none (the pack named 0 owners; every owner below was found on disk or is marked «+ new»).

**The rule this plan enforces (§20b, his order of 22 Dec):** every behaviour is built now with the kit parts and tokens that exist; a look detail is never chosen here, only in U-WC2-7's Unity option sheets. A client never places, projects, flies or guides anything itself: it makes one call into the container and hands data.

## 1. Kit map (every visible piece)
Default = an existing part + its tokens. «option» = a new option on an existing part (same level, no new class). «kit novo» = none here.

| Piece | Uses (exists) | Change | Why no new part |
|---|---|---|---|
| Target outline (the spot, dashed gold) | `TsShowFrame` (L4), token `--ts-wall-mark`; quad from `WorldShowFrameRule.Project` | option: `Look = "target"` (a full dashed outline beside `show`/`scan`) | same frame, same gold, same projection; only the stroke differs |
| Snapped flash + corners | `TsShowFrame` `show` look | none | DC-173/214 corners already |
| Arrow (gold ribbon, soft, «3D», ~60 %, only when the visitor carries the piece) | `TsComet` (L4: gold head + fading tail along a path), path = `WorldLineRule` S from piece to spot | option: a still `Ribbon` mode (whole path drawn, alpha token `--ts-comet-ribbon-alpha`) | a gold head on a soft path IS the comet; 3 clients (visit drag, Games, Compose) |
| Edge chevron + icon (phone «turn here», person «walk here»), two in a row, glued to the piece's edge | `EdgeIndicatorView` (L4) + `EdgeGuideRule`; icons `TsIcon` keys `phone`, `user` (a `walk` glyph → U-WC2-7 if wanted); icon disc = `TsIconButton` Kind main/CTA | options: `Icon` (key), `Pair` (two plates in a row), `Anchor` (a rect: the piece's edge instead of the screen's) | the chevron, plate, glow and blink are this part's (AT-41..43); 3 users already (pointers, B, chosen place) |
| Pulse | the indicator's own blink (`EdgeGuideRule.BlinkS`, `BlinkLow`), gated by `UiMotion.Of` | none | Reduce Motion = steady |
| Edge glow | `EdgeIndicatorView` glow, tokens `--ts-edge-glow-*` | none | AT-43 |
| Pill / short label («Step back», «Walk this way») | `TsNotice` (L4) Kind toast, `Compact`, `Look` disc/edge/tile (look chosen in U-WC2-7) | none | §14 already names it |
| Wall-lost question («We lost the wall.» …) | `TsNotice` Kind system + `TsButtonStack` of 2 `TsButton` (tonal «See it on screen», main «Continue on the wall»), each `Icon`; host `ArPopHost` | kit.md «Labels by opt-in»: one hand-kept row for this question (words + icons decided §20b) | buttons with words need the opt-in row |
| Command bar under the piece | `TsCommandRows` (L4) | option: `Form = World` + pure `CommandRowsWidthRule` in Services (width = piece's, ≥ the finger minimum, ≤ 90 % screen; base off screen → up inside the piece) | the item page's own bar; same commands in the same places |
| Dock (the description panel in the world) | `TsSheet` dock (today in `AppMediaHost`) → the item skeleton's text panel (`TsTextPanel`, 2 magnets) after U-KIT-ITEM | none here | U-KIT-ITEM owns it |
| 3D ring (a model floats over it) | `WorldLineView` (Wall, LineRenderer) + line class tokens | + `WorldLineRule.Ring` (closed ellipse on the wall's plane) | world drawing, one client (3D) → no kit part |
| Flight trail | `TsComet` (trail mode, exists) over the projected rect | none | — |
| «On the wall» chip / switch | `TsIconButton` on-the-wall glyph (CTA, AT-124) for Screen‖Wall; `TsBadge` Form `wall` for a tag | none | exist |
| Seal / sparks (Premium gold, Playful confetti) | `CelebrateEffect` (role `celebrate`) over the projected rect; `success_sound`, `success_haptic` | none | MD-144/305; gold exception written |
| Inert wall (marker look) | none visible (Q3 rec.: same look, only no touch); if dimmed: a Wall marker alpha token | — | decided in U-WC2-7 |
| Full background | (a) offline: `TsBackdrop` with the item's own picture blurred (MD-321) · (b) live: `TsScreen` with its ground off over the camera | maybe `TsScreen` form option `See-through` | U-KIT-ITEM / U-WC2-7 |

## 2. Skeleton map (what clients call)
| Skeleton | Owner (code) | Does for every client |
|---|---|---|
| `WorldLayer` (exists) | `Wall/Runtime/Panel/World` | one pass a frame, band, levels app/wall; + `Hold()` (inert wall, counted) + `WorldBudgetRule` (1 Snap, 1 Overlay, 3 Float, 1 Pass) + `Place(poiId)` |
| `PlaceWorldGroup` + `PlaceGroupRule` (+ new) | same folder | one per place; the 6 states (§12); D8 «one panel per place» moves here from `WallPanelView`; children: identity, On tap, page pieces, laid media, Azu spot |
| `group.Open(IWallPanelContent, origin)` | same | a panel piece (On tap, card on the wall): side, line, turn, gestures, edge guide |
| `group.Lay(WorldItem, PlacingAids, origin) → WorldPiece` (+ new) | same + `Rules/World` | verb by `WorldMediaRule` (Snap/Float/Pass/Overlay), flight `WorldFlyRule`, aids `SnapAidRule` (one overlap rule), edge + standing chevrons, `Snapped` event (frame + cue + haptic + `CelebrateEffect`), budget, `Hold` while carried |
| The item skeleton in `PagePlace.World` (U-KIT-ITEM, kit L5) | `Services/Runtime/Ui/Screens` (kit) through an `IWorldStage` the root hands it | composes `PathPage` (one `Open(address, kind, origin)`), the dock, the command bar; in World it asks the stage to `Lay` its item. Full = a state (`BackInside`) |
| `WallViewRule` + `OffWallFlow` (+ new) | `Rules/Session` + Wall | applies to every group; nobody else reads tracking loss |

Services cannot see Wall: the kit skeleton gets an `IWorldStage` interface (Services) that `WorldLayer` implements and the composition root (AppShell) hands in — the same way `PagePlaceRule` and `IScreenRouter` work today.

**Per client — the one call and its switches:**
| Client | The one call | Switches |
|---|---|---|
| Media (item page, gallery) | item skeleton `Open(m:<id>, kind, origin)` with `Place` from `media.place` | none (aids default on) |
| Media printer (About/Card text) | `WorldPrintRule` through `group.Lay` per picture, from the skeleton's scroll | budget ≤ 3 Float |
| On tap | `group.Open(OnTapView, marker)` | — |
| Card on the wall (tablet) | `group.Open(CardOnWallView, button)`; D8 swap in the same container | — |
| Guide / Azu | `group.Azu(spot)` (today `WorldLayer.Azu`); a guide link to a picture with a Media record → Media's item page call above, Screen or Wall by `media.place` (decided e8c4cfb) | — |
| 3D | item skeleton (kind 3d) → `Lay` with `Object3DContent`, verb Float, ring | aids: no outline/arrow (Float) |
| Games («Put it in place») | `group.Lay(item, PlacingAids.Game(level), origin)` | `snapOverlap` from `games/<id>.json › aids` (easy ~50 %, hard ~90 %); `outline`/`arrow`/`edge` off by level |
| Compose (Album, later) | `group.Lay(item, PlacingAids{…})` | as Games |
| Find results | opens the On tap (OT-67) → On tap's call | — |

**Guards so no client builds its own (U-WC2-1):** (1) an architecture test: outside `Wall/Runtime/{Panel,Rules,Lines}/World` and the allowlisted hosts (`AppScreensHost`'s panel settings), no `PanelRenderMode.WorldSpace`, no `new WallPanelView`, no `WorldShowFrameRule.Project`; (2) `kit_catalog.py` gains a generated «World container» section (`PlaceWorldGroup`, `WorldLayer`, `IWorldStage`, `PlacingAids`) so builders find it in kit.md.

**Where the client entry lives (3 WHERE × 3 HOW, short):** WHERE — (a) Wall `PlaceWorldGroup` + Services `IWorldStage` interface ✔ (lowest owner that sees the wall, kit sees only the interface); (b) all in Services (cannot: needs AR pose, markers); (c) an AppShell host (a 3rd owner of the same logic). HOW — (a) calls with a returned `WorldPiece` handle + `Snapped` event ✔; (b) a registry clients fill; (c) events only. Chosen (a)+(a): one call, one handle, rules pure.

## 3. Rounds in order (6 dimensions each; ≤ 6 acceptance rows)
Navigation rule for all: only the item page is a line of the path (`PathPage`); Screen‖Wall, Full, placing, the question and the On tap are states inside it or outside the path. Back = `PathPage.BackInside` first (leave the inner state), then leave the page; leaving flies pieces back to their dock (`CloseToOrigin`).

**U-WC2-1 · hierarchy + guards** (M; depends on STUDY ✓)
- design: no new look; demo = the Panorama dev stage (`IWallDemoStages`, `WallDemoHost`), one scene per state.
- code: `PlaceWorldGroup`, `PlaceGroupRule` (pure), `WorldLayer.Hold/Place`, `WorldBudgetRule`, D8 moved; `IWorldStage` (Services); architecture guard; kit_catalog «World container» section.
- Editor: 1.2.8 › Place states (read-only) · At once (budget, read-only) · ▶ opens the demo scene.
- data: none new. settings: none. nav: On tap = not a path line; Back closes it.
- Acceptance: state table (EditMode, 7 states) · inert = real tap on a marker does nothing while held (PlayMode) · budget oldest returns · `WallPanelSceneTests`/`OnTapSceneTests` green · guard red on a planted `WorldSpace` in Media · print of the demo scene.

**U-WC2-2 · placing (aids as one sequence)** (L: new options on 3 kit parts)
- design: `TsShowFrame` look `target`; `TsComet` Ribbon; `EdgeIndicatorView` Icon/Pair/Anchor (phone); `CelebrateEffect`; tokens only.
- code: `SnapAidRule` (one overlap rule), `WorldMediaRule`, `PictureQuadContent`, `group.Lay`, `PlacingAids`, `Snapped` → frame + cue + haptic + celebrate; piece slides to the side nearest an off-screen spot (`EdgeGuideRule`).
- Editor: 1.2.8 › Placing hints (snap overlap %, aids on by default) + ▶; 5.1 › In the world: «Its place on the wall» picks `w:` (3 points come in -6).
- data: `app/world.json › placing {snap_overlap}` (wall override same shape); `MediaWorld` reads `w:`. settings: `wall.hints` (outline, arrow), `wall.pointers` (edge), `motion.reduce`, `sound.cues`, `sound.vibration`.
- nav: placing is a state of the item page; Back = piece back to the dock.
- Acceptance: overlap 10 % snaps, 9 % not (EditMode) · mask: Games mask hides outline/arrow · real drag snaps (PlayMode) · planted break «first corner» seen red · off-screen spot → piece at the right side + phone chevron · prints 4 looks (existing tokens).

**U-WC2-3 · wall view** (M; dep. 2)
- design: `TsNotice` + `TsButtonStack` with icons; kit.md opt-in row.
- code: `WallViewRule` (no fade when looking away; question only on real loss), `OffWallFlow`, the question in `ArPopHost`, relocalising (Snap shows as Float 300 ms).
- Editor: 1.2.8 › Off the wall + ▶; 8.2 Terms: the 2 sentences + 2 button words.
- data: `app/world.json › off_wall`; session `off_wall.continued[place]`. settings: reads `motion.reduce`. nav: «See it on screen» = `PagePlaceRule.Toggle` (same path line); Back = closes the question, stays on the wall.
- Acceptance: looking away fades nothing · real loss → question once per place · waits for Azu's sentence · never jumps by itself · prints 4 looks.

**U-WC2-4 · flight, printer, command bar** (M; dep. 2)
- design: `TsComet` trail; `TsCommandRows` Form World.
- code: `WorldFlyRule`, `WorldPrintRule`, `CommandRowsWidthRule`; Float pieces stay while the dock reads them, stay put when it closes.
- Editor: 1.2.8 › Flight + ▶. data: `app/world.json › fly`. settings: `motion.reduce` (appear in place). nav: scrolling back returns a picture; leaving the page flies all back.
- Acceptance: 300/400/450 ms + Reduce Motion · ≤ 3 Float · scroll back returns · bar width min/90 %/inside the piece (EditMode) · 3-frame strip print.

**U-WC2-5 · visitor position** (M; dep. 1, U-SET1 ✓)
- design: `EdgeIndicatorView` Icon `user` + Pair with the phone chevron; `TsNotice` compact pill.
- code: `StandingRule` (distance by screen fraction f = 50 %, 40–60 %; hysteresis 0.2 m, 1.5 s), safe spots.
- Editor: 3.1.3 Standing (safe spots, Too close, show spot) + ▶; 1.2.8 › Visitor position (f). data: `wall.json › standing {spots, too_close_m, show_spot}`; `MediaWorld.stand_m`. settings: `wall.hints`. nav: none.
- Acceptance: 4 m auto → ~6 m for the Lisbon example · hysteresis · one pill at a time, never over Azu · both chevrons on the same side, not overlapping · prints.

**U-WC2-6 · Editor** (M; dep. 2, 5)
- code: `WorldMatchRule` (pure: 3 point pairs → position, rotation, scale; 4th = error in cm), the same for picture and 3D; See-through offline crops the wall photo by it.
- Editor: 5.1 › In the world: «Match 3 points», «Best seen from» (Auto ≈ grey / own) + «Stand here»; 0.5 Handles (corners, model anchor, standing spots; one drag = one Undo); 9 Publish warnings.
- data: `MediaWorld.match[3] {item, wall}`, `MediaModel.match[3]`. settings/nav: n/a.
- Acceptance: one real click per row kind · drag = one Undo · 3 pairs reproduce a known transform (EditMode) · prints.

**U-WC2-7 · skin** (M; dep. 1–6): Unity option sheets on the App tab demo pages only (V12Page / the dev stage): chevron + icon look (CTA disc, thicker chevron, no black base), outline, ribbon, pill, question, inert look, Full background, 3D ring. Acceptance: one sheet mockup | Unity × 4 looks per piece; the picks written to tokens; `round_check` green.

**Clients (their domains, after 1–6):** U-KIT-ITEM (kit, prerequisite) → U-MD10 (item page in the world) → U-MD11 (printer, links) · On tap and card onto `group.Open` · Azu (Guide) · 3D · later Games, Compose.

## 4. Open design details (for U-WC2-7 only)
Chevron + icon plate (CTA gold disc vs glass; chevron weight; no dark base) · a `walk` glyph or `user` · pulse period/low · edge glow strength · target outline dash and width · ribbon width, alpha, «3D» shading · pill `TsNotice` look (disc/edge/tile) and how often the short label shows · question panel layout · inert markers same vs dimmed (Q3) · Full background (a)/(b) visuals · flight trail on/length · 3D ring look · Playful seal/confetti size in the world.

## 5. Risks
1. U-KIT-ITEM is not built: every Media client waits on it → run it beside U-WC2-2/3 (another builder), not after.
2. «Wall really lost» needs Immersal's state; `ArSessionRule` may only give tracking loss → a spike in U-WC2-3 on the device; until then a simulated state on the dev stage.
3. AR in tests: PlayMode cannot move a real phone → every rule pure + the Panorama dev stage with a scripted pose; device check in the next session.
4. Tablet cost: world UIDocuments ≤ 2 (panel + dock) plus laid pieces as quads, not documents; budget caps them.
5. `WorldLayer` growing into a god class → it only routes; state per place in `PlaceWorldGroup`, every decision in a `*Rule`.

## Questions (recommendation taken)
- Q-a · Standing spots: `_world-container.md` §18 says `wall.json › standing`, the code comment in `ZoneData.cs` says `places.the-wall.standing`. Rec. §18 (newer, 22 Dec); fix the comment in U-WC2-5.
- Q-b · `_media.md` §16 data `app/world.json › snap.visit.area` vs §20 `placing.snap_overlap`: §20 wins (newer); Media §16 to be updated by its lead.
- Q-c · The world container's entry points in kit.md (generated section) — rec. yes, so the next skeleton is found, not rebuilt.
- Q-d · Lab: no Lab mirror for WC2 (§20b «no more Lab mockups to pick pixels»); the 50 % Lab catch-up is a separate round.
