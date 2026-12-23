# U-WC2-8b · world container · true-angle direction + free camera area
Size: M
Stage: build
Base: HEAD after U-AR-NOZOOM closes
Paths: TileStories/Assets/Framework/Wall/*; TileStories/Assets/Framework/AppShell/Runtime/AppGlassHost.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/* (EdgeIndicatorView option Angle); TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Theme.default.asset; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss; TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryV12Page.cs; TileStories/Assets/Framework/AppShell/Runtime/* (AppGlassHost reads the band only); TileStories/Assets/Framework/PoiEditor/EditorIndex.json; tools/notes/Wall.tsv; tools/kit_lint.baseline; proj_guides/domains/world-container/_world-container.md; proj_guides/domains/app-tab/kit.md
Model: Opus + medium

Goal: when a piece's place is off screen, the phone chevron points at the true angle (sides, up, down, diagonals, behind), sits on the edge of the free camera area (never under the search, top bar, dock, nav bar or Azu), with a gold glow ellipse under it; chevron + ellipse + phone button move and turn as one block.
Replaces: the 4-side `EdgeGuideRule` bearing: merged into the true-angle rule | the «Turn round» minimap idea: dropped
Out: snapping, party, bar fold (8a); visitor position (U-WC2-5) except reading the same band; the look of chevron and glow beyond tokens (U-WC2-7 option sheets)
Look: `domains/world-container/_world-container.md` §19 «Regras de todas as rondas» + R1, §20d, §20e; state: pronto (look details to U-WC2-7)

## Pack
- Decisions in force: §19 R1 (all of it); §20d «Borda da câmara, não do ecrã», «Direção»; §20e «Brilho dourado da borda» (ellipse ~2 cm toward the target × ~6 cm across, centred on the chevron, one block; screen UI always above world things).
- Mockups (open all): `proj_guides/_4.2_TileStories_Lab/design_review/wc2d_world.html` section on the camera-area edge (f · borda da área livre), `wc2c_world.html` section c.
- Owners: code `EdgeGuideRule`, `WorldLayer.Band`, `EdgeIndicatorView` (kit, option Angle) · Editor none (behaviour) · settings `wall.pointers`.
- Restrictions: kit parts and tokens only; reuse `--ts-edge-glow-along`, one new token `--ts-edge-glow-toward` (values in the theme, not code); no code in clients (`WorldOwnerGuardTests`, kit_lint §14); prints only through the print-walk test (the focus hook denies MCP screenshots); Unity behind.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | chevron at the true angle with the glow ellipse under it, one block, on the free-area edge; nothing under search/dock/nav/Azu; 4 looks | img: TestEvidence/rounds/U-WC2-8b/edge.jpg | 8 directions + behind, dock open and search open, 4 looks | open |
| 2 | code | one bearing per octant + behind; corner zone puts the piece in the corner; Exit starts from the free-area centre | test: WallEdgeGuideRuleTests | green | open |
| 3 | code | the band is one rectangle (top/search, dock, nav bar); side rows and Azu are obstacles: nothing under them; 2 pieces on different edges don't overlap; flat wall pan far → chevron at the angle | test: WorldPlacingSceneTests | green | open |
| 4 | editor | n/a: behaviour only, no new row | n/a: behaviour only | — | open |
| 5 | settings | `wall.pointers` off hides chevron and glow | test: WorldPlacingSceneTests | green | open |

## Go (Architect, 23 Dez)
Plan accepted; recommendations Q1-Q5 taken: Q1 band = one rectangle + `ScreenBand.Obstacles` (side rows, Azu); Q2 reuse `along` + new `--ts-edge-glow-toward`; Q3 aids host under the screen UI (fallback clip to the band); Q4 phone glyph upright, block positions turn; Q5 `pointing` (ChosenPlaceGuide) moves to Angle in U-CL-GUIDE-WORLD, here only the shared behind rule.
Also in this round (reviewer nits from U-AR-NOZOOM): `Wall/Editor/WorldRows.cs:544` help drops «so the camera's zoom keeps some wall»; the gallery's mock AR screen loses its «2×» zoom pill (`ComponentGalleryV12Page.cs` tools row).
Start only after U-AR-NOZOOM is committed (the Architect tells you).

