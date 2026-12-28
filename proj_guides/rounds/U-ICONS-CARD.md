# U-ICONS-CARD · app-tab (Icons) · the card's last drawing names become kit functions
Size: S
Stage: build
Base: 7a8dc81e7
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/*; TileStories/Assets/Framework/Services/Tests/*/Icon*; TileStories/Assets/Framework/Services/Tests/PlayMode/IconsPageSceneTests.cs; TileStories/Assets/Framework/Card/Runtime/Sheet/Screen/CardIconKeys.cs; TileStories/Assets/Framework/Card/Tests/*/*Icon*; tools/kit_lint.py; tools/kit_lint.baseline; tools/tests/test_kit_lint.py; proj_guides/domains/app-tab/_app-tab.md; proj_guides/domains/app-tab/kit_use_audit.md
Model: Sonnet, medium

Goal: every icon the card asks for comes from the kit's function register (`TsIcons`), so the card names no drawing. The 9 card words that today point at a drawing name (`clock`, `access`, `ticket`, `sun`, `jumpTo`, `lines`, `grid`, `timeline`, `chat`, `chart`, `star`) map to kit functions; the missing functions enter `TsIcons` with their drawing, pair and mood like the 81 of U-ICONS-1, and show on the App tab's «Icons» page.
Replaces: the drawing-name half of `CardIconKeys.Kit` → deleted (the map holds only `TsIcons` functions). Saved words (`time`, `ticket`, …) stay valid.
Out: no change to the card's layout, blocks or Editor rows (U-CL-CARD-3). No new icon look (stroke, colour, duotone stay U-ICONS-PLAYFUL-B / U-ICONS-PRINTS).
Look: `domains/app-tab/_app-tab.md` rows U-ICONS-1, U-ICONS-PLAYFUL-B, U-ICONS-PRINTS and §2b «Ícones»; state: pronto.

## Pack
- Decisions in force:
  - `_app-tab.md` §2b: a function shows the register's icon (by function id); a missing function or drawing enters the kit first; a page never names a drawing (kit_lint §15/§16).
  - U-ICONS-1: Action pair = next action / State = current state; bold only when chosen; animated icons stop when hidden.
  - U-ICONS-PRINTS: Premium stroke 1.5 (chosen by him 24 Dez).
  - U-ICONS-PLAYFUL-B: one colour owner (`IconColourRule` + `TsIcon`), duotone by family in Playful, gold only on CTA.
  - Audit `kit_use_audit.md` C32: `lines` = Read and `star` = Rating already exist; 9 are missing: time, access, ticket, light, open block, menu, grid, timeline, chat, chart (gap 2).
- Mockups (open all): `proj_guides/_4.2_TileStories_Lab/design_review/icons_pick.html` and `proj_guides/_4.2_TileStories_Lab/design_review/icons_pick/refs/` (his reference icons; pick the drawing for each new function from the same family as its neighbours there); `TestEvidence/rounds/U-ICONS-PRINTS/` (icons_page, clients).
- Owners: `TsIcons` (register) · `IconPathRule` / `UiIcons` (drawings) · `IconColourRule` (colour family) · App tab «Icons» page (`IconsPageSceneTests`) · Editor icon popup (it lists the register, no new row).
- Restrictions: a drawing that does not read at 20 pt in the 4 looks is a question for him (🔔 with the print), not a silent pick.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | The new functions on the «Icons» page in the 4 looks, beside their family; each reads at 20 pt and keeps the family's stroke and duotone | img: TestEvidence/rounds/U-ICONS-CARD/icons_new.jpg | 4 looks, the new functions marked | open |
| 2 | design | The card blocks that use these words (Visit facts, actions, nav menu, grid, timeline, chat, chart, rating) show the same icons as before or the new kit one, nothing blank | img: TestEvidence/rounds/U-ICONS-CARD/card_icons.jpg | 4 looks | open |
| 3 | code | `CardIconKeys` maps every word to a `TsIcons` function; no drawing name left; kit_lint §15/§16 sees the card's map | test: CardIconKeysTests | every word → a register function | open |
| 4 | code | Each new function has its pair, mood and family like the U-ICONS-1 functions | test: TsIconsRegisterTests | green | open |
| 5 | editor | The Editor icon popup lists the new functions (it reads the register) | test: IconsPageSceneTests | new ids listed | open |
| 6 | data | Saved card words (`time`, `ticket`, `sun`-era data) still resolve | test: CardIconKeysTests | old words → same function | open |
| 7 | settings | n/a: no visitor choice | n/a: no visitor choice changes | | open |
| 8 | navigation | n/a: icons only | n/a: no path or Back change | | open |
| 9 | code | kit_lint baseline lines for the card's drawing names are gone | run: python tools/kit_lint.py | 0 new, card §15 lines removed | open |
