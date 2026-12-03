## `And now: Unity block M2a6 -- Services · Gestor do não-pedido, consentimento e avisos` (two parts, one builder round each)
GATE (every part): Unity. Branch: `unity/m2-services` (Unity open: never switch branches). Part 1 starts after M2a4 part 2 (the network state, the pack service); part 2 after part 1, M2b2 (the consent page and its `AppConsent` port) and M2a3 part 4 (`WordsRow`), each committed. Heavy lock `%TEMP%/ts_heavy.lock` (packet §4: take and release in one guarded block; `owner.txt` = lane | tier | what | time; waiters give up after 8 min and retry; never held idle) for every Unity run, capture session and index write; a run needs ≥ 1.5 GB available; every run through `EditorAutomation.Preflight()`; `execute_code` with `compiler: codedom`. Flow per step: implement → compile → visual walk (skill `visual-check` §1) → automatic tests; never touch a script after the last compile before a run. Index writes: under the lock, the file re-read first. Commit nothing. No plan gate: this brief is the approved plan; every question below is decided.
Paths relative to `TileStories/Assets/Framework/` unless they start with `proj_guides/`, `Apps/` (= `TileStories/Assets/Apps/`), `tools/` or `TileStories/`. Read on 2026-12-03 at 82a5abc. Code is cited by file + symbol; a line marked *(unverified)* was not read in code. **M2a4, M2b2 and M2a3 part 4 had not run when this was written:** their names (`AppNetwork`, `PackService`, `AppPacks`, `AppVisit`, `AppConsent`, `ConsentView`, `WordsRow`) are cited from their briefs; grep them on disk first.

Goal: one manager decides everything the app shows unasked. System notices never wait and dock by priority: offline / slow / Back online, battery saver, a call that paused the guide (the AR states join in M3); everything else takes the one slot in turn and an offer yields to any system notice (the visit pack's offer, the consent told as an ask). The consent's settings are an app file (`app/feedback.json`: the metrics switch, the ages), read by M2b2's consent page; with the metrics Off nothing is asked and nothing is written. The event list v1 is frozen. In the POI Editor: 1.5 › Unprompted things lists the manager's records, 1.7's metrics, ages (the first row shown only while another row holds a value) and the consent's words are drawn from rows; 1.2.4's app-state notices pick their look.

| Part | Name (PT) | Steps | Model | Size |
|---|---|---|---|---|
| **1** | O gestor do não-pedido, a doca dos avisos, a rede e a oferta | 0-6 | Opus + high | ~400 k |
| **2** | O ficheiro do consentimento, as idades, as palavras; poupança de bateria e chamada; a lista congelada | 0-6 | Opus + high | ~380 k |

Replaces (the whole block; none survives beside the new one):
- `Services/Runtime/Rules/Unprompted/UnpromptedRule.cs`, `Services/Tests/EditMode/ServicesUnpromptedTests.cs`, `LabUnpromptedFixture.cs`: **stay**: M2a1 placed K3's copies and they equal the kit (compared 2026-12-03: 480 / 480 lines, 0 differences; the test file differs by its namespace line). Nothing composes `UnpromptedRegistry` today (grep: only the rule and its tests): part 1 wires it.
- `Services/Runtime/Rules/Consent/ConsentRule.cs` (`ConsentRule`, `ConsentWho`, `ConsentFlowRule`): **stays** (equal to the kit's K3 file). `SessionLineRule.MayWrite(answer, who)` stays (equal to the kit).
- M2a4's network notice state with no view (`AppNetwork.Service.Notice`): **drawn** in the system notices' dock (part 1).
- M2a4's `PackService.OfferDue` (asked by nobody): **through the manager** (`May("pack.offer")`), shown as the offer on the wall (part 1).
- `Services/Runtime/Ui/Components/Messages/TsNotice.cs` (`Kind` system | toast, `Status` info | warn | ok, one line of words): **grown** to the Lab's message component (a sub line, an icon, one or two actions, the compact mark that is a button, the wide form) (part 1).
- M2b2's `AppConsent` port (ages 18 / 13 and metrics On as constants: M2b2 hand-off step 3): **fed** from `app/feedback.json` (part 2). M2b2's `ConsentView` **stays** the one consent view; `M2a_brief.md` "Architect, before launch" item 15 (an overlay at launch) is void (`M2b_brief.md` C6: the consent is a page on the entry layer).
- The kit's `Rules/Device/DeviceTierRule.cs` second block: `PowerSaveRule` **placed** as its own file; its `AudioInterruptionRule` (static, a call) **merged** into Unity's `Services/Runtime/Audio/AudioInterruptionRule.cs` (a sealed class the card's narration uses: `Card/Runtime/Audio/CardAudioService.cs` `_interruption`) as static members beside the instance ones (part 2).
- `AppShell/Tests/EditMode/AppStudyTests.cs` `TheComposedEvents_AreTheReferencesV1_WithoutTheBlocksNotBuiltYet` (lists `unprompted` as not yet built): **rewritten** once Services registers `unprompted` (part 1); the v1 freeze test (part 2).
- **Stay:** `DevTools/Device/DevSettingsPanel.cs`' consent buttons (the researcher's); `BrightLightRule` (its record joins the manager, its behaviour unchanged); the Guide's pacing in Unity (none exists: `GuidanceScheduler` is M5c's; the kit's finding F2 applies there).

Decisions (taken; do not reopen):
- **Each owner registers its records** (`Register(UnpromptedRegistry)`), only for a feature built in Unity; AppShell composes (`AppUnprompted.Build()`), guarded. This block's records, with the Lab's values (`LabUnpromptedFixture.Records`): Services: `net.notice`, `net.say`, `pack.offer`, `power.saver`, `audio.call`, `bright.light` (silent); AppShell (for Feedback, which has no runtime assembly): `consent`. The others join with their blocks (`ar.state` M3, `guide.ask` M5a, `guidance.tip` M5c …).
- **One slot host in AppShell** (`AppUnpromptedHost`): one `UnpromptedState` for the visit, `PaceNow` from M2a4's visit clock, every outcome told (`After`), every system notice told (`Notice`), each outcome logged as `unprompted <shown|taken|notnow|ignored>` with what = the record's id. `Showing` = drawn, or 8 s without a view (the rule's own).
- **The dock lives on a notices layer** of `AppShell/Runtime/Router/AppScreensHost.cs`, between the overlays layer and the entry layer: the first pages (Start, the consent, Hello) cover it; system notices dock under the search, in `UnpromptedRule.Dock` order. M2b4 places the dock per format; this block uses the phone portrait place (under the search, full width less the gutters).
- **The offer is the wall's** (Lab L3d, `packs.js` `packOfferOnWall`): shown only on the main screen with no card open; it steps away over Explore, You or a card and comes back with the wall; Download and Not now are both told to the manager (kit finding F3).
- **The app-state notices' look** is the Lab's three: Status disc (the default) · Edge strip · Icon tile (`lab_src/src/components/messages.js`, the component's `notice` option); the index's two options and its "recommended" are stale (Architect). Stored in `app/design.json` as `components.notice` (a plain option, not a Style × Mode cell).
- **The first dependent row (`when`)** is written `"<family>:<key path> = <value>"` (`"app.feedback:metrics = true"`); the row model reads it; a row whose condition is false is drawn greyed with its reason naming the other row ("Only while Automatic metrics is On"), never hidden, never changed.
- **The metrics switch Off:** no consent asked, no session file, no line (`ConsentRule.Due(false, …)`); the dev panel still shows the switch's state.
- **Battery saver:** one tier step down plus every effect's Calm floor (kit finding F1, the Lab's header and index agree), said once a run in the dock (`power_saver`, 6 s). Read from Android's `PowerManager.isPowerSaveMode()` at start and at each resume (`AndroidJavaObject`, the `SecretStore` form); the Editor's and the tests' stand-in is the dev panel's switch.
- **A call** (developer decision C1 below): the narration and the tour's voice pause; after the call, "A call paused the guide. Tap to go on." docks; one tap goes on; nothing goes on by itself. The signal: a small Android audio-focus listener (`pt.tilestories.audio.AudioFocus`, the form of the one Java plugin in the tree, `TileStories/Assets/Plugins/Android/SecureKeyStore.java`, called from `Services/Runtime/Secrets/SecretStore.cs`): a transient focus loss = a call starts, the focus back = it ends; the dev panel's "A call" stands in. Leaving the app for any other reason (the lock screen, another app) keeps today's rule: the narration goes on where it was when the visitor comes back.
- **The event list v1 is frozen at the end of part 2:** the composed list + `study mark` (M2b) = `EventListV1.V1` = the Lab's committed `STUDY_EVENTS` (`LabStudyFixture`) + `place tap`; a later block adds events, never edits a v1 pair.
- Tracker: one section per part, above the last.

Traps for every part:
- **The lock is long-held at night.** Do pixel-free work meanwhile; retry; never a capture, a run or an index write without it.
- **Services (L1) cannot read Data (L3) and cannot name AppShell:** Services' records register in `ServicesRegistrations`; the slot host, the dock's place and the consent's record live in AppShell.
- **Read the app's statics at each call** (`AppNetwork.Service`, `AppPacks`, `AppVisit`, `AppMetrics.Session`, `DeviceStateStore.Current`); `IsolatedVisitorState` swaps them. New static holders join `AppShell/Runtime/StaticState.cs` `Entries`.
- **Never `StaticState.ResetAll` under a running wall.**
- **The binding guard** (`PoiEditor/Editor/Shell/EditorRowRegistry.cs`): `field` or `[EditorRow]`, never both; a typed `default` is a fresh record's value; a bound row's help never contains the word "Lab".
- **`EditorNotice` popups freeze an MCP run:** `EditorAutomation.Begin("mcp")`. **Drawers are delegates.** **CodeDom is C# 6.**
- **Words only through `AppWords.Get`** (a key over every domain; `audio_call` sits in `Card.words.json`, the others in `Services.words.json`, `state_offline_title` in `Card.words.json`: read, never move).
- **The Lab worker may be live** on `lab_src/` and `__curr_plan_tracker.md`: read only; `lab_src/EDITOR_INDEX.md` only through `render_index.py`.
- `ctx.py Services` is over its cap: `--focus Runtime/Rules`, `--find`.

ctx alert to copy into each report (re-read the number):
> CTX ALERT: Services over its 70000-char cap at full detail; 18 compression step(s), 3 listing(s) cut (listed in section 9).

---

## `M2a6 part 1 -- O gestor do não-pedido, a doca dos avisos, a rede e a oferta`
GATE state: M2a4 part 2 committed and its CORE green. **Owed, your first act under the lock:** one Game-view capture + one POI Editor capture, opened; the Lab's prints opened: `_4.2_TileStories_Lab/design_review/l3e/classes.jpg` (system notice offline, ask, the pack's offer, the ambient offer, a tip × the four looks), `l2f/notice.jpg`, `l2f/offer.jpg`, `l3d/r2_offer.jpg`, `l3e/a_offer_l.jpg` (the offer in phone landscape); "before" prints of 1.5 Policy and 1.2.4 Components (dark skin, 880 + 620 pt).

First open:
- **Tablet, dev build, Wi-Fi:** after the consent and Hello, on the wall: "Take the visit with you?" with its size, Download and Not now, as a toast under the search *(only with the dev panel's pack stand-in on: a build reads the pack as on the phone, M2a4 P1)*. Opening a card hides it; closing the card brings it back.
- **Airplane mode:** "You're offline · Everything on your phone still works. What you send goes later. · OK" docks under the search (Status disc, warn); 6 s later it folds to a small "Offline" mark; the mark reopens it. The offer waits behind it. Wi-Fi back: "Back online" in the mark's place, then nothing.
- **POI Editor › 1.5 › What plays at once › Unprompted things:** the manager's records in its order (safety, system notices, then one at a time), each "<name> · <class> · <pacing> · <node>". **1.2.4 › Toast and banner › App-state notices:** Status disc · Edge strip · Icon tile.

What the builder must read first (in this order):
1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`.
2. The rule (in Unity already): `Services/Runtime/Rules/Unprompted/UnpromptedRule.cs` (whole, 480 lines: the records, `UnpromptedRegistry`, `UnpromptedRule.May` / `Next` / `Dock` / `After` / `Notice` / `Showing` / `Slot` / `PaceNow` / `ForVisit` / `Forgotten` / `Row`, and `OfferPaceRule` at its end); `Services/Tests/EditMode/ServicesUnpromptedTests.cs`. Kit README §8.1 item 3, §8.4 "M2a6", §8.5 F2, F3, F6; PORT_MAP §22.4.
3. The Lab: `lab_src/src/services/unprompted.js` (67 lines), `unprompted-plan.js` (59), `src/components/messages.js` (100: the component's options, `sysNotice`), `src/services/network.js` (`netPaint`, `netFollow`), `src/services/packs.js` (the offer: `packOfferDue`, `packOfferShow`, `packOfferOnWall`, `packOfferPaint`).
4. M2a4's idiom: `Services/Runtime/Network/NetworkService.cs` (`Notice`, `Tap`, `Changed`), `Services/Runtime/Packs/PackService.cs` (`OfferDue`, `Ask`), the visit clock (`AppVisit`), `AppShell/Runtime/AppNetworkHost.cs`.
5. The screens: `AppShell/Runtime/Router/AppScreensHost.cs` (the layers: `Layer`, `OverlaysLayer`, `EntryLayer`), `AppShell/Runtime/Router/AppRouter.cs`, `AppShell/Runtime/Onboarding/AppLaunchHost.cs`; M2b2's `ConsentView` *(unverified path: `AppShell/Runtime/Onboarding/Screen/ConsentView.cs`)*.
6. The component: `Services/Runtime/Ui/Components/Messages/TsNotice.cs`, `Services/Runtime/Ui/Components/TsParts.cs`, `Buttons/TsButton.cs`, `Icons/TsIcon.cs`; the component's USS `Services/Runtime/Ui/Components/Messages/Messages.uss`; `Services/Dev/ComponentGallery/ComponentGalleryPages.cs` (its message page).
7. The design file: `Services/Runtime/Data/AppDesignSettings.cs`; `Services/Editor/Design/DesignRows.cs` (an `[EditorRow]` over `app.design`).
8. The row model: `PoiEditor/Editor/Shell/EditorRowDispatch.cs`, `PoiEditor/Editor/Kit/EditorRowDrawers.cs` (`Passive`); `Services/Editor/Study/StudyRows.cs` (a passive over a composed registry).

Traps I saw (part 1):
- **`UnpromptedRule` is pure and holds no clock:** the host passes visit seconds (`AppVisit` elapsed) and the slot; times in the fixture are visit seconds.
- **`pace: "once"` and `once: true` are two fields** (kit F6): register exactly the fixture's values (`pack.offer` has both, `power.saver` only the pace); do not "fix" one.
- **System notices never wait, but `Silent` ones draw nothing** (`bright.light`): the dock skips them; the slot sees them.
- **The consent is an `ask` that holds while drawn** (`HoldsWhileDrawn`): the offer must wait for it; the consent page tells `Shown` when it appears and `Taken` / `NotNow` at Yes / No *(M2b2's view: add the two calls where its answer is handled; if M2b2 left a hook for the manager, use it)*.
- **The pack offer's due also needs "the consent not showing"** (`PackRule.OfferDue(…, consentShowing)`): read it from the slot (the consent holds it), not from the view.
- **The notices layer must not take touches outside its items:** `pickingMode = Ignore` on the layer and the dock; only the notices pick.
- **`new TsNotice(` has two callers** (`Services/Dev/ComponentGallery/ComponentGalleryPages.cs`, `Services/Tests/PlayMode/ComponentKitViewTests.cs`; grep 2026-12-03): add parts; keep today's constructor and attributes working.
- **Timers:** the banner's fold and Back online's clear are M2a4's `NetworkService.Tick`; the saver's 6 s is part 2's; the dock never runs its own clock for them.
- **`unprompted` joins Services' events now:** `AppStudyTests`' "not built yet" list shrinks to `study`.

Index edits (yours, under the lock, the file re-read first). The Architect's retag (below, 1) first: check it.
1. `app.design-system.components.app-state-notices`: `field: app.design:components.notice`, `options` the Lab's three (`disc` Status disc, `edge` Edge strip, `tile` Icon tile), `default: disc`, `cell: none`, help the Lab's (the Architect corrects the text in edit 1 of the list below).
2. `app.policy.what-plays-at-once.unprompted` keeps `source: UnpromptedRegistry` (an `[EditorRow]` draws it).
3. Step 6: `builtBlocks` += `M2a6`; `indexParts` += `pol:fx` (its other rows then draw dimmed with M3, per the Architect's retag). `render_index.py`, `--check` 0.

Build (in order):
0. **GATE + index edits 1-2.** Acceptance: captures opened; `--check` 0; `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests` green.
1. **The records, composed.**
   - `ServicesRegistrations.Register(UnpromptedRegistry)`: the six Services records; `AppShellRegistrations.Register(UnpromptedRegistry)`: `consent`; `AppShell/Runtime/AppUnprompted.cs` `Build()` composes; `CompositionRootGuardTests` covers it (a planted owner handed in).
   - `ServicesRegistrations.Register(MetricEventList)` gains `unprompted` (`shown taken notnow ignored`, the reference's fields).
   - Acceptance: each composed record equals the fixture's record of that id (class, kind, priority, pace, once, holds, silent, node); the composed ids ⊆ the fixture's; `AppStudyTests`' parity rewritten (only `study` not built); `EventListV1.Differences(composed, Reference, built)` empty.
2. **The slot host.**
   - `AppShell/Runtime/AppUnpromptedHost.cs` (plain C# + a StaticState entry `AppUnprompted.Host`): `May(id)`, `Show(id)` (→ `Shown`), `Answer(id, outcome)` (→ `After`), `SystemNotice(id, on)` (→ `Notice`), `Slot` (what holds it), `Changed`; `New visit` on `VisitorReset.Done` and on M2a4's visit restart (`ForVisit`, `Forgotten`); every outcome → `AppMetrics.Log("unprompted", ev, id)`.
   - Acceptance (EditMode, a fake clock): an offer asked while a system notice shows is refused with the rule's reason; once the notice clears it is allowed; the consent held → the offer waits; once a visit for `pack.offer`; `Not now` and `Download` each logged once with what = `pack.offer`; New visitor resets the visit.
3. **The component.**
   - `TsNotice` gains: `Sub` (a quieter second line), `Icon` (a `TsIcon` name), `Actions` (one or two `TsButton`s: main + text), `Compact` (one line, a mark; a button when it opens more), `Wide`, and the look option (disc · edge · tile: a modifier class read from `app.design`'s `components.notice`). USS in `Services/Runtime/Ui/Components/Messages/Messages.uss`, on the theme's `--ts-system-*` roles *(unverified token names: read the generated sheet)*; never glass, never serif, solid inverse plate (Lab `messages.js`).
   - `AppDesignSettings` gains `components` (`AppComponentPicks { string notice = "disc"; }`); `AppDesignHost` applies the class.
   - The gallery's message page shows every form × the three looks.
   - Acceptance: a component test per part (sub, icon, actions, compact as a button, wide); the gallery page renders; `UiKitGuardTests`, `ThemeTokenGuardTests` green.
4. **The dock.**
   - `AppShell/Runtime/Notices/SystemNoticeDock.cs` on a new notices layer of `AppScreensHost` (between overlays and entry): items in `UnpromptedRule.Dock` order; at most the rule's count; each item by its record id; hidden while the entry layer shows.
   - The network's view (`AppShell/Runtime/Notices/NetworkNoticeView.cs`): `AppNetwork.Service.Notice` → Banner (`state_offline_title` / `net_slow_title`, `net_off_line` / `net_slow_line`, OK = `net_ok`) · Mark (`net_mark` / `net_mark_slow`, a compact button, its aria label the title) · Back (`net_back`, sub `net_back_sent` when something was sent); OK and the mark call `Tap()`; each shown state told to the host as `SystemNotice("net.notice", on)`.
   - Acceptance (PlayMode, LivingRoom, the network stand-in): offline → the banner docks under the search; OK folds it; the mark reopens it; back → Back online then nothing; a card open → the mark only; the four looks × light / dark render; one real-input test per button.
5. **The offer.**
   - `AppShell/Runtime/Notices/PackOfferView.cs`: when `AppPacks.Service.OfferDue(consentShowing)` and `May("pack.offer")`: `Show`, the toast (`pack_offer_title`, sub `pack_offer_line` with the size, Download main · Not now text), only on the main screen with no card open (it steps away and comes back); Download → `Answer(taken)` + `PackService.Ask()`; Not now → `Answer(notnow)`; asked after the consent's answer and after Start when the metrics are Off (the Lab's two `on(...)` hooks).
   - Acceptance (PlayMode, the pack stand-in on, Wi-Fi stand-in): the offer shows once after the consent; offline at that moment → it waits behind the banner and shows after Back online clears; a card open → hidden, back on close; Download starts the stand-in's download; both answers logged once; a build's installed source → never shown.
6. **The rows.**
   - Index edit 3. `[EditorRow("app.policy.what-plays-at-once.unprompted")]` in `Services/Editor/Unprompted/UnpromptedRows.cs` over `AppUnprompted.Build()`: one line per record in `UnpromptedRule` order through `UnpromptedRule.Row` (name · class · pacing · node by name); records of unbuilt blocks are not listed (they are not composed).
   - App-state notices: drawn from its `field`; a pick restyles the dock live in Play Mode.
   - Acceptance (real window): names and (i) = the index's; the lines = the composed registry; the pick one Undo, saved, reloaded, pushed live; `EditorRowBindingTests`, `EditorPartRegistryTests` (its `builtBlocks` pin += `M2a6`), `EditorShownRuleTests`, the Lab's `python build.py` green.

LOOK:
- The Lab's prints above are the approved look: printed first, matched, never invented.
- Game view, phone portrait (the dock's M2a6 place) + tablet landscape (said "M2b4 places it"): the banner, the mark, Back online, the offer, the offer waiting behind the banner, × Premium / Playful × light / dark × the three notice looks; text XL.
- Prints, dark skin, 880 + 620 pt: 1.5's Unprompted things; 1.2.4's App-state notices row.
- Good means: a notice never reads as a place's label (solid plate, sans, straight); the banner's OK and the mark at 44 pt; the offer's two buttons distinct (main / text); nothing under the search's shadow; the status readable without colour alone (icon + words); the offer and a notice never overlap.
- The walk table goes in the report; no test of a step before its walk is good.

TEST PLAN:
- Baseline: none.
- Feature, per step:
  - 0: `EditorRowBindingTests`, `EditorPartRegistryTests`, `EditorShownRuleTests`, `render_index.py --check`;
  - 1: the composed records fixture, `ServicesUnpromptedTests`, `CompositionRootGuardTests`, `AppStudyTests`, `ServicesStudyTests`;
  - 2: the slot host fixture, `StaticStateGuardTests`;
  - 3: the component fixture, `UiKitGuardTests`, `ThemeTokenGuardTests`, `ThemeUssStaleTests`, the gallery's test;
  - 4: the dock + network flow (PlayMode), `AppScreensSceneTests`;
  - 5: the offer flow (PlayMode), the pack service fixture;
  - 6: the rows fixture (real window), `EditorRowDrawersTests`, `DesignSystemEditorTabTests`, `LivePushFamiliesTests`.
- End: **one CORE**. Shared ground: the app's screens host (a new layer), the message component, the event list, the design file.
- Gates: zero failures; new tests seen red once; `persistentDataPath` untouched; captures opened and judged; times per run.

Stop when: 0-6 built, every acceptance shown, CORE green. **Budget stop order:** 0 → 1 → 2 → 3 → 4 → 5 → 6. Past ~430 k tokens hand off the rest in that order (part 2's first steps). The 17 Dec device check needs 0-4.

Docs: `proj_guides/DOMAIN_TEMPLATE.md`: anything a domain shows unasked is a record it registers (`Register(UnpromptedRegistry)`) and asks `AppUnprompted.Host.May` before it shows; file headers; `tools/notes.tsv` for `AppShell/Runtime/Notices`, `Services/Editor/Unprompted`; `ctx.py --check`. Proposed lines: `_6.0` §2 (the manager built), kit README §8.4 "M2a6" (what landed).
Out: the consent's file, ages, words rows, battery saver, a call, the freeze (part 2); the AR states' notices (M3); tips and asks (M5a, M5c); the dock per format (M2b4). Paid calls: none. Git: none.
WORKER MODEL: Opus + high. New shared wiring every later block joins: the slot host, the dock on the app's screens, the message component's forms. SUBAGENTS: Unity single owner; at most one read-only (every `new TsNotice(` caller and the `ts-message` USS, with what each uses), Sonnet + medium.
Report: the round-close template + the walk table; the composed records table; the event lines of the offer's two answers; each guard's planted case; exact paths; a one-line commit message. System notes: no.

---

## `M2a6 part 2 -- O ficheiro do consentimento, as idades, as palavras; poupança de bateria e chamada; a lista congelada`
GATE state: part 1, M2b2 and M2a3 part 4 committed and green. **Owed, your first act under the lock:** one Game-view capture + one POI Editor capture; "before" prints of 1.7 Feedback, 1.5 › Performance (the battery saver line); the Lab's 1.7 part and the dock's saver and call lines (the Lab: the Preview strip's Battery saver and A call) printed.

First open:
- **POI Editor › App › 1.7 Feedback:** Automatic metrics (On, after consent · Off); Who may say yes alone: In study mode (18), For the metrics (13), both greyed with "Only while Automatic metrics is On" when Off; The consent's words and The guardian's consent and the child's assent as word boxes (Aa) in the bar's language; the three DEV lines of M2a1 as before; the M13 rows dimmed.
- **Tablet, dev build:** metrics Off (pushed from the Editor or a test wall) → no consent page, no session file. The consent's first line names the ages from the file. Dev panel › Device: **Battery saver** and **A call** switches. Battery saver on → "Battery saver is on: lighter effects, same visit" docks for 6 s, once a run; the tier reads one step lower. A call during the castle narration → it pauses; the call ends → "A call paused the guide. Tap to go on." docks; one tap → it goes on.
- **POI Editor › 1.5 › Performance › Battery saver:** "When the phone saves its battery: one tier lower, every effect's Calm form; said once." (read only).

What the builder must read first:
1. `.clinerules/00`-`60`; skills `round-close`, `unity-test-run`, `unity-playmode-fixture`, `visual-check`, `editor-rows`, `device-session` (§2-3, for the plugin's check).
2. Kit: `Runtime/Data/FeedbackSettings.cs`; `Runtime/Rules/Device/DeviceTierRule.cs` (its second `namespace` block: `PowerSaveRule`, `AudioInterruptionRule`); `Tests/EditMode/ServicesDeviceStateTests.cs`. README §8.1 items 4-5, §8.5 F1, F5, F7; PORT_MAP §22.3, §22.5.
3. Unity: `Services/Runtime/Audio/AudioInterruptionRule.cs` (whole), `Card/Runtime/Audio/CardAudioService.cs` (`_interruption`, `Apply`), `Services/Tests/EditMode/AudioRulesTests.cs` (its three `Interruption_*` tests); `Guide/Runtime/Tour/Screen/TourStepVoice.cs` (the tour's voice); `Services/Runtime/Rules/Consent/ConsentRule.cs`; `Services/Runtime/Study/StudySession.cs` (`Consent`, `Who`, `Answer`).
4. M2b2's consent: `AppConsent` and `ConsentView` *(paths from its report)*; `AppShell/Runtime/Onboarding/AppLaunchHost.cs` (`MetricsOn`).
5. Families: `AppShell/Runtime/AppShellRegistrations.cs` (`Profiles`, `Policy`), `AppDocumentFamilies.cs`; `Services/Runtime/Data/Services.Runtime.Data.asmref` (the Data asmref to copy for Feedback).
6. The row model: `PoiEditor/Editor/Shell/EditorIndex.cs` (`Row`, `Str(o, …)` reads), `EditorRowDispatch.cs` (`IsLive`, `DrawRow`), `PoiEditor/Editor/Kit/EditorRowDrawers.cs` (`Planned`, the switch); M2a3 part 4's `WordsRow`; `proj_guides/_6.1_Editor_Index/render_index.py` (where `when` is printed, the schema's keys list).
7. The plugin form: `TileStories/Assets/Plugins/Android/SecureKeyStore.java` (the only Java plugin: M2a1's share plugin was not built, `Services/Runtime/Study/ISessionExport.cs` has only `LogSessionExport`) with `Services/Runtime/Secrets/SecretStore.cs`, and `Plugins/Android/AndroidManifest.xml`.
8. The study's list: `Services/Runtime/Rules/Study/MetricEventList.cs` (`EventListV1.Reference`, `V1`, `Differences`), `Services/Tests/EditMode/LabStudyFixture.cs`, `AppShell/Runtime/AppMetricEvents.cs`.

Traps I saw (part 2):
- **The kit's `AudioInterruptionRule` is a `static class`; Unity's is a `sealed class` with instance state.** Merge the kit's members (`NoticeId`, `Word`, `CallState`, `CallActions`, `Starts`, `Ends`, `NoticeShows`, `Tap`) into Unity's class as static members (no name collides with `Step`, `Result`, `AppPaused`, `DeviceChanged`, `Forget`, `HeldByApp`); the kit's tests then compile unchanged. Never a second class of that name.
- **`AudioRulesTests.Interruption_ThePhoneCall_PausesWhilePlaying_AndResumesAtTheSamePlace`** pins today's auto-resume after any pause. Developer decision C1 keeps it for leaving the app and adds the call's wait: `AppPaused(false)` after a hold during which a call began returns a new `Step.Wait` (position kept; the line docks); the tap returns `Resume` (or `Reload` when the output changed meanwhile). Rename the test to say "leaving the app", add the call's test.
- **The kit's `PowerSaveRule.Tier` returns Low** (the Lab's code), against decision F1 (one step down + Calm). If the Architect's kit fix (below, 4) landed, place it; if not, place the kit's file and change `Tier` to one step down with its test (list it for the kit).
- **`FeedbackSettings` keeps its own `format` and `version` fields** (as Unity's `ProfilesDefinition` does); its namespace is `TileStories.Feedback`, its folder `Feedback/Runtime/Data/` with a new `Feedback.Runtime.Data.asmref` pointing at `TileStories.Data` (the GUID in `Services.Runtime.Data.asmref`). The Feedback domain has only `Runtime/Words/` today: `DomainShapeTests` skips a folder with no runtime asmdef; run it and `DomainCategoryGuardTests`.
- **M2b2's `AppConsent` port holds constants:** feed it from the record where the app's documents arrive (as `AppPolicyHost`), and on a live push; the port keeps its defaults when the wall has no `app/feedback.json`.
- **`when` is new to the C# model:** `EditorIndex.Row` gains `When`; `EditorRowDispatch.DrawRow` checks it before a live row draws (a group's `when` covers its rows); the condition's field read through `ctx.Field`; `render_index.py` already lists `when` as a key and prints it (`render_index.py` near its schema keys and its row line): add a form check (`<family>:<path> = <value>`).
- **The words rows** (`kind: words`, `keys` listed) are drawn by M2a3 part 4's `WordsRow`: no code here beyond binding; the guardian / assent row has no `keys` in the index: the Architect lists them (`fb_guardian_*`, `fb_assent_*`, from `Feedback.words.json`).
- **`PowerManager.isPowerSaveMode` needs no permission; audio focus needs none** (`AudioManager.requestAudioFocus`). The plugin must not take the focus away from Unity's own audio *(unverified: whether Unity's player already requests focus; test on the device)*.
- **The freeze is a test, not a comment:** a constant list in the test (feature + evs), equal to `EventListV1.V1`, to the composed list + `study`, and to `LabStudyFixture`'s M2a + M2b rows.

Index edits (yours, under the lock, the file re-read first). The Architect's (below, part 2) first: check them.
1. Bind 1.7: `app.feedback.automatic-metrics` → `field: app.feedback:metrics` (its options keep `true` / `false`); `app.feedback.ages.study` → `app.feedback:ages.study`; `app.feedback.ages.metrics` → `app.feedback:ages.metrics`; the group `app.feedback.ages` gains `"when": "app.feedback:metrics = true"`.
2. `app.policy.performance.battery-saver` → an `[EditorRow]` passive (the Architect sets kind and status).
3. Step 6: `indexParts` += `pol:perf` if part 2 of M2a4 did not add it. `render_index.py`, `--check` 0.

Build (in order):
0. **GATE + index edits 1-2.** Acceptance: captures opened; `--check` 0; the three index fixtures green.
1. **`app/feedback.json`.**
   - Place `FeedbackSettings.cs` (+ asmref, above). `AppShellRegistrations.Feedback = new WallDocumentFamily<FeedbackSettings>("app.feedback", "app/feedback.json", 1, "Feedback", WallDocumentScope.App)`; registered.
   - `AppShell/Runtime/AppFeedbackHost.cs`: the record → `AppConsent` (ages, metrics) and `ConsentRule.Due(metrics, answer)` for the launch; live push.
   - Acceptance (EditMode + PlayMode, temp root): metrics Off → no consent page, no session file, no line; On → the page names the record's ages (a planted 16 shows "16"); a fresh wall writes no file; `CompositionRootGuardTests`, `WallDocumentFamilyTests`, `LivePushFamiliesTests`, `DomainShapeTests` green.
2. **The first `when`.**
   - `EditorIndex.Row.When`; the dispatch's greyed line with the reason (the condition row's index name and the option's name); a condition on a missing field = live (no reason invented).
   - 1.7's rows draw from their fields; the words rows through `WordsRow`.
   - Acceptance (real window): metrics On → the ages editable; Off → greyed with "Only while Automatic metrics is On", their values unchanged; each edit one Undo, saved, reloaded; a planted malformed `when` fails `render_index.py --check`; the words rows write the wall's own wording (M2a3's rule); `EditorRowBindingTests`, `EditorShownRuleTests` green.
3. **Battery saver.**
   - `Services/Runtime/Rules/Device/PowerSaveRule.cs` (from the kit's second block; F1); `IPowerSave` port (Android `PowerManager.isPowerSaveMode()` at start and at `OnApplicationFocus(true)`; the Editor's stand-in); `AppDeviceHost` (M2a4) applies `PowerSaveRule.Tier` to `AppDevice.Tier` and the Calm floor *(the floor's reader is M3's EffectDirector: expose `AppDevice.CalmFloor` now; nothing reads it yet but the test)*; `Turned` → `SystemNotice("power.saver", …)` and the dock's line (`power_saver`, icon spark, info) for `ShowMs`.
   - Acceptance (EditMode + PlayMode): on → tier one lower (High → Mid, Low stays Low), the line once, gone after 6 s; off → the measured tier back, no line; on again in the same run → no line.
4. **A call.**
   - The merge (trap above); `IAudioFocus` port: Android plugin `pt.tilestories.audio.AudioFocus` (Java, `AudioManager.OnAudioFocusChangeListener`; transient loss → call starts, gain → ends; declared nothing new in the manifest), the dev panel's stand-in; `AppShell/Runtime/AppCallHost.cs`: `Starts(tourPlaying, musicOn, miniPlaying)` → pauses `TourStepVoice` and the card's narration (`CardAudioService`'s hold); `Ends` → `NoticeShows` → `SystemNotice("audio.call", on)` and the dock's line (`audio_call`, a button notice); its tap → `Tap` → resumes what the call paused (F7: whatever was paused, the line shows).
   - Acceptance (PlayMode, LivingRoom): the castle narration playing → a call → paused, no line during the call; the call ends → the line; tap → it goes on at the same second; nothing goes on by itself; a narration the visitor had paused stays paused and shows no line; leaving the app (pause / resume) without a call → today's resume; `AudioRulesTests` green with the renamed test and the new one.
5. **The dev panel and 1.5.**
   - Dev panel › Device: Battery saver (On / Off: the stand-in) and A call (Start / End). One real test per button.
   - `[EditorRow("app.policy.performance.battery-saver")]`: the passive line.
   - Acceptance: the buttons drive the same paths as the ports; the row's line = the index's help; the 0.4 row `saver-call` is not drawn (0.4 is M2b's; the dev panel is its Unity form).
6. **The event list v1, frozen.**
   - `Services/Tests/EditMode/EventListFreezeTests.cs`: the frozen constant (feature + evs + block) = `EventListV1.V1` = `AppMetricEvents.Build()` + `study mark` = `LabStudyFixture`'s M2a + M2b rows (+ `place tap`, D3).
   - Acceptance: green; a planted extra ev on a v1 feature handed in is red once.

LOOK:
- The Lab's 1.7 part and the saver / call lines are the approved look.
- Prints, dark skin, 880 + 620 pt: 1.7 with metrics On and Off (the greyed ages and their reason); the two word boxes; 1.5's battery saver line.
- Game view, phone portrait + tablet landscape: the saver line and the call line docked (the four looks); the consent page with a planted age.
- Good means: the greyed rows readable, their reason a sentence with the other row's name; the call line obviously tappable (a button notice, 44 pt); the saver line calm (info, not warn).

TEST PLAN:
- Baseline: none.
- Feature, per step:
  - 0: the three index fixtures, `render_index.py --check`;
  - 1: the feedback family fixture, `CompositionRootGuardTests`, `WallDocumentFamilyTests`, `LivePushFamiliesTests`, `DomainShapeTests`, `DomainCategoryGuardTests`, `ServicesConsentTests`, M2b2's consent fixtures *(their names from its report)*, `AppStudyTests`;
  - 2: the `when` fixture (real window), `EditorRowBindingTests`, `EditorRowDrawersTests`, `EditorShownRuleTests`, the Lab's `python build.py`;
  - 3: `ServicesDeviceStateTests` (its saver test), the saver flow (PlayMode), the device host fixture;
  - 4: `ServicesDeviceStateTests` (its call test), `AudioRulesTests`, `CardAudioServiceTests`, the call flow (PlayMode), `TourStepVoiceSceneTests`;
  - 5: the dev panel fixture (PlayMode), the rows fixture;
  - 6: the freeze test, `ServicesStudyTests`, `AppStudyTests`.
- End: **one CORE**. Shared ground: the launch (the consent's due), the card's audio, the tour's voice, the row model (a new key), a new domain folder's assembly.
- Gates: as part 1.

Stop when: 0-6 built, every acceptance shown, CORE green. **Budget stop order:** 0 → 1 → 6 → 2 → 3 → 4 → 5. Past ~420 k tokens hand off the rest in that order.
Docs: `DOMAIN_TEMPLATE.md` (a dependent row carries `when`); skill `editor-rows` (proposed: `when`); `_6.1_Editor_Index/README.md` (`when`'s form, proposed); file headers; `tools/notes.tsv` for `Feedback/Runtime/Data`, `AppShell/Runtime/Notices`; `ctx.py --check`. Proposed lines: `_6.0` §4.6 (v1 frozen on its date), `_6.0` §9 (the metrics Off path), kit README §8.4.
Out: study mode, the experiments, the opinion, the form service (M13); the privacy sheet's switch after a child's yes (M2b2's, F5); the music and the Mini player's pause (their blocks: the rule's actions exist, nobody plays them yet); the AR states' notices (M3). Paid calls: none. Git: none.
WORKER MODEL: Opus + high. A new app family for a domain with no runtime, a new key in the row model every node may use, an Android plugin, a merge into a rule the card's audio runs on. SUBAGENTS: Unity single owner; none needed.
Report: the round-close template + the walk table; the frozen list as written; the consent's lines with metrics On / Off; each guard's planted case; exact paths; a one-line commit message. System notes: yes (the block's fourth round since the last notes: check `__AI_worker.md`).

---

## Not testable here (say "pending", never done)
- Airplane mode and a weak Wi-Fi on the tablet showing the banner, the mark and Back online; the offer waiting behind them: device check, Thu 17 Dec (the DeviceBuild of Wed 16 Dec needs part 1's steps 0-4).
- Android's battery saver and a real call (audio focus) on the tablet: the same check, or the next.
- TalkBack reading a notice and the mark's label: the same check.
- The dock and the notices matching the Lab's look: judged on prints.

## Decisions that are really the developer's (plain words; the recommendation is taken)
- **C1 · After a phone call, does the guide go on by itself?** Today the card's narration goes on by itself when the visitor comes back to the app. The Lab decided that after a call nothing goes on by itself: a line says "A call paused the guide. Tap to go on." **Taken:** after a call, one tap (the visitor may have walked away while talking); leaving the app for anything else (the lock screen, another app) keeps today's behaviour, the narration going on where it was.
- **C2 · The look of the app's own notices.** The Lab offers three: a round status disc (its default), a coloured strip down the edge, or a small coloured square. **Taken:** the status disc, as the Lab's prints show; the author can switch in 1.2.4.
- **C3 · Automatic metrics Off.** A wall with metrics Off never asks for consent and never writes a session file. **Taken** (the plan's "without consent nothing is recorded"; nothing to ask about).
- **C4 · Battery saver.** When the tablet saves its battery, the moving things on the wall get one step lighter and calmer, and the visitor is told once. **Taken** (the Lab's header and Editor row agree; its code's "lowest tier at once" is corrected in the next Lab round).

## Architect, before launch
**Index (one writer)**
1. Part 1: rows `app.policy.what-plays-at-once.unprompted` and `app.design-system.components.app-state-notices` → `M2a6`; the latter's options → the Lab's three (`disc` Status disc, default; `edge` Edge strip; `tile` Icon tile) and its help → the Lab's (`messages.js` line 20), dropping "(recommended)"; the other `pol:fx` rows (showcase, loops, tour, the guard's three) → `M3` (they are M3's EffectDirector's: `M2a_brief.md` item 4).
2. Part 2: rows `app.feedback.automatic-metrics`, `.ages` (+2), `.the-consent-s-words`, `.guardian-assent-words` are already `M2a6` (check); the guardian row gains `keys` (the `fb_guardian_*` and `fb_assent_*` keys of `Feedback/Runtime/Words/Feedback.words.json`); `app.policy.performance.battery-saver` → kind `passive`, status `decided`, block `M2a6`, help the Lab's ("When the phone saves its battery: one tier lower, every effect's Calm form; said once in the dock"), the note "No Lab behaviour" removed (the Lab has it since L2e); `tools.the-preview-bar.saver-call` → block `M2a6`, help "Unity: the dev panel's Device section".
3. `render_index.py --check` 0 after each.

**Kit gaps**
4. `PowerSaveRule.Tier` → one step down (F1) with its test, and the second block of `DeviceTierRule.cs` split into its own file (M2a4 item 5).
5. The kit's `AudioInterruptionRule` → note that Unity merges it into its existing class (the kit's compile check keeps its own copy; the names stay).

**Lab items it depends on** (L3e step 8, not blocking: Unity follows the kit's findings either way): battery saver one step down + Calm (F1); the pack offer's answers told (F3); one field for "once" (F6); "Tap to go on" whenever anything was paused (F7); the privacy sheet re-running the child's steps (F5: M2b2's).

**Order and pace:** part 1 before Wed 16 Dec's DeviceBuild (the 17 Dec check: offline and weak Wi-Fi through the manager); part 2 after M2b2 (the consent page) and M2a3 part 4 (word boxes). If time is short before 17 Dec, run M2a6 part 1 before M2a5 parts 2-4.

**Found while planning (not this block's, blocking the 17 Dec list):** M2a1's Android share of the session files was not built: `Services/Runtime/Study/ISessionExport.cs` holds only `LogSessionExport`, `TileStories/Assets/Plugins/Android/` only `SecureKeyStore.java`. "A session file pulled wirelessly" (`_6.0` M2a row, Thu 17 Dec) needs M2a1 step 6 as a small round (Sonnet + high: `SessionExportRule` exists; the Java class, the provider, the port) before Wed 16 Dec.

**Brief critic:** part 1 (a new shared pattern: the slot host and the dock) — `__AI_Architect.md` §6.
