# U-KIT-HELPERS-5 · app-tab · fix what the Helpers sheet showed, then reprint the sheet
Size: M
Stage: build
Base: 9b4726acd
Paths: TileStories/Assets/Framework/Services/Runtime/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/AppShell/Tests/PlayMode/ShowFrameSceneTests.cs; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; proj_guides/domains/app-tab/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/kit_lint.baseline; tools/token_lint.baseline; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; TestEvidence/rounds/U-KIT-HELPERS-5/*
Model: Opus, medium

Goal: the Helpers read as decided in every client print, so the final sheet shows the design and not faults. Fix each fault at its kit owner (token / kit part), never in Panorama or another client; then rerun HelpersShowPrintsSceneTests and rebuild the sheet (TestEvidence/rounds/U-HELPERS-SHOW layout) into this round's folder.
Faults (from TestEvidence/rounds/U-HELPERS-SHOW, index.html + c1_edge_strength.jpg + b2_world_a.jpg):
- a) Toward glow: in the client it is a banded brown blob centred below the run over the black under-wall area, and the chevron run itself is not visible; decided = the edge of the CAMERA area lit, glow centred under the chevron run, pulsing with it, fading behind dock/bars, no banding (_world-container §20d/§20e; study2 H2). Owner: EdgeIndicatorView anchor vs the camera area + glow shape.
- b) Wall show frame very faint on the tiled wall (thin stroke). Owner: WallHighlightView + --ts-cmp-show-frame-* stroke tokens.
- c) Goal rays: heavy brown wedges over the black camera surround. Owner: CelebrateEffect rays.
- d) Minimap beacon has no client caller → list for the Find/minimap client round only (no client code here).
- e) Editor 1.2.5 help line cut at the window edge. Owner: the Editor node help line (editor-rows skill).
- f) Print framing: the Panorama wall leaves the lower half black on a phone; reframe the print fixture so the wall fills the camera area (test framing only; the wide-wall bar layout stays a U-WC2-7 item).
Out: the 5 open choices (decided by him on the reprinted sheet); new kit kinds; client code.

## Pack
- Decisions in force: Helpers decisions in _app-tab.md (Helpers row) and _world-container.md §20d/§20e/§20g; HELPERS-1..4 closed; his rule «final prints only at the end of the Helpers domain, everything applied».
- Restrictions: tokens only; motion door; fix at the owner; Unity behind; one prints session at the end.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | reprinted sheet: Toward run visible with the camera edge lit under it (no banding, no blob below), wall frame readable on tiles, goal rays clean on the camera surround, wall fills the camera area; 4 looks | img: TestEvidence/rounds/U-KIT-HELPERS-5/sheet.jpg | looked at, faults a b c f gone | open |
| 2 | code | glow anchored to the camera area edge under the run, at the owner | test: HelpersWorldSceneTests | green | open |
| 3 | code | wall frame stroke and rays from tokens; guards still green | test: HelpersOwnerTests | green | open |
| 4 | editor | 1.2.5 help line wraps inside the window | test: ComponentsEditorNodeTests | green | open |
| 5 | data | n/a: no data change | n/a: no data key | — | open |
| 6 | settings | Reduced still on the run, figure and frame | test: ShowFrameSceneTests | green | open |
| 7 | navigation | n/a: helpers | n/a: no path entry | — | open |

## Go
Plan accepted (TestEvidence/rounds/U-KIT-HELPERS-5/plan.md). Answers:
1. ComponentsEditorNodeTests.cs added to Paths.
2. Keep the Ellipse default (his 24 Dez note: the ellipse is the simple form, the lit rim of an invisible rectangle is the alternative he picks on the skin sheet); add a Rim column to the reprint's Toward row.
3. Wall frame 5 / 1.5 / 14 pt, with the 3 · 5 · 7 pt comparison row in memory only.
4. SoftFill as a shared drawing helper inside this M round: fine (one owner, lifted, TsGlint uses it).
Measure fault a first, as planned. Leave others' dirty files alone.
