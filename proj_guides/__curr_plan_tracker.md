# Plan tracker: Lab round L2d -- Editor index made true before F0b (branch unity/m2-services; Lab paths + EditorIndex.json; no git)

Brief: `__AI_worker.md` "And now: Lab round L2d" + the Architect's GO (order: 7, 1, 2, 3, 5, 8, 9, 4-without-to-ids; HOLD `to` as ids + tab 9 in the index until "Unity CORE done"). GATE: render_index --check 0, build 0 (46 s). Heavy lock for every index write and test run.
Answers: Q1 -tabs publish; Q2 ids (held); Q3 scope check skips view/passive/action, P on app, ui/LAB/history editor; Q4 no walk after 2, test10x+10y instead; Q5 20 rows; Q6 every decided editable M2 row, 0.4 LAB rows exempt; Q7 M2a/M2c in legend; Q8 rows + dimmed lines now; Q9 battery saver later; Q10 index `effect` = the one exemption list. PT words: tu.

- [x] 7 Save slices (core/slices.js) + forgetVisitor + Settings New visitor + build check + scene forget + test15p; index rows on 1.3.3 (lock)
- [x] 1 Schema: node scope, row kinds/fields, moved ids, retiredNumbers; render_index checks; README; planted faults
- [x] 2 Moves (lock): 1.3.5->2.7, 2.6->1.3.7, tab 0 order, Stories words, Tokens DEV row, 3.1.1 Languages; Lab tree + sweep; test15n, test10x, test10y
- [x] 3 Cues -> 1.4, Performance -> 1.5 (lock); Lab 1.4/1.2.5/1.5; test15o [cues]
- [x] 5 The 22 keys + root -> file table
- [x] 8 M2 rows' fields (subagent draft, verified)
- [x] 9 The two one-record shapes
- [x] 4 Refs, leaks, marks, names, blocks, effect marks (to-as-ids HELD); self-test reads effect; runtest8 -tabs app,global
- [x] HELD (after "Unity CORE done"): to-as-ids script; step 6 tab 9 + New wall in the index; -tabs publish
- [x] Docs: _6.1 README, EDITOR_INDEX.md, PROTOTYPE_STRUCTURE, SCREENS_MAP, STATE_MAP, tests/README, headers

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
