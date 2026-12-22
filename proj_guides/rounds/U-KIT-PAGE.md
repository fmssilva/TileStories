# U-KIT-PAGE · app-tab · pages open from their button and come back as you left them
Size: L
Stage: plan (go from the developer for the round, 22 Dec; the plan comes back to me, then to him)
Base: 30ab7b7
Paths: TestEvidence/rounds/U-KIT-PAGE/*
Model: Opus, medium

Goal: every page skeleton (PageView, TsScreen screens, the card sheet) opens from the button that opened it and closes back to it, and gives the router its state by default: returning to a page shows it as you left it (scroll, open section, chosen point, filter, paused time), with no page wiring this by hand.
Replaces: the hand wiring of Visit / Keep / PageReturned in Card full view, Media item (AppShell `MediaPathLink`) and CardPath; the three replay flags (`PageView.Syncing`, Media's `_returning`, TakeoverView's quiet flag)
Out: plan only until the go: write only in the evidence folder; no Unity. The item skeleton (panels, Full) is U-KIT-ITEM, after this; the router itself (`RouterRule`) is unchanged.
Look: `domains/app-tab/_app-tab.md` «Plano por rondas» row U-KIT-PAGE

## Pack
- Source: `TestEvidence/rounds/U-KIT-SCAN/fixes.md` rows F1, F2; `state.md` (whole: contract 1–8, options A/B/C, the recommendation B); `motion.md` §2 (open from origin).
- Decisions in force: option B (developer's go, 22 Dec): a kit helper `PathPage` any skeleton composes, used by PageView by default. Page memory is the router's page state, not settings (`domains/settings/_settings.md` §1; NB-60..84, NB-63). The capture must be able to hold the item skeleton's panel heights and the Full state that U-KIT-ITEM will add (`domains/media/_media.md` §6, «Decidido 22 Dez»), so U-KIT-ITEM only adds fields.
- Owners: `Services/Runtime/Ui/Screens/PageView.cs`, `UiEffects.OpenFromOriginWhenLaidOut` / `CloseToOrigin`, Card `CardFullViewOpener.cs`, CardPath, AppShell `AppMediaHost.cs` / `MediaPathLink`, the router port in Services.
- Plan must give: the `PathPage` API (one call a page makes), what PageView does by default, each caller moved (Card full view, Media item, CardPath) and in what order, the one replay flag, open/close from origin in the skeleton, the guard (a page calling Visit/PageReturned by hand outside PathPage = red), prints (open/close × 4 looks), ≤ 6 build acceptance rows, and whether it splits into 2 build rounds.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | build plan: PathPage API, defaults, callers moved, replay flag, guard design | file: TestEvidence/rounds/U-KIT-PAGE/plan.md | ≤ 3 pages | open: missing TestEvidence/rounds/U-KIT-PAGE/plan.md |
| 2 | design | prints planned: open from origin / close back, 4 looks; return shows the page as left | file: TestEvidence/rounds/U-KIT-PAGE/plan.md | 1 section | open: missing TestEvidence/rounds/U-KIT-PAGE/plan.md |
| 3 | data | the state a page captures (fields, who owns each), and room for U-KIT-ITEM's fields | file: TestEvidence/rounds/U-KIT-PAGE/plan.md | 1 section | open: missing TestEvidence/rounds/U-KIT-PAGE/plan.md |
| 4 | editor | n/a: no Editor rows (the path is read-only in 1.2.6) | n/a: plan only | — | done |
| 5 | settings | n/a: page memory is not settings | n/a: plan only | — | done |

Proofs: `img:` · `test:` · `run:` · `file:` · `n/a: reason`. Closed round → the file is deleted (git keeps it).
