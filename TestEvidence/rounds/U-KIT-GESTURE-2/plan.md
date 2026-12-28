# U-KIT-GESTURE-2 · plan (S) and build notes

## Plan (5 lines)
1. exists: `Services/Runtime/Gestures` (Gesture, PressDrag, PinchPan, TwoFingerPinch, Fingers, GestureRule). TsCompare, TsProgress, the time ruler → `Gesture.Press`; the recorder → a handed press (`Gesture.Handed` + `PressDrag.Take`: the mic's down is the ask bar's, the drag is the recorder's); HelperZoom's finger set → `TwoFingerPinch.Mid`.
2. PinchPan: at each touch-down a finger another element holds (`panel.GetCapturingElement`) is lifted from the frame (finding 4). PressDrag.Cancel now also releases its capture (the recorder's close used to).
3. kit_lint §25 also reads `CaptureMouse(` and `MouseCaptureController.`; test_kit_lint case.
4. Prints: `GestureClientPrintsTests.Prints_GestureMid` (compare mid-drag + recorder held, one panel) and `TimeControlSceneTests.Prints_GestureMid` (ruler mid-drag, LivingRoom), before = old code, after = new.
5. Fixtures: GestureFormsTests (+ new case), GesturePartTests, TsVoiceRecorderViewTests, TimeControlSceneTests, MediaItemPageSceneTests.ThenAndNow, CardGalleryTests.BeforeAfter (stack does not scroll), MediaItemTimeSceneTests, ShowFrameSceneTests (Helpers zoom pinch), PoiCardTapZoomTests (PinchPan at 1x).

## Build notes: old vs new per owner

| owner | slop / hold | button filter | capture timing | propagation | cancel / lost capture | same? |
|---|---|---|---|---|---|---|
| TsCompare (Press) | none | old: mouse non-left skipped; new: `leftOnly` (button 0; touch is 0) | at touch-down, follows from the down | down, move, up stopped (as before) | old: none (Dragging stayed true until an up); new: ends the drag | values same |
| TsProgress seek (Press) | none | none (`leftOnly: false`) | at touch-down, Touched at down and every move | old: only the down stopped; new: down, move, up stopped (captured finger: the page never saw them) | old: capture-out cleared the flag; new: the same through Cancelled | values same |
| TsVoiceRecorder (Handed press) | the recorder's own (VoiceRecorderRule.HoldS, cancel / lock targets) | n/a (the ask bar's mic gives the down) | captured at `Begin` (`Take`), as before | old: move / up not stopped; new: stopped | old: capture-out → Up when Pressed or held; new: the same through Cancelled; the close releases the capture (`Cancel`) | values same |
| HelperZoom (TwoFingerPinch) | n/a | n/a | the pinch's own two fingers | n/a | the pinch's (ends on lost finger) | midpoint = the first two fingers' middle (old copy: same), no finger: the frame's centre (same); wheel 12 notches = `GestureRule.WheelFactor` (same) |
| TimeControlView ruler (Press) | old `< 6f` sideways → new `< GestureRule.RulerSlop` (6) | none (`leftOnly: false`) | at touch-down | none stopped (`Swallows = false`, as before) | old: none; new: a cancel ends the drag (no sweep) | values same |
| PinchPan (all its clients) | — | — | a finger another element captured is lifted at the next touch-down | — | — | **the one decided change**: a scroll-then-pinch at 1x no longer pinches with the scroll's stale finger (no jump) |
