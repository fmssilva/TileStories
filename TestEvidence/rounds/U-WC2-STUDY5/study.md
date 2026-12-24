# U-WC2-STUDY5 · depth vs draw order, the gallery wall, a piece's real size (§20g, 24 Dec)
Study only: no Unity, nothing committed. Read: `design-study` skill; `_world-container.md` §12, §19 (8f ends), §19b, §20e-§20g; code (read only) `WorldStackRule.cs`, `WorldArrangeRule.cs`, `WorldLayer.cs` (Arrange, StackOf, Tuck, WorldRoot), `WorldPiece.cs` (`WorldItem.WidthM`, `LiftM`, Seat), `MarkerView.cs`, `MarkerLayout.cs`, `POIPositionResolver.cs`, `WorldStackGuardTests.cs`, `MediaKinds.cs` (`MediaWorld`), `rounds/U-WC2-MARK.md`; Unity `EditorIndex.json` (1.2.8 rows); the 8f prints (`U-WC2-8f/arrange.jpg`, `TestEvidence/Wall/arrange_*.png`); his reference `refs/gallery_wall.png`.
Mockups: `study5.html` (PT-PT), prints `*.png` beside it (Edge headless, 1 browser, `capture.js`). The gallery mockups are **computed by the rule** (`gallery.js`, pure JS = the spec for the C# rule), not drawn by hand. Standalone page, not injected into the Lab (domain rule §20b: no more Lab mockups for this domain); kit look = approximation, look values stay for U-WC2-7.

## 0. Facts the recommendations rest on
- **No world renderer writes depth** (UI/Default, Sprites/Default: ZWrite Off). Before MARK every mark and piece was at sortingOrder 0, so URP sorted by the camera distance of each renderer's **centre** → a small marker beat a big piece seen from the side (the 8QA print). MARK set bands: photo −100 · lines −20/−19 · marks 0 · laid 10+ · floating 20+ (held last) · panel 50 · controls 60; guarded by `WorldStackGuardTests`.
- **Where marks sit:** `POIPositionResolver` uses the data position as is. Panorama (a printed wall) POIs have no z → **on the wall plane (0 cm)**. LivingRoom (a 3D scan of a room) POIs stand on objects in the room (z −5…+2 m): the 8f prints come from LivingRoom, which is why the medallion floated mid-room, far in front of the pieces.
- **Where pieces sit:** `WorldPiece.LiftM` = 1 cm off the wall; floats add the arrange depth (8f: oldest 0, each newer +10 cm → 10 pieces would reach 1 m); `Depth` from the visitor (8h, −0.5…+2 m).
- **Piece size:** every piece is `WorldItem.DefaultWidthM` = **0.4 m**; no data field (`MediaWorld` has verb, w, depth, path, stand_m). The 8f arrangement never grows a piece above that (`h ≤ b.H`).
- **The UI's screen layer:** `WorldLayer.WorldRoot` = one UIDocument below the lowest screen document (chevrons, edge glow) — the world's screen layer is already under the screen UI.

## A. Depth first, bands only where depth ties or lies
**Rule.** Two things parallel to the wall overlap on screen in the order of their **distance from the wall** for *every* camera in front of the wall (the nearer plane is always nearer the eye). The camera distance of centres is view-dependent and wrong; distance from the wall is view-independent and right. So:
1. **By depth** (the wall-normal distance of the thing's centre, sort key): markers, clusters, labels (5 cm) and floating pieces (10 / 15 / 20 cm, or wherever the visitor put them).
2. **Bands, only where depth ties or lies:** wall photo (flat wall) · ghost (the part behind the wall) · lines (always behind the marks, WP-59) · **laid = the wall's skin**: a snapped piece stays at 1 cm (it must match its place when the visitor walks: at 6 cm it would drift ~6 cm off its place seen at 45°) and sorts **as if at 5.5 cm** (over the markers, under the floats) · held piece (over all pieces while held) · wall panel (On tap, the card) · piece controls / gizmo.
3. **Screen over world, always:** world's screen layer (`WorldRoot`: chevrons, glow, figure) < screen UI (top bar, search, dock, nav, item bar) < system notices.
- A float the visitor pushes back under 5 cm goes **under** the markers (and so under a laid skin): real, as he said; its own medallion still peeks at its edge (MARK tab).
- A tilted piece sorts by its centre; two tilted pieces crossing each other may be wrong at the crossing → only a GPU depth buffer fixes that (option C), not needed now.

**Six dimensions**
- **Design/kit:** no new look. The App tab gets a read-only **World layers** table (1.2.8, print `A3.png`): 12 rows front→back, «By» = screen / band / depth, who draws it, the row where its number lives. ▶ Layers opens the demo in a side view (DemoView Side of the 8g).
- **Code (small, ~1 round S):** `WorldStackRule.Depth(kind, cm, rank)` = one sort key: `DepthBase + round(cm×2)×16 + kind×4 + rank` (0.5 cm steps, 0-200 cm → < 6 500; kinds Mark < Floating; rank 0-3) and the bands outside that range (Wall −100, Ghost −60, Lines −20/−19, Skin = Depth(Mark, 5.5)+1, Held 7 000, Panel 7 100, Controls 7 200; all in int16). `WorldPiece`/`WorldLayer.StackOf` pass the seat depth; marker and cluster canvases take `Depth(Mark, their depth)` instead of the prefab's 0. New `WorldDepth` (pure, one place for MarkerCm 5, SkinCm 5.5, FrontCm 10, LayerCm 5). `WallSession` spawns a **wall-plane** POI 5 cm along the wall's normal (a room POI with a real z keeps it). The MARK tab (`Tuck`) stays.
- **Guards (how clients are forced):** `WorldStackGuardTests` stays (any order outside the rule = red) · new `WorldDepthGuardTests` (any offset along the wall's normal — `wall.forward *` / `.forward *` writes — outside `WorldDepth`, `WorldPiece.Seat`, `PieceTransformRule` is red) · new PlayMode `WorldStackSceneTests.DrawOrderFollowsDepth` (in the demo, every pair of world renderers overlapping on screen: the one farther from the wall has the higher order, unless a band says otherwise) · the screen-over-world check stays `WorldLayer.WorldRoot` (lowest screen doc). Clients never write orders or depths: kit_lint §14 + these two guards.
- **Editor:** 1.2.8 › Classes › Marker + **In front of the wall** (cm, 5); 1.2.8 › **World layers** (read only); 2.5 the same marker cell, empty = the App's.
- **Data:** `app/world.json › classes.marker.lift_cm` (framework default 5 in `WorldClasses`); wall `world.json` same shape. No migration (empty = 5).
- **Settings / navigation:** n/a (order is not a visitor choice; ‹ unchanged).
- **Demos:** the world demos (`WorldStatesDemo`) run on the **Panorama print** with markers at 5 cm (real tests); LivingRoom stays for 3D models in a room. Every print after this round shows marks under pieces from any view.

## B. Several pieces = a gallery wall (replaces «at most 3 floating»)
**The rule (pure, `WorldArrangeRule` v2; spec `gallery.js`).** Input: free area (pt), points per screen cm, screen cm per wall cm at the composing distance, pieces oldest→newest (aspect, real width), optional anchor (a snapped piece), the shares.
1. **Hero = the first piece**, at its real size, at most its share of the area (upright: of the height 90/62/58/55/50/45 % for 1/2/3/4/5-7/8+; lying: of the width). A snapped piece is the hero (anchor, fixed on its place).
2. **Others** wanted at a tier of their **own** real size: the 2nd 80 %, the rest 60 %; never above real; floor **3 cm on screen, long side**.
3. **Placed outward**, alternating sides: rows beside the hero (left, right, …), then full rows below it from its centre outward; each tucks over its inner neighbour by the overlap share; over the hero each side covers at most half the share of the hero's width (an anchor: never past 10 %). If a centred hero leaves no room on either side but one side would fit, the hero moves over (once).
4. **Relief ladder when it does not fit**, in this order: no air on top → overlap 10→20→30 % → the small ones shrink (×0.85, 0.7, 0.55, floor 3 cm) → overlap 40-50 % (only pieces big enough to keep ≥ 2.1 cm uncovered: a piece at 3 cm is never more than 30 % covered) → the hero shrinks (×0.9…0.7) → **the oldest non-hero piece goes back** to its dock; the newcomer takes its slot (slot = arrival mod room), so the rest stay.
5. The whole set is centred in the area (toward its place across); it may glide as one block, never one piece against the others.
6. **Depth:** hero 10 cm (an anchor: 1 cm skin), the others 15 / 20 cm alternating (3 layers × 5 cm, not +10 cm each).
7. **Hard cap 10.** Count is what fits: measured phone upright 3 · phone lying 3-4 · tablet upright 10 · tablet lying 10 (pieces 30-50 cm; phone composed at 0.6 m, tablet at 0.8 m).
8. Only the active piece (the newest or last touched) shows its bar; the others are folded (8a). No reserved bar row per row.

**Steady (measured with the pure rule, 4 formats × 1→10 pieces):** relative move ≤ 5 % of the area's short side in **21 of 36** steps; the 15 others are relief steps or the count wavering when a piece of a different size arrives (phone lying the worst). **For 8f2:** the rule takes the previous arrangement (`was`) and keeps every slot that still fits, laying only the newcomer; it recomposes only at a relief step (glide with the Switch duration). Acceptance: 0 relative moves except at relief steps (EditMode, the 4 formats × 1-10, two size mixes).

**Real size vs the 3 cm floor:** a 40 cm piece at 1.2 m is ~2.3 cm on a phone. Rule: real size is the ceiling, 3 cm the floor; when they clash (visitor far) the floor wins and the visitor-position pill «Move this way» asks him to come closer (StandingRule: the set's best distance = where the hero fills its share).

**Six dimensions**
- **Design/kit:** existing piece look, `TsHalo` on the active one, folded bars (8a), dock thumbs gold = on the wall. No new kit part.
- **Code:** `WorldArrangeRule` rewritten (pure; `ArrangeShares` + MinCm, AtMost, Layers, LayerCm, DefaultCm; `Of(area, pieces, anchor, obstacles, near, shares, ppc, was)`); `WorldLayer.Arrange` passes points per cm (`Screen.dpi`/kit pt) and the previous slots, drops the bar rows; `WorldPiece.WidthM` from data; `WorldBudgetRule` Float cap 3 → `AtMost`.
- **Editor:** 1.2.8 › At once: Overlap · Overlap at most (=) · In front by + **Layers** (3 × 5 cm) · **Smallest on screen** 3 cm · **At most** 10 · **A piece without its size** 40 cm; 2.5 the same, empty = the App's.
- **Data:** `app/world.json › arrange {overlap 0.1, overlap_max 0.5, front_cm 10 (was step_cm), layers 3, layer_cm 5, min_cm 3, at_most 10, default_cm 40}`; `step_cm` read once as `front_cm` (migration in the loader; no file sets it today).
- **Settings:** `motion.reduce` (no glide: cut). **Navigation:** a piece sent back flies to its dock thumb; tapping it lays it again (it becomes the newest).
- **Demo:** AtOnce 1/2/3/5/8 × 4 formats + 1 snapped + 5, on the Panorama wall; prints as `B1_*.png`.

## C. A piece's real size
- **Fit pieces** (`w:` set): size = its place's (read only «From its place 62 × 41 cm»).
- **Float pieces:** **Size in the world** = width in cm (height from the picture: never distorts); empty = 1.2.8 «A piece without its size» 40 cm = today's value → **no migration**.
- **«Lay it on the wall»** (U-WC2-6, the same Scene tool as «Place it»): the piece at scale on the wall photo (scale from `wall.json › plane`), a corner handle changes only the width (one Undo); the position is never saved.
- Code: `MediaWorld.width_cm` (−1 empty) → `WorldItem.WidthM`; 3D keeps `MediaModel.size_m`. Editor: 5.1 › record › In the world › Size in the world (+ Reset). Data: `media/<home>.json › records[].world.width_cm`. Settings/navigation n/a. Warning in 9 only if a float is larger than the wall (author typo).

## D. Rounds (fit into the §19 queue; board order kept)
| # | Round | Size | Does | Proves |
|---|---|---|---|---|
| 1 | U-WC2-MARK (running) | — | closes as it is (its bands = the real depth order) | — |
| 2 | **U-WC2-DEPTH** | S | `WorldStackRule.Depth` + `WorldDepth`; marks at 5 cm (wall-plane POIs); demos on Panorama; World layers table + ▶ Layers; `WorldDepthGuardTests`; `DrawOrderFollowsDepth` | marks under every float and under the skin from Front/45°/Side; a pushed-back piece under the marks; guards red on a planted write; prints Layers × 4 looks + flat wall |
| 3 | U-KIT-HELPERS-1 → U-ICONS-PLAYFUL-B → U-ICONS-2 | as on the board | unchanged | — |
| 4 | **U-WC2-8f2** gallery | M | rule v2 (+ `was`), 1.2.8/2.5 rows, `width_cm` + 5.1 Size in the world, budget Float → At most | EditMode counts per format, 0 relative moves except relief, floor, cap, slot reuse, anchor ≤ 10 %; prints AtOnce 1/2/3/5/8 × 4 formats + snapped + flat wall |
| 5 | U-KIT-HELPERS-2 → 8i → 8d → 8e | as planned | unchanged | — |
| 6 | U-WC2-6 | M | + «Lay it on the wall» | one real click; one Undo per drag; size only saved |
| 7 | U-WC2-6b, U-WC2-7, R12 | as planned | R12 adds: 5 cm / 10 cm / 5 cm layers seen on the device; dpi read on 2 devices | — |
DEPTH goes **before** HELPERS-1 because every later print should show the real layering; it touches no file HELPERS-1 owns (kit helpers vs Wall/Rules + markers).

## Decisions (each with its recommendation)
1. Draw order = real distance from the wall; bands only for photo, ghost, lines, skin, held, panel, controls → **Rec.: yes.**
2. Markers 5 cm in front of the wall, a Marker class cell «In front of the wall» → **Rec.: 5 cm**; room POIs (LivingRoom) keep their data z.
3. Snapped piece stays at 1 cm and sorts as the wall's skin (over the marks) → **Rec.: yes** (at 6 cm it drifts off its place when walking).
4. A pushed-back float (< 5 cm) goes under the marks → **Rec.: yes** (real; its own medallion still peeks).
5. World demos on the Panorama print, LivingRoom for 3D-in-a-room → **Rec.: yes.**
6. GPU depth buffer (ZWrite) → **Rec.: not now** (only for crossing 3D pieces).
7. Gallery: the first piece stays the hero, newcomers outward → **Rec.: yes** (option B «newest = hero» reshuffles all at each add).
8. Smallest on screen 3 cm, long side → **Rec.: long side** (short side leaves the phone at 2).
9. Never more than 30 % of a 3 cm piece covered; 40-50 % only for bigger ones → **Rec.: yes** (without it, 50 % let a phone take 6 of 8 pieces, half hidden behind each other).
10. Hard cap 10 → **Rec.: 10.**
11. Real size is the ceiling, 3 cm the floor; floor wins and the pill asks to come closer → **Rec.: yes.**
12. Depth layers 3 × 5 cm (10/15/20) instead of +10 cm per piece → **Rec.: yes.**
13. The oldest non-hero goes back first, the newcomer takes its slot → **Rec.: yes.**
14. Only the active piece shows its bar (no reserved bar rows) → **Rec.: yes.**
15. Steadiness by the previous arrangement (`was`) in 8f2 → **Rec.: yes** (the pure list-only rule moves in 15/36 steps).
16. Piece size = width only (`MediaWorld.width_cm`), empty = 40 cm row in 1.2.8 → **Rec.: yes** (zero migration).
17. Size row + data in 8f2, «Lay it on the wall» in U-WC2-6 → **Rec.: yes.**
18. U-WC2-DEPTH (S) right after MARK, before HELPERS-1 → **Rec.: yes.**
19. Flat wall: same order and same gallery (depth is invisible in the orthographic view but sorts the same) → **Rec.: yes.**

## Not verified
- The real cm on screen use assumed densities (phone 61 pt/cm, tablet 51 pt/cm) and fields of view (~52° upright, ~66° lying); 8f2 must read the device's dpi and the camera's real FOV.
- The mockups are a standalone page with approximate kit looks (Premium light only), not the Unity kit; no Playful, no dark, no Unity print.
- The gallery numbers (counts, steadiness) come from the JS rule with 10 sample pieces (30-50 cm); other mixes will differ.
- Whether `WallSession` can lift wall-plane POIs without disturbing LOD / displacement (`MarkerView.BaseWorld`) is read from the code, not run.
- Sorting cost of per-marker orders on the tablet (expected nil; one write at spawn).
