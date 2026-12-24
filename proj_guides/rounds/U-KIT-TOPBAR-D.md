# U-KIT-TOPBAR-D · app-tab · top bar curve: max opacity per look + automatic hold point; equal gap around the filters line
Size: M
Stage: plan
Base: ffcbaaf62
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/*; TileStories/Assets/Framework/Services/Runtime/Ui/Styles/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs; TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardChromeMarksSceneTests.cs; proj_guides/domains/app-tab/valores.md; proj_guides/domains/app-tab/_app-tab.md; proj_guides/EDITOR_INDEX.md; tools/kit_lint.baseline; TestEvidence/rounds/U-KIT-TOPBAR-D/*
Model: Opus, medium

Goal: the top bar's gradient is one curve with two values a client may pass (max opacity, hold point); by default light 93 %, dark 94 %, and the hold point sits automatically at the middle of the bar's lowest element; the gap path→line equals the gap line→filters.
Replaces: the named curves (Linear/Smooth/Hold, `Curves`, `Default`, `Share(t, curve)`, `TsVolume.TopCurve`, `TsTopBar.Curve`) and the curve sheet in `ComponentGalleryLevel4`.
Out: the dock head (U-KIT-DOCKHEAD), the card head (U-CL-CARD-2), any client page change beyond what the skeleton gives for free.
Look: `TestEvidence/rounds/U-TOPBAR-D-STUDY2/rec.jpg` (decided 25 Dez), `study.md` there; `_app-tab.md` row U-KIT-TOPBAR-D.

## Pack
- Decisions in force (25 Dez): light 93 %, dark 94 % (Playful = Premium of the same mode); hold point automatic = middle of the lowest element (FiltersRow if shown, else Path, else Title / large title / SearchRow), fixed % only as an override (NaN = auto); a 2-line title uses the whole title element; flat at max from the top down to the hold point, then smooth to 0 at the foot (+ 20 px tail). Gap path→separator line = gap separator line→filter chips: one spacing token both sides. The separator is the line chosen 23 Dez (A, the thin one) — unchanged.
- Code shape from the study: `TopBarRule.Bar(ink, max, holdPx, height)`; measure holdPx in `TsTopBar.FitBand()` (already runs on every GeometryChanged); `TsTopBar.MaxOpacity` (NaN = theme), `TsTopBar.HoldPoint` (NaN = auto); `TsPanelBar.Paint()` uses the same Bar.
- Editor: 2 rows in 1.2.2 Level 1 · Surfaces — «Top bar max opacity» (Theme · Mode cell 93·94·93·94) and «Top bar hold point» (Auto · Fixed %); curve choice removed; 1.2.6 › Panel bar text updated (editor-rows skill; node from `EDITOR_INDEX.md`).
- Data: tokens `--ts-topbar-max` (per look), `--ts-topbar-hold` (auto or %) generated from `valores.md`; remove `--ts-topbar-fade-knee(-alpha)` if nothing else reads them. App override `Apps/<App>/Data/app/design.json › theme`.
- 6 dimensions: design (demo prints), code (rule + bar), Editor (2 rows), data (2 tokens), settings none, navigation none.
- Skills: unity-test-run, unity-playmode-fixture, visual-check, editor-rows.
- Plan first (M): today vs target with file:line, the rule's tests, the print walk, risks; wait for the go. Reviewer before the final test selection.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | `TopBarRule.Bar` gives max from top to holdPx, smooth to 0 at the foot; named curves gone | test: TopBarRuleTests | green, incl. a planted case (hold below foot) that goes red | open |
| 2 | code | Auto hold point = middle of the lowest element in all bar shapes (title, title+path, +buttons, +filters, large title, 2-line title) | test: TsTopBarTests | px values within 1 px of the measured centres | open |
| 3 | code | Client override: MaxOpacity / HoldPoint set on one bar change only that bar | test: TsTopBarTests | green | open |
| 4 | design | Gap path→line = gap line→chips (same token) | test: TopBarSceneTests | equal within 1 px, 4 looks | open |
| 5 | editor | 2 rows in 1.2.2 with ▶ demo; curve row gone; EDITOR_INDEX + EditorIndex.json in step | run: python tools/round_check.py U-KIT-TOPBAR-D | editor check ok | open |
| 6 | data | tokens generated from valores.md; dead knee tokens removed | run: python tools/round_check.py U-KIT-TOPBAR-D | token check ok | open |
| 7 | design | Demo prints: the 4 bar shapes × camera AR (tiles behind the text) + scrolling page, 4 looks, beside the decided mockup | img: TestEvidence/rounds/U-KIT-TOPBAR-D/topbar.jpg | looked at by Architect | open |
| 8 | settings | none | n/a: no visitor choice | — | open |
| 9 | navigation | none | n/a: path line content unchanged | — | open |
