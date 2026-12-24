# U-KIT-TOPBAR-C · app-tab · the top bar skeleton done right before any client
Size: M
Stage: plan
Base: ceb9e45
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Dev/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Editor/Design/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; proj_guides/domains/app-tab/*; TestEvidence/rounds/U-KIT-TOPBAR-C/*
Model: Opus, medium

Goal: `TsTopBar` (and `TsTopBar.Filters`) is one skeleton every page uses the same simple way: full width of its parent, up to the parent's top edge, a smooth gradient over the whole bar height, every head element inside it on the gradient, kit buttons only; the optional filter row only adds height and the separator line.
Replaces: any bar look that leaves gaps, a band gradient, or head elements outside the bar: merged into `TsTopBar`.
Out: client pages (Card Half/Full + menu → U-CL-CARD-2; dock in the world → after the dock mockup; Takeover → U-CL-CARD-3; Explore → U-CL-SHELL). This round changes the kit and its demo page only; clients pick it up through the skeleton where they already use it, and any client that breaks is listed, not patched locally.
Look: `_app-tab.md` row U-KIT-TOPBAR-C (his rule, 24 Dez), rows U-KIT-TOPBAR ✓ (line A, solid band for filters) and U-TOPBAR-AUDIT; defect print: `TestEvidence/rounds/U-TOPBAR-PRINTS/topbars.jpg` row card_full (bar narrower than the parent, gap on top, gradient jumps in the last mm, ✕ outside the bar, black non-kit buttons).

## Pack
- His rule (24 Dez): (1) full width of the parent container, up to its top edge; (2) smooth gradient from 0 (bottom) to 90 % (top) across the whole bar height; (3) ✕ / ‹, title, path, action buttons all inside the bar, over the gradient; (4) buttons are kit buttons (glass, states, touch); (5) with filters only the total height changes and the separator line (line A) enters.
- Owners: `TsTopBar`, `TsTopBar.Filters`, `TopBarRule`, `TsScrollPage`/`PageView` (who hosts the bar), tokens of the bar gradient; Editor 1.2.3 rows of the bar if any.
- Guard: a test that fails if a page puts a head element (close/back/title/actions) outside `TsTopBar`, and a pixel/geometry test that the bar spans the parent's width and top and that the gradient is monotonic over its full height.
- Skills: page-build, visual-check, unity-test-run, editor-rows (if rows change).
- Plan first (M): what the skeleton does today vs the rule (with file:line), why the card_full print looks as it does (is it TsTopBar or a card-owned head?), the 6 dimensions, the demo page states, the list of clients that will change look through the skeleton and the ones that need their own round, risks, questions with recommendations; then wait for my go.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | demo page of the bar in 4 looks: title only; title + path; + 2 buttons; + filters; card Full and dock cases reproduced on the demo | img: TestEvidence/rounds/U-KIT-TOPBAR-C/topbar.jpg | his rule 1-5; matches the decided mockup language | open |
| 2 | code | head elements only inside `TsTopBar`; bar spans parent width and top; gradient smooth 0→90 % over full height | test: TopBarRuleTests | green | open |
| 3 | editor | n/a unless a bar row changes (then real click test) | n/a: no row planned | n/a | open |
| 4 | data | n/a: look only | n/a: look only | n/a | open |
| 5 | settings | n/a: no visitor key | n/a: no visitor key | n/a | open |
| 6 | navigation | ✕ / ‹ inside the bar keep their path behaviour | test: TopBarRuleTests | green | open |
