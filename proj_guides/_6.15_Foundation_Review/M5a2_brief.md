## `And now: Unity block M5a2 -- Guide · O motor do tour`
GATE: Unity, branch `unity/m2-services` (never switch branches with Unity open). ENGINE ONLY (`__AI_Architect.md` §5). The plan was approved by the Architect on 2026-12-05 as part 2 of the M5a plan, so there is no plan gate; questions go in the report with the recommendation taken. Part 1 is M5a1 (abf65c0):
- `GuideVoiceService` + `GuideVoicePlayer` + `GuideVoiceTicker` (one voice; recorded › live Azure › words alone);
- `GuideVoiceResolver`, `LiveVoice` + cache, `SentenceRule` (Services);
- voice notices and events, guide.json v2, the 7.1.2 rows.

`TourStepPlayer` is gone. `TourStepVoice` and HelloVoice speak through the service.

Heavy lock `%TEMP%/ts_heavy.lock`: guarded take/release with a token, ≥ 1.5 GB available, 10 s before you retake it. A Lab builder shares it. Every run goes through `EditorAutomation.Preflight()`. Index writes: under the lock, re-read first, through `render_index.py`, then `--check`. Commit nothing. Keep the tree green and buildable: the DeviceBuild is Sunday 6 Dec in the evening.

**Steps** (existing → change; search before creating):
1. **Port the tour rules.**
   - Existing: kit `_6.10_Guide_Kit/Rules/Tour/*` and Unity's `TourLineRule`.
   - Port `TourPlanRule` (Told, Says, Minutes, MomentOf, TimeOnStep, LeadOf, Previous; SentenceStart goes through `SentenceRule`), `TourIntroRule` + `IntroPicker`, and `TourStageRule`.
   - Merge `TourLineRule` into `TourPlanRule`, then delete it (`FirstToured` moves with it).
   - Tests: the kit's GuideTourTests and GuideIntroTests, merged with TourLineRuleTests.
2. **`TourRunner`: a plain C# state machine on a test clock, plus a host `GuideTourHost.Of(session)`.**
   - Existing: the Lab's startTour / runStep / next / prev / stopTour / keepResume, and `TourStepVoice`. Migrate `TourStepVoice` into the host, then delete it.
   - States: Idle, Speaking(step, word), Paused(step, word), Between(step), Ended, Stopped.
   - Commands: Start(from), Pause, Resume (from its word), Previous (the sentence, else the step before), Seek ±10 s, Mute, Stop, Next.
   - Steps come from `TourPlanRule.Told` (Depth / Audience). Words go through `GuideVoiceService`.
   - The dev panel's "Play the tour's first step" becomes "Start the tour".
   - Rewrite `TourStepVoiceSceneTests` onto the runner, on the real LivingRoom scene.
3. **Saved place + the `guide` save slice.**
   - Existing: the declaration in `SaveSliceRegistry.V1` (compose it via GuideRegistrations) and the Lab's saved-place.js.
   - Each place stores `{step id, source, visit, t}`.
   - `TourPlaceRule.Offer` gives `n of m`, expired or changed. A Stop in this visit keeps the step and the sentence; an earlier visit offers the step.
   - Forget after: 1 / 7 / 30 days or Never, default 7. Add it as a new `GuideDocument.tour` field plus a row.
   - Tests: EditMode on the rule, plus an `IsolatedVisitorState` round trip; New visitor clears it.
4. **The told place on Wall's port.**
   - Existing: `EffectDirector.Told`.
   - Start and each step set the step's place; Stop and End clear it.
   - PlayMode seam test: Wall Life's spotlight pauses a loop outside the told place during the tour.
5. **Tour events and question answers.**
   - Existing: `tour: start step skip stop complete`.
   - Add `answer` (what = question id = option) for the tour end's questions. This round adds the data only: a minimal `questions` list on the place's script; the view is skin.
   - Skip = a step left before its line ended.
   - Test: a full tour on the scene, with the events read back from the session file.
6. **Voice groups generated at build from the manifests.**
   - Existing: `VoicePackImporter`.
   - Lines come from a spoken-lines registration per domain: Guide's tour steps × languages × audiences, the intro sets, the end line and "Where we were"; AppShell's HelloVoice.
   - Group assets are created at import and git-ignored (`.gitignore` entry). The Architect removes the 2 tracked groups from git at commit (`TileStories/Assets/AddressableAssetsData/AssetGroups/voice-azure-ryan-duarte-{en,pt}.asset` + their Schemas). Leave them on disk; list them in the report.
   - Test: extend `VoicePackImporterTests` (missing lines reported, groups exact).
7. **7.2 rows:** "Continue the tour" (on/off) and "Forget after", split out of "Ways in" in the index.

**Tests:**
- Feature tier: the EditMode half with the new Guide fixtures, plus PlayMode TourStepVoiceScene (rewritten), GuideVoiceService, Wall Life's spotlight fixture, CameraFlowScene and DevPanelSectionsScene.
- One planted break per new test family.
- CORE only if you touch shared code beyond Guide; name it.

**Prints:** the POI Editor 7.2 rows (dark skin, 880 + 620), and the dev panel's Start the tour with the caption reading along.

**Report:** round-close with the exact path list. Also list the kit's README §3/Q6 device-voice lines for the Architect's rewrite.
