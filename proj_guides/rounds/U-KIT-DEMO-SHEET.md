# U-KIT-DEMO-SHEET · app-tab (kit) · prints of every App tab demo page: the reference the developer confirms
Size: S
Stage: build (prints only, no plan stage)
Base: bb5e1b1ad
Paths: TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/TestKit/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TestEvidence/rounds/U-KIT-DEMO-SHEET/*
Model: Opus, medium

Goal: the developer confirms the kit's defaults by looking at the App tab demo pages. They are the reference for U-KIT-ONE-LOOK, where every client uses the part plainly with its defaults. This is a prints-only round: no code or look changes.
- Print **every** App tab demo page and row, in 4 looks, at 1x through `ScreenPrint`, in the state the app uses by default. This covers:
  - components: buttons and states, icons, chips, fields, segmented, switch, slider, notices, list rows, nav bars (main and card), top bars (page, over picture, over text, with filter row), dock head, path list, helpers, wash, timeline, media frame, commands;
  - skeletons: page, scroll page, item page, sheet, place float, panel.
- Each sheet is labelled DEMO UNITY, with the part name, the look and the state, plus the Editor node of its default (1.x).
- Make **one contact sheet per kit area**: surfaces, buttons, icons, chips/fields, bars, path, helpers, page skeletons, media parts, motion snapshots. Make an index listing every part and whether it has a demo row. A part with **no demo row** is listed as a gap; never invent a look for it.
- **Situations the developer asked for (29 Dez):** the top bar and the nav bars (main and card) each shown **over a content page while scrolling** (text and components passing under, 3 scroll positions) and **over the camera/wall** (wall photo behind, 3 positions: tiles, sky, busy area), in 4 looks. The same for the dock head and the search bar over the camera.
  - If the demo page has no row for a situation, add a **demo-only** row in `ComponentGallery` that hosts the part with **no look arguments** (defaults), over a scrolling text page or over the wall photo. No change to any kit part or client.
- **Critical look:** for every print, say in one line what looks wrong against the decided mockups (the mockup paths are in each domain doc). Mark ✅ / ❌ (what) / ❓ (never decided). **Fix nothing** in the kit in this round; the ❌ list is the output.
- Note: U-KIT-GLASS-SEEN is paused with its glass fix in the working tree (not committed). The prints include it; say so on each sheet.
- Do not use option sheets: only the default row («as the app»). If a demo page shows no default row, mark it as a gap.

## Pack
- Decision in force: the default decided on the demo is the app's value (developer, 29 Dez). Clients create parts with no look arguments.
- Run after U-KIT-GLASS-SEEN, so the glass shows at its token.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | one labelled sheet per kit area, 4 looks, 1x, defaults only; index with gaps | img: TestEvidence/rounds/U-KIT-DEMO-SHEET/index.jpg | every part shown or listed as gap | done |
| 2 | code | n/a: prints only | n/a: prints only (a demo-only gallery row + an [Explicit] print test) | — | done |
| 3 | navigation | n/a | n/a: no page path changes | — | done |
| 4 | editor | each part names its Editor default node | img: TestEvidence/rounds/U-KIT-DEMO-SHEET/index.jpg | listed | done |
| 5 | data | n/a | n/a: no data file changes | — | done |
| 6 | settings | n/a | n/a: no visitor choice | — | done |
