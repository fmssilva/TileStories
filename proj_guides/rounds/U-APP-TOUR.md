# U-APP-TOUR · app-tab · prints-only tour of the whole app as it is today
Size: S
Stage: build
Base: HEAD after U-CL-CARD-3-D
Paths: TestEvidence/rounds/U-APP-TOUR/*
Model: Sonnet, medium

Goal: one fresh set of prints of every main screen of the real app (not demo pages), so the developer can judge the whole app on 29 Dec. No code change; if a print needs a test helper, use the existing print tools (skill `visual-check`).
Out: any fix. A defect seen goes into the report with the print name, never fixed here.

## Pack
- Screens (real app, LivingRoom scene), each in Premium light and Playful dark, phone portrait; the 4 looks only where marked *:
  1. Home / wall at rest with markers*; 2. On tap on a place; 3. card Peek, Half*, Full*; 4. card «Contents» and the bar's chosen section; 5. near-empty card (lamp_economic) Half; 6. Média gallery of the lamp*; 7. item page: photo, video, audio, 3D (whatever exists); 8. item full screen; 9. item in the world (on the wall, snapped) with its helps; 10. the dock in the world; 11. Guide (Azu) on screen and in the world; 12. path list (breadcrumbs open); 13. Settings / onboarding page if present.
- Name each file `NN-<screen>-<look>.png`, and make one contact sheet per screen group (`tour_<group>.jpg`, ≤ 1600 px wide) with a caption under each tile: screen, look.
- Restrictions: Unity in the background; one owner; no test runs beyond what a print needs.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | every listed screen printed (or listed as missing with why) | img: TestEvidence/rounds/U-APP-TOUR/tour_card.jpg | prints exist | open |
| 2 | navigation | n/a: prints only | n/a: prints only | — | open |
| 3 | code | n/a: prints only | n/a: prints only | — | open |
| 4 | editor | n/a: prints only | n/a: prints only | — | open |
| 5 | data | n/a: prints only | n/a: prints only | — | open |
| 6 | settings | n/a: prints only | n/a: prints only | — | open |
