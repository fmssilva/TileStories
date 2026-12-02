# M2a · Serviços: estado do aparelho, instrumentos do estudo, offline + packs (the round briefs)

- Source: `_6.0` §4.2 row M2a, §3 (slices, Forget, words, schema), §4.6 (events, logs), §9 Privacy; `_6.8_M2_Services_Kit` README + PORT_MAP (parts 1, 2, 3, 5; §7, §15-§21); `_5.2` §3, §5; F0b1 / F0b2 reports (Editor leftovers); `EditorIndex.json` (working tree, 2026-12-02, L2e's rows included).
- Paths relative to `TileStories/Assets/Framework/` unless they start with `proj_guides/`, `Apps/` or `TileStories/`.
- Line numbers read on 2026-12-02 (HEAD `1c93ba1` + the uncommitted L2e tree). A line marked *(unverified)* was not read in code.

## The split: six rounds, one CORE each

Why six: M2a's row holds 4 owners (Services' study state; profile + scope; words; device / network / packs; media) + the L2e hand-off; one round is ~3-8 files and ≤ ~450 k tokens (`__AI_Architect.md` §5). The index's 206 `M2` rows cannot join `builtBlocks` before M2c, and a part is drawn from rows only when its block is built (`EditorRowRegistry.cs:117-118`): each round needs its own block id (Architect §2 below).

| # | Name (PT) | Migrates (Lab) | Kit files placed | Editor (index ids) | Schema | Model | Size |
|---|---|---|---|---|---|---|---|
| **M2a1** | Instrumentos do estudo: sessão, ficheiro local, Novo visitante, exportar | `services/slices.js` (committed), `feedback/feedback.js` consent gate + `fbStart`/`fbLog`, `feedback-plan.js` `fbEvent`/`fbAnonId`; the plan's instruments (kit part 5) | `Rules/Study/*` (3), `Rules/Saves/SaveSliceRegistry.cs`, `Rules/Consent/MetricsEventRule.cs`; tests `ServicesStudyTests`, `ServicesSaveSliceTests`, `LabDeviceStateFixture`, kit `ServicesConsentTests` | 1.7 `app.feedback.the-event-s-fields`, `.event-list`, `.session-file`; 1.3.3 `app.screens.settings-and-you.what-the-app-remembers` | new: slice files v1 (`profile`, `prefs`, `consent`, `packs`, `study`, `card`, `find`); none authored | Fable + high | ~420 k |
| **M2a2** | Perfil e barra de âmbito | `core/profile.js`, `core/scope.js` (rest), `services/motion.js`, 0.2 + 1.1 Editor | `ProfileRule`, `ShownRule`, `ScopeDeclarations`, `VisitorProfile`, `ShownTags`, `ProfilesDefinition`; 4 fixtures + `LabScopeFixture` | 0.2 (11 rows), 1.1 (22 of 25; 3 words rows → M2a3), 1.2.1 Mode's own row | `app/profiles.json` v1 (new); `app/design.json` (Mode field) +1; `profile`, `prefs` slices filled | Fable + high | ~420 k |
| **M2a3** | Línguas e palavras | `tools/words_csv.js` + `ui_words.csv`, `core/words.js`, `services/language.js` | `WordCellRule`, `LanguageRule`, `LanguagePacks`, `FormatRule`, `WallLanguages`, `WordCsvRule`, `WordImportRule`, `WordFileJson`, `WordFile`, `Editor/Words/*`; 3 fixtures + `LabWordsFixture` | 8.1 (3), 8.2 (4), 8.3 (5), 1.1 words (3), 1.3.3 `audience-in-settings`, 0.2 `the-other-language-under-a-word` (1.7's two words rows: M2a6, with their view) | `place` 1 → 2 (block texts → cells); `wall.json` 1 → 2 (`langs`); word files v1 (new); `words/<domain>.json` v1 (new) | Opus + high | ~450 k |
| **M2a4** | Rede, offline, pacotes e o aparelho | `services/network.js`, `offline.js`, `packs.js` (committed), feedback's outbox, `visitClock` | `NetworkRule`, `OfflineFormRegistry`, `OutboxRule`, `PackRule`, `VisitClockRule`, `DeviceTierRule`, `DeviceStateRecords`, `DeviceTierRecords`, `ServicesPolicy`, `MediaSourceRule` (its fixture mixes packs and media); 3 fixtures | 1.5 `pol:net`, `pol:packs` (first real `shows`), `pol:perf` device tier; 5.5 (2) | `app/policy.json` v1 (new); `packs` slice filled | Opus + high | ~380 k |
| **M2a5** | Média: registos e a saída de Resources | `core/media.js`, `core/effects.js` (pure parts); the plan's move | part 2 media + effects rules (not `EffectKinds`: Unity's is newer), `MediaMoveRule`; 7 fixtures + `LabMediaFixture`, `LabEffectFixture` | 5.1 (5; `MediaRow`, first number with a unit: Depicts `year`) | `media/<home>.json` v1 (new); `wall.json` 2 → 3 (drops the two `*_resources_path`); `place` 2 → 3 (typed paths → media ids) | Opus + high | ~420 k |
| **M2a6** | Gestor do não-pedido, consentimento e avisos *(waits for L2e)* | L2e: `services/unprompted(-plan).js`, `study(-plan).js`, consent (guardian + assent), `device-state.js`, `components/messages.js` `sysNotice` | K3 (to port): `UnpromptedRule` + `UnpromptedRegistry`, the consent/assent rule, `PowerSaveRule`, `AudioInterruptionRule`, the event list + `study` slice re-sync | 1.7 metrics (first real bool row), ages ×2 (first `when`), consent + guardian words; 1.5 `unprompted`, `battery-saver`; 1.2.4 `app-state-notices` | `app/feedback.json` v1 (new); `consent` slice `who` filled (reserved in M2a1) | Fable + high | ~420 k |

- **Order:** 1 → 2 → 3 → 4 → 5 → 6. Each compiles and is green alone; each joins `builtBlocks` at its gate.
- **Swap allowed:** if L2e is committed and K3 is green by M2a4's end, run M2a6 before M2a5. The 17 Dec Thursday needs consent + assent and the offline / weak Wi-Fi notices (M2a6). Media does not.
- **Pace check:** six rounds at ~1 day each end M2a around 10-11 Dec. M2b follows, so 17 Dec holds only at M1 pace (`_6.0` §4.3). At realistic pace M2b's tail slips past 17 Dec. Say so on that Thursday's list.

## Architect, before launch

**Index (one writer: L2e first)**
1. L2e's working-tree index edits are uncommitted (+129 / -23 lines: researcher tools, saver-call, Formats → passive M2b, audio mix → passive, `unprompted`, `ages`). They must be committed before M2a1 starts. M2a1 step 9 writes `builtBlocks` + `indexParts`.
2. **Sub-block ids.** Add `M2a1`…`M2a6` to `render_index.py` `STRICT_BLOCKS` (:62) and `FIELD_BLOCKS` (:64). Otherwise a retagged row leaves the scope and field checks.
3. **Retag for M2a1:**
   - part `ap:feedback` (node 1.7, compound block `M2 · M13`) → part block `M2a1`;
   - part `set:help` (node 1.3.3, `M2.0 · M2`) → `M2a1`;
   - rows `app.feedback.the-event-s-fields`, `.event-list`, `.session-file`, `app.screens.settings-and-you.what-the-app-remembers` → `M2a1`;
   - rows `app.feedback.automatic-metrics`, `.ages` (+2), `.the-consent-s-words`, `.guardian-assent-words` → `M2a6`;
   - rows `help-and-about` and `new-visitor` (part `set:help`) → `M2b`.
   Then `render_index.py --check` 0.
4. **Proposed retag of the other 216 M2/M2a rows** (before each round's launch):
   - **M2a2:** 0.2 (but `the-other-language-under-a-word` → M2a3); 1.1 (but its 3 words rows → M2a3).
   - **M2a3:** 8.1, 8.2, 8.3; 1.3.3 `audience-in-settings`; the words rows of 0.2 and 1.1 (above).
   - **M2a4:** 1.5 `pol:net`, `pol:packs`, `pol:perf` device tier; 5.5.
   - **M2a5:** 5.1.
   - **M2a6:** 1.5 `unprompted`, `battery-saver`; 0.4 `saver-call`; 1.2.4 `app-state-notices`.
   - **M2b:**
     - 0.4 (incl. `researcher`, see contradiction C2);
     - 1.3.2's 7 rows + its 4 parts. They are tagged M2a today, but they are Start + onboarding, which are M2b's screens;
     - 1.2.4 `components-card`; 1.3.3 (rest); 1.3.4; 1.3.6; 1.4 (13); 4.1's 5 cues; 1.5 `s1c` (audio interruption).
   - **M2c:** 0.1 wall picker (2); 0.6 (4); 9.3, 9.4, 9.5 (1 each).
   - **M3:**
     - 1.5 `pol:fx` guard rows and `pol:comfort`. Their storage is the EffectDirector's and the AR session's, M3 by kit §13;
     - 5.2's 36 rows: `D.effects.looks` is M3's `wall-life.json`;
     - 5.2's `D.blocks.styles` rows → M12.
5. **Index gaps:**
   - no row "videos at once (default 1)", which `_6.0`'s M2a row names: add it to 1.5 `pol:fx`, block M2a5;
   - **no row has `when`** (0 in the index): name the first dependent row. Recommended: 1.7 ages, `when: metrics on`, M2a6;
   - `shows` values are Lab paths (`D.wall.langs.opensIn`, `D.app.packs`): decide Unity's form (`<family>:<key path>`, like `field`) before M2a3 / M2a4.

**Kit gaps (K3, read-only work beside M2a1)**
6. `ProfilesDefinition.default_length = "classic"` (kit `Runtime/Data/ProfilesDefinition.cs:22`), while Unity's depth id is `normal` (PORT_MAP §14 last note). Fix before M2a2.
7. `FeedbackSettings` lacks `ages` (study 18, metrics 13). The working index's 1.7 rows store them. Fix before M2a6.
8. `EventListV1.M2a` and `SaveSlices.V1` are central lists in Services that name Card's, Find's and Wall's features and slices. That breaks `_6.0` §5 ("no static list of another domain's keys"). M2a1 keeps them only as the frozen reference; owners register.
9. Re-sync with L2e's draft (`study-plan.js` STUDY_EVENTS):
   - the kit has `place tap`; L2e lacks it;
   - L2e adds `profile change`, `unprompted shown/taken/notnow/ignored`, consent `who`, and the session start's condition.
   If L2e lands before M2a1's plan gate, K3 re-exports first and M2a1 takes the names. The schema freezes before 17 Dec.
10. Kit `EffectKinds.cs:79` is older than Unity's (Unity has "2.7", `global.on-tap`). Never copy it.
11. Kit README §7.3 says "a new `Services.Editor.asmref`". It exists already: `Services/Editor/Services.Editor.asmref`.

**Architecture calls (yours, engineering)**
12. **Who registers an app document owned by a low domain.**
    - The problem: `WallDocumentFamily` lives in Wall (L4). Services (L1) cannot name it, and Feedback has no runtime assembly. So `app/profiles.json`, `app/policy.json` and `app/feedback.json` have no registering domain.
    - Recommended: AppShell's `AppDocumentFamilies.Build` takes a guarded `AppShellRegistrations.Register(families)` for Services-owned app files (descriptor owner "Services").
    - Feedback is born as a full domain in M13. Until then AppShell registers `app/feedback.json` the same way (M2a6).
13. Config-node families share one version (`WallRegistrations.cs:12` `ConfigVersion = 1`, used at :17-19 for every node file and `places/`). `wall.json` and `place` bumps need a per-family version first: one constant per family, done in M2a3's first step.
14. `wall.json` and `place` bump numbering:
    - M2a3: wall 1 → 2 (`langs`), place 1 → 2;
    - M2a5: wall 2 → 3, place 2 → 3;
    - M3's planned "wall.json 2 → 3" becomes 3 → 4.
    Edit `_6.0` §3 :177 and kit decision 6 (it says "version 3").
15. Before M2b's router exists, M2a6's consent overlay opens at launch over the AR view. M2b moves it after Start and registers it as an overlay (no rewrite).
16. Separate brief critic for M2a1, M2a2 and M2a6: new shared patterns (`__AI_Architect.md` §6).
17. Video spike (M2a5's first step) needs a DeviceBuild. Put its scene into the 10 Dec or 17 Dec evening build (`device-session`).

**Decisions that are really the developer's (plain words, recommendation)**
- **D1 · What "New visitor" keeps.**
  - The feature: between participants the researcher taps New visitor. Everything the last visitor did is erased (answers, searches, picks, consent), and a new session starts.
  - The question: should the researcher's own settings survive: the adaptation on / off switch and the session files already recorded?
  - **Recommended: keep both.** Erasing a past participant's file by accident would lose data. The switch belongs to the study, not to the visitor.
  - It matches L2e's draft (a `study` slice kept by New visitor).
- **D2 · A crash or kill mid-visit.**
  - The question: when the app is killed and reopened during a participant's visit, does it go on in the same session file (same id) or start a new one?
  - **Recommended: same session, same file.** One participant = one file, and the M13 surveys later resume after a kill in the same way. Only New visitor starts a new session.
- **D3 · Taps on places in the event list v1.**
  - L2e's draft list dropped "place tapped"; the kit keeps it.
  - It is the cheapest measure of how much the visitor explored the wall (engagement, RQ).
  - **Recommended: keep `place tap` in v1.**
- **D4 · Crash reports in the test build.**
  - Today a development build always writes a local crash file, consent or not (kit decision 3; `AppDiagnosticsBoot.cs:26-27`). The user tests run a development build.
  - The file stays on the tablet and holds no name or answer, but §9 says "without consent nothing is recorded".
  - **Recommended:** keep the local crash file always, and add one line about it to the ethics text. The alternative (crash file only after Yes) loses crash data from participants who say No.

## Plan or index vs code (cite, fix in the docs)
- **C1** `_6.0` §3 :177: "M2a: wall.json 1 → 2, place 1 → 2". Config families share `ConfigVersion = 1` (`Wall/Runtime/WallData/WallRegistrations.cs:12,17-19`), and kit decision 6 says `langs` in "wall.json version 3". See 13-14.
- **C2** `_6.0` M2a row puts Export sessions and the adaptation switch in M2a. The index row `tools.the-preview-bar.researcher` (working tree) puts "Adaptive On / Off … Export sessions" in block M2b. M2a1 puts them on the existing dev panel (`DevTools/Device/DevSettingsPanel.cs:8-12`, opened by a tap on the frame-time read-out). M2b adds the gesture, Mark, Lock and the condition. Split the row's help or retag.
- **C3** Index 1.3.2 is tagged M2a (F0b1 retag). `_6.0` M2b "migrates the Lab's screens whole (… onboarding …)". Retag M2b (§4).
- **C4** `_6.0` M2a "every event carries … the app version + build". No build number exists:
  - `DeviceBuild.cs:50-85` never sets one;
  - `TileStories/ProjectSettings/ProjectSettings.asset:147` holds `bundleVersion: 1.0.0`;
  - `:180` holds `AndroidBundleVersionCode: 1`.
  M2a1 step 5.
- **C5** `_6.0` §5 kits rule vs the kit's central `SaveSlices.V1` / `EventListV1.M2a`. See 8.
- **C6** `_6.0` M2a "media records + looks (`MediaRow`)" vs the index's 5.2 (36 rows of `D.effects.looks` / `D.blocks.styles`, block M2). Kit README: looks are M3's `wall-life.json`. Retag (§4).
- **C7** `_6.0` §9 "Open" still lists "how a session file leaves the tablet". The developer settled it: Export sessions → Android's share sheet. Move it to settled.
- **C8** `_5.2` §5 says `WordsRow` = M3, while F0b1's decision says M2a builds it. M2a3 builds it; fix `_5.2` §5's Drawer column.
- **C9** `EditorRowDrawersTests.cs:119` pins "planned, M15" and `:305` pins another "planned, M15". The working index moves Formats to `passive`, block M2b, so :119 fails once L2e commits. M2a1 step 0.

---

## `And now: Unity block M2a1 -- Services · Instrumentos do estudo: sessão, ficheiro local, Novo visitante, exportar`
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

## M2a2 · Perfil e barra de âmbito (outline)
- **Goal:** the visitor's profile is resolved once per change from data (audiences, depths, traits, defaults, style, mode, motion, text step), and every look and shown-rule reads it. The Editor's scope bar (0.2) sets the window's one scope; 1.1 Profiles is drawn from rows.
- **Replaces:**
  - `ThemeModeRule.Shown` (`Services/Runtime/Ui/Theme/ThemeModeRule.cs`): **merged** into `ProfileRule.Mode`.
  - The card's per-wall language + mode picks (`CardLocalState.cs:96-122`, keys `ts.card.<wall>.language` / `.mode`): **migrated** to the `profile` slice (the Lab's `P.profile`). The card reads the ProfileService.
  - `POIEditorToolWindow.Outline.cs:149` `Dimensions(…, null, null)`: **migrated** (audiences and depths from `app/profiles.json`).
  - The per-part "Design cells edit …" line (`EditorRowDispatch.cs:53-56`, "until the scope bar shows it"): **deleted**.
  - `card_settings.default_mode` → Mode's own field in `app/design.json`: **migrated**, with its migration. 4.1's row becomes a reference in M2c.
- **Steps:**
  1. Place the part 1 rest (+ `LabScopeFixture`). Fix kit gap 6 first.
  2. The `app/profiles.json` family (App scope; registered per Architect 12).
  3. ProfileService + MotionService runners. Each fills `ProfileContext` from data and the device and resolves once per change; `ProfileChanged` event.
  4. The adaptation switch's effect: off → `ProfileRule.Defaults` for every visitor, the picks ignored, recorded. `profile change` if K3 landed. The session start's aud / len filled.
  5. `[Scoped(kind)]` on Data fields, read once into `ScopeDeclarations` (kit decision 2).
  6. 0.2 scope bar: Style · Mode · Language (the first `PickRow`, registry = 8.1's list) · Audience · Depth, writing `IEditorPartHost.Scope` (`EditorPartContext.cs:26`). It also holds:
     - ⚠ n empty (`ProfileValues.EmptyAll`);
     - Filling an empty field (`fill`);
     - the empty-cell choice ("(style's own)" first, back to empty) and the Varies mark;
     - Text size and Reduce motion passives.
  7. 1.1:
     - defaults: two choice rows; two refs, Language with its `shows` once Architect 5 is settled;
     - The audiences: the first list drawer + per-item rows (an `[EditorRow]` form that takes the item); traits nested;
     - Depth groups;
     - the 3 words rows dimmed until M2a3.
- **Acceptance:**
  - the kit's ~40 profile / scope / shown tests are green in Unity;
  - a Fun visitor sees Fun's cells and Expert's hidden blocks stay hidden (PlayMode, LivingRoom);
  - adaptation off: two different picks give the same resolved profile;
  - the bar sets one scope that every cell row reads (real window, four Style × Mode × two languages);
  - Varies shows when cells differ;
  - `app/design.json` and `card.json` are byte-identical after open + Save, except the migrated field (fixture pair);
  - the list drawer adds, removes and moves an audience with one Undo each.
- **Waits on:** M2a1 (slices, the switch). Kit gap 6. Architect 12, 13.

## M2a3 · Línguas e palavras (outline)
- **Goal:** every visitor word comes from its domain's word file or its owner's word cells, read by language with no fallback across languages. The importer is re-runnable. Words are edited on their element (`WordsRow`).
- **Replaces:**
  - `CardStrings`, `CardStringTable`, `CardStrings.asset` (`Services/Runtime/Words/`) and `Apps/LivingRoom/Resources/LivingRoom/LivingRoomCardStrings.asset`: **migrated** to `Card.words.json` + `Apps/LivingRoom/Data/words/card.json`. The 30 retired words are deleted with their uses; the 5 `time_*` go to `WallTime.words.json` (kit question 15).
  - `CardLanguageRule` (`Services/Runtime/Words/CardLanguageRule.cs`): **merged** into `LanguageRule.Resolve`, then deleted with `WallLanguages`.
  - `BlockFieldReader.Pick`'s fallback (`Card/Runtime/Blocks/BlockFieldReader.cs:24, :49`): **migrated** to `WordCellRule.For`. Card tests that expect the fallback change on purpose (kit notes).
  - `LocalizedEntry` (`Services/Runtime/Words/LocalizedEntry.cs`): **migrated** to `ScopeCell` (card block texts, `place` 1 → 2).
  - `wall.json` `languages` (`WallDataFileMap.cs:52`): **migrated** to `langs` (`WallLanguages`), wall 1 → 2.
  - `CardStringSources` (a `.Shared` registry in `10` §1.4): stays or becomes the wall's rewording file. Decided in the plan gate.
- **Steps:**
  1. Per-family config versions (Architect 13).
  2. Place part 1 words + part 3.
  3. Run the importer: 15 domain files (1754 words, `WORDS_SPLIT_REPORT.md`). Re-run after L2e's `ui_words.csv` commit.
  4. Services' word service: chain wall → app → framework, same language only.
  5. `WordsRow` (Aa on the element: one field per language and audience, the other language muted under it).
  6. Card texts → cells: the migration + fixture pair; LivingRoom re-saved.
  7. The no-fallback test + the list of words that go empty.
  8. LanguageService + `WallLanguages`; 8.1 list (M2a2's list drawer) + Ready for visitors passives.
  9. The missing-translations data.
  10. The translator export / import (budget tail → M2c).
- **Acceptance:**
  - 7016 reads equal the Lab's (the split's check, now in Unity);
  - every LivingRoom card text reads the same before and after (PT + EN), except the declared empty list;
  - a re-run of the importer changes no byte;
  - an author's changed cell survives a re-run;
  - `WordsRow` writes one cell, and Undo restores it;
  - `place` and `wall` migrations pass their fixture pairs; the bake stays green.
- **Waits on:** M2a2 (the language pick, the list drawer). L2e's CSV commit (re-run is designed). Architect 5 (`shows`), 13, 14.

## M2a4 · Rede, offline, pacotes e o aparelho (outline)
- **Goal:** the app knows live / Wi-Fi / slow / offline from the device, and each feature declares its offline form. Waiting sends survive. Packs follow the Wi-Fi rule on the installed groups. The device tier reads the device. Logs carry one tag.
- **Replaces:**
  - `_6.9`'s device-tier pointer → `DeviceTierRule` placed;
  - raw `Debug.Log` (~120): a ratchet; `DevLog` (`Services/Runtime/Logging/DevLog.cs`) gains a per-domain switch on the dev panel;
  - no direct `Application.internetReachability` read exists today (grep 2026-12-02): `NetworkService` is new.
- **Steps:**
  1. Place.
  2. `NetworkService` (reachability each second or on a change; a request past its timeout = slow) → `NetworkRule.Follow`.
  3. `OfflineFormRegistry` filled by each Host at boot: 8 forms. Voice's form = "the words shown, silent" (kit question 14, `_6.0` §9).
  4. The outbox store, for PUB's senders. The local sink never waits.
  5. `PacksSlice` in `packs`; `PackRule` on the installed groups.
  6. `app/policy.json` family (`PacksPolicy`, `OfflinePolicy`).
  7. `DeviceTierRule` + a thermal port (null until Adaptive Performance, M3). `frame perf`'s what = the thermal state.
  8. The visit clock (started at the session's start until M2b's welcome).
  9. Log discipline: tag `TileStories`, the `Debug.Log` ratchet guard.
  10. 1.5 rows: `pol:net`; `pol:packs` (the first real `shows`); `pol:perf`'s device tier passive. 5.5 list + offer row.
- **Acceptance:**
  - the kit's network / packs / tier tests are green in Unity;
  - the offline step (EditMode on `NetworkRule`): a metric waits offline, and Back online sends the outbox oldest first;
  - a pack refuses to load off Wi-Fi under the rule;
  - `adb logcat -s TileStories` shows only ours (device check pending);
  - the ratchet's count is in the report.
- **Waits on:** M2a1. The notices' look (banner, mark, Back online) goes through the unprompted manager in M2a6. Battery saver and a call: M2a6.

## M2a5 · Média: registos e a saída de Resources (outline)
- **Goal:** every picture, sound, video and model a wall shows is a media record in `Data/media/<home>.json`. Its file sits in `Content/Media/<home>/` and loads by id through Addressables. LivingRoom's files move with the same bytes. `MediaRow` names records in the Editor.
- **First:** the video spike on the tablet (a video plays from its group; plan B: uncompressed), in the next due DeviceBuild (Architect 17).
- **Replaces:**
  - `wall.json` `media_resources_path` + `default_media_library_resources_path` (`WallDataFileMap.cs:53-54`; LivingRoom `wall.json:5`): **deleted**, wall 2 → 3.
  - `PoiCardHost.cs:200` `new ResourcesMediaSource(settings.media_resources_path)`: **merged** into a picking source (`MediaSourceRule.Pick`).
  - `ResourcesMediaSource`, `ScopedMediaSource`, `IMediaSource`: **stay** (kit §13).
  - `CardMediaLibrary` / `Lookup`: **stay** for the default stock.
  - `Apps/LivingRoom/Resources/LivingRoom/` and `MarkerAssets/Resources` (44 files under LivingRoom Resources folders, `Tests/Fixtures` included; G10 ratchet "leaves at M2a / M3"): the card media **move** to `Content/Media/<home>/` with `.meta`; marker assets stay for M3.
  - `SOURCES.md` → the records' credits.
  - A block's `asset_by_language` → the media id (`place` 2 → 3).
- **Steps:**
  1. Spike.
  2. Place.
  3. Media folder family (Wall + App scopes).
  4. `AddressablesMediaSource` + groups generated from records (section × tier).
  5. The move + the move test (`MediaMoveRule.Compare`: no Lost, Changed or IdClash; hashes before / after).
  6. `MediaRow` (thumb, name, "Edit in 5.1 ›", "x (missing)").
  7. 5.1 rows: each record (list drawer), depicts (the first unit: `year`), role, review queue, used in N.
  8. Effects: kinds + cues registered (every code-made sound is a cue).
  9. The "videos at once" row (index gap 5).
  10. The credits data for M2b's About.
- **Acceptance:**
  - every media field of every LivingRoom place resolves to the same bytes before and after;
  - `NoNewResourcesFolderTests`' LivingRoom line shrinks;
  - a credit missing in one language is a warning, never a block (the developer's 2026-12-01 answer);
  - fixture pairs for `wall` and `place`;
  - the base build's size report is no larger.
- **Waits on:** the spike's device result; M2a2's list drawer; M2a3's `place` 1 → 2.

## M2a6 · Gestor do não-pedido, consentimento e avisos (outline; waits for L2e)
- **Goal:** one manager decides everything unprompted: system notices first, and an offer waits. The consent panel (guardian consent + child assent) asks at the start, and its answer drives the session file. System notices show through the manager: offline, weak Wi-Fi, no voice, low battery (AR states join in M3). Battery saver and a call each have one line.
- **Replaces:**
  - M2a4's network banner with no view → the system notices' dock;
  - `PackRule.OfferDue` → through the manager;
  - the gallery's hard-coded consent page (`Services/Dev/ComponentGallery/ComponentGalleryPages.cs:346-361`) → the one consent view on the kit's components, words from the word files (the gallery shows that view);
  - `ConsentRule` gains `who`; `SessionLineRule.MayWrite` gains the child's path (kit §7.6.2);
  - the dev panel's consent buttons stay, as the researcher's.
- **Steps:**
  1. K3 outside Unity: kit §7.6 items 1-3, gaps 7 and 9.
  2. Place.
  3. `UnpromptedRule` / `UnpromptedRegistry` in Services; Services' and Wall's system notices registered.
  4. The notices' view (1.2.4 `app-state-notices`).
  5. The consent overlay (Architect 15): the four lines; More → Your privacy; guardian + assent screens; the ages from `app/feedback.json`.
  6. The `app/feedback.json` family (Architect 12) + 1.7 rows: metrics (the first real bool row), ages (first `when`), consent + guardian words (M2a3's `WordsRow`).
  7. 1.5 `unprompted` passive, `battery-saver` (later → decided); the dev panel's simulated saver and call (`saver-call`).
  8. The event list re-sync + the v1 freeze (before 17 Dec).
- **Acceptance:**
  - the kit's manager tests are green in Unity;
  - an offer waits behind a system notice (PlayMode);
  - No → no file, Yes → file;
  - a child path writes only after guardian Yes + assent;
  - the consent's lines come from `Services.words.json` in PT and EN;
  - airplane mode and weak Wi-Fi notices (device check 17 Dec);
  - the frozen list = L2e's committed list (parity test).
- **Waits on:** L2e committed + K3 green; M2a3 (words); M2a4 (network sources).
