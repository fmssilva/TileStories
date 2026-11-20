# Plan tracker: Lab round P3.5b2a · the scope bar (five dimensions and their names, one profile, view only off the defaults)

Brief: `__AI_worker.md` "And now". Lab: `_4.2_TileStories_Lab/lab_src`. No git writes. Scratch: scratchpad `p35b2a/`.
Close on: self-test bad=0 (walk on the defaults), `run_tests.js --core`, test11m, the 19 bar tests, every other edited non-core test alone.

## Model (decided)
- One store `P.profile`. Its dimension values: style premium|playful|auto (the audience's own), mode light|dark|phone (the phone's
  appearance), lang a code|phone (the phone's language)|"" (no pick), audience, length quick|classic|deep|"" (the audience's own).
- `profileDefaults()` = the five visitor defaults, plain values: style = auto (the audience's own, else the wall's style `D.app.theme.style`), mode =
  the wall's Default mode (follow -> "phone"), lang = Opens in (phone -> "phone", fallback -> the fallback's code), audience =
  `D.app.defaultAudience`, length = `D.app.defaultLength`. A pick of an audience resets length to "" (as today).
- Off a default = a dimension's resolved option differs from the defaults' resolved option (`profileOffDefaults()`).
- The bar: `scopeBar` (kit.js), tabs Style · Mode · Language · Audience · Visit length (options only, default marked, the follow tag),
  apart "Preview only": Text size, Reduce motion; the row "A pick in the phone's Settings" (`ui.scopeSettings` move|preview; preview
  holds the bar: `ui.scopeHold`); the view-only line with "Back to the defaults".
- View only (shell.js): while `barOff()` is not empty: a capture listener restores D after any Editor change and blocks typing.

## Steps
1. [x] look -> style rename (knob, `.ts-look-*`, D.app/wall.theme.look, readers, tests, labpage.py).
2. [x] core/profile.js: defaults, mode "phone", setProfile src, profileOff; language.js "phone" pick.
3. [x] kit.js scopeBar + kit.css; bar.js mapping.
4. [x] 1.1 "The visitor's defaults" five rows (Style, Mode moved from 1.2; Language from 8 Opens in; Audience, Visit length new); ref rows.
5. [x] shell.js view only.
6. [x] Words: Settings order and words, Phone, Settings title, Reduce motion, Who's exploring?, Captions bar; strings.py retirements.
7. [x] Build 0; captures (bar, Settings matrix, dock picker, onboarding); pixel diff vs HEAD on 8643.
8. [x] Tests: test11m (+MUTATE), test10j/10k[mark]/10h[mode]/10s rewrites, the 19 bar tests, [names].
9. [ ] Self-test bad=0; CORE; reruns.
10. [x] Docs: EDITOR_INDEX v2.3.9, THEME_MAP §3-4, LANG_MOTION_MAP, STATE_MAP, PROTOTYPE_STRUCTURE, README, merge plan item 33, tracker.
