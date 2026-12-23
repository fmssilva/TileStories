---
name: unity-playmode-fixture
description: Writing a TileStories PlayMode or real-click Editor test that never depends on focus or window size - input settings, the pinned frame, demo-wall pins, isolated visitor state, relative measures, IMGUI ticks, no windows left. Must-read at STEP 1 of every Unity block.
---

# PlayMode fixture (worker)
- The developer works in other apps during runs: focus- or window-dependent = broken, not flaky. What to test: `40` §2.

## Input and focus
- **Real input ignores focus:** on a copy of `InputSystem.settings` (restored in TearDown): `editorInputBehaviorInPlayMode = AllDeviceInputAlwaysGoesToGameView` + `backgroundBehavior = IgnoreFocus`. Use the shared helper (`PoiCardTapZoomTests.AddFinger`); never copy.
- **Drag ≠ stack distance** (~1.7×, grows with hold): assert the outcome (section reached, block in view, chrome hid), never pixels.
- **Editor gesture = one editor tick:** send the whole gesture with `PoiEditorWindowHost.PaintNow` between events, never one event per `yield` (`ConfigUndoGroupingTests`). Read IMGUI state inside the window's `OnGUI` (`keyboardControl` is per window).

## The frame
- **One frame per run: 390×844,** pinned by an assembly `[SetUpFixture]` (`FixedFrameForTheRun.cs`; `LivingRoomFixedFrameForTheRun.cs`; a new PlayMode assembly adds its own). Fixtures never re-pin. Fixed Game view size (`CardTestInput.FixedGameViewSize`), not a RenderTexture (`PixelAt` needs the Game view).
- Desktop-view subject: `using var f = new CardTestInput.FixedGameViewSize(1280, 720);` (`LodWallSceneTests`).
- Fails only after an Editor layout change → the fixture is wrong.

## Framework, not demo wall
- Scene fixtures start from `SearchSceneFixture.SetUp` pins (LOD off, framework-default navigation; wall's own in `ShippedNavigation`). EditMode nav rows: `ShippedWall.WithFrameworkNavigation()`. Subject is the wall's choice → push it back (`PoiCardPaintingSceneTests`). New differing wall setting → pin it there, never re-baseline.
- **Visitor state isolated:** only via `DeviceStateStore.Current` (`IsolatedVisitorState` per run; fresh per test in `SearchSceneFixture`). Never touch PlayerPrefs (`VisitorStateIsolationTests`).

## Measure relative
- Offsets from the element's own rest position (`DisplacementLabelTests`).
- Card taps: `CardTestInput.TapInReach` (bar + Locate float over the stack foot). `TapInView` only where nothing floats. Read scroll after `IntoReach`.
- Colours as seen: `ThemePixelSet.SeenOverBackdrops`, `RingContrast`.
- Empty spot = empty under a finger (22 px, `IsEmptyAround`).
- Scroll tests assert the stack really scrolls.

## Windows and captures
- `window.Close()` (never only `DestroyImmediate`), then check `Resources.FindObjectsOfTypeAll<EditorWindow>()`. Captures and runs never overlap. Blank windows are safe to close.
- Neighbour panel in captures → reset the layout inside the print test with the `UnityBehind` helper (the focus hook blocks every `Window/` menu).
- Driving the POI Editor via `execute_code`: `TileStories.Editor.EditorAutomation.Begin("mcp")` first (questions answer Cancel and log, notices stay queued, popups and file panels open nothing); before `End()`, clear the notice queue (`EditorNotice.Clear`, internal: reflection) or the load's notice opens. A popup test sets `EditorPopup.ShowWhileUnattended` only around the popup it opens. Split long scripts (CodeDom null-message failures).
- Focus regression: tick TileStories > Dev > Record Test Runs → `TestEvidence/Harness/TestRunRecorder_report.txt`.

- A test pick in an Editor window rides on an `ExecuteCommand` event (focus-free), never `MouseMove` (needs `wantsMouseMove`).