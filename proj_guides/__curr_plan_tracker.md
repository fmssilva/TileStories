# Plan tracker: Unity block M2a3 part 2 -- As palavras da interface: importador, ficheiros por dominio, servico de palavras (branch unity/m2-services; no git)

Brief: `_6.15_Foundation_Review/M2a3_brief.md` Part 2. Stop order 1 -> 2 -> 3 -> 4 (3 finished or reverted). Prints: `TileStories/TestEvidence/Editor/m2a3b_*`, `TileStories/TestEvidence/Card/m2a3b_*`.

- [ ] GATE (MCP, compile, captures; before prints of 8.3 and the Aa panel EN / PT)
- [ ] 1 The importer, run: split script, seed (Card 28, WallTime 5), WordImportMenu, WordFileSet + Words.asset, 15 files
- [ ] 2 The word service: WordTable, AppWords, AppWordsHost, words 1 -> 2 (List<WordEntry>), LivingRoom's five words, WordCoverageRule
- [ ] 3 The readers move: CardStrings on the table, CardContextBuilder, hosts, tour, time control, voice packs, fonts, 8.3 Texts check; tables deleted
- [ ] 4 No fallback: the proof and the list
- [ ] CORE: PlayMode Core + full EditMode

# Plan tracker: Unity block M2a3 part 1 -- O que falta do perfil, versoes por familia, a lingua do visitante (branch unity/m2-services; no git)

Brief: `_6.15_Foundation_Review/M2a3_brief.md` Part 1. Stop order 0 -> 6 (5 and 6 finished or reverted). Prints: `TileStories/TestEvidence/Editor/m2a3a_*`, `TileStories/TestEvidence/Card/m2a3a_*`.

- [x] 0 GATE (MCP, compile, captures, before prints) + index edit 1 (retags); `--check` 0
- [x] 1 [Scoped(kind)] on the Data cell fields; ScopedFields (declarations + the bar's generic provider); guard
- [x] 2 What shows: BlockInstanceData.tags, BlockStackBuilder visitor filter, PoiCardHost rebind, TourStepVoice audience
- [x] 3 A version per family (WallRegistrations.VersionOf, steps per family, MigrationContext, wall.json read first)
- [x] 4 Kit words part placed (5 rules, WordFile, WallLanguages + initializer, WordOwners, WordImportShell, 2 fixtures); TourLineRule on WordCellRule
- [x] 5 card_settings.langs (WallLanguages), wall 1 -> 2, WallLanguageRule, LanguageNames, the swap
- [x] 6 ProfileService.Language (one resolve), device language, AppProfileHost.UseLanguages/UseWall; preview_language and CardLanguageRule gone
- [x] CORE: PlayMode Core 88/88 + full EditMode (3 reds fixed, rerun green)

# Plan tracker: Unity block M2a2 -- Services, perfil e barra de ambito (branch unity/m2-services; no git)

Brief: `_6.15_Foundation_Review/M2a2_brief.md`. Stop order 0 -> 1 -> 2 -> 3 -> 4 -> 5 -> 8 -> 9 -> 7 -> 6. Prints: `TileStories/TestEvidence/Editor/m2a2_*`.

- [x] GATE: MCP, compile, ctx.py, Game view + POI Editor captures, before prints (0.2, 1.1, 1.3.3)
- [x] Index edits 1-2 (retag 0.2 / 1.1 to M2a2, words rows M2a3; 1.3.3 set:help rows hoisted); `--check` 0
- [x] 0 Carried over: 1.3.3 What the app remembers draws; Forget = AppStudy.NewVisitor (3 tests); `search use` scene test
- [x] 1 Kit part 1 rest placed (+ the kit's final UnpromptedRule, OfferPaceRule deleted: coordinator's addendum)
- [x] 2 `app/profiles.json` family (AppShellRegistrations), trait records, framework defaults
- [x] 3 ProfileService, IDeviceAppearance, AppProfile, AppProfileHost (style, text step, motion on the theme)
- [x] 4 The card reads the profile (language, mode, Reduce motion); the mode's own field `app_design.theme.mode` (card.json's `default_mode` read by the file map, written only in app/design.json)
- [x] 5 Adaptive Off, `profile change`, the session start's audience / depth / style
- [x] 8 Scope bar (`PoiEditor/Editor/Scope/ScopeBar.cs`; counts the theme's knobs until [Scoped])
- [x] 9 1.1 Profiles from rows (list drawer, `*` fields, `Services/Editor/Profile/ProfileRows.cs`, live applier)
- [ ] 7 [Scoped] (not started: M2a3's first step) - [ ] 6 What shows: block tags, the stack's filter, the tour's audience (not started: M2a3)
- [x] 10 Close: index edits 3-6 (builtBlocks += M2a2; indexParts += ap:defaults, s8look, ap:time; ap:prof and tools:scope are hand drawers)
- [x] CORE: PlayMode Core + full EditMode (results in the report)

# Plan tracker: Lab round L2f -- Entrada e formatos, passeio visual (branch unity/m2-services; Lab paths only; no git)

Brief: `__AI_worker.md` "And now: Lab round L2f" + the developer's addendum (backdrop picture on the emptier screens, loaders per style with frames, a video or 3D on an entry screen). Heavy lock for every build, test, print. Order: implement -> build -> visual walk -> tests.
Prints: `_4.2_TileStories_Lab/design_review/l2f/`; OK page `design_review/l2f_ok.html`.

- [x] GATE build 0 (34 s)
- [x] 1 Entry flow: Start (band of the page's ground per mode, Playful's hills, type per format, landscape split), consent as a page (4 short lines, guardian, assent, privacy), the entry's backdrop on every entry page, Hello with the live 3D Azu, Choose (foot pinned), camera pages, loaders (Playful hop), motion frames
- [~] 2 Shell: printed and judged in the 4 formats; hit areas of the small controls grown in the component layer; open items named in the report (the guide's button and Azu over content, the offer's inverse box in light mode, the place chips under a landscape phone's rail)
- [~] 3 Editor rows: App > 1.7 gains Who may say yes alone (two rows); Editor captures and row prints (tools/review/editor_shots.py); no row found needless
- [~] 4 L2e reds: words_csv.js Domain column done; test13d / test9l / test10v: run, results in the report
- [x] Tests: test15q 33/33 (+ MUTATE red on [entry]); test13d, test9l, test10v, test10e, runtest8 -tabs app: results in the report
- [x] Docs: PROTOTYPE_STRUCTURE, SCREENS_MAP, tests/README; l2f_ok.html (PT-PT)

---

# Plan tracker: Unity block F0b2 -- The rest of 1.2 on rows, scope chip, generated shown (branch unity/m2-services; no git)

Brief: `__AI_worker.md` "And now: Unity block F0b2" + the Architect's GO (decisions A B C, 2a-2f, rule extension accepted). Index writes under the heavy lock, re-read first.

- [x] 1 1.2.3 + 1.2.4 on rows (DesignRows drawers fonts/ui-icons/surfaces/components; indexParts += ap:fonts ap:icons ap:surf ap:comp; hand parts + _show* + literals deleted; mustBind block-aware in EditorRowBinding + render_index; DrawLinkField (i) fix)
- [x] 2 Node scope (Node.Scope + Shown read; chip on titles and dimmed lines; probe (title, chip))
- [x] 3 shown generated (render_index.py derive + --check + counts.shown; EditorShownRule in C#; Outline.IsBuilt merged; parity test)
- [x] Docs (_6.1 README, EDITOR_INDEX.md regenerated, headers, ctx --check), after captures, one CORE
