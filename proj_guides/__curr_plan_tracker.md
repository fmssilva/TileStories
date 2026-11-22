# Plan tracker: Lab round P5.1 (the reds left, then 3D and 360)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P5.1". HEAD a8d12c9. Scratch: `...scratchpad\p51\`. Plus the
coordinator's call 60: (a) On tap's media buttons are round buttons in the one row with Story, Tour, Ask and Save (up to 8), the pill
row gone; (b) the Locate pin hides while a medium is full screen.

## Step 1 table (W file -> home, merge, index node, Unity)
| W file | Home | Merges with B's | Index node | Unity |
|---|---|---|---|---|
| `js/30_tap.js` model_screen / model_wall (CSS cube), `js/01_data.js` p.actions.model {file, controls, moments} | `src/media/stage.js` (new: three.js 0.160.0 once, one WebGLRenderer, drawImage into each host's canvas) + `src/media/model.js` (new: one 3D component, hosts inline / full screen `model` / wall) + `media.css` | B's `model_3d` element (a dragged picture, `card/elements.js`, `card/interactions.js` `[data-turnt]`, `.turn` CSS): gone | config 3.3.4 Media (the card's 3D Model block `b.c`: model, fallback, start yaw, Show it on the wall); presentation 5.2 (the model_3d look: auto-spin, rotate, zoom; the wall's looks "model on wall": Stands / Rises); use 3.3.5 (the Ribeira Palace's use) | `ModelTurntableBlockView`, `CardPreviewStage`, `ArPlacementService`; PROPOSED fields `start_yaw`, `on_wall`, `rotate`, `zoom`, `move`, the look kind `model on wall` (`EffectDefinition`) |
| `js/30_tap.js` pano (an unclamped drag) | `src/media/panorama.js` (new: one 360 component on the stage, hosts inline / full screen `pano`) | B's `panorama` element (a repeat-x strip, `[data-pano]`): gone | config 3.3.4 (the 360 Panorama block: picture, start heading); presentation 5.2 (the panorama look: Dragging / Turning the phone) | `PanoramaBlockView`, `PanoramaViewRule`, `PanoramaGyroRule` |
| `js/30_tap.js` tap_actions auto | `world/on-tap.js`: one row of round buttons (Story, Tour, Ask, Save, Then & now, Gallery, 3D, 360), up to 8, in the button order | P5.0's pill row: gone (call 60 a) | 1.3 On tap › Media buttons (+ 3D, 360) and Button order | `OnTapLayout` |

## Steps
- [x] 1. STEP A: Azu over the words (guide/dock.js: step off at once when a landing left words under it; mascot/azu2d.css: no overshoot); the wall's loop sleeps at Full (world/world.js).
- [x] 2. STEP A: the ✦ menu clamped inside the phone (world/guide-button.js placeNear).
- [x] 3. STEP A: test9sc brought to Choose (test9s.js surfaces 30-32; g15lib.js: a probe past a scroll clip unseen).
- [x] 4. STEP A: reruns alone (runB), the untraced reds traced or explained in p51\REDS.md; App and Places self-test walks bad=0.
- [x] 5. Stage + 3D component (inline, full screen, wall), its config by key, the stand-in model (Unity's azulejo_arch.glb, build.py copies it to assets/media/ with its .glb.js).
- [x] 6. The rise: look kind "model on wall" (Stands, Rises), through effectResolve and the gate; the Ribeira Palace's use; the budget.
- [x] 7. 360 component (inline, full screen), drag, Turning the phone.
- [x] 8. On tap: the one row of round buttons, 3D and 360, the button order (call 60 a); the Locate pin hidden under a full-screen medium (call 60 b).
- [x] 9. Editor rows: 3.3.4, 5.2, 1.3, each with its ▶; TODO lines deleted; the self-test's signature.
- [x] 10. Look: captures (Premium / Playful x light / dark; the Editor dark) in p51\shots.
- [x] 11. Tests: the new file (test12a: [3d] [rise] [360] [ontap] [locate]) + MUTATE; test11z's [ontap]; reruns; self-tests.
- [x] 12. Docs: EDITOR_INDEX v2.9.0, PROTOTYPE_STRUCTURE, README, merge plan "P5.1 done", this tracker.

The reds left and their reasons: p51\REDS.md; what is open: the final report (voice lines to render, the budget at 13 PROPOSED, the 8-button row scrolling).
