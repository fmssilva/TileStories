# U-DC24 · Corpo do cartão = maqueta · plan (STEP 1)
Audit rows `plans/AUDIT_maqueta_vs_unity.md` §4: 4.1, 4.2, 4.3 (capture), 4.6, 4.7. Sheets `audit_mu/05, 17, 19, 20`.
No code yet; stops for the go.

## 0. Read
- CLAUDE.md, Refresh §0-§8 (incl. §2.7 «Pele = maqueta»), `__AI_worker.md`, skills `visual-check`, `unity-test-run`, `unity-playmode-fixture`, `round-close`, `plans/U-DC/_README.md`.
- Decisions: `decisions/detail-card.md` whole (DC-01..304, C1..C3), `decisions/card.md` whole (CA-01..13, C1).
- Mockup history, oldest → newest: DC1 page + `dc1/02_full, 03_about, 05_shelf`; block library pages `blocks_1` (P6.1: `after_status`, `after_compare_points`), `blocks_2` (P6.2: Quick Facts PT, «Sabia que?»), `blocks_4` (P6.3: `status.jpg`, labels ESTADO/AÇÕES), `blocks_6/7` (Compares row); DC3 `dc3/f04_about` (superseded bar), `b01_bar_about` (FINAL), `f05_stories` (FINAL), `g6_final`; LY2 `ly2/s02_full_looks` (4 looks); AP1 `ap1_card_root`, `ap1_card_link`.
- Lab (only to read the mockup's structure, never the reference): `lab_src/src/card/blocks.js` (label row `blockLabelHtml`, KOPT quick_facts look Rows default, life line Shown default; fun fact = callout flip with `back`), `components/card.css:52-61` (section eyebrow row; Playful sentence case).
- ctx: `python tools/ctx.py Card --focus Blocks` (CTX ALERT: Card over its 70000-char cap, 18 compression steps, 1 listing cut).
- Probe (Unity, execute_code, read-only): the LivingRoom card pictures load (`paco_hero` 2048×1152, `paco_gallery_3`, `ribeira_palace_hero`, `lisbon_1755`; all Default type, max 2048).

## 1. Good details per screen, by round (what the plan carries)
**About section (the body's first section)**
- DC1 03_about: «— ABOUT» rule + word on one line; «QUICK FACTS» block label in the section colour; Rows look (label start, value in the display face at the end, hairline under each row); «ITS LIFE» sub-label + rail with 3 dots built · lost · today (built ink, lost orange, today accent), words under the dots; «DID YOU KNOW?» card (surface-2, rounded, label in the accent, fact in the display face, «⟲ Tap to reveal» with the turn icon). «SEE IT AS» chips before About (DC-04: audit 3.7 → U-DC23). «ASK AZU» strip: superseded (DC-42).
- blocks_2/4 (P6.2/6.3): every block opens with its type label (ESTADO, AÇÕES, FACTOS RÁPIDOS, A SEGUIR) — CA-08 «linha de rótulo por bloco»; fun fact front shows the fact + «Toque para ver»; Status «As on the markers»: step badge + outline sample + word + year.
- blocks_1 (P6.1 2e): «SIDE BY SIDE» label; ring look = one arc per step, the surviving ones in the section colour, the word, «Condition» under it.
- DC3 f04/b01: same body; b01 = FINAL with the Lab bar (DC-97).
- LY2 s02 (4 looks): Premium labels tracked caps; **Playful section eyebrow sentence case («— About»), block labels still caps** («QUICK FACTS», «DID YOU KNOW?»); Playful values in the rounded bold face, fun fact text in accent ink; dark: today dot gold; hairlines in `--ts-line`.
- AP1 root/link: the same body under the new head (head = U-AP1c).
**Stories section**
- DC1 05_shelf: «Stories here» shelf (DC-05) → Histórias domain; labels in the section colour.
- DC3 f05 (FINAL): «— STORIES»; story block with **no** type label (its own eyebrow «LISBON · C. 1500 TO 1755» right above the title); picture inset, rounded, full width of the text column (Playful: hand-drawn frame); title display face; lede faded; Watch · Tell it on the wall (4.8 → Histórias); «Read the story ›».
- DC3 g6_final: Azu sits on the story picture's top edge, camera corners on the detail; Premium: the Mini looks.

## 2. Base (what exists, with paths) · existe / nada encontrado
- Section eyebrow: `Card/Runtime/Sheet/Screen/OpenSectionView.cs` (Eyebrow = Rule over Name, `Name.text = ToUpperInvariant()` in every look) + `PoiCard.uss:693-799` (`.card-open-section__eyebrow` column; rule 28×3 `CardTokens.uss:120-121`).
- App tab type: existe `Services/Runtime/Ui/Components/Type/TsText.cs` (role `eyebrow`; caps through `--ts-type-caps`: Premium 1, Playful 0, `Type.uss:20-21`).
- Block heading: existe `BlockStackView.HeadingWords` (`Card/Runtime/Sheet/Screen/BlockStackView.cs:515`) — the block's own Heading else the kind's `DefaultHeadingKey`, drawn as `.card-block-heading` (20 px bold ink, `PoiCard.uss:593`); kinds carry `LabelKey` (visitor name, `BlockKindDefinition.cs:27`). No label row (type eyebrow) exists: nada encontrado (`LabelKey` used only by Editor names + `NavContentsBlockView`; searched `BlockLabel|label_mode|card-block__label|eyebrow`).
- Quick facts: existe `Blocks/About/QuickFactsBlockView.cs` + `BuiltInBlocks.About.cs:311` (looks chips · grid_hairline (default) · big_numbers; no Rows look) + `About.uss:57-118`.
- Life line: existe engine `WallTime/Runtime/Rules/Places/PlaceTimeRule.cs:189` `LifeLine` (+ `FactsOf`, tests `WallTimePlaceTimeRuleTests`); words `tm_life`, `tm_life_built/_fall/_today` (`WallTime.words.json:322-345`); wall clock `WallTime/Runtime/State/TimeState.cs` (`SetTime(axis, v, TimeMover.Card)`); Card already reads it (`Card/Runtime/Time/Screen/CardTimeChip.cs`, Card → WallTime reference). View: nada encontrado (`LifeLine` used only by `WallTime/Editor/PlaceTimeRows.cs`). Editor index row exists: `card.blocks.quick-facts-its-life-line` (4.3, Shown · Hidden, unity null). Per-kind library default mechanism existe: `BlockLibraryRule.ChoiceDefault` (LibraryDefault Choice fields).
- Fun fact: existe `Blocks/About/FunFactBlockView.cs` (flip: front = heading + hint, the fact hidden until tap; postcard) + `About.uss:120-155`. No «back» text, no turn icon. Icon existe: `UiIcons` «turn».
- Status / Compare: existe `StatusBlockView.cs` (ring = the marker's outline sprite `Wall/Runtime/Markers/World/Rings/Ring*.png`, tinted; scale), `Stories/ComparePointsBlockView.cs` (rings). No «As on the markers» look; no arcs-per-step ring.
- Story preview: existe `Elements/ComposedBlockView.cs` + `PictureElement`/`MediaFrame`/`CardImage` (synchronous `IMediaSource.Load`).
- Data: `Apps/LivingRoom/Data/places/painting.json` — block_2 quick_facts `grid_hairline`, Heading «At a glance», Show Category on, 6 facts; block_20 status ring; block_6 fun_fact flip far down (after 9 About blocks); no `built` / `lost_in` on the place.

## 3. Per row
### 4.1 Section label «— ABOUT» on one line
- Mockup: rule (24 × 2, `--ts-space-5` × `--ts-chosen-border`) and the name side by side, gap `--ts-space-2`, centred; Premium tracked caps; Playful sentence case, no tracking, chip size (LY2 s02, Lab card.css:61).
- Unity today: rule 28×3 on its own line, name under it, always upper-cased.
- Cause: OpenSectionView v6 shape (rule over name) + ToUpperInvariant.
- Fix at owner (Card `OpenSectionView` + `PoiCard.uss`): eyebrow `flex-direction: row; align-items: center`; rule margin-right `--ts-space-2`, no bottom margin; rule size → `--ts-space-5` × `--ts-chosen-border` (drop `--ts-open-rule-width/height` if nothing else reads them); Name = `TsText` role eyebrow (App tab caps per look) instead of `ToUpperInvariant`; Playful size = chip.
- Print: About + Stories openers, phone portrait, 4 looks (+ tablet portrait/landscape, phone landscape: layout unchanged, one each).
- Test: `PoiCardSectionsSceneTests` (eyebrow: rule and name on one row = same centre y; Premium caps, Playful as written).

### 4.2 Quick facts: label row + Rows look + Its life
- Mockup: «QUICK FACTS» label (section colour, caps in all looks); rows: label (caption, ink-2) at the start, value (display face; Playful rounded bold) at the end, `--ts-line` hairline under each row, a long value wraps under its label; «ITS LIFE» sub-label (small bold caps, ink) + rail: thin line in `--ts-line`, 3 dots (built ink, lost the Lost step colour, today accent; dark: gold), words «built 1500 · lost 1755 · today» under the dots; each dot a tap → the wall goes to that year (DC-12).
- Unity today: author Heading «At a glance» (20 px heading) + grid_hairline two columns + Category first; no life line.
- Cause: (a) no label row (Q1); (b) Rows look not built; (c) life line view not built; (d) painting data = the catalogue's grid + heading + category.
- Fix at owner:
  - (a) Card `BlockStackView`: the heading row becomes the block's label row = `TsText` eyebrow, caps in every look (block labels stay caps in Playful, LY2 s02), in the section's text colour (the token `OpenSectionView` already resolves, `SectionStyleRule.TextOf`); words = the block's own Heading, else the kind's visitor name (`LabelKey`); `story` none (its preview carries its own eyebrow). Q1.
  - (b) `QuickFactsBlockView` + `BuiltInBlocks.About`: new look `rows` (default; DC1/LY2), USS in `About.uss`.
  - (c) new `LifeLineRow` inside the quick facts view (Card/Blocks/About): reads `PlaceTimeRule.LifeLine(time, PlaceTimeRule.FactsOf(poi, keys))`, words `tm_life*` (WallTime), tap = `TimeState.SetTime(years axis, year, TimeMover.Card)` (the wall moves, `CardTimeChip` already shows «In 1500 ×»); field «Its life line» Choice Shown · Hidden, LibraryDefault (4.3 library default + per block in 3.3.6; index row `card.blocks.quick-facts-its-life-line` exists, `unity` → the field). Hidden with no Built and no Lost year. Rail pieces: tokens only (`--ts-line`, `--ts-accent`, Lost step colour from `CardStatusRule`/condition scale).
  - (d) painting.json: block_2 → variant `rows`, no Heading, Show Category No; place `built: [1500]`, `lost_in: 1755`, `today.state` (the data the life line reads, P layer). Facts list kept (demo data).
- Print: About at Full, phone portrait × 4 looks; tap «built 1500» → wall at 1500 + time chip; tablet portrait/landscape + phone landscape.
- Tests: EditMode new `LifeLineRowTests` (pure: dots and words from the place's facts; hidden with no years); PlayMode `PoiCardSceneTests.About` (rows look: label left/value right, hairline; life line 3 dots; tap → TimeState year); `CardGalleryTests` group `("quick_facts` only.

### 4.3 «DID YOU KNOW?» + «Tap to reveal» (capture, then fix)
- Mockup: card surface-2, radius M; «DID YOU KNOW?» label in the accent (caps all looks); the fact in the display face (Playful rounded bold, accent ink); «⟲ Tap to reveal» (turn icon + caption); tap shows the back.
- Unity today: flip front = heading + «Tap to reveal» words, the fact hidden; no icon; block sits 10 blocks below the facts in painting, so never in a print.
- Cause: Unity flip semantics predate P6.2 (front = teaser, back = reveal); data order.
- Fix at owner: `FunFactBlockView` flip: front = heading + fact + hint row (TsIcon «turn» + words); tap turns to the back (new item field `back`, «What the tap reveals»; empty = no hint, no flip); turn motion = the Look Kit's existing flip if any, else a fade (Reduce Motion fade) — Q3. painting.json: block_6 right after block_2 (mockup order), one fact gets a `back`.
- Print: front + revealed, 4 looks, phone portrait; formats one each.
- Tests: `PoiCardSceneTests.About` fun-fact case updated (front shows the fact; tap shows back; tap on heading turns back); `CardGalleryTests` group `("fun_fact`.

### 4.6 «Side by side» / «Condition» pictures
- Finding: the DC3 mockup has neither block; no decided look shows pictures. The decided looks (blocks_1 P6.1 2e, blocks_4 P6.3 2b): Status «As on the markers» (default: step badge disc with the category glyph in the step colour + outline sample + word + year) and Ring (one arc per step after the first, surviving ones in the section colour, «Condition» under the word). Unity: ring = the marker's outline sprite (a full gold circle for Intact) — loads correctly; it is the old look, not a missing picture.
- Recommendation: reclassify 4.6 → «não feito» → its own block (Status + Compare looks, the badge from Wall's `BadgeCategoryPalette`), not U-DC24 (Q4). U-DC24 then only gives them the label row (4.2a).
- If kept here: `StatusBlockView` + `ComparePointsBlockView` gain `marker` (default) and arc `ring`; tests `CardGalleryTests` groups `("status` / `("compare_points`.

### 4.7 Story picture (U-DC20 prints)
- Finding: not a load failure. The grey area is the guide's zoom (DC-174/196, up to 4×) on the region the fixture `AzuOnCardSceneTests` injects: `rect {0.52, 0.30, 0.10, 0.22}` of `paco_hero.jpg` = the sky; the tower is at ~`{0.19, 0.33, 0.13, 0.40}`.
- Fix at owner (AppShell test, the fixture's demo region): rect → the tower; recapture the U-DC20 prints (sit / stand / look). The mockup g6_final shows the corners on the whole picture (before the zoom); DC-196 zooms a small detail → the sheet shows both moments (corners land → zoom) (Q5).
- Plus the story preview at rest vs f05 (picture inset and rounded, eyebrow, title, lede fade, «Read the story ›»): capture first; differences → «errado → corrigido» when in the preview (ComposedBlockView/PreviewFit), 4.8 actions → Histórias.
- Test: `AzuOnCardSceneTests` (region change only; its prints test).

## 4. Decisions checklist
- detail-card.md: [x] applied DC-11 (label row + content), DC-12 (life line in Facts, tap → year), DC-10 (sheet glass kept), DC-04 (order kept), DC-13 (empty states kept: rows/life hide), DC-196 (zoom kept, 4.7), DC-01/02/03 kept (hero untouched). [x] N/A (other surfaces, not the body: hero/panel/Mini/chat/recorder/show/Azu/world/Média/Editor of the guide): DC-05..09, 14..35, 40..137, 138..161, 162..183, 190..199, 210..304, C1..C3 — each stays as built; none touched. [!] none.
- card.md: [x] applied CA-08 (visitor name per kind, label row per block); [x] kept CA-06 (About = facts, status, «Sabias que?»), CA-09, CA-13; [x] N/A CA-01..05, 07, 10..12, CA-C1 (head, toggle, landscape, media) — U-AP1c / Formatos / Média.
- New ID lines to add at the go (detail-card.md): DC-305 label row = own Heading else the kind's visitor name, caps in every look, section colour, story none; DC-306 Quick Facts Rows look default; DC-307 life line row + Its life line field (LibraryDefault Shown); DC-308 fun fact flip = front fact + hint, `back` reveals; DC-309 4.6/4.7 findings.

## 5. Duplication audit · one home confirmed
- Section eyebrow: one home `OpenSectionView` (accordion opener `SectionOpenerView` checked: own look, untouched).
- Caps per look: one home `TsText` (no second ToUpper).
- Life line: engine one home `PlaceTimeRule`; the view is new and only in Quick Facts (the Timeline block keeps its own events; DC-12 «Linha do tempo só quando o lugar o tem»).
- Time move: one home `TimeState` (no second clock).
- Block heading/label: one home `BlockStackView` (views never draw their own heading; `FunFactBlockView` per-fact heading stays the fact's own words inside its card).

## 6. Formats · looks · walk
- Every row: phone portrait × Premium/Playful × light/dark; tablet portrait + landscape and phone landscape for the About section (side sheet, LY-09).
- Side-by-side sheets per screen (mockup | Unity, labelled): About (LY2 s02 4 looks | Unity 4 looks), f04/b01 | Unity Full About, f05 | Unity Stories, g6_final | U-DC20 (corners, zoom). Diff list per sheet.
- Prints → `TileStories/TestEvidence/U-DC24/`; Editor dark capture of 3.3.6 quick_facts block («Look», «Its life line») and 4.3 Block Library row.

## 7. Tests (only these)
- EditMode: `TileStories.Editor.Tests.LifeLineRowTests` (new), `TileStories.Editor.Tests.WallTimePlaceTimeRuleTests` (unchanged, guard), `TileStories.Editor.Tests.UiKitGuardTests` + literal guard if the USS tolerance moves.
- PlayMode: `TileStories.Tests.PoiCardSectionsSceneTests`, `TileStories.Tests.PoiCardSceneTests` (About cases), `TileStories.Tests.AzuOnCardSceneTests`, `TileStories.Tests.ThemeFrameSceneTests` (heading margins), gallery groups `CardGalleryTests\..*\("quick_facts`, `("fun_fact` (not the whole 27-min fixture).
- Heavy lock + ≥ 1.5 GB per run; Editor-log watcher; TestResults.xml copied.

## 8. Five answers
- Replaces / beside: heading row → label row (migrated, every kind); grid_hairline default → rows (grid stays an option); flip semantics (migrated: data gets `back`); v6 eyebrow column (deleted).
- Ambiguous: audit 4.6 «imagens» (no source shows pictures); 4.7 «sem imagem» (it is the zoom).
- First seen at default: painting Full → About: «— ABOUT», «QUICK FACTS», rows, Its life, Did you know.
- Not testable: «looks like the mockup» → the sheets.
- Missing: the Lab's 4.3 «Label» row (Auto · Own words · None) has no Unity row → Q1.

## 9. Questions (recommendation taken unless the go says otherwise)
- Q1 · Block label row (DC-11/CA-08). Every block opens with its type in small caps. Unity draws an author title (20 px) instead. Rec: the stack's heading row becomes the label row for every kind (own Heading still wins, as the Lab's «Own words»); story none; the 4.3 «Label» row (Auto · Own · None) → the next Editor block. Blast radius: every block's print changes (titles like «A view from the window» become small caps labels); tests asserting `.card-block-heading` font.
- Q2 · Quick Facts default look `rows` + life line Shown by default (Lab defaults, DC1/LY2). Rec: yes.
- Q3 · Fun fact flip = the fact on the front + «Tap to reveal», tap shows a `back` text (P6.2). New item field. Rec: yes.
- Q4 · 4.6 has no pictures in any decided mockup; the decided Status/Compare looks are not built. Rec: move to its own block («Estado no cartão»), U-DC24 keeps the label row only.
- Q5 · 4.7 = a wrong demo region (sky) + zoom. Rec: fix the fixture's region to the tower; sheet shows corners → zoom (DC-196 over g6_final's still).
- Q6 · painting.json About order and data (block_6 after block_2; block_2 rows, no heading, no category; built/lost years). Rec: yes (demo data that the side-by-side needs; tests that read block keys are unaffected).
