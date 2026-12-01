# _6.1 · The Editor index as data

The POI Editor's one tree (every tab, node and row) as data: the specification Unity's M1 builds the Editor from.
The developer approved this on 2026-11-30 (`_6.0_Unity_Implementation_Plan.md` §7 and §9; the audit and its proposals are in `_6.0_Unity_Plan_Inputs/editor.md`).

## What is source and what is generated

| File | What it is | Edited by |
|---|---|---|
| `TileStories/Assets/Framework/PoiEditor/EditorIndex.json` | **The source**, in the Unity project (moved there by M1). Version 1: the final app, 9 tabs (0 · Editor tools and the eight tabs), 92 nodes, 564 rows, each with its milestone and shown state. Each has its number, name, owner domain, help, data key, part id and status, plus the record of what the clean-up retired, renamed and moved. | hand (Unity owns it) |
| `../_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md` | The readable index. Its head, **§1.4 the cell model** and **§5.8 the developer switches** are written by hand. **§4 the tree**, between the two GENERATED markers, is generated. | the head, §1.4 and §5.8 by hand; §4 never |
| `render_index.py` | Writes §4 from the JSON (by default Unity's `PoiEditor/EditorIndex.json`). `--check` exits 1 when the .md is out of date. | rarely |
| `export_from_lab.js` | **The one-time exporter, kept for the record.** It read the Lab's `src/editor/tree.js` (ED_TABS, ED_NODES, ED_PLAN), applied the clean-up and the rows found only in the old version log, checked that nothing was lost, and wrote the JSON. **Never run it again:** it would overwrite Unity's edits, and the Lab is closed. | never |
| `EDITOR_INDEX_log_archive.md` | The old EDITOR_INDEX.md (version 2.38.0), byte for byte under a short header: the version log, the full ownership rule, E1-E8, the glossary, the decision tree, the views V1-V12, the inventory, the decisions D1-D31 and D-S1-D-S7, and the verification. | never |

**Changing the index:**
1. Edit `EditorIndex.json`: the node, the row, its part and its status.
2. Run `python render_index.py`.
3. Commit both files together.

A new node, or a move between tabs, is the developer's decision.

## The JSON's shape

```
{ format, formatVersion: 1, indexVersion: "1", date, legend{status, role, flag, kind, owner, block, shown, pending, data, ...},
  tabs: [ { id, number, name, labTab, owner, block, shown, line (the tab's first line), help,
            nodes: [ { id, number, name, role, owner, status, flag?, was?, sub, help, note?, block, shown, list?, data[], unity, unityTool?, test,
                       never[], lab{node}, parts: [ {id, name, status, owner?, flag?, block?, lab[]?, was?} ],
                       rows: [ { id, name, kind, status, pending?, flag?, owner?, data?, part, to?, registry?, scope?, max?, help, note?, block?,
                                 addedFromLog?, rows[]? } ],
                       nodes[]? } ] } ],
  retired[], renamed[], moved[], labTodos[], counts{} }
```

**What the fields mean:**
- **`id`:** stable dotted ids, e.g. `places.the-wall.the-wall-s-time.highlights`. Code refers to the id, never the number: numbers may change, ids do not.
- **`status`:**
  - `decided`: settled in the Lab; build it as written;
  - `Unity-only`: Unity holds it already or builds it its own way;
  - `later`: Unity backlog; `block` says which milestone.
- **`flag`:**
  - `DEV`: a developer row, never shipped to visitors;
  - `LAB`: only the Lab has it, and Unity never builds it (§5.8 names its replacement).
- **`part`:** the id of the hand-written drawer that draws the row. It is the Lab's edPart or foldout id, so the Lab, this index and Unity share one set of ids. A part that cuts or merges Lab parts lists them in `lab`.
- **`help`** is the (i) text the author reads. **`note`** is for the developer only (the clean-up's reason, the Lab's own names); it never reaches the author.
- **`owner`:** one of the 13 domains (plus `editor` and `lab`); a row names it only where it differs from its node's owner.
- **`block`:** the milestone that builds it (M1 … M15, M2.0 = M2's step 0); `LAB` / `none`. A node over several lists them ("M1 · M12") and its parts carry their own. Unity's registry reads a node's block "M1" as built now.
- **`shown`:** built (a drawer is registered; built (part): some parts) · planned (decided, waits for its milestone) · later (designed in the Lab round before it) · LAB.
- **`pending: "OK"`:** built in the Lab, decided once the developer approves its milestone page; `later` until then (the 11 M2 rows).
- **`kind: "itemList"`:** an ordered list of registry keys; the row names its `registry`, `scope` and `max` (declared in code: over it warns, never locks). Unity draws it with ItemListField; the Lab with `editor/kit.js` `itemList()`.
- **`data`:** a D/P key whose root the Lab's model lacks fails `render_index.py`.
- **`moved`, `retired`:** version 1's entries carry `proposal: "G"` (`_6.12_Plan_Audit/G_index_changes.md`); a row keeps its id on a move.
- **`labTodos`:** every TODO line of the Lab's `tree.js`, with the round it named and what it is now (a row id, or a retired entry).

## How Unity reads it in M1

M1's plan item is "the Editor's new shell with its part registry and one new node" (`_6.0` plan §4). The steps:

1. **The source is in the Unity project:** `PoiEditor/EditorIndex.json` (moved from this folder); `render_index.py` reads it by default.
2. **The loader** (`Shell/EditorIndex.cs`, Editor-only) reads it with the project's own `JsonTree` (the nodes and rows nest, which JsonUtility cannot read) into plain C# classes.
3. **The part registry** (`Shell/EditorPartRegistry.cs`). Each part is a window method marked `[EditorPart("wall:time")]` (a partial of `POIEditorToolWindow`, in its domain's Editor folder), found through `TypeCache` and called as a delegate. It draws its rows with the window's existing helpers (`DrawEditorRow`, `Draw*Field(label, value, helpText)`, `HelpInfoButton`, `DrawDomainTestSubSection`).
   - The existing panels (Global Scene's sections, Specific Marker's, Detail Card's) become parts with no rewrite: `g:0`, `g:2`, `g:6`, `g:7`-`g:10`, `cat:table`, the card's `s1`-`s5`, and so on (§5.8's mapping table).
4. **One renderer** draws a tab as the outline, from the JSON:
   - the tab's first line;
   - each node's number, name, sub and count;
   - each part, collapsed, in the JSON's order;
   - a `later` node or row dimmed, with its block;
   - `LAB` parts skipped;
   - `DEV` rows drawn as developer rows.
   Only open foldouts draw. The row help in the JSON is the (i) text unless the drawer passes its own.
5. **An EditMode test** (Feature tier) fails when:
   - a part of a `decided` or `Unity-only` node, other than a `LAB` one, has no drawer;
   - a drawer's id is not in the JSON;
   - a row's `to` names no node.
   It is the Unity twin of the Lab's `tree.js` placement checks.
6. **The scope bar and the cell model** (§1.4) come in M2, as `ProfileValues` and `ScopeDimensions`. M1 needs only the shell, the registry and one new node.
7. **The M1 measurement:** draw a tab with 300 places under a repaint budget. It decides whether the shell stays IMGUI or moves to UI Toolkit, hosting the IMGUI parts (`_6.0` plan §7).

## The Lab and its tests

**The Lab follows the index:** `build.py` embeds `EditorIndex.json`; `editor/tree.js` takes each tab's name and first line, each node's number, name, sub-line, milestone and TODO lines (its later rows, not those pending the OK) from it, and keeps only the Lab's own order and part placement (`ED_NODES` by `lab.node`, `ED_PLAN`). A node the Lab draws no part of is one dimmed line with its milestone.
- Lab ids the index renumbered keep their id (links and tests name them): 3.3.7 Card and 3.3.8 Guide script show as 3.3.6 and 3.3.7, 4.0 Test as 4.8.
- **test10x `[parity]`:** every node of the eight tabs is one Lab node, with the index's name and number, in its order; no retired node left.
- **test10y `[todo]`:** every node draws exactly its index TODO lines, each with its milestone; a planned node is dimmed with PLANNED · its milestone. `[outline]` reads `tabs[].line`.

## How the export was made

Command: `node export_from_lab.js` (Node 22, no network).

**What it read:**
- the Lab's tree.

**What it applied:**
- the clean-up `editor.md` proposed, taken as recommended;
- the rows recorded only in the old version log (v2.21.0-v2.38.0) or its "From" column;
- the rows merge plan item 231 proposed as 2.39.0: Safe standing spots, 6.4's beat Its place, Order and + Add a beat, 6.3's + Add a stop and Remove, "Classic" → "Normal".

**What it checked**, and it fails on any miss:
- every part id that ED_PLAN places is placed or retired;
- every one of the 100 TODO lines is retagged;
- every reference names a node.

**Result:** 9 tabs, 74 nodes, 515 rows (411 decided, 28 Unity-only, 76 later); 99 rows added from the log; 18 retired entries; 158 Lab part ids accounted for.
