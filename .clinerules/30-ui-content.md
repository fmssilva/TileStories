# 30 · UI, design, content
Shared. Invariants of every screen. Concrete rules: POI Editor → `_5.1` §0 (skill `editor-rows`); visitor UI → its decision doc + mockup prints + decisions file (`design_review/decisions/`); never the Lab (`00` §6).

## 1. Tokens
- **No literal colour, size, spacing, radius, font, duration** in C#, UXML, USS. Use `--ts-*` (ctx.py prints role lines).
- **Homes:**
  - theme tokens: `Theme.default.asset` → generated `Theme.default.uss` (never hand-edited; `ThemeUssStaleTests`);
  - component sizes: its `*Tokens.uss` (sizes only, no colour) + `--ts-el-*`;
  - tests: `CardTestInput.TokenPx("--ts-...")`, never retyped.
- **Missing role → proposal to the Architect,** never a local value or private palette.
- `ThemeTokenGuardTests` allow-list: a reason per line, shrink only.
- **Every visible part comes from the App-tab kit** (one part per concept, `plans/U-CL/U-CL_master.md` §1); the kit-use guards (`KitUseGuardTests`, AT-143) are shrink-only ratchets, each line owned by a U-CL round. Dev-only tools (`Framework/DevTools`, every `<Domain>/Dev/` gallery) are exempt: they never ship and measuring overlays need known colours; the guards skip them by folder (AT-142).

## 2. Words
- No visitor words in code: string tables.
- Warm human guide voice: inviting, varied, never templated ("Now the story."); place name sparingly; every wall language.
- **Credits/licences = warnings until publishing:** severity `warning`, record named, no gate/build/test fails. One "Before publishing" review.

## 3. Design quality (the bar every print is judged against)
**First principle: design serves use.** Wow never costs readability, ease or speed; the use itself must feel satisfying and interesting. An effect that hides text, slows a task or confuses → redesign it.

**Fundamental rule: build only from the App tab's styles and elements** (tokens, elements, components, panels, materials, effects). A domain never draws its own button, balloon, tab, selected state or look; it picks a component/material/kind and the style decides. Order for every feature: 1) use the App tab's elements as they are, with no look arguments; 2) a better look → proposed as a new global default of that element; 3) if needed, a new element/skeleton for the App tab (for this feature and future ones). The developer decides 2 and 3 with prints (`__AI_worker.md` §3 «THE look rule»). **A look defect on a kit element is fixed at its App-tab owner** (token, kit component, kind), so it is right everywhere; never patched in the domain that showed it. Check: no `ts-style-*` selector or style switch in the domain (Lab ratchet `lab_src/tools/theme_ratchet.py`).

Design and decision mockups: skill `design-study` (recommended whole first, labelled options, "Recomendado").

### 3.1 References (open them before designing; judge every print against them)
- `design_examples/ex_imgs/`:
  - `Before_After_immersive_premium_big_images_*` (light, dark, light_glass), `before_after_big_images_glass_components`: a boxed card becomes one immersive piece: the picture large, text on a soft gradient, few glass buttons;
  - `Before_After_big_images_3D_multi_level`: depth by layers;
  - `back_shadow_smooth_and_adjusted_to_text_light`: the shadow hugs the text or piece, never a black rectangle;
  - `AR_world_cards_floating_various_components_1`: pieces floating in the world off a card;
  - `premium_light_dark_text_on_paper_map_card`: Premium text on paper and map, light + dark.
- `design_examples/kids_styles/` (`animals_jungle`, `duolingo_colors_textures`, `playfull_1`): Playful = bold flat shapes, rounded, layered, strong colour, textures.
- `design_examples/playful_balloons/` (README): the Balloons direction: a colour per button kind, hand-drawn wobbly panels, brush-stroke shapes.
- `design_examples/motion/MOTION_PATTERNS.md` (16 patterns + rules; numbers are estimates) + `frames/` (parallax, filmstrip, bento, depth).

### 3.2 Look: modern, immersive, minimal, depth
- Big pictures behind; pieces over them with volume: glass / translucency, a thin light rim, a soft shadow fitted to the piece.
- One focal point per screen; few solid buttons; every element earns its place; no generic template layouts.
- **Premium (Glass)** = one calm piece, restrained colour, the picture leads; dense glass with volume (rim, inner shadow, drop shadow).
- **Playful (Balloons)** = the same glass and relief as Premium, plus a fine, soft, uneven brush line on every element (AT-275): irregular wobbly panels, a brush-like line of varying width, a few pieces slightly rotated, depth and volume (lip, hard shadow, shine), still minimal. More colour, with meaning (a colour per action or role). Occasional fun touches (balloon, sign post, tape, the little drops), never everywhere; no small dots that read as status badges.
- **Style is a skin over one structure:** layout, reading order and reading sizes stay; Playful dresses them (e.g. a card shown on the wall: Premium = a clean glass panel; Playful = the same panel as a signpost or a pinned note).
- Progressive disclosure: marker/label first, card on request.

### 3.3 Motion: alive, never in the way
- Every touch answers: press scale, highlight, haptic tick, sound where it helps.
- Transitions say where things come from and go: expand from the origin, fold back into it (e.g. the AR panel zooms out of the AR button and returns to it). One ready add-on: given the origin and the target, the open/close zoom is automatic.
- Every effect comes from the shared Effects library (1.2 › Effects: motion, sound, haptic presets; each style picks its defaults per role); parts and page templates pick a preset, never a local one-off.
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
- The rule per letter (WCAG F83 "behind each letter"): in each letter ≥ 95 % of its stroke pixels at the threshold, none under 3:1; the worst-pixel check is the quick first pass (passes = done).
- Over the camera or a photo, one glass per mode: light mode **light glass + dark ink**; dark mode **dark glass + light ink**. The density is the style's opacity token per mode (values only in the theme; the per-letter floor is a warning). One ladder (AT-263): n1 on the wall, n2 on n1, n3 inside a sunk part; the same step reads the same token everywhere.
- The lightest tint that keeps it; blur and soft text shadow help but are not counted; Bright light may raise the tint.
- Unity path: tint + rim + shadow native; backdrop blur = a downsampled camera texture (Build, mobile cost).

### 3.6 Accessibility and formats
- Text ≥ 4.5:1 (§3.5), light + dark, outdoors; taps ≥ 44 px; never colour alone (the glyph changes too); screen readers tested for real; text size + Reduce Motion honoured.
- Every core feature works without the camera.
- **Four formats:** every screen in phone + tablet × portrait + landscape, from one layout rule set on tokens (format classes on the root, breakpoints + safe areas as data; no per-screen hacks). General breakpoints (short side ≥ 600 = tablet; wider than tall = landscape), never one device; nothing waits for a device session. Decided in the looks + formats round, then Unity.
