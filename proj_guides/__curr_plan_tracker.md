# Plan tracker: Lab round P3.5b5 (words by audience: each content word is a Language · Audience cell; the core run's reds)

GATE: Lab. Brief: `__AI_worker.md` "And now". Model: calls 33, 34, 35, 37, 40, 41 (`_4.2_Lab_Merge_Plan.md` §5); survey
`lab_src/tools/p35b_map.md` §6.1 b5, §7 points 9-10. Close on the feature tier (no CORE). Scratch: `scratchpad/p35b5/` (HEAD's copy
`h/`, served on 8643; the Lab on 8642).

## Plan (by the brief's items)
1. [x] **Words by kind, declared once** (`core/scope.js`): `SCOPE_KINDS` gains `ui` (Language only); `SCOPE_WORD_KINDS`; a word's
   cell key is its options alone ("en|fun"; an interface word's {en, pt} already its two cells). The content families declared as
   `words` in `SCOPE_FIELDS` (the elements' word fields from `FIELDS`, blocks, hero, sections, steps, quiz, guess, find, asks, end
   questions, terms, topics, the mascot's introduction); `D.words.tx.*` as `ui`. One read (`scopeWordCell`, `pv`), one write
   (`scopeWordSet`, a word's language path through `scopeSet`), the fill in the same language only (`scopeWordFill`).
2. [x] **The migration**: `scopeExpandAll` puts a word written by language into its cells (each audience its language's text) and
   adds an empty cell for a new option; Fun's own words (r2, r4, g0) written in the data (`TAud`), terms.js's patch gone (Expert's
   r4 marks the term in the text); `D.words.ov`, `ovMap`, `setOv`, `ovState`, `hashOf`, `L.answer` and 3.3.9's grid gone; 3.3.9's
   node gone (its blocks-shown table to 3.3.7 as "Shown to each audience"); the AI draft as a mark on the box (`w.ai`, Still right);
   Draft with AI moved to the Texts check (8.3, a content row of one audience).
3. [x] **The readers**: `wordFor` (the cell, no key iterated), `wordIn` (no `o.en`), `L`, terms.js `termUses`, texts.js
   `txInputs`, autotour (`atHash`, `atEdited`, newTokens), guidance editor (`L1`, `stepTextIn`), catalog, game-ask hint, mascot
   intro and name, voice coverage and voice test (no `ovMap`); the writers through `kWordSet` (tour, person, tell-more, tour-end,
   dock, lenses, element fields, texts, terms); `audienceNow` cheap (`profileAudience`).
4. [x] **One word list** (`editor/words-tab.js` `locRefs`): every word, content and interface, with the hero title, the topic
   names, Tell me more, After the gesture, the suggested questions, the end questions, the quiz's, the guess's and the find's words;
   `wordsEmptyAll` every language and (content) every audience; the bar's count and list, the Texts check (a row per audience) and
   the row ⚠ read it.
5. [x] **The reds**: test10f (publish.py packs a stale or missing pack), test10l / test10t (stale stubs), test10j (the measure counts
   only on-screen text), test10u (the reset keeps Playful's own glass), test9u (Expert's r2 over the cap), b4's stale 9r, 9k, 9t, 9x,
   9ja (the bar on PT); test11p, test11q, test8l to the end state.
6. [x] **test11r** and its three mutations.
7. [x] **Docs**: EDITOR_INDEX v2.3.14, STATE_MAP, LANG_MOTION_MAP, PROTOTYPE_STRUCTURE, README, the merge plan's "P3.5b5 done".
8. [x] **Closing**: the reruns, the self-tests (app, words, places), export_script, the captures and the pixel diff, the report.
