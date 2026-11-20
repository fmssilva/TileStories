# Plan tracker: Lab round P3.5b2b (edit any option, the dimensions independent)

GATE: Lab. Brief: `__AI_worker.md` "And now". Model: calls 33, 35, 36 (`_4.2_Lab_Merge_Plan.md` §5). Close on the feature tier.

## Plan (by the brief's items)
1. [x] **Dimensions independent** (`core/profile.js`): `profileOptions` = the visitor's pick, else the dimension's default (style: the wall's
   style; length: `D.app.defaultLength`; audience: `D.app.defaultAudience`). Go: `D.app.audiences.<a>.style/.length`, `lengthLocked`,
   `style:"auto"`, the length follow pick `""` (setProfile's reset, the demos, guidance/service.js, guidance/scenes.js), Settings' Auto,
   the words `style_auto` / `length_locked`, 1.1's two audience rows, the bar's lock and "· Family's", BEHAVIOUR's style|length.
   `D.app.theme.mode` = "follow" (Phone). Help texts rewritten.
2. [x] **Edit any option**: view only goes (`shell.js` capture, `edViewOnly`, `ED_VIEW_FREE`, kit.css, `barOff`, the line,
   `profileOffDefaults`, `profileToDefaults`, `data-pfback`). The hold stays: its own line "The phone previews a pick in its Settings"
   + Back to the bar. Every Editor write passes the bar's options (`scopeBarAt()`, kit.js) as `at`; path controls read the bar's cell.
3. [x] **Undo names the options**: `undoSnap(before,label)`, steps `{d,label}`; the shell's write point finds the declared cell that
   changed (diff of the declared paths), the row's label, the value's words, the cell's options -> "Accent → Garden (Premium · Dark)";
   the Undo button reads "↶ Undo: …" (Redo the same); an undeclared change reads "↶ Undo" as today.
4. [x] **Filling an empty field**: bar row (0 › Editor tools) For everyone / Only this option, `ui.scopeFill`; `scopeSet`'s fill reads
   it; a clear ("") writes its cell only. Clearing: Delete / Backspace on a declared control (one uniform way), a text field emptied.
   Typing and sliders fill at their change, not per keystroke.
5. [x] **The ⚠**: `row()` marks a declared row whose bar cell is empty (passive, tooltip names the options); `scopeEmptyAll()` (core);
   the bar's "⚠ n empty" opens a list (field name › options), each a link: the bar on those options, the row opened (`edFindRow`,
   plan.js). Draw time of the Guide tab within 10 %.
6. [x] **Docs**: EDITOR_INDEX v2.3.10, STATE_MAP, PROTOTYPE_STRUCTURE, THEME_MAP, README (test11n), merge plan "P3.5b2b done", this file.

## Tests (feature tier)
- [x] new `tests/test11n.js` [edit] [undo] [fill] [warn] [indep] [names] + MUTATE (fill overwrites, audience sets style, Undo label w/o options)
- [x] `test11k` (scope core: fill from ui, clear never copied, scopeEmptyAll) and `test11m` (the bar) updated, green
- [x] `tests/runtest8.ps1 -tabs app` bad=0
- [x] captures + pixel diff vs HEAD on 8643; mosaics in the scratch folder

## Index nodes
- 0 · Editor tools › the scope bar: "Filling an empty field", "⚠ n empty" and its list (no new node). 1.1 Profiles: the audience
  table loses two rows.
