# U-GU3 · The context panel on the AR screen: one list with covers, the ceiling, Live, one Azu, markers give way · M · skin (one round)
Brief for one worker round (**Opus**). Written 14 Dec by the Guide lead. The main screen's Guide panel (the ✦ of the bar) becomes the context panel of GU1b: the same `GuidePanelView` (place `Mini`, the main chrome's), a new content mode, no new skeleton.

Read it whole first. Then read: `_ledger.md` (look table, names), `U-GU1_go.md` (the rules it draws), `../U-DC/_README.md`; `decisions/detail-card.md` DC-150..154, DC-192, DC-313, DC-333, DC-337, DC-339, DC-340, DC-342, DC-347, DC-352, DC-353, DC-355, DC-360, DC-365, DC-366; `wall-panel.md` WP-48, WP-137; `dc3_visitar_lugar.html` › `#gu1b` §1 and §6 (the merge table), `#gu1` §1.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check` (§1: sheet + diff list), `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py AppShell --focus Runtime/Main` · `python tools/ctx.py Guide --focus Runtime/Ask Runtime/Rules/Ask Runtime/Mascot` · `python tools/ctx.py Services --focus Runtime/Ui/Components/Lists Runtime/Ui/Components/Buttons Runtime/Ui/Components/Surfaces/Light` · `python tools/ctx.py Wall --focus Runtime/Panel/World Runtime/Markers/World Runtime/Rules` (only `WallPanelView.cs`, `MarkerView.cs`, `LodStats.cs`)

**Order and gates:** after U-GU1 (rules + `top_min`) and U-GU2 (rows readable; soft). Before U-MD5b. One Unity owner. Touches no Média and no card file.

## Look reference (`tools/sheet.py …/U-GU/screens_gu.json --only gu-01` and `gu-01q`; ×2; the mockup is the skin, never the Lab)
- **gu-01** `dc3/gu1b_01_ra_list.jpg` (binding, whole): the panel grows from the bar's ✦; its top at 381 pt on 844 (never above 338 = 40 %); 277 pt of wall above it.
  - Head: the Azu (Avatar M) with the **▶ badge** (a tap gives Azu the word, DC-76/83); «Where shall we start?» (title face) and under it «In view: 3 places · 1 square»; at the right the ⚙ disc and the ⌄ disc (DC-67).
  - Eyebrow «VISIT WITH ME» (spaced capitals).
  - **One vertical list** (DC-360): rows 50 pt; cover 40 × 40 pt, corner 10, with a small ▶ badge at its bottom right; name (bold); under it the type tag pill «PLACE» (neutral) or «ZONE» (accent tint) + the meta «2 min» / «4 places · 3 left · 9 min»; thin separators; about 3 rows in view, the list scrolls and **fades at its bottom** (`FadeEdgeRule`); «How this app works» is the last row (app icon in the cover box, no ▶); a seen row has ✓ at its end and sits last (gu-09b for the ✓).
  - Then the chips row («What is this wall?» · «When was it painted?», outlined accent pills, no «TRY ASKING», DC-313) and the field «…or ask me anything and we'll chat» with the mic (gu-01q, as built in U-DC6).
  - **Live** (DC-150..154, DC-365): the gold comet runs the panel's rim (TsLight, as built U-DC13); the panel's edge gold.
  - **The bar:** the ✦ in the middle stays **Selected** (DC-66; white ring) while the panel is open; one Azu on the screen = the head's (DC-192: `MascotPresence` puts him in the panel; the bar's ✦ never shows a face).
  - **Markers give way** (WP-137, DC-289): a marker label whose box crosses the panel's top edge hides (in gu-01 the Twin-tower label is gone; the Domed church label, fully above, stays).
- **gu-01q** `dc3/gu1_01_ra_rec.jpg`: the chips and field only (everything else is gu-01's).
- Options not built: `gu1b_01b` (two lists) is the `lists = two` Editor choice — build it only as the rows split by kind with a small title each, no extra print; `gu1b_01c` (zone first) not built.
- **No print:** Playful, dark, tablet, landscape — build from the tokens; mark «no print: LY2 tokens».

## Goal
1. `GuidePanelHost` (main place) fills a context state: head words (`ask_where_start` + the in-view line from `VisitListRule`), the rows from `VisitListRule.Of(...)` limited by `ask.context_panel.rows_shown` (scroll beyond), the chips (`SuggestedAsksRule`, existe), the field. `context_panel.on = false` = today's panel.
2. `GuidePanelView`: the rows part (`_rows`, existe: `TsListRow` per row from the registry's Guide actions) becomes the list: one `TsListRow` per `VisitListRule` row. **`TsListRow` (App tab, existe with `Picture`) gains** — once, in Services.Ui, for every client: a picture badge (▶), a tag pill (words + tone neutral · accent), and the trailing ✓; check AT1's audit for a pending owner change first. The list's bottom fade = `FadeEdgeRule` (existe, LookKit). The cover picture = `BlockMediaRule.CoverOf` through the one media reader.
3. A row tap: a place → its visit (`GuideActions.Tour` for that place, the tour host as built); a zone → the zone's visit (the zone's places in order; if the tour host has no zone visit, the report names it and the row opens the first unseen place); «How this app works» → the existing «How to use the card» demo the first pages arm (`AppFlowRule` `How`, DC-218) — find its entry; no new flow.
4. **The ceiling** (DC-342): `GuidePanelView.TopLimit` reads `main.guidePanel.top_min` (percent): the panel's top never above it, on every place; the existing `h` cap stays. Measure in the print: top ≥ 338 pt on 844.
5. The head's ⚙: the Settings action (`AppShellActions.Settings`, existe) until U-GU7 gives it the Guide settings panel; the report names it «not yet → U-GU7».
6. **Give way:** `WallPanelView.GiveWay` / `MarkerView.SetGivenWay` (existe, WP-137, for the wall panel's box) take the Guide panel's top edge as one more box (a band from the panel's top to the screen's foot), through one seam the main screen sets (`MainScreenHost`); the anchor marker never hides (WP-54).
7. The bar ✦ Selected while the panel is open: check it is already so (U-DC5/DC-66); if not, the main bar item's Selected follows the panel's open state.

## What exists (checked by the lead; confirm at step 0)
| Piece | State |
|---|---|
| `GuidePanelView` places Card · Floating · Mini, `Rows`, `Chips`, `AskBar`, `Context` line, `TopLimit`, `RoomCap` | existe: Guide/Runtime/Ask/Screen |
| `GuidePanelHost.Rows()` (the registry's Guide actions as rows) | existe: AppShell/Runtime/Main — replaced on the main place by the visit list when `context_panel.on` |
| `MainScreenHost.DrawPanel` (`main.guidePanel.h` cap) | existe |
| `TsListRow` + `Picture` | existe: Services/Runtime/Ui/Components/Lists; badge, tag, ✓ nada encontrado |
| `FadeEdgeRule` | existe: Services/LookKit |
| Live comet `TsLight`, `LiveStateRule` | existe (U-DC13) |
| `MascotPresence` one Azu | existe (U-DC18) |
| `WallPanelView.GiveWay`, `MarkerView.SetGivenWay` | existe (WP-137, the wall panel's box); the Guide panel as a box nada encontrado |
| `VisitListRule`, `CoverOf`, `top_min` | U-GU1 |

## Decisions (tick: applied / later block / [!])
- [ ] DC-333, DC-337, DC-339 (one panel, the wall in view), DC-340, DC-355 → DC-360, DC-366 (the list), DC-347 (✓ and last, display), DC-352 → DC-359 (covers shown), DC-342 (ceiling), DC-313 (no TRY ASKING), DC-365 (comet, give way, Selected), DC-192/DC-353 (one Azu), DC-66, DC-76/83 (badge ▶), DC-150..154, DC-289, WP-137.
- [ ] DC-343 (⚙ → U-GU7), DC-341 (pills on pages → U-GU4): later blocks.

## Steps
0. Inventory + IDs + duplication audit (any second list row, fade, give-way) → plan gate.
1. `TsListRow` additions + their kit gallery page (`ComponentGalleryPages`) print.
2. The context state in the host + the list in the view.
3. Ceiling, ⚙ stand-in, give way, Selected.
4. Visual walk: sheet gu-01 + gu-01q with a filled diff list; prints at 390 × 844 ×2 (LivingRoom, the wall framing as gu-01: 3 places + the palace square zone in view); measures (top, free above, %).
5. Tests.

## Tests
- PlayMode, new: `ContextPanelSceneTests` (AppShell): the panel opens from ✦ with rows = `VisitListRule`'s; top ≥ 40 %; a seen place is last with ✓; a marker label crossing the top edge has given way, one above it has not; one Azu (`OneAzuSceneTests` helper).
- PlayMode, kept: `MainScreenSceneTests`, `GuidePanelPlacesTests`, `LivePanelViewTests`, `OneAzuSceneTests`, `ArScreenSceneTests`.
- EditMode, kept: `UiKitGuardTests`, `RulePurityTests`, `LiteralGuardSpecTests`.
- **Planted break, seen red once:** `TopLimit` ignores `top_min` → `ContextPanelSceneTests` (ceiling) red.

## Stop condition
Sheet gu-01 diff list: every element same / decided / not yet → block; filters green. A change in a card or Média file → stop, report.

## Report
`round-close` + sheets + diff lists + the measures table + the `TsListRow` before/after in the kit gallery.

## Open questions (rec. taken)
1. A zone row with no zone visit in the tour host: open the zone's first unseen place (rec.) and name the gap, vs hide the zone row.
2. The ⚙ stand-in until U-GU7: the Settings page action (rec.) vs no ⚙ until then (the head would change twice).
