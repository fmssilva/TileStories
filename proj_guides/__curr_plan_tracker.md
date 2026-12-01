# Plan tracker: Lab round L2b -- Wall · the On-tap composer (branch unity/m2-services, Lab paths + EditorIndex.json 1.3.5 / 1.2.5 / M2 rows)

Brief: `__AI_worker.md` "And now: Lab round L2b". GATE: build 0 red. Searches: --find "on tap compose" / "recipe", "idle bob sway" / "loop slot", "frame guard" / "frame budget"; grep TAP_|tapPaint|effectPolicy|placement|onTap.line.
Decisions: the composer draws the Immersive card look's float (the default pick); W's other looks stay; D.app.onTap.line/.picture/.primary/.placement migrate into parts (Line, Picture, Button look, Facing); override = design cell "recipe" | an option.

- [x] 1 world/on-tap-compose.js: 12 part registries (Def: key, name, unity, needs, cost, fallback), 9 recipes, resolver (order, needs, fallback, named warnings), design cells, TAP_DECL (hinge 30, line 3 + 2, ring 24, joint 9)
- [x] 2 Drawing (on-tap.js|css): bodies, pictures, buttons place + look, layers, lines (route, x-ray, ring, joint), marker mode (world.js hook), sub-buttons, facing + hinge, entrances, idle (effects kind idle, hit area at rest, hold 1 s, loop slot), tokens (core/theme.js)
- [x] 3 Editor 1.3.5: Recipe row, Compose foldout (12 rows, dot + Back to the recipe, warnings), passive declarations; Places › a place's Marker with a model; frame guard rows on 1.2.5
- [x] 4 Console: ontap_recipes, ontap_matrix, ontap_turn, ds_frameguard
- [x] 5 Prints R3_ontap/prints/lab/: recipes x 4 looks at 0/45, sunlit, Media open per sub mode
- [x] 6 L2 items: test13d consent; test10g retired; tag + docked summary on the kit Card; dark surface-2 linear-light check
- [x] 7 M2 rows decided + Vibration row (EditorIndex.json); 1.3.5 rows; render_index --check
- [x] 8 Tests (lock): test15n new + MUTATE; test15j, test15k, test10x, test10y, runtest8 -tabs app
- [x] 9 Docs: PROTOTYPE_STRUCTURE rows, tests/README, headers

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
