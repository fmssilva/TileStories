# A · Critical review of `_6.0_Unity_Implementation_Plan.md` (2026-12-01, read-only)

- **Read:** `_6.0` (all); `EditorIndex.json` (parsed: 92 nodes, 594 rows, 69 `later`); `DOMAINS.md` (globs run over the Lab's 412 files); `STATE_MAP.md`, `SCREENS_MAP.md`, `BLOCKS_MAP.md`, `PROTOTYPE_STRUCTURE.md` (module list); `_6.12` A-G; kits `_6.8`, `_6.9`, `_6.10`, `_6.13` (README + PORT_MAP + file lists); `_6.4`, `_7.1`, `_Test_Suite_3.md`, `__Architect_Todo.md`, `__curr_plan_tracker.md`; `Assets/Framework/`, `Assets/Apps/`, `Packages/manifest.json`; `git log -40`.
- **Not done:** no Unity, no tests, no Lab build. Nothing was run; every "verified" below is a file read or a grep.
- **Marks:** **[V]** verified in files (file:line) · **[S]** suspected (inference, to check).
- `_6.0:N` = line N of the plan.

## 0 · Verdict in 8 lines

- Module coverage is good: 409 of 412 Lab files have exactly one domain; every index node has a block.
- The weak part is the **pilot**: the plan calls it a date checkpoint, but the study (`_7.1`) needs things that sit in M13 or nowhere (analytics export, session id, reset between participants, consent wording, the real-wall test).
- **M2 is the foundation block and it is the thinnest in kit:** saves, outbox, offline, packs, router, words importer have no kit part yet, and M2 is "next".
- **Visitor state has no model:** authored data has versions and migrations; the visitor's saves (about 15 `P.*` keys in the Lab) have none, and no "Forget".
- Three order errors (Ask `set_time` before the Ask registry; the Sun's site before `geo.json`; the device tier at two levels).
- Statuses are ahead of proof: M1 and M2.0 are "done" with their device checks still in the future.
- The real 22 m U is tested for the first time at the rehearsal (21-24 Jan); spike 1 has no date, no gate, no plan B in `_6.0`.
- Cross-cutting holes: pack hosting, Play's children/data-safety rules, numeric performance budgets, the scenario runner, an accessibility guard, a UI-text literal guard.

---

## 1 · Blockers

### B1 · The pilot build cannot feed the study as `_7.1` describes it [V]
- `_7.1:199-200`: RQ3 uses "your passive analytics log (dwell time, POI taps, circuit completion — comes from the app automatically)"; `_7.1:308`: everything "keyed only by session ID".
- `_6.0:143`: senders, study mode, outbox = M13. `_6.0:159,164`: the pilot build is after M5 (realistic) or M9 (M1 pace). M13 is never in it.
- M2 has "consent, metrics port" (`_6.0:132`) but no sink: Unity holds only `ICardEvents` + `LogCardEvents` (`Services/Runtime/Metrics/`).
- No row owns: a session id shown on screen (to link the paper questionnaire), a reset between participants, a local export of the events.
- **Edit (M2 row):** add "metrics sink to a local file per session (JSON lines), session id shown in Help and about + the dev panel, **New visitor / Forget** (clears every save slice), export of the session files over adb". **Edit (§4.3):** add a line "Pilot minimum, whatever the pace: local metrics file, session id, New visitor, consent wording approved by ethics".

### B2 · No "pilot readiness" owner after the `_6.12` rewrite [V]
- `_6.12/D:118` had "M8 MVP pilot: real sections + the museum's Tier D; content import, voices, DeviceBuild; perf gates; screen-reader smoke". The rewrite dropped the row; P (`_6.0:125`) took the dates only.
- Unowned today: the museum's Immersal maps for the whole U, the first test on the real wall, the 20-minute run on the pilot tablet, which places carry content at the pilot (3 zones = 9.6 m of 23.9 m, "about 20 empty places + the Paço", `_6.0:355`).
- `__Architect_Todo.md` still ends with "M8 the pilot" (stale name, no plan row).
- **Edit (§4.2):** a row **PR · Pilot readiness (no new features; 18-24 Jan)**: content scope named (zones, number of places with card + voiced tour), maps of the real wall, one full session on the real wall, 20-min thermal on the tablet, crash-free run, New visitor, export. Gate = the rehearsal.

### B3 · Spike 1 (tracking on the real 22 m U) has no date, no gate, no plan B [V]
- `_6.0:124`: only "a December date for spike 1" inside R. Not in §4.3's Thursdays (`_6.0:174`), not in §8.
- `plan.md:367,500` had "Plan B (several maps, or one per section) decided after it"; `_6.0` lost it.
- `_6.9/README.md:19-21` and `PORT_MAP.md:222`: the 22 m fixture's generator "waits for the museum's measurements of the U"; `README.md:101`: `joins` / `turn_deg` unknown.
- So M3 "Faces (the U)" (`_6.0:133`) is built on three flat prints; the U, the corners and the multi-map handover meet reality at the rehearsal.
- Spike 3 (first download, `plan.md:343`) is gone from `_6.0`; spike 4 "contrast on the real tiles" is on Thu 7 Jan (`_6.0:133`), which is a print session at home, not the museum.
- **Edit (§4.2 R row + §4.3):** "Spike 1 at the museum **by 18 Dec**: Immersal map of one face + one corner, drift over the 22 m, relocalise after walking, the U's measures (face widths, turn angles). Result decides: one map / one per face with handover (`ArSessionRule` gains the handover) before M3 starts. Fallback named: QR / reference photo per section (index `places.the-wall.tracking`)". Add spikes 1-4 as a small table with date, place (museum / prints) and what each decides.

### B4 · M2's kit covers the pure rules only; the foundation services have no kit and no Lab hand-off yet [V]
- `_6.8/README.md:17-21` "What it is not": runners, views, Editor rows, "the offline rules". `PORT_MAP.md:210-211`: screens and offline left out ("The Lab decided none as a pure rule"), written 30 Nov, before L0 (system notices), L2 and L2c (offline forms registry).
- `_6.8/Runtime/` has no file for: saves, outbox, network/offline, packs/downloads, router, AppBoot, words importer, a11y, permissions, device tier.
- `_6.0:220` promises "part 3: words importer + AppShell part" by 8 Dec; nothing promises the rest. `_6.0:132` says M2 is "next (after L2c)".
- The Lab now has `services/network.js`, `offline.js`, `packs.js` (not in the kit's port map).
- **Edit (§5 kits table):** replace the `_6.8` line by "`_6.8` re-sync after L2c (by 8 Dec): part 3 words importer (re-runnable, see S6); part 4 AppShell (router state, screen/overlay/section registries, host lists); **part 5 device state** (save slices, outbox, network + offline forms, packs + Wi-Fi rule, visit clock) from `services/network.js`, `offline.js`, `packs.js`, `STATE_MAP.md`'s `P.*` rows". M2 does not start before parts 3-5 compile outside Unity.

### B5 · The visitor's saves have no model, no version, no Forget [V]
- §3 (`_6.0:100-113`) versions and migrates authored data only. "saves" is one word in `_6.0:19` and `:132`.
- `STATE_MAP.md:52,115-132,243,259`: about 15 visitor keys (`P.profile`, `P.guide`, `P.kqDone`, My list, `P.findRecent`, the visit's memory, `P.asksDone`, `routePlace.<id>` with its own `v`, `P.profile.together`), most marked "PlayerPrefs; guess". "Forget clears" appears on 6 rows; `_6.0` never says Forget.
- Unity has only the card's store (`Services/Runtime/Saves/ICardStateStore.cs`, `DeviceStateStore.cs`).
- Every later block (M5 saved place, M7 progress, M10 My list + route state, M11 album + stamps, M13 study id) will invent its own key, and a pilot tablet updated between builds keeps stale state.
- **Edit (§2 registries table):** "Services · `SaveSliceRegistry` (`slice id, version, migrate, clear`) · each domain's Host". **Edit (§3, new bullet):** "The visitor's state: one file per slice in `persistentDataPath`, `format` + `version`, a migration per bump, one `Forget` that clears every registered slice, `IsolatedVisitorState` in tests; never PlayerPrefs outside Services". **Edit (recipe 4e):** "its saves = one registered slice".

---

## 2 · Should fix

### S1 · Order errors between blocks [V]
- **Ask `set_time` in M4** (`_6.0:134`) but `AskToolRegistry` is Guide's and is born in M5 (`_6.0:135`); `_6.0:91` says "Guide wires the lower WallTime, Geo, Card itself". **Edit:** move `set_time` to M5's row ("Ask tools: … `set_time` over WallTime").
- **The Sun in M4 reads `D.wall.geo.site`** (`_6.0:246`, L4) but `geo.json` and the Geo assembly are M9 (`_6.0:139`). **Edit (M3 row):** "`geo.json` v1 with the site only (lat, lon, north); M9 migrates it".
- **Device tier at two levels:** M2 lists "device tier" (`_6.0:132`; index `app.policy.device-tier-battery-saver-the-budget-rules`, block M2, Services); M3 builds `DeviceTierRule` in the Wall kit (`_6.9/Runtime/Rules/WallLife/DeviceTierRule.cs`, L4). Services' `MediaLadderRule` already takes a tier as an int, "tier 0 phone" (`_6.8/.../MediaLadderRule.cs:18-19,64`) and packs are "section × tier" (`_6.0:47`). Services (L1) cannot read Wall (L4). **Edit:** "`DeviceTierRule` + the thermal port live in Services (M2); one tier scale for media, packs and effects; Wall's `EffectDirector` reads it".
- **Importance by Depth twice:** `ShownRule` "importance against Depth" ships in M2 (`_6.8/README.md:9`); `_6.0:142` lists "importance 1-10 by Depth" in M12. **Edit:** M12 keeps "the card's importance row"; the rule is M2's.
- **Step T twice:** T1's F5 "scene once per fixture" (`_6.0:131`) and M2's "step T: scene loaded once per fixture + test-suite review" (`_6.0:132,269`). **Edit:** delete step T from M2 and §6; M2's gate reads "CORE and FULL as T1 left them".

### S2 · Statuses ahead of proof [V]
- `_6.0:129` M1 "✓ done (device check 3 Dec)": today is 1 Dec, the check has not happened.
- `_6.0:130` M2.0 "✓ done" while its gate's "Thu 10 Dec: 4 looks × 4 formats on the tablet, font scale, glass blur spike" is 9 days away; `__Architect_Todo.md` "M2.0b close: Not rerun (RAM): … CORE" is unticked.
- `EditorPartRegistry.cs:17`: `BuiltNowBlock = "M1"`. M2.0's 56 index parts are outside the drawer guard although recipe 4c says "the milestone joins `BuiltBlocks`" (`_6.0:186`).
- `_6.0:133` M3 "kit port running" vs commit `52186c8` (composer ported). `_6.0:238` L0 "now: the running round" vs the to-do's `[x] Lab round L0`.
- `_6.0:130,219`: kit "write by 4 Dec" for a block marked done.
- **Edit:** Status column takes three values: `built` (merged, automatic gates green) · `device ✓ <date>` · `done` (both). M1 = built, device 3 Dec open; M2.0 = built, device 10 Dec open. Add "`BuiltBlocks` holds M2.0" to M2.0's remaining list.

### S3 · Numbers that disagree [V]
- Knobs: "10 knobs / 26 options" (`_6.0:130`) vs "15 knobs" (`_6.0:333`) vs "14 knob slots" (commit `f4d9155`, to-do "After L1c").
- Motion: "Rise/Pop/Fade + exit Fade" (`_6.0:331`) vs 9 presets (`_6.0:130,333`).
- Tests: CORE "≤ 15" (`_6.0:132,267`) vs T1 "≤ 6 min" (`_6.0:131`); FULL "≤ 60, target ≤ 50" (`_6.0:132,268`) vs T1 "≤ 26 min" (`_6.0:131`). Measured: CORE 10.8, FULL 51.1 min (`_Test_Suite_3.md:32-33`).
- Weeks: the §4.3 table still charges M2.0 one week inside a window that starts 2 Dec (`_6.0:150,154`); T1 ("running") is charged nothing. Without M2.0, realistic reaches M6 at 5.5 weeks, so the "pilot after M5" marker is stale either way.
- Data versions: "v1 → v2" (M2), "v2 → v3" (M3), then per-file names ("`time.json` migration") (`_6.0:132-134`); `_6.8/README.md` decision 6 puts `wall.json` **version 3** in M2. Every file is at `version: 1` today (`Apps/LivingRoom/Data/*.json`).
- Inputs: header says audit "A-F" (`_6.0:5`); G exists and §7 cites it (`_6.0:279`).
- `_6.10/README.md:1,3`: "the guide block of M4-M7 … with the Ask proxy" (old numbering; the proxy is M15).
- **Edit:** one line per number in §9 ("15 knobs; 9 presets"), fix the M2.0 row; test caps = T1's result once measured, one place (§6); §3: "each file has its own `version`; a milestone names the files it bumps (M2: profiles, wall 1→2, media; M3: wall 2→3, zones, wall-life)"; rebuild the weeks table from today with T1 in it.

### S4 · Lab rounds that leave Unity guessing [V unless marked]
- **M3, the U and corners:** the Lab's wall is flat (`long-wall.js` is Lab-only); `_6.9/PORT_MAP.md:223`: "how the marker bends or picks a face is the markers' view, measured at the slice". Not in L3 (`_6.0:245`). Breaks `_6.0:328` ("nothing in exploration mode"). **Edit (L3):** "a marker, a region and On tap at a corner: one decision print each (bend / pick a face / hide)".
- **M3, AR session states:** the gate shows "AR states on the prints" (`_6.0:133`); L3 lists no print of localising / limited / lost / relocalising / resume. [S: the Lab may have them under the system notices of L0.] **Edit (L3):** "prints of the 7 session states × 2 styles, each classed system notice or content".
- **M3 kit holes:** no rule for `pointing.js` (80 lines), `standing-spots.js` (116), `place-numbers.js`, `caption-anchors.js`, `under-river.js`, `wall-strip.js` (kit `Runtime/` list; `PORT_MAP.md:224` says "none is in PROTOTYPE_STRUCTURE as a pure module", but the six files exist). No v2 → v3 fixtures (`README.md:195`: "no migration"). `_6.0:221` promises pointers, spots and fixtures by 12 Dec; the strip, numbers, anchors and river are promised nowhere. **Edit (`_6.0:221`):** add those four.
- **Index rows `later` with no Lab round:** the video player's options (M6; not in L6); Place in AR's default distance and height (M12; not in L12); the wall reveal's looks, each media kind's default look pick, Media here cells (M3; L3 names 4 rows + "7 author-only", unnamed); rights and permissions, sources, Add · Move up, lines that play media, group by home, bulk review (M14; not in L14's list, `_6.0:256`). **Edit:** add each to its round, or write "build as written" beside it.
- **Rule tables without a row:** `_6.12/F:221` lists 19; L4-L11 pick up most; `ASK_RULES`, `PAIR_RULES`, `WQ_RULES` are in no round. **Edit:** L5 (`ASK_RULES`), L7 (`WQ_RULES`, `PAIR_RULES`).
- **Audience/depth literals:** F counted "96 + 18 branches" (`_6.12/F:216`); only L2c ("traits in 1.1") and L6 ("depth names") touch them. `NoProfileLiteralsTests` will fail each later port. **Edit (§5, every L row):** "the domain's audience/depth branches moved to traits or cells (count before → 0)".
- **Consent wording:** "the study-mode flow print with the consent wording" is L13 (`_6.0:255`), weeks after the pilot that uses it, and the ethics request needs the text now (`_6.4` item 1, 8). **Edit:** move it to L2c/M2 with the guardian + child assent screens.
- **The rounds table has no status and is out of order** (L0, L1b, L2c, L2b, L1c, L1, L2; `_6.0:238-244`). **Edit:** sort, add a Status column, cut the done rows to one line each.

### S5 · Foundations to pull into M2/M3 so later blocks are cheap
- **Save slices + Forget** (B5).
- **Outbox:** in §1 (`_6.0:19`) and used by M13 (`_6.0:143`); M2's row never builds it [V]. Add to M2 (the offline forms need it anyway).
- **Visit clock, speech input:** in §1 (`_6.0:18-19`); no milestone builds them [V]. Visit clock → M2 (suggestions, pace, visit time, metrics all read it); speech → M5 (Ask by voice) not M10.
- **Scenario runner + dev panel:** §1 (`_6.0:40`) and §6 "scene flows, one per Lab console scene" (`_6.0:261`), `DevLog` "switchable from the device's dev panel" (`_6.0:206`); no milestone; no `ScenarioRunner` in `Assets/Framework` (grep) [V]. Add to M2: "scenario runner: a named scene = wall + profile + time + screen + a save preset; every block registers its scenes; Thursday checklists and PlayMode flows start from them".
- **Reserved data shapes** for rows built late: "Its Media" on zones, routes, games; rights and sources; cross-wall route ids; a kit's origin (all M14, `_6.0:144`) [V]. Panorama content is "lossless only" (`_6.0:113`), so each late field = one more migration over final content. **Edit (recipe 4d):** "a document's v1 carries the fields of its `later` rows, empty, when the index already names their data key".
- **Accessibility as a guard, not a pass:** labels in M2, the full pass in M15 (`_6.0:311`); no guard in §1's list (`_6.0:59-69`) [V]. Add `A11yGuardTests`: every kit component that takes input exposes a label key + role; every screen registers its reading order; target size ≥ the token. Add focus order and the screen reader path to recipe 4e.
- **UI-text literal guard:** `_6.12/D:113` asked for "Localization + UI words import + literal-text guard"; `_6.0:132` kept the first two only; `UiKitGuardTests` covers colour, px, `style.*` (`_6.0:66`) [V]. Add `NoUiTextLiteralsTests` to §1 and M2.
- **Words importer re-runnable:** 1605 rows is today's count (`_6.0:132`); every Lab round adds words. "One-shot" in `_6.12/D` [V]. **Edit:** "importer re-run at each block's start: adds, renames by stable key, reports orphans; never loses a translator's edit".
- **Performance budget as numbers:** §8 says "budgets as gates" (`_6.0:309`); no number anywhere except the Editor's 16 ms and the loop guard's 33 ms (`_6.0:132-133`) [V]. **Edit (§6 or §8):** a table: frame p95 ≤ N ms on the tablet and on the reference phone, memory ceiling, start → first marker, base size, a 20-min thermal run; first values at Thu 3 Dec, checked at every Thursday.
- **Test content by scene:** covered by the scenario runner above.
- **Packages:** §8 lists Localization, Timeline, Splines (`_6.0:297`). Not installed and not listed: Adaptive Performance + the Samsung provider (M3's thermal port, `_6.0:133`; only the built-in module is in `manifest.json`), the Sentry SDK (M2), Unity Analytics (M13), the M8 transport [V]. **Edit:** complete the list with the milestone and the size cost of each.

### S6 · Cross-cutting things with no owner
- **Pack hosting** [V]: `_6.0:109` "Addressables", M2 "Downloads, Wi-Fi rule"; Addressables has `m_BuildRemoteCatalog: 0`; no word of hosting, CDN or Play Asset Delivery in `_6.0`; R's accounts are Web3Forms, Analytics, Sentry only (`_6.0:124`). **Edit (R + M2):** "where packs live: local in the pilot build (everything installed); remote host or Play Asset Delivery decided by M2, account in R".
- **Play rules for children** [V absent; S on the detail]: Playful + Fun audiences, guardian consent in R; `_6.0` has "Play internal track" (M15) and "150 MB" only. `_6.4` "Depois do piloto" has "as políticas, a classificação etária". Missing in `_6.0`: target-audience declaration, Data safety form, the Families policy's limits on analytics/crash SDKs, the privacy policy's URL, target API level. **Edit (§8 Repo and release + M15 gate):** list them; check Sentry and Analytics against the Families policy before M2 wires them.
- **Ask with minors and bystanders** [S]: the pilot tablet runs the developer's personal key (`_6.0:326`) and visitors include children; the AI provider's terms on under-18 users and on images of people are not cited anywhere. **Edit (R row):** "the AI provider's terms for minors checked; camera Ask off at the pilot (already `_6.10/README.md:170`); Ask off for the Fun audience unless ethics says yes".
- **Erasure and retention** [V]: R has "privacy text + policy" (`_6.0:124`); no feature deletes a session's data on request, and no retention line. **Edit:** with B5's Forget; M13 adds "delete a session by id at the sender".
- **Error and loading states** [V]: §4.6 covers logs and crashes; no rule for what the visitor sees when a pack, a media file, the bake or Ask fails, beyond "system notices" in M2. **Edit (recipe 4e):** "its empty, loading, failed and offline states, each on the kit's state component, each in the gallery".
- **Permissions** [V]: "permission texts" in M2 (`_6.0:132,301`); the asks themselves (camera at M2, microphone M5, location M9, nearby devices M8, photos M11) and the denied paths are in no row except "the Explore path without the camera". **Edit (recipe 4e):** "its permission: when asked, its text, what works when denied".
- **Deep links, QR, the wall picker for visitors** [V absent]: the index has a tracking row with "QR code"; `_6.0:107` says "`app/` while one app is one wall"; M14 builds cross-wall rows. No row says how a visitor lands on a wall. **Edit (§9):** "one app = one wall until M14; M14 decides the wall choice (QR / list / location)".
- **Build profiles, version numbers** [V absent]: redteam §5 asked for Dev / Release / Kiosk profiles and version + build numbers; `_6.0` has neither; M8's "big-screen kiosk" needs one. **Edit (§8):** add both; version shown in Help and about and in every crash and metrics event.
- **Licences of code assets** [V]: Nice Vibrations sits in `Assets/Plugins/NiceVibrations` ("licence = a warning until publish", `_6.0:334`); Immersal's licence for a store release is not in R. **Edit:** "Before publishing" (0.9) lists code and SDK licences too (Immersal, Nice Vibrations, fonts, Sentry).
- **Lab → Unity content path** [S]: `plan.md:388` had a "Lab → Unity converter" in M0; `_6.0` has none. The Paço was "ported by hand" (`_6.5/README.md:38`). The historian's texts enter through Editor rows that M5/M6 only build in mid-January, yet P freezes content on 15 Jan (`_6.0:125`). **Edit (P row):** "content before its drawer exists is written as JSON from the historian's sheet by a script (as `_6.5/tools/build_kit.py`), validated by the bake".
- **Other walls' folders** [V]: `Apps/Chafariz`, `Mural`, `TestWall` hold only `MediaAssets` or nothing; `_6.0:43-45` names two walls. **Edit:** delete, or name them as M14's "second wall" candidates.

### S7 · The pilot runs on a tablet with the phone layout [V]
- `_6.0:343`: "the phone layout centred at its maximum width until M15's tablet layout"; `_7.1:357`: SUS answers RQ1/RQ2 "usability, legibility at scale".
- The usability score is then measured on a layout the plan itself calls unfinished.
- **Edit (§9):** either the pilot device is a phone, or "tablet: the three screens a visitor uses most (main AR, card, tour dock) get their tablet layout in M5's block"; say which in the ethics text.

### S8 · M5 meets the pilot without a device gate, and its assets have 8 days [V]
- M5's Thursday is 21 Jan (`_6.0:135,174`); the pilot build is master on 20 Jan (`_6.0:173`).
- Mascot "model, rig, animation set (by M5)" (`_6.0:125`); its asset spec is written by 2 Jan (`_6.0:223`); L5 lists "the mascot asset list for P" (`_6.0:247`). No maker, no date, no fallback.
- Voices render after the 15 Jan freeze (`_6.0:125`).
- **Edit:** asset spec by 12 Dec (from the Lab's mascot, no kit needed); P gets "mascot delivered 6 Jan; fallback = the Lab's 2D mascot as a billboard"; M5's device check moves to Thu 14 Jan with the stand-in voices; 21 Jan = rehearsal only.

### S9 · The quarantine has no exit [V]
- `_6.0:274`: tests "→ `[Ignore("redesign: …")]`, listed in one place". `_Test_Suite_3.md:18,23`: 221 of 1157 FULL tests skipped; `RedesignQuarantine` = 53 methods, 198 cases.
- **Edit (§6):** "each entry names the block that restores or replaces it; a block's gate lists the entries it closed; the count never rises without a new named entry".

---

## 3 · Nice to have

- **N1 [V]** `DOMAINS.md` globs miss `src/world/on-tap-compose.js`, `on-tap-compose.css` (Wall) and `bright-light.js` (Services). Edit `DOMAINS.md` only.
- **N2 [V]** `_6.0:38` "AppShell: … every screen" against `_6.0:54` (each domain's views in `Screen/`) and `_6.0:86` (`ScreenRegistry`: "AppShell, Album, each section's owner"). Edit: "AppShell: the router, the entry screens, the hosts".
- **N3 [V]** `_6.4` is older than the plan: "1 ou 2 secções", "Antes do piloto (M8)", no Web3Forms / Analytics / Sentry accounts although `_6.0:124` lists them (`_6.12/D` #6 confirmed the gap; still open). Refresh `_6.4` from the R row.
- **N4 [V]** `_6.5` writes the cue `tour_step`; the Lab and M2 decision 10 say `step` (`_6.9/README.md:135`). Fold into M3's wall migration.
- **N5 [S]** Native risks met late, each at its own block: front camera while AR runs and the clip recorder (M11), the shared-play transport (M8), Street View (M9). One half-day feasibility spike each on a Thursday in December/January would move the surprise forward.
- **N6 [V]** `_6.0:149` "A week = Lab finish round + …" against `_6.0:175` "Lab round N+1 during Unity block N". Keep the second.
- **N7 [V]** The reference mid-range phone is unticked in §8 (`_6.0:295`) while M15's gate and the tier thresholds depend on it. Buy by M3 (the device tiers are tuned there).
- **N8 [V]** The thesis's "time-to-new-wall" is M14's gate (`_6.0:144`), week 15.5 realistic. If the thesis needs it earlier, measure a first value at M3 with the Panorama's 3 zones.

---

## 4 · The six questions, short

1. **One block per feature?** Modules: yes but 3 files (N1). Index nodes: all have a block. **Double owners:** device tier (M2 / M3), importance by Depth (M2 / M12), scene-once (T1 / M2 step T), Ask `set_time` (M4 / M5). **Orphans (in §1 or the Lab, in no milestone):** outbox, visit clock, speech input, dev panel, scenario runner, Forget, battery saver, quiet hours, pack hosting; six Lab wall modules in no kit (S4).
2. **Lab rounds enough?** Not for M3 (corners, session-state prints, 6 unported modules), not for the pilot's consent (L13), and about 12 `later` rows have no round (S4).
3. **Pull forward:** save slices + Forget, outbox, visit clock, device tier in Services, the scenario runner, the a11y and UI-text guards, numeric budgets, `geo.json`'s site, reserved fields for late rows, a re-runnable words importer (S5).
4. **No owner:** pack hosting, Play's children rules, erasure, error/loading states, permission flows, deep links / wall choice, build profiles and versions, SDK licences, the Lab → Unity content path (S6).
5. **Contradictions:** S2, S3.
6. **Risks:** §5.

## 5 · Top 10 risks, each with its mitigation

| # | Risk | Mitigation (plan edit) |
|---|---|---|
| 1 | Tracking on the real U fails or drifts; found at the rehearsal | B3: spike 1 by 18 Dec with a named plan B |
| 2 | The pilot yields no usage data | B1: local metrics file + session id + New visitor in M2 |
| 3 | M2 overruns (20+ deliverables, 1.5 weeks, kit for a third of them) and delays every block | B4: kit parts 3-5 first; split M2 into M2a device state + words, M2b screens + router, M2c Editor speed, each with its gate |
| 4 | Ethics approval late or refused for children / Ask | S4 consent wording now; S6 Ask terms; the §9 fallback stays |
| 5 | The mascot and voices arrive after M5 | S8: spec 12 Dec, delivery 6 Jan, 2D fallback |
| 6 | Content cannot be entered before its drawers exist; freeze 15 Jan slips | S6: scripted JSON from the historian's sheet, validated by the bake |
| 7 | Save and data churn: each block adds keys and migrations over "final" Panorama content | B5 + S5 reserved fields; per-file versions (S3) |
| 8 | FULL creeps back over its cap; 221 skipped tests hide regressions | S9 quarantine exit; one cap in §6 from T1's measure |
| 9 | "Done" without the device: glass, fonts, frame time fail late | S2 three-value status; numeric budgets (S5) checked every Thursday |
| 10 | Store release blocked in M15 (children's policy, size, hosting, SDK licences, iOS) | S6: decide hosting and SDK choice in M2; the release checklist in §8 with owners now |
