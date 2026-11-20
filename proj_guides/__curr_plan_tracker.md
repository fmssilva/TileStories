# Plan tracker: Lab round P3.5b4 (word boxes: a word is one box, in the bar's language; no data change)

GATE: Lab. Brief: `__AI_worker.md` "And now". Model: calls 33 (no All), 35 (an edit reaches the bar's cell only), 37 b (an empty
word shows nothing, with the ⚠), 40 c (`_4.2_Lab_Merge_Plan.md` §5); survey `lab_src/tools/p35b_map.md` §6.1 b4, §5 test 5, §7.5.
Close on the feature tier. Scratch: `scratchpad/p35b4/` (HEAD's copy `h/`, served on 8644; CORE's worktree on 8643 left alone).

## Plan (by the brief's items)
1. [x] **`kWords`** (`editor/kit.js` + `kit.css`): one box in the bar's language (`scopeBarAt().lang`), the module's own attributes
   for that language (its listener writes that language only), `data-kw="<lang>"` written only here; a text box, a text area, a list
   (one item a line) or a module's control (a select: the game word); the other language under it (fallback, else the first other),
   read only, "EN is empty" in words; `data-kwempty` on an empty box -> `row()`'s ⚠ (rowWarn) or the cell's own ⚠ in a table; kinds:
   required (⚠ when empty), optional (⚠ only when another language has it), inherit (an empty box shows the part's own words: no ⚠).
   `kWordsHead()` the tables' one column. A change on a box redraws once (renderEditorLater: the ⚠ and the count).
2. [x] **0 › Editor tools › "The other language under a word"** (Shown, the default / Hidden; `ui.wordOther`), the bar's third
   preference beside "Filling an empty field" (the same `pref` widget: the bar is outside `#ed`, so not `pseg`'s `@path` write).
3. [x] **Empty words show nothing** (`services/language.js` `wordFor`: the language's text or nothing, no per-word fallback; the
   Fallback language stays the language the phone opens in when the visitor's is not offered); the bar's "⚠ n empty" counts the
   wall's words empty in the bar's language (`wordsEmptyAll`, words-tab.js, from `locRefs`), each a link to its row; the Aa button's
   "n missing" reads the same empties ("n empty"). The Texts check (8.3) stays the translators' table (every language side by side).
4. [x] **Every word place on `kWords`**: texts.js `txInputs` (txPanel, guidance Says / jokes, autotour intro lines, tour-end
   templates), components.js `fieldsFor` (ltext, litems), card-tab.js section names, marker-tab.js Open Row words (inherit) and the
   Header title, guide/tour.js Says, tell-more.js (optional), person.js after the gesture (optional), dock.js suggested questions,
   mascot-profile.js Name and First introduction, tour-end.js own questions, guidance/editor.js (the quiz's question / answers / why,
   the guess's question, Don't say it!'s word and span (selects), the find's name), game-ask.js hint (optional), words-tab.js term
   definition (optional), audiences/lenses.js topic names. Exceptions: the Texts check (8.3), 3.3.9's audience words grid (b5).
5. [x] **The self-test's texts walk** (`selftest-texts.js`): each tab drawn once per language (the bar on it), each box walked in its
   language.
6. [x] **Tests**: new `tests/test11q.js` ([box] [pairs] [other] [empty] [widget] + MUTATE x3); test10o [word] rewritten (the chain);
   reruns alone: test9o, test9se, test11n, test11m; self-tests: `-tabs app`, `-tabs words`, `-tabs places`, `-tabs guide`, `-tabs card`.
7. [x] **LOOK**: before (HEAD on 8644) / after, EN and PT: the Story paragraph, a step's Says, a game's words, a section's name, a
   topic name; the other language Hidden; an emptied PT word (⚠, the phone on PT showing nothing). Mosaics in the scratch folder.
8. [x] **Docs**: EDITOR_INDEX v2.3.13; LANG_MOTION_MAP (the word box, wordFor); PROTOTYPE_STRUCTURE (`kWords`); README (test11q);
   merge plan "P3.5b4 done" under item 33; this tracker.
