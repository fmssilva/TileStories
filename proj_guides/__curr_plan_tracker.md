# Plan tracker: Unity M1, the walking skeleton (branch unity/m1-skeleton)

Brief: `__AI_worker.md` "And now: Unity round -- M1". Kits: `_6.3_M1_Data_Kit`, `_6.6_M1_WallTime_Kit`, `_6.8_M2_Services_Kit` (ScopeCell,
the media/effect schema shapes and, for step 0's crash reports, ConsentRule only).

## Step 0 - the device (first)
- [x] Development build profile: `AppShell/Editor/Build/DeviceBuild.cs` (Android, debug keystore, identity pinned, menu + batch entry)
- [x] Build log + size report (`BuildSizeReport.cs`, tests in `AppShell/Tests/EditMode/DeviceBuildTests.cs`)
- [x] Crash reports after consent (`ConsentRule` ported; `Services/Runtime/Diagnostics/CrashReportRule|CrashReportRecorder`; `AppShell/Runtime/AppDiagnosticsBoot.cs`)
- [x] Frame-time read-out (`DevTools/Device/FrameTimeWindow|FrameTimeReadout|DeviceDevBoot`)
- [x] Ask key field in secure storage (`Services/Runtime/Secrets/SecretStore.cs`, `Plugins/Android/SecureKeyStore.java`, `DevTools/Device/DevSettingsPanel.cs`)
- [x] Bundle id pt.tilestories.app; .apk built (234.65 MB, 14.1 min); `scratchpad/thursday/build.md`

## Step 1 - the wall's documents (this session: steps 1-4 of the kit)
- [x] Round-trip test first (Q5): JsonUtility restores dropped fields in list elements and nested records
- [x] `Wall/Runtime/WallData/JsonTree|WallDataFileMap|WallDataFiles` (Split / Assemble), `PoiEditor/Editor/Documents/CanonicalJsonWriter`
- [x] `LegacyConfigImport` run once: `Apps/LivingRoom/Data/` byte-identical to the kit's sample_output (diff -r)
- [x] Media + effect schemas regenerated from the Services kit (proj_guides only)
- [x] Part 2 (A): the room scan moved to `Apps/LivingRoom/Tests/Fixtures/Editor/Resources/` (stripped from players; packed 404.62 -> 99.78 MB); DeviceBuild deletes the stale Gradle package before building
- [x] Part 2 (B5): `WallDataStore` (load with version checks / per-document Save), `AuthoringWallDataSource` / `BakedWallDataSource`, WallSession through them (`wallFolder`)
- [x] Part 2 (B6): `DocumentHistory` (per-document undo, gestures, 64 MB cap, no compare on Layout/Repaint); the live push skips domains by `Families`
- [x] Part 2: `DevSwitchStore` (SessionState for the on switches, EditorPrefs for the rest, non-defaults only)
- [x] Part 2 (B7): `WallDataValidator` V1-V8 (today's seven checks moved into `WallConfigChecks`)
- [x] Part 2 (B8): `WallDataMigrator` + `LocalizedListsToCells` (v1 -> v2 = the kit fixtures byte for byte; every family stays at 1); JsonTree, no Newtonsoft
- [x] Part 2 (B9): `WallDataBaker` + `WallDataBakeStep` (index.json + index.header.json, git-ignored), `[AuthorOnly]` x9, DevFeatureBuildCheck reads the baked copies
- [x] Part 2: the fixture readers re-pointed to `TestWall.Load()` / `BakedWall`; the Q5 finding fixed (Assemble fills dropped defaults; the bake ships the whole text)
- [x] Part 2: config.json, its backup, its StreamingAssets copies, generate_config.py and LegacyConfigImport deleted after the gates (git rm)
- [x] Part 2 (B10): 10-structure.md updated; EDITOR_INDEX 5.8 already states the plan's storage rule (Q3)

## Step 2 - WallTime
- [x] Kit ported (43 files), ScopeCell in Services, asmdef L5, asmrefs, FrameworkPaths/EditorPaths roots
- [x] `WallTimeHost` (one TimeState per wall), LivingRoom `Data/time.json`, `WallTimeBakeStep` (StreamingAssets copy, git-ignored)
- [x] `TimeControlView` + `TimeControl.uss` (looked at in Play Mode), `CardTimeChip` under the hero
- [x] Tests: `TimeControlRuleTests` (EditMode), `TimeControlSceneTests` (PlayMode, real taps and drags)

## Step 3 - one voiced tour step (part 3, C)
- [x] com.unity.addressables 5.0.0 (manifest); Addressables settings + groups voice-azure-ryan-duarte-en / -pt, Build with player ON
- [x] Services/Runtime/Rules/Voice: VoiceLineKey (+ ManifestAddressOf), VoiceLineRecords, ReadAlongRule (Glides waits for M2's MotionRule); VoiceLineTests (8)
- [x] Guide born: Guide/Runtime/Data (GuideDocument without its own header, GuideScript without tags, VoiceSetManifest); WallConfigData.guide -> guide.json family (absent while default); POIData.tour; painting.json holds the Lab's g0 (4 cells)
- [x] Guide runtime (L9): TourLineRule, TourStepPlayer, VoicePackLoader, TourStepVoice + TourCaption(.uss) on the LivingRoom scene's TourStep object; the dev panel's Play the tour's first step; mascot_called in CardStrings
- [x] Guide/Editor: VoicebenchSets + VoicePackImporter (menu + DeviceBuild), pinned GUIDs; Content.meta git-ignored
- [x] Look: captions in Play Mode (TestEvidence/guide/tour_step_caption_ui2.png): above the time chip after the first capture showed an overlap
- [x] Tests: TourLineRuleTests (4), VoicePackImporterTests (3), TourStepVoiceSceneTests (3, real clip + read-along; found the first-frame skip, fixed)
## Step 4 - the Editor shell's part registry (part 3, D)
- [x] git mv EditorIndex.json -> PoiEditor/EditorIndex.json; render_index.py default path + markers; --check passes
- [x] PoiEditor/Editor/Shell: EditorIndex (JsonTree), EditorPartAttribute (+Covers), EditorPartRegistry (TypeCache), POIEditorToolWindow.Outline (tab bar = 8 index tabs, one renderer)
- [x] 22 drawers: tools:chrome/editing/nav, cat:table g:6 g:0 mk:looks cond:table g:2 g:7 g:8 g:9 g:10, places:pois, s1 s2 s3(covers tpl:blocks) s5, lib:stock w2 w3, wall:time
- [x] WallTime/Editor: [EditorPart("wall:time")] read only (3.1.4)
- [x] EditorPartRegistryTests (5 checks + the measurement)
- [x] Window tests moved to the index's tab ids (14 files), the source guards rewritten
- [x] The 300-place measurement: Places tab 33-46 ms per repaint at 300 places (7-8 ms at 26); Marker Config 7-8 ms: over the ~16 ms budget, options to the Architect
## Gates (part 3)
- [x] EditMode in full: 2391 = 2387 passed, 3 skipped, 1 red (EditorDecisionTests BuildGate, a file lock) green alone; 205 s
- [x] FULL PlayMode (3.02 GB free at start): 1160 = 937 passed, 221 skipped, 2 red (ThemePipelineTests: TourStep's root unthemed, fixed; LodWallSceneTests Immersal log) green alone; 51.4 min; every M0c name present
- [x] CORE alone: PlayMode 179 (174 passed, 4 skipped, the Immersal log again: tolerated in LodWallSceneTests, green alone) 9.5 min; EditMode 120/120 15 s
