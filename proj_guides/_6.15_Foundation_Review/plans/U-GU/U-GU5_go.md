# U-GU5 · The chat under the ceiling: scroll, grabber, any height, snap to the Mini, ⌄ → Mini · M · skin (one round)
Brief for one worker round (**Opus**). Written 14 Dec by the Guide lead from GU1 §6 and GU1b §4 (DC-348, 356, 362, 363). The conversation stays in the one Guide panel (`GuidePanelView`, its Thread), never a page; it gains the sheet's grabber and a snap into the Guide Mini that U-GU6 finished.

Read it whole first. Then read: `_ledger.md`, `U-GU6_go.md` (the Mini it snaps into), `../U-DC/_README.md`; `decisions/detail-card.md` DC-85, DC-197, DC-291, DC-313, DC-337, DC-342, DC-348, DC-356, DC-362, DC-363 (it quotes MD-500 and DC-348: what changes and what stays); `media.md` MD-500, MD-531; `dc3_visitar_lugar.html` › `#gu1b` §4, `#gu1` §6.

Worker rules: `__AI_worker.md`. Skills at STEP 1: `visual-check`, `unity-playmode-fixture`, `unity-test-run`, `round-close`.

**ctx:** `python tools/ctx.py Guide --focus Runtime/Ask Runtime/Rules/Ask` · `python tools/ctx.py AppShell --focus Runtime/Main` · `python tools/ctx.py Services --focus Runtime/Ui/Components/Surfaces Runtime/Ui/Shared`

**Order and gates:** after U-GU6 (the Mini's ‹ ⌃ and the fold exist). One Unity owner. Touches the panel in its three places (main, floating over the card, the card's own): the card files are read only.

## Look reference (`screens_gu.json`; ×2)
- **gu-10** `dc3/gu1b_10_chat.jpg` (binding): the chat at its full height: the top at 338 pt = the 40 % ceiling; the grabber (the `TsSheet` handle, 36 × 5 pt) at the top centre; head «Answering you…» + «Azu, your guide» + Azu M with **❚❚** (talking: a tap pauses), ⚙, ⌄ (DC-313 as built in U-DC22: check, no change); the context once as a body line «YOU'RE LOOKING AT · The wall · 3 places in view»; the messages under it **scroll, with a fade at their top** (the oldest bubble fades under the context line); the visitor's bubble (accent, right), Azu's bubble («✦ Azu» + text, left); the pills «Show me on the wall» (eye icon) + a question pill; the field with the mic. Live comet on the rim.
- **gu-10s** `dc3/gu1b_10s_chat_snap_strip.jpg`, frames 1-3 (binding): 1 hold the grabber (top 338) · 2 drag: any height, the top anywhere between the ceiling and the minimum (top 470: head + context + one bubble + pills + field) · 3 past the minimum: the head alone (top 660) · 4 released below the minimum: it becomes the Guide Mini in the bar's place (top 756). **Frame 4's buttons are B: read gu-11 (A) for the Mini.**
- **gu-10b** `dc3/gu1c_10b_mini_show_optA.jpg` + `dc3/gu1_10b_shown_on_wall.jpg`: «Show me on the wall» → the panel folds into the Mini «Showing you» and the gold corners frame the place on the wall (DC-197, MD-531).
- Earlier, kept: `domains/detail-card/screens/dc-04-chat.jpg` (the chat as built: bubbles, field), `dc-05-recorder.jpg` (the recorder in the field).

## Goal
1. **Scroll + top fade** (DC-362): the Thread part scrolls under the head and the context line; a fade at its top (`FadeEdgeRule`, top edge); the newest line in view after each answer; the `ThreadShown` cut of today (the last N lines) becomes «all lines, scrolled to the end» (check what LY2-17's `FitLow` needs on a low screen: keep its steps).
2. **Grabber + height** (DC-356, DC-362): the chat state shows a grabber at the panel's top (the App tab's `TsSheet` grabber look; reuse its element or its USS class, never a second grabber); a drag sets the panel's height continuously between the minimum (the head alone) and the ceiling (`main.guidePanel.top_min`, U-GU1/U-GU3); release keeps the height (session only); a tap on the grabber toggles ceiling ↔ the height before (as `TsSheet`'s tap toggles).
3. **Snap to the Mini** (DC-362): released below the minimum → `GuideShowRule.Fold`-like moment «to the Mini» (the panel collapses into the Guide Mini in the bar's place, the conversation kept; ⌃ on the Mini reopens it at its last height).
4. **⌄** (DC-363): in the chat ⌄ = to the Mini (as 3, in one tap); in the context panel without a conversation ⌄ = close (back to the button; MD-500 as before); on the Mini ‹ = into the button (U-GU6). Reduce motion: cuts.
5. **«Show me on the wall»** (DC-348): the pill after an answer about the wall (existe? check the answer's actions: `GuideShowRule.Show` + the target; the Ask answers are M15's: until then the pill shows on the stand-in answer only if the stand-in names a target — if nothing produces it, name it «not yet → M15»).
6. Head and context as built (DC-313, DC-291): no change; check in the sheet.

## What exists
| Piece | State |
|---|---|
| `GuidePanelView.Thread`, `ThreadShown`, `FitLow` (LY2-17), `Collapsed` | existe |
| `GuideThread` (the place's conversation) | existe: Guide/Runtime/Ask |
| `TsSheet` grabber (36 × 5 pt in a 48 pt target, a tap moves one stop), `HeightChanged` | existe: Services/Runtime/Ui/Components/Surfaces |
| `FadeEdgeRule` | existe |
| `GuideShowRule.Show`/`Fold` | existe / U-GU6 |
| chat head DC-313 (`ask_answering` «Answering you…») | existe (words + head) |
| panel height drag | nada encontrado |

## Decisions (tick)
- [ ] DC-356 → DC-362, DC-363 (with MD-500, DC-348 as amended), DC-342, DC-313, DC-291, DC-337, DC-348 («Show me on the wall»), DC-197, DC-85, MD-531.

## Steps
0. Inventory + IDs + duplication audit (any second grabber or drag code: `TsSheet`'s `SheetMotion`/stop rules are the one) → plan gate.
1. Scroll + fade.
2. Grabber + drag + snap + ⌄.
3. The pill check.
4. Visual walk: sheet gu-10, the four frames of gu-10s (your four prints side by side, the same sheet), gu-10b; diff lists; measures (top per frame).
5. Tests.

## Tests
- PlayMode, new: `GuideChatSceneTests` (AppShell): 8 lines scroll and the last is in view; a drag to 470 pt holds; a release under the minimum leaves the Mini with the thread kept; ⌃ reopens at the last height; ⌄ in the chat → Mini; ⌄ in the context panel (no conversation) → closed.
- PlayMode, kept: `GuidePanelPlacesTests`, `CardAskOfferSceneTests`, `GuideShowSceneTests`, `ReadAlongSceneTests` (the lit line in the last bubble, DC-199).
- **Planted break, seen red once:** ⌄ in the chat closes instead of folding → `GuideChatSceneTests` red.

## Stop condition
Sheets with filled diff lists; filters green; the card's own panel at rest (dc-03) unchanged (before/after).

## Open questions (rec. taken)
1. The chat's remembered height: per session (rec.) vs per visit saved.
2. The pill «Show me on the wall» before M15: only where an answer names a target (rec.); never invented.
