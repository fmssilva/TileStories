# U-KIT-TOPBAR-D · app-tab · top bar curve: max opacity per look + automatic hold point; equal gap around the filters line
Size: M
Stage: build (go 25 Dez; starts when Unity is free after U-WC2-8f2) (written, waiting for the go)
Base: ffcbaaf62
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/*; TileStories/Assets/Framework/Services/Runtime/Ui/Styles/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/PoiCardSheetView.cs; TileStories/Assets/Framework/Card/Tests/PlayMode/PoiCardChromeMarksSceneTests.cs; proj_guides/domains/app-tab/valores.md; proj_guides/domains/app-tab/_app-tab.md; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; tools/theme_values.py; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; proj_guides/domains/app-tab/kit.md; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/SurfaceEditorNodeTests.cs; tools/kit_lint.baseline; TestEvidence/rounds/U-KIT-TOPBAR-D/*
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
| 5 | editor | 2 rows in 1.2.2 with ▶ demo; EDITOR_INDEX + EditorIndex.json in step | run: python tools/round_check.py U-KIT-TOPBAR-D | editor check ok | open |
| 6 | data | tokens generated from valores.md; dead knee tokens removed | run: python tools/round_check.py U-KIT-TOPBAR-D | token check ok | open |
| 7 | design | Demo prints: the 4 bar shapes × camera AR (tiles behind the text) + scrolling page, 4 looks, beside the decided mockup | img: TestEvidence/rounds/U-KIT-TOPBAR-D/topbar.jpg | looked at by Architect | open |
| 8 | settings | none | n/a: no visitor choice | — | open |
| 9 | navigation | none | n/a: path line content unchanged | — | open |

## Plan (worker, 25 Dez; plan stage, no Unity, no code edited)
Read: L0, L1 PoiEditor, the kit card, `_app-tab.md` rules + row U-KIT-TOPBAR-D (l.21), L2 Page/ + Surfaces/, kit rows TsTopBar/TsPanelBar, `study.md` + `rec.jpg` (opened), valores.md l.245/254, EDITOR_INDEX 1.2.2 (l.453-480) and 1.2.6 › Panel bar (l.650). `ctx --verify` fresh. Search: `ctx --find` "top bar gradient"/"top fade curve" + grep `TopBarRule|TopCurve|top-fade|knee` → all owners below exist; nothing new to build outside them.

### Today → target (file:line, Services/… unless named)
| # | Today | Target |
|---|---|---|
| 1 | `Runtime/Ui/Components/Surfaces/TopBarRule.cs:12-42`: `Linear/Smooth/Hold`, `Curves`, `Default`, `Share(t,curve)`, `Alpha(top,t,curve)`, `Bar(ink,top,height,curve)` (17 even stops) | `Fall(y, holdPx, h)` = smoothstep((y−hold)/(h−hold)), 0 above hold; `Alpha(max, y, holdPx, h)` = max·(1−Fall); `Bar(ink, max, holdPx, h)` = a stop at 0 and at hold (flat), then `Steps` stops falling to 0 at h; hold clamped to [0, h]; NaN hold → 0. `SolidTo`, `OverPicture` stay (card reads them). Header rewritten. |
| 2 | `TsVolume.cs:40-45` `TopCurve`; `:254-259` `Top()` reads `--ts-surf-top-fade` stops; `:263-271` `Stop()`; `:273-279` `DrawTop` alpha = Stop(Share(t)) | `TopCurve`, `_topStops`, `Stop()` go. `TopMax` (NaN = theme `--ts-topbar-max`) and `TopHold` (px) set by the bar; `DrawTop`: colour alpha = `TopBarRule.Alpha(max, y−face.Y, hold, face.H)`, blur mask = `Mask(Fall(...))` (the 45 % mask kept). |
| 3 | `Page/TsTopBar.cs:189-193` `Curve`; `:254-283` `FitBand()` computes foot + h, no hold | `Curve` goes. `MaxOpacity` (NaN = theme) and `HoldPoint` (NaN = theme/auto; 0-1 = fixed share of h). In `FitBand()`: `lowest` = the shown element with the greatest yMax among FiltersRow, SearchRow, `_large`, the under-subtitle, Path (if `Path.Shown`), Title (buttons never: they float); `holdPx = lowest.worldBound.center.y − band top` (the origin FitBand already uses: `at.y`); hands `TopHold`/`TopMax` to `TopVolume` with h. A 2-line title: the whole element's centre. |
| 4 | `TsTopBar.cs:272-277` filters box placed at `foot` = Bar.yMax; `Page.uss:78` `.ts-topbar__filters` padding `space-1 … space-2`, `:79` line at the box top (translate −50 %) → gap path→line = (row 48 − head)/2, gap line→chips = space-1: not equal | Box top = foot of the head's lowest text (Path, else Title) + G; line centred on the box top (as today); box padding-top = G. G = one new bar measure `--ts-topbar-line-gap` (valores.md «Medidas», bar prefix row, rec. 8 px = space-2, the study's 57→66 spacing). The band foot follows (h = filters foot + tail, unchanged rule). |
| 5 | `TsPanelBar.cs:72` `_top` = top-fade stops[0]; `:92` `Bar(ink, _top…, h, Default)` | `_top` = `--ts-topbar-max`; not carrying: hold = centre of the row it holds (`Bar(ink, max, rowCentre, h)`); carrying: unchanged (paints nothing). |
| 6 | `SurfaceRule.cs:44,60` `TopFade` (stops) token | `TopFade` stops go (nothing reads them after 2/5); `TopMax = "--ts-topbar-max"`, `TopHold = "--ts-topbar-hold"` added; `TopFadeHeight`, `TopBlurMask` stay. |
| 7 | valores.md:245 `--ts-surf-top-fade` «90 % → 45 % a 50 % → 0 % em 132 px; … curva … A·B·C … máscara 45 %» | Row rewritten: «máx `--ts-topbar-max` do topo ao ponto (`--ts-topbar-hold`), depois suave a 0 no pé + cauda, em 132 px; máscara 45 %». New level-1 table rows: `--ts-topbar-max` 0.93·0.94·0.93·0.94; `--ts-topbar-hold` 0·0·0·0 (0 = automático: the middle of the lowest element). `--ts-topbar-line-gap` 8 px in «Medidas». |
| 8 | `Editor/Theme/SurfaceValues.cs:32,70,126-132` parse the old row into stops; `Editor/Theme/ThemeTableImport.cs:219-220` list the knee tokens; `Theme.default.asset:3369-3378` + `Generated/Theme.default.uss:935-938,2160-2161` knee | Regex reads the new row (height + mask only); the knee tokens and `--ts-surf-top-fade` stops removed from the list, the asset and the USS (regenerated by `TileStories/Theme/Import … (valores.md)` + USS generator in the Unity step). `tools/theme_values.py:29,228` same regex change. |
| 9 | `Dev/ComponentGallery/ComponentGalleryLevel4.cs:176-181,270-278` curve sheet (3 bars A/B/C) on `Page.DemoTopBarsCurves`; `ComponentGalleryHarness.cs:19`, `ComponentGalleryLevels.cs:33` | Page renamed `DemoTopBarsShapes`: large title, 2-line large title, a bar with `MaxOpacity` override, a bar with `HoldPoint` 0.6 override, the onboarding bar kept. Same Vector4 backdrop (the wall picture behind = camera stand-in). |
| 10 | `Editor/Design/SurfaceRows.cs:26-32` 1.2.2 rows: no top-bar row; no curve row exists in the Editor (nothing to remove) | 2 rows in `ap:surf`: «Top bar max opacity» (`TokenOf` → `--ts-topbar-max`, cell theme-mode, range 0.8-1) and «Top bar hold point» (Auto · Fixed %, one value written to all 4 cells: Auto = 0, Fixed 10-90 %); one ▶ on the pair opens `DemoTopBarsShapes` (editor-rows: one ▶ per element). `EditorIndex.json` 1.2.2 + 1.2.6 › Panel bar text («… flat at the top bar's max down to the middle of its lowest line, then smooth to nothing»); `EDITOR_INDEX.md` §4 re-rendered by `_6.1_Editor_Index/render_index.py`. |
| 11 | kit.md TsTopBar «options: -» | `kit_catalog.py` regenerated: options MaxOpacity, HoldPoint. `_app-tab.md` l.21 row marked built at the end. |

### The rule's tests (rewrite, no new fixture files)
- `Tests/EditMode/TopBarRuleTests.cs` (whole file): flat at max from 0 to hold (±1e-4), never rises, 0 at h, no jump > 3× the straight step below hold, the ink's colour kept; NaN/negative hold = 0 (pure fall); **planted:** `AHoldPastTheFoot_IsClampedToTheFoot` (hold 200, h 120: still 0 at 120) — I drop the clamp once, see it red, restore (logged in the report). `OverPicture` cases kept.
- `Tests/EditMode/TsTopBarTests.cs:235-253`: `Curve` asserts → `MaxOpacity`/`HoldPoint` reach `TopVolume` on that bar only, a second bar untouched (row 3); NaN back = theme.
- `Tests/PlayMode/TopBarSceneTests.cs`: `:109` count without `Curves`; `:113-138` uses the renamed page; new `TheHoldPoint_IsTheMiddleOfTheLowestElement_InEveryShape` (title, title+path, +buttons, +filters, large, 2-line large: `TopHold` within 1 px of the measured centre, row 2); new `ThePathToLine_EqualsLineToChips` (4 looks, ±1 px, and the line below every disc, row 4); `:167-221` pixel test → «flat at 93/94 % down to the hold point, then falls to nothing» (looks 0, 3); `:95-98` «filters start where the row ends» → «where the head's text ends + G».
- `PoiEditor/Tests/EditMode/SurfaceEditorNodeTests.cs:56,75`: the 2 rows in order; a write lands in the 4 cells; the ▶ opens `DemoTopBarsShapes`.
- Final selection (after the reviewer): EditMode `TopBarRuleTests`, `TsTopBarTests`, `SurfaceEditorNodeTests`, `ThemeValuesMatchTests`, `PageTopGuardTests`, `K9bKitValueTests`; PlayMode `TopBarSceneTests`, `PoiCardChromeMarksSceneTests` (reads `SolidTo`).

### Print walk (img row 7: `TestEvidence/rounds/U-KIT-TOPBAR-D/topbar.jpg`)
1. `Prints_TopBars` (`TopBarSceneTests.cs:269`) over the 4 demo pages × 4 looks, normal wall + dark interior.
2. Sheet: rec.jpg cells | Unity cell per shape (title, path, buttons, filters, large, 2-line, page scrolled 120 px), 4 looks; a tick at the measured hold point.
3. Checklist (visual-check): flat ink to the tick, no edge at the foot; text never reads through the title/path; buttons and chips float in the fade; dark not an opaque band; gap above = gap below line A; Playful = Premium values.
4. First sheet within 45 min of the first build step; self-review, then the Architect.

### Six dimensions
design: TsTopBar + TsPanelBar + TsVolume, tokens `--ts-topbar-max/-hold/-line-gap` · code: `Services/Runtime/Ui/Components/{Page,Surfaces}` · Editor: 1.2.2 ap:surf 2 rows + ▶; 1.2.6 text · data: valores.md → Theme.default.asset/.uss (kit default; same home as every 1.2.2 neighbour) · settings: none · navigation: none.

### Risks
- Moving the filters box up (G from the text, not the row foot) may put line A over the discs' foot in a title-only bar with filters (title foot ≈ row centre + 12, disc foot + 18): the new scene test asserts line ≥ disc foot; if red → G from max(text foot, disc foot).
- A display title may not wrap (TsText white-space): then the 2-line case needs `white-space: normal` on `.ts-topbar__large` (kit USS, in Paths).
- BandIn heads (dock, out of scope) get the hold for free: their band height is the client's; the pixel walk includes `top-dock` only as a look check, no client change.
- Token regeneration needs Unity (menu import + USS generator): one short editor step after compile, before any run.

### Questions (recommendation taken unless the go says otherwise)
1. **Paths miss files the plan must touch:** `tools/theme_values.py`, `TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset`, `TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss`, `proj_guides/domains/app-tab/kit.md`, `TileStories/Assets/Framework/PoiEditor/Tests/EditMode/SurfaceEditorNodeTests.cs`; and `proj_guides/EDITOR_INDEX.md` does not exist: the file is `proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md`. Rec.: add them to Paths.
2. Hold point token «auto»: a theme number cannot hold a word. Rec.: `--ts-topbar-hold` = 0 means auto (a 0 % flat run is never a real pick; Fixed is 10-90 %); keeps theme_values and the Editor's cell writer as they are.
3. App override in `design.json › theme`: today only knob cells go there; the 1.2.2 rows write the kit default in the asset. Rec.: same as the neighbours this round; an app override when a wall asks.
4. Gap token: rec. a new bar measure `--ts-topbar-line-gap` 8 px (tunable later in 1.2.5 beside the fade tail) rather than `--ts-space-2` read from C#.

## Go (Architect, 25 Dez)
Accepted: (1) Paths widened as listed above (theme_values.py, Theme.default.asset in Services/Runtime/Resources/TileStories/Themes + generated uss in Ui/Theme/Generated, kit.md, SurfaceEditorNodeTests, the real EDITOR_INDEX path). (2) `--ts-topbar-hold` = 0 means automatic; a fixed value 10-90 %. (3) Both new rows write into the theme file like the other 1.2.2 rows; no design.json override this round. (4) New bar measure `--ts-topbar-line-gap` = 8 px, above and below the separator line. (5) Row 5 has no curve row to remove (fixed in the table). Build once Unity is free.
