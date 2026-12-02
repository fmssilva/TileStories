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
- One focal point per screen.
- Every element earns its place.
- No generic template layouts.
- Progressive disclosure: marker/label first, card on request.
- **Accessibility:** text ≥ 4.5:1 (large text, UI boundaries ≥ 3:1), light + dark, outdoors; taps ≥ 44 px; never colour alone; screen readers tested for real; text size + Reduce Motion honoured.
- Every core feature works without the camera.
- **User tests = the developer's Android tablet:** every screen is designed in four formats (phone + tablet × portrait + landscape), from one layout rule set on tokens (format classes on the root, breakpoints + safe areas as data; no per-screen hacks). Designed in the Lab first (L2e on), then Unity.
