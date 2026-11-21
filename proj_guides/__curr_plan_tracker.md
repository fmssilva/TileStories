# Plan tracker: Lab round P4.3 (Start, Onboarding, Settings and You, the album)

Brief: `proj_guides/__AI_worker.md`, "And now: Lab round -- merge P4.3". HEAD 991a0be. Scratch: `...scratchpad\p43\`.

## Step 1 table (W file -> home, merge, index node, Unity)
| W file | Home | Merges with B's | Index node | Unity |
|---|---|---|---|---|
| `32_design.js` startScreen (`07_screens.js` draw's app step) | `screen/start.js` (new), screen `start` | none (B starts at Hello) | 1.3 Screens › Start | UI/Screen/Onboarding |
| `34_profiles.js` onboardingScreen, lookSample, audienceExample | the First pages' **Choose** page (`guidance/catalog.js` item `pg_choose`, painted by `screen/choose.js`, new) | B's First pages (Hello, the camera, the wall) and Who's exploring (`pg_aud` becomes Choose; with one question it is that question's screen, `onbShow`) | 1.3 › Onboarding (Choose's questions, layout); 7.4 First pages (the sequence, by reference) | UI/Screen/Onboarding |
| `36_kids_flows.js` decorateOnboarding, hello | Choose's Playful head (Azu's still) | Hello's 3D Azu | 1.3 › Onboarding | Rive / Animator states |
| `34_profiles.js` settingsScreen | `phone/settings.js` (rewritten: Your visit, Look and reading, On the wall, Sound and motion, The guide, Help and about) | B's Settings overlay + Settings › The guide (slot) | 1.3 › Settings and You | CardVisitorSettingsView → UI/Screen/Settings |
| `34_profiles.js` youScreen | `screen/you.js` (new), screen `you` | none | 1.3 › Settings and You | UI/Screen/Gamification |
| `36_kids_flows.js` KF.SETS, album, celebrate, entry; `35_kids_kit.js` (tile art) | `screen/album.js` (new), screen `album`; the sticker toast | B's Collect block (`card/blocks.js`) shows the same collection | 1.3 › Album | UI/Screen/Gamification |
| `31_main.js` BAR (you) | `screen/main.js` MAIN_BAR.you | P4.2's bar | 1.3 › Main AR › Action bar | NavBarView |
| Unity `DisplacementSettings` | `world/labels.js` (new, pure layout) + rows in `editor/app-screens.js` (drawn in Marker Config's `g:9`) | P4.2's label drawing (`world/world.js`) | 2.5 › Displacement | MarkerOverlapResolver |

## Steps
- [x] 1. Call 55 a: the bar Explore · ✦ · You; search placeholder "Search or ask".
- [x] 2. Call 55 b: label displacement (`D.wall.displacement`, Unity's fields), labels inside the screen; 2.5 rows.
- [x] 3. Call 55 c: Explore lists every place, Coming soon badge; the ✦ on Explore without the camera.
- [x] 4. Call 55 d: the preview bar docked outside the phone (tests' selectors follow).
- [x] 5. Settings (W's areas + The guide) and You (screen `you`), Save on On tap -> P.favourites -> Saved.
- [x] 6. The album (screen `album`, D.app.album, P.found on card open, sticker, Collect).
- [x] 7. Start (screen `start`) and Onboarding (Choose page, one page / one question per page), answers -> P.profile.
- [x] 8. Ride-alongs: Places list retitled to the panorama; test11s setWall("ribeira").
- [x] 9. Editor rows on their nodes, ▶ demos, self-test signature; TODO lines removed in tree.js.
- [x] 10. Look: captures in the scratch folder.
- [x] 11. Tests: tests/test11y.js + MUTATE; reruns; self-tests.
- [x] 12. Docs: EDITOR_INDEX v2.7.0, PROTOTYPE_STRUCTURE, README, merge plan "P4.3 done", this tracker.

## Notes (current state)
- Build green (all checks 0, effects 12 of 12).
- test11y ALL PASS (about 100 s); each mutation (start, onboard, you, album, labels, explore, regress) turns its section red.
- Reruns green: test11x, 11w, 11s, 10z, 8j, 9l, 10d, 10e, 11h, 10y, 8v. test9s: 1 red, [inside] 04 gbtn-menu-wall (the ✦ menu 4 px past the right edge on the Ribeira wall), red at HEAD too.
- Self-test, every walk: ok=3696 behaviour=2414 bad=3 (17.6 min); the 3 fixed (Show Start and the sticker are behaviour; the Who Gives Way sample), then -tabs app,global bad=0.
- Captures: scratchpad p43/shots1-4 (phone), shots3 (Editor).
