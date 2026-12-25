# U-WC2-SELECT-1 · world-container · who stays in the world when there is no room (WorldKeepRule)
Size: S
Stage: build (decided 25 Dez: the developer accepted the rule and the 10 recommendations, N3)
Base: (set to HEAD at start)
Paths: TileStories/Assets/Framework/Wall/Runtime/*; TileStories/Assets/Framework/Wall/Tests/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Wall/Editor/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/world-container/_world-container.md; tools/kit_lint.baseline; TestEvidence/rounds/U-WC2-SELECT-1/*
Model: Opus, medium

Goal: one pure rule decides which world pieces go back first when there is no room; the arrangement and the verb caps read it; clients only pass facts.
Replaces: hero = index 0 and `Oldest` by index in `WorldArrangeRule` (the rank seam from U-WC2-8f2 stays, now fed by the rule); `WorldBudgetRule.Over` order.
Out: clients passing their facts (About printer, item page, Guide: their own rounds, §19b); any look change.
Look: none new; state: pronto.

## Pack
- Decision in force: `_world-container.md` §20i keep rule (25 Dez accepted) and `TestEvidence/rounds/U-WC2-SELECT-STUDY/study.md` §2, §4, §6 (all 10 recs = decisions). Ladder, top = kept longest: Pinned (the open page's item, or the piece the Guide shows) > Active (newcomer / last touched) > hero (pinned, else first laid; importance never demotes it) > hand-moved (coverable, back only as last resort, oldest moved first) > the rest by importance group 1-3 / 4-6 / 7-10 (`ShownRule.Importance(block.tags)`, none = 1; lower group goes first) > oldest first inside a group (a touch renews age) > lower Order. Snapped: room never sends them back; Snap cap = 1 besides the pinned one, a 2nd replaces the 1st. A sent-back piece never comes back by itself. No per-page switch; no other signals.
- Zero config = today (untagged → pinned › active › hero › moved › oldest).
- Code: `Wall/Runtime/Rules/World/WorldKeepRule.cs` → `Rank(pieces)`; `WorldItem.Pinned/Importance` (runtime only); `WorldLayer.Arrange` hands them in; `WorldArrangeRule` (Kept, Oldest, hero) and `WorldBudgetRule.Over` use the rank.
- Editor: no new field. Help of the block row `places.a-poi.card.a-block-s-importance` gains «… and which pictures stay in the world when there is no room»; 1.2.8 › At once: one passive row «Which stay» + ▶ demo «Who stays» (editor-rows skill).
- Data: none new (reads `card.blocks[].tags.imp`). Settings: none. Navigation: pinned lasts while its page is open; leaving the page returns its pieces as today; a piece already in the world when its item page opens is pinned in place (no re-fly).
- Skills: unity-test-run, editor-rows, visual-check.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | Ladder per the Pack, one EditMode case per step + a planted case per step that goes red | test: WorldKeepRuleTests | green | open |
| 2 | code | Flows F1-F5 of the study as table cases (About forward read, item page, Guide, hand-moved, Depth) | test: WorldKeepRuleTests | green | open |
| 3 | code | Untagged = today: existing arrangement tests unchanged and green | test: WorldArrangeRuleTests | green | open |
| 4 | code | Snap cap 1 besides pinned; a 2nd replaces the 1st | test: PlaceGroupRuleTests | green | open |
| 5 | editor | help text + passive row «Which stay» with ▶ demo; EDITOR_INDEX + EditorIndex.json in step | run: python tools/round_check.py U-WC2-SELECT-1 | editor check ok | open |
| 6 | design | demo «Who stays»: before/after prints of F1 and F3 on the phone, Premium light | img: TestEvidence/rounds/U-WC2-SELECT-1/keep.jpg | looked at by Architect | open |
| 7 | data | none | n/a: reads tags.imp | — | open |
| 8 | settings | none | n/a | — | open |
| 9 | navigation | pinned in place when its item page opens; leaving returns as today | test: WorldArrangeSceneTests | green | open |
