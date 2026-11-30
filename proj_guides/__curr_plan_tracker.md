# Plan tracker: Unity round · M0c, assemblies, namespaces and the WallSession split

Brief: `proj_guides/__AI_worker.md`, "And now: Unity round -- M0c" (`_6.0` §2, §4 M0c; `verdict_structure.md` §2.1, §4, §6, §8 steps 4-6).
Branch `unity/m0c-assemblies`. Scratch: `...scratchpad\m0c\` (scan, scripts, runs). Git: only `git mv` and `git add --renormalize`; no
commit, no checkout. One Unity job at a time; wait on the Editor log's `[TestRun] ended`, never poll. No behaviour or look change.
Developer's files untouched (`proj_guides/___oliv.md`, `TileStories/TileStories.slnx`, `IPCE/`, `proj_guides/__cond.md`, `__pycache__`,
the M0b move logs).

## Plan (short)
- **Order:** the cuts and the WallSession split first, inside today's assemblies (so every step compiles), then the asmdefs, then the
  namespaces, then the guards, the line endings and the docs.
- **Levels:** LookKit 0, Services 1, Services.Ui 2, Data 3, Wall 4, Find 7, Card 8, AppShell 15; DevTools / Editor / tests above.
- **Cuts:** the search index -> `FindHost` (Find), the card settings -> `CardHost` (Card), the demos -> `WallDemoHost` (Wall/Dev) through
  the dev hook `WallSession.DemoStagesFactory` + lifecycle events, the demo card -> `PoiCardHost.DemoFactory`; records to their lower
  owner (IArWall -> Wall, SearchOptions -> Find/Data, CardStringEntry + LocalizedEntry -> Services/Words); moves by owner
  (GlossaryMarkup + CardDemoRule -> Card, DebugTranscriber -> Find, the mock tracker -> Wall/Runtime/Tracking).
- **Gates:** EditMode full (M0b's names + the guards), CORE, FULL PlayMode (M0b's 1153 names, 0 failed), memory > 3 GB first.

## Steps
- [x] 0 GATE: UnityMCP connected (TileStories@d41388e4a2b2ebd4), telemetry ok, compile clean
- [x] 1 Cuts + WallSession split (FindHost, CardHost, WallDemoHost, DevHooks, IWallDemoStages, ICardDemo; 255 callers rewritten); NamedByRuntime folders emptied by git mv; compile clean; EditMode 2232 = 2228 + 1 red (StaticStateGuard: the two dev hooks, allow-listed)
- [x] 2 Asmdefs: Services.Ui, Data (+2 .asmref), Wall (renamed, same GUID), Find, Card, AppShell; consumers' references; 3 AssemblyInfo grants; 7 resets public; compile clean first try
- [x] 3 Namespaces: 419 runtime/dev files to TileStories.<Domain> / TileStories.Data, about 1,330 domain usings in about 650 files, 7 fully qualified names requalified, 5 walkers / TextChecks read every TileStories.* record; EditMode 2232 = 2229 passed, 3 skipped, 0 failed
- [x] 4 Guards: AssemblyLevelTests, RenderTargetGuardTests (renamed + every domain), RulePurityTests, DataInertTests; 18/18 after one threshold fix
- [x] 5 Line endings: 5 files renormalised (`git add --renormalize`)
- [x] 6 Docs: 10-structure §1.2, §1.4, §1.5, §2, §4 + the tree lines; 40-testing assembly line; _3.3's guard name
- [x] 7a EditMode full: 2244 = 2241 passed, 3 skipped, 0 failed, 4.6 min; names = M0b's 2232 - 3 (UiRenderTargetGuardTests renamed) + 15 (the guards)
- [x] 7b CORE: PlayMode 179 = 175 passed, 4 skipped, 0 failed, 10.6 min, names identical; EditMode Core 120/120, 17 s
- [x] 7c FULL PlayMode (started at 3.09 GB free): 1153 = 932 passed, 221 skipped, 0 failed, 59.5 min; names identical to M0b's 1153
- [x] 7d Scenes: LivingRoom + the 5 galleries + the 2 marker prefabs, 0 missing scripts; 40-testing RUN TIMES updated
- [x] 8 Final report; LivingRoom scene open
