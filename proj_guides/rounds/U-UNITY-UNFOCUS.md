# U-UNITY-UNFOCUS · tooling · Unity stays behind the developer's apps during test runs
Size: S
Stage: build
Base: 64b94e4
Paths: TileStories/Assets/Framework/TestKit/Editor/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; TileStories/Assets/Framework/Services/Editor/Design/SurfaceRows.cs; TileStories/Assets/Framework/PoiEditor/Editor/POIEditorToolWindow.cs; .claude/hooks/unity_focus_guard.py; proj_guides/rounds/U-UNITY-UNFOCUS.md; TestEvidence/rounds/U-UNITY-UNFOCUS/*
Model: Sonnet, medium

Goal: Unity never comes to the front by itself while agents run tests. The developer keeps working in other apps.
Replaces: nothing; adds one Editor-load setting and closes two code paths that open windows focused.
Out: the MCP package itself (its screenshot / Scene view calls are already denied by `.claude/hooks/unity_focus_guard.py`; the log shows no denial since 23 Dez, so agents no longer call them).

## Pack
- What is known (Architect, 24 Dez):
  - MCP side is covered by the hook (`manage_scene`/`manage_camera` screenshots, `GetWindow`/`Focus`/`Window/...` menus in `execute_code`/`execute_menu_item`).
  - Main suspect left: **entering Play mode** in PlayMode test runs. The Game view's «Enter Play Mode» behaviour is «Play Focused» by default; focusing the Game view can activate the whole Unity window on Windows.
  - Project code that opens windows focused: `POIEditorToolWindow.ShowWindow` (`GetWindow` + `Show`, line ~268; menu only) and `SurfaceRows.cs:141` (`ExecuteMenuItem("Window/General/Game")`, an Editor row ▶). Both are user-clicked, but a test that clicks them would steal focus.
- Do:
  1. Verify by reflection in this Unity (6000.3) what the Game view's play-mode behaviour field is called (e.g. `PlayModeView` / `GameView` `enterPlayModeBehavior`, values PlayFocused / PlayMaximized / PlayUnfocused). Do not guess the API.
  2. `[InitializeOnLoad]` Editor script in TestKit/Editor: when tests run (or always in this project, decide and say why), set every Game view to **Play Unfocused**. No window is opened or focused to do it.
  3. `SurfaceRows`: open the Game view through `TileStories.Editor.UnityBehind` (unfocused) instead of the raw menu. `POIEditorToolWindow`: leave the menu path (the developer clicks it), but any test path must use `UnityBehind`.
  4. Guard: extend the existing raw-window guard (or add one in TestKit/EditMode/Guards) so `ExecuteMenuItem("Window/` and `GetWindow`+`Show` outside `UnityBehind` / menu-attributed methods fail.
  5. Hook: add `run_tests` advice only if you find a parameter that matters; otherwise leave the hook as is.
- Skills: unity-test-run, unity-playmode-fixture.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | Game view play-mode behaviour is Play Unfocused after domain reload; set without opening/focusing a window | test: GameViewUnfocusedTests | green | |
| 2 | code | no raw window-opening call outside UnityBehind / menu methods | test: the window guard | green | |
| 3 | design | n/a: tooling | n/a: tooling | n/a | |
| 4 | editor | SurfaceRows ▶ still shows the Game view (unfocused) | test: existing SurfaceRows/Components editor node test | green | |
| 5 | data | n/a: tooling | n/a: tooling | n/a | |
| 6 | settings | n/a: no visitor key | n/a | n/a | |
| 7 | navigation | n/a | n/a | n/a | |

Not provable by test: whether Windows still raises Unity. The report says so; the developer confirms on the next PlayMode run.
