# Plan tracker: Lab round P3.5b3a (design varies only by Style and Mode; the core run's reds)

GATE: Lab. Brief: `__AI_worker.md` "And now". Model: calls 33, 35, 36, 37 (`_4.2_Lab_Merge_Plan.md` §5). Close on the feature tier.

## Plan (by the brief's items)
1. [x] **Playful's picks become cells** (`core/theme.js`, `core/profile.js`, `editor/app-tab.js`): the style option's `picks` go; each
   style option declares `own` (its own value of every knob: Premium the theme's, Playful Cobalt / Round / Solid). `D.app.theme`'s knob
   slots are born as cells per style (`scopeFull`, the style's own). `profileResolve`: the knob = the cell (no `lp[k]||A[k]||W[k]`);
   `profileEnv` without picks; `themeResolve` without `look.picks`; 1.2's "the look picks ...: applies with Premium" notes go.
2. [x] **The audience's design goes**: `D.app.audiences` loses roundness, density, ornaments; 1.1's three rows and BEHAVIOUR's
   regexp; `audiences.js` `dataset.orn` and the `aud-<a>` class; `audiences.css` sticker / off rules (lint ratchet entry gone). `SCOPE_FIELDS`:
   the card's named looks become kind `design` (Style · Mode). Migration: `scopeExpandAll` re-keys a table keyed by other dimensions
   (`scopeRekey`: each new cell takes the old cell of the same options, the visitor default (Explorer) for a dimension the field lost).
3. [x] **Empty design cell = the style's own value** (`core/scope.js`, one place): a declaration carries the style's own value (knobs:
   the style option's `own`; a component option: its `def` by style; the card's looks: their shipped value, `SCOPE_SHIPPED`); `pv` returns
   it for an empty design cell, "" for words; `scopeCell` is the raw cell (the Editor's controls and the ⚠); the ⚠'s tooltip by kind.
4. [x] **The core run's reds**: test10g [resolve], test10i, test10j [bar] (+ its theme reset), test10k [seg] (+ [select], [mark], stale
   since b2b, never reached), test10x, test8l rewritten to the end state; test9n (the check: the ring waits for the redrawn Editor's
   frame), test9r (the check: the bar is 68 px taller since b2b); `tests/pw.js` one navigation limit; the load event's cause named.
5. [x] **Docs**: EDITOR_INDEX v2.3.11, STATE_MAP, THEME_MAP, PROTOTYPE_STRUCTURE, README (test11o, test11l, pw.js), merge plan
   "P3.5b3a done", this file.

## Tests (feature tier)
- [x] new `tests/test11o.js` [playful] [design] [migrate] [empty] [names]: 16 / 16; MUTATE 6 red ([playful], [design], [empty])
- [x] reruns alone, all green: test10g 43, 10i 20, 10j 21, 10k 16, 10x 40, 8l 31, 9n 37, 9r 28, 9da 67, 9se 12, 11n 31, 11k 45, 11l 7 (re-recorded, 72 combinations); MUTATE 11n 6 red, 11l 2 red, 10i 7 red, 11k 9 red
- [x] `tests/runtest8.ps1 -tabs app`: ok=65 behaviour=161 bad=0 (the self-test's words map refreshed before each signature: `audiences.js` modelSig.before)
- [x] LOOK: before (HEAD on 8643) / after captures, pixel diff named; Editor 1.1, 1.2 Accent on Playful · Dark, an emptied cell's ⚠
