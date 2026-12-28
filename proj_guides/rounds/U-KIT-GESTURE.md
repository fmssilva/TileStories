# U-KIT-GESTURE · app-tab (kit) · one gesture part for every drag, pinch and carry
Size: M
Stage: build
Base: 7a8dc81e7
Paths: TileStories/Assets/Framework/Services/Runtime/Gestures/*; TileStories/Assets/Framework/Services/Runtime/Ui/Shared/TwoFingerPinch.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/SheetDrag.cs; TileStories/Assets/Framework/Services/Runtime/Ui/Path/LongPress.cs; TileStories/Assets/Framework/Services/Tests/*/*Gesture*; TileStories/Assets/Framework/Services/Tests/*/*Swipe*; TileStories/Assets/Framework/Services/Tests/*/*Pinch*; TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/ZoomPanSurface.cs; TileStories/Assets/Framework/Card/Runtime/Blocks/Media/PreviewBlockView.cs; TileStories/Assets/Framework/Card/Runtime/Blocks/Media/ModelTurntableBlockView.cs; TileStories/Assets/Framework/Card/Runtime/Blocks/Media/PanoramaBlockView.cs; TileStories/Assets/Framework/Media/Runtime/Preview/PreviewSurface.cs; TileStories/Assets/Framework/Wall/Runtime/Panel/World/PieceControlsView.cs; TileStories/Assets/Framework/Guide/Runtime/Mascot/Screen/AzuOnCardView.cs; TileStories/Assets/Framework/Guide/Runtime/Mascot/DropHomeRule.cs; TileStories/Assets/Framework/*/Tests/*/*; tools/kit_lint.py; tools/kit_lint.baseline; tools/tests/test_kit_lint.py; proj_guides/domains/app-tab/_app-tab.md; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/kit_use_audit.md; TileStories/Assets/Framework/Media/Runtime/Page/Pieces/ModelPiece.cs; TileStories/Assets/Framework/Media/Runtime/Page/Pieces/PanoramaPiece.cs; tools/kit_catalog.py; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Services/Editor/Design/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; tools/notes/Services.tsv
Baseline: kept Guide/Runtime/Mascot/Screen/AzuOnCardView.cs — G5/G7 kit gaps open (U-CL-GUIDE)
Model: Opus, medium

Goal: one kit gesture part owns every one-finger drag (slop, late capture, hand-off to the scroll), every pinch / pan frame, and every hold-then-carry. The 6 local owners call it: SwipeGrab's clients stay as they are, ZoomPanSurface (C8), the 3D / 360 preview drag and its auto-move tick (C10, through UiMotion), the Media PreviewSurface (M6), the piece size drag (X2), Azu's carry drag (G3) and his hold time (G4 → `LongPress`). A new client never writes its own pointer capture.
Replaces: the local capture / slop / pinch code in the 6 owners → migrated to the part; their own thresholds → kit tokens or the existing rules (SwipeGrabRule, PinchRule, TapRule, LongPress).
Out: gesture feel does not change (same slop, same hand-off, same pinch limits, same hold time unless a test shows the local value was a bug); no look change; the world container's piece gestures (U-WC2 rounds) keep their behaviour and only call the part if they own a local copy.
Look: n/a (behaviour part); `domains/app-tab/kit_use_audit.md` (b) gap 1 and rows C7, C8, C10, M6, X2, G3, G4.

## Pack
- Decisions in force:
  - `_app-tab.md` §2: kit first; a client never writes what the kit owns; a missing element enters the kit first.
  - U-CL-CARD-SHEET: SwipeGrab + SwipeGrabRule live in `Services/Runtime/Gestures` (GrabZone incl. swipe); that is the base of the part, extend it, never a second.
  - U-KIT-MOTION-1: UiMotion is the only motion source (auto-move ticks go through it; Reduced stops them).
  - U-HEALTH: `LongPress.DueOnLaterFrame` is the kit hold; Azu's hold reuses it.
  - Zoom: camera zoom is off; pinch acts on the item (world container decision, `world-container/_world-container.md`).
- Mockups: none (no look). Prints only prove nothing moved: before/after of the card pager, a 3D preview, the Media preview and the Azu carry.
- Owners: `Services/Runtime/Gestures/` (SwipeGrab, SwipeGrabRule, PinchRule, TapRule) · `TwoFingerPinch` · `SheetDrag` · `LongPress` · App tab: the gesture part gets a demo row on the kit page it belongs to (the plan names it; `kit.md` gets its line).
- Restrictions: the plan lists every pointer capture in Framework/ and Apps/ (search, not only the 6 rows) and says per hit: migrate here, or why not. kit_lint gets a guard: a pointer capture outside the gesture part is red (baseline for the hits left to other rounds, each with its round).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | One gesture part in `Services/Runtime/Gestures` with drag (slop, late capture, hand-off), pinch/pan and hold-carry forms; pure rules tested in EditMode | test: GesturePartTests | green, with a mutation case per form | open |
| 2 | code | The 6 owners call the part; no own CapturePointer / slop / pinch maths left in them | run: python tools/kit_lint.py | gesture guard green, baseline only names other rounds | open |
| 3 | code | Behaviour unchanged: card pager swipe, zoom-pan block, 3D / 360 drag, Media preview drag+pinch+double-tap, piece size drag, Azu carry + hold | test: the existing fixtures of each owner (the plan names them) | all green | open |
| 4 | design | Before / after prints of the 4 clients mid-gesture match | img: TestEvidence/rounds/U-KIT-GESTURE/gesture_before_after.jpg | same frames | open |
| 5 | editor | The part's demo row on the App tab (with ▶) and its line in `kit.md` | test: EditorIndexTests | node present | open |
| 6 | data | n/a: no saved data | n/a: behaviour only | | open |
| 7 | settings | Reduced motion stops the preview auto-move (through UiMotion) | test: the plan names it | green | open |
| 8 | navigation | A drag that starts on a scroll still hands off to the page scroll (no Back or path change) | test: the plan names it | green | open |

## Go
Plan `TestEvidence/rounds/U-KIT-GESTURE/plan.md` accepted (option A, one `Gesture` entry with Swipe / Press / PinchPan / HoldCarry). Q1 yes (Paths added; TimeControlView, TsCompare, TsProgress, TsVoiceRecorder, HelperMarks → U-KIT-GESTURE-2). Q2 keep the named thresholds per form. Q3 rename to `PinchPan`. Q4 baseline line added. Q5 auto-spin stops under Calm too. Build starts when U-ICONS-CARD frees Unity; take the «before» prints first.
