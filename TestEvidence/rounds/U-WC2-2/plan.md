# U-WC2-2 · placing: one aids sequence + each place state's look (L) · PLAN
Base 5e0bd4c · stage plan (no code, no Unity compile) · `ctx.py --round U-WC2-2 --verify` = fresh.
Read: worker packet; round file; `context.md` (L0, rules, L1 Wall/Media/PoiEditor/TestKit, kit card, «Regras de todos os ecrãs»); `_world-container.md` §12, §13, §17, §18, §19 row 3, §20, §20b; REPLAN plan §1-§3 + §5; kit.md «World container».
Prints opened: STUDY sheet (s1a-s1f, s2a-s2f, s2b ×4 looks), STUDY2 sheet (b1_one ×4, b1_two, b3_soft/solid/beads/today), `wc2/s2b_target_pl`, `wc2/s2e_snapped`, `wc2b/b1_two`, `wc2b/b3_soft`, U-WC2-1 `states.jpg` (today's Unity).
«ver aqui»: s2b = the dashed gold target outline on the spot (structure only); b3_soft = the arrow is a soft gold ribbon from piece to spot (not the dotted line of b3_today); b1_one/b1_two = piece pressed to the side nearest the spot + phone disc + chevron glued to the piece's edge, one per piece; s2e = Show frame corners on the snapped piece.
Owners missing from the pack: none. Code read: `Wall/Runtime/{Panel,Rules}/World/*`, `ChosenPlaceGuide`, `WorldStatesDemo`, `WorldRows` (1.2.8), `WorldData.cs`, `MediaKinds.MediaWorld`, `MediaRecordRows` (5.1), `TsShowFrame`, `TsComet`, `EdgeIndicatorView`, `TsHalo`, `CelebrateEffect`, `UiCueRecords`/`UiCueService`, `AppSettings`, `WallRegistrations`, `WorldOwnerGuardTests`, `WorldLayerHoldSceneTests`.

## 0. Searches (worker §3)
`ctx.py --find` in 2 wordings + grep: «snap piece to its place» / «snap» · «overlap of a piece with its spot» / «overlap» · «edge chevron icon off screen» / «chevron» · «dashed outline target» / «dashed» · «drag a piece on the wall» / «drag» · «celebrate on snap» / «celebrate» · «placing»; grep `SnapAidRule|PlacingAids|WorldMediaRule|PictureQuadContent|snap_overlap|Snapped`.
- No client-side placing/snapping exists (Media, AppShell, Guide: 0 hits). `Card/Runtime/ArPlacement` places a 3D model (card's AR) — the 3D client round's, untouched here.
- `wall.hints` + `wall.pointers` are already declared (`WallRegistrations`, keys.md rows 35/40, reader «later»). Cue `snapped` (sound success + haptic reward) already in `UiCueRecords`. `app/world.json` has no file on disk (defaults); `WorldDocument` has no `placing`.

## 1. Pieces (per piece: exists/none · kit option · owner per dimension)

| # | Piece | Exists / none found | Design (kit part · option · token) | Code (folder) |
|---|---|---|---|---|
| P1 | One overlap rule | none found (snap, overlap, «snap piece…»); area: exists `WallShapeRule.Area` (reuse); rect overlap `DemoHandRule.Overlap` is axis-aligned only | — | + `SnapAidRule` in `Wall/Runtime/Rules/World` (pure): `Overlap(piece, spot)` = area(piece ∩ spot) / area(spot), convex clip on the wall plane (cm); `Step(...)` → Guide · Target · Snapped; `Snaps(overlap, aids)` = overlap ≥ `aids.SnapOverlap` |
| P2 | The aids mask | none found | — | + `PlacingAids` (record, `Rules/World`): `{outline, arrow, edge, snapOverlap, celebrate}`; `Visit` (all on, 0.10 from data) · `Game(level)` (outline/arrow off, value raised); `wall.hints` off → outline + arrow off, `wall.pointers` off → edge off (AppSettings) |
| P3 | Verb of a media | `WorldVerb` exists (`WorldBudgetRule`); `MediaWorldVerbs` exists (Data) | — | + `WorldMediaRule` (pure, `Rules/World`): `MediaWorld` → Snap (fit + `w:`) · Float (no `w:`, MD-250: no aids) · Pass · Overlay |
| P4 | The piece on the wall | none found (a laid picture) | the picture itself; no surface | + `PictureQuadContent` (`Panel/World`): a textured quad (not a UIDocument; REPLAN risk 4) + `WorldPiece` handle (sequence, drag, `Snapped` event). Option table §2 Q-A |
| P5 | `group.Lay` | `PlaceWorldGroup` exists (Open, Enter) | — | extend `PlaceWorldGroup.Lay(WorldItem, PlacingAids, origin) → WorldPiece`; `WorldLayer.Admit` for the budget; `Hold()` while the visitor carries it; group enters Placing → Rest/Inside on snap |
| P6 | Target outline | exists: `TsShowFrame` (looks show, scan) driven by `ChosenPlaceGuide` on a `w:` | **option** `TsShowFrame.Look = "target"`: full dashed outline, gold `--ts-wall-mark`, dash `--ts-line-dash` (both exist) | kit `Services/Runtime/Ui/Components/Show`; `ChosenPlaceGuide` gets the look from the step |
| P7 | Arrow (only when carried) | exists: `TsComet` (trail) | **option** `TsComet.Ribbon`: the whole path drawn still, alpha token **+ `--ts-comet-ribbon-alpha` 0.6** (valores.md, the one new token; the 60 % is decided §20b); path = `WorldLineRule` S piece → spot | kit `Ui/Effects/Comet` |
| P8 | Off-screen: piece at nearest side + phone chevron + glow + pulse | exists: `EdgeIndicatorView` (chevron, plate, glow, blink) + `EdgeGuideRule.Exit` (side) ; icon `phone` exists in `UiIcons` | **options** `EdgeIndicatorView.Icon` (key → a `TsIcon` in the existing plate) · `Anchor` (a rect: glued to that rect's edge instead of the screen's); glow + blink unchanged (`UiMotion.Of` gate) | kit `Ui/Components/Edge`; rest rect = + `SnapAidRule.Rest(side, pieceSize, band)`; one indicator per piece |
| P9 | Snapped → frame + cue + haptic + celebrate | exist: `TsShowFrame` show look, `UiCueService.Play("snapped")` (reads `sound.cues`, `sound.vibration`), `CelebrateEffect.Play` (motion gate) | none | `WorldPiece.Snap()` calls the three; the Premium seal is the written gold exception |
| P10 | 7 states look different | `PlaceGroupRule` + `PlaceView` exist; today applied by hand in `WorldStatesDemo` | existing parts only: marker chosen/give-way, `ChosenPlaceGuide` (target vs show), panel dock, held `TsHalo` (existing `Strength`/`Thin`/`BandWidth` only) | + `PlaceWorldGroup.Apply(PlaceView)` = the one applier; `WorldStatesDemo` only calls `Enter` (and lays a piece) |
| P11 | Held glow visible on the light card | exists: `WallPanelView.SetHeld` → `TsHalo` (CTA halo) | TsHalo's existing options, chosen by measuring ≥ 3:1 against the card in 4 looks; none reaches → question (a TsHalo option is outside the round's list) | `Wall/Runtime/Panel/World/WallPanelView.cs` |
| P12 | Placing corners don't cover the card | exists (the bug: in Placing the card stays at the spot, `show` corners on it) | Placing: Page = Dock (the card leaves the spot) + Region = `target` look | `PlaceWorldGroup.Apply` |
| P13 | Holds dropped on leaving | `WorldLayer.OnDestroy` → `g.Leave()` exists; no reset when the wall unloads/re-spawns | — | `WorldLayer`: on the session's leave/re-spawn every group → Rest, `_holds = 0` |
| P14 | Inert: clusters, show targets, hold in hold | code exists (`MarkerClusterSelectable`, `WallShowTargets`, `Hold` counted); tests missing | — | tests only (P-tests) |

Editor · data · settings · navigation:
- **Editor 1.2.8 › Placing hints** (none found; group added beside Place states): «Snap from (overlap)» 5-95 % step 5, empty = 10 %; «The sequence» read-only line (leaves the dock → flies → outline + arrow when carried → snap → celebrate; who switches what: games); ▶ opens the placing demo (Play only, like Place states). **2.5** gets the same row, empty = the app's. Owner `Wall/Editor/WorldRows.cs` + `PoiEditor/EditorIndex.json` (see Q-1).
- **Editor 5.1 › In the world › «Its place on the wall»**: none found (no `w:` picker in the Editor); a popup of the wall's places and zones by name (names, not ids) writing `world.w = "w:<id>"`, shown when the verb is «Fits a place»; empty = none (Float). Owner `Media/Editor/MediaRecordRows.cs` (see Q-1).
- **Data**: `WorldDocument.placing {snap_overlap}` (so `world.json` overrides with the same shape; `AppWorldDocument` inherits); resolved app → wall in `WorldClassResolver` (exists, beside `GuideOf`). No file written unless authored.
- **Settings**: `wall.hints`, `wall.pointers` exist; set their `reader` to `PlacingAids` / `EdgeIndicator (placing)`; read through `AppSettings.Service`; `motion.reduce` via `UiMotion.Of`, `sound.*` via `UiCueService`. keys.md regenerates (Q-1).
- **Navigation**: placing is a state of the item page (no path row); ‹ while placing = `WorldPiece.Back()` → piece flies back to its origin (dock), group → Inside/Rest, hold released. No client changes this round, so the ‹ is proved on the demo through `PathPage.BackInside`'s seam only when a client exists (U-MD10); here: `Back()` unit-tested.
- **«Regras» recipe** — 1 skeleton: n/a (no page; the container is the skeleton) · 2 pieces: do kit (3 options, P6-P8) · 3 look: tokens only (1 new token) · 4 world: feito aqui (`group.Lay`) · 5 settings: do registo · 6 Editor/data: feito aqui · 7 proof: prints 4 looks + guards.

## 2. Options (L sheet)

**Q-A · The piece's body** — (a) **a textured quad + `WorldPiece` MonoBehaviour in `Panel/World`** ✔ (cheap on tablets, no UIDocument per piece, budget-friendly; drag = ray onto the wall plane) · (b) a `WallPanelView` with a `UiDocumentContent` image (reuses gestures, but a UIDocument per piece; REPLAN risk 4) · (c) a screen-space image moved over the camera (no: a position outside the container, kit_lint §14).

**Q-B · Where the overlap is measured** — (a) **on the wall plane in cm** (piece quad ray-cast onto the wall, the `w:` box from the wall's data) ✔ the same number at any distance; the Editor % means one thing · (b) on the screen in pt (projected quads; changes with perspective and distance) · (c) the centre's distance + angle (the old magnet; §20 replaced it).

**Q-C · Who runs the sequence** — (a) **`WorldPiece` steps it, every decision in `SnapAidRule`** ✔ (one piece = one handle; the group only routes, REPLAN risk 5) · (b) `PlaceWorldGroup` steps all its pieces (grows into a god class) · (c) `ChosenPlaceGuide` (it guides a place, not a piece).

**Q-D · The flight in this round** — U-WC2-4 owns `WorldFlyRule` (300/400/450 ms). Rec: here a plain move over `UiMotion.Of(..., the existing «move» kind)` (Reduce Motion = appears), replaced by `WorldFlyRule` in U-WC2-4; no timing tests here.

## 3. Build order (after the go)
1. Rules (EditMode first): `SnapAidRule`, `PlacingAids`, `WorldMediaRule`, `placing` data + resolver → `SnapAidRuleTests`.
2. Kit options: `TsShowFrame` target, `TsComet` Ribbon (+ token in valores.md → ThemeTableImport), `EdgeIndicatorView` Icon/Anchor → `kit_catalog.py`, kit.md; first sheet (V12Page demo, 4 looks) within 45 min.
3. Container: `PictureQuadContent`, `WorldPiece`, `PlaceWorldGroup.Lay` + `Apply(PlaceView)`, `WorldLayer` leave reset; `WorldStatesDemo` → `Enter` only + a placing demo in `Wall/Dev`.
4. Editor rows 1.2.8/2.5/5.1 → `PlacingHintsEditorTests`.
5. PlayMode: `WorldPlacingSceneTests` (real drag) + inert tests in `WorldLayerHoldSceneTests`; prints `states.jpg`, `offscreen.jpg`.
6. `round_check.py U-WC2-2 --compile`.

## 4. Acceptance (the round's 6 rows, proofs made concrete)
| # | Dimension | Acceptance | Proof | Expected |
|---|---|---|---|---|
| 1 | code | one overlap rule: 10 % snaps, 9 % not (and 50/49, 90/89 for game values); a perspective quad half on the spot = 0.5; `PlacingAids.Game` hides outline/arrow and raises the value; `wall.hints` off hides outline/arrow, `wall.pointers` off hides the edge; no `w:` = Float, no aids | test: `Wall/Tests/EditMode/SnapAidRuleTests` → `TestEvidence/rounds/U-WC2-2/editmode.xml` | green |
| 2 | code | real drag (Input System touchscreen, flat LivingRoom wall) of a laid piece onto its spot → `Snapped` once: `show` corners on the spot + cue `snapped` (with haptic) + celebrate layer; the drop ends with the first corner OUTSIDE the spot at ~40 % overlap, so a planted «first corner inside» break goes red (run once planted, xml kept as `planted.xml`); while carried the wall is inert (marker, cluster, show target taps do nothing), a hold inside a hold stays inert until both go, leaving the wall drops every hold | test: `Wall/Tests/PlayMode/WorldPlacingSceneTests` + `WorldLayerHoldSceneTests` → `playmode.xml`, `planted.xml` | green; planted red |
| 3 | design | the 7 states differ through `Apply(PlaceView)` (Lost: piece floats, no corners; Handling: held glow ≥ 3:1 on the light card; Inside: others dimmed, Azu beside the piece); Placing: card in the dock, target outline not over a card | img: `TestEvidence/rounds/U-WC2-2/states.jpg` (7 states × Premium light + a 4-look row of Handling and Placing) | 4 looks, each state readable |
| 4 | design | spot off screen → piece pressed to the nearest side + phone chevron glued to the piece + edge glow (pulse in the 2-frame strip); 2 pieces → each chevron at its own piece; spot on screen + carried → target + ribbon | img: `TestEvidence/rounds/U-WC2-2/offscreen.jpg` (4 looks) | 4 looks |
| 5 | editor | 1.2.8 › Placing hints: overlap % edits `app/world.json` (one Undo), the read-only line, ▶ greyed until Play then opens the placing demo; 2.5 same row empty = app; 5.1 «Its place on the wall» lists places by name and writes `w:<id>` | test: `Wall/Tests/EditMode/PlacingHintsEditorTests` (real click per row type) → `editmode.xml` | green |
| 6 | data | `placing.snap_overlap` read app → wall override (same shape, round-trip); keys `wall.hints`/`wall.pointers` declared with their readers | run: `python tools/settings_lint.py` + the data case in `SnapAidRuleTests` | 0 problems |

## 5. Questions (recommendation taken until you say)
- **Q-1 · Paths.** The round's Paths miss three files this plan must touch: `TileStories/Assets/Framework/PoiEditor/EditorIndex.json` (the Paths name `PoiEditor/Resources/**`, which does not exist), `TileStories/Assets/Framework/Media/Editor/MediaRecordRows.cs` (the 5.1 row), `proj_guides/domains/settings/keys.md` (regenerated when the readers change). Rec: add all three.
- **Q-2 · Demo stage.** Pack says «▶ to the Panorama demo stage»; U-WC2-1 built its states demo on the LivingRoom flat wall (`WorldStatesDemo`). Rec: same stage as U-WC2-1 (one demo seam); Panorama when a stage there exists.
- **Q-3 · `Pair` option on `EdgeIndicatorView`.** Its only user is U-WC2-5 (the person chevron). Rec: build `Icon` + `Anchor` now, `Pair` in U-WC2-5 («Variante sem uso sai», AT-261).
- **Q-4 · «In place» pill** in `s2e_snapped` is not in the Goal (frame + cue + haptic + celebrate). Rec: not this round (a `TsNotice` + a Terms word, with U-WC2-3's question).
- **Q-5 · Held glow.** If no existing `TsHalo` option reaches 3:1 on the light card, a `TsHalo` option is needed (not in the round's option list). Rec: I measure first; if short, I add the smallest option (`Strength` above 1 is already allowed — likely enough) and name it in the report.
- **Q-6 · One new token** `--ts-comet-ribbon-alpha` = 0.6 in 4 looks (decided value, not a look pick). Rec: yes; U-WC2-7 may tune it.

## 6. Not verified / risks
- Real AR: drag and off-screen proved on the flat wall with a scripted camera; device check in the next session.
- `--ts-line-dash` is today the leader line's dash; if it reads wrong on a 2D frame, U-WC2-7 splits it.
- Budget: `Lay` Snap counts 1 at once; a second Snap sends the older back (exists, `WorldBudgetRule`) — covered by the existing budget test, not re-proved.
