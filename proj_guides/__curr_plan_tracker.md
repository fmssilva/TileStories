# Plan tracker: Unity block M3a part 2 -- Wall · Fechar as mudancas puras: o vermelho do Show on Wall, os testes, CORE (branch unity/m2-services; no git)

Brief: packet round part (part 1's hand-off wins). Step 3 WallMarkerStyle: its own part later.

- [x] 1 The red: the shared wall's reset left the search query (AtFull); the copy-branch reload had hidden it. Reset clears query + filters; SceneLeakGuard reads `search`; planted red seen; PoiCardSceneTests green twice in order
- [x] 2 EditMode half + live places (planted reds seen: places x2, surface guard); kit guard fixes (categories, [Scoped]); NoProfileLiterals red = question
- [x] 3 LivingRoom Save in the POI Editor: 0 files written, Data/ byte-identical
- [x] 5 CORE: PlayMode Core 93/0 (2.7 min); full EditMode 3038, 5 red named (3 index rows of baa97f6, NoProfileLiterals question, ScopeBarTests order-only) (10.8 min)
- [x] 4 Walk: 4 looks/formats + selection as before; live Undo frames: a neighbour stands full + labels overlap (open, dev-only path)
- [ ] 6 Tap-flake repeats: not run (budget)

# Plan tracker: Unity block M2a4 part 2 -- Os pacotes, o nivel do aparelho e as linhas de 1.5, 5.5 e Downloads (+ M2a6 part 1 step 5, the offer) (branch unity/m2-services; no git)

Brief: `_6.15_Foundation_Review/M2a4_brief.md` head + part 2; `M2a6_brief.md` part 1 step 5.

- [x] 0 Gate captures; index edits (the Architect's item 2 not done: done here) + binds; Downloads row out of the areas list; render `--check` 0
- [x] 1 Kit placed: PackRule, DeviceTierRule (first block), DeviceTierRecords; ServicesPackTests (3), LabPacksFixture, ServicesDeviceTierRuleTests
- [x] 2 PackService + sources + free space + AppPacks + AppPacksHost (code)
- [x] 3 DownloadsView + Packs.uss + ServicesUiRegistrations section + dev panel Packs + gallery page (code)
- [x] 4 AppDevice + AppDeviceHost + StudySampler thermal + dev panel Device (code); enableFrameTimingStats on
- [x] 5 DeviceRows; policy live push of packs (code)
- [x] M2a6 5 PackOfferView in the dock (code)
- [x] compile, walk (Editor 880/620; offer 4 looks x 4 formats; states; gallery Downloads 4 looks x 5 formats; dev panel), feature runs, planted breaks seen red
- [x] CORE: PlayMode Core 92/92 (2.5 min), full EditMode 2912/0 failed (5.6 min, after a rerun: the first had a ScopeBarTests flake in front + 2 guards fixed)

# Plan tracker: Unity block M2a4 part 1 -- A rede, as formas sem rede, a caixa de saida, o ficheiro de politica e os registos (branch unity/m2-services; no git)

Brief: `_6.15_Foundation_Review/M2a4_brief.md` head + part 1. CORE green 2026-12-03 11:20 (PlayMode Core 91, EditMode 2873).

- [x] 0 Gate captures (before: 1.5 at 880 + 620, Game view, dev panel from the night FULL's print); index edits 1-3 (+ the retag the Architect had not done); render `--check` 0
- [x] 1 Kit placed: NetworkRule, OfflineFormRegistry, OutboxRule, VisitClockRule, DeviceStateRecords, ServicesPolicy (+ PolicySettings); ServicesNetworkTests
- [x] 2 `app/policy.json` family (AppShellRegistrations.Policy), AppPolicyHost, LivePlayModePolicyApplier
- [x] 3 NetworkService + AppNetwork + AppNetworkHost; dev panel > Network
- [x] 4 Offline forms registered by five owners, AppOfflineForms
- [x] 5 OutboxStore (`<root>/outbox/outbox.json`), IOutboxSender
- [x] 6 VisitClock + AppVisit + AppVisitHost (hand-over, New visitor, 30 min away)
- [x] 7 TsLog, DevLog forwards, dev panel > Logs, RawDebugLogRatchetTests (27 files, 50 lines)
- [x] 8 1.5 > Without a network from rows; NetworkRows

# Plan tracker: Unity block M2b2 -- AppShell: consentimento e Ola (branch unity/m2-services; no git) -- STOPPED on budget, handed off

Brief: `_6.15_Foundation_Review/M2b_brief.md` "And now: Unity block M2b2" + the coordinator's step 0 (words). Parked files: `TileStories/TestEvidence/AppShell/M2b2_handoff/` (git-ignored).

- [x] 0a Lab words imported from the committed CSV (1828 words; 5 new, 38 changed, 7 new orphans kept); word tests green
- [x] 0b Wall words: `WallWordImportMenu` + `WallWordImportTests`; LivingRoom `words/card.json` holds the 7 wall words of `wall_words.csv`
- [ ] 0c Start printed again (4 looks, phone portrait, EN + PT): not done
- [ ] 1 The first pages' frame (`EntryPageView`): drafted, parked (never compiled); entry tokens patch and veil sprites parked
- [ ] 2 The consent's page  - [ ] 3 Hello  - [ ] 4 The flow, wired  - [ ] 5 The gallery's pages, close

# Plan tracker: Unity block M2b1 parte 2 -- AppShell: fechar o Start (branch unity/m2-services; no git)

Brief: the part 2 hand-off (tasks 1-6) + `_6.15_Foundation_Review/M2b_brief.md` "And now: Unity block M2b1". Stop order 6 -> 4 -> 5 (never 1-3). Prints: `TileStories/TestEvidence/AppShell/M2b1b_*`.

- [x] 1 Index step 0 (M2b1..M2b8 in render_index.py; ap:start, its rows, the Formats row retagged M2b1); render + --check 0; the three index fixtures 18/18
- [x] 2 Start -> the wall fades (the words leave, the picture and the ground clear; Calm / Reduce Motion at once); frames M2b1b_exit_lab_vs_unity.jpg
- [x] 3 1.3.2 > Start rows by field (+ Picture, Unity-only), the live applier (AppLaunchHost.UseSettings), builtBlocks += M2b1, indexParts += ap:start; M2b1b_rows_walk.jpg
- [x] 4 Loaders per style (tiles: Premium breathes, Playful hops; spinner; skeleton); M2b1b_loadingf_frames.jpg
- [x] 5 Owed prints and proofs (later launch, text XL, 800 x 1280, entrance, Reduce Motion, the wall at four formats, the card, contrast >= 6.9, planted reds, TestResults.xml); found and fixed: the dark ramp's contrast, the name broken at XL, the picture that never drifted, the hill's line at the foot, the draft picture's dark border
- [x] 6 Docs (DOMAIN_TEMPLATE, header lines, notes.tsv)
- [x] CORE: PlayMode Core 90/90 + full EditMode 2816 passed, 3 ignored, 0 failed

# Plan tracker: Unity block M2b1 -- AppShell: formatos, router e Start (branch unity/m2-services; no git)

Brief: `_6.15_Foundation_Review/M2b_brief.md` "And now: Unity block M2b1". Stop order 1 -> 2 -> 3 -> 4 -> 5 -> 7 -> 6. Prints: `TileStories/TestEvidence/AppShell/M2b1_*`.

- [ ] 0 Index: NOT applied (the lock was busy at the close): M2b1..M2b8 in render_index.py; ap:start, its rows and the Formats row retagged M2b1 (script ready: scratchpad m2b1/index0.py)
- [x] GATE: the wall before at the four frames (M2b1_before_sheet.jpg); the POI Editor's 1.3.2 capture not taken
- [x] 1 K4 placed (rules, registries, records, 4 kit fixtures)
- [x] 2 Panel in dp, the format on the root (ThemeAsset formats, the sheet's format rules, SetFormat, AppFormatHost, auto-rotation)
- [x] 3 Registries, router, the screens' host (AppScreens, AppRouter, ScreenRouter port, AppScreensHost; the card's stop to the router)
- [x] 4 app/screens.json; the launch (AppLaunchHost, AppLaunch.Preset, the guidance slice's launch keys)
- [x] 5 Start, the backdrop, the hills (walk: 16 + 16 prints against l2f/start.jpg); open: Start -> wall is a cut, the Playful loader, text XL and the pilot tablet prints
- [ ] 6 1.3.2 > Start rows by field + the live push (hand-off: M2b2's step 0); builtBlocks / indexParts wait for it
- [ ] 7 Docs (DOMAIN_TEMPLATE, the kit files' header lines)
- [x] CORE

# Plan tracker: Unity block M2a3 part 2 -- As palavras da interface: importador, ficheiros por dominio, servico de palavras (branch unity/m2-services; no git)

Brief: `_6.15_Foundation_Review/M2a3_brief.md` Part 2. Stop order 1 -> 2 -> 3 -> 4 (3 finished or reverted). Prints: `TileStories/TestEvidence/Editor/m2a3b_*`, `TileStories/TestEvidence/Card/m2a3b_*`.

- [x] GATE (MCP, compile, captures; before prints of 8.3 and the Aa panel EN / PT)
- [x] 1 The importer, run: split script, seed (Card 28, WallTime 5), WordImportMenu, WordFileSet + Words.asset, 15 files
- [x] 2 The word service: WordTable, AppWords, AppWordsHost, words 1 -> 2 (List<WordEntry>), LivingRoom's five words, WordCoverageRule
- [x] 3 The readers move: CardStrings on the table, CardContextBuilder, hosts, tour, time control, voice packs, fonts, 8.3 Texts check; tables deleted
- [x] 4 No fallback: the proof and the list
- [x] CORE: PlayMode Core 88/88 + full EditMode 2790 passed, 3 ignored, 0 failed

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

# Plan tracker: Lab round L3d -- Da entrada a parede, o resto do caminho (branch unity/m2-services; Lab paths only; no git)

Brief: `__AI_worker.md` "And now: Lab round L3d". Prints: `_4.2_TileStories_Lab/design_review/l3d/`; OK page `design_review/l3d_ok.html`. Budget stop order 8 -> 7 -> 6.

- [x] GATE build 0
- [x] 1 Words: PT in tu (entry, Choose, You, Settings, main, camera); the wall's own words (`D.wall.words`, `wall_words.csv`) over the framework's (no city); the style's words became the audience's cells
- [x] 2 The rest of the entry: guardian / assent / study / More printed and fixed (buttons never cut, foot pinned, tablet type factor, More as three short groups), Hello and the camera page centred in a landscape, each Choose pick pressed, staggered entrances, the wall's arrival
- [x] 3 The camera page's demo (a 16:9 viewfinder over the wall's band, three of the wall's markers, one's name opening)
- [x] 4 The guide's place (bar's middle on the wall; the sheet's foot after Close on the card, Azu yields; Explore's head), the card's foot band the sheet's width, pointers clear of the rail and the cut-out, Explore's Turn on the camera row
- [x] 5 Offers on the app's panel surface (the pack offer), stepping away over Explore; classes printed
- [ ] 6 On tap in a landscape phone (not started: budget)
- [ ] 7 Tablet type scale app-wide (not started: budget; the entry and the consent step with --ts-fmt-type)
- [ ] 8 Old reds and kit findings (not started: budget; test9l's Hello line updated to tu)
- [~] Tests: test15q [path] added (+ MUTATE); the plan's files run as the lock allows: results in the report

# Plan tracker: Lab round L3e -- Fechar o caminho (branch unity/m2-services; Lab paths only; no git)

Brief: `__AI_worker.md` "And now: Lab round L3e". Prints: `_4.2_TileStories_Lab/design_review/l3e/`. Stopped early (budget decision); hand-off in the worker's report.

- [x] GATE build 0
- [x] 1 test15q [path] pack offer: the check was wrong (the [unprompted] dock check shows pack.offer first: "once a visit"); the test starts a new visit; MUTATE no longer aborts at the camera row; a pointer mutation added; the pack offer's PT line in tu
- [ ] 2 L3d's unopened prints: reprinted to `design_review/l3e/` (a_*, f_*, classes), NOT opened or judged
- [ ] 3 On tap in a landscape phone: baseline prints only (tap_land_a, tap_xl_a, tap_port_a, tap_tab_a), no code
- [ ] 4 The wall welcome's question: baseline print only (doors_a), no code
- [ ] 5 Tablet type scale - [ ] 6 Editor rows + index - [ ] 7 Old reds - [ ] 8 Kit findings (none started)

# Plan tracker: Lab round L3e continuation -- Fechar o caminho (worker 2, from step 2; Lab paths only; no git)

- [x] 2 Unopened prints judged (a_*, f_*, a_offer_l good; classes reprinted one at a time: classes_b); pack offer steps aside while On tap is open and offline
- [x] 3 On tap in phone landscape: tapBand (landscape: top margin; far badge to the foot corner), tcp--land: Fan-out picture left + words right (ramp across), Media hides the summary; bunch held beside (staggered columns), kinds bloom out; text L/XL: kinds take the siblings' places (portrait). Prints tap_land_f, tap_xl_e
- [x] 4 Wall welcome: main door, themed route outlined below, Play / Watch / Just look around one quiet row, the challenge one quiet line, wider toast in landscape (doors_e)
- [x] formal PT -> tu (subagent): 318 pairs in words.js; ui_words.csv --check 0
- [x] 5 Tablet type scale: --ts-fmt-title / --ts-fmt-body (tablet 1.25 / 1.2) in D.theme.formats, per format x step x style; tablet On tap panel 348 px (fmt_*.jpg)
- [~] 7 Old reds: test13d [ambient] + [marks] green, [continue] still red (the later launch never frames the welcome); test10v lip in Playful (rerun pending/see report); test9l words check: probe pending
- [x] 6 Index rows: app.screens.main-ar-screen.a-phone-without-ar, places.the-wall.this-wall-s-words; counts 708 / 605; render + --check 0. Not done: 2.7 Compose rows walk, the wall word row print
- [~] 8 Kit findings done: pack offer taken / not now; no session end on page close; battery saver = tier one step down + Calm floor; Tap to go on after a call whenever anything paused; lisbon_1755 border rows. Not done: privacy On re-runs the child's steps, one field for once, onboarding rerun after a kill, loupe in the foot control, Start Off + refused -> Explore
- Tests: 15q pass (+MUTATE red), 15nb pass (+MUTATE land red), 10e pass (+MUTATE red), 15n, 15k, 15l pass, runtest8 app,global bad=0; 13f / 13h: their changed checks green, game checks red (not on the plan; cause not found)
