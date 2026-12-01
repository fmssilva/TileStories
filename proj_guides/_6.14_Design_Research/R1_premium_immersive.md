# R1 · Premium: immersive, modern, 3D (2026-12-01, research)

- Scope: Premium only (light + dark); audience stays content.
- Inputs: the developer's 8 before→after refs; the Lab's `core/theme.js` + `components/`; M2 inventory; audit E; `_4.1.7`; prints F1 (On tap), S_states (notices). Web sources: §8.
- Proposals; every change to an approved value is named in §5-§6.

## 0 · What the refs teach (the "after" vs the "before")

| Ref | Layout | Type | Imagery | Depth / scrim | Buttons | Radius / space |
|---|---|---|---|---|---|---|
| 2 Weather | left-aligned, no centred column | numeral ~5× body, light; city bold | full-bleed photo = the screen's ground | tiles + nav = glass, 1 px light rim; photo darker under tiles | glass nav, underline tab | tiles ~20; one gutter |
| 3 Headphones | object fills the card, bigger, cropped | title bigger, white, on the image | no inset box: photo = card | bottom scrim clear → ~70 %; thin light rim | primary → **white filled pill**; secondary → **ghost outline** white | outer ~28; full pills |
| 4 Travel | photo top; its teal **bleeds down** as the ground | title + price on one line; price in an outline pill | colour sampled from the picture | colour gradient replaces the white box | 3 fills → **one** full-width white pill; the other → underlined text | chips translucent |
| 5 Profile | photo to the card edges | white text on a black scrim from ~55 % | portrait full-bleed | stats on the scrim, hairlines | white pill + **square glass icon button** in one row (bookmark moved off the photo) | action row grouped |
| 6 Plant | photo box gone; title + plant **are** the composition | huge condensed serif ~80 pt, leading ~0.9, left | alpha **cut-out** overlaps title, list, button | overlap = depth, no shadow; cream kept | unchanged, one filled pill | info rows calm under a loud hero |
| 7 Netflix | content-first dark; posters = UI | title treatment as image | full-bleed hero poster | bottom scrim; **floating glass pill nav** | white **Play** + glass **My List** | dark glass chips |
| 8 Flower Pot | type + object locked | high-contrast serif; a flower replaces a letter | lit 3D product on marble | real object, real light | ghost outline pill; pill with an **arrow disc** | generous margins |
| 9 Oldin | carousel of **arches**, neighbours peek (smaller, dimmed) | text on a circle path | cut-outs **break out of the arch** | arch mask + overflow = depth | arrow + star CTA | arch / scalloped frames; round avatars |

- **Across all 8:** the image is the surface; words on a scrim or beside a cut-out; one loud action; the serif as a picture; depth from overlap, not boxes.

## 1 · Principles (10)

1. **The picture is the surface:** bleed to the edges, words on a scrim, no inset photo box (refs 2, 3, 5).
2. **One loud action:** one filled pill; everything else is outline, glass or text (refs 3, 4; rule D5).
3. **Type as image:** the editorial serif at poster scale, left-aligned, leading ≤ 1.0 (refs 2, 6, 8).
4. **Break the frame:** a cut-out subject overlaps its mask or the title (refs 6, 9).
5. **The arch is ours:** arch, cusp and cartouche masks belong to the wall's content (ref 9; the panels' own baroque frames).
6. **Glass for controls, density for content:** clear glass only over rich, calm grounds; content plates stay dense (Apple Materials: no glass in the content layer, 35 % dim over bright).
7. **Depth = real centimetres:** z layers, a contact shadow on the wall, a lean toward the phone; not screen drop-shadows (visionOS Spatial layout; Aircord's layer stack).
8. **Three families, three grammars:** chrome (glass, sans, screen edges) · content (serif, arch, anchored, in the world) · system (solid ink, icon, an edge) (ARCore: minimal 2D overlay; Apple: control vs content layer).
9. **Motion starts where a thing lives:** scale from the anchor, reveal through the mask, morph into the sheet (M3 container transform; Dogstudio's guided camera).
10. **Wow once, calm always:** one showcase per wall; springs critically damped in Premium; Reduced = a 0.2 s fade (the existing budget; `_4.1.7` §2).

## 2 · Recipes per element

### 2.1 Panel / card
| | Premium default | Editor options (knobs) | Tokens |
|---|---|---|---|
| Ground | **Bleed + scrim:** the picture fills the card; scrim from 40 % height to the bottom | Imagery: **Bleed + scrim** · Boxed (today) · Cut-out (break the frame) · None (paper plate) | `--ts-scrim-start` 40 %, `--ts-scrim-alpha` 0.78, `--ts-scrim-tint` (from the picture's record, fallback `#0A0806`) |
| Scrim colour | sampled from the picture at import (ref 4), measured: words 4.5:1 at the worst pixel | Scrim tint: **From the picture** · Neutral | `--ts-scrim-hero` stays the fixed floor |
| Corner | top: arch (content family); bottom: `--ts-radius-l` 20 | Shape: Soft · **Arch** · Cusp · Cartouche | `--ts-arch-rise` 0.5 × width; `--ts-radius-card` = l |
| Rim | 1 px light rim on a dark scrim; none on paper | Rim: **On** · Off | `--ts-rim-on-media` #FFFFFF@0.24 |
| Text on it | eyebrow caps → serif title → 1 line lede, all white | — | `--ts-on-scrim`, `--ts-on-scrim-2` |

### 2.2 Headings (editorial serif scale)
| Role | Size / leading / tracking | Face | Use |
|---|---|---|---|
| Display XL (new) | 64 / 0.92 / -2 % | Fraunces 144 pt opsz, **Light 300** | Start, Hello hero |
| Display | 40 / 1.0 / -1 % | Fraunces 144 pt, SemiBold | sheet hero, page title large |
| Title | 26 / 1.08 / -0.5 % | Fraunces 72 pt, SemiBold | On-tap panel, card title |
| Heading | 20 / 1.2 | Atkinson 700 | sections |
| Eyebrow | 12-13 caps / +8 % | Atkinson 700 | category above a title |
| Body / Caption | 16/1.5 · 14/1.35 | Atkinson 400 | unchanged |
- Options: Type voice **Editorial** (XL on) · Quiet (today's 28/40). Title align **Left** · Centre. One italic word in a display line: **On** · Off.
- Tokens (new): `--ts-size-display-xl`, `--ts-leading-*`, `--ts-tracking-*` (no leading or tracking tokens today), font keys `fraunces_144_light`, `fraunces_144_semibold`, `fraunces_72_semibold`, `fraunces_italic`.
- Unity: TextCore has no variable axes, so use the static opsz cuts Fraunces ships (OFL); SDF atlas per cut; `letter-spacing` and `-unity-paragraph-spacing` exist in USS; line height via the font asset.

### 2.3 Buttons
| Kind | Premium | Options | Tokens |
|---|---|---|---|
| Primary | filled pill 48 (L 56); accent on paper; **inverse white on a scrim / dark** (refs 3, 5, 7) | Shape: **Pill** · Rounded; Trailing **arrow disc** (ref 8) On · **Off** | `--ts-pill-radius` 24; `--ts-on-media-fill` #FFFFFF, `--ts-on-media-fill-ink` #14110D |
| Secondary | outline 1.5 px (3:1) on paper; **ghost outline white** on media | **Outline** · Glass · Tonal | `--ts-outline-width` 1.5, `--ts-outline-on-media` #FFFFFF@0.7 |
| Tertiary | underlined text (ref 4) | — | ink only over glass (fixed rule) |
| Icon | glass disc 44 in a 48 target, in the action row (ref 5) | Shape: **Circle** · Rounded square | `--ts-icon-button-m` |
- Rule: one filled per view, already D5. New: on a scrim the filled pill is white, never accent (accent on photos fails the worst pixel).

### 2.4 Chips
- Over the camera or media: dense dark glass pill, white text (refs 4, 7). On paper: tonal. Selected: accent wash + 2 pt ring (today; it keeps one accent fill per view).
- Options: Surface **Glass on media** · Tint · Fill. Tokens: `--ts-chip-glass-media` #0A0806@0.55, `--ts-chip-radius` 16.

### 2.5 Nav bar and action bar
- **Floating glass pill**, 64 high, inset 16 from the screen edges and the home bar (refs 2, 7; Liquid Glass's control layer).
- Current tab: a **tonal pill** behind icon + label (minimal). The ✦ stays a 56 accent disc that overlaps the bar by 8 (the one primary).
- Options (1.2.4 Nav bar): Current **Pill** · Raised (today) · Underline; Placement **Floating** · Dock; Fill **Glass** · Solid.
- Tokens: `--ts-navbar-glass`, `--ts-navbar-inset` 16 (new), `--ts-shadow-overlay`.

### 2.6 Sheets
- The top = the picture's hero, bleeding under a glass grabber; Display 40 title over a scrim; top corners `xl` 30; body solid `--ts-panel`.
- When the sheet opens, the world UI **recedes**: labels go to 0.4 and the panel to 0.98 scale (visionOS: the window recedes on z). The camera dims only at Full (fixed rule).
- Options: Hero **Bleed** · Boxed · None; World behind **Recede** · Stay. Entry **Morph from the panel** · Slide (§4).

### 2.7 The three label families
| | (a) App chrome | (b) Content on the wall | (c) System notices |
|---|---|---|---|
| Lives | screen space, the top and bottom edges | world space, anchored to the place, on the wall plane | screen space, under the search bar or above the bar |
| Ground | **glass** (regular), neutral | **dense paper plate** 0.94 or a picture with a scrim | **solid ink plate** (inverse: dark in light mode, paper in dark mode); never glass |
| Face | Atkinson (sans) | **Fraunces** title | Atkinson 600, never serif |
| Shape | pill 24 | **arch top / cartouche tab** + a leash to its marker | rounded 12 + a status **icon disc** leading |
| Depth | soft overlay shadow | z layers + a **contact shadow on the wall**; leans to the phone | flat; no shadow (ink is enough) |
| Motion | fades in once after coaching | scale from the anchor + mask reveal | slides in from its edge, no spring; exit fade |
| Colour | ink on glass | ink on paper / white on the scrim | status colour only in the disc |
- **Today (S_states, F1):** search bar, notices and wall labels are all light rounded rects with ink text; told apart only by reading.
- **Test:** any two families differ in ≥ 2 of ground, face, shape.
- (c) options: Ground **Ink** · Paper + edge (today) · Status wash. Tokens: `--ts-system-bg` → `#14110D` light / `#F6F1E8` dark (today white, awaiting), `--ts-on-system`, `--ts-system-disc-*` per status, `--ts-system-radius` 12. Ref: Material's snackbar is an inverse surface for this reason.

### 2.8 Entry pages
| Page | Premium recipe |
|---|---|
| First run (Start) | Always dark (fixed rule); full-bleed azulejo hero; **Display XL** left (64 Light, one italic word); a **cut-out** from the panel (ship, palace tower) breaks over the title (ref 6); white pill + text link; slow zoom. |
| Hello › Choose | Arch-masked cards in a **peek carousel**: centre 1.0, neighbours 0.88, dimmed 40 % (ref 9); serif Title; selected = white ring. |
| Consent | Calm paper, no bleed; Display 40; list rows; primary + an equal-width outline pill (never a hidden "no"). |
| You / profile | Round avatar in a tonal arch niche; stats in a hairline row (ref 5); rows below. |
- Options (1.3.2): Hero **Bleed + cut-out** · Bleed · Paper; Choose layout **Peek carousel** · Grid.

### 2.9 AR screen labels over the camera (family b)
- Dense paper plate 0.94 (dark 0.92), Fraunces SemiBold 15, 6 pt status dot, 4 pt arch tab on top.
- Unknown camera ground → never clear glass (Apple: clear only over rich, calm grounds, with a 35 % dim).
- World-locked. **Lean 50 % toward the phone** (yaw ≤ 25°, pitch ≤ 15°). **Constant angular size**, clamped 0.8-1.4×, never under 13 pt on screen.
- Fade beyond 60° viewing angle; appear with a distance stagger (30 ms, near first); z +1 cm over the marker → real parallax.
- Options (1.3.4): Label plate **Paper** · Glass · Ink; Lean **50 %** · 0 · 100 %; Arch tab **On** · Off.

### 2.10 On-tap panel in the world (family b)
- **Default "Immersive card":** arch-topped picture bleed, ~240 × 300 pt; the picture shows what the wall cannot (then/now, painting, reconstruction).
  - Scrim from 40 %; eyebrow caps; Title 26 white; 1-line lede.
  - Action row: **white pill "Story"** + 3 glass discs (Guide, Save, Media) (refs 3, 5); today's 4 equal discs lose the hierarchy.
- Leash to the marker (today's); +4 cm off the wall, leans like the labels; contact shadow 2 cm down.
- No picture → paper plate, arch top, same layout, ink text.
- Entrance: scale from the marker + arch mask reveal + text stagger (§4). Exit: collapse into the marker.
- Options (1.3.5 On tap looks; an `effects.js` look): Tag **Immersive card** · Floating panel (today) · Compact; Picture **Bleed** · None; Primary in the row **Pill** · Disc.

## 3 · Depth and 3D

| Technique | Premium use | Unity 6.3 path | Cost, mid tablet* |
|---|---|---|---|
| Layers (z) | marker 0 · label +1 cm · panel +4 cm · glow/float +8 cm | world-space UITK (6.2+); a UIDocument per layer or `translate` Z (no `filter`: it flattens Z) | ~0 |
| Real parallax | free from the z layers as the phone moves | nothing to build: ARFoundation camera pose | 0 |
| Screen parallax (entry pages, sheet hero) | layers shift ±6 pt with device tilt | Input System `AttitudeSensor` → `style.translate` on 2-3 layers, low-pass 0.15 s | <0.05 ms CPU |
| Tilt to phone | 50 % lean, clamped | per frame `Slerp(wallRot, LookRotation(cam-panel), k)`; hysteresis | <0.05 ms |
| Constant angular size | labels, panel | scale = dist × k, clamped | ~0 |
| Contact shadow (world) | under the panel and labels on the wall | a quad at z 0, soft 9-slice shadow sprite, offset = depth × 0.5 | <0.1 ms |
| Screen shadows | chrome, sheets | 9-slice sprite child tinted `--ts-elevation-n` (no `drop-shadow` filter in 6.3; it arrives in 6.6) | <0.1 ms |
| Glass: dense tint | default in Unity now | the background colour @ 0.78/0.92 | 0 |
| Glass: camera blur | target (Lab "Blur") | AR camera → 1/8 RT → dual-Kawase → global texture sampled by screen UV in a UI Shader Graph material (`backdrop-filter` is 6.6, screen-space only) | 0.6-1.2 ms GPU + bandwidth → **spike** |
| Scrim gradient | bleed cards | a 1 × 64 alpha-ramp sprite, `-unity-background-image-tint-color` = scrim tint, or the same shader | ~0 |
| Arch / shaped masks (world) | On-tap image, label tab | **world-space UITK clips to rectangles only** → one URP **UI Shader Graph** material `TsMaskedImage`: analytic SDF (rounded, arch, cusp) + scrim ramp + reveal + dim. Fallback: pre-masked sprites | <0.1 ms per panel |
| Arch masks (screen) | entry cards, sheet hero | `overflow: hidden` + a VectorImage background = stencil mask. Known bug: text inside not masked → keep text outside the mask element | ~0.1 ms |
| Break the frame | Start hero, Choose cards | a cut-out PNG (alpha) as a sibling above the masked picture, overflowing its top | ~0; a texture ~1 MB ASTC |
| 3D object | Start hero alternative: a tile or arch glTF 10-30 k tris, lit | URP mesh behind a transparent UITK panel | 0.5-1.5 ms |
| USS `filter: blur` | static entry backdrops only | the subtree rendered to an RT; never per frame in AR | 0.5-1.5 ms each |
- *Estimates: Adreno 6xx / Mali-G57 tablet, 60 Hz, AR baseline ~8-10 ms. Measure at the Thursday device session.
- Verify with `unity_reflect` before building: the UI Shader Graph target and `-unity-material` in 6.3, world-space `translate` Z, `AttitudeSensor`.

## 4 · Motion

**Tokens (proposed)**
| Token | Value | Note |
|---|---|---|
| `--ts-duration-fast` · `--ts-duration` · `-slow` · `-slower` | 0.12 · 0.22 · 0.36 · 0.5 s | today |
| `--ts-duration-morph` (new) | 0.42 s | card → sheet |
| `--ts-duration-reveal` (new) | 0.48 s | mask reveal |
| `--ts-stagger` (new) | 0.04 s per item, at most 6 | text lines, buttons, labels |
| `--ts-ease` | ease-out-cubic | today |
| `--ts-ease-emphasis-out` (new) | **ease-out-circ** | the closest USS keyword to M3's emphasized decelerate (0.05, 0.7, 0.1, 1); USS cubic-bezier throws in 6.3 |
| `--ts-ease-exit` (new) | ease-in-cubic | exits at 0.75× |
| `--ts-ease-emphasis` | ease-out-back | **Playful only**; Premium never overshoots |
| `--ts-spring-snappy` (new) | stiffness 700, damping 0.9 | M3 default spatial; positions and scale (C# `UiSpring`) |
| `--ts-spring-gentle` (new) | 300, 0.9 | M3 slow spatial; big moves (morph, the sheet) |
| effects springs | damping 1 | opacity and colour never bounce |

**Entrances by element (variety, not only bottom-up)**
| Element | Full | Calm | Reduced |
|---|---|---|---|
| On-tap panel | **scale from the marker** 0.6 → 1 (snappy spring) + **arch reveal** of the picture (reveal, emphasis-out) + text **stagger** + buttons stagger | same, critically damped, no stagger | 0.2 s fade |
| Card → sheet | **shared-element morph:** the panel's picture becomes the sheet's hero; the title flies to its slot (morph, gentle spring) | the same, ease-out-cubic | cross-fade 0.2 s |
| Wall labels appear | fade + rise 4 pt in the world, distance stagger | fade, no rise | fade |
| System notice | **slide from its edge** 0.22 ease-out-cubic; exit fade 0.16 | same | fade |
| Dialog | scale 0.96 → 1 + fade 0.22 | fade | fade |
| Start hero | slow zoom 1.06 → 1 (0.9 s) + title **by lines** (mask up, stagger) + pill last | no zoom; lines fade | still; fade |
| Choose carousel | neighbours scale 0.88 ↔ 1 with the drag (spring) | the same, no spring | snap |
| Chrome | fade once after coaching | same | same |
| Exit (all) | reverse at 0.75×, ease-exit; the panel collapses into the marker | fade | cut or fade |

**Unity paths**
- Presets: `UiMotion.Enter(el, preset)` (start class → `--in`; USS transitions on tokens).
- Springs, morph: C# `UiSpring` on `translate`/`scale` only; never width/height (layout 0.5-2 ms).
- Morph: a screen-space ghost at the panel's projected rect (`WorldToScreenPoint` × 4) → the sheet hero rect → swap.
- Reveal = shader `_Reveal` 0 → 1; text by lines, never by letters on titles (mesh regen).

## 5 · Gaps vs TileStories today

| # | Can't express today | Add (knob / option / token) | Editor node |
|---|---|---|---|
| 1 | Picture bleed + scrim; On tap drops its picture beside the place | Card component (audit Q4 ✓): Imagery Bleed+scrim · Boxed · Cut-out · None; Scrim tint | 1.2.4 Components (Card); 1.3.5 |
| 2 | Scrim as tokens (only `fade-card` and the fixed `--ts-scrim-hero`) | `--ts-scrim-start`, `-alpha`, `-tint` (+ a record field `scrimTint` per picture) | 1.2.2 Tokens › Tints · Gradient |
| 3 | Editorial scale: no size > 48, no leading or tracking tokens | `--ts-size-display-xl` 64, `--ts-leading-*`, `--ts-tracking-*`; knob **Type voice** Editorial · Quiet | 1.2.2 Type sizes; 1.2.1 Looks |
| 4 | Fraunces at one cut (600) | font keys: Fraunces 144 Light, 144 SemiBold, 72 SemiBold, Italic | 1.2.3 Primitives › Fonts |
| 5 | Shapes: only Media has an arch | primitive **Shapes** arch, cusp, cartouche, tab (SDF + VectorImage); knob **Shape motif** Soft · Arch · Cartouche (family b + entry) | 1.2.3 Primitives; 1.2.1 |
| 6 | Break the frame (cut-out overlap) | Media kind **Cut-out** (alpha) + an overflow slot | 1.2.4 Media frame |
| 7 | World depth: only `depth_cm` on Floating looks | knob **Depth** Flat · **Layered** · Deep (z, lean, contact shadow, size clamp); `--ts-depth-label/-panel/-float`, `--ts-lean(-max)` | 1.2.1 Looks; 1.2.2 (new family Depth) |
| 8 | The 3 families are not distinct | System notice ground **Ink** · Paper+edge · Status wash; `--ts-system-bg` → ink; wall label plate Paper · Glass · Ink + Arch tab | 1.2.4 System notice; 1.3.4 |
| 9 | Button on media: no inverse-white fill or ghost-on-media tokens; no arrow disc | `--ts-on-media-fill(-ink)`, `--ts-outline-on-media`; Button option Trailing arrow disc | 1.2.2 Colour roles; 1.2.4 Button |
| 10 | On-tap hierarchy: 4 equal discs | On-tap list item flag **Primary as pill** (the first item) | 1.3.5 On tap (item list) |
| 11 | Nav: no tonal-pill current tab as default; no inset token | Nav bar Current Pill · Raised · Underline; `--ts-navbar-inset` | 1.2.4 Nav bar (moved up, audit gap 11) |
| 12 | Motion: only Rise / Pop / Fade presets planned | presets **Scale from anchor**, **Mask reveal**, **Stagger**, **Morph**, **Slide from edge**, exit **Collapse to anchor**; Calm + Reduced form each | 1.2.5 Motion › Enter and exit presets |
| 13 | No spring tokens (only `--ts-duration-spring` 0.35, the balloon's) | `--ts-spring-snappy`, `-gentle` (stiffness, damping); `--ts-ease-emphasis-out` circ, `--ts-ease-exit` | 1.2.2 Motion; 1.2.5 |
| 14 | Sheet: no hero bleed, no recede | Sheet Hero Bleed · Boxed · None; World behind Recede · Stay | 1.2.4 Sheet |
| 15 | Entry: no peek carousel, no cut-out hero | Choose layout Peek carousel · Grid; Start hero Bleed+cut-out · Bleed · Paper | 1.3.2 Start and first run |
| 16 | Screen parallax | knob part of Depth: Screen parallax ±6 pt · Off (Reduced off) | 1.2.1 Looks |

## 6 · Recommended final Premium defaults

| Knob / option | Value |
|---|---|
| Accent | Heritage (#1E3A8A light / #F2B544 dark) |
| Roundness | Soft 6/12/20/30 |
| Block cards | **Large** (20) (today Medium) |
| Density · Edges · Focus | Comfortable · Clear · Accent |
| Shadows | Standard (light); over the camera a soft shadow in both modes |
| Glass | Lab **Blur** (target); Unity **Dense tint** until the blur spike passes |
| Motion level | Follow the phone |
| **Depth** (new) | **Layered**: label +1 cm, panel +4 cm, lean 50 %, max 25°, contact shadow On |
| **Type voice** (new) | **Editorial**: Display XL 64 Fraunces 144 Light; Title 26 Fraunces 72 SemiBold |
| **Shape motif** (new) | **Arch** on family b and the entry pictures; Soft elsewhere |
| Card imagery | **Bleed + scrim**: start 40 %, alpha 0.78, tint from the picture |
| Button on media | white filled pill + ghost outline white 1.5 px |
| Chip on media | dark glass @ 0.55 |
| Nav / action bar | Floating glass pill, inset 16, current = tonal pill, ✦ 56 disc |
| Wall label | paper plate 0.94, Fraunces 15, arch tab On, angular size 0.8-1.4× |
| System notice | **Ink** plate, status disc, radius 12, slide from its edge |
| On tap | **Immersive card**, arch top, the picture bleeds, pill "Story" + 3 discs |
| Sheet | Hero bleed, world recedes, morph from the panel |
| Entrance on tap | Scale from anchor + Mask reveal + Stagger 40 ms |
| Springs | snappy 700 / 0.9; gentle 300 / 0.9; no overshoot |
| Easing | emphasis-out = ease-out-circ; exit = ease-in-cubic, 0.75× |
| Screen parallax | ±6 pt (entry pages, sheet hero) |

## 7 · Test flow to judge it

**Flow:** Start → Hello › Choose → consent → You → AR screen (labels) → tap The Ribeira Palace → On tap → Story → card sheet (Half, then Full) → back → offline notice + the pack offer.

**Prints in 4 looks** (Premium light, Premium dark, Playful light, Playful dark: Playful must stay intact), phone portrait + tablet landscape (CORE):
| # | Print |
|---|---|
| P1-P4 | Start · Choose (mid-drag) · consent · You |
| P5 | AR labels, front |
| P6 | AR labels, turned 30° and near 1 m |
| P7 | On tap, front, after it settles |
| P8 | On tap at entrance frames t = 0.1, 0.5 s |
| P9 | On tap turned 30° (lean + contact shadow) |
| P10 | On tap, no picture (the paper fallback) |
| P11 | Morph at t = 50 % |
| P12 | Sheet Half · Full |
| P13 | System notices over labels (offline, pack, flat wall) |
| P14 | Worst grounds: a white wall in sun · a dark wall at night |
| P15 | Calm and Reduced at mid-frame of P8 and P11 |

**Falsifiable checklist**
1. Each print has at most 1 filled button (count them).
2. Words on a picture are ≥ 4.5:1 at the worst pixel of the text box; words on plates are ≥ 7:1 (measured).
3. In P13 any two families differ in ≥ 2 of ground, face and shape. A naive viewer sorts 10 random elements from P5 + P7 + P13 into the 3 families with ≥ 9 right.
4. No system notice is glass or serif. No chrome uses an arch. No wall content uses the ink plate.
5. In P7 the picture covers ≥ 45 % of the panel area, with no inset border around it.
6. Title ≥ 1.6 × body on the panel; Display XL ≥ 3.5 × body on Start.
7. In P9 the panel's angle to the camera is ≤ 20° while the wall is turned 30°. Labels never fall under 13 pt on screen.
8. In P8 the line draws first, then the panel grows from the end of its line: its scale centre is within 8 pt of the line's end (where the line meets the panel), never the marker.
9. In P11 there is one hero picture (never two copies) and the title is mid-path.
10. Calm: no frame has scale > 1.0. Reduced: every frame has scale 1 and translate 0, and the whole change ends in ≤ 0.2 s.
11. Every radius, size, alpha and duration resolves to a token (`UiKitGuardTests`; Lab: no literal in `components/`).
12. Touch targets ≥ 48 pt, 8 pt apart.
13. Tablet frame time during the On-tap entrance: p95 ≤ 16.6 ms with Depth Layered, and ≤ +1 ms vs Flat.
14. In dark mode, no plate shadow on panels except over the camera (the existing rule).

**Developer questions per phase**
- P1-P4: Display XL Light too fragile in sun? (alt: SemiBold 56)
- P5-P10: arch tab = azulejo motif or clutter? Lean 50 % right?
- P13: ink plate for notices, or too loud? (alt: Status wash)
- P11-P12: does the morph read as one object travelling?

## 8 · Sources
- Apple HIG Materials (regular/clear glass, 35 % dim, no glass in content; 2025-09) and Spatial layout (depth = hierarchy, no depth on text, recede on z).
- Material `Motion.md` (springs 0.9 / 1400·700·300; effects damping 1; emphasized decelerate); M3 Expressive codelab (35 morphing shapes, button groups).
- ARCore UI (minimal 2D overlay, no takeovers, cues over words); Meta Horizon typography (bright walls wash out thin text).
- Orpetron top-10 3D sites; Dogstudio Panasonic (guided camera, click opens a panel); Awwwards Aircord (5 stacked render layers, 2D ↔ 3D moves).
- Unity manual: 6.3 `filter` (no drop-shadow; flattens world Z); 6.6 `backdrop-filter` (URP, screen-space only); UIE masking (no arbitrary masks in world space).
- Smartify, AR in museums (scale, fragments, time layers; spectacle without substance fails); daisyUI 2026 editorial trends.
