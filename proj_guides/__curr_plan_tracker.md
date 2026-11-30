# Plan tracker: Unity round · M0, the ground before the restructure

Brief: `proj_guides/__AI_worker.md`, "And now: Unity round -- M0" (`_6.0` §4 M0, §9). Scratch: `...scratchpad\m0\` (baseline lists in
`m0\baseline\`). One Unity job at a time; the `HEAVY_RUNNING` lock (holder `m0-builder`) around every run; wait on the Editor log's
`[TestRun] ended`, never poll. No git writes. No behaviour, visual, folder, asmdef or namespace change. EDITOR_INDEX.md and the Lab not touched.

## Plan (short)
- **1 Triage:** 53 test methods that guard a look the global tokens G1-G43 replace, the Cards look, or a kept-for-rebuild navigation
  element get `[Ignore("redesign: <what>; <block>")]`; the one list is `Framework/Tests/Editor/RedesignQuarantine.cs` (Entries + Count),
  held to the source by `RedesignQuarantineTests` (reflection: list = attributes, every reason names its block, Count = skipped methods).
- **2 Baseline:** full EditMode before any edit (TestResults copied, names per assembly); the PlayMode name list from the test tree;
  CORE after the triage.
- **3 Paths:** `FrameworkPaths` (runtime, `Runtime/Core`), `EditorPaths` (`Framework/Editor`), `TestPaths` (`Tests/Runtime`, the tests'
  folders and their wall); 211 literals in 122 files through them (11 pure-rule inputs and planted samples stay data); the 14
  `Application.dataPath` + relative strings by hand; every source-scanning guard asserts it scanned > 0 files.
- **4 Static state:** `StaticState` (`Runtime/Core`): 11 owners' resets (22 mutable statics + 4 events found by the scan: 16 + 4 reset,
  6 allow-listed; plus 2 empty-initialised collections reset, 6 allow-listed caches / buffers); `StaticStateGuardTests` (source scan,
  allow-list that can only shrink, planted samples) and `StaticStateResetTests` (each owner's state back to fresh, the Editor's state
  restored after). Scene-once measured once on one fixture.
- **5 Large files:** root `.gitattributes` prepared (LFS scoped to `TileStories/**`), the voice-pack ignore rule; `git check-attr` + dry run.
- **6 Docs:** `40-testing.md` long runs + quarantine pointer, `10-structure.md` (FrameworkPaths, StaticState, quarantine).
- **7 Gates:** EditMode full, CORE, FULL PlayMode (names identical to the baseline, the quarantined skipped).

## Steps
- [x] 0 GATE: UnityMCP connected (TileStories@d41388e4a2b2ebd4, telemetry ok), compile clean (0 error CS)
- [x] 1 Triage applied (53 methods, 17 files) + RedesignQuarantine list and its 3 tests: 13 passed / 2 skipped (the quarantined)
- [x] 2a Baseline EditMode (before edits): 2218 = 2217 passed, 1 skipped, 0 failed, 224 s; PlayMode tree: 1153 tests
- [x] 2b CORE (held while free memory was under 3 GB, then run after steps 3-4): PlayMode Core 179 = 175 passed, 4 skipped (3 quarantined + 1 measurement), 0 failed, 11.2 min, Unity behind; EditMode Core 120/120, 16 s
- [x] 3 Paths: 3 tables, 211 literals / 122 files by script + 25 relative ones by hand (dataPath / streamingAssetsPath); 8 guards gained a scanned-files assert; compile 0 error CS; EditMode full 2221 = 2218 passed, 3 skipped, 0 failed
- [x] 4 StaticState (11 owners, 6 new internal resets) + StaticStateGuardTests (red once on 2 misnamed allow-list keys, then green) + StaticStateResetTests: 11/11 green; scene-once measurement: from the CORE run
- [x] 5 root .gitattributes (TileStories/** scoped, nested one removed, original in m0/), voice-pack ignore in TileStories/.gitignore; check-attr before / after + dry run (m0/lfs/)
- [x] 6 Docs: 40-testing (long runs, quarantine, shared ground), 10-structure (1.6 + 7 entries), _Test_Suite_2 3.2 (Cards look row)
- [ ] 7 Gates: EditMode full 2232 = 2229 passed, 3 skipped, 0 failed (232 s; names = baseline + 14 new, none removed); CORE green (2b); FULL PlayMode NOT run: available memory stayed 1.8-2.8 GB for an hour after CORE (the rule: > ~3 GB before a long run). Next: FULL PlayMode (all 1153 tests; 53 quarantined + the gated measurements skip) when the PC has the memory, names diffed against m0/baseline/playmode_before_tree.txt
- [x] Scene-once measured on PoiCardLiveUpdateTests (16 tests, 73.4 s, fastest 2.62 s: up to ~0.65 min saved); CORE's fixtures: up to 6.6 of 11.2 min
