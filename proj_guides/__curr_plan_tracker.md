# Plan tracker: Lab round L2c -- Services and the app shell, L2's hand-off (branch unity/m2-services, Lab paths + EditorIndex.json 1.1 / 1.2.5 / 1.3.x / 1.4 / 1.5 rows)

Brief: `__AI_worker.md` "And now: Lab round L2c". GATE: build 0 red (41 s). Heavy lock shared with Unity T1.
Searches: grep actionDef|ACTION\[|itemList|MAIN_BAR|GD_BUTTONS|GD_BTN_WORD|NET_FEATURES|netForm|D.card.fb|audienceNow()===|lengthNow()===|render_index.
Decisions: one ACTION registry with scopes on every action; itemList gains a registry option (actions | sections); SECTION registry (host = scope: onboarding, settings, explore); Explore sections a cell per Audience; guidance button = action key + its words (btnWord); offline forms registry services/offline.js (early); D.card.fb -> D.app.cues (Unity UiCueSettings shape, camelCase); traits on D.app.audiences.* / D.app.times.*; render_index data keys checked by a static scan (node + acorn) of D/P paths.

- [x] 0 Addendum: the Plano tab (editor/plan-tab.js, build.py parses _6.0 §4.2 + §5)
- [x] A2 Addendum 2: On tap one model (12 recipes, W's looks merged, levels/places pick recipes)
- [x] A3 Addendum 3: the old On-tap rows retired/migrated in the index
- [x] 1 (i) Action bar: 7 app actions registered by their owners; D.app.main.buttons.items = ItemRefs; itemList on 1.3.4 (max 5, < 2 hides)
- [x] 2 (k) SECTION registry + itemList(registry) on Onboarding questions, Quick icons, Settings areas, Explore sections (per Audience)
- [x] 3 (j) Guidance buttons: show, hunt actions; GD_BUTTONS/GD_BTN_WORD gone; pick from registry (scope guide)
- [x] 4 (a) Mini player in the dock's Mini slot x 4 Looks; 1.3.4 row; prints
- [x] 5 (l) Offline forms registry + Without a network rows per form; screens; console scene
- [x] 6 (m) D.card.fb -> D.app.cues; 1.4 refers to 1.2.5; Settings Sounds / Vibration
- [x] 7 (n) Audience + depth traits on 1.1; readers; sample branches moved
- [x] 8 (e) _4.12 refresh + bulk OK page (PT-PT, prints)
- [x] 9 (o) render_index.py: every data key in D/P
- [x] 10 Fredoka l stem at 28/56/112 on ds_approve
- [~] 11 test13d: [wake]/[doors] stale (topic route door) fixed; [continue], [ambient], [marks] still red (hand-off)
- [x] Index rows, PROTOTYPE_STRUCTURE, tests/README, headers
- [ ] Tests (lock): new test15o + MUTATE; test15k, test10x, test10y, test13d, test11x, test11y, test9ja, test15i, runtest8 -tabs app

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
