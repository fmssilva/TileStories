# U-DC29 · The card at rest as dc-03: the hero runs under the guide panel and «See it as» to the tile strip, «See it as» (the lens), the head-row title, the strips · M+M · skin (two rounds)
Brief for two worker rounds, one file (**Opus · Opus**). Named U-DC29 because U-DC28 is taken (f5e934f, DC-326; DC-328).
- **Part 1 (the card's skin at rest):** the hero picture runs on under the guide panel and «See it as» and fades at the section's tile strip (dc-03, DC-324); the head-row title checked against AP1c (DC-312: no change, a decided difference); the strips and captions on the 24 pt column (U-FX2 open points); tablet and landscape prints of the media frames.
- **Part 2 («See it as», DC-04):** the wall's interests (8.2 kind Interest: **DC-331 = (a)**, the Architect's provisional choice of 14 Dec, the developer reviews it at 10:00; DC-332), the lens rule, the chip row under the guide panel, what a lens does to the card, the guide's steps and the ask context; 4.7 rows; draft interests on the LivingRoom.

Read it whole first. Then read:
- `plans/U-DC_visitar_um_lugar_plano.md` (the domain's Unity plan) and `domains/detail-card/_todo.md` (blocks «Do U-DC26», «Do U-DC27», «U-FX2 (14 dec)», «U-FX4 (14 dec)», «SEE IT AS»);
- `decisions/detail-card.md` whole (live and superseded lines; the hero lines DC-01, 03, 125, 296, 299, 311, 312, 318, 320, 324..327; DC-04, DC-46); `navbar.md` NB-86..98 (AP1c); `layouts.md` LY2-31/32/38/41 (the top strip, the cut);
- `plans/AUDIT_maqueta_vs_unity.md` rows 3.1-3.8 (3.7 = «SEE IT AS»);
- the Lab's lens behaviour, as behaviour only (never the look): `_4.2_TileStories_Lab/lab_src/src/audiences/lenses.js` (`lensOn`, `lensHere`, `fitsLens`, `lensApply`, the click keeping the first core block in place, `stepFits.ok`, the 4.7 rows' help).

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1: sheet + diff list), `editor-rows`, `unity-playmode-fixture`, `unity-test-run`, `round-close`; part 2 also `domain-planning` «Options» only if the developer's 10:00 review changes DC-331 (a) (question 1).

**ctx:**
- `python tools/ctx.py Card --focus Runtime/Sheet Runtime/Rules/Sheet Runtime/Blocks/About Runtime/Navigation Runtime/Data Editor`
- `python tools/ctx.py Services --focus Runtime/Rules/Profile Runtime/Records Runtime/Ui/Components/Chips`
- part 2: `python tools/ctx.py WallTime --focus Runtime/Data Runtime/Rules/Eras Editor`; `python tools/ctx.py Guide --focus Runtime/Rules/Tour Runtime/Rules/Ask`

Never a bare ctx on Card or Guide (both over their caps); never raise a cap.

**Order:** after U-FX6 (the T-FULL reds: `CardGalleryTests`, `CardTrackGalleryTests` (strip/cell measures), `PoiCardLiveUpdateTests.PeekNextCard` are U-FX6 rows; part 1 touches the same strips: start on a green baseline). Never together with a Média Unity block (one owner). Part 2 after part 1.

## Look reference (`tools/sheet.py`; the mockup is the skin, never the Lab)
- **dc-03** (`proj_guides/domains/detail-card/screens/dc-03-guide-panel-rest.jpg`, four looks side by side; Unity today `TileStories/TestEvidence/U-DC28/dc-03-guide-panel-rest*.png`; the U-FX4 sheet `TileStories/TestEvidence/U-FX4/dc-03-guide-panel-rest.jpg`). Read in it:
  - the hero picture fills the screen from the top down to the tile strip just above the bar: it runs on **behind** the guide panel and behind «SEE IT AS», fading to the card's paper over its last part (Premium light: the picture lightens into the paper under the chips; dark looks: into the dark paper);
  - the guide panel at rest (head at ~388 pt, DC-324) floating on the picture;
  - «SEE IT AS» (Premium: the eyebrow, spaced capitals; Playful: «See it as», sentence case), then one scrolling chip row: «Everything» chosen (Premium: accent ring + ✓ before the word, bold; Playful: gold face + ✓), «Architecture», «Daily life», «Pow…» faded at the right edge;
  - the section's tile strip (whole, DC-326) right under the chips, then the bar.
- **Overrides** (from `screens.json` and the lines; they win on their part only): the head row = AP1c A (`_4.2_TileStories_Lab/design_review/ap1_caminho_app/ap1c_half_A_root.jpg`, NB-86, NB-98) and DC-312 at Full: the head's title fades in only when the hero's title passes under the head, never twice. dc-03 shows «The Ribeira Palace» in the head row at rest: that part of the print is older (LY2 s03, 10 Dec) than AP1c (13 Dec) → **decided difference**, not built (DC-330).
- **Data differences, not skin wrongs** (name each «data»): the place's name «Ribeira Palace» vs «The Ribeira Palace», «1 min» vs «3 min», the suggested questions' words (`FitChipsRule` over the place's asks).
- **To classify in the diff list** (quote the ID or mark «wrong → fixed» / «not yet → block»): the head's other-place disc (Unity: gold ring and the `on_wall`/phone glyph; dc-03: plain disc with the older «tablet» glyph; MD-578 changed the glyph), the bar's Guide disc.
- **Strips** (U-FX2, «Arq 14 dez»: strips run to the screen edges, the first and last item on the 24 pt column, DC-327): no mockup shows a strip; the print goes to the developer with the rest (already adopted, provisional).
- **Sheets:** `python tools/sheet.py proj_guides/domains/detail-card/screens/screens.json --unity-dir <your prints> --out <scratch> --only dc-03-guide-panel-rest,dc-01-half-card,dc-02-full-card-top,dc-13-about-body,dc-14-stories-block` (dc-01/02/13/14 = must not change, except the decided parts). Diff list per element: same / not yet → block / wrong → fixed before the report.
- **History read for this brief** (oldest to newest): DC1 (DC-01 hero fills what the card shows; DC-04 «See it as» right after the hero, filters the whole card) → DC3 r01/i01 + DC-125 (hero at Half height, the panel 96 px over its foot) → LY2 s03 / DC3 k01 (the panel at rest on the picture; the chips; the strip) → AP1/AP1b/AP1c (head row; NB-86, NB-97, NB-98) → U-DC23 DC-312 (head title fades in) → U-DC25 DC-318 (the bar floats below the picture) → U-DC26 DC-320 (Half: the picture under the row) → DC-324/325 (U-DC27: head at ~388 pt, hero follows the stop) → DC-326 (U-DC28: the strip whole at rest) → DC-327 (U-FX2: media on the text column, strips to the edges). Carried: every line above; the only part dropped is dc-03's head title (DC-312 newer).

## Goal · part 1 (the card at rest)
- **The hero runs under its followers** (dc-03; DC-324 «altura da imagem como na maqueta», the U-FX4 todo: «a wrong vs the mockup»):
  - At a stop where the hero is followed at rest by the guide panel (and, after part 2, the lens row), the hero **picture** runs on behind them down to the top of the first section's tile strip; the hero's **words** (overline, title, line) and the panel keep their places (DC-325's head at ~387 pt is unchanged).
  - The picture fades into the card's own paper over its foot (`FadePainter`, the card's paper colour and alpha, as DC-292 / LY2-41 do: never denser than the paper); the fade length is a token in `CardTokens.uss`, measured from the print (report the value).
  - One owner: `HeroRule` (Card/Runtime/Rules/Sheet) gives the picture's extent from the followers' bottom (a pure function of measured heights); `PoiCardSheetView` only applies it. No second height rule.
  - Scroll: the picture keeps DC-03's parallax (0,45) and DC-296's lift; DC-318 keeps the bar below the picture at rest and over it when the hero comes under it.
  - Half: unchanged (DC-125/320; the panel is not at rest there). Tablet and side sheet: their LY ceilings (LY-08/10/25), unchanged; print them.
- **Head-row title (AP1c):** no change. Check DC-312 at Full: at rest no title in the row; scrolled until the hero title passes under the head, the row title fades in; never both. Print the two moments (DC-330).
- **Strips and captions on the column** (U-FX2 open points, kept (a) by «Arq 14 dez»):
  - the strips (gallery strip, Nearby) stay to the screen edges with the first item on the 24 pt column (built, 4e2188d);
  - the captions under hotspot and zoom (≈ 28 pt) and the video time row (36 pt) move onto the 24 pt column (the open section's text column, DC-327);
  - `full_bleed` element option: unchanged (its PlayMode test stays Ignored, M2b).
- **Prints not taken by U-FX2:** tablet and landscape of the media frames (picture, video, zoom, before/after) on the text column.

## Goal · part 2 («See it as», DC-04; index 4.7 `card.see-it-as`, decided)
- **The wall's interests** (8.2 Languages & Terms, kind Interest; index `words.terms`: «Each term has a Kind; the interests (kind Interest) are the wall's interests, read by 3.3.1, 4.7, 6.1 and 2.6»; unity column `TermEntry`):
  - `TermKinds.Interest = "interest"` beside `Era`; the interests are `TermEntry` rows of that kind in the wall's terms list (today `eras.json`, WallTime: `TermEntry` already says «the wall's shared vocabulary … eras only for now»); a reader `InterestRule.Of(terms)` beside `EraRule` (DC-331 (a), the Architect's provisional choice, DC-332; question 1).
  - 8.2 › Interests foldout beside Eras (`EraTermRows` is the precedent): one foldout per interest (EN · PT name, «N tagged on this place»), «+ Add an interest», Remove (index `words.terms.add-an-interest`).
- **The lens rule** (Services; `ShownRule` is the one reader of `ShownTags`, so the lens is read there): `ShownRule.FitsLens(ShownTags tags, string lens)` = no lens, or no interests on the item (core: always shown), or the item carries the lens. `ShownRule.LensHere(items' tags, interests)` = the interests the open card's blocks (and story rows, steps) carry, in the wall's order. `LensOn(settings, taggedCount)` = settings on and tagged ≥ min.
- **Card settings** `card.json › lens {on: true, story: true, min: 2}` (the Lab's `D.card.lensCfg`) + 4.7 rows: Lenses (On · Off), On the story page too (Yes · No), Shown from (2 · 3 · 4 tagged), «The wall's interests» (passive line → 8.2). Words of the help: the Lab's 4.7 help text (behaviour words, app-agnostic).
- **A block's Interests row** (index `places.a-poi.card.a-block-s-audiences-interests-facts`, decided): writes `tags.interests` through `ShownRule.Set` (the one writer); find the existing Audiences row and put Interests beside it.
- **The chip row** (`LensBarView`, Card; placed right after the hero's followers, i.e. after the guide panel at rest, DC-04): the overline «SEE IT AS» (`lens_label`, built in `AppShell.words.json`) + `TsChipRow` (scroll, fade at the far edge) of `TsChip` filters: «Everything» (`lens_all`) then `LensHere`; the chosen chip = Checked (✓ before the word, MD-607 form when it exists; until then the `TsChip` «on» check it already draws); the chosen chip always in view in its row.
- **What a lens does** (the Lab's behaviour, kept): the blocks of another interest step aside (hidden), the core blocks stay, the order never changes; a story heading goes with its rows; the lens's own blocks get its badge (`TsBadge`/the chip badge: find the App tab piece); the first core block in view stays where it was on the screen after a tap (scroll compensation); never asked at the first card.
- **The guide plays the core steps and the lens's own:** `TourPlanRule.Told(..., fits)` gets `fits = step => ShownRule.FitsLens(step.tags, lens)` (the parameter exists).
- **The ask context** (DC-46): `AskContextRule.Lens` is filled with the lens's key.
- **The story page:** with «On the story page too» the same row sits at the top of the story page (Lab `lensApply`, view `story`).
- **Session state:** the lens lives in the card's session (one value per visit, never saved; no profile write).
- **Draft data (LivingRoom, data only):** interests Architecture · Daily life · Power · The sea · Art · The earthquake (the Lab's ids `architecture`, `daily`, `politics`, `sea`, `art`, `quake`) in the wall's terms; `tags.interests` on at least 4 of the painting place's blocks so the row shows (min 2) with «Architecture · Daily life · Power …» as dc-03.

**Not here:** onboarding's Interests question (AppShell, reads the same list later: named in the report), the interest routes (Explore), markers by interest (1.3x), the place's roll-up row (3.3.1) beyond reading.

## Decisions (tick each in the plan: applied / later block / [!])
- [ ] DC-01, DC-03, DC-125 (in part → DC-324), DC-292, DC-296, DC-299, DC-311, DC-312, DC-318, DC-320, DC-324, DC-325, DC-326, DC-327: verbatim in `detail-card.md`.
- [ ] DC-04 · Ordem dos blocos: por família (…); o Cabeçalho sempre primeiro; «See it as» logo a seguir ao herói (filtra o cartão todo) (…) · aceite 10 dez
- [ ] DC-46 · Contexto ao agente `{…, audience, lens, language}` (…) · aceite 10 dez
- [ ] DC-283, DC-313, DC-316 · the panel at rest (TRY ASKING, the fitted chips): unchanged; data words only.
- [ ] NB-86 · Dev 13 dez (AP1c): A aceite (sem título a meio ecrã; o título entra na fila ao subir para o ecrã inteiro)
- [ ] NB-96, NB-97, NB-98 · the top strip and the head row (AP1c).
- [ ] LY2-31/32/38/41 · the top strip and the cut (the hero's fade uses the same paper colour rule).
- [ ] LY-08, LY-10, LY-25 · tablet and side-sheet ceilings: unchanged, printed.
- [ ] MD-578 · the other-place disc's glyph (`on_wall`): classify dc-03's disc.
- [ ] MD-607 · Checked form (the chosen chip, when it exists).
- [ ] Arq 14 dez (media.md line 35) · «U-FX2 faixas até às bordas».
- [ ] DC-328 · U-DC29 = the card at rest as dc-03, two rounds: part 1 hero under its followers to the strip, captions on the column, tablet/landscape frame prints; part 2 «See it as»; the name U-DC28 is taken (f5e934f) · líder Média (MD-L4) · U-DC29
- [ ] DC-329 · DC-324 read with dc-03: the hero picture runs on behind the guide panel and «See it as» to the top of the first section's tile strip and fades into the card's paper; the words and the panel keep their places (head ~387 pt); one owner `HeroRule` · rec. · líder Média (MD-L4) · U-DC29
- [ ] DC-330 · dc-03's title in the head row at rest is older than AP1c/DC-312 (10 vs 13 Dec): not built; the diff list marks it «decided: DC-312» · rec. · líder Média (MD-L4) · U-DC29
- [ ] DC-331 · «See it as» home: the interests = `TermEntry` of kind `interest` in the wall's terms (index `words.terms` → `TermEntry`), read by `InterestRule` beside `EraRule`; the lens read by `ShownRule.FitsLens` (the one reader of `ShownTags`); the row = `LensBarView` (Card) on `TsChipRow`/`TsChip`; settings `card.json › lens` (4.7) · rec. → (a) adopted provisionally by the Architect 14 Dec (DC-332; the developer reviews at 10:00) · líder Média (MD-L4) · U-DC29
- [ ] DC-332 · DC-331 = (a), termos de kind `interest` na lista de termos da parede (`TermEntry`, hoje `eras.json` do WallTime), lidos pelo `InterestRule` ao lado do `EraRule`: escolha provisória do Arquiteto (14 dez); o dev revê às 10:00; se mudar, a parte 2 refaz só o passo 1 (onde moram os interesses) e o resto (regra da lente, fila, 4.7) fica · Arquiteto (MD-L5) · U-DC29

### How the lines land here
- **Applied, part 1:** DC-324/325 + DC-329 (picture extent and fade), DC-03/296 (scroll kept), DC-318 (bar), DC-326 (strip whole), DC-327 + Arq 14 dez (strips, captions on the column), DC-312/NB-86 + DC-330 (title: no change, printed).
- **Applied, part 2:** DC-04 (the row after the hero's followers; it filters the whole card), DC-46 (lens in the ask context), DC-331 (a) + DC-332 (provisional, the developer reviews at 10:00).
- **Kept as is:** DC-125 at Half, DC-320, LY ceilings, the panel's content lines.
- **Later:** onboarding Interests (AppShell), interest routes and markers (Explore, Markers), the 3.3.1 roll-up row.

## What exists
| Piece | State |
|---|---|
| `HeroRule.Height(stops, min, pieceAfter, stop, fullShare)` (one owner, DC-325), `--ts-hero-piece-full` | existe: Card/Runtime/Rules/Sheet/HeroRule.cs, Card/Runtime/Sheet/Screen/CardTokens.uss |
| `PoiCardSheetView` (applies the hero height), `HeaderBlockView` | existe: Card/Runtime/Sheet/Screen, Card/Runtime/Blocks/About |
| `FadePainter` (the card's paper ramp, DC-292) | existe: Services/LookKit/Fade.cs |
| `RevealRule` (the strip whole at rest, DC-326) | existe: Services/LookKit/Reveal.cs (U-DC28 f5e934f) |
| Strips on the edges, media on the column (DC-327) | existe: 4e2188d (U-FX2) |
| `TsChip` (filter, a check when on), `TsChipRow` (scroll, fade) | existe: Services/Runtime/Ui/Components/Chips |
| `lens_label` «See it as», `lens_all` | existe: AppShell/Runtime/Words/AppShell.words.json |
| `ShownTags.interests` (no data anywhere), `ShownRule` (the one reader and writer) | existe: Services/Runtime/Records/ShownTags.cs, Services/Runtime/Rules/Profile/ShownRule.cs |
| `TermEntry`, `TermKinds` (Era only), `EraRule`, `EraTermRows` (8.2 Eras) | existe: WallTime/Runtime/Data, Rules/Eras, Editor (U-TI-ERA fea7f31) |
| `TourPlanRule.Told(..., fits)` | existe: Guide/Runtime/Rules/Tour/TourPlanRule.cs |
| `AskContextRule.Lens` (empty) | existe: Guide/Runtime/Rules/Ask/AskContextRule.cs |
| `VisitorProfile.interests`, onboarding Interests (no wall list yet) | existe: Services/Runtime/Records, AppShell/Runtime/Onboarding (not touched) |
| Index 4.7 `card.see-it-as` (decided, shown planned, unity `Card/Editor/SeeItAs`), `words.terms.add-an-interest`, the block's Interests row | existe: PoiEditor/EditorIndex.json (rows not built) |
| `LensBarView`, `FitsLens`, `InterestRule`, `TermKinds.Interest`, `card.json › lens` | nada encontrado: `lens\|Lens` and `Interest` under `Framework/**/*.cs` (only `AskContextRule.Lens`, `ShownTags.interests`, `VisitorProfile.interests`) |

## Files
- **Part 1:** `Card/Runtime/Rules/Sheet/HeroRule.cs` (+ tests), `Card/Runtime/Sheet/Screen/PoiCardSheetView.cs`, `CardTokens.uss` (fade token), the caption/time-row USS of the open section (find: the hotspot/zoom caption and video time row classes); tests in `HeroRulesTests`, `PoiCardHeroSceneTests`, `GuidePanelPlacesTests`.
- **Part 2:**
  - create: `WallTime/Runtime/Rules/Eras/InterestRule.cs` (or beside `EraRule` in its folder), `WallTime/Editor/InterestTermRows.cs`; `Card/Runtime/Sheet/Screen/LensBarView.cs` (+ USS); `Card/Editor/SeeItAs` rows (index path); tests `ShownRuleLensTests`, `InterestRuleTests`, `CardLensSceneTests` (PlayMode).
  - change: `TermEntry.cs` (`TermKinds.Interest`), `ShownRule.cs` (`FitsLens`, `LensHere`, `LensOn`), the card data (`card.json › lens` + its `CardConfigData` class), the block Interests row (beside Audiences), the tour plan caller (`fits`), the ask context filler, the story page (row on top), LivingRoom `eras.json` (interests) and `places/painting.json` (block `tags.interests`).

## Index change (applied by the Architect at the go)
- Part 1: none.
- Part 2: `card.see-it-as` shown → built (rows `lenses`, `the-wall-s-interests`); `words.terms` Interests foldout (`add-an-interest`); `places.a-poi.card.a-block-s-audiences-interests-facts` Interests part → built; counts + `EDITOR_INDEX.md`.

## Steps
- **Part 1:**
  1. `HeroRule`: the picture's extent to the strip + tests (pure: followers' bottom, strip top).
  2. Apply + the fade token; dc-03 sheet (4 looks) + dc-01/02/13/14 unchanged.
  3. DC-312 check at Full (two prints).
  4. Captions and the video time row on the column; tablet/landscape media frame prints.
  5. Walk; tests.
- **Part 2:**
  1. Interests: `TermKinds.Interest`, `InterestRule` + tests; 8.2 rows (dark skin prints); LivingRoom draft interests + block tags.
  2. `ShownRule.FitsLens/LensHere/LensOn` + tests; card settings + 4.7 rows.
  3. `LensBarView` after the panel; a tap filters, keeps the first core block in place, badges.
  4. Guide `fits`, ask context, story page.
  5. dc-03 sheet again (now with the row); walk; tests.

## Visual walk (phone portrait, Premium light first, then the four looks; **dark skin** for Editor rows)
- **Part 1:**
  1. dc-03 sheet ×4 looks: the picture runs behind the panel to the strip and fades; head at ~387 pt; strip whole. [sheet + diff list; the fade's start/end in pt]
  2. Scroll from rest: parallax, words lift, the bar goes over the picture when the hero comes under it. [strip ×3]
  3. Full, scrolled: the head title fades in as the hero title passes under; never both. [prints ×2]
  4. Half and tablet/side sheet unchanged. [prints]
  5. Captions under hotspot/zoom and the video time row on the 24 pt column; strips first item on the column. [prints + measures]
  6. dc-01/02/13/14 unchanged. [sheets]
- **Part 2:**
  1. dc-03 sheet ×4 looks with the row: «SEE IT AS» + Everything (chosen) · Architecture · Daily life · Power… fading. [sheet + diff list]
  2. A tap on «Architecture»: other interests' blocks step aside, core stays, badge on its blocks, the first core block in view does not move. [before/after prints + the y of that block]
  3. Fewer than 2 tagged blocks or Lenses Off: no row. [prints ×2]
  4. The tour with a lens plays core + that interest's steps (log). [log]
  5. The ask context carries the lens (log of the context). [log]
  6. The story page with «On the story page too»: the row on top; a heading goes with its rows. [print]
  7. 8.2 Interests and 4.7 rows. [dark-skin prints]

## Tests (feature tier)
- **Part 1:** EditMode `HeroRulesTests` (changed: the extent case); PlayMode `PoiCardHeroSceneTests`, `GuidePanelPlacesTests`, `PoiCardSectionsSceneTests`, `DcScreensPrintsTests` (dc-01/02/03/13/14), `CardTrackGalleryTests` (strips; after U-FX6). **Planted break, seen red once:** the extent stops at the panel's head again → `HeroRulesTests` red.
- **Part 2:** EditMode new `ShownRuleLensTests`, `InterestRuleTests`; kept `EraRuleTests`, `EraTermRowsTests`, `TourPlanRuleTests` (find its exact name), `AskContextRuleTests` (idem), `EditorRowBindingTests`, `DefaultsPinnedTests` (the new `card.json` field: pin per its own rule), `LiveSyncFieldMatrixTests`, `RulePurityTests`, `AssemblyLevelTests`. PlayMode new `CardLensSceneTests` (real taps on the chips; the anchor block's y unchanged ± 1 pt); kept `PoiCardNavBarSceneTests`, `DcScreensPrintsTests`. **Planted break, seen red once:** `FitsLens` hides an untagged (core) block → `ShownRuleLensTests` red.
- Filters: build them from the names above (`TileStories.Editor.Tests.<Name>` / `TileStories.Tests.<Name>`); check each name's namespace in its file before a run.

## Out of scope
- The other dc-03 differences that are data (names, minutes, question words).
- The head's other-place disc and the bar's Guide disc if the diff list classifies them «not yet → block» (name the block).
- Onboarding's Interests question, interest routes, markers by interest, the 3.3.1 roll-up.
- U-DC todo items not named here (DC-323 story → Stories, «Read the story · 4 min ›» chevron, the Mini caption width, the ✕/⌄ contrast over the Half picture): each stays in `_todo.md`.

## Stop condition
- **Part 1:** stop and report when the dc-03 sheet matches on the picture, the five sheets are judged, DC-312 is printed both ways, the captions sit on the column, and the filters are green.
  - The picture's run changes the panel's head position or a card print other than dc-03's picture → stop, report both prints.
- **Part 2:** stop and report when the row matches dc-03, a lens filters as the walk says, and the filters are green.
  - DC-331 (a) is the Architect's provisional choice (DC-332): build it. If the developer's 10:00 review picks (b) or (c) before part 2 starts → follow it; if it needs a new document family, stop after step 1's plan and report. If the change arrives after step 1 is built → redo step 1 only (the interests' home and its reader); the lens rule, the row and the 4.7 rows stay.

## Report
`round-close`, plus: the ID checklist; the dc-03 sheets (before/after, 4 looks) + diff lists; the fade token value; the DC-312 prints; the caption measures; the lens walk (prints, logs, the anchor y); planted-break evidence; XML paths; learning notes.

## Open questions (recommendation taken; go on)
1. **Where the wall's interests live** (part 2). Options: (a) `TermEntry` kind `interest` in the wall's terms (today `eras.json`, WallTime; the index's 8.2 unity column already names `TermEntry`; the file's name is a Time domain clean-up) · (b) a new `interests.json` family in Services (Profile) · (c) the card's glossary `terms.json` (Card; the onboarding and the guide would read the card's file). Rec. (a), DC-331: one 8.2 list with kinds, as decided; every reader (Card, Guide through Card's caller, AppShell) already references WallTime. **Answered 14 Dec: (a), the Architect's provisional choice (DC-332); the developer reviews it at 10:00.** Build (a); a change at 10:00 redoes step 1 only.
2. The hero's fade length: from the print (rec.) vs a fixed 1/3 of the picture's run.
3. dc-03's head title (DC-330): not built (rec.: DC-312 is newer) vs the print. If the developer wants the print, it is a reversal of AP1c A: his call.
4. The chosen chip: the `TsChip` check until the Checked form exists (MD-607; U-MD9b part 1), then the form (rec.) vs waiting for the form.
