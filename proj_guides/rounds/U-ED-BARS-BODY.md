# U-ED-BARS-BODY · PoiEditor · drop the commands-body row the kit removed
Size: S
Stage: build
Base: a80c2f0
Paths: TileStories/Assets/Framework/PoiEditor/EditorIndex.json; TileStories/Assets/Framework/PoiEditor/Tests/EditMode/ComponentsEditorNodeTests.cs; proj_guides/domains/app-tab/kit.md
Model: Sonnet + medium

Goal: Editor 1.2 «Bars & rows» shows only rows whose token exists; ComponentsEditorNodeTests green again.
Replaces: index row `app.design-system.bars-rows.commands-body`: deleted
Out: no kit, token or theme change; no other index rows; other people's uncommitted PoiEditor test files untouched.
Look: n/a (Editor row removal)

## Pack
- Decisions in force: «a grouping container paints nothing» (kit rule, _app-tab.md); 805ee22 removed `CommandsBody` from `ComponentPicks.BarTokens` («body paints nothing») but left the index row (found in U-KIT-FIX-C: index 35 rows under ap:bars-rows, test expects 34).
- Owners: `PoiEditor/EditorIndex.json` row app.design-system.bars-rows.commands-body; skill editor-rows.
- Restrictions: one Unity refresh per batch, no focus calls; if any saved design.json still holds a commands-body pick, report it, do not migrate.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | editor | the row is gone from the index; the node draws its rows from the index | test: ComponentsEditorNodeTests | all green | open: no results newer than the code in TestEvidence/rounds/U-ED-BARS-BODY |
| 2 | code | n/a: no runtime code | n/a: index only |  | done |
| 3 | design | n/a: nothing on screen in the app changes | n/a: Editor row removal |  | done |
| 4 | data | no saved design.json reads the removed pick (report what grep finds) | run: grep -rn commandsBody TileStories/Assets/Resources | none or listed | open: only `python <repo script>` is allowed |
| 5 | settings | n/a: no keys | n/a: Editor row removal |  | done |
