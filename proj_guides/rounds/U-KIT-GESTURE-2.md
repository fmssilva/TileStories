# U-KIT-GESTURE-2 · app-tab (kit) · the kit's own parts and the time ruler call the gesture part
Size: S
Stage: build
Base: 01dd9baec
Paths: TileStories/Assets/Framework/Services/Runtime/Gestures/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsCompare.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsProgress.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceRecorder.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/HelperMarks.cs; TileStories/Assets/Framework/WallTime/Runtime/Control/Screen/TimeControlView.cs; TileStories/Assets/Framework/Services/Tests/*/*Gesture*; TileStories/Assets/Framework/Services/Tests/*/*Compare*; TileStories/Assets/Framework/Services/Tests/*/*Progress*; TileStories/Assets/Framework/Services/Tests/*/*Voice*; TileStories/Assets/Framework/Services/Tests/*/*Helper*; TileStories/Assets/Framework/WallTime/Tests/*/*; tools/kit_lint.py; tools/kit_lint.baseline; tools/tests/test_kit_lint.py; proj_guides/domains/app-tab/_app-tab.md; proj_guides/domains/app-tab/kit_use_audit.md
Model: Opus, medium

Goal: after U-KIT-GESTURE, the last hand-written pointer captures leave the kit and WallTime: TsCompare (divider drag), TsProgress (scrub), TsVoiceRecorder (hold to record), HelperMarks (its own finger set) and the time ruler (TimeControlView, audit T2) call `Gesture` (Swipe / Press / PinchPan / HoldCarry). Two follow-ups of U-KIT-GESTURE ride along: a finger that another element captured is dropped from the pinch frame (a scroll-then-pinch at 1x), and the §25 guard also catches `CaptureMouse`.
Replaces: the local captures in those 5 files → `Gesture` forms; their §25 baseline lines → deleted. AudioScrubber stays for U-CL-CARD-3 (its line stays).
Out: feel unchanged (same slop, hold, hand-off) except the one decided change below; no look change; the time ruler's track, fill and tick words stay (TsSlider move is WallTime's U-CL round, T2 look).
Look: n/a (behaviour); `domains/app-tab/kit_use_audit.md` gap 1, row T2; `TestEvidence/rounds/U-KIT-GESTURE/plan.md` §1 (the hit list) and `## Build notes` (old-vs-new table).

## Pack
- Decisions in force:
  - U-KIT-GESTURE (closed 01dd9baec): one door `Gesture` in `Services/Runtime/Gestures`; values per form stay named in `GestureRule`; a cancel or lost capture ends every form and never taps.
  - Architect, 28 Dez (his rule «continue with the recommendation»): drop from the pinch frame a finger that another element captured (U-KIT-GESTURE finding 4) — the only feel change; §25 catches `CaptureMouse` too.
  - `_app-tab.md` §2: kit first; a client never writes what the kit owns.
- Mockups: none. Prints only prove nothing moved: before/after of TsCompare mid-drag, the voice recorder held and the time ruler mid-drag, on their App tab demo pages / the wall.
- Owners: `Gesture` + `GestureRule` + `Fingers` · the 5 files above · kit_lint §25.
- Restrictions: the old-vs-new values for each migrated file go in the build notes, as in U-KIT-GESTURE.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | TsCompare, TsProgress, TsVoiceRecorder, HelperMarks and TimeControlView call `Gesture`; their §25 baseline lines are gone (only AudioScrubber's stays) | run: python tools/kit_lint.py | §25 green, 1 baseline line | open |
| 2 | code | §25 flags a planted `CaptureMouse` | test: tools/tests/test_kit_lint.py | red on the planted case | open |
| 3 | code | A finger captured by another element leaves the pinch frame; a following pinch at 1x does not jump | test: GestureFormsTests | new case green, mutant red | open |
| 4 | code | Each migrated part keeps its behaviour (its existing fixtures, the plan names them) | test: the named fixtures | all green | open |
| 5 | design | Before / after prints of TsCompare, the recorder and the time ruler mid-gesture match | img: TestEvidence/rounds/U-KIT-GESTURE-2/gesture2_before_after.jpg | same frames | open |
| 6 | editor | n/a: the Gestures row (1.2.7) already exists | n/a: no Editor change | | open |
| 7 | data | n/a: no saved data | n/a: behaviour only | | open |
| 8 | settings | n/a: no visitor choice | n/a: no visitor choice changes | | open |
| 9 | navigation | A drag on the time ruler or the compare divider still does not scroll the page; a vertical move still scrolls | test: the plan names it | green | open |
