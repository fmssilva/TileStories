# Plan tracker: Unity block M2bE part 2 -- AppShell · A entrada nova: o painel da câmara, as duas páginas, a voz, o movimento, a volta visual (branch unity/m2-services; no git)

Stop order 1 -> 2 -> 5 -> 3 -> 4 -> 6.

- [x] 1 camera panel over the wall (EntryPageView kind panel, Camera.uss four formats), no-camera mark in the notices dock (NoCameraMarkView, AppFlowRule.NoCamMark), Finding -> Found scan frame at ar.start (ScanFrameView); CameraPanelUp for M2b4
- [x] 2 look + visit pages (Mode / Text / Lang segmented, EntryPreview live preview, onb_look_t/_l, onb_lang_l named); DrawnQuestions interim removed
- [x] 5 real-frame walk: start, consent, guardian, assent, more, look, visit, azu, panel, refused, nocam, finding, found x 4 looks x 4 formats (TestEvidence/AppShell/m2be2, M2bE2_*_sheet.jpg); fixes: panel height (no min-height floor), phone-l foot, {name}
- [ ] 3 Azu's voice (budget): bridge named (VoicePackImporter.LinesOf + a HelloVoice over VoicePackLoader/TourStepPlayer)
- [ ] 4 motion beyond part 1's staggered entrances (budget)
- [~] 6 feature tests: EditMode entry fixtures run; PlayMode scene tests not rewritten (budget)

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
