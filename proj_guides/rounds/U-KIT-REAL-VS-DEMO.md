# U-KIT-REAL-VS-DEMO · app-tab (kit) · the same parts in the real app, beside the demo: which is better becomes the default
Size: S
Stage: build (prints only, no plan stage)
Base: f9791a9ee
Paths: TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/TestKit/*; TestEvidence/rounds/U-KIT-REAL-VS-DEMO/*
Model: Opus, medium

Goal: U-KIT-DEMO-SHEET printed every App tab demo page (`TestEvidence/rounds/U-KIT-DEMO-SHEET/`, index.json, area sheets). The developer (29 Dez): «the real app pages in Unity may already be better than the demo; in that case we use the Unity real-app look as the default». This round prints the SAME parts as the real app shows them, and puts them side by side with the demo and the decided mockup, so he can pick per part.
- For every part in `index.json` that the real app shows, find where it appears in the real app (LivingRoom scene: wall, On tap, card in each state, dock, Media gallery and item page, top bar on card/Media pages, nav bars main + card, search, notices, Guide panel, helpers in the world container, settings/onboarding if reachable).
  - Print it there at 1x through `ScreenPrint`, 4 looks, with the same situations where they apply (over content scrolling, over the wall).
- **One sheet per part (or per kit area):** 3 columns per look: MAQUETA (the decided mockup, from the domain doc) | DEMO UNITY (from U-KIT-DEMO-SHEET) | APP UNITY (new print). Clear labels on every cell.
- **Per part, one line:**
  - **same:** demo = app;
  - **app better:** what, and why, judged against the mockup's design language (material, hierarchy, colour, light);
  - **demo better:** what;
  - **both off the mockup:** what.

  For «app better», name exactly what the app does differently (look option, token, client override, file:line). The Architect turns it into the default only after the developer agrees.
- Also list the parts the real app draws without the kit part (local look), with file:line. These are U-KIT-ONE-LOOK input.
- **Fix nothing.** Prints and the comparison only.
- Note: U-KIT-GLASS-SEEN is paused with its glass fix in the working tree (not committed). The prints include it; say so on each sheet.
- Build the developer's page:
  - one HTML page in `TestEvidence/rounds/U-KIT-REAL-VS-DEMO/artifact/`, in PT-PT;
  - at the top, in a red bold box, ONLY the parts where app ≠ demo, each with a recommendation (green): which to keep as the default;
  - then the sheets.
  - Do not publish: the Architect publishes.

## Pack
- Decision in force: the default decided on the demo is the app's value; clients create parts with no look arguments (developer, 29 Dez). New (29 Dez): if the real app's look is better, he may choose it as the default; the choice is his, per part.
- Reuse `KitDemoSheetPrintsTests` and the real-app print walk (`Prints_TheRealApp_FourLooks` of U-KIT-GLASS-SEEN, `ScreenPrint`).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | per part: mockup / demo / app, 4 looks, labelled, one verdict line | img: TestEvidence/rounds/U-KIT-REAL-VS-DEMO/index.jpg | every part the app shows | done |
| 2 | code | list of local looks in clients (file:line) | file: TestEvidence/rounds/U-KIT-REAL-VS-DEMO/local_looks.md | listed | done |
| 3 | navigation | n/a: prints only | n/a: prints only, no navigation changed | — | done |
| 4 | editor | n/a | n/a: prints only, no Editor row | — | done |
| 5 | data | n/a | n/a: prints only, no data key | — | done |
| 6 | settings | n/a | n/a: prints only, no visitor choice | — | done |
