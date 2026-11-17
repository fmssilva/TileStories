# A5 · The Editor index's decision tree, audited adversarially (2026-11-17)

Auditor 5 of 5. The job: break the index's promise that any agent adding something to the Editor finds **exactly one** home by following §3's decision tree.

**Read (read only):**
- `lab_src/EDITOR_INDEX.md` v1, in full;
- `../_4.2_Lab_Merge_Plan.md` §2 ("define, assign, place", lines 50-60) and §5 call 19 (lines 248-264);
- `research/EFFECTS_ORGANISATION.md` §1, §7, §8.

**Method:**
- Every one of the 80 items goes through §3's ten questions exactly as written: the first **yes** gives the home.
- The landing is then compared with the per-tab tables of §4 (the "owns" and "never owns" columns).
- When step 10 lands only on a tab, the tab's table must give exactly one section. If it does, the item is counted OK.

**Verdicts:**
- **OK:** one landing, and it agrees with §4.
- **TWO-WAYS:** a question can honestly be answered two ways, or two nodes claim the result.
- **DISAGREES:** the tree gives one node, and §4 gives another.
- **NO-NODE:** nothing fits.

**Result in one line:** 35 of 80 items land once (44 %). With the 22 fixes in §C, all 80 land once (100 %), and four of them need one fact looked up first (§E).

---

## A · Structural problems

### A.1 · The rule and the tree contradict each other

| # | Problem | Where | Why it breaks determinism |
|---|---|---|---|
| S1 | §1.1's domain list says **"media → the Library"**. | §1.1 "Which domain?" | D9, §1.2 and call 19 put every media file and component in its place's Media. Only media **looks** live in the Library. An agent reading §1.1 alone files a POI's image in the Library. |
| S2 | The "How low?" chain, block → POI → zone → wall → app → framework, leaves out routes, games, moments, the Guide and audiences. It also never says when a zone "holds" a POI. | §1.1, §1.5, D15 | The index never says what the lowest common owner of "the Paço and the Baroque walk" is. D15's "the zone that holds both" has no containment rule. |
| S3 | **"Users" is undefined.** A quiz rally reads the Paço's questions, and they stay in the Paço (D12). A route's page shows the Paço's 3D model, and it "moves up" (§1.5). | §1.2, §1.5, 4.6 V7 | The relation is the same, but the outcome differs. Items 35, 41 and 42 below. |
| S4 | Step 8 uses **"the place it was made for"**, while the rule uses **"the lowest common owner of its users"**. | §3 step 8 vs §1.1 | These are two different criteria. They disagree as soon as a second place uses the item, which is exactly D15's case. |
| S5 | E7 picks a vocabulary's home as **"the wall system that uses them most"**. | §1.3 E7 | "Most" cannot be measured when you add something new, so it is not deterministic. |
| S6 | E2 says copied arrangements live in Detail Card › Templates, but Wall Kits (5.4) are "copied onto a wall" and live in the Library. | E2, step 7, 5.4 | Step 7 sends a Wall Kit to 4.5. |
| S7 | E1 says looks go "at the wall or higher", but no node holds a look shared by **several walls**. Library is "per wall for now", and 1.6 holds App media only. | E1, 1.6, 5.2 | This becomes NO-NODE the day a second wall arrives. |

### A.2 · The decision tree's questions

| # | Problem | Step |
|---|---|---|
| S8 | Step 1's leaf says code "shows only as help where it is chosen". But a new block kind or card control has Editor rows (its defaults and declared properties in 4.3 or 4.6), as worked example 12 shows. A new media-record field is a row in every file's record. | 1 |
| S9 | Step 1's "a fixed rule a build check holds" also catches **editable** policy values: "at most 3 loops in view" and the budget are build checks, yet 1.5 edits them. | 1 |
| S10 | Step 2 is greedy. The visitor chooses a **language**, an **audience** (Who's exploring), a **voice** and a **text size** on the phone, so all of them stop at Settings and You, before steps 5 and 10 can send them to 8.1 or 1.1. | 2 |
| S11 | Step 3 sends to "the owning tab's **Preview & Test**", which exists only in 4.0 and 7.6. Global Scene has 2.7 "Test & validate", which is not LAB ONLY (it holds the measured alignment error, a developer row that ships in Unity). App, Places, Library, Experiences and Languages & Terms have none. Some LAB ONLY rows also sit outside any test node: Free colours (1.2), the model tools (7.1) and the preview bar (outside the tabs). | 3 |
| S12 | **No question reaches a view.** V1-V8 are unreachable. An audit or a Texts-check filter falls to step 10, whose "the wall" row sends it to Places › the wall. | — |
| S13 | Step 4 is a pointer, not a leaf ("on its UI element's foldout, or in its content field"). It also never says whether a word sits at the **definition** (a component's default) or at the **instance**, though D17 lets an instance set text. | 4 |
| S14 | Step 4 shadows step 5: every Term is a word, so step 5's "a term" branch is never reached first. | 4-5 |
| S15 | Step 6's list is incomplete. It has no mascot look (7.1), no named sound or haptic (1.4), no marker label look (2.3 owns label typography, but step 6 says "a marker → Global Scene › Markers"), no card control variant (4.6) and no card sheet or top band look (4.1). | 6 |
| S16 | Step 8's homes have **no app-wide home on a one-wall app**: App media exists "only with several walls". So icons, fonts, UI sounds and the souvenir frame have no home, and step 8 never names the framework stock (5.3). | 8 |
| S17 | Step 10 gives no tie-break between "the wall" (Places), "every marker of the wall" (Global Scene) and "every card" (Detail Card): a wall-wide value matches all three. It gives no **app-versus-wall** rule. It has no row for "every route" or "every game of a type". For App and Guide it lands only on the tab. | 10 |
| S18 | The tree routes one thing at a time. A compound request (a wall-wide night effect = a kind + a look + a use + a cue) stops at its first yes and loses its other parts. Worked example 8 splits it by hand; the tree does not. | — |

### A.3 · Nodes: "never owns" gaps and double claims

**Missing or unnamed "never owns" targets:**
- "—" with no sibling named: 2.7, 5.4, 7.5, 7.6, 8.2.
- A target that is not a node:
  - 1.1 "the look's domain tab";
  - 2.5 "a single POI's value (picks only)";
  - 3.2 "a card (zones have none)";
  - 4.0 "anything the visitor sees".
- 8.2 Terms needs at least: one POI's keywords (→ 3.3.1); the search's fields (→ 2.6); the glossary popup and Term page's look (→ 4.6).

**Double claims (two nodes own the same thing):**

| # | Thing | Claimed by | Never-owns that would settle it |
|---|---|---|---|
| X1 | Search box and Filters button (component + Aa) | 2.6 (owns them), 1.2 (all UI components), 1.3 Main AR screen ("search, category filter") | none in 1.2 or 1.3 |
| X2 | Navigation | 1.2 "navigation" component; 4.6 Navigation Bar; 1.3 action bar | none |
| X3 | Sound | 4.1 Card › Sound; 1.4 sounds | 4.1 excludes only haptics |
| X4 | Motion | 1.2 "depth and motion" (`D.app.motion`); 4.4 named motions | neither names the other |
| X5 | Onboarding | 1.1 data `D.app.onboarding`; 1.3 Onboarding; 7.4 walkthroughs and first pages | none |
| X6 | Routes across walls | 1.6 "App-level routes (links)"; 6.1 (worked example 6: `app.json`) | 1.6 does not say "view" |
| X7 | Voices | 7.1 voice sets; 8.1 Ready for visitors ("voices") | none |
| X8 | Default On-tap layout | 1.3 "the default layout pick"; 2.4 "the wall's default picks"; 2.2 per level | 2.2 → 2.4 only |
| X9 | An audience's version of a word | 3.3.9 "what each audience reads"; 3.3.7 "each block's content in every language" | none |
| X10 | Term page | 4.6 "Term page"; 8.2 "its small page" | none |
| X11 | Search synonyms | 3.3.1 keywords; 8.2 synonyms; 2.6 keyword fields | 2.6 → 8.2 only |
| X12 | Icons | 1.2 icons; 2.4 marker symbols; 2.1 category icon (§9: never checked) | none |
| X13 | The wall's look and mode | 1.2 edits `D.wall.theme` (DC30); a wall-level pick belongs to 3.1 by the rule | none |
| X14 | Picture or media rows' looks | 4.3 "elements' looks" (the glossary's own example is "picture row"); 5.2 (DC5: media element styles move here) | 4.3 → 5.2 "media looks", undefined |
| X15 | A remark about one place | 7.4 "tips, remarks"; 3.3.8 per-place jokes and game words | none |

### A.4 · Marks [D] [I] [V] [R]

- **1.3 Screens [I]** holds On tap's looks, which are **[D]**. An instance branch owns definitions.
- **Guide [D] + [R]** also holds instances: the guide's own lines (content) and its music and recordings (media, which are instances).
- Unmarked:
  - the App and Library tabs;
  - 5.3 Framework stock (read only);
  - 5.4 Wall Kits (a set of copies: neither [D] nor [I]).
- **V8** is listed as a view but "edits in place its picks: they are the audience's own (a home…)". That contradicts §1.6 rule 1, "a view stores nothing". V8 is really [R] shown as a list.
- **V3** lives "on every look, layout, component, file and term", which contradicts §1.6 rule 4, "each view lives in one tab". It is a widget, not a view.
- **V6 Hints** lives in Detail Card, but its task (the guidance) belongs to the Guide. By rule 4 its home is debatable. It is harmless because it stores nothing.
- Call 19 says "each place has a Media foldout (… the Guide)", but §4.7 has **no Media node**: the tracks are in 7.2 and the recordings in 7.1.

### A.5 · Glossary: retired or doubled words still in use

| Word | Glossary says | Still used as |
|---|---|---|
| Preset | retired (→ Look) | 1.1 "guidance preset"; 7.4 "limits and presets" |
| Style | retired (→ Look) | 4.3 "element styles" in its Owns column; "On-tap styles" |
| Look | a named way one kind looks | 1.2 "Look and mode" (a theme), 4.1 "Look (layout, top band)" (card settings), 3.3.3 "Marker look" (a pick) |
| Moments | Moment = wall-wide timeline; "the mascot's moments" | 1.4 "**the moments table**" (feedback events): a fourth meaning, the one DC16 left open |
| Tour | one place's narrated tour | 3.3.4 "**image-tour stops**" (a media kind), which clashes with Route **stop** |
| Element | a UI atom of a block | §1.2 and step 4 "its **UI element**" = any part the phone shows |
| Layout | Block layout (linked rows) | also On-tap layout (a look) and Card › Look › Layout (card settings) |
| Layers | (not in the glossary) | 2.2 marker layers; Today's map layers; EFFECTS' "five layers"; §2.1 "the layers" |
| Panel | a UI surface | 7.2 "guide panel" (DC3 still open) |
| Components (alone) | retired for media | 5.1 "components: Look, Compare…"; 5.4 "looks and components" |

---

## B · The 80 routes through §3 as written

Answers: "1-3 n" means questions 1 to 3 were answered no; "8 Y" means question 8 was answered yes (the first yes ends the route). The §4 column is what the per-tab tables say.

| # | Item to add | Answers | Tree's node | §4 says | Verdict |
|---|---|---|---|---|---|
| 1 | A new audience, "Grandparents", with its picks | 1 n · **2 Y** (the visitor picks Who's exploring) | 1.3 Settings and You | 1.1 Profiles | DISAGREES |
| 2 | The kids audience picks "3D viewer · Kids" | 1-9 n · 10: the audience, every wall → App | App (1.1) | 1.1 | OK |
| 3 | A theme colour token, "accent-warm" | 1-5 n · 6 Y (the theme) | 1.2 | 1.2 | OK |
| 4 | A toggle style, "Pill" | 1-5 n · 6 Y (UI component) | 1.2 | 1.2 | OK |
| 5 | A new UI component kind: a segmented control | **1 Y** (a new kind → code) or 6 Y → 1.2 | code or 1.2 | 1.2 owns each UI component's foldout | TWO-WAYS |
| 6 | An icon, "audio guide", for the action bar | 1-7 n · **8 Y** (a file) → "the place it was made for": none (App media only with several walls) | no place / wall Media | 1.2 icons | DISAGREES |
| 7 | A display font for headings | 1-7 n · 8 Y (a file) → no home fits | — | 1.2 Type? 2.3 Fonts? | NO-NODE |
| 8 | A scrim value (the darkness under text on photos) | 6 Y, but which kind: Panel (1.2), hero top band (4.1), picture row (4.3), picture viewer (5.2)? | four candidates | — | TWO-WAYS |
| 9 | A visitor Settings row, "Subtitles always on" | 1 n · 2 Y | 1.3 Settings and You + default at the player look (5.2) | same | OK |
| 10 | A new onboarding screen, "Point at the wall" | 1-9 n · 10: screens → App | 1.3 Onboarding | 1.3, but 7.4 owns walkthroughs and first pages, 1.1 holds `D.app.onboarding` | TWO-WAYS |
| 11 | A haptic, "found it", for hunts | 6: a named haptic? no domain listed · 10: every hunt → no row, or App | 1.4 "moments table" or 6.2 | — | TWO-WAYS |
| 12 | A page-turn sound for every card | 8 Y (a file): no home · or 10 → every card → 4.1 Sound | 4.1 or 1.4 | X3 | TWO-WAYS |
| 13 | The cap on loops in view, 3 → 2 | **1 Y** ("a fixed rule a build check holds") or 10 → App | code or 1.5 | 1.5 | TWO-WAYS |
| 14 | The Essential pack's size, at most 50 MB | 1-9 n · 10 → App | 1.5 | 1.5 | OK |
| 15 | An Explore menu entry, "Today's map" | 10 → App screens | 1.3 Explore menu | 1.3 | OK |
| 16 | The souvenir photo's frame (label and credit layout) | 8 Y for its frame image → no home on a one-wall app · 10 → 1.3 Capture and share | — | 1.3 (planned) | NO-NODE |
| 17 | "Place it in your room" allowed for the Paço model | 2 n (the author allows it) · 6? a declared property of "3D viewer" (5.2)? · 8? component configuration (3.3.4)? · 1.3 Main AR? | three candidates | — | TWO-WAYS |
| 18 | The "Where am I" pointer's style | 6 Y: a UI component (1.2) or the screen (1.3 owns "pointing")? | 1.2 or 1.3 | — | TWO-WAYS |
| 19 | A new gesture, "two-finger rotate" | 1 Y (a gesture cue) | code | code | OK |
| 20 | The app-wide drag threshold for swipes | 1-9 n · 10 → App, but no section owns touch | — | — | NO-NODE |
| 21 | **The wall's** default On-tap layout (app-level versus wall-level) | 6 n (a pick) · 10: every marker → Global Scene 2.4; but 1.3 owns "the default layout pick" | 2.4 or 1.3 | X8 | TWO-WAYS |
| 22 | This wall's look and mode (app-level versus wall-level) | 6 Y (the theme) → 1.2; or 10: one wall → Places › the wall | 1.2 or 3.1 | X13 | TWO-WAYS |
| 23 | A category, "Religious buildings" | 1-9 n · 10: every marker → Global Scene | 2.1 | 2.1 | OK |
| 24 | A named label look, "Gold serif label" | 6 Y ("a marker → Global Scene › Markers") | 2.4 | 2.3 owns label typography | DISAGREES |
| 25 | A marker effect look, "Breathing glow" | 6 Y | 2.4 | 2.4 | OK |
| 26 | A marker effect kind, "Sparkle trail" | 1 Y | code (+ looks in 2.4) | same | OK |
| 27 | A look used by one POI only: "Point · Gold large" | 6 Y (E1) | 2.4 | 2.4 | OK |
| 28 | The Search box's placeholder, "Search tiles…" (a word inside a component) | 4 Y → "its UI element's Aa": which element? | 2.6, 1.2 or 1.3 | X1 | TWO-WAYS |
| 29 | The measured alignment error (developer, ships in Unity) | 3 Y → "the owning tab's Preview & Test, LAB ONLY" | GS has no such node | 2.7, not LAB ONLY | DISAGREES |
| 30 | The Immersal map id | 1-9 n · 10: one wall | 3.1 | 3.1 | OK |
| 31 | A georeference point | 9 Y | Places (3.1) | 3.1 | OK |
| 32 | A hunt zone, "Upper frieze" (line) | 9 Y (E5) | 3.2 | 3.2 | OK |
| 33 | A new image of the Castelo | 8 Y → made for the Castelo | 3.3.4 | 3.3.4 | OK |
| 34 | The Paço 3D model's hotspot captions (words inside a component) | 4 Y → its content field, in the component | 3.3.4 | 3.3.4 | OK |
| 35 | The Paço's audio, made for the POI, **later used by** the Baroque walk's stop page | 8 Y → "made for" the Paço (3.3.4); §1.1 and §1.5: a second owner → move up to the wall (3.1) | 3.3.4 or 3.1 | S3, S4 | TWO-WAYS |
| 36 | The Paço model also shown on the Torre's card (two places) | 8 Y → the Paço; the rule → the wall, or "the zone that holds both" (undefined) | 3.3.4, 3.2 or 3.1 | S2, S4 | TWO-WAYS |
| 37 | The Castelo's "The Story" text in Portuguese | 4 Y → content field | 3.3.7 | 3.3.7 | OK |
| 38 | A POI's English name, "The Ribeira Palace" | 4 Y | 3.3.1 | 3.3.1 | OK |
| 39 | The Castelo's animation on the wall, when in view | 9 Y (placement on the wall) | 3.3.5 | 3.3.5 | OK |
| 40 | The kids' version of the Castelo's story text | 4 Y → "its content field": the block (3.3.7) or Audiences (3.3.9)? | 3.3.7 or 3.3.9 | X9 | TWO-WAYS |
| 41 | A quiz question about the Paço, also asked by a quiz rally | 4 Y (no node) · 10: users = the Paço's tour + the rally → the wall | Places › the wall | 3.3.8 Questions (D12) | DISAGREES |
| 42 | A quiz question comparing the Paço and the Torre | 10: users = two POIs → the wall; no bank above a POI | — | — | NO-NODE |
| 43 | A remark that fires only at the Paço ("Look up at the ceiling!") | 4 Y → its field: a Guide item (7.4) or the place's script (3.3.8)? | 7.4 or 3.3.8 | X15 | TWO-WAYS |
| 44 | A custom symbol icon for one POI (a definition and an instance) | 8 Y (a file) → 3.3.4? · or a declared property, 3.3.3 · or the symbol set, 2.4 | three candidates | X12 | TWO-WAYS |
| 45 | A card starter saved from the Castelo's card (an instance becomes a definition) | 7 Y (E2) | 4.5 | 4.5 | OK |
| 46 | A new block kind, "Timeline" | 1 Y → code, "help only" | code | 4.3 holds its defaults and declared properties (worked example 12) | TWO-WAYS |
| 47 | A block template, "Then-and-now pair" | 7 Y | 4.5 | 4.5 | OK |
| 48 | A block layout, "Chapter opener" (linked) | 6 Y (a card part) | 4.3 | 4.3 | OK |
| 49 | A picture-row look, "rounded, caption below" | 6 Y: a card part (4.3) or a media kind (5.2, DC5)? | 4.3 or 5.2 | X14 | TWO-WAYS |
| 50 | An edge, "Azulejo border divider" | 6 Y | 4.4 | 4.4 | OK |
| 51 | A new card control, "Share" | 1 Y (a new control kind → code) or 10 → every card → 4.6 | code or 4.6 | 4.6 | TWO-WAYS |
| 52 | A Navigation Bar option, "labels under icons" | 6/10: the card's control (4.6) or the navigation component (1.2)? | 4.6 or 1.2 | X2 | TWO-WAYS |
| 53 | The Open Row's default word, "Read more" | 4 Y → the Open Row's Aa | 4.6 | 4.6 | OK |
| 54 | A page template for route stops | 7 Y | 4.5 | 4.5 | OK |
| 55 | A Lab-only row: "grid overlay on the demo card" | 3 Y | 4.0 | 4.0 | OK |
| 56 | A See it as topic, "1755 earthquake" | 10 → a wall vocabulary (E7) | 4.7 | 4.7 | OK |
| 57 | A licence-expiry field on every media record | 1 Y (record schema = code, "help only") | code | 3.3.4 record + 5.1 chip | TWO-WAYS |
| 58 | An audit: "media with no credit line" | 1-9 n · 10: every medium of the wall → "the wall" | Places › the wall | 5.1 All media [V] | DISAGREES |
| 59 | A 3D look for kids, "3D viewer · Kids" | 6 Y (a media kind) | 5.2 | 5.2 | OK |
| 60 | A Wall Kit, "Lisbon baroque" | 7 Y (copied) | 4.5 | 5.4 | DISAGREES |
| 61 | A wall-wide night effect, "Warm dusk" at 19:00 over every window | 6 Y (the first yes: its look) | 5.2 only; the use (3.1 On the wall) and its time cue are lost | 5.2 + 3.1 | TWO-WAYS |
| 62 | Today's map's historical layers | 8 Y (component configuration) → made for the wall | 3.1 Media | 3.1 | OK |
| 63 | A route across two walls (app-level versus wall-level) | 10: one route → Experiences | 6.1 | 1.6 owns "App-level routes" | TWO-WAYS |
| 64 | A route stop's page-only audio | 8 Y → the route | 6.1 | 6.1 | OK |
| 65 | A route stop's guide line | 4 Y → its field | 6.1 | 6.1 | OK |
| 66 | Default scoring for **every** quiz rally | 10: every rally → no row | — | — | NO-NODE |
| 67 | A Moment, "1755 earthquake" | 10: one moment | 6.3 | 6.3 | OK |
| 68 | A mascot tip, "Tap the tiles to hear them" | 4 Y → its Guide item | 7.4 | 7.4 | OK |
| 69 | A German voice (which voice speaks German) | 10 → Guide 7.1 voice sets; or 8.1 "Ready for visitors: voices" | 7.1 or 8.1 | X7 | TWO-WAYS |
| 70 | The mascot's kids outfit (a look) | 6 Y, but step 6 lists no mascot domain | — | 7.1 "look" | NO-NODE |
| 71 | A new guide music track | 8 Y → "the Guide" | Guide (no Media node) | 7.2 holds tracks; call 19 promises a Guide Media foldout | DISAGREES |
| 72 | A tour mini-game rule: "3 tries to guess the tile" | 10 → the mascot | 7.3 | 7.3 | OK |
| 73 | A Lab row: "Simulate a visit at 18:00" | 3 Y | 7.6 | 7.6 | OK |
| 74 | A developer row in Places: "show each POI's anchor error" | 3 Y → Places has no Preview & Test | — | — | NO-NODE |
| 75 | A Lab row in the Library: "fake a slow network for packs" | 3 Y → the Library has no Preview & Test | — | — | NO-NODE |
| 76 | A new language: Japanese | **2 Y** (the visitor picks the language) | 1.3 Settings and You | 8.1 | DISAGREES |
| 77 | A locale: pt-BR beside pt-PT | 2 Y | 1.3 | 8.1 | DISAGREES |
| 78 | A shared Term, "azulejo", with synonyms | **4 Y** (a word) → "its content field": which? Step 5 is never reached | no node | 8.2 | TWO-WAYS |
| 79 | A search synonym for one POI only ("Palace" = the Paço) | 4 Y or 5 Y → 8.2 Terms; or 3.3.1 keywords | 8.2 or 3.3.1 | X11 | TWO-WAYS |
| 80 | A Texts check filter, "Missing in Japanese" | 1-9 n · 10: every word of the wall → "the wall" | Places › the wall | 8.3 [V] | DISAGREES |

**Coverage:**
- App: 1-22.
- Global Scene: 23-29.
- Places: 30-45.
- Detail Card: 46-56.
- Library: 57-62.
- Experiences: 63-67.
- Guide: 68-73.
- Lab and developer rows: 55, 73, 74, 75 (and 29).
- Languages & Terms: 76-80.

**Tally:**

| Verdict | Count | Items |
|---|---|---|
| OK | 35 | 2, 3, 4, 9, 14, 15, 19, 23, 25, 26, 27, 30, 31, 32, 33, 34, 37, 38, 39, 45, 47, 48, 50, 53, 54, 55, 56, 59, 62, 64, 65, 67, 68, 72, 73 |
| TWO-WAYS | 26 | 5, 8, 10, 11, 12, 13, 17, 18, 21, 22, 28, 35, 36, 40, 43, 44, 46, 49, 51, 52, 57, 61, 63, 69, 78, 79 |
| DISAGREES | 11 | 1, 6, 24, 29, 41, 58, 60, 71, 76, 77, 80 |
| NO-NODE | 8 | 7, 16, 20, 42, 66, 70, 74, 75 |

---

## C · The fixes (the minimal change for each failure)

| Fix | Kind | The change | Fixes items | Also closes |
|---|---|---|---|---|
| F1 | new question (first) | **Q0 · "Is it more than one thing? Split it into its parts: the kind (code), its look, its content (files and words), its use (Media here), the visitor's offer, a rule. Route each part."** | 61, 57, 9 | S18 |
| F2 | reworded question | Step 1 becomes **"Is it code with no value an author sets (a kind, a cue, a gesture, a record field's schema)? → code. If the author sets defaults or values for it, route those on."** "A fixed rule a build check holds" now means a rule with no editable value. | 5, 13, 46, 51, 57 | S8, S9 |
| F3 | new question | **"Is it a check, list or bulk task across many homes that stores nothing?" → the view of its task's domain (§1.6 table: V1 8.3, V2 5.1, V4 3.1, V5 Guide, V6 4.6, V7 6.2). A new view is added to that table.** | 58, 80 | S12 |
| F4 | new nodes + sharper leaf | Every tab gets one test node, "Preview & Test" (0.x): App 1.0, Places 3.0, Library 5.0, Experiences 6.0, L&T 8.0. Global Scene's 2.7 keeps its name. Each row is marked **LAB ONLY** or **DEV** (developer rows that ship in Unity). Free colours and the mascot's model tools move under their tab's test node, or are named as exceptions. | 29, 74, 75 | S11 |
| F5 | reworded question | Step 2 becomes **"Is it the visitor's switch itself: the row on the phone, not the options it picks among?"** The options (languages, audiences, voices, text steps) are routed by their own questions. | 1, 76, 77 | S10 |
| F6 | reordered | The language-and-term question comes **before** the word question, and reads **"Is it a language, a locale, or a term (a glossary word or search synonym) used by more than one place?"** A synonym for one POI → its Identity keywords (3.3.1). | 78, 79 | S14, X11 |
| F7 | tie-break on the word question | **"A word lives with its holder: route the holder, then put the word there, in every language.** A UI component's default word lives at its definition's Aa. A screen, block or control that changes it sets a declared content property at the instance. An audience's version of a place's word lives in that place's Audiences (3.3.9), shown beside the base field. A file's credit and label live in its record (3.3.4). A screen only shows them." | 28, 40 | S13, X9 |
| F8 | tie-break: screen-only components | **"A UI part used on one screen only is defined on that screen (1.3), with its options and Aa. A part used on several screens or in cards is defined in 1.2. Search and filters are Global Scene's (2.6), and 1.3 shows where they sit."** This is the lowest-owner rule applied to UI. | 18, 28 | X1 |
| F9 | completed list on the look question | The look question's list adds: marker label → **2.3**; card sheet and top band → **4.1**; card control variant → **4.6**; the mascot's look → **7.1**; a named sound or haptic → **1.4**; a row that shows a media file or component → **5.2**, a text or layout row → **4.3**. The glossary's "picture row" example for Element becomes "caption row". | 24, 49, 70, 11 | S15, X14 |
| F10 | sharper boundary sentences | Three sentences: (a) **1.2:** "A raw value used by several components (scrim strength, shadow, blur, motion timing, touch thresholds) is a token here; a component's choice among tokens is its look." Rename "depth and motion" to **"depth, motion and touch"**. (b) **4.4:** "named card-part motions only; timing tokens → 1.2". (c) **1.4 "moments table"** → **"feedback events"**: a game, card or screen picks a named feedback event and never defines one. | 8, 20, 11 | X4, glossary |
| F11 | sharper boundary sentence | **4.1 Sound:** "which named sound from 1.4 the card plays on each card event (a pick); the sound itself → 1.4". | 12 | X3 |
| F12 | new branch on the file question | Before "its home": **"Is it an asset of the app's interface: an icon, a font, a UI sound, a screen's own image? → the App node that draws it: icons and fonts → 1.2 (Icons; Type), UI sounds → 1.4, a screen's own image → that screen in 1.3. Marker symbols → 2.4. A one-off symbol made for one POI → that POI's Media, picked in 3.3.3 as its declared icon."** | 6, 7, 16, 44 | S16, X12 |
| F13 | definition of "users" (rule §1.1, file question) | **"Users are the places that show or play it. Experiences, the Guide, audiences and views that read a place's thing are readers. They never move it up. Only a second place does. A new item's home is the lowest place holding every place that uses it. An existing item's home stays where it is until the author moves it (D15), and meanwhile it shows 'Outside its home'. A zone holds a POI only when the POI's position lies inside the zone's shape."** | 35, 36, 41 | S2, S3, S4 |
| F14 | new node | **3.1 The wall › Questions:** the bank for questions about several places. Rallies read it too (V7). | 42 | — |
| F15 | sharper boundary sentence | **3.3.8:** "a line about one place, whatever triggers it (step, remark, joke), lives in that place's Guide script. 7.4 owns the guide's rules and the lines no single place owns." | 43 | X15 |
| F16 | sharper boundary sentence | **"A per-component on/off of a kind's feature (Place it in your room, autoplay) is the component's configuration (D9) → its home's Media. How it looks → 5.2. The visitor's button → 1.3 Main AR screen."** | 17 | — |
| F17 | app-versus-wall tie-break (last question) | **"If each wall may have its own value, the value lives at the wall: in Places › the wall, or in its domain tab's wall defaults (2.4 for markers). App holds only the app default and what must be the same on every wall (policy, the visitor gate, screens)."** 1.3 never owns: "a wall's or a level's default On-tap pick (→ 2.4, 2.2)". **1.2:** "the wall's pick of look and mode is edited here while there is one wall (DC30); with a second wall, in Places › the wall". | 21, 22 | X8, X13, S17 |
| F18 | sharper boundary sentence | **4.6** owns the card's own controls (its Navigation Bar = the section bar). **1.2 navigation** = the app's navigation component. **"If 1.2 declares the option, the card sets it in 4.6. If not, add it to 1.2 as a declared property, then set it in 4.6"** (two parts, F1). | 52 | X2 |
| F19 | sharper boundary sentence | **1.3 Onboarding** owns the screens before the wall is found: their order, pictures and words. **7.4** owns what the mascot says, on any screen. **1.1** owns Who's exploring only (`D.app.onboarding` is split accordingly). | 10 | X5 |
| F20 | E2 amended + new mark | **E2:** "Templates of cards, blocks and pages live in Detail Card › Templates. **Wall Kits** (sets of looks and media copied onto a wall) live in Library › Wall Kits." Step 7 names both. | 60 | S6 |
| F21 | new node | **7.0 Guide › Media** (the Guide's home, `media/guide/`): the music tracks and voice recordings. 7.1 and 7.2 pick from it. This matches call 19. | 71 | A.4 |
| F22 | new node + row in the last question's table | **6.0 Shared rules** (defaults for every route, and for every game of a type: scoring, found-by distance). The last question's table gains the row **"every route or every game of a type → 6.0"**. One route, game or moment, or a setting of one, → Experiences › it. | 66, 63 | S17 |
| F23 | sharper boundary sentences | **1.6:** "App-level routes" are a **[V]** list of the routes in 6.1 stored in `app.json`, linking to their home. **8.1:** "Ready for visitors" only reads whether a language has a voice. The voices themselves → **7.1**. | 63, 69 | X6, X7 |

**Housekeeping fixes (not needed for any item, needed for the structure):**
- **S1:** §1.1's domain list should read "media → the place it was made for; media **looks** → the Library".
- **S5:** E7 names each vocabulary's home explicitly: categories 2.1, levels 2.2, badge categories and outline levels 2.4, Terms 8.2, topics 4.7. A new vocabulary lives in the tab whose feature it was made for.
- **S7:** with a second wall, "Move to App" applies to looks too. A future App › Looks node is needed, or each domain tab gets an "On every wall" group.
- **A.3:** fill the missing "never owns" cells.
- **A.4:**
  - mark 1.3 as [I] + [D] (On tap's looks);
  - mark 5.3 as read only;
  - mark 5.4 as copies;
  - reclassify V8 as [R] shown as a list;
  - call V3 a widget, not a view.
- **A.5:** retire "preset" (1.1, 7.4) and "style" (4.3). Rename 4.1's "Look" to "Layout and top band". Rename "image-tour stops" to "image-tour **points**". Add "layer" to the glossary (marker layers only; Today's map's are "map sheets" or similar).

---

## D · The 45 failures, re-routed with the fixes

The new question order is the one in §E.2. The first yes ends the route.

| # | Item | New answers | Node | Single? |
|---|---|---|---|---|
| 1 | Audience "Grandparents" | Q4 n (it is an option, not the switch) · … · Q14 App: one audience on every wall | 1.1 | Yes |
| 5 | Segmented control | Q1: the code is code; its Editor foldout (options, declared properties, Aa) is routed on · Q7 Y (used on several screens and in cards) | 1.2 (+ code) | Yes |
| 6 | Action bar icon | Q10 Y (a UI asset: icon) | 1.2 Icons | Yes |
| 7 | Heading font | Q10 Y (a font) | 1.2 Type | Yes |
| 8 | Scrim value | Q8: a raw value several components use → token (F10a) | 1.2 Depth | Yes |
| 10 | Onboarding screen | Q14 → App; F19: a screen before the wall is found | 1.3 Onboarding | Yes |
| 11 | "Found it" haptic | Q8 Y (a named haptic) → 1.4; the hunt picks the feedback event (F10c) | 1.4 | Yes |
| 12 | Page-turn sound | Q0 split: the sound → Q10 Y (UI sound) → 1.4; the card's pick → 4.1 (F11) | 1.4 / 4.1 pick | Yes, per part |
| 13 | Loops cap 3 → 2 | Q1 n (the author sets the value) · Q14: what plays at once → App | 1.5 | Yes |
| 16 | Souvenir frame | Q10 Y (a screen's own image) | 1.3 Capture and share | Yes |
| 17 | Place it in your room, for the Paço | F16: a per-component on/off → Q11 Y (component configuration) | 3.3.4 | Yes |
| 18 | Where-am-I pointer style | F8: used on one screen | 1.3 Main AR screen | Yes |
| 20 | Swipe threshold | F10a: a touch token | 1.2 (depth, motion and touch) | Yes |
| 21 | The wall's default On-tap layout | Q14, F17: each wall may differ → the wall's marker defaults | 2.4 | Yes (the app default stays in 1.3) |
| 22 | This wall's look and mode | F17: one wall today → edited in 1.2 (DC30); with two walls → 3.1 | 1.2 now | Yes (one fact: the wall count) |
| 24 | Gold serif label | Q8 Y, F9: marker label | 2.3 | Yes |
| 28 | Search box placeholder | Q6 Y → holder: the Search box → F8: Global Scene's | 2.6 Aa | Yes |
| 29 | Measured alignment error | Q3 Y → Global Scene's test node, marked DEV | 2.7 | Yes |
| 35 | Paço audio, later on a route page | F13: the route is a reader → stays | 3.3.4 | Yes |
| 36 | Paço model on the Torre's card | F13: an existing item stays until moved; badge "Outside its home"; Move up offers the wall, or a zone only if both lie inside it | 3.3.4 now | Yes (one fact: has it been moved?) |
| 40 | Kids' story text | Q6 Y, F7: an audience's version | 3.3.9 | Yes |
| 41 | Paço question, also in a rally | F13: the rally is a reader · Q6 Y → holder: the Paço's question bank | 3.3.8 | Yes |
| 42 | Question comparing two POIs | F13: users = two places → the wall · F14 | 3.1 Questions | Yes |
| 43 | Paço-only remark | Q6 Y → holder by F15: the place's script | 3.3.8 | Yes |
| 44 | One POI's custom symbol | Q10, F12: a one-off made for one POI → its Media; the pick in 3.3.3 | 3.3.4 file, 3.3.3 pick | Yes, per part |
| 46 | Block kind "Timeline" | Q1: code; its defaults route on · Q14: every card | code + 4.3 | Yes |
| 49 | Picture-row look | Q8 Y, F9: a row that shows media | 5.2 | Yes |
| 51 | Card control "Share" | Q1: code; its foldout routes on · Q14: every card | 4.6 | Yes |
| 52 | Navigation Bar labels | F18: is it declared by 1.2? If yes → set in 4.6; if not → declare it in 1.2, then set it in 4.6 | 4.6 (+ 1.2) | Yes (one fact: is it declared?) |
| 57 | Licence-expiry field | Q0 split · Q1: the schema is code · the value per file → Q11 → its home's record · the chip → Q2 → V2 | 3.3.4 value; 5.1 chip | Yes, per part |
| 58 | Audit "no credit line" | Q2 Y (stores nothing, across homes) | 5.1 | Yes |
| 60 | Wall Kit | Q9 Y, F20 | 5.4 | Yes |
| 61 | Warm dusk at 19:00 | Q0 split: the kind → Q1 code (it exists); the look → Q8 → 5.2; the use and its time cue → Q12 (placement) → 3.1 On the wall | 5.2 + 3.1 | Yes, per part |
| 63 | Route across two walls | Q13 · F22: one route → Experiences; F23: 1.6 is a view | 6.1 | Yes |
| 66 | Default scoring for every rally | F22 | 6.0 Shared rules | Yes |
| 69 | German voice | F23 | 7.1 | Yes |
| 70 | Mascot kids outfit | Q8 Y, F9: the mascot's look | 7.1 | Yes |
| 71 | Guide music track | Q11 Y → the Guide's home, F21 | 7.0 Media | Yes |
| 74 | Places developer row | Q3 Y, F4 | 3.0 Preview & Test (DEV) | Yes |
| 75 | Library Lab row | Q3 Y, F4 | 5.0 Preview & Test (LAB ONLY) | Yes |
| 76 | Japanese | Q4 n · Q5 Y | 8.1 | Yes |
| 77 | pt-BR | Q5 Y (a locale) | 8.1 | Yes |
| 78 | Term "azulejo" | Q5 Y (now before the word question) | 8.2 | Yes |
| 79 | Synonym for the Paço only | Q5 n (one place only) · Q6 Y → holder: the POI's keywords (F6) | 3.3.1 | Yes |
| 80 | Texts check filter | Q2 Y | 8.3 | Yes |

**Regression check:** the 35 OK items were run again through the new order, and each lands on the same node as before. The checks that could have moved one:
- **Q2 (views):** none of the 35 stores nothing. Item 2's audience picks are stored: V8 is reclassified as [R].
- **Q4 (the visitor's switch):** item 9 still lands in 1.3.
- **Q10 (UI assets):** items 33 and 62 are place media, not interface assets.
- **F13 (users):** item 64 is the route's own page-only media.
- **E7 sharpened:** item 56 still lands in 4.7.

---

## E · The determinism score

| | Single landing | Share |
|---|---|---|
| **Before** (§3 as written) | 35 / 80 | **44 %** (26 TWO-WAYS, 11 DISAGREES, 8 NO-NODE) |
| **After** (F1-F23) | 80 / 80 | **100 %** |

**Caveat:** four items (22, 36, 52, and 21 for the app default) give one answer only after the agent checks one fact:
- the number of walls;
- whether the item has been moved;
- whether the option is declared.

The answer is deterministic, but it depends on state. If those four count as soft, the score after is 76 / 80 (95 %).

Five fixes create new nodes (F4's test nodes, F14, F21, F22) or move a decision (F17 against DC30). Those need the developer's acceptance, since call 19 has already accepted the tree.

### E.1 · The ten worst failures and their fixes

| Rank | Failure | Items | Fix |
|---|---|---|---|
| 1 | Step 2 catches languages, locales and audiences | 1, 76, 77 | F5: "the visitor's switch itself, not its options" |
| 2 | No question reaches a view: audits and filters land on Places › the wall | 58, 80 | F3: a view question |
| 3 | "Users" is undefined: a rally keeps the question, a route moves the media up; made-for versus lowest owner | 35, 36, 41 | F13: readers never move a home; current home until moved; zone containment |
| 4 | Step 3's "Preview & Test" exists in 2 of 8 tabs | 29, 74, 75 | F4: one test node per tab, LAB ONLY versus DEV |
| 5 | Step 1 swallows code that has Editor rows, and editable policy values | 5, 13, 46, 51, 57 | F2: "code with no value an author sets" |
| 6 | No app-wide home for interface assets on a one-wall app | 6, 7, 16, 44 | F12: a UI-asset branch → 1.2 / 1.4 / 1.3 |
| 7 | Step 6's look list is incomplete (labels, mascot, sounds, card controls, media rows) | 24, 49, 70, 11 | F9: complete the list |
| 8 | Compound requests stop at their first yes | 61, 57, 12 | F1: Q0 "split it first" |
| 9 | App-level versus wall-level defaults claimed by both | 21, 22 | F17: per-wall values live at the wall; App holds the app default and must-be-equal rules |
| 10 | Step 4 is a pointer, shadows Terms, and never settles definition versus instance words | 28, 40, 78, 79 | F6 (reorder) + F7 (word tie-breaks) + F8 (screen-only parts) |

### E.2 · The proposed final decision tree (questions only)

0. Is it more than one thing? Split it into its parts (kind, look, content, use, the visitor's offer, rule), and route each part.
1. Is it code with no value an author sets (a kind, a cue, a gesture, a record field's schema, a fixed rule)? If the author sets defaults or values for it, route those on.
2. Is it a check, list or bulk task across many homes that stores nothing?
3. Is it a Lab-only or developer-only tool?
4. Is it the visitor's switch itself (the row on the phone, not the options it picks among)?
5. Is it a language, a locale, or a term (a glossary word or search synonym) used by more than one place?
6. Is it a word? (Route its holder; a component's default word lives at its definition, an instance's change is a declared property, an audience's version lives in the place's Audiences, a file's credit lives in its record.)
7. Is it the visitor-facing UI part of exactly one screen, or of several screens and cards?
8. Is it a named look of one kind, or a raw token several components use (edit once, all change)? Which domain draws it: marker, marker label, card part, card control, On tap, UI component or token, media, mascot, sound or haptic?
9. Is it a ready-made arrangement copied when applied: a card, block or page template, or a Wall Kit?
10. Is it an asset of the app's interface (an icon, a font, a UI sound, a screen's own image)?
11. Is it a file, or a file plus its own content and configuration? Which places use it? (Readers such as routes, games, the Guide and audiences do not count. An existing item stays where it is until it is moved up.)
12. Does it have a position on the wall?
13. Is it a route, game or moment, a setting of one, or a rule shared by every route or every game of a type?
14. Otherwise: list the places and systems that use it, and take the lowest common owner. If each wall may have its own value, it lives at the wall; App holds only the app default and what must be the same on every wall.
