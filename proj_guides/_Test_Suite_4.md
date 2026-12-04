# Test Suite Review 4 -- EditMode back toward 6 min (T2)

Why: M3b part 3's CORE ran the full EditMode suite in 11.5 min (3058 tests); CORE was 14.5 min against the 15 cap.

## 1. Cause
- **The POI Editor's scope bar walked every document by reflection on every IMGUI event.** `ScopeBar.Empties` -> `ScopedFields.Values`
  re-read each type's fields and built each field's declaration key (`AssemblyQualifiedName`) per object, per event. Since M2a3 part 3 the
  texts are word cells, so the walk reaches every place's card: 74 ms per walk on the LivingRoom, about 88 ms per repaint (300 places:
  about 900 ms). Every test that drives the window paid it; every window fixture slowed 2-3x from M2a3 part 3 on.
- A finished measuring instrument ran in every suite (`TheShell_300Places_MsPerRepaint`, 89.5 s).
- Live Play Mode fixtures waited fixed frames and fixed seconds. Play Mode with Unity behind runs about 24 frames/s (measured: 95 frames in
  3.9 s), so `Frames(20)` = 0.8 s per edit.

## 2. Ranking before -> after (s, full EditMode)
| # | fixture | before s (share) | tests | run A s | run B s | why slow |
|---|---|---|---|---|---|---|
| 1 | EditorPartRegistryTests | 89.6 (13.0 %) | 11 | 0.2 | 0.2 | the 300-places instrument |
| 2 | WallOnTapComposeRuleTests | 55.9 (8.1 %) | 11 | 51.1 | 50.7 | 2.9 M resolves (Lab-parity contract) |
| 3 | StoryEditorTabTests | 45.8 (6.6 %) | 12 | 17.3 | 17.9 | window paints (scope walk) |
| 4 | LivePlayModePlacesTests | 45.1 (6.5 %) | 4 | 23.4 | 22.8 | Play entry, 1.5 s renders and settles |
| 5 | LivePlayModeStoryEditorTests | 42.5 (6.2 %) | 2 | 29.1 | 28.5 | Play entry, fixed frames |
| 6 | DetailCardEditorTabTests | 37.7 (5.5 %) | 61 | 25.1 | 35.4 | window paints; history snapshots |
| 7 | LivePlayModeCardTests | 29.0 (4.2 %) | 5 | 25.2 | 27.1 | Play entry, fixed frames |
| 8 | ScopeBarTests | 27.7 (4.0 %) | 8 | 7.9 | 8.3 | window paints (scope walk) |
| 9 | BlockTemplateEditorTabTests | 26.2 (3.8 %) | 10 | 8.0 | 12.0 | window paints (scope walk) |
| 10 | LiveSyncFieldMatrixTests | 25.8 (3.7 %) | 122 | 27.2 | 28.2 | 122 cases, a wall load each (contract) |
| 11 | LivePlayModeNavigationBarTests | 23.6 (3.4 %) | 2 | 19.7 | 24.2 | Play entry, fixed frames |
| 12 | EditorRowDrawersTests | 17.1 (2.5 %) | 9 | 7.2 | 8.8 | window paints (scope walk) |
| 13 | ProfilesEditorTests | 16.2 (2.3 %) | 4 | 6.2 | 6.0 | window paints (scope walk) |
| 14 | LivePlayModeCardSectionsTests | 12.5 (1.8 %) | 1 | 10.5 | 9.9 | Play entry, fixed frames |
| 15 | LivePlayModeCardLocateTests | 10.4 (1.5 %) | 1 | 11.9 | 10.8 | Play entry, fixed frames |
| 16 | NavigationBarEditorTabTests | 9.9 (1.4 %) | 7 | 4.4 | 4.9 | window paints (scope walk) |
| 17 | LodZoomLiveSyncTests | 9.9 (1.4 %) | 40 | 8.6 | 8.6 | 40 cases, a wall load each (contract) |
| 18 | WallDataStoreTests | 8.6 (1.2 %) | 12 | 8.6 | 8.9 | byte-identical saves on disk |
| 19 | DrawingNeverWritesTests | 8.5 (1.2 %) | 4 | 5.4 | 8.6 | window paints (scope walk) |
| 20 | CardStarterEditorTabTests | 8.5 (1.2 %) | 6 | 3.4 | 4.3 | window paints (scope walk) |
| 21 | EditorPopupTests | 8.2 (1.2 %) | 12 | 6.4 | 8.4 | popup windows |
| 22 | CardLocateEditorTabTests | 7.5 (1.1 %) | 2 | 2.5 | 4.3 | window paints (scope walk) |
| 23 | WallDataValidatorTests | 5.5 (0.8 %) | 13 | 5.8 | 5.7 | validator over the wall files |
| 24 | PacksEditorTests | 5.4 (0.8 %) | 3 | 2.6 | 2.2 | window paints (scope walk) |
| 25 | ReferenceCardTests | 5.1 (0.7 %) | 6 | 5.3 | 5.6 | golden card builds |

- Before: 691.1 s = 11.5 min (3058 tests, 2 failed, 3 skipped). Run A: 413.2 s = 6.9 min; run B: 460.0 s = 7.7 min (3058, 0 failed, 4 skipped each; same tree, the machine under the Lab lane's load). The top 25 were 84 % of the run before.
- CORE: 14.5 -> about 10.5 min (PlayMode `Core` 93/0 in 3.1 min, then the full EditMode run).
- Window fixtures went back to their pre-M2a3-part-3 times (ScopeBar's slowest test: 3.2 s before M2a3 part 3, 10.9 s at M3b part 3, 3.3 s now).

## 3. Changes (every guarantee kept)
| change | guarantee | kept by |
|---|---|---|
| `ScopedFields`: each type's fields and declarations read once (`PlanOf`); paths built only for what can hold a declared field. Editor code, outside the brief's "test files only": the root cause (74 -> 6 ms per walk, same 588 fields) | the bar counts every set declared field's empty cells | `ScopedFieldsTests`, `ScopeBarTests`, `EditorRowDrawersTests` unchanged and green |
| `TheShell_300Places_MsPerRepaint` runs only while `TestEvidence/editor/MEASURING` exists (`40` §3) | none in the suite: an instrument (asserts ms > 0) | the instrument itself, on demand |
| `WallOnTapComposeRuleTests.EveryPickableCombination`: each plan's line hashed as read (FNV-1a over the same characters, no StringBuilder) | every one of the 2,903,040 plans answers as the Lab (digest), keeps its body, breaks no need, names every change | the same test, same digest, same checks. A parallel version was measured slower (Mono's allocator): dropped |
| `LivePlayModePlacesTests`: renders only while `TestEvidence/Wall/RENDERS` exists; `Settle` ends when the shown markers hold still 0.3 s (cap: the old 1.5 s) | add / move / delete / undo reach the running wall; settled after = settled before | the same asserts; renders are for the eye (no assert but "written") |
| Live Locate, Navigation Bar, Sections: `Frames(20)` after an edit -> `PoiEditorWindowHost.UntilPlayShows(<the next assert's condition>, 20)` | each edit and each Ctrl+Z reaches the open card | the same asserts after each wait; cap = the old frame count |
| `AppStudyTests.TheEditorsStamp_...`: the composed session is put back | no later fixture reads a test's session | itself |
| `EditorPartRegistryTests`: the index's `builtBlocks` pin takes M3b (the Architect's 80061cf) | the index's built blocks | itself |
- Removed or merged: none. Skipped +1 (the measurement).

## 4. ScopeBar `WhileTheAppRuns...` (red in 4 of the last 7 full runs, green alone)
- Two symptoms in the saved XMLs: line "the app's profile took the bar's picks" (m3b2) and "the bar followed the app's pick" (m3a, m3b, m3b3).
- Not reproduced this round: green in every full run (3), before and after the changes above.
- Found and closed: `AppStudyTests` left its composed `AppMetrics.Session` in the static (seen after a run: stamp "1.0.0 (0)").
- Not confirmed as the cause. Candidates the code allows: a mutated default theme table (the mode dimension without "dark" makes `Valid`
  put the bar back), the study session's adaptation off (the profile reads defaults). The two asserts now print the shared state they read
  (session, service identity, profile, resolved options, scope, the bar's statics, the modes offered, editors open): the next red names it.

## 5. Left (next cheapest)
- `WallOnTapComposeRuleTests` 50 s: the Lab-parity contract; `OnTapComposeRule.Resolve` itself is about 60 % (runtime, out of scope). A
  cheaper proof needs a second Lab digest over a stratified subset (the Lab exporter `_compile_check/export_lab_compose.js`).
- Live Card (27 s) and Story Editor (28 s): about 250 fixed frames; same `UntilPlayShows` pattern, each wait's condition from its assert.
- `LiveSyncFieldMatrixTests` (122 cases): one `TestWall.Load` (41 ms) per case; a per-fixture load + JSON copy (8 ms) saves about 4 s.
- `DetailCardEditorTabTests.EveryCardSettingsField...` 8 s: the window history's whole-config snapshots (Editor code).
