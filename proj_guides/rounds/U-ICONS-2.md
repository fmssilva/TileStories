# U-ICONS-2 · app-tab · client domains ask icons by function (AppShell, Guide, Find, Wall, Media)
Size: M
Stage: plan
Base: 7921460
Paths: TileStories/Assets/Framework/AppShell/*; TileStories/Assets/Framework/Guide/*; TileStories/Assets/Framework/Find/*; TileStories/Assets/Framework/Wall/*; TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/Services/Runtime/Ui/*; TileStories/Assets/Framework/Services/Runtime/Data/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Editor/*; TileStories/Assets/Framework/PoiEditor/Tests/*; proj_guides/domains/app-tab/*; proj_guides/domains/*/_todo.md; TestEvidence/rounds/U-ICONS-2/*
Model: Opus, medium

Goal: every client page outside the Card asks the kit for an icon by its function (`TsIcons`), never by drawing name, so the colour (PlayfulB), the stroke and future swaps reach every page from one place; the developer can show labels under icons.
Replaces: drawing-name calls in AppShell, Guide, Find, Wall, Media: migrated; old drawing names in wall JSON: converted by the loader.
Out: the Card (U-CL-CARD-2, incl. `PoiCardSheetView.cs:95` and the card nav bar popups); demo pages (U-ICONS-DEMO); new drawings beyond the decided ones.
Look: `_app-tab.md` rows U-ICONS-2, U-ICONS-PRINTS, U-ICONS-PLAYFUL-B ✓; prints `TestEvidence/rounds/U-ICONS-PRINTS/*`, `design_review/icons_pick/pf_all.jpg`.

## Pack
- Decisions in force (from the U-ICONS-2 row; where he gave no answer, the Architect's recommendation stands):
  - `ActionDef`, `ItemRef` ("" = the function's own icon), ArStatus, Network, Zoom, WallPanel, PathList go through the registry; old names converted on load.
  - Premium base stroke: B 1.5 (today 2), also the Card's bar in U-CL-CARD-2; bold only for chosen in Playful; the nav bar uses the normal stroke (P10).
  - «move» = his drawing (hand with index finger, tap arc, arrow right; kit stroke), not the cross arrows. Rest of the option sheet = the 1st of each line (P9); Fit, Turn your phone, Filters, Stories as his images (P7); AR = letters «AR» in scan corners (P8).
  - Editor › Icons: «Show icon labels» box (default off) + a «Label» field per icon, shown in the app only when on (data `app/icons.json › show_labels`, `labels{function}`; words in `.words`).
  - A wall never changes an app function's icon: it only picks from the list.
  - Each page where icons change is cleaned whole in this round (tokens, kit parts, stale comments, Editor/data/settings/navigation per the domain plan; rule in `__AI_worker.md`).
- Owners: `TsIcons` registry, `IconColourRule`, `TsIcon`; Editor 1.2.4 › Icons; `app/icons.json`.
- Guard: a rule that goes red when a page names a drawing outside the registry (allow-list that only shrinks; Card files listed until U-CL-CARD-2).
- At the end: re-shoot the client pages (Media item, card nav bar, main bar, Guide in card, Guide floating) in 4 looks with «Use icon colour» on and off.
- Skills: page-build, editor-rows, visual-check, unity-test-run.
- Plan first (M): the list per domain of old calls (file:line count), the 6 dimensions, the slices and their order, risks, questions with recommendations; then wait for my go.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | client pages in 4 looks, colour box on and off; Premium stroke 1.5; move/fit/AR drawings | img: TestEvidence/rounds/U-ICONS-2/clients.jpg | icons from the registry, colour in Playful | open: missing TestEvidence/rounds/U-ICONS-2/clients.jpg |
| 2 | code | no client page outside the Card names a drawing | test: IconRegistryTests | green; allow-list = Card files only | open: no results newer than the code in TestEvidence/rounds/U-ICONS-2 |
| 3 | editor | «Show icon labels» + «Label» per icon, real click test | test: IconColourEditorTests | green | open: no results newer than the code in TestEvidence/rounds/U-ICONS-2 |
| 4 | data | old drawing names in wall JSON convert on load; `show_labels`, `labels` round-trip | test: IconRegistryTests | green | open: no results newer than the code in TestEvidence/rounds/U-ICONS-2 |
| 5 | settings | n/a: author choice only, no visitor key | n/a: author only | n/a: author only | done |
| 6 | navigation | n/a: no page change | n/a: no page change | n/a: no page change | done |
