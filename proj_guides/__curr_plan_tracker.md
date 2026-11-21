# Plan tracker: Lab round P3.5b8b ("varies" never makes an Editor row taller, call 47)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P3.5b8b". HEAD ddb9e99. No git writes.
Scratch: `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\p35b8b\`.
Ports: 8642 (pid 15400) and 8643 (pid 18872, FULL's worktree, `wt_full_`) are NOT mine: leave them. My HEAD copy (git archive
ddb9e99, `p35b8b/head/`, its page the tree's build at ddb9e99, mascot models copied) on 8644, **pid 2900 (mine)**: stop it at the end.

## STEP 1 (plan) -- done
- Measured at HEAD (probe.js, level 9, every tab): App 8 marked rows, Roundness and Glass grow 24 -> 31 px (their PROPOSED chip
  wraps); Guide: 7.3 At most a tour 24 -> 37.4 px (the mark wraps by 0.3 px), the quiz promise's Says cell 69.2 -> 87.6 px (the mark
  floats above the box, +18.4); the cell's ⚠ alone also adds a line (+15 px). Rows below move by up to 31.9 px.
- Free space before the control (marks hidden): Accent 92, Glass 38.5, Roundness 8.1 (only the gap), At most a tour 51.6; the mark
  is 37.9 px. So Glass and Roundness have no room for the word anywhere on their line.
- The CSS way: **one placement pass, the mark out of the label's flow while measured** (`kVariesPlace`, editor/kit.js): after every
  Editor draw (shell.js renderEditor, after its listeners: the ▶ is demo.js's) and on a foldout's opening, each label mark is taken
  out of flow (absolute, its static position), the label's lines read once, and it is put in the first spot that adds no line and
  covers nothing:
  1. **after the label** (in flow, as today) when the label's line has room for it (predicted width <= the label's room);
  2. **at the edge**: absolute, its right edge 4 px before the control (over the gap), centred on the label's line, when 3 px clear
     of the words, chips and the ▶;
  3. **a dot**: the same mark as a 6 px outlined ring centred in the free space (the gap at least), its tooltip unchanged.
  Unity: CalcSize of the label's words + labelWidth decide the same three spots in DrawEditorRow (no pass).
- A word in a table: its marks ("varies", then the ⚠) sit after the row's name in the label cell (Says), on its line (the cell never
  wraps), `kWordMarks(box)`: named tables (texts.js txPanel, lenses.js, the jokes in guidance/editor.js); a numbered table (a 22 px
  "#" cell: guidance Says variants, autotour intro lines, tour-end questions) keeps kWords' o.cell, its marks now at the start of the
  box's cell on the box's first line (.kwcell, flex) instead of floated above it. The cell's ⚠ alone added 15 px at HEAD: fixed too.
- The ratio: `rowWarn` gives no row-level ⚠ to a control of several declared fields (each cell draws its own; kCtrlHasOtherPath).

## Steps
- [x] 1 HEAD copy on 8644 (pid 2900); probe before (probe_head.json).
- [x] 2 kit.js (kVariesPlace, kVariesSpot, kLabelRects, rowWarn + kCtrlHasOtherPath, kWords' cell marks, kWordMarks), kit.css,
      shell.js (the call), texts.js (txInputs named), lenses.js, guidance/editor.js (jokes). build 0/0/0/0.
- [x] 3 Look: captures before (8644) / before_off / after (8642), mosaics/ (6). Offsets of the rows below: App +7 (under Roundness),
      +14 (under Glass) -> 0; Guide +13.5 (under At most a tour), +31.9 (under Says) -> 0; every tab's rows: after with marks = HEAD
      without, max 0.0 px.
- [x] 3b A numbered word table (guidance Says variants): its row took a second ⚠ from the box's data-kwempty: a cell-mode box
      carries none (call 47 c, the ratio's rule). Rows 69.2 px with marks (HEAD 87.6).
- [x] 4 test11u: [height] x3, [warn], [cost] with the pass: 17 PASS. MUTATE=height: [height] 2 red; MUTATE=warn: [warn] red;
      MUTATE=1: 8 red ([varies] 5, [height] 2, [warn] 1). test11u's markOf and test11r's pick read the tr. [warn]'s set-up writes the
      empty cell (an emptied number field writes nothing: shell.js numChange; open).
- [x] 5 Reruns alone: test11q 23 PASS, 11r 29, 9p 62, 9i 34 green; 11n 30/31 (its [warn] timing 1.127) then green alone 31/31
      (0.938). Self-tests: app ok=64 behaviour=132 bad=0; guide ok=97 behaviour=1278 bad=0.
- [x] 6 Docs: EDITOR_INDEX v2.3.20, PROTOTYPE_STRUCTURE (kit.js line), README (test11u), merge plan "P3.5b8b done", this tracker.
- [x] 7 Stopped 8644 (pid 2900, mine); 8642 and 8643 untouched.
