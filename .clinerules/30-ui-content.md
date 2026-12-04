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

## 3. Design quality (the bar every print is judged against)
**First principle: design serves use.** Wow never costs readability, ease or speed; the use itself must feel satisfying and interesting. An effect that hides text, slows a task or confuses → redesign it.

### 3.1 References (open them before designing; judge every print against them)
- `design_examples/ex_imgs/`:
  - `Before_After_immersive_premium_big_images_*` (light, dark, light_glass), `before_after_big_images_glass_components`: a boxed card becomes one immersive piece: the picture large, text on a soft gradient, few glass buttons;
  - `Before_After_big_images_3D_multi_level`: depth by layers;
  - `back_shadow_smooth_and_adjusted_to_text_light`: the shadow hugs the text or piece, never a black rectangle;
  - `AR_world_cards_floating_various_components_1`: pieces floating in the world off a card;
  - `premium_light_dark_text_on_paper_map_card`: Premium text on paper and map, light + dark.
- `design_examples/kids_styles/` (`animals_jungle`, `duolingo_colors_textures`, `playfull_1`): Playful = bold flat shapes, rounded, layered, strong colour, textures.
- `design_examples/motion/MOTION_PATTERNS.md` (16 patterns + rules; numbers are estimates) + `frames/` (parallax, filmstrip, bento, depth).

### 3.2 Look: modern, immersive, minimal, depth
- Big pictures behind; pieces over them with volume: glass / translucency, a thin light rim, a soft shadow fitted to the piece.
- One focal point per screen; few solid buttons; every element earns its place; no generic template layouts.
- **Premium** = one calm piece, restrained colour, the picture leads. **Playful** = bold, rounded, colourful, layered.
- **Style is a skin over one structure:** layout, reading order and reading sizes stay; Playful dresses them (e.g. a card shown on the wall: Premium = a clean glass panel; Playful = the same panel as a signpost or a pinned note).
- Progressive disclosure: marker/label first, card on request.

### 3.3 Motion: alive, never in the way
- Every touch answers: press scale, highlight, haptic tick, sound where it helps.
- Transitions say where things come from and go: expand from the origin, fold back into it (e.g. the AR panel zooms out of the AR button and returns to it).
- Depth, 3D, parallax for wow; short and interruptible; Reduce Motion = still, no springs.

### 3.4 UX: usable, clear, free
- Effective, efficient (fewest taps), satisfying.
- Intuitive, clear affordances: a button looks pressable; icons keep their known meaning (gear = settings, sliders = filters).
- **Control and freedom:** enter, leave, back, undo, stop, minimise: always one obvious way. Destructive actions placed apart from frequent ones (e.g. card header: X on the left = close + stop the guide; ⌄ on the right = minimise, the guide goes on; swipe down = minimise; Stop offers Continue).
- **System status always visible** (e.g. the AR status dot; the guide's ring on the AI button).
- Discoverable: each gesture has a visible twin; first-time hints once.
- One way to do each thing: no duplicate controls or second homes.
- One visual code, one meaning: e.g. a marker's outline = its category, never reused for selection (selection = lift, scale, glow or a halo outside it).

### 3.5 Layers over pictures (glass) and contrast
- Contrast = the text or icon against the final pixels right behind it (picture + every layer composited); the layers need no contrast between themselves.
- Text ≥ 4.5:1, aim 5:1 over the camera/walls; large text (≥ 24 px, or 18.7 px bold) and meaningful icons ≥ 3:1.
- A container needs its own 3:1 edge only when its shape is the only cue (an input field, a toggle's state); a labelled button does not.
- Measure on the worst pixels behind (sunlit white tile under light text, dark blue under dark text), not the average.
- The rule per letter (2026-12-04, WCAG F83 "behind each letter"): in each letter ≥ 95 % of its stroke pixels at the threshold, none under 3:1; the worst-pixel check is the quick first pass (passes = done).
- Over the camera or a photo, one glass per mode: light mode **light glass + dark ink** (~30 % linear tint ≈ 6:1); dark mode **dark glass + light ink** at 86 % linear (white tiles in sun need ~84 %). One density: every piece on it (bar, top buttons, labels, chips, Mini) the same tint and blur.
- The lightest tint that keeps it; blur and soft text shadow help but are not counted; Bright light may raise the tint.
- Unity path: tint + rim + shadow native; backdrop blur = a downsampled camera texture (Build, mobile cost).

### 3.6 Accessibility and formats
- Text ≥ 4.5:1 (§3.5), light + dark, outdoors; taps ≥ 44 px; never colour alone (the glyph changes too); screen readers tested for real; text size + Reduce Motion honoured.
- Every core feature works without the camera.
- **User tests = the developer's Android tablet:** every screen is designed in four formats (phone + tablet × portrait + landscape), from one layout rule set on tokens (format classes on the root, breakpoints + safe areas as data; no per-screen hacks). Designed in the Lab first (L2e on), then Unity.
