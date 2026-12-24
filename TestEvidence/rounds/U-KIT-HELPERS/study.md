# U-KIT-HELPERS · «Helpers»: auxiliary objects in the world and on screen (24 Dec)

Read-only study: no Unity, nothing committed. Mockup page: `helpers.html` (PT-PT, animated SVG over the wall photo; it has a light/dark switch, a dark-interior wall switch and a Reduce-motion switch; Premium and Playful are side by side in every option). Prints are in `captures/`: `rec_4looks.jpg` (the recommended whole in 4 looks + handling + Compose), `rec_dark_wall.jpg`, `rec_reduced_motion.jpg`, one sheet per family `h1_…h14_*.jpg`, dark-mode sheets `h1_dark`, `h4_dark`, `h6_dark`, `h4_arrival.jpg`, and motion strips `strip_h1…h14.jpg` (4 frames each, Premium | Playful). His references `refs/ref_96..102.png` were viewed. Each one maps to a family: 96 → H1 run with streaks, 97 → H3B HUD (rejected), 98/99/100 → H3A glass and jelly arrows, 101 → H4A figure, 102 → H4C pin (rejected).

Decisions in force that this study keeps: gold only for CTA, Guide and the way to a place (AT-217, plus the chosen frame and the snap party). Accent and positive come from the theme. One motion gate (`UiMotion.Of`), and `motion.reduce` = Full · Calm · Reduced. World things go through the world container (§19). Screen UI is always above world helpers (§20d). Chevron and glow sit on the free camera area's edge, unclipped (§20f). The figure has no blob, the arrow comes out from under it, and arrival turns it gold with a ✓ (§20e). Rotation is by gestures only (§19c Q3). Icons come by function (`TsIcons`).

## 1. What exists today (owner → where it is used)
| Helper | Owner (Unity) | Used by | Lab twin |
|---|---|---|---|
| Edge chevron + phone disc + glow ellipse (Icon / Pair / Angle) | `Services/Runtime/Ui/Components/Edge/EdgeIndicatorView.cs` (528 l.) | `PlacingAidsView` (phone and person chevrons), `ChosenPlaceGuide` (moves to Angle in U-CL-GUIDE-WORLD), demos TapLooks/V12 | `world/edge-guide.js`, `world/pointing.js` |
| Move gizmo (3 pairs of flat arrows at `--ts-cmp-gizmo-alpha` .55) | `Wall/Runtime/Panel/World/PieceGizmoView.cs` (1 mesh, 1 draw call) | `WorldPiece` | – |
| Piece controls ✕ · size · move · reset + held halo | `PieceControlsView.cs` (+ `TsHalo` Edged) | `WorldPiece` | – |
| Target outline, ribbon arrow, flight trail, snapped corners, party, folded bar | `PlacingAidsView.cs` → `TsShowFrame` target, `TsComet` (+Ribbon), `CelebrateEffect`, `TsCommandRows` | `WorldPiece` | `world/wall-panel.js` |
| Person chevron / pill | `StandingFlow.cs` → EdgeIndicator Icon user, `StandingPillView` | `WorldLayer` | `world/standing-spots.js` |
| Scan corners (finding / found) | `AppShell/Runtime/Onboarding/Screen/ScanFrameView.cs`, `TsShowFrame` scan | AppLaunch, AR states | `world/ar-states.js` |
| Show frame (camera corners) | `Ui/Components/Show/TsShowFrame.cs` | `ChosenPlaceGuide`, `WallShowTargets`, media pieces | – |
| Demo hand, ring, arc | `Ui/Components/Show/TsDemoHand/Ring/Arc.cs` | Guide requests, card hints | `guide/demo-hand.js`, `card/hints.js` |
| Marker effects: pulse, halo, ripple, reveal | `Wall/Runtime/Markers/World/Marker*Effect.cs` | markers | `core/effects.js` mk_pulse/halo/ripple/beacon/found |
| World line (anchor → panel) | `Wall/Runtime/Lines/World/WorldLineView.cs` (LineRenderer core + halo) | On tap, panels | `world/wall-panel.js` |
| Light sweep / glints | `Surfaces/Light/RimSweep.shadergraph`, `TsGlint`, `TsLight` | CTA, Guide panel | – |
| Mini plan («you are here») | `Ui/Components/Media/TsMiniPlan.cs` (360 today; Wall option in R8) | 360 page | `world/find.js` minimap |
| **Lab only, not in Unity:** region looks (line, vertices, fill: tint/gradient/spotlight/media/azulejo pattern; motion: intro draw_on/fade, idle breathe/comet/sweep, focus spotlight/brighten/appear; every look has a cost class and Calm / Reduced / still forms; units in cm; art colours are Color32, never UI colours) | – (Unity draws a region only as the screen `TsShowFrame`) | – | `core/effects.js` `EFFECT_REGION_BASE`, rg_soft/hairline/brackets/route/wash/media/quiet/spotlight/inner; `world/world.js` worldSpot / worldTourSpot |
| Lab only: route line on the wall (solid behind, dotted ahead), «You are here» sticker, warm/cold hunt ring, quest gaps, puzzle tray, postcard story editor (stickers, brush, Undo) | – | – | `world/route-way.js`, `geo-way.js`, `wall-hunt.js`, `wall-quest.js`, `wall-puzzle.js`, `screen/postcard-story.js` |

**Duplications.** The pulse lives in 4 places (EdgeIndicator, MarkerPulse, MarkerHalo, TsShowFrame breath), each with its own timing reads. The ripple lives in 2 (MarkerRipple, Lab mk_found). The «gold glow behind a thing» lives in 3 (`TsHalo`, edge ellipse, `CelebrateEffect` glow). The chevron is drawn twice (EdgeIndicator, and `--ts-el-chevron-*` in list rows; these are different roles, so it stays). The naming collides with `kit.md`, which already has a «Kit helpers (no level)» section (TsParts, TsRing) → Q1.

## 2. Clients and use cases (family × client)
| Family | World container | Games | Circuits / tours | Compose + Instagram | Guide / Azu | AR states | Media points |
|---|---|---|---|---|---|---|---|
| H1 direction chevrons | piece off the free area (Follow, R4), print | target off screen | next stop off screen | – | chosen place off screen | – | chosen point off screen (360 / wall) |
| H2 edge light | with H1 | «it's over there» | with H1 | – | Azu calling from off screen | – | – |
| H3 pointer arrow 3D | – | «look here» hint | «next stop is there», on the wall | «put it here» | Azu points at a spot | – | point a model's part |
| H4 visitor figure | stand here (R6), Best seen from | walk-to games | «come here to see» | – | tour step «stand by the bench» | – | – |
| H5 target / you are here | spot of a Float piece | the place to find / drop | next stop beacon, plan | drop spot in 3D scene | the told place | – | the chosen point |
| H6 move handles | handling (8h) | only allowed axes | – | 3D scene arranging | – | – | – |
| H7 can be grabbed | laid piece, 1st time | puzzle pieces | – | stickers / items | taught once by the demo hand | – | – |
| H8 snap + magnet | place, re-snap | puzzle, «Put it in place» (snap overlap by level) | – | snap to centre / safe zone | – | – | – |
| H9 trails + route line | flight, printer | thrown pieces | route on the wall | item flying into the canvas | Azu walking | – | – |
| H10 success ✓ | snap, arrival | right answer, level done | stop done | posted / saved | praise | Wall found (soft) | – |
| H11 finding the wall | relocalising (R7) | – | – | – | – | start, lost, found | – |
| H12 Compose guides | – | – | – | story 9:16, post 4:5, 3D scene | – | – | – |
| H13 wall highlight | the told / spot region | hunt find, quest gap | the stop's region | – | «look at this» | – | a point's region |
| H14 game hint | – | warm/cold, ladder by level | – | – | Azu «warmer!» | – | – |

**Compose and publishing.** On screen, the visitor arranges items on a frozen frame or a 3D scene shot. The format is chosen first (Story 9:16, Post 4:5, Square 1:1). Guides show only while dragging (H12A), and Share is the gold CTA. Story safe zones: Meta's ad spec is top 14 %, bottom 35 %, sides 6 %; the common guidance is 250 / 320 px of 1920. Recommendation: 14 % top and 20 % bottom as soft dim zones, which show only while an item is dragged into them, so nothing is blocked. In the 3D scene, the same guides are projected on the wall or floor plane: a grid that fades around the dragged item, a centre line, and the snap. H6 handles and H8 magnets apply. Undo/redo is the kit's shared pattern (Compose only, rule of 21 Dec).

## 3. Research: what top AR apps and games do (sources at the end)
- **Coach in context and keep the UI minimal.** Apple's HIG recommends the coaching view during initialisation and relocalisation, with unrelated UI hidden while it shows [1]. Google warns that persistent 2D overlays break immersion and says to teach with visual cues and motion rather than words [2]. → H11A sweep + corners. The coaching phone is H11C, kept as the 3 s rung. Helpers show only while they are needed.
- **Movement.** Google advises giving goals that need movement, not requiring movement until needed, avoiding sudden or tiring motion, and offering alternatives when people cannot move (tap to bring it closer) [3]. → the figure is a hint, never a gate. «Continue as you are» stays.
- **Arrows or a character.** Google Design notes that for directions a character pointing the way can beat abstract 3D arrows [4]. → TileStories already has Azu: on a tour, Azu points (H3A beside Azu). The bare arrow is for the visitor-led case.
- **Off-screen indicators in games** clamp to the screen edge, point at the true angle, switch to an on-screen marker when the target is visible, hide when near, and often pulse [5][6]. → matches EdgeGuideRule; H1A adds the sequence.
- **Teach then stop.** Apple's WWDC 2017 onboarding talk calls the endlessly bouncing arrow one of the least effective teachers. People «play tap the arrow» [7]. Roblox still lists it for pointing at UI [8]. → H7A runs at most 3 times per piece, and H1A rests between runs.
- **Google Maps Live View** moved from dots on the ground to big arrows, plus a small map sliver for context [9][10]. → arrow (H3A) + plan (H5 «you are here», R8) as two separate answers. This already matches §20d (chevron ≠ minimap).
- **Reduced motion.** WCAG 2.3.3 says non-essential motion from interaction must be possible to switch off, and parallax and scroll-driven reveals are the usual offenders [11]. → each helper has a still form, and Calm keeps one cycle then still.
- **Mobile cost.** On mobile URP, overdraw from overlapping transparent quads (UI, particles) is the main cost. Unity says to keep particles few and small and to use the built-in lightweight shaders [12]. → no bloom post-process. Glows are pre-blurred sprites, at most 1 new shader (matcap), and at most 12 trail particles.

## 4. Options and recommendations (details, look and motion per look on the page)
Premium = thin line, CTA gold with an ink hairline (≥ 3:1 on a white-tile wall, the `TsHalo` Edged rule), glass, calm ease-out-cubic. Playful = the same geometry as jelly: gold/family gradient, white specular blob, the kit's hand line, ease-out-back pops. One timing set for both, from today's tokens (pulse 1.8 s, drift 26 s, celebrate 1.2 s, reveal .48 s, piece-settle .3 s).

| Family | Rec. | Others studied (why not) |
|---|---|---|
| H1 chevrons | **A Light run**: 3 chevrons light 1-2-3 (0.18 s apart) with a short streak, then rest; Playful pops | B Breathe (today; reads as a button) · C Comet (tiring, covers the piece) |
| H2 edge light | **A Rim of the free area**, lit toward the target (radial falloff), breathes with H1, unclipped under screen UI | B Ellipse (today; a loose blob, his §20f) · C Curtain (side only, wrong on diagonals) |
| H3 pointer arrow | **A 3D glass+gold (Premium) / warm jelly (Playful)**, bob + sheen, grows in | B HUD outline (sci-fi, vanishes on white tiles) · C Ribbon (stays as the carry path) |
| H4 figure | **A Soft figure + arrow sliding from under it**; arrival gold + ✓ rising | B Figure + 3 floor chevrons (his alternative; weaker on diagonals) · C Pin with avatar (reads as GPS) |
| H5 target | **A Beacon**: gold disc, slow dashed ring, 3 ripples; «you are here» = TsMiniPlan Wall | B Dropping pin (kept for Compose «placed») · C Closing corners (already means «chosen») |
| H6 move handles | **A Glass tubes**: thin axis-colour tubes, light bead runs outward, held axis 100 %, others 20 % | B Fat arrows (today) · C Dots + ring (promises rotate) |
| H7 can be grabbed | **A Lift and breathe**: 5 pt lift, shadow grows, 4 small chevrons nudge out, ≤ 3 times | B Demo hand (for Azu's first-time teach) · C Jiggle (iOS «delete mode») |
| H8 snap | **A Magnet**: marching dashed outline, spring pull at the overlap threshold, corners click, sheen, small ✓ | B Plain outline (today) |
| H9 trails | **A Gold dust / confetti trail** + sibling **Route line** (done solid, ahead flowing dots, next = beacon) | C Footsteps (meaningless on a vertical wall) |
| H10 success | **A Seal (Premium) / jelly ✓ + family stars (Playful)**, once, 1.2 s; = `CelebrateEffect` Small | B Full-screen confetti (covers the wall; only a game's end) |
| H11 finding the wall | **A Corners + sweep + feature dots**; found = corners open 0.7 s | B Corners only (today) · C Coaching phone (the 3 s rung) |
| H12 Compose guides | **A Guides only while dragging** (safe zones, centre lines + snap, trash), handles after drop | B Always-on grid |
| H13 wall highlight | **A Spotlight** (rest of wall dims .45, soft edge, gold rim breathes) = Lab rg_spotlight | B Brackets (when nothing may dim) · C Wash (invisible on Premium light) |
| H14 game hint | **A Warm glow** that grows as the screen centre nears the find + small meter | – |

**Distinct style per look?** Yes, in material and easing only, never in geometry, timing or meaning, so a client and its tests never branch on the look. That is also what kept the icons maintainable (U-ICONS-PLAYFUL).

## 5. The world layer: a new area (like the Lab's region looks)
Screen helpers stay in the kit's language (UI Toolkit, pt, existing tokens plus a few level-4 ones). World helpers are drawn **on the wall plane in cm, or as small 3D objects**. That is new ground, so they get the Lab's region-look model as their data shape. Every **world look** = knobs {line, fill, vertices, motion {intro, idle, focus}} + a cost class + Calm / Reduced / still forms. Art colours are their own tokens, never UI colours.

**New tokens** (values are the mockup's; tuned on the App-tab option sheet; mode-independent, because the camera does not change with light/dark):
| Token | Level | Premium | Playful | Note |
|---|---|---|---|---|
| `--ts-world-mat-glass` | W1 material | matcap `premium_glass`, tint white .62 | – | arrow face, figure |
| `--ts-world-mat-gold` | W1 | matcap `premium_gold` (CTA gold ramp) | same | arrival, beacon, arrow rim |
| `--ts-world-mat-jelly` | W1 | – | matcap `playful_jelly`, tint = function family or gold | arrow, figure, star |
| `--ts-world-rim` | W1 | fresnel white .8 | white .9 | edge light on 3D helpers |
| `--ts-world-glow` | W2 | gold sprite α .55, ×1.6 size | α .45 | the one pre-blurred glow sprite |
| `--ts-world-contrast` | W2 | ink hairline rgba(20,17,13,.55) + shadow .35 | the hand line (exists) | ≥ 3:1 on white tiles |
| `--ts-world-line-cm` · `-glow-cm` · `-glow-k` | W2 | .35 · 2 · .6 | .5 · 2 · .6 | from Lab `EFFECT_REGION_BASE` |
| `--ts-world-dim` · `-feather-cm` | W2 | .45 · 8 | .45 · 8 | spotlight |
| `--ts-world-ripple-count` · `-reach-cm` | W2 | 3 · 12 | 3 · 12 | beacon |
| `--ts-world-arrow-cm` · `-bob-cm` | W4 | 12 (≥ 44 pt) · .8 | same · 1.2 + squash | H3 |
| `--ts-world-trail-count` · `-life` | W4 | 12 · .3 s | 12 confetti · .3 s | H9 |
| `--ts-cmp-helper-chevron` · `-gap` · `-rest` · `-still` | 4 | 22 pt · 6 pt · α .14 · .42/.70/1 | same | H1 |
| `--ts-duration-helper-step` · `-sheen` · `-bob` · `-sweep` | motion | .18 s · 2.6 s · 2.4 s · 2.4 s | same | joins today's durations |
| `--ts-cmp-edge-rim-width` · `-reach` · `-veil` | 4 | 2.6 pt · 170 pt · .5 | 4.2 pt | replaces `--ts-edge-glow-along` and `--ts-cmp-edge-glow-toward` if H2A is chosen |
| `--ts-cmp-gizmo-held-alpha` · `-dim-alpha` · `-tube` | 4 | 1 · .2 · 4.5 pt | 6 pt + ball | `--ts-cmp-gizmo-alpha` stays (rest) |
| `--ts-cmp-compose-guide` · `-safe-top` · `-safe-bottom` · `-safe-dim` · `-snap` | 4 | gold 1.4 pt · .14 · .20 · .28 · 6 pt | same | H12 |
| `--ts-cmp-standing-size` · `-alpha` | 4 | (already planned R6) | | figure |

**Materials.** One new shader, `HelperMatcap.shadergraph` (unlit: matcap texture × tint + fresnel rim, about 6 nodes, 1 pass, SRP-batcher friendly), three 128 px matcaps, and one glow sprite. That is justified because it is the only way to get the glossy «3D toy» look from ref_98–101 without real-time lights or bloom. Draw cost: arrow or figure = 1 draw call each, and at most ~6 world helpers at once (the budget follows `WorldBudgetRule`).

## 6. The six dimensions
1. **Design (kit parts + tokens).** A new App-tab family «Helpers» (screen and world), a demo page «Helpers» in the 4 looks + the 2 test walls + a Reduce-motion toggle (like «Icons»), and option sheets per family. Today's parts become the family's members: EdgeIndicatorView (+ Run, Rim), PieceGizmoView (tubes), TsComet (+ Dust), TsShowFrame, ScanFrameView (+ sweep), CelebrateEffect (+ Small), Marker ripple. New parts: `HelperArrow3D`, `HelperBeacon`, `WallHighlightView`, `TsComposeGuides`, and `StandingFigureView` (R6). Tokens as in §5. Gold rule: the helpers that point to a place (H1, H2, H3, H5, H9 route) may use gold, because they mark the way to a place (AT-217). H6 uses the axis colours, H4 uses positive, H11 uses white, H12 uses gold (an exception to write: Compose guides) → Q4.
2. **Code (one owner).** `Helpers` (facade in `Services/Runtime/Ui/Components/Helpers/`): `Helpers.Show(HelperKind kind, HelperTarget target, object owner) → HelperHandle {Move, Set(state), Hide}`, `Helpers.Celebrate(...)`. `HelperLookRule` (pure) maps look + the 1.2.5 pick to form, material and timings. The motion gate gives the forms (Full / Calm / Reduced). Clients never draw: `PlacingAidsView`, `StandingFlow`, `ChosenPlaceGuide`, `ScanFrameView` hosts, and later Games, Routes and Album ask the owner. World helpers are parented by the world container (`WorldLayer.WorldRoot` for screen-space, the wall root for on-wall), so §14 stays true. Rules stay where they are (`SnapAidRule`, `EdgeGuideRule`, `StandingRule`, + `HelperHintRule` for H14). New guard: kit_lint §17 «helper drawn outside Helpers» (EdgeIndicatorView / TsComet / CelebrateEffect constructed outside kit + world container), with a baseline that only shrinks.
3. **Editor rows** (skill `editor-rows`). 1.2.5 › new group **Helpers**: one row per family, a popup of its forms with the recommended one as default, and ▶ to the demo page. 1.2.2 › **World materials** (matcaps, tints, glow per look; normally untouched). 1.2.8 keeps every behaviour number (when, how long, hysteresis), and each group gets a read-only «Helper: …» link to its 1.2.5 row. 6.2 Games › **Helpers by level** (Easy / Normal / Hard: which `PlacingAids` and hints are on). 1.9.2 Capture and share › **Formats** (Story 9:16 · Post 4:5 · Square) + **Guides** (On drag · Off). Words (pill texts) stay in 8.2 Terms.
4. **Data.** Framework: tokens in `Theme.default.asset` + materials in `Resources`. App: `app/helpers.json › pick{family: form}` (empty = recommended), `materials{premium, playful}`, `intensity` (if Q6 yes). Wall: nothing (a wall never restyles a helper, the same rule as icons). Game: `games/<id>.json › aids{easy, normal, hard}` (already planned). Compose: `app/compose.json › formats[], guides`. Visitor: session only (how many times H7 has taught, per piece).
5. **Settings.** Read: `motion.reduce` (Full = loops; Calm = one cycle then still; Reduced = still, the still forms on the page), `wall.hints` (H4, H7, H8 outline, pills), `wall.pointers` (H1 + H2), `sound.vibration` + `sound.cues` through `TsTap` / `UiCueService` (snap, arrival, guide click). New: none for the visitor (rec.). The author intensity is a Q.
6. **Navigation.** Helpers are never pages and have no path line. ‹ closes an open helper state first (the gizmo; already for 8h). A helper never blocks a tap on screen UI (it sits under it), and H12 guides belong to the Compose page's state (`Capture` / `Restore` keeps the format, not the guides).

## 7. Unity rounds (proposed, in order)
| Round | Size | What | Uses / replaces |
|---|---|---|---|
| **U-KIT-HELPERS-1** | L | the owner `Helpers` + `HelperKind` + `HelperLookRule`; demo page «Helpers» (4 looks, 2 walls, Reduce motion); 1.2.5 group; `app/helpers.json`; screen tokens; **H1A Run + streak** and **H2A Rim** in EdgeIndicatorView; kit_lint §17; `PlacingAidsView`/`StandingFlow`/`ChosenPlaceGuide` ask the owner | **absorbs U-WC2-8b2** (rim light, chevron glued to the free-area edge, pulse with chevron); the chevron part of U-WC2-7 |
| **U-KIT-HELPERS-2** | M | world materials: `HelperMatcap` shader + 3 matcaps + glow sprite, world tokens, 1.2.2 World materials; `HelperMeshes` (arrow, tube, figure); **H6A tubes** in PieceGizmoView; **H3A** arrow; **H5A** beacon; frame cost on the tablet | the gizmo/ghost part of U-WC2-7; before **U-WC2-8i** |
| U-WC2-8i (planned R6) | M | builds `StandingFigureView` on HelperMeshes with **H4A** + arrival | as planned, now with the decided look |
| **U-KIT-HELPERS-3** | M | **H13** WallHighlightView (spotlight/brackets/wash from the Lab region looks), **H9** TsComet Dust + route line (LineRenderer UV flow), **H8A** spring + sheen, **H7A** lift, **H10A** CelebrateEffect Small | used by U-WC2-8c (Follow), 8f (arrange), U-CL-GUIDE-WORLD, Routes |
| **U-KIT-HELPERS-4** | S | **H11A** sweep + dots in ScanFrameView, found 0.7 s | with/just before **U-WC2-8d** (R7) |
| **U-KIT-HELPERS-5** | M | **H12** TsComposeGuides (screen + projected 3D guides), formats | with M11 Album / Compose |
| **U-KIT-HELPERS-6** | S | **H14** HelperHintRule + warm glow; `games › aids` | with M7 Games |
| U-WC2-7 (R11) | M → S | keeps only the non-helper skins (pill, notice, dock text, See-through α, Full background) | helpers' looks leave it |

Placement in the queue: HELPERS-1 right after **U-WC2-8QA** (it replaces 8b2, which was due after 8h). HELPERS-2 before **8i**. HELPERS-4 just before **8d**. The others go with their domain.

## 8. Decisions for the developer (each with my recommendation)
1. **Name.** `kit.md` already has «Kit helpers (no level)» (TsParts, TsRing). → **Rec.: keep «Helpers» for this family and rename that kit.md section «Kit utilities».**
2. **Family split.** One «Helpers» family with screen and world members, or two families («Screen guides», «World helpers»)? → **Rec.: one family, two layers tagged on each row.**
3. **Style per look.** Should Premium and Playful differ only in material and easing (same geometry, timing and meaning), or also in shapes? → **Rec.: material and easing only.**
4. **Gold.** Should helpers that point to a place be gold (H1, H2, H3, H5, H9 route), plus a new written exception for Compose guides in gold? → **Rec.: yes to both** (alternative for Compose: accent blue).
5. **New shader.** Should `HelperMatcap` (1 unlit shader + 3 matcaps) be allowed for the glossy 3D helpers? → **Rec.: yes.** Without it, the arrow and figure stay flat sprites.
6. **Author intensity.** Should `app/helpers.json › intensity` (Subtle · Normal · Lively: glow alpha, streak, pops) be one author knob? → **Rec.: yes, author-only, default Normal. No new visitor key; the visitor has `motion.reduce`.**
7. **Calm.** Should Calm mean «one cycle, then the still form» for every looping helper? → **Rec.: yes.**
8. **H1 chevrons:** → **Rec.: A Light run.**
9. **H2 edge light** (the choice §20f left to U-WC2-7): → **Rec.: A Rim of the free area.**
10. **H3 pointer arrow:** → **Rec.: A glass+gold / jelly.** Also: on a tour, should Azu point (arrow beside Azu) instead of a bare arrow? **Rec.: yes.**
11. **H4 figure:** → **Rec.: A figure + arrow from under it**, arrival gold + ✓.
12. **H5 target:** → **Rec.: A Beacon**; the pin (B) only for Compose «placed».
13. **H6 move handles:** → **Rec.: A glass tubes** with the running bead (reskin of 8h; behaviour unchanged).
14. **H7 «can be grabbed»:** → **Rec.: A Lift**, at most 3 times per piece, then never again that visit.
15. **H8 snap:** → **Rec.: A Magnet** (spring + click + sheen).
16. **H9 trails:** → **Rec.: A Dust/confetti for flights + the route line** for circuits.
17. **H10 success:** → **Rec.: A seal / jelly ✓** via CelebrateEffect Small; full confetti only at a game's end.
18. **H11 finding the wall:** → **Rec.: A sweep + corners + dots.** Should the dots be the real ARFoundation feature points later? **Rec.: yes, in a 2nd step.**
19. **H12 Compose:** → **Rec.: A guides only while dragging.** Formats Story 9:16 · Post 4:5 · Square, with safe zones 14 % top / 20 % bottom (soft, never blocking).
20. **H13 wall highlight default:** → **Rec.: A Spotlight**, with B Brackets selectable per region (the Lab model).
21. **H14 game hint:** → **Rec.: A warm glow**; Easy = glow + beacon, Normal = glow only, Hard = none.
22. **Rounds.** Should HELPERS-1 absorb U-WC2-8b2, and the helpers' skins leave U-WC2-7? → **Rec.: yes**, in the order of §7.
23. **Blender.** → **Rec.: not needed.** The meshes are simple enough to build in code. A Blender pass is optional later for a hero figure.

## 9. Not verified
- **Unity.** Nothing was rendered in Unity. Look, contrast and cost come from browser SVG mockups. The matcap look, the frame cost on the mid phone and tablet, and `Painter2D` gradient strokes in Unity 6.3 (the streak may need a gradient texture instead) are all to check in HELPERS-1/2.
- **Contrast.** It was not measured. Gold with the ink hairline looks readable on the light tile wall in the prints, but this needs the kit's per-pixel contrast test on both test walls.
- **Sources.** The Apple HIG AR page did not return its text to the fetch, so [1] cites Apple's coaching guidance through the ARKit docs and search excerpts. Meta's safe-zone numbers are quoted through third-party guides, not Meta's own page.
- **Mockup simplifications.** Mockup chrome (search bar, nav bar, pills) is a simplified stand-in, not the kit's rendered parts. Judge only the helpers.

**Sources.** [1] https://developer.apple.com/design/human-interface-guidelines/augmented-reality · https://developer.apple.com/documentation/arkit/arcoachingoverlayview · [2] https://developers.google.com/ar/design/interaction/ui · [3] https://developers.google.com/ar/design/user/movement · [4] https://design.google/library/early-challenges-in-ar-ux · [5] https://udn.epicgames.com/Three/DevelopmentKitGemsAddingOnScreenIndicators.html · [6] https://forums.unrealengine.com/t/best-practice-for-a-smart-hud-waypoint-system/109051 · [7] https://developer.apple.com/videos/play/wwdc2017/811/ · [8] https://create.roblox.com/docs/production/game-design/onboarding-techniques · [9] https://fortune.com/2019/02/11/google-maps-ar-navigation/ · [10] https://techcrunch.com/2018/05/08/maps-walking-navigation-is-googles-most-compelling-use-for-ar-yet/amp/ · [11] https://w3.org/WAI/WCAG21/Understanding/animation-from-interactions · [12] https://docs.unity3d.com/Manual/urp/configure-for-better-performance.html , https://unity.com/how-to/mobile-game-optimization-tips-part-2 · Instagram safe zones: https://www.socialync.io/tools/safe-zones/instagram-stories , https://superprofile.bio/guides/instagram-story-size
