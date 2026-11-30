# The POI Editor's hierarchy before Unity: an audit of EDITOR_INDEX.md (v2.38.0)

Read only, 2026-11-30. Sources:
- `lab_src/EDITOR_INDEX.md` (2795 lines) and `lab_src/src/editor/tree.js` (229 lines), plus every `edPart(...)` in `src/`.
- `_4.11_Unity_Plan_Input.md` §8 and §8.13, `_4.12_Decision_Sheets.md` (each domain's "As linhas do Editor"), and `_4.2_Lab_Merge_Plan.md` items 200-230.
- `.clinerules/00-process.md` and `30-ui-content.md`, and `_5.1_Editor_Tab.md`.
- The Unity window under `TileStories/Assets/Framework/Editor/POIEditor/` (107 .cs files). A subagent mapped it and I spot-checked its key claims.
- The Lab's self-test outputs `lab_src/selftest_*.json` (Nov 30), used for the control counts.

## Verdict

**The tree's shape (8 tabs, domain-centred, lowest owner) is still right.** The rounds added rows inside existing nodes, not new domains, and nothing in them argues for a different tab list.

**The index as a document is no longer a reliable map.** Four problems:
1. **Two sources of truth.** The real tree is spread over 900 lines of version notes (lines 1-900, v2.3 → v2.38). The §4 tables, which are supposed to be the tree, were mostly not updated after about v2.21.
   - Most of the decided Time, Map, Stories, Play, album and several-phones rows exist only in those notes.
   - Later additions were pasted into the §4 "From" column ("**P10.7t:** …").
2. **§1.4 "Profile values" and §5.8 (Unity) describe the superseded v2.2 model.** That model has an "All" base, ↺, Use for all, the toast, Check, and Theme/Family/Explorer names. The Lab now stores one cell per option combination (`core/scope.js`) and has no base and no ↺. This is the part Unity will build first, so it matters most.
3. **Some nodes have outgrown one level.** These are 3.1 The wall and 7.1 The mascot. A few things now live in two places or under the wrong owner:
   - What next?
   - Guess the year and the quiz on the tour
   - Shared play
   - Azu's offers
   - "feedback" (three meanings)
   - Unity's Badge and Outline sections drawn beside the condition scale.
4. **The Unity side of the index is not ready.** Today Unity has one IMGUI window with 3 hand-written tabs. `_5.1` describes only that window. Nothing yet says how Unity draws the 8-tab tree, although `00-process.md` says `_5.1` does.

What is needed before Unity starts is one rewrite of the index as "version 0", not a redesign: §4 becomes the current tree, the notes go to git, and §1.4 and §5.8 are rewritten. On top of that, about 25 index changes (§6) and 10 developer decisions (§8).

---

## 1 · How the index is built today (the shape problem)

| Part | Lines | State |
|---|---|---|
| Version notes v2.3 → v2.38 | 1-900 | A log. It is against `00-process.md` "Every guide is version 0, never a log", and it is the only place most rows since v2.22 are recorded. |
| §0 Tree at a glance, §0.1 outline rules, §0.2 first lines | 903-966 | Mostly right. Stale in three places: it lists **3.3.9 Audiences and times** (removed in v2.3.14), it omits **6.4 Stories**, and it says "Capture and share (planned)" (built in v2.21). |
| §1 Ownership rule, E1-E8, §1.4 overrides and **Profile values** | 968-1212 | The rule holds. The §1.4 Profile values table and the "what each field may vary by" table are the v2.2 model (All, ↺, Use for all, toast, Check, Conflict, Theme/Family/Quick). §4.0 itself says the opposite ("no All, no base", "a ↺ per field (none)"). |
| §2-§3 Model, glossary, decision tree | 1214-1611 | Useful. Not re-audited here. |
| **§4 The index (the tree)** | 1612-1741 | **Stale since about v2.21.** Later rows were added to the **From** column, not to Owns. See gap table A. |
| §5-§10 Inventory, audits, decisions D1-D31, verification | 1744-2795 | History from 2026-11-17. It is still read in full every round by rule ("Two maps before every plan"). |

A quick check of 60 decided row names against the §4 tables (lines 1612-1741) found 0 hits for each of these:
- "wall's time", "time loupe", "Caption anchors", "Under the river", "Today's city", "Pick on the map";
- "Numbers on the places", "month's challenge", "Shared play", "Journey", "Map layer looks", "show_today", "set_time";
- "Props", "cameo", "Go see it", "postcard as a story", "short clip", "bell", "beds", "Lost in", "Then picture";
- "Go to a time", "Home after a pause", "Where today", "Today Map", "Myth or fact", "Drape", "Chalk", "Two stops", "Its life line", "Depicts".

All of them exist in the version notes and in the Lab.

---

## 2 · Gap tables

### A · Decided rows that are missing from §4 (recorded only in the version notes or the "From" column)
Sources: the notes v2.22-v2.38, `_4.11` §8 and §8.13, the decision sheets. "Lab part" is the `edPart` or foldout that draws them.

| Node | Decided rows missing from §4 "Owns" | Lab part |
|---|---|---|
| 1.3 Screens | **Capture and share** is built, but §4 says "planned". Missing:<br>- the visit card's rows: To see in the city, Your stories;<br>- **The postcard as a story**; **A short clip**;<br>- Explore › **Stories** (On · Off, Where it sits, The shelf now) and the **Moments** section;<br>- **What next? › Go see it**;<br>- the visitor's Settings › **Maps app**.<br>The wall's welcome appears only in "From". | `ap:capture`, `ap:capstory`, `ap:clip`, `ap:explore`, `ap:main` |
| 2.3 Labels and tags | **Numbers on the places** (`D.wall.labelNumbers`); the tag's **Playing** state is in "From" only | `lb:numbers`, `tag:playing` |
| 2.4 Markers | **Through time** (Before it was built, Once it is gone, Its year by the name) | `mk:time` |
| 2.6 Select, Filter & Search | Wall mini-map › **Today's city** (A second view · Off); **Markers by the visit's topic**; Era filter (proposed, data only) | `g:10`, `mk:rank` |
| 3.1 The wall | **The wall's time**: axes, Automatic proposals, stops, Highlights and their zoom stops (picture, hour, life), **The day** (Opens, Closes, Offer it at the real hour, each stop's Its look and Its bell, the year's sounds, the day's beds), **Rules** (Home after a pause; One control on screen), a Years stop's Fun picture, **The time loupe**, Games through time (passive).<br>**Tracking › Georeference**: the site, Facing, Facing verified, the control points with **Pick on the map**, **Proposals**, The sections, The old plans, You are here, The way to the places, **All of Lisbon around you**.<br>**On the wall**: the scene's **Acts** and The time slider; the map uses (Today's streets, Today's shore, Where they stand today, the Baixa from the painter's eye `ow_city3d`, Tinoco's 1650 plan draped); **Caption anchors**; **Under the river (Fun)**; **A spot to watch the show**.<br>**Questions**: the kinds **Where today** (Its spots, + Add a spot) and **Year**. | `wall:time`, `wall:geo`, `wall:onwall`, `wall:captions`, `wall:underriver`, `wall:leash`, `wall:questions` |
| 3.2 A zone | a section's sound › **When** (Always · By day · At night) | `pl:zones` |
| 3.3.1 Identity | **Today** (Where it stands today: Pick on the map · Pick on the wall · Confirm · Same as painted; Its name today), **Lost in**, the place's **Shown** tags | `pl:cats`, `tags:place` |
| 3.3.2 Position and shape | **Its painted spot** (`pl:geo`). §4 still says "lat / lon (derived)", which v2.23 retired | `pl:geo` |
| 3.3.5 On the wall | a use's cue Time and date › **When**, **At a zoom's moment** | `pl:onwall` |
| 3.3.7 Card | **When** on blocks and story rows; Header › **Then picture**; Before and After › **Two stops**; **Its Stories section**; the Story block's **Its story** beat rows; Compare Points › **Compares**; the importance dropdown ("From" only) | `mcard`, `pl:stories` |
| 3.3.8 Guide script | a step's **Go to a time**; On the wall › **Today** | `m3` |
| 4.3 Blocks | Quick Facts › **Its life line**; Today Map › **Show it on the wall**; In the world ("From" only) | `s3` |
| 5.1 All media | **Depicts**, **Caption**, **Credit**; the role "A story's panel" | `ml:all` |
| 5.2 Media looks | **Looks by kind**, including **Time of day looks** and **3D on the wall**; **Map layer looks** (streets, shore, spots, city3d, grid, old plan draped; casing, glow, water; **Chalk lines**); Carousel › **Order** | `lk:looks`, `eg:Media` |
| 5.7 Authoring | the kind **Story panel** | `mk:kinds` |
| 6.0 Shared rules | **Stories** (the reel's limits, The thread); **Shared play** and its **Roles** | `exp:storyrules`, `exp:sharedplay` |
| 6.1 Routes | the **story route** (Its story, Plays at); **topic routes**; the route stack (the Butterfly) | `exp:route` |
| 6.2 Games | **The month's challenge** | `exp:challenge` |
| 6.3 Moments | the show's **How to watch**, The good spot, The tour's end (a reference to 3.1); **Along** (Its own time · The day) with each Day stop's share and the hours; the **Journey** kind; The morning of 1 November. §4's row is still the v1 one-liner | `exp:moment` |
| 6.4 Stories | tease, gist, callback; Myth or fact; Tell it back; For the grown-up; each beat's Media with Make a panel; Link; Choice; its pick and its join | `exp:story` |
| 7.1 The mascot | **Props** (a look-asset list); **The cameo voice** (passive) | `gt:look`, `gt:voice` |
| 7.2 The tour | **Stories** (the story words) | `gt:stories` |
| 7.5 Ask the mascot | the tools **set_time** and **show_today** (Auto) | `gt:know` |
| 0 · Editor tools | preview bar: **The hour**, **Add a phone**, **Add the big screen**, Long wall | preview bar |

### B · Rows in the Lab tree with no correct home in the index
I compared all 70 `edPart` ids and every `ED_PLAN` foldout with §4. Every part is placed by `tree.js`, so the gaps are in the index, not in the Lab.

| Lab part (file) | Placed by tree.js on | Index problem |
|---|---|---|
| `lb:numbers` (`world/place-numbers.js`) | 2.3 | Missing from §4 |
| `mk:rank` (`world/place-numbers.js`) | 2.6 | Missing from §4 |
| `mk:time` (`world/time-wall.js`) | 2.4 | Missing from §4 |
| `wall:time` (`world/time-control.js`) | 3.1 | **The whole Time domain is missing from §4** |
| `wall:captions`, `wall:underriver` | 3.1 | Missing from §4 |
| `wall:sections` (`world/zones.js`) | 3.1 | "From" column only. It is an action on 3.2's list (see §6) |
| `pl:stories` (`world/story-shelf.js`) | 3.3.7 | Missing from §4 |
| `pl:geo` (`world/geo-wall.js`) | 3.3.2 | §4 text is out of date |
| `ap:capstory`, `ap:clip` | 1.3 | Missing from §4 |
| `exp:storyrules`, `exp:sharedplay`, `exp:challenge` | 6.0, 6.0, 6.2 | Missing from §4 |
| `gt:stories`, Props, The cameo voice | 7.2, 7.1 | Missing from §4 |
| `g:1`, `g:3`, `g:4`, `g:5` (Unity's "Marker", "Badge", "Outline", "Marker effects", drawn locked, `editor/global-tab.js:8-10`) | 2.4, **beside** `cat:table`, `cond:table`, `mk:looks` | v2.15.0 says these "merge into the Categories and Condition rows when ported, never beside them". They are drawn beside them today, so **the category, badge and outline tables appear twice** on Marker Config. |
| 7.6 "The Lab's wall" (`s7cam`) | 7.6 | Not in §4's 7.6 row (minor) |

### C · Index rows and nodes with no Lab tree node or part

The Lab is now at "decided", so each of these needs one of three verdicts: decided, Unity backlog, or dropped.

| Index node or row | State in the Lab | Note |
|---|---|---|
| **3.3.6 Buttons on tap** | `planned:"P4"`, no part | The decision sheet for the wall lists it as decided ("3.3.1-3.3.6"), but no row, data or flow exists. Not decided under the developer's rule. |
| **1.4**: UI sounds, feedback events, the audio mix | TODO "P4" | The node has one part (`s4h`, the haptics rows). Its three other parts were never built. |
| **6.2 Collections** (D21) | TODO "P10.7" and in 6.2's sub | Overtaken by the Album's passive Sets (from sections) and 6.2's Medals. |
| **2.7 Test** | `planned:"P4"` | Lab stand-ins live in the preview bar. Unity has per-section Test sub-foldouts. |
| 1.1 **V8 What an audience changes**, **V11 What a visit length changes**, **Try as a visitor**; 1.2 **V9**; 0 · **V10 Profile differences** | TODO "P3.5b" or absent | `grep` finds none of them in `src/`. With the cell model and the "varies" mark, decide whether they are still wanted. |
| 1.6 On every wall, 5.3 Framework stock, 5.4 Wall Kits, 5.6 Labels/credits/partners, 7.0 Media | planned | Unity backlog. **5.3 already exists in Unity** (`DetailCard/…CardDefaultMedia.cs`). |
| 4.5 Block templates, Page templates | TODO "P6", "P4" | Unity has `BlockTemplates.cs`. The Lab never built them. |
| 2.2 **Shown at rest**, 4.3 **Story length**, 4.6 **Deep dive row**, 1.3 **Longest tour**, 4.4 **Ornaments** | TODO lines only (`grep` finds them nowhere but `tree.js`) | D31's per-feature visit-length cells and an audience-varying design option (Ornaments). Superseded by Depth by importance (1.1, P10.7t) and by call 37 a. |
| 2.1 "Each category's interest label" | TODO "P4" | Interests are 8.2's kind Interest (E7, P10.7t). The TODO is stale. |
| 1.1 "Interests: the emphasis rule" | TODO "P4" | Its home should follow 8.2 (Interest) or 2.4 (the marker's glow). |
| 1.2 Components › **Map** | proposed, not built | Waits on Unity's map engine (`_4.11` §8.3). Fine as Unity backlog. |

Every TODO in `tree.js` is still tagged with a round that will never run (P3.5b, P4, P5, P6, "after P6", "after the merge"). The outline therefore shows 100 TODO lines (counted in `ED_NODES`) whose rounds no longer mean anything. Some are also already built: for example 3.3.1 "Level" and "Condition" (P4), which P10.7 built.

### D · Contradictions between the index, the Lab and the other sources

| # | Where | Contradiction |
|---|---|---|
| D1 | §1.4 and §5.8 vs §4.0 and `core/scope.js` | v2.2's base "All" + own values + ↺ + Use for all + toast, versus today's model: a cell per option combination, "Filling an empty field: For everyone", "⚠ n empty", "varies", and Undo as the only way back. §5.8's Unity `Profiled<T>{all, own}` is the old shape. `core/scope.js:15` names the current Unity path: a `ProfileValues` service with a cell table per declared field. |
| D2 | What next? | The notes (v2.28) and the decision sheet put it at **1.3 › What next? › Go see it**. The Lab draws it in **7.2 › The tour's end** (`s7end`, `guide/tour-end.js:32` `TE_SECS`). 7.4 also points to it ("What next? opens it, 7.2"). |
| D3 | Visit length vs Depth | P10.7t renamed visit length to **Depth: Quick · Normal · Deep** (`core/profile.js:37`, word `length_classic` = "Normal"). The index still says "Visit length (Quick · Classic · Deep)": the scope bar (§4.0), 6.1 Plays at, 6.4 "at Classic", 1.7's experiment "Quick · Classic", §1.4. "Classic" is also a marker look's name (2.4, "Premium → Classic"). |
| D4 | D31 vs Depth | §1.2 and §1.4 say a visit length's behaviours live on each feature's field, "never a column in 1.1". 1.1 now holds Depth's definition rows (Tells, Places, Prepared beyond, `D.app.depth`), and the per-feature cells were never built. |
| D5 | 1.4's data | 1.4's Data cell says the feedback events move to `D.app.feedback` (guess). That key is now **1.7 Feedback's** (`feedback/feedback.js`). |
| D6 | Topics vs Interests | P10.7t says "Topics becomes Interests" and 4.7 reads 8.2. §4's 3.3.7, 3.3.8, 3.3.10, 4.7 and 6.1 still say "Topics" and "the wall's topics, one foldout each (4.7)". |
| D7 | Badges vs Medals | 1.3 Album's "From" text describes a **Badges** accordion (`D.wall.badges`) that no code holds. Its medals are 6.2's (`_4.11` §9 q5 drops BadgeRule and BadgeView). |
| D8 | Chalk lines | 5.2 › Map layer looks › **Chalk lines: Off · For Fun · Always** is a value inside a look that varies by audience. It goes against D-S5 ("values inside a look never vary") and call 37 a ("design varies only by Style and Mode"). `_4.11` §8.3 planned "a Playful style option". |
| D9 | `_5.1` vs `00-process.md` | `00-process.md` says `_5.1` "says how Unity draws" the index. `_5.1` describes only the 3-tab window (`_5.1`:726-752, 939-1290) and never mentions the index, the scope bar or 8 tabs. |
| D10 | §5.8 Unity assumptions | §5.8 assumes `Undo.RecordObject` and a USS tint and toast, which means UI Toolkit. The window is IMGUI (`POIEditorToolWindow.cs:347-414`) with a JSON-snapshot history (`ConfigData/…ConfigHistory.cs`). |
| D11 | Decision sheets | §0 cites "EDITOR_INDEX 2.37.0" (it is 2.38.0). The map sheet still lists "2.6 › Wall mini-map › Today's city, **Pins**", which 2.38.0 removed. |

---

## 3 · Organisation

### 3.1 Rows in two places, or one name for two things
- **"Guess the year" is two games.**
  - 7.3 Games on the tour has `guessyear` (`guidance/catalog.js:169`): before a step, guess the number the step says. Its question is the place's `tourGuess`, in 3.3.8.
  - 6.2 Games has the wall game Guess the year (kind `guess`), made from 3.1 › Questions' kind Year.
  - They share a name, are similar games, and have two rule homes.
- **The quiz along a visit has three switches.**
  - 7.3's quiz: the tour's finale, from 3.3.8's questions.
  - 6.2 Quiz rally › **Along a route** (Off · A question at each stop · One finale) with **Ask in the tour**.
  - The visitor's Settings › **Quiz along the tour**.
  - §4's 6.2 row itself leaves open "where 'games per route' is owned (here, or Guide › 7.3)".
- **What next?** sits at 1.3 in the index and at 7.2 in the Lab (D2). 1.7's opinion stars and 1.3's keepsakes are drawn inside it.
- **"Feedback" has three meanings:**
  - 1.4 "feedback events" (a named haptic and sound);
  - 1.7 Feedback (messages to the museum, study, metrics);
  - 4.3's **Feedback** block kind (Thumbs).
  - The code repeats the clash: `phone/feedback.js` (haptics) next to the `src/feedback/` domain.
- **How often Azu speaks unprompted** has two homes: 7.4 › Talkativeness (the pace) and 6.0 › **Azu's offers › How often** (Rarely · Sometimes · Off).
- **The category, badge and outline tables** appear twice on Marker Config (B, `g:1`/`g:3`/`g:4` beside `cat:table`/`cond:table`).
- **Standing spots** have three owners: 3.1's safe standing spots and the leash, 3.1's A spot to watch the show, and 3.2's "a section owns its … standing spot". They are not clearly one vocabulary.
- **Sections:** the action "Cut into N sections" is on 3.1 (`wall:sections`), but the sections themselves are 3.2's items.

### 3.2 Nodes that grew too big
| Node | Evidence | What it holds now |
|---|---|---|
| **3.1 The wall** | The Places tab is the Lab's largest: 2733 controls (`selftest_places.json`), 742 NO EFFECT rows (672 in the question bank). The deepest path has 8 levels: Places › The wall › The wall's time › an axis › Highlights › a highlight › Its stops › a stop. | Identity, Theme, On the wall (uses, scenes and acts, map uses, captions, under the river), Time (axes, the day, rules, loupe), Tracking (scale, georeference, proposals, the picker, old plans), leash and standing spots, sections, Questions (3 kinds), Everything on this wall, plus rights, sources and kit still to do |
| **7.1 The mascot** | Guide tab: 2189 controls. `ED_PLAN["7.1"]` has 9 foldouts, several holding 10-25 rows, plus 12+ gesture foldouts. | Who, Look with Props, Model tools, Voice and guide with Music, Speech on screen, Captions, Manner, Gestures, the ladder, Moments |
| 6.0 Shared rules | 6 parts from 5 domains | Routes, Games, Suggestions, Azu's offers, Stories, Shared play |
| 2.6 Select, Filter & Search | The finding parts, Today's city, topic rank, and the search box's facets | Holds, if Today's city moves out (§6, P20) |

### 3.3 Nodes that should merge or shrink
- **3.3.10 Lenses into 3.3.1 › Its facts › Interests.** 3.3.10 is now a list of links that repeats each item's Interests row, which is the summary pattern call 75 forbids. 3.3.1 already shows "the Interests' roll-up plus its own picks".
- **4.7 See it as** keeps only the lens settings (on/off, minimum, on the story page, shown from). Its list is 8.2's kind Interest.
- **3.3.4 Media** has become a list of links (to each block's media foldout on 3.3.7) plus "+ Make media". Make media also lives in each use (3.3.5) and in 5.7. Either mark 3.3.4 as a view [V], or drop it (see §6).

### 3.4 Misplaced rows
- **6.0 › Shared play + Roles** stores app-wide data (`D.app.shared`, `phone/shared-play.js:19`) and is its own domain (several phones), not "a default every route or game starts with". By the index's own rule (app-wide → App) it belongs in App.
- **6.0 › Azu's offers** is the mascot speaking up unprompted. That is 7.4's definition ("lines no single place owns", the pace).
- **1.5 Policy › "During a tour: the rest of the wall (Dimmed · As is)"** is a tour look and belongs in 7.2 › In the world.
- **2.6 › Wall mini-map › Today's city** is a screen (`world/city-screen.js`: its bar, pins, list, legend), not a search option. 2.6 can keep a reference.
- **7.2 › "a quiz's wait"** (Quiz hint, Insists, Waits) belongs with the quiz in 7.3.
- **A game's switch under Time** is fixed already: v2.30.0 moved Guess the year and Which came first? to 6.2, and 3.1 keeps a passive line. One remnant: 7.3's own Guess the year (3.1 above).
- **2.6's finding parts write `D.app.main`** (app data) while sitting in the wall's Marker Config tab, which says "How every marker on **this wall**…". This was accepted in v2.16. It needs one sentence in 2.6's first line so the border is explicit.

### 3.5 Names, numbers and depth
- **Names:**
  - Depth vs Visit length vs Classic (D3).
  - Topics vs Interests (D6).
  - "Feedback" ×3.
  - Guess the year ×2.
  - Badges vs Medals (D7).
  - §1.4 still uses Theme, Family, Explorer and Quick+Family. Today's words are Style, Fun, Expert.
- **"Classic"** remains as a marker look's name ("Premium → Classic") and, in older text, as the guide panel's name (retired: Captions bar).
- **Numbering:**
  - 3.3.9 is a hole (3.3.8 → 3.3.10). It closes if 3.3.10 merges into 3.3.1.
  - The ".0" nodes mean three different things: 4.0 Test, 6.0 Shared rules, 7.0 Media.
  - The Test nodes sit first (4.0) or last (2.7, 7.6).
- **Depth:** 3.1 and 7.1 go 6-8 levels deep. 3.3 is the only node with numbered sub-nodes, and that pattern works ("4 clicks the first time, then 1"). Give 3.1 and 7.1 the same treatment.
- **Stale `tree.js` subs** (one line under each node):
  - 1.3: "Onboarding, Settings and You" only.
  - 1.5: no comfort.
  - 3.1: "its media and its theme".
  - 3.3: "audiences and lenses".
  - 5.2: "in a card".
  - 6.2: "hunts, quiz rallies and Collections".
  - 7.3: "Guess the year".

---

## 4 · The developer's Editor rules, checked

| Rule (source) | Holds? | Where it breaks |
|---|---|---|
| **Edit in place, no summary tables** (§0.1, call 75; enforced by `tools/inplace_check.js`, 0 allowed) | Yes in the Lab's drawings | Index-level summaries that repeat rows: **3.3.10 Lenses** (the tagged items listed again), **3.3.4 Media** (links), 1.3 "Settings shows" (accepted v2.16), 6.4's "Automatic · from the cards" row and 3.3.7's Its Stories section (read-only views: allowed by §1.6). Marker Config draws **Unity's locked tables beside the new ones** (B). |
| **Modes and scope, never a per-field override** (`00-process.md`, call 33-36) | Yes in the Lab | The **index text** still describes ↺, Use for all and "Overridden · Reset" per field (§1.4, the v2.2 model; D1). 3.1 › Theme's "Overridden · Reset" slot by slot (D23) needs restating in the cell model. |
| **Every row has its (i) help and its demo** (`00-process.md` "Configured in the Editor") | Partly | The Lab's self-test still counts **1076 NO EFFECT rows** (`_4.11` §8.12): the question bank (484 + 42), media records' input rights (328), tour per-block times (79) and others. Many rows are only "behaviour". Unity: (i) is a required argument of every `Draw*Field` (`Shared/…FieldRows.cs:29-149`), and each section has a Test sub-foldout with 3 guides (`Shared/…DomainTest.cs:28`). The index has no column saying how a node is tested or demoed. |
| **Define / assign / place** (`00-process.md`) | Yes for looks: 2.4/4.3/4.4/5.2/1.3 define, 2.2 and the wall's default picks assign, 3.3.x place | **Chalk lines "For Fun"** (D8). 4.3's picture element "Frame and Width win over 1.2's Media frame" is a declared per-element override; it is acceptable under D17 but worth one note. |
| **The author never meets code** (`_5.1`:594-604; memory "editor-guide-text-must-be-app-agnostic") | Mostly | Developer-facing rows are not marked DEV: "its Unity key" (1.2 Fonts' face rows, 7.1's gestures), 1.7's "the event's fields (read only: the one schema)", "Asked by", each tab's json box, many passive "code declarations" rows (6.0, 2.6). Mark them DEV, or turn them into the row's (i). |
| **Configured in the Editor with undo / live sync / Test guide** | Unity: yes for the existing 3 tabs (`DrawConfigMutationScope` → `LivePlayModeConfigPush`) | Every new node needs the same treatment. The index should name each node's Test or demo hook so Unity's per-section Test foldouts have a home. |

---

## 5 · Unity: what exists, what is missing, how to draw it

### 5.1 What exists (verified)
- **One window**: `POIEditorToolWindow : EditorWindow`, a partial class over 107 .cs files (`POIEditorToolWindow.cs:15`).
  - IMGUI throughout. No `UnityEngine.UIElements` in the folder.
  - **3 tabs**: `enum TabSelection { GlobalScene, SpecificMarker, DetailCard }` (`:18-23`), drawn as custom buttons.
  - Toolbar: Scene Configuration (config, streaming and prefab paths, the wall-mesh field), Load & Populate Rig / Clear Rig, Save All to JSON, Copy to StreamingAssets, Undo, Redo (`:553-630`).
  - **No wall picker**: `DefaultConfigPath = "Assets/Apps/LivingRoom/config.json"` (`:27`).
- **Hand-written panels.** There is no registry or tree file:
  - Section order is hard-coded calls in each dispatcher (`GlobalScene/…GlobalScene.cs:10-53`, `DetailCard/…DetailCard.cs:43-56`).
  - Visibility is 29 `_showX` bools.
  - Help texts are C# constants in `*Help.cs` partials.
  - Shared helpers: `DrawEditorRow` (`Shared/…RowLayout.cs:74`), `Draw*Field(label, value, helpText)`, `DrawFramedFoldout`, `HelpInfoButton.Draw` (`Shared/Popups/HelpInfoPopup.cs:61`), `DrawDomainTestSubSection` (26 Test sub-foldouts).
  - Mutations go through `DrawConfigMutationScope`: a JSON-snapshot undo (`ConfigData/…ConfigHistory.cs`) and a live push to Play Mode (`LivePlayModeConfig/`).

**Mapping the existing sections onto the index:**

| Unity today | Index target | Note |
|---|---|---|
| Global Scene › Labels, Text & Fonts | 2.3 (fonts → 1.2 Fonts) | |
| Global Scene › Marker (Category Symbols) | **2.1** Categories + 2.4 Symbols | merge, never beside |
| Global Scene › Badge, Outline | **2.4 › Condition** (one scale) | the Lab draws both today (B) |
| Global Scene › Effects (Pulse, Ripple, Halo, Beacon) | 2.4 › Marker looks › marker effects | |
| Global Scene › Hierarchy Levels | 2.2 | the "Aa" button → Label style |
| Global Scene › Orientation, LOD, Zoom, Displacement | 2.5 | |
| Global Scene › Select, Filter & Search | 2.6 (synonym groups → 8.2) | |
| Specific Marker › Position | 3.3.2 | Scene-view handles stay |
| Specific Marker › Marker Style, Badge Style, Outline | 3.3.1 (category, level, condition) + 3.3.3 (picks) | |
| Specific Marker › Summary & Keywords | 3.3.1 | |
| Specific Marker › Card Content (blocks, Card Starter, composed blocks, element rows) | 3.3.7 (Card Starter → 4.5) | |
| Detail Card › Card Container | split: 4.1, 8.1, 1.2, 1.5, 4.6 (§5.8) | |
| Detail Card › Sections, Navigation, Locate Button, Card Components | 4.2, 4.1/4.2/4.6, 4.6, 4.6 | |
| Detail Card › Block Library (+ Templates) | 4.3 (+ 4.5) | |
| Detail Card › Card Texts | dissolves into each part's Aa + 8.3 | needs a key → owner map |
| Detail Card › Glossary | 8.2 | |
| Detail Card › Default Media | **5.3 Framework stock** | Unity has it; the Lab only planned it |

### 5.2 What is missing in Unity (by the index)
- **Whole tabs:**
  - 1 App: profiles and Depth, design-system rows over the existing ThemeAsset, screens, sound, policy, feedback.
  - 5 Library: the media record, looks by kind, packs, authoring.
  - 6 Experiences.
  - 7 Guide.
  - 8 Languages & Terms as a tab: Languages, the Texts check.
- **Nodes in existing tabs:** 3.1 The wall (no row even for `wall_name` and `immersal_map_id`, §5.8), 3.2 Zones, 3.3.4-3.3.6, 3.3.8, 4.4, 4.7.
- **The Editor tools:**
  - the scope bar and the `ProfileValues` cell tables with `[VariesBy]`-style declarations;
  - the "varies" and ⚠ marks;
  - the outline (first lines, counts, planned nodes);
  - per-row ▶ demos (Unity has per-section Test demos instead);
  - Find;
  - the wall picker.
- **Data homes** beyond `config.json` (WallConfigData + CardConfigData). The index's Data columns imply at least:
  - an app-level settings asset (`D.app.*`);
  - `GuideConfig` and `GuidanceCatalog` (`D.guide`, `D.guidance`, `D.tour`);
  - a wall `MediaLibrary` (`D.media`);
  - the effects' looks (`EffectLibrary`).
  - E6 keeps "one config.json per wall" for wall data; the app and guide assets are new (inferred).

### 5.3 What differs
- **Undo and live sync.** Unity uses one JSON-snapshot history; the index's §5.8 says `Undo.RecordObject`. Keep Unity's own mechanism (it already handles live push) and fix §5.8.
- **The Profile values data shape:** §5.8's `Profiled<T>{all, own}` vs the Lab's cell table (D1).
- **Test placement.** Unity has a Test sub-foldout at the end of each section (26 of them). The Lab has a ▶ per row plus three whole-tab Test nodes (2.7, 4.0, 7.6). Both are in the index (Q2b), which is fine. Unity needs a rule that every new node gets its Test sub-foldout and that the ▶ maps to Unity's demo hook.
- **`_5.1` is only half current.** It describes the 3 tabs with stale details (`_5.1`:674 "10 files", :941-952 the old "Options" foldouts, :749 the Detail Card list incomplete).

### 5.4 How Unity should draw the tree

| Option | What | For | Against |
|---|---|---|---|
| **A · Hand-written panels, 8 tabs** (today's pattern, extended) | each node a partial-class file with its own section order | no new machinery; `_5.1`'s rules apply as written | the order lives in about 150 files; the index, the Lab's `tree.js` and Unity drift apart; the outline (first lines, counts, planned nodes, TODO) is written again for every tab |
| **B · Tree-driven outline, hand-written parts (recommended)** | One tree data file lists the tabs, their first lines and help, the nodes (number, title, sub, list or planned), and each node's parts in order by id. That file is the Lab's `ED_TABS`/`ED_NODES`/`ED_PLAN` exported as JSON, or a shared JSON both read. Each part is a C# drawer registered by the same id (e.g. an `[EditorPart("wall:time")]` attribute or a dictionary), written with the existing `DrawEditorRow`/`Draw*Field`/`HelpInfoButton`/`DrawDomainTestSubSection` helpers. One generic renderer draws a tab as the outline. | One order, the same ids in the Lab, the index and Unity. A check (EditMode test) fails a node with no drawer, or a drawer on no node: the Unity twin of the Lab's `tree.js` placement. The existing panels become parts with no rewrite. | One new layer (the renderer and the registry) to build first. |
| C · Fully data-driven rows (reflection over the config classes with attributes for label, help, varies-by, demo) | an auto-inspector | the least code per row | bespoke rows do not fit (the map picker, accordions, the gesture library, the scene's acts); it goes against "Unity's normal way" and `_5.1`'s row rules; the window's existing tests read the hand-written rows |

**Recommendation: B.**
- **One window** (`POIEditorToolWindow`): the 8 tabs, plus a toolbar for 0 · Editor tools (wall picker, Save, Undo/Redo, the scope bar).
- **Stay on IMGUI for now.** The helpers, the live push and the window's tests exist. The scope bar's tint and toast can be IMGUI too: a tinted background rect, and an inline bar under the toolbar.
- **Draw tabs lazily.** Only open foldouts draw; the Lab's Places has 2733 controls.
- **Hand off to Unity's own tools where the index's rows are really Scene-view or asset work.** The node holds a "Edit in … ›" row:
  - Scene-view handles: 3.3.2, a zone's shape, georeference points;
  - Splines: the route line, zones;
  - Timeline: 6.3 moments, a scene's acts;
  - Prefab Mode: 7.1's model and props;
  - the Animation window: 4.4's imported motions.
- Rewrite `_5.1` §1.2 and §4 for the 8-tab outline, and point `00-process.md` at it.

---

## 6 · Proposed index changes (each with why)

Moves, splits, merges, renames and new nodes. P1-P3 are about the document's shape and come first.

| # | Change | Why |
|---|---|---|
| **P1** | **Rewrite the index as version 0.** §4 becomes the current tree, every row of the notes v2.22-v2.38 folded into its node's Owns. Delete the 900-line version log (git keeps it). Move §5-§10 (the 2026-11-17 audits, the inventory, D1-D31, the verification) to an archive file such as `lab_src/research/editor_index_history.md`. Keep §0-§4. | `00-process.md`: "Every guide is version 0, never a log". Two sources of truth today (gap A). Every round must read the index "in full": 2795 lines, two thirds history. |
| **P2** | **Drop §4's "From" column**, moving its P10.x notes into Owns. Add two columns: **Parts** (the `tree.js` ids, e.g. `wall:time`) and **Unity tool / Test** (Scene view, Splines, Timeline, Prefab Mode, Media Library window; its Test sub-foldout). | "From" is history and was used as overflow. The part ids make the index, the Lab and Unity checkable against one another. |
| **P3** | **Rewrite §1.4 "Profile values" and §5.8's Unity row to the cell model** (`core/scope.js`):<br>- five dimensions Style · Mode · Language · Audience · Depth;<br>- a cell per combination of a field's declared dimensions (kinds design, words, ui);<br>- an empty design cell shows the style's own value; Filling an empty field;<br>- ⚠ n empty, "varies", Undo the only way back;<br>- no All, no ↺, no Use for all, no toast;<br>- Unity `ProfileValues` + `ScopeDimensions` + a per-field declaration.<br>Rename Theme → Style, Family → Fun, Explorer → Expert. | D1. Unity builds this first. |
| **P4** | **Split 3.1 The wall into numbered sub-nodes**, like 3.3:<br>- 3.1.1 The wall (name, config, rights, sources, kit, Theme);<br>- 3.1.2 Tracking (scale, georeference, the picker, proposals, old plans, You are here, the ring);<br>- 3.1.3 Standing (leash, safe spots, A spot to watch the show);<br>- 3.1.4 **The wall's time** (axes, stops, highlights, The day, Rules, the time loupe, Games through time passive);<br>- 3.1.5 On the wall (uses, scenes and acts, map uses, Caption anchors, Under the river, Budget, Everything on this wall [V]);<br>- 3.1.6 Questions. | It is the largest node, 8 levels deep. Time is one of the 13 domains and deserves a findable node. The 3.3 pattern is proven. |
| **P5** | **Move "Cut into N sections" to the Zones heading (3.2)** as the list's action. Make a section's standing spot (3.2) and 3.1.3's spots one vocabulary with one home. | The sections are 3.2's items. Standing spots have three owners today. |
| **P6** | **Merge 3.3.10 Lenses into 3.3.1 › Its facts › Interests.** Rename **Topics → Interests** in 3.3.7, 3.3.8, 6.1 and 4.7. **4.7 See it as** keeps the lens settings only and reads 8.2's kind Interest. | D6. 3.3.10 is a summary that repeats rows (call 75). It also closes the 3.3.9 numbering hole. |
| **P7** | **Rename 1.4's "feedback events" to "Cues"** (a named haptic + sound), data `D.app.cues`. Rename 4.3's **Feedback** block kind to its visitor meaning (e.g. "Was this useful?", key unchanged or `thumbs`). | Three "feedback"s; 1.4's guessed data key collides with 1.7's `D.app.feedback` (D5). |
| **P8** | **New node App › 1.8 Together (several phones)**: Shared play, its join words, the late joiner, **Roles**; the preview bar's Add a phone stays an Editor tool. Remove it from 6.0. | `D.app.shared` is app data. Several phones is its own domain, not a route or game default. |
| **P9** | **Move 6.0 › Azu's offers to 7.4 The mascot speaks up**, as a group beside Talkativeness (How often, the asks and their moments, their words). 6.0 › Routes keeps the ambient offer, a route rule. | One home for how often the mascot speaks unprompted (3.1). |
| **P10** | **One home for What next?**: App › 1.3 Screens › **What next?** with its sections (Suggested questions, Ask right away, Explore nearby, Go see it, Small actions), the keepsakes (a reference to Capture and share) and the opinion stars (a reference to 1.7). 7.2 keeps **The tour's end** (the end line, the scroll to the showcase) with a reference row. | D2. The panel also ends routes, not only the guide's tour, and screens around the wall are App's (§1.1). |
| **P11** | **Guess the year: one game, in 6.2**, with "On the tour" as one of its modes (like the quiz rally's Along a route). The place's guess question joins the question record (`_4.11` §9 q4: one `WallQuestion` with its Kind). 7.3 keeps only the tour's pacing (on, at most a tour, the games' liveliness). Do the same for the quiz: 7.3 keeps the tour's finale; 6.2 › Quiz rally owns Along a route. | Two games share one name and have two rule homes (3.1). Needs a decision (§8 #5). |
| **P12** | **Move 1.5's "During a tour: the rest of the wall"** to 7.2 › In the world. **Move 7.2's "a quiz's wait"** to 7.3. | A tour look is not policy; the quiz's rows sit with the quiz. |
| **P13** | **Remove 1.3 Album's Badges** (`D.wall.badges`). Album › Medals stays a reference to 6.2 › Medals. | D7. |
| **P14** | **Port Unity's Marker, Badge, Outline and Marker effects sections (`g:1`, `g:3`, `g:4`, `g:5`) into 2.1 and 2.4's rows. The Lab stops drawing them beside.** | Gap B. v2.15.0's own rule ("never beside them"). |
| **P15** | **Retire D31's per-feature cells superseded by Depth.** Remove the TODOs and the §1.2/§1.4 rows for 2.2 Shown at rest, 4.3 Story length, 4.6 Deep dive row and 1.3 Longest tour. 1.1 states Depth's definitions (Tells, Places, Prepared beyond). Keep Pointing › How many only if it is still a row. Drop 4.4's Ornaments by audience (call 37 a). | D4. Never built; contradict 1.1 and call 37 a. Needs a decision (§8 #4). |
| **P16** | **Rename "Visit length" to "Depth" (Quick · Normal · Deep)** everywhere: the scope bar, 6.1 Plays at, 6.3, 6.4, 1.7's experiments, §1.4. Note once that the Lab's key `classic` = Normal. Rename the marker look "Classic" (e.g. "Pin") so "Classic" names nothing. | D3. One word per concept (§2.3 glossary). |
| **P17** | **Retag every TODO line** in the index and `tree.js` as **Unity** (with its block), or **dropped**. No round name. Drop: 2.1 interest label, 4.4 Ornaments, the Collections TODO and 6.2's "Collections" sub (if §8 #10 agrees), 2.7 Test (if agreed). Fix stale subs and §0 (3.3.9, 6.4, Capture and share). | The Lab is at "decided": rounds P3.5b-P6 will not run. |
| **P18** | **Mark developer-only rows DEV** (Unity keys, the event schema, json boxes, the engine and keys) and turn passive "code declarations" rows into plain-language (i) text where they are only explanation. | "The author never meets code". |
| **P19** | **Split 7.1 The mascot into numbered sub-nodes**: 7.1.1 Who and look (Props, the model and its tools LAB), 7.1.2 Voice and guide (music, the cameo voice), 7.1.3 Speech on screen and captions, 7.1.4 Manner and moments, 7.1.5 Gestures, 7.1.6 Asking the visitor (the ladder). | The largest Guide node; the same fix as P4 without renumbering 7.2-7.6. |
| **P20** | **Today's city becomes a screen: 1.3 Screens › Today's city.** It holds its switch (A second view · Off), the city bar's profiles (passive), the legend (reading 2.4's condition scale) and its layers (5.2 Map layer looks). 2.6 › Wall mini-map keeps a reference row. | It is a screen (`world/city-screen.js`), not a search option. |
| **P21** | **Mark 3.3.4 Media as a view [V]** (the place's media: each a link to its block's foldout, each record a link to 5.1; + Make media). Or drop it and keep "Make media" at each use (3.3.5, 3.3.7, 6.4). | It no longer edits anything of its own (v2.17.0). |
| **P22** | **Chalk lines**: express "For Fun" as a fixed rule (Fun draws chalk) or as a Style option. Remove the audience value from the look. | D8; D-S5 and call 37 a. |
| **P23** | **Test nodes: one position.** Each tab's Test node last (move 4.0 to the end, keep its id or renumber 4.8), all marked LAB; Unity's per-section Test sub-foldouts are named in P2's column. | Consistency (4.0 first, 2.7 and 7.6 last). |
| **P24** | **Add one line to 2.6's first line or help**: "its finding parts write the app's main screen (`D.app.main`)". | The tab's first line says "this wall"; the data is the app's. |
| **P25** | **Update `_5.1`** with "How Unity draws the index" (§5.4 above), fix its stale lines, and keep `00-process.md`'s pointer true. | D9, D10. |

---

## 7 · Verdict per tab

| Tab | Verdict |
|---|---|
| **0 · Editor tools** | **Sound, but its text is stale.** The scope bar in §4.0 is current; §1.4 and §5.8 contradict it (P3). V10 Profile differences was never built. Add the preview bar's Add a phone, The hour and Long wall. |
| **1 App** | **Good shape, under-documented.** 1.3 holds the album and the end, but §4 lacks Capture and share as built, the postcard as a story, the clip, Explore's Stories and Moments, and What next? (P10). 1.4 has three parts never built (decide). 1.7 Feedback is current and well bounded. Gains 1.8 Together (P8). |
| **2 Marker Config** | **Good; one real duplication.** Unity's Badge, Outline and Marker tables are drawn beside the condition scale and the categories (P14). Add Numbers, Through time, topic rank and Today's city to §4. 2.7 Test: decide. |
| **3 Places** | **Right owner, too much in one node.** 3.1 The wall must split (P4, P5). 3.3 is well organised; merge 3.3.10 into 3.3.1 (P6); 3.3.4 becomes a view (P21); 3.3.6 is undecided. Most missing §4 rows are here. |
| **4 Detail Card** | **Healthy.** Rows from the time and map rounds need folding in (When, Then picture, Two stops, Its life line, Show it on the wall). Clean the D31 and Ornaments TODOs (P15). 4.7 shrinks to lens settings (P6). |
| **5 Library** | **Healthy in the Lab; mostly planned beyond 5.1, 5.2 and 5.7.** Add Looks by kind, Map layer looks and Order to §4. 5.3 already exists in Unity. Chalk lines (P22). |
| **6 Experiences** | **Lists are right; 6.0 is a catch-all.** Move Shared play (P8) and Azu's offers (P9) out. 6.3 Moments' §4 row is the v1 one-liner and needs the show, journey and Along rows. Collections: decide. |
| **7 Guide** | **Rich and current in the Lab, overloaded at 7.1** (P19). Fix the Guess the year and quiz overlap with 6.2 (P11) and the What next? overlap with 1.3 (P10). Add Props and the cameo voice. |
| **8 Languages & Terms** | **Healthy.** 8.2 has become the facts vocabulary (Person, Style, Era, Function, Motif, Interest) as well as the glossary and synonyms. Consider renaming it **Terms and facts**. Eras (8.2) and the Years axis (3.1.4) are both time vocabulary: name the border in both rows. |

---

## 8 · Decisions only the developer can take

1. **The index's form before Unity.** It is today a 900-line log plus a stale tree.
   - (a) Rewrite now as version 0: §4 current, the log deleted, §5-§10 archived (P1-P3).
   - (b) Keep it and add a fresh "current tree" section.
   - (c) Generate §4 from `tree.js`.
   - **Recommended: (a) now**, with §4 keyed by the `tree.js` part ids (P2), so (c) can come later as a check.
2. **Where Time lives.** The wall's time is the largest block of 3.1.
   - (a) Numbered sub-nodes of 3.1 (3.1.4 The wall's time).
   - (b) A 9th tab "Time & Map".
   - (c) Keep it as one part of 3.1.
   - **Recommended: (a).** It keeps the 8 tabs and the lowest-owner rule.
3. **The name of the visit's length** (the scope bar's fifth dimension, which the visitor's words call Depth).
   - (a) "Depth: Quick · Normal · Deep" everywhere, with Unity's enum `Normal`.
   - (b) Keep "Visit length" in the Editor and "Depth" for visitors.
   - **Recommended: (a).** One word per concept, no `classic` key in Unity (no shims).
4. **D31's per-feature cells** (Shown at rest, Story length, Deep dive row, Longest tour, Pointing How many) versus Depth's importance model.
   - (a) Retire the ones importance replaced, keeping How many if it is still a row.
   - (b) Keep them as Unity backlog.
   - **Recommended: (a).**
5. **Guess the year and the quiz on the tour** (the same name, two games, two homes).
   - (a) One game in 6.2 with an "On the tour" mode, questions in one record (P11).
   - (b) Keep two games, rename 7.3's ("Guess the number").
   - **Recommended: (a).** It matches `_4.11` §9 q4's one `WallQuestion`.
6. **What next?'s home.**
   - (a) App › 1.3 Screens, with 7.2 keeping the tour's end.
   - (b) Guide › 7.2, as the Lab draws it.
   - **Recommended: (a).** It ends routes too and holds the keepsakes and the opinion.
7. **Unprompted offers and several phones.**
   - Azu's offers: (a) to 7.4 beside Talkativeness, or (b) stay in 6.0. **Recommended: (a).**
   - Shared play and Roles: (a) App › 1.8 Together, (b) a new 6.5, or (c) stay in 6.0. **Recommended: (a)**, because its data is `D.app.shared`.
8. **How Unity draws the tree.**
   - (A) Hand-written panels per node.
   - (B) A tree-driven outline from one data file, with hand-written part drawers registered by id.
   - (C) Fully data-driven rows.
   - And: stay on IMGUI, or move to UI Toolkit.
   - **Recommended: (B) on IMGUI**, one window. The tree file is shared with the Lab (or exported from `tree.js`), and a test fails any node without a drawer.
9. **Chalk lines "For Fun"** (a look value by audience, against call 37 a).
   - (a) A fixed rule: Fun draws chalk.
   - (b) A Style option (Playful), as `_4.11` §8.3 planned.
   - (c) Keep it as a named exception.
   - **Recommended: (b).**
10. **"Decided" nodes that have no rows.**
    - **3.3.6 Buttons on tap:** decide it in the Lab (its rows and flow), or drop it in favour of 1.3 On tap's automatic media buttons. **Recommended: drop** unless a per-place hand order is wanted.
    - **1.4's Cues, UI sounds and the audio mix:** decide in the Lab (a short round). **Recommended: decide**, because they are visitor-facing.
    - **6.2 Collections:** **Recommended: drop.** The Album's Sets and 6.2's Medals cover it.
    - **2.7 Test:** **Recommended: drop.** Unity's per-section Test covers it.
    - **V8, V9, V10, V11 and Try as a visitor:** **Recommended: Unity backlog, or drop**, now that the "varies" mark and ⚠ n empty exist.
    - **1.6, 5.3, 5.4, 5.6, 7.0 and 4.5's templates:** Unity backlog.

---

## Appendix · Evidence pointers
- The index's stale §4: lines 1612-1741. The version log: lines 1-900. §1.4 Profile values: lines 1119-1164. §5.8: lines 2223-2252.
- The Lab's tree: `tree.js:42-218`. The `edPart` ids: 70, all placed. The TODO lines in `ED_NODES`: 100. The locked Unity sections: `editor/global-tab.js:3-10`.
- The scope model: `src/core/scope.js:1-15`. Depth: `src/core/profile.js:26, 37`; `core/words.js:20` (`length_classic` = "Normal").
- Shared play's data: `src/phone/shared-play.js:19`. What next?'s sections: `src/guide/tour-end.js:32`. The tour's Guess the year: `src/guidance/catalog.js:169`.
- Control counts: `lab_src/selftest_{places,library,guide,card,global,exp,words}.json`, plus the `placesglobalapplibraryexp` run for App (651 controls).
- Unity: `POIEditorToolWindow.cs:15-27, 347-414, 553-630`; `Shared/…RowLayout.cs:74`; `Shared/…DomainTest.cs:28`; `Shared/Popups/HelpInfoPopup.cs:55-79`; `GlobalScene/…GlobalScene.cs:10-53`; `DetailCard/…DetailCard.cs:43-56`. No `UnityEngine.UIElements` in `Editor/POIEditor/`.
- `_5.1_Editor_Tab.md`: only the 3-tab window (§1.2 :726-752, §4 :939-1290). No mention of EDITOR_INDEX, the scope bar or 8 tabs.
- Subagent used: one `Explore` agent (read only) mapped the Unity window and `_5.1`. I spot-checked its claims on `POIEditorToolWindow.cs:15-27`, the `_showX` count, `DrawEditorRow`, `DrawDomainTestSubSection`, `HelpInfoButton` and the absence of UIElements.
