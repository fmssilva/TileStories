# A4 · The Editor index against the future (planned, not built)

Auditor 4 of 5. Scope: every Editor tab, section, row or option that is **planned but not built**: the merge plan's rounds P3-P7, the maps in `lab_src/`, the research (EFFECTS_ORGANISATION, MEDIA_SOURCING, R1-R6), the organisation mock's `DB`, the two approval pages, and the post-merge features the research names. Read only, 2026-11-17.

**Paths used below:**
- `IDX` = `lab_src/EDITOR_INDEX.md` (v1);
- `PLAN` = `../_4.2_Lab_Merge_Plan.md`;
- `EFF` = `research/EFFECTS_ORGANISATION.md`;
- `MS` = `research/MEDIA_SOURCING.md`;
- `R1`-`R6` = `research/R*.md`;
- `SCR`, `BLK`, `MED`, `CMP`, `THM`, `VOI`, `LM`, `STA`, `DR` = `lab_src/SCREENS_MAP.md`, `BLOCKS_MAP.md`, `MEDIA_MAP.md`, `COMPONENT_MAP.md`, `THEME_MAP.md`, `VOICE_MAP.md`, `LANG_MOTION_MAP.md`, `STATE_MAP.md`, `DESIGN_REVIEW.md`;
- `M` = `design_review/media_org/media_org_mock.html`.

**Method.** Each item was run through IDX §3's decision tree exactly as written (steps 1-10, `IDX:346-381`): the first yes wins. That node was then compared with IDX's §0 tree (`IDX:37-79`) and §4 tables (`IDX:414-517`).

**Verdicts:**
- **OK:** the tree and the tables agree.
- **OK\*:** the tree gives a node, but the node's "Owns" text does not name the item. Add the words; no new node is needed.
- **MISSING:** no node fits.
- **AMBIGUOUS:** the tree allows 2 or more nodes. The table names them and the question that fails to separate them.
- **MISPLACED:** the index places it, but its own rule says elsewhere.
- **CONFLICT:** two accepted sources disagree. That is a call and the index, the tree and the tables, or a planning document a builder will read and the index ("stale").

---

## A · Coverage table

### A.1 · P3 · Components (plan `PLAN:79`, CMP §2, §5)

| # | Item (source) | Tree → node | Index table | Verdict |
|---|---|---|---|---|
| 1 | Component registry: button, icon button, chip, segmented, switch, slider, list, tile, panel, sheet, top bar, dialog, toast and banner, badge, progress, bubble, choice, type roles, states, each with options, demo and Aa (`CMP:176-200`, `:396`; call 17) | 6 → App › Design system | 1.2 (`IDX:419`) | OK |
| 2 | "Additions for the ThemeAsset": the list of PROPOSED tokens and options the developer approves (`PLAN:40`, `CMP:395`) | 3 (a developer tool) → "the owning tab's Preview & Test". App has no Preview & Test node. | not named | MISSING |
| 3 | Card-only components kept from B: Open Row, Page foot, Section opener, Block frame, Locate pin, Picture viewer, Media frame, Mini player (`CMP:206-219`) | 6 offers both "a card part → Detail Card" and "the UI components → App › Design system" | split across 4.1, 4.3, 4.4, 4.6 and 5.2, with no stated rule | AMBIGUOUS. Failing question: step 6 does not say which wins for a UI component used only inside cards. |
| 4 | The guide's own UI parts: the Guide Dock composite and its panel style, talk button, captions and teleprompter, spotlight, demo hand, read-along highlight, beat card, tour end (`CMP:220-237`; P3.4 `CMP:399`) | 6 → Design system (a UI component), or §1.1 q2 "the mascot → Guide" | 7.1 "speech on screen", 7.2 "guide panel" (`IDX:501-502`) | AMBIGUOUS. Failing question: is a guide-only UI part a "UI component" or "the mascot's"? |
| 5 | The ✦ guide button component (icon star / face / word, side, Azu beside, tour ring), placed in the action bar's Azu slot; "Azu stands on the wall only during a tour" (call 11 `PLAN:190`; `CMP:221`, `:414`; `SCR:463`) | 6 → 1.2, or 10 → 1.3 Main AR ("Azu mascot / button / off"), or 7.2 "ways in" | not named | AMBIGUOUS. Three nodes; nothing separates the component's look, its placement and what its menu offers. |
| 6 | The reach test and the literal ratchet (`PLAN:79`) | 1 → code | -- | OK |
| 7 | Motion style per audience, standard / expressive (`LM:351`; `THM:361`) | 10 → App › Profiles (a named pick per audience) | 1.1 | OK |

### A.2 · P4.0 · Effects foundation (plan `PLAN:80`, R5 §4, EFF §1-§8)

| # | Item (source) | Tree → node | Index table | Verdict |
|---|---|---|---|---|
| 8 | The effect definition's shape: declared knobs, Calm / Reduced, cost class, default cue (`R5:194-209`) | 1 → code | §2.1 layer 1 | OK |
| 9 | Marker-family looks: pulse, halo, ripple, beacon (`R5:322`) | 6 → Global Scene › Markers | 2.4 | OK |
| 10 | Point styles and region looks as named looks (`SCR:124-128`, `:147-150`) | 6 → 2.4 | 2.4 (`IDX:434`) | OK |
| 11 | On-tap styles as named looks | 6 → App › Screens › On tap | 1.3 (D3) | CONFLICT (stale). SCR's P4.2 rows put them in **Global Scene › On-tap styles** (`SCR:204-210`). R5 puts them in **Library › On-tap styles** (`R5:318`). |
| 12 | Wall Life kinds' presets: "Bird crossing", "Cloth in the wind", "Door swings open" (`R5:320`; `PLAN:80`) | 6 → which domain? Wall Life is a media kind only if DC29 is settled. | not named (DC29 open, `IDX:698`) | AMBIGUOUS: 2.4 (drawn on the wall) or 5.2 (a wall effect). |
| 13 | Wall Life rows, the uses: anchor, trigger, delay, every (`SCR:168-172`) | 8 / 9 → Places › On the wall | 3.1, 3.2, 3.3.5 (`IDX:613`, `:620`) | CONFLICT (stale). SCR's P4.3 rows put the wall's rows in **Global Scene › Wall Life** (`SCR:168`). |
| 14 | Wall Life "Trigger now", "show regions" (LAB) (`SCR:168-172`) | 3 → "the owning tab's Preview & Test". Places has none. | -- | MISSING |
| 15 | Level-scope uses: the level table's Effects column, reveal 0-2 s (`R5:231`, `:324`; `SCR:149`) | 10 → Global Scene | 2.2 (names marker, region and On-tap picks only) | OK\* |
| 16 | The wall reveal ("Tiles turn in", "Glaze sweep") versus the marker's intro / `MarkerRevealEffect` (`R5:334`; `SCR:154`) | 6 → 5.2 (a wall effect) or 2.4 (a marker look) | not named | AMBIGUOUS. One word, "reveal", names two things. |
| 17 | Effects with no file (glint, particles, window light, ambient light, dust motes, "1 November morning") as instances. They are components too (`EFF:195`, §8.17). The mock stores them as a Media here with `component: null` (`M:398`, `:401`, `:404`). | 8 asks "a file, or a file plus…", so a fileless effect fails it. 9 → Places, but in which foldout: Media (component home) or On the wall (use)? | not named | AMBIGUOUS |
| 18 | App policy: showcase at once, loops in view, device tier, battery saver, lower the phone, freeze the frame (`EFF:126-130`; `M:233`) | 10 → App | 1.5 (`IDX:422`) | OK |
| 19 | `EffectDefaults.effects_enabled` ("marker effects On") (`R5:323`) | 10 → Global Scene (every marker) or App › Effects (R5) | not named | AMBIGUOUS: 2.4 or 1.5 |
| 20 | The App-scope `transition` family: the card's arrival, the dim behind the card; X1 "the chrome steps back" (`R5:198`, `:229`; `DR:107`) | 6 → Detail Card › Motion and edges (a card part), or 1.2 depth and motion | not named | AMBIGUOUS |
| 21 | One cue list, including Button, time / date, gestures (`R5:264-281`; `M:431-442`) | 1 → code | help in "When" | OK |
| 22 | "Everything on this wall" and the budget check (`R5:345`, `:433`) | 3.1 V4 | 3.1 | OK |
| 23 | Framework looks are versioned: "base updated: review" on wall variants (`R5:467`) | 6 → each look's domain | not named | OK\* |

### A.3 · P4 · World and App screens (plan `PLAN:81`, SCR §1-§6)

| # | Item (source) | Tree → node | Index table | Verdict |
|---|---|---|---|---|
| 24 | Start: loading lines (`SCR:223`) | 10 → App › Screens | 1.3 | OK |
| 25 | Onboarding and the Choose page (ask look, who, time, interests; one question per page), against the guidance's First pages (launch, order, skip) (`SCR:244-246`, `:465`, `:542-543`) | 10 → 1.3 Onboarding, or Guide 7.4 "first pages" | both (`IDX:420`, `:504`) | AMBIGUOUS. One flow in two homes, and the split is not stated. |
| 26 | Main AR rows: search place, filter, mini-map, Near, action bar, Help, Pointing (`SCR:266-273`) | 10 → 1.3 | 1.3 | OK |
| 27 | Search "places / places and questions", with questions handed to Ask (`SCR:537-539`) | 10 → 1.3 (the field on the main screen) or 2.6 (owns "the Search box … component", `IDX:436`) | both | AMBIGUOUS |
| 28 | The coach mark, a guidance item placed on the main screen (`SCR:269`, `:470`) | 4 / 10 → Guide 7.4, or 1.3 › Help | both | AMBIGUOUS |
| 29 | Explore sections (Places, Tours, Games, Moments, Wall layers) and their defaults (`SCR:290`, `:529-531`) | 10 → 1.3 Explore menu | 1.3 | CONFLICT (stale). SCR decision 11 folds the Experiences tables into **App › Explore** (`SCR:289-291`, `:540`). D7 made them a tab. |
| 30 | Settings and You: five areas plus The guide; Downloads, Detail level, Sound of the place (`SCR:307-309`; `R3:175-176`, `:279`) | 2 → 1.3 Settings and You | 1.3 | OK |
| 31 | You: stats, saved places (`SCR:313-322`) | 10 → 1.3 | 1.3 "Settings and You" | OK |
| 32 | Coming soon: badge, line and page text per audience, plus the card's `soon` state (`SCR:333`, `:532`; call 14) | 10 → 1.3 On tap, and 6 / 10 → 4.6 "Loading and states" | 1.3 (`IDX:420`) and 4.6, unsplit | AMBIGUOUS |
| 33 | Per-audience UI words (`D.app.soon.{adults, children}`, `SCR:328`) | 4 → "on its element's Aa, every language". Aa has no audience dimension, and 3.3.9 is per place only. | -- | MISSING (a rule) |
| 34 | The album and the sticker: App › Album on for Playful / every look / off; the sets; the previews; Collect as its face; collectible 3D tiles (`SCR:338-351`, `:544`; call 14, call 16; `R3:160`) | 10 → App › Screens (the screen). The sets of places are "across places … with a goal", which IDX §0 gives to Experiences (`IDX:71`). | not named anywhere | MISSING |
| 35 | Status levels: the 5-step condition scale and rings, also read by the Status block (`SCR:140`; `component_options.html` F23 / F30) | E7 / 10 → Global Scene | 2.4 names badge and outline tables only | OK\* |
| 36 | The Scene view: the Phone \| Scene switch; Wall, Style, Precision and Life modes; drawing tools; handles for a model's offset, Then & now's corners and Wall Life anchors; "✦ Add effect" (`SCR:523-525`; `R3:277`; `R5:402-414`; call 14) | 3 → "the owning tab's Preview & Test". It writes Places data, and Places has no Preview & Test. | not in "Outside the tabs" (`IDX:81`) | MISSING |
| 37 | Lab walls: B's two pictures, `LAB.wall` (`SCR:102`, `:513`) | 3 → 2.7, 4.0, 7.6, or the preview bar (`THM:410`) | -- | AMBIGUOUS |
| 38 | Alignment error 0-8 cm (LAB) (`SCR:108`) | 3 → 2.7 | 2.7 | OK |
| 39 | App › On tap behaviour: off screen, keep inside, card yields (`SCR:208`) | 10 → 1.3 On tap | 1.3 | OK |

### A.4 · P5 · Media components (plan `PLAN:82`, MED §2)

| # | Item (source) | Tree → node | Index table | Verdict |
|---|---|---|---|---|
| 40 | `model_3d`'s fields: model, fallback, fit, auto_spin, rotate / zoom / move, start_yaw, moments (→ Animations), title, on_wall, offset / scale / height, rise. Also 360's start_heading and look (`MED:129-143`, `:165-167`) | 6 (a named way the kind looks: "3D viewer · Kids" shows controls and defaults, `M:342-345`), 8 (the component's configuration, D9), or 9 (placement on the wall) all claim fit, auto-spin, rotate and scale | 3.3.4 says "configuration", 5.2 says "shown controls, … defaults", 3.3.5 says "Media here" | AMBIGUOUS. Also stale: MED still says "Card tab › the 3D Model kind … Specific Marker › the POI's 3D Model block" (`MED:152`). |
| 41 | "Show it on the wall" (`on_wall`), default On (call 14 `PLAN:216`; `MED:141`) | 8 (component configuration) or a link between surfaces, "an action of a use" (`EFF:163`) | not named | AMBIGUOUS |
| 42 | The rise: Off by default, On for showcase places; `rise: none \| <world_object look>` (`MED:143`, `:328`; `R5:305`) | 6 → 5.2 (the look); 8 / 9 → 3.3.5 (the pick) | implied | OK |
| 43 | Compare's `corners` and `wall_picture` (`MED:183-185`; `R5:306` "stay placement") | 9 → Places, either 3.3.4 (component) or 3.3.5 (use) | not named | AMBIGUOUS |
| 44 | Gallery look (Peek strip / One at a time / Grid / Filmstrip / Stack), marks, "from"; the Picture viewer's Counter (`MED:195-197`) | DC19 sends switches to 4.6 and look values to 5.2. Is Counter a switch or a look value? | 4.6 and 5.2 | AMBIGUOUS |
| 45 | Hero depth layers: depth on / off per hero, layers, drift (`MED:203-208`; call 11) | the layer files → 3.3.4; depth on / off → 3.3.7 Header; drift → 4.4 (`R5:307`) | 3.3.7 | OK |
| 46 | Azu's 3D portrait in the disc; the dock's face per look (`MED:209-213`) | 10 → Guide 7.1 | 7.1 | OK |

### A.5 · P5.3 · Media Library v0 (plan `PLAN:83`, R3 §4, MS §3)

| # | Item (source) | Tree → node | Index table | Verdict |
|---|---|---|---|---|
| 47 | `D.media` records: provenance, licence, AI record, evidence, LODs, still, label, review, pack tier | 8 → the place's Media | 3.3.4 (`IDX:452`) | CONFLICT (stale). The plan row says "in the Library tab" (`PLAN:83`). R3 and MS say "a Media tab (Library, Review, …)" (`R3:247-271`, `MS:70`). |
| 48 | Accessibility fields: alt text, captions and transcript per language, audio description (`R3:197-199`, `:258`) | 4 → the record's fields | 3.3.4's list omits them | OK\* |
| 49 | The Reconstruction label component and the "How we know" sheet, used on the card, the wall, full screen and shared photos (`PLAN:83`; `R3:363-365`) | 6 / 10 → 1.2 (an app-wide component) or 4.6 (like the Term page) | not named | AMBIGUOUS |
| 50 | The label rules (first view, certainty on demand), the AI disclosure words, and the generated credits page (R3 Media tab › "Labels and credits", `R3:269-270`; `EFF:135`) | no step fits a wall-wide or app-wide disclosure rule set | -- | MISSING |
| 51 | The review queue (In review, oldest first, checklist), and Approve / Reject / Retire (`R3:262-264`, `:282-305`) | V2 (5.1) plus the record (3.3.4) | 5.1, 3.3.4 | OK |
| 52 | Second reviewer: Off, On for institutions (`EFF:134`; `MS:79`) | 10 → App (every wall) | 1.5 omits it | OK\* |
| 53 | The media "Ready for visitors" line for one wall (`PLAN:83`; `R3:378`) | 5.1 (a view), 3.1 (the wall) or 8.1 (Ready for visitors per language) | -- | AMBIGUOUS |
| 54 | Packs and offline per wall: each tier's bytes against its budget, the largest assets, missing stills, Build pack, Simulate offline; the pack meter (`PLAN:83`; `R3:233-241`, `:267-268`) | 10: a pack's users are one wall, in the media domain → Library (per wall). Only the tier budget rules are app policy. | 1.5 Policy owns "packs and the pack meter (P5.3)" (`IDX:422`) | MISPLACED. Also a CONFLICT with `PLAN:83` ("the pack meter … in the Library tab"). |
| 55 | Library Preview & Test (LAB): device tier, battery saver, offline, slow network, Reduce Motion, Calm (`R3:271`) | 3 → "the owning tab's Preview & Test". Library has none, and these act on every tab. | -- | MISSING |
| 56 | Languages & Terms › Ready for visitors gains alt text, captions and transcripts N of M (`R3:280`) | 8.1 | 8.1 | OK |

### A.6 · P6 · The Detail Card blocks (plan `PLAN:84`, BLK §4-§5)

| # | Item (source) | Tree → node | Index table | Verdict |
|---|---|---|---|---|
| 57 | Block registry, shared rows (label Auto, Open Row words, emphasis, the tap rule), `parts` (`BLK:378`) | 10 → 4.3 / 3.3.7 | 4.3, 3.3.7 | OK |
| 58 | One `inline` kind with five patterns (call 16) | 6 → 4.3 Block layouts | 4.3 | OK |
| 59 | Knowledge Check's own `questions` and `explanation` (`BLK:157`, `:381`) | 4 → "its content field": the block's (3.3.7) or the place's bank (3.3.8, D12) | 3.3.8 owns "the place's one question bank" | AMBIGUOUS. It contradicts D12's "one bank" unless the block reads the bank. |
| 60 | Knowledge Check "Try again On for Family only (an audience pick)" (call 16; `BLK:430`) | 10 → 1.1 Profiles ("named picks", "any domain's look by name") or 4.3 (the kind's option) | -- | AMBIGUOUS. 1.1 covers looks, not kind options. |
| 61 | The hero's `video_loop`; video captions and transcript; look-closer pins on a model (`R3:153`, `:157`, `:403`) | 8 → 3.3.4; cells → 3.3.7 | 3.3.4, 3.3.7 | OK |
| 62 | The `today_map` block kind (static / bridge) against "Today's map", the wall overlay (`BLK:162`; `IDX:399`) | -- | glossary silent | CONFLICT (a word) |
| 63 | Sources block items as the evidence for "How we know": "one list of sources, not two" (`R3:209`) | 4 → the POI's Sources block, but a wall-home or route-home media item has no POI | -- | AMBIGUOUS |
| 64 | P7: archive, README, handoff (`PLAN:85`) | no Editor row | -- | OK (n/a) |
| 65 | The token Worker for live answers, later Ask's loop (`PLAN:109-113`; call 5) | 10 → Guide 7.5 "the engine" (guess) | 7.5 | OK (guess) |

### A.7 · After the merge (the 13 named features, plus what the research adds)

| # | Item (source) | Tree → node | Index table | Verdict |
|---|---|---|---|---|
| 66 | **Generation jobs:** `MediaJob` (type, provider, prompt, inputs, estimate, spent, state, Draft outputs); started from the Library, from a home's "Generate…", or by the assistant (`R3:221-231`, `:265-266`, `:274-276`, §4.5) | No step fits authoring work that never ships. Step 3 is "LAB / developer" and step 10's table has no "author tools" row. | -- | MISSING |
| 67 | Providers, "paid jobs ask first", a monthly cap per provider, the spend meter (`EFF:137`; `R3:266`, `:316`) | 10 → App (the spend is per account), but no node | -- | MISSING |
| 68 | **The Claude / MCP assistant:** finds, generates, optimises, checks and places as Drafts; its panel is LAB ONLY; guardrails (`R3:368-393`; `MS:52`) | -- | -- | MISSING |
| 69 | Style bible, prompt templates, golden frames (`R2:332-340`) | -- | -- | MISSING |
| 70 | **The souvenir photo:** the wall with the risen palace and Azu; label and credit drawn in; face blur; never uploaded by default (`R3:159`; `EFF:135`; `R6:367-369`) | 10 → 1.3 Capture and share | 1.3 (planned) | OK. The label and credit rules depend on #50. |
| 71 | **The period sound bed:** bells, river, market; sound zones with a radius; Off until chosen; ducked under Azu (`R3:161`; `R6:292-299`; `R5:336`; `EFF:138`) | files → 3.2 / 3.1 Media; the look → 5.2; the use → On the wall; the visitor's row → 1.3. The ducking rule → 1.4 or 7.2? | 1.4 never owns the guide's music; 7.2 owns ducking for the guide's music only | AMBIGUOUS |
| 72 | **Time of day:** presets ("1 November morning", "festival night"), "lit like now", day / dusk / night photo crossfade, the time / date cue (`R3:162`; `R6:280-290`; `R5:335`) | looks → 5.2; uses → 3.1; photos → 3.1 Media. The Lab clock that previews time cues is "Today is" in Guide 7.6 (`IDX:506`), but it acts on every tab. | 7.6 only | AMBIGUOUS. "Time" also collides with the visit's Time (Quick / Classic / Deep). |
| 73 | **Portals:** the portal kind, "Portal · Basic" and "Portal · Before 1755", the component, the cue Point at, the fallback to 360 (`R6:245-254`; `M:318`, `:352-353`, `:406`) | 1 / 6 / 8 / 9 → code, 5.2, 3.3.4, 3.3.5 | yes | OK |
| 74 | **Shared moments:** two visitors see the same rising; a wall event on 1 November; reactions left at a place (`R3:165`) | Experiences › Moments is "visitor-started" (D11). There is no node for scheduled or shared moments, reactions, moderation or the server. | -- | MISSING |
| 75 | **Hand gestures:** Hand lens O, Point at, each with a framework fallback (`M:440-441`; `EFF:180`) | the cues → code. Whether hand tracking is used → 1.5 Policy or 1.3 Settings (step 2, if the visitor may turn it off)? | -- | AMBIGUOUS |
| 76 | **Today's map** (`IDX:399`; `M:356-357`, `:393`) | worked example 13 | yes | OK |
| 77 | **Wall Kits:** three framework kits, App's "default Wall Kit", "Start from a kit" on the wall, "Compare with the kit", the "from Kit" tag (`EFF:113`; `R5:229`, `:341-344`, `:414`) | 7: "a ready-made arrangement, copied when applied" → **Detail Card › Templates** (E2) | 5.4 Library (`IDX:484`) | CONFLICT. The tree and the table disagree. Also unclear: the kit's level (framework / app against a per-wall Library) and where "Start from a kit" sits. |
| 78 | **Partners:** Museu de Lisboa, CHAIA / Évora; reuse terms; referenced as `rights_holder` and source by many records (`EFF:150`; `MS:93`; `R3:202-206`) | 10: used by many records, across walls → App or the wall, media domain. No node. | -- | MISSING |
| 79 | **Licences:** the wall's own rights, meaning the artwork licence for 20th-century and living artists' tiles, and permission to scan a listed monument (`EFF:155`; `R6:373-388`) | 10 → Places › the wall | 3.1 omits it | OK\* |
| 80 | **The field test:** three walls; measured lock, error and drift; its decisions (a fine-lock only where drift shows) (`R6:452-511`; `EFF:147`) | 3 → "the owning tab's Preview & Test": 2.7 (Global Scene) or Places (has none); the results are per wall | 2.7 "measured alignment error" | AMBIGUOUS |
| 81 | GPS unlock radius; a QR code at each wall (`EFF:48`, `:121`) | 9 → Places | 3.1 omits them | OK\* |
| 82 | Image fine-lock reference photos per panel, with light condition and review date (`EFF:45`; `R6:445-448`) | 8 (a file → Media) or the wall's tracking record (3.1 "reference photo") | -- | AMBIGUOUS |
| 83 | A safe standing spot per wall or per facade effect; the guide says where to stand (`R6:338-340`, `:446`) | 9 → Places | 3.1 omits it | OK\* |
| 84 | Minimum device tier per effect; "Unity only" rows (`R6:441-448`; `M:362-394` `min_tier`) | 1 → code | help | OK |
| 85 | Google's Geospatial privacy text (`R6:362-364`), only if Geospatial is used | 4 → Aa on its screen | -- | OK |
| 86 | Period scenes in 3D, splats, the tile-grid dissolve (`R3:151`, `:163`, `:166`) | 8 / 6 → 3.3.4, 5.2 | yes | OK |
| 87 | "Place it in your room": the `in_room` control, a scale preset, opened from Explore (`R3:158`; `EFF:138`; `M:343`, `:373`) | 6 → 5.2 (a shown control); 10 → 1.3 Explore entry | not named | OK\* |

### A.8 · Cross-cutting planned items (the mock and the EFFECTS decisions)

| # | Item (source) | Tree → node | Index table | Verdict |
|---|---|---|---|---|
| 88 | A game page's own media ("a game page holds panels the same way", `M:459`; EFF §7 "an experience page") | 8 lists "the place …, a route, the Guide, or App". There is no game. | 6.2 has no Media; 5.1's homes omit Games | MISSING |
| 89 | A quiz question about several places ("Which building survived 1755?", choices = POIs, `M:460-461`) | 4 → its content field. Lowest owner: the wall, so the game. | 6.2 never owns questions (→ POI bank, `IDX:492`) | CONFLICT |
| 90 | A route that crosses walls (`M:451-455`) | 10 → App: 1.6 "App-level routes (links)" or 6.1 (worked example 6, `IDX:392`) | both | AMBIGUOUS |
| 91 | App-level looks: "an App Library (elements, components, presets) … only with several walls" (`EFF:110`; `M:235`) | 6 → "at the wall or higher", but no node holds app-level looks | 1.6 holds App media only | MISSING |
| 92 | Links between surfaces, actions of a use ("Show it on the wall", "See the windows open"): a link stores its own look and counts against the budget while open (`EFF:163`, `:192`; `M:419`, `:428`) | -- | never mentioned | MISSING |
| 93 | The Guide's Media foldout: "Each place has a Media foldout (the wall, a zone, a POI, a route, the Guide)" (call 19 `PLAN:253`) | 8 → "the Guide" | Guide §0 and 4.7 have no Media node (`IDX:75-77`, `:499-507`) | CONFLICT |
| 94 | Restyle, the wall repainted (engraving / watercolour / night) (`M:314`, `:350`, `:383`) | 1 / 6 / 8 → code, 5.2, 3.1 Media | yes | OK |
| 95 | The word "look" names three things: the theme's Premium / Playful (`THM:356`), a named look of one kind (`IDX:329`), and Restyle's art-style picker (`M:383`) | -- | glossary silent | CONFLICT (a word) |
| 96 | The visitor's interests ("highlight my interests"; Choose asks them): who defines the list? (`SCR:229`, `:298`; `THM:369`) | 2 → the visitor's pick. The author's list is 2.1 categories, 4.7 topics, or 1.1. | -- | AMBIGUOUS |

---

## B · Every non-OK item, with a fix

Fixes are grouped where one change settles several items.

### B.1 · Decision-tree changes (they settle the most items)

| Fix | Settles |
|---|---|
| **New step 2b, "Is it authoring work that never ships to visitors** (a generation job, a provider and its spend, the assistant, a review, a style bible)?" → **Library › Authoring** (new 5.6: Jobs, Providers and spend, Style guide), at the wall, moving to App with several walls. Outputs are always Drafts at their home's Media. The assistant's panel goes **outside the tabs** (LAB ONLY). Keys never enter the Editor. | 66, 67, 68, 69 |
| **Step 3 reworded:** "Is it only a Lab or developer tool? → if it changes what **every** tab shows (Lab walls, the clock "Today is", device tier, battery, offline, slow network, the phone's language or motion), the **preview bar**. Otherwise the owning tab's Preview & Test." Then **add Preview & Test nodes** to Places (3.0: show regions, Trigger now, field-test overlays), Library (5.0) and App (1.0: Additions for the ThemeAsset), or state that those tabs use the preview bar. | 2, 14, 37, 55, 72 (clock), 80 |
| **Step 6 gains two lines:** "a UI component used only inside cards and pages → Detail Card (Card Controls, or Blocks for elements); used by any app screen → App › Design system"; "a guide-only UI part (the dock, talk button, captions, spotlight, demo hand, highlight) → Guide, built from 1.2's components, setting only their declared properties". | 3, 4 |
| **Step 7 split:** "a ready-made arrangement of a card, block or page → Detail Card › Templates; of a wall's uses (a **Wall Kit**) → Library › Wall Kits (framework kits read only, the wall's own kits), applied from **Places › the wall › Start from a kit**, with Compare with the kit there". | 77 |
| **Step 8 reworded:** "Is it a media file, or a **media component** (a file or a few plus their configuration, **or a wall effect with no file**, EFF §8.17)? → its home: the place, a route, **a game**, the Guide, or App (several walls)." The same list goes into 5.1's "group by home". | 17, 88 |
| **New sub-question under step 8, "Which part of a media item is it?"**, with the table in B.2. | 40, 41, 43, 44 |

### B.2 · New table: the parts of a media item (for §1.4 or §2.2)

| Part | Home | Examples |
|---|---|---|
| **Content and configuration** (what this one item is) | the component, at its home's Media (D9) | model file, fallback, title, Animations (was `moments`), hotspots / pins, image-tour stops, 360 `start_heading`, `start_yaw`, a gallery's pictures, Compare's two pictures and labels |
| **Presentation** (how its kind is shown; shared and named) | the media look, Library › Media looks (E1) | fit, auto-spin, which controls show (rotate / zoom / move / in room / gyro), a gallery's layout and marks, the viewer's counter, Dragging / Turning the phone, lighting, the rise as a `world_object` look |
| **Placement** (where this showing sits) | the Media here, on its surface (3.3.5, 3.3.7, 6.x) | offset_cm, scale, height_cm, Compare's `corners` and `wall_picture`, the anchor shape, the rephotography standing spot |
| **Links** (one showing opens another) | an action on the **source** Media here, storing its own look and counting against the budget while open (EFF §7, §8.12) | "Show it on the wall" (default On: an action of the card's 3D Media here), "See the windows open" |

### B.3 · New or changed nodes

| Node | What to add | Settles |
|---|---|---|
| **1.3 Screens › Album** (new) | on for Playful / every look / off; the sticker; the previews; Collect is its face on the card (call 16). Its **collections** (sets of places with a goal) go to **Experiences › Games › Collections** (guess), since the Experiences tab is defined as "across places … with a goal" (`IDX:71`). | 34 |
| **Library › Packs** (new 5.5, per wall) | each tier's bytes and budget, the largest assets, missing stills and posters, Build pack (Unity only), Simulate offline (preview bar). **1.5 Policy keeps only** the tier budgets, the "offer before the visit on Wi-Fi" rule and Showcase streaming. Each asset's tier stays in its record (3.3.4). | 54 |
| **Library › Labels, credits and partners** (new, wall; App with several walls) | the label rules (first view, certainty on demand: options with defaults); the partners list (institution, reuse terms, permission files), referenced by records as `rights_holder` / source; the credits view, computed from every shipped record. The disclosure words sit on the label component's Aa (1.2). The credits **screen** is 1.3 › Settings and You › Help and about. | 50, 78 |
| **1.5 Policy** (add rows) | second reviewer (Off; On for institutions); hand tracking and gestures used (On, with the declared fallbacks); the wall-wide kill switch for marker effects (the wall's default stays in 2.4); the social switches for shared moments (reactions on / off, moderation) | 52, 75, 19, 74 |
| **3.1 The wall** (add rows) | **Tracking:** Immersal map, GPS unlock radius, QR code, fine-lock reference photos per panel (with light condition and review date; never shown to visitors, so not Media), field-test results (read only). **Safe standing spot(s).** **Rights and permissions:** artwork licence, scanning permission. **Sources** for wall-home media (guess). | 79, 80, 81, 82, 83, 63 |
| **Guide › Media** (new 7.x) | the Guide's home `media/guide/` (recordings, music tracks), as call 19 requires | 93 |
| **6.2 Games** (amend) | each game's **Media** (home `media/games/<game>/`); **owns** questions about several places (the game's own); never owns a one-place question (→ that place's bank) | 88, 89 |
| **6.3 Moments** (amend) | declared properties "Starts: the visitor / a date (scheduled)" and "Shared" (after the token Worker). Reactions left at a place: **3.3.x POI** on / off (guess). | 74 |
| **1.6 On every wall** (amend) | App-level **looks** too, with "Move to App" for looks. Cross-wall routes are **edited in 6.1** (the app's Experiences); 1.6 lists them read only. | 90, 91 |
| **Outside the tabs** (amend `IDX:81`) | **the Scene view** (the Phone \| Scene switch; LAB in its chrome, Unity's own Scene view in Unity): an editing surface. Every value it writes has its home in Places (shapes, anchors, corners, offsets) or Global Scene (style previews). Add the **assistant panel** (LAB ONLY). | 36, 68 |

### B.4 · Sharper "owns / never owns" sentences

| # | Node | Sentence |
|---|---|---|
| 5 | 1.2 / 1.3 / 7.2 | The ✦ component's look → 1.2. Its slot in the action bar ("Azu: mascot / button / off") → 1.3 Main AR. What its menu offers, and "Azu on the wall only during a tour" → 7.2 (ways in). |
| 12, 16 | 5.2 / 2.4 | "Wall Life kinds and the wall's reveal are wall-effect media kinds: their presets → 5.2 On the wall. A marker's own intro and pulse → 2.4." This settles DC29 and the word "reveal". |
| 15, 35 | 2.2 / 2.4 | 2.2 owns "marker effect picks and reveal timing per level". 2.4 owns "the status levels (the condition scale), which the Status block reads". |
| 20 | 4.4 / 1.2 | "The card's arrival transition and the dim behind it → 4.4. The chrome's step-back and parallax over the camera (X1, X2) → 1.2 depth and motion." |
| 23 | 2.4 / 4.x / 5.2 | Each look shows "based on <framework look> v<n> · base updated: review" (R5 §5.2). |
| 25 | 1.3 / 7.4 | 1.3 Onboarding owns what Choose asks, its layout and "one question per page". 7.4 First pages owns the sequence, launch rules, Skip and memory. |
| 27 | 2.6 / 1.3 | 2.6 owns what search finds (fields, results, synonyms via 8.2, "places / places and questions"). 1.3 owns where the field sits and its shape. Questions handed to Ask are answered by 7.5. |
| 28 | 1.3 | 1.3 Help never owns the coach mark's words, timing or once-only rule (→ 7.4); it shows a link row. |
| 32 | 1.3 / 4.6 | 1.3 On tap owns the badge and the line on the wall. 4.6 Loading and states owns the card's `soon` state (call 14: one page per place). |
| 33 | glossary + §1.2 | "Aa holds each language and, where the element declares audience words, each audience." Per-place audience words stay in 3.3.9. |
| 48 | 3.3.4 | Add alt text, captions, transcripts and audio description per language to the record's list. |
| 49 | 1.2 | The Reconstruction label and the "How we know" sheet are app components (1.2): card, wall, full screen and shared photos all use them. Their content comes from the record (3.3.4). |
| 53 | 5.1 | "Ready for visitors · media" is a line in 5.1 (a view). Per-language words are in 8.1. |
| 59 | 3.3.7 / 3.3.8 | A Knowledge Check block **picks questions from its place's bank** (a declared property), with no copies. A one-off question is added to the bank. |
| 60 | 1.1 | 1.1 owns per-audience picks of **any declared option** (a look or a kind option, such as Try again), shown in V8. |
| 63 | 3.3.7 / 3.1 | A source lives in the Sources block of the place that cites it. A wall-home or route-home media item cites the wall's Sources (3.1). There is one list per owner, never two. |
| 71 | 1.4 | 1.4 owns the one audio mix: the guide's voice ducks the music **and** the sound bed. Each bed's own volume is its look (5.2). |
| 75 | 1.5 | See B.3. A gesture cue's fallback is code. |
| 96 | 4.7 | The visitor's interests are the wall's topics (4.7) (guess: one vocabulary, E7). Choose shows them. |

### B.5 · Glossary (D1) additions

| Word on screen | Means | Not |
|---|---|---|
| **App look** (Premium / Playful) | the theme's look | a named "Look" of one kind (95) |
| **Art style** | Restyle's repaint choice | "Look" (95) |
| **Today's map** | the wall overlay (`TodaysMapKind`) | the **Map block** (`today_map`): rename its visitor name, or say "Map (block)" (62) |
| **Visit length** (Quick / Classic / Deep) | the Time dimension | **Time of day** (a cue and an effect family) (72) |
| **Wall reveal** | the wall's entrance effect | the **marker's intro** (16) |
| **Shared moment** | a moment several visitors see together | the mascot's moments; Animations (74) |
| **Wall Kit** | a copied set of a wall's uses | a Template (77) |
| **Link** | a use's action that opens the same media elsewhere | a copy (92) |

### B.6 · New index section: planning text superseded by v1

Builders read the maps, not only the index. Add a table to IDX §5 or §8, and cite it in every brief:

| Source says | v1 says | # |
|---|---|---|
| SCR P4.2: "On-tap styles defined in Global Scene" (`SCR:204-210`) | App › Screens › On tap (D3) | 11 |
| R5: point styles, region looks, On-tap, Wall Life and Effects in Library sections (`R5:314-328`, `:381-388`) | each in its domain tab (D3) | 11, 12 |
| SCR P4.3: Global Scene › Wall Life holds the wall's rows (`SCR:168`) | Places › the wall / zone › On the wall | 13 |
| SCR decision 11: Experiences tables in App › Explore (`SCR:540`) | the Experiences tab (D7) | 29 |
| MED §2.1 Editor: 3D config in the Card tab kind and the POI's block (`MED:152`); decision 2 (`MED:318`) | the media component (D9) plus B.2's split | 40 |
| PLAN P4.0: "the Library tab's preset half" (`PLAN:80`) | looks in their domains (D3) | 11 |
| PLAN P5.3: `D.media` and the pack meter "in the Library tab" (`PLAN:83`) | records at home (3.3.4); packs → Library › Packs (B.3) | 47, 54 |
| R3 / MS: a seventh tab "Media" with Library, Review, Jobs, Packs, Labels (`R3:247-271`; `MS:70`, `:75`) | Library: 5.1 view, 5.5 Packs, Labels and credits, 5.6 Authoring | 47, 50, 66 |
| R3: "Specific Marker › a block's asset row becomes a picker on the Library" (`R3:274`) | "Add" at the place's Media, plus a Media here cell that points at the component (D13) | 47 |

---

## C · Accepted decisions the index contradicts or forgets

| # | Decision | What the index does | Fix |
|---|---|---|---|
| C1 | Call 19: "Each place has a Media foldout (the wall, a zone, a POI, a route, **the Guide**)" (`PLAN:253`) | The Guide tab has no Media node (`IDX:75-77`, `:499-507`). Games get no Media either. | B.3 Guide › Media; 6.2 Media |
| C2 | EFF §8.4: "Intensity applies on the wall only. In cards and pages, Calm and Reduce Motion pick the variant." (`EFF:180`) | D17 and call 19 list "for media also intensity, placement and cue" with no surface limit (`IDX:192`, `:838`) | D17: "intensity on the wall surface only" |
| C3 | EFF §5.5: variants go one level deep (`EFF:111`) | "Save as a new look…" from an instance (`IDX:193`) can base a variant on a wall variant (depth 2). Silent. | "Save as a new look… copies the changed values onto the same framework base (depth stays 1)" |
| C4 | EFF §5.12, §2: GPS unlock, Immersal, an optional fine-lock, a QR at each wall (`EFF:121`, `:45-48`) | 3.1 names only the Immersal map id and the reference photo | B.3 3.1 Tracking |
| C5 | EFF §5.19: second reviewer Off, On for institutions (`EFF:134`) | absent | B.3 1.5 |
| C6 | EFF §5.20: the Reconstruction tag at first view, "How we know", certainty on demand, the souvenir's label and credit (`EFF:135`) | No node holds the label rules or the credits | B.3 Labels, credits and partners |
| C7 | EFF §5.21 and plan P5.3: packs, and the pack meter in the Library (`EFF:136`; `PLAN:83`) | 1.5 Policy owns packs (`IDX:422`) | B.3 Library › Packs |
| C8 | EFF §5.22: paid jobs ask first, with a monthly cap; the assistant finds and drafts; placing asks (`EFF:137`) | No node | B.1 step 2b |
| C9 | EFF §5.23: the period sound bed Off until chosen; "Place it in your room" in the app (`EFF:138`) | Neither is named. The tree resolves them only partly (71, 87). | B.4 1.4; name "Sound of the place" and "Place it in your room" in 1.3 and 5.2 |
| C10 | EFF §5.3 and M: an App library holds elements, components **and presets** with several walls (`EFF:110`; `M:235`) | 1.6 holds App media only | B.3 1.6 |
| C11 | EFF §5.7: Wall Kits are copied on apply | Tree step 7 then sends kits to Detail Card › Templates, against the table's 5.4 | B.1 step 7 |
| C12 | EFF §7 and §8.12: links between surfaces; a link stores its own look and counts against the budget while open (`EFF:163`, `:192`) | never mentioned | B.2 Links |
| C13 | EFF §8.17: effects with no file are components (`EFF:195`) | step 8 is worded for files only | B.1 step 8 |
| C14 | Call 14: "Show it on the wall" defaults On (`PLAN:216`) | After D9 no node holds this default | B.2: an action on the card's 3D Media here, default On |
| C15 | Call 14: "the album is on in Playful"; call 16: Collect is the album's face (`PLAN:215`, `:229`) | no Album node | B.3 1.3 Album |
| C16 | Call 14: the Phone \| Scene switch, a Lab-only Scene view (`PLAN:215`) | absent from "Outside the tabs" | B.3 Outside the tabs |
| C17 | Call 14: "Coming soon is a card state" (`PLAN:215`) | Coming soon is placed only under App › On tap (`IDX:40`, `:420`) | B.4 #32 |
| C18 | Call 16: "Try again is On for Family only (an audience pick, not a value overridden per point)" (`PLAN:230`; `BLK:430-431`) | 1.1 holds per-audience **looks** only | B.4 #60 |
| C19 | Call 11: "Azu … stands on the wall only during a tour (default)" (`PLAN:190`) | no node names this option | B.4 #5 |
| C20 | Call 18 / EFF §5.8, and plan rows P4.0 / P5.3 ("the Library tab's preset half", "in the Library tab") | D3 notes the change for P4.0 only (`IDX:782`). The plan table and four maps still instruct the old homes. | B.6 |
| C21 | D12, accepted: one question bank per place | The mock's own game owns a cross-place question (`M:460`); Knowledge Check has its own `questions` (`BLK:157`) | B.3 6.2; B.4 #59 |

---

## D · Counts

| Verdict | Items | Count |
|---|---|---|
| OK | 1, 6, 7, 8, 9, 10, 18, 21, 22, 24, 26, 30, 31, 38, 39, 42, 45, 46, 51, 56, 57, 58, 61, 64, 65, 70, 73, 76, 84, 85, 86, 94 | 32 |
| OK\* (a node fits; add the words) | 15, 23, 35, 48, 52, 79, 81, 83, 87 | 9 |
| MISSING | 2, 14, 33, 34, 36, 50, 55, 66, 67, 68, 69, 74, 78, 88, 91, 92 | 16 |
| AMBIGUOUS | 3, 4, 5, 12, 16, 17, 19, 20, 25, 27, 28, 32, 37, 40, 41, 43, 44, 49, 53, 59, 60, 63, 71, 72, 75, 80, 82, 90, 96 | 29 |
| MISPLACED | 54 | 1 |
| CONFLICT | 11, 13, 29, 47 (stale sources); 62, 95 (words); 77, 89, 93 | 9 |
| **Total items** | | **96** |

**Section C:** 21 accepted decisions contradicted or forgotten.

**Fixes:**
- B.1: 6 tree changes;
- B.2: 1 table;
- B.3: 10 node changes;
- B.4: 19 sentences;
- B.5: 8 glossary rows;
- B.6: 9 superseded instructions.

---

## Not checked

- **R1, R2 and R4** were read by their decision and pipeline sections (`R4:223-321`, `R2:313-476`) and their headings, not line by line. R6 was read from §2.6 to §6, and R3 from §3 to §7.
- **`theme_proposals.html` and `component_options.html`** were skimmed by text search for Editor options. They hold component and token options only, all in 1.2, except the F23 / F30 note (item 35).
- **The mock** was read for its `DB` (`M:229-463`) and searched for planned features. Its tab renderers (`M:764-947`) were not re-read.
- **AUDIT_DECISIONS.md** is mostly built (Lab v8): outside this audit's scope. In passing: it drops "Next card peek" (`AUDIT_DECISIONS.md:15`), while IDX 4.1 still lists it. Left to the code auditors.
- **Guesses**, marked in the tables:
  - the Album's collections in Experiences;
  - the interests as the wall's topics;
  - the token Worker under Guide 7.5;
  - reactions per POI;
  - wall-level Sources.
- **Line numbers** are as read on 2026-11-17.
