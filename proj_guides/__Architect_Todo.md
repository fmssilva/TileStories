# The Architect's high-level to-do

> **2026-12-05: o quadro vivo está em `__Architect_Refresh.md` §10** (Unity, Lab, páginas, testes, por confirmar). Este ficheiro fica como histórico; não acrescentar aqui.


The big tasks across rounds. Re-read at session start and after a compaction. Tick only when done and verified. The diary records what happened; this file what is still to do.

## Now
- [x] **M2 validation:** developer 2026-12-01: answers 2-6 = the recommendations; added a Vibration toggle. Index rows marked decided in L2b. Decision sheets page lost: replaced by one decision page with prints per block (M2 FSkrZmERaSSzvUBPEcYjE6, M2.0 Kg2CsXTb97kVx25obkx9Tt, On tap LSQ6XtYYSf7xeyv6tqkW8q).
- [x] **Plan audit `_6.12`** applied: `_6.0` rewritten (M2.0-M15, whole app, wow first), `DOMAINS.md` milestones.
- [ ] **Next Lab round (L1, before M2.0):** apply `G_index_changes.md` to `EditorIndex.json` + `tree.js`; `_6.0` §5 L1 list; then the M2.0 briefing page (design system, prints × 4 looks) for the developer.
- [x] **M2.0 page** https://claude.ai/artifact/Kg2CsXTb97kVx25obkx9Tt: developer OK 2026-12-01 ("the overall design system looks good"); questions 2-4 take the recommendations.
- [ ] **On tap:** developer 2026-12-01: recommended defaults, every good option composable in the Editor. Next Lab round after L2 = L2b composer (`R3_ontap/ROUND_ontap_composer.md`) → `_6.9` kit `OnTapComposeRule` + exhaustive test → Unity M3.
- [ ] **Running in parallel (heavy lock `%TEMP%/ts_heavy.lock`):** Unity M2.0 (builder) · Lab L2 · R3 On-tap exploration (`_6.14/R3_ontap/`, 5 concepts, proto + prints) → an On-tap decision page → a Lab round builds the pick.
- [ ] **M2 step 0, the design system in Unity** (5 choices decided, `M2_design_system.md` §6) (developer 2026-12-01): inventory `_7.0_Domain_Briefings/M2_design_system.md` (agent running) → prints of the kit in 4 looks + motion, on the M2 page → his OK → Unity: 4 theme cells, the component kit, a gallery scene, the entry screens compared with the Lab prints, a guard. Before the rest of M2.
- [x] **After L1c:** kits synced (sun state, 14 knob slots). Side preset tilt = the words-card tilt (0.8 Playful), kept: the Side cards carry words. Open: README §2's "98 proposed" figure to re-derive; `BrightLightRule` belongs to M2.0.
- [ ] **M2 adds from M1:** Places tab draws only visible POI rows + Find + open-to-level (300 places = 33-46 ms today); Sentry link.
- [ ] **Rules trial:** applied; a new conversation loads `CLAUDE.md` + skills. Then the description migration (small Unity block), the first M2 round on the new rules, compare; delete `proj_guides/_archive/10-structure_tree_archive.md` after.
- [x] **Lab round L0** (system notices, 2 pointers, On tap ≤ 5 buttons in the world, test10x/10y): review, commit, M2 page prints updated, the M3 kit (`_6.9`) gets the On-tap decisions.
- [ ] **Description migration block:** 953 descriptions over 15 words (`ctx.py --check`); line 1 shortened, detail moved to the header's next lines, nothing dropped silently. Then STRICT on.
- [ ] **Thursday 3 Dec, the device session** (`_6.7`): one DeviceBuild on Wednesday evening (imports the voice packs, builds Addressables); wireless adb; the Immersal map of zone 1.

## Recurring
- [ ] **FULL PlayMode** after each merged block, at night or while the developer is away. FULL ≤ 60 min, CORE ≤ 15 min; a block that pushes either past its cap fixes it in the same block.
- [ ] **System self-review every 4-5 rounds** (skill `guidelines-review` SELF). Last: 2026-12-01 (`_6.11`, applied).
- [ ] **Before each domain's Unity block:** the briefing with prints, the Lab at the fidelity table (`__Architect_Refresh.md` §3), the developer's OK (`_6.0` §4).
- [ ] **Before the store release:** the "Before publishing" review of credits and licences.

## Later blocks (in order, `_6.0` §4)
- [ ] M2 Services and the app shell (kit `_6.8`)
- [ ] M3 the wall (kit `_6.9`)
- [ ] Time views; the guide (kit `_6.10`); stories; routes and search. Kits still to prepare: Stories, Routes/Find.
- [ ] **Voice:** re-render the guide's offer line `rt_ambient` (L2 new words, EN + PT, Fun + Expert) with Ryan · Duarte.
- [ ] **M2.0b close** (report 2026-12-01): built steps 1-4, 7, RoughFrame spike (0.35 ms). Not rerun (RAM 1.5-2.8 GB): EditMode DrawingNeverWrites, RulePurity, DesignSystemEditorTab; PlayMode UiMotionTests; CardSmoke; CORE. After a Unity restart (> 3 GB): rerun, commit by paths (msg: Add UI motion, cues and haptics, action boot and design drawers).
- [ ] **M2.0c** (Unity, after close): step 5 views + 7 card parts on Playful + three-families test; TsMaskedImage Shader Graph; step 8 prints; recapture 1.2.1/1.2.5; Fredoka stem-width measure (Lab vs Unity). Decided from M2.0b Qs: 4.1 Default Mode = reference row, field moves to app/design.json in M2 with a migration; scope bar in M2; ItemListField wired on the first item list; `--ts-phone-max-width` 560 with the entry-screen frame.
- [ ] **Card media frame** (M2 card restyle): card `Elements/MediaFrame` → kit `TsMediaFrame` / `TsMaskedImage`; block card radius `--ts-radius-l` → `--ts-radius-card` in M3 with `ThemeFrameSceneTests`.
- [ ] **M3 kit re-export after L2c** (recipes grow with the merged old looks): `node _6.9/_compile_check/export_lab_compose.js` → `LabComposeExpected.cs`, rerun `build_and_run.sh`. Kit decisions taken: tier caps = min(policy, tier); over budget / thermal resets the gain; Imminent = warning; GPU class lookup later; needs read the safe-area width; x-ray = depth pass.
- [ ] **Lab L2c** after L2b: L2's hand-off (a, e, i-o; `_6.0` §5).
- [ ] **T1 test-suite fix** after M2.0b (`_Test_Suite_3.md`: CORE 10.8 → ~6, FULL 51 → ~26 min). Decided: CORE + full EditMode; NavBar walk bottom-only; Feature cap fallback (rule `40` §3); Cards container: the M2 card restyle follows the Lab (kept → rewrite as gallery cases).
- [ ] The small renames block (POISearchIndex → SearchIndex and the others from the M0c report)
- [ ] M8 the pilot (questionnaires at the end of January)
