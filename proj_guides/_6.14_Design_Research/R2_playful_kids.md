# R2 · Playful: fun, kids and families, game-like, hand-drawn (2026-12-01)

- Scope: Playful (light + dark) for the Fun audience (families, kids ~6–12). Premium = R1.
- Age: `_4.1.10` decided 7–11; the brief says 6–12. The 6-year-olds need narration everywhere and 2 cm main targets.
- Unity = 6.3 UI Toolkit (UITK). Verify every API with `unity_reflect` first.

## 0 · What the references teach

| Ref | Shows | Take |
|---|---|---|
| 10 Duolingo | chunky buttons with a darker bottom lip; one colour block per message; speech bubbles with a tail at the speaker; word chips = small lipped buttons | lip + press-down; colour = role; bubble = the guide's voice |
| 11 Critter Spin | HUD = one pill of counters on top + one tray of round tool buttons with coloured rings below | counters in one pill; tools in one tray |
| 12 Wolf-den site | painted world; a side **rail of named stops** on a wavy line | tour progress as a stop rail |
| 13 Monument Valley | sectioned scroll: one full-bleed pastel scene per band, an emblem divider, centred title + one small button | entry pages = one scene each; azulejo emblem dividers |
| 3–6 before → after | image bleeds, text on a fade; 1 main button, the rest ghost or text; 1 accent instead of 3 | one focal fill per view |
| F1 (Lab today) | On tap = Premium's layout + 2 px outline + hard shadow; discs one colour; serif wall label; zigzag line | reads "Premium with an outline" |

### 0.1 · storytree-studio (from its CSS + JS bundles)

- **Palette:** cream ≈ #F5EFE4 ground; ink = warm brown "bark", never black; moss (primary), mustard (accent), clay, blueberry. Muted, earthy.
- **Type:** Lora display, Nunito Sans body.
- **Card frame:** an SVG path (372×268, stretched); **3 path variants**, cycled by index. 3 layers:
  - shadow = the same path, bark 22 %, offset (6, 8);
  - face = cream, 2.4 px bark stroke, round joins;
  - **stitch** = the same path, dashed 5/4, 1.1 px, 20 %, inset.
  - Plus corner doodles (sparkle, waves, dots) and a spot illustration **overlapping the top-right corner** as a sticker.
- **Resting tilt:** −2.2°, 2.6°, −1.6°, 1.8°, 2.2°, −2.6°.
- **Card entrance:** from the **left or the right, alternating**: x ±60, y 24, rotate 2× tilt → tilt; 1.2 s, expo-out; once at 40 % in view. The sticker then pops (scale .88, −4° → 1, 0°), 0.35 s later.
- **Buttons:** a wobbly path, same 3 layers (shadow offset 3.5, 5).
  - Tones: moss · paper · clay = the "soft different colours".
  - Asymmetric radius .9/.6/1/.7 rem; a 24 px doodle on the top-right corner.
  - Hover: −2 px, −0.6°. Active: +1 px, 0°.
- **Chips:** asymmetric radius; 2 px border at 20 %; hard shadow 2 2 0; tilt alternates −0.5° / +0.7°.
- **Hero panel:** asymmetric radius 2.4/1.65/2.8/1.9 rem; hard shadow 7 9 0; a **double outline** (an inner border 8 px in).
- **Mascot:** idle bob 5.5 s, a hop every 9 s; on tap a bounce + a bubble whose **tail is its one small corner** (radius 1.5/1.25/1.5/0.5 rem), pop .5 s, auto-hide 4.2 s.
- **Ambient:** sway, breathe, fireflies; a **dotted trail** scales in on scroll. Reduce motion: opacity only.

## 1 · Principles

1. **Drawn = story; straight = the app.** Content gets wobbly frames; system notices stay plain. (storytree; NN/g: kids can't tell ads from content)
2. **Every tap answers in < 100 ms, seen, heard and felt:** the face sinks into its lip, with a tick and a haptic. (Duolingo; NN/g "instant results")
3. **Colour = role:** soft pastel per secondary action; exactly one saturated focal button. (Duolingo blocks; storytree tones; pairs 3–6)
4. **Imperfect on purpose, fixed at rest:** 3 seeded wobbles and a slight tilt; boil only in celebrations. (storytree; `_4.1.9c` §3)
5. **Things arrive from where they come from:** On tap from its pin, the bubble from Azu's mouth, cards from alternating sides. (storytree)
6. **One overshoot, then rest;** exits at about 60 % of the entrance time. (spring practice)
7. **The wall is the star:** ≥ 75–80 % live wall in AR; decoration on sheets and entry pages. (Apple/Google AR; Monument Valley)
8. **One guide, short lines, always narrated:** ≤ 14 words per bubble, with replay. (Duolingo; Khan Kids)
9. **Rewards for looking, never for staying:** no streaks, timers or FOMO. (ICO Children's code; Keeper of Paintings)
10. **Every effect has a Calm and a Reduced form and a named Unity path.** (WCAG 2.3.3; Lab rule)

## 2 · Recipes per element

Tokens marked **+** are new. Knob defaults are in **bold**.

### 2.1 · Buttons

- **Default:**
  - a wobbly face over a **lip**: the same shape in the role's darker shade, straight down;
  - heights S 46 / M 55 / L 64; lips 3 / 4 / 6 pt;
  - Fredoka 18, sentence case;
  - **main** = cobalt face with a `#0E2466` lip, one per view; **secondary** = pastel role face, ink label, mid-tone lip; **text** = no frame;
  - disabled = grey face, no lip.
- **Press:** down by the lip in 70 ms; up in 220 ms, ease-out-back; optional squash 1.03 / .95.
- **Knobs:**
  - Button colours: Ink + accent · **Soft by role** · Bold by role
  - Press: **Sink** · Sink + squash · Scale
  - Lip: **Under** · Down-right (today) · None
  - Entry-page corner doodle: **On** · Off
- **Tokens:** +`--ts-lip-s/m/l`; +`--ts-role-<role>-face/-lip/-ink`; +`--ts-duration-press` .07; +`--ts-duration-release` .22; `--ts-ease-emphasis`.

| Role | Light face | Light lip = dark face | Dark lip | Use |
|---|---|---|---|---|
| story | #CFE9FF | #7CC6FF sky | #3D8FD0 | Story, Read |
| guide | #FFE7A3 | #FFC83D sun | #D69A00 | Azu, Guide |
| save | #FFD3C4 | #FF8A66 coral | #D9573A | Save |
| media | #C4F2E0 | #4FD8A8 mint | #22A879 | Gallery, 3D, 360°, Then & now |
| play | #E3D9FF | #B9A2FF grape | #7F63D9 | games, quiz, stickers |
| go (main) | #2638B8 cobalt | #0E2466 | dark: sun face, #D69A00 lip | the one focal action |

- The glyph is always ink `#1B1446`: ≥ 12:1 on the pastels; 7.35–11:1 on the mid tones (spec).
- The 2 px ink outline carries the 3:1 edge.

### 2.2 · Panels and cards

| Shape | Use | Recipe |
|---|---|---|
| **Frame** | sheets, blocks, dialogs | wobbly, 3 seeds by index; 2 px ink; hard shadow = the same shape offset (3, 4) pt; asymmetric radius 24/18/28/20; optional stitch |
| **Sticker** | rewards, POI pictograms, thumbnails | white die-cut edge 4 pt (cream in dark), 1 soft shadow, tilt 4–6°, overlaps a parent corner; no words |
| **Bubble** | Azu, On tap, hints | Frame + a **tail** on any side and offset, aimed at the speaker or anchor; the corner by the tail at radius 8 |

- **Knobs:**
  - Shape: **Frame** · Rounded · Bubble
  - Wobble: Neat (today ≈ 0.5 px) · **Sketchy** (2–3 px on 200) · Doodle (4–5 px, entry pages)
  - Stitch: **Off** · On
  - Resting tilt: **Off over AR** · Slight ±1°
  - Corner sticker: **On** · Off
- **Tokens:** +`--ts-tilt-s/m/sticker` .6 / 1.5 / 4°; +`--ts-sticker-edge(-color)`; `--ts-shadow-hard`; `--ts-outline-width`.

### 2.3 · Chips

- **Default:** chip frame, cream face, 2 px ink, hard shadow 2 pt.
- **Selected:** role pastel + ✓ + bold.
- Tilt alternates in wraps; 0° in scroll rows. Height 40, hit 48. Press sinks 2 pt.
- Quiz word chips get a 3 pt lip (Duolingo).
- **Knobs:**
  - Selected: Accent · **Role pastel**
  - Tilt in wraps: **On** · Off
  - Lip: **Quiz only** · All · Off

### 2.4 · Nav and action bar

- **Default:** a floating raised frame; 3–4 items; height 64; labels always shown.
- **Active item:** a hand-drawn **blob** in its role pastel behind the 28 pt icon, plus a bold label.
- **Azu button:** a 60 pt round sticker beside the bar.
- Counters (stickers, stops) go in one pill (Critter Spin). No currency.
- **Entrance:** rise .36 s, 40 ms stagger, once per session.
- **Knobs:**
  - Active mark: **Blob** · Pill · Underline doodle
  - Bar: **Floating frame** · Dock
  - Counter pill: **On** · Off
- **Tokens:** +`--ts-stagger` .04; the blob sprite key.

### 2.5 · Progress and rewards

- **Tour = the stop rail** (ref 12): a wavy line, named stops, the current one filled; done stops get a mini sticker.
- **Collection = a tile album:** each find "fires" a tile from outline to colour; a full row unlocks a mini-story.
- **Celebration (≤ 1.5 s, returns to the wall by itself):** sticker pop (0 → 1.15 → 1, 360 ms), 14 tile-fragment confetti, Azu cheers, a haptic and a chime. No takeover in AR.
- **Wording:** "3 of 8 found". Never a loss, never a timer.
- **Knobs:**
  - Progress: **Stop rail** · Bar · Dots
  - Celebration: **Sticker + confetti** · Sticker · Off
  - Confetti: 8 · **14** · 20
- **Tokens:** +`--ts-duration-celebrate` 1.2; +`--ts-confetti-count`.

### 2.6 · Mascot bubble

- **Default:** a Bubble aimed at Azu's mouth; width ≤ 70 %; ≤ 2 lines and ≤ 14 words; Atkinson 17; a replay icon.
- **Sequence:** typing dots .6 s → words with the voice → auto-hide when the voice ends + 2 s (a tap keeps it).
- **Motion:**
  - entrance = pop from the tail tip (origin at the tail), .28 s ease-out-back;
  - exit = shrink to the tail, .16 s;
  - reactions = hop (y −12, .28 s), nod, cheer (3 sprite frames);
  - idle = breathe 3.2 s + a random blink every 3–6 s.
- **Knobs:**
  - Bubble: **Frame + tail** · Cloud · Plain
  - Typing dots: **On** · Off
  - Idle: **Breathe + blink** · Blink · Still

### 2.7 · Entry pages

| Page | Recipe |
|---|---|
| First run | one full-bleed **scene** per page: an azulejo diorama in 3 layers, gyroscope parallax ≤ 8 pt; a Frame card with a Fredoka 28 headline and 1 line; an L main button (6 pt lip, corner doodle); "Skip" always visible; ink progress dots |
| Hello | Azu steps out of a tile (drop-in + squash), waves, "Olá! I'm Azu." narrated; no question |
| Who's exploring | 2 illustrated choice tiles ≥ 120 pt, "Ages 6–11 · playful adventure" / "12+ · the full tour", tilt ±1°; the pick gets a ✓ sticker + 6 confetti; "Exploring together? Pick the youngest." |
| Consent | **the plain system look**: no tilt, doodle or Azu; a "For a grown-up" eyebrow; equal Yes / No; nothing pre-ticked |

- Pages slide sideways (.36 s); the card pops 120 ms after the scene.
- **Knobs:**
  - Scene: **Layers + parallax** · Flat
  - Azu entrance: **Drop-in** · Pop · Fade
- **Tokens:** +`--ts-parallax-max` 8.

### 2.8 · AR labels

- **Default:**
  - a "tile tag" pill: white 96 % (navy 94 % in dark), 1.5 pt ink outline, **no hard shadow, no tilt**;
  - a 20 pt role pictogram disc;
  - Atkinson 15 semibold (today: the serif).
- **Motion:** pop on coming into view, 60 ms stagger, once. Only the next or selected pin bobs (2 pt, 2.4 s).
- **Limit:** ≤ 5 visible.
- **Knobs:**
  - Shape: **Pill** · Flag (a tail to the pin) · Sticker
  - Disc: **On** · Off
  - Face: **Body** · Display

### 2.9 · On-tap panel

- **Default:**
  - a Bubble whose tail points at the pin; the POI pictogram as a −6° corner sticker;
  - title Fredoka 21;
  - discs: Story = cobalt main with a lip; Guide / Save / Media = role pastels with lips.
- **Spring line:** from the tail tip to the pin; 2 pt ink (sun in dark).
- **Entrance:** the line draws (.2 s) → the panel grows from the anchor (scale .3 → 1 + translate from the pin, .36 s, ease-out-back) → the discs pop, 40 ms stagger.
- **Exit:** back into the pin, .18 s.
- **Knobs:**
  - Line: Straight · Wavy · **Coil** · Dotted trail
  - Panel: **Bubble** · Frame · Rounded
  - Discs: **Role pastel** · One colour
  - Entrance: **From the anchor** · Pop · Rise
- **Tokens:** `--ts-duration-spring` .35; +`--ts-duration-draw` .2.

### 2.10 · System notices

- **Default:** a straight rectangle, radius m, 2 px outline, a 6 pt **edge strip** in the system tone; `--ts-system-*` colours; icon + 1 line + 1 action.
- **Never:** wobble, tilt, doodle, role colour or Azu.
- **Motion:** in = fade + 8 pt slide, .2 s, no overshoot; out = fade .16 s.
- This keeps "the app speaking" apart from "the story speaking".
- **Guard:** no frame sprite on `.ts-message--system`.

## 3 · Motion and juice

USS keywords only (USS has no `cubic-bezier`). ease-out-back's overshoot is fixed at about 10 %; a tunable one needs a C# spring (`BalloonLeashRule`'s shape).

| Effect | Full | Calm | Reduced | Unity 6.3 · cost |
|---|---|---|---|---|
| Pop | scale .6 → 1, opacity in 120 ms; .28 s ease-out-back | .9 → 1, ease-out-cubic | fade .2 s / cut | USS transition; `UiMotion.Enter` start class → `--in` · S |
| Wobble-in | rotate −8° → 0, .48 s **ease-out-elastic** (one transition) | −3° → 0, cubic | fade | USS `rotate` · S |
| Drop-in | y −40 → 0, .42 s ease-out-bounce, then squash 1.06 / .92 for 80 ms | y −12, cubic | fade | 2 transitions chained on `TransitionEndEvent` · S |
| From the anchor | origin at the anchor; scale .3 → 1 + translate, .36 s ease-out-back | cubic | fade in place | USS `transform-origin` + transition; line in C# · S |
| Alternate sides | x ±48, rotate ±2° → 0, .42 s | x ±16 | fade | USS · S |
| Stagger | 40 ms per child, cap 6 | 40 ms | 0 | `transition-delay` per child · S |
| Confetti | 14 fragments, 1.0 s arcs + spin | 6, .6 s | none | 14 VisualElements with transitions, or one Painter2D element for 1 s; no ParticleSystem in UI · S–M |
| Exit | 60 % of the entrance; scale .96 + fade; ease-in-cubic | same | fade .2 s | `UiMotion.Exit` · S |
| Press | down .07 s, up .22 s ease-out-back | same (feedback, not ambient) | instant sunk state | `:active` + translate; the lip = a child · S |
| Azu idle | breathe 3.2 s, blink every 3–6 s | off | still | blink = a sprite swap via `schedule.Execute` · S |
| Pin bob | 2 pt, 2.4 s, the next pin only | off | off | ping-pong class toggle · S |
| Boil | 3 seed sprites at 8 fps, ≤ 1.2 s, celebrations only | off | off | background-image swap · S |
| Azu lip-sync and moods | sprite sheet (6 mouths, 3 poses) | same | still | sheet now · S. **Rive** later: Unity runtime is uGUI only ("UI Toolkit: not yet") → RenderTexture → `Background.FromRenderTexture`; Android = OpenGL ES (Vulkan planned): check against ARCore · spike M, risk |

**Cues** (≤ 8 OGG files, ≤ 300 ms each, ~60 KB; quiet by default; follow the silent switch):

| Cue | When | Haptic iOS / Android |
|---|---|---|
| tap | a button | light impact / `KEYBOARD_TAP` |
| open | On tap, sheet | soft impact / `CONTEXT_CLICK` |
| found | a pin or tile found | success / `CONFIRM` |
| reward | a sticker earned | success + chime / `CONFIRM` ×2 |
| oops-soft | a wrong answer ("hmm", no buzzer) | none |
| page | an entry page turns | selection / `CLOCK_TICK` |

- **Unity:** `UiCueService` = `AudioSource.PlayOneShot` + a native haptics bridge. `Handheld.Vibrate` is only a long buzz; e.g. Nice Vibrations (licence = a warning until publish). S–M.
- Reduced keeps sounds and haptics.

**Tokens to add (1.2.2 › Motion):**
- press .07 · release .22 · pop .28 · drop .42 · wobble .48 · exit .17 · draw .2 · celebrate 1.2 · breathe 3.2 · stagger .04
- `--ts-ease-wobble` ease-out-elastic · `--ts-ease-land` ease-out-bounce · `--ts-ease-exit` ease-in-cubic
- each with Reduced (.2) and Cut (0) values

## 4 · Hand-drawn shapes in Unity

| Way | Fits | Pros | Cons | Cost |
|---|---|---|---|---|
| **A · 9-slice PNG** (step 0) | buttons, chips, inputs | 1 draw, batches, exact art | **the edge centre stretches**: wobble only survives at the corners, so long panels look straight (why F1 reads "neat"); 1 PNG per colour | S; 34 PNGs |
| **A′ · white 9-slice + tint** | same, any colour | white face + white lip sprites tinted by `-unity-background-image-tint-color` per role and mode: role colours cost 0 art | 2–3 elements per part | S |
| **B · SVG `VectorImage`** (6.3 import) | stickers, doodles, badges, tails, blobs | crisp, tiny | no 9-slice: stretching bends corners and line width | S |
| **C · Painter2D** (`generateVisualContent`) | long panels, On tap, bubbles, sheet top, rail, line | wobble on the **whole** edge from a seed; constant 2 px line; a **tail on any side and offset**; shadow = the same path; rebuilt only on resize | AA to check on device; dev effort | M once (`RoughFrame`: seed, amplitude, 4 radii, tail side + offset + target) |
| D · UI Shader Graph (6.3, URP) | boil | animated | a material per element breaks batching; overkill | M, no |
| USS `filter` | — | built in | renders the element to a texture first | avoid on frames |

- **Use:**
  - A′ for buttons, chips and inputs;
  - C for panels, bubbles, On tap, the sheet top, the rail and the line;
  - B for stickers and doodles.
  - Step 0's 34 PNGs stay the fallback until C passes a device check.
- **Variants:** 3 seeds per frame type, by index, so neighbours differ. Pressed comes from the lip child; light and dark from the tint; Doodle = a 4th seed set, entry pages only.
- **Legibility:**
  - padding ≥ outline + amplitude + 12 pt;
  - a solid face under text (no stitch or texture under words);
  - text-bearing parts tilt ≤ 1°; body text 0°;
  - Fredoka ≥ 20, Atkinson ≥ 17.
- **Spike (S):** `RoughFrame` with 12 frames on screen at 375×812: frame time vs 9-slice; AA at 2× and 3×.

## 5 · Kids' safety and readability

| Topic | Rule |
|---|---|
| Targets | main ≥ 56 pt (≈ 1 cm); Azu and entry choices ≥ 64; floor 48; 8 pt apart; a visible 32 pt ✕ in a 48 pt hit. NN/g: 2 cm at 3–5; 7-year-olds missed a 5 mm ✕ |
| Gestures | tap first; every drag has a tap alternative; no precise drops (NN/g) |
| Text | body 17 (open 18); labels 15; floor 13; Fredoka ≥ 20 |
| Reading load | grade 2–3 words; ≤ 12 words per sentence; ≤ 2 sentences per bubble; ≤ 25 words per panel; all narrated; icon + word on every action |
| Contrast | text 7:1 (measured); non-text 3:1; never colour alone (✓, words) |
| Flashing | ≤ 3 per second (WCAG 2.3.1) |
| Rewards | earned by finding on the wall; collections, not points; no streaks, timers, leaderboards, loss or nags (ICO nudge techniques; ICO 2023 games: breaks, no FOMO) |
| Breaks | "rest your arms" every 5–8 min; an AR-off fallback |
| Grown-up surfaces | consent, settings, links out: plain system look, a 2 s "For a grown-up" hold; never "your phone" |
| Errors | no failure states: hint + retry; Azu never scolds |
| Data | no names; an age band, not a profile |

## 6 · Gaps vs TileStories today

| # | Cannot express today | Add | Node |
|---|---|---|---|
| 1 | all buttons paper or accent | **Button colours** (Ink + accent · Soft by role · Bold by role); `--ts-role-*` × 4 cells | 1.2.1 Looks; 1.2.2 Colour roles |
| 2 | pressed = outline width (2 px), down-right | **Lip** (Under · Down-right · None); `--ts-lip-*` | 1.2.4 › Button; 1.2.2 Sizes |
| 3 | near-regular frames (≈ 0.5 px wobble); 9-slice flattens edges | **Wobble** (Neat · Sketchy · Doodle); 3 seeds; `RoughFrame` | 1.2.3 › Playful frames |
| 4 | no resting rotation | **Resting tilt** (Off over AR · Slight); `--ts-tilt-*` | 1.2.1; 1.2.2 Lines |
| 5 | no sticker look | shape **Sticker** + `--ts-sticker-edge`; a corner-sticker slot | 1.2.4 › Panel, Badge |
| 6 | bubble tail = a CSS triangle, 4 sides, centred | **Tail**: side + offset + toward the anchor | 1.2.4 › Talk |
| 7 | entrances = Rise · Pop · Fade | **Wobble-in · Drop-in · From the anchor · Alternate sides · Stagger** | 1.2.5 › Presets |
| 8 | no entrance pick per component | **Enter** per component (default per style) | 1.2.4 (each) |
| 9 | press = translate only | **Press** (Sink · Sink + squash · Scale) | 1.2.4 › Button, Chip, Icon button |
| 10 | idle: only "loops stop under Calm" | **Idle life** (Off · Mascot · Mascot + next pin) | 1.2.5 |
| 11 | no UI sounds or haptics | **Cues** family; **Sounds** (Off · Soft · Playful); **Haptics** (On · Off) | 1.2.5 (→ Motion and cues); 1.2.2 Cues |
| 12 | no reward component | **Reward** (sticker, counter pill, album tile) + celebrate tokens | 1.2.4 |
| 13 | no stop rail | Progress **Stop rail** | 1.2.4 › Progress |
| 14 | wall label ignores the style (serif, F1) | Wall label **Shape**, **Disc**, **Face** | 1.2.4 › Wall label (new) |
| 15 | one zigzag line | **Spring line** (Straight · Wavy · Coil · Dotted trail) | 1.2.4 › Pointer / On tap |
| 16 | nav active = a pill | **Active mark** (Blob · Pill · Underline) | 1.2.4 › Navigation bar |
| 17 | btn sprites carry a 42 % white shine (a bevel the spec forbids) | redraw without it | 1.2.3 › Playful frames |
| 18 | stitch.svg is unused by default | **Stitch** (Off · On) | 1.2.4 › Panel |
| 19 | no scene/parallax token; consent not forced plain | `--ts-parallax-max`; consent = system look | 1.3 Start / Choose; 1.2.2 |
| 20 | no guard that system notices stay plain | a test: no frame, tilt or role on `.ts-message--system` | 1.2.4 › Messages (Test) |

## 7 · Recommended Playful defaults

| Knob | Value |
|---|---|
| Accent · Roundness · Glass | Cobalt (dark: Sun) · Round 8/16/24/32 · Solid |
| Outline · Shadow | 2 px ink (labels 1.5) · hard, same shape, (3, 4) pt; buttons = lip |
| Faces · Icon line | Fredoka 600 ≥ 20 + Atkinson 17 · 3 px |
| Button colours · Lip · Press | Soft by role · Under 3/4/6 pt · Sink (.07 / .22 s) |
| Wobble · Stitch | Sketchy, 3 seeds (Doodle on entry pages) · Off (On for entry cards) |
| Panel shape | Frame; On tap and Azu = Bubble |
| Resting tilt · Corner sticker | Off over AR, ±1° on sheets and entry pages, stickers 4–6° · On |
| Chips · Nav | role pastel + ✓, tilt in wraps · Blob, counter pill On |
| Progress · Celebration | Stop rail · Sticker + 14 confetti, 1.2 s |
| Wall label | Pill + disc, body face, pop with 60 ms stagger |
| Spring line | Coil, 2 pt ink (dark: sun) |
| Entrances | On tap from the anchor · bubble pop from the tail · Azu drop-in · cards alternate sides · lists stagger 40 ms |
| Exit · Idle · Motion | 60 % ease-in-cubic · Mascot + next pin (Calm: off) · Follow |
| Sounds · Haptics | Soft · On |
| System notices · Targets | Edge strip, plain · 56 pt main, 48 floor |

## 8 · Test flow

**Flow** (Lab, by hand, Ask Azu's scene controls):
1. First run
2. Hello
3. Who's exploring (6–11)
4. Consent
5. AR: 4 labels pop in
6. Tap the Ribeira Palace
7. Story → card
8. Find a detail → celebration
9. Offline → system notice

**Prints:** Playful light and dark + Premium light and dark (the control), at steps 1, 3, 5, 6, 7, 8, 9; phone portrait (+ tablet landscape for steps 5–7); mid-entrance (50 %) and at rest; Full, Calm and Reduced at step 6.

**Checklist:**

1. Every main and secondary button shows a 3/4/6 pt lip at rest and 0 when pressed; the face moves down by the lip.
2. On tap: the 4 discs use ≥ 3 role colours; exactly 1 saturated fill is in view.
3. Ink on every role face ≥ 7:1 in 4 looks; text ≥ 7:1; outlines ≥ 3:1.
4. Neighbouring panels never share a seed; a 300 pt panel shows ≥ 2 visible bumps per long edge (≥ 2 px).
5. No text-bearing part rotated > 1°; body text 0°.
6. The tail tip stays ≤ 4 pt from the line's start in every entrance frame; the panel grows from the pin's side.
7. Entrances ≤ 480 ms; exits ≤ 60 % of their entrance; celebration ≤ 1.5 s and it returns by itself.
8. Calm: no loop the visitor didn't start; entrances keep, without overshoot.
9. Reduced: no transform change during any entrance (opacity ≤ .2 s, or a cut); a press still shows its sunk state.
10. AR: live wall ≥ 75 % of the pixels; ≤ 5 labels; ≤ 1 loop in view.
11. Wall labels: no hard shadow, no tilt; Fredoka on a drawn plate.
12. System notice: no frame, tilt, role colour or Azu; no overshoot.
13. Consent: no doodle, tilt or Azu; Yes = No in size and weight; nothing pre-ticked.
14. Targets ≥ 48 pt; main ≥ 56; choice tiles ≥ 120 pt tall.
15. Every bubble ≤ 14 words and ≤ 2 lines, with replay and narration.
16. Each cue plays its sound and haptic; muted, the app works; Reduced keeps the cues.
17. No streak, timer, countdown, leaderboard or loss wording.
18. Each new effect names its Unity path and has Calm and Reduced rows in 1.2.5.

**Print-gate questions:** do the role pastels fight the blue wall? Sketchy or Doodle in sheets? Coil or dotted trail?

## Sources

- storytree-studio.lovable.app (its CSS + JS bundles, 2026-12-01)
- Duolingo: [visemes](https://blog.duolingo.com/world-character-visemes) · [shape language](https://blog.duolingo.com/shape-language-duolingos-art-style/) · [Rive: Lily](https://rive.app/blog/duolingo-s-ai-powered-video-call-brings-lily-to-life) · third-party button values ([open-design](https://open-design.ai/systems/duolingo/)): green #58CC02 on a #58A700 lip, press = 4 px down, lip gone
- NN/g: [children's websites](https://nngroup.com/articles/childrens-websites-usability-issues) · [physical development](https://www.nngroup.com/articles/children-ux-physical-development/)
- ICO: [nudge techniques](https://ico.org.uk/for-organisations/advice-and-services/audits/data-protection-audit-framework/toolkits/age-appropriate-design/nudge-techniques/) · [games 2023](https://ico.org.uk/about-the-ico/media-centre/news-and-blogs/2023/02/new-guidance-to-industry-issued-for-game-developers-on-protecting-children)
- Rive: [Unity FAQ](https://rive.app/docs/game-runtimes/unity/faq) · [rive-unity](https://github.com/rive-app/rive-unity)
- Unity: [USS filters](https://docs.unity.com/en-us/engine/current/manual/uitoolkits/uielements/uie-uss/uss-filter/built-in-filters) · [UITK status, Nov 2025](https://discussions.unity.com/t/ui-toolkit-development-status-and-next-milestones-november-2025/1698009)
- Hand-drawn: [rough.js](https://github.com/rough-stuff/rough) · [SVG filter wobble](https://camillovisini.com/coding/simulating-hand-drawn-motion-with-svg-filters)
- Juice: [springs](https://gamedeveloper.com/game-platforms/instant-game-feel---springs-explained) · Museum apps: [Treasure Hunters](https://learning.sciencemuseumgroup.org.uk/resources/treasure-hunters-gamify-museum-visit), `_4.1.9c`
