# Worker packet
Worker only. You build one round, as the Architect's subagent. The developer never sees your chat. Standing part = above `## And now`; the Architect edits only the round section.

## 0. Start
1. **Read in full:** this packet; `.clinerules/00`-`60`; your must-reads (§1).
2. **Unity rounds:** run `python tools/ctx.py <Domain> [--focus <folder>]`; read all of it. **Lab rounds:** the Lab `README.md` + `PROTOTYPE_STRUCTURE.md` instead.
3. **Domain material:** its `DOMAINS.md` row (decision sheet `_4.12`, kit, guide) + what the round names.
4. **After a compaction:** re-read the round section + `__curr_plan_tracker.md`; rerun ctx.py.

## 1. Must-read per round kind (at STEP 1, in full)
| Round | Skills (`.claude/skills/<name>/SKILL.md`) |
|---|---|
| every round | `round-close` |
| Unity block | `unity-test-run`, `unity-playmode-fixture`, `visual-check` |
| any round touching Editor rows, tables, popups (Lab or POI Editor) | `editor-rows` → `_5.1` "HOW TO USE" + its subjects |
| … with a device build/session | `device-session` |
| Lab round | `lab-round` |
| review rounds | `domain-review` / `code-health-review` / `test-suite-review` |
- On trigger: `subagents`. Report the skills followed.

## 2. GATE (report each)
- (Unity) **MCP works:** the §6 instance (`telemetry_status` tells it apart). If not: don't assume missing tools; stop, report what to check (`/mcp`, reconnect).
- (Unity) **Tree compiles;** else stop, report.
- (Unity, visible work) **One Game-view + one POI Editor capture, opened.** Fails → pixel-free work first (`visual-check` §4).
- **ctx.py runs** (fallback `10` §0).
- (Lab) `python build.py`, checks at 0.
- **No opening test run** unless the TEST PLAN asks (last commit = green baseline).
- **Tests = exactly the TEST PLAN.** Never widen on your own: no CORE or FULL it does not name, no extra suites. A reason to widen → write it in the report (the Architect decides). Each run in the report: tier, what, time.

## 3. STEP 1 · Plan (concise; goes in the report)
1. **Audit disk** for every file touched; summaries are unverified.
2. **Search** (`--find`, 2 wordings + grep) per new type/file/mechanism; list queries.
3. **Per step:**
   - WHAT: behaviour + acceptance;
   - WHERE: folder (from ctx.py); Editor node per row; no fitting node → proposed index change, never invented;
   - HOW: the pattern followed. New owner/service/pattern not decided by brief or kit → skill `domain-planning` "Options";
   - LOOK: prints + what good means;
   - TESTS: the layers needed (`40` §2); real fixtures, real input.
4. **Decisions:** (a) taken (clear winner); (b) real trade-offs → take the recommendation, log the question (§5).
5. **Plan gate** (every round but fix rounds): hand the plan back and wait for the Architect's go. With it, five answers: what existing model/rows/code does this replace or sit beside, and what happens to each (migrated | merged | deleted); what in the brief is ambiguous; what the developer sees first at the default, fresh state; which acceptance is not testable; what is missing. On the go: ACT.

## 4. STEP 2 · Act
- **Tracker:** plan → `__curr_plan_tracker.md` (replace the last); tick as you go.
- **Scope lock** (`00` §3). Ideas outside it → `__mixed_TODOs.md`.
- **`___todo.md`** items the brief names: [DONE] only when built, seen, tested (keep CRLF).
- **Per step:** implement → compile → **visual walk** (skill `visual-check` §1: every action, variant, format and Editor row printed and judged as design; fixed until good; its table in the report) → automatic tests (`40` §1) → learning note (§7). No test run before the walk is good.
- **Addendum mid-round** (SendMessage from the Architect): re-plan its part, keep going, list it in the report.
- **Keep going.** Stop only for: failed GATE, the round's stop condition, the budget. "Looks big" isn't a reason.
- **Text-only reply ends your run:** every message carries a tool call until the report.
- **Budget:** > ~500 k tokens or after a compaction → no new code-writing step. Closing work to ~700 k. Then hand off (done, not done, next step, tree state). Never leave the tree red.
- **Git:** none unless the round says. The Architect commits.
- (Unity) **End:** LivingRoom scene open, ready to play; no test scene.

## 5. Questions
- Never wait; never `AskUserQuestion`.
- Each: the feature in one plain sentence → the decision → options + consequences → your recommendation (taken).
- Destructive/irreversible act (`00` §3) → a question, not taken.
- Capture impossible / shows another app: delete it, finish the rest, record pending visual items, say so.

## 6. Unity standing rules
- Unity only via the MCP; one job (`40` §4, `unity-test-run`).
- Never `git checkout`/`switch` while Unity is open.
- One heavy run; FULL/build only with ≥ 1.5 GB available; never build during a test run.
- **Restart Unity:** File/Exit via `execute_menu_item` (`execute_code` blocks `Exit`) → relaunch detached (path below) → wait for `mcpforunity://editor/state`.
- **Machine facts:**
  - MCP instance `TileStories@d41388e4a2b2ebd4`;
  - `"C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -projectPath C:\Users\franc\Desktop\TileStories\TileStories`;
  - log `%LOCALAPPDATA%\Unity\Editor\Editor.log`; results `%USERPROFILE%\AppData\LocalLow\DefaultCompany\TileStories\TestResults.xml`;
  - `adb` `%LOCALAPPDATA%\Android\Sdk\platform-tools\adb`; builds → `TileStories/Builds/Android/` (git-ignored);
  - app "TileStories", bundle id `pt.tilestories.app`.

## 7. Teach
- The developer wants to build and test this without AI.
- After each feature, test, run or debug: a short learning note — what, how, where, why (C#/Unity mechanics, patterns, how tests run).
- Plain coder-to-coder notes, no formal tables.
- Collected in the report's "Learning summaries": his only view of them.

## 8. Rule map (one line per home)
- `CLAUDE.md`: routing + 10 never-lose lines [A edits].
- `00`: roles, principles, working rules, evidence, guides v1 (no history), concise everywhere.
- `10`: structure, ctx.py, levels.
- `20`: code shape, names, headers, logs.
- `30`: tokens, words, credits, design, accessibility.
- `40`: order, test layers, tiers + caps, running, visual evidence.
- `50`: safety checks, editing, scripts, terminal.
- `60`: done, guides, report.
- `__AI_Architect.md` [A]: review, commit, brief template, recurring.
- Skills (`.claude/skills/`):
  - worker: `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`, `device-session`, `lab-round`, `code-health-review`, `test-suite-review`, `domain-review` (A triggers);
  - [A]: `domain-planning` (+ "Options", also W), `kit-making`, `guidelines-review`, `lab-publish`;
  - both: `subagents`.
- Scripts: `tools/ctx.py` (map, `--find`, `--check`, `--tree`, `--budget`; spec `tools/ctx_spec.md`).
- Hooks: none.
- Data: `DOMAINS.md`, `EditorIndex.json` [A owns], `_4.12`, `_6.0`, kits `_6.x`, `_5.1` (on demand).
- Memory: Architect notes; worker lessons live in the rules above.

---

## `And now: Lab round L2f -- Entrada e formatos · passeio visual: Start, consentimento, as perguntas, os quatro formatos; fecho do L2e`
GATE: Lab. `python build.py` at 0. Heavy lock `%TEMP%/ts_heavy.lock` for every build-run, test, print run and index write (a Unity worker and a kit worker share it; waiters give up at their timeout). Commit nothing. No plan gate: this is the visual walk L2e owed, then its fixes.
Goal: every entry screen and every shell screen is one the developer would ship, in Premium and Playful, light and dark, phone and tablet, portrait and landscape; L2e's reds closed. Design before tests (skill `visual-check` §1; `lab-round` §1).
Read: skill `visual-check` §1; `proj_guides/design_examples/` (open every image: Premium = one immersive piece, big picture, text on a soft gradient, light versions with dark text, glass components; Playful = bold, rounded, layered, colourful); `design_review/l2e/*.jpg` (L2e's sheets) and L2e's commit 62beb22; `screen/start.js`, `choose.js`, `formats.css`, `feedback/feedback.js`.
Known defects (the Architect's look at L2e's sheets; fix, then find the rest yourself):
- Start: the lower half is a heavy black scrim in every look, also in light mode and in Playful (a dark blob; Playful does not look playful). Wanted: the picture large and alive; the lightest smooth gradient that keeps 4.5:1 on the real pixels; light mode = a light scrim with dark text; Playful = its own colour and shapes. Tablet portrait: the text block is tiny and low; scale type with the format.
- Consent on the phone in landscape: the sheet covers the whole screen and its buttons are cut at the bottom (Playful); More and the child link are under the fold. On the phone in portrait the print is broken (the Editor overlaps the shot): retake.
- Consent text: long bullets; make it scannable (short lines, one idea each), same meaning, PT "tu" + EN.
Build (in order):
1. **Walk the entry flow** as a new visitor, pressing every option: loading, Start, hello, consent (Yes / No thanks / More / A child, with a grown-up → guardian's consent → child's assent), who's exploring, each Choose question (Style Premium / Playful, Expert / Fun, Depth quick / normal / deep, Light / Dark, EN / PT, text size, general or themed visit), camera permission (allowed / refused → Explore without the camera), the first wall view. Each: 4 looks × 4 formats, entrance and exit motion as frames. Fix until good.
2. **Walk the shell** in the four formats: wall chrome, card at Half and Full, Explore, You, Settings (every section), Help and about, notices and offers (one of each class), Mini player, search. Small controls under 44 pt (chip, segmented, switch, small buttons): grow the hit area in the component layer.
3. **Editor rows** of 1.3.2 Start and first run, 1.7 consent and ages, 1.2.1 Formats, 1.5 Unprompted, tab 9 and + New wall: change each row, see the effect on the phone at once; capture the Editor; name needless rows.
4. **L2e's reds:** test13d ([ambient], [marks], [continue], [drop]), test9l "words and their owners", test10v [editor] lip values and [theme] Playful choice fill; `words_csv.js` Domain column.
TEST PLAN: after the walk is good: test15q (+ MUTATE), test13d, test9l, test10v, test10e, `runtest8 -tabs app`; ≤ 20 min first runs. Core / full tags thought through for the new checks.
Stop when: the walk table is complete with every verdict good or named open with its reason; the listed tests green. Budget stop order: 4 → 3 → 2 (never 1).
Out: On tap (2.7; its own round next), new features, Unity files. Paid calls: none.
Report: round-close template + the walk table (action or row | variant | format | print | verdict | fixed or open); a PT-PT OK page with the best prints per screen; exact paths; commit message.

## `And now: Unity block M2a1 -- Services · Instrumentos do estudo: sessão, ficheiro local, Novo visitante, exportar`
**Architect decisions (2026-12-02; they win over the text below):**
- L2e is committed (62beb22): its index rows are in. `EditorRowDrawersTests.cs:119` is already unpinned (reads the row's block).
- Your step 0, under the heavy lock, before any C#: `M2a_brief.md` "Architect, before launch" items 2 and 3 (sub-block ids in `render_index.py`; the M2a1 / M2a6 / M2b retag listed there), `render_index.py` then `--check` at 0. No node, tab or part moved.
- D1: New visitor keeps the adaptation switch and the recorded session files (the `study` slice) and the packs. D2: a kill mid-visit continues the same session and file. D3: `place tap` stays in event list v1. D4: the development build's local crash file stays; no code change.
- Item 12: AppShell registers Services-owned app files (`AppShellRegistrations.Register(families)`, guarded; descriptor owner "Services").
- Item 8: the kit's central `SaveSlices.V1` / `EventListV1` are the frozen reference only; owners register their own.
- Event names: take the Lab's (`lab_src/src/services/study-plan.js` `STUDY_EVENTS`, committed) + `place tap`; a kit worker (K3) re-syncs the kit beside you: read the kit files at STEP 1, not from this text.
- Also in this round (small, first): a lone row named like its part draws flat, without the doubled title (Fonts, UI icons, Surfaces, Components), in `EditorRowDispatch`.
- Flow per step (new rule): implement → compile → visual walk (skill `visual-check` §1: every button pressed, every state, every Editor row changed and its effect seen; prints judged; table in the report) → automatic tests.
- A Lab worker (L2f) and a kit worker share the heavy lock; the Lab worker may write `EditorIndex.json` rows of 1.3.x: re-read under the lock before each index write.
GATE: Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Starts after F0b2 (01630a6) and after L2e's index edits plus the Architect's retag are committed (§1-3 above). You write only `builtBlocks` + `indexParts` (step 9). Heavy lock `%TEMP%/ts_heavy.lock` for every run; a run needs ≥ 1.5 GB available; every run through `EditorAutomation.Preflight()`. Commit nothing. Plan gate: `__AI_worker.md` §3.5.
Goal: every study session leaves one readable file on the tablet. The file starts only after a Yes, is closed by New visitor, and is shared without a cable. Each event carries the session id and the app's version + build, and the adaptation switch is recorded at the session's start. Every piece of visitor state belongs to a slice its owner registers, and New visitor clears all but `packs` and `study`. No visitor-facing screen this round (consent view: M2a6; Help and about: M2b). The researcher drives it from the device's dev panel.
Replaces (none survives beside the new one):
- `DeviceStateStore.App = new PlayerPrefsCardStateStore()` (`Services/Runtime/Saves/DeviceStateStore.cs:11`): **migrated** to the slice file store (one file per slice in `persistentDataPath/saves/`).
  - `PlayerPrefsCardStateStore.cs`: **deleted**. No import of old PlayerPrefs values (a dev tablet's test state; say so).
  - Its pins, **rewritten** on the new store: `PoiCardSceneTests.cs:563` and `VisitorStateIsolationTests.cs:61` (`IsInstanceOf<PlayerPrefsCardStateStore>`); `CardLocalStateTests.cs:143-160, :183` (PlayerPrefs itself).
  - The PlayerPrefs allow-list line `VisitorStateIsolationTests.cs:24`: **deleted** (shrink-only: zero lines left).
- The undeclared visitor keys: **stay as they are, now declared by their owner's slice**:
  - `CardLocalState.KeyPrefix` "ts.card." (`Card/Runtime/State/CardLocalState.cs:20`, language + mode keys included until M2a2 moves them to `profile`);
  - `UiCueService.SoundsKey` / `VibrationKey` (`Services/Runtime/Ui/Cues/UiCueService.cs:16-17`) → `prefs`;
  - `RecentSearchesManager.PREFS_KEY` (`Find/Runtime/Query/RecentSearchesManager.cs:14`) and `ViewModeControl.LastViewPrefsKey` (`Find/Runtime/Screen/Search/ViewModeControl.cs:15`) → `find`. It is registered now, ahead of M10, because New visitor must clear a participant's searches.
- `AppDiagnosticsBoot.cs:26` `ConsentAnswer.Unasked` (a constant): **migrated** to the stored answer. A Yes given later starts the recorder then (the boot runs once, :21).
- `FrameTimeWindow` (`DevTools/Device/FrameTimeWindow.cs:8`, dev builds only): **migrated** to Services, so the frame event runs in every build. `FrameTimeReadout` (`DevTools/Device/FrameTimeReadout.cs:12`) **stays** as the dev read-out over it.
- `DevSettingsPanel` (`DevTools/Device/DevSettingsPanel.cs:12-71`): **merged**. It gains the Study section; the Ask key and the tour step stay.
- `ICardEvents` / `LogCardEvents` (`Services/Runtime/Metrics/ICardEvents.cs:6`, `LogCardEvents.cs:59`; set at `Card/Runtime/Sheet/Screen/PoiCardHost.cs:79`): **stay**. The card's block events (feedback, poll, collect, nav_jump) are not in v1 (M13 declares answers).
- Shell polish from F0b:
  - `EditorRowDrawersTests.cs:119, :305` block literals: **migrated** to the index's block;
  - a lone row named like its part, drawn twice (Fonts / Fonts, UI icons / UI icons, Surfaces / Surfaces, Components / Components; `EditorRowDispatch.cs:68` flattens only a group): **merged** into the flat form.
First open:
- Tablet, fresh install of the dev build: the app looks and behaves as before (no consent asked: M2a6).
- Tap the frame-time read-out. Developer settings shows a **Study** section:
  - session "no session";
  - version "1.0.0 (N)";
  - Adaptive: On;
  - Consent: Not asked, with Yes and No buttons;
  - New visitor;
  - Export sessions (0 files).
- Yes → a readable id (`K7M-3PQ`) shows. A place tapped, a card opened and closed, a search: Export sessions opens Android's share sheet with `tilestories-session-K7M-3PQ.jsonl`.
- POI Editor:
  - 1 App › 1.7 Feedback shows three DEV lines live (the event's fields, the event list v1, the session's file); its other rows are dimmed with their block;
  - 1.3.3 › Help and about shows "What the app remembers", one line per registered slice.
Read: `ctx.py Services --focus Runtime/Saves`, `ctx.py Services --focus Runtime/Metrics`, `ctx.py AppShell`, `ctx.py DevTools`; `_6.8` README §7 (all), PORT_MAP §16, §17, §21; `_6.0` §3 (slice table + "One Forget"), §4.6, §9 Privacy; `DOMAIN_TEMPLATE.md` steps 10, 17, 19, 24 + "Hand edits left"; `Plugins/Android/SecureKeyStore.java` + `Services/Runtime/Secrets/SecretStore.cs` (the native bridge to copy); `TestKit/EditMode/Guards/CompositionRootGuardTests.cs` (the guard form); `Services/Runtime/Diagnostics/CrashReportRecorder.cs` (the append-and-flush form); skills `unity-playmode-fixture`, `unity-test-run`, `visual-check` (STEP 1), `editor-rows`.
Editor nodes: 1.7 (`ap:feedback`: `app.feedback.the-event-s-fields`, `app.feedback.event-list`, `app.feedback.session-file`); 1.3.3 (`set:help`: `app.screens.settings-and-you.what-the-app-remembers`). No row added, renamed or moved. You write `builtBlocks` += `M2a1` and `indexParts` += `ap:feedback`, `set:help` (step 9 only).
Guards, every one in this round: a pure function over a given list + one call on the real tree; a planted case handed in, never left in a scanned assembly; precondition > 0 scanned.
Build (in order):
0. **Fixes first + baseline.**
   - Run `EditorPartRegistryTests`, `EditorRowBindingTests`, `EditorRowDrawersTests`, `PoiEditorWindowHostTests` and `VisitorStateIsolationTests` on the tree as it is (L2e's index moved). List any red and fix it first.
   - (a) `EditorRowDrawersTests.cs:119, :305`: the planned line's block comes from `node.BlockOf(row)`, never a literal.
   - (b) A part whose only row bears the part's name draws flat: the foldout's title stands for the row, which draws its value and (i) without its name again.
   - Acceptance: the drawer fixture is green on the working index. Captures of 1.2.3 and 1.2.4 (dark skin) show no doubled title.
1. **Place the kit's instruments** (no edit beyond namespaces):
   - Kit `Runtime/Rules/Study/{SessionIdRule,MetricEventList,SessionLineRule}.cs` → `Services/Runtime/Rules/Study/`;
   - `Rules/Saves/SaveSliceRegistry.cs` → `Services/Runtime/Rules/Saves/`;
   - `Rules/Consent/MetricsEventRule.cs` → `Services/Runtime/Rules/Consent/`;
   - tests `ServicesStudyTests`, `ServicesSaveSliceTests`, `LabDeviceStateFixture` → `Services/Tests/EditMode/`;
   - the kit's `ServicesConsentTests` replaces Unity's (5 → 7 tests).
   - Keep Unity's `EffectKinds.cs`. Nothing else from parts 2-5.
   - Acceptance: compiles; the 15 tests (4 + 4 + 7) are green in Unity; `RulePurityTests` is green over the new folders; a re-run grep finds that no placed type name existed before (list it).
2. **Save slices: one owner registers each; the slice file store.**
   - **Composition** (as `AppDocumentFamilies.Build`, `AppShell/Runtime/AppDocumentFamilies.cs:13-19`): `AppSaveSlices.Build()` composes from:
     - `ServicesRegistrations.Register(SaveSliceRegistry)`: `profile` (empty until M2a2), `prefs`, `consent`, `packs` (Keep), `study` (Keep);
     - `CardRegistrations.Register(…)`: `card`;
     - `FindRegistrations.Register(…)`: `find`.
     Each declaration names Unity's own keys. `SaveSlices.V1` stays the reference table: a test compares ids, owners and forget kinds.
   - **Callers:** the composition is called by boot (`AppBoot.cs:10-15`), by the Editor at load (the POI Editor clears card state through the store: `PoiEditor/Editor/DetailCard/POIEditorToolWindow.DetailCard.cs:194, :216`) and by tests. No lazy self-filled static.
   - **The store:** `SliceFileStore : ICardStateStore`, one file per slice under `<root>/saves/` (`SaveFileRule.FileName`, format "slice", the declaration's version).
     - At load, `SaveFileRule.Action` gives Fresh / Current / Migrate / Reset, each with its log line.
     - A key no slice declares is refused: an error in the Editor and dev builds, never saved.
     - `ICardStateStore` gains `Keys` (the memory store has it: `MemoryCardStateStore.cs:14`). `DeviceStateStore.App` = the store at `persistentDataPath`.
     - **Reserved v1 fields** (`_6.0` §3 "Reserved fields"): `consent` holds `who` ("" until M2a6); `study` holds `condition` ("" until M2b).
   - **Guards:**
     - `EveryDomainsSaveSlices_AreInAppSaveSlicesBuild` (reuse `CompositionRootGuardTests.NotComposed<T>`, :34; planted case handed in);
     - each key constant above resolves to its slice through `OwnerOf`; a planted undeclared key is refused.
   - Acceptance (EditMode, a temp root):
     - write, then a new store on the same root reads it back;
     - a newer-version file resets (logged) and is rewritten at the next save; a corrupt file resets;
     - the composed ids are `profile, prefs, consent, packs, study, card, find`;
     - the guard's planted case is red once;
     - never a half-moved store: PlayerPrefs and the slice store are never both live.
3. **New visitor / Forget, one act.**
   - `VisitorReset.NewVisitor()` (Services): the one call for the dev panel now and for M2b's Settings › Help and about › New visitor. It:
     1. runs `registry.Forget()`'s plan on `DeviceStateStore.Current`;
     2. ends the session (`session end`, ms = the session's length; the file closed);
     3. makes a new anonymous id (`ConsentRule.NewAnonymousId`) and sets consent back to Not asked;
     4. raises one typed event, `VisitorReset.Done` (StaticState entry). Hosts that cache visitor state listen: the card closes (`SelectionEventBus.Clear`); Find reloads Recent; cues re-read their switches.
   - Never `StaticState.ResetAll` (it drops the wall's palettes: `AppShell/Runtime/StaticState.cs:14-15`).
   - Acceptance (PlayMode, LivingRoom, isolated state):
     - set up: a quiz answered, "lamp" searched, sounds off, consent Yes;
     - after New visitor: the answer is gone, Recent is empty, sounds are on, consent is Not asked, the anonymous id is new, and the old file ends with `session end`;
     - a `packs` entry and the adaptation switch survive.
4. **Consent state, the session, the local sink, the metrics port.**
   - `StudySession` (Services, composed at boot, reset by StaticState). `Answer(yes | no)` is called from the dev panel now and from M2a6's consent view later.
     - **On Yes:** `SessionIdRule.New`, then `session start` (`what = EventListV1.StartWhat(adaptation)`, plus today's profile fields: lang = the card's shown language, look = `ThemeController` style · mode; aud / len empty until M2a2), then `app consent` with what = yes.
     - **On No:** no file, no line.
     - **A relaunch with Yes stored** continues the same session (same id, same file, no second start; developer decision D2). Only New visitor ends a session.
   - `SessionFileSink` (Services):
     - each event goes through `MetricsEventRule.CleanDeclared(visit, list, …)`, then `SessionLineRule.Line` + "\n" is appended to `<root>/sessions/` + `SessionLineRule.FileName(id)`, only while `SessionLineRule.MayWrite(answer)`;
     - every line is flushed at once (the form of `CrashReportRecorder.cs:38-48`); an IO failure is one warning, never a throw.
   - **The port:** `AppMetrics.Log(feature, ev, what = null, ms = null, n = null)` (Services, StaticState entry), the one call every domain makes. An undeclared pair writes nothing and gives one dev warning.
   - **The event list:** composed like the slices (`AppMetricEvents.Build()`) from each owner's `Register(MetricEventList)`:
     - Services: `session`, `app`, `frame`;
     - Card: `card`;
     - Wall: `place` (`WallRegistrations` gains the overload);
     - Find: `search`;
     - `study mark` is M2b's.
     Guard: `NotComposed` again. Parity: the composed list = `EventListV1.M2a` without `study` (the v1 freeze; L2e's names re-synced in M2a6 unless K3 lands first).
   - `AppDiagnosticsBoot.cs:26` reads the stored answer.
   - **Isolation:** `IsolatedVisitorState` (`TestKit/PlayMode/IsolatedVisitorState.cs:11-26`) also sends the sink and slice roots to a temp folder. A full test run leaves `persistentDataPath/saves` and `/sessions` unchanged (listing before = after, in the report).
   - Acceptance (EditMode, temp root):
     - No → no file;
     - Yes → one file named by the readable id, first line `session start` with `adapt=on`, every line with `v`, `id`, `session`, `app` = "<version> (<build>)";
     - a relaunch appends to the same file;
     - New visitor writes `session end` with ms, and the next Yes opens a new file with a new id;
     - a broken last line is skipped by `SessionLineRule.Events` (the kill case);
     - an undeclared pair writes nothing.
5. **Version + build; the adaptation switch.**
   - `AppVersion` (Services): `Application.version` + the build number: on Android the package's versionCode through `AndroidJavaObject` (as `SecretStore.cs:49-61`); in the Editor 0. `SessionIdRule.AppStamp(version, build)`.
   - `DeviceBuild.BuildAndroidDevelopment` (`AppShell/Editor/Build/DeviceBuild.cs:50`) sets `AndroidBundleVersionCode` to a rising number for the build and puts the old value back after, so `ProjectSettings.asset` stays unchanged in git. Recommended source: `git rev-list --count HEAD`; the Options table may say otherwise. The `.build.log` "Identity" line (:126-127) prints it.
   - The adaptation switch: the `study` slice's `adaptation` (on by default). It is set from the dev panel, kept by New visitor (D1), and read at each session start. Its effect (off = one fixed profile for all) lands with the ProfileService in M2a2: recorded only until then.
   - Acceptance:
     - EditMode: the Editor's stamp is "1.0.0 (0)"; a planted build number reaches every event's `app`; switch off → the next start line holds `adapt=off`, and New visitor keeps it;
     - the version-code choice is a pure function, tested; the build log names it (from a DeviceBuild only if one is due: never a build for this check).
6. **Export sessions, no cable.**
   - Android:
     - one Java class `pt.tilestories.share.SessionShare` plus a minimal `ContentProvider` of our own;
     - no androidx: the last build's gradle has none (`TileStories/Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build.gradle:5-13`), while `gradle.properties:24` sets `useAndroidX`;
     - the provider is declared in `Plugins/Android/AndroidManifest.xml`: authority `pt.tilestories.app.sessions`, read grant only, the sessions folder only;
     - the share is `ACTION_SEND_MULTIPLE` with every session file, newest first, `text/plain`.
   - The Services port `ISessionExport`: the Android implementation, plus an Editor / desktop one that logs the folder path (no window opens). The pure part: `SessionExportRule.Files(listing)` returns the session files only, newest first, never a slice or crash file.
   - Acceptance:
     - EditMode: the rule (a planted crash file and a slice file are excluded);
     - PlayMode: the panel's Export button calls a fake port with exactly the session files;
     - device (Thu 17 Dec, skill `device-session`): the share sheet opens and Quick Share or Drive receives the file. Report it as "device check pending", never as done.
7. **The v1 events from their owners** (one `AppMetrics.Log` line each; call sites listed in the plan gate):
   - `place tap` where the visitor taps a marker. The selection is `SelectionEventBus.Select` → `OnMarkerSelected` (`Wall/Runtime/Selection/SelectionEventBus.cs:14`); a search result's select is not a tap (find the marker's tap site).
   - `card open` in `PoiCardHost.Show` (`Card/Runtime/Sheet/Screen/PoiCardHost.cs:183`, after `ShownPoiId` is set) and `card close` in `Close` (:243). Close carries ms = the dwell and n = the blocks that came into view while open (`NavController.TargetViewed`, `Card/Runtime/Navigation/Screen/NavController.cs:90`, or what the plan gate finds).
   - `search use`: what = `text` at the submit (`Find/Runtime/Screen/Search/SearchUIHost.cs:151`, `:217`); what = `filter` at the filter tray's apply. Never the words typed.
   - `frame perf`, once a minute while a session is open: ms = p95 of the minute's frames (a pure function under `Rules/`); what = "" until M2a4's thermal port. The sampler sits on an app object AppShell creates at boot.
   - `app error`: errors and exceptions from `Application.logMessageReceived`, what = the first 40 characters (`MetricsEventRule.WhatMax`). At most 20 a session; never re-entrant (an error inside the sink logs no event).
   - Acceptance (PlayMode, LivingRoom, consent Yes, temp root, injectable minute):
     - steps: tap a place, open and close its card, a text search, a filter, one minute of frames, one planted `LogError`;
     - read back with `SessionLineRule.Events`: exactly one of each v1 kind, in order (session start, app consent, place tap, card open, card close with ms ≥ 0 and n, search use ×2, frame perf, app error).
8. **The researcher's controls** (`DevTools/Device/DevSettingsPanel.cs`, developer English, no visitor words). A Study section:
   - the session id (or "no session") and the version stamp;
   - Consent Not asked · Yes · No;
   - Adaptive On · Off;
   - New visitor (one confirm: Start again · Cancel);
   - Export sessions (n files).
   - The gesture that opens it, Mark, Lock and the condition: M2b.
   - Acceptance:
     - PlayMode (panel built over a temp-root store + fake export): one real test per button. Yes → id + file; No → no file; Off → stored; New visitor → confirm → reset; Cancel → nothing; Export → the port with the files;
     - LOOK: captures at phone portrait (390 pt) and tablet landscape, judged (nothing clipped, 44 pt targets).
9. **The rows from the index.**
   - Add `M2a1` to `builtBlocks` and `ap:feedback`, `set:help` to `indexParts`, under the heavy lock; `render_index.py --check` 0; `shown` regenerated.
   - The four rows draw live as passives with a value from an `[EditorRow]` (F0b1's form, `Services/Editor/Design/DesignRows.cs`):
     - the event list v1: the composed list, its features and pairs;
     - the event's fields: `MetricsEventRule.Fields`;
     - the session's file: the name pattern and the device folder;
     - what the app remembers: the composed slices, one line each, Cleared or Kept.
   - Other rows of the two parts stay dimmed with their block from the index.
   - Acceptance:
     - real window (`PoiEditorWindowHost`): each row's name and (i) = the index's; each value = its composed registry (asserted); the dimmed lines carry the index's block;
     - `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests` and the Lab's `python build.py` are green;
     - LOOK: captures of 1.7 and 1.3.3, dark skin, default width + 620 pt.
TEST PLAN:
- Baseline: step 0's five fixtures (the index moved since the last CORE: L2e).
- Feature (`[Category("Services")]` + the touched fixtures), per step:
  - 1: the three kit fixtures, `RulePurityTests`;
  - 2: the store fixture, `CompositionRootGuardTests`, `VisitorStateIsolationTests`, `StaticStateGuardTests`, `CardLocalStateTests`, `RecentSearchesManagerTests`, `UiCueTests`, `DetailCardEditorTabTests` (its store cases: `:2281`, `:2341`, `:2389`);
  - 3: the New visitor flow (PlayMode);
  - 4: the sink fixture, `ServicesConsentTests`, the diagnostics verdict;
  - 5: the version fixture, `DeviceBuildTests`;
  - 6: the export rule, the panel's Export;
  - 7: the read-back flow, `PoiCardSceneTests` (its store case), Find's search scene fixture;
  - 8: the panel fixture;
  - 9: `EditorRowDrawersTests`, `EditorRowBindingTests`, `EditorPartRegistryTests`, `PoiEditorWindowHostTests`, `render_index.py --check`.
- End: **one CORE** (`Core` PlayMode + full EditMode, ~9 min). Shared ground: `DeviceStateStore` (every domain reads it), boot's composition, every assembly's isolation.
- Gates: zero failures; new tests present by name, each seen red once; `persistentDataPath` untouched by the run; captures opened and judged; times per run. FULL = the Architect's night run after the merge.
Stop when: 0-9 built, every acceptance shown, CORE green. **Budget stop order:** 0 → 1 → 2 → 3 → 4 → 5 → 6 → 8 → 7 → 9. Past ~450 k tokens, hand off the rest in that order (7 and 9 become M2a2's first steps). Step 2 is finished or reverted, never half.
Docs:
- `DOMAIN_TEMPLATE.md`:
  - step 17: visitor state = a slice in `<D>Registrations.Register(SaveSliceRegistry)`; the store routes keys by slice;
  - a new step after 18: a domain's events = `Register(MetricEventList)` + `AppMetrics.Log`;
  - "Hand edits left" gains `AppSaveSlices.Build` and `AppMetricEvents.Build`, guarded by `CompositionRootGuardTests`.
- File headers; `tools/structure/notes.tsv` for `Rules/Study`, `Rules/Saves`, `Runtime/Study`; `ctx.py --check`.
- Proposed lines → the report (the Architect edits): `_6.0` §3 slice table (`find` registered at M2a1, the `study` row, Keep); `_6.8` README §7.4 (what landed).
Out:
- **M2a2:** the profile fields aud / len, the switch's effect, `profile change`.
- **M2a4:** the thermal state, outbox, log discipline.
- **M2a6:** consent view, guardian + assent, `app/feedback.json` and its rows (metrics, ages, words), the unprompted manager.
- **M2b:** Help and about's id + version lines, Settings' New visitor action, the panel's gesture, Mark / Lock / condition.
- **M13:** card answers as events.
- **PUB:** remote senders.
- Renaming the card-named `ICardStateStore` (FUTURE); `.clinerules/`; skills.
- Paid calls: none. Git: none.
WORKER MODEL: Fable + high. Every later block copies these patterns (`_6.0` §4.4 recipe 4e: its slice, its events): the slice and event registrations, the visitor-reset event and the session's lifecycle. The store swap is shared ground every domain reads. SUBAGENTS: Unity single owner; one read-only (the call sites of `DeviceStateStore`, `SelectionEventBus.Select`, the search submit / filter, the blocks-in-view signal), Sonnet + medium.
Report extras: the composed slice and event tables; Options tables (store layout, build-number source, the share provider); the `persistentDataPath` listing before / after the run; a sample session file (the PlayMode flow's lines); each guard's planted case; tests by fixture. System notes: no.

---
