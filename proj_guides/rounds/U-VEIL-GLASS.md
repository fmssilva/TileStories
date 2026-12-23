# U-VEIL-GLASS · app-tab (kit) · the veil goes back to glass
Size: S
Stage: build
Base: 6579c9e
Paths: TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/**; TileStories/Assets/Framework/Services/Runtime/Ui/Components/**/TsVeil*; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/**; TileStories/Assets/Framework/Services/Editor/Theme/ThemeTableImport.cs; TileStories/Assets/Framework/AppShell/Runtime/**/PathListView*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/**/TsScrollPage*; TileStories/Assets/Framework/Media/Runtime/**; TileStories/Assets/Framework/**/Tests/**; proj_guides/domains/app-tab/valores.md; proj_guides/domains/app-tab/kit.md; TestEvidence/rounds/U-VEIL-GLASS/*
Model: Sonnet + medium

Goal: the veil under the path list and under the gallery's filter panel is glass again, as it was before U-GLOBALS-S (878e60b). The developer saw the opaque print on 23 Dec and does not want it.
Replaces: `TsVeil` form «panel» + token `--ts-surf-veil-panel`: deleted if nothing else uses them; otherwise the two callers stop using it and the Architect is told who else does.
Out: the panels themselves (path list, filters) keep their glass and layout; the Playful toggle-on weight and the brush focus ring from U-GLOBALS-S stay.
Look: `domains/navbar/_navbar.md` §5 (U-NAV-LIST note, 23 Dez); `domains/app-tab/_app-tab.md` row U-VEIL-GLASS.

## Pack
- Decisions in force: veil = glass (developer, 23 Dez: «não gosto do veu opaco. está bem o veu em vidro.»). The glass veil is the kit's standard modal veil, same as other panels with a veil.
- Mockups: the decided path list print `proj_guides/domains/rondas/img/navlist_unity_glass.jpg` (glass); the opaque one it replaces is in `TestEvidence/rounds/U-GLOBALS-S/`.
- Owners: `TsVeil` (kit) · `PathListView` (navbar) · `TsScrollPage` (kit skeleton, gallery filters) · theme tokens via `ThemeTableImport` + generated `Theme.default.uss`.
- Restrictions: fix at the kit owner only; no page-level styling; tokens only.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | path list and gallery filter panel over the page show the glass veil, 4 looks | img: TestEvidence/rounds/U-VEIL-GLASS/veil.jpg | same veil as before 878e60b; no opaque fill | open |
| 2 | code | no caller uses the «panel» veil form; form and token removed if unused | test: the existing PathList / gallery filter scene tests + kit guard tests | green | open |
| 3 | editor | n/a | n/a: no Editor row changes | | open |
| 4 | data | n/a | n/a: look only | | open |
| 5 | settings | n/a | n/a: look only | | open |
