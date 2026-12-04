# 30 · UI, design, content
Shared. Invariants of every screen. Concrete rules: POI Editor → `_5.1` §0 (skill `editor-rows`); visitor UI → its guide + decision sheet.

## 1. Tokens
- **No literal colour, size, spacing, radius, font, duration** in C#, UXML, USS. Use `--ts-*` (ctx.py prints role lines).
- **Homes:**
  - theme tokens: `Theme.default.asset` → generated `Theme.default.uss` (never hand-edited; `ThemeUssStaleTests`);
  - component sizes: its `*Tokens.uss` (sizes only, no colour) + `--ts-el-*`;
  - tests: `CardTestInput.TokenPx("--ts-...")`, never retyped.
- **Missing role → proposal to the Architect,** never a local value or private palette.
- `ThemeTokenGuardTests` allow-list: a reason per line, shrink only.

## 2. Words
- No visitor words in code: string tables.
- Warm human guide voice: inviting, varied, never templated ("Now the story."); place name sparingly; every wall language.
- **Credits/licences = warnings until publishing:** severity `warning`, record named, no gate/build/test fails. One "Before publishing" review.

## 3. Design quality
- **References:** `proj_guides/design_examples/` (`ex_imgs/`: AR pieces floating off a card; before → after pairs = a boxed card becomes one immersive piece: the picture large, text on a soft gradient, few solid buttons; `kids_styles/`: Playful = bold flat shapes, rounded, layered depth, strong colour). Judge every print against them (skill `visual-check` §1). Motion: `motion/MOTION_PATTERNS.md` (16 patterns + rules; its numbers are estimates).
- **Look:** big pictures behind; pieces over them with volume: glass / translucency, a thin outline, a soft shadow fitted to the piece (never a black rectangle or blur blob); Premium vs Playful colour.
- **Motion:** interactive, effects, depth, 3D, parallax, sound, haptics (`motion/`).
- **UX:** effective, efficient, satisfying; intuitive; clear affordances; user control and freedom (enter, leave, back, undo, stop, minimise); system status always visible; discoverable; simple and minimal.
- **Layers over pictures (glass) and contrast:**
  - contrast = the text or icon against the final pixels right behind it (picture + every layer composited); the layers need no contrast between themselves;
  - text ≥ 4.5:1, aim 5:1 over the camera/walls; large text (≥ 24 px, or 18.7 px bold) and meaningful icons ≥ 3:1;
  - a container needs its own 3:1 edge only when its shape is the only cue (an input field, a toggle's state); a labelled button does not;
  - measure on the worst pixels behind (sunlit white tile under light text, dark blue under dark text), not the average;
  - use the lightest tint that keeps it; blur and soft text shadow help but are not counted; Bright light may raise the tint;
  - Unity path: tint + outline + shadow are native; backdrop blur = a downsampled camera texture (Build, mobile cost).
- One focal point per screen.
- Every element earns its place.
- No generic template layouts.
- Progressive disclosure: marker/label first, card on request.
- **Accessibility:** text ≥ 4.5:1 (large text, UI boundaries ≥ 3:1), light + dark, outdoors; taps ≥ 44 px; never colour alone; screen readers tested for real; text size + Reduce Motion honoured.
- Every core feature works without the camera.
- **User tests = the developer's Android tablet:** every screen is designed in four formats (phone + tablet × portrait + landscape), from one layout rule set on tokens (format classes on the root, breakpoints + safe areas as data; no per-screen hacks). Designed in the Lab first (L2e on), then Unity.
