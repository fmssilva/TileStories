# U-ICONS-DEMO · app-tab (Icons) · the demo pages ask icons by function
Size: S
Stage: build
Base: 8f14c0e8c
Paths: TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcons.cs; TileStories/Assets/Framework/Services/Tests/*/Icon*; TileStories/Assets/Framework/Services/Tests/*/DemoPages*; TileStories/Assets/Framework/Services/Tests/*/KitUse*; TileStories/Assets/Framework/TestKit/EditMode/Guards/KitUseAllowances.cs; TileStories/Assets/Framework/Services/Tests/PlayMode/*Gallery*; tools/kit_lint.baseline; proj_guides/domains/app-tab/_app-tab.md; proj_guides/domains/app-tab/kit.md
Model: Sonnet, medium

Goal: the App tab's demo pages (ComponentGallery Levels, MediaControls, V11, V12) ask every icon by its `TsIcons` function, like every client since U-ICONS-2, so the §15 «icon by name» baseline is empty and the guard holds the whole project. A demo icon with no function yet enters `TsIcons` first (same rules as U-ICONS-CARD). Also: the dead `WheelStep` allowance for HelperMarks in `KitUseAllowances.cs` (left by U-KIT-GESTURE-2) goes.
Replaces: the 32 drawing-name calls in the 4 demo files → functions; their 4 §15 baseline lines → deleted.
Out: no demo layout or look change; no client page.
Look: `domains/app-tab/_app-tab.md` rows U-ICONS-1, U-ICONS-2, U-ICONS-CARD and §2b «Ícones»; state: pronto.

## Pack
- Decisions in force:
  - `_app-tab.md` §2b: a function shows the register's icon; a missing function enters the kit first; nothing names a drawing (kit_lint §15/§16).
  - U-ICONS-CARD: a new function keeps the drawing it had; ids never clash with a line symbol (register test).
- Mockups: none new; the demo pages must look the same (before/after).
- Owners: `TsIcons` · the 4 demo files · kit_lint §15 · `KitUseAllowances`.
- Restrictions: a demo icon that only shows a raw drawing on purpose (the Icons page's own drawing grid) stays through the register's drawing door, not a name; say which in the build notes.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | code | §15 baseline empty; kit_lint green | run: python tools/kit_lint.py | 0 problems, no §15 line | open |
| 2 | code | The register and demo pages tests pass; new functions (if any) have family and meaning | test: IconRegistryTests | green | open |
| 3 | design | The 4 demo pages look the same before and after, in Premium light and Playful dark | img: TestEvidence/rounds/U-ICONS-DEMO/demo_before_after.jpg | same icons | open |
| 4 | editor | The demo pages still open from their App tab rows | test: DemoPagesGalleryTests | green | open |
| 5 | data | n/a: no saved data | n/a: demo pages only | | open |
| 6 | settings | n/a: no visitor choice | n/a: no visitor choice changes | | open |
| 7 | navigation | n/a: no path change | n/a: demo pages only | | open |
