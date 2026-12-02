# Plan tracker: Lab round L3b -- On tap, the developer's review (branch unity/m2-services; Lab paths + EditorIndex.json node 2.7 rows; no git)

Brief: `__AI_worker.md` "And now: Lab round L3b" + the Architect's GO. GATE: build 0 (49 s). Heavy lock (shared with a Unity worker) for every test run and index write.
Answers: Q1 Body colour part (look's + 5 roles; greyed where roles look alike); Q2 only Sheet docks + search summary card + "no room at all" (named); Q3 wide pan while On tap open + Preview "Aim off the wall" Lab toggle (off by default, labStore); Q4 delete --ts-depth-panel; Q5 + test15l [contrast] (overrun accepted); Q6 kit `open` state + test10v once; Q7 itemList o.words:"inline" + o.nest general, 2.7 first user.
Extra: impossible = greyed with reason; possible-but-poor stays pickable. Float slide eased (motion preset duration), line re-routes instantly.

- [x] 1 Body first; needs on dependents; uses; greyed options; Body/Recipe cascade named; selftest skips disabled
- [x] 2 Turn: persistent spot, clamp into band, eased slide; no slim, dock only Sheet/find/no room
- [x] 3 Bunch: main string to the balloon's tie, ties on it, compact seeded minis
- [x] 5 Picture cover fit + Picture piece
- [x] 6 Marker show by default + selected state
- [x] 10 Premium = Fan-out redone (bleed soft scrim from pixels, discs fit the plate, pencil, around)
- [x] 11 Editor 2.7: no Aa bar; inline labels; Media sub-list inside the Media item; index rows (lock)
- [x] 4 Body colour part; minis role colours
- [x] 7 Every Line x body draws or greyed
- [x] 8 Kit `open` state (button, iconButton, chip) + On tap minis
- [x] 9 Lift part (flat, lifted, layered) + screen-space line; delete --ts-depth-panel
- [x] 12 Off-wall pan (On tap open + Preview toggle), pointer, Preview hint
- [x] 13 Idle/entrance re-check
- [x] Prints lab2/ + design_review/l3b_ok.html (PT-PT)
- [x] Tests: test15n(+2) incl. MUTATE twins, test15k, test15l, test15j, test11x, test10x, test10y, test10v, runtest8 -tabs global
- [x] Docs: PROTOTYPE_STRUCTURE, headers, tests/README, 2.7 rows + render_index --check, _6.9 PORT_MAP

---

# Plan tracker: Unity block M2.0b -- Design system, the hand-off (beside L2; branch unity/m2-services; nothing staged)

Brief: `__AI_worker.md` "And now: Unity block M2.0b" + addendum (test-suite audit 3: Feature cap, CORE = Core PlayMode + full EditMode, CardGallery stays default look). GATE: MCP ok (6000.3.19f1, dark skin), compile clean, ctx.py ok.
Searches: --find UiMotion / "enter preset play", UiCueService / "ui cue sound", IHaptics / "haptic vibration", ItemListField / "item list drawer", RoughFrame / "rough frame wobble", TsMaskedImage / "masked image shader", BrightLightRule / SetSun, MotionService, PlayOneShot; grep ActionRegistry|Haptic|frameReceived|TransitionEndEvent (kit files only).
Data home: `Apps/<Wall>/Data/app/design.json` (plan §3 `app/`), record `AppDesignSettings` (Services/Runtime/Data -> TileStories.Data), WallConfigData.app_design: undo, Save, live push for free.
Budget stop: 1-4 first.

- [x] 1 UiMotion (9 presets, pivot arg, exit_fade <-> Lab exit) + PlayMode UiMotionTests
- [x] 2 UiCueService + UiCueRule + IHaptics (NullHaptics Editor/tests; NiceVibrationsHaptics in AppShell; NV 4.1.2 in Plugins); 6 wavs; Sounds / Vibration switches; kit press = Tap
- [x] 3 AppActions (boot registry, CardActions) + ItemListField drawer + ItemListEdits
- [x] 4 Drawers 1.2.1-1.2.5 + 1.3.1 on app/design.json (undo, live push via LivePlayModeDesignApplier); dark-skin captures
- [ ] 5 Remaining views + card parts + families test (hand-off)
- [~] 6 RoughFrame spike (TsRoughFrame, 0.35 ms median rebuild); TsMaskedImage Shader Graph handed off
- [x] 7 Bright light: AR frame -> BrightLightRule -> ThemeController.SetSun (BrightLightReader, Play Mode only)
- [ ] 8 Prints (hand-off)
- [~] Decided 3 (560 pt, no frame yet: hand-off), 7 (checked, not fixed: hand-off)
- [ ] Tests: Feature (waiting > 3 GB free); CORE end
