# _6.1 · The Editor index as data

The POI Editor's one tree (every tab, node and row) as data: the specification Unity's M1 builds the Editor from.
The developer approved this on 2026-11-30 (`_6.0_Unity_Implementation_Plan.md` §7 and §9; the audit and its proposals are in `_6.0_Unity_Plan_Inputs/editor.md`).

## What is source and what is generated

| File | What it is | Edited by |
|---|---|---|
| `TileStories/Assets/Framework/PoiEditor/EditorIndex.json` | **The source**, in the Unity project (moved there by M1). Version 1: the final app, 10 tabs (0 · Editor tools, the eight tabs, 9 · Publish), each node with its scope, each row with its family (`kind`), its milestone and its shown state (the counts: the JSON's `counts`). Each has its number, name, owner domain, help, data key, part id and status, plus the record of what the clean-up retired, renamed and moved. | hand (Unity owns it) |
| `../_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md` | The readable index. Its head, **§1.4 the cell model** and **§5.8 the developer switches** are written by hand. **§4 the tree**, between the two GENERATED markers, is generated. | the head, §1.4 and §5.8 by hand; §4 never |
| `render_index.py` | Checks the JSON (data keys against the Lab, the schema below, the scope, tab 9, M2's fields), writes every node's and tab's `shown` and `counts.shown` into the JSON from the C# sources, then writes §4 from it (by default Unity's `PoiEditor/EditorIndex.json`). `--check` exits 1 when a check fails, a `shown` is stale (named once) or the .md is out of date. | rarely |
| `export_from_lab.js` | **The one-time exporter, kept for the record.** It read the Lab's `src/editor/tree.js` (ED_TABS, ED_NODES, ED_PLAN), applied the clean-up and the rows found only in the old version log, checked that nothing was lost, and wrote the JSON. **Never run it again:** it would overwrite Unity's edits, and the Lab is closed. | never |
| `EDITOR_INDEX_log_archive.md` | The old EDITOR_INDEX.md (version 2.38.0), byte for byte under a short header: the version log, the full ownership rule, E1-E8, the glossary, the decision tree, the views V1-V12, the inventory, the decisions D1-D31 and D-S1-D-S7, and the verification. | never |

**Changing the index:**
1. Edit `EditorIndex.json`: the node, the row, its part and its status.
2. Run `python render_index.py`.
3. Commit both files together.

A new node, or a move between tabs, is the developer's decision.

## The JSON's shape

```
{ format, formatVersion: 1, indexVersion: "1", date, legend{status, role, flag, kind, owner, block, shown, scope, check, until, when, effect, moved, ...},
  builtBlocks[] (the blocks whose parts Unity draws now), indexParts[] (the parts Unity draws from their rows),
  tabs: [ { id, number, name, labTab, owner, block, shown, line (the tab's first line), help,
            nodes: [ { id, number, name, scope, role, owner, status, flag?, was?, sub, help, note?, block, shown, list?, data[], unity, unityTool?, test,
                       never[], lab{node}, parts: [ {id, name, status, owner?, flag?, block?, lab[]?, was?} ],
                       rows: [ { id, name, kind, status, block?, flag?, owner?, help, note?, part,
                                 data?, options?, range?, cell?, default?, defaultBy?, perItem?,        (a value: row, pick, cue, media)
                                 field?,                                                                (Unity's storage: "<family id>:<key path>")
                                 to?, shows?, source?, reads?, does?, asks?, registry?, scope?, max?,  (ref, passive, view, action, item list)
                                 check?{group, severity}, until?, when?, effect?, pending?, addedFromLog?, rows[]? } ],
                       nodes[]? } ] } ],
  retired[], retiredNumbers[], renamed[], moved[], keysWithoutRow[], labTodos[], counts{} }
```

**The schema** (`_5.2_Editor_Hierarchy.md` §5 has the families; `render_index.py` holds the lists, an unknown field or kind is a named error):
- **Node `scope`:** `app` (the app around every wall: `D.app`, `D.theme`, `D.card`, `D.blocks`, `D.guide`, `D.agent`, `D.guidance`, `D.words.tx`, `D.effects.looks`) · `wall` (this wall's own: `D.wall`, `D.poi`, `D.tour`, `D.media`, `D.effects.picks`) · `editor` (the Editor's own state: `ui`, `LAB`, `history`). `D.card` / `D.blocks` and `D.guide` are `app`: one card design and one mascot for every wall (Unity's `card_settings` in the wall model is legacy, split at M3); a wall's own value is a pick in 3.1.1 › Theme or its place's script (`D.tour`). The visitor's `P` sits on app and editor nodes. Shown as a chip after the node's title (App · Wall · Editor; `EditorIndex.Node.Scope`, its tooltip the legend's sentence), on a dimmed node line too.
  - **Not the item list's `scope`:** a row of kind `itemList` keeps its own `scope` field, its host (`onboarding`, `settings`, `place`, `guide`...). Two fields, two meanings: read the node's from the node.
  - **The scope check:** a row whose data root disagrees with its node's scope is an error in blocks M2.0 and M2 (M2a-M2c), a printed list elsewhere; a `ref`, `view`, `passive` or `action` stores nothing and is not checked; the Editor's own state may sit on any node.
- **Row `kind`:** one of the 13 families: `row` (a choice, switch or number), `pick`, `ref`, `passive`, `itemList`, `list`, `preset`, `words`, `cue`, `media`, `action`, `group`, `view`.
- **A value's fields** (`row`, `pick`, `cue`, `media`): `data` (the exact path, one key, unique), `options` [{key, name}] or `range` {min, max, step, unit}, `cell` (`none`, `style-mode`, `audience`, `depth`, `audience-depth`, `language`), `default` (one of the options; `defaultBy` when it differs per item, `perItem` for an item's own field). A list's: `data`, `cell`. Required on every decided, editable, shipped row of the blocks in `FIELD_BLOCKS` (M2 now); a later block's at its Lab round.
- **`field`** (Unity's binding): `<document family id>:<the file's key path>` (`app.design:bright_light.mode`, `card:default_mode`), only for a row stored in one plain field (a string, a bool, an int, a float) or one cell table (`List<ScopeCell>`). `data` stays the Lab's path. A row whose storage is no plain field has an `[EditorRow("<row id>")]` drawer instead; never both.
- **`source`** on a value row: the C# owner of a closed list that is never copied into the index (`ThemeTable.Styles`, `ThemeTable.Knob`), read through its `[EditorRowOptions("<source>")]` provider; never beside `options`. On a passive line or a view: the Unity type it reads.
- **`builtBlocks`** (top level): the blocks whose parts Unity must draw (`EditorPartRegistry.BuiltBlocks` reads it; a block's gate adds its id). **`indexParts`** (top level): the parts Unity draws from their rows, with no hand drawer. A decided, editable, unflagged value row (a `D.*` key) of an index part whose block is built (a row of a block not built yet is one dimmed line) needs `cell` + `options` | `range` | `source` (`render_index.py`), and a binding (`EditorRowBindingTests`, which also holds `indexParts` equal to the parts of built blocks with no `[EditorPart]` drawer).
- **`check`** {group: the Publish node's id (`publish.setup` … `publish.before-a-build`; ED-13, nodes by id), severity `warn` · `blocks-build`}: the row's state is a line of tab 9 Publish. Tab 9 stores nothing: each line names a home row whose `check` names its node (checked).
- **`until`:** the row that replaces this one once built (both stand, marked). **`when`:** the state the row applies in. **`effect`:** `"unproven in the Lab"`: the data shape is decided, the behaviour is its block's; the Lab's self-test lists a NO EFFECT on that row's exact key apart (the index's mark is the one list).
- **`to`** (a `ref`) and `until` name a node or a row by its **id**; an old id resolves through `moved` (a node's old id carries its rows' ids). Numbers are for display: a vacated number goes to `retiredNumbers` and is never used again.
- **`moved`:** {what, from (number), to (number), `fromId` (the old id), `id` (the id now)}.
- **`keysWithoutRow`:** Lab keys no row names yet, each with the Lab round that gives it its row (printed by `render_index.py`, EDITOR_INDEX.md §4.9.1).

**Where each root is authored** (`_6.0` §3; the Lab's roots → Unity's files):

| Lab root | Authored file |
|---|---|
| `D.app.*`, `D.theme` | `app/` (one file per owner: `design.json`, `profiles.json`, `screens.json`, `policy.json`, `feedback.json`...) |
| every cue (`D.app.cues`, `D.app.sound`) | `app/sound.json` |
| `D.authoring` | `app/authoring.json` |
| `D.effects.looks` | `app/` (the looks: definitions) |
| `D.effects.picks` | the wall's files (`markers.json`, `wall-life.json`: its picks) |
| `D.wall` (plane, ids, order), `D.wall.langs` | `wall.json` |
| `D.wall.scenes` | `scenes/` (one scene per file) |
| `D.wall.tags`, `D.wall.facts` | the place's file (`places/<id>.json`) and `terms.json` |
| `D.wall.terms`, `D.wall.questions` | `terms.json`, `questions.json` |
| the shared rules of routes, stories, games, the album | `routes.json`, `stories.json`, `games.json`, `album.json` (never one `experiences.json`) |
| Find's keys (`D.app.main.search`, the mini-map) | `find.json` |
| `D.card`, `D.blocks` | `card.json`, `card-library.json` |
| `D.poi`, `D.tour` | `places/<id>.json` |
| `D.guide`, `D.guidance`; `D.agent` | `guide.json` (Ask under `ask`), `guidance.json` |
| `D.media` | `media/<home>.json` |
| `D.words.tx` | the domains' word files (`<Domain>.words.json`) |
| `P.*` (the visitor's) | save slices (`services/slices.js`; `_6.0` §3's table), never authored |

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
- **`shown`:** GENERATED by `render_index.py`, never typed (a node's and a tab's; `counts.shown` too). A node's units are its non-LAB parts, its list's items and its sub-nodes' units; a unit is drawn when it has an `[EditorPart]` drawer, is covered by one, has a live row (an `[EditorRow]` drawer, a `field`, a decided reference or passive line of a built block), or is a Unity-only part of a node whose work is a Unity tool. All drawn: built · some: built (part) (the readable index adds "n of m") · none: planned (decided, waits for its milestone), or later (a node whose status is later) · LAB (block none, the Lab's own). `EditorShownRule` is the C# twin; `EditorShownRuleTests` compares every node and tab with the live registries.
- **`pending: "OK"`:** built in the Lab, decided once the developer approves its milestone page; `later` until then (the 11 M2 rows).
- **`kind: "itemList"`:** an ordered list of registry keys; the row names its `registry`, `scope` and `max` (declared in code: over it warns, never locks). Unity draws it with ItemListField; the Lab with `editor/kit.js` `itemList()`.
- **`data`:** a D/P key whose root the Lab's model lacks fails `render_index.py`.
- **`moved`, `retired`:** each entry names the round or proposal that made it (`proposal`: "G", "L2c", "L2d"...); a moved node takes a new id under its new place and its rows' ids follow (the old prefix in `fromId`).
- **`labTodos`:** every TODO line of the Lab's `tree.js`, with the round it named and what it is now (a row id, or a retired entry).

## How Unity reads it in M1

M1's plan item is "the Editor's new shell with its part registry and one new node" (`_6.0` plan §4). The steps:

1. **The source is in the Unity project:** `PoiEditor/EditorIndex.json` (moved from this folder); `render_index.py` reads it by default.
2. **The loader** (`Shell/EditorIndex.cs`, Editor-only) reads it with the project's own `JsonTree` (the nodes and rows nest, which JsonUtility cannot read) into plain C# classes.
3. **The part registry** (`Shell/EditorPartRegistry.cs`). Each part is a window method marked `[EditorPart("wall:time")]` (a partial of `POIEditorToolWindow`, in its domain's Editor folder), found through `TypeCache` and called as a delegate. It draws its rows with the window's existing helpers (`DrawEditorRow`, `Draw*Field(label, value, helpText)`, `HelpInfoButton`, `DrawDomainTestSubSection`).
   - The existing panels (Global Scene's sections, Specific Marker's, Detail Card's) become parts with no rewrite: `g:0`, `g:2`, `g:6`, `g:7`-`g:10`, `cat:table`, the card's `s1`-`s5`, and so on (§5.8's mapping table).
4. **One renderer** draws a tab as the outline, from the JSON:
   - the tab's first line;
   - each node's number, name, scope chip, sub and count (a dimmed node line carries its chip too);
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
6. **A part with no hand drawer is drawn from its rows** (`Shell/EditorRowDispatch.cs`), in a framed foldout named by the index, in the index's order:
   - a row with an `[EditorRow(id)]` drawer → that drawer (`static void X(EditorPartContext, EditorIndex.Row)` in `<Domain>/Editor/`);
   - a row with `field` → its family drawer by the field's type (`Kit/EditorRowDrawers.cs`: choice, switch, number, cell); its label and (i) are `name` and `help`;
   - a `ref` or `passive` row of a built block → the reference ("Edit in <node> >") or the read-only line;
   - a `group` → a plain foldout over its nested rows (drawn flat when it is named like its part);
   - a LAB row is skipped; any other row is one dimmed line "name -- planned, block".
   A control writes only on a pick or a move; the window compares the wall's documents around the drawing (one Undo step, the unsaved mark, the live push).
   **Adding a plain row:** one index line (`name`, `help`, `kind`, `data`, `field`, `cell`, `options` | `range` | `source`, `default`) on a part of `indexParts`; no C#. A row with storage of its own adds one `[EditorRow]` method.
7. **The scope:** the window holds one scope for every part (`IEditorPartHost.Scope`, the start look and the wall's first language until the scope bar sets it); a cell row reads and writes that cell through `ProfileValues`. The bar's UI is M2a.
8. **The M1 measurement:** draw a tab with 300 places under a repaint budget. It decides whether the shell stays IMGUI or moves to UI Toolkit, hosting the IMGUI parts (`_6.0` plan §7).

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
