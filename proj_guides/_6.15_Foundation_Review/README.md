# 6.15 · Foundation review: merged list and decisions

- Reviews (read-only): `A_plan.md` (the plan) · `B_structure.md` (the code's structure) · `C_editor.md` (the Editor's rows) · `D_lab_features.md` (Lab features vs the plan) · `E_guides.md` (older guides vs the plan) · `G_editor_hierarchy.md` (the Editor's target tree, migrations, dialogs) · `I_data_and_assets.md` (data tree, languages, the bake, `Assets/`) · `P_pilot_priorities.md` (what the thesis needs; superseded where its banner says) · `J_lab_readiness.md` (what each domain still needs in the Lab before its migration).
- Outputs: `_6.0_Unity_Implementation_Plan.md` (edited in place) · `F0_brief.md` (F0a, F0a2, F0a3, F0b) · `_5.2_Editor_Hierarchy.md` + the head of `_5.1_Editor_Tab.md` · `_4.2_TileStories_Lab/ROUND_L2d.md`, `ROUND_L3.md` · `H_guides_archive_plan.md`.
- **The Lab is the base:** each domain is confirmed in the Lab, then migrated whole to Unity; the Lab lane runs ahead.
- Unity lane to the user tests (25-31 Jan): T1's night FULL → F0a → F0a2 → F0a3 → T1b → F0b → M2 → M3 → M4 → M5 → M10 → M13 → readiness week (18-24 Jan). Capacity and where the line falls: plan §4.3.
- Lab lane: L2c → L2d (before F0b) → L2e → L3 → L3b → L4 → L5 → L10 → L13; each = confirm its domain (items from J) + its hand-off items.
- No Unity, beside: R, P, BT (backlog triage), AC (Assets clean-up, git only), kits.

## 1. Ranked list (what · source · where it went)

| # | What | Src | Went to |
|---|---|---|---|
| 1 | The plan still planned a museum (rows, spikes, checklist) | E 1, P §6 | plan R, P, PR, §4.3 spikes (1, 4 → the prints; 3 → PUB), §8, §9; the wall's shape = its Immersal map |
| 2 | The pilot build cannot feed the study (no sink, session id, reset) | A B1, P §5 | plan M2a "instruments first", §4.6 event list, PR |
| 3 | The user tests' line and dates | P §1, §5, A B2, S7-S8 | plan §4.1 (whole domains migrated from the Lab), §4.3 (capacity in whole blocks, the levers); PR 18-24 Jan; P §3-§4 superseded |
| 4 | A wall document has no end-to-end pattern | B S1 | F0a step 2 |
| 5 | Every drawer is a method of one 14 000-line class | B S2 | F0a step 3 |
| 6 | Unity cannot draw a row from the index; names and help retyped | C M1 | F0b steps 1-3; M2's rows: L2d step 8 |
| 7 | Visitor saves: no model, version or Forget; the Lab's Forget misses 12 keys + 2 stores | A B5, D G1 | plan §3 slice table; M2a; L2d step 7 |
| 8 | Modals stop tests, MCP calls and builds; guards cover one assembly | G Part 2 | F0a3 (new round); plan §1 guards, §6, §7; N4 → tab 9.6 in M2c |
| 9 | The Editor's tree: App tab overloaded, On tap and Find in the wrong tab, no Publish, no New wall | C §2, M4, M6; G Part 1 | `_5.2`; L2d steps 2, 6; plan §7; M2c (build) |
| 10 | Index `data` keys that are not the code's (22) + roots with no file | D G6, §2.1 | L2d step 5; plan §3 tree; every Lab round's standing line (§5) |
| 11 | The Lab → Unity card delta (9 kinds leave, controls, old nav) has no block | E 2, 3 | plan M12a (before M5b) + Card delta kit; P: no Panorama card uses a leaving kind; validator warning in M3 |
| 12 | Privacy rules the kits reversed (audience in events, Fun and consent, the camera line) | E 4 | plan §9 Privacy; `_6.8` part 5; L2e |
| 13 | The study and the thesis claim (instruments, sites, three walls, in-app SUS) | E 6, P §1, §6 | plan R (`_7.1` + thesis rewritten), PR, M13 (surveys in the app), M14a (Chafariz, February) |
| 14 | M5 under-named (30 of 55 rows) and too big; its rules outside the kit | D G3, E 7 | plan M5a / M5b / M5c; `_6.10` parts 2a, 2b; L5 |
| 15 | Mascot: no maker, date, budgets, credit; the 2D fallback no longer exists | A S8, E 12 | plan P (the Lab's 3D model migrates; upgraded asset: spec 12 Dec, delivery 6 Jan, check 14 Jan) |
| 16 | No arbiter for unprompted offers | D G4 | plan §2 `UnpromptedRule` + `UnpromptedRegistry` (Services, M2a: system notices first, offers yield); recipe 4e |
| 17 | Six upward reads with no registry | D G5, §3 | plan §2: Wall's ports (M3), the foot control slot (M2b), `HiddenAnswerRegistry` (M7), typed events; recipe 4g |
| 18 | Legacy marker device checks never ran; thresholds in raw pixels on a tablet | E 8, 9 | plan §4.3 "legacy marker walk" Thu 3 Dec; M3 (bands re-tuned, thresholds in pt) |
| 19 | Metrics: no events for tour, games, Find, time, dwell | D G12, P §5 | plan §4.6 the declared event list (M2a, M3, M4, M5a, later blocks) |
| 20 | Data tree: media by kind in `Resources`, three homes; no lowest-owner rule | I §1, §5 | plan §1, §3 (tree + six-line rule); M2a (media move, tested); M3 (map, symbols) |
| 21 | App files on the wall's model; one file with four owners; cues in two homes | I §2 | plan §3 (`Scope` on the family, one owner per file, `sound.json`, `find.json`); F0a2 step 4 |
| 22 | Visitor text in four shapes; interface words headed for a mixed table | I §3 | plan §3 Words (cells; own word files per domain); `WordCellsGuardTests` (F0a2); M2a, M3, M4 migrations |
| 23 | The bake: two steps, menus, stale folders ship, per-file ignores | I §4 | plan §3 (one step); F0a2 step 4; row AC (`.gitignore`) |
| 24 | `Assets/` leftovers (unused media, empty walls, template files, unpinned packages) | I §5 | plan row AC (git only; the list approved); `NoNewResourcesFolderTests` (F0a2); §8 |
| 25 | Two backlogs no plan file reads | E 5 | plan row BT → `_6.16_Backlog_Triage.md`; kits' §Backlog |
| 26 | Quarantined tests tied to work no row names | A S9, E 10 | plan T1b, M2b (27 card entries), M12a (4), §6 |
| 27 | Regions: no renderer; Splines arrives at M10 | E 11 | plan M3 (Wall's own mesh), `_6.9`, L3 item 6 |
| 28 | Routes' runner: the second level unnamed | D G7 | plan M10; L10 |
| 29 | Sound: no music, two ducking rules, sounds outside the cue list | D G8 | plan §2 the mix table; M2b; M5b (music bed); L2e |
| 30 | Live voice has no Unity path | D G9, E 17 | plan M5a: rendered clip › live Azure (text → Azure TTS → clip, cached) › captions; never the device's voice |
| 31 | Children and sensitive content: ages in code, flash cap unguarded | D G10, E 13 | plan R, M6 (frame, validator), M3 (look rule), §1, §8; L6 |
| 32 | Accessibility the Lab built, unnamed | D G11, E 22, 30 | plan §8 Accessibility; M2b, M3, M5b, M5c, M10, M12b |
| 33 | Licences, provenance, credits | E 12, 14, 34 | plan R (AI Act), M14b, §9 Privacy (the one blocking case), P (mascot credit) |
| 34 | You are here asked for the phone's location; the Lab decided never | D G2 | plan M9, §8 (no location permission) |
| 35 | Numbers and words that disagree with the Lab (12 recipes, album by Style, `pin`) | D G14 | plan M3, L2b, M11, L11, §9 |
| 36 | 148 console scenes as PlayMode flows would break FULL | D G15 | plan §6 (scenes = data; ~10 seam flows) |
| 37 | Second-level behaviours with no row (32) and features the Lab never designed (18) | D G16, G17 | plan §5: the standing line of every Lab round + L2e, L3, L4, L5, L8-L13 items |
| 38 | Card engine decisions (page opening, Animation sources, Swipe Deck) | D G13, E 33 | plan M12b, L12, §8 Packages |
| 39 | Reduce Motion in two homes; "Follow the phone" unbuilt | E 15, 16 | plan M2b |
| 40 | Undo and the rig; missing level; overlap; flakes; position lock; label size | E 18-24 | plan M3 |
| 41 | Videos at once; poll results; card device checks; 75 % live wall; tu / polite; guide tuning | E 25-31 | plan M2a, M13, M12b gate, M2b gate, P, PR |
| 42 | Small one-line items (E 32-48) | E C | plan M10, L12, M12b, P, L3, M15, M7, §8, R, M11, M2c, M14a, §9 "after M15" |
| 43 | Stale guides a builder could follow | E §3 | `H_guides_archive_plan.md` (for the Architect) |
| 44 | `BuiltBlocks` one stale string; `shown` typed and wrong | B S3, C M2 | F0a step 1; F0b steps 1, 5 |
| 45 | Central lists nobody is reminded of; five registry idioms; missing guards; no domain checklist | B S4-S5, §5, §6 | F0a2; `10` §1.4 text in `F0_brief.md` |
| 46 | App vs wall scope unsaid | C M7, G §1 | L2d step 1 (writes it), F0b step 4 (reads it, the chip) |
| 47 | Cues and sound: one list, two nodes; Performance scattered | C M5, G #4-#5 | L2d step 3 |
| 48 | NO EFFECT rows; wall names in framework rows; one block per row; nested item options; prose references | C M3, M8, §3, §5 | L2d step 4 |
| 49 | On tap: two models in four nodes | C M4, G #11 | L2d step 4 (index), L3 item 4 (Lab code) |
| 50 | Row families and one drawer each; recipes for dense nodes | C §6-§7, G §5, #29 | `_5.2` §5; plan §7 (which block builds each; recipes one at a time) |
| 51 | M2's kit covers pure rules only | A B4 | plan §5: `_6.8` parts 3-5 |
| 52 | Device tier at two levels; scene once per fixture twice; order errors; statuses ahead of proof; numbers that disagree | A S1-S3 | plan (first pass): Services' tier, T1b, M3-M5, status values |
| 53 | Orphans, packages, build profiles, Play's children rules, pack hosting, states and permissions per block, reserved fields | A S5-S6 | plan M2a, M2b, §3, §8, recipe 4d-4f, PUB |
| 54 | God files, statics in `Rules/`, `WallSession`; card-named ports | B W1-W7 | plan M3 "First"; M2 (metrics port, router) |

- Not applied, small: `DOMAINS.md` globs (A N1); the stale "M8 the pilot" line in `__Architect_Todo.md`; `_6.4` and `_7.1` rewrites (listed in H).
- Risks this pass adds, for the Architect: F0a3 uses F0's 0.2 week of slack; F0a2 gained step 4 (hand-off to M2a's first step if over budget), or the Architect gives its two items to the F0a builder at its plan gate; M2a now carries the media move and the card-text cells before the Panorama's content lands; L2d rewrites an index Unity reads live (its step 0 lists the Unity pins; structural writes under the heavy lock); tab 9 is built after the user tests except 9.2 (the readiness report, M3); the plan's names moved (`OfferPaceRule` → `UnpromptedRule`; pilot cut → confirm round): `_6.10_Guide_Kit`, `ROUND_L3.md`, `F0_brief.md` and `D` still carry the old words.

## 2. Decisions for the developer (plain words)

**Open**
1. **Where the user tests' line falls.** Migrating the seven blocks whole (foundations, services, wall, time travel, guide, circuits + search, feedback) costs about 7.5 weeks at the careful pace; there are about 5.2 before the readiness week. At the pace of the first Unity blocks it costs 4.25 and fits. So either every block is shortened (kits and Lab confirmations ready before each block, lighter models for the mechanical parts), or some whole block lands after the tests. As ordered, circuits + search and the in-app surveys are the ones that land after; the order can change so that the tour's second level and the guide's tips land after instead. Plan §4.3 has the table and the levers. *Your call; no recommendation hidden in the plan.*
2. **The list Unity uses to pack the voice clips.** The clips stay out of git, but that list is in git and points at files another computer lacks. *Recommended:* generate the list at build time too.
3. **How a session's file leaves the tablet without a cable.** *Recommended:* an "Export sessions" button in the hidden developer panel that opens Android's share sheet (Quick Share, Drive, email), one zip per day.
4. **Today's view with maps and the 1755 scene as acts.** In the Lab they feel part of time travel; in the plan they are two other blocks (Today's city, Moments), one week each, after the tests. *Recommended:* leave them after, unless question 1 frees room.

**Proposed, waiting for your word**
5. **How the guide speaks Portuguese:** informal "tu", warm and natural, for both audiences. Needed before the tour script freezes on 5 Jan.

**Running on the reviews' recommendation** (nothing to answer unless you disagree)
- Each folder under `Apps/` is its own app until the wall-choice block (LivingRoom keeps stable settings for tests, Panorama holds the real app).
- The "missing translations" list is read-only on the Publish tab; each line opens the owner's row.
- Media folders by owner, not by type; draft or approved is a field.
- A cameo speaks in the set's voice (Ryan · Duarte only).
- The album is shown by Style, as the Lab does.
- The Publish tab is built after the tests, except its Content page.
- No "what other visitors chose", no social features.
- The study's local file may hold the chosen audience and depth, under the study's consent; nothing remote carries them outside a study.
- The mural is not planned: LivingRoom, Panorama and the Chafariz are the three walls.

**Settled (no longer open):**
- The Lab is the base: confirm each domain there, then migrate it whole. No part-versions.
- No museum; the printed wall is the final wall; its map comes from Immersal.
- User tests at the end of January 2027 on your Android tablet; phone + tablet, portrait + landscape; Portuguese and English.
- Azure voices (Ryan · Duarte) always, also live for Ask's answers; never the device's voice.
- Ask is in the tests, with Claude; the keys built into the tablet's build for now; the proxy in February.
- Children-ready: guardian consent, child assent, ages; no feature off by default.
- In the tests' line: services whole (offline, weak Wi-Fi, packs), the wall, time travel, the guide, circuits + search and filter, feedback.
- SUS, UEQ-S and the other surveys are in the app, right after the visit, automatic; each answer saved as it is given; exported wirelessly.
- The adaptation on/off switch is built and recorded in the session file; its use is decided later.
- The app's own words: our word files per domain, not Unity Localization.
- The Assets clean-up list is approved (31 MB unused folder to `SourceMedia`, empty app folders deleted, `TileStories.slnx` untracked).
- One manager for everything unprompted: system notices first, offers yield.
- On tap panels may float in front of the wall as separate pieces at different depths; the guide may speak inside them (a Lab design round first).
- "You are here" uses the wall's own georeferenced place; no GPS, no location ask.
- The mascot is already 3D in the Lab. The second wall (Chafariz) in February, before the March hand-in; the framework claim stands.
- All media installed in the app; remote hosting + publication in late February.
- The Editor's target tree, recipes one at a time, the dialogs policy, effects adapting to the device at runtime.
