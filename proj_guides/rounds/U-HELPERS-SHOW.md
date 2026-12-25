# U-HELPERS-SHOW · app-tab · the final Helpers sheet for the developer (everything applied, choices in context)
Size: S
Stage: build
Base: 6c4494da4
Paths: TileStories/Assets/Framework/Services/Tests/PlayMode/*; TileStories/Assets/Framework/Wall/Tests/PlayMode/*; TileStories/Assets/Framework/Wall/Dev/*; TileStories/Assets/Framework/Services/Dev/*; TestEvidence/rounds/U-HELPERS-SHOW/*
Model: Opus, medium

Goal: one review sheet, from real Unity prints only (no staging), of every Helper as it is now in the kit AND applied in a client (the world container), 4 looks, phone portrait; plus the open look choices shown side by side in context, so the developer decides by looking.
Replaces: nothing (prints only; no runtime or token change). A defect seen → listed with its owner (token / kit part), not fixed here.
Out: changing values; HELPERS-1..4 code.

## Sheet (one jpg per block + one index.html that lays them out with the questions)
1. Kit page 1.2.5 Helpers in the Editor + the App-tab demo page (all helpers listed, with their rows).
2. In the world (LivingRoom or Panorama, whichever shows the wall): chevron run on the camera edge with the edge-light glow; phone + visitor-figure buttons; the 3D arrow; the visitor figure with floor chevrons incl. the diagonal way; the position pill beside the figure; move arrows on a held piece; snap Rim + soft re-snap; goal Stars / Medal; the show frame (fly/run/breathe) on screen and on the wall; minimap beacon on the search plate.
3. Choices in context (same frame, side by side):
   - edge-light strength 0.25 / 0.35 / 0.5 (Toward and edge glow);
   - the diagonal figure run as it is now (and a straight-arrow alternative if a token already gives it);
   - the edge-glow blob at the plate edge;
   - goal Next button: kit CTA (today) vs filled gold pill (mockup);
   - show-frame breath/glow on the dark interior wall (.55 / .14 today vs one step stronger).
4. Per block: what to look at, and the known faults with their owner.

## Pack
- Decisions in force: HELPERS-1..4 closed (BOARD); his rule «prints finais dos Helpers só no fim do domínio, tudo aplicado»; recommendations to state: brilho 0.5; CTA do kit; diagonal → his eye.
- Restrictions: real prints only; one prints session (one fixture, all looks); Unity behind; no value changes.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | every block printed in 4 looks, real Unity, nothing staged; choices side by side | img: TestEvidence/rounds/U-HELPERS-SHOW/sheet.jpg | looked at, each block readable | open |
| 2 | code | n/a: prints only | n/a: no runtime change | — | open |
| 3 | editor | 1.2.5 Helpers page printed | img: TestEvidence/rounds/U-HELPERS-SHOW/editor.jpg | looked at | open |
| 4 | data | n/a: no data change | n/a: prints only | — | open |
| 5 | settings | Reduced motion column on the run, figure and frame | img: TestEvidence/rounds/U-HELPERS-SHOW/sheet.jpg | still in Reduced | open |
| 6 | navigation | n/a: prints only | n/a: no path entry | — | open |
