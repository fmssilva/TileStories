# The TileStories Editor index (version 2, 2026-11-17)

The map of the merged TileStories Editor: every tab, section and row, with one home each.
Use it before you add anything to the Editor. Each thing has exactly one home. Every other place shows it as a reference with "Edit ›".

**Version 2** (2026-11-17) consolidates six audits of version 1 (`research/editor_index_audit/A1`-`A6`). Changes from version 1:
- **A new decision tree** (§3, questions Q0-Q14). It is A5's proposal plus the other audits' fixes. Each question ends in one node, or in a sub-rule that ends in one node.
- **Every item the audits found not OK now has one home** (§5, with the audit numbers). 305 items are placed directly. 37 wait for a decision and have a provisional home.
- **The rule is sharper** (§1): users versus readers, look assets, the parts of a media item, the app-versus-wall tie-break.
- **The glossary resolves every collision the audits found** (§2.3).
- **A new table, "Planning text superseded"** (§5.6), so builders stop following old homes.
- **Citation errors fixed** (§9.1).
- **11 open decisions, D18-D28** (§6.2). Anything that adds a node, reverses an accepted decision or changes a tab's role is written there as **PROPOSED**, never applied. What v2 applied directly is listed in §6.1.

**Sources read** (read only, 2026-11-17):
- version 1 of this file;
- the six audits: A1 (the merged Lab's Editor, B, 181 items), A2 (the frozen World Editor Lab, W, 314 items), A3 (Unity's POI Editor, 155 items), A4 (planned and future features, 96 items), A5 (the decision tree, 80 items, fixes F1-F23), A6 (15 ambiguities found while building the mock v3);
- `../_4.2_Lab_Merge_Plan.md` §2 and §5 (calls 4, 7, 10, 11, 13-19);
- `research/EFFECTS_ORGANISATION.md` §1, §5, §7, §8.

The code was not re-read for version 2. New file:line citations come from the audits, which read the code on 2026-11-17.

**Marks:**
- **From:** B, W, U, M (the mock) or **new**.
- ✱ **duplicate:** two places own the same thing. ⚡ **conflict:** one thing is split, or one word names two things.
- **(guess)** marks an inference, not something read in code or a decision.
- **PROPOSED (Dn)** marks a node or a move that waits for the developer's decision Dn (§6.2). The text says where the item lives until then (its **provisional home**).
- **D1-D28** are decisions (§6). **E1-E8** are the rule's exceptions (§1.3). **V1-V8** are the cross-cutting views (§1.6).
- **[D]** a definition branch, **[I]** an instance branch, **[V]** a view, **[R]** rules (§1.4).
- **LAB** a row only the Lab has. **DEV** a developer row that also exists in Unity (it never ships to visitors).
- **A1 #12** means item 12 of audit A1. **F7** means A5's fix 7 unless another audit is named.

Paths: `B:` is `proj_guides/_4.2_TileStories_Lab/lab_src/src/`, `W:` is `proj_guides/_4.1.2_Prototype/lab_src/js/`,
`U:` is `TileStories/Assets/Framework/Editor/POIEditor/`, `M:` is the mock file. `Runtime/…` and `R:` are under `TileStories/Assets/Framework/`. `WCD` is `R:Core/WallConfigData.cs`, `CCD` is `R:Core/CardConfigData.cs`.

---

## 0 · The tree at a glance (the target)

The eight tabs and their order were accepted on 2026-11-17 (D2 + D7, call 19). Version 2 keeps them. PROPOSED nodes are marked.

**0 · Editor tools** (outside the tabs; a numbered node is PROPOSED, D18) · Undo / Redo, the wall picker and Save, the profile bar, the preview bar, the Scene view, the steps and accordion bars, Find, Unity's developer chrome

1. **App** · the app around every wall
   1. Profiles [R] · audiences, visit lengths, interests (the rule); each one's named picks
   2. Design system [D] · the theme per mode (colour, type, spacing and shape, depth, motion and touch); fonts and UI icons; the UI components shared by several screens or by screens and cards, each with options, declared properties, words (Aa) and demo; Free colours (LAB). The wall's theme picks are edited here while D23 is open.
   3. Screens [I] + On-tap looks [D] · Start, Onboarding (owner of the first run: D28), Main AR screen, On tap (with **its looks** [D]), Explore menu, Settings and You, Capture and share (planned), **Album (PROPOSED, D21)**
   4. Sound and haptics [D] · UI sounds, haptics, feedback events, the audio mix
   5. Policy [R] · what plays at once, device tier and comfort, the visitor gate (read only), the second reviewer, the pack budgets (**the packs themselves: PROPOSED → 5.5, D22**)
   6. On every wall [I] · App-level Media here; App media (several walls only); cross-wall routes [V]; **App-level looks (PROPOSED, D27)**
2. **Global Scene** [D] · the wall's marker system: what every marker shares
   1. Categories (and their interest labels)
   2. Hierarchy Levels (layers, picks, each level's own declared values)
   3. Labels, Text & Fonts (the marker label looks; **Tag looks: PROPOSED, D25**)
   4. Markers · the marker looks, the wall's default picks, badge categories, the condition scale, **Symbols**
   5. Orientation · LOD · Zoom · Displacement
   6. Select, Filter & Search (behaviour, and the finding parts with their Aa)
   7. Test (was "Test & validate")
3. **Places** [I] · one place at a time: the wall, then its zones, then its POIs (and their order)
   1. The wall · identity, Tracking, standing spots, budget, rights, Start from a kit, **Media**, On the wall, Everything on this wall [V]; **Questions (PROPOSED, D19)**; **Theme picks (PROPOSED, D23)**
   2. A zone · its shape, **Media**, On the wall
   3. A POI · 1 Identity, 2 Position and shape, 3 Marker look, **4 Media**, 5 On the wall, 6 Buttons on tap, 7 Card, 8 Guide script (with its Questions), 9 Audiences (**"Audiences and times": PROPOSED, D26**), 10 Lenses
4. **Detail Card** [D] · the design every card and page follows
   0. Test (LAB) · 1. Card · 2. Sections · 3. Blocks · 4. Motion and card effects · 5. Templates · 6. Card Controls · 7. See it as
5. **Library** · the wall's media, across every home
   1. All media [V] · 2. Media looks [D] · 3. Framework stock (read only) · 4. Wall Kits (copied) · **5. Packs, 6. Labels, credits and partners, 7. Authoring (PROPOSED, D22)**
   - help, not a section: the Kinds and cues reference
6. **Experiences** [I] · across places, in an order or with a goal
   **0. Shared rules (PROPOSED, D21)** · 1. Routes · 2. Games (**its Media: PROPOSED, D20**; **Collections: D21**) · 3. Moments
7. **Guide** [D] · the mascot and everything it says or does on its own
   **0. Media (PROPOSED, D20)** · 1. The mascot · 2. The tour · 3. Games on the tour · 4. The mascot speaks up · 5. Ask the mascot · 6. Test (LAB)
   - read only: Lines that play media [V]
8. **Languages & Terms** · the wall's languages and its shared words
   1. Languages [D] · 2. Terms [D] · 3. Texts check [V]

---

## 1 · The ownership rule

### 1.1 · The rule

> A thing lives at the **lowest common owner** of everything that uses it. It is edited there: that is its **home**.
> Every other place shows it as a reference: "Paço · 3D viewer · Edit in the Paço ›".
> When a second owner starts using it, the Editor **offers** to move it up one level ("Move up", one Undo step; accepted, call 19). It is never copied.

**Who counts as a user** (new in v2, F13; A6 #1-#3):
- **Users are places** (a POI, a zone, the wall, the app) that show or play the thing in their own Media here or on their own card.
- **Readers never move a home.** Routes, games, moments, the Guide, audiences and views read a place's things. A route stop that shows the Paço's 3D model, a quiz rally that asks the Paço's questions, a guide line that fires the Paço's animation: the thing stays in the Paço.
- **Links and cues are not users.** A link ("Show it on the wall") is an action of its source Media here (EFFECTS §8.12). A cue says when something plays.
- **A new item's home** is the lowest place that holds every place using it. **An existing item stays where it is** until the author moves it (D15). Meanwhile both places show "Outside its home".
- **Containment:** a zone holds a POI only when the POI's position lies inside the zone's shape. Otherwise the next owner up is the wall.
- **Experiences own only their own things:** a route's or a game's page-only media and words (EFFECTS §8.14).

**Two questions give the home:**
1. **How low?** List the users (places, above), then take the lowest owner that holds them all: block → POI → zone (by containment) → wall → app → framework. EFFECTS §1 says the same for uses: "a use picks a preset at the smallest scope that holds everything it touches" (`EFFECTS_ORGANISATION.md:17`).
2. **Which domain?** At that level, take the tab of the system that draws it:
   - markers, their labels and symbols → Global Scene;
   - cards and pages, and the parts only cards use → Detail Card;
   - the screens around the wall, the UI parts several screens share, the theme → App;
   - the mascot, and the UI only the guide draws → Guide;
   - **a media file or component → the Media of the place it belongs to** (Places, a route, the Guide). Only **media looks** live in the Library. (Version 1 said "media → the Library": that was wrong, A5 S1.)
   - one place → Places;
   - one route, game or moment → Experiences;
   - the wall's languages and shared words → Languages & Terms.

This is how the developer's code analogy maps:
- **Places and Experiences are the entities' pages.** Each POI has its identity, media, card, script and words.
- **Global Scene, Detail Card, App › Design system and Guide are the domains' shared parts.** They are the components a POI's page uses.
- **No tab is a type folder.** Version 0 had two (one Library › Looks list, and "translations → Languages & Terms"). Both stay removed.

### 1.2 · Checked against every kind of thing

| Thing | Its users | Lowest common owner → its home | Holds? |
|---|---|---|---|
| Media file | the places that show it | that place → Places › the place › Media (`media/pois/<poi>/`, EFFECTS §7) | Yes |
| Media component, with its configuration (D9) | the places whose Media here show it | that place → its Media. A route's page-only media → Experiences › the route (§8.14). A wall effect with no file is a component too (EFFECTS §8.17). | Yes |
| A part of a media item | — | configuration → the component's home; presentation → its media look (5.2); placement → the Media here; a link → its source Media here. See §2.2's table and its "why" test. | Yes (new, A2 F6, A4 B.2) |
| Media look ("3D viewer · Kids") | every component of that kind on the wall | the wall, media domain → Library › Media looks | Yes, with E1 |
| Marker look, label look | the levels and POIs that pick it | the wall, marker domain → Global Scene › Markers, › Labels | Yes, with E1 |
| Card-part look (element look, block layout, card motion, interaction, card effect) | blocks on every card and page | the wall's card design → Detail Card | Yes, with E1 |
| On-tap look (layout, tag, button group) | the levels, the POIs, the app's default | App › Screens › On tap | Yes, with E1 |
| **Look asset** (a file a look draws with: font, UI icon, marker symbol, ring sprite, edge strip, imported motion file, UI sound) | the looks that use it | the look's domain, at the wall or higher: fonts and UI icons → 1.2; symbols and ring sprites → 2.4; strips and motion files → 4.4; UI sounds → 1.4; the mascot's models and pictures → 7.1 | Yes, with E1 (new, A3 step 8b, F12) |
| Theme tokens and UI components | everything | the app → App › Design system | Yes |
| Template, Wall Kit | none live: it is copied | Detail Card › Templates; Library › Wall Kits | E2 |
| UI word ("Read more") | its UI part | the part's foldout, Aa, every language, at the part's definition | Yes (`B:editor/texts.js:2`) |
| Content word (the Castelo's "The Story" text) | its block | Places › the POI › Card › the block, one field per language | Yes (`B:editor/components.js:127`; `CCD:422`) |
| Words inside a component (hotspot labels, animation names, link and button labels) | the component | the component's fields, every language, at its home | Yes (new, A6 #14) |
| A translation of either | the same word | the same field: a language is a field, not a place | Yes, plus the Texts check (V1) |
| A POI's name and summary | its marker, card, search, the guide | Places › the POI › Identity, every language | Yes (DC34) |
| A fact about a place (category, level, condition, readiness, solemn) | its marker, card, filters, the guide | Places › the POI › Identity | Yes (new, A3 S8, A2 F12) |
| Term, synonym group | search, every card, the guide | Languages & Terms › Terms | Yes, with E7 |
| One POI's extra search words | search | Places › the POI › Identity › keywords | Yes (F6) |
| Language list | every word | Languages & Terms › Languages | Yes |
| A tour step's line, a remark or joke about one place | that place | Places › the POI › Guide script | Yes (F15) |
| A line no single place owns (a tip; a wall-wide or zone remark) | the mascot | Guide › The mascot speaks up | Yes (A6 #13) |
| A route stop's line | that route | Experiences › the route | Yes |
| Quiz question about one place | the tour's quiz, rallies, a Knowledge Check (readers) | Places › the POI › Guide script › Questions | Yes (D12) |
| Quiz question about several places | — | **PROPOSED (D19)** | — |
| The guide's music tracks and voice recordings | the guide | **Guide › Media, PROPOSED (D20)**; provisional: rows of 7.1 | DC22 |
| Cue, kind, gesture, action type, record schema | every use | code → help where it is chosen | Yes |
| Marker defaults (per-category, per-level tables) | every marker of the wall | Global Scene | Yes |
| Route, game, moment | itself; it references places | Experiences › it | Yes |
| Hunt target | one game | a zone (§8.1) → Places › the zone | E5 |
| App policy, the visitor gate | every wall | App › Policy | E3 |
| A wall's budget value, tracking, rights | the wall | Places › the wall | Yes |
| Framework and app defaults (words, looks, stock media) | every wall that keeps them | shown read only at the thing's home | E4 |
| Category, level, badge, condition, section, topic tables | every marker, card, search, filter | named homes, E7 | E7 |
| A wall's picks of the theme | the wall | **PROPOSED (D23)**; provisional: App › Design system (DC30) | — |

### 1.3 · Exceptions: where the rule bends, and why

| # | Exception | Why |
|---|---|---|
| E1 | **Looks and look assets never go below the wall.** A look used by one POI still lives in its domain tab, shown "Used by 1". A symbol made for one POI joins the wall's symbol set (2.4). | A look exists to keep things the same. A look owned by one POI is a per-POI override in disguise: "Values are never overridden one by one per POI" (`_4.2_Lab_Merge_Plan.md:59`). Each look carries a Calm and a Reduced form and a cost (EFFECTS §1). One-use looks show "Used by 1" and the domain's list can filter "Used by 0 or 1" (A6 #8). |
| E2 | **Copied arrangements live where they are picked from:** card, block and page templates in Detail Card › Templates; **Wall Kits** in Library › Wall Kits (amended, F20). They are applied at the instance (Places › the POI › Card, an Experiences page, Places › the wall › Start from a kit). Detail Card shows "Picked in" links (A6 #9). | A copy has no live users to own it. |
| E3 | **App policy and the visitor gate have no lower owner on purpose.** | A wall may only be quieter, never louder (EFFECTS §1). |
| E4 | **Framework and app defaults have no owner in the Editor** (amended, A3 T5). They show at the home of what they default: a word's placeholder and ↺, a look's "based on vN". The app's own wording of a word (the app's string table) is the middle layer: it is edited at the same Aa with the scope "On every wall". | Unity's word chain: wall → app → framework (`CardStrings.cs:4-10`). |
| E5 | **Everything with a position lives in Places,** even when one game or route is its only user (a hunt zone). | One map, one georeference and one budget per place. |
| E6 | **The rule decides where you edit, not which file stores it.** One `config.json` per wall and one `CardStrings.asset` stay. Media files are the one case where the home is also a folder (EFFECTS §7), so Move up moves the file. | Splitting files per POI would harm saving, Undo and loading. |
| E7 | **Wall vocabularies are shared by definition.** Each has a named home (sharpened, A5 S5): categories and interests' labels 2.1; levels 2.2; badge categories and the condition scale 2.4; sections and families 4.2; topics 4.7; Terms and synonym groups 8.2. A new vocabulary lives in the tab whose feature it was made for. A vocabulary row may hold its own values (a level's size): it is a definition row, not a look (A3 G24). | A per-place copy would split one vocabulary in two. "Uses them most" (v1) cannot be measured. |
| E8 | **A cross-cutting task gets a view, not a home** (§1.6). | Translating a wall, auditing licences and checking the budget need many homes at once. |

### 1.4 · Definitions and instances

The developer's addition (2026-11-17): "For UI components we can also have tabs that define components (buttons, icons, elements, blocks, pages) with style and composition. The client simply uses the instance and, if it wants, overrides something."

| Tab · branch | Role | What it defines or holds |
|---|---|---|
| App › Profiles, Policy | **[R]** | named picks per audience and visit length (V8 is their list, so it is [R], not a view); how much plays at once |
| App › Design system | **[D]** | tokens, look assets (fonts, UI icons), the shared UI components |
| App › Screens | **[I] + [D]** | the app's screens (instances); On tap also defines its looks [D] |
| App › On every wall | **[I]** | App-level uses and App media |
| Global Scene | **[D]** | the marker system: looks, tables, defaults, symbols |
| Places | **[I]** | the wall, zones and POIs: picks, uses, cards, content, media, facts |
| Detail Card | **[D]** | element looks, block kinds, block layouts, card motions and effects, card controls, templates |
| Library › All media | **[V]** | every home's media |
| Library › Media looks | **[D]** | each media kind's looks |
| Library › Framework stock | read only | the framework's media |
| Library › Wall Kits | copies | sets of looks and uses copied onto a wall |
| Experiences | **[I]** | routes, games, moments and their pages |
| Guide | **[D] + [R]**, and instances of its own | the one mascot, its behaviour, its rules; its own lines and media are instances it owns |
| Languages & Terms › Languages, Terms | **[D]** | the wall's languages and shared vocabulary |
| Languages & Terms › Texts check | **[V]** | every visitor word |

**The developer's list, mapped:**
- buttons, icons, controls and sheets used by several screens → App › Design system;
- elements (title, paragraph, caption row) → Detail Card › Blocks (element looks); picture and media rows → Library › Media looks;
- blocks → Detail Card › Blocks;
- pages → Detail Card › Card, Sections, Card Controls, Templates.

**Overrides: the rule (D17, accepted in call 19), with v2's clarifications.**

| Rule | Detail |
|---|---|
| **Declared properties only** | A definition lists what an instance may set: its content (text, a media or icon swap), show / hide of a declared part, a declared variant, and for a use: intensity, placement and cue. Everything else stays the definition's. |
| **Intensity is for the wall only** | EFFECTS §8.4 (accepted): in cards and pages, Calm and Reduce Motion pick the variant, and intensity does not apply. Placement is the anchor, offset and corners on the wall; in a card the block's position is its placement (A4 C2, A6 #6). |
| **A media swap is content** | On a block, choosing which component a Media here cell shows is content, not an override (A6 #5). |
| **An undeclared change is a new variant** | "Save as a new look…" makes a named look at its owner (E1), prefilled with the change. It copies the changed values onto the same framework base, so variants stay one level deep (EFFECTS §5.5; A4 C3). Duplicating a look to make a new named look is allowed; copying a thing to give it a second home is not (A2 F33). |
| **Every override is visible** | On the instance: "Overridden · Reset" (bold + blue bar + ↺, `_4.2_Lab_Merge_Plan.md:60`). On the definition: "Used by N · N overrides" (V3, a widget on every definition, not a view). |
| **Templates and Wall Kits are outside this rule** | They are copied. |

**Checked against what exists:**

| Where | What it does today | Fits? |
|---|---|---|
| Unity block instance | `variant`, `display`, `emphasis` and field values per block (`CCD:402-415`), falling back to the Block Library (`CCD:369-389`) | **Yes:** declared properties. |
| Unity Component Overrides | a block overrides Page chrome switches and the Open Row words (`R:Blocks/Elements/BlockSurfaces.cs:72`, `CCD:145-148`) | **Yes** (DC33). |
| Unity element rows (new in v2, A3 S33-S34) | each row sets the element kind's closed **Row options**, a Motion (effect + strength) and a Tap (`U:SpecificMarker/…ElementRowEditor.cs:37-76`) | **Yes:** declared properties. Unity has no named element looks yet; when added, a row picks one. |
| B's linked block layouts | "A pattern owns its rows' styles; a marker only fills its content" (`B:editor/components.js:106`) | **Yes.** |
| B's element looks | a row picks a named look; a new one is a copy (`B:editor/shell.js:72`) | **Yes.** |
| W's per-POI On tap values | distance, tag, action, focus per POI (`W:23_tab_specific.js:123-127`) | **No:** each becomes a pick of a named On-tap look (DC21). |
| W's per-row Wall Life Reduce motion | a use stores its own reduced state (`W:22_wall_life_rows.js:58`) | **No:** removed; the look declares its Reduced form and still (call 18; A2 F25). |
| Unity UI Toolkit | `<AttributeOverrides>` on UXML instances (general knowledge, not verified here) | **Yes,** if each view's options class lists the declared properties. |

### 1.5 · Moving up

- **When:** a second **place** uses a thing whose home is a lower place (§1.1). Example: the Torre's card shows the Paço's 3D model. A route, a game or the Guide reading it is not a second place.
- **What the Editor does:** "Outside its home" in both places and in Library › All media; the home offers "Move up to the wall", or to a zone that contains both. One Undo step. The id never changes.
- **Shared files** (A6 #3): moving a component up offers to move its files. A file still used by a component that stays is left in place and shows "Outside its home".
- **App-level uses on a one-wall app** (A6 #4): the media stays in the wall's Media; "Move to App" applies when a second wall arrives (EFFECTS §8.18). With one wall there is no App media home.
- **Never a copy.** "Duplicate" exists for blocks (§8.11), for templates on apply, and to make a new named look.
- **Moving down** (guess, low priority): "Move down to the Paço" when one place is left. Looks never move down (E1).
- Offered, never automatic: D15 (accepted).

### 1.6 · Cross-cutting views: edit at home, see across

1. **A view stores nothing.** Each row is the value at its home, with "Lives in …" and "Edit in its home ›".
2. **Creating, deleting and moving happen only at home.** A view's "Add" first asks for the home.
3. **A view edits in place only when the task is bulk by nature** (translating, reviewing, approving). It edits the same stored value (`B:editor/words-tab.js:36`). A second editable copy of one switch is not allowed: B's What's in view switch is owned by 7.4; 7.5 shows its state with "Edit ›" (A1 C).
4. **Each view lives in one tab:** the domain of its task.
5. **A data warning** shows on the row it is about. The tab's load or save alert lists the warnings, each with "Go to" (A3 W8). No separate node.

| View | The task | Lives in | Edits in place |
|---|---|---|---|
| V1 Texts check | translate a wall; find missing words; export | Languages & Terms › 3 | the words, every language (D16) |
| V2 All media | find a file; audit licences, AI records, review states; Unused, Outside its home; review queue; "Ready for visitors · media" | Library › 1 | review state, licence (bulk) |
| V3 Used by N · N overrides | before editing a shared thing, see what changes | **a widget** on every look, layout, component, file, term (not a view of one tab) | nothing |
| V4 Everything on this wall | the budget; what plays where | Places › the wall | nothing |
| V5 Lines that play media | which guide lines start media | Guide | nothing |
| V6 Hints | the guidance as the card shows it | Detail Card › Card Controls | nothing |
| V7 A rally's questions | what a quiz rally will ask | Experiences › Games › the rally | nothing |
| (V8) What an audience changes | an audience's picks | App › Profiles | its picks: **reclassified as [R] shown as a list** (A5 A.4) |
| 1.6's cross-wall routes | which routes cross walls | App › On every wall | nothing; edited in 6.1 (F23) |

### 1.7 · Verdict: does organising by domain suit the Editor?

**Mostly yes** (unchanged from v1). The audits found no case where the domain rule itself fails. They found:
- **unclear boundaries** between siblings (search in three nodes, sound in three, the first run in three): v2 draws each line (§4);
- **missing words in the rule** (readers, look assets, the parts of a media item, app versus wall): v2 adds them (§1.1, §1.2, §2.2);
- **missing nodes** where a feature has no home yet: proposed as decisions (§6.2).

**Type buckets left after v2:** none in the Editor. In code (out of scope): Unity's `U:LivePlayModeConfig/` and `U:Shared/` (§5.8); B's `editor/` folder.

**The tab list:** the accepted eight stand. D22 would widen the Library's role (packs, labels, authoring); no decision changes the tab list.

---

## 2 · The model in one screen

### 2.1 · The model, from code to visitor

(Renamed from "the layers": in the Editor, "layer" now means a marker layer only, §2.3.)

| # | Part | One sentence | Home | Needed? |
|---|---|---|---|---|
| 1 | **Kinds** | What a thing *can* be and do: controls, knobs, presentations, Calm and Reduced forms, cost, default cue, **declared properties**. Written in code. | Code; help in every "Add…" menu | Yes |
| 2 | **Media content** | **Media files** (one record each) and **media components** (files plus their configuration, or a wall effect with no file, D9). | **Their home's Media** (Places, a route, the Guide); Library › All media lists them | Yes |
| 3 | **Looks** | A named way *one kind* looks and behaves in *one presentation*. Linked. | The tab of its domain (D3); the theme in App › Design system | Yes |
| 3b | **Look assets** | Files a look draws with: fonts, icons, symbols, sprites, strips, motion files, UI sounds. | The look's domain (§1.2) | Yes (new) |
| 4 | **Templates and Wall Kits** | Ready-made arrangements, **copied** on apply. | Detail Card › Templates; Library › Wall Kits | Yes |
| 5 | **Instances** | One place's or page's content, picks and declared-property overrides. Each "Media here" is one instance. | Places; Experiences | Yes |
| 6 | **Experiences** | Routes, games, moments: they read places and own their pages. | Experiences | Yes |
| 7 | **App policy** | How much plays at once, device tiers, budget rules, what the visitor may change. | App › Policy; App › Screens › Settings and You | Yes |
| 8 | **Visitor settings** | How little: the visitor's choices (`P`), which only make things quieter. | The phone's Settings; the Editor says what is offered | Yes |

Kinds are several registries, one idea, all code: block kinds (`R:Blocks/BlockKindDefinition.cs`), element kinds (`R:Blocks/Elements/ElementRegistry.cs`, `B:core/catalogues.js:3`), media component kinds (M:360), cues (M:431), action types (`W:01_data.js:122-136`), Wall Life kinds (`W:01_data.js:31-41`; now wall-effect media kinds, DC29), marker shapes.

### 2.2 · The words for the parts

**Block, template, look, component** (unchanged from v1):

| Word | Is | Linked or copied | Example |
|---|---|---|---|
| **Media component** | files + configuration, shown by a kind's controls; lives in its home's Media | referenced by every Media here that shows it | "Paço · 3D viewer", home: the Paço |
| **Look** | named settings of one kind in one presentation; lives in its domain's tab; may reference look assets and media by id, never holds content (A1 B8) | **linked**; instances set declared properties only (D17) | "3D viewer · Kids" |
| **Block** | one cell of a page: a kind with this page's content; may hold Media here cells | an instance | the Paço card's "Then and now" block |
| **Template** | a ready-made list of blocks or rows, with looks, no content | **copied** on apply | "AR point" starter |

**The parts of a media item** (new in v2: A4 B.2, A2 F6, A5 F16, A6 #5-#6):

| Part | Home | Examples |
|---|---|---|
| **Record** (what the file is, legally and technically) | the file's record at its home | type, source, licence, AI record, evidence and certainty, LODs, still, label, review state, pack tier, versions, credit, alt text, captions and transcript per language, audio description, focal point (A1 #44) |
| **Configuration** (what this one item is) | the component, at its home's Media (D9) | model file, fallback, title, Animations, hotspots and pins, image-tour points, 360 `start_heading`, `start_yaw`, a gallery's pictures, Compare's two pictures and labels, a Wall Life piece's subject, sprite, cloth colour, cover patch, interior box |
| **Presentation** (how its kind shows; shared, named) | its media look, Library › Media looks (E1) | fit, auto-spin, which controls show (rotate, zoom, move, in room, gyro), gallery layout and marks, the viewer's counter, captions on at start, Dragging or Turning the phone, lighting, speed, reveal style, the rise, the Reduced form and still |
| **Placement** (where this showing sits) | the Media here, on its surface (3.3.5, 3.3.7, 6.x) | anchor shape, offset, scale, height, Compare's corners and wall picture, the standing spot |
| **Use** (when and how strong) | the same Media here | the look it picks, cue, intensity (wall only) |
| **Link** (one showing opens another) | an action on the **source** Media here; it stores its own look and counts against the budget while open (EFFECTS §8.12) | "Show it on the wall" (default On, call 14), "See the windows open" |

**The "why" test** for a per-item difference (it settles A2 F6 against A5 F16): ask why this item differs.
- **Because of the content** (this model has no interior; this licence forbids AR; this picture's subject sits left) → **configuration** or **record**, at its home.
- **Because of the presentation** (children get fewer controls; this wall is calmer) → **a look** (pick another, or "Save as a new look…").
- **Because of where or when it shows** → the **Media here**.

### 2.3 · One word per concept (the glossary, D1)

D1 was accepted in call 19. Version 2 adds the rows the audits found. "Retired" words must not appear on screen, in briefs or in new docs.

| Concept | Word on screen | Code / data | Retired words, and collisions resolved |
|---|---|---|---|
| where a thing is edited | **Home** ("Lives in …", "Edit in its home ›") | the owner's node | -- |
| moving a home to a higher owner | **Move up** ("Move to App" across walls) | changes `home` (guess) | **Never for list order.** W's ↑ (`W:24_tab_app.js:364-373`) becomes **Move earlier / Move later** (A2 F8) |
| a home that no longer holds every user | **Outside its home** | computed | -- |
| a place that shows or plays a thing | **User** | -- | routes, games, the Guide, audiences, views are **readers** (§1.1) |
| a property a definition lets an instance set | **Declared property**; "Overridden · Reset" | the kind's or look's option list | -- |
| a file | **Media file** | `D.media[]`, `media:<id>` | "Element" for a file (M:275) |
| a row atom of a block (title, paragraph, caption row) | **Element** | U `BuiltInElements`, B `KINDS` | "UI element" for anything the phone shows → **part** (A5 A.5) |
| anything the phone shows that has its own foldout (component, control, element, screen piece) | **Part** (its words: "on its part's Aa") | -- | "UI element" in older docs and memories means this |
| files + configuration | **Media component** | `D.library.components[]` (proposed) | "Component" alone for media (M:296; 5.1 v1) |
| a button, chip, sheet, toast… | **Component** (UI) | U `Runtime/UI/Components/` | W's "Tag components / Action components" → **Tag looks / Button groups** |
| a cell of a page | **Block** | U `BlockKindDefinition` | "Panel" for a block (M:320) |
| a glass / solid surface | **Panel** (a UI component) | `W:32_design.js:330` | the guide's dock is the **Guide panel** (a Guide part, 7.2) (A1 B4) |
| a block kind's group (content, media, actions…) | **Family** | U `navigation.families` (`CCD:162`) | -- (A3 D16) |
| a named group of families, shown in the card's section bar | **Section** | U `navigation.bar.items` (Bar Groups, `CCD:275-297`), B `D.card.sections` | Unity's "Sections" foldout is the **section style** (4.2) |
| a named look of one kind | **Look** | `EffectDefinition` | "Preset" (M:335; B's guidance "Preset" → **Guidance level**), "style" (W styles, B element styles, "On-tap styles") |
| Premium / Playful | **Theme** (and "the theme's tokens") | ThemeAsset, `D.theme` | "Look" for the theme (W's profile bar, B's "Look and mode") (A2 F8, A4 #95) |
| Restyle's repaint choice | **Art style** | -- | "Look" (A4 #95) |
| an element kind's closed options set per row (Unity) | **Row options** | `ElementKindDefinition` StyleFields | Unity's row "Look" part (A3 S33) |
| a ready-made arrangement, copied | **Template** (**Card starter** for a whole card) | U `BlockTemplates`, `CardStarters` | -- |
| a copied set of a wall's looks and uses | **Wall Kit** | `WallKit` | "Template" (A4) |
| a linked layout of element rows | **Block layout** | B `D.blocks.patterns` | "Pattern" (`B:core/state.js:96`, `B:editor/setup-note.js:3`, `B:editor/marker-tab.js:78`) |
| how a card lays out its sections (Scroll / Accordion) | **Card layout** | `navigation.layout` (`CCD:206`), `D.card.cardCfg` | "Layout" alone; also **On-tap layout** (a look). Never bare "Layout" (A3 C.3) |
| "this media, on this surface, with this look, when this happens" | **Media here** | `EffectUse` | "use" |
| what this one media item is | **Configuration** | the component | -- (§2.2) |
| how a media kind shows | **Presentation** (its look) | the media look | -- |
| where a showing sits | **Placement** | the Media here | -- |
| one showing opening another | **Link** | an action of a Media here | "copy" |
| a file a look draws with | **Look asset** | per domain | -- |
| when something plays | **Cue** | `EffectCue` | W's "**Trigger**" (`W:22_wall_life_rows.js:55`) (A2 F8) |
| the guide's narrated tour of one place | **Tour** | `D.tour.guideSteps` | -- |
| a point inside an image tour | **Image-tour point** | the component | "image-tour stop" (clashed with Route stop, A5) |
| a walk across places | **Route**; its parts **Route stops** | `D.wall.routes[]` | W's "Tours & routes"; the cue "Tour step" → **Route stop** |
| a wall-wide timeline the visitor starts | **Moment** | `D.wall.moments[]` | -- |
| a moment several visitors see together (later) | **Shared moment** | -- | (A4 #74) |
| the mascot's appearances | **the mascot's moments** | `B:guide/person.js:94` | -- |
| a 3D model's clips | **Animations** | the component | W's 3D "Moments" (`W:23_tab_specific.js:48`) |
| a named haptic + sound for an event | **Feedback event** | `D.card.fb` → `D.app.feedback` (guess) | 1.4 "the moments table" (A5 F10) |
| glow, pulse on a marker | **Marker effect** | U `EffectDefaults` (`WCD:248`) | "Effects" alone (U Global Scene) |
| a marker's own entrance | **Intro** | `MarkerRevealEffect` | "reveal" for a marker (A4 #16) |
| the wall's entrance effect ("Tiles turn in") | **Wall reveal** (a wall effect) | -- | -- |
| edges, dividers, light, moving effects on cards | **Card effect** | B `D.blocks.effects` | "Effects" (`B:editor/components.js:90`); v1's "Edges and dividers" is now part of Card effects (A1 B10) |
| an effect played on the wall | **Wall effect** (a media component kind) | `EffectDefinition` | -- |
| point, region, tag, model of a level | **Layer** (marker layers only) | `hierarchy_levels` | a hero's **depth layers** (always "depth layers"); Today's map's layers → **map sheets**; EFFECTS' "five layers" stays a doc term (A5 A.5) |
| the label or small card on the wall beside a marker | **Tag** ("tag at rest", "tag on tap") | W `D.app.tap` | lens "topic tags" (v1 3.3.10) → **topics** |
| what a block, row or step is about (See it as) | **Topic** | `D.wall.tags` (`B:audiences/lenses.js:6`) | "tag" for lenses |
| the wall overlay of present-day streets | **Today's map** | `TodaysMapKind` | -- |
| a POI's present-day location, map link and street view | **Map and directions** (component and block) | W "Today on the map" (`W:23_tab_specific.js:52`); block `today_map` (BLK) | "Today on the map" (A2 F8, A4 #62) |
| a part's words, every language | **Aa** | B `D.words.tx` | Unity's level button "Aa" (a label **style**, `U:GlobalScene/…GlobalScene.cs:259`) → **Label style** (A3 G25) |
| a block's visitor-facing preview row on the card | **Preview** | U `ElementPreview.cs:21`, B "Preview on the card" | the developer nodes "Preview & Test", "Test & validate" → **Test** (A3 C.3) |
| the Lab's bar under the phone | **preview bar** (an Editor tool) | `B:phone/preview-bar.js` | -- |
| a place's damage level (intact … unknown) | **Condition** | `status_*` (`WCD:579-595`) | "Status" (A2 F8, A3) |
| Ready / Coming soon | **Readiness** | -- | "Status" |
| Quick / Classic / Deep | **Visit length** | `D.app.times` | "Time" (W, B's profile) (A4 #72) |
| time-of-day presets and the time cue | **Time of day** | -- | -- |
| a tap's or the guide's emphasis | **Focus** | -- | the Editor's "Focus on what I edit" → **Follow my edits** (A2 F8) |
| the texts Ask answers from | **What it reads** | `B:agent/agent.js:151-160` | Ask's "Library" (A1 B13) |
| the visitor's chosen topics of interest | **Interests** (categories marked as interests, 2.1) | W `INTEREST` (`W:34_profiles.js:139`) | -- |
| the visitor's motion setting | **Motion level** | `D.app.motion` | other motions are prefixed: **card motion**, **jump motion** (A3 C.3) |
| the period sound bed | **Sound of the place** | -- | -- |
| labels and help the author reads | **Editor words** (one language, app-agnostic; never in Aa or the Texts check) | Editor code | -- (A2 #18, A1 #5) |
| "Effects" with no qualifier | -- | -- | **retired**: always Marker, Card or Wall effect |

---

## 3 · Where does X go? (the decision tree)

Ask in order. **The first yes gives the home.** Each yes-branch ends in one node, or in a sub-rule that ends in one node.
Built from A5's proposal (§E.2) plus A1 B1-B5, A2 F1-F6, A3 step 5 / 6 / 8b and A4 B.1. Where they differ, the choice is noted.

**Q0 · Is it more than one thing?**
→ **Split it** into its parts and route each part from Q1: the kind (code), its look, its look assets, its content (files, configuration, words), its use (Media here: placement, cue, intensity), a link, the visitor's offer, a rule, a Lab tool.
Example: "a wall-wide night effect at 19:00" = a kind (code) + a look (5.2) + a use with a time cue (3.1 On the wall).

**Q1 · Is it code with no value an author sets?** (a kind, a cue, a gesture, an action type, a record field's schema, a fixed rule with no number to edit)
→ **Code.** It shows only as help where it is chosen ("Add…" menus, the "When" picker, the Kinds and cues reference).
- If the author sets defaults or values for it, route those on (a new block kind's defaults → 4.3; a card control's options → 4.6).
- A rule with an editable number (loops in view, the budget) is not code: Q14 → 1.5.
- A device workaround the author may switch (Android earbud check) → 1.5; one the author never sees → code.

**Q2 · Is it a tool of the Editor itself, a stand-in, or a Lab or developer tool?** (Asked before the visitor question, so a stand-in for a visitor choice never lands on a phone screen: A1 B1, A2 F1.)
- **a) It works on the Editor or on every tab** (Undo, Save, the wall picker, Find, the steps and accordion bars, Show each row's demo, the profile bar, the preview bar and its stand-ins, Lab walls, the clock "Today is", device tier, battery, offline, slow network, the Scene view and its overlays, the assistant's panel) → **Editor tools, outside the tabs** (§4.0).
- **b) It tunes, demos or tests one feature** (a row's demo ▸, a part's demo content, Free colours, the kit page background, the mascot's model tools, Voice in this browser, Trigger now, Ask's keys and test console, Unity's per-section Test sub-foldout) → **it stays on that feature's foldout**, badged LAB or DEV (A1 B2; "one foldout per part: options, Aa, demo").
- **c) It tests a whole tab** → **that tab's Test node** (2.7, 4.0, 7.6; new ones: D18).
- Its values never go in `D` when the visitor would see them: LAB values in `LAB`, Unity DEV values in Editor-only state (A3 C.2-3).

**Q3 · Is it a check, list or bulk task across many homes that stores nothing?**
→ **The view of its task's domain** (§1.6): Texts → 8.3; media audits → 5.1; the budget → 3.1 (V4); lines that play media → Guide (V5); hints → 4.6 (V6); a rally's questions → 6.2 (V7). A new view is added to §1.6's table first. A data warning shows on its row (§1.6 rule 5).

**Q4 · Is it the visitor's own switch, stored in `P`: the row on the phone, not the options it picks among?** (Sharpened: A5 F5, A2 F2.)
→ **The visitor (`P`).** Its Editor part:
- the **offered** row, on the screen that asks it: App › Screens › Settings and You, or › Onboarding (D28);
- the author's **default**, at its home.

The options the visitor picks among (languages, audiences, visit lengths, interests, voices, text steps) are not the switch: route them on (Q5, Q14).

**Q5 · Is it a language, a locale, a glossary term, or a synonym group (words search treats as the same)?** (Before the word question: A5 F6, A3 G50.)
→ **Languages & Terms:** a language or locale → 8.1; a term or synonym group → 8.2.
- A synonym for one POI only → that POI's keywords (3.3.1).

**Q6 · Is it a word the visitor sees?** (Editor words are not: one language, in the Editor's code, A2 F3.)
→ **It lives with its holder, in every language.** Find the holder with the sub-rule, then put the word there:
1. a word that **names a definition** (a category, level, section, audience, visit length, look the visitor sees) → that definition's row;
2. a word **on a part** → that part's Aa, at its definition (Q7 finds it). An instance that changes it sets a declared content property (D17). The app's wording for every wall → the same Aa, scope "On every wall" (E4);
3. a **place's content** → its block, step or component field (3.3.4, 3.3.7, 3.3.8). An audience's version of a place's word → 3.3.9;
4. a **line about one place** (a step, a remark, a joke, a game word, a question) → that place's Guide script (3.3.8). A line no single place owns (a tip, a wall-wide or zone remark) → 7.4. The tour's own generic lines → 7.2;
5. a **file's** caption, credit, alt text → its record or component (3.3.4 or its home);
6. a word of a route or game page → Experiences › it.

Words that change by audience on a part (a screen's line for children): **PROPOSED (D26)**; provisional: one value per language on the part's Aa.

**Q7 · Is it a part the visitor sees (a component, a control, a piece of a screen)?** Define it at the lowest owner of its uses (A5 F8, A4 B.1, A1 B4):
- used on **one screen only** → that screen (1.3);
- used on **several screens, or on screens and cards** → 1.2 Design system;
- used **only in cards and pages** → Detail Card: a control → 4.6, an element → 4.3, the sheet's card settings → 4.1;
- drawn **only by the guide** (the Guide panel, captions, the ✦ button and its menu, the highlight, spotlight, demo hand, tour end) → Guide (7.1 Speech on screen, 7.2), built from 1.2's components;
- a **finding** part (the Search box, the Filters button, results, no-results words, the minimap, voice search) → 2.6;
- a guide entry **placed on a card** (Start the guide on the hero, the Guide block) → 4.3.

Placing an existing part on a screen (where, in what order, shown or not, its declared properties) → that screen (1.3). This is one part's instance, not a second definition.

**Q8 · Is it a named look of one kind (edit once, all change), or a raw value several components share (a token)?**
First, two tests (A3 G6, A1 B5):
- a **row of a wall vocabulary** (category, level, badge category, condition, section) is not a look, even with an icon, colour or size → Q14 (E7);
- a **closed option on one definition** (the Locate button's Style: Floating pin / Pin + label / Glass + ping) is not a named look → that definition's node.

Then take **the domain that draws the whole thing**. A medium inside it is referenced, not owned (A2 F5): the region look declares its fill's media options.
- a token (colour role, type step, spacing, shadow, blur, scrim, motion timing and easing, touch threshold) → **1.2**;
- a UI component's look → where Q7 defines the part;
- a marker's point, region, badge, outline, marker effect, its intro, how the marker itself reacts to focus → **2.4**; a marker label → **2.3**; a tag → **PROPOSED (D25)**, provisional 1.3 On tap;
- a non-media element, a block layout, a card motion, an interaction, a card effect → **4.3 / 4.4**; the card sheet and top band → **4.1**; a section's style → **4.2**; a card control's variant → **4.6**;
- an On-tap layout, a tag look on tap, a button group, what appears around a tapped marker → **1.3 On tap**;
- a **media** kind in any presentation, in a card or on the wall (picture and media rows, the viewer and player, wall effects, Wall Life, the wall reveal, a model on the wall, the sound of the place, time-of-day presets) → **5.2**;
- the mascot → **7.1**;
- a named sound, haptic or feedback event → **1.4**.

Always at the wall or higher (E1). A look shared by several walls: **PROPOSED (D27)**.
An instance that wants a different value: only a declared property (D17); otherwise "Save as a new look…" at the look's home.

**Q9 · Is it a look asset: a file a look draws with?** (A3 step 8b, A5 F12.)
→ **The asset list of the look's domain:** fonts (UI and marker labels: one library) and UI icons → 1.2; marker symbols and outline ring sprites → 2.4 Symbols; edge strips, divider pictures and imported motion files → 4.4; UI sounds → 1.4; a screen's own picture (the souvenir frame) → that screen (1.3); the mascot's models and pictures → 7.1.
Never below the wall: a symbol made for one POI joins 2.4's set ("Used by 1"), and the POI picks it in 3.3.3.

**Q10 · Is it a ready-made arrangement, copied when applied?** (F20.)
→ a card, block or page template → **4.5**; a Wall Kit → **5.4**. It is applied at the instance (§1.3 E2).

**Q11 · Is it media content: a media file, or a media component (files plus configuration, or a wall effect with no file)?** (A4 B.1.)
→ **Its home's Media:** the lowest place that holds every place using it (users, not readers, §1.1). An existing item stays until moved (D15).
- Homes: a POI (3.3.4), a zone (3.2), the wall (3.1), a route (6.1), a game (**PROPOSED, D20**), the Guide (**PROPOSED 7.0, D20**; provisional: the rows of 7.1), App (several walls only; with one wall, the wall).
- **Sub-rule: which part of the media item is it?** Use §2.2's table and its "why" test: record or configuration → the home; presentation → 5.2; placement and use → the Media here (Q12); a link → its source Media here.

**Q12 · Is it a showing of media, or anything with a position on the wall?**
→ **The surface it shows on:**
- on the wall → Places › the place › On the wall (3.1, 3.2, 3.3.5);
- quick buttons on a tapped marker → 3.3.6;
- a card block → 3.3.7;
- an experience page → Experiences › it.

Anything with a position (shapes, anchors, the georeference, tracking, standing spots) → Places (E5).

**Q13 · Is it a route, game or moment, a setting of one, or a rule shared by every route or every game of a type?**
→ one route, game or moment → **Experiences › it**. A rule shared by every route or every game of a type → **PROPOSED 6.0 Shared rules (D21)**; provisional: the defaults are code and each game sets its own.

**Q14 · Otherwise: list the places and systems that use it (users), take the lowest common owner, then the domain:**

| Lowest common owner | Home |
|---|---|
| one POI, zone or the wall | Places › that place, in the foldout of its surface |
| one route, game or moment | Experiences › it |
| the mascot, or the guide's rules | Guide |
| every marker of the wall (a system, a default, a table) | Global Scene |
| every card or page (chrome, sections, a block kind's defaults) | Detail Card |
| the screens around the wall, the UI several screens share, what plays at once, every wall | App |
| nobody: framework code | code (Q1) |

Tie-breaks for Q14:
- **App or wall?** (F17.) If each wall may have its own value, it lives at the wall: in Places › the wall, or in its domain tab's wall defaults (2.4's default picks for marker, label, tag and On-tap looks; 2.2 per level). App holds only the app's default and what must be the same on every wall (policy, the visitor gate, the screens).
- **Which wall-wide node?** A value of the marker system → Global Scene. A value of every card → Detail Card. A fact about the wall itself (identity, tracking, budget value, rights, standing spots) → Places › the wall.
- **Sound:** what plays at once, audio overlap, earbuds, the locked screen → 1.5. The audio mix and ducking, UI sounds, haptics, feedback events → 1.4. Which sound a card event plays (a pick) → 4.1. Sounds played on the wall → their Media here (A1 B11, A3 D7, A4 #71).
- **A fact about a place** (category, level, condition, readiness, solemn) → 3.3.1. **How its marker looks** (picks) → 3.3.3 (A3 S8).
- **Vocabularies** → their named homes (E7).

**If two homes seem right:** you have two things (Q0), or a definition and an instance (§1.4). **If none fits:** the tree is missing a node. Update this index first (§8).

### 3.1 · Worked examples

| # | Thing | Home |
|---|---|---|
| 1 | A new image of a POI | Q11 → Places › the POI › Media. A Media here cell on the card shows it (Q12). Library › All media lists it. |
| 2 | A new carousel kind | Q1 code. Its looks: Q8 → 5.2 › In a card. |
| 3 | A new card layout | Three things (Q0). How every card lays out its sections → 4.1 Card layout (Unity's Navigation › Layout, `CCD:206`). A ready-made sequence of blocks → 4.5 Card starters. A linked grid of rows in one block → 4.3 Block layouts. |
| 4 | A new button look | Q8 → where Q7 defines the button: used on several screens → 1.2 › Buttons. W's second button look in On tap (`W:24_tab_app.js:415-420`) is dropped. |
| 5 | The guide's new line | A tip → 7.4 › its item. A step or a remark about one place → 3.3.8. A route stop → 6.1 › the stop. Every language in the same field. |
| 6 | A new route, also one that crosses walls | Q13 → 6.1 (stored in `app.json` when it crosses walls); 1.6 lists it read only. |
| 7 | A game's rule | Fixed → code. A tour mini-game → 7.3. A standalone game → 6.2. Every game of a type → 6.0 (PROPOSED, D21). |
| 8 | A wall-wide night effect | Q0: kind (code); its look "Warm dusk" → 5.2 › On the wall; its use and time cue → 3.1 › On the wall. |
| 9 | A new UI word | Q6 → its part's Aa, at the part's definition (Q7). A new language → 8.1. |
| 10 | The visitor's text size | Q4 → `P.profile.text`, offered in 1.3 Settings and You; the text steps → 1.2 › Type. |
| 11 | A 3D model's look for kids | Q8 → 5.2 › "3D viewer · Kids". The kids audience picks it → 1.1. |
| 12 | A block type | Q1 code + its defaults and declared properties → 4.3. Its uses → 3.3.7, Experiences. |
| 13 | Today's map | Kind: code. Its look → 5.2. Its use → 3.1 › On the wall, cue Button. Its menu entry → 1.3 Explore menu. Its map sheets → its component's configuration (3.1 Media). |
| 14 | A marker shape | Shape types: code. Drawing one → 3.3.2. Its look → 2.4. The default per level → 2.2. A shape's look pick → 3.3.3. |
| 15 | A cue | Q1 code; picked on a Media here row ("When"). |
| 16 | The Castelo's "The Story" text in Portuguese | Q6 → 3.3.7 › The Story block, its PT field. The Texts check shows the same value. |
| 17 | The Paço 3D model's animations | Q11 → 3.3.4 › "Paço · 3D viewer" (configuration). |
| 18 | Which media is AI-made and not yet approved? | Q3 → 5.1, chips "AI-made" + "In review". |
| 19 | One block hides its page's breadcrumb | 3.3.7 › the block, its declared Page chrome switch. |
| 20 | One POI wants a bigger, gold marker | Q8: "Save as a new look…" makes "Point · Gold large" in 2.4; the POI picks it in 3.3.3. |
| 21 | The search box's placeholder | Q6 → holder: the Search box → Q7 finding part → 2.6's Aa. |
| 22 | A font for headings and marker labels | Q9 → 1.2 › Type › Fonts; 2.3's label looks pick it. |
| 23 | A custom symbol for the Torre | Q0: the file → Q9 → 2.4 Symbols ("Used by 1"); the pick → 3.3.3. |
| 24 | "Place it in your room" off for one model | Q11 sub-rule, "why" test: because of the content → the component's configuration (3.3.4). Which controls the kind shows → 5.2. The visitor's button → 1.3. |
| 25 | The Paço's audio, also used by a route stop page | Q11: the route is a reader → stays in 3.3.4. |
| 26 | The measured alignment error of a wall | Q14 a fact about the wall → 3.1 › Tracking (A2 F13). The Lab's simulated error → 2.7 (Q2c). |
| 27 | Show each POI's anchor error on the scene (developer) | Q2a → Scene view overlay (Editor tools). |
| 28 | The coach mark "Tap a glowing building" | Q6 → a line no single place owns → 7.4 (its item, with per-audience lines). 1.3 Help keeps the tracking hint. |
| 29 | Video captions on at start | Q8 → presentation → 5.2 (the Video look). 4.6 Video player keeps its words and Shown. |
| 30 | When another sound starts (switch or queue) | Q14 sound tie-break → 1.5. |

### 3.2 · A5's 80 test items, re-run on this tree

A5's 35 OK items land where they did (A5 §D, regression check). Its 45 failures now land as below.

| A5 items | Node |
|---|---|
| 1 (a new audience) | 1.1 |
| 5 (segmented control), 6 (icon), 7 (font), 8 (scrim), 20 (swipe threshold) | 1.2 (Q7, Q9, Q8 token) |
| 10 (an onboarding screen) | 1.3 Onboarding, **pending D28** |
| 11 (found-it haptic) | 1.4 feedback event; the hunt picks it |
| 12 (page-turn sound) | 1.4 the sound + 4.1 the card's pick (Q0) |
| 13 (loops cap), 14 | 1.5 |
| 16 (souvenir frame) | 1.3 Capture and share (Q9) |
| 17 (Place it in your room for the Paço) | 3.3.4 (the "why" test) |
| 18 (pointer style) | 1.3 Main AR (one screen) |
| 21 (the wall's default On-tap layout) | 2.4 default picks; the app default stays in 1.3 |
| 22 (this wall's theme and mode) | 1.2 now, **pending D23** |
| 24 (gold serif label) | 2.3 |
| 28 (search placeholder) | 2.6 Aa |
| 29 (measured alignment error) | **3.1 Tracking** (A2 F13 chosen over A5's 2.7: the value is measured per wall on a device; 2.7 keeps the Lab's simulated error) |
| 35, 36 (media used by a route; by a second place) | 3.3.4 (readers stay; a second place offers Move up) |
| 40 (kids' story text) | 3.3.9 |
| 41 (a Paço question also in a rally) | 3.3.8 |
| 42 (a question comparing two POIs) | **pending D19** |
| 43 (a Paço-only remark) | 3.3.8 |
| 44 (one POI's custom symbol) | 2.4 Symbols + 3.3.3 pick (A3 chosen over A5's "the POI's Media": a symbol is a look asset, E1, and Unity already stores it in the wall's icon library, `U:SpecificMarker/…SpecificMarker.cs:388`) |
| 46 (block kind), 51 (card control) | code + 4.3; code + 4.6 |
| 49 (picture-row look) | 5.2 |
| 52 (Navigation Bar labels) | 4.6 (a card-only part); a new property of the generic bar is declared in 1.2 first (Q0) |
| 57 (licence-expiry field) | schema code; the value 3.3.4; the chip 5.1 |
| 58 (audit) | 5.1 |
| 60 (Wall Kit) | 5.4 |
| 61 (Warm dusk at 19:00) | 5.2 + 3.1 On the wall |
| 63 (route across walls) | 6.1 |
| 66 (default scoring for every rally) | **pending D21** (6.0) |
| 69 (German voice) | 7.1 (8.1 only reads coverage) |
| 70 (mascot outfit) | 7.1 |
| 71 (guide music track) | **pending D20** (7.0); provisional 7.1 |
| 74 (Places developer row) | Scene view overlay (Q2a) |
| 75 (Library Lab row: slow network) | preview bar (Q2a) |
| 76, 77 (Japanese, pt-BR) | 8.1 |
| 78 (term), 79 (one POI's synonym), 80 (Texts filter) | 8.2; 3.3.1; 8.3 |

**Score:** 75 of 80 land on one node now (94 %). The other 5 (10, 22, 42, 66, 71) wait for D18-D28 and have a provisional home. A5's caveat stays: 21, 22, 36 and 52 need one fact (the wall count, whether it was moved, whether the option is declared).

### 3.3 · The mock v3's 15 ambiguities (A6), settled

| A6 # | Question | v2 answer |
|---|---|---|
| 1 | Does a route page about a place move its media up? | No: routes are readers (§1.1). |
| 2 | Do links count as uses? | No: a link is an action of its source Media here (§1.1, §2.2). |
| 3 | Move up with shared files | The component offers to move its files; a file still used by components that stay is left, "Outside its home" (§1.5). |
| 4 | App-level media in a one-wall app | The media stays in the wall's Media; the use stays App-level (1.6); Move to App with a second wall (§1.5). |
| 5 | A block's media swap or the Media here's content? | Content: the Media here cell picks the component (§1.4). |
| 6 | Placement versus surface; intensity | Placement is where on the wall; intensity is for the wall only (§1.4). A card Media here declares its cue and its look pick. |
| 7 | The hero's name and summary | The hero shows the POI's name and summary (3.3.1) by default; an own title is a declared property of the Header block (3.3.7) (A1 B12). |
| 8 | One-use card-part looks | Allowed ("Used by 1"); the look list filters "Used by 0 or 1"; looks never move down (E1). |
| 9 | Templates: Apply where? | At the instance; Detail Card shows "Picked in" links (E2). |
| 10 | "What it does" per kind or per presentation | Per presentation of each use: 5.1 may list one component in two groups (a view). |
| 11 | Buttons on tap versus the On-tap look | The On-tap look owns the layout and "At most N"; which buttons a POI has is 3.3.6 (D10). A button's media plays In a card (EFFECTS §8.12) with the look its button cell picks; Automatic uses the kind's default In a card look. |
| 12 | Who owns an Explore entry's word? | The menu (1.3); it defaults to its target's name, and the entry may set its own (a declared content property). |
| 13 | A wall-wide guide line that fires media | The line → 7.4 (no single place owns it). The media → its target's On the wall, cue Guide line (EFFECTS §8.8). |
| 14 | Texts check coverage of component words | Hotspot labels, animation names, link and button labels are content words of the component; the Texts check lists them (filter "Media") (8.3). |
| 15 | Undo grain for text | One Undo step per field edit, committed when the field loses focus (guess: neither kit was checked) (§8). |

---

## 4 · The index (the target tree, in detail)

Each table is one tab. Columns: the node; its **role**; what it **owns** (its home); what it **never owns**, and the sibling that does; its **data**; its **Unity** counterpart; where it comes **from**.

### 4.0 · Editor tools (outside the tabs)

v1 listed three of these "outside the tabs". Version 2 lists all the audits found. Whether this becomes a numbered node "0 · Editor tools": **PROPOSED (D18)**. The rows' home is settled either way.

| Group | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| Editing | Undo / Redo; the wall picker (which wall and config file is open); Save (the Lab saves as it goes) | anything in `D` | `ui`, history | Undo / Redo (`U:POIEditorToolWindow.cs:616-626`); Config path (`:555-560`); Save All to JSON + Copy to StreamingAssets (`:600-614`) | B `B:editor/shell.js:26-41`; W shell:43-45; A3 W2a, W4 |
| The profile bar | the visitor stand-in (Theme, Mode, Audience, Visit length, Text, Motion level, Language) **and the editing scope**: it picks which variant the rows of 1.1 and 1.2 edit, marked "from Premium · ↺" (A2 F22) | the visitor's real choice (→ `P`, 1.3 Settings) | `P` stand-in | none | `B:editor/kit.js:98-123`; `W:34_profiles.js:122-127` |
| The preview bar | Follow my edits, phone language, phone Reduce Motion, Start the app, Later launch, Device, Camera, Lab wall (Ribeira / Belém), the clock "Today is", device tier, battery saver, offline, slow network, its Shown switch | a feature's own demo (→ its row) | `LAB.phone`, `LAB` | none | `B:phone/preview-bar.js:10-24`; `B:guidance/editor.js:963`; `B:screen/device.js:31`; `B:world/markers.js:21`; W device, Play, HUD, keys help, camera sliders (shell:12-21; `W:12_device.js:119-127`) |
| The Scene view | the Phone or Scene switch; Wall, Style, Precision and Life modes; drawing tools; handles (a model's offset, Compare's corners, Wall Life anchors); overlays (show regions, anchor error); "✦ Add effect" | **every value it writes** (→ Places: shapes, anchors, corners, offsets; Global Scene: style previews) | `ui` | Unity's own Scene view: Move and rotate markers, the Verified lock (`U:SpecificMarker/…MarkerSceneEdit.cs:16-167`); Focus in Scene (`…SpecificMarker.cs:180-185`) | call 14; W shell:5-30; A4 #36 |
| Editor navigation | the steps bar; the accordion bar (Collapse all, One open at a time); Open to level, Find, category chips; Show each row's demo; the file:// notice | -- | `ui` | none | `B:page/page.html:7-11`; `B:editor/accordion.js:23-35`; `B:editor/card-tab.js:11-12`; `B:editor/demo.js:62` |
| Unity-only chrome (DEV) | streaming path, marker prefab, wall mesh; Load and Clear Rig; the Play / Build gate; the dev-feature build check; Reset Hidden Messages; the Dev, Fonts and Log menus; Regenerate USS; the `.vtt` importer; generators | -- | Editor-only | `U:POIEditorToolWindow.cs:148-235, 561-595`; `E:DevFeatureBuildCheck.cs`; `E:DevTools/*`; `E:Fonts/*`; `E:Theme/ThemeUssGenerator.cs` | A3 W2b-W9, T3, T7, T10-T13 |
| The assistant's panel (later) | the panel where the Claude / MCP assistant works (LAB ONLY) | its jobs, providers and spend (→ PROPOSED 5.7, D22); its outputs (→ Drafts at their home's Media) | -- | -- | A4 #68 |

### 4.1 · App

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 1.1 Profiles | [R] | the **audiences** (name, Shown as, age band) and **visit lengths** (Shown as, About minutes, POIs at rest, Card text layer, Deep-dive block, Pointers at most, Longest tour); each one's named picks of **any declared option** (a look by name, the mascot's liveliness, Guidance level, a kind's option such as Knowledge Check's Try again for Family; A4 #60), listed as "What this audience changes"; **Interests**: the emphasis rule (glow and ★ on markers, first among pointers) and which categories are offered | a look's values (→ 2.x, 4.x, 5.2, 7.1); the theme's tokens (→ 1.2); the interest list (→ 2.1); where and how the visitor is asked (→ 1.3 Onboarding, Settings and You); the pointers themselves (→ 1.3 Pointing: 1.1 only caps them) | `D.app.audiences`, `D.app.times` (`B:core/profile.js:23-30`); `D.app.onboarding` split (the options here, the page in 1.3) | `config.json` app settings (new) | B `ap:prof` (`B:editor/app-tab.js:55-81`); W `W:34_profiles.js:313-346` |
| 1.2 Design system | [D] | **the theme** (Premium, Playful) per mode: colour roles (incl. `labels`, `tags`, glass, panels, icon buttons), type and the text steps, spacing and shape, **depth, motion and touch** (shadows, blur, scrim, timing, easing, touch thresholds; the chrome's step-back and parallax over the camera, A4 #20); Under Reduce Motion (Fades / Cuts) and the app's Reduce Motion default (call 13); the app's default theme and default mode; **look assets:** Fonts (one library for the UI and the marker labels), UI icons (Playful's doodles too); **the UI components shared by several screens, or by screens and cards:** button, icon button, chip, segmented, switch, slider, row and list, tile, panel, sheet (its stops, grabber), top bar, the navigation bar's look, dialog, messages (toast, banner), badge, progress, loading, bubble, choice, the Reconstruction label and "How we know" sheet; each with options, declared properties, Aa, demo; **LAB rows:** Free colours, the kit page background, Additions for the ThemeAsset. **Provisional (D23):** the wall's theme picks (DC30). | a part used on one screen (→ 1.3); only in cards (→ 4.3, 4.6); only by the guide (→ 7.1, 7.2); finding parts (→ 2.6); media looks (→ 5.2); marker symbols (→ 2.4); the app's destinations (→ 1.3 Main AR); an audience's picks (→ 1.1) | `D.theme` (`B:core/theme.js:18`), `D.wall.theme` (DC30), `D.app.motion` (`B:services/motion.js:14`) | ThemeAsset, `Theme.default.uss`, `CardTokens.uss`, `Runtime/UI/Components/`; FontKeyLibrary (`R:UI/World/Markers/FontKeyLibrary.cs`) | B `ap:look`, `ap:depth`, `ap:free` (`B:editor/app-tab.js:47-96`); W `W:32_design.js:300-350`, `W:24_tab_app.js:538-560`; call 17 |
| 1.3 Screens | [I] + [D] | **Start** (loading lines, its words, its own picture). **Onboarding** (W's questions and the offered rows "Ask the look, who, how long, interests; quick icons; language icon"; owner of the merged first run: D28). **Main AR screen:** the action bar (arrange; its buttons, which are the app's destinations; the mascot's slot), where the finding parts sit (search field position, shape and voice set as declared properties, the gear, the category filter's place), Where am I (the minimap's place, "Near …"), Help (the tracking hint), Names on the wall offered, Pointing (its look, when it leaves the screen, how many, pick by, from level, how far), Zoom buttons (A3 G36). **On tap:** the app's default layout pick, the base button order and Auto rule (D10), button labels and short labels, when the phone moves, Ask field; **its looks [D]:** On-tap layouts (what appears around the marker: ring, pulse, spotlight; tag and its placement; actions; distance; **screen card**, a pick of 4.1's declared "opens at", A2 F17), tag looks (provisional, D25), button groups (radial, capsule, in the tag, dock, tiles; at most; labels under icons); **Coming soon on the wall** (badge, line; call 14, A4 #32). **Explore menu** (entries; an entry's word defaults to its target's name). **Settings and You** (the areas offered; every offered row: the guide's choices, Tips and Games on the tour (A1 #124), Downloads, Detail level, Sound of the place, hand gestures; the "How to use the card" entry, which opens 7.4's walkthrough; Audience in Settings words; You: stats, saved places, favourites). **Capture and share** (planned: tools, the souvenir frame, label and credit layout, share targets). **Album: PROPOSED (D21).** | the finding parts' options and words (→ 2.6); a wall's or level's On-tap pick (→ 2.4 default picks, 2.2); a POI's buttons (→ 3.3.6); tag colours (→ 1.2); how the marker itself reacts (→ 2.4); the card's soon state (→ 4.6); the coach mark (→ 7.4); the ✦ button's options and its menu (→ 7.2); the mascot's portrait (→ 7.1); what an entry opens (→ Experiences, Places) | `D.app.settings` (`B:core/state.js:32`), `D.app.main`, `.explore`, `.tap`, `.soon` (W); On-tap looks in the look registry | UI Toolkit screens (new); `zoom_settings.show_ui_buttons` (per wall today, E6) | W `W:24_tab_app.js:375-530`, `W:31_main.js:24-163`; B `ap:set` (`B:editor/app-tab.js:100-107`) |
| 1.4 Sound and haptics | [D] | haptics, strength, sounds (named **UI sounds**, look assets), volume, **feedback events** (was "the moments table": a named event → haptic + sound; a game, card or screen picks one), **the audio mix** (the voice ducks music and the sound of the place) | what plays at once (→ 1.5); the guide's music settings (→ 7.1); sounds played on the wall (→ their Media here); which sound a card event plays (→ 4.1) | `D.card.fb` (`B:phone/feedback.js:2`) → `D.app.feedback` (guess) | AudioSource one-shots; native haptics | B `s4h` (`B:editor/card-tab.js:111-116`) |
| 1.5 Policy | [R] | **what plays at once:** showcase moments at once, loops in view, audio overlap (switch or queue), when earbuds disconnect, with the screen locked, the Android earbud check (A1 B11, A3 D7-D8); device tier, battery saver, lower the phone, freeze the frame, the budget rules; the second reviewer (Off; On for institutions); hand tracking used; the visitor gate (read only); the pack tier budgets, "offer before the visit on Wi-Fi", Showcase streaming; social switches for shared moments (later). **Provisional (D22):** the packs and the pack meter. | a wall's budget value (→ 3.1); a kind's cost (→ code); a wall's marker effects on or off (→ 2.4); the mix (→ 1.4) | `D.app.policy` (proposed; M:233) | `EffectDirector`, `EffectGateRule`; `CCD:351, 355` | M (M:921-945); A1 #73-74; A3 D7-D8; A4 #52, #75 |
| 1.6 On every wall | [I] | App-level Media here (uses that play on every wall); **App media**, the home of media shared by several walls (with one wall, it stays in the wall's Media, §1.5); cross-wall routes, a read-only list [V] (F23). **App-level looks: PROPOSED (D27).** | wall-level media (→ 3.1); routes (→ 6.1) | `app.json` (M:398) | `EffectUse` at App scope | M (M:942-944) |

### 4.2 · Global Scene [D]

The wall's marker system. A POI only picks (Places).

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 2.1 Categories | [D] vocabulary | the category table: label (every language), colour, symbol pick, its keywords column, its **interest label** (optional; A2 F15) | a POI's category (→ 3.3.1); the symbol files (→ 2.4 Symbols); the emphasis rule (→ 1.1) | `category_styles` (`WCD:93, 381-408`; `label_by_language` `:392`) | Marker › **Category Symbols** (`U:GlobalScene/…MarkerDesign.cs:57-133`), `DefaultCategoryStyles` | W `cats` (`W:21_tab_global.js:10-11`); U |
| 2.2 Hierarchy Levels | [D] vocabulary | each level: name (every language), priority, layers (point, region, tag, model), its picks (point, region, tag, model and On-tap looks), **its own declared values over the wall's defaults**: size, show label, label style (over 2.3), marker effect picks, spin ring, reveal delay and duration, facing (over 2.5), keywords (A3 G24-G27, A2 F23, F36) | the looks (→ 2.3, 2.4, 1.3, 5.2) | `hierarchy_levels` (`WCD:466-533`) | Hierarchy Levels (`U:GlobalScene/…GlobalScene.cs:109-372`); its "Aa" button → **Label style** | W `levels` (`W:21_tab_global.js:154-159`); U |
| 2.3 Labels, Text & Fonts | [D] | the **marker label looks**: shown (always, on tap, off), chip or halo, gap, size, face (a pick from 1.2's Fonts), position; the wall's default label look (A2 F10). **Tag looks: PROPOSED (D25).** | a label's words (→ 3.3.1 the name); label colours (→ 1.2 `labels` role); the fonts (→ 1.2) | `label_*` (`WCD:55-66`) | `LabelsAndFonts.cs` | U; B locked (`B:editor/global-tab.js:8`); W `W:21_tab_global.js:14`, `W:33_markers.js:251-253` |
| 2.4 Markers | [D] | **the marker looks:** point, region (with its fill's nested media options: fit, opacity, plays; A2 F5), badge, outline, marker effects (pulse, ripples, halo, beacon), intro, idle, **how the marker itself reacts to a tap** (A2 C6); each named, based on a framework look vN ("base updated: review"), "Used by N · N overrides"; **the wall's default picks** (point, region, label, tag, On-tap layout, marker effects on); the **badge categories** table; **the condition scale** (outline levels, read by the Status block); **Symbols:** the wall's symbol set and outline ring sprites (`MarkerAssets/`), a one-POI symbol ("Used by 1"), the framework's symbols read only | a POI's pick (→ 3.3.3); a level's pick (→ 2.2); label looks (→ 2.3); the category rows (→ 2.1); what appears around a tapped marker (→ 1.3 On tap); a model's look on the wall, wall effects, the wall reveal (→ 5.2); UI icons (→ 1.2) | marker fields (`WCD:16-48`), `effect_defaults` (`:248-366`), `badge_categories`, `outline_levels` (`:97-101, 412-462`), `marker_icon_library_resources_path` (`:87`); the look registry (proposed) | `MarkerDesign.cs`, `Effects.cs`; `SpriteKeyLibrary` (`IconLibrary.asset`); `MarkerSymbolTexturePostprocessor.cs` | U; B locked; W point styles (`W:33_markers.js:220-263`), region styles (`W:21_tab_global.js:51-147`) |
| 2.5 Orientation · LOD · Zoom · Displacement | [D] | how markers face, thin out, cluster and make room; **zoom behaviour** (range, gestures; the markers follow the zoom) | the zoom buttons (→ 1.3 Main AR); a level's facing (→ 2.2) | `WCD:656-790` | `Orientation.cs`, `LodZoom.cs`, `Displacement.cs` | U; B locked |
| 2.6 Select, Filter & Search | [D] | **what search and filters find and how they behave:** selection, matching, typo tolerance, facets and dimming, results and views, recent searches, suggestions, "places / places and questions", keyword fields, voice search; **the finding parts** with options and Aa: Search box, Filters button, results panel, no-results messages, voice indicator, **minimap** (dots, size, projection, bounds) (A1 B6, A3 G44-G48) | where they sit on the main screen and which are shown (→ 1.3); synonym groups (→ 8.2); a POI's keywords (→ 3.3.1); a table row's keywords (→ 2.1, 2.2, 2.4); the answers to questions (→ 7.5) | `select_filter_search`, `search_fields` (`WCD:133-141`) | `SearchFilter.cs` | U; B (`B:editor/global-tab.js:4, 11`) |
| 2.7 Test (was "Test & validate") | [LAB] | the Lab's simulated alignment error; notes on the Style and Precision views. Unity's per-section Test sub-foldouts stay at the end of each section (DEV, Q2b). | the measured alignment error (→ 3.1 Tracking); the Reduce Motion stand-in (→ preview bar) | `D.test` (W) → `LAB` | DomainTest per section (`U:Shared/…DomainTest.cs:28-44`) | W `rs_test` (`W:21_tab_global.js:39-42`) |

### 4.3 · Places [I]

A tree: the wall, then its zones (shapes with no card), then its POIs (each opens a card). Picking a node shows its foldouts.
- **The tree** owns the list of places and **the POI order** (Unity's ↑ ↓, `U:SpecificMarker/…SpecificMarker.cs:195-209`; guess: the visitor sees it as the "N." numbering; A3 S3).
- Every Media here is edited here, on its target (EFFECTS §5.9). Every media item made for a place is edited in that place's **Media**.

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 3.1 The wall | [I] | name and config; **Tracking:** Immersal map id, reference photo, planes and photo poses (§8.5), georeference, GPS unlock radius, QR code, fine-lock reference photos per panel (with light and review date; never shown to visitors, so not Media), the **measured alignment error**, field-test results (read only); **safe standing spots**; Budget (value + meter); **Rights and permissions** (artwork licence, scanning permission); Sources for wall-home media (guess); **Start from a kit** (applies a Wall Kit, "Compare with the kit"); **Media** (home `media/_wall/`, incl. the wall's own stock); **On the wall** Media here; Everything on this wall (V4). **PROPOSED:** Questions (D19), Theme picks (D23). | the budget rules (→ 1.5); the marker system (→ Global Scene); look assets (→ their domain); the Lab's simulated error (→ 2.7) | `D.wall` (`WCD:11-12`); M `walls[]` (M:237-255) | `WallConfigData`, `ImmersalWallTracker`; `media_resources_path`, `default_media_library_resources_path` (`CCD:24-28`) | M; W `W:21_tab_global.js:5-9`; B `s1m` (`B:editor/texts.js:51-53`); A4 #79-83 |
| 3.2 A zone | [I] | name, shape (area, line, point); **Media** (`media/zones/<zone>/`); **On the wall** | a card or a Guide script (zones have none: a line about a zone → 7.4) | `D.wall.zones[]` (proposed; M:256) | `WallZone` | M, new |
| 3.3.1 POI · Identity | [I] | name and summary (**every language**, DC34); **what the place is:** category, level, keywords (and one-POI synonyms), **Readiness** (Ready / Coming soon), **Condition** (has one, level, %, unknown), **Solemn point** (A1 #45); reactions on or off (later, guess) | the tables (→ 2.1, 2.2, 2.4); its marker's look (→ 3.3.3) | `pois[]` (`WCD:540-608`) | Marker Style › Category, Hierarchy Level; Outline › status; Summary & Keywords (`…SpecificMarker.cs:347-624`) | W `W:23_tab_specific.js:16-27`; U |
| 3.3.2 Position and shape | [I] | position, facing, the Verified lock, lat / lon (derived), region shapes, knots | the shape types (→ code); a shape's look pick (→ 3.3.3) | `poi.position`, `poi.world.shapes`, `editor_rotation_*` | Position (`U:SpecificMarker/…PositionTabs.cs:59-123`), `MarkerSceneEdit.cs` | W `W:23_tab_specific.js:20, 63-96`; U |
| 3.3.3 Marker look | [I] | **picks only, plus declared properties:** layers over its level's, point look, region look per shape, label look, badge category, custom symbol (picked from 2.4's Symbols), On-tap layout (default: its level's), a region look's declared media (the file from 3.3.4) | values (→ 2.3, 2.4; E1, D17); category, level, condition (→ 3.3.1) | `poi.world.point_style`, `on_tap.tap_layout`, `badge_category`, `has_custom_symbol` (`WCD:591-608`) | Marker Style › Use Custom Symbol; Badge Style (`…SpecificMarker.cs:368-399`) | W `W:23_tab_specific.js:23-25, 69, 121`; U |
| 3.3.4 Media | [I] | the files and components made for this POI (`media/pois/<poi>/`), incl. effects with no file; each file's **record** and each component's **configuration** (§2.2), with their words in every language; the "Map and directions" component; Add; Move up | where it plays (→ 3.3.5-3.3.7, Experiences); presentation (→ 5.2); look assets (→ their domain) | `D.media[]`, `D.library.components[]`, each with a `home` (proposed) | Media Library (new); `*Kind` (M:361-394) | M (M:275-319); W `W:23_tab_specific.js:46-54` |
| 3.3.5 On the wall | [I] | this POI's Media here on the wall: the look it picks, intensity, placement (anchor shape, offset, corners), cue, links | configuration (→ 3.3.4); the Reduced form (→ the look, 5.2) | `D.wall.mediaHere[]` (proposed) | `EffectUse` | M; W Wall Life rows (`W:22_wall_life_rows.js:51-57, 82-83`) |
| 3.3.6 Buttons on tap | [I] | the quick buttons when the marker is tapped: Automatic or By hand (D10); show or hide per POI; each button cell's look pick (In a card) | the order and the layout (→ 1.3 On tap) | surface `buttons` (M:410-412) | new | M; W `W:23_tab_specific.js:128-133` |
| 3.3.7 Card | [I] | Sections hidden on this card; Card starter (apply); the blocks in order with their picks and **declared properties** (Unity: variant, display, emphasis, Component Overrides, Row options, row motion and tap; B: Section, Entrance, Tap, Frame, Reading time, Open Row words, Page chrome); each block's content in every language; its **Media here cells** and their links (Show it on the wall, default On); the Header's own title (default: the POI's name); a Knowledge Check's picks from the question bank (A4 #59); the Sources block; the pages (Story, Gallery, Header); the card's warnings | kinds' defaults and looks (→ 4.3); templates (→ 4.5); a file's caption, credit, licence, poster (→ 3.3.4); questions (→ 3.3.8) | `D.poi.card` (`B:core/content.js:3`), `D.poi.story`, `D.poi.hero`; U `pois[].card`, `BlockInstanceData` (`CCD:402-451`) | Card Content, `CardStarter.cs`, `ComposedBlock.cs`, `ElementPreview.cs`, `ElementRowEditor.cs` | B `B:editor/marker-tab.js:17-109`; U |
| 3.3.8 Guide script | [I] | the place's tour: its **source** (Written / From the card), steps (Does, Keep, Order, Says, Time, mood, Spots it names, After the gesture, Tell me more); **Questions** (the place's one bank: quiz, guess, hints); the place's game words (Don't say it!'s word and span; Find it's point, step and name); jokes; remarks about this place; Suggested questions; **the tour's end for this place** (its picks, its end block, its own questions) (A1 B3) | the tour's rules (→ 7.2); the games' rules (→ 7.3, 6.2); lines no single place owns (→ 7.4) | `D.tour.guideSteps` (`B:guide/tour.js:7`), `D.tour.tours.<poi>.src`, `tourQ`, `tourGuess`, `tourWord`, `tourFind`, `ptJokes`, `D.guide.tePicks.<poi>`, `teBlock.<poi>` | GuideTour (new) | B `B:guide/tour.js:165-180`, `B:guide/autotour.js:497-541`, `B:guide/tour-end.js:280-288`, `B:guidance/editor.js:842-1279`, `B:guide/dock.js:287` |
| 3.3.9 Audiences | [I] | what each audience reads on this place; which blocks each sees. **"Audiences and times" (per visit length too): PROPOSED (D26).** | the audiences (→ 1.1) | `D.words.ov` (`B:audiences/audiences.js:16`), `D.app.audiences[a].hidden` | new | B `B:audiences/audiences.js:71-90` |
| 3.3.10 Lenses | [I] | which **topics** each block, row and step is about; the tagged count | the topics (→ 4.7) | `D.wall.tags` (`B:audiences/lenses.js:6`) | new | B `B:audiences/lenses.js:47-52` |

### 4.4 · Detail Card [D]

The design every card and page follows (D2). No place's content lives here.

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 4.0 Test (was "Preview & Test") | [LAB] | the demo card (Tile on every card, Demo components), Saved answers and Forget; Unity: Show demo card, Demo point and stop, Reset saved card state, Open Gallery (DEV) | Show each row's demo and the preview bar (→ Editor tools); a part's own demo (→ its foldout) | `LAB.test`, `LAB.rowDemo`; Unity's `demo_card` → Editor-only state | Card Container › Test (`U:DetailCard/…DetailCard.cs:90-160`) and each section's Test | B `s0` (`B:card/hints.js:51-54`, `B:card/controls.js:40`) |
| 4.1 Card | [D] | **Sheet** (enable, opens at, half max, full, tap outside, the phone's Back); **Card layout** (Scroll / Accordion, Open one at a time, top band, swipe strips; A3 D17, D20); **Sound**: which named sound (1.4) the card plays on each card event (F11); Next card peek (Unity has it; B dropped it, `B:card/controls.js:27`); **Mini player** (its look, resume, keep audio) | what plays at once, earbuds, locked screen (→ 1.5); the sheet component (→ 1.2); default mode and Reduce Motion (→ 1.2); languages (→ 8.1); media folders (→ 3.1); the Mini player's place on the wall (→ 1.3) | `D.card.cardCfg` (`B:card/sections.js:8`); `container` (`CCD:329-361`), `navigation.layout`, `accordion_one_open` (`CCD:206-208`) | Card Container; Navigation › Shape › Layout | B `s1` (`B:editor/card-tab.js:19-24`; `B:card/controls.js:28-39`); U |
| 4.2 Sections | [D] vocabulary | all sections (open or cards, glass light, rim light, block order, families and group by, Next up); **the section style** (start and divider: picks of 4.4's card effects; motion: a pick of 4.4's card motions; colour, intensity, tint depth; replay; vary); each section: name (every language), icon, chosen icon, colour, start, shown, its **families** (A3 D13, D16, D18) | the named edges and motions (→ 4.4); the navigation bar part (→ 4.6); a place's hidden sections (→ 3.3.7) | `D.card.secCfg`, `D.card.sections` (`B:card/sections.js:9-10`); `sections` (`CCD:90-116`), `navigation.bar.items`, `families`, `block_order`, `group_by` (`CCD:159-164, 222-297`) | Sections; Navigation › Bar Groups, Block Order, Families | B `s2` (`B:editor/card-tab.js:28-46`); U |
| 4.3 Blocks | [D] | each block kind: offered, default variant, its options and **declared properties**, default words (Aa), its preview on the card, its full page, its demo; the kind's own defaults (hero motion pick, words on picture, rows; Place in AR's distance, size, height); **element looks** for non-media elements (title, eyebrow, heading, lede, paragraph, callout, pull quote, list, map, timeline, swatch row, divider, spacer), with Aa and demo content; **block layouts** (linked, D4); the guide's entries on a card: Start the guide on the Header, the Guide block (A1 B4) | media kinds' looks and media defaults (fit, scale mode, keep model, captions on) (→ 5.2); a place's blocks (→ 3.3.7); the controls (→ 4.6); what the guide does when started (→ 7.2) | `D.card.blockDefs` (`B:card/blocks.js:20`), `D.blocks.styles`, `.patterns` (`B:core/state.js:70, 96`); `kinds`, `field_defaults` (`CCD:369-387`) | Block Library (`…DetailCard.cs:200-298`) | B `s3e`, `s3p`, `s3b` (`B:editor/components.js:92-113`; `B:editor/card-tab.js:102-108`); U |
| 4.4 Motion and card effects | [D] | the named **card motions** (entrance, transition, with the scroll, emphasis, imported, by itself), interactions, **card effects** (edges, line dividers, light: fade, tone, living glass, rim light; moving: reveal, drift; A1 B10), the card's arrival transition and the dim behind it; their **look assets** (imported animation files, edge strips, divider pictures) | timing and easing tokens (→ 1.2); a control's own motion option (→ 4.6); haptics (→ 1.4) | `D.blocks.motions`, `.inter`, `.effects` (`B:core/state.js:34-61`) | new (looks) | B `s4m`, `s4i`, `s4f` (`B:editor/components.js:46-89`) |
| 4.5 Templates | [D] copied | Card starters; Block templates; Page templates for experience pages; each shows "Picked in" | block layouts (→ 4.3); Wall Kits (→ 5.4); applying (→ the instance) | `block_templates` (`CCD:57, 128`); starters in code | `BlockTemplates.cs` (drawn inside the Block Library foldout, `…DetailCard.cs:251-252`), `CardStarters.cs` | U; B (`B:editor/marker-tab.js:51, 78`) |
| 4.6 Card Controls | [D] | each card-only part as one foldout (options, declared properties, Aa, demo): Navigation bar, Section pager, Open Row, **Expand Row** (shows 4.1's Open one at a time), Back, Breadcrumb, Previous / Next, Top bar, Page chrome, Locate button (its Style is a closed option), Sticky action, Glossary popup, Term page, Contents sheet (built), Placed model chip (A3 D11), **jump motion** (A3 D21b), page foot, section opener, block frame; **Loading and states**, incl. the soon state and its page text (call 14); Hints (V6); the Picture viewer's and Video player's **words and Shown** | the viewer's and player's look values, captions on at start, the counter (→ 5.2); Settings (→ 1.3); a term's content (→ 8.2); the generic components (→ 1.2) | `D.card.ctl` (`B:card/sections.js:17`), `D.card.states`; `navigation`, `CardComponentSettings` (`CCD:140-191`), `strings` (`:37`) | Navigation Bar, Locate Button, Card Components; Card Texts dissolves into each Aa (DC31) | B `s5` (`B:card/controls.js:62-95`; `B:editor/texts.js:71-83`); U |
| 4.7 See it as | [D] vocabulary | lenses on or off, the minimum topics, on the story page too, shown from; **the wall's topics** (a route's theme picks from them) | a place's topics (→ 3.3.10) | `D.card.lensCfg`, `D.wall.lenses` (`B:audiences/lenses.js:2-5`) | new | B `s8` (`B:audiences/lenses.js:37-46`) |

### 4.5 · Library

The wall's media domain: one view across every home, plus what no place owns (D14). Per wall for now.

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 5.1 All media | [V] | nothing of its own. Every file and component from every home (Wall, Zones, POIs, Routes, Games if D20, Guide, App, Framework stock), with a "Look assets" filter for licence audits; group by home or by what it does (per presentation); chips (type, review state, Unused, Outside its home, AI-made, licence); search; bulk review and licence; the review queue; the "Ready for visitors · media" line; "Used in N places"; "Edit in its home ›" | the records (→ their home's Media) | computed | Media Library window (new) | M (M:851-873); A4 #51, #53 |
| 5.2 Media looks | [D] | each media kind's named looks, In a card and On the wall: the **presentation** (§2.2: shown controls, defaults, gallery layouts, the viewer's and player's options, captions on, the counter); wall effects' looks (Warm dusk, the Wall Life presets, the wall reveal, time-of-day presets, portals, art styles); a model's look on the wall (scale, base, shadow, occluder, the rise); the sound of the place's look; each with Calm, Reduced and a still; based on vN | content, configuration, records (→ their home); marker, card-part and On-tap looks (→ 2.4, 4.3-4.4, 1.3); media drawn inside a marker (→ 2.4) | the look registry, media kinds (proposed); B's media element looks move here (DC5) | `EffectDefinition`, `EffectLibrary` | M (M:881-888); W model styles (`W:21_tab_global.js:23`); B `B:editor/components.js:99-100`, `B:card/blocks.js:44-50` |
| 5.3 Framework stock | read only | the framework's stock media | the wall's own stock (→ 3.1 Media) | `CardMediaLibrary` | `CardDefaultMedia.cs` (framework table) | B `s6m`; U (`…CardDefaultMedia.cs:47-81`) |
| 5.4 Wall Kits | copies | framework kits (read only) and the wall's own kits: sets of looks and uses copied onto a wall | applying a kit (→ 3.1 Start from a kit); card templates (→ 4.5) | (after P6) | `WallKit` | EFFECTS §5.7 |
| 5.5-5.7 | -- | **PROPOSED (D22):** 5.5 Packs; 5.6 Labels, credits and partners; 5.7 Authoring | -- | -- | -- | A4 B.3 |
| help | -- | the Kinds and cues reference | nothing editable | code | the kind registries | M (M:889-899) |

### 4.6 · Experiences [I]

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 6.0 Shared rules | [R] | **PROPOSED (D21):** defaults for every route and for every game of a type (scoring, found-by distance) | -- | -- | -- | A5 F22 |
| 6.1 Routes | [I] | name, type, theme (it picks topics from 4.7), minutes, icon (a per-theme variant is declared), stops (a target place, a line in every language, a page of blocks); **Media** (`media/routes/<route>/`); routes that cross walls (stored in `app.json`) | the wall media a stop fires (→ Places, cue Route stop); topics (→ 4.7) | `D.wall.routes[]` (proposed; M:443-456) | new | M; W `W:26_tab_experiences.js:5-8` |
| 6.2 Games | [I] | hunts (targets, found by, reward), quiz rallies (which places, scoring; V7), each with its page and icon. **PROPOSED:** each game's Media (D20); Collections (D21); questions about several places if D19 picks B. | one-place questions (→ 3.3.8); hunt zones (→ 3.2); the tour's mini-games (→ 7.3) | `D.wall.games[]` (proposed; M:457-462) | new | M; W `W:26_tab_experiences.js:12-15` |
| 6.3 Moments | [I] | named orders of existing Media here, by reference (D11); how one starts (the visitor; a date: later) and Shared (later) | a single toggle (→ 3.1 On the wall, cue Button); a continuous control such as a time slider (→ the kind's control, code, with its look in 5.2; A2 F31) | `D.wall.moments[]` (proposed) | Timeline (guess) | W `W:26_tab_experiences.js:9-11` |

### 4.7 · Guide [D]

B's six sections (`B:editor/guide-tab.js:15-21`). Each guidance item carries its own words (`gd:i:*`, `B:core/words.js:413-414`). Any value keyed by a place is not the Guide's: it lives in Places › the POI › Guide script, and the Guide shows it read only with "Edit in the Paço ›" (A1 B3).

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 7.0 Media | [I] | **PROPOSED (D20):** the Guide's media home (`media/guide/`): music tracks, voice recordings. Provisional: the rows of 7.1. | -- | -- | -- | call 19; A5 F21 |
| 7.1 The mascot | [D] | who; **look** (characters, glaze, pattern, light, corners, model, preview; its models and pictures are look assets; model tools LAB); **voice and guide** (call 4: voice sets, coverage, speaking now, speeds, speed, a line with no recording, spoken answers, voice of the answers, ElevenLabs model; **music**: bed, volume, under the voice, track, credit; **captions** on; Voice in this browser LAB); **speech on screen** (highlight, trail, glide, words during a tour, height, a tip's bubble, the panels in dark); manner; **the mascot's moments**, on any screen (its portrait in the action bar's disc, the Mascot peek on the screen's edge; A2 F34-F35) | which choices the visitor sees (→ 1.3 Settings); its slot in the action bar (→ 1.3); the music and voice files (→ 7.0 if D20) | `D.guide`, `D.guide.voice` (`B:core/state.js:12-21`) | `GuideConfig`, `GuideVoiceSettings` | B `B:guide/mascot-profile.js:37-46`, `B:mascot/azu3d.js:85-91`, `B:editor/guide-voice.js:10-28`, `B:guide/tour.js:151-158`, `B:guide/highlight.js:60-63`, `B:mascot/size.js:18` |
| 7.2 The tour | [D] | fixed rules; tour from the card (with AI, words a step, teaser words, the mascot's intro lines per block kind); Tell me more; the tour's end (its rules and templates' words); **the Guide panel** (look, words, voice moving, speed button, starts at, controls at Mini, the talk button, sounds, suggested questions shown, the tour controls' words); **Ways in:** the Guide button (icon, side, label folds), **the ✦ menu and its entries** (Things to try, How to use the card, What next?), "the mascot stands on the wall only during a tour" (call 11), Start the guide glows, Continue the tour; focus; the tour's movement; invite to try | a place's script, its tour source and its end picks (→ 3.3.8); captions and music (→ 7.1); the Header's Start button and the Guide block (→ 4.3) | `D.guide.*`, `D.tour.tours` | GuideConfig | B `gt1` (`B:guide/tour.js:149-162`, `B:guide/autotour.js:495-508`, `B:guide/tour-end.js:278-291`, `B:guide/dock.js:272-285`, `B:world/guide-button.js:136-139`) |
| 7.3 Games on the tour | [D] | on, one beat per, at most, liveliness, per audience; each game's rules (the quiz, guess the year, Don't say it!'s tap window and false taps, Find it's give up and hint after, the breather); asking during a game | per-place words and questions (→ 3.3.8); standalone games (→ 6.2) | `D.guidance` group `ontour` | new | B `B:guidance/editor.js:1066-1251`, `B:guide/game-ask.js:320-332` |
| 7.4 The mascot speaks up | [D] | overall (Guidance, **Guidance level** (was Preset), talkativeness, help, limits, freshness, memory); the app's groups and each item with its words (per audience, returning visitor); What's in view (its one switch); Fun (joke picks, seasonal); sequences (How to use the card); **the coach mark** (A2 F27); lines no single place owns; **provisional (D28):** First pages | a line about one place (→ 3.3.8); the "In Settings" entry (→ 1.3) | `D.guidance` (`B:guidance/catalog.js:21`) | `GuidanceCatalog` asset | B `B:guidance/editor.js:140-1040` |
| 7.5 Ask the mascot | [D] | what the visitor sees (answers from, link cards, trace); Ask about the view (shows What's in view's state, "Edit ›" to 7.4); **What it reads** (was "Library"); its tools, targets and actions; the engine; Services and keys, the test console (LAB rows) | Names on the points (→ 7.6) | `D.agent` (`B:agent/agent.js:2`) | GuideConfig (Ask) | B `B:agent/agent.js:143-165`, `B:world/camera-ask.js:70-72` |
| 7.6 Test (was "Preview & Test") | [LAB] | the voice test, Show next now, Why not now?, Log, the visitor (new visit, leave for 31 min, reset), Details, Simulate a visit; the visitor-settings stand-ins (Tips, Games on the tour, Screen reader); Names on the points (moved out of `D.wall.camCfg` into `LAB`) | Start the app and the clock (→ the preview bar) | `LAB`, `ui` | none | B `B:guide/voice-test.js:29-36`, `B:guidance/editor.js:264-280`, `B:agent/scenes.js:69` |
| read only (V5) | [V] | Lines that play media | editing them (→ Places, on the target) | computed | -- | M (M:817-822) |

### 4.8 · Languages & Terms

The wall's languages and shared words. No word's home is here except a term's own words.

| Node | Role | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|---|
| 8.1 Languages | [D] | the languages, locales, fallback, Opens in, another region; **Ready for visitors** (read only: words, voice coverage, grammar pack, alt text and captions N of M) | the voices (→ 7.1); the visitor's language (→ `P`); media readiness (→ 5.1) | `D.wall.langs` (`B:services/language.js:22`) | `LanguageService`; `card_settings.languages` (`CCD:21`) moves here (DC32) | B `w1` (`B:editor/words-tab.js:38-75`) |
| 8.2 Terms | [D] | one list: glossary terms and **synonym groups**; each term's words, definition and page in every language; Used by; Try a word | one POI's keywords (→ 3.3.1); keyword fields (→ 2.6); the glossary popup's and Term page's look (→ 4.6) | `D.wall.terms` (`B:card/terms.js:3`); `glossary` (`CCD:40`) + `synonym_groups` (`WCD:142`) | `CardGlossary.cs`; Synonym Groups (`…SearchFilter.cs:180-185`) | B `w2` (`B:editor/words-tab.js:44-53`); U |
| 8.3 Texts check | [V] | nothing of its own. Every visitor word (interface; content; **words inside components**: hotspot labels, animation names, link and button labels; quiz questions, jokes, audience words, the hero's title, Open Row words, topic names) with "Lives in" and Go to; filters (Missing a language, Interface, Content, Media, New, Retired, App texts); edits the same value (D16); ↺ to the app's wording, then the framework's; export / import | a word's home; Editor words; LAB tools' words (A1 #5) | computed over `D.words.tx` and every content field | `CardStrings.asset`, `card_settings.strings` (`CCD:37`), every `LocalizedEntry` | B `w3` (`B:editor/words-tab.js:55-60`); U Card Texts as a view |

---

## 5 · The inventory map (every existing foldout, mapped)

Targets use version 2's node numbers (§4). The last column gives the audit items each row settles. **Bold "pending Dn"** marks an item whose home waits for a decision; the provisional home is named. Items the audits found OK keep version 1's mapping and are listed by group only.

### 5.1 · B (the merged Lab, audit A1: 181 items, 54 not OK)

Tab order today: Global Scene, Specific Marker, Detail Card (`B:page/page.html:25-27`), Guide, App, Languages & Terms.

**Outside the tabs**

| B today | v2 home | A1 items |
|---|---|---|
| Undo / Redo; the steps bar; the accordion bar; Open to level, Find, category chips | Editor tools (§4.0) | #1, #6, #7, #8 |
| The profile bar | Editor tools: the visitor stand-in and the editing scope | #2 |
| The preview bar and the rows modules add to it (Start the app, Later launch, Device, Camera, Wall); its Shown switch (`B:editor/texts.js:49`); Show each row's demo, On marker, Focus on what I edit → "Follow my edits" (`B:editor/demo.js:62`; `B:editor/card-tab.js:15-16`) | Editor tools | #3, #4, #69, #70 |
| The preview bar's own words (`s0bar`, `B:core/words.js:30-35`) | Editor words: not in the Texts check (B gives them their own owner kind) | #5 |
| Aa and Demo toggles; the json boxes; the file:// notice; the setup note (uses "Specific Marker" and "Patterns": old words) | as v1 | #9-#12 OK |

**Global Scene** (`B:editor/global-tab.js:2-11`)

| B today | v2 home | A1 items |
|---|---|---|
| Labels, Text & Fonts; Orientation; LOD, Zoom, Displacement; Hierarchy Levels; Badge; Outline; Effects (locked) | 2.3; 2.5; 2.5; 2.2; 2.4; 2.4; 2.4 (marker effects) | #13, #15-#20 OK |
| Marker (locked): shape and icon | 2.4; **its category table → 2.1** (citation fix) | #14 |
| Select, Filter & Search, incl. minimap and voice; › Search box; › Filters button | 2.6 (behaviour and the finding parts); 1.3 places them | #21, #23, #24 |
| › Synonym Groups (a link) | 8.2 | #22 OK |
| Onboarding hints › Wall hint (a link) | 7.4 | #25 OK |

**Places** (B's Specific Marker, `B:editor/marker-tab.js` and 12 modules)

| B today | v2 home | A1 items |
|---|---|---|
| Marker select; Position & Visual; Sections on this card; the card, its blocks, warnings, starter; Pages; Story rows, links, duplicate, checked | the Places tree; 3.3.2 / 3.3.3; 3.3.7 (starters' definitions 4.5, layouts 4.3) | #26, #27, #29-#41 OK |
| › each placed block's Section, Entrance, Tap, Frame, Reading time | 3.3.7, now named in its owns list | #32 (OK, words added) |
| Labels (locked, `:33`) | the label's words = the POI's name → 3.3.1; its label look pick → 3.3.3 | #28 |
| Header › Title · EN / PT (`:89`) | 3.3.7, the Header's own title, a declared property; default: the POI's name (3.3.1) | #42 |
| Header › Focus across, Focus down (`:92`) | 3.3.4, the picture's focal point in its record | #44 |
| Guide script › Solemn point (`B:mascot/azu2d.js:117`) | 3.3.1 Identity | #45 |
| a step's mood, Spots it names, After the gesture; Suggested questions | 3.3.8, now named | #52, #54, #55, #61 (OK, words added) |
| Guide script › steps, Says, Time, Tell me more, quiz, guess, hint, Don't say it! word, Find it, jokes | 3.3.8 | #46-#51, #53, #56-#60 OK |
| Audiences | 3.3.9 | #62, #63 OK |
| Lenses › the topic list | 4.7 (B draws it in Places today: B moves it) | #64 OK |
| Lenses › the tag matrix | 3.3.10 (its words: "topics") | #65 OK |

**Detail Card** (`B:editor/card-tab.js`, `components.js`, `texts.js`, `demo.js`, the `card/` and `audiences/` modules)

| B today | v2 home | A1 items |
|---|---|---|
| 0 · Preview & Test; Demo card; Saved answers | 4.0 Test | #66-#68 OK |
| 1 · Card › Sheet, Look | 4.1 (Look → "Card layout and top band") | #71, #72 OK |
| 1 · Card › Sound: When another sound starts, When earbuds disconnect (`B:card/controls.js:36-37`) | 1.5 Policy | #73 |
| 1 · Card › Mini player (`B:card/controls.js:38-39`) | its look, resume and keep audio: 4.1; With the screen locked: 1.5; its place on the wall: 1.3 (a reference) | #74 |
| 1 · Card › Media: Media folder, Own stock media (`B:editor/texts.js:51-53`) | 3.1 the wall › Media (B moves it) | #75 OK |
| 2 · Sections | 4.2 | #76-#81 OK |
| 3 › Elements: text, data and structure kinds | 4.3 element looks | #82 OK |
| 3 › Elements: the media and interactive kinds' looks (Picture … Scroll Story, `B:editor/components.js:99-100`) | 5.2 | #83 |
| 3 › Elements › each kind's Aa | 4.3 | #84 OK |
| 3 › Elements › each kind's Demo content (`B:editor/texts.js:27-28`) | stays on its element's foldout (4.3; a LAB demo, Q2b) | #85 |
| 3 › Patterns | 4.3 Block layouts | #86 OK |
| 3 › Blocks: each kind's own options, preview, full page, Aa, demo | 4.3 | #87 OK |
| 3 › Blocks › the media kinds' Look and media options; Video's Captions (`B:card/blocks.js:44-50`) | 5.2 (presentation); the block keeps one Media here cell (D13) | #88 |
| 3 › Blocks › Place In AR (`B:card/blocks.js:56-59`) | 4.3 (the kind's defaults); a model's real size → its component (3.3.4) | #89 |
| 4 · Motion › Imported animation's File (`B:editor/components.js:46`); Effects › Import an edge, Own strip picture (`:89`; `B:card/elements.js:115`; `B:card/controls.js:22`) | 4.4 look assets | #91, #95 |
| 4 · Motion, Interaction; Effects › Edges, Line dividers | 4.4 | #90, #92, #93 OK |
| 4 · Effects › Light (Fade, Tone, Living glass, Rim light), Moving (Reveal, Drift) (`B:editor/components.js:82-87`) | 4.4 card effects | #94 |
| 4 › Feedback | 1.4 (B moves it) | #96 OK |
| 5 · Card Controls: Top bar, Navigation bar, Contents sheet (built), Section pager, Open Row, Back, Breadcrumb, Previous / Next, Hints, Loading & states, Sticky action, Placed model chip, Glossary popup, Term page | 4.6 | #97, #99-#102, #104, #105, #107-#109, #112-#114 OK |
| 5 › Settings panel (a note) | 1.3 Settings and You (B moves it) | #98 OK |
| 5 › Expand Row › Open one at a time (`B:card/controls.js:84`) | 4.6 Expand Row, showing 4.1's one value | #103 |
| 5 › Locate Button › Style (`B:card/controls.js:89-90`) | 4.6 (a closed option, not a named look) | #106 |
| 5 › Picture viewer › Counter; Video player › Captions (`B:card/controls.js:93-94`) | 5.2; 4.6 keeps their words and Shown | #110, #111 |
| 6 · See it as | 4.7 | #115 OK |

**App** (`B:editor/app-tab.js`, `B:audiences/audiences.js`, `B:mascot/size.js`)

| B today | v2 home | A1 items |
|---|---|---|
| Profiles, Audience table, Time table | 1.1 ("Time" → "Visit length") | #116-#118 OK |
| Who's exploring (`B:audiences/audiences.js:62-63`) | its choices and their words: 1.1; the page, Where to ask, Try: **pending D28** (provisional: 1.3 Onboarding) | #119 |
| Audience in Settings (Aa) | 1.3 Settings and You | #120 |
| Look and mode; Depth and motion (write `D.wall.theme`, `B:editor/app-tab.js:82-86`) | **pending D23** (provisional: 1.2, DC30) | #121, #122 |
| Under Reduce Motion | 1.2 | #123 OK |
| Settings (offered rows) | 1.3; add the offered rows for Tips and Games on the tour | #124 OK |
| Free colours (LAB) | 1.2, a LAB row on its foldout | #125 |

**Languages & Terms** (`B:editor/words-tab.js`)

| B today | v2 home | A1 items |
|---|---|---|
| Languages; Terms; Try a word; Texts check | 8.1; 8.2; 8.2; 8.3 (B's list must add the hero's title, quiz questions, jokes, audience words, Open Row words, topic names) | #126-#131 OK |

**Guide** (`B:editor/guide-tab.js`, `B:guidance/editor.js`, and the `guide/`, `mascot/`, `agent/`, `world/` modules)

| B today | v2 home | A1 items |
|---|---|---|
| Who; Voice and guide; Speech on screen; Manner; Moments | 7.1 | #133, #136, #139-#141 OK |
| Look: characters and styles | 7.1 (Q8: the mascot's look) | #134 |
| Look › Model tools (LAB): Import…, Generate from a picture | 7.1, LAB rows; the files they make are look assets of 7.1 | #135 |
| Voice in this browser (LAB) | 7.1, a LAB row | #137 |
| Music (B draws it in 7.1; v1 said 7.2) | 7.1 Voice and guide (call 4); the track files: **7.0 if D20**, provisional 7.1 | #138 |
| The tour: fixed rules, tour from the card, what each block says, Tell me more, the end, Continue, focus, movement, invite | 7.2 | #142, #143, #145-#147, #154-#157 OK |
| Tour from the card › Tour of {point} (`D.tour.tours.<poi>.src`, `B:guide/autotour.js:497`) | 3.3.8 (the tour's source); 7.2 shows it read only | #144 |
| The tour's end › This point's picks, The block, own questions (`B:guide/tour-end.js:280-288`) | 3.3.8 | #148 |
| Guide panel (`B:guide/dock.js:272-285`) | 7.2 Guide panel | #149 |
| Captions › Shown (`B:guide/tour.js:158`) | 7.1 Voice and guide (call 4); its look in 7.1 Speech on screen | #150 |
| Ways in › Guide button (`B:world/guide-button.js:136-139`) | 7.2 Ways in; its slot in the action bar: 1.3 | #151 |
| Ways in › Start the guide: Shown; glows (`B:guide/tour.js:149`; `B:guide/hero-start.js:30`) | Shown: 4.3 (a Header option); the glow: 7.2 | #152 |
| Ways in › Guide block › Shown (`B:guide/tour.js:150`) | 4.3 (a block kind; add it to the Block Library) | #153 |
| Games on the tour; each game's rules; asking during a game | 7.3 | #158, #159, #161, #163, #164 OK |
| Don't say it! › the word and span; Find it › the point, step, name (`B:guidance/editor.js:1233-1249`) | 3.3.8 (one editor; 7.3 shows them read only) | #160, #162 |
| The mascot speaks up: overall, app groups, each item, content, fun, How to use the card | 7.4 | #165, #167-#171 OK |
| Overall › Things to try (in the ✦ menu) (`B:guidance/editor.js:1014`) | 7.2 Ways in › the ✦ menu | #166 |
| How to use the card › In Settings, In the ✦ menu (`B:guidance/editor.js:888-889`) | the Settings entry: 1.3; the ✦ entry: 7.2 | #172 |
| First pages (`B:guidance/editor.js:895-935`) | **pending D28** (provisional: 7.4) | #173 |
| Ask the mascot: what the visitor sees, Ask about the view, Knowledge ("Library" → "What it reads"), the engine | 7.5 | #174, #175, #177, #178 OK |
| Ask about the view › Names on the points (`B:agent/scenes.js:69`) | 7.6, kept in `LAB` | #176 |
| The engine › Services and keys, Test console (LAB) | 7.5, LAB rows | #179 |
| Preview & Test | 7.6 Test; Start the app and Today is → the preview bar | #180 OK |
| The visitor's settings (stand-ins): Tips, Tips stay, Games on the tour, Screen reader on (`B:guidance/editor.js:278-280, 1166`) | 7.6 | #181 |

**Index entries with no B item** (A1 §A.6; v1 citations fixed): 4.1 Next card peek is gone from B (`B:card/controls.js:27`) but Unity has it (kept, marked); "6 · Shared Content" is gone from the tab (`B:editor/texts.js:43`); Detail Card's "7 · Guide" is gone (`B:editor/guide-tab.js:109`); 4.0's reference marker and Focus are not drawn; the Top bar's Settings button is dropped (`B:card/controls.js:62`).

### 5.2 · W (the frozen World Editor Lab, audit A2: 314 items, 88 not OK)

Tabs: **App · Global Scene · Specific Marker · [Detail Card] · Experiences · [Guide] · Decisions** (`_4.1.2_Prototype/lab_src/shell_body.html:48-54`; the tab dispatch is `W:28_editor_shell.js:13`). Version 1 listed "Global, Specific, Experiences, App, Decisions" and cited `:12`: fixed (A2 #10).

**Outside the tabs and the kit**

| W today | v2 home | A2 items |
|---|---|---|
| Editor header (wall and config file); Load & Populate Rig; Save All to JSON (shell:43-45) | Editor tools (Unity-only chrome for Load) | #1, #2, #3 |
| Profile bar › Look, Mode, Audience, Time (they also pick which variant the rows save into), Text (`W:34_profiles.js:122-127`) | Editor tools: the visitor stand-in and the editing scope | #5-#9 |
| Undo / Redo; Scene views; Device; Play; keys help; HUD; scene tools; camera sliders; the row scope tag; a foldout plays its demo | Editor tools; 3.3.2 for the scene tools; §1.4 marking | #4, #11-#17, #19, #21 OK |
| Help "?" texts (`W:20_editor_kit.js:2-35`) | Editor words (one language; not Aa) | #18 |
| List controls: ↑ "Move up", ⧉ Duplicate, "used by N" (`W:24_tab_app.js:364-373`) | "Move earlier / later"; duplicating a look is "Save as a new look…"; "used by N" is V3 | #20 |

**App tab**

| W today | v2 home | A2 items |
|---|---|---|
| 0 · Profiles (`W:24_tab_app.js:468`) | 1.1 (the tree's Q4 no longer catches it) | #23 |
| Visitors › Shown as, Look, Children's text, Azu, Games first; Time › all rows | 1.1 | #24-#28, #31-#37 OK |
| Visitors › Coach line, per audience (`W:34_profiles.js:329`) | 7.4, the coach mark item's words per audience | #29 |
| Visitors › Preview (Sticker earned, Tile album); Interests › Preview chips; Coming soon › Preview; Settings and You › Preview | each row's own demo (▸), LAB (Q2b) | #30, #39, #148, #158 |
| Interests › Emphasis (`W:34_profiles.js:342`) | 1.1 Interests | #38 |
| The interest list with its own labels (`W:34_profiles.js:139`) | 2.1, an "interest label" column on each category (A2 F15 chosen over A4 #96's guess "the topics": W keys interests to categories) | #40 |
| Design system: look and mode, colour, colour roles, type, spacing, depth and motion, buttons, panels, chips, navigation (current tab, bar, fill, labels, page titles), sheets (grabber); fixed tokens; Playful's tokens and kit | 1.2 | #41-#44, #46-#65, #67-#69, #71, #72, #74, #76-#78 OK |
| Look and mode › **Markers** (a theme dresses every marker, `W:32_design.js:306`) | **pending D24** (provisional: 2.4's default picks, one value) | #45 |
| Components › Lists and messages (`W:32_design.js:335`) | 1.2 (messages, badges, loading, progress; call 17) | #66 |
| Navigation › Destinations (`W:32_design.js:341`) | 1.3 Main AR › action bar (the destinations); 1.2 keeps the bar's look | #70 |
| Sheets › Opens at (`W:32_design.js:346`); On-tap style › Screen card (`W:24_tab_app.js:393`) | 1.2 the sheet's stops; 4.1 the card's "opens at"; the On-tap look picks 4.1's declared property | #73, #144 |
| Kit page background (`W:32_design.js:117-120`) | 1.2, a LAB row | #75 |
| Azu's images | 7.1 | #79 OK |
| Playful-only icon per experience (`W:35_kids_kit.js:23-24`) | each experience's icon field (6.x), a per-theme variant declared; 1.2 owns the icon set | #80 |
| 2 · Start › Loading lines | 1.3 Start | #81 OK |
| Start words, per audience (`W:32_design.js:266-269`); Main AR words, per audience (`W:31_main.js:64, 99`) | 1.3's Aa; the per-audience columns **pending D26** | #82, #119 |
| 3 · Onboarding › Show onboarding; screen words; the audience example card | 1.3 Onboarding | #83, #90 OK |
| Onboarding › Ask the look, Quick icons, Ask who, Ask how long, Ask interests, Language icon (`W:24_tab_app.js:472-477`) | 1.3 Onboarding (the screen that asks, Q4), **pending D28** | #84-#89 |
| Playful onboarding decoration: Azu says "Olá!", parallax (`W:36_kids_flows.js:14-45`) | the page's content, **pending D28** (provisional 1.3); the mascot's look 7.1 | #91 |
| 4 · Main AR › Search, Filter button, Category filter (`W:31_main.js:128-131`) | 1.3 places them and sets their declared properties (shape, voice, gear); the parts, their options and words: 2.6 (A1 B6 and A3 chosen over A2 F11, which put the parts in 1.2: they are used only for finding, and Unity keeps them in Select, Filter & Search) | #92, #95, #97 |
| Search › Shape, Voice, Settings gear; Where am I; Action bar rows; Help › wall hint; Pointing | 1.3 | #93, #94, #96, #98-#103, #105, #106, #108, #110-#118 OK |
| Action bar › Azu (mascot button / plain / off) (`W:31_main.js:160`) | 1.3 the slot; 7.1 the portrait; 7.2 the ✦ button's options | #104 |
| Help › Coach mark (`W:31_main.js:138`) | 7.4 (as B's Wall hint) | #107 |
| Wall labels › Label colours (`W:31_main.js:140-141`) | 1.2 `labels` role; the label looks 2.3; "Names on the wall" offered 1.3 | #109 |
| 5 · On tap: base elements, labels, Shows, actions, tag looks, button groups, On-tap layouts, when the phone moves | 1.3 On tap (rows at `W:24_tab_app.js:375-449, 480-489`; v1 cited the heading `:482-484`) | #120-#131, #133-#143, #145, #146, #149, #150 OK |
| Tag components › Tag colours (`W:24_tab_app.js:438, 550`) | 1.2 `tags` role | #132 |
| Coming soon › Badge, Line, Page text, per audience (`W:24_tab_app.js:510-511`) | badge and line on the wall: 1.3 On tap; page text: 4.6 Loading and states (call 14; A4 #32 chosen over A2 F9's "all to 4.6": the badge and line show in the world view); per audience: D26 | #147 |
| 6 · Explore menu; 7 · Settings and You; the phone's Settings rows; the You screen; Sticker earned | 1.3; 1.4 for the sticker's haptic and chime | #151-#157, #159, #161, #162 OK |
| Tile album: its sets and its Explore entry (`W:36_kids_flows.js:5-11, 65-93`) | **pending D21** (provisional: none; the Collect block is 4.3, call 16) | #160 |

**Global Scene tab** (`W:21_tab_global.js`, `W:33_markers.js`, `W:22_wall_life_rows.js`)

| W today | v2 home | A2 items |
|---|---|---|
| 1 · Wall › Config, Wall mesh; Geo-reference | 3.1 | #164, #165, #167 OK |
| Wall › Alignment error, measured (`W:21_tab_global.js:7`) | 3.1 Tracking; 2.7 holds the Lab's simulated error | #166 |
| Categories; Text & Fonts (W row added to 2.3's From, `W:21_tab_global.js:14`) | 2.1; 2.3 | #168-#171 OK |
| Point styles: default, table, name … badge, effect, intro (`W:33_markers.js:220-263`; v1 cited `W:21_tab_global.js:17-23`) | 2.4 | #172-#182, #188-#193 OK |
| Point style › Label, Label style, Label size, Label face, Label position (`W:33_markers.js:251-253`) | 2.3 label looks; the point look picks one | #183-#187 |
| Region styles: table, precision, line, vertices, fill, motion | 2.4 | #194-#210, #214-#222 OK |
| Fill (media) › Fit, Opacity, Video plays (`W:21_tab_global.js:109-111`) | 2.4: the region look declares its nested media options | #211-#213 |
| Tag styles, planned (`W:21_tab_global.js:22`) | **pending D25** (provisional: 1.3 On tap's tag looks) | #223 |
| Model styles, planned (`W:21_tab_global.js:23`) | 5.2 (a model's look on the wall); the level's model layer picks it (2.2) | #224 |
| 3 · Levels: name, layers, point, region and On-tap picks; Reveal delay | 2.2 ("reveal delay" now named) | #225-#230 OK |
| 4 · Life › Wall Life rows table; Add a row (`W:22_wall_life_rows.js:10-32, 64-70`) | split (A2 F24): the kind is code; the piece (prefab, painted art, content settings) is a wall-effect component at the place's Media (3.1, 3.2, 3.3.4); its look 5.2; its use On the wall | #231, #232 |
| Row › Kind, Lives, Made with; Name; Anchor; Trigger → **Cue**; Every, Delay | code; On the wall | #233-#237 OK |
| Row › Reduce motion (per row); Wall Life › Settings › Reduce motion (`W:22_wall_life_rows.js:58, 72`) | removed: the look's Reduced form and still (5.2, call 18); the visitor's choice is `P` | #238, #243 |
| Row › K5 Particles: Sprite, Count, Speed | Sprite: configuration (3.1 Media); Count, Speed: 5.2 | #239 |
| Row › K6 Screen guest (Mascot peek) | when the guest is the mascot: 7.1 the mascot's moments; another guest: On the wall, placement "screen edge" (DC23) | #240 |
| Row › Prefab path, Edit prefab (`W:22_wall_life_rows.js:60-61`) | the component at the place's Media | #241 |
| Row › ▶ Trigger now | the row's demo (▸), LAB | #242 |
| Wall Life › Settings › Show regions (Lab) | Editor tools › Scene view overlay | #244 |
| Ambient sound, planned (`W:21_tab_global.js:32`) | the clip: Media; its use (volume = intensity, cue): On the wall; the visitor's row: 1.3 ("Sound of the place"); 1.4 never owns it | #245 |
| 5 · Behaviour: Orientation, LOD, Zoom, Displacement, Select, Filter & Search (locked) | 2.5; 2.6 | #246-#250 OK |
| Wayfinding helpers, planned (`W:21_tab_global.js:36`) | edge arrows: 1.3 Pointing; numbers and seen marks: 2.4; favourites: `P` + 1.3 You; suggested next: 6.1 or 7.4 | #251 |
| 6 · Test › Reduce motion (a Lab stand-in) | Editor tools › the preview bar (phone Reduce Motion) | #252 |
| Test › notes | 2.7 | #253 OK |
| config.json, live (mixes styles, Wall Life, profiles, On tap, levels) (`W:29_json.js:15`) | split: each tab's json shows what it stores (§1.6) | #254 |

**Specific Marker tab → Places**

| W today | v2 home | A2 items |
|---|---|---|
| POI header; Identity; Position; Presentation's split; At rest › region and point picks, Content (Ready / Coming soon → Readiness); Shapes, knots, Capture and Apply | 3.3.1-3.3.3 | #255-#265, #267, #269-#271, #273-#275 OK |
| At rest › Layers over the level (`W:23_tab_specific.js:23`) | 3.3.3, now named | #262 (OK, words added) |
| At rest › Status (`W:23_tab_specific.js:27`) | 3.3.1 **Condition** | #266 |
| Shapes › per-shape Style pick (`W:23_tab_specific.js:69`) | 3.3.3 | #268 |
| Shape › Media pick, "Load an image or video…" (`W:23_tab_specific.js:87-90`) | the file: 3.3.4; the region look's declared media, set in 3.3.3 | #272 |
| On tap › Overrides: Distance, Tag component, Action component, Focus (`W:23_tab_specific.js:123-127`) | removed: the POI picks a named On-tap look (3.3.3), or "Save as a new look…" in 1.3 (DC21, D17) | #276-#279 |
| On tap › Buttons per POI | 3.3.6 | #280 OK |
| Alive › Export wall canvas, Import wall art (`W:22_wall_life_rows.js:81`) | the component at 3.3.4 Media | #281 |
| Alive › Wall Life rows table, Add a row (K1-K5) | split as #231 | #282, #283 |
| Row › Anchor shape; Trigger, Every, Delay | 3.3.5 | #284, #285 OK |
| Row › Reduce motion | removed, as #238 | #286 |
| K1 Repaint › Look | the use picks a 5.2 look | #287 OK |
| K1 Reveal, Reveal time, Edge feather, Strength; K2 Subject, Cloth colour, Wave, Speed, Cover patch; K3 Open angle, Duration, Interior box, Close on unfocus; K4 Sprite, Size, Speed; K5 Sprite, Count, Speed (`W:22_wall_life_rows.js:39-43`) | by the "why" test (§2.2): **configuration (3.3.4):** K2 Subject, Cloth colour, Cover patch; K3 Interior box; K4 and K5 Sprite. **Look (5.2):** K1 Reveal, Reveal time, Edge feather; K2 Wave, Speed; K3 Open angle, Duration, Close on unfocus; K4 Size, Speed; K5 Count, Speed. **The use's intensity (3.3.5):** K1 Strength | #288-#292 |
| Row › Prefab path, Edit prefab | the component at 3.3.4 | #293 |
| Row › ▶ Trigger now | the row's demo (▸), LAB | #294 |
| Content for actions: 3D model file, Animations (was Moments), 360, **Map and directions** (was "Today on the map"), Then & now, Quiz | 3.3.4; Quiz → 3.3.8 | #295, #296, #298-#302 OK |
| 3D model › Visitor may rotate, zoom, move (`W:23_tab_specific.js:47`) | 5.2 (which controls the kind shows); a restriction because of the content → configuration (3.3.4) | #297 |
| Card (locked); config.json; the POI's media; the wall's media list | 3.3.7; Places' json; 3.3.4; each file's home | #303-#305, #307 OK |
| A POI's story in layers per visit length, plus a children's version (`W:01_data.js:167-176`) | **pending D26** (provisional: none) | #306 |

**Experiences and Decisions**

| W today | v2 home | A2 items |
|---|---|---|
| Tours & routes (its theme picks topics from 4.7); Moments; Games; Capture & share | 6.1; 6.3; 6.2; 1.3 | #308-#310, #312 OK |
| Wall layers, planned, with a time slider (`W:26_tab_experiences.js:16`) | a Media here with the cue Button (3.1 On the wall); its file 3.1 Media; the time slider is the kind's control (code, its look 5.2); a named order would be a Moment (A2 F31) | #311 |
| Decisions | dropped (call 14) | #313, #314 OK |

### 5.3 · U (Unity's POI Editor, audit A3: 155 items, 76 not OK incl. 32 developer rows)

Three tabs: Global Scene, Specific Marker, Detail Card (`U:POIEditorToolWindow.cs:18-23`, buttons `:363-391`).

**The window and the other tools**

| Unity today | v2 home | A3 items |
|---|---|---|
| Config path; Save All to JSON, Copy to StreamingAssets | Editor tools › Editing | W2a, W4 |
| Streaming path, marker prefab, wall mesh; Load and Clear Rig; the Play / Build gate; the dev-feature check; Reset Hidden Messages | Editor tools › Unity-only chrome (DEV) | W2b, W3, W6, W7, W9 |
| Config validation alerts on load and save (`U:ConfigData/…ConfigValidation.cs:15-224`) | each warning on its row; the alert lists them with Go to (§1.6 rule 5) | W8 |
| Regenerate USS; Regenerate Default Media; Rebuild Font Atlases; the `.vtt` importer (its captions belong to the component, 3.3.4); Dev Log menus; generators | Editor tools › Unity-only chrome (DEV) | T3, T7, T10, T11, T12, T13 |
| ThemeAsset inspector; knobs; CardStrings; CardMediaLibrary | 1.2; 1.2 (the wall's pick: D23); E4; 5.3 | T1, T2, T4, T6 OK |
| An app's own CardStringTable (`Assets/Apps/LivingRoom/…CardStrings.asset`) | E4 "framework and app defaults": edited at each Aa with the scope "On every wall"; ↺ goes to the app's wording, then the framework's | T5 |
| SpriteKeyLibrary (framework `IconLibrary.asset`, `ShapeLibrary.asset`) | marker symbols and shapes: 2.4 Symbols (read only); UI icons: 1.2 | T8 |
| FontKeyLibrary (used by the labels and the theme's type) | 1.2 Fonts (one library); 2.3 picks | T9 |
| Moving markers in the Scene view; the Verified lock | 3.3.2 (written from the Scene view) | W5, W10 OK |

**Global Scene** (each section ends with a Test sub-foldout, `U:Shared/…DomainTest.cs:28-44`)

| Unity today | v2 home | A3 items |
|---|---|---|
| Each section's **Test** sub-foldout (Labels, Marker, Orientation, Badge, Outline, Effects, Hierarchy, LOD, Zoom, Displacement, Search) | stays at the end of its section, DEV (Q2b); its saved preview values move to Editor-only state (§5.8) | G4, G10, G14, G17, G20, G22, G29, G34, G37, G40, G51 |
| Labels › Marker Label gap, size | 2.3 | G1 OK |
| Labels › Font picker, Add font; the wall's font list (`…LabelsAndFonts.cs:44-88`) | the fonts: 1.2 Fonts; the pick: 2.3 | G2, G3 |
| Marker: background shape, icon colour, size | 2.4 | G5 OK |
| Marker › **Category Symbols** table (`…MarkerDesign.cs:57-94`) | **2.1** (a vocabulary, not a look; v1's §5.3 never named 2.1: fixed) | G6 |
| Keywords columns of the Category, Badge, Outline and Level tables | each table's own column (2.1, 2.4, 2.2); 2.6 owns the keyword fields | G7, G27 |
| Category names per language | 2.1 | G8 OK |
| The wall's icon library (`MarkerAssets/`, ring PNGs) (`…SymbolTable.cs:10-34`) | 2.4 Symbols | G9 |
| Orientation; Badge; Badge categories; Outline; Outline types; Effects | 2.5; 2.4 | G11-G13, G15, G16, G18, G19, G21 OK |
| Hierarchy Levels: name, priority, add | 2.2 | G23, G28 OK |
| Hierarchy Levels › their values: size, show label, effects, spin ring, reveal (`…GlobalScene.cs:129-305`) | 2.2, the level's own declared values (E7) | G24 |
| Hierarchy Levels › "Aa" Marker Label Style popup | 2.2 label style over 2.3; rename the button "Label style" | G25 |
| Hierarchy Levels › Facing Override | 2.2 (over 2.5) | G26 |
| LOD; Displacement | 2.5 | G30-G33, G38, G39 OK |
| Zoom: range, double tap, transition (`…LodZoom.cs:360-379`) | 2.5, the zoom behaviour (the markers follow it) | G35 |
| Zoom › Show On-Screen Buttons (`…LodZoom.cs:380`) | 1.3 Main AR › Zoom buttons | G36 |
| Select, Filter & Search: enable, selection, search behaviour, keyword fields | 2.6 | G41-G43, G49 OK |
| Search › No-Results messages; Filters; Results & Views; Voice (`…SearchFilter.cs:95-166`) | 2.6 (the parts and their Aa); 1.3 only places them | G44, G45, G46, G48 |
| **Minimap** (`…SearchFilter.cs:132-155`) | 2.6; 1.3 places it | G47 |
| Keywords & Synonyms › Synonym Groups | 8.2 (Q5 now names synonym groups) | G50 |

**Specific Marker → Places**

| Unity today | v2 home | A3 items |
|---|---|---|
| Add a POI, name, copy, delete; Position (Verified, facing, coordinates); Badge category; Summary; keyword lists; Found by (a view); Card Content, starter, blocks, warnings, add, from a template; the open block's fields; the composed block's template, rows, Page chrome, Preview, Open Row override, Reading time | 3.3.1-3.3.3; 3.3.7 (apply) and 4.5 | S1, S4-S7, S10, S12, S14-S31, S35-S40 OK |
| Focus in Scene | Editor tools › Scene view (DEV); the Lab's twin is "Follow my edits" | S2 |
| The POI list order ↑ ↓ (`…SpecificMarker.cs:195-209`) | the Places tree | S3 |
| Marker Style › Category; Hierarchy Level (`…SpecificMarker.cs:347-360`) | 3.3.1 (v1's §5.3 said 3.3.3: fixed) | S8, S9 |
| Marker Style › Use Custom Symbol and its sprite (`:368-390`) | the switch and pick: 3.3.3; the sprite: 2.4 Symbols ("Used by 1") | S11 |
| Outline › Has status, level, %, unknown (`:404-494`) | 3.3.1 Condition | S13 |
| Element row › media items: File, Caption, Credit, poster (`…ElementRowEditor.cs:148-207`) | the file and its record, the component's captions: 3.3.4; the row holds a Media here cell (3.3.7 never owns them) | S32 |
| Element row › Look part; Motion part (`…ElementRowEditor.cs:37-64`) | 3.3.7, declared properties ("Row options"; the motion is picked from 4.4) | S33, S34 |

**Detail Card**

| Unity today | v2 home | A3 items |
|---|---|---|
| Card Container, row by row (`…DetailCard.cs:62-87`; v1 sent it all to 4.1: fixed): Enable, Open At, Half Height Max, Full Height, Top Band, Blocks, Tap Outside, Keep Audio Playing, Peek Next Card → 4.1; Languages → 8.1; Media Folder → 3.1 | as listed | D1, D2, D4-D6, D10 OK |
| Card Container › Default Mode (`:69`; `CCD:50` and `ThemeAsset.cs:20`) | the app's default: 1.2; the wall's value **pending D23** (DC35) | D3 |
| Card Container › Audio Overlap; Android Earbud Check (`:79-80`) | 1.5 | D7, D8 |
| Card Container › Reduce Motion (`:81`) | 1.2 (the app's default, call 13); the visitor's switch: 1.3 Settings | D9 |
| Card Container › Placed Model Control (`:83-87`) | 4.6 | D11 |
| Each section's **Test** sub-foldout; Card Container › Test (Reset saved card state, Preview Language, demo card, Open Gallery) | at the end of each section, DEV; 4.0 Test for the demo card; Preview Language is removed (call 13) | D12, D14, D22, D24, D28, D31, D34, D36, D39 |
| **Sections** (a section style: start, divider and its image, colour, intensity, tint, motion, replay, vary) (`…CardSections.cs:22-60`) | 4.2, the section style (start, divider and motion pick from 4.4) | D13 |
| Navigation › Navigation Bar; When Navigation Shows; What a Jump Does | 4.6 | D15, D19, D21 OK |
| Navigation › **Bar Groups** (`…CardNavigationBar.cs:101-211`) | 4.2 (each section) | D16 |
| Navigation › Shape › Layout (Scroll / Accordion); How They Look › Open One At A Time | 4.1 Card layout | D17, D20 |
| Navigation › Block Order, Families, Group By | 4.2 | D18 |
| Navigation › Jump Motion | 4.6 (a control's own option) | D21b |
| Locate Button | 4.6 | D23 OK |
| Block Library: kind, family, enabled, default variant; Templates (drawn inside it, `:251-252`) | 4.3; 4.5 | D25, D27 OK |
| Block Library › field defaults (`…DetailCard.cs:260-298`) | how the media shows (Fit, Scale Mode, Keep Model On Switch) → 5.2; the block's own (hero motion pick, words on picture, rows) → 4.3 | D26 |
| Card Components (Open Row emphasis, Page Chrome) | 4.6 | D29, D30 OK |
| Card Texts; app texts | each Aa; 8.3 is the view (DC31) | D32, D33 OK |
| Glossary | 8.2 | D35 OK |
| Default Media › Default Media Library (the wall's own stock) (`…CardDefaultMedia.cs:43`) | **3.1 the wall › Media** (v1's §5.3 and §5.6 sent all of Default Media to 5.3: fixed) | D37 |
| Default Media › Framework defaults | 5.3 | D38 OK |

### 5.4 · Planned and future features (audit A4: 96 items, 64 not OK)

Sources as A4 names them: `PLAN` (the merge plan), `EFF`, `MS`, `R1`-`R6`, the maps `SCR`, `BLK`, `MED`, `CMP`, `THM`, `LM`, `DR` in `lab_src/`, and `M`.

| Phase | Planned item | v2 home | A4 items |
|---|---|---|---|
| P3 | "Additions for the ThemeAsset" (the proposed tokens the developer approves) | 1.2, a LAB row | #2 |
| P3 | Card-only components (Open Row, page foot, section opener, block frame, Locate pin, Mini player); Picture viewer and media frame | 4.6 (the Mini player's look: 4.1); the viewer's and frame's look values: 5.2, their words: 4.6 | #3 |
| P3 | The guide's own UI (the Guide Dock and panel, talk button, captions and teleprompter, spotlight, demo hand, highlight, beat card, tour end) | 7.1 Speech on screen, 7.2 Guide panel; built from 1.2's components | #4 |
| P3 | The ✦ guide button | its options and menu: 7.2 Ways in; its slot: 1.3 Main AR; "the mascot on the wall only during a tour": 7.2 | #5 |
| P4.0 | On-tap looks | 1.3 On tap (superseded text: §5.6) | #11 |
| P4.0 | Wall Life presets ("Bird crossing", "Cloth in the wind") | 5.2 On the wall: Wall Life kinds are wall-effect media kinds (DC29 settled) | #12 |
| P4.0 | Wall Life uses (anchor, cue, delay, every) | On the wall (3.1, 3.2, 3.3.5) (superseded text: §5.6) | #13 |
| P4.0 | Trigger now; show regions (LAB) | the row's demo (▸); Editor tools › Scene view | #14 |
| P4.0 | The level table's marker-effects column, reveal 0-2 s | 2.2, now named | #15 (OK, words added) |
| P4.0 | The wall reveal versus the marker's intro | the wall reveal: 5.2 (a wall effect); the marker's Intro: 2.4 | #16 |
| P4.0 | Effects with no file (glint, particles, window light, "1 November morning") | a component at the place's Media; its use On the wall | #17 |
| P4.0 | `EffectDefaults.effects_enabled` | 2.4 (the wall's default picks: marker effects on) | #19 |
| P4.0 | The card's arrival transition and the dim behind it; the chrome's step-back and parallax over the camera | 4.4; 1.2 depth, motion and touch | #20 |
| P4.0 | Framework looks are versioned ("base updated: review") | each look's node, "based on vN" | #23 (OK, words added) |
| P4 | Onboarding and Choose versus the guidance's First pages | **pending D28** (provisional: Choose and W's rows 1.3; B's First pages 7.4) | #25 |
| P4 | Search "places / places and questions" | 2.6; the field's place 1.3; the answers 7.5 | #27 |
| P4 | The coach mark | 7.4; 1.3 Help keeps a link row | #28 |
| P4 | Explore's sections | 1.3 Explore menu (its entries); what they open: the Experiences tab (superseded text: §5.6) | #29 |
| P4 | Coming soon: badge, line, page text per audience, the card's soon state | badge and line: 1.3 On tap; the soon state and page text: 4.6; per audience: D26 | #32 |
| P4 | Per-audience UI words (`D.app.soon.{adults, children}`) | **pending D26** (provisional: one value per language on the part's Aa) | #33 |
| P4 | The album, the sticker, the sets, Collect as its face | **pending D21** (Collect block: 4.3, call 16; the sticker's feedback: 1.4) | #34 |
| P4 | The condition scale and rings, read by the Status block | 2.4, now named | #35 (OK, words added) |
| P4 | The Scene view (Phone or Scene switch, modes, drawing tools, handles, "✦ Add effect") | Editor tools › Scene view | #36 |
| P4 | Lab walls (`LAB.wall`) | Editor tools › the preview bar | #37 |
| P5 | `model_3d`'s fields | split by §2.2: model, fallback, title, Animations, start yaw → configuration (3.3.4); fit, auto-spin, rotate / zoom / move → 5.2; on_wall → a link; offset, scale, height → the Media here's placement; the rise → a 5.2 look the use picks (superseded text: §5.6) | #40 |
| P5 | "Show it on the wall", default On | a link on the card's 3D Media here (3.3.7), default On (call 14) | #41 |
| P5 | Compare's corners and wall picture | the Media here's placement (On the wall) | #43 |
| P5 | Gallery looks, marks; the viewer's Counter | 5.2 | #44 |
| P5.3 | `D.media` records | 3.3.4 and every home's Media (superseded text: §5.6) | #47 |
| P5.3 | Alt text, captions and transcript per language, audio description | 3.3.4's record, now named | #48 (OK, words added) |
| P5.3 | The Reconstruction label and "How we know" sheet | 1.2 (app components used by the card, the wall, full screen and photos); their content from the record | #49 |
| P5.3 | The label rules, the AI disclosure words, the credits page | **pending D22** (5.6); the disclosure words sit on the label's Aa (1.2); the credits screen is 1.3 Settings and You › Help and about | #50 |
| P5.3 | The second reviewer | 1.5, now named | #52 (OK, words added) |
| P5.3 | "Ready for visitors · media" for one wall | 5.1 (a view) | #53 |
| P5.3 | Packs and the pack meter | **pending D22** (5.5; provisional: 1.5, v1). Each asset's pack tier stays in its record (3.3.4); the tier budgets stay in 1.5. | #54 |
| P5.3 | Library Lab tools (device tier, battery, offline, slow network, Reduce Motion, Calm) | Editor tools › the preview bar | #55 |
| P6 | Knowledge Check's `questions` and `explanation` | the block picks questions from its place's bank (3.3.8), a declared property; no copies | #59 |
| P6 | Knowledge Check's Try again, on for Family only | 1.1 (an audience's pick of a declared option) | #60 |
| P6 | The `today_map` block kind versus Today's map | glossary: "Map and directions" (the block and component) versus "Today's map" (the overlay) | #62 |
| P6 | Sources as the evidence for "How we know" | the Sources block of the place that cites it; wall-home or route-home media cite the wall's Sources (3.1) (guess) | #63 |
| after | Generation jobs; providers, "paid jobs ask first", monthly caps, the spend meter; style bible and prompt templates | **pending D22** (5.7 Authoring) | #66, #67, #69 |
| after | The Claude / MCP assistant | its panel: Editor tools (LAB); its jobs and guardrails **pending D22**; its outputs are Drafts at their home's Media | #68 |
| after | The period sound bed (Sound of the place) | files: the place's Media; look: 5.2; use: On the wall; the visitor's row: 1.3; ducking: 1.4 (the mix) | #71 |
| after | Time of day (presets, "lit like now", photo crossfades, the time cue) | looks 5.2; uses 3.1 On the wall; photos 3.1 Media; the Lab clock: the preview bar; the word "Visit length" for Quick / Classic / Deep | #72 |
| after | Shared moments; a wall event on a date; reactions left at a place | 6.3 (starts on a date, Shared: declared properties); the social switches 1.5; reactions on or off per POI 3.3.1 (guess) | #74 |
| after | Hand gestures (Hand lens, Point at) | the cues and fallbacks: code; whether used: 1.5; the visitor's off switch: 1.3 Settings (offered row) | #75 |
| after | Wall Kits, "Start from a kit", "Compare with the kit" | 5.4; applied in 3.1 (E2 amended) | #77 |
| after | Partners (Museu de Lisboa, CHAIA / Évora; reuse terms) | **pending D22** (5.6) | #78 |
| after | The wall's rights (artwork licence, scanning permission); GPS radius and QR; safe standing spots | 3.1, now named | #79, #81, #83 (OK, words added) |
| after | The field test's results | 3.1 Tracking (read only) | #80 |
| after | Fine-lock reference photos per panel | 3.1 Tracking (not Media: never shown to visitors) | #82 |
| after | "Place it in your room" | the control: 5.2; the Explore entry: 1.3; a content restriction: 3.3.4 | #87 (OK, words added) |
| cross | A game page's own media | **pending D20** (provisional: the page shows place media by reference) | #88 |
| cross | A question about several places | **pending D19** | #89 |
| cross | A route that crosses walls | 6.1; 1.6 lists it | #90 |
| cross | App-level looks (several walls) | **pending D27** | #91 |
| cross | Links between surfaces | the source Media here (§2.2) | #92 |
| cross | The Guide's Media foldout (call 19) | **pending D20** (provisional: 7.1's rows) | #93 |
| cross | "Look" names three things | glossary: Theme, Look, Art style | #95 |
| cross | The visitor's interests: who defines the list | 2.1 (interest labels) and 1.1 (the rule) | #96 |

A4's 32 OK items keep v1's homes (1.2's component registry, the marker looks in 2.4, policy in 1.5, the cue list in code, Start, Main AR, Settings and You, the Map and directions component, portals, Today's map, and so on).

### 5.5 · M (the organisation mock)

The mock is now version 3 (A6). Its line numbers below are the v2 mock's, kept from version 1, and were not re-checked.

| Mock | v2 home |
|---|---|
| Card › Card of (POI); Panels of this card (M:810-816) | 3.3.7 (D2) |
| Guide › Lines that play media; Route stop lines (M:817-822) | V5; 6.1 |
| Marker › Places tree, inspector, On the wall, Buttons on tap, Georeference, Everything on this wall (M:764-803) | 3.1-3.3 |
| Languages & Terms (M:823-826) | 8: words edited in place; 8.3 is the view |
| Global (M:827-829) | 2 holds the marker system; the theme is 1.2 |
| App › Policy, budget, visitor gate, On every wall, App Library, App-level routes (M:921-945) | 1.5; 3.1 (budget value); 1.6 |
| Library › Elements, Components (M:851-873) | each home's Media + 5.1 |
| Library › Panels; Presets; Kinds reference, Cues (M:874-899) | dropped (D2); each domain's looks (D3); help |
| Experiences › Routes, Games (M:903-919) | 6.1, 6.2 |

### 5.6 · Planning text superseded (new in v2, A4 B.6)

Builders read the maps, not only this index. **Cite this table in every brief.** Where a planning document says the left column, follow the right.

| Source says | Follow instead | Why |
|---|---|---|
| `SCREENS_MAP.md` P4.2: "On-tap styles defined in Global Scene" (`SCR:204-210`) | App › Screens › On tap › its looks (1.3) | D3, call 19 |
| `research/R5_authoring_layers.md`: point styles, region looks, On tap, Wall Life and Effects as Library sections (`R5:314-328`, `:381-388`) | each look in its domain's tab (2.4, 1.3, 5.2) | D3 |
| `SCREENS_MAP.md` P4.3: "Global Scene › Wall Life" holds the wall's rows (`SCR:168`) | Places › the wall / zone / POI › On the wall; the pieces in Media; the looks in 5.2 | call 19, §5.2 above |
| `SCREENS_MAP.md` decision 11 and call 14: the Experiences tables fold into App › Explore (`SCR:540`) | the Experiences tab; Explore holds only the entries | D7 |
| `MEDIA_MAP.md` §2.1: the 3D configuration in the Card tab's kind and the POI's 3D block (`MED:152`), decision 2 (`MED:318`); call 14 "the 3D config lives in the card block" | the media component at its home's Media (D9), split by §2.2 | call 19 |
| `_4.2_Lab_Merge_Plan.md` P4.0: "the Library tab's preset half" (`PLAN:80`); EFFECTS §5.8: "One Library tab holds assets and presets" | looks in their domains; the Library holds media looks only | D3, D14 |
| `_4.2_Lab_Merge_Plan.md` P5.3: `D.media` records and the pack meter "in the Library tab" (`PLAN:83`) | records at their home (3.3.4 and every Media); packs: 1.5 until D22 | D14; D22 |
| `research/R3_features_organisation.md`, `MEDIA_SOURCING.md`: a seventh tab "Media" with Library, Review, Jobs, Packs, Labels (`R3:247-271`; `MS:70, 75`) | Library: 5.1 (with review), 5.2-5.4; Packs, Labels, Authoring pending D22 | D7, call 19 |
| `R3`: "Specific Marker › a block's asset row becomes a picker on the Library" (`R3:274`) | "Add" at the place's Media; the block holds a Media here cell that points at the component | D13 |
| EFFECTS §7: "Marker › the place › On the wall"; "Marker › the POI › Buttons on tap"; "Card" (the mock's tab names) | Places › the place › On the wall; Places › the POI › Buttons on tap; Places › the POI › Card | D2 |
| EFFECTS §7: "The home does not limit where an element is used" | still true for use; a second place now offers Move up (D15) | call 19 |
| EFFECTS §8.10: "Every visitor-facing word is translated in Languages & Terms" | every word is edited at its home; the Texts check (8.3) lists and edits the same value | D16 |
| EDITOR_INDEX v1: "media → the Library" (§1.1); 1.4's "moments table"; 7.2 owns music; 2.7 owns the measured alignment error; 1.5 owns packs; 4.6 Contents sheet "(planned)" | §1.1 of v2; "feedback events"; 7.1 (call 4); 3.1 Tracking; pending D22; built | A5 S1, F10; call 4; A2 F13; A4 #54; A1 #100 |

### 5.7 · Duplicates and conflicts, re-checked

| # | Kind | What | v2 status |
|---|---|---|---|
| DC1 | ⚡ word | "Element" = a UI atom and a media file | Settled (D1): Media file; Element = a block's row atom; "part" for any UI piece |
| DC2 | ⚡ word | "Component" names five things | Settled (D1): Media component; Component (UI); Tag looks, Button groups |
| DC3 | ⚡ word | "Panel" = a block, a surface, the guide panel | Settled: Panel (UI); Guide panel; never a block |
| DC4 | ✱ | A POI's card in three places | Settled (D2): 3.3.7 |
| DC5 | ⚡ | Media kinds defined three times | Settled (D13); B's media element looks → 5.2 |
| DC6 | ✱ | Named looks in six homes | Settled (D3): one registry, each look in its domain |
| DC7 | ⚡ | Patterns linked, templates copied | Settled (D4): Block layout, Template |
| DC8 | ⚡ | The 3D configuration's home | Settled (D9): the component |
| DC9, DC10, DC31 | ✱ | Card words, glossary, media homes, Card Texts in Detail Card | Settled; Unity's Default Media split (A3 D37) |
| DC11, DC12 | ✱ | Two Settings; haptics under the card | Settled: 1.3; 1.4 |
| DC13 | ⚡ word | "Tour" | Settled (D1): Tour, Route, Route stop, image-tour point |
| DC14 | ⚡ | Experiences as a tab | Settled (D7) |
| DC15 | ⚡ | Games in three places | Settled; per-place game words now edited only in 3.3.8 (B had two editors: DC36) |
| DC16 | ⚡ word | "Moments" names four things | Settled: Moment, the mascot's moments, Animations, Feedback events, Shared moment |
| DC17 | ⚡ | The wall record split three ways | Settled: 3.1 |
| DC18 | ✱ | Buttons on tap | Settled (D10) |
| DC19 | ⚡ | The viewer's and player's options | Settled and extended: every presentation value (captions on, counter, Fit, Scale Mode) → 5.2; words and Shown → 4.6 |
| DC20 | ✱ fine | Hints, a view | V6 |
| DC21 | ⚡ | W's per-POI On-tap overrides | Settled: picks |
| DC22 | ⚡ | The guide's music outside the media homes | Media; its home **pending D20** |
| DC23 | ⚡ | Wall Life K6 "Screen guest" | **Settled in v2** (A2 F35): the mascot → 7.1's moments; another guest → On the wall, placement "screen edge" |
| DC24 | ✱ fine | B's locked copies of Unity's sections | Fine |
| DC25 | ⚡ | "Lens" | Settled: B keeps "lens" |
| DC26 | ⚡ | Code lists as Library content | Settled: help |
| DC27 | ⚡ code | Guide foldouts built inside Detail Card's document | A ratchet (plan §2) |
| DC28 | ⚡ word | "Effects" | Settled: Marker, Card, Wall effect; "Effects" alone retired |
| DC29 | ⚡ | Wall Life kinds versus the mock's wall kinds | **Settled in v2** (A4 #12, A2 F24): Wall Life kinds are wall-effect media kinds; one list in code (guess) |
| DC30 | ⚡ scope | The App tab writes the wall's theme picks | **PROPOSED decision D23** |
| DC32 | ⚡ | Languages in two places | Settled: 8.1 |
| DC33 | ⚡ | Unity's Component Overrides | Fits D17 |
| DC34 | ⚡ | A POI's name and summary in one language | 3.3.1, every language (guess that names are translated) |
| **DC35** | ✱ new | The colour mode in two Unity fields (`CCD:50`, `ThemeAsset.cs:20`) | one value: the app's default in 1.2; the wall's pick: D23 |
| **DC36** | ✱ new | B edits Don't say it!'s word in 3.3.8 and 7.3 (`B:guidance/editor.js:1233-1240`, `:1256-1279`) | 3.3.8 only; 7.3 shows it read only |
| **DC37** | ✱ new | What's in view: one switch, editable in 7.4 and 7.5 (`B:world/wall.js:43`) | 7.4 owns it; 7.5 shows its state |
| **DC38** | ✱ new | Open one at a time in Card › Look and Expand Row (`B:card/controls.js:84`); Unity's in Navigation | 4.1 owns it; 4.6 shows it |
| **DC39** | ✱ new | The search box and filters in three nodes (1.2, 1.3, 2.6) | 2.6 owns; 1.3 places |
| **DC40** | ✱ new | The first run in three homes (1.1, 1.3, 7.4) | **PROPOSED decision D28** |
| **DC41** | ✱ new | Sound rules in three nodes (1.4, 1.5, 4.1) | 1.5 what plays at once; 1.4 sounds and the mix; 4.1 the card's picks |
| **DC42** | ⚡ new | Two caps on pointers: "Pointers at most" (1.1) and "How many" (1.3) | fine: 1.3 owns the pointers, 1.1 only caps them (the smaller wins) |
| **DC43** | ⚡ new | Two systems decide what a tap does to a marker: the marker look's focus and the On-tap look's focus (`W:21_tab_global.js:144`; `W:30_tap.js:3`) | the marker look owns how the marker itself reacts (2.4); the On-tap look owns what appears around it (1.3) |

### 5.8 · Unity: what would change (nothing is built now)

| Area | Today | With version 2 |
|---|---|---|
| The window's tabs | Global Scene, Specific Marker, Detail Card | the eight tabs (D7); Specific Marker → **Places**, with the wall and zone nodes and a **Media** foldout per place |
| Global Scene | marker looks in `MarkerDesign.cs`, `Effects.cs` | nothing moves. The Category Symbols table is shown as 2.1; the level's "Aa" button is renamed "Label style"; the looks gain "Used by N · N overrides" and "based on vN" |
| Fonts | a wall font library for the labels (`WCD:66`) and the theme's FontLibrary (`ThemeAsset.cs:115`) | one font library in 1.2; 2.3 picks from it |
| Symbols | the wall's icon library in `Assets/Apps/<Wall>/MarkerAssets/` (`WCD:87`) | stays: it is 2.4's Symbols (a look asset home outside `media/`) |
| Zoom buttons | `zoom_settings.show_ui_buttons`, per wall | shown in 1.3 Main AR; stored where it is (E6) |
| Detail Card › Card Container | one foldout | split: 4.1, 8.1, 3.1, 1.2 (Default Mode, Reduce Motion), 1.5 (Audio Overlap, Earbud Check), 4.6 (Placed Model Control) |
| Detail Card › Navigation, Sections | Layout, Bar Groups, Families, Block Order in Navigation; the section style in Sections | 4.1 (Layout, Open one at a time); 4.2 (Bar Groups, Families, Block Order, Group By, the section style); 4.6 (the bar, Jump Motion). A documented mapping of `navigation.bar.items` and `families` (`CCD:162, 275-297`) to 4.2 is needed |
| Detail Card › Card Texts | one list (`DetailCard.cs:53`) | removed; each component gains an Aa reading `card_settings.strings` by key. Needs a key → owner map (B has `TXOWN`, `B:core/words.js:417`); the app string tables need one too (A3 T5) |
| Detail Card › Glossary, Default Media | `DetailCard.cs:54-55` | → 8.2 (merged with `synonym_groups`); the wall's own stock → 3.1; the framework's → 5.3 |
| Block media fields | `BlockFieldValue.asset`, `asset_by_language`, `BlockItemFieldValue.asset` (`CCD:426-451`); element rows' file, caption, credit, poster | references: a Media here cell → a media component with its captions and record (D9, D13) |
| Element rows | Look, Motion, Tap parts per row | unchanged: declared properties ("Row options") |
| Block instances | `variant`, `display`, `emphasis`, Component Overrides | unchanged (D17); each kind lists its declared properties in `BlockKindDefinition` |
| Developer settings saved in `config.json` | `outline_preview`, `demo_field`, `displacement_demo`, `search_demo` (`WCD:70-78, 151`), `effect_defaults.preview` (`:261`), `orientation_settings.edit_mode_preview_enabled`, `card_settings.demo_card`, `preview_language` (`CCD:43-47`) | move to Editor-only state; `preview_language` is removed (call 13) |
| Visitor words in one language | `BadgeCategoryEntry.label` (`WCD:418`), `OutlineLevelEntry.label` (`:443`), `HierarchyLevelEntry.level_name` (`:474`), `SearchFieldDefinition` labels, `no_results_message` (`R:Core/SelectFilterSearchSettings.cs:77-79`), a POI's `name` and `summary` (`WCD:540, 560`) | localized lists like `label_by_language`, where the visitor reads them (a runtime check is needed; the badge label is confirmed, `…MarkerDesign.cs:164`) |
| The colour mode | `card_settings.default_mode` (`CCD:50`) and `ThemeAsset.defaultMode` | one value (DC35, D23) |
| Reduce Motion | `container.reduce_motion` (`CCD:358`) | the app's motion setting (1.2, call 13) |
| Languages | `card_settings.languages` (`CCD:21`), also read by Global Scene | edited in 8.1; stored where it is (E6) or as `wall.languages` (to decide when Unity resumes) |
| The theme's knobs | no field for a wall's pick (`ThemeAsset.cs:28`, "not generated yet") | a field per D23's answer |
| The wall's identity | `wall_name`, `immersal_map_id` (`WCD:11-12`) have no Editor row | 3.1 rows |
| Media | one folder per wall (`media_resources_path`) | sub-folders per home (`_wall/`, `zones/<zone>/`, `pois/<poi>/`, `routes/<route>/`, and `guide/`, `games/<game>/` if D20); a `home` field (guess: one `library.json` per wall) |
| AR placement | `ArPlacementRequest.BlockKey` | a component key (D9) |
| Data files; the word chain; content words | one `config.json` per wall; wall → app → framework; `BlockFieldValue.text` | unchanged (E6, E4) |
| Per-section Test sub-foldouts | 26 of them (`U:Shared/…DomainTest.cs`) | unchanged (DEV, Q2b) |
| Editor code folders | `GlobalScene/`, `DetailCard/`, `SpecificMarker/`; `LivePlayModeConfig/` (one applier per domain); `Shared/` (Global Scene's defaults) | a guess, not for now: rename `SpecificMarker/` → `Places/`; move each applier and default into its domain folder when touched (a ratchet) |

---

## 6 · The decisions

### 6.0 · Accepted by the developer

- **Call 19 (2026-11-17)** accepted version 1 in full: the ownership rule with Move up offered, never automatic; the eight tabs; Detail Card holds the design and Templates, Places holds each card; a medium's configuration lives in its component (D9); each place has a Media foldout; the Library is a browser plus media looks, stock and Wall Kits (D14); looks in their domain (D3); declared-property overrides (D17); words in place, the Texts check edits the same value (D16); D1, D4, D10, D11, D13. Every builder places a new row in a node of this tree, or updates the index first.
- Earlier, still in force: D2 + D7 (2026-11-17); D5, D6, D8, D12 settled by the rule; every Media here is edited on its target (EFFECTS §5.9); five surfaces; a block belongs to one page (§8.11); one Settings, one sound service; define, assign, place (plan §2); the Decisions tab dropped (call 14); the Card tab's Preview language row removed (call 13); App media only with several walls (EFFECTS §5.3); looks linked, templates copied.

### 6.1 · Applied in v2 (no decision needed)

These are clarifications, sharper boundaries, glossary and citation fixes, and new rows inside existing nodes. Where audits disagreed, the choice and its reason are given.

1. **The decision tree** is rebuilt (§3): Q0 split first; Q1 code only when no author value; Q2 Editor and Lab tools before the visitor; Q3 views; Q4 the visitor's switch, not its options; Q5 languages and terms before words; Q6 word tie-breaks; Q7 where a part is defined; Q8 looks with the vocabulary and closed-option tests; Q9 look assets; Q10 copies; Q11 media with its parts; Q12 showings; Q13 experiences; Q14 lowest owner with the app-versus-wall tie-break. (A5 F1-F23; A1 B1-B5; A2 F1-F5; A3 steps 5, 6, 8b; A4 B.1.)
2. **Users versus readers** (§1.1): only places move a home; routes, games, the Guide, audiences, views, links and cues never do. Zone containment, shared files, App-level uses on one wall (A5 F13; A6 #1-#4).
3. **Look assets** live with their look's domain, never below the wall: fonts and UI icons 1.2, symbols and ring sprites 2.4, strips and motion files 4.4, UI sounds 1.4, the mascot's models 7.1 (A3 8b, A5 F12, A1 B8). *Choice:* a one-POI symbol joins 2.4's set (A3), not the POI's Media (A5): a symbol is a look asset (E1), and Unity already stores it in the wall's icon library.
4. **The parts of a media item** and the **"why" test** (§2.2): record, configuration, presentation, placement, use, link (A4 B.2, A2 F6). *Choice:* the "why" test settles A2 F6 ("a per-component switch is a look property") against A5 F16 ("it is configuration"): a difference caused by the content is configuration; one caused by presentation is a look. **Intensity on the wall only** (EFFECTS §8.4); variants one level deep (§5.5).
5. **Search and filters** (DC39): 2.6 owns their behaviour and the finding parts (Search box, Filters button, results, no-results words, minimap, voice) with their Aa; 1.3 places them; 1.2 owns the generic controls. *Choice:* A1, A3 and A5 against A2 F11 (parts in 1.2): the parts are used only for finding, and Unity keeps them in Select, Filter & Search.
6. **Per-place data drawn in the Guide tab** moves to 3.3.8: the tour's source, the tour's end per place, Don't say it!'s word, Find it's point (A1 B3; DC36).
7. **The guide's UI** (the Guide panel, captions, the ✦ button and its menu, highlight, focus, demo hand) is the Guide's; guide entries placed on a card (Start the guide, the Guide block) are 4.3; the ✦ button's slot is 1.3 (A1 B4, A4 #4-#5, A2 F34). **Music and captions settings sit in 7.1 Voice and guide** (call 4; v1 said 7.2).
8. **Sound** (DC41): 1.5 what plays at once, overlap, earbuds, the locked screen; 1.4 UI sounds, haptics, feedback events (was "the moments table"), the mix and ducking; 4.1 the card's sound picks (A1 B11, A3 D7-D8, A5 F10-F11, A4 #71).
9. **Detail Card's lines:** Card layout and Open one at a time → 4.1; sections, Bar Groups, families, block order, the section style → 4.2; jump motion, the Placed model chip, Expand Row → 4.6; light and moving card effects → 4.4; every media presentation value (captions on, counter, Fit, Scale Mode) → 5.2 (A3 D11-D26; A1 B5, B10).
10. **Places:** Identity owns what the place is (category, level, Condition, Readiness, Solemn); 3.3.3 holds picks only; 3.1 gains Tracking (incl. the **measured** alignment error), standing spots, rights, Start from a kit; the tree owns the POI order. *Choice:* the measured alignment error goes to 3.1 (A2 F13), not 2.7 (A5): it is measured per wall on a device; 2.7 keeps the Lab's simulated error.
11. **Global Scene:** a category row is a vocabulary, not a look; levels hold their own declared values; label looks in 2.3 (the point look picks one); the region fill's nested media options in 2.4; Symbols in 2.4; how the marker itself reacts to a tap in 2.4, what appears around it in 1.3 (A3 G6, G24-G26; A2 F5, F10, C6).
12. **Coming soon** follows call 14: the badge and line on the wall 1.3, the card's soon state and page text 4.6. *Choice:* A4 #32 over A2 F9 ("all to 4.6"), because the badge and line show in the world view. The **coach mark** → 7.4 (A2 F27, A4 #28). **Zoom buttons** → 1.3 (A3 G36).
13. **Wall Life** is split (kind, piece, look, use); the per-row Reduce motion is removed (call 18); DC23 and DC29 settled (A2 F24-F25, F35; A4 #12).
14. **Wall Kits** live in 5.4 and are applied from 3.1 (E2 amended, F20); cross-wall routes are edited in 6.1 and listed in 1.6 (F23).
15. **The app's defaults:** default mode and the Reduce Motion default → 1.2 (A3 D3, D9); the app's own wording of words → E4 at each Aa (A3 T5).
16. **Interests:** the rule in 1.1, the list as an interest label on 2.1's categories. *Choice:* A2 F15 over A4 #96 (a guess at "the topics"): W keys interests to categories.
17. **Lab and developer rows:** a tool for one feature stays on its foldout, badged LAB or DEV (Free colours, model tools, keys, Unity's per-section Tests); a tool for every tab is an Editor tool; a whole-tab tool goes to the tab's Test node. *Choice:* A1 B2 over A5 F4 ("move them to test nodes"): it keeps "one foldout per part: options, Aa, demo". Adding Test nodes stays a decision (D18).
18. **The marks:** 1.3 is [I] + [D]; V8 is [R]; V3 is a widget; 5.3 read only; 5.4 copies (A5 A.4).
19. **The glossary** resolves every collision found (§2.3): Move up versus Move earlier / later; Theme versus Look versus Art style; Cue (was Trigger); Tag versus Topic; Today's map versus Map and directions; Aa (words only); Preview versus Test; Family and Section; Layer; Panel and Guide panel; Element and Part; Condition and Readiness; Visit length and Time of day; Feedback event; Card, Marker and Wall effect; Wall reveal and Intro; Guidance level; What it reads; Row options; Card layout.
20. **Citations fixed** (§9.1); **the superseded planning text** listed (§5.6); **inventory rows** for B, W, Unity and the plans (§5.1-§5.4).
21. **A6's 15 points** answered (§3.3), including the Undo grain (a guess) and the Texts check's coverage of component words.

### 6.2 · Open decisions (D18-D28)

Each one explains the feature first, then the options. The Architect can ask each as written.

#### D18 · Editor tools and test nodes
**The feature:** besides the app's settings, the Editor has its own tools: Undo, Save, the wall picker, the profile bar (a stand-in for the visitor), the preview bar under the phone, the Scene view, and test grids. Version 2 already gives each one a home: a tool for one feature stays on that feature's foldout; a tool for every tab sits outside the tabs; a tool for a whole tab goes to that tab's Test node (only Global Scene, Detail Card and Guide have one today).
**Question:** do we add numbered nodes for them?
- **A (Recommended):** number the outside area "0 · Editor tools" (with its own table, §4.0), and add a tab's Test node only when that tab gets its first whole-tab tool. **Why:** every tool the audits found already has one home, so new Test nodes would start empty.
- **B:** also add a Test node at the end of every tab now (App, Places, Library, Experiences, Languages & Terms). Uniform, but five empty nodes (A5 F4).
- **C:** keep v1's wording: an unnumbered "outside the tabs" list.

#### D19 · Questions about several places
**The feature:** the tour's quiz and quiz rallies ask questions. Each place has one question bank (accepted, D12). Some questions compare places: "Which of these buildings survived 1755?" No place's bank fits them.
**Question:** where do they live?
- **A (Recommended):** a bank for the wall, **Places › the wall › Questions**, which rallies, tours and Knowledge Check blocks read. **Why:** a question lives with what it is about, like one-place questions; the wall holds both places, and anything can reuse it without a copy.
- **B:** the game owns its own cross-place questions (Experiences › Games). Simple for one rally, but a tour or a second game cannot reuse them.
- **C:** no cross-place questions.

#### D20 · Media homes for the Guide and for games
**The feature:** each place has a Media foldout that holds its files. Call 19 lists the Guide among them, but the Guide tab has none: its music tracks and voice recordings sit inside the rows of "The mascot". Game pages may also need their own pictures or sounds.
**Question:** do we add them?
- **A (Recommended):** add **Guide › 0 · Media** (`media/guide/`: music, recordings; the mascot's models stay its look assets) and a **Media** foldout on each game (`media/games/<game>/`), like a route's. **Why:** call 19 already promises the Guide's; every owner then works the same way.
- **B:** the Guide's Media only; game pages show place media by reference.
- **C:** neither: the Guide's files stay as rows in "The mascot".

#### D21 · Games: shared rules, and the tile album
**The feature:** some settings apply to every game of a type, such as a quiz rally's default scoring or how close counts as "found". Separately, Playful's tile album collects tiles as the visitor finds places: it has its own screen (call 14: on in Playful) and its face on the card is the Collect block (call 16). Neither has a node.
**Question:** where do they go?
- **A (Recommended):** **Experiences › 0 · Shared rules** (defaults for every route and every game of a type); the album's sets of places become a **Collection** game in Experiences › Games; its screen becomes **App › Screens › Album** (on per theme). **Why:** each part sits with its domain: a set of places with a goal is an Experience; the screen is App's.
- **B:** no Shared rules (each game sets its own; defaults in code); the album is only an App screen, with its sets inside it.
- **C:** Shared rules as in A; the album as in B.

#### D22 · What else the Library holds: packs, labels, authoring
**The feature:** the plans add three wall-wide media jobs. **Packs:** which media downloads before the visit, and its size against the budget (the plan's P5.3 puts the pack meter in the Library; v1 put packs in App › Policy). **Labels and credits:** the rules for the "Reconstruction" label, the partners who lent material (Museu de Lisboa, CHAIA / Évora) and the credits page. **Authoring:** paid generation jobs, providers and their monthly spend, a style guide, and the assistant that drafts media.
**Question:** where do they go?
- **A (Recommended):** three Library sections: **5.5 Packs** (App › Policy keeps only the tier budgets and the Wi-Fi rule), **5.6 Labels, credits and partners**, **5.7 Authoring** (its outputs are always Drafts at their home's Media; the assistant's panel is an Editor tool; keys never enter the Editor). **Why:** all three are wall-wide media tasks, which is the Library's role (D14), and P5.3 already says "in the Library tab".
- **B:** packs stay in App › Policy (v1); label rules go to Policy too; authoring stays outside the Editor until it is built.
- **C:** a separate Media tab (R3's proposal). Not recommended: it reverses the accepted eight tabs.

#### D23 · Where a wall's theme picks are edited
**The feature:** the themes (Premium, Playful) are defined once in App › Design system. Each wall picks its accent, default theme, default mode, roundness, density, glass and motion level (stored per wall: `D.wall.theme`; Unity calls them "a wall's closed choices"). Today they are edited in the App tab ("keep until a second wall", DC30). Unity also stores the default mode twice (DC35).
**Question:** where are they edited?
- **A (Recommended):** **now, in Places › the wall › Theme** (its picks); App › Design system keeps the themes and the app's default. **Why:** the data is already per wall, the rule puts a wall's picks at the wall, and moving them later is rework.
- **B:** in App › Design system while there is one wall, written as an exception (E9); they move with the second wall.
- **C:** make them app-wide now: one pick for every wall (`D.wall.theme` → `D.app`).

#### D24 · May a theme choose the markers' look?
**The feature:** in W, choosing the Playful theme also dresses every marker in the "Storybook" point look (`W:32_design.js:306`). A theme sets the app's colours, type and shapes; marker looks belong to Global Scene.
**Question:** may a theme pick a marker look?
- **A (Recommended):** **no;** Global Scene › Markers' default picks get one column per theme (Premium → Classic, Playful → Storybook). **Why:** the marker system keeps its defaults in one table, and a theme stays tokens only.
- **B:** yes, a theme may pick looks of other domains (W today). Simple, but the theme becomes a second home for marker defaults.
- **C:** an audience picks it (App › Profiles), not the theme.

#### D25 · Where the Tag look lives
**The feature:** a Tag is a small label or card anchored on the wall beside a marker. W shows it at two moments: at rest (a level's tag layer, planned) and when the marker is tapped (On tap's tag looks: label, chip, card, immersive, panel).
**Question:** one family of tag looks, or two, and where?
- **A (Recommended):** **one family in Global Scene › Labels, Text & Fonts** (renamed "Labels and tags"); levels use it at rest, and On-tap layouts pick a tag look from it. **Why:** one tag looks the same at rest and on tap; a tag is the marker's label grown bigger.
- **B:** two families: tags at rest in Global Scene, tags on tap in App › On tap (v1's inventory).
- **C:** one family in App › On tap; levels pick from it.

#### D26 · Words and stories that change by audience or visit length
**The feature:** some screen words change with the audience: the Start screen's line for children, Coming soon's text, the search placeholder. A place's story also changes with the visit length (Quick within Classic within Deep), plus a children's version (W). Today a part's Aa holds one value per language, and Places › the POI › Audiences holds a place's words per audience only.
**Question:** how do we hold them?
- **A (Recommended):** a part may **declare audience words**: its Aa then shows a column per audience, and App › Profiles lists them (V8). Places › the POI › 9 becomes **"Audiences and times"**: what each audience and each visit length reads. **Why:** each word stays with its holder, and W's layered stories get one home.
- **B:** one word key per audience on the same Aa; visit lengths only choose which blocks show (a declared "shown from" per block); no rename.
- **C:** no per-audience screen words; layered stories as separate blocks.

#### D27 · Looks shared by several walls (later)
**The feature:** today there is one wall, so every look lives at the wall. With a second wall, a look both use must move up ("Move to App" is accepted, EFFECTS §8.18), but no node holds app-level looks.
**Question:** where do they go?
- **A (Recommended):** each domain tab's look list gets an **"On every wall" group**; Move to App moves a look there. **Why:** looks stay in their domain (D3); one App bucket would bring back version 0's Library › Looks.
- **B:** App › On every wall holds every app-level look and media.
- **C:** decide when the second wall arrives.

#### D28 · Who owns the first run
**The feature:** the first run is the pages before the wall: hello, who is exploring, how long, the theme, interests, the camera. W builds it as App › Onboarding (fixed questions). B builds it as the Guide's First pages (pages the mascot presents, with launch and skip rules). The plan merges them in P4 ("Onboarding, merged with B's First pages"). Version 1 lists both, so one flow has two homes (DC40).
**Question:** which tab owns it?
- **A (Recommended):** **App › Screens › Onboarding** owns the merged flow: its pages, order, questions, launch and skip rules, and their words (the mascot's line on a page is that page's words). The Guide owns the mascot's look and manner, and its tips. App › Profiles owns the options asked. **Why:** it is one flow of app screens, as the plan's P4 says; one home. Supported by A2, A4 and A5.
- **B:** **Guide › The mascot speaks up › First pages** owns the flow; App › Onboarding becomes a reference row (A1's proposal). It keeps B's code where it is.
- **C:** split: App owns what is asked and the layout; the Guide owns the order, launch, Skip and memory (A4's proposal). Two homes for one flow.

### 6.3 · Version 1's decisions, for the record

D1, D3, D4, D9-D11, D13-D17 were written out in version 1 §6.3 and accepted as recommended (call 19). Their text is not repeated here; the tree, the rule and the tables above carry their answers.

---

## 7 · Answers to the developer's questions (version 1, still true)

- **Q1 · Elements:** the mock's elements are **media files**, each edited at its home; Library › All media groups them by home.
- **Q2 · Components:** grouped by home; All media can switch to "what it does".
- **Q3 · Panels versus the Card tab:** Detail Card is the design; Places › the POI › Card is the instance; "Panels" are blocks.
- **Q4 · Looks versus templates:** looks are linked, each in its domain; templates are copied.
- **Q5 · Kinds reference:** help where a choice is made.
- **Q6 · Organise by domain?** Yes; the audits found unclear boundaries and missing nodes, not a failure of the principle (§1.7).
- **Q7 · Languages close to the client?** Yes: every word at its holder, every language side by side; the Texts check is the bulk view.
- **Q8 · Styles as low as possible?** Down to the wall, never lower (E1); instances set only declared properties.

---

## 8 · How to use this index (for agents and the developer)

1. **Before you add an Editor row, find its home with §3** (Q0-Q14). Name its node in §4. If no node fits, or two fit, **update this index first**, then build.
2. **Check §5.6 before following a planning document.** If it says an old home, follow the new one.
3. **One home per thing.** A row never copies another node's data. Other tabs show a reference ("Edit in Places › the Paço ›") or a view (§1.6).
4. **Definitions and instances.** An instance sets only declared properties (D17); anything else is "Save as a new look…".
5. **Users move homes, readers never do** (§1.1). Move up is offered, never automatic.
6. **Each new row states, in its brief or commit:** its node; its data path (`D.*`, `P.*`, `LAB`, or the media records); its demo (▸); its one **Undo** step (one per field edit, committed when the field loses focus: a guess until the Editor kit is checked, A6 #15); its Unity counterpart (or "new"); its words (which part's Aa or which field, every language); LAB or DEV if it is a tool.
7. **Labels and messages name things, never ids** ("Paço · 3D viewer", not `c_paco_3d`).
8. **Editor words** (labels and help the author reads) are one language, app-agnostic, and never in Aa or the Texts check.
9. **A design question becomes an option with a default,** placed by this tree (the framework rule).
10. **When a decision of §6.2 is taken,** update this file: move it to §6.0, replace its PROPOSED marks and provisional homes, and cite it.
11. Keep `PROTOTYPE_STRUCTURE.md` (code homes) and this file (Editor homes) in step.

---

## 9 · Not verified

- **The code was not re-read for version 2.** New citations come from the audits (read on 2026-11-17). B's `src/` is being edited, so B's line numbers may shift.
- **The mock** is now version 3; this file's M citations are the version 2 mock's.
- **Proposed data, none in code yet:** `D.media`, `D.library.components`, the look registry, `D.wall.mediaHere`, `.zones`, `.routes`, `.games`, `.moments`, `D.app.policy`, `D.app.feedback`; the `home` field; `media/guide/` and `media/games/`; one `library.json` per wall.
- **Guesses:** that POI names need translating (DC34); that the visitor sees the POI order; that a block layout could declare show / hide per row; Move down; the Undo grain; reactions per POI; wall-level Sources; the token Worker under 7.5; one list of wall kinds in code.
- **Not checked by any audit:** whether the visitor reads the badge, condition, level and keyword-field labels (A3 C.2-4); the hunt's own Editor rows (none in B); Unity's real window (no MCP); the help texts' wording.
- **UI Toolkit's `<AttributeOverrides>`** comes from general Unity knowledge (§1.4).

### 9.1 · Citations fixed in version 2

| Version 1 said | Correct | Found by |
|---|---|---|
| W's tabs "Global, Specific, Experiences, App, Decisions" at `W:28_editor_shell.js:12` | App · Global Scene · Specific Marker · [Detail Card] · Experiences · [Guide] · Decisions (`shell_body.html:48-54`); dispatch at `W:28_editor_shell.js:13` | A2 #10 |
| 2.3's "From" without W | W `W:21_tab_global.js:14` | A2 #171 |
| 2.4's W point styles at `W:21_tab_global.js:17-23` (the heading) | rows at `W:33_markers.js:220-263` | A2 §C |
| W's On-tap looks at `W:24_tab_app.js:482-484` (the section list) | rows at `:375-393` (layouts), `:429-438` (tags), `:446-449` (button groups) | A2 #127-#143 |
| W's Wall Life at `W:21_tab_global.js:30` only | rows at `W:22_wall_life_rows.js:10-83` | A2 #231-#294 |
| §5.1: B's Marker (locked) → 2.4 only | shape and icon → 2.4; the category table → 2.1 | A1 #14 |
| §5.3: Unity's Global Scene → "2.2-2.6" (never 2.1) | Category Symbols → 2.1 | A3 G6 |
| §5.3: Unity's Card Container → 4.1 | row by row: 4.1, 8.1, 3.1, 1.2, 1.5, 4.6 | A3 D3, D7, D11 |
| §5.3, §5.6: all of Default Media → 5.3 | the wall's own stock → 3.1; the framework's → 5.3 | A3 D37 |
| §5.3: Navigation → 4.6; Sections → 4.2 | Layout and Open one at a time → 4.1; Bar Groups, Families, Block Order → 4.2; the section style → 4.2 | A3 D13-D20 |
| §5.3: Marker Style → 3.3.3 | Category and Level → 3.3.1; the rest → 3.3.3 | A3 S8-S9 |
| 4.0's Unity column "none" | Unity has a Test sub-foldout per section and a Card Container Test | A3 B.5 |
| 4.5: Templates as a Detail Card foldout | drawn inside the Block Library foldout (`…DetailCard.cs:251-252`) | A3 C.1 |
| 4.6 "Contents sheet (planned)" | built (`B:card/controls.js:76-81`) | A1 #100 |
| B entries that no longer exist: Next card peek, 6 · Shared Content, Detail Card's 7 · Guide, 4.0's reference marker and Focus, the Top bar's Settings button | removed in B (`B:card/controls.js:27, 62`; `B:editor/texts.js:43`; `B:editor/guide-tab.js:109`); Next card peek kept for Unity (`…DetailCard.cs:82`) | A1 §A.6, A4 |
| §1.1 "media → the Library" | media → its home's Media; media looks → the Library | A5 S1 |
| 7.2 owns the guide's music | 7.1 Voice and guide (call 4; B draws it there) | A1 #138 |
| 2.7 owns "the measured alignment error" while §5.2 sent W's Wall fold to 3.1 | 3.1 Tracking (measured); 2.7 (simulated) | A2 #166 |
| 3.3.3's data includes `status_level_key` while 3.3.1 owns "status" | Condition in 3.3.1 only | A2 #266, A3 S13 |
| 1.5 owns "packs and the pack meter (P5.3)" while `PLAN:83` says "in the Library tab" | pending D22; listed in §5.6 | A4 #54 |
