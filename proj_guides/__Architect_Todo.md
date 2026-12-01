# The Architect's high-level to-do

The big tasks across rounds. Re-read at session start and after a compaction. Tick only when done and verified. The diary records what happened; this file what is still to do.

## Now
- [ ] **M2 validation:** Lab at 100 %, page published (https://claude.ai/artifact/FSkrZmERaSSzvUBPEcYjE6). Waiting for the developer's OK and answers 2-6. Then: mark EditorIndex rows decided (1.2 action bar look, 1.3 Downloads and Sound of the place, 1.3 Games order, 1.4 UI sounds, Cues and mix, 1.5 packs and Wi-Fi, 4.1 Sound, 5.5 offered before the visit, 8.1 alt text and captions); the M2 builder brief on the new rules.
- [x] **Plan audit `_6.12`** applied: `_6.0` rewritten (M2.0-M15, whole app, wow first), `DOMAINS.md` milestones.
- [ ] **Next Lab round (L1, before M2.0):** apply `G_index_changes.md` to `EditorIndex.json` + `tree.js`; `_6.0` §5 L1 list; then the M2.0 briefing page (design system, prints × 4 looks) for the developer.
- [ ] **Design direction (developer 2026-12-01):** L1b done (f753e6a), L1c running (hand-off + checklist fails + prints in `M2_page/prints/m20/`), kit `_6.13` sync running. Then the M2.0 page. Was: research R1 Premium/immersive + R2 Playful/kids running (`_6.14_Design_Research/`) → merge into best defaults + the config options per layer (tokens → primitives → components with role families: app chrome · content/wall labels · system notices) on 1.2 → Lab round L1b builds them → judged on the flow entry pages → AR labels → On tap → card, in 4 looks → the M2.0 page. All design decided on that flow before Unity M2.0.
- [ ] **M2 step 0, the design system in Unity** (5 choices decided, `M2_design_system.md` §6) (developer 2026-12-01): inventory `_7.0_Domain_Briefings/M2_design_system.md` (agent running) → prints of the kit in 4 looks + motion, on the M2 page → his OK → Unity: 4 theme cells, the component kit, a gallery scene, the entry screens compared with the Lab prints, a guard. Before the rest of M2.
- [ ] **After L1c:** re-export the `_6.13` theme fixture (`node _compile_check/export_lab_theme.js`; it read L1c's half-done theme.js); add depth, voice, motif, buttons, wobble to `_6.8` `ScopeDeclarations.KnobSlots`, then tighten `_6.13`'s assertion to exact; `UiMotion` maps `exit` ↔ `exit_fade` and takes the pivot.
- [ ] **M2 adds from M1:** Places tab draws only visible POI rows + Find + open-to-level (300 places = 33-46 ms today); Sentry link.
- [ ] **Rules trial:** applied; a new conversation loads `CLAUDE.md` + skills. Then the description migration (small Unity block), the first M2 round on the new rules, compare; delete `proj_guides/_archive/10-structure_tree_archive.md` after.
- [x] **Lab round L0** (system notices, 2 pointers, On tap ≤ 5 buttons in the world, test10x/10y): review, commit, M2 page prints updated, the M3 kit (`_6.9`) gets the On-tap decisions.
- [ ] **Description migration block:** 953 descriptions over 15 words (`ctx.py --check`); line 1 shortened, detail moved to the header's next lines, nothing dropped silently. Then STRICT on.
- [ ] **Thursday 3 Dec, the device session** (`_6.7`): one DeviceBuild on Wednesday evening (imports the voice packs, builds Addressables); wireless adb; the Immersal map of zone 1.

## Recurring
- [ ] **FULL PlayMode** after each merged block, at night or while the developer is away. FULL ≤ 60 min, CORE ≤ 15 min; a block that pushes either past its cap fixes it in the same block.
- [ ] **System self-review every 4-5 rounds** (skill `guidelines-review` SELF). Last: 2026-12-01 (`_6.11`, applied).
- [ ] **Before each domain's Unity block:** the briefing with prints, the Lab at 100 %, the developer's OK (`_6.0` §4).
- [ ] **Before the store release:** the "Before publishing" review of credits and licences.

## Later blocks (in order, `_6.0` §4)
- [ ] M2 Services and the app shell (kit `_6.8`)
- [ ] M3 the wall (kit `_6.9`)
- [ ] Time views; the guide (kit `_6.10`); stories; routes and search. Kits still to prepare: Stories, Routes/Find.
- [ ] Test-suite review (FULL 51 min, near its cap)
- [ ] The small renames block (POISearchIndex → SearchIndex and the others from the M0c report)
- [ ] M8 the pilot (questionnaires at the end of January)
