# U-WC2-8a · world-container · softer re-snap, drag out, bar folds after 4 s
Size: S
Stage: build
Base: 30c9616
Paths: TileStories/Assets/Framework/Wall/**; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsCommandRows*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/**/CommandRows*; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/**; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset; TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs; TileStories/Assets/Framework/Services/Tests/**; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; proj_guides/domains/app-tab/kit.md; proj_guides/domains/app-tab/valores.md; proj_guides/domains/world-container/_world-container.md; TestEvidence/rounds/U-WC2-8a/*
Model: Sonnet + medium

Goal: a snapped piece can be dragged out of its spot and snapped again; the first snap gets the full celebration, later snaps a soft one, and a piece flying back after the wall is found again none. The piece's command bar opens on snap, stays ~4 s, then folds to a soft chevron that reopens it.
Replaces: the «snapped pieces can't be carried» lock in `WorldPiece.Carry`/`Owns` (U-WC2-2) — changed; bars always open — replaced by the fold.
Out: snap rule and tolerance (`SnapAidRule` overlap 10 %), flight, printer, standing (U-WC2-5), lost wall flow. No new kit part: an option on `TsCommandRows`.
Look: `domains/world-container/_world-container.md` §20c (decided: festa suave, barra ~4 s) and §19 row 6a; study `TestEvidence/rounds/U-WC2-STUDY3/study.md` §2 and §5 (lines 71-72, 85-86); mockups `proj_guides/_4.2_TileStories_Lab/design_review/wc2c/b2_snap1.jpg`, `b3_bar.jpg`, `b4_fold.jpg`, `b5_tap.jpg`, `e1_grab.jpg`, `e2_carry.jpg`, `e3_snap2.jpg`.

## Pack
- Decisions in force: §20c «uma peça encaixada fica encaixada, mas o visitante pode arrastá-la para fora; voltar a encaixar faz sempre festa, mais suave nas vezes seguintes»; «barra aparece quando a peça encaixa, fica ~4 s, depois esconde-se e deixa um chevron suave que a reabre». Premium gold seal + sparks on snap is a written exception (accepted 21 Dez).
- Study recommendation (followed until the developer answers): `SnapAidRule.Party(snapsOfThisPiece, cause)` → Full (1st) · Soft (corners flash + light haptic, no seal/sparks/cue) · None (return after relocalising). A press-and-move beyond the touch slop lifts a snapped piece; a tap only opens the bar. Bar: token `--ts-duration-bar-hold` 4 s, restarted by any touch on it; folds (300 ms, through the motion gate) to `TsCommandRows` World option `Folded` (small glass tab with a down chevron at the piece's base); tap on tab or piece reopens; one open bar at a time; stays open while a screen reader is on.
- Owners: `SnapAidRule` (pure rule) · `WorldPiece` (Carry/Owns, PlaceBar timer) · `TsCommandRows` (kit option) · `CelebrateEffect` · demo `WorldStatesDemo` · Editor 1.2.8 › Placing hints (read-only line «Celebrate again: Soft»).
- Restrictions: tokens only; motion through `UiMotion`; touch/sound/haptic through the kit's common tap; no client code; rule stays pure (RulePurityTests).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | first snap, bar open, bar folded, tab reopened, drag out, soft re-snap; 4 looks | img: TestEvidence/rounds/U-WC2-8a/resnap.jpg | matches the wc2c mockups' structure; fold tab readable in all looks | open |
| 2 | code | Party Full/Soft/None; drag-out lifts a snapped piece, tap doesn't; bar folds at 4 s, touch restarts, one open at a time | test: SnapAidRuleTests, WorldPlacingSceneTests | green, new cases named | open |
| 3 | editor | 1.2.8 › Placing hints shows the read-only «Celebrate again: Soft» line | test: WorldContainerEditorTests | green | open |
| 4 | data | n/a | n/a: no data keys | | open |
| 5 | settings | Reduce motion: fold is instant; sound/vibration settings respected by Soft | test: WorldPlacingSceneTests | green | open |
