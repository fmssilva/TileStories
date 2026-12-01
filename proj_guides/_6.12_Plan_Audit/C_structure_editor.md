# C · Structure and Editor tab audit (2026-12-01, read-only)

Sources: the brief's list + asmdefs on disk. Index v0: 9 tabs, 74 nodes, 168 parts, 515 rows. Lab `tree.js`: 8 tabs, 56 nodes.

## 0. Verdict
- **Levels: sound.** The 17 levels in `AssemblyLevelTests` = DOMAINS = `10-structure` §2. All 18 asmdefs on disk reference only lower levels. DevTools is define-constrained.
- **Ownership: 7 overlaps, 6 planned upward needs with no named registry, 34 Lab files with no owner, 9 with two.** Plan §1 uses old "ranks" that disagree with the levels.
- **Index: complete for the closed Lab.** Missing: 6 parts of the M2 Lab round. Also 9 owner or block mistakes, 1.3 too long (78 rows), "M4-M7" on 62 parts.
- **Shell: M1 is sound.** It needs a per-block gate. The 300-place repaint (46 ms against a budget of about 16 ms) is fixed in M2, but only the to-do says so.

## 1. Domains

| Domain | Folder | Level | Owner key | Status | Milestone (§4) | Flag |
|---|---|---|---|---|---|---|
| Services (+LookKit 0, Ui 2) | Framework/Services | 0-2 | services | built | M0b-M1; **M2** | holds consent in code; plan gives it to Feedback |
| Wall (+Data 3) | Framework/Wall | 3-4 | wall | built | **M3** | the index gives On tap and tracking to other owners |
| WallTime | Framework/WallTime | 5 | time | built | M1 chip; M4-M7 | its glob catches `time-games.*` |
| Geo | Framework/Geo | 6 | map | planned | M4-M7 filler | owns 3.1.2 Tracking (wrong) |
| Find | Framework/Find | 7 | node:2.6 | built | M4-M7 (search) | **2.6 is owner `routes` in the index** |
| Card | Framework/Card | 8 | card | built | M1 chip; filler | second audio service; second token sheet |
| Guide | Framework/Guide | 9 | guide | built (M1) | M4-M7 | `10-structure` §2 still says planned; owns a second packs loader |
| Stories | Framework/Stories | 10 | stories | planned | M4-M7 | — |
| Routes | Framework/Routes | 11 | routes | planned | M4-M7 | claims 2.6 |
| Games | Framework/Games | 12 | play | planned | **M9+** | **§9 needs 2-3 games in the pilot (M8)** |
| Album | Framework/Album | 13 | album | planned | **M9+** | **§9 needs the postcard and share in the pilot** |
| Feedback | Framework/Feedback | 14 | feedback | planned | filler; index 1.7 = M2 | consent and metrics are pilot Priority 1 |
| SharedPlay | Framework/SharedPlay | 14 | phones | planned | M9+ | — |
| AppShell | Framework/AppShell | 15 | screens | built | **M2** | router also in plan §1's Services/Ui |
| PoiEditor | Framework/PoiEditor | above | editor | built | M1; every block | holds the card and wall drawers (§4) |
| DevTools | Framework/DevTools | above | node:0.7 | built | — | 0.7 is owner `editor` (minor) |
| TestKit | Framework/TestKit | above | — | built | — | — |
| LivingRoom | Apps/LivingRoom | wall | — | built | M1 | — |
| **Panorama** | Apps/Panorama | wall | — | scaffold | M3 (22 m) | **missing from DOMAINS** (kit `_6.5` sits on Wall's row) |

### 1.1 No folder or level
- Every domain has both; only **Panorama** has no row.
- Plan §1 says "rank 2" for Wall (level 4) and "rank 13" for AppShell (level 15).
- Plan §2 says `TileStories.Tests`; the assembly's name is `TileStories.Tests.Runtime`.

### 1.2 Order breaks (planned needs pointing up)

| Need | Up | Where | Registry |
|---|---|---|---|
| Tour from the card; the guide button | Card 8 → Guide 9 | 7.2 `s7auto`; 4.3 row owned by `guide` | none named (CardServices?) |
| The card's Stories section | Card 8 → Stories 10 | 3.3.6 `pl:stories`; 1.3 switch | BlockRegistry (implied) |
| Learn more | Card 8 → Feedback 14 | 3.3.6, 4.3 (owner `feedback`) | none; **likely a wrong owner** |
| Quiz on the tour, game words | Guide 9 → Games 12 | 7.3 `gd:g:ontour`, `s7coach`; 3.3.7 rows owned by `play` | **none** |
| The tour's end → What next? | Guide 9 → Album 13 / AppShell 15 | 1.3 `ap:whatnext` | none (a router port) |
| The kit's Map component | Services.Ui 2 → Geo 6 | 1.2 "Components › Map" | none (a component registry) |

### 1.3 Lab code outside the domains (`lab_src/src`, 397 files)
- **34 with no owner:**
  - `media/*` (11, the Library 5.x) and `audiences/audiences.*` (2): Services;
  - 10 `world/*` files: Guide (Ask, guide button, leash, look away, step on the wall, captions, pointing);
  - 4 `world/*` files: Wall (camera, world, stage, under the river);
  - 3 scene files: DevTools;
  - 2 `screen/*` files: AppShell;
  - `page/*` (2): the Lab only.
- **9 with two owners:**
  - `agent/scenes.*`: Guide and DevTools;
  - `phone/feedback.js`: AppShell and Feedback;
  - `phone/preview-tools.js`: AppShell and DevTools;
  - `phone/shared-play.*`, `session-plan.js`: AppShell and SharedPlay;
  - `world/time-games.*`: WallTime and Games.
- **No Lab domain is missing from the plan:** media = Services + `Services/Editor/Media`.

### 1.4 Overlaps (two owners of one thing)
1. **Search and filters (2.6):** Find vs `routes`.
2. **Router:** Services/Ui (plan §1) vs AppShell (glob `router.js`).
3. **Consent and metrics:** Services (`Rules/Consent`, the `Metrics/` port) vs Feedback (plan §1).
4. **Audio:** `Services/Runtime/Audio` vs `Card/Runtime/Audio` ("the card audio service").
5. **Packs:** Services (Lab `services/packs.js`) vs Guide (`VoicePackLoader`, the only Addressables user; Services has no Addressables reference).
6. **Tracking:** Wall (plan, `Wall/Runtime/Tracking`) vs index 3.1.2 owner `map`.
7. **On tap:** Wall (plan, glob `on-tap.*`) vs index 1.3 `tap:looks` (owner `screens`).

## 2. Cross-cutting owners

| Concern | Code today | Planned owner | Index home | Verdict |
|---|---|---|---|---|
| Theme | Services.Ui/Theme | Services, M2 step 0 | 1.2 `ap:look`; 3.1.1 | ok |
| Tokens | `Theme.default.uss` + `CardTokens.uss` | Services | 1.2 (DEV) | 2 sheets: Card's must read only theme roles |
| Component kit | Services.Ui/Shared + LookKit | Services, M2 step 0 | 1.2 `ap:comp` | ok; Map needs a registry |
| Motion | — | Services, M2 | 1.2 `ap:depth`; 4.4 | planned; no folder named |
| Effects | LookKit (UI only) | Services, M2 | 2.4; 4.4 | planned; engine folder not named |
| Words | Services/Words | Services + Localization, M2 | 8.x; in place | ok |
| Audio | Services/Audio + Card/Audio | Services, M2 | 1.4, 1.5 `s1c`, 4.1 | **overlap** |
| Haptics | — | Services, M2 | 1.4 `s4h` | planned; no folder named |
| Offline | Services/Web (URLs only) | Services, M2 | 1.5 `pol:net` (new) | **no folder planned** |
| Packs | Guide/Voice | not named | 5.5; 1.5 `pol:packs`; `ml:offer` | **no owner; overlap** |
| Consent | Services/Rules/Consent | Feedback (plan) | 1.7 | **overlap** |
| Metrics | Services/Metrics (port) | Feedback (plan) | 1.7 | split: the port in Services, the study in Feedback |
| Crash | Services/Diagnostics | Services; service chosen in M2 | — | ok; not in DOMAINS or plan §1 |
| Logs | Services/Logging (DevLog) | Services; guard in M2 | 0.7 | ok; not in plan §1 |
| Accessibility | Services.Ui/Shared helpers; Plugins | not named | 0.2 preview; 8.1 alt text | **no named owner** |
| Router and screens | AppShell | Services/Ui vs AppShell | 1.3 | **overlap** |
| Onboarding | AppShell | AppShell, M2 | 1.3 `ap:onb`, `s8onb`, `gd:g:pages` | ok |
| Settings | AppShell | AppShell, M2 | 1.3; each switch on its owner's node | ok |

## 3. Editor tab

### 3.1 Tabs: rows per node (/L later, /U Unity-only), block (post = after the pilot)

| Tab | Rows / later | Nodes |
|---|---|---|
| 0 Editor tools | 43 / 3 | 0.1 3/1L/1U M1 · 0.2 12 M2 · 0.3 1/1L post · 0.4 10 LAB · 0.5 4/4U M1 · 0.6 6 M1 · 0.7 6/6U M1 DEV · 0.8 1/1L post LAB |
| 1 App | **132** / 17 | 1.1 11 M2 · 1.2 14/3L M2 · **1.3 78/4L M2** · 1.4 5/3L M2 · 1.5 7/3L/1U M2 · 1.6 3/3L post · 1.7 9 M2 · 1.8 5/1L M9+ |
| 2 Marker Config | 30 / 7 | 2.1 2/1L · 2.2 3/1U · 2.3 4/1L/1U · 2.4 7/2L/1U · 2.5 4/4U (M3) · 2.6 10/3L/1U M4-7 |
| 3 Places | 103 / 16 | 3.1.1 7/5L M3 · 3.1.2 10/2U M4-7 · 3.1.3 5 M3 · 3.1.4 9 M4-7 · 3.1.5 8 M3 · 3.1.6 3 M9+ · 3.2 6/2L M3 · 3.3.1 12/3L M3 · 3.3.2 4/2U M3 · 3.3.3 4/1L/1U M3 · 3.3.4 3/1L M4-7 · 3.3.5 4 M3 · 3.3.6 17/3L M4-7 · 3.3.7 11/1L M4-7 |
| 4 Detail Card | 41 / 3 | 4.1 6/1L · 4.2 4 · 4.3 11/1L · 4.4 5 · 4.5 3/1L/1U · 4.6 8 · 4.7 2 (M4-7) · 4.8 2 LAB |
| 5 Library | 33 / 12 | 5.1 7/2L M2 · 5.2 11/3L M2 · 5.3 1/1U M2 · 5.4 2/2L post · 5.5 2/1L M2 · 5.6 3/3L post · 5.7 7/1L post |
| 6 Experiences | 47 / 11 | 6.0 6 · 6.1 14/4L · 6.3 8/2L · 6.4 6/1L (M4-7) · 6.2 13/4L M9+ |
| 7 Guide | 76 / 6 | 7.0 3/3L post · 7.1.1-7.1.6 32/2L · 7.2 13 · 7.3 7 · 7.4 9/1L · 7.5 8/1U (M4-7) · 7.6 4 LAB |
| 8 Languages & Terms | 10 / 1 | 8.1 3/1L · 8.2 4 · 8.3 3 (M2) |

- **Total:** 515 rows: 411 decided, 28 Unity-only, 76 later.
- **Parts by block:** M1 4 · M2 46 · M3 33 · M4-7 62 · M9+ 4 · post 11 · LAB 7 · none 1.
- **Lab TODO lines:** 100 at export (83 → rows, 17 → retired); 92 remain in `tree.js`.

### 3.2 Lab ↔ index
- **Lab parts with no index part (6, all from the M2 Lab round):** `set:downloads`, `set:ambience` (1.3), `pol:net`, `pol:packs` (1.5), `ml:offer` (5.5), `s1snd` (4.1).
  - Four exist only as `later` M2 rows on another part: `ap:set`, `pol:fx`, `ml:packs`, `s1`.
  - **"Without a network" (`pol:net`) has no row.**
- **Lab foldouts with no id in the index (3):** `n:onb`, `n:setyou` (1.3 groups) and `s7tour` (old id of `s7dock`).
- **Index nodes with no Lab rows (8, all later or Unity-only):** 0.3, 0.7, 0.8, 1.6, 5.3, 5.4, 5.6, 7.0.
- **Index parts with no Lab source (3):** `ap:cues`, `tpl:blocks`, `tpl:pages`.
- **9 rows wait for later → decided** (`__Architect_Todo`).

### 3.3 Rule breaks (rules 1-7)

| Rule | Where | Issue |
|---|---|---|
| 1 lowest owner | 2.6 | owner `routes`; search is Find's |
| 1 | 3.1.2 Tracking | owner `map`; 3 of its rows already say `wall` |
| 1 | 3.3.6 Learn more; 4.3 learn_more | owner `feedback`; these are the card's links |
| 1 | 1.3 On tap | owner `screens`; plan §1 says Wall |
| 2/3 no override | 3.3.6 The blocks | "Component Overrides": a place edits a look's values instead of picking a named look |
| 3 wording | 3.1.1 "Quieter overrides" | a wall value capped by 1.5, but the name reads like an override |
| 4 a view stores nothing | 3.3.4 Media [V] | "+ Make media" and "Add · Move up" write |
| 4 | 8.3 Texts check [V] | "Export · import" writes (mark it as a tool) |
| 5 data key | 10 decided rows | 1.3 The settings panel, 1.3 Moments, 3.3.5 Plays · Make media, 4.4 Look assets, 5.7 ×4, 6.1 The interest routes, 8.3 Filters |
| 5 Unity counterpart | 9 nodes | 0.3, 0.8, 3.3, 4.7, 5.5, 5.6, 5.7, 7.0, 7.1.3 |
| status vs block | 5.7 | decided, but after the pilot |
| status vs block | 0.1 The wall picker | later M1; M1 is done and the picker was not built |
| status vs block | 7.6 `guide:json` | in a LAB node, but not LAB |
| stale help | 0.1 Save | "Copy to StreamingAssets" (now the bake) |

- **Duplicates: none.** No part sits on 2 nodes. Same-named rows are different things (Sound 1.5/4.1; In the world 4.3/7.2; Stories 1.3/6.0/7.2; 0.2 Editor state vs 1.1 definitions).
- **Summary tables: none left** (lenses and views retired).

### 3.4 Length and grouping
- **1.3 Screens is too long:** 78 rows (15 % of all), 18 parts, 12 groups, 5 owners. Album alone has 3 groups and 22 rows.
- **App tab:** 132 rows (26 %).
- **"M4-M7" on 62 parts (37 %)** is too coarse for a builder brief. Card's 4.x are marked M4-M7, although "the card stays as it is".
- **3.1.2 Tracking (M4-7)** mixes Wall's AR rows (needed in M3) with Geo's georeference rows.

## 4. The Editor shell in Unity

**What M1 covers (`Shell/`, 410 lines):**
- `EditorIndex.cs` reads the JSON through JsonTree.
- `EditorPartRegistry`:
  - finds drawers through TypeCache, as delegates;
  - requires a drawer for every Unity-only part and every part of a block-M1 node (no LAB parts, no Unity-tool nodes);
  - checks for missing drawers, unknown ids and broken `to` links.
- `Outline.cs` draws the tab bar, the first line, the nodes and parts; later parts are dimmed, LAB parts skipped.

**The 22 drawers:** `tools:nav/editing/chrome`; `g:0`, `g:2`, `g:6`-`g:10`, `cat:table`, `cond:table`, `mk:looks`; `places:pois` (list); `s1`, `s2`, `s3` (+`tpl:blocks`), `s5`; `lib:stock`, `w2`, `w3`, `wall:time`. They draw 22 of 168 parts.
- **21 of the 22 live in `PoiEditor/Editor`.** Only `wall:time` is in its domain (`WallTime/Editor`). `10-structure` §1.4 says a domain's rows go in its own `Editor/`.

| Block | Parts / drawn | Must add |
|---|---|---|
| M2 | 46 / 3 | 43 drawers: 0.2 `tools:scope`; 1.1-1.5, 1.7; 5.1, 5.2, 5.5; 8.1<br>the 6 new Lab parts<br>the scope bar, `ProfileValues`, `ScopeDimensions` and the cell migration<br>the 300-place fix<br>the per-block gate |
| M3 | 33 / 9 | 24 drawers (2.2-2.4, 3.1.1, 3.1.3, 3.1.5, 3.2, 3.3.1-3.3.3, 3.3.5)<br>the `places:wall` and `places:zones` lists (`ItemCountOf` knows only `places:pois`)<br>the wall drawers move to `Wall/Editor` |
| M4-M7 | 62 / 7 | 55 drawers<br>the `exp:routes`, `exp:moments` and `exp:stories` lists<br>hand-offs to Timeline (3.1.5, 6.3), Splines (3.2, 6.1), Animation (4.4) and Prefab Mode (7.1.1)<br>the card drawers move to `Card/Editor` |
| M9+ | 4 / 0 | `exp:game`, `exp:challenge`, `exp:sharedplay`, `wall:questions`<br>the `exp:games` list |
| post | 11 / 0 | 0.3, 1.6, 5.4, 5.6, 5.7 (6), 7.0 |

- **The gate gap:** `BuiltNowBlock = "M1"` is one constant, so finished blocks' parts stop being required after M2.

**The 300-place fix:**
- **Measured** (`TestEvidence/Editor/shell_300_places.txt`), per repaint:

  | Tab | 26 places | 300 places |
  |---|---|---|
  | Places | 8.2 ms | 46.1 ms |
  | Marker Config | 6.8 ms | 6.7 ms |

- The budget is about 16 ms.
- **Decided (diary, 1 Dec):** keep IMGUI. M2 draws only the visible POI rows, plus 0.6 "Open to level · Find".
- **Only in `__Architect_Todo`:** not in plan §4/§7, EDITOR_INDEX §5.8 or 0.6's block (M1).
- **The test only reports:** no assert, and no case with one POI open.

## 5. Proposed fixes (proposals only)

### 5.1 `DOMAINS.md`
1. Add a **Milestone** column with §1's values. Split M4-M7 as in 5.2.4.
2. New row: `| Panorama | Apps/Panorama | wall | scaffold | - | - | _6.5_Panorama_Dev_Wall | - | - | - |`. Remove `_6.5` from Wall.
3. Find's Editor owners: `find` (after 5.3.2).
4. Lab globs:
   - **Services:** add `src/media/*; src/audiences/audiences.*`.
   - **Wall:** add `src/world/camera.js; src/world/world.js; src/world/world-stage.js; src/world/under-river.js`.
   - **Guide:** `src/agent/*` → `src/agent/agent.*; src/agent/tools.js; src/agent/console.js`. Add `src/world/ask-plan.js; src/world/camera-ask.*; src/world/guide-button.*; src/world/balloon-leash.js; src/world/look-away.js; src/world/step-onwall.js; src/world/caption-anchors.js; src/world/pointing.js`.
   - **DevTools:** add `src/agent/scenes.*; src/world/matrix-scenes.js; src/world/play-scenes.js; src/world/ontap-scenes.js`.
   - **AppShell:** `src/phone/*` → `src/phone/shell.js; src/phone/sheet.*; src/phone/grabber.*; src/phone/settings.js; src/phone/redraw.js; src/screen/device.js; src/screen/screen.css`. `lab-*` and `preview-bar.js` stay Lab only.
   - **WallTime:** list the `time-*` files except `time-games.*` and `time-play-plan.js`; those go to Games (verify `time-play-plan.js` first).

### 5.2 `_6.0_Unity_Implementation_Plan.md`
1. §1: replace "rank N" with the levels (Services 0-2 … AppShell 15).
2. §1 lines:
   - **Services:** add consent rules, crash reports, DevLog, packs and network (offline), accessibility helpers, the router port.
   - **Services/Ui:** "router" → "the router port".
   - **AppShell:** "the router and every screen".
   - **Feedback:** "study mode, questionnaires, corrections, opinion, experiments, outbox; reads Services' consent and metrics port".
   - **Card:** "card cues on Services' audio".
   - **Wall:** add "the AR session states".
3. §2: name the registry for each up-need in §1.2:
   - Card → Guide: CardServices;
   - Card → Stories: BlockRegistry;
   - Guide → Games: a tour-step registry owned by Guide;
   - any domain → screens: the router port;
   - Services.Ui → Geo: a component registry;
   - Wall → Stories: marker layers.
   - Packs (Addressables) go to Services, and Guide registers its voice sets.
   - Name: `TileStories.Tests` → `TileStories.Tests.Runtime`.
4. §4:
   - M4-M7 → **M4 Time · M5 Guide + Ask · M6 Stories · M7 Routes + Find + the pilot's games (3 kinds) + postcard and share**. This resolves the conflict with §9.
   - The M2 row gets: consent + metrics (Feedback's pilot core), the Editor's 300-place fix, the per-block drawer gate.
5. §7: "IMGUI kept (M1: 46 ms at 300 places). M2 draws only the visible rows, plus Find and open to level. Gate: ≤ 16 ms at 300 places with one POI open."

### 5.3 `EditorIndex.json` (then `render_index.py`)
1. **M2 parts and rows:**
   - add `set:downloads` and `set:ambience` (1.3), `pol:packs` (1.5), `ml:offer` (5.5), `s1snd` (4.1), each on its existing row;
   - add `pol:net` with a **new row** "Without a network" (owner services);
   - add `n:onb`, `n:setyou` and `s7tour` to the `lab` lists of `ap:onb`, `ap:set` and `s7dock`;
   - after the developer's OK, flip the 9 to-do rows to decided.
2. **Owners:**
   - add `find` to the legend; 2.6 → `find`;
   - 3.1.2 → `wall`, with the `wall:geo` and `wall:scale` rows → `map`;
   - Learn more (3.3.6, 4.3) → `card`;
   - 1.3 On tap rows → `wall`.
3. **Blocks:**
   - "M4-M7" → one letter each (5.2.4);
   - 3.1.2's Wall rows → M3;
   - 0.1 The wall picker → M2;
   - 0.6 "Open to level · Find" → M2, plus a passive row "Only the visible rows draw" (`places:pois`);
   - 6.2 and 3.1.6, the pilot's kinds → M7;
   - 5.7 → `later` (or M2 if the pilot's content needs it);
   - 7.6 `guide:json` → LAB.
4. **Rule fixes:**
   - "Quieter overrides" → "Quiet hours (quieter than 1.5)";
   - "Component Overrides" → pick a named look, or record it as the developer's exception;
   - 3.3.4 → role [I] with "Make in 5.1 ›";
   - 8.3 "Export · import" → flag DEV;
   - 0.1 Save help → "Save writes each changed document; the build bakes the runtime copy."
5. Add data keys to the 10 rows and `unity` to the 9 nodes in §3.3.
6. **The developer's decision:** a new node **1.9 After the visit** (What next?, Capture and share, Album; owner album; 22 rows). 1.3 keeps 56.

### 5.4 Other docs
- **`10-structure` §2:** Guide becomes `L9 Guide → Wall, Data, Services, Services.Ui (+ Addressables)`.
- **`_6.1` README:** rewrite "The Lab and its tests".
- **`_5.1_Editor_Tab.md`:** 14 `config.json` mentions and the old tab headings (§4.3 Global Scene, §4.4 Specific Marker) need updating.
- **`EditorPartRegistry`:** `BuiltNowBlock` → `BuiltBlocks = {"M1", …}`, grown per merged block.
- **`TheShell_300Places_MsPerRepaint`:** assert ≤ 16 ms after the M2 fix.
