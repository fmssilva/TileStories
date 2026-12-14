# U-GU2 · The Guide's Editor rows: 7.5 context panel, 7.1.6 questions, 7.4 page question, Cover on a place and a zone · S · Editor (one round)
Brief for one worker round (**Sonnet**). Written 14 Dec by the Guide lead. Rows only, bound to the data U-GU1 added; no runtime view.

Read it whole first. Then read: `_ledger.md`, `U-GU1_go.md` (the keys these rows bind), `../U-DC/_README.md` §1 (index rule), `decisions/detail-card.md` DC-345, 346, 347, 350, 359, 360, 366; `proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md` nodes 3.2, 3.3.1, 7.1.6, 7.4, 7.5 (the rows as they stand).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `editor-rows`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py PoiEditor --focus Editor` · `python tools/ctx.py Guide --focus Editor Runtime/Data` · `python tools/ctx.py Wall --focus Editor Runtime/Data`

**Order and gates:** after U-GU1 (the keys exist) and U-AT2 (nodes by id). One Unity owner.

## Index change (the Architect applies at the go; mirrored by `render_index.py`)
- **7.5 Ask the mascot** › new part `gt:context` «The context panel»:
  - `The context panel` · `guide.ask.context_panel.on` · On · Off · default On;
  - `› Actions shown` · `…actions_shown` · range 0-3 · default 3;
  - `› Rows shown` · `…rows_shown` · options 2 · 3 · default 3 (DC-366: 2 gives ~50 pt of wall back);
  - `› Lists` · `…lists` · options One list (type tag) · Two lists (Places · Zones) · default One (DC-360);
  - `Its actions per page [V]` · read only (`ContextActionsRule`'s table for the open page kinds);
  - `What the guide remembers [V]` · read only (DC-347: told places, zones, blocks; Editor preview = the test visitor's).
- **7.1.6 Asking the visitor** › `Questions a little at a time` · `guide.ladder.profile_asks` · an ordered list of `length · interests · audience` (one at a time; DC-345).
- **7.4 The mascot speaks up** › `A page question` · `guide.guidance.page_question` · On · Off · default On · note «at the offers' pace» (DC-346).
- **3.3.1 Identity** (a POI) › `Cover` · `places/<id>.json › cover` · a picker of the place's media records (3.3.4) · empty shows «Uses the place's photo» with the photo (DC-359) · note «Used in: lists, buttons, games».
- **3.2 A zone** › `A section` › `Cover` · `zones/<id>.json › cover` · picker of the media of the zone's places · empty «Uses <place>'s cover» (DC-366).
- **Not here:** 1.3.3 Settings › Guide settings › What I include — the Settings domain's rows (SE-16/33); 1.3.4 `main.guidePanel.top_min` — a row only if the Architect wants the ceiling editable (rec.: read only note on 1.3.4's guide panel row «top never above 40 %», DC-342).

## What exists
| Piece | State |
|---|---|
| nodes 7.1.6, 7.4, 7.5, 3.2, 3.3.1 | existe (EditorIndex.json; rows as in `EDITOR_INDEX.md`) |
| bound rows (`field` + `cell` + `options|range|source`) | existe: the pattern, `EditorRowBindingTests` |
| a media-record picker row | existe: `MediaRecordRows` 3.3.4 (Media/Editor) — reuse its picker, never a second one |
| custom read-only rows | existe: `[EditorRow(id)]` on an `EditorPartContext` method (precedent `Wall/Editor/WorldRows.cs`) |

## Decisions (tick)
- [ ] DC-345 (7.1.6), DC-346 (7.4), DC-347 (7.5 ro), DC-350 (all the rows), DC-359 (Cover rows), DC-360 + DC-366 (Rows shown, Lists).

## Steps
0. Inventory + IDs + the Architect's index change applied → plan gate.
1. Bound rows (no drawer code).
2. The two read-only rows (custom).
3. Cover rows with the reused picker; one Undo step each.
4. Each row's demo hook in its Test sub-foldout (`editor-rows`); tests.

## Tests
- EditMode: `EditorRowBindingTests` (the new bound rows), `EditorRowDrawersTests` (Cover picker, the two read-only rows), `MessagesNameRowsNotKeysTests` (names, not ids, in the read-only rows).
- **Planted break, seen red once:** the 7.5 Rows shown row loses its `options` → `EditorRowBindingTests` red.

## Stop condition
The rows bound and drawn (Editor print per node, before/after), the filters green. A row that needs runtime code → stop, name it.

## Open questions (rec. taken)
1. The ceiling: read-only note on 1.3.4 (rec.), not an editable row.
