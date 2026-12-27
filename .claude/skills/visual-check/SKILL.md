---
name: visual-check
description: TileStories prints before tests - capture methods, the numbered falsifiable checklist with design questions, four device formats, Phase A/B recipes, Edit Mode tooling parity, Unity covered. Must-read at STEP 1 of every Unity block.
---

# Visual check (worker)
Rules: `40` §1, §5.

## 1. Visual walk (after compile, BEFORE any automatic test; a gate)
- **Every action:** press each button and sub-button, open each state (open, selected, empty, loading, error, long text); each state appears in the walk's grid. Not "it renders": what happens when pressed?
- **Every variant,** deepest on the likely finals (the defaults per style): Premium / Playful × light / dark.
- **Four formats:** phone + tablet × portrait + landscape (§3).
- **Lab:** by stage (`lab-round` §1). **Unity:** every variant the looks + formats round decided.
- **Every Editor row of the element** and of its sub-parts: change it, its state appears in the walk's grid: the effect shows at once? Any option pickable with the others adjusting, never blocked by a side effect? A row with no visible effect = defect or delete. Too many rows = say which to drop.
- **Judge each print as a designer** against `30` §3 (references §3.1, looks §3.2); Premium never a dark blob or two boxes that read as a broken design:
  - spread and grouping: nothing piled up, nothing covering text, related things together, equal gaps;
  - scrim: the lightest that keeps 4.5:1, a smooth ramp; in light mode try a light scrim + dark text;
  - **the critical eye:** would this print pass in a top-tier modern app (Premium and Playful each in its own mood)? Name the weakest thing on each print (flat, dated, cramped, generic) and fix it at its kit owner, or flag it in the report with a proposal; «it renders» is never the bar;
  - one focal point; nothing clipped; contrast on the real pixels (`30` §3 glass rule); targets ≥ 44 pt;
  - UX along the flow: can the visitor see the state, find the action, leave, go back, stop, undo? Pieces over pictures light (glass), not black boxes.
- **Fix and recapture until each print is good.** A print you would not ship = not done. Unsure between two = both printed side by side, the question in the report.
- **Report table (no table = round sent back):** action or row | variant | format | print | verdict | fixed or open.
- **Unity skin speaks the mockup's language** (the one home of this gate): the reference is the decided mockup prints (+ validated looks/formats prints), never the Lab, never your idea.
  - **Side-by-side sheet per screen: mockup print | Unity print.** Judge hierarchy, material, colour, light. Each difference is (a) not built yet → which block, or (b) wrong → fixed at its kit owner before commit. Sizes and spacing are not differences; they go through tokens.
  - **Floors, measured:** text ≥ 4.5:1 (7:1 for Guide main text and bar labels); edges ≥ 3:1 or equal to the mockup; nothing clipped or overlapping; page structure and function unchanged.
  - The language can't match (missing piece, conflict) → stop, both prints side by side, a question via the Architect.
  - The Architect opens the sheet before anything is shown or committed.
- Only then tests: they pin the accepted look and add the edge cases; tag core / full (`40` §2).

## 2. Checklist
- Numbered falsifiable claims, each answered with what you see:
  > 1. "religious": filled circle, not a square? [yes/no: shape seen]
  > 2. Model preview fills most of its frame? [yes/no: fraction]
- Always the design questions: fills its frame? hierarchy at 390 px? finished product? ("Renders" once passed previews at 1/5 of their stage.)
- Holistic "looks correct" = not done; redo item by item.
- One capture per labelled grid, not per item. **One print walk per round:** one `[Explicit]` test loops looks × formats (`CardTestInput.FixedGameViewSize` per format) × states in one Play session, writes one grid per look, and runs in the same job as the feature fixtures.

## 3. Four formats
- Phone 390×844 + 844×390; tablet portrait + landscape (breakpoints `30` §3.6). Per tier: `40` §5.
- Tablet minimum: phone layout centred at max width doesn't break.

## 4. Capturing
- Game view: the round's print-walk test (ScreenCapture inside the PlayMode test, via `run_tests`) → `TestEvidence/<domain>/`. Never `manage_camera`/`manage_scene` screenshot, Window menus, `GetWindow`/`Focus()` in `execute_code`: they bring Unity to the front (hook `unity_focus_guard.py` denies them); open windows with `UnityBehind`.
- "Prints identical" claims: compare RGB (Pillow `getbbox()` on an RGBA diff reads alpha only) against a second run of the same code (card captures carry run noise ≤ 8/255; the AR wall and video time text vary more).
- POI Editor: grab the window itself with `GUIView.GrabPixels` (reflection; model: F0b1's captures), never `ReadScreenPixel` (it reads the desktop: other applications). `EditorAutomation.Begin("capture")` (clear the notice queue before `End()`); close after. **Dark skin** by default. "Before" captures: at STEP 1, before the first save.
- Desktop captures read the screen: open each; another app = private → delete.
- Unity placement is set by the Architect. Covered → finish pixel-free work, retry once, then record pending + say so.
- Capture paths go in the report.
- **Print/confirmation round:** ~10-15 min, only the prints asked (existing ones first); no extra side-by-sides or audits; no Lab capture beside a Unity one (shared lock).

## 5. Phase A / B
- **A:** non-shipping scene `<Domain>/Dev/<Name>Gallery/`, fabricated data, no AR. Simplest case first, then each variant.
- **B:** real flow. B-only bug → data/integration, not rendering.

| System | Recipe |
|---|---|
| uGUI world-space (markers) | 3D grid gallery; one data entry list drives both harness and tests |
| UI Toolkit screen-space | one `UIDocument` harness with content variants; UI Builder static check |
| Non-visual (AI, services) | minimal sandbox logging real request/response/errors |

- Shared backdrop asset + data-driven list. Single-state element: no gallery.

## 6. Edit Mode tooling parity (Editor tools that build runtime objects)
- `Update`/coroutines don't tick in Edit Mode: expected; note it in the guide.
- Editor objects are often persistent: refresh = reconfigure in place.
- **Common gap:** the tool never calls the real entry point (`Initialise(...)`) → raw prefab look. Read the tool's code; then check the static Scene composition after a field change.
