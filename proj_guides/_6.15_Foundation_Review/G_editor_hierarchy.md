# G · The Editor's target hierarchy + its alert panels

- Design + inventory, 2026-12-02. Documents only: nothing run in Unity or the Lab; `EditorIndex.json` read, not written.
- Sources: `C_editor.md`, `README.md` (decisions 5-7), `A_plan.md`, `EditorIndex.json` (as on disk today: 1.3.5 already has 21 rows, the five pre-L2b rows are gone), `_5.1` "Popups", skill `editor-rows`, `PoiEditor/Editor/**`, `AppShell/Editor/Build/**`, `TestKit/**`.
- Developer decisions applied (2026-12-02): On tap → Marker Config now · a Publish tab from M2 · recipes one at a time · structural moves early when early is cheaper · one plan of the hierarchy for builders (this file's Part 1; its §5 becomes the head of `_5.1`).
- "(by reading)" = inferred from the code, to confirm with one test. Paths under `TileStories/Assets/Framework/` unless they start with `proj_guides/`.

---

# PART 1 · The target hierarchy

## 1. How the tree is cut (7 lines)

- **Nine numbered tabs, same numbers as today, + tab 9 Publish.** No tab is renumbered: every older citation stays true.
- **Three keys, three jobs.** Number = display and chat ("2.7"). Node `id` = citations and `to` links. Part id = the code key a drawer registers by. A move changes the number and the `id` (old one kept in `moved`); **part ids never change**, so no drawer, test or kit is touched by a move.
- **A vacated number is retired, never reused** (1.3.5, 2.6, 0.9).
- **Scope lives on the node** (`app` | `wall` | `editor`), shown as a chip. A tab may mix scopes; its first line says so. Root → scope (proposed; F0b derives it, L2d settles the doubtful two):
  - `app`: `D.app`, `D.theme`, `D.card`, `D.blocks`, `D.guide`, `D.agent`, `D.guidance`, `D.words.tx`, `D.effects.looks` (definitions).
  - `wall`: `D.wall`, `D.poi`, `D.tour`, `D.media`, `D.effects.picks`.
  - Doubtful: `D.card` / `D.blocks` (Unity keeps them in the wall's `card_settings` today) and `D.guide`. Recommendation: `app`; a wall's own value is a pick in 3.1.1 › Theme or its place's script.
- **The journey has one home: tab 9 › Setup.** The tabs stay organised by domain; the order "new wall → publish" is a checklist of links, not a tab order.
- **One sweep.** A move costs one citation sweep (index, `tree.js`, `_6.0` §7, `_5.1`, briefs). The sweep costs the same for one move or six: do the index-only moves together in L2d.
- **Unity cost of a move = 0 while the node has no hand-written drawer bound to its place** (drawers bind to part ids; the outline draws the tree).

## 2. The author's journey (what tab 9 › Setup lists)

| Step | Where | Notes |
|---|---|---|
| 1 New wall | 0.1 › **+ New wall** | Name · languages · from (Empty · A copy of a wall · A kit, `later` M14). Creates `Apps/<Wall>/Data`, opens 3.1.1. A working popup (form + Create), not a modal. |
| 2 The wall | 3.1.1 Identity and theme (Languages: reference → 8.1) · 3.1.2 Tracking · 3.1.3 Standing | 3.1.7 Georeference joins at M9. |
| 3 Its vocabulary | 8.1 Languages · 8.2 Terms · 2.1 Categories · 2.2 Levels · 2.4 Condition | Never a prerequisite hunt: 3.3.1's pickers offer "+ Add a category / term here". |
| 4 Places | 3.2 zones · 3.3 POIs | Identity → position → marker look → media → card → guide script. |
| 5 Looks | 1.2 (once per app) · 3.1.1 Theme (this wall) · 2.3-2.4 markers · 2.7 On tap · 4.x card · 5.2 media looks | One family: Preset + Compose (§4). |
| 6 Media | 5.1 All media · 5.5 Packs | A record is edited in 5.1; uses name it. |
| 7 Time, experiences | 3.1.4 · 6.1-6.4 | |
| 8 The guide | 7.x · 3.3.7 | |
| 9 Check and publish | **9 Publish** | Passive lines, each a link to its home. |

## 3. The target tree

- Columns: scope `A` app · `W` wall · `E` Editor state; owner = the index's domain; block = one Unity block per node (rows carry their own when they differ).
- **Bold** in "Change" = differs from today's index. Empty = unchanged.

### Tab 0 · Editor tools (E) — outside the tabs

| # | Node | Purpose | Sc | Owner | Block | Change |
|---|---|---|---|---|---|---|
| 0.1 | Editing | Undo/Redo, the wall picker, **+ New wall**, Save | E | editor | M1 · M2c | **+ New wall** (action) |
| 0.2 | The scope bar | The cell every edit lands in; what the phone previews | E | editor | M2a | its five state rows get `data: ui.scope` |
| 0.4 | Preview | The phone's simulated settings | E | editor | M2 | |
| 0.6 | Editor navigation | Find, open to level, the outline's memory | E | editor | M1 · M2c | **drawn before 0.5 / 0.7** (author tools first) |
| 0.3 | Profile differences | Every cell that differs between options | E | editor | M14 | later |
| 0.5 | The Scene view | Scene tools: place, move, verify | E | editor | M1 | Unity-only |
| 0.7 | Unity's developer chrome | Paths, dev switches, bake, build | E | editor | M1 | DEV; its build checks also show in 9.7 |
| 0.8 | The assistant's panel | Where an assistant works | E | editor | M14 | later, LAB |
| ~~0.9~~ | ~~Readiness and publishing~~ | | | | | **retired → tab 9** |

### Tab 1 · App (A) — the app around every wall

| # | Node | Purpose | Sc | Owner | Block | Change |
|---|---|---|---|---|---|---|
| 1.1 | Profiles | Audiences, depths, the visitor's defaults | A | services | M2 | › Language (`D.wall.langs.opensIn`) → **reference to 8.1** |
| 1.2.1 | Looks | The Style's closed choices, per Style · Mode | A | services | M2.0 | **Preset + Compose** (Style = preset; 5 rows at rest), 2nd recipe; Bright light threshold → 1.5 |
| 1.2.2 | Tokens | Read-only token families | A | services | M2.0 | **one DEV row** "Tokens (11 families)" |
| 1.2.3 | Primitives | Fonts, text steps, type roles, icons, surfaces | A | services | M2.0 | |
| 1.2.4 | Components | Every shared component: options, words, ▶ | A | services | M2.0 | Navigation bar, Pointer → `kind: ref`; **Mini player's one home** (pair 11) |
| 1.2.5 | **Motion** | Motion presets, Under Reduce Motion | A | services | M2.0 | **renamed** (was Motion and cues); Cues → 1.4; Frame guard → 1.5 |
| 1.2.6 | Lab tools | Lab only | A | lab | none | LAB |
| 1.3.1 | Actions | The action registry, used in | A | services | M2.0 | view |
| 1.3.2 | Start and first run | Launch, onboarding questions | A | screens | M2.0 | item options nested in Questions |
| 1.3.3 | Settings and You | Settings areas, You | A | screens | M2 | nested in Areas; one block per row |
| 1.3.4 | Main AR screen | The main screen's layout and chrome | A | screens | M2 | Zoom buttons, The wall's welcome → references (wall / routes values) |
| ~~1.3.5~~ | ~~On tap~~ | | | | | **retired → 2.7** |
| 1.3.6 | Explore and Today's city | The non-AR path, its sections | A | screens | M2 · M9 | nested in Sections; › Moments → reference to 6.3 |
| **1.3.7** | **Find** | Search box, filters, results, mini-map, voice | A | find | M10 | **from 2.6**; the mini-map's one home |
| 1.4 | Sound and haptics | **Every cue** + channels, the mix | A | services | M2 | **owns the whole cue list** |
| 1.5 | Policy | What plays at once, comfort, overlap; **Performance** | A | services | M2 | + Performance group (device tier, frame guard, battery saver, bright-light threshold); › Sound own key |
| 1.6 | On every wall | App-level media shared by walls | A | services | M14 | later |
| 1.7 | Feedback | Corrections, opinion, study mode, consent, metrics | A | feedback | M2 · M13 | |
| 1.8 | Together | Several phones on one wall | A | phones | M8 | |
| 1.9.1 | What next? | The tour's end screen: sections, small actions | A | album | M11 | nested in Sections; **the element's one home** (7.2 and 3.3.7 reference / fill it) |
| 1.9.2 | Capture and share | Postcard, selfie, visit card, story, clip | A | album | M11 | Buttons: `until` its item list |
| 1.9.3 | Album | Stickers, sets, stamps, medals | A | album | M11 | |

- App after the cut: ≈ 197 − 21 (On tap) + 8 (Find: 2.6's 10 rows less the one that goes to 2.4 and the dropped reference) ≈ 184 rows; ≈ 150 once 1.2.1, 1.2.2 and the item lists collapse.
- **Not moved: 1.9 After the visit.** C proposed tab 6; tab 6 is wall-scope (`D.wall.*`) and 1.9 is app-scope: the move would create the leak M7 removes.

### Tab 2 · Marker Config (mixed) — how markers look and behave: the looks (app) and this wall's taxonomies and picks

| # | Node | Purpose | Sc | Owner | Block | Change |
|---|---|---|---|---|---|---|
| 2.1 | Categories | Words, colour, symbol, keywords | W | wall | M3 | colour → a "Look" sub-row with a Style · Mode cell (outdoor contrast) |
| 2.2 | Hierarchy Levels | What shows per level; each level's picks | W | wall | M3 | picks a **Recipe** (2.7); Unity section's field map in `note` |
| 2.3 | Labels and tags | Marker label looks; tags at rest | W | wall | M3 | The tag looks = "the recipes' bodies at rest" (reference to 2.7); › Playing key fixed |
| 2.4 | Markers | Marker looks, default picks, condition scale, through time | W | wall | M3 | + Markers by the visit's interest (from 2.6); later: a **Marker set** recipe |
| 2.5 | Orientation · LOD · Zoom · Displacement | How markers face, thin out, zoom, make room | W | wall | M3 | Unity-only |
| ~~2.6~~ | ~~Select, Filter & Search~~ | | | | | **retired → 1.3.7** |
| **2.7** | **On tap** | What a tap on a place shows: Recipe, Compose, three item lists | A | wall | M3 | **from 1.3.5**; the Preset + Compose template |

### Tab 3 · Places (W) — the wall, its zones, its POIs

| # | Node | Purpose | Sc | Owner | Block | Change |
|---|---|---|---|---|---|---|
| 3.1.1 | Identity and theme | Name, media folder, theme over the app's, rights | W | wall | M3 | **+ Languages (reference → 8.1)**; Quiet hours gets a key |
| 3.1.2 | Tracking | The wall's scale; maps, QR, fine-lock | W | wall | M3 | The wall's scale = the one scale home |
| 3.1.3 | Standing | Safe spots, too close, show spot, leash | W | wall | M3 | Standing spot (`standM`) → a spot's default reach (pair 3) |
| 3.1.4 | The wall's time | Axes, stops, highlights, the day, rules, loupe | W | time | M4 | sounds pick a 5.1 record (one way to name audio) |
| 3.1.5 | On the wall | Media here, map uses, captions, budget | W | wall | M3 | A scene / The scene's acts → 6.4 at L6 (owner stories); Budget also shows in 9.5 |
| 3.1.6 | Questions | The wall's question bank | W | play | M7 | one record with an optional place (pair 8) |
| 3.1.7 | Georeference | The site, control points, fit, old plans | W | map | M9 | **stays** (role → [I]); The tile size = reference to 3.1.2's scale |
| 3.2 | A zone | A section or a find | W | wall | M3 | |
| 3.3.1 | Identity | What it is, facts, interests, links | W | wall | M3 | pickers: "+ Add … here" |
| 3.3.2 | Position and shape | Position, facing, Verified lock, shapes | W | wall | M3 | |
| 3.3.3 | Marker look | Its picks | W | wall | M3 | On-tap layout → **picks a Recipe** |
| 3.3.4 | Media | This place's media, each a link | W | card | M3 | `kind: ref` |
| 3.3.5 | On the wall | This place's Media here | W | wall | M3 | |
| 3.3.6 | Card | Sections, blocks in order, each block's content | W | card | M3 · M6 · M12 | per-kind rows move inside "The blocks" item; Story block edits the wall's story record in place; warnings also in 9.4 |
| 3.3.7 | Guide script | The place's tour, questions, game words, the end here | W | guide | M5 | bank = 3.1.6's record; rows dead under "From the card" marked `when` |

### Tab 4 · Detail Card (A) — the design every card follows

| # | Node | Purpose | Sc | Owner | Block | Change |
|---|---|---|---|---|---|---|
| 4.1 | Card | How the sheet opens and looks, next card's peek | A | card | M1 · M12 | Mode a visitor starts on → reference to 1.2.1; Sound → `cue-pick` of 1.4; Mini player → reference to 1.2.4 |
| 4.2 | Sections | The card's chapters | A | card | M1 · M12 | section style: `until` Card style recipe |
| 4.3 | Blocks | Element looks, layouts, each kind | A | card | M1 · M12 | Element looks pick 1.2.3 type roles |
| 4.4 | Motion and card effects | Motions, interactions, effects | A | card | M12 | entrances pick 1.2.5 presets; later: **Card style** recipe (4.2 + 4.4) |
| 4.5 | Templates | Card starters (copied) | A | card | M1 · M12 | `link: copied` declared |
| 4.6 | Card Controls | Bar, top bar, page chrome, locate | A | card | M1 · M2.0 · M12 | bundled rows split at M12: one row per element |
| 4.7 | See it as | The lens settings | A | card | M12 | |
| 4.8 | Test | Lab only | A | lab | none | LAB |

### Tab 5 · Library (mixed) — media records, looks, packs

| # | Node | Purpose | Sc | Owner | Block | Change |
|---|---|---|---|---|---|---|
| 5.1 | All media | Every record, its audits, review queue | W | services | M2 | review count also in 9.4; Input rights classed metadata |
| 5.2 | Media looks | Named looks per kind, In a card · On the wall | A | services | M2 | Picture viewer: reference to 4.6 |
| 5.3 | Framework stock | Stock media, read only | A | services | M2 | Unity-only |
| 5.4 | Wall Kits | Sets copied onto a wall | A | services | M14 | later; `link: copied` |
| 5.5 | Packs | What each pack holds, the meter | A | services | M2 | 1.5's pack budgets → reference here; meter also in 9.5 |
| 5.6 | Labels, credits and partners | Label rules, partners, credits page | A | services | M14 | later; its gaps list in 9.4 |
| 5.7 | Authoring | Generation jobs, providers, spend | A | services | M14 | |

### Tab 6 · Experiences (W) — routes, games, moments, stories

| # | Node | Purpose | Sc | Owner | Block | Change |
|---|---|---|---|---|---|---|
| 6.0 | Shared rules | This wall's defaults for routes, games, stories | W | routes | M6 · M7 · M10 | + Stories words (from 7.2); later: a **Pace** recipe |
| 6.1 | Routes | Who leads, stops, the plan per depth | W | routes | M10 | |
| 6.2 | Games | Games, medals, the month's challenge | W | play | M7 | |
| 6.3 | Moments | Shows and journeys | W | stories | M6 | |
| 6.4 | Stories | Stories across places and every card's story | W | stories | M6 | **one record** (a one-place story = a story with one place; pair 7); + scenes and acts |

### Tab 7 · Guide (A) — the mascot and what it does on its own

| # | Node | Purpose | Sc | Owner | Block | Change |
|---|---|---|---|---|---|---|
| 7.0 | Media | Music tracks, voice files | A | guide | M14 | later; tracks = 5.1 records |
| 7.1.1 | Who and look | Who the visitor meets, its model | A | guide | M5 | Character splits: who (content, by Audience) / model (look, by Style) |
| 7.1.2 | Voice and guide | Voice set, speed, music | A | guide | M5 | |
| 7.1.3 | Speech on screen and captions | Panels, captions | A | guide | M5 | Mini → reference to 1.2.4 |
| 7.1.4 | Manner and moments | Size, liveliness, moods | A | guide | M5 | later: a **Manner** recipe (7.1.4-7.1.6 + 7.4); bundled row split |
| 7.1.5 | Gestures | Each gesture, idle variety | A | guide | M5 | |
| 7.1.6 | Asking the visitor | When it stops to ask | A | guide | M5 | |
| 7.2 | The tour | Focus, movement, panel, in the world | A | guide | M5 | later: a **Tour look** recipe; What next? `to` fixed (1.9.1); ✦ menu `until` its item list |
| 7.3 | Games on the tour | Pacing of games in a tour | A | guide | M7 | |
| 7.4 | The mascot speaks up | Talkativeness, offers | A | guide | M5 | |
| 7.5 | Ask the mascot | Model, limits, tools | A | guide | M5 · M15 | |
| 7.6 | Test | Lab only | A | lab | none | LAB |

### Tab 8 · Languages & Terms (W)

| # | Node | Purpose | Sc | Owner | Block | Change |
|---|---|---|---|---|---|---|
| 8.1 | Languages | The wall's languages; Opens in | W | services | M2 | **Opens in's home is here** (1.1 references it); Ready for visitors → `passive` + `check` |
| 8.2 | Terms | Glossary, synonyms, facts vocabulary | W | services | M2 | |
| 8.3 | Texts check | Every text in one list, for translators | W | services | M2 | view; its counts also in 9.3 |

### Tab 9 · Publish (new) — is this wall ready, and what stops a build

- Role [V]: **stores nothing.** Every line = state + count + "Go to ›" its home. A line exists because its home row carries `check` (§4): the tab is generated, never typed. Warnings never block (licences, credits); only 9.6 errors and 9.7 can stop a build.
- Drawn from M2c with the checks that exist; a line of a block not yet built is dimmed with its chip, like any part.

| # | Node | Lines (home) | Sc | Owner | Block |
|---|---|---|---|---|---|
| 9.1 | Setup | The journey of §2, one line per step: wall created · languages n (8.1) · tracking verified (3.1.2) · standing spots n (3.1.3) · places n, zones n (3.2, 3.3) · the scene holds the placement anchor | W | editor | M2c |
| 9.2 | Content | Per section: places with a card, a guide script, alt text (0.9's readiness report); empty cells ⚠ n (0.2) | W | editor | M3 |
| 9.3 | Words | Missing a language, empty, new (8.3) · words, voice coverage, grammar pack, alt text and captions N of M (8.1) | W | services | M2 |
| 9.4 | Media and rights | Review queue n (5.1) · each card's warnings (3.3.6) · missing credits, rights, licences, SDK and font licences (5.6, "Before publishing") | W | services | M2 · M14 |
| 9.5 | Size and budget | The wall's budget meter (3.1.5) · pack sizes and the pack meter (5.5) · the base size against its cap | W | services | M2 · M3 |
| 9.6 | Data checks | The validator's findings by name, errors then warnings (`WallDataValidator`) · config checks (`WallConfigChecks.All`: levels, thresholds, LOD bands, search fields) · ids that refuse a save · a document that did not load | W | wall | M2c |
| 9.7 | Before a build | Stand-in markers in the scene n, m moved, unsaved edits (+ action Save and clear) · developer-only switches ON n (+ Go to each) · the open scene (saved · unsaved · Untitled) · the last bake's result · Build (action, DEV) | E | editor | M2c |

- Homes gathered: 0.9, 0.2, 8.1, 8.3, 5.1, 5.5, 5.6, 3.1.5, 3.3.6 + the build gates of `AppShell/Editor/Build` (Part 2 §3).

## 4. Migration table (cheaper now than later first)

- Cost: **S** index + Lab `tree.js` + the sweep · **M** + Lab code or data, or a Unity drawer · **L** a data migration over authored content.
- WHEN: **L2d** = now (Lab round L2d, one sweep) · else the named round or block.
- P1-P12 = C §4's old/new pairs.

| # | What | From → To | Why | Cost | WHEN |
|---|---|---|---|---|---|
| 1 | On tap (node, 21 rows, parts kept) | 1.3.5 → **2.7**; id `app.screens.on-tap` → `global.on-tap` (in `moved`) | Owner wall, block M3; 2.2 / 2.4 / 3.3.3 pick from it; its drawer is registered in M3 | S | **L2d** |
| 2 | Publish tab | 0.9 → **tab 9** (9.1-9.7); `check` field on home rows | Readiness is spread over 9 nodes; the pilot content needs it in January | S (index + one Lab view) | **L2d** design, M2c build |
| 3 | + New wall | — → 0.1 | No row creates a wall (C M6) | S | **L2d** design, M2c build |
| 4 | **P2** Cues | 1.2.5 › Cues → **1.4** (one list `D.app.cues.cues`, + channels); 1.2.5 renamed Motion; 1.4's key fixed; three stale pointers | One array in two nodes, a circular pointer; 1.4 is M2's own node | S | **L2d** |
| 5 | **P12** Device tier, Frame guard, bright-light threshold | 1.5 device tier row + 1.2.5 › Frame guard + 1.2.1 threshold → **1.5 › Performance** (keys) | Policy numbers among looks; one tier scale (A S1) | S index; M Unity (1.2.1's row leaves `DesignSystem.cs`) | **L2d** index, M2a / M2c Unity |
| 6 | Find | 2.6 → **1.3.7**; `D.wall.topicRank` row → 2.4; Today's city reference dropped (same tab now) | Key `D.app.main` in a wall tab fails the scope check; mini-map in three nodes; same sweep as #1 | S (parts keep ids; legacy `SearchFilter.cs` untouched until M10) | **L2d** |
| 7 | Scope leaks | 1.1 › Language → reference to 8.1 (home) · 1.3.6 › Moments → reference to 6.3 · 1.3.4 › Zoom buttons, The wall's welcome → references · 2.3 › Playing key (`D.app.tagPlaying.*.pic`) | C M7: the wall picker lands in M2 | S | **L2d** |
| 8 | Languages first | — → 3.1.1 › Languages (reference → 8.1) | A new wall needs them before any text | S | **L2d** |
| 9 | **P6** Per-item rows | node rows → nested `rows` of their item list: 1.3.2 Questions, 1.3.3 Areas, 1.3.6 Sections, 1.9.1 Sections | F2: one list, two models; `ItemListField`'s first callers are M2 | S | **L2d** |
| 10 | **P6** (rest) | 7.2 ✦ menu, 4.6 Top bar buttons + Sticky action (twice), 1.9.2 Buttons: marked `until: <itemList id>` | Their item list is `later`; no new sibling rows meanwhile | S | **L2d** mark; nest at M5 / M12 / M11 |
| 11 | **P1** On tap's old picks | 3.3.3 › On-tap layout, 2.2 › Each level's On-tap pick, 2.4's pick → **pick a Recipe** (one cascade: app → wall → level → place); 2.3 › The tag looks → reference to 2.7's bodies | Two vocabularies for one thing | S index; M Lab (`world-rows.js:241` `ownbar("tap:looks")`) | **L2d** index (same node as #1), L3 Lab code |
| 12 | **P5** Mode a visitor starts on | 4.1's copy → reference to 1.2.1 | Two rows, one value | S index; S Unity (`DetailCard.cs:119` row deleted) | **L2d** index, M2c Unity |
| 13 | **P10** Unity sections beside Lab rows | 2.2, 2.3, 2.6 (→ 1.3.7) Unity-only rows get the note "becomes these rows, never drawn beside them" + the field map | 2.1 and 2.4 have it; these three do not | S note; M field map | **L2d** note; field map in M3's kit (2.2, 2.3), M10's (Find) |
| 14 | Prose references → `kind: ref` + `to` (9 rows); `kind: passive` + `source`; 7.2 › What next? `to` | — | F7, F8; the registry checks `to` | S | **L2d** |
| 15 | Wall-specific names (8 rows + 4 helps) | → the framework's thing; the example to `note` | C M8, skill §4 | S | **L2d** |
| 16 | Tokens | 1.2.2's 12 lists → one DEV row | Unity already draws it read-only | S | **L2d** |
| 17 | Tab 0 order | 0.1, 0.2, 0.4, 0.6 first; 0.5, 0.7 after | Author tools before developer chrome | S | **L2d** |
| 18 | Stories words | 7.2 › Stories → 6.0 › Stories | F5: Stories' words in the Guide's tour node | S | **L2d** |
| 19 | **P3** Standing | `D.wall.standM` → the default reach of a spot (`D.wall.spots`), row marked `until` | "One vocabulary", yet two rows | S mark; M Lab data + M3's wall 2 → 3 migration | **L2d** mark; L3 → M3 |
| 20 | Taxonomy colours | 2.1 colour, 2.4 Condition colour → a "Look" sub-row, Style · Mode cell | No dark or sunlit variant today: the outdoor-contrast rule cannot be met | M | L3 → M3 |
| 21 | **P7** Stories, one record | `D.poi.story` (3.3.6) → a story of `D.wall.stories` with one place, edited in place from 3.3.6 | Same fields, two records; Unity has no stories document yet: free before M6's kit | S now (shape named, field reserved in the place's v1) ; L after content | **Shape in L2d**, Lab L6, before the pilot's texts are written |
| 22 | **P8** Questions, one record | `D.tour.tourQ` (3.3.7) → `D.wall.questions` with an optional place | As #21 | S now; L after content | **Shape in L2d**, Lab L7 |
| 23 | **P11** Mini player | 4.1 Mini player + 7.1.3 / 7.2 Mini + 1.3.4 its place → one component in **1.2.4**; 4.1, 7.1.3, 7.2 reference it; 1.3.4 keeps only its place on the screen | One element, three foldouts; lowest common owner of card and guide = the kit | S refs; M the component's rows | **L2d** refs; L5 → M5 |
| 24 | **P9** Script Written / From the card | stays a mode; 3.3.7's rows dead under From the card get `when: source = written` | Fine as a mode; say which rows it switches off | S | L5 |
| 25 | **P4** Card styling vs design system | 4.3 Element looks → pick 1.2.3 type roles; 4.2 / 4.4 glass, rim → 1.2.1 knobs; the rest = the **Card style** recipe | Predates the design system and overlaps it | M-L (`card_settings` fields) | Rule now: **no new card-styling row**; overlap rows marked `until`; L12 → M12 |
| 26 | Scenes and acts | 3.1.5 › A scene, The scene's acts → 6.4 (reference left in 3.1.5) | Owner stories: two rows hold ~20 fields | M | L6 |
| 27 | Bundled rows | 4.6 (5 rows), 7.1.4, 7.2 Guide panel → one row per element | Skill §2: one foldout per phone UI element | M | M12, M5 (each node's block) |
| 28 | Character | 7.1.1 → who (content, Audience) + model (look, Style) | Style is design, audience is content | M | L5 |
| 29 | Recipes, one at a time | ① 2.7 On tap (template; shared drawer) → ② 1.2.1 Looks (Style is already the preset) → ③ 7.x Manner + ④ 7.2 Tour look → ⑤ 6.0 Pace → ⑥ 2.2 + 2.4 Marker set → ⑦ 4.2 + 4.4 Card style | README decision 7 | M each | ① M3 · ② M3's close · ③④ L5 → M5 · ⑤ L7 · ⑥ first Lab round after M3 · ⑦ L12 |
| 30 | Georeference | **not moved** (3.1.7 stays; role [D] → [I]; The tile size = reference to 3.1.2) | An earlier decision moved its rows out of 3.1.2; a reference removes the two-scales problem | S | L2d role + ref; M9 |
| 31 | After the visit | **not moved** (1.9 stays in App) | App-scope node, tab 6 is wall-scope | — | — |
| 32 | Bulk edit for places | — → 3.3 list action (category, level, Shown for many) | 300 POIs | M | later; named in the index now |

- **Do now (L2d), one commit of the index, one sweep:** #1-#18 (index parts), the marks of #19, #21-#23, #30.
- **Sweep list for a move:** `EditorIndex.json` (`moved`, numbers, `to` links, help text naming a number) · `render_index.py` → `EDITOR_INDEX.md` · Lab `src/editor/tree.js` + the node's file · `_6.0` §7 "Structure" line · index head rule 2 ("1.3 On tap") · 2.4's `never` text · `_5.1` · open briefs (`F0_brief.md`, `ROUND_L3.md`) · tests naming a number or a tab (grep `"1.3.5"`, `"2.6"`, `on-tap`).

## 5. Row families, one drawer each

- Every row: `id`, `name`, `help`, `kind`, `status`, **one** `block`, `flag` (DEV · LAB), and when needed `effect` (unproven in the Lab), `when` (the state it applies in), `until` (the row that replaces it), `check` (its Publish line: `group` 9.1-9.7, `severity` warn · blocks-build), `note`.
- Node: `scope`, `owner`, `role`, `block`; `shown` generated.

| Family (`kind`) | What the author sees | Index fields it needs | Drawer |
|---|---|---|---|
| Choice · switch · number (`row`) | A closed pick, a toggle, a number with its unit | `data` (exact path), `options` [{key, name}] or `range` {min, max, step, unit}, `default` | `ChoiceRow` (F0b) |
| Design cell (`row` + `cell`) | The same, landing in the scope bar's Style · Mode; "(style's own)" first; Varies mark | + `cell: style-mode` | `CellRow` (F0b; needs 0.2) |
| Content cell (`row` + `cell`) | The same, by Audience / Depth / Language | + `cell: audience · depth · audience-depth · language` | `CellRow` |
| Pick from a registry (`pick`) | A dropdown of named things (a look, a category, a term, a level), names never ids, "x (missing)"; **+ Add … here** | `data`, `registry` (its home node id), `addInPlace`, `default` | `PickRow` |
| Reference (`ref`) | Read-only value + "Edit in … ›" | `to` (node or row id), `shows` (the value to print) | `RefRow` (F0b) |
| Passive (`passive`) | One read-only line: a code declaration, a count, a derived state | `source` (the Unity type or rule), optional `check` | `PassiveRow` (F0b) |
| Item list (`itemList`) | Ordered registry keys: Icon, Aa, On/Off, ↑↓, Remove, + Add, ⚠ unknown / over the cap | `data`, `registry`, `scope`, `max`, nested `rows` (an item's options) | `ItemListField` (built; Aa = one field per language still to do, `ItemListField.cs:37`) |
| List accordion (`list`) | The list **is** its items: collapsed row = table line; add, remove (red, confirm when used), move; Used by n | `data`, `item` {title, summary columns, nested `rows`}, `usedBy`, `deleteAsks` | `ListAccordion` (M3) |
| Preset + Compose (`preset`) | Header pick sets every part; Compose folded, "n overridden"; each part: "From the preset" first, a dot when overridden, Back to the preset | `data` (the pick), `presets` (registry), `parts` (nested rows, each its own registry), `link: live · copied`, `cascade` (app → wall → level → place) | `PresetCompose` (M3, with On tap) |
| Words (`words`) | Aa on the element: one field per language (and audience), the other language muted under it | `element` (the element's id), `keys` (text keys), `cell: language · language-audience` | `WordsRow` (M3) |
| Cue pick (`cue`) | Which cue of 1.4 plays here + its own ▶ Try it (a trigger: the one-▶ rule's exception) | `data`, `registry: cues` (1.4) | `CueRow` (M2b) |
| Media pick (`media`) | A record of 5.1: thumb, name, "Edit in 5.1 ›"; one way to name a picture, a sound, a track, a bed | `data`, `mediaKind`, `registry: media` | `MediaRow` (M2a) |
| Action (`action`) | A button named by its verb; one Undo step | `does`, `asks` (none · the Decision's id) | `ActionRow` |
| Element foldout (`group`) | One phone UI element: its options, its Aa, **one ▶** | `element`, `show` (the state the ▶ opens on the Game view) | `ElementFoldout` (M2c) |
| View (`view`) | Reads other homes, stores nothing, links back | `reads` (node ids) | hand-written; tab 9 generated from `check` |

- Hand-written remains: views, Scene tools and the map, the card's block editor.
- `render_index.py` fails a decided, editable row of a built block missing its family's fields; a row whose `data` root disagrees with its node's `scope` unless it is a `ref`.

## 6. Adding a node or a row (to become the head of `_5.1`)

1. Search first: `tools/ctx.py --find`, grep the index. A thing has **one home**: the lowest owner of the places that use it; every other place is a `ref`.
2. The index first (`EditorIndex.json`), then `render_index.py`. A new node, tab or cross-tab move is the developer's decision: propose it, with why.
3. A node states: number (next free; a retired number is never reused), `id`, name, one-line purpose, `scope`, `owner`, `role`, one `block`.
4. A row is one of §5's families and carries that family's fields. No family fits → a view (hand-written), or a proposal for a new family: never a one-off drawer.
5. `data` = the exact path, unique to the row. Its root agrees with the node's `scope`.
6. Variation is declared (`cell`), never authored: no Override button, no column per audience, no per-row profile switch. Design varies by Style · Mode; content by Audience · Depth · Language.
7. Edit in place: a list is its accordion; an item's options are its nested rows; no summary table; a view stores nothing.
8. One foldout per phone UI element, named as people say it: its options, its Aa, one ▶ (`show`). A row gets its own ▶ only for a trigger (sound, haptic, entrance, timed moment).
9. A dense node (> ~8 rows at rest) gets a Preset + Compose, designed in its domain's Lab round, one at a time.
10. Names and help come from the index; a drawer never retypes them. Help is app-agnostic, English, names things not ids; the wall's example goes in `note`.
11. A check the author must pass before publishing = `check` on its home row; it then shows in tab 9. Never a popup on load.
12. Replacing a model: the old row gets `until: <new row>` in the same commit and leaves when the new one is built; two models never sit side by side unmarked.
13. A question to the author = `EditorDecision` only when something is lost; everything else `EditorPopup` / `EditorNotice` (Part 2). One real test per button.
14. Moving a node: new number + new `id` + a `moved` entry; **part ids unchanged**; run the sweep list (§4).
15. Done = the capture (dark skin, default width + 620 pt) and the registry test green: a part of a built block has a drawer, every `to` resolves.

## 7. What must not change (approved)

- Tabs 0-8: numbers, names, order. Node numbers that stay keep their number.
- Part ids, and the drawers, kits and tests keyed on them (the M3 kit's composer, `ItemListField`, the 32 registered drawer ids).
- The cell model (§1.4 of `EDITOR_INDEX.md`): five dimensions in their order, cells in place, no base / All / ↺ / override, "For everyone" fill, Undo as the only way back.
- Style · Mode = design; Audience · Depth = content; never mixed.
- On tap as approved in L2b: Recipe + Compose, its 12 parts and their option names, the three item lists (Buttons, Media, From the search), Line at most. Only its number and tab change.
- The design system's structure 1.2.1-1.2.6, its knob set and its 9 motion presets (1.2.5 loses Cues, keeps its number).
- `decided` rows' data shapes, except the merges named in §4 (#19, #21, #22, #25), each with its migration.
- The roles [D] [I] [V] [R], the statuses, the flags DEV · LAB; a list node opens on its items; the outline's rules; the shell in IMGUI at ≤ 16 ms.
- Edit in place · modes not per-field buttons · one ▶ per element (Unity) while the Lab keeps its per-row demos · names not ids · app-agnostic help.
- Licences, credits and rights warn, never block build, tests or Play.
- The two popup kinds, Cancel as the Esc slot, **no opt-out on the rig gate** (Part 2).

---

# PART 2 · The Editor's alert panels

## 1. Inventory

- Kinds: **D** modal decision (native dialog through `EditorDecision.Ask`, `PoiEditor/Editor/Popups/EditorDecision.cs:60-76`) · **N** non-blocking notice (`EditorNotice.Queue` → `NoticePopup`, one **OK**, optional "Don't show this again") · **P** working popup (`EditorPopup.ShowAt`, X / Esc) · **U** Unity's own · **B** a build stop with no dialog.
- "Blocks automation": can a test or an MCP-driven agent reach it and hang.
- Raw `EditorUtility.DisplayDialog*` outside `EditorDecision.cs`: **none** (grep over `Assets/Framework`, `Assets/Apps`; `DemoGridExclusivity.cs:10` is a comment).

### Modal decisions (10 questions, 13 call sites)

| # | Trigger | Buttons (+ Cancel, always) | Raised at | Blocks automation |
|---|---|---|---|---|
| D1 | Entering Play Mode while the rig holds stand-in markers | Save, Clear & Play / Clear & Play · Play With Duplicates | `AppShell/Editor/Build/POIEditorRigSafetyCheck.cs:36-46` → `PoiEditor/Editor/POIEditorToolWindow.cs:155` | **Yes.** MCP play, a PlayMode run, a Live fixture's `EnterPlayMode`, whenever no `Responder` is set |
| D2 | A player build while the rig holds markers | Save, Clear & Build / Clear & Build | `AppShell/Editor/Build/POIEditorRigBuildCheck.cs:18-34` → same `:155` | **Yes** for an MCP or menu build. No batch branch: in batch mode Unity answers a dialog by itself (to verify which button; if the first, the rig is cleared silently) |
| D3 | A build with a developer-only switch ON in a baked config | Build anyway | `AppShell/Editor/Build/DevFeatureBuildCheck.cs:50` | Yes for an MCP or menu build. Batch mode: warns and builds on (`:44-48`): its own policy |
| D4 | Clear Rig with markers never captured or moved | Clear anyway | `PoiEditor/Editor/RigLifecycle/POIEditorToolWindow.RigLifecycle.cs:107` | Yes when an agent calls `ClearRig` |
| D5 | Load & Populate with moved markers or unsaved edits | Save & Reload · Discard & Reload | `…RigLifecycle.cs:162` | **Yes**: an agent's reload after its own edits |
| D6 | Delete a POI | Delete | `PoiEditor/Editor/Places/POIEditorToolWindow.SpecificMarker.cs:323` | Yes on a driven click |
| D7 | Untick Verified on a place | Yes, Unlock (+ Unity's "do not show again"; hidden = Confirm) | `PoiEditor/Editor/Places/POIEditorToolWindow.PositionTabs.cs:265` | Yes unless hidden |
| D8 | Delete a taxonomy row still used by places | Delete anyway | `PoiEditor/Editor/Kit/IdentityDeleteGuard.cs:25`; callers `Kit/…SymbolTable.cs:309`, `MarkerConfig/…GlobalScene.cs:347`, `…MarkerDesign.cs:387`, `…SearchFilter.cs:270` | Yes on a driven click |
| D9 | Delete a block template | Delete Template | `PoiEditor/Editor/DetailCard/POIEditorToolWindow.BlockTemplates.cs:128` | Yes |
| D10 | Apply a card starter over existing blocks | Replace N Blocks / Remove N Blocks | `PoiEditor/Editor/Places/POIEditorToolWindow.CardStarter.cs:47` | Yes |

- Small findings: D7's "Yes, Unlock" is not a verb label ("Unlock"); D6 names the place by `poi.name`, not its list title (`EditorNames.Poi`, skill §4), and D7 too.

### Notices (non-blocking)

| # | Trigger | Raised at | Note |
|---|---|---|---|
| N1 | A picked file outside the project | `PoiEditor/Editor/AssetPaths/POIEditorToolWindow.AssetPaths.cs:46` | after U3 |
| N2 | Save refused (place ids) | `PoiEditor/Editor/ConfigData/POIEditorToolWindow.ConfigFileIO.cs:40` | a click's result |
| N3 | The wall's data did not load | `…ConfigFileIO.cs:66` | also `Debug.LogError` |
| N4 | **Config validation issues on load** | `…ConfigData/POIEditorToolWindow.ConfigValidation.cs:45` | key `config-validation`; the notice behind the `ShowPopups` workaround |
| N5 | Card gallery scene missing | `PoiEditor/Editor/DetailCard/CardGalleryOpener.cs:28` | |
| N6 | Open Gallery with an unsaved scene | `…CardGalleryOpener.cs:40` | written to avoid U1: the pattern to copy |
| N7 | Saved card state cleared | `PoiEditor/Editor/DetailCard/POIEditorToolWindow.DetailCard.cs:219` | a click's result |
| N8 · N9 | Re-apply template · Saved as a template | `PoiEditor/Editor/Places/POIEditorToolWindow.ComposedBlock.cs:112`, `:123` | |
| N10 · N11 | A facing change the preview hides · an edit on a verified place | `PoiEditor/Editor/Places/POIEditorToolWindow.MarkerSceneEdit.cs:66`, `:128` | gesture timing; key `facing-preview-warning` |
| N12 | Add a POI with no rig anchor in the scene | `…SpecificMarker.cs:849` | |
| N13 | Clear Rig on an empty rig | `…RigLifecycle.cs:102` | |

- Blocks automation: no. Cost: a popup floats over a capture and takes focus (`Popups/EditorPopup.cs:73` `Focus()`), which breaks real-click tests; `EditorNotice.ShowPopups` (`Popups/EditorNotice.cs:31`, `:109`) is the off switch.

### Working popups (non-blocking)

| Use | Raised at |
|---|---|
| Help (i) | `Popups/HelpInfoPopup.cs:67`, `:84`; `Places/…SpecificMarker.cs:229` |
| Notes | `Kit/…SymbolTable.cs:217`, `:282`; `MarkerConfig/…GlobalScene.cs:235`, `…LodZoom.cs:192`, `…MarkerDesign.cs:337`, `…SearchFilter.cs:257`; `DetailCard/…DetailCard.cs:292` |
| Symbol picker | `Kit/…SymbolTable.cs:235`; `MarkerConfig/…MarkerDesign.cs:354`; `Places/…SpecificMarker.cs:388` |
| Media default, template, card starter pickers | `DetailCard/…BlockFieldDrawer.Assets.cs:48`; `Places/…CardContent.cs:220`; `Places/…CardStarter.cs:28` |
| A level's label style | `Popups/LevelLabelStylePopup.cs:37`, `:42` |

### Unity's own, and build stops

| # | What | Where | Blocks automation |
|---|---|---|---|
| U1 | "Scene(s) Have Been Modified" (save · don't save · cancel) | Unity, when a test run or a scene open replaces a modified scene | **Yes** (memory: chained `TestRunnerApi.Execute`) |
| U2 | An Untitled scene: the MCP run waits, unstarted, until Unity is in front | skill `unity-test-run` §1 | **Yes** (a stall, no dialog) |
| U3 | The OS file / folder browser | `PoiEditor/Editor/AssetPaths/POIEditorToolWindow.AssetPaths.cs:38-39` | Yes if an agent presses Browse; no seam |
| U4 | Unity's "do not show again" store | `Popups/EditorNotice.cs:69-71`; reset menu `:74` | no |
| U5 | Leftover `Assets/InitTestScene*.unity` after an aborted run | guarded by `TestKit/EditMode/TestEvidenceRuleTests.cs:49-50` | fails a test, no hang |
| B1 | The data bake refuses a wall (validator error) | `PoiEditor/Editor/Documents/Bake/WallDataBakeStep.cs:52-60` (`BuildFailedException`; warnings logged) | no: fails the build with names |
| B2 | A `time.json` that does not parse | `WallTime/Editor/WallTimeBakeStep.cs:19`, `:47+` | no |
| B3 | Scene saved with rig children | `AppShell/Editor/Build/POIEditorRigSafetyCheck.cs:24-34` (a warning in the log) | no |

## 2. What guards exist, and the holes

- **Exists:** one wrapper for modals (`EditorDecision`), Cancel fixed as the Esc slot (`EditorDecision.cs:94-99`); the test seam `EditorDecision.Responder` (`:42`); `TestDialogGuard` answers Cancel and silences notices for a run (`TestKit/EditMode/TestDialogGuard.cs:25-32`); a source scan (`PoiEditor/Tests/EditMode/EditorDecisionTests.cs:111-129`); no opt-out on the rig gate.
- **Holes:**
  1. **No automation branch in `EditorDecision.Ask`** (`:60-76`): outside a test, every D1-D10 opens a native modal. An MCP run has no public way to prevent it.
  2. **Two batch policies:** D3 checks `Application.isBatchMode` itself (`DevFeatureBuildCheck.cs:27`, `:34`, `:44`); D2 does not (`POIEditorRigBuildCheck.cs:23`).
  3. **The guard covers one assembly.** `TestDialogGuard` is a `[SetUpFixture]` of `TileStories.Editor.Tests` (its own header, `:5-8`). `TileStories.Editor.Tests.Live` (the fixtures that `EnterPlayMode`), `TileStories.LivingRoom.Editor.Tests` and both PlayMode assemblies have none (by reading: the only other set-up fixtures are the fixed-frame ones). D1 fires at `ExitingEditMode` in those runs if the scene's rig holds markers.
  4. **The seams are statics** (`Responder`, `ShowPopups`): a domain reload (entering Play Mode, a recompile) resets them to "show the dialog" (by reading).
  5. **`ShowPopups` is internal:** an MCP script sets it by reflection (memory `unity-mcp-editornotice-dialog-freeze`).
  6. **The scan's roots are a hand list** (`PoiEditor/Editor/EditorPaths.cs:12-16`): a new domain's `Editor/` or an app's is unscanned until someone adds it. It does not look for file panels, scene-save prompts or `TestRunnerApi.Execute`.
  7. **No pre-run check** of the open scene or of the rig.
  8. **A validation report is a popup on load** (N4): the wrong kind for a standing state.

## 3. Readiness checks that belong on tab 9 as passive rows

| Today | Becomes (tab 9) | The modal / notice afterwards |
|---|---|---|
| N4 config validation on load (`WallConfigChecks.All`) | 9.6, one line per finding, link to its row; ⚠ n on the tab | **Notice removed.** A standing state is a row, not a message; this alone ends the `ShowPopups`-around-`LoadConfig` workaround |
| B1 the bake's validator findings (errors, warnings) | 9.6 (errors) · 9.4 (credits, licences: warnings); computed by `WallDataValidator` without a build | The build still fails on an error, with the same names |
| B2 time file does not parse | 9.6 | same |
| N3 a document did not load · N2's id rule | 9.6 | N2 / N3 stay as the click's result |
| D2 stand-in markers at build · B3 | 9.7 "Stand-in markers in the scene: n (m moved, unsaved edits)" + action **Save and clear** | **D2 stays**, last line of defence: a real decision (save, clear, or stop) |
| D1 the same before Play | the same 9.7 line (and the toolbar's rig count) | D1 stays |
| D3 developer-only switches ON | 9.7 "Developer-only switches ON: n", each a link to its switch | **D3 stays** (Build anyway is a real decision) |
| N12 no rig anchor in the scene | 9.1 "The scene holds the placement anchor" | N12 stays as the click's result |
| The open scene: unsaved, Untitled | 9.7 | Unity's U1 stays Unity's |
| 0.2 ⚠ n empty · 8.1 Ready for visitors · 8.3 · 5.1 review · 3.3.6 warnings · 3.1.5 budget · 5.5 meter · 5.6 | 9.2-9.5 | none (already passive) |

- Not publish checks (stay as they are): D4-D10 (edit decisions), N1, N5-N11, N13.
- Mechanism: each check is declared once by its owner (`check` on the home row; in code a `ReadinessCheck` = id, home row, severity, count, items by name). Tab 9, the build gates and a batch build's log read the same list: one source for "seen before pressing Build", "asked at Build", "logged in batch".

## 4. One policy for automation

- **One switch: `EditorAutomation.Unattended`** (new, public, in `PoiEditor/Editor/Popups/`). True when any of: `Application.isBatchMode` · a run started by a test guard · `EditorAutomation.Begin("mcp")` was called (kept in `SessionState`, so it survives domain reloads and dies with the Editor) · the environment variable `TILESTORIES_UNATTENDED=1`.
- **Under Unattended:**
  - `EditorDecision.Ask` shows nothing and returns the question's **safe default**, declared on the request (`SafeDefault`, Cancel unless stated): nothing is deleted, saved, cleared or reloaded. It logs one line: `[EditorDecision] unattended: "<title>" -> Cancel`.
  - `EditorNotice` opens no popup and logs `[EditorNotice] <title>: <message>`; the queue stays readable (as today under `ShowPopups = false`).
  - `EditorPopup.Show` opens nothing unless a test asks for it.
  - A file pick (`EditorFilePicker`, the new and only caller of `OpenFilePanel` / `OpenFolderPanel`) returns "nothing picked" and logs.
  - Build gates: Cancel = `BuildFailedException` naming the reason (stand-ins in the scene; a developer switch ON). A build never ships editor content and never clears the rig by itself. D3's own batch branch goes; an explicit `-allowDevSwitches` argument keeps today's warn-and-build for the device build.
  - Play gate: Cancel = Play Mode not entered + one error line. The pre-run check below makes this unreachable in a normal run.
- **Seams stay:** `EditorDecision.Responder` (a test clicks a button) and `EditorNotice.ShowPopups` (a test shows a real popup) override the default. Order: Responder → Unattended → the real dialog.
- **Who turns it on:**
  - Tests: one shared guard source compiled into **every** test assembly (EditMode, Live, LivingRoom, both PlayMode), re-armed after a domain reload (`[InitializeOnLoad]` reading the `SessionState` flag).
  - MCP: the first call of a session is `EditorAutomation.Begin("mcp")` (a menu item `TileStories/Automation/Unattended` as well); a chip in the POI Editor's toolbar says "Unattended: questions answer Cancel" with a button to end it, so the developer is never surprised by a silent Editor.
  - Batch: automatic.
- **`EditorAutomation.Preflight()`** (one call before any run, Play or build; returns one text line; the skills `unity-test-run` §1 and `device-session` call it):
  - the active scene has no path (Untitled) → open the wall's saved scene (`Assets/Apps/LivingRoom/LivingRoomScene.unity`, from the wall picker's wall); authored data is in the JSON documents, an Untitled scene holds none;
  - a saved scene with unsaved changes → refuse, say which scene (never save it: the rig's stand-ins would be saved with it);
  - the rig holds markers → refuse, say how many (never clear: unsaved moves);
  - delete leftover `Assets/InitTestScene*.unity`; close every `EditorPopup`; a test job running or a compile → refuse.
- **Guard tests** (in `TestKit/EditMode/Guards/`):
  - `NoRawModalTests`: scans every `.cs` under `Assets/Framework` and `Assets/Apps` (the folders, not a list of roots; `/Tests/` and `Plugins` out) for `DisplayDialog(Complex)?`, `DisplayCancelableProgressBar`, `Open(File|Folder)Panel`, `Save(File|Folder)Panel`, `SaveCurrentModifiedScenesIfUserWantsTo`, `SaveModifiedSceneIfUserWantsTo`, `ShowModal`, `PopupWindow.Show`, `: PopupWindowContent`. Allowed in exactly two files: `Popups/EditorDecision.cs`, `Popups/EditorFilePicker.cs`. Not vacuous: asserts the two files do contain the calls and that a planted file in a temp folder is reported. Replaces the scan in `EditorDecisionTests.cs:111-129`.
  - `NoChainedTestRunsTests`: `TestRunnerApi` + `.Execute(` appears nowhere under `Assets/` (`TestRunRecorderHooks.cs:35` only registers callbacks).
  - `EveryTestAssembly_HasTheAutomationGuard`: every `*.asmdef` with a test reference contains the shared guard.
  - `Unattended_EveryDecisionReturnsItsSafeDefault`: for each registered question (D1-D10 by id), Unattended on, no Responder: the answer is the safe default, nothing changed on disk or in the scene, one log line.
  - `Unattended_SurvivesADomainReload` (Live assembly): enter and leave Play Mode, the flag is still on.
  - Keep: one real test per button with a Responder (skill §5).

## 5. Known blockers and their fix

| Blocker (memory) | Cause | Fix |
|---|---|---|
| `EditorNotice.ShowPopups = false` needed around `LoadConfig` | N4: the validation report queued on every load (`ConfigValidation.cs:45`), an internal static set by reflection | (1) N4 becomes tab 9.6's rows: no notice on load. (2) Unattended silences and logs every notice. (3) The switch is public. The reflection step leaves the skills |
| Chained `TestRunnerApi` runs pop "Scene(s) Have Been Modified: Untitled" | A run replaces the active scene; a modified Untitled scene makes Unity ask (U1) | (1) `NoChainedTestRunsTests`: runs only through MCP `run_tests`. (2) `Preflight()` opens the saved scene before a run, so no Untitled scene is ever the active one |
| An Untitled scene stalls an MCP test run until Unity is in front | U2 | `Preflight()` as the one step of `unity-test-run` §1; it replaces the manual "a saved scene open" line. An `[InitializeOnLoad]` check also logs one warning when the Editor starts on an Untitled scene |
| A stalled MCP call with no error ("assume a modal") | D1-D10 reached from a driven click, a reload or a Play / build gate | `EditorAutomation.Begin("mcp")` at session start: every question answers its safe default and logs it; the agent reads the log line instead of asking the developer to click |
| A PlayMode or Live run started with markers in the rig (by reading) | D1 at `ExitingEditMode`, no guard in those assemblies | The shared guard in every test assembly + `Preflight()` refusing a populated rig |
| A device build from MCP or batch with a populated rig | D2 has no batch branch | Unattended → the build fails with the reason; 9.7 shows it before Build is pressed |
| `get_test_job` raises Unity | the MCP server's focus nudge | unchanged: wait on the Editor log's `[TestRun] ended` |

- Order of work: `EditorAutomation` + `Preflight()` + the guard tests = one small round before M2a (no visitor-facing change, no index change); N4 → 9.6 and the 9.7 lines with tab 9 in M2c.
