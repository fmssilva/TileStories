# D · Critique and merge of audits A, B, C (2026-12-01, read-only)

- Read: `_6.0`, A/B/C, DS (`M2_design_system.md`), `DOMAINS.md`, `EditorIndex.json` (parsed), `_4.11` §10, `_4.12`, kit READMEs, `_6.4`, `_6.7`, the to-do, the diary, asmdefs, `manifest.json`.
- Status today: M0, M0b, M0c merged (30 Nov-1 Dec); M1 on master with its automatic gates green; its device check is Thu 3 Dec (`__night_diary.md` "M1 part 3"). The §4 table has no status column, so A's M1 edits come too late.

## 1 · Verification (24 claims)

| # | Audit | Claim | Verdict | Evidence |
|---|---|---|---|---|
| 1 | A | Index: 74 nodes, 515 rows | confirmed | `EditorIndex.json` `counts`; parsed: 515 rows, 411/28/76 |
| 2 | A | plan.md had 14 milestones M0-M13; §4 compressed them | confirmed | `_6.0_Unity_Plan_Inputs/plan.md:388-401` |
| 3 | A | Pilot items (3 games, postcard, share, What next?) sit in M9+ | confirmed | `_6.0:121` vs `:238-242` |
| 4 | A | M4-M7 row says "with the Ask proxy"; §9 puts the proxy after the pilot | confirmed | `_6.0:119` vs `:249` |
| 5 | A | #65 mascot runtime and assets not scheduled | confirmed | `Guide/Runtime` has only Data, Tour, Voice; `_6.10/PORT_MAP.md:198` lists the mascot as still to port; no P item |
| 6 | A | #80 service accounts (Web3Forms, Analytics, crash) missing | confirmed | no hit in `__Services_And_Keys.md`; `_6.4` items 1-9 omit them |
| 7 | A | #72 Story Editor gaps MISSING | **wrong**, dropped | built: `world/story-editor.js:82-85`, `world/time-journey.js:77-81` (not yet approved) |
| 8 | A | #21 screen reader: 0 Unity files, MISSING | overstated | `NavLabelRule.cs:8` + 9 card files carry labels; `_6.0:219` (§8), so "implied" by A's own legend. The milestone gap is real |
| 9 | A | #14 glass MISSING | overstated | DS Q3; `_6.7` step 4 measures the glass card's blur cost |
| 10 | A | #93 perf gates MISSING | overstated | `_6.0:217` (§8); `_6.7` "O que esta sessão decide" sets the budgets. The gap: no §4 gate |
| 11 | A | #94 permission texts MISSING | overstated | `_6.0:209` (§8): implied |
| 12 | A | #62 card restyle MISSING | overstated | DS §5 step 4: "the 7 card parts gain the Playful and knob rules" |
| 13 | A | #88 after-the-pilot: 7 nodes + 23 rows | overstated (count) | the 7 nodes hold 20 rows; 28 rows carry `block: after the pilot` |
| 14 | A | #95 children's consent only implied | confirmed, and already in R | `_6.4` item 1 "As crianças", "Quem está à volta". A's R addition is redundant |
| 15 | B | Verdicts db unreadable | confirmed | `ArtifactData list verdicts` on `BTStf9wCxVJF2Ln8XSXSjS` returns "no such artifact … or no access". The memory's pointer is stale |
| 16 | B | `_4.12` stale: 4 lacunas built since | confirmed | `_4.12:11-18` still lists them; built: `standing-spots.js:1`, `guide-button.js:74-76`, `story-editor.js:82`, `time-journey.js:77` |
| 17 | B | ids still `classic`/`length` | confirmed | `core/profile.js:26`; `feedback/feedback.js:26-27` |
| 18 | B | `:focus-visible` in 11 of 115 CSS files | confirmed | grep over `lab_src/src` |
| 19 | B | 122 `@keyframes` in 30 files | ~ (122 ✓; 36 files) | grep; DS §4 says 30 |
| 20 | B | ~14 M2 rows still `later` | confirmed (15) | parsed: 10 match the Architect's to-do, plus doodles, Mini player, 5.2 ×3 |
| 21 | C | Owners: 2.6 = `routes`, 3.1.2 = `map`, Learn more = `feedback` | confirmed | parsed nodes 2.6, 3.1.2; part `pl:learnmore` owner `feedback` |
| 22 | C | `BuiltNowBlock = "M1"` (one constant) | confirmed | `PoiEditor/Editor/Shell/EditorPartRegistry.cs:17,62` |
| 23 | C | 300 places = 46.1 ms per repaint | confirmed | `TestEvidence/Editor/shell_300_places.txt:3` |
| 24 | C | Panorama missing from DOMAINS; `TileStories.Tests` is really `.Runtime`; `10-structure` still calls Guide planned; 6 Lab parts (`pol:net`, `set:downloads`…) not in the index; 397 Lab files; 1.3 = 78 rows | confirmed | `DOMAINS.md` (`_6.5` on Wall's row); `TestKit/PlayMode/TileStories.Tests.asmdef:2`; `.clinerules/10-structure.md:59`; parsed index; `find` gives 397 |
| 25 | C | "17 levels"; parts M2 46 / M4-7 62 | minor | 17 assemblies, 16 levels (`AssemblyLevelTests.cs:23-39`); parsed parts 47 / 63 |

- **Dropped:** A #72. **Downgraded to "implied":** A #8-12 (they do not belong in §4 but are not lost). **Net effect:** A's "MISSING" count goes from 14 to 8.

## 2 · Contradictions between audits

| Topic | A | B | C | Pick | Why |
|---|---|---|---|---|---|
| M4-M7 split | M4 Time · M5 Guide · M6 Map + Card · M7 Stories + Routes · M7b pilot slice | old order Time → Guide → Stories → Routes → Games → Album → Map | M4 Time · M5 Guide · M6 Stories · M7 Routes + games + postcard | **Merged, by §9 priority:** M4 Time · M5 Guide · M6 Moments (+ stories' core) · M7 Pilot slice (Feedback study, 3 games, postcard/share, What next?) · M7c Routes + search and Geo light, **cuttable** | §9 Priority 1 = moments, the 1755 time travel, the voiced tour, Feedback; Priority 2 = games, postcard, loupe, Today's city; routes and search are only "also in". A puts Map (P2) ahead of moments (P1); C ties the games to Routes, which have no kit |
| Feedback's home | filler + M8 | done in the Lab | consent + metrics in M2 | C for consent and the metrics port (already in `Services/Runtime/Rules/Consent`); study mode, questionnaires and outbox in M7 | the code already holds consent in Services; the study is pilot P1 |
| Card's new features | M6 (Learn more, lenses, Stories here) | Learn more built, not approved | index says M4-M7, but "the card stays" | §9: restyle in M2.0 (DS step 4); the rest after the pilot | `_6.0:251` |
| Geo | its own block (M6) | Round K + Geo kit | filler | Geo light (Today's city, Go see it) at the end of M7, cuttable; the georeference Editor and the 3D city after the pilot | P2 only; no kit; spike 4 not yet run |
| Router owner | — | — | AppShell; Services.Ui holds a port | C | the AppShell glob already holds `router.js` |
| Rows `later` in M2 | — | ~14 | 9 | 15 (parsed) | 10 flips, 5 open (doodles, Mini player, 5.2 ×3) |
| M1 edits | append "CardTokens only" | — | M1 done | none; M1 views restyled in M2.0 | M1 merged |

## 3 · What all three missed

| # | Miss | Evidence | Fix (where) |
|---|---|---|---|
| X1 | **The time does not fit** (see 3.1) | — | cut line in §4; Q1 |
| X2 | **FULL ≤ 60 min at its edge:** M0c 59.5, M1 51.4 min; each block adds galleries and 4-format prints; the scene-once fix (~25 min, §6) has no milestone | diary (M0c, M1 gates); `_6.0:179`; to-do "Test-suite review" unscheduled | step **T** in M2; tier times in each gate |
| X3 | **Data migration per schema change:** migrator built (M1), v1 → v2 in M2; nothing says M3-M7 each bump a document version (faces, spots, looks, `guide.json`, moments, games) | `_6.3/README.md:63,84`; `runtime_bake.md:20` (bake refuses old versions) | recipe 4b: bump + migration + fixture pair, LivingRoom and Panorama `Data/` re-saved in the same commit; Panorama content is final (`_6.0:303`): lossless only |
| X4 | **Editor tools per block:** each new document needs its undo and live-push family, validator rules, Save; the readiness report has no block | `_6.3/undo_and_io.md`; `_6.0:180` | recipe step 4; readiness report in M3 |
| X5 | **Localization pipeline:** `com.unity.localization` not installed; no importer for the Lab's 1605 UI rows, no key scheme, pseudo-locale or translator export (8.3). Timeline and Splines not installed either (dropped from M0) | `Packages/manifest.json`; `_6.8/README.md:75` (content cells only) | M2: install + one-shot importer (kit) + literal-text guard; Timeline in M6 |
| X6 | **Device sessions:** only 3 Dec planned; 6 Thursdays left (3, 10, 17 Dec; 7, 14, 21 Jan); spike 1 needs a museum date in December | `_6.7`; `_6.4` item 2 | Device column in §4 |
| X7 | **No content gate in P:** freeze "mid-January", no date; voices after it (clip keys = text hashes), Ryan · Duarte only; real places need M3's rows first | `_6.0:223,258` | ready report 8 Jan · freeze 15 Jan · voices + DeviceBuild 16-18 Jan · rehearsal 19-23 Jan |
| X8 | **"Decided" uncheckable:** verdicts db unreadable (#15), `_4.12` stale (#16), 11 of 13 sheets "quase": `_6.0:288` holds for none | `_4.12:9-22` | refresh `_4.12` + bulk OK now (Q5) |
| X9 | **Editor drawers:** ~120 new for M2-M7 (C §4); §9 wants only the pilot's | `_6.0:256` | `pilot` flag per node (Q4) |
| X10 | **Ethics timing:** approval after ~20 Jan = no study data | `_6.4` item 1 | §9 fallback: usability session, no data kept |

### 3.1 Weeks per milestone vs the pilot (today Tue 1 Dec)

- Working window: 2 Dec → 17 Jan, about **5.5 weeks** without 24 Dec-1 Jan. Then 19-23 Jan for M8 rehearsal, and the pilot in the last week of January.
- A week = Lab finish round + briefing + developer validation + build + prints + FULL + Thursday. The developer's review is the bottleneck. M0-M1 took 3 days (kits, no design reviews).

| M | Weeks (realistic) | Weeks (M1 pace) | Kit | Device Thursday |
|---|---|---|---|---|
| M2.0 Design system | 1 | 0.5 | DS inventory only | 10 Dec: 4 looks × 4 formats, font scale, blur |
| M2 Services + shell (+T) | 1.5 | 0.75 | `_6.8` | 17 Dec: entry screens, offline, packs over Wi-Fi |
| M3 Wall | 1 | 0.5 | `_6.9` | 7 Jan: On tap, Wall Life frame time, AR states on the prints |
| M4 Time views | 0.75 | 0.5 | `_6.6` (rules) | 7 Jan (with M3) |
| M5 Guide + mascot | 1.25 | 0.75 | `_6.10` (no mascot) | 14 Jan: voiced tour |
| M6 Moments + stories' core | 1 | 0.5 | none | 14 Jan: acts + video, spike 2 |
| M7 Pilot slice | 1.5 | 0.75 | none | 21 Jan: rehearsal |
| M7c Routes + search, Geo light | 1.5 | 0.75 | none | — |
| M8 Pilot readiness | 1 | 0.75 | — | 21 Jan + museum |
| **Total** | **10.5** | **5.75** | | |

- **Overload:** about 5 weeks with realistic times, and 0-1 week even at M1's pace. Without M7c: 9 vs 5.5 realistic.
- **What saves time:** cut M7c (−1.5), build only the pilot's drawers (about −1), Playful without frames (−0.25), and write the kits ahead (X/f) so no block waits.
- **The critical path:** M2.0 OK (10 Dec) → M2 by 18 Dec → M3 by 6 Jan → M4-M6 6-15 Jan → M7 by 20 Jan → rehearsal 21 Jan; the freeze (15 Jan) lands mid-M6.

## 4 · Merged change list

### (a) `_6.0` §4: the new table (replaces lines 109-121)
- Dates = one Unity lane at M1's pace; at realistic pace they overflow (3.1), hence the cut line.

| | What | Gate | When · device |
|---|---|---|---|
| **R** (now, no Unity) | Ethics approval (submitted this week); the museum's agreement, access and a **December date for spike 1**; privacy text; identity `pt.tilestories.app` and signing; **Web3Forms, Analytics and crash-service accounts** | Ethics approved by 20 Jan, or the fallback in §9 | now → 20 Jan |
| **P** (now, no Unity) | Museum photo and measurements → 1:1 prints → historian's sheet → texts EN/PT → **mascot model, rig and animation set** → alt text and captions → night layers → voices (Ryan · Duarte) → media; Immersal map backups | **Content-ready report 8 Jan** (the readiness report: places with card, guide script, alt text, credits) · **freeze 15 Jan** · voices + DeviceBuild 16-18 Jan | now → 18 Jan |
| **M0 · M0b · M0c** | Ground, moves, assemblies: done 30 Nov-1 Dec | — | done |
| **M1** Walking skeleton | Done 1 Dec (automatic gates). Device check open | Thu 3 Dec: frame time, tracking on zone 1, four formats, font scale | 3 Dec |
| **M2.0** Design system | Theme data (4 cells, 10 knobs, text steps, Reduced/Cut, tints, shadows, gradient, layers); one generated sheet with root classes + a per-wall override; Fredoka + Halo, UI icons by style, Playful frames (Q3), shadow and aurora sprites; 23 component views + the 7 card parts restyled (M1's views included); UiMotion Rise/Pop/Fade + exit Fade; ComponentGallery (4 looks); UiKitGuardTests | Prints vs the Lab kit in 4 looks × 4 formats; Lab → Unity parity test; developer OK | 2-10 Dec · Thu 10 Dec |
| **M2** Services + app shell | Profile cells, scope bar, v1 → v2 migration; media records and looks; effects; **Localization + UI words import + literal-text guard**; Terms, Texts check, export/import; consent + metrics port, crash service, log discipline; screens from the kit (Start, Hello, consent, Settings, You, Help, Explore, main AR screen, action bar); router (AppShell), AppBoot; saves; offline, system notices; packs in Services, Downloads, Wi-Fi; UI sounds, cues, mix, haptics, audio interruption; a11y (text size, Reduce Motion, Calm, locale, screen-reader labels); permission texts; Editor: visible rows, Find, open to level, wall picker, per-block drawer gate. **T:** scene once per fixture, test-suite review | Editor ≤ 16 ms at 300 places, one POI open; **FULL ≤ 50 min after T**; CORE ≤ 15 | 9-18 Dec · Thu 17 Dec |
| **M3** The wall | Faces (the U), sections, tiled copy, AR session states, On tap (≤ 5 buttons), Wall Life, edge pointers (≤ 2), markers' new rules (numbers, topic rank, condition badge, Through time, caption anchors, under the river), the strip, safe standing spots, tracking rows (3.1.2 AR), flat wall without AR, the wall's theme override; the Panorama's 3 zones (about 20 places + Paço); **readiness report** | Frame time and memory with Wall Life on the tablet; migration fixtures green | 21 Dec-6 Jan · Thu 7 Jan |
| **M4** Time views | Presence, day looks, night floor, loupe (P2), What changed, 1755 zoom, sounds | Phase A → B → device | 6-8 Jan · Thu 7 Jan |
| **M5** The guide | Tour, dock, balloon, teleprompter, ✦ menu (Q6), guidance; **mascot prefab, props, gestures**; Ask with the dev-build key (proxy after the pilot); tour-step registry for games | Voiced tour on the print | 8-13 Jan · Thu 14 Jan |
| **M6** Moments | Moments: shows, acts on Timeline, journeys, grid-reveal and wipe shaders; the story runner + Story block (shelf, weave and reels only if ahead) | Spike 2: acts + video + looks on the tablet | 13-15 Jan · Thu 14 Jan |
| **M7** Pilot slice | Feedback: study mode, SUS / UEQ-S, opinion, corrections, outbox; 3 games (find it, Guess the year, quiz rally) + question bank + 7.3 tour games; What next?, postcard + share; every block's metric events checked | Matrix rows for these; device; 20-min thermal run | 15-20 Jan · Thu 21 Jan |
| **M7c** Cuttable (only if ahead) | Routes (planner, state, My list, welcome) + search + speech; Geo light (Today's city, Go see it) | Phase A → B | February if not ahead |
| **M8** MVP pilot | The real sections + the museum's Tier D; study mode under ethics; content import, voices, DeviceBuild; perf gates; screen-reader smoke | Pilot | 21-24 Jan rehearsal → pilot |
| **M9** After the pilot | The proxy; M7c if cut; the remaining games and challenge; the album's rest; several phones; experiments; card Learn more, lenses, Stories here; Editor after-the-pilot nodes (0.3, 0.8, 1.6, 5.4, 5.6, 5.7, 7.0); non-pilot drawers; iOS, store, Before publishing; wall kits | — | February → |

### (b) Other `_6.0` sections
1. §1: "rank N" → levels; Services + consent, crash, DevLog, packs, network, a11y, router port; AppShell = router + screens; Feedback reads Services' consent/metrics; Card cues on Services' audio; Wall + AR states, pointers, spots. (C)
2. §2: name the registries (CardServices, BlockRegistry, tour-step registry, router port, component registry, marker layers, voice sets → Services' packs); `TileStories.Tests.Runtime`. (A, C)
3. Recipe (`_6.0:123-130`): 0 kit views only; 4 rows + undo/push family + validator rules; 4b schema change = version bump + migration + LivingRoom/Panorama re-saved + bake green; 4c metric events, words, saves; 8 tier times in the gate. (A, D)
4. §5: kits one block ahead; Lab round N+1 during Unity block N; never two heavy runs. (D)
5. §6: FULL measured per block; step T owned by M2. (D)
6. §7: IMGUI kept; M2 visible rows + Find + open to level, ≤ 16 ms with one POI open; `BuiltNowBlock` → `BuiltBlocks`. (C)
7. §8: tick done items (bundle id, keystore, batch build); packages: Localization M2, Timeline M6, Splines M7c. (D)
8. §9: cut line (Q1); ethics fallback; voices Ryan · Duarte only; sheets refreshed before each briefing; the M4-M7 order and why; crash service (Q7). (B, D)

### (c) `DOMAINS.md`
10. A **Milestone** column per (a): Services/AppShell M2, Wall M3, WallTime M4, Guide M5, Stories M6, Games/Album/Feedback M7, Routes/Find/Geo M7c, SharedPlay M9. (C)
11. A **Panorama** row (`Apps/Panorama`, wall, scaffold, kit `_6.5`); take `_6.5` off Wall's row. (C)
12. Lab globs as in C §5.1.4 (34 unowned, 9 double-owned files). (C)
13. Find's owner `find` (after the index change, item 15). (C)
14. Guide's Kit cell gains the mascot section; Stories, Games, Album and Feedback rows name their kits once written (f). (D)

### (d) `EditorIndex.json` proposals (the Architect owns it; new nodes are the developer's call)
15. Owners: 2.6 → `find` (a new legend key); 3.1.2 → `wall`, with the geo/scale rows → `map`; Learn more (3.3.6, 4.3) → `card`; 1.3 On tap rows → `wall`. (C)
16. Blocks: "M4-M7" → M4/M5/M6/M7/M7c per (a); 3.1.2's AR rows → M3; 0.1 wall picker → M2; 0.6 "Open to level · Find" → M2, plus a passive row "Only the visible rows draw"; the pilot's 6.2/3.1.6 kinds → M7, the others → after the pilot; Card 4.x → after the pilot except the restyle; 5.2 ×3 → M3/M4; 7.6 `guide:json` → LAB. (B, C)
17. Flip the 10 M2 rows to decided after the developer's OK; add parts `set:downloads`, `set:ambience`, `pol:packs`, `ml:offer`, `s1snd`, plus `pol:net` with a new row "Without a network". (B, C)
18. Rule fixes as in C §5.3.4-5 (Quiet hours, Component Overrides, 3.3.4 [I], 8.3 DEV, 0.1 Save help, 10 data keys, 9 `unity`). (C)
19. A new field `pilot: true` on the nodes the pilot content needs (it drives the drawer gate; X9). (D)
20. Developer's call: a new node **1.9 After the visit** (What next?, Capture and share, Album; 22 rows off 1.3). (C)

### (e) Lab finish rounds (in Unity order; fold small fixes in, no repair-only rounds)

| Round | Before | Items (size) | ~h |
|---|---|---|---|
| L0 | now | the running round: notices, pointers, On tap, test10x/10y (M, in flight) | — |
| L1 | M2.0 | shared enter/exit presets replacing ~31 local keyframes (L); focus-ring token + the Guide label's contrast (S); approval sheet for the 20 awaiting tokens, Fredoka, icons (S); prints of every component × 4 looks × states (M) | 4 |
| L2 | M2 | Mini player's place (S); the system vs content table (M); ids `classic` → `normal`, `length` → `depth` (S); **UI words exported as a string-table CSV with stable keys (S, new)**; `_4.12` refresh + a bulk OK page (S); the index flips (S, Architect); the wall picker row (S) | 3 |
| L3 | M3 | the 4 visible `later` rows (M); the 7 author-only rows → "build as written" (S); condition badge default (S); prints of standing spots and On tap (S); tree.js TODO sync + the NO EFFECT decision (S) | 3.5 |
| L4 | M4 | names DayAxis, TimeLoupeSettings (S); the quake scene's images (S); postmark, era filter, A day in 1700 → after the pilot (S) | 1.5 |
| L5 | M5 | ✦ groups (M); coach mark, portrait, seasonal looks, the tour end's questions → after the pilot (S); **the mascot asset list for P (S, new)** | 3 |
| L6 | M6 | prints of beat and stop editing (S); StoryWeaveRule names (S); a moment on a date; a panel's caption (M) | 3 |
| L7 | M7 | one WallQuestion (S); Guess the year in Explore › Games (S); games along a route → after the pilot (S); MedalRule/StampRule, stamp names (S); **the study-mode flow print with the consent wording (S, new)** | 2.5 |
| L8 | M7c (if kept) | names and minimap rows (M); written routes → backlog (S); the map component as static textures (M) | 3 |
| — | after the pilot | the big screen, hunt finds, the moment shared (B Round L) | — |

### (f) Kits to write, and when

| Kit | For | Write by | Notes |
|---|---|---|---|
| DS kit (`_6.13_Design_System_Kit`) | M2.0 | 4 Dec | the theme as JSON + the parity fixture; frame slice table; component → USS map; seeded from DS |
| M2 kit part 3: words importer | M2 | 8 Dec | words.js → string tables, keys, pseudo-locale test |
| `_6.9` update | M3 | 12 Dec | On-tap, pointer and standing-spot decisions; v2 → v3 migration fixtures |
| `_6.6` part 2: time views | M4 | 30 Dec | view-level port map (presence, day looks, night floor, loupe) |
| `_6.10` part 2: mascot | M5 | 2 Jan | prefab, sockets, gestures, props; asset spec for P |
| Stories/Moments kit | M6 | 2 Jan | written during M3 |
| Pilot-slice kit (Games 3 kinds + bank; Album postcard/share/What next?; Feedback study) | M7 | 7 Jan | written during M4-M5 |
| Routes/Find + Geo light kit | M7c | only if ahead | otherwise February |

## 5 · Questions for the developer (merged, ≤ 10)

1. **Cut line.** The MVP's "also in" (routes, search, story shelf/weave/reels) plus Today's city and the loupe; all of it needs ~10.5 weeks vs ~5.5. Options: (A) keep all; (B) those to February, moments kept; (C) B + Today's city and loupe "only if ahead". **Rec: C.**
2. **M4-M7 order** (what is surely in the pilot). Options: A's (map before moments); C's (games inside Routes); §9 priority Time → Guide → Moments → Pilot slice → cuttable. **Rec: priority.**
3. **Playful in the pilot** (the hand-drawn look: 34 9-slice frames, Fredoka, hard shadows). Options: (A) all in M2.0; (B) colours, outline, Round, hard shadow now, frames in February; (C) Premium only. **Rec: B** (~2-3 days saved). Presets, glass tint, 20 tokens as recommended.
4. **Editor scope until the pilot** (~120 node drawers to build). Options: all; only `pilot` nodes, the rest read-only JSON until February. **Rec: pilot nodes only**; NO EFFECT rows to the backlog.
5. **Approving post-sheet work** (standing spots, beat/stop editing, card ✦, Learn more: built, not approved; verdicts db unreachable). Options: bulk print page now; per domain at its briefing. **Rec: bulk now + re-shared verdicts page.**
6. **The ✦ menu** (up to 21 rows in Fun). Options: (A) one list; (B) groups Play ›, Through time ›, Watch ›; (C) top N. **Rec: B.**
7. **Crash service** (technical error reports). Options: local file; Sentry EU; Crashlytics. **Rec: Sentry EU behind the metrics consent**; accounts in R.
8. **Mini player's place; Playful icons.** **Rec: the guide Mini's slot; shared line icons for the pilot.**
9. **Map engine and 3D city** (only if M7c stays). **Rec: static textures; own LiDAR mesh after the pilot.**
10. **New node 1.9 After the visit** (What next?, Capture, Album: 22 rows off 1.3's 78). Options: now; after the pilot. **Rec: now**, before M7's drawers.
