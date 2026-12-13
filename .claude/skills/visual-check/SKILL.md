---
name: visual-check
description: TileStories prints before tests - capture methods, the numbered falsifiable checklist with design questions, four device formats, Phase A/B recipes, Edit Mode tooling parity, Unity covered. Must-read at STEP 1 of every Unity block.
---

# Visual check (worker)
Rules: `40` §1, §5.

## 1. Visual walk (after compile, BEFORE any automatic test; a gate)
- **Every action:** press each button and sub-button, open each state (open, selected, empty, loading, error, long text); one print each. Not "it renders": what happens when pressed?
- **Every variant,** deepest on the likely finals (the defaults per style): Premium / Playful × light / dark.
- **Four formats:** phone + tablet × portrait + landscape (§3).
- **Lab:** by stage (`lab-round` §1): Stage 1 Base only (phone portrait, Premium + Playful, light, EN, M); the rest in Stage 2. Unity: every variant (the Lab decided them).
- **Every Editor row of the element** and of its sub-parts: change it, print the phone: the effect shows at once? Any option pickable with the others adjusting, never blocked by a side effect? A row with no visible effect = defect or delete. Too many rows = say which to drop.
- **Judge each print as a designer** against `30` §3 (references §3.1; design serves use: an effect that costs reading or ease fails): modern, minimal, wow, immersive, depth, living motion; Premium = one calm piece, the picture large, text on a soft gradient (never a dark blob, never two boxes that read as a broken design); Playful = solid, hand-drawn (irregular panels, brush line of varying width, a few rotated pieces), colour with meaning, depth; fun touches only now and then (`30` §3.2).
  - spread and grouping: nothing piled up, nothing covering text, related things together, equal gaps;
  - scrim: the lightest that keeps 4.5:1, a smooth ramp; in light mode try a light scrim + dark text;
  - one focal point; nothing clipped; contrast on the real pixels (`30` §3 glass rule); targets ≥ 44 pt;
  - UX along the flow: can the visitor see the state, find the action, leave, go back, stop, undo? Pieces over pictures light (glass), not black boxes.
- **Fix and recapture until each print is good.** A print you would not ship = not done. Unsure between two = both printed side by side, the question in the report.
- **Report table (no table = round sent back):** action or row | variant | format | print | verdict | fixed or open.
- **Unity skin = the mockup, pixel for pixel in layout** (dev 13 Dec): the reference is the decision doc + its approved mockup prints (+ validated looks/formats prints), never the Lab, never your idea.
  - Report a **side-by-side sheet per screen: mockup print | Unity print**, and a diff list where every difference is (a) same, (b) not built yet → which block, or (c) wrong → fixed before commit.
  - **No look adaptation by a worker or the Architect.** A layout that cannot match (missing piece, conflict) → stop, both prints side by side, 🔔 to the developer; never «adapt and report».
- Only then tests: they pin the accepted look and add the edge cases; tag core / full (`40` §2).

## 2. Checklist
- Numbered falsifiable claims, each answered with what you see:
  > 1. "religious": filled circle, not a square? [yes/no: shape seen]
  > 2. Model preview fills most of its frame? [yes/no: fraction]
- Always the design questions: fills its frame? hierarchy at 390 px? finished product? ("Renders" once passed previews at 1/5 of their stage.)
- Holistic "looks correct" = not done; redo item by item.
- One capture per labelled grid, not per item.

## 3. Four formats
- Phone 390×844 + 844×390; tablet portrait + landscape (pilot Samsung size).
- Feature: 4 for changed screens · CORE: phone portrait + tablet landscape · FULL: 4 for all. One test owns it.
- Tablet minimum: phone layout centred at max width doesn't break.

## 4. Capturing
- Game view: `manage_camera` screenshot → `TestEvidence/<domain>/`.
- POI Editor: grab the window itself with `GUIView.GrabPixels` (reflection; model: F0b1's captures), never `ReadScreenPixel` (it reads the desktop: other applications). `EditorAutomation.Begin("capture")` (clear the notice queue before `End()`); close after. **Dark skin** by default. "Before" captures: at STEP 1, before the first save.
- Desktop captures read the screen: open each; another app = private → delete.
- Unity placement is set by the Architect. Covered → finish pixel-free work, retry once, then record pending + say so.
- Capture paths go in the report.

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
