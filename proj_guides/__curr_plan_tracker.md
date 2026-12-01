# Plan tracker: Lab round L2 -- Services and the app shell · the M2 Lab list, plus the L1c hand-off (branch unity/m2-services, Lab paths + EditorIndex.json)

Brief: `__AI_worker.md` "And now: Lab round L2" + addenda 1 (heavy lock; On tap left as is) and 2 (page fits, Preview). GATE: build 0 red (29 s).

## 1 - L1c hand-off
- [x] Navigation bar: family nav (components/nav.js), two users' reference rows on 1.2.4; pixel parity (pointers, bars, tile identical)
- [x] Pointer kit component; world/pointing.js draws with it
- [x] Card kit component on Panel; the Tile on it; On tap's tag/summary left as is (addendum 1, R3 exploration)
## 2 - [x] offer waits while On tap is open (route-ambient)
## 3 - [x] 1.2.5 "Motion and cues"; 1.4 Cues help
## A2 - [x] page fits (no info blocks, panels fill, html.lab-fit); self-test on 1.2.6; Preview at the Editor's top (Unity / LAB groups); index 0.4 Preview
## 4 - L2 list
- [ ] a Mini player print (hand-off)
- [x] b system vs content table (SCREENS_MAP §8)
- [x] c classic/length: mapping documented (STATE_MAP), no rename (question)
- [x] d ui_words.csv (tools/words_csv.js, build check)
- [ ] e _4.12 refresh + bulk OK page (hand-off)
- [x] f index flips: none flippable (all 11 wait on the M2 page OK); counts corrected
- [x] g wall picker row (toolbar, index decided)
- [x] h 1.3 split + 1.9: already in index and Lab tree (verified)
- [ ] i-o hand-off
## 5 - [x] offer words (rt_ambient EN/PT, Fun/Expert, <= 14)
## Tests (Feature, under the lock)
- [x] test15m, test15k, test10x, test10y, test12z green; runtest8 -tabs app bad=0; test13d red (pre-existing: consent over the first pages); test10g path fixed (stale checks reported)

---

# Plan tracker: Unity block M2.0b -- Design system, the hand-off (beside L2; branch unity/m2-services; nothing staged)

Brief: `__AI_worker.md` "And now: Unity block M2.0b" + addendum (test-suite audit 3: Feature cap, CORE = Core PlayMode + full EditMode, CardGallery stays default look). GATE: MCP ok (6000.3.19f1, dark skin), compile clean, ctx.py ok.
Searches: --find UiMotion / "enter preset play", UiCueService / "ui cue sound", IHaptics / "haptic vibration", ItemListField / "item list drawer", RoughFrame / "rough frame wobble", TsMaskedImage / "masked image shader", BrightLightRule / SetSun, MotionService, PlayOneShot; grep ActionRegistry|Haptic|frameReceived|TransitionEndEvent (kit files only).
Data home: `Apps/<Wall>/Data/app/design.json` (plan §3 `app/`), record `AppDesignSettings` (Services/Runtime/Data -> TileStories.Data), WallConfigData.app_design: undo, Save, live push for free.
Budget stop: 1-4 first.

- [ ] 1 UiMotion (9 presets, pivot arg, exit_fade <-> Lab exit) + PlayMode test (ends at opacity 1; Reduced = 0.2 s fade)
- [ ] 2 UiCueService + UiCueRule + IHaptics (null port Editor/tests; Nice Vibrations adapter in AppShell); 6 wavs under Services; Sounds / Vibration switches
- [ ] 3 ActionRegistry at boot (AppShell) + ItemListField drawer
- [ ] 4 Drawers 1.2.1-1.2.5 (+ 1.3.1 view) on app/design.json: undo, live push; dark-skin capture
- [ ] 5 Remaining views + card parts + families test
- [ ] 6 TsMaskedImage + RoughFrame spike (frame cost)
- [ ] 7 Bright light: AR frame -> BrightLightRule -> ThemeController.SetSun
- [ ] 8 Prints: Choose + Settings phone landscape; gallery x 4 looks for new views
- [ ] Decided 3 (phone max width), 7 (Playful display weight)
- [ ] Tests: Feature per step; CORE end (Core PlayMode, then full EditMode)
