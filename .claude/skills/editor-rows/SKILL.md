---
name: editor-rows
description: Adding or changing a TileStories POI Editor row, table, popup, notice or text - index node, edit in place, modes not per-field clicks, words on their element, names not ids, app-agnostic help, one real test per popup button. Must-read for any round touching the Editor.
---

# Editor rows (worker; Architect when placing nodes)

## 1. Read first
- From `ctx.py`: index head rules 1-7, cell model §1.4, the round's nodes + rows.
- `_5.1` "HOW TO USE THIS FILE" → the subjects it names (rows, tables, foldouts, popups, config/rig/undo, Live Config, dev-only, layout checks).

## 2. Where
- On its `EditorIndex.json` node, at the lowest owner; elsewhere a reference row ("Edit in … ›"), never a copy.
- No fitting node / wrong owner → proposed index change + why (plan + report). Tabs, top-level nodes, cross-tab moves = the developer's.
- **One foldout per phone UI element,** named as people say it (Back button, Locate Button). Its options + **Aa** (its words, one field per language) + demo button. Words never in broad sections or shared lists. Inventory elements → attach words → audit word → key → element.

## 3. Behaviour
- **Edit in place:** a list is its accordion (collapsed row = table line). No summary table above. Cross-cutting views read-only, linking back.
- **Modes, no per-field clicks:** the scope bar decides where edits land; variation declared in code. No "Override"/"Vary by" buttons. Robustness = visibility (tint, marks, counts) + Undo. Count clicks.
- **Every row:** (i), default, one Undo step, save, live sync, demo (change/press shows its part changing), Test guide.
- Destructive actions: red delete beside edit/move + confirmation before removing a POI.

## 4. Words
- **Names, never ids:** POI by list title ("3. North tower"), rows by name. `EditorNames.Poi`/`.Level`, `TaxonomyNames.NameOr`; deleted → "x (missing)". `MessagesNameRowsNotKeysTests`. Logs may add the id in parentheses.
- **App-agnostic help:** describe the framework; examples framed as framework defaults; must read true for any wall.
- English, ASCII, no filler headings (explanations in the (i)).

## 5. Popups
- Only modal: `EditorDecision`. Everything else (notices too): non-blocking `EditorPopup`.
- Ask only when something's at stake; one question per click; title = situation; message = what's at stake now; verb buttons naming the exact effect; only needed options; Enter = safe default; Esc/X = Cancel.
- Each button does exactly its label, follow-through included.
- **One real test per button:** real window, rig, `Temp/` files; `EditorDecision.Responder`; `SendEvent` clicks; assert the full effect.

## 6. Check
- Capture (dark skin) at default width + 620 pt: rows, widths, (i) column, tables, warnings, inapplicable fields shown (`visual-check`).
- Dev-only rows off by default, labelled (`20` §1).
