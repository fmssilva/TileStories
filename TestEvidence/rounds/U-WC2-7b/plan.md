# U-WC2-7b · plan (M) · the skin sheet made decision-ready, frame A like FINAL.png, two inherited reds

Read: `__AI_worker.md`; round file; `context.md` (`ctx.py --verify` fresh; L0, rules, L1 Wall/TestKit, kit card, app-tab rules); `_world-container.md` §19 R11, §20i; U-WC2-7 `plan.md`; code: `SkinDemo`, `SkinPrintsSceneTests`, `TokenTrial`, `WorldStatesDemo` (Look, Lay, DemoDock, TurnAway), `DemoViewRule`, `PanoramaWorldFixture`, `WallPrintsBackdrop`, `SearchSceneFixture`, `SeeThroughSceneTests` (the real item page in the world), `PieceFrameView`/`PieceFrameRule`, `PictureQuadContent` header, `WorldPiece.Dress` (~1025-1040), `EdgeIndicatorView` (ChevronCentre, RunHalf), `EdgeGuideRule`, `HelperRows` + EditorIndex 1.2.5 helpers rows, `EditorIndexTests`, `tools/sheet.py`; theme values of the open tokens (generated USS).
Mockups opened: FRAME-STUDY `FINAL.png`; U-WC2-7 `skin.jpg` + raw `frame/ghost/edge/arrows/trail/figure/see/full_today`; wc2b `b1_one_pl`, `b2_both_pl`; wc2c `d1_diag`; wc2d `m2_move`, `m7_depth`, `m8_ghost`; wc2 `s7b_fly`, `s6a_blur_pl`; `item__md-23.jpg`.
Checks: `compile.py` 0 errors / 25 projects (csproj stale on 17 deleted files, as at U-WC2-7); Unity MCP answers.

## 0. Why the U-WC2-7 sheet failed (diagnosis from its raw prints)
1. **Black void:** the Panorama faces are 114 cm high; `DemoViewRule.Distance` fills 55 % of the *width* (`Fill`), so at widthM 0.8 the phone sees ~1.45 m × 3.1 m → the wall is a band, the rest black (edge/squeeze 1.4 m: worse).
2. **Wrong page:** the prints show the old shell (search bar, About dock = `WorldStatesDemo.DemoDock` TsTextPanel, nav bar). Every mockup shows the **item page in the world** (TsItemPage head ✕/title/phone/‹, panel at its magnet, item strip) over a wall that fills the screen.
3. **Pieces under the bar:** the stage centres the spot on the screen, not on the free area; the demo dock is not a screen obstacle, so the arrangement does not avoid it.
4. **Options identical:** each option printed full-screen at sheet size, the part ~5 % of the print; spreads 0.12-0.5 on a 3 pt line or a 45° ghost are below what a 260 px cell shows. No check said «these two prints are the same».
5. **Frame A square/thin:** `PieceFrameView` draws a rounded contour *round* a square picture quad, so the picture's corners poke through the rim; at the 1.45 m view the 3 pt rim is ~1 px; shadow and gold glow not legible at that size.

## 1. Staging (the main choice) — options, recommended first
| | Where | How the void and the page are solved | Cost / risk |
|---|---|---|---|
| **A (rec.)** | the **real LivingRoom** (`SearchSceneFixture`, like `SeeThroughSceneTests`, `StandingSceneTests`, `MarkerUnderPieceSceneTests`) | the mockups' own wall and item («The royal procession»): the real item page opened through MediaService and put `PagePlace.World` (AppMediaHost registers its dock as a `WorldRow.Dock` obstacle → the real `FreeArea`, pieces clear of head and bar by the world's own rule); `SkinDemo` then stages the part on that item's piece | fixture move of `SkinPrintsSceneTests`; `SkinDemo.Show` gains an `item` stage step (Wall/Dev → DevTools already references AppShell); LivingRoom view at 45°/turned may still leave the photo → guarded (§3 step 5) |
| B | Panorama, as today | `DemoViewRule.Fit`: view height ≤ face height, aim clamped inside the face, spot on the free area's centre; a kit TsItemPage stand-in (`TsItemPage.NewView`, `LayItem = group.Lay`, like ComponentGalleryItemPage's World moment) with its rects lent to the layer as obstacles | no fixture move; but a stand-in page, not the app's; phone sees ≤ 0.53 m of a 1.14 m frieze, so Edge/Squeeze/45° views run out of wall |
| C | Panorama + a tile ground past the faces | — | rejected: fakes the wall (the mockups' language is «the wall fills the screen») |

Common to A and B: **frame by the free area** — the camera distance set so the place's spot (or the part's box) fills the mockup's share of the free area (pieces ~45 % of the screen width, as in FINAL/m2/m7), the aim on the free area's centre (`DemoViewRule.Distance` gets the area, not the screen: one pure helper `DemoViewRule.Frame(box, freeArea, hfov, vfov)`, EditMode-tested).

## 2. Per open part: mockup cell · staging · close-up · options (rec. = mockup/default first; values only in TokenTrial)
| Part | Mockup cell | Staged as | Close-up box | Options (spread so they differ) |
|---|---|---|---|---|
| Frame run (normal) | FINAL.png | 3 photos (snapped + 2 floats, newest chosen), item page head + strip, panel at its lowest magnet; motion on, then a Reduced still at a fixed head (`PieceFrameRule.Head` phase = 0.125, the light on the top edge) | the chosen piece's top-left corner + its neighbour's edge, 3× | `-run-alpha` 0.25 · 0.1 · 0.6 |
| Ghost | m8_ghost | **front** view, piece through the wall (was 45°) | the piece, 2× | `--ts-cmp-piece-ghost` 0.45 · 0.2 · 0.75 |
| Shadow with depth | m7_depth | front, piece 60 cm out | the piece + its shadow, 2× | `-shadow-grow` 0.35 · 0 · 1.0 (+ 45° close-up as a 2nd crop) |
| Move arrows | m7_depth / m2_move | front, arrows open (H6) | the piece + arrows, 1.5× | `--ts-cmp-gizmo-alpha` 0.55 · 0.3 · 0.9 |
| Chevron at the edge | b1_one_pl | the **laid piece** pushed to the right edge (EdgeGuideRule serves pieces too; verify step 1, else the panel as before) | the run + phone disc, 3× | `-edge-chevron-rest` 0.5 · 0.25 · 0.85 |
| Squeezed at the edge | d1_diag | the piece far off (turned camera), squeezed | the squeezed piece, 2× | `-edge-squeeze-min` 0.7 · 0.5 · 0.9 |
| See through | md-23 (key in the bar) + s6b | the real item page, See through on its spot | the spot, 2× | `--ts-cmp-see-through` 0.5 · 0.25 · 0.8 |
| Flight trail | s7b_fly / s2a_fly | the real «on the wall» flight caught at T 0.45 | the trail, 2× | glow alpha+width 0.3/3 · 0.6/5 · 0.9/8 |
| Figure's light | b2_both_pl | the visitor figure at the free area's foot | the figure, 3× | `--ts-cmp-helper-light` 0.62 · 0.3 · 0.95 |
| Full ground | s6a_blur_pl | as SeeThroughSceneTests (already the real page) | n/a (whole screen is the part) | blur 24 · 12 · 48 |
| Playful light dock text | md-23 Playful light column | the real `TsItemPanel` in the world | the panel, 1.5× | today · darker ink · stronger tint (measured ≥ 5:1 printed in the cell) |
Decided parts (phone aid, Rim/Ellipse, carried, figure + pill, lost, inert, controls): one row, same staging, «decided, not reopened».
Owed prints (cheap, same fixture): half-hidden medallion (MarkerUnderPieceSceneTests' scene), a marker under a floating piece, tablet landscape «A step back» — one look each + Premium dark.

## 3. Steps
1. **Probe** (no build): one LivingRoom run per part, today only, print + close-up; confirm the piece-edge case uses `EdgeGuideRule` and the wall fills at each view. Red part → its fallback in §2.
2. **Stage:** `DemoViewRule.Frame` (pure + EditMode test); `SkinDemo.Show(session, part, page)` opens/uses the item page in the world, frames by the free area; `WorldStatesDemo.DemoDock` stays for the old ▶ rows that use it (no change to them). (exists: `WorldStatesDemo.Look`, `SeeThroughSceneTests` item-page path; none found: `ctx --find "frame by free area"`, `"camera fit wall height"`.)
3. **Frame A at its owner** (beside FINAL.png, close-up at the same piece width): (a) picture corners: **A1 rec.** `PieceFrameView` fills the 4 corner wedges between the square picture and the rounded contour in the rim ink (the picture reads rounded, no mesh change to the cut/ghost path) · A2 round the picture mesh in `PictureQuadContent` (cleaner, touches the cut and the ghost) ; (b) the raised shadow and the gold glow drawn at legible width (both read from their decided tokens; if a decided value is unreadable at the mockup's size it is reported, not changed — Out); (c) under-line between overlapping photos visible. Sheet `frame.jpg`: FINAL crop | Unity × 4 looks + 3× corner close-up.
4. **Inherited reds:**
   - `WallPanelSceneTests.OffTheScreen…` 41 > 36: H1 (decided) is a **run of 2 chevrons**; `ChevronCentre` insets the run's centre by `RunHalf` (~19 pt) + inset, so 41 is the decided look and the bound (one chevron, `ChevronPt + 10`) is stale. Fix the test: the run's outer chevron at the edge, `ChevronAt.x - Indicator.RunHalf <= ChevronInset + 1` (bound from the view, no number). One case proves it: RunHalf at run 2.
   - `EditorIndexTests.TheLevelNodes…` on «1.2.5 Wall highlight (passive)»: level nodes hold only editing or ▶ rows. Make it a ▶ row like its siblings (Move arrows): kind `row`, ▶ = `HelpersWorldDemo.Highlight`, the read line stays its help (`HelperRows`, EditorIndex.json, EDITOR_INDEX.md).
   - If cheap: the frame light paused while a video plays (`WorldPiece.Dress` passes `still` also when its video plays).
5. **Prints** `SkinPrintsSceneTests` (Explicit) on the chosen stage: per part, per option, 4 looks: full print + close-up crop (`.zoom.png`); each print asserts **no void** (share of near-black pixels outside the page's own surfaces < 1 %) and **nothing over the part** (the part's box ∩ the item page's rects = ∅).
6. **Sheet** `tools/sheet.py --skin`: one block per part (rows = options; columns = mockup | 4 looks; under each full row its close-up row, mockup crop first), written as `skin_<part>.jpg` + `skin.jpg` (all blocks) + `index.html`; it prints per part the **least mean pixel difference** between any two options' close-ups in the same look and is red under 3 % (= «options tellable», a falsifiable row-1 proof).
7. Editor: 1.2.8 › Skin ▶ per token calls the new `SkinDemo.Show` (rows unchanged; help line updated); `kit_lint` green.
8. «ready for review», then the final run: `WallPanelSceneTests`, `EditorIndexTests`, `SkinSceneTests`, `WorldOwnerGuardTests`, `DemoViewRule` EditMode, the print selection once, `round_check U-WC2-7b --compile`.

## 4. Dimensions
design: staging + frame A at `PieceFrameView` (kit tokens, no new token or part) · code: Wall/Dev, Wall/Runtime/Panel/World (frame), tests · editor: 1.2.8 Skin ▶ + 1.2.5 Wall highlight ▶ · data n/a · settings n/a (Reduced motion stills already proved) · navigation n/a (the real item page's path is the app's; nothing changed).

## 5. Questions (rec. in force until answered)
- **Q1** Staging A (LivingRoom, the real item page) vs B (Panorama + stand-in page). → A: the mockups are this wall and this page.
- **Q2** Frame A corners: A1 wedges in the frame view vs A2 a rounded picture mesh. → A1 (frame owner only; unframed pictures stay square as decided).
- **Q3** Edge/Squeeze shown on a piece (as b1/d1) instead of the wall panel (as U-WC2-7). → piece; same token, the mockup's case.
- **Q4** Option values above are wider than U-WC2-7's on purpose (tellable); defaults stay the mockup's. → as listed.
- **Q5** Out says «U-WC2-7 code stays»; the frame fix (step 3) and the video pause touch `PieceFrameView`/`WorldPiece`. → read as «token names and owners stay», fixes at the owner allowed (the round's Owners line names PieceFrameView).
