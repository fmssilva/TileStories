# U-DC1 · Card flow — the 5 states (WP-110)
Law: wall-panel.md WP-60..73, WP-98..110; navbar.md NB-02. Design: design_review/wp4_fluxo_cartao.html (+ wp3, wp2 "Plano Unity T1-T6"). Phone portrait first.

## States and moves (WP-110)
| State | What shows | Header / Mini | Moves |
|---|---|---|---|
| On tap | place panel in the world | On tap buttons | About → Half · Guide → Tablet + Mini · tap outside → closed |
| Half | card sheet at Half | ✕ · Screen\|Wall (none chosen, NB-02) · ↓ | Screen → Full · Wall → Tablet · ↓ → Mini · ✕ → closed |
| Full | card sheet at Full | ✕ · Screen\|Wall (Screen chosen) · ↓ | ↓ → Half · Wall → Tablet · ✕ → closed |
| Tablet + Mini | card in a wall panel + Mini | Mini: ✕ · name · ↑ (guide: ↺ 10 s left of the capsule, WP-108) | ↑ or tap on the Mini → Half · ✕ → closed |
| Mini only | Mini alone, camera clear | same Mini | ↑ → Half · ✕ → closed; guide Media → small pop above the Mini, right |
- One sense per control: chevrons = size, toggle = where. No ↑ at Half (Screen does it). No title in the header at Half (the hero's big title is the only one).
- «Back to its place» never on the Mini (WP-107; the panel's ⤢ does it, WP-100).

## Owners (lowest owner, no duplication)
- **Pure rule, new:** `Card/Runtime/Rules/Sheet/CardFlowRule.cs` — states, moves, what each header shows (toggle chosen index, chevron). EditMode tests.
- **Card sheet (exists: `PoiCardSheetView`, stops Peek/Half/Full in `SheetStopRule`):** new flow header (toggle + ↓) shown only when the host runs the flow (the app's main screen: `PoiCardHost.PeekIsTheMini`); galleries/old fixtures keep today's header. Mini only = the Peek stop held by the Mini (exists).
- **Toggle:** App tab `TsSegmented` (exists) gains "none chosen" (`Choose(-1)`, NB-02); chevron = `TsIconButton` "down" (exists).
- **CardOnWallView, new:** `Card/Runtime/OnWall/World/CardOnWallView.cs` — the card's blocks (a second `BlockStackView`, no header/bar/buttons, WP-01) in a 390×560 "frame" page, inside `WallPanelView` through `UiDocumentContent` (exists, WC); class "panel", cells `card.json › on_the_wall.world / .line` (exist), line kind "string" (WP-106).
- **Host (exists: `PoiCardHost`):** `Go(move)` runs CardFlowRule; opens/closes CardOnWallView; flow opens at Half.
- **Mini (exists: `TsMini`, `CardMiniFace`, `GuideMiniFace`, `MiniDriver`):** card face gets ↑ in the trailing slot (`TsMini.End`, exists); guide face: ↺ moved left of the capsule.
- **Entries:** On tap › About = action "card" (exists) → Half; On tap › Guide = `GuideActions.GuideHere` (exists) also runs a new Card action "card_wall" (Card registers it; Guide only names its key) → Tablet + Mini.
- **One panel per place (D8, exists):** the On tap panel hands over to the card; `OnTapHost.Close` no longer destroys a panel another client took.
- **Small Media pop (exists: `TsMini.Pop`, guide face draws it):** in Mini only `TsMini.PopAsMedia` (set by MainScreenHost from the flow) draws it as a panel above the Mini at the right, ≈56 %.
- **On tap line:** `OnTapHost` sets `panel.LineKind` from its plan ("string"), the same as the card's.

## Data · Editor
- Data: none new; `card.json › on_the_wall` (exists) read by CardOnWallView. Flow state = visitor session, not saved.
- Editor: no new row. `4.1 › Opens at` (open_stop) does not apply when the flow runs (the flow always opens at Half) → question for grey-out.

## Exists vs new
- Exists: sheet stops, Mini shell + faces + driver, Peek-is-the-Mini, WallPanelView + UiDocumentContent + line + gestures + ⤢ + edge guide, on_the_wall cells, On tap host, guide actions, back10 button.
- New: CardFlowRule, flow header (toggle + ↓), TsSegmented none, CardOnWallView, host Go/flow, Mini ↑, action "card_wall", OnTapHost hand-over guard.

## Tests
- EditMode: `CardFlowRuleTests` (every state × move; header per state), TsSegmented none.
- PlayMode: `CardFlowSceneTests` (main screen rig): Half header → Screen → Full → ↓ → Half → ↓ → Mini → ↑ → Half → Wall → Tablet (panel holds the card) → ↑ → Half → ✕ closed; by real taps where feasible.
- Touched fixtures: Mini/guide face fixtures (back10 order), On tap host fixture.

## Prints
- `design_review/u_dc1/<state>_<style>_<mode>.jpg`, whole phone screen, 5 states × Premium/Playful × light/dark.
