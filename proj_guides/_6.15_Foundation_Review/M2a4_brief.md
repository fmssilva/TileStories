## `And now: Unity block M2a4 -- Services · Rede, offline, pacotes e o aparelho` (two parts, one builder round each)
GATE (every part): Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Part 1 starts after the round before it on this branch is committed (M2a3 part 4 or M2b2, whichever is last: it needs nothing from them but M2a3 part 2's `AppWords`, landed in 7aa6f50); part 2 starts after part 1's commit. Heavy lock `%TEMP%/ts_heavy.lock` (packet §4: take and release in one guarded block; `owner.txt` = lane | tier | what | time; waiters give up after 8 min and retry; never held idle) for every Unity run, capture session and index write; a run needs ≥ 1.5 GB available; every run through `EditorAutomation.Preflight()`; `execute_code` with `compiler: codedom`. Flow per step: implement → compile → visual walk (skill `visual-check` §1) → automatic tests; never touch a script after the last compile before a run. Index writes: under the lock, the file re-read first. Commit nothing. No plan gate: this brief is the approved plan; every question below is decided.
Paths relative to `TileStories/Assets/Framework/` unless they start with `proj_guides/`, `Apps/` (= `TileStories/Assets/Apps/`), `tools/` or `TileStories/`. Read on 2026-12-03 at 82a5abc. Code is cited by file + symbol (line numbers drift); a line marked *(unverified)* was not read in code.

Goal: the app knows Wi-Fi / mobile data / slow / offline from the phone and keeps one notice state for it; each feature's offline form is registered by its owner; what waits to be sent survives a restart; the visit pack follows the Wi-Fi rule with pause, resume and Not enough space, over a local stand-in source (all media stay installed for January); the phone's tier is measured at start; every TileStories log line carries one tag. In the POI Editor, App › 1.5 › Without a network, Packs and downloads and the phone's tier, Library › 5.5's offer and Settings' Downloads switch are drawn from rows. The notices' look (banner, mark, Back online, the offer) is M2a6's: this block builds the state and the dev panel's view of it.

| Part | Name (PT) | Steps | Model | Size |
|---|---|---|---|---|
| **1** | A rede, as formas sem rede, a caixa de saída, o ficheiro de política e os registos | 0-8 | Opus + high | ~360 k |
| **2** | Os pacotes, o nível do aparelho e as linhas de 1.5, 5.5 e Downloads | 0-5 | Opus + high | ~340 k |

Replaces (the whole block; none survives beside the new one):
- **Nothing reads the network today** (grep 2026-12-03: no `internetReachability`, no `NetworkReachability` in `Assets/`; the one `UnityWebRequest` is `Wall/Runtime/Session/WallConfigLoader.cs`, a local StreamingAssets read). `NetworkService` is new (part 1).
- `Services/Runtime/Logging/DevLog.cs` (`LogDomain`, `DevLog.Detail`): **merged** into the tagged logger; its per-domain switch gains the device's dev panel (part 1). The Editor menu that sets `DevLog.Enabled` *(unverified name: "TileStories > Detail Logs", from `DevLog`'s comment)* stays.
- Raw `Debug.Log(` (counted 2026-12-03: 75 in `Assets/`, 30 outside `Tests/` and `Editor/`; the plan's "about 120" is stale): **a ratchet**, shrink-only, from the count the builder measures (part 1).
- `Services/Runtime/Study/StudySampler.cs` (`frame perf` writes `what = ""`): **migrated** to the thermal state's word (part 2).
- `_6.9_M3_Wall_Kit` §8.1's pointer → kit `Rules/Device/DeviceTierRule.cs` **placed** in Services (part 2). No Unity tier code exists (grep `DeviceTier` 2026-12-03: none).
- Index: 1.5's reference row `app.policy.the-pack-tier-budgets-and-the-wi-fi-rule` (`to: library.packs`, `shows: D.app.packs`) points the wrong way: the Lab edits the budgets and the Wi-Fi rule **in 1.5** (`lab_src/src/services/packs.js` `edPart("pol:packs")`) and 5.5 refers back (`edPart("ml:offer")` `edRefRow(... "1.5","pol:packs")`). **Replaced** by four bound rows in 1.5 and a reference in 5.5 (Architect, before launch).
- **Stay:** `ServicesSaveKeys.PacksPrefix` (`ts.packs.`, declared, unused until part 2); `StudySampler` itself; the wall's StreamingAssets loader; `DevSettingsPanel`'s Study, Ask and Guide sections.

Decisions (taken; do not reopen):
- **No probe.** The app never calls a server to test the network. Live / Wi-Fi / offline come from `Application.internetReachability`; Slow comes from a live request past its timeout, reported by its owner (`NetworkService.Requested(ms, timedOut)`). No live request exists yet (Ask, M5a): until then Slow comes only from the dev panel's stand-in.
- **One network state for the app:** `AppNetwork.Service` (a StaticState entry, as `AppProfile`), read at each call, never cached. The notice's memory (`NetFollow`) and its two timers live in it; no view this block.
- **The card's own offline state waits for the card's states (M12):** `NetStep.CardOffline` is kept in the state, nothing draws it; while a card is open the notice is the mark (as `NetworkRule.Follow` already says).
- **Offline forms are data each owner registers**, built feature or not (as the event reference): `ask`, `tour`, `voice` → Guide; `links` → Card; `pack`, `send` → Services; `wall` → Wall; `you` → AppShell. Words exactly the Lab's (`Services/Tests/EditMode/LabDeviceStateFixture.cs` `OfflineForms`); the voice's form is L2e's ("The words shown, silent (a recorded clip still plays)"), never the phone's voice.
- **The outbox is not visitor state:** one file of its own, `<store root>/outbox/outbox.json` (the waiting entries only, `OutboxRule.Persisted`), beside the session files; New visitor keeps it (a past visitor's consented sends still go). No sender exists until PUB: `IOutboxSender` has no implementation but the tests' fake. The local session sink never waits.
- **`app/policy.json` holds one record, `PolicySettings`** (`packs`: `PacksPolicy`, `offline`: `OfflinePolicy`), in the kit's `Data/ServicesPolicy.cs`, registered by AppShell for Services (the `Profiles` precedent, `AppShell/Runtime/AppShellRegistrations.cs`). M3's `EffectPolicy` (with `tiers`) joins this record later; until then the tier rule reads `new DeviceTierPolicy()` (the kit's defaults).
- **The visit clock starts when the wall first shows** (the stand-in for M2b's welcome: `VisitClockRule.Start(t0, "welcome", now)`), and again after New visitor and after 30 minutes away (`AwayEndsVisit`, measured over `OnApplicationPause`).
- **The tag:** `TsLog` (Services) writes every TileStories line through `Debug.unityLogger` with the tag `TileStories`, and on an Android player also through `android.util.Log` under the tag `TileStories` (so `adb logcat -s TileStories` shows only ours; the line also appears under Unity's own tag). Device and release builds: one-line summaries, warnings, errors; detail only through `DevLog` per domain, off by default.
- **The visit pack in January:** every medium is installed. In a build the Full pack reads as on the phone (`PackState.Done`, the offer never due, Downloads says "On your phone"). The stand-in source runs only from the dev panel of a development build and in tests (developer decision P1 below).
- **The tier's frame time is the frame's work:** `FrameTimingManager`'s CPU frame time (Player Settings `enableFrameTimingStats` turned on), never `Time.unscaledDeltaTime` (the app sets no `targetFrameRate`: Android's default 30 fps would read every phone as Low). No timings (the Editor, an unsupported device) = too few samples: the hint (RAM) decides, as `DeviceTierRule.FromWarmup` says.
- **The thermal port stays null** (Adaptive Performance's package is not installed; only `com.unity.modules.adaptiveperformance` is): `DeviceTierRule.Warning(null)` = None; `frame perf`'s what = `none` | `imminent` | `throttling`.
- **Settings' Downloads area is Services':** a `SectionDef("downloads", …)` registered for host `settings` and a `DownloadsView` for M2b5's Settings to mount; until M2b5 it shows in the dev panel and the component gallery.
- Tracker: one section per part, above the last.

Traps for every part:
- **The lock is long-held at night.** Do pixel-free work meanwhile; retry; never a capture, a run or an index write without it.
- **Services (L1) cannot read Data (L3).** `PolicySettings` compiles into `TileStories.Data` (`Services/Runtime/Data/Services.Runtime.Data.asmref`); the kit's `ServicesPolicy.cs` keeps its namespace `TileStories.Data`. A Services service takes plain inputs (`anyNetwork`, `markOnly`, `slowWaitS`); AppShell's host turns the record into them.
- **Read `DeviceStateStore.Current`, `AppNetwork.Service`, `AppProfile.Service` at each call,** never cached: `IsolatedVisitorState` swaps them per test. A new static holder joins `AppShell/Runtime/StaticState.cs` `Entries` or `StaticStateGuardTests` goes red.
- **Never `StaticState.ResetAll` under a running wall** (it drops the wall's palettes).
- **The slice store refuses an undeclared key:** packs keys go under `ServicesSaveKeys.PacksPrefix`.
- **The binding guard** (`PoiEditor/Editor/Shell/EditorRowRegistry.cs`): `field` or `[EditorRow]`, never both; `options` and `source` never both; a typed `default` is a fresh record's value; a bound row's help never contains the word "Lab".
- **`EditorNotice` popups freeze an MCP run:** `EditorAutomation.Begin("mcp")` to drive the Editor. **Drawers are called as delegates,** never `MethodInfo.Invoke`. **CodeDom is C# 6:** split long scripts.
- **Compose through AppShell only:** every new `Register(<registry>)` is called from one `App<Thing>.Build()` in AppShell and guarded by `CompositionRootGuardTests.NotComposed<T>` with a planted case handed in.
- **The Lab worker may be live** on `lab_src/` and `__curr_plan_tracker.md`. Read the Lab; write only `lab_src/EDITOR_INDEX.md` through `render_index.py`.
- `ctx.py Services` is over its cap: use `--focus` and `--find`.

ctx alert to copy into each report (re-read the number):
> CTX ALERT: Services over its 70000-char cap at full detail; 18 compression step(s), 3 listing(s) cut (listed in section 9).

---

## `M2a4 part 1 -- A rede, as formas sem rede, a caixa de saída, o ficheiro de política e os registos`
GATE state left by the planner (2026-12-03): the tree compiled at 82a5abc; no opening test run (the last commit's CORE = green baseline). **Owed, your first act under the lock:** one Game-view capture + one POI Editor capture, opened; "before" prints (dark skin, 880 + 620 pt) of App › 1.5 Policy (its foldouts closed and Without a network open) and of the dev panel (tap the frame-time read-out in Play Mode).

First open:
- **Tablet, dev build:** the app looks as before. Dev panel › **Network**: "The phone: Wi-Fi" (the real reading), a stand-in row Phone's own · Wi-Fi · Mobile data · Slow · Offline, the notice now (None · Banner · Mark · Back online) and Waiting to send: 0. Airplane mode → "Offline", the notice Banner, then Mark after 6 s; back → "Back online", then None. **Logs:** five detail switches (Wall, Markers, Lod, Search, Card, Tracking), all off.
- **`adb logcat -s TileStories`:** only TileStories lines (device check pending).
- **POI Editor › App › 1.5 › Without a network:** Tell the visitor (Banner, then a mark · A mark only), A slow network waits (6 s), then one read-only line per feature's form (eight), each "Offline: … · Slow: … · shows on …".

What the builder must read first (in this order):
1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`.
2. Kit `proj_guides/_6.8_M2_Services_Kit/`: `Runtime/Rules/Network/NetworkRule.cs`, `OfflineFormRegistry.cs`; `Runtime/Rules/Outbox/OutboxRule.cs`; `Runtime/Rules/Visit/VisitClockRule.cs`; `Runtime/Records/DeviceStateRecords.cs`; `Runtime/Data/ServicesPolicy.cs`; `Tests/EditMode/ServicesNetworkTests.cs`. README §7.1, §7.4 ("Network and packs"); PORT_MAP §18, §19.
3. The Lab (behaviour and words): `proj_guides/_4.2_TileStories_Lab/lab_src/src/services/network.js` (whole, 85 lines), `offline.js` (14 lines).
4. M2a1/M2a2's idiom: `Services/Runtime/ServicesRegistrations.cs`; `Services/Runtime/Study/AppMetrics.cs`, `StudySampler.cs`; `Services/Runtime/Profile/ProfileService.cs` (`AppProfile`); `AppShell/Runtime/AppBoot.cs`, `AppStudy.cs`, `AppMetricEvents.cs`, `AppShellRegistrations.cs`, `AppDocumentFamilies.cs`, `StaticState.cs`; `TestKit/EditMode/Guards/CompositionRootGuardTests.cs` (`NotComposed`).
5. The dev panel: `DevTools/Device/DevSettingsPanel.cs` (the `Section("Study")` block and its `Button(...)` helper).
6. Logs: `Services/Runtime/Logging/DevLog.cs`; `Services/Tests/EditMode/DevLogTests.cs`; the ratchet form `TestKit/EditMode/Guards/NoNewResourcesFolderTests.cs` and `PoiEditorPartialRatchetTests.cs`; `Services/Runtime/Secrets/SecretStore.cs` (the `AndroidJavaObject` form).
7. The row model: `PoiEditor/Editor/Shell/EditorRowDispatch.cs` (whole, 169 lines), `EditorRowAttribute.cs`; `PoiEditor/Editor/Kit/EditorRowDrawers.cs` (`Value`, `Passive`, `Reference`); `Services/Editor/Study/StudyRows.cs` (an `[EditorRow]` passive over a composed registry).
8. The index: node 1.5 (`app.policy`); a dump helper the planner left (a reboot may clear it): `C:\Users\franc\AppData\Local\Temp\claude\40339de5183b80ad\2bab6f8c-33fb-4cd2-9e78-7d5d95377279\scratchpad\m2a3_index.py` (`PYTHONIOENCODING=utf-8 python m2a3_index.py 1.5`).
- `ctx.py Services --focus Runtime/Study`, `ctx.py AppShell`, `ctx.py DevTools`.

Traps I saw (part 1):
- **`LabDeviceStateFixture` is already in Unity** (placed by M2a1, identical to the kit's): do not copy it again.
- **The kit's `ServicesPolicy.cs` has no root record:** add `PolicySettings` in the same file (two fields, `packs` and `offline`), no own `format` / `version` fields (as `AppShell/Runtime/Data/AppShellSettings.cs` `AppScreensSettings`; `app/screens.json` shows the family writes the header). List it for the kit to mirror.
- **A fresh `PolicySettings` writes nothing** (the canonical writer drops a field equal to its initializer, recursively): LivingRoom gets no `app/policy.json` until an author changes a value.
- **`Application.internetReachability` is cheap but polled:** once a second on the app object plus at `OnApplicationFocus(true)`; never in `Update` every frame.
- **The stand-in overrides the reading, never the rule:** the dev panel and the tests set `NetworkService.StandIn` (null = the phone's own); `NetworkRule.Follow` runs on whatever the state is.
- **Timers are the service's, on unscaled time,** advanced by the host's tick (the banner folds after `NetStep.FoldAfterMs`, Back online clears after `ClearAfterMs`): tests drive a fake clock, never wait.
- **`android.util.Log` per line costs a JNI call:** cache the `AndroidJavaClass` once; summaries only (detail lines are off on a device by default).
- **`DevLog.Enabled` is a mutable static:** it already exists; if `StaticStateGuardTests` / `MutableStaticScan` lists it, keep its line, do not add a second holder.
- **Eight offline forms, five domains:** Guide has `Guide/Runtime/GuideRegistrations.cs`, Card `Card/Runtime/CardRegistrations.cs`, Wall `Wall/Runtime/WallData/WallRegistrations.cs` (not in `Runtime/`'s root), AppShell `AppShellRegistrations.cs`, Services `ServicesRegistrations.cs`.

Index edits (yours, under the lock, the file re-read first; before the first C#). The Architect's retag (below, "Architect, before launch" 1) is done before you start: check it, do not redo it.
1. Node 1.5, group `app.policy.without-a-network` (part `pol:net`): add two rows before its passive, exactly:
   - `{"id": "app.policy.without-a-network.tell-the-visitor", "name": "Tell the visitor", "kind": "row", "status": "decided", "part": "pol:net", "block": "M2a4", "field": "app.policy:offline.notice", "options": [{"key": "banner", "name": "Banner, then a mark"}, {"key": "mark", "name": "A mark only"}], "cell": "none", "default": "banner", "help": "When the network drops: a slim banner over the wall (You're offline, what still works, OK), folded after the slow network's seconds to a small Offline mark under the search; the mark opens it again. A mark only: just the mark. When the network is back: Back online, and what waited is sent."}`;
   - `{"id": "app.policy.without-a-network.a-slow-network-waits", "name": "A slow network waits", "kind": "row", "status": "decided", "part": "pol:net", "block": "M2a4", "field": "app.policy:offline.slowWait", "range": {"min": 3, "max": 15, "step": 1, "unit": "s"}, "cell": "none", "default": 6, "help": "Seconds a live request (an answer, a live voice) waits on a slow network before it takes its offline form."}`.
2. The passive `app.policy.without-a-network.each-feature` gains `"part": "pol:net"`, `"block": "M2a4"`, `"source": "OfflineFormRegistry"` (it has no part today: `AllRows` reads it under the group).
3. Step 8: `builtBlocks` += `M2a4`; `indexParts` += `pol:net`. `render_index.py`, then `--check` 0. No other row added, renamed or moved.

Build (in order):
0. **GATE + index edits 1-2.** Acceptance: the captures opened; `--check` 0; `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests` green on the edited index.
1. **Place the kit's part** (namespaces only).
   - `Runtime/Rules/Network/{NetworkRule,OfflineFormRegistry}.cs` → `Services/Runtime/Rules/Network/`; `Runtime/Rules/Outbox/OutboxRule.cs` → `Services/Runtime/Rules/Outbox/`; `Runtime/Rules/Visit/VisitClockRule.cs` → `Services/Runtime/Rules/Visit/`; `Runtime/Records/DeviceStateRecords.cs` → `Services/Runtime/Records/`; `Runtime/Data/ServicesPolicy.cs` → `Services/Runtime/Data/` (+ `PolicySettings`).
   - Tests: `ServicesNetworkTests` (5) → `Services/Tests/EditMode/`.
   - Acceptance: compiles; the 5 green in Unity; `RulePurityTests`, `DataInertTests` green; a grep that no placed type name existed before (`NetState`, `NetNotice`, `NetFollow`, `NetStep`, `NetworkRule`, `OfflineForm`, `OfflineFormRegistry`, `OfflineRule`, `OutboxState`, `OutboxRule`, `VisitClockRule`, `PacksSlice`, `OutboxEntry`, `PacksPolicy`, `OfflinePolicy`), listed.
2. **The `app/policy.json` family.**
   - `AppShellRegistrations.Policy = new WallDocumentFamily<PolicySettings>("app.policy", "app/policy.json", 1, "Services", WallDocumentScope.App)`, added in `Register(WallDocumentFamilyRegistry)`.
   - `AppShell/Runtime/AppPolicyHost.cs`: reads the record through `WallSession.Documents` where the wall's documents arrive (as `AppProfileHost`), and on a live push (one `ILivePlayModeApplier`, the `LivePlayModeScreensApplier` precedent in `PoiEditor/Editor/LivePlayModeConfig/`); hands `markOnly`, `slowWaitS` to `AppNetwork.Service`.
   - Acceptance: load, Save, reload; a fresh wall writes no file; `WallDocumentFamilyTests`, `CompositionRootGuardTests`, `LivePushFamiliesTests` green.
3. **The network, one state.**
   - `Services/Runtime/Network/NetworkService.cs` (plain C#): `Reachability` (an `int` read through a `Func<int>` handed in), `StandIn` (`NetState?`), `Requested(ms, timedOut)` (a timed-out request marks Slow until a request answers in time), `State`, `Notice` (`NetNotice`), `Tap()` (the banner's OK, the mark's tap: `NetworkRule.Tap`), `Tick(nowMs)` (the timers: `NetworkRule.Timeout`), `Changed` (one event per change: the state or the notice), `CardOpen` (a `Func<bool>` handed in: false until the card host sets it), `SendWaiting` raised when `NetStep.SendWaiting`.
   - `AppNetwork` (StaticState entry, `Service`); `AppShell/Runtime/AppNetworkHost.cs` (a component on the boot's app object, as `StudySampler`): polls `Application.internetReachability` each second and at focus, feeds `NetworkService`, ticks it on unscaled time; `CardOpen` from `PoiCardHost`'s open card *(unverified: the open-card signal's name; `PoiCardHost.ShownPoiId` is set in `Show`, M2a1 used it)*.
   - Dev panel › Network (developer English): the reading, the stand-in (five buttons), the notice now, the outbox's waiting count, a Tap (OK / mark) button. One real test per button.
   - Acceptance (EditMode, a fake clock and a fake reading): Wi-Fi → Offline gives Banner, folding to Mark after 6 s (3 s with `slowWait` 3); `markOnly` gives Mark at once; Offline → Wi-Fi gives Back, then None after half the wait, and raises `SendWaiting` once; a card open gives Mark; OK folds, the mark reopens; a timed-out request gives Slow, the next on-time request gives the reading back; the first reading shows nothing (`NetFollow` starts empty).
4. **The offline forms, registered by their owners.**
   - Each owner's `Register(OfflineFormRegistry)` defines its forms with the Lab's words (Decisions above); `AppShell/Runtime/AppOfflineForms.cs` `Build()` composes them; boot keeps the composed registry (`AppOfflineForms.Current`, StaticState).
   - `OfflineRule.Form(id, state)` is the one read; no caller yet but the Editor's row (Ask, links, the voice: their blocks).
   - Acceptance: the composed eight equal `LabDeviceStateFixture.OfflineForms` (id, name, screens, the three forms; the owner is Unity's domain); `CompositionRootGuardTests` with a planted owner handed in, red once.
5. **The outbox store.**
   - `Services/Runtime/Network/OutboxStore.cs` (plain C#): the list, `Enqueue(kind, to, body)` (`OutboxRule.Enqueue` with `NetworkRule.Live(state)`), `Back()` on `NetworkService.SendWaiting` (each sent entry through its `IOutboxSender` by `to`; none registered: the entry waits), `Waiting`; persisted to `<root>/outbox/outbox.json` at each change (`OutboxRule.Persisted`), read back at boot. The root is the slice store's root (`IsolatedVisitorState` sends it to a temp folder: extend it).
   - Acceptance (EditMode, temp root, a fake sender): live sends at once; offline waits; Back sends oldest first, once; a new store on the same root holds the waiting entries; New visitor leaves the file; the session sink never touches the outbox (`SessionFileSink` unchanged).
6. **The visit clock.**
   - `Services/Runtime/Network/VisitClock.cs` *(the folder's name: or `Services/Runtime/Visit/`; pick one, list it)*: `T0`, `Elapsed`, `Welcome(now)`, `Away(ms)`; `AppVisit` (StaticState). Started by AppShell when the launch hands over to the wall (`AppShell/Runtime/Onboarding/AppLaunchHost.cs`, its hand-over to the wall *(unverified method name)*), by `VisitorReset.Done`, and after `AwayEndsVisit` (the app host measures `OnApplicationPause` true → false).
   - Acceptance (EditMode, fake clock): the hand-over starts it; New visitor starts it again; 29 min away keeps it, 30 min starts a new visit; `ElapsedS` before the start is 0.
7. **Log discipline.**
   - `Services/Runtime/Logging/TsLog.cs`: `Info(string)`, `Warn(string)`, `Error(string)` (summaries) and `Detail(LogDomain, string)` (what `DevLog.Detail` does today; `DevLog` stays as the switch holder, its `Detail` forwards). Tag `TileStories` through `Debug.unityLogger.Log(LogType, "TileStories", message)`; on an Android player also `android.util.Log` (`i`, `w`, `e`) under `TileStories`.
   - Dev panel › Logs: one switch per `LogDomain`, writing `DevLog.Enabled`.
   - The ratchet: `TestKit/EditMode/Guards/RawDebugLogRatchetTests.cs` (the `NoNewResourcesFolderTests` form): a pure count of `Debug.Log(` per file over a given source list (`Tests/` folders and `TsLog.cs` excluded), one call on the real tree; the allowed count per file is a frozen table; a file over its count or a new file fails; a line whose count fell must be lowered (shrink-only); precondition > 0 scanned; a planted file handed in, red once.
   - Move to `TsLog` the raw lines of the files this part touches (`Services/Runtime/Study`, `Services/Runtime/Saves`, `Services/Runtime/Metrics`: one each by the count above); dead logs deleted.
   - Acceptance: `DevLogTests` green; a TsLog test (a captured log handler sees the tag); the ratchet's table and its count in the report; device check pending (`adb logcat -s TileStories` after the next due DeviceBuild).
8. **1.5 › Without a network from rows.**
   - Index edit 3. The two rows draw from their `field` (`app.policy:offline.*`, generic drawers); the passive draws through an `[EditorRow("app.policy.without-a-network.each-feature")]` in `Services/Editor/Network/NetworkRows.cs` over `AppOfflineForms.Build()`: one line per form, "<name>: Offline: … · Slow: … · Mobile data: … · shows on <screens>" (a form left out: "works the same, on the phone"); the screens by name (Main AR, Explore, the card, You, the album, Ask, Settings, Start: the Lab's `NET_SCREENS`).
   - Acceptance (real window, `PoiEditorWindowHost`): each row's name and (i) = the index's; each edit one Undo, saved, reloaded, pushed live to a running app (the notice's fold time follows); the eight lines = the composed registry; `EditorRowBindingTests`, `EditorPartRegistryTests` (its `builtBlocks` pin += `M2a4`), `EditorShownRuleTests` green; the Lab's `python build.py` green.

LOOK:
- Prints, dark skin, 880 + 620 pt: 1.5 Policy with Without a network open; the eight lines at 620 pt.
- Game view (dev build in Play Mode): the dev panel's Network and Logs sections at phone portrait (390 pt) and tablet landscape.
- Good means: the eight lines read as names (never ids or module paths), cut with an ellipsis, none wrapped mid-word; the stand-in's pressed button obvious without colour alone; 44 pt targets; nothing clipped.
- The walk table (action or row | variant | format | print | verdict | fixed or open) goes in the report; no test of a step before its walk is good.

TEST PLAN:
- Baseline: none.
- Feature, per step:
  - 0: `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests`, `render_index.py --check`;
  - 1: `ServicesNetworkTests`, `RulePurityTests`, `DataInertTests`;
  - 2: `WallDocumentFamilyTests`, `CompositionRootGuardTests`, `LivePushFamiliesTests`, `WallDataStoreTests`;
  - 3: the network service fixture, the dev panel's Network fixture (PlayMode), `StaticStateGuardTests`;
  - 4: the offline forms fixture, `CompositionRootGuardTests`;
  - 5: the outbox fixture, `VisitorStateIsolationTests`, `ServicesStudyTests`;
  - 6: the visit clock fixture;
  - 7: `DevLogTests`, the TsLog fixture, the ratchet;
  - 8: the 1.5 fixture (real window), `EditorRowDrawersTests`, `PoiEditorWindowHostTests`.
- End: **one CORE** (`Core` PlayMode, then full EditMode). Shared ground: boot's composition, the app object, the family registry, every domain's log lines.
- Gates: zero failures; new tests present by name, each seen red once; `persistentDataPath` untouched by the runs (listing before = after); captures opened and judged; times per run. FULL = the Architect's night run.

Stop when: 0-8 built, every acceptance shown, CORE green. **Budget stop order:** 0 → 1 → 2 → 3 → 4 → 8 → 5 → 7 → 6. Past ~400 k tokens, hand off the rest in that order (they become part 2's first steps).

Docs:
- `proj_guides/DOMAIN_TEMPLATE.md`: a domain that needs the network asks `AppNetwork.Service`, registers its offline form (`Register(OfflineFormRegistry)`), and logs through `TsLog` (detail behind its `LogDomain`).
- File headers; `tools/notes.tsv` for `Services/Runtime/Network`, `Services/Runtime/Rules/{Network,Outbox,Visit}`, `Services/Editor/Network`; `ctx.py --check`.
- Proposed lines in the report (the Architect edits): `_6.0` §4.6 (the raw count measured, the tag's two writes); kit README §7.4 (what landed), `PolicySettings` for the kit.

Out: the notices' view and the dock, the offer's view (M2a6); packs, the tier, 5.5, Downloads (part 2); the card's offline state (M12); a live request reporting Slow (M5a's Ask); senders (PUB). Paid calls: none. Git: none.

WORKER MODEL: Opus + high. New wiring: the network's one state on the app object, a new app document family, a composition the later blocks join, the log tag on Android. SUBAGENTS: Unity single owner; at most one read-only (the raw `Debug.Log(` table per file and the open-card signal of `PoiCardHost`), Sonnet + medium.
Report: the round-close template + the walk table; the composed offline forms table; the ratchet's table; each guard's planted case; the `persistentDataPath` listing before / after; exact paths; a one-line commit message. System notes: no.

---

## `M2a4 part 2 -- Os pacotes, o nível do aparelho e as linhas de 1.5, 5.5 e Downloads`
GATE state: part 1 committed and its CORE green. **Owed, your first act under the lock:** one Game-view capture + one POI Editor capture; "before" prints of 1.5 › Packs and downloads, 1.5 › Performance, Library › 5.5, 1.3.3 › Settings and you (dark skin, 880 + 620 pt); the Lab's 1.5 `pol:packs` and Settings › Downloads (`design_review/l2e/settings.jpg`) opened.

First open:
- **Tablet, dev build:** Dev panel › **Packs**: the visit pack row as Settings will show it ("The visit pack · 50 MB", its state, its button), the stand-in's size and free space, the Wi-Fi rule now. Download on mobile data (stand-in) → "Waiting for Wi-Fi"; Wi-Fi → Downloading 10 %, 20 % …; Offline mid-way → "Paused at 40 %"; Wi-Fi → it goes on from 40 %; free space under what is left → "Not enough space" with Try again. Dev panel › **Device**: "Tier: Mid (measured)" or "(from the phone's memory)".
- **A build for visitors (and the tablet without the stand-in):** the visit pack reads "On your phone"; nothing is offered.
- **POI Editor:** 1.5 › Packs and downloads: Essential's budget (60 MB), The visit pack's budget (250 MB), The visit pack downloads (On Wi-Fi only · On any network), Showcase streams (On Wi-Fi only · On any network). 1.5 › Performance › The phone's tier: the three tiers' lines. 5.5 › Offered before the visit (On Wi-Fi, once · Never) and "The budgets and the Wi-Fi rule: On Wi-Fi only · Edit in 1.5 ›". 1.3.3 › Downloads in Settings (Yes · No).

What the builder must read first:
1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`.
2. Kit: `Runtime/Rules/Packs/PackRule.cs` (whole, ~120 lines); `Runtime/Rules/Device/DeviceTierRule.cs` (lines 1-103: the first `namespace` block only); `Runtime/Records/DeviceTierRecords.cs`; `Tests/EditMode/ServicesPackMediaSourceTests.cs` (its three `Packs_*` tests), `LabPacksFixture.cs`, `ServicesDeviceTierRuleTests.cs`. README §8.1 item 5, §8.4 "M2a4"; PORT_MAP §18, §19, §22.5.
3. The Lab: `lab_src/src/services/packs.js` (whole, 90 lines: the states, the offer's due, Settings' row, the Editor parts); `src/media/library.js` `mediaPacksFoldout` (5.5's meter: M2a5's, read only).
4. Part 1's idiom: `Services/Runtime/Network/NetworkService.cs`, `AppShell/Runtime/AppNetworkHost.cs`, `AppPolicyHost.cs`, `Services/Editor/Network/NetworkRows.cs`.
5. Sections: `Services/Runtime/Ui/Screens/ScreenRegistries.cs` (`SectionDef`, `SectionRegistry`); `AppShell/Runtime/AppScreens.cs` (`Build`); `AppShell/Runtime/Data/AppShellSettings.cs` (`SettingsScreenSettings.downloads`).
6. A view on the kit's components: `Services/Runtime/Ui/Components/Lists/TsListRow.cs`, `Buttons/TsButton.cs`; `Services/Dev/ComponentGallery/ComponentGalleryPages.cs` (a page's form).
7. The study's frame line: `Services/Runtime/Study/StudySampler.cs`.

Traps I saw (part 2):
- **The kit's `Rules/Device/DeviceTierRule.cs` holds three classes in two `namespace` blocks.** Its second block (`PowerSaveRule`, `AudioInterruptionRule`) must not come: Unity already has a `TileStories.Services.AudioInterruptionRule` (`Services/Runtime/Audio/AudioInterruptionRule.cs`, a sealed class the card's audio uses), so a copy is a duplicate type. Place the first block only; M2a6 places the rest.
- **`ServicesPackMediaSourceTests` mixes packs and media:** its two `MediaSource_*` / `MoveTest_*` tests need `MediaRecord` and `MediaLibraryRule` (kit part 2, M2a5). Place its three `Packs_*` tests as `Services/Tests/EditMode/ServicesPackTests.cs`; the other two go with M2a5 (say so in the report).
- **`EffectForm` is Unity's** (`Services/Runtime/Rules/Effects/EffectKinds.cs`): `DeviceTierRule` compiles against it; never copy the kit's `EffectKinds.cs`.
- **The pack's words sit in `Card.words.json`** (`pack_visit`, `pack_get`, `pack_get_btn`, `pack_waiting`, `pack_loading`, `pack_paused`, `pack_storage`, `pack_done`, `pack_remove`, `pack_retry`, `pack_line`, `settings_a_downloads`: the importer's owner table put them there). A lookup is by key over every domain (`AppWords.Get`): read them, do not move them (a finding for the Architect).
- **`Player Settings › enableFrameTimingStats` is 0** (`TileStories/ProjectSettings/ProjectSettings.asset`): turn it on through `PlayerSettings.enableFrameTimingStats` in an Editor script, never by hand-editing the YAML; the diff is one line.
- **`FrameTimingManager` needs `CaptureFrameTimings()` each frame** before `GetLatestTimings`; the Editor returns none or junk: the warm-up then has too few samples and the hint decides (assert that path in EditMode).
- **The free space on Android:** `android.os.StatFs` over `Application.persistentDataPath` (`getAvailableBytes`), through `AndroidJavaObject` (the `SecretStore` form); the Editor's: `System.IO.DriveInfo`; tests: a fake.
- **A build reads the pack as on the phone** (Decisions): the switch is `Debug.isDebugBuild && <the dev panel's stand-in on>`; never a scripting define. `DevFeatureBuildGuard` (`AppShell/Editor/Build/DevFeatureBuildGuard.cs`) must not see a new dev switch on in data.
- **`pol:perf` may already be drawn from rows** (`EditorRowDrawersTests` opens it; its `bright-light-from` row is bound): check `indexParts` and the outline before adding it; do not draw it twice.
- **The 5.5 node has no `field` family yet for the meter:** the meter row is M2a5's (Architect retag); it stays dimmed.

Index edits (yours, under the lock, the file re-read first). The Architect's edits (below, 2) are done before you start: check them.
1. Bind:
   - the four rows the Architect added to `pol:packs`: `app.policy:packs.essential` (range 20-200, step 10, unit MB, default 60), `app.policy:packs.full` (50-800, 25, MB, 250), `app.policy:packs.wifi` (options `wifi` On Wi-Fi only, `any` On any network; default `wifi`), `app.policy:packs.stream` (same options; default `wifi`);
   - `library.packs.what-is-offered-before-the-visit` → `field: app.policy:packs.offer`;
   - the new reference `library.packs.the-budgets-and-the-wi-fi-rule` → `shows: app.policy:packs.wifi`;
   - `app.screens.settings-and-you.downloads` → `field: app.screens:settings.downloads`;
   - `app.policy.performance.device-tier` keeps its `source: DeviceTierRule` (an `[EditorRow]` draws it).
2. Step 5: `builtBlocks` stays (`M2a4` joined in part 1); `indexParts` += `pol:packs`, `ml:offer`, `set:downloads` (and `pol:perf` only if not drawn yet). `render_index.py`, then `--check` 0.

Build (in order):
0. **GATE + index edit 1.** Acceptance: captures opened; `--check` 0; `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests` green.
1. **Place the kit's part** (namespaces only).
   - `Runtime/Rules/Packs/PackRule.cs` → `Services/Runtime/Rules/Packs/`; `Runtime/Rules/Device/DeviceTierRule.cs` (its first block) → `Services/Runtime/Rules/Device/DeviceTierRule.cs`; `Runtime/Records/DeviceTierRecords.cs` → `Services/Runtime/Records/`.
   - Tests: `ServicesPackTests` (the three `Packs_*`), `LabPacksFixture`, `ServicesDeviceTierRuleTests` (4) → `Services/Tests/EditMode/`.
   - Acceptance: compiles; the 7 green; `RulePurityTests`, `DataInertTests` green; the grep that no placed type name existed before (`PackState`, `PackOver`, `PackRule`, `DeviceTierRule`, `DeviceTier`, `ThermalWarning`, `IThermalState`, `DeviceHint`, `DeviceTierState`, `DeviceTierPolicy`, `DeviceTierDef`), listed.
2. **The visit pack's service.** Finished or reverted, never half.
   - `Services/Runtime/Packs/PackService.cs` (plain C#): `PacksSlice` read and written under `ServicesSaveKeys.PacksPrefix` (`ts.packs.full`, `.got`, `.offered`); `State`, `Got`, `FullBytes`; `Ask()` (`PackRule.Ask` with `MayLoad(anyNetwork, AppNetwork.Service.State)`, the free space, the bytes), `Remove()`, `Progress(got)`, `Finished()`, `NetChanged()` on `AppNetwork.Service.Changed` (`PackRule.NetChanged`), `OfferDue(consentShowing)` (`PackRule.OfferDue`; asked by M2a6's manager, never shown here), `Changed`.
   - `IPackSource` (Services): `long FullBytes`, `Start(double fromGot, Action<double> progress, Action done)`, `Stop()`. `InstalledPackSource` (every medium installed: `FullBytes` 0, the state Done at once, as Decisions say); `StandInPackSource` (dev builds and tests: a size and a rate, progress in ten steps of 10 %, `Stop` keeps the share).
   - `IFreeSpace` port: Android (`StatFs`), Editor (`DriveInfo`), tests (fake).
   - `AppPacks` (StaticState); AppShell picks the source at boot: `InstalledPackSource` unless the dev panel's stand-in is on in a development build.
   - Acceptance (EditMode, a memory store, fakes): mobile data + On Wi-Fi only → Waiting; Wi-Fi → Loading; Offline at 40 % → Paused; Wi-Fi → Loading from 0.4, never 0; space under what is left → Storage, Try again with space → Loading; Done; Remove → None and got 0; New visitor keeps the slice; the offer due only once, on Wi-Fi, after the consent, with the pack not on the phone, never with `offer` Never; `InstalledPackSource` gives Done and no offer.
3. **Settings' Downloads area.**
   - `Services/Runtime/Ui/Packs/DownloadsView.cs` (Services.Ui): the Lab's `packRowHtml` on the kit's components: "The visit pack · <size>" (`pack_visit`), the state line (`PackRule.StateWord`, with `Percent` and the bytes), the button (`ButtonWord`: Download, Remove, Try again; none while waiting, loading or paused), and the line under it (`pack_line`). Words through `AppWords.Get`.
   - The section: `ServicesRegistrations.Register(SectionRegistry, Func<bool> on)` adds `SectionDef("downloads", "Downloads", "the visit pack's size and state", on, node: "1.3.3", owner: "Services")` for host `settings`; `AppScreens.Build` calls it with `on` reading `app.screens`'s `settings.downloads` *(the record's read at boot: as `AppLaunchHost` reads `start`; unverified exact accessor)*.
   - Shown now in the dev panel's Packs section (with the stand-in's size, free space and network) and as a component gallery page.
   - Acceptance (PlayMode, the panel over a temp root and a stand-in): each button one real test (Download, Remove, Try again); the state line in EN and PT for each state; `SectionRule` lists `downloads` when the switch is Yes and not when No.
4. **The phone's tier.**
   - `AppShell/Runtime/AppDeviceHost.cs` (on the boot's app object): at start `DeviceTierRule.Start(hint)` (`SystemInfo.systemMemorySize`, GPU class "" until a lookup exists); a warm-up of `DeviceTierPolicy.warmup_s` collecting `FrameTimingManager` CPU frame times; then `AfterWarmup`; `Step` each frame with `guardSteps` 0 (M3's guard) and the thermal warning; `AppDevice.Tier` (StaticState) and `Changed`.
   - `IThermalState` stays null (Decisions); `StudySampler`'s `frame perf` what = `none` | `imminent` | `throttling` from `DeviceTierRule.Warning`.
   - `enableFrameTimingStats` on (trap above).
   - Dev panel › Device: the tier, measured or from the hint, the warm-up's median.
   - Acceptance (EditMode): a planted warm-up of 30 frames at 30 ms → Low, at 8 ms → High, 10 frames → the hint (4 GB → Mid); `frame perf` writes `what=none` with no port and `throttling` with a planted port.
5. **The rows.**
   - Index edit 2. The four `pol:packs` rows, the offer and Downloads draw from their `field`s; the 5.5 reference prints "On Wi-Fi only" through its `shows` (`EditorRowDispatch.ShownValue`) with "Edit in 1.5 ›".
   - `[EditorRow("app.policy.performance.device-tier")]` in `Services/Editor/Network/NetworkRows.cs` *(or a `Services/Editor/Device/` file: list it)*: three lines from `DeviceTierPolicy` ("Low: 1 loop in view, showcases still, the Calm form · Mid: 3, showcases play · High: 5, showcases play"), then "Measured on the phone at its start" or, in Play Mode, "This run: Mid (measured)".
   - Live push of `app/policy.json`'s packs to a running app (the Wi-Fi rule follows).
   - Acceptance (real window): each row's name and (i) = the index's; each edit one Undo, saved, reloaded; the reference's value follows the Wi-Fi rule's pick; the tier's three lines = the policy's; `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests`, the Lab's `python build.py` green.

LOOK:
- The Lab's Settings › Downloads (`design_review/l2e/settings.jpg`) and 1.5's packs part are the approved look: printed first, matched, never invented.
- Unity prints, dark skin, 880 + 620 pt: 1.5 Packs and downloads; Performance; 5.5; 1.3.3's Downloads row.
- Game view: the Downloads row in each state (Download, Waiting for Wi-Fi, Downloading 40 %, Paused at 40 %, Not enough space, On your phone) × Premium / Playful × light / dark, phone portrait and tablet landscape; text XL.
- Good means: the size and the state on two lines, never cut mid-number; the button at the thumb with 44 pt; the state readable without colour alone; nothing jumps between states.

TEST PLAN:
- Baseline: none.
- Feature, per step:
  - 0: `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests`, `render_index.py --check`;
  - 1: `ServicesPackTests`, `ServicesDeviceTierRuleTests`, `RulePurityTests`, `DataInertTests`;
  - 2: the pack service fixture, `AppSaveSlicesTests`, `VisitorStateIsolationTests`, `StaticStateGuardTests`;
  - 3: the Downloads view fixture (PlayMode), `UiKitGuardTests`, the gallery's page test;
  - 4: the device host fixture, `ServicesStudyTests`, `AppStudyTests`;
  - 5: the rows fixture (real window), `EditorRowDrawersTests`, `LivePushFamiliesTests`, `DevFeatureBuildGuardTests`.
- End: **one CORE**. Shared ground: the visitor's store (a new slice in use), the app object, the Settings section registry, the Player Settings change.
- Gates: as part 1.

Stop when: 0-5 built, every acceptance shown, CORE green. **Budget stop order:** 0 → 1 → 2 → 4 → 5 → 3. Step 2 is finished or reverted, never half. Past ~400 k tokens hand off 3 (M2a6 part 1's first step: the view joins the dock's look).

Docs:
- `proj_guides/DOMAIN_TEMPLATE.md`: a domain whose content depends on the phone's power reads `AppDevice.Tier`, never measures itself.
- File headers; `tools/notes.tsv` for `Services/Runtime/Packs`, `Services/Runtime/Ui/Packs`, `Services/Runtime/Rules/{Packs,Device}`; `ctx.py --check`.
- Proposed lines in the report: `_6.0` §3 (the `packs` slice's keys); kit README §8.4 "M2a4" (what landed; the split test file); `_6.9` §8.1 (the tier's home now real).

Out: the offer's view and its pacing, the notices' look (M2a6); battery saver (M2a6: `PowerSaveRule`); the pack meter and the records' tiers (M2a5); Addressables' real download (PUB, February); Settings itself (M2b5). Paid calls: none. Git: none.

WORKER MODEL: Opus + high. New wiring: a service over the visitor's slice with two ports and two Android calls, the app's tier measured on real frame timings, a section other blocks mount. SUBAGENTS: Unity single owner; none needed.
Report: the round-close template + the walk table; the pack's state table (each state, its words EN / PT); the tier's warm-up numbers; each guard's planted case; exact paths; a one-line commit message. System notes: no.

---

## Not testable here (say "pending", never done)
- `Application.internetReachability` on the tablet in airplane mode and on a weak Wi-Fi: device check, Thu 17 Dec (the DeviceBuild of the evening before).
- `adb logcat -s TileStories` showing only ours: the same check.
- The tier measured on the tablet (FrameTimingManager on its GPU), the free space from `StatFs`: the same check.
- The Downloads row matching the Lab's look: judged on prints.

## Decisions that are really the developer's (plain words; the recommendation is taken)
- **P1 · What visitors see about downloads in January.** The app can offer "Take the visit with you?" and download the visit pack, but for the tests every picture, sound and video is already inside the app (hosting comes in February). **Taken:** in the tests' build the pack shows "On your phone" and is never offered; the download's states are tried from the dev panel with a stand-in. Offering a fake download would puzzle participants and put a false offer in the study's data.
- **P2 · The app never pings a server to check the network.** It knows offline and Wi-Fi from the phone; "slow" is learnt only when a real request (Ask, from the tour block) runs past its time. **Taken:** no test traffic, nothing leaves the tablet unasked.
- **P3 · What waits to be sent survives New visitor.** Messages and metrics a visitor agreed to send stay queued after the researcher's New visitor and go when the network is back (no sender exists before February). **Taken:** a consented send is the study's, not the next visitor's.

## Architect, before launch
**Index (one writer)**
1. Part 1: retag group `app.policy.without-a-network` and its passive → `M2a4`; part `pol:net` gains `block: M2a4`. Row `tools.the-preview-bar.the-phone-and-network-stand-ins` (0.4) → help gains "Unity: the dev panel's Network section", block stays (0.4's part is M2b's).
2. Part 2:
   - add to part `pol:packs` the four rows of the Lab's `edPart("pol:packs")` (ids `app.policy.packs.essential-budget`, `.visit-pack-budget`, `.visit-pack-downloads`, `.showcase-streams`; names "Essential's budget (MB)", "The visit pack's budget (MB)", "The visit pack downloads", "Showcase streams"; help = the Lab's row help; block `M2a4`); delete the reference `app.policy.the-pack-tier-budgets-and-the-wi-fi-rule` (it points the wrong way);
   - add to 5.5 part `ml:offer` the reference `library.packs.the-budgets-and-the-wi-fi-rule` ("The budgets and the Wi-Fi rule", `to: app.policy`, part link `pol:packs`, block `M2a4`);
   - retag `library.packs.what-is-offered-before-the-visit`, part `ml:offer`, `app.policy.performance.device-tier`, part `set:downloads` and its row → `M2a4`; `library.packs.the-packs` (the meter) → `M2a5`;
   - then `render_index.py --check` 0.
3. Contradiction to fix in the index: 1.5's `pol:packs` reference vs the Lab (above); the Lab is the source.

**Kit gaps**
4. `ServicesPolicy.cs` has no root record: mirror `PolicySettings` after part 1.
5. `DeviceTierRule.cs`'s second block (`PowerSaveRule`, `AudioInterruptionRule`) clashes with Unity's `AudioInterruptionRule`: rename or split it in the kit before M2a6 (M2a6's brief merges it into Unity's class).
6. `ServicesPackMediaSourceTests` mixes packs and media: split it in the kit (packs / media) so each block places one file.
7. `WordOwners.Lab()` puts `pack_*`, `settings_a_downloads`, `audio_call` in Card: the Lab's `Domain` column (M2a3 Architect note) fixes it.

**Lab items it depends on:** none blocking (the Lab's packs, network and offline sources are unchanged since K3's 62beb22 but for L3d's offer-on-the-wall, which is M2a6's view).

**Pace:** the 17 Dec device check needs part 1 in the DeviceBuild of 16 Dec (airplane mode, weak Wi-Fi, the tag); part 2's tier and free space ride along if committed.
