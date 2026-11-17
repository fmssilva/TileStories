# Plan tracker: merge P2.3a (the voice's Editor and Settings rows, the App tab's Settings, the language service)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P2.3a". Lab: `proj_guides/_4.2_TileStories_Lab/lab_src`.

## Steps
1. [x] `services/language.js` (new, after `core/profile.js`): `D.wall.langs` defaults (moved from `card/languages.js`; each language its `locale`;
   `near`), `LAB.phone.lang`, `langResolve` (pure), `langNow`, `langLocale`, `langName`, `langsOffered`, `wordFor` (Unity's order),
   `fmtNum`, `fmtList`, `withLang`, the `langPack` registry + `langPackMissing`, the phone's `lang` / `dir`.
2. [x] `P.lang` -> `P.profile.lang` ("" = no pick): every reader on `langNow()`, every writer on `setProfile` / `withLang`; Forget clears it.
   `check_structure.js` counts `P.lang` and a `lang === "pt"`-style comparison outside `services/language.js`: 0.
3. [x] The bypasses: the visible words into the table with owners; the locale picks on `langLocale()` (recognition, the AI, the device
   voice); the grammar on packs (`core/words`, `guide/autotour`, `guide/tour-end`, `guidance/scheduler`, `guidance/catalog`); numbers on
   `fmtNum` (the speed chip, Settings), the list on `fmtList`.
4. [x] Languages & Terms rows (kit widgets, demo, Undo): a locale per language, Ready for visitors (read only), Opens in (now read),
   Same language another region; RTL out of the Add list; the Card tab's Preview language row removed; the preview bar's phone language
   (LAB); the profile bar's Language on `P.profile.lang`.
5. [x] Guide tab › Voice and guide: its rows in `editor/guide-voice.js` (moved out of `guide/voice-test`, `guide/tour`,
   `guide/mascot-profile`, `agent/agent`), each with its demo; Offered to visitors; carry-overs (labels whole, Coverage's demo on its
   row, `inventory.json`, Don't say it!'s "1 times").
6. [x] App tab › Settings (`D.app.settings.guide` + `.language`), the visitor's Settings › The guide (the mascot too) and Language, Forget.
7. [x] Build 0; captures (PT phone: step + tip, card, tour's end, Settings 1,5x; French no pack; Editor Voice and guide, App › Settings,
   Languages & Terms), judged, fixed.
8. [x] Tests (MUTATE each): test10o (Node: langResolve, wordFor, fmt, packs), test10p (the language by real clicks, no pack, the
   Portuguese sweep), test10q (the voice's Editor and Settings, Undo, the carry-overs). Joined the core set.
9. [x] Self-test every walk bad=0; `node run_tests.js --core`; reruns: test10i/k/l/m/n + every file reading `P.lang`.
10. [x] Docs: PROTOTYPE_STRUCTURE, README, STATE_MAP, VOICE_MAP, LANG_MOTION_MAP.
