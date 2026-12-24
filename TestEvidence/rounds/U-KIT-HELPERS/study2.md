# U-KIT-HELPERS-STUDY2 · Helpers, 2nd study (24 Dec)

Read-only study: no Unity, nothing committed. Page: `helpers2.html` (same tooling as `helpers.html`: animated SVG over the wall photo, light/dark switch, dark-interior wall switch, Reduce-motion switch, Premium | Playful side by side; `?only=<section>&t=<ms>&mode=dark` for prints). Prints in `captures2/`: `rec_4looks`, `rec_dark_wall`, `rec_reduced` (still forms), and one light + one dark sheet per section: `h1_*`, `h3_*`, `h4_*`, `h6_*`, `cele_*` (+ `cele_light_t600` = the snap's peak), `plan_*`, `h13_*`. All were looked at.

It answers his choices of 24 Dec (`_app-tab.md` row «U-KIT-HELPERS», `_world-container.md` §20g). Decisions in force are kept: one «Helpers» family, Premium and Playful share the shape and differ only in material and easing (Q3), `Helpers.Show(kind, target, owner)`, HelperMatcap, gold only for the way to a place + the written exceptions, screen UI always above world helpers, the figure's arrival (gold + ✓, the same in both looks).

**How the 3D was drawn.** H3, H4 and H6 are real 3D meshes projected in the page (a ~150-line projector: extruded arrows, tubes, cones, painter's sort, flat shading, wall/floor shadows). So depth, foreshortening and occlusion in the prints are true, not hand-drawn.

## 1. H1 · Short light run, one «run length» value (both looks)
- **Rec.: run length = 2 by default.** The streak now plays in Playful too. Two chevrons already say «that way» and take ~42 pt, so they fit between a piece pushed against the free-area edge and the screen UI. The cycle stays the 1.8 s pulse.
- Options shown: 2 (rec.) · 3 (~62 pt, for games and tours with room) · 5 (~100 pt, reads as a runway; no use yet), plus the edge case on a diagonal.
- Dimensions: kit `--ts-cmp-helper-run-length` 2 (new, level 4) · code `EdgeIndicatorView` Run form reads N; `EdgeGuideRule` unchanged · Editor 1.2.5 › Helpers › Direction chevrons: *Run length* 1-5 (2) · data `app/helpers.json › run_length` (empty = 2) · settings `wall.pointers`, `motion.reduce` (existing) · navigation n/a.

## 2. H3 · Pointer arrow, truly 3D
- Eight directions are printed: ← → ↑ ↓, a diagonal, **toward you**, **into the wall**, and toward you on a diagonal.
- Two rules make every direction readable. First, the arrow's wide face always turns toward the camera. Second, toward and away tilt 30° down or up, so the arrow is never seen end-on (an end-on arrow is a dot). The arrow casts a shadow on the wall, and the gap between arrow and shadow says «in front of the wall».
- **Rec.: A, the extruded glass+gold / jelly arrow plus a depth echo.** Two ghost copies behind it light 1-2-3 (the H1 run in 3D). Perspective makes the ghosts smaller behind an arrow coming toward you and bigger in front of one going into the wall. Cost: the same mesh 3× (~60 triangles each, instancing or 3 draw calls).
- Options: B, the same arrow without the echo (toward and away rest only on perspective and shadow, which is weaker) · C, a round cone + tube «waypoint» (readable from any angle, but it looks like a technical gizmo and loses the glass face of refs 98-100).
- Dimensions: kit `--ts-world-arrow-cm` 12, `-bob-cm` .8, `--ts-world-arrow-echo` 2 (new) · code `HelperArrow3D` mesh in code + HelperMatcap · Editor 1.2.5 › Pointer arrow: form + *Echo* 0-2 (2) · data `app/helpers.json › arrow.echo` · settings `motion.reduce` (Calm = one run, then still; Reduced = still, no echo) · navigation n/a.

## 3. H4 · Visitor figure + a more 3D arrow
- The figure is the visitor seen from behind, standing in front of the wall. **Forward** = walk to the wall (the cue moves away from you). **Back** = step away (the cue comes toward you).
- **Rec.: A, the H1 run chevrons in 3D, green, raised ~6 cm off the floor and facing the camera, lighting 1-2-3.** This was his idea, and it won in the prints. Forward and back read better than with one arrow: the row shrinks toward the wall and grows toward you, and the forward chevrons sit above the figure instead of hidden behind it. It is also the same shape and the same *Run length* as H1.
- Options: B, a raised arrow with a floor shadow (best for left/right, but the forward arrow is mostly hidden by the figure) · C, a thick arrow flat on the floor (squashed: the phone camera is nearly at the figure's height) · D, a ring + pointer, as in third-person games (reads every direction, but it is bigger and a new shape).
- **Size:** one value, held fixed on screen (it does not shrink with distance). The default is a button, `--ts-disc-m` 44 pt = the figure's height; S 36 · M 44 · L 56.
- Dimensions: kit `--ts-cmp-standing-size` 44 (= `--ts-disc-m`), green `--ts-positive`, gold only on arrival · code `StandingFigureView` (8i) on `HelperMeshes`; the chevrons are H1's mesh extruded · Editor 1.2.5 › Visitor figure: form (Run chevrons; uses H1's *Run length*) + *Size* S · M · L (M) · data `app/helpers.json › figure{form, size_pt}` · settings `wall.hints`, `motion.reduce` · navigation n/a.

## 4. H6 · Move handles: compact glass tubes, blue clearly forward/back
- The tubes are 26 pt long and 9 pt thick (invisible 44 pt touch), they start at the piece, and they are the same in both looks. Playful has jelly + a ball tip; Premium has a white rim so the tubes read on blue azulejos.
- Each version is printed head-on and from 35° to the side, in both looks.
- **Root cause.** Head-on, true perspective shrinks the blue axis to a dot. That is why 8h drew it as a diagonal.
- **Rec.: A, «through the piece».** Only the front half shows: it comes out of the piece's centre from a pierce ring, thick, with a 1.25× tip. The back half stays behind the piece (35 % alpha, seen only from the side). It casts a shadow on the wall. Head-on, only the blue gets a minimum presentation tilt (28° side / 22° down, always down-right, the shadow's side), and the depth cues make it read «comes out at you» rather than «a diagonal on the wall».
- Options: B, forced perspective with both halves on top (reads as a diagonal again) · C, a push/pull knob with rings (says push/pull but not which way to drag, and is lost on small pieces) · D, a fixed corner gizmo like Blender's (the blue is constant, but red and green stop matching the wall at an angle).
- Dimensions: kit `--ts-cmp-gizmo-tube` 9, `-len` 26, `-tip` 1.25, `-back-alpha` .35, `-min-tilt` 28° (new; held/dim alphas from study 1) · code `PieceGizmoView`: tubes + cones in depth order (normal ZTest), ring + shadow = 2 quads, head-on tilt rule in a pure `GizmoViewRule` · Editor 1.2.5 › Move handles: form (Through) + *Tube size* S · M (M) · data `app/helpers.json › gizmo{form, size}` · settings `motion.reduce` · navigation: ‹ closes the gizmo first (existing).

## 5. Celebrations (snap in place · game goal)
The shape is the same in both looks. Premium = gold and slow sparks; Playful = jelly, stars and bounce. «Cheap wow» = a light running round an outline + a pre-blurred glow + few sprites, never post-processing.

**Snap.**
- **Rec.: A, rim of light + wave.** The piece settles (1.03 → 1), a gold glow swells behind it, a light runs once round its edge (0.6 s), a wave spreads on the wall, then 10 sparks (Premium) or 8 stars (Playful) and a small ✓ in the corner. 1.2 s, with a light haptic.
- Options: B, a flash + a big seal with rays (covers the piece at the very moment it arrives) · C, 40 particles + a full-screen flash (overdraw, and tiring by the 5th snap).

**Goal.**
- **Rec.: A, a kit glass panel + 3 stars popping 1-2-3 with sparks + slow rays + the gold CTA.** This is the top mobile games' «level complete», and the stars carry the score.
- Options: B, a 3D medal spinning in + a short shower (kept as the form for «route complete», which has no score) · C, full-screen confetti (today's H10B: covers the wall and says nothing).

**Phone cost (estimates):**

| Celebration | Draw calls | Peak overdraw | Particles | Time | Cost |
|---|---|---|---|---|---|
| Snap A | 3 (light line, wave, batched sprites) + glow sprite | ~10 % | 10 / 8 | 1.2 s | low |
| Snap B | 3 | ~15 % | 0 | 1.4 s | low |
| Snap C | 2 + full-screen flash | 100 % | 40 | 1.2 s | medium |
| Goal A | UI: panel + 1 ray sprite + 3 stars (one UI batch) | ~45 % (rays at α .16) | 18 | 2 s, then the panel stays | low |
| Goal B | medal (HelperMatcap) + rays + shower | ~45 % | 10 / 34 | 2.4 s | low-medium |
| Goal C | 1 | 100 % | 40+ | 2 s | medium |

- Dimensions: kit `CelebrateEffect` forms Rim (snap), Stars and Medal (goal); `ConfettiRule` keeps 10 sparks / 34 confetti; new kit part `TsStars` (0-3); gold = the written celebration exception, extended to the goal · code `Helpers.Celebrate(kind, target)` → `CelebrateEffect` · Editor 1.2.7 › Celebration stops being read-only: Snap (Rim · Seal · Burst · Off) and Goal (Stars · Medal · Confetti) · data `app/helpers.json › celebrate{snap, goal}`; the game gives the stars (`games/<id>.json › stars`) · settings `motion.reduce` (Reduced = still glow + ✓ / still stars), `sound.cues`, `sound.vibration` · navigation: the goal panel is a kit notice, «Next» is the game's action, ‹ closes it.

## 6. Off the wall · the plan with the beacon (TsMiniPlan Wall)
- **Rec.: A, a fixed plan with the wall on top.** This is R8 as planned. The wall is drawn to scale with its places; the open place = a small H5 beacon (gold disc + 2 ripples; a star in Playful). The visitor = a dot + the real view cone, which turns. A gold dotted line runs from the visitor to the beacon, with a 1 m mark. Meanwhile the H1 run at the screen edge keeps pointing to the piece's place.
- Option B: a round compass, heading-up, where the wall turns round the visitor. It reads well while walking, but a turning wall misleads someone who only turns the phone.
- Dimensions: kit `TsMiniPlan` Wall option + `Beacon(at)`; the beacon is H5's drawing on screen (one owner); `--ts-world-ripple-count` 2 on the plan · code `TsMiniPlan`, shown by `WorldLayer` per R8 · Editor 1.2.8 › Off the wall: Wall plan after 1 s (already planned) · data `off_wall.plan_after_s` (already planned) · settings `wall.minimap` auto · always · off (already planned) · navigation n/a.

## 7. H13 · Highlight = the one kit frame, no dimming
- One frame everywhere: today's `TsShowFrame`, gold corners with the dark under-line, 28 % of the shorter side, 12-26 pt.
- **Rec.: A.** The corners fly in from 1.3× and «click» (.48 s), a white light runs corner to corner once, then only the corners breathe (1.8 s) over a faint gold under-glow (α .14). Nothing dims the world. Cost: 1 Painter2D element on screen, or 1 line mesh on the wall.
- The same frame is printed in 4 uses: a wall region, a chosen point in a photo, «look here», and a piece's spot (over the dashed target).
- Option B: corners + a hairline drawn between them, resting at 35 %. A full outline reads as «selection» (the Compose box) and looks imprecise on irregular regions.
- Dimensions: kit `TsShowFrame` gains the «run» entry + `--ts-show-frame-glow` .14; the Lab's spotlight, wash and region looks do **not** go to Unity · code `TsShowFrame` on screen; on the wall the same `ShowFrameRule` drives one line mesh (`WallHighlightView` = only that) · Editor 1.2.7 › Show frame (read only); 1.2.5 › Wall highlight loses its forms · data none new · settings `motion.reduce` · navigation n/a.

## 8. What this changes in the plan
- **Study 1 recommendations replaced:** H4 → the run chevrons (was A, figure + arrow); H13 → the frame (was A, spotlight); H10 → snap Rim + goal Stars (was the seal / jelly ✓).
- **New tokens:** `--ts-cmp-helper-run-length`, `--ts-world-arrow-echo`, `--ts-cmp-gizmo-len` / `-tip` / `-back-alpha` / `-min-tilt`, `--ts-show-frame-glow`.
- **New kit part:** `TsStars`. `--ts-cmp-standing-size` is now defined as = `--ts-disc-m`.
- **Rounds (order unchanged):**
  - HELPERS-1 (after U-WC2-MARK): H1 run length, H2 rim, the minimap beacon in `TsMiniPlan`.
  - HELPERS-2 (before 8i): HelperMatcap, H3 with echo, H6 «through» + min tilt, the meshes for the H4 chevrons.
  - 8i: the figure with the run chevrons.
  - HELPERS-3: H13 frame run + wall line mesh, the snap Rim, `TsStars` / goal Stars (or with M7 Games, if earlier).
- **Docs after his go:** `_app-tab.md` (row + new kit part), `_world-container.md` (§19 R8 beacon, §20g), `kit.md`, `EDITOR_INDEX.md` + `EditorIndex.json` (1.2.5 Helpers rows, 1.2.7 Celebration editable).

## 9. Decisions for the developer (each with my recommendation)
1. **H1 default run length** → **Rec.: 2** (range 1-5, one value, both looks, streak in both).
2. **H3 form** → **Rec.: A, the extruded arrow + 2-copy depth echo.**
3. **H3 rule «never end-on»** (face to the camera; toward/away tilted 30°) → **Rec.: yes.**
4. **H4 form** → **Rec.: A, the green H1 run chevrons in 3D, raised and facing the camera.** The raised arrow (B) stays selectable.
5. **H4 run length**: share H1's value, or its own → **Rec.: share H1's** (one value).
6. **H4 size** → **Rec.: fixed on screen, default 44 pt (`--ts-disc-m`), S 36 · M 44 · L 56.**
7. **H6 form** → **Rec.: A, «through the piece»** (front half only, big tip, pierce ring, wall shadow).
8. **H6 head-on minimum tilt for the blue only** (28° / 22°, down-right) → **Rec.: yes.** Without it, true perspective makes the blue a dot head-on.
9. **H6 tube size** → **Rec.: 26 × 9 pt, invisible 44 pt touch;** Editor S · M (M).
10. **Snap celebration** → **Rec.: A, rim of light + wave** (1.2 s, 10 sparks / 8 stars, small ✓).
11. **Goal celebration** → **Rec.: A, panel + 3 stars + rays;** the medal (B) is the form for «route complete».
12. **Gold on the goal panel** (rays, stars, CTA) as part of the written celebration exception → **Rec.: yes.**
13. **1.2.7 Celebration becomes editable** (Snap and Goal forms) → **Rec.: yes,** with the stars given by the game.
14. **New kit part `TsStars` (0-3)** → **Rec.: yes,** in the kit before Games uses it.
15. **Off-wall plan** → **Rec.: A, a fixed plan with the wall on top + a small beacon + a dotted line to it.**
16. **H13** → **Rec.: A, the kit frame with the click-in + one running light + a faint glow;** no spotlight, no dimming anywhere.
17. **The Lab's region looks** (spotlight, wash, …) stay Lab-only and are not ported → **Rec.: yes.**
18. **Phone budget for any celebration** → **Rec.: ≤ 4 draw calls, ≤ 40 particles, no full-screen flash, no post-processing;** written as the Helpers family rule.

## 10. Not verified
- **Unity.** Nothing was rendered in Unity. Look, readability and cost come from SVG mockups; draw calls and overdraw are estimates, to measure on the mid phone in HELPERS-2/3.
- **3D readability in motion.** In a still print, «toward you» / «into the wall» (H3) still look close to down/up; the echo run, the bob and the scale change are what separate them. To judge on the animated page and then on the device.
- **Contrast.** Not measured. The Premium blue tube (`--ax/--az`) on blue azulejos needed the white rim; Premium glass arrows on white tiles rely on the ink hairline. Both need the kit's pixel contrast test on the 2 test walls.
- **Simplifications.**
  - The off-wall background is a drawn room, not a camera frame.
  - The H6 head-on view uses a strong lens (f = 340) to show the perspective.
  - The size sheet in H4 is crowded (the figures overlap the reference button).
  - Mockup chrome (search bar, nav bar) is a stand-in, not the kit's parts.
