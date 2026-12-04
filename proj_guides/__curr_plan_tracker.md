# Plan tracker: Lab round L-dup -- Uma so versao de cada coisa (lab_src; no git)

- [x] 0 docs: README link 7JRP + one-Lab line + print rule; Handoff link; state_shots search types; test11j removes its temp copy
- [x] 0b ds-scenes dsInkMeasure: the worst pixel nearest the ink; test15l [measure] + MUTATE=measure
- [x] 1 search survives a redraw (find.js findHold/findRefocus, main.js mainDraw); test13l [redraw] + MUTATE=redraw
- [x] 2 search rows + defaults in find.js; one Search switch (findOn) for Main AR and Explore; EDITOR_INDEX ref row
- [x] 3 one Filters button (data-fdfilter), chips in both popups, More filters -> the sheet on both hosts
- [x] 4 corpusFind: one corpus matcher; one sample handle (agent.js applyProvider)
- [x] 5 Settings: panel insertion + taps in phone/settings.js (card gear left for V1b)
- [x] 6 top bar form screen: Explore, You, album, city heads
- [x] 7 wall.js dead fixed markers gone
- [x] walk prints (13 sheets + 3 reshoots); Feature tests (reds = HEAD reds, checked on a clean HEAD copy); report

# Plan tracker: Unity block T2 -- Limpeza dos testes 2 · EditMode de volta a ~6 min, CORE bem abaixo dos 15 (branch unity/m2-services; no git)

Stop order 1 -> 2 (top 10 first) -> 3 -> 4.

- [x] 1 measure: M3b part 3's full EditMode XML (scratchpad m3b3/TR_core_edit.xml, 691 s) ranked; cause = the scope bar's reflection walk per IMGUI event (74 ms, since M2a3 part 3's word cells)
- [x] 2 ScopedFields per-type field plans (Editor code: decision logged); 300-places instrument behind MEASURING; combo digest hashed as read; Places renders behind RENDERS + Settle until still; Live Locate / NavBar / Sections condition waits (UntilPlayShows)
- [ ] 2 left: Live Card + Story Editor frame waits, LiveSyncFieldMatrix load per case, combo test (Lab-parity contract)
- [x] gates: full EditMode A 413 s + B 460 s, 3058/0 each; PlayMode Core 93/0 183 s
- [x] 3 ScopeBar: AppStudyTests' session leak closed; the two asserts print the shared state; not reproduced (green in every full run)
- [x] 4 docs: unity-test-run §5, _Test_Suite_1 §3, _Test_Suite_4.md; _6.0 line on the 300-places measure

# Plan tracker: Unity block M3b part 3 -- Wall · O design fora da parede e os simbolos fora de Resources (branch unity/m2-services; no git)

Stop order 1 -> 3 -> (a) -> (b) -> CORE.

- [x] GATE: MCP, compile, before prints (16 Game view, m3b_p3before_*) + POI Editor (Badge, badges off)
- [x] 1 app_design -> record family app.design (AppShellRegistrations.Design); hosts read it by family; card.json default_mode moved key dropped
- [x] 3 symbols -> Content/Symbols (address living_room/symbols/icons), map -> Content/Tracking (GUIDs kept); markers 3 -> 4; LivingRoom re-saved
- [x] (a) marker labels + result rows follow AppWords.Changed; SearchSceneTests language test
- [x] (b) Badge Names Per Language drawn with badges off
- [x] walk: 16 after = before; Design accent edit printed; EN -> PT label printed; Editor badge print
- [x] feature PlayMode 36/0; CORE PlayMode 92/1 (painting name cells compared by reference: test fixed, 2/0 alone), EditMode 3053/2 (pinned defaults regenerated; ScopeBar order flake) -> 9/0 alone

# Plan tracker: Unity block M3b -- Wall · Os donos dos dados: design e linguas, simbolos fora de Resources, nomes em celulas (branch unity/m2-services; no git)

Stop order 0 -> 2 -> 4 -> 1 -> 3 -> 5. Versions today: wall 2, markers 2, place 2 (M2a5 bumps not done).

- [x] 0 GATE: MCP, compile, before prints (16 Game view: phone + tablet-L x Premium light + Playful dark x EN/PT x wall/card) + POI Editor Places
- [x] 2 langs: WallConfigData.langs (file key langs unchanged), CardSettings.langs gone, wall 2 -> 3 (WallLabKeysRenamed: tour_step -> step, standM -> stand_m), pair wall_v2_keys / wall_v3, LivingRoom wall.json re-saved (version only)
- [x] carried: in Play a stand-in's rotation is never the place's facing (ProcessMarkerTransformEdit playing)
- [x] 2 walk after = before (16 pairs, text identical; diffs = hero pan + marker pulse); full EditMode, 4 card PlayMode fixtures, CardSmoke green after fixes (card context took the trimmed copy's langs: fixed)
- [x] 4 (part 2) names in cells: POIData.name/summary + category/badge/outline label -> List<ScopeCell>; PlaceText/TaxonomyNames read the visitor's cell; place 2 -> 3, markers 2 -> 3 (PlainNamesToCells, label_by_language folded; *_resources_path kept: step 3 not in); pairs places_lamp/markers v2->v3; LivingRoom re-saved; V8 warning
- [ ] 1 app_design -> record family app.design: not started
- [ ] 3 symbols + map under Content/: not started
- [x] 5 (part 2) Name + Summary rows per wall language (summary at the bar's audience); Category/Badge/Outline Names Per Language write the label cells

# Plan tracker: Unity block M2bE part 3 -- AppShell · A entrada nova (fecho): a voz do Azu, o movimento, o tablet deitado, os testes de cena (branch unity/m2-services; no git)

Stop order 1 -> 5 -> 3 -> 4 -> 2 -> 6.

- [x] 1 Azu's voice: HelloVoice (pack line + question, words lit), importer LinesOf + HelloVoice.Keys, LivingRoom gd_pg_hello = the rendered Lisbon line, packs imported (8 lines)
- [x] 5 scene tests: mark, voice, child path, live push of Without the camera (new); OnChoose rewritten (one page); part 1 EditMode x6 + new x4 red on planted breaks
- [x] 3 tablet landscape: look preview card name only, Azu's question + ways in the foot (beside him), Playful band high, finding shade 0.55 (linear)
- [~] 4 walk: 208-shot matrix + text S/XL, PT, Fun, rows, guardian/assent/More opened; fixes (chip row, links wrap, live push Main); OPEN: privacy sheet + consent XL landscape text heights 0
- [x] 2 motion: consent parts staggered, ways from opposite sides, strips at 60 ms
- [x] 6 EditorPartRegistryTests pin M2bE (red until the index's builtBlocks)

# Plan tracker: Lab round L3h -- A entrada repensada (fecho) (no git)

- [x] 1 Reprints opened and fixed (look landscape preview, panel tablet-l foot, pointers under the panel, consent phone-l)
- [x] 2 Batch C printed (guardian, assent, More, study, visit_all) + child path addendum (kid sheet)
- [x] 3 test9l on the new order; changed checks red on planted breaks
- [x] 4 test10x green; render_index.py write a no-op, --check 0; counts 719 / 616
- [ ] 5 test11z [sound] fixed (L3g: consent after Start hands over); test11y [labels] offOv, test11z [ontap] still red
- [x] Addenda F18-F21 in test15q [fixes]; the pages layer never the entry ghost

# Plan tracker: Unity block M3a part 3 -- Wall · O estilo dos marcadores numa instancia, arrastar ao vivo, receitas por estilo nos dados (branch unity/m2-services; no git)

Brief: packet round part + M3_brief M3a step 3. Stop order 1 -> 2 -> 4 -> 3 -> 5.

- [x] 1 WallMarkerStyle: four statics -> instance tables, MarkerVisualSettings.Style, WallSession.MarkerStyle; readers moved; StaticState entries gone; tests rewritten; compiles
- [x] 2 On tap style recipes as data (theme style option own "onTapRecipe"); rule takes the map; asset saved by Unity; compiles
- [x] walk (phone portrait + tablet landscape x Premium light + Playful dark vs m3a2_walk)
- [x] feature: PlayMode 17 touched fixtures 135/0; EditMode via CORE
- [x] CORE (PlayMode 93/0; EditMode 3039, 4 red: 3 named L3g + TwoWalls test bug, fixed, 22/0)
- [ ] 4 Undo look (budget)
- [ ] 3 live rig drag (budget)
- [ ] 5 tap-flake repeats (budget)
