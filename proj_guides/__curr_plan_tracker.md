# Plan tracker: Lab round P3.5b3b (the audiences become Expert · Fun; one Editor redraw while the page loads)

GATE: Lab. Brief: `__AI_worker.md` "And now". Model: calls 33 d-e, 37, 38, 39 (`_4.2_Lab_Merge_Plan.md` §5). Close on the feature tier.
Scratch: `scratchpad/p35b3b/` (HEAD's copy `h/`, served on 8643).

## Plan (by the brief's items)
0. [x] HEAD measured before any change (`p35b3b/lt.js`, 3 runs on 8643): load 17.0 / 25.4 / 22.2 s, 5 Editor redraws to load.
1. [x] **Expert · Fun** (`core/profile.js`): `PROFILE_AUDIENCES=["expert","fun"]`, `D.app.audiences` {expert: Explorer's values
   (mascot "", preset first, nothing hidden), fun: Family's (lively, family, hidden {})}, `defaultAudience="expert"`, age band Fun 7-11;
   the one English name map `AUDN` moves beside `PROFILE_AUDIENCES` (app-tab's `APP_AUD_NAME`, scheduler's `AN` read it / `GD_AUD`).
   Words: `aud_expert`/`aud_fun` (+ lines; PROPOSED for CardStrings), Skip = Expert. Every src reader (audit list): audiences.js, app-tab.js,
   kit.js, settings.js, guidance (catalog `auds`, `GD_AUD(S)`, hunt `aud:"fun"`, service's "Fun on a Solemn wall", scheduler defaults,
   present, editor's rows), scenes.js, voice-test, voice-coverage, size.js, help texts.
2. [x] **The migration**: words: the base texts (content.js r2, r4; tour.js g0) become Expert's; Fun's own words = Family's (r2, g0, the
   r9 AI draft) + Explorer's r4 (the base changed under it; stale against the new base); `OV_BASE="expert"`. Cells: `core/scope.js`
   `SCOPE_RENAMED={audience:{explorer:"expert",family:"fun"}}` read only by `scopeRekey` (a table naming a renamed option is an older config:
   each old cell to its new option, the old Expert's dropped), from `scopeExpandAll`.
3. [x] **One redraw on load**: `editor/shell.js` `renderEditorLater()` (before the load event: held, one draw after it; after: one draw
   after the task, asks folded); callers: voice.js (voice sets x2, voiceschanged), tour.js (music), agent.js (Claude, keys), kit.js (Mode),
   guidance/editor.js (the simulator's foldout), azu3d.js (models, import). Kept apart, with why: settings.js Forget's 900 ms (a
   feedback), shell.js Find (typing pause, caret), shell.js:70 (its check runs after the toggle's listeners), the AI drafts' answers
   (a request the developer waits for, never at load).
   Measure after (3 runs, mains, CPU < 40 %).
4. [x] **Tests**: HEAD word dump -> `tests/test11p_base.json`; new `tests/test11p.js` ([names] [words] [values] [rekey] [load] [none] +
   MUTATE); test11l re-recorded on HEAD's copy (48 combinations); the 37 files renamed / rewritten; test10h [look], test11b [panels]
   rewritten; test11c / 11d / 11e plain reset checked. Reruns alone: 11o 11n 11m 11k 10h 11b 11l; `runtest8.ps1 -tabs app` bad=0.
5. [x] **LOOK**: before (8643) / after captures, mosaics, pixel diff named; the Editor (dark skin).
6. [x] **Docs**: EDITOR_INDEX v2.3.12, STATE_MAP, PROTOTYPE_STRUCTURE, README, merge plan "P3.5b3b done", this tracker.
