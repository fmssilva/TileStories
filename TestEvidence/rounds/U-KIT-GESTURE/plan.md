# U-KIT-GESTURE · plan (M) · one gesture part for every drag, pinch and carry

Read: `__AI_worker.md`; round file; `context.md` (`ctx.py --round U-KIT-GESTURE --verify` fresh; L0, rules, cards Gestures, Surfaces, kit L2, ed 1.2.3); `_app-tab.md` «Plano por rondas» + «Regras de todos os ecrãs»; `kit_use_audit.md` whole (gap 1; C7, C8, C10, M6, X2, G3, G4); `ctx --level L2 ed:1.2`, `ed:1.2.7`, `ed:1.2.9`; EditorIndex 1.2.7 / 1.2.9 «Gestures (read only)»; BOARD line 7-8 (U-KIT-GESTURE).
Code read: Gestures/ (SwipeGrab, SwipeGrabRule, PinchRule, TapRule), `TwoFingerPinch`, `SheetDrag`, `LongPress`, `ZoomPanSurface`, `PreviewSurface` (Media), `PreviewBlockView` + `ModelTurntableBlockView` + `PanoramaBlockView`, `PieceControlsView`, `AzuOnCardView` (pointer, hold, carry), `DropHomeRule`, `UiMotion` / `MotionRule` (kind `3D auto-spin`), `GestureMap`, `HeaderBlockView:291`, kit_lint `OwnerRule` / baseline / `runtime_scanned`, `kit_catalog.parts()` (scans `Ui/` only).
Owners missing from the pack (read on disk; several outside Paths → Q1): `PreviewSurface`'s other clients `ModelPiece`, `PanoramaPiece` (Media); `HelperMarks`, `MediaGalleryPage` (TwoFingerPinch clients); `TsCompare`, `TsProgress`, `TsVoiceRecorder`, `AudioScrubber`, `TimeControlView` (other captures); `tools/kit_catalog.py`; `Services/Dev/ComponentGallery/`; `Services/Editor/Design/`; `PoiEditor/EditorIndex.json`.
Base: `compile.py` 0 errors in 25 projects (csproj stale on 17 moved files: a Unity refresh fixes it); `kit_lint` 0 problems, 474 known. Unity not used (U-ICONS-CARD owns it).
Conflict: BOARD line 7 counts **7** owners incl. «régua do tempo» (TimeControlView, T2); the round file names 6 and leaves it out of Paths → round file taken (newer); T2 listed below, Q1.

## 1. Every pointer capture in Framework/ and Apps/ (search: `CapturePointer(`, `PointerCaptureHelper`, `CaptureMouse`, `RegisterCallback<PointerMoveEvent>`, `Dictionary<int, Vector2>`, EnhancedTouch / `Mouse.current` / `Pointer.current`; Tests, Editor, Dev excluded)
| # | Hit | What it does by hand | Decision |
|---|---|---|---|
| 1 | Gestures/SwipeGrab.cs:116 | late capture, slop, hand-off | **the part** (drag form, API unchanged) |
| 2 | Ui/Shared/TwoFingerPinch.cs:66 | two-finger capture, span | **moves into the part** (Gestures/, same namespace: clients unchanged) |
| 3 | Ui/Components/Surfaces/SheetDrag.cs:38 | capture at touch, height | migrate: pointer → part's press form; height / velocity stay in SheetDrag |
| 4 | Card ZoomPanSurface.cs:86/92/99 (C8) | pinch, pan when enlarged, swipe page, wheel | migrate: pinch-pan form; keeps ZoomPanRule + SwipePageRule (Card) |
| 5 | Media PreviewSurface.cs:57 (M6) | drag, pinch, tap, double tap, wheel | **becomes the part's pinch-pan form** (moved to Gestures/; Q3 for its name) |
| 6 | Card PreviewBlockView (C10) | through #5; own 33 ms tick, no motion gate | client of the form; tick gated by `UiMotion` (§3 step 6) |
| 7 | Wall PieceControlsView.cs:128 (X2) | size drag on the Size key | migrate: press form |
| 8 | Guide AzuOnCardView.cs:237 (G3, G4) | capture, slop 8 → forward scroll, hold 0.35 s → carry | migrate: hold-carry form; hold = `LongPress.DueOnLaterFrame` |
| 9 | Card AudioScrubber.cs:58 (C9) | scrub capture | not here: becomes TsProgress seek (C9) → baseline `U-CL-CARD-3` |
| 10 | WallTime TimeControlView.cs:212 (T2) | ruler drag | not here (outside Paths): TsSlider in WallTime's U-CL round → baseline `U-KIT-USE-AUDIT T2`; or migrate if Q1 adds it |
| 11 | kit TsCompare.cs:109, TsProgress.cs:254, TsVoiceRecorder.cs:141 | handle drag, seek drag, hold-slide | kit parts outside Paths → baseline `U-KIT-GESTURE-2` (new S round, press / hold forms); Q1 alternative: do now |
| 12 | kit HelperMarks.cs:118-178 | TwoFingerPinch + its own finger dictionary for the midpoint | no capture; finger set → `U-KIT-GESTURE-2` (TwoFingerPinch gains `Mid` here, so it can drop its copy) |
| 13 | Wall PieceGestures, WallPanelView, FlatWallView (EnhancedTouch) | world touches, not UI Toolkit | not migrated: world container's (Out) and the flat wall's camera; they already read PinchRule / PieceTransformRule; no UITK capture, outside the guard |
| 14 | Card PoiCardHost.cs:408 `Pointer.current` | tap outside (TapRule) | not a drag; outside the guard |
| 15 | Wall/Dev Effects/OutlinePreviewFocus, DevCameraInput | dev fly camera | dev only (scan excludes Dev) |

## 2. Main choice: the part's shape
| | What | Cost / risk |
|---|---|---|
| **A (rec.)** | One folder `Services/Runtime/Gestures/` = the part; one door `Gesture` (static): `Gesture.Swipe(area, claims, leavesToParts)` → `SwipeGrab` (today's, unchanged: late capture past `SwipeGrabRule.Slop`, hand-off); `Gesture.Press(area, trickle)` → `PressDrag` (capture at touch: Started(at), Moved(from, at), Ended / Cancelled — SheetDrag, size key); `Gesture.PinchPan(area)` → `PinchPan` (from PreviewSurface: Takes, TakesOneFinger, Ready; Dragged(delta), Pinched(factor, mid), Released(travel, tap), Tapped, DoubleTapped, Ctrl+wheel, Resized); `Gesture.HoldCarry(area, hold)` → `HoldCarry` (capture at touch; moved past its slop before the hold → `Scrolled(dy)` hand-off; held → `Lifted`, then `Carried(at)`, `Dropped(at)`; `Tapped`). Under them one `Fingers` set (down / move / up / cancel / capture-out, Span, Mid, capture/release) — today 3 copies of PinchDistance and 2 of the wheel constant. Pure core `GestureRule`: the thresholds table + step functions (claim, tap, pinch factor, hold step) that the UITK wrappers only feed: EditMode-testable. `TwoFingerPinch` and `LongPress` move into the folder (same namespace, no client edit). | ~6 new small files; one folder = one guard owner; kit.md «Gestures» section |
| B | Only SwipeGrab, grown with mode flags (AtTouch, TwoFingers, Hold) | one class, many branches; hard to test per form; Azu's hand-off and the pinch do not fit a swipe |
| C | Share only drag + hold; pinch stays in its clients on PinchRule | smaller, but fails acceptance 2 (own pinch maths left in ZoomPan / Preview) |

Thresholds (feel unchanged; all named in `GestureRule`, nothing new): drag slop 10 (SwipeGrabRule), menu hold 0.5 s / slop 12 (LongPress), carry hold 0.35 s / slop 8 (Azu, from DropHomeRule.LongPressS and AzuOnCardView.Slop), tap (TapRule), double tap 0.32 s (PinchRule), wheel 12 notches per doubling. Three slops and two holds stay as they are → Q2.

## 3. Steps (each `exists:` / `none found:`)
1. **Before prints** (first Unity step, before any edit under Assets/): new `GesturePrintsTests` (AppShell PlayMode) mid-gesture: card pager mid-swipe, model_3d mid-drag, Media 3D item mid-drag + mid-pinch, Azu carried (Playful light); premium light for the rest. exists: `PoiCardPagesSceneTests.Prints_APageTurnMidGlide…`, `MediaItemPreviewSceneTests`, `AzuOnCardSceneTests` (setups reused, CardTestInput fingers).
2. **Red first**: kit_lint §25 «gesture by hand» (`OwnerRule`, owner `Services/Runtime/Gestures/`): `CapturePointer(`, `PointerCaptureHelper.`, and a finger set `Dictionary<int, Vector2>` in a file that registers UITK pointer callbacks; `test_kit_lint.py` cases (domain hit red, Gestures/ green, world EnhancedTouch file green). `GesturePartTests` (Services EditMode) written against `GestureRule`. none found: `ctx --find "pointer capture"`, `--find "gesture part"`.
3. **The part** (choice A): `Gesture`, `Fingers`, `PressDrag`, `PinchPan`, `HoldCarry`, `GestureRule`; move `TwoFingerPinch` (+ `Mid`) and `LongPress` in (git mv with .meta). exists: SwipeGrab, SwipeGrabRule, PinchRule, TapRule, LongPress.DueOnLaterFrame.
4. **Kit clients**: `SheetDrag` pointer → `PressDrag` (TakeFrom API kept: §22 regex untouched); TsSheet / TsTopBar unchanged.
5. **ZoomPanSurface** (C8): gesture code → `PinchPan { TakesOneFinger = () => Enlarged || Swipes }`; `Pinched(f, mid)` → `ZoomAbout(PinchRule.Zoom(scale, 1, f, 1, Max) / scale, mid)`; `Dragged` → `ZoomPanRule.Pan` when enlarged; `Released` → `SwipePageRule.Direction` when Swipes and not enlarged. Own dictionary, distances, wheel go.
6. **Previews** (M6, C10): `PreviewBlockView`, `ModelPiece`, `PanoramaPiece` hold the part's `PinchPan`; `PreviewSurface.cs` deleted (Q3). Auto-move: `ModelTurntableBlockView.WantsTicks` = `_autoSpin && UiMotion.Plays(Root, MotionRule.AutoSpin)`, re-asked on attach and on `UiMotion.Follow` (Reduced and Calm stand still, as the kind says; the 360 gyro poll is the visitor's own phone, not motion: kept).
7. **PieceControlsView** (X2): `Gesture.Press(Scale, trickle)` → SizeStarted / SizeDragged / SizeEnded; a cancel or lost capture now ends the drag (today `_sizePointer` stays set and SizeEnded never fires: a bug, proved by a GesturePartTests case).
8. **AzuOnCardView** (G3, G4): `Gesture.HoldCarry(_figure, GestureRule.CarryHold)`; `Scrolled(dy)` → `_scene.Scroll`; `Lifted` → PickUp (or hand-off when he does not walk), `Dropped` → Drop, `Tapped` → `TsDemoHand.Press(_home)`; its own pointer fields, Slop, hold clock and `DueOnLaterFrame` call go; `DropHomeRule.LongPressS` / `LongPress(heldS)` go (DropHomeRuleTests case moves to GesturePartTests). Shadow / marks / figure (G5, G7) untouched → Baseline kept (Q4).
9. **Baseline**: §25 lines only for #9-#12, each with its round; nothing for the 6 owners.
10. **App tab**: row «Gestures» with ▶ in **1.2.7 Effects and motion** (the shared feel library; 1.2.9's GestureMap table is Media's what-does-what): opens a new ComponentGallery page «Gestures» — a TsScroll page holding a sideways strip (swipe + hand-off), a zoom frame (pinch-pan, Ctrl+wheel in the Editor), a size key (press), a hold-carry token, each with its thresholds as words; kit parts only. `kit_catalog.py` gets a «Gestures» section (fixed entry list, like «World container») → kit.md regenerated. EditorIndex node + row drawer in `Services/Editor/Design/` (skill editor-rows: one real test for ▶).
11. **Docs**: `kit_use_audit.md` gap 1, C7, C8, C10, M6, X2, G3, G4 → done; `_app-tab.md` plan line; tools/notes Services.tsv row for Gestures/ updated.
12. **After prints** (same fixture) → `gesture_before_after.jpg` (before | after, 4 clients); self-review; «ready for review» → reviewer → final run of §4's selection once; `round_check U-KIT-GESTURE --compile`.

## 4. Acceptance (proofs)
| # | Dimension | Proof |
|---|---|---|
| 1 | code | `GesturePartTests` (EditMode): swipe (exactly the slop does not claim — kills `>` → `>=`), press (cancel ends — kills the missing cancel), pinch-pan (factor = span / last span about the middle; one finger only when taken; tap vs drag by TapRule), hold-carry (due on a later frame; slop before the hold hands off, never both). One mutant per form run once in Unity, named in the report. |
| 2 | code | `kit_lint.py`: §25 green; baseline holds only #9-#12 (U-CL-CARD-3, U-KIT-USE-AUDIT T2, U-KIT-GESTURE-2) |
| 3 | code | pager / swipe: `PoiCardPagesSceneTests`, `KitMotionTapTests` (stops sheet swipe zone), `PoiCardTapZoomTests`; zoom-pan: `PoiCardTapZoomTests` (lightbox, zoom image), `ZoomPanRuleTests`; 3D / 360: `ModelTurntableGalleryTests`, `PanoramaGalleryTests`, `PoiCardModel3DSceneTests`, `PoiCardPanoramaSceneTests`; Media preview: `MediaItemPreviewSceneTests`; gallery pinch: `MediaGallerySceneTests.Pinch_TogetherGivesMoreColumns…`, `HelpersOwnerTests`; sheet drag: `PoiCardSheetDragSceneTests`, `AppPathSceneTests.OffTheRoot_ARealDragDownAtHalf…`; hold: `LongPressFrameTests`, `ItemBackTapSceneTests`, `AppPathSceneTests.LongPressBack…`; piece size: `PieceHandlingSceneTests`; Azu: `AzuOnCardSceneTests`, `DropHomeRuleTests`; rules: `PinchRuleTests`, `TapThresholdTests`, `CardGlyphAndReadingRulesTests` |
| 4 | design | `img: gesture_before_after.jpg` (4 clients, same frames) |
| 5 | editor | `EditorIndexTests` (node `1.2.7 › Gestures`, ▶ real test) + kit.md «Gestures» line (`kit_catalog --check`) |
| 6 | data | n/a: no saved data |
| 7 | settings | `ModelTurntableGalleryTests.AutoSpin_StandsStillUnderReducedAndCalm_TurnsWhenMotionComesBack` (new) + `PoiCardModel3DSceneTests.LampReligious_HeaderTurntable_StandsStillUnderReduceMotion…` |
| 8 | navigation | `PoiCardPagesSceneTests.AVerticalDragScrollsThePage_AndNeverTurnsIt…`, `PoiCardTapZoomTests.AVerticalDrag_OnTheZoomImageAtOneX_ScrollsTheStack` (new), `AzuOnCardSceneTests.LongPress_…_ADragWithoutIt_Scrolls` |

## 5. Dimensions
- **design**: n/a look; the part's demo page uses kit parts only; prints prove no frame moved.
- **code**: Services/Runtime/Gestures (the part), SheetDrag; Card ZoomPanSurface, PreviewBlockView, ModelTurntableBlockView; Media Preview (+ ModelPiece, PanoramaPiece type only); Wall PieceControlsView; Guide AzuOnCardView, DropHomeRule; kit_lint §25.
- **editor**: new row 1.2.7 «Gestures» ▶ (demo page); 1.2.9 «Gestures (read only)» unchanged.
- **data**: n/a.
- **settings**: Reduce motion / Calm through `UiMotion` (kind `3D auto-spin`); no new key.
- **navigation**: no path or Back change; the hand-off to the page scroll is kept (row 8).

## 6. Questions (recommendation taken if no answer)
- **Q1 Paths**: add `Media/Runtime/Page/Pieces/ModelPiece.cs`, `PanoramaPiece.cs` (type name only), `Media/Runtime/Preview/PreviewSurface.cs` (delete), `tools/kit_catalog.py`, `Services/Dev/ComponentGallery/*` (new page), `Services/Editor/Design/*` (row), `PoiEditor/EditorIndex.json`, `tools/notes/Services.tsv`. **Rec.: yes.** TimeControlView (T2) and TsCompare / TsProgress / TsVoiceRecorder / HelperMarks: **rec. not now** → U-KIT-GESTURE-2 (S, right after; each has its own fixtures that would widen this run).
- **Q2 Thresholds**: keep slop 10 / 12 / 8 and hold 0.5 / 0.35 as named per form (rec.; feel unchanged per Out) or unify (a feel change: only after a device session).
- **Q3 Name**: `PreviewSurface` → `PinchPan` in Gestures/ (rec.: named by what it does; 2 one-line edits in Media) or keep the name `PreviewSurface` moved to Services (zero client edits, a Media word in the kit).
- **Q4 Baseline**: AzuOnCardView's 2 lines (§8 `--ts-glass-shadow`, §9 class) need G5 / G7 kit gaps → the round file needs `Baseline: kept Guide/Runtime/Mascot/Screen/AzuOnCardView.cs — G5/G7 kit gaps open (U-CL-GUIDE)`. Rec.: Architect adds it.
- **Q5 Calm**: the block's Auto Spin stops under Calm too (the `3D auto-spin` kind says off in Calm; the header already does). Rec.: yes, it is the decided kind, not a new rule.
- Note: `HeaderBlockView:291` gates auto-spin at bind by hand; redundant after step 6 → U-CL-CARD-3 (not in Paths).

## Build notes: old vs new per owner (git diff HEAD, review follow-up)

| owner | slop / hold | button filter | capture timing | cancel / lost capture | same? |
|---|---|---|---|---|---|
| SheetDrag (Press) | none / none | left only (`evt.button != 0` → `leftOnly: true`) | at touch-down, trickle when `beforeItsButton`, own-only kept | old: cancel and lost capture left the drag open; new: both end it (`End()`) | values same; cancel is the fix |
| PieceControlsView size (Press) | none / none | none (`leftOnly: false`) | at touch-down, trickle, not swallowed (`Swallows = false`) | old: none; new: cancel / lost capture → `SizeEnded` | values same; a second finger is now ignored (old took any down) |
| ZoomPanSurface (Pinch) | swipe turn `SwipePageRule.Direction` on release; Ctrl wheel 12 notches per doubling | none | one finger captured only if enlarged or swipes (`TakesOneFinger`); 2+ fingers all captured | old: cancel lifted the finger; new: cancel, lost capture and detach lift it | values same; pinch factor now raw, clamped by `ZoomPanRule.ZoomAbout` as before |
| PreviewBlockView, ModelTurntable, Panorama (Pinch) | Ctrl wheel 12; double tap `PinchRule.DoubleTapSeconds`; tap `TapRule` | none | every finger at down (default `TakesOneFinger`), teaser takes none (`Takes`) | as ZoomPan | same; auto-spin now gated by `UiMotion.Plays(AutoSpin)` (Q5: off under Calm too) |
| Media ModelPiece / PanoramaPiece (Pinch, was PreviewSurface) | as above | none | as above | as ZoomPan | same code moved; `Pinched` gains the middle point |
| AzuOnCardView (Carry) | slop 8 (`Slop` → `GestureRule.CarrySlop`), hold 0.35 s (`DropHomeRule.LongPressS` → `GestureRule.CarryHold`), lifts on a later frame (`LongPress.DueOnLaterFrame`) | none | at touch-down when seen (`Takes = _seen`) | old: cancel / lost capture ended the press and, if still, pressed his home button; new: they end it without a tap (review L1); another finger's cancel is ignored | values same; no-carry (Premium) still hands off like the old `_scrolling = true` |

Review B2 also adds lost capture and detach to every form (SwipeGrab, PressDrag, PinchPan, TwoFingerPinch, HoldCarry). Proof: `GestureFormsTests` (PlayMode, real touch events), one mutant per form red (Swipe detach, Press capture-out, PinchPan capture-out, TwoFingerPinch capture-out, HoldCarry tap-on-cancel). Not changed (review finding 4, LATER): a finger PinchPan did not take and the page's scroll then took is kept until its id comes back, as in the old ZoomPanSurface.
