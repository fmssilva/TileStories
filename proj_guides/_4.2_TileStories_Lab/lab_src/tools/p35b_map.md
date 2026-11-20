# P3.5b survey: the scope bar against today's Lab (read-only, 2026-11-20)

**Read:** `_4.2_Lab_Merge_Plan.md` (§3 row P3.5b :82; §5 calls 20, 21, 23 :270-306); `research/PROFILE_CONTEXT_EDITING.md` v2 (whole); `lab_src/EDITOR_INDEX.md` v2.3.8 (§0, §1.4, §4.0-4.1, §6.0); `EDITOR_MIGRATION_MAP.md` (§3-§6, the earlier P3.5b plan); `PROTOTYPE_STRUCTURE.md`, `STATE_MAP.md`, `README.md` (core set); the code below.
**Measured:** the built page over the running server (`tilestories-lab.html#probe`, built 2026-11-19 22:31), headless Edge, every tab drawn at level 9 with `edDraw` (the self-test's depth; Places holds the open POI, the Ribeira Palace). Script and raw rows: `scratchpad/p35b_map/count_rows.js`, `rows.json`, `classify.py`, `classified.txt`. No repo file was edited; no git write.
Paths are under `lab_src/src/` unless named. "Refs" are grep counts (comments included).

---

## 0 · The short answer

- **Today there is no edit scope.** The profile bar (`editor/kit.js:112-133`) writes the visitor's `P.profile` through `setProfile` (`core/profile.js:68`), the same field the phone's Settings writes (`card/controls.js:150-152`, `phone/settings.js:29-43`). So "the bar and Settings are one profile" (call 21) is already true **for previewing**. What is missing is the scope: every Editor write lands in the base, whatever the bar shows. Only App › Free colours write into the bar's look and mode (`editor/app-tab.js:76-87, 224-232`).
- **Per-profile values exist in 7 separate stores**, each with its own resolver: the theme's look options (picks, components, type, tokens), the app's audience definitions (named picks, `hidden`), `D.words.ov` (audience words), steps' `len` / `skip`, `D.app.times` behaviour flags, the guidance's own columns (`auds`, `aud`, `tourLen`, `perQuick`, `perDeep`, `saysAud`), and the wall's theme override. P3.5b folds them into one record (`{all, by}`) and one resolver.
- **Rows:** 1,437 rows plus 2,446 table cells on 28 drawn nodes. **95 rows are scoped by the study, the index and the migration map; 1,042 declare nothing; 100 nobody classifies** (§2). The biggest unclassified group is the guidance's own per-audience rows (46).
- **None of the nine hand tests passes today.** Test 7 (Check) is the nearest: "stale" exists, in another place and for the whole value (§5).
- **The split:** 8 short rounds (b1 · b2a · b2b · b3 · b4 · b5 · b6 · b7), each one builder session, not the plan's "1-2". The migration map counted 28 source files and 18 tests for P3.5b; with the readers and the guidance found here it is about 45 source files and about 30 test files (§6).
- **7 decisions** for the developer (D1-D7, §6.2). D1 and D2 must be answered before b2a.

---

## 1 · What exists today

### 1.1 · How the Editor writes a value

There is **one Undo capture**, but **no single value write**.

| Path | Where | What it writes | Rows that use it |
|---|---|---|---|
| **The Undo capture** (the "one write point") | `editor/shell.js:26-33`: capture listeners on `#ed` for click / change / input; `edUndoOpen` snapshots `JSON.stringify(D)`, `edUndoClose` → `undoSnap` (`core/undo.js:11`, no label) | nothing itself; makes every Editor change one step | every row |
| **The `@path` controls** (`pseg` / `psel` / `pslider`, `kit.js:104-106`) | `setOpt` (`shell.js:88`) → joiner `setOpt.answer` → `setPath` in `editor/card-tab.js:77-80`; selects `:81-82`; `data-path` typing `:83`; `data-num` drag `:84-85` | `setPath(path, v)` (`core/util.js:11`), then `renderAll(true)` | most declared rows: 1.2's closed choices and component options, `secCfg`, `cardCfg`, `D.guide.*`, `D.guidance.*`, `D.app.audiences.*` |
| **Legacy `setOpt` keys** | `shell.js:88-99` (`cb.`, `motion.`, `o.`, `fx.`, `replay`), `:104-117` (selects, numbers), `:119-124` (`data-text`, `data-field`: story words) | the selected object's field | 4.3-4.4 looks, 3.3.7 block placement, **story words** (`data-field`) |
| **Module joiners on `setOpt.answer`** (8) | `app-tab.js:71` (`wallTheme.*` → `D.wall.theme`), `card/controls.js:106`, `accordion.js:42`, `demo.js:63`, `guidance/editor.js:628, 766, 1256`, `guide/autotour.js:462` | their own keys | 3.1's wall theme, guidance groups, tour words |
| **Module listeners on `#ed`** | ~100 `ed.addEventListener` in ~40 files (19 in `guidance/editor.js`) | direct writes | Free colours (`app-tab.js:224-232`, ↺ `:231`), audience words (`audiences/audiences.js:104-114`: `data-ovt`, `ovh`, `ovback`, `ovok`, `ovrev`, `glen`), lenses (`lenses.js`), Keep / Skip (`guide/tour.js:180-181`), Aa words (`editor/texts.js`), guidance (`guidance/editor.js:749` "Per audience") |

So the migration map's "rows that come for free" (one interception in `card-tab.js`) holds only for `@path` rows. The wall's theme, Free colours, words, Shown and the guidance's columns each need their own call to the new write.

### 1.2 · How profiles already vary values

| Store | Shape today | Written by | Resolved by |
|---|---|---|---|
| **Theme layer: a look option** | `D.theme.knobs[look:playful]`: `picks` {accent cobalt, roundness round, glass solid}, `components` {chip, segmented, choice: fill; iconButton: solid; type: sentence}, `type.displayFont`, token sets per mode (`core/theme.js:304-326`); `look:premium` empty (:301) | Free colours (tokens only); "Display face · Playful" (`app-tab.js:140, 150`). The picks and components have **no Editor row** ("this row applies with Premium", `app-tab.js:47, 54, 188`) | `profileResolve` `:48`; `themeResolve` `theme.js:526-534`; `applyTokens` `:477`; `compLookPick` / `compOpt` `components/registry.js:29-32`; `appFaceOf` `app-tab.js:143` |
| **Audience layer: named picks** | `D.app.audiences.<a>` {look, time, roundness, density, ornaments, mascotLife, character, guidancePreset, hidden} (`core/profile.js:23-26`) | 1.1's table (`app-tab.js:90-102`, + Character `mascot/size.js:20`) | `profile.js:41, 43, 48, 66`; `audiences.js:44-47`; `guidance/catalog.js:305`; `mascot/size.js:9-10` |
| **Audience words** | `D.words.ov[field][aud]` = {text {en, pt}, source, reviewed, basedOn = hash of the whole {en, pt}} (`audiences.js:16-24`) | 3.3.9's coverage table (`audiences.js:73-86`, `ovEditor` :90) | the `L.answer` joiner `audiences.js:26` (Explorer = the base; an unreviewed AI draft never shows) |
| **Blocks hidden per audience** | `D.app.audiences.<a>.hidden = {"b:b_quiz": 1}` (`profile.js:26`) | 3.3.9's "Blocks shown" (`audiences.js:80-81, 107`) | `audiences.js:38, 47` |
| **Steps per visit length** | `step.len` "notquick" / "deep" (seeded `audiences.js:36-37`); `step.skip` (Keep / Skip, `guide/tour.js:177-181`) | 3.3.8's Visit length select (`audiences.js:84, 114`) and Keep row | `stepFits` `audiences.js:38` + joiners `tour.js:184`, `lenses.js`; `saved-place.js:31`; `tour-end.js:259` |
| **Visit-length flags** | `D.app.times.<k>` {minutes, shortTour, deepDive} (`profile.js:28`) | 1.1's time table (`app-tab.js:103-108`) | `stepFits` `:38`; `guide/tell-more.js:20` |
| **The guidance's own columns** | group `perTour / perQuick / perDeep / auds.<a>` (`D.guidance.kinds.2.groups.0`, `catalog.js:51`); items' `auds`, `aud`, `tourLen`, `saysAud.<a>` | 7.3 / 7.4 rows (`guidance/editor.js:686, 749, 1077, 1113-1115`) | `catalog.js:305, 335`; `scheduler.js:124, 234, 241`; `service.js:508` |
| **App → wall slot by slot (D23)** | `D.app.theme` (11 picks) + `D.wall.theme` sparse (`theme.js:425-431`) | 1.2 rows; 3.1 rows (`app-tab.js:59-71`) | `wallThemeOf` `theme.js:429` (one funnel) |
| **The language peer** | every word `{en, pt}` | two rows "· EN" / "· PT" or a two-box table | `L` `core/words.js:8` → `Lbase` :13 → `wordFor` `services/language.js:74-76` |

### 1.3 · What the phone reads

`profileNow()` (`profile.js:59`) = `profileResolve(P.profile, D.app, wallTheme(), profileEnv())`, recomputed on every read (14 refs in 7 files). The phone applies its result as classes on every marked root (`theme.js:458-463`, on `profileChanged` and `configChanged` `:500-501`), plus the module hooks: `audienceNow()` 21 refs / 10 files, `audienceDef()` 4 / 3, `timeNow()` 3 / 2, `timeDef()` 3 / 3, `langNow()` 84 / 21, `compOpt(` 18 / 9, `guideLife()` 6 / 4.

**Every place a value is resolved for a profile:**

| # | Resolver | file:line | Decides |
|---|---|---|---|
| R1 | `profileResolve` | `core/profile.js:37-52` | audience (unknown → Explorer), age band, time (Expert locks Deep, else the visitor's, else the audience's), look (visitor's, else the audience's on Auto, else the wall's), mode, **knobs** (the look's pick > the audience's > the wall's, :48), text step, motion |
| R2 | `wallThemeOf` | `core/theme.js:429` | app → wall, slot by slot |
| R3 | `themeResolve` / `applyTokens` | `theme.js:526-534` / `:477` | tokens: base → look → mode → knobs → text step |
| R4 | `compLookPick`, `compOpt`, `compOptFor` | `components/registry.js:29-36` | a component option: the look's pick > the author's; a per-use pick |
| R5 | `appFaceOf` + `themeFontRule` | `editor/app-tab.js:143`; `theme.js:474` | the display face per look |
| R6 | `L.answer` joiner | `audiences/audiences.js:26` | an audience's own words, per language box, reviewed only |
| R7 | `langResolve`, `wordFor` | `services/language.js:32, 74-76` | the language, then the box fallback chain |
| R8 | `stepFits` (+ `stepFits.ok` joiners) | `audiences.js:38`; `guide/tour.js:184`; `audiences/lenses.js` | a step's audience `hidden`, `len` vs the time's flags, Skip, the lens |
| R9 | hidden blocks, ornaments, `aud-*` classes | `audiences.js:42-48` | the card per audience |
| R10 | `guideLife` | `profile.js:66` | liveliness: the audience's, else `D.guide.life` |
| R11 | `azCharApply` | `mascot/size.js:9-10` | the audience's character, **written into `D.guide.azuStyle`** |
| R12 | `gdInForce` | `guidance/catalog.js:305` | the audience's Guidance level |
| R13 | `gdLineKey` (`saysAud`), the scheduler | `catalog.js:335`; `scheduler.js:124, 234, 241`; `service.js:508` | a tip's words per audience; `aud`, `auds`; caps per visit length |
| R14 | `tmLover` | `guide/tell-more.js:20` | Tell me more's deep parts (`deepDive`) |
| R15 | `reduceMotionFor` | `services/motion.js:42` | the visitor's Reduced, the phone's, the wall's motion level |

### 1.4 · Where the Editor and the phone disagree today (an edit the phone does not show: M3)

| Case | Why | file:line |
|---|---|---|
| Bar on Playful, edit 1.2 Accent, Roundness or Glass | Playful's own pick wins; the row says "applies with Premium" | `profile.js:48`; `app-tab.js:47, 54` |
| Bar on Playful, edit a component option that varies (chip Selected...) | `compLookPick` wins | `registry.js:29-32`; `app-tab.js:188` |
| Bar on Expert, edit 1.2 Roundness | Expert's named Sharp wins | `profile.js:26, 48` |
| A wall override in 3.1, edit 1.2 | the wall wins; 1.2's row shows no mark of it | `theme.js:429`; `app-tab.js:45-49` |
| Bar on Family, edit the story text in 3.3.7 | Family's own words show | `audiences.js:26, 29` |
| Bar on Family, edit 7.4 Guidance level or 7.1 Liveliness | Family's preset and liveliness win | `catalog.js:305`; `profile.js:66` |
| Bar on PT, edit an EN box | the phone shows PT | `shell.js:124` |
| Free colours on Premium | writes `Theme.default` (the base: every theme that keeps it), not Premium's set | `app-tab.js:76` (`r.look==="premium"?null`) |
| Bar on Family, any edit | `azCharApply` may write `D.guide.azuStyle` from a phone draw, outside the Undo capture | `mascot/size.js:9-11` |

---

## 2 · The Editor's rows, by node, and what the study declares

Counted in the page (§ header). **Scoped** = declared by the study §6.1, index §1.4 or the migration map §3.7. **Declares nothing** = the index's rule "a field not listed declares nothing". **Not classified** = a row the study does not name and that looks per-profile.

| Node | Control rows | Read-only / reference | Table cells | Scoped | Words of a definition (language only) | Definitions | Declares nothing | Not classified | Rows that become own values | LAB / tools |
|---|---|---|---|---|---|---|---|---|---|---|
| 1.1 | 0 | 0 | 51 | 0 | 0 | 51 cells (24 move out) | 0 | 0 | 0 | 0 |
| 1.2 | 50 | 77 | 0 | 19 | 0 | 0 | 29 | 2 | 0 | 0 |
| 1.3 | 8 | 1 | 0 | 0 | 0 | 1 | 6 | 0 | 0 | 1 |
| 1.4 | 4 | 0 | 16 | 0 | 0 | 0 | 4 | 0 | 0 | 0 |
| 1.5 | 3 | 0 | 0 | 0 | 0 | 0 | 3 | 0 | 0 | 0 |
| 2.6 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 |
| 3.1 | 12 | 0 | 0 | 8 | 0 | 0 | 4 | 0 | 0 | 0 |
| 3.3.1 | 1 | 0 | 0 | 0 | 0 | 0 | 1 | 0 | 0 | 0 |
| 3.3.7 | 21 | 0 | 53 | 10 | 0 | 0 | 9 | 0 | 0 | 2 |
| 3.3.8 | 9 | 0 | 2 | 0 | 0 | 0 | 2 | 6 | 0 | 1 |
| 3.3.9 | (buttons only: the coverage tables) | | | | | | | | | |
| 3.3.10 | 0 | 0 | 174 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| 4.0 | 5 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 5 |
| 4.1 | 13 | 4 | 0 | 1 | 0 | 0 | 12 | 0 | 0 | 0 |
| 4.2 | 48 | 4 | 0 | 10 | 12 | 0 | 20 | 6 | 0 | 0 |
| 4.3 | 186 | 0 | 23 | 1 | 0 | 0 | 169 | 16 | 0 | 0 |
| 4.4 | 156 | 0 | 0 | 0 | 0 | 0 | 156 | 0 | 0 | 0 |
| 4.5 | 0 | 4 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| 4.6 | 41 | 36 | 15 | 0 | 0 | 0 | 24 | 15 | 0 | 2 |
| 4.7 | 3 | 0 | 6 | 0 | 0 | 0 | 3 | 0 | 0 | 0 |
| 7.1 | 46 | 1 | 0 | 5 | 0 | 0 | 28 | 1 | 0 | 12 |
| 7.2 | 98 | 0 | 174 | 18 | 0 | 0 | 75 | 2 | 0 | 3 |
| 7.3 | 102 | 0 | 172 | 4 | 0 | 0 | 57 | 34 | 5 | 2 |
| 7.4 | 450 | 0 | 173 | 19 | 0 | 0 | 411 | 18 | 0 | 2 |
| 7.5 | 28 | 1 | 9 | 0 | 0 | 0 | 24 | 0 | 0 | 4 |
| 7.6 | 16 | 0 | 0 | 0 | 0 | 0 | 3 | 0 | 0 | 13 |
| 8.1 | 7 | 0 | 0 | 0 | 0 | 5 | 2 | 0 | 0 | 0 |
| 8.2 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 |
| 8.3 | 0 | 0 | 1578 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| **All** | **1,309** | **128** | **2,446** | **95** | **12** | **6 (+51 cells)** | **1,042** | **100** | **5** | **49** |

No row is drawn on 1.6, 2.1-2.5, 2.7, 3.2, 3.3.2-3.3.6, 5.x or 6.x (planned nodes). The Aa word tables (7.2: 174 cells, 7.4: 173) and the Texts check (8.3: 1,578 cells) are words: language peers that also vary by audience and visit length.

**The 95 scoped rows:**

| Family | Rows | Where |
|---|---|---|
| A wall's closed theme choices (theme + audience) | 17 | 1.2: accent, roundness, cards, density, edges, focus, shadows, glass, motion (9; edges, cards, shadows and focus came after the study and are covered by index §4.1's 1.2 text, not by the §1.4 table); 3.1: the same 8 minus focus (`WALL_THEME_ROWS`, `app-tab.js:59`) |
| Default-look picks (theme + audience) | 13 | 4.1 Top band; 4.2 Section start Style, Motion, Between sections, Between blocks and 6 sections' Start; 7.1 Mascot source, Model |
| Component options that declare `varies` (theme) | 5 | 1.2: iconButton Surface, chip Selected, segmented Selected, choice Selected, type Small labels (`components/buttons.js:33`, `chips.js:13`, `controls.js:10`, `talk.js:36`, `type.js:15`) |
| Theme tokens (theme layer + mode peer, LAB) | 5 | 1.2 Free colours |
| Options that vary by audience | 3 | 7.1 Liveliness, 7.4 Guidance level, 4.3 Knowledge Check's Retry (`blockDefs.Knowledge Check.o.retry`) |
| Visit length (D31) | 1 | 7.2 Start deep for (`D.guide.tmStart`) |
| The tour games group (audience, + length on At most) | 12 | 7.3 / 7.4 `kinds.N.groups.N.every / perTour / life` (migration map §3.7: the ontour group only) |
| Words (language peer + audience + visit length) | 39 rows + the word tables | 3.3.7 Caption and Text EN / PT, Open Row words; 7.1, 7.2, 7.4 Aa rows (`data-tx`) |

**Not classified (100 rows), with a recommendation for D4:**

| Rows | Node | What | Recommendation |
|---|---|---|---|
| 2 | 1.2 | Display face · Premium, · Playful: one row per theme (`D.theme.type.displayFont`, `knobs.6.type.displayFont`) | One row, Display face, Theme layer (a theme value) |
| 16 | 4.3 | A block kind's default Look (`blockDefs.<kind>.o.look`) | Theme + audience (a default-look pick, D30) |
| 15 | 4.6 | The Navigation bar's options (`D.card.ctl.bar.*`); the index's own example says navigation tabs vary by theme | Declare nothing now; P6 declares per option |
| 3 | 7.1, 7.2 | The dock's Look and Panel, the highlight style (`D.guide.look`, `panel`, `hl`) | Theme + audience (the guide's default-look picks) |
| 6 | 4.2 | A section's Shown (`D.card.sections[i].shown`) | Audience + visit length, like a block's Shown |
| 12 | 3.3.8, 7.3 | The game words drawn one row per language (`D.tour.tourWord.en/pt.*`, `tourFind.thing`) | Language peer boxes (the word widget), no layer |
| 46 | 7.3, 7.4 | Guidance: each item's "For Family / Explorer / Expert" (`auds`), Tour length (`tourLen`), the "+ Family" buttons (`saysAud`) | D3 |
| 5 (collapse) | 7.3 | The group's At most on Quick, At most on Deep, and its per-audience On rows | They become own values of At most a tour and the group's Shown (no decision needed) |

---

## 3 · The data moves calls 20-21 imply

The rule: a field stays plain until its first own value (`{all, by}`), so writes to plain values (31 tests set `D.app.theme.*` directly) keep working. Readers must go through the resolver before a field may be wrapped. The wrap-all test checks that.

| Key | Today | Becomes | Readers today | Readers touched (estimate) |
|---|---|---|---|---|
| `D.app.theme.{accent, roundness, density, glass, motion, edges, cards, shadows, focus}` | strings (`theme.js:426`) | `{all, by}` theme + audience; the framework's `theme:playful` slot = the look option's `picks` (no data move) | one funnel, `wallThemeOf` `theme.js:429` → `profile.js:48`, `theme.js:526-529`, `services/motion.js` (via `wallTheme()`); Editor `app-tab.js:45-55, 63` | 5 sites in 3 files |
| `D.wall.theme.<same>` | sparse strings (`theme.js:427`) | the same record, slot by slot | `wallThemeOf`; `app-tab.js:63-71` | inside the 5 above |
| `D.app.audiences.<a>.roundness / .density` | named picks (`profile.js:24-26`) | own values `audience:<a>` of the two closed choices | `profile.js:48`; `app-tab.js:95-96` | 2 |
| `.ornaments` | named pick | own value of a **new** 4.4 Ornaments field (theme + audience; `tree.js:103` TODO) | `audiences.js:46` (+ `audiences.css:6-10`) | 2 + a new row |
| `.mascotLife` | named pick | own value of `D.guide.life` (audience) | `guideLife` `profile.js:66` (6 calls / 4 files); `D.guide.life` 22 refs / 6 files | about 10 |
| `.character` | named pick | own values of `D.guide.azuStyle`, `azuModel` (theme + audience) | `mascot/size.js:9-10, 20`; `azuStyle` 14 refs / 5 files, `azuModel` 7 / 2 | about 8 (and `azCharApply` goes) |
| `.guidancePreset` | named pick | own value of `D.guidance.preset` (audience) | `catalog.js:305`; `guidance/editor.js:652`; `audiences.js:44`; `app-tab.js:99`; `preset` 8 refs / 3 files | about 6 |
| `.hidden` `{ref: 1}` | a map in the app definition, naming a POI's block | `D.poi.card[i].shown` (and the story rows') `{all: true, by: {"audience:expert": {v: false}}}` | `audiences.js:38, 47, 81, 107` | 5 |
| `D.tour.guideSteps[j].len`, `.skip` | "notquick" / "deep"; a bool | `.shown`: `notquick` → `{all: true, by: {"length:quick": {v: false}}}`, `deep` → `{all: false, by: {"length:deep": {v: true}}}`, Skip → Shown Off on All (call 21) | `audiences.js:36-38, 84, 114`; `tour.js:171-184`; `saved-place.js:31`; `tour-end.js:259` | about 8 |
| `D.app.times.<k>.shortTour / .deepDive` | booleans | removed (D31); `minutes` stays | `profile.js:28`; `audiences.js:38`; `tell-more.js:20`; `app-tab.js:103-108` | 4 |
| `D.guide.tmStart` | string | `{all, by: {"length:deep": …}}` | `tell-more.js` (5 refs) | 1 file |
| `D.words.ov[field][aud]` | apart from the words | own values on `D.poi.story[i].c.text` and `D.tour.guideSteps[j].text`, `basedOn` per box | `audiences.js` (10 refs) + `voice-test.js:7`, `voice-coverage.js:25` (both loop `P.profile.audience` with `ovMap`) | 3 |
| Every word (`c.text`, step text, `D.words.tx`, Open Row words, hero title, tour questions, jokes) | `{en, pt}` | wrapped on its first own value | `L` / `Lbase` / `wordFor` (`words.js:8, 13`; `language.js:74`); **direct per-language reads: about 37 in about 12 files**; `c.text` 69 refs / 19 files, `D.words.tx` 93 / 15 (mostly through `TXT`) | about 12 files |
| `D.card.secCfg.{start, divSec, divider, motion}` | strings | theme + audience | `card/controls.js:14, 33-36, 113, 122`; `sections.js:45`; `blocks.js:211`; `card-tab.js` (22 refs) | 4 files |
| `D.card.sections[i].start` | string | the same | `controls.js:42, 113` (`startOf`); `card-tab.js:36` | 2 |
| `D.card.cardCfg.topBand` | string | the same | `card/chrome.js:8-13`; `controls.js:4, 24`; `card-tab.js`; `selftest.js:17` | 4 |
| `D.app.components.<id>.<key>` (5 declared) | strings | `{all, by}`; framework slot = the look option's `components` | `compOpt` `registry.js:32` (the funnel for all 18 calls); `compLookPick` :29; `guide/panel-look.js` (`compOptFor`) | 2 |
| `D.poi.card[i].k_look` | string | theme + audience | `card/block-looks.js:2-4`; `marker-tab.js:71` | 2 |
| Guidance group `perTour` (+ `perQuick`, `perDeep`), `auds`; items' `auds`, `aud`, `tourLen`, `saysAud` | numbers, booleans, maps | own values (D3) | `perTour` 7 refs / 4 files; `.auds` 12 / 4; `saysAud` 26 / 3; `catalog.js:51, 305, 335, 461`; `scheduler.js:124, 234, 241`; `service.js:508` | about 5 files |
| Theme tokens (Free colours) | the ThemeAsset's form | unchanged; only the writer changes (All → base, Premium → `look:premium`, Playful → `look:playful`) | `app-tab.js:76-87, 224-232` | 1 |
| `P.profile` | `look` auto / premium / playful, `mode` phone / light / dark, `lang` "" / code, `time` "" / k, `audience` | the bar's values with All (D1) | `profileNow` 14 refs / 7 files; `setProfile` writers in about 20 places (scenes included) | about 8 files |

---

## 4 · The tests that pin today's behaviour

103 test files. Tier tags from `PROTOTYPE_STRUCTURE.md`'s module rows and README's core set (`README.md:154-175`).

| What it pins | Test files (check names) | Must change in |
|---|---|---|
| **The profile bar** (`#pbar [data-pf="k|v"]`, 74 clicks) | **19 files**: `reachcard` (core: `test11c` / `11d`), `test10h`, `10j`, `10k`, `10m`, `10s`, `10u`, `10v`, `10w`, `10z`, `11a`, `11b`, `11e`, `11f`, `11i`, `11j`, `8f` (core), `8l`, `8z`. Values clicked: `look|premium` / `playful` / `auto`, `mode|*`, `text|*`, `motion|*`, `lang|*`, `audience|family`, `time|quick` | b1 (move them onto one helper, no behaviour change); b2a (the helper maps look → theme, time → length; Auto gone) |
| **One profile: the bar, Settings, Forget** | `test10j` [bar], [same], [forget], [xl]; `test10b` [never] (P never enters the history); `test10h` [mode] (Settings › Dark, the bar's Mode) | b2a |
| **The profile resolver** (Node) | `test10i` [expert], [band], [look] (Auto: Family opens Playful), [mode], [order] (Expert's named Sharp), [forget]; `test10r` | b1 ([order] via the resolver), b3 ([order]: the named picks move) |
| **The kit's write, Undo and the mark** | `test10k` [seg], [select] (Explorer's Look: a definition, stays), [slider] (`D.app.times.quick.minutes`, stays), [swatch], [onoff], **[mark]** (Free colours on Playful + ↺ + Undo), [check] | b2a ([mark] scope), b2b |
| **The write point and Undo** | `test10b` [undo], [never], [visitor]; `test10c` | b2b (Undo's label) |
| **D23 slot by slot** | `test10x` (App › Accent, 3.1 Accent, Overridden · Reset, Undo ×3) | b1 (write via the scope write), b2b (the marks) |
| **Audience words, hidden, steps per time** | `test8l` (30 checks: the default and Family / Expert words, fallback, AI draft, "Family: its look Playful", "Expert: the quiz is hidden; its named roundness Sharp; no ornaments", "Family: Quick (no g5, g8, no deep step), Azu Lively", Settings, the first card, "The profile bar: one tap previews as Family", 1.1, Coverage, typing Family words, Back to the default, Draft with AI, Reviewed, `data-glen`) | b3, b5, b6 (rewritten in parts) |
| **Character per audience** | `test8z` | b3 |
| **The audience's Guidance preset** | `test9i` (3. "the audiences' Guidance preset (Who's exploring and Settings, by real clicks)"; `guidancePreset`, `D.guidance.preset`) | b3 |
| **Liveliness** (`D.guide.life`, set directly) | 17 files: `test8k`, `9da`, `9db`, `9e`, `9g`, `9h`, `9i`, `9k`, `9l`, `9m`, `9p`, `9q`, `9qs`, `9s`, `9se`, `9sf`, `9w` | none, if `D.guide.life` stays plain until a Family own value is written. But the move gives Family "lively" as an own value, so tests that set `D.guide.life="calm"` and play Family would get "lively": check `9e`, `9k`, `9s` in b3 |
| **The guidance's columns** | `test9p`, `9q` (`perQuick`, `perDeep`, `auds`); `test9t` (`tourLen`); `test9ja`, `9jb`, `9se`, `9t` (`saysAud`) | b7 |
| **Component options and the look's pick** | `test10v` (`compOpt`); `test10w`, `11a`, `11e`, `11f`, `11i` (`D.app.components`) | b1 (the funnel), b2b |
| **The tree and the rows** | `test10x` [plan], [once], [parity]; `test10y` (the outline); `test9n` (core: NO DEMO for every row) | every round that adds a row or a view (Shown, Ornaments, V8-V12, the bar's tools) |
| **The self-test walk** | `tests/runtest8.ps1`, `selftest_*.json` baselines (`curOf` `selftest.js:7`, `BEHAVIOUR` :14 extended in `app-tab.js:255`, `audiences.js:115`, `mascot/size.js:13`) | b1 (`curOf` on wrapped paths), b3 / b6 (BEHAVIOUR loses the moved keys), new baselines at b3 and b7 |

Not pinned by any test today: `stepFits`, the step's Keep / Skip (`gkeep`), `D.app.times.*.shortTour` / `deepDive`, `compLookPick`, `lookMark`. These need new checks when they move.

---

## 5 · The study's nine hand tests against today's code

The study (§8) wrote them for the mock. The Lab fields are the migration map's (§4.2), all of which exist today.

| # | The study's test | The Lab field | The code path today | Passes today? |
|---|---|---|---|---|
| 1 | Bar on All: change the card edge. The phone changes; the Playful chip still shows Doodle. | 4.2 Section start › Style (`D.card.secCfg.start`) | `psel` → `card-tab.js:81-82` → `setOpt` → `:77` `setPath` → `renderAll`; the phone reads it in `controls.js:113` | **No.** The base write and the phone update work. There is no All, no Playful own value and no chip. |
| 2 | Playful: change the edge. Tint, "Editing: Playful", the toast "Saved for Playful only"; Undo reverts. | Divider › Between blocks (`secCfg.divider`) | bar Look Playful = `setProfile("look")` (`kit.js:130-131`), a preview only; the edit writes the base for everyone (M1, silently); Undo works (`shell.js:30`, `undo.js:13`) | **No:** no tint, line or toast, and the write lands in the base. |
| 3 | Again; press Use for all themes. On All the base is the new edge and the chip is gone. | the same | none | **No.** |
| 4 | Playful: change a field that cannot vary. Toast "Saved for every theme". | Card › Half height max (`cardCfg.halfMax`) | writes the base, which is right, but without the mark or the toast; there are no declarations except the components' `varies` | **No.** |
| 5 | Language PT: one PT box with the EN source line; All shows both. | the Story paragraph (`D.poi.story` r2 `c.text`) | the EN and PT rows always side by side (`data-field`, `shell.js:124`); the bar's PT only switches the phone (`setProfile("lang")`) | **Half:** "All shows both" is today's only view. There is no PT-only view and no source line. |
| 6 | Family + Quick: write the Story; the mark reads "Family + Quick ↺"; the conflict mark shows. | the same | Family words only through 3.3.9's table (`audiences.js:90`, `D.words.ov`); words cannot vary by visit length; nothing is combined | **No.** |
| 7 | Change the base Story on All: Family's version shows Check. | the same | `ovState` "stale" (`audiences.js:23`) by `hashOf` of the whole {en, pt} (:17); the label "Check: the default changed" and "Still right" / "Back to the default" (`:71, 96-97, 108-109`), in 3.3.9 | **Nearest.** It works in 3.3.9, not on the field, and for the whole value: a PT edit flags EN too. |
| 8 | Click "Playful 1": the list opens; ↺ clears it. | the bar's count, V9 | none; 3.3.9 counts audience words only ("Own words N of M", `audiences.js:79`) | **No.** |
| 9 | View only + Playful: nothing is editable; the phone shows Playful. | View only | none; the bar's Playful does preview Playful (`.ts-look-playful`) | **Half:** the preview works, View only does not exist. |

The study's wording of test 6 ("Family alone shows the conflict mark") contradicts index §1.4's Conflict rule. Use the migration map's version (§4.2): seed Family's and Quick's own values, then Family + Quick shows the conflict, and writing the combined value removes it. Per the memory "Tests run in the prototype, by hand", each test should also be a LAB scene in Ask Azu's console, beside the Playwright real-click file.

---

## 6 · The proposed split

### 6.1 · Rounds (one builder session each, in this order)

Each round runs its feature tests (`run_tests.js --changed` plus its new files). b1 and b3 touch `core/`, which is shared ground, so they close on CORE. Per the memory, CORE runs every 4 rounds anyway.

**b1 · The scope core (no visible change)**
- **Files:**
  - new `core/scope.js` (`isProfiled`, wrap / unwrap, `keyOf`, `scopeResolve`, `pvOwners`, `pv`, `scopeSet`, `scopeEdit`, `variesBy` / `VARIES`);
  - `core/theme.js` (`wallThemeOf`, `themeResolve` through the slots); `core/profile.js` (the knobs through `pv`, ctx from `P.profile` as today); `components/registry.js` (`compLookPick` / `compOpt` → `pv`; `varies` read as declarations);
  - the card's readers: `card/controls.js`, `card/sections.js`, `card/blocks.js`, `card/chrome.js`;
  - the write: `editor/card-tab.js:77-85` → `scopeSet` (on All it is `setPath`); `editor/app-tab.js:71` (the wall theme); `editor/selftest.js` (`curOf` reads `scopeEdit`);
  - tests: new `tests/test11k.js` (Node: the resolver table, about 40 rows, with MUTATE); new `tests/test11l.js` (wrap-all: `modelSig` identical on card, story, demo and gallery with every declared field wrapped `{all: v, by: {}}`, and with one Playful own value per field compared against `pv`); new `tests/bar.js` (one helper that drives the bar) and the 19 bar tests moved onto it;
  - docs: `PROTOTYPE_STRUCTURE.md`, `STATE_MAP.md`.
- **Accept:** `test11k` and `test11l` green, and red under MUTATE; the 19 bar tests green through the helper; self-test bad=0; captures identical.
- **Risk:** a direct reader missed (`test11l` catches it); the helper move breaking one of the 19 tests.

**b2a · The bar, one profile (off All the Editor is View only)** (needs D1, D2)
- **Files:**
  - `editor/kit.js` (`scopeBar` replaces `profileBar` :112-133: Theme, Mode, Language, Audience, Visit length each with All; Text and Motion apart; the tint; the Editing line; Back to All; View only) and `editor/kit.css`;
  - `editor/shell.js` (View only: a capture listener beside :30-33; while any tab is off All, View only is forced, per D7);
  - `core/profile.js` (the bar's values with All; the phone's ctx from the bar, All = the base; Settings → bar per D1; Try as a visitor);
  - `phone/settings.js` (the bar's All shown as the visitor default); `phone/preview-bar.js` (`LAB.phone` read-only, the "phone: EN" chip);
  - `editor/app-tab.js` (1.1 Try as a visitor; Free colours: All = the base, Premium / Playful = their sets, light and dark side by side on Mode All);
  - `core/theme.js` (Theme All = the base classes);
  - tests: the `tests/bar.js` mapping; `test10j` rewritten; `test10k` [mark]; `test10h`, `test10s`; new `tests/test11m.js` (hand test 9, the phone follows the bar, a Settings pick moves the bar);
  - docs: `THEME_MAP.md` §3-4, `LANG_MOTION_MAP.md`, `STATE_MAP.md`.
- **Accept:** hand test 9 by real clicks; call 21 by real taps (Settings › Family moves the bar, with its tint and line); the 19 bar tests green; self-test bad=0 (the walk runs on All).
- **Risk:**
  - Captures change: Family on Theme All now shows the base theme, where Auto showed Playful (`test8l` "Family: its look Playful", the reach tests).
  - Tests that pick a look and then click Editor rows now hit View only. They fail loudly, which is the intent.

**b2b · Edits off All: marks, toast, ↺, Use for all, the Undo label**
- **Files:**
  - `core/scope.js` (`scopeEdit` states, `scopeReset`, `scopeUseAll`, the toast's cases);
  - `editor/kit.js` (`row()`'s mark slot :16 for a declared `@path`; `pseg` / `psel` / `pslider` read `scopeEdit`; the toast widget; the Own mark's menu); `editor/kit.css`;
  - `core/undo.js` (`undoSnap(before, label)` :11); `editor/shell.js` (`undoBar` :34-35 names the scope; the toast's slot; View only no longer forced);
  - `editor/app-tab.js` (`lookMark` `kit.js:100` replaced; 1.2's knob notes :47, :54, :188 become marks; 3.1's chips);
  - tests: new `tests/test11n.js` (hand tests 1-4, each toast button on its own, the Own menu); `test10x` (the marks); `test9n` (NO DEMO).
- **Accept:** hand tests 1-4 by real clicks; Undo reads "Undo: Between blocks → Hairline (Playful only)".
- **Risk:** `row()` draws about 1,300 rows: mark only declared paths, and time the draw (Guide tab budget).

**b3 · The audiences' picks move; the views and counts**
- **Files:**
  - new `editor/reviews.js` (one list: V8, V9, V10, V11);
  - `core/scope.js` (`scopeOwn`, the counts); `editor/kit.js` (the tab counts, Differences N); `editor/tree.js` (drop 1.1's and 1.2's P3.5b TODO lines);
  - `core/profile.js` (the named picks out of `D.app.audiences` and of R1 :48; `guideLife` → `pv`); `editor/app-tab.js` (`appAudienceTable` :90-102: 24 cells leave);
  - `mascot/size.js` (`azCharApply` :9-10 goes; Character becomes 7.1's own value); `guidance/catalog.js:305`, `guidance/editor.js:501, 652` (Guidance level); `audiences/audiences.js:46` and a new 4.4 Ornaments row (`card/controls.js`); `guidance/service.js`, `mascot/azu2d.js` (`D.guide.life` readers);
  - tests: `test10i` [order]; `test8l` (the picks' checks); `test8z`; `test9i`; `test10k` [select]; new `tests/test11o.js` (hand test 8, the counts, V10).
- **Accept:**
  - Hand test 8.
  - The phone's signature for Family and Expert is the same before and after the move.
  - 1.1 holds only definitions.
- **Risk:** the migrated own values must reproduce today's phone exactly: Expert Sharp, off and Calm; Family Stickers, Lively and its preset.

**b4 · Word boxes (Language as a peer; no data change)**
- **Files:**
  - `editor/kit.js` (`kWords`: All = every box, "PT missing"; PT = the PT box with the EN source line) and `kit.css`;
  - `editor/texts.js` (`txInputs`); `editor/components.js` (`fieldsFor`); `guide/tour.js:167` (Says); `editor/marker-tab.js` (Open Row words, Header title); `editor/card-tab.js:36` (section names); `audiences/lenses.js` (topic names); `guidance/editor.js` (the game words' EN / PT rows); `editor/words-tab.js` ("PT N missing" → V1);
  - tests: `test9o`, `test9se`; new `tests/test11p.js` (hand test 5; a count of word rows drawn "· EN" / "· PT": 0).
- **Accept:** hand test 5; no word drawn as two rows anywhere.
- **Risk:** the self-test's texts walk (`selftest-texts.js`) reads the old boxes.

**b5 · Words by audience and visit length**
- **Files:**
  - `core/scope.js` (per-box resolution, `basedOn` per box, Draft);
  - `core/words.js:8` (`L` resolves wrapped words); `services/language.js:74-76` (`wordFor` never iterates a record);
  - `audiences/audiences.js:16-34, 73-114` (`D.words.ov` → own values; 3.3.9 → V12); `editor/reviews.js` (V12);
  - the direct readers (about 37 reads in about 12 files: `guide/tour.js:167, 181`, `guidance/editor.js`, `guide/autotour.js`, `agent/*`, `card/blocks.js`, `card/terms.js`); `guide/voice-test.js:7`, `services/voice-coverage.js:25`;
  - tests: `test8l` (the words' half); new `tests/test11q.js` (hand tests 6 and 7; the wrap-all test over words).
- **Accept:** hand tests 6 and 7; the voice coverage stays 100 % per audience; Family's demo words unchanged on the phone.
- **Risk:** the widest reader set, and the AI draft's state.

**b6 · Shown, and what a visit length changes**
- **Files:**
  - `audiences/audiences.js:36-48, 80-85, 107, 114` (`hidden` and `len` → Shown); `guide/tour.js:171-184` (Keep / Skip → Shown on All, call 21); `guide/saved-place.js:31`; `guide/tour-end.js:259`;
  - `guide/tell-more.js:20` (Deep's own value of `tmStart`); `core/profile.js:28` and `editor/app-tab.js:103-108` (`shortTour` and `deepDive` out);
  - the Story block's Story length (`tree.js:101` TODO); the block and row Shown rows (`editor/marker-tab.js`); a section's Shown per D4; `editor/tree.js` (drop the TODOs);
  - tests: `test8l` (the steps); new `tests/test11r.js`.
- **Accept:** Expert's quiz hidden and the Quick and Deep steps identical on the phone; one way to hide a step.
- **Risk:** the tour's filtered copy (`startTour.before`, `audiences.js:39-40`).

**b7 · The guidance's own per-profile columns** (if D3 is A)
- **Files:** `guidance/catalog.js:51, 335, 461`; `guidance/scheduler.js:124, 234, 241`; `guidance/service.js:508`; `guidance/editor.js:686, 749, 1077, 1113-1115`; `guidance/present.js` (`saysAud`).
- **Tests:** `test9p`, `9q`, `9t`, `9ja`, `9jb`, `9se`, `9i`.
- **Accept:** Simulate a visit gives the same timelines per audience and visit length before and after (`test9i` and `test9q` are deterministic); no "+ Family" button left.
- **Risk:** the guidance tests are long (`test9t` 271 s): the feature tier only, then FULL at P3.5b's end.

**P3.5b done when:** the nine hand tests pass by real clicks and as scenes; the wrap-all test is in the core set; FULL runs once after b7.

### 6.2 · Decisions for the developer

**D1 · One profile: the phone's Settings and the bar's All** (before b2a)
- *What it does:* the bar at the top of the Editor and the phone's Settings are the same choice (call 21). The bar has one choice the phone lacks, **All** (edit everyone). The phone has choices the bar dropped: Theme **Auto** (the audience picks it), Mode **System**, and no language picked.
- *Options:*
  - **A · Recommended:** one store (`P.profile`). A real pick in Settings (Playful, Dark, PT, Family, Quick) moves the bar to it. A "default" pick (Auto, System, no language, the audience's own visit length) moves that tab to **All**. Settings shows the bar's All as the visitor default. Try as a visitor (1.1) plays Auto for real.
  - **B:** two stores (`ui.scope` and `P.profile`) synced both ways (the migration map's model). More to keep in step.
  - **C:** Settings only previews and never moves the bar. This contradicts call 21.
- *Editor option:* 0 · Editor tools › "A pick in the phone's Settings": **Moves the bar** (default) / Only previews.

**D2 · Explorer and Classic: the base, or profiles of their own?** (before b2a)
- *What it does:* Explorer is today's default audience; its words are the base (3.3.9's "Default" column). The index's bar lists All · Explorer · Family · Expert, and All · Quick · Classic · Deep.
- *Options:*
  - **A · Recommended:** Explorer and Classic **are** the base. The tabs read "All (Explorer)" · Family · Expert and "All (Classic)" · Quick · Deep. Under D1, a visitor who picks Explorer edits everyone, never an Explorer-only copy. One tab fewer each.
  - **B:** keep them as their own slots (the index as written). Then a Settings pick of Explorer forks every edit for the most common visitor.

**D3 · The guidance's per-audience parts the study does not name**
- *What it does:* the mascot's tips can say other words to Family ("+ Family" buttons), be off for Expert, play only for one audience, and count differently on Quick and Deep tours.
- *Options:*
  - **A · Recommended:** they become own values. Says varies by audience; the item's and the group's Shown vary by audience and visit length; At most a tour varies by visit length. The "+ Family" buttons go: the bar replaces them, and C1 forbids a per-field override button. "Returning visitor" stays a variant on the tip: it is the visit's history, not who the visitor is.
  - **B:** keep the guidance's own columns until P4, with V8 / V11 listing them read only.

**D4 · Rows nobody classified** (the table in §2)
- *What it does:* the framework says, in code, what each field may vary by.
- *Recommendation:*
  - Display face: one row, varying by theme.
  - A block kind's default Look; the dock's Look and Panel; the highlight style: theme + audience.
  - A section's Shown: audience + visit length.
  - The game words: language boxes only.
  - The Navigation bar's options: nothing now, decided per option in P6.
  - The guidance's: D3.

**D5 · How long the toast stays**
- *What it does:* the note under the bar after an edit that creates a profile's own value, with Undo and Use for all. The study guessed 6 s.
- *Editor option:* 0 · Editor tools › "The toast stays": **6 s** (default) / 12 s / Until closed.

**D6 · A value that comes from the theme itself**
- *What it does:* Playful's built-in picks (Cobalt, Round, Solid; the chips' Fill; sentence-case labels) live in the theme, not in the app. Today no row edits them ("this row applies with Premium").
- *Options:*
  - **A · Recommended:** with the bar on Playful, the field shows them grey, "from the Playful theme". An edit writes the app's own Playful value over them, with the toast; ↺ returns to the theme's pick. The theme keeps its picks, as Unity's ThemeAsset does.
  - **B:** copy them once into the app's own Playful values, so they become ordinary own values and the theme's picks leave the code.

**D7 · One round where profiles are view-only**
- *What it does:* between b2a and b2b, picking Playful (or any value) makes the Editor read-only, so no edit lands in a profile before its marks and toast exist.
- *Options:*
  - **A · Recommended:** yes, for one round.
  - **B:** build b2a and b2b as one round, which is too long for one builder.

---

## 7 · Surprises

1. **Call 21 against the index.** The index (§4.0) keeps the scope in `ui`, apart from the visitor's `P` ("the visitor's real choice → `P`, 1.3 Settings"). Call 21 makes them one profile. The code already has one store for previewing: the bar and Settings both call `setProfile` (`kit.js:130-131`; `card/controls.js:150-152`). The index's §4.0 text needs the call-21 update (the Architect's).
2. **There is no single value write** (§1.1). About 100 Editor listeners in about 40 files, and 8 `setOpt.answer` joiners. The migration map's "most declared fields need no change in their module" holds only for `@path` rows. The wall theme (`wallTheme.*`), Free colours, words, Shown and the guidance all write by their own handlers.
3. **A phone draw writes author data.** `azCharApply` (`mascot/size.js:9-11`, on `renderPhone.before`) writes `D.guide.azuStyle` / `azuModel` from the visitor's audience, outside the Undo capture. Once the bar sets the audience, picking Family would rewrite the mascot for everyone.
4. **A third per-profile store** that neither the study nor the index names. The guidance has its own: `saysAud` (26 refs) with "+ Family" buttons, which are the per-field override button C1 rejects; an item's `aud`; `auds`; `tourLen`; `perQuick` / `perDeep`; and a fourth dimension, "Returning visitor" words (`gdbackadd`). The migration map's Q11 names only `auds`, `perQuick`, `perDeep` and `tourLen`.
5. **The patterns the bar replaces are still drawn** (memory "Editor fast, no per-field clicks"):
   - columns per audience: 1.1 (24 of 51 cells move out);
   - rows per theme: Display face · Premium / · Playful;
   - rows per audience and per visit length: the tour games group (On for Family / Explorer / Expert, At most on Quick / on Deep);
   - rows per language: about 12 game-word rows and every "· EN / · PT" pair.
6. **A visitor is never "All".** R1 always resolves an audience (unknown → Explorer, `profile.js:38`), a time and a look. All needs a null context for own values. The definition reads still need an audience: the age band, the start visit length, the opening theme, and `gdInForce` via `audienceDef()`.
7. **Theme All is not Auto.** The index says Theme on All previews the base. Today Auto shows the audience's look (`profile.js:43`: Family → Playful). With the bar, Family on Theme All shows Premium, unlike a real Family visitor. `test8l`'s "Family: its look Playful" and the reach captures change.
8. **The "Premium" of Free colours is All.** On Premium it writes `Theme.default` (`app-tab.js:76`), so a Premium edit changes Playful wherever Playful has no value of its own.
9. **`wordFor`'s last fallback iterates the object's keys** (`language.js:76`). A wrapped word `{all, by}` would return the `all` object, not a string. That is a hazard beyond `L()`.
10. **Check is whole-value today.** `hashOf` covers [en, pt] (`audiences.js:17`). The index wants `basedOn` per box.
11. **App data names a POI's block.** Expert's hidden quiz lives in the app's audience definition but names a block of one POI (`profile.js:26`: `hidden: {"b:b_quiz": 1}`). The move to the block's Shown fixes it.
12. **A section's Shown** (`D.card.sections[i].shown`, 4.2) and a POI's `poiSec` are a fourth and fifth "Shown". The index's Shown family lists only blocks, rows and steps.
13. **Stale references:**
    - The index §4.0 cites `kit.js:96-123` (now :108-133) and `app-tab.js:39-52` (now :74-87, 224-232).
    - The migration map cites `card-tab.js:85-88` (now :77-85), `kit.js:106-123` and `app-tab.js:127-134`.
    - The study cites `profile.js:39-55` (now :37-52).
    - The migration map counts 14 bar tests (now 19) and 3 tests on `D.words.ov` (now 1, `test8l`).
14. **Hand test 6's wording** in the study still contradicts index §1.4's Conflict rule (migration Q9). Use the migration map's version.
15. **The size.** The plan's "1-2 rounds" and the migration map's 28 files leave out:
    - the guidance's `saysAud` and `aud`;
    - the direct word readers;
    - the 19 bar tests;
    - the fact that the guards cannot ship apart from the bar (D7).

    With those it is 8 short rounds.

---

## 8 · Not verified

- The row counts come from one draw at level 9 with the Ribeira Palace open. Places shows only the open POI. Rows a module draws only in another state (another block selected, another guidance item open) are not counted. Table cells count inputs, not buttons (3.3.9's coverage buttons are not counted).
- The classification is by key pattern (`classify.py`). The single-row families were checked by hand; the "declares nothing" bucket was not checked row by row.
- Reader counts are `grep` counts, comments included. "About 37 direct per-language reads" is a regex count (`.text.en`, `.text[lang]` and the like).
- No test was run. The test-to-change list comes from `grep` of `tests/` and the files' headers.
- The `#probe` build is the 2026-11-19 22:31 page. Commits after it touched docs only (the last commit records call 30).
