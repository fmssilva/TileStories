# U-WC2-8QA · world container · real-touch check of handling a piece, edge cases
Size: M
Stage: build
Base: e5866c0
Paths: TileStories/Assets/Framework/Wall/Tests/PlayMode/*; fixes only in TileStories/Assets/Framework/Wall/Runtime/{Rules/World,Panel/World}/* and Wall/Editor/WorldRows.cs, Wall/Runtime/Data/WorldData.cs (only if a default moves), Wall/Tests/EditMode/{PieceTransformRuleTests,HandlingEditorTests}.cs, PoiEditor/EditorIndex.json (Turn speed unit); TestEvidence/rounds/U-WC2-8QA/; proj_guides/domains/world-container/_world-container.md (§19 notes)
Model: Opus, medium

Goal: every way a visitor handles a piece (move, pinch, tilt, twist, 3-axis arrows, depth, snap, reset) is proven with real simulated fingers in edge cases, and anything that feels wrong is fixed in the container skeleton, not in a client.
Replaces: nothing (adds tests; fixes defects found)
Out: no look work (that is U-WC2-7 / U-KIT-HELPERS); no new features; clients untouched.
Look: `world-container/_world-container.md` §20e, §20f; state: decided behaviour, placeholder look

## Pack
- Decisions in force: `_world-container.md` §20f «Teste real de mexer na peça» and «Explicar com prints» (lines starting with those words); §19 R2 (8g) and R3 (8h) Done notes; §3 gestures always on, first finger decides.
- Mockups: wc2d m1–m12 (`proj_guides/_4.2_TileStories_Lab/lab_src/design_review/` or the review page wc2d/) for intended behaviour only.
- Owners: `PieceGestures`, `PieceTransformRule`, `WorldPiece`, `PieceGizmoView`; Editor 1.2.8 › Handling; data `app/world.json › handling`.
- Restrictions: real touches through the Input System test fixture (unity-playmode-fixture skill), no calling handlers directly; print walk is one `[Explicit("print walk")]` test run by name (U-TEST-SPEED rule); compile with tools/compile.py first.

## Go (Architect, 24 Dez)
Plan in the progress file accepted. Q1 yes (paths above) · Q2 yes, rerun PieceHandlingSceneTests + PieceTransformRuleTests · Q3 tilt in degrees per finger cm · Q4 twist magnet at 0° only (§19 R2); note 90° as an open item · speeds proof path = speeds.txt. Each defect D1–D4 is fixed only after its case fails first.

## Plan stage asks
List the cases (at least those below), the fixture/helpers you reuse, how you measure speeds, and which values become Editor-tunable. Then wait for the go.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | visitor at 45° to the wall: 1-finger drag stays on the wall plane (not perpendicular to the view) | test: PieceHandlingQaTests | green | open |
| 2 | code | sequences rotate→move→scale, scale→tilt→move, arrows→pinch→reset: no jumps (pose continuous, max step per frame bounded) | test: PieceHandlingQaTests | green | open |
| 3 | code | magnets and re-snap work after each sequence; reset restores the automatic pose | test: PieceHandlingQaTests | green | open |
| 4 | code | speeds measured: degrees per cm, inertia, scale per pinch, arrow m per cm; written to timing/speeds.txt with a recommended value each | file: TestEvidence/rounds/U-WC2-8QA/speeds.txt | values + rec | open |
| 5 | code | flat (offline) wall and Reduce motion cases | test: PieceHandlingQaTests | green | open |
| 6 | editor | speed values that need tuning are rows in 1.2.8 › Handling (existing rows reused) | test: HandlingEditorTests | green | open |
| 7 | design | prints of the real (not staged) states: place marker in front of its laid piece; bar opening above the piece when it doesn't fit below; 4 looks | img: TestEvidence/rounds/U-WC2-8QA/real_states.jpg | viewed | open |
| 8 | data/settings/navigation | n/a unless a fix touches them | n/a: verification round | | open |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
