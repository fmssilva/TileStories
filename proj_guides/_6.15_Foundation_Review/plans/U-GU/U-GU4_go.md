# U-GU4 · The context panel on the card and on the Média pages: page actions, the bar's Guide item ✦ Out + Selected · M+M · skin (two rounds)
Brief for two worker rounds, one file (**Opus · Opus**). Written 14 Dec by the Guide lead from GU1 §2 and GU1b §2 (DC-339, 341, 365; MD-499, 500, 569).
- **Part a (the card):** the floating panel over a card at Full gets the page's actions; the card at rest (dc-03) gets ⚙ at the end of its TRY ASKING row; the card bar's Guide item = ✦ Out + Selected while the panel is open.
- **Part b (the Média pages):** the item bar's Guide button opens the same panel over the gallery, the item page and the dock (MD-500; today it only wears the face); the panel's actions per page; ✦ Out + Selected on the item bar. **Runs after part a.**

Read it whole first. Then read: `_ledger.md`, `U-GU1_go.md` (`ContextActionsRule`), `U-GU3_go.md` (the context state it reuses), `../U-DC/_README.md`, `../U-MD/_README.md` §1 (the Média rules for part b) and `../U-MD/U-MD15.md` (the Média's DC round: MD-258/260 stay its own); `decisions/detail-card.md` DC-20, DC-43, DC-66, DC-190, DC-192, DC-215, DC-310, DC-339, DC-341, DC-342, DC-343, DC-351, DC-365; `media.md` MD-258, MD-499, MD-500, MD-512, MD-569; `dc3_visitar_lugar.html` › `#gu1b` §2, `#gu1` §2.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py AppShell --focus Runtime/Main Runtime` (only `GuidePanelHost.cs`, `MainScreenHost.cs`, `AppMediaHost.cs`) · `python tools/ctx.py Guide --focus Runtime/Ask Runtime/Rules/Ask` · `python tools/ctx.py Card --focus Runtime/Sheet/Screen Runtime/Navigation/Screen` (part a) · `python tools/ctx.py Media --focus Runtime/Page` (part b, read + the bar's tap only) · `python tools/ctx.py Services --focus Runtime/Ui/Components/Buttons Runtime/Ui/Components/Page`

**Order and gates:**
- Part a after U-DC29 (card at rest + «See it as») and U-DC27 (the card's head): the before prints are the card as they leave it.
- Part b after U-MD4b part 2 and U-MD9b part 2 (the gallery in the dock, Animate's bar commands) and after part a. **Cross-domain: Média** — part b mounts the Guide panel over Média pages through `GuidePanelHost` (DC-349: one home); it never edits a file under `Media/Runtime/Page/Pieces` or `Preview`; the item bar's Guide tap is wired in `AppMediaHost` (existe: it dresses the face). U-MD15 keeps MD-258/260 (the world page's dock edge, Azu in the world, the bar of 6).
- One Unity owner.

## Look reference (`screens_gu.json`; ×2)
- **gu-02** `dc3/gu1b_02_card_reading.jpg` (part a, binding): the card at Full on About (dc-13 base); the panel floats over the card's foot (DC-20/43), top at 537 pt; head = Azu M + ▶ «From here?»-style question + the place line + ⚙ + ⌄; pills «From here: About» · «The whole place» · «Stories» (▶ + minutes where the action plays, fading at the right, `FadeEdgeRule`); chips + field; Live comet; **the card bar's Guide slot = ✦ Out + Selected** (white disc, ✦ ink 45 %, gold ring, the ▶ badge; the label «Guide» as the bar's); one Azu (the panel's).
- **gu-02r** `dc3/gu1_02b_card_rest_gear.jpg` + `domains/detail-card/screens/dc-03-guide-panel-rest.jpg` (part a): the card's own panel at rest unchanged (dc-03), only a ⚙ at the right end of the TRY ASKING row.
- **gu-03** `dc3/gu1_03_gallery.jpg` (part b): the gallery page; pills «Only the Media» · «From the start» (DC-333); the item bar's Guide = read through gu-04 (✦ Out, never the blue ✦ of gu1).
- **gu-04** `dc3/gu1b_04_item.jpg` (part b, binding): the item page (md-09 base); the panel over the page (MD-500), top 537 pt; pills «This picture» · «Its 2 details» · «All the Media»; the item bar's Guide = ✦ Out + Selected; one Azu.
- **gu-05** `dc3/gu1_05_dock_world.jpg` (part b): a page in the world with little room: the same panel, shorter (no chips row), over the main bar (MD-569); pills «Tell me as it plays» · «The whole place».
- Earlier, kept: `domains/media/screens/md-20-guide.jpg` (the Guide on a Média page, the Mini's place), `md2_media/md19_show_tile.jpg`, `md19_chat_video.jpg`; `domains/detail-card/screens/dc-15-card-navbar.jpg` (the card bar).

## Goal · part a (the card)
1. `GuidePanelHost` floating state over a card at Half/Full: the pills = `ContextActionsRule.Of(AskContext …)` (card reading: «From here: <section>», «The whole place», one other section), ≤ `actions_shown`; a pill tap = the tour from that section / the whole place / that section (the tour host's start-at: find the one entry, `GuideActions.Tour` + a start block).
2. The card at rest (the card's own panel, dc-03): unchanged except ⚙ at the end of the TRY ASKING row (DC-343); the ⚙ = the same action as U-GU3's head ⚙.
3. The card bar's Guide item while the panel is open: `TsAvatarButton.Out = true` (existe, DC-190/250) + Selected (DC-66); the Azu is in the panel's head (`MascotPresence`); closed → back to the face. Check `CardGuideButton` (the floating button) and `NavBarView`'s Guide item read the presence the same way; one rule, never two.

## Goal · part b (the Média pages)
1. The item bar's Guide tap (`TsItemBar.Guide`, existe, dressed by `AppMediaHost` via `PoiCardHost.DressGuideFace`) → `GuidePanelHost` opens the panel over the page (MD-500: it grows from the button, its top ≤ the ceiling, `top_min`); ⌄ or a tap outside → back to the button (MD-500; DC-363 changes ⌄ only in the chat).
2. Pills per page (`ContextActionsRule`): gallery «Only the Media» · «From the start»; item «This <kind>» · «Its n details» · «All the Media»; dock in the world «Tell me as it plays» · «The whole place» (the short panel over the main bar, MD-569); a tap = the guide's show/tour of those media (the guide's Média stops, MD-259: if the tour host has no media stop yet, the pill is hidden and the report names «not yet → MD-259 owner»).
3. The item bar's Guide = ✦ Out + Selected while the panel is open; one Azu.
4. The Mini's place on Média pages is U-GU6's (unchanged here).

## What exists
| Piece | State |
|---|---|
| `GuidePanelHost` Floating place over the card; the card's own panel (Card place) | existe (U-DC8) |
| `ContextActionsRule` | U-GU1 |
| `TsAvatarButton.Out` (DC-190/250) | existe (U-DC18); its use in the card bar / item bar while the panel is open: check at step 0 |
| `TsItemBar.Guide` dressed with the face | existe (`AppMediaHost` line «Item bar's Guide wears the guide's face»); its tap → panel: nada encontrado |
| the Guide panel over a Média page | nada encontrado (no `GuidePanel` reference under Media or in `AppMediaHost`) |
| `CardGuideButton` (the floating entry) | existe: Card/Runtime/Sheet/Screen |

## Decisions (tick)
- [ ] Part a: DC-20, DC-43, DC-66, DC-190, DC-192, DC-339, DC-341 (card), DC-342, DC-343 (⚙ at rest), DC-351 (the Guide item stays first), DC-365.
- [ ] Part b: MD-499, MD-500, MD-512, MD-569, DC-310, DC-341 (pages), DC-365.
- [ ] Not here: MD-258/260 (U-MD15), DC-343's sheet (U-GU7).

## Steps (each part)
0. Inventory + IDs + duplication audit (a second panel or a second Out rule) → plan gate.
1. Host state + pills.
2. Bar item Out + Selected.
3. Visual walk: sheets gu-02, gu-02r (part a); gu-03, gu-04, gu-05 (part b); diff lists; measures.
4. Tests.

## Tests
- Part a, PlayMode: `GuidePanelPlacesTests` (pills on the floating panel; the bar item Out + Selected while open), `PoiCardGuideButtonSceneTests`, `CardAskOfferSceneTests` (kept), `OneAzuSceneTests` (one Azu with the panel open over the card).
- Part b, PlayMode: `MediaItemPageSceneTests` (the item bar's Guide opens the panel; top ≥ 40 %; Out + Selected; ⌄ closes), `MediaGallerySceneTests` (the two gallery pills), `OneAzuSceneTests` (item page).
- EditMode, kept: `UiKitGuardTests`, `RulePurityTests`.
- **Planted break, seen red once:** part a, the bar item keeps its face while the panel is open → `OneAzuSceneTests` red; part b, the panel opens above the ceiling → `MediaItemPageSceneTests` red.

## Stop condition
Sheets with filled diff lists; filters green; dc-03 unchanged except the ⚙ (before/after). Part b: no file under `Media/Runtime/Page/Pieces`, `Preview` or `Rules/Preview` changed.

## Open questions (rec. taken)
1. A pill whose action has no engine yet (media stops in the tour, MD-259): hidden and named (rec.) vs shown disabled.
2. Part b's ⌄ / tap outside: back to the button (MD-500, rec.); the chat's ⌄ → Mini comes with U-GU5 everywhere.
