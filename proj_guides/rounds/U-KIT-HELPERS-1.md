# U-KIT-HELPERS-1 · app-tab · the Helpers owner, its demo page and the edge helpers of the world container
Size: L
Stage: plan
Base: 7f896ad88
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Runtime/Rules/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/Design/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/StreamingAssets/app/helpers.json; tools/kit_lint.py; tools/kit_lint.baseline; proj_guides/domains/app-tab/*; proj_guides/domains/world-container/_world-container.md; proj_guides/rounds/U-KIT-HELPERS-1.md; TestEvidence/rounds/U-KIT-HELPERS-1/*
Model: Opus, medium

Goal: one kit owner `Helpers.Show(kind, target, owner)` draws every helper (screen and world layers); the world container's edge helpers (chevron run + edge rim, minimap beacon) and its placing aids ask it instead of drawing their own. Premium and Playful share the shapes; only material and easing differ.
Replaces: U-WC2-8b2 (absorbed). The helpers' skin leaves U-WC2-7.
Out: H3/H4/H6 world arrows and the 3D figure (U-KIT-HELPERS-2, before 8i); celebrations (HELPERS-3); Compose/Games helpers (HELPERS-5/6); the world-layers door (U-WORLD-LAYERS-1, next round: seat new world helpers in the current `WorldStackRule` bands now, one line each, and list them for LAYERS-1).
Look: `TestEvidence/rounds/U-KIT-HELPERS/helpers.html` + `helpers2.html` (the decided options) and the developer's picks in `proj_guides/domains/app-tab/_app-tab.md` row U-KIT-HELPERS (24 Dez).

## Pack
- Studies: `TestEvidence/rounds/U-KIT-HELPERS/study.md` §7 row HELPERS-1 (scope), `study2.md` (H1 run length = one Editor value, default short; H2 rim; minimap beacon in `TsMiniPlan`), refs in `refs/`.
- His picks that bind this round: H1 light run also in Playful, shorter, run length an Editor value (default short so the piece can sit at the screen edge); the gold edge glow is an ellipse centred under the chevron (≈2 cm toward the target, ≈6 cm wide), chevron + glow + phone button move as one block, never clipped, fading under dock/search/nav (screen UI always on top, `_world-container.md` §20e/§20g); the minimap «pointed off the wall» uses the beacon (H5) over the kit's mini-plan; H13 highlight = the kit frame `TsShowFrame`, no world dimming; Reduce motion honoured through the one motion gate.
- Owners today to make ask the owner: `EdgeIndicatorView`, `PlacingAidsView`, `StandingFlow`, `ChosenPlaceGuide` (find their file:line).
- Guard: kit_lint rule (study §17 number may differ) — a helper drawn outside `Helpers`; baseline only shrinks.
- 6 dimensions: design (demo page «Helpers», 4 looks, 2 walls, Reduce motion), code (owner + `HelperKind` + `HelperLookRule`), Editor (1.2.5 group, run length row), data (`app/helpers.json`), settings (none new; Reduce motion via the gate), navigation (n/a — say why).
- Skills: page-build, visual-check, unity-test-run, unity-playmode-fixture, editor-rows.
- Cost: check `Painter2D` gradient strokes in Unity 6.3 (may need a gradient texture); frame cost on a mid phone.
- Plan first (L): today vs target with file:line, the demo page states, the tests and print walk (one job per mode), risks; then wait for the go.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | demo page «Helpers» in 4 looks: chevron run + ellipse glow at each screen edge and a corner, with dock open, minimap beacon, Reduce motion still frame | img: TestEvidence/rounds/U-KIT-HELPERS-1/helpers.jpg | his picks hold | |
| 2 | code | every helper drawn through `Helpers.Show`; EdgeIndicator/PlacingAids/StandingFlow/ChosenPlaceGuide ask it | test: HelpersOwnerTests + kit_lint | green | |
| 3 | editor | 1.2.5 Helpers group: run length row with ▶ demo; real clicks | test: ComponentsEditorNodeTests | green | |
| 4 | data | `app/helpers.json` loads; empty = defaults | test: HelpersDataTests | green | |
| 5 | settings | Reduce motion = still helpers, through the motion gate | test: HelpersMotionTests | green | |
| 6 | navigation | n/a: helpers never enter the path | n/a | n/a | |
| 7 | world | the world container's edge helpers unchanged in behaviour (direction, camera-area edge) | test: existing 8b/8QA suites by name | green | |
