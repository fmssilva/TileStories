# U-CL C1 · Playful line + Playful glass (component round 1)
Method: component rounds (developer, 16 Dec). One component type across the WHOLE project. First one example page per case with 5-6 GOOD options, the developer decides, then it propagates everywhere. Scope = Playful light + Playful dark (Premium untouched; any Premium pixel change = a bug).

## Developer's words (verbatim, AT1 comments)
- 16 Dec: «os contornos no playful quero mais desenhados à mão com um traço de pintor suave e minimalista mas assim a notar-se que é feito à mão, um pouco irregular, com diferentes grossuras, mas sempre leve e limpo e minimalista...»
- 16 Dec: «meter glass, linhas irregulares nos playfuls. já disse isto 800 vezes»
- 15 Dec: «as linhas de botões e playful porque passaram a ser formas em vez de desenhadas à mão? eu quero desenhadas à mão no geral, só não exageradas em termos de traços. um traço fino e elegante e bem desenhado com arte e leveza e minimalismo... MAS desenhado à mão»
- 15 Dec: «os ícones e botões estão muito bold no playful dark, fica tudo um borrão de tinta. tem de ser mais limpo e minimalista... menos gritante. é para ser mais extravagante que premium mas manter bom design»
- 15 Dec: «no playful dark os botões estão muito brilhantes demais. o texto é importante dar bom contraste, mas os botões podem ser mais suaves... base branca dos botões mais suave, com uma transparência»
- 15 Dec: «reduzir estes bolds no playful, está difícil de ler» · «no dark playful este azul + dourado está com muito mau aspeto» · «falta mais brilho e animação no playful dark» · «no playful vamos também experimentar com transparências»
- Decision lines: app-tab.md AT-206 (this round), AT-197 (nav bar = B frosted pill; dark: a see-through frosted pill too; the nav bar itself is round 3, but its Playful LINE is this round), AT-64/72/137 (today's hand line).

## Owner and where-used
- Owner: `HandShapeRule` + `TsRoughFrame` (one painter), the `--ts-hand-*` / stroke tokens in Theme.default.asset. U-CL master row «Hand line».
- STEP 1 inventory (in the plan): every element in the project that draws a Playful outline, lip, underline or rule — kit parts AND domain pages (card, Media, guide, entry, explore, camera, find, settings, Editor demo pages). For each: does it use the one painter, or a USS border / own Painter2D / own `.ts-style-*` rule? Every non-painter outline is a defect to fix in the propagate step. Add or tighten a guard so a Playful outline not drawn by the painter fails.

## Options step (then STOP)
- Example pages, one per case: a button and chip row, a panel on the page, a panel over the camera (glass), the nav bar pill, a field / search bar, a list row. Use the App-tab demo pages (guide, item, gallery, settings) — full pages, never crops.
- 5-6 GOOD options for the line, each a coherent whole and different in kind (examples to beat, not to copy: thin painter's stroke with pressure taper; double-pass sketch line; ink line with slight wobble and open corners; pencil grain; brush with dry ends). Each option states its stroke width range, irregularity, corner treatment, colour in light and in dark.
- Playful glass: 3-4 good options for the Playful panel and button faces (see-through amount, frost, soft white base in dark rather than glaring white, glow on the chosen item), shown WITH the recommended line.
- Bold reduction in Playful dark: icon stroke and label weight options inside the same sheets (cleaner, less ink).
- Every sheet: Playful light AND Playful dark, same page, same frame; recommendation first; one sentence per option saying what it is; contrast numbers for words on glass (worst 5 % ground, ≥ 4.5).
- Look at each sheet as a designer before handing it in (design-study skill, visual-check §1). Weak or near-identical options are dropped, never padded. Never «today» as an option; today goes in a separate reference column.
- STOP after the sheets. The Architect gates them and puts them in the developer's new decision doc.

## Propagate step (after the pick, on GO)
- The picked line and glass at the owner only (tokens + painter); every domain outline found in STEP 1 moved onto the painter; where-used sheet (every page that changed, before | after, Playful light + dark); golden prints + a pixel test lock the component.

## Rules
- Files you touch leave clean: header ≤ 3 lines, no other comments, smells fixed, structure re-read; `python tools/comments_check.py <base>` = 0 at finish (`20` §3, `60`).
- Tests: Feature tier only (the painter's fixtures, the guards, ComponentKitViewTests, the demo-page prints). Watcher method: no `get_test_job` before `[TestRun] ended`, never `wait_timeout`. Report the TestRunBoundary lines.
- Unity is open (the developer's). Never restart it; heavy lock; Preflight before each run.
