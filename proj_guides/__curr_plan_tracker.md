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
- [ ] NEXT SESSION: per-document undo, Save, live push, DevSwitchStore, the validator, the migrator, the index.json bake, re-point the 59 fixture readers, then delete config.json

## Step 2 - WallTime
- [x] Kit ported (43 files), ScopeCell in Services, asmdef L5, asmrefs, FrameworkPaths/EditorPaths roots
- [x] `WallTimeHost` (one TimeState per wall), LivingRoom `Data/time.json`, `WallTimeBakeStep` (StreamingAssets copy, git-ignored)
- [x] `TimeControlView` + `TimeControl.uss` (looked at in Play Mode), `CardTimeChip` under the hero
- [x] Tests: `TimeControlRuleTests` (EditMode), `TimeControlSceneTests` (PlayMode, real taps and drags)

## Step 3 - one voiced tour step: not started this session
## Step 4 - the Editor shell's part registry and the 300-place measurement: not started this session

## Gates
- [x] EditMode in full: 2327 = 2324 passed, 0 failed, 3 skipped, 202 s (every M0c name present, 83 added)
- [x] CORE (read from FULL): 179 names, 175 passed, 4 skipped, 0 failed, 639 s summed
- [x] FULL PlayMode (4.5 GB free at start): 1157 = 936 passed, 0 failed, 221 skipped, 50.2 min (every M0c name present, 4 added)
- [ ] Device check (Thursday): .apk 258.08 MB, built in 9.7 min; checklist in the Architect's scratchpad thursday/build.md
