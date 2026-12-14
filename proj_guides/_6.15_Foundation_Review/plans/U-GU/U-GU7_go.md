# U-GU7 · Guide settings in the Guide panel (⚙) and the mascot switch with the extra mascots · S+S · skin / data (two rounds)
Brief for two worker rounds, one file (**Sonnet · Opus**). Written 14 Dec by the Guide lead, with the Settings lead's plans (`plans/U-ST/`, 46cc7f4) and the Architect's split of 14 Dec: the Settings page's Guide rows are written by U-ST4 in a Guide file; the Guide panel's own ⚙ sheet and the mascot switch / extra mascots are the Guide's.
- **Part a (Sonnet): the ⚙ in the Guide panel** swaps the panel's content to «Guide settings» (DC-343, st-16): the same rows the Settings page shows, from the one file `GuideSettingsRows`, with «What I include» limited to what this place (or the places in view) has (DC-361).
- **Part b (Opus): the mascot.** «Visitor may choose the guide» (7.1, SE-43) defaults **Off** and is read from the wall (the code says `true` today: fix); the stock gains the Lab's other mascots so U-ST5's cards have something real to show.

Read it whole first. Then read: `_ledger.md`, `U-GU1_go.md` (`IncludeChoicesRule`, `CardSectionKeys`), `U-GU3_go.md` (the panel's context state), `../U-ST/_ledger.md`, `../U-ST/U-ST2_go.md` (the «⚙ All settings» button), `../U-ST/U-ST4_go.md` (step 3: `GuideSettingsRows`), `../U-ST/U-ST5_go.md` (the mascot cards); `decisions/detail-card.md` DC-73, DC-110, DC-198, DC-331, DC-332, DC-343, DC-344, DC-354, DC-361; `settings-explore-you.md` SE-14, SE-16, SE-17, SE-27, SE-29, SE-33, SE-37, SE-43, SE-46.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check`, `unity-playmode-fixture`, `unity-test-run`, `round-close`; part b + `editor-rows` (the 7.1 row).

**ctx:** `python tools/ctx.py Guide --focus Runtime/Ask Runtime/Settings Runtime/Mascot Runtime/Data` · `python tools/ctx.py AppShell --focus Runtime/Main` · `python tools/ctx.py Services --focus Runtime/Settings Runtime/Ui/Components` (part a: the button only)

**Order and gates:**
- Part a after **U-ST2** (`SettingsButton`'s «⚙ All settings» button form, SE-37) and **U-ST4** (`GuideSettingsRows` exists, the Settings page opens on an area) and after U-GU3 (the panel's head ⚙ stand-in it replaces). **Cross-domain: Settings** (reads their rows file and button; never a second row set).
- Part b after U-GU1, **before U-ST5** (U-ST5's mascot cards read the stock and the switch; it never writes a second switch). If U-ST5 ran first, part b only changes the stock and the default; U-ST5's test stock stays its specimen.
- One Unity owner.

## Look reference
- **st-16** (`plans/U-ST/screens.json`; `design_review/st1s/st1b_08_guide_sheet_link.jpg` + `st1s/st1c_01_all_settings_button.jpg` for the button): the Guide panel on the AR screen with its content swapped: title row ‹ · «Guide settings» + the line «Asked once · used everywhere» · the «⚙ All settings» button (SE-37: Secondary S with ⚙ and words, a thin line, then ⌄; st1b_08's «All settings ›» link is the older form) · ⌄. Rows: How deep (segmented Quick 2 min · Normal 3 min · Deep 6 min) · What you like (chips, ✓ Everything first, fading right) · How I talk (Fun · Expert) · What I include «· what the places in view have» (chips ✓, fading right). The same surface and the same ceiling (top ≥ 40 %), Live comet. In st1b_08 the Twin-tower label crosses the panel's top: a defect of the print (WP-137 gives way, U-GU3).
- **gu-06** `dc3/gu1b_06_settings_place.jpg`: the same over the card: «For The Ribeira Palace», What I include «· what this place has»: Stories · Media · Games · Questions for you.
- **gu-06b** `dc3/gu1b_06b_settings_inview.jpg`: on the AR screen «what the places in view have» (no Games in the LivingRoom data of that print; st1b_08 shows Games: data difference, not a look).
- **st-06** (`st1s/st1c_07_guide_mascot.jpg`, part b): YOUR GUIDE cards — U-ST5 draws them; this block only makes them appear with a real stock and the wall's switch On.
- Data differences (chips, minutes) are named «data: …» in the diff list.

## Goal · part a
1. The panel's head ⚙ (U-GU3 stand-in: the Settings page) → the panel's content becomes the settings state: `GuidePanelHost` gives the view a `Settings` mode; the view draws the rows that `GuideSettingsRows` registers (one source: if the rows are Settings-page views, mount the same row views in the panel; if they are row specs, draw them with the same App tab controls U-ST4 uses — find which at step 0, never copy the rows' code).
2. «What I include» in the panel = `IncludeChoicesRule.Of(CardSectionKeys.Of(place), profile.include)` on a card; `Union(...)` over the places in view on the AR screen (U-GU1); in the Settings page it stays all four (U-ST4's).
3. Title «Guide settings» (SE-29) + line; ‹ = back to the panel's content; ⌄ = close; «⚙ All settings» = the Settings page with Guide settings open (SE-30, U-ST4's open-on-area).
4. A change is written at once (the profile through `ProfileService`) and applies to the next thing the guide tells (DC-343).
5. The card at rest's ⚙ (U-GU4 part a) opens the same.

## Goal · part b
1. `GuideDocument.mascot.visitor_may_choose` (bool, default **false**, SE-43, DC-110; the 7.1 row «Visitor may choose the guide», index `guide.the-mascot` 7.1.1) — `MascotProfile.For/Current` read it (today `visitorMayChange = true` is the default parameter and `Current` never passes the wall's: fix, one reader). LivingRoom keeps Off.
2. The stock (`MascotProfile.Stock`, today the explorer only) gains the Lab's mascots: azu, mouse, poet, soldier (`lab_src/src/mascot/models.js`, thumbs `lab_src/assets/mascot/thumbs/*.png`): each `Mascot(id, editor name, model file, stills…)` with its face picture in `Mascots.uss` (`ts-mascot--<id>`), the stills it has (none → the contract's fallbacks, DC-198 / `MascotContract`), the .glb imported only if the 3D figure needs it now (U-DC21 waits the model; rec.: faces only now, named). `NoMascotLiteralsTests` stays green (no mascot id outside the stock).
3. The visitor's pick stays `ts.guide.mascot` (`MascotProfile.VisitorPickKey`, existe; SE-46's profile field is not made).
4. The Editor row 7.1.1 «Visitor may choose the guide» (On · Off, default Off) + the stock list shown read only.

## What exists
| Piece | State |
|---|---|
| `GuidePanelView` / `GuidePanelHost` | existe; a settings mode nada encontrado |
| `GuideSettingsRows` | U-ST4 (written there, owned by Guide) |
| «⚙ All settings» button, `SettingsButton` | U-ST2 |
| `ProfileService` (length, interests, audience, include) | existe + U-ST1 |
| `IncludeChoicesRule`, `CardSectionKeys` | U-GU1 |
| `MascotProfile` (Stock 1, `VisitorPickKey`, `Pick(stock, pick, visitorMayChange)`) | existe: Guide/Runtime/Mascot |
| `GuideDocument.mascot` (`MascotSettings`: catalog, on_card, …) | existe; `visitor_may_choose` nada encontrado |
| mascot faces/stills in Unity | existe: explorer only (`Mascot/Screen/Stills/explorer_*.png`, `Mascots.uss`) |

## Decisions (tick)
- [ ] Part a: DC-343, DC-344/361 (chips), DC-354, DC-331/332 (What you like = the «See it as» interests), SE-14, SE-16, SE-17, SE-27, SE-29, SE-33, SE-37.
- [ ] Part b: SE-43, DC-73, DC-110, DC-198, SE-46 (mascot part: corrected, the key stays).

## Steps (each part)
0. Inventory (the U-ST blocks' state) + IDs + duplication audit → plan gate.
1. Part a: mode + rows + include + buttons. Part b: the switch + reader fix, then the stock + faces, then the 7.1 row.
2. Visual walk: part a sheets st-16, gu-06, gu-06b with diff lists; part b the Settings page's Guide area with the switch On on a test wall (st-06 is U-ST5's sheet: print it if U-ST5 ran).
3. Tests.

## Tests
- Part a, PlayMode: `GuideSettingsPanelSceneTests` (new, AppShell): ⚙ swaps the content; the include chips = the place's sections (card) / the union (AR); a change is in the profile; «⚙ All settings» opens the page on Guide settings; ‹ back; top ≥ 40 %.
- Part b, EditMode: `MascotProfileTests` (may choose Off → the stock's first even with a pick; On + a pick in the stock → the pick; default Off), `MascotPosesDataTests` (kept), `NoMascotLiteralsTests` (kept); `EditorRowBindingTests` (the 7.1 row).
- **Planted break, seen red once:** part a, the card's include shows all four on a place without Games → red; part b, the default back to true → `MascotProfileTests` red.

## Stop condition
Sheets with filled diff lists; filters green; the Settings page's Guide area unchanged by part a (before/after).

## Open questions (rec. taken)
1. The extra mascots' 3D models: faces only now (rec.), the .glb with U-DC21.
2. What you like's chips in the panel: the same list as «See it as» (DC-331/332, rec.), fading right after 3.
