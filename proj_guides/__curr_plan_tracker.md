# Plan tracker: Lab round P3.1 (the guide's palettes onto --ts-*, the approved theme additions)

Brief: `__AI_worker.md` "## And now". Spec: COMPONENT_MAP §5 row P3.1, §1.2, §2.2, §2.4; THEME_MAP §1.2, §2.2 rows 5-10, §2.3;
merge plan §5 calls 7, 10, 15, 17, 19. GATE: Lab (build at 0). A FULL run holds port 8643 while FULL_RUNNING exists: no browser test then.

## The vocabulary (one role per palette variable; no alias layer: every use renamed, every palette declaration deleted)
- grounds: panel `--ts-panel`, glass Mini `--ts-app-glass` (+ blur, `--ts-app-glass-edge`), a card in a panel `--ts-surface`, chips /
  fields / wells `--ts-surface-2`, tonal buttons (the talk button) `--ts-tonal`, the prompter's fade `--ts-sheet-open`; inverse = `--ts-ink`
  ground + `--ts-sheet-open` word (the gdcta precedent); always dark (captions, the prompter's capsule, media chrome) =
  `--ts-chrome-glass-hero` + `--ts-on-scrim`; marks over the wall: `--ts-on-scrim` + `--ts-chrome-glass-hero` halo.
- words: `--ts-ink`, `--ts-ink-2`, `--ts-ink-3` (faded, unsaid), `--ts-accent(-text)`, `--ts-on-accent`, `--ts-correct`, `--ts-wrong`.
- lines: `--ts-hair` (tracks, dividers, borders), `--ts-line` (grabber, strong rims); glass rims `--ts-glass-edge` / `--ts-app-glass-edge`.
- light: the word said `--ts-highlight` + `--ts-ink`; Aurora `--ts-aurora-light(-2)` (dark only).
- shadows: panels `--ts-elevation-2/3` (none in dark, W), floating over card / camera `--ts-glass-shadow`, inset lit edge `--ts-glass-hi`.
- golds (#FFD98A, #F2B544), terracotta, the coach orange, the old heritage blue, the Light glass lavender, Aurora mint -> `--ts-accent`.
- LAB stays literal: the iOS stand-ins, the Editor's demo chip, the Editor's own tables (autotour, tell-more's Editor rows, agent console).

## Steps
- [x] 1. core/theme.js: B1 `--ts-touch-target` (from CardTokens, replaces `--ts-space-7`), B6 `--ts-pill-radius` 24 / `--ts-chip-radius` 16
      (no `--ts-radius-pill`), B8 `--ts-icon-stroke` a length 2px / Playful 3px, D1 `--ts-chrome-disc` 36 (D.theme.card: CardTokens.uss's),
      B16 tonal dark #3A3631, B26 highlight dark <=14 %, B27/B28 Aurora 20 % / 9 %, C10 Glass Solid = blur 0 only, F27 `--ts-picture-dim`;
      new PROPOSED where a role is missing (wall mark, correct / wrong fills). Rename the users.
- [x] 2. The guide's palettes onto the roles: guide/dock.css (+ dock.js morph), guide/panel-look.css, guidance/present.css (`--bt-*`),
      guide/teleprompter.css (`--tl*`), guide/highlight.css (`--hl*`: one wash, no color-mix), tour-end, tour, tell-more, game-ask,
      controls, hero-start, focus, demo-hand, tour-scroll, saved-place, readalong, voice-test; world/camera-ask.css, guide-button.css/.js;
      agent/agent.css (visitor parts); guidance/present.js glint.
- [x] 3. Call 10's darks on every B surface (I12): no #0F1012 / #221D45 / #141312 / #1C1A21 left on a visitor surface.
- [x] 4. Editor: App › Design system › "Additions for the ThemeAsset" (every proposed token, option, font, its values and its approval).
- [x] 5. Build at 0; ratchet lowered; LOOK: guide, dock (4 Looks), a tour step, the card's dark sheet × Premium / Playful × light / dark.
- [x] 6. Tests: test10g extended (card tokens vs CardTokens.uss, call 15/17 pins, C10); new test10t (Node: no palette left, the static
      scan) + test10u (browser: the guide's reach by real profile-bar clicks; C10 Playful glass under Solid), each MUTATE=1; core set += them.
- [x] 7. Self-test every walk bad=0; `node run_tests.js --core`; rerun alone every test reading the renamed variables / guide colours.
- [x] 8. Docs: PROTOTYPE_STRUCTURE, README, STATE_MAP, THEME_MAP, COMPONENT_MAP (P3.1 done), `_4.1.7` v1, the merge plan tracker.
