# U-KIT-DOCK-ROOM · app-tab (kit) · the dock's room ends at the top of the nav bar
Size: S
Stage: build
Base: f3db5655d (start after U-HEALTH closes)
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Media/*; TileStories/Assets/Framework/AppShell/*; TestEvidence/rounds/U-KIT-DOCK-ROOM/*; proj_guides/domains/app-tab/_app-tab.md; proj_guides/domains/app-tab/kit.md; proj_guides/BOARD.md
Model: Opus, medium

Goal: The dock (`TsSheet` in dock mode) counts its room only down to the top of the nav bar, not to the screen bottom. A low dock has no empty band under its row, and an open dock's grid row is never partly behind the nav bar. Every dock client gets this from the kit, with no page code.
Replaces: any per-page bottom padding or offset that worked around this: deleted
Out: The look of the dock head (U-KIT-DOCKHEAD, option C), the dock heights per block that the visitor saved (cm), the Peek/Half/Full stops of the card sheet.
Look: `TestEvidence/rounds/U-DOCK-WORLD-STUDY/c_closed_*.jpg` and `c_open_*.jpg` (decided C, 24 Dec): the grid row ends above the nav bar. Today's Unity state: `TestEvidence/rounds/U-KIT-DOCKHEAD/dock.jpg`.

## Pack
- Decisions in force: decided 24 Dec, option C for the dock in the world (head = kit TsTopBar, flat filters). U-KIT-DOCKHEAD follow-up: «the dock's room counts up to the top of the bar».
- Mockups (open all): `TestEvidence/rounds/U-DOCK-WORLD-STUDY/c_closed_pl.jpg`, `c_open_pl.jpg`, `c_open_yd.jpg`; `dock_world.jpg`.
- Owners: code `TsSheet` (`Motion.Available`, `layout.height`, `DockHeightRule`, `SheetStopRule.Compute`); the nav bar's height comes from its kit owner (NavBarRule / the app shell), never a number in the dock. Editor: none new. Data: none.
- Restrictions:
  - one owner: the room rule lives in `TsSheet`/`DockHeightRule`, read from the nav bar's live top;
  - no look literals;
  - with no nav bar (a full-screen page), the room is the screen bottom as today;
  - the card sheet (not a dock) is not changed in this round (U-CL-CARD-SHEET).

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | Dock closed (low) and open, 4 looks: no empty band under the row; the open grid's last row ends above the nav bar's top, as in C | img: TestEvidence/rounds/U-KIT-DOCK-ROOM/dock_room.jpg | matches c_closed/c_open | open |
| 2 | code | The dock's available height = the top of the nav bar minus the dock's top; the stops and the saved cm are clamped to it; with the nav bar hidden it is the screen bottom | test: TsSheetDockTests | green | open |
| 3 | code | A Media dock client in the world: the open grid's last row's bottom ≤ the nav bar's top (measured, not a number) | test: MediaEntriesSceneTests | green | open |
| 4 | editor | n/a: no Editor row changes | n/a: kit-internal rule | | open |
| 5 | data | n/a: saved cm per block are kept; only clamped | n/a: no data shape change | | open |
| 6 | settings | n/a: no visitor choice | n/a | | open |
| 7 | navigation | n/a: ‹ and the path are unchanged | n/a | | open |
