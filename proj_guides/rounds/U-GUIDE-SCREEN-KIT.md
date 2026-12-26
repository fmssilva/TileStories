# U-GUIDE-SCREEN-KIT · guide · the Azu's screen jump drawn by the kit (no look lines left in the Guide)
Size: S
Stage: build
Base: 31ce39fbb
Paths: TileStories/Assets/Framework/Guide/Runtime/Mascot/*; TileStories/Assets/Framework/Guide/Tests/*; TileStories/Assets/Framework/AppShell/Runtime/Main/MainScreenHost.cs; TileStories/Assets/Framework/AppShell/Tests/*; TileStories/Assets/Framework/Services/Runtime/Ui/Components/Helpers/*; TileStories/Assets/Framework/Services/Runtime/Ui/Theme/*; TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/*; TileStories/Assets/Framework/Services/Editor/*; TileStories/Assets/Framework/Services/Tests/*; TileStories/Assets/Framework/Services/Dev/ComponentGallery/*; TileStories/Assets/Framework/TestKit/EditMode/Guards/*; TileStories/Assets/Framework/PoiEditor/EditorIndex.json; proj_guides/_4.2_TileStories_Lab/lab_src/EDITOR_INDEX.md; proj_guides/domains/guide/*; proj_guides/domains/app-tab/*; tools/kit_lint.baseline; tools/token_lint.baseline; TestEvidence/rounds/U-GUIDE-SCREEN-KIT/*
Model: Opus, medium

Goal: the Azu's jump on the screen (`MascotJumpView`) stops drawing its own look. Its comet trail is asked from the one helper owner (`Helpers.Show`, a Trail on the screen layer, the same owner the wall's trail uses since U-KIT-HELPERS-3); its ink comes from tokens. The 3 `kit_lint.baseline` lines of `MascotJumpView` (raw `--ts-ink` read, domain UI class, `TsComet` by hand) go to zero, so the Guide is a thin client.
Replaces: `MascotJumpView`'s own `TsComet`, its `--ts-ink` read and its own visual element class (the jump keeps only its path and timing, or moves whole into the kit if that is the clean owner: say which in the report).
Out: the Azu's behaviour on the screen (when it jumps, where it lands), the Guide's voice, the wall trail (already through the owner).
Look: as built (U-KIT-HELPERS-3 trail look on the wall = the reference; screen trail the same in the 4 looks); state: pronto.

## Pack
- Decisions in force: `domains/guide/_guide.md` row U-GUIDE-SCREEN-KIT; Helpers H9 (the mascot's trail asks Helpers); one helper owner (U-KIT-HELPERS-1, the guard goes red if a helper is drawn outside it); motion gate (Full/Calm/Reduced) from the kit.
- Owners: `Guide/Runtime/Mascot/Screen/MascotJumpView.cs` (183 lines), `MascotPresenceHost.cs`, `AppShell/Runtime/Main/MainScreenHost.cs`; `Services/Runtime/Ui/Components/Helpers/Helpers.cs` (the owner); `TsComet`.
- Restrictions: kit first, tokens only; a missing helper kind goes into the kit with its App-tab demo row (1.2.5 Helpers) before the Guide uses it. A file the round touches is cleaned whole.

## Acceptance
| # | Dimension | Acceptance | Proof | Expected | State |
|---|---|---|---|---|---|
| 1 | design | the screen jump's trail looks like the wall trail in the 4 looks; Reduced = no trail motion | img: TestEvidence/rounds/U-GUIDE-SCREEN-KIT/jump.jpg | 4 looks, mid-jump + landed | open |
| 2 | code | `MascotJumpView` has 0 kit_lint baseline lines; the helper guard is green for it | run: python tools/kit_lint.py | 0 MascotJumpView lines | open |
| 3 | code | the Azu still jumps and lands where it did (one Azu, trail on one clock) | test: OneAzuSceneTests | green | open |
| 4 | code | presence rules unchanged | test: MascotPresenceTests | green | open |
| 5 | editor | any helper kind or token added has its 1.2.5 Helpers row with ▶ demo | test: EditorIndexTests | green | open |
| 6 | data | n/a: no data change | n/a: no data file or key changes | n/a | open |
| 7 | settings | motion level (Full/Calm/Reduced) still gates the trail | test: OneAzuSceneTests | green | open |
| 8 | navigation | n/a: no page or path change | n/a: the jump opens no page | n/a | open |
