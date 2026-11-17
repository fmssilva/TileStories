# The TileStories Editor index (version 1, 2026-11-17)

The map of the merged TileStories Editor: every tab, section and row, with one home each.
Use it before you add anything to the Editor. Each thing has exactly one home. Every other place shows it as a reference with "Edit ›".

**Version 1** (2026-11-17) follows the developer's domain-centric review. Changes from version 0:
- **New §1, the ownership rule.** A thing lives at the lowest common owner of everything that uses it. Definitions and instances are kept apart, and an instance may override only what its definition declares. Cross-cutting tasks get views that store nothing.
- **Media is edited in its place.** A place's media files and media components, with their configuration (D9), are edited in Places › the place › Media. The Library becomes the browser over every home, plus media looks and the framework's stock.
- **Looks are edited in their domain's tab:** markers in Global Scene, card parts in Detail Card, On tap in App, media in the Library. Version 0's single Library › Looks bucket is gone. D3 is reopened with a new recommendation.
- **Words are edited in place, in every language.** Every word sits on its UI element (Aa) or its content field. Languages & Terms keeps the languages, the Terms and the Texts check, which is a bulk view.
- **Decisions:** D2, D7 and D9 are recorded as accepted. D5, D6, D8 and D12 are settled by the rule. Four decisions are new (D14-D17).
- **Fixed:** two broken references in version 0's inventory (DC31 → DC29, DC30 → DC28).

**Sources read** (read only, 2026-11-17):
- the decisions: `research/EFFECTS_ORGANISATION.md` (§1-§8), `../_4.2_Lab_Merge_Plan.md` (§2, §5 calls 1-18);
- **B**, the home Lab: `lab_src/src/editor/*.js` (in v1 also `words-tab.js`, `texts.js`, `components.js:127`), `src/core/words.js`, `src/guidance/editor.js`;
- **W**, the frozen World Editor Lab: `_4.1.2_Prototype/lab_src/js/20-28*.js`, `31_main.js`, `32_design.js`;
- **U**, Unity's POI Editor, `TileStories/Assets/Framework/Editor/POIEditor/` (in v1 also its folder list, `DetailCard/…CardTexts.cs` and `…DetailCard.cs`), and its data: `Runtime/Core/WallConfigData.cs`, `Runtime/Core/CardConfigData.cs`, `Runtime/Blocks/CardStrings.cs`;
- **M**, the organisation mock: `design_review/media_org/media_org_mock.html` (its `DB`, lines 229-463). Version 1 reuses version 0's M citations; the mock was not re-opened.

**Marks:**
- **From:** B, W, U, M (the mock) or **new**.
- ✱ **duplicate:** two places own the same thing. ⚡ **conflict:** one thing is split, or one word names two things.
- **(guess)** marks an inference, not something read in code or a decision.
- **D1-D17** are decisions (§6). **E1-E8** are the rule's exceptions (§1.3). **V1-V8** are the cross-cutting views (§1.6).
- **[D]** a definition branch, **[I]** an instance branch, **[V]** a view, **[R]** rules (§1.4).

Paths: `B:` is `proj_guides/_4.2_TileStories_Lab/lab_src/src/`, `W:` is `proj_guides/_4.1.2_Prototype/lab_src/js/`,
`U:` is `TileStories/Assets/Framework/Editor/POIEditor/`, `M:` is the mock file. `Runtime/…` is under `TileStories/Assets/Framework/`.

---

## 0 · The tree at a glance (the target)

The eight tabs and their order were accepted on 2026-11-17 (D2 + D7). The domain-centric review keeps the list. It changes what Library and Languages & Terms hold, not the tabs (§1.7).

1. **App** · the app around every wall
   1. Profiles [R] · audiences and their named picks, times, Who's exploring
   2. Design system [D] · look and mode, colour, type, spacing and shape, depth and motion; the UI components (buttons, icons, panels, controls, lists, navigation, sheets), each with its options, words (Aa) and demo; Free colours (LAB ONLY)
   3. Screens [I] · Start, Onboarding, Main AR screen, On tap (with **its looks** [D]: layouts, tags, button groups), Explore menu, Settings and You, Capture and share (planned)
   4. Sound and haptics [D]
   5. Policy [R] · how much plays at once; the visitor gate (read only); packs (P5.3)
   6. On every wall [I] · App-level Media here, App-level routes (links), App media (a home, only with several walls)
2. **Global Scene** [D] · the wall's marker system: what every marker shares
   1. Categories
   2. Hierarchy Levels (each level picks its layers and its looks)
   3. Labels, Text & Fonts
   4. Markers · **the marker looks** (point, region, badge, outline, marker effects) and the wall's default picks, with their tables
   5. Orientation · LOD · Zoom · Displacement
   6. Select, Filter & Search
   7. Test & validate (LAB parts marked)
3. **Places** [I] (was Specific Marker) · one place at a time: the wall, then its zones, then its POIs
   1. The wall · identity and frame, georeference, budget, **Media** (its home), On the wall, Everything on this wall [V]
   2. A zone · its shape, **Media** (its home), On the wall
   3. A POI · 1 Identity, 2 Position and shape, 3 Marker look, **4 Media** (its home), 5 On the wall, 6 Buttons on tap, 7 Card, 8 Guide script (with its Questions), 9 Audiences, 10 Lenses
4. **Detail Card** [D] · the design every card and page follows
   0. Preview & Test (LAB ONLY)
   1. Card · sheet, look, sound, next card peek, mini player
   2. Sections · all sections, each section
   3. Blocks · each block kind's defaults, **its elements' looks**, **block layouts**
   4. Motion and edges · motions, interactions, edges and dividers (named looks)
   5. Templates · card starters, block templates, page templates
   6. Card Controls · each control with its options, words (Aa) and demo; Hints [V]; loading and states
   7. See it as · the lenses' settings and the wall's topics
5. **Library** · the wall's media, across every home
   1. All media [V] · every file and component from every home: search, filters, audits, bulk review; each row "Edit in its home ›"
   2. Media looks [D] · each media kind's named looks, In a card and On the wall
   3. Framework stock (read only)
   4. Wall Kits (after P6)
   - help, not a section: the Kinds and cues reference (settled, §6.1)
6. **Experiences** [I] · across places, in an order or with a goal
   1. Routes · stops (a target, a line, a page), its own Media home
   2. Games · hunts, quiz rallies (the rally's questions [V])
   3. Moments · wall-wide timelines (D11)
7. **Guide** [D] · the mascot and everything it says or does on its own
   1. The mascot · 2 The tour · 3 Games on the tour · 4 The mascot speaks up · 5 Ask the mascot · 6 Preview & Test
   - read only: Lines that play media [V]
8. **Languages & Terms** · the wall's languages and its shared words
   1. Languages [D] · 2 Terms [D] · 3 Texts check [V]

Outside the tabs: the profile bar (the visitor's profile, a Lab stand-in), Undo / Redo, the phone's preview bar (LAB ONLY).

---

## 1 · The ownership rule

### 1.1 · The rule

> A thing lives at the **lowest common owner** of everything that uses it. It is edited there: that is its **home**.
> Every other place shows it as a reference: "Paço · 3D viewer · Edit in the Paço ›".
> When a second owner starts using it, it **moves up** one level (like the accepted "Move to App", EFFECTS §8.18). It is never copied.

Two questions give the home:
1. **How low?** Find every use, then take the lowest owner that holds them all: block → POI → zone → wall → app → framework. EFFECTS §1 already says this for uses: "a use picks a preset at the smallest scope that holds everything it touches" (`EFFECTS_ORGANISATION.md:17`). Version 1 applies the same rule to everything else.
2. **Which domain?** At that level, take the tab of the system that draws it:
   - markers → Global Scene;
   - cards and pages → Detail Card;
   - the screens and UI parts around the wall → App;
   - the mascot → Guide;
   - media → the Library;
   - one place → Places;
   - one route, game or moment → Experiences;
   - the wall's languages and shared words → Languages & Terms.

This is how the developer's code analogy maps:
- **Places and Experiences are the entities' pages.** Each hotel has its own page: each POI has its identity, media, card, script and words.
- **Global Scene, Detail Card, App › Design system and Guide are the domains' shared parts.** They are the components a hotel page uses.
- **No tab is a type folder.** Version 0 had two: "Library › Looks" (five domains' looks in one list) and "translations → Languages & Terms". Version 1 removes both (§1.7).

### 1.2 · Checked against every kind of thing

| Thing | Its users | Lowest common owner → its home | Holds? |
|---|---|---|---|
| Media file | the Media here of the place it was made for | that place → Places › the place › Media (`media/pois/<poi>/`, EFFECTS §7) | Yes. The homes already work this way. |
| Media component, with its configuration (D9) | the Media here cells that show it | that place → Places › the place › Media. A route's page-only media → Experiences › the route (§8.14). | Yes. The Paço's 3D animations and hotspots are edited in the Paço. |
| Media look ("3D viewer · Kids") | every component of that kind on the wall | the wall, media domain → Library › Media looks | Yes, with E1 |
| Marker look | the levels and the POIs that pick it | the wall, marker domain → Global Scene › Markers | Yes, with E1. Unity's marker looks are already there. |
| Card-part look (element style, block layout, motion, interaction, edge) | blocks on every card and page | the wall's card design → Detail Card | Yes, with E1. B's are already there (`B:editor/card-tab.js:47-62`). |
| On-tap look (layout, tag, button group) | the levels, the POIs, the app's default | the app's On tap screen → App › Screens › On tap | Yes, with E1 |
| Theme tokens and UI components | everything | the app → App › Design system | Yes |
| Template (card starter, block template, page template) | none live: it is copied | the card and page design → Detail Card › Templates | E2 |
| UI word ("Read more") | its UI element | the element's foldout, Aa, every language | Yes. B does it (`B:editor/texts.js:2`: "each element the phone shows has ONE component foldout (its options, its Aa words, its Demo content)"). |
| Content word (the Castelo's "The Story" text) | its block | the block → Places › the POI › Card › the block, one field per language | Yes. It is already stored there: B (`B:editor/components.js:127`, one field per language) and Unity (`BlockFieldValue.text`, `CardConfigData.cs:422`). |
| A translation of either | the same word | the same field: a language is a field, not a place | Yes, plus the Texts check (V1) |
| A POI's name and summary | its marker, its card, search, the guide | the POI → Places › the POI › Identity, every language | Yes. They are one language today (DC34). |
| Term (glossary + search synonyms) | search, every card, the guide | the wall → Languages & Terms › Terms | Yes, with E7 |
| Language list | every word | the wall → Languages & Terms › Languages | Yes |
| A tour step's guide line | that place | Places › the POI › Guide script | Yes |
| A route stop's line | that route | Experiences › the route | Yes |
| Tip, remark, the mascot's own lines | the mascot | Guide (each item with its own words, B owners `gd:i:*`, `B:core/words.js:413-414`) | Yes |
| Quiz question | the tour's quiz and a quiz rally | the place it is about → Places › the POI › Guide script › Questions | Yes (was D12) |
| The guide's music tracks and voice recordings | the guide | Guide › its section; their files have the Guide as home (`media/guide/`, guess) | Yes (DC22) |
| Cue | every use | framework code → help in the "When" picker | Yes. It is code, with no owner in the Editor. |
| Kind | every "Add…" menu | code → help where a kind is chosen | Yes |
| Marker defaults (per-category, per-level tables) | every marker of the wall | the wall's marker system → Global Scene | Yes |
| Route, game, moment | itself; it references places | Experiences › it | Yes |
| Hunt target | one game | a zone (§8.1) → Places › the zone; the game references it | E5 |
| App policy, the visitor gate | every wall | the app → App › Policy | E3 |
| A wall's budget value | the wall | Places › the wall | Yes |
| Framework words, looks and stock media | every wall that keeps them | the framework, shown read only at the thing's home | E4 |
| Category, level, badge, outline tables | every marker, search, filters | the wall → Global Scene | E7 |

### 1.3 · Exceptions: where the rule bends, and why

| # | Exception | Why |
|---|---|---|
| E1 | **Looks never go below the wall.** A look used by one POI still lives in its domain tab, shown "Used by 1". | A look exists to keep things the same. A look owned by one POI is a per-POI override in disguise, and the plan forbids those: "Values are never overridden one by one per POI" (`_4.2_Lab_Merge_Plan.md:59`). Each look also carries a Calm and a Reduced form and a cost (EFFECTS §1), which a one-off cannot afford. |
| E2 | **Templates live where they are picked:** Detail Card › Templates, even when a place made them ("Save as template…"). | A template is copied on apply, so it has no live users to own it. |
| E3 | **App policy and the visitor gate have no lower owner on purpose.** | A wall may only be quieter, never louder (EFFECTS §1, layers 4-5). |
| E4 | **Framework defaults have no owner in the Editor.** They show at the home of what they default: the framework's wording is a word's placeholder, ↺ returns to it, and a framework look is "based on" for a wall look (§8.9). | Unity's word chain already works so: wall → app → framework (`CardStrings.cs:4-10`). |
| E5 | **Everything with a position lives in Places,** even when one game or route is its only user (a hunt zone). | There is one map, one georeference and one budget per place. The game references the zone. |
| E6 | **The rule decides where you edit, not which file stores it.** Unity keeps one `config.json` per wall and one `CardStrings.asset`. The Editor home is per owner. | Splitting files per POI would make saving, Undo and loading harder, with no gain for the author. Media files are the one case where the home is also a folder on disk (EFFECTS §7), so moving one up moves the file (D15). |
| E7 | **Wall-wide tables and vocabularies are shared by definition:** categories, levels, badge categories, outline levels, the Terms, the topics of See it as. Their home is the wall system that uses them most, never a place. | They exist to be shared. A per-place copy would split one vocabulary in two. |
| E8 | **A cross-cutting task gets a view, not a home** (§1.6). | Translating a whole wall, auditing licences and checking the budget need many homes at once. |

### 1.4 · Definitions and instances

The developer's addition (2026-11-17, translated): "For UI components we can also have tabs that define components (buttons, icons, elements, blocks, pages) with style and composition. The client simply uses the instance and, if it wants, overrides something."

**Yes, and the tree already splits this way.** A definition's lowest common owner is usually the app, the wall or the framework. Instances live in their places and pages.

| Tab · branch | Role | What it defines or holds |
|---|---|---|
| App › Design system | **[D]** definitions | tokens; the UI components: buttons, icons, panels, controls, lists, navigation, sheets |
| App › Screens | **[I]** instances | the app's own screens. Each uses UI components and sets their declared properties. On tap also defines its looks [D]. |
| App › Profiles, Policy | **[R]** rules | named picks per audience; how much plays at once |
| Global Scene | **[D]** | the marker system: marker looks, tables, defaults |
| Places | **[I]** | the wall, zones and POIs: their picks, uses, cards, content and media |
| Detail Card | **[D]** | elements' looks, block kinds' defaults, block layouts, page chrome, card controls, templates |
| Library › Media looks | **[D]** | each media kind's looks |
| Library › All media | **[V]** | a view of every home's media |
| Experiences | **[I]** | routes, games, moments and their pages |
| Guide | **[D]** + **[R]** | the one mascot, its behaviour, its own lines |
| Languages & Terms › Languages, Terms | **[D]** | the wall's languages and shared vocabulary |
| Languages & Terms › Texts check | **[V]** | a view of every word |

**The developer's list, mapped:**
- buttons, icons, controls and sheets → App › Design system;
- elements (title, paragraph, picture row) → Detail Card › Blocks (the elements' looks);
- blocks → Detail Card › Blocks (each kind's defaults, block layouts);
- pages → Detail Card › Card, Sections and Card Controls (the page's chrome) and Templates (page templates and card starters).

The composition already goes in four levels (EFFECTS §7): elements → components → blocks → pages.

**Overrides: the reconciling rule (D17).**
- Call 18 says "a use stores only a pick, an intensity, a placement and a cue. Another look is a new named wall version" (EFFECTS §5.2). The plan adds "values are never overridden one by one per POI" (`_4.2_Lab_Merge_Plan.md:59`).
- The developer now proposes overrides.
- Both fit if **an instance may override only the properties its definition declares**, the way Figma's component properties work.

| Rule | Detail |
|---|---|
| **Declared properties only** | A definition lists what an instance may set: its content (text, a media or icon swap), show / hide of a declared part, a declared variant, and for a use its intensity, placement and cue. Everything else stays the definition's. |
| **An undeclared change is a new variant** | Want a different colour or spacing? "Save as a new look…" from the instance makes a named variant at its owner (E1), prefilled with the change, and the instance picks it. |
| **Every override is visible** | On the instance: "Overridden · Reset", with the plan's existing marking (bold + blue bar + ↺, `_4.2_Lab_Merge_Plan.md:60`). On the definition: "Used by N · N overrides", each with a link. |
| **Templates are outside this rule** | A template is copied, so after applying it everything is the instance's own. Only linked things (looks, layouts, components) have overrides. |

**Checked against what exists:**

| Where | What it does today | Fits the rule? |
|---|---|---|
| Unity block instance | `BlockInstanceData` stores `variant`, `display` and `emphasis` per block, plus its field values (`CardConfigData.cs:402-415`). The variant falls back to the Block Library's default (`BlockKindSetting`, `BlockFieldDefault`, `CardConfigData.cs:369-389`). | **Yes.** These are declared properties: a variant from the kind's list, a declared display, a declared emphasis, and content. |
| Unity Component Overrides | A block overrides a shared card component's switches (`page_chrome_breadcrumb`, `page_chrome_prev_next`, `CardConfigData.cs:145-148`) and may give its own words (`Runtime/Blocks/BlockKindDefinition.cs:28`; the field is at `Runtime/Blocks/Elements/BlockSurfaces.cs:72`). | **Yes.** A declared on/off and declared words. This is today's version of the rule (DC33). |
| B's linked patterns (block layouts) | "A pattern owns its rows' styles; a marker only fills its content" (`B:editor/components.js:106`). Adding a row to a pattern adds a slot to every story that uses it (`B:editor/shell.js:74`). | **Yes.** The slots are the declared content properties. A declared show / hide per row would be new (guess). |
| B's element styles | A row picks a named style. A new style is "Copy" of one (`B:editor/shell.js:72`). | **Yes.** An undeclared change = a new named style. |
| W's per-POI On tap values | distance, tag, action component, focus per POI (`W:23_tab_specific.js:29`) | **No.** They are already settled to become a pick of a named style (plan §2, DC21). |
| Unity UI Toolkit | A UXML template instance can override its children's attributes with `<AttributeOverrides>` (general Unity knowledge, not verified in this project). This project builds its views mostly in code; one UXML was found (`Runtime/UI/Screen/Zoom/ZoomControlView.uxml`). | **Yes,** if each view's options class (P3's `ButtonView` options) is the list of declared properties. Unity's Prefab overrides allow any property; that is the "free override" option the rule leaves out. |

### 1.5 · Moving up

- **When:** a second owner uses a thing whose home is a lower owner. Example: the Torre's card shows the Paço's 3D model.
- **What the Editor does:** the thing gets an "Outside its home" badge in both places (M:860), and its home offers "Move up to the wall", or to the zone that holds both. This is one Undo step. The id never changes, so no use breaks. For a file, its folder moves (`media/pois/paco/` → `media/_wall/`).
- **Never a copy.** "Duplicate" exists only for blocks (§8.11) and for templates on apply, because those are meant to drift apart.
- **Moving down** (guess, low priority): when one user is left, the home offers "Move down to the Paço".
- Whether moving up is offered or automatic: **D15**.

### 1.6 · Cross-cutting views: edit at home, see across

A few tasks need many homes at once. One pattern serves all of them:
1. **A view stores nothing.** Each row is the value at its home, with "Lives in …" and "Edit in its home ›".
2. **Creating, deleting and moving happen only at home.** A view's "Add" first asks for the home.
3. **A view may edit a field in place only when the task is bulk by nature** (translating, reviewing, approving). It edits the same stored value. B's Texts check already works this way (`B:editor/words-tab.js:36`: "Each text is stored once, where its part is; this tab and the parts edit the same value").
4. **Each view lives in one tab:** the domain of its task.

| View | The task | Lives in | Edits in place | Needed? |
|---|---|---|---|---|
| V1 Texts check | translate a whole wall; find missing words; export to a translator | Languages & Terms › 3 | the words, every language (D16) | **Yes.** Without it a translator opens hundreds of foldouts. B has it (`B:editor/words-tab.js:55-60`). |
| V2 All media | find a file; audit licences, AI records and review states; find Unused or Outside its home; plan packs | Library › 1 | review state, licence (bulk) | **Yes.** These are wall-wide tasks, and the rules need them: only approved media ships (§8.16). |
| V3 Used by N · N overrides | before editing a shared thing, see what will change | on every look, layout, component, file and term | nothing | **Yes** (EFFECTS §7, §5.6) |
| V4 Everything on this wall | the wall's budget; what plays where | Places › the wall | nothing | **Yes.** It explains the budget meter. |
| V5 Lines that play media | which guide lines start media | Guide | nothing | Keep, small |
| V6 Hints | the guidance as the card shows it | Detail Card › Card Controls › Hints | nothing | Keep (DC20) |
| V7 A rally's questions | what a quiz rally will ask | Experiences › Games › the rally | nothing; each row "Edit in the Paço ›" | **Yes** |
| V8 What an audience changes | an audience's picks across markers, card, media and guide | App › Profiles › the audience | its picks: they are the audience's own (a home, shown as a list) | **Yes** |
| — A browser of every look | | | | **Not needed.** V3 on each look and V8 per audience cover it. |
| — A JSON of every phrase | | | | **Not needed.** The Texts check is the readable form. Each tab's json box shows only what that tab stores. |

### 1.7 · Verdict: does organising by domain suit the Editor?

**Mostly yes. B and Unity are already closer to it than version 0 was.**

**Where it helps:**
- **Media in its place.** The Paço's files, its 3D viewer, its hotspots and animations (D9) are edited in Places › the Paço › Media, next to the card and the wall uses that show them. There is no jump to a Library tab and back.
- **Words in place, every language side by side.** B already does it for interface words (`B:editor/texts.js:25-36`) and content (`B:editor/components.js:127`). Unity already stores content words in the block (`CardConfigData.cs:422`). What changes is the Editor: Unity's Detail Card › Card Texts (`U:DetailCard/POIEditorToolWindow.DetailCard.cs:53`) is a type-bucket list of every card word. It dissolves into each component's Aa (DC31).
- **Looks in their domain.** Each look sits next to the defaults and the picks of its own system. Unity's marker looks (Global Scene) and B's card-part looks (Detail Card) are already there, so the domain answer moves less than version 0's Library › Looks would have.
- **One question bank per place, route media in the route, guide music in the guide:** each has one home with no special case.
- **Definitions vs instances** (§1.4) is the same split as `components/` per domain: each domain defines its parts once, and the places use them.

**Where it would hurt** (the exceptions of §1.3):
- **Looks per POI** would bring back per-POI styling (E1).
- **Translating only in place** would make a translator open hundreds of foldouts (V1).
- **Moving files on every second use** would churn folders and packs (D15).
- **Splitting the data files per place** would harm Unity's save, Undo and load (E6).
- **Dissolving the Library entirely** leaves no home for licence audits, Unused media or the framework's stock (D14).
- **Terms or categories per place** would split one vocabulary (E7).
- **Free overrides of any property** would undo "define, assign, place" (D17).

**Type buckets left after version 1:**
- In the Editor: none.
- In code, outside this index's scope:
  - Unity's `U:LivePlayModeConfig/` holds one applier per domain (`LivePlayModeLodApplier.cs`, `…MarkerApplier.cs`, `…CardApplier.cs` and others).
  - `U:Shared/` holds Global Scene's defaults (`DefaultCategoryStyles.cs`, `DefaultBadgeCategories.cs`, `DefaultOutlineLevels.cs`).
  - B's `editor/` holds every tab's file, while `audiences/`, `guide/` and `guidance/` draw their own Editor sections.
  - See §5.6.

**The tab list:** the accepted eight stand. Nothing in the principle demands a change.
- The Library keeps a tab because its tasks are wall-wide (V2) and it is the home of media looks and the framework's stock.
- Languages & Terms keeps a tab because the language list and the Terms belong to the wall, not to a place.
- "Library" could be renamed "Media", since it now holds only media. That is optional and not proposed.

---

## 2 · The model in one screen

### 2.1 · The layers, from code to visitor

| # | Layer | One sentence | Home (where it is edited) | Needed? |
|---|---|---|---|---|
| 1 | **Kinds** | What a thing *can* be and do: its controls, knobs, presentations, Calm and Reduced forms, cost, default cue, and its **declared properties** (§1.4). Written in code, never edited. | Code. Help in every "Add…" menu (settled, §6.1). | Yes |
| 2 | **Media content** | **Media files** (one record per file) and **media components** (one or a few files plus their own content: captions, hotspots, tour stops, 3D animations, D9). Usable on any surface. | **Their home place** (Places › the place › Media; a route; the Guide; App). Library › All media lists them all. | Yes |
| 3 | **Looks** | A named way *one kind* looks and behaves in *one presentation*. Linked: editing it changes every use ("Used by N", Undo). | **The tab of its domain** (D3): Global Scene, Detail Card, App › Screens › On tap, Library › Media looks. The theme: App › Design system. | Yes |
| 4 | **Templates** | A ready-made *arrangement of several things*: a card's blocks, a block's rows, a page's blocks. **Copied** when applied. | Detail Card › Templates (accepted, D2) | Yes |
| 5 | **Instances** | One place's or one page's concrete content, picks and declared-property overrides: a POI's card, a zone's wall media, a route stop's page. Each "Media here" is one instance. | Places › the place; Experiences › the page | Yes |
| 6 | **Experiences** | Routes, games and moments. They reference places and media, fire cues and own pages, plus their own page-only media. | Experiences | Yes |
| 7 | **App policy** | How much plays at once, the device tiers, the budget rules, what the visitor may change. | App › Policy, App › Screens › Settings and You | Yes |
| 8 | **Visitor settings** | How little: the visitor's choices (`P`), which can only make things quieter. | The app's Settings on the phone. The Editor only says what is offered. | Yes |

**Notes kept from version 0:**
- **Kinds are several registries, one idea:**
  - block kinds (U `Runtime/Blocks/BlockKindDefinition.cs`);
  - element kinds (U `Runtime/Blocks/Elements/ElementRegistry.cs`, B `core/catalogues.js:3`);
  - media component kinds (M:360);
  - cues (M:431);
  - action types (`W:27_tab_decisions.js:16`);
  - Wall Life kinds (`W:01_data.js:31-41`);
  - marker shapes.

  All are code, and none is a tab.
- **"Panel" is a block.** The mock's panel (M:320) is a block on a page. "Panel" stays the word for a UI surface (D1).
- **Patterns are looks, not templates.** B's patterns are linked (`B:editor/shell.js:74`; `B:editor/components.js:106`). Unity's block templates and card starters are copied (`U:DetailCard/BlockTemplates.cs:3-5`, `U:SpecificMarker/CardStarters.cs:3-5`). Both are kept, named apart (D4).

### 2.2 · Block, template, look, component: the four words

| Word | Is | Is not | Linked or copied | Example |
|---|---|---|---|---|
| **Media component** | a file (or a few) + its own content and configuration, shown by a kind's controls; it lives in its home place | a look (it has no style of its own) | referenced by every Media here that shows it | "Paço · 3D viewer" (M:301), home: the Paço |
| **Look** | named settings of one kind in one presentation; it lives in its domain's tab | content (it holds no file and no words of a place) | **linked**: edit once, every use changes; an instance may set only declared properties (D17) | "3D viewer · Kids" (M:343) |
| **Block** | one cell of a page: a kind with this page's content; may hold Media here cells | reusable (it belongs to one page, §8.11) | an instance | the Paço card's "Then and now" block (M:323) |
| **Template** | a ready-made list of blocks, or of a block's rows, with looks but no content | linked | **copied** on apply ("Re-apply" adds back missing rows) | "AR point" starter (`B:editor/marker-tab.js:51`) |

All four are needed:
- A look answers "how does this kind look here?".
- A template answers "what do I start this page with?".
- A component answers "which media, with which captions?".
- A block answers "what is on this page, in which order?".

### 2.3 · One word per concept (the glossary, D1)

| Concept | Word on screen | Code / data | Retired words (and where they are used today) |
|---|---|---|---|
| where a thing is edited | **Home** ("Lives in …", "Edit in its home ›") | the owner's node | -- |
| moving a home to a higher owner | **Move up** (and "Move to App") | changes `home` (guess) | -- |
| a property a definition lets an instance set | **Declared property**; on screen "Overridden · Reset" | the kind's or look's option list | -- |
| a file | **Media file** | `D.media[]`, `media:<id>` (P5.3, EFFECTS §5.10) | "Element" (M:275); kept for UI atoms |
| a UI atom of a block (title, paragraph, picture row) | **Element** | U `BuiltInElements`, B `KINDS` | -- |
| a file + its controls and content | **Media component** | `D.library.components[]` (proposed) | "Component" alone (M:296) |
| a button, chip, sheet, toast… | **Component** (UI) | U `Runtime/UI/Components/`, plan §2 | W's "Tag components / Action components" (`W:24_tab_app.js:482-483`) become On-tap looks |
| a cell of a page | **Block** | U `BlockKindDefinition`, `D.poi.card` | "Panel" (M:320) |
| a glass / solid / photo surface | **Panel** (UI component) | `W:32_design.js:330` | -- |
| a named look of one kind | **Look** | `EffectDefinition` (EFFECTS §1) | "Preset" (M:335), "style" (W styles; B element styles) |
| a ready-made arrangement, copied | **Template** (**Card starter** for a whole card) | U `BlockTemplates`, `CardStarters` | -- |
| a linked layout of element rows | **Block layout** | B `D.blocks.patterns` | "Pattern" (`B:core/state.js:96`) |
| "this media, on this surface, with this look, when this happens" | **Media here** | `EffectUse` | "use" |
| the guide's narrated tour of one place | **Tour** | `D.tour.guideSteps` (`B:guide/tour.js:7`) | -- |
| a walk across places | **Route** | `D.wall.routes[]` (proposed) | W's "Tours & routes"; the cue "Tour step" becomes **Route stop** |
| a wall-wide timeline the visitor starts | **Moment** | `D.wall.moments[]` (proposed) | the 3D component's clips become **Animations**; "the mascot's moments" stays |
| glow / pulse on a marker | **Marker effect** | U `EffectDefaults` (`WallConfigData.cs:248`) | "Effects" (U Global Scene) |
| a section start, a divider | **Edges and dividers** | B `D.blocks.effects` | "Effects" (`B:editor/components.js:90`) |
| an effect played on the wall | **Wall effect** (a media component kind) | `EffectDefinition` | -- |

---

## 3 · Where does X go? (the decision tree)

Ask in order. The first **yes** gives the one home.

1. **Is it code:** a new kind, its controls and declared properties, a cue, a shape type, a fixed rule a build check holds?
   → **Code.** It shows only as help where it is chosen ("Add…" menus, the "When" picker).
2. **Does the visitor choose it on the phone?**
   → **The visitor (`P`).** Its Editor part is one row in App › Screens › Settings and You (offered or not), plus the author's default at the thing's home.
3. **Is it only a Lab or developer tool?**
   → the owning tab's **Preview & Test**, marked LAB ONLY.
4. **Is it a word?**
   → **On its UI element's foldout (Aa), or in its content field, with every language side by side.** The Texts check (V1) lists it too.
5. **Is it a language, or a term shared by search, cards and the guide?**
   → **Languages & Terms.**
6. **Is it a named way one kind looks** (edit once, all change)?
   → **The tab of its domain, at the wall or higher** (E1):
   - a marker → Global Scene › Markers;
   - a card part → Detail Card › Blocks or › Motion and edges;
   - On tap → App › Screens › On tap;
   - a media kind → Library › Media looks;
   - the theme and the UI components → App › Design system.
7. **Is it a ready-made arrangement, copied when applied?**
   → **Detail Card › Templates** (E2).
8. **Is it a file, or a file plus its own content and configuration?**
   → **its home**: the place it was made for (Places › the place › Media), a route (Experiences › the route), the Guide, or App (several walls). The Library lists it.
9. **Does it have a position on the wall?**
   → **Places** (E5).
10. **Otherwise: list its users, and take the lowest common owner** (§1.1). Then the tab:

| Lowest common owner | Home |
|---|---|
| one POI, zone or the wall | Places › that place, in the foldout of its surface |
| one route, game or moment | Experiences › it |
| the mascot, or a line no place or route owns | Guide |
| every marker of the wall (a system, a default, a table) | Global Scene |
| every card or page (chrome, sections, a block kind's defaults) | Detail Card |
| every wall, the screens around the wall, what plays at once | App |
| nobody: it is framework code | code (step 1) |

If two homes seem right, the thing has two users at different levels: take the higher one, or split it into a definition and an instance (§1.4). If none fits, the tree is missing a node: update this index first (§8).

### 3.1 · Worked examples

| # | Thing | Home |
|---|---|---|
| 1 | A new image of a POI | Places › the POI › Media (`<wall>/media/pois/<poi>/`, EFFECTS §7). A Media here cell on the card shows it. Library › All media lists it. |
| 2 | A new carousel kind | Code (a media component kind, e.g. `CarouselKind`, M:363). Its looks: Library › Media looks › In a card. |
| 3 | A new card layout | Three different things. How every card lays out its sections: Detail Card › Card › Look › Layout (`B:editor/card-tab.js:23`). A ready-made sequence of blocks: Detail Card › Templates › Card starters. A linked grid of rows inside one block: Detail Card › Blocks › Block layouts. |
| 4 | A new button style | App › Design system › UI components › Buttons (`W:32_design.js:326`; P3's `ButtonView` options). On tap's buttons use it. W's second button look in On tap (`W:24_tab_app.js:415-420`) is dropped. |
| 5 | The guide's new line | A tip or remark: Guide › The mascot speaks up › its item. A tour step: Places › the POI › Guide script. A route stop: Experiences › the route › the stop. Every language sits in the same field. A translator can also use the Texts check. |
| 6 | A new route | Experiences › Routes (`wall.json`; `app.json` only when it crosses walls, M:451) |
| 7 | A game's rule | A fixed rule: code. A mini-game inside a place's tour: Guide › Games on the tour. A standalone game: Experiences › Games. |
| 8 | A wall-wide night effect | The kind (Window light): code. Its look ("Warm dusk", M:347): Library › Media looks › On the wall. Its use with its cue: Places › the wall (or the zone over the windows) › On the wall. |
| 9 | A new UI word | Its UI element's foldout, Aa, every language (in the tab that defines the element). A new language: Languages & Terms › Languages. |
| 10 | The visitor's text size | The visitor (`P.profile.text`), always offered (`B:editor/app-tab.js:106-112`). The text steps: App › Design system › Type. |
| 11 | A 3D model's look for kids | Library › Media looks › In a card › "3D viewer · Kids" (M:343). An audience may pick it: App › Profiles (`B:editor/app-tab.js:75`). |
| 12 | A block type | Code (U `BlockKindDefinition`). Its defaults and declared properties: Detail Card › Blocks. Its uses: Places › the POI › Card, Experiences › a page. |
| 13 | Today's map | The kind: code (`TodaysMapKind`, M:393). Its looks: Library › Media looks › On the wall. The one use: Places › the wall › On the wall, cue **Button** (§8.2). Its menu entry: App › Screens › Explore menu. |
| 14 | A marker shape | The shape types: code. Drawing one: Places › the POI › Position and shape. Its look: Global Scene › Markers. The default per level: Global Scene › Hierarchy Levels. |
| 15 | A cue | Code (the fixed `EffectCue` list, M:431). Picked on a Media here row ("When"). |
| 16 | The Castelo's "The Story" text in Portuguese | Places › the Castelo › Card › The Story block, its PT field. The same value shows in the Texts check. |
| 17 | The Paço 3D model's animations | Places › the Paço › Media › "Paço · 3D viewer" (D9). The card block, the button on tap and the wall point at it. |
| 18 | Which media is AI-made and not yet approved? | Library › All media, chips "AI-made" + "In review". Approve in bulk there, or open each in its home. |
| 19 | One block hides the breadcrumb of its page | Places › the POI › Card › the block, its declared Page chrome switch ("Overridden · Reset"; Unity's Component Overrides). |
| 20 | One POI wants a bigger, gold marker | Not an override: "Save as a new look…" makes "Point · Gold large" in Global Scene › Markers, and the POI picks it (E1, D17). |

---

## 4 · The index (the target tree, in detail)

Each table is one tab. Columns: what the node **owns** (its home); what it **never owns**, and the node that does; its **data**; its **Unity** counterpart; where it comes **from**.

### 4.1 · App

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 1.1 Profiles [R] | the audiences and each one's named picks (look, roundness, density, ornaments, the mascot's liveliness, guidance preset, any domain's look by name), shown as "What this audience changes" (V8); the times; Who's exploring (its words on it) | a look's values (→ the look's domain tab); the visitor's pick (→ `P`) | `D.app.audiences`, `D.app.times`, `D.app.onboarding` (`B:core/profile.js:23-30`) | `config.json` app settings (new) | B `ap:prof` (`B:editor/app-tab.js:81`), W `app_prof` (`W:24_tab_app.js:468`) |
| 1.2 Design system [D] | the theme's tokens per look and mode (colour, type, spacing and shape, depth and motion, Under Reduce Motion); each UI component (buttons, icons, panels, controls, lists, navigation, sheets) as one foldout: its options, its **declared properties**, its words (Aa), its demo; Free colours (LAB ONLY) | a media kind's look (→ Library › Media looks); card chrome (→ Detail Card › Card Controls) | `D.theme` (`B:core/theme.js:18`), `D.wall.theme` (`:295`), `D.app.motion` (`B:services/motion.js:14`) | ThemeAsset, `Theme.default.uss`, `CardTokens.uss`, `Runtime/UI/Components/` | B `ap:look`, `ap:depth`, `ap:free` (`B:editor/app-tab.js:82-88`); W `app_ds` (`W:32_design.js:300-345`) |
| 1.3 Screens [I] | Start; Onboarding; Main AR screen (action bar, search, category filter, where am I, help, wall labels, pointing); **On tap** (the default layout pick, the base button order and Auto rule, Coming soon, when the phone moves, and **its looks** [D]: layouts, tags, button groups); Explore menu (entries); Settings and You; Capture and share (planned). Every screen element with its Aa. | the content an entry opens (→ Experiences, Places); a place's buttons (→ Places › POI › Buttons on tap) | `D.app.settings` (`B:core/state.js:32`), `D.app.main`, `.explore`, `.tap` (W); On-tap looks in the look registry (proposed) | UI Toolkit screens (new); `EffectDefinition` | W `app_start`…`app_set` (`W:24_tab_app.js:470-500`, On-tap styles `:482-484`); B `ap:set` (`B:editor/app-tab.js:87`) |
| 1.4 Sound and haptics [D] | haptics, strength, sounds, volume, the moments table | the guide's music (→ Guide › 2) | `D.card.fb` (`B:phone/feedback.js:2`), to move to `D.app.feedback` (guess) | AudioSource one-shots; native haptics | B `s4h` (`B:editor/card-tab.js:116`) |
| 1.5 Policy [R] | showcase moments at once, loops in view, device tier, battery saver, "lower the phone", freeze frame; the visitor gate (read only); packs and the pack meter (P5.3) | a wall's budget value (→ Places › the wall); a kind's cost (→ code) | `D.app.policy` (proposed; M:233) | `EffectDirector`, `EffectGateRule` | M (M:921-945), new |
| 1.6 On every wall [I] | App-level Media here; App-level routes (links); **App media**: the home of media shared by several walls (EFFECTS §8.18) | wall-level media (→ Places › the wall › Media) | `app.json` (M:398) | `EffectUse` at App scope | M (M:942-944) |

### 4.2 · Global Scene [D]

The wall's marker system: what every marker shares. A POI only picks (Places).

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 2.1 Categories | the category table: label (every language, in its row), colour, icon | a POI's category pick (→ Places › POI › Identity) | `category_styles` (`WallConfigData.cs:93`; `label_by_language` `:392`) | `DefaultCategoryStyles` | W `cats` (`W:21_tab_global.js:10`) |
| 2.2 Hierarchy Levels | each level: its layers (point, region, tag, model) and its look picks (marker, region, On-tap layout) | the looks (→ 2.4; On tap → App › Screens) | `hierarchy_levels` (`WallConfigData.cs:105`) | Hierarchy Levels (`U:GlobalScene/…GlobalScene.cs:36`) | W `levels` (`W:21_tab_global.js:26`), U |
| 2.3 Labels, Text & Fonts | the marker labels' typography | a label's words (→ the POI's name, Places › POI › Identity) | `label_*` fields (`WallConfigData.cs:55-66`) | `LabelsAndFonts.cs` | U, B locked (`B:editor/global-tab.js:8`) |
| 2.4 Markers | **the marker looks** (point, region, badge, outline, marker effects: each named, based on a framework look §8.9, "Used by N · N overrides"), with their declared properties; the wall's default picks and per-category tables | a POI's pick (→ Places › POI › Marker look); a level's pick (→ 2.2) | marker fields (`WallConfigData.cs:16-48`), `effect_defaults` (`:114`), `badge_categories`, `outline_levels` (`:97-101`); the look registry (proposed) | `MarkerDesign.cs`, `Effects.cs`: already here, **nothing moves** | U, B locked; W point and region styles (`W:21_tab_global.js:17-23`) |
| 2.5 Orientation · LOD · Zoom · Displacement | how markers face, thin out, zoom and make room | a single POI's value (picks only) | `WallConfigData` (`:118-129`) | `Orientation.cs`, `LodZoom.cs`, `Displacement.cs` | U, B locked |
| 2.6 Select, Filter & Search | selection, filters, results, keyword fields; the Search box and Filters button components with their Aa (`B:editor/texts.js:11`, `g:10s`, `g:10f`) | synonyms (→ Languages & Terms › Terms) | `select_filter_search`, `search_fields` (`WallConfigData.cs:133-141`) | `SearchFilter.cs` | U, B |
| 2.7 Test & validate | the measured alignment error (developer); the domain tests | — | `D.test` (W) | each section's Test | W `rs_test` (`W:21_tab_global.js:39`) |

### 4.3 · Places [I] (was Specific Marker)

A tree: the wall, then its zones (shapes with no card), then its POIs (each opens a card). Picking a node shows its foldouts.
- Every Media here is edited here, on its target (EFFECTS §5.9, §7).
- Every media item made for a place is edited here too, in that place's **Media**.

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 3.1 The wall | name; Immersal map id; reference photo; planes and their photo poses (§8.5); Georeference; Budget (value + meter); **Media** (home `media/_wall/`: files and components made for the whole wall, and the wall's own stock, was "Media folder" and "Own stock media"); **On the wall** Media here; **Everything on this wall** (V4) | the budget rules (→ App › Policy); the marker system (→ Global Scene) | `D.wall` (`WallConfigData`, `immersal_map_id` `WallConfigData.cs:12`); M `walls[]` (M:237-255) | `WallConfigData`, `ImmersalWallTracker`; `media_resources_path`, `default_media_library_resources_path` (`CardConfigData.cs:24-28`) | M (M:764-779), W `wall`, `georef` (`W:21_tab_global.js:5-9`), B `s1m` (`B:editor/texts.js:51-53`) |
| 3.2 A zone | name, shape (area, line, point); **Media** (home `media/zones/<zone>/`); **On the wall** Media here | a card (zones have none) | `D.wall.zones[]` (proposed; M:256) | `WallZone` | M, new |
| 3.3.1 POI · Identity | name and summary (**every language**, DC34), category, level, keywords, Ready / Coming soon, status | the category table (→ Global Scene › Categories) | `pois[]` (`WallConfigData.cs:107`; `name` `:540`, `summary` `:560`) | Specific Marker › Search keywords (`SpecificMarker.cs:270`) | W `id_` (`W:23_tab_specific.js:16`), U |
| 3.3.2 Position and shape | position, region shapes, knots | the shape types (→ code) | `poi.position`, `poi.world.shapes` | Position (`SpecificMarker.cs:243`), `MarkerSceneEdit.cs` | W `pos_`, `shapes_` (`W:23_tab_specific.js:20-28`), U |
| 3.3.3 Marker look | picks only: point look, region look, On-tap layout (default: its level's); declared properties such as a custom symbol icon (`has_custom_symbol`, `WallConfigData.cs:605-608`) | values (→ Global Scene › Markers; E1, D17) | `poi.world.point_style`, `on_tap.tap_layout`; `badge_category`, `status_level_key` | Marker Style, Badge Style, Outline (`SpecificMarker.cs:251-264`) | W `rest_`, `tap_`, U |
| 3.3.4 **Media** (new) | the files and components made for this POI (home `media/pois/<poi>/`). Each file's record: type, source, licence, AI record, evidence and certainty, LODs, still fallback, label, review state, pack, versions (§8.15). Each component's kind, its files by reference, its own content and configuration (captions, labels, hotspots, image-tour stops, 3D animations, D9) with their words in every language. "Add" puts the file here. "Move up" (§1.5). | where it plays (→ 3.3.5-3.3.7, Experiences); the media looks (→ Library › Media looks) | `D.media[]` and `D.library.components[]`, each with a `home` (proposed) | Media Library (new); `*Kind` (M:361-394) | M Library (M:275-319), W `acts_` 3D model (`W:23_tab_specific.js:46-50`) |
| 3.3.5 On the wall | this POI's Media here on the wall | the media (→ 3.3.4) | `D.wall.mediaHere[]`, surface `wall` (proposed; M:396) | `EffectUse` | M (M:794-796), W `content_` (`W:23_tab_specific.js:30`) |
| 3.3.6 Buttons on tap | the quick buttons when the marker is tapped (Media here, surface `buttons`); Automatic or by hand (D10) | the button order and look (→ App › Screens › On tap, App › Design system) | surface `buttons` (M:410-412) | new | M (M:797-801), W `acts_` (`W:23_tab_specific.js:31`) |
| 3.3.7 Card | Sections on this card; Card starter (applies a template); the blocks in order with their picks and declared properties (variant, display, emphasis, Component Overrides); each block's content in every language and its Media here cells; the pages (Story, Gallery, Header / hero); the card's warnings | block kinds' defaults and looks (→ Detail Card › Blocks); templates (→ Detail Card › Templates) | `D.poi.card` (`B:core/content.js:3`), `D.poi.story` (`:13`), `D.poi.hero` (`B:card/hero.js:2`); U `pois[].card` (`WallConfigData.cs:612`), `BlockInstanceData` (`CardConfigData.cs:402-415`) | Card Content (`SpecificMarker.cs:273`), `CardStarter.cs`, `ComposedBlock.cs` | B `m0`, `mcard`, `mpages` (`B:editor/marker-tab.js:35-47`), U |
| 3.3.8 Guide script | the place's tour: steps, words, Tell me more, the step's time; **Questions** (the place's one question bank, read by the tour's quiz and by quiz rallies); the place's game words (guess, Don't say it!, Find it), jokes | the tour's rules (→ Guide › The tour); a game's settings (→ Guide › Games on the tour, Experiences › Games) | `D.tour.guideSteps` (`B:guide/tour.js:7`), `D.tour.tourQ`, `tourGuess`, `tourWord`, `tourFind`, `ptJokes` (`B:guidance/catalog.js:205-668`) | GuideTour (new) | B `m3` (`B:guide/tour.js:168`) |
| 3.3.9 Audiences | what each audience reads on this place; which blocks each audience sees | the audiences (→ App › Profiles) | `D.words.ov` (`B:audiences/audiences.js:16`), `D.app.audiences[a].hidden` | new | B `m4` (`B:audiences/audiences.js:80`) |
| 3.3.10 Lenses | this place's topic tags on blocks, rows and steps | the topics list (→ Detail Card › See it as) | `D.wall.tags` (`B:audiences/lenses.js:6`) | new | B `m5` (`B:audiences/lenses.js:52`) |

### 4.4 · Detail Card [D]

The design every card and page follows (accepted, D2). No place's content lives here. Experience pages use the same block kinds and templates.

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 4.0 Preview & Test | the demo card, the reference marker, Focus on what I edit, Show each row's demo (LAB ONLY) | anything the visitor sees | `LAB.test`, `LAB.rowDemo` | none | B `s0` (`B:editor/card-tab.js:14`, `B:editor/demo.js:62`) |
| 4.1 Card | Sheet, Look (layout, top band), Sound, Next card peek, Mini player; each with its Aa | the media folders (→ Places › the wall › Media); haptics (→ App › Sound and haptics) | `D.card.cardCfg` (`B:card/sections.js:8`) | Card Container (`U:DetailCard/…DetailCard.cs:47`) | B `s1` (`B:editor/card-tab.js:19-26`), U |
| 4.2 Sections | all sections; each section (name in every language, icon, colour, start, shown, its block kinds) | a place's hidden sections (→ Places › POI › Card) | `D.card.secCfg`, `D.card.sections` (`B:card/sections.js:9-10`) | Sections (`DetailCard.cs:48`) | B `s2` (`B:editor/card-tab.js:28-46`), U |
| 4.3 Blocks | each block kind: enabled, default look, its options and **declared properties**, its default words (Aa), its preview, its full page; **its elements' looks** (element styles, with their Aa and demo); **block layouts** (B's patterns, linked, D4) | a place's blocks (→ Places); media looks (→ Library › Media looks) | `D.card.blockDefs` (`B:card/blocks.js:20`), `D.blocks.styles` (`B:core/state.js:70`), `D.blocks.patterns` (`:96`); U `kinds` (`CardConfigData.cs:34`) | Block Library (`DetailCard.cs:51`, `:205-224`) | B `s3e`, `s3p`, `s3b` (`B:editor/card-tab.js:47-59`, `:102-108`), U |
| 4.4 Motion and edges | the named motions, interactions, and edges and dividers of card parts | haptics (→ App › Sound and haptics) | `D.blocks.motions`, `.inter`, `.effects` (`B:core/state.js:34-61`) | new (looks) | B `s4m`, `s4i`, `s4f` (`B:editor/card-tab.js:61-62`) |
| 4.5 Templates | Card starters; Block templates; Page templates for experience pages (new) | linked layouts (→ 4.3 Block layouts) | `card_settings.block_templates` (`BlockTemplateData`, `CardConfigData.cs:128`); starters in code | `BlockTemplates.cs`, `CardStarters.cs` | U; B starters (`B:editor/marker-tab.js:51`), "Save as template…" (`:78`) |
| 4.6 Card Controls | each control as one foldout with its options, declared properties, words (Aa) and demo: Navigation Bar, Section pager, Open Row, Back, Breadcrumb, Previous / Next, Top Bar, Page Chrome, Locate Button, Sticky Action, Glossary popup, Term page, Contents sheet (planned), Placed model chip; Hints (V6); Loading and states | Settings (→ App › Screens); the picture viewer's and video player's look values (→ Library › Media looks, DC19) | `D.card.ctl` (`B:card/sections.js:17`), `D.card.states` (`B:card/states.js:2`); U `navigation`, `CardComponentSettings` (`CardConfigData.cs:140-149`), `strings` (`:37`) | Navigation, Locate Button, Card Components (`DetailCard.cs:49-52`); **Card Texts dissolves** into each control's Aa (DC31) | B `s5` (`B:editor/texts.js:3-11`, `B:card/hints.js:63`, `B:card/states.js:43`), U |
| 4.7 See it as | lenses on / off, the minimum tags, the wall's topics | a place's tags (→ Places › POI › Lenses) | `D.card.lensCfg`, `D.wall.lenses` (`B:audiences/lenses.js:2-5`) | new | B `s8` (`B:audiences/audiences.js:66`) |

### 4.5 · Library

The wall's media domain: one view across every home, plus the homes no place owns. Per wall for now (EFFECTS §7). Its role is D14.

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 5.1 All media [V] | nothing of its own. It lists every file and component from every home (Wall, Zones, POIs, Routes, Guide, App, Framework stock). Group by home (default) or by what it does (components: Look, Compare, Explore, Watch and listen, Change the wall, Overlay). Chips: type, review state, Unused, Outside its home, AI-made, licence. Search. Bulk: review state, licence. Each row: "Used in N places", "Edit in its home ›". "Add" first asks for the home. | the records (→ their home's Media) | computed from `D.media[]`, `D.library.components[]` | Media Library window (new) | M (M:851-873) |
| 5.2 Media looks [D] | named looks of each media kind, In a card and On the wall: shown controls, declared properties, defaults, based on a framework look (§8.9), "Used by N · N overrides"; wall effects' looks ("Warm dusk"); the picture viewer's and video player's options | content (→ the home's Media); marker, card-part and On-tap looks (→ their domain tabs) | the look registry, media kinds (proposed; M:335-358); B's media element styles move here (DC5) | `EffectDefinition`, `EffectLibrary` | M presets (M:881-888), W model styles (`W:21_tab_global.js:17-23`) |
| 5.3 Framework stock | the framework's stock media, read only (azulejo pictures, a plain panel, a map plan, a chime, an ambient sound, a tiled 360 room, `B:editor/texts.js:53`) | the wall's own stock (→ Places › the wall › Media) | `CardMediaLibrary` | `CardDefaultMedia.cs` folds in | B `s6m`, U Default Media (`DetailCard.cs:55`) |
| 5.4 Wall Kits | named sets of looks and components copied onto a wall, "Compare with the kit" | — | (after P6) | `WallKit` | EFFECTS §5.7 |
| help | the Kinds and cues reference: each kind's controls, declared properties, presentations, cost, tier, Calm and Reduced forms, default cue; each cue's meaning | nothing editable | code | the kind registries | M (M:889-899) |

### 4.6 · Experiences [I]

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 6.1 Routes | name, type (itinerary, circuit), theme, minutes; stops (target place, guide line in every language, page of blocks); **Media** (home `media/routes/<route>/`, §8.14) | the media on the wall that a stop fires (→ Places, cue Route stop) | `D.wall.routes[]` (proposed; M:443-456) | new | M (M:903-915), W `tours` (`W:26_tab_experiences.js:5`) |
| 6.2 Games | hunts (targets, found by, reward), quiz rallies (which places, scoring), each with its page; a rally's questions shown read only from each place's bank (V7) | the questions (→ Places › POI › Guide script › Questions); hunt zones (→ Places › the zone, E5); the tour's mini-games (→ Guide) | `D.wall.games[]` (proposed; M:457-462) | new | M, W `games` (`W:26_tab_experiences.js:12`) |
| 6.3 Moments | wall-wide timelines the visitor starts: an order of existing Media here, by reference (D11) | a single toggle (→ Places › the wall › On the wall, cue Button) | `D.wall.moments[]` (proposed) | Timeline (guess) | W `moments` (`W:26_tab_experiences.js:9`) |

### 4.7 · Guide [D]

B's six sections (`B:editor/guide-tab.js:16-21`); their details are in `PROTOTYPE_STRUCTURE.md`. Each guidance item carries its own words (B's owners `gd:i:*`, `B:core/words.js:413-414`).

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 7.1 The mascot | who, look (model tools LAB ONLY), voice and guide (sets, coverage, speed; the recordings are media with the Guide as home), speech on screen, manner, the mascot's moments | which voice choices the visitor sees (→ App › Screens › Settings and You) | `D.guide`, `D.guide.voice` (`B:core/state.js:12-21`) | `GuideConfig`, `GuideVoiceSettings` | B `s7mascot`, `s7vg` |
| 7.2 The tour | fixed rules, tour from the card, Tell me more, **music** (its tracks: media with the Guide as home, DC22), captions, focus, invite to try, guide panel, ways in, the end | a place's script (→ Places › POI › Guide script) | `D.guide.*`, `D.tour.tours` | GuideConfig | B `gt1` |
| 7.3 Games on the tour | the tour's mini-games: on, rhythm, who plays, their rules | their per-place words and questions (→ Places › POI › Guide script); standalone games (→ Experiences › Games) | `D.guidance` group `ontour` | new | B `gd:g:ontour` |
| 7.4 The mascot speaks up | tips, remarks, play, walkthroughs, first pages, each with its words; limits and presets | the card's hints (Detail Card › Card Controls shows a view, V6) | `D.guidance` (`B:guidance/catalog.js:21`) | `GuidanceCatalog` asset | B `gt4` |
| 7.5 Ask the mascot | what the visitor sees, what it knows, the engine | — | `D.agent` (`B:agent/agent.js:2`) | GuideConfig (Ask) | B `gt3` |
| 7.6 Preview & Test | Start the app, Today is, the visitor, Simulate a visit, the voice test (LAB ONLY) | — | `LAB`, `ui` | none | B `gt0` |
| read only (V5) | Lines that play media (Media here with cue Guide line) | editing them (→ Places, on the target) | computed | — | M (M:817-822) |

### 4.8 · Languages & Terms

The wall's languages and shared words. **No word's home is here** except a term's own words and definitions.

| Node | Owns | Never owns (→ owner) | Data | Unity | From |
|---|---|---|---|---|---|
| 8.1 Languages [D] | the wall's languages, locales, Ready for visitors (words, voices, grammar pack: `B:editor/words-tab.js:70-75`), fallback, Opens in | the visitor's language (→ `P.profile.lang`) | `D.wall.langs` (`B:services/language.js:22`) | `LanguageService`, `CardLanguageRule`; Unity's languages row moves here from Card Container (`DetailCard.cs:68`, `card_settings.languages` `CardConfigData.cs:21`; DC32) | B `w1` (`B:editor/words-tab.js:43`) |
| 8.2 Terms [D] | one list: the glossary and the search's synonyms; each term's words, definition in every language, its small page; "Used by" | — | `D.wall.terms` (`B:card/terms.js:3`); U `card_settings.glossary` (`CardConfigData.cs:40`) + `synonym_groups` (`WallConfigData.cs:142`) | `CardGlossary.cs` | B `w2` (`B:editor/words-tab.js:54`), U |
| 8.3 Texts check [V] | nothing of its own. Every word of the wall (interface and content) in one table, each with "Lives in" and Go to; filters (Missing a language, Interface, Content, New, Retired, App texts); edits the same stored value (D16); ↺ back to the framework's wording; export / import (CSV, XLIFF) | a word's home (→ its element's Aa or its content field: adding, deleting and moving a word happen there) | computed (`B:editor/words-tab.js:4-16`), over `D.words.tx` (`B:core/words.js:416`) and every content field | `CardStrings.asset`, `card_settings.strings` (`CardConfigData.cs:37`), every `LocalizedEntry` field | B `w3` (`B:editor/words-tab.js:55-60`), U Card Texts (as a view) |

---

## 5 · The inventory map (every existing foldout, mapped)

Targets use version 1's node numbers (§4).

### 5.1 · B (the home Lab)

Tab order today: Global Scene, Specific Marker, Detail Card (`B:page/page.html:25-27`), then Guide (`B:editor/guide-tab.js:62-63`), App (`B:editor/app-tab.js:22-23`), and Languages & Terms last (`B:editor/words-tab.js:91`).

**Global Scene** (`B:editor/global-tab.js:2-11`)

| Today | Target | Flag |
|---|---|---|
| Labels, Text & Fonts (locked) | 2.3 | |
| Marker; Badge; Outline; Effects (locked) | 2.4 Markers (looks and defaults stay together) | ⚡ DC28 ("Effects") |
| Orientation; LOD; Zoom; Displacement (locked) | 2.5 | |
| Hierarchy Levels (locked) | 2.2 | |
| Select, Filter & Search (Synonym Groups link to Terms) | 2.6; synonyms 8.2 | |
| 11 · Onboarding hints › Wall hint (a link to the guide) | 7.4 | a link row, fine |

**Specific Marker** (`B:editor/marker-tab.js:33-49`)

| Today | Target | Flag |
|---|---|---|
| Marker (select) | the Places tree | |
| Position & Visual, Labels (locked, `:33`) | 3.3.2, 3.3.3 | |
| 0 · Sections on this card (`:35`) | 3.3.7 | |
| 1 · The card: Card starter (`:61`), blocks, warnings (`:54-58`), per-block picks (`:66-75`) | 3.3.7; starters' definitions 4.5 | a block's "Look" pick is a pick; its values → 4.3 |
| 2 · Pages: Story, Gallery, Header (`:88`) | 3.3.7 | the pages pick files from `ASSETS` (`:89-91`) → `media:<id>`, home 3.3.4 |
| "Save as template…", "Save these rows as a pattern…" (`:78`) | 4.5 and 4.3 Block layouts | ⚡ DC7 |
| 3 · Guide script (`B:guide/tour.js:168`, joined by `autotour.js:536`, `tell-more.js:96`, `guidance/editor.js:848,1278`) | 3.3.8 | |
| 4 · Audiences (`B:audiences/audiences.js:80`) | 3.3.9 | |
| 5 · Lenses (`B:audiences/lenses.js:52`) | 3.3.10 | |

**Detail Card** (`B:editor/card-tab.js:7-82`, joiners `:100-120`)

| Today | Target | Flag |
|---|---|---|
| Open to level, Find, category chips (`:11-12`) | Editor tools (every tab) | |
| 0 · Preview & Test (`:14`; `B:editor/demo.js:62`) | 4.0 | |
| 1 · Card › Sheet, Look, Sound (`:19-26`); Next card peek, Mini player | 4.1 | |
| 1 · Card › Media: Media folder, Own stock media (`B:editor/texts.js:51-53`) | 3.1 the wall › Media | ✱ DC10, settled |
| 2 · Sections (`:28-46`) | 4.2 | |
| 3 · Blocks & Components › Elements (`:49`) | 4.3 (element styles); media element styles → 5.2 | ⚡ DC1, DC5 |
| 3 › Patterns (`:50`) | 4.3 Block layouts (D4) | ⚡ DC7 |
| 3 › Blocks (`:51-59`, `:102-108`; `B:card/blocks.js:83-87`) | 4.3 | |
| 4 · Motion & Effects › Motion, Interaction, Effects (`:61-62`) | 4.4 | ⚡ DC28 ("Effects") |
| 4 › Feedback (`:116`) | 1.4 | ✱ DC12, settled |
| 5 · Card Controls (`:65-75`, `:120`) | 4.6 | |
| 5 › Picture viewer, Video player, Placed model chip (`B:card/controls.js:93-95`) | their words and switches: 4.6; the viewer's and player's look values: 5.2; the chip: 4.6 | ⚡ DC19 |
| 5 › Settings panel (`B:editor/texts.js:6`) | 1.3 Settings and You | ✱ DC11, settled |
| 5 › Contents sheet (planned), Hints (a view), Loading & states | 4.6 | Hints: V6 |
| 6 · Shared Content › Card Texts, Glossary (`:77-80`) | each word on its component's Aa; the list → 8.3 (a view); Glossary → 8.2 | ✱ DC9, settled |
| 6 › Default Media (`:79`) | 5.3 | ✱ DC10, settled |
| 6 · See it as (`B:audiences/audiences.js:66`) | 4.7 | today there are two sections numbered "6" |
| 7 · Guide (`B:guide/tour.js:163`) | 7.x | ⚡ DC27 (code home) |
| json "config.json · card_settings" (`:81`) | each tab keeps the json of what it stores | |

**Guide** (`B:editor/guide-tab.js:16-21`): 1-6 map one to one onto 7.1-7.6. Music (`B:guide/tour.js:151-158`) → 7.2; its tracks get the Guide as home (DC22).

**App** (`B:editor/app-tab.js:76-88`)

| Today | Target | Flag |
|---|---|---|
| Profiles › Audience, Time, Who's exploring, Audience in Settings | 1.1 | |
| Look and mode; Depth and motion | 1.2 | edits `D.wall.theme` (DC30) |
| Settings (`ap:set`) | 1.3 Settings and You | |
| Free colours (LAB ONLY) | 1.2 | |

**Languages & Terms** (`B:editor/words-tab.js:43-60`):
- 1 Languages → 8.1;
- 2 Terms → 8.2;
- 3 Texts check → 8.3. It is already a view that edits the same value (`:36`, `:56`).

### 5.2 · W (the frozen World Editor Lab)

Tabs: Global, Specific, Experiences, App, Decisions (`W:28_editor_shell.js:12`).

| W today | Target | Flag |
|---|---|---|
| App › 0 Profiles (`W:24_tab_app.js:468`) | 1.1 | settled: B's profile model |
| App › 1 Design system (`W:32_design.js:300-345`) | 1.2 | ⚡ its "Panels" are surfaces (DC3) |
| App › 2 Start, 3 Onboarding, 4 Main AR screen (`W:24_tab_app.js:470-479`) | 1.3 | |
| App › 5 On tap › Base elements (`:481`, `:403-421`) | 1.3 On tap (order, Auto) | ✱ DC18 |
| App › 5 › Tag components, Action components, On-tap styles (`:482-484`) | 1.3 On tap › its looks | ⚡ DC2; D3 |
| App › 5 › Coming soon; When the phone moves (`:485-489`) | 1.3 On tap | |
| App › 6 Explore menu (`:490-492`) | 1.3 Explore menu (entries only) | settled (DC14) |
| App › 7 Settings and You (`:493-500`) | 1.3 | settled |
| Global › 1 Wall, Geo-reference (`W:21_tab_global.js:5-9`) | 3.1 | DC17, settled |
| Global › 1 Categories (`:10`) | 2.1 | |
| Global › 2 Looks: Point, Region styles (`:17-23`) | 2.4 | data: call 18; Editor home: D3 |
| Global › 2 Looks: Tag styles; Model styles | 1.3 On tap › its looks; 5.2 (guess: a 3D model's look on the wall) | D3 |
| Global › 3 Hierarchy Levels (`:26`) | 2.2 | |
| Global › 4 Wall Life (`:30`), Ambient sound (`:32`) | 3.1 / 3.2 On the wall; kinds → code | ⚡ DC29 (kinds), DC23 (K6) |
| Global › 5 Orientation, LOD, Zoom, Displacement, Search (`:35`); Wayfinding (`:36`) | 2.5, 2.6; wayfinding → 1.3 Main AR › Pointing | |
| Global › 6 Test, config.json (`:39-42`) | 2.7 | |
| Specific › 1 Identity (`W:23_tab_specific.js:16`) | 3.3.1 | |
| Specific › 2 Position (`:20`) | 3.3.2 | |
| Specific › 3 Presentation › At rest, Shapes (`:22-28`) | 3.3.3, 3.3.2 | |
| Specific › 3 › On tap (`:29`, per-POI overrides) | 3.3.3 (a layout pick) | settled (DC21; D17 confirms) |
| Specific › 3 › Alive · Wall Life rows (`:30`) | 3.3.5 | |
| Specific › 4 Content for actions: 3D model, 360, Today on the map, Then & now, Quiz (`:31`, `:46-56`) | components → 3.3.4 (D9); buttons → 3.3.6; quiz → 3.3.8 Questions | DC8, DC15 settled |
| Specific › 5 Card (locked, `:32`) | 3.3.7 | |
| Experiences › Tours & routes (`W:26_tab_experiences.js:5`) | 6.1 | ⚡ DC13 ("tour") |
| Experiences › Moments on the wall (`:9`) | 6.3 | D11 |
| Experiences › Games (`:12`) | 6.2 | |
| Experiences › Wall layers (planned, `:16`) | 3.1 On the wall (cue Button) + 1.3 Explore entry | |
| Experiences › Capture & share (planned, `:17`) | 1.3 (planned) | |
| Decisions (`W:27_tab_decisions.js`) | dropped | settled: call 14 |

### 5.3 · U (Unity's POI Editor)

Three tabs: Global Scene, Specific Marker, Detail Card (`U:POIEditorToolWindow.cs:18-23`, buttons at `:371-380`).

| Unity today | Target | Flag |
|---|---|---|
| Global Scene › Labels, Text & Fonts; Marker; Orientation; Badge; Outline; Effects; Hierarchy Levels; LOD; Zoom; Displacement; Select, Filter & Search (`U:GlobalScene/…GlobalScene.cs:12-52`) | 2.2-2.6; the marker looks stay in 2.4 | nothing moves under D3 A |
| Specific Marker › Position; Marker Style; Badge Style; Outline; Search keywords; Card Content (`U:SpecificMarker/…SpecificMarker.cs:243-273`) | 3.3.2; 3.3.3; 3.3.3; 3.3.3; 3.3.1; 3.3.7 | Marker / Badge style values per POI → picks |
| Specific Marker › Card Starter (`CardStarters.cs`), composed block (`ComposedBlock.cs`) | 4.5 (definitions), 3.3.7 (apply) | |
| Detail Card › Card Container (`U:DetailCard/…DetailCard.cs:47`), with its Languages row (`:68`) | 4.1; Languages → 8.1 | ⚡ DC32 |
| Detail Card › Sections; Navigation; Locate Button (`:48-50`) | 4.2; 4.6; 4.6 | |
| Detail Card › Block Library (`:51`, `:205-224`); Templates (`BlockTemplates.cs`) | 4.3; 4.5 | |
| Detail Card › Card Components (Open Row, Page Chrome; `CardComponents.cs:1-5`) | 4.6 | ⚡ DC2 (word); DC33 (Component Overrides) |
| Detail Card › Card Texts (`:53`) | each word on its component's Aa; the list → 8.3 | ✱ DC31 |
| Detail Card › Glossary (`:54`) | 8.2 | ✱ DC9, settled |
| Detail Card › Default Media (`:55`) | 5.3 | ✱ DC10, settled |

### 5.4 · M (the organisation mock)

Tabs: Card, Guide, Marker, Languages & Terms, Global, App, Library, Experiences (M:947).

| Mock today | Target | Flag |
|---|---|---|
| Card › Card of (POI) + Panels of this card (M:810-816) | 3.3.7 | ✱ DC4, settled (D2) |
| Guide › Lines that play media; Route stop lines (M:817-822) | 7 (V5); 6.1 | |
| Marker › Places tree, inspector, On the wall, Buttons on tap, Georeference, Everything on this wall (M:764-803) | 3.1-3.3 | |
| Languages & Terms (M:823-826) | 8: words edited in place; 8.3 is the view | settled by the rule |
| Global › "keeps only the app-wide look" (M:827-829) | 2 keeps the marker system; the app's look is 1.2 | settled (was D8) |
| App › Policy, budget, visitor gate, On every wall, App Library, App-level routes (M:921-945) | 1.5, 3.1 (budget value), 1.6 | DC17, settled |
| Library › 1 Elements (M:851-867) | each home's Media (3.1, 3.2, 3.3.4, 6.1, Guide) + 5.1 (view) | ⚡ DC1 (word); D14 |
| Library › 2 Components (M:868-873) | the same | grouping settled (was D6) |
| Library › 3 Panels (M:874-880) | dropped | settled (D2) |
| Library › Presets (looks) (M:881-888) | each domain's looks (D3) | |
| Library › Kinds reference, Cues (M:889-899) | help | settled (was D5) |
| Experiences › Routes, Games (M:903-919) | 6.1, 6.2 | |

### 5.5 · Duplicates and conflicts, re-checked

| # | Kind | What | Where (cited) | Version 1 |
|---|---|---|---|---|
| DC1 | ⚡ word | "Element" = a UI atom and a media file | `B:core/catalogues.js:3`, U `ElementRegistry.cs`; M:275 | Open: D1 ("Media file") |
| DC2 | ⚡ word | "Component" names five things | M:296; plan §2; `W:32_design.js:326-335`; `W:24_tab_app.js:482-483`; `U:DetailCard/…CardComponents.cs:3`; `B:editor/components.js:114` | Open: D1 |
| DC3 | ⚡ word | "Panel" = a card block, a UI surface, the guide panel | M:320; `W:32_design.js:330`; `B:editor/texts.js:3` (`s7dock`) | Open: D1 |
| DC4 | ✱ | A POI's card blocks edited in three places | `B:editor/marker-tab.js:46`, U `SpecificMarker.cs:273`; M:814; M:874-880 | **Settled: D2 accepted (2026-11-17).** Places › POI › Card only. |
| DC5 | ⚡ | Media kinds defined three times | `B:core/catalogues.js:3-10`, `B:core/state.js:70`; `B:core/catalogues.js:50`; M:360-378 | Open: D13. B's media element styles become media looks (5.2). |
| DC6 | ✱ | Named looks in six homes | `B:core/state.js:33-96`; `W:21_tab_global.js:17-23`; `W:24_tab_app.js:482-484`; `WallConfigData.cs:248`; M:335 | Open: **D3, recommendation changed.** One look registry in data (call 18); each look edited in its domain's tab. No look has two homes. Version 0's single Library › Looks was itself a type bucket. |
| DC7 | ⚡ | Patterns linked, templates copied, both called templates | `B:editor/shell.js:74`, `B:editor/components.js:106`; `U:DetailCard/BlockTemplates.cs:3-5`; `B:editor/marker-tab.js:78` | Open: D4 |
| DC8 | ⚡ | The 3D configuration's home | MEDIA_MAP §0 decision 2 (call 14); EFFECTS §7 | **Settled: D9 accepted.** By the rule, the component's home is its place: Places › the Paço › Media. |
| DC9 | ✱ | Card words and glossary in Detail Card and in Languages & Terms | `B:editor/card-tab.js:77-80`, U `CardTexts.cs`, `CardGlossary.cs`; `B:editor/words-tab.js:54-60` | **Settled by the rule.** Each word on its component's Aa or content field, every language; 8.3 is the view; Glossary → 8.2. |
| DC10 | ✱ | Media homes in the card and in the Library | `B:editor/texts.js:51-53`; `B:editor/card-tab.js:79`, U `CardDefaultMedia.cs`; EFFECTS §7 | **Settled by the rule.** The wall's folder and own stock → Places › the wall › Media; the framework's stock → 5.3. |
| DC11 | ✱ | Two Settings | `B:editor/texts.js:6`; `B:editor/app-tab.js:87` | Settled: collision 1 (App › Screens › Settings and You) |
| DC12 | ✱ | Haptics and sounds under the card, but app-wide | `B:editor/card-tab.js:116` | Settled: collision 15 (App › Sound and haptics) |
| DC13 | ⚡ word | "Tour" = one place's tour, W's routes, the cue "Tour step" | `B:guide/tour.js:7`; `W:26_tab_experiences.js:5`; M:437 | Open: D1 |
| DC14 | ⚡ | Experiences folded into App › Explore (call 14) or a tab | plan; EFFECTS §7 | **Settled: D7 accepted** (the tab) |
| DC15 | ⚡ | Games in three places | `B:editor/guide-tab.js:18`; `B:guidance/catalog.js:605-668`; `W:26_tab_experiences.js:12`, `W:23_tab_specific.js:54`; M:457 | **Settled by the rule.** Tour mini-games → Guide › 3; standalone games → Experiences › 2; questions → the place's bank. |
| DC16 | ⚡ word | "Moments" names four things | `W:26_tab_experiences.js:9`; `W:23_tab_specific.js:48`; `B:editor/guide-tab.js:40` | Open: D1 |
| DC17 | ⚡ | The wall record split three ways | `W:21_tab_global.js:5-9`; M:770-775; M:931-935 | **Settled by the rule** (was D8): Places › the wall |
| DC18 | ✱ | Buttons on tap: app-wide Auto list and per-POI lists | `W:24_tab_app.js:403-412`; `W:23_tab_specific.js:31`; M:797-801 | Open: D10 |
| DC19 | ⚡ | The viewer's and player's options in Card Controls and in the media looks | `B:card/controls.js:93-94`; M:340 | **Settled by the rule.** Look values → 5.2 (media domain); the control's words and switches stay in 4.6. |
| DC20 | ✱ fine | Card Controls › Hints is a view of the guidance | `B:card/hints.js:63` | Fine: V6 |
| DC21 | ⚡ settled | W's per-POI On tap value overrides | `W:23_tab_specific.js:29` | Settled: a layout pick (plan §2); D17 keeps it so |
| DC22 | ⚡ | The guide's music tracks are files outside the media homes | `B:guide/tour.js:39`; EFFECTS §5.23 | **Settled by the rule.** They are media with the Guide as home (`media/guide/`, guess), listed in 5.1. |
| DC23 | ⚡ | Wall Life K6 "Screen guest" lives on the screen, not on one of the five surfaces | `W:01_data.js:41`; EFFECTS §7 | Open, not asked. A guess: a placement "screen edge" of On the wall, so it keeps the cue and the budget. |
| DC24 | ✱ fine | B's Global Scene shows locked copies of Unity's sections | `B:editor/global-tab.js:8-11` | Fine: they become the real 2.x rows in P4 |
| DC25 | ⚡ settled | "Lens" = W's category filter and B's See it as | SCREENS_MAP collision 16 | Settled: B keeps "lens" |
| DC26 | ⚡ | Code lists shown as Library content | M:847, M:889-899 | **Settled by the rule** (was D5): code has no Editor home; help where chosen |
| DC27 | ⚡ code | The Guide tab's foldouts are built inside the Detail Card's document | `B:editor/card-tab.js:5-7`, `B:guide/tour.js:163` | A ratchet: each moves to `edGuide.html` when touched (plan §2) |
| DC28 | ⚡ word | "Effects" = marker glow, card edges, wall effects | `U:GlobalScene/…GlobalScene.cs:32`; `B:editor/components.js:90`; EFFECTS §1 | Open: D1 |
| DC29 | ⚡ | Wall Life kinds overlap the mock's wall kinds; K3 and K4 have no mock kind | `W:01_data.js:31-41`; M:379-392 | Open, code: one list of wall kinds (guess) |
| DC30 | ⚡ scope | The App tab's look writes the wall's picks | `B:editor/app-tab.js:28-36, 82-85` | Keep until a second wall; then app-wide (guess, not blocking) |
| DC31 | ✱ **new** | Unity's Card Texts lists every card UI word in one foldout; B puts each on its component | `U:DetailCard/POIEditorToolWindow.CardTexts.cs:3-4`, `DetailCard.cs:53`; `B:editor/texts.js:2, 25-36` | **Settled by the rule** ("Texts on their UI element"). Each component's Aa; the list becomes the view 8.3. Storage unchanged (`card_settings.strings`, `CardConfigData.cs:37`). |
| DC32 | ⚡ **new** | Languages set in two places | Unity Card Container row (`DetailCard.cs:68`; `CardConfigData.cs:21`); B `D.wall.langs` (`B:services/language.js:22`) | **Settled by the rule:** 8.1 (the wall owns its languages) |
| DC33 | ⚡ **new** | Unity's Component Overrides let a block override a shared card component; the plan says no per-value override | `Runtime/Blocks/Elements/BlockSurfaces.cs:72`, `CardConfigData.cs:145-148`; `_4.2_Lab_Merge_Plan.md:59` | Fits D17 A: a declared switch and the block's own words |
| DC34 | ⚡ **new** | A POI's name and summary are one language; a category label has every language | `WallConfigData.cs:540, 560`; `B:core/content.js:33`; `WallConfigData.cs:392` | A field per language in Places › POI › Identity (guess that names need translating, e.g. "Paço da Ribeira" / "The Ribeira Palace") |

### 5.6 · Unity: what would change (nothing is built now)

| Area | Today | With version 1 |
|---|---|---|
| The window's tabs | Global Scene, Specific Marker, Detail Card (`U:POIEditorToolWindow.cs:371-380`) | the eight tabs (D7). Specific Marker → **Places**, with the wall and zone nodes and a **Media** foldout per place. |
| Global Scene | holds the marker looks (`MarkerDesign.cs`, `Effects.cs`) | **nothing moves** under D3 A. The looks gain "Used by N · N overrides" and "based on". |
| Detail Card › Card Texts | one list of every card word (`DetailCard.cs:53`) | removed. Each card component's foldout (Navigation, Locate Button, Card Components, the Block Library's kinds) gains an Aa row reading `card_settings.strings` by key. This needs a key → owner map. B has one (`TXOWN`, `B:core/words.js:417`). Unity's `CardStrings.Keys` has comments but no owner (`Runtime/Blocks/CardStrings.cs:14+`). The full list becomes a Texts check view. |
| Detail Card › Glossary, Default Media, the Languages row | `DetailCard.cs:54`, `:55`, `:68` | → Languages & Terms › Terms (merged with `synonym_groups`, `WallConfigData.cs:142`); → Library › Framework stock; → Languages & Terms › Languages |
| The word chain | wall → app → framework (`CardStrings.cs:4-10`) | **unchanged**; it is E4 already |
| Content words | stored in the block (`BlockFieldValue.text`, `CardConfigData.cs:422`) | **unchanged** |
| A POI's name and summary | single strings (`WallConfigData.cs:540, 560`) | localized lists, like `label_by_language` (DC34, guess) |
| Block instances | `variant`, `display`, `emphasis`, field values, Component Overrides (`CardConfigData.cs:402-415`; `BlockSurfaces.cs:72`) | **unchanged**: they are the declared properties of D17. Under D17 A, each kind would list its declared properties in one place (`BlockKindDefinition`), so the Editor can show "Overridden · Reset" and the Block Library can show "N overrides". |
| Media | one folder per wall (`media_resources_path`, `CardConfigData.cs:24`) | sub-folders per home (`_wall/`, `zones/<zone>/`, `pois/<poi>/`, `routes/<route>/`, `guide/`); each record and component has a `home` field. Storage guess: one `library.json` per wall, so Move up changes one field and one folder (E6). |
| AR placement | `ArPlacementRequest.BlockKey` | a component key (D9, proposed in version 0) |
| Data files | one `config.json` per wall, `CardStrings.asset` | **unchanged** (E6) |
| Editor code folders | `GlobalScene/`, `DetailCard/` and `SpecificMarker/` are domain folders. `LivePlayModeConfig/` holds one applier per domain. `Shared/` holds Global Scene's defaults (`DefaultCategoryStyles.cs`, `DefaultBadgeCategories.cs`, `DefaultOutlineLevels.cs`). | A guess, not for now: rename `SpecificMarker/` → `Places/`; move each applier and default into its domain folder when that domain is next touched (a ratchet, like DC27); add `Library/`, `Experiences/`, `Languages/` when they are built. |

---

## 6 · The decisions

Each open decision is written so the Architect can ask it as is.

### 6.0 · Accepted by the developer (2026-11-17)

- **D2 + D7:**
  - Detail Card holds the design and the Templates;
  - each POI's concrete card is filled in **Places** (Specific Marker renamed);
  - "Library › Panels" is dropped;
  - the tab order is App · Global Scene · Places · Detail Card · Library · Experiences · Guide · Languages & Terms.
- **D9:** a medium's configuration (a 3D model's animations, hotspots and so on) lives in its media component, not in the card block. The developer's reason: "as close to the client as possible, at the lowest point of the tree, domain-centric". By the ownership rule, the component's home is its place (Places › the place › Media).

### 6.1 · Settled by the ownership rule (this review, 2026-11-17)

| Was | Now settled as | By |
|---|---|---|
| D5 · Kinds reference and cues | Help where a choice is made ("Add…" menus, each look's "What this kind can do", the "When" picker), plus one read-only Reference page from the Library's help. No tab. | Code has no Editor home (§1.2) |
| D6 · How components are grouped | By home (the place it was made for), in that place's Media; Library › All media groups by home, with a switch to "what it does". | Lowest common owner (§1.2) |
| D8 · What Global Scene owns | The wall's marker system. The wall's record (Immersal map, photo, planes, georeference, budget value) → Places › the wall. | Lowest common owner + domain |
| D12 · A place's quiz questions | One bank per place, in Places › the POI › Guide script › Questions, read by the tour's quiz and by quiz rallies (V7). | Lowest common owner |
| Version 0's step "translations → Languages & Terms" | Every word is edited on its element or in its content field, in every language. The Texts check lists every word and is a view (V1). EFFECTS §8.10 ("every visitor-facing word is translated in Languages & Terms") still holds: every word appears there and can be translated there. It is no longer the only place. | §1.2; "Texts on their UI element" |
| Card Texts, Glossary, Default Media in Detail Card | DC9, DC10, DC31 | §5.5 |
| The guide's music, the wall's media folder | DC22, DC10 | §5.5 |

### 6.2 · Settled earlier (kept from version 0)

- Every Media here is edited on its target, plus read-only lists (EFFECTS §5.9, §7).
- Five surfaces, each with one edit place (EFFECTS §7).
- A block belongs to one page; reusing it means duplicating it (§8.11).
- One Settings (collision 1); sound and haptics are one app-wide service (collision 15).
- Define, assign, place (plan §2). D17 states how it meets overrides.
- W's region, point, On tap and Wall Life styles become looks in the one look registry (call 18, P4.0). Where each is edited: D3.
- The Decisions tab is dropped (call 14); the Card tab's Preview language row is removed (call 13).
- The App media home exists only with several walls (EFFECTS §5.3, §8.18).
- Looks are linked (EFFECTS §5.6); templates are copied (`BlockTemplates.cs:3-5`, `CardStarters.cs:3-5`).

### 6.3 · Still open → all accepted (2026-11-17)
**The developer accepted every recommendation below** (D3-A, D14-A, D15-A, D16-A, D17-A, plus D1, D4, D10, D11, D13); recorded as plan call 19.

#### D3 · Where each named look is edited (recommendation changed)
**The feature:**
- A look is a named way one kind looks and behaves: "Carousel · Swipe", "Paragraph · Drop cap", a marker's point style, an On-tap layout, "3D viewer · Kids".
- Editing a look changes every place that picks it.
- In the data, all looks are one registry (call 18). The question is only which Editor tab shows each look's edit form.

**Question:** where is each look edited?
- **A (Recommended):** in the tab of the domain that draws it:
  - marker looks in Global Scene › Markers;
  - card-part looks (element styles, block layouts, motions, interactions, edges) in Detail Card;
  - On-tap looks in App › Screens › On tap;
  - media looks in Library › Media looks;
  - the theme in App › Design system.

  Every look uses the same card (Used by N, based on, declared properties, Undo).

  **Why:** each look sits next to the defaults and picks of its own system. Unity's marker looks and B's card-part looks are already there, so the least moves. It is one pattern in four homes, and no look has two homes.

  **Note:** this changes where EFFECTS §5.8 ("one Library tab holds assets and presets") and the plan's P4.0 "Library tab's preset half" (`_4.2_Lab_Merge_Plan.md:80`) show marker and On-tap looks. Call 18's data model stays.
- **B:** version 0: every look in one Library › Looks list, grouped In a card / On the wall / On tap / Markers / Card parts. One list to learn, but it mixes five domains' looks in one folder, far from what picks them. Unity's Global Scene sections and B's card sections would both move.
- **C:** the Library holds media, wall-effect, marker and On-tap looks; Detail Card keeps the card parts' looks.

#### D14 · What the Library tab holds (new)
**The feature:**
- In version 0, the Library tab was where every media file and component was edited.
- By the ownership rule, a place's own media is edited in that place. Example: the Paço's 3D viewer, with its hotspots and animations, in Places › the Paço › Media.
- Some tasks still cover the whole wall: finding a file, checking licences and AI records, approving media before it ships, finding unused media.

**Question:** what does the Library tab hold?
- **A (Recommended):** a browser over the media of every home (search; filters for type, review state, Unused, Outside its home, AI-made, licence; bulk review), each row "Edit in its home ›". Plus what no place owns: media looks, the framework's stock, and Wall Kits later.

  **Why:** editing happens close to the place, and the wall-wide checks the media rules need (only approved media ships, §8.16) have one home.
- **B:** version 0: the Library is where every file and component is edited; places show references with "Edit in the Library ›".
- **C:** no Library tab: each place lists its media, Places gets a search box, and media looks go to Detail Card. **Cost:** no home for licence audits, unused media or the framework's stock.

#### D15 · When a second place uses a media item (new)
**The feature:** a 3D model made for the Paço is then shown on the Torre's card too. Its home (the Paço) no longer holds all its uses.

**Question:** what does the Editor do?
- **A (Recommended):** it **offers** the move:
  - an "Outside its home" badge in both places;
  - a notice in Library › All media;
  - "Move up to the wall" (or to the zone that holds both) in its home, as one click and one Undo step.

  Nothing moves by itself.

  **Why:** the item's id never changes, so nothing breaks. Moving a file on disk has costs (packs, Unity reimport), so the author chooses when.
- **B:** automatic: the second use moves it up at once.
- **C:** never: the home stays where the item was made (version 0 and the mock: "the home does not limit where it is used", EFFECTS §7).

#### D16 · Can the Texts check edit words? (new)
**The feature:**
- Every word is edited on its element or in its content field, with every language side by side. Example: the Castelo's "The Story" text in the Castelo's The Story block.
- Languages & Terms › Texts check lists every word of the wall in one table. It is for translating a whole wall and finding missing words.

**Question:** can the Texts check edit the words?
- **A (Recommended):** yes, the same stored value (no copy). Each row says where the word lives and has Go to. Export / import for a translator. Adding, deleting and moving words happen only at their home.

  **Why:** a translator works across a whole wall, and B already works this way (`B:editor/words-tab.js:36`).
- **B:** read only: it finds missing words and links to their homes; every edit happens in place.
- **C:** no Texts check: each language's "Ready for visitors" row counts the missing words (`B:editor/words-tab.js:70-75`).

#### D17 · What an instance may change of what it uses (new)
**The feature:**
- The Editor defines parts once: buttons and icons in App › Design system, block kinds and their elements in Detail Card, marker looks in Global Scene.
- A place or page then uses them.
- The developer suggests that an instance may override something.
- Today's rule (call 18, plan §2) allows only a pick, an intensity, a placement and a cue: "never per-value overrides".

**Question:** what may an instance change?
- **A (Recommended):** only the properties its definition **declares**, like Figma's component properties:
  - its content (text, a media or icon swap);
  - show / hide of a declared part;
  - a declared variant;
  - for a use: intensity, placement and cue.

  Any other change ("make this one gold") is done with "Save as a new look…", which makes a named variant where the look lives, and the instance picks it. Every override shows on the instance ("Overridden · Reset", with the plan's bold + blue bar + ↺), and the definition shows "N overrides".

  **Why:** it is what Unity already does (a block's variant, display, emphasis and Component Overrides, `CardConfigData.cs:402-415`, `BlockSurfaces.cs:72`) and what B's linked block layouts do (a place fills only the slots, `B:editor/components.js:106`). Call 18's rule still holds, because a declared property is a pick, not a free value.
- **B:** no overrides at all beyond the pick, intensity, placement and cue. **Cost:** stricter than Unity is today. Component Overrides and per-block variants would have to go.
- **C:** free overrides of any property (like Unity's Prefab overrides). **Cost:** per-place drift, which "define, assign, place" forbids. An overridden value also bypasses the look's Calm and Reduced forms and its cost check.

#### D1 · One word per concept
**The feature:**
- The Editor uses the same few words for different things:
  - "Element" means a file in the mock and a row of a block in Unity;
  - "Component" names five things;
  - "Panel" is both a card block and a glass surface;
  - "Tour" means one place's narrated tour and also a walk across places.
- An author or an agent then puts things in the wrong place.

**Question:** adopt the glossary of §2.3 for every label, message and doc?
- **A (Recommended):** adopt it:
  - Media file, Media component, Look, Block, Template, Block layout, Media here, Tour (one place), Route, Moment, Marker effect, Edges and dividers, Wall effect;
  - new in version 1: Home, Move up, Declared property;
  - the cue "Tour step" becomes "Route stop".

  **Why:** it keeps Unity's existing words (elements, blocks, components) and renames only the mock's new ones.
- **B:** keep the mock's words (Elements, Components, Panels, Presets) and rename Unity's instead.
- **C:** keep both sets and add a "means" tooltip.

#### D4 · Block layouts (B's patterns) and templates
**The feature:**
- A B pattern is a named list of element rows with their styles (a "Chapter Opener"). It is linked: changing it changes every story that uses it.
- A Unity block template has the same shape, but it is copied: the place owns its rows afterwards.

**Question:** which do we keep?
- **A (Recommended):** both, named apart:
  - **Block layout:** linked, a look, in Detail Card › Blocks;
  - **Template:** copied, in Detail Card › Templates.

  **Why:** the framework keeps every good option. Both have uses: one look across a wall, and a starting point for one place.
- **B:** only copied templates (B's patterns become templates).
- **C:** only linked layouts (Unity's templates become layouts).

#### D10 · Buttons on tap
**The feature:**
- When a marker is tapped, quick buttons show before the card (3D, Then and now, Video).
- W has one app-wide list with "Auto: when the POI has a 3D model".
- The mock lists each POI's buttons by hand.

**Question:** how is a POI's set of buttons made?
- **A (Recommended):** **Automatic** by default (from the place's media, in App › On tap's order), with **By hand** as an option per POI.

  **Why:** the framework rule merges both, and a new POI gets sensible buttons at once.
- **B:** by hand only.
- **C:** automatic only.

#### D11 · Moments (wall-wide timelines)
**The feature:** W's "Moments on the wall": the 1755 earthquake played over the whole wall, or day turning to night, started from the Explore menu.

**Question:** what is a moment?
- **A (Recommended):** an Experience (Experiences › Moments): a named order of existing Media here on the wall, with optional guide lines. A single effect the visitor switches on (Today's map) stays one Media here with the cue Button.

  **Why:** a timeline has an order, like a route. One toggle does not.
- **B:** every moment is just a Media here with the cue Button (no Moments section).

#### D13 · Media blocks
**The feature:**
- Unity has block kinds for media: Gallery, 3D Model, 360, Before and After.
- Since D9, each medium's configuration lives in its media component, which is edited in its place.

**Question:** what happens to the media block kinds?
- **A (Recommended):** they stay block kinds (their page, preview and Open Row), and each holds **one Media here cell** that points at a media component. B's Inline block becomes the free grid of components and text.

  **Why:** Unity's block registry stays, and the media and its look are not copied.
- **B:** the media block kinds go; every media block becomes an Inline grid with one cell.

---

## 7 · Answers to the developer's questions

**Q1 · Elements: are they all the media files? How are they grouped?**
- **Yes.** The mock's elements are the files (M:275-295). The screen calls them **Media files** (D1).
- Each file's **home** is the place it was made for, and it is edited there (§1.2). Library › All media shows every home at once, grouped like this:

```
Framework stock (read only; was Default Media and "Own stock media")
Wall · Belém panel            media/_wall/
Zones                         media/zones/<zone>/
POIs                          media/pois/<poi>/
Routes                        media/routes/<route>/
Guide                         media/guide/ (guess)
App (only with several walls)
```

- The view also offers chips (type, review state, Unused, Outside its home, AI-made, licence) and a search field.

**Q2 · Components: a grouping not by media type.** Settled by the rule (§6.1):
- by home, in the place's Media;
- Library › All media can switch to "what it does": Look, Compare, Explore, Watch and listen, Change the wall, Overlay.

**Q3 · Panels vs the Card tab vs the specific markers.** Settled by D2 (accepted):
- Detail Card is the design;
- Places › the POI › Card is the instance;
- Library › Panels is dropped.

**Q4 · Looks vs panels vs templates.** All are needed (§2.2):
- **Looks** are linked, and each is edited in its domain's tab (D3).
- **Templates** are copied and live in Detail Card › Templates.
- **Blocks** belong to one page.

**Q5 · Kinds reference.** Settled (§6.1): help where a choice is made, and no tab.

**Q6 · Organise by domain?** Mostly yes. See §1.7 for where it helps and where it would hurt. The Editor tabs stay; the type buckets go.

**Q7 · Languages close to the client?** Yes. Each word is edited on its element or in its content field, every language side by side:
- B already does it (`B:editor/texts.js:2`, `B:editor/components.js:127`);
- Unity already stores content words in the block (`CardConfigData.cs:422`).

Languages & Terms keeps what has no lower owner (the language list, the shared Terms) and one bulk view (D16). It does not show a JSON of every phrase.

**Q8 · Styles as low as possible, with no duplication?**
- Yes, down to the wall, and no lower (E1).
- Each look lives in its domain (D3).
- An instance changes only what its definition declares (D17).
- Anything else becomes a new named look.

---

## 8 · How to use this index (for agents and the developer)

1. **Before you add an Editor row, find its home.** List its users; take the lowest common owner (§1.1); take that owner's domain tab (§3). Name its node in §4. If no node fits, or two fit, **update this index first**, then build.
2. **One home per thing.** A row never copies another node's data. Another tab may show it as a reference ("Edit in Places › the Paço ›") or in a view that follows §1.6.
3. **Definitions and instances.** A definition says which properties an instance may set (D17). An instance never changes anything else; it picks another named look.
4. **When a second owner uses a thing, move it up;** never copy it (§1.5).
5. **Each new row states, in its brief or commit:**
   - its node;
   - its data path (`D.*`, `P.*` or the media records);
   - its **demo (▸)**;
   - its one **Undo** step;
   - its Unity counterpart (or "new");
   - its words: on which element (Aa) or field, every language.
6. **Labels and messages name things, never ids** ("Paço · 3D viewer", not `c_paco_3d`).
7. **A design question becomes an option with a default,** placed by this tree (the framework rule).
8. **When a decision of §6 is taken,** update this file: move it to 6.0, fix the tree and the tables, and cite the decision.
9. Keep `PROTOTYPE_STRUCTURE.md` (code homes) and this file (Editor homes) in step: a module's "Editor sections" column names nodes of this tree.

---

## 9 · Not verified

- **Line numbers.** W and Unity were read on 2026-11-17. B's `src/` is being edited by round P2.3b, so B's line numbers may shift by a few lines.
- **The mock** was not re-opened for version 1; its citations are version 0's.
- **Proposed data, none in code yet:**
  - the paths `D.media`, `D.library.components`, the look registry, `D.wall.mediaHere`, `D.wall.zones`, `D.wall.routes`, `D.wall.games`, `D.wall.moments`, `D.app.policy`, `D.app.feedback`;
  - the `home` field;
  - the `media/guide/` home;
  - one `library.json` per wall.
- **Guesses about content:**
  - that POI names and summaries need translating (DC34);
  - that block layouts could declare show / hide per row (§1.4);
  - "Move down" (§1.5).
- **UI Toolkit's `<AttributeOverrides>`** comes from general Unity knowledge and was not checked in this project. Only one UXML file was found (`Runtime/UI/Screen/Zoom/ZoomControlView.uxml`).
- **Icons:** whether the marker symbol icons (`IconLibrary.asset`, `WallConfigData.cs:605-608`) and the UI's icons are one icon set was not checked. Version 1 puts UI icons in App › Design system and leaves the marker symbols in Global Scene › Markers.
- **Unity's code folders** (`LivePlayModeConfig/`, `Shared/`) were judged by file names only.
- **Unity's Global Scene sections** were mapped by foldout titles and file names, not row by row. The Guide tab was mapped at section level.
