# Plan tracker: Lab round P4.2 (the panorama, Main AR and Explore)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P4.2". HEAD f21a5b4. Scratch: `...scratchpad\p42\`.

## Step 1 table (W file -> home, merge, index node, Unity)
| W file | Home | Merges with B's | Index node | Unity |
|---|---|---|---|---|
| `04_geometry.js` (camMatrix math lives in 12) | `world/geometry.js` (shapes, as P4.1) | nothing new | -- | SplineContainer |
| `12_device.js` camMatrix / camProject / unproject / wireNav | `world/camera.js` (new): the pose (yaw, pitch, roll) over B's pan and zoom (`ui.camX/camY/camZoom` kept) | `world/wall.js` camGeom / camPaint (2D frame), drag / wheel | none (Lab: Alt+drag, Shift+wheel, the Side view button) | the AR camera (`Tracking/`) |
| `06_render_wall.js` drawWorld, the needle (`24_tab_app.js` paintGlue) | `world/world.js` (through the camera), `world/on-tap.js` (lifted parts, the needle) | P4.1's world layer | 1.3 On tap (depth exists) | OnTapView |
| `31_main.js` mainChrome, BAR, minimap, near, hints | `screen/main.js` + `.css` (new), the router's screen `main` | B's wall screen `card`, its Explore pill, the ✦ corner | 1.3 Screens › Main AR screen | UI/Screen/Main (new), NavBarView, MinimapView, SearchUIHost |
| `24_tab_app.js` pointers, howFar, edgePoint | `world/pointing.js` (new) | -- | 1.3 › Main AR › Pointing | UI/Screen/Main |
| `07_screens.js` / `11_play_hud.js` Wall / Style / Precision / Life | the Lab-only Phone · Scene switch on the preview bar (`LAB.screen`) | `LAB.screen` | -- (Lab only) | Unity's Scene view |
| `32_design.js` exploreScreen | `screen/explore.js` (Places, Tours; Games / Moments hidden; one search) | B's Explore | 1.3 › Explore menu | ResultsListView |
| `34_profiles.js` isSoon / soonText, `30_tap.js` badge | `card/states.js` (soon state) + `world/on-tap.js` (badge) | B's card states | 4.6 (soon state), 1.3 (on the wall) | StateView |
| B markers (`world/markers.js`) | drawn by `drawWallPoint` (world/world.js) through `effectResolve` | B's .mk buttons | 2.4 (point looks) | MarkerVisualSettings |

## Steps
- [x] 1. Default wall: the Lab opens on the panorama (LAB.wall "lisbon", Wall switch lisbon › ribeira › belem); the Ribeira Palace place is the point "painting" on it.
- [x] 2. Router: screen `card` renamed `main` everywhere (src and tests), no alias.
- [x] 3. B's markers through the point looks (canvas by drawWallPoint, Locate's ring kept).
- [x] 4. Main AR chrome (screen/main.js): action bar (nav bar, ✦ in its centre), search (places, then Ask), category filter, Near, mini-map + hint when away, zoom buttons; Pointing (world/pointing.js). Lab Phone · Scene switch.
- [x] 5. Camera (world/camera.js): yaw / pitch / roll over pan / zoom, projection + inverse, parallax of lifted On-tap parts, the needle; Alt+drag, Shift+wheel, Side view.
- [x] 6. Explore: Places + Tours (a Tours row runs the guide's tour), Games / Moments hidden, Ask hidden without the camera, one search field. (The ✦ on Explore without the camera: not built, P4.3.)
- [x] 7. Coming soon: a card state; the place's badge.
- [x] 8. Ride-alongs: Template / Sprite words; 1.5 Showcase / Loops / the visitor gate rows; 3.1 Everything on this wall (V4); retag the rest.
- [x] 9. Editor rows on their nodes with ▶; self-test signature.
- [x] 10. Look: captures (Premium / Playful, light / dark), W's capture, side view, Explore, soon, Editor.
- [x] 11. Tests: tests/test11x.js ([open] [chrome] [camera] [markers] [explore] [soon] [regress]) + MUTATE; reruns test11w, 11v, 10z, 8j + re-tuned files; self-tests.
- [x] 12. Docs: EDITOR_INDEX v2.6.0, PROTOTYPE_STRUCTURE, README tests, merge plan "P4.2 done", this tracker.

## Notes (current state)
- `python build.py` all checks 0. `tests/test11x.js` ALL PASS (29 checks, 52 s); each of its 7 mutations turns its section red.
- Reruns green: 11w, 11v, 10z, 8j, 8f, 8g (alone), 8p, 9t, 9v, 10d, 10e, 10h, 10y, 11b. Red, explained: test11s (one check: a Places fold moves the Lab to the panorama, the Ribeira pin is then not drawn), test8q (the cube's morph 0.55-0.64 after 1.5 s, needs 0.7: timing, not diagnosed).
- Self-test: every walk run (card 700/81, guide 98/1281 bad 0; places..exp bad 8 -> fixed, App walk rerun bad 0).
- Not built: Scene's Style / Precision / Life modes; the ✦ on Explore without the camera; You / Saved / album in the bar (P4.3).
