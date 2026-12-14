# U-GU8 · Questions a little at a time, the page question, the repeat step · M · engine + skin (one round)
Brief for one worker round (**Opus**). Written 14 Dec by the Guide lead from GU1 §4-§5 (DC-335, 336, 345, 346, 347). The panel gains two content modes, a step and a repeat step, drawn with the same parts (head, rows, buttons); the rules are U-GU1's.

Read it whole first. Then read: `_ledger.md`, `U-GU1_go.md` (`ProfileAskRule`, `ToldRule`, `asked[]`, `told`), `U-GU3_go.md`, `U-GU7_go.md` (the rows the step's question writes the same field as), `../U-DC/_README.md`; `decisions/detail-card.md` DC-199 (the order of the guide's moments), DC-335, DC-336, DC-345, DC-346, DC-347; `media.md` MD-536 (first-time help never under another); `settings-explore-you.md` SE-17 (the reset button in Help and about), SE-22; `dc3_visitar_lugar.html` › `#gu1` §4, §5.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py Guide --focus Runtime/Ask Runtime/Rules Runtime/Tour` · `python tools/ctx.py AppShell --focus Runtime/Main Runtime/Onboarding` · `python tools/ctx.py Services --focus Runtime/Rules/Profile Runtime/Profile` · `python tools/ctx.py AppShell --focus Runtime` (only `AppMediaHost.cs`, the page question)

**Order and gates:** last of the Guide blocks: after U-GU7 (the How deep row and the profile writes), U-GU3/U-GU4 (the context states), U-MD4b part 2 (the gallery's filter the page question sets). **Cross-domain: Média** (the page question calls `MediaService.Filter`, existe; no Média file changes) and **Settings** (the reset button in Help and about is U-ST4's; it calls `GuideRegistrations.ClearAsked`, U-GU1). One Unity owner.

## Look reference (`screens_gu.json`; ×2)
- **gu-07** `dc3/gu1_07_first_step.jpg`: the first time the visitor picks a visit, the panel shows a short step: one question «Before we start: how much?» with Quick · Normal · Deep (minutes), [Start · 3 min] (main) and Skip (text). Read the panel's frame, the bar and the Azu through gu-01 (GU1b: covers, ✦ Selected, comet, the ▶ badge).
- **gu-08** `dc3/gu1_08_page_question.jpg`: on the Média gallery, now and then: «All 12, or just some?» Everything · Pictures · Videos & 3D · Then & now + [Show me] · Not now. Read the bar item through gu-04 (✦ Out).
- **gu-09** `dc3/gu1_09_history.jpg`: choosing a seen place: «We saw The Ribeira Palace earlier» + Go deeper · Another angle: Daily life · Something new: <neighbour> · The same again.
- **gu-09b** `dc3/gu1_09b_history_ticks.jpg`: the ✓ rows (drawn by U-GU3 in the vertical list; check only).
- Options not built: `gu1_07b` (offer bubble), `gu1_07c` (all at once).

## Goal
1. **The step** (DC-345): on a visit's start, `ProfileAskRule.Next(profile, ladder, moment)` gives one question or none; the panel shows the step (the question's row = the same control as the settings row of that field, from `GuideSettingsRows`, U-GU7) + [Start · N min] (N = `TourPlanRule` minutes at the chosen depth) + Skip. Start writes the field and `asked`, then starts; Skip writes only `asked` (the value stays). Interests at the next place, the tone later; never two in one step.
2. **The page question** (DC-346): at the offers' pace (7.4, `guidance.page_question`; the offer timer as built in U-DC10 — find the one: `GuideAskOfferRule` / `CardAskOfferView`), once per page kind per visit, never while the guide speaks nor over a first-time help (DC-199 order, MD-536): on the gallery «All N, or just some?» → a kind filter (`MediaService.Filter`, the gallery's own); Not now = not again this visit.
3. **The repeat step** (DC-347): a row of a seen place (U-GU3) → `ToldRule.Choices` → the step with the four choices; each starts the visit with its depth/interest/neighbour.
4. **Reset:** `GuideRegistrations.ClearAsked` (U-GU1) clears `asked` and `told`; «New visitor» clears both slices (check); U-ST4's «Show me tips and questions again» calls it (check the button is wired; if U-ST4 has not wired it, wire the call only).

## What exists
| Piece | State |
|---|---|
| `ProfileAskRule`, `ToldRule`, `asked[]`, `told`, `ClearAsked` | U-GU1 |
| the offer timer (DC-48, U-DC10) | existe: `GuideAskOfferRule`, `CardAskOfferView` |
| `MediaService.Filter` | existe (U-MD4a) |
| a step / repeat mode in the panel | nada encontrado |
| «Show me tips and questions again» | U-ST4 (Help and about) |

## Decisions (tick)
- [ ] DC-335, DC-336, DC-345, DC-346, DC-347 (the step), DC-199 (order), MD-536, SE-17 (the button), SE-22.

## Steps
0. Inventory + IDs + duplication audit (a second offer timer, a second profile writer) → plan gate.
1. Step mode + Start/Skip.
2. Page question on the gallery.
3. Repeat step.
4. Reset.
5. Visual walk: sheets gu-07, gu-08, gu-09 (+ gu-09b check) with diff lists.
6. Tests.

## Tests
- PlayMode, new: `GuideStepsSceneTests` (AppShell): first visit → the depth step, Start writes `length` + `asked`; second place → the interests step; never two; Skip; a seen place → the four choices; the page question once per visit, never while the guide speaks; reset clears.
- EditMode, kept: `ProfileAskRuleTests`, `ToldRuleTests`, `GuideAskOfferRule` tests if any, `RulePurityTests`.
- **Planted break, seen red once:** the step asks two questions on the first visit → `GuideStepsSceneTests` red.

## Stop condition
Sheets with filled diff lists; filters green; no Média file changed.

## Open questions (rec. taken)
1. The page question on other pages (item, card): the gallery only now (rec., the one print); others when a page gets its own question.
2. The repeat step's «Something new»: the nearest unseen neighbour (`VisitListRule` order, rec.).
